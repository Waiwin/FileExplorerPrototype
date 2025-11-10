using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using FileExplorerPrototype.Services;
using FileExplorerPrototype.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace FileExplorerPrototype
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private ServiceProvider serviceProvider;

        private void OnStartup(object sender, StartupEventArgs e)
        {
            var services = new ServiceCollection();

            services.AddSingleton<IFileSystemService,FileSystemService>();

            services.AddTransient<MainViewModel>();
            services.AddTransient<MainWindow>();

            serviceProvider = services.BuildServiceProvider();

            var window = serviceProvider.GetRequiredService<MainWindow>();
            window.Show();
        }

        private void OnExit(object sender, ExitEventArgs e)
        {
            serviceProvider?.Dispose();
        }
    }
}
