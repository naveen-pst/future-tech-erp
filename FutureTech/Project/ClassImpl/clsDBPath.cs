using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data;
using MySql.Data.MySqlClient;

using eTrans.Modules;
using eTrans.ClassImpl;
using eTrans.ClassDomain;


namespace eTrans.ClassImpl
{
    class clsDBPath
    {
        public void SaveGridDBPath(DataTable tTable)
        {
            string tQuery = "";

            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO [DBPath]([SlNo],[dataBasePath],[CompanyId]) VALUES " +
                          "(" + dRow["SlNo"] + ",'" + dRow["dataBasePath"] + "'," + dRow["CompanyId"] + ")";

                General.Execute_Query(tQuery);
                //General.Insert_Update_Delete("update QuoteSub set QuoteTally=True where ItemId=" + dRow["ItemId"] + " and QuoteId=" + dRow["QuoteId"] + "");
            }
        }


        public void DeleteDBPath(DataTable DBPathGridDetails)
        {
            string tQuery = "";
            tQuery = " delete from [DBPath]";
            General.Execute_Query(tQuery);
        }

        public DataTable GetGridDBDetails(string tCompanyId)
        {
            string tQuery = "";
            tQuery = "select * from DBPath where CompanyId =" + tCompanyId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

       
    }
}
