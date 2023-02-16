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
    public partial class FrmPurchaseIndentGridQty : Form
    {
        DataTable AssigndGridDetails = new DataTable();
        public FrmPurchaseIndentGridQty()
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
                    break;
            }
        }

        private void FrmAssignTo_Load(object sender, EventArgs e)
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad));
            ClearFields();
            LoadDefaults();
        }

        public void ClearFields()
        {
            try
            {
                //clsItemAssign objItemAssign = new clsItemAssign();
                //AssigndGridDetails = objItemAssign.ClearAssignToGrid();
                //dGridDetails.AutoGenerateColumns = false;
                //dGridDetails.DataSource = AssigndGridDetails; 

                AssigndGridDetails = General.Get_DBRec_Details("Select * from Bill_Of_Fixture_Elements where ItemId=0");
                DataColumnCollection columns = AssigndGridDetails.Columns;
                if (columns.Contains("ElementNo") == false)
                {
                    AssigndGridDetails.Columns.Add("ElementNo");
                    AssigndGridDetails.Columns.Add("ElementName");
                    AssigndGridDetails.Columns.Add("Status");
                    AssigndGridDetails.Columns.Add("Type");
                    AssigndGridDetails.Columns.Add("RackNo");
                    AssigndGridDetails.Columns.Add("SubLocation");
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            int CategoryCode=General.Retrieve_Id("Select CategoryCode from Category Where CategoryName like '%Fixture Element%'");
            General.Load_Combo(cmbItemCode, "Select ItemId,ItemCode from Item Where CategoryCode=" + CategoryCode);

            if (General.Chk_Rec_Exist("Select * from Bill_Of_Fixture_Elements Where RefFixtureId=" + Variabl.RefFixtureId) == true)
            {
                General.Get_DBRec_BindGrid(dGridDetails, "Select BOF.ItemId,BOF.RefFixtureId,BOF.Qty,BOF.OPNo,BOF.Remarks,I.ItemCode As ElementNo,I.ItemName As ElementName,I.RackNo, FED.SubLocation," + 
                    "FET.Description as Type, FES.Description as Status from " + 
                    "Bill_Of_Fixture_Elements BOF,Fixture_Element_Details FED,Fixture_Element_Type FET,Fixture_Element_Status FES,Item I" +
                    " Where BOF.RefFixtureId=" + Variabl.RefFixtureId + " and BOF.ItemId=FED.ItemId and FET.Id=FED.FixtureElementTypeId and FES.Id=FED.FixtureElementStatusId and I.ItemId=BOF.ItemId");

                btnAdd.Text = "&Edit";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Add" | btnAdd.Text == "&Edit")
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
                        if (General.Chk_Rec_Exist("Select * from Bill_Of_Fixture_Elements Where RefFixtureId=" + Variabl.RefFixtureId) == true)
                        {
                            General.Insert_Update_Delete("Delete from Bill_Of_Fixture_Elements Where RefFixtureId=" + Variabl.RefFixtureId);
                        }
                        for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                        {
                            General.Insert_Update_Delete("INSERT INTO Bill_Of_Fixture_Elements (RefFixtureId,ItemId,Qty,OPNo,Remarks) VALUES (" +
                                Variabl.RefFixtureId + "," + dGridDetails.Rows[i].Cells["ItemId"].Value + "," + dGridDetails.Rows[i].Cells["Qty"].Value +
                                "," + dGridDetails.Rows[i].Cells["OPNo"].Value + ",'" + dGridDetails.Rows[i].Cells["Remarks"].Value + "')");

                            
                        }
                        MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eSave));
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        public void ClearValues()
        {
            cmbItemCode.SelectedIndex = -1;
            txtOPNo.Text = "";
            txtQty.Text = "";
            txtRemarks.Text = "";
        }

        public bool PageValid()
        {
            if (dGridDetails.Rows.Count <= 0)
            {
                MessageBox.Show(Form.ActiveForm, "Add items to Bill of Fixture Elements!", "", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            //if (CheckNoDrumsGrid() == false)
            //{
            //    return false;
            //}
            //else if (CheckDupGridRow() == false)
            //{
            //    return false;
            //}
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

        


        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbItemCode.SelectedValue) <= 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Item! ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
            else if(General.Val(txtQty.Text)==0)
            {
                MessageBox.Show(Form.ActiveForm, "Please enter Qty! ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }

            if (dGridDetails.Rows.Count > 0)
                AssigndGridDetails = (DataTable)dGridDetails.DataSource;

            DataRow dRow;
            dRow = AssigndGridDetails.NewRow();

            dRow["ItemId"] = cmbItemCode.SelectedValue;
            dRow["ElementNo"] = General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + cmbItemCode.SelectedValue);
            dRow["ElementName"] = General.Retrieve_Name("Select ItemName from Item Where ItemId=" + cmbItemCode.SelectedValue);
            dRow["RackNo"] = General.Retrieve_Name("Select RackNo from Item Where ItemId=" + cmbItemCode.SelectedValue);
            dRow["SubLocation"] = General.Retrieve_Name("Select SubLocation from fixture_element_details Where ItemId=" + cmbItemCode.SelectedValue);
            dRow["RefFixtureId"] = Variabl.RefFixtureId;
            dRow["Type"] = General.Retrieve_Name("Select FET.Description from fixture_element_details FED,fixture_element_type FET Where FET.Id=FED.FixtureElementTypeId and FED.ItemId=" + cmbItemCode.SelectedValue);
            dRow["Status"] = General.Retrieve_Name("Select FET.Description from fixture_element_details FED,fixture_element_status FET Where FET.Id=FED.FixtureElementStatusId and FED.ItemId=" + cmbItemCode.SelectedValue);
            dRow["Qty"] = Convert.ToInt32(txtQty.Text);
            dRow["OPNo"] = Convert.ToInt32(txtOPNo.Text);
            dRow["Remarks"] = txtRemarks.Text;

            //if (AssigndGridDetails.Rows.Count > 0)
            //    AssigndGridDetails.Rows.InsertAt(dRow, AssigndGridDetails.Rows.Count);
            //else
                AssigndGridDetails.Rows.Add(dRow);

            dGridDetails.DataSource = AssigndGridDetails;

            dGridAddSlno();
            ClearValues();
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

            
        }
       
        private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            //if (e.Control is DataGridViewComboBoxEditingControl)
            //{
            //    ((ComboBox)e.Control).DropDownStyle = ComboBoxStyle.DropDown;
               
            //    ((ComboBox)e.Control).AutoCompleteSource = AutoCompleteSource.ListItems;
            //    ((ComboBox)e.Control).AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            //} 
        }

                
        private void btnQuit_Click(object sender, EventArgs e)
        {
             General.CloseForm(this);
        }

        private void dGridDetails_Click(object sender, EventArgs e)
        {
            //if (dGridDetails.RowCount == 0)
            //    btnAddRecord_Click(sender, e);
        }

       
    }
}
