const fs=require('node:fs');
const dir=__dirname+'/ComparativeResults/';
const [header,...lines]=fs.readFileSync(dir+'QueueClock.csv','utf8').trim().split(/\r?\n/);
const keys=header.split(',');
const data=lines.map(s=>Object.fromEntries(s.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])));
if(data.length!==10080||new Set(data.map(r=>[r.mode,r.pattern,r.phase,r.press,r.duration].join())).size!==10080)throw Error('matrix');
for(const [index,r] of data.entries()){
 const base=data[index%1440];
 if(['pattern','phase','press','duration'].some(k=>base[k]!==r[k])||r.mode!==Math.floor(index/1440))throw Error('ordering');
 const due=6*(r.press+Math.min(260,r.duration));
 if(r.mode>=2 && (r.at<due||r.at-due>=500||r.command!==(r.duration>=260?'Heavy':'Light')))throw Error(JSON.stringify(r));
 if(r.at<6*r.press||r.at<0||r.startAt>=0&&r.startAt<r.at)throw Error('time');
}
const out=['mode,pattern,duration,n,wrong,paused,chain,heavy,restart,lost,changes'];
for(const mode of [0,1,2,3,4,5,6])for(const pattern of [-1,0,1,2,3,4,5])for(const duration of [-1,20,245,255,260,265,280]){
 const batch=data.filter(r=>r.mode===mode&&(pattern<0||r.pattern===pattern)&&(duration<0||r.duration===duration));
 const count=f=>batch.filter(f).length;
 const change=mode===0?0:count(r=>data[(mode-1)*1440+data.indexOf(r)%1440].started!==r.started);
 out.push([mode,pattern,duration,batch.length,count(r=>r.command!==(r.duration>=260?'Heavy':'Light')),count(r=>r.paused),...['chain','heavy','restart','none'].map(k=>count(r=>r.started===k)),change].join(','));
}
fs.writeFileSync(dir+'QueueSummary.csv',out.join('\n')+'\n');
console.log(out.filter(r=>r.includes(',-1,') && (r.startsWith('0,-1,')||r.includes(',-1,-1,'))).join('\n'));

const latency=['mode,n,median,p95,max'];
for(let mode=0;mode<=6;mode++){
 const times=data.filter(r=>r.mode===mode&&r.started==='heavy').map(r=>(r.startAt-r.at)/6).sort((a,b)=>a-b);
 latency.push([mode,times.length,...[.5,.95,1].map(p=>times[Math.ceil(times.length*p)-1].toFixed(2))].join(','));
}
fs.writeFileSync(dir+'QueueLatency.csv',latency.join('\n')+'\n');
console.log(latency.join('\n'));
