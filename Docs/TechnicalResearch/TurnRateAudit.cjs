const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
function read(f){
 const [header,...lines]=fs.readFileSync(dir+f+'.csv','utf8').trim().split(/\r?\n/)
 const keys=header.split(',')
 return lines.map(l=>Object.fromEntries(l.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])))
}
for(const zig of [false,true]){
const reference=zig?'Zigzag/Reserve/':'Switchback/'
const suffix='/Reserve/'
const out=['path,hz,variant,failedReach,maxErrorMm,worstTime,air,minHeightMm,unresolved,minSweptMm,peakKnee,hipPeakAccel,hipP99,hipSpeed,verticalShiftMm,slideMm,lowMotionMm,ikCount,medianUs,p95Us,p99Us,spinAccel,delayMs,meanYawError,anklePeakMps,ankleP99Mps,anklePeakAccel,ankleP99Accel,aboveLimit']
for(const path of ['Alternate','ReverseInput'])for(const hz of [30,60,120]){
 if(process.argv.includes('--partial')&&!fs.existsSync(dir+reference+path+suffix+'FreeAim'+hz+'.csv'))continue
 const control=read(reference+path+suffix+'FreeAim'+hz)
 for(const variant of zig?['Reserve','Damped','Budget','Clear','Joint','Floor','Flex','Guarded']:['Coast','Reserve','Inertia','Limit','Lane','Radius','Footprint','Transit','LandingAxis','SwingAxis','Budget','Tangent','Bounded','Actual','Damped']){
 const prefix=zig?'Zigzag/'+variant+'/'+path+suffix:['Coast','Reserve'].includes(variant)?'Switchback/'+path+'/'+variant+'/':(['Lane','Radius','Footprint','Transit','LandingAxis','SwingAxis','Budget','Tangent','Bounded','Actual','Damped'].includes(variant)?'Corridor/':'TurnRate/')+variant+'/'+path+'/Reserve/'
 if(process.argv.includes('--partial')&&!fs.existsSync(dir+prefix+'FreeAim'+hz+'.csv'))continue
 const r=read(prefix+'FieldSlipFreeOnline'+(hz===60?'':hz)),aim=read(prefix+'FreeAim'+hz),gaps=read(prefix+'FreeClearance'+hz)
 if(r.length!==aim.length||aim.length!==control.length||r.length!==2*gaps.length)throw Error(prefix)
 const base=read(reference+path+suffix+'FieldSlipFreeOnline'+(hz===60?'':hz))
 let spin=0,accel=0,lag=0,delay=NaN,count=0
 const angle=x=>((x+540)%360)-180
 for(let i=4;i<r.length;i+=2){
   const curr=r[i],prev=r[i-2]
   if(Math.hypot(curr.rootX-base[i].rootX,curr.rootZ-base[i].rootZ)>.00001)throw Error('trajectory')
   const w=angle(curr.heading-prev.heading)/curr.dt
   accel=Math.max(accel,Math.abs(w-spin)/curr.dt)
   spin=w
   if(curr.time>=(zig?5.87:5.82)&&curr.time<(zig?7.04:7.01)){
     const e=Math.abs(angle(curr.heading-180))
     if(e<5&&!Number.isFinite(delay))delay=(curr.time-(zig?5.87:5.82))*1000
     lag+=e;count++
   }
 }
 const a=[]
 for(let i=4;i<r.length;i++){
  const curr=r[i],p=r[i-2],t=curr.time
  if(t<.65)continue
  if(t!==gaps[i>>1].time||t!==aim[i].time||t!==control[i].time||curr.shoe!==control[i].shoe)throw Error('pair')
  if(['Project','Reserve'].includes(variant)&&['targetX','targetY','targetZ'].some(k=>Math.abs(control[i][k]-aim[i][k])>.00001))throw Error('target changed '+prefix+hz+' '+t)
  const pos=(i,k)=>aim[i][k]
  const v=(i,k)=>(pos(i,k)-pos(i-2,k))/r[i].dt
  const hip=['hipX','hipY','hipZ']
  const av=(j,k)=>(r[j][k]-r[j-2][k])/r[j].dt
  const axes=['ankleX','ankleY','ankleZ']
  const foot=Math.hypot(...axes.map(k=>av(i,k)))
  const footAccel=Math.hypot(...axes.map(k=>2*(av(i,k)-av(i-2,k))/(curr.dt+p.dt)))
  a.push({t,foot,footAccel,err:aim[i].ankleError*1000,h:curr.low*1000,gap:gaps[i>>1].sweptMm,air:i%2===0&&Math.min(curr.low,r[i+1].low)>.012,
    knee:Math.abs(curr.knee-p.knee)/curr.dt,acc:Math.hypot(...hip.map(k=>2*(v(i,k)-v(i-2,k))/(curr.dt+p.dt))),
    speed:Math.hypot(...hip.map(k=>v(i,k))),down:1000*Math.abs(aim[i].loadY),
    slide:curr.near>=8?curr.travel*1000:0,low:curr.near>=8&&Math.max(p.low,curr.low)<=.002?curr.travel*1000:0})
 }
 const peak=k=>a.reduce((r,x)=>x[k]>r[k]?x:r),min=k=>Math.min(...a.map(r=>r[k])),sum=k=>a.reduce((s,r)=>s+r[k],0)
 const samples=read(prefix+'IK'+hz).slice(hz).map(s=>s.ticks*1e6/s.frequency).sort((a,b)=>a-b)
 if(samples.length<9*hz||!samples.every(x=>Number.isFinite(x)&&x>0))throw Error('timing '+prefix)
 const q=p=>samples[Math.ceil(samples.length*p)-1]
 const upper=k=>a.map(r=>r[k]).sort((a,b)=>b-a)[Math.floor(.01*a.length)]
 const values=[a.filter(r=>r.err>.1).length,peak('err').err,peak('err').t,a.filter(r=>r.air).length,min('h'),a.filter(r=>r.gap<=0).length/2,min('gap'),peak('knee').knee,peak('acc').acc,a.map(r=>r.acc).sort((a,b)=>b-a)[Math.floor(.01*a.length)],peak('speed').speed,peak('down').down,sum('slide'),sum('low'),samples.length,q(.5),q(.95),q(.99),accel,delay,lag/count,peak('foot').foot,upper('foot'),peak('footAccel').footAccel,upper('footAccel'),a.filter(x=>x.foot>14.55).length]
 if(!values.every(Number.isFinite))throw Error('invalid')
 out.push([path,hz,variant,...values.map(x=>+x.toFixed(3))].join(','))
 }
}
if(!process.argv.includes('--partial'))fs.writeFileSync(dir+(zig?'Zigzag/ZigzagSummary.csv':'TurnRate/TurnRateSummary.csv'),out.join('\n')+'\n')
console.log(out.join('\n'))

}
