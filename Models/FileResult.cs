using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileExplorerPrototype.Models
{
    public class FileResult
    {
        public string Name { get; set; }
        public string FullPath { get; set; }
        public string Directory { get; set; }
        public string Extension { get; set; }
        public long SizeBytes { get; set; }
        public DateTime LastWriteTime { get; set; }
    }
}
