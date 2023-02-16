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
    class clsExpense
    {
        public bool SaveExpense(clsVExpense objVExpense, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "insert into [Expense]([ExpenseCode],[ExpenseName],[ExpenseDesc],[IsDirect])VALUES" +
                        "(" + objVExpense.ExpenseCode + ",'" + objVExpense.ExpenseName + "','" + objVExpense.ExpenseDesc + "'," + objVExpense.IsDirect + ")";
            }
            else
            {
                tQuery = "UPDATE [Expense] set [ExpenseCode]=" + objVExpense.ExpenseCode + ",[ExpenseName]='" + objVExpense.ExpenseName + "',[ExpenseDesc]='" + objVExpense.ExpenseDesc + "',[IsDirect]=" + objVExpense.IsDirect + " where ExpenseCode = " + objVExpense.ExpenseCode + "";
            }
            return (General.Execute_Query(tQuery));
        }


        public void LoadExpense(ListBox lstNames)
        {
            try
            {
                General.Load_List(lstNames, "Select ExpenseCode,ExpenseName from Expense Order by ExpenseCode");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public DataTable GetStaffDetails(string ExpenseCode)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from [Expense] where [ExpenseCode]= " + ExpenseCode + "");

            return table;
        }

    }
}
