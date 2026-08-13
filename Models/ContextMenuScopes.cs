using System.Collections.Generic;

namespace ContextMenuManager.Models;

public static class ContextMenuScopes
{
    public static IReadOnlyList<ContextMenuScope> All { get; } =
    [
        new("file", "File", "Context-menu actions shown for files.", "*\\shell"),
        new("folder", "Folder", "Context-menu actions shown when a folder is selected.", "Directory\\shell"),
        new("directory", "Directory", "Context-menu actions associated with directory objects.", "Folder\\shell"),
        new("background", "Background", "Context-menu actions shown in a folder background.", "Directory\\Background\\shell"),
        new("desktop", "Desktop", "Context-menu actions shown on the desktop background.", "DesktopBackground\\shell"),
        new("disk", "Disk", "Context-menu actions shown for drives.", "Drive\\shell"),
        new("objects", "Objects", "Context-menu actions shared by filesystem objects.", "AllFilesystemObjects\\shell"),
        new("this-pc", "This PC", "Context-menu actions shown for This PC.", "CLSID\\{20D04FE0-3AEA-1069-A2D8-08002B30309D}\\shell"),
        new("recycle-bin", "Recycle Bin", "Context-menu actions shown for the Recycle Bin.", "CLSID\\{645FF040-5081-101B-9F08-00AA002F954E}\\shell"),
        new("library", "Library", "Context-menu actions associated with library folders.", "LibraryFolder\\shell")
    ];
}
