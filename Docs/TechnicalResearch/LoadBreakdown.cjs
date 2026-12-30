const fs=require('node:fs')
const dir=__dirname+'/ComparativeResults/'
function read(path){
 const [h,...rows]=fs.readFileSync(dir+path+'.csv','utf8').trim().split(/\r?\n/)
 const keys=h.split(',')
 return rows.map(s=>Object.fromEntries(s.split(',').map((v,i)=>[keys[i],+v])))
}
const out=['mirror,time,baseX,baseY,baseZ,extraX,extraY,extraZ,netSpeed,basePelvisY']
for(const mirror of ['','Mirror']){
 const base=read('KneeBaseline/Reach/'+mirror+'Aim120'),now=read(mirror+'Aim120')
 const root=read('FieldSlip'+(mirror||'Balance')+'Online120')
 for(let i=2;i<now.length;i+=2){
  const r=root[i]
  if(r.time<5.95||r.time>6.2)continue
  if(base[i].time!==now[i].time||now[i].time!==r.time)throw Error(i)
  const vel=rows=>['X','Y','Z'].map(k=>{
   const pos=j=>(rows[j]['hip'+k]+rows[j+1]['hip'+k])*.5-(root[j]['root'+k]||0)
   return (pos(i)-pos(i-2))*120
  })
  const a=vel(base),b=vel(now),extra=b.map((v,j)=>v-a[j])
  if(!Number.isFinite(Math.hypot(...a,...b)))throw Error(i)
  out.push([+!!mirror,r.time,...a,...extra,Math.hypot(...b),120*(base[i].pelvis-base[i-2].pelvis)].map(v=>+v.toFixed(4)).join(','))
 }
}
fs.writeFileSync(dir+'LoadBreakdown.csv',out.join('\n')+'\n')
