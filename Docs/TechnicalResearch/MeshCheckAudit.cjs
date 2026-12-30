const fs=require('node:fs')
const root=__dirname+'/ComparativeResults/'
const minus=(a,b)=>[a[0]-b[0],a[1]-b[1],a[2]-b[2]]
const dot=(a,b)=>a[0]*b[0]+a[1]*b[1]+a[2]*b[2]
const cross=(a,b)=>[a[1]*b[2]-a[2]*b[1],a[2]*b[0]-a[0]*b[2],a[0]*b[1]-a[1]*b[0]]
function pierce(p,q,[a,b,c]){
 const v=minus(q,p),u=minus(b,a),w=minus(c,a),s=minus(p,a)
 const h=cross(v,w),det=dot(u,h)
 if(Math.abs(det)<1e-13)return false
 const i=dot(s,h)/det,g=cross(s,u),j=dot(v,g)/det,t=dot(w,g)/det
 const eps=1e-5
 return i>eps&&j>eps&&i+j<1-eps&&t>eps&&t<1-eps
}
function test(a,b){
 for(let k=0;k<3;k++)if(pierce(a[k],a[(k+1)%3],b)||pierce(b[k],b[(k+1)%3],a))return true
 return false
}
const tri=[[0,0,0],[1,0,0],[0,1,0]]
if(!test(tri,[[.25,.25,-1],[.25,.25,1],[.3,.3,1]])||test(tri,tri)||test(tri,[[0,0,1],[1,0,1],[0,1,1]]))throw Error('self test')
function read(file){
 const b=fs.readFileSync(file)
 let off=0
 function f(){off+=4;return b.readFloatLE(off-4)}
 function i(){off+=4;return b.readInt32LE(off-4)}
 const start=f(),end=f()
 const legs=[0,1].map(()=>{
   const n=i(),count=i()
   if(n<3||n>1e5||count%3||count<=0||count>1e6)throw Error(file)
   const idx=Array.from({length:count},i)
   const frame=()=>Array.from({length:n},()=>[f(),f(),f()])
   const a=frame(),z=frame()
   if(idx.some(j=>j<0||j>=n)||!a.concat(z).every(p=>p.every(Number.isFinite)))throw Error(file)
   return t=>{
     const points=a.map((p,j)=>p.map((x,k)=>x+(z[j][k]-x)*t))
     const boxes=[]
     for(let j=0;j<count;j+=3){
       const p=points[idx[j]],q=points[idx[j+1]],r=points[idx[j+2]]
       const lo=p.map((x,k)=>Math.min(x,q[k],r[k])),hi=p.map((x,k)=>Math.max(x,q[k],r[k]))
       boxes.push({lo,hi,tri:[p,q,r],j:j/3})
     }
     return boxes
   }
 })
 if(off!==b.length||!(end>start))throw Error(file)
 return {start,end,legs}
}
function collision(legs,t){
 const left=legs[0](t),right=legs[1](t).sort((a,b)=>a.lo[0]-b.lo[0])
 for(const a of left)for(const b of right){
   if(b.lo[0]>a.hi[0])break
   if(a.lo[0]>b.hi[0]||a.lo[1]>b.hi[1]||a.lo[2]>b.hi[2]||a.hi[1]<b.lo[1]||a.hi[2]<b.lo[2])continue
   if(test(a.tri,b.tri))return [a.j,b.j]
 }
}
function bound(legs){
 // Linear vertex paths lie between endpoint projections for every subinterval.
 const frames=Array.from({length:33},(_,i)=>legs.map(leg=>leg(i/32).flatMap(b=>b.tri)))
 const best=Array(32).fill(-Infinity)
 for(let a=0;a<=72;a++){
   const axis=a===72?[0,1,0]:[Math.cos(a*Math.PI/72),0,Math.sin(a*Math.PI/72)]
   let prior
   for(let i=0;i<=32;i++){
     const spans=frames[i].map(points=>{
       let lo=Infinity,hi=-Infinity
       for(const p of points){const d=dot(axis,p);lo=Math.min(lo,d);hi=Math.max(hi,d)}
       return [lo,hi]
     })
     if(i)for(let j=0;j<=1;j++)best[i-1]=Math.max(best[i-1],Math.min(prior[j][0],spans[j][0])-Math.max(prior[1-j][1],spans[1-j][1]))
     prior=spans
   }
 }
 for(let i=0;i<32;i++){
   if(best[i]>.003)continue
   const sets=frames[i].map((a,j)=>a.concat(frames[i+1][j]))
   let v=minus(sets[0][0],sets[1][0])
   for(let iteration=0;iteration<256;iteration++){
     const length=Math.hypot(...v)
     if(length<1e-10)break
     const axis=v.map(x=>x/length)
     let a=sets[0][0],b=sets[1][0],lo=dot(axis,a),hi=dot(axis,b)
     for(const p of sets[0]){const d=dot(axis,p);if(d<lo){a=p;lo=d}}
     for(const p of sets[1]){const d=dot(axis,p);if(d>hi){b=p;hi=d}}
     best[i]=Math.max(best[i],lo-hi)
     if(length-best[i]<1e-7||best[i]>.01)break
     const delta=minus(minus(a,b),v),den=dot(delta,delta)
     if(den<1e-18)break
     const w=Math.min(1,Math.max(0,-dot(delta,v)/den))
     v=v.map((x,k)=>x+delta[k]*w)
   }
 }
 return +(1000*Math.min(...best)).toFixed(3)
}
const out=['variant,route,hz,index,start,end,sweptMm,endpoint,interiorSamples,firstSample,leftTriangle,rightTriangle,refinedMm']
for(const variant of ['MeshCheck','Corridor/LandingAxis','Corridor/SwingAxis','Corridor/Budget','Corridor/Tangent','Zigzag/Reserve','Zigzag/Damped','Zigzag/Budget','Zigzag/Clear','Zigzag/Joint','Zigzag/Floor','Zigzag/Flex','Zigzag/Guarded','Corridor/Bounded','Corridor/Actual','Corridor/Damped'])for(const route of ['Alternate','ReverseInput'])for(const hz of [30,60,120]){
 const dir=root+variant+'/'+route+'/Reserve/'
 const name='FreeClearance'+hz+'.csv'
 const rows=fs.readFileSync(dir+name,'utf8').trim().split(/\r?\n/).slice(1)
 const raw=fs.readFileSync(root+'Switchback/'+route+'/Reserve/'+name,'utf8').trim().split(/\r?\n/).slice(1)
 if(rows.length!==raw.length)throw Error('length')
 rows.forEach((line,index)=>{
   const file=dir+'Boot-'+hz+'-'+index+'.bin'
   const values=line.split(','),gap=+values[6]
   if(variant==='MeshCheck'&&line!==raw[index])throw Error('changed '+route+hz+' '+index)
   if(!fs.existsSync(file)){if(gap<1&&index)throw Error(file);return}
   const {start,end,legs}=read(file)
   if(Math.abs(end-values[0])>1e-6||gap>1)throw Error(file)
   const hits=[]
   for(let step=0;step<=16;step++){
     const hit=collision(legs,step/16)
     if(hit)hits.push([step,...hit])
   }
   out.push([variant,route,hz,index,start.toFixed(6),end.toFixed(6),gap,+hits.some(h=>h[0]===16),hits.filter(h=>h[0]>0&&h[0]<16).length,...(hits[0]||[-1,-1,-1]),gap>0?bound(legs):''].join(','))
 })
}
fs.writeFileSync(root+'MeshCheck/Intersections.csv',out.join('\n')+'\n')
console.log(out.join('\n'))
