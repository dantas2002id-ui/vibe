const fs=require('node:fs'),base=__dirname+'/ComparativeResults/'
const out=['path,hz,variant,leg,time,bendDegrees,peakDegreesS,peakTime,peakNearTurn,nearTurnTime,above90ms']
for(const path of ['Alternate','ReverseInput'])for(const hz of [30,60,120])for(const v of ['Reserve','Budget']){
 const src=base+'Zigzag/'+v+'/'+path+'/Reserve/FieldSlipFreeOnline'+(hz===60?'':hz)+'.csv'
 const [header,...rows]=fs.readFileSync(src,'utf8').trim().split(/\r?\n/)
 const keys=header.split(',')
 const data=rows.map(x=>Object.fromEntries(x.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])))
 for(const leg of ['SoleLeft','SoleRight']){
  const r=data.filter(x=>x.shoe===leg&&x.time>=.65)
  if(r.length<11*hz)throw Error(src)
  let peak=0,at=0,near=0,t=0,ms=0
  for(let i=1;i<r.length;i++){
   const a=r[i],b=r[i-1],w=Math.abs(a.knee-b.knee)/a.dt
   if(!Number.isFinite(w)||Math.abs(a.time-b.time-a.dt)>.000012)throw Error([a.time,b.time,a.dt,w])
   if(w>peak){peak=w;at=a.time}
   if(a.time>=7.7&&a.time<=8.1&&w>near){near=w;t=a.time}
   if(a.knee>90)ms+=a.dt*1000
  }
  const sample=r.reduce((a,b)=>Math.abs(a.time-7.82)<Math.abs(b.time-7.82)?a:b)
  out.push([path,hz,v,leg,sample.time,sample.knee,Math.round(peak),at,Math.round(near),t,Math.round(ms)].join(','))
 }
}
fs.writeFileSync(base+'MeshCheck/KneeReview.csv',out.join('\n')+'\n')
console.log(out.filter(x=>x.includes('ReverseInput')&&x.includes('SoleRight')).join('\n'))
