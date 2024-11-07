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
    public partial class frmProjectItemDetials : Form
    {
        DataTable ProjectItemDetails = new DataTable();

        public frmProjectItemDetials()
        {
            InitializeComponent();
        }

        private void frmProjectItemDetials_Load(object sender, EventArgs e)
        {

            ClearFields();
            LoadDefaults();

        }
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                ProjectItemDetails = General.Clear_Grid("ProjectItemDetails", "Id");
                ProjectItemDetails.Columns.Add("PartNo");
                ProjectItemDetails.Columns.Add("CompRefNo");
                //ProjectItemDetails.Columns.Add("Quarantine");

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        private void LoadDefaults()
        {
            General.Load_Combo(cmbProject, "Select Projects.Id,CONCAT(Projects.ProjectName,'-',Customer.CustName) as ProjectName from Projects,Customer " +
                    "Where Projects.CustId = Customer.CustId Order by ProjectName");
            cmbProject.SelectedValue = Variabl.gProjectIdForItemDetails;
            cmbProject_SelectionChangeCommitted(null, null);
            //grpMain.Enabled = false;
        }


        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                //Check for Duplicate Items     Jagannath 14/02/2024
                for (int i = 0; i < dGridDetails.Rows.Count - 1; i++)
                {
                    for (int j = i + 1; j < dGridDetails.Rows.Count; j++)
                    {
                        if (dGridDetails.Rows[i].Cells["PartId"].Value.ToString() == dGridDetails.Rows[j].Cells["PartId"].Value.ToString())
                        {
                            MessageBox.Show(Form.ActiveForm, "Duplication of Item is not Allowed...!" + Environment.NewLine + "See Rows: " + i + " and  " + j, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            return;
                        }
                    }
                }
                // End of Check for Duplicate Items     Jagannath 14/02/2024
                if (dGridDetails.Rows.Count >= 1)
                {
                    General.Insert_Update_Delete("Delete from ProjectItemDetails Where ProjectId=" + cmbProject.SelectedValue);
                    for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                    {
                        General.Insert_Update_Delete("INSERT INTO ProjectItemDetails (ProjectId,PartId,QPA,AsmPrefix)" +
                            "Values (" + cmbProject.SelectedValue + "," + dGridDetails.Rows[i].Cells["PartId"].Value + "," + dGridDetails.Rows[i].Cells["QPA"].Value + ",'" + txtAsmPrefix.Text + "')");
                    }
                    MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "Please add items to save", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }


        }
        public bool isvalid()
        {
            if (string.IsNullOrEmpty(cmbPartNo.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Part No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbPartNo.Focus();
                return false;
            }
            else if (string.IsNullOrEmpty(cmbProject.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Project!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbProject.Focus();
                return false;
            }
            else if (string.IsNullOrEmpty(txtQPA.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please enter QPA!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtQPA.Focus();
                return false;
            }
            else if (chkDuplicateItemInGrid()==true)
            {
                //MessageBox.Show(Form.ActiveForm, "Part No already exists for this Project", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //txtQPA.Focus();
                return false;
            }
            else if (string.IsNullOrEmpty(txtAsmPrefix.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please enter Assembly Prefix!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtAsmPrefix.Focus();
                return false;
            }
            else if (General.Val(txtQPA.Text)==0)
            {
                MessageBox.Show(Form.ActiveForm, "Please enter QPA!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtAsmPrefix.Focus();
                return false;
            }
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
                if (dGridDetails.Rows[i].Cells["PartId"].Value == cmbPartNo.SelectedValue)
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


        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void cmbProject_SelectionChangeCommitted(object sender, EventArgs e)
        {
            General.Load_Combo(cmbPartNo, "Select I.ItemId,I.CompRefNo from Item I,Projects P where I.Active = 0 and I.CustId=P.CustId and P.Id=" + cmbProject.SelectedValue + 
                " and I.CategoryCode=2 and I.CompRefNo<>'' Order by I.CompRefNo");
            //Load Grid detials if data available 
            General.Get_DBRec_BindGrid(dGridDetails, "Select PI.PartId,I.ItemCode as PartNo,PI.QPA" + 
                " from ProjectItemDetails PI,Item I Where PI.PartId=I.ItemId and PI.ProjectId=" + cmbProject.SelectedValue);
            General.Get_DBRec_BindGrid(dGridDetails, "Select PI.PartId,I.ItemCode as PartNo,I.CompRefNo as CompRefNo, PI.QPA,PI.AsmPrefix" +
                " from ProjectItemDetails PI,Item I Where PI.PartId=I.ItemId and PI.ProjectId=" + cmbProject.SelectedValue);
            txtAsmPrefix.Text = General.Retrieve_Name("Select distinct(AsmPrefix) from ProjectItemDetails where ProjectId=" + cmbProject.SelectedValue);
            if (dGridDetails.Rows.Count >= 1)
            {
                btnAdd.Text = "&Update";
            }
            else
            {
                btnAdd.Text = "&Save";
            }
            //End of load grid
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            if (isvalid() == true)
            {
                ProjectItemDetails=(DataTable)dGridDetails.DataSource;
                DataRow dRow;
                dRow = ProjectItemDetails.NewRow();

                dRow["PartId"] = Convert.ToInt32(cmbPartNo.SelectedValue);
                dRow["PartNo"] = General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + cmbPartNo.SelectedValue);
                dRow["CompRefNo"] = General.Retrieve_Name("Select CompRefNo from Item Where ItemId=" + cmbPartNo.SelectedValue);
                dRow["QPA"] = Convert.ToDouble(txtQPA.Text);
                //dRow["AsmPrefix"] = txtAsmPrefix.Text;
                //dRow["CurrentAsmNo"] = Convert.ToInt32(txtCurrentAsmNo.Text);
                //dRow["AssignedAsmQty"] = Convert.ToDouble(txtAssignedAsmQty.Text);

                ProjectItemDetails.Rows.Add(dRow);
                dGridDetails.DataSource = ProjectItemDetails;
                ClearValues();
            }
        }

        private void ClearValues()
        {
            txtQPA.Text = "0";
            //txtAsmPrefix.Text = "";
            txtCurrentAsmNo.Text = "0";
            txtAssignedAsmQty.Text = "0";
            cmbPartNo.SelectedValue = 0;
        }

        

        

        

        


        

        





       

       
        

    }
}

