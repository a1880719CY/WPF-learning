using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace learning2;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{

    //constructor
    public MainWindow()
    {
        InitializeComponent();
        string path = AppDomain.CurrentDomain.BaseDirectory;
        MessageBox.Show(path);
        string path1 = Environment.CurrentDirectory;
        MessageBox.Show(path1);
        try
        {
            this.DataContext= new DirectoryStructureViewModel();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
        
    }

    //when windows load
    /* private void Window_Loaded(Object sender, RoutedEventArgs e)
    {
        foreach (var drive in Directory.GetLogicalDrives())
        {
            var item = new TreeViewItem();
            item.Header = drive;
            item.Tag = drive;
            item.Items.Add(null);

            item.Expanded += Folder_Expanded;
            FolderView.Items.Add(item);
        }

    } */

    //recursive function that go through the folder and add the file and folder to the treeview
    /* private void Folder_Expanded(Object sender, RoutedEventArgs e)
    {
        var item = (TreeViewItem)sender;
        if (item.Items.Count != 1 || item.Items[0] != null)
            return;

        item.Items.Clear(); 
        var fullpath = (string)item.Tag;

        //file
        var fullFileList = new List<string>();

        try
        {
            var files = Directory.GetFiles(fullpath);
            if( files.Length > 0)
            {
                fullFileList.AddRange(files);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }

        foreach (var fullFilePath in fullFileList)
        {
            var file = new TreeViewItem();
            file.Header = System.IO.Path.GetFileName(fullFilePath);
            file.Tag = fullFilePath;

            item.Items.Add(file);
        }

        //folder
        var fullDirectoryList = new List<string>();

        try
        {
            var dir = Directory.GetDirectories(fullpath);
            if( dir.Length > 0)
            {
                fullDirectoryList.AddRange(dir);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }

        foreach (var fullDirectoryPath in fullDirectoryList)
        {
            var dir = new TreeViewItem();
            dir.Header = System.IO.Path.GetFileName(fullDirectoryPath);
            dir.Tag = fullDirectoryPath;
            dir.Items.Add(null);

            dir.Expanded += Folder_Expanded;
            item.Items.Add(dir);
        }
    } */
}