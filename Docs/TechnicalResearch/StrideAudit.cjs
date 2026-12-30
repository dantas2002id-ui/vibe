const fs=require('node:fs');
const dir=__dirname+'/ComparativeResults/';
const out=['variant,hz,phase,n,widthNegative,ankleBelow12cm,min3D,peakSpeed,peakAt,peakFoot,peakKneeRate,p95Speed,missedFloor,maxSlipMm'];
for(const variant of ['BeforeLimit','BalanceOnline'])for(const hz of [30,60,120]){
 const [h,...ls]=fs.readFileSync(dir+'FieldSlip'+variant+(hz===60?'':hz)+'.csv','utf8').trim().split(/\r?\n/);
 const keys=h.split(',');
 const rows=ls.map(s=>Object.fromEntries(s.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])));
 const groups={};
 for(let i=2;i<rows.length;i+=2){
  const l=rows[i],r=rows[i+1];
  if(l.time<.25)continue;
  if(l.time!==r.time||l.shoe!=='SoleLeft'||r.shoe!=='SoleRight')throw Error('pair');
  const distance=(a,b)=>Math.hypot(...['X','Y','Z'].map(axis=>a['ankle'+axis]-b['ankle'+axis]));
  const yaw=l.heading*Math.PI/180;
  const width=(r.ankleX-l.ankleX)*Math.cos(yaw)-(r.ankleZ-l.ankleZ)*Math.sin(yaw);
  const speeds=[distance(l,rows[i-2])/l.dt,distance(r,rows[i-1])/r.dt];
  const knee=Math.max(Math.abs(l.knee-rows[i-2].knee),Math.abs(r.knee-rows[i-1].knee))/l.dt;
  const slide=Math.max(...[l,r].map(x=>x.near>=8?1000*x.travel:0));
  for(const phase of [l.phase,'all'])(groups[phase]??=[]).push({time:l.time,width,distance:distance(l,r),speed:Math.max(...speeds),foot:speeds[0]>speeds[1]?'L':'R',knee,air:Math.min(l.low,r.low)>.012,slide});
 }
 for(const [phase,items] of Object.entries(groups)){
  items.sort((a,b)=>a.speed-b.speed);
  const peak=items.at(-1);
  const count=fn=>items.filter(fn).length;
  out.push([variant,hz,phase,items.length,count(x=>x.width<0),count(x=>x.distance<.12),Math.min(...items.map(x=>x.distance)),peak.speed,peak.time,peak.foot,Math.max(...items.map(x=>x.knee)),items[Math.ceil(items.length*.95)-1].speed,count(x=>x.air),Math.max(...items.map(x=>x.slide))].map(x=>typeof x==='number'?+x.toFixed(3):x).join(','));
 }
}
fs.writeFileSync(dir+'StrideComparison.csv',out.join('\n')+'\n');
console.log(out.filter(s=>s.includes(',all,')).join('\n'));
