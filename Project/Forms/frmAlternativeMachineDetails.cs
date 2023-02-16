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
//using Excel.Microsoft.Office.Interop.Excel;
using MySql.Data.MySqlClient;

namespace eTrans.Forms
{
    public partial class frmAlternativeMachineDetials : Form
    {
        DataTable AlternativeMachineDetails = new DataTable();

        public frmAlternativeMachineDetials()
        {
            InitializeComponent();
        }

        private void frmAlternativeMachineDetials_Load(object sender, EventArgs e)
        {

            ClearFields();
            LoadDefaults();

        }
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                AlternativeMachineDetails = General.Clear_Grid("AlternativeMachineDetails", "Id");
                AlternativeMachineDetails.Columns.Add("Machine");

                dGridDetails.DataSource = AlternativeMachineDetails;
                //ProjectItemDetails.Columns.Add("Quarantine");

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        private void LoadDefaults()
        {
            General.Load_Combo(cmbMachine, "Select MachId,MachineSerialNumber from Machine");
            lblPrimaryMachine.Text = General.Retrieve_Name("Select MachineSerialNumber from Machine Where MachId=" + Variabl.gMachineIdForAlternativeMachineDetails);
            if (General.Chk_Rec_Exist("Select * from AlternativeMachineDetails Where PrimaryMachId=" + Variabl.gMachineIdForAlternativeMachineDetails) == true)
            {
                General.Get_DBRec_BindGrid(dGridDetails, "Select AMD.PrimaryMachId,AMD.AlternativeMachId,M.MachineSerialNumber from Machine M, AlternativeMachineDetails AMD" +
                    " Where M.MachId=AMD.AlternativeMachId and AMD.PrimaryMachId=" + Variabl.gMachineIdForAlternativeMachineDetails);
            }
        }


        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (dGridDetails.Rows.Count >= 1)
                {
                    General.Insert_Update_Delete("Delete from AlternativeMachineDetails Where PrimaryMachId=" + Variabl.gMachineIdForAlternativeMachineDetails);
                    for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                    {
                        General.Insert_Update_Delete("INSERT INTO AlternativeMachineDetails (PrimaryMachId,AlternativeMachId)" +
                            "Values (" + Variabl.gMachineIdForAlternativeMachineDetails + "," + dGridDetails.Rows[i].Cells["AlternativeMachId"].Value + ")");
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
            if (string.IsNullOrEmpty(cmbMachine.Text))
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
            //else if (chkDuplicateItemInGrid()==true)
            //{
            //    //MessageBox.Show(Form.ActiveForm, "Part No already exists for this Project", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    //txtQPA.Focus();
            //    return false;
            //}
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

        private bool chkDuplicateItemInGrid()
        {
            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            {
                if (dGridDetails.Rows[i].Cells["PartId"].Value == cmbMachine.SelectedValue)
                {
                    MessageBox.Show(Form.ActiveForm, "Part No already exists for this Project", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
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
                AlternativeMachineDetails =(DataTable)dGridDetails.DataSource;
                DataRow dRow;
                dRow = AlternativeMachineDetails.NewRow();

                //if(AlternativeMachineDetails.Columns("Machine")

                dRow["PrimaryMachId"] = Variabl.gMachineIdForAlternativeMachineDetails;
                dRow["AlternativeMachId"] = Convert.ToInt32(cmbMachine.SelectedValue);
                dRow["Machine"] = General.Retrieve_Name("Select MachineSerialNumber from Machine Where MachId=" + cmbMachine.SelectedValue);
                //dRow["AsmPrefix"] = txtAsmPrefix.Text;
                //dRow["CurrentAsmNo"] = Convert.ToInt32(txtCurrentAsmNo.Text);
                //dRow["AssignedAsmQty"] = Convert.ToDouble(txtAssignedAsmQty.Text);

                AlternativeMachineDetails.Rows.Add(dRow);
                dGridDetails.DataSource = AlternativeMachineDetails;
                ClearValues();
            }
        }

        private void ClearValues()
        {
            cmbMachine.SelectedValue = 0;
        }

        

        

        

        


        

        





       

       
        

    }
}

