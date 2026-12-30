const fs=require('node:fs'),root=__dirname+'/ComparativeResults/'
function read(file){
 const [header,...lines]=fs.readFileSync(root+file+'.csv','utf8').trim().split(/\r?\n/)
 const keys=header.split(',')
 return lines.map(line=>Object.fromEntries(line.split(',').map((x,i)=>[keys[i],isNaN(+x)?x:+x])))
}
const check=read('MeshCheck/Intersections')
const output=['route,variant,pose,between,uncertain,minGap,reachFailures,maxReachMm,air,hipShiftY,hipAccelP99,ankleSpeed,aboveLimit,ankleAccelP99,lowMotionMm,ikP95Us']
for(const route of ['TurnRate','Zigzag']){
 const all=read(route+'/'+route+'Summary')
 for(const variant of new Set(all.map(x=>x.variant))){
   const r=all.filter(x=>x.variant===variant)
   const id=route==='Zigzag'?'Zigzag/'+variant:variant==='Reserve'?'MeshCheck':'Corridor/'+variant
   if(route==='TurnRate'&&!['Reserve','LandingAxis','SwingAxis','Budget','Tangent','Bounded','Actual','Damped'].includes(variant))continue
   if(r.length!==6||new Set(r.map(x=>x.path+x.hz)).size!==6)throw Error(id)
   const bins=check.filter(x=>x.variant===id)
   const max=k=>Math.max(...r.map(x=>x[k])),sum=k=>r.reduce((a,x)=>a+x[k],0)
   if(bins.filter(x=>x.sweptMm<=0).length!==sum('unresolved'))throw Error('geometry '+id)
   const stats=[bins.filter(x=>x.endpoint).length,bins.filter(x=>!x.endpoint&&x.interiorSamples).length,sum('unresolved'),Math.min(...r.map(x=>x.minSweptMm)),sum('failedReach'),max('maxErrorMm'),sum('air'),max('verticalShiftMm'),max('hipP99'),max('anklePeakMps'),sum('aboveLimit'),max('ankleP99Accel'),max('lowMotionMm'),max('p95Us')]
   if(!stats.every(Number.isFinite))throw Error(id)
   output.push([route,variant,...stats].join(','))
 }
}
console.log(output.join('\n'))
fs.writeFileSync(root+'MeshCheck/BootReport.csv',output.join('\n')+'\n')
