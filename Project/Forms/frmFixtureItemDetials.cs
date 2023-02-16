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
    public partial class frmFixtureItemDetials : Form
    {
        DataTable ProjectItemDetails = new DataTable();

        bool AddItems = false;

        bool CheckDupli = false;

        public frmFixtureItemDetials()
        {
            InitializeComponent();
        }

        private void frmFixtureItemDetials_Load(object sender, EventArgs e)
        {

            ClearFields();
            LoadDefaults();

        }
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                ProjectItemDetails = General.Clear_Grid("FixtureItemDetails", "Id");
                ProjectItemDetails.Columns.Add("PartNo");
                ProjectItemDetails.Columns.Add("CompRefNo");
                ProjectItemDetails.Columns.Add("OPDetails");
                dGridDetails.DataSource = ProjectItemDetails;
                //ProjectItemDetails.Columns.Add("Quarantine");

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells["SlNo"].Value = i.ToString();
            }
        }
        private void LoadDefaults()
        {
            General.Load_Combo(cmbPartNo, "Select ItemId,CompRefNo from Item Where CategoryCode=2 and CompRefNo<>'' order by CompRefNo");
            lblFixture.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + Variabl.gFixtureIdForItemDetails);



            if (General.Chk_Rec_Exist("Select * from FixtureItemDetails Where FixtureId=" + Variabl.gFixtureIdForItemDetails) == true)
            {
                lblId.Text = General.Retrieve_Id("Select * from FixtureItemDetails Where FixtureId = " + Variabl.gFixtureIdForItemDetails + "").ToString();
                
                DataTable dts = General.Get_DBRec_Details( "Select FID.Id as Id,FID.FixtureId as FixtureId,I.ItemId as PartId, I.ItemCode as PartNo,I.CompRefNo,FID.OPDetailsId as OPDetailsId from Item I, FixtureItemDetails FID" +
                    " Where I.ItemId=FID.PartId and FID.FixtureId=" + Variabl.gFixtureIdForItemDetails);
                DataTable DtGrid = General.Grid_to_Table(dGridDetails);
                DataRow dRow;
                for (int i=0; i < dts.Rows.Count; i++)
                {

                    string OPDetailsId = dts.Rows[i]["OPDetailsId"].ToString();
                     
                    foreach(var value in OPDetailsId.Split(','))
                    {
                        dRow = DtGrid.NewRow();

                        dRow["Id"] = lblId.Text;
                        dRow["FixtureId"] = Variabl.gFixtureIdForItemDetails;
                        dRow["PartId"] = dts.Rows[i]["PartId"].ToString();
                        dRow["PartNo"] = dts.Rows[i]["PartNo"].ToString();
                        dRow["CompRefNo"] = dts.Rows[i]["CompRefNo"].ToString();
                        dRow["OPDetailsId"] = value;
                        dRow["OPDetails"] = General.Retrieve_Name("select CONCAT(P.ProcName,':',SP.ProcessName) As ProcessName from SpecialProcess SP,Process P Where P.ProcId=SP.MainProcessId and SP.SProcessid = "+ value +"");
                        DtGrid.Rows.Add(dRow);
                    }
                }
               
            
            dGridDetails.DataSource = DtGrid;
            ClearValues();


        }
            else
            {
                lblId.Text = General.Get_New_Id("FixtureItemDetails", "Id");
            }

                General.Load_CheckList(chklstOPDetails, "Select SP.SProcessid,CONCAT(P.ProcName,':',SP.ProcessName) As ProcessName from SpecialProcess SP,Process P Where P.ProcId=SP.MainProcessId order by ProcessName");
            
        }


        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (dGridDetails.Rows.Count >= 1)
                {
                    General.Insert_Update_Delete("Delete from FixtureItemDetails Where FixtureId=" + Variabl.gFixtureIdForItemDetails);
                    lblFixture.Text = General.Get_New_Id("FixtureItemDetails", "Id");
                    AddItems = true;
                    LoadGridItems();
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
            if (string.IsNullOrEmpty(cmbPartNo.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Part No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbPartNo.Focus();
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
            else if (chkDuplicateItemInGrid()==true)
            {
                //MessageBox.Show(Form.ActiveForm, "Part No already exists for this Project", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //txtQPA.Focus();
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

        private bool chkDuplicateItemInGrid()
        {
            CheckDupli = false;
            LoadGridItems();
            if(CheckDupli == true)
            {
                return true;

            }
            else
            {
                return false;
            }

           
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }
        private void LoadGridItems()
        {
            string OPDetailId = "";
            string PartId = "";

            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                if (PartId.Contains(dGridDetails.Rows[i].Cells["PartId"].Value.ToString()) == false)
                {
                    PartId = PartId + dGridDetails.Rows[i].Cells["PartId"].Value.ToString() + ",";
                    OPDetailId = null;
                    for (int j = 0; j < dGridDetails.RowCount; j++)
                    {
                        if (dGridDetails.Rows[i].Cells["PartId"].Value.ToString() == dGridDetails.Rows[j].Cells["PartId"].Value.ToString())
                        {
                            OPDetailId = OPDetailId + dGridDetails.Rows[j].Cells["OPDetailsId"].Value.ToString() + ",";

                        }
                    }
                    OPDetailId = OPDetailId.Remove(OPDetailId.Length - 1);
                    if (AddItems == false)
                    {

                        foreach (object items in chklstOPDetails.CheckedItems)
                        {
                            DataRowView row = items as DataRowView;
                            if (dGridDetails.Rows[i].Cells["PartId"].Value.ToString() == cmbPartNo.SelectedValue.ToString() && OPDetailId.Contains(row["SProcessid"].ToString()) == true)
                            {
                                MessageBox.Show(Form.ActiveForm, "Part No and" + row["ProcessName"].ToString() +" already exists for this Item", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                CheckDupli = true;
                                return ;
                            }
                        }


                        if(dGridDetails.CurrentRow.Index >= 0 )
                        {
                            if(dGridDetails.Rows[i].Cells["PartId"].Value.ToString() == dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["PartId"].Value.ToString())
                            {
                                foreach (var value in OPDetailId.Split(','))
                                {
                                    for (int k = 0; k < chklstOPDetails.Items.Count; k++)
                                    {
                                        if (value.ToString() == ((DataRowView)chklstOPDetails.Items[k])[0].ToString())
                                        {
                                            chklstOPDetails.SetItemChecked(k, true);
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (AddItems == true)
                    {
                        General.Insert_Update_Delete("INSERT INTO FixtureItemDetails (Id,FixtureId,PartId,OPDetailsId)" +
                                                "Values ( " + lblFixture.Text + "  ," + Variabl.gFixtureIdForItemDetails + "," + dGridDetails.Rows[i].Cells["PartId"].Value + " ,'" + OPDetailId + "')");
                    }
                }
            }



        }






        private void btnAddRow_Click(object sender, EventArgs e)
        {
            if (isvalid() == true)
            {
                ProjectItemDetails=General.Grid_to_Table(dGridDetails);

                foreach (object items in chklstOPDetails.CheckedItems)
                {
                    DataRowView row = items as DataRowView;
                    DataTable table = new DataTable();
                    DataRow dRow;
                    dRow = ProjectItemDetails.NewRow();
                    if(ProjectItemDetails.Columns.Contains("OPDetails") == false)
                    {
                        ProjectItemDetails.Columns.Add("OPDetails");

                    }
                    dRow["Id"] = lblId.Text;
                    dRow["FixtureId"] = lblFixture.Text;
                    dRow["PartId"] = Convert.ToInt32(cmbPartNo.SelectedValue);
                    dRow["PartNo"] = General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + cmbPartNo.SelectedValue);
                    dRow["CompRefNo"] = General.Retrieve_Name("Select CompRefNo from Item Where ItemId=" + cmbPartNo.SelectedValue);
                    
                    dRow["OPDetailsId"] = row["SProcessid"];
                    dRow["OPDetails"] = row["ProcessName"];
                    ProjectItemDetails.Rows.Add(dRow);
                }
                dGridDetails.DataSource = ProjectItemDetails;
                ClearValues();
            }
        }

        private void ClearValues()
        {
            cmbPartNo.SelectedValue = 0;
        }

        private void dGridDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            dGridAddSlno();
        }
    }
}

