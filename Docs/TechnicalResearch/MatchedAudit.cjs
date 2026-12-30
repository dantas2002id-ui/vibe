const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
const [header,...lines]=fs.readFileSync(dir+'Matched.csv','utf8').trim().split(/\r?\n/)
const keys=header.split(',')
const data=new Map()
for(const line of lines){
 const values=line.split(',')
 const row=Object.fromEntries(keys.map((k,i)=>[k,isNaN(+values[i])?values[i]:+values[i]]))
 const key=[row.seed,row.path,row.policy].join('/')
 if(values.length!==keys.length||data.has(key)||row.observed>720||row.observed<0||
 row.observed<720&&row.endHp*row.endBoss>0&&row.third>=0&&row.third+row.observed!==7199||
 row.hits>row.contacts||row.repeats>row.starts||row.first>row.observed||
 row.touch>row.observed||row.damage>row.observed||row.hits>0!==(row.damage>=0)||
 row.contacts>0!==(row.touch>=0)||row.starts>0!==(row.first>=0)||
 row.touch>=0&&row.touch<row.first||row.damage>=0&&row.damage<row.touch)throw Error(key)
 data.set(key,row)
}
if(data.size!==1536)throw Error('coverage')
const out=['path,policy,exposed,full,changed,starts,repeated,began,p50ms,touch,p50touchMs,hurt,death,bossDeath,start1500,touch3000,hurt6000,gainTouch,lossTouch,restrictedStartDeltaMs,restrictedTouchDeltaMs']
const same=(a,b,ks)=>ks.every(k=>a[k]===b[k])
for(const path of ['mage','weave','orbit'])for(const policy of [0,10,13,16]){
 const group=k=>Array.from({length:128},(_,i)=>data.get([1501+i,path,k].join('/')))
 const base=group(0)
 const g=group(policy).filter((r,i)=>{
  const b=base[i]
  if(!same(r,b,keys.slice(3,16))||policy===16&&!same(r,b,['first','firstMove'])||
  (r.third<0||policy>=13&&!r.adjusted)&&!same(r,b,keys.slice(3)))throw Error([r.seed,path,policy])
  return r.third>=0
 })
 const b=base.filter(r=>r.third>=0)
 const n=f=>g.filter(f).length
 const sum=k=>g.reduce((s,r)=>s+r[k],0)
 const within=(r,k,t)=>r[k]>=0&&r[k]<=t
 function median(k){
  const obs=g.map(r=>r[k]).filter(v=>v>=0).sort((a,b)=>a-b)
  return obs.length?Math.round(obs[(obs.length-1)>>1]*1000/120):''
 }
 function delta(k){
  const value=r=>r[k]<0?720:r[k]
  return Math.round(g.reduce((s,r,i)=>s+value(r)-value(b[i]),0)*1000/(120*g.length))
 }
 out.push([path,policy,g.length,n(r=>r.observed===720),n((r,i)=>!same(r,b[i],keys.slice(16))),sum('starts'),sum('repeats'),n(r=>r.first>=0),median('first'),n(r=>r.touch>=0),median('touch'),n(r=>r.damage>=0),n(r=>!r.endHp),n(r=>!r.endBoss),n(r=>within(r,'first',180)),n(r=>within(r,'touch',360)),n(r=>within(r,'damage',720)),n((r,i)=>r.touch>=0&&b[i].touch<0),n((r,i)=>r.touch<0&&b[i].touch>=0),delta('first'),delta('touch')].join(','))
}
fs.writeFileSync(dir+'MatchedSummary.csv',out.join('\n')+'\n')
console.log(out.join('\n'))
