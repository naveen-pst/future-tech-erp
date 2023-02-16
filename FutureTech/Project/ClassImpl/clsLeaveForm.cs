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
        public void LoadLeaveFromDefaults(ComboBox cmbEmployeeCode, ComboBox cmbDepartment, ComboBox cmbLeaveType)
        {
            try
            {


                General.Load_Combo(cmbEmployeeCode, "select S.EmpId,S.EmpCode from staff S,user U where U.UserId = " + Variabl.gUserId + " and U.EmpId = S.EmpId order by EmpCode");
                General.Load_Combo(cmbDepartment, "Select D.Id,D.DeptName from Department D,staff S,user U  where D.Id = S.Dept and U.UserId = " + Variabl.gUserId + " and U.EmpId = S.EmpId order by DeptName  ");
                General.Load_Combo(cmbLeaveType, "select LeaveTypeId,LeaveType from leavetype order by LeaveType");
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


            tQuery = "INSERT INTO leaveform (EmployeeId,Department,LeaveTypeID,From,To,Responsibility,NoOfLeaveDaysHrs,CompanyId) VALUES " +
                " (" + objVLeaveFrom.EmployeeId + "," + objVLeaveFrom.Department + "," + objVLeaveFrom.LeaveTypeID + ",'" + objVLeaveFrom.From + "','" + objVLeaveFrom.To + "', '" + objVLeaveFrom.Responsibility + "','"+objVLeaveFrom.NoOfLeaveDaysHrs+"' ,CompanyId =" + Variabl.gCompanyId + ")";

            return (General.Execute_Query(tQuery));
        }




        public bool UpdateLeaveFrom(clsVLeaveForm objVLeaveFrom)
        {
            string tQuery = "";
            tQuery = "UPDATE leaveform SET LeaveFormID = " + objVLeaveFrom.LeaveFormID + ",EmployeeId = " + objVLeaveFrom.EmployeeId + ", Department = " + objVLeaveFrom.Department + ",LeaveTypeID = " + objVLeaveFrom.LeaveTypeID + ", From ='" + objVLeaveFrom.From + "'" +
           "To = '" + objVLeaveFrom.To + "',Responsibility =  '" + objVLeaveFrom.Responsibility + "',NoOfLeaveDaysHrs = '" + objVLeaveFrom.NoOfLeaveDaysHrs + "',Authority ='" + objVLeaveFrom.Authority + "' ,Comments = '" + objVLeaveFrom.Comments+"'"+
                "GrantedDaysHrs = '" + objVLeaveFrom.GrantedDaysHrs + "',GrantedFrom = '" + objVLeaveFrom.GrantedFrom + "', GrantedTo ='" + objVLeaveFrom.GrantedTo + "',GantedDaysHrs = '" + objVLeaveFrom.GantedDaysHrs + "' ,CompanyId =" + Variabl.gCompanyId + " where  LeaveFormID = " + objVLeaveFrom.LeaveFormID + "";
            return (General.Execute_Query(tQuery));
        }

        public bool DeleteLeaveFrom(int tLeaveFromID)
        {
            string tQuery = "";
            tQuery = "delete from leaveform where EmployeeId = " + tLeaveFromID + "";
            //tQuery = "delete from hiringcriteriasub where HiringcriteriaID = " + tLeaveFrom + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVLeaveForm GetLeaveFromDetails(string tLeaveFromID)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from leaveform where EmployeeId = " + tLeaveFromID + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVLeaveForm objVLeaveFrom = new clsVLeaveForm();

            objVLeaveFrom.LeaveFormID = Convert.ToInt32(table.Rows[0]["LeaveFormID"].ToString());
            objVLeaveFrom.EmployeeId = Convert.ToInt32(table.Rows[0]["EmployeeId"].ToString());
            objVLeaveFrom.Department = Convert.ToInt32(table.Rows[0]["Department"].ToString());
            objVLeaveFrom.LeaveTypeID = Convert.ToInt32(table.Rows[0]["LeaveTypeID"].ToString());
           // objVLeaveFrom.DaysHrs = table.Rows[0]["DaysHrs"].ToString();
            objVLeaveFrom.From = Convert.ToDateTime(table.Rows[0]["From"].ToString());
            objVLeaveFrom.To = Convert.ToDateTime(table.Rows[0]["To"].ToString());
            objVLeaveFrom.NoOfLeaveDaysHrs = table.Rows[0]["NoOfLeaveDaysHrs"].ToString();
            objVLeaveFrom.Responsibility =table.Rows[0]["Responsibility"].ToString();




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
