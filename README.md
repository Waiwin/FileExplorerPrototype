# FileExplorerPrototype

A tiny **WPF (.NET Framework 4.8)** file explorer built with **MVVM**.  
Enter a **Path** and **Filter** (e.g., 'C:\', '*.txt') to list files (optionally include subfolders).  
Double-click to open with the default app or right-click → **Open Containing Folder**.

## Build & Run
1. Open 'FileExplorerPrototype.sln' in **Visual Studio 2022**.
2. Restore NuGet packages.
3. Set startup project to 'FileExplorerPrototype'.
4. Press **F5**.

## How to Use
- Path example: 'C:\Users\<you>\Documents'  
- Filter example: '*.*, '*.txt', '*.cs'  
- **Search** → results load into the grid.  
- **Clear** → empties the grid.  
- Double-click a row to **Open**; right-click → **Open Containing Folder**.

## Tech Notes
- **MVVM**: View (XAML), ViewModel (state + commands), Model (FileResult).
- **Async search** keeps UI responsive; results applied on the UI thread.
- **Dependency Injection**: Microsoft.Extensions.DependencyInjection
  - IFileSystemService = **Singleton**
  - MainViewModel, MainWindow = **Transient**