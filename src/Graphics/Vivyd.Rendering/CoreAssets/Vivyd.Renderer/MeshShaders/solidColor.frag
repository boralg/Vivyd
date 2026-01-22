struct VSOutput
{
	float4 position : SV_POSITION;
};

cbuffer Params : register(b0)
{
	float4 Color;
};

float4 main(VSOutput input) : SV_TARGET
{
	return Color;
}