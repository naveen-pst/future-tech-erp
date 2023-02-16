using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Threading;

namespace eTrans
{
    static class Program
    {
        static String mutexID = "eTrans";

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            //Boolean _isNotRunning;
            //using (Mutex _mutex = new Mutex(true, mutexID, out _isNotRunning))
            //{
            //    if (_isNotRunning)
            //    {
            //        Application.EnableVisualStyles();
            //        Application.SetCompatibleTextRenderingDefault(false);
            //        Application.Run(new FrmLogin());
            //    }
            //    else
            //    {
            //        MessageBox.Show(Form.ActiveForm, "eTrans Package is already running...!");
            //        return;
            //    }
            //}

            //--
            
           

            //Boolean _isNotRunning;
            //Mutex _mutex = new Mutex(true, mutexID, out _isNotRunning);
            //if (_isNotRunning)
            //{
            //    Application.EnableVisualStyles();
            //    Application.SetCompatibleTextRenderingDefault(false);
            //    Application.Run(new FrmLogin());
            //}
            //else
            //{
            //    MessageBox.Show(Form.ActiveForm, "eTrans Package is already running...!");
            //    return;
            //}

           //--

            Boolean _isNotRunning;
            Mutex _mutex = new Mutex(true, mutexID, out _isNotRunning);
            if (_isNotRunning)
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new FrmLogin());
                GC.KeepAlive(_mutex);
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "eTrans Package is already running...!");
                return;
            }
        }
    }
}
