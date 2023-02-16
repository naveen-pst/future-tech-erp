using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Data;
//using System.Data.OleDb;
using MySql.Data.MySqlClient;

using eTrans.Modules;
using eTrans.ClassImpl;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsBOM
    {
        public void Load_Items(ComboBox cmbAssembly)
        {
            //int Category = General.Retrieve_Id("Select CategoryCode from Category");
            General.Load_Combo(cmbAssembly, "select * from Item where CategoryCode in (Select CategoryCode from Category Where CategoryName like '%Assembly%') Order by ItemCode");
        }

        public void Laod_GridDetails(DataGridViewComboBoxColumn ItemCode)
        {
            General.Load_GridCombo(ItemCode, "select ItemId,ItemCode from Item where Hide=false order by ItemCode");
        }

        public DataTable LoadDescriptionDetls(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemId,ItemName,MeasureUnit from Item where ItemId= " + tItemId + "");
            return table;
        }

        public DataTable LoadDescriptionDetl(string tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemId,ItemName,MeasureUnit,ItemCode from Item where ItemId = " + tItemId + "");
            return table;
        }

        public void SaveGridBOM(int tAssemblyId, DataTable tTable)
        {
            clsVBOM objVBOM = new clsVBOM();
            string tQuery = "";
            if (General.Chk_Rec_Exist("Select * from AssemblyDef Where AssmblyId = " + tAssemblyId + " and CustId =" + tTable.Rows[0]["CustId"].ToString()) == true)
                General.Insert_Update_Delete("Delete from AssemblyDef Where AssmblyId = " + tAssemblyId + " and CustId =" + tTable.Rows[0]["CustId"].ToString());
            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO AssemblyDef (AssmblyID,SlNo,itemId,UtilQty,CustId) VALUES " +
                          "(" + tAssemblyId + "," + dRow["SlNo"] + "," + dRow["itemId"] + "," + dRow["UtilQty"] + "," + dRow["CustId"] + ")";

                General.Execute_Query(tQuery);
                //General.Insert_Update_Delete("update QuoteSub set QuoteTally=True  where  ItemId=" + dRow["ItemId"] + " And QuoteId =" + dRow["QuoteId"] + "");
            }
        }


        //public void SaveGridMaster(int tItemId, DataTable tTable)
        //{
        //    clsVBOM objVBOM = new clsVBOM();
        //    string tQuery = "";
        //    General.Insert_Update_Delete("delete from AssemblyDef where AssmblyID = (select ItemId from Item where ItemCode = '" + Variabl.gAssemby + "')");
        //    foreach (DataRow dRow in tTable.Rows)
        //    {
        //        tQuery = "INSERT INTO AssemblyDef (AssmblyID,itemId,UtilQty,SlNo) VALUES" +
        //                     "(" + dRow["AssmblyID"] + "," + dRow["itemId"] + "," + dRow["UtilQty"] + "," + dRow["SlNo"] + ")";
        //        General.Execute_Query(tQuery);
        //    }

        //}

        public bool DeleteAssembly(int tAssmblyID, int tCustId)
        {
            string tQuery = "";
            tQuery = ("Delete from AssemblyDef Where AssmblyId = " + tAssmblyID + " and CustId =" + tCustId);
            return (General.Execute_Query(tQuery));
        }

        public bool CountAssemblyDetails()
        {

            string tQuery = "";
            tQuery = "Select Count(*) As tCount from AssemblyDef";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
                return false;
            else
                return true;

        }

        public DataTable GetAssemblyDetails(string AssemblyId, string CustId)
        {

            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "Select Item.ItemCode, Item.ItemName, Item.MeasureUnit as UOM, AssemblyDef.ItemId, AssemblyDef.UtilQty,AssemblyDef.SlNo  from Item,AssemblyDef Where" +
                "AssemblyDef.ItemId =Item.ItemId and AssemblyDef.AssmblyID = " + AssemblyId + " and CustId = " + CustId + " Order by AssemblyDef.SlNo";

            //Select Item.ItemCode, Item.ItemName, Item.MeasureUnit as UOM, AssemblyDef.ItemId, AssemblyDef.UtilQty,AssemblyDef.SlNo  from Item,AssemblyDef Where AssemblyDef.ItemId =Item.ItemId and AssemblyDef.AssmblyID = 836 Order by AssemblyDef.SlNo
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            //clsVBOM objVBOM = new clsVBOM();

            //objVBOM.AssmblyID = Convert.ToInt32(table.Rows[0]["AssmblyID"].ToString());
            //objVBOM.CustId = Convert.ToInt32(table.Rows[0]["CustId"].ToString());


            return table;
        }
   

    }
}
