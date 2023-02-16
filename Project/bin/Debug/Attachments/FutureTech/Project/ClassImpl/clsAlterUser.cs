using System;
using System.Collections.Generic;
using System.Text;

using System.Windows.Forms;
using System.Data;
//using MySql.Data.MySqlClient;
using MySql.Data.MySqlClient;

using eTrans.Modules;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsAlterUser
    {
        public void GetEmpPswDetails(TextBox txtDbPsw, string tUserId)
        {
            string tQuery = "";

            tQuery = "select * from tblCreateUser CU where UserId = '" + tUserId + "'";

            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            txtDbPsw.Text = table.Rows[0]["Password"].ToString();
        }

        public bool CountAlterUser()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from [User] where CompanyId = " + Variabl.gCompanyId + "";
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

        public clsVAlterUser GetAlterUserDetails(string tUserId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from [tblCreateUser] where UserId = '" + tUserId + "' ";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVAlterUser objVAlterUser = new clsVAlterUser();

            objVAlterUser.UserId = table.Rows[0]["UserId"].ToString();
            objVAlterUser.Password = table.Rows[0]["Password"].ToString();

            return objVAlterUser;
        }

        public bool UpdateAlterUser(clsVAlterUser objVAlterUser)
        {
            string tQuery = "";

            tQuery = "UPDATE [tblCreateUser] SET Password ='" + objVAlterUser.Password + "' WHERE UserId = '" + objVAlterUser.UserId + "'";
            return (General.Execute_Query(tQuery));
        }



    }
}
