const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
function csv(file){
 const [keys,...lines]=fs.readFileSync(dir+file+'.csv','utf8').trim().split(/\r?\n/)
 return lines.map(line=>Object.fromEntries(line.split(',').map((x,i)=>[keys.split(',')[i],isNaN(+x)?x:+x])))
}
const rows=csv('TurnRate/TurnRateSummary')
const out=['variant,reach,air,clippedFrames,affectedRuns,worstGapMm,worstReachMm,maxKnee,maxHipAccel,largestP95Us,maxDelayMs,anklePeakMps,ankleP99Mps,anklePeakAccel,ankleP99Accel,aboveLimit']
for(const variant of ['Coast','Reserve','Inertia','Limit','Lane','Radius','Footprint','Transit','LandingAxis','SwingAxis','Budget','Tangent','Bounded','Actual','Damped']){
 const r=rows.filter(x=>x.variant===variant)
 if(r.length!==6||new Set(r.map(x=>x.path+x.hz)).size!==6)throw Error(variant)
 const sum=k=>r.reduce((s,x)=>s+x[k],0)
 const max=k=>Math.max(...r.map(x=>x[k]))
 out.push([variant,sum('failedReach'),sum('air'),sum('unresolved'),r.filter(x=>x.unresolved).length,Math.min(...r.map(x=>x.minSweptMm)),max('maxErrorMm'),max('peakKnee'),max('hipPeakAccel'),max('p95Us'),max('delayMs'),max('anklePeakMps'),max('ankleP99Mps'),max('anklePeakAccel'),max('ankleP99Accel'),sum('aboveLimit')].join(','))
}
if(out.some(line=>/NaN|Infinity/.test(line)))throw Error('nonfinite')
console.log(out.join('\n'))
fs.writeFileSync(dir+'TurnRate/Comparison.csv',out.join('\n')+'\n')
