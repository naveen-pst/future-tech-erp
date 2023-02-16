using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;


namespace eTrans.ClassImpl
{
    class clsLeaveFrom
    {
        public void LoadLeaveFromDefaults(TextBox txtEmployeeCode, ComboBox cmbDepartment, ComboBox cmbLeaveType)
        {
            try
            {              
                txtEmployeeCode.Text = General.Retrieve_Id("select S.EmpCode from staff S, user U where U.UserId = " + Variabl.gUserId + " and U.EmpId = S.EmpId order by EmpCode").ToString();
                General.Load_Combo(cmbDepartment, "Select D.Id,D.DeptName from Department D,staff S,user U  where D.Id = S.Dept and U.UserId = " + Variabl.gUserId + "  and U.EmpId = S.EmpId   ");
                General.Load_Combo(cmbLeaveType, "select LeaveTypeId,LeaveType from leavetype order by LeaveType");
               
                //General.Load_Combo(cmbEmployeeCode, "select S.EmpId,S.EmpCode from staff S,user U where U.UserId = " + Variabl.gUserId + " and U.EmpId = S.EmpId order by EmpCode");
                //General.Load_Combo(cmbDepartment, "Select D.Id,D.DeptName from Department D,staff S,user U  where D.Id = S.Dept and U.UserId = " + Variabl.gUserId + " and U.EmpId = S.EmpId order by DeptName  ");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        //public DataTable ClearHiringCriteriaGrid()
        //{
        //    string tQuery = "";
        //    tQuery = "select  refInterviewQuestionsId,Answers from hiringcriteriasub where HiringcriteriaID = 0 ";
        //    MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //    DataTable table = new DataTable();
        //    adapter.Fill(table);
        //    return table;
        //}
        public bool SaveLeaveFrom(clsVLeaveForm objVLeaveFrom)
        {
            string tQuery = "";


            tQuery = "INSERT INTO leaveform (LeaveFormId,EmployeeId,Department,LeaveTypeID,Fromdate,Todate,Responsibility,NoOfLeaveDaysHrs,CompanyId,Reason,ApproverEmpId) VALUES " +
                " ( '" + objVLeaveFrom.LeaveFormID + "' ," + objVLeaveFrom.EmployeeId + "," + objVLeaveFrom.Department + "," + objVLeaveFrom.LeaveTypeID + ",'" + objVLeaveFrom.From.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVLeaveFrom.To.ToString("yyyy/MM/dd hh:mm:ss") + "', '" + objVLeaveFrom.Responsibility + "','"+objVLeaveFrom.NoOfLeaveDaysHrs+ "', CompanyId =" + Variabl.gCompanyId + ",'" + objVLeaveFrom.Reason + "'," + objVLeaveFrom.ApproverEmpId + ")";

            return (General.Execute_Query(tQuery));
        }




        public bool UpdateLeaveFrom(clsVLeaveForm objVLeaveFrom)
        {
            string tQuery = "";
            tQuery = "UPDATE leaveform SET EmployeeId = " + objVLeaveFrom.EmployeeId + ", Department = " + objVLeaveFrom.Department + ",LeaveTypeID = " + objVLeaveFrom.LeaveTypeID + ", Fromdate ='" + objVLeaveFrom.From.ToString("yyyy/MM/dd hh:mm:ss") + "',Todate = '" + objVLeaveFrom.To.ToString("yyyy/MM/dd hh:mm:ss") + "',Responsibility =  '" + objVLeaveFrom.Responsibility + "',NoOfLeaveDaysHrs = '" + objVLeaveFrom.NoOfLeaveDaysHrs + "',Authority ='" + objVLeaveFrom.Authority + "' ,Comments = '" + objVLeaveFrom.Comments+"',GrantedDaysHrs = " + objVLeaveFrom.GrantedDaysHrs + ",GrantedFrom = '" + objVLeaveFrom.GrantedFrom + "', GrantedTo ='" + objVLeaveFrom.GrantedTo + "',ApproverEmpId = " + objVLeaveFrom.ApproverEmpId + ",Reason = '" + objVLeaveFrom.Reason + "',CompanyId =" + Variabl.gCompanyId + " where  LeaveFormID = " + objVLeaveFrom.LeaveFormID + "";
            return (General.Execute_Query(tQuery));
        }

        public bool DeleteLeaveFrom(int tLeaveFormID)
        {
            string tQuery = "";
            tQuery = "delete from leaveform where  LeaveFormId = " + tLeaveFormID + "";
            //tQuery = "delete from hiringcriteriasub where HiringcriteriaID = " + tLeaveFrom + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVLeaveForm GetLeaveFromDetails(string tLeaveFormID)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from leaveform where LeaveFormID = " + tLeaveFormID + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVLeaveForm objVLeaveFrom = new clsVLeaveForm();

            objVLeaveFrom.LeaveFormID = Convert.ToInt32(table.Rows[0]["LeaveFormID"].ToString());
            objVLeaveFrom.EmployeeId = Convert.ToInt32(table.Rows[0]["EmployeeId"].ToString());
            objVLeaveFrom.Department = Convert.ToInt32(table.Rows[0]["Department"].ToString());
            objVLeaveFrom.LeaveTypeID = Convert.ToInt32(table.Rows[0]["LeaveTypeID"].ToString());
           // objVLeaveFrom.DaysHrs = table.Rows[0]["DaysHrs"].ToString();
            objVLeaveFrom.From = Convert.ToDateTime(table.Rows[0]["Fromdate"].ToString());
            objVLeaveFrom.To = Convert.ToDateTime(table.Rows[0]["Todate"].ToString());
            objVLeaveFrom.NoOfLeaveDaysHrs = table.Rows[0]["NoOfLeaveDaysHrs"].ToString();
            objVLeaveFrom.Responsibility =table.Rows[0]["Responsibility"].ToString();
            objVLeaveFrom.NoOfLeaveDaysHrs = table.Rows[0]["NoOfLeaveDaysHrs"].ToString();
            objVLeaveFrom.Reason = table.Rows[0]["Reason"].ToString();
            objVLeaveFrom.ApproverEmpId = Convert.ToInt32(table.Rows[0]["ApproverEmpId"].ToString());
            objVLeaveFrom.Authority = Convert.ToInt32(table.Rows[0]["Authority"].ToString());
            objVLeaveFrom.GrantedFrom = Convert.ToDateTime(table.Rows[0]["GrantedFrom"].ToString());
            objVLeaveFrom.GrantedTo = Convert.ToDateTime(table.Rows[0]["GrantedTo"].ToString());
            objVLeaveFrom.GrantedDaysHrs = Convert.ToInt32(table.Rows[0]["GrantedDaysHrs"].ToString());
            objVLeaveFrom.Comments = table.Rows[0]["Comments"].ToString();







            return objVLeaveFrom;
        }
        //public DataTable GetGridHiringCriteria(string tHirCriteriaID)
        //{
        //    string tQuery = "";

        //    tQuery = "select * from hiringcriteriasub where HiringcriteriaID = " + tHirCriteriaID + " ";


        //    //tQuery = "select IQS.Questions,HCS.HiringcriteriaID,HCS.SlNo,HCS.refInterviewQuestionsId,HCS.Answers from hiringcriteriasub HCS,interviewquestionssub IQS"+
        //    //"where IQS.InterviewQuestionsId = HCS.refInterviewQuestionsId and HCS.HiringcriteriaID = " + tHirCriteriaID + " ";
        //    MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //    DataTable table = new DataTable();
        //    adapter.Fill(table);
        //    return table;
        //}
     
        public bool CountProductDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from leaveform where CompanyId = " + Variabl.gCompanyId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public bool GetItemDetails(TextBox txtLeaveId)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from leaveform where LeaveFormID ='" + txtLeaveId.Text + "'";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
            {
                return true;
            }
            else
            {
                return false;
            }
        }


    }
}
