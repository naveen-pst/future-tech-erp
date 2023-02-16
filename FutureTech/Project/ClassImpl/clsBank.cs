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
    class clsBank
    {
        public bool SaveBankMaster(clsVBank objVBank, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "insert into [Banks]([BankId],[BankName],[BankOPBal],[IsDebit],[CreditLimit],[CompanyId])VALUES" +
                        "(" + objVBank.BankId + ",'" + objVBank.BankName + "'," + objVBank.BankOPBal + "," + objVBank.IsDebit + "," + objVBank.CreditLimit + "," + objVBank.CompanyId + ")";
            }
            else
            {
                tQuery = "UPDATE [Banks] set [BankId]=" + objVBank.BankId + ",[BankName]='" + objVBank.BankName + "',[BankOPBal]=" + objVBank.BankOPBal + ",[IsDebit]=" + objVBank.IsDebit + ",[CreditLimit]=" + objVBank.CreditLimit + ",[CompanyId]=" + objVBank.CompanyId + " WHERE [BankId] = " + objVBank.BankId + "";
            }
            return (General.Execute_Query(tQuery));
        }


        public void LoadBank(ListBox lstNames)
        {
            try
            {
                General.Load_List(lstNames, "Select BankId,BankName from Banks Order by BankName");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public DataTable GetStaffDetails(string tBankId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from [Banks] where [BankId]= " + tBankId + " ");

            return table;
        }


















    }
}
