Shader "Cinza/Research/Warden" {
 Properties {
  _BaseColor("Pigment",Color)=(1,1,1,1)
  _BaseMap("Albedo",2D)="white"{}
  _BumpMap("Normal",2D)="bump"{}
  _Surface("Surface",Float)=0
  _Mode("Study",Float)=1
  _Cull("Cull",Float)=0
 }
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
  Pass {
   Tags {"LightMode"="UniversalForwardOnly"}
   Cull Off
   HLSLPROGRAM
   #pragma vertex Vertex
   #pragma fragment Fragment
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
   #pragma multi_compile_fragment _ _SHADOWS_SOFT
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   CBUFFER_START(UnityPerMaterial)
   float4 _BaseColor,_BaseMap_ST;
   float _Mode,_Surface,_Cull;
   CBUFFER_END
   TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
   TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
   struct In {float4 p:POSITION;float3 n:NORMAL;float4 t:TANGENT;float2 uv:TEXCOORD0;};
   struct V {float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float4 t:TEXCOORD2;float2 uv:TEXCOORD3;};
   V Vertex(In i){
    V o;
    o.w=TransformObjectToWorld(i.p.xyz);
    o.p=TransformWorldToHClip(o.w);
    o.n=TransformObjectToWorldNormal(i.n);
    o.t=float4(TransformObjectToWorldDir(i.t.xyz,false),i.t.w*GetOddNegativeScale());
    o.uv=TRANSFORM_TEX(i.uv,_BaseMap);
    return o;
   }
   half4 Fragment(V i, FRONT_FACE_TYPE front:FRONT_FACE_SEMANTIC):SV_Target{
    float3 n=normalize(i.n)*IS_FRONT_VFACE(front,1,-1);
    float3 v=GetWorldSpaceNormalizeViewDir(i.w);
    Light key=GetMainLight(TransformWorldToShadowCoord(i.w));
    float3 l=key.direction;
    float3 h=SafeNormalize(v+l);
    bool skin=_Surface==1, fabric=_Surface==2, metal=_Surface==3;
    float3 base=_Mode<1.5?float3(.25,.25,.25):_BaseColor.rgb;
    if(_Mode>=2.5){
     base*=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb;
     if(dot(i.t.xyz,i.t.xyz)>.001){
      float3 t=normalize(i.t.xyz);
      float3 b=cross(n,t)*i.t.w;
      float3 bump=UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,i.uv),skin?.18:.52);
      n=normalize(n+t*bump.x+b*bump.y);
     }
    }
    float nl=dot(n,l);
    float diffuse=saturate((nl+.12)/1.12);
    float3 indirect=max(SampleSH(n),float3(.105,.136,.18))+.036;
    float3 lit=key.color*key.shadowAttenuation;
    float3 highlight=0;
    if(_Mode>=3.5){
     float edge=pow(1-saturate(dot(n,v)),3);
     if(skin){
      base*=lerp(float3(1.14,.77,.69),float3(1.03,.98,.91),smoothstep(-.15,.65,nl));
      diffuse=saturate((nl+.28)/1.28);
     }
     if(fabric){
      float2 cycles=i.uv*25;
      float2 fade=1-smoothstep(.14,.48,fwidth(cycles));
      float2 yarn=cos(cycles*6.283185)*fade;
      base*=1+.046*(yarn.x+yarn.y);
      highlight+=edge*.09*saturate(.45+nl);
     }
     float shine=pow(saturate(dot(n,h)),metal?72:skin?24:13);
     highlight+=shine*(metal?1.65:skin?.072:.024)*saturate(nl*6);
     if(metal)highlight+=edge*.37+pow(saturate(reflect(-v,n).y*.5+.5),6)*.4;
    }
    float3 rgb=base*(indirect+lit*diffuse*.76)+highlight*lit;
    if(_Mode>=3.5){
     float3 bounceDir=normalize(float3(-.32,.65,.82));
     float bounce=pow(saturate(dot(n,bounceDir)),2);
     float shade=1-smoothstep(.03,.64,nl*key.shadowAttenuation);
     float fresnel=pow(1-saturate(dot(n,v)),3);
     rgb+=shade*base*float3(.24,.35,.54)*bounce*(skin?1.15:.48);
     rgb+=shade*fresnel*float3(.025,.045,.067)*saturate(.5+n.y);
     if(metal){
      float3 r=reflect(-v,n);
      float strip=smoothstep(.80,.97,dot(r,normalize(float3(.32,.88,-.26))));
      rgb+=float3(.37,.53,.75)*strip;
      float peak=max(rgb.r,max(rgb.g,rgb.b));
      if(peak>.64)rgb*=(.64+.33*(1-exp(-3*(peak-.64))))/peak;
     }
    }
    if(_Mode>=4.5){
     float depth=max(0,distance(i.w,_WorldSpaceCameraPos)-2.3);
     float mist=1-exp2(-depth*.115);
     rgb=lerp(rgb,float3(.084,.128,.16),mist);
    }
    return half4(rgb,1);
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/ShadowCaster"
  UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}



