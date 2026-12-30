const fs=require('node:fs')
const base=__dirname+'/ComparativeResults/'
const output=['version,hz,phase,samples,peakKnee,p95Knee,peakAt,peakSide,lockedMs,handSpeed,handRelative,handAt']
for(const version of ['KneeBaseline','current'])for(const hz of [30,60,120]){
 const file=base+(version==='current'?'':version+'/')+'FieldSlipBalanceOnline'+(hz===60?'':hz)+'.csv'
 const [header,...lines]=fs.readFileSync(file,'utf8').trim().split(/\r?\n/)
 const keys=header.split(',')
 const data=lines.map(l=>Object.fromEntries(l.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])))
 const groups={all:[]}
 for(let i=2;i<data.length;i++){
  let r=data[i],p=data[i-2]
  if(r.time<.25)continue
  if(r.shoe!==p.shoe||Math.abs(r.time-p.time-1/hz)>.0001)throw Error(file+i)
  function local(a){
   let x=a.handX-a.rootX,z=a.handZ-a.rootZ,t=a.heading*Math.PI/180
   return [Math.cos(t)*x-Math.sin(t)*z,a.handY,Math.sin(t)*x+Math.cos(t)*z]
  }
  let prev=local(p)
  let s={t:r.time,side:r.shoe,k:Math.abs(r.knee-p.knee)/r.dt,lock:r.knee<1?1000/hz:0,
   h:Math.hypot(r.handX-p.handX,r.handY-p.handY,r.handZ-p.handZ)/r.dt,
   rel:Math.hypot(...local(r).map((v,j)=>v-prev[j]))/r.dt}
  if(!Number.isFinite(s.k+s.h+s.rel))throw Error(file)
  groups.all.push(s)
  ;(groups[r.phase]??=[]).push(s)
 }
 for(const [phase,rows] of Object.entries(groups)){
  const peak=key=>rows.reduce((a,b)=>a[key]>b[key]?a:b)
  const k=peak('k'),h=peak('h')
  const p95=rows.map(r=>r.k).sort((a,b)=>a-b)[Math.ceil(.95*rows.length)-1]
  output.push([version,hz,phase,rows.length,k.k,p95,k.t,k.side,rows.reduce((a,r)=>a+r.lock,0),h.h,peak('rel').rel,h.t].map(x=>typeof x==='number'?+x.toFixed(3):x).join(','))
 }
}
fs.writeFileSync(base+'Flex.csv',output.join('\n')+'\n')
console.log(output.filter(x=>x.includes(',all,')).join('\n'))
