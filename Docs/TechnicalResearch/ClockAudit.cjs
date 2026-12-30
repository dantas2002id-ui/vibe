const fs=require('node:fs');
const dir=__dirname+'/ComparativeResults/';
const [header,...lines]=fs.readFileSync(dir+'ImpactClock.csv','utf8').trim().split(/\r?\n/);
const keys=header.split(',');
const rows=lines.map(s=>Object.fromEntries(s.split(',').map((v,i)=>[keys[i],Number(v)])));
if(rows.length!==576)throw Error('wrong matrix');
const result=['hz,n,maxExtraMs,meanExtraMs,maxResidualMs,earlierFrames,unchangedFrames'];
for(const hz of [30,60,90,120,144,240]){
 const sample=rows.filter(x=>x.hz===hz&&x.mode===0);
 let total=0,max=0,residual=0,earlier=0;
 for(const x of sample){
   const y=rows.find(r=>r.mode===1&&r.hz===hz&&r.variant===x.variant&&r.angle===x.angle&&r.phase===x.phase);
   if(!y||!x.hit||!y.hit||x.damage!==y.damage||x.turn!==y.turn||x.age!==y.age||y.resume<0||x.resume<0||y.resume>x.resume)throw Error(JSON.stringify([x,y]));
   const extra=1000*(x.resume-x.ageAtResume-x.freeze);
   const delta=1000*(y.resume-y.ageAtResume-x.freeze);
   if(Math.abs(extra-x.discard*1000)>.003 || Math.abs(delta)>.003)throw Error(JSON.stringify([x,y]));
   total+=extra;max=Math.max(max,extra);residual=Math.max(residual,Math.abs(delta));
   if(y.resume<x.resume)earlier++;
 }
 result.push([hz,sample.length,max.toFixed(3),(total/sample.length).toFixed(3),residual.toFixed(3),earlier,sample.length-earlier].join(','));
}
fs.writeFileSync(dir+'ClockSummary.csv',result.join('\n')+'\n');
console.log(result.join('\n'));
