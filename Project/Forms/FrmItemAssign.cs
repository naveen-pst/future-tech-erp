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
    public partial class FrmItemAssign : Form
    {
        DataTable AssigndGridDetails = new DataTable();
        public FrmItemAssign()
        {
            InitializeComponent();
        }

        private enum Enum_SetFormState
        {
           
            eAdd = 1,
            eSave = 2,
            eEdit = 3,
            eUpdate = 4,
            eDelete = 5,           
            eBrows = 7,
            eLoad = 8
        }

        public void SetFormState(int eFlag)
        {
            switch (eFlag)
            {
               
                case 1: //Add
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Save";                  
                    grpCustomer.Enabled = true;                   
                    break;

                case 2: //Save
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";                   
                    grpCustomer.Enabled = false;                  
                    break;

                case 3: //Edit
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";                    
                    grpCustomer.Enabled = true;                   
                    break;

                case 4: //Update
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";                
                    grpCustomer.Enabled = false;                   
                    break;

                case 5: //Delete
                    break;               

                case 7: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";                 
                    grpCustomer.Enabled = false;
                   
                    break;

                case 8: //load
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";
                    grpCustomer.Enabled = false;
                    rdCustomer.Checked = true;
                    break;
            }
        }

        private void FrmAssignTo_Load(object sender, EventArgs e)
        {
            txtItemId.Text = Variabl.gItemId;
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad));
            dGridDetails.Columns["SupplierName"].Visible = false;
            dGridDetails.Columns["VendorName"].Visible = false;
            ClearFields();
            LoadDefaults();
            LoadCustomer();
        }

        public void ClearFields()
        {
            try
            {
                clsItemAssign objItemAssign = new clsItemAssign();
                AssigndGridDetails = objItemAssign.ClearAssignToGrid();
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = AssigndGridDetails; 
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            clsItemAssign objItemAssign = new clsItemAssign();
            if (rdCustomer.Checked == true)
            {
                objItemAssign.LoadAssignToDefaults(CustomerName, "Customer");
            }
            else if (rdSupplier.Checked == true)
            {
                objItemAssign.LoadAssignToDefaults(SupplierName, "Supplier");
            }
            else if (rdVendor.Checked == true)
            {
                objItemAssign.LoadAssignToDefaults(VendorName, "Vendor");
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
            LoadDefaults();
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd));
           
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    string Ref = "";
                    string CompRef = "";

                    clsItemAssign objItemAssign = new clsItemAssign();

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        getGvDetailsIntoTable();

                        if (rdCustomer.Checked == true)
                        {
                          
            //                 If cmdSave.Caption = "&Save" Then
            //    Ref = clsobj.Retrieve_Id("Select CustRef From Customer where CustName='" & Replace(Trim(msflex(1).TextMatrix(i, 1)), "'", "''") & "'")
            //    CompRef = clsobj.Retrieve_Name("Select CompRefCode from ItemSub Where NameId=" & .Fields("NameId") & " And ClassId=1 order by ItemId desc")
            //    If CompRef <> "" Then
            //        CompRefCode = Right(CompRef, 4)
            //        CompRefCode = Ref & "." & Format(Val(CompRefCode) + 1, "0000")
            //    Else
            //        CompRefCode = Ref & ".0001"
            //    End If
            //    .Fields("CompRefCode") = CompRefCode ''CustCode & "." & CompRef
            //Else
            //    .Fields("CompRefCode") = msflex(1).TextMatrix(i, 3)
            //End If
            
                            objItemAssign.SaveGridAssignTo(AssigndGridDetails, "Customer");
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave));
                        }
                        if (rdSupplier.Checked == true)
                        {
                            objItemAssign.SaveGridAssignTo(AssigndGridDetails, "Supplier");
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave));
                        }
                        if (rdVendor.Checked == true)
                        {
                            objItemAssign.SaveGridAssignTo(AssigndGridDetails, "Vendor");
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave));
                        }
                    }
                }
            }
            catch (Exception ee)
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
                    AssigndGridDetails.Rows[i]["Id"] = dGridDetails.Rows[i].Cells["Id"].Value;
                    AssigndGridDetails.Rows[i]["ItemId"] = txtItemId.Text.Trim();
                    AssigndGridDetails.Rows[i]["NameId"] = dGridDetails.Rows[i].Cells["NameId"].Value;
                    AssigndGridDetails.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                    AssigndGridDetails.Rows[i]["CompRefCode"] = dGridDetails.Rows[i].Cells["CompRefCode"].Value;
                    AssigndGridDetails.Rows[i]["DataBase"] = dGridDetails.Rows[i].Cells["DataBase"].Value;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool PageValid()
        {
            if (txtItemId.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Item Id should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtItemId.Focus();
                return false;
            }
            else if (CheckNoDrumsGrid() == false)
            {
                return false;
            }
            else if (CheckDupGridRow() == false)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private bool CheckNoDrumsGrid()
        {
            bool res = true;
           
            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["ItemId"].Value != null)
                {
                    if (tGVRow.Cells["NameId"].Value == null || tGVRow.Cells["NameId"].Value.ToString() == "")
                    {
                        res = false;
                    }
                }
            }
            if (res == false)
            {
                MessageBox.Show(Form.ActiveForm, "Select Category.", "", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                
                return false;
            }
            else
            {
                return true;
            }
        }

        public bool CheckDupGridRow()
        {
            bool res = true;

            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                if (AssigndGridDetails.Rows[i]["NameId"] == dGridDetails.Rows[i].Cells["NameId"].Value)
                {
                    MessageBox.Show(Form.ActiveForm, "Customer can't be added more than once.", "", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    res = false;
                    break;
                }
               
            }
            return res;
        }

        private void rdCustomer_CheckedChanged(object sender, EventArgs e)
        {
            LoadCustomer();
        }

        public void LoadCustomer()
        {
            ClearFields();
            LoadDefaults();
            dGridDetails.Columns["CustomerName"].Visible = true;
            dGridDetails.Columns["SupplierName"].Visible = false;
            dGridDetails.Columns["VendorName"].Visible = false;
            clsItemAssign objItemAssign = new clsItemAssign();
            AssigndGridDetails = objItemAssign.LoadAssignToCustomer(Variabl.gItemId);           

            dGridDetails.AutoGenerateColumns = false;
            dGridDetails.DataSource = AssigndGridDetails;

            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                string tNameId = dGridDetails.Rows[i].Cells["NameId"].Value.ToString();
                DataTable table = new DataTable();
                table = objItemAssign.LoadCustName(tNameId);

                if (table.Rows.Count > 0)
                {
                    dGridDetails.Rows[i].Cells["CustomerName"].Value = table.Rows[0]["CustName"].ToString();                   
                }
            }
            //objItemAssign.LoadAssignToCustomer(dGridDetails);
        }

        private void rdSupplier_CheckedChanged(object sender, EventArgs e)
        {
            LoadSupplier();
        }

        public void LoadSupplier()
        {
            ClearFields();
            LoadDefaults();
            dGridDetails.Columns["SupplierName"].Visible = true;
            dGridDetails.Columns["CustomerName"].Visible = false;
            dGridDetails.Columns["VendorName"].Visible = false;
            clsItemAssign objItemAssign = new clsItemAssign();
            AssigndGridDetails = objItemAssign.LoadAssignToSupplier(Variabl.gItemId);

            dGridDetails.AutoGenerateColumns = false;
            dGridDetails.DataSource = AssigndGridDetails;

            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                string tNameId = dGridDetails.Rows[i].Cells["NameId"].Value.ToString();
                DataTable table = new DataTable();
                table = objItemAssign.LoadSuppName(tNameId);

                if (table.Rows.Count > 0)
                {
                    dGridDetails.Rows[i].Cells["SupplierName"].Value = table.Rows[0]["SuppName"].ToString();
                }
            }

            //objItemAssign.LoadAssignToSupplier(dGridDetails);
        }

        private void rdVendor_CheckedChanged(object sender, EventArgs e)
        {
            LoadVendor();
        }

        public void LoadVendor()
        {
            ClearFields();
            LoadDefaults();
            dGridDetails.Columns["VendorName"].Visible = true;
            dGridDetails.Columns["CustomerName"].Visible = false;
            dGridDetails.Columns["SupplierName"].Visible = false;
            clsItemAssign objItemAssign = new clsItemAssign();
            AssigndGridDetails = objItemAssign.LoadAssignToVendor(Variabl.gItemId);

            dGridDetails.AutoGenerateColumns = false;
            dGridDetails.DataSource = AssigndGridDetails;

            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                string tNameId = dGridDetails.Rows[i].Cells["NameId"].Value.ToString();
                DataTable table = new DataTable();
                table = objItemAssign.LoadVendName(tNameId);

                if (table.Rows.Count > 0)
                {
                    dGridDetails.Rows[i].Cells["VendorName"].Value = table.Rows[0]["VendName"].ToString();
                }
            }

            //objItemAssign.LoadAssignToSubContractor(dGridDetails);
        }


        private void btnAddRecord_Click(object sender, EventArgs e)
        {

            DataRow dRow;
            dRow = AssigndGridDetails.NewRow();

            dRow["Id"] = 0;
            dRow["ItemId"] = Variabl.gItemId;
            dRow["NameId"] = 0;
            dRow["Rate"] = 0;
            dRow["CompRefCode"] = "";
            dRow["DataBase"] = "No";

            AssigndGridDetails.Rows.Add(dRow);
            dGridDetails.DataSource = AssigndGridDetails;

            dGridAddSlno();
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
            clsItemAssign objItemAssign = new clsItemAssign();
            string tName = "";

            if (rdCustomer.Checked == true)
            {
                if (e.ColumnIndex == dGridDetails.Columns["CustomerName"].Index)
                {
                    tName = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CustomerName"].Value.ToString();
                    DataTable table = new DataTable();
                    table = objItemAssign.LoadCusId(tName);
                    
                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["NameId"].Value = table.Rows[0]["CustId"].ToString();
                    }
                }
            }
            if (rdSupplier.Checked == true)
            {
                if (e.ColumnIndex == dGridDetails.Columns["SupplierName"].Index)
                {
                    tName = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SupplierName"].Value.ToString();
                    DataTable table = new DataTable();
                    table = objItemAssign.LoadSupId(tName);



                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["NameId"].Value = table.Rows[0]["SuppId"].ToString();

                    }
                }
            }
            if (rdVendor.Checked == true)
            {
                if (e.ColumnIndex == dGridDetails.Columns["VendorName"].Index)
                {
                    tName = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["VendorName"].Value.ToString();
                    DataTable table = new DataTable();
                    table = objItemAssign.LoadSubId(tName);



                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["NameId"].Value = table.Rows[0]["VendId"].ToString();

                    }
                }
            }
        }
       
        private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is DataGridViewComboBoxEditingControl)
            {
                ((ComboBox)e.Control).DropDownStyle = ComboBoxStyle.DropDown;
               
                ((ComboBox)e.Control).AutoCompleteSource = AutoCompleteSource.ListItems;
                ((ComboBox)e.Control).AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            } 
        }

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable tbl = new DataTable();
            if (e.KeyCode == Keys.Delete)
            {
                RemoveGVRow();              
            }
        }

        public void RemoveGVRow()
        {
            clsItemAssign objItemAssign = new clsItemAssign();

            try
            {
                if (dGridDetails.CurrentRow.Cells["DataBase"].Value.ToString() == "Yes")
                {
                    int tId = Convert.ToInt32(dGridDetails.CurrentRow.Cells["Id"].Value.ToString());

                    if (objItemAssign.DeleteGridViewAssignTo(tId) == true)
                    {
                        // MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    }


                    foreach (DataRow tRow in AssigndGridDetails.Rows)
                    {
                        if (tRow["Id"].ToString() == dGridDetails.CurrentRow.Cells["Id"].Value.ToString())
                        {
                            AssigndGridDetails.Rows.Remove(tRow);
                            dGridDetails.DataSource = AssigndGridDetails;
                            break;
                        }
                    }
                }

                if (dGridDetails.CurrentRow.Cells["DataBase"].Value.ToString() == "No")
                {
                    foreach (DataRow tRow in AssigndGridDetails.Rows)
                    {
                        if (tRow["ItemId"].ToString() == dGridDetails.CurrentRow.Cells["ItemId"].Value.ToString() && tRow["Rate"].ToString() == dGridDetails.CurrentRow.Cells["Rate"].Value.ToString())
                        {
                            AssigndGridDetails.Rows.Remove(tRow);
                            dGridDetails.DataSource = AssigndGridDetails;
                            break;
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
             General.CloseForm(this);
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
                //if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["Rate"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["NameId"].Value) != 0 && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value) != 0)
                if (Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["NameId"].Value) != 0)
                {
                    btnAddRecord_Click(sender, e);
                }
            }
        }

        private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            dGridDetails.CurrentCell.Style.BackColor = Color.SkyBlue;
        }

        private void dGridDetails_Click(object sender, DataGridViewCellEventArgs e)
        {

        }

  

       
    }
}
