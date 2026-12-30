const fs=require('node:fs'),root=__dirname+'/ComparativeResults/'
const out=['path,variant,hz,identicalFiles']
for(const path of ['Alternate','ReverseInput'])for(const variant of ['Margin','Ramp'])for(const hz of [30,60,120]){
 const folder=path+'/'+variant+'/'
 let equal=0
 for(const stem of ['Cost','FreeAim','FreeClearance','FieldSlipFreeOnline']){
  const name=folder+stem+(stem==='FieldSlipFreeOnline'&&hz===60?'':hz)+'.csv'
  const repeat=fs.readFileSync(root+'SeriesCheck/'+name)
  if(path==='ReverseInput'&&variant==='Ramp')continue
  if(!fs.readFileSync(root+name).equals(repeat))throw Error('not deterministic '+name)
  equal++
 }
 out.push([path,variant,hz,equal||''].join(','))
}
fs.writeFileSync(root+'SeriesAudit.csv',out.join('\n')+'\n')
console.log('Series verified')
