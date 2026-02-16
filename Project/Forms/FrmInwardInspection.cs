using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
//using System.Windows.Forms.ToolTip;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using Excel = Microsoft.Office.Interop.Excel;
using MySql.Data.MySqlClient;


namespace eTrans.Forms
{
    public partial class frmInwardInspection : Form
    {

        DataTable InspectionGridDetails = new DataTable();
        frmIIPGridDetails chfrmInspectionGridDetails = new frmIIPGridDetails();
        //frmQuotationDetails chfrmQuotationDetails = new frmQuotationDetails();

        bool DeleteRow_flag = false;
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        string tmp;
        bool new_flag = false;


        public frmInwardInspection()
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
                    btnPrint.Enabled = false;
                    groupBox1.Enabled = false;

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
                    btnPrint.Enabled = false;
                    groupBox1.Enabled = true;
                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    btnPrint.Enabled = true;
                    groupBox1.Enabled = false;

                    break;

                case 3: //Edit
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Update";
                    }

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    btnPrint.Enabled = false;
                    groupBox1.Enabled = true;
                    lblApprovalRequest.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    btnPrint.Enabled = true;
                    groupBox1.Enabled = false;
                    lblApprovalRequest.Enabled = false;

                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";
                        btnPrint.Enabled = true;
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
                    btnPrint.Enabled = false;
                    groupBox1.Enabled = false;

                    break;
            }
        }


        public void setKeys_ready(int User_Value)
        {
            switch (User_Value)
            {
                case 12: //Read & Write & Modify & Delete i.e., All Rights
                    btnAdd.Enabled = true;
                    btnDelete.Enabled = true;
                    btnView.Enabled = true;
                    btnEdit.Enabled = true;
                    btnReset.Enabled = true;
                    break;
                case 7: //Read & Write & Modify
                    btnAdd.Enabled = true;
                    btnView.Enabled = true;
                    btnEdit.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    break;
                case 4:  // Read & Modify &  Delete
                    btnAdd.Enabled = false;
                    btnView.Enabled = true;
                    btnEdit.Enabled = true;
                    btnDelete.Enabled = true;
                    btnReset.Enabled = true;
                    break;
                case 3: //Read & Write
                    btnAdd.Enabled = true;
                    btnView.Enabled = true;
                    btnEdit.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    btnQuit.Enabled = true;
                    break;
                case 1://Read Only printing Not Allowed
                case 0:
                    btnAdd.Enabled = false;
                    btnView.Enabled = true;
                    btnEdit.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    btnQuit.Enabled = true;
                    break;
            }
        }

        private void FrmInwardInspection_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuInwardInspection from UserRights Where UserId=" + Variabl.gUserId + "");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmInwardInspection'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            new_flag = false;
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                InspectionGridDetails = General.Clear_Grid("InwardInspectionSub", "Id ");

                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = InspectionGridDetails;

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            General.Load_Combo(cmbInspectedBy, "Select UserId,UserName from user Order by UserName");
            //General.Load_Combo(cmbParty, "Select * from customer where CustId="+ Variabl.gCustId +" ");
            //General.Load_Combo(cmbCategory, "Select CategoryCode,CategoryName from Category Order by CategoryName");
            rdbIndividual.Checked = true;
            cmbInspectedBy.SelectedValue = Variabl.gUserId;

        }



        private void btnAdd_Click(object sender, EventArgs e)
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
            //Add on 29/08/2019 by tts
            //txtInspectionNo.Text = General.Get_New_Id("InwardInspection", "InsNo");
            txtInspectionId.Text = General.Get_New_Id("InwardInspection", "Id");
            txtInspectionNo.Text = (Convert.ToInt32(General.Retrieve_Name("Select InsNo from InwardInspection where Id = (Select max(Id) from InwardInspection  )  ")) + 1).ToString();
            if (General.Retrieve_Id("select Id from InwardInspection where InsDate between '" + General.get_FinYear(dtpInspectionDate.Value) + "/4/1' and '" + (General.get_FinYear(dtpInspectionDate.Value) + 1) + "/3/31 23:59'").ToString() == "0")
            {
                txtInspectionNo.Text = "1";
            }
            else
            {
                txtInspectionNo.Text = (Convert.ToInt32(General.Retrieve_Name("select InsNo from InwardInspection where Id = (select max(Id) from InwardInspection where InsDate between '" + General.get_FinYear(dtpInspectionDate.Value) + "/1/4' and '" + (General.get_FinYear(dtpInspectionDate.Value) + 1) + "/3/31 23:59')")) + 1).ToString();
            }

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            cmbSource.Focus();
            
        }

        private void funSave()
        {
            try
            {
                if(chkAcceptQty.Checked==false)
                    Calculate_AcceptedQty();
                if (PageValid() == true)
                {
                    if (check_For_Duplication() == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "A Record with same Inspection No. already exist...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        cmbParty.Focus();
                    }

                    clsInwardInspection objInspection = new clsInwardInspection();
                    clsVInwardInspection objVInspection = new clsVInwardInspection();
                    objVInspection.Id = Convert.ToInt32(txtInspectionId.Text.Trim());
                    objVInspection.InsNo =txtInspectionNo.Text;
                    objVInspection.InsDate = dtpInspectionDate.Value;
                    if (cmbSource.SelectedIndex == 0)
                        objVInspection.DcType = 1;
                    else if (cmbSource.SelectedIndex == 1)
                        objVInspection.DcType = 2;
                    else if (cmbSource.SelectedIndex == 2)
                        objVInspection.DcType = 3;
                    objVInspection.CustId = Convert.ToInt32(cmbParty.SelectedValue);
                    objVInspection.DcNo = cmbGRNNo.Text;
                    objVInspection.DcDate = dtpGRNDate.Value;
                    objVInspection.ItemId = Convert.ToInt32(cmbPartNo.SelectedValue);
                    objVInspection.Qty = Convert.ToDouble(txtGRNQty.Text);
                    objVInspection.InsBy = Convert.ToInt32(cmbInspectedBy.SelectedValue);
                    objVInspection.Remarks = txtRemarks.Text;
                    objVInspection.Note = txtNote.Text;
                    objVInspection.AcceptedQty = Convert.ToDouble(txtAcceptedQty.Text);
                    objVInspection.RejectedQty = Convert.ToDouble(txtRejectedQty.Text);
                    objVInspection.RangeFrom = Convert.ToInt32(txtRangeFrom.Text);
                    objVInspection.RangeTo = Convert.ToInt32(txtRangeTo.Text);
                    objVInspection.BatchNo = cmbBatchNo.Text.ToString();

                    if (cmbRMShape.SelectedIndex > -1)
                        objVInspection.RMShapeSlNo = Convert.ToInt32(cmbRMShape.SelectedValue);
                    else
                        objVInspection.RMShapeSlNo = 0;

                    objVInspection.CustWoRo = CmbCustWoro.Text.ToString();

                    objVInspection.ReWorkQty = Convert.ToDouble(txtReWork.Text);
                    if (objVInspection.DcType == 1)
                        objVInspection.SCNId = Convert.ToInt32(General.Get_New_Id("Purchase", "SCNPurchaseId"));
                    else if(objVInspection.DcType == 2)
                        objVInspection.SCNId = Convert.ToInt32(General.Get_New_Id("DCIncoming", "SCNLabId"));

                    if (rdbIndividual.Checked == true)
                        objVInspection.InspectionType = 1;
                    else if (rdbRandom.Checked == true)
                        objVInspection.InspectionType = 2;
                    else if (rdbBatch.Checked == true)
                        objVInspection.InspectionType = 3;

                    if (chkAcceptQty.Checked == true)
                        objVInspection.AcceptQty = 1;
                    else
                        objVInspection.AcceptQty = 0;
                    


                    objVInspection.CompanyId = Variabl.gCompanyId;
                    objVInspection.CreatedBy = Variabl.gUserId;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {

                        int CategoryCode = 0;
                        CategoryCode = General.Retrieve_Id("Select CategoryCode from Item where ItemId = " + cmbPartNo.SelectedValue);
                        if (txtCategory.Text == "COMPONENT" | txtCategory.Text == "RAW MATERIAL")
                        {
                            dGridDetails.Columns.Remove("Summary");
                            //dGridDetails.Columns.Remove("InstrumentSlNo");
                            //dGridDetails.Columns.Remove("InstrumentType");
                        }
                        DataTable inward = General.Grid_to_Table(dGridDetails);
                        objVInspection.Id = Convert.ToInt32(txtInspectionId.Text.Trim());
                        txtInspectionId.Text = objVInspection.Id.ToString();
                        //getGvDetailsIntoTable();
                        NoOfItems = dGridDetails.Rows.Count;

                        if (objInspection.SaveInspection(objVInspection,new_flag) == true)
                        {
                            objInspection.SaveGridInspection(dGridDetails, txtInspectionId.Text.Trim(), objVInspection,new_flag,Convert.ToInt32(cmbGRNNo.SelectedValue));
                            //General.Insert_Update_Delete("Update EnquirySalesSub set QuotationCreated = 1 where EnquiryId = " + objVQuotation.EnqNo + "");
                            new_flag = false;
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                            ClearFields();
                            //gridvarifecation();

                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            //gridvarifecation();
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public void Calculate__NewAcceptedQty()
        {
            int AccQty = 0;

            int StartingSlNo, EndingSlNo;
            StartingSlNo = Convert.ToInt32(txtRangeFrom.Text);
            EndingSlNo = Convert.ToInt32(txtRangeTo.Text);



            for (int a = StartingSlNo; a <= EndingSlNo; a++)
            {
                string minval = "MinVal" + a.ToString();
                string maxval = "MaxVal" + a.ToString();

                bool ItemAccepted = true;

                for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                {
                    if (dGridDetails.Rows[i].Cells[minval].Style.BackColor == Color.IndianRed || dGridDetails.Rows[i].Cells[maxval].Style.BackColor == Color.IndianRed)
                    {
                        ItemAccepted = false;
                        break;

                    }

                }
                if (ItemAccepted == true)
                {
                    AccQty = AccQty + 1;
                }
                   



            }


            txtAcceptedQty.Text = AccQty.ToString();
            if (rdbBatch.Checked == true)
            {
                if (AccQty  > 0)
                {
                    txtAcceptedQty.Text = txtGRNQty.Text;
                    txtReWork.Text = 0.ToString();


                }
                else
                {
                    txtRejectedQty.Text = txtGRNQty.Text;
                    txtAcceptedQty.Text = 0.ToString();
                    txtReWork.Text = 0.ToString();

                }
            }


            if (rdbIndividual.Checked == true || rdbRandom.Checked == true)
            {
                if (General.Val(txtAcceptedQty.Text) == 0)
                {


                    txtRejectedQty.Text = (General.Val(txtGRNQty.Text) - General.Val(txtAcceptedQty.Text)).ToString();
                }
            }




        }



        public void Calculate_AcceptedQty()
        {
            //Jagannath 27/11/2020  To get Accepted Qty automatically 
            int AccQty = 0;
            if (txtCategory.Text == "COMPONENT" | txtCategory.Text == "RAW MATERIAL")
            {
                //for (int j = 12; j <= dGridDetails.Columns.Count - 1; j++)
                //{
                //    //int StartingSlNo, EndingSlNo;
                //    //StartingSlNo = Convert.ToInt32(txtRangeFrom.Text);
                //    //EndingSlNo = Convert.ToInt32(txtRangeTo.Text);
                //    //for (int a = StartingSlNo; a <= EndingSlNo; a++)
                //    ////{
                //    //    string minval = "MinVal" + a.ToString();
                //    //    string maxval = "MaxVal" + a.ToString();



                //        //if (dGridDetails.Columns[j].Name != minval & dGridDetails.Columns[j].Name != maxval)
                //        //{




                //            bool ItemAccepted = true;
                //            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                //            {
                //                if (i == 0 & dGridDetails.Rows[i].Cells[j].Value.ToString() == "REJECTED")
                //                {
                //                    ItemAccepted = false;
                //                    break;
                //                }
                //                else if (dGridDetails.Rows[i].Cells[j].Style.BackColor == Color.IndianRed)
                //                {
                //                    ItemAccepted = false;
                //                    break;
                //                }
                //            }
                //            if (ItemAccepted == true)
                //                AccQty = AccQty + 1;
                //        //}
                //    //}
                //}
                //txtAcceptedQty.Text = AccQty.ToString();
                //Calculate__NewAcceptedQty();
                Calculate__NewAcceptedQty();
            }
            else  //for other categories
            {
               // if (rdbBatch.Checked == false)
                {
                    DataTable reftable = General.Grid_to_Table(dGridDetails);
                    for (int j = 12; j <= dGridDetails.Columns.Count - 1; j++)
                    {
                        bool ItemAccepted = true;
                        for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                        {
                            if (dGridDetails.Rows[i].Cells[j].Value.ToString() == "REJECTED")
                            {
                                ItemAccepted = false;
                                break;
                            }
                        }
                        if (ItemAccepted == true)
                            AccQty = AccQty + 1;
                    }
                    txtAcceptedQty.Text = AccQty.ToString();
                    if (rdbBatch.Checked == true)
                    {
                        if (AccQty > 0)
                        {
                            txtAcceptedQty.Text = txtGRNQty.Text;
                            txtReWork.Text = 0.ToString();
                        }
                        else
                        {
                            txtRejectedQty.Text = txtGRNQty.Text;
                            txtAcceptedQty.Text = 0.ToString();
                            txtReWork.Text = 0.ToString();

                        }
                    }


                    if (rdbIndividual.Checked == true || rdbRandom.Checked == true)
                    {
                        if (General.Val(txtAcceptedQty.Text) == 0)
                        {
                            txtRejectedQty.Text = (General.Val(txtGRNQty.Text) - General.Val(txtAcceptedQty.Text)).ToString();
                        }
                    }

                }
            }
            //End of Jagannath 27/11/2020  To get Accepted Qty automatically 
        }

        public void getGvDetailsIntoTable()
        {
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    InspectionGridDetails.Rows[i]["Id"] = txtInspectionId.Text.Trim().ToString();
                    InspectionGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    //InspectionGridDetails.Rows[i]["Material"] = dGridDetails.Rows[i].Cells["Material"].Value;
                    InspectionGridDetails.Rows[i]["Characteristics"] = dGridDetails.Rows[i].Cells["Characteristics"].Value;
                    InspectionGridDetails.Rows[i]["RequiredParameters"] = dGridDetails.Rows[i].Cells["RequiredParameters"].Value;
                    ////InspectionGridDetails.Rows[i]["InstrumentUsed"] = dGridDetails.Rows[i].Cells["InstrumentUsed"].Value;
                    //InspectionGridDetails.Rows[i]["InstrumentSlNo"] = dGridDetails.Rows[i].Cells["InstrumentSlNo"].Value;
                    InspectionGridDetails.Rows[i]["HighTolerance"] = dGridDetails.Rows[i].Cells["HighTolerance"].Value;
                    InspectionGridDetails.Rows[i]["LowTolerance"] = dGridDetails.Rows[i].Cells["LowTolerance"].Value;
                    //InspectionGridDetails.Rows[i]["ObservedVal1"] = dGridDetails.Rows[i].Cells["ObservedVal1"].Value;
                    //InspectionGridDetails.Rows[i]["ObservedVal2"] = dGridDetails.Rows[i].Cells["ObservedVal2"].Value;
                    //InspectionGridDetails.Rows[i]["ObservedVal3"] = dGridDetails.Rows[i].Cells["ObservedVal3"].Value;
                    //InspectionGridDetails.Rows[i]["ObservedVal4"] = dGridDetails.Rows[i].Cells["ObservedVal4"].Value;
                    //InspectionGridDetails.Rows[i]["ObservedVal5"] = dGridDetails.Rows[i].Cells["ObservedVal5"].Value;
                    //InspectionGridDetails.Rows[i]["ObservedVal6"] = dGridDetails.Rows[i].Cells["ObservedVal6"].Value;
                    //InspectionGridDetails.Rows[i]["ObservedVal7"] = dGridDetails.Rows[i].Cells["ObservedVal7"].Value;
                    //InspectionGridDetails.Rows[i]["ObservedVal8"] = dGridDetails.Rows[i].Cells["ObservedVal8"].Value;
                    //InspectionGridDetails.Rows[i]["ObservedVal9"] = dGridDetails.Rows[i].Cells["ObservedVal9"].Value;
                    //InspectionGridDetails.Rows[i]["ObservedVal10"] = dGridDetails.Rows[i].Cells["ObservedVal10"].Value;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        public bool PageValid()
        {
            if (txtGRNQty.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Inward Qty can not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtGRNQty.Focus();
                return false;
            }
            if (cmbBatchNo.Text == "" && (General.Retrieve_Id(" select CategoryCode from category where CategoryName Like '%RAW MATERIAL%'") == General.Retrieve_Id(" select CategoryCode from  item where ItemId = " + cmbPartNo.SelectedValue + " ")))
            {
                MessageBox.Show(Form.ActiveForm, "BatchNo can not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbBatchNo.Focus();
                return false;
            }
            else if (General.Val(txtGRNQty.Text)>General.Val(txtAcceptedQty.Text) & txtRemarks.Text=="")
            {
                MessageBox.Show(Form.ActiveForm, "Plase enter remarks for rejected items!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtRemarks.Focus();
                return false;
            }
            else if (rdbIndividual.Checked==true & ((General.Val(txtAcceptedQty.Text) + General.Val(txtRejectedQty.Text) + General.Val(txtReWork.Text)) != General.Val(txtGRNQty.Text)))
            {
                MessageBox.Show(Form.ActiveForm, "Sum of 'Accepted Qty' and 'Rejected Qty' must be equal to 'Inward Qty'", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtAcceptedQty.Focus();
                return false;
            }
            else if (Convert.ToInt32(cmbInspectedBy.SelectedValue) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Inspected By!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbInspectedBy.Focus();
                return false;
            }
            else if (rdbIndividual.Checked==false & rdbRandom.Checked==false & rdbBatch.Checked==false)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Inspection Type!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                grpInspectionType.Focus();
                return false;
            }
            else if (General.Val(txtRangeFrom.Text) == 0 & General.Val(txtRangeTo.Text) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please enter the values in RangeFrom and RangTo", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbInspectedBy.Focus();
                return false;
            }




            //else if (dGridDetails.RowCount == 0)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please! Select the Items.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            //    return false;
            //}
            //else if (Get_Valid_For_Grid() == false)
            //{
            //    return false;
            //}
            else
            {
                return true;
            }
        }


        private bool Get_Valid_For_Grid()
        {
            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            {
                for (int j = 12; j <= dGridDetails.Columns.Count - 1; j++)
                {
                    if (dGridDetails.Rows[i].Cells[j].Value == null || dGridDetails.Rows[i].Cells[j].Value.ToString() == "")
                    {
                        MessageBox.Show(Form.ActiveForm, "Please enter value in Row " + Convert.ToInt32(i + 1) + " for " + dGridDetails.Columns[j].Name, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        return false;
                    }
                }
            }
            return true;
        }


        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            //if (cmbParty.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "Customer Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    cmbParty.Focus();
            //}
            //else
            //{

            //    if (CheckblankRow() == false)
            //    {
            //        DataRow dRow;
            //        dRow = QuotGridDetails.NewRow();

            //        dRow["QuoteId"] = txtInspectionId.Text.Trim();
            //        dRow["ItemId"] = 0;
            //        //dRow["ItemCode"] = "";
            //        dRow["MOQ"] = 0;
            //        dRow["UOM"] = "";
            //        dRow["Rate"] = 0;
            //        dRow["Discount"] = 0;

            //        QuotGridDetails.Rows.Add(dRow);
            //        dGridDetails.DataSource = QuotGridDetails;

            //        dGridAddSlno();
            //    }
            //}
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

        private void Disp_Summary_For_All_Rows()
        {
            for (int i=0;i<=dGridDetails.Rows.Count-1;i++)
            {
                for (int j = 12; j <= dGridDetails.Columns.Count - 2; j++)
                {
                    if ( dGridDetails.Rows[i].Cells[j].Value != null)
                    {
                        if (dGridDetails.Rows[i].Cells[j].Style.BackColor == Color.IndianRed)
                        {
                            dGridDetails.Rows[i].Cells["Summary"].Value = "Rejected";
                            dGridDetails.Rows[i].Cells["Summary"].Style.BackColor = Color.IndianRed;
                            break;
                        }
                        else
                        {
                            dGridDetails.Rows[i].Cells["Summary"].Value = "ACCEPTED";
                            dGridDetails.Rows[i].Cells["Summary"].Style.BackColor = Color.White;


                        }
                    }

                }
            }
        }

        private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (e.KeyChar == 13)
            //{
            //    if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["Discount"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value) != 0)
            //    {
            //        btnAddRecord_Click(sender, e);
            //    }
            //}


        }





        private void lstItemCode_Click(object sender, EventArgs e)
        {

        }





        //public DataTable RemoveDuplicateRows(DataTable dTable, string colName)
        //{
        //    Hashtable hTable = new Hashtable();
        //    ArrayList duplicateList = new ArrayList();
        //    foreach (DataRow dtRow in dTable.Rows)
        //    {
        //        if (hTable.Contains(dtRow[colName]))
        //            duplicateList.Add(dtRow);
        //        else
        //            hTable.Add(dtRow[colName], string.Empty);
        //    }
        //    foreach (DataRow dtRow in duplicateList)
        //        dTable.Rows.Remove(dtRow);
        //    return dTable;
        //}

        private void lstItemCode_KeyDown(object sender, KeyEventArgs e)
        {

        }



        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
        }

        private void ViewFunction()
        {
            try
            {
                clsInwardInspection objInspection = new clsInwardInspection();
                clsVInwardInspection objVInspection = new clsVInwardInspection();
                new_flag = false;
                if ((objInspection.CountInspectionDetails()) == true)
                {
                    Variabl.gViewForm = "FrmInwardInspection";
                    FrmView cfFrmView = new FrmView();
                    cfFrmView.ShowDialog(this);
                    if (Variabl.gIdSelection == true)
                    {
                        
                        txtInspectionId.Text = Variabl.gViewValue;
                        objVInspection = objInspection.GetInspection(txtInspectionId.Text.Trim());
                        if (objVInspection.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVInspection.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVInspection.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVInspection.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVInspection.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVInspection.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        txtInspectionId.Text = objVInspection.Id.ToString();
                        txtInspectionNo.Text = objVInspection.InsNo.ToString();
                        dtpInspectionDate.Value = Convert.ToDateTime(objVInspection.InsDate);
                        cmbSource.SelectedIndex = objVInspection.DcType-1;  //Since index starts form 0 to n n-1, deduct 1 from DcTypre
                        cmbSource_SelectionChangeCommitted(null,null);
                        General.Load_Combo(cmbParty, "Select Distinct(V.VendId),V.VendName from Vendor V,Purchase P,PurchaseSub PS Where V.VendId=P.VendId and PS.InvId=P.InvId");


                        if (objVInspection.DcType == 1)
                        {
                            //Since we need all DcNo irrespective of SCNid
                            General.Load_Combo(cmbParty, "Select Distinct(V.VendId),V.VendName from Vendor V,Purchase P Where V.VendId=P.VendId and P.GRNNo is not null");
                            cmbParty.SelectedValue = objVInspection.CustId.ToString();
                            cmbParty_SelectionChangeCommitted(null, null);
                            General.Load_Combo(cmbGRNNo, "Select InvId,DcNo from Purchase Where VendId=" + cmbParty.SelectedValue + " Order by DcNo");
                            //cmbGRNNo.SelectedValue = General.Retrieve_Id("Select P.InvId from Purchase P,PurchaseSub PS Where PS.InvId=P.InvId and PS.InwardInspectionId=" +
                            //    txtInspectionId.Text + " and P.DcNo='" + objVInspection.DcNo + "' and P.VendId=" + cmbParty.SelectedValue);
                            cmbGRNNo.SelectedValue = General.Retrieve_Id("Select InvId from Purchase Where DcNo='" + objVInspection.DcNo + "' and VendId=" + cmbParty.SelectedValue);
                        }
                        else if(objVInspection.DcType == 2)
                        {
                            //Since we need all DcNo irrespective of SCNid
                            General.Load_Combo(cmbParty, "Select Distinct(C.CustId),C.CustName from Customer C,DcIncoming D Where C.CustId=D.CustId Order by C.CustName");
                            cmbParty.SelectedValue = objVInspection.CustId.ToString();
                            cmbParty_SelectionChangeCommitted(null, null);
                            General.Load_Combo(cmbGRNNo, "Select DcId,DcNo from DcIncoming Where CustId=" + cmbParty.SelectedValue + "  Order by DcNo");
                            cmbGRNNo.SelectedValue = General.Retrieve_Id("Select DcId from DCIncoming Where DcNo='" + objVInspection.DcNo + "' and CustId=" + cmbParty.SelectedValue);
                        }
                        else if (objVInspection.DcType == 3)
                        {
                            //fetch dcno from Outsource
                            //cmbGRNNo.SelectedValue = General.Retrieve_Id("Select DcId from DCIncoming Where DcNo='" + objVInspection.DcNo + "'");
                        }
                        //cmbPartNo.SelectedValue = objVInspection.ItemId;
                        cmbGRNNo_SelectionChangeCommitted(null, null);
                        //if (Convert.ToInt32(cmbSource.SelectedIndex) == 0)
                        //{
                        //    General.Load_Combo(cmbPartNo, "Select PS.ItemId,I.ItemCode from PurchaseSub PS,Item I Where PS.ItemId=I.ItemId and PS.InvId =" + cmbGRNNo.SelectedValue);
                        //}
                        //else if (Convert.ToInt32(cmbSource.SelectedIndex) == 1)
                        //{
                        //    General.Load_Combo(cmbPartNo, "Select DI.ItemIdIn,I.ItemCode from DcIncomingSub DI,Item I Where DI.ItemIdIn=I.ItemId and DI.DcId =" + cmbGRNNo.SelectedValue);
                        //}
                        
                        cmbPartNo.SelectedValue = objVInspection.ItemId;
                        cmbPartNo_SelectionChangeCommitted(null, null);
                        int PartId = Convert.ToInt32(cmbPartNo.SelectedValue);


                        //General.Load_Combo1(cmbBatchNo, "Select BatchNo from DcIncomingSub Where DcId=" + cmbGRNNo.SelectedValue + " and InwardInspectionId = 0 and ItemIdIn=" + cmbPartNo.SelectedValue + " BatchNo = '" + objVInspection.BatchNo + "' ");
                        cmbRMShape.SelectedValue = objVInspection.RMShapeSlNo;
                        cmbBatchNo.Text = objVInspection.BatchNo;
                        cmbBatchNo_SelectionChangeCommitted(null, null);


                        //if (Convert.ToInt32(cmbSource.SelectedIndex) == 0)
                        //{
                        //    cmbBatchNo.Text  = General.Retrieve_Name("Select BatchNo from purchaseSub Where InvId=" + cmbGRNNo.SelectedValue + " and ItemId=" + cmbPartNo.SelectedValue + " and ForPartId = " + PartId);
                        //}
                        //if (Convert.ToInt32(cmbSource.SelectedIndex) == 1)
                        //{
                        //    cmbBatchNo.Text = General.Retrieve_Name("Select BatchNo from DcIncomingSub Where DcId=" + cmbGRNNo.SelectedValue + " and ItemIdIn=" + cmbPartNo.SelectedValue);

                        //}
                        //txtBatchNo.Text= General.Retrieve_Name("Select BatchNo from DcIncomingSub Where  DcId= (Select DcId from DcIncoming Where DcNo='" + objVInspection.DcNo + "') and  ItemIdIN=" + objVInspection.ItemId + "");
                        //cmbBatchNo.SelectedValue = General.Retrieve_Name("Select BatchNo from DcIncomingSub Where  DcId= (Select DcId from DcIncoming Where DcNo='" + objVInspection.DcNo + "') and  ItemIdIN=" + objVInspection.ItemId + "");
                        //txtGRNQty.Text = objVInspection.Qty.ToString("0.00");
                        //CmbCustWoro.Text = objVInspection.CustWoRo.ToString();

                        cmbInspectedBy.SelectedValue = objVInspection.InsBy;
                        txtRemarks.Text = objVInspection.Remarks;
                        txtNote.Text = objVInspection.Note;
                        CmbCustWoro.Text = objVInspection.CustWoRo.ToString();
                        txtGRNQty.Text = objVInspection.Qty.ToString("0.00");
                        txtAcceptedQty.Text = objVInspection.AcceptedQty.ToString("0.00");
                        txtRejectedQty.Text = objVInspection.RejectedQty.ToString("0.00");
                        txtRangeFrom.Text = objVInspection.RangeFrom.ToString();
                        txtRangeTo.Text = objVInspection.RangeTo.ToString();
                        txtReWork.Text = objVInspection.ReWorkQty.ToString("0.00");
                        //txtGRNQty.Text = objVInspection.Qty.ToString("0.00");
                        //CmbCustWoro.Text = objVInspection.CustWoRo.ToString();




                        if (objVInspection.InspectionType == 1)
                            rdbIndividual.Checked = true;
                        else if (objVInspection.InspectionType == 2)
                            rdbRandom.Checked = true;
                        else if (objVInspection.InspectionType == 3)
                            rdbBatch.Checked = true;



                        if (objVInspection.AcceptQty == 1)
                            chkAcceptQty.Checked = true;
                        else
                            chkAcceptQty.Checked = false;


                        btnAddColumns_Click(null, null);


                        InspectionGridDetails = objInspection.GetGridInspection(txtInspectionId.Text.Trim());
                        dGridDetails.AutoGenerateColumns = false;
                        dGridDetails.DataSource = InspectionGridDetails;

                        if(dGridDetails.Columns.Contains(InstrumentType) == false)
                        {
                            dGridDetails.Columns.Add(InstrumentType);
                        }
                        if (dGridDetails.Columns.Contains(InstrumentSlNo) == false)
                        {
                            dGridDetails.Columns.Add(InstrumentSlNo);
                        }
                        if (dGridDetails.Columns.Contains(InstrumentUsed) == false)
                        {
                            dGridDetails.Columns.Add(InstrumentUsed);
                        }

                       


                            for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            //DataTable Tbl;
                            //Tbl = General.Get_DBRec_Details("Select * from Item Where ItemId=" + dGridDetails.Rows[i].Cells["InstrumentId"].Value.ToString());
                            //if (Tbl.Rows.Count > 0)
                            {
                                if (dGridDetails.Rows[i].Cells["InstrumentId"].Value != null && dGridDetails.Rows[i].Cells["InstrumentId"].Value.ToString() != "")
                                {
                                    dGridDetails.Rows[i].Cells["InstrumentUsed"].Value = General.Retrieve_Name("select Code from instrument_type where Id = " + Convert.ToInt32(dGridDetails.Rows[i].Cells["InstrumentId"].Value) + " ");

                                    DataGridViewComboBoxCell cbCell = dGridDetails.Rows[i].Cells["InstrumentSlNo"] as DataGridViewComboBoxCell;
                                    DataTable SlNoTable = General.Get_DBRec_Details("select I.ItemId as ItemId,I.ItemCode as ItemCode from instrument_details ID,Item I  where ID.ItemId = I.ItemId and ID.InstrumentTypeId = " +
                                    Convert.ToInt32(dGridDetails.Rows[i].Cells["InstrumentId"].Value) + " order by I.ItemCode");

                                    //cbCell.DataSource = SlNoTable;
                                    //cbCell.DisplayMember = "ItemCode";
                                    //cbCell.ValueMember = "ItemId";
                                    //dGridDetails.Rows[i].Cells["InstrumentSlNo"].Value = General.Retrieve_Name("select I.ItemCode from Item I where I.ItemId = " + Convert.ToInt32(dGridDetails.Rows[i].Cells["InstrumentSlNoId"].Value + "  ") );
                                    //dGridDetails.Rows[i].Cells["InstrumentType"].Value = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + Convert.ToInt32(dGridDetails.Rows[i].Cells["InstrumentSlNoId"].Value));




                                }
                                if (dGridDetails.Rows[i].Cells["InstrumentSlNoId"].Value != null && dGridDetails.Rows[i].Cells["InstrumentSlNoId"].Value.ToString() != "")
                                {

                                    dGridDetails.Rows[i].Cells["InstrumentSlNo"].Value = General.Retrieve_Name("select I.ItemCode from Item I where I.ItemId = " + Convert.ToInt32(dGridDetails.Rows[i].Cells["InstrumentSlNoId"].Value + "  "));
                                    dGridDetails.Rows[i].Cells["InstrumentType"].Value = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + Convert.ToInt32(dGridDetails.Rows[i].Cells["InstrumentSlNoId"].Value));


                                }
                               




                                //dGridDetails.Rows[i].Cells["InstrumentType"].Value = General.Retrieve_Name("Select IT.Description from Instrument_Type IT,Instrument_Details ID" +
                                //    " Where IT.Id=ID.InstrumentTypeId and ID.ItemId=" + dGridDetails.Rows[i].Cells["InstrumentId"].Value.ToString());


                                //DataGridViewComboBoxCell cbCell = dGridDetails.Rows[i].Cells["InstrumentSlNo"] as DataGridViewComboBoxCell;
                                //DataTable SlNoTable = General.Get_DBRec_Details("select Id,SlNo from Instrument_SlNo_Details  where ItemId=" +
                                //    Convert.ToInt32(dGridDetails.Rows[i].Cells["InstrumentUsed"].Value) + " order by SlNo");
                                //cbCell.DataSource = SlNoTable;
                                //cbCell.DisplayMember = "SlNo"; 
                                //cbCell.ValueMember = "Id";

                                //dGridDetails.Rows[i].Cells["InstrumentSlNo"].Value =  General.Retrieve_Id("Select SlNo from Instrument_SlNo_Details where ItemId=" + Convert.ToInt32(dGridDetails.Rows[i].Cells["InstrumentId"].Value.ToString()) + " and Id = " + Convert.ToInt32(dGridDetails.Rows[i].Cells["InstrumentSlNoId"].Value.ToString()));
                                //dGridDetails.Rows[i].Cells["InstrumentUsed"].Value = General.Retrieve_Name("select I.ItemCode from Item I,Instrument_SlNo_Details ISD  where I.Hide=false and I.ItemId=ISD.ItemId and ISD.ItemId =" + Convert.ToInt32(dGridDetails.Rows[i].Cells["InstrumentId"].Value.ToString()));

                                //    dGridDetails.Rows[i].Cells["InstrumentSlNo"].Value = InspectionGridDetails.Rows[i]["InstrumentSlNoId"].ToString();
                                //    dGridDetails.Rows[i].Cells["InstrumentUsed"].Value = Tbl.Rows[0]["ItemCode"].ToString();
                            }

                            if (i >= 0)  //Not displaying for first row. i. e. raw material
                            {
                                 //PartId = General.Retrieve_Id("Select I.ItemId from item I,purchasesub PS,purchase P where PS.InvId = P.InvId and I.ItemId = PS.ForPartId and PS.ItemId = " + cmbPartNo.SelectedValue + " and PS.InvId = " + cmbGRNNo.SelectedValue + " ");
                                dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select IQPS.UOM from InwardQualityPlanSub IQPS,InwardQualityPlan IQP" +
                                    " Where IQP.Id = IQPS.ID and  IQP.ItemId = "+ PartId + " and Characteristics='" + dGridDetails.Rows[i].Cells["Characteristics"].Value.ToString() + "'");
                                dGridDetails.Rows[i].Cells["MethodOfInspection"].Value = General.Retrieve_Name("Select IQPS.MethodOfInspection from InwardQualityPlanSub IQPS,InwardQualityPlan IQP" +
                                    " Where IQP.Id = IQPS.ID and IQP.ItemId = " + PartId + " and Characteristics='" + dGridDetails.Rows[i].Cells["Characteristics"].Value.ToString() + "'");
                            }
                            if (txtCategory.Text == "COMPONENT" | txtCategory.Text == "RAW MATERIAL")
                            {
                                //Displaying Observed Values in respective Columns
                                int StartingSlNo = Convert.ToInt32(General.Val(txtRangeFrom.Text));
                                int EndingSlNo = Convert.ToInt32(General.Val(txtRangeTo.Text));
                               
                                for (int j = StartingSlNo; j <= EndingSlNo; j++)
                                {
                                    //dGridDetails.Rows[i].Cells["Val" + j].Value = InspectionGridDetails.Rows[i]["Val" + j].ToString();
                                    dGridDetails.Rows[i].Cells["MinVal" + j].Value = InspectionGridDetails.Rows[i]["MinVal" + j].ToString();
                                    dGridDetails.Rows[i].Cells["MaxVal" + j].Value = InspectionGridDetails.Rows[i]["MaxVal" + j].ToString();
                                }

                            }
                            else
                            {
                                int StartingSlNo = Convert.ToInt32(General.Val(txtRangeFrom.Text));
                                int EndingSlNo = Convert.ToInt32(General.Val(txtRangeTo.Text));
                                for (int j = StartingSlNo; j <= EndingSlNo; j++)
                                {
                                    dGridDetails.Rows[i].Cells["Val" + j].Value = InspectionGridDetails.Rows[i]["Val" + j].ToString();


                                }

                            }
                        }
                        //if (Convert.ToInt32(cmbSource.SelectedIndex) == 0)
                        //{
                        //    if (txtCategory.Text == "COMPONENT" | txtCategory.Text == "RAW MATERIAL")
                        //    {
                        //        dGridDetails.Rows[0].Cells["Characteristics"].Value = General.Retrieve_Name("Select itemcode from item where itemid = (select RawMaterialId from Item Where ItemId = " + cmbPartNo.SelectedValue + ")");

                        //    }
                        //}
                        //if (Convert.ToInt32(cmbSource.SelectedIndex) == 1)
                        //{
                        //    if (txtCategory.Text == "COMPONENT" | txtCategory.Text == "RAW MATERIAL")
                        //    {
                        //        dGridDetails.Rows[0].Cells["Characteristics"].Value = General.Retrieve_Name("Select itemcode from item where itemid = (select RawMaterialId from Item Where ItemId = " + cmbPartNo.SelectedValue + ")");
                        //    }
                        //}

                        gridvarifecation();
                        if (txtCategory.Text == "COMPONENT" | txtCategory.Text == "RAW MATERIAL")
                        {
                            Disp_Summary_For_All_Rows();
                        }
                        CmbCustWoro.Text = objVInspection.CustWoRo.ToString();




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




        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

            //decimal tMOQ = 0;
            //decimal tRate = 0;
            //decimal tDisPer = 0;
            //decimal tAmount = 0;
            //decimal tDisAmount = 0;
            //decimal TotalAmount = 0;
            //for (int i = 0; i < dGridDetails.Rows.Count; i++)
            //{
            //    if (dGridDetails.Rows[i].Cells["MOQ"].Value == null || dGridDetails.Rows[i].Cells["MOQ"].Value.ToString() == "")
            //        tMOQ = 0;
            //    else
            //        tMOQ = Convert.ToDecimal(dGridDetails.Rows[i].Cells["MOQ"].Value);

            //    if (dGridDetails.Rows[i].Cells["Rate"].Value == null || dGridDetails.Rows[i].Cells["Rate"].Value.ToString() == "")
            //        tRate = 0;
            //    else
            //        tRate = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value);

            //    tAmount = tMOQ * tRate;
            //    dGridDetails.Rows[i].Cells["Amount"].Value = tAmount.ToString("0.00");

            //    if (dGridDetails.Rows[i].Cells["Discount"].Value != null && dGridDetails.Rows[i].Cells["Discount"].Value.ToString() != "0")
            //    {
            //        tDisPer = 0;
            //        //tDisPer = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value);
            //        tAmount = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
            //        tDisAmount = ((tAmount * tDisPer) / 100);
            //        tAmount = tAmount - tDisAmount;
            //        dGridDetails.Rows[i].Cells["Amount"].Value = tAmount.ToString("0.00");
            //    }
            //    TotalAmount = TotalAmount + tAmount;
            //    txtTotalAmount.Text = TotalAmount.ToString("0.00") + (chfrmQuatationGridDetails1.Amount);
            //}

            //if (e.ColumnIndex == dGridDetails.Columns["InstrumentUsed"].Index && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentUsed"].Value != null)
            //{
                //General.Load_GridCombo(InstrumentSlNo, "select Id,SlNo from Instrument_SlNo_Details  where ItemId=" +
                //    Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentUsed"].Value) + " order by SlNo");

                //Jagannath 24 / 12 / 2020 We can not use above method to load combo.each row has different dataset
                //DataGridViewComboBoxCell cbCell = dGridDetails.Rows[e.RowIndex].Cells["InstrumentSlNo"] as DataGridViewComboBoxCell;
                //DataTable SlNoTable = General.Get_DBRec_Details("select I.ItemId as ItemId,I.ItemCode as ItemCode from instrument_details ID,Item I  where ID.ItemId = I.ItemId and IT.InstrumentTypeId = " +
                //Convert.ToInt32(dGridDetails.CurrentRow.Cells["InstrumentId"].Value) + " order by I.ItemCode");

                //cbCell.DataSource = SlNoTable;
                //cbCell.DisplayMember = "ItemCode";
                //cbCell.ValueMember = "ItemId";
                //End of Jagannath 24 / 12 / 2020

                //int a = Convert.ToInt32( dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentId"].Value);
                //if (a == 0 )
                //{
                //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentId"].Value = Convert.ToInt32(dGridDetails.CurrentRow.Cells["InstrumentUsed"].Value);

                //    General.Load_GridCombo(InstrumentSlNo, "select Id,SlNo from Instrument_SlNo_Details  where ItemId=" + Convert.ToInt32(dGridDetails.CurrentRow.Cells["InstrumentUsed"].Value) + " order by SlNo");

                //    int InstrumentTypeId = General.Retrieve_Id("Select InstrumentTypeId from Instrument_Details Where ItemId=" +
                //    Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentUsed"].Value));

                //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentType"].Value = General.Retrieve_Name("Select Description from Instrument_Type Where Id=" + InstrumentTypeId);

                //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentUsed"].Value = General.Retrieve_Name("select I.ItemCode from Item I,Instrument_SlNo_Details ISD  where I.Hide=false and I.ItemId=ISD.ItemId and ISD.ItemId =" + Convert.ToInt32(dGridDetails.CurrentRow.Cells["InstrumentId"].Value));
                //}
                
                
                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentSlNo"].Value = General.Retrieve_Id("Select SlNo from Instrument_SlNo_Details where ItemId=" + Convert.ToInt32(dGridDetails.CurrentRow.Cells["InstrumentId"].Value) );
                    //General.Load_GridCombo(InstrumentSlNo, "select Id,SlNo from Instrument_SlNo_Details  where ItemId=" + Convert.ToInt32(dGridDetails.CurrentRow.Cells["InstrumentId"].Value) + " order by SlNo");
                

                //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentId"].Value = Convert.ToInt32(dGridDetails.CurrentRow.Cells["InstrumentUsed"].Value) ;
                //General.Load_GridCombo(InstrumentSlNo, "select Id,SlNo from Instrument_SlNo_Details  where ItemId="+ Convert.ToInt32(dGridDetails.CurrentRow.Cells["InstrumentId"].Value) + " order by SlNo");


                //int InstrumentTypeId = General.Retrieve_Id("Select InstrumentTypeId from Instrument_Details Where ItemId=" +
                //    Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentId"].Value));
                //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentType"].Value = General.Retrieve_Name("Select Description from Instrument_Type Where Id=" + InstrumentTypeId);
                //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentUsed"].Value = General.Retrieve_Name( "select I.ItemCode from Item I,Instrument_SlNo_Details ISD  where I.Hide=false and I.ItemId=ISD.ItemId and ISD.ItemId =" + Convert.ToInt32(dGridDetails.CurrentRow.Cells["InstrumentId"].Value )) ;
                //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentUsed"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentId"].Value;


            
            if (e.ColumnIndex == dGridDetails.Columns["InstrumentSlNo"].Index)
            {
                if(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentSlNo"].Value.ToString() != "" && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentSlNo"].Value != null)
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentSlNoId"].Value = Convert.ToInt32(dGridDetails.CurrentRow.Cells["InstrumentSlNo"].Value) ;
                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentSlNoId"].Value = General.Retrieve_Id("Select ItemId from Item where ItemCode =" + Convert.ToInt32(dGridDetails.CurrentRow.Cells["InstrumentSlNo"].Value) + " ");
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentSlNo"].Value = General.Retrieve_Name("Select ItemCode from Item where ItemId=" + Convert.ToInt32(dGridDetails.CurrentRow.Cells["InstrumentSlNoId"].Value) + " ");
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentType"].Value = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + Convert.ToInt32(dGridDetails.CurrentRow.Cells["InstrumentSlNoId"].Value));

                }
              
                
            }
            
                if (e.ColumnIndex >= 9 & dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value!=null)
                {
                if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value.ToString() == "a" | 
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value.ToString() == "A")
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value = "ACCEPTED";
                }
                else if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value.ToString() == "r" |
                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value.ToString() == "R")
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value = "REJECTED";
                }
                else if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value.ToString() == "d" |
                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value.ToString() == "D")
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value = "DEVIATION";
                }
                else if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value.ToString() == "n" |
                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value.ToString() == "N")
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value = "N/A";
                }
            }

            if (e.ColumnIndex > 11 & e.RowIndex >0 & dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value != null)
            {
                int i = e.RowIndex;
                double CurrentCellValue = 0;
                double upperLimit = Convert.ToDouble(dGridDetails.Rows[i].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[i].Cells["HighTolerance"].Value);
                double LowerLimit = Convert.ToDouble(dGridDetails.Rows[i].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[i].Cells["LowTolerance"].Value);


               
                if(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value.ToString() != "REJECTED" && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value.ToString() != "ACCEPTED")
                {

                  CurrentCellValue = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value);
                   
                }

               
                if (i == 0)
                {
                    if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value.ToString() == "REJECTED")
                    {
                        dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells[dGridDetails.CurrentCell.ColumnIndex].Style.BackColor = Color.IndianRed;
                    }
                    else
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Style.BackColor = Color.White;
                }
                else if ((CurrentCellValue < LowerLimit) || (CurrentCellValue > upperLimit))
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Style.BackColor = Color.IndianRed;
                }
                else
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Style.BackColor = Color.White;
                }
            }

            //if (dGridDetails.CurrentCell.ColumnIndex > 11)
            //{
            //    double upperLimit = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["HighTolerance"].Value);
            //    double LowerLimit = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["LowTolerance"].Value);
            //    if (dGridDetails.CurrentCell.ColumnIndex >= 12)
            //    {
            //        if (dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells[dGridDetails.CurrentCell.ColumnIndex].Value != null && dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells[dGridDetails.CurrentCell.ColumnIndex].Value.ToString() != "")
            //        {
            //            if (dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells[dGridDetails.CurrentCell.ColumnIndex].Value.ToString() == "Rejected")
            //            {
            //                dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells[dGridDetails.CurrentCell.ColumnIndex].Style.BackColor = Color.IndianRed;
            //            }
            //            else if ((Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells[dGridDetails.CurrentCell.ColumnIndex].Value) < LowerLimit) || (Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells[dGridDetails.CurrentCell.ColumnIndex].Value) > upperLimit))
            //            {
            //                dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells[dGridDetails.CurrentCell.ColumnIndex].Style.BackColor = Color.IndianRed;

            //            }
            //        }
            //    }

            //}




            

            //if(General.Retrieve_Id("Select CategoryCode from Item Where ItemId=" + cmbPartNo.SelectedValue)!=18)
            //Paint_Cell();

        }

        //private void Paint_Cell()
        //{
        //    double n;
        //    bool isNumeric=false;
        //    for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
        //    {
        //        for (int j = 0; j <= dGridDetails.Columns.Count - 1; j++)
        //        {
        //            if (j > 9)
        //            {
        //                //Jagannath Check wheter entered value is number
        //                if (dGridDetails.Rows[i].Cells[j].Value != null)
        //                {
        //                    isNumeric = double.TryParse(dGridDetails.Rows[i].Cells[j].Value.ToString(), out n);

        //                    if (isNumeric == true)
        //                    {
        //                        if (Convert.ToDouble(dGridDetails.Rows[i].Cells[j].Value) > 0
        //                            & General.Val(dGridDetails.Rows[i].Cells["RequiredParameters"].Value.ToString()) > 0
        //                            & General.Val(dGridDetails.Rows[i].Cells["HighTolerance"].Value.ToString()) > 0
        //                            & General.Val(dGridDetails.Rows[i].Cells["LowTolerance"].Value.ToString()) > 0)
        //                        {
        //                            if (Convert.ToDouble(dGridDetails.Rows[i].Cells[j].Value) > (Convert.ToDouble(dGridDetails.Rows[i].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[i].Cells["HighTolerance"].Value)))
        //                            {
        //                                dGridDetails.Rows[i].Cells[j].Style.BackColor = Color.IndianRed;
        //                            }

        //                            if (Convert.ToDouble(dGridDetails.Rows[i].Cells[j].Value) < (Convert.ToDouble(dGridDetails.Rows[i].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[i].Cells["LowTolerance"].Value)))
        //                            {
        //                                dGridDetails.Rows[i].Cells[j].Style.BackColor = Color.IndianRed;
        //                            }
        //                        }
        //                    }
        //                    else   // Jagannath input value is string
        //                    {
        //                        //if (dGridDetails.Rows[i].Cells[j].Value.ToString() == "NOT OK")
        //                        //    dGridDetails.Rows[i].Cells[j].Style.BackColor = Color.IndianRed;
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}



        private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {

            e.Control.KeyPress -= new KeyPressEventHandler(Column_KeyPress);
            //if (dGridDetails.CurrentCell.ColumnIndex == 6 || dGridDetails.CurrentCell.ColumnIndex == 7 || dGridDetails.CurrentCell.ColumnIndex == 8) //Desired Column
            if (dGridDetails.CurrentCell.ColumnIndex >9) //Desired Column
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    tb.KeyPress += new KeyPressEventHandler(Column_KeyPress);
                }
            }
        }


        private void Column_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Only numerical values allowed
            if (dGridDetails.CurrentCell.ColumnIndex > 9)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.'
                    && e.KeyChar != 'a' && e.KeyChar != 'A' && e.KeyChar != 'r' && e.KeyChar != 'R'
                    && e.KeyChar != 'n' && e.KeyChar != 'N')
                {
                    e.Handled = true;
                }
                else if (e.KeyChar == 'a' && e.KeyChar != 'A' && e.KeyChar != 'r' && e.KeyChar != 'R' && e.KeyChar != 'n' && e.KeyChar != 'N')
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[dGridDetails.CurrentCell.ColumnIndex].Value = "A";
                    dGridDetails_CellLeave(null,null);
                }
                if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
                {
                    e.Handled = true;
                }
            }
            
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
                funUpdate();
            }
        }

        private void funEdit()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
        }

        private void funUpdate()
        {
            try
            {
                if(chkAcceptQty.Checked==false)
                    Calculate_AcceptedQty();
                if (PageValid() == true)
                {
                    
                    clsInwardInspection objInspection = new clsInwardInspection();
                    clsVInwardInspection objVInspection = new clsVInwardInspection();
                    objVInspection.Id = Convert.ToInt32(txtInspectionId.Text.Trim());
                    objVInspection.InsNo = txtInspectionNo.Text;
                    objVInspection.InsDate = dtpInspectionDate.Value;
                   if (cmbSource.SelectedIndex == 0)
                        objVInspection.DcType = 1;
                    else if (cmbSource.SelectedIndex == 1 )
                        objVInspection.DcType = 2;
                    else if (cmbSource.SelectedIndex == 2)
                        objVInspection.DcType = 3;
                    objVInspection.DcNo = cmbGRNNo.Text;
                    objVInspection.DcDate = dtpGRNDate.Value;
                    objVInspection.Qty = Convert.ToDouble(txtGRNQty.Text);
                    objVInspection.CustId = Convert.ToInt32(cmbParty.SelectedValue);
                    objVInspection.ItemId = Convert.ToInt32(cmbPartNo.SelectedValue);
                    objVInspection.InsBy = Convert.ToInt32(cmbInspectedBy.SelectedValue);
                    objVInspection.Remarks = txtRemarks.Text;
                    objVInspection.Note = txtNote.Text;
                    objVInspection.AcceptedQty = Convert.ToDouble(txtAcceptedQty.Text);
                    objVInspection.RejectedQty = Convert.ToDouble(txtRejectedQty.Text);
                    objVInspection.RangeFrom = Convert.ToInt32(txtRangeFrom.Text);
                    objVInspection.RangeTo = Convert.ToInt32(txtRangeTo.Text);
                    objVInspection.BatchNo = cmbBatchNo.Text.ToString();

                    if (cmbRMShape.SelectedIndex > -1)
                        objVInspection.RMShapeSlNo = Convert.ToInt32(cmbRMShape.SelectedValue);
                    else
                        objVInspection.RMShapeSlNo = 0;

                    objVInspection.ReWorkQty = Convert.ToDouble(txtReWork.Text);
                    objVInspection.CustWoRo = CmbCustWoro.Text.ToString();

                    if (rdbIndividual.Checked == true)
                        objVInspection.InspectionType = 1;
                    else if (rdbRandom.Checked == true)
                        objVInspection.InspectionType = 2;
                    else if (rdbBatch.Checked == true)
                        objVInspection.InspectionType = 3;

                    if (chkAcceptQty.Checked == true)
                        objVInspection.AcceptQty = 1;
                    else
                        objVInspection.AcceptQty = 0;

                    objVInspection.CompanyId = Variabl.gCompanyId;
                    objVInspection.ModifiedBy = Variabl.gUserId;
                    //getGvDetailsIntoTable();
                    NoOfItems = dGridDetails.Rows.Count;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                         //int CategoryCode = General.Retrieve_Id("Select CategoryCode from Item where ItemId = " + cmbPartNo.SelectedValue);
                        if (txtCategory.Text == "COMPONENT" | txtCategory.Text == "RAW MATERIAL")
                        {
                            if (dGridDetails.Columns.Contains("Summary") == true)
                            {
                                dGridDetails.Columns.Remove("Summary");
                            }
                            //dGridDetails.Columns.Remove("InstrumentSlNo");
                            //dGridDetails.Columns.Remove("InstrumentType");
                        }


                        if (objInspection.UpdateInspection(objVInspection) == true)
                        {
                            if (DeleteRow_flag == true)
                            {
                                General.Insert_Update_Delete("Delete from InwardInspectionSub where Id = '" + (txtInspectionId.Text));
                            }

                            General.Insert_Update_Delete("delete from InwardInspectionSub where Id = " + txtInspectionId.Text.Trim() + "");
                            objInspection.SaveGridInspection(dGridDetails, txtInspectionId.Text.Trim(), objVInspection, new_flag,Convert.ToInt32(cmbGRNNo.SelectedValue));
                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));
                            ClearFields();
                            //gridvarifecation();
                        }
                        else
                        {

                            MessageBox.Show(Form.ActiveForm, "Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            //gridvarifecation();
                        }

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

                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (res == DialogResult.Yes)
                {
                    //Update Purchase GRN with RejQty and Delete Purchse SCN
                    if (General.Retrieve_Id("Select DcType from InwardInspection Where Id=" + txtInspectionId.Text.Trim()) == 1)
                    {
                        string PONo = General.Retrieve_Name("Select PONo from Purchase Where InvId=" + cmbGRNNo.SelectedValue);
                        int PoId = General.Retrieve_Id("Select POId from PurchPo where IsOpenPO=0 and PONo='" + PONo + "'");
                        if (PoId != 0)
                        {
                            //checking for the record whether there are Rejected Qty in this Record
                            //if rejected qty is there in this record then we have to take care the
                            //update Delete and Update with PurchPO
                            if (General.Retrieve_Double("Select sum(rejqty+RewQty) from PurchaseSub where InvId=" + Convert.ToInt32(cmbGRNNo.SelectedValue) + "") > 0)
                            {
                                clsPurchaseSCN objPurchaseSCN = new clsPurchaseSCN();
                                objPurchaseSCN.Update_dele_with_PurchPO(Convert.ToInt32(cmbGRNNo.SelectedValue));
                                DataTable PurchaseSCNTable = objPurchaseSCN.GetGridSCN(General.Retrieve_Name("Select SCNPurchaseId from Purchase Where InvId=" + cmbGRNNo.SelectedValue)); 
                                objPurchaseSCN.update_PurchPO(PoId, 2, PurchaseSCNTable, Convert.ToInt32(cmbGRNNo.SelectedValue));
                            }

                        }
                    }

                    clsInwardInspection objInwardInspection = new clsInwardInspection();
                    if (objInwardInspection.DeleteInspecion(txtInspectionId.Text.Trim(), InspectionGridDetails) == true)
                    {
                        if (Convert.ToInt32(cmbSource.SelectedIndex) == 0)
                        {
                            int RawMaterialId = General.Retrieve_Id("select RawMaterialId from  Item  where ItemId = " + Convert.ToInt32(cmbSource.SelectedValue) + "  ");

                            General.Insert_Update_Delete("Update purchasesub set InwardInspectionId = " + 0 + " where InvId = " + cmbGRNNo.SelectedValue + " and InwardInspectionId = "+ txtInspectionId .Text+ " ");

                        }
                        else if (Convert.ToInt32(cmbSource.SelectedIndex) == 1)  //Labour
                        {
                            General.Insert_Update_Delete("Update dcincomingsub set InwardInspectionId = " + 0 + " where DcId = " + cmbGRNNo.SelectedValue + " and InwardInspectionId = " + txtInspectionId.Text + "  ");
                        }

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

        private void btnReset_Click(object sender, EventArgs e)
        {
            funClear();
        }

        private void funClear()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));
            ClearFields();

        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Delete)
            //{
            //    RemoveGVRow();
            //}
        }



        private void btnPrint_Click(object sender, EventArgs e)
        {
            ////Variabl.gPrintId = txtQuotationId.Text.Trim();
            ////Variabl.gFormNameView = "FrmQuotation";
            ////Reports.FrmReportViewer Rpt = new Reports.FrmReportViewer();
            ////Rpt.StartPosition = FormStartPosition.WindowsDefaultLocation;
            ////Rpt.ShowDialog(this);
            int MaxRows;
            int CurrSheet = 1;
            double calc_no_of_sheets;
            int X;
            int rc;
            int a;
            int i;
            if (dGridDetails.Rows.Count > 0)
            {
                if (General.Chk_Rec_Exist("Select * from Misc") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

                Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\InwardInspection.xltx";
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
                    a = 11;
                    MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='Quote'");

                    // Print Company Address
                    //worksheet.Cells[3, 1] = Variabl.gCompanyName;
                    //string temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
                    //string[] arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    //int AddLineNo = 4;
                    //int Lines = arr.Length;
                    //for (i = 0; i < Lines; i++)
                    //{
                    //    //worksheet.Cells[AddLineNo + i, 2] = arr[i];
                    //    worksheet.Cells[AddLineNo + i, 1] = arr[i];
                    //}
                    // Endof Print Company Addresss


                    //// Print Customer Address
                    //worksheet.Cells[18, 2] = cmbParty.Text;
                    //temp = General.Retrieve_Name("select custaddr from customer where custname='" + General.ReplStr(cmbParty.Text, "'", "''") + "'");
                    //arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    //AddLineNo = 19;
                    //Lines = arr.Length;
                    //for (i = 0; i < Lines; i++)
                    //{
                    //    worksheet.Cells[AddLineNo + i, 2] = arr[i];
                    //}
                    //// Endof Print Customer Addresss

                    //string CustGstin = General.Retrieve_Name("select GSTno from customer where custname='" + cmbParty.Text + "'");
                    //worksheet.Cells[22, 2] = "GSTIN:" + CustGstin.ToString();


                    worksheet.Cells[3, 3] = txtCategory.Text;
                    worksheet.Cells[3, 7] = "Source:" + cmbSource.Text;
                    //worksheet.Cells[3, 12] = cmbPartNo.Text;
                    worksheet.Cells[6, 5] = cmbPartNo.Text+"/"+txtPartName.Text;
                    worksheet.Cells[7, 5] = cmbBatchNo.Text;
                    worksheet.Cells[5, 5] = cmbGRNNo.Text + "/" + txtGRNo.Text + "/" + dtpGRNDate.Value.ToString("dd/MM/yyyy");
                    worksheet.Cells[3, 60] = "'" + dtpInspectionDate.Value.ToString("dd/MM/yyyy");
                    //worksheet.Cells[28, 10] = "'" + dtpInspectionDate.Value.ToString("dd/MM/yyyy");
                    worksheet.Cells[26, 10] = "'" + Variabl.gUserName;
                    worksheet.Cells[4, 3] = txtGRNQty.Text;
                    worksheet.Cells[4, 7] = txtPONo.Text +"/"+ General.Retrieve_Name("Select PO.PODate  from Purchase PS,purchpo PO Where PO.POId = PS.PONo and PS.InvId=" + cmbGRNNo.SelectedValue);
                    worksheet.Cells[6, 58] = "FT WO NO. / GRN NO. / FT LOT NO:"+" "+CmbCustWoro.Text;
                    worksheet.Cells[8, 3] = txtAcceptedQty.Text;
                    worksheet.Cells[8, 6] = txtRejectedQty.Text;
                    worksheet.Cells[8, 8] = txtReWork.Text;
                    worksheet.Cells[11, 60] = txtRemarks.Text;
                    worksheet.Cells[5, 58] = txtMillreport.Text;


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

                        for_sort.Sort(delegate (Microsoft.Office.Interop.Excel._Worksheet wst1, Microsoft.Office.Interop.Excel._Worksheet wst2)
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
                        worksheet.Cells[rc + a, 2] = dGridDetails.Rows[X].Cells["Characteristics"].Value.ToString(); // + " " + dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
                        worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["InstrumentSlNo"].Value.ToString()+"/"+dGridDetails.Rows[X].Cells["InstrumentType"].Value.ToString();
                        worksheet.Range[worksheet.Cells[rc + a, 7], worksheet.Cells[rc + a, 7]].WrapText = true;
                        //worksheet.Range[worksheet.Cells[rc + a, 7], worksheet.Cells[rc + a, 7]].Columns.AutoFit();
                        worksheet.Cells[rc + a, 58] = dGridDetails.Rows[X].Cells["Summary"].Value.ToString();

                        if (txtCategory.Text == "COMPONENT" | txtCategory.Text == "RAW MATERIAL")
                        {
                            //Displaying Observed Values in respective Columns
                            int StartingSlNo = Convert.ToInt32(General.Val(txtRangeFrom.Text));
                            int EndingSlNo = Convert.ToInt32(General.Val(txtRangeTo.Text));
                            DataTable tabl = General.Grid_to_Table(dGridDetails);
                            for (int j = StartingSlNo; j <= EndingSlNo; j++)
                            {

                                if (rdbBatch.Checked == true)
                                {
                                    worksheet.Cells[10, 7 + j] = "Part SlNo from  " + StartingSlNo.ToString() + "To" + txtGRNQty.Text + " Min Value" + " Min" + "/" + "Max Value";
                                }
                                worksheet.Cells[10,7+j] = "Part SlNo"+ j + " Min"+"/"+"Max Value";
                                worksheet.Range[worksheet.Cells[10, 7 + j], worksheet.Cells[10, 7 + j]].EntireColumn.Hidden = false;
                                worksheet.Range[worksheet.Cells[10, 7 + j], worksheet.Cells[10, 7 + j]].WrapText = true;
                                //worksheet.Range[worksheet.Cells[10, 7 + j], worksheet.Cells[10, 7 + j]].Columns.AutoFit();
                                worksheet.Cells[rc + a, 7 + j].NumberFormat = "@";
                                worksheet.Cells[rc + a, 7 + j] = dGridDetails.Rows[X].Cells["MinVal" + j].Value + "/" + dGridDetails.Rows[X].Cells["MaxVal" + j].Value;
                                worksheet.Range[worksheet.Cells[rc + a, 7 + j], worksheet.Cells[rc + a, 7 + j]].EntireColumn.Hidden = false;
                                worksheet.Range[worksheet.Cells[rc + a, 7 + j], worksheet.Cells[rc + a, 7 + j]].WrapText = true;
                                //worksheet.Range[worksheet.Cells[rc + a, 7 + j], worksheet.Cells[rc + a, 7 + j]].Columns.AutoFit();
                               



                            }

                        }
                        else
                        {

                        }
                        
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
                    
                    



                    excelWorkbook.Sheets.Select();
                    excelWorkbook.PrintPreview();
                    //worksheet.PrintPreview();
                    excelWorkbook = null;
                    app = null;
                    this.Cursor = Cursors.Default;



                } //end try
                catch (System.Exception ex)
                {
                    MessageBox.Show("Print error!!!");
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


        private void cmbParty_SelectionChangeCommitted(object sender, EventArgs e)
        {
            
            if (Convert.ToInt32(cmbParty.SelectedValue) > 0)
            {
                if (cmbSource.SelectedIndex == 0)
                {
                    if (btnAdd.Text == "&Save")
                        General.Load_Combo(cmbGRNNo, "Select D.InvId,D.DcNo from Purchase D Where D.InvId In(Select InvId from PurchaseSub Where InwardInspectionId=0) and D.VendId=" + cmbParty.SelectedValue + " Order by D.DcNo");
                    else
                        General.Load_Combo(cmbGRNNo, "Select D.InvId,D.DcNo from Purchase D Where D.InvId In(Select InvId from PurchaseSub) and D.VendId=" + cmbParty.SelectedValue + " Order by D.DcNo");
                }
                else if (cmbSource.SelectedIndex == 1)
                {
                    if (btnAdd.Text == "&Save")
                        General.Load_Combo(cmbGRNNo, "Select  distinct(D.DcId),D.DcNo from DcIncoming D,Dcincomingsub DS Where DS.InwardInspectionId = 0 and QtyIN >0 and DS.ForPartId > 0 and DS.DcId = D.DcId and CustId=" + cmbParty.SelectedValue + " Order by D.DcNo");
                    //General.Load_Combo(cmbGRNNo, "Select D.DcId,D.DcNo from DcIncoming D Where D.DcId In(Select DcId from dcincomingsub Where InwardInspectionId=0)  and CustId=" + cmbParty.SelectedValue + "  Order by D.DcNo");
                    else
                        General.Load_Combo(cmbGRNNo, "Select DcId,DcNo from DcIncoming D Where  CustId=" + cmbParty.SelectedValue + "  Order by D.DcNo");
                }
                else if (cmbSource.SelectedIndex == 2)
                {
                    if (btnAdd.Text == "&Save")
                        General.Load_Combo(cmbGRNNo, "Select DcId,DcNo from DcSubConIncoming D Where D.SCNNo is null Order by D.DcNo");
                    else
                        General.Load_Combo(cmbGRNNo, "Select DcId,DcNo from DcSubConIncoming D Order by D.DcNo");
                }
            }

            //{
            //    DataTable table;
            //    string PONo = "";
            //    if (cmbParty.SelectedIndex >= 0)
            //    {

            // //General.Load_ComboBox_DispNValue("select * from LabPO where CustId= " + cmbParty.SelectedValue + " and PoTallyR=false and cancl= false", cmbPONo, "PONo", "POId");
            //        //txtPaymentTerms.Text = General.Retrieve_Name("Select PayTerm from LabPO where CustId=" + cmbCustId.SelectedValue + "");
            //    }
            //    // unfreeze_controls(true);
            //}
            //{
            //    if (!string.IsNullOrEmpty(cmbParty.Text) && cmbParty.SelectedIndex > -1 && cmbParty.Text != "System.Data.DataRowView")
            //    {

            //       // //DataTable Table = General.Get_DBRec_Details("Select * from LabPO where POId=" + cmbPONo.SelectedValue);
            //       //// Variabl.gCustId = Convert.ToInt16(Table.Rows[0]["CustId"]);
            //       //// Variabl.gSalesLabourCustomer = (Table.Rows[0]["CustName"]).ToString();
            //    }

            //}

        }



        private void btnAddRow_Click(object sender, EventArgs e)
        {
            //if (cmbParty.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "Customer Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
            //    cmbParty.Focus();
            //    return;
            //}
            //if (cmbCurrency.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please Select Currency Type", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
            //    cmbCurrency.Focus();
            //    return;
            //}

            //Variabl.gThisQuoteId = Convert.ToInt32(txtInspectionId.Text.ToString());
            //Variabl.gRefEnquiryIdForQuote = Convert.ToInt32(cmbEnqNo.SelectedValue);
            //Variabl.gRefCurrencyIdForQuote = Convert.ToInt32(cmbCurrency.SelectedValue);

            //Variabl.gGridAddOrUpdate = true;
            //Variabl.gGridSlNo = dGridDetails.Rows.Count;
            //chfrmQuatationGridDetails1.cmbPartNo.Enabled = true;
            //chfrmQuatationGridDetails1.StartPosition = FormStartPosition.CenterParent;
            //chfrmQuatationGridDetails1.ShowDialog(this);
            //if (chfrmQuatationGridDetails1.ItemCode > 0)
            //{
            //    Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);

            //}
        }



        protected internal void Add_Or_Update_Row_Grid(DataTable dGridTable)
        {
           
               
               
            
            //DataTable Table = null;
            //// int n;
            //DataColumnCollection columns = dGridTable.Columns;
            //Table = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemId = " + chfrmQuatationGridDetails1.ItemCode);
            //DataRow dRow;
            //if (Variabl.gGridAddOrUpdate == true)
            //{
            //    // Add Values to the new row ...
            //    dRow = dGridTable.NewRow();
            //}
            //else
            //{
            //    dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            //}
            //dRow["QuoteId"] = txtInspectionId.Text;
            //dRow["ItemId"] = chfrmQuatationGridDetails1.cmbPartNo.SelectedValue;
            //dRow["SlNo"] = chfrmQuatationGridDetails1.SlNo;
            //if (columns.Contains("ItemCode") == false)
            //{
            //    dGridTable.Columns.Add("ItemCode");
            //    //dGridTable.Columns.Add("ItemName");

            //}//
            ////dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            //dRow["ItemCode"] = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + chfrmQuatationGridDetails1.ItemCode + " ");
            //if (columns.Contains("ItemName") == false)
            //{
            //    //dGridTable.Columns.Add("ItemCode");
            //    dGridTable.Columns.Add("ItemName");

            //}
            ////dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            //dRow["ItemName"] = General.Retrieve_Name("Select ItemName from EnquiryItem Where ItemId = " + chfrmQuatationGridDetails1.ItemCode + " ");
            //dRow["UOM"] = General.Retrieve_Name("Select MeasureUnit from EnquiryItem Where ItemId = " + chfrmQuatationGridDetails1.ItemCode + " ");
            //dRow["Qty"] = chfrmQuatationGridDetails1.Qty;
            //dRow["Rate"] = chfrmQuatationGridDetails1.Rate;
            //dRow["Remarks"] = chfrmQuatationGridDetails1.Remarks;
            //dRow["ImportCurrencyVal"] = chfrmQuatationGridDetails1.ImportExchangeVal;
            //dRow["ExportCurrencyVal"] = chfrmQuatationGridDetails1.ExportExchangeVal;
            //if (columns.Contains("Amount") == false)
            //{
            //    dGridTable.Columns.Add("Amount");
            //}
            //dRow["Amount"] = chfrmQuatationGridDetails1.Amount;
            //if (Variabl.gGridAddOrUpdate == true)
            //{
            //    dGridTable.Rows.Add(dRow);
            //}
            //dGridDetails.DataSource = dGridTable;
        
            
            }

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            //Variabl.gQuotationId = Convert.ToInt32(txtInspectionId.Text);
            //Variabl.gSalesEnquiryId = Convert.ToInt32(cmbEnqNo.SelectedValue);

            //Variabl.gThisQuoteId = Convert.ToInt32(txtInspectionId.Text.ToString());
            //Variabl.gRefEnquiryIdForQuote = Convert.ToInt32(cmbEnqNo.SelectedValue);
            //Variabl.gRefCurrencyIdForQuote = Convert.ToInt32(cmbCurrency.SelectedValue);

            //if (dGridDetails.CurrentRow.Index < 0)
            //{
            //    MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            //    return;
            //}
            //Variabl.gGridAddOrUpdate = false; //Only Updating Row
            //Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;
            //Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            //Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
            //chfrmQuatationGridDetails1.cmbPartNo.Enabled = false;
            //chfrmQuatationGridDetails1.SlNo = Variabl.gGridSlNo;
            //chfrmQuatationGridDetails1.ItemCode = Convert.ToInt32(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["ItemId"].Value);
            ////chfrmQuatationGridDetails1.CmbItemName.Text = this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["ItemName"].Value.ToString();
            ////chfrmQuatationGridDetails1.cmbUOM.Text = this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["UOM"].Value.ToString();
            //chfrmQuatationGridDetails1.UnitPrice = Convert.ToDouble(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Rate"].Value);
            //chfrmQuatationGridDetails1.Amount = Convert.ToDouble(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Amount"].Value);
            //chfrmQuatationGridDetails1.Remarks = this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Remarks"].Value.ToString();
            //chfrmQuatationGridDetails1.Qty = Convert.ToDouble(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Qty"].Value);
            //chfrmQuatationGridDetails1.StartPosition = FormStartPosition.CenterParent;
            //chfrmQuatationGridDetails1.ShowDialog(this);

            //if (chfrmQuatationGridDetails1.ItemCode > 0)
            //{
            //    Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
            //}
        }


        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            clsQuotation objQuotation = new clsQuotation();
            //  clsPurchPO objPurchPO = new clsPurchPO();
           // Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();
            //Variabl.gQuotationId = txtQuotationNo.Text.Trim();
            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {
                if (dGridDetails.CurrentRow.Index > -1)
                {
                    DeleteRowUpdate((DataTable)dGridDetails.DataSource);
                    DeleteRow_flag = true;
                }
            }

        }
        private void DeleteRowUpdate(DataTable dGridDtailT)
        {
            clsPurchPO objPurchPO = new clsPurchPO();
            //General.Insert_Update_Delete("Delete from purchposub where POId = " + Variabl.gPOId + " and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
            DataRow dRow;
            dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            int Index = Convert.ToInt32(dGridDetails.CurrentRow.Index);
            dGridDtailT.Rows.RemoveAt(Index);
            dGridDetails.DataSource = dGridDtailT;
        }
        private bool check_For_Duplication()
        {
            string strQuery;
            int CurrentYear1 = 0;
            int CurrentYear2 = 0;
            CurrentYear1 = General.get_FinYear(dtpGRNDate.Value);
            CurrentYear2 = CurrentYear1 + 1;
            //DONE FOR AUTO NO For EVERY YEAR
            strQuery = "select * from InwardInspection where InsNo='" + (txtInspectionNo.Text).Replace("'", "''") + "' and InsDate between '4/1/" + CurrentYear1.ToString() + "' and '3/31/" + CurrentYear2.ToString() + " 23:59' and Id <>" + (txtInspectionId.Text);
            //DONE FOR CONTINUOUS No. EVERY YEAR
            //strQuery = "select * from quote where QuoteNo='" + (txtQuotationNo.Text).Replace("'", "''") + "' and QuoteId <>" + (txtQuotationNo.Text);
            if (General.Chk_Rec_Exist(strQuery) == true)
                return true;
            else
                return false;
        }









        private void dGridDetails_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            //if (dGridDetails.CurrentCell.ColumnIndex == 5)
            //{
            //    DialogResult res = MessageBox.Show(Form.ActiveForm, "Item does not exist. Do you want to create? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            //    if (res == DialogResult.Yes)
            //    {
            //        FrmItem chFrmItem = new FrmItem();
            //        chFrmItem.StartPosition = FormStartPosition.CenterScreen;
            //        chFrmItem.ShowDialog();

            //    }
            //}

            //if (dGridDetails.CurrentCell.ColumnIndex > 5)
            //{
            //    if (Convert.ToDouble(dGridDetails.Rows[e.RowIndex].Cells[e.ColumnIndex].Value) > 0)
            //    {
            //        if (Convert.ToDouble(dGridDetails.Rows[e.RowIndex].Cells[e.ColumnIndex].Value) > (Convert.ToDouble(dGridDetails.Rows[e.RowIndex].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[e.RowIndex].Cells["HighTolerance"].Value)))
            //        {
            //            dGridDetails.CurrentCell.Style.BackColor = Color.IndianRed;
            //        }

            //        if (Convert.ToDouble(dGridDetails.Rows[e.RowIndex].Cells[e.ColumnIndex].Value) < (Convert.ToDouble(dGridDetails.Rows[e.RowIndex].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[e.RowIndex].Cells["LowTolerance"].Value)))
            //        {
            //            dGridDetails.CurrentCell.Style.BackColor = Color.IndianRed;
            //        }
            //    }
            //}
            
        }



        private void cmbSource_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbSource.SelectedIndex) == 0 )
            {
                lblParty.Text = "*Vendor:";
                General.Load_Combo(cmbParty, "Select Distinct(V.VendId),V.VendName from Vendor V,Purchase P,PurchaseSub PS Where V.VendId=P.VendId and P.GRNNo is not null and PS.SCNPurchaseId=0 and PS.InvId=P.InvId");
                CmbCustWoro.Enabled = false;
            }
            else if (Convert.ToInt32(cmbSource.SelectedIndex) == 1)
            {
                lblParty.Text = "*Customer:";
                General.Load_Combo(cmbParty, "Select Distinct(C.CustId),C.CustName from Customer C,DcIncoming D,dcincomingsub DS Where C.CustId=D.CustId and DS.InwardInspectionId = 0 and DS.DcId = D.DcId and D.SCNNo is null Order by C.CustName");
                CmbCustWoro.Enabled = true;
            }
            else if ( Convert.ToInt32(cmbSource.SelectedIndex) == 2) // change for subcontract accordingly
            {
                lblParty.Text = "*Supplier:";
                General.Load_Combo(cmbParty, "Select V.VendId,V.VendName from Vendor V,Purchase P Where V.VendId=P.VendId and P.GRNNo is not null and P.SCNPurchaseId=0");
                //General.Load_Combo(cmbParty, "select * from storeadd order by PrepBy");
            }
        }

        private void cmbGRNNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbSource.SelectedIndex) == 0)
            {
                dtpGRNDate.Value = General.Retrieve_Date("Select GRNDate from Purchase Where DcNo=" + cmbGRNNo.SelectedValue);
                txtPONo.Text = General.Retrieve_Name("Select PO.PONo  from Purchase PS,purchpo PO Where PO.POId = PS.PONo and PS.InvId=" + cmbGRNNo.SelectedValue);
                txtGRNo.Text = General.Retrieve_Name("select GRNNo from purchase where InvId = "+ cmbGRNNo.SelectedValue + " ").ToString();
                if (General.Retrieve_Id(" select CategoryCode from category where CategoryName Like '%RAW MATERIAL%'") == General.Retrieve_Id(" select distinct(CategoryCode) from  item where ItemId in (select ItemId from purchasesub where InvId =" + cmbGRNNo.SelectedValue + ")"))
                {
                    if (btnAdd.Text == "&Save")
                        General.Load_Combo(cmbPartNo, "Select I.ItemId,I.ItemCode from PurchaseSub PS,Item I Where PS.ForPartId=I.ItemId and  PS.InwardInspectionId = 0 and PS.InvId =" + cmbGRNNo.SelectedValue);
                    else
                        General.Load_Combo(cmbPartNo, "Select I.ItemId,I.ItemCode from PurchaseSub PS,Item I Where PS.ForPartId=I.ItemId and PS.InwardInspectionId= " + Convert.ToInt32(txtInspectionId.Text) + " and PS.InvId =" + cmbGRNNo.SelectedValue);
                    //General.Load_Combo(cmbPartNo, "Select PS.ItemId,I.ItemCode from PurchaseSub PS,Item I Where PS.ItemId=I.ItemId and PS.SCNPurchaseId=0 and PS.InvId =" + cmbGRNNo.SelectedValue);
                }
                else
                {
                    if (btnAdd.Text == "&Save")
                        General.Load_Combo(cmbPartNo, "Select I.ItemId,I.ItemCode from PurchaseSub PS,Item I Where PS.ItemId=I.ItemId and PS.InwardInspectionId=0 and PS.InvId =" + cmbGRNNo.SelectedValue);
                    else
                        //General.Load_Combo(cmbPartNo, "Select I.ItemId,I.ItemCode from PurchaseSub PS,Item I Where PS.ItemId=I.ItemId and PS.InwardInspectionId= " + Convert.ToInt32(txtInspectionId.Text) + " and PS.InvId =" + cmbGRNNo.SelectedValue);
                        General.Load_Combo(cmbPartNo, "Select I.ItemId,I.ItemCode from PurchaseSub PS,Item I Where PS.ItemId=I.ItemId and  PS.InvId =" + cmbGRNNo.SelectedValue);
                }
            }
            else if (Convert.ToInt32(cmbSource.SelectedIndex) == 1)
            {
                dtpGRNDate.Value = General.Retrieve_Date("Select DcDate from DcIncoming Where DcId=" + cmbGRNNo.SelectedValue);
                txtPONo.Text = General.Retrieve_Name("Select PONo from DcIncoming  Where DcId=" + cmbGRNNo.SelectedValue);
                txtGRNo.Text = General.Retrieve_Id("Select GRNo from DcIncoming  Where DcId = " + cmbGRNNo.SelectedValue + "").ToString();


                if (btnAdd.Text == "&Save")
                    General.Load_Combo(cmbPartNo, "Select distinct(I.ItemId),I.ItemCode from DcIncomingSub DI,Item I Where QtyIN >0 and DI.InwardInspectionId = 0 and DI.DcId = " + cmbGRNNo.SelectedValue + " and DI.ForPartId = I.ItemId ");
                else
                    //General.Load_Combo(cmbPartNo, "Select I.ItemId,I.ItemCode from DcIncomingSub DI,Item I Where DI.ForPartId = I.ItemId and DI.InwardInspectionId = " + Convert.ToInt32(txtInspectionId.Text) + " and DI.DcId =" + cmbGRNNo.SelectedValue);
                    General.Load_Combo(cmbPartNo, "Select I.ItemId,I.ItemCode from DcIncomingSub DI,Item I Where DI.ForPartId = I.ItemId  and DI.DcId =" + cmbGRNNo.SelectedValue);

            }
            else if (Convert.ToInt32(cmbSource.SelectedIndex) == 2)
            {
                dtpGRNDate.Value = General.Retrieve_Date("Select DcDate from DcSubConIncoming Where DcId=" + cmbGRNNo.SelectedValue);
                txtPONo.Text = General.Retrieve_Name("Select PONo from DcSubConIncoming Where DcId=" + cmbGRNNo.SelectedValue);
                General.Load_Combo(cmbPartNo, "Select DI.ItemId,I.ItemCode from DcSubConIncomingSub DI,Item I Where DI.ItemId=I.ItemId and DI.DcId =" + cmbGRNNo.SelectedValue);
            }

        }

        private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbPartNo.SelectedValue) > 0)
            {
                //if (txtRangeFrom.Text==""& txtRangeTo.Text=="")
                //{
                //    MessageBox.Show(Form.ActiveForm, "Please enter valid range using seperator '-' ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                //    return;
                //}

                int CategoryCode = General.Retrieve_Id("Select CategoryCode from Item Where ItemId=" + cmbPartNo.SelectedValue);
                txtCategory.Text = General.Retrieve_Name("Select CategoryName from Category Where CategoryCode = " + CategoryCode);
                txtPartName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId=" + cmbPartNo.SelectedValue);


                txtCompRefCode.Text = General.Retrieve_Name("Select CompRefNo from Item Where ItemId=" + cmbPartNo.SelectedValue);

                //int CategoryCode = General.Retrieve_Id("select I.CategoryCode from item ItemId = " + cmbPartNo.SelectedValue + " and PS.InvId = " + cmbGRNNo.SelectedValue + " " );
                //txtCategory.Text = General.Retrieve_Name("Select CategoryName from Category Where CategoryCode = " + CategoryCode);
                //txtPartName.Text = General.Retrieve_Name("select I.ItemName from item I,purchasesub PS,purchase P where PS.InvId = P.InvId and I.ItemId = PS.ForPartId and PS.ItemId = " + cmbPartNo.SelectedValue + " and PS.InvId = " + cmbGRNNo.SelectedValue + " ");
                //txtCompRefCode.Text = General.Retrieve_Name("select I.CompRefNo from item I,purchasesub PS,purchase P where PS.InvId = P.InvId and I.ItemId = PS.ForPartId and PS.ItemId = " + cmbPartNo.SelectedValue + " and PS.InvId = " + cmbGRNNo.SelectedValue + " ");
                //int PartId = General.Retrieve_Id("Select RefRawMaterialSpecId from Item Where ItemId ="+ cmbPartNo.SelectedValue + " ");
                int RMId = Convert.ToInt32(cmbRMShape.SelectedValue);



                if (Convert.ToInt32(cmbSource.SelectedIndex) == 0 )
                {
                    if (CategoryCode == 18)
                    {
                        lblInstrumentType.Text = General.Retrieve_Name("Select IT.Description from Instrument_Type IT,Item I,Instrument_Details ID Where" +
                            " ID.ItemId=I.ItemId and ID.InstrumentTypeId=IT.Id and I.ItemId=" + cmbPartNo.SelectedValue);
                        lblInstrumentType.Visible = true;
                    }
                    else
                    {
                        lblInstrumentType.Visible = false;
                    }
                    if (btnAdd.Text == "&Save")
                    {
                        General.Load_Combo1(cmbBatchNo, "Select distinct(BatchNo) from purchaseSub Where InvId=" + cmbGRNNo.SelectedValue + " and InwardInspectionId=0 and ForPartId=" + cmbPartNo.SelectedValue);
                    }
                    else
                    {
                        General.Load_Combo1(cmbBatchNo, "Select BatchNo from purchaseSub Where InvId=" + cmbGRNNo.SelectedValue + " and InwardInspectionId= " + Convert.ToInt32(txtInspectionId.Text) + " and ForPartId=" + cmbPartNo.SelectedValue);
                    }
                    if (Convert.ToInt32(cmbRMShape.SelectedValue) == 0)
                    {
                        if (txtCategory.Text == "COMPONENT")
                        {
                            General.Load_Combo(cmbRMShape, "Select I.ItemId, I.ItemCode from Item I, ItemRMDetails IRD Where I.ItemId=IRD.RMId and IRD.RefCompId=" + cmbPartNo.SelectedValue);
                        }
                        else if (txtCategory.Text == "RAW MATERIAL")
                        {
                            General.Load_Combo(cmbRMShape, "Select I.ItemId, I.ItemCode from Item I, ItemRMDetails IRD Where I.ItemId=IRD.RMId and IRD.RefCompId=" + cmbPartNo.SelectedValue);
                        }
                    }
                    if (General.Retrieve_Id(" select CategoryCode from category where CategoryName Like '%RAW MATERIAL%'") == General.Retrieve_Id(" select CategoryCode from  item where ItemId = " + cmbPartNo.SelectedValue + " "))
                    {
                        txtGRNQty.Text = General.Retrieve_Name("Select QtyDN from purchaseSub Where InvId=" + cmbGRNNo.SelectedValue + " and ForPartId = " + cmbPartNo.SelectedValue);
                       
                    }
                    else
                    {
                        txtGRNQty.Text = General.Retrieve_Name("Select QtyDN from purchaseSub Where   InvId=" + cmbGRNNo.SelectedValue + " and ItemId = " + cmbPartNo.SelectedValue);
                        //txtCompRefCode.Text = General.Retrieve_Name("Select I.CompRefNo from Item I,purchaseSub PS Where I.ItemId = PS.ForPartId and PS.InvId=" + cmbGRNNo.SelectedValue + " and PS.ItemId = " + cmbPartNo.SelectedValue);
                        txtCompRefCode.Text = General.Retrieve_Name("Select I.CompRefNo from Item I Where I.ItemId = " + cmbPartNo.SelectedValue);

                    }
                       
                    Load_Grid(Convert.ToInt32(cmbPartNo.SelectedValue), RMId);

                }
                else if (Convert.ToInt32(cmbSource.SelectedIndex) == 1)
                {

                     CategoryCode = General.Retrieve_Id("Select CategoryCode from Item Where ItemId=" + cmbPartNo.SelectedValue);
                    txtCategory.Text = General.Retrieve_Name("Select CategoryName from Category Where CategoryCode = " + CategoryCode);
                    txtPartName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId=" + cmbPartNo.SelectedValue);
                    txtCompRefCode.Text = General.Retrieve_Name("Select CompRefNo from Item Where ItemId=" + cmbPartNo.SelectedValue);
                    //RMId = General.Retrieve_Id("Select I.RawMaterialId from item I,dcincomingsub DCS,dcincoming DC where DCS.DcId = DC.DcId and I.ItemId = DCS.ForPartId and DCS.ForPartId = " + cmbPartNo.SelectedValue + " and DC.DcId = " + cmbGRNNo.SelectedValue + " ");

                    if (btnAdd.Text == "&Save")
                        General.Load_Combo1(cmbBatchNo, "Select distinct(BatchNo) from DcIncomingSub Where DcId=" + cmbGRNNo.SelectedValue + " and QtyIN > 0 and InwardInspectionId = 0 and ForPartId =" + cmbPartNo.SelectedValue);
                    else
                        General.Load_Combo1(cmbBatchNo, "Select BatchNo  from DcIncomingSub Where DcId=" + cmbGRNNo.SelectedValue + " and QtyIN > 0 and  InwardInspectionId = " + Convert.ToInt32(txtInspectionId.Text) + " and ForPartId=" + cmbPartNo.SelectedValue);

                    if (txtCategory.Text == "COMPONENT" & cmbRMShape.SelectedValue == null)
                    {
                        General.Load_Combo(cmbRMShape, "Select I.ItemId, I.ItemCode from Item I, ItemRMDetails IRD Where I.ItemId=IRD.RMId and IRD.RefCompId=" + cmbPartNo.SelectedValue);
                    }

                    txtGRNQty.Text = General.Retrieve_Name("Select sum(QtyIn) from DcIncomingSub Where DcId=" + cmbGRNNo.SelectedValue + " and ForPartId =" + cmbPartNo.SelectedValue);
                    Load_Grid(Convert.ToInt32(cmbPartNo.SelectedValue), RMId);

                }

                txtRangeFrom.Text = "0";
                txtRangeTo.Text = "0";
                btnAddColumns_Click(sender, e);

                

                
            }
        }

       

        private void Load_Grid(int ForPartId, int RMId)
        {

            //dGridDetails.DataSource = null;
            DataTable Table;
            string tQuery = "";

            if (txtCategory.Text.IndexOf("RAW MATERIAL", StringComparison.OrdinalIgnoreCase) >= 0 | txtCategory.Text.IndexOf("Component", StringComparison.OrdinalIgnoreCase) >= 0)
            {



                //Table = General.Get_DBRec_Details("Select IQPS.SlNo,IQPS.Characteristics,IQPS.RequiredParameters,IQPS.HighTolerance,IQPS.LowTolerance,IQPS.UOM " +
                //    ",IQPS.MethodOfInspection from InwardQualityPlanSub IQPS,InwardQualityPlan IQP  Where IQP.Id = IQPS.ID and IQP.ItemId=" + ItemId);


                //if (Convert.ToInt32(cmbSource.SelectedIndex) == 0)
                //{
                    tQuery = "Select IQPS.SlNo,IQPS.Characteristics,IQPS.RequiredParameters,IQPS.HighTolerance,IQPS.LowTolerance,IQPS.UOM " +
                      ",IQPS.MethodOfInspection,IQPS.InstrumentId  as InstrumentId from InwardQualityPlanSub IQPS,InwardQualityPlan IQP  Where IQP.Id = IQPS.ID and IQP.ItemId=" + ForPartId + " and IQP.RawMaterialId = " + RMId;



                    //Table = General.Get_DBRec_Details("Select IQPS.SlNo,IQPS.Characteristics,IQPS.RequiredParameters,IQPS.HighTolerance,IQPS.LowTolerance,IQPS.UOM " +
                    //    ",IQPS.MethodOfInspection from InwardQualityPlanSub IQPS,InwardQualityPlan IQP  Where IQP.Id = IQPS.ID and IQP.ItemId=" + ItemId + " and IQP.RawMaterialId = " + RawMaterialId + " ");

                //}
                //else if (Convert.ToInt32(cmbSource.SelectedIndex) == 1)
                //{

                //    tQuery = "Select IQPS.SlNo,IQPS.Characteristics,IQPS.RequiredParameters,IQPS.HighTolerance,IQPS.LowTolerance,IQPS.UOM " +
                //   ",IQPS.MethodOfInspection,IQPS.InstrumentId  as InstrumentId from InwardQualityPlanSub IQPS,InwardQualityPlan IQP  Where IQP.Id = IQPS.ID and IQP.ItemId =" + ForPartId;



                //    //Table = General.Get_DBRec_Details("Select IQPS.SlNo,IQPS.Characteristics,IQPS.RequiredParameters,IQPS.HighTolerance,IQPS.LowTolerance,IQPS.UOM " +
                //    //",IQPS.MethodOfInspection from InwardQualityPlanSub IQPS,InwardQualityPlan IQP  Where IQP.Id = IQPS.ID and IQP.RawMaterialId =" + ItemId + " and IQP.ItemId = " + RawMaterialId + " ");



                //}

                Table = General.Get_DBRec_Details(tQuery);


                DataColumnCollection columns = Table.Columns;

                
                if (columns.Contains("InstrumentType") == false)
                {
                    Table.Columns.Add("InstrumentType");

                }
                if (columns.Contains("InstrumentUsed") == false)
                {
                    Table.Columns.Add("InstrumentUsed");
                }
                if (columns.Contains("InstrumentSlNo") == false)
                {
                    Table.Columns.Add("InstrumentSlNo");
                }

                DataRow FirstRow = Table.NewRow();
                //FirstRow[0] = "0";
                //int RMId=General.Retrieve_Id("select ItemId from purchasesub where InvId = "+ cmbGRNNo .SelectedValue+ " and BatchNo ="++" and ForPartId =  =" + ForPartId);
                //General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + RMId);
                //FirstRow["Characteristics"] = General.Retrieve_Name("Select itemcode from item where itemid = (select RMId from ItemRMDetails Where RefCompId = " + ForPartId +")");
                FirstRow["Characteristics"] = General.Retrieve_Name("Select itemcode from item where itemid = " + Convert.ToInt32(cmbRMShape.SelectedValue));
                FirstRow["RequiredParameters"] = "0";
                FirstRow["HighTolerance"] = "0";
                FirstRow["LowTolerance"] = "0";
                FirstRow["InstrumentUsed"] = "0";
                FirstRow["InstrumentSlNo"] = "0";
                FirstRow["InstrumentType"] = "";
                Table.Rows.InsertAt(FirstRow, 0);

                dGridDetails.DataSource = Table;

                //for (int i = 0; i < dGridDetails.Rows.Count; i++)
                //{
                //    DataGridViewComboBoxCell cbCell = dGridDetails.Rows[i].Cells["InstrumentUsed"] as DataGridViewComboBoxCell;
                //    DataTable SlNoTable = General.Get_DBRec_Details("select I.ItemId,I.ItemCode from Item I,Instrument_SlNo_Details ISD  where I.Hide=false and I.ItemId=ISD.ItemId order by ItemCode");
                //    cbCell.DataSource = SlNoTable;
                //    cbCell.DisplayMember = "ItemCode";
                //    cbCell.ValueMember = "ItemId";
                //}

                //General.Load_GridCombo(InstrumentSlNo, "select I.ItemId,I.ItemCode from Item I,Instrument_SlNo_Details ISD  where I.Hide=false and I.ItemId=ISD.ItemId order by ItemCode");
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    if(dGridDetails.Rows[i].Cells["InstrumentId"].Value != null && dGridDetails.Rows[i].Cells["InstrumentId"].Value.ToString() != "")
                    {
                        dGridDetails.Rows[i].Cells["InstrumentUsed"].Value = General.Retrieve_Name("select Code from instrument_type where Id = " + Convert.ToInt32(dGridDetails.Rows[i].Cells["InstrumentId"].Value) + " ");
                        //dGridDetails.Rows[i].Cells["InstrumentType"].Value = General.Retrieve_Name("Select Description from instrument_type Where Id=" + Convert.ToInt32(dGridDetails.Rows[i].Cells["InstrumentId"].Value));

                        DataGridViewComboBoxCell cbCell = dGridDetails.Rows[i].Cells["InstrumentSlNo"] as DataGridViewComboBoxCell;
                        DataTable SlNoTable = General.Get_DBRec_Details("select I.ItemId as ItemId,I.ItemCode as ItemCode from instrument_details ID,Item I  where ID.ItemId = I.ItemId and ID.InstrumentTypeId = " +
                        Convert.ToInt32(dGridDetails.Rows[i].Cells["InstrumentId"].Value) + " order by I.ItemCode");

                        cbCell.DataSource = SlNoTable;
                        cbCell.DisplayMember = "ItemCode";
                        cbCell.ValueMember = "ItemId";

                    }
                    else
                    {
                        dGridDetails.Rows[i].Cells["InstrumentId"].Value = 0.ToString();
                    }
                    //dGridDetails.Rows[i].Cells["InstrumentUsed"].Value = General. Retrieve_Name("select I.ItemCode from Item where I.ItemId = " + Convert.ToInt32 (dGridDetails.Rows[i].Cells["InstrumentId"].Value) + " ");




                }



                if (dGridDetails.Columns.Count > 12)
                {
                    int NoOfColumns = dGridDetails.Columns.Count - 12;
                    int i = 12;
                    for (int j = 1; j <= NoOfColumns; j++)
                    {
                        dGridDetails.Columns.RemoveAt(dGridDetails.Columns.Count - 1);
                        //i++;
                    }
                }



            }

            //Jagannath 23/11/2020
            //If inspection is for other than raw material and component, no need of Inward Qulity plan, load grid directly with following parameters in code
            //if (txtCategory.Text.IndexOf("Instrument", StringComparison.OrdinalIgnoreCase) >= 0 | txtCategory.Text.IndexOf("Gauges", StringComparison.OrdinalIgnoreCase) >= 0
            //    | txtCategory.Text.IndexOf("Tools", StringComparison.OrdinalIgnoreCase) >= 0 | txtCategory.Text.IndexOf("Market", StringComparison.OrdinalIgnoreCase) >= 0
            //    | txtCategory.Text.IndexOf("Consumable", StringComparison.OrdinalIgnoreCase) >= 0 | txtCategory.Text.IndexOf("ACCESSORIES", StringComparison.OrdinalIgnoreCase) >= 0
            //    | txtCategory.Text.IndexOf("Hardware", StringComparison.OrdinalIgnoreCase) >= 0)
            if (txtCategory.Text.IndexOf("RAW MATERIAL", StringComparison.OrdinalIgnoreCase) < 0 & txtCategory.Text.IndexOf("Component", StringComparison.OrdinalIgnoreCase) < 0)
            {
                DataTable dGridTable = General.Grid_to_Table(dGridDetails);
                //dGridDetails.DataSource = null;
                dGridDetails.Columns["RequiredParameters"].Visible = false;
                dGridDetails.Columns["InstrumentUsed"].Visible = false;
                dGridDetails.Columns["InstrumentSlNo"].Visible = false;
                dGridDetails.Columns["InstrumentType"].Visible = false;
                dGridDetails.Columns["HighTolerance"].Visible = false;
                dGridDetails.Columns["LowTolerance"].Visible = false;
                dGridDetails.Columns["UOM"].Visible = false;
                dGridDetails.Columns["MethodOfInspection"].Visible = false;

                //Add Rows with predifined Characteristicks
                DataRow dRow1, dRow2, dRow3;
                int SlNo = 1;
                if (txtCategory.Text.IndexOf("Instrument", StringComparison.OrdinalIgnoreCase) >= 0 | txtCategory.Text.IndexOf("Gauges", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    dRow1 = dGridTable.NewRow();
                    dRow1["SlNo"] = SlNo.ToString();
                    SlNo = SlNo + 1;
                    dRow1["Characteristics"] = "Calibration Certificate";
                    dRow1["RequiredParameters"] = "0";
                    dRow1["InstrumentUsed"] = "0";
                    dRow1["InstrumentSlNo"] = "0";
                    dRow1["HighTolerance"] = "0";
                    dRow1["LowTolerance"] = "0";
                    dRow1["InstrumentSlNoId"] = "0";
                    dRow1["InstrumentId"] = "0";
                    dGridTable.Rows.Add(dRow1);
                }

                dRow2 = dGridTable.NewRow();
                dRow2["SlNo"] = SlNo.ToString();
                SlNo = SlNo + 1;
                dRow2["Characteristics"] = "Instrument Acceptance";
                dRow2["RequiredParameters"] = "0";
                dRow2["InstrumentUsed"] = "0";
                dRow2["InstrumentSlNo"] = "0";
                dRow2["HighTolerance"] = "0";
                dRow2["LowTolerance"] = "0";
                dRow2["InstrumentSlNoId"] = "0";
                dRow2["InstrumentId"] = "0";

                dGridTable.Rows.Add(dRow2);

                dRow3 = dGridTable.NewRow();
                dRow3["SlNo"] = SlNo.ToString();
                SlNo = SlNo + 1;
                dRow3["Characteristics"] = "As per PO Specification";
                dRow3["RequiredParameters"] = "0";
                dRow3["InstrumentUsed"] = "0";
                dRow3["InstrumentSlNo"] = "0";
                dRow3["HighTolerance"] = "0";
                dRow3["LowTolerance"] = "0";
                dRow3["InstrumentSlNoId"] = "0";
                dRow3["InstrumentId"] = "0";
                dGridTable.Rows.Add(dRow3);

                dGridDetails.DataSource = dGridTable;
            }
            //End of Jagannath 23/11/2020
            else
            {
                dGridDetails.Columns["RequiredParameters"].Visible = true;
                //if ((dGridDetails.Columns["InstrumentUsed"].Visible = false) == false)
                //{
                //    dGridDetails.Columns["InstrumentUsed"].Visible = true;
                //    dGridDetails.Columns["InstrumentSlNo"].Visible = true;
                //    dGridDetails.Columns["InstrumentType"].Visible = true;
                //}

                dGridDetails.Columns["HighTolerance"].Visible = true;
                dGridDetails.Columns["LowTolerance"].Visible = true;
                dGridDetails.Columns["UOM"].Visible = true;
                dGridDetails.Columns["MethodOfInspection"].Visible = true;
            }
        }

        private void Add_Column_Range()
        {
           

            int CategoryCode = 0;
            CategoryCode = General.Retrieve_Id("Select CategoryCode from Item where ItemId = " + cmbPartNo.SelectedValue);
            //if (CategoryCode != 1 & CategoryCode != 2)
            //{
                if (dGridDetails.Columns.Count > 12)
                {
                    int NoOfColumns = dGridDetails.Columns.Count - 12;
                    int i = 12;
                    for (int j = 1; j <= NoOfColumns; j++)
                    {
                        dGridDetails.Columns.RemoveAt(dGridDetails.Columns.Count - 1);
                        //i++;
                    }
                }
            //}

            int StartingSlNo, EndingSlNo;
            StartingSlNo = Convert.ToInt32(txtRangeFrom.Text);
            EndingSlNo = Convert.ToInt32(txtRangeTo.Text);
            //int CategoryCode = 0;
            CategoryCode = General.Retrieve_Id("Select CategoryCode from Item where ItemId = " + cmbPartNo.SelectedValue);

            if (rdbBatch.Checked == true)
            {
                if (CategoryCode != 1 & CategoryCode != 2)  //other that raw material and component
                {
                    DataGridViewComboBoxColumn ComboBoxColumn = new DataGridViewComboBoxColumn();
                    ComboBoxColumn.Name = "Val" + StartingSlNo.ToString(); // Column name
                    ComboBoxColumn.HeaderText = "Part SlNo from  " + StartingSlNo.ToString() + " To " + txtGRNQty.Text + " Value"; 
                    ComboBoxColumn.DataSource = new string[] { "ACCEPTED", "REJECTED", "N/A" };

                    dGridDetails.Columns.Add(ComboBoxColumn);
                }
                else
                {
                    DataGridViewTextBoxColumn MinTextBoxColumn = new DataGridViewTextBoxColumn();
                    MinTextBoxColumn.Name = "MinVal" + StartingSlNo.ToString() ; // Column name
                    MinTextBoxColumn.HeaderText = "Part SlNo from  " + StartingSlNo.ToString() + "To" + txtGRNQty.Text + " Min Value";
                    MinTextBoxColumn.Width = 200;
                    dGridDetails.Columns.Add(MinTextBoxColumn);
                    DataGridViewTextBoxColumn MaxTextBoxColumn = new DataGridViewTextBoxColumn();
                    MaxTextBoxColumn.Name = "MaxVal" + StartingSlNo.ToString(); // Column name
                    MaxTextBoxColumn.HeaderText = "Part SlNo from " + StartingSlNo.ToString() + "To" + txtGRNQty.Text + " Max Value";
                    MaxTextBoxColumn.Width = 200;
                    dGridDetails.Columns.Add(MaxTextBoxColumn);


                }
              }

            if (rdbIndividual.Checked == true || rdbRandom.Checked == true)
            {


                for (int i = StartingSlNo; i <= EndingSlNo; i++)


                {
                    CategoryCode = General.Retrieve_Id("Select CategoryCode from Item where ItemId = " + cmbPartNo.SelectedValue);
                    if (CategoryCode != 1 & CategoryCode != 2)  //other that raw material and component
                    {
                        DataGridViewComboBoxColumn ComboBoxColumn = new DataGridViewComboBoxColumn();
                        ComboBoxColumn.Name = "Val" + i.ToString(); // Column name
                        ComboBoxColumn.HeaderText = "Item" + i.ToString();
                        ComboBoxColumn.DataSource = new string[] { "ACCEPTED", "REJECTED", "N/A" };

                        dGridDetails.Columns.Add(ComboBoxColumn);
                    }
                    else
                    {



                        DataGridViewTextBoxColumn MinTextBoxColumn = new DataGridViewTextBoxColumn();
                        MinTextBoxColumn.Name = "MinVal" + i.ToString(); // Column name
                        MinTextBoxColumn.HeaderText = "Part SlNo " + i.ToString() + " Min Value";
                        MinTextBoxColumn.Width = 200;
                        dGridDetails.Columns.Add(MinTextBoxColumn);
                        DataGridViewTextBoxColumn MaxTextBoxColumn = new DataGridViewTextBoxColumn();
                        MaxTextBoxColumn.Name = "MaxVal" + i.ToString(); // Column name
                        MaxTextBoxColumn.HeaderText = "Part SlNo " + i.ToString() + " Max Value";
                        MaxTextBoxColumn.Width = 200;
                        dGridDetails.Columns.Add(MaxTextBoxColumn);
                    }
                    //DataGridViewTextBoxColumn TextBoxColumn = new DataGridViewTextBoxColumn();
                    //TextBoxColumn.Name = "Val" + i.ToString(); // Column name
                    //TextBoxColumn.HeaderText = "Item" + i.ToString();
                    //dGridDetails.Columns.Add(TextBoxColumn);



                    //InspectionGridDetails.Columns.Add(i.ToString(), typeof(System.Int32));



                }
            }

            if (CategoryCode == 1 || CategoryCode == 2)
            {
                DataGridViewTextBoxColumn TextBoxColumn = new DataGridViewTextBoxColumn();
                TextBoxColumn.Name = "Summary";
                TextBoxColumn.HeaderText = "Summary";
                dGridDetails.Columns.Add(TextBoxColumn);

            }
          



        }

        private void txtAcceptedQty_TextChanged(object sender, EventArgs e)
        {
            if(General.Val(txtGRNQty.Text)< General.Val(txtAcceptedQty.Text))
            {
               
                MessageBox.Show(Form.ActiveForm, "Accepted Qty can not be greater than Inward Qty ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtGRNQty.Focus();
                return;
            }
            if (General.Val(txtAcceptedQty.Text)>=0)
            {
                txtRejectedQty.Text = (General.Val(txtGRNQty.Text) - General.Val(txtAcceptedQty.Text)).ToString();
            }
           
        }

        private void txtRange_Leave(object sender, EventArgs e)
        {
            //for (int i = 6; i < dGridDetails.Columns.Count; i++)
            //{
            //    dGridDetails.Columns.RemoveAt(i);
            //    //InspectionGridDetails.Columns.Add(i.ToString(), typeof(System.Int32));
            //}
            
            //if (txtRangeFrom.Text.Contains('-') == true)
            //{
                //Load_Grid(Convert.ToInt32(cmbPartNo.SelectedValue)); 
        }

        private void btnAddColumns_Click(object sender, EventArgs e)
        {
            //dGridDetails.DataSource = null;
            //cmbPartNo_SelectionChangeCommitted(sender, e);
            if (General.Val(txtRangeTo.Text) > General.Val(txtGRNQty.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Last SlNo can not be more thatn Qty!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
            if ((General.Val(txtRangeTo.Text) - General.Val(txtRangeFrom.Text)) > 50)
            {
                MessageBox.Show(Form.ActiveForm, "System can not generate more than 50 columns. Please try for smaller range!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }

            if (General.Val(txtRangeFrom.Text) > 0 & General.Val(txtRangeTo.Text) > 0)
            {
                Add_Column_Range();
            }
            
               
        }

   
      

        private void dGridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            if (e.Exception.Message == "DataGridViewComboBoxCell value is not valid.")
            {
                //for (int i = 0; i < dGridDetails.Rows.Count; i++)
                //{
                //    string tItemId = dGridDetails.Rows[i].Cells["InstrumentUsed"].Value.ToString();
                //    DataTable table = new DataTable();
                //    table = General.Get_DBRec_Details("select ItemCode,ItemName from Item where ItemId=" + tItemId + "");

                //    if (table.Rows.Count > 0)
                //    {
                //        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                //        //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                //        //dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
                //    }
                //}
                e.ThrowException = false;
            }
        }

        private void rdbBatch_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbBatch.Checked == true)
            {
                txtRangeFrom.Text = "1";
                txtRangeTo.Text = "1";
                txtRangeFrom.ReadOnly = true;
                txtRangeTo.ReadOnly = true;
            }
            else
            {
                txtRangeFrom.Text = "";
                txtRangeTo.Text = "";
                txtRangeFrom.ReadOnly = false;
                txtRangeTo.ReadOnly = false;
            }
        }

        private void chkAcceptQty_CheckStateChanged(object sender, EventArgs e)
        {
            if (chkAcceptQty.Checked == true)
            {
                txtAcceptedQty.ReadOnly = false;
                txtRejectedQty.ReadOnly = false;
                txtReWork.ReadOnly = false;
            }
            else
            {
                txtAcceptedQty.ReadOnly = true;
                txtRejectedQty.ReadOnly = true;
                txtReWork.ReadOnly = true;
            }
        }

        private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            //if (dGridDetails.CurrentCell.ColumnIndex > 5 & dGridDetails.CurrentRow.Index == 0)
            //{
            //    // DataGrid dg = sender as DataGrid;
            //    var currentcell = dGridDetails.CurrentCellAddress;
            //    if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[dGridDetails.CurrentCell.ColumnIndex].Value == "A" |
            //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[dGridDetails.CurrentCell.ColumnIndex].Value == "a")  //A or a
            //    {
            //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[dGridDetails.CurrentCell.ColumnIndex].Value = "Accepted";
            //    }
            //}
        }

        private void dGridDetails_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex >= 9 & e.RowIndex == 0)
            {
                DataGridViewCell cell =dGridDetails.Rows[e.RowIndex].Cells[e.ColumnIndex];
                cell.ToolTipText = "A-ACCEPTED,R-REJECTED,D-DEVIATION,N-N/A";

            }
            //if(dGridDetails.Rows[e.RowIndex].Cells["Summary"])



            //if (e.ColumnIndex > 11 & dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value != null)
            //{
               
            //            int i = e.RowIndex;
            //            double aValue = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Value) ;
            //            double upperLimit = Convert.ToDouble(dGridDetails.Rows[i].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[i].Cells["HighTolerance"].Value);
            //            double LowerLimit = Convert.ToDouble(dGridDetails.Rows[i].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[i].Cells["LowTolerance"].Value);
                      
            //                if ((aValue < LowerLimit) || (aValue > upperLimit) )
            //                {

            //                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[e.ColumnIndex].Style.BackColor = Color.IndianRed;
                               
            //                }

                        
                    

                    
                

            //}




        }

        private void dGridDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dGridDetails.Columns.Contains("Summary") == true)
            {
                if (e.ColumnIndex == dGridDetails.Columns["Summary"].Index)
                {

                    Disp_Summary_For_All_Rows();


                }
            }
        }

        private void dGridDetails_Leave(object sender, EventArgs e)
        {
            //gridvarifecation();
        }

        private void gridvarifecation()
        {

            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)

            {
                int j = 0;
                int StartingSlNo, EndingSlNo;
                StartingSlNo = Convert.ToInt32(txtRangeFrom.Text);
                EndingSlNo = Convert.ToInt32(txtRangeTo.Text);


                for (int a = StartingSlNo; a <= EndingSlNo; a++)
                {
                    string minval = "MinVal" + a.ToString();
                    string maxval = "MaxVal" + a.ToString();


                    double upperLimit = Convert.ToDouble(dGridDetails.Rows[i].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[i].Cells["HighTolerance"].Value);
                    double LowerLimit = Convert.ToDouble(dGridDetails.Rows[i].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[i].Cells["LowTolerance"].Value);
                    if (dGridDetails.Columns.Contains(minval) == true)
                    {

                        if (dGridDetails.Rows[i].Cells[minval].Value != null && dGridDetails.Rows[i].Cells[minval].Value.ToString() != "")
                        {

                            if (dGridDetails.Rows[i].Cells[minval].Value.ToString() == "ACCEPTED" || dGridDetails.Rows[i].Cells[minval].Value.ToString() == "Rejected")
                            {



                                if (dGridDetails.Rows[i].Cells[minval].Value.ToString() == "Rejected")
                                {
                                    dGridDetails.Rows[i].Cells[minval].Style.BackColor = Color.IndianRed;
                                    j++;
                                }
                            }
                            else if ((Convert.ToDouble(dGridDetails.Rows[i].Cells[minval].Value) < LowerLimit) || (Convert.ToDouble(dGridDetails.Rows[i].Cells[minval].Value) > upperLimit))
                            {
                                dGridDetails.Rows[i].Cells[minval].Style.BackColor = Color.IndianRed;
                                j++;

                            }
                        }
                    }
                    if (dGridDetails.Columns.Contains(maxval) == true)
                    {



                        if (dGridDetails.Rows[i].Cells[maxval].Value != null && dGridDetails.Rows[i].Cells[maxval].Value.ToString() != "")
                        {

                            if (dGridDetails.Rows[i].Cells[maxval].Value.ToString() == "ACCEPTED" || dGridDetails.Rows[i].Cells[maxval].Value.ToString() == "Rejected")
                            {
                                if (dGridDetails.Rows[i].Cells[maxval].Value.ToString() == "Rejected")
                                {
                                    dGridDetails.Rows[i].Cells[maxval].Style.BackColor = Color.IndianRed;
                                    j++;
                                }
                            }
                            else if ((Convert.ToDouble(dGridDetails.Rows[i].Cells[maxval].Value) < LowerLimit) || (Convert.ToDouble(dGridDetails.Rows[i].Cells[maxval].Value) > upperLimit))
                            {

                                dGridDetails.Rows[i].Cells[maxval].Style.BackColor = Color.IndianRed;
                                j++;

                            }

                        }
                    }




                }
                if (j > 0)
                {
                    dGridDetails.Rows[i].Cells["Summary"].Value = "REJECTED";
                    dGridDetails.Rows[i].Cells["Summary"].Style.BackColor = Color.IndianRed;

                }
                else
                {
                    if (dGridDetails.Columns.Contains("Summary") == true)
                    {
                        dGridDetails.Rows[i].Cells["Summary"].Value = "ACCEPTED";
                        dGridDetails.Rows[i].Cells["Summary"].Style.BackColor = Color.White;
                    }


                }




            }


        }

        private void Check_Cell_For_Accepted_Or_Rejected()
        {

            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            {
                int j = 0;
                int StartingSlNo, EndingSlNo;
                StartingSlNo = Convert.ToInt32(txtRangeFrom.Text);
                EndingSlNo = Convert.ToInt32(txtRangeTo.Text);


                //for (int a = StartingSlNo; a <= EndingSlNo; a++)
                //{
                string minval = "MinVal";// +a.ToString();
                string maxval = "MaxVal";// +a.ToString();


                    double upperLimit = Convert.ToDouble(dGridDetails.Rows[i].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[i].Cells["HighTolerance"].Value);
                    double LowerLimit = Convert.ToDouble(dGridDetails.Rows[i].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[i].Cells["LowTolerance"].Value);
                    if (dGridDetails.CurrentCell.ColumnIndex>=12)
                    {

                        if (dGridDetails.Rows[i].Cells[minval].Value != null && dGridDetails.Rows[i].Cells[minval].Value.ToString() != "")
                        {


                            if (dGridDetails.Rows[i].Cells[minval].Value.ToString() == "Rejected")
                            {
                                dGridDetails.Rows[i].Cells[minval].Style.BackColor = Color.IndianRed;
                                j++;
                            }
                            else if ((Convert.ToDouble(dGridDetails.Rows[i].Cells[minval].Value) < LowerLimit) || (Convert.ToDouble(dGridDetails.Rows[i].Cells[minval].Value) > upperLimit))
                            {
                                dGridDetails.Rows[i].Cells[minval].Style.BackColor = Color.IndianRed;
                                j++;

                            }
                        }
                    }
                    if (dGridDetails.Columns.Contains(maxval) == true)
                    {



                        if (dGridDetails.Rows[i].Cells[maxval].Value != null && dGridDetails.Rows[i].Cells[maxval].Value.ToString() != "")
                        {
                            if (dGridDetails.Rows[i].Cells[minval].Value.ToString() == "Rejected")
                            {
                                dGridDetails.Rows[i].Cells[minval].Style.BackColor = Color.IndianRed;
                                j++;
                            }
                            else if ((Convert.ToDouble(dGridDetails.Rows[i].Cells[minval].Value) < LowerLimit) || (Convert.ToDouble(dGridDetails.Rows[i].Cells[minval].Value) > upperLimit))
                            {

                                dGridDetails.Rows[i].Cells[maxval].Style.BackColor = Color.IndianRed;
                                j++;

                            }

                        }
                    }




                //}
                if (j > 0)
                {
                    dGridDetails.Rows[i].Cells["Summary"].Value = "REJECTED";
                    dGridDetails.Rows[i].Cells["Summary"].Style.BackColor = Color.IndianRed;

                }
                else
                {
                    if (dGridDetails.Columns.Contains("Summary") == true)
                    {
                        dGridDetails.Rows[i].Cells["Summary"].Value = "ACCEPTED";
                        dGridDetails.Rows[i].Cells["Summary"].Style.BackColor = Color.White;
                    }


                }




            }


        }
        private void newgridvarifecation()
        {
            int j = 0;
            int StartingSlNo, EndingSlNo;
            StartingSlNo = Convert.ToInt32(txtRangeFrom.Text);
            EndingSlNo = Convert.ToInt32(txtRangeTo.Text);
            for (int a = StartingSlNo; a <= EndingSlNo; a++)
            {
               
                string minval = "MinVal" + a.ToString();
                string maxval = "MaxVal" + a.ToString();

                for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                {
                    double upperLimit = Convert.ToDouble(dGridDetails.Rows[i].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[i].Cells["HighTolerance"].Value);
                    double LowerLimit = Convert.ToDouble(dGridDetails.Rows[i].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[i].Cells["LowTolerance"].Value);

                    if (dGridDetails.Rows[i].Cells[minval].Value != null && dGridDetails.Rows[i].Cells[maxval].Value != null && dGridDetails.Rows[i].Cells[maxval].Value.ToString() != "" && dGridDetails.Rows[i].Cells[minval].Value.ToString() != "")
                    {
                        double aminValue = Convert.ToDouble(dGridDetails.Rows[i].Cells[minval].Value);
                        double amaxValue = Convert.ToDouble(dGridDetails.Rows[i].Cells[maxval].Value);

                        if (((aminValue < LowerLimit) || (aminValue > upperLimit)) == true || ((amaxValue < LowerLimit) || (amaxValue > upperLimit)) == true)
                        {

                           
                            j++;
                            break;

                        }

                    }
                    

                }




            }

            txtAcceptedQty.Text = ((General.Val(txtGRNQty.Text)) - (j)).ToString();

            if (rdbBatch.Checked == true)
            {
                if (j == 0)
                {
                    txtAcceptedQty.Text = txtGRNQty.Text;


                }
                else
                {
                    txtRejectedQty.Text = txtGRNQty.Text;
                    txtAcceptedQty.Text = 0.ToString();

                }
            }


                if (rdbIndividual.Checked == true || rdbRandom.Checked == true)
                {
                    if (General.Val(txtAcceptedQty.Text) == 0)
                    {


                        txtRejectedQty.Text = (General.Val(txtGRNQty.Text) - General.Val(txtAcceptedQty.Text)).ToString();
                    }
                }
            
            }

        private void dGridDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            //Jagannath 24 / 12 / 2020 We can not use above method to load combo.each row has different dataset
            //if (dGridDetails.CurrentCell.RowIndex >= 0)
            //{
            //    DataGridViewComboBoxCell cbCell = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InstrumentSlNo"] as DataGridViewComboBoxCell;
            //    DataTable SlNoTable = General.Get_DBRec_Details("select I.ItemId as ItemId,I.ItemCode as ItemCode from instrument_details ID,Item I  where ID.ItemId = I.ItemId and IT.InstrumentTypeId = " +
            //    Convert.ToInt32(dGridDetails.CurrentRow.Cells["InstrumentId"].Value) + " order by I.ItemCode");

            //    cbCell.DataSource = SlNoTable;
            //    cbCell.DisplayMember = "ItemCode";
            //    cbCell.ValueMember = "ItemId";
            //}


            //End of Jagannath 24 / 12 / 2020
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Disp_Summary_For_All_Rows();
        }

        private void cmbBatchNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            
            if (Convert.ToInt32(cmbSource.SelectedIndex) == 0)
            {
                //txtMillreport.Text = General.Retrieve_Name("select MillReport_coc from purchaseSub Where InvId=" + cmbGRNNo.SelectedValue + " and ForPartId = " + cmbPartNo.SelectedValue + " and BatchNo = '" + cmbBatchNo.Text + "'");
                txtMillreport.Text = General.Retrieve_Name("select MillReport_coc from purchaseSub Where InvId=" + cmbGRNNo.SelectedValue + " and InwardInspectionId = " + Convert.ToInt32(txtInspectionId.Text));
                txtGRNQty.Text = General.Retrieve_Name("Select QtyDN from purchaseSub Where InvId=" + cmbGRNNo.SelectedValue + " and InwardInspectionId = " + Convert.ToInt32(txtInspectionId.Text));
                //if (btnAdd.Text == "&Save")
                //{
                //    if (txtCategory.Text == "COMPONENT" | txtCategory.Text == "RAW MATERIAL")
                //    {
                //        dGridDetails.Rows[0].Cells["Characteristics"].Value = General.Retrieve_Name("Select ItemCode from item I,purchasesub PS where I.ItemId = PS.ItemId and PS.InvId=" + cmbGRNNo.SelectedValue + " and PS.InwardInspectionId = " + Convert.ToInt32(txtInspectionId.Text));
                //    }
                //}

            }
            if (Convert.ToInt32(cmbSource.SelectedIndex) == 1)
            {
                txtGRNQty.Text = General.Retrieve_Name("Select QtyIn from DcIncomingSub Where DcId=" + cmbGRNNo.SelectedValue + " and ForPartId =" + cmbPartNo.SelectedValue + " and BatchNo = '" + cmbBatchNo.Text + "' ");
                // txtGRNQty.Text = General.Retrieve_Name("Select sum(QtyIn) from DcIncomingSub Where DcId=" + cmbGRNNo.SelectedValue + " and ForPartId =" + cmbPartNo.SelectedValue + " and SlNo = '" + cmbBatchNo.SelectedValue +"' ");
                if (txtCategory.Text == "COMPONENT" | txtCategory.Text == "RAW MATERIAL")
                {
                    //dGridDetails.Rows[0].Cells["Characteristics"].Value = General.Retrieve_Name("Select  concat(RS.Description,' ',RS.Specification) from rawmaterialspec RS,item I where RS.Id = I.RefRawMaterialSpecId and I.itemid = " + cmbPartNo.SelectedValue + "     ");

                    //dGridDetails.Rows[0].Cells["Characteristics"].Value = General.Retrieve_Name("Select  concat(RS.Description,' ',RS.Specification) from rawmaterialspec RS,item I,dcincomingsub DC where RS.Id = I.RefRawMaterialSpecId and I.ItemId = DC.RawMaterialId and DC.DcId=" + cmbGRNNo.SelectedValue + " and DC.ForPartId = " + cmbPartNo.SelectedValue + " and DC.BatchNo = '" + cmbBatchNo.Text + "'    ");
                }
                //General.Load_Combo1(CmbCustWoro, "Select distinct(CustomerWONo) from dcincomingsub where QtyIN >0 and InwardInspectionId <= 0 and DcId = " + cmbGRNNo.SelectedValue + " and ForPartId =" + cmbPartNo.SelectedValue + " and BatchNo = '" + cmbBatchNo.Text + "'  ");
                if (btnAdd.Text == "&Save")
                {
                    
                    General.Load_Combo1(CmbCustWoro, "Select distinct(CustomerWONo) from dcincomingsub where QtyIN >0 and InwardInspectionId <= 0 and DcId = " + cmbGRNNo.SelectedValue + " and ForPartId =" + cmbPartNo.SelectedValue + " and BatchNo = '" + cmbBatchNo.Text + "'  ");

                }
                else
                {
                    General.Load_Combo1(CmbCustWoro, "Select distinct(CustomerWONo) from DcIncomingSub Where DcId=" + cmbGRNNo.SelectedValue + " and QtyIN > 0 and  InwardInspectionId = " + Convert.ToInt32(txtInspectionId.Text) + " and ForPartId=" + cmbPartNo.SelectedValue);

                }



            }
        }

        private void CmbCustWoro_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtGRNQty.Text = General.Retrieve_Name("Select QtyIn from DcIncomingSub Where DcId=" + cmbGRNNo.SelectedValue + " and ForPartId =" + cmbPartNo.SelectedValue + " and BatchNo = '" + cmbBatchNo.Text + "' and CustomerWONo ='"+ CmbCustWoro.Text +"' ");
            if (txtCategory.Text == "COMPONENT" | txtCategory.Text == "RAW MATERIAL")
            {
                //dGridDetails.Rows[0].Cells["Characteristics"].Value = General.Retrieve_Name("Select  concat(RS.Description,' ',RS.Specification) from rawmaterialspec RS,item I,dcincomingsub DC where RS.Id = I.RefRawMaterialSpecId and I.ItemId = DC.RawMaterialId and DC.DcId=" + cmbGRNNo.SelectedValue + " and DC.ForPartId = " + cmbPartNo.SelectedValue + " and DC.BatchNo = '" + cmbBatchNo.Text + "'  and DC.CustomerWONo ='" + CmbCustWoro.Text + "'  ");
            }
        }

        private void lblApprovalRequest_Click(object sender, EventArgs e)
        {
            FrmMailApproval chFrmMailApproval = new FrmMailApproval();
            if (General.Retrieve_Name("Select Email from Staff S,User U Where S.EmpId=U.EmpId and U.UserId=" + Variabl.gUserId) != "")
            {
                
                if (General.Retrieve_Id("select Id from approvebymail where DocumentType = 5 and DocumentId =  " + Convert.ToInt32(txtInspectionId.Text) + " ") > 0)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "The Mail as been alraedy sent,Do you want to Discard Mail and Resend!", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        General.Insert_Update_Delete("Delete from ApproveByMail Where DocumentType=5 and DocumentId=" + txtInspectionId.Text);
                        Variabl.gDocumentTypeIdForApproval = 5;  //Request for For Inward Inspection Report approval
                        Variabl.gDocumentIdForApproval = Convert.ToInt32(txtInspectionId.Text);
                        //SendMail = true;
                        //btnPrint_Click(sender, e);
                        //FrmMailApproval chFrmMailApproval = new FrmMailApproval();
                        chFrmMailApproval.ShowDialog(this);
                        Cursor.Current = Cursors.Default;
                        //reset_buttons();

                    }
                }
                else
                {

                    Variabl.gDocumentTypeIdForApproval = 5;  //Request for For Inward Inspection Report approval
                    Variabl.gDocumentIdForApproval = Convert.ToInt32(txtInspectionId.Text);
                    //SendMail = true;
                    //btnPrint_Click(sender, e);
                    //FrmMailApproval chFrmMailApproval = new FrmMailApproval();
                    chFrmMailApproval.ShowDialog(this);
                    Cursor.Current = Cursors.Default;
                    //reset_buttons();
                }
                
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "You are not assigned eMail Id. You can not send mail!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        private void cmbPartNo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblFileUpload_Click(object sender, EventArgs e)
        {
            frmFileUpload chfrmFileUpload = new frmFileUpload();
            Variabl.gFileUploadScreenId = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmInwardInspection'");
            Variabl.gFileUploadDocumentId = Convert.ToInt32(txtInspectionId.Text);
            //Variabl.gFileUploadedBy = userId

            chfrmFileUpload.StartPosition = FormStartPosition.CenterParent;
            chfrmFileUpload.ShowDialog(this);
        }

        private void cmbRMShape_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if(Convert.ToInt32(cmbRMShape.SelectedValue)>0)
            {
                cmbPartNo_SelectionChangeCommitted(sender, e);
            }
        }
    }
}
    
  

       
    

    

