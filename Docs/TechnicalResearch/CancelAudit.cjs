const fs=require('node:fs');
const dir=__dirname+'/ComparativeResults/';
const [header,...lines]=fs.readFileSync(dir+'Cancel.csv','utf8').trim().split(/\r?\n/);
const keys=header.split(',');
const data=lines.map(s=>Object.fromEntries(s.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])));
if(data.length!==2592||new Set(data.map(r=>[r.mode,r.hz,r.phase,r.cancel,r.offset].join())).size!==2592)throw Error('matrix');
const out=['mode,cancel,issued,alreadyStarted,block,roll,lost,median,p95,max'];
for(const mode of [0,1,2,3])for(const cancel of ['defend','roll','both']){
 const batch=data.filter(r=>r.mode===mode&&r.cancel===cancel);
 if(batch.some(r=>r.issued<0!==(r.outcome==='Heavy')))throw Error('uncancelled');
 const times=batch.filter(r=>r.at>=0&&r.issued>=0).map(r=>r.at-r.issued).sort((a,b)=>a-b);
 const n=batch.filter(r=>r.issued>=0).length;
 out.push([mode,cancel,n,batch.length-n,...['Block','Roll','none'].map(k=>batch.filter(r=>r.outcome===k).length),...[.5,.95,1].map(p=>times[Math.ceil(times.length*p)-1].toFixed(2))].join(','));
}
fs.writeFileSync(dir+'CancelSummary.csv',out.join('\n')+'\n');
console.log(out.join('\n'));
