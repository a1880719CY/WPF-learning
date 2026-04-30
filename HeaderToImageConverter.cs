using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using System.Windows;
    
namespace learning2
{
    [ValueConversion(typeof(DirectoryItemType), typeof(BitmapImage))]
    public class HeaderToImageConverter:IValueConverter
    {
        public static HeaderToImageConverter Instance = new HeaderToImageConverter();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            //var path = (string)value;
            //var name = System.IO.Path.GetFileName(path);

            /* if (path == null){
                return null;
            } */

            var image = "file.png";


            switch ((DirectoryItemType)value)
            {
                case DirectoryItemType.Drive:
                    image = "cat.png";
                    break;
                case DirectoryItemType.Folder:
                    image = "works.png";
                    break;
                case DirectoryItemType.File:
                    image = "file.png";
                    break;
            }

            /* if (string.IsNullOrEmpty(name))
            {
                image = "cat.png";
            } else if(new FileInfo(path).Attributes.HasFlag(FileAttributes.Directory))
            {
                image = "works.png";
            } */
            
            var test = new BitmapImage(new Uri($"pack://application:,,,/Images/{image}"));
            return test;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}