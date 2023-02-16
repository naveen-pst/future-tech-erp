using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

using eTrans.ClassDomain;
using eTrans.Modules;

namespace eTrans.ClassImpl
{
    class clsStockEntry
    {
        public void LoadStockDefaults(ComboBox cboUnit)
        {
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();

            tQuery = "select * from tblCSUOM where IsActive=false order by CodeParameter";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            cboUnit.DataSource = table;
            cboUnit.DisplayMember = "CodeParameter";
            cboUnit.ValueMember = "CodeNo";
            cboUnit.SelectedIndex = -1;
        }

        public bool CountStock()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from  tblRawMaterialStock";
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

        public clsVStockEntry GetStock(string tPartNo)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";


            tQuery = "select PD.PartNo,PD.Category,PD.Description,PD.MaxQty,PD.Unit,RM.StockQty,RM.MonthlyReqd,RM.MinStock from tblProductDetails PD, tblRawMaterialStock RM " +
                    " WHERE PD.PartNo = RM.PartNo AND PD.PartNo = '" + tPartNo + "' order by PD.Description";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVStockEntry objVStockEntry = new clsVStockEntry();

            objVStockEntry.PartNo = table.Rows[0]["PartNo"].ToString();           
            objVStockEntry.Category = table.Rows[0]["Category"].ToString();
            objVStockEntry.Description = table.Rows[0]["Description"].ToString();
            objVStockEntry.MaxQty = table.Rows[0]["MaxQty"].ToString();
            objVStockEntry.Unit = table.Rows[0]["Unit"].ToString();
            objVStockEntry.StockQty = Convert.ToDouble(table.Rows[0]["StockQty"].ToString());
            objVStockEntry.MonthlyReqd = Convert.ToDouble(table.Rows[0]["MonthlyReqd"].ToString());
            objVStockEntry.MinStock = Convert.ToDouble(table.Rows[0]["MinStock"].ToString());
            return objVStockEntry;
        }

        public bool SaveStock(clsVStockEntry objVStockEntry)
        {
            string tQuery = "";
          
            if (checkDuplicate(objVStockEntry.PartNo) == true)
            {
                tQuery = "INSERT INTO [tblRawMaterialStock]([PartNo],[MonthlyReqd],[MinStock],[StockQty])VALUES" +
                  "('" + objVStockEntry.PartNo + "'," + objVStockEntry.MonthlyReqd + "," + objVStockEntry.MinStock + "," + objVStockEntry.StockQty + ")";
                return (General.Execute_Query(tQuery));              
               
            }
            else
            {
                tQuery = "UPDATE [tblRawMaterialStock] SET [MonthlyReqd] = " + objVStockEntry.MonthlyReqd + ",[MinStock]=" + objVStockEntry.MinStock + "" +
                ",[StockQty] =" + objVStockEntry.TotalStockQty + "" +
                " WHERE [PartNo] = '" + objVStockEntry.PartNo + "'";
                return (General.Execute_Query(tQuery)); 
            }
        }

        private bool checkDuplicate(string tPartNo)
        {
            bool res = true;
            clsStockEntry objStockEntry = new clsStockEntry();

            if (GetItem(tPartNo) == true)
            {
                res = true;
            }
            else
            {
                res = false;
            }
            return res;
        }

        public bool GetItem(string tPartNo)
        {
            string tQuery = "";
            tQuery = "select * from tblRawMaterialStock where PartNo='" + tPartNo + "'";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            if (table.Rows.Count == 0)
                return true;
            else
                return false;
        }

        public bool DeleteStock(string tPartNo)
        {
            string tQuery = "";
            string tQuery1 = "";
            tQuery = "delete from [tblRawMaterialStock] where PartNo = '" + tPartNo + "'";
            General.Execute_Query(tQuery);

            tQuery1 = "delete from [tblProductDetails] where PartNo = '" + tPartNo + "'";           
            return (General.Execute_Query(tQuery1));
        }






    }
}
