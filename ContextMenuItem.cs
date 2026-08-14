namespace ContextMenuManager;

public enum ItemType
{
    StaticCommand,
    ShellExtension,
    SendToShortcut
}
public class ContextMenuItem
{
    public string Name { get; set; }
    public string RegistryPath { get; set; }
    public bool IsEnabled { get; set; }
    public ItemType Type { get; set; }
    public string IconPath { get; set; }
}
