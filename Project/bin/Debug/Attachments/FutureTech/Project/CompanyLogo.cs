using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading;

namespace eTrans
{
    public partial class CompanyLogo : Form
    {
        int Check = 0;
        int Step = 0;

        public CompanyLogo()
        {
            InitializeComponent();
        }

        private void CompanyLogo_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
            ProgressBar.Minimum = 0;

            lblStatus1.Location = new Point(210, 136);
            lblStatus1.Text = "Initializing.....";
            Timer1.Start();
            Timer2.Start();
        }
       
        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (Step <= ProgressBar.Maximum)
            {
                ProgressBar.PerformStep();
            }
            else
            {
                Timer1.Stop();
                Timer2.Stop();

                FrmLogin chFrmLogin = new FrmLogin();
                chFrmLogin.Show();
                this.Hide();
            }
            Step = Step + 10;   
        }

        private void Timer2_Tick(object sender, EventArgs e)
        {
            if (Check <= 10)
            {
                lblStatus1.Location = new Point(210, 136);
                lblStatus1.Text = "Initializing......";
            }
            else if (Check >= 10 && Check <= 40)
            {
                lblStatus1.Location = new Point(186, 136);
                lblStatus1.Text = "Loading Components......";
            }
            else if (Check >= 40 && Check <= 60)
            {
                lblStatus1.Location = new Point(186, 136);
                lblStatus1.Text = "Connecting Database......";
            }
            else
            {
                lblStatus1.Location = new Point(208, 136);
                lblStatus1.Text = "Please Wait......";
            }
            Check = Check + 3;
        }
    }
}