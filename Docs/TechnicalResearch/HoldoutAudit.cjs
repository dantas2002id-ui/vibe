const fs=require('fs'),dir=__dirname+'/ComparativeResults/'
function read(file){
 const [h,...ls]=fs.readFileSync(dir+file+'.csv','utf8').trim().split(/\r?\n/)
 const fields=h.split(',')
 return ls.map(s=>Object.fromEntries(s.split(',').map((v,i)=>[fields[i],isNaN(+v)?v:+v])))
}
const a=read('Holdout'),b=read('Holdout7')
if(a.length!==10240||b.length!==a.length)throw Error('length')
const out=['set,rule,n,rush,previousRush,repeated,changedPlan,timeouts,meanCappedMs,differentStep']
const keys=['hz','range','path','pressure','prior','seed','first']
for(let i=0;i<a.length;i++){
 if(keys.some(k=>a[i][k]!==b[i][k]))throw Error('pair')
}
for(const set of ['all','close','still','retreat','cross','mage','neutral','press','both','risk']){
 for(const rows of [a,b]){
  const g=rows.filter(r=>set==='all'||r.path===set||r.pressure===set)
  const t=g.filter(r=>r.hz===120),u=g.filter(r=>r.hz===240)
  if(t.length!==u.length||!t.length)throw Error(set)
  let different=0
  t.forEach((r,i)=>{
    if(keys.slice(1).some(k=>r[k]!==u[i][k]))throw Error('frequency match')
    if(r.commit!==u[i].commit)different++
  })
  const count=f=>t.filter(f).length
  out.push([set,rows===a?'current':'firstOnly',t.length,count(r=>r.commit==='Rush'),count(r=>r.prior==='Rush'),count(r=>r.prior==='Rush'&&r.commit==='Rush'),count(r=>r.commit!=='Idle'&&r.first!==r.commit),count(r=>r.commit==='Idle'),+(t.reduce((s,r)=>s+r.elapsed,0)*1000/t.length).toFixed(2),different].join(','))
 }
}
fs.writeFileSync(dir+'HoldoutSummary.csv',out.join('\n')+'\n')
console.log(out.slice(0,3).join('\n'))
const paired=['hz,bothIdle,onlyCurrentIdle,onlyProposalIdle,changed,repeatPrevented,repeatAdded']
for(const hz of [120,240]){
 let count=f=>a.filter((r,i)=>r.hz===hz&&f(r.commit,b[i].commit,r.prior)).length
 paired.push([hz,count((x,y)=>x==='Idle'&&y==='Idle'),count((x,y)=>x==='Idle'&&y!=='Idle'),count((x,y)=>x!=='Idle'&&y==='Idle'),count((x,y)=>x!==y),count((x,y,l)=>l==='Rush'&&x===l&&y!==l),count((x,y,l)=>l==='Rush'&&x!==l&&y===l)].join(','))
}
fs.writeFileSync(dir+'HoldoutPairs.csv',paired.join('\n')+'\n')
console.log(paired.join('\n'))
