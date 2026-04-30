using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace learning2
{
    public class DirectoryItem
    {
        public DirectoryItemType Type { get; set; }
        public string FullPath { get; set; }
        public string Name { get { return this.Type == DirectoryItemType.Drive ? this.FullPath : System.IO.Path.GetFileName(this.FullPath); } }
    }
}