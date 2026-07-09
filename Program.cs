using System;
using System.Windows.Forms;

namespace _20233801_nguyenhangiang_lab10
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MenuTongHop());
        }
    }
}