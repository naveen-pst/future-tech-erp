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
    class clsPrintInfo
    {
        MySqlDataAdapter adapter = new MySqlDataAdapter();
        MySqlCommand cm = new MySqlCommand();
        public DataTable ClearPrintInfoGrid()
        {
            string tQuery = "";
            tQuery = "select * from PrintInfo where PIDetailsId =0";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }


        public DataTable LoadPrintInfo()
        {
            cm = new MySqlCommand("select * from PrintInfo", ModConnection.GeneraloCon);
            adapter.SelectCommand = cm;
            MySqlCommandBuilder cmbuilder = new MySqlCommandBuilder(adapter);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;           
        }

        public void SaveGridPIDetails(DataTable tTable)
        {
            cm = new MySqlCommand("select * from PrintInfo", ModConnection.GeneraloCon);
            adapter.SelectCommand = cm;
            MySqlCommandBuilder cmbuilder = new MySqlCommandBuilder(adapter);
            adapter.Update(tTable);
        }
    }
}
