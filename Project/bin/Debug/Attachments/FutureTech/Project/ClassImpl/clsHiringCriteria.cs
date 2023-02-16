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
    class clsHiringCriteria
    {
        public void LoadHiringCriteriaDefaults(ComboBox cmbRMID)
        {
            try
            {

                //MySqlDataAdapter adapter = new MySqlDataAdapter();
                //DataTable table = new DataTable();
                //string tQuery = "";

                //tQuery = "select * from resumemanagement   order by RMId";
                //adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                //table = new DataTable();
                //adapter.Fill(table);
                //cmbRMID.DataSource = table;
                //cmbRMID.DisplayMember = "RMId";
                //cmbRMID.ValueMember = "Id";
                //cmbRMID.SelectedIndex = -1;
                General.Load_Combo(cmbRMID, "select RMId,RMId from resumemanagement   order by RMId");
            }
           catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool SaveResumeManagement(clsVResumeManagement objVResumeManagement)
        {
            string tQuery = "";

            tQuery = "INSERT INTO resumemanagement (RMId,FirstName,LastName,DOBDate,Education,YearofExp,PhoneNo,Address,CompanyId) VALUES " +
                " (" + objVResumeManagement.RMId + ",'" + objVResumeManagement.FirstName + "','" + objVResumeManagement.LastName + "','" + objVResumeManagement.DOBDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVResumeManagement.Education + "'," + objVResumeManagement.YearofExp + "," + objVResumeManagement.PhoneNo + ",'" + objVResumeManagement.Address + "',CompanyId =" + Variabl.gCompanyId +  ")";

            return (General.Execute_Query(tQuery));
        }

        public bool UpdateResumeManagement(clsVResumeManagement objVResumeManagement)
        {
            string tQuery = "";
            tQuery = "UPDATE resumemanagement SET RMId = " + objVResumeManagement.RMId + ",FirstName ='" + objVResumeManagement.FirstName + "',LastName ='" + objVResumeManagement.LastName + "',DOBDate='" + objVResumeManagement.DOBDate.ToString("yyyy/MM/dd hh:mm:ss") + "',Education= '" + objVResumeManagement.Education + "',YearofExp= " + objVResumeManagement.YearofExp + ",PhoneNo=" + objVResumeManagement.PhoneNo + ",Address= '" + objVResumeManagement.Address + "' ,CompanyId =" + Variabl.gCompanyId + " where  RMId = " + objVResumeManagement.RMId + " ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeleteResumeManagement(int tRMId)
        {
            string tQuery = "";
            tQuery = "delete from resumemanagement where RMId = " +tRMId + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVResumeManagement GetResumeManagementDetails(string tRMId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from resumemanagement where RMId = " + tRMId + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVResumeManagement objVResumeManagement = new clsVResumeManagement();


            objVResumeManagement.RMId = Convert.ToInt32(table.Rows[0]["RMId"].ToString());
            objVResumeManagement.FirstName = table.Rows[0]["FirstName"].ToString();
            objVResumeManagement.LastName = table.Rows[0]["LastName"].ToString();
            objVResumeManagement.DOBDate = Convert.ToDateTime(table.Rows[0]["DOBDate"]);
            objVResumeManagement.Education = table.Rows[0]["Education"].ToString();
            objVResumeManagement.YearofExp = Convert.ToInt32(table.Rows[0]["YearofExp"].ToString());
            objVResumeManagement.PhoneNo = Convert.ToInt32(table.Rows[0]["PhoneNo"].ToString());
            objVResumeManagement.Address = table.Rows[0]["Address"].ToString();








            return objVResumeManagement;
        }

        public bool CountProductDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from resumemanagement where CompanyId = " + Variabl.gCompanyId + "";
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

        public bool GetItemDetails(TextBox txtRMId)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from resumemanagement where RMId ='" + txtRMId.Text + "'";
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
