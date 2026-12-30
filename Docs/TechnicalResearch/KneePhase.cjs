const fs=require('node:fs'), dir=__dirname+'/ComparativeResults/KneePhase/'
const dot=(a,b)=>a.reduce((s,x,i)=>s+x*b[i],0)
const sub=(a,b)=>a.map((x,i)=>x-b[i])
const norm=a=>Math.hypot(...a)
const out=['variant,path,hz,side,start,end,samples,clockBend,midBend,midLateralMm,midToeYaw,peakBend,clockClearanceMm']
for(const variant of ['Reserve','Budget'])for(const path of ['Alternate','ReverseInput'])for(const hz of [30,60,120]){
 const [head,...lines]=fs.readFileSync(dir+variant+'/'+path+'/Reserve/Leg'+hz+'.csv','utf8').trim().split(/\r?\n/)
 const keys=head.split(',')
 const data=lines.map(line=>{
  const v=line.split(',').map(Number)
  if(v.length!==keys.length||!v.every(Number.isFinite))throw Error(line)
  const r=Object.fromEntries(keys.map((k,i)=>[k,v[i]]))
  const vec=k=>['x','y','z'].map(d=>r[k+d])
  const leg=sub(vec('a'),vec('h')),knee=sub(vec('k'),vec('h')),right=vec('r'),toe=vec('t')
  if(norm(leg)<.01||norm(toe)<.99||norm(right)<.99)throw Error(line)
  const scale=dot(leg,knee)/dot(leg,leg)
  r.lateral=1000*dot(sub(knee,leg.map(x=>x*scale)),right)*(r.side?1:-1)
  r.yaw=Math.atan2(toe[0]*right[0]+toe[2]*right[2],toe[2]*right[0]-toe[0]*right[2])*180/Math.PI
  return r
 })
 for(const side of [0,1]){
  const rows=data.filter(r=>r.side===side)
  if(rows.length<11*hz||rows.some((r,i)=>i&&r.time<=rows[i-1].time))throw Error('frame order')
  const intervals=[]
  let start
  for(let i=1;i<rows.length;i++){
   const a=rows[i-1],b=rows[i]
   if((a.low>.012)===(b.low>.012))continue
   const t=a.time+(b.time-a.time)*(.012-a.low)/(b.low-a.low)
   if(b.low>.012)start=t
   else if(start!==undefined){if(t-start>.05)intervals.push([start,t]);start=undefined}
  }
  const dist=([a,b])=>Math.abs((a+b)/2-7.82)
  const [a,b]=intervals.sort((x,y)=>dist(x)-dist(y))[0]
  const slice=rows.filter(r=>r.time>=a&&r.time<=b)
  function at(t,k){
   const i=rows.findIndex(r=>r.time>=t),l=rows[i-1],r=rows[i]
   let d=r[k]-l[k]
   if(k==='yaw')d=(d+540)%360-180
   return l[k]+d*(t-l.time)/(r.time-l.time)
  }
  const mid=k=>at((a+b)/2,k)
  out.push([variant,path,hz,side,...[a,b,slice.length,at(7.82,'bend'),mid('bend'),mid('lateral'),mid('yaw'),Math.max(...slice.map(r=>r.bend)),1000*at(7.82,'low')].map(x=>+x.toFixed(4))].join(','))
 }
}
fs.writeFileSync(dir+'Summary.csv',out.join('\n')+'\n')
console.log(out.filter(x=>x.includes('ReverseInput')&&x.split(',')[3]==='1').join('\n'))
