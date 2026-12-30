const fs=require('node:fs');
const dir=__dirname+'/ComparativeResults/';
function read(file){
 const [header,...lines]=fs.readFileSync(dir+file+'.csv','utf8').trim().split(/\r?\n/);
 const keys=header.split(',');
 return lines.map(s=>Object.fromEntries(s.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])));
}
const route=read('ControllerRoute');
const out=['hz,phase,angleMax,over65Ms,settleMs,kneeMax,kneeAt,ankleSpeedAtKneePeak,rootErrorMm'];
for(const hz of [30,60,120]){
 const rows=read('FieldSlipBalanceOnline'+(hz===60?'':hz));
 const phases={};
 for(let i=2;i<rows.length;i++){
  const r=rows[i],p=rows[i-2];
  if(r.time<.25)continue;
  const tick=route[Math.min(route.length-1,Math.round(r.time*120))];
  const a=Math.abs(((r.heading-tick.yaw+540)%360)-180);
  const err=Math.hypot(r.rootX-tick.x,r.rootZ-tick.z)*1000;
  const rate=Math.abs(r.knee-p.knee)/r.dt;
  const speed=Math.hypot(r.ankleX-p.ankleX,r.ankleY-p.ankleY,r.ankleZ-p.ankleZ)/r.dt;
  (phases[r.phase]??=[]).push({a,err,rate,speed,t:r.time,dt:r.dt});
 }
 for(const [phase,group] of Object.entries(phases)){
   const worst=group.reduce((a,b)=>a.rate>b.rate?a:b);
   const late=group.filter(r=>r.a>1);
   out.push([hz,phase,Math.max(...group.map(r=>r.a)),group.filter(r=>r.a>65).reduce((n,r)=>n+r.dt*500,0),late.length?(late.at(-1).t-group[0].t+late.at(-1).dt)*1000:0,worst.rate,worst.t,worst.speed,Math.max(...group.map(r=>r.err))].map(v=>typeof v==='number'?Number(v.toFixed(3)):v).join(','));
 }
}
fs.writeFileSync(dir+'Turns.csv',out.join('\n')+'\n');
console.log(out.filter(s=>/,(pivot|face|reverse),/.test(s)).join('\n'));
