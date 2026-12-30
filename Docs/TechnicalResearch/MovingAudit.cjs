const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
const [header,...ls]=fs.readFileSync(dir+'MovingContact.csv','utf8').trim().split(/\r?\n/)
const fields=header.split(','),groups=new Map()
for(const line of ls){
 const r=Object.fromEntries(line.split(',').map((v,i)=>[fields[i],fields[i]==='path'?v:+v]))
 const id=[r.path,r.id].join('/'),test=[r.hz,r.phase,r.rule].join('/')
 const group=groups.get(id)??{}
 if(group[test]||fields.some(k=>k!=='path'&&!Number.isFinite(r[k]))||r.calls<1||(r.hp<100)!==(r.contact>=0))throw Error(line)
 group[test]={...r,hit:r.contact>=0}
 groups.set(id,group)
}
if(groups.size!==512||ls.length!==5120)throw Error('coverage')
const out=['path,rule,refHits,refDisagree,tests,missed,added,unstable,shared,medianErrorMs,p95ErrorMs,p95PositionMm,meanCalls']
const changed=['path,id,start,angle,speed,phase,ref1ms,refHalfMs,control,opening']
for(const path of ['left','right','close','retreat'])for(const rule of [0,1]){
 let hits=0,refDisagree=0,miss=0,added=0,unstable=0,calls=0
 const times=[],distance=[]
 for(let id=0;id<128;id++){
  const g=groups.get(path+'/'+id),ref=g['2000/0/0'],coarse=g['1000/0/0']
  if(ref.hit)hits++
  if(coarse.hit!==ref.hit)refDisagree++
  const outcomes=new Set()
  for(const p of [0,2,4,6]){
   const a=g['120/'+p+'/0'],b=g['120/'+p+'/1'],r=rule?b:a
   if(['start','angle','speed'].some(k=>r[k]!==ref[k]||r[k]!==coarse[k]))throw Error('unpaired')
   outcomes.add(r.hit);calls+=r.calls
   if(r.hit&&ref.hit){
    times.push(Math.abs(r.contact-ref.contact)/720)
    distance.push(1000*Math.hypot(r.x-ref.x,r.z-ref.z))
   }
   if(!r.hit&&ref.hit)miss++
   if(r.hit&&!ref.hit)added++
   if(!rule&&[coarse,a,b].some(x=>x.hit!==ref.hit))changed.push([path,id,ref.start,ref.angle,ref.speed,p,...[coarse,ref,a,b].map(v=>v.hit?+(v.contact/720).toFixed(4):-1)].join(','))
  }
  if(outcomes.size>1)unstable++
 }
 const q=(v,p)=>+v.sort((a,b)=>a-b)[Math.ceil(v.length*p)-1].toFixed(3)
 out.push([path,rule,hits,refDisagree,512,miss,added,unstable,times.length,q(times,.5),q(times,.95),q(distance,.95),+(calls/512).toFixed(3)].join(','))
}
fs.writeFileSync(dir+'MovingSummary.csv',out.join('\n')+'\n')
fs.writeFileSync(dir+'MovingDifferences.csv',changed.join('\n')+'\n')
console.log(out.join('\n'))
