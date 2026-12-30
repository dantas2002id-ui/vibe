#ifndef CINZA_MATERIALS
#define CINZA_MATERIALS
float _Natural;
sampler2D _Scan, _Portrait;
float4 _ArcOrigin,_ArcEnd,_ArcColor;
float3 sampleTile(float2 uv,float2 offset){
 float2 f=1-abs(frac(uv*.5)*2-1);
 return tex2D(_Scan,offset*.5+.008+.484*f).rgb;
}
float3 arcLight(float3 p){
 float3 path=_ArcEnd.xyz-_ArcOrigin.xyz;
 float3 delta=p-_ArcOrigin.xyz;
 delta-=path*saturate(dot(delta,path)/max(.00001,dot(path,path)));
 return _ArcColor.rgb*(_ArcColor.a/(.16+dot(delta,delta)*2.7));
}
float3 torchLight(float3 p){
 float2 v=float2(p.x+p.z,p.x-p.z)*.707107;
 float2 b=float2(-.5*v.x+.866025*v.y,-.866025*v.x-.5*v.y);
 float2 c=float2(-.5*v.x-.866025*v.y,.866025*v.x-.5*v.y);
 v=v.x>b.x?v:b;
 if(c.x>v.x)v=c;
 float3 d=float3(v.x-7.63,abs(v.y)-1.68,p.y-1.78);
 return float3(1,.303,.065)*max(0,1.95/(.39+dot(d,d))-.033)*(.96+.08*sin(_Time.y*15+p.x));
}
#endif
