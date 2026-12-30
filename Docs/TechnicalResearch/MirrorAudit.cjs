const fs=require('node:fs')
const dir=__dirname+'/ComparativeResults/'
function read(name){
 const [h,...rows]=fs.readFileSync(dir+name+'.csv','utf8').trim().split(/\r?\n/)
 const keys=h.split(',')
 return rows.map(s=>Object.fromEntries(s.split(',').map((x,i)=>[keys[i],isNaN(+x)?x:+x])))
}
const report=['hz,phase,frames,rootMm,yawError,ankleMirrorMm,kneeRate,peakSlipMm,fullMm,sweptMm,unresolved']
for(const hz of [30,60,120]){
 const suffix=hz===60?'':hz
 const ref=read('FieldSlipBalanceOnline'+suffix),m=read('FieldSlipMirrorOnline'+suffix),g=read('MirrorClearance'+hz)
 if(ref.length!==m.length||m.length!==2*g.length)throw Error('Length '+hz)
 const groups={}
 for(let i=2;i<m.length;i++){
  let a=ref[i^1],b=m[i],p=m[i-2],c=g[i>>1]
  if(a.time!==b.time||a.phase!==b.phase||b.time!==c.time||a.shoe===b.shoe)throw Error('Pair '+i)
  if(a.time<.25)continue
  let point={root:1000*Math.hypot(a.rootX+b.rootX,a.rootZ-b.rootZ),yaw:Math.abs((a.heading+b.heading+180)%360-180),
   ankle:1000*Math.hypot(a.ankleX+b.ankleX,a.ankleZ-b.ankleZ,a.ankleY-b.ankleY),
   knee:Math.abs(b.knee-p.knee)/b.dt,slip:b.near>=8?b.travel*1000:0,full:c.fullMm,gap:c.sweptMm}
  if(!Object.values(point).every(Number.isFinite))throw Error('NaN')
  for(const k of [b.phase,'all'])(groups[k]??=[]).push(point)
 }
 for(const [phase,rows] of Object.entries(groups)){
  const max=k=>Math.max(...rows.map(r=>r[k])),min=k=>Math.min(...rows.map(r=>r[k]))
  report.push([hz,phase,rows.length/2,max('root'),max('yaw'),max('ankle'),max('knee'),max('slip'),min('full'),min('gap'),rows.filter(r=>r.gap<=0).length/2].map(x=>typeof x==='number'?+x.toFixed(3):x).join(','))
 }
}
fs.writeFileSync(dir+'Mirror.csv',report.join('\n')+'\n')
console.log(report.filter(s=>s.includes(',all,')).join('\n'))
