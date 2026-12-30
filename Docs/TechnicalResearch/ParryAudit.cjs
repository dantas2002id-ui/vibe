const fs=require('fs'),dir=__dirname+'/ComparativeResults/'
for(const ordered of [false,true]){
const [h,...lines]=fs.readFileSync(dir+(ordered?'ParryOrdered':'ParryTiming')+'.csv','utf8').trim().split(/\r?\n/)
const keys=h.split(',')
const groups=new Map(),seen=new Set()
if(lines.length!==14160)throw Error('size')
for(const line of lines){
 const r=Object.fromEntries(line.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v]))
 const id=[r.hz,r.phase,r.prior,r.held].join(',')
 if(seen.has(id+','+r.lead)||r.contact<820||r.contact>820+1000/r.hz+.001)throw Error(line)
 seen.add(id+','+r.lead)
 const expected=r.feedback==='parry'?[0,true]:r.feedback==='block'?[0,false]:[28,false]
 if(r.damage!==expected[0]||(r.bossPosture>0)!==expected[1])throw Error(line)
 if(!groups.has(id))groups.set(id,[])
 groups.get(id).push(r)
}
const output=['hz,phase,prior,held,earliestInputMs,latestInputMs,parries,blocks,damaged,lateAccepted,priorOnly,windowMs']
for(const [id,g] of groups){
 const eligible=g.filter(r=>r.issued>=0&&r.feedback==='parry')
 if(g.length!==59||!eligible.length)throw Error(id)
 const lead=eligible.map(r=>r.lead)
 const windows=new Set(g.filter(r=>r.issued>=0).map(r=>r.window))
 if(windows.size!==1)throw Error('window '+id)
 const count=f=>g.filter(f).length
 output.push([id,Math.max(...lead),Math.min(...lead),eligible.length,count(r=>r.feedback==='block'),count(r=>r.feedback==='damage'),eligible.filter(r=>r.lead<0).length,count(r=>r.issued<0&&r.feedback==='parry'),+([...windows][0]*1000).toFixed(2)].join(','))
}
fs.writeFileSync(dir+(ordered?'ParryOrderedWindows':'ParryWindows')+'.csv',output.join('\n')+'\n')
console.log(output.filter(l=>l.includes(',0,0,False,')).join('\n'))
}
const summary=['ordered,hz,prior,minEarly,maxEarly,minLate,maxLate,lateFinal,priorOnly,windowMs']
for(const ordered of [false,true]){
 const [, ...raw]=fs.readFileSync(dir+(ordered?'ParryOrderedWindows':'ParryWindows')+'.csv','utf8').trim().split(/\r?\n/)
 const a=raw.map(s=>s.split(','))
 for(const hz of [30,60,90,120,144,240])for(let n=0;n<=4;n++){
  const g=a.filter(r=>+r[0]===hz&&+r[2]===n&&r[3]==='False')
  if(g.length!==4)throw Error('phases')
  const col=k=>g.map(r=>+r[k])
  const range=k=>[Math.min(...col(k)),Math.max(...col(k))]
  const sum=k=>col(k).reduce((x,y)=>x+y,0)
  if(ordered&&sum(9)>0)throw Error('late input')
  if(col(11).some(x=>Math.abs(x-[160,96,57.6,34.56,160][n])>.01))throw Error('window')
  summary.push([+ordered,hz,n,...range(4),...range(5),sum(9),sum(10),+g[0][11]].join(','))
 }
}
fs.writeFileSync(dir+'ParryComparison.csv',summary.join('\n')+'\n')
console.log('PARRY AUDIT PASS')
