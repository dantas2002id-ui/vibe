const fs=require('fs'),dir=__dirname+'/ComparativeResults/'
const initial=new Map()
const totals=['policy,pressure,prior,n,firstRush,finalRush,switched,timeout,meanTimeCapped,heavy,thrust,flurry']
for(const policy of [0,1,2,3,4,5,6,7]){
const [head,...lines]=fs.readFileSync(dir+'Pursuit'+(policy||'')+'.csv','utf8').trim().split(/\r?\n/)
const fields=head.split(','),groups=new Map(),paired=new Map(),intent=new Map()
if(lines.length!==30720)throw Error('size')
let diverge=0;const splits=['range,path,pressure,prior,seed,attack60,attack120,time60,time120']
for(const line of lines){
 const a=Object.fromEntries(line.split(',').map((v,i)=>[fields[i],isNaN(+v)?v:+v]))
 const id=[a.hz,a.range,a.path,a.pressure,a.prior].join(',')
 const pair=[a.range,a.path,a.pressure,a.prior,a.seed].join('/')
 const choice=[a.range,a.pressure,a.prior,a.seed].join('/')
 if(!policy)initial.set(choice,a.first)
 if(initial.get(choice)!==a.first)throw Error(choice)
 if(intent.has(choice)&&intent.get(choice)!==a.first)throw Error('plan mismatch')
 intent.set(choice,a.first)
 if(a.hz===60)paired.set(pair,a)
 else if(paired.get(pair).commit!==a.commit){diverge++;const b=paired.get(pair);splits.push([a.range,a.path,a.pressure,a.prior,a.seed,b.commit,a.commit,b.elapsed,a.elapsed].join(','))}
 if(!groups.has(id))groups.set(id,[])
 groups.get(id).push(a)
 const limit={Heavy:2.35,Thrust:3.65,Rush:5.68,Flurry:2.08,Idle:Infinity}
 if(!(a.atRange<=limit[a.commit]+.0001)||a.replans<0||a.first==='Idle')throw Error(line)
}
const out=['hz,range,path,pressure,prior,n,replanned,switched,timeout,heavy,thrust,rush,series,median,p95,rushFirst,walkMedian']
for(const [id,g] of groups){
 if(new Set(g.map(x=>x.seed)).size!==128)throw Error('seed')
 const count=f=>g.filter(f).length
 const quant=(k,p)=>{const times=g.filter(x=>x.commit!=='Idle').map(x=>x[k]).sort((a,b)=>a-b);return times[Math.ceil(times.length*p)-1]??''}
 out.push([id,g.length,count(x=>x.replans>0),count(x=>x.first!==x.commit&&x.commit!=='Idle'),...['Idle','Heavy','Thrust','Rush','Flurry'].map(m=>count(x=>x.commit===m)),quant('elapsed',.5),quant('elapsed',.95),count(x=>x.first==='Rush'),quant('walked',.5)].join(','))
}
fs.writeFileSync(dir+'PursuitSummary'+(policy||'')+'.csv',out.join('\n')+'\n')
console.log('Paired mismatches',diverge,paired.size)
if(paired.size!==15360||diverge!==[0,0,30,0,8,0,8,0][policy])throw Error('unexpected frequency drift')
if(diverge)fs.writeFileSync(dir+'PursuitRejected'+policy+'.csv',splits.join('\n')+'\n')
for(const pressure of ['all','neutral','press','risk','both','mage'])for(const prior of ['all','Idle','Rush']){
 const g=[...paired.values()].filter(a=>a.range===7.2&&(pressure==='all'||a.pressure===pressure)&&(prior==='all'||a.prior===prior))
 const n=f=>g.filter(f).length
 totals.push([policy,pressure,prior,g.length,n(a=>a.first==='Rush'),n(a=>a.commit==='Rush'),n(a=>a.commit!=='Idle'&&a.commit!==a.first),n(a=>a.commit==='Idle'),+(g.reduce((s,v)=>s+v.elapsed,0)/g.length).toFixed(4),...['Heavy','Thrust','Flurry'].map(m=>n(a=>a.commit===m))].join(','))
}
}
fs.writeFileSync(dir+'PursuitComparison.csv',totals.join('\n')+'\n')
console.log(totals.filter(l=>l.includes(',all,all,')||l.includes(',mage,Idle,')).join('\n'))
