using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using eTrans.ClassImpl;
using eTrans.Modules;

namespace eTrans.Forms
{
    public partial class FrmLeave : Form
    {
        DataTable LeaveGridTable = new DataTable();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmStaff));
        public FrmLeave()
        {
            InitializeComponent();
        }
                    

        private void FrmLeave_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();
            lstNames_Click(sender, new EventArgs()); 
        }

        public void ClearFields()
        {
            try
            {
                LeaveGridTable = General.Clear_Grid("StaffLeaveAcc", "EmpId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = LeaveGridTable;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            lblEmpId.Text = lblEmpId.Text + " " + Variabl.gEmpId;
            lblEmpName.Text = lblEmpName.Text + " " + Variabl.gEmpName;           
        }

        private void lstNames_Click(object sender, EventArgs e)
        {
            clsLeave objLeave = new clsLeave();
           
            LeaveGridTable = General.Clear_Grid("StaffLeaveAcc", "EmpId");
            dGridDetails.DataSource = LeaveGridTable;

            if (General.Chk_Rec_Exist(("select * from StaffLeaveAcc where EmpId=" + Variabl.gEmpId + " ")) == true)
            {
                int tEmpId = Variabl.gEmpId;
                DataTable tTable = new DataTable();
                tTable = objLeave.GetEmpLeaveDetls(tEmpId);

                if (tTable.Rows.Count != 0)
                {
                    int row = tTable.Rows.Count;
                    for (int i = 0; i < row; i++)
                    {
                        AddEmpLeaveRow(tTable, i);
                        FuncCalculate(tTable, i);
                    }
                }


                if (Convert.ToInt32(dGridDetails.Rows[0].Cells["LeaveYear"].Value) != DateTime.Now.Year)
                {
                   
                    DataRow dRow;
                    dRow = LeaveGridTable.NewRow();
                    dRow["LeaveYear"] = DateTime.Now.Year;
                    dRow["EarnedLeaveAllotted"] = 0;
                    dRow["EarnedLeaveBal"] = 0;
                    dRow["CasualLeaveAllotted"] = 0;
                    dRow["CasualLeaveBal"] = 0;
                    dRow["SickLeaveAllotted"] = 0;
                    dRow["SickLeaveBal"] = 0;
                    LeaveGridTable.Rows.Add(dRow);
                    dGridDetails.DataSource = LeaveGridTable;
                }
                btnAdd.Text = "&Update";
                this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnEdit.Image")));
                this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;

            }
            else
            {
                btnAdd.Text = "&Save";
                this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
                this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
                DataRow dRow;
                dRow = LeaveGridTable.NewRow();
                dRow["LeaveYear"] = DateTime.Now.Year;
                dRow["EarnedLeaveAllotted"] = 0;
                dRow["EarnedLeaveBal"] = 0;
                dRow["CasualLeaveAllotted"] = 0;
                dRow["CasualLeaveBal"] = 0;
                dRow["SickLeaveAllotted"] = 0;
                dRow["SickLeaveBal"] = 0;
                LeaveGridTable.Rows.Add(dRow);
                dGridDetails.DataSource = LeaveGridTable; 
                
            }
        }

        public void AddEmpLeaveRow(DataTable table, int i)
        {
            DataRow dRow;
            dRow = LeaveGridTable.NewRow();

            dRow["EmpId"] = Variabl.gEmpId;
            dRow["LeaveYear"] = table.Rows[i]["LeaveYear"].ToString();
            dRow["EarnedLeaveAllotted"] = table.Rows[i]["EarnedLeaveAllotted"].ToString();
            dRow["CasualLeaveAllotted"] = table.Rows[i]["CasualLeaveAllotted"].ToString();
            dRow["SickLeaveAllotted"] = table.Rows[i]["SickLeaveAllotted"].ToString();
                       
            LeaveGridTable.Rows.Add(dRow);
            dGridDetails.DataSource = LeaveGridTable;
          
          
        }

        private void FuncCalculate(DataTable table, int i)
        {
            double tmpTotLeave=0;
            string Ldetail="";
            try
            { 
                for(int j = 1; j <= 12; j++)
                {
                    Ldetail = General.Retrieve_Name("Select Ldetail from Attendance where Year=" + table.Rows[i]["LeaveYear"].ToString() + " and Monthid=" + j + " and EmpId=" + Variabl.gEmpId + "");
                    tmpTotLeave = tmpTotLeave + General.cal_Leave_days(Ldetail);                   
                }
                dGridDetails.Rows[i].Cells["EarnedLeaveBal"].Value = Convert.ToDouble(table.Rows[i]["EarnedLeaveAllotted"]) - tmpTotLeave;
                dGridDetails.Rows[i].Cells["CasualLeaveBal"].Value = Convert.ToDouble(table.Rows[i]["CasualLeaveAllotted"]) - tmpTotLeave;
                dGridDetails.Rows[i].Cells["SickLeaveBal"].Value = Convert.ToDouble(table.Rows[i]["SickLeaveAllotted"]) - tmpTotLeave;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            clsLeave objLeave = new clsLeave();
            DialogResult res;
            if(btnAdd.Text == "&Save")
                res = MessageBox.Show(Form.ActiveForm, "Do you want to " + btnAdd.Text.Substring(1, 4) + " the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
            else
                res = MessageBox.Show(Form.ActiveForm, "Do you want to " + btnAdd.Text.Substring(1, 6) + " the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
            getGvDetailsIntoTable();
            if (res == DialogResult.Yes)
            {
                this.dGridDetails.BindingContext[LeaveGridTable].EndCurrentEdit();
               
                objLeave.SaveGridDetails(LeaveGridTable, Variabl.gEmpId);
                 if(btnAdd.Text == "&Save")
                     MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                 else
                     MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                 btnAdd.Text = "&Save";
            }

            
        }

        public void getGvDetailsIntoTable()
        {
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    LeaveGridTable.Rows[i]["EmpId"] = Variabl.gEmpId;
                    LeaveGridTable.Rows[i]["LeaveYear"] = dGridDetails.Rows[i].Cells["LeaveYear"].Value;
                    LeaveGridTable.Rows[i]["EarnedLeaveAllotted"] = dGridDetails.Rows[i].Cells["EarnedLeaveAllotted"].Value;
                    LeaveGridTable.Rows[i]["EarnedLeaveBal"] = dGridDetails.Rows[i].Cells["EarnedLeaveBal"].Value;
                    LeaveGridTable.Rows[i]["CasualLeaveAllotted"] = dGridDetails.Rows[i].Cells["CasualLeaveAllotted"].Value;
                    LeaveGridTable.Rows[i]["CasualLeaveBal"] = dGridDetails.Rows[i].Cells["CasualLeaveBal"].Value;
                    LeaveGridTable.Rows[i]["SickLeaveAllotted"] = dGridDetails.Rows[i].Cells["SickLeaveAllotted"].Value;
                    LeaveGridTable.Rows[i]["SickLeaveBal"] = dGridDetails.Rows[i].Cells["SickLeaveBal"].Value; 
                   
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

            

        private void FrmLeave_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                int tot_present_days = 0;
                int curr_Year;
                if (dGridDetails.RowCount > 1)
                    curr_Year = Convert.ToInt32(dGridDetails.Rows[dGridDetails.RowCount - 1].Cells["LeaveYear"].Value);
                else
                    curr_Year = Convert.ToInt32(dGridDetails.Rows[dGridDetails.RowCount - 1].Cells["LeaveYear"].Value) - 1;

                for (int i = 1; i < 12; i++)
                {
                    tot_present_days = tot_present_days + Convert.ToInt16(General.cal_days_Present(General.Retrieve_Name("Select Ldetail from Attendance where Year=" + curr_Year + " and Monthid=" + i + " and EmpId=" + Variabl.gEmpId)));
                }
                MessageBox.Show(Form.ActiveForm, "Employee Name: " + Variabl.gEmpName + Environment.NewLine + " Total Present days during the Year: " + curr_Year + " is " + tot_present_days + " days");
            }
        }

       

       



        

       

       


    }
}
