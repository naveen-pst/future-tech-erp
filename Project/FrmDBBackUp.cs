using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace eTrans
{
    public partial class FrmDBBackUp : Form
    {
        public FrmDBBackUp()
        {
            InitializeComponent();
        }

        private void btnBackUp_Click(object sender, EventArgs e)
        {
            try
            {
                string date = System.DateTime.Now.ToString();
                string cdate = date.Replace("/", "-");
                string new_date = cdate.Replace(":", "-");
                label1.Text = cdate.ToString();
                string FileName = "eTrans";

                saveFileDialog1.InitialDirectory = "c:";
                saveFileDialog1.FileName = "eTrans " + new_date + "";
                saveFileDialog1.Title = "Backup ";
                saveFileDialog1.DefaultExt = "mdb";
                saveFileDialog1.Filter = "Ms-Access Files (*.mdb)|*.mdb|All Files|*.*";
                //SaveFD1.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
                saveFileDialog1.FilterIndex = 1;
                saveFileDialog1.RestoreDirectory = true;
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    FileName = saveFileDialog1.FileName;
                    Backup(FileName);
                    MessageBox.Show(Form.ActiveForm, "Backup Process is Completed Successfully !", "Backup Status", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch
            {
                MessageBox.Show(Form.ActiveForm, "Error while backup", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
            }
        }    
       
        public void Backup(string path)
        {

            string src = Application.StartupPath + @"\eTrans.mdb";
            string dst = path;
            //   System.IO.Directory.CreateDirectory(@"c:\NewFolder");

            System.IO.File.Copy(src, dst, true);

        }

            
    }
}