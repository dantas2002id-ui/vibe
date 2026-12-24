Shader "Cinza/Grove" {
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V { float4 pos:SV_POSITION; float3 n:TEXCOORD0; float3 world:TEXCOORD1; float4 tint:COLOR; };
 V vert(float3 p:POSITION,float3 n:NORMAL,float4 tint:COLOR){
   V o; o.world=TransformObjectToWorld(p); o.pos=TransformWorldToHClip(o.world);
   o.n=TransformObjectToWorldNormal(n); o.tint=tint; return o;
 }
 float hash(float2 p){
   float3 v=frac(p.xyx*float3(.1031,.1030,.0973));
   v+=dot(v,v.yzx+33.33);
   return frac((v.x+v.y)*v.z);
 }
 float noise(float2 p){
   float2 i=floor(p), f=smoothstep(0.,1.,frac(p));
   return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
 }
 float fire(float3 p){
   // Fold the three ruined gateways into a single pair of braziers.
   float2 a=float2(p.x+p.z,p.x-p.z)*.707107;
   float2 b=float2(-.5*a.x+.866025*a.y,-.866025*a.x-.5*a.y);
   float2 c=float2(-.5*a.x-.866025*a.y,.866025*a.x-.5*a.y);
   float2 nearest=a.x>b.x?a:b;
   if(c.x>nearest.x) nearest=c;
   float3 v=float3(nearest.x-7.63,abs(nearest.y)-1.68,p.y-1.73);
   float power=1/(.32+dot(v,v));
   return max(power-.036,0)*(.95+.05*sin(_Time.y*10+p.x));
 }
 float4 _Fighters; float _Trail, _Leap;
 float contact(float2 delta){
   float2 v=delta+float2(.22,.18);
   float along=dot(v,float2(.77,.64));
   float across=dot(v,float2(-.64,.77));
   float shade=1-smoothstep(.02,1,along*along*1.3+across*across*3.6);
   return .55*shade+.38*(1-smoothstep(.01,.15,dot(delta,delta)));
 }
 half4 frag(V i):SV_Target{
   float3 p=i.world;
   float r=length(p.xz-(_Trail>.5?_Fighters.xy:float2(0,0)));
   if(_Trail>.5&&i.tint.a>.1&&p.y>.5)clip(distance(p,_WorldSpaceCameraPos)-1.15);
   float2 q=floor(p.xz*18.)/18.;
   float2 wall=floor(float2(abs(i.n.x)>.6?p.z:p.x,p.y)*24)/24.;
   float grain=hash(q*18+floor(p.y*24));
   float canopy=noise(q*.66+p.y*.15)+.37*noise(q*1.71)+grain*.059;
   float3 c=i.tint.rgb;
   if(i.tint.a<.1){
      float2 path=float2(q.x+q.y,q.x-q.y)*.7071;
      float2 tile=path*float2(1.44,2.23);
      tile.x+=floor(tile.y)*.5;
      float2 id=floor(tile);
      float2 bevel=abs(frac(tile)-.5);
      float gap=max(bevel.x,bevel.y)+grain*.037;
      float moss=noise(q*.67)+.3*noise(q*3)+grain*.085+.27*smoothstep(4,7,r);
      float stone=hash(id);
      c=lerp(float3(.035,.039,.061),float3(.119,.137,.155),stone);
      if(gap>.457) c*=frac(tile.y)>.5?1.24:.57;
      if(gap>.49) c=float3(.016,.02,.028);
      if(moss>.68||abs(path.y)>2.35+noise(q*.5)){
         c=moss>.87?float3(.043,.092,.068):float3(.065,.054,.062);
         if(moss>.97) c=float3(.052,.126,.078);
      }
      if(noise(q*.87+7)+grain*.054>.78&&gap<.478){
         c=float3(.038,.078,.126)+(hash(floor(q*float2(4,17)))>.86?.09:0);
      }
      c*=grain>.92?1.28:grain<.18?.67:1;
      if(_Trail>.5){
         float edge=abs(q.x-2.25*sin(.31*q.y))+.65*noise(q*1.83)+.25*grain;
         float dirt=noise(q*2.37)+grain*.4;
         c=lerp(float3(.054,.031,.024),float3(.21,.143,.093),dirt*.83);
         if(edge>1.86)c=lerp(float3(.022,.049,.035),float3(.067,.146,.088),noise(q*3.2));
         if(edge<1.4&&dirt>.94)c*=1.22;
      }
   }else if(i.tint.a<.6){
      float bark=noise(wall*float2(4.7,.56))+.32*noise(wall*float2(13,2))+.23*grain;
      c*=bark>.99?1.27:bark<.61?.45:.84;
      if(i.tint.g>i.tint.r&&p.y>2.5)c*=.57+grain*.9;
      if(p.y<1&&bark>.98)c=lerp(c,float3(.04,.092,.054),.72);
   }else{
      float erosion=noise(wall*3)+grain*.42;
      c*=erosion>.99?1.32:erosion<.49?.42:.83;
      if(erosion<.4||p.y<.6)c*=float3(.5,.79,.61);
   }
   float d=dot(normalize(i.n),normalize(float3(.5,.92,.41)));
   c*=d>.66?float3(.8,1.02,1.25):d>.09?float3(.43,.54,.78):float3(.24,.3,.49);
   c*=canopy>.97?1.58:canopy>.76?1.03:.59;
   c*=1-.56*smoothstep(4.5,8.8,r);
   float glow=fire(p);
   if(_Trail>.5){
     float n=clamp(round((p.z-3)/5),0,6);
     float z=n*5+3;
     float3 lamp=float3(2.25*sin(.31*z)-2*cos(3.14159265*n),1.38,z);
     float3 dv=p-lamp;
     glow=max(0,.76/(.44+dot(dv,dv))-.048);
   }
   c+=float3(1,.295,.046)*glow*(.19+min(1,c.r*8));
   if(i.tint.a>.9)c=i.tint.rgb*.74;
   if(i.tint.a<.1){
      float shadow=max(contact(q-_Fighters.xy),contact(q-_Fighters.zw));
      if(_Trail>.5)shadow=contact(q-_Fighters.xy)*(1-.74*_Leap);
      c*=1-floor(shadow*6+.5)/6;
   }
   float fog=smoothstep(7.7,22,r);
   float mist=.22*smoothstep(6,13,r)*saturate(1-p.y*.52);
   float shaft=noise(floor((p.xz-p.y*float2(.19,.4))*8)*.094);
   float3 vapor=float3(.07,.119,.184)*(.63+shaft*.86);
   c=lerp(c,vapor,saturate(fog+mist));
   return half4(c,1);
 }
 ENDHLSL
 }
 }
}
