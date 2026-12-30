const fs=require('node:fs'),base=__dirname+'/ComparativeResults/'
function select(file){
 const data=fs.readFileSync(base+file+'.csv','utf8').trim().split(/\r?\n/).slice(1).map(line=>line.split(','))
 const index=new Map()
 const key=r=>r.slice(1,7).join(',')
 for(const r of data)if(r[0]==='120')index.set(key(r),r)
 const rows=[]
 for(const r of data)if(r[0]==='240'){
  const p=index.get(key(r))
  if(!p)throw Error(key(r))
  if(p[7]!==r[7])rows.push([key(r),p[7],r[7],p[9],r[9],p[10],r[10]].join(','))
 }
 return rows
}
const a=select('Holdout'),b=select('Holdout7')
if(a.length!==8||a.join()!==b.join())throw Error('divergent pairs')
fs.writeFileSync(base+'FrequencyCases.csv',['range,path,pressure,prior,seed,first,attack120,attack240,time120,time240,range120,range240',...a].join('\n')+'\n')
console.log('FREQUENCY CASES PASS',a.length)
