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
    public partial class frmMachineDetailsForEDC : Form
    {
        
        public string Remarks { get; set; }

        
        public frmMachineDetailsForEDC()
        {
            InitializeComponent();
        }

         

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmMachineDetailsForEDC_Load(object sender, EventArgs e)
        {
            lblDepartmentId.Text = "DepartmentId:" + Variabl.gEDCDepartmentId;
            lblDepartment.Text = General.Retrieve_Name("Select Department from rcdepartment where Id = " + Variabl.gEDCDepartmentId);
            lblOPNo.Text = "OPNo:" + Variabl.gEDCOperation;
            txtTotalQty.Text = Variabl.gEDCTotQty.ToString();

            General.Get_DBRec_BindGrid(dGridDetails, "Select M.MachId as MachineId, M.MachineSerialNumber as MachineName from Machine M, AlternativeMachineDetails AM Where AM.PrimaryMachId = " + Variabl.gEDCMachineId + " and M.MachId=AM.AlternativeMachId");
            load_machine_Details();
            //if (Variabl.gEDCMachineId != "")
            //{
            //    if (Variabl.gEDCMachineId.Contains(",") == true)
            //    {
            //        //string MachId[] =
            //    }
            //}
            //else
            //{

            //}

        }

        private void load_machine_Details()
        {
            for (int i = 0; i <= dGridDetails.RowCount - 1; i++)
            {
                dGridDetails.Rows[i].Cells["OPNum"].Value = Variabl.gEDCOperation;
                dGridDetails.Rows[i].Cells["RCPId"].Value = Variabl.gEDCPPCId;
                dGridDetails.Rows[i].Cells["DepartmentId"].Value = Variabl.gEDCDepartmentId;
                dGridDetails.Rows[i].Cells["Department"].Value = General.Retrieve_Name("select Department from rcdepartment where  id = " + Variabl.gEDCDepartmentId + " ");
                dGridDetails.Rows[i].Cells["BookedFrom"].Value = General.Retrieve_Date("Select Max(BookedTill) from PPCMachineDetailes Where MachineId=" + dGridDetails.Rows[i].Cells["MachineId"].Value).ToString();
                if(dGridDetails.Rows[i].Cells["BookedFrom"].Value.ToString()=="")
                    dGridDetails.Rows[i].Cells["BookedFrom"].Value =  Variabl.gOPBookedFrom;

                dGridDetails.Rows[i].Cells["EstimatedTimeInMins"].Value = Variabl.gEDCEstTimeInMin;
                dGridDetails.Rows[i].Cells["Qty"].Value = 0;
                dGridDetails.Rows[i].Cells["ResourceAllocation"].Value = 1;
                dGridDetails.Rows[i].Cells["TotalResource"].Value = 1;

                //if (General.Val(dGridForResource.Rows[i].Cells["TotEstTime"].Value.ToString()) > 0 & RequiredTimeforCompletion > 0)
                //{
                //    string Value = (Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value) / RequiredTimeforCompletion).ToString();
                //    if (Value.Contains(".") == true)
                //    {
                //        Splitvalue = Value.Split('.');
                //        deciValue = Convert.ToDouble(Value) - Convert.ToDouble(Splitvalue[0]);
                //        Value = Splitvalue[0];
                //        dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).AddDays(Convert.ToDouble(Value));
                //        dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).AddHours(deciValue * RequiredTimeforCompletion);
                //        dGridForResource.Rows[i].Cells["NoEmpBooked"].Value = (Convert.ToDouble(Value) * Convert.ToDouble(dGridForResource.Rows[i].Cells["ResourceAllocation"].Value)) + Convert.ToDouble(dGridForResource.Rows[i].Cells["ResourceAllocation"].Value);

                //    }
                //    else
                //    {
                //        dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).AddDays(Convert.ToDouble(Value));
                //        dGridForResource.Rows[i].Cells["NoEmpBooked"].Value = (Convert.ToDouble(Value) * Convert.ToDouble(dGridForResource.Rows[i].Cells["ResourceAllocation"].Value));
                //    }
                //}
            }

            DataTable Tbl = new DataTable();
            if (General.Chk_Rec_Exist("Select * from ppc_op_details Where RCPId=" + Variabl.gEDCPPCId + " and OPNum='" + Variabl.gEDCOperation + "'") == true)
                Tbl = General.Get_DBRec_Details("Select * from ppc_op_details Where RCPId=" + Variabl.gEDCPPCId + " and OPNum='" + Variabl.gEDCOperation + "'");
            else
                Tbl = Variabl.gEDC_OP_Details[Variabl.gEDCCurrentRowNo];
            if (Tbl != null)
            {
                if (Tbl.Rows.Count > 0)
                {
                    for (int i = 0; i <= Tbl.Rows.Count - 1; i++)
                    {
                        dGridDetails.Rows[i].Cells["Selected"].Value = true;
                        dGridDetails.Rows[i].Cells["OPNum"].Value = Tbl.Rows[i]["OPNum"];
                        dGridDetails.Rows[i].Cells["RCPId"].Value = Tbl.Rows[i]["RCPId"];
                        dGridDetails.Rows[i].Cells["DepartmentId"].Value = Tbl.Rows[i]["DepartmentId"];
                        dGridDetails.Rows[i].Cells["Department"].Value = General.Retrieve_Name("select Department from rcdepartment where  id = " + Tbl.Rows[i]["DepartmentId"] + " ");
                        dGridDetails.Rows[i].Cells["BookedFrom"].Value = Tbl.Rows[i]["BookedFrom"];
                        //if (dGridDetails.Rows[i].Cells["BookedFrom"].Value.ToString() == "")
                        //    dGridDetails.Rows[i].Cells["BookedFrom"].Value = Variabl.gOPBookedFrom;

                        dGridDetails.Rows[i].Cells["BookedTill"].Value = Tbl.Rows[i]["BookedTill"];
                        //dGridDetails.Rows[i].Cells["OperationTime"].Value = Tbl.Rows[i]["OperationTime"];
                        dGridDetails.Rows[i].Cells["TotEstTime"].Value = Tbl.Rows[i]["TotEstTime"];
                        dGridDetails.Rows[i].Cells["EstimatedTimeInMins"].Value = Tbl.Rows[i]["EstimatedTimeInMins"];
                        dGridDetails.Rows[i].Cells["Qty"].Value = Tbl.Rows[i]["Qty"];
                        dGridDetails_CellEndEdit(null, null);
                        dGridDetails.Rows[i].Cells["ResourceAllocation"].Value = Tbl.Rows[i]["ResourceAllocation"];
                        dGridDetails.Rows[i].Cells["TotalResource"].Value = Tbl.Rows[i]["TotalResource"];
                        dGridDetails.Rows[i].Cells["OperationDays"].Value = Tbl.Rows[i]["OperationDays"];
                        
                    }
                }
            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void dGridDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (dGridDetails.CurrentCell != null)
                if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Selected"])
                {
                    if (Convert.IsDBNull(dGridDetails.CurrentRow.Cells["Selected"].Value) == false)
                    {
                        if (Convert.ToBoolean(dGridDetails.CurrentRow.Cells["Selected"].Value) == true)
                        {
                            dGridDetails.Columns["Qty"].ReadOnly = false;
                        }
                    }
                }
        }

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"])
            {
                DataTable Tbl = General.Grid_to_Table(dGridDetails);
                //Type fieldType = Tbl.Columns["Qty"].DataType;
                //var TotQty = Tbl.AsEnumerable().Sum(row => row.Field<int>("Qty"));
                double TotQty = 0;
                for(int i=0; i<=dGridDetails.Rows.Count-1; i++)
                {
                    TotQty = TotQty + Convert.ToDouble(dGridDetails.Rows[i].Cells["Qty"].Value);
                }
                if (TotQty > Variabl.gEDCTotQty)
                {
                    MessageBox.Show(Form.ActiveForm, "Total Qty can not exceed Route Card Qty (" + Variabl.gEDCTotQty + ")", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = "0";
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Selected"].Value = false;
                    return;
                }
                else
                    Calculate_BookedTill();
            }
        }

        private void Calculate_BookedTill()
        {
            double Tot_DP_Time_in_Mins;
            double Tot_Time_in_Hrs;
            double TOT_FinalTime_in_Hrs;
            double DeptWorkingHrs = General.Retrieve_Double("Select TotalAvailableResources from rcdepartment where Id = " + Variabl.gEDCDepartmentId + "  ");
            double Factor = General.Retrieve_Double("Select Factor from rcdepartment where Id = " + Variabl.gEDCDepartmentId + "  ");
            int RCTemplateId = Variabl.gRoutecardTempid;
            for (int i = 0; i <= dGridDetails.RowCount - 1; i++)
            {
                if (General.Val(dGridDetails.Rows[i].Cells["Qty"].Value.ToString()) > 0) 
                {
                    //Calculation of Total Estimated Time for given Qty
                    if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%CMM%'  ") == Variabl.gEDCDepartmentId)
                    {
                        Tot_DP_Time_in_Mins = General.Retrieve_Double("Select (TotEstTime/CMMNestingQTY)  from RC_Op_Ref Where OP_Num = " + Variabl.gEDCOperation.Remove(0,3) + " and  RefDepartment = " + Variabl.gEDCDepartmentId + " and RefRCSummaryId = " + RCTemplateId);
                    }
                    else if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%VENDOR%'  ") == Variabl.gEDCDepartmentId)
                    {
                        double Tot_DP_Time_in_Days = General.Retrieve_Double("Select EstLeadDays from RC_Op_Ref Where  OP_Num = " + Variabl.gEDCOperation.Remove(0, 3) + " and RefDepartment = " + Variabl.gEDCDepartmentId + " and RefRCSummaryId = " + RCTemplateId);
                        Tot_DP_Time_in_Mins = Tot_DP_Time_in_Days * 1440;
                    }
                    else
                    {
                        Tot_DP_Time_in_Mins = General.Retrieve_Double("Select TotEstTime from RC_Op_Ref Where OP_Num = " + Variabl.gEDCOperation.Remove(0, 3) + " and  RefDepartment = " + Variabl.gEDCDepartmentId + " and RefRCSummaryId = " + RCTemplateId);
                    }
                    if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%VENDOR%'  ") == Variabl.gEDCDepartmentId)
                    {
                        Tot_Time_in_Hrs = Convert.ToDouble((Tot_DP_Time_in_Mins) / 60);
                        //TOT_FilnalTime_in_Hrs = Math.Ceiling(Tot_Time_in_Hrs + (Tot_Time_in_Hrs * Factor));
                        TOT_FinalTime_in_Hrs = Tot_Time_in_Hrs + (Tot_Time_in_Hrs * Factor);
                        DeptWorkingHrs = TOT_FinalTime_in_Hrs;

                    }
                    else
                    {
                        Tot_Time_in_Hrs = Convert.ToDouble((Tot_DP_Time_in_Mins * Convert.ToDouble(dGridDetails.Rows[i].Cells["Qty"].Value.ToString())) / 60);
                        //TOT_FilnalTime_in_Hrs = Math.Ceiling(Tot_Time_in_Hrs + (Tot_Time_in_Hrs * Factor));
                        TOT_FinalTime_in_Hrs = Tot_Time_in_Hrs + (Tot_Time_in_Hrs * Factor);

                    }
                    dGridDetails.Rows[i].Cells["TotEstTime"].Value = TOT_FinalTime_in_Hrs;
                    //End of Calculation of Total Estimated Time for given Qty
                    double ReqdTimeToFinish = TOT_FinalTime_in_Hrs;
                    string[] Splitvalue;
                    double deciValue;
                    if ((dGridDetails.Rows[i].Cells["TotEstTime"].Value).ToString() != "0" && (dGridDetails.Rows[i].Cells["TotEstTime"].Value).ToString() != " ")
                    {
                        if (Convert.ToDouble(dGridDetails.Rows[i].Cells["TotEstTime"].Value) > 24)
                        {
                            string Value = (Convert.ToDouble(dGridDetails.Rows[i].Cells["TotEstTime"].Value) / 24).ToString();
                            if (Value.Contains(".") == true)
                            {
                                Splitvalue = Value.Split('.');
                                deciValue = Convert.ToDouble(Value) - Convert.ToDouble(Splitvalue[0]);
                                Value = Splitvalue[0];
                                dGridDetails.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridDetails.Rows[i].Cells["BookedFrom"].Value).AddDays(Convert.ToDouble(Value));
                                dGridDetails.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridDetails.Rows[i].Cells["BookedTill"].Value).AddHours(deciValue * ReqdTimeToFinish);

                            }
                            else
                            {
                                dGridDetails.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridDetails.Rows[i].Cells["BookedFrom"].Value).AddDays(Convert.ToDouble(Value));
                            }
                        }
                        else
                        {
                            dGridDetails.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridDetails.Rows[i].Cells["BookedFrom"].Value).AddHours(Convert.ToDouble(dGridDetails.Rows[i].Cells["TotEstTime"].Value) / Convert.ToDouble(dGridDetails.Rows[i].Cells["ResourceAllocation"].Value));
                        }
                        

                        dGridDetails.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridDetails.Rows[i].Cells["BookedTill"].Value).AddDays(NoOfSundays(Convert.ToDateTime(dGridDetails.Rows[i].Cells["BookedFrom"].Value), Convert.ToDateTime(dGridDetails.Rows[i].Cells["BookedTill"].Value)));
                    }
                }
            }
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            
            //Convert Grid to DataTable
            //DataTable dt = new DataTable();
            Variabl.gEDC_OP_Details[Variabl.gEDCCurrentRowNo] = General.Grid_to_Table_Checked(dGridDetails,Selected);
            //End of Convert Grid to DataTable
            
            
            if(Variabl.gEDC_OP_Details[Variabl.gEDCCurrentRowNo].Rows.Count>0)
                Variabl.gEDCLastDate = Convert.ToDateTime(Variabl.gEDC_OP_Details[Variabl.gEDCCurrentRowNo].Compute("MAX(BookedTill)", null));

            General.CloseForm(this);

        }
    }
}

