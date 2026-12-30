const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
const [h,...lines]=fs.readFileSync(dir+'Variable.csv','utf8').trim().split(/\r?\n/)
const keys=h.split(','),map=new Map()
for(const line of lines){
 const r=Object.fromEntries(line.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v]))
 const k=[r.path,r.seed,r.mode,r.phase].join('/')
 if(['calls','hp','remaining','x','z','contact'].some(key=>!Number.isFinite(r[key]))||map.has(k)||r.calls<1||!['miss','damage','block','parry'].includes(r.result)||
 (r.result==='miss')!==(r.contact<0)||(r.result==='damage')!==(r.hp<100)||
 r.contact>=0&&(r.contact<338400||r.contact>=413280))throw Error(line)
 map.set(k,r)
}
if(map.size!==10560)throw Error('count')
const report=['path,mode,tests,refMismatch,missed,extra,defense,phaseChanges,shared,p95TimeMs,p95PositionMm,avgSteps']
const changes=['path,seed,mode,phase,ref2k,ref4k,observed,timeRef,timeTest,remainingRefMs,remainingTestMs']
for(const path of ['brake','reverse','corner','release','tap','all'])for(const mode of [0,1,2,3,6]){
 let tests=0,refMismatch=0,missed=0,extra=0,defense=0,phaseChanges=0,calls=0
 const times=[],pos=[]
 for(const p of path==='all'?['brake','reverse','corner','release','tap']:[path])for(let seed=0;seed<96;seed++){
  const get=(m,phase=0)=>map.get([p,seed,m,phase].join('/'))
  const a=get(4),b=get(5),outcomes=new Set()
  if(a.result!==b.result)refMismatch++
  for(const phase of [0,2,4,6]){
   const r=get(mode,phase)
   if(['range','angle','speed','change','down','up'].some(k=>r[k]!==a[k]||a[k]!==b[k]))throw Error('inputs')
   tests++;calls+=r.calls;outcomes.add(r.result)
   if(r.contact>=0&&b.contact>=0){
    times.push(Math.abs(b.contact-r.contact)/720)
    pos.push(Math.hypot(r.x-b.x,r.z-b.z)*1000)
    if(r.result!==b.result)defense++
   }else if(r.contact>=0)extra++
   else if(b.contact>=0)missed++
   if(path!=='all'&&(r.result!==b.result||a.result!==b.result))changes.push([p,seed,mode,phase,a.result,b.result,r.result,b.contact,r.contact,b.remaining*1000,r.remaining*1000].join(','))
  }
  if(outcomes.size>1)phaseChanges++
 }
 const q=a=>+a.sort((a,b)=>a-b)[Math.ceil(a.length*.95)-1].toFixed(3)
 report.push([path,mode,tests,refMismatch,missed,extra,defense,phaseChanges,times.length,q(times),q(pos),+(calls/tests).toFixed(2)].join(','))
}
fs.writeFileSync(dir+'VariableSummary.csv',report.join('\n')+'\n')
fs.writeFileSync(dir+'VariableDifferences.csv',changes.join('\n')+'\n')
console.log(report.slice(-5).join('\n'))
