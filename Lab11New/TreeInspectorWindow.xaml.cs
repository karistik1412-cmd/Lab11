using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Lab11New.Controls;

namespace Lab11New;

public partial class TreeInspectorWindow : Window
{
    private readonly Window _inspectedWindow;
    private readonly NotificationControl _notification;

    public TreeInspectorWindow(Window inspectedWindow, NotificationControl notification)
    {
        InitializeComponent();
        _inspectedWindow = inspectedWindow;
        _notification = notification;
        RefreshTrees();
    }

    private void RefreshTrees()
    {
        VisualTreeView.Items.Clear();
        LogicalTreeView.Items.Clear();

        var visualRoot = BuildVisualNode(_inspectedWindow);
        var logicalRoot = BuildLogicalNode(_inspectedWindow, 0);
        VisualTreeView.Items.Add(visualRoot);
        LogicalTreeView.Items.Add(logicalRoot);
        visualRoot.IsExpanded = true;
        logicalRoot.IsExpanded = true;

        CountsText.Text = $"Окно: visual {CountVisualDescendants(_inspectedWindow)} / logical {CountLogicalDescendants(_inspectedWindow)}" +
                          $"    ·    NotificationControl: visual {CountVisualDescendants(_notification)} / logical {CountLogicalDescendants(_notification)}";
    }

    private static TreeViewItem BuildVisualNode(DependencyObject element)
    {
        var node = new TreeViewItem { Header = Describe(element) };
        var childCount = VisualTreeHelper.GetChildrenCount(element);
        for (var i = 0; i < childCount; i++)
            node.Items.Add(BuildVisualNode(VisualTreeHelper.GetChild(element, i)));
        return node;
    }

    private static TreeViewItem BuildLogicalNode(object element, int depth)
    {
        var node = new TreeViewItem { Header = Describe(element) };
        if (depth >= 100 || element is not DependencyObject dependencyObject)
            return node;

        foreach (var child in LogicalTreeHelper.GetChildren(dependencyObject))
            node.Items.Add(BuildLogicalNode(child, depth + 1));
        return node;
    }

    private static string Describe(object element)
    {
        if (element is string text)
            return $"Text: \"{Shorten(text)}\"";

        var name = element switch
        {
            FrameworkElement frameworkElement when !string.IsNullOrWhiteSpace(frameworkElement.Name)
                => $"  [{frameworkElement.Name}]",
            FrameworkContentElement contentElement when !string.IsNullOrWhiteSpace(contentElement.Name)
                => $"  [{contentElement.Name}]",
            _ => string.Empty
        };

        var detail = element switch
        {
            TextBlock textBlock when !string.IsNullOrWhiteSpace(textBlock.Text)
                => $" — \"{Shorten(textBlock.Text)}\"",
            Button button when button.Content is string content
                => $" — \"{Shorten(content)}\"",
            ToggleButton toggle when toggle.IsChecked.HasValue
                => toggle.IsChecked.Value ? " — Checked" : " — Unchecked",
            _ => string.Empty
        };

        return element.GetType().Name + name + detail;
    }

    private static string Shorten(string value) =>
        value.Length <= 48 ? value : value.Substring(0, 45) + "…";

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
}
