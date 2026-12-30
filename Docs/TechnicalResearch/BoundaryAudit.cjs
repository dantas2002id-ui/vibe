const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
function read(name){
 const [h,...ls]=fs.readFileSync(dir+name+'.csv','utf8').trim().split(/\r?\n/)
 const keys=h.split(',')
 return ls.map(l=>Object.fromEntries(l.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])))
}
const scenario=r=>[r.path,r.pressure,r.prior,r.seed].join(',')
const events=new Map()
for(const r of read('Boundary')){
 const key=[r.policy,r.hz,scenario(r)].join(',')
 const g=events.get(key)??[]
 if(!g.length&&r.reason!=='initial'||g.length&&(g.at(-1).step>=r.step||g.at(-1).attack)||Math.abs((r.step+1)/r.hz-r.time)>.00001)throw Error(key)
 if(r.reason==='expired'&&r.remaining>1/r.hz+.000001)throw Error('expiry')
 g.push(r); events.set(key,g)
}
if(events.size!==640)throw Error('coverage '+events.size)
const out=['policy,path,pressure,prior,seed,hz,commit,time,reason,priorPlan,limit,gap,gapMm,expiryMs,draws,sequence']
for(const policy of [0,7]){
 const held=read(policy?'Holdout7':'Holdout')
 const groups=new Map()
 for(const r of held){
  const key=scenario(r),g=groups.get(key)??{}
  g[r.hz]=r;groups.set(key,g)
  const list=events.get([policy,r.hz,key].join(','))
  if(!list)continue
  const last=list.at(-1)
  if((last.attack?last.plan:'Idle')!==r.commit||Math.abs(last.time-r.elapsed)>.00001||Math.abs(last.gap-r.atRange)>.00006)throw Error('replay '+key)
 }
 for(const [key,pair] of groups){
  if(pair[120].commit===pair[240].commit)continue
  const byHz=[120,240,480,960].map(hz=>events.get([policy,hz,key].join(',')))
  if(byHz.some(g=>!g))throw Error('missing '+key)
  let i=0
  while(byHz[0][i]&&byHz[1][i]&&byHz[0][i].plan===byHz[1][i].plan&&byHz[0][i].attack===byHz[1][i].attack&&byHz[0][i].reason===byHz[1][i].reason)i++
  for(const g of byHz){
   const last=g.at(-1),e=g[i]??last
   out.push([policy,key,e.hz,last.attack?last.plan:'Idle',e.time,e.reason,e.old,e.limit,e.gap,Math.round(100000*(e.gap-e.limit))/100,+((e.remaining-1/e.hz)*1000).toFixed(3),g.filter(v=>['initial','expired','near'].includes(v.reason)).length,g.map(v=>v.plan+(v.attack?'!':'')).join('/')].join(','))
  }
 }
}
if(out.length!==65)throw Error('unexpected differences')
fs.writeFileSync(dir+'BoundarySummary.csv',out.join('\n')+'\n')
console.log(out.slice(0,33).join('\n'))
