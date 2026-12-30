const fs=require('node:fs');
const dir=__dirname+'/ComparativeResults/';
const read=file=>fs.readFileSync(dir+file+'.csv','utf8').trim().replace(/^\uFEFF/,'').split(/\r?\n/);
if(read('Recovery')[0]!=='hp,block,ms20,after2')throw Error('posture report');
const [head,...lines]=read('RollRecovery');
const keys=head.split(',');
const rows=lines.map(line=>Object.fromEntries(line.split(',').map((v,i)=>[keys[i],Number(v)])));
if(rows.length!==1098||new Set(rows.map(r=>[r.mode,r.hz,r.press].join())).size!==1098)throw Error('matrix');
const result=['mode,hz,n,success,firstMs,gaps,medianToSafe,p95ToSafe'];
for(const mode of [1,2,3])for(const hz of [30,60,90,120,144,240]){
 const set=rows.filter(r=>r.mode===mode&&r.hz===hz).sort((a,b)=>a.press-b.press);
 const ok=set.filter(r=>r.roll>=0);
 const times=ok.map(r=>1000*(r.safe-r.request)).sort((a,b)=>a-b);
 if(ok.some(r=>r.safe<r.roll||r.roll<r.request))throw Error('order');
 result.push([mode,hz,set.length,ok.length,ok[0].press,set.filter(r=>r.press>ok[0].press&&r.roll<0).length,...[.5,.95].map(p=>times[Math.ceil(times.length*p)-1].toFixed(2))].join(','));
}
fs.writeFileSync(dir+'RollSummary.csv',result.join('\n')+'\n');
console.log(result.join('\n'));
