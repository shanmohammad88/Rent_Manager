using System;
using System.Windows.Forms;
using RentalManager.Data; // ✅ Add this line to access DbHelper

namespace RentalManager
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Initialize the database first (creates DB + tables if missing)
            DbHelper.InitializeDatabase();

            // Initialize default WinForms settings
            ApplicationConfiguration.Initialize();

            // Start the application with LoginForm
            Application.Run(new UI.LoginForm());
        }
    }
}
