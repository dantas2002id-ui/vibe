const fs=require('node:fs')
const dir=__dirname+'/ComparativeResults/'
function read(name){
 const [h,...rows]=fs.readFileSync(dir+name+'.csv','utf8').trim().split(/\r?\n/)
 const keys=h.split(',')
 return rows.map(s=>Object.fromEntries(s.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])))
}
const report=['hz,zone,n,peakSlipMm,slipAt,minHeightMm,maxReachErrorMm,maxAt,airFrames,unclearFrames,lowGapMm,kneeRate,kneeAt,speed']
const zones=['plano','rampa','degraus','pedras']
for(let hz of process.argv.length>2?process.argv.slice(2).map(Number):[30,60,120]){
 const rows=read('FieldSlipFreeOnline'+(hz===60?'':hz))
 const aim=read('FreeAim'+hz),gap=read('FreeClearance'+hz)
 if(rows.length<23*hz||aim.length!==rows.length||gap.length*2!==rows.length)throw Error('coverage '+hz)
 const groups={}
 for(let i=2;i<rows.length;i+=2){
  let a=rows[i],b=rows[i+1],t=a.time
  if(t<.65)continue
  if(a.time!==b.time||a.time!==gap[i/2].time||a.time!==aim[i].time)throw Error(i)
  let floor=Math.min(a.low,b.low)*1000
  const foot=[a,b]
  let v={t,floor,slip:Math.max(...foot.map(r=>r.near>=8?r.travel*1000:0)),
   knee:Math.max(...foot.map((r,j)=>Math.abs(r.knee-rows[i+j-2].knee)/r.dt)),
   error:Math.max(aim[i].ankleError,aim[i+1].ankleError)*1000,gap:gap[i/2].sweptMm,
   speed:Math.hypot(a.rootX-rows[i-2].rootX,a.rootZ-rows[i-2].rootZ)/a.dt}
  if(!Object.values(v).every(Number.isFinite))throw Error('invalid')
  for(let zone of ['all',zones[a.rootZ<3?0:a.rootZ<6?1:a.rootZ<8?2:3]])(groups[zone]??=[]).push(v)
 }
 if(Object.keys(groups).length!==5)throw Error('route')
 for(const [zone,g] of Object.entries(groups)){
  const peak=k=>g.reduce((a,b)=>a[k]>b[k]?a:b)
  const min=k=>Math.min(...g.map(v=>v[k]))
  report.push([hz,zone,g.length,peak('slip').slip,peak('slip').t,min('floor'),peak('error').error,peak('error').t,g.filter(v=>v.floor>12).length,g.filter(v=>v.gap<=0).length,min('gap'),peak('knee').knee,peak('knee').t,peak('speed').speed].map(x=>typeof x==='number'?+x.toFixed(3):x).join(','))
 }
}
fs.writeFileSync(dir+'Free.csv',report.join('\n')+'\n')
console.log(report.filter(v=>v.includes(',all,')).join('\n'))
