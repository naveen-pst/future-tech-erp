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
    class clsConsumable
    {
        public void LoadPartMasterDefaults(ComboBox cmbConsumableUnits)
        {
            try
            {
                //MySqlDataAdapter adapter = new MySqlDataAdapter();
                //DataTable table = new DataTable();
                //string tQuery = "";

                //tQuery = "select * from Measurement where order by MeasureName";
                //adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                //table = new DataTable();
                //adapter.Fill(table);
                //cmbConsumableUnits.DataSource = table;
                //cmbConsumableUnits.DisplayMember = "MeasureName";
                //cmbConsumableUnits.ValueMember = "MeasureCode";
                //cmbConsumableUnits.SelectedIndex = -1;
                 General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbConsumableUnits, "MeasureName", "MeasureCode");

              
     
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool SavePartMaster(clsVConsumable objVConsumable)
        {
            string tQuery = "";

            tQuery = "INSERT INTO consumable (Consumableid,ConsumablecDescription,ConsumableUnits,CompanyId) VALUES " +
                " (" + objVConsumable.ConsumableId + ",'" + objVConsumable.ConsumableDesc + "','" + objVConsumable.ConsumableUnits + "'," + Variabl.gCompanyId + ")";

            return (General.Execute_Query(tQuery));
        }

        public bool UpdatePartMaster(clsVConsumable objVConsumable)
        {
            string tQuery = "";
            tQuery = "UPDATE consumable SET Consumableid= " + objVConsumable.ConsumableId + ",ConsumablecDescription='" + objVConsumable.ConsumableDesc +
                    "', ConsumableUnits='" + objVConsumable.ConsumableUnits + "',CompanyId = " + Variabl.gCompanyId + " where Consumableid =" + objVConsumable.ConsumableId + " ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeletePartMaster(int tConsumableId)
        {
            string tQuery = "";
            tQuery = "delete from consumable where Consumableid=" + tConsumableId + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVConsumable GetPartMasterDetails(int tConsumableId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from consumable where Consumableid  = " + tConsumableId + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVConsumable objVConsumable = new clsVConsumable();

            objVConsumable.ConsumableId = Convert.ToInt32(table.Rows[0]["Consumableid"].ToString());
            objVConsumable.ConsumableDesc = table.Rows[0]["ConsumablecDescription"].ToString();
            objVConsumable.ConsumableUnits = table.Rows[0]["ConsumableUnits"].ToString();


            return objVConsumable;
        }

        public bool CountProductDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from consumable where Consumableid = " + Variabl.gCompanyId + "";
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

        public bool GetItemDetails(TextBox txtConsumableId)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from consumable where  Consumableid='" + txtConsumableId.Text + "'";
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
