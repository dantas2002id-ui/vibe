const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/Switchback/'
function read(f){
 const [header,...lines]=fs.readFileSync(dir+f+'.csv','utf8').trim().split(/\r?\n/)
 const keys=header.split(',')
 return lines.map(l=>Object.fromEntries(l.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])))
}
const out=['path,hz,variant,failedReach,maxErrorMm,worstTime,air,minHeightMm,unresolved,minSweptMm,peakKnee,hipPeakAccel,hipP99,hipSpeed,verticalShiftMm,slideMm,lowMotionMm,ikCount,medianUs,p95Us,p99Us']
for(const path of ['Alternate','ReverseInput'])for(const hz of [30,60,120]){
 if(process.argv.includes('--partial')&&!fs.existsSync(dir+path+'/Coast/FreeAim'+hz+'.csv'))continue
 const control=read(path+'/Coast/FreeAim'+hz)
 for(const variant of ['Coast','Reserve']){
 const prefix=path+'/'+variant+'/'
 if(process.argv.includes('--partial')&&!fs.existsSync(dir+prefix+'FreeAim'+hz+'.csv'))continue
 const r=read(prefix+'FieldSlipFreeOnline'+(hz===60?'':hz)),aim=read(prefix+'FreeAim'+hz),gaps=read(prefix+'FreeClearance'+hz)
 if(r.length!==aim.length||aim.length!==control.length||r.length!==2*gaps.length)throw Error(prefix)
 const a=[]
 for(let i=4;i<r.length;i++){
  const curr=r[i],p=r[i-2],t=curr.time
  if(t<.65)continue
  if(t!==gaps[i>>1].time||t!==aim[i].time||t!==control[i].time||curr.shoe!==control[i].shoe)throw Error('pair')
  if(['Project','Reserve'].includes(variant)&&['targetX','targetY','targetZ'].some(k=>Math.abs(control[i][k]-aim[i][k])>.00001))throw Error('target changed '+prefix+hz+' '+t)
  const pos=(i,k)=>aim[i][k]
  const v=(i,k)=>(pos(i,k)-pos(i-2,k))/r[i].dt
  const hip=['hipX','hipY','hipZ']
  a.push({t,err:aim[i].ankleError*1000,h:curr.low*1000,gap:gaps[i>>1].sweptMm,air:i%2===0&&Math.min(curr.low,r[i+1].low)>.012,
    knee:Math.abs(curr.knee-p.knee)/curr.dt,acc:Math.hypot(...hip.map(k=>2*(v(i,k)-v(i-2,k))/(curr.dt+p.dt))),
    speed:Math.hypot(...hip.map(k=>v(i,k))),down:1000*Math.abs(aim[i].loadY),
    slide:curr.near>=8?curr.travel*1000:0,low:curr.near>=8&&Math.max(p.low,curr.low)<=.002?curr.travel*1000:0})
 }
 const peak=k=>a.reduce((r,x)=>x[k]>r[k]?x:r),min=k=>Math.min(...a.map(r=>r[k])),sum=k=>a.reduce((s,r)=>s+r[k],0)
 const samples=read(prefix+'IK'+hz).slice(hz).map(s=>s.ticks*1e6/s.frequency).sort((a,b)=>a-b)
 if(samples.length<9*hz||!samples.every(x=>Number.isFinite(x)&&x>0))throw Error('timing '+prefix)
 const q=p=>samples[Math.ceil(samples.length*p)-1]
 const values=[a.filter(r=>r.err>.1).length,peak('err').err,peak('err').t,a.filter(r=>r.air).length,min('h'),a.filter(r=>r.gap<=0).length/2,min('gap'),peak('knee').knee,peak('acc').acc,a.map(r=>r.acc).sort((a,b)=>b-a)[Math.floor(.01*a.length)],peak('speed').speed,peak('down').down,sum('slide'),sum('low'),samples.length,q(.5),q(.95),q(.99)]
 if(!values.every(Number.isFinite))throw Error('invalid')
 out.push([path,hz,variant,...values.map(x=>+x.toFixed(3))].join(','))
 }
}
if(!process.argv.includes('--partial'))fs.writeFileSync(dir+'SwitchSummary.csv',out.join('\n')+'\n')
console.log(out.join('\n'))
