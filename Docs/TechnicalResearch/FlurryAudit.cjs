const fs=require('node:fs');
const dir=__dirname+'/ComparativeResults/';
const [head,...lines]=fs.readFileSync(dir+'FlurryClock.csv','utf8').trim().split(/\r?\n/);
const keys=head.split(',');
const map=new Map();
for(const s of lines){
 const r=Object.fromEntries(s.split(',').map((v,i)=>[keys[i],v]));
 const id=[r.hz,r.lead,r.phase,r.pulse].join(',');
 if(!map.has(id))map.set(id,[]);
 const group=map.get(id);
 if(group[r.mode])throw Error('duplicate');
 group[r.mode]=r;
}
if(map.size!==720||lines.length!==2880)throw Error('missing');
const out=['hz,lead,phase,pulse,frameOld,frameNew,stepOld,stepNew'];
for(const [id,group] of map){
 if(group.some(r=>!['PARRY','BLOQUEIO','end'].includes(r.action)||r.hp!=='100'))throw Error(id);
 out.push(id+','+group.map(r=>r.action).join(','));
}
fs.writeFileSync(dir+'FlurryPairs.csv',out.join('\n')+'\n');
for(const lead of ['-1','20','80','145','160','175']){
 const data=Array.from(map.values()).filter(g=>g[0].lead===lead && g[0].pulse!=='-1');
 const diff=(a,b)=>data.filter(g=>g[a].action!==g[b].action).length;
 console.log(lead,...[0,1,2,3].map(i=>data.filter(g=>g[i].action==='PARRY').length),diff(0,1),diff(2,3));
}
