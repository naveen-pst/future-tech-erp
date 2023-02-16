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
    class clsAssignItems
    {
        public DataTable ClearAssignItemsGrid()
        {           
            string tQuery = "";
            tQuery = "select * from EnquiryItemSpecialTools where EnquiryId =0";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);            
            return table;
        }

        public DataTable GetItemAssignDetails(int tCompanyId, string TableName)
        { 
            string tQuery = "";
            tQuery = "select * from " + TableName;
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
          
            return table;
        }

        public void SaveAssignItemDetails(DataTable tTable,string ItemCategory)
        {
            string tQuery = "";
            string TableName="";
            if (ItemCategory == "Special Tools")
                TableName = "EnquiryItemSpecialTools";
            else if (ItemCategory == "Gauges")
                TableName = "EnquiryItemGauges";

            MySqlCommand cm = new MySqlCommand();
            cm.CommandType = CommandType.Text;
            cm.CommandText = "delete from " + TableName + " Where EnquiryId=" + Variabl.gSalesEnquiryId + " and EnquiryItemId =" + Variabl.gSalesEnquiryItemId + " and EnquiryAssyId = " + Variabl.gSalesEnquiryAssyId;
            cm.Connection = ModConnection.GeneraloCon;
            cm.ExecuteNonQuery();

            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO " + TableName + " (SlNo,EnquiryId,EnquiryItemId,EnquiryAssyId,ItemId,Rate,Qty) VALUES " +
                         "(" + dRow["SlNo"] + "," + Variabl.gSalesEnquiryId + "," + Variabl.gSalesEnquiryItemId + "," + Variabl.gSalesEnquiryAssyId +
                         "," + dRow["ItemId"] + "," + dRow["Rate"] + "," + dRow["Qty"] + ")";

                General.Execute_Query(tQuery);
            }
        }


        public bool DeleteGridViewPTDetails(int tPTDetailsId)
        {
            string tQuery = "";

            tQuery = " delete from EnquiryItemSpecialTools where PTDetailsId = " + tPTDetailsId + "";
            return (General.Execute_Query(tQuery));

        }

    }
}
