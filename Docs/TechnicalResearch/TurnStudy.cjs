const fs=require('node:fs')
const root=__dirname+'/ComparativeResults/'
function read(f){
 const [head,...lines]=fs.readFileSync(root+f+'.csv','utf8').trim().split(/\r?\n/)
 const keys=head.split(',')
 return lines.map(l=>Object.fromEntries(l.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])))
}
const report=['path,hz,variant,totalMm,stableMm,peakMm,slipAt,peakAccel,accelAt,turnAccel,p99Accel,kneePeak,unresolved,minGap,air,lowMm,reachErrorMm']
function audit(path,hz,versions,validation=false){
 const src=validation?"Validation/":""
 const slip='FieldSlipFreeOnline'+(hz===60?'':hz)
 const base=read(src+path+'/Margin/'+slip)
 for(const v of versions){
  const prefix=(validation?src:['Target','Soft','Quiet'].includes(v)?'Timing/':['Coast','Fixed','Feather'].includes(v)?'Refine/':path==='ReverseInput'&&v==='Ramp'?'SeriesCheck/':'')+path+'/'+v+'/'
  const rows=read(prefix+slip),aim=read(prefix+'FreeAim'+hz),gaps=read(prefix+'FreeClearance'+hz)
  if(rows.length!==base.length||rows.length<23*hz||aim.length!==rows.length||gaps.length*2!==rows.length)throw Error('coverage')
  const metrics=[]
  for(let i=4;i<rows.length;i++){
   const a=rows[i],b=rows[i-2],c=rows[i-4],t=a.time
   if(t<.65)continue
   if(['time','rootX','rootZ','heading','shoe','phase'].some(k=>a[k]!==base[i][k])||aim[i].time!==t||gaps[i>>1].time!==t)throw Error('trajectory changed '+i)
   const accel=Math.hypot(...['ankleX','ankleY','ankleZ'].map(k=>2*((a[k]-b[k])/a.dt-(b[k]-c[k])/b.dt)/(a.dt+b.dt)))
   const slide=a.near>=8?1000*a.travel:0
   metrics.push({t,slide,stable:Math.max(a.low,b.low)<=.002?slide:0,accel,turn:t>=4.86&&t<=5.4?accel:0,knee:Math.abs(a.knee-b.knee)/a.dt,gap:gaps[i>>1].sweptMm,low:a.low*1000,err:aim[i].ankleError*1000,air:i%2===0&&Math.min(a.low,rows[i+1].low)>.012?1:0})
  }
  const max=k=>metrics.reduce((r,x)=>x[k]>r[k]?x:r),min=k=>Math.min(...metrics.map(x=>x[k])),sum=k=>metrics.reduce((s,x)=>s+x[k],0)
  const vals=[sum('slide'),sum('stable'),max('slide').slide,max('slide').t,max('accel').accel,max('accel').t,max('turn').turn,metrics.map(x=>x.accel).sort((a,b)=>b-a)[Math.floor(metrics.length*.01)],max('knee').knee,metrics.filter(x=>x.gap<=0).length/2,min('gap'),sum('air'),min('low'),max('err').err]
  if(!vals.every(Number.isFinite))throw Error(prefix)
  report.push([src+path,hz,v,...vals.map(x=>+x.toFixed(3))].join(','))
 }
}
const args=process.argv.slice(2)
for(const hz of args.length?[+args[0]]:[30,60,120]){
 audit('Alternate',hz,args.length>1?['Margin',...args.slice(1)]:['Margin','Blend','Landing','Toe','Window','Plant','Ramp','Coast','Fixed','Feather','Target','Soft','Quiet'])
 if(!args.length)for(const path of ['Alternate','ReverseInput'])audit(path,hz,['Margin','Coast'],true)
 if(!args.length)audit('ReverseInput',hz,['Margin','Toe','Ramp','Coast','Fixed','Feather','Target','Soft','Quiet'])
}
if(!args.length)fs.writeFileSync(root+'TurnStudy.csv',report.join('\n')+'\n')
console.log(report.join('\n'))
