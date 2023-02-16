using System;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class frmResourceAllocation : Form
    {
        
        public string Remarks { get; set; }
        public double TotEmp { get; set; }
        public int DepId { get; set; }
        public DateTime BookedFrom { get; set; }
        public DateTime BookedTill { get; set; }
        public DateTime maxMachineTime { get; set; }

        public string Machineid { get; set; }
        public string MachineName { get; set; }

        public frmResourceAllocation()
        {
            InitializeComponent();
        }

         

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            //Remarks = txtRemarks.Text;
            this.Close();
        }

        private void frmGridRemarks_Load(object sender, EventArgs e)
        {
            LoadDefaults();
            //if (Variabl.Add_update_row == false)
            //{
            //    cmbDepartment.SelectedValue = Variabl.gDepId;
            //    cmbDepartment_SelectionChangeCommitted(null,null);

            //}
            
        }

        private void LoadDefaults()
        {

            txtOPNo.Text = "OP -" + Variabl.gOPNO.ToString();
            MachineAllocationnew();
            if(General.Chk_Rec_Exist("select * from ppcmachinedetailes where RCPID = "+ Variabl.gRCPId + " and OPNum = " + Variabl.gOPNO + " ") == true )
            {
               DataTable MachineTab = General.Get_DBRec_Details("select * from ppcmachinedetailes where RCPID = " + Variabl.gRCPId + " and OPNum = " + Variabl.gOPNO + "");
                for(int i = 0; i< dGridDetails.RowCount;i++)
                {
                    for(int j =0; j< MachineTab.Rows.Count;j++)
                    {
                        if(MachineTab.Rows[j]["MachineId"].ToString() == dGridDetails.Rows[i].Cells["MachineId"].Value.ToString())
                        {
                            dGridDetails.Rows[i].Cells["Selected"].Value = true;
                           
                            dGridDetails.Rows[i].Cells["BookedFrom"].Value = MachineTab.Rows[j]["BookedFrom"];
                            dGridDetails.Rows[i].Cells["Qty"].Value = MachineTab.Rows[j]["Qty"];
                            dGridDetails.Rows[i].Cells["OperationTime"].Value = MachineTab.Rows[j]["OperationTime"];
                            dGridDetails.Rows[i].Cells["BookedTill"].Value = MachineTab.Rows[j]["BookedTill"];
                            break;
                        }


                    }



                }

            }
            //General.Load_Combo(cmbMachineName, " Select M.MachId,M.MachineSerialNumber from Machine M,rc_op_ref RC where RC.OP_Num = "+ Variabl.gOPNO + " and RC.RefMachineId = M.MachId order by M.MachineSerialNumber");
            


        }

        private void cmbDepartment_SelectionChangeCommitted(object sender, EventArgs e)
        {



            //double Tot_DP_Time_in_Mins;
            //double Tot_Time_in_Hrs;
            //double TOT_FilnalTime_in_Hrs;
            //int D_Pdays = (Variabl.gBookedFrom - Variabl.gBookedtill).Days;
            //DataTable Resourcedata = new DataTable();

            //int RCTemplateId = General.Retrieve_Id("Select Id from RC_Summary Where ItemId = " + Variabl.gPartIdforRoutCardPlanning);
            ////General.Retrieve_Id("Select Id from RC_Summary Where ItemId = " + Variabl.gPartIdforRoutCardPlanning);
            //double DeptWorkingHrs = General.Retrieve_Double("Select TotalAvailableResources from rcdepartment where Id = " + cmbMachineName.SelectedValue + "  ");
            // double Factor = General.Retrieve_Double("Select Factor from rcdepartment where Id = " + cmbMachineName.SelectedValue + "  ");

            //if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%CMM%'  ") == Convert.ToInt32(cmbMachineName.SelectedValue))
            //{
            //    Tot_DP_Time_in_Mins = General.Retrieve_Double("Select Sum(TotEstTime)/CMMNestingQTY  from RC_Op_Ref Where RefDepartment = " + cmbMachineName.SelectedValue + " and RefRCSummaryId = " + RCTemplateId);

            //}
            //else if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%VENDOR%'  ") == Convert.ToInt32(cmbMachineName.SelectedValue))
            //{
            //   double Tot_DP_Time_in_Days = General.Retrieve_Double("Select Sum(EstLeadDays) from RC_Op_Ref Where RefDepartment = " + cmbMachineName.SelectedValue + " and RefRCSummaryId = " + RCTemplateId);
            //    Tot_DP_Time_in_Mins = Tot_DP_Time_in_Days * 1440;
            //    D_Pdays = Convert.ToInt32(Tot_DP_Time_in_Days);

            //}
            //else
            //{
            //    Tot_DP_Time_in_Mins = General.Retrieve_Double("Select Sum(TotEstTime) from RC_Op_Ref Where RefDepartment = " + cmbMachineName.SelectedValue + " and RefRCSummaryId = " + RCTemplateId);

            //}
            //if(General.Retrieve_Id("Select Id from rcdepartment where Department Like '%VENDOR%'  ") == Convert.ToInt32(cmbMachineName.SelectedValue))
            //{
            //    Tot_Time_in_Hrs = Convert.ToDouble((Tot_DP_Time_in_Mins ) / 60);
            //    TOT_FilnalTime_in_Hrs = Math.Ceiling(Tot_Time_in_Hrs + (Tot_Time_in_Hrs * Factor));
            //    DeptWorkingHrs = TOT_FilnalTime_in_Hrs;

            //}
            //else
            //{
            //    Tot_Time_in_Hrs = Convert.ToDouble((Tot_DP_Time_in_Mins * Variabl.PartsQty) / 60);
            //    TOT_FilnalTime_in_Hrs = Math.Ceiling(Tot_Time_in_Hrs + (Tot_Time_in_Hrs * Factor));

            //}
           

            //    Resourcedata.Columns.Clear();
               
            //    Resourcedata.Columns.Add("Date");
            //    Resourcedata.Columns.Add("MachineName");
            //    Resourcedata.Columns.Add("MAchineId");
            //    Resourcedata.Columns.Add("TotalResource");
            //    Resourcedata.Columns.Add("RemainingResource");
            //    Resourcedata.Columns.Add("ResourceAllocation");
            //    Resourcedata.Columns.Add("OperationTime");
            //    Resourcedata.Columns.Add("RemainingOperationTime");
            //    Resourcedata.Columns.Add("DepartmentId");
            //    Resourcedata.Columns.Add("RCPID");

            //    DateTime NowDatetime = Variabl.gBookedtill;
            //    for (int i = 0; i <= D_Pdays; i++)
            //    {
            //        if (NowDatetime.DayOfWeek == DayOfWeek.Sunday)
            //        {
            //            NowDatetime = NowDatetime.AddDays(1);
            //        }
            //        DataRow dRow;
            //        dRow = Resourcedata.NewRow();
            //        dRow["Date"] = NowDatetime;
            //        dRow["TotalResource"] = DeptWorkingHrs;
            //        dRow["RemainingResource"] = DeptWorkingHrs;
            //        dRow["ResourceAllocation"] = 0;
            //        dRow["RemainingOperationTime"] = TOT_FilnalTime_in_Hrs;
            //        dRow["OperationTime"] = Variabl.gTotalEstTime;
            //        //dRow["DepartmentId"] = cmbMachineName.SelectedValue;
            //        dRow["RCPID"] = Variabl.gRCPId;
            //        Resourcedata.Rows.Add(dRow);
                   
            //        NowDatetime = NowDatetime.AddDays(1);
            //    }
           
            //dGridDetails.DataSource = Resourcedata;
            //dGridDetails.Columns["DepartmentId"].Visible = false;
            //dGridDetails.Columns["RCPID"].Visible = false;

        }

        public int NoOfSundays(DateTime StartDate, DateTime EndDate)
        {
            int SunCount = 0;
            if (StartDate < EndDate)
            {
                int a = 0;
                TimeSpan St_End_daysDiff = (EndDate - StartDate);
                double Tdays = St_End_daysDiff.TotalDays;
                for (int i = 0; i < Tdays; i++)
                {

                    DateTime currentDate = StartDate.AddDays(a++);
                    if (currentDate.DayOfWeek == DayOfWeek.Sunday)
                    {
                        SunCount++;
                    }

                }
                EndDate = EndDate.AddDays(SunCount);
                if (EndDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    SunCount = SunCount + 1;
                }
            }
            else if (StartDate == EndDate)
            {
                SunCount = 0;
            }
            return SunCount;
        }

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dGridDetails.Columns["Qty"].Index)
            {
                double Tot_Mc_Time_in_Mins = 0;
                double DeptWorkingHrs = 0;
                double Factor = 0;
                double Tot_Time_in_Hrs;
                double TOT_FilnalTime_in_Hrs;

                if (Convert.ToInt32(dGridDetails.CurrentRow.Cells["MachineId"].Value) == Variabl.gMachineId)
                {

                    if (Convert.ToBoolean(dGridDetails.CurrentRow.Cells["Selected"].Value) != true && ((dGridDetails.CurrentRow.Cells["Qty"].Value).ToString() == "" ? 0 : Convert.ToInt32(dGridDetails.CurrentRow.Cells["Qty"].Value)) <= 0)
                    {
                        MessageBox.Show(Form.ActiveForm, "Please Select Machine " + dGridDetails.CurrentRow.Cells["MachineName"].Value + " and Qty cannot be 0 ...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        return;
                    }

                }


                DeptWorkingHrs = General.Retrieve_Double("Select DeptWorkingHrs from rcdepartment where Department Like '%MC - SHOP%'  ");
                Factor = General.Retrieve_Double("Select Factor from rcdepartment where Department Like '%MC - SHOP%'  ");
                Tot_Mc_Time_in_Mins = General.Retrieve_Double("Select TotEstTime from RC_Op_Ref Where OP_Num = " + Variabl.gOPNO +" and RefRCSummaryId =" + Variabl.gRoutecardTempid);


                
                if (Convert.ToBoolean(dGridDetails.CurrentRow.Cells["Selected"].Value) == true)
                {
                    {
                        Tot_Time_in_Hrs = Convert.ToDouble((Tot_Mc_Time_in_Mins * Convert.ToDouble(dGridDetails.CurrentRow.Cells["Qty"].Value)) / 60);
                        TOT_FilnalTime_in_Hrs = Math.Ceiling(Tot_Time_in_Hrs + (Tot_Time_in_Hrs * Factor));
                        dGridDetails.CurrentRow.Cells["BookedTill"].Value = Convert.ToDateTime(dGridDetails.CurrentRow.Cells["BookedFrom"].Value).AddHours(TOT_FilnalTime_in_Hrs);
                        dGridDetails.CurrentRow.Cells["BookedTill"].Value = Convert.ToDateTime(dGridDetails.CurrentRow.Cells["BookedTill"].Value).AddDays(NoOfSundays(Convert.ToDateTime(dGridDetails.CurrentRow.Cells["BookedFrom"].Value), Convert.ToDateTime(dGridDetails.CurrentRow.Cells["BookedTill"].Value)));
                        TimeSpan time = (Convert.ToDateTime(dGridDetails.CurrentRow.Cells["BookedTill"].Value).Subtract(Convert.ToDateTime(dGridDetails.CurrentRow.Cells["BookedFrom"].Value)));
                        dGridDetails.CurrentRow.Cells["OperationTime"].Value = time.TotalHours;
                    }
                }
            }

            // if (e.ColumnIndex == dGridDetails.Columns["ResourceAllocation"].Index)
            //{
            //    double DeptWorkingHrs = General.Retrieve_Double("Select DeptWorkingHrs from rcdepartment where Id = " + cmbMachineName.SelectedValue + "  ");
            //    int currentrow = dGridDetails.CurrentRow.Index;
            //    if ((dGridDetails.CurrentRow.Cells["ResourceAllocation"].Value).ToString() != "")
            //    {

            //        double a = DeptWorkingHrs * Convert.ToDouble(dGridDetails.CurrentRow.Cells["ResourceAllocation"].Value);
            //        if ((Convert.ToDouble(dGridDetails.Rows[currentrow].Cells["TotalResource"].Value) - a) >= 0)
            //        {
            //            if ((Convert.ToDouble(dGridDetails.Rows[currentrow].Cells["OperationTime"].Value) - a) >= 0)
            //            {
            //                if (a <= Convert.ToDouble(dGridDetails.CurrentRow.Cells["TotalResource"].Value))
            //                {
            //                    for (int i = currentrow; i <= dGridDetails.RowCount - 2; i++)
            //                    {

            //                        dGridDetails.Rows[currentrow].Cells["RemainingResource"].Value = Convert.ToDouble(dGridDetails.Rows[currentrow].Cells["TotalResource"].Value) - a;
            //                        if ((Convert.ToDouble(dGridDetails.Rows[i].Cells["OperationTime"].Value) - a) < 0)
            //                        {
            //                            dGridDetails.Rows[i + 1].Cells["OperationTime"].Value = 0;
            //                        }
            //                        else
            //                        {
            //                            dGridDetails.Rows[i + 1].Cells["OperationTime"].Value = Convert.ToDouble(dGridDetails.Rows[i].Cells["OperationTime"].Value) - a;
            //                        }


            //                        if ((Convert.ToDouble(dGridDetails.Rows[i].Cells["OperationTime"].Value) - a) < 0)
            //                        {
            //                            dGridDetails.Rows[i].Cells["RemainingOperationTime"].Value = 0;
            //                        }
            //                        else
            //                        {
            //                            dGridDetails.Rows[i].Cells["RemainingOperationTime"].Value = Convert.ToDouble(dGridDetails.Rows[i].Cells["OperationTime"].Value) - a;
            //                        }


            //                    }
            //                }
            //            }
            //            else
            //            {
            //                MessageBox.Show(Form.ActiveForm, " Not Available...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            //            }

            //        }
            //        else
            //        {
            //            MessageBox.Show(Form.ActiveForm, "Resource Not Available...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            //        }


            //    }

            //}

        }

        private void btnAddRow_Click_1(object sender, EventArgs e)
        {
            int Sum = 0;
            
            List<DateTime> list = new List<DateTime>();

            MachineName = null;
            Machineid = null;
            for (int i = 0; i < dGridDetails.RowCount; i++)
            {
                if(Convert.ToBoolean(dGridDetails.Rows[i].Cells["Selected"].Value) == true && (dGridDetails.Rows[i].Cells["Qty"].Value).ToString() != "")
                {
                    Sum = Sum + Convert.ToInt32(dGridDetails.Rows[i].Cells["Qty"].Value);
                    list.Add(Convert.ToDateTime(dGridDetails.Rows[i].Cells["BookedTill"].Value));
                    MachineName = MachineName + ((i)< dGridDetails.RowCount-1 ?(i==0?"":","):"") + dGridDetails.Rows[i].Cells["MachineName"].Value.ToString();
                    Machineid = Machineid + ((i) < dGridDetails.RowCount - 1 ? (i == 0 ? "" : ",") : "") + dGridDetails.Rows[i].Cells["MachineId"].Value.ToString();

                }
            }
            if(Sum != Variabl.PartsQty)
            {
                MessageBox.Show(Form.ActiveForm, " sum of Qty assigned should be equal to OP qty...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
            maxMachineTime = list.Max();
            for(int i = dGridDetails.RowCount; i>0; i--)
            {
                if (Convert.ToBoolean(dGridDetails.Rows[i-1].Cells["Selected"].Value) == false)
                {
                    dGridDetails.Rows.RemoveAt(i-1);

                }
            }

      
            findOPandRemove();
            if (Variabl.EMP_ResourseDatatable == null)
            {

                Variabl.EMP_ResourseDatatable = General.Grid_to_Table(dGridDetails);
            }
            else
            {
                if (Variabl.EMP_ResourseDatatable.Columns.Contains("MachineName") == false)
                {

                    Variabl.EMP_ResourseDatatable.Columns.Add("MachineName");
                }

                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    DataRow dRow = Variabl.EMP_ResourseDatatable.NewRow();

                   

                    dRow["MachineName"] = dGridDetails.Rows[i].Cells["MachineName"].Value;
                    dRow["MachineId"] = dGridDetails.Rows[i].Cells["MachineId"].Value;
                   
                    dRow["BookedFrom"] = dGridDetails.Rows[i].Cells["BookedFrom"].Value;
                    dRow["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    dRow["OperationTime"] = dGridDetails.Rows[i].Cells["OperationTime"].Value;
                    dRow["BookedTill"] = dGridDetails.Rows[i].Cells["BookedTill"].Value;
                    dRow["DepartmentId"] = dGridDetails.Rows[i].Cells["DepartmentId"].Value;
                    dRow["RCPID"] = dGridDetails.Rows[i].Cells["RCPID"].Value;
                    dRow["OPNum"] = dGridDetails.Rows[i].Cells["OPNum"].Value;

                    Variabl.EMP_ResourseDatatable.Rows.InsertAt(dRow, Variabl.EMP_ResourseDatatable.Rows.Count);

                }

            }

            this.Close();



        }

        private void findOPandRemove()
        {
            if (Variabl.EMP_ResourseDatatable != null )
            {
                for (int i = Variabl.EMP_ResourseDatatable.Rows.Count - 1; i >= 0; i--)
                {
                    if (Variabl.EMP_ResourseDatatable.Rows[i]["OPNum"].ToString() == Variabl.gOPNO.ToString())
                    {
                        Variabl.EMP_ResourseDatatable.Rows.RemoveAt(i);
                    }
                }
            }
          

        }

        private void removerows()
        {
           for (int i = dGridDetails.Rows.Count - 1; i >= 0; i--)
            {
                string a = Convert.ToString(dGridDetails.Rows[i].Cells["OperationTime"].Value);

                if (a == "0" || a == "")
                {
                    int rowindex = dGridDetails.Rows[i].Index;
                    dGridDetails.Rows.RemoveAt(rowindex);
                }
            }
        }

        private void MachineAllocationnew()
        {
            DataTable Resourcedata = new DataTable();
            int D_Pdays = (Variabl.gBookedtill - Variabl.gBookedFrom).Days;
            Resourcedata.Columns.Add("MachineName");
            Resourcedata.Columns.Add("MachineId");
            Resourcedata.Columns.Add("BookedFrom");
            Resourcedata.Columns.Add("Qty");
            Resourcedata.Columns.Add("OperationTime");
            Resourcedata.Columns.Add("BookedTill");
            Resourcedata.Columns.Add("DepartmentId");
            Resourcedata.Columns.Add("RCPID");
            Resourcedata.Columns.Add("OPNum");



            DataRow dRow;

           Variabl.gMachineId = General.Retrieve_Id("select RefMachineId from rc_op_ref where RefRCSummaryId ="+ Variabl.gRoutecardTempid + " and OP_Num = "+Variabl.gOPNO+"");

          DataTable  Dtable = General.Get_DBRec_Details("select M.MachId,M.MachineSerialNumber from Machine M, AlternativeMachineDetails AM where AM.PrimaryMachId = " + Variabl.gMachineId + " and AM.AlternativeMachId = M.MachId");
          DataRow dr = Dtable.NewRow();
           
            dr["MachId"] = Variabl.gMachineId;
            dr["MachineSerialNumber"] = General.Retrieve_Name(" Select MachineSerialNumber from machine where MachId = "+ Variabl.gMachineId + "");
            Dtable.Rows.InsertAt(dr, 0);

            for (int i = 0; i< Dtable.Rows.Count; i++)
            {
                dRow = Resourcedata.NewRow();
                dRow["MachineId"] = Dtable.Rows[i]["MachId"];
                dRow["MachineName"] = Dtable.Rows[i]["MachineSerialNumber"];
                
                dRow["BookedFrom"] = Variabl.gBookedFrom;
                dRow["Qty"] = i == 0 ? Variabl.PartsQty:0;
                dRow["OperationTime"] = i == 0 ? Variabl.gTotalEstTime:0;
                dRow["BookedTill"] = i == 0 ? Convert.ToString(Variabl.gBookedtill):Convert.ToString(0);
                dRow["DepartmentId"] = Variabl.gDepId;
                dRow["RCPID"] = Variabl.gRCPId;
                dRow["OPNum"] = Variabl.gOPNO;


                Resourcedata.Rows.Add(dRow);
            }
           
            dGridDetails.DataSource = Resourcedata;

            dGridDetails.Columns["DepartmentId"].Visible = false;
            dGridDetails.Columns["RCPID"].Visible = false;
            dGridDetails.Columns["MachineId"].Visible = false;
            dGridDetails.Columns["OPNum"].Visible = false;


            //*******************************************************************************************
            //CheckedListBox ChkLstBox = new CheckedListBox();
            //DataTable table = new DataTable();
            //table = General.Get_DBRec_Details("select M.MachId,M.MachineSerialNumber from Machine M,AlternativeMachineDetails AM where AM.PrimaryMachId = " + cmbMachineName.SelectedValue + "  and AM.AlternativeMachId = M.MachId");

            //DataRow dr = table.NewRow();
            //dr["MachId"] = cmbMachineName.SelectedValue;
            //dr["MachineSerialNumber"] = General.Retrieve_Name("select MachineSerialNumber from machine where MachId = " + cmbMachineName.SelectedValue + " ");
            //table.Rows.InsertAt(dr, 0);
            //ChkLstBox.DataSource = table;
            //ChkLstBox.DisplayMember = table.Columns[1].Caption.ToString();
            //ChkLstBox.ValueMember = table.Columns[0].Caption.ToString();

            //dGridDetails.Controls.Add(ChkLstBox);

            //Rectangle displayChkLstBox;
            //for (int i = 0; i < dGridDetails.RowCount; i++)
            //{
            //    displayChkLstBox = dGridDetails.GetCellDisplayRectangle(dGridDetails.Columns["MachineName"].Index, i, true);

            //}
            //********************************************************************************************************


        }

        private void MachineAllocation()
        {
            
           
            //int D_Pdays = (Variabl.gBookedtill - Variabl.gBookedFrom).Days;
            //double Resourcealloted = Variabl.gResourseAlloted;
            //string[] Splitvalue;
            //double deciValue;
            //double DeptWorkingHrs;
            //double a;


            //DeptWorkingHrs = General.Retrieve_Double("Select DeptWorkingHrs from rcdepartment where Id = " + Variabl.gDepId+ "  ");
            //a = DeptWorkingHrs * Resourcealloted;
            //DataTable Resourcedata = new DataTable();
            
            //System.Text.StringBuilder Machine_Name = new System.Text.StringBuilder();
            //System.Text.StringBuilder Machine_ID = new System.Text.StringBuilder();

            //Resourcedata.Columns.Clear();

            //Resourcedata.Columns.Add("Date");
            //Resourcedata.Columns.Add("MachineName");
            //Resourcedata.Columns.Add("MachineId");
            //Resourcedata.Columns.Add("TotalResource");
            //Resourcedata.Columns.Add("RemainingResource");
            //Resourcedata.Columns.Add("ResourceAllocation");
            //Resourcedata.Columns.Add("OperationTime");
            //Resourcedata.Columns.Add("RemainingOperationTime");
            //Resourcedata.Columns.Add("DepartmentId");
            //Resourcedata.Columns.Add("RCPID");
            
            //if (lstMachineNames.CheckedItems.Count > 0 && General.Retrieve_Id("Select Id from rcdepartment where Department Like '%MC - SHOP%'  ") == Variabl.gDepId)
            //{
            //    foreach (object items in lstMachineNames.CheckedItems)
            //    {
            //        DataRowView row = items as DataRowView;
            //        int i = lstMachineNames.CheckedItems.Count;
            //        Machine_Name = Machine_Name.Append(row["MachineSerialNumber"] + ",");
            //        Machine_ID = Machine_ID.Append(row["MachId"] + ",");
            //    }
            //    Variabl.gBookedtill = Variabl.gBookedFrom.AddHours(Variabl.gTotalEstTime / Convert.ToDouble(lstMachineNames.CheckedItems.Count + 1));
            //    D_Pdays = (Variabl.gBookedtill - Variabl.gBookedFrom).Days;
            //}
            //Machine_Name = Machine_Name.Append(General.Retrieve_Name("select MachineSerialNumber from machine where MachId = "+ cmbMachineName.SelectedValue + " "));
            //Machine_ID = Machine_ID.Append(cmbMachineName.SelectedValue);

            //DateTime NowDatetime = Variabl.gBookedFrom;
            //for (int i = 0; i <= D_Pdays; i++)
            //{
            //    if (NowDatetime.DayOfWeek == DayOfWeek.Sunday)
            //    {
            //        NowDatetime = NowDatetime.AddDays(1);
            //    }
            //    DataRow dRow;
            //    dRow = Resourcedata.NewRow();
            //    dRow["Date"] = NowDatetime;
            //    dRow["MachineName"] = Machine_Name;
            //    dRow["MachineId"] = Machine_ID;
            //    dRow["ResourceAllocation"] = lstMachineNames.CheckedItems.Count <= 0 ? 1:lstMachineNames.CheckedItems.Count + 1 ;
            //    dRow["OperationTime"] = Variabl.gTotalEstTime;
            //    dRow["RCPID"] = Variabl.gRCPId;
            //    Resourcedata.Rows.Add(dRow);

            //    NowDatetime = NowDatetime.AddDays(1);
            //}

            //dGridDetails.DataSource = Resourcedata;
            //dGridDetails.Columns["DepartmentId"].Visible = false;
            //dGridDetails.Columns["RCPID"].Visible = false;
            //dGridDetails.Columns["MachineId"].Visible = false;

            //CheckedListBox ChkLstBox = new CheckedListBox();
            //DataTable table = new DataTable();
            //table = General.Get_DBRec_Details("select M.MachId,M.MachineSerialNumber from Machine M,AlternativeMachineDetails AM where AM.PrimaryMachId = " + cmbMachineName.SelectedValue + "  and AM.AlternativeMachId = M.MachId");

            //DataRow dr = table.NewRow();
            //dr["MachId"] = cmbMachineName.SelectedValue;
            //dr["MachineSerialNumber"] = General.Retrieve_Name("select MachineSerialNumber from machine where MachId = " + cmbMachineName.SelectedValue + " ");
            //table.Rows.InsertAt(dr, 0);
            //ChkLstBox.DataSource = table;
            //ChkLstBox.DisplayMember = table.Columns[1].Caption.ToString();
            //ChkLstBox.ValueMember = table.Columns[0].Caption.ToString();

            //dGridDetails.Controls.Add(ChkLstBox);

            //Rectangle displayChkLstBox;
            //for (int i = 0; i < dGridDetails.RowCount; i++)
            //{
            //    displayChkLstBox = dGridDetails.GetCellDisplayRectangle(dGridDetails.Columns["MachineName"].Index, i, true);

            //}



        }

        private void cmbMachineName_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //General.Load_List(lstMachineNames, "select M.MachId,M.MachineSerialNumber from Machine M,AlternativeMachineDetails AM where AM.PrimaryMachId = " + cmbMachineName.SelectedValue + "  and AM.AlternativeMachId = M.MachId");
            //MachineAllocation();
        }

        private void lstMachineNames_SelectedValueChanged(object sender, EventArgs e)
        {
            //MachineAllocation();

        }
    }
}

