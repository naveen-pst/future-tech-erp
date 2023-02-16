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
    class clsCommunicationMode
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

        public bool SavePartMaster(clsVCommunicationMode objVCommunicationMode)
        {
            string tQuery = "";

            tQuery = "INSERT INTO communicationmode (Id,CommunicationMode,CompanyId) VALUES " +
                " (" + objVCommunicationMode.Id + ",'" + objVCommunicationMode.ComMode + "'," + Variabl.gCompanyId + ")";
            
            return (General.Execute_Query(tQuery));
        }

        public bool UpdatePartMaster( clsVCommunicationMode objVCommunicationMode)
        {
            string tQuery = "";
            tQuery = "UPDATE communicationmode SET Id= " + objVCommunicationMode.Id + ",CommunicationMode='" + objVCommunicationMode.ComMode + "',CompanyId = " + Variabl.gCompanyId + " where Id=" + objVCommunicationMode.Id + " ";
            return(General.Execute_Query(tQuery));
        }

        public bool DeletePartMaster(int tId)
        {
            string tQuery = "";
            tQuery = "delete from communicationmode where Id=" + tId + "";           
            return(General.Execute_Query(tQuery));
        }

        public  clsVCommunicationMode GetPartMasterDetails(int txtId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from communicationmode where Id = " + txtId + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

             clsVCommunicationMode objVCommunicationMode = new  clsVCommunicationMode();

             objVCommunicationMode.Id = Convert.ToInt32(table.Rows[0]["Id"].ToString());
            objVCommunicationMode.ComMode = table.Rows[0]["CommunicationMode"].ToString();
           
            return objVCommunicationMode;
        }

        public bool CountProductDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from communicationmode where CompanyId = " + Variabl.gCompanyId + "";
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

        public bool GetItemDetails(TextBox txtId)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from communicationmode where Id='" + txtId.Text + "'";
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
