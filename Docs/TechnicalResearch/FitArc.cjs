// Offline comparison only. No Unity parameters are modified.
const fs = require('node:fs');
const dir = __dirname + '/ComparativeResults/';
const rows = fs.readFileSync(dir+'BladeArc.csv','utf8').trim().split(/\r?\n/).slice(1)
 .map(line => {
   const [attack,hz,angle,cm,,logic,visual,gap]=line.split(',').map(Number);
   return {attack,hz,angle,cm,hit:logic>=0,visual:visual>=0,gap,
           train:(Math.abs(angle/10)+cm/10)%2===0};
 });
if(rows.length!==4332) throw Error('incomplete');
function test(data,rule,radius=39){
 let tp=0,fp=0,fn=0;
 for(const x of data){
   const predicted=x.hit && (!rule || (x.angle>=rule.left && x.angle<=rule.right && x.cm<=rule.range));
   const contact=radius===39?x.visual:x.gap*100<=radius;
   if(predicted && contact) tp++;
   else if(predicted) fp++;
   else if(contact) fn++;
 }
 return {tp,fp,fn};
}
const result=[];
for(let attack=1;attack<=4;attack++){
 const set=rows.filter(x=>x.attack===attack);
 const train=set.filter(x=>x.hz===120 && x.train);
 const rules={original:null};
 for(const kind of ['center','offset']){
   let best=Infinity;
   for(let left=-90;left<=0;left+=10)for(let right=0;right<=90;right+=10){
     if(kind==='center' && right!==-left)continue;
     for(let range=140;range<=320;range+=10){
       const rule={left,right,range};
       const {tp,fp,fn}=test(train,rule);
       if(tp<.95*(tp+fn))continue;
       const cost=fp+3*fn;
       if(cost<best){best=cost;rules[kind]=rule}
     }
   }
   if(!rules[kind]) throw Error('missing fit');
 }
 for(const hz of [60,120,240])for(const radius of [31,39,47]){
   const held=set.filter(x=>!x.train && x.hz===hz);
   for(const [kind,rule] of Object.entries(rules)){
     const {tp,fp,fn}=test(held,rule,radius);
     result.push([attack,hz,radius,kind,rule?.left,rule?.right,rule?.range,held.length,tp,fp,fn].join(','));
   }
 }
}
fs.writeFileSync(dir+'ArcValidation.csv',['attack,hz,radius,kind,left,right,range,n,tp,fp,fn',...result].join('\n')+'\n');
console.log(result.filter(x=>x.includes(',120,39,')).join('\n'));
