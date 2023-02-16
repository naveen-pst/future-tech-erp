using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using Excel = Microsoft.Office.Interop.Excel;
using MySql.Data.MySqlClient;

namespace eTrans.Forms
{
    public partial class frmItemMachineDetials : Form
    {
        DataTable ItemMachineDetails = new DataTable();

        public frmItemMachineDetials()
        {
            InitializeComponent();
        }

        private void frmItemMachineDetials_Load(object sender, EventArgs e)
        {

            ClearFields();
            LoadDefaults();

        }
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                ItemMachineDetails = General.Clear_Grid("ItemMachineDetails", "Id");
                ItemMachineDetails.Columns.Add("Machine");
                ItemMachineDetails.Columns.Add("AddOnMachine");
                
                dGridDetails.DataSource = ItemMachineDetails;
                //ProjectItemDetails.Columns.Add("Quarantine");

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        private void LoadDefaults()
        {
            //added machinetype,xyz axis to Primary Machine comboBox 3/7/2021
            General.Load_Combo(cmbMachine, "Select MachId,concat(MachineSerialNumber,MachineType,MaximumXstroke,MaximumYstroke,MaximumZstroke)  from Machine");
           
            General.Load_Combo(cmbAddOnMachine, "Select MachId,concat(MachineSerialNumber,MachineType,MaximumXstroke,MaximumYstroke,MaximumZstroke)  from Machine");
            lblPartNo.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + Variabl.gItemIdForItemMachineDetails);
            if (General.Chk_Rec_Exist("Select * from ItemMachineDetails Where ItemId=" + Variabl.gItemIdForItemMachineDetails) == true)
            {
                //General.Get_DBRec_BindGrid(dGridDetails, "Select I.ItemId, M.MachId,M.MachineSerialNumber As Machine,IMD.MachineLoad,MM.MachId as AddOnMachineId," + 
                //    " MM.MachineSerialNumber As AddOnMachine,IMD.AddOnMachineLoad from Item I,Machine M, Machine MM, ItemMachineDetails IMD" +
                //    " Where I.ItemId=IMD.ItemId and M.MachId=IMD.MachId and MM.MachId=IMD.AddOnMachineId and IMD.ItemId=" + Variabl.gItemIdForItemMachineDetails);

                DataTable Table = new DataTable();
                Table = General.Get_DBRec_Details("Select I.ItemId, IMD.MachId,IMD.MachineLoad,IMD.AddOnMachineId as AddOnMachineId," +
                    " IMD.AddOnMachineLoad from Item I, ItemMachineDetails IMD Where I.ItemId=IMD.ItemId and IMD.ItemId=" + Variabl.gItemIdForItemMachineDetails);
                Table.Columns.Add("Machine");
                Table.Columns.Add("AddOnMachine");
                for (int i = 0; i < Table.Rows.Count; i++)
                {
                    //dGridDetails.Rows[i].Cells["PartId"].Value = Table.Rows[0]["ItemId"].ToString();
                    //dGridDetails.Rows[i].Cells["MachId"].Value = Table.Rows[0]["MachId"].ToString();
                    //dGridDetails.Rows[i].Cells["MachineLoad"].Value = Table.Rows[0]["MachineLoad"].ToString();
                    Table.Rows[i]["Machine"] = General.Retrieve_Name("Select MachineSerialNumber As Machine from Machine Where MachId=" + Table.Rows[i]["MachId"] + " ");
                    //dGridDetails.Rows[i].Cells["AddOnMachId"].Value = Table.Rows[0]["AddOnMachId"].ToString();
                    Table.Rows[i]["AddOnMachine"] = General.Retrieve_Name("Select MachineSerialNumber As Machine from Machine Where MachId=" + Table.Rows[i]["AddOnMachineId"] + " ");
                    //dGridDetails.Rows[i].Cells["AddOnMachineLoad"].Value = Table.Rows[0]["AddOnMachineLoad"].ToString();
                }
                dGridDetails.DataSource = Table;
                dGridAddSlno();
            }

        }


        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (dGridDetails.Rows.Count >= 1)
                {
                    General.Insert_Update_Delete("Delete from ItemMachineDetails Where ItemId=" + Variabl.gItemIdForItemMachineDetails);
                    for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                    {
                        General.Insert_Update_Delete("INSERT INTO ItemMachineDetails (ItemId,MachId,MachineLoad,AddOnMachineId,AddOnMachineLoad)" +
                            " Values (" + Variabl.gItemIdForItemMachineDetails + "," + dGridDetails.Rows[i].Cells["MachId"].Value + "," + dGridDetails.Rows[i].Cells["MachineLoad"].Value + "," +
                            (dGridDetails.Rows[i].Cells["AddOnMachineId"].Value==null?"0":dGridDetails.Rows[i].Cells["AddOnMachineId"].Value).ToString() + "," +
                            dGridDetails.Rows[i].Cells["AddOnMachineLoad"].Value + ")");
                    }
                    MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "Please add items to save", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }

                btnQuit_Click(sender, e);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }


        }
        public bool isvalid()
        {
            if (string.IsNullOrEmpty(cmbMachine.Text) & dGridDetails.Rows.Count==0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Machine!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbMachine.Focus();
                return false;
            }
            //else if (string.IsNullOrEmpty(cmbProject.Text))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please Select Project!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    cmbProject.Focus();
            //    return false;
            //}
            //else if (string.IsNullOrEmpty(txtQPA.Text))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please enter QPA!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtQPA.Focus();
            //    return false;
            //}
            else if (chkDuplicateMachineInGrid() == true)
            {
                //MessageBox.Show(Form.ActiveForm, "Part No already exists for this Project", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //txtQPA.Focus();
                return false;
            }
            else if(cmbMachine.SelectedValue == cmbAddOnMachine.SelectedValue)
            {
                MessageBox.Show(Form.ActiveForm, "Both Primary Machine and Add On Machine Cannot be Same", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbAddOnMachine.Focus();
                return false;

            }
            //else if (string.IsNullOrEmpty(txtAsmPrefix.Text))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please enter Assembly Prefix!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtAsmPrefix.Focus();
            //    return false;
            //}
            //else if (string.IsNullOrEmpty(txtCurrentAsmNo.Text))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please enter Current Assembly No!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtCurrentAsmNo.Focus();
            //    return false;
            //}
            //else if (string.IsNullOrEmpty(txtAssignedAsmQty.Text))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please enter Assigned Assembly Qty!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtAssignedAsmQty.Focus();
            //    return false;
            //}
            else
            {
                return true;
            }


        }

       

        private bool chkDuplicateMachineInGrid()
        {
            if (Convert.ToInt32(cmbMachine.SelectedValue) > 0)
            {
                for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                {
                    if (dGridDetails.Rows[i].Cells["MachId"].Value == cmbMachine.SelectedValue)
                    {
                        MessageBox.Show(Form.ActiveForm, "Machine already exists for this Part", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        return true;
                    }
                }
            }
            if (Convert.ToInt32(cmbAddOnMachine.SelectedValue) > 0)
            {
                for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                {
                    if (dGridDetails.Rows[i].Cells["AddOnMachineId"].Value == cmbMachine.SelectedValue)
                    {
                        MessageBox.Show(Form.ActiveForm, "Add on Machine already exists for this Part", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        return true;
                    }
                }
            }
            //Check for Sum of % value 
            double TotalPercVal = 0;
            TotalPercVal = General.Val(txtPrimaryMcLoad.Text) + General.Val(txtAddOnMcLoad.Text);
            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            {
                TotalPercVal = TotalPercVal + General.Val(dGridDetails.Rows[i].Cells["MachineLoad"].Value.ToString()) + General.Val(dGridDetails.Rows[i].Cells["AddOnMachineLoad"].Value.ToString());
                if (TotalPercVal>100)
                {
                    MessageBox.Show(Form.ActiveForm, "Sum of Load% of all Machines can not exceed 100!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    return true;
                }
            }
            return false;
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }


        

        

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            if (isvalid() == true)
            {
                ItemMachineDetails =(DataTable)dGridDetails.DataSource;
                DataRow dRow;
                dRow = ItemMachineDetails.NewRow();

                dRow["ItemId"] = Variabl.gItemIdForItemMachineDetails;
                if (Convert.ToInt32(cmbMachine.SelectedValue) > 0)
                {
                    dRow["MachId"] = Convert.ToInt32(cmbMachine.SelectedValue);
                    dRow["Machine"] = General.Retrieve_Name("Select MachineSerialNumber from Machine Where MachId=" + cmbMachine.SelectedValue);
                    dRow["MachineLoad"] = General.Val(txtPrimaryMcLoad.Text);
                }
                else
                {
                    dRow["MachId"] = "0";
                    dRow["Machine"] = "0";
                    dRow["MachineLoad"] = "0";
                }
                if (Convert.ToInt32(cmbAddOnMachine.SelectedValue) > 0)
                {
                    dRow["AddOnMachineId"] = Convert.ToInt32(cmbAddOnMachine.SelectedValue);
                    dRow["AddOnMachine"] = General.Retrieve_Name("Select MachineSerialNumber from Machine Where MachId=" + cmbAddOnMachine.SelectedValue);
                    dRow["AddOnMachineLoad"] = General.Val(txtAddOnMcLoad.Text);
                }
                else
                {
                    dRow["AddOnMachineId"] = "0";
                    dRow["AddOnMachine"] = "0";
                    dRow["AddOnMachineLoad"] = "0";
                }
                //dRow["AsmPrefix"] = txtAsmPrefix.Text;
                //dRow["CurrentAsmNo"] = Convert.ToInt32(txtCurrentAsmNo.Text);
                //dRow["AssignedAsmQty"] = Convert.ToDouble(txtAssignedAsmQty.Text);

                ItemMachineDetails.Rows.Add(dRow);
                dGridDetails.DataSource = ItemMachineDetails;
                dGridAddSlno();
                ClearValues();
            }
        }

        private void ClearValues()
        {
            cmbMachine.SelectedValue = 0;
            txtPrimaryMcLoad.Text = "";
            cmbAddOnMachine.SelectedValue = 0;
            txtAddOnMcLoad.Text = "";
        }

        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells["SlNo"].Value = i.ToString();
            }
        }

        private void delete()
        {
            if (dGridDetails.Rows.Count > 0 && dGridDetails.CurrentRow.Index >= 0)
            {
                dGridDetails.Rows.RemoveAt(dGridDetails.CurrentRow.Index);

            }
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            delete();
        }

        private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == (Char)Keys.Delete)
            {
                delete();
            }

        }
    }
}

