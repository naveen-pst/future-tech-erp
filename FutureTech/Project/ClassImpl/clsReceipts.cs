using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

using eTrans.ClassDomain;
using eTrans.ClassImpl;
using eTrans.Modules;
using eTrans.Forms;

namespace eTrans.ClassImpl
{
    class clsReceipts
    {


        public bool Check_Advances_For_Deletion(string Id, string ReceId)
        {
            bool Check_Advances_For_Deletion = true;

            DataTable tbl = General.Get_DBRec_Details("Select * from FundTrans Where IsExpense=False and P_R_A=" + Variabl.P_R_A_RECEIPT + " and Id=" + Id + " and FundTransId=" + ReceId + "");

            if (tbl.Rows.Count > 0)
            {
                if (Convert.ToInt32(tbl.Rows[0]["P_R_A_TYPE"]) == Variabl.P_R_A_TYPE_ADVN_RCPT)
                {
                    if (Convert.ToDecimal(tbl.Rows[0]["Amt"]) != Convert.ToDecimal(tbl.Rows[0]["AmtBal"]))
                    {
                        MessageBox.Show("This Cash Flow has some reference records on Adjustment Screen" + Environment.NewLine + "So You cannot delete this record", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                        Check_Advances_For_Deletion = false;
                    }
                }
            }
            return Check_Advances_For_Deletion;
        }

        public bool DeleteFundTrans(string Id, string ReceId)
        {
            DataTable tbl = General.Get_DBRec_Details("Select * from FundTrans Where IsExpense=False and P_R_A=" + Variabl.P_R_A_RECEIPT + " and Id=" + Id + " and FundTransId=" + ReceId + " Order By SlNo");

            if (tbl.Rows.Count > 0)
            {
                switch (Convert.ToInt32(tbl.Rows[0]["ExpIncId"]))
                {
                    case Variabl.INC_ID_SALES_LAB:              //Labour Sales
                        if (Convert.ToInt32(tbl.Rows[0]["P_R_A_Type"]) == Variabl.P_R_A_TYPE_AGST_AUTO || Convert.ToInt32(tbl.Rows[0]["P_R_A_Type"]) == Variabl.P_R_A_TYPE_AGST_BILL)
                            OnDel_Update_Sales_Lab(tbl);
                        else if (Convert.ToInt32(tbl.Rows[0]["P_R_A_Type"]) == Variabl.P_R_A_TYPE_OPEN_BAL)
                            OnDel_Update_Cust(tbl);
                        break;

                    case Variabl.INC_ID_SALES_MFG:              //Mfg Sales
                        if (Convert.ToInt32(tbl.Rows[0]["P_R_A_TYPE"]) == Variabl.P_R_A_TYPE_AGST_AUTO || Convert.ToInt32(tbl.Rows[0]["P_R_A_Type"]) == Variabl.P_R_A_TYPE_AGST_BILL)
                            OnDel_Update_Sales_Mfg(tbl);
                        else if (Convert.ToInt32(tbl.Rows[0]["P_R_A_Type"]) == Variabl.P_R_A_TYPE_OPEN_BAL)
                            OnDel_Update_Cust(tbl);
                        break;

                    case Variabl.INC_ID_SERVICE_OUTGOING:              //Service Bill Outgoing
                        if (Convert.ToInt32(tbl.Rows[0]["P_R_A_TYPE"]) == Variabl.P_R_A_TYPE_AGST_AUTO || Convert.ToInt32(tbl.Rows[0]["P_R_A_Type"]) == Variabl.P_R_A_TYPE_AGST_BILL)
                            OnDel_Update_Service_Out(tbl);
                        else if (Convert.ToInt32(tbl.Rows[0]["P_R_A_Type"]) == Variabl.P_R_A_TYPE_OPEN_BAL)
                            OnDel_Update_Service(tbl);
                        break;
                }
                Delete_BankTrans(Id);

            }
            string tQuery = "";
            tQuery = "Delete from FundTrans Where IsExpense=False and P_R_A=" + Variabl.P_R_A_RECEIPT + " and Id=" + Id + " and FundTransId=" + ReceId;
            return (General.Execute_Query(tQuery));
        }

        public bool CountDcInvoice()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select count(*) from [FundTrans] where CompanyId = " + Variabl.gCompanyId + "");

            return tResult;
        }

        public void Delete_BankTrans(string Id)
        {
            General.Insert_Update_Delete("Delete from BankTrans Where Id=" + Id);
        }

        private void OnDel_Update_Sales_Lab(DataTable tbl)
        {
            //so before updating single row using track string
            //capture the supplier and the invoice number ALSO the dcids based on supplier & inv.No combinedly
            //then update all the records at a time

            int TmpCustId = 0;

            if (tbl.Rows.Count > 0)
                TmpCustId = General.Retrieve_Id("Select CustId From Customer Where CustName='" + tbl.Rows[0]["PartyName"].ToString().Replace("'", "''") + "'");
            foreach (DataRow dRow in tbl.Rows)
            {
                General.Insert_Update_Delete("Update DcOutGoingInv Set Balance=Balance +" + dRow["Amt"] + " Where CustId=" + TmpCustId + " and InvNo='" + dRow["TrackBill"].ToString().Replace("'", "''") + "'");
            }
        }


        private void OnDel_Update_Cust(DataTable tbl)
        {
            //so before updating single row using track string
            //capture the supplier and the invoice number ALSO the dcids based on supplier & inv.No combinedly
            //then update all the records at a time

            if (tbl.Rows.Count > 0)
            {

                General.Insert_Update_Delete("Update Customer Set OpenBalPndg=OpenBalPndg+" + tbl.Rows[0]["Amt"] + " Where CustName='" + tbl.Rows[0]["PartyName"].ToString().Replace("'", "''") + "'");
            }
        }

        private void OnDel_Update_Sales_Mfg(DataTable tbl)
        {
            //so before updating single row using track string
            //capture the supplier and the invoice number ALSO the dcids based on supplier & inv.No combinedly
            //then update all the records at a time

            int TmpCustId = 0;

            if (tbl.Rows.Count > 0)
                TmpCustId = General.Retrieve_Id("Select CustId From Customer Where CustName='" + tbl.Rows[0]["PartyName"].ToString().Replace("'", "''") + "'");
            foreach (DataRow dRow in tbl.Rows)
            {
                General.Insert_Update_Delete("Update DcInv Set Balance=Balance +" + dRow["Amt"] + " Where CustId=" + TmpCustId + " and InvNo='" + dRow["TrackBill"].ToString().Replace("'", "''") + "'");
            }
        }

        private void OnDel_Update_Service_Out(DataTable tbl)
        {
            //so before updating single row using track string
            //capture the supplier and the invoice number ALSO the dcids based on supplier & inv.No combinedly
            //then update all the records at a time

            int TmpCustId = 0;

            if (tbl.Rows.Count > 0)
                TmpCustId = General.Retrieve_Id("Select CustId From ServiceCustomer Where CustName='" + tbl.Rows[0]["PartyName"].ToString().Replace("'", "''") + "'");
            foreach (DataRow dRow in tbl.Rows)
            {
                General.Insert_Update_Delete("Update ServiceInv Set Balance=Balance +" + dRow["Amt"] + " Where CustId=" + TmpCustId + " and InvNo='" + dRow["TrackBill"].ToString().Replace("'", "''") + "'");
            }
        }


        private void OnDel_Update_Service(DataTable tbl)
        {
            //so before updating single row using track string
            //capture the supplier and the invoice number ALSO the dcids based on supplier & inv.No combinedly
            //then update all the records at a time

            if (tbl.Rows.Count > 0)
            {

                General.Insert_Update_Delete("Update ServiceCustomer Set OpenBalPndg=OpenBalPndg+" + tbl.Rows[0]["Amt"] + " Where CustName='" + tbl.Rows[0]["PartyName"].ToString().Replace("'", "''") + "'");
            }
        }

        public bool SaveReceipts(clsVReceipts objVReceipts, DataTable tTable)
        {
            string tQuery = "";

            tQuery = "INSERT INTO [FundTrans] ([Id],[FundTransId],[Date],[ExpIncId],[PartyName],[rBank],[BankId],[CHNo],[CHDate],[CHDateStatus],[TransDesc],[P_R_A],[P_R_A_SRC_DST],[SlNo],[P_R_A_Type],[Amt]" +
                    ",[TrackBill],[AmtBal],[IsExpense],[CompanyId]) VALUES " +
                    "(" + objVReceipts.Id + "," + objVReceipts.PayId + ",'" + objVReceipts.PayDate + "'," + objVReceipts.ExpIncId + ",'" + objVReceipts.ToWhom + "'," + objVReceipts.rBank + "," + objVReceipts.BankId + ",'" + objVReceipts.ChNo + "','" + objVReceipts.CHDate.ToShortDateString() + "'," + objVReceipts.CHDateStatus + ",'" + objVReceipts.Rem + "'," + Variabl.P_R_A_RECEIPT + "," + objVReceipts.P_R_A_SRC_DST + "," + objVReceipts.SlNo + "," + objVReceipts.P_R_A_Type + "," + objVReceipts.Amount + "" +
                    ",'" + objVReceipts.TrackBill + "'," + objVReceipts.AmtBal + "," + objVReceipts.IsExpense + "," + objVReceipts.CompanyId + ")";

            return (General.Execute_Query(tQuery));
        }

        public bool UpdateReceipts(clsVReceipts objVReceipts, DataTable tTable)
        {
            string tQuery = "";

            tQuery = "UPDATE [FundTrans] SET [FundTransId]=" + objVReceipts.PayId + ",[Date]='" + objVReceipts.PayDate.ToShortDateString() + "',[TransDesc]= '" + objVReceipts.Rem + "',[P_R_A_SRC_DST]=" + objVReceipts.P_R_A_SRC_DST + ",[CHNo] = '" + objVReceipts.ChNo + "',[CHDate]='" + objVReceipts.CHDate.ToShortDateString() + "',[CHDateStatus]=" + objVReceipts.CHDateStatus + ",[rBank]=" + objVReceipts.rBank + ",[BankId]=" + objVReceipts.BankId + " WHERE [Id] = " + objVReceipts.Id + "";

            return (General.Execute_Query(tQuery));
        }

        public clsVReceipts GetDcInv(string tPayId)
        {
            clsVReceipts objVReceipts = new clsVReceipts();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from FundTrans where IsExpense=False and P_R_A=" + Variabl.P_R_A_RECEIPT + " and FundTransId=" + tPayId);

            if (table.Rows.Count > 0)
            {
                objVReceipts.Id = Convert.ToInt32(table.Rows[0]["Id"].ToString());
                objVReceipts.PayId = Convert.ToInt32(table.Rows[0]["FundTransId"].ToString());
                objVReceipts.PayDate = Convert.ToDateTime(table.Rows[0]["Date"].ToString());
                objVReceipts.ExpIncId = Convert.ToInt32(table.Rows[0]["ExpIncId"].ToString());
                objVReceipts.ToWhom = table.Rows[0]["PartyName"].ToString();
                objVReceipts.rBank = Convert.ToBoolean(table.Rows[0]["rBank"].ToString());
                objVReceipts.BankId = Convert.ToInt32(table.Rows[0]["BankId"].ToString());
                objVReceipts.ChNo = table.Rows[0]["CHNo"].ToString();
                objVReceipts.CHDate = Convert.ToDateTime(table.Rows[0]["CHDate"].ToString());
                objVReceipts.CHDateStatus = Convert.ToInt32(table.Rows[0]["CHDateStatus"].ToString());
                objVReceipts.Rem = table.Rows[0]["TransDesc"].ToString();
                objVReceipts.P_R_A = Convert.ToInt32(table.Rows[0]["P_R_A"].ToString());
                objVReceipts.P_R_A_SRC_DST = Convert.ToInt32(table.Rows[0]["P_R_A_SRC_DST"].ToString());
                objVReceipts.SlNo = Convert.ToInt32(table.Rows[0]["SlNo"].ToString());
                objVReceipts.P_R_A_Type = Convert.ToInt32(table.Rows[0]["P_R_A_Type"].ToString());
                objVReceipts.Amount = Convert.ToInt32(table.Rows[0]["Amt"].ToString());
                objVReceipts.TrackBill = table.Rows[0]["TrackBill"].ToString();
                objVReceipts.AmtBal = Convert.ToInt32(table.Rows[0]["AmtBal"].ToString());
                objVReceipts.CompanyId = Variabl.gCompanyId;
            }
            return objVReceipts;
        }

        public DataTable GetGridFundTrans(string tPayId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select SlNo as SlNo, TrackBill as BillNo,Amt as Amount from FundTrans where IsExpense=False and P_R_A=" + Variabl.P_R_A_RECEIPT + " and FundTransId=" + tPayId);
            return table;
        }





    }
}
