const fs=require('node:fs');
const dir=__dirname+'/ComparativeResults/';
const results=['hz,phase,frames,ankle95,ankleMax,ankleAt,kneeMaxDegSec,handMax,handAt,minWidth,air,below,peakSlideMm,swayPeak'];
for(const hz of [30,60,120]){
 const [header,...lines]=fs.readFileSync(dir+'FieldSlipBalanceOnline'+(hz===60?'':hz)+'.csv','utf8').trim().split(/\r?\n/);
 const keys=header.split(',');
 const data=lines.map(s=>Object.fromEntries(s.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])));
 if(data.length<23*hz||!keys.includes('ankleX'))throw Error(hz);
 const phases={};
 for(let i=2;i<data.length;i++){
   const now=data[i],last=data[i-2],other=data[i%2?i-1:i+1];
   if(now.time<.25)continue;
   if(now.shoe!==last.shoe||other.time!==now.time||now.dt<=0)throw Error(i);
   const speed=k=>Math.hypot(...['X','Y','Z'].map(a=>now[k+a]-last[k+a]))/now.dt;
   const yaw=now.heading*Math.PI/180;
   const width=((now.ankleX-other.ankleX)*Math.cos(yaw)-(now.ankleZ-other.ankleZ)*Math.sin(yaw))*(now.shoe==='SoleLeft'?-1:1);
   (phases[now.phase]??=[]).push({time:now.time,ankle:speed('ankle'),hand:speed('hand'),knee:Math.abs(now.knee-last.knee)/now.dt,width,air:now.low>.012&&other.low>.012,below:now.low<-.012,slide:now.near>=8?now.travel*1000:0,sway:Math.hypot(now.swayX,now.swayZ)});
 }
 for(const [phase,rows] of Object.entries(phases)){
   const sorted=k=>rows.slice().sort((a,b)=>a[k]-b[k]);
   const max=k=>sorted(k).at(-1);
   results.push([hz,phase,rows.length/2,sorted('ankle')[Math.ceil(rows.length*.95)-1].ankle,max('ankle').ankle,max('ankle').time,max('knee').knee,max('hand').hand,max('hand').time,sorted('width')[0].width,rows.filter(r=>r.air).length/2,rows.filter(r=>r.below).length,max('slide').slide,max('sway').sway].map(v=>typeof v==='number'?Number(v.toFixed(4)):v).join(','));
 }
}
fs.writeFileSync(dir+'Joints.csv',results.join('\n')+'\n');
console.log(results.filter(s=>s.startsWith('60,')).join('\n'));
