Shader "Cinza/Stone" {
 Properties { _Tint("Tint", Color)=(1,1,1,1) _Glow("Glow", Float)=0 _Finish("Finish",Float)=0 }
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
 Pass {
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _Tint;
 float _Glow,_Finish;
 CBUFFER_END
 struct V {float4 pos:SV_POSITION; float3 n:TEXCOORD0; float3 world:TEXCOORD1; float2 uv:TEXCOORD2;};
 V vert(float3 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0){
 V o;o.world=TransformObjectToWorld(p);o.pos=TransformWorldToHClip(o.world);
 o.n=TransformObjectToWorldNormal(n);o.uv=uv;return o;
 }
 float grain(float2 p){float3 x=frac(p.xyx*float3(.1031,.103,.0973));x+=dot(x,x.yzx+33.33);return frac((x.x+x.y)*x.z);}
 half4 frag(V i):SV_Target{
 if(_Glow>.5) return half4(_Tint.rgb,1);
 float3 n=normalize(i.n), v=normalize(_WorldSpaceCameraPos-i.world);
 float3 sun=normalize(float3(-.46,.77,-.49));
 float d=dot(n,sun);
 float rim=1-abs(dot(n,v));
 float2 tex=floor(i.uv*float2(82,70));
 float g=grain(tex);
 float3 dye=_Tint.rgb;
 if(_Finish==4){
    float2 pixel=floor(i.uv*float2(40,64));
    float x=abs(pixel.x-19.5),y=pixel.y;
    // Broken double edging and a lance with a pair of branching antlers.
    bool border=x==18.5||y==59||(x==16.5&&fmod(y,4)<2);
    bool sigil=(x<1&&y>10&&y<43)||(abs(x+abs(y-16)*.62-4)<.95&&y<24)||
       (abs(x-(32-y)*.86)<1.2&&y>=19&&y<32)||(abs(x-(40-y)*1.2)<1.2&&y>=33&&y<40)||
       (abs(x-6)<.9&&y>=19&&y<26)||(abs(x-10)<.8&&y>15&&y<21);
    if((border||sigil)&&g>.055) dye=float3(.95,.61,.233);
    if(y>55+grain(float2(pixel.x,1))*7) dye*=.48;
    dye*=.74+.38*grain(float2(pixel.x,2));
 }
 if(_Finish==3) dye*=fmod(tex.x+2*fmod(tex.y,2),4)<2?1.75:.58;
 float3 light=d>.64?float3(1.2,1.31,1.45):d>.1?float3(.71,.86,1.08):float3(.38,.44,.63);
 float3 c=dye*light*(g>.89?1.18:g<.095?.64:1.);
 float3 skinLight=lerp(float3(.62,.44,.43),float3(1.19,1.02,.95),floor(saturate(d*.56+.56)*5)/5);
 if(_Finish==5||_Finish==9||_Finish==10){
   float2 grid=_Finish==9?float2(35,27):float2(68,162);
   float2 cell=floor(i.uv*grid);
   float2 p=cell/grid;
   float pore=grain(cell);
   c=dye*skinLight*(.94+.12*pore);
   if(_Finish==9){
      float tendon=abs(p.x-(.92-.58*p.y));
      c*=1-.19*smoothstep(.46,.98,p.y)+.084*(1-smoothstep(.03,.14,tendon));
      c*=1-.095*(1-smoothstep(.02,.12,abs(tendon-.16)));
   }
   if(_Finish==10){
      float outer=cos(p.x*6.283185);
      float bend=1-smoothstep(.008,.079,abs(p.y-.636));
      c*=lerp(float3(1,1,1),float3(1.04,.79,.74),bend);
      c*=.78+.22*smoothstep(.53,.585,p.y);
      if(outer<-.44&&abs(p.y-.636-.013*outer)<.005)c*=.8;
      if(pore>.975&&p.y<.78)c*=float3(.83,.67,.56);
   }
 }
 if(_Finish==7){
   float2 face=floor(i.uv*220.0)/220.0;
   float2 p=float2(abs(face.x),face.y);
   float pores=grain(floor(i.uv*220.0));
   float blush=1-smoothstep(.012,.052,length((p-float2(.077,.083))*float2(.82,1.35)));
   float socket=1-smoothstep(.01,.045,length((p-float2(.058,.128))*float2(.72,1.6)));
   float3 skin=dye*skinLight;
   skin*=1-.16*socket;
   skin*=lerp(float3(1,1,1),float3(1.08,.72,.66),blush);
   skin*=.93+.14*pores;
   if(p.y<.02||p.y>.19)skin*=.84;
   if(pores>.87&&p.y>.064&&p.y<.107&&p.x<.108)skin*=float3(.69,.46,.38);
   if(p.x<.035&&abs(p.y-.026)<.003)skin*=.76;
   float scar=face.y-.075-.34*face.x;
   if(face.x>.031&&face.x<.12&&abs(scar)<.004)skin*=scar<-.001?float3(1.25,1.16,1.08):float3(.64,.37,.35);
   // Paint the eyelid, iris and brows on the same grid as the cheekbones.
   float2 eye=float2(p.x-.058,p.y-.122);
   float span=abs(eye.x)/.037;
   float lid=.011-.007*span*span+.10*eye.x;
   float lower=-.010+.009*span*span+.07*eye.x;
   if(span<1.03&&eye.y<lid&&eye.y>lower){
      skin=float3(.75,.58,.4);
      float pupil=length(eye+float2(.003,.001));
      if(pupil<.014)skin=float3(.023,.018,.012);
      if(pupil<.011)skin=eye.y<0?float3(.15,.185,.06):float3(.055,.07,.017);
      if(pupil<.006)skin=float3(.012,.006,.006);
      if(length(eye-float2(-.007,.003))<.0031)skin=float3(.97,.87,.62);
   }
   if(span<1.12&&eye.y>=lid&&eye.y<lid+.005)skin=float3(.033,.013,.016);
   if(span<.86&&eye.y<lower&&eye.y>lower-.003)skin*=.55;
   float brow=.15+eye.x*.18-.013*saturate((eye.x-.021)*35);
   if(eye.x>-.039&&eye.x<.053&&abs(p.y-brow)<.007-.005*saturate(eye.x*21))skin=float3(.035,.013,.018);
   c=skin;
 }
 if(_Finish==8){
   float u=min(i.uv.x,1-i.uv.x),y=i.uv.y;
   float opening=.054+.013*smoothstep(1.24,1.4,y);
   float edge=abs(u-opening);
   float panel=abs(u-.425);
   float weave=grain(floor(i.uv*float2(116,99)));
   float3 hide=dye*(.73+weave*.41);
   if(u<opening||y<1.003)hide=float3(.76,.57,.34)*(.84+.18*weave);

   if(edge<.005||panel<.004||abs(y-1.013)<.009)hide*=.42;
   if((abs(u-opening-.01)<.003||panel<.002)&&frac(y*31)<.48)hide=float3(.72,.335,.111);
   if(u>.32)hide*=.81+.19*smoothstep(0,.043,.5-u);
   c=hide*light;
   if(y>1.24&&u<(y-1.24)*.41){
      float hollow=abs(y-1.35-u*.42);
      c=float3(.854,.402,.188)*skinLight*(.94+.12*weave);
      c*=.86+.14*smoothstep(.001,.014,hollow);
   }
 }
 if(_Finish==6){
   c=dye*(d>.4?1.46:d>-.2?1.01:.68);
   if(rim>.61)c+=float3(.13,.045,.017);
 }
 if(_Finish==1){
   float3 reflected=reflect(-v,n);
   float band=reflected.y+.035*(g-.5);
   c*=band>.58?1.36:band>.16?.92:band>-.14?.44:.72;
   float spec=dot(reflected,sun);
   c+=spec>.94?float3(.65,.83,1):spec>.81?float3(.18,.24,.34):0;
   if(abs(band-.56)<.045||rim>.77) c+=float3(.24,.32,.45);
   if(g>.978) c+=.1;
 }
 if(rim>.69&&(_Finish!=7||i.uv.y>.009)) c+=float3(.044,.08,.126);
 c+=float3(.21,.069,.013)*saturate(-n.x*.78-n.z*.53)*rim;
 return half4(c,1);
 }
 ENDHLSL
 }
 }
}
