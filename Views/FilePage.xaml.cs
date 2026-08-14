using System.Collections.Generic;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace ContextMenuManager.Views;

public sealed partial class FilePage : Page
{
    public List<ContextMenuItem> DataList { get; set; }
    public FilePage()
    {
        InitializeComponent();
        
        string[] filePaths = new string[]
        {
            @"*\shell",
            @"*\shellex\ContextMenuHandlers",
            @"AllFilesystemObjects\shell",
            @"AllFilesystemObjects\shellex\ContextMenuHandlers"
        };
        DataList = RegistryService.GetContextMenuItemsForCategory(filePaths);
    }

    private void ToggleSwitch_Toggled(object sender, RoutedEventArgs e)
    {
        if (sender is ToggleSwitch toggle && toggle.DataContext is ContextMenuItem item)
        {
            RegistryService.ToggleItemState(item, toggle.IsOn);
        }
    }
}
