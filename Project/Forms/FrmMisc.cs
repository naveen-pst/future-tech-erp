using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using eTrans.ClassDomain;
using eTrans.ClassImpl;
using eTrans.Modules;


namespace eTrans.Forms
{
    public partial class FrmMisc : Form
    {
        public FrmMisc()
        {
            InitializeComponent();
        }

        private void FrmMisc_Load(object sender, EventArgs e)
        {
            
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad));
            ClearFields();
            ViewFunction();
        }

        private enum Enum_SetFormState
        {
            eReset = 0,
            eAdd = 1,
            eSave = 2,
            eEdit = 3,
            eUpdate = 4,
            eDelete = 5,
            eView = 6,
            eBrows = 7,
            eLoad = 8
        }

        public void SetFormState(int eFlag)
        {
            switch (eFlag)
            {
                case 0: //Clear
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;                  
                    btnReset.Enabled = false;

                    grpCompany.Enabled = false;
                   
                    break;

                case 1: //Add
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";                

                    btnView.Enabled = false;                  
                    btnReset.Enabled = true;

                    grpCompany.Enabled = true;
                   
                    break;

                case 2: //Save 
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;                    
                    btnReset.Enabled = false;

                    grpCompany.Enabled = false;
                  
                    break;

                case 3: //Edit
                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Update";

                    btnView.Enabled = false;                    
                    btnReset.Enabled = true;

                    grpCompany.Enabled = true;
                   
                    break;

                case 4: //Update
                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;                   
                    btnReset.Enabled = false;
                
                    grpCompany.Enabled = false;
                   
                    break;

                case 5: //Delete
                    break;
                case 6: //View
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = false;
                    btnReset.Enabled = false;

                    grpCompany.Enabled = false;
                   
                    break;

                case 7: //Brows
                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = false;                  
                    btnReset.Enabled = true;

                    grpCompany.Enabled = false;
                  
                    break;

                case 8: //load
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;                   
                    btnReset.Enabled = false;

                    grpCompany.Enabled = false;
                   
                    break;
            }
        }

        public void ClearFields()
        {
            try
            {
                txtCompanyId.Text = "";
                txtPageAddress.Clear();
                txtPrintAddress.Clear();
                chIsPurchase.Checked = false;
                chIsManfSales.Checked = false;
                chIsLabour.Checked = false;
                chIsSubcontractJob.Checked = false;
                chIsPOPurchase.Checked = false;
                chIsPOManfSales.Checked = false;
                chIsPOLabourJob.Checked = false;
                chIsPOSubContract.Checked = false;
                rdDCBook1.Checked = false;
                rdDCBook2.Checked = false;
                rdDCBook3.Checked = false;
                rdInvBook1.Checked = false;
                rdInvBook2.Checked = false;
                chIsStockSales.Checked = false;
                txtLSTNo.Clear();
                txtCSTNo.Clear();
                txtTinNo.Clear();
                txtServRegnNo.Clear();
                txtPANNo.Clear();
                txtRange.Clear();
                txtDivision.Clear();
                txtCommissionerate.Clear();
                txtLVONo.Clear();
                txtPfxQutNo.Clear();
                txtPfxPOPurchase.Clear();
                txtPfxPOSubCont.Clear();
                txtPfxProInvoice.Clear();
                txtPfxMfgInvoice.Clear();
               
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }        
        
        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
        }
        private void ViewFunction()
        {
            try
            {
                clsMisc objMisc = new clsMisc();
                clsVMisc objVMisc = new clsVMisc();

                //Variabl.gViewForm = "FrmMisc";
                //FrmView cfFrmView = new FrmView();

                //cfFrmView.Text = lblTitle.Text + " - DETAILS";
                //cfFrmView.lblTitle.Text = lblTitle.Text + " - DETAILS";

                //cfFrmView.ShowDialog(this);
                Variabl.gIdSelection = true;
                if (Variabl.gIdSelection == true)
                {
                   // txtCompanyId.Text = Variabl.gViewValue;                   
                    objVMisc = objMisc.GetCompanyInformationDetails("1");

                    txtCompanyId.Text = objVMisc.CompanyId.ToString();
                    txtPageAddress.Text = objVMisc.PageAddress;
                    txtPrintAddress.Text = objVMisc.PrintAddress;
                    if (objVMisc.chIsPurchase == true)
                         chIsPurchase.Checked = true;
                    else
                        chIsPurchase.Checked = false;

                    if (objVMisc.chIsManfSales == true)
                        chIsManfSales.Checked = true;
                    else
                        chIsManfSales.Checked = false;

                    if (objVMisc.chIsLabour == true)
                        chIsLabour.Checked = true;
                    else
                        chIsLabour.Checked = false;

                    if (objVMisc.chIsSubcontractJob == true)
                        chIsSubcontractJob.Checked = true;
                    else
                        chIsSubcontractJob.Checked = false;

                    if (objVMisc.chIsPOPurchase == true)
                        chIsPOPurchase.Checked = true;
                    else
                        chIsPOPurchase.Checked = false;

                    if (objVMisc.chIsPOManfSales == true)
                        chIsPOManfSales.Checked = true;
                    else
                        chIsPOManfSales.Checked = false;

                    if (objVMisc.chIsPOLabourJob == true)
                        chIsPOLabourJob.Checked = true;
                    else
                        chIsPOLabourJob.Checked = false;

                    if (objVMisc.chIsPOSubContract == true)
                        chIsPOSubContract.Checked = true;
                    else
                        chIsPOSubContract.Checked = false;

                    if (objVMisc.DCOutType == 1)
                        rdDCBook1.Checked = true;
                    else if (objVMisc.DCOutType == 2)
                        rdDCBook2.Checked = true;
                    else if (objVMisc.DCOutType == 3)
                        rdDCBook3.Checked = true;

                    if (objVMisc.InvType == 1)
                        rdInvBook1.Checked = true;
                    else if (objVMisc.InvType == 2)
                        rdInvBook2.Checked = true;

                    if (objVMisc.chIsStockSales == true)
                        chIsStockSales.Checked = true;
                    else
                        chIsStockSales.Checked = false;

                    txtLSTNo.Text = objVMisc.LSTNo;
                    txtCSTNo.Text = objVMisc.CSTNo;
                    txtTinNo.Text = objVMisc.TinNo;
                    txtServRegnNo.Text = objVMisc.ServRegnNo;
                    txtPANNo.Text = objVMisc.PANNo;
                    txtRange.Text = objVMisc.Range;
                    txtDivision.Text = objVMisc.Division;
                    txtCommissionerate.Text = objVMisc.Commissionerate;
                                   
                    txtLVONo.Text = objVMisc.LVONo;
                    txtPfxQutNo.Text = objVMisc.PfxQutNo;
                    txtPfxPOPurchase.Text = objVMisc.PfxPOPurchase;
                    txtPfxPOSubCont.Text = objVMisc.PfxPOSubCont;
                    txtPfxProInvoice.Text = objVMisc.PfxProInvoice;
                    txtPfxMfgInvoice.Text = objVMisc.PfxMfgInvoice;
                    

                    SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows));
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void funEdit()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit));
        }


        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (btnEdit.Text == "&Edit")
            {
                funEdit();
            }
            else
            {
                funUpdate();
            }
        }

        private void funUpdate()
        {
            try
            {
                clsMisc objMisc = new clsMisc();
                clsVMisc objVMisc = new clsVMisc();

                objVMisc.CompanyId = Convert.ToInt32(txtCompanyId.Text.Trim());
                objVMisc.PageAddress = txtPageAddress.Text.Trim();
                objVMisc.PrintAddress = txtPrintAddress.Text.Trim();

                if (chIsPurchase.Checked == true)
                    objVMisc.chIsPurchase = true;
                else
                    objVMisc.chIsPurchase = false;

                if (chIsManfSales.Checked == true)
                    objVMisc.chIsManfSales = true;
                else
                    objVMisc.chIsManfSales = false;

                if (chIsLabour.Checked == true)
                    objVMisc.chIsLabour = true;
                else
                    objVMisc.chIsLabour = false;

                if (chIsSubcontractJob.Checked == true)
                    objVMisc.chIsSubcontractJob = true;
                else
                    objVMisc.chIsSubcontractJob = false;

                if (chIsPOPurchase.Checked == true)
                    objVMisc.chIsPOPurchase = true;
                else
                    objVMisc.chIsPOPurchase = false;

                if (chIsPOManfSales.Checked == true)
                    objVMisc.chIsPOManfSales = true;
                else
                    objVMisc.chIsPOManfSales = false;

                if (chIsPOLabourJob.Checked == true)
                    objVMisc.chIsPOLabourJob = true;
                else
                    objVMisc.chIsPOLabourJob = false;

                if (chIsPOSubContract.Checked == true)
                    objVMisc.chIsPOSubContract = true;
                else
                    objVMisc.chIsPOSubContract = false;

                if (rdDCBook1.Checked == true)
                    objVMisc.DCOutType = 1;
                else if (rdDCBook2.Checked == true)
                    objVMisc.DCOutType = 2;
                else if (rdDCBook3.Checked == true)
                    objVMisc.DCOutType = 3;

                if (rdInvBook1.Checked == true)
                    objVMisc.InvType = 1;
                else if (rdInvBook2.Checked == true)
                    objVMisc.InvType = 2;

                if (chIsStockSales.Checked == true)
                    objVMisc.chIsStockSales = true;
                else
                    objVMisc.chIsStockSales = false;

                objVMisc.LSTNo = txtLSTNo.Text.Trim();
                objVMisc.CSTNo = txtCSTNo.Text.Trim();
                objVMisc.TinNo = txtTinNo.Text.Trim();
                objVMisc.ServRegnNo = txtServRegnNo.Text.Trim();
                objVMisc.PANNo = txtPANNo.Text.Trim();
                objVMisc.Range = txtRange.Text.Trim();
                objVMisc.Division = txtDivision.Text.Trim();
                objVMisc.Commissionerate = txtCommissionerate.Text.Trim();
               
                objVMisc.LVONo = txtLVONo.Text.Trim();
                objVMisc.PfxQutNo = txtPfxQutNo.Text;
                objVMisc.PfxPOPurchase = txtPfxPOPurchase.Text;
                objVMisc.PfxPOSubCont = txtPfxPOSubCont.Text;
                objVMisc.PfxProInvoice = txtPfxProInvoice.Text;
                objVMisc.PfxMfgInvoice = txtPfxMfgInvoice.Text;
               
                if (PageValid() == true)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (objMisc.UpdateCompanyInformation(objVMisc) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate));
                            //ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }       

        private void btnReset_Click(object sender, EventArgs e)
        {
            funClear();
        }

        private void funClear()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset));
            ClearFields();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        public bool PageValid()
        {
            if (txtPageAddress.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Company Name should not be empty..!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtPageAddress.Focus();
                return false;
            }           
            else
            {
                return true;
            }
        }

        private void txtCity_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validAlphaNumarric(e);
        }

        private void txtTelNo1_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validPhone(e);
        }

        private void txtPinNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validPin(e);
        }

        private void btnMoreDetails_Click(object sender, EventArgs e)
        {
            FrmMiscMore chFrmMoreDetails = new FrmMiscMore();
            chFrmMoreDetails.StartPosition = FormStartPosition.CenterScreen;
            chFrmMoreDetails.ShowDialog();
        }

        private void btnPTDetails_Click(object sender, EventArgs e)
        {
            FrmPTDetails chFrmPTDetails = new FrmPTDetails();
            chFrmPTDetails.StartPosition = FormStartPosition.CenterScreen;
            chFrmPTDetails.ShowDialog();
        }

        private void btnPrintInfo_Click(object sender, EventArgs e)
        {
            FrmPrintInfo chFrmPrintInfo = new FrmPrintInfo();
            chFrmPrintInfo.StartPosition = FormStartPosition.CenterScreen;
            chFrmPrintInfo.ShowDialog();
        }

        private void btnDataBase_Click(object sender, EventArgs e)
        {
            frmDBPath chfrmDBPath = new frmDBPath();
            chfrmDBPath.MaximizeBox = false;
            chfrmDBPath.StartPosition = FormStartPosition.CenterScreen;
            chfrmDBPath.Show();
        }

      
       

       

       

       
        
    }
}