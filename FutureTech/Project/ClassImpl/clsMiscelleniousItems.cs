using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using eTrans.Modules;
using System.Windows.Forms;

using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsMiscelleniousItems
    {

        public void LoadServiceItems(ComboBox cmbMeasurement)
        {
            General.Load_Combo(cmbMeasurement, "select MeasureCode,MeasureName from [Measurement] Order by MeasureCode");
        }


        public bool SaveServiceItems(clsVMiscelleniousItems objVMiscelleniousItems, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "insert into [ServiceItems]([ItemId],[ItemCode],[ItemName],[CategoryCode],[MeasureUnit],[RackNo],[ROL],[Rate],[AltMeasureUnit],[CompanyId])VALUES" +
                        "(" + objVMiscelleniousItems.ItemId + ",'" + objVMiscelleniousItems.ItemCode + "','" + objVMiscelleniousItems.ItemName + "'," + objVMiscelleniousItems.CategoryCode + ",'" + objVMiscelleniousItems.MeasureUnit + "','" + objVMiscelleniousItems.RackNo + "'," + objVMiscelleniousItems.ROL + "," + objVMiscelleniousItems.Rate + ",'" + objVMiscelleniousItems.AltMeasureUnit + "'," + objVMiscelleniousItems.CompanyId + ")";
            }
            else
            {
                tQuery = "UPDATE [ServiceItems] set [ItemId]=" + objVMiscelleniousItems.ItemId + ",[ItemCode]='" + objVMiscelleniousItems.ItemCode + "',[ItemName]='" + objVMiscelleniousItems.ItemName + "',[CategoryCode]=" + objVMiscelleniousItems.CategoryCode + ",[MeasureUnit]='" + objVMiscelleniousItems.MeasureUnit + "',[RackNo]='" + objVMiscelleniousItems.RackNo + "',[ROL]='" + objVMiscelleniousItems.ROL + "',[Rate]='" + objVMiscelleniousItems.Rate + "',[AltMeasureUnit]='" + objVMiscelleniousItems.AltMeasureUnit + "',[CompanyId]=" + objVMiscelleniousItems.CompanyId + " where ItemId = " + objVMiscelleniousItems.ItemId + "";
            }
            return (General.Execute_Query(tQuery));
        }

        public void LoadServiceItems(ListBox lstCategoryCode)
        {
            try
            {
                General.Load_List(lstCategoryCode, "select * from Category order by CategoryName");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool CountServiceItems()
        {
            string tQuery = "";

            tQuery = "Select count(*) as tcount  from  ServiceItems where CompanyId =  " + Variabl.gCompanyId + "";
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

        public clsVMiscelleniousItems GetServiceItems(string ItemId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";
            tQuery = "select * from ServiceItems where ItemId = " + ItemId + " ";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVMiscelleniousItems objVMiscelleniousItems = new clsVMiscelleniousItems();

            objVMiscelleniousItems.ItemId = Convert.ToInt32(table.Rows[0]["ItemId"].ToString());
            objVMiscelleniousItems.ItemCode = table.Rows[0]["ItemCode"].ToString();
            objVMiscelleniousItems.ItemName = table.Rows[0]["ItemName"].ToString();
            objVMiscelleniousItems.RackNo = table.Rows[0]["RackNo"].ToString();
            //objVMiscellenious.LstNo = table.Rows[0]["LSTno"].ToString();
            objVMiscelleniousItems.ROL = Convert.ToInt32(table.Rows[0]["ROL"].ToString());
            objVMiscelleniousItems.CategoryCode = Convert.ToInt32(table.Rows[0]["CategoryCode"].ToString());
            objVMiscelleniousItems.Rate = Convert.ToInt32(table.Rows[0]["Rate"].ToString());
          
           
            return objVMiscelleniousItems;
        }

        public bool DeleteServiceItems(string tItemId)
        {
            string tQuery = "";
            //foreach (DataRow dRow in tTable.Rows)
            //{
            //    tQuery = " delete from CustomerIndirect where CustId = " + dRow["CustId"] + "";
            //    General.Execute_Query(tQuery);
            //}
            tQuery = "delete from ServiceItems where ItemId = " + tItemId + "";
            return (General.Execute_Query(tQuery));
        }


    }
}
