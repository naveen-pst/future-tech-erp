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
    public partial class FrmItemMoreDetails : Form
    {
        DataTable AssigndGridDetails = new DataTable();
        public FrmItemMoreDetails()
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

        private void FrmItemMoreDetails_Load(object sender, EventArgs e)
        {
            txtItemId.Text = Variabl.gItemIdForMoreDetails.ToString();
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad));
            ClearFields();
            LoadDefaults();
            DataTable HeadingsTbl = General.Get_DBRec_Details("Select * from Item_More_Details_Headings Order by Heading");
            for(int i=0; i<= HeadingsTbl.Rows.Count-1; i++)
            {

                DataRow dRow;
                dRow = AssigndGridDetails.NewRow();

                dRow["ItemId"] = txtItemId.Text;
                dRow["Label"] = HeadingsTbl.Rows[i]["Heading"].ToString(); 
                dRow["Value"] = General.Retrieve_Name("Select Value from Item_More_Details Where ItemId =" + txtItemId.Text + " and Label='" + HeadingsTbl.Rows[i]["Heading"].ToString() + "'" );
                dRow["Revision"] = General.Retrieve_Name("Select Revision from Item_More_Details Where ItemId =" + txtItemId.Text + " and Label='" + HeadingsTbl.Rows[i]["Heading"].ToString() + "'");

                AssigndGridDetails.Rows.Add(dRow);
                dGridDetails.DataSource = AssigndGridDetails;

                dGridAddSlno();
                
            }
            //if (General.Chk_Rec_Exist("Select * from Item_More_Details Where ItemId =" + txtItemId.Text)==true)
            //{
            //    General.Get_DBRec_BindGrid(dGridDetails, "Select * from Item_More_Details Where ItemId =" + txtItemId.Text);
            //    dGridAddSlno();
            //}
        }

        public void ClearFields()
        {
            try
            {
                //clsItemAssign objItemAssign = new clsItemAssign();
                AssigndGridDetails = General.Get_DBRec_Details("Select * from Item_More_Details Where ItemId=0");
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

                    //clsItemAssign objItemAssign = new clsItemAssign();

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (General.Chk_Rec_Exist("Select * from Item_More_Details Where ItemId=" + txtItemId.Text) == true)
                            General.Insert_Update_Delete("Delete from Item_More_Details Where ItemId=" + txtItemId.Text);
                        string tQuery = "";
                        for (int i=0; i <= dGridDetails.Rows.Count - 1; i++)
                        {
                            if(General.Chk_Rec_Exist("Select * from item_more_Details_headings Where Heading='" + dGridDetails.Rows[i].Cells["Label"].Value.ToString() + "'")==false)
                            {
                                tQuery = "INSERT INTO Item_More_Details_Headings (Heading) VALUES " +
                                         "('" + dGridDetails.Rows[i].Cells["Label"].Value + "')";

                                General.Execute_Query(tQuery);
                            }
                            if (dGridDetails.Rows[i].Cells["Label"].Value.ToString() != "")
                            {
                                tQuery = "INSERT INTO Item_More_Details (ItemId,SlNo,Label,Value,Revision) VALUES " +
                                         "(" + dGridDetails.Rows[i].Cells["ItemId"].Value + "," + dGridDetails.Rows[i].Cells["SlNo"].Value + ",'" +
                                         dGridDetails.Rows[i].Cells["Label"].Value + "','" + dGridDetails.Rows[i].Cells["Value"].Value +
                                         "','" + dGridDetails.Rows[i].Cells["Revision"].Value + "')";

                                General.Execute_Query(tQuery);
                            }
                        }
                        MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eSave));
                        this.Close();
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
                    AssigndGridDetails.Rows[i]["ItemId"] = txtItemId.Text.Trim();
                    AssigndGridDetails.Rows[i]["Label"] = dGridDetails.Rows[i].Cells["Label"].Value;
                    AssigndGridDetails.Rows[i]["Value"] = dGridDetails.Rows[i].Cells["Value"].Value;
                    AssigndGridDetails.Rows[i]["Revision"] = dGridDetails.Rows[i].Cells["Revision"].Value;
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
            //else if (CheckNoDrumsGrid() == false)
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
                if (AssigndGridDetails.Rows[i]["Label"] == dGridDetails.Rows[i].Cells["Label"].Value)
                {
                    MessageBox.Show(Form.ActiveForm, "Label can't be added more than once.", "", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    res = false;
                    break;
                }
               
            }
            return res;
        }

        

        
       

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            if (dGridDetails.Rows.Count > 0)
                AssigndGridDetails = General.Grid_to_Table(dGridDetails);
            DataRow dRow;
            dRow = AssigndGridDetails.NewRow();

            dRow["ItemId"] = txtItemId.Text;
            dRow["Label"] = txtLabel.Text;
            dRow["Value"] = txtValue.Text;
            dRow["Revision"] = txtRevision.Text;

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
                if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Value"].Value.ToString() != "")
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
