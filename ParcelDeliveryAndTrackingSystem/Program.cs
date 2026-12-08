using System;
using System.Windows.Forms;
using ParcelDeliveryAndTrackingSystem.Database;
using ParcelDeliveryAndTrackingSystem.Forms;

namespace ParcelDeliveryAndTrackingSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            DatabaseInitializer.Initialize();
            Application.Run(new AdminDashboardForm());
        }
    }
}
