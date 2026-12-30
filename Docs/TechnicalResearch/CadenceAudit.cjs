const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
const [header,...lines]=fs.readFileSync(dir+'Cadence.csv','utf8').trim().split(/\r?\n/)
const fields=header.split(',')
const rows=new Map()
for(const line of lines){
 const vals=line.split(',')
 const r=Object.fromEntries(fields.map((k,i)=>[k,k==='result'?vals[i]:+vals[i]]))
 const key=[r.hz,r.phase,r.method,r.pressMs,r.hold].join('/')
 if(rows.has(key)||vals.length!==fields.length||fields.some(k=>k!=='result'&&!Number.isFinite(r[k]))||
  !['PARRY','DANO','BLOQUEIO'].includes(r.result)||r.display<r.clock||r.clock<=0||
  (r.result==='DANO')!==(r.hp<100)||(r.result==='PARRY')!==(r.bossPressure>0)||
  r.applied>=0&&r.method!==0&&r.applied!==r.pressMs*720||
  r.applied<0&&r.result!=='DANO')throw Error(key)
 rows.set(key,r)
}
if(rows.size!==21216)throw Error('coverage '+rows.size)
const group=(hz,phase,method,h)=>Array.from({length:221},(_,i)=>rows.get([hz,phase,method,i+640,h].join('/')))
const out=['hz,phase,method,hold,n,parry,block,damage,firstParry,lastParry,early,late,disagree120,changedPosture,appliedEarly,medianReportedMs,p95ReportedMs']
const summary=['method,hold,cases,parry,blocks,damage,early,late,unstableInputs,postureDivergence,appliedEarly,p95ReportedMs']
const q=(a,p)=>[...a].sort((a,b)=>a-b)[Math.ceil(a.length*p)-1]
for(const m of [0,1,2])for(const hold of [0,1]){
 const ref=group(120,0,m,hold)
 const all=[],unstable=new Set(),posture=new Set()
 for(const hz of [30,50,60,90,120,144,240,0])for(const phase of [0,37]){
  const g=group(hz,phase,m,hold)
  const parry=g.filter(r=>r.result==='PARRY')
  let different=0,load=0
  g.forEach((r,i)=>{
   if(r.result!==ref[i].result){different++;unstable.add(i)}
   if(r.bossPressure!==ref[i].bossPressure||r.heroPressure!==ref[i].heroPressure){load++;posture.add(i)}
   if(m===2&&(r.clock!==ref[i].clock||r.intervals!==ref[i].intervals||r.applied!==ref[i].applied))throw Error('fixed mismatch')
  })
  const report=g.map(r=>r.display/720-820)
  const n=f=>g.filter(f).length
  out.push([hz,phase,m,hold,g.length,parry.length,n(r=>r.result==='BLOQUEIO'),n(r=>r.result==='DANO'),parry[0]?.pressMs??'',parry.at(-1)?.pressMs??'',parry.filter(r=>r.pressMs<660).length,parry.filter(r=>r.pressMs>820).length,different,load,n(r=>r.applied>=0&&r.applied<r.pressMs*720),q(report,.5).toFixed(3),q(report,.95).toFixed(3)].join(','))
  all.push(...g)
 }
 if(m===2&&(unstable.size||posture.size))throw Error('cadence dependence')
 const n=f=>all.filter(f).length
 summary.push([m,hold,all.length,n(r=>r.result==='PARRY'),n(r=>r.result==='BLOQUEIO'),n(r=>r.result==='DANO'),n(r=>r.result==='PARRY'&&r.pressMs<660),n(r=>r.result==='PARRY'&&r.pressMs>820),unstable.size,posture.size,n(r=>r.applied>=0&&r.applied<r.pressMs*720),q(all.map(r=>r.display/720-820),.95).toFixed(3)].join(','))
}
fs.writeFileSync(dir+'CadenceByRate.csv',out.join('\n')+'\n')
fs.writeFileSync(dir+'CadenceSummary.csv',summary.join('\n')+'\n')
console.log(summary.join('\n'))
