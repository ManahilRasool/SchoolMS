using System;
using System.Windows.Forms;
using SchoolManagementSystem.Database;

namespace SchoolManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Initialize DB and all tables on first run
            DBInitialize.InitializeAll();

            Application.Run(new Forms.LoginForm());
        }
    }
}