using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;

using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using Excel=Microsoft.Office.Interop.Excel;


namespace eTrans.Forms
{
    public partial class FrmToolCribIssue : Form
    {
        bool IsRoundoff;
        bool redStock;
        bool new_flag;
        bool key_used;

        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;

        DataTable IssGridDetails = new DataTable();

        public FrmToolCribIssue()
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
        private void FrmToolCribIssue_Load(object sender, EventArgs e)
        {
            new_flag = false;
            key_used = false;
            User_Value = General.Retrieve_Id("select mnuToolCribIssue from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmToolCribIssue'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");

            Variabl.gIs1DCto1Inv_MFGSALES = Convert.ToBoolean(General.Retrieve_Name("select sales1to1 from MiscMore"));
            IsRoundoff = Convert.ToBoolean(General.Retrieve_Name("select RoffSales from Misc"));
            redStock = Convert.ToBoolean(General.Retrieve_Name("select RedStkM from misc"));
            ClearFields();

            //if (redStock == false)
            //    dGridDetails.Columns["StkQty"].Visible = false;

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
          
        }

        public void ClearFields()
        {
            try
            {
                

                IssGridDetails = General.Clear_Grid("ToolCribIssueSub", "IssId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = IssGridDetails;
                General.ClearControls(this);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            //General.Load_Combo(cmbCust, "select * from customer order by CustName");
            General.Load_Combo(cmbIssuedBy, "Select UserId,UserName from User Order by UserName");
            cmbIssuedBy.SelectedValue = Variabl.gUserId;

        }

        private void cmbCust_Leave(object sender, EventArgs e)
        {
            
            clsDC objDC = new clsDC();
            clsVDC objVDC = new clsVDC();

            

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

        private void funAdd()
        {
            //unfreeze_controls(true);
            new_flag = true;

            ClearFields();
            LoadDefaults();


            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));

            //txtDCNo.Text = General.Get_New_DCNo("ToolCribIss").ToString();
            txtIssId.Text = General.Get_New_Id("ToolCribIssue", "IssId");
            txtIssNo.Text = txtIssId.Text;
            cmbIssuedBy.SelectedValue = Variabl.gUserId;
            

            //General.Get_DBRec_BindGrid(dGridDetails, "Select " + txtIssId.Text + " as IssId, I.ItemId, CONCAT('FT-I-',I.FTCode) as FTCode, I.ItemCode, I.ItemName, SAS.BalQty as Qty, " +
            //    " TML.Mfg_Code as Mfg_Code, TML.Make as Make, 0 As Rate, 0 as GRNNo, 0 As SCNNo, 0 as GRNId, 0 As SCNId,TML.Cutting_Dia as Dia, TML.CorRad as Corner_Radius," +
            //    "TML.Shank_Dia as Shank_Dia, TML.Flute_Len as Flute_Len,TML.Total_Length as OAL, TML.NoOf_Flutes as Flute_Count, TML.Helix_Angle_ThreadSpec as Helix from Item I, StoreAdd SA, StoreAddSub SAS, Tools_Master_List TML" +
            //    " Where SAS.BalQty > 0 and I.ItemId = SAS.ItemId and TML.EnquiryItemId=I.ItemId" +
            //    " and SAS.Id = SA.Id and SA.StoreId = 4 and I.CategoryCode=17");

            //General.Get_DBRec_BindGrid(dGridDetails, "Select " + txtIssId.Text + " as IssId, SA.Id As StoreIssId, I.ItemId, CONCAT('FT-I-',I.FTCode) as FTCode, I.ItemCode, I.ItemName, SAS.BalQty as Qty, " +
            //   " TML.Mfg_Code as Mfg_Code, TML.Make as Make, 0 As Rate, 0 as GRNNo, 0 As SCNNo, 0 as GRNId, 0 As SCNId,TML.Cutting_Dia as Dia, TML.CorRad as Corner_Radius," +
            //   "TML.Shank_Dia as Shank_Dia, TML.Flute_Len as Flute_Len,TML.Total_Length as OAL, TML.NoOf_Flutes as Flute_Count, TML.Helix_Angle_ThreadSpec as Helix,TML.Neck_Len as Neck_Len " + 
            //   " from Item I, StoreAdd SA, StoreAddSub SAS, Tools_Master_List TML" +
            //   " Where SAS.BalQty > 0 and I.ItemId = SAS.ItemId and TML.EnquiryItemId=I.ItemId" +
            //   " and SAS.Id = SA.Id  and I.CategoryCode=17");

            General.Get_DBRec_BindGrid(dGridDetails, "Select " + txtIssId.Text + " as IssId, SA.Id As StoreAddId, I.ItemId, CONCAT('FT-I-',LPAD(I.FTCode,6,'0')) as FTCode, I.ItemCode," +
                " I.ItemName, PSCNS.QtyAcc as Qty,TML.Mfg_Code as Mfg_Code, TML.Make as Make, TML.Spec as Spec, PPOS.Rate As Rate, PGRN.GRNNo as GRNNo, PSCN.PurchSCNNo As SCNNo, PSCN.SCNPurchaseDate as SCNDate," +
                " PSCN.SCNPurchaseDate as SCN_Date, PGRN.InvId as GRNId, PSCN.SCNPurchaseId As SCNId, TML.Cutting_Dia as Dia," + 
                " TML.CorRad as Corner_Radius, TML.Shank_Dia as Shank_Dia, TML.Flute_Len as Flute_Len, TML.Total_Length as OAL," +
                " TML.NoOf_Flutes as Flute_Count, TML.Helix_Angle_ThreadSpec as Helix, TML.Neck_Len as Neck_Len, TML.Neck_Dia as Neck_Dia  from Item I, Purchase as PGRN," +
                " PurchaseSCN as PSCN, PurchaseSCNSub as PSCNS, StoreAdd SA, Tools_Master_List TML, PurchPOSub as PPOS, PurchaseSub PGRNS" +
                " Where PGRN.InvId = PSCN.InvId and PSCN.SCNPurchaseId = PSCNS.SCNPurchaseId and PGRN.STNId = SA.Id and PGRN.PONo = PPOS.POId and PPOS.ItemId = PSCNS.ItemId" +
                " and PGRNS.ItemId = PSCNS.ItemId and TML.EnquiryItemId = PGRNS.ItemId and I.ItemId = PGRNS.ItemId and PGRN.InvId = PGRNS.InvId and I.CategoryCode = 17");

            

        }

        

        //private void btnAddRecord_Click(object sender, EventArgs e)
        //{
        //    clsDC objDC = new clsDC();
        //    clsVDC objVDC  = new clsVDC();
        //    if (cmbCust.Text == "")
        //    {
        //        MessageBox.Show(Form.ActiveForm, "Please select From Customer...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
        //        cmbCust.Focus();
        //    }
        //    if (cmbPONo.Items.Count > 0 && cmbPONo.SelectedIndex == -1)
        //    {
        //        MessageBox.Show(Form.ActiveForm, "Please select  a PONo from the List...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
        //        cmbPONo.Focus();
        //    }
        //    else
        //    {
        //        if (CheckblankRow() == false)
        //        {
        //            DataRow dRow;
        //            dRow = IssGridDetails.NewRow();
        //            dRow["DcInvId"] = txtDcInvId.Text.Trim();
        //            //dRow["ItemCode"] = "";
        //            //dRow["ItemName"] = "";
        //            //dRow["UOM"] = "";
        //            dRow["ItemID"] = 0;
        //            dRow["Qty"] = 0;
        //            //dRow["UOM"] = "";
        //            dRow["GrossWt"] = 0;
        //            dRow["QtyPkt"] = "";
        //            dRow["DcRowRem"] = "";
        //            IssGridDetails.Rows.Add(dRow);
        //            dGridDetails.DataSource = IssGridDetails;
        //            dGridAddSlno();
        //        }
        //        objDC.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
        //        objDC.Laod_GridDetails(ItemCode, ItemName, UOM, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
        //    }
        //}

        public bool CheckblankRow()
        {
            bool res = false;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {

                if (tGVRow.Cells["ItemId"].Value.ToString() == "0" || tGVRow.Cells["Qty"].Value.ToString() == "0" )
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

        private void dGridDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dGridDetails.IsCurrentCellDirty)
            {
                dGridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        //private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        //{
        //    try
        //    {
        //        clsDC objDC = new clsDC();
        //        clsVDC objVDC = new clsVDC();

        //        int tItemId = 0;
        //        string tItemCode;
        //        if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
        //        if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["GrossWt"].Value))
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["GrossWt"].Value = 0;               

        //        if (e.ColumnIndex == dGridDetails.Columns["ItemCode"].Index && e.RowIndex >= 0)
        //        {
        //            tItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value);
        //            tItemCode = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();

        //            objDC.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
        //            objVDC = objDC.Laod_GridDetails_ItemName_Change(tItemId, Convert.ToInt16(cmbCust.SelectedValue), cmbPONo.Text, Convert.ToInt16(txtDcInvId.Text), redStock, btnEdit);
        //            DataTable table = new DataTable();
        //            table = objDC.LoadDescriptionDetls(tItemId, Convert.ToInt32(cmbPONo.SelectedValue));
        //            if (table.Rows.Count > 0)
        //            {
        //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
        //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
        //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
        //                if (cmbPONo.Text != "")
        //                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POId"].Value = table.Rows[0]["POId"].ToString();
        //                //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = table.Rows[0]["Qty"].ToString();
        //                //tRate = Convert.ToDecimal(table.Rows[0]["Rate"].ToString());
        //            }                   

        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = objVDC.POBalQty;
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value = objVDC.StkQty;
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
        //            //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor = objVDcInvoice.CellColour;

        //            //added for old data retrival
        //            //If tmp = 0 Then
        //            //    msflex.TextMatrix(msflex.Row, 4) = ""
        //            //Else
        //            //    Call get_existing_data(tmp)
        //            //End If
        //        }                
        //    }
        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }
        //    dGridDetails_CurrentCellDirtyStateChanged(sender, new EventArgs());
        //}

        //private void dGridDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        //{
        //    dGridDetails_CurrentCellDirtyStateChanged(sender, new EventArgs());
        //    clsDC objDC = new clsDC();
        //    clsVDC objVDC = new clsVDC();
        //    int tItemId = 0;
        //    string tItemCode;
        //    decimal BalQtyToSend;
        //    if (e.ColumnIndex == dGridDetails.Columns["Qty"].Index && e.RowIndex >= 0)
        //    {
        //        if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
        //        tItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
        //        tItemCode = General.Retrieve_Name("select ItemCode from Item where ItemId=" + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value + " "); //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();
        //        BalQtyToSend = General.Retrieve_Decimal("select sum(QtyToSend) from MfgPOsub where ItemId=" + tItemId + " and POId = (select POId from MfgPO where CustId=" + cmbCust.SelectedValue + " and pono='" + cmbPONo.Text.Replace("'", "''") + "' and POTally=false)");
        //        if (redStock == true)
        //        {
        //            //msflex.Col = 11  //'this statement is used to avoid the following block to work repeatedly. using msflex.cellfontbold
        //            if (btnEdit.Enabled == true && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Style.BackColor == System.Drawing.Color.Red)
        //            {
        //                if (tItemId != 0)
        //                    if (General.Chk_Rec_Exist("select dcInvId  from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  custId=" + cmbCust.SelectedValue + " and DcInvid=" + Convert.ToInt32(txtDcInvId.Text) + ")") == true)
        //                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value = General.Retrieve_Id("select sum(balqty) from StoreAddSub where ItemId=" + tItemId);
        //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Style.ForeColor = System.Drawing.Color.Red;
        //            }
        //            //msflex.Col = 5 'resetting col to 5 which was set to 5 above
        //            if (Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) > Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value))
        //            {
        //                MessageBox.Show(Form.ActiveForm, "Qty should not be greater than " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value, "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
        //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value;
        //            }
        //        }
        //        objDC.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
        //        if (objDC.tIsPoAvail == true)
        //        {
        //            //msflex.Col = 12  //'this statement is used to avoid the following block to work repeatedly. using msflex.cellfontbold
        //            //if (btnEdit.Enabled == true && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor == System.Drawing.Color.Red)
        //            if (btnEdit.Enabled == true )
        //            {
        //                if (tItemId != 0)
        //                    if (General.Chk_Rec_Exist("select dcInvId  from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and custId=" + cmbCust.SelectedValue + " and DcInvid=" + Convert.ToInt32(txtDcInvId.Text) + ")") == true)
        //                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value =  BalQtyToSend  + General.Retrieve_Id("select Qty from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and custId=" + cmbCust.SelectedValue + " and DcInvid=" + Convert.ToInt32(txtDcInvId.Text) + ")");

        //                //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor = System.Drawing.Color.Red;
        //            }
        //            //msflex.Col = 5 'resetting col to 5 which was set to 6 above
        //            if (Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) > Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value))
        //            {
        //                MessageBox.Show(Form.ActiveForm, "Qty should not be greater than " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value, "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
        //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value;
        //            }
        //        }
        //    }

        //    if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"])
        //    {
        //        ClassValidation.validFloat_Gridview_Validating(e);
        //    }
        //    dGridDetails.EndEdit();
        //}



        //private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        //{
        //    if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["GrossWt"])
        //    {
        //        TextBox tb = e.Control as TextBox;
        //        if (tb != null)
        //        {
        //            e.Control.KeyPress += new KeyPressEventHandler(CheckKey);
        //        }
        //    }
        //    if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["ItemCode"].Index)
        //    {
        //        ComboBox combo = e.Control as ComboBox;

        //        if (combo == null)
        //            return;

        //        combo.DropDownStyle = ComboBoxStyle.DropDown;

        //    }
        //}
        //private void CheckKey(object sender, KeyPressEventArgs e)
        //{
        //    if (dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["QtyPkt"] && dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["DcRowRem"] && dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["ItemName"])
        //    {
        //        if (!char.IsControl(e.KeyChar)
        //            && !char.IsDigit(e.KeyChar)
        //            && e.KeyChar != '.')
        //        {
        //            e.Handled = true;
        //        }
        //    }
        //}

        //private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        //{

        //    if (e.KeyChar == 13)
        //    {
        //        int iColumn = dGridDetails.CurrentCell.ColumnIndex;
        //        int iRow = dGridDetails.CurrentCell.RowIndex;
        //        int iRowCount = dGridDetails.Rows.Count;
        //        if (iColumn == dGridDetails.Columns["DcRowRem"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value) != 0)
        //        {
        //            btnAddRecord_Click(sender, e);
        //            if (dGridDetails.Rows.Count == iRowCount + 1)
        //            dGridDetails.CurrentCell = dGridDetails["ItemCode", iRow + 1];
        //        }
        //        //else
        //        //{
                    
        //        //    dGridDetails.CurrentCell = dGridDetails[iColumn + 1, iRow];
        //        //}                
        //    }
        //}

        //private void dGridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        //{
        //    clsDC objDc = new clsDC();
        //    if (e.Exception.Message == "DataGridViewComboBoxCell value is not valid.")
        //    {                
        //        for (int i = 0; i < dGridDetails.Rows.Count; i++)
        //        {
        //            string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
        //            DataTable table = new DataTable();
        //            table = objDc.LoadDrwCodeDescriptionDetls(tItemId);

        //            if (table.Rows.Count > 0)
        //            {
        //                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
        //                //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
        //                //dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
        //            }
        //        }
        //        e.ThrowException = false;
        //    }
        //}

        public bool isvalid()
        {
            if (txtIssNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Enter Iss No", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtIssNo.Focus();
                return false;
            }
                   
            else if (getValidForFlex() == false)
            {
                return false;
            }
            
            return true;
        }

        //public bool POBalQty1()
        //{
        //    clsDC objDC = new clsDC();
        //    int x = dGridDetails.Rows.Count;
        //    objDC.IsPoAvail(this, Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POId"].Value), Convert.ToInt32(cmbCust.SelectedValue));
        //    if (objDC.tIsPoAvail == true)
        //    {
        //        for (int i = 0; i < x; i++)
        //        {
        //            if (Convert.ToDecimal(dGridDetails.Rows[i].Cells["POBalQty"].Value) < Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value))
        //            {
        //                MessageBox.Show(Form.ActiveForm, "Qty shold not be greater than POBalQty .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //                dGridDetails.Rows[i].Cells["Qty"].Value = dGridDetails.Rows[i].Cells["POBalQty"].Value;
        //                return false;
        //            }
        //        }
        //    }
        //    return true;
        //}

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
                else if (tGVRow.Cells["Qty"].Value.ToString() == null || tGVRow.Cells["Qty"].Value.ToString() == "" || tGVRow.Cells["Qty"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the Qty.", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    return false;
                }
            }
            return true;
        }

        public bool check_For_Duplication()
        {
            if (General.Chk_Rec_Exist("select * from ToolCribIssue where IssNo='" + txtIssNo.Text.Replace("'", "''") + "' and IssuedDate between '4/1/" + General.get_FinYear(dtpIssDate.Value) + "' and '3/31/" + (General.get_FinYear(dtpIssDate.Value) + 1) + " 23:59' and IssId <>" + txtIssId.Text) == true)
            {
                MessageBox.Show(Form.ActiveForm, " A Record with same Issue No. already exists ...", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                return false;
            }
            
            return true;
        }


        private void funSave()
        {
            clsToolCribIssue objToolCribIssue = new clsToolCribIssue();
            clsVToolCribIssue objVToolCribIssue = new clsVToolCribIssue();
            try
            {
                //bool ckh_Modi=true;
                //if (btnEdit.Enabled == true)
                //{
                //   ckh_Modi= objToolCribIssue.chk_for_modi_or_Del(Convert.ToInt32(txtIssId.Text.Trim()), txtIssNo.Text.Trim(), "Modification");
                //}

                
                if (isvalid() == true)
                {
                    if (check_For_Duplication() == false)
                    {
                        MessageBox.Show(Form.ActiveForm, "Issue Number already exists...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        txtIssNo.Focus();
                        return;
                    }
                    objVToolCribIssue.IssId = Convert.ToInt32(txtIssId.Text.Trim());
                    objVToolCribIssue.IssNo = txtIssNo.Text.Trim();
                    objVToolCribIssue.IssDate = dtpIssDate.Value;
                    objVToolCribIssue.Remark = txtRem.Text.Trim();
                    objVToolCribIssue.IssuedBy = Convert.ToInt32(cmbIssuedBy.SelectedValue);

                        

                    DialogResult res;
                    if (btnAdd.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        //getGvDetailsIntoTable();
                        IssGridDetails = General.Grid_to_Table(dGridDetails);
                        NoOfItems = IssGridDetails.Rows.Count;

                        if (objToolCribIssue.SaveToolCribIssue(objVToolCribIssue, NoOfItems, btnAdd) == true)
                        {
                            if (new_flag == false)   //'since NV may takes place in the changes the following code should not be disturbed  for modify status
                                Delete_Details_DcInvId_from_DB();

                            objToolCribIssue.SaveGridToolCribIssue(IssGridDetails, txtIssId.Text.Trim());
                            //if (redStock == true)
                                //update_stk_in_StoreAddSub_StoreIss();// 'for updating the current qty in StoreAddSub table and create a Issue record in StoreIss table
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
                clsToolCribIssue objToolCribIssue = new clsToolCribIssue();
                storIssId = General.Retrieve_Id("select StoreIssId from ToolCribIssue where IssId=" + txtIssId.Text);
                if (new_flag == true || storIssId != 0)
                {
                    new_storIss_id = objToolCribIssue.add_New_rec_StoreIss(dtpIssDate.Value, Convert.ToInt32(cmbIssuedBy.SelectedValue));
                    General.Insert_Update_Delete("update ToolCribIssue set storeIssId=" + new_storIss_id + " where IssId=" + txtIssId.Text);

                    //'to add the all the rows in this DC to StoreIssSub with the Latest new_storeIss_Id
                    DataTable Table = General.Get_DBRec_Details("select * from StoreIssSub where ItemId=0");
                    int x = dGridDetails.Rows.Count;
                    DataRow dr;
                    //dr = Table.NewRow();
                    for (int i = 0; i < x; i++)
                    {
                        dr = Table.NewRow();
                        Table.Rows.Add(dr);
                        Table.Rows[i]["Id"] = new_storIss_id;
                        Table.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                        Table.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                        Table.Rows[i]["catC"] = General.Retrieve_Id("select CategoryCode from Item where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + "");
                        Table.Rows[i]["IssQty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                        Table.Rows[i]["Rate"] = 0; //dGridDetails.Rows[i].Cells["Rate"].Value;
                        Table.Rows[i]["trak"] = "";
                        Table.Rows[i]["DcRowRem"] = "";
                    }
                    objToolCribIssue.Update_Stock_StoreIssueSub(Table, txtIssId.Text.Trim());
                    //'code to update the stock ie reduce it in StoreAdd and StoreAddSub
                    for (int j = 0; j < x; j++)
                    {
                        ItemId = Convert.ToInt16(dGridDetails.Rows[j].Cells["ItemId"].Value);
                        curr_Qty = Convert.ToInt16(dGridDetails.Rows[j].Cells["Qty"].Value);
                        IdsStr = "";
                        //' USE THE TABLE StoreAddSub for deduction of stock
                        DataTable Table1 = General.Get_DBRec_Details("select BalQty,Id,trak from StoreAddSub where ItemId=" + ItemId + " and Balqty>0 order by Id");
                        if (Table1.Rows.Count != 0)
                        {
                            for (int i = 0; i < Table1.Rows.Count; i++)
                            {
                                if (curr_Qty > 0)  //'if Qty is there to be deducted
                                {
                                    if (curr_Qty > Convert.ToInt16(Table1.Rows[i]["BalQty"]))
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
                                            Table1.Rows[i]["trak"] = Table1.Rows[i]["Balqty"] + "," + new_storIss_id + "," + curr_Qty;
                                        else
                                            Table1.Rows[i]["trak"] = new_storIss_id + "," + curr_Qty;
                                        curr_Qty = 0;
                                        General.Insert_Update_Delete("update StoreAddSub set Balqty=" + Table1.Rows[i]["Balqty"] + ",trak='" + Table1.Rows[i]["trak"] + "' ,Id=" + Table1.Rows[i]["Id"] + " where  Balqty >0 and ItemId=" + ItemId);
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

        public void Delete_Details_DcInvId_from_DB()
        {
            update_dele_in_StoreAddSub_StoreIss();
            General.Insert_Update_Delete("delete  from ToolCribIssueSub where IssId=" + txtIssId.Text );
        }

        public void update_dele_in_StoreAddSub_StoreIss()
        {
            try
            {
                //NOTE:  stock : TS=1 ---> Production(STN)       Issue : TI=1 ---> Matl. Issue Note
                //TS=2 ---> Purchase                      TI=2 ---> Sales
                //TS=3 ---> SubCon In                     TI=3 ---> SubCon-Out
                //TS=4 ---> Labour In                     TI=4 ---> Labour-Out
                //=================================
                //'for central inventory "sales -DC during Modify and Delete'
                //'1.this sales will update(add) the STN i,e add the stock with this record values in each row i.e using STNID and qty in the field 'Trak' table StoreIssSub
                //'2. Delete the record in StoreIss (Previously generated by system for this DCinvid) using the field 'StoreIssId' in table DCINV
                //'3.Now follow the steps what is being done in Save command
                //' the following 3 steps will be done automatically if user clicks modify or delete
                //'a.this sales will update(reduce) the STN i,e reduce the stock
                //'b. then it will create a issue note record(generated by system) in table StoreIss
                //'c.That Issue Note Record(generated) No. will be stored in DCINV table (using StoreIssId field)  for future operations such as modify and delete etc.
                string IdsStr;
                string StoreAdd_Id;
                string T_Val;
                //int i ;
                string tmpTrk;
                long storIssId;
                storIssId = General.Retrieve_Id("select StoreIssId from ToolCribIssue where IssId=" + txtIssId.Text);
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
                    General.Insert_Update_Delete("Delete from StoreIss where Id=" + storIssId);
                }
                //else
                //{
                //    //MessageBox.Show("While creating this record, Stock option was not Choosen... So skipping UPDATING STOCK  for this Record....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                //}
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        //public void chk_for_each_POId_for_completion_of_work() //'finished the table names
        //{
        //    try
        //    {
        //        DataTable Table = General.Get_DBRec_Details("select sum(QtyToSend) as QtyToSend  from MfgPOSub where POId=(select POId from MfgPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " )");
        //        if (Table.Rows.Count != 0)
        //        {
        //            if (Table.Rows[0]["QtyToSend"].ToString() != null)
        //                if (Convert.ToInt16(Table.Rows[0]["QtyToSend"].ToString()) <= 0)
        //                    General.Insert_Update_Delete("update MfgPO set POTally=True where POId=(select POId from MfgPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " )");
        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }
        //}

        public void getGvDetailsIntoTable()
        {
            clsToolCribIssue objToolCribIssue = new clsToolCribIssue();
            try
            {
                int x = dGridDetails.Rows.Count;
                IssGridDetails = General.Grid_to_Table(dGridDetails);
                for (int i = 0; i < x; i++)
                {
                    IssGridDetails.Rows[i]["IssId"] = txtIssId.Text.Trim().ToString();
                    IssGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    IssGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;           
                    IssGridDetails.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    IssGridDetails.Rows[i]["GRNId"] = dGridDetails.Rows[i].Cells["GRNId"].Value;
                    IssGridDetails.Rows[i]["SCNId"] = dGridDetails.Rows[i].Cells["SCNId"].Value;
                    IssGridDetails.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                    
                    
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

        private void ViewFunction()
        {
            try
            {
                new_flag = false;
                clsToolCribIssue objToolCribIssue = new clsToolCribIssue();
                clsVToolCribIssue objVToolCribIssue = new clsVToolCribIssue();

                if ((objToolCribIssue.CountToolCribIssue()) == true)
                {
                    Variabl.gViewForm = "FrmToolCribIssue";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        LoadDefaults();
                        txtIssId.Text = Variabl.gViewValue;

                        objVToolCribIssue = objToolCribIssue.GetToolCribIssue(txtIssId.Text.Trim());

                        txtIssId.Text = objVToolCribIssue.IssId.ToString();
                        txtIssNo.Text = objVToolCribIssue.IssNo.ToString();
                        dtpIssDate.Value = Convert.ToDateTime(objVToolCribIssue.IssDate);
                        cmbIssuedBy.SelectedValue = objVToolCribIssue.IssuedBy;

                        

                        IssGridDetails = objToolCribIssue.GetGridToolCribIssue(txtIssId.Text.Trim());
                        dGridDetails.DataSource = IssGridDetails;
                        double tmpQty;
                        int POId;

                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                            DataTable table,ToolTable = new DataTable();
                            table = objToolCribIssue.LoadDrwCodeDescriptionDetls(tItemId);
                            ToolTable = General.Get_DBRec_Details("Select * from Tools_Master_List Where EnquiryItemId=" + tItemId);

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString(); //General.Retrieve_Name("select ProdName from products where prodid= " + Convert.ToInt16(IssGridDetails.Rows[i]["productid"]));  //table.Rows[0]["ItemName"].ToString();
                                dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" + Convert.ToInt32 (table.Rows[0]["FTCode"]).ToString("00000");
                                dGridDetails.Rows[i].Cells["GRNNo"].Value = (dGridDetails.Rows[i].Cells["GRNId"].Value.ToString()=="0"?"0":General.Retrieve_Name("Select GRNNo from Purchase Where InvId=" + dGridDetails.Rows[i].Cells["GRNId"].Value.ToString()));
                                dGridDetails.Rows[i].Cells["SCNNo"].Value = (dGridDetails.Rows[i].Cells["SCNId"].Value.ToString()=="0"?"0":General.Retrieve_Name("Select SCNPurchaseId from PurchaseSCN Where SCNPurchaseId=" + dGridDetails.Rows[i].Cells["SCNId"].Value.ToString()));
                                dGridDetails.Rows[i].Cells["SCNDate"].Value = (dGridDetails.Rows[i].Cells["SCNId"].Value.ToString() == "0" ? "0" : General.Retrieve_Name("Select SCNPurchaseDate from PurchaseSCN Where SCNPurchaseId=" + dGridDetails.Rows[i].Cells["SCNId"].Value.ToString()));
                                POId= General.Retrieve_Id("Select PONo from Purchase Where InvId=" + dGridDetails.Rows[i].Cells["GRNId"].Value.ToString());
                                dGridDetails.Rows[i].Cells["Rate"].Value = (dGridDetails.Rows[i].Cells["GRNId"].Value.ToString() == "0" ? "0" : General.Retrieve_Name("Select Rate from PurchPOSub Where POId=" + POId + " and ItemId=" + tItemId));
                                dGridDetails.Rows[i].Cells["Mfg_Code"].Value = ToolTable.Rows[0]["Mfg_Code"].ToString(); //General.Retrieve_Name("Select Mfg_Code from Tools_Master_List Where EnquiryItemId=" + tItemId);
                                dGridDetails.Rows[i].Cells["Make"].Value = ToolTable.Rows[0]["Make"].ToString(); //General.Retrieve_Name("Select Make from Tools_Master_List Where EnquiryItemId=" + tItemId);
                                dGridDetails.Rows[i].Cells["Dia"].Value = ToolTable.Rows[0]["Cutting_Dia"].ToString();
                                dGridDetails.Rows[i].Cells["Corner_Radius"].Value = ToolTable.Rows[0]["CorRad"].ToString();
                                dGridDetails.Rows[i].Cells["Shank_Dia"].Value = ToolTable.Rows[0]["Shank_Dia"].ToString();
                                dGridDetails.Rows[i].Cells["Flute_len"].Value = ToolTable.Rows[0]["Flute_Len"].ToString();
                                dGridDetails.Rows[i].Cells["OAL"].Value = ToolTable.Rows[0]["Total_Length"].ToString();
                                dGridDetails.Rows[i].Cells["Flute_Count"].Value = ToolTable.Rows[0]["NoOf_Flutes"].ToString();
                                dGridDetails.Rows[i].Cells["Helix"].Value = ToolTable.Rows[0]["Helix_Angle_ThreadSpec"].ToString();
                                dGridDetails.Rows[i].Cells["Neck_Len"].Value = ToolTable.Rows[0]["Neck_Len"].ToString();
                                dGridDetails.Rows[i].Cells["Neck_Dia"].Value = ToolTable.Rows[0]["Neck_Dia"].ToString();
                                dGridDetails.Rows[i].Cells["Spec"].Value = ToolTable.Rows[0]["Spec"].ToString();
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
                clsToolCribIssue objDC = new clsToolCribIssue();
                
                //getGvDetailsIntoTable();
                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                if (res == DialogResult.Yes)
                {
                    Delete_Details_DcInvId_from_DB(); //'delete the child records in dcInvSub                        
                    if (objDC.DeleteToolCribIssue(Convert.ToInt16(txtIssId.Text)) == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        funClear();
                    }
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        //private void lblForm39_Click(object sender, EventArgs e)
        //{
        //    Variabl.gpr_table = "DCINV";
        //    Variabl.gDcInvoiceID = Convert.ToInt32(txtIssId.Text.Trim());
        //    Variabl.gC_FORMVAL = 3;

        //    clsVForm39 objVForm39 = new clsVForm39();
        //    clsVForm39.TransMode = CmbTransport.Text;
        //    clsVForm39.VehicleNo = cmbVehicleno.Text;
        //    clsVForm39.InvDate = dtpDCDate.Value;
        //    objVForm39.DocuNature = "DC No:" + txtIssNo.Text + " Dated: " + dtpDCDate.Value.ToString("dd/MM/yyyy");
        //    int Good_val = 0;
        //    int sng_totQty = 0;
        //    for (int i = 0; i < dGridDetails.RowCount; i++)
        //    {
        //        sng_totQty = sng_totQty + Convert.ToInt16(dGridDetails.Rows[i].Cells["Qty"].Value);
        //    }
        //    clsVForm39.GoodsQty = sng_totQty + " " + General.Retrieve_Name("select Measureunit from Item where ItemId=" + dGridDetails.Rows[0].Cells["ItemId"].Value + "");
        //    clsVForm39.GoodsVal = Good_val;

        //    FrmForm39 FrmForm39 = new FrmForm39();
        //    FrmForm39.ShowDialog();
        //}

        //private void lblRejRework_Click(object sender, EventArgs e)
        //{
        //    Variabl.gpr_table = "DCINV";
        //    Variabl.gdcRinvRpo = "MFG";
        //    Variabl.gDcInvoiceID = Convert.ToInt32(txtIssId.Text.Trim());
        //    Variabl.gC_FORMVAL = 3;
        //    FrmRejection FrmRejection = new FrmRejection(cmbCust.Text.Trim());
        //    FrmRejection.ShowDialog();
        //}

        private void btnPrintTaxInv_Click(object sender, EventArgs e)
        {
            int MaxRows;
            int CurrSheet = 1;
            double calc_no_of_sheets, dblTotalDCQty;
            int X;
            int rc;
            int a;
            int i;
            string tmp,strtempUnit;
            dblTotalDCQty = 0;
            if (dGridDetails.Rows.Count > 0)
            {
                //if (General.Chk_Rec_Exist("Select * from Misc") == false)
                //{
                //    MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                //    return;
                //}

                Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\ToolCribIssue.xlt";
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
                    a = 3;
                    
                    worksheet.Cells[1, 1] = txtIssNo.Text + "," + cmbIssuedBy.SelectedValue + "," + dtpIssDate.Value.ToString("dd/MM/yyyy hh:mm ");
                    
                    rc = 0;
                    CurrSheet = 1;
                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                    worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                    for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
                    {
                        worksheet.Cells[rc + a, 1] = dGridDetails.Rows[X].Cells["SlNo"].Value.ToString();
                        worksheet.Cells[rc + a, 2] = dGridDetails.Rows[X].Cells["StoreAddId"].Value.ToString();
                        worksheet.Cells[rc + a, 3] = dGridDetails.Rows[X].Cells["FTCode"].Value.ToString();
                        worksheet.Cells[rc + a, 4] = dGridDetails.Rows[X].Cells["Mfg_Code"].Value.ToString();
                        worksheet.Cells[rc + a, 5] = dGridDetails.Rows[X].Cells["Make"].Value.ToString();
                        worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
                        worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["Spec"].Value.ToString();
                        worksheet.Cells[rc + a, 8] = dGridDetails.Rows[X].Cells["Qty"].Value.ToString();
                        worksheet.Cells[rc + a, 9] = dGridDetails.Rows[X].Cells["GRNNo"].Value.ToString();
                        worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["SCNNo"].Value.ToString();
                        worksheet.Cells[rc + a, 11] = dGridDetails.Rows[X].Cells["SCNDate"].Value.ToString();
                        worksheet.Cells[rc + a, 12] = dGridDetails.Rows[X].Cells["Rate"].Value.ToString();

                        worksheet.Cells[rc + a, 14] = dGridDetails.Rows[X].Cells["Dia"].Value.ToString();
                        worksheet.Cells[rc + a, 15] = dGridDetails.Rows[X].Cells["Corner_Radius"].Value.ToString();
                        worksheet.Cells[rc + a, 16] = dGridDetails.Rows[X].Cells["Shank_Dia"].Value.ToString();
                        worksheet.Cells[rc + a, 17] = dGridDetails.Rows[X].Cells["Flute_len"].Value.ToString();
                        worksheet.Cells[rc + a, 18] = dGridDetails.Rows[X].Cells["OAL"].Value.ToString();
                        worksheet.Cells[rc + a, 19] = dGridDetails.Rows[X].Cells["Flute_Count"].Value.ToString();
                        worksheet.Cells[rc + a, 20] = dGridDetails.Rows[X].Cells["Helix"].Value.ToString();
                        worksheet.Cells[rc + a, 22] = dGridDetails.Rows[X].Cells["Neck_Len"].Value.ToString();
                        worksheet.Cells[rc + a, 22] = dGridDetails.Rows[X].Cells["Neck_Dia"].Value.ToString();

                        rc = rc + 1;

                        
                    }
                    
                    excelWorkbook.Sheets.Select();
                    //excelWorkbook.PrintPreview();

                    //export to csv file
                    string filename= "ToolCribIssue_" + txtIssNo.Text + "" + cmbIssuedBy.SelectedValue + "" + dtpIssDate.Value.ToString("dd/MM/yyyy hh_mm ") + ".csv";
                    string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    //string csvPath = System.IO.Path.Combine(desktopPath, "ToolCribIssue.csv");
                    string csvPath = System.IO.Path.Combine(desktopPath, filename);

                    // If file exists, delete it
                    if (System.IO.File.Exists(csvPath))
                    {
                        System.IO.File.Delete(csvPath);
                    }

                    // Save the active worksheet as CSV
                    worksheet.SaveAs(csvPath, Microsoft.Office.Interop.Excel.XlFileFormat.xlCSV);
                    MessageBox.Show("","File created!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    //end of export to csv file

                    excelWorkbook = null;
                    app = null;
                    this.Cursor = Cursors.Default;
                   
                } //end try
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message);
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

       

        //private void dGridDetails_Click(object sender, EventArgs e)
        //{
        //    if (dGridDetails.RowCount == 0)
        //        btnAddRecord_Click(sender, e);
        //}

        //private void dGridDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        //{
            
        //}

        //private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        //{
        //    dGridDetails.CurrentCell.Style.BackColor = Color.SkyBlue;
        //}

        //private void FrmDC_KeyUp(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.F5)
        //    {
        //        FrmItem cfFrmItem = new FrmItem();//frm item master
        //        cfFrmItem.ShowDialog(this);
        //    }
        //}

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 46)
            {
                String row;
                row = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString();
                DataRow[] rows;
                rows = IssGridDetails.Select("SlNo = '" + row + "'");
                foreach (DataRow r in rows)
                    IssGridDetails.Rows.Remove(r);
            }
        }

        

        














    }
}
