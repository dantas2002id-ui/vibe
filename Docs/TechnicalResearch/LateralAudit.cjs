const fs=require('fs')
const dir=__dirname+'/ComparativeResults/'
function read(path){
 const [h,...rows]=fs.readFileSync(dir+path+'.csv','utf8').trim().split(/\r?\n/)
 const keys=h.split(',')
 return rows.map(s=>Object.fromEntries(s.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])))
}
const out=['hz,mirror,time,inputX,baseX,lateralX,loadX,finalX,residualX,oldX,inputY,baseY,loadY,finalY']
for(const hz of [30,60,120])for(const f of ['','Mirror']){
 const file=f+'Aim'+hz
 const g=read(file),old=read('HipBaseline/'+file)
 const root=read('FieldSlip'+(f||'Balance')+'Online'+(hz===60?'':hz))
 if(g.length!==old.length||g.length!==root.length)throw Error(file)
 for(let i=2;i<g.length;i+=2){
  let a=g[i],b=g[i-2]
  if(a.time!==old[i].time||a.time!==root[i].time)throw Error('sync')
  if(a.time<.25)continue
  const d=k=>(a[k]-b[k])*hz
  function vel(t,k){
    let p=j=>(t[j]['hip'+k]+t[j+1]['hip'+k])*.5-(root[j]['root'+k]||0)
    return (p(i)-p(i-2))*hz
  }
  let v=vel(g,'X'),err=v-d('inputX')-d('baseX')-d('lateralX')-d('loadX')
  const row=[hz,+!!f,a.time,d('inputX'),d('baseX'),d('lateralX'),d('loadX'),v,err,vel(old,'X'),d('inputY'),d('baseY'),d('loadY'),vel(g,'Y')]
  if(!row.every(Number.isFinite))throw Error('invalid '+file)
  out.push(row.map(x=>+x.toFixed(5)).join(','))
 }
}
fs.writeFileSync(dir+'Lateral.csv',out.join('\n')+'\n')
console.log(out.filter(l=>l.startsWith('120,')&&l.includes(',6.0783')).join('\n'))
const before=read('HipBaseline/Hip').filter(r=>r.version==='current')
const after=read('Hip').filter(r=>r.version==='current')
const table=['hz,mirror,phase,oldPeak,newPeak,oldAccel,newAccel,deltaSpeed,deltaAccel']
for(const a of after){
 const b=before.find(r=>r.hz===a.hz&&r.phase===a.phase&&r.mirror===a.mirror)
 if(!b||b.version!==a.version)throw Error('phase')
 table.push([a.hz,a.mirror,a.phase,b.peakRelative,a.peakRelative,b.maxAccel,a.maxAccel,+(a.peakRelative-b.peakRelative).toFixed(4),+(a.maxAccel-b.maxAccel).toFixed(4)].join(','))
}
fs.writeFileSync(dir+'LateralComparison.csv',table.join('\n')+'\n')
if(before.length!==after.length||after.filter(a=>a.phase==='cross').length!==6)throw Error('Insufficient coverage')
for(const a of after){
 const b=before.find(r=>r.hz===a.hz&&r.phase===a.phase&&r.mirror===a.mirror)
 if(a.peakRelative>b.peakRelative+.001||a.maxAccel>b.maxAccel+.01)throw Error('Hip regression '+JSON.stringify(a))
 if(a.phase==='cross'&&a.hz>=60&&a.maxAccel>b.maxAccel*.6)throw Error('Weak attenuation')
}
console.log('LATERAL PASS')
