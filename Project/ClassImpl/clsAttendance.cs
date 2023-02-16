using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;

using eTrans.Modules;
using eTrans.ClassImpl;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsAttendance
    {
        public DataTable ClearAssignToGrid()
        {
            DataColumn dc = new DataColumn("SlNo", typeof(int));
          
            string tQuery = "";

            tQuery = "SELECT Staff.EmpName, Attendance.* FROM Staff INNER JOIN Attendance ON Staff.EmpId = Attendance.EmpId WHERE Staff.EmpId=0";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            table.Columns.Add(dc);
            return table;
        }

        public bool SaveAttendance(clsVAttendance objVAttendance, bool btnAdd)
        {
            string tQuery = "";
            if (btnAdd == false)
            {
                tQuery = "INSERT INTO Attendance (Year,EmpId,MonthId,LDetail,OtDetail,CompanyId) VALUES " +
                        "(" + objVAttendance.Year + "," + objVAttendance.EmpId + "," + objVAttendance.MonthId + ",'" + objVAttendance.LDetail + "','" + objVAttendance.OtDetail + "'," + objVAttendance.CompanyId + " )";
            }
            else
            {
                tQuery = "UPDATE Attendance set LDetail='" + objVAttendance.LDetail + "',OtDetail='" + objVAttendance.OtDetail + "' WHERE Year = " + objVAttendance.Year + " And MonthId = " + objVAttendance.MonthId + " And EmpId = " + objVAttendance.EmpId + "";
            }
            return (General.Execute_Query(tQuery));
        }
    }
}
