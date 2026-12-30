const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
const lines=fs.readFileSync(dir+'Onset.csv','utf8').trim().split(/\r?\n/).slice(1)
const groups=new Map()
for(const line of lines){
 const [zone,cm,ang,hz,phase,rule,t,calls,result]=line.split(','),key=[zone,cm,ang].join(','),id=[hz,phase,rule].join('/')
 const g=groups.get(key)??{}
 if(g[id]||!Number.isFinite(+t)||(+t<0)!==(result==='MISS')||!['MISS','DANO'].includes(result)||+calls<=0||+t>0&&+t<470*720)throw Error(line)
 g[id]={t:+t/720,calls:+calls,hit:+t>0}
 groups.set(key,g)
}
if(groups.size!==442||lines.length!==6188)throw Error('coverage')
const out=['zone,rule,positions,referenceDisagreements,trials,missed,added,phaseChanges,recovered,lost,meanCalls,meanExtraCalls,medianAbsMs,maxAbsMs']
const changes=['zone,cm,halfDegrees,phase,ref1ms,refHalfMs,control,opening,dense']
for(const zone of [0,1])for(const rule of [0,1,2]){
 let positions=0,uncertain=0,trials=0,miss=0,added=0,change=0,rescue=0,lost=0,calls=0,baseline=0
 const error=[]
 for(const [key,g] of groups){
  if(!key.startsWith(zone+','))continue
  positions++
  const ref=g['2000/0/0'],other=g['1000/0/0']
  if(other.hit!==ref.hit)uncertain++
  const phases=[]
  for(const p of [0,2,4,6]){
   const arr=[0,1,2].map(i=>g['120/'+p+'/'+i]),r=arr[rule],b=arr[0]
   trials++;calls+=r.calls;baseline+=b.calls;phases.push(r.hit)
   if(ref.hit&&!r.hit)miss++
   if(!ref.hit&&r.hit)added++
   if(!b.hit&&r.hit&&ref.hit)rescue++
   if(b.hit&&!r.hit&&ref.hit)lost++
   if(ref.hit&&r.hit)error.push(Math.abs(r.t-ref.t))
   if(!rule&&(arr.some(a=>a.hit!==ref.hit)||other.hit!==ref.hit))changes.push([key,p,...[other,ref,...arr].map(x=>x.hit?+x.t.toFixed(4):-1)].join(','))
  }
  if(new Set(phases).size>1)change++
 }
 if(positions!==221)throw Error('zones')
 error.sort((a,b)=>a-b)
 out.push([zone,rule,positions,uncertain,trials,miss,added,change,rescue,lost,...[calls/trials,(calls-baseline)/trials,error[(error.length-1)>>1],error.at(-1)].map(x=>+x.toFixed(4))].join(','))
}
fs.writeFileSync(dir+'OnsetSummary.csv',out.join('\n')+'\n')
fs.writeFileSync(dir+'OnsetDifferences.csv',changes.join('\n')+'\n')
console.log(out.join('\n'))
