using System;
using System.Windows;

namespace WpfLoginApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Initialize Database
            try
            {
                DatabaseHelper.InitializeDatabase();
                Console.WriteLine("✓ Application started successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing database: {ex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}