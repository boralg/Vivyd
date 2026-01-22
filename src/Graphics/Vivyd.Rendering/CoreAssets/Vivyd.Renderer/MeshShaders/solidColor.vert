struct VSInput
{
	float2 position : POSITION;
};

struct VSOutput
{
	float4 position : SV_POSITION;
};

cbuffer Params : register(b0)
{
	float4x4 Wvp;
};

VSOutput main(VSInput input)
{
	VSOutput output = (VSOutput)0;
	output.position = mul(Wvp, float4(input.position, 0, 1));

	return output;
}