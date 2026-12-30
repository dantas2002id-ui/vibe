const fs=require('node:fs'),zlib=require('node:zlib');
const buffer=fs.readFileSync('C:/Program Files (x86)/Steam/steamapps/common/Skyrim Special Edition/Data/Skyrim.esm');
const destination=__dirname+'/ComparativeResults/';
const text=(b,p)=>b.toString('ascii',p,p+4);
const u=(b,p)=>b.readUInt32LE(p);
const types=new Map(),cells=new Map(),worlds=new Map(),locations=new Map(),doors=new Map(),regions=new Map(),refs=[],stats=new Map();
const bump=(m,k,n=1)=>m.set(k,(m.get(k)||0)+n);
const npc=new Map(),packs=new Map(),zones=new Map(),keys=new Map(),places=new Map(),lists=new Map();
function parse(b,code,id,world,cell,flags){
 const f={};
 let n=0,next;
 while(n<b.length){
   const tag=text(b,n),size=next??b.readUInt16LE(n+4);
   n+=6;next=undefined;
   if(n+size>b.length)throw Error([code,tag,size,n,b.length]);
   if(tag==='XXXX')next=u(b,n);
   else if(code==='KYWD'&&tag==='EDID'){
     const label=b.toString('ascii',n,n+size-1);
     if(/^LocType/i.test(label))keys.set(id,label.slice(7));
   }
   else if(code==='LCTN'&&tag==='KWDA'){
     const arr=[];
     for(let j=0;j+4<=size;j+=4)arr.push(u(b,n+j));
     places.set(id,arr);
   }
   else if(code==='PACK'&&tag==='PSDT'&&size>=12){
     f.hour=b.readInt8(n+3);f.minute=b.readInt8(n+4);f.duration=b.readInt32LE(n+8);
   }
   else if(tag==='CTDA')f.conditions=(f.conditions||0)+1;
   else if(code==='NPC_'&&tag==='PKID'&&size===4)(f.packages??=[]).push(u(b,n));
   else if(code==='NPC_'&&tag==='TPLT'&&size===4)f.template=u(b,n);
   else if(code==='ECZN'&&tag==='DATA'&&size>=12){
     zones.set(id,{location:u(b,n+4),min:b[n+9],max:b[n+11]});
   }
   else if(code==='LVLN'&&tag==='LVLO'&&size>=12)(f.entries??=[]).push({level:b.readInt16LE(n),ref:u(b,n+4)});
   else if(tag==='XCLC'&&size>=8){f.x=b.readInt32LE(n);f.y=b.readInt32LE(n+4)}
   else if(tag==='DATA'&&(code==='REFR'||code==='ACHR')&&size>=12){
     f.x=b.readFloatLE(n);f.y=b.readFloatLE(n+4);
   }else if(tag==='XCLR'){
     f.regions=[];for(let j=0;j+4<=size;j+=4)f.regions.push(u(b,n+j));
   }else if(['XLCN','XCCM','XCAS','XCIM','XCLL','XCMO','XCLW','LTMP','XEZN','XTEL','XMRK','XLOD','PNAM','RDWT','WNAM','CNAM','NAME','XLRL','XOWN','XESP','DATA'].includes(tag))f[tag]=size>=4?u(b,n):size?b[n]:true;
   n+=size;
 }
 if(code==='NPC_')npc.set(id,f);
 if(code==='PACK')packs.set(id,f);
 if(code==='LVLN')lists.set(id,f.entries||[]);
 if(code==='WRLD')worlds.set(id,{id,climate:f.CNAM});
 if(code==='LCTN')locations.set(id,f.PNAM);
 if(code==='REGN')regions.set(id,{world:f.WNAM,weather:f.RDWT!==undefined});
 if(code==='CELL')cells.set(id,{id,world,...f,interior:!!(f.DATA&1),refs:new Map(),markers:0,doors:0,lod:0});
 if(code==='REFR'||code==='ACHR'){
   const ref={id,world,cell,base:f.NAME,x:f.x,y:f.y,marker:f.XMRK!==undefined,door:f.XTEL,lod:f.XLOD!==undefined,disabled:!!(flags&0x800)};
   refs.push(ref);
   if(ref.door)doors.set(id,ref);
 }
}
function walk(start,end,world=0,cell=0){
 for(let p=start;p<end;){
   const code=text(buffer,p),size=u(buffer,p+4),flags=u(buffer,p+8),id=u(buffer,p+12);
   const stop=p+size+(code==='GRUP'?0:24);
   if(stop>end||stop<p+24)throw Error('bounds '+p);
   if(code==='GRUP'){
     walk(p+24,stop,id===1?flags:world,[6,8,9,10].includes(id)?flags:cell);
   }else if(!(flags&32)){
     if(id)types.set(id,code);
     bump(stats,code);
     if(code==='NAVM'&&cells.has(cell))bump(cells.get(cell).refs,'NAVM');
     if(['WRLD','CELL','REFR','ACHR','LCTN','REGN','KYWD','NPC_','PACK','ECZN','LVLN'].includes(code)){
       let b=buffer.subarray(p+24,stop);
       if(flags&0x40000){
         const expected=u(b,0);
         b=zlib.inflateSync(b.subarray(4),{maxOutputLength:16*1024*1024});
         if(b.length!==expected)throw Error('inflated length');
       }
       parse(b,code,id,world,cell,flags);
     }
   }
   p=stop;
 }
}
if(text(buffer,0)!=='TES4')throw Error('header');
walk(0,buffer.length);
const key=(w,x,y)=>w+'/'+x+'/'+y;
const grid=new Map();
for(const c of cells.values())if(!c.interior&&c.x!==undefined)grid.set(key(c.world,c.x,c.y),c);
let corrected=0,miss=0;
for(const ref of refs){
 let c=cells.get(ref.cell);
 if(ref.world && Number.isFinite(ref.x)){
    const geo=grid.get(key(ref.world,Math.floor(ref.x/4096),Math.floor(ref.y/4096)));
    if(geo&&c!==geo){corrected++;c=geo}
 }
 if(!c){miss++;continue}
 ref.at=c.id;
 bump(c.refs,types.get(ref.base)||'unresolved');
 if(ref.marker)c.markers++;
 if(ref.door)c.doors++;
 if(ref.lod)c.lod++;
}
const byWorld=new Map();
for(const c of grid.values())bump(byWorld,c.world);
const main=[...byWorld.entries()].sort((a,b)=>b[1]-a[1])[0][0];
const exterior=[...grid.values()].filter(c=>c.world===main);
const inside=[...cells.values()].filter(c=>c.interior);
const interiorDoors=new Set(),outsideDoors=new Set(),links=new Map();
let reciprocal=0,resolved=0;
for(const r of doors.values()){
 const other=doors.get(r.door);
 if(!other||!other.at||!r.at)continue;
 resolved++;
 if(other.door!==r.id)continue;
 reciprocal++;
 const a=cells.get(r.at),b=cells.get(other.at);
 if(!a.interior&&b.interior&&a.world===main){
    interiorDoors.add(b.id);outsideDoors.add(a.id);
    bump(links,b.id);
 }
}
const groups={largest:exterior,marker:exterior.filter(c=>c.markers),threshold:exterior.filter(c=>outsideDoors.has(c.id)),interior:inside,entry:inside.filter(c=>interiorDoors.has(c.id))};
const count=(c,t)=>c.refs.get(t)||0;
const report=['group,cells,location,zone,acoustic,music,light,template,imagespace,regions,water,marker,door,nav,actor,tree,static,lights,sound,distant'];
for(const [name,rows] of Object.entries(groups)){
 const has=field=>rows.filter(c=>c[field]).length;
 report.push([name,rows.length,...['XLCN','XEZN','XCAS','XCMO'].map(has),rows.filter(c=>'XCLL' in c).length,has('LTMP'),has('XCIM'),rows.filter(c=>c.regions?.length).length,rows.filter(c=>'XCLW' in c).length,has('markers'),has('doors'),...['NAVM','NPC_','TREE','STAT','LIGH','SOUN'].map(t=>rows.filter(c=>count(c,t)).length),has('lod')].join(','));
}
const overview={cells:cells.size,worlds:worlds.size,locations:locations.size,parents:[...locations.values()].filter(x=>locations.has(x)).length,regions:regions.size,weatherRegions:[...regions.values()].filter(x=>x.weather).length,placed:refs.length,corrected,miss,teleports:doors.size,resolved,reciprocal,doorsToInside:[...links.values()].reduce((a,b)=>a+b,0)};
console.log(overview);console.log(report.join('\n'));
fs.writeFileSync(destination+'WorldCells.csv',report.join('\n')+'\n');
fs.writeFileSync(destination+'WorldOverview.json',JSON.stringify(overview,null,2)+'\n');
const network=new Map(),gateways=[];
const attach=(a,b)=>{
 if(!network.has(a))network.set(a,new Set());
 network.get(a).add(b);
};
for(const d of doors.values()){
 const other=doors.get(d.door);
 if(!other||other.door!==d.id)continue;
 const a=cells.get(d.at),b=cells.get(other.at);
 if(a.id===b.id)continue;
 if(a.interior&&b.interior)attach(a.id,b.id);
 if(!a.interior&&a.world===main&&b.interior)gateways.push([a,b]);
}
const depth=new Map([...interiorDoors].map(id=>[id,1]));
const queue=[...interiorDoors];
for(const id of queue)for(const next of network.get(id)||[]){
 if(!depth.has(next)){depth.set(next,depth.get(id)+1);queue.push(next)}
}
const cuts=['field,exteriorLinked,interiorLinked,both,different,total'];
for(const name of ['XLCN','XCAS','XCMO','XEZN','LTMP','XCIM']){
 const n=fn=>gateways.filter(([a,b])=>fn(a[name],b[name])).length;
 cuts.push([name,n(a=>a),n((a,b)=>b),n((a,b)=>a&&b),n((a,b)=>a!==b),gateways.length].join(','));
}
const graph=['minimumDoorHops,count'];
for(let n=1;n<=Math.max(...depth.values());n++)graph.push([n,[...depth.values()].filter(x=>x===n).length].join(','));
graph.push(['outsideSubset',inside.length-depth.size].join(','));
const cmp=['scope,fields,markers,doors,actors,sound,tree'];
for(const spatial of [false,true]){
 const markers=new Set(),doorSet=new Set(),actors=new Set(),sound=new Set(),tree=new Set();
 for(const ref of refs){
   const c=cells.get(spatial?ref.at:ref.cell);
   if(!c||c.world!==main||c.x===undefined)continue;
   if(ref.marker)markers.add(c.id);
   if(ref.door)doorSet.add(c.id);
   const t=types.get(ref.base);
   if(t==='NPC_')actors.add(c.id);
   if(t==='SOUN')sound.add(c.id);
   if(t==='TREE')tree.add(c.id);
 }
 cmp.push([spatial?'spatial':'storage',exterior.length,markers.size,doorSet.size,actors.size,sound.size,tree.size].join(','));
}
const rings=['distance,cells,nav,actor,tree,sound,doors,region,location'];
const markers=groups.marker;
const buckets=new Map();
for(const cell of exterior){
 const ring=Math.min(5,Math.min(...markers.map(m=>Math.max(Math.abs(m.x-cell.x),Math.abs(m.y-cell.y)))));
 if(!buckets.has(ring))buckets.set(ring,[]);
 buckets.get(ring).push(cell);
}
for(const [ring,bucket] of [...buckets].sort((a,b)=>a[0]-b[0])){
 const n=fn=>bucket.filter(fn).length;
 rings.push([ring,bucket.length,...['NAVM','NPC_','TREE','SOUN'].map(tag=>n(c=>count(c,tag))),n(c=>c.doors),n(c=>c.regions?.length),n(c=>c.XLCN)].join(','));
}
for(const [name,out] of [['Doors',cuts],['Depth',graph],['Storage',cmp],['Rings',rings]]){
 fs.writeFileSync(destination+'World'+name+'.csv',out.join('\n')+'\n');console.log(out.join('\n'));
}

const scheduled=p=>p&&p.hour>=0&&p.hour<=23;
const numeric=new Map();
for(const a of npc.values()){
 const ps=(a.packages||[]).map(i=>packs.get(i)).filter(Boolean);
 bump(numeric,a.template?'template':'direct');
 if(ps.length)bump(numeric,'usesPackage');
 if(ps.length>=2)bump(numeric,'multiple');
 if(ps.some(scheduled))bump(numeric,'scheduled');
 if(ps.some(p=>p.conditions))bump(numeric,'conditioned');
 if(ps.filter(scheduled).length>=2)bump(numeric,'multipleHours');
}
const activity=['group,cells,actors,scheduledActor,multiplePackages,disabledActor,explicitZone,locationZone,nav,acoustic,lighting'];
const zoneLocations=new Set([...zones.values()].map(z=>z.location).filter(Boolean));
const byCell=new Map();
for(const r of refs)if(npc.has(r.base)){
 if(!byCell.has(r.at))byCell.set(r.at,[]);
 byCell.get(r.at).push(r);
}
const tags=new Map();
for(const c of inside){
 const set=new Set((places.get(c.XLCN)||[]).map(i=>keys.get(i)).filter(Boolean));
 for(const key of set){
  if(!tags.has(key))tags.set(key,[]);
  tags.get(key).push(c);
 }
}
for(const [name,cs] of [...Object.entries(groups),...[...tags].filter(([k,v])=>v.length>=8)]){
 const has=fn=>cs.filter(fn).length;
 const actors=c=>byCell.get(c.id)||[];
 activity.push([name,cs.length,has(c=>actors(c).length),has(c=>actors(c).some(r=>npc.get(r.base).packages?.some(id=>scheduled(packs.get(id))))),has(c=>actors(c).some(r=>npc.get(r.base).packages?.length>=2)),has(c=>actors(c).some(r=>r.disabled)),has(c=>zones.has(c.XEZN)),has(c=>zoneLocations.has(c.XLCN)),has(c=>count(c,'NAVM')),has(c=>c.XCAS),has(c=>c.LTMP)].join(','));
}
const routines={baseNpcs:npc.size,packages:packs.size,withHour:[...packs.values()].filter(scheduled).length,withConditions:[...packs.values()].filter(p=>p.conditions).length,...Object.fromEntries(numeric),encounters:zones.size,withLocation:zoneLocations.size,leveledLists:lists.size,recursiveLists:[...lists.values()].filter(entries=>entries.some(e=>lists.has(e.ref))).length,withDifferentLevels:[...lists.values()].filter(entries=>new Set(entries.map(e=>e.level)).size>1).length};
console.log(routines);console.log(activity.join('\n'));
fs.writeFileSync(destination+'WorldRoutines.json',JSON.stringify(routines,null,2)+'\n');
fs.writeFileSync(destination+'WorldActivity.csv',activity.join('\n')+'\n');
