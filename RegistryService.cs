using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Win32;

namespace ContextMenuManager;
public static class RegistryService
{
    public static List<ContextMenuItem> GetContextMenuItemsForCategory(IEnumerable<string> registrySubPaths)
    {
        var contextMenuItems = new List<ContextMenuItem>();
        if (registrySubPaths == null) return contextMenuItems;

        RegistryKey[] rootKeys = new RegistryKey[]
        {
            Registry.ClassesRoot,
            Registry.CurrentUser.OpenSubKey(@"Software\Classes"),
        };

        foreach (var rootKey in rootKeys)
        {
            if (rootKey == null) continue;
            foreach (var subPath in registrySubPaths)
            {
                try
                {
                    using (RegistryKey subKey = rootKey.OpenSubKey(subPath))
                    {
                        if (subKey == null) continue;
                        bool isShellEx = subPath.Contains("shellex", StringComparison.OrdinalIgnoreCase);

                        string[] subKeyNames;
                        try { subKeyNames = subKey.GetSubKeyNames(); }
                        catch { continue; }

                        foreach (var subKeyName in subKeyNames)
                        {
                            try
                            {
                                using (RegistryKey subkey = subKey.OpenSubKey(subKeyName))
                                {
                                    if (subkey == null) continue;

                                    string displayName = GetDisplayName(subkey, subKeyName, isShellEx);
                                    bool isEnabled = CheckIfEnabled(subkey);
                                    string rawIcon = subkey.GetValue("Icon")?.ToString() ?? "";
                                    string cleanIcon = rawIcon.Split(',')[0].Replace("\"", "").Trim();

                                    contextMenuItems.Add(new ContextMenuItem
                                    {
                                        Name = displayName,
                                        RegistryPath = subkey.Name,
                                        IconPath = cleanIcon,
                                        IsEnabled = isEnabled,
                                        Type = isShellEx ? ItemType.ShellExtension : ItemType.StaticCommand
                                    });
                                }
                            }
                            catch
                            {
                                // ignore per-subkey errors
                            }
                        }
                    }
                }
                catch
                {
                    // ignore per-path errors
                }
            }
        }
        return contextMenuItems;
    }
    public static List<ContextMenuItem> GetSendToItems()
    {
        var contextMenuItems = new List<ContextMenuItem>();
        string sendToFolder = Environment.GetFolderPath(Environment.SpecialFolder.SendTo);
        if (Directory.Exists(sendToFolder))
        {
            try
            {
                foreach (var filePath in Directory.GetFiles(sendToFolder))
                {
                    try
                    {
                        string fileName = Path.GetFileNameWithoutExtension(filePath);
                        bool isHidden = (File.GetAttributes(filePath) & FileAttributes.Hidden) == FileAttributes.Hidden;
                        contextMenuItems.Add(new ContextMenuItem
                        {
                            Name = fileName,
                            RegistryPath = filePath,
                            IsEnabled = !isHidden,
                            IconPath = filePath,
                            Type = ItemType.SendToShortcut
                        });
                    }
                    catch
                    {
                        // ignore file-specific IO errors and continue with next file
                    }
                }
            }
            catch
            {
                // ignore directory access errors
            }
        }
        return contextMenuItems;
    }

    private static string GetDisplayName(RegistryKey key, string KeyName, bool isShellEx)
    {
        try
        {
            if (!isShellEx)
            {
                object mui = key.GetValue("MUIVerb");
                if (mui != null) return mui.ToString();
                object defaultValue = key.GetValue("");
                if (defaultValue != null && !string.IsNullOrEmpty(defaultValue.ToString())) return defaultValue.ToString();
            }
        }
        catch
        {
            // ignore registry read errors and fall back to key name
        }
        return KeyName;
    }

    private static string GetIconPath(RegistryKey key)
    {
        try
        {
            // Common locations for icon paths: an "Icon" value or a "DefaultIcon" subkey
            object iconValue = key.GetValue("Icon");
            if (iconValue != null && !string.IsNullOrEmpty(iconValue.ToString())) return iconValue.ToString();

            using (RegistryKey defaultIcon = key.OpenSubKey("DefaultIcon"))
            {
                if (defaultIcon != null)
                {
                    object def = defaultIcon.GetValue("");
                    if (def != null && !string.IsNullOrEmpty(def.ToString())) return def.ToString();
                }
            }
        }
        catch
        {
            // ignore registry read errors
        }

        return string.Empty;
    }

    private static bool CheckIfEnabled(RegistryKey key)
    {
        try
        {
            bool hasLegacyDisable = key.GetValue("LegacyDisable") != null;
            bool hasProgrammatic = key.GetValue("ProgrammaticAccessOnly") != null;
            return !hasLegacyDisable && !hasProgrammatic;
        }
        catch
        {
            // If we can't read the values, assume disabled to be safe
            return false;
        }
    }

    public static void ToggleItemState(ContextMenuItem contextMenuItem, bool enable)
    {
        if (contextMenuItem.Type == ItemType.StaticCommand)
        {
            string[] parts = contextMenuItem.RegistryPath.Split('\\', 2);
            using var rootKey = RegistryKey.OpenBaseKey(
                parts[0] == "HKEY_CLASSES_ROOT" ? RegistryHive.ClassesRoot : RegistryHive.CurrentUser, RegistryView.Default);
            using var key = rootKey.OpenSubKey(parts[1], writable: true);
            if (key != null)
            {
                if (enable)
                {
                    key.DeleteValue("LegacyDisable", false);
                }
                else
                {
                    key.SetValue("LegacyDisable", string.Empty);
                }
            }
            else if (contextMenuItem.Type == ItemType.SendToShortcut)
            {
                if (File.Exists(contextMenuItem.RegistryPath))
                {
                    FileAttributes attr = File.GetAttributes(contextMenuItem.RegistryPath);
                    if(!enable)
                    {
                        File.SetAttributes(contextMenuItem.RegistryPath, attr | FileAttributes.Hidden);
                    }
                    else
                    {
                        File.SetAttributes(contextMenuItem.RegistryPath, attr & ~FileAttributes.Hidden); 
                    } 
                }
            }
        }
    }
}





