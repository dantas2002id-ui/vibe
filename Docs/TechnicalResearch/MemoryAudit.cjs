const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
for(const study of ['Memory','Observed']){
const observed=study==='Observed'
const [header,...lines]=fs.readFileSync(dir+(observed?'Observed.csv':'MemoryTrial.csv'),'utf8').trim().split(/\r?\n/)
const fields=header.split(',')
const rows=new Map()
for(const l of lines){
 const vals=l.split(',')
 const r=Object.fromEntries(fields.map((k,i)=>[k,k==='path'?vals[i]:Number(vals[i])]))
 const key=[r.path,r.rule,r.seed].join('/')
 if(rows.has(key)||vals.length!==fields.length||fields.some(k=>k!=='path'&&!Number.isFinite(r[k])))throw Error(key)
 if(r.frames<=0||r.frames>7200||r.hp*r.bossHp>0&&r.frames!==7200||r.radius>7.1001||
 r.contacts!==r.damaging+r.blocks+r.parries+r.other||r.rushHit>r.rush||r.repeatHit>r.repeated||
 r.repeated>r.priorRush||r.wall>r.frames||r.repeatWall>r.repeated||r.repeatFarHit>r.repeatFar||
 r.third>=0&&r.casts<3||r.third<0&&(r.response>=0||r.nextAfter>=0)||r.rule===10&&(r.response>=0||r.pressureStarts))throw Error(key)
 rows.set(key,r)
}
if(rows.size!==(observed?768:960))throw Error('coverage')
const out=['path,rule,affected,casts,third,answered,nextMs,atWallPct,rush,prior,repeated,wallRepeat,repeatHit,rushHit,hitsMin,deaths,bossDeaths,timeouts,deltaHitsMin,lo,hi']
const mean=a=>a.reduce((x,y)=>x+y,0)/a.length
for(const path of ['mage','weave','orbit'])for(const rule of (observed?[0,11,12,13]:[0,7,8,9,10])){
 const group=k=>Array.from({length:64},(_,i)=>rows.get([path,k,(observed?1001:701)+i].join('/')))
 const g=group(rule),b=group(0)
 const sum=k=>g.reduce((s,r)=>s+r[k],0)
 const n=f=>g.filter(f).length
 const affected=n((r,i)=>fields.some(k=>k!=='rule'&&r[k]!==b[i][k]))
 if(g.some((r,i)=>(rule===7&&!r.extensions||[8,9,11,12,13].includes(rule)&&!r.adjusted)&&fields.some(k=>k!=='rule'&&r[k]!==b[i][k])))throw Error('inactive rule changed game')
 const next=g.filter(r=>r.nextAfter>=0).map(r=>r.nextAfter).sort((x,y)=>x-y)
 const dif=g.map((r,i)=>7200*(r.damaging/r.frames-b[i].damaging/b[i].frames))
 let state=2871
 const samples=Array.from({length:4000},()=>mean(g.map(()=>{
  state=(Math.imul(state,1664525)+1013904223)>>>0
  return dif[state>>>26]
 }))).sort((x,y)=>x-y)
 out.push([path,rule,...[affected,sum('casts'),n(r=>r.third>=0),next.length,next[(next.length-1)>>1]*1000/120,100*sum('wall')/sum('frames'),...['rush','priorRush','repeated','repeatWall','repeatHit','rushHit'].map(sum),7200*sum('damaging')/sum('frames'),n(r=>r.hp<=0),n(r=>r.bossHp<=0),n(r=>r.hp*r.bossHp>0),mean(dif),samples[99],samples[3899]].map(x=>Number.isFinite(x)?+x.toFixed(2):'')].join(','))
}
fs.writeFileSync(dir+study+'Summary.csv',out.join('\n')+'\n')
console.log(out.join('\n'))

}
