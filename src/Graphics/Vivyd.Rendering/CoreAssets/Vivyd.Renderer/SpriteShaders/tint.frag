Texture2D ShaderTexture : register(t0);
SamplerState Sampler : register(s0);

struct VSOutput
{
	float4 position : SV_POSITION;
	float2 uv : TEXCOORD0;
};

cbuffer Tint : register(b0)
{
	float4 Color;
};

float4 main(VSOutput input) : SV_TARGET
{
	return ShaderTexture.Sample(Sampler, input.uv) * Color;
}