const fs=require('node:fs');
const dir=__dirname+'/ComparativeResults/';
const out=['trial,frames,activePairs,travelMm,p95mmPerSec,peakMm,minHeightMm,penetrations,airFrames,longestAirMs'];
for(const name of ['','Plan','Online30','Online','Online120']){
 const [h,...ls]=fs.readFileSync(dir+'FieldSlip'+name+'.csv','utf8').trim().split(/\r?\n/);
 const keys=h.split(',');
 const rows=ls.map(s=>Object.fromEntries(s.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v]))).filter(r=>r.time>=.25&&r.time<25);
 let air=0,duration=0,longest=0;
 for(let i=0;i<rows.length;i+=2){
   const a=rows[i],b=rows[i+1];
   if(a.time!==b.time||a.shoe===b.shoe||a.dt<=0)throw Error('frame');
   if(Math.min(a.low,b.low)>.012){air++;duration+=a.dt;longest=Math.max(longest,duration)}else duration=0;
 }
 const active=rows.filter(x=>x.near>=8);
 const speed=active.map(x=>x.travel*1000/x.dt).sort((a,b)=>a-b);
 out.push([name||'base',rows.length/2,active.length,active.reduce((a,b)=>a+b.travel*1000,0).toFixed(2),speed[Math.ceil(.95*speed.length)-1].toFixed(2),(Math.max(...active.map(r=>r.travel))*1000).toFixed(2),(Math.min(...rows.map(r=>r.low))*1000).toFixed(2),rows.filter(r=>r.low<-.012).length,air,(longest*1000).toFixed(2)].join(','));
}
fs.writeFileSync(dir+'Support.csv',out.join('\n')+'\n');
console.log(out.join('\n'));
