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
    public partial class frmSpecialProcessDetails : Form
    {
        DataTable SpecialprocessTable = new DataTable();

        public frmSpecialProcessDetails()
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
                SpecialprocessTable = General.Clear_Grid("Specialprocessdetails", "Id");
                if(SpecialprocessTable.Columns.Contains("SlNo")== false)
                {
                    SpecialprocessTable.Columns.Add("SlNo");
                }
                if (SpecialprocessTable.Columns.Contains("SProcessid") == false)
                {
                    SpecialprocessTable.Columns.Add("SProcessid");
                }

                SpecialprocessTable.Columns.Add("SpecialProcess");
                
                
                dGridDetails.DataSource = SpecialprocessTable;

                dGridDetails.Columns["ItemId"].Visible = false;
                dGridDetails.Columns["SProcessid"].Visible = false;
                dGridDetails.Columns["ID"].Visible = false;
                //ProjectItemDetails.Columns.Add("Quarantine");

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        private void LoadDefaults()
        {
            DataTable Table = new DataTable();
            lblPartNo.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + Variabl.gItemIdforSpecialProcess);
            lblFTPartCode.Text = General.Retrieve_Name("Select CompRefNo from Item Where ItemId=" + Variabl.gItemIdforSpecialProcess);
            General.Load_Combo(cmbMainProcess, "Select ProcId,ProcName from Process Order by Process");
            //General.Load_Combo(cmbSpecialprocess, "Select SP.SProcessid,concat(P.ProcName, ' - ', SP.ProcessName) as ProcessName from Process P,SpecialProcess SP where P.ProcessType = 0 and SP.MainProcessId = P.ProcID");
            if (General.Chk_Rec_Exist("Select * from specialprocessdetails where ItemId = " + Variabl.gItemIdforSpecialProcess + "  ") == true && chkLoadFromRCTemp.Checked == false)
            {
               
                Table = General.Get_DBRec_Details("Select SPD.SlNo as SlNo ,SP.SProcessid as SProcessid,concat(P.ProcName ,' - ', SP.ProcessName) as SpecialProcess,SPD.ItemId as ItemId,SPD.ID as ID  from specialprocess SP,Process P,specialprocessdetails SPD where SP.SProcessid = SPD.SProcessid and SP.MainProcessId = P.ProcID and P.ProcessType = 0 and SPD.ItemId = " + Variabl.gItemIdforSpecialProcess + " ");

                dGridDetails.DataSource = Table;
                dGridAddSlno();
            }
            else
            {
                 if (General.Chk_Rec_Exist("select * from rc_op_ref where RefRCSummaryId = (select ID from rc_summary where RC_Rev = (select max(RC_Rev) from rc_summary where ItemId = " + Variabl.gItemIdforSpecialProcess + ") and ItemId = " + Variabl.gItemIdforSpecialProcess + ")") == true && chkLoadFromRCTemp.Checked == true )
                {
                    int latestRCTempId = General.Retrieve_Id("select ID from rc_summary where RC_Rev = (select max(RC_Rev) from rc_summary where ItemId = " + Variabl.gItemIdforSpecialProcess + ") and ItemId = " + Variabl.gItemIdforSpecialProcess + "");


                    Table = General.Get_DBRec_Details("Select SP.SProcessid as SProcessid, concat(P.ProcName, ' - ', SP.ProcessName) as SpecialProcess from Process P, SpecialProcess SP, rc_op_ref RC where RC.RefRCSummaryId = " + latestRCTempId + " and RC.OPId = SP.SProcessid and P.ProcessType = 0 and SP.MainProcessId = P.ProcID");
                    if(Table.Columns.Contains("SlNo") == false)
                    {
                        Table.Columns.Add("SlNo");
                    }
                    if (Table.Columns.Contains("ItemId") == false)
                    {
                        Table.Columns.Add("ItemId");
                    }
                    if (Table.Columns.Contains("ID") == false)
                    {
                        Table.Columns.Add("ID");
                    }
                   
                    dGridDetails.DataSource = Table;
                    dGridAddSlno();
                }

            }
        }


        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string tQuery = "";

            
            try
            {
                DataTable table = General.Grid_to_Table(dGridDetails);
                if (dGridDetails.Rows.Count >= 1)
                {
                    int Id =  Convert.ToInt32(General.Get_New_Id("specialprocessdetails", "ID"));
                    General.Insert_Update_Delete("Delete from specialprocessdetails Where ItemId=" + Variabl.gItemIdforSpecialProcess);
                    for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                    {
                        tQuery = "INSERT INTO specialprocessdetails (SlNo,ID,SProcessid,ItemId)" +
                            " Values (" + dGridDetails.Rows[i].Cells["SlNo"].Value + "," + Id + "," + dGridDetails.Rows[i].Cells["SProcessid"].Value + "," + Variabl.gItemIdforSpecialProcess + ")";

                        General.Execute_Query(tQuery);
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
            if (string.IsNullOrEmpty(cmbSpecialprocess.Text) & dGridDetails.Rows.Count==0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Process!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbSpecialprocess.Focus();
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
           
            if (Convert.ToInt32(cmbSpecialprocess.SelectedValue) > 0 && cmbSpecialprocess.SelectedValue != null)
            {
                for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                {
                    if (dGridDetails.Rows[i].Cells["SProcessid"].Value.ToString() == cmbSpecialprocess.SelectedValue.ToString())
                    {
                        MessageBox.Show(Form.ActiveForm, "SpecialProcess already exists for this Part", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        return true;
                    }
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
                SpecialprocessTable =General.Grid_to_Table(dGridDetails);
                DataRow dRow;
                dRow = SpecialprocessTable.NewRow();

               
                if (Convert.ToInt32(cmbSpecialprocess.SelectedValue) > 0)
                {
                    dRow["SProcessid"] = Convert.ToInt32(cmbSpecialprocess.SelectedValue);
                    dRow["SpecialProcess"] = cmbSpecialprocess.Text;
                    
                }




                SpecialprocessTable.Rows.Add(dRow);
                dGridDetails.DataSource = SpecialprocessTable;

                dGridDetails.Columns["ItemId"].Visible = false;
                dGridDetails.Columns["SProcessid"].Visible = false;
                dGridDetails.Columns["ID"].Visible = false;
                dGridAddSlno();
                ClearValues();
            }
        }

        private void ClearValues()
        {
            cmbSpecialprocess.SelectedValue = 0;
            cmbSpecialprocess.Text = "";
         
        }

        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells["SlNo"].Value = i.ToString();
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(dGridDetails.RowCount > 0)
            {
                if(e.KeyChar == 46 && dGridDetails.CurrentRow.Index >= 0)
                {
                    dGridDetails.Rows.RemoveAt(dGridDetails.CurrentRow.Index);

                }
                dGridAddSlno();
            }
            
        }

        private void chkOneOff_CheckedChanged(object sender, EventArgs e)
        {
            LoadDefaults();
        }

        private void cmbMainProcess_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if(Convert.ToInt32(cmbMainProcess.SelectedValue)>0)
                General.Load_Combo(cmbSpecialprocess, "Select SP.SProcessid,concat(P.ProcName, ' - ', SP.ProcessName) as ProcessName from Process P,SpecialProcess SP where P.ProcID = " + cmbMainProcess.SelectedValue + " and SP.MainProcessId = P.ProcID");
        }
    }
}

