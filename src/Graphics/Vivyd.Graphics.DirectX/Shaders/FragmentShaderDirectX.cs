using SharpDX.D3DCompiler;
using SharpDX.Direct3D11;
using Vivyd.Graphics.DirectX.Textures;
using D3D11 = SharpDX.Direct3D11;

namespace Vivyd.Graphics.DirectX.Shaders;

/// <inheritdoc />
public class FragmentShaderDirectX : ShaderDirectX, IFragmentShader
{
    public PixelShader FragmentShader { get; }

    ShaderResources<ShaderResourceView> textureViews;
    ShaderResources<SamplerState> textureSamplerStates;
    Dictionary<int, TextureSampler> textureSamplers;

    public FragmentShaderDirectX(Device device, ShaderBytecode bytecode) : base(device)
    {
        FragmentShader = new PixelShader(device, bytecode);

        textureViews = new(ApplyResourceView);
        textureSamplerStates = new(ApplyTextureSampler);
        textureSamplers = new();
    }

    protected override void ApplyConstantBuffer() =>
        device.ImmediateContext.PixelShader.SetConstantBuffer(0, constantBuffer);
    protected override void ApplyResourceView(ShaderResourceView view, int slot) =>
        device.ImmediateContext.PixelShader.SetShaderResource(slot, view);
    protected void ApplyTextureSampler(SamplerState sampler, int slot) =>
        device.ImmediateContext.PixelShader.SetSampler(slot, sampler);

    void CheckSlot(int slot)
    {
        if (slot < 0 || slot > 15)
            throw new ArgumentOutOfRangeException(nameof(slot), "The slot index must be between 0 and 15.");
    }

    public void SetTexture(ITexture texture, int slot = 0)
    {
        if (texture is not TextureDirectX textureDirectX)
            throw new ArgumentException(
                $"The texture of type '{texture.GetType().Name}' is not assignable to the fragment shader of type '{GetType().Name}'." + 
                $" Expected type is '{nameof(TextureDirectX)}'.",
                nameof(texture));

        if (textureDirectX.View is null)
            throw new ArgumentException(
                "The texture cannot be sampled, therefore it is not assignable to the fragment shader.",
                nameof(texture));

        //CheckSlot(slot);

        textureViews.Add(textureDirectX.View, slot);
        if (IsBound) ApplyResourceView(textureDirectX.View, slot);
    }

    public void SetTextureSampler(TextureSampler textureSampler, int slot = 0)
    {
        //CheckSlot(slot);

        if (textureSamplers.TryGetValue(slot, out var registeredSampler) && textureSampler == registeredSampler)
            return;

        SamplerStateDescription description = new()
        {
            AddressU = (D3D11.TextureAddressMode)textureSampler.AddressU,
            AddressV = (D3D11.TextureAddressMode)textureSampler.AddressV,
            AddressW = (D3D11.TextureAddressMode)textureSampler.AddressU,
            Filter = textureSampler.FilterMode == TextureFilterMode.Point ? Filter.MinMagMipPoint : Filter.MinMagMipLinear,
        };

        SamplerState sampler = new(device, description);

        textureSamplers[slot] = textureSampler;
        textureSamplerStates.Add(sampler, slot);
        if (IsBound) ApplyTextureSampler(sampler, slot);
    }

    public override void Bind()
    {
        device.ImmediateContext.PixelShader.Set(FragmentShader);

        textureViews.BindAll();
        textureSamplerStates.BindAll();

        base.Bind();
    }

    public override void Dispose()
    {
        base.Dispose();
        FragmentShader.Dispose();
    }
}