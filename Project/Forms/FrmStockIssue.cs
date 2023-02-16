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
    public partial class FrmStockIssue : Form
    {
        bool redStock;
        bool new_flag;
        bool key_used;

        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;

        DataTable StockIssueGridDetails = new DataTable();

        public FrmStockIssue()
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
                    btnPrintTaxInv.Enabled = false;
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
                    btnPrintTaxInv.Enabled = false;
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
                    btnPrintTaxInv.Enabled = true;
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
                    btnPrintTaxInv.Enabled = false;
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
                    btnPrintTaxInv.Enabled = true;
                    groupBox1.Enabled = false;
                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";
                        btnPrintTaxInv.Enabled = true;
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
                    btnPrintTaxInv.Enabled = false;
                    groupBox1.Enabled = false;
                    break;
            }
        }


        private void FrmStockIssue_Load(object sender, EventArgs e)
        {
           
            new_flag = false;
            key_used = false;
            User_Value = General.Retrieve_Id("select mnuStkIssue from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmStockIssue'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            General.Load_Combo(cmbEmployeecode, "select S.EmpId,S.EmpCode from staff S order by S.EmpCode");
            //General.Load_GridCombo(ItemCode, "select * from Item Where hide=0 and ItemId in(Select distinct(ItemId) from StoreAddSub Where BalQty>0) order by ItemCode");
            General.Load_Combo(cmbCategorry, "select CategoryCode,CategoryName from Category where IsActive=true order by CategoryName");
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                clsStockIssue objStockIssue = new clsStockIssue();
                StockIssueGridDetails = General.Clear_Grid("StoreIssSub", "Id");
               
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = StockIssueGridDetails;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Add")
            {
                funAdd();
            }
            else
            {
                funSave();
            }
        }

        public bool isvalid()
        {
            if (txtIssueNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the ISSUE Number.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (txtIssueNo.Enabled == true)
                    txtIssueNo.Focus();
                return false;
            }
            else if (General.GridChk_Dupl_Item(dGridDetails, "ItemId") == false)
            {
                return false;
            }
            else if (getValidForFlex() == false)
            {
                return false;
            }
            return true;
        }

        public bool getValidForFlex()
        {
            // foreach (DataRow dRow in DCInvoiceGridDetails.Rows)
            //foreach (DataGridViewRow dRow in dGridDetails.Rows)
            //{
            //    if (General.Chk_Rec_Exist("select Count(*) from Item where ItemCode='" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "'") == false)
            //    {
            //        DialogResult res = MessageBox.Show(Form.ActiveForm, "Item does not exist ... Do you want to create?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
            //        if (res == DialogResult.Yes)
            //        {
            //            int ItemId = Convert.ToInt16(General.Get_New_Id("Item", "ItemId"));
            //            string tQuery = "INSERT INTO [Item] ([ItemId],[ItemCode],[ItemName],[CategoryCode],[MeasureUnit],[AltMeasureUnit]) VALUES " +
            //                "(" + ItemId + ",'" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "','" + dRow.Cells["ItemName"].FormattedValue.ToString().Replace("'", "''") + "','2','" + dRow.Cells["UOM"].FormattedValue + "','" + dRow.Cells["UOM"].FormattedValue + "')";
            //            General.Execute_Query(tQuery);
            //        }
            //    }
            //}

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {

                if (tGVRow.Cells["ItemName"].Value.ToString() == null || tGVRow.Cells["ItemName"].Value.ToString() == "" || tGVRow.Cells["ItemName"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemName .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return false;
                }
                else if (tGVRow.Cells["ItemCode"].Value.ToString() == null || tGVRow.Cells["ItemCode"].Value.ToString() == "" || tGVRow.Cells["ItemCode"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemCode .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return false;
                }
                else if (tGVRow.Cells["UOM"].Value.ToString() == null || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["UOM"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the MeasureUnit .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return false;
                }
                else if (tGVRow.Cells["IssQty"].Value.ToString() == null || tGVRow.Cells["IssQty"].Value.ToString() == "" || tGVRow.Cells["IssQty"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the Qty .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    return false;
                }
                else if (General.Chk_Rec_Exist("select Count(*) from Item where ItemCode='" + tGVRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "'") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemName .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return false;
                }
                else if (General.Chk_Rec_Exist("select Count(*) from Item where ItemCode='" + tGVRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "' And ItemName='" + tGVRow.Cells["ItemName"].FormattedValue.ToString().Replace("'", "''") + "' ") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemCode .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return false;
                }
            }
            return true;
        }
        public bool check_For_Duplication()
        {
            if (General.Chk_Rec_Exist("select * from StoreIss where IssNo='" + txtIssueNo.Text.Trim(' ').Replace("'", "''") + "'  and DOI between '4/1/" + General.get_FinYear(dtpStkIssue.Value) + "' and '3/31/" + (General.get_FinYear(dtpStkIssue.Value) + 1) + " 23:59'  and  Id <>" + Convert.ToInt32(txtId.Text)) == true)
            {
                MessageBox.Show(Form.ActiveForm, " A Record with same Issue NO. already exists ...", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                return false;
            }
            return true;

        }


        private void funSave()
        {
            clsStockIssue objStockIssue = new clsStockIssue();
            clsVStockIssue objVStockIssue = new clsVStockIssue();
            try
            {
                if (isvalid() == true)
                {
                    if (check_For_Duplication() == false)
                    {
                        MessageBox.Show(Form.ActiveForm, "Invoice Number already exists...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        txtIssueNo.Focus();
                        return;
                    }
                    objVStockIssue.Id = Convert.ToInt32(txtId.Text.Trim());
                    objVStockIssue.IssNo = txtIssueNo.Text.Trim();
                    objVStockIssue.DOI = dtpStkIssue.Value;
                    objVStockIssue.ToWhom = cmbEmployeecode.SelectedValue.ToString();
                    objVStockIssue.RemAny = txtDesc.Text.Trim();
                    objVStockIssue.Category = Convert.ToInt32(cmbCategorry.SelectedValue);

                    objVStockIssue.CompanyId = Variabl.gCompanyId;
                    objVStockIssue.CreatedBy = Variabl.gUserId;
                    DialogResult res;
                    if (btnAdd.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        objVStockIssue.Id = Convert.ToInt32(txtId.Text.Trim());
                        txtId.Text = objVStockIssue.Id.ToString();


                        getGvDetailsIntoTable();
                        NoOfItems = StockIssueGridDetails.Rows.Count;

                        if (objStockIssue.SaveStoreIss(objVStockIssue, NoOfItems, btnAdd) == true)
                        {
                            if (new_flag == false)   //'since NV may takes place in the changes the following code should not be disturbed  for modify status
                                Delete_Details_Id_from_DB();

                            objStockIssue.SaveGridDC(StockIssueGridDetails, txtId.Text.Trim());
                                update_stk_in_StoreAddSub_StoreIss();// 'for updating the current qty in StoreAddSub table and create a Issue record in StoreIss table
                            new_flag = false;
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );

                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));

                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                        }
                    }
                }

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void update_stk_in_StoreAddSub_StoreIss()
        {
            //'    NOTE:  stock : TS=1 ---> Production(STN)       Issue : TI=1 ---> Matl. Issue Note
            //'                   TS=2 ---> Purchase                      TI=2 ---> Sales
            //'                   TS=3 ---> SubCon In                     TI=3 ---> SubCon-Out
            //'                   TS=4 ---> Labour In                     TI=4 ---> Labour-Out
            //'           =================================
            //Me.MousePointer = vbHourglass;
            try
            {
                String IdsStr = "";
                int curr_Qty;
                int ItemId;
                long new_storIss_id;
                long storIssId;
                clsDC objDC = new clsDC();
                storIssId = General.Retrieve_Id("select StoreIssId from StoreIss where Id=" + Convert.ToInt32(txtId.Text));
                if (new_flag == true || storIssId != 0)
                {
                    new_storIss_id = storIssId ; // objDC.add_New_rec_StoreIss(dtpDCDate.Value, cmbCust.Text);
                    General.Insert_Update_Delete("update StoreIss set storeIssId=" + new_storIss_id + " where Id=" + Convert.ToInt32(txtId.Text));

                    //'to add the all the rows in this DC to StoreIssSub with the Latest new_storeIss_Id
                    //DataTable Table = General.Get_DBRec_Details("select * from StoreIssSub where ItemId=0");
                    int x = dGridDetails.Rows.Count;
                    //DataRow dr;
                    ////dr = Table.NewRow();
                    //for (int i = 0; i < x; i++)
                    //{
                    //    dr = Table.NewRow();
                    //    Table.Rows.Add(dr);
                    //    Table.Rows[i]["Id"] = new_storIss_id;
                    //    Table.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    //    Table.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    //    Table.Rows[i]["catC"] = General.Retrieve_Id("select CategoryCode from Item where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + "");
                    //    Table.Rows[i]["IssQty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    //    Table.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                    //    Table.Rows[i]["trak"] = "";
                    //    Table.Rows[i]["DcRowRem"] = "";
                    //}
                    //objDC.Update_Stock_StoreIssueSub(Table, txtDcInvId.Text.Trim());
                    //'code to update the stock ie reduce it in StoreAdd and StoreAddSub
                    for (int j = 0; j < x; j++)
                    {
                        ItemId = Convert.ToInt16(dGridDetails.Rows[j].Cells["ItemId"].Value);
                        curr_Qty = Convert.ToInt16(dGridDetails.Rows[j].Cells["IssQty"].Value);
                        IdsStr = "";
                        //' USE THE TABLE StoreAddSub for deduction of stock
                        DataTable Table1 = General.Get_DBRec_Details("select BalQty,Id,trak from StoreAddSub where ItemId=" + ItemId + " and Balqty>0 order by Id");
                        if (Table1.Rows.Count != 0)
                        {
                            for (int i = 0; i < Table1.Rows.Count; i++)
                            {
                                if (curr_Qty > 0)  //'if Qty is there to be deducted
                                {
                                    if (curr_Qty > Convert.ToDecimal(Table1.Rows[i]["BalQty"]))
                                    {
                                        IdsStr = IdsStr + Table1.Rows[i]["Id"].ToString() + "," + Table1.Rows[i]["BalQty"].ToString() + ",";
                                        curr_Qty = curr_Qty - Convert.ToInt16(Table1.Rows[i]["BalQty"]);
                                        if (Table1.Rows[i]["trak"].ToString() != null)
                                            Table1.Rows[i]["trak"] = Table1.Rows[i]["trak"].ToString() + "," + new_storIss_id + "," + Table1.Rows[i]["BalQty"].ToString();
                                        else
                                            Table1.Rows[i]["trak"] = new_storIss_id + "," + Table1.Rows[i]["BalQty"].ToString();
                                        Table1.Rows[i]["BalQty"] = 0;
                                        General.Insert_Update_Delete("update StoreAddSub set Balqty=" + Table1.Rows[i]["Balqty"] + ",trak='" + Table1.Rows[i]["trak"] + "' ,Id=" + Table1.Rows[i]["Id"] + " where  Balqty >0 and ItemId=" + ItemId);
                                    }
                                    else
                                    {
                                        IdsStr = IdsStr + Table1.Rows[i]["Id"] + "," + curr_Qty + ",";
                                        Table1.Rows[i]["Balqty"] = Convert.ToInt16(Table1.Rows[i]["Balqty"]) - curr_Qty;
                                        //'IN FUTURE IF THIS IS NOT FRUITFUL DELETE ==== issue data track is stored in Stock transfer records in order to retrieve the history of any Stock record for eg purchase bill history
                                        if (Table1.Rows[i]["TRAK"] != null)
                                            Table1.Rows[i]["trak"] = Table1.Rows[i]["trak"].ToString() + "," + Table1.Rows[i]["Balqty"] + "," + new_storIss_id + "," + curr_Qty;
                                        else
                                            Table1.Rows[i]["trak"] = new_storIss_id + "," + curr_Qty;
                                        curr_Qty = 0;

                                        General.Insert_Update_Delete("update StoreAddSub set Balqty=" + Table1.Rows[i]["Balqty"] + ",trak='" + Table1.Rows[i]["trak"] + "' where Id=" + Table1.Rows[i]["Id"] + " and  Balqty >0 and ItemId=" + ItemId);
                                        
                                        break;  //'exiting the  while
                                    }
                                    
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                        if (IdsStr != "")
                        {
                            string tmp = IdsStr.Substring(0, IdsStr.Length - 1);
                            General.Insert_Update_Delete("update StoreIssSub set Trak='" + tmp + "' where id=" + new_storIss_id + " and ItemId=" + ItemId);
                        }
                        IdsStr = "";
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void Delete_Details_Id_from_DB()
        {
            update_dele_in_StoreAddSub_StoreIss();
            General.Insert_Update_Delete("Delete from StoreIssSub where Id=" + Convert.ToInt32(txtId.Text));
        }

        public void update_dele_in_StoreAddSub_StoreIss()
        {
            try
            {
                string IdsStr;
                string StoreAdd_Id;
                string T_Val;
                string tmpTrk;
                long storIssId;
                storIssId = General.Retrieve_Id("select StoreIssId from StoreIss where Id=" + Convert.ToInt32(txtId.Text));
                if (storIssId != 0)
                {
                    DataTable IssueTbl = General.Get_DBRec_Details("select ItemId,Trak from StoreIssSub where Id =" + storIssId);

                    // With clsobj.tmp_Rec
                    if (IssueTbl.Rows.Count != 0)
                    {
                        for (int i = 0; i < IssueTbl.Rows.Count; i++)
                        {
                            //'FOR StoreAddSub table updation
                            if (IssueTbl.Rows[i]["Trak"].ToString() != null)
                                IdsStr = IssueTbl.Rows[i]["Trak"].ToString();  //'all the respective STNIds
                            else
                                IdsStr = "";
                            for (int j = 0; j < 200; )
                            {
                                char sep = ',';
                                StoreAdd_Id = General.Str_Split_Using_Separator(IdsStr, sep, j); //' to get STN ids
                                if (StoreAdd_Id != "")
                                {
                                    T_Val = General.Str_Split_Using_Separator(IdsStr, sep, j + 1); //'to get deducted qty
                                    General.Insert_Update_Delete("update StoreAddSub set balQty=balQty + " + T_Val + " where ItemId=" + IssueTbl.Rows[i]["ItemId"].ToString() + " and id=" + StoreAdd_Id);

                                    tmpTrk = General.Retrieve_Name("select trak from StoreAddSub where  ItemId=" + IssueTbl.Rows[i]["ItemId"].ToString() + " and  id=" + StoreAdd_Id);
                                    if (tmpTrk.Length > 2)
                                    {
                                        if (tmpTrk.IndexOf(", + storIssId + , + T_Val") > 0)
                                        {
                                            tmpTrk = General.ReplStr(tmpTrk, ",+ storIssId + , + T_Val", "");
                                        }
                                        else if (tmpTrk.IndexOf("storIssId + , + T_Val") > 0)
                                        {
                                            tmpTrk = General.ReplStr(tmpTrk, "storIssId + , + T_Val", "");
                                        }
                                    }
                                    if (tmpTrk.Trim() != "")
                                        General.Insert_Update_Delete("update  StoreAddSub set Trak='" + tmpTrk + "' where ItemId=" + Convert.ToInt16(IssueTbl.Rows[i]["ItemId"].ToString()) + " and Id=" + StoreAdd_Id);
                                    else
                                        General.Insert_Update_Delete("update  StoreAddSub set Trak= null where ItemId=" + Convert.ToInt16(IssueTbl.Rows[i]["ItemId"].ToString()) + " and Id=" + StoreAdd_Id);
                                }

                                else
                                {
                                    break;
                                }

                                j = j + 2;
                            }
                        }
                    }

                    //'to delete the particular record in StoreIss table using the 'StoreIssId' field  from DcSubConOutgoing
                    General.Insert_Update_Delete("Delete from StoreIssSub where Id=" + storIssId);
                    //General.Insert_Update_Delete("Delete from StoreIss where Id=" + storIssId);
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "While creating this record, Stock option was not Choosen... So skipping UPDATING STOCK  for this Record....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void getGvDetailsIntoTable()
        {
            clsStockIssue objStockIssue = new clsStockIssue();
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    StockIssueGridDetails.Rows[i]["Id"] = txtId.Text.Trim().ToString();
                    StockIssueGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    StockIssueGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    StockIssueGridDetails.Rows[i]["IssQty"] = dGridDetails.Rows[i].Cells["IssQty"].Value;
                    StockIssueGridDetails.Rows[i]["DcRowRem"] = dGridDetails.Rows[i].Cells["DcRowRem"].Value;

                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void funAdd()
        {
            //unfreeze_controls(true);
            new_flag = true;

            ClearFields();
            //LoadDefaults();


            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));

            //txtIssueNo.Text = General.Get_New_DCNo("DcInv").ToString();
            //txtIssueNo.Text = General.Get_New_Id("StoreIss", "IssNo");
            txtId.Text = General.Get_New_Id("StoreIss", "Id");
            string strLastIssNo = General.Retrieve_Name("Select IssNo from StoreIss Where Id = (Select Max(Id) from StoreIss)");
            txtIssueNo.Text = (Convert.ToInt32(strLastIssNo)+1).ToString();   //General.Get_New_Id("StoreIss", "IssNo");

        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            clsStockIssue objStockIssue = new clsStockIssue();
            clsMfgPO objMfgPO = new clsMfgPO();

            if (txtIssueNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select  a IssueNo from the List...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtIssueNo.Focus();
            }
            else
            {
                if (CheckblankRow() == false)
                {
                    DataRow dRow;
                    dRow = StockIssueGridDetails.NewRow();
                    dRow["Id"] = txtId.Text.Trim();
                    dRow["ItemID"] = 0;
                    dRow["IssQty"] = 0;
                    dRow["DcRowRem"] = "";
                    StockIssueGridDetails.Rows.Add(dRow);
                    dGridDetails.DataSource = StockIssueGridDetails;
                    dGridAddSlno();
                }
                objStockIssue.Laod_GridDetails(ItemCode, ItemName, UOM);
            }
        }

        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells[0].Value = i.ToString();
            }
        }

        public bool CheckblankRow()
        {
            bool res = false;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {

                if (tGVRow.Cells["ItemId"].Value.ToString() == "0" || tGVRow.Cells["Qty"].Value.ToString() == "0")
                {
                    res = true;
                }
            }
            return res;
        }

        private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["DcRowRem"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value) != 0)
                {
                    btnAddRecord_Click(sender, e);
                }
            }
        }

        private void CheckKey(object sender, KeyPressEventArgs e)
        {
            if (dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["DcRowRem"])
            {
                if (!char.IsControl(e.KeyChar)
                    && !char.IsDigit(e.KeyChar)
                    && e.KeyChar != '.')
                {
                    e.Handled = true;
                }
            }
        }

        private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["IssQty"])
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    e.Control.KeyPress += new KeyPressEventHandler(CheckKey);
                }
            }
            if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["ItemCode"].Index)
            {
                ComboBox combo = e.Control as ComboBox;

                if (combo == null)
                    return;

                combo.DropDownStyle = ComboBoxStyle.DropDown;

            }
        }

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                clsStockIssue objStockIssue = new clsStockIssue();
                clsVStockIssue objVStockIssue = new clsVStockIssue();

                int tItemId = 0;
                string tItemCode;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IssQty"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IssQty"].Value = 0;
                if (e.ColumnIndex == dGridDetails.Columns["ItemCode"].Index && e.RowIndex >= 0)
                {
                    tItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value);
                    tItemCode = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();

                    objVStockIssue = objStockIssue.Laod_GridDetails_ItemName_Change(tItemId, Convert.ToInt16(txtId.Text),  btnEdit);
                    DataTable table = new DataTable();
                    table = General.Get_DBRec_Details("select ItemId,ItemName,MeasureUnit from Item where ItemId= " + tItemId + "");
                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                    }
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BalQty"].Value = objVStockIssue.StkQty;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IssQty"].Value = 0;

                    //added for old data retrival
                    //If tmp = 0 Then
                    //    msflex.TextMatrix(msflex.Row, 4) = ""
                    //Else
                    //    Call get_existing_data(tmp)
                    //End If
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void dGridDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            dGridDetails.EndEdit();
            clsStockIssue objStockIssue = new clsStockIssue();
            clsVStockIssue objVStockIssue = new clsVStockIssue();
            int tItemId = 0;
            string tItemCode;
            if (e.ColumnIndex == dGridDetails.Columns["IssQty"].Index && e.RowIndex >= 0)
            {
                dGridDetails.EndEdit();
                tItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
                tItemCode = General.Retrieve_Name("select ItemCode from Item where ItemId=" + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value + " "); //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();
                //if (redStock == true)
                //{
                    //msflex.Col = 11  //'this statement is used to avoid the following block to work repeatedly. using msflex.cellfontbold
                    if (btnEdit.Enabled == true )
                    {
                        if (tItemId != 0)
                            if (General.Chk_Rec_Exist("select count(*)  from StoreIssSub where ItemId=" + tItemId + " and id=" + Convert.ToInt32(txtId.Text)) == true)
                                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BalQty"].Value = General.Retrieve_Id("select sum(balqty) from StoreAddSub where ItemId=" + tItemId) + General.Retrieve_Id("select issQty from StoreIssSub where ItemId=" + tItemId + " and id=( select id  from StoreIss  where id=" + Convert.ToInt32(txtId.Text) + ")");
                        //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Style.ForeColor = System.Drawing.Color.Red;
                    }
                    //msflex.Col = 5 'resetting col to 5 which was set to 5 above
                    if (Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IssQty"].Value) > Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BalQty"].Value))
                    {
                        MessageBox.Show(Form.ActiveForm, "Qty should not be greater than " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BalQty"].Value, "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IssQty"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BalQty"].Value;
                    }
                }               
            //}

            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["IssQty"])
            {
                ClassValidation.validFloat_Gridview_Validating(e);
            }
            //dGridDetails.RefreshEdit();
        }

        private void dGridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            clsDC objDc = new clsDC();
            if (e.Exception.Message == "DataGridViewComboBoxCell value is not valid.")
            {
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                    DataTable table = new DataTable();
                    table = objDc.LoadDrwCodeDescriptionDetls(tItemId);

                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                        dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                        dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
                    }
                }
                e.ThrowException = false;
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            btnAddRecord.Enabled = true;
            ViewFunction();
        }

        private void ViewFunction()
        {
            try
            {
                new_flag = false;
                clsStockIssue objStockIssue = new clsStockIssue();
                clsVStockIssue objVStockIssue = new clsVStockIssue();

                if ((objStockIssue.CountDcInvoice()) == true)
                {
                    Variabl.gViewForm = "FrmStockIssue";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtId.Text = Variabl.gViewValue;

                        objVStockIssue = objStockIssue.GetDcInv(txtId.Text.Trim());
                        if (objVStockIssue.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVStockIssue.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVStockIssue.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVStockIssue.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVStockIssue.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVStockIssue.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        txtId.Text = objVStockIssue.Id.ToString();
                        txtIssueNo.Text = objVStockIssue.IssNo.ToString();
                        dtpStkIssue.Value = Convert.ToDateTime(objVStockIssue.DOI);
                        cmbEmployeecode.SelectedValue = objVStockIssue.ToWhom;
                        txtDesc.Text = objVStockIssue.RemAny;


                        objStockIssue.Laod_GridDetails(ItemCode, ItemName, UOM);

                        StockIssueGridDetails = objStockIssue.GetGridDC(txtId.Text.Trim());
                        dGridDetails.DataSource = StockIssueGridDetails;
                        cmbCategorry.SelectedValue = objVStockIssue.Category;

                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                            DataTable table = new DataTable();
                            table = objStockIssue.LoadDrwCodeDescriptionDetls(tItemId);

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                                dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();

                                //dGridDetails.Rows[i].Cells["DcRowRem"].Value = table.Rows[0]["DcRowRem"].ToString();
                                dGridDetails.Rows[i].Cells["IssQty"].Value = Convert.ToInt16(StockIssueGridDetails.Rows[i]["IssQty"]);
                                dGridDetails.Rows[i].Cells["BalQty"].Value = General.Retrieve_Id("select sum(balqty) from StoreAddSub where ItemId=" + tItemId);
                            }
                        }
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                }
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
                funSave();
            }
        }

        private void funEdit()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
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


        private void btnDelete_Click(object sender, EventArgs e)
        {
            funDelete();
        }

        private void funDelete()
        {
            try
            {
                clsStockIssue objStockIssue = new clsStockIssue();
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    if (res == DialogResult.Yes)
                    {
                        Delete_Details_Id_from_DB(); //'delete the child records in dcInvSub                        
                        if (objStockIssue.DeleteStoreIss(Convert.ToInt16(txtId.Text)) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            funClear();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                        }
                    }
                //}
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void dGridDetails_Click(object sender, EventArgs e)
        {
            if (dGridDetails.RowCount == 0)
                btnAddRecord_Click(sender, e);
        }

        private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            dGridDetails.CurrentCell.Style.BackColor = Color.SkyBlue;
        }

        private void dGridDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 46)
            {
                String row;
                row = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString();
                DataRow[] rows;
                rows = StockIssueGridDetails.Select("SlNo = '" + row + "'");
                foreach (DataRow r in rows)
                    StockIssueGridDetails.Rows.Remove(r);
            }
        }

        private void cmbCategorry_SelectionChangeCommitted(object sender, EventArgs e)
        {
            General.Load_GridCombo(ItemCode, "select * from Item Where CategoryCode = "+ cmbCategorry.SelectedValue +" and hide=0 and ItemId in(Select distinct(ItemId) from StoreAddSub Where BalQty>0) order by ItemCode");
        }
    }
}
