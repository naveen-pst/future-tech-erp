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
    public partial class frmRMAssign : Form
    {
        DataTable ProjectItemDetails = new DataTable();

        bool AddItems = false;

        bool CheckDupli = false;

        public frmRMAssign()
        {
            InitializeComponent();
        }

        private void frmRMAssign_Load(object sender, EventArgs e)
        {

            ClearFields();
            LoadDefaults();

        }
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                //ProjectItemDetails.Columns.Add("Quarantine");

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        
        private void LoadDefaults()
        {
            Disp_Hide_Controls(Variabl.gCompOrRM);
            if (Variabl.gCompOrRM == true)
            {
                lblComponent.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + Variabl.gItemIdForRMDetails);
                ClearValues();
                if (Variabl.gCompOrRM == true)
                    General.Load_CheckList(chklstRM, "Select I.ItemId,CONCAT(I.ItemCode,':',I.ItemName) As ItemName from Item I, ItemRMDetails IRD Where I.ItemId=IRD.RMId and IRD.RefCompId = " + Variabl.gItemIdForRMDetails + " order by I.ItemCode");
                else
                {
                    General.Load_CheckList(chklstRM, "Select I.ItemId,CONCAT(I.ItemCode,':',I.ItemName) As ItemName from Item I Where I.CategoryCode=1 order by I.ItemCode");

                    if (General.Chk_Rec_Exist("select * from ItemRMDetails Where RefCompId=" + Variabl.gItemIdForRMDetails) == true)
                    {
                        DataTable Tbl = new DataTable();
                        Tbl = General.Get_DBRec_Details("select * from ItemRMDetails Where RefCompId = " + Variabl.gItemIdForRMDetails);
                        for (int i = 0; i <= Tbl.Rows.Count - 1; i++)
                        {
                            for (int k = 0; k < chklstRM.Items.Count; k++)
                            {
                                if (Tbl.Rows[i]["RMId"].ToString() == ((DataRowView)chklstRM.Items[k])[0].ToString())
                                {
                                    chklstRM.SetItemChecked(k, true);
                                }
                            }
                        }
                    }
                }
            }
            else if (Variabl.gCompOrRM == false)
            {
                lblComponent.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + Variabl.gItemIdForRMDetails);
                ClearValues();

                DataTable table = new DataTable();
                table = General.Get_DBRec_Details("Select CustId,CustName from Customer Order by CustName");
                DataRow dr = table.NewRow();
                dr["CustId"] = 0;
                dr["CustName"] = "All";
                table.Rows.InsertAt(dr, 0);
                cmbCustomer.DataSource = table;
                cmbCustomer.DisplayMember = table.Columns[1].Caption.ToString();
                cmbCustomer.ValueMember = table.Columns[0].Caption.ToString();
                cmbCustomer.SelectedValue = 0;



                load_Items_chkList(chklstRM);

                //General.Load_CheckList(chklstRM, "Select I.ItemId,CONCAT(I.ItemCode,':',I.ItemName) As ItemName from Item I Where I.CategoryCode=1 order by I.ItemCode");

                

                if (General.Chk_Rec_Exist("select * from ItemRMDetails Where RMId=" + Variabl.gItemIdForRMDetails) == true)
                {
                    DataTable Tbl = new DataTable();
                    Tbl = General.Get_DBRec_Details("select * from ItemRMDetails Where RMId = " + Variabl.gItemIdForRMDetails);
                    for (int i = 0; i <= Tbl.Rows.Count - 1; i++)
                    {
                        for (int k = 0; k < chklstRM.Items.Count; k++)
                        {
                            if (Tbl.Rows[i]["RefCompId"].ToString() == ((DataRowView)chklstRM.Items[k])[0].ToString())
                            {
                                chklstRM.SetItemChecked(k, true);
                            }
                        }
                    }
                }
            }
        }

        private void load_Items_chkList(CheckedListBox chkList)
       {
            if (Convert.ToInt32(cmbCustomer.SelectedValue) > 0 & Convert.ToInt32(cmbProject.SelectedValue) > 0)
                General.Load_CheckList(chkList, "select I.ItemId,CONCAT(I.CompRefNo, '(', I.ItemCode,')') As Part from Item I, ProjectItemDetails P Where I.ItemId=P.PartId and I.CategoryCode=2 and P.ProjectId=" + cmbProject.SelectedValue + " ");
            else if(Convert.ToInt32(cmbCustomer.SelectedValue) > 0 & Convert.ToInt32(cmbProject.SelectedValue) == 0)
                General.Load_CheckList(chkList, "select I.ItemId,CONCAT(I.CompRefNo, '(', I.ItemCode,')') As Part from Item I where I.CategoryCode=2 and I.CustId=" + cmbCustomer.SelectedValue + " ");
            else
                General.Load_CheckList(chkList, "select I.ItemId,CONCAT(I.CompRefNo, '(', I.ItemCode,')') As Part from Item I Where I.CategoryCode=2 ");


            //To enable checkbox for existing assigned items
            DataTable Tbl = new DataTable();
            Tbl = General.Get_DBRec_Details("select * from ItemRMDetails Where RMId = " + Variabl.gItemIdForRMDetails);
            for (int i = 0; i <= Tbl.Rows.Count - 1; i++)
            {
                for (int k = 0; k < chklstRM.Items.Count; k++)
                {
                    if (Tbl.Rows[i]["RefCompId"].ToString() == ((DataRowView)chklstRM.Items[k])[0].ToString())
                    {
                        chklstRM.SetItemChecked(k, true);
                    }
                }
            }


        }

        private void Disp_Hide_Controls(bool CompOrRM)
        {
            if (CompOrRM == true)
            {
                lblCustomer.Visible = false;
                lblProject.Visible = false;
                cmbCustomer.Visible = false;
                cmbProject.Visible = false;
                label28.Text = "Component:";
                chklstRM.Enabled = false;

            }
            else if (CompOrRM == false)
            {
                lblCustomer.Visible = true;
                lblProject.Visible = true;
                cmbCustomer.Visible = true;
                cmbProject.Visible = true;
                label28.Text = "Raw Material:";
            }
        }

        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (chklstRM.CheckedItems.Count >= 1)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (Variabl.gCompOrRM == true)
                            General.Insert_Update_Delete("Delete from ItemRMDetails Where RefCompId=" + Variabl.gItemIdForRMDetails);
                        else if (Variabl.gCompOrRM == false)
                            General.Insert_Update_Delete("Delete from ItemRMDetails Where RMId=" + Variabl.gItemIdForRMDetails);

                        foreach (object items in chklstRM.CheckedItems)
                        {
                            DataRowView row = items as DataRowView;
                            if (Variabl.gCompOrRM == true)
                                General.Insert_Update_Delete("INSERT INTO ItemRMDetails (RMId,RefCompId)" +
                                    " Values ( " + Convert.ToInt32(row["ItemId"]) + "," + Variabl.gItemIdForRMDetails + ")");
                            else if (Variabl.gCompOrRM == false)
                                General.Insert_Update_Delete("INSERT INTO ItemRMDetails (RMId,RefCompId)" +
                                    " Values ( " + Variabl.gItemIdForRMDetails + "," + Convert.ToInt32(row["ItemId"]) + ")");
                        }
                        MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    }
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "Please select Raw materials to save!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }

                btnQuit_Click(sender, e);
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
        


        

        private void ClearValues()
        {
            //cmbPartNo.SelectedValue = 0;
            General.Load_CheckList(chklstRM, "Select I.ItemId,CONCAT(I.ItemCode,':',I.ItemName) As ItemName from Item I Where I.CategoryCode=1 order by I.ItemCode");
        }

        private void cmbCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if(Convert.ToDouble(cmbCustomer.SelectedValue)>0)
            {
                DataTable tbl = new DataTable();
                tbl = General.Get_DBRec_Details("Select Id,ProjectName from Projects Where CustId=" + cmbCustomer.SelectedValue);
                DataRow dr = tbl.NewRow();
                dr["Id"] = 0;
                dr["ProjectName"] = "All";
                tbl.Rows.InsertAt(dr, 0);
                cmbProject.DataSource = tbl;
                cmbProject.DisplayMember = tbl.Columns[1].Caption.ToString();
                cmbProject.ValueMember = tbl.Columns[0].Caption.ToString();
                cmbProject.SelectedValue = 0;
                load_Items_chkList(chklstRM);
            }
        }

        private void cmbProject_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbProject.SelectedValue) >= 0)
                load_Items_chkList(chklstRM);
        }
    }
}

