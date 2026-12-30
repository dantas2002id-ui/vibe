const fs=require('node:fs')
const dir=__dirname+'/ComparativeResults/'
function read(name){
 const [head,...lines]=fs.readFileSync(dir+name+'.csv','utf8').replace(/^\uFEFF/,'').replaceAll('"','').trim().split(/\r?\n/)
 const keys=head.split(',')
 return lines.map(l=>Object.fromEntries(l.split(',').map((v,i)=>[keys[i],v===''||isNaN(+v)?v:+v])))
}
const original=read('Judgments'),links=read('VariantLinks'),channels=read('GuardChannels')
const k=r=>[r.Variant,r.File,r.Animation,r.Start,r.Judge].join('/')
if(links.length!==78||channels.length!==52||original.map(k).sort().join()!==links.map(k).sort().join())throw Error('catalog')
const missing=links.filter(r=>!r.Exact)
if(new Set(missing.map(r=>r.Variant+'/'+r.Animation)).size!==7||missing.filter(r=>r.FamilyAlternatives===50600).length!==9)throw Error('variant')
const output=['attack,attribute,mask,guard,perfect,ratioIfBoth,reactChange']
for(const row of channels){
 for(const attr of [0,1]){
  const mask=2*row['disableGuard_vsGuardAttribute'+attr]+row['disableJustGuard_vsGuardAttribute'+attr]
  const a=row.knockbackDist_Guard,b=row.knockbackDist_JustGuard
  output.push([row.ID,attr,mask,a,b,!mask&&a>0?+(b/a).toFixed(4):'',+(row.deflectedAction!==row.justDeflectedAction)].join(','))
 }
}
const counts=read('GuardPopulation')
for(const attr of [0,1]){
 const sum=f=>counts.filter(r=>r.Attribute===attr&&f(r)).reduce((a,r)=>a+r.Count,0)
 if(sum(()=>true)!==2396)throw Error('population')
 console.log(attr,sum(r=>r.Mask===0),sum(r=>r.Mask===0&&r.Relation==='greater'))
}
const flags=read('GuardArguments'),mapping=read('GuardMapping')
for(const [file,arg,count] of [['a00',90,6],['a50',90,112],['a76',100,21]]){
 if(flags.filter(x=>x.File===file&&x.ArgB===arg).length!==count)throw Error(file)
}
if(mapping.filter(r=>r.Attack>0).length!==14)throw Error('join')
fs.writeFileSync(dir+'GuardEligibility.csv',output.join('\n')+'\n')
console.log('GUARD AUDIT PASS')
