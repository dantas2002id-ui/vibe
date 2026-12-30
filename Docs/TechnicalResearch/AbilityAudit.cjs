const fs=require('node:fs');
const dir=__dirname+'/ComparativeResults/';
const [, ...ls]=fs.readFileSync(dir+'AbilityCost.csv','utf8').trim().split(/\r?\n/);
const rows=ls.map(line=>line.split(',').map(Number));
if(rows.length!==96)throw Error('length');
const report=['agents,split,microsecondsPerStepMedian,max,allocatedMax,damage'];
for(const n of [2,16,128,1024]){
 for(let i=0;i<12;i++){
   const pair=rows.filter(r=>r[0]===n&&r[2]===i);
   if(pair.length!==2||pair[0][6]!==pair[1][6]||pair[0][3]===pair[1][3])throw Error('pair');
 }
 for(const split of [0,1]){
  const set=rows.filter(r=>r[0]===n&&r[3]===split);
  const time=set.map(r=>r[4]*1000/r[1]).sort((a,b)=>a-b);
  report.push([n,split,((time[5]+time[6])/2).toFixed(4),time[11].toFixed(4),Math.max(...set.map(r=>r[5])),set[0][6]].join(','));
 }
}
fs.writeFileSync(dir+'AbilitySummary.csv',report.join('\n')+'\n');
console.log(report.join('\n'));
