const fs=require('fs'),dir=__dirname+'/ComparativeResults/'
function read(file){
 const [h,...ls]=fs.readFileSync(dir+file+'.csv','utf8').trim().split(/\r?\n/)
 const keys=h.split(',')
 return ls.map(l=>Object.fromEntries(l.split(',').map((v,i)=>[keys[i],v==='True'?true:v==='False'?false:isNaN(+v)?v:+v])))
}
const rows=read('Protection'),probes=read('ProtectionEdges')
if(rows.length!==8928||probes.length!==1440)throw Error('coverage')
const key=r=>[r.hz,r.phase,+r.committed,+r.hit].join('/')
const seen=new Set(),edges=new Set()
const byMode=[new Map(),new Map(),new Map()]
for(const r of rows){
 const id=key(r)+'/'+r.press
 if(byMode[r.mode].has(id)||r.hit!==(r.impact>=0)||r.roll>=0&&!(r.issued<=r.roll&&r.roll<r.firstSafe&&r.firstSafe<r.firstUnsafe))throw Error(id)
 byMode[r.mode].set(id,r)
}
for(const p of probes){
 const id=p.mode+'/'+key(p)+'/'+p.edge
 const expected=['first','last'].includes(p.edge)
 if(!['first','last','roll','before','after'].includes(p.edge)||!p.contact||expected!==p.safe||p.damage!==(expected?0:18)||edges.has(id))throw Error(id)
 const sample=byMode[p.mode].get(key(p)+'/'+p.press)
 if(!sample||sample.roll<0||expected!==(p.time>=sample.firstSafe&&p.time<sample.firstUnsafe))throw Error('replay '+id)
 edges.add(id)
 seen.add(p.mode+'/'+key(p))
}
if(seen.size!==288)throw Error('edge coverage')
const q=(values,p)=>values.length?values.sort((a,b)=>a-b)[Math.ceil(values.length*p)-1]:-1
const out=['mode,kind,hit,hz,total,accepted,heavyStarted,expired,delaySafeP50,delaySafeP95,rollToSafeP50,rollToSafeMax,durationP50,added,removed,changedCommon']
for(let mode=0;mode<3;mode++)for(let committed of [false,true])for(let hit of [false,true])for(let hz of [0,30,60,90,120,144,240]){
 const list=rows.filter(r=>r.mode===mode&&r.committed===committed&&r.hit===hit&&(!hz||r.hz===hz))
 const ok=list.filter(r=>r.roll>=0)
 const old=r=>byMode[Math.max(0,mode-1)].get(key(r)+'/'+r.press)
 const count=fn=>list.filter(fn).length
 const added=count(r=>r.roll>=0&&old(r).roll<0)
 const removed=count(r=>r.roll<0&&old(r).roll>=0)
 const changed=count(r=>r.roll>=0&&old(r).roll>=0&&Math.abs(r.firstSafe-old(r).firstSafe)>.001)
 if(list.length!==(hz?124:744)||mode===2&&(changed||removed))throw Error('pair')
 const delay=ok.map(r=>r.firstSafe-r.issued),start=ok.map(r=>r.firstSafe-r.roll)
 out.push([mode,committed?'active':'queue',+hit,hz,list.length,ok.length,count(r=>r.heavyStarted),count(r=>r.roll<0&&!r.heavyStarted),q(delay,.5),q(delay,.95),q(start,.5),q(start,1),q(ok.map(r=>r.firstUnsafe-r.firstSafe),.5),added,removed,changed].map(v=>typeof v==='number'?+v.toFixed(3):v).join(','))
}
fs.writeFileSync(dir+'ProtectionSummary.csv',out.join('\n')+'\n')
console.log(out.filter(l=>l.includes(',0,744,')).join('\n'))
const troll=read('TrollEdges')
if(troll.length!==probes.length)throw Error('troll count')
for(const [i,p] of troll.entries()){
 const c=probes[i]
 if(!p.contact||p.damage!==(p.safe?0:28)||key(p)!==key(c)||p.edge!==c.edge||p.safe!==c.safe||p.time!==c.time||p.age!==c.age||p.mode!==c.mode)throw Error('troll replay '+i)
}
console.log('PROTECTION AUDIT PASS')
