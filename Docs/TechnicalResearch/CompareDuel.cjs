const fs=require('node:fs');
const dir=__dirname+'/ComparativeResults/';
function read(name){
 const [head,...ls]=fs.readFileSync(dir+name+'.csv','utf8').trim().split(/\r?\n/);
 const keys=head.split(',');
 return ls.map(s=>Object.fromEntries(s.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:Number(v)])));
}
const [base,next,balance]=['FieldSlipDuel','FieldSlipDuelOnline','FieldSlipBalanceOnline'].map(read);
const path=read('ControllerRoute');
if(path.length!==1441||base.length!==next.length)throw Error('length');
for(const r of [...base,...next,...balance]){
 if(r.time<.25)continue;
 const p=path[Math.min(path.length-1,Math.round(r.time*120))];
 if(!p||r.phase!==p.phase||Math.hypot(r.rootX-p.x,r.rootZ-p.z)>.00001)throw Error(JSON.stringify([r,p]));
}
const out=['phase,mode,n,eligible,totalMm,maxMm,below,air,rootMm'];
for(const phase of new Set(path.map(x=>x.phase))){
 for(const [name,rows] of [['base',base],['online',next],['balance',balance]]){
 const all=rows.filter(r=>r.phase===phase&&r.time>.25);
 const valid=all.filter(r=>r.near>=8);
 const air=all.filter((r,i)=>i%2===0&&r.low>.012&&all[i+1].low>.012);
 const dist=path.reduce((d,p,i)=>d+(i&&p.phase===phase?Math.hypot(p.x-path[i-1].x,p.z-path[i-1].z):0),0);
 out.push([phase,name,all.length/2,valid.length,(valid.reduce((a,b)=>a+b.travel,0)*1000).toFixed(2),(Math.max(0,...valid.map(r=>r.travel))*1000).toFixed(2),all.filter(r=>r.low<-.012).length,air.length,(dist*1000).toFixed(2)].join(','));
 }
}
fs.writeFileSync(dir+'DuelSupport.csv',out.join('\n')+'\n');
console.log(out.join('\n'));

