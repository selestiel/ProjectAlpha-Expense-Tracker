using System.Windows;
using ProjectAlpha.Services;
using ProjectAlpha.ViewModels;

namespace ProjectAlpha
{
    /// <summary>
    /// Application entry point acting as the Composition Root  for dependency wiring.
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Wire concrete services into ViewModels before displaying the main window
            IDatabaseService databaseService = new DatabaseService();
            var mainViewModel = new MainViewModel(databaseService);
            var mainWindow = new MainWindow
            {
                DataContext = mainViewModel
            };
            mainWindow.Show();
        }
    }

}
