float3 realism(V i,float3 n,float3 v,float3 dye){
 float2 uv=i.uv;
 float3 p=i.model;
 float f=_Finish;
 float3 base=dye;
 float gloss=.055,rough=28;
 float skin=0;
 float2 woven=uv*float2(2.1,1.8);
 float fiber=grain(floor(uv*float2(650,570)));
 if(f==18){
   float2 face=uv;
   float blink=pow(saturate(cos(_Time.y*1.51)),490);
   float eye=1-smoothstep(.045,.097,abs(abs(uv.x-.5)-.168));
   face.y+=.063*blink*eye*(1-smoothstep(.024,.053,abs(uv.y-.598)));
   float3 scan=tex2D(_Portrait,clamp(face,.008,.992)).rgb;
   float mask=smoothstep(.025,.084,p.z)*(1-smoothstep(.319,.384,abs(face.x-.5)))*smoothstep(.022,.123,face.y)*(1-smoothstep(.902,1.,face.y));
   base=lerp(float3(.568,.257,.14),scan,mask);
   skin=1;gloss=.11;
 }else if(f==5||f==9||f==10){
   base=dye*float3(.7,.615,.596)*(.916+.12*fiber);
   if(f==9)base*=1-.38*smoothstep(.4,.96,uv.y);
   if(f==10)base*=lerp(float3(1,.72,.64),float3(1,1,1),smoothstep(0,.094,abs(uv.y-.636)));
   skin=1;
 }else if(f==17){
   float3 scale=sampleTile(p.xy*1.9+p.z*.46,float2(0,0));
   float patches=dot(scale,float3(.42,.41,.17));
   base=float3(.161,.202,.084)*(.72+2.6*patches);
   base=lerp(base,float3(.274,.22,.113),saturate(p.z*2.2)*smoothstep(.92,1.35,p.y));
   if(uv.x>.544+patches*.085)base=sampleTile(p.xy*1.67+p.z*.38,float2(0,0))*.83;
   if(uv.x>.85&&p.y>.86)base*=.44;
   if(abs(p.y-.925)<.005&&uv.x>.64)base=float3(.44,.22,.06);
   skin=.68;gloss=.107;
 }else if(f==8){
   float u=min(uv.x,1-uv.x),h=uv.y;
   float open=.055+.013*smoothstep(1.24,1.4,h);
   base=sampleTile(uv*float2(3.7,2.1),float2(0,0))*.81;
   gloss=.084;
   if(u<open||h<1.003){base=sampleTile(woven*1.4,float2(1,0))*float3(.91,.806,.71);gloss=.022;}
   if(abs(u-open)<.005||abs(u-.424)<.003)base*=.31;
   if((abs(u-open-.009)<.0018||abs(u-.424)<.001)&&frac(h*52)<.55)base=float3(.57,.254,.07);
   if(h<1.223&&u<.004&&frac(h*19)<.18)base=float3(.15,.057,.02);
   if(h>1.24&&u<(h-1.24)*.41){base=float3(.55,.246,.128);skin=1;}
   if(u>.275&&abs(h-1.214-abs(u-.5)*.37)<.006)base*=.41;
 }else if(f==11||f==15){
   base=dye*(.19+1.18*sampleTile(woven,float2(1,0)));
   gloss=.018;
   if(f==11&&abs(uv.y-.414)<.006)base*=.55;
 }else if(f==16){
   base=dye*(.25+3*sampleTile(woven,float2(0,0)).r);
   gloss=.12;
 }else if(f==6||f==19){
   float strand=grain(float2(floor(uv.x*53),1));
   base=float3(.044,.019,.014)*(.42+1.15*strand)*(.81+.26*fiber);
   gloss=.13;rough=54;
 }else if(f==1||f==12||f==13||f==14){
   gloss=.61;rough=96;
   base*=.51+1.33*saturate(reflect(-v,n).y+.29)+.15*fiber;
 }else if(f==3||f==4)base*=.57+.64*fiber;
 float3 l=normalize(float3(-.51,.79,-.33));
 float3 halfDir=normalize(l+v);
 float diffuse=saturate((dot(n,l)+.28+.13*skin)/1.41);
 float3 light=float3(.19,.232,.306)+float3(.26,.288,.34)*saturate(n.y*.5+.45)+float3(1.23,1.08,.91)*diffuse;
 float grazing=pow(1-saturate(abs(dot(n,v))),3);
 float3 edge=float3(1,.486,.191)*grazing*saturate(-n.x+n.z*.25)*.52;
 float shine=pow(saturate(dot(n,halfDir)),rough)*gloss*(.76+.41*fiber);
 if(f==18)light+=float3(.29,.245,.19);
 float3 col=base*(light+torchLight(i.world)+arcLight(i.world))+shine+edge;
 col+=skin*float3(.094,.023,.008)*saturate(-dot(n,l))*saturate(n.y+.44);
 col+=float3(.113,.158,.23)*grazing*saturate(n.y+.59);
 return col/(1+col*.25);
}
