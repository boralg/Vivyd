struct VSInput
{
	float2 position : POSITION;
	float2 uv : TEXCOORD0;
};

struct VSOutput
{
	float4 position : SV_POSITION;
	float2 uv : TEXCOORD0;
};

cbuffer Params : register(b0)
{
	float4x4 Wvp;
};

VSOutput main(VSInput input)
{
	VSOutput output = (VSOutput)0;
	output.position = mul(Wvp, float4(input.position, 0, 1));
	output.uv = input.uv;

	return output;
}