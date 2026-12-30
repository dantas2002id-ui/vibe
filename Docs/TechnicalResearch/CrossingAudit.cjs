const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/';
function read(name){
 const [head,...ls]=fs.readFileSync(dir+name+'.csv','utf8').trim().split(/\r?\n/);
 const keys=head.split(',');
 return ls.map(s=>Object.fromEntries(s.split(',').map((v,i)=>[keys[i],isNaN(+v)?v:+v])));
}
const frames=read('Crossing'),audio=read('CrossingAudio');
if(frames.length!==201||audio.length!==201)throw Error('length');
const delta=(k,i)=>Math.abs(frames[i][k]-frames[i-1][k]);
const changes=frames.filter((r,i)=>i&&r.near!==frames[i-1].near);
if(changes.length!==2||changes[0].z<=changes[1].z||frames.some((f,i)=>Math.abs(f.blend-audio[i].blend)>.00001||f.z!==frames[200-i].z))throw Error('transition');
const peak=k=>Math.max(...frames.slice(1).map(r=>delta(k,r.step)));
const avg=a=>a.reduce((x,y)=>x+y,0)/a.length;
const rms=blend=>avg(audio.filter(r=>r.blend===blend).map(r=>r.rms));
const result={entry:changes[0].z,exit:changes[1].z,peakBlend:peak('blend'),peakLuma:peak('luma'),lumaReturn:Math.abs(frames[0].luma-frames.at(-1).luma),rmsOut:rms(0),rmsIn:rms(1),db:20*Math.log10(rms(1)/rms(0)),peakSignal:Math.max(...audio.map(r=>r.peak))};
console.log(result);
fs.writeFileSync(dir+'CrossingMetrics.json',JSON.stringify(result,null,2)+'\n');
