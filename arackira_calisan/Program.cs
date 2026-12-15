using System;
using System.Windows.Forms;
using arackira.Data;
using arackira.Forms;

namespace arackira_calisan
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string connStr = "Host=127.0.0.1;Port=5432;Database=arackira_v2;Username=postgres;Password=postgres";
            var db = new VeriTabani(connStr);

            Application.Run(new AnaForm(db));
        }
    }
}
