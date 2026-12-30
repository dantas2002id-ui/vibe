const fs=require('node:fs');
const dir=__dirname+'/ComparativeResults/';
const [header,...data]=fs.readFileSync(dir+'Crossings.csv','utf8').replace(/^\uFEFF/,'').trim().split(/\r?\n/);
const keys=header.split(',');
const rows=data.map(line=>Object.fromEntries(line.split(',').map((v,i)=>[keys[i],Number(v)])));
if(rows.length!==1500||rows.some(row=>keys.some(k=>!Number.isFinite(row[k]))))throw Error('invalid');
const out=['hz,attack,group,test,n,tp,fp,fn,earlyOver5ms,medianMs,p95Ms'];
for(const hz of [30,60,120])for(const attack of [0,1,2,3,4])for(const group of ['moving','standing']){
 const set=rows.filter(r=>r.hz===hz&&(!attack||r.attack===attack)&&(r.speed===0)===(group==='standing'));
 for(const test of keys.slice(6,12)){
   let fp=0,fn=0;const times=[];
   for(const r of set){
     if(r.reference>=0 && r[test]>=0)times.push((r[test]-r.reference)*1000);
     else if(r.reference>=0)fn++;
     else if(r[test]>=0)fp++;
   }
   times.sort((a,b)=>a-b);
   const percentile=p=>times[Math.ceil(times.length*p)-1]?.toFixed(2);
   out.push([hz,attack,group,test,set.length,times.length,fp,fn,times.filter(t=>t< -5).length,percentile(.5),percentile(.95)].join(','));
 }
}
fs.writeFileSync(dir+'CrossingSummary.csv',out.join('\n')+'\n');
console.log(out.filter(x=>x.includes(',0,moving,')).join('\n'));

