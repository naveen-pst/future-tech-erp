using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using eTrans.ClassImpl;
using eTrans.ClassDomain;
using eTrans.Modules;


namespace eTrans.Forms
{
    public partial class FrmExcise : Form
    {
        bool IsRoundoff = false;

        public FrmExcise()
        {
            InitializeComponent();
        }

        private void FrmExcise_Load(object sender, EventArgs e)
        {
            General.Load_Combo1(cmbTariffClass, "Select distinct(TariffClass) from DcInv where TariffClass is not null and trim(TariffClass)<>'' order by TariffClass Asc");
            General.Load_Combo1(cmbChapterNo, "Select distinct(ChapterNo) from DcInv where ChapterNo is not null and trim(ChapterNo)<>'' order by ChapterNo Asc");
            General.Load_Combo1(cmbTariffNo, "Select distinct(TariffNo) from DcInv where TariffNo is not null and trim(TariffNo)<>'' order by TariffNo Asc");
            IsRoundoff = Convert.ToBoolean(General.Retrieve_Name("select RoffSales from Misc"));
            disp_curr_rec();
        }

        private void disp_curr_rec()
        {
            string strquery = "";

            if (Variabl.EXCISE_INV_PRINT == 1) //To indiacate that this form is called form frmInvoice
                strquery = "select * from DcInv where dcinvid=" + Variabl.gDcInvoiceID + " And dcinv = False";
            else if (Variabl.EXCISE_INV_PRINT == 2) //To indiacate that this form is called form frmInvoicL
                strquery = "select * from DcOutgoingInv where DcId=" + Variabl.gDcInvoiceID;
            else if (Variabl.EXCISE_INV_PRINT == 3) //'''''''''''''''''frmdcinvoice
                strquery = "select * from DcInv where dcinvid=" + Variabl.gDcInvoiceID + " and dcinv=true";

            DataTable Table = General.Get_DBRec_Details(strquery);
            if (Table.Rows.Count != 0)
            {
                if (Table.Rows[0]["InvoiceRemovalDate"].ToString() != "")
                {
                    txtInvoiceRemoval.Text = Table.Rows[0]["InvoiceRemovalDate"].ToString();
                    cmbTariffClass.Text = Table.Rows[0]["TariffClass"].ToString();
                    cmbChapterNo.Text = Table.Rows[0]["ChapterNo"].ToString();
                    cmbTariffNo.Text = Table.Rows[0]["TariffNo"].ToString();
                    btnSave.Text = "&Modify";
                }
                else
                {
                    txtInvoiceRemoval.Text = DateTime.Now.ToString();
                    cmbTariffClass.Text = "";
                    cmbChapterNo.Text = "";
                    cmbTariffNo.Text = "";
                    btnSave.Text = "&Save";
                }
                if (Table.Rows[0]["gOODSRemovalDATE"].ToString() != "")
                {
                    txtgoodsRemoval.Text = Table.Rows[0]["gOODSRemovalDATE"].ToString();
                }
                else
                {
                    txtgoodsRemoval.Text = DateTime.Now.AddMinutes(30).ToString(); //adding 30 minutes to now
                }

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            funSave();
        }

        private void funSave()
        {
            try
            {
                string strquery = "";
                if (string.IsNullOrEmpty(txtInvoiceRemoval.Text.Trim(' ')))
                {
                    MessageBox.Show(Form.ActiveForm, "Please Enter the Invoice Removal DATE & TIME", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    txtInvoiceRemoval.Focus();
                    return;
                }
                else
                {
                    if (IsDate(txtInvoiceRemoval.Text) == false)
                    {
                        MessageBox.Show(Form.ActiveForm, "Please Enter the Valid DATE & TIME", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                        txtInvoiceRemoval.Focus();
                        return;
                    }
                }
                if (string.IsNullOrEmpty(txtgoodsRemoval.Text.Trim(' ')))
                {
                    MessageBox.Show(Form.ActiveForm, "Please Enter the Goods Removal DATE & TIME ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    txtgoodsRemoval.Focus();
                    return;
                }
                else
                {
                    if (IsDate(txtgoodsRemoval.Text) == false)
                    {
                        MessageBox.Show(Form.ActiveForm, "Please Enter the Valid DATE & TIME", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                        txtgoodsRemoval.Focus();
                        return;
                    }
                }
                DialogResult res;
                if (btnSave.Text == "&Save")
                    res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                else
                    res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                //if (Variabl.EXCISE_INV_PRINT == 1) //To indiacate that this form is called form frmInvoice

                //    strquery = "select * from DcInv where dcinvid=" + Variabl.gDcInvoiceID + " and dcinv=False";
                //else if (Variabl.EXCISE_INV_PRINT == 2) //To indiacate that this form is called form frmInvoiceL
                //    strquery = "select * from DcOutgoingInv where DcId=" + Variabl.gDcInvoiceID;
                //else if (Variabl.EXCISE_INV_PRINT == 3)
                //    strquery = "select * from dcinv where dcinvid=" + Variabl.gDcInvoiceID + " and dcinv=true";
                if (res == DialogResult.Yes)
                {
                    if (SaveDbCrNote() == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        btnSave.Text = "&Update";
                    }
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool SaveDbCrNote()
        {
            string tQuery = "";
            if (Variabl.EXCISE_INV_PRINT == 1)
            {
                tQuery = "UPDATE [DcInv] set [InvoiceRemovalDate]='" + Convert.ToDateTime(txtInvoiceRemoval.Text) + "',[GoodsRemovalDate]='" + Convert.ToDateTime(txtgoodsRemoval.Text) + "',[TariffClass]='" + cmbTariffClass.Text + "',[ChapterNo]='" + cmbChapterNo.Text + "',[TariffNo]='" + cmbTariffNo.Text + "' WHERE [dcinvid] = " + Variabl.gDcInvoiceID + " And  dcinv=False";
            }
            else if (Variabl.EXCISE_INV_PRINT == 2)
            {
                tQuery = "UPDATE [DcOutgoingInv] set [InvoiceRemovalDate]='" + Convert.ToDateTime(txtInvoiceRemoval.Text) + "',[GoodsRemovalDate]='" + Convert.ToDateTime(txtgoodsRemoval.Text) + "',[TariffClass]='" + cmbTariffClass.Text + "',[ChapterNo]='" + cmbChapterNo.Text + "',[TariffNo]='" + cmbTariffNo.Text + "' WHERE [DcId] = " + Variabl.gDcInvoiceID + " ";
            }
            else if (Variabl.EXCISE_INV_PRINT == 3)
            {
                tQuery = "UPDATE [DcInv] set [InvoiceRemovalDate]='" + Convert.ToDateTime(txtInvoiceRemoval.Text) + "',[GoodsRemovalDate]='" + Convert.ToDateTime(txtgoodsRemoval.Text) + "',[TariffClass]='" + cmbTariffClass.Text + "',[ChapterNo]='" + cmbChapterNo.Text + "',[TariffNo]='" + cmbTariffNo.Text + "' WHERE [dcinvid] = " + Variabl.gDcInvoiceID + " And  dcinv=true";
            }
            return (General.Execute_Query(tQuery));
        }



        public static bool IsDate(object expression)
        {
            if (expression == null)
                return false;

            System.DateTime testDate;
            return System.DateTime.TryParse(expression.ToString(), out testDate);
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }



































    }
}
