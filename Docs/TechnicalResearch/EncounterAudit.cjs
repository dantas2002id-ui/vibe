const fs=require('node:fs')
const dir=__dirname+'/ComparativeResults/'
const [h,...lines]=fs.readFileSync(dir+'Encounters.csv','utf8').trim().split(/\r?\n/)
const keys=h.split(',')
const rows=lines.map(line=>Object.fromEntries(line.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])))
if(rows.length!==384)throw Error('coverage')
const seen=new Set()
let mismatch=0
for(let i=0;i<rows.length;i+=2){
 const a=rows[i],b=rows[i+1],key=a.path+a.seed
 if(a.path!==b.path||a.seed!==b.seed||a.rule!==0||b.rule!==7||seen.has(key))throw Error('pair')
 seen.add(key)
 if(!b.extensions && keys.some(k=>k!=='rule'&&a[k]!==b[k]))mismatch++
 for(const r of [a,b]){
  if(r.radius>7.1001||r.contacts!==r.damaging+r.blocks+r.parries+r.other||r.frames>7200||r.hp*r.bossHp>0&&r.frames!==7200||r.repeated>r.priorRush)throw Error(key)
 }
}
const out=['path,rule,n,extendedFights,extensions,seconds,starts,contacts,damaging,blocks,parries,other,rush,afterRush,repeats,playerDeaths,bossDeaths,timeouts,third,responded,responseMedianMs,gapP95Ms']
const q=(x,p)=>x.sort((a,b)=>a-b)[Math.ceil(p*x.length)-1]??-1
for(const path of ['advance','cross','mage','all'])for(const rule of [0,7]){
 const g=rows.filter(r=>r.rule===rule&&(path==='all'||r.path===path))
 const sum=k=>g.reduce((s,r)=>s+r[k],0)
 const n=f=>g.filter(f).length
 const millis=(k,p)=>Math.round(q(g.map(r=>r[k]).filter(v=>v>=0),p)*1000/120)
 out.push([path,rule,g.length,n(r=>r.extensions),sum('extensions'),+(sum('frames')/120).toFixed(2),...['starts','contacts','damaging','blocks','parries','other','rush','priorRush','repeated'].map(sum),n(r=>!r.hp),n(r=>!r.bossHp),n(r=>r.hp&&r.bossHp),n(r=>r.third>=0),n(r=>r.response>=0),sum('response')===-g.length?'':millis('response',.5),millis('maxGap',.95)].join(','))
}
fs.writeFileSync(dir+'EncounterSummary.csv',out.join('\n')+'\n')
console.log(out.join('\n'),'mismatch',mismatch)
if(mismatch)throw Error('unexplained change')
