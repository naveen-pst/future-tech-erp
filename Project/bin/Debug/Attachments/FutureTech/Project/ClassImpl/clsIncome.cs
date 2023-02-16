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
    class clsIncome
    {
        public bool SaveIncome(clsVIncome objVIncome, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "insert into [Income]([IncomeCode],[IncomeName],[IncomeDesc],[IsDirect])VALUES" +
                        "(" + objVIncome.IncomeCode + ",'" + objVIncome.IncomeName + "','" + objVIncome.IncomeDesc + "'," + objVIncome.IsDirect + ")";
            }
            else
            {
                tQuery = "UPDATE [Income] set [IncomeCode]=" + objVIncome.IncomeCode + ",[IncomeName]='" + objVIncome.IncomeName + "',[IncomeDesc]='" + objVIncome.IncomeDesc + "',[IsDirect]=" + objVIncome.IsDirect + " where IncomeCode = "+ objVIncome.IncomeCode +" ";
            }
            return (General.Execute_Query(tQuery));
        }


        public void LoadIncome(ListBox lstNames)
        {
            try
            {
                General.Load_List(lstNames, "Select IncomeCode,IncomeName from Income Order by IncomeCode");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public DataTable GetStaffDetails(string IncomeCode)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from [Income] where [IncomeCode]= " + IncomeCode +"");

            return table;
        }



    }
}
