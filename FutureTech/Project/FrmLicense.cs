using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

using eTrans.Modules;

namespace eTrans
{
    public partial class FrmLicense : Form
    {
        FrmLogin chFrmLogin = new FrmLogin();
        public FrmLicense()
        {
            InitializeComponent();
        }       

        private void FrmLicense_Load(object sender, EventArgs e)
        {
            GetLicenseInfo();           
        }


        public void GetLicenseInfo()
        { 
            int tmpLng;
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";
            tQuery = "select * from [License] ";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                
                string Msg = "S08-04-010000-04-00300-01; Prayukti Software Technologies (eTrans Software Ver. 1.0)";
                rdAccept.Visible = false;
                rdDecline.Visible = false;
                txtCompany.Visible = false;
                lblCompany.Location = new System.Drawing.Point(18, 474);
                string Ver = Msg;
                string Name = FrmLogin.MsgText;
                string Lic = FrmLogin.LicText;
                lblVersion.Text = "Version: " + (Ver.Substring(8, 1)) + "." + (Ver.Substring(10, 1)) + "";
                lblCompany.Text = "Licensed to: M/s " + Name + Environment.NewLine + "License No: " + Lic + Environment.NewLine + "License Date: " + (Lic.Substring(23, 2)) + "/" + (Lic.Substring(14, 2)) + "/20" + (Lic.Substring(1, 2));
                lblLicense.Text = FrmLogin.NO_OF_LIC_USERS.ToString();

                rtbEULA.Text = table.Rows[0]["AgreeText"].ToString();

                tmpLng = rtbEULA.Find("End User License Agreement (EULA)");
                rtbEULA.SelectionStart = tmpLng;
                rtbEULA.SelectionLength = "End User License Agreement (EULA)".Length;
                rtbEULA.SelectionFont = new Font("Courier New", 9, FontStyle.Bold);
                rtbEULA.SelectionColor = Color.Red;
                rtbEULA.SelectionAlignment = HorizontalAlignment.Center;
                rtbEULA.SelectionFont = new Font(rtbEULA.Font, rtbEULA.SelectionFont.Style | FontStyle.Underline);


                tmpLng = rtbEULA.Find("IMPORTANT - READ CAREFULLY:");
                rtbEULA.SelectionStart = tmpLng;
                rtbEULA.SelectionLength = "IMPORTANT - READ CAREFULLY:".Length;
                rtbEULA.SelectionFont = new Font(rtbEULA.Font, rtbEULA.SelectionFont.Style | FontStyle.Bold);
                rtbEULA.SelectionColor = Color.Violet;
                rtbEULA.SelectionFont = new Font(rtbEULA.Font, rtbEULA.SelectionFont.Style | FontStyle.Underline);


                tmpLng = rtbEULA.Find("CopyRight");
                rtbEULA.SelectionStart = tmpLng;
                rtbEULA.SelectionLength = "CopyRight".Length;
                rtbEULA.SelectionFont = new Font(rtbEULA.Font, rtbEULA.SelectionFont.Style | FontStyle.Bold);
                rtbEULA.SelectionColor = Color.Violet;
                rtbEULA.SelectionFont = new Font(rtbEULA.Font, rtbEULA.SelectionFont.Style | FontStyle.Underline);


                tmpLng = rtbEULA.Find("Prayukti Software Technologies,");
                rtbEULA.SelectionStart = tmpLng;
                rtbEULA.SelectionLength = "Prayukti Software Technologies,".Length;
                rtbEULA.SelectionFont = new Font(rtbEULA.Font, rtbEULA.SelectionFont.Style | FontStyle.Bold);
                rtbEULA.SelectionColor = Color.Green;
                rtbEULA.SelectionFont = new Font(rtbEULA.Font, rtbEULA.SelectionFont.Style | FontStyle.Underline);

                tmpLng = rtbEULA.Find("Registered Version");
                rtbEULA.SelectionStart = tmpLng;
                rtbEULA.SelectionLength = "Registered Version".Length;
                rtbEULA.SelectionFont = new Font(rtbEULA.Font, rtbEULA.SelectionFont.Style | FontStyle.Bold);
                rtbEULA.SelectionColor = Color.Violet;
                rtbEULA.SelectionFont = new Font(rtbEULA.Font, rtbEULA.SelectionFont.Style | FontStyle.Underline);

                tmpLng = rtbEULA.Find("Transfer");
                rtbEULA.SelectionStart = tmpLng;
                rtbEULA.SelectionLength = "Transfer".Length;
                rtbEULA.SelectionFont = new Font(rtbEULA.Font, rtbEULA.SelectionFont.Style | FontStyle.Bold);
                rtbEULA.SelectionColor = Color.Violet;
                rtbEULA.SelectionFont = new Font(rtbEULA.Font, rtbEULA.SelectionFont.Style | FontStyle.Underline);

                tmpLng = rtbEULA.Find("Distribution");
                rtbEULA.SelectionStart = tmpLng;
                rtbEULA.SelectionLength = "distribution".Length;
                rtbEULA.SelectionFont = new Font(rtbEULA.Font, rtbEULA.SelectionFont.Style | FontStyle.Bold);
                rtbEULA.SelectionColor = Color.Violet;
                rtbEULA.SelectionFont = new Font(rtbEULA.Font, rtbEULA.SelectionFont.Style | FontStyle.Underline);

                tmpLng = rtbEULA.Find("Governing Law");
                rtbEULA.SelectionStart = tmpLng;
                rtbEULA.SelectionLength = "Governing Law".Length;
                rtbEULA.SelectionFont = new Font(rtbEULA.Font, rtbEULA.SelectionFont.Style | FontStyle.Bold);
                rtbEULA.SelectionColor = Color.Violet;
                rtbEULA.SelectionFont = new Font(rtbEULA.Font, rtbEULA.SelectionFont.Style | FontStyle.Underline);

                tmpLng = rtbEULA.Find("Disclaimer of Warranty");
                rtbEULA.SelectionStart = tmpLng;
                rtbEULA.SelectionLength = "Disclaimer of Warranty".Length;
                rtbEULA.SelectionFont = new Font(rtbEULA.Font, rtbEULA.SelectionFont.Style | FontStyle.Bold);
                rtbEULA.SelectionColor = Color.Violet;
                rtbEULA.SelectionFont = new Font(rtbEULA.Font, rtbEULA.SelectionFont.Style | FontStyle.Underline);
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "License File is Missing. Contact Your Software Vendor.", "License Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                Environment.Exit(0);
            }
        }

        private void FrmLicense_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (ChkRecExist() == true)
            {
                this.Show();
                //Environment.Exit(0);
            }
            else
            {
                if (rdDecline.Checked == true)
                {
                      DialogResult res1 = MessageBox.Show(Form.ActiveForm, "Are you sure to Decline this license Agreement?", "DISAGREE", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                      Environment.Exit(0);
                }
                else 
                {
                    if (txtCompany.Text == "")
                    {
                        MessageBox.Show(Form.ActiveForm, "You should enter your Company Name in order to Register...", "Insufficient Data", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txtCompany.Focus();
                    }
                    else
                    {
                        string tQuery = "UPDATE  [license] SET CompName = '" + txtCompany.Text.Trim() + "',AgreeDate ='" + DateTime.Now.ToShortDateString() + "'";
                        General.Execute_Query(tQuery);
                    }
                }
            }
            this.Show();
        }

        public bool ChkRecExist()
        {
            string tQuery = "select Count(*) as tCount from license where compname <>''";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (Convert.ToInt32(table.Rows[0]["tCount"].ToString()) == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

       
    }
}
