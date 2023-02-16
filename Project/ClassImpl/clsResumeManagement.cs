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
    class clsResumeManagement
    {
        //public void LoadPartMasterDefaults(ComboBox cboCategory, ComboBox cbounit, ComboBox cboAltUnit, ComboBox cboTariffNo)
        //{
        //    try
        //    {
        //        MySqlDataAdapter adapter = new MySqlDataAdapter();
        //        DataTable table = new DataTable();
        //        string tQuery = "";

        //        tQuery = "select * from Category where IsActive=true order by CategoryName";
        //        adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //        table = new DataTable();
        //        adapter.Fill(table);

        //        cboCategory.DataSource = table;
        //        cboCategory.DisplayMember = "CategoryName";
        //        cboCategory.ValueMember = "CategoryCode";
        //        cboCategory.SelectedIndex = -1;

        //        tQuery = "select * from Measurement where IsActive=true order by MeasureName";
        //        adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //        table = new DataTable();
        //        adapter.Fill(table);

        //        cbounit.DataSource = table;
        //        cbounit.DisplayMember = "MeasureName";
        //        cbounit.ValueMember = "MeasureCode";
        //        cbounit.SelectedIndex = -1;

        //        tQuery = "select * from Measurement where IsActive=true order by MeasureName";
        //        adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //        table = new DataTable();
        //        adapter.Fill(table);

        //        cboAltUnit.DataSource = table;
        //        cboAltUnit.DisplayMember = "MeasureName";
        //        cboAltUnit.ValueMember = "MeasureCode";
        //        cboAltUnit.SelectedIndex = -1;

        //        tQuery = "Select distinct(Tariffsubhead) from Item where tariffsubhead <> '' and Hide=false order by tariffsubhead Asc";
        //        adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //        table = new DataTable();
        //        adapter.Fill(table);

        //        cboTariffNo.DataSource = table;
        //        cboTariffNo.DisplayMember = "tariffsubhead";
        //        cboTariffNo.ValueMember = "tariffsubhead";
        //        cboTariffNo.SelectedIndex = -1;

        //    }
        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }
        //}

        public bool SaveResumeManagement(clsVResumeManagement objVResumeManagement)
        {
            string tQuery = "";

            tQuery = "INSERT INTO resumemanagement (RMId,FirstName,LastName,DOBDate,Education,YearofExp,PhoneNo,Address,CompanyId,Refrence,Position,Gender,MaritalStatus,PhysicallyChallenged,FatherorHusbandName,EmailId) VALUES " +
                " (" + objVResumeManagement.RMId + ",'" + objVResumeManagement.FirstName + "','" + objVResumeManagement.LastName + "','" + objVResumeManagement.DOBDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVResumeManagement.Education + "'," + objVResumeManagement.YearofExp + "," + objVResumeManagement.PhoneNo + ",'" + objVResumeManagement.Address + "',CompanyId =" + Variabl.gCompanyId + ",'" + objVResumeManagement.Refrence + "','" + objVResumeManagement.Position + "','" + objVResumeManagement.Gender + "','" + objVResumeManagement.MarStatus + "','" + objVResumeManagement.Disability + "','" + objVResumeManagement.FatherHusbName + "','" + objVResumeManagement.EmailId + "')";
            
            return (General.Execute_Query(tQuery));
        }

        public bool UpdateResumeManagement(clsVResumeManagement objVResumeManagement)
        {
            string tQuery = "";
            tQuery = "UPDATE resumemanagement SET RMId = " + objVResumeManagement.RMId + ",FirstName ='" + objVResumeManagement.FirstName + "',LastName ='" + objVResumeManagement.LastName + "',DOBDate='" + objVResumeManagement.DOBDate.ToString("yyyy/MM/dd hh:mm:ss") + "',Education= '" + objVResumeManagement.Education + "',YearofExp= " + objVResumeManagement.YearofExp + ",PhoneNo= " + objVResumeManagement.PhoneNo + ",Address= '" + objVResumeManagement.Address + "' ,Refrence= '" + objVResumeManagement.Refrence + "',Position = '" + objVResumeManagement.Position + "',Gender = '" + objVResumeManagement.Gender + "',MaritalStatus = '" + objVResumeManagement.MarStatus + "',PhysicallyChallenged = '" + objVResumeManagement.Disability + "',FatherorHusbandName='" + objVResumeManagement.FatherHusbName + "',EmailId='" + objVResumeManagement.EmailId + "',CompanyId =" + Variabl.gCompanyId + " where  RMId = " + objVResumeManagement.RMId + " ";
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
            objVResumeManagement.PhoneNo = Convert.ToDouble(table.Rows[0]["PhoneNo"].ToString());
            objVResumeManagement.Address = table.Rows[0]["Address"].ToString();
            objVResumeManagement.Refrence = table.Rows[0]["Refrence"].ToString();
           objVResumeManagement.Position = table.Rows[0]["Position"].ToString();
            objVResumeManagement.MarStatus = table.Rows[0]["MaritalStatus"].ToString();
            objVResumeManagement.Gender = table.Rows[0]["Gender"].ToString();
            objVResumeManagement.Disability = table.Rows[0]["PhysicallyChallenged"].ToString();
            objVResumeManagement.FatherHusbName = table.Rows[0]["FatherorHusbandName"].ToString();
            objVResumeManagement.EmailId = table.Rows[0]["EmailId"].ToString();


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
