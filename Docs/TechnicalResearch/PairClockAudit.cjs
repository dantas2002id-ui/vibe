const fs=require('node:fs'),dir=__dirname+'/ComparativeResults/'
for(const fine of [false,true]){
const name=fine?'PairFine':'PairClock'
const [, ...rows]=fs.readFileSync(dir+name+'.csv','utf8').trim().split(/\r?\n/)
const groups=new Map(),seen=new Set()
for(const row of rows){
 const [m,h,p,a,d,t,f,b,u,s,n,hp]=row.split(',')
 const stamp=fine?+d:720*d
 const nominal=({perfect:1018,held:977,open:981})[a]*720
 const key=[m,h,p,a,d].join('/')
 if(seen.has(key)||![0,1,2,3].includes(+m)||![120,240,480].includes(+h)||![0,1,2,3].includes(+p)||
 !['perfect','held','open'].includes(a)||(fine?![160,96,0].some(x=>Math.abs(nominal-720*x-stamp)<=20):(+d<770||+d>1040||(+d-770)%3))||!['miss','damage','perfect','block'].includes(s))throw Error(row)
 seen.add(key)
 const k=[m,a].join(',')
 const v=groups.get(k)||{nominalErrors:0,miss:0,errors:0,badLock:0,first:0,second:0,parry:0,damage:0,block:0,sets:new Map()}
 if(f!==({perfect:'perfect',held:'block',open:'damage'})[a])v.first++
 if(+m===3&&(+t!==338400||+u!==nominal||+b!==nominal-939*720))throw Error('absolute '+row)
 if(+t<338400||+u>=0&&+u<=+t||+b<=0)throw Error(row)
 const lead=+u-stamp
 const lock=a==='held'&&stamp-250*720-b<360000
 if(lead>0&&+n!==+lock)v.badLock++
 const expected=lead<=0?'damage':lead<(lock?96:160)*720?'perfect':'block'
 if(+hp!==100-(a==='open'?11:0)-(s==='damage'?11:0))throw Error('hp '+row)
 const idealLead=nominal-stamp
 const idealLock=a==='held'&&stamp-250*720-(nominal-939*720)<360000
 const ideal=idealLead<=0?'damage':idealLead<(idealLock?96:160)*720?'perfect':'block'
 if(s!==ideal)v.nominalErrors++
 if(s==='miss')v.miss++
 else {
   if(s!==expected)v.errors++
   const idealLead=nominal-stamp
 const idealLock=a==='held'&&stamp-250*720-(nominal-939*720)<360000
 const ideal=idealLead<=0?'damage':idealLead<(idealLock?96:160)*720?'perfect':'block'
 if(s!==ideal)v.nominalErrors++
 if(s==='perfect')v.parry++
   else v[s]++
   v.second=Math.max(v.second,+u/720)
 }
 if(!v.sets.has(d))v.sets.set(d,new Set())
 v.sets.get(d).add(s)
 groups.set(k,v)
}
if(seen.size!==(fine?17712:13104))throw Error('count')
const report=['mode,initial,firstErrors,misses,lockErrors,timingErrors,perfect,block,damage,unstablePresses,nominalErrors,latestMs']
for(const [k,v] of groups)report.push([k,v.first,v.miss,v.badLock,v.errors,v.parry,v.block,v.damage,[...v.sets.values()].filter(x=>x.size>1).length,v.nominalErrors,+v.second.toFixed(4)].join(','))
if([...groups].some(([k,v])=>k.startsWith('3,')&&v.nominalErrors||v.first||v.miss||(!k.startsWith('0,')&&(v.errors||v.badLock))))throw Error(name)
console.log(report.join('\n'))
fs.writeFileSync(dir+name+'Summary.csv',report.join('\n')+'\n')

}
