using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using eTrans.Modules;
using System.Windows.Forms;

using eTrans.Modules;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsBankTrans
    {
        public bool check_For_Duplication(int TransId, bool new_flag)
        {
            bool tResult;
            if (new_flag == true)
            {
                tResult = General.Chk_Rec_Exist("select Count(*) from BankTrans where TransId=" + TransId + "");
            }
            else
            {
                tResult = General.Chk_Rec_Exist("select Count(*) from BankTrans where TransId=" + TransId + "");
            }
            return tResult;
        }

        public bool SaveBankTrans(clsVBankTrans objVBankTrans, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "insert into [BankTrans]([TransId],[BankId],[DateT],[DrawAmt],[DeptAmt],[IsHiddenTrans],[CHNo],[CHDate],[Descr],[CompanyId])VALUES" +
                        "(" + objVBankTrans.TransId + "," + objVBankTrans.BankId + ",'" + objVBankTrans.DateT.ToShortDateString() + "'," + objVBankTrans.DrawAmt + "," + objVBankTrans.DeptAmt + "," + objVBankTrans.IsHiddenTrans + ",'" + objVBankTrans.CHNo + "','" + objVBankTrans.CHDate.ToShortDateString() + "','" + objVBankTrans.Descr + "'," + objVBankTrans.CompanyId + ")";
            }
            else
            {
                tQuery = "UPDATE [BankTrans] set [TransId]=" + objVBankTrans.TransId + ",[BankId]=" + objVBankTrans.BankId + ",[DateT]='" + objVBankTrans.DateT.ToShortDateString() + "',[DrawAmt]=" + objVBankTrans.DrawAmt + ",[DeptAmt]=" + objVBankTrans.DeptAmt + ",[IsHiddenTrans]=" + objVBankTrans.IsHiddenTrans + ",[CHNo]='" + objVBankTrans.CHNo + "',[CHDate]='" + objVBankTrans.CHDate.ToShortDateString() + "',[Descr]='" + objVBankTrans.Descr + "',[CompanyId]=" + objVBankTrans.CompanyId + " where TransId = " + objVBankTrans.TransId + "";
            }
            return (General.Execute_Query(tQuery));
        }

        public bool CountBankTrans()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select Count(*) from [BankTrans] where CompanyId = " + Variabl.gCompanyId + "");

            return tResult;
        }

        public clsVBankTrans GetBankTrans(string tTransId)
        {
            clsVBankTrans objVBankTrans = new clsVBankTrans();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from BankTrans where TransId = " + tTransId + " ");

            if (table.Rows.Count > 0)
            {
                objVBankTrans.TransId = Convert.ToInt32(table.Rows[0]["TransId"].ToString());
                //objVBankTrans.PONo = table.Rows[0]["PONo"].ToString();
                objVBankTrans.DateT = Convert.ToDateTime(table.Rows[0]["DateT"].ToString());

                objVBankTrans.BankId = Convert.ToInt32(table.Rows[0]["BankId"].ToString());
                objVBankTrans.CHDate = Convert.ToDateTime(table.Rows[0]["CHDate"].ToString());
                //objVBankTrans.CustomerId = table.Rows[0]["CustId"].ToString();
                objVBankTrans.CHNo = (table.Rows[0]["CHNo"].ToString());
                objVBankTrans.DrawAmt = Convert.ToInt32(table.Rows[0]["DrawAmt"].ToString());
                objVBankTrans.Descr = table.Rows[0]["Descr"].ToString();
                objVBankTrans.DeptAmt = Convert.ToInt32(table.Rows[0]["DeptAmt"].ToString());
                objVBankTrans.IsHiddenTrans = Convert.ToBoolean(table.Rows[0]["IsHiddenTrans"].ToString());
               

                objVBankTrans.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());

            }
            return objVBankTrans;
        }

        public bool DeleteBankTrans(string ttxtTransId, int BankId)
        {
            string tQuery = "";
            //foreach (DataRow dRow in tTable.Rows)
            //{
            //    tQuery = "";
            //    tQuery = " update QuoteSub set QuoteTally=False where QuoteId= " + tQuoteId + " And ItemId = " + dRow["ItemId"] + "";
            //    General.Execute_Query(tQuery);
            //}
            tQuery = " delete from [BankTrans] where TransId = " + ttxtTransId + "";
            return (General.Execute_Query(tQuery));
        }




       
    }
}
