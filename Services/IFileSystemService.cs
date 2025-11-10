using FileExplorerPrototype.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FileExplorerPrototype.Services
{
    public interface IFileSystemService
    {
        Task<IList<FileResult>> SearchAsync(string rootPath, string pattern, bool includeSubdirs);
        void OpenInShell(string path);
        void RevealInExplorer(string path);
    }
}
