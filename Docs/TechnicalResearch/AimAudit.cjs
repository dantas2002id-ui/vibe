const fs=require('node:fs')
const root=__dirname+'/ComparativeResults/'
function csv(name){
 const [h,...rows]=fs.readFileSync(root+name+'.csv','utf8').trim().split(/\r?\n/)
 const keys=h.split(',')
 return rows.map(s=>Object.fromEntries(s.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])))
}
const out=['hz,phase,rows,maxAimMirrorMm,maxHipMirrorMm,maxPelvisDiffMm,unreachable,overreachMm,peakResidualMm,residualAt,foot,mirrorUnreachable,mirrorOverreachMm,mirrorResidualMm,mirrorAt']
for(const hz of [30,60,120]){
 const a=csv('Aim'+hz),b=csv('MirrorAim'+hz),groups={}
 if(a.length!==b.length||a.length<23*hz)throw Error('count')
 for(let i=0;i<a.length;i++){
  let x=a[i],y=b[i^1]
  if(x.time!==y.time||x.shoe===y.shoe||x.phase!==y.phase)throw Error('sync')
  if(x.time<.25)continue
  const mirror=k=>1000*Math.hypot(x[k+'X']+y[k+'X'],x[k+'Y']-y[k+'Y'],x[k+'Z']-y[k+'Z'])
  const over=r=>Math.max(0,1000*(r.hipToTarget-r.legLength))
  const v={t:x.time,side:x.shoe,target:mirror('target'),hip:mirror('hip'),pelvis:1000*Math.abs(x.pelvis-y.pelvis),over:over(x),error:x.ankleError*1000,other:over(y),err2:y.ankleError*1000}
  if(!Number.isFinite(v.over+v.error+v.other+v.err2+v.target+v.hip+v.pelvis))throw Error('invalid')
  for(const k of [x.phase,'all'])(groups[k]??=[]).push(v)
 }
 for(const [phase,g] of Object.entries(groups)){
  const peak=k=>g.reduce((a,b)=>a[k]>=b[k]?a:b)
  const max=k=>peak(k)[k],count=k=>g.filter(v=>v[k]>.1).length
  out.push([hz,phase,g.length,max('target'),max('hip'),max('pelvis'),count('over'),max('over'),max('error'),peak('error').t,peak('error').side,count('other'),max('other'),max('err2'),peak('err2').t].map(x=>typeof x==='number'?+x.toFixed(3):x).join(','))
 }
}
fs.writeFileSync(root+'Reach.csv',out.join('\n')+'\n')
console.log(out.filter(x=>x.includes(',all,')).join('\n'))
