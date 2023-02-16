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
    class clsStore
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

        public bool SavePartMaster(clsVStores objVStores)
        {
            string tQuery = "";

            tQuery = "INSERT INTO Stores (Id,StoreName,CompanyId) VALUES " +
                " (" + objVStores.StoreId + ",'" + objVStores.StoreName + "'," + Variabl.gCompanyId + ")";

            return (General.Execute_Query(tQuery));
        }

        public bool UpdatePartMaster(clsVStores objVStores)
        {
            string tQuery = "";
            tQuery = "UPDATE Stores SET Id= " + objVStores.StoreId + ",StoreName='" + objVStores.StoreName + "',CompanyId =" + Variabl.gCompanyId + " where Id=" + objVStores.StoreId + " ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeletePartMaster(int tStoreId)
        {
            string tQuery = "";
            tQuery = "delete from Stores where Id=" + tStoreId + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVStores GetPartMasterDetails(string tStoreId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from Stores where Id = " + tStoreId + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVStores objVStores = new clsVStores();

            objVStores.StoreId = Convert.ToInt32(table.Rows[0]["Id"].ToString());
            objVStores.StoreName = table.Rows[0]["StoreName"].ToString();

            return objVStores;
        }

        public bool CountProductDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from Stores where CompanyId = " + Variabl.gCompanyId + "";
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

        public bool GetItemDetails(TextBox txtStoreId)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from Stores where Id='" + txtStoreId.Text + "'";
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
