namespace ContextMenuManager.Models;

public sealed record ContextMenuScope(
    string Key,
    string Title,
    string Description,
    string RegistryPath);
