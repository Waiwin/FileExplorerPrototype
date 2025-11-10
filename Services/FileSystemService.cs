using FileExplorerPrototype.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FileExplorerPrototype.Services
{
    public class FileSystemService : IFileSystemService
    {
        public async Task<IList<FileResult>> SearchAsync(string rootPath, string pattern, bool includeSubdirs)
        {
            return await Task.Run(() =>
            {
                var results = new List<FileResult>();
                if (string.IsNullOrWhiteSpace(rootPath) || !Directory.Exists(rootPath))
                    return results;

                var searchOption = includeSubdirs ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;

                var pending = new Stack<string>();
                pending.Push(rootPath);

                while (pending.Count > 0)
                {
                   
                    var current = pending.Pop();

                    try
                    {
                        foreach (var file in Directory.EnumerateFiles(current, pattern, SearchOption.TopDirectoryOnly))
                        {
                           
                            try
                            {
                                var fi = new FileInfo(file);
                                results.Add(new FileResult
                                {
                                    Name = fi.Name,
                                    FullPath = fi.FullName,
                                    Directory = fi.DirectoryName,
                                    Extension = fi.Extension,
                                    SizeBytes = fi.Exists ? fi.Length : 0,
                                    LastWriteTime = fi.Exists ? fi.LastWriteTime : DateTime.MinValue
                                });
                            }
                            catch {}
                        }

                        if (includeSubdirs)
                        {
                            foreach (var dir in Directory.EnumerateDirectories(current, "*", SearchOption.TopDirectoryOnly))
                            {
                                pending.Push(dir);
                            }
                        }
                    }
                    catch {}
                }

                return results;
            });
        }

        public void OpenInShell(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            var psi = new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            };
            Process.Start(psi);
        }

        public void RevealInExplorer(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            if (File.Exists(path))
            {
                Process.Start("explorer.exe", "/select,\"" + path + "\"");
            }
            else if (Directory.Exists(path))
            {
                Process.Start("explorer.exe", "\"" + path + "\"");
            }
        }
    }
}
