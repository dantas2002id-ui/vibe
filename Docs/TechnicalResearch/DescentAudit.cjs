const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
function read(name){
 const [h,...ls]=fs.readFileSync(dir+name+'.csv','utf8').trim().split(/\r?\n/)
 const keys=h.split(',')
 return ls.map(l=>Object.fromEntries(l.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])))
}
const report=['hz,version,frames,kneePeak,kneeAt,knee95,knee99,dropMS,slipTotalMm,peakMm,air,penetration,gapMm,errorMm']
for(const study of ['Descent','Settle']){
const free=study==='Descent',prefix=free?'Free':'Terrain'
for(const hz of process.argv.length>2?process.argv.slice(2).map(Number):[30,60,120]){
 let base
 for(const folder of ['',study+'/']){
 const rows=read(folder+'FieldSlip'+prefix+'Online'+(hz===60?'':hz)),aim=read(folder+prefix+'Aim'+hz),clear=read(folder+prefix+'Clearance'+hz)
 if(!base)base=rows
 if(rows.length!==base.length||aim.length!==rows.length||clear.length*2!==rows.length||rows.length<23*hz)throw Error('coverage')
 let total=0,peak=0,air=0,pen=0,gap=999,err=0,drop=0
 const rates=[]
 for(let i=2;i<rows.length;i++){
  const a=rows[i],prev=rows[i-2]
  if(['time','phase','shoe','rootX','rootZ'].some(k=>a[k]!==base[i][k])||aim[i].time!==a.time||clear[i>>1].time!==a.time)throw Error('pair '+i)
  if(free?a.time<.65:a.time<.25||a.time>=25)continue
  if(!(i%2)&&Math.min(a.low,rows[i+1].low)>.012)air++
  if(a.low<-.0001)pen++
  if(a.near>=8){total+=a.travel*1000;peak=Math.max(peak,a.travel*1000)}
  gap=Math.min(gap,clear[i>>1].sweptMm)
  err=Math.max(err,aim[i].ankleError*1000)
  drop=Math.max(drop,(prev.ankleY-a.ankleY)/a.dt)
  rates.push({t:a.time,v:Math.abs(a.knee-prev.knee)/a.dt})
 }
 rates.sort((a,b)=>b.v-a.v)
 const vals=[rows.length/2,rates[0].v,rates[0].t,rates[Math.floor(rates.length*.05)].v,rates[Math.floor(rates.length*.01)].v,drop,total,peak,air,pen,gap,err]
 if(!vals.every(Number.isFinite))throw Error('invalid')
 report.push([hz,folder?study:'base',...vals.map(v=>+v.toFixed(3))].join(','))
 }
}
if(process.argv.length===2)fs.writeFileSync(dir+study+'Summary.csv',report.join('\n')+'\n')
console.log(report.join('\n'))

report.length=1
}
