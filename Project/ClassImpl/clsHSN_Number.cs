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
    class clsHSN_Number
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

        public bool SavePartMaster(clsVHSN_Number objVHSN_Number)
        {
            string tQuery = "";

            tQuery = "INSERT INTO hsn_number (HSN_Number,BCD,CustomsCess_Surcharge,IGST,SGST,CGST) VALUES " +
                " (" + objVHSN_Number.HSNNumber + "," + objVHSN_Number.BCD+ "," + objVHSN_Number.CustSurcharges + "," + objVHSN_Number.IGST + "," + objVHSN_Number.SGST + "," + objVHSN_Number.CGST + ")";

            return (General.Execute_Query(tQuery));
        }

        public bool UpdatePartMaster(clsVHSN_Number objVHSN_Number)
        {
            string tQuery = "";
            tQuery = "UPDATE hsn_number SET HSNId= " + objVHSN_Number.HSNId + ",HSN_Number =" + objVHSN_Number.HSNNumber +
                    ",BCD = " + objVHSN_Number.BCD + ",CustomsCess_Surcharge = " + objVHSN_Number.CustSurcharges + ",IGST = " + objVHSN_Number.IGST + ",SGST = " + objVHSN_Number.SGST + ",CGST = " + objVHSN_Number.CGST + "  where HSNId= " + objVHSN_Number.HSNId + " ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeletePartMaster(int tPartId)
        {
            string tQuery = "";
            tQuery = "delete from hsn_number where HSNId =" + tPartId + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVHSN_Number GetPartMasterDetails(int tPartId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from hsn_number where HSNId = " + tPartId + "";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVHSN_Number objVHSN_Number = new clsVHSN_Number();

            
            objVHSN_Number.HSNId = Convert.ToInt32(table.Rows[0]["HSNId"].ToString());
            objVHSN_Number.HSNNumber = Convert.ToInt64(table.Rows[0]["HSN_Number"].ToString());
            objVHSN_Number.BCD = Convert.ToDouble(table.Rows[0]["BCD"].ToString());
            objVHSN_Number.CustSurcharges = Convert.ToDouble(table.Rows[0]["CustomsCess_Surcharge"].ToString());
            objVHSN_Number.IGST = Convert.ToDouble(table.Rows[0]["IGST"].ToString());
            objVHSN_Number.SGST = Convert.ToDouble(table.Rows[0]["SGST"].ToString());
            objVHSN_Number.CGST = Convert.ToDouble(table.Rows[0]["CGST"].ToString());

            return objVHSN_Number;
        }

        public bool CountProductDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from hsn_number ";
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

        public bool GetItemDetails(ComboBox cmbHSNCode)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from hsn_number where HSN_Number = " + cmbHSNCode.Text + " ";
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
