const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
const [h,...ls]=fs.readFileSync(dir+'Fringe.csv','utf8').trim().split(/\r?\n/)
const groups=new Map()
for(const line of ls){
 const [attack,distance,angle,hz,phase,wind,contact,result]=line.split(',')
 const key=[attack,distance,angle].join(','),idx=hz+'/'+phase
 const g=groups.get(key)??{}
 if(g[idx]||!Number.isFinite(+contact)||(+contact<0)!==(result==='MISS')||!['DANO','MISS'].includes(result)||
 +contact>0&&+contact/720<+wind-.001)throw Error(line)
 g[idx]={at:+contact<0?-1:+contact/720,wind:+wind,hit:+contact>=0}
 groups.set(key,g)
}
if(groups.size!==1188||ls.length!==10692)throw Error('coverage')
const report=['attack,rate,positions,refHits,refDelayed,refMaxDelay,variantHits,disagreements,onlyReference,onlySample,phaseChanges,paired,p95AbsMs,maxAbsMs']
const events=['attack,distance,angle,rate,nominalMs,refMs,phase0,phase2,phase4,phase6']
for(const attack of ['Heavy','Thrust','Rush','Flurry'])for(const rate of [120,240]){
 let n=0,hit=0,later=0,maxDelay=0,got=0,onlyRef=0,onlySample=0,changes=0
 const delta=[]
 for(const [key,g] of groups){
  if(!key.startsWith(attack+','))continue
  const base=g['1000/0'],sample=[0,2,4,6].map(p=>g[rate+'/'+p])
  n++
  if(base.hit){hit++;if(base.at-base.wind>1)later++;maxDelay=Math.max(maxDelay,base.at-base.wind)}
  if(sample.some(v=>v.hit!==sample[0].hit))changes++
  for(const v of sample){
   if(v.hit)got++
   if(v.hit&&base.hit)delta.push(Math.abs(v.at-base.at))
   else if(v.hit)onlySample++
   else if(base.hit)onlyRef++
  }
  if(base.at-base.wind>1||sample.some(v=>v.hit!==base.hit))events.push([key,rate,base.wind,base.at,...sample.map(v=>+v.at.toFixed(4))].join(','))
 }
 if(n!==297)throw Error('grid')
 delta.sort((a,b)=>a-b)
 report.push([attack,rate,n,hit,later,maxDelay,got,onlyRef+onlySample,onlyRef,onlySample,changes,delta.length,+delta[Math.ceil(.95*delta.length)-1].toFixed(3),+delta.at(-1).toFixed(3)].join(','))
}
fs.writeFileSync(dir+'FringeSummary.csv',report.join('\n')+'\n')
fs.writeFileSync(dir+'FringeEvents.csv',events.join('\n')+'\n')
console.log(report.join('\n'))
