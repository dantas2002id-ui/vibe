const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
function load(f){
 const [header,...ls]=fs.readFileSync(dir+f+'.csv','utf8').trim().split(/\r?\n/)
 const keys=header.split(','),m=new Map()
 for(const line of ls){
  const r=Object.fromEntries(line.split(',').map((v,i)=>[keys[i],keys[i]==='path'?v:+v]))
  const id=[r.id,r.path,r.hz,r.phase,r.rule].join('/')
  if(m.has(id)||keys.some(k=>k!=='path'&&!Number.isFinite(r[k]))||r.calls<1||(r.contact>=0)!==(r.hp<100)||r.rule>=3&&r.contact>=0&&(r.contact<338400||r.contact>=413280))throw Error(id)
  m.set(id,{...r,hit:r.contact>=0,line})
 }
 return m
}
for(const mode of ['Bounds','Ramp']){
const ramp=mode==='Ramp',data=load(ramp?'RampContact':'WindowBounds'),prior=load(ramp?'WindowBounds':'MovingContact')
if(data.size!==(ramp?27648:22528))throw Error('coverage')
for(const [k,r] of prior)if((ramp?r.rule===3||r.rule===5:r.hz===120)&&data.get(k)?.line!==r.line)throw Error('replay '+k)
const rows=['batch,rule,n,refHits,refDifferent,tests,missed,added,phaseChanges,outside,paired,p95AbsMs,p95Mm,avgSteps']
const cases=['id,path,phase,rule,ref2k,ref4k,hitMs']
for(const batch of (ramp?[0,1,2]:[0,1]))for(const rule of (ramp?[3,5,6,7]:[0,1,3,4,5])){
 let hits=0,refdiff=0,trials=0,miss=0,added=0,unstable=0,late=0,calls=0
 const times=[],dist=[]
 for(let i=batch*128;i<(batch+1)*128;i++)for(const path of ['left','right','close','retreat']){
  const get=(hz,p,m)=>data.get([i,path,hz,p,m].join('/'))
  const ref=get(4000,0,3),mid=get(2000,0,3)
  const outcomes=new Set()
  if(ref.hit)hits++
  if(ref.hit!==mid.hit)refdiff++
  for(const p of [0,2,4,6]){
   const r=get(120,p,rule)
   if(['start','angle','speed'].some(k=>ref[k]!==r[k]||mid[k]!==r[k]))throw Error('input')
   trials++;outcomes.add(r.hit);calls+=r.calls
   if(r.hit&&r.contact>=413280)late++
   if(r.hit&&ref.hit){times.push(Math.abs(r.contact-ref.contact)/720);dist.push(1000*Math.hypot(r.x-ref.x,r.z-ref.z))}
   if(r.hit&&!ref.hit)added++
   if(!r.hit&&ref.hit)miss++
   if(r.hit!==ref.hit||mid.hit!==ref.hit)cases.push([i,path,p,rule,...[mid,ref,r].map(x=>x.hit?+(x.contact/720).toFixed(4):-1)].join(','))
  }
  if(outcomes.size>1)unstable++
 }
 const q=v=>+v.sort((a,b)=>a-b)[Math.ceil(.95*v.length)-1].toFixed(3)
 rows.push([batch,rule,512,hits,refdiff,trials,miss,added,unstable,late,times.length,q(times),q(dist),+(calls/trials).toFixed(2)].join(','))
}
fs.writeFileSync(dir+mode+'Summary.csv',rows.join('\n')+'\n')
fs.writeFileSync(dir+mode+'Differences.csv',cases.join('\n')+'\n')
console.log(rows.join('\n'))

}
