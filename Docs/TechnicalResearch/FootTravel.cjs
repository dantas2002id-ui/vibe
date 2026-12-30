const fs=require('node:fs'),root=__dirname+'/ComparativeResults/'
function read(name){
 const [head,...lines]=fs.readFileSync(root+name+'.csv','utf8').trim().split(/\r?\n/)
 const keys=head.split(',')
 return lines.map(l=>Object.fromEntries(l.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])))
}
const out=['path,hz,variant,n,anyVertex,eightVertices,ankle2,ankle6,ankle12,ankle20,weighted6,weighted12,weighted20,landingFrame,landingMm,landingLowBefore,landingLowAfter,near,ankleAt9503,turnAccel,turnAt,p95LandingSpeed']
const contacts=['path,hz,variant,foot,time,beforeMm,afterMm,stepMm,speedMS,vertices,vertexTravelMm']
function analyze(path,hz,v){
 const rows=read((path.startsWith('Validation/')?'':['Target','Soft','Quiet'].includes(v)?'Timing/':['Coast','Fixed','Feather'].includes(v)?'Refine/':path==='ReverseInput'&&v==='Ramp'?'SeriesCheck/':'')+path+'/'+v+'/FieldSlipFreeOnline'+(hz===60?'':hz))
 const space=[]
 let turnAccel=0,turnAt=0
 for(let i=4;i<rows.length;i++){
  const a=rows[i],b=rows[i-2],c=rows[i-4]
  if(a.time<.65)continue
  if(a.shoe!==b.shoe||a.shoe!==c.shoe||a.dt<=0)throw Error('mismatch')
  const distance=1000*Math.hypot(a.ankleX-b.ankleX,a.ankleZ-b.ankleZ)
  const highest=Math.max(0,a.low,b.low)*1000
  const item={a,b,distance,highest,speed:distance/(a.dt*1000),land:a.low<=.012&&b.low>.012}
  if(item.land)contacts.push([path,hz,v,a.shoe,...[a.time,b.low*1000,a.low*1000,distance,item.speed,a.near,a.travel*1000].map(x=>+x.toFixed(6))].join(','))
  space.push(item)
  if(a.time>=4.86&&a.time<=5.4){
   const acc=Math.hypot(...['ankleX','ankleY','ankleZ'].map(k=>2*((a[k]-b[k])/a.dt-(b[k]-c[k])/b.dt)/(a.dt+b.dt)))
   if(acc>turnAccel){turnAccel=acc;turnAt=a.time}
  }
 }
 const sum=f=>space.reduce((s,x)=>s+f(x),0)
 const closest=t=>space.filter(x=>x.a.shoe==='SoleLeft').reduce((r,x)=>Math.abs(x.a.time-t)<Math.abs(r.a.time-t)?x:r)
 const landing=closest(5.653352),resume=closest(9.503361)
 const speeds=space.filter(x=>x.land).map(x=>x.speed).sort((a,b)=>b-a)
 const metrics=[speeds.length,...[1,8].map(n=>sum(x=>x.a.near>=n?1000*x.a.travel:0)),
 ...[2,6,12,20].map(mm=>sum(x=>x.highest<=mm?x.distance:0)),
 ...[6,12,20].map(mm=>sum(x=>x.distance*Math.exp(-Math.pow(x.highest/mm,2)))),
 landing.a.time,landing.distance,landing.b.low*1000,landing.a.low*1000,landing.a.near,resume.distance,turnAccel,turnAt,speeds[Math.floor(speeds.length*.05)]]
 if(!metrics.every(Number.isFinite))throw Error('invalid')
 out.push([path,hz,v,...metrics.map(x=>+x.toFixed(4))].join(','))
}
const args=process.argv.slice(2)
if(args.length)for(const v of args.slice(2))analyze(args[0],+args[1],v)
else{
 for(const hz of [30,60,120]){
  for(const path of ['Validation/Alternate','Validation/ReverseInput'])for(const v of ['Margin','Coast'])analyze(path,hz,v)
  for(const v of ['Margin','Blend','Landing','Window','Toe','Plant','Ramp','Coast','Fixed','Feather','Target','Soft','Quiet'])analyze('Alternate',hz,v)
  for(const v of ['Margin','Toe','Ramp','Coast','Fixed','Feather','Target','Soft','Quiet'])analyze('ReverseInput',hz,v)
 }
 fs.writeFileSync(root+'FootTravel.csv',out.join('\n')+'\n')
 fs.writeFileSync(root+'FootContacts.csv',contacts.join('\n')+'\n')
}
console.log(out.join('\n'))
