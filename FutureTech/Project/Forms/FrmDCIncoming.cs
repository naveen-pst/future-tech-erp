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

namespace eTrans.Forms
{
    public partial class FrmDCIncoming : Form
    {
        bool new_flag;
        bool key_used;
        bool redStock;

        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;

        DataTable DCInGridDetails = new DataTable();

        public FrmDCIncoming()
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

                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";                       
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

                    break;
            }
        }

        private void FrmDCIncoming_Load(object sender, EventArgs e)
        {
            new_flag = false;
            key_used = false;
            User_Value = General.Retrieve_Id("select mnuLabDCIn from [UserRights] Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmDCIncoming'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into [OnLineUsers]([DateT],[SysId],[UserId],[UserVal],[ScreenId])VALUES ('" + DateTime.Now.ToShortDateString() + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);

                DCInGridDetails = General.Clear_Grid("DcIncomingSub", "DcId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = DCInGridDetails;
                txtDCNo.Text = "";
                txtExitDays.Text = "";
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
            LoadDefaults();


            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));

            txtDcId.Text = General.Get_New_Id("DcIncoming", "DcId");

            cmbCust.Focus();
        }

        public void LoadDefaults()
        {
            General.Load_Combo(cmbCust, "select * from customer order by CustName");
            General.Load_Combo1(CmbTransport, "Select distinct(Transport) from DcIncoming where  Transport<>'' ");
            General.Load_Combo1(cmbVehicleno, "Select distinct(VehicleNo) from DcIncoming where  VehicleNo<>'' ");
            General.Load_Combo1(CmbTransfrom, "Select distinct(TransFrom) from DcIncoming where  TransFrom<>'' ");
            General.Load_Combo1(CmbTransTo, "Select distinct(TransTo) from DcIncoming where  TransTo<>'' ");
        }

        public void Unfreeze_Controls(bool TF)
        {
            cmbCust.Enabled = TF;
            txtDCNo.Enabled = TF;
            dtpDCDate.Enabled = TF;
            cmbPONo.Enabled = TF;
            dtpPODate.Enabled = TF;
        }

        private void cmbCust_SelectionChangeCommitted(object sender, EventArgs e)
        {
            clsDCIncoming objDCIncoming = new clsDCIncoming();
            clsVDCIncoming objVDCIncoming = new clsVDCIncoming();

            if (cmbCust.Text != "" && cmbCust.Text != "System.Data.DataRowView")
            {
                objDCIncoming.GetCustomerDetails(cmbCust, cmbPONo, ItemCode, new_flag);
                Unfreeze_Controls(true);
                DCInGridDetails = General.Clear_Grid("DcIncomingSub", "DcId");
                dGridDetails.DataSource = DCInGridDetails;
                cmbPONo.SelectedIndex = -1;
                btnAddRecord.Enabled = true;
            }
        }

        private void cmbPONo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbPONo.SelectedIndex != -1 && cmbCust.SelectedIndex != -1)
            {
                dtpPODate.Value = Convert.ToDateTime(General.Retrieve_Name("select PODate from LabPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and  CustId=" + cmbCust.SelectedValue));
            }
            DCInGridDetails = General.Clear_Grid("DcIncomingSub", "DcId");
            dGridDetails.DataSource = DCInGridDetails;
        }


        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            clsDCIncoming objDCIncoming = new clsDCIncoming();
            clsVDCIncoming objVDCIncoming = new clsVDCIncoming();
            clsLabourPO objLabourPO = new clsLabourPO();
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
                    dRow = DCInGridDetails.NewRow();
                    dRow["DcId"] = txtDcId.Text.Trim();
                    //dRow["ItemCode"] = "";
                    //dRow["ItemName"] = "";
                    //dRow["UOM"] = "";
                    dRow["ItemID"] = 0;
                    dRow["Qty"] = 0;
                    //dRow["UOM"] = "";
                    dRow["DcRowRem"] = "";
                    dRow["JobOrder"] = "";
                    DCInGridDetails.Rows.Add(dRow);
                    dGridDetails.DataSource = DCInGridDetails;
                    dGridAddSlno();
                }
                objDCIncoming.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                objDCIncoming.Laod_GridDetails(ItemCode, ItemName, UOM, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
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

        private void dGridDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dGridDetails.IsCurrentCellDirty)
            {
                dGridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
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
            if (dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["DcRowRem"] && dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["JobOrder"] && dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["ItemName"])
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
                if (iColumn == dGridDetails.Columns["JobOrder"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value) != 0)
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
            clsDCIncoming objDcIncoming = new clsDCIncoming();
            if (e.Exception.Message == "DataGridViewComboBoxCell value is not valid.")
            {
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                    DataTable table = new DataTable();
                    table = objDcIncoming.LoadDrwCodeDescriptionDetls(tItemId);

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



        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                clsDCIncoming objDCIncoming = new clsDCIncoming();
                clsVDCIncoming objVDCIncoming = new clsVDCIncoming();

                int tItemId = 0;
                string tItemCode;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
                if (e.ColumnIndex == dGridDetails.Columns["ItemCode"].Index && e.RowIndex >= 0)
                {
                    tItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value);
                    tItemCode = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();

                    DataTable table = new DataTable();
                    table = objDCIncoming.LoadDescriptionDetls(tItemId, Convert.ToInt32(cmbPONo.SelectedValue));
                    objDCIncoming.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                    objVDCIncoming = objDCIncoming.Laod_GridDetails_ItemName_Change(tItemId, Convert.ToInt16(cmbCust.SelectedValue), cmbPONo.Text, Convert.ToInt16(txtDcId.Text), btnEdit);
                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        if (cmbPONo.Text != "")
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POId"].Value = table.Rows[0]["POId"].ToString();
                        //tRate = Convert.ToDecimal(table.Rows[0]["Rate"].ToString());
                    }


                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = objVDCIncoming.POBalQty;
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
            clsDCIncoming objDCIncoming = new clsDCIncoming();
            clsVDCIncoming objVDCIncoming = new clsVDCIncoming();
            int tItemId = 0;
            string tItemCode;
            decimal BalQtyToSend = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
            if (e.ColumnIndex == dGridDetails.Columns["Qty"].Index && e.RowIndex >= 0)
            {
                tItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
                tItemCode = General.Retrieve_Name("select ItemCode from Item where ItemId=" + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value + " "); //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();

                objDCIncoming.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                if (objDCIncoming.tIsPoAvail == true)
                {
                    //msflex.Col = 12  //'this statement is used to avoid the following block to work repeatedly. using msflex.cellfontbold
                    //if (btnEdit.Enabled == true && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor == System.Drawing.Color.Red)
                    if (btnEdit.Enabled == true)
                    {
                        if (tItemId != 0)
                            BalQtyToSend = General.Retrieve_Decimal("select sum(QtyToReci) from LabPOsub where ItemId=" + tItemId + " and POId = (select POId from LabPO where CustId=" + cmbCust.SelectedValue + " and pono='" + cmbPONo.Text.Replace("'", "''") + "' and PoTallyR=false)");
                        if (General.Chk_Rec_Exist("select Count(*) from DcIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcIncoming  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and custId=" + cmbCust.SelectedValue + " and Dcid=" + txtDcId.Text + ")") == true)
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = BalQtyToSend + General.Retrieve_Id("select Qty from DcIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcIncoming  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and custId=" + cmbCust.SelectedValue + " and Dcid=" + txtDcId.Text + ")");

                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor = System.Drawing.Color.Red;
                    }
                    //msflex.Col = 5 'resetting col to 5 which was set to 6 above
                    if (Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) > Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value))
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

        

        public bool isvalid()
        {
            if (cmbCust.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Select a customer Name!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (cmbCust.Enabled == true)
                    cmbCust.Focus();
                return false;
            }
            else if (txtDCNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the DC Number!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (txtDCNo.Enabled == true)
                    txtDCNo.Focus();
                return false;
            }
            else if (cmbPONo.Items.Count > 0 && cmbPONo.SelectedIndex == -1 && btnEdit.Enabled == true)
            {
                MessageBox.Show(Form.ActiveForm, "You have to select a PO Number from the list!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                cmbPONo.Focus();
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
            clsDCIncoming objDCIncoming = new clsDCIncoming();
            objDCIncoming.IsPoAvail(this, Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POId"].Value), Convert.ToInt32(cmbCust.SelectedValue));
            if (objDCIncoming.tIsPoAvail == true)
            {
                int x = dGridDetails.Rows.Count;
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
            }
            return true;
        }

        public bool check_For_Duplication()
        {
            bool tempcheck_For_Duplication = false;
            string strquery = null;
            int custo = 0;

            if (cmbCust.SelectedIndex == -1) //during the record navigation ie display the index will be zero
            {
                custo = General.Retrieve_Id("Select CustId from customer where CustName='" + cmbCust.Text.Replace("'", "''") + "'");
            }
            else
            {
                custo = int.Parse(cmbCust.SelectedValue.ToString());
            }

            if (new_flag == true)
            {
                strquery = "select * from DcIncoming where DcNo='" + txtDCNo.Text.Replace("'", "''") + "' and custid=" + custo; //check with dcno & custname
            }
            else
            {
                strquery = "select * from DcIncoming where DcNo='" + txtDCNo.Text.Replace("'", "''") + "' and custid=" + custo + "  and DcId <>" + Convert.ToInt32(txtDcId.Text);
            }
            if (General.Chk_Rec_Exist(strquery) == true)
            {
                tempcheck_For_Duplication = true;
            }
            else
            {
                tempcheck_For_Duplication = false;
            }
            return tempcheck_For_Duplication;
        }


        private void funSave()
        {
            clsDCIncoming objDCIncoming = new clsDCIncoming();
            clsVDCIncoming objVDCIncoming = new clsVDCIncoming();
            try
            {
                if (btnEdit.Enabled == true)
                {
                    if (General.Chk_Rec_Exist("SELECT * FROM StoreAddSub WHERE  BalQty <> Qty AND id=(select StoreAddId from DcIncoming where dcid=" + Convert.ToInt32(txtDcId.Text) + ")") == true && redStock == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "Modification is not Allowed, Since Some material has been issued  after receiving this DC No.: " + txtDCNo.Text, "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        return;
                    }
                }
                if (isvalid() == true)
                {
                    if (check_For_Duplication() == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "A Record with same DC No. already exist...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        txtDCNo.Focus();
                        return;
                    }
                    objVDCIncoming.DcId = Convert.ToInt32(txtDcId.Text.Trim());
                    objVDCIncoming.CustomerId = Convert.ToInt32(cmbCust.SelectedValue);
                    objVDCIncoming.DCNo = txtDCNo.Text.Trim();
                    objVDCIncoming.DCDate = dtpDCDate.Value;
                    objVDCIncoming.PONo = cmbPONo.Text.Trim();
                    objVDCIncoming.PODate = dtpPODate.Value;
                    objVDCIncoming.Transport = CmbTransport.Text.Trim();
                    objVDCIncoming.Vehicleno = cmbVehicleno.Text.Trim();
                    objVDCIncoming.Transfrom = CmbTransfrom.Text.Trim();
                    objVDCIncoming.TransTo = CmbTransTo.Text.Trim();
                    objVDCIncoming.Rem = txtRem.Text.Trim();
                    objVDCIncoming.DcTally = false;
                    objVDCIncoming.ExitDays = Convert.ToInt32(txtExitDays.Text.Trim());

                    objVDCIncoming.CompanyId = Variabl.gCompanyId;
                    objVDCIncoming.CreatedBy = Variabl.gUserId;
                    objVDCIncoming.ModifiedBy = Variabl.gUserId;
                    DialogResult res;
                    if (btnAdd.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        objVDCIncoming.DcId = Convert.ToInt32(txtDcId.Text.Trim());
                        txtDcId.Text = objVDCIncoming.DcId.ToString();
                        objDCIncoming.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));

                        if (new_flag == false)//if suppose user changes any customer name etc, SO updation first
                            objDCIncoming.Update_Dele_With_LabPO(txtDcId.Text.Trim());

                        getGvDetailsIntoTable();
                        NoOfItems = DCInGridDetails.Rows.Count;

                        if (objDCIncoming.SaveDCIncoming(objVDCIncoming, NoOfItems, btnAdd) == true)
                        {
                            if (new_flag == false)   //'since NV may takes place in the changes the following code should not be disturbed  for modify status
                                Delete_Details_DcId_from_DB();

                            objDCIncoming.SaveGridDC(DCInGridDetails, txtDcId.Text.Trim());
                            if (objDCIncoming.tIsPoAvail == true)
                                chk_for_each_POId_for_completion_of_work();
                            chk_for_each_DCId_for_completion_of_work();

                            if (redStock == true)
                                Create_stk_in_StoreAdd();// 'for updating the current qty in StoreAddSub table and create a Issue record in StoreIss table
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

        public void Create_stk_in_StoreAdd()
        {
            long New_StoreAdd_Id = 0;
            long StoreAddId = 0;
            clsDCIncoming objDCIncoming = new clsDCIncoming();
            StoreAddId = General.Retrieve_Id("select StoreAddId from DcIncoming where dcid=" + Convert.ToInt32(txtDcId.Text));
            if (new_flag == true || StoreAddId != 0)
            {
                New_StoreAdd_Id = objDCIncoming.Add_New_Rec_StoreAdd(dtpDCDate.Value, cmbCust.Text);
                General.Insert_Update_Delete("update DcIncoming set StoreAddId=" + New_StoreAdd_Id + " where dcid=" + Convert.ToInt32(txtDcId.Text));

                //to add the all the rows in this DC to StoreIssSub with the Latest new_storeIss_Id
                DataTable StoreAddTbl = General.Get_DBRec_Details("select * from StoreAddSub where ItemId =0");
                int x = dGridDetails.Rows.Count;
                DataRow dr;
                for (int i = 0; i < x; i++)
                {
                    dr = StoreAddTbl.NewRow();
                    StoreAddTbl.Rows.Add(dr);
                    StoreAddTbl.Rows[i]["Id"] = New_StoreAdd_Id;
                    StoreAddTbl.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    StoreAddTbl.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    StoreAddTbl.Rows[i]["catC"] = General.Retrieve_Id("select CategoryCode from Item where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + "");
                    StoreAddTbl.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    StoreAddTbl.Rows[i]["BalQty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    StoreAddTbl.Rows[i]["trak"] = "";
                }
                objDCIncoming.Update_Stock_StoreAddSub(StoreAddTbl, txtDcId.Text.Trim());

            }
        }
        


        public void chk_for_each_DCId_for_completion_of_work()
        {
            if (General.Retrieve_Id("select sum(BalQty) from DcIncomingsub where DCId=" + Convert.ToInt32(txtDcId.Text)) > 0)
            {
                General.Insert_Update_Delete("update DcIncoming set DcTally=false where DcId =" + Convert.ToInt32(txtDcId.Text));
            }
            else
            {
                General.Insert_Update_Delete("update DcIncoming set DcTally=true where DcId =" + Convert.ToInt32(txtDcId.Text));
            }
        }

        public void chk_for_each_POId_for_completion_of_work()
        {
            try
            {
                DataTable Table = General.Get_DBRec_Details("select sum(QtyToReci) as QtyToReci from LabPOSub where POId=(select POId from LabPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " )");
                if (Table.Rows.Count != 0)
                {
                    if (Table.Rows[0]["QtyToReci"].ToString() != null)
                        if (Convert.ToInt16(Table.Rows[0]["QtyToReci"].ToString()) <= 0)
                            General.Insert_Update_Delete("update LabPO set POTallyR=True where POId=(select POId from LabPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " )");
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void Delete_Details_DcId_from_DB()
        {
            if (redStock == true)
                Delete_StoreAdd_Rec();
            General.Insert_Update_Delete("Delete from DcIncomingSub where DcId=" + txtDcId.Text + "");
        }

        private void Delete_StoreAdd_Rec()
        {
            long StoreAddId = 0;
            StoreAddId = General.Retrieve_Id("select StoreAddId from DcIncoming where dcid=" + Convert.ToInt32(txtDcId.Text));
            if (StoreAddId != 0)
            {
                General.Insert_Update_Delete("Delete from StoreAddSub where Id=" + StoreAddId);
                General.Insert_Update_Delete("Delete from StoreAdd where Id=" + StoreAddId);
            }
        }

        public void getGvDetailsIntoTable()
        {
            clsDCIncoming objDCIncoming = new clsDCIncoming();
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    DCInGridDetails.Rows[i]["DcId"] = txtDcId.Text.Trim().ToString();
                    DCInGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    //DCInvoiceGridDetails.Rows[i]["POId"] = dGridDetails.Rows[i].Cells["POId"].Value;
                    //DCInvoiceGridDetails.Rows[i]["DcNo"] = dGridDetails.Rows[i].Cells["DcNo"].Value;
                    DCInGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    // Introduce ProductID

                    if (General.Chk_Rec_Exist("select count(*) from ProductL where ProdName='" + dGridDetails.Rows[i].Cells["ItemName"].Value + "'") == false)
                    {
                        int ProdId;
                        ProdId = General.Retrieve_Id("Select max(ProdId) from ProductL") + 1;

                        string tQuery = "INSERT INTO [ProductL] ([ProdId],[ProdName],[ItemId]) VALUES " +
                            "(" + ProdId + ",'" + dGridDetails.Rows[i].Cells["ItemName"].Value + "'," + dGridDetails.Rows[i].Cells["ItemId"].Value + ")";

                        General.Execute_Query(tQuery);
                    }
                    DCInGridDetails.Rows[i]["ProductId"] = General.Retrieve_Id("select ProdId from ProductL where ProdName='" + dGridDetails.Rows[i].Cells["ItemName"].Value + "'");
                    DCInGridDetails.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    DCInGridDetails.Rows[i]["BalQty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    DCInGridDetails.Rows[i]["DcRowRem"] = dGridDetails.Rows[i].Cells["DcRowRem"].Value;
                    DCInGridDetails.Rows[i]["JobOrder"] = dGridDetails.Rows[i].Cells["JobOrder"].Value;


                    //objDcInvoice.SaveGridDCInvoice(DCInvoiceGridDetails, txtDcId.Text.Trim());
                    objDCIncoming.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                    if (objDCIncoming.tIsPoAvail == true)
                    {
                        DataTable Table = General.Get_DBRec_Details("select QtyToReci from LabPOsub where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + " and QtyToReci>0  and POId = (select POId from LabPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " ) order by POId");
                        if (Table.Rows.Count != 0)
                        {
                            decimal tQtyToReci;
                            tQtyToReci = Convert.ToInt16(Table.Rows[0]["QtyToReci"]) - Convert.ToInt16(dGridDetails.Rows[i].Cells["Qty"].Value);
                            General.Insert_Update_Delete("update LabPOsub set QtyToReci = " + tQtyToReci + " where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + " And QtyToReci>0  and POId = (select POId from LabPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " ) ");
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
                clsDCIncoming objDCIncoming = new clsDCIncoming();
                clsVDCIncoming objVDCIncoming = new clsVDCIncoming();

                if ((objDCIncoming.CountDcInvoice()) == true)
                {
                    Variabl.gViewForm = "FrmDCIncoming";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        LoadDefaults();
                        txtDcId.Text = Variabl.gViewValue;

                        objVDCIncoming = objDCIncoming.GetDcIncoming(txtDcId.Text.Trim());
                        if (objVDCIncoming.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVDCIncoming.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVDCIncoming.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVDCIncoming.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVDCIncoming.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVDCIncoming.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }
                        txtDcId.Text = objVDCIncoming.DcId.ToString();
                        cmbCust.Text = objVDCIncoming.CustomerId.ToString();
                        cmbCust.Text = General.Retrieve_Name("select CustName from Customer where CustId=" + objVDCIncoming.CustomerId + "");
                        if (objVDCIncoming.PONo != "")
                        {
                            General.Load_Combo(cmbPONo, "select * from LabPO where poid in(select poid from LabPOSub where ItmCancl=false)and CustId=" + objVDCIncoming.CustomerId + "  and cancl=false");
                            cmbPONo.Text = objVDCIncoming.PONo.ToString();
                        }
                        txtDCNo.Text = objVDCIncoming.DCNo.ToString();
                        dtpDCDate.Value = Convert.ToDateTime(objVDCIncoming.DCDate);
                        dtpPODate.Value = Convert.ToDateTime(objVDCIncoming.PODate);
                        CmbTransport.Text = objVDCIncoming.Transport;
                        cmbVehicleno.Text = objVDCIncoming.Vehicleno;
                        CmbTransfrom.Text = objVDCIncoming.Transfrom;
                        txtRem.Text = objVDCIncoming.Rem;
                        CmbTransTo.Text = objVDCIncoming.TransTo;

                        //objVDcInvoice.CompanyId = Variabl.gCompanyId;

                        objDCIncoming.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                        objDCIncoming.Laod_GridDetails(ItemCode, ItemName, UOM, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));

                        DCInGridDetails = objDCIncoming.GetGridDCIncoming(txtDcId.Text.Trim());
                        dGridDetails.DataSource = DCInGridDetails;

                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                            DataTable table = new DataTable();
                            table = objDCIncoming.LoadDrwCodeDescriptionDetls(tItemId);

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                                dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("select ProdName from productL where prodid= " + Convert.ToInt16(DCInGridDetails.Rows[i]["productid"])); //table.Rows[0]["ItemName"].ToString();
                                dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
                                dGridDetails.Rows[i].Cells["Qty"].Value = Convert.ToInt16(DCInGridDetails.Rows[i]["Qty"]);
                                if (objVDCIncoming.PONo != "")
                                    dGridDetails.Rows[i].Cells["POBalQty"].Value = General.Retrieve_Id("select sum(QtyToReci) from LabPOSub where ItemId=" + tItemId + " and POId = (select POId from LabPO where CustId=" + cmbCust.SelectedValue + " and pono='" + cmbPONo.Text.Replace("'", "''") + "' and POTallyR=false)");
                                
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
                clsDCIncoming objDCIncoming = new clsDCIncoming();
                if (objDCIncoming.chk_for_modi_or_Del(Convert.ToInt16(txtDcId.Text), txtDCNo.Text) == true)
                {
                    //getGvDetailsIntoTable();
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    if (res == DialogResult.Yes)
                    {
                        objDCIncoming.Update_Dele_With_LabPO(txtDcId.Text);
                        Delete_Details_DcId_from_DB(); //'delete the child records in dcInvSub                        
                        if (objDCIncoming.DeleteDcInvoice(Convert.ToInt16(txtDcId.Text)) == true)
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

        private void FrmDCIncoming_KeyUp(object sender, KeyEventArgs e)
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
                rows = DCInGridDetails.Select("SlNo = '" + row + "'");
                foreach (DataRow r in rows)
                    DCInGridDetails.Rows.Remove(r);
            }
        }






























    }
}
