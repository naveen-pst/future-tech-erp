
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Globalization;

using System.Text;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class frmMfgPOContractReview : Form
    {
        DataTable EnquiryContractReview = new DataTable();
        int NoOfItems = 0;
        bool new_flag = false;
       
        
       // bool new_flag = false;

        public frmMfgPOContractReview()
        {
            InitializeComponent();
        }
       
        public void ReviewFunctionButton()
        {
            if (btnApprove1.Enabled == false)
            {
                btnApprove2.Enabled = false;
                btnApprove3.Enabled = false;
                btnApprove4.Enabled = false;
                btnApprove5.Enabled = false;
                btnMangmentApp.Enabled = false;
            }
            if (btnApprove2.Enabled == false)
            {
                btnApprove1.Enabled = false;
                btnApprove3.Enabled = false;
                btnApprove4.Enabled = false;
                btnApprove5.Enabled = false;
                btnMangmentApp.Enabled = false;
            }
            if (btnApprove3.Enabled == false)
            {
                btnApprove1.Enabled = false;
                btnApprove2.Enabled = false;
                btnApprove4.Enabled = false;
                btnApprove5.Enabled = false;
                btnMangmentApp.Enabled = false;
            }
            if (btnApprove4.Enabled == false)
            {
                btnApprove1.Enabled = false;
                btnApprove2.Enabled = false;
                btnApprove3.Enabled = false;
                btnApprove5.Enabled = false;
                btnMangmentApp.Enabled = false;
            }
            if (btnApprove5.Enabled == false)
            {
                btnApprove1.Enabled = false;
                btnApprove2.Enabled = false;
                btnApprove3.Enabled = false;
                btnApprove4.Enabled = false;
                btnMangmentApp.Enabled = false;
            }
            if (btnMangmentApp.Enabled == false)
            {
                btnApprove1.Enabled = false;
                btnApprove2.Enabled = false;
                btnApprove3.Enabled = false;
                btnApprove4.Enabled = false;
                btnApprove5.Enabled = false;
            }
        }
        public void LoadDefaults()
        {
            for (int i = 0; i < dGridDetails.RowCount; i = i++)
            {
                dGridDetails.Rows[i].Cells["Accepted"].Value = 0;
                dGridDetails.Rows[i].Cells["Rejected"].Value = 0;
                dGridDetails.Rows[i].Cells["NA"].Value = 0;
                dGridDetails.Rows[i].Cells["Remarks"].Value = "";
                dGridDetails.Rows[i].Cells["HighRisk"].Value = 0;
                dGridDetails.Rows[i].Cells["MediumRisk"].Value = 0;
                dGridDetails.Rows[i].Cells["LowRisk"].Value = 0;
                dGridDetails.Rows[i].Cells["RiskRegisterRefHighRisk"].Value = "";
            }
           


        }

       
        private void dGridDetails_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
           

                //if (e.RowIndex == -1 && e.ColumnIndex == 0)
                //{
                //    e.PaintBackground(e.CellBounds, true);
                //    e.Graphics.TranslateTransform(e.CellBounds.Left, e.CellBounds.Bottom);
                //    e.Graphics.RotateTransform(270);
                //    e.Graphics.DrawString(e.FormattedValue.ToString(), e.CellStyle.Font, Brushes.Black, 5, 5);
                //    e.Graphics.ResetTransform();
                //    e.Handled = true;
                //}

            
        }

        private void SalesEnquiryPOContractReview_Load(object sender, EventArgs e)
        {
            if (General.Chk_Rec_Exist("select * from SalesEnquiryPOContractReview where POId = " + Variabl.gPOId + " and ItemId = " + Variabl.gGridRowItemId + " and MfgORLabPO = " + Variabl.gContractReview + " ")) 
            {
                ViewFunction();
                btnAdd.Enabled = true;
                btnAdd.Text = "&Update";
                Approvales.Enabled = true;
            }
            else
            {
                if (btnAdd.Enabled == true)
                    btnAdd.Text = "&Save";
                {
                    Approvales.Enabled = false;
                }
                string tQuery = "";
                tQuery = "select  Id as SlNo, Id as ContractReviewId, ReviewDescription as ReviewDescription from ContractReview where CompanyId = " + Variabl.gCompanyId + "";
                General.Get_DBRec_BindGrid(dGridDetails, tQuery);
                dGridDetails.Columns["ContractReviewId"].Visible = false;
               // LoadDefaults();
                //ViewFunction();
            }

        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            this.Close();

        }


        private void funSave()
        {

            try
            {
                if (isvalid() == true)
                {

                    clsMfgPO dGridContrct = new clsMfgPO();
                    clsVMfgPO objVMfgPO = new clsVMfgPO();
                    if (txtApprovale1.Text.Length > 0)
                    {
                        objVMfgPO.ApprovedBy1 = General.Retrieve_Id("Select UserId from User Where UserName='" + txtApprovale1.Text + "'");
                        objVMfgPO.ApprovedOn1 = dtpApp1Date.Value;
                    }
                    if (txtApprovale2.Text.Length > 0)
                    {
                        objVMfgPO.ApprovedBy2 = General.Retrieve_Id("Select UserId from User Where UserName='" + txtApprovale2.Text + "'");
                        objVMfgPO.ApprovedOn2 = dtpApp2Date.Value;
                    }
                    if (txtApprovale3.Text.Length > 0)
                    {
                        objVMfgPO.ApprovedBy3 = General.Retrieve_Id("Select UserId from User Where UserName='" + txtApprovale3.Text + "'");
                        objVMfgPO.ApprovedOn3 = dtpApp3Date.Value;
                    }
                    if (txtApprovale3.Text.Length > 0)
                    {
                        objVMfgPO.ApprovedBy4 = General.Retrieve_Id("Select UserId from User Where UserName='" + txtApprovale4.Text + "'");
                        objVMfgPO.ApprovedOn4 = dtpApp4Date.Value;
                    }
                    if (txtApprovale4.Text.Length > 0)
                    {
                        objVMfgPO.ApprovedBy5 = General.Retrieve_Id("Select UserId from User Where UserName='" + txtApprovale5.Text + "'");
                        objVMfgPO.ApprovedOn5 = dtpApp5Date.Value;
                    }
                    if (txtManagementApp.Text.Length > 0)
                    {
                        objVMfgPO.ApprovedByMangMnt = General.Retrieve_Id("Select UserId from User Where UserName='" + txtManagementApp.Text + "'");
                        objVMfgPO.ApprovedOnMangMnt = dtpMangMntDate.Value;
                    }

                    //var a = dGridDetails.SelectedCells[0].RowIndex;
                    if (General.Chk_Rec_Exist("select * from salesenquirypocontractreview where POId = " + Variabl.gPOId + " and ItemId=" + Variabl.gGridRowItemId) == true)
                    {
                        General.Insert_Update_Delete("Delete from salesenquirypocontractreview where POId=" + Variabl.gPOId + "  and ItemId = " + Variabl.gGridRowItemId);
                        //dGridContrct.delete_details_ContractId_from_DB(dGridDetails, Variabl.gPOId);
                    }
                    for (int i = 0; i < dGridDetails.Rows.Count; i++)
                    {

                        dGridContrct.SaveContractReview(dGridDetails, Variabl.gPOId, i + 1, Convert.ToInt32(dGridDetails.Rows[i].Cells["ContractReviewId"].Value), objVMfgPO);

                    }

                    this.Close();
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
                clsMfgPO dGridContrct = new clsMfgPO();
                clsVMfgPO objVMfgPO = new clsVMfgPO();
                DataTable table = new DataTable();
                new_flag = false;
                if ((dGridContrct.CountContractReview()) == true)
                {


                    string tQuery = "";
                    // tQuery = "select  POId, SlNo,ContractReviewId as ContractReviewId, Accepted,Rejected  from SalesEnquiryPOContractReview where POId = " + Variabl.gPOId + " and MfgORLabPO=" + Variabl.gContractReview ;
                    //change on 28/08/2019
                    tQuery = "select  POId, ItemId, SlNo, ContractReviewId, Accepted,Rejected,NA,Remarks,MfgORLabPO,HighRisk,MediumRisk,LowRisk,RiskRegisterRefHighRisk  from SalesEnquiryPOContractReview where POId = " + Variabl.gPOId + " and ItemId = " + Variabl.gGridRowItemId + " and MfgORLabPO=" + Variabl.gContractReview;
                    General.Get_DBRec_BindGrid(dGridDetails, tQuery);
                    dGridDetails.Columns["ContractReviewId"].Visible = false;
                    dGridDetails.Columns["POId"].Visible = false;
                    dGridDetails.Columns["ItemId"].Visible = false;
                    //dGridDetails.Columns["CompanyId"].Visible = false;

                    EnquiryContractReview = dGridContrct.GetGridContractReview(Variabl.gPOId);
                    dGridDetails.DataSource = EnquiryContractReview;
                    dGridDetails.Columns["CompanyId"].Visible = false;
                    dGridDetails.Columns["MfgORLabPO"].Visible = false;
                    dGridDetails.Columns["ApprovedBy1"].Visible = false;
                    dGridDetails.Columns["ApprovedOn1"].Visible = false;
                    dGridDetails.Columns["ApprovedBy2"].Visible = false;
                    dGridDetails.Columns["ApprovedOn2"].Visible = false;
                    dGridDetails.Columns["ApprovedBy3"].Visible = false;
                    dGridDetails.Columns["ApprovedOn3"].Visible = false;
                    dGridDetails.Columns["ApprovedBy4"].Visible = false;
                    dGridDetails.Columns["ApprovedOn4"].Visible = false;
                    dGridDetails.Columns["ApprovedBy5"].Visible = false;
                    dGridDetails.Columns["ApprovedOn5"].Visible = false;
                    dGridDetails.Columns["ApproveMangMnt"].Visible = false;
                    dGridDetails.Columns["ApproveOnMangMnt"].Visible = false;

                    for (int i = 0; i < dGridDetails.Rows.Count; i++)
                    {
                        int Id = Convert.ToInt32(EnquiryContractReview.Rows[i]["ContractReviewId"]);
                        //DataTable table = new DataTable();
                        //Change on 28/08/2019
                        table = table = General.Get_DBRec_Details("select ReviewDescription  from ContractReview where Id=" + dGridDetails.Rows[i].Cells["ContractReviewId"].Value + "");
                        //table = table = General.Get_DBRec_Details("select ReviewDescription as ReviewDescription  from ContractReview where Id=" + dGridDetails.Rows[i].Cells["ContractReviewId"].Value + "");

                        if (table.Rows.Count > 0)
                        {
                            dGridDetails.Rows[i].Cells["ReviewDescription"].Value = table.Rows[0]["ReviewDescription"];
                            //dGridDetails.Rows[i].Cells["RiskRegisterRefHighRisk"].Value = table.Rows[0]["RiskRegisterRefHighRisk"];

                        }

                    }
                }
                table = General.Get_DBRec_Details("select * from salesenquirypocontractreview where PoId = " + Variabl.gPOId + " and ItemId = " + Variabl.gGridRowItemId + "");

                

                if (Convert.ToInt32(table.Rows[0]["ApprovedBy1"]) > 0)
                {
                    txtApprovale1.Text = General.Retrieve_Name("select UserName from user where UserId=" + table.Rows[0]["ApprovedBy1"] + " ");
                    dtpApp1Date.Value = Convert.ToDateTime(table.Rows[0]["ApprovedOn1"].ToString());
                    btnApprove1.Enabled = false;
                }

                if (Convert.ToInt32(table.Rows[0]["ApprovedBy2"]) > 0)
                {
                    txtApprovale2.Text = General.Retrieve_Name("select UserName from user where UserId=" + table.Rows[0]["ApprovedBy2"] + " ");
                    dtpApp2Date.Value = Convert.ToDateTime(table.Rows[0]["ApprovedOn2"].ToString());
                    btnApprove2.Enabled = false;
                }

                if (Convert.ToInt32(table.Rows[0]["ApprovedBy3"]) > 0)
                {
                    txtApprovale3.Text = General.Retrieve_Name("select UserName from user where UserId=" + table.Rows[0]["ApprovedBy3"] + " ");
                    dtpApp3Date.Value = Convert.ToDateTime(table.Rows[0]["ApprovedOn3"].ToString());
                    btnApprove3.Enabled = false;
                }

                if (Convert.ToInt32(table.Rows[0]["ApprovedBy4"]) > 0)
                {
                    txtApprovale4.Text = General.Retrieve_Name("select UserName from user where UserId=" + table.Rows[0]["ApprovedBy4"] + " ");
                    dtpApp4Date.Value = Convert.ToDateTime(table.Rows[0]["ApprovedOn4"].ToString());
                    btnApprove4.Enabled = false;
                }

                if (Convert.ToInt32(table.Rows[0]["ApprovedBy5"]) > 0)
                {
                    txtApprovale5.Text = General.Retrieve_Name("select UserName from user where UserId=" + table.Rows[0]["ApprovedBy5"] + " ");
                    dtpApp5Date.Value = Convert.ToDateTime(table.Rows[0]["ApprovedOn5"].ToString());
                    btnApprove5.Enabled = false;
                }

                if (Convert.ToInt32(table.Rows[0]["ApproveMangMnt"]) > 0)
                {
                    txtManagementApp.Text = General.Retrieve_Name("select UserName from user where UserId=" + table.Rows[0]["ApproveMangMnt"] + " ");
                    dtpMangMntDate.Value = Convert.ToDateTime(table.Rows[0]["ApproveOnMangMnt"].ToString());
                    btnMangmentApp.Enabled = false;
                }
            }
            catch (ArgumentOutOfRangeException ee)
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
                    EnquiryContractReview.Rows[i]["POId"] = Variabl.gPOId;
                    EnquiryContractReview.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    EnquiryContractReview.Rows[i]["ContractReviewId"] = dGridDetails.Rows[i].Cells["ContractReviewId"].Value;
                    EnquiryContractReview.Rows[i]["Accepted"] = dGridDetails.Rows[i].Cells["Accepted"].Value;
                    EnquiryContractReview.Rows[i]["Rejected"] = dGridDetails.Rows[i].Cells["Rejected"].Value;
                    EnquiryContractReview.Rows[i]["NA"] = dGridDetails.Rows[i].Cells["NA"].Value;
                    EnquiryContractReview.Rows[i]["Remarks"] = dGridDetails.Rows[i].Cells["Remarks"].Value;
                    EnquiryContractReview.Rows[i]["HighRisk"] = dGridDetails.Rows[i].Cells["HighRisk"].Value;
                    EnquiryContractReview.Rows[i]["MediumRisk"] = dGridDetails.Rows[i].Cells["MediumRisk"].Value;
                    EnquiryContractReview.Rows[i]["LowRisk"] = dGridDetails.Rows[i].Cells["LowRisk"].Value;
                    EnquiryContractReview.Rows[i]["RiskRegisterRefHighRisk"] = dGridDetails.Rows[i].Cells["RiskRegisterRefHighRisk"].Value;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            funSave();

        }

        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.ColumnIndex == dGridDetails.Columns["Accepted"].Index)
            {
                //var i = dGridDetails.SelectedCells[0].RowIndex;


                if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Accepted"].Value) == false & Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rejected"].Value) == true || Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["NA"].Value) == true)
                {
                    //if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rejected"].Value) == true)
                    //{

                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rejected"].Value = false;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["NA"].Value = false;

                    //}
                }
            }
            if (e.ColumnIndex == dGridDetails.Columns["Rejected"].Index)
            {

                if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rejected"].Value) == false & Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Accepted"].Value) == true || Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["NA"].Value) == true)
                {
                    //if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Accepted"].Value) == true
                    //{
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Accepted"].Value = false;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["NA"].Value = false;
                    //}
                }

            }
            if (e.ColumnIndex == dGridDetails.Columns["NA"].Index)
            {

                if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["NA"].Value) == false & Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Accepted"].Value) == true || Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rejected"].Value) == true)
                {
                    
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Accepted"].Value = false;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rejected"].Value = false;
                   
                }

            }
            if (e.ColumnIndex == dGridDetails.Columns["HighRisk"].Index)
            {
                if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["HighRisk"].Value) == false & Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["MediumRisk"].Value) == true || Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["LowRisk"].Value) == true)
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["MediumRisk"].Value = false;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["LowRisk"].Value = false;
                    
                }
               
            }
            if (e.ColumnIndex == dGridDetails.Columns["MediumRisk"].Index)
            {
                if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["MediumRisk"].Value) == false & Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["HighRisk"].Value) == true || Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["LowRisk"].Value) == true)
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["HighRisk"].Value = false;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["LowRisk"].Value = false;
                }
            }
            if (e.ColumnIndex == dGridDetails.Columns["LowRisk"].Index)
            {
                if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["LowRisk"].Value) == false & Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["HighRisk"].Value) == true || Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["MediumRisk"].Value) == true)
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["HighRisk"].Value = false;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["MediumRisk"].Value = false;
                }
            }
                 
        }


        private void btnApprove1_Click(object sender, EventArgs e)
        {
            if (Check_If_Already_Approved() == true)
            {
                MessageBox.Show(Form.ActiveForm, " Sorry You are already Approved!.... ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
            }
            txtApprovale1.Text = General.Retrieve_Name("select UserName from user where userId=" + Variabl.gUserId + " ");
            dtpApp1Date.Text = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
            btnApprove1.Enabled = false;
            ReviewFunctionButton();     
        }

       

        private void btnApprove2_Click(object sender, EventArgs e)
        {
            if (Check_If_Already_Approved() == true)
            {
                MessageBox.Show(Form.ActiveForm, "Sorry You are already Approved!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
            }
            txtApprovale2.Text = General.Retrieve_Name("select UserName from user where userId=" + Variabl.gUserId + " ");
            dtpApp2Date.Text = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
            btnApprove2.Enabled = false;
            ReviewFunctionButton();
                
        }

        private void btnApprove3_Click(object sender, EventArgs e)
        {
            if (Check_If_Already_Approved() == true)
            {
                MessageBox.Show(Form.ActiveForm, "Sorry You are already Approved!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
            }
            txtApprovale3.Text = General.Retrieve_Name("select UserName from user where userId=" + Variabl.gUserId + " ");
            dtpApp3Date.Text = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
            btnApprove3.Enabled = false;
            ReviewFunctionButton();
           
        }

        private void btnApprove4_Click(object sender, EventArgs e)
        {
            if (Check_If_Already_Approved() == true)
            {
                MessageBox.Show(Form.ActiveForm, "Sorry You are already Approved!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
            }
            txtApprovale4.Text = General.Retrieve_Name("select UserName from user where userId=" + Variabl.gUserId + " ");
            dtpApp4Date.Text = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
            btnApprove4.Enabled = false;
            ReviewFunctionButton();
        }

        private void btnApprove5_Click(object sender, EventArgs e)
        {
            if (Check_If_Already_Approved() == true)
            {
                MessageBox.Show(Form.ActiveForm, "Sorry You are already Approved!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
            }
            txtApprovale5.Text = General.Retrieve_Name("select UserName from user where userId=" + Variabl.gUserId + " ");
            dtpApp5Date.Text = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
            btnApprove5.Enabled = false;
            ReviewFunctionButton();
        }
        private void btnMangmentApp_Click(object sender, EventArgs e)
        {
            if (Check_If_Already_Approved() == true)
            {
                MessageBox.Show(Form.ActiveForm, "Sorry You are already Approved!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
            }
            txtManagementApp.Text = General.Retrieve_Name("select UserName from user where userId=" + Variabl.gUserId + " ");
            dtpMangMntDate.Text = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
            btnMangmentApp.Enabled = false;
            ReviewFunctionButton();
           
        }
        private bool Check_If_Already_Approved()
        {
            
            if (General.Chk_Rec_Exist("Select * from SalesEnquiryPOContractReview Where ApprovedBy1 = " + Variabl.gUserId +" and POId=" + Variabl.gPOId +" and ItemId=" + Variabl.gGridRowItemId) == true)
                return true;
            if (General.Chk_Rec_Exist("Select * from SalesEnquiryPOContractReview Where ApprovedBy2 = " + Variabl.gUserId + " and POId=" + Variabl.gPOId + " and ItemId=" + Variabl.gGridRowItemId) == true)
                return true;
            if (General.Chk_Rec_Exist("Select * from SalesEnquiryPOContractReview Where ApprovedBy3 = " + Variabl.gUserId + " and POId=" + Variabl.gPOId + " and ItemId=" + Variabl.gGridRowItemId) == true)
                return true;
            if (General.Chk_Rec_Exist("Select * from SalesEnquiryPOContractReview Where ApprovedBy4 = " + Variabl.gUserId + " and POId=" + Variabl.gPOId + " and ItemId=" + Variabl.gGridRowItemId) == true)
                return true;
            if (General.Chk_Rec_Exist("Select * from SalesEnquiryPOContractReview Where ApprovedBy5 = " + Variabl.gUserId + " and POId=" + Variabl.gPOId + " and ItemId=" + Variabl.gGridRowItemId) == true)
                return true;
            if (General.Chk_Rec_Exist("Select * from SalesEnquiryPOContractReview Where ApproveMangMnt = " + Variabl.gUserId + " and POId=" + Variabl.gPOId + " and ItemId=" + Variabl.gGridRowItemId) == true)
                return true;

            return false;
        }

        private void dGridDetails_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex == dGridDetails.Columns["Remarks"].Index)
            {
                frmGridRemarks chFrmGridReMarks = new frmGridRemarks();
                var i = dGridDetails.SelectedCells[0].RowIndex;
                var r = dGridDetails.Rows[i];
                var rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, false));

                chFrmGridReMarks.StartPosition = FormStartPosition.Manual;
                chFrmGridReMarks.Location = new Point(rect.X = 600, rect.Bottom);

                if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Remarks"].Value != null)
                {
                    chFrmGridReMarks.Remarks = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Remarks"].Value.ToString();
                }    
                chFrmGridReMarks.ShowDialog(this);
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Remarks"].Value = chFrmGridReMarks.Remarks;
                }

            }
        
            
           
        
            //if (e.ColumnIndex == dGridDetails.Columns["Accepted"].Index)
            //{
            //    //var i = dGridDetails.SelectedCells[0].RowIndex;


            //    if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Accepted"].Value) == true)
            //    {
            //        //if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rejected"].Value) == true)
            //        //{

            //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rejected"].Value = false;


            //        //}
            //    }
            //}
            //if (e.ColumnIndex == dGridDetails.Columns["Rejected"].Index)
            //{

            //    if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rejected"].Value) == true)
            //    {
            //        //if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Accepted"].Value) == true
            //        //{
            //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Accepted"].Value = false;
            //        //}
            //    }

            //}

        

        private void dGridDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {


            ////if ( dGridDetails.Columns["Accepted"].Index != null)
            //{
            //    if (e.RowIndex >= 0 & e.ColumnIndex == dGridDetails.Columns["Accepted"].Index )
            //    {
            //        //var i = dGridDetails.SelectedCells[0].RowIndex;

            //        //string isChecked = dGridDetails.Rows[e.RowIndex].Cells[e.ColumnIndex].ToString() ;
            //        if (Convert.ToBoolean(dGridDetails.Rows[e.RowIndex].Cells["Accepted"].Value) == true)
            //        {
            //            //if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rejected"].Value) == true)
            //            //{

            //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rejected"].Value = false;


            //            //}
            //        }
            //    }
            //}
            ////if (dGridDetails.Rows[e.RowIndex].Cells["Rejected"].Value != null)
            //{

            //    if (e.RowIndex >= 0 && e.ColumnIndex == dGridDetails.Columns["Rejected"].Index)
            //    {

            //        if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rejected"].Value) == true)
            //        {
            //            //if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Accepted"].Value) == true
            //            //{
            //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Accepted"].Value = false;
            //            //}
            //        }

            //    }


            //}

            //      var columnIndex = 0;
            //if (e.ColumnIndex == columnIndex)
            //{
            //   // If the user checked this box, then uncheck all the other rows
            //   var isChecked = (bool)dataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
            //   if (isChecked)
            //   {
            //      foreach (DataGridViewRow row in dataGridView.Rows)
            //      {
            //         if (row.Index != e.RowIndex)
            //         {
            //            row.Cells[columnIndex].Value = !isChecked;
            //         }
            //      }
            //   }
            //}
        }
        public bool isvalid()
        {
            foreach (DataGridViewRow CRRow in dGridDetails.Rows)
            {
               
                if (Convert.ToBoolean(CRRow.Cells["HighRisk"].Value) == true & (CRRow.Cells["RiskRegisterRefHighRisk"].Value == null || CRRow.Cells["RiskRegisterRefHighRisk"].Value.ToString() == ""))
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the Reason for HighRisk - " + (CRRow.Index + 1) + " .....", "eTrans", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    return false;
                }
                if (Convert.ToBoolean(CRRow.Cells["Rejected"].Value) == true & (CRRow.Cells["Remarks"].Value == null || CRRow.Cells["Remarks"].Value.ToString() == ""))
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the Reason for NOT OK - " + (CRRow.Index + 1) + " .....", "eTrans", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    return false;
                }
                if (Convert.ToBoolean(CRRow.Cells["Rejected"].Value) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Sorry Contract Review Failure - " + (CRRow.Index + 1) + " .....", "eTrans", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    return false;
                }
            }
        
        return true;
    }
        
              
         
         
           
             
        
       private void btnPrintCR_Click(object sender, EventArgs e)
        {
            int MaxRows;
            int int_itemid;
            int CurrSheet = 1;
            double calc_no_of_sheets;
            int X;
            int rc;
            int a;
            if (dGridDetails.Rows.Count > 0)
            {
                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\ContractReview.xlsx";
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
                    a = 16;
                   
                    //*******************************to Start Enter The Details Of W r t Item ************************************
                   
                    worksheet.Cells[3, 4] = General.Retrieve_Name("Select PoNo from MfgPO Where PoId=" + Variabl.gPOId) + " / " + General.Retrieve_Date("Select PODate from MfgPO Where PoId=" + Variabl.gPOId);
                    worksheet.Cells[4, 4] = General.Retrieve_Name("Select QuoteNo from MfgPO Where PoId=" + Variabl.gPOId) + " / " + General.Retrieve_Date("Select QuoteDate from MfgPO Where PoId=" + Variabl.gPOId);
                    worksheet.Cells[7, 4] = General.Retrieve_Name("Select PoNo from MfgPO Where PoId=" + Variabl.gPOId) + " / " + General.Retrieve_Date("Select PODate from MfgPO Where PoId=" + Variabl.gPOId);
                    worksheet.Cells[8, 4] = General.Retrieve_Name("Select CustName from customer Where CustId=(Select CustId from MfgPo Where PoId=" + Variabl.gPOId +")");
                    worksheet.Cells[9, 4] = General.Retrieve_Name("Select ItemName from Item Where ItemId = (Select ItemId from mfgposub where ItemId=" + Variabl.gGridRowItemId +")");
                    worksheet.Cells[10, 4] = General.Retrieve_Name("Select ItemCode from Item Where ItemId=(Select ItemId from mfgposub where ItemId=" + Variabl.gGridRowItemId + ")");
                  
                    //************************End of Enter the Detail of W r t Item*************************************************
                   
                    // *****************************To  Start Validate Review Point W r to Item*****************************************
                   
                    rc = 0;

                    for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
                    {
                        if (Convert.ToBoolean(dGridDetails.Rows[X].Cells["Accepted"].Value.ToString()) == true)
                        {
                            worksheet.Cells[rc + a, 5] = dGridDetails.Rows[X].Cells["Accepted"].Value.ToString();
                            worksheet.Cells[rc + a, 5] = "OK";

                        }
                        if (Convert.ToBoolean(dGridDetails.Rows[X].Cells["Rejected"].Value.ToString()) == true)
                        {
                            worksheet.Cells[rc + a, 5] = dGridDetails.Rows[X].Cells["Rejected"].Value.ToString();
                            worksheet.Cells[rc + a, 5] = "NOT OK";
                        }
                        if (Convert.ToBoolean(dGridDetails.Rows[X].Cells["NA"].Value.ToString()) == true)
                        {
                            worksheet.Cells[rc + a, 5] = dGridDetails.Rows[X].Cells["NA"].Value.ToString();
                            worksheet.Cells[rc + a, 5] = "NOT OK";
                        }
                        if (Convert.ToBoolean(dGridDetails.Rows[X].Cells["HighRisk"].Value.ToString()) == true)
                        {
                            worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["HighRisk"].Value.ToString();
                            worksheet.Cells[rc + a, 7] = "P";
                        }
                        if (Convert.ToBoolean(dGridDetails.Rows[X].Cells["MediumRisk"].Value.ToString()) == true)
                        {
                            worksheet.Cells[rc + a, 8] = dGridDetails.Rows[X].Cells["MediumRisk"].Value.ToString();
                            worksheet.Cells[rc + a, 8] = "P";
                        }
                        if (Convert.ToBoolean(dGridDetails.Rows[X].Cells["LowRisk"].Value.ToString()) == true)
                        {
                            worksheet.Cells[rc + a, 9] = dGridDetails.Rows[X].Cells["LowRisk"].Value.ToString();
                            worksheet.Cells[rc + a, 9] = "P";
                        }

                        worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["RiskRegisterRefHighRisk"].Value.ToString();
                        worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["Remarks"].Value.ToString();
                        rc = rc + 1;
                    }

                    //**********************************End of Review Point W r to Item**************************************************

                    //********************************To start Enter the Commercials Details of W r to Item****************************

                    
                    worksheet.Cells[31, 10] = "Price";
                    worksheet.Cells[32, 10] = "Taxes";
                    worksheet.Cells[33, 10] = "LD Clause";
                    worksheet.Cells[34, 10] = "Payment Terms";
                    worksheet.Cells[35, 10] = "Mode of Payment";


                    //********************************End of  Enter the Commercials Details of W r to Item****************************
                   
                    
                    excelWorkbook.Sheets.Select();
                    excelWorkbook.PrintPreview();
                    //worksheet.PrintPreview();
                    excelWorkbook = null;
                    app = null;
                    this.Cursor = Cursors.Default;
                }
                catch(Exception ee)
                {
                    MessageBox.Show(ee.Message);
                }

            }
        }

       
  
    }
}

