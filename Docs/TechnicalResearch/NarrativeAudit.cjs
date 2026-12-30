const fs=require('node:fs'),path=require('node:path');
const src='C:/Program Files (x86)/Steam/steamapps/common/Hades II/Content/Scripts';
const out=__dirname+'/ComparativeResults/';
const sets=['Text','Cue','Speaker','SpeakerDisplayName','Portrait','PortraitOverrides','PortraitExitAnimation','PortraitEnterSound','PortraitExitSound','PortraitExitWait','AutoAdvance','InputDelay','Choices','ChoiceText','PlayOnce','PlayOnceThisRun','PlayOnceFlag','GameStateRequirements','SkipRecords','SkipDialogue','Priority','RequiredTextLines','RequiredAnyTextLines','RequiredFalseTextLines','PreLineFunctionName','PostLineFunctionName','Animation','ContextArt','TextLines','VoiceLines','InteractTextLineSets','GiftTextLineSets','BossIntroTextLineSets','UseRoomContextArt','EndWait','SecretMusic','LineHistoryName'];
const calls=['GetRandomEligibleTextLines','PlayFirstEligibleTextLines','IsTextLineEligible','IsGameStateEligible','PlayTextLines','PlayTextLine','DisplayTextLine','CreateTextBox','ModifyTextBox','DestroyTextBox','PlaySpeechCue','PlaySound','PauseSound','ResumeSound','SetAnimation','CreateAnimation','RecordMapState','FreezePlayerUnit','UnfreezePlayerUnit'];
const normalize=s=>s.replace(/--\[(=*)\[[\s\S]*?\]\1\]|--[^\r\n]*|\[(=*)\[[\s\S]*?\]\2\]|"(?:\\[\s\S]|[^"\\])*"|'(?:\\[\s\S]|[^'\\])*'/g,m=>m.startsWith('--')?' ':' _string_ ');
const lex=s=>normalize(s).match(/[A-Za-z_]\w*|==|~=|<=|>=|[{}=().,;]|\S/g)||[];
const contexts=['InteractTextLineSets','GiftTextLineSets','BossIntroTextLineSets','VoiceLines','TextLines'];
const records=[],edges=[],counts=[],files=fs.readdirSync(src,{recursive:true}).filter(f=>f.endsWith('.lua'));
let unmatched=0,unclosed=0;
for(const file of files){
 const words=lex(fs.readFileSync(path.join(src,file),'utf8'));
 const stack=[],uses=new Set(),fields=new Set();
 let current=null;
 for(let i=0;i<words.length;i++){
   const w=words[i];
   if(w==='function'&&words[i+2]==='(')current=words[i+1];
   if(current&&calls.includes(current)&&calls.includes(w)&&words[i+1]==='('&&words[i-1]!=='function'&&file==='NarrativeLogic.lua')uses.add([current,w].join(','));
   if(w==='{')stack.push({fields:new Set(),lines:0,context:words[i-1]==='='&&contexts.includes(words[i-2])?words[i-2]:(stack.at(-1)?.context||'other')});
   if(w==='}'){
     if(!stack.length){unmatched++;continue}
     const node=stack.pop(),f=node.fields;
     const line=f.has('Text')&&(f.has('Cue')||f.has('Speaker')||f.has('Portrait'));
     if(f.size)records.push({f,line,sequence:node.lines>=2,file,context:node.context});
     if(line)for(const parent of stack.slice(-1))parent.lines++;
   }
   if(stack.length&&words[i+1]==='='&&['{',',',';'].includes(words[i-1])&&sets.includes(w)){
     stack.at(-1).fields.add(w);fields.add(w);
   }
 }
 unclosed+=stack.length;
 edges.push(...uses);
 counts.push(fields);
}
if(unmatched||unclosed)throw Error([unmatched,unclosed]);
const table=['field,files,tables,withLineSignature,sequenceWithTwoDirectLines'];
for(const key of sets){
 const selected=records.filter(x=>x.f.has(key));
 table.push([key,counts.filter(s=>s.has(key)).length,selected.length,selected.filter(x=>x.line).length,selected.filter(x=>x.sequence).length].join(','));
}
const lines=records.filter(x=>x.line),sequences=records.filter(x=>x.sequence);
const total={files:files.length,lines:lines.length,lineFiles:new Set(lines.map(x=>x.file)).size,sequences:sequences.length,withSpeakerAndCue:lines.filter(x=>x.f.has('Speaker')&&x.f.has('Cue')).length,withPortraitAndCue:lines.filter(x=>x.f.has('Portrait')&&x.f.has('Cue')).length,onceAndRules:sequences.filter(x=>x.f.has('PlayOnce')&&x.f.has('GameStateRequirements')).length};
fs.writeFileSync(out+'NarrativeFields.csv',table.join('\n')+'\n');
fs.writeFileSync(out+'NarrativeCalls.csv',['caller,reference',...edges.sort()].join('\n')+'\n');
fs.writeFileSync(out+'NarrativeOverview.json',JSON.stringify(total,null,2)+'\n');
console.log(total);console.log(table.slice(0,20).join('\n'));

const contextTable=['parent,signatures,portrait,voiceRef,groups,rules,once,both'];
for(const context of [...contexts,'other']){
 const l=lines.filter(x=>x.context===context),s=sequences.filter(x=>x.context===context);
 contextTable.push([context,l.length,l.filter(x=>x.f.has('Portrait')).length,l.filter(x=>x.f.has('Cue')).length,s.length,s.filter(x=>x.f.has('GameStateRequirements')).length,s.filter(x=>x.f.has('PlayOnce')).length,s.filter(x=>x.f.has('PlayOnce')&&x.f.has('GameStateRequirements')).length].join(','));
}
fs.writeFileSync(out+'NarrativeContexts.csv',contextTable.join('\n')+'\n');
console.log(contextTable.join('\n'));
