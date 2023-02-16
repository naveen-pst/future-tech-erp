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
    class clsCurrencyType
    {
        //public void LoadPartMasterDefaults(ComboBox cboConsumableUnits)
        //{
        //    try
        //    {
        //        MySqlDataAdapter adapter = new MySqlDataAdapter();
        //        DataTable table = new DataTable();
        //        string tQuery = "";

        //        tQuery = "select * from Measurement where order by MeasureName";
        //        adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //        table = new DataTable();
        //        adapter.Fill(table);
        //        cboConsumableUnits.DataSource = table;
        //        cboConsumableUnits.DisplayMember = "MeasureName";
        //        cboConsumableUnits.ValueMember = "MeasureCode";
        //        cboConsumableUnits.SelectedIndex = -1;

        //    }
        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }
        //}

        public bool SavePartMaster(ClsVCurrencyType objVCurrencyType)
        {
            string tQuery = "";

            tQuery = "INSERT INTO CurrencyType (CurrencyId,CurrencyName,CurrencySub,Symbol,CompanyId) VALUES " +
                " (" + objVCurrencyType.CurrencyId + ",'" + objVCurrencyType.CurrencyName + "','" + objVCurrencyType.CurrancySub + "','" + objVCurrencyType.CurrancySymbol + "', " + Variabl.gCompanyId + ")";

            return (General.Execute_Query(tQuery));
        }

        public bool UpdatePartMaster(ClsVCurrencyType objVCurrencyType)
        {
            string tQuery = "";
            tQuery = "UPDATE CurrencyType SET CurrencyId= " + objVCurrencyType.CurrencyId + ",CurrencyName='" + objVCurrencyType.CurrencyName + "',CurrencySub='" + objVCurrencyType.CurrancySub +
                "',Symbol='" + objVCurrencyType.CurrancySymbol + "', CompanyId =" + Variabl.gCompanyId + "   where CurrencyId=" + objVCurrencyType.CurrencyId + " ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeletePartMaster(int tCurrencyId)
        {
            string tQuery = "";
            tQuery = "delete from CurrencyType where CurrencyId=" + tCurrencyId + "";
            return (General.Execute_Query(tQuery));
        }

        public ClsVCurrencyType GetPartMasterDetails(string tCurrencyId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from CurrencyType where CurrencyId  = " + tCurrencyId + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            ClsVCurrencyType objVCurrencyType = new ClsVCurrencyType();

            objVCurrencyType.CurrencyId = Convert.ToInt32(table.Rows[0]["CurrencyId"].ToString());
            objVCurrencyType.CurrencyName = table.Rows[0]["CurrencyName"].ToString();
            objVCurrencyType.CurrancySub = table.Rows[0]["CurrencySub"].ToString();
            objVCurrencyType.CurrancySymbol = table.Rows[0]["Symbol"].ToString();


            return objVCurrencyType;
        }

        public bool CountProductDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from CurrencyType where CurrencyId = " + Variabl.gCompanyId + "";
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

        public bool GetItemDetails(TextBox txtCurrencyId)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from CurrencyType where  CurrencyId='" + txtCurrencyId.Text + "'";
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
