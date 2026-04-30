using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using System.Windows;

namespace learning2
{
    public static class DirectoryStructure
    {
        public static List<DirectoryItem> GetLogicalDrives(){
            return Directory.GetLogicalDrives().Select(drive => new DirectoryItem { FullPath = drive, Type = DirectoryItemType.Drive }).ToList();
        }

        public static List<DirectoryItem> GetDirectoryContents(string fullpath)
        {

            var items = new List<DirectoryItem>();

            try
            {
                var files = Directory.GetFiles(fullpath);
                if( files.Length > 0)
                {
                    items.AddRange(files.Select(file => new DirectoryItem { FullPath = file, Type = DirectoryItemType.File }));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            //folder

            try
            {
                var dir = Directory.GetDirectories(fullpath);
                if( dir.Length > 0)
                {
                    items.AddRange(dir.Select(dir => new DirectoryItem { FullPath = dir, Type = DirectoryItemType.Folder }));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return items;
        }
        public static string GetFileFolderName(string path)
        {
            return new System.IO.FileInfo(path).Name;
        }
    }
}