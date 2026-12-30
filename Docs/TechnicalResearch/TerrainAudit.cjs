const fs=require('node:fs')
const dir=__dirname+'/ComparativeResults/'
function read(name){
 const [h,...rows]=fs.readFileSync(dir+name+'.csv','utf8').trim().split(/\r?\n/)
 const keys=h.split(',')
 return rows.map(s=>Object.fromEntries(s.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])))
}
const out=['variant,hz,phase,frames,contactPairs,slideMm,peakSlideMm,lowMm,under,air,maxAirMs,maxErrorMm,unresolved']
for(const hz of process.argv.slice(2).length?process.argv.slice(2).map(Number):[30,60,120]){
 for(const variant of ['','Terrain']){
  const g=read('FieldSlip'+variant+'Online'+(hz===60?'':hz))
  const aim=variant?read('TerrainAim'+hz):null, gap=variant?read('TerrainClearance'+hz):null
  if(g.length<49*hz||aim&&(aim.length!==g.length||gap.length*2!==g.length))throw Error('counts')
  const phases={}
  for(let i=0;i<g.length;i+=2){
   const a=g[i],b=g[i+1]
   if(a.time<.25||a.time>=25)continue
   if(a.time!==b.time||a.shoe===b.shoe||aim&&(aim[i].time!==a.time||gap[i/2].time!==a.time))throw Error('sync')
   for(const k of [a.phase,'all']){
    const x=phases[k]??={n:0,pairs:0,sum:0,peak:0,low:Infinity,under:0,air:0,d:0,max:0,err:0,gaps:0}
    x.n++
    if(Math.min(a.low,b.low)>.012){x.air++;x.d+=1000*a.dt;x.max=Math.max(x.max,x.d)}else x.d=0
    for(const r of [a,b]){
     if(r.near>=8){x.pairs++;x.sum+=1000*r.travel;x.peak=Math.max(x.peak,1000*r.travel)}
     x.low=Math.min(x.low,r.low*1000)
     if(r.low<-.012)x.under++
    }
    if(aim){
     x.err=Math.max(x.err,1000*aim[i].ankleError,1000*aim[i+1].ankleError)
     if(gap[i/2].sweptMm<=0)x.gaps++
    }
   }
  }
  for(const [k,x] of Object.entries(phases))out.push([variant||'original',hz,k,x.n,x.pairs,x.sum,x.peak,x.low,x.under,x.air,x.max,aim?x.err:'',gap?x.gaps:''].map(v=>typeof v==='number'?+v.toFixed(3):v).join(','))
 }
}
fs.writeFileSync(dir+'Terrain.csv',out.join('\n')+'\n')
console.log(out.filter(l=>l.includes(',all,')).join('\n'))
