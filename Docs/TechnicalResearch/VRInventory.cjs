const fs=require('node:fs');
const base='C:/Program Files (x86)/Steam/steamapps/common/VRising/';
const dir=__dirname+'/ComparativeResults/';
const json=p=>JSON.parse(fs.readFileSync(p,'utf8').replace(/^\uFEFF/,''));
const report=['branch,role,assemblies,ecs,gameplay,headers,sections,groups,unmatched,archives'];
for(const branch of ['root','v3'])for(const role of ['client','server']){
 const p=base+(branch==='root'?'':'v3/')+(role==='client'?'VRising_Data/':'VRising_Server/VRisingServer_Data/');
 const names=json(p+'ScriptingAssemblies.json').names;
 const assets=p+'StreamingAssets/';
 const files=fs.readdirSync(assets+'EntityScenes');
 const headers=new Set(files.filter(x=>x.endsWith('.entityheader')).map(x=>x.split('.')[0]));
 const sections=files.filter(x=>x.endsWith('.entities'));
 const groups=new Set(sections.map(x=>x.split('.')[0]));
 const archives=fs.existsSync(assets+'ContentArchives')?fs.readdirSync(assets+'ContentArchives').length:0;
 report.push([branch,role,names.length,names.filter(n=>n.startsWith('Unity.Entities')).length,names.filter(n=>n.startsWith('ProjectM.Gameplay')).length,headers.size,sections.length,groups.size,[...groups].filter(k=>!headers.has(k)).length,archives].join(','));
}
const dict=lang=>{const data=json(base+'VRising_Data/StreamingAssets/Localization/'+lang+'.json');return data.Nodes||data.nodes.map(x=>({Guid:x.guid,Text:x.text}))};
const en=dict('English'),pt=new Set(dict('Brazilian').map(x=>x.Guid));
const patterns={school:/spell school/i,spellPoints:/spell point/i,cooldown:/cooldown/i,casting:/cast time|casting time/i,charge:/spell charge/i,weapon:/weapon (skill|charge)/i,jewel:/jewel/i,projectile:/projectile/i,area:/area of effect|radius/i,duration:/duration/i,passive:/passive/i,status:/debuff|status effect/i,progress:/v blood/i};
const groups=Object.entries(patterns).map(([k,re])=>[k,en.filter(x=>re.test(x.Text))]);
const pairs=['keyword,count,localizedKey,withCooldown,withDuration,withProjectile,withJewel'];
for(const [name,list] of groups)pairs.push([name,list.length,list.filter(x=>pt.has(x.Guid)).length,...['cooldown','duration','projectile','jewel'].map(key=>list.filter(x=>patterns[key].test(x.Text)).length)].join(','));
for(const [file,rows] of [['VRVersions',report],['VRVocabulary',pairs]]){
 fs.writeFileSync(dir+file+'.csv',rows.join('\n')+'\n');console.log(rows.join('\n'));
}

