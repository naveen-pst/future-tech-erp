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
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class FrmMiscMore : Form
    {
        DataTable MoredGridDetails = new DataTable();
        public FrmMiscMore()
        {
            InitializeComponent();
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
                    grpMoreDetails.Enabled = true;
                   
                    break;

                case 1: //Add                   
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";                    
                    grpMoreDetails.Enabled = true;
                    break;

                case 2: //Save
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    grpMoreDetails.Enabled = false;                   
                    break;

                case 3: //Edit                   
                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Update";
                    grpMoreDetails.Enabled = true;                  
                    break;

                case 4: //Update                  
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    grpMoreDetails.Enabled = false;                   
                    break;

                case 5: //Delete
                    break;
                case 6: //View
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    grpMoreDetails.Enabled = false;                   
                    break;

                case 7: //Brows                   
                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";
                    grpMoreDetails.Enabled = false;
                    break;

                case 8: //load
                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";
                    grpMoreDetails.Enabled = false;                   
                    break;
            }
        }

        public void ClearFields()
        {
            try
            {               
                txtOBalance.Text = "0.00";
                dtpODate.Value = DateTime.Now;

                clsMiscMore objMiscMore = new clsMiscMore();
                MoredGridDetails = objMiscMore.ClearMoreDetailsGrid();

                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = MoredGridDetails;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void FrmMiscMore_Load(object sender, EventArgs e)
        {
            txtCompanyId.Text = Variabl.gCompanyId.ToString();
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad));
            ClearFields();
            LoadDefaults();
        }

        public void LoadDefaults()
        {
            try
            {
                clsMiscMore objMiscMore = new clsMiscMore();
                clsVMiscMore objVMiscMore = new clsVMiscMore();
                objVMiscMore = objMiscMore.GetMoreDetails(txtCompanyId.Text);

                txtCompanyId.Text = objVMiscMore.CompanyId.ToString();

                if (objVMiscMore.chIsManfSales == true)
                    chIsManfSales.Checked = true;
                else
                    chIsManfSales.Checked = false;

                if (objVMiscMore.chIsLabourSales == true)
                    chIsLabourSales.Checked = true;
                else
                    chIsLabourSales.Checked = false;

                if (objVMiscMore.chIsSubcontractJob == true)
                    chIsSubcontractJob.Checked = true;
                else
                    chIsSubcontractJob.Checked = false;

                if (objVMiscMore.chIsManfDC == true)
                    chIsManfDC.Checked = true;
                else
                    chIsManfDC.Checked = false;

                if (objVMiscMore.chIsLabourDC == true)
                    chIsLabourDC.Checked = true;
                else
                    chIsLabourDC.Checked = false;

                if (objVMiscMore.chIsManfInvoice == true)
                    chIsManfInvoice.Checked = true;
                else
                    chIsManfInvoice.Checked = false;

                if (objVMiscMore.chIsLabourInvoice == true)
                    chIsLabourInvoice.Checked = true;
                else
                    chIsLabourInvoice.Checked = false;

                if (objVMiscMore.chkPDF == true)
                    chkPDF.Checked = true;
                else
                    chkPDF.Checked = false;

                txtOBalance.Text = objVMiscMore.OBalance.ToString();
                dtpODate.Value = objVMiscMore.ODate;
                txtPF.Text = objVMiscMore.PF.ToString();
                txtPFSealing.Text = objVMiscMore.PFSealing.ToString();
                txtESI.Text = objVMiscMore.ESI.ToString();
                txtESISealing.Text = objVMiscMore.ESISealing.ToString();
                txtProfit.Text = objVMiscMore.Profit.ToString("0.00");
                txtEmailSMTPPort.Text = objVMiscMore.EmailSMTPPort.ToString();


                if (objVMiscMore.chIsBasic == true)
                    chIsBasic.Checked = true;
                else
                    chIsBasic.Checked = false;

                if (objVMiscMore.chIsDA == true)
                    chIsDA.Checked = true;
                else
                    chIsDA.Checked = false;

                if (objVMiscMore.chIsHRA == true)
                    chIsHRA.Checked = true;
                else
                    chIsHRA.Checked = false;

                if (objVMiscMore.chIsConveyance == true)
                    chIsConveyance.Checked = true;
                else
                    chIsConveyance.Checked = false;

                if (objVMiscMore.chIsMedicalAllow == true)
                    chIsMedicalAllow.Checked = true;
                else
                    chIsMedicalAllow.Checked = false;

                if (objVMiscMore.chIsAttdBonus == true)
                    chIsAttdBonus.Checked = true;
                else
                    chIsAttdBonus.Checked = false;

                if (objVMiscMore.chIsSplAllow == true)
                    chIsSplAllow.Checked = true;
                else
                    chIsSplAllow.Checked = false;

                if (objVMiscMore.chIsOTTime == true)
                    chIsOTTime.Checked = true;
                else
                    chIsOTTime.Checked = false;

                if (objVMiscMore.chIsMiscEarn == true)
                    chIsMiscEarn.Checked = true;
                else
                    chIsMiscEarn.Checked = false;

                if (objVMiscMore.chIsOtherAllow == true)
                    chIsOtherAllow.Checked = true;
                else
                    chIsOtherAllow.Checked = false;

                txtUserName.Text = objVMiscMore.UserName.ToString();
                txtPassword.Text = objVMiscMore.Password.ToString();
                txtCommodityCode.Text = objVMiscMore.CommodityCode.ToString();

                txtEmailFrom.Text = objVMiscMore.EmailFrom.ToString();
                txtEmailCC.Text = objVMiscMore.EmailCC.ToString();
                txtEmailSMTP.Text = objVMiscMore.EmailSMTP.ToString();
                txtEmailSMTPPort.Text = objVMiscMore.EmailSMTPPort.ToString();
                txtEmailUN.Text = objVMiscMore.EmailUN.ToString();
                txtEmailPWD.Text = objVMiscMore.EmailPWD.ToString();
                txtOTGraceMins.Text = objVMiscMore.OTGraceMins.ToString();
                txtGeneralTerms.Text = objVMiscMore.GeneralTerms.ToString().Replace("?","'");

                MoredGridDetails = objMiscMore.GetGridMoreDetails(txtCompanyId.Text.Trim());

                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = MoredGridDetails;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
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


        private void funEdit()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit));
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsMiscMore objMiscMore = new clsMiscMore();
                    clsVMiscMore objVMiscMore = new clsVMiscMore();
                    objVMiscMore.CompanyId = Convert.ToInt32(txtCompanyId.Text.Trim());
                    if (chIsManfSales.Checked == true)
                        objVMiscMore.chIsManfSales = true;
                    else
                        objVMiscMore.chIsManfSales = false;

                    if (chIsLabourSales.Checked == true)
                        objVMiscMore.chIsLabourSales = true;
                    else
                        objVMiscMore.chIsLabourSales = false;

                    if (chIsSubcontractJob.Checked == true)
                        objVMiscMore.chIsSubcontractJob = true;
                    else
                        objVMiscMore.chIsSubcontractJob = false;

                    if (chIsManfDC.Checked == true)
                        objVMiscMore.chIsManfDC = true;
                    else
                        objVMiscMore.chIsManfDC = false;

                    if (chIsLabourDC.Checked == true)
                        objVMiscMore.chIsLabourDC = true;
                    else
                        objVMiscMore.chIsLabourDC = false;

                    if (chIsManfInvoice.Checked == true)
                        objVMiscMore.chIsManfInvoice = true;
                    else
                        objVMiscMore.chIsManfInvoice = false;

                    if (chIsLabourInvoice.Checked == true)
                        objVMiscMore.chIsLabourInvoice = true;
                    else
                        objVMiscMore.chIsLabourInvoice = false;

                    if (chkPDF.Checked == true)
                        objVMiscMore.chkPDF = true;
                    else
                        objVMiscMore.chkPDF = false;

                    objVMiscMore.OBalance = Convert.ToDecimal(txtOBalance.Text.Trim());
                    objVMiscMore.ODate = dtpODate.Value;
                    objVMiscMore.PF = Convert.ToDecimal(txtPF.Text.Trim());
                    objVMiscMore.PFSealing = Convert.ToDecimal(txtPFSealing.Text.Trim());
                    objVMiscMore.ESI = Convert.ToDecimal(txtESI.Text.Trim());
                    objVMiscMore.ESISealing = Convert.ToDecimal(txtESISealing.Text.Trim());
                    objVMiscMore.Profit = Convert.ToDecimal(txtProfit.Text.Trim());
                    objVMiscMore.GeneralTerms = (txtGeneralTerms.Text).ToString().Replace("'", "?").Trim();
                    if (chIsBasic.Checked == true)
                        objVMiscMore.chIsBasic = true;
                    else
                        objVMiscMore.chIsBasic = false;

                    if (chIsDA.Checked == true)
                        objVMiscMore.chIsDA = true;
                    else
                        objVMiscMore.chIsDA = false;

                    if (chIsHRA.Checked == true)
                        objVMiscMore.chIsHRA = true;
                    else
                        objVMiscMore.chIsHRA = false;

                    if (chIsConveyance.Checked == true)
                        objVMiscMore.chIsConveyance = true;
                    else
                        objVMiscMore.chIsConveyance = false;

                    if (chIsMedicalAllow.Checked == true)
                        objVMiscMore.chIsMedicalAllow = true;
                    else
                        objVMiscMore.chIsMedicalAllow = false;

                    if (chIsAttdBonus.Checked == true)
                        objVMiscMore.chIsAttdBonus = true;
                    else
                        objVMiscMore.chIsAttdBonus = false;

                    if (chIsSplAllow.Checked == true)
                        objVMiscMore.chIsSplAllow = true;
                    else
                        objVMiscMore.chIsSplAllow = false;

                    if (chIsOTTime.Checked == true)
                        objVMiscMore.chIsOTTime = true;
                    else
                        objVMiscMore.chIsOTTime = false;

                    if (chIsMiscEarn.Checked == true)
                        objVMiscMore.chIsMiscEarn = true;
                    else
                        objVMiscMore.chIsMiscEarn = false;

                    if (chIsOtherAllow.Checked == true)
                        objVMiscMore.chIsOtherAllow = true;
                    else
                        objVMiscMore.chIsOtherAllow = false;

                    objVMiscMore.UserName = txtUserName.Text.Trim();
                    objVMiscMore.Password = txtPassword.Text.Trim();
                    objVMiscMore.CommodityCode = txtCommodityCode.Text.Trim();

                    objVMiscMore.EmailFrom = txtEmailFrom.Text.Trim();
                    objVMiscMore.EmailCC = txtEmailCC.Text.Trim();
                    objVMiscMore.EmailSMTP = txtEmailSMTP.Text.Trim();
                    objVMiscMore.EmailSMTPPort = Convert.ToInt32(txtEmailSMTPPort.Text.Trim());
                    objVMiscMore.EmailUN = txtEmailUN.Text.Trim();
                    objVMiscMore.EmailPWD = txtEmailPWD.Text.Trim();
                    objVMiscMore.OTGraceMins = Convert.ToInt16(txtOTGraceMins.Text.Trim());

                    getGvDetailsIntoTable();
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (objMiscMore.UpdateMoreDetails(objVMiscMore) == true)
                        {
                            objMiscMore.SaveGridMoreDetails(MoredGridDetails, objVMiscMore);
                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate));
                            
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


        public void getGvDetailsIntoTable()
        {
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    MoredGridDetails.Rows[i]["CompanyId"] = txtCompanyId.Text.Trim().ToString();                   

                    MoredGridDetails.Rows[i]["SalesLabour"] = dGridDetails.Rows[i].Cells["SalesLabour"].Value;
                    MoredGridDetails.Rows[i]["SubconDc"] = dGridDetails.Rows[i].Cells["SubconDc"].Value;
                    MoredGridDetails.Rows[i]["MfgInv"] = dGridDetails.Rows[i].Cells["MfgInv"].Value;
                    MoredGridDetails.Rows[i]["LabInv"] = dGridDetails.Rows[i].Cells["LabInv"].Value;  
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool PageValid()
        {
            if (dGridDetails.RowCount <= 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please! Add the Items.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                btnAddRecord.Focus();
                return false;
            }
            else
            {
                return true;
            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            DataRow dRow;
            dRow = MoredGridDetails.NewRow();

            dRow["SalesLabour"] = "";
            dRow["SubconDc"] = "";
            dRow["MfgInv"] = "";
            dRow["LabInv"] = "";          

            MoredGridDetails.Rows.Add(dRow);
            dGridDetails.DataSource = MoredGridDetails;
            dGridAddSlno();
        }

        private void dGridDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            dGridAddSlno();
        }

        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells[0].Value = i.ToString();
            }
        }

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                RemoveGVRow();
            }
        }

        public void RemoveGVRow()
        {
            try
            {
                foreach (DataRow tRow in MoredGridDetails.Rows)
                {
                    if (tRow["SlNo"].ToString() == dGridDetails.CurrentRow.Cells["SlNo"].Value.ToString())
                    {
                        MoredGridDetails.Rows.Remove(tRow);
                        dGridDetails.DataSource = MoredGridDetails;
                        break;
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }  

    }
}
