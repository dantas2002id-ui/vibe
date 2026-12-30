const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
const [, ...rows]=fs.readFileSync(dir+'Repeat.csv','utf8').trim().split(/\r?\n/)
const groups=new Map(),seen=new Set()
for(const row of rows){
 const [m,h,p,g,l,a,n,f,s,t]=row.split(',')
 const key=[m,h,p,g,l,a].join('/')
 if(seen.has(key)||![0,1].includes(+m)||![120,240,480].includes(+h)||![0,1,2,3,4].includes(+p)||
 ![120,499,500,501].includes(+g)||![30,34,35,57,58,95,96,97,159,160,161].includes(+l)||
 !['hold','release','interrupt'].includes(a)||[f,s,t].some(x=>!['open','block','perfect'].includes(x)))throw Error(row)
 seen.add(key)
 const penalty=+g<500?Math.min(3,+p):0
 const perfect=a!=='interrupt'&&+l<[160,96,57.6,34.56][penalty]
 const ordinary=a==='hold'?'block':'open'
 const group=[m,h].join(',')
 const v=groups.get(group)||[0,0,0,0,0,0]
 v[0]++
 if(+n!==penalty)v[1]++
 if(f!==(perfect?'perfect':ordinary))v[2]++
 if(s!==ordinary)v[3]++
 if(t!==(perfect?'perfect':'block'))v[4]++
 if(f==='perfect'&&s==='perfect')v[5]++
 groups.set(group,v)
}
if(seen.size!==3960)throw Error('count')
const report=['mode,hz,total,penaltyErrors,firstErrors,secondErrors,thirdErrors,reused',...[...groups].map(([k,v])=>[k,...v].join(','))]
fs.writeFileSync(dir+'RepeatSummary.csv',report.join('\n')+'\n')
console.log(report.join('\n'))
if([...groups].some(([k,v])=>k.startsWith('1,')&&v.slice(1).some(Boolean)))throw Error('repeat mismatch')
