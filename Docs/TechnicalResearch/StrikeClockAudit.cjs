const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
const [header,...lines]=fs.readFileSync(dir+'StrikeClock.csv','utf8').trim().split(/\r?\n/)
const keys=header.split(','),table=new Map()
for(const line of lines){
 const a=line.split(',')
 const r=Object.fromEntries(keys.map((k,i)=>[k,['attack','result'].includes(k)?a[i]:+a[i]]))
 const id=[r.attack,r.slot,r.left,r.hz,r.phase,r.press].join(',')
 if(table.has(id)||keys.some(k=>typeof r[k]==='number'&&!Number.isFinite(r[k]))||!['PARRY','BLOQUEIO','DANO','MISS'].includes(r.result)||
 (r.impact<0)!==(r.result==='MISS')||(r.hp<100)!==(r.result==='DANO')||(r.bossPressure>0)!==(r.result==='PARRY'))throw Error(id)
 table.set(id,r)
}
const out=['attack,hz,controls,miss,referenceMin,referenceMax,earliestDelta,latestDelta,pairs,disagree,changedContact,early,late,unstable,inputs']
const changes=['attack,slot,left,rate,phase,pressMs,relativeMs,referenceResult,result,impactMs,unopposedMs']
const get=(...args)=>{
 const id=args.join(',')
 if(!table.has(id))throw Error(id)
 return table.get(id)
}
let count=0
for(const attack of ['Heavy','Thrust','Rush','Flurry'])for(const rate of [120,240,480,1000]){
 let misses=0,controls=0,pairs=0,different=0,moved=0,early=0,late=0
 const times=[],deltas=[],unstable=new Set(),inputs=new Set()
 for(let slot=-1;slot<=3;slot++)for(const left of [0,1]){
  const dry=get(attack,slot,left,1000,0,-1)
  if(dry.impact!==dry.reference||dry.impact<=0)throw Error('reference')
  times.push(dry.impact/720)
  for(let phase=0;phase<(rate===1000?1:8);phase++){
   const base=get(attack,slot,left,rate,phase,-1)
   controls++;count++
   if(base.impact<0)misses++
   else deltas.push((base.impact-dry.impact)/720)
   for(let k=0;k<26;k++){
    const delta=k<13?k-166:k-19,at=dry.impact/720+delta
    const ref=get(attack,slot,left,1000,0,at)
    const r=get(attack,slot,left,rate,phase,at)
    if(r.reference!==dry.impact)throw Error('origin')
    const id=[slot,left,at].join(',')
    inputs.add(id)
    if(get(attack,slot,left,rate,0,at).result!==r.result)unstable.add(id)
    if(r.result!==ref.result){
     different++
     changes.push([attack,slot,left,rate,phase,at,delta,ref.result,r.result,r.impact/720,base.impact/720].join(','))
    }
    if(r.impact!==base.impact)moved++
    if(r.result==='PARRY'&&delta< -160)early++
    if(r.result==='PARRY'&&delta>0)late++
    pairs++;count++
   }
  }
 }
 out.push([attack,rate,controls,misses,Math.min(...times),Math.max(...times),Math.min(...deltas).toFixed(3),Math.max(...deltas).toFixed(3),pairs,different,moved,early,late,unstable.size,inputs.size].join(','))
}
if(count!==table.size)throw Error('coverage')
fs.writeFileSync(dir+'StrikeClockSummary.csv',out.join('\n')+'\n')
fs.writeFileSync(dir+'StrikeClockDifferences.csv',changes.join('\n')+'\n')
console.log(out.join('\n'))
