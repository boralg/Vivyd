struct VSOutput
{
	float4 position : SV_POSITION;
	float2 uv : TEXCOORD0;
};

cbuffer QuadBuilderInfo : register(b0)
{
	float4x4 Wvp;
	float2 TextureSize;
	float PixelsPerUnit;
	int VertexStart;
};

struct QuadDescription
{
    float2 position;
    float2 pivot;
    float2 scale;
    float2 topLeftUv;
    float2 uvSize;
    float rotation;
    float relativeScale;
};

StructuredBuffer<QuadDescription> quads : register(t0);

float2 rotate(float2 vec, float angle) 
{
	float c = cos(angle), s = sin(angle);
	return float2(vec.x * c - vec.y * s, vec.x * s + vec.y * c);
}

VSOutput main(uint vertexId : SV_VertexID)
{
	vertexId += VertexStart;
	QuadDescription quad = quads[vertexId / 6]; 

	float2 vertices[6] = { 
		float2(0, 0), float2(1, 0), float2(0, 1),
		float2(1, 1), float2(0, 1), float2(1, 0),
	};
	
	// get the current quad vertex based on the vertex id
    float2 position = vertices[vertexId % 6];


	// scale and rotate around the pivot (also offset the quad by the pivot if specified by RenderTransform)
	position -= quad.pivot;

	position *= quad.scale;
	if (quad.relativeScale == 1) position *= quad.uvSize / PixelsPerUnit; // RenderTransform: scale by relative texture size in the world too
	
	position = rotate(position, quad.rotation);

	if (quad.relativeScale == 0) position += quad.pivot * quad.scale; // RenderArea: add back the pivot (location is exactly described by the rectangle)


	// move to the specified position
	position += quad.position;
	
	VSOutput output = (VSOutput)0;
	output.position = mul(Wvp, float4(position, 0, 1));

	float2 uvs[6] = { 
		float2(0, 1), float2(1, 1), float2(0, 0),
		float2(1, 0), float2(0, 0), float2(1, 1),
	};

	float2 uv = uvs[vertexId % 6];

	// transform the uv-s to conform to the desired region of the texture
	output.uv = ((float2(1, 1) - uv) * quad.topLeftUv + uv * (quad.uvSize + quad.topLeftUv)) / TextureSize;

	return output;
}