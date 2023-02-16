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
using Excel = Microsoft.Office.Interop.Excel;

namespace eTrans.Forms
{
    public partial class FrmDCSubConOut : Form
    {
        frmDCSubConOutGridDetails chfrmDCSubConOutGridDetails = new frmDCSubConOutGridDetails();
        bool new_flag;
        bool key_used;
        bool redStock=false;
        bool Dc_Trans_Made;
        bool DeleteRow_flag = false;
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;

        DataTable SubConDCOutGridDetails = new DataTable();

        public FrmDCSubConOut()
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
                    lblAnnexureII.Visible = false;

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
                    lblAnnexureII.Visible = false;
                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = true;
                    btnReset.Enabled = false;
                    btnPrintTaxInv.Enabled = true;
                    groupBox1.Enabled = false;
                    lblForm39.Visible = false;
                    lblAnnexureII.Visible = false;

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
                    btnDelete.Enabled = true;
                    btnReset.Enabled = true;
                    btnPrintTaxInv.Enabled = false;
                    groupBox1.Enabled = true;
                    //lblForm39.Visible = true;
                    lblAnnexureII.Visible = false;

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
                    lblAnnexureII.Visible = false;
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
                        lblAnnexureII.Visible = false;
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
                    //lblForm39.Visible = true;
                    //lblAnnexureII.Visible = true;
                    break;
            }
        }

        private void FrmDCSubConOut_Load(object sender, EventArgs e)
        {
            new_flag = false;
            key_used = false;
            User_Value = General.Retrieve_Id("select mnuDcSubConOut from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmDCSubConOut'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers (DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            //redStock = Convert.ToBoolean(General.Retrieve_Name("select RedStkSC from misc"));
           
            ClearFields();
            if (redStock == false)
                dGridDetails.Columns["StkQty"].Visible = false;

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                SubConDCOutGridDetails = General.Clear_Grid("DcSubConOutgoingSub", "DcId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = SubConDCOutGridDetails;
                txtDCNo.Text = "";
                txteSugam.Text = "";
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

        private void funAdd()
        {
            //unfreeze_controls(true);
            new_flag = true;

            ClearFields();
            Unfreeze_Controls(true);
            LoadDefaults();


            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtDCNo.Text = General.Get_New_DCNo("DCSubConOutgoing").ToString();
            txtDcId.Text = General.Get_New_Id("DCSubConOutgoing", "DcId");

            cmbVendor.Focus();
        }


        public void LoadDefaults()
        {
            General.Load_Combo(cmbVendor, "select * from Vendor order by VendName");
            General.Load_Combo1(CmbTransport, "Select distinct(Transport) from DcIncoming where  Transport<>'' ");
            General.Load_Combo1(cmbVehicleno, "Select distinct(VehicleNo) from DcIncoming where  VehicleNo<>'' ");
            General.Load_Combo1(CmbTransfrom, "Select distinct(TransFrom) from DcIncoming where  TransFrom<>'' ");
            General.Load_Combo1(CmbTransTo, "Select distinct(TransTo) from DcIncoming where  TransTo<>'' ");
        }


        public void Unfreeze_Controls(bool TF)
        {
            cmbVendor.Enabled = TF;
            txtDCNo.Enabled = TF;
            dtpDCDate.Enabled = TF;
            cmbPONo.Enabled = TF;
            dtpPODate.Enabled = TF;
        }

        private void cmbVendor_SelectionChangeCommitted(object sender, EventArgs e)
        {
            clsDCSubConOut objDCSubConOut = new clsDCSubConOut();
            clsVDCSubConOut objVDCSubConOut = new clsVDCSubConOut();
            DataRowView row = (DataRowView)cmbVendor.SelectedItem;
            string tName = row["VendName"].ToString();
            cmbVendor.Text = tName;
            if (cmbVendor.Text != "" && cmbVendor.Text != "System.Data.DataRowView")
            {
                objDCSubConOut.GetVendorDetails(cmbVendor, cmbPONo, ItemCode, new_flag);
                Unfreeze_Controls(true);
                SubConDCOutGridDetails = General.Clear_Grid("DcSubConOutgoingSub", "DcId");
                dGridDetails.DataSource = SubConDCOutGridDetails;
                cmbPONo.SelectedIndex = -1;
                btnAddRecord.Enabled = true;
            }
        }

        private void cmbPONo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DataRowView row = (DataRowView)cmbPONo.SelectedItem;
            string tName = row["PoNo"].ToString();
            cmbPONo.Text = tName;
            if (cmbPONo.SelectedIndex != -1 && cmbVendor.SelectedIndex != -1)
            {
                dtpPODate.Value = General.Retrieve_Date("select PODate from SubConPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and  VendId=" + cmbVendor.SelectedValue);
            }
            SubConDCOutGridDetails = General.Clear_Grid("DcSubConOutgoingSub", "DcId");
            dGridDetails.DataSource = SubConDCOutGridDetails;
        }


        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            clsDCSubConOut objDCSubConOut = new clsDCSubConOut();
            clsVDCSubConOut objVDCSubConOut = new clsVDCSubConOut();
            clsLabourPO objLabourPO = new clsLabourPO();
            if (cmbVendor.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select From Customer...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                cmbVendor.Focus();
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
                    dRow = SubConDCOutGridDetails.NewRow();
                    dRow["DcId"] = txtDcId.Text.Trim();
                    //dRow["ItemCode"] = "";
                    //dRow["ItemName"] = "";
                    //dRow["UOM"] = "";
                    dRow["ItemID"] = 0;
                    dRow["ProductId"] = 0;
                    dRow["Qty"] = 0;
                    dRow["BalQty"] = 0;
                    dRow["Rate"] = 0;
                    dRow["DcRowRem"] = "";                   
                    SubConDCOutGridDetails.Rows.Add(dRow);
                    dGridDetails.DataSource = SubConDCOutGridDetails;
                    dGridAddSlno();
                }
                objDCSubConOut.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbVendor.SelectedValue));
                objDCSubConOut.Laod_GridDetails(btnAdd, ItemCode, ItemName, UOM, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbVendor.SelectedValue));
            }
        }


        public bool CheckblankRow()
        {
            bool res = false;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {

                if (tGVRow.Cells["ItemId"].Value.ToString() == "0" || tGVRow.Cells["Qty"].Value.ToString() == "0" || tGVRow.Cells["UOM"].Value.ToString() == "")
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

        

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                clsDCSubConOut objDCSubConOut = new clsDCSubConOut();
                clsVDCSubConOut objVDCSubConOut = new clsVDCSubConOut();

                int tItemId = 0;
                string tItemCode;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
                if (e.ColumnIndex == dGridDetails.Columns["ItemCode"].Index && e.RowIndex >= 0)
                {
                    tItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value);
                    tItemCode = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();

                    DataTable table = new DataTable();
                    table = objDCSubConOut.LoadDescriptionDetls(tItemId, Convert.ToInt32(cmbPONo.SelectedValue));
                    objDCSubConOut.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbVendor.SelectedValue));
                    objVDCSubConOut = objDCSubConOut.Laod_GridDetails_ItemName_Change(tItemId, Convert.ToInt16(cmbVendor.SelectedValue), cmbPONo.Text, Convert.ToInt16(txtDcId.Text), btnEdit);
                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        if (cmbPONo.Text != "")
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POId"].Value = table.Rows[0]["POId"].ToString();
                        //tRate = Convert.ToDecimal(table.Rows[0]["Rate"].ToString());
                    }


                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = objVDCSubConOut.POBalQty;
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

        private void dGridDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dGridDetails.IsCurrentCellDirty)
            {
                dGridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dGridDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            dGridDetails_CurrentCellDirtyStateChanged(sender, new EventArgs());
            clsDCSubConOut objDCSubConOut = new clsDCSubConOut();
            clsVDCSubConOut objVDCSubConOut = new clsVDCSubConOut();
            int tItemId = 0;
            string tItemCode;
            decimal BalQtyToSend = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = 0;
            if (e.ColumnIndex == dGridDetails.Columns["Qty"].Index && e.RowIndex >= 0)
            {
                tItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
                tItemCode = General.Retrieve_Name("select ItemCode from Item where ItemId=" + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value + " "); //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();

                objDCSubConOut.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbVendor.SelectedValue));
                if (objDCSubConOut.tIsPoAvail == true)
                {
                    //msflex.Col = 12  //'this statement is used to avoid the following block to work repeatedly. using msflex.cellfontbold
                    //if (btnEdit.Enabled == true && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor == System.Drawing.Color.Red)
                    if (btnEdit.Enabled == true)
                    {
                        if (tItemId != 0)
                            BalQtyToSend = General.Retrieve_Decimal("select sum(QtyToSend) from subconposub where ItemId=" + tItemId + " and POId = (select POId from subconpo where VendId=" + cmbVendor.SelectedValue + " and pono='" + cmbPONo.Text.Replace("'", "''") + "' and PoTallyS=false)");
                        if (General.Chk_Rec_Exist("select * from dcSubConOutgoingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from dcSubConOutgoing  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and VendId=" + cmbVendor.SelectedValue + " and Dcid=" + txtDcId.Text + ")") == true)
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = BalQtyToSend + General.Retrieve_Id("select Qty from dcSubConOutgoingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from dcSubConOutgoing  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and VendId=" + cmbVendor.SelectedValue + " and Dcid=" + txtDcId.Text + ")");
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor = System.Drawing.Color.Red;
                    }
                    //msflex.Col = 5 'resetting col to 5 which was set to 6 above
                    if (Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) > Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value))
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
            dGridDetails.RefreshEdit();
        }


        private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"])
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
            if (dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["DcRowRem"] && dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["ItemName"])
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
            //clsDCSubConOut objDCSubConOut = new clsDCSubConOut();
            //if (e.Exception.Message == "DataGridViewComboBoxCell value is not valid.")
            //{
            //    for (int i = 0; i < dGridDetails.Rows.Count; i++)
            //    {
            //        int tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
            //        DataTable table = new DataTable();
            //        table = objDCSubConOut.LoadDrwCodeDescriptionDetls(tItemId);

            //        if (table.Rows.Count > 0)
            //        {
            //            dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
            //            //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
            //            //dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
            //        }
            //    }
            //    e.ThrowException = false;
            //}
        }

        private void dGridDetails_Click(object sender, EventArgs e)
        {
            if (dGridDetails.RowCount == 0)
                btnAddRecord_Click(sender, e);
        }

        public bool isvalid()
        {
            if (cmbVendor.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Select a customer Name.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (cmbVendor.Enabled == true)
                    cmbVendor.Focus();
                return false;
            }
            else if (txtDCNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the Invoice Number .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (txtDCNo.Enabled == true)
                    txtDCNo.Focus();
                return false;
            }
            else if (cmbPONo.Items.Count > 0 && cmbPONo.SelectedIndex == -1 && btnEdit.Enabled == true)
            {
                MessageBox.Show(Form.ActiveForm, "You have to select a PO Number from the list.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                cmbPONo.Focus();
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
            foreach (DataGridViewRow dRow in dGridDetails.Rows)
            {
                if (General.Chk_Rec_Exist("select * from Item where ItemCode='" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "'") == false)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Item does not exist ... Do you want to create?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    if (res == DialogResult.Yes)
                    {
                        int ItemId = Convert.ToInt16(General.Get_New_Id("Item", "ItemId"));
                        string tQuery = "INSERT INTO Item (ItemId,ItemCode,ItemName,CategoryCode,MeasureUnit,AltMeasureUnit) VALUES " +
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
                if (General.Chk_Rec_Exist("select * from DcSubConOutgoing where DcNo='" + txtDCNo.Text.Replace("'", "''") + "' and dcdate between #4/1/" + General.get_FinYear(dtpDCDate.Value) + "# and #3/31/" + (General.get_FinYear(dtpDCDate.Value) + 1) + " 23:59# and DcId <>" + txtDcId.Text) == true)
                {
                    MessageBox.Show(Form.ActiveForm, " A Record with same DC NO. already exists ...", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return false;
                }
            }
            //if (HomePage.BookTypeDC == 2 || HomePage.BookTypeDC == 3)
            //{
            //    if (General.Chk_Rec_Exist("select count(*) from DcInv where dcno='" + txtDCNo.Text.Replace("'", "''") + "' and dcdate between #4/1/" + General.get_FinYear(dtpDCDate.Value) + "# and #3/31/" + (General.get_FinYear(dtpDCDate.Value) + 1) + " 23:59#") == true) //check with dcno only
            //    {
            //        MessageBox.Show(Form.ActiveForm, " A Record with Same DC NO. already made for SALES - Labour Work .", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
            //        return false;
            //    }
            //}
            if (HomePage.BookTypeDC == 3)
            {
                if (General.Chk_Rec_Exist("select * from DcInv where DcNo='" + txtDCNo.Text.Replace("'", "''") + "' and dcdate between #4/1/" + General.get_FinYear(dtpDCDate.Value) + "# and #3/31/" + (General.get_FinYear(dtpDCDate.Value) + 1) + " 23:59#") == true) //check with dcno only
                {
                    MessageBox.Show(Form.ActiveForm, " A Record with Same DC NO. already made for SALES - Manufacturing .", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return false;
                }
                else if (General.Chk_Rec_Exist("select * from DCOutgoingInv where DcNo='" + txtDCNo.Text.Replace("'", "''") + "' and dcdate between #4/1/" + General.get_FinYear(dtpDCDate.Value) + "# and #3/31/" + (General.get_FinYear(dtpDCDate.Value) + 1) + " 23:59#") == true) //check with dcno only
                {
                    MessageBox.Show(Form.ActiveForm, " A Record with Same DC NO. already made for LABOUR WORK .", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return false;
                }
            }
            return true;
        }

        private void funSave()
        {
            clsDCSubConOut objDCSubConOut = new clsDCSubConOut();
            clsVDCSubConOut objVDCSubConOut = new clsVDCSubConOut();
            try
            {
                if (isvalid() == true)
                {
                    //if (check_For_Duplication() == false)
                    //{
                    //    MessageBox.Show(Form.ActiveForm, "A Record with same DC No. already exist...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    //    txtDCNo.Focus();
                    //    return;
                    //}
                    objVDCSubConOut.DcId = Convert.ToInt32(txtDcId.Text.Trim());
                    objVDCSubConOut.VendId = Convert.ToInt32(cmbVendor.SelectedValue);
                    objVDCSubConOut.DCNo = txtDCNo.Text.Trim();
                    objVDCSubConOut.DCDate = dtpDCDate.Value;
                    objVDCSubConOut.DueDateT = dtpDueDate.Value;
                    objVDCSubConOut.PONo = cmbPONo.SelectedValue.ToString();
                    objVDCSubConOut.PODate = dtpPODate.Value;
                    objVDCSubConOut.Transport = CmbTransport.Text.Trim();
                    objVDCSubConOut.Vehicleno = cmbVehicleno.Text.Trim();
                    objVDCSubConOut.Transfrom = CmbTransfrom.Text.Trim();
                    objVDCSubConOut.TransTo = CmbTransTo.Text.Trim();
                    objVDCSubConOut.Rem = txtRem.Text.Trim();
                    objVDCSubConOut.eSugamNo = txteSugam.Text.Trim();
                    objVDCSubConOut.eSugamDt = dtpeSugam.Value;
                    objVDCSubConOut.DcTally = false;

                    objVDCSubConOut.CompanyId = Variabl.gCompanyId;
                    objVDCSubConOut.CreatedBy = Variabl.gUserId;
                    objVDCSubConOut.ModifiedBy = Variabl.gUserId;
                    DialogResult res;
                    if (btnAdd.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        objVDCSubConOut.DcId = Convert.ToInt32(txtDcId.Text.Trim());
                        txtDcId.Text = objVDCSubConOut.DcId.ToString();
                        objDCSubConOut.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbVendor.SelectedValue));

                        if (new_flag == false)//if suppose user changes any customer name etc, SO updation first
                            objDCSubConOut.update_dele_with_SubconPO(txtDcId.Text.Trim());

                        NoOfItems = SubConDCOutGridDetails.Rows.Count;

                        if (objDCSubConOut.SaveDCSubConOut(objVDCSubConOut, NoOfItems, btnAdd) == true)
                        {
                            //if (new_flag == false)   //'since NV may takes place in the changes the following code should not be disturbed  for modify status
                            //    Delete_Details_DcId_from_DB();

                            objDCSubConOut.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbVendor.SelectedValue));
                            if (Dc_Trans_Made == false)
                            {
                                if (new_flag == false) //for modify status
                                {
                                    Delete_Details_DcId_from_DB();
                                }
                                getGvDetailsIntoTable();
                                objDCSubConOut.SaveGridDCSubConOut(SubConDCOutGridDetails, txtDcId.Text.Trim(), cmbPONo.Text, Convert.ToInt32(cmbVendor.SelectedValue));  //write_details_DcId_to_DB; //for both new Record and modify record
                            }
                            else
                            {
                                getGvDetailsIntoTable();
                                objDCSubConOut.ModifyGridDC(SubConDCOutGridDetails, txtDcId.Text.Trim(), cmbPONo.Text, Convert.ToInt32(cmbVendor.SelectedValue));   //write_details_DCId_to_DB_DCModified(); //for DC which has already transaction MADE
                            }

                            if (objDCSubConOut.tIsPoAvail == true)
                                chk_for_each_POId_for_completion_of_Receiving();
                            chk_for_each_DCId_for_completion_of_work();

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
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void update_stk_in_StoreAddSub_StoreIss()
        {
            try
            {
                String IdsStr = "";
                int curr_Qty;
                int ItemId;
                long new_storIss_id;
                long storIssId;
                clsDCSubConOut objDCSubConOut = new clsDCSubConOut();
                storIssId = General.Retrieve_Id("select StoreIssId from DcSubConOutgoing where dcid=" + Convert.ToInt32(txtDcId.Text));
                if (new_flag == true || storIssId != 0)
                {
                    new_storIss_id = objDCSubConOut.add_New_rec_StoreIss(dtpDCDate.Value, cmbVendor.Text);
                    General.Insert_Update_Delete("update DcSubConOutgoing set storeIssId=" + new_storIss_id + " where dcid=" + Convert.ToInt32(txtDcId.Text));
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
                        Table.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                        Table.Rows[i]["trak"] = "";
                        Table.Rows[i]["DcRowRem"] = "";
                    }
                    objDCSubConOut.Update_Stock_StoreIssueSub(Table, txtDcId.Text.Trim());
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

        public void chk_for_each_DCId_for_completion_of_work()
        {
            if (General.Retrieve_Id("select sum(BalQty) from DcSubConOutgoingSub where DCId=" + Convert.ToInt32(txtDcId.Text)) > 0)
                General.Insert_Update_Delete("update DcSubConOutgoing set DcTally=false where DcId =" + Convert.ToInt32(txtDcId.Text));
            else
                General.Insert_Update_Delete("update DcSubConOutgoing set DcTally=true where DcId =" + Convert.ToInt32(txtDcId.Text));
        }

        public void chk_for_each_POId_for_completion_of_Receiving()
        {
            try
            {
                DataTable Table = General.Get_DBRec_Details("select sum(QtyToSend) as QtyToSend from subconpoSub where POId in (select POId from subconpo where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and VendId=" + cmbVendor.SelectedValue + " )");
                if (Table.Rows.Count != 0)
                {
                    if (Table.Rows[0]["QtyToSend"].ToString() != null)
                        if (Convert.ToInt16(Table.Rows[0]["QtyToSend"].ToString()) <= 0)
                        {
                            int POId = General.Retrieve_Id("select POId from subconpo where PONo = '" + cmbPONo.Text.Replace("'", "''") + "' and VendId=" + cmbVendor.SelectedValue + "");
                            General.Insert_Update_Delete("update subconpo set PoTallyS=True where POId= " + POId + "");
                            //General.Insert_Update_Delete("update  subconpo set PoTallyS=True where POId=(select POId from subconpo where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and VendId=" + cmbVendor.SelectedValue + " )");
                        }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void Delete_Details_DcId_from_DB()
        {
            update_dele_in_StoreAddSub_StoreIss();
            General.Insert_Update_Delete("Delete from DcSubConOutgoingSub where DcId=" + txtDcId.Text + "");
        }

        public void update_dele_in_StoreAddSub_StoreIss()
        {
            try
            {
                string IdsStr;
                string StoreAdd_Id;
                string T_Val;
                //int i ;
                string tmpTrk;
                long storIssId;
                storIssId = General.Retrieve_Id("select StoreIssId from DcSubConOutgoing where DcId=" + txtDcId.Text + "");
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
                else
                {
                    //MessageBox.Show("While creating this record, Stock option was not Choosen... So skipping UPDATING STOCK  for this Record....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        public void getGvDetailsIntoTable()
        {
            clsDCSubConOut objDCSubConOut = new clsDCSubConOut();
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    SubConDCOutGridDetails.Rows[i]["DcId"] = txtDcId.Text.Trim().ToString();
                    SubConDCOutGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    //DCInvoiceGridDetails.Rows[i]["POId"] = dGridDetails.Rows[i].Cells["POId"].Value;
                    //DCInvoiceGridDetails.Rows[i]["DcNo"] = dGridDetails.Rows[i].Cells["DcNo"].Value;
                    SubConDCOutGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    // Introduce ProductID

                    if (General.Chk_Rec_Exist("select * from ProductL where ProdName='" + dGridDetails.Rows[i].Cells["ItemName"].Value + "'") == false)
                    {
                        int ProdId;
                        ProdId = General.Retrieve_Id("Select max(ProdId) from ProductL") + 1;

                        string tQuery = "INSERT INTO ProductL (ProdId,ProdName,ItemId) VALUES " +
                            "(" + ProdId + ",'" + dGridDetails.Rows[i].Cells["ItemName"].Value + "'," + dGridDetails.Rows[i].Cells["ItemId"].Value + ")";

                        General.Execute_Query(tQuery);
                    }
                    SubConDCOutGridDetails.Rows[i]["ProductId"] = General.Retrieve_Id("select ProdId from ProductL where ProdName='" + dGridDetails.Rows[i].Cells["ItemName"].Value + "'");
                    SubConDCOutGridDetails.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    SubConDCOutGridDetails.Rows[i]["QtyOut"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    SubConDCOutGridDetails.Rows[i]["BalQty"] = dGridDetails.Rows[i].Cells["POBalQty"].Value;
                    SubConDCOutGridDetails.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                    SubConDCOutGridDetails.Rows[i]["Remarks"] = dGridDetails.Rows[i].Cells["Remarks"].Value;
                    SubConDCOutGridDetails.Rows[i]["RouteCardNo"] = dGridDetails.Rows[i].Cells["RouteCardNo"].Value;
                    //SubConDCOutGridDetails.Rows[i]["CustomerWONo"] = dGridDetails.Rows[i].Cells["CustomerWONo"].Value;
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
                clsDCSubConOut objDCSubConOut = new clsDCSubConOut();
                clsVDCSubConOut objVDCSubConOut = new clsVDCSubConOut();

                if ((objDCSubConOut.CountDcInvoice()) == true)
                {
                    Variabl.gViewForm = "FrmDCSubConOut";
                    FrmView cfFrmView = new FrmView();
                    
                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        LoadDefaults();
                        txtDcId.Text = Variabl.gViewValue;

                        objVDCSubConOut = objDCSubConOut.GetDcIncoming(txtDcId.Text.Trim());
                        if (objVDCSubConOut.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Created By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVDCSubConOut.CreatedBy + " ");
                            lblCreatedOn.Text = "Created On : " + objVDCSubConOut.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVDCSubConOut.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVDCSubConOut.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVDCSubConOut.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        txtDcId.Text = objVDCSubConOut.DcId.ToString();
                        cmbVendor.Text = objVDCSubConOut.VendId.ToString();
                        cmbVendor.Text = General.Retrieve_Name("select VendName from Vendor where VendId=" + objVDCSubConOut.VendId + "");
                        if (objVDCSubConOut.PONo != "")
                        {
                            General.Load_Combo(cmbPONo, "select POId,PONo from SubConPO where poid in(select poid from SubConPOsub where ItmCancl=false)and VendId=" + objVDCSubConOut.VendId + "  and cancl=false");
                            cmbPONo.SelectedValue = objVDCSubConOut.PONo.ToString();
                        }
                        txtDCNo.Text = objVDCSubConOut.DCNo.ToString();
                        dtpDCDate.Value = Convert.ToDateTime(objVDCSubConOut.DCDate);
                        dtpPODate.Value = Convert.ToDateTime(objVDCSubConOut.PODate);
                        CmbTransport.Text = objVDCSubConOut.Transport;
                        cmbVehicleno.Text = objVDCSubConOut.Vehicleno;
                        CmbTransfrom.Text = objVDCSubConOut.Transfrom;                        
                        CmbTransTo.Text = objVDCSubConOut.TransTo;
                        txtRem.Text = objVDCSubConOut.Rem;
                        txteSugam.Text = objVDCSubConOut.eSugamNo.ToString();
                        dtpeSugam.Value = Convert.ToDateTime(objVDCSubConOut.eSugamDt);

                        //objVDcInvoice.CompanyId = Variabl.gCompanyId;

                        objDCSubConOut.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbVendor.SelectedValue));
                        objDCSubConOut.Laod_GridDetails(btnAdd, ItemCode, ItemName, UOM, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbVendor.SelectedValue));

                        SubConDCOutGridDetails = objDCSubConOut.GetGridDCSubConOut(txtDcId.Text.Trim());
                        dGridDetails.DataSource = SubConDCOutGridDetails;

                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            int tItemId = Convert.ToInt32(SubConDCOutGridDetails.Rows[i]["ItemId"]);
                            DataTable table = new DataTable();
                            table = objDCSubConOut.LoadDrwCodeDescriptionDetls(tItemId);

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                                dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("select ProdName from productL where prodid= " + Convert.ToInt16(SubConDCOutGridDetails.Rows[i]["productid"])); //table.Rows[0]["ItemName"].ToString();
                                dGridDetails.Rows[i].Cells["FTPartcode"].Value = table.Rows[0]["CompRefNo"];
                                dGridDetails.Rows[i].Cells["Process"].Value = General.Retrieve_Name("select ProcName from process where ProcID= " + Convert.ToInt16(SubConDCOutGridDetails.Rows[i]["ProcID"]));
                                dGridDetails.Rows[i].Cells["Specification"].Value = General.Retrieve_Name("select ProcessName from SpecialProcess where SProcessid= " + Convert.ToInt16(SubConDCOutGridDetails.Rows[i]["SProcessid"]));
                                dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
                                dGridDetails.Rows[i].Cells["Qty"].Value = Convert.ToInt16(SubConDCOutGridDetails.Rows[i]["Qty"]);
                                if (objVDCSubConOut.PONo != "")
                                dGridDetails.Rows[i].Cells["POBalQty"].Value = General.Retrieve_Id("select sum(QtyToSend) from subconpoSub where ItemId=" + tItemId + " and POId in (select POId from subconpo where VendId=" + cmbVendor.SelectedValue + " and pono='" + cmbPONo.Text.Replace("'", "''") + "' and PoTallyS=false)");
                            }

                        }

                        //for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        //{
                        //    string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                        //    DataTable table = new DataTable();
                        //    //table = objDCSubConOut.LoadDrwCodeDescriptionDetls(tItemId);

                        //    if (table.Rows.Count > 0)
                        //    {
                        //        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                        //        dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("select ProdName from productL where prodid= " + Convert.ToInt16(SubConDCOutGridDetails.Rows[i]["productid"])); //table.Rows[0]["ItemName"].ToString();
                        //        dGridDetails.Rows[i].Cells["Process"].Value = General.Retrieve_Name("select ProcName from process where ProcID= " + Convert.ToInt16(SubConDCOutGridDetails.Rows[i]["ProcID"]));
                        //        dGridDetails.Rows[i].Cells["Specification"].Value = General.Retrieve_Name("select ProcessName from SpecialProcess where SProcessid= " + Convert.ToInt16(SubConDCOutGridDetails.Rows[i]["SProcessid"]));
                        //        dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
                        //        dGridDetails.Rows[i].Cells["Qty"].Value = Convert.ToInt16(SubConDCOutGridDetails.Rows[i]["Qty"]);
                        //        if (objVDCSubConOut.PONo != "")
                        //            dGridDetails.Rows[i].Cells["POBalQty"].Value = General.Retrieve_Id("select sum(QtyToSend) from subconpoSub where ItemId=" + tItemId + " and POId in (select POId from subconpo where VendId=" + cmbVendor.SelectedValue + " and pono='" + cmbPONo.Text.Replace("'", "''") + "' and PoTallyS=false)");
                        //    }
                        //}
                        //if (General.Chk_Rec_Exist("SELECT * FROM DcSubConOutgoingSub WHERE DcId=" + Convert.ToInt16(txtDcId.Text) + " AND qty<>BalQty ") == true)
                        //{
                        //    Unfreeze_Controls(false);
                        //    Dc_Trans_Made = true; //Added for Dc flex Modify even after changes in follg. DC
                        //}
                        //else
                        //{
                        //    Dc_Trans_Made = false; //Added for Dc flex Modify even after changes in follg. DC
                        //    Unfreeze_Controls(true);
                        //    //reset_buttons; //don't remove this line eventhough it is available in the place after calling disp_curr_rec
                        //}
                        calc_row_amt();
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
                clsDCSubConOut objDCSubConOut = new clsDCSubConOut();
                if (objDCSubConOut.chk_for_modi_or_Del(Convert.ToInt16(txtDcId.Text), txtDCNo.Text) == true)
                {
                    //getGvDetailsIntoTable();
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    if (res == DialogResult.Yes)
                    {
                        objDCSubConOut.update_dele_with_SubconPO(txtDcId.Text);
                        Delete_Details_DcId_from_DB(); //'delete the child records in dcInvSub                        
                        if (objDCSubConOut.DeleteDcSubConInv(Convert.ToInt16(txtDcId.Text)) == true)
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
            Variabl.gpr_table = "DCSUBCONOUTGOING";
            Variabl.gDcInvoiceID = Convert.ToInt32(txtDcId.Text.Trim());
            Variabl.gC_FORMVAL = 3;

            clsVForm39 objVForm39 = new clsVForm39();
            clsVForm39.TransMode = CmbTransport.Text;
            clsVForm39.VehicleNo = cmbVehicleno.Text;
            clsVForm39.InvDate = dtpDCDate.Value;
            objVForm39.DocuNature = "INV No:" + txtDCNo.Text + " Dated: " + dtpDCDate.Value.ToString("dd/MM/yyyy");
            int Good_val = 0;
            int sng_totQty = 0;
            for (int i = 0; i < dGridDetails.RowCount; i++)
            {

                sng_totQty = sng_totQty + Convert.ToInt16(dGridDetails.Rows[i].Cells["Qty"].Value);
                //Good_val = Good_val + Convert.ToInt16(dGridDetails.Rows[i].Cells["Amount"].Value);
            }
            clsVForm39.GoodsQty = sng_totQty + " " + General.Retrieve_Name("select Measureunit from Item where ItemId=" + dGridDetails.Rows[0].Cells["ItemId"].Value + "");
            clsVForm39.GoodsVal = Good_val;

            FrmForm39 FrmForm39 = new FrmForm39();
            FrmForm39.ShowDialog();
        }

        private void FrmDCSubConOut_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                FrmItem cfFrmItem = new FrmItem();//frm item master
                cfFrmItem.ShowDialog(this);
            }
        }

        private void btnPrintTaxInv_Click(object sender, EventArgs e)
        {
            int MAX_ROW_SUBCON_DC;

            int CurrSheet = 1;
            double calc_no_of_sheets;
            int X;
            int rc;
            int a;
            int i;
            string tmp, tmp1, tmp2;
            double dblTotalQty, unitprice, qtysent, EstPrice, totalvalue;
            EstPrice = 0;
            dblTotalQty = 0;

            if (dGridDetails.Rows.Count > 0)
            {
                if (General.Chk_Rec_Exist("Select * from Misc") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

                Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\subcondc_out.xlt";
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

                    a = 23;
                    MAX_ROW_SUBCON_DC = General.Retrieve_Id("select currrows from PrintInfo where printtopic='subcondc_out'");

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
                    worksheet.Cells[13, 2] = cmbVendor.Text;
                    temp = General.Retrieve_Name("select SuppAddr from Supplier where SuppName='" + General.ReplStr(cmbVendor.Text, "'", "''") + "'");
                    arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    AddLineNo = 14;
                    Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 2] = arr[i];
                    }
                    // Endof Print Customer Addresss

                    //        If clsobj.Retrieve_Name("SELECT Custcode FROM SUPPLIER WHERE SUPPNAME='" & clsobj.ReplStr(cmbSupp.Text, "'", "''") & "'") <> "" Then
                    //    .activesheet.cells(10, 5).Value = "S.C. " & clsobj.Retrieve_Name("SELECT CUSTCode FROM SUPPLIER WHERE SUPPNAME='" & clsobj.ReplStr(cmbSupp.Text, "'", "''") & "'")
                    //End If
                    if (General.Retrieve_Name("SELECT VendCode FROM Vendor WHERE VendName='" + General.ReplStr(cmbVendor.Text, "'", "''") + "'") != "")
                    {
                        worksheet.Cells[10, 5] = "S.C. " + General.Retrieve_Name("SELECT VendCode FROM SUPPLIER WHERE VendName='" + General.ReplStr(cmbVendor.Text, "'", "''") + "'");
                    }

                    worksheet.Cells[12, 6] = txtDCNo.Text;
                    worksheet.Cells[12, 8] = dtpDCDate.Value;
                    worksheet.Cells[15, 6] = dtpDueDate.Value;
                    if (General.Chk_Rec_Exist("select * from SubConPO where pono='" + General.ReplStr(cmbPONo.Text, "'", "''") + "' and  VendId=(select VendId from Vendor where Vendname='" + General.ReplStr(cmbVendor.Text, "'", "''") + "')") == true)
                        worksheet.Cells[11, 5] = " Our PO No:  " + cmbPONo.Text + "    Dt. " + dtpPODate.Value;

                    worksheet.Cells[18, 7] = CmbTransport.Text;
                    worksheet.Cells[17, 7] = cmbVehicleno.Text;

                    tmp = txtRem.Text;
                    char sep;
                    sep = Convert.ToChar(Keys.Return);
                    if (tmp.Length > 2)
                        worksheet.Cells[45, 2] = General.Str_Split_Using_Separator(tmp, sep, 0);
                     tmp2 = General.Str_Split_Using_Separator(tmp, sep, 1);
                    if (tmp2.Length > 2)
                        worksheet.Cells[46, 2] = tmp2.Substring(1);
                    tmp2 = General.Str_Split_Using_Separator(tmp, sep, 2);
                    if (tmp2.Length > 2)
                        worksheet.Cells[47, 2] = tmp2.Substring(1);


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

                    Table = General.Get_DBRec_Details("select CSTno,LSTno, VATRegNo from supplier where suppname = '" + General.ReplStr(cmbVendor.Text, "'", "''") + "'");
                    if (Table.Rows[0]["VATRegNo"].ToString() != "")
                    {
                        worksheet.Cells[18, 2] = "TIN : " + Table.Rows[0]["VATRegNo"].ToString();
                        if (Table.Rows[0]["CSTno"].ToString() != "")
                        {
                            worksheet.Cells[18, 2] = "TIN : " + Table.Rows[0]["VATRegNo"].ToString() + " CST No : " + Table.Rows[0]["CSTno"].ToString();
                        }
                    }
                    worksheet.Cells[49, 4] = "For" + Variabl.gCompanyName;

                    // if (!string.IsNullOrEmpty(txteSugam.Text))
                    //{
                    //    worksheet.shapes("txtE-SugamNo").Select;
                    //    worksheet.selection.characters.Text = "e-SUGAM DOWNLOADED" + "\n" + "e-SUGAM No: " + txteSugam.Text + "\n" + "Date: " + dtpeSugam.Value;
                    // }

                    /////////////////////////////////////////////////////
                    ///// To generare cal no of sheets //////////////////
                    if (dGridDetails.Rows.Count > MAX_ROW_SUBCON_DC)
                    {
                        //calc_no_of_sheets = dGridDetails.Rows.Count - MaxRows;
                        calc_no_of_sheets = (double)dGridDetails.Rows.Count / (double)MAX_ROW_SUBCON_DC;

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
                            worksheet.Cells[56, 1] = "Page " + X + " of " + CurrSheet;

                        }

                    }
                    else
                    {
                        worksheet.Cells[56, 1] = "";
                    }
                    /////////////////////To generare cal no of sheets ///////////////////////////////
                    /////////////////////////////////////////////////////////////////////////////////
                    rc = 0;
                    CurrSheet = 1;
                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();

                    for (X = 0; X <= dGridDetails.Rows.Count-1; X++)
                    {
                        worksheet.Cells[rc + a, 1] = dGridDetails.Rows[X].Cells["SlNo"].Value.ToString();
                        worksheet.Cells[rc + a, 2] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
                        worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["Rate"].Value.ToString();
                        worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["Qty"].Value.ToString() + " " + General.Retrieve_Name("select measureUnit from Item where ItemCode='" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString().Trim(' ').Replace("'", "''") + "'");
                        tmp = General.Retrieve_Name("select measureUnit from Item where ItemCode='" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString().Trim(' ').Replace("'", "''") + "'");
                        dblTotalQty = dblTotalQty + Convert.ToInt32(dGridDetails.Rows[X].Cells["Qty"].Value.ToString());
                        if (dGridDetails.Rows[rc].Cells["DcRowRem"].Value.ToString().ToUpper() != "NV")
                        {
                            worksheet.Cells[rc + a, 8] = dGridDetails.Rows[X].Cells["DcRowRem"].Value.ToString();
                        }

                        unitprice = Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value.ToString());
                        qtysent = Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value.ToString());
                        totalvalue = unitprice * qtysent;
                        EstPrice = EstPrice + totalvalue;
                        worksheet.Cells[16, 7] = "Rs: " + EstPrice;

                        //Maximum 11 Rows Per Page
                        rc = rc + 1;
                        if (rc == MAX_ROW_SUBCON_DC)
                        {
                            rc = 0;
                            worksheet.Cells[43, 7] = dblTotalQty + " " + tmp;
                            dblTotalQty = 0;
                            CurrSheet = CurrSheet + 1;

                            if (CurrSheet <= excelSheets.Count)
                            {

                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                            }
                        }
                        worksheet.Cells[43, 7] = dblTotalQty + " " + tmp;
                    }

                    // If chkPreformat.Value = 0 Then
                    //    'Code for generating different copies for original, duplicate... etc in same work book 'Jagannath
                    int sheets, h;

                    sheets = excelSheets.Count;
                    for (h = 1; h <= General.Retrieve_Id("Select count(SubconDc) from MiscMoreSub Where SubconDc<>''") - 1; h++)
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
                    Table = General.Get_DBRec_Details("Select * from MiscMoreSub Where SubconDc<>''");
                    if (Table.Rows.Count != 0)
                    {
                        for (n = 1; n <= Table.Rows.Count; n++)
                        {
                            for (i = m; i <= k; i++)
                            {
                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[i]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(i);
                                worksheet.PageSetup.RightHeader = Table.Rows[n - 1]["SubconDc"].ToString();
                                m = m + 1;
                            }
                            k = k + sheets;
                        }
                    }
                    //    'End of code for generating different copies for original, duplicate... etc in same work book 'Jagannath
                    //End If
                    excelWorkbook.Sheets.Select();
                    excelWorkbook.PrintPreview();
                    //worksheet.PrintPreview();
                    excelWorkbook = null;
                    app = null;
                    this.Cursor = Cursors.Default;
                }

                catch (System.Exception ex)
                {
                    MessageBox.Show(Form.ActiveForm, "Print Error", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }
            }

            else
            {
                MessageBox.Show(Form.ActiveForm, "No data to print!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 46)
            {
                String row;
                row = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString();
                DataRow[] rows;
                rows = SubConDCOutGridDetails.Select("SlNo = '" + row + "'");
                foreach (DataRow r in rows)
                    SubConDCOutGridDetails.Rows.Remove(r);
            }
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            if (isvalidForBtnAddrowClick() == true)
            {
               
                Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);
                Variabl.gGridAddOrUpdate = true;
                Variabl.gGridRowCount = dGridDetails.Rows.Count;
                Variabl.gPONo = cmbPONo.SelectedValue.ToString();
                //Variabl.gQuoteId = Convert.ToInt32(cmbQuote.SelectedValue);
                //Variabl.gPotypeString = CmbPoType.Text;

                chfrmDCSubConOutGridDetails.cmbItemCode.Enabled = true;

                if (cmbVendor.Text != "")
                {
                    chfrmDCSubConOutGridDetails.StartPosition = FormStartPosition.CenterParent;
                    chfrmDCSubConOutGridDetails.ShowDialog(this);
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "Please Enter Customer Name", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    return;
                }
                 
                if (chfrmDCSubConOutGridDetails.Add == true)
                {

                    if (chfrmDCSubConOutGridDetails.ItemId > 0)
                    {
                        Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);

                    }
                     int x = dGridDetails.RowCount;

                    for (int i = 0; i < x; i++)
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("select ItemCode from Item where  ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value + " ");
                        dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("select ItemName from Item where ItemId= " + dGridDetails.Rows[i].Cells["ItemId"].Value + " ");
                        dGridDetails.Rows[i].Cells["FTPartcode"].Value = General.Retrieve_Name("select CompRefNo from Item where ItemId= " + dGridDetails.Rows[i].Cells["ItemId"].Value + " ");
                    }
                }
            }
        }
        protected internal void Add_Or_Update_Row_Grid(DataTable dGridTable)
        {
            DataTable Table = null;
            // int n;

            DataColumnCollection columns = dGridTable.Columns;
            if (columns.Contains("ItemCode") == false)
            {
                dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("ItemName");

            }
            if (columns.Contains("POId") == false)
            {
                dGridTable.Columns.Add("POId");
                dGridTable.Columns.Add("ItmCancl");
                dGridTable.Columns.Add("ProcID");
                dGridTable.Columns.Add("SProcessid");
                dGridTable.Columns.Add("Remarks");
                dGridTable.Columns.Add("POBalQty");
            }
            if (columns.Contains("Process") == false)
            {
                dGridTable.Columns.Add("Process");
                dGridTable.Columns.Add("Specification");

            }
            if (columns.Contains("FTPartcode") == false)
            {
                dGridTable.Columns.Add("FTPartcode");
            }
            if (columns.Contains("Remarks") == false)
            {
                dGridTable.Columns.Add("Remarks");
            }
            if (columns.Contains("ProcID") == false)
            {
                dGridTable.Columns.Add("ProcID");
            }
            if (columns.Contains("SProcessid") == false)
            {
                dGridTable.Columns.Add("SProcessid");
            }
            if (columns.Contains("RouteCardNo") == false)
            {
                dGridTable.Columns.Add("RouteCardNo");
            }




            Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + chfrmDCSubConOutGridDetails.ItemId);

            DataRow dRow;

            if (Variabl.gGridAddOrUpdate == true)
            {
                // Add Values to the new row ...
                dRow = dGridTable.NewRow();
            }
            else
            {
                dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            }

            Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);
            Variabl.gDcInvoiceID = Convert.ToInt32(txtDcId.Text.Trim());
            Variabl.gDcNo = txtDCNo.Text.Trim();
            //Variabl.gRefDcNo = cmbRefDCno.Text.Trim();
            Variabl.gPONo = cmbPONo.SelectedValue.ToString();
           // Variabl.gInvId = txtInvId.Text.Trim();
           // Variabl.gGrnNo = txtGrnNo.Text.Trim();
            //Variabl.gWorkOrderNo = CmbWorkOderNo.Text.ToString();
            dRow["ItemId"] = chfrmDCSubConOutGridDetails.cmbItemCode.SelectedValue;
            dRow["DcId"] = Convert.ToInt32(txtDcId.Text);

            //dRow["DcId"] = Convert.ToInt32(txtDcId.Text);
            dRow["ItemId"] = chfrmDCSubConOutGridDetails.ItemId;
            dRow["POId"] = chfrmDCSubConOutGridDetails.POId;
            dRow["SlNo"] = chfrmDCSubConOutGridDetails.SlNo;
            dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            dRow["UOM"] = Table.Rows[0]["MeasureUnit"].ToString();
            dRow["DueDate"] = chfrmDCSubConOutGridDetails.DATET;
            //dRow["ItmCancl"] = chfrmDCSubConOutGridDetails.ItemCancel;
            dRow["Remarks"] = chfrmDCSubConOutGridDetails.Remarks;
            dRow["ProcID"] = chfrmDCSubConOutGridDetails.ProcID;
            dRow["Process"] = chfrmDCSubConOutGridDetails.ProcessName;
            dRow["SProcessid"] = chfrmDCSubConOutGridDetails.SProcessid;
            dRow["Specification"] = chfrmDCSubConOutGridDetails.Processspecification;

            //dRow["Discount"] = 0;
            dRow["Qty"] = chfrmDCSubConOutGridDetails.Qty;
            dRow["POBalQty"] = chfrmDCSubConOutGridDetails.POBalQty;
            dRow["Rate"] = chfrmDCSubConOutGridDetails.Rate;
            //double A;
            //double B;
            //double PBalQty;
            //A = chfrmDCSubConOutGridDetails.Qty;
            //B = chfrmDCSubConOutGridDetails.POBalQty;
            //PBalQty = B - A;
            ////dRow["POBalQty"] = PBalQty;
            //double x;
            //x = chfrmDCSubConOutGridDetails.BalQTy;
            //double y;
            //y = chfrmDCSubConOutGridDetails.Qty;
            //double z;
            //z = x - y;
            //dRow["BalQty"] = z;
            
            if (columns.Contains("SGST") == false)
            {
                dGridTable.Columns.Add("SGST");
                dGridTable.Columns.Add("CGST");
                dGridTable.Columns.Add("IGST");
            }
            dRow["SGST"] = chfrmDCSubConOutGridDetails.SGST;
            dRow["CGST"] = chfrmDCSubConOutGridDetails.CGST;
            dRow["IGST"] = chfrmDCSubConOutGridDetails.IGST;
            dRow["FTPartcode"] = Table.Rows[0]["CompRefNo"].ToString();
            dRow["RouteCardNo"] = chfrmDCSubConOutGridDetails.RouteCardNo;

            //if (chfrmDCSubConOutGridDetails.SGST > 0 || chfrmDCSubConOutGridDetails.CGST > 0 || chfrmDCSubConOutGridDetails.IGST > 0)
            //{
            //    //txtSGST.Text = "0";
            //    //txtCGST.Text = "0";
            //    //txtIGST.Text = "0";
            //}
            if (columns.Contains("Amount") == false)
            {
                dGridTable.Columns.Add("Amount");
            }
            dRow["Amount"] = chfrmDCSubConOutGridDetails.Amount;

            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetails.DataSource = dGridTable;

            calc_row_amt();
            //FunCalculate1();

        }
        public bool isvalidForBtnAddrowClick()
        {
            if (txtDCNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Vendor DC No should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtDCNo.Focus();
                return false;
            }
            else if (cmbVendor.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Vendor Name should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbVendor.Focus();
                return false;
            }
            else if (cmbPONo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "PONo should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbPONo.Focus();
                return false;
            }
           
            else if (check_Duplicate_Item_and_Process() == false)
            {
                return false;
            }

            else
            {
                return true;
            }
           

        }
        private bool check_Duplicate_Item_and_Process()
        {
            for (int i = 0; i < dGridDetails.Rows.Count - 1; i++)
            {
                for (int j = i + 1; j < dGridDetails.Rows.Count; j++)
                {
                    if ((Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value) == Convert.ToInt32(dGridDetails.Rows[j].Cells["ItemId"].Value)) & (dGridDetails.Rows[i].Cells["Process"].Value == dGridDetails.Rows[j].Cells["Process"].Value))
                    {
                        MessageBox.Show(Form.ActiveForm, "Duplication of Item Code and Process is not Allowed...!" + Environment.NewLine + "See Rows: " + Convert.ToInt32(i + 1) + " and  " + Convert.ToInt32(j + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        return false;
                    }
                }
            }
            return true;
        }

        public void calc_row_amt()
        {
            //decimal tmp = 0;
            int a = dGridDetails.RowCount;

            if (a > 0)
            {
                for (int i = 0; i < a; i++)
                {
                    decimal tot = 0;
                    decimal SGST = 0;
                    decimal CGST = 0;
                    decimal IGST = 0;

                    decimal GSTValue;
                    double Qty;
                    double Rate;

                    Qty = Convert.ToDouble(dGridDetails.Rows[i].Cells["Qty"].Value);
                    Rate = Convert.ToDouble(dGridDetails.Rows[i].Cells["Rate"].Value);


                    tot = Convert.ToDecimal(Qty * Rate);
                    SGST = (Convert.ToDecimal(tot) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["SGST"].Value) / 100));
                    CGST = (Convert.ToDecimal(tot) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["CGST"].Value) / 100));
                    IGST = (Convert.ToDecimal(tot) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGST"].Value) / 100);
                    //SGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtSGST.Text)) / 100);
                    //CGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtCGST.Text)) / 100);
                    //IGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtIGST.Text)) / 100);
                    GSTValue = tot + SGST + CGST + IGST;


                    //tot = tot + SGST + CGST + IGST;
                    //TotalGST = SGST + CGST + IGST;



                    // tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(tot)));
                    //GSTValue = Math.Round(GSTValue);
                    //txtAmount.Text = GSTValue.ToString("0.00");/// including QTY and RATE and gst


                    //  tmp = (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));

                    dGridDetails.Rows[i].Cells["Amount"].Value = GSTValue.ToString("0.00");

                }
            }

        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            clsDCSubConOut objDCSubConOut = new clsDCSubConOut();
            clsVDCSubConOut objVDCSubConOut = new clsVDCSubConOut(); 
            
            Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();
          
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
            clsDCSubConOut objDCSubConOut = new clsDCSubConOut();
           
            DataRow dRow;
            dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            int Index = Convert.ToInt32(dGridDetails.CurrentRow.Index);
            dGridDtailT.Rows.RemoveAt(Index);
            dGridDetails.DataSource = dGridDtailT;
        }

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            clsDCSubConOut objDCSubConOut = new clsDCSubConOut();
            clsVDCSubConOut objVDCSubConOut = new clsVDCSubConOut();
            Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);
            Variabl.gGridAddOrUpdate = true;
            Variabl.gGridRowCount = dGridDetails.Rows.Count;
            Variabl.gPONo = cmbPONo.SelectedValue.ToString();
            //Variabl.gPONo = cmbPONo.Text.ToString();
            //Variabl.gPOId = cmbPONo.SelectedValue.ToString();
            Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);
            Variabl.gDcInvoiceID = Convert.ToInt32(txtDcId.Text.Trim());
            Variabl.gDcNo = txtDCNo.Text.Trim();
    
            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;
            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
            chfrmDCSubConOutGridDetails.cmbItemCode.Enabled = false;
            chfrmDCSubConOutGridDetails.txtQty.Enabled = true;
            chfrmDCSubConOutGridDetails.SlNo = Variabl.gGridSlNo;
            chfrmDCSubConOutGridDetails.ItemId = Convert.ToInt32(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["ItemId"].Value);
            chfrmDCSubConOutGridDetails.ItemName = this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["ItemName"].Value.ToString();
            chfrmDCSubConOutGridDetails.cmbUOM.Text = this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["UOM"].Value.ToString();
            chfrmDCSubConOutGridDetails.Rate = Convert.ToDouble(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Rate"].Value);
            chfrmDCSubConOutGridDetails.Amount = Convert.ToDouble(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Amount"].Value);
            chfrmDCSubConOutGridDetails.Remarks = this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Remarks"].Value.ToString();
            chfrmDCSubConOutGridDetails.Qty = Convert.ToDouble(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Qty"].Value);
            chfrmDCSubConOutGridDetails.ProcessName = this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Process"].Value.ToString();
            chfrmDCSubConOutGridDetails.Processspecification = this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Specification"].Value.ToString();
            chfrmDCSubConOutGridDetails.SGST= Convert.ToDouble(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SGST"].Value);
            chfrmDCSubConOutGridDetails.CGST= Convert.ToDouble(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["CGST"].Value);
            chfrmDCSubConOutGridDetails.IGST= Convert.ToDouble(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["IGST"].Value);
            chfrmDCSubConOutGridDetails.POBalQty = Convert.ToDouble(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["POBalQty"].Value);
            chfrmDCSubConOutGridDetails.RouteCardNo = this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["RouteCardNo"].Value.ToString();
            chfrmDCSubConOutGridDetails.StartPosition = FormStartPosition.CenterParent;
            chfrmDCSubConOutGridDetails.ShowDialog(this);
            if (Variabl.gExit == false)
            {
                if (chfrmDCSubConOutGridDetails.ItemId > 0)
                {
                    Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                }
            }
        }

       




























    }
}
