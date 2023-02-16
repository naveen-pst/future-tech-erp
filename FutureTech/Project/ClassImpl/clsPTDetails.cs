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
    class clsPTDetails
    {
        public DataTable ClearPTDetailsGrid()
        {           
            string tQuery = "";
            tQuery = "select * from ProfessionalTax where PTDetailsId =0";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);            
            return table;
        }

        public DataTable GetGridPTDetails(int tCompanyId)
        { 
            string tQuery = "";
            tQuery = "select * from ProfessionalTax where CompanyId = " + tCompanyId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
          
            return table;
        }

        public void SaveGridPTDetails(DataTable tTable)
        {
            string tQuery = "";

            MySqlCommand cm = new MySqlCommand();
            cm.CommandType = CommandType.Text;
            cm.CommandText = "delete from ProfessionalTax where CompanyId = " + Variabl.gCompanyId + "";
            cm.Connection = ModConnection.GeneraloCon;
            cm.ExecuteNonQuery();

            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO [ProfessionalTax] ([CompanyId],[ProfessionalTaxAmount],[GrossAmountLowerRange],[GrossAmountUpperRange]) VALUES " +
                         "(" + dRow["CompanyId"] + "," + dRow["ProfessionalTaxAmount"] + "," + dRow["GrossAmountLowerRange"] + "," + dRow["GrossAmountUpperRange"] + ")";

                General.Execute_Query(tQuery);
            }
        }


        public bool DeleteGridViewPTDetails(int tPTDetailsId)
        {
            string tQuery = "";

            tQuery = " delete from ProfessionalTax where PTDetailsId = " + tPTDetailsId + "";
            return (General.Execute_Query(tQuery));

        }

    }
}
