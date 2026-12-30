const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
const lines=fs.readFileSync(dir+'Micro.csv','utf8').trim().split(/\r?\n/).slice(1)
const seen=new Set(),groups={}
for(const l of lines){
 const [id,offset,speed,hz,rule,t,x,z,hp]=l.split(',').map(Number)
 const key=[id,hz,rule].join(','),pair=key+','+offset
 if(seen.has(pair)||(hp<100)!==(t>=0)||!Number.isFinite(x+z+t+speed))throw Error(pair)
 seen.add(pair)
 const u=speed*4.6,dt=(t<0?413273:t)/720000
 const travel=u*(dt-.5*u/43)
 const err=1000*(Math.hypot(x,z)-travel)
 ;(groups[key]??=[]).push({offset,t,err})
}
if(lines.length!==630||Object.keys(groups).length!==30)throw Error('coverage')
const out=['id,hz,rule,hits,zeroContact,zeroErrorMm,peakAbsErrorMm']
for(const [k,rows] of Object.entries(groups)){
 if(rows.length!==21)throw Error(k)
 const mid=rows.find(r=>r.offset===0)
 out.push([k,rows.filter(r=>r.t>=0).length,mid.t<0?-1:+(mid.t/720).toFixed(4),+mid.err.toFixed(4),+Math.max(...rows.map(r=>Math.abs(r.err))).toFixed(4)].join(','))
}
fs.writeFileSync(dir+'MicroSummary.csv',out.join('\n')+'\n')
console.log(out.join('\n'))
