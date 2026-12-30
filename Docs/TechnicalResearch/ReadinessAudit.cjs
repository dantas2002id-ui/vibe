const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
const [h,...ls]=fs.readFileSync(dir+'SupportSummary.csv','utf8').trim().split(/\r?\n/)
const keys=h.split(',')
const all=ls.map(l=>Object.fromEntries(l.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v]))).filter(r=>r.phase==='all')
const res=['path,hz,variant,air,under,reach,unresolved,intervals,passesGeometry,slipDeltaMm,kneeDelta,accelDelta']
const unique=new Set()
for(const r of all){
 const base=all.find(t=>t.path===r.path&&t.hz===r.hz&&t.variant==='base')
 const key=[r.path,r.hz,r.variant].join(',')
 if(!base||unique.has(key)||![30,60,120].includes(r.hz))throw Error(key)
 unique.add(key)
 const under=Number(r.lowMm<-.1),reach=Number(r.errorMm>.1),unclear=Number(r.gapMm<=0)
 if(unclear!==Number(r.unresolved>0))throw Error('clearance '+key)
 const pass=Number(!r.air&&!under&&!reach&&!unclear)
 const change=k=>+(r[k]-base[k]).toFixed(3)
 res.push([key,r.air,under,reach,unclear,r.unresolved,pass,change('totalMm'),change('kneePeak'),change('peakAccelMS2')].join(','))
}
for(const v of new Set(all.map(r=>r.path+'/'+r.variant))){
 if(all.filter(r=>r.path+'/'+r.variant===v).length!==3)throw Error(v)
}
fs.writeFileSync(dir+'Readiness.csv',res.join('\n')+'\n')
console.log(res.filter(r=>r.includes('Alternate')).join('\n'))
