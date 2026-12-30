const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
function read(name){
 const [h,...ls]=fs.readFileSync(dir+name+'.csv','utf8').trim().split(/\r?\n/)
 const keys=h.split(',')
 return ls.map(l=>Object.fromEntries(l.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])))
}
const all=[...read('Encounters'),...read('EncounterRange'),...read('EncounterPaths')]
const out=['path,rule,n,atWallPct,repeated,wallRepeat,repeatContact,far,farContact,rush,rushContact,attacksPerMin,hitsPerMin,timeout,pressure,answered,p50ms,sharedResponses,pairedMeanDelayMs,restrictedSec,nextAttackN,nextAttackMs,within1500,pairedHitsDelta,pairedHitsLow,pairedHitsHigh']
for(const path of ['mage','weave','orbit']){
const data=all.filter(r=>r.path===path)
const base=new Map(data.filter(r=>!r.rule).map(r=>[r.seed,r]))
for(const rule of [...new Set(data.map(r=>r.rule))]){
 const g=data.filter(r=>r.rule===rule)
 if(g.length!==base.size||g.some(r=>!base.has(r.seed)||r.repeatHit>r.repeated||r.rushHit>r.rush||r.radius>7.1001||r.wall>r.frames))throw Error(rule)
 const sum=k=>g.reduce((s,r)=>s+r[k],0)
 const delay=g.filter(r=>r.response>=0).map(r=>r.response).sort((a,b)=>a-b)
 const both=g.filter(r=>r.response>=0&&base.get(r.seed).response>=0)
 const diff=both.reduce((s,r)=>s+r.response-base.get(r.seed).response,0)
 const post=g.filter(r=>r.nextAfter>=0).map(r=>r.nextAfter).sort((a,b)=>a-b)
 const diffs=g.map(r=>7200*(r.damaging/r.frames-base.get(r.seed).damaging/base.get(r.seed).frames))
 const avg=diffs.reduce((a,b)=>a+b,0)/diffs.length
 let state=5217
 const samples=Array.from({length:2000},()=>{
  let s=0
  for(let i=0;i<diffs.length;i++){state=(Math.imul(state,1664525)+1013904223)>>>0;s+=diffs[Math.floor(state/4294967296*diffs.length)]}
  return s/diffs.length
 }).sort((a,b)=>a-b)
 out.push(path+','+rule+','+[g.length,100*sum('wall')/sum('frames'),...['repeated','repeatWall','repeatHit','repeatFar','repeatFarHit','rush','rushHit'].map(sum),sum('starts')*7200/sum('frames'),sum('damaging')*7200/sum('frames'),g.filter(r=>r.hp*r.bossHp>0).length,g.filter(r=>r.third>=0).length,delay.length,delay[Math.floor((delay.length-1)/2)]*1000/120,both.length,diff*1000/(120*both.length),sum('frames')/120/g.length,post.length,post[Math.floor((post.length-1)/2)]*1000/120,post.filter(v=>v<=180).length,avg,samples[49],samples[1949]].map(x=>+x.toFixed(2)).join(','))
}
}
fs.writeFileSync(dir+'RangeSummary.csv',out.join('\n')+'\n')
console.log(out.join('\n'))
