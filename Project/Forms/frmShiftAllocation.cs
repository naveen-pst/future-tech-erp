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

using System.Data.SqlClient;

namespace eTrans.Forms
{
    public partial class frmShiftAllocation : Form
    {
        public frmShiftAllocation()
        {
            InitializeComponent();
        }

        private void frmShiftAllocation_Load(object sender, EventArgs e)
        {
            General.Load_Combo(cmbWeeks, "Select WeekNumber,CONCAT(WeekNumber,': ', CONCAT(DATE_FORMAT(StartDate,'%d/%m/%Y'), '-', DATE_FORMAT(EndDate,'%d/%m/%Y'))) from WeeksOfTheYear Order by WeekNumber");
            LoadGridDetails();
        }

        
    

        private void LoadGridDetails()
        {
            try
            {
                //DataTable ta = General.get
                DataTable Table = Get_DBRec_Details("select * from Staff where StatusC = true order by EmpId");
                if (Table.Rows.Count != 0)
                {
                    dGridDetails.Rows.Add(Table.Rows.Count);
                    for (int i = 0; i < Table.Rows.Count; i++)
                    {
                        dGridDetails.Rows[i].Cells["EmpId"].Value = Table.Rows[i]["EmpId"];
                        dGridDetails.Rows[i].Cells["EmpName"].Value = Table.Rows[i]["EmpName"];
                    }
                                       
                }
                //Adding columns from shift Table
                Table = Get_DBRec_Details("select * from Shift order by ShiftId");
                if (Table.Rows.Count != 0)
                {
                    for (int i = 0; i < Table.Rows.Count; i++)
                    {
                        DataGridViewCheckBoxColumn checkColumn = new DataGridViewCheckBoxColumn();
                        checkColumn.Name = Table.Rows[i]["ShiftName"].ToString();
                        checkColumn.HeaderText = Table.Rows[i]["ShiftName"].ToString();
                        checkColumn.Width = 70;
                        checkColumn.ReadOnly = false;
                        checkColumn.FillWeight = 10;
                        dGridDetails.Columns.Add(checkColumn);
                    }
                }
            }
            catch(Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
                
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult res;
                res = MessageBox.Show(Form.ActiveForm, "DO you want to update? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (res == DialogResult.Yes)
                {
                    int staffid = 0;
                    DateTime datefrom, DateTo;
                    int dateFromDate, Datetodate;
                    int monthFromMonth, MonthToMonth;
                    int yearFromYear, yearToYear;
                    int Shiftid = 0;

                    string tQuery = "";
                    datefrom = dtpFrom.Value;
                    dateFromDate = Convert.ToInt16(datefrom.ToString("dd"));
                    monthFromMonth = Convert.ToInt16(datefrom.ToString("MM"));
                    yearFromYear = Convert.ToInt32(datefrom.ToString("yyyy"));

                    DateTo = dtpTo.Value;
                    Datetodate = Convert.ToInt16(DateTo.ToString("dd"));
                    MonthToMonth = Convert.ToInt16(DateTo.ToString("MM"));
                    yearToYear = Convert.ToInt32(DateTo.ToString("yyyy"));
                    //if (dateFromDate <= Datetodate && monthFromMonth == MonthToMonth)
                    //{
                        //for (int k = dateFromDate; k <= Datetodate; k++)
                        //{
                            for (int i = 0; i < dGridDetails.Rows.Count; i++)
                            {

                                if (Chk_Rec_Exist("Select * from ShiftAllocation where EmpId = " + dGridDetails.Rows[i].Cells["Empid"].Value + "") == false)
                                {
                                    tQuery = "INSERT INTO ShiftAllocation(EmpId) VALUES " + "(" + dGridDetails.Rows[i].Cells["Empid"].Value + ")";

                                    Execute_Query(tQuery);
                                }

                                for (int j = 2; j <= dGridDetails.Columns.Count - 1; j++)
                                {
                                    if (Convert.ToBoolean(dGridDetails.Rows[i].Cells[j].Value) == true)
                                    {
                                        Shiftid = General.Retrieve_Id("Select ShiftId from Shift Where ShiftName = '" + dGridDetails.Columns[j].Name + "'");
                                        tQuery = "UPDATE ShiftAllocation SET Week" + cmbWeeks.SelectedValue + "= " + Shiftid + " WHERE Empid = " + dGridDetails.Rows[i].Cells["Empid"].Value + "";
                                        Execute_Query(tQuery);
                                    }
                                    else
                                        Shiftid = 0;
                                }

                                

                                
                            }
                        //}
                        MessageBox.Show(Form.ActiveForm, "Information saved successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    //}
                    //else
                    //{
                    //    MessageBox.Show(Form.ActiveForm, "Please select the same month or Select From date less than to date", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    //}
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            CloseForm(this);
        }

        private void disp_details()
        {
            int ShiftId = 0;
            string ShiftName="";
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                ShiftId=General.Retrieve_Id("Select Week" + cmbWeeks.SelectedValue + " from ShiftAllocation Where Empid = " + dGridDetails.Rows[i].Cells["Empid"].Value);
                if (ShiftId>0)
                {
                    ShiftName = General.Retrieve_Name("Select ShiftName from Shift where ShiftId=" + ShiftId);
                    dGridDetails.Rows[i].Cells[ShiftName].Value = true;
                }
            }
        }

        static public DataTable Get_DBRec_Details(string tQuery)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        static public bool Chk_Rec_Exist(string tQuery)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows.Count <= 0)
            {
                return false;
            }
            else if (Convert.ToInt32(table.Rows[0][0].ToString()) == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        static public bool Execute_Query(string tQuery)
        {
            MySqlCommand cmdSQL = new MySqlCommand();
            MySqlTransaction tOleDbTransaction = null;

            int ra;
            bool tResult;

            try
            {
                tOleDbTransaction = ModConnection.GeneraloCon.BeginTransaction();

                cmdSQL = new MySqlCommand(tQuery, ModConnection.GeneraloCon, tOleDbTransaction);
                ra = cmdSQL.ExecuteNonQuery();

                tOleDbTransaction.Commit();

                if (ra == 0)
                {
                    tResult = false;
                }
                else
                {
                    tResult = true;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
                tOleDbTransaction.Rollback();
                tResult = false;
            }
            finally
            {
                tOleDbTransaction.Dispose();
            }
            return tResult;
        }

        public static void CloseForm(Form myFormControl)
        {
            //DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Close the form?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
            //if (res == DialogResult.Yes)
            //{
            myFormControl.Close();
            //}
        }

        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {            
            if (dGridDetails.CurrentCell.RowIndex >= 0 && dGridDetails.CurrentCell.ColumnIndex > 1)
            {
                switch (dGridDetails.CurrentCell.ColumnIndex)
                {
                    case 2: //General
                        if (dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["General"].Value == null || dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["General"].Value == "false")
                            Tick_Cells(3, 4,5, "false");
                        break;
                    case 3: //Moring
                        if (dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["First"].Value == null || dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["First"].Value == "false")
                            Tick_Cells(2, 4, 5, "false");
                        break;
                    case 4: //Afternoon
                        if (dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["Second"].Value == null || dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["Second"].Value == "false")
                            Tick_Cells(2,3, 5, "false");                       
                        break;
                    case 5: //Night
                        if (dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["Night"].Value == null || dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["Night"].Value == "false") //unticked
                            Tick_Cells(2,3, 4, "false");                       
                        break;
                 
                }
            }
        }

        private void Tick_Cells(int first, int second,int third, string TickStr)
        {

            dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells[first].Value = TickStr;
            dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells[second].Value = TickStr;
            dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells[third].Value = TickStr;
        }

        private void cmbWeeks_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbWeeks.SelectedIndex >= 0)
                disp_details();
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        




    }
}
