
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Globalization;
using Excel = Microsoft.Office.Interop.Excel;
using System.Text;
using System.Windows.Forms;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class frmEnquiryFeasibility : Form
    {
        DataTable EnquiryConsiderationReview = new DataTable();
        int NoOfItems = 0;
        bool new_flag = false;
        public frmEnquiryFeasibility()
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
        public void loadcmbEmpcode()
        {
            General.Load_Combo(cmbApprove1, "select U.UserId,S.EmpCode from staff S,User U where U.EmpId = S.EmpId order by EmpCode");
            General.Load_Combo(cmbApprove2, "select U.UserId,S.EmpCode from staff S,User U where U.EmpId = S.EmpId order by EmpCode");
            General.Load_Combo(cmbApprove3, "select U.UserId,S.EmpCode from staff S,User U where U.EmpId = S.EmpId order by EmpCode");
            General.Load_Combo(cmbApprove4, "select U.UserId,S.EmpCode from staff S,User U where U.EmpId = S.EmpId order by EmpCode");
            General.Load_Combo(cmbApprove5, "select U.UserId,S.EmpCode from staff S,User U where U.EmpId = S.EmpId order by EmpCode");

        }
        public void LoadDefaults()
        {
            for (int i = 0; i < dGridDetails.RowCount; i = i++)
            {
                dGridDetails.Rows[i].Cells["Accepted"].Value = 0;
                dGridDetails.Rows[i].Cells["Rejected"].Value = 0;
                dGridDetails.Rows[i].Cells["NA"].Value = 0;
                dGridDetails.Rows[i].Cells["HighRisk"].Value = 0;
                dGridDetails.Rows[i].Cells["MediumRisk"].Value = 0;
                dGridDetails.Rows[i].Cells["LowRisk"].Value = 0;
                dGridDetails.Rows[i].Cells["MitigationPlanHighRisk"].Value = "";
                dGridDetails.Rows[i].Cells["Remarks"].Value ="";
            }

           
        }

        //public void ReviewButtonFunction()
        //{
        //    string tQuery = "";
        //    tQuery = "select  Id as SlNo,  ReviewDescription  from ContractReview where CompanyId = " + Variabl.gCompanyId + "";
        //    General.Get_DBRec_BindGrid(dGridDetails, tQuery);

        //}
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

        private void SalesEnquiryFeasibility_Load(object sender, EventArgs e)
        {
            if (General.Chk_Rec_Exist("select * from salesenquiryfeasibility where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gGridRowItemId))
            //if (General.Chk_Rec_Exist("select * from SalesEnquiryPOContractReview where POId = " + Variabl.gPOId + " and CompanyId = " + Variabl.gCompanyId + " and MfgORLabPO = " + Variabl.gContractReview + " "))
            {
                loadcmbEmpcode();
                ViewFunction();
                btnAdd.Enabled = true;
                btnAdd.Text = "&Update";
                Approvals.Enabled = true;
            }
            else
            {
                loadcmbEmpcode();
                string tQuery = "";
                tQuery = "select  Id as SlNo, Id as ConsiderationId, ConsiderationDescription as ConsiderationDescription from considerationview where CompanyId = " + Variabl.gCompanyId + "";
                General.Get_DBRec_BindGrid(dGridDetails, tQuery);
                dGridDetails.Columns["ConsiderationId"].Visible = false;
                btnAdd.Text = "&Save";
                //Approvals.Enabled = false;
                //LoadDefaults();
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
                    clsSalesEnquiry dGridContrct = new clsSalesEnquiry();
                    clsVSalesEnquiry objVSalesEnquiry = new clsVSalesEnquiry();
                    if (txtApprovale1.Text.Length > 0)
                    {
                        objVSalesEnquiry.ApprovedBy1 = General.Retrieve_Id("Select UserId from User Where UserName='" + txtApprovale1.Text + "'");
                        objVSalesEnquiry.ApprovedOn1 = dtpApp1Date.Value;
                    }
                    if (txtApprovale2.Text.Length > 0)
                    {
                        objVSalesEnquiry.ApprovedBy2 = General.Retrieve_Id("Select UserId from User Where UserName='" + txtApprovale2.Text + "'");
                        objVSalesEnquiry.ApprovedOn2 = dtpApp2Date.Value;
                    }
                    if (txtApprovale3.Text.Length > 0)
                    {
                        objVSalesEnquiry.ApprovedBy3 = General.Retrieve_Id("Select UserId from User Where UserName='" + txtApprovale3.Text + "'");
                        objVSalesEnquiry.ApprovedOn3 = dtpApp3Date.Value;
                    }
                    if (txtApprovale3.Text.Length > 0)
                    {
                        objVSalesEnquiry.ApprovedBy4 = General.Retrieve_Id("Select UserId from User Where UserName='" + txtApprovale4.Text + "'");
                        objVSalesEnquiry.ApprovedOn4 = dtpApp4Date.Value;
                    }
                    if (txtApprovale4.Text.Length > 0)
                    {
                        objVSalesEnquiry.ApprovedBy5 = General.Retrieve_Id("Select UserId from User Where UserName='" + txtApprovale5.Text + "'");
                        objVSalesEnquiry.ApprovedOn5 = dtpApp5Date.Value;
                    }
                    if (txtManagementApp.Text.Length > 0)
                    {
                        objVSalesEnquiry.ApprovedByMangMnt = General.Retrieve_Id("Select UserId from User Where UserName='" + txtManagementApp.Text + "'");
                        objVSalesEnquiry.ApprovedOnMangMnt = dtpMangMntDate.Value;
                    }
                    //var a = dGridDetails.SelectedCells[0].RowIndex;
                    if (General.Chk_Rec_Exist("select * from salesenquiryfeasibility where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId=" + Variabl.gGridRowItemId) == true)
                    {
                        General.Insert_Update_Delete("Delete from salesenquiryfeasibility where EnquiryId=" + Variabl.gSalesEnquiryId + "  and ItemId = " + Variabl.gGridRowItemId);
                        //dGridContrct.delete_details_ConsiderationId_from_DB(dGridDetails);
                    }
                    for (int i = 0; i < dGridDetails.Rows.Count; i++)
                    {

                        dGridContrct.SaveConsiderationReview(dGridDetails, i + 1, Convert.ToInt32(dGridDetails.Rows[i].Cells["ConsiderationId"].Value), objVSalesEnquiry);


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
                clsSalesEnquiry dGridContrct = new clsSalesEnquiry();
                clsVSalesEnquiry objVSalesEnquiry = new clsVSalesEnquiry();
                DataTable table = new DataTable();
                new_flag = false;
                if ((dGridContrct.CountConsiderationReview()) == true)
                {

                    string tQuery = "";
                    tQuery = "select  EnquiryId,ItemId, SlNo, ConsiderationId, Accepted,Rejected,NA,HighRisk,MediumRisk,LowRisk,MitigationPlanHighRisk,Remarks  from salesenquiryfeasibility where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gGridRowItemId;
                    General.Get_DBRec_BindGrid(dGridDetails, tQuery);
                    dGridDetails.Columns["ConsiderationId"].Visible = false;
                    dGridDetails.Columns["EnquiryId"].Visible = false;
                    dGridDetails.Columns["ItemId"].Visible = false;
                    EnquiryConsiderationReview = dGridContrct.GetGridConsiderationReview(Variabl.gSalesEnquiryId);
                    dGridDetails.DataSource = EnquiryConsiderationReview;
                    dGridDetails.Columns["CompanyId"].Visible = false;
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
                        int Id = Convert.ToInt32(EnquiryConsiderationReview.Rows[i]["ConsiderationId"]);
                        // DataTable table = new DataTable();
                        table = table = General.Get_DBRec_Details("select ConsiderationDescription  from considerationview where Id=" + dGridDetails.Rows[i].Cells["ConsiderationId"].Value + "");

                        if (table.Rows.Count > 0)
                        {
                            table = table = General.Get_DBRec_Details("select ConsiderationDescription  from considerationview where Id=" + dGridDetails.Rows[i].Cells["ConsiderationId"].Value + "");

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ConsiderationDescription"].Value = table.Rows[0]["ConsiderationDescription"];

                            }

                        }
                    }

                    table = General.Get_DBRec_Details("select * from salesenquiryfeasibility where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gGridRowItemId + "");

                    //if (Convert.ToInt16(table.Rows[0]["ApprovedBy1"].ToString()) > 0)
                    //{
                    //    objVSalesEnquiry.ApprovedBy1 = Convert.ToInt16(table.Rows[0]["ApprovedBy1"].ToString());
                    //    objVSalesEnquiry.ApprovedOn1 = Convert.ToDateTime(table.Rows[0]["ApprovedOn1"].ToString());
                    //}
                    //if (Convert.ToInt16(table.Rows[0]["ApprovedBy2"].ToString()) > 0)
                    //{
                    //    objVSalesEnquiry.ApprovedBy2 = Convert.ToInt16(table.Rows[0]["ApprovedBy2"].ToString());
                    //    objVSalesEnquiry.ApprovedOn2 = Convert.ToDateTime(table.Rows[0]["ApprovedOn1"].ToString());
                    //}
                    //if (Convert.ToInt16(table.Rows[0]["ApprovedBy3"].ToString()) > 0)
                    //{
                    //    objVSalesEnquiry.ApprovedBy3 = Convert.ToInt16(table.Rows[0]["ApprovedBy3"].ToString());
                    //    objVSalesEnquiry.ApprovedOn3 = Convert.ToDateTime(table.Rows[0]["ApprovedOn3"].ToString());
                    //}
                    //if (Convert.ToInt16(table.Rows[0]["ApprovedBy4"].ToString()) > 0)
                    //{
                    //    objVSalesEnquiry.ApprovedBy4 = Convert.ToInt16(table.Rows[0]["ApprovedBy4"].ToString());
                    //    objVSalesEnquiry.ApprovedOn4 = Convert.ToDateTime(table.Rows[0]["ApprovedOn4"].ToString());
                    //}
                    //if (Convert.ToInt16(table.Rows[0]["ApprovedBy5"].ToString()) > 0)
                    //{
                    //    objVSalesEnquiry.ApprovedBy5 = Convert.ToInt16(table.Rows[0]["ApprovedBy5"].ToString());
                    //    objVSalesEnquiry.ApprovedOn5 = Convert.ToDateTime(table.Rows[0]["ApprovedOn5"].ToString());
                    //}
                    //if (Convert.ToInt16(table.Rows[0]["ApprovedBy5"].ToString()) > 0)
                    //{
                    //    objVSalesEnquiry.ApprovedByMangMnt = Convert.ToInt16(table.Rows[0]["ApproveMangMnt"].ToString());
                    //    objVSalesEnquiry.ApprovedOnMangMnt = Convert.ToDateTime(table.Rows[0]["ApproveOnMangMnt"].ToString());
                    //}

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
                    EnquiryConsiderationReview.Rows[i]["EnquiryId"] = Variabl.gSalesEnquiryId;
                    EnquiryConsiderationReview.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    EnquiryConsiderationReview.Rows[i]["ConsiderationId"] = dGridDetails.Rows[i].Cells["ConsiderationId"].Value;
                    EnquiryConsiderationReview.Rows[i]["Accepted"] = dGridDetails.Rows[i].Cells["Accepted"].Value;
                    EnquiryConsiderationReview.Rows[i]["Rejected"] = dGridDetails.Rows[i].Cells["Rejected"].Value;
                    EnquiryConsiderationReview.Rows[i]["NA"] = dGridDetails.Rows[i].Cells["NA"].Value;
                    EnquiryConsiderationReview.Rows[i]["HighRisk"] = dGridDetails.Rows[i].Cells["HighRisk"].Value;
                    EnquiryConsiderationReview.Rows[i]["MediumRisk"] = dGridDetails.Rows[i].Cells["MediumRisk"].Value;
                    EnquiryConsiderationReview.Rows[i]["LowRisk"] = dGridDetails.Rows[i].Cells["LowRisk"].Value;
                    EnquiryConsiderationReview.Rows[i]["MitigationPlanHighRisk"] = dGridDetails.Rows[i].Cells["MitigationPlanHighRisk"].Value;
                    EnquiryConsiderationReview.Rows[i]["Remarks"] = dGridDetails.Rows[i].Cells["Remarks"].Value;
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
                    //if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Accepted"].Value) == true
                    //{
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Accepted"].Value = false;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rejected"].Value = false;
                    //}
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
        public bool isvalid()
        {
            foreach (DataGridViewRow CRRow in dGridDetails.Rows)
            {
                

                if (Convert.ToBoolean(CRRow.Cells["HighRisk"].Value) == true & (CRRow.Cells["MitigationPlanHighRisk"].Value == null || CRRow.Cells["MitigationPlanHighRisk"].Value.ToString() == ""))
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the MitigationPlan for HighRisk - " + (CRRow.Index + 1) + " .....", "eTrans", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    return false;
                }
                if (Convert.ToBoolean(CRRow.Cells["Rejected"].Value) == true & (CRRow.Cells["Remarks"].Value == null || CRRow.Cells["Remarks"].Value.ToString() == ""))
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the Reason for NOT OK - " + (CRRow.Index + 1) + " .....", "eTrans", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    return false;
                }
            }

            return true;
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
                chFrmGridReMarks.Location = new Point(rect.X = 900, rect.Bottom);
                if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Remarks"].Value != null)
                {
                    chFrmGridReMarks.Remarks = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Remarks"].Value.ToString();
                }
                chFrmGridReMarks.ShowDialog(this);
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Remarks"].Value = chFrmGridReMarks.Remarks;
                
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

        }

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
            if (txtApprovale1.Text != "")
            {
                if (General.Chk_Rec_Exist("Select * from salesenquiryfeasibility Where ApprovedBy1 = (Select UserId from User Where UserName='" + txtApprovale1.Text + "') and EnquiryId=" + Variabl.gSalesEnquiryId + " and ItemId=" + Variabl.gGridRowItemId) == true)
                    return true;
            }
            if (txtApprovale2.Text != "")
            {
                if (General.Chk_Rec_Exist("Select * from salesenquiryfeasibility Where ApprovedBy2 = (Select UserId from User Where UserName='" + txtApprovale2.Text + "') and EnquiryId=" + Variabl.gSalesEnquiryId + " and ItemId=" + Variabl.gGridRowItemId) == true)
                    return true;
            }
            if (txtApprovale3.Text != "")
            {
                if (General.Chk_Rec_Exist("Select * from salesenquiryfeasibility Where ApprovedBy3 = (Select UserId from User Where UserName='" + txtApprovale3.Text + "') and EnquiryId=" + Variabl.gSalesEnquiryId + " and ItemId=" + Variabl.gGridRowItemId) == true)
                    return true;
            }
            if (txtApprovale4.Text != "")
            {
                if (General.Chk_Rec_Exist("Select * from salesenquiryfeasibility Where ApprovedBy4 = (Select UserId from User Where UserName='" + txtApprovale4.Text + "') and EnquiryId=" + Variabl.gSalesEnquiryId + " and ItemId=" + Variabl.gGridRowItemId) == true)
                    return true;
            }
            if (txtApprovale5.Text != "")
            {
                if (General.Chk_Rec_Exist("Select * from salesenquiryfeasibility Where ApprovedBy5 = (Select UserId from User Where UserName='" + txtApprovale5.Text + "') and EnquiryId=" + Variabl.gSalesEnquiryId + " and ItemId=" + Variabl.gGridRowItemId) == true)
                    return true;
            }
            if (txtManagementApp.Text != "")
            {
                if (General.Chk_Rec_Exist("Select * from salesenquiryfeasibility Where ApproveMangMnt = " + Variabl.gUserId + " and EnquiryId=" + Variabl.gSalesEnquiryId + " and ItemId=" + Variabl.gGridRowItemId) == true)
                    return true;
            }

            return false;
        }
        private void btnPrintTaxInv_Click(object sender, EventArgs e)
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
                Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\FeasibilityStudy.xlsx";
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
                    a = 12;
                    //MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='mfgpo'");

                    worksheet.Cells[3, 4] = General.Retrieve_Name("Select CustName from customer Where custId = (Select CustId from EnquirySales Where EnquiryId=" + Variabl.gSalesEnquiryId + ")");
                    //worksheet.Cells[3, 4] = General.Retrieve_Name("Select CustName from Customer,EnquirySales Where Cutomer.CustId = EnquirySales.CustId and EnquirySales.EnquiryId = =" + Variabl.gSalesEnquiryId + ")");
                    worksheet.Cells[3, 13] = General.Retrieve_Date("Select EnquiryDate from EnquirySales Where EnquiryId=" + Variabl.gSalesEnquiryId);
                    worksheet.Cells[4, 4] = General.Retrieve_Name("Select EnquiryNo from EnquirySales Where EnquiryId=" +Variabl.gSalesEnquiryId) ;
                    worksheet.Cells[4, 13] = General.Retrieve_Date("Select EnquiryDate from EnquirySales Where EnquiryId=" + Variabl.gSalesEnquiryId);



                   
                    rc = 0;
 
                    for (X = 0; X <= dGridDetails.Rows.Count-1; X++)
                        {
                            if (Convert.ToBoolean(dGridDetails.Rows[X].Cells["Accepted"].Value.ToString()) == true)
                            {
                                worksheet.Cells[rc + a, 8] = dGridDetails.Rows[X].Cells["Accepted"].Value.ToString();
                                worksheet.Cells[rc + a, 8] = "Yes";
                               
                            }
                             if (Convert.ToBoolean(dGridDetails.Rows[X].Cells["Rejected"].Value.ToString()) == true)
                            {
                                worksheet.Cells[rc + a, 8] = dGridDetails.Rows[X].Cells["Rejected"].Value.ToString();
                                worksheet.Cells[rc + a, 8] = "No";
                            }
                             if (Convert.ToBoolean(dGridDetails.Rows[X].Cells["NA"].Value.ToString()) == true)
                            {
                               worksheet.Cells[rc + a, 8] = dGridDetails.Rows[X].Cells["NA"].Value.ToString();
                               worksheet.Cells[rc + a, 8] = "No";
                            }
                            if (Convert.ToBoolean(dGridDetails.Rows[X].Cells["HighRisk"].Value.ToString()) == true)
                            {
                                worksheet.Cells[rc + a, 9] = dGridDetails.Rows[X].Cells["HighRisk"].Value.ToString();
                                worksheet.Cells[rc + a, 9] = "P";
                            }
                            if (Convert.ToBoolean(dGridDetails.Rows[X].Cells["MediumRisk"].Value.ToString()) == true)
                            {
                                worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["MediumRisk"].Value.ToString();
                                worksheet.Cells[rc + a, 10] = "P";
                            }
                            if (Convert.ToBoolean(dGridDetails.Rows[X].Cells["LowRisk"].Value.ToString()) == true)
                            {
                                worksheet.Cells[rc + a, 11] = dGridDetails.Rows[X].Cells["LowRisk"].Value.ToString();
                                worksheet.Cells[rc + a, 11] = "P";
                            }

                            worksheet.Cells[rc + a, 13] = dGridDetails.Rows[X].Cells["MitigationPlanHighRisk"].Value.ToString();
                            worksheet.Cells[rc + a, 14] = dGridDetails.Rows[X].Cells["Remarks"].Value.ToString();
                            rc = rc + 1;
                         }
                    //worksheet.Cells[32, 10] = General.Retrieve_Name("Select EnquiryNo from EnquirySales Where EnquiryId=" + Variabl.gSalesEnquiryId) + " / " + General.Retrieve_Date("Select EnquiryDate from EnquirySales Where EnquiryId=" + Variabl.gSalesEnquiryId);
                        }
                    
                catch(Exception ee)
                {
                    MessageBox.Show(ee.Message);
                }

            }
        }

        private void cmbApprove1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Check_If_Already_Approved() == true)
            {
                MessageBox.Show(Form.ActiveForm, " Sorry You are already Approved!.... ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
            }
            txtApprovale1.Text = General.Retrieve_Name("select UserName from user where userId=" + cmbApprove1.SelectedValue + " ");
            dtpApp1Date.Text = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
            btnApprove1.Enabled = false;
            //ReviewFunctionButton();
        }

        private void cmbApprove2_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Check_If_Already_Approved() == true)
            {
                MessageBox.Show(Form.ActiveForm, " Sorry You are already Approved!.... ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
            }
            txtApprovale2.Text = General.Retrieve_Name("select UserName from user where userId=" + cmbApprove2.SelectedValue + " ");
            dtpApp2Date.Text = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
            btnApprove1.Enabled = false;
            //ReviewFunctionButton();
        }

        private void cmbApprove3_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Check_If_Already_Approved() == true)
            {
                MessageBox.Show(Form.ActiveForm, " Sorry You are already Approved!.... ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
            }
            txtApprovale3.Text = General.Retrieve_Name("select UserName from user where userId=" + cmbApprove3.SelectedValue + " ");
            dtpApp3Date.Text = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
            btnApprove1.Enabled = false;
            //ReviewFunctionButton();

        }

        private void cmbApprove4_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Check_If_Already_Approved() == true)
            {
                MessageBox.Show(Form.ActiveForm, " Sorry You are already Approved!.... ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
            }
            txtApprovale4.Text = General.Retrieve_Name("select UserName from user where userId=" + cmbApprove4.SelectedValue + " ");
            dtpApp4Date.Text = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
            btnApprove1.Enabled = false;
            //ReviewFunctionButton();
        }

        private void cmbApprove5_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Check_If_Already_Approved() == true)
            {
                MessageBox.Show(Form.ActiveForm, " Sorry You are already Approved!.... ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
            }
            txtApprovale5.Text = General.Retrieve_Name("select UserName from user where userId=" + cmbApprove5.SelectedValue + " ");
            dtpApp5Date.Text = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
            btnApprove1.Enabled = false;
            //ReviewFunctionButton();
        }
    }
}
          
    

