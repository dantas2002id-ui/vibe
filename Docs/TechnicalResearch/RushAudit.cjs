const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
function read(name){
 const [h,...ls]=fs.readFileSync(dir+name+'.csv','utf8').trim().split(/\r?\n/)
 const keys=h.split(',')
 return ls.map(l=>Object.fromEntries(l.split(',').map((v,i)=>[keys[i],keys[i]==='path'?v:+v])))
}
const key=r=>[r.seed,r.path,r.rule].join('/')
const all=['Encounters','EncounterRange','EncounterPaths','MemoryTrial','Observed'].flatMap(read)
const trials=new Map(all.map(r=>[key(r),r])),trace=read('RushTrace'),seen=new Set()
for(const r of trace){
 const id=key(r)+'/'+r.frame,d=trials.get(key(r))
 if(!d||seen.has(id)||r.frame>=d.frames||r.inRange>r.active||r.inCone>r.inRange||r.safe+r.punish+r.stun>r.hit||
 r.hit&&(!r.inCone||r.minFist>.52001)||!r.hit&&r.minFist<.51999||!r.inCone&&r.minFist!==99||
 r.inCone&&r.minFist===99)throw Error(id)
 seen.add(id)
 d.rush--;d.rushHit-=r.hit;d.repeated-=r.repeat;d.repeatHit-=r.repeat*r.hit;d.repeatWall-=r.repeat*r.wall
 r.result=r.hit?'touch':!r.active?'early':!r.inRange?'range':!r.inCone?'cone':'fist'
}
for(const d of all)if(d.rush||d.rushHit||d.repeated||d.repeatHit||d.repeatWall)throw Error(key(d))
const out=['batch,path,repeat,wall,n,early,range,cone,fist,touch,safe,within10cm,gap,angle,side,retreat,travel']
for(const batch of [4,7,10])for(const path of ['mage','weave','orbit','advance','cross'])for(const repeat of [0,1])for(const wall of [0,1]){
 const g=trace.filter(r=>!r.rule&&Math.floor(r.seed/100)===batch&&r.path===path&&r.repeat===repeat&&r.wall===wall)
 if(!g.length)continue
 const active=g.filter(r=>r.active)
 function median(k){
  const arr=active.map(r=>['lateral','heading'].includes(k)?Math.abs(r[k]):r[k]).sort((x,y)=>x-y)
  return arr[(arr.length-1)>>1]??''
 }
 out.push([batch,path,repeat,wall,g.length,...['early','range','cone','fist','touch'].map(x=>g.filter(r=>r.result===x).length),g.filter(r=>r.safe).length,g.filter(r=>r.result==='fist'&&r.minFist<=.62).length,...['gap','heading','lateral','retreat','travel'].map(median)].join(','))
}
fs.writeFileSync(dir+'RushSummary.csv',out.join('\n')+'\n')
console.log(out.join('\n'))
