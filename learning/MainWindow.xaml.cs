using System.Windows;
using System.Windows.Input;
using WpfAnimatedGif;
using System;
using System.IO;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
namespace desktop_pet;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        this.MouseLeftButtonDown += (s, e) => DragMove();
        var t = new TreeViewItem();

        // Optional: Set starting location
        this.Left = 100;
        this.Top = 100;
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        
    }

    private void ApplyButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Hi");
        MessageBox.Show(this.TextBox1.Text);

    }

    private void ResetButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Reset");
        this.Checkbox1.IsChecked = false;
        

    }
}