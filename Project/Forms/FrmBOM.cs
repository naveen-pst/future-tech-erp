using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using System.Data.OleDb;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;


namespace eTrans.Forms
{
    public partial class FrmBOM : Form
    {
        bool new_flag;
        int User_Value = 0;
        int Screen_Id = 0;
        DataTable BOMGridDetails = new DataTable();
        public FrmBOM()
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

        private void FrmBOM_Load(object sender, EventArgs e)
        {
            new_flag = false;
            User_Value = General.Retrieve_Id("select mnuBOM from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmBOM'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
            if (Variabl.gFormAsPopUp == true)
            {
                btnAdd_Click(sender, e);
                cmbCustomer.SelectedValue = Variabl.gCustIdEnquiryToBOM;
                cmbCustomer_SelectionChangeCommitted(sender, e);
            }
           
        }

        public void LoadDefaults()
        {
            clsBOM objBOM = new clsBOM(); 
            //objBOM.Load_Items(cmbAssembly);
            General.Load_Combo(cmbCustomer, "Select * from Customer Order by CustName");
            General.Load_Combo(cmbCategory, "Select CategoryCode,CategoryName from Category Order by CategoryName");
            rdbCustomerPart.Checked = true;
            lstItemCode.Visible = false;
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);

                BOMGridDetails = General.Clear_Grid("AssemblyDef", "AssmblyID");
                BOMGridDetails.Columns.Add("ItemCode");
                BOMGridDetails.Columns.Add("ItemName");
                BOMGridDetails.Columns.Add("UOM");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = BOMGridDetails;

                rdbCustomerPart.Checked = true;
                lstItemCode.Visible = false;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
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
                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = true;
                    btnReset.Enabled = false;

                    //btnPrintTaxInv.Enabled = false;
                    groupBox1.Enabled = false;

                    break;

                case 1: //Add
                    if (User_Value != 4 && (User_Value != 1 || User_Value != 0))
                    {
                        btnAdd.Enabled = true;
                        btnAdd.Text = "&Save";
                    }

                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = false;
                    btnDelete.Enabled = true;
                    btnReset.Enabled = true;
                    //btnPrintTaxInv.Enabled = false;
                    groupBox1.Enabled = true;
                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = true;
                    btnReset.Enabled = false;
                    //btnPrintTaxInv.Enabled = true;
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
                    if (User_Value == 1)
                    {
                        btnEdit.Enabled = false;
                    }

                    btnView.Enabled = false;
                    btnDelete.Enabled = true;
                    btnReset.Enabled = true;
                    //btnPrintTaxInv.Enabled = false;
                    groupBox1.Enabled = true;
                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = true;
                    btnReset.Enabled = false;
                    //btnPrintTaxInv.Enabled = true;
                    groupBox1.Enabled = false;
                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";
                        //btnPrintTaxInv.Enabled = true;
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
                    //btnView.Enabled = false;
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
                    //btnPrintTaxInv.Enabled = false;
                    groupBox1.Enabled = false;
                    break;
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
            clsBOM objBOM = new clsBOM();
            //unfreeze_controls(true);
            new_flag = true;

            ClearFields();
            //LoadDefaults();
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            //General.Get_New_Id("AssebmlyDef", "Id");

            //int ID = objBOM.add_rec_to_Tabl_AutoCITS();
            //txtId.Text = ID.ToString();
            //txtSTNno.Text = ID.ToString();

        }

        private void dGridDetails_Click(object sender, EventArgs e)
        {
            if (dGridDetails.RowCount == 0)
                btnAddRecord_Click(sender, e);
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            clsBOM objBOM = new clsBOM();
            if (cmbAssembly.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select Assembly...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbAssembly.Focus();
            }
            else
            {
                if (CheckblankRow() == false)
                {
                    DataRow dRow;
                    dRow = BOMGridDetails.NewRow();

                    //dRow["POId"] = txtPOId.Text.Trim();
                    //dRow["ItemID"] = 0;
                    //dRow["Qty"] = 0;
                    //dRow["UOM"] = "";
                    //dRow["Rate"] = 0;

                    //dRow["Discount"] = 0;
                    //dRow["QuoteId"] = 0;
                    //dRow["ItmCancl"] = false;

                    BOMGridDetails.Rows.Add(dRow);
                    dGridDetails.DataSource = BOMGridDetails;
                    //objBOM.Laod_GridDetails(ItemCode);
                    dGridAddSlno();
                }
            }
        }

        public bool CheckblankRow()
        {
            bool res = false;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["ItemId"].Value.ToString() == "0" ||  tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["UtilQty"].Value=="")
                {
                    res = true;
                }
            }
            return res;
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
            clsBOM objBOM = new clsBOM();
            int tItemId = 0;
            string tItemCode;
            if (e.ColumnIndex == dGridDetails.Columns["ItemCode"].Index && e.RowIndex >= 0)
            {
                tItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value);
                tItemCode = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();
                DataTable table = new DataTable();
                table = objBOM.LoadDescriptionDetls(tItemId);
                if (table.Rows.Count > 0)
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                }
            }
        }

        private void funSave()
        {
            clsBOM objBOM = new clsBOM();
            clsVBOM objVBOM = new clsVBOM();
            try
            {
                if (isvalid() == true)
                {
                    //objVBOM.CreatedBy = Variabl.gUserId;
                    DialogResult res;
                    if (btnAdd.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        int tAssemblyId = General.Retrieve_Id("Select ItemId from Item where ItemCode = '" + cmbAssembly.Text + "'");
                        objVBOM.ItemId = tAssemblyId;
                        objVBOM.CustId = Convert.ToInt32(cmbCustomer.SelectedValue);
                        getGvDetailsIntoTable(tAssemblyId, objVBOM.CustId);
                        objBOM.SaveGridBOM(tAssemblyId, BOMGridDetails);
                        MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        ClearFields();
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                    }
                    //else
                    //     MessageBox.Show(Form.ActiveForm, "Information not Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
            }
            catch(Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void getGvDetailsIntoTable(int tItemId, int tCustId)
        {
            clsBOM objBOM = new clsBOM();
            
            try
            {
                int x = dGridDetails.Rows.Count;
                for (int i = 0; i < x; i++)
                {
                    BOMGridDetails.Rows[i]["AssmblyID"] = tItemId;
                    BOMGridDetails.Rows[i]["CustId"] = tCustId;
                    BOMGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    BOMGridDetails.Rows[i]["itemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    BOMGridDetails.Rows[i]["UtilQty"] = dGridDetails.Rows[i].Cells["UtilQty"].Value;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private bool isvalid()
        {
            if (cmbAssembly.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Select a Assembly Name.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbAssembly.Focus();
                return false;
            }
            return true; 
        }

        private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                int iColumn = dGridDetails.CurrentCell.ColumnIndex;
                int iRow = dGridDetails.CurrentCell.RowIndex;
                int iRowCount = dGridDetails.Rows.Count;
                if (iColumn == dGridDetails.Columns["UtilQty"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value) != 0)
                {
                    btnAddRecord_Click(sender, e);
                    if (dGridDetails.Rows.Count == iRowCount + 1)
                        dGridDetails.CurrentCell = dGridDetails["ItemCode", iRow + 1];
                }
            }
        }

        private void cmbAssembly_SelectionChangeCommitted(object sender, EventArgs e)
        {
            get_details_AssmblyId_from_DB();
        }

        private void get_details_AssmblyId_from_DB()
        {
            DataTable Table = new DataTable();
            Table = General.Get_DBRec_Details("select * from AssemblyDef where AssmblyId = (select ItemId from Item where ItemCode = '" + cmbAssembly.Text + "' )");
            Variabl.gAssemby = cmbAssembly.Text;
            while (dGridDetails.RowCount > 0)
            {
                dGridDetails.Rows.RemoveAt(0);
            }
            int x = Table.Rows.Count;
            if (Table.Rows.Count > 0)
            {
                for (int i = 0; i < x; i++)
                {
                    btnAddRecord_Click1();
                    int rows = dGridDetails.Rows.Count - 1;
                    dGridDetails.Rows[rows].Cells["SlNo"].Value = Table.Rows[i]["SlNo"].ToString();
                    dGridDetails.Rows[rows].Cells["ItemCode"].Value = General.Retrieve_Name("select ItemCode from Item where ItemId = " + Table.Rows[i]["itemId"].ToString() + "");
                    dGridDetails.Rows[rows].Cells["ItemName"].Value = General.Retrieve_Name("select ItemName from Item where ItemId = " + Table.Rows[i]["itemId"].ToString() + "");
                    dGridDetails.Rows[rows].Cells["UOM"].Value = General.Retrieve_Name("select MeasureUnit from Item where ItemId = " + Table.Rows[i]["itemId"].ToString() + "");
                    dGridDetails.Rows[rows].Cells["UtilQty"].Value = Table.Rows[i]["UtilQty"].ToString();

                }
            }
        }


        private void btnAddRecord_Click1()
        {
            clsBOM objBOM = new clsBOM();
                if (cmbAssembly.Text == "")
                {
                    MessageBox.Show(Form.ActiveForm, "Please select Assembly...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    cmbAssembly.Focus();
                }
                else
                {
                    if (CheckblankRow() == false)
                    {
                        DataRow dRow;
                        dRow = BOMGridDetails.NewRow();

                        BOMGridDetails.Rows.Add(dRow);
                        dGridDetails.DataSource = BOMGridDetails;
                        //objBOM.Laod_GridDetails(ItemCode);
                        dGridAddSlno();
                    }
                }
        }

        private void dGridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            Variabl.gFormAsPopUp = false;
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
                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (res == DialogResult.Yes)
                {
                    clsBOM objBOM = new clsBOM();
                    if (objBOM.DeleteAssembly(Convert.ToInt32(cmbAssembly.SelectedValue),Convert.ToInt32( cmbCustomer.SelectedValue)) == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        funClear();
                        btnAdd.Enabled = true;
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

        private void btnEdit_Click(object sender, EventArgs e)
        {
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

        private void funClear()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));
            ClearFields();
        }

        private void funUpdate()
        {
            funSave();
            //try
            //{
            //    clsBOM objBOM = new clsBOM();
            //    clsVBOM objVBOM = new clsVBOM();
            //    int tItemId = General.Retrieve_Id("Select ItemId from Item where ItemCode = '" + cmbAssembly.Text + "'");
            //    objVBOM.ItemId = tItemId;

            //    getGvDetailsIntoTable1(tItemId);
            //    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

            //    if (res == DialogResult.Yes)
            //    {
            //        objBOM.SaveGridMaster(tItemId, BOMGridDetails);
            //        MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //        SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));
            //        ClearFields();
            //    }
            //    else
            //    {
            //        MessageBox.Show(Form.ActiveForm, "Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    }
            //}
            //catch (Exception ee)
            //{
            //    MessageBox.Show(ee.Message);
            //}
        }


        public void getGvDetailsIntoTable1(int tItemId)
        {
            clsBOM objBOM = new clsBOM();

            try
            {
                int x = dGridDetails.Rows.Count;
                for (int i = 0; i < x; i++)
                {
                    BOMGridDetails.Rows[i]["AssmblyID"] = tItemId;
                    BOMGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    BOMGridDetails.Rows[i]["itemId"] = General.Retrieve_Id("select ItemId from Item where ItemCode = '" + dGridDetails.Rows[i].Cells["ItemCode"].Value + "' ");
                    BOMGridDetails.Rows[i]["UtilQty"] = dGridDetails.Rows[i].Cells["UtilQty"].Value;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        

        

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            lstItemCode.Visible = false;
            if (txtQty.Text == "" | txtQty.Text == "0")
            {
                MessageBox.Show(Form.ActiveForm, "Please enter Utility Qty!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtQty.Focus();
                return;
            }
            if (txtItemCode.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please enter Item Code!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtItemCode.Focus();
                return;
            }

            DataRow dRow;
            dRow = BOMGridDetails.NewRow();
            //dRow["Id"] = txtId.Text;
            dRow["ItemId"] = General.Retrieve_Id("Select ItemId from Item Where ItemCode='" + txtItemCode.Text + "'");
            dRow["ItemCode"] = txtItemCode.Text;
            dRow["ItemName"] = txtItemName.Text;
            dRow["UOM"] = txtUOM.Text;
            dRow["UtilQty"] = txtQty.Text;

            BOMGridDetails.Rows.Add(dRow);
            dGridDetails.DataSource = BOMGridDetails;
            dGridAddSlno();

            ClearValues();


            //btnTotVal.Focus();
            txtItemCode.Focus();

        }

        private void ClearValues()
        {
            txtItemCode.Text = "";
            txtItemName.Text = "";
            txtUOM.Text = "";
            txtQty.Text="";
        }

        private void txtItemCode_Enter(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbCustomer.SelectedValue) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Customer!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCustomer.Focus();
                return;
            }
            Load_Items_List();
            lstItemCode.Visible = true;
        }

        private void txtItemCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Escape || e.KeyCode == Keys.Tab)
            {
                General.GetTextFromList(lstItemCode, txtItemCode);
                General.SetListText(lstItemCode, txtItemCode);
                txtItemName.Text = General.Retrieve_Name("Select ItemName from Item where ItemCode='" + lstItemCode.Text + "'");
                txtUOM.Text = General.Retrieve_Name("Select MeasureUnit from Item where ItemCode='" + lstItemCode.Text + "'");
                lstItemCode.Visible = false;
                txtQty.Focus();
            }
            else if (e.KeyCode == Keys.Down)
            {
                lstItemCode.Focus();
            }
        }

        private void txtItemCode_Leave(object sender, EventArgs e)
        {
            //txtItemCode.Text = lstItemCode.Text;
            //lstItemCode.Visible = false;
        }

        private void txtItemCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            //General.GetTextFromList(lstItemCode, txtItemCode);
            //General.SetListText(lstItemCode, txtItemCode);
            if (e.KeyChar == 13)
            {
                txtQty.Focus();
                lstItemCode.Visible = false;
            }
        }

        private void txtItemCode_TextChanged(object sender, EventArgs e)
        {
                   General.GetTextFromList(lstItemCode, txtItemCode);
            lstItemCode.Visible = true;
        }

        private void lstItemCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtItemCode.Text = lstItemCode.Text;
                lstItemCode.Visible = false;
            }
        }

        private void lstItemCode_Leave(object sender, EventArgs e)
        {
            txtItemCode.Text = lstItemCode.Text;
            lstItemCode.Visible = false;
        }

        private void lstItemCode_KeyPress(object sender, KeyPressEventArgs e)
        {

            lstItemCode.Refresh();
            General.SetListText(lstItemCode, txtItemCode);
            txtItemName.Text = General.Retrieve_Name("Select ItemName from Item where ItemCode='" + lstItemCode.Text + "'");
            txtUOM.Text = General.Retrieve_Name("Select MeasureUnit from Item where ItemCode='" + lstItemCode.Text + "'");
            txtQty.Focus();
        }

        private void lstItemCode_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            lstItemCode.Refresh();
            General.SetListText(lstItemCode, txtItemCode);
            txtItemName.Text = General.Retrieve_Name("Select ItemName from Item where ItemCode='" + lstItemCode.Text + "'");
            txtUOM.Text = General.Retrieve_Name("Select MeasureUnit from Item where ItemCode='" + lstItemCode.Text + "'");
            txtQty.Focus();
        }

        private void Load_Items_List()
        {
            int CustId = Convert.ToInt32(cmbCustomer.SelectedValue);
            if (rdbAssembly.Checked == true)
            {
                //General.Load_List(lstItemCode,"select * from Item,ItemSub,Category Where ItemSub.NameId =15 and category.CategoryName like '%Assembly%'");
                General.Load_List(lstItemCode,"Select * from Item Where ItemId in (Select ItemId from ItemSub Where NameId =" + CustId + ") and CategoryCode in (Select CategoryCode from Category Where CategoryName like '%Assembly%')");
            }
            else if (rdbCustomerPart.Checked == true)
            {
                General.Load_List(lstItemCode, "Select * from Item Where ItemId in (Select ItemId from ItemSub Where NameId =" + CustId + ") and CategoryCode Not in (Select CategoryCode from Category Where CategoryName like '%Assembly%')");
            }
            else if (rdbStandardPart.Checked == true)
            {
                General.Load_List(lstItemCode, "Select * from Item Where ItemId Not in (Select ItemId from ItemSub) and CategoryCode Not in (Select CategoryCode from Category Where CategoryName like '%Assembly%')");
            }
        }

        private void txtQty_Enter(object sender, EventArgs e)
        {
            lstItemCode.Visible = false;
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
        }

        private void ViewFunction()
        {
            try
            {
                clsBOM objBOM = new clsBOM();
                clsVBOM objVBOM = new clsVBOM();
                new_flag = false;
                if (objBOM.CountAssemblyDetails() == true)
                {
                    Variabl.gViewForm = "frmBOM";
                    FrmView cfFrmView = new FrmView();
                    cfFrmView.StartPosition = FormStartPosition.CenterParent;
                    cfFrmView.ShowDialog(this);
                    if (Variabl.gIdSelection == true)
                    {
                        //txtEnquiryId.Text = Variabl.gViewValue;
                        BOMGridDetails = objBOM.GetAssemblyDetails(cmbAssembly.SelectedValue.ToString(), cmbCustomer.SelectedValue.ToString());
                        cmbCustomer.SelectedValue = objVBOM.CustId;
                        cmbAssembly.SelectedValue = objVBOM.AssmblyID;

                        dGridDetails.DataSource = BOMGridDetails;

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

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13 & txtQty.Text!="0" & txtQty.Text!="")
            {
                btnAddRow_Click(sender,e);
            }
        }

        private void cmbCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbCustomer.SelectedValue) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Customer!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCustomer.Focus();
                return;
            }
            else
            {
                General.Load_Combo(cmbAssembly, "Select ItemId,ItemCode from Item where CustId = " + cmbCustomer.SelectedValue  + 
                    " and CategoryCode in (Select CategoryCode from Category Where CategoryName like '%Assembly%') ");
            }
            //General.Load_Combo(cmbAssembly, "Select * from Item Where ItemId in (Select ItemId from ItemSub Where NameId = " + cmbCustomer.SelectedValue.ToString() + 
            //    ") and CategoryCode in (Select CategoryCode from Category Where CategoryName like '%Assembly%') Order by ItemCode");

            //General.Load_Combo(cmbAssembly, "Select ItemId,ItemCode from Item Where ItemId in (Select ItemId from ItemSub Where NameId = " + cmbCustomer.SelectedValue.ToString() +
            //    ") and CategoryCode in (Select CategoryCode from Category Where CategoryName like '%Assembly%') Order by ItemCode");

        }

        private void cmbAssembly_Enter(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbCustomer.SelectedValue) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Customer!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCustomer.Focus();
                return;
            }
        }

        private void dGridDetails_Enter(object sender, EventArgs e)
        {
            lstItemCode.Visible = false;
        }

        private void txtItemCode_TextChanged_1(object sender, EventArgs e)
        {
            General.GetTextFromList(lstItemCode, txtItemCode);
            lstItemCode.Visible = true;
        }

        private void cmbCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            chklstBOMItems.Enabled = true;
            General.Load_CheckList(chklstBOMItems, "select ItemId,ItemCode from item where CategoryCode = " + cmbCategory.SelectedValue + " and Active=0");
        }

        private void btnAddToTable_Click(object sender, EventArgs e)
        {
            DataTable dGridTable = (DataTable)dGridDetails.DataSource;
            foreach (object items in chklstBOMItems.CheckedItems)
            {
                DataRowView row = items as DataRowView;
                DataRow dRow;
                dRow = dGridTable.NewRow();

                dRow["SlNo"] = Convert.ToInt32(dGridTable.Rows.Count+1);
                //dRow["Id"] = txtId.Text;
                dRow["ItemId"] = Convert.ToInt32(row["ItemId"]);
                dRow["ItemCode"] = row["ItemCode"];
                dRow["ItemName"] = General.Retrieve_Name("Select ItemName from Item Where ItemId=" + Convert.ToInt32(row["ItemId"]));
                dRow["UOM"] = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId=" + Convert.ToInt32(row["ItemId"]));
                dRow["UtilQty"] = "0";

                dGridTable.Rows.Add(dRow);
                dGridDetails.DataSource = dGridTable;
            }
        }
    }
}
