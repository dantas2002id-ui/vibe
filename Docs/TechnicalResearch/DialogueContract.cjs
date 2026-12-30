// Offline contract only. No save-file or Unity dependency.
'use strict';
const assert=require('node:assert/strict');
const compare=(a,b)=>a<b?-1:a>b?1:0;
const fresh=()=>({version:1,revision:0,facts:{},bonds:{},quests:{},history:{},active:null,serial:0});
const segmenter=new Intl.Segmenter('pt-BR',{granularity:'grapheme'});
const graphemes=s=>Array.from(segmenter.segment(s),g=>g.segment);
function catalog(records){
 const definitions=new Map();
 for(const r of structuredClone(records)){
  if(!/^[a-z0-9.-]+$/.test(r.id)||Object.hasOwn(Object.prototype,r.id)||definitions.has(r.id))throw Error('id');
  if(!['once','visit','repeat'].includes(r.frequency)||!Number.isInteger(r.priority)||!(r.lines?.length>0))throw Error('metadata');
  for(const l of r.lines)if(!l.speaker||!l.textKey||!['left','right','hidden'].includes(l.side))throw Error('line');
  for(const effect of r.onFinish||[])if(!['bond','fact','quest'].includes(effect.type)||!effect.key||Object.hasOwn(Object.prototype,effect.key))throw Error('effect');
  r.version??=1;
  definitions.set(r.id,r);
 }
 for(const r of definitions.values())for(const need of r.after||[])if(!definitions.has(need))throw Error('dependency');
 const visiting=new Set(),checked=new Set();
 function visit(id){
   if(checked.has(id))return;
   if(visiting.has(id))throw Error('cycle');
   visiting.add(id);
   for(const dep of definitions.get(id).after||[])visit(dep);
   visiting.delete(id);checked.add(id);
 }
 for(const id of definitions.keys())visit(id);
 return definitions;
}
function choose(book,state,event){
 if(state.active||event.combat||event.mutedInteraction)return null;
 const candidates=[];
 for(const r of book.values()){
   if(r.trigger!==event.trigger||r.actor!==event.actor)continue;
   if(r.place&&event.place!==r.place)continue;
   if((r.after||[]).some(id=>!Object.hasOwn(state.history,id)))continue;
   if((r.required||[]).some(k=>state.facts[k]!==true))continue;
   if((r.excluded||[]).some(k=>state.facts[k]===true))continue;
   if(r.quest&&state.quests[r.quest.key]!==r.quest.stage)continue;
   if((state.bonds[r.actor]||0)<(r.minimum||0))continue;
   const seen=state.history[r.id];
   if(seen&&(r.frequency==='once'||(r.frequency==='visit'&&seen.visit===event.visit)||event.tick-seen.last<(r.interval||0)))continue;
   candidates.push(r);
 }
 return candidates.sort((a,b)=>b.priority-a.priority||
  (state.history[a.id]?.count||0)-(state.history[b.id]?.count||0)||
  (state.history[a.id]?.last??-1)-(state.history[b.id]?.last??-1)||compare(a.id,b.id))[0]?.id??null;
}
function open(book,state,event){
 const id=choose(book,state,event);
 if(!id)return null;
 state.active={id,content:book.get(id).version,visit:event.visit,started:event.tick,index:0,token:++state.serial,revision:state.revision};
 return state.active.token;
}
function cancel(state,token){
 if(state.active?.token!==token)return false;
 state.active=null;return true;
}
function advance(book,s,token,index,tick){
 const a=s.active;
 if(!a||a.token!==token||a.index!==index||tick<a.started||s.revision!==a.revision)return 'stale';
 const r=book.get(a.id);
 if(!r||r.version!==a.content)return 'stale';
 if(index+1<r.lines.length){a.index++;return 'next'}
 const next=structuredClone(s);
 const previous=next.history[r.id];
 next.history[r.id]={count:1+(previous?.count||0),last:tick,visit:a.visit};
 for(const effect of r.onFinish||[]){
   const k=effect.key;
   if(effect.type==='bond')next.bonds[k]=(next.bonds[k]||0)+effect.value;
   if(effect.type==='fact')next.facts[k]=effect.value;
   if(effect.type==='quest')next.quests[k]=effect.value;
 }
 next.active=null;next.revision++;
 Object.assign(s,next);return 'complete';
}
function restore(book,json){
 const state=JSON.parse(json);
 if(state.version!==1)throw Error('version');
 const a=state.active;
 if(a&&(!book.get(a.id)?.lines[a.index]||a.content!==book.get(a.id).version||a.revision!==state.revision))state.active=null;
 if(state.active)state.active.token=++state.serial;
 return state;
}
function view(line,dictionary,elapsed,rate,skip=false){
 const text=graphemes(dictionary[line.textKey]??'…');
 const end=skip?text.length:Math.max(0,Math.min(text.length,Math.floor(elapsed*rate/1000)));
 return {text:text.slice(0,end).join(''),ready:end===text.length,portrait:line.portrait??null,
   expression:line.expression??'neutral',voice:line.voice??null,side:line.portrait?line.side:'hidden'};
}
const line={speaker:'actor-a',textKey:'fixture',side:'left'};
const base={actor:'actor-a',trigger:'talk',lines:[line,line],frequency:'once',priority:10};
const definitions=[
 {...base,id:'a',place:'home',required:['arrival'],excluded:['closed'],onFinish:[{type:'bond',key:'actor-a',value:1},{type:'fact',key:'started',value:true}]},
 {...base,id:'b',after:['a'],minimum:1,frequency:'visit',priority:11,quest:{key:'trial',stage:1},onFinish:[{type:'quest',key:'trial',value:2}]},
 {...base,id:'c',frequency:'repeat',interval:100,priority:1},
 {...base,id:'d',frequency:'repeat',interval:100,priority:1},
 {...base,id:'e',frequency:'visit',trigger:'return',priority:20}
];
const book=catalog(definitions);
const ev={trigger:'talk',actor:'actor-a',tick:10,visit:1,place:'home'};
const tests=[];
function test(name,fn){fn();tests.push(name+',ok')}
test('ordering independent of catalog order',()=>{
 for(const entries of [definitions,[...definitions].reverse()])assert.equal(choose(catalog(entries),fresh(),ev),'c');
});
test('context and exclusions',()=>{
 const s=fresh();s.facts.arrival=true;
 assert.equal(choose(book,s,ev),'a');
 assert.equal(choose(book,s,{...ev,place:'road'}),'c');
 s.facts.closed=true;assert.equal(choose(book,s,ev),'c');
 assert.equal(choose(book,s,{...ev,combat:true}),null);
 assert.equal(choose(book,s,{...ev,actor:'other'}),null);
});
test('interruption and late event',()=>{
 const s=fresh();s.facts.arrival=true;
 const token=open(book,s,ev);
 assert.equal(open(book,s,ev),null);
 assert.equal(advance(book,s,token,0,11),'next');
 assert.equal(advance(book,s,token,0,11),'stale');
 assert(cancel(s,token));assert(!s.history.a&&!s.bonds[base.actor]);
 const token2=open(book,s,ev);assert.notEqual(token2,token);
 assert.equal(advance(book,s,token,1,12),'stale');
 assert.equal(s.active.index,0);
});
test('save resume and duplicate completion',()=>{
 let s=fresh();s.facts.arrival=true;s.quests.trial=1;
 let token=open(book,s,ev);advance(book,s,token,0,11);
 s=restore(book,JSON.stringify(s));
 assert.equal(advance(book,s,token,1,12),'stale');
 token=s.active.token;
 assert.equal(advance(book,s,token,1,12),'complete');
 assert.equal(advance(book,s,token,1,12),'stale');
 assert.equal(s.bonds[base.actor],1);assert(s.facts.started);assert.equal(s.history.a.count,1);
 assert.equal(choose(book,s,{...ev,tick:13}),'b');
 token=open(book,s,{...ev,tick:13});advance(book,s,token,0,14);advance(book,s,token,1,15);
 assert.equal(s.quests.trial,2);assert.equal(choose(book,s,{...ev,tick:16}),'c');
});
test('visit and cooldown',()=>{
 const s=fresh(),entry={...ev,trigger:'return'};
 const t=open(book,s,entry);advance(book,s,t,0,10);advance(book,s,t,1,12);
 assert.equal(choose(book,s,entry),null);
 assert.equal(choose(book,s,{...entry,visit:2,tick:20}),'e');
 s.history.c={count:1,last:10};s.history.d={count:1,last:11};
 assert.equal(choose(book,s,{...ev,tick:109}),null);
 assert.equal(choose(book,s,{...ev,tick:110}),'c');
});
test('presentation independent of audio and grapheme',()=>{
 const dict={fixture:'a\u0301🧑🏽‍🌾!'};
 assert.equal(view(line,dict,100,10).text,'a\u0301');
 assert.equal(view(line,dict,200,10).text,'a\u0301🧑🏽‍🌾');
 assert.equal(view(line,dict,1,10,true).text,dict.fixture);
 assert.equal(view(line,dict,0,10).voice,null);
 assert.equal(view(line,{},100,10).text,'…');
 assert.equal(view({...line,portrait:'p'},dict,0,10).side,'left');
});
test('version and graph',()=>{
 assert.throws(()=>catalog([...definitions,definitions[0]]));
 assert.throws(()=>catalog([{...base,id:'x',after:['x']}]));
 assert.throws(()=>catalog([{...base,id:'x',after:['absent']}]));
 assert.throws(()=>restore(book,'{"version":0}'));
});
test('changed quest or content',()=>{
 const s=fresh();s.facts.arrival=true;const t=open(book,s,ev);
 const next=catalog(definitions.map(r=>({...r,version:2})));
 assert.equal(restore(next,JSON.stringify(s)).active,null);
 assert.equal(advance(next,s,t,0,11),'stale');
 s.revision++;s.quests.trial=2;
 assert.equal(advance(book,s,t,0,11),'stale');
 assert(cancel(s,t));assert.deepEqual(s.history,{});
});
test('deterministic replay over interruptions',()=>{
 let count=0;
 for(let seed=1;seed<=64;seed++){
  let value=seed;
  const roll=()=>((value=(Math.imul(value,1664525)+1013904223)>>>0)>>>8)%100;
  let s=fresh();s.facts.arrival=true;s.quests.trial=1;
  const used=new Set();let last=0;
  for(let tick=10;tick<=2500;tick+=10){
   const event={...ev,tick,trigger:roll()<25?'return':'talk',visit:Math.floor(tick/100),combat:roll()<12};
   if(s.active&&event.combat)cancel(s,s.active.token);
   if(!s.active)open(book,s,event);
   if(!s.active)continue;
   const {token,index,id,visit}=s.active;
   const action=roll();
   if(action<18)cancel(s,token);
   else if(action<35)s=restore(book,JSON.stringify(s));
   else if(advance(book,s,token,index,tick)==='complete'){
    if(id==='e'){assert(!used.has(visit));used.add(visit)}
    if(id==='a'){assert.equal(s.bonds['actor-a'],1);assert.equal(s.history.a.count,1)}
    assert(tick>=last);last=tick;count++;
   }
   assert.equal(advance(book,s,token,index,tick),'stale');
  }
 }
 assert(count>100);console.log('committed',count);
});
require('node:fs').writeFileSync(__dirname+'/ComparativeResults/DialogueTests.csv','test,result\n'+tests.join('\n')+'\n');
console.log('DIALOGUE PASS',tests.length);

