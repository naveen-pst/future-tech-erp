using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Globalization;

using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Net;
using System.Net.Mail;


using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using Excel = Microsoft.Office.Interop.Excel;
namespace eTrans.Forms
{
    public partial class FrmInvoiceProforma : Form
    {
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        bool Dc_trans_made;
        bool new_flag;
        bool SendMail;
        bool InvCancl = false;
        string filename = string.Empty;
        bool IsRoundoff;
        DataTable ProfInvGridDetails = new DataTable();

        public FrmInvoiceProforma()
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
            eBrows = 5,
            eLoad = 6
        }

        public void SetFormState(int eFlag, int User_Value)
        {
            switch (eFlag)
            {
                case 0: //Clear  
                    if (User_Value != 4 && (User_Value != 1 || User_Value != 0))
                    {
                        btnAdd.Enabled = true;
                        btnAdd.Text = "&Add";
                    }
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    groupBox1.Enabled = false;
                     btnMail.Enabled = false;
                    groupBox4.Enabled = false;
                    break;

                case 1: //Add
                    if (User_Value != 4 && (User_Value != 1 || User_Value != 0))
                    {
                        btnAdd.Enabled = true;
                        btnAdd.Text = "&Save";
                    }
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    groupBox1.Enabled = true;
                     btnMail.Enabled = false;
                    groupBox4.Enabled = false;
                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    groupBox1.Enabled = false;
                     btnMail.Enabled = false;
                    groupBox4.Enabled = false;
                    break;

                case 3: //Edit
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Update";
                        btnMail.Enabled = true;
                        groupBox4.Enabled = true;
                    }
                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    groupBox1.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    groupBox1.Enabled = false;
                     btnMail.Enabled = false;
                    groupBox4.Enabled = false;
                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";
                        btnMail.Enabled = true;
                        groupBox4.Enabled = true;
                    }
                    btnView.Enabled = false;
                    if (User_Value == 12 || User_Value == 4)
                    {
                        btnDelete.Enabled = true;
                    }
                    btnReset.Enabled = true;
                    groupBox1.Enabled = false;
                    break;

                case 6: //load
                    if (User_Value != 4)
                    {
                        if (User_Value == 1 || User_Value == 0)
                        {
                            btnAdd.Enabled = false;
                            btnAdd.Text = "&Add";
                        }
                        else
                        {
                            btnAdd.Enabled = true;
                            btnAdd.Text = "&Add";
                        }
                    }
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    groupBox1.Enabled = false;
                     btnMail.Enabled = false;
                    groupBox4.Enabled = false;

                    break;
            }
        }

        private void FrmInvoiceProforma_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuInvoiceProforma from [UserRights] Where UserId=" + Variabl.gUserId + "");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
            reset_buttons();

            new_flag = false;
            SendMail = false;

            IsRoundoff = Convert.ToBoolean(General.Retrieve_Name("select RoffSales from Misc"));
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmInvoiceProforma'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into [OnLineUsers]([DateT],[SysId],[UserId],[UserVal],[ScreenId])VALUES ('" + DateTime.Now.ToShortDateString() + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            if (Convert.ToBoolean(General.Retrieve_Name("Select PDF from MiscMore")) == true)
                chkPDF.Checked = true;
            else
                chkPDF.Checked = false;
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                //txtCSTPerc.Text = "0";
                //txtExcise.Text = "0";
                //txtCessED.Text = "0";
                //txtHighCessED.Text = "0";
                //txtTINPerc.Text = "0";
                //txtCSTPerc.Text = "0";
                //txtTransChrgs.Text = "0";
                txtOtherChrgs.Text = "0";
                //txtPFPerc.Text = "0";
                //txtPFAmount.Text = "0";
                //txtVal.Text = "0";

                ProfInvGridDetails = General.Clear_Grid("ProformaInvSub", "PInvId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = ProfInvGridDetails;
                txtPINo.Text = "";
                txtAddress.Text = "";
                txtPayTerm.Text = "";
                txtRemarks.Text = "";
                txtPreFixNo.Text = General.Retrieve_Name("Select PrefixProInvoice from Misc Where CompanyId=" + Variabl.gCompanyId + "");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            clsInvoiceProforma objInvoiceProforma = new clsInvoiceProforma();
            objInvoiceProforma.Load_Cust(cmbCust);

            //objInvoiceProforma.Laod_GridDetails(UOM, ItemCode, Convert.ToInt32(cmbPONo.SelectedValue));
        }

        private void cmbCust_SelectionChangeCommitted(object sender, EventArgs e)
        {
            clsInvoiceProforma objInvoiceProforma = new clsInvoiceProforma();
            clsVInvoiceProforma objVInvoiceProforma = new clsVInvoiceProforma();
            //DataRowView row = (DataRowView)cmbCust.SelectedItem;
            //string CustName = row["CustName"].ToString();
            ProfInvGridDetails = General.Clear_Grid("ProformaInvSub", "PInvId");
            dGridDetails.DataSource = ProfInvGridDetails;


            objVInvoiceProforma = objInvoiceProforma.GetCustomerId(cmbCust.Text);
            txtCustomerId.Text = objVInvoiceProforma.CustomerId;
            txtAddress.Text = objVInvoiceProforma.Address;
            //objInvoiceProforma.LoadQuotDetails( txtCustomerId);
            btnAddRecord.Enabled = true;

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Add")
            {
                funAdd();

                if (Convert.ToBoolean(General.Retrieve_Name("Select PDF from MiscMore")) == true)
                    chkPDF.Checked = true;
                else
                    chkPDF.Checked = false;
            } 
            else
            {
                funSave();
            }
        }

        public void reset_buttons()
        {
            new_flag = false;
            if (InvCancl)  // if the current PO in the screen is cancelled already then
            {
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
                cancelled.Visible = true;
            }
            else
            {
                //btnEdit.Enabled = true;
                //btnDelete.Enabled = true;
                cancelled.Visible = false;
            }
        }

        private void funAdd()
        {
            ClearFields();
            LoadDefaults();
            int CurrentYear;
            int PresentYear;
            
           
            new_flag = true;
            cancelled.Visible = false;
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));

            if (Convert.ToBoolean(General.Retrieve_Name("Select PDF from MiscMore")) == true)
                chkPDF.Checked = true;
            else
                chkPDF.Checked = false;


         
            txtPIId.Text = General.Get_New_Id("ProformaInv", "PInvId");
            string tmInvNo;
            Int32 tmp = 0;
            tmInvNo = General.Retrieve_Name("SELECT InvNo from ProformaInv where PInvId=(select max(PInvId) from ProformaInv where InvDate between #4/1/" + General.get_FinYear(DateTime.Now) + "# and #3/31/" + (General.get_FinYear(DateTime.Now) + 1) + " 23:59#)");
            if (tmInvNo != "")
            {


                tmp = Convert.ToInt32(Convert.ToInt32(General.Retrieve_Name("SELECT max(InvNo) from ProformaInv where PInvId=(select max(PInvId) from ProformaInv where InvDate between #4/1/" + General.get_FinYear(DateTime.Now) + "# and #3/31/" + (General.get_FinYear(DateTime.Now) + 1) + " 23:59#)")));
                //tmp = Convert.ToInt32(Convert.ToInt32(General.Retrieve_Name("SELECT max(InvNo) from ProformaInv where InvDate between #4/1/" + General.get_FinYear(DateTime.Now) + "# and #3/31/" + (General.get_FinYear(DateTime.Now) + 1) + " 23:59#")));
                //tmp = Convert.ToInt32(Convert.ToInt32(General.Retrieve_Name("SELECT max(InvNo) from ProformaInv where InvDate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59#")));
                tmp = tmp + 1;
            }
            else
                tmp = 1;
            //tmp = tmp.ToString() + " /" + General.get_FinYear(DateTime.Now).Substring(General.get_FinYear(DateTime.Now) - 2) + "-" + Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Substring(Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Length - 2);
            txtPINo.Text = tmp.ToString();


            //txtPINo.Text = (Convert.ToInt32(General.Retrieve_Id("Select Max(InvNo) from ProformaInv")) + 1).ToString();
            if (ItemCode.Items.Count == 0)
                General.Load_GridCombo(ItemCode, "select * from Item  where Hide=false order by ItemCode");

            
            cmbCust.Focus();
        }

        private void funSave()
        {
            try
            {
                if (isvalid() == true)
                {
                    clsInvoiceProforma objInvoiceProforma = new clsInvoiceProforma();
                    clsVInvoiceProforma objVInvoiceProforma = new clsVInvoiceProforma();

                    objVInvoiceProforma.PInvId = Convert.ToInt32(txtPIId.Text.Trim());
                    objVInvoiceProforma.InvNo = txtPINo.Text.Trim();
                    //Variabl.gInvNo = txtPINo.Text;
                    objVInvoiceProforma.InvDate = dtpPODate.Value;
                    objVInvoiceProforma.CustomerId = txtCustomerId.Text.Trim();
                    objVInvoiceProforma.RefPOId = txtSelectedPO.Text.Trim();
                   
                    if (txtExcise.Text.Trim() != "")
                        objVInvoiceProforma.Excise = Convert.ToDecimal(txtExcise.Text.Trim());
                    else
                        objVInvoiceProforma.Excise = 0;

                    if (txtCessED.Text.Trim() != "")
                        objVInvoiceProforma.CessED = Convert.ToDecimal(txtCessED.Text.Trim());
                    else
                        objVInvoiceProforma.CessED = 0;

                    if (txtHighCessED.Text.Trim() != "")
                        objVInvoiceProforma.HighCessED = Convert.ToDecimal(txtHighCessED.Text.Trim());
                    else
                        objVInvoiceProforma.HighCessED = 0;

                    if (txtTINPerc.Text.Trim() != "")
                        objVInvoiceProforma.TINPerc = Convert.ToDecimal(txtTINPerc.Text.Trim());
                    else
                        objVInvoiceProforma.TINPerc = 0;

                    if (txtCSTPerc.Text.Trim() != "")
                        objVInvoiceProforma.CSTPerc = Convert.ToDecimal(txtCSTPerc.Text.Trim());
                    else
                        objVInvoiceProforma.CSTPerc = 0;

                    if (txtTransChrgs.Text.Trim() != "")
                        objVInvoiceProforma.TransChrgs = Convert.ToDecimal(txtTransChrgs.Text.Trim());
                    else
                        objVInvoiceProforma.TransChrgs = 0;

                    if (txtOtherChrgs.Text.Trim() != "")
                        objVInvoiceProforma.OtherChrgs = Convert.ToDecimal(txtOtherChrgs.Text.Trim());
                    else
                        objVInvoiceProforma.OtherChrgs = 0;

                    if (txtPFPerc.Text.Trim() != "")
                        objVInvoiceProforma.PFPerc = Convert.ToDecimal(txtPFPerc.Text.Trim());
                    else
                        objVInvoiceProforma.PFPerc = 0;

                    if (txtPFAmount.Text.Trim() != "")
                        objVInvoiceProforma.PFAmount = Convert.ToDecimal(txtPFAmount.Text.Trim());
                    else
                        objVInvoiceProforma.PFAmount = 0;

                    if (txtVal.Text.Trim() != "")
                        objVInvoiceProforma.Val = Convert.ToDecimal(txtVal.Text.Trim());
                    else
                        objVInvoiceProforma.Val = 0;

                    objVInvoiceProforma.SentDate = dtpSentDate.Value;
                    objVInvoiceProforma.ConformedDate = dtpConformedDate.Value;
                    objVInvoiceProforma.DeliveryDate = dtpDeliveryDate.Value;
                    objVInvoiceProforma.Remarks = txtRemarks.Text.Trim();

                    if (chkSent.Checked == true)
                        objVInvoiceProforma.Sent = true;
                    else
                        objVInvoiceProforma.Sent = false;

                    if (chkConformed.Checked == true)
                        objVInvoiceProforma.Conformed = true;
                    else
                        objVInvoiceProforma.Conformed = false;

                    if (chkCST.Checked == true)
                        objVInvoiceProforma.chkCST = true;
                    else
                        objVInvoiceProforma.chkCST = false;

                    if (chkFormH.Checked == true)
                        objVInvoiceProforma.chkFormH = true;
                    else
                        objVInvoiceProforma.chkFormH = false;

                    objVInvoiceProforma.CompanyId = Variabl.gCompanyId;
                    DialogResult res;
                    if (btnAdd.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        objVInvoiceProforma.PInvId = Convert.ToInt32(txtPIId.Text.Trim());
                        txtPIId.Text = objVInvoiceProforma.PInvId.ToString();

                        getGvDetailsIntoTable();
                        NoOfItems = ProfInvGridDetails.Rows.Count;

                        if (objInvoiceProforma.SaveInvoiceProforma(objVInvoiceProforma, NoOfItems, btnAdd) == true)
                        {
                            if (Dc_trans_made == false)
                            {
                                if (new_flag == false) //for modify status
                                    objInvoiceProforma.delete_details_POId_from_DB(txtPIId.Text);
                                objInvoiceProforma.SaveGridInvoiceProforma(ProfInvGridDetails, txtPIId.Text.Trim(), txtPINo.Text.Trim(), dtpPODate.Value.ToString("dd/MM/yyyy")); //for both new Record and modify record
                            }
                            else
                            {
                                objInvoiceProforma.ModifyGridInvoiceProforma(ProfInvGridDetails, Convert.ToInt32(txtPIId.Text.Trim())); //for PO which has already transaction MADE
                            }
                            //objInvoiceProforma.UpdateQuoteMaster(ProfInvGridDetails);

                            new_flag = false;

                            chk_for_each_PIId_for_completion_of_work();

                            if (btnAdd.Text == "&Save")
                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            else
                                MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));

                            ClearFields();
                            reset_buttons();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void chk_for_each_PIId_for_completion_of_work() 
        {
            try
            {
                int POID = General.Retrieve_Id("Select POId from MfgPO where PONo='" + txtSelectedPO.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + "");
                //DataTable Table = General.Get_DBRec_Details("select sum(QtyToPI) as QtyToPI  from MfgPOSub where POId=(select POId from MfgPO where PONo='" + txtSelectedPO.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " )");
                string ProFInvNo = General.Retrieve_Name("Select ProfInvNo from MfgPO where POId = "+POID+"");
                 General.Insert_Update_Delete("update MfgPO set PITally=True where POId=(select POId from MfgPO where PONo='" + txtSelectedPO.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " )");
              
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
                    ProfInvGridDetails.Rows[i]["PInvId"] = txtPIId.Text.Trim().ToString();
                    ProfInvGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    ProfInvGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    ProfInvGridDetails.Rows[i]["UOM"] = dGridDetails.Rows[i].Cells["UOM"].Value;
                    ProfInvGridDetails.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    ProfInvGridDetails.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                    DataColumnCollection columns = ProfInvGridDetails.Columns;        
                    if (columns.Contains("SGST"))
                    {
                        ProfInvGridDetails.Rows[i]["SGST"] = dGridDetails.Rows[i].Cells["SGST"].Value;
                        ProfInvGridDetails.Rows[i]["SGSTValue"] = dGridDetails.Rows[i].Cells["SGSTValue"].Value;
                        ProfInvGridDetails.Rows[i]["CGST"] = dGridDetails.Rows[i].Cells["CGST"].Value;
                        ProfInvGridDetails.Rows[i]["CGSTValue"] = dGridDetails.Rows[i].Cells["CGSTValue"].Value;
                        ProfInvGridDetails.Rows[i]["IGST"] = dGridDetails.Rows[i].Cells["IGST"].Value;
                        ProfInvGridDetails.Rows[i]["IGSTValue"] = dGridDetails.Rows[i].Cells["IGSTValue"].Value;
                    }
                        
                    
                    ProfInvGridDetails.Rows[i]["Size"] = dGridDetails.Rows[i].Cells["Size"].Value;
                    ProfInvGridDetails.Rows[i]["Colour"] = dGridDetails.Rows[i].Cells["Colour"].Value;
                    //if (!Convert.IsDBNull(dGridDetails.Rows[i].Cells["Discount"].Value))
                    //    ProfInvGridDetails.Rows[i]["Discount"] = dGridDetails.Rows[i].Cells["Discount"].Value;
                    //else
                    //    ProfInvGridDetails.Rows[i]["Discount"] = 0;

                    //ProfInvGridDetails.Rows[i]["ItmCancl"] = dGridDetails.Rows[i].Cells["ItmCancl"].Value;
                    //ProfInvGridDetails.Rows[i]["QuoteId"] = dGridDetails.Rows[i].Cells["QuoteId"].Value;
                    //if (btnAdd.Text == "&Save" || btnEdit.Text == "&Update")
                    //{
                    //    int POID1 = General.Retrieve_Id("Select POId from MfgPO where PONo='" + txtSelectedPO.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + "");
                    //    IsPoAvail(this, Convert.ToInt32(POID1), Convert.ToInt32(cmbCust.SelectedValue));
                    //    if (tIsPoAvail == true)
                    //    {
                    //        DataTable Table = General.Get_DBRec_Details("select QtyToPI from MfgPOsub where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + " and QtyToPI>0  and POId = (select POId from MfgPO where PONo='" + txtSelectedPO.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " ) order by POId");
                    //        if (Table.Rows.Count != 0)
                    //        {
                    //            decimal tQtyToPI;
                    //            tQtyToPI = Convert.ToInt16(Table.Rows[0]["QtyToPI"]) - Convert.ToInt16(dGridDetails.Rows[i].Cells["Qty"].Value);
                    //            General.Insert_Update_Delete("update MfgPOsub set QtyToPI = " + tQtyToPI + " where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + " And QtyToPI>0  and POId = (select POId from MfgPO where PONo='" + txtSelectedPO.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " ) ");
                    //        }
                    //    }
                    //}
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool tIsPoAvail;

        public void IsPoAvail(Control C, int POId, int CustId)
        {
            foreach (Control c in C.Controls)
            {
                if (c is Button)
                {
                    if (c.Name == "btnAdd" && c.Enabled == true)

                        if (General.Chk_Rec_Exist("Select Count(*) from MfgPo where PITally=false and custid=" + CustId + " and POId=" + POId + "") == false)
                            tIsPoAvail = false;
                        else
                            tIsPoAvail = true;

                    else if (c.Name == "btnEdit" && c.Enabled == true)

                        if (General.Chk_Rec_Exist("Select Count(*) from MfgPo where  custid=" + CustId + " and POId=" + POId + "") == false)
                            tIsPoAvail = false;
                        else
                            tIsPoAvail = true;
                }
            }
        }


        public bool isvalid()
        {
            if (txtPINo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Proforma Invoice No should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtPINo.Focus();
                return false;
            }
            else if (txtCustomerId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Customer Name should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCust.Focus();
                return false;
            }
            else if (dGridDetails.RowCount == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please! Select the Items.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (getValidForFlex() == false)
            {
                return false;
            }
            else if (txtVal.Text == "0")
            {
                MessageBox.Show(Form.ActiveForm, "Involice Value should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtVal.Focus();
                return false;
            }
            else if (General.GridChk_Dupl_3Cols(dGridDetails, "ItemId", "Size", "Colour") == false)
            {
                return false;
            }
            else if (btnAdd.Text == "&Save")
            {
                clsInvoiceProforma objInvoiceProforma = new clsInvoiceProforma();
                if (objInvoiceProforma.check_For_Duplication(txtPINo.Text.Trim(), Convert.ToInt32(cmbCust.SelectedValue), Convert.ToInt32(txtPIId.Text), new_flag) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Proforma Invoice No Already Exist...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return true;
            }

        }

        private bool getValidForFlex()
        {

            foreach (DataGridViewRow dRow in dGridDetails.Rows)
            {
                if (General.Chk_Rec_Exist("select Count(*) from Item where ItemCode='" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "'") == false)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Item does not exist ... Do you want to create?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        int ItemId = Convert.ToInt16(General.Get_New_Id("Item", "ItemId"));
                        string tQuery = "INSERT INTO [Item] ([ItemId],[ItemCode],[ItemName],[CategoryCode],[MeasureUnit],[AltMeasureUnit]) VALUES " +
                            "(" + ItemId + ",'" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "','" + dRow.Cells["ItemName"].FormattedValue.ToString().Replace("'", "''") + "','2','" + dRow.Cells["UOM"].FormattedValue + "','" + dRow.Cells["UOM"].FormattedValue + "')";
                        General.Execute_Query(tQuery);
                    }
                }
            }

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["Rate"].Value == null || tGVRow.Cells["Rate"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the Valid Rate .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 6)
                    return false;
                }
                else if (tGVRow.Cells["Qty"].Value == null || tGVRow.Cells["Qty"].Value.ToString() == "" || tGVRow.Cells["Qty"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the Valid Qty .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 6)
                    return false;
                }
                else if (tGVRow.Cells["ItemName"].Value.ToString() == null || tGVRow.Cells["ItemName"].Value.ToString() == "" || tGVRow.Cells["ItemName"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemName .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 3)
                    return false;
                }
                else if (tGVRow.Cells["ItemCode"].Value.ToString() == null || tGVRow.Cells["ItemCode"].Value.ToString() == "" || tGVRow.Cells["ItemCode"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemCode .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 4)
                    return false;
                }
                else if (tGVRow.Cells["UOM"].Value.ToString() == null || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["UOM"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the MeasureUnit .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 16)
                    return false;
                }
                else if (Dc_trans_made == true)
                {
                    DataTable Table = General.Get_DBRec_Details("select * from ProformaInvSub where PInvId=" + Convert.ToInt32(txtPIId.Text) + " and slno=" + tGVRow.Cells["SlNo"].Value);
                    if (Table.Rows.Count != 0)
                    {
                        if (Convert.ToInt32(tGVRow.Cells["Qty"].Value) < (Convert.ToDecimal(Table.Rows[0]["Qty"].ToString()) - Convert.ToDecimal(Table.Rows[0]["QtyToSend"].ToString())))
                        {
                            MessageBox.Show(((Table.Rows[0]["Qty"].ToString() != Table.Rows[0]["QtyToSend"].ToString()) ? "Since " + (Convert.ToInt32(Table.Rows[0]["Qty"].ToString()) - Convert.ToInt32(Table.Rows[0]["QtyToSend"].ToString())) + " " + tGVRow.Cells["UOM"].Value + " of '" + tGVRow.Cells["Qty"].Value + "' '" + ItemCode + "' has been received Already from Customer, " : "") + Environment.NewLine + " Qty should be greater or equal to " + (Convert.ToInt32(Table.Rows[0]["Qty"].ToString()) - Convert.ToInt32(Table.Rows[0]["QtyToSend"].ToString())), "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                            tGVRow.Cells["Qty"].Value = (Convert.ToInt32(Table.Rows[0]["Qty"].ToString()) - Convert.ToInt32(Table.Rows[0]["QtyToSend"].ToString()));
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            btnAddRecord.Enabled = true;
            reset_buttons();
            ViewFunction();
        }

        private void ViewFunction()
        {
            try
            {
                clsInvoiceProforma objInvoiceProforma = new clsInvoiceProforma();
                clsVInvoiceProforma objVInvoiceProforma = new clsVInvoiceProforma();

                if ((objInvoiceProforma.CountInvoiceProforma()) == true)
                {
                    Variabl.gViewForm = "FrmInvoiceProforma";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        new_flag = false;

                        txtPIId.Text = Variabl.gViewValue;
                        objVInvoiceProforma = objInvoiceProforma.GetInvoiceProforma(txtPIId.Text.Trim());

                        txtPIId.Text = objVInvoiceProforma.PInvId.ToString();
                        txtPINo.Text = objVInvoiceProforma.InvNo.ToString();
                        dtpPODate.Value = Convert.ToDateTime(objVInvoiceProforma.InvDate);
                        txtCustomerId.Text = objVInvoiceProforma.CustomerId;
                        cmbCust.Text = General.Retrieve_Name("select CustName from [Customer] where CustId=" + objVInvoiceProforma.CustomerId + "");
                        txtAddress.Text = General.Retrieve_Name("select CustAddr from [Customer] where CustId=" + objVInvoiceProforma.CustomerId + "");
                        txtPayTerm.Text = objVInvoiceProforma.PayTerm.ToString();
                        txtRemarks.Text = objVInvoiceProforma.Remarks.ToString();
                        txtVal.Text = objVInvoiceProforma.Val.ToString();

                        txtExcise.Text = objVInvoiceProforma.Excise.ToString();
                        txtCessED.Text = objVInvoiceProforma.CessED.ToString();
                        txtHighCessED.Text = objVInvoiceProforma.HighCessED.ToString();
                        txtTINPerc.Text = objVInvoiceProforma.TINPerc.ToString();
                        txtCSTPerc.Text = objVInvoiceProforma.CSTPerc.ToString();
                        txtTransChrgs.Text = objVInvoiceProforma.TransChrgs.ToString();
                        txtOtherChrgs.Text = objVInvoiceProforma.OtherChrgs.ToString();
                        txtPFPerc.Text = objVInvoiceProforma.PFPerc.ToString();
                        txtPFAmount.Text = objVInvoiceProforma.PFAmount.ToString();
                        txtVal.Text = objVInvoiceProforma.Val.ToString();

                        chkSent.Checked = objVInvoiceProforma.Sent;
                        dtpSentDate.Value = Convert.ToDateTime(objVInvoiceProforma.SentDate);
                        chkConformed.Checked = objVInvoiceProforma.Conformed;
                        dtpConformedDate.Value = Convert.ToDateTime(objVInvoiceProforma.ConformedDate);
                        dtpDeliveryDate.Value = Convert.ToDateTime(objVInvoiceProforma.DeliveryDate);
                        chkCST.Checked = objVInvoiceProforma.chkCST;
                        chkFormH.Checked = objVInvoiceProforma.chkFormH;
                        txtSelectedPO.Text = General.Retrieve_Name("Select PoNo from MfgPO where ProfInvNo='" + objVInvoiceProforma.InvNo.ToString() + "'");

                        InvCancl = objVInvoiceProforma.InvCancl;
                        if (InvCancl == true)
                        {
                            cancelled.Visible = true;

                            //timer1.Interval = _blinkFrequency;
                            //timer1.Start();
                        }
                        else
                            cancelled.Visible = false;

                        ProfInvGridDetails = objInvoiceProforma.GetGridInvoiceProforma(txtPIId.Text.Trim());
                        dGridDetails.DataSource = ProfInvGridDetails;

                        objInvoiceProforma.Laod_GridDetails(UOM, ItemCode);
                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            int tItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
                            DataTable table = new DataTable();
                            table = objInvoiceProforma.LoadDrwCodeDescriptionDetls(tItemId);

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                                //dGridDetails.Rows[i].Cells["SGST"].Value = table.Rows[0]["SGST"].ToString();
                                //dGridDetails.Rows[i].Cells["SGSTValues"].Value = table.Rows[0]["SGSTValues"].ToString();
                                //dGridDetails.Rows[i].Cells["CGST"].Value = table.Rows[0]["CGST"].ToString();
                                //dGridDetails.Rows[i].Cells["CGSTValues"].Value = table.Rows[0]["CGSTValues"].ToString();
                                //dGridDetails.Rows[i].Cells["IGST"].Value = table.Rows[0]["IGST"].ToString();
                                //dGridDetails.Rows[i].Cells["IGSTValues"].Value = table.Rows[0]["IGSTValues"].ToString();
                               
                            }
                        }
                        //if (General.Chk_Rec_Exist("SELECT Count(*) FROM ProformaInvSub WHERE PInvId=" + Convert.ToInt32(txtPIId.Text) + " AND QtyToSend<>Qty ") == true)
                        //{
                        //    Dc_trans_made = true;
                        //    Unfreeze_Controls(false);
                        //}
                        //else
                        //{
                        //    Dc_trans_made = false;
                        //    Unfreeze_Controls(true);
                        //}
                        FunCalculate();

                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void Unfreeze_Controls(bool TF)
        {
            cmbCust.Enabled = TF;
            txtPINo.Enabled = TF;
            dtpPODate.Enabled = TF;
            txtVal.Enabled = TF;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (btnEdit.Text == "&Edit")
            {
                funEdit();
            }
            else
            {
                funSave();
                txtCSTPerc.Text = "0";
            }
        }

        private void funEdit()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            clsInvoiceProforma objInvoiceProforma = new clsInvoiceProforma();
            if (cmbCust.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select From Customer...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCust.Focus();
            }
            else
            {
                if (CheckblankRow() == false)
                {
                    DataRow dRow;
                    dRow = ProfInvGridDetails.NewRow();

                    dRow["PInvId"] = txtPIId.Text.Trim();
                    dRow["ItemID"] = 0;
                    dRow["Qty"] = 0;
                    dRow["UOM"] = "";
                    dRow["Rate"] = 0;

                    dRow["Discount"] = 0;
                    dRow["Amount"] = 0;

                    //dRow["ItemCode"] = 0;
                    //dRow["ItemName"] = 0;
                    //dRow["QuoteId"] = 0;
                    //dRow["ItmCancl"] = false;

                    ProfInvGridDetails.Rows.Add(dRow);
                    dGridDetails.DataSource = ProfInvGridDetails;
                    //objInvoiceProforma.Laod_GridDetails(UOM, ItemCode);
                    dGridAddSlno();
                }
            }
        }

        public bool CheckblankRow()
        {
            bool res = false;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["ItemId"].Value.ToString() == "0" || tGVRow.Cells["Qty"].Value.ToString() == "0" || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                {
                    res = true;
                }
            }
            return res;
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

        private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            DataGrid dg = sender as DataGrid;
            var currentcell = dGridDetails.CurrentCellAddress;
            if (e.KeyChar == 13)
            {
                int iColumn = dGridDetails.CurrentCell.ColumnIndex;
                int iRow = dGridDetails.CurrentCell.RowIndex;
                int iRowCount = dGridDetails.Rows.Count;
                if (iColumn == dGridDetails.Columns["Amount"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value) != 0)
                {
                    btnAddRecord_Click(sender, e);
                    if (dGridDetails.Rows.Count == iRowCount + 1)
                        dGridDetails.CurrentCell = dGridDetails["ItemCode", iRow + 1];
                }
                //else
                //{
                //    if (CheckblankRow() == false)
                //    dGridDetails.CurrentCell = dGridDetails[iColumn + 1, iRow];
                //}
            }
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"] )
            {
                ClassValidation.validFloat_GridView_Keypress(dGridDetails.CurrentCell, e);
            }

        }

        private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.Control.KeyPress -= new KeyPressEventHandler(Column_KeyPress);
            if (dGridDetails.CurrentCell.ColumnIndex == 9 || dGridDetails.CurrentCell.ColumnIndex == 10 || dGridDetails.CurrentCell.ColumnIndex == 11) //Desired Column
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    tb.KeyPress += new KeyPressEventHandler(Column_KeyPress);
                }
            }

            if (e.Control is DataGridViewComboBoxEditingControl)
            {
                ((ComboBox)e.Control).DropDownStyle = ComboBoxStyle.DropDownList;

                //((ComboBox)e.Control).AutoCompleteSource = AutoCompleteSource.ListItems;
                //((ComboBox)e.Control).AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            }

            if (dGridDetails.CurrentCell.ColumnIndex == 3 && e.Control is ComboBox)
            {
                ComboBox comboBox = e.Control as ComboBox;
                comboBox.Leave += LastColumnComboSelectionChanged;
            }
        }


        private void LastColumnComboSelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (((ComboBox)sender).SelectedValue != null)
                {
                    int ItemId = 0;
                    string ItemCode = "";

                    ItemId = Convert.ToInt32(((ComboBox)sender).SelectedValue);
                    ItemCode = ((ComboBox)sender).Text.ToString();


                    clsInvoiceProforma objInvoiceProforma = new clsInvoiceProforma();
                    DataTable table = new DataTable();
                    table = objInvoiceProforma.LoadDescriptionDetls(ItemId);

                    if (table.Rows.Count > 0)
                    {
                        decimal tRate = 0;

                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        //if (cmbPONo.Text != "")
                        //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QuoteId"].Value = table.Rows[0]["QuoteId"].ToString();
                        decimal tRate1 = Convert.ToDecimal(table.Rows[0]["Rate"].ToString());

                        //if (cmbPONo.Text != "")
                        //tRate = General.Retrieve_Decimal("select Rate from QuoteSub where QuoteId=" + cmbPONo.SelectedValue + " and ItemId=" + ItemId + " ");

                        if (tRate == 0)
                            tRate = General.Retrieve_Decimal("select Rate from ProformaInvSub where ItemId=" + ItemId + "");

                        if (tRate == 0)
                            tRate = General.Retrieve_Decimal("select Rate from ItemSub where ItemId=" + ItemId + " and NameId=" + cmbCust.SelectedValue + "");

                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = tRate;

                        if (tRate == 0)
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = tRate1;

                    }
                }
                dGridDetails_CurrentCellDirtyStateChanged(sender, new EventArgs());
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = 0;

            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGSTValue"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGSTValue"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGSTValue"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGSTValue"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGSTValue"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGSTValue"].Value = 0;
           

           
            //if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value))
            //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = 0;
            calc_row_amt();
            FunCalculate();
        }

        private void dGridDetails_Click(object sender, EventArgs e)
        {
            if (dGridDetails.RowCount == 0)
                btnAddRecord_Click(sender, e);
        }



        private void Column_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["PInvId"])
            {
                if (!char.IsControl(e.KeyChar)
                    && !char.IsDigit(e.KeyChar)
                    && e.KeyChar != '.')
                {
                    e.Handled = true;
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            funClear();
            if (Convert.ToBoolean(General.Retrieve_Name("Select PDF from MiscMore")) == true)
                chkPDF.Checked = true;
            else
                chkPDF.Checked = false;
        }

        private void funClear()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));
            new_flag = false;
            ClearFields();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void txtExcise_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtExcise);
        }

        private void txtCessED_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtExcise);
        }



        private void txtHighCessED_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtHighCessED);
        }



        private void txtTINPerc_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtTINPerc);
        }


        private void txtCSTPerc_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtCSTPerc);
        }


        private void txtTransChrgs_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtTransChrgs);
        }

        private void txtOtherChrgs_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtOtherChrgs);
        }

        private void txtPFPerc_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtPFPerc);
        }

        private void txtPFAmount_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtPFAmount);
        }






        private void calc_row_amt()
        {
            decimal tmpAmt;
            double totSGstaAmount;
            double totCGstaAmount;
            double totIGstaAmount = 0;
            decimal tot = 0;
            decimal tot1=0;
            decimal tot2=0;
            decimal tot3=0;
             double IGST=0;


            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                tmpAmt = (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) ) ;
                tmpAmt = Convert.ToDecimal(string.Format("{0:0.00}", tmpAmt));
                dGridDetails.Rows[i].Cells["Amount"].Value = tmpAmt; //mpAmt * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Tax"].Value) / 100);


                if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["IGST"])
                {
                    if (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value) > 0)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = "0.00";
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value = "0.00";
                    }

                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value) + IGstAmount;
                }
                else if ((dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["SGST"]))
                {
                    if (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value) > 0)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = "0.00";
                    }
                }
                else if ((dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["CGST"]))
                {
                    if (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value) > 0)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = "0.00";
                    }
                }


                totSGstaAmount = (((Convert.ToDouble(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDouble(dGridDetails.Rows[i].Cells["Rate"].Value)) * (Convert.ToDouble(dGridDetails.Rows[i].Cells["SGST"].Value) / 100)));
                 dGridDetails.Rows[i].Cells["SGSTValue"].Value = Convert.ToDouble(totSGstaAmount).ToString("0.00");

                 totCGstaAmount = (((Convert.ToDouble(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDouble(dGridDetails.Rows[i].Cells["Rate"].Value)) * (Convert.ToDouble(dGridDetails.Rows[i].Cells["CGST"].Value) / 100)));
                 dGridDetails.Rows[i].Cells["CGSTValue"].Value = Convert.ToDouble(totCGstaAmount).ToString("0.00");


                 totIGstaAmount = (((Convert.ToDouble(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDouble(dGridDetails.Rows[i].Cells["Rate"].Value)) * (Convert.ToDouble(dGridDetails.Rows[i].Cells["IGST"].Value) / 100)));
                 dGridDetails.Rows[i].Cells["IGSTValue"].Value = Convert.ToDouble(totIGstaAmount).ToString("0.00");

                 dGridDetails.Rows[i].Cells["Amount"].Value = (Convert.ToDouble(tmpAmt) + totSGstaAmount + totCGstaAmount + totIGstaAmount).ToString("0.00");   
           }
            
        }

       
        
        private void FunCalculate()
        {
            try
            {
                decimal tot = 0;
                decimal pack_forwd = 0;
                decimal CessEd = 0;
                decimal highcessED = 0;
                decimal Excise;


                calc_row_amt();
                int a = dGridDetails.RowCount;

                if (a > 0)
                {
                    for (int i = 0; i < a; i++)
                    {
                        tot = tot + ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value))) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["SGSTValue"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["CGSTValue"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGSTValue"].Value);
                        //dGridDetails.Rows[i].Cells["Amount"].Value = ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)))+Convert.ToDecimal(dGridDetails.Rows[i].Cells["SGSTValue"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["CGSTValue"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGSTValue"].Value);
                        //tot = tot + Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                    }
                }

                //if (Convert.ToDecimal(Val(txtPFPerc.Text)) > 0) //|| txtpackforwd.Text==null)
                //    if (Convert.ToDecimal(txtPFPerc.Text == "" || txtPFPerc.Text == "0" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
                //    {
                //        pack_forwd = (tot * (Convert.ToDecimal(txtPFPerc.Text)) / 100);
                //    }
                //    else
                //    {
                //        pack_forwd = Convert.ToDecimal(Val(txtPFAmount.Text));
                //    }

                //tot = (tot + pack_forwd);
                ////Excise = ((tot * Convert.ToDecimal(txtExcise.Text == "" ? 0 : Convert.ToDecimal(txtExcise.Text)) / 100));
                //CessEd = (tot * Convert.ToDecimal(Val(txtExcise.Text.ToString())) / 100) * Convert.ToDecimal(Val(txtCessED.Text.ToString())) / 100;
                //highcessED = (tot * Convert.ToDecimal(Val(txtExcise.Text.ToString())) / 100) * Convert.ToDecimal(Val(txtHighCessED.Text.ToString())) / 100;
                //tot = tot + (tot * Convert.ToDecimal(Val(txtExcise.Text.ToString())) / 100) + CessEd + highcessED;
                //tot = tot + Convert.ToDecimal(Val(txtTransChrgs.Text.ToString()));

                ////if (Convert.ToDecimal(Val(txtCSTPerc.Text.ToString())) != 0)
                //if (Convert.ToDecimal(txtCSTPerc.Text == "" || txtCSTPerc.Text == "0" ? 0 : Convert.ToDecimal(txtCSTPerc.Text)) > 0)
                //{
                //    tot = tot + (tot * Convert.ToDecimal(Val(txtCSTPerc.Text.ToString())) / 100);
                //}
                //else
                //{
                //    tot = tot + (tot * Convert.ToDecimal(Val(txtTINPerc.Text.ToString())) / 100);
                //}

                tot = tot + Convert.ToDecimal(Val(txtOtherChrgs.Text.ToString()));
                tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(Val(tot))));
                //tot = Math.Round(tot);
                txtVal.Text = tot.ToString("0.00");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        public static double Val(string expression)
        {
            if (expression == null)
                return 0;

            //try the entire string, then progressively smaller
            //substrings to simulate the behavior of VB's 'Val',
            //which ignores trailing characters after a recognizable value:
            for (int size = expression.Length; size > 0; size--)
            {
                double testDouble;
                if (double.TryParse(expression.Substring(0, size), out testDouble))
                    return testDouble;
            }

            //no value is recognized, so return 0:
            return 0;
        }
        public static double Val(object expression)
        {
            if (expression == null)
                return 0;

            double testDouble;
            if (double.TryParse(expression.ToString(), out testDouble))
                return testDouble;

            //VB's 'Val' function returns -1 for 'true':
            bool testBool;
            if (bool.TryParse(expression.ToString(), out testBool))
                return testBool ? -1 : 0;

            //VB's 'Val' function returns the day of the month for dates:
            System.DateTime testDate;
            if (System.DateTime.TryParse(expression.ToString(), out testDate))
                return testDate.Day;

            //no value is recognized, so return 0:
            return 0;
        }
        public static int Val(char expression)
        {
            int testInt;
            if (int.TryParse(expression.ToString(), out testInt))
                return testInt;
            else
                return 0;
        }



        //private void cmbPONo_SelectionChangeCommitted(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        clsInvoiceProforma objInvoiceProforma = new clsInvoiceProforma();
        //        clsVInvoiceProforma objVInvoiceProforma = new clsVInvoiceProforma();

        //        ProfInvGridDetails = General.Clear_Grid("ProformaInvSub", "PInvId");
        //        dGridDetails.DataSource = ProfInvGridDetails;

        //        if (cmbPONo.Text != "")
        //        {
        //            int tQuoteId = Convert.ToInt32(cmbPONo.SelectedValue);

        //            objVInvoiceProforma = objInvoiceProforma.GetQuoteMaster(tQuoteId);
        //            dtpQuoteDate.Value = Convert.ToDateTime(objVInvoiceProforma.QuoteDate);

        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }
        //}


        private void dGridDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dGridDetails.IsCurrentCellDirty)
            {
                dGridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }




        private void dGridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            clsInvoiceProforma objInvoiceProforma = new clsInvoiceProforma();
            if (e.Exception.Message == "DataGridViewComboBoxCell value is not valid.")
            {
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    int tItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
                    DataTable table = new DataTable();
                    table = objInvoiceProforma.LoadDrwCodeDescriptionDetls(tItemId);

                    if (table.Rows.Count > 0)
                    {
                        //dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                        //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                    }
                }
                e.ThrowException = false;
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
            clsInvoiceProforma objInvoiceProforma = new clsInvoiceProforma();
            try
            {
                foreach (DataRow tRow in ProfInvGridDetails.Rows)
                {
                    if (tRow["ItemId"].ToString() == dGridDetails.CurrentRow.Cells["ItemId"].Value.ToString())
                    {
                        ProfInvGridDetails.Rows.Remove(tRow);
                        dGridDetails.DataSource = ProfInvGridDetails;
                        break;
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            funDelete();
        }

        private void funDelete()
        {
            try
            {
                getGvDetailsIntoTable();

                if (General.Chk_Rec_Exist("SELECT Count(*) FROM ProformaInvSub WHERE PInvId=" + Convert.ToInt32(txtPIId.Text) + "") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "You cannot delete this Purchase Order , since some transactions has been made already...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                }
                else
                {

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        clsInvoiceProforma objInvoiceProforma = new clsInvoiceProforma();
                        int POID = General.Retrieve_Id("Select POId from MfgPO where PONo='" + txtSelectedPO.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + "");
                        string ProFInvNo = General.Retrieve_Name("Select ProfInvNo from MfgPO where POId = " + POID + "");
                        General.Insert_Update_Delete("update MfgPO set PITally=false where POId=(select POId from MfgPO where PONo='" + txtSelectedPO.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " )");
                        General.Insert_Update_Delete("Update MfgPo set ProfInvNo = null where POId=(select POId from MfgPO where PONo='" + txtSelectedPO.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " ) ");
                        if (objInvoiceProforma.DeleteInvoiceProforma(txtPIId.Text.Trim(), ProfInvGridDetails) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            funClear();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void FrmInvoiceProforma_KeyUp(object sender, KeyEventArgs e)
        {
            if (btnAdd.Enabled == false)
            {
                if (e.KeyCode == Keys.F10)
                {
                    if (cancelled.Visible == false)
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Cancel this Purchase Order? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                        if (res == DialogResult.Yes)
                        {
                            InvCancl = true;
                            cancelled.Visible = true;
                            cancelled.Text = "PO cancelled...";
                            General.Execute_Query("update ProformaInv set cancl=true  where PInvId=" + Convert.ToInt32(txtPIId.Text));
                        }
                    }
                    else //imgCancel.Visible = True
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Revert this Cancelled Purchase Order?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                        if (res == DialogResult.Yes)
                        {
                            InvCancl = false;
                            cancelled.Visible = false;
                            cancelled.Text = "PO cancelled...";
                            General.Execute_Query("update ProformaInv set cancl=false   where PInvId=" + Convert.ToInt32(txtPIId.Text));
                        }
                    }
                    reset_buttons();
                }
            }
            if (e.KeyCode == Keys.F5)
            {
                FrmItem cfFrmItem = new FrmItem();//frm item master
                cfFrmItem.ShowDialog(this);
            }
        }

        private void txtExcise_TextChanged(object sender, EventArgs e)
        {
            //if (txtExcise.Text == "")
            //    txtExcise.Text = "0";
            FunCalculate();
        }

        private void txtCessED_TextChanged(object sender, EventArgs e)
        {
            //if (txtCessED.Text == "")
            //    txtCessED.Text = "0";
            FunCalculate();
        }

        private void txtHighCessED_TextChanged(object sender, EventArgs e)
        {
            //if (txtHighCessED.Text == "")
            //    txtHighCessED.Text = "0";
            FunCalculate();
        }

        private void txtTINPerc_TextChanged(object sender, EventArgs e)
        {

            //if (txtTINPerc.Text == "")
            //    txtTINPerc.Text = "0";
            if (Convert.ToDecimal(txtTINPerc.Text == "" ? 0 : Convert.ToDecimal(txtTINPerc.Text)) > 0)
                txtCSTPerc.Text = "0";

            FunCalculate();
        }

        private void txtCSTPerc_TextChanged(object sender, EventArgs e)
        {
            //if (txtCSTPerc.Text == "")
            //    txtCSTPerc.Text = "0";
            if (Convert.ToDecimal(txtCSTPerc.Text == "" ? 0 : Convert.ToDecimal(txtCSTPerc.Text)) > 0)
                txtTINPerc.Text = "0";
            FunCalculate();
        }

        private void txtTransChrgs_TextChanged(object sender, EventArgs e)
        {
            //if (txtTransChrgs.Text == "")
            //    txtTransChrgs.Text = "0";
            FunCalculate();
        }

        private void txtOtherChrgs_TextChanged(object sender, EventArgs e)
        {
            if (txtOtherChrgs.Text == "")
                txtOtherChrgs.Text = "0";
            FunCalculate();
        }

        private void txtPFPerc_TextChanged(object sender, EventArgs e)
        {
            //if (txtPFPerc.Text == "")
            //    txtPFPerc.Text = "0";
            if (Convert.ToDecimal(txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
                txtPFAmount.Text = "0";
            FunCalculate();
        }

        private void txtPFAmount_TextChanged(object sender, EventArgs e)
        {
            //if (txtPFAmount.Text == "")
            //    txtPFAmount.Text = "0";
            if (Convert.ToDecimal(txtPFAmount.Text == "" ? 0 : Convert.ToDecimal(txtPFAmount.Text)) > 0)
                txtPFPerc.Text = "0";
            FunCalculate();
        }

        private void txtVal_DoubleClick(object sender, EventArgs e)
        {
            FunCalculate();
        }

        private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            dGridDetails.CurrentCell.Style.BackColor = Color.SkyBlue;
        }

        private void dGridDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnPODetails_Click(object sender, EventArgs e)
        {
            if (cmbCust.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select Customer!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            else
            {
                Variabl.gCustId = General.Retrieve_Id("Select CustId from Customer Where CustName='" + cmbCust.Text + "'");
                FrmPODetails chFrmPODetails = new FrmPODetails();
                chFrmPODetails.StartPosition = FormStartPosition.CenterScreen;
                DialogResult result = chFrmPODetails.ShowDialog();
                if (result == DialogResult.OK)
                {
                    load_PODetails(Variabl.gPOId);
                    txtRemarks.Text = General.Retrieve_Name("select Remark from MfgPO where POId=" + Variabl.gPOId + "");
                }
                
            }
        }

        public void load_PODetails(string POIds)
        {
            // Dont Refer General class for the below function. Seperate Function is writen in same form refer that function.
            Get_DBRec_BindGrid(dGridDetails, "Select 1 as SlNo,[POId] As PInvId,[ItemId],(select [ItemCode] from Item Where [ItemId]=MfgPOSub.ItemId) as ItemCode,(select [ItemName] from Item Where ItemId=MfgPOSub.ItemId) as ItemName, [Size],[Colour],[UOM],[Qty],[Rate],Qty*Rate as Amt,SGST,CGST,IGST,SGSTValue,IGSTValue,CGSTValue from MfgPoSub Where [POId] in (" + POIds + ")");
            FunCalculate();
            
            int POId;

            //To display Selected PO
            POId = General.Retrieve_Id("Select RefPOId from ProformaInv where PInvId=" + txtPIId.Text + "");
            string PoNo = General.Retrieve_Name("Select PONo from MfgPO where POId in (" + POIds + ")");
            txtSelectedPO.Text = PoNo;
            
            //To display CST in PI which is fetched from Corresponding PO
            txtCSTPerc.Text = General.Retrieve_Name("Select CSTPerc from MfgPO where POId in (" + POIds + ")");
            

            //To display VAT in PI which is fetched from Corresponding PO
            txtTINPerc.Text = General.Retrieve_Name("Select TINPerc from MfgPO where POId in (" + POIds + ")");
            

            //To display EXCISE in PI which is fetched from Corresponding PO
            txtExcise.Text = General.Retrieve_Name("Select Excise from MfgPO where POId in (" + POIds + ")");
            

            //To display CessED in PI which is fetched from Corresponding PO
            txtCessED.Text = General.Retrieve_Name("Select CessOnED from MfgPO where POId in (" + POIds + ")");
            

            //To display HighCessED in PI which is fetched from Corresponding PO
            txtHighCessED.Text = General.Retrieve_Name("Select HighCessOnED from MfgPO where POId in (" + POIds + ")");


            //To display PFPerc,PFAmount in PI which is fetched from Corresponding PO
            txtPFPerc.Text = General.Retrieve_Name("Select PFPerc from MfgPO where POId in (" + POIds + ")");
            txtPFAmount.Text = General.Retrieve_Name("Select PFAmount from MfgPO where POId in (" + POIds + ")");

            //To display TransChrgs,OtherChrg in PI which is fetched from Corresponding PO
            txtTransChrgs.Text = General.Retrieve_Name("Select TransChrgs from MfgPO where POId in (" + POIds + ")");
            txtOtherChrgs.Text = General.Retrieve_Name("Select OtherChrg from MfgPO where POId in (" + POIds + ")");

        }


        public void Get_DBRec_BindGrid(DataGridView tDataGrid, string tQuery)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            ProfInvGridDetails = new DataTable();
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(ProfInvGridDetails);
            tDataGrid.DataSource = ProfInvGridDetails;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            int MaxRows;

            int CurrSheet = 1;
            double calc_no_of_sheets;
            int X;
            int rc;
            int a = 21;
            int i;
            string tmpId, tmpREC, ans;
            string tmp, tmp1, tmp2, tmp3;
            string tmp4 = "";
            double dblTotalQty;

            if (dGridDetails.Rows.Count > 0)
            {
                if (General.Chk_Rec_Exist("Select Count(*) from Misc") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\MfgPerformaInv.xlt";
                Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);
                Excel.Sheets excelSheets = excelWorkbook.Worksheets;
                Microsoft.Office.Interop.Excel._Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                app.Visible = true;

                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='mfginv'");


                    // Print Company Address
                    worksheet.Cells[2, 1] = Variabl.gCompanyName;
                    string temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
                    string[] arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    int AddLineNo = 3;
                    int Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 1] = arr[i];
                    }
                    // Endof Print Company Addresss


                    // Print Customer Address
                    worksheet.Cells[11, 2] = cmbCust.Text;
                    temp = General.Retrieve_Name("select custaddr from customer where custname='" + General.ReplStr(cmbCust.Text, "'", "''") + "'");
                    arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    AddLineNo = 12;
                    Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 2] = arr[i];
                    }
                    // E Print Customer GSTIN
                    string cmbGSTNO = General.Retrieve_Name("Select VATRegNo from Customer Where CustId = (Select CustId from Customer Where CustName = '" + cmbCust.Text + "')");
                    worksheet.Cells[17, 2] = "GSTIN :" + cmbGSTNO;

                    DataTable Table = General.Get_DBRec_Details("Select * from Misc");
                    if (Table.Rows.Count != 0)
                    {
                        if (Table.Rows[0]["MyVATRegNo"].ToString() != "")
                        {
                            worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString();
                            if (Table.Rows[0]["MyPANNo"].ToString() != "")
                            {
                                worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString();
                                if (Table.Rows[0]["MyCSTNo"].ToString() != "")
                                    worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString() + " CST : " + Table.Rows[0]["MyCSTNo"].ToString();
                            }
                        }
                    }

                    Table = General.Get_DBRec_Details("select CSTno,LSTno, VATRegNo from Customer where CustName = '" + General.ReplStr(cmbCust.Text, "'", "''") + "'");
                    if (Table.Rows[0]["VATRegNo"].ToString() != "")
                    {
                        worksheet.Cells[17, 1] = "GSTIN : ";
                        worksheet.Cells[17, 2] = Table.Rows[0]["VATRegNo"].ToString();
                        if (Table.Rows[0]["CSTno"].ToString() != "")
                        {
                            worksheet.Cells[17, 1] = "GSTIN : ";
                            worksheet.Cells[17, 2] = Table.Rows[0]["VATRegNo"].ToString() + " CST No : " + Table.Rows[0]["CSTno"].ToString();
                        }
                    }

                    //DataTable Table = General.Get_DBRec_Details("Select * from Misc");
                    //if (Table.Rows.Count != 0)
                    //{
                    //    if (Table.Rows[0]["MyVATRegNo"].ToString() != "")
                    //    {
                    //        worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString();
                    //        if (Table.Rows[0]["MyPANNo"].ToString() != "")
                    //        {
                    //            worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString();
                    //            if (Table.Rows[0]["MyCSTNo"].ToString() != "")
                    //                worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString() + " CST : " + Table.Rows[0]["MyCSTNo"].ToString();
                    //        }
                    //    }
                    //}

                    //Table = General.Get_DBRec_Details("select CSTno,LSTno, VATRegNo from Customer where CustName = '" + General.ReplStr(cmbCust.Text, "'", "''") + "'");
                    //if (Table.Rows[0]["VATRegNo"].ToString() != "")
                    //{
                    //    worksheet.Cells[17, 1] = "TIN : ";
                    //    worksheet.Cells[17,2] = Table.Rows[0]["VATRegNo"].ToString();
                    //    if (Table.Rows[0]["CSTno"].ToString() != "")
                    //    {
                    //        worksheet.Cells[17, 1] = "TIN : ";
                    //        worksheet.Cells[17, 2]  = Table.Rows[0]["VATRegNo"].ToString() + " CST No : " + Table.Rows[0]["CSTno"].ToString();
                    //    }
                    //}

                    worksheet.Cells[11, 6] = txtPreFixNo.Text + txtPINo.Text;
                    worksheet.Cells[12, 6] = "'" + dtpPODate.Value.ToString("dd/MM/yyyy");

                    int POId;
                    POId = General.Retrieve_Id("Select RefPOId from ProformaInv where PInvId=" + txtPIId.Text + "");
                    if (POId > 0)
                    {
                        worksheet.Cells[14, 6] = General.Retrieve_Name("Select PONo from MfgPO where POId=" + POId + "");
                        DateTime PoDate = Convert.ToDateTime(General.Retrieve_Name("Select PODate from MfgPO where POId=" + POId + ""));
                        worksheet.Cells[15, 6] = "'" + PoDate.ToShortDateString();
                    }



                    DateTime DeliveryDate = Convert.ToDateTime(General.Retrieve_Name("Select DeliveryDate from ProformaInv where PInvId=" + txtPIId.Text + ""));
                    worksheet.Cells[17, 6] = "'" + DeliveryDate.ToShortDateString();
                    //worksheet.Cells[18, 6] = txtRemarks.Text;
                    worksheet.Cells[92, 1] = txtRemarks.Text;

                    //worksheet.Cells[15, 6] = General.Retrieve_Name("Select InvDate from ProformaInv where PInvId=" + txtPINo.Text + "");

                    //worksheet.Cells[15, 5] = "Ref PO: " + General.Retrieve_Name("Select RefPOId from ProformaInv where PInvId=" + txtPIId.Text + "");
                    //worksheet.Cells[18, 5] = "Ref PO: " + ans + " Dt. " + General.Retrieve_Name("select podate from dcinv where dcinvid=" + dGridDetails.Rows[0].Cells["DcInvId"].Value.ToString()); //Simulate.Val(msflex.TextMatrix(1, 0)));


                    ////'===================TO display ref PONos

                    //ans = "";
                    //for (X = 0; X < dGridDetails.Rows.Count; X++)
                    //{
                    //    tmp = General.Retrieve_Name("select pono from DcInv where DcInvId=" + Convert.ToInt32(dGridDetails.Rows[X].Cells[0].Value));
                    //    tmp1 = tmp;
                    //    //tmp = General.Remove_setBrackets_N_duplicates(tmp.Replace(",", "")); // To be done later
                    //    if (tmp == "" && (tmp1.IndexOf("{") + 1) > 0)
                    //    {
                    //        //tmp = General.Remove_Braces(tmp1);  // To be done later
                    //    }
                    //    if (!string.IsNullOrEmpty(Convert.ToString(tmp).Trim(' ')))
                    //    {
                    //        if (ans == "")
                    //        {
                    //            ans = tmp + ",";
                    //        }
                    //        else if (tmp != "" && ans != "")
                    //        {
                    //            if (ans.IndexOf(tmp + ",") + 1 > 0 || (ans.IndexOf("," + tmp + ",") + 1) > 0 || (ans.IndexOf("," + tmp) + 1) > 0)
                    //            {
                    //            }
                    //            else
                    //            {
                    //                ans = ans + tmp + ",";
                    //            }
                    //        }
                    //    }
                    //}

                    //if (ans.Length > 1)
                    //{
                    //    ans = ans.Substring(0, ans.Length - 1);
                    //    //if ponos (i.e ans) doesnot contain ',' inside    then print pono and date
                    //    if (ans.IndexOf(",") + 1 > 0)
                    //    {
                    //        worksheet.Cells[15, 5] = "Ref PO: " + ans;
                    //    }

                    //    else
                    //    {
                    //        worksheet.Cells[18, 5] = "Ref PO: " + ans + " Dt. " + General.Retrieve_Name("select podate from dcinv where dcinvid=" + dGridDetails.Rows[0].Cells["DcInvId"].Value.ToString()); //Simulate.Val(msflex.TextMatrix(1, 0)));
                    //    }
                    //}
                    ////-------------------------TO display ref PONos --------------------------------------------------------


                    if (dGridDetails.Rows.Count > MaxRows)
                    {
                        //calc_no_of_sheets = dGridDetails.Rows.Count - MaxRows;
                        calc_no_of_sheets = (double)dGridDetails.Rows.Count / (double)MaxRows;

                        if (Convert.ToInt32(calc_no_of_sheets) != calc_no_of_sheets)
                            calc_no_of_sheets = Math.Floor(calc_no_of_sheets) + 1;

                        for (X = 1; X < calc_no_of_sheets; X++)
                        //for (var x = MaxRows + 2; x <= dGridDetails.Rows.Count; x += MaxRows)
                        {

                            worksheet.Copy(After: worksheet);
                            CurrSheet = CurrSheet + 1;
                        }


                        // Sorting Worksheets
                        List<Microsoft.Office.Interop.Excel._Worksheet> for_sort = new List<Microsoft.Office.Interop.Excel._Worksheet>();

                        foreach (Microsoft.Office.Interop.Excel._Worksheet ws in excelWorkbook.Worksheets)
                        {
                            for_sort.Add(ws);
                        }

                        for_sort.Sort(delegate(Microsoft.Office.Interop.Excel._Worksheet wst1, Microsoft.Office.Interop.Excel._Worksheet wst2)
                        {
                            return wst1.Name.CompareTo(wst2.Name);//sort by worksheet's name
                        });

                        Microsoft.Office.Interop.Excel._Worksheet ws1, ws2;

                        for (i = 0; i < for_sort.Count; i++)
                        {
                            for (int j = 1; j <= excelWorkbook.Worksheets.Count; j++)
                            {
                                ws1 = (Microsoft.Office.Interop.Excel._Worksheet)excelWorkbook.Worksheets[j];
                                if (for_sort[i].Name == ws1.Name)
                                {
                                    ws2 = (Microsoft.Office.Interop.Excel._Worksheet)excelWorkbook.Worksheets[i + 1];
                                    ws1.Move(ws2, Type.Missing);
                                }
                            }
                        }
                        //End of Sorting
                    }


                    if (CurrSheet > 1)
                    {
                        for (X = 1; X <= CurrSheet; X++)
                        {
                            ((Excel.Worksheet)app.ActiveWorkbook.Sheets[X]).Activate();
                            worksheet = (Excel.Worksheet)excelSheets.get_Item(X);
                            worksheet.Cells[116, 1] = "Page " + X + " of " + CurrSheet;

                        }

                    }
                    else
                    {
                        worksheet.Cells[116, 1] = "";
                    }

                    rc = 0;
                    CurrSheet = 1;
                    double TotAmt = 0;
                    double TotSGST = 0;
                    double TotCGST = 0;
                    double TotIGST = 0;
                    double TotSCGST = 0;
                    double TotIIGST = 0;
                    int tmpCust;
                    string int_itemid;
                    string ItemCode;
                    string ItemName;
                    string hsn;
                    dblTotalQty = 0;
                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                    worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);

                    for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
                    {
                        //int_itemid = General.Retrieve_Id("select ItemId from dcinvsub where dcinvid =" + dGridDetails.Rows[X].Cells["DcInvId"].Value + "and slno=" + dGridDetails.Rows[X].Cells["SlNo"].Value);
                        //int_itemid = General.Retrieve_Id("select ItemId from dcinvsub where dcinvid =" + dGridDetails.Rows[X].Cells["DcInvId"].Value + "and slno=" + dGridDetails.Rows[X].Cells["SlNo"].Value);
                        worksheet.Cells[rc + a, 1] = X + 1;
                        worksheet.Cells[rc + a, 2] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + " " + dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
                        ItemName = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString(); 
                        
                        //worksheet.Cells[rc + a, 3] = dGridDetails.Rows[X].Cells["Size"].Value.ToString();
                        worksheet.Cells[rc + a, 4] = dGridDetails.Rows[X].Cells["Colour"].Value.ToString();
                        worksheet.Cells[rc + a, 5] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value);
                        int_itemid = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString();
                        hsn = General.Retrieve_Name(" Select  ItemId from Item Where  ItemCode = '" + int_itemid +"'");
                        worksheet.Cells[rc + a, 3] = General.Retrieve_Name("Select HSNCode from Item Where  ItemId = " + hsn);
                      //worksheet.Cells[rc + a, 3] = General.Retrieve_Name("Select HSNCode from Item Where  ItemId = " + hsn );
                        worksheet.Cells[rc + a, 6] = "'" + Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value).ToString("0.000");

                        worksheet.Cells[rc + a, 7] = "'" + Convert.ToDouble(dGridDetails.Rows[X].Cells["SGST"].Value);
                        worksheet.Cells[rc + a, 8] = "'" + Convert.ToDouble(dGridDetails.Rows[X].Cells["CGST"].Value);
                        worksheet.Cells[rc + a, 9] = "'" + Convert.ToDouble(dGridDetails.Rows[X].Cells["IGST"].Value);

                        TotSGST = TotSGST + Convert.ToDouble(dGridDetails.Rows[X].Cells["SGSTValue"].Value);
                        TotCGST = TotCGST + Convert.ToDouble(dGridDetails.Rows[X].Cells["CGSTValue"].Value);
                        TotIGST = TotIGST + Convert.ToDouble(dGridDetails.Rows[X].Cells["IGSTValue"].Value);
                        
                        worksheet.Cells[rc + a, 10] = "'" + Convert.ToDouble(dGridDetails.Rows[X].Cells["Amount"].Value).ToString("0.000");
                        dblTotalQty = dblTotalQty + Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value);
                        worksheet.Cells[85, 5] = dblTotalQty;
                        TotAmt = TotAmt + Convert.ToDouble(dGridDetails.Rows[X].Cells["Amount"].Value);
                        worksheet.Cells[85, 7] = TotAmt;//Convert.ToDecimal(dGridDetails.Rows[X].Cells["Amount"].Value); //Amount
                        //worksheet.Cells[rc + a, 3] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + "  " + General.Retrieve_Name("Select ItemName From Item where ItemCode = '" + dGridDetails.Rows[X].Cells["ItemName"].Value.ToString().Replace("'", "''") + "'");
                        //tmp = General.Retrieve_Name("select MeasureUnit from Item where ItemId=(select ItemId from DcInvSub where DcInvId = " + dGridDetails.Rows[X].Cells["DcInvId"].Value + " and SlNo = " + dGridDetails.Rows[X].Cells["SlNo"].Value + ")");
                        //worksheet.Cells[rc + a, 5] = dGridDetails.Rows[X].Cells["Qty"].Value + " " + tmp;
                        //dblTotalQty = dblTotalQty + Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value);
                        //worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["Rate"].Value;
                        //worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["Discount"].Value;
                        //worksheet.Cells[rc + a, 8] = dGridDetails.Rows[X].Cells["Amount"].Value.ToString();
                        //TotAmt = TotAmt + Convert.ToDouble(dGridDetails.Rows[X].Cells["Amount"].Value);
                        // + tmp;
                        //worksheet.Cells[42, 8] = TotAmt;
                        rc = rc + 1;
                        if (rc == MaxRows)
                        {
                            rc = 0;
                            CurrSheet = CurrSheet + 1;

                            if (CurrSheet <= excelSheets.Count)
                            {

                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                                //worksheet.Cells[20, 4] = "PreTotalQty";
                                //worksheet.Cells[20, 5] = dblTotalQty;
                                worksheet.Cells[20, 6] = "Bal B/F";
                                //worksheet.Cells[20, 10] = TotAmt;
                                worksheet.Cells[96, 10] = TotAmt.ToString("0.00");


                            }
                            //worksheet.Cells[42, 5] = dblTotalQty + tmp;
                            //worksheet.Cells[42, 8] = TotAmt;
                        }

                    }

                    //if (Convert.ToDecimal(txtPFPerc.Text) == 0 && Convert.ToDecimal(txtPFAmount.Text) == 0)
                    //{
                    //    worksheet.Cells[87, 6] = "";
                    //    worksheet.Cells[87, 7] = "";
                    //}
                    //else if (Convert.ToDecimal(txtPFPerc.Text) > 0)
                    //    //worksheet.Cells[87, 6] = Convert.ToDecimal(txtPFPerc.Text) + "%";
                    //else if (Convert.ToDecimal(txtPFAmount.Text) > 0)
                    //    //worksheet.Cells[87, 6] = "Rs";
                    //else
                    //    worksheet.Cells[87, 6] = Convert.ToDecimal(txtPFPerc.Text);

                    if (Convert.ToDecimal(txtOtherChrgs.Text) != 0)
                        worksheet.Cells[94, 7] = Convert.ToDecimal(txtOtherChrgs.Text);
                    else if (Convert.ToDecimal(txtOtherChrgs.Text) == 0)
                        worksheet.Cells[94, 7] = Convert.ToDecimal(txtOtherChrgs.Text);

                    worksheet.Cells[91, 7] = Convert.ToDouble(txtTransChrgs.Text);
                    //worksheet.Cells[93, 6] = txtCSTPerc.Text + "%";
                    //worksheet.Cells[92, 6] = txtTINPerc.Text + "%";
                    //worksheet.Cells[44, 5] = dblTotalQty;


                    //worksheet.Cells[41, 8] = Convert.ToDecimal(txtTINPerc.Text) / 100;
                    //worksheet.Cells[42, 8] = Convert.ToDecimal(txtCSTPerc.Text) / 100;
                    //worksheet.Cells[43, 8] = Convert.ToDecimal(txtCessED.Text) / 100;
                    //worksheet.Cells[44, 8] = Convert.ToDecimal(txtHighCessED.Text) / 100;
                    //worksheet.Cells[44, 8] = Convert.ToDecimal(txtExcise.Text) / 100;

                    //===================================To CALCULATE THE TOTAL of the invoice

                    double pack_forwd, vat, ServTax, cst, tot;
                    tot = 0;
                    if (dGridDetails.Rows.Count >= 1)
                    {
                        for (i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                        {
                            tot = tot + Convert.ToDouble(dGridDetails.Rows[i].Cells["Amount"].Value);

                        }
                    }
                    tot = Convert.ToDouble(tot.ToString("0.00"));
                    //if (Convert.ToDouble(txtdiscPerc.Text) != 0)
                    //{
                    //    //worksheet.Cells[44, 5] = txtdiscPerc.Text + "%";

                    //}
                    //if (Convert.ToDouble(txtdiscPerc.Text) != 0)
                    //{
                    //    worksheet.Cells[45, 7] = Convert.ToDouble(txtdiscPerc.Text) + "%";
                    //    worksheet.Cells[45, 8] = (Convert.ToDouble(dblTotalQty) * Convert.ToInt32(txtdiscPerc.Text)) / 100;
                    //    discAmount = (Convert.ToDouble(TotAmt) * Convert.ToDouble(txtdiscPerc.Text)) / 100;
                    //}

                    //tot = tot - discAmount;
                    if (Convert.ToDouble(txtPFPerc.Text) > 0)
                    {
                        pack_forwd = (tot * (Convert.ToDouble(txtPFPerc.Text)) / 100);
                    }
                    else
                    {
                        pack_forwd = Convert.ToDouble(txtPFAmount.Text);
                    }
                    pack_forwd = pack_forwd + (pack_forwd - Convert.ToDouble(pack_forwd));
                    pack_forwd = Convert.ToDouble(pack_forwd.ToString("0.00"));
                    worksheet.Cells[87, 7] = pack_forwd;
                    tot = tot + pack_forwd;
                    worksheet.Cells[91, 7] = Convert.ToDouble(txtTransChrgs.Text);

                    //if (Convert.ToDouble(txtTransChrgs.Text) == 0)
                    //{
                    tot = tot + Convert.ToDouble(txtTransChrgs.Text);
                    //}
                    vat = (tot * Convert.ToDouble(txtTINPerc.Text) / 100);
                    cst = (tot * Convert.ToDouble(txtCSTPerc.Text) / 100);
                    vat = Convert.ToDouble(vat.ToString("0.00"));
                    cst = Convert.ToDouble(cst.ToString("0.00"));
                    //if (vat == 0)
                    //{
                    //    cst = (tot * (Convert.ToDouble(txtCSTPerc.Text)) / 100);
                    //    worksheet.Cells[93, 7] = cst;
                    //}
                    //else
                    //{
                    //worksheet.Cells[93, 7] = cst;
                    worksheet.Cells[91, 7] = Convert.ToDouble(txtTransChrgs.Text);
                    //worksheet.Cells[92, 7] = vat;
                    //}
                    tot = tot + vat + cst;
                    //if (Convert.ToDouble(txtCSTPerc.Text) != 0)
                    //{
                    //    tot = tot + Convert.ToDouble(txtTransChrgs.Text);
                    //}

                    //worksheet.Cells[51, 7] = Convert.ToDouble(txtServTax.Text) / 100;
                    //worksheet.Cells[51, 8] = (Convert.ToDouble(txtServTax.Text) * Convert.ToDouble(txtOtherChrgs.Text)) / 100;
                    tot = tot + Convert.ToDouble(txtOtherChrgs.Text);

                    worksheet.Cells[87, 7] = TotSGST.ToString("0.00");
                    worksheet.Cells[92, 7] = TotCGST.ToString("0.00");
                    worksheet.Cells[93, 7] = TotIGST.ToString("0.00");


                    //============================================= END OF CALCULATING THE INVOICE VALUE

                    if (IsRoundoff == true)
                    {
                        //worksheet.Cells[95, 7] = ((tot - Convert.ToDouble(tot)) >= 0.5 ? (1 - (tot - Convert.ToDouble(tot))).ToString("0.00") : (tot - Convert.ToDouble(tot)).ToString("0.00"));
                        //worksheet.Cells[96, 7] = (Convert.ToDouble(tot) + (tot - Convert.ToDouble(tot))).ToString("0.00");

                        worksheet.Cells[95, 7] = ((tot - Convert.ToInt32(Math.Floor(Convert.ToDouble(tot)))) >= 0.5) ? (1 - (tot - Convert.ToInt32(Math.Floor(Convert.ToDouble(tot))))).ToString("0.00") : (-1 * (tot - Convert.ToInt32(Math.Floor(Convert.ToDouble(tot))))).ToString("0.00");

                        string word = (Convert.ToInt32(Math.Floor(Convert.ToDouble(tot + (tot - Convert.ToInt32(Math.Floor(Convert.ToDouble(tot)))))))).ToString("0.00");
                        worksheet.Cells[96, 7] = word;
                        tot = Convert.ToDouble(word);

                        worksheet.Cells[97, 1] = "RUPEES" + " " + General.Write_Money_In_Words(tot);
                    }
                    else
                    {
                        worksheet.Cells[96, 7] = tot.ToString("0.00");
                    }

                    if (IsRoundoff == false && Convert.ToDouble(tot) != Convert.ToInt32(Convert.ToDouble(tot)))
                    {
                        tmp = "AND PAISE " + General.Write_Money_In_Words(Convert.ToDouble(Convert.ToDouble(tot) - Convert.ToInt32(Convert.ToDouble(tot))));
                    }
                    else
                    {
                        tmp = "";
                    }
                    if (IsRoundoff == false && Convert.ToDouble(tot) != Convert.ToDouble(Convert.ToDouble(tot)))
                    {
                        string aaa = tot.ToString("0.00");
                        tot = Convert.ToDouble(aaa);
                        //worksheet.Cells[54, 1] = ("RUPEES ." + General.Write_Money_In_Words(Convert.ToInt32(Convert.ToDouble(tot))) + tmp + "ONLY").ToUpper();
                        worksheet.Cells[97, 1] = "RUPEES ." + General.Write_Money_In_Words(tot);
                    }
                    else
                    {
                        string aaa = tot.ToString("0.00");
                        tot = Convert.ToDouble(aaa);
                        worksheet.Cells[97, 1] = "RUPEES ." + General.Write_Money_In_Words(tot);
                    }

                    int chk = chkFormH.Checked ? 1 : 0;
                    if (chk == 1)
                    {
                        worksheet.Cells[92, 1] = "No Taxes under Form H";
                    }

                    int chk1 = chkCST.Checked ? 1 : 0;
                    if (chk1 == 1)
                    {
                        worksheet.Cells[93, 1] = "Against Form 'C'";
                    }

                    //    'Code for generating different copies for original, duplicate... etc in same work book 'Jagannath
                    int sheets, h;

                    sheets = excelSheets.Count;
                    for (h = 1; h <= General.Retrieve_Id("Select count(MfgInv) from MiscMoreSub Where MfgInv<>''") - 1; h++)
                    {
                        for (i = 1; i <= sheets; i++)
                        {
                            ((Excel.Worksheet)app.ActiveWorkbook.Sheets[i]).Activate();
                            worksheet = (Excel.Worksheet)excelSheets.get_Item(i);
                            worksheet.Copy(After: excelSheets[excelSheets.Count]);
                        }
                    }



                    excelWorkbook.Sheets.Select();

                    if (chkPDF.Checked == true || SendMail == true)
                    {
                        excelWorkbook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ProfInv\\" + txtPreFixNo.Text + txtPINo.Text + ".pdf");
                        app.DisplayAlerts = false;
                        app.Quit();
                        app.DisplayAlerts = true;
                        if (SendMail == false)
                            System.Diagnostics.Process.Start(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ProfInv\\" + txtPreFixNo.Text + txtPINo.Text + ".pdf");
                        else
                        {
                            //Send mail to the customer using pdf file as an attachemnt

                            string filename;

                            filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ProfInv\\" + txtPreFixNo.Text + txtPINo.Text + ".pdf";
                            MailMessage mail = new MailMessage();

                            if (General.Retrieve_Name("Select EmailSMTP from MiscMore") == "")
                            {
                                MessageBox.Show(Form.ActiveForm, "Please enter your e-mail credentials in Master-Company Details-More Details", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                this.Cursor = Cursors.Default;
                                return;
                            }

                            SmtpClient SmtpServer = new SmtpClient(General.Retrieve_Name("Select EmailSMTP from MiscMore"));

                            mail.From = new MailAddress(General.Retrieve_Name("Select EmailFrom from MiscMore"));

                            if (General.Retrieve_Name("Select EmailCC from MiscMore") != "")
                                mail.CC.Add(General.Retrieve_Name("Select EmailCC from MiscMore"));

                            if (General.Retrieve_Name("Select Email from Customer Where CustName = '" + cmbCust.Text + "'") == "")
                                MessageBox.Show(Form.ActiveForm, "Thers in no e-mail address for this customer", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            else
                                mail.To.Add(General.Retrieve_Name("Select Email from Customer Where CustName = '" + cmbCust.Text + "'"));

                            mail.Subject = "Proforma Invoice";
                            mail.Body = "Please find attached";
                            Attachment attachment = new Attachment(filename);
                            mail.Attachments.Add(attachment);

                            SmtpServer.Port = 587;
                            SmtpServer.Credentials = new System.Net.NetworkCredential(General.Retrieve_Name("Select EmailUN from MiscMore"), General.Retrieve_Name("Select EmailPWD from MiscMore"));
                            SmtpServer.EnableSsl = false;
                            SmtpServer.Send(mail);
                            MessageBox.Show(Form.ActiveForm, "e-Mail sent successfully!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        }

                    }
                    else
                    {
                        excelWorkbook.PrintPreview();
                        excelWorkbook = null;
                        app = null;
                    }

                    //excelWorkbook.PrintPreview();
                    ////worksheet.PrintPreview();
                    //excelWorkbook = null;
                    //app = null;
                    this.Cursor = Cursors.Default;

                } //end of try

                catch (System.Exception ex)
                {
                    MessageBox.Show("Print error!!!");
                    MessageBox.Show(ex.Message);
                    this.Cursor = Cursors.Default;
                    return;
                }
            }

            else
            {

            }
        }

        private void btnMail_Click(object sender, EventArgs e)
        {
            //, txtPIId.Text.Trim(), txtPINo.Text.Trim(), dtpPODate.Value.ToString("dd/MM/yyyy")
            SendMail = true;
            btnPrint_Click(sender, e);
            chkSent.Checked = true;
            dtpPODate.Value = DateTime.Now;
            General.Execute_Query("update ProformaInv set [Sent]=" + true + ",[SentDate]='" + DateTime.Now.ToShortDateString() + "' where PInvId=" + txtPIId.Text.Trim() + "");
        }

        private void chkFormH_CheckedChanged(object sender, EventArgs e)
        {
            clsDcInvoice objDCInvoice = new clsDcInvoice();
            clsVDcInvoice objVDCInvoice = new clsVDcInvoice();

            int chk1 = chkFormH.Checked ? 1 : 0;
            if (chk1 == 1)
            {
                chkCST.Checked = false;
                //chkCST.Enabled = false;
                chkFormH.Enabled = true;
                //lblCformDetail.Enabled = false;

                txtTINPerc.Text = "0";
                txtCSTPerc.Text = "0";
                //txtServTax.Text = "0";
                objVDCInvoice.FormH = true;
                objVDCInvoice.ServTax = 0;
                objVDCInvoice.CSTPerc = 0;
                objVDCInvoice.CST = false;
                objVDCInvoice.VATPerc = 0;

            }
            else
            {
                chkCST.Enabled = true;
                chkFormH.Enabled = true;
                //lblCformDetail.Enabled = false;
            } 
        }

        private void chkCST_CheckedChanged(object sender, EventArgs e)
        {
            clsDcInvoice objDCInvoice = new clsDcInvoice();
            clsVDcInvoice objVDCInvoice = new clsVDcInvoice();

            int chk1 = chkCST.Checked ? 1 : 0;
            if (chk1 == 1)
            {
                chkFormH.Checked = false;
                //chkFormH.Enabled = false;
                chkCST.Enabled = true;
                //lblCformDetail.Enabled = true;

                txtTINPerc.Text = "0";
                //txtServTax.Text = "0";
                objVDCInvoice.VATPerc = 0;
                objVDCInvoice.ServTax = 0;
            }

            else
            {
                chkCST.Enabled = true;
                chkFormH.Enabled = true;
                //lblCformDetail.Enabled = false;
            }
        }

        private void txtTINPerc_Click(object sender, EventArgs e)
        {
            chkCST.Checked = false;
        }

        private void btnQuit_Click_1(object sender, EventArgs e)
        {
            General.CloseForm(this);

        }

        

        

        
    }
}

            
       

        





























    
