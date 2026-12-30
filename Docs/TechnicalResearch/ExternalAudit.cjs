const fs=require('node:fs');
const dir=__dirname+'/ComparativeResults/';
const [header,...lines]=fs.readFileSync(dir+'ExternalDefense.csv','utf8').trim().split(/\r?\n/);
const keys=header.split(',');
const data=lines.map(s=>Object.fromEntries(s.split(',').map((v,i)=>[keys[i],v==='damage'||v==='PARRY'?v:Number(v)])));
if(data.length!==2040||new Set(data.map(r=>[r.mode,r.hz,r.phase,r.press].join())).size!==2040)throw Error('matrix');
for(const r of data)if(r.first<=0||r.second<=r.first||r.release-r.press!==24||r.hp!==(r.result==='damage'?89:100))throw Error(JSON.stringify(r));
const out=['press,original,clock,split,clockChanges,splitChanges'];
for(const press of new Set(data.map(r=>r.press))){
 const a=data.filter(r=>r.press===press);
 const sets=[0,1,2].map(m=>a.filter(r=>r.mode===m).sort((x,y)=>x.hz-y.hz||x.phase-y.phase));
 const changes=i=>sets[i].filter((r,k)=>r.result!==sets[i+1][k].result).length;
 out.push([press,...sets.map(set=>set.filter(r=>r.result==='PARRY').length),changes(0),changes(1)].join(','));
}
fs.writeFileSync(dir+'ExternalSummary.csv',out.join('\n')+'\n');
console.log(out.join('\n'));
const controls=data.filter(r=>r.mode===3);
const delta=controls.map(r=>{
 const match=m=>data.find(x=>x.mode===m && x.hz===r.hz && x.phase===r.phase && x.press===r.press);
 const plain=match(4),active=match(2);
 if(plain.hp!==89||r.hp!==89||!active)throw Error('control');
 return [r.hz,r.phase,r.press,r.second,plain.second,active.second];
});
fs.writeFileSync(dir+'ExternalControls.csv',['hz,phase,press,splitNoTap,plainNoTap,splitTap',...delta.map(x=>x.join(','))].join('\n')+'\n');
console.log('split shift',delta.filter(x=>x[3]!==x[4]).length,'tap shift',delta.filter(x=>x[3]!==x[5]).length);
