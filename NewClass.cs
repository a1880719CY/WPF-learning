using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
namespace learning2
{
    public class NewClass : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged = (sender, e) => { };
        public override string ToString()
        {
            return "Hello World";
        }
    }
    
}