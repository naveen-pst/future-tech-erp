using System;
using System.Collections.Generic;
using System.Text;

using System.Windows.Forms;
using System.Data;
using MySql.Data.MySqlClient;
using eTrans.Modules;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsUserEntry
    {
        public bool CountRepetedEmpCreateUserForUpdate(string tUserId, string tEmpId)
        {
            string tQuery = "";
            tQuery = "Select Count(*) as Count  from  [tblCreateUser] where UserId <> '" + tUserId + "' and EmpId = '" + tEmpId + "'";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["Count"].ToString() == "0")
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        

        public bool CountRepetedEmpCreateUserForAdd(string tEmpId)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as Count from [tblCreateUser] where EmpId = '" + tEmpId + "'";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["Count"].ToString() == "0")
            {
                return false;
            }
            else
            {
                return true;
            }
        }
       
        public clsVUserEntry GetCreateUserDetails(string tUserId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from [User] where UserId = " + tUserId + "";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVUserEntry objVCreateUser = new clsVUserEntry();

            objVCreateUser.UserId = Int32.Parse(table.Rows[0]["UserId"].ToString());
           
            objVCreateUser.UserName = table.Rows[0]["UserName"].ToString();
            objVCreateUser.Password = table.Rows[0]["UserPassword"].ToString();
            objVCreateUser.XlPassword = table.Rows[0]["XlPassword"].ToString();

            return objVCreateUser;
        }

        public bool SaveCreateUser(clsVUserEntry objVCreateUser)
        {
            string tQuery = "";

            tQuery = "INSERT INTO [User] (UserId,UserName,UserPassword,XlPassword,CompanyId)VALUES " +
                    "(" + objVCreateUser.UserId + ",'" + objVCreateUser.UserName + "','" + objVCreateUser.Password + "'" +
                    ",'" + objVCreateUser.XlPassword + "'," + objVCreateUser.CompanyId + ")";

            General.Insert_Update_Delete("INSERT INTO [UserRights] (UserId) VALUES (" + objVCreateUser.UserId + ")");
            return (General.Execute_Query(tQuery));

            
        }

        public void LoadUsers(ListBox lstUsers)
        {
            try
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter();
                DataTable table = new DataTable();
                string tQuery = "";

                tQuery = "select UserId,UserName from [User] order by UserName";
                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                table = new DataTable();
                adapter.Fill(table);

                lstUsers.DataSource = table;
                lstUsers.DisplayMember = "UserName";
                lstUsers.ValueMember = "UserId";
                lstUsers.SelectedIndex = -1;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool UpdateCreateUser(clsVUserEntry objVCreateUser)
        {
            string tQuery = "";

            tQuery = "UPDATE  [User] SET UserName = '" + objVCreateUser.UserName + "',UserPassword ='" + objVCreateUser.Password + "',XlPassword = '" + objVCreateUser.XlPassword + "',CompanyId = " + objVCreateUser.CompanyId + "" +
                    " WHERE UserId =" + objVCreateUser.UserId + "";

            return (General.Execute_Query(tQuery));

        }

        public bool DeleteCreateUser(string tUserId)
        {
            string tQuery = "";

            tQuery = " delete from [User] where UserId = " + tUserId + "";
            General.Insert_Update_Delete("Delete from User where userid=" + tUserId);
            return (General.Execute_Query(tQuery));
            
        }


        public bool LoadNameDobCreateUser(TextBox txtDepartment, TextBox txtDesignation, MaskedTextBox mTxtDOB, string tEmpCode)
        {
            string tQuery = "";

            //tQuery = "select DepartmentName, DOB ,Designation  from tblEmployeeMaster  where EmpCode =  '" + tEmpCode + "'";

            tQuery = " select (select CodeParameter from tblCSDesignation where CodeNo = EM.Designation)as  Designation," +
                    "(select CodeParameter from tblCSDepartment where CodeNo = EM.DepartmentName) as DepartmentName," +
                    "convert(varchar(10),DOB,103)as  DOB from tblEmployeeMaster EM where EmpCode =  '" + tEmpCode + "'";

            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            txtDepartment.Text = table.Rows[0]["DepartmentName"].ToString();
            mTxtDOB.Text = table.Rows[0]["DOB"].ToString();
            txtDesignation.Text = table.Rows[0]["Designation"].ToString();

            return (General.Execute_Query(tQuery));
        }

        public void LoadCreateUserDefaults(ComboBox cboEmpName)
        {
            try
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter();
                DataTable table = new DataTable();
                string tQuery = "";

                tQuery = "select EmpCode,EmpName from [tblEmployeeMaster] where  CompanyId = " + Variabl.gCompanyId + " order by EmpName";
                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                table = new DataTable();
                adapter.Fill(table);

                cboEmpName.DataSource = table;
                cboEmpName.DisplayMember = "EmpName";
                cboEmpName.ValueMember = "EmpCode";
                cboEmpName.SelectedIndex = -1;

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public clsVUserEntry GetUserDetails(string tUserId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from [User] where [UserId]= " + tUserId + " ";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVUserEntry objVCreateUser = new clsVUserEntry();

            objVCreateUser.UserId = Int32.Parse(table.Rows[0]["UserId"].ToString());
            objVCreateUser.UserName = table.Rows[0]["UserName"].ToString();
            objVCreateUser.Password = table.Rows[0]["UserPassword"].ToString();
            objVCreateUser.XlPassword = table.Rows[0]["XlPassword"].ToString();

            return objVCreateUser;
        }

       


    }
}
