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
    class clsSpecialPermission
    {
        
        public bool SaveDepartmentMaster(clsVSpecialPermission objVDepartment)
        {
            string tQuery = "";

            tQuery = "INSERT INTO Department (Id,DeptName,CompanyId) VALUES " +
                " (" + objVDepartment.DepartmentId + ",'" + objVDepartment.Department + "'," + Variabl.gCompanyId + ")";

            return (General.Execute_Query(tQuery));
        }

        public bool UpdateSpecialPermission(clsVSpecialPermission objVDepartment)
        {
            string tQuery = "";
           // tQuery = "UPDATE UpdateSpecialPermission SET Id= " + objVDepartment.DepartmentId + ",DeptName='" + objVDepartment.Department +
                  //  ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeleteDeptMaster(int tDeptId)
        {
            string tQuery = "";
            tQuery = "delete from Department where Id=" + tDeptId + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVSpecialPermission GetDeptMasterDetails(int tPartId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from Department where Id = " + tPartId + "";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVSpecialPermission objVSpecialPermission = new clsVSpecialPermission();

            objVSpecialPermission.DepartmentId = Convert.ToInt32(table.Rows[0]["Id"].ToString());
            objVSpecialPermission.Department = table.Rows[0]["DeptName"].ToString();

            return objVSpecialPermission;
        }

        public bool CountDeptDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from Department where CompanyId = " + Variabl.gCompanyId + "";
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

        public bool GetItemDetails(TextBox txtPartId)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from PartType where Id='" + txtPartId.Text + "'";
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
