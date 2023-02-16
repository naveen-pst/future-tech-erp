using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;

using System.Text;
using System.Windows.Forms;

using eTrans.ClassImpl;
using eTrans.ClassDomain;
using eTrans.Modules;


namespace eTrans.Forms
{
    public partial class FrmCformDetails : Form
    {
        public FrmCformDetails()
        {
            InitializeComponent();
        }


        private void FrmCformDetails_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();
            ViewFunction();
            
        }

        public void ClearFields()
        {          
            try
            {
                General.ClearControls(this);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        

        public void LoadDefaults()
        {
            //lblFromToWhom.Text = lblFromToWhom.Text + " " + Variabl.gFromToWhom;
            //lblInvNo.Text = lblInvNo.Text + " " + Variabl.gInvNo;
            dtpCformdate.MaxDate = DateTime.Today;
            dtpCformdate.Value = DateTime.Today;
        }

        public void ViewFunction()
        {
            clsCformDetails objCformDetails = new clsCformDetails();
            clsVCformDetails objVCformDetails = new clsVCformDetails();

            lblId.Text = Variabl.gDcInvoiceID.ToString();
            objVCformDetails = objCformDetails.GetCformDetails(Variabl.gDcInvoiceID);
            txtCformrefNo.Text = objVCformDetails.CformrefNo.ToString();
            txtCformAmt.Text = objVCformDetails.CformAmt.ToString();
            dtpCformdate.Value = Convert.ToDateTime(objVCformDetails.CformRefDate);
            txtCformRem.Text = objVCformDetails.CformRemarks.ToString();
            lblFromToWhom.Text = objVCformDetails.FromToWhom.ToString();
            lblInvNo.Text = objVCformDetails.CfromInvNo.ToString();
            if (objVCformDetails.CformAmt == 0)
                btnSave.Text = "&Save";
            else
                btnSave.Text = "&Update";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            funSave();
        }

        private bool isvalid()
        {
            if (txtCformrefNo.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the C-form Ref Number ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                txtCformrefNo.Focus();
                return false;
            }
             if (string.IsNullOrEmpty(txtCformAmt.Text) || (txtCformAmt.Text) == "0")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the C-form Amount It should Be Greater Than Zero ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                txtCformAmt.Focus();
                return false;
            }
            return true;
        }

        private void funSave()
        {
            try
            {
                clsCformDetails objCformDetails = new clsCformDetails();
                clsVCformDetails objVCformDetails = new clsVCformDetails();
                if (isvalid())
                {
                    objVCformDetails.CformrefNo = txtCformrefNo.Text;
                    objVCformDetails.CformRefDate = dtpCformdate.Value;
                    objVCformDetails.CformAmt = Convert.ToDecimal(txtCformAmt.Text);
                    if (!string.IsNullOrEmpty(txtCformRem.Text.Trim(' ')))
                    {
                        objVCformDetails.CformRemarks = txtCformRem.Text.Trim(' ');
                    }
                    else
                    {
                        objVCformDetails.CformRemarks = "";
                    }

                    if (!string.IsNullOrEmpty(txtCformrefNo.Text) && !string.IsNullOrEmpty(txtCformAmt.Text))
                    {
                        objVCformDetails.CformValidation = true;
                    }
                    else
                    {
                        objVCformDetails.CformValidation = false;
                    }
                    DialogResult res;
                    if (btnSave.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (objCformDetails.SaveDCInvoice(objVCformDetails) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                        }
                    }
                    if (txtCformAmt.Text == "" || Convert.ToInt16(txtCformAmt.Text) == 0)
                    {
                        btnSave.Text = "&Save";
                    }
                    else
                    {
                        btnSave.Text = "&Update";
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
         


        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);           
        }

        private void txtCformAmt_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validFloat_Keypress(txtCformAmt, e);
        }

        private void FrmCformDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
                switch (Variabl.gdcRinvRpo)
                {
                    case "PURCH":
                    case "SC":
                        //General.show_help("TransminiCreditNote.htm");
                        break;
                    case "MFG":
                    case "LAB":
                        // General.show_help("TransminiDebitNote.htm");
                        break;
                }
        }

        

       

        
       



        

       

       


    }
}
