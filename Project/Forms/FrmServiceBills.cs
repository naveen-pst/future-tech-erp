using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class FrmServiceBills : Form
    {
        DataTable ServiceGridDetails = new DataTable();
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        bool InvCancl = false;
        bool IsRoundoff = false;
        bool new_flag = false;
        string editingValue;

        public FrmServiceBills()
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
            btnReview.Enabled = false;
            btnApprove.Enabled = false;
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
                    lnklblDebitNote.Visible = false;
                    lnklblDebitNote.Visible = false;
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
                    //General.Load_Combo(cmbPONo, "Select POId,PONo from ServicePo where VendId= " + cmbPartyName.SelectedValue + " ");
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
                    btnReview.Enabled = true;
                    btnApprove.Enabled = true;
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
                    btnPrint.Enabled = true;
                    groupBox1.Enabled = false;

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

        private void FrmServiceBills_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuServiceBills from UserRights Where UserId=" + Variabl.gUserId + "");

            //if (this.ActiveControl.Name=="FrmServiceBills")
            //    this.Close();
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            //LoadDefaults();
            reset_buttons();
            new_flag = false;

            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmServiceBills'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
        }

        private void FrmServiceBills_KeyUp(object sender, KeyEventArgs e)
        {
            if (btnAdd.Enabled == false)
            {
                if (e.KeyCode == Keys.F10)
                {
                    if (lblCancel.Visible == false)
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Cancel this Invoice Bill? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                        if (res == DialogResult.Yes)
                        {
                            InvCancl = true;
                            lblCancel.Visible = true;
                            lblCancel.Text = "Cancelled...";
                            General.Execute_Query("update ServiceInv set InvCancl=true  where  ServiceId=" + Convert.ToInt32(txtServiceId.Text));
                        }
                    }
                    else //imgCancel.Visible = True
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Revert this Cancelled Invoice Bill?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                        if (res == DialogResult.Yes)
                        {
                            InvCancl = false;
                            lblCancel.Visible = false;
                            lblCancel.Text = "Cancelled...";
                            General.Execute_Query("update ServiceInv set InvCancl=false   where  ServiceId=" + Convert.ToInt32(txtServiceId.Text));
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



        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                new_flag = false;

                ServiceGridDetails = General.Clear_Grid("ServiceInvSub", "ServiceId");
                ServiceGridDetails.Columns.Add("ItemCode");
                ServiceGridDetails.Columns.Add("ItemName");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = ServiceGridDetails;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            if (Variabl.gServiceBillsIn == true)
            {
                rdbInBill.Checked = true;
                General.Load_Combo(cmbPartyName, "select Distinct V.VendId,V.VendName from Vendor V,ServicePo PQ Where V.VendId=PQ.VendId  Order by V.VendName");
            }
            else
                //  General.Load_Combo(cmbPartyName, "select * from ServiceCustomer where IsCust=true Order by CustName");
                //loading the cmbpartname according to previous form given data.sunil//31/08/2021.
                General.Load_Combo(cmbPartyName, "select * from ServiceCustomer where IsVend=true Order by CustName");


            //to get the value of 'RoffPurch' from table Misc and to decide whether the bill has to be rounded off or not?
            IsRoundoff = Convert.ToBoolean(General.Retrieve_Name("select RoffPurch from Misc"));//select RoffPurch from Misc
        }

        public void reset_buttons()
        {
            new_flag = false;
            if (InvCancl)  // if the current PO in the screen is cancelled already then
            {
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
                lblCancel.Visible = true;
            }
            else
            {
                //btnEdit.Enabled = true;
                //btnDelete.Enabled = true;
                lblCancel.Visible = false;
            }
        }

        public void unfreeze_controls(bool TF)
        {
            txtTotVal.Enabled = TF;
            cmbPartyName.Enabled = TF;
            txtInvNo.Enabled = TF;
            dtpInvDate.Enabled = TF;
        }

        private void cmbPartyName_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (rdbInBill.Checked == true)
            {
                txtCustAddr.Text = General.Retrieve_Name("Select VendAddr From vendor where VendId= " + cmbPartyName.SelectedValue + " ");
                General.Load_Combo(cmbPONo, "Select POId,PONo from ServicePo where VendId= " + cmbPartyName.SelectedValue + " ");
            }


            //DataRowView row = (DataRowView)cmbPartyName.SelectedItem;            
            //string PartyName = row["CustName"].ToString();    
            //cmbPartyName.Text = PartyName;
            //if (cmbPartyName.Text != "")
            //{
            //    ServiceGridDetails = General.Clear_Grid("ServiceInvSub", "ServiceId");
            //    dGridDetails.DataSource = ServiceGridDetails;

            //    disp_cust_details();
          
            //}
        }

        private void cmbPartyName_TextUpdate(object sender, EventArgs e)
        {
            if (cmbPartyName.Text != "" && cmbPartyName.Text != "System.Data.DataRowView")
            {
                ServiceGridDetails = General.Clear_Grid("ServiceInvSub", "ServiceId");
                dGridDetails.DataSource = ServiceGridDetails;
                ClearFields();
                disp_cust_details();
            }
        }


        public void disp_cust_details()
        {
            clsServiceBills objServiceBills = new clsServiceBills();
            clsVServiceBills objVServiceBills = new clsVServiceBills();
            if (General.Chk_Rec_Exist("Select Count(*) from ServiceCustomer where CustName='" + cmbPartyName.Text.Replace("'", " ") + "'") == true)
            {
                //int CustId = General.Retrieve_Id("Select CustId from ServiceCustomer where CustName='" + cmbPartyName.Text.Replace("'", " ") + "'");
                //objVServiceBills = objServiceBills.GetCustomerDetails(CustId);
                //txtDiscAmt.Text = objVServiceBills.DiscAmt.ToString();
                //txtDiscPer.Text = objVServiceBills.DiscPerc.ToString();
                //txtPFAmt.Text = objVServiceBills.PFAmt.ToString();
                //txtPFPerc.Text = objVServiceBills.PFPerc.ToString();
                //txtServTax.Text = objVServiceBills.ServTax.ToString();
                //txtCessOnServTax.Text = objVServiceBills.CessOnServTax.ToString();
                //txtHighCessOnServTax.Text = objVServiceBills.HighCessOnServTax.ToString();
                //txtVATPerc.Text = objVServiceBills.KVAT.ToString();
                //txtLabAmtForKVAT.Text = objVServiceBills.KVATTaxableAmt.ToString();
                //txtOtherChrgs.Text = objVServiceBills.AnyOtherChrg.ToString();
                //if (objVServiceBills.InvRem != null)
                //    txtRemarks.Text = objVServiceBills.InvRem.ToString();
                //else
                //    txtRemarks.Text = "";
                //txtCustAddr.Text = objVServiceBills.CustAddr.ToString();
            }
            btnAddRecord.Enabled = true;
            unfreeze_controls(true);
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            clsServiceBills objServiceBills = new clsServiceBills();
            clsVServiceBills objVServiceBills = new clsVServiceBills();
            if (cmbPartyName.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select Customer...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                cmbPartyName.Focus();
            }
            if (CheckblankRow() == false)
            {
                DataRow dRow;
                dRow = ServiceGridDetails.NewRow();
                dRow["ServiceId"] = txtServiceId.Text.Trim();
                dRow["ItemID"] = 0;
                dRow["Qty"] = 0;
                dRow["Rate"] = 0;
                dRow["Discount"] = 0;
                //dRow["Amount"] = 0;

                ServiceGridDetails.Rows.Add(dRow);
                dGridDetails.DataSource = ServiceGridDetails;
                dGridAddSlno();
            }
            //objServiceBills.Laod_GridDetails(ItemCode, ItemName, UOM);
        }

        private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["RowRem"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value) != 0)
                {
                    btnAddRecord_Click(sender, e);
                }
            }
        }

        private void dGridDetails_Click(object sender, EventArgs e)
        {
            //if (dGridDetails.RowCount == 0)
                btnAddRecord_Click(sender, e);
        }

        private void dGridDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            dGridDetails.EndEdit();
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"])
            {
                ClassValidation.validFloat_Gridview_Validating(e);
            }
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"])
            {
                ClassValidation.validFloat_Gridview_Validating(e);
            }
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Discount"])
            {
                ClassValidation.validFloat_Gridview_Validating(e);
            }
            //dGridDetails.RefreshEdit();
        }

        private void CheckKey(object sender, KeyPressEventArgs e)
        {
            if (dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["RowRem"] && dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["ItemCode"] && dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["ItemName"] && dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["UOM"])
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
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Discount"])
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    e.Control.KeyPress += new KeyPressEventHandler(CheckKey);
                }
            }

            //if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["ItemCode"].Index)
            //{
            //    ComboBox combo = e.Control as ComboBox;

            //    if (combo == null)
            //        return;

            //    combo.DropDownStyle = ComboBoxStyle.DropDown;

            //}


            if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["ItemCode"].Index)
            {
                var combo = e.Control as ComboBox;
                if (combo != null)
                {
                    combo.DropDownStyle = ComboBoxStyle.DropDown;
                    combo.TextChanged += (s, ev) =>
                    {
                        editingValue = combo.Text;
                    };
                }
            }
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Add")
            {
                funAdd();
                new_flag = true;
            }
            else
            {
                funSave();
            }
        }

        private void funAdd()
        {
            unfreeze_controls(true);
            new_flag = true;

            ClearFields();
            if (Variabl.gServiceBillsIn == true)
            {
                rdbInBill.Checked = true;
                rdbOutBill.Checked = false;
            }
            else
            {
                rdbInBill.Checked = false;
                rdbOutBill.Checked = true;
            }
            LoadDefaults();


            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));

            if (rdbInBill.Checked == true)
                txtInvNo.Text = ""; //clsobj.Retrieve_Id("select max(InvNoIn) from ServiceInv") + 1
            else
                txtInvNo.Text = Convert.ToString(General.Retrieve_Id("select  InvNo from ServiceInv where InvNo<> null and InvNo<>'nil'") + 1);

            txtServiceId.Text = General.Get_New_Id("ServiceInv", "ServiceId");
            cmbPartyName.Focus();
        }

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                clsServiceBills objServiceBills = new clsServiceBills();
                clsVServiceBills objVServiceBills = new clsVServiceBills();

                int tItemId = 0;
                string tItemCode;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = 0;

                if (e.ColumnIndex == dGridDetails.Columns["ItemCode"].Index && e.RowIndex >= 0)
                {
                    //var comboColumn = dGridDetails.Columns[e.ColumnIndex] as DataGridViewComboBoxColumn;
                    //if (comboColumn != null && editingValue != "" &&  !comboColumn.Items.Contains(editingValue))
                    //{
                    //    comboColumn.Items.Add(editingValue);
                    //    dGridDetails[e.ColumnIndex, e.RowIndex].Value = editingValue;
                    //    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value = editingValue;
                    //}

                    if (General.Chk_Rec_Exist("select count(*) from ServiceItems where ItemCode='" + editingValue.Replace("'", "''") + "'"))
                    {


                        tItemCode = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();
                        tItemId = General.Retrieve_Id("Select ItemId From ServiceItems where ItemCode='" + tItemCode.Replace("'", "''") + "'");    // Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value);

                        DataTable table = General.Get_DBRec_Details("select UOM,Rate from ServiceInvSub where ItemId=" + tItemId + " and  ServiceId=(SELECT max(ServiceId) From ServiceInvSub WHERE ItemId=" + tItemId + ")");
                        if (table.Rows.Count > 0)
                        {
                            //MSFlex.TextMatrix(MSFlex.Row, 5) = .Fields("AltQty")
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = table.Rows[0]["UOM"].ToString();
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = table.Rows[0]["Rate"].ToString();
                        }
                        else
                        {
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from ServiceItems Where ItemId = " + tItemId);
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = General.Retrieve_Id("Select Rate from ServiceItems Where ItemId = " + tItemId);
                        }
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = tItemId;
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from ServiceItems where ItemId=" + tItemId + "");
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = 0;
                    }
                    else
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = 0;
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = 0;
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = 0;
                    }
                }
                else if (e.ColumnIndex == dGridDetails.Columns["ItemName"].Index && e.RowIndex >= 0)
                {
                    var comboColumn = dGridDetails.Columns[e.ColumnIndex] as DataGridViewComboBoxColumn;
                    if (comboColumn != null && editingValue != "" && !comboColumn.Items.Contains(editingValue))
                    {
                        comboColumn.Items.Add(editingValue);
                        dGridDetails[e.ColumnIndex, e.RowIndex].Value = editingValue;
                        //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value = editingValue;
                    }
                }
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value) - (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value) / 100)).ToString("0.00");


            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }

            FunCalculate();
        }

        private void FunCalculate()
        {
            try
            {
                decimal tot = 0;
                decimal vat = 0;
                decimal ServTax = 0;
                decimal CessonServTax = 0;
                decimal HighCessOnST = 0;
                int a = dGridDetails.RowCount;


                decimal DisAmt = 0;
                decimal PFAmt = 0;
                decimal LabVatAmt = 0;
                decimal VatAmt = 0;

                if (a > 0)
                {
                    for (int i = 0; i < a; i++)
                    {
                        //tot = tot + Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value);
                        tot = tot + ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));
                        dGridDetails.Rows[i].Cells["Amount"].Value = ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100)); ;
                    }
                }

                //if (txtDiscPer.Text == "0")
                //    DisAmt = 0;
                //txtDiscAmt.Text = DisAmt.ToString("0.00");


                if (Convert.ToDecimal(txtDiscAmt.Text == "" || txtDiscAmt.Text == "0" ? 0 : Convert.ToDecimal(txtDiscAmt.Text)) > 0)
                {
                    //DisAmt = Convert.ToDecimal(txtDiscAmt.Text);
                    tot = tot - Convert.ToDecimal(txtDiscAmt.Text == "" ? 0 : Convert.ToDecimal(txtDiscAmt.Text));
                }
                else
                {
                    //DisAmt = (tot * Convert.ToDecimal(txtDiscPer.Text) / 100);
                    tot = tot - (tot * Convert.ToDecimal(txtDiscPer.Text == "" ? 0 : Convert.ToDecimal(txtDiscPer.Text)) / 100);

                }
                //txtDiscAmt.Text = DisAmt.ToString("0.00");

                if (Convert.ToDecimal(txtPFPerc.Text == "" || txtPFPerc.Text == "0" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
                {
                    PFAmt = (tot * Convert.ToDecimal(txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) / 100);
                    //tot = tot + (tot * Convert.ToDecimal(txtPFPerc.Text) / 100);
                }
                else
                {
                    //if (txtPFPerc.Text == "0")
                    //    txtPFAmt.Text = "0.00";
                    PFAmt = Convert.ToDecimal(txtPFAmt.Text == "" ? 0 : Convert.ToDecimal(txtPFAmt.Text));
                    //tot = tot + Convert.ToDecimal(txtPFAmt.Text);
                }
                //txtPFAmt.Text = PFAmt.ToString("0.00");   
                tot = tot + PFAmt;


                if (Convert.ToDecimal(txtLabAmtForKVAT.Text == "" || txtLabAmtForKVAT.Text == "0" ? 0 : Convert.ToDecimal(txtLabAmtForKVAT.Text)) != 0)
                {
                    LabVatAmt = Convert.ToDecimal(tot * Convert.ToDecimal(txtLabAmtForKVAT.Text == "" ? 0 : Convert.ToDecimal(txtLabAmtForKVAT.Text)) / 100);
                    VatAmt = ((tot * Convert.ToDecimal(txtLabAmtForKVAT.Text == "" ? 0 : Convert.ToDecimal(txtLabAmtForKVAT.Text)) / 100) * Convert.ToDecimal(txtVATPerc.Text == "" ? 0 : Convert.ToDecimal(txtVATPerc.Text)) / 100);
                    vat = ((tot * Convert.ToDecimal(txtLabAmtForKVAT.Text == "" ? 0 : Convert.ToDecimal(txtLabAmtForKVAT.Text)) / 100) * Convert.ToDecimal(txtVATPerc.Text == "" ? 0 : Convert.ToDecimal(txtVATPerc.Text)) / 100);
                }
                else
                {
                    VatAmt = (tot * Convert.ToDecimal(txtVATPerc.Text == "" ? 0 : Convert.ToDecimal(txtVATPerc.Text)) / 100);
                    vat = (tot * Convert.ToDecimal(txtVATPerc.Text == "" ? 0 : Convert.ToDecimal(txtVATPerc.Text)) / 100);
                }
                txtLabAmtForKVATAmt.Text = LabVatAmt.ToString("0.00");
                txtVATAmt.Text = VatAmt.ToString("0.00");

                //ServTax = ((vat + tot) * Convert.ToDecimal(txtServTax.Text == "" ? 0 : Convert.ToDecimal(txtServTax.Text)) / 100);
                //txtServTaxAmt.Text = ((vat + tot) * Convert.ToDecimal(txtServTax.Text == "" ? 0 : Convert.ToDecimal(txtServTax.Text)) / 100).ToString("0.00");

                //CessonServTax = ((vat + tot) * Convert.ToDecimal(txtCessOnServTax.Text == "" ? 0 : Convert.ToDecimal(txtCessOnServTax.Text) / 100));
                //txtCessOnServTaxAmt.Text = ((vat + tot) * Convert.ToDecimal(txtCessOnServTax.Text == "" ? 0 : Convert.ToDecimal(txtCessOnServTax.Text)) / 100).ToString("0.00");

                //HighCessOnST = ((vat + tot) * Convert.ToDecimal(txtHighCessOnServTax.Text == "" ? 0 : Convert.ToDecimal(txtHighCessOnServTax.Text) / 100));
                //txtHighCessOnServTaxAmt.Text = ((vat + tot) * Convert.ToDecimal(txtHighCessOnServTax.Text == "" ? 0 : Convert.ToDecimal(txtHighCessOnServTax.Text) / 100)).ToString("0.00");
                if (txtServTax.Text != "" && txtCessOnServTax.Text != "" && txtHighCessOnServTax.Text != "")
                {


                    ServTax = tot * Convert.ToDecimal(txtServTax.Text) / 100;
                    CessonServTax = tot * Convert.ToDecimal(txtCessOnServTax.Text) / 100;
                    HighCessOnST = tot * Convert.ToDecimal(txtHighCessOnServTax.Text) / 100;
                    txtServTaxAmt.Text = ((tot * Convert.ToDecimal(txtServTax.Text)) / 100).ToString("0.00");
                    txtCessOnServTaxAmt.Text = ((tot * Convert.ToDecimal(txtCessOnServTax.Text)) / 100).ToString("0.00");
                    txtHighCessOnServTaxAmt.Text = ((tot * Convert.ToDecimal(txtHighCessOnServTax.Text)) / 100).ToString("0.00");
                    //txtTotalGST.Text = (ServTax + CessonServTax + HighCessOnST).ToString();

                    

                    //tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(tot)));
                    //tot = Math.Round(tot);
                    //tot = tot + ServTax + CessonServTax + HighCessOnST;
                    tot = (tot + vat + ServTax + HighCessOnST + CessonServTax);
                    tot = (tot + Convert.ToDecimal(txtOtherChrgs.Text == "" ? 0 : Convert.ToDecimal(txtOtherChrgs.Text)));
                    if (IsRoundoff == true)
                        txtTotVal.Text = ((int)Math.Floor((double)(tot + (tot - (int)Math.Floor((double)tot))))).ToString("0.00");
                    else
                        txtTotVal.Text = tot.ToString("0.00");
                }

                //tot = (tot + vat + ServTax + HighCessOnST + CessonServTax);
                //tot = (tot + Convert.ToDecimal(txtOtherChrgs.Text == "" ? 0 : Convert.ToDecimal(txtOtherChrgs.Text)));

                //if (IsRoundoff == true)
                //    txtTotVal.Text = ((int)Math.Floor((double)(tot + (tot - (int)Math.Floor((double)tot))))).ToString("0.00");
                //else
                //    txtTotVal.Text = tot.ToString("0.00");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        //public bool chk_for_modification()
        //{
        //    if (General.Chk_Rec_Exist("SELECT count(*) FROM ServiceInv WHERE ServiceId=" + txtServiceId.Text + " AND TotVal<>Balance") == true)
        //    {
        //        MessageBox.Show(Form.ActiveForm, "Modification not allowed, since Some Cash Flow is made in this Regard!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
        //        return false;
        //    }
        //    else
        //        return true;
        //}
        public bool isvalid()
        {
            if (cmbPartyName.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Select a customer Name.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (cmbPartyName.Enabled == true)
                    cmbPartyName.Focus();
                return false;
            }
            else if (txtInvNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the Invoice Number .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (txtInvNo.Enabled == true)
                    txtInvNo.Focus();
                return false;
            }
            else if (txtCustAddr.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the Customer Address ..... ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (txtCustAddr.Enabled == true)
                {
                    txtCustAddr.Focus();
                }
                return false;
            }
            //else if (General.Chk_Rec_Exist("select count(*) from ServiceCustomer where Custname='" + cmbPartyName.Text.Replace("'", "''") + "'") == false)
            //{
            //    DialogResult res = MessageBox.Show(Form.ActiveForm, "Customer does not exist ... Do you want to create? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
            //    if (res == DialogResult.Yes)
            //    {
            //        int CustId = General.Retrieve_Id("Select max(CustId) from ServiceCustomer") + 1;
            //        string tQuery = "";

            //        if (rdbOutBill.Checked == true)
            //            tQuery = "INSERT INTO [ServiceCustomer] ([CustId],[CustName],[CustAddr],[IsCust],[IsVend]) VALUES " +
            //               "(" + CustId + ",'" + cmbPartyName.Text + "','" + txtCustAddr.Text + "','" + true + "','" + false + "')";
            //        else
            //            tQuery = "INSERT INTO [ServiceCustomer] ([CustId],[CustName],[CustAddr],[IsCust],[IsVend]) VALUES " +
            //             "(" + CustId + ",'" + cmbPartyName.Text + "','" + txtCustAddr.Text + "','" + false + "','" + true + "')";

            //        General.Execute_Query(tQuery);
            //    }
            //}
            else if (txtTotVal.Text == "" || txtTotVal.Text == "0")
            {
                MessageBox.Show(Form.ActiveForm, "Enter a Valid  Invoice Value .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtTotVal.Focus();
                return false;
            }
            else if (getValidForFlex() == false)
            {
                return false;
            }
            else if (txtServTax.Text == "" || txtCessOnServTax.Text =="")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the Invoice Number .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtServTax.Enabled == true)
                    txtServTax.Focus();
                return false;
            }
            return true;
        }

        public bool getValidForFlex()
        {

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["Rate"].Value == null || tGVRow.Cells["Rate"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the Valid Rate .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    //Call placeit(i, 6)
                    return false;
                }
                else if (tGVRow.Cells["ItemName"].Value.ToString() == null || tGVRow.Cells["ItemName"].Value.ToString() == "" || tGVRow.Cells["ItemName"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemName .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    //Call placeit(i, 3)
                    return false;
                }
                else if (tGVRow.Cells["ItemCode"].Value.ToString() == null || tGVRow.Cells["ItemCode"].Value.ToString() == "" || tGVRow.Cells["ItemCode"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemCode .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    //Call placeit(i, 4)
                    return false;
                }
                else if (tGVRow.Cells["UOM"].Value.ToString() == null || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["UOM"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the MeasureUnit .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    //Call placeit(i, 16)
                    return false;
                }
            }
            foreach (DataGridViewRow dRow in dGridDetails.Rows)
            {
                if (General.Chk_Rec_Exist("select Count(*) from ServiceItems where ItemCode='" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "'") == false)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Item does not exist ... Do you want to create?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    if (res == DialogResult.Yes)
                    {
                        int ItemId = Convert.ToInt16(General.Get_New_Id("ServiceItems", "ItemId"));
                        string tQuery = "INSERT INTO [ServiceItems] ([ItemId],[ItemCode],[ItemName],[CategoryCode],[MeasureUnit],[AltMeasureUnit]) VALUES " +
                            "(" + ItemId + ",'" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "','" + dRow.Cells["ItemName"].FormattedValue.ToString().Replace("'", "''") + "','2','" + dRow.Cells["UOM"].FormattedValue + "','" + dRow.Cells["UOM"].FormattedValue + "')";
                        General.Execute_Query(tQuery);
                    }
                }
            }
            return true;
        }

        //public Boolean check_For_Duplication()
        //{
        //    if (rdbInBill.Checked == true)
        //    {
        //        if (General.Chk_Rec_Exist("select count(*) from ServiceInv where InvNoIn='" + txtInvNo.Text.Replace("'", "''") + "' and  InvdateT between #4/1/" + General.get_FinYear(dtpInvDate.Value) + "# and #3/31/" + (General.get_FinYear(dtpInvDate.Value) + 1) + " 23:59# ") == true)
        //        {
        //            MessageBox.Show(Form.ActiveForm, " A Record with Same Invoice No. already exists !!!", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
        //            return true;
        //        }
        //    }
        //    else if (rdbOutBill.Checked == true)
        //    {
        //        if (General.Chk_Rec_Exist("select count(*) from ServiceInv where InvNo='" + txtInvNo.Text.Replace("'", "''") + "' and  InvdateT  between #4/1/" + General.get_FinYear(dtpInvDate.Value) + "# and #3/31/" + (General.get_FinYear(dtpInvDate.Value) + 1) + " 23:59# ") == true)
        //        {
        //            MessageBox.Show(Form.ActiveForm, " A Record with Same Invoice No. already exists !!!", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
        //            return true;
        //        }
        //    }
        //    return false;
        //}



        private void funSave()
        {
            clsServiceBills objServiceBills = new clsServiceBills();
            clsVServiceBills objVServiceBills = new clsVServiceBills();
            try
            {
                FunCalculate();
                //if (chk_for_modification() == true)
                //{
                    if (isvalid() == true)
                    {
                        //if (check_For_Duplication() == true)
                        //{
                        //    MessageBox.Show(Form.ActiveForm, "Invoice Number already exists...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        //    txtInvNo.Focus();
                        //    return;
                        //}
                        objVServiceBills.ServiceId = Convert.ToInt32(txtServiceId.Text.Trim());
                        objVServiceBills.CustomerId = Convert.ToInt32(cmbPartyName.SelectedValue);

                        if (rdbInBill.Checked == true)
                            objVServiceBills.InvNoIn = txtInvNo.Text.Trim();
                        else
                            objVServiceBills.InvNo = txtInvNo.Text.Trim();

                        objVServiceBills.InvDate = dtpInvDate.Value;
                        objVServiceBills.CustAddr = txtCustAddr.Text.Trim();
                        objVServiceBills.PoNo = Convert.ToString(cmbPONo.SelectedValue);
                        objVServiceBills.PoDate = dtpPODate.Value;
                        objVServiceBills.PayTerm = txtPayTerm.Text.Trim();
                        objVServiceBills.InvRem = txtRemarks.Text.Trim();
                        if (rdbInBill.Checked == true)
                            objVServiceBills.InBill = true;
                        else
                            objVServiceBills.OutBill = true;

                        if (txtDiscPer.Text.Trim() != "")
                            objVServiceBills.DiscPerc = Convert.ToDecimal(txtDiscPer.Text.Trim());
                        else
                            objVServiceBills.DiscPerc = 0;

                        if (txtDiscAmt.Text.Trim() != "")
                            objVServiceBills.DiscAmt = Convert.ToDecimal(txtDiscAmt.Text.Trim());
                        else
                            objVServiceBills.DiscAmt = 0;

                        if (txtPFPerc.Text.Trim() != "")
                            objVServiceBills.PFPerc = Convert.ToDecimal(txtPFPerc.Text.Trim());
                        else
                            objVServiceBills.PFPerc = 0;

                        if (txtPFAmt.Text.Trim() != "")
                            objVServiceBills.PFAmt = Convert.ToDecimal(txtPFAmt.Text.Trim());
                        else
                            objVServiceBills.PFAmt = 0;


                        if (txtServTax.Text.Trim() != "")
                            objVServiceBills.ServTax = Convert.ToDecimal(txtServTax.Text.Trim());
                        else
                            objVServiceBills.ServTax = 0;

                        if (txtCessOnServTax.Text.Trim() != "")
                            objVServiceBills.CessOnServTax = Convert.ToDecimal(txtCessOnServTax.Text.Trim());
                        else
                            objVServiceBills.CessOnServTax = 0;

                        if (txtHighCessOnServTax.Text.Trim() != "")
                            objVServiceBills.HighCessOnServTax = Convert.ToDecimal(txtHighCessOnServTax.Text.Trim());
                        else
                            objVServiceBills.HighCessOnServTax = 0;

                        if (txtVATPerc.Text.Trim() != "")
                            objVServiceBills.KVAT = Convert.ToDecimal(txtVATPerc.Text.Trim());
                        else
                            objVServiceBills.KVAT = 0;

                        if (txtLabAmtForKVAT.Text.Trim() != "")
                            objVServiceBills.KVATTaxableAmt = Convert.ToDecimal(txtLabAmtForKVAT.Text.Trim());
                        else
                            objVServiceBills.KVATTaxableAmt = 0;

                        if (txtOtherChrgs.Text.Trim() != "")
                            objVServiceBills.AnyOtherChrg = Convert.ToDecimal(txtOtherChrgs.Text.Trim());
                        else
                            objVServiceBills.AnyOtherChrg = 0;

                        if (txtTotVal.Text.Trim() != "")
                            objVServiceBills.TotVal = Convert.ToDecimal(txtTotVal.Text.Trim());
                        else
                            objVServiceBills.TotVal = 0;

                        objVServiceBills.ReviewedBy = Convert.ToInt32(cmbReviewedBy.SelectedValue);
                        objVServiceBills.ApprovedBy = Convert.ToInt32(cmbApprovedBy.SelectedValue);

                        objVServiceBills.CompanyId = Variabl.gCompanyId;
                        objVServiceBills.CreatedBy = Variabl.gUserId;
                        DialogResult res;
                        if (btnAdd.Text == "&Save")
                            res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                        else
                            res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                        if (res == DialogResult.Yes)
                        {
                            objVServiceBills.ServiceId = Convert.ToInt32(txtServiceId.Text.Trim());
                            txtServiceId.Text = objVServiceBills.ServiceId.ToString();

                            //getGvDetailsIntoTable();
                        ServiceGridDetails = General.Grid_to_Table(dGridDetails);
                        NoOfItems = ServiceGridDetails.Rows.Count;

                            if (objServiceBills.SaveServiceInv(objVServiceBills, NoOfItems, btnAdd) == true)
                            {
                                if (new_flag == false)   //'since NV may takes place in the changes the following code should not be disturbed  for modify status
                                    objServiceBills.Delete_Details_ServiceId_from_DB(Convert.ToInt32(txtServiceId.Text));

                                objServiceBills.SaveGridServiceInv(ServiceGridDetails, txtServiceId.Text.Trim());


                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );

                                SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));

                                ClearFields();
                                reset_buttons();
                            }
                            else
                            {
                                MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                            }
                        }
                    //}
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void getGvDetailsIntoTable()
        {
            clsServiceBills objServiceBills = new clsServiceBills();
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    ServiceGridDetails.Rows[i]["ServiceId"] = txtServiceId.Text.Trim().ToString();
                    ServiceGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    ServiceGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    ServiceGridDetails.Rows[i]["UOM"] = dGridDetails.Rows[i].Cells["UOM"].Value;
                    ServiceGridDetails.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    ServiceGridDetails.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                    ServiceGridDetails.Rows[i]["Discount"] = dGridDetails.Rows[i].Cells["Discount"].Value;
                    ServiceGridDetails.Rows[i]["Amount"] = dGridDetails.Rows[i].Cells["Amount"].Value;
                    ServiceGridDetails.Rows[i]["RowRem"] = dGridDetails.Rows[i].Cells["RowRem"].Value;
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
            if (cmbApprovedBy.Text == "")
                cmbApprovedBy.Enabled = true;
            if (btnEdit.Text == "&Edit")
                lblApprovalRequest.Enabled = true;
            else
                lblApprovalRequest.Enabled = false;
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
            Variabl.gServiceBillsIn = false;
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
                clsServiceBills objServiceBills = new clsServiceBills();
                if (General.Chk_Rec_Exist("SELECT count(*) FROM ServiceInv WHERE DcInvId=" + Convert.ToInt16(txtServiceId.Text) + " AND TotVal<>Balance") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC No: " + txtInvNo.Text + ", since some Cash flow has been made in this regard!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );

                }
                else
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    if (res == DialogResult.Yes)
                    {
                        if (objServiceBills.DeleteServiceInv(Convert.ToInt16(txtServiceId.Text)) == true)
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

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
            reset_buttons();
            lblApprovalRequest.Enabled = true;
        }

        private void ViewFunction()
        {
            try
            {
                new_flag = false;
                clsServiceBills objServiceBills = new clsServiceBills();
                clsVServiceBills objVServiceBills = new clsVServiceBills();

                if ((objServiceBills.CountDcInvoice()) == true)
                {
                    Variabl.gViewForm = "FrmServiceBills";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        if (Variabl.gServiceBillsIn == true)
                        {
                            rdbInBill.Checked = true;
                            rdbOutBill.Checked = false;
                        }
                        else
                        {
                            rdbInBill.Checked = false;
                            rdbOutBill.Checked = true;
                        }
                        LoadDefaults();
                        txtServiceId.Text = Variabl.gViewValue;

                        objVServiceBills = objServiceBills.GetServiceInv(txtServiceId.Text.Trim());
                        if (objVServiceBills.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVServiceBills.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVServiceBills.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVServiceBills.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVServiceBills.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVServiceBills.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        txtServiceId.Text = objVServiceBills.ServiceId.ToString();
                        //cmbPartyName.Text = General.Retrieve_Name("select V.VendName from Vendor V where V.VendId=" + objVServiceBills.CustomerId + "");
                        cmbPartyName.SelectedValue = objVServiceBills.CustomerId;
                        cmbPartyName_SelectionChangeCommitted(null, null);
                        //cmbPartyName.Text = General.Retrieve_Name("select CustName from ServiceCustomer where CustId=" + objVServiceBills.CustomerId + "");
                        if (rdbOutBill.Checked == true)
                            txtInvNo.Text = objVServiceBills.InvNo.ToString();
                        else
                            txtInvNo.Text = objVServiceBills.InvNoIn.ToString();
                        dtpInvDate.Value = Convert.ToDateTime(objVServiceBills.InvDate);
                        txtCustAddr.Text = objVServiceBills.CustAddr;
                        cmbPONo.SelectedValue = objVServiceBills.PoNo;
                        dtpPODate.Value = Convert.ToDateTime(objVServiceBills.PoDate);
                        txtPayTerm.Text = objVServiceBills.PayTerm;
                        txtRemarks.Text = objVServiceBills.InvRem;
                        rdbInBill.Checked = objVServiceBills.InBill;
                        rdbOutBill.Checked = objVServiceBills.OutBill;
                        txtDiscPer.Text = objVServiceBills.DiscPerc.ToString();
                        txtDiscAmt.Text = objVServiceBills.DiscAmt.ToString();
                        txtPFPerc.Text = objVServiceBills.PFPerc.ToString();
                        txtPFAmt.Text = objVServiceBills.PFAmt.ToString();
                        txtServTax.Text = objVServiceBills.ServTax.ToString();
                        txtCessOnServTax.Text = objVServiceBills.CessOnServTax.ToString();
                        txtHighCessOnServTax.Text = objVServiceBills.HighCessOnServTax.ToString();
                        txtVATPerc.Text = objVServiceBills.KVAT.ToString();
                        txtLabAmtForKVAT.Text = objVServiceBills.KVATTaxableAmt.ToString();
                        txtOtherChrgs.Text = objVServiceBills.AnyOtherChrg.ToString();
                        txtTotVal.Text = objVServiceBills.TotVal.ToString();

                        //objServiceBills.Laod_GridDetails(ItemCode, ItemName, UOM);

                        ServiceGridDetails = objServiceBills.GetGridServiceInv(txtServiceId.Text.Trim());
                        dGridDetails.DataSource = ServiceGridDetails;
                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                            DataTable table = new DataTable();
                            table = objServiceBills.LoadDrwCodeDescriptionDetls(tItemId);

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                               // dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
                            }
                        }
                        FunCalculate();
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


        //private void txtTotVal_DoubleClick(object sender, EventArgs e)
        //{
        //    FunCalculate();
        //}

        private void txtdiscPerc_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtDiscPer);
        }

        private void txtdiscAmt_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtDiscAmt);
        }

        private void txtPFPerc_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtPFPerc);
        }

        private void txtPFAmt_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtPFAmt);
        }

        private void txtServTax_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtServTax);
        }

        private void txtCessOnServTax_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtCessOnServTax);
        }

        private void txtHighCessOnServTax_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtHighCessOnServTax);
        }

        private void txtVATPerc_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtVATPerc);
        }

        private void txtLabAmtForKVAT_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtLabAmtForKVAT);
        }

        private void txtOtherChrgs_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtOtherChrgs);
        }

        private void txtDiscPer_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (Convert.ToDecimal(txtDiscPer.Text == "" ? 0 : Convert.ToDecimal(txtDiscPer.Text)) > 0)
                txtDiscAmt.Text = "0";
        }

        private void txtDiscAmt_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (Convert.ToDecimal(txtDiscAmt.Text == "" ? 0 : Convert.ToDecimal(txtDiscAmt.Text)) > 0)
                txtDiscPer.Text = "0";
        }



        private void txtPFPerc_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (Convert.ToDecimal(txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
                txtPFAmt.Text = "0";
            //ClassValidation.validFloat_Keypress();
        }

        private void txtPFAmt_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (Convert.ToDecimal(txtPFAmt.Text == "" ? 0 : Convert.ToDecimal(txtPFAmt.Text)) > 0)
                txtPFPerc.Text = "0";
        }

        private void txtServTax_TextChanged(object sender, EventArgs e)
        {
            if (txtServTax.Text != "" && txtServTax.Text != " " && txtCessOnServTax.Text != "" && txtCessOnServTax.Text != " " && txtHighCessOnServTax.Text != "" && txtHighCessOnServTax.Text != " ")
            {

                if (Convert.ToDecimal(txtServTax.Text) > 0 | txtServTax.Text != "0")
                {
                    txtHighCessOnServTax.Text = "0";
                }
            }
            FunCalculate();
        }

        private void txtCessOnServTax_TextChanged(object sender, EventArgs e)
        {
            if (txtServTax.Text != "" && txtServTax.Text != " " && txtCessOnServTax.Text != "" && txtCessOnServTax.Text != " " && txtHighCessOnServTax.Text != "" && txtHighCessOnServTax.Text != " ")
            {

                if (Convert.ToDecimal(txtCessOnServTax.Text) > 0 | txtCessOnServTax.Text != "0")
                {
                    txtHighCessOnServTax.Text = "0";
                }
            }
            FunCalculate();
        }

        private void txtHighCessOnServTax_TextChanged(object sender, EventArgs e)
        {
            if (txtServTax.Text != "" && txtServTax.Text != " " && txtCessOnServTax.Text != "" && txtCessOnServTax.Text != " " && txtHighCessOnServTax.Text != "" && txtHighCessOnServTax.Text != " ")
            {
                if (Convert.ToDecimal(txtHighCessOnServTax.Text) > 0 | txtHighCessOnServTax.Text != "0")
                {

                    txtServTax.Text = "0";
                    txtCessOnServTax.Text = "0";
                }

            }
            FunCalculate();
        }

        private void txtVATPerc_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }

        private void txtLabAmtForKVAT_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }

        private void txtOtherChrgs_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }



        private void txtDiscAmt_KeyUp(object sender, KeyEventArgs e)
        {
            //if (txtDiscAmt.Text != "0" && txtDiscPer.Text != "0")
            //    txtDiscPer.Text = "0";
        }

        private void lnklblDebitNote_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Variabl.gdcRinvRpo = "SER";
            if (rdbInBill.Checked == true)
                Variabl.gServiceBillsIn = true;
            else
                Variabl.gServiceBillsIn = false;
            Variabl.gDcInvoiceID = Convert.ToInt32(txtServiceId.Text.Trim());
            Variabl.gC_InvoiceNo = txtInvNo.Text.Trim();
            Variabl.gVendorCode = General.Retrieve_Id("select CustId from ServiceCustomer where CustName='" + cmbPartyName.Text.Replace("'", "''") + "'");
            Variabl.gC_FORMVAL = 3;
            FrmDbCrNote chFrmDbCrNote = new FrmDbCrNote();
            //chFrmDbCrNote.StartPosition = FormStartPosition.CenterScreen;
            chFrmDbCrNote.ShowDialog();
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
                rows = ServiceGridDetails.Select("SlNo = '" + row + "'");
                foreach (DataRow r in rows)
                    ServiceGridDetails.Rows.Remove(r);
            }
        }

        private void cmbPONo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            // if (Convert.ToInt32((DataRowView)cmbPONo.SelectedValue) > 0)
            //{
            //General.Get_DBRec_BindGrid(dGridDetails, "Select S.POId,S.ItemId,S.UOM as UOM ,S.Qty as Qty,S.Rate as Rate,S.Discount as Discount from ServicepoSub where S.POId =" + cmbPartyName.SelectedValue + " ");


            General.Get_DBRec_BindGrid(dGridDetails, "select sp.POId as POId,ss.Id as ItemId, ss.ServiceCode as ItemCode ,ss.ServiceDescn as ItemName,s.Qty as Qty,s.Rate as Rate,s.Discount as Discount from serviceposub s,servicequotation sq,servicepo sp,services ss where s.POId = sp.POId and s.QuoteId = sq.QuoteId and ss.Id = s.ItemId and sp.POId = " + cmbPONo.SelectedValue + " ");

            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            {
                DataTable Table = General.Get_DBRec_Details("Select * from Services where Id =" + dGridDetails.Rows[i].Cells["ItemId"].Value + "");
                dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureName from Measurement Where MeasureCode=" + Table.Rows[0]["UOM"].ToString());
                dGridDetails.Rows[i].Cells["ServiceId"].Value = txtServiceId.Text.Trim().ToString();
                dGridDetails.Rows[i].Cells["Amount"].Value = ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100)); ;
                //dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("");
                // dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("");
            }
            try
            {
                decimal tot = 0;

                int a = dGridDetails.RowCount;

                if (a > 0)
                {
                    for (int i = 0; i < a; i++)
                    {
                        //tot = tot + (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));
                        tot = tot + Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                    }
                }
                txtTotVal.Text = tot.ToString("0.00");
            }
            catch (Exception ee1)
            {
                MessageBox.Show(ee1.Message);
            }

        }

        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtTotVal_Click(object sender, EventArgs e)
        {
            FunCalculate();
        }

        private void btnReview_Click(object sender, EventArgs e)
        {
            cmbReviewedBy.SelectedValue = Variabl.gUserId;
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (General.Retrieve_Id("Select UserPermission from User Where UserId=" + Variabl.gUserId) == 1)
                cmbApprovedBy.SelectedValue = Variabl.gUserId;
            else if (cmbApprovedBy.Text != "")
            {
                if (General.Chk_Rec_Exist("Select * from ApproveByMail Where ApprovalCode='" + cmbApprovedBy.Text + "' and DocumentType=4" + " and DocumentId=" + txtServiceId.Text) == true)
                {
                    int EmpId = General.Retrieve_Id("Select ApproverId from ApproveByMail Where ApprovalCode='" + cmbApprovedBy.Text + "' and DocumentType=4" + " and DocumentId=" + txtServiceId.Text);
                    cmbApprovedBy.SelectedValue = General.Retrieve_Id("Select * from User Where EmpId=" + EmpId);
                    General.Insert_Update_Delete("Update ServiceInv Set ApprovedBy=" + cmbApprovedBy.SelectedValue + "  WHERE POId = " + txtServiceId.Text);
                    //SendMail = true;
                    //btnPrint_Click(sender, e);
                    //SendApprovalMail();
                    reset_buttons();
                }
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "You do not have permission to Approve Invoice! ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
            }
        }
    }
    }

