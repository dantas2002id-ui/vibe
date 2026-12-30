const fs=require('node:fs')
const root=__dirname+'/ComparativeResults/'
const lines=['version,mirror,hz,phase,peakWorld,peakRelative,p95Relative,p99Relative,maxAccel,at,verticalSpan']
function read(file){
 const [h,...rows]=fs.readFileSync(root+file+'.csv','utf8').trim().split(/\r?\n/)
 const keys=h.split(',')
 return rows.map(l=>Object.fromEntries(l.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])))
}
for(const v of ['KneeBaseline/Reach/',''])for(const flip of ['','Mirror'])for(const hz of [30,60,120]){
 const g=read(v+flip+'Aim'+hz)
 const t=read('FieldSlip'+(flip||'Balance')+'Online'+(hz===60?'':hz))
 const groups={}
 let prev,priorVel
 const diff=(a,b)=>a.map((x,i)=>(x-b[i])*hz)
 for(let i=0;i<g.length;i+=2){
  const a=g[i],b=g[i+1],r=t[i]
  if(a.time!==r.time||b.time!==a.time||a.shoe===b.shoe)throw Error(i)
  const center=['X','Y','Z'].map(k=>(a['hip'+k]+b['hip'+k])/2)
  const local=[center[0]-r.rootX,center[1],center[2]-r.rootZ]
  if(prev){
   const vel=diff(local,prev.local)
   if(a.time>.25&&priorVel){
    const obj={time:a.time,world:Math.hypot(...diff(center,prev.center)),rel:Math.hypot(...vel),acc:Math.hypot(...diff(vel,priorVel)),y:center[1]}
    for(const key of [a.phase,'all'])(groups[key]??=[]).push(obj)
   }
   priorVel=vel
  }
  prev={center,local}
 }
 for(const [phase,rows] of Object.entries(groups)){
  const hi=k=>Math.max(...rows.map(x=>x[k]))
  rows.sort((a,b)=>a.rel-b.rel)
  const top=rows.at(-1)
  const p=f=>rows[Math.ceil(rows.length*f)-1].rel
  lines.push([v?'before':'current',+!!flip,hz,phase,hi('world'),top.rel,p(.95),p(.99),hi('acc'),top.time,hi('y')-Math.min(...rows.map(x=>x.y))].map(x=>typeof x==='number'?+x.toFixed(3):x).join(','))
 }
}
fs.writeFileSync(root+'Hip.csv',lines.join('\n')+'\n')
console.log(lines.filter(s=>s.includes(',all,')).join('\n'))
