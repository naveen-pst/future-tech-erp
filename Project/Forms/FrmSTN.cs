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
    public partial class FrmSTN : Form
    {
        bool redStock;
        bool new_flag;
        bool key_used;

        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;

        DataTable StoreAddGridDetails = new DataTable();

        public FrmSTN()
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

        private void FrmSTN_Load(object sender, EventArgs e)
        {
            new_flag = false;
            key_used = false;
            User_Value = General.Retrieve_Id("select mnuSTN from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmSTN'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," 
                + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            
            ClearFields();
            LoadDefaults();
        }

        public void LoadDefaults()
        {
            General.Load_Combo(cmbAddToStore, "select * from Stores order by StoreName");
            cmbAddToStore.SelectedValue = 4;  //Default Main store will be selected
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);

                StoreAddGridDetails = General.Clear_Grid("StoreAddSub", "Id");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = StoreAddGridDetails;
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
            if (txtSTNno.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the STN Number.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (txtSTNno.Enabled == true)
                    txtSTNno.Focus();
                return false;
            }
            else if (General.GridChk_Dupl_Item(dGridDetails, "ItemId") == false)
            {
                return false;
            }
            else if (Convert.ToInt32(cmbAddToStore.SelectedValue) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Store!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbAddToStore.Focus();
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
            //    if (General.Chk_Rec_Exist("select * from Item where ItemCode='" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "'") == false)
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
                else if (tGVRow.Cells["Qty"].Value.ToString() == null || tGVRow.Cells["Qty"].Value.ToString() == "" || tGVRow.Cells["Qty"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the Qty .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return false;
                }
                else if (General.Chk_Rec_Exist("select * from Item where ItemCode='" + tGVRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "'") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemName .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return false;
                }
                else if (General.Chk_Rec_Exist("select * from Item where ItemCode='" + tGVRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "' And ItemName='" + tGVRow.Cells["ItemName"].FormattedValue.ToString().Replace("'", "''") + "' ") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemCode .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return false;
                }
            }
            return true;
        }
        public bool check_For_Duplication()
        {

            if (new_flag == true)
            {
                if (General.Chk_Rec_Exist("select * from StoreAdd where TS=1 and STNno=" + Convert.ToInt32(txtSTNno.Text) + "") == true)
                    return true;
                else
                    if (General.Chk_Rec_Exist("select * from StoreAdd where TS=1 and STNno=" + (txtSTNno.Text) + " and Id <>" + Convert.ToInt32(txtId.Text) + "") == true)
                        return false;
                return true;
            }
            else
                return true;
        }


        private void funSave()
        {
            clsSTN objSTN = new clsSTN();
            clsVSTN objVSTN = new clsVSTN();
            try
            {
                if (btnEdit.Enabled == true)
                {
                    if (General.Chk_Rec_Exist("select * from StoreAddSub where qty<>balqty and id=" + Convert.ToInt32(txtId.Text)) == true)
                    {
                        unfreeze_controls(false);
                        MessageBox.Show(Form.ActiveForm, "You cannot Modify this Store Transfer Note , since some transactions has been made already...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        return;
                    }
                }
                if (isvalid() == true)
                {
                    if (check_For_Duplication() == false)
                    {
                        MessageBox.Show(Form.ActiveForm, "STN Number already exists...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        txtSTNno.Focus();
                        return;
                    }
                    objVSTN.Id = Convert.ToInt32(txtId.Text.Trim());
                    objVSTN.STNno = txtSTNno.Text.Trim();
                    objVSTN.STNdate = dtpSTNDate.Value;
                    objVSTN.PrepBy = txtPrepBy.Text.Trim();
                    objVSTN.RemAny = txtRemAny.Text.Trim();
                    objVSTN.StoreId = Convert.ToInt32(cmbAddToStore.SelectedValue);

                    objVSTN.CompanyId = Variabl.gCompanyId;
                    objVSTN.CreatedBy = Variabl.gUserId;
                    DialogResult res;
                    if (btnAdd.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        objVSTN.Id = Convert.ToInt32(txtId.Text.Trim());
                        txtId.Text = objVSTN.Id.ToString();

                        getGvDetailsIntoTable();
                        NoOfItems = StoreAddGridDetails.Rows.Count;

                        if (objSTN.SaveStoreAdd(objVSTN, NoOfItems, btnAdd) == true)
                        {
                            if (new_flag == false)   //'since NV may takes place in the changes the following code should not be disturbed  for modify status
                                Delete_Details_Id_from_DB();

                            objSTN.SaveGridStoreAdd(StoreAddGridDetails, txtId.Text.Trim());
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

        public void Delete_Details_Id_from_DB()
        {
            General.Insert_Update_Delete("Delete from StoreAddSub where Id=" + Convert.ToInt32(txtId.Text));
        }       

        public void getGvDetailsIntoTable()
        {
            clsStockIssue objStockIssue = new clsStockIssue();
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    StoreAddGridDetails.Rows[i]["Id"] = txtId.Text.Trim().ToString();
                    StoreAddGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    StoreAddGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    StoreAddGridDetails.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void funAdd()
        {
            clsSTN objSTN = new clsSTN();
            //unfreeze_controls(true);
            new_flag = true;

            ClearFields();
            LoadDefaults();

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));

           int ID = objSTN.add_rec_to_Tabl_AutoCITS();
           txtId.Text = ID.ToString();
           txtSTNno.Text = ID.ToString();

        }

        public void unfreeze_controls(bool TF)
        {
             txtSTNno.Enabled = TF;
             dtpSTNDate.Enabled = TF;
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            clsSTN objSTN = new clsSTN();

            if (txtSTNno.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select  a IssueNo from the List...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtSTNno.Focus();
            }
            else if (General.Chk_Rec_Exist("select * from StoreAddSub where qty<>balqty and id=" + Convert.ToInt32(txtId.Text)) == true)
            {
                unfreeze_controls(false);
                MessageBox.Show(Form.ActiveForm, "You cannot Modify this Store Transfer Note , since some transactions has been made already...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            }
            else
            {
                if (CheckblankRow() == false)
                {
                    DataRow dRow;
                    dRow = StoreAddGridDetails.NewRow();
                    dRow["Id"] = txtId.Text.Trim();
                    dRow["ItemID"] = 0;
                    dRow["Qty"] = 0;
                    StoreAddGridDetails.Rows.Add(dRow);
                    dGridDetails.DataSource = StoreAddGridDetails;
                    dGridAddSlno();
                }
                objSTN.Laod_GridDetails(ItemCode, ItemName, UOM);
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

        private void dGridDetails_Click(object sender, EventArgs e)
        {
            if (dGridDetails.RowCount == 0)
                btnAddRecord_Click(sender, e);
        }

        private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["UOM"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value) != 0)
                {
                    btnAddRecord_Click(sender, e);
                }
            }
        }

        private void CheckKey(object sender, KeyPressEventArgs e)
        {
            if (dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["ItemCode"])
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
            e.Control.KeyPress -= new KeyPressEventHandler(CheckKey);
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"])
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    e.Control.KeyPress += new KeyPressEventHandler(CheckKey);
                }
            }

            if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["ItemCode"].Index )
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
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
                clsSTN objSTN = new clsSTN();
                clsVSTN objVSTN = new clsVSTN();

                int tItemId = 0;
                string tItemCode;
                if (e.ColumnIndex == dGridDetails.Columns["ItemCode"].Index && e.RowIndex >= 0)
                {
                    tItemCode = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();
                    tItemId = General.Retrieve_Id("Select ItemId From Item where ItemCode='" + tItemCode.Replace("'", "''") + "'");

                    

                    DataTable table = new DataTable();
                    table = General.Get_DBRec_Details("select ItemId,ItemName,MeasureUnit from Item where ItemId= " + tItemId + "");
                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                    }                    
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;                  
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void dGridDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            dGridDetails.EditMode = DataGridViewEditMode.EditOnEnter;
            dGridDetails.EndEdit();
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"])
            {
                ClassValidation.validFloat_Gridview_Validating(e);
            }
            //dGridDetails.RefreshEdit();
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
                clsSTN objSTN = new clsSTN();
                clsVSTN objVSTN = new clsVSTN();

                if ((objSTN.CountDcInvoice()) == true)
                {
                    Variabl.gViewForm = "FrmSTN";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtId.Text = Variabl.gViewValue;

                        objVSTN = objSTN.GetStoreAdd(txtId.Text.Trim());
                        if (objVSTN.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVSTN.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVSTN.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVSTN.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVSTN.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVSTN.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        txtId.Text = objVSTN.Id.ToString();
                        txtSTNno.Text = objVSTN.STNno.ToString();
                        dtpSTNDate.Value = Convert.ToDateTime(objVSTN.STNdate);
                        txtPrepBy.Text = objVSTN.PrepBy;
                        txtRemAny.Text = objVSTN.RemAny;
                        cmbAddToStore.SelectedValue = objVSTN.StoreId;

                        objSTN.Laod_GridDetails(ItemCode, ItemName, UOM);

                        StoreAddGridDetails = objSTN.GetGridStoreAdd(txtId.Text.Trim());
                        dGridDetails.DataSource = StoreAddGridDetails;

                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                            DataTable table = new DataTable();
                            table = objSTN.LoadDrwCodeDescriptionDetls(tItemId);

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                                dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
                                dGridDetails.Rows[i].Cells["Qty"].Value = Convert.ToInt32(StoreAddGridDetails.Rows[i]["Qty"]);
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
            LoadDefaults();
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
                clsSTN objSTN = new clsSTN();
                if (General.Chk_Rec_Exist("SELECT * FROM StoreAddSub WHERE Id=" + Convert.ToInt32(txtId.Text) + " AND BalQty<>Qty ") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "You cannot Modify this Store Transfer Note , since some Material has been Issued Using this Record...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    return;
                }
                else
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    if (res == DialogResult.Yes)
                    {
                        Delete_Details_Id_from_DB(); //'delete the child records in dcInvSub                        
                        if (objSTN.DeleteStoreAdd(Convert.ToInt16(txtId.Text)) == true)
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
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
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
                rows = StoreAddGridDetails.Select("SlNo = '" + row + "'");
                foreach (DataRow r in rows)
                    StoreAddGridDetails.Rows.Remove(r);
            }
        }

    }
}
