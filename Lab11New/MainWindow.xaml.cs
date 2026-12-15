using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using Lab11New.ViewModels;

namespace Lab11New;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
        Loaded += (_, _) => Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(UpdateTreeCounts));
    }

    private void UpdateTreeCounts()
    {
        var windowVisuals = CountVisualDescendants(this);
        var windowLogical = CountLogicalDescendants(this);
        var notificationVisuals = CountVisualDescendants(Notice);
        var notificationLogical = CountLogicalDescendants(Notice);
        TreeCountText.Text = $"Окно: visual {windowVisuals} / logical {windowLogical}    ·    " +
                             $"Уведомление: visual {notificationVisuals} / logical {notificationLogical}";
    }

    private static int CountVisualDescendants(DependencyObject root)
    {
        var count = 0;
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            count++;
            count += CountVisualDescendants(child);
        }
        return count;
    }

    private static int CountLogicalDescendants(DependencyObject root)
    {
        var count = 0;
        Visit(root);
        return count;

        void Visit(DependencyObject parent)
        {
            foreach (var child in LogicalTreeHelper.GetChildren(parent))
            {
                count++;
                if (child is DependencyObject dependencyObject)
                    Visit(dependencyObject);
            }
        }
    }

    private void Header_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed)
            DragMove();
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
    private void CloseWindowButton_Click(object sender, RoutedEventArgs e) => Close();

    private void Notice_CloseRequested(object sender, RoutedEventArgs e) => Notice.Visibility = Visibility.Collapsed;

    private void OpenTreeInspector_Click(object sender, RoutedEventArgs e)
    {
        var inspector = new TreeInspectorWindow(this, Notice) { Owner = this };
        inspector.ShowDialog();
    }
}
