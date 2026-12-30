const fs=require('node:fs');
const base='C:/Program Files (x86)/Steam/steamapps/common/Skyrim Special Edition/Data/';
const report=['archive,version,folders,files,terrainMesh,objectMesh,treeBillboard,terrainTextures,level4,level8,level16,level32,other'];
for(const file of fs.readdirSync(base).filter(n=>/^Skyrim - (Meshes|Textures)\d\.bsa$/i.test(n))){
 const fd=fs.openSync(base+file,'r');
 try{
   const read=(pos,n)=>{
    if(n>64*1024*1024)throw Error('limit');
    const block=Buffer.alloc(n);
    if(fs.readSync(fd,block,0,n,pos)!==n)throw Error('incomplete');
    return block;
   };
   const h=read(0,36),u=i=>h.readUInt32LE(i);
   const version=u(4),folders=u(16),files=u(20),names=u(28);
   if(h.toString('ascii',0,3)!=='BSA'||version!==105||(u(12)&3)!==3)throw Error(file);
   const table=read(u(8),folders*24);
   let cursor=u(8)+table.length,total=0,length=0;
   const paths=[];
   for(let j=0;j<folders;j++){
     const size=read(cursor,1)[0];
     const folder=read(cursor+1,size).toString('latin1',0,size-1).toLowerCase();
     const n=table.readUInt32LE(24*j+8);
     total+=n;length+=size;
     for(let k=0;k<n;k++)paths.push(folder);
     cursor+=1+size+16*n;
   }
   if(total!==files||length!==u(24))throw Error('metadata '+file);
   const list=read(cursor,names).toString('latin1').toLowerCase().split('\0');
   if(list.length!==files+1||list.pop()!=='')throw Error('names');
   let btr=0,bto=0,btt=0,dds=0;
   const levels=[0,0,0,0,0];
   for(const [i,name] of list.entries()){
     if(name.endsWith('.btr'))btr++;
     else if(name.endsWith('.bto'))bto++;
     else if(name.endsWith('.btt'))btt++;
     else if(name.endsWith('.dds')&&paths[i].includes('terrain'))dds++;
     else continue;
     const index=[4,8,16,32].indexOf(+name.split('.')[1]);
     levels[index<0?4:index]++;
   }
   report.push([file,version,folders,files,btr,bto,btt,dds,...levels].join(','));
 }finally{fs.closeSync(fd)}
}
fs.writeFileSync(__dirname+'/ComparativeResults/ArchiveLOD.csv',report.join('\n')+'\n');
console.log(report.join('\n'));
