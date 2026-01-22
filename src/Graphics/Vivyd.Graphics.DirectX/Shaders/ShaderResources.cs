namespace Vivyd.Graphics.DirectX.Shaders;

internal class ShaderResources<T>
{
    Dictionary<int, T>? resources;
    Action<T, int> bindResourceAction;

    public ShaderResources(Action<T, int> bindResourceAction)
    {
        this.bindResourceAction = bindResourceAction;
    }

    public void Add(T resource, int slot)
    {
        resources ??= new();
        resources[slot] = resource;
    }

    public void BindAll()
    {
        if (resources is null) return;

        foreach (var (slot, resource) in resources)
            bindResourceAction(resource, slot);
    }
}