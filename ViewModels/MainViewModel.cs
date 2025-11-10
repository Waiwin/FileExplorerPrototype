using FileExplorerPrototype.Helpers;
using FileExplorerPrototype.Models;
using FileExplorerPrototype.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Navigation;

namespace FileExplorerPrototype.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IFileSystemService _fs;

        public MainViewModel(IFileSystemService fs)
        {
            _fs = fs;
            Results = new ObservableCollection<FileResult>();
            BindingOperations.EnableCollectionSynchronization(Results, new object());
            PathText = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            FilterText = "*.*";
            IncludeSubdirectories = true;

            SearchCommand = new RelayCommand(async _ => await SearchAsync(), _ => Directory.Exists(PathText ?? string.Empty));
            OpenSelectedCommand = new RelayCommand(_ => OpenSelected(), _ => SelectedItem != null);
            RevealSelectedCommand = new RelayCommand(_ => RevealSelected(), _ => SelectedItem != null);
            ClearCommand = new RelayCommand(_ => Results.Clear(), _ => true);
        }

        private string _pathText;
        public string PathText
        {
            get => _pathText;
            set { _pathText = value; OnPropertyChanged(nameof(PathText)); }
        }
        private string _filterText;
        public string FilterText
        {
            get => _filterText;
            set { _filterText = value; OnPropertyChanged(nameof(FilterText)); }
        }

        private bool _includeSubdirectories;
        public bool IncludeSubdirectories
        {
            get => _includeSubdirectories;
            set { _includeSubdirectories = value; OnPropertyChanged(nameof(IncludeSubdirectories)); }
        }

        private string _status;
        public string Status
        {
            get => _status;
            private set { _status = value; OnPropertyChanged(nameof(Status)); }
        }

        private FileResult _selectedItem;
        public FileResult SelectedItem
        {
            get => _selectedItem;
            set { _selectedItem = value; OnPropertyChanged(nameof(SelectedItem)); CommandManager.InvalidateRequerySuggested(); }
        }

        public ObservableCollection<FileResult> Results { get; }

        public ICommand SearchCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand OpenSelectedCommand { get; }
        public ICommand RevealSelectedCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private async Task SearchAsync()
        {

            try
            {
                var pattern = string.IsNullOrWhiteSpace(FilterText) ? "*.*" : FilterText.Trim();
                var list = await _fs.SearchAsync(PathText, pattern, IncludeSubdirectories);

                Results.Clear();
                foreach (var item in list.OrderBy(f => f.Name))
                    Results.Add(item);

                Status = $"Found {Results.Count} file(s).";
            }
            catch (OperationCanceledException)
            {
                Status = "Canceled.";
            }
            catch (Exception ex)
            {
                Status = $"Error: {ex.Message}";
            }
           
        }
        private void OpenSelected()
        {
            if (SelectedItem == null) return;
            _fs.OpenInShell(SelectedItem.FullPath);
        }

        private void RevealSelected()
        {
            if (SelectedItem == null) return;
            _fs.RevealInExplorer(SelectedItem.FullPath);
        }
    }
}
