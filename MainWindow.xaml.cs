using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace ContextMenuManager;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    private void NavigationView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
    {
        if (args.InvokedItemContainer is not NavigationViewItem item || item.Tag is not string typeName)
        {
            return;
        }

        var pageType = typeof(MainWindow).Assembly.GetType(typeName);
        if (pageType is not null && typeof(Page).IsAssignableFrom(pageType))
        {
            ContentFrame.Navigate(pageType);
        }
    }
}
