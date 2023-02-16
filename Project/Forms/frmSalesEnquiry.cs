using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.Windows.Forms;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using Excel = Microsoft.Office.Interop.Excel;
using MySql.Data.MySqlClient;


namespace eTrans.Forms
{
    public partial class frmSalesEnquiry : Form
    {
       
        DataTable EnquiryTable = new DataTable();
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        string tmp;
     


        public bool IsRoundoff;
        public bool redStock;
        public bool new_flag;

        frmSalesEnquiryGridDetails cfFrmSalesEnquiryGridDetails = new frmSalesEnquiryGridDetails();
        private DataTable SalesEnqiryGridDetails = new DataTable();
        public frmSalesEnquiry()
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
                   
                    btnAdd.Enabled = false;
                    if (User_Value != 4 && (User_Value != 1 || User_Value != 0))
                    {
                        btnAdd.Enabled = true;
                        btnAdd.Text = "&Add";
                    }
                    if (User_Value == 1)
                    {
                        btnAdd.Enabled = false;
                    }

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpEnquiry.Enabled = false;

                    break;

                case 1:
                    //Add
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
                    
                    grpEnquiry.Enabled = true;

                    break;

                case 2:
                    //Save
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpEnquiry.Enabled = false;

                    break;

                case 3:
                    //Edit
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Update";
                    }
                    if (User_Value == 1)
                    {
                        btnEdit.Enabled = false;
                    }

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;

                    grpEnquiry.Enabled = true;

                    break;

                case 4:
                    //Update
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpEnquiry.Enabled = false;

                    break;

                case 5:
                    //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;

                        btnEdit.Text = "&Edit";
                    }
                    if (User_Value == 1)
                    {
                        btnEdit.Enabled = false;
                    }
                    if (User_Value == 3)
                    {
                        btnAdd.Enabled = true;
                    }
                    if (User_Value == 0)
                    {
                        btnView.Enabled = false;
                    }

                    btnView.Enabled = false;
                    if (User_Value == 12 || User_Value == 4)
                    {
                        btnDelete.Enabled = true;
                    }
                    btnReset.Enabled = true;

                    grpEnquiry.Enabled = false;

                    break;

                case 6:
                    //load
                    if (User_Value != 4)
                    {
                        if (User_Value == 1 || User_Value == 0)
                        {
                            btnAdd.Enabled = false;
                            btnAdd.Text = "&Add";
                            btnView.Enabled = true;
                            btnEdit.Enabled = false;
                            btnDelete.Enabled = false;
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

                    grpEnquiry.Enabled = false;

                    break;
            }


        }

        public void ClearFields()
        {
          try
            {
                General.ClearControls(this);
                EnquiryTable = General.Clear_Grid("EnquirySalesSub", "EnquiryId");
                rdbLab.Checked = true;
                clsSalesEnquiry objSalesEnquiry = new clsSalesEnquiry();
                SalesEnqiryGridDetails = General.Clear_Grid("EnquirySalesSub","EnquiryId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = SalesEnqiryGridDetails;
            }
          catch ( Exception  ee)
            {
                MessageBox.Show(ee.Message);
            }          
        }


        private void btnAdd_Click(Object sender, EventArgs e)
        {
            btnEditRow.Enabled = false;
          
            btnDeleteRow.Enabled = false;
            if (btnAdd.Text == "&Add")
            {
                funAdd();
            }
            else
            {
                funSave();
            }
        }



        private void funAdd()
        {

            new_flag = true;
            ClearFields();
            LoadDefaults();
            txtEnquiryId.Text = General.Get_New_Id("EnquirySales", "EnquiryId");
            //int EnquiryNo = General.Retrieve_Id("SELECT EnquiryNo from enquirysales where EnquiryId=(select max(EnquiryId) from enquirysales)") + 1;
            //txtEnquiryNo.Text = EnquiryNo.ToString();
            string LastEnqNo;
            int NewNo = 0;

            General.Chk_Rec_Exist("Select * from enquirysales ");
            LastEnqNo = General.Retrieve_Name("Select InternalRefEnqNo from EnquirySales Order by EnquiryId Desc Limit 1");
            if (LastEnqNo != "")
            {
                string[] SplitEnqNo = LastEnqNo.Split('/');
                NewNo = Convert.ToInt32(SplitEnqNo[2]) + 1;
                txtInternalRefNo.Text = "FT/ENQ/" + NewNo + "/" + Variabl.gFinacialyear;
               
            }else
            {
                NewNo = 1;
                txtInternalRefNo.Text = "FT/ENQ/" + NewNo + "/" + Variabl.gFinacialyear;
            }
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtEnquiryNo.Focus();
        }
         

        private void funSave()
        {
            try
            {
                //if chk_for_modification() = true Then
                if (isvalid() == true)
                {
                    clsVSalesEnquiry objVSalesEnquiry = new clsVSalesEnquiry();
                    clsSalesEnquiry objSalesEnquiry = new clsSalesEnquiry();
                    int NoOfItems;
                    objVSalesEnquiry.EnquiryId = Convert.ToInt32(txtEnquiryId.Text.Trim());
                    objVSalesEnquiry.CustId = Convert.ToInt32(cmbCustomer.SelectedValue);
                    objVSalesEnquiry.EnquiryNo = txtEnquiryNo.Text.Trim();
                    objVSalesEnquiry.EnquiryDate = dtpEnquiryDate.Value;
                    objVSalesEnquiry.InternalEnquiryNo = txtInternalRefNo.Text;
                    //   objVSalesEnquiry.RFQMode = txtRFQMode.Text.Trim();
                    objVSalesEnquiry.CommMode = Convert.ToInt32(cmbCommMode.SelectedValue);
                    objVSalesEnquiry.RFQDate = dtpRFQDate.Value;
                    objVSalesEnquiry.Remark = txtRemarks.Text.Trim();
                    objVSalesEnquiry.Terms = "";
                    objVSalesEnquiry.TotalAdvLicense = General.Val(txtTotalAdvLicense.Text);
                    objVSalesEnquiry.CompleteEnquiry = chkComplteEnquiry.Checked;
                    objVSalesEnquiry.NoOfAdvLicense = Convert.ToInt16(General.Val(txtNoOfAdvLicense.Text));
                    objVSalesEnquiry.AdvLicensePer = Convert.ToDouble(General.Val(txtAdvLicensePer.Text));
                    objVSalesEnquiry.ProjectId = Convert.ToInt16(cmbProject.SelectedValue);
                    
                    if (rdbMfg.Checked == true)
                        objVSalesEnquiry.MfgOrLab = true;
                    else if (rdbLab.Checked == true)
                        objVSalesEnquiry.MfgOrLab = false;
                    objVSalesEnquiry.CompanyId = Variabl.gCompanyId;
                    objVSalesEnquiry.CreatedBy = Variabl.gUserId;
                    objVSalesEnquiry.ModifiedBy = Variabl.gUserId;
                    DialogResult res;
                    if (btnAdd.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        objVSalesEnquiry.EnquiryId = Convert.ToInt32(txtEnquiryId.Text.Trim());
                        //EnquiryTable = General.Grid_to_Table(dGridDetails);
                        NoOfItems = EnquiryTable.Rows.Count;
                        if (objSalesEnquiry.SaveSalesEnquiry(objVSalesEnquiry, NoOfItems, btnAdd) == true)
                        {
                            //for (int i = 0; i < dGridDetails.Rows.Count; i++)
                            //{
                                Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value);
                                Variabl.gSalesEnquiryItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
                                //if (General.Chk_Rec_Exist("Select *  from EnquirySalesSub where EnquiryId = " + Convert.ToInt32(txtEnquiryId.Text.Trim()) + " and ItemId = " + Variabl.gSalesEnquiryItemId + " and SlNo = " + Variabl.gGridSlNo + "") == true)
                                if (btnAdd.Text == "&Save") 
                                {
                                    objSalesEnquiry.SaveGridSalesEnquiry(dGridDetails, txtEnquiryId.Text.Trim());  //objSalesEnquiry.UpdateGridSalesEnquiry(dGridDetails, txtEnquiryId.Text.Trim());
                                }
                                else
                                {

                                    //if ((new_flag == false))
                                    //{
                                    //    Delete_Details_DcInvId_from_DB();
                                    //}
                                    objSalesEnquiry.UpdateGridSalesEnquiry(dGridDetails, txtEnquiryId.Text.Trim());  //objSalesEnquiry.SaveGridSalesEnquiry(dGridDetails, txtEnquiryId.Text.Trim());
                                }
                            //}
                            new_flag = false;
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            if (Variabl.gCallView == false)
                            {
                                SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                                ClearFields();
                            }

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

         public void Delete_Details_DcInvId_from_DB()
         {
                 General.Insert_Update_Delete("delete from EnquirySalesSub where EnquiryId=" + txtEnquiryId.Text );
         }


       
         public bool isvalid()
         {
             if (string.IsNullOrEmpty(cmbCustomer.Text))
             {
                 MessageBox.Show(Form.ActiveForm, "Please select customer name!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                 cmbCustomer.Focus();
                 return false;
             }
             else if (string.IsNullOrEmpty(txtEnquiryNo.Text))
             {
                 MessageBox.Show(Form.ActiveForm, "Enter the Enquiry Number .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                 txtEnquiryNo.Focus();
                 return false;
             }
             else if (dGridDetails.RowCount == 0)
             {
                 MessageBox.Show(Form.ActiveForm, "Please Select the Items!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                 return false;
             }
            else if (rdbLab.Checked==false & rdbMfg.Checked==false)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Enquiry Type!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                rdbLab.Focus();
                return false;
            }
             else if(txtEnquiryNo.Text=="")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the Enquiry Number .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtEnquiryNo.Focus();
                return false;
            }
            else if (string.IsNullOrEmpty(cmbProject.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Project! ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtEnquiryNo.Focus();
                return false;
            }
            return true;
            
         }



         public bool check_For_Duplication()
         {

             int CurrentYear1 = 0;
             int CurrentYear2 = 0;
             int CustId = 0;
             CurrentYear1 = General.get_FinYear(dtpEnquiryDate.Value);
             CurrentYear2 = CurrentYear1 + 1;
             CustId = Convert.ToInt32(cmbCustomer.SelectedValue);
             if (General.Chk_Rec_Exist("select count(*) from EnquirySales where EnquiryNo='" + txtEnquiryNo.Text.Replace("'", "''") + "' and CustId = " + CustId + " and  EnquiryDate between '4/1/" + CurrentYear1.ToString() + "' and '3/31/" + CurrentYear2.ToString() + " 23:59'") == true)
             {
                 MessageBox.Show(Form.ActiveForm, " A Record with same Enquiry No. already exists with this Customer !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                 return true;
             }

             return false;
         }

         private void btnQuit_Click(object sender, EventArgs e)
         {
            DialogResult res = MessageBox.Show("Do you want to close this form?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {
                General.CloseForm(this);
            }
         }


         public void getGvDetailsIntoTable()
         {
             clsSalesEnquiry objSalesEnquiry = new clsSalesEnquiry();
             try
             {
                 int x = dGridDetails.Rows.Count;
                 for (int i = 0; i < x; i++)
                 {
                     EnquiryTable.Rows[i]["EnquiryId"] = txtEnquiryId.Text.Trim().ToString();
                     EnquiryTable.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                     EnquiryTable.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                     EnquiryTable.Rows[i]["YearlyQty"] = dGridDetails.Rows[i].Cells["YearlyQty"].Value;
                     EnquiryTable.Rows[i]["BatchSize"] = dGridDetails.Rows[i].Cells["BatchSize"].Value;
                     EnquiryTable.Rows[i]["PiecePrize"] = dGridDetails.Rows[i].Cells["PiecePrize"].Value;
                     EnquiryTable.Rows[i]["Feasibility"] = dGridDetails.Rows[i].Cells["Feasibility"].Value;
                     EnquiryTable.Rows[i]["FirstYearForecast"] = dGridDetails.Rows[i].Cells["FirstYearForecast"].Value;
                     EnquiryTable.Rows[i]["SecondYearForecast"] = dGridDetails.Rows[i].Cells["SecondYearForecast"].Value;
                     EnquiryTable.Rows[i]["ThirdYearForecast"] = dGridDetails.Rows[i].Cells["ThirdYearForecast"].Value;
                    

                 }
             }
             catch (Exception ee)
             {
                 MessageBox.Show(ee.Message);
             }
         }
         private void ViewFunction()
         {
             try
             {
                 
                 clsSalesEnquiry objSalesEnquiry = new clsSalesEnquiry();
                 clsVSalesEnquiry objVSalesEnquiry = new clsVSalesEnquiry();
                 new_flag = false;
             
                 if (objSalesEnquiry.CountEnquiryDetails() == true)
                 {
                     Variabl.gViewForm = "frmSalesEnquiry";
                 
                     FrmView cfFrmView = new FrmView();
                     cfFrmView.StartPosition = FormStartPosition.CenterParent;
                     cfFrmView.ShowDialog(this);
                     if (Variabl.gIdSelection == true)
                     {
                         txtEnquiryId.Text = Variabl.gViewValue;
                         objVSalesEnquiry = objSalesEnquiry.GetEnquiryDetails(txtEnquiryId.Text.Trim());
                         if (objVSalesEnquiry.CreatedBy > 0)
                         {
                             lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVSalesEnquiry.CreatedBy + " ");
                             lblCreatedOn.Text = "Creted On : " + objVSalesEnquiry.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                         }

                         if (objVSalesEnquiry.ModifiedBy > 0)
                         {
                             lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVSalesEnquiry.ModifiedBy + " ");
                             lblModifiedOn.Text = "Modified On : " + objVSalesEnquiry.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                         }
                         cmbCustomer.SelectedValue = objVSalesEnquiry.CustId;
                        cmbCustomer_SelectionChangeCommitted(null, null);
                         txtEnquiryId.Text = objVSalesEnquiry.EnquiryId.ToString();
                         txtEnquiryNo.Text = objVSalesEnquiry.EnquiryNo.ToString();
                         txtInternalRefNo.Text = objVSalesEnquiry.InternalEnquiryNo.ToString();
                         //txtRFQMode.Text = objVSalesEnquiry.RFQMode.ToString();
                         cmbCommMode.SelectedValue = objVSalesEnquiry.CommMode;
                         dtpRFQDate.Value = objVSalesEnquiry.RFQDate;
                         txtRemarks.Text = objVSalesEnquiry.Remark;
                         txtTotalAdvLicense.Text = objVSalesEnquiry.TotalAdvLicense.ToString("0.00");
                         txtNoOfAdvLicense.Text = objVSalesEnquiry.NoOfAdvLicense.ToString();
                         chkComplteEnquiry.Checked = objVSalesEnquiry.CompleteEnquiry;
                         txtAdvLicensePer.Text = objVSalesEnquiry.AdvLicensePer.ToString("0.00");
                         dtpEnquiryDate.Value = objVSalesEnquiry.EnquiryDate;
                         cmbProject.SelectedValue = objVSalesEnquiry.ProjectId;

                         if (objVSalesEnquiry.MfgOrLab == true)
                         {
                             rdbMfg.Checked = true;
                         }
                         else
                         {
                             rdbLab.Checked = true;
                         }
                         EnquiryTable = objSalesEnquiry.GetGridEnquirySales(txtEnquiryId.Text.Trim());
                         dGridDetails.DataSource = EnquiryTable;
                        //objSalesEnquiry.LoadGrid(dGridDetails, EnquiryTable);                     
                         for (int i = 0; i < dGridDetails.Rows.Count; i++)
                         {
                             int tItemId = Convert.ToInt32(EnquiryTable.Rows[i]["ItemId"]);
                             DataTable table = new DataTable();
                             table = objSalesEnquiry.LoadItemCodeName(tItemId);
                          //   table = General.Get_DBRec_Details("select * from enquirysalessub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " ");
                             //DataTable table1 = new DataTable();
                             //table1 = objSalesEnquiry.LoadPartForm(Convert.ToInt32(EnquiryTable.Rows[i]["PartTypeId"]));

                             //DataTable table2 = new DataTable();
                             //table2 = General.Get_DBRec_Details("Select PartType from PartType where Id = " + Convert.ToInt32(EnquiryTable.Rows[i]["PartType"]) + " ");

                             //if (table2.Rows.Count > 0)
                             //{

                             //    dGridDetails.Rows[i].Cells["PartType"].Value = table2.Rows[0]["PartType"];


                             //}
                             //if (table1.Rows.Count > 0)
                             //{

                             //    dGridDetails.Rows[i].Cells["PartForm"].Value = table1.Rows[0]["PShape"];


                             //}

                           
                             if (table.Rows.Count > 0)
                             {
                                 //dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"];
                                 //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"];
                                 dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"];
                                 dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"];
                                 dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"];
                                 dGridDetails.Rows[i].Cells["PartTypeName"].Value = General.Retrieve_Name("Select PartType from PartType where Id = " + Convert.ToInt32(EnquiryTable.Rows[i]["PartType"]));
                                 dGridDetails.Rows[i].Cells["PartFormName"].Value = General.Retrieve_Name("Select PShape from PartShape where Id = " + Convert.ToInt32(EnquiryTable.Rows[i]["PartFormId"]));
                                // dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"];
                                // dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"];

                             }

                         }

                         //FunCalculate()
                         CalculateTotalValue();
                         SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                     }
                 }
                 else
                 {
                     MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                 }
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

         private void btnEdit_Click(object sender, EventArgs e)
         {
            btnEditRow.Enabled = true;
             btnDeleteRow.Enabled = true;
             if (btnEdit.Text == "&Edit")
             {
                 funEdit();
             }
             else
             {
                 funSave();
             }
         }


         private void funEdit()
         {
             SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
         }

         private void btnDelete_Click(object sender, EventArgs e)
         {
             funDelete();
         }

         private void funDelete()
         {
             //try
             //{
             //    clsSalesEnquiry objSalesEnquiry = new clsSalesEnquiry();
             //    //If objDcInvoice.chk_for_modi_or_Del(Convert.ToInt16(txtDcInvId.Text), txtInvNo.Text) = True Then
             //    //    getGvDetailsIntoTable()
             //    //    Dim res As DialogResult = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
             //    //    If res Is DialogResult.Yes Then
             //    //        objDcInvoice.Update_Dele_With_MfgPO(txtDcInvId.Text)
             //    //        Delete_Details_DcInvId_from_DB() ''delete the child records in dcInvSub
             //    //        If objDcInvoice.DeleteDcInvoice(Convert.ToInt16(txtDcInvId.Text)) = True Then
             //    //            MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
             //    //            funClear()
             //    //            btnAdd.Enabled = True
             //    //        Else
             //    //            MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1)
             //    //        End If
             //    //    End If
             //    //End If
             //}
             //catch (Exception ee)
             //{
             //    MessageBox.Show(ee.Message);
             //}

             try
             {
                 //getGvDetailsIntoTable();
                 //EnquiryTable = General.Grid_to_Table(dGridDetails);
                 clsSalesEnquiry objSalesEnquiry = new clsSalesEnquiry();
                 clsVSalesEnquiry objVSalesEnquiry = new clsVSalesEnquiry();
                 DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                 if (res == DialogResult.Yes)
                 {

                     if (objSalesEnquiry.DeleteSalesEnquiry((Convert.ToInt32(txtEnquiryId.Text).ToString()), EnquiryTable) == true)
                     {

                         MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                         funClear();
                     }

                     else
                     {
                         MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                     }
                 }
             }


             catch (Exception ee)
             {
                 MessageBox.Show(ee.Message);
             }
         }

         private void funClear()
         {
             SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));
             ClearFields();
         }

         private void btnReset_Click(object sender, EventArgs e)
         {
             funClear();

         }



         private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
         {
            // Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);

             Variabl.gSalesEnquiryItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
             Variabl.gSalesEnquiryId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["EnquiryId"].Value);
             Variabl.gSalesEnquiryCustId = Convert.ToInt32(cmbCustomer.SelectedValue);
             Variabl.gSalesEnquiryAssyId = 0;
             if (dGridDetails.CurrentCell.ColumnIndex == 0) //To dispaly More Details
             {
                 frmSalesEnquiryMoreDetails chFrmSalesEnquiryDetails = new frmSalesEnquiryMoreDetails();
                 var i = dGridDetails.SelectedCells[0].RowIndex;
                 var r = dGridDetails.Rows[i];
                 chFrmSalesEnquiryDetails.StartPosition = FormStartPosition.Manual;
                 var rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, false));
                 chFrmSalesEnquiryDetails.Location = new Point(rect.Left, rect.Bottom);
                 chFrmSalesEnquiryDetails.ShowDialog(this);
                 CalculatePiecePrice();

                 //To update values to database and retain the form State
                 Variabl.gCallView = true;
                 funSave();
                 Variabl.gCallView = false;
             }
             else if (dGridDetails.CurrentCell.ColumnIndex == 1) // To display Machining Details
             {
                 frmSalesEnquiryMachiningDetails chFrmSalesEnquiryDetails = new frmSalesEnquiryMachiningDetails();
                 var i = dGridDetails.SelectedCells[0].RowIndex;
                 var r = dGridDetails.Rows[i];
                 chFrmSalesEnquiryDetails.StartPosition = FormStartPosition.Manual;
                 var rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, false));
                 chFrmSalesEnquiryDetails.Location = new Point(rect.Left, rect.Bottom);
                 chFrmSalesEnquiryDetails.ShowDialog(this);
                 CalculateFromMachineOp();
                 CalculatePiecePrice();

                 //To update values to database and retain the form State
                 Variabl.gCallView = true;
                 funSave();
                 Variabl.gCallView = false;
                 //Refresh_Grid();

             }
             else if (dGridDetails.CurrentCell.ColumnIndex == 2) // To display Special Process
             {
                 frmSalesEnquirySpecialProcess chFrmSalesEnquiryDetails = new frmSalesEnquirySpecialProcess();
                 var i = dGridDetails.SelectedCells[0].RowIndex;
                 var r = dGridDetails.Rows[i];
                 chFrmSalesEnquiryDetails.StartPosition = FormStartPosition.Manual;
                 var rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, false));
                 chFrmSalesEnquiryDetails.Location = new Point(rect.Left, rect.Bottom);
                 chFrmSalesEnquiryDetails.ShowDialog(this);
                 CalculateFromSpecialProcess();
                 CalculatePiecePrice();
                 //To update values to database and retain the form State
                 Variabl.gCallView = true;
                 funSave();
                 Variabl.gCallView = false;
                // Refresh_Grid();
             }
             else if (dGridDetails.CurrentCell.ColumnIndex == 3) // To display BOM Items
             {
                 Variabl.gSalesEnquiryAssyId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
                 Variabl.gSalesEnquiryBOMLevel = Variabl.gSalesEnquiryBOMLevel + 1;
                 
                 var i = dGridDetails.SelectedCells[0].RowIndex;
                 var r = dGridDetails.Rows[i];
                 var rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, false));

                 frmSalesEnquiryBOMDetails chFrmSalesEnquiryDetails = new frmSalesEnquiryBOMDetails();
                 chFrmSalesEnquiryDetails.StartPosition = FormStartPosition.Manual;
                 chFrmSalesEnquiryDetails.Location = new Point(rect.Left, rect.Bottom);
                 chFrmSalesEnquiryDetails.ShowDialog(this);
                 //CalculateFromSpecialProcess();
                 CalculatePiecePrice();

                 //BoMDetials chBoMDetails = new BoMDetials(); //User Control
                 //chBoMDetails.Dock = DockStyle.Fill;
                 //groupBox5.Controls.Add(chBoMDetails);
                 //chBoMDetails.Location = new Point(rect.Left+50, rect.Bottom+50);
                 //chBoMDetails.BringToFront();



                 
             }

         }

         private void Refresh_Grid()
         {
             clsSalesEnquiry objSalesEnquiry = new clsSalesEnquiry();
             EnquiryTable = objSalesEnquiry.GetGridEnquirySales(txtEnquiryId.Text.Trim());
             dGridDetails.DataSource = EnquiryTable;

         }

         private void dGridDetails_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
         {
             if (e.RowIndex == -1 && (e.ColumnIndex == 0 || e.ColumnIndex == 1 || e.ColumnIndex == 2 || e.ColumnIndex == 15 || e.ColumnIndex == 19 || e.ColumnIndex == 20 || e.ColumnIndex == 21))
             {
                 e.PaintBackground(e.CellBounds, true);
                 e.Graphics.TranslateTransform(e.CellBounds.Left, e.CellBounds.Bottom);
                 e.Graphics.RotateTransform(270);
                 e.Graphics.DrawString(e.FormattedValue.ToString(), e.CellStyle.Font, Brushes.White, 5, 5);
                 e.Graphics.ResetTransform();
                 e.Handled = true;

             }
         }
 
			

		//Create new column header text
		//If ((e.RowIndex = -1) And (e.ColumnIndex = 17)) Then
		//    e.PaintBackground(e.ClipBounds, False)
		//    Dim r2 As Rectangle = e.CellBounds
		//    r2.Y = e.CellBounds.Height / 2
		//    r2.Height = e.CellBounds.Height / 2
		//    e.PaintContent(r2)
		//    e.Handled = True
		//End If
        

        private void dGridDetails_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (dGridDetails.CurrentCell.ColumnIndex == 5)
            {
                DialogResult res = MessageBox.Show(Form.ActiveForm, "Item does not exist. Do you want to create? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (res == DialogResult.Yes)
                {
                    FrmItem chFrmItem = new FrmItem();
                    chFrmItem.StartPosition = FormStartPosition.CenterScreen;
                    chFrmItem.ShowDialog();

                }
            }
        }

        private void dGridDetails_Paint(object sender, PaintEventArgs e)
        {
            var DispStr = "Part Envolope";
            Rectangle r1 = new Rectangle();
            StringFormat format = null;
            r1 = dGridDetails.GetCellDisplayRectangle(19, -1, true);
            r1.X += 1;
            r1.Y += 1;
            r1.Width = r1.Width * 3 - 2;
            r1.Height = Convert.ToInt32(r1.Height / 2.0 - 1);
            e.Graphics.FillRectangle(new SolidBrush(this.dGridDetails.ColumnHeadersDefaultCellStyle.BackColor), r1);
            format = new StringFormat();
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            e.Graphics.DrawString(DispStr, dGridDetails.ColumnHeadersDefaultCellStyle.Font, new SolidBrush(this.dGridDetails.ColumnHeadersDefaultCellStyle.ForeColor), r1, format);

        }


        public void LoadDefaults()
        {
            clsSalesEnquiry objSalesEnquiry = new clsSalesEnquiry();
            objSalesEnquiry.LoadSalesEnquiryDefaults(cmbCustomer, cmbCommMode);

        }



        private void frmSalesEnquiry_Load(object sender, EventArgs e)
        {
            new_flag = false;
            User_Value = General.Retrieve_Id("select mnuSalesEnquiry from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmSalesEnquiry'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            Variabl.gIs1DCto1Inv_MFGSALES = Convert.ToBoolean(General.Retrieve_Name("select sales1to1 from MiscMore"));
            IsRoundoff = Convert.ToBoolean(General.Retrieve_Name("select RoffSales from Misc"));
            ClearFields();
            LoadDefaults();
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));

        
        }

        private void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedIndex==-1 )
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Customer!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                cmbCustomer.Focus();
                return;
            }
            if (cmbCommMode.SelectedIndex == -1)
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Communication mode!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                cmbCommMode.Focus();
                return;
            }
           // dGridDetails.Rows[0].Cells["SlNo"].Value = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value)+1;
            Variabl.gGridSlNo = (dGridDetails.Rows.Count) ;
            Variabl.gGridAddOrUpdate = true;
            Variabl.gSalesEnquiryCustId = Convert.ToInt32(cmbCustomer.SelectedValue);
            cfFrmSalesEnquiryGridDetails.StartPosition = FormStartPosition.CenterParent;
            //cfFrmSalesEnquiryGridDetails.ShowDialog(Me)
            cfFrmSalesEnquiryGridDetails.ShowDialog(this);           
            if (cfFrmSalesEnquiryGridDetails.ItemId > 0)
            {
                //Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));
               Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
            }

        }

       



        //protected internal void Add_Or_Update_Row_Grid()
        //{
        //    DataTable Table = null;
        //    int n;
            
        //    Table = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemId = " + cfFrmSalesEnquiryGridDetails.ItemId);
        //    dGridDetails.DataSource = null;
        //    if (Variabl.gGridAddOrUpdate == true)
        //    {
        //        // Add Values to the new row ...
        //        n = dGridDetails.Rows.Add();
        //        dGridDetails.Rows[n].Cells[3].Value = dGridDetails.Rows.Count;
        //    }
        //    else
        //    {
        //        n = Variabl.gGridRowIdForUpdate;
        //    }

        //    dGridDetails.Rows[n].Cells[4].Value = txtEnquiryId.Text;
        //    dGridDetails.Rows[n].Cells[5].Value = cfFrmSalesEnquiryGridDetails.ItemId;
        //    dGridDetails.Rows[n].Cells[6].Value = Table.Rows[0]["DrawingNo"].ToString();
        //    dGridDetails.Rows[n].Cells[7].Value = Table.Rows[0]["ItemCode"].ToString();
        //    dGridDetails.Rows[n].Cells[8].Value = Table.Rows[0]["ItemName"].ToString();
        //    dGridDetails.Rows[n].Cells[9].Value = Table.Rows[0]["MeasureUnit"].ToString();
        //   // dGridDetails.Rows[n].Cells[9].Value = Table.Rows[0]["MeasureUnit"].ToString();
        //    dGridDetails.Rows[n].Cells[10].Value = cfFrmSalesEnquiryGridDetails.YearlyQty;
        //    dGridDetails.Rows[n].Cells[11].Value = cfFrmSalesEnquiryGridDetails.BatchQty;
        //    dGridDetails.Rows[n].Cells[12].Value = cfFrmSalesEnquiryGridDetails.PartType; //Table.Rows(n)("PartTypeId").ToString
        //    dGridDetails.Rows[n].Cells[13].Value = Table.Rows[0]["RawMaterialShape"].ToString();
        //    dGridDetails.Rows[n].Cells[14].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId =" + Table.Rows[0]["RawMaterialId"].ToString());
        //    dGridDetails.Rows[n].Cells[15].Value = 0; // Piece Price
        //    dGridDetails.Rows[n].Cells[16].Value = Table.Rows[0]["RawMaterialSize_L"].ToString();
        //    dGridDetails.Rows[n].Cells[17].Value = Table.Rows[0]["RawMaterialSize_W"].ToString();
        //    dGridDetails.Rows[n].Cells[18].Value = Table.Rows[0]["RawMaterialSize_T"].ToString();
        //    dGridDetails.Rows[n].Cells[19].Value = cfFrmSalesEnquiryGridDetails.Feasibility;
        
           
        //}

        //protected internal void Add_Or_Update_Row_Grid1(DataTable dGridTable)
        //{
        //    DataTable Table = null;
        //    // int n;

        //    DataColumnCollection columns = dGridTable.Columns;
        //    if (columns.Contains("DrawingNo") == false)
        //    {
        //        dGridTable.Columns.Add("DrawingNo");
        //        dGridTable.Columns.Add("ItemCode");
        //        dGridTable.Columns.Add("ItemName");
        //       // dGridTable.Columns.Add("UOM");
        //        //dGridTable.Columns.Add("RMSpec");

        //        //dGridTable.Columns.Add("PartEnvelope_T");
        //        dGridTable.Columns.Add("PartForm");
        //        //dGridTable.Columns.Add("PartEnvelope_L");
        //        //dGridTable.Columns.Add("PartEnvelope_W");

        //    }

        //    Table = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemId = " + cfFrmSalesEnquiryGridDetails.ItemId);

        //    DataRow dRow;

        //    if (Variabl.gGridAddOrUpdate == true)
        //    {
        //        // Add Values to the new row ...
        //        dRow = dGridTable.NewRow();
        //    }
        //    else
        //    {
        //        dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
        //    }


        //    dRow["EnquiryId"] = txtEnquiryId.Text;
        //    dRow["SlNo"] = General.Retrieve_Id("select count(distinct(SlNo)) from enquirysalessub where EnquiryId = " + Variabl.gSalesEnquiryId + "  order by SlNo") + 1;
        //    dRow["ItemId"] = cfFrmSalesEnquiryGridDetails.ItemId;
        //    dRow["DrawingNo"] = Table.Rows[0]["DrawingNo"].ToString();
        //    dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
        //    dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
        //    if (columns.Contains("UOM") == false)
        //    {
        //        dGridTable.Columns.Add("UOM");
        //    }
        //    dRow["UOM"] = cfFrmSalesEnquiryGridDetails.UOM;
        //    dRow["YearlyQty"] = cfFrmSalesEnquiryGridDetails.YearlyQty;
        //    dRow["BatchSize"] = cfFrmSalesEnquiryGridDetails.BatchQty;

        //    //if (chFrmPurchasePOGriDetails.SGST > 0 || chFrmPurchasePOGriDetails.CGST > 0 || chFrmPurchasePOGriDetails.IGST > 0)
        //    //{
        //    //    txtSGST.Text = "0";
        //    //    txtCGST.Text = "0";
        //    //    txtIGST.Text = "0";
        //    //}
        //    //Table.Rows[0]["RawMaterialShape"].ToString()
        //    dRow["PartType"] = cfFrmSalesEnquiryGridDetails.PartType;
        //    if (columns.Contains("PartForm") == false)
        //    {
        //        dGridTable.Columns.Add("PartForm");
        //    }
        //    dRow["PartForm"] = cfFrmSalesEnquiryGridDetails.PartForm;
        //    dRow["RMSpec"] = cfFrmSalesEnquiryGridDetails.RMSpec;
        //    //if (chFrmPurchasePOGriDetails.SGST > 0 || chFrmPurchasePOGriDetails.CGST > 0 || chFrmPurchasePOGriDetails.IGST > 0)
        //    //{
        //    //    txtSGST.Text = "0";
        //    //    txtCGST.Text = "0";
        //    //    txtIGST.Text = "0";
        //    //}
        //    //if (columns.Contains("Amount") == false)
        //    //{
        //    //    dGridTable.Columns.Add("Amount");
        //    //}
        //    //   dRow["PiecePrice"] = cfFrmSalesEnquiryGridDetails.;
        //   // Table.Rows[0]["RawMaterialSize_L"].ToString();
        //    dRow["PartEnvelope_L"] = cfFrmSalesEnquiryGridDetails.L;

        //    dRow["PartEnvelope_W"] = cfFrmSalesEnquiryGridDetails.W;
        //    dRow["PartEnvelope_T"] = cfFrmSalesEnquiryGridDetails.T;
        //    //dRow["MachiningOPDetailsCount"] = Table.Rows[0]["RawMaterialSize_T"].ToString();
        //    //dRow["SpecialProcessCount"] = Table.Rows[0]["RawMaterialSize_T"].ToString();
        //    dRow["Feasibility"] = cfFrmSalesEnquiryGridDetails.Feasibility;
           
        //    if (Variabl.gGridAddOrUpdate == true)
        //    {
        //        dGridTable.Rows.Add(dRow);
        //    }
        //    dGridDetails.DataSource = dGridTable;
        //    CalculateTotalValue();


        //}
        protected internal void Add_Or_Update_Row_Grid(DataTable dGridTable)
        {
            DataTable Table = null;
            // int n;
            DataColumnCollection columns = dGridTable.Columns;
            if (columns.Contains("ItemCode") == false)
            {
                dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("DrawingNo");
                dGridTable.Columns.Add("ItemName");
                
            }
            Table = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemId = " + cfFrmSalesEnquiryGridDetails.ItemId);
            DataRow dRow;
            if (Variabl.gGridAddOrUpdate == true)
            {
                // Add Values to the new row ...
                if (columns.Contains("NewRow") == false)
                    dGridTable.Columns.Add("NewRow");
                dRow = dGridTable.NewRow();
                dRow["NewRow"] = true;
                dRow["SlNo"] = dGridDetails.Rows.Count + 1; //General.Retrieve_Id("select count(distinct(SlNo)) from enquirysalessub where EnquiryId = " + Variabl.gSalesEnquiryId + "  order by SlNo") + 1;
                
            }
            else
            {
                dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
                dRow["SlNo"] = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value);
            }
            //if (btnAddRow.Enabled == true)
            //{
            //dRow["SlNo"] = dGridDetails.Rows.Count + 1; //General.Retrieve_Id("select count(distinct(SlNo)) from enquirysalessub where EnquiryId = " + Variabl.gSalesEnquiryId + "  order by SlNo") + 1;
                
            //}
            //else
            //{
            //dRow["SlNo"] = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value);
            //}
            dRow["EnquiryId"] = txtEnquiryId.Text;
            //dRow["SlNo"] = General.Retrieve_Id("select count(distinct(SlNo)) from enquirysalessub where EnquiryId = " + Variabl.gSalesEnquiryId + "  order by SlNo") + 1;
            dRow["ItemId"] = cfFrmSalesEnquiryGridDetails.ItemId;
            dRow["DrawingNo"] = Table.Rows[0]["DrawingNo"].ToString();
            dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            if (columns.Contains("UOM") == false)
            {
                dGridTable.Columns.Add("UOM");
            }
            dRow["UOM"] = cfFrmSalesEnquiryGridDetails.UOM;
            dRow["YearlyQty"] = cfFrmSalesEnquiryGridDetails.YearlyQty;
            dRow["BatchSize"] = cfFrmSalesEnquiryGridDetails.BatchQty;


            //dRow["PartType"] =string.IsNullOrEmpty(cfFrmSalesEnquiryGridDetails.PartType)?0:cfFrmSalesEnquiryGridDetails.PartType;
            dRow["PartType"] =  cfFrmSalesEnquiryGridDetails.PartType;
                //General.Retrieve_Name("Select PartType from parttype where Id = " + cfFrmSalesEnquiryGridDetails.PartType + "");
            if (columns.Contains("PartTypeName") == false)
            {
                dGridTable.Columns.Add("PartTypeName");
            }
            dRow["PartTypeName"] = General.Retrieve_Name("Select PartType from parttype where Id = " + cfFrmSalesEnquiryGridDetails.PartType + "");
            
           // dRow["PartType"] = General.Retrieve_Name("Select PartType from parttype where Id = " + cfFrmSalesEnquiryGridDetails.PartType + "");
            // = cfFrmSalesEnquiryGridDetails.PartForm;
           dRow["PartFormId"] = cfFrmSalesEnquiryGridDetails.PartForm;
           if (columns.Contains("PartForm") == false)
           {
               dGridTable.Columns.Add("PartForm");
           }
           dRow["PartForm"] = General.Retrieve_Name("Select PShape from PartShape where Id = " + cfFrmSalesEnquiryGridDetails.PartForm + "");
           
           dRow["RMSpec"] = cfFrmSalesEnquiryGridDetails.RMSpec;
           dRow["PartEnvelope_L"] = cfFrmSalesEnquiryGridDetails.L;
          
           dRow["PartEnvelope_W"] = cfFrmSalesEnquiryGridDetails.W;
           dRow["PartEnvelope_T"] = cfFrmSalesEnquiryGridDetails.T;
            //dRow["MachiningOPDetailsCount"] = Table.Rows[0]["RawMaterialSize_T"].ToString();
            //dRow["SpecialProcessCount"] = Table.Rows[0]["RawMaterialSize_T"].ToString();
            dRow["Feasibility"] = cfFrmSalesEnquiryGridDetails.Feasibility;
            dRow["FirstYearForecast"] = cfFrmSalesEnquiryGridDetails.FirstYearForeCast;
            dRow["SecondYearForecast"] = cfFrmSalesEnquiryGridDetails.SecondYearForeCast;
            dRow["ThirdYearForecast"] = cfFrmSalesEnquiryGridDetails.ThirdYearForeCast;
            dRow["ItemType"] = cfFrmSalesEnquiryGridDetails.ItemType;
            
            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                DataTable table = new DataTable();
                table = General.Get_DBRec_Details("Select * from EnquirySalesSub where EnquiryId=" + txtEnquiryId.Text + " ");
                if (table.Rows.Count > 0)
                {
                    dGridDetails.Rows[i].Cells["PartTypeName"].Value = General.Retrieve_Name("Select PartType from PartType where Id = " + Convert.ToInt32(EnquiryTable.Rows[i]["PartType"]));
                    dGridDetails.Rows[i].Cells["PartFormName"].Value = General.Retrieve_Name("Select PShape from PartShape where Id = " + Convert.ToInt32(EnquiryTable.Rows[i]["PartFormId"]));
                }
            }
            dGridDetails.DataSource = dGridTable;
            CalculateTotalValue();
      }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            clsVSalesEnquiry objVSalesEnquiry = new clsVSalesEnquiry();
            clsSalesEnquiry objSalesEnquiry = new clsSalesEnquiry();
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;
            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            Variabl.gSalesEnquiryId = Convert.ToInt32(txtEnquiryId.Text);
            Variabl.gYearlyQty = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["YearlyQty"].Value);
            Variabl.gBatchQty = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BatchSize"].Value);
           // Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value);     
            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {

                General.Insert_Update_Delete("Delete from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gGridRowItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                General.Insert_Update_Delete("Delete from EnquirySalesMachiningDetails where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gGridRowItemId);
                General.Insert_Update_Delete("Delete from SalesEnquirySpecialProcess where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gGridRowItemId);              
                EnquiryTable = objSalesEnquiry.GetGridEnquirySales(txtEnquiryId.Text.Trim());
                dGridDetails.DataSource = EnquiryTable;                
                //objSalesEnquiry.LoadGrid(dGridDetails, EnquiryTable);
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    int tItemId = Convert.ToInt32(EnquiryTable.Rows[i]["ItemId"]);
                    DataTable table = new DataTable();
                    table = objSalesEnquiry.LoadItemCodeName(tItemId);
                    if (table.Rows.Count > 0)
                    {
                       //dRow["SlNo"] = dGridDetails.Rows.Count + 1
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"];
                        dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"];
                        dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"];
                        dGridDetails.Rows[i].Cells["PartTypeName"].Value = General.Retrieve_Name("Select PartType from PartType where Id = " + Convert.ToInt32(EnquiryTable.Rows[i]["PartType"]));
                        dGridDetails.Rows[i].Cells["PartFormName"].Value = General.Retrieve_Name("Select PShape from PartShape where Id = " + Convert.ToInt32(EnquiryTable.Rows[i]["PartFormId"]));                      
                    }

                }
               // frmSalesEnquiry_Load( sender,  e);                            
            }
        }
     
        private void dGridDetails_CellClick(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            //If e.ColumnIndex = 0 Then

            //Variabl.gSalesEnquiryItemId = Convert.ToInt32(dGridDetails.Rows(dGridDetails.CurrentRow.Index).Cells("ItemId").Value)
            //Variabl.gSalesEnquiryId = Convert.ToInt32(dGridDetails.Rows(dGridDetails.CurrentRow.Index).Cells("EnquiryId").Value)
            //If dGridDetails.CurrentCell.ColumnIndex = 0 Then
            //    Dim chFrmSalesEnquiryDetails As New frmSalesEnquiryDetails()
            //    Dim i = dGridDetails.SelectedCells(0).RowIndex
            //    Dim r = dGridDetails.Rows(i)

            //    chFrmSalesEnquiryDetails.StartPosition = FormStartPosition.Manual
            //    Dim rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, False))
            //    chFrmSalesEnquiryDetails.Location = New Point(rect.Left, rect.Bottom)

            //    chFrmSalesEnquiryDetails.ShowDialog(Me)
            //ElseIf dGridDetails.CurrentCell.ColumnIndex = 1 Then
            //    Dim chFrmSalesEnquiryDetails As New frmSalesEnquiryMachiningDetails()
            //    Dim i = dGridDetails.SelectedCells(0).RowIndex
            //    Dim r = dGridDetails.Rows(i)

            //    chFrmSalesEnquiryDetails.StartPosition = FormStartPosition.Manual
            //    Dim rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, False))
            //    chFrmSalesEnquiryDetails.Location = New Point(rect.Left, rect.Bottom)

            //    chFrmSalesEnquiryDetails.ShowDialog(Me)
            //End If
            //Else

            //End If
        }

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;
            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            Variabl.gSalesEnquiryId = Convert.ToInt32(txtEnquiryId.Text);
            Variabl.gYearlyQty = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["YearlyQty"].Value);
            Variabl.gBatchQty = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BatchSize"].Value);
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value);       
            Variabl.gFeasibility = Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Feasibility"].Value);
            Variabl.gItemType = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemType"].Value);
            cfFrmSalesEnquiryGridDetails.StartPosition = FormStartPosition.CenterParent;
            cfFrmSalesEnquiryGridDetails.ShowDialog(this);
            if (cfFrmSalesEnquiryGridDetails.ItemId > 0)
            {
                //Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
            }

        }

        private void btnQuotation_Click(object sender, EventArgs e)
        {
            //Variabl.gPrintId = txtQuotationId.Text.Trim();
           // Variabl.gFormNameView = "FrmQuotation";
            //Reports.FrmReportViewer Rpt = new Reports.FrmReportViewer();
            //Rpt.StartPosition = FormStartPosition.WindowsDefaultLocation;
            //Rpt.ShowDialog(this);
            int MaxRows;
            int CurrSheet = 1;
            double calc_no_of_sheets;
            int X;
            int rc;
            int a;
            int i;
           if (dGridDetails.Rows.Count > 0)
            {
                if (General.Chk_Rec_Exist("Select Count(*) from Misc") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

                Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\SalesQuotation.xlt";
                Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);
                //Excel.Workbook excelWorkbook = app.Workbooks.Open(workbookPath,
                //        0, false, 5, "", "", false, Excel.XlPlatform.xlWindows, "",
                //        true, false, 0, true, false, false);
                Excel.Sheets excelSheets = excelWorkbook.Worksheets;
                Microsoft.Office.Interop.Excel._Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                app.Visible = true;

                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    a = 35;
                    MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='Quote'");

                    // Print Company Address
                    worksheet.Cells[3, 1] = Variabl.gCompanyName;
                    string temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
                    string[] arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    int AddLineNo = 4;
                    int Lines = arr.Length;
                    string KindAttn = "";
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 1] = arr[i];
                    }
                    // Endof Print Company Addresss


                    // Print Customer Address
                    worksheet.Cells[19, 2] = cmbCustomer.Text;
                    temp = General.Retrieve_Name("select custaddr from customer where custname='" + General.ReplStr(cmbCustomer.Text, "'", "''") + "'");
                    arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    AddLineNo = 20;
                    Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 2] = arr[i];
                    }
                    // Endof Print Customer Addresss

                    worksheet.Cells[31, 2] = "Quote for Manufacturing and Supply of: ";


                    KindAttn = General.Retrieve_Name("select Contact from customer where custname='" + General.ReplStr(cmbCustomer.Text, "'", "''") + "'");
                    if (KindAttn != "")
                        worksheet.Cells[33, 2] = KindAttn.Trim();

                    //worksheet.Cells[18, 5] = txtPfxQuotation.Text.Trim() + txtQuotationNo.Text;
                    //worksheet.Cells[19, 5] = dtpQuotationDate.Value;

                    //if (General.Retrieve_Name("Select VendCode from Customer Where CustName = '" + General.ReplStr(cboCustomerName.Text, "'", "''") + "'") != "")
                    //    worksheet.Cells[20, 4] = "Cust Code : " + General.Retrieve_Name("Select VendCode from Customer Where CustName = '" + General.ReplStr(cboCustomerName.Text, "'", "''") + "'");

                    //worksheet.Cells[31, 3] = txtEnqNo.Text;
                    //if (txtEnqNo.Text != "")
                    //    worksheet.Cells[31, 6] = dtpEnqDate.Value;

                    //if (rdManufacturing.Checked == true)
                    //    worksheet.Cells[22, 5] = "Manufacturing";
                    //else
                    //    worksheet.Cells[22, 5] = "Labour";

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

                    worksheet.Cells[73, 3] = "For" + Variabl.gCompanyName;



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
                            worksheet.Cells[79, 1] = "Page " + X + " of " + CurrSheet;

                        }

                    }
                    else
                    {
                        worksheet.Cells[79, 1] = "";
                    }

                    rc = 0;
                    CurrSheet = 1;
                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                    worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                    for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
                    {

                        worksheet.Cells[rc + a, 1] = dGridDetails.Rows[X].Cells["SlNo"].Value.ToString();
                        worksheet.Cells[rc + a, 2] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + " " + dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
                        worksheet.Cells[rc + a, 4] = dGridDetails.Rows[X].Cells["UOM"].Value.ToString();
                        worksheet.Cells[rc + a, 5] = dGridDetails.Rows[X].Cells["MOQ"].Value.ToString();
                        worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["Rate"].Value.ToString();
                        worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["Discount"].Value.ToString() + "%";
                        worksheet.Cells[rc + a, 8] = dGridDetails.Rows[X].Cells["Amount"].Value.ToString();
                        rc = rc + 1;

                        if (rc == MaxRows)
                        {
                            rc = 0;
                            CurrSheet = CurrSheet + 1;

                            if (CurrSheet <= excelSheets.Count)
                            {

                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);

                            }
                        }
                    }

                    string tmp2;
                    char sep;
                    sep = Convert.ToChar(Keys.Return);
                    //tmp = txtTermsConditions.Text;
                    worksheet.Cells[56, 1] = "Terms & Conditions : ";
                    worksheet.Cells[57, 1] = General.Str_Split_Using_Separator(tmp, sep, 0);

                    for (i = 1; i <= 11; i++)
                    {
                        tmp2 = General.Str_Split_Using_Separator(tmp, sep, i);
                        if ((tmp2.Length) > 2)
                        {
                            worksheet.Cells[57 + i, 1] = tmp2.Substring(1);
                        }
                        else
                        {
                            if (General.Str_Split_Using_Separator(tmp, sep, i + 1).Length < 2)
                            {
                                break;
                            }

                        }
                    }

                    //worksheet.Cells[55, 8] = txtTotalAmount.Text;
                    ////String.Format("{0:0.00}", txtTotalAmount.Text);
                    //double TotVal = Convert.ToDouble(txtTotalAmount.Text);

                    //worksheet.Cells[55, 1] = "RUPEES" + " " + General.Write_Money_In_Words(TotVal);


                    //Code for generating original, duplicate... copies


                    //End of Code for generating original, duplicate... copies



                    excelWorkbook.Sheets.Select();
                    excelWorkbook.PrintPreview();
                    //worksheet.PrintPreview();
                    excelWorkbook = null;
                    app = null;
                    this.Cursor = Cursors.Default;



                } //end try
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return;
                }
                finally
                {

                }


            }
            else
            {
                //dGridDetails.Controls.Remove(this.txtItemCode);
            }
        }

        


        //private void Button1_Click(object sender, EventArgs e)
        //{
        //    DialogResult res = MessageBox.Show("Do you want to enable this enquiry for offline editing?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //    if (res == DialogResult.Yes)
        //    {

        //        //Dim OfflineEditing As Boolean
        //        print_Offline_file();

        //        General.Insert_Update_Delete("Update EnquirySales Set OfflineEditing=1");

        //    }

        //}

        //private void print_Offline_file()
        //{
        //    var CurrSheet = 1;

        //    Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
        //    string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\OfflineEnquiry.xlsx";
        //    Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);
        //    Excel.Sheets excelSheets = excelWorkbook.Worksheets;
        //    Microsoft.Office.Interop.Excel._Worksheet worksheet = (Excel.Worksheet)excelSheets.Item[CurrSheet];
        //    app.Visible = true;

        //    try
        //    {
        //        DataTable table1 = General.Get_DBRec_Details("Select * from EnquirySales Where EnquiryId = " + txtEnquiryId.Text);
        //        if (table1.Rows.Count > 0)
        //        {
        //            worksheet.Cells[1, 2] = table1.Rows[0]["EnquiryId"];
        //            worksheet.Cells[2, 2] = table1.Rows[0]["EnquiryNo"];
        //            worksheet.Cells[3, 2] = General.Retrieve_Name("Select CustName from Customer Where CustId =" + table1.Rows[0]["CustId"].ToString());
        //            worksheet.Cells[4, 2] = table1.Rows[0]["RFQMode"];
        //            worksheet.Cells[5, 2] = table1.Rows[0]["RFQDate"];
        //            //worksheet.Cells(6, 2) = General.Retrieve_Name("Select CustName from Customer Where CustId =" & table.Rows(0)("CustId"))
        //            //worksheet.Cells(7, 2) = General.Retrieve_Name("Select CustName from Customer Where CustId =" & table.Rows(0)("CustId"))
        //            //Else
        //            //    MessageBox.Show("No Data to print!!?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)

        //        }

        //        DataTable table2 = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemId = " + cfFrmSalesEnquiryGridDetails.ItemId);

        //        if (table2.Rows.Count >= 0)
        //        {
        //            var a = 16;
        //            var rc = 0;(Convert.IsDBNull
        //            for (var X = 0; X < dGridDetails.Rows.Count; X++)
        //            {

        //                // worksheet.Cells(rc + a, 1) = dGridDetails.Rows(X).Cells("SlNo").Value.ToString()

        //                worksheet.Cells[rc + a, 2] = dGridDetails.Rows[X].Cells["DrawingNo"].Value.ToString();
        //                worksheet.Cells[rc + a, 3] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString();
        //                worksheet.Cells[rc + a, 4] = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
        //                // worksheet.Cells(rc + a, 5) = dGridDetails.Rows(X).Cells("MeasureUnit").Value.ToString()
        //                worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["YearlyQty"].Value.ToString();
        //                worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["BatchSize"].Value.ToString();
        //                rc = rc + 1;
        //            }
        //        }


        //    }
        //    catch (Exception ex)
        //    {

        //        MessageBox.Show(ex.Message);
        //        return;


        //    }

        //}


        public void CalculatePiecePrice()
        {
            var i = dGridDetails.SelectedCells[0].RowIndex;
            DataTable Table = null;
            Table = General.Get_DBRec_Details("select * from enquirysalessub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " ");
            //Table.Rows[0]["DrawingNo"].ToString()
            if (Table.Rows.Count > 0)
            {
                if (General.Retrieve_Name("Select CategoryName from Category Where CategoryCode = (Select CategoryCode from EnquiryItem Where ItemId = " + Variabl.gSalesEnquiryItemId + ")").ToUpper().Contains("ASSEMBLY") == false)
                //if (Convert.ToInt32(Table.Rows[0]["AssemblyId"]) == 0) //Item is Componenet
                {
                    Double RMCost=0;
                    Double NestingX = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["NestingX"]) ? "0" : Table.Rows[0]["NestingX"]);
                    Double NestingY = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["NestingY"]) ? "0" : Table.Rows[0]["NestingY"]);
                    Double NRC = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["NRC"]) ? "0" : Table.Rows[0]["NRC"]);
                    if(Convert.ToBoolean( Table.Rows[0]["ConsiderBlockRMCost"])==true)
                        RMCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["RMBlockCost"]) ? "0" : Table.Rows[0]["RMBlockCost"]);
                    else
                        RMCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["RMCost"]) ? "0" : Table.Rows[0]["RMCost"]);
                    Double MachininCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["MachiningCost"]) ? "0" : Table.Rows[0]["MachiningCost"]);
                    //   Double SpecialProcessCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["SpecialProcessCost"]) ? "0" : Table.Rows[0]["SpecialProcessCost"]);
                    //Double FixtureCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["FixtureCost"]) ? "0" : Table.Rows[0]["FixtureCost"]);
                    Double FinishingBenchCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["FinishingBenchCost"]) ? "0" : Table.Rows[0]["FinishingBenchCost"]);
                    Double InspectionCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["InspectionCost"]) ? "0" : Table.Rows[0]["InspectionCost"]);
                    Double CMMCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["CMMCost"]) ? "0" : Table.Rows[0]["CMMCost"]);
                    //Double ToolingCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["ToolingCost"]) ? "0" : Table.Rows[0]["ToolingCost"]);
                    Double AdditionalCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["AdditionalCost"]) ? "0" : Table.Rows[0]["AdditionalCost"]);
                    // Double SpecialProcessDetails = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["SpecialProcessDetails"]) ? " " : Table.Rows[0]["SpecialProcessDetails"]);
                    Double YearlyQty = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["YearlyQty"]) ? "0" : Table.Rows[0]["YearlyQty"]);
                    Double TotalSpclProcCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["TotalSpclProcCost"]) ? "0" : Table.Rows[0]["TotalSpclProcCost"]);
                    Double AdditionalCostFromMachining = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["AdditionalCostFromMachining"]) ? "0" : Table.Rows[0]["AdditionalCostFromMachining"]);
                    Double TransportCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["TransportCost"]) ? "0" : Table.Rows[0]["TransportCost"]);
                    Double DeburrCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["DeburrCost"]) ? "0" : Table.Rows[0]["DeburrCost"]);
                    Double PackageCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["PackageCost"]) ? "0" : Table.Rows[0]["PackageCost"]);
                    Double AssemblyCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["AssemblyCost"]) ? "0" : Table.Rows[0]["AssemblyCost"]);

                    if (Convert.IsDBNull(Convert.ToDouble(dGridDetails.Rows[i].Cells["PiecePrice"].Value)))
                    {
                        dGridDetails.Rows[i].Cells["PiecePrice"].Value = "0";
                    }

                    double PiecePrice = Convert.ToDouble(dGridDetails.Rows[i].Cells["PiecePrice"].Value);

                    //double RMCostAndNesting = (RMCost / (NestingX * NestingY));
                    //if (RMCost == 0 && NestingX == 0 && NestingY == 0)
                    //{

                    //    RMCostAndNesting = 0;
                    //}

                    //double FixtureAndTooling = (FixtureCost + ToolingCost + AdditionalCostFromMachining) / YearlyQty;
                    //if (FixtureCost == 0 && ToolingCost == 0 && AdditionalCost == 0)
                    //{
                    //    FixtureAndTooling = 0;
                    //}

                    if (Convert.ToBoolean(Table.Rows[0]["IsAmortisedNRC"])==true)  
                    {
                        PiecePrice = (RMCost + MachininCost + FinishingBenchCost + TotalSpclProcCost + CMMCost + InspectionCost + AdditionalCost + TransportCost + DeburrCost + PackageCost +AssemblyCost+ NRC);
                    }
                    else
                    {
                        PiecePrice = (RMCost + MachininCost + FinishingBenchCost + TotalSpclProcCost + CMMCost + InspectionCost + AdditionalCost + TransportCost + DeburrCost + PackageCost + AssemblyCost);
                    }

                    double Profit = General.Retrieve_Double("Select Profit from MiscMore Where CompanyId = " + Variabl.gCompanyId);

                    PiecePrice = PiecePrice + ((PiecePrice * Profit) / 100);

                    dGridDetails.Rows[i].Cells["PiecePrice"].Value = PiecePrice.ToString("0.00");
                }  //end of Item is component
                else  //Item is Assembly
                {
                    dGridDetails.Rows[i].Cells["PiecePrice"].Value = General.Retrieve_Double("Select Sum(PiecePrice) from EnquirySalesSub Where EnquiryId = " + Variabl.gSalesEnquiryId + " and AssemblyId = " + Variabl.gSalesEnquiryItemId + " ").ToString("0.00");
                }
            }                               
        }

        public void CalculateTotalValue()
        {
            Double tot = 0;                       
                for (int i = 0; i < dGridDetails.Rows.Count ; i++)
                {
                    //Convert.IsDBNull(Table.Rows[0]["AdditionalCost"]) ? "0" : Table.Rows[0]["AdditionalCost"])
                   if (Convert.IsDBNull((dGridDetails.Rows[i].Cells["PiecePrice"].Value) ))
                   {
                      dGridDetails.Rows[i].Cells["PiecePrice"].Value = "0";
                   }
                                     
                    tot = tot + ((Convert.ToDouble(dGridDetails.Rows[i].Cells["YearlyQty"].Value)) * (Convert.ToDouble(dGridDetails.Rows[i].Cells["PiecePrice"].Value)));
                    //txtTotalValue.Text = dGridDetails.Rows[i].Cells["YearlyQty"].Value * dGridDetails.Rows[i].Cells["PiecePrice"].Value;
                }
                tot = Math.Round(tot);
                txtTotalValue.Text = tot.ToString("0.00");
        }

        private void dGridDetails_DefaultValuesNeeded(object sender, System.Windows.Forms.DataGridViewRowEventArgs e)
        {
            dGridDetails.Rows[0].Cells["PiecePrice"].Value = "0";
        }

        private void txtTotalValue_TextChanged(object sender, EventArgs e)
        {

        }

        //private void dGridDetails_RowStateChanged(object sender, System.Windows.Forms.DataGridViewRowStateChangedEventArgs e)
        //{
        //    dGridAddSlno();
        //}
        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells[0].Value = i.ToString();
                Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[i - 1].Cells[0].Value);
            }
        }


        public void CalculateFromMachineOp()
        {
            Double totFixtureCost = 0;
            Double totToolingCost = 0;
            Double totAddOnCost = 0;
            Double totMachiningCost = 0;

            //totFixtureCost = General.Retrieve_Double("Select Sum(FixtureCost) from EnquirySalesMachiningDetails where  EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gSalesEnquiryItemId + "");
            //totToolingCost = General.Retrieve_Double("Select Sum(ToolingCost) from EnquirySalesMachiningDetails where  EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gSalesEnquiryItemId + "");
            //totAddOnCost = General.Retrieve_Double("Select Sum(AddOnCost) from EnquirySalesMachiningDetails where  EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gSalesEnquiryItemId + "");
            totMachiningCost = General.Retrieve_Double("Select Sum(TotalCost) from EnquirySalesMachiningDetails where  EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gSalesEnquiryItemId + "");

            General.Insert_Update_Delete("Update EnquirySalesSub Set MachiningCost =  " + totMachiningCost + "  WHERE EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gSalesEnquiryItemId + "");
           
        }



        public void CalculateFromSpecialProcess()
        {
            Double totalSpecialProcessCost = 0;          
            totalSpecialProcessCost = General.Retrieve_Double("Select Sum(TotalSpclProcCost) from SalesEnquirySpecialProcess where  EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gSalesEnquiryItemId + "");
            General.Insert_Update_Delete("Update EnquirySalesSub Set TotalSpclProcCost = " + totalSpecialProcessCost + " WHERE EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gSalesEnquiryItemId + "");
        }

        private void btnGenerateRFQ_Click(object sender, EventArgs e)
        {
            //if (General.Chk_Rec_Exist("Select * from purchaserfq where RefCustomerEnqNo = " + txtEnquiryId.Text + " ") == true)
            //{
            //    MessageBox.Show(Form.ActiveForm, "RFQ already generated for this Enquiry No.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //}
            //else
            //{
                // string value;
                //string VendIds = "";
                //DataTable table = General.Get_DBRec_Details("Select * from SalesEnquirySpecialProcess where EnquiryId = " + txtEnquiryId.Text + " and ProcessVendId <>'' ");
                //foreach (DataRow dRow in table.Rows)
                //{

                //    string val = (dRow["ProcessVendId"]).ToString();
                //    string processName = (dRow["SprocessId"]).ToString();
                //    VendIds += val + ",";
                //}
                //VendIds = VendIds.TrimEnd(',');
                //string[] Vendors = VendIds.Split(',');
                //string[] DistinctVendIds = Vendors.Distinct().ToArray();
                //string VendorName = "";
                //string MessageString = "";

                //foreach (string VendId in DistinctVendIds)
                //{
                //    string ProcessAndPartName = "";
                //    VendorName = General.Retrieve_Name("Select VendName from Vendor where VendId = " + VendId + "");

                //    for (int i = 0; i < table.Rows.Count; i++)
                //    {
                //        if (table.Rows[i]["ProcessVendId"].ToString().Contains(VendId) == true)
                //        {
                //            ProcessAndPartName = ProcessAndPartName + "Process: " + General.Retrieve_Name("Select ProcessName from SpecialProcess Where SProcessId = " + table.Rows[i]["SProcessId"]) + " Part: " + General.Retrieve_ItemCode_On_ItemId(Convert.ToInt32(table.Rows[i]["ItemId"])) + "\n";
                //        }
                //    }
                //    MessageString = MessageString + " Vendor: " + VendorName + " " + ProcessAndPartName + "\n";
                //    //DataTable SpecialProcessName = (General.Get_DBRec_Details("Select ProcessName from SpecialProcess where SProcessid in (select distinct (SprocessId) from SalesEnquirySpecialProcess where EnquiryId = " + Variabl.gSalesEnquiryId + " and ProcessVendId like '%" + Name + "%') "));
                //    //MessageBox.Show(Form.ActiveForm, "VendorName" + ": " + VendorName + " | " + "SpecialProcessName" + ": " + SpecialProcessName, "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                //}
                //DialogResult res;
                //res = MessageBox.Show(Form.ActiveForm, MessageString, "eTrans", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //if (res == DialogResult.OK)
                //{
                    GenerateRMRFQ();
                    GenerateSubConRFQ();
                    GenerateGaugesRFQ();
                    GenerateStandardPartRFQ();
                    GenerateSpecailToolsRFQ();
                //}
            //}
                                   
        }

        private void GenerateRMRFQ()
        {
            string VendIds = "";
            DataTable table = General.Get_DBRec_Details("Select * from EnquirySalesSub where EnquiryId = " + txtEnquiryId.Text + " and RMVendIds <> '' and RMRFQGenerated=false");
            foreach (DataRow dRow in table.Rows)
            {

                string val = (dRow["RMVendIds"]).ToString();
                //string processName = (dRow["SprocessId"]).ToString();
                VendIds += val + ",";


            }
            VendIds = VendIds.TrimEnd(',');
            if (VendIds.Length > 0)
            {
                string[] Vendors = VendIds.Split(',');
                string[] DistinctVendIds = Vendors.Distinct().ToArray();
                foreach (string VendId in DistinctVendIds)
                {

                    int RfqId = Convert.ToInt32(General.Get_New_Id("purchaserfq", "RfqId"));
                    int RFQNo = Convert.ToInt32(General.Get_New_Id("purchaserfq", "RfqId"));
                    string RfqDate = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
                    Variabl.gRfqId = RfqId;

                    General.Insert_Update_Delete("Insert into PurchaseRfq (RfqId,RfqNo,RfqDate,VendId,CompanyId,RefEnquiryId,RFQType) values (" +
                        RfqId + "," + RFQNo + ",'" + RfqDate + "'," + Convert.ToInt32(VendId) + "," + Variabl.gCompanyId + "," + Convert.ToInt32(txtEnquiryId.Text) + ",1)");

                    //DataTable SaleEnquirySub = General.Get_DBRec_Details("Select * from EnquirySalesSub where EnquiryId = " + txtEnquiryId.Text + "");
                    DataTable SaleEnquirySub = General.Get_DBRec_Details("Select * from EnquirySalesSub where EnquiryId = " + txtEnquiryId.Text + " and FIND_IN_SET(" + Convert.ToInt32(VendId) + ",RMVendIds)");
                    int SlNo = 1;
                    foreach (DataRow dRow in SaleEnquirySub.Rows)
                    {
                        //int SpecialProcessCount = 0;
                        string tQuery = "";
                        
                        //int SpecialProcessCount = General.Retrieve_Id("select COUNT * from SalesEnquirySpecialProcess where EnquiryId = " + txtEnquiryId.Text + " and ProcessVendId like '%" + VendId + "%' ");
                        tQuery = "INSERT INTO PurchaseRfqsub (RfqId,SlNo,ItemId,VendId,Qty,RefEnquiryItemId,RefEnquiryAssyId,BatchQty) VALUES " +
                            "(" + RfqId + "," + SlNo + "," + General.Retrieve_Id("Select ItemId from Item where ItemCode='" + dRow["RMSpec"] + "'") +
                            "," + Convert.ToInt32(VendId) + "," + dRow["FirstYearForecast"] + "," + dRow["ItemId"] + "," + dRow["AssemblyId"] + "," + dRow["BatchSize"] + ")";
                        General.Execute_Query(tQuery);
                        SlNo = SlNo + 1;

                    }


                }
                General.Insert_Update_Delete("Update EnquirySalesSub set RMRFQGenerated=true where EnquiryId = " + txtEnquiryId.Text + " and RMVendIds <> '' and RMRFQGenerated=false");
            }
            MessageBox.Show(Form.ActiveForm, "Raw Material RFQ Generation successfull!!", "eTrans", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

        }

        private void GenerateSpecailToolsRFQ()
        {
            string VendIds = "";
            DataTable table = General.Get_DBRec_Details("Select * from EnquiryItemSpecialTools where EnquiryId = " + txtEnquiryId.Text + " and SpecialToolVendIds <> '' and SpecialToolRFQGenerated=false");
            foreach (DataRow dRow in table.Rows)
            {

                string val = (dRow["SpecialToolVendIds"]).ToString();
                //string processName = (dRow["SprocessId"]).ToString();
                VendIds += val + ",";


            }
            VendIds = VendIds.TrimEnd(',');
            if (VendIds.Length > 0)
            {
                string[] Vendors = VendIds.Split(',');
                string[] DistinctVendIds = Vendors.Distinct().ToArray();
                foreach (string VendId in DistinctVendIds)
                {

                    int RfqId = Convert.ToInt32(General.Get_New_Id("purchaserfq", "RfqId"));
                    int RFQNo = Convert.ToInt32(General.Get_New_Id("purchaserfq", "RfqId"));
                    string RfqDate = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
                    Variabl.gRfqId = RfqId;

                    General.Insert_Update_Delete("Insert into PurchaseRfq (RfqId,RfqNo,RfqDate,VendId,CompanyId,RefEnquiryId,RFQType) values (" +
                        RfqId + "," + RFQNo + ",'" + RfqDate + "'," + Convert.ToInt32(VendId) + "," + Variabl.gCompanyId + "," + Convert.ToInt32(txtEnquiryId.Text) + ",3)");

                    //DataTable SaleEnquirySub = General.Get_DBRec_Details("Select * from EnquirySalesSub where EnquiryId = " + txtEnquiryId.Text + "");
                    DataTable SaleEnquirySub = General.Get_DBRec_Details("Select * from EnquiryItemSpecialTools where EnquiryId = " + txtEnquiryId.Text + " and FIND_IN_SET(" + Convert.ToInt32(VendId) + ",SpecialToolVendIds)");
                    int SlNo = 1;
                    foreach (DataRow dRow in SaleEnquirySub.Rows)
                    {
                        //int SpecialProcessCount = 0;
                        string tQuery = "";
                        
                        //int SpecialProcessCount = General.Retrieve_Id("select COUNT * from SalesEnquirySpecialProcess where EnquiryId = " + txtEnquiryId.Text + " and ProcessVendId like '%" + VendId + "%' ");
                        tQuery = "INSERT INTO PurchaseRfqsub (RfqId,SlNo,ItemId,VendId,Qty,RefEnquiryItemId,RefEnquiryAssyId,BatchQty) VALUES " +
                            "(" + RfqId + "," + SlNo + "," + dRow["ItemId"] + "," + Convert.ToInt32(VendId) + "," + dRow["Qty"] + "," + dRow["EnquiryItemId"] + "," + dRow["EnquiryAssyId"] + "," + 0 + ")";
                        General.Execute_Query(tQuery);
                        SlNo = SlNo + 1;

                    }


                }
                General.Insert_Update_Delete("Update EnquiryItemSpecialTools Set SpecialToolRFQGenerated=true where EnquiryId = " + txtEnquiryId.Text + " and SpecialToolVendIds <> '' and SpecialToolRFQGenerated=false");
            }
            MessageBox.Show(Form.ActiveForm, "Special Tool RFQ Generation successfull!!", "eTrans", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

        }

        private void GenerateGaugesRFQ()
        {
            string VendIds = "";
            DataTable table = General.Get_DBRec_Details("Select * from EnquiryItemGauges where EnquiryId = " + txtEnquiryId.Text + " and GaugesVendIds <> '' and GaugesRFQGenerated = false");
            foreach (DataRow dRow in table.Rows)
            {

                string val = (dRow["GaugesVendIds"]).ToString();
                //string processName = (dRow["SprocessId"]).ToString();
                VendIds += val + ",";


            }
            VendIds = VendIds.TrimEnd(',');
            if (VendIds.Length > 0)
            {
                string[] Vendors = VendIds.Split(',');
                string[] DistinctVendIds = Vendors.Distinct().ToArray();
                foreach (string VendId in DistinctVendIds)
                {

                    int RfqId = Convert.ToInt32(General.Get_New_Id("purchaserfq", "RfqId"));
                    int RFQNo = Convert.ToInt32(General.Get_New_Id("purchaserfq", "RfqId"));
                    string RfqDate = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
                    Variabl.gRfqId = RfqId;

                    General.Insert_Update_Delete("Insert into PurchaseRfq (RfqId,RfqNo,RfqDate,VendId,CompanyId,RefEnquiryId,RFQType) values (" +
                        RfqId + "," + RFQNo + ",'" + RfqDate + "'," + Convert.ToInt32(VendId) + "," + Variabl.gCompanyId + "," + Convert.ToInt32(txtEnquiryId.Text) + ",2)");

                    //DataTable SaleEnquirySub = General.Get_DBRec_Details("Select * from EnquirySalesSub where EnquiryId = " + txtEnquiryId.Text + "");
                    DataTable SaleEnquirySub = General.Get_DBRec_Details("Select * from EnquiryItemGauges where EnquiryId = " + txtEnquiryId.Text + " and FIND_IN_SET(" + Convert.ToInt32(VendId) + ",GaugesVendIds)");
                    int SlNo = 1;
                    foreach (DataRow dRow in SaleEnquirySub.Rows)
                    {
                        //int SpecialProcessCount = 0;
                        string tQuery = "";
                        
                        //int SpecialProcessCount = General.Retrieve_Id("select COUNT * from SalesEnquirySpecialProcess where EnquiryId = " + txtEnquiryId.Text + " and ProcessVendId like '%" + VendId + "%' ");
                        tQuery = "INSERT INTO PurchaseRfqsub (RfqId,SlNo,ItemId,VendId,Qty,RefEnquiryItemId,RefEnquiryAssyId,BatchQty) VALUES " +
                            "(" + RfqId + "," + SlNo + "," + dRow["ItemId"] + "," + Convert.ToInt32(VendId) + "," + dRow["Qty"] + "," + dRow["EnquiryItemId"] + "," + dRow["EnquiryAssyId"] + "," + 0 + ")";
                        General.Execute_Query(tQuery);
                        SlNo = SlNo + 1;

                    }


                }

                General.Insert_Update_Delete("Update EnquiryItemGauges  Set GaugesRFQGenerated = true where EnquiryId = " + txtEnquiryId.Text + " and GaugesVendIds <> '' and GaugesRFQGenerated = false");
            }
            MessageBox.Show(Form.ActiveForm, "Guages RFQ Generation successfull!!", "eTrans", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

        }

        private void GenerateStandardPartRFQ()
        {
            string VendIds = "";
            DataTable table = General.Get_DBRec_Details("Select * from EnquirySalesSub where EnquiryId = " + txtEnquiryId.Text + " and StandardPartVendIds <> '' and StandardPartRFQGenerated=false");
            foreach (DataRow dRow in table.Rows)
            {

                string val = (dRow["StandardPartVendIds"]).ToString();
                //string processName = (dRow["SprocessId"]).ToString();
                VendIds += val + ",";


            }
            VendIds = VendIds.TrimEnd(',');
            if (VendIds.Length > 0)
            {
                string[] Vendors = VendIds.Split(',');
                string[] DistinctVendIds = Vendors.Distinct().ToArray();
                foreach (string VendId in DistinctVendIds)
                {

                    int RfqId = Convert.ToInt32(General.Get_New_Id("purchaserfq", "RfqId"));
                    int RFQNo = Convert.ToInt32(General.Get_New_Id("purchaserfq", "RfqId"));
                    string RfqDate = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
                    Variabl.gRfqId = RfqId;

                    General.Insert_Update_Delete("Insert into PurchaseRfq (RfqId,RfqNo,RfqDate,VendId,CompanyId,RefEnquiryId,RFQType) values (" +
                        RfqId + "," + RFQNo + ",'" + RfqDate + "'," + Convert.ToInt32(VendId) + "," + Variabl.gCompanyId + "," + Convert.ToInt32(txtEnquiryId.Text) + ",4)");

                    //DataTable SaleEnquirySub = General.Get_DBRec_Details("Select * from EnquirySalesSub where EnquiryId = " + txtEnquiryId.Text + "");
                    DataTable SaleEnquirySub = General.Get_DBRec_Details("Select * from EnquirySalesSub where EnquiryId = " + txtEnquiryId.Text + " and FIND_IN_SET(" + Convert.ToInt32(VendId) + ",StandardPartVendIds)");
                    int SlNo = 1;
                    foreach (DataRow dRow in SaleEnquirySub.Rows)
                    {
                        //int SpecialProcessCount = 0;
                        string tQuery = "";
                        
                        //int SpecialProcessCount = General.Retrieve_Id("select COUNT * from SalesEnquirySpecialProcess where EnquiryId = " + txtEnquiryId.Text + " and ProcessVendId like '%" + VendId + "%' ");
                        tQuery = "INSERT INTO PurchaseRfqsub (RfqId,SlNo,ItemId,VendId,Qty,RefEnquiryItemId,RefEnquiryAssyId,BatchQty) VALUES " +
                            "(" + RfqId + "," + SlNo + "," + General.Retrieve_Id("Select ItemId from Item where ItemCode='" + dRow["RMSpec"] + "'") + "," + Convert.ToInt32(VendId) + "," + 
                            dRow["FirstYearForecast"]  + "," + dRow["ItemId"] + "," + dRow["AssemblyId"] + "," + dRow["BatchSize"] + ")";
                        General.Execute_Query(tQuery);
                        SlNo = SlNo + 1;

                    }


                }
                General.Insert_Update_Delete("Update EnquirySalesSub Set StandardPartRFQGenerated=true where EnquiryId = " + txtEnquiryId.Text + " and StandardPartVendIds <> '' and StandardPartRFQGenerated=false");
            }
            MessageBox.Show(Form.ActiveForm, "Standard Part RFQ Generation successfull!!", "eTrans", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

        }

        private void GenerateSubConRFQ()
        {
            string VendIds = "";
            DataTable table = General.Get_DBRec_Details("Select * from SalesEnquirySpecialProcess where EnquiryId = " + txtEnquiryId.Text + " and ProcessVendId <> '' and SprocessRFQGenerated=false");
            //DataTable table = General.Get_DBRec_Details("Select * from SalesEnquirySpecialProcess where EnquiryId = " + txtEnquiryId.Text + " and ProcessVendId <> ''and SprocessRFQGenerated=true");
            foreach (DataRow dRow in table.Rows)
            {

                string val = (dRow["ProcessVendId"]).ToString();
                string processName = (dRow["SprocessId"]).ToString();
                
                VendIds += val + ",";


            }
            VendIds = VendIds.TrimEnd(',');
            if (VendIds.Length > 0)
            {
                string[] Vendors = VendIds.Split(',');
                string[] DistinctVendIds = Vendors.Distinct().ToArray();
                foreach (string VendId in DistinctVendIds)
                {

                    int RfqId = Convert.ToInt32(General.Get_New_Id("SubConRFQ", "RfqId"));
                    int RFQNo = Convert.ToInt32(General.Get_New_Id("SubConRFQ", "RfqId"));
                    string RfqDate = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
                    Variabl.gRfqId = RfqId;

                    General.Insert_Update_Delete("Insert into SubConRFQ (RfqId,RfqNo,RfqDate,VendId,CompanyId,RefEnquiryId) values (" +
                        RfqId + "," + RFQNo + ",'" + RfqDate + "'," + Convert.ToInt32(VendId) + "," + Variabl.gCompanyId + "," + Convert.ToInt32(txtEnquiryId.Text) + ")");

                    //DataTable SaleEnquirySub = General.Get_DBRec_Details("Select * from EnquirySalesSub where EnquiryId = " + txtEnquiryId.Text + "");
                    DataTable SaleEnquirySub = General.Get_DBRec_Details("Select * from SalesEnquirySpecialProcess where EnquiryId = " + txtEnquiryId.Text + " and FIND_IN_SET(" + Convert.ToInt32(VendId) + ",ProcessVendId)");
                    int SlNo = 1;
                    foreach (DataRow dRow in SaleEnquirySub.Rows)
                    {
                        //int SpecialProcessCount = 0;
                        string tQuery = "";
                        
                        //int SpecialProcessCount = General.Retrieve_Id("select COUNT * from SalesEnquirySpecialProcess where EnquiryId = " + txtEnquiryId.Text + " and ProcessVendId like '%" + VendId + "%' ");
                        tQuery = "INSERT INTO SubConRFQSub (RfqId,SlNo,ItemId,VendId,Qty,SProcessId,AssemblyId) VALUES " +
                            "(" + RfqId + "," + SlNo + "," + dRow["ItemId"] + "," + Convert.ToInt32(VendId) + "," + General.Retrieve_Double("select firstYearforecast from enquirysalessub where EnquiryId = " + dRow["EnquiryId"] + " and ItemId = " + dRow["ItemId"]) +
                            "," + dRow["SprocessId"] + "," + dRow["AssemblyId"] + ")";
                        General.Execute_Query(tQuery);
                        SlNo = SlNo + 1;

                    }


                }
                General.Get_DBRec_Details("Update SalesEnquirySpecialProcess Set SprocessRFQGenerated=true where EnquiryId = " + txtEnquiryId.Text + " and ProcessVendId <> '' and SprocessRFQGenerated=false");
            }
            MessageBox.Show(Form.ActiveForm, "Outsourcing RFQ Generation successfull!!", "eTrans", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

        }

        private void chkComplteEnquiry_CheckedChanged(object sender, EventArgs e)
        {
            if (chkComplteEnquiry.Checked == true)
            {
                txtTotalAdvLicense.ReadOnly = false;
                txtNoOfAdvLicense.ReadOnly = false;
            }
            else
            {
                txtTotalAdvLicense.ReadOnly = true;
                txtNoOfAdvLicense.ReadOnly = true;
            }
        }

        private void txtTotalAdvLicense_TextChanged(object sender, EventArgs e)
        {
            funCalcAdvanceLicensePer();
        }

        private void txtNoOfAdvLicense_TextChanged(object sender, EventArgs e)
        {
            funCalcAdvanceLicensePer();
        }

        private void funCalcAdvanceLicensePer()
        {
            if (General.Val(txtTotalAdvLicense.Text )>0 & General.Val(txtNoOfAdvLicense.Text )>0)
            {
                double TotalRMCost = 0,AdvLicePer=0;
                double TotalAdvLicCost = General.Val(txtTotalAdvLicense.Text) * General.Val(txtNoOfAdvLicense.Text);
                TotalRMCost = General.Retrieve_Double("Select Sum(RMCostWithDuty) from EnquirySalesSub Where EnquiryId = " + txtEnquiryId.Text);
                //if (TotalAdvLicCost > 0 & TotalRMCost > 0)
                //    AdvLicePer = TotalAdvLicCost / TotalRMCost;
                //else
                //    AdvLicePer = 0;
                //txtAdvLicensePer.Text = AdvLicePer.ToString("0.00");
                lblTotRMCost.Text = "Total RM Cost = " + TotalRMCost.ToString("0.00");
            }
        }

        private void txtEnquiryNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEnquiryNo_MouseHover(object sender, EventArgs e)
        {
            ToolTip tooltipforEnquiryNo = new ToolTip();
            tooltipforEnquiryNo.ShowAlways = true;
            tooltipforEnquiryNo.SetToolTip(txtEnquiryNo, "Enter Customer Provided Number OR Self Ref No.");
            
        }

        private void cmbCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if(Convert.ToInt16(cmbCustomer.SelectedValue)>0)
                General.Load_Combo(cmbProject, "Select Id,ProjectName from Projects Where CustId=" + cmbCustomer.SelectedValue);
        }
    }
         
}
