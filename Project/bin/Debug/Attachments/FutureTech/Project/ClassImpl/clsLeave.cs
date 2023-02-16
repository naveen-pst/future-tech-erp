using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

using eTrans.Modules;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsLeave
    {
        public void LoadStaff(ListBox lstNames)
        {
            try
            {
                General.Load_List(lstNames, "select EmpId,EmpName from Staff where statusC=true order by EmpName");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public DataTable GetEmpLeaveDetls(int tEmpId)
        {
            DataTable table = new DataTable();

            table = General.Get_DBRec_Details("select * from StaffLeaveAcc where EmpId=" + tEmpId + " order by Leaveyear");
           
            return table;
        }

        public void SaveGridDetails(DataTable tTable, int tEmpId)
        {
            string tQuery = "";
             General.Insert_Update_Delete("delete from StaffLeaveAcc where EmpId = " + tEmpId + "");
             foreach (DataRow dRow in tTable.Rows)
             {
                 tQuery = "INSERT INTO StaffLeaveAcc(EmpId,LeaveYear,EarnedLeaveAllotted,EarnedLeaveBal,CasualLeaveAllotted,CasualLeaveBal,SickLeaveAllotted,SickLeaveBal,LastAllottedDate) VALUES " +
                           "(" + dRow["EmpId"] + "," + dRow["LeaveYear"] + "," + dRow["EarnedLeaveAllotted"] + "," + dRow["EarnedLeaveBal"] + "," + dRow["CasualLeaveAllotted"] + "," + dRow["CasualLeaveBal"] +
                           "," + dRow["SickLeaveAllotted"] + "," + dRow["SickLeaveBal"] + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "')";

                 General.Execute_Query(tQuery);
             }
        }
       
    }
}
