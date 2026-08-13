using System.Collections.Generic;

namespace ContextMenuManager;

public class ContextMenuItem
{
    public string Name { get; set; }
    public string RegistryPath { get; set; }
    public bool isEnabled { get; set; }
}

public static class RegisteryService
{
    public static List<ContextMenuItem> GetContextMenuItems(string RegistryPath)
    {
        var contextMenuItems = new List<ContextMenuItem>();

        using (var key = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey(RegistryPath))
        {
            if (key != null)
            {
                foreach (var subKeyName in key.GetSubKeyNames())
                {
                    using (var subKey = key.OpenSubKey(subKeyName))
                    {
                        if (subKey != null)
                        {
                            var name = subKey.GetValue("")?.ToString() ?? subKeyName;
                            var isEnabled = subKey.GetValue("IsEnabled") as int? == 1;

                            contextMenuItems.Add(new ContextMenuItem
                            {
                                Name = name,
                                RegistryPath = $"{RegistryPath}\\{subKeyName}",
                                isEnabled = isEnabled
                            });
                        }
                    }
                }
            }
        }

        return contextMenuItems;
    }
}
