const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
const [, ...rows]=fs.readFileSync(dir+'Deadline.csv','utf8').trim().split(/\r?\n/)
const seen=new Set(),groups=new Map()
for(const row of rows){
 const [h,p,m,b,d,t,r,result]=row.split(',')
 const key=[h,p,m,b,d].join('/')
 if(seen.has(key)||![60,120,240,480].includes(+h)||!Number.isInteger(+p)||+p<0||+p>7||
 ![0,1,2].includes(+m)||![0,1].includes(+b)||![0,1,7,72,720,2880,5760].includes(Math.abs(+d))||
 !Number.isFinite(+r)||!['damage','parry','block'].includes(result))throw Error(row)
 seen.add(key)
 const group=[m,h].join(',')
 const a=groups.get(group)||[0,0,0,0,0]
 a[0]++
 if(+t!==338407)a[1]++
 const margin=338407+(+d)-(+t)
 if(+t<338400||+t>338407)throw Error(row)
 const expected=margin>0?'parry':+b?'block':'damage'
 if(result!==expected)a[margin<0?2:margin===0?3:4]++
 groups.set(group,a)
}
if(seen.size!==2496)throw Error('count')
if([...groups].some(([k,v])=>k.startsWith('2,')&&v.slice(2).some(Boolean)))throw Error('deadline mismatch')
const report=['mode,hz,total,offTime,earlyInvalid,equalInvalid,lateInvalid',...[...groups].sort().map(([k,v])=>[k,...v].join(','))]
fs.writeFileSync(dir+'DeadlineSummary.csv',report.join('\n')+'\n')
console.log(report.join('\n'))
