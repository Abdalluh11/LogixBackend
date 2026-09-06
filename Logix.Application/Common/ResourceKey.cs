namespace Logix.Application.Common;

public sealed class ResourceKey
{
    public Type ResourceType { get; }
    public string Key { get; }

    public ResourceKey(Type resourceType, string key)
    {
        ResourceType = resourceType;
        Key = key;
    }
}