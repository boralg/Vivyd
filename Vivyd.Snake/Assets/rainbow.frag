Texture2D ShaderTexture : register(t0);
SamplerState Sampler : register(s0);

struct VSOutput
{
	float4 position : SV_POSITION;
	float2 uv : TEXCOORD0;
};

cbuffer Tint : register(b0)
{
	float Time;
	float3 _padding;
};

float4 hsvToRgb(float3 hsv) 
{
	float4 K = float4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
	float3 p = abs(frac(hsv.xxx + K.xyz) * 6.0 - K.www);

	return float4(hsv.z * lerp(K.xxx, clamp(p - K.xxx, 0.0, 1.0), hsv.y), 1.);
}

float4 main(VSOutput input) : SV_TARGET
{
	return ShaderTexture.Sample(Sampler, input.uv) * hsvToRgb(float3(Time.x, 1., 1.));
}