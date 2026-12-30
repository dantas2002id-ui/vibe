// Read only the serialized metadata of local Unity files. Object payloads stay unopened.
const fs=require('node:fs');
const base='C:/Program Files (x86)/Steam/steamapps/common/NoRestForTheWicked/NoRestForTheWicked_Data/';
const report=['file,unity,format,tree,objects,classId,count,serializedBytes'];
for(const file of ['globalgamemanagers','globalgamemanagers.assets','resources.assets','level0','sharedassets0.assets']){
 const fd=fs.openSync(base+file,'r');
 try{
  const read=(where,length)=>{
   const b=Buffer.alloc(length);
   if(fs.readSync(fd,b,0,length,where)!==length)throw Error('incomplete');
   return b;
  };
  const h=read(0,48),fmt=h.readUInt32BE(8),size=h.readUInt32BE(20),total=Number(h.readBigUInt64BE(24)),offset=Number(h.readBigUInt64BE(32));
  if(fmt!==22||h[16]!==0||total!==fs.fstatSync(fd).size||size>16*1024*1024||48+size>offset)throw Error([file,fmt,size,total,offset]);
  const b=read(48,size);
  let p=b.indexOf(0);
  if(p<1||p>64)throw Error('version');
  const version=b.toString('ascii',0,p);p+=5;
  const tree=b[p++];
  const int=()=>{let v=b.readInt32LE(p);p+=4;return v};
  const count=()=>{let n=int();if(n<0||n>500000)throw Error('count '+n);return n};
  const types=[];
  const length=count();
  for(let i=0;i<length;i++){
   const id=int();types.push(id);
   p+=3+16+(id===114?16:0);
   if(tree){
    const nodes=count(),chars=count();p+=nodes*32+chars;
    const deps=count();p+=4*deps;
   }
  }
  const n=count(),classes=new Map();
  for(let i=0;i<n;i++){
   p=Math.ceil(p/4)*4+8;
   const pos=Number(b.readBigUInt64LE(p));p+=8;
   const bytes=b.readUInt32LE(p);p+=4;
   const id=types[int()];
   if(id===undefined||offset+pos+bytes>total)throw Error('object bounds');
   const values=classes.get(id)||[0,0];
   classes.set(id,[values[0]+1,values[1]+bytes]);
  }
  for(const [id,[amount,bytes]] of classes)report.push([file,version,fmt,tree,n,id,amount,bytes].join(','));
  console.log(file,version,tree,n,classes.size);
 }finally{fs.closeSync(fd)}
}
fs.writeFileSync(__dirname+'/ComparativeResults/WickedMeta.csv',report.join('\n')+'\n');
