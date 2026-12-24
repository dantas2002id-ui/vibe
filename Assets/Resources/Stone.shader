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
 if(_Finish>3.5){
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
 if(_Finish==1){
   float3 reflected=reflect(-v,n);
   float band=reflected.y+.035*(g-.5);
   c*=band>.58?1.36:band>.16?.92:band>-.14?.44:.72;
   float spec=dot(reflected,sun);
   c+=spec>.94?float3(.65,.83,1):spec>.81?float3(.18,.24,.34):0;
   if(abs(band-.56)<.045||rim>.77) c+=float3(.24,.32,.45);
   if(g>.978) c+=.1;
 }
 if(rim>.69) c+=float3(.044,.08,.126);
 c+=float3(.21,.069,.013)*saturate(-n.x*.78-n.z*.53)*rim;
 return half4(c,1);
 }
 ENDHLSL
 }
 }
}
