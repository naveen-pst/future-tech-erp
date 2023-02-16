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
using Excel = Microsoft.Office.Interop.Excel;

namespace eTrans.Forms
{
    public partial class FrmDC : Form
    {
        bool IsRoundoff;
        bool redStock;
        bool new_flag;
        bool key_used;

        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;

        DataTable DCGridDetails = new DataTable();

        public FrmDC()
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
                    lblForm39.Visible = false;
                    lblRejRework.Visible = false;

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
                    lblForm39.Visible = false;
                    lblRejRework.Visible = false;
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
                    lblForm39.Visible = false;
                    lblRejRework.Visible = false;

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
                    lblForm39.Visible = true;
                    lblRejRework.Visible = true;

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
                    lblForm39.Visible = false;
                    lblRejRework.Visible = false;

                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";
                        btnPrintTaxInv.Enabled = true;
                        lblForm39.Visible = false;
                        lblRejRework.Visible = false;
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
                    lblForm39.Visible = true;
                    lblRejRework.Visible = true;

                    break;
            }
        }
        private void FrmDC_Load(object sender, EventArgs e)
        {
            new_flag = false;
            key_used = false;
            User_Value = General.Retrieve_Id("select mnuMfgDcInvoice from [UserRights] Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmDcInvoice'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into [OnLineUsers]([DateT],[SysId],[UserId],[UserVal],[ScreenId])VALUES ('" + DateTime.Now.ToShortDateString() + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");

            Variabl.gIs1DCto1Inv_MFGSALES = Convert.ToBoolean(General.Retrieve_Name("select sales1to1 from MiscMore"));
            IsRoundoff = Convert.ToBoolean(General.Retrieve_Name("select RoffSales from Misc"));
            redStock = Convert.ToBoolean(General.Retrieve_Name("select RedStkM from misc"));
            ClearFields();

            if (redStock == false)
                dGridDetails.Columns["StkQty"].Visible = false;

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
          
        }

        public void ClearFields()
        {
            try
            {
                

                DCGridDetails = General.Clear_Grid("DcInvSub", "DcInvId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = DCGridDetails;
                General.ClearControls(this);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            General.Load_Combo(cmbCust, "select * from customer order by CustName");
            General.Load_Combo1(CmbTransport, "Select distinct(Transport) from Dcinv where  Transport<>'' ");
            General.Load_Combo1(cmbVehicleno, "Select distinct(VehicleNo) from Dcinv where  VehicleNo<>'' ");
            General.Load_Combo1(CmbTransfrom, "Select distinct(TransFrom) from Dcinv where  TransFrom<>'' ");
            General.Load_Combo1(CmbTransTo, "Select distinct(TransTo) from Dcinv where  TransTo<>'' ");
        }

        private void cmbCust_Leave(object sender, EventArgs e)
        {
            
            clsDC objDC = new clsDC();
            clsVDC objVDC = new clsVDC();

            if (cmbCust.Text != "" && cmbCust.Text != "System.Data.DataRowView")
            {
                 objDC.GetCustomerDetails(cmbCust, cmbPONo, ItemCode, new_flag);

                DCGridDetails = General.Clear_Grid("DcInvSub", "DcInvId");
                dGridDetails.DataSource = DCGridDetails;
                cmbPONo.SelectedIndex = -1;
            }

        }

        private void cmbCust_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DCGridDetails = General.Clear_Grid("DcInvSub", "DcInvId");
            dGridDetails.DataSource = DCGridDetails;
            cmbPONo.SelectedIndex = -1;
            btnAddRecord.Enabled = true;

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

            txtDCNo.Text = General.Get_New_DCNo("DcInv").ToString();
            txtDcInvId.Text = General.Get_New_Id("DcInv", "DcInvId");          

            cmbCust.Focus();
        }

        private void cmbPONo_Leave(object sender, EventArgs e)
        {
            clsDC objDC = new clsDC();
            objDC.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
            objDC.Laod_GridDetails(ItemCode, ItemName, UOM, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            clsDC objDC = new clsDC();
            clsVDC objVDC  = new clsVDC();
            if (cmbCust.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select From Customer...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                cmbCust.Focus();
            }
            if (cmbPONo.Items.Count > 0 && cmbPONo.SelectedIndex == -1)
            {
                MessageBox.Show(Form.ActiveForm, "Please select  a PONo from the List...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                cmbPONo.Focus();
            }
            else
            {
                if (CheckblankRow() == false)
                {
                    DataRow dRow;
                    dRow = DCGridDetails.NewRow();
                    dRow["DcInvId"] = txtDcInvId.Text.Trim();
                    //dRow["ItemCode"] = "";
                    //dRow["ItemName"] = "";
                    //dRow["UOM"] = "";
                    dRow["ItemID"] = 0;
                    dRow["Qty"] = 0;
                    //dRow["UOM"] = "";
                    dRow["GrossWt"] = 0;
                    dRow["QtyPkt"] = "";
                    dRow["DcRowRem"] = "";
                    DCGridDetails.Rows.Add(dRow);
                    dGridDetails.DataSource = DCGridDetails;
                    dGridAddSlno();
                }
                objDC.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                objDC.Laod_GridDetails(ItemCode, ItemName, UOM, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
            }
        }

        public bool CheckblankRow()
        {
            bool res = false;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {

                if (tGVRow.Cells["ItemId"].Value.ToString() == "0" || tGVRow.Cells["Qty"].Value.ToString() == "0" || tGVRow.Cells["UOM"].Value.ToString() == "" )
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

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                clsDC objDC = new clsDC();
                clsVDC objVDC = new clsVDC();

                int tItemId = 0;
                string tItemCode;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["GrossWt"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["GrossWt"].Value = 0;               

                if (e.ColumnIndex == dGridDetails.Columns["ItemCode"].Index && e.RowIndex >= 0)
                {
                    tItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value);
                    tItemCode = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();

                    objDC.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                    objVDC = objDC.Laod_GridDetails_ItemName_Change(tItemId, Convert.ToInt16(cmbCust.SelectedValue), cmbPONo.Text, Convert.ToInt16(txtDcInvId.Text), redStock, btnEdit);
                    DataTable table = new DataTable();
                    table = objDC.LoadDescriptionDetls(tItemId, Convert.ToInt32(cmbPONo.SelectedValue));
                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        if (cmbPONo.Text != "")
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POId"].Value = table.Rows[0]["POId"].ToString();
                        //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = table.Rows[0]["Qty"].ToString();
                        //tRate = Convert.ToDecimal(table.Rows[0]["Rate"].ToString());
                    }                   

                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = objVDC.POBalQty;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value = objVDC.StkQty;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor = objVDcInvoice.CellColour;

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
            dGridDetails_CurrentCellDirtyStateChanged(sender, new EventArgs());
        }

        private void dGridDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            dGridDetails_CurrentCellDirtyStateChanged(sender, new EventArgs());
            clsDC objDC = new clsDC();
            clsVDC objVDC = new clsVDC();
            int tItemId = 0;
            string tItemCode;
            decimal BalQtyToSend;
            if (e.ColumnIndex == dGridDetails.Columns["Qty"].Index && e.RowIndex >= 0)
            {
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
                tItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
                tItemCode = General.Retrieve_Name("select ItemCode from Item where ItemId=" + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value + " "); //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();
                BalQtyToSend = General.Retrieve_Decimal("select sum(QtyToSend) from MfgPOsub where ItemId=" + tItemId + " and POId = (select POId from MfgPO where CustId=" + cmbCust.SelectedValue + " and pono='" + cmbPONo.Text.Replace("'", "''") + "' and POTally=false)");
                if (redStock == true)
                {
                    //msflex.Col = 11  //'this statement is used to avoid the following block to work repeatedly. using msflex.cellfontbold
                    if (btnEdit.Enabled == true && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Style.BackColor == System.Drawing.Color.Red)
                    {
                        if (tItemId != 0)
                            if (General.Chk_Rec_Exist("select dcInvId  from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  custId=" + cmbCust.SelectedValue + " and DcInvid=" + Convert.ToInt32(txtDcInvId.Text) + ")") == true)
                                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value = General.Retrieve_Id("select sum(balqty) from StoreAddSub where ItemId=" + tItemId);
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Style.ForeColor = System.Drawing.Color.Red;
                    }
                    //msflex.Col = 5 'resetting col to 5 which was set to 5 above
                    if (Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) > Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value))
                    {
                        MessageBox.Show(Form.ActiveForm, "Qty should not be greater than " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value, "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value;
                    }
                }
                objDC.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                if (objDC.tIsPoAvail == true)
                {
                    //msflex.Col = 12  //'this statement is used to avoid the following block to work repeatedly. using msflex.cellfontbold
                    //if (btnEdit.Enabled == true && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor == System.Drawing.Color.Red)
                    if (btnEdit.Enabled == true )
                    {
                        if (tItemId != 0)
                            if (General.Chk_Rec_Exist("select dcInvId  from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and custId=" + cmbCust.SelectedValue + " and DcInvid=" + Convert.ToInt32(txtDcInvId.Text) + ")") == true)
                                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value =  BalQtyToSend  + General.Retrieve_Id("select Qty from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and custId=" + cmbCust.SelectedValue + " and DcInvid=" + Convert.ToInt32(txtDcInvId.Text) + ")");

                        //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor = System.Drawing.Color.Red;
                    }
                    //msflex.Col = 5 'resetting col to 5 which was set to 6 above
                    if (Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) > Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value))
                    {
                        MessageBox.Show(Form.ActiveForm, "Qty should not be greater than " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value, "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value;
                    }
                }
            }

            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"])
            {
                ClassValidation.validFloat_Gridview_Validating(e);
            }
            dGridDetails.EndEdit();
        }



        private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["GrossWt"])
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
        private void CheckKey(object sender, KeyPressEventArgs e)
        {
            if (dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["QtyPkt"] && dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["DcRowRem"] && dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["ItemName"])
            {
                if (!char.IsControl(e.KeyChar)
                    && !char.IsDigit(e.KeyChar)
                    && e.KeyChar != '.')
                {
                    e.Handled = true;
                }
            }
        }

        private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == 13)
            {
                int iColumn = dGridDetails.CurrentCell.ColumnIndex;
                int iRow = dGridDetails.CurrentCell.RowIndex;
                int iRowCount = dGridDetails.Rows.Count;
                if (iColumn == dGridDetails.Columns["DcRowRem"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value) != 0)
                {
                    btnAddRecord_Click(sender, e);
                    if (dGridDetails.Rows.Count == iRowCount + 1)
                    dGridDetails.CurrentCell = dGridDetails["ItemCode", iRow + 1];
                }
                //else
                //{
                    
                //    dGridDetails.CurrentCell = dGridDetails[iColumn + 1, iRow];
                //}                
            }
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
                        //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                        //dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
                    }
                }
                e.ThrowException = false;
            }
        }

        public bool isvalid()
        {
            if (cmbCust.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Select a customer Name.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (cmbCust.Enabled == true)
                    cmbCust.Focus();
                return false;
            }
            else if (txtDCNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the Invoice Number .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (txtDCNo.Enabled == true)
                    txtDCNo.Focus();
                return false;
            }            
            else if (getValidForFlex() == false)
            {
                return false;
            }
            else if (POBalQty1() == false)
            {
                return false;
            }
            return true;
        }

        public bool POBalQty1()
        {
            clsDC objDC = new clsDC();
            int x = dGridDetails.Rows.Count;
            objDC.IsPoAvail(this, Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POId"].Value), Convert.ToInt32(cmbCust.SelectedValue));
            if (objDC.tIsPoAvail == true)
            {
                for (int i = 0; i < x; i++)
                {
                    if (Convert.ToDecimal(dGridDetails.Rows[i].Cells["POBalQty"].Value) < Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value))
                    {
                        MessageBox.Show(Form.ActiveForm, "Qty shold not be greater than POBalQty .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        dGridDetails.Rows[i].Cells["Qty"].Value = dGridDetails.Rows[i].Cells["POBalQty"].Value;
                        return false;
                    }
                }
            }
            return true;
        }

        public bool getValidForFlex()
        {
            // foreach (DataRow dRow in DCInvoiceGridDetails.Rows)
            foreach (DataGridViewRow dRow in dGridDetails.Rows)
            {
                if (General.Chk_Rec_Exist("select Count(*) from Item where ItemCode='" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "'") == false)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Item does not exist ... Do you want to create?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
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
            }
            return true;
        }

        public bool check_For_Duplication()
        {
            //for booktype=1 'all books separate
            //for booktype=2 'lab and mfg combined and subcon separate book
            //for booktype=3 'all combined in one book
            if (HomePage.BookTypeDC == 1 || HomePage.BookTypeDC == 2 || HomePage.BookTypeDC == 3)
            {
                if (General.Chk_Rec_Exist("select count(*) from DcInv where DcNo='" + txtDCNo.Text.Replace("'", "''") + "' and dcdate between #4/1/" + General.get_FinYear(dtpDCDate.Value) + "# and #3/31/" + (General.get_FinYear(dtpDCDate.Value) + 1) + " 23:59# and DcInvId <>" + txtDcInvId.Text) == true)
                {
                    MessageBox.Show(Form.ActiveForm, " A Record with same DC NO. already exists ...", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return false;
                }
            }
            if (HomePage.BookTypeDC == 2 || HomePage.BookTypeDC == 3)
            {
                if (General.Chk_Rec_Exist("select count(*) from DcOutgoingInv where dcno='" + txtDCNo.Text.Replace("'", "''") + "' and dcdate  between #4/1/" + General.get_FinYear(dtpDCDate.Value) + "# and #3/31/" + (General.get_FinYear(dtpDCDate.Value) + 1) + " 23:59#") == true) //check with dcno only
                {
                    MessageBox.Show(Form.ActiveForm, " A Record with Same DC NO. already made for SALES - Labour Work .", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return false;
                }
            }
            if (HomePage.BookTypeDC == 3)
            {
                if (General.Chk_Rec_Exist("select count(*) from DCSubConOutgoing where DcNo='" + txtDCNo.Text.Replace("'", "''") + "' and dcdate between #4/1/" + General.get_FinYear(dtpDCDate.Value) + "# and #3/31/" + (General.get_FinYear(dtpDCDate.Value) + 1) + " 23:59#") == true) //check with dcno only
                {
                    MessageBox.Show(Form.ActiveForm, " A Record with Same DC NO. already made for SUB CONTRACT .", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return false;
                }
            }
            return true;
        }


        private void funSave()
        {
            clsDC objDC = new clsDC();
            clsVDC objVDC = new clsVDC();
            try
            {     bool ckh_Modi=true;
                if (btnEdit.Enabled == true)
                {
                   ckh_Modi= objDC.chk_for_modi_or_Del(Convert.ToInt32(txtDcInvId.Text.Trim()), txtDCNo.Text.Trim(), "Modification");
                }

                if (ckh_Modi == true)
                {
                    if (isvalid() == true)
                    {
                        if (check_For_Duplication() == false)
                        {
                            MessageBox.Show(Form.ActiveForm, "Invoice Number already exists...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            txtDCNo.Focus();
                            return;
                        }
                        objVDC.DcInvId = Convert.ToInt32(txtDcInvId.Text.Trim());
                        objVDC.CustomerId = Convert.ToInt32(cmbCust.SelectedValue);
                        objVDC.DCNo = txtDCNo.Text.Trim();
                        objVDC.DCDate = dtpDCDate.Value;
                        //objVDcInvoice.Cust = cmbCust.Text.Trim();
                        objVDC.PONo = cmbPONo.Text.Trim();
                        objVDC.PODate = dtpPODate.Value;
                        objVDC.eSugam = txteSugam.Text.Trim();
                        objVDC.eSugamDate = dtpeSugam.Value;
                        objVDC.Transport = CmbTransport.Text.Trim();
                        objVDC.Vehicleno = cmbVehicleno.Text.Trim();
                        objVDC.Transfrom = CmbTransfrom.Text.Trim();
                        objVDC.TransTo = CmbTransTo.Text.Trim();
                        objVDC.Rem = txtRem.Text.Trim();

                        if (chkDCSigned.Checked == true)
                            objVDC.DCSigned = false;
                        else
                            objVDC.DCSigned = false;
                        objVDC.CompanyId = Variabl.gCompanyId;

                        DialogResult res;
                        if (btnAdd.Text == "&Save")
                            res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                        else
                            res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                        if (res == DialogResult.Yes)
                        {
                            objVDC.DcInvId = Convert.ToInt32(txtDcInvId.Text.Trim());
                            txtDcInvId.Text = objVDC.DcInvId.ToString();
                            objDC.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));

                            if (new_flag == false)//if suppose user changes any customer name etc, SO updation first
                                objDC.Update_Dele_With_MfgPO(txtDcInvId.Text.Trim());

                            getGvDetailsIntoTable();
                            NoOfItems = DCGridDetails.Rows.Count;

                            if (objDC.SaveDC(objVDC, NoOfItems, btnAdd) == true)
                            {
                                if (new_flag == false)   //'since NV may takes place in the changes the following code should not be disturbed  for modify status
                                    Delete_Details_DcInvId_from_DB();

                                objDC.SaveGridDC(DCGridDetails, txtDcInvId.Text.Trim());
                                if (objDC.tIsPoAvail == true)
                                    chk_for_each_POId_for_completion_of_work();
                                if (redStock == true)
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
                storIssId = General.Retrieve_Id("select StoreIssId from DcInv where dcinvid=" + txtDcInvId.Text);
                if (new_flag == true || storIssId != 0)
                {
                    new_storIss_id = objDC.add_New_rec_StoreIss(dtpDCDate.Value, cmbCust.Text);
                    General.Insert_Update_Delete("update DcInv set storeIssId=" + new_storIss_id + " where dcinvid=" + txtDcInvId.Text);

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
                    objDC.Update_Stock_StoreIssueSub(Table, txtDcInvId.Text.Trim());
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
            General.Insert_Update_Delete("delete  from DcInvSub where DcInvId=" + txtDcInvId.Text + " and DcInvSub=false");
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
                storIssId = General.Retrieve_Id("select StoreIssId from DcInv where DcInvId=" + txtDcInvId.Text + " And DcInv = True ");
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

        public void chk_for_each_POId_for_completion_of_work() //'finished the table names
        {
            try
            {
                DataTable Table = General.Get_DBRec_Details("select sum(QtyToSend) as QtyToSend  from MfgPOSub where POId=(select POId from MfgPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " )");
                if (Table.Rows.Count != 0)
                {
                    if (Table.Rows[0]["QtyToSend"].ToString() != null)
                        if (Convert.ToInt16(Table.Rows[0]["QtyToSend"].ToString()) <= 0)
                            General.Insert_Update_Delete("update MfgPO set POTally=True where POId=(select POId from MfgPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " )");
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void getGvDetailsIntoTable()
        {
            clsDC objDC = new clsDC();
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    DCGridDetails.Rows[i]["DcInvId"] = txtDcInvId.Text.Trim().ToString();
                    DCGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    //DCInvoiceGridDetails.Rows[i]["POId"] = dGridDetails.Rows[i].Cells["POId"].Value;
                    //DCInvoiceGridDetails.Rows[i]["DcNo"] = dGridDetails.Rows[i].Cells["DcNo"].Value;
                    DCGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    // Introduce ProductID

                    if (General.Chk_Rec_Exist("select count(*) from ProductS where ProdName='" + dGridDetails.Rows[i].Cells["ItemName"].Value + "'") == false)
                    {
                        int ProdId;
                        ProdId = General.Retrieve_Id("Select max(ProdId) from ProductS") + 1;

                        string tQuery = "INSERT INTO [ProductS] ([ProdId],[ProdName],[ItemId]) VALUES " +
                            "(" + ProdId + ",'" + dGridDetails.Rows[i].Cells["ItemName"].Value + "'," + dGridDetails.Rows[i].Cells["ItemId"].Value + ")";

                        General.Execute_Query(tQuery);
                    }
                    DCGridDetails.Rows[i]["ProductId"] = General.Retrieve_Id("select ProdId from ProductS where ProdName='" + dGridDetails.Rows[i].Cells["ItemName"].Value + "'");
                    //DCInvoiceGridDetails.Rows[i]["ItemCode"] = dGridDetails.Rows[i].Cells["ItemCode"].Value;
                    //DCInvoiceGridDetails.Rows[i]["ItemName"] = dGridDetails.Rows[i].Cells["ItemName"].Value;
                    DCGridDetails.Rows[i]["UOM"] = dGridDetails.Rows[i].Cells["UOM"].Value;
                    DCGridDetails.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    //DCGridDetails.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                    //DCGridDetails.Rows[i]["Discount"] = dGridDetails.Rows[i].Cells["Discount"].Value;
                    //DCGridDetails.Rows[i]["Tax"] = dGridDetails.Rows[i].Cells["Tax"].Value;
                    //DCGridDetails.Rows[i]["Amount"] = dGridDetails.Rows[i].Cells["Amount"].Value;
                    //DCInvoiceGridDetails.Rows[i]["POBalQty"] = dGridDetails.Rows[i].Cells["POBalQty"].Value;
                    //DCInvoiceGridDetails.Rows[i]["StkQty"] = dGridDetails.Rows[i].Cells["StkQty"].Value;
                    if (!Convert.IsDBNull(dGridDetails.Rows[i].Cells["GrossWt"].Value))
                        DCGridDetails.Rows[i]["GrossWt"] = dGridDetails.Rows[i].Cells["GrossWt"].Value;
                    else
                        DCGridDetails.Rows[i]["GrossWt"] = 0; 
                    //DCGridDetails.Rows[i]["GrossWt"] = dGridDetails.Rows[i].Cells["GrossWt"].Value;
                    DCGridDetails.Rows[i]["QtyPkt"] = dGridDetails.Rows[i].Cells["QtyPkt"].Value;
                    DCGridDetails.Rows[i]["DcRowRem"] = dGridDetails.Rows[i].Cells["DcRowRem"].Value;
                    DCGridDetails.Rows[i]["DcInvSub"] = true;

                    DCGridDetails.Rows[i]["RejQty"] = 0;
                    DCGridDetails.Rows[i]["RewQty"] = 0;
                    DCGridDetails.Rows[i]["RejRowRem"] = "";

                    //objDcInvoice.SaveGridDCInvoice(DCInvoiceGridDetails, txtDcInvId.Text.Trim());
                    objDC.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                    if (objDC.tIsPoAvail == true)
                    {
                        DataTable Table = General.Get_DBRec_Details("select QtyToSend from MfgPOsub where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + " and QtyToSend>0  and POId = (select POId from MfgPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " ) order by POId");
                        if (Table.Rows.Count != 0)
                        {
                            decimal tQtyToSend;
                            tQtyToSend = Convert.ToDecimal(Table.Rows[0]["QtyToSend"]) - Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value);
                            General.Insert_Update_Delete("update MfgPOsub set QtyToSend = " + tQtyToSend + " where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + " And QtyToSend>0  and POId = (select POId from MfgPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " ) ");
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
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
                clsDC objDC = new clsDC();
                clsVDC objVDC = new clsVDC();

                if ((objDC.CountDcInvoice()) == true)
                {
                    Variabl.gViewForm = "FrmDC";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        LoadDefaults();
                        txtDcInvId.Text = Variabl.gViewValue;

                        objVDC = objDC.GetDcInv(txtDcInvId.Text.Trim());

                        txtDcInvId.Text = objVDC.DcInvId.ToString();
                        cmbCust.Text = objVDC.CustomerId.ToString();
                        cmbCust.Text = General.Retrieve_Name("select CustName from Customer where CustId=" + objVDC.CustomerId + "");
                        if (objVDC.PONo != "")
                        {
                            General.Load_Combo(cmbPONo, "select * from MfgPO where poid in(select poid from mfgposub where itmcancl=false)and CustId=" + objVDC.CustomerId + "  and cancl=false");
                            cmbPONo.Text = objVDC.PONo.ToString();
                        }
                        txtDCNo.Text = objVDC.DCNo.ToString();
                        dtpDCDate.Value = Convert.ToDateTime(objVDC.DCDate);
                        //objVDcInvoice.Cust = cmbCust.Text.Trim();
                        dtpPODate.Value = Convert.ToDateTime(objVDC.PODate);
                        txteSugam.Text = objVDC.eSugam;
                        dtpeSugam.Value = Convert.ToDateTime(objVDC.eSugamDate);
                        CmbTransport.Text = objVDC.Transport;
                        cmbVehicleno.Text = objVDC.Vehicleno;
                        CmbTransfrom.Text = objVDC.Transfrom;
                        txtRem.Text = objVDC.Rem;
                        CmbTransTo.Text = objVDC.TransTo;
                       if (objVDC.DCSigned == true)
                            chkDCSigned.Checked = true;
                        
                        //objVDcInvoice.CompanyId = Variabl.gCompanyId;

                        //clsDC objDC = new clsDC();
                        objDC.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                        objDC.Laod_GridDetails(ItemCode, ItemName, UOM, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));

                        DCGridDetails = objDC.GetGridDC(txtDcInvId.Text.Trim());
                        dGridDetails.DataSource = DCGridDetails;
                        double tmpQty;

                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                            DataTable table = new DataTable();
                            table = objDC.LoadDrwCodeDescriptionDetls(tItemId);

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                                dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("select ProdName from products where prodid= " + Convert.ToInt16(DCGridDetails.Rows[i]["productid"]));  //table.Rows[0]["ItemName"].ToString();
                                dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();

                                if (General.Chk_Rec_Exist("select count(*) from DcInv where InvAsPerRej=true and DcInvId=" + Convert.ToInt16(DCGridDetails.Rows[i]["DcInvId"].ToString())) == true)
                                    tmpQty = Convert.ToInt16(DCGridDetails.Rows[i]["Qty"]) - Convert.ToInt16(DCGridDetails.Rows[i]["rejQty"]) - Convert.ToInt16(DCGridDetails.Rows[i]["rewQty"]);
                                else
                                    tmpQty = Convert.ToDouble(DCGridDetails.Rows[i]["Qty"]);
                                dGridDetails.Rows[i].Cells["Qty"].Value = tmpQty;
                                if (redStock == true)
                                    dGridDetails.Rows[i].Cells["StkQty"].Value = General.Retrieve_Id("select sum(balqty) from StoreAddSub where ItemId=" + tItemId);
                                if (objVDC.PONo != "")
                                    dGridDetails.Rows[i].Cells["POBalQty"].Value = General.Retrieve_Id("select sum(QtyToSend) from MfgPOsub where ItemId=" + tItemId + " and POId = (select POId from MfgPO where CustId=" + cmbCust.SelectedValue + " and pono='" + cmbPONo.Text.Replace("'", "''") + "' and POTally=false)");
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
                clsDC objDC = new clsDC();
                if (objDC.chk_for_modi_or_Del(Convert.ToInt16(txtDcInvId.Text), txtDCNo.Text, "Deletion") == true)
                {
                    //getGvDetailsIntoTable();
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    if (res == DialogResult.Yes)
                    {
                        objDC.Update_Dele_With_MfgPO(txtDcInvId.Text);
                        Delete_Details_DcInvId_from_DB(); //'delete the child records in dcInvSub                        
                        if (objDC.DeleteDcInvoice(Convert.ToInt16(txtDcInvId.Text)) == true)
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
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void lblForm39_Click(object sender, EventArgs e)
        {
            Variabl.gpr_table = "DCINV";
            Variabl.gDcInvoiceID = Convert.ToInt32(txtDcInvId.Text.Trim());
            Variabl.gC_FORMVAL = 3;

            clsVForm39 objVForm39 = new clsVForm39();
            clsVForm39.TransMode = CmbTransport.Text;
            clsVForm39.VehicleNo = cmbVehicleno.Text;
            clsVForm39.InvDate = dtpDCDate.Value;
            objVForm39.DocuNature = "DC No:" + txtDCNo.Text + " Dated: " + dtpDCDate.Value.ToString("dd/MM/yyyy");
            int Good_val = 0;
            int sng_totQty = 0;
            for (int i = 0; i < dGridDetails.RowCount; i++)
            {
                sng_totQty = sng_totQty + Convert.ToInt16(dGridDetails.Rows[i].Cells["Qty"].Value);
            }
            clsVForm39.GoodsQty = sng_totQty + " " + General.Retrieve_Name("select Measureunit from Item where ItemId=" + dGridDetails.Rows[0].Cells["ItemId"].Value + "");
            clsVForm39.GoodsVal = Good_val;

            FrmForm39 FrmForm39 = new FrmForm39();
            FrmForm39.ShowDialog();
        }

        private void lblRejRework_Click(object sender, EventArgs e)
        {
            Variabl.gpr_table = "DCINV";
            Variabl.gdcRinvRpo = "MFG";
            Variabl.gDcInvoiceID = Convert.ToInt32(txtDcInvId.Text.Trim());
            Variabl.gC_FORMVAL = 3;
            FrmRejection FrmRejection = new FrmRejection(cmbCust.Text.Trim());
            FrmRejection.ShowDialog();
        }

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
                if (General.Chk_Rec_Exist("Select * from Misc") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\mfgdc.xlt";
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
                    a = 22;
                    MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='mfgdc'");

                    // Print Company Address
                    worksheet.Cells[2, 1] = "TEXSPACE SOLUTIONS";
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
                    worksheet.Cells[10, 2] = cmbCust.Text;
                    temp = General.Retrieve_Name("select CustAddr from Customer where CustName='" + General.ReplStr(cmbCust.Text, "'", "''") + "'");
                    arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    AddLineNo = 11;
                    Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 2] = arr[i];
                    }
                    // Endof Print Customer Addresss







                    DataTable Table = General.Get_DBRec_Details("Select * from Misc");
                    if (Table.Rows.Count != 0)
                    {
                        if (Table.Rows[0]["MyVATRegNo"].ToString() != "")
                        {
                            worksheet.Cells[6, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString();
                            if (Table.Rows[0]["MyPANNo"].ToString() != "")
                            {
                                worksheet.Cells[6, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString();
                                if (Table.Rows[0]["MyCSTNo"].ToString() != "")
                                    worksheet.Cells[6, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString() + " CST : " + Table.Rows[0]["MyCSTNo"].ToString();
                            }
                        }
                    }

                    Table = General.Get_DBRec_Details("select CSTno,LSTno, VATRegNo from Customer where CustName = '" + General.ReplStr(cmbCust.Text, "'", "''") + "'");
                    if (Table.Rows[0]["VATRegNo"].ToString() != "")
                    {
                        worksheet.Cells[14, 2] = "TIN : " + Table.Rows[0]["VATRegNo"].ToString();
                        if (Table.Rows[0]["CSTno"].ToString() != "")
                        {
                            worksheet.Cells[14, 2] = "TIN : " + Table.Rows[0]["VATRegNo"].ToString() + " CST No : " + Table.Rows[0]["CSTno"].ToString();
                        }
                    }

                    worksheet.Cells[68,4] = "For" +" "+ Variabl.gCompanyName;
                    worksheet.Cells[19, 2] = "Vendor Code: " + General.Retrieve_Name("SELECT Vendcode FROM CUSTOMER WHERE CUSTNAME='" + General.ReplStr(cmbCust.Text, "'", "''") +"'");
                    worksheet.Cells[10, 7] = txtDCNo.Text ;
                    worksheet.Cells[11, 7] = dtpDCDate.Value;
                    worksheet.Cells[15, 8] =  CmbTransport.Text;
                    worksheet.Cells[16, 8] = cmbVehicleno.Text;
                    
                    //Have to write Remove_setBrackets_N_duplicates(txtDcNo.Text) function
                    string tmp2,tmp3,tmp4,tmp5;
                    char sep;
                    sep = Convert.ToChar(Keys.Return);
                    tmp = txtRem.Text;
                    
                    
                    if (tmp.Length > 2)
                    {
                        worksheet.Cells[54,2] = General.Str_Split_Using_Separator(tmp, sep, 0);
                        tmp2 = General.Str_Split_Using_Separator(tmp, sep, 1);

                        if (tmp2.Length > 2)
                        {
                            worksheet.Cells[55, 2] = tmp2.Substring(1);
                            worksheet.Cells[56, 2] = tmp2.Substring(2);
                            worksheet.Cells[57, 2] = tmp2.Substring(3);

                        } 
                        

        
                    }

                    if (dGridDetails.Rows.Count > MaxRows + 1)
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
                            worksheet.Cells[75, 1] = "Page " + X + " of " + CurrSheet;

                        }

                    }
                    else
                    {
                        worksheet.Cells[75, 1] = "";
                    }

                    rc = 0;
                    CurrSheet = 1;
                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                    worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                    for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
                    {

                        worksheet.Cells[rc + a, 1] = dGridDetails.Rows[X].Cells["SlNo"].Value.ToString();
                        worksheet.Cells[rc + a, 2] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + " " + dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
                        strtempUnit = General.Retrieve_Name("select MeasureUnit from Item where ItemCode='" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString().Replace("'","''") + "'");  //(Trim(msflex.TextMatrix(X, 1)), "'", "''") & "'");
                        worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["Qty"].Value.ToString() + strtempUnit;
                        dblTotalDCQty = dblTotalDCQty + Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value);
                       
                        rc = rc + 1;

                        if (rc == MaxRows)
                        {
                            rc = 0;
                            CurrSheet = CurrSheet + 1;

                            if (CurrSheet <= excelSheets.Count)
                            {

                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                                worksheet.Cells[rc + a - 1, 6] = "Bal. b/f ";//.activesheet.cells(rc + a - 1, 6).Value = "Bal. b/f "
                                worksheet.Cells[52, 7] = dblTotalDCQty + " " + strtempUnit;//.activesheet.cells(rc + a - 1, 7).Value = dblTotalDCQty & " " & strtempUnit
                            }
                            
                        }
                        else
                        {
                            worksheet.Cells[53, 7] = dblTotalDCQty + " " + strtempUnit;
                        }
                    }
                    // If chkPreformat.Value = 0 Then
                    //    'Code for generating different copies for original, duplicate... etc in same work book 'Jagannath
                    int sheets, h;

                    sheets = excelSheets.Count;
                    for (h = 1; h <= General.Retrieve_Id("Select count(SalesLabour) from MiscMoreSub Where SalesLabour<>''") - 1; h++)
                    {
                        for (i = 1; i <= sheets; i++)
                        {
                            ((Excel.Worksheet)app.ActiveWorkbook.Sheets[i]).Activate();
                            worksheet = (Excel.Worksheet)excelSheets.get_Item(i);
                            worksheet.Copy(After: excelSheets[excelSheets.Count]);
                        }
                    }

                    int k, n;
                    int m = 1;
                    k = sheets;
                    Table = General.Get_DBRec_Details("Select * from MiscMoreSub Where SalesLabour<>''");
                    if (Table.Rows.Count != 0)
                    {
                        for (n = 1; n <= Table.Rows.Count; n++)
                        {
                            for (i = m; i <= k; i++)
                            {
                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[i]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(i);
                                worksheet.PageSetup.RightHeader = Table.Rows[n - 1]["SalesLabour"].ToString();
                                //worksheet.Cells[75, 1] = "Page " + i + " of " + excelSheets.Count;
                                m = m + 1;
                            }
                            k = k + sheets;
                        }
                    }
                    //    'End of code for generating different copies for original, duplicate... etc in same work book 'Jagannath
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

       

        private void dGridDetails_Click(object sender, EventArgs e)
        {
            if (dGridDetails.RowCount == 0)
                btnAddRecord_Click(sender, e);
        }

        private void dGridDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            dGridDetails.CurrentCell.Style.BackColor = Color.SkyBlue;
        }

        private void FrmDC_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                FrmItem cfFrmItem = new FrmItem();//frm item master
                cfFrmItem.ShowDialog(this);
            }
        }

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 46)
            {
                String row;
                row = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString();
                DataRow[] rows;
                rows = DCGridDetails.Select("SlNo = '" + row + "'");
                foreach (DataRow r in rows)
                    DCGridDetails.Rows.Remove(r);
            }
        }

        private void cmbPONo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //try
            //{
            //    //new_flag = false;
            //    clsDC objDc = new clsDC();
            //    clsVDcInvoice objVDC = new clsVDcInvoice();

            //    if (General.Chk_Rec_Exist("Select Count(*) from [MfgPo] where CompanyId = " + Variabl.gCompanyId + "") == true)
            //    {
            //        DCGridDetails = General.Clear_Grid("DcInvSub", "DcInvId");
            //        dGridDetails.AutoGenerateColumns = false;
            //        dGridDetails.DataSource = DCGridDetails;


            //        int POId = Convert.ToInt32(cmbPONo.SelectedValue);



            //        objDc.Laod_GridDetails(ItemCode, ItemName, UOM, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));



            //        DataTable Table = new DataTable();
            //        Table = objDc.GetGridDcInvoice(Convert.ToInt32(cmbPONo.SelectedValue), btnView);
            //        int tmpQty;
            //        for (int i = 0; i < Table.Rows.Count; i++)
            //        {

            //            if (Table.Rows.Count > 0)
            //            {
            //                btnAddRecord_Click(null, null);
            //                dGridDetails.Rows[i].Cells["SlNo"].Value = Table.Rows[i]["SlNo"].ToString();
            //                dGridDetails.Rows[i].Cells["POId"].Value = Table.Rows[i]["POId"].ToString();
            //                //dRow["DcInvId"] = Table.Rows[i]["DcInvId"].ToString();
            //                dGridDetails.Rows[i].Cells["ItemId"].Value = Table.Rows[i]["ItemId"].ToString();
            //                dGridDetails.Rows[i].Cells["UOM"].Value = Table.Rows[i]["UOM"].ToString();
            //                //dGridDetails.Rows[i].Cells["Size"].Value = Table.Rows[i]["Size"].ToString();
            //                //dGridDetails.Rows[i].Cells["Colour"].Value = Table.Rows[i]["Colour"].ToString();
            //                dGridDetails.Rows[i].Cells["Qty"].Value = Convert.ToDouble(Table.Rows[i]["QtyToSend"]);
            //                //dGridDetails.Rows[i].Cells["Rate"].Value = Convert.ToDouble(Table.Rows[i]["Rate"]);
            //                //dGridDetails.Rows[i].Cells["Discount"].Value = Convert.ToDouble(Table.Rows[i]["Discount"]);
            //                //dGridDetails.Rows[i].Cells["DcNo"].Value = DcNo;
            //                dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from Item where ItemId=" + Convert.ToInt32(Table.Rows[i]["ItemId"].ToString()) + "");
            //                dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item where ItemId=" + Convert.ToInt32(Table.Rows[i]["ItemId"].ToString()) + "");  //tmp + ' ' + General.Retrieve_Name("Select ProdName from ProductS where prodid=" + Convert.ToInt32(Table.Rows[i]["productId"].ToString()) + "");
            //                dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + Convert.ToInt32(Table.Rows[i]["ItemId"].ToString()) + "");
            //                //objDc.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
            //                //objDc = objDc.Laod_GridDetails_ItemName_Change(Convert.ToInt16(Table.Rows[i]["ItemId"]), Table.Rows[i]["Size"].ToString(), Table.Rows[i]["Colour"].ToString(), Convert.ToInt16(cmbCust.SelectedValue), Convert.ToInt16(cmbPONo.SelectedValue), Convert.ToInt16(txtDcInvId.Text), redStock, btnEdit);
            //                //dGridDetails.Rows[i].Cells["POBalQty"].Value = objDc.POBalQty;
            //                //dGridDetails.Rows[i].Cells["StkQty"].Value = objDc.StkQty;
            //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = objVDC.POBalQty;
            //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value = objVDC.StkQty;
            //            }
            //        }
            //        //calc_row_amt();
            //        //FunCalculate();
            //    }
            //    else
            //    {
            //        MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    }
            //}
            //catch (Exception ee)
            //{
            //    MessageBox.Show(ee.Message);
            //}
        }

        














    }
}
