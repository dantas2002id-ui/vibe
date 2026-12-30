const fs=require('node:fs');
const dir=__dirname+'/ComparativeResults/';
const file=process.argv[2]||'FieldSlip';
if(!/^FieldSlip\w*$/.test(file))throw Error('name');
const [head,...lines]=fs.readFileSync(dir+file+'.csv','utf8').trim().split(/\r?\n/);
const keys=head.split(',');
const rows=lines.map(s=>Object.fromEntries(s.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])));
const duel=file.includes('Duel');
if((!duel&&new Set(rows.map(r=>r.phase)).size!==19)||rows.length<(duel?1400:1490)||rows.some(r=>r.dt<=0||r.count!==128))throw Error('coverage');
const out=['phase,n,valid,sumMm,p95Mm,maxMm,worstTime,below12mm,worstYmm,noSupport'];
const rounded=n=>Number(n.toFixed(2));
for(const phase of new Set(rows.map(r=>r.phase))){
 const all=rows.filter(r=>r.phase===phase&&(!duel||r.time>.25));if(!all.length)continue;
 const stable=all.filter(r=>r.near>=8).sort((a,b)=>a.travel-b.travel);
 const worst=stable.at(-1);
 const noFloor=all.filter((r,i)=>i%2===0&&r.low>.012&&all[i+1].low>.012).length;
 out.push([phase,all.length,stable.length,rounded(stable.reduce((a,b)=>a+b.travel,0)*1000),rounded((stable[Math.ceil(stable.length*.95)-1]?.travel||0)*1000),rounded((worst?.travel||0)*1000),worst?.time,all.filter(r=>r.low<-.012).length,rounded(Math.min(...all.map(r=>r.low))*1000),noFloor].join(','));
}
fs.writeFileSync(dir+file+'Summary.csv',out.join('\n')+'\n');
console.log(out.join('\n'));

