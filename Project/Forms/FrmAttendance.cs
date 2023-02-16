using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net;
using System.Globalization;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
namespace eTrans.Forms
{
    public partial class FrmAttendance : Form
    {
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        int No_Of_days = 0;
        int max_col_edit = 0;
        int StartRo = 0;
        int StartCo = 0;

        Label[] Week = new Label[7];
        DataTable AttendanceTable = new DataTable();


        public FrmAttendance()
        {
            InitializeComponent();

            //for (int i = 0; i < 6; i++)
            //{
            //    arr[i] = new Label();
            //    arr[i].AutoSize = true;
            //    arr[i].Location = new System.Drawing.Point(6, 16);
            //    arr[i].Name = "" + i + "";
            //    arr[i].Size = new Size(15, 13);
            //    arr[i].Text = "" + i + "";
            //    groupBox5.Controls.Add(arr[i]);

            //    arr[i] = new Label();
            //    arr[i].AutoSize = true;
            //    arr[i].Location = new System.Drawing.Point(6, 36);
            //    arr[i].Name = "" + i + "";
            //    arr[i].Size = new Size(15, 13);
            //    arr[i].Text = "" + i + "";
            //    groupBox5.Controls.Add(arr[i]);

            //    arr[i] = new Label();
            //    arr[i].AutoSize = true;
            //    arr[i].Location = new System.Drawing.Point(6, 56);
            //    arr[i].Name = "" + i + "";
            //    arr[i].Size = new Size(15, 13);
            //    arr[i].Text = "" + i + "";
            //    groupBox5.Controls.Add(arr[i]);

            //    arr[i] = new Label();
            //    arr[i].AutoSize = true;
            //    arr[i].Location = new System.Drawing.Point(6, 76);
            //    arr[i].Name = "" + i + "";
            //    arr[i].Size = new Size(15, 13);
            //    arr[i].Text = "" + i + "";
            //    groupBox5.Controls.Add(arr[i]);

            //    arr[i] = new Label();
            //    arr[i].AutoSize = true;
            //    arr[i].Location = new System.Drawing.Point(6, 96);
            //    arr[i].Name = "" + i + "";
            //    arr[i].Size = new Size(15, 13);
            //    arr[i].Text = "" + i + "";
            //    groupBox5.Controls.Add(arr[i]);

            //    arr[i] = new Label();
            //    arr[i].AutoSize = true;
            //    arr[i].Location = new System.Drawing.Point(6, 116);
            //    arr[i].Name = "" + i + "";
            //    arr[i].Size = new Size(15, 13);
            //    arr[i].Text = "" + i + "";
            //    groupBox5.Controls.Add(arr[i]);

            //    arr[i] = new Label();
            //    arr[i].AutoSize = true;
            //    arr[i].Location = new System.Drawing.Point(6, 136);
            //    arr[i].Name = "" + i + "";
            //    arr[i].Size = new Size(15, 13);
            //    arr[i].Text = "" + i + "";
            //    groupBox5.Controls.Add(arr[i]);
            //}
        }

        private enum Enum_SetFormState
        {
            eAdd = 0,
            eSave = 1,
            eBrows = 2,
            eLoad = 3
        }

        public void SetFormState(int eFlag, int User_Value)
        {
            switch (eFlag)
            {

                case 0: //Add
                    if (User_Value != 4 && (User_Value != 1 || User_Value != 0))
                    {
                        btnAdd.Enabled = true;
                        btnAdd.Text = "&Save";
                    }
                    groupBox1.Enabled = true;
                    break;

                case 1: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    groupBox1.Enabled = false;

                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    groupBox1.Enabled = false;

                    break;

                case 6: //load
                    if (User_Value != 4)
                    {
                        if (User_Value == 1 || User_Value == 0)
                        {
                            btnAdd.Enabled = false;
                            btnAdd.Text = "&Add";
                        }
                        else
                        {
                            btnAdd.Enabled = true;
                            btnAdd.Text = "&Add";
                        }
                    }

                    groupBox1.Enabled = false;

                    break;
            }
        }

        private void FrmAttendance_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuAttendance from UserRights Where UserId=" + Variabl.gUserId + "");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();

            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmAttendance'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            //lstMonth.SelectedIndex = DateTime.Now.Month - 1;
            //lstMonth_Click(sender, new EventArgs());
            
        }

        public void ClearFields()
        {
            try
            {
                clsAttendance objAttendance = new clsAttendance();
                AttendanceTable = objAttendance.ClearAssignToGrid();
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = AttendanceTable;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            txtYear.Text = DateTime.Now.Year.ToString();
            General.Load_List(lstMonth, "Select * from Month1");
            //lstMonth.SelectedIndex = DateTime.Now.Month - 1;

        }

        private void txtYear_TextChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                for (int j = 3; j < dGridDetails.Columns.Count; j++)
                {
                    dGridDetails.Rows[i].Cells[j].Value = "";
                }
            }
            load_Holiday_list();
        }

        public void load_Holiday_list()
        {
            if (chklstHoliday.Items.Count > 0)
            {
                for (int i = chklstHoliday.Items.Count; i >= 0; i--)
                {
                    chklstHoliday.Items.Remove(i);
                }
            }
           
            chklstHoliday.ColumnWidth = 35;
            chklstHoliday.Width = 200;
            chklstHoliday.Height = 122;
            chklstHoliday.MultiColumn = true;
            if (No_Of_days > 0)
            {
                for (int i = 1; i <= No_Of_days; i++)
                {
                    chklstHoliday.Items.Add(i);
                    
                }
            }
            if (lstMonth.SelectedIndex != -1)
            {
                for (int i = 1; i <= 7; i++)
                {
                    DateTime dt = Convert.ToDateTime(i + "/" + lstMonth.SelectedValue + "/" + txtYear.Text);

                    if (i == 1)
                        Week1.Text = dt.ToString("ddd");
                    else if (i == 2)
                        Week2.Text = dt.ToString("ddd");
                    else if (i == 3)
                        Week3.Text = dt.ToString("ddd");
                    else if (i == 4)
                        Week4.Text = dt.ToString("ddd");
                    else if (i == 5)
                        Week5.Text = dt.ToString("ddd");
                    else if (i == 6)
                        Week6.Text = dt.ToString("ddd");
                    else if (i == 7)
                        Week7.Text = dt.ToString("ddd");
                }
            }
        }
        
        private void lstMonth_Click(object sender, EventArgs e)
        {
            //dGridDetails.Rows[0].Frozen = true;
            //dGridDetails.Rows[1].Frozen = true;
            //dGridDetails.Rows[2].Frozen = true;
            try
            {
                dGridDetails.Columns[0].Frozen = true;
                dGridDetails.Columns[1].Frozen = true;
                dGridDetails.Columns[2].Frozen = true;

                DateTime D1 = Convert.ToDateTime("1/" + lstMonth.SelectedValue + "/" + txtYear.Text);
                DateTime D2 = new DateTime();
                if (Convert.ToInt32(lstMonth.SelectedValue) != 12)
                {
                    D2 = Convert.ToDateTime("1/" + (Convert.ToInt16(lstMonth.SelectedValue.ToString()) + 1) + "/" + txtYear.Text);
                }
                if (lstMonth.SelectedIndex != -1)
                    lblMonth.Text = (lstMonth.Text.ToUpper());

                if (Convert.ToInt32(lstMonth.SelectedValue) != 12)
                    No_Of_days = Convert.ToInt16((D2 - D1).TotalDays);
                else
                    No_Of_days = 31;

                int ColCount = dGridDetails.ColumnCount;
                load_Holiday_list();
                if (dGridDetails.ColumnCount != (No_Of_days + 3))
                {
                    ColCount = No_Of_days + 3;
                    for (int k = max_col_edit + 1; k < ColCount; k++)
                    {
                        dGridDetails.Columns[k].Visible = false;
                    }
                }
                init_msflex();


                if (Convert.ToInt32(txtYear.Text) == DateTime.Now.Year && Convert.ToInt32(lstMonth.SelectedValue) == DateTime.Now.Month)
                    max_col_edit = DateTime.Now.Day + 2;
                else if (Convert.ToInt32(txtYear.Text) > DateTime.Now.Year || (Convert.ToInt32(txtYear.Text) >= DateTime.Now.Year && Convert.ToInt32(lstMonth.SelectedValue) > Convert.ToInt32(DateTime.Now.Month)))
                    max_col_edit = 2;
                else
                    max_col_edit = ColCount - 1;

                for (int k = max_col_edit + 1; k < dGridDetails.ColumnCount; k++)
                {
                    dGridDetails.Columns[k].Visible = false;
                }

                create_rec_set_to_display_values();
            }
            catch (Exception ee)
            {
                //MessageBox.Show(ee.Message);
            }
        }

        public void create_rec_set_to_display_values()
        {
            int curr_row;
            int i, j;
            string tmpVal = "";
            string Ot = "";
            try
            {
                for (i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    for (j = 3; j < dGridDetails.Columns.Count; j++)
                    {
                        dGridDetails.Rows[i].Cells[j].Value = "";
                    }
                }

                DataTable tbl = General.Get_DBRec_Details("select * from Holidays where Year=" + txtYear.Text.Trim() + " and MonthId=" + lstMonth.SelectedValue + "");

                if (tbl.Rows.Count > 0)
                {
                    for (i = 0; i < tbl.Rows[0]["Holidays"].ToString().Length; i++)
                    {
                        if (Convert.ToInt16(tbl.Rows[0]["Holidays"].ToString().Substring(i, 1)) == 1)
                        {
                            chklstHoliday.SetItemChecked(i, true);
                        }
                    }
                }

                DataTable table = General.Get_DBRec_Details("select * from Attendance WHERE Year=" + txtYear.Text.Trim() + " and MonthId=" + lstMonth.SelectedValue + " AND EmpId IN (SELECT EmpId FROM STAFF WHERE DOJ<='" + (No_Of_days + "/" + lstMonth.SelectedValue + "/" + txtYear.Text) + "' and DOL>='" + (No_Of_days + "/" + lstMonth.SelectedValue + "/" + txtYear.Text) + "' or DOL is null) order by EmpId");
                if (table.Rows.Count > 0)
                {
                    curr_row = 0;
                    for (i = 0; i < table.Rows.Count; i++)
                    {
                        if (General.Chk_Rec_Exist("select * from staff where EmpId=" + table.Rows[i]["EmpId"]) == true)
                        {
                            int n = 0;
                            for (n = 0; n < 1000; n++)
                            {
                                if (Convert.ToInt32(table.Rows[i]["EmpId"]) == Convert.ToInt32(dGridDetails.Rows[curr_row].Cells[1].Value))
                                {
                                    n = 1000;
                                    for (j = 3; j <= max_col_edit; j++)
                                    {
                                        if (table.Rows[i]["LDetail"].ToString().Length >= j - 2)
                                        {
                                            if (table.Rows[i]["LDetail"].ToString().Substring(j - 3, 1) != " ")
                                            {
                                                dGridDetails.Rows[curr_row].Cells[j].Value = table.Rows[i]["LDetail"].ToString().Substring((j - 2) - 1, 1);
                                            }
                                            tmpVal = General.Str_Split_Using_Separator(table.Rows[i]["OtDetail"].ToString(), ',', (j - 3));

                                            if (tmpVal != "0")
                                                dGridDetails.Rows[curr_row + 5].Cells[j].Value = tmpVal;
                                        }
                                    }
                                    //for (j = 1; j < (max_col_edit - 2); j++)
                                    //{
                                    //    string Intime = "";
                                    //    string Outtime = "";
                                    //    int col = int.Parse(string.Concat("InOutDay", j));
                                    //    Intime = General.Str_Split_Using_Separator(table.Rows[j][col].ToString(), ',', 1);
                                    //    Outtime = General.Str_Split_Using_Separator(table.Rows[j][col].ToString(), ',', 2);
                                    //    dGridDetails.Rows[curr_row + 1].Cells[j + 2].Value = Intime;
                                    //    dGridDetails.Rows[curr_row + 2].Cells[j + 2].Value = Outtime;
                                    //}
                                }
                                curr_row = curr_row + 6;
                            }

                        }
                    }

                    int curr_row1 = 1;
                    int curr_rowwww = 0;
                    int x = 1;
                    int y = 0;

                    for (int k = 0; k < table.Rows.Count; k++)
                    {
                        string outTime = "";
                        string Breakout = "";
                        string BreakIn = "";

                        if (General.Chk_Rec_Exist("select * from staff where EmpId=" + table.Rows[k]["EmpId"]) == true)
                        {
                            int m = 0;
                            for (m = 0; m < 1000; m++)
                            {
                                if (Convert.ToInt32(table.Rows[k]["EmpId"]) == Convert.ToInt32(dGridDetails.Rows[curr_rowwww].Cells[1].Value))
                                {
                                    m = 1000;
                                    x = 1;
                                    for (y = 3; y < dGridDetails.Columns.Count - 3; y++)
                                    {
                                        string Time = "";

                                        Time = General.Retrieve_Name("Select InOutDay" + x + " from Attendance where EmpId = " + table.Rows[k]["EmpId"] + " and MonthId = " + lstMonth.SelectedValue + " and Year = " + txtYear.Text.Trim() + "");
                                        int TimeLength = Time.Length;

                                        string FirstTime = Time.Split(',')[0];
                                        dGridDetails.Rows[curr_row1].Cells[y].Value = FirstTime;


                                        if (TimeLength > 9 && TimeLength == 17)
                                        {

                                            if (Time.Split(',')[1] != "")
                                            {
                                                outTime = Time.Split(',')[1];
                                            }
                                            dGridDetails.Rows[curr_row1 + 3].Cells[y].Value = outTime;
                                        }
                                        else if (TimeLength > 9 && TimeLength == 26)
                                        {


                                            if (Time.Split(',')[1] != "")
                                            {
                                                Breakout = Time.Split(',')[1];
                                            }
                                            dGridDetails.Rows[curr_row1 + 1].Cells[y].Value = Breakout;

                                            if (Time.Split(',')[2] != "")
                                            {
                                                outTime = Time.Split(',')[2];
                                            }
                                            dGridDetails.Rows[curr_row1 + 3].Cells[y].Value = outTime;

                                        }
                                        else if (TimeLength > 9 && TimeLength == 35)
                                        {


                                            if (Time.Split(',')[1] != "")
                                            {
                                                Breakout = Time.Split(',')[1];
                                            }
                                            dGridDetails.Rows[curr_row1 + 1].Cells[y].Value = Breakout;

                                            if (Time.Split(',')[2] != "")
                                            {
                                                BreakIn = Time.Split(',')[2];
                                            }
                                            dGridDetails.Rows[curr_row1 + 2].Cells[y].Value = BreakIn;

                                            if (Time.Split(',')[3] != "")
                                            {
                                                outTime = Time.Split(',')[3];
                                            }
                                            dGridDetails.Rows[curr_row1 + 3].Cells[y].Value = outTime;

                                        }
                                        x = x + 1;
                                        //if (tmpVal != "0")


                                        Ot = (dGridDetails.Rows[curr_row1 + 4].Cells[y].Value).ToString();
                                        if (Ot == "" || Ot == "00.00")
                                        {
                                            if (FirstTime != "")
                                            {
                                                if (outTime != "")
                                                {
                                                    string ForNightOT = FirstTime.Substring(0, 2);
                                                    //string ForNightOT = (FirstTime.Length - 2);
                                                    if (Convert.ToInt32(ForNightOT) < 17)
                                                    {
                                                        var In = Convert.ToDateTime(FirstTime);
                                                        var Out = Convert.ToDateTime(outTime);
                                                        var OT = Out.Subtract(In);

                                                        string OTTime = "";
                                                        OTTime = OT.ToString();
                                                        string OtTime1 = OTTime.Split(':')[0];
                                                        string OtTime2 = OTTime.Split(':')[1];

                                                        if (Convert.ToInt32(OtTime1) > 8)
                                                        {
                                                            int OtInHrs = 0;
                                                            OtInHrs = Convert.ToInt32(OtTime1) - 8;
                                                            dGridDetails.Rows[curr_row1 + 4].Cells[y].Value = OtInHrs + "." + OtTime2;
                                                        }
                                                        else
                                                        {
                                                            dGridDetails.Rows[curr_row1 + 4].Cells[y].Value = "";
                                                        }
                                                    }
                                                    else if (Convert.ToInt32(ForNightOT) >= 17)
                                                    {
                                                        var In = Convert.ToDateTime(FirstTime);
                                                        DateTime Add = Convert.ToDateTime(outTime);
                                                        var Out = Add.AddDays(1);
                                                        Out = Convert.ToDateTime(Out);
                                                        var OT = (In.Subtract(Out));

                                                        string OTTime = "";
                                                        OTTime = OT.ToString();
                                                        string OtTime1 = (Math.Abs(Convert.ToDecimal(OTTime.Split(':')[0]))).ToString();
                                                        string OtTime2 = OTTime.Split(':')[1];

                                                        if (Convert.ToDecimal(OtTime1) > 8)//revappa
                                                        {
                                                            decimal OtInHrs = 0;//revappa
                                                            if (Convert.ToInt32(OtTime2) > 00)
                                                            {
                                                                OtInHrs = Convert.ToDecimal(OtTime1) - 8;//revappa
                                                            }
                                                            else
                                                            {
                                                                OtInHrs = Convert.ToDecimal(OtTime1) - 8;//revappa
                                                            }
                                                            //OtTime2 = Math.Abs(Convert.ToInt32(OtTime2) - 60).ToString("00");
                                                            dGridDetails.Rows[curr_row1 + 4].Cells[y].Value = OtInHrs + "." + OtTime2;
                                                        }
                                                        else
                                                        {
                                                            dGridDetails.Rows[curr_row1 + 4].Cells[y].Value = "";
                                                        }
                                                    }
                                                }
                                            }

                                        }


                                        //var In = Convert.ToDateTime(FirstTime);
                                        //var Out = Convert.ToDateTime(outTime);
                                        //var OT = Out.Subtract(In);
                                        // = dGridDetails.Rows[curr_row1].Cells[y].Value;
                                    }

                                }
                                curr_row1 = curr_row1 + 6;
                                curr_rowwww = curr_rowwww + 6;
                            }


                        }
                    }
                }
            }
            catch (Exception ee)
            {

            }
        }

        public void init_msflex()
        {
            for (int i = 0; i < dGridDetails.ColumnCount; i++)
            {
                dGridDetails.Columns[i].Visible = true;
                if (i > 2)
                {
                    dGridDetails.Columns[i].Width = 70;
                }
            }
           ClearFields();
           DataTable tbl = General.Get_DBRec_Details("select * from staff WHERE EmpId IN (SELECT EmpId FROM STAFF WHERE DOJ<='" + No_Of_days + "/" + lstMonth.SelectedValue + "/" + (txtYear.Text) + "' and DOL>='" + No_Of_days + "/" + lstMonth.SelectedValue + "/" + (txtYear.Text) + "' or DOL is null) order by EmpId");
           if (tbl.Rows.Count != 0)
           {
               int row = tbl.Rows.Count;
               for (int i = 0; i < row; i++)
               {
                   DataRow dRow;
                   dRow = AttendanceTable.NewRow();

                   dRow[37] = i + 1;
                   dRow[2] = tbl.Rows[i]["EmpId"].ToString();
                   dRow[0] = tbl.Rows[i]["EmpName"].ToString();
                   AttendanceTable.Rows.Add(dRow);

                   dRow = AttendanceTable.NewRow();
                   dRow[0] = "IN";
                   AttendanceTable.Rows.Add(dRow);

                   //addedd by pavan
                   dRow = AttendanceTable.NewRow();
                   dRow[0] = "BREAKOUT";
                   AttendanceTable.Rows.Add(dRow);


                   dRow = AttendanceTable.NewRow();
                   dRow[0] = "BREAKIN";
                   AttendanceTable.Rows.Add(dRow);
                   //end by p

                   dRow = AttendanceTable.NewRow();
                   dRow[0] = "OUT";
                   AttendanceTable.Rows.Add(dRow);

                   dRow = AttendanceTable.NewRow();
                   dRow[0] = "OT";
                   AttendanceTable.Rows.Add(dRow);

                   dGridDetails.DataSource = AttendanceTable;
               }
           }
            else
               MessageBox.Show(Form.ActiveForm,"No Staff List available!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1 );
        }

        

        private void chklstHoliday_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            string s = "";          
                   
            if (Convert.ToInt32(e.Index) <= (max_col_edit - 2))
            {
                if (e.NewValue == CheckState.Checked)
                    s = "H";
                else
                    s = "";

                for (int i = 0; i < dGridDetails.RowCount; )
                {
                    int tmp = Convert.ToInt16(e.Index);
                    tmp = tmp + 3;
                    dGridDetails.Rows[i].Cells[tmp].Value = s;
                    i = i + 6;
                }              
            }
        }

        private void dGridDetails_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dGridDetails.CurrentCell.ColumnIndex > 2 && dGridDetails.CurrentCell.ColumnIndex <= max_col_edit)
      
            for(int i = 0; i < dGridDetails.RowCount; i+=6)
            {                
                dGridDetails.Rows[i].Cells[dGridDetails.CurrentCell.ColumnIndex].Value = "P";
            }
        }

        private void dGridDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if ((dGridDetails.CurrentRow.Index % 2) == 0 && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[2].Value.ToString() == "IN")
            {
                string Intime = null;
                string Outtime = null;

                Intime = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[dGridDetails.CurrentCell.ColumnIndex].Value.ToString();
                Outtime = dGridDetails.Rows[e.RowIndex + 1].Cells[dGridDetails.CurrentCell.ColumnIndex].Value.ToString();
                if (string.IsNullOrEmpty(Intime) || string.IsNullOrEmpty(Outtime))
                {
                    lblHrs.Text = "";
                }
                else
                {
                    //lblHrs.Text = (q(Outtime - Intime)).ToString("00.00");
                    //lblHrs = msflex.TextMatrix(msflex.Row - 1, 2) + "  -Total In Out time " + "\r" + (Convert.ToDateTime(lblHrs).AddMinutes(-30)).ToString("hh:MM") + " Hrs";
                }
            }
        }


        private string get_time_diff(string Intime, string Outtime)
        {
            string tempget_time_diff = null;
            string tIn = string.Format(Intime, "HH:MM");
            string tOut = string.Format(Outtime, "HH:MM");
            TimeSpan ThePartH;
            object ThePartM = null;
           
            if (tIn.CompareTo(tOut) < 0)
            {

                //   get_time_diff = Abs(TimeValue(tOut) - TimeValue(tIn)) * 24
               // ThePartH = (long)Math.Floor((double)(Simulate.DateDiff(Simulate.DateInterval.Second, tIn, tOut) / 3600.0)); //rounded off hours
                //ThePartM = ((int)Math.Floor((double)((Simulate.DateDiff(Simulate.DateInterval.Second, tIn, tOut) - (ThePartH * 3600)) / 60))).ToString("00"); //rounded off minutes
                ////ThePartS = Int(DateDiff("s", StartD, EndD) - (ThePartH * 3600) - (ThePartM * 60)) 'rest is seconds
                //tempget_time_diff = (ThePartH.ToString() + "." + ThePartM.ToString()).ToString("00.00");
            }
            //else
            //{
            //    ThePartH = (long)Math.Floor((double)(Simulate.DateDiff(Simulate.DateInterval.Second, tIn, tOut) / 3600.0)); //rounded off hours
            //    ThePartM = ((int)Math.Floor((double)((Simulate.DateDiff(Simulate.DateInterval.Second, tIn, tOut) - (ThePartH * 3600)) / 60))).ToString("00"); //rounded off minutes
            //    //ThePartS = Int(DateDiff("s", StartD, EndD) - (ThePartH * 3600) - (ThePartM * 60)) 'rest is seconds
            //    ThePartH = 24 - Abs(ThePartH);
            //    tempget_time_diff = Abs((ThePartH.ToString() + "." + ThePartM.ToString()).ToString("00.00"));
            //    //         get_time_diff = 24 - Abs(TimeValue(tIn) - TimeValue(tOut)) * 24
            //}
            return tempget_time_diff;
        }
        
        private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            dGridDetails.EndEdit();
            e.Handled = true;
            int iRow = 0;
            int iCol = 0;
            iCol = dGridDetails.CurrentCell.ColumnIndex;
            iRow = dGridDetails.CurrentCell.RowIndex;
            
             object objcell = dGridDetails.Rows[iRow].Cells[iCol].Value;
            if((objcell)==null)
                //if (!Convert.IsDBNull(dGridDetails.Rows[iRow].Cells[iCol].Value))
                dGridDetails.Rows[iRow].Cells[iCol].Value = "";
            
            
            //allowing valid keyascii, if not valid set keyascii =0

            //written by Pavan
            if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["EmpName"].Value.ToString() == "IN") //row to enter IN
            {
                if (e.KeyChar > 47 && e.KeyChar < 59 || e.KeyChar == 32)
                {
                    string currentcell = "";
                    currentcell = dGridDetails.Rows[iRow].Cells[iCol].Value.ToString() + (char)e.KeyChar;
                    dGridDetails.CurrentCell.Value = currentcell;
                }
            }

            if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["EmpName"].Value.ToString() == "OUT") //row to enter OUT
            {
                if (e.KeyChar > 47 && e.KeyChar < 59 || e.KeyChar == 32)
                {
                    string currentcell = "";
                    currentcell = dGridDetails.Rows[iRow].Cells[iCol].Value.ToString() + (char)e.KeyChar;
                    dGridDetails.CurrentCell.Value = currentcell;
                }
            }

            if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["EmpName"].Value.ToString() == "BREAKOUT") //row to enter BREAKOUT
            {
                if (e.KeyChar > 47 && e.KeyChar < 59 || e.KeyChar == 32)
                {
                    string currentcell = "";
                    currentcell = dGridDetails.Rows[iRow].Cells[iCol].Value.ToString() + (char)e.KeyChar;
                    dGridDetails.CurrentCell.Value = currentcell;
                }
            }

            if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["EmpName"].Value.ToString() == "BREAKIN") //row to enter BREAKIN
            {
                if (e.KeyChar > 47 && e.KeyChar < 59 || e.KeyChar == 32)
                {
                    string currentcell = "";
                    currentcell = dGridDetails.Rows[iRow].Cells[iCol].Value.ToString() + (char)e.KeyChar;
                    dGridDetails.CurrentCell.Value = currentcell;
                }
            }
            //end pavan
            
            if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["EmpName"].Value.ToString() == "OT")
            {

                if (e.KeyChar > 47 && e.KeyChar < 58 || e.KeyChar == 8 || e.KeyChar == 46)
                {
                    if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells[dGridDetails.CurrentCell.ColumnIndex].ToString().IndexOf(".") + 1 > 0 && e.KeyChar == 46)
                    {
                        e.KeyChar = (char)0;
                    }
                }
                else
                {
                    e.KeyChar = (char)0;
                }
            }
            else
            {
                //INSTANT C# NOTE: The following VB 'Select Case' included either a non-ordinal switch expression or non-ordinal, range-type, or non-constant 'Case' expressions and was converted to C# 'if-else' logic:
                //			Select Case KeyAscii
                //ORIGINAL LINE: Case vbKeyP, vbKeyL, vbKeyA, vbKeyN, vbKeyH, vbKeyM, vbKeySpace, vbKeyBack
                //if ((e.KeyChar == vbKeyP) || (e.KeyChar == vbKeyL) || (e.KeyChar == vbKeyA) || (e.KeyChar == vbKeyN) || (e.KeyChar == vbKeyH) || (e.KeyChar == vbKeyM) || (e.KeyChar == vbKeySpace) || (e.KeyChar == vbKeyBack))
                if ((e.KeyChar == 80) || (e.KeyChar == 76) || (e.KeyChar == 65) || (e.KeyChar == 78) || (e.KeyChar == 72) || (e.KeyChar == 77) || (e.KeyChar == 32) || (e.KeyChar == 8))
                {
                }
                //ORIGINAL LINE: Case 112, 108, 97, 110, 104, 109
                else if ((e.KeyChar == 112) || (e.KeyChar == 108) || (e.KeyChar == 97) || (e.KeyChar == 110) || (e.KeyChar == 104) || (e.KeyChar == 109) || (e.KeyChar == 99) || (e.KeyChar == 98) || (e.KeyChar == 115) || (e.KeyChar == 114))
                {
                    int tmp;
                    tmp = Convert.ToInt32(e.KeyChar) - 32;
                    e.KeyChar = (char)tmp;
                }
                //ORIGINAL LINE: Case Else
                else
                {
                    e.KeyChar = (char)0;
                    //frmAttendanceDate.Left = 3500;
                    //frmAttendanceDate.Top = 1800;
                    //frmAttendanceDate.Show vbModal;
                }
            }
            //writing the keyascii value into the existing value of msflex (in current cell)
            if (e.KeyChar == 8)
            {
                string dele = dGridDetails.Rows[iRow].Cells[iCol].Value.ToString();
                if (!(string.IsNullOrEmpty(dele)))
                {
                    dGridDetails.Rows[iRow].Cells[iCol].Value = dele.Substring(0, dele.Length - 1);
                }
                e.KeyChar = (char)0;
            }
            else if (e.KeyChar == 13)
            {
                if (dGridDetails.CurrentCell.ColumnIndex < max_col_edit)
                {
                    dGridDetails.CurrentCell = dGridDetails[iCol + 1, iRow]; //(int)dGridDetails.CurrentCell.ColumnIndex + 1;
                }
                else if (dGridDetails.CurrentCell.RowIndex < dGridDetails.RowCount - 1)
                {
                    dGridDetails.CurrentCell = dGridDetails["EmpName", iRow + 1];
                    //dGridDetails.CurrentCell.ColumnIndex = 3;
                }
                
            }
            else if (e.KeyChar != 0)

                if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["EmpName"].Value.ToString() == "OT") //row to enter OT
                {
                    string currentcell = "";
                    currentcell = dGridDetails.Rows[iRow].Cells[iCol].Value.ToString() + (char)e.KeyChar;
                    dGridDetails.CurrentCell.Value = currentcell;

                    //TO CHECK THE VALUE WHETHER EXCEEDING 24 HRS OR NOT
                    if (dGridDetails[iCol, iRow - 1].ToString() == "P")
                    {
                        if ((Convert.ToInt32(dGridDetails.CurrentCell.Value) + 8) > 24) // P + OT hrs <> 24
                        {
                            MessageBox.Show(Form.ActiveForm, "Total hours exceeding 24 !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            //code to backspace by the system

                            dGridDetails.CurrentCell.Value = currentcell.Substring(0, currentcell.Length - 1);
                            dGridDetails.Focus();
                        }
                    }
                    else if (dGridDetails[iCol, iRow - 1].ToString() == "N") // N + OT hrs <> 24
                    {
                        if ((Convert.ToInt32(dGridDetails.CurrentCell.Value) + 4) > 24) // P + OT hrs <> 24
                        {
                            MessageBox.Show(Form.ActiveForm, "Total hours exceeding 24 !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            //code to backspace by the system
                            dGridDetails.CurrentCell.Value = currentcell.Substring(0, currentcell.Length - 1);
                            dGridDetails.Focus();
                        }
                    }
                    else
                    {
                        if (Convert.ToDouble(dGridDetails.Rows[iRow].Cells[iCol].Value) > 24)
                        //dGridDetails.CurrentCell.Value = dGridDetails[iCol, iRow].Value;
                        //if (Convert.ToInt32(dGridDetails.CurrentCell.Value) > 24)
                        //if (Convert.ToInt32(dGridDetails[iCol, iRow].ToString()) > 24)
                        {
                            MessageBox.Show(Form.ActiveForm, "Total hours exceeding 24 !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            //code to backspace by the system
                            dGridDetails.CurrentCell.Value = currentcell.Substring(0, currentcell.Length - 1);
                            dGridDetails.Focus();
                        }
                    }

                    //to instruct the user that system will take max. 2 decimal places
                    //logic              (length of text - position of ".") always gives no. of digits in decimal places
                    //e.g.   1.34   =>   (   4           -    2           )    Ans: 2   OK
                    //e.g.   1.345  =>   (   5           -    2           )    Ans: 3   Three decimal places so warn the user that system will round it off
                    //so if user tries to type the third decimal place system will erase it after warning
                    if (currentcell.Length - (currentcell.IndexOf(".") + 1) > 2)
                    {
                        MessageBox.Show(Form.ActiveForm, "You are allowed only for 2 decimal places!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        //code to backspace by the system
                        dGridDetails.CurrentCell.Value = currentcell.Substring(0, currentcell.Length - 1);
                        dGridDetails.Focus();
                    }
                }
                else //row to enter the attendance
                {
                    dGridDetails.CurrentCell.Value = Convert.ToChar(e.KeyChar).ToString();
                    if (dGridDetails.CurrentCell.Value.ToString() == "P")
                    {
                        if ((Convert.ToInt32( General.Val(dGridDetails[iCol, iRow + 5].Value.ToString())) + 8) > 24)
                        {
                            MessageBox.Show(Form.ActiveForm, " 'P' and OT hours exceed 24!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            dGridDetails.CurrentCell.Value = "";
                            dGridDetails.Focus();
                        }
                    }
                    else if (dGridDetails.CurrentCell.Value.ToString() == "N")
                    {
                        if ((Convert.ToInt32(dGridDetails[iCol, iRow + 5].Value.ToString()) + 4) > 24)
                        {
                            MessageBox.Show(Form.ActiveForm, " 'N' and OT hours exceed 24!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            dGridDetails.CurrentCell.Value = "";
                            dGridDetails.Focus();
                        }
                    }
                }



           
        }

        private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
        //    dGridDetails.EndEdit();
            TextBox txt = e.Control as TextBox;
            
            if (txt != null)
            {
                txt.KeyPress += new KeyPressEventHandler(dGridDetails_KeyPress);
            }
           
        }

       
        private void btnAdd_Click(object sender, EventArgs e)
        {
            //FrmDevice chFrmDev = new FrmDevice();
            //chFrmDev.ShowDialog(this);
            //lstMonth_Click(sender, e);
            funSave();
            lstMonth_Click(sender,e);
        }

        private void funSave()
        {
            

            clsAttendance objAttendance = new clsAttendance();
            clsVAttendance objVAttendance = new clsVAttendance();
            try
            {
                if (max_col_edit > 2) //SINCE MAX_COL_EDIT=2 WILL NOT ALLOW TO EDIT AT ALL therefore null string saving will give error
                {
                    string strr = null;
                    int i = 0;
                    int j = 0;
                    int k = 0;
                    string Lstr = null;
                    string OTstr = null;
                    string HoliStr = null;
                    string InTime = null;
                    string OutTime = null;
                    string BreakOut = null;
                    string BreakIn = null;

                    if (lstMonth.Text == "February")
                        for (j = 3; j < dGridDetails.Columns.Count - 3; j++)
                        {
                            if (chklstHoliday.GetItemChecked(j - 3) == false)
                            {
                                HoliStr = HoliStr + "0";
                            }
                            else
                            {
                                HoliStr = HoliStr + "1";
                            }
                        }
                    else
                        for (j = 3; j < dGridDetails.Columns.Count - 1; j++)
                        {
                            if (chklstHoliday.GetItemChecked(j - 3) == false)
                            {
                                HoliStr = HoliStr + "0";
                            }
                            else
                            {
                                HoliStr = HoliStr + "1";
                            }
                        }

                    //================Code Commented because it was not saving Records of February========
                    //for (j = 3; j < dGridDetails.Columns.Count - 1; j++)
                    //{
                    //    if (chklstHoliday.GetItemChecked(j - 3) == false)
                    //    {
                    //        HoliStr = HoliStr + "0";
                    //    }
                    //    else
                    //    {
                    //        HoliStr = HoliStr + "1";
                    //    }
                    //}
                    //================Code Commented because it was not saving Records of February=========

                    for (i = 1; i < dGridDetails.Rows.Count; i += 6)//6 by pavan//it was 4
                    {
                      
                        Lstr = "";
                        OTstr = "";
                        for (j = 3; j <= max_col_edit; j++)
                        {

                            if (dGridDetails[j, i - 1].Value == null)
                                dGridDetails[j, i - 1].Value = "";

                            if (dGridDetails[j, i - 1].Value.ToString() != "")
                            {
                                Lstr = Lstr + dGridDetails[j, i - 1].Value.ToString(); //to copy the leave character
                            }
                            else
                            {
                                Lstr = Lstr + " ";
                            }
                            //to gather OTstring as same and add one comma

                            //to get col header
                            string ColHeader = "";
                            ColHeader = dGridDetails.Columns[j].HeaderText;

                        

                            if (dGridDetails[j, i].Value == null || dGridDetails[j, i].Value.ToString() == "")
                                dGridDetails[j, i].Value = "00:00:00";//changed here
                            InTime = InTime + (dGridDetails[j, i].Value) ;

                            if (dGridDetails[j, i + 1].Value == null || dGridDetails[j, i + 1].Value.ToString() == "")
                                dGridDetails[j, i + 1].Value = "00:00:00";
                            BreakOut = BreakOut + (dGridDetails[j, i + 1].Value);

                            if (dGridDetails[j, i + 2].Value == null || dGridDetails[j, i + 2].Value.ToString() == "")
                                dGridDetails[j, i + 2].Value = "00:00:00";
                            BreakIn = BreakIn + (dGridDetails[j, i + 2].Value);

                            if (dGridDetails[j, i + 3].Value == null || dGridDetails[j, i + 3].Value.ToString() == "")
                                dGridDetails[j, i + 3].Value = "00:00:00";
                            OutTime = OutTime + (dGridDetails[j, i + 3].Value);

                           
                            int EmpId1 = Convert.ToInt32(dGridDetails[1 , k].Value);


                            //if (InTime != "00:00:00")
                            //{
                            //    string InTimeToSave = InTime;
                            //}
                            //if (OutTime != "00:00:00")
                            //{
                            //    string OutTimeToSave = OutTime;
                            //}


                            string Concat = "";
                            //Concat = InTime + "," + BreakOut + "," + BreakIn + "," + OutTime;

                            
                            if (InTime != "00:00:00")
                                Concat = Concat + InTime;
                            if (BreakOut != "00:00:00")
                                Concat = Concat + "," + BreakOut;
                            if(BreakIn != "00:00:00")
                                Concat = Concat + "," + BreakIn;
                            if (OutTime != "00:00:00")
                                Concat = Concat + "," + OutTime;


                            string tQuery = "";
                            tQuery = "";
                            General.Insert_Update_Delete("Update Attendance Set InOutDay" + ColHeader + " = '" + Concat + "' where EmpId = " + EmpId1 + " and MonthId = " + Convert.ToInt32(lstMonth.SelectedValue) + " and year = " + Convert.ToInt32(txtYear.Text) + " ");

                            var InForCalc = Convert.ToDateTime(InTime);
                            var OutForCalc = Convert.ToDateTime(OutTime);
                            string In = Convert.ToString(InTime);
                            string Out = Convert.ToString(OutTime);
                            string ForNightOT = In.Substring(0, 2);
                            
                            //if (Convert.ToInt32(ForNightOT) < 17)
                            //{
                            //    var In1 = Convert.ToDateTime(InForCalc);
                            //    var Out1 = Convert.ToDateTime(OutForCalc);
                            //    var OT = Out1.Subtract(In1);

                            //    string OTTime = "";
                            //    OTTime = OT.ToString();
                            //    string OtTime1 = OTTime.Split(':')[0];
                            //    string OtTime2 = OTTime.Split(':')[1];

                            //    if (Convert.ToInt32(OtTime1) > 8)
                            //    {
                            //        int OtInHrs = 0;
                            //        OtInHrs = Convert.ToInt32(OtTime1) - 8;
                            //        dGridDetails[j, i + 4].Value = OtInHrs + "." + OtTime2;
                            //    }
                            //    else
                            //    {
                            //        dGridDetails[j, i + 4].Value = "";
                            //    }
                            //}
                            //else if (Convert.ToInt32(ForNightOT) >= 17)
                            //{
                            //    var In1 = Convert.ToDateTime(InForCalc);
                            //    DateTime Add = Convert.ToDateTime(OutForCalc);
                            //    var Out2 = Add.AddDays(1);
                            //    Out2 = Convert.ToDateTime(Out2);
                            //    var OT = (In1.Subtract(Out2));

                            //    string OTTime = "";
                            //    OTTime = OT.ToString();
                            //    string OtTime1 = (Math.Abs(Convert.ToDecimal(OTTime.Split(':')[0]))).ToString();
                            //    string OtTime2 = OTTime.Split(':')[1];

                            //    if (Convert.ToInt32(OtTime1) > 8)
                            //    {
                            //        int OtInHrs = 0;
                            //        if (Convert.ToInt32(OtTime2) > 00)
                            //        {
                            //            OtInHrs = Convert.ToInt32(OtTime1) - 8;
                            //        }
                            //        else
                            //        {
                            //            OtInHrs = Convert.ToInt32(OtTime1) - 8;
                            //        }
                            //        //OtTime2 = Math.Abs(Convert.ToInt32(OtTime2) - 60).ToString("00");
                            //        dGridDetails[j, i + 4].Value = OtInHrs + "." + OtTime2;
                            //    }
                            //    else
                            //    {
                            //        dGridDetails[j, i + 4].Value = "";
                            //    }
                            //}
                            //var OT = Out.Subtract(In);
                            ////Below code is removed for Accurate bcz they dont use Attendance device
                            //string OTTime = "";
                            //OTTime = OT.ToString();
                            //string OtTime1 = OTTime.Split(':')[0];
                            //string OtTime2 = OTTime.Split(':')[1];

                            //if (Convert.ToInt32(OtTime1) > 8)
                            //{
                            //    int OtInHrs = 0;
                            //    OtInHrs = Convert.ToInt32(OtTime1) - 8;
                            //    dGridDetails[j, i + 4].Value = OtInHrs + "." + OtTime2;
                            //}
                            //else
                            //{
                            //    dGridDetails[j, i + 4].Value = "";
                            //}
                            //Above code is removed for Accurate bcz they dont use Attendance device
                            
                          
                            if (dGridDetails[j, i + 4].Value == null || dGridDetails[j, i + 4].Value == "")
                                dGridDetails[j, i + 4].Value = 0;
                            OTstr = OTstr + (dGridDetails[j, i + 4].Value) + ",";
                           
                            Concat = "";
                            InTime = "";
                            BreakOut = "";
                            BreakIn = "";
                            OutTime = "";


                            //var FT1 = Convert.ToDateTime(FirstTime);  //FT = firsttime
                            //var ST2 = Convert.ToDateTime(SecondTime);  //ST = Second Time
                            //var TT3 = Convert.ToDateTime(ThirdTime);  // TT = third time
                            //var FoT4 = Convert.ToDateTime(FourthTime);  // FoT= Fourth Time

                            ////var dateOne1 = Convert.ToDateTime(tmpdate);

                            ////var dateTwo2 = Convert.ToDateTime(Date1);

                            ////var diff = dateTwo2.Subtract(dateOne1);

                            //var diff1 = ST2.Subtract(FT1);  //Difference between lunch and starting of the day(first entry(InTime))//5

                            //var diff2 = TT3.Subtract(ST2); 









                        }
                        k = k + 6;
                        //TO TRUNCATE THE LAST COMMA IN THE OTstr
                        if (OTstr.Length > 1)
                        {
                            OTstr = OTstr.Substring(0, OTstr.Length - 1);
                        }

                        strr = "select * from Attendance where  Year=" + Convert.ToInt32(txtYear.Text.Trim(' ')) + " and MonthId=" + Convert.ToInt32(lstMonth.SelectedValue) + " and EmpId=" + Convert.ToInt32(dGridDetails[1, i - 1].Value);
                        DataTable Table1 = General.Get_DBRec_Details(strr);

                        //.Fields("SlNo") = Val(msflex.TextMatrix(i, 0))
                        objVAttendance.Year = Convert.ToInt32(txtYear.Text);
                        objVAttendance.EmpId = Convert.ToInt32(dGridDetails[1, i - 1].Value);
                        objVAttendance.MonthId = Convert.ToInt32(lstMonth.SelectedValue); //(lstMonth.SelectedIndex);                        
                        objVAttendance.LDetail = Lstr;
                        objVAttendance.OtDetail = OTstr;
                        objVAttendance.CompanyId = Variabl.gCompanyId;
                        //INSTANT C# TODO TASK: There is no C# equivalent to VB's implicit 'once only' variable initialization within loops:
                        //                           int b;
                        //                           string Intime = null;
                        //                           string Outtime = null;
                        //                           string TotTime = null;
                        //                           string LateBy = null;
                        //                           string LateByIn = null;
                        //                            for (b = 1; b <= max_col_edit - 2; b++)
                        //                            {

                        //                                Intime = Convert.ToString(msflex.TextMatrix(i + 1, b + 2)).Trim(' ');
                        //                                Outtime = Convert.ToString(msflex.TextMatrix(i + 2, b + 2)).Trim(' ');
                        ////                                    .Fields("InOutDay" & b) = Intime & "," & Outtime

                        //                                if (string.IsNullOrEmpty(Intime) || string.IsNullOrEmpty(Outtime))
                        //                                {
                        //                                    clsobj.tmp_Rec.Fields("InOutDay" + b) = Intime + "," + Outtime;
                        //                                }
                        //                                else
                        //                                {

                        //                                    TotTime = Abs(get_time_diff(Intime, Outtime)).ToString("00.00");
                        //                                    //TotTime = Format(TimeSerial(TotTime, -30, 0), "hh:MM")
                        //                                    TotTime = (Convert.ToDateTime(TotTime).AddMinutes(-30)).ToString("hh:MM");
                        //                                    LateByIn = Intime.ToString("hh:mm:ss");
                        //                                     //LateByIn > New TimeSpan(8, 0, 0) Andalso  LateByIn < New TimeSpan(20, 0, 0)=true
                        //                                    //If (LateByIn > "8:00:00" And LateByIn < "20:00:00") = True Then
                        ////                                        If Format(LateByIn, "AM/PM") = "AM" Then
                        //                                        if (InRange(Convert.ToDateTime(LateByIn), Convert.ToDateTime("8:00:00"), Convert.ToDateTime("14:00:00")) == true)
                        //                                        {
                        ////                                            If (LateByIn > "8:00:00") And (LateByIn < "14:00:00") = True Then
                        //                                            LateBy = DurationStr("8:00:00", LateByIn);
                        ////                                               LateBy = Format(TimeSerial(LateBy, -10, 0), "hh:MM")
                        //                                        }
                        //                                        else if (InRange(Convert.ToDateTime(LateByIn), Convert.ToDateTime("20:00:00"), Convert.ToDateTime("23:00:00")) == true)
                        //                                        {
                        //                                        //'ElseIf (LateByIn > "20:00:00") And (LateByIn < "23:00:00") = True Then
                        //                                            LateBy = DurationStr("20:00:00", LateByIn);
                        ////                                            LateBy = Format(TimeSerial(LateBy, -10, 0), "hh:MM")
                        //                                        }
                        //                                        else
                        //                                        {
                        //                                            LateBy = "00:00:00";
                        //                                        }
                        ////                                        End If
                        //                                    clsobj.tmp_Rec.Fields("InOutDay" + b) = Intime + "," + Outtime + "," + TotTime + "," + LateBy;
                        //                                }
                        //                                if (clsobj.tmp_Rec.Fields("InOutDay" + b) == ",")
                        //                                {
                        //                                    clsobj.tmp_Rec.Fields("InOutDay" + b) = " ";
                        //                                }
                        //                            }
                        bool save = General.Chk_Rec_Exist("select * from Attendance where  Year=" + Convert.ToInt32(txtYear.Text.Trim(' ')) + " and MonthId=" + Convert.ToInt32(lstMonth.SelectedValue) + " and EmpId=" + Convert.ToInt32(dGridDetails[1, i - 1].Value) + "");
                        if (objAttendance.SaveAttendance(objVAttendance, save) == false)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                           
                            return;
                        }
                    }

                    //code to add the values of holidays
                    strr = "select * from Holidays where Year=" + Convert.ToInt32(txtYear.Text.Trim(' ')) + " and MonthId=" + Convert.ToInt32(lstMonth.SelectedValue);
                    DataTable TableHoliday = General.Get_DBRec_Details(strr);
                    if (TableHoliday.Rows.Count == 0)
                    {
                        //clsobj.tmp_Rec.Fields("Year") = Simulate.Val(txtyear.Text.Trim(' '));
                        //clsobj.tmp_Rec.Fields("MonthId") = lstMonth.ItemData(lstMonth.ListIndex);
                        //clsobj.tmp_Rec.AddNew;

                        string tQuery = "INSERT INTO Holidays (Year,MonthId) VALUES " +
                                      "(" + Convert.ToInt32(txtYear.Text.Trim(' ')) + "," + Convert.ToInt32(lstMonth.SelectedValue) + ")";
                        General.Insert_Update_Delete(tQuery);
                    }
                    General.Insert_Update_Delete("update Holidays set Holidays = '" + HoliStr + "' where Year=" + Convert.ToInt32(txtYear.Text.Trim(' ')) + " and MonthId=" + Convert.ToInt32(lstMonth.SelectedValue) + "");
                    MessageBox.Show(Form.ActiveForm, "Data Stored Successfully .", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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

        private void dGridDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["EmpName"].Value == "OUT" || dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["EmpName"].Value == "IN" ||dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["EmpName"].Value == "BREAKIN"|| dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["EmpName"].Value == "BREAKOUT")
            {
                string Time = "";
                
               
                int columnIndex = dGridDetails.CurrentCell.ColumnIndex;
                int rowIndex = dGridDetails.CurrentCell.RowIndex;
                int Length = 0;

                if (dGridDetails.Rows[rowIndex].Cells[columnIndex].Value != null )
                {
                    Time = dGridDetails.Rows[rowIndex].Cells[columnIndex].Value.ToString();
                    Length = Time.Length;
                }

                if (Length > 7)
                {
                    int FirstTime = Convert.ToInt32(Time.Split(':')[0]);
                    int FLength = FirstTime.ToString().Length;

                    int SecondTime = Convert.ToInt32(Time.Split(':')[1]);
                    int SLength = SecondTime.ToString().Length;

                    int ThirdTime = Convert.ToInt32(Time.Split(':')[2]);
                    int TLength = ThirdTime.ToString().Length;


                    if (FirstTime > 23)
                    {
                        MessageBox.Show(Form.ActiveForm, "Please Enter The Time In valid Format :: HH:MM:SS ...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        dGridDetails.Rows[rowIndex].Cells[columnIndex].Value = "23:59:59";
                        return;
                    }
                    if (FLength > 2)
                    {
                        MessageBox.Show(Form.ActiveForm, "Please Enter The Time In valid Format :: HH:MM:SS ...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        dGridDetails.Rows[rowIndex].Cells[columnIndex].Value = "12:00:00";
                        return;
                    }
                    if (SecondTime > 60)
                    {
                        MessageBox.Show(Form.ActiveForm, "Please Enter The Time In valid Format :: HH:MM:SS ...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        dGridDetails.Rows[rowIndex].Cells[columnIndex].Value = "12:00:00";
                        return;
                    }
                    if (SLength > 2)
                    {
                        MessageBox.Show(Form.ActiveForm, "Please Enter The Time In valid Format :: HH:MM:SS ...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        dGridDetails.Rows[rowIndex].Cells[columnIndex].Value = "12:00:00";
                        return;
                    }
                    if (ThirdTime > 60)
                    {
                        MessageBox.Show(Form.ActiveForm, "Please Enter The Time In valid Format :: HH:MM:SS ...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        dGridDetails.Rows[rowIndex].Cells[columnIndex].Value = "12:00:00";
                        //dGridDetails.Row.Cells[columnIndex].BackColor = Color.Azure;
                        //dGridDetails.Focus();
                        //dGridDetails.CurrentCell = dGridDetails[dGridDetails.CurrentCell.ColumnIndex + 1, dGridDetails.CurrentCell.RowIndex];
                        //dGridDetails.ForeColor = System.Drawing.Color.Black;
                        return;
                    }


                    if (TLength > 2)
                    {
                        MessageBox.Show(Form.ActiveForm, "Please Enter The Time In valid Format :: HH:MM:SS... ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        dGridDetails.Rows[rowIndex].Cells[columnIndex].Value = "12:00:00";
                        return;
                    }
                }
                else
                {
                    if (dGridDetails.Rows[rowIndex].Cells[columnIndex].Value != null)
                    {
                        if (Convert.ToDecimal(dGridDetails.Rows[rowIndex].Cells[columnIndex].Value.ToString().Length) > 0 || dGridDetails.Rows[rowIndex].Cells[columnIndex].Value.ToString() != "")
                        {
                            MessageBox.Show(Form.ActiveForm, "Please Enter The Time In valid Format :: HH:MM:SS... ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            dGridDetails.Rows[rowIndex].Cells[columnIndex].Value = "12:00:00";
                        }
                    }
                    return;
                }
            }
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            //DialogResult res;           
            //res = MessageBox.Show(Form.ActiveForm, "Have you allocated the Shif? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            //if (res == DialogResult.Yes)
            //{
            //    btnDownload.Text = "Wait";
            //    Cursor = Cursors.WaitCursor;
            //    btnDownload.Refresh();
            //    FrmDevice chFrmDev = new FrmDevice();
            //    chFrmDev.ShowDialog(this);
            //    lstMonth_Click(sender, e);
            //    btnDownload.Text = "Download From Device";
            //    btnDownload.Refresh();
            //    Cursor = Cursors.Default;
            //}
            //else
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please allocate the shift and then download the data", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //}
        }

        private void dGridDetails_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["EmpName"].Value.ToString() == "OUT" & dGridDetails.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString()!="")  //OT Calculation
            {
                //Calculate OT  //Jagannath
                int ShiftId = 0;
                DateTime ShiftStartTime,AttStartTime;
                DateTime ShiftEndTime,AttEndTime;
                DateTime AttDate;
                TimeSpan AttDuration,OTHrs,ShiftDuration;
                int OTGraceMins;

                CultureInfo ciCurr = CultureInfo.CurrentCulture;
                AttDate = DateTime.ParseExact(Convert.ToInt16(lstMonth.SelectedValue).ToString("00") + "/" + Convert.ToInt16(dGridDetails.Columns[dGridDetails.CurrentCell.ColumnIndex].HeaderText).ToString("00")  + "/" + txtYear.Text, "MM/d/yyyy", ciCurr);
                int WeekNum = ciCurr.Calendar.GetWeekOfYear(AttDate, CalendarWeekRule.FirstFullWeek, DayOfWeek.Monday);
                ShiftId = General.Retrieve_Id("Select Week" + WeekNum + " from ShiftAllocation Where EmpId = " + Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index-4].Cells[1].Value));
                ShiftStartTime = DateTime.ParseExact(AttDate.ToString("MM/dd/yyyy") + " " + General.Retrieve_Date("Select ShiftStartTime from Shift Where ShiftId = " + ShiftId).ToString("HH:mm:ss"),"MM/dd/yyyy HH:mm:ss",ciCurr);
                AttStartTime = DateTime.ParseExact(AttDate.ToString("MM/dd/yyyy") + " " + Convert.ToDateTime(dGridDetails.Rows[dGridDetails.CurrentRow.Index - 3].Cells[e.ColumnIndex].Value).ToString("HH:mm:ss"), "MM/dd/yyyy HH:mm:ss", ciCurr);
                ShiftEndTime = DateTime.ParseExact(AttDate.ToString("MM/dd/yyyy") + " " + General.Retrieve_Date("Select ShiftEndTime from Shift Where ShiftId = " + ShiftId).ToString("HH:mm:ss"), "MM/dd/yyyy HH:mm:ss", ciCurr);
                AttEndTime = DateTime.ParseExact(AttDate.ToString("MM/dd/yyyy") + " " + Convert.ToDateTime(dGridDetails.Rows[e.RowIndex].Cells[e.ColumnIndex].Value).ToString("HH:mm:ss"), "MM/dd/yyyy HH:mm:ss", ciCurr);
                if (ShiftEndTime < ShiftStartTime)
                {
                    ShiftEndTime = DateTime.ParseExact(AttDate.AddDays(1).ToString("MM/dd/yyyy") + " " + General.Retrieve_Date("Select ShiftEndTime from Shift Where ShiftId = " + ShiftId).ToString("HH:mm:ss"), "MM/dd/yyyy HH:mm:ss", ciCurr);
                    AttEndTime = DateTime.ParseExact(AttDate.AddDays(1).ToString("MM/dd/yyyy") + " " + Convert.ToDateTime(dGridDetails.Rows[e.RowIndex].Cells[e.ColumnIndex].Value).ToString("HH:mm:ss"), "MM/dd/yyyy HH:mm:ss", ciCurr);
                }
                OTGraceMins = General.Retrieve_Id("Select OtGraceMins from MiscMore Where CompanyId = " + Variabl.gCompanyId);
                AttDuration = AttEndTime - AttStartTime;
                ShiftDuration = ShiftEndTime - ShiftStartTime;
                OTHrs = new TimeSpan(0, 0, 0);
                if (AttDuration.Subtract(ShiftDuration) >= new TimeSpan(1, 0, 0))
                {
                    OTHrs = AttDuration.Subtract(ShiftDuration);
                    OTHrs = OTHrs.Add(new TimeSpan(0, OTGraceMins, 0));
                }

                dGridDetails.Rows[e.RowIndex + 1].Cells[e.ColumnIndex].Value = Math.Truncate(OTHrs.TotalHours);
                //End of Calculation of OT
            }
        }

       
     
        

       

       
        
        

      
       

       
        

      

      

       
        

       




    }
}