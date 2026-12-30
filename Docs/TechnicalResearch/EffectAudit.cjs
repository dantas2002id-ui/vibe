const fs=require('node:fs');
const dir=__dirname+'/ComparativeResults/';
for(const run of ['','Left','Block','Root','Back','Front']){
const [line,...lines]=fs.readFileSync(dir+'Effects'+run+'.csv','utf8').trim().split(/\r?\n/);
const keys=line.split(',');
const data=lines.map(s=>Object.fromEntries(s.split(',').map((v,i)=>[keys[i],+v])));
if(data.length!==243||new Set(data.map(r=>r.after+':'+r.mask)).size!==243)throw Error('coverage');
const base=data.filter(x=>!x.mask);
const group=m=>data.filter(r=>r.mask===m);
for(const r of data){
 const b=base[r.after/3];
 if(!b||['tick','hp','posture','boss','pulse'].some(k=>b[k]!==r[k]))throw Error('state');
 if(r.mask===8&&(r.changed||r.handSD!==b.handSD||r.bladeSD!==b.bladeSD))throw Error('repeat');
}
const result=['mask,screenPeak,handPeak,bladePeak,handLoss,bladeLoss,handClearMs,bladeClearMs'];
for(let m=0;m<8;m++){
 const rows=group(m);
 const max=fn=>Math.max(...rows.map(fn));
 const loss=(part,r,i)=>1-r[part+'SD']/Math.max(.001,base[i][part+'SD']);
 function clear(part){
   const failed=rows.slice(0,20).map((r,i)=>r[part+'Changed']>51||Math.abs(loss(part,r,i))>.1);
   const n=failed.lastIndexOf(true)+1;
   return n<=17?n*25:'unresolved';
 }
 result.push([m,...[max(r=>r.changed/147456),max(r=>r.handChanged/1024),max(r=>r.bladeChanged/1024),...['hand','blade'].map(part=>max((r,i)=>loss(part,r,i)))].map(v=>(v*100).toFixed(2)),clear('hand'),clear('blade')].join(','));
}
fs.writeFileSync(dir+'Effect'+run+'Summary.csv',result.join('\n')+'\n');
console.log(run||'base',result[5],result[8]);
console.log(base.filter((r,i)=>i===0||r.posture!==base[i-1].posture).map(r=>[r.tick,r.posture,r.boss]));

}
