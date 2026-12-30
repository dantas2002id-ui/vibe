const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
function read(name){
 const [h,...ls]=fs.readFileSync(dir+name+'.csv','utf8').trim().split(/\r?\n/)
 const keys=h.split(',')
 return ls.map(l=>Object.fromEntries(l.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])))
}
const report=['path,hz,variant,phase,pairs,totalMm,stablePairs,stableMm,edgePairs,edgeMm,peakSpeedMS,peakAccelMS2,kneePeak,kneeTime,lowMm,air,gapMm,errorMm,unresolved']
for(const hz of process.argv.length>2?process.argv.slice(2).filter(x=>!x.startsWith('--')).map(Number):[30,60,120])
for(const [path,name] of [['Terrain','Settle'],['Free','Descent'],['Alternate','Edge'],['ReverseInput','Margin']])
for(const variant of (path==='ReverseInput'?['base','Margin']:path==='Alternate'?['base','Edge','Lane','Pivot','Guide','Sweep','Curve','Margin']:['base',name,'Arc','Edge'])){
 if(process.argv.includes('--terrain')&&path!=='Terrain')continue
 const pre=['Alternate','ReverseInput'].includes(path)?path+'/':'', label=pre?'Free':path,folder=pre+(variant==='base'?'':variant+'/')
 const rows=read(folder+'FieldSlip'+label+'Online'+(hz===60?'':hz))
 const groups={}
 if(pre){
  const [cost]=read(folder+'Cost'+hz)
  if(cost.changes>cost.attempts||cost.rays>cost.attempts*768||cost.rays<cost.attempts||variant==='base'&&cost.attempts)throw Error('queries')
  if(Math.max(...rows.map(r=>r.rootZ))<9||Math.min(...rows.map(r=>r.rootZ))>-1||!rows.some(r=>r.rootZ>6&&r.rootZ<8&&r.phase==='Respirar'))throw Error('route')
 }
 const base=read(pre+'FieldSlip'+label+'Online'+(hz===60?'':hz))
 const aims=read(folder+label+'Aim'+hz)
 const clearance=read(folder+label+'Clearance'+hz)
 if(rows.length!==base.length||aims.length!==rows.length||clearance.length*2!==rows.length)throw Error('size')
 const coords=['ankleX','ankleY','ankleZ']
 for(let i=4;i<rows.length;i++){
  const a=rows[i],b=rows[i-2],c=rows[i-4]
  if(path!=='Terrain'?a.time<.65:a.time<.25||a.time>=25)continue
  if(aims[i].time!==a.time||clearance[i>>1].time!==a.time||['time','shoe','rootX','rootZ','phase'].some(k=>a[k]!==base[i][k]))throw Error('pair')
  if(a.shoe!==b.shoe||a.shoe!==c.shoe)throw Error('order')
  for(const phase of ['all',a.phase]){
   const g=groups[phase]??={pairs:0,total:0,stable:0,anchored:0,peak:0,accel:0,knee:0,time:0,low:99,air:0,gap:999,err:0,unresolved:0}
   if(!(i%2)&&Math.min(a.low,rows[i+1].low)>.012)g.air++
   if(!(i%2)&&clearance[i>>1].sweptMm<=0)g.unresolved++
   g.low=Math.min(g.low,a.low*1000)
   g.gap=Math.min(g.gap,clearance[i>>1].sweptMm)
   g.err=Math.max(g.err,aims[i].ankleError*1000)
   const speed=Math.hypot(...coords.map(k=>(a[k]-b[k])/a.dt))
   const accel=Math.hypot(...coords.map(k=>((a[k]-b[k])/a.dt-(b[k]-c[k])/b.dt)*2/(a.dt+b.dt)))
   const knee=Math.abs(a.knee-b.knee)/a.dt
   if(knee>g.knee){g.knee=knee;g.time=a.time}
   g.peak=Math.max(speed,g.peak)
   g.accel=Math.max(accel,g.accel)
   if(a.near>=8){
    g.pairs++;g.total+=a.travel*1000
    if(Math.max(a.low,b.low)<=.002){
     g.stable++
     g.anchored+=a.travel*1000
    }
   }
  }
 }
 for(const [phase,g] of Object.entries(groups)){
  const values=[g.pairs,g.total,g.stable,g.anchored,g.pairs-g.stable,g.total-g.anchored,g.peak,g.accel,g.knee,g.time,g.low,g.air,g.gap,g.err,g.unresolved]
  if(!values.every(Number.isFinite))throw Error('invalid')
  report.push([path,hz,variant,phase,...values.map(v=>+v.toFixed(3))].join(','))
 }
}
if(process.argv.length===2)fs.writeFileSync(dir+'SupportSummary.csv',report.join('\n')+'\n')
console.log(report.filter(x=>x.includes(',all,')).join('\n'))
