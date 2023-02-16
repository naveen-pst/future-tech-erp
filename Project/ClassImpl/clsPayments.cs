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
    class clsPayments
    {
        public bool Check_Advances_For_Deletion(string Id, string PayId)
        {
            bool Check_Advances_For_Deletion = true;

            DataTable tbl = General.Get_DBRec_Details("Select * from FundTrans Where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " and Id=" + Id + " and FundTransId=" + PayId + "");

            if (tbl.Rows.Count > 0)
            {
                if (Convert.ToInt32(tbl.Rows[0]["P_R_A_TYPE"]) == Variabl.P_R_A_TYPE_ADVN_PAY)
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

        public bool DeleteFundTrans(string Id, string PayId)
        {
            DataTable tbl = General.Get_DBRec_Details("Select * from FundTrans Where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " and Id=" + Id + " and FundTransId=" + PayId + " Order By SlNo");

            if (tbl.Rows.Count > 0)
            {
                switch (Convert.ToInt32(tbl.Rows[0]["ExpIncId"]))
                {
                    case Variabl.EXP_ID_SUBCON:              //SubContract
                        if (Convert.ToInt32(tbl.Rows[0]["P_R_A_Type"]) == Variabl.P_R_A_TYPE_AGST_AUTO || Convert.ToInt32(tbl.Rows[0]["P_R_A_Type"]) == Variabl.P_R_A_TYPE_AGST_BILL)
                            OnDel_Update_SubCon(tbl);
                        else if (Convert.ToInt32(tbl.Rows[0]["P_R_A_Type"]) == Variabl.P_R_A_TYPE_OPEN_BAL)
                            OnDel_Update_SubCon_OpenBal(tbl);
                        break;

                    case Variabl.EXP_ID_PURCH:              //Vendor
                        if (Convert.ToInt32(tbl.Rows[0]["P_R_A_TYPE"]) == Variabl.P_R_A_TYPE_AGST_AUTO || Convert.ToInt32(tbl.Rows[0]["P_R_A_Type"]) == Variabl.P_R_A_TYPE_AGST_BILL)
                            OnDel_Update_Purch(tbl);
                        else if (Convert.ToInt32(tbl.Rows[0]["P_R_A_Type"]) == Variabl.P_R_A_TYPE_OPEN_BAL)
                            OnDel_Update_Purch_OpenBal(tbl);
                        break;

                    case Variabl.EXP_ID_SERVICEINV:              //Service Invoice In
                        if (Convert.ToInt32(tbl.Rows[0]["P_R_A_TYPE"]) == Variabl.P_R_A_TYPE_AGST_AUTO || Convert.ToInt32(tbl.Rows[0]["P_R_A_Type"]) == Variabl.P_R_A_TYPE_AGST_BILL)
                            OnDel_Update_Service(tbl);
                        else if (Convert.ToInt32(tbl.Rows[0]["P_R_A_Type"]) == Variabl.P_R_A_TYPE_OPEN_BAL)
                            OnDel_Update_Service_OpenBal(tbl);
                        break;
                }
                Delete_BankTrans(Id);
                
            }
            string tQuery = "";
            tQuery = "Delete from FundTrans Where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " and Id=" + Id + " and FundTransId=" + PayId;
            return (General.Execute_Query(tQuery));
        }


        private void OnDel_Update_SubCon(DataTable tbl)
        {
            //so before updating single row using track string
            //capture the supplier and the invoice number ALSO the dcids based on supplier & inv.No combinedly
            //then update all the records at a time

            int TmpSuppId = 0;

            if (tbl.Rows.Count > 0)
                TmpSuppId = General.Retrieve_Id("Select SuppId From Supplier Where SuppName='" + tbl.Rows[0]["PartyName"].ToString().Replace("'", "''") + "'");
            foreach (DataRow dRow in tbl.Rows)
            {
                General.Insert_Update_Delete("Update DcSubConIncoming Set Balance=Balance +" + dRow["Amt"] + " Where SuppId=" + TmpSuppId + " and InvNo='" + dRow["TrackBill"].ToString().Replace("'", "''") + "'");
            }
        }

        private void OnDel_Update_SubCon_OpenBal(DataTable tbl)
        {
            //so before updating single row using track string
            //capture the supplier and the invoice number ALSO the dcids based on supplier & inv.No combinedly
            //then update all the records at a time

            if (tbl.Rows.Count > 0)
            {

                General.Insert_Update_Delete("Update Supplier Set OpenBalPndg=OpenBalPndg+" + tbl.Rows[0]["Amt"] + " Where SuppName='" + tbl.Rows[0]["PartyName"].ToString().Replace("'", "''") + "'");
            }
        }

        private void OnDel_Update_Purch(DataTable tbl)
        {
            //so before updating single row using track string
            //capture the vendor and the invoice number ALSO the purchids based on vendor & inv.No combinedly
            //then update all the records at the time

            int TmpVendCode = 0;

            if (tbl.Rows.Count > 0)
                TmpVendCode = Convert.ToInt32(General.Retrieve_Id("Select VendId from Vendor Where VendName='" + tbl.Rows[0]["PartyName"].ToString().Replace("'", "''") + "'"));
            foreach (DataRow dRow in tbl.Rows)
            {
                General.Insert_Update_Delete("Update Purchase Set Balance=Balance+" + dRow["Amt"] + " Where VendId=" + TmpVendCode + " and InvNo='" + dRow["TrackBill"].ToString().Replace("'", "''") + "'");
            }
        }

        private void OnDel_Update_Purch_OpenBal(DataTable tbl)
        {
            //so before updating single row using track string
            //capture the vendor and the invoice number ALSO the purchids based on vendor & inv.No combinedly
            //then update all the records at the time

            if (tbl.Rows.Count > 0)
            {
                General.Insert_Update_Delete("Update Vendor Set OpenBalPndg=OpenBalPndg+" + tbl.Rows[0]["Amt"] + " Where VendName='" + tbl.Rows[0]["PartyName"].ToString().Replace("'", "''") + "'");
            }
        }

        private void OnDel_Update_Service(DataTable tbl)
        {
            //so before updating single row using track string
            //capture the vendor and the invoice number ALSO the purchids based on vendor & inv.No combinedly
            //then update all the records at the time

            int TmpVend = 0;

            if (tbl.Rows.Count > 0)

                TmpVend = General.Retrieve_Id("Select CustName from Customer Where CustName='" + tbl.Rows[0]["PartyName"].ToString().Replace("'", "''") + "'");
            foreach (DataRow dRow in tbl.Rows)
            {
                General.Insert_Update_Delete("Update ServiceInv Set Balance=Balance+" + dRow["Amt"] + " Where CustId=" + TmpVend + " and InvNoIn='" + dRow["TrackBill"].ToString().Replace("'", "''") + "'");

            }
        }

        private void OnDel_Update_Service_OpenBal(DataTable tbl)
        {
            //so before updating single row using track string
            //capture the vendor and the invoice number ALSO the purchids based on vendor & inv.No combinedly
            //then update all the records at the time
            if (tbl.Rows.Count > 0)
            {
                General.Insert_Update_Delete("Update ServiceCustomer Set OpenBalPndg=OpenBalPndg+" + tbl.Rows[0]["Amt"] + " Where CustName='" + tbl.Rows[0]["PartyName"].ToString().Replace("'", "''") + "'");
            }
        }

        public void Delete_BankTrans(string Id)
        {
            General.Insert_Update_Delete("Delete from BankTrans Where Id=" + Id);
        }

        public bool SavePayments(clsVPayments objVPayments, DataTable tTable)
        {
            string tQuery = "";

            tQuery = "INSERT INTO [FundTrans] ([Id],[FundTransId],[Date],[ExpIncId],[PartyName],[rBank],[BankId],[CHNo],[CHDate],[CHDateStatus],[TransDesc],[P_R_A],[P_R_A_SRC_DST],[SlNo],[P_R_A_Type],[Amt]" +
                    ",[TrackBill],[AmtBal],[IsExpense],[CompanyId]) VALUES " +
                    "(" + objVPayments.Id + "," + objVPayments.PayId + ",'" + objVPayments.PayDate.ToShortDateString() + "'," + objVPayments.ExpIncId + ",'" + objVPayments.ToWhom + "'," + objVPayments.rBank + "," + objVPayments.BankId + ",'" + objVPayments.ChNo + "','" + objVPayments.CHDate.ToShortDateString() + "'," + objVPayments.CHDateStatus + ",'" + objVPayments.Rem + "'," + Variabl.P_R_A_PAYMENT + "," + objVPayments.P_R_A_SRC_DST + "," + objVPayments.SlNo + "," + objVPayments.P_R_A_Type + "," + objVPayments.Amount + "" +
                    ",'" + objVPayments.TrackBill + "'," + objVPayments.AmtBal + ",true," + objVPayments.CompanyId + ")";

            return (General.Execute_Query(tQuery));
        }

        public bool UpdatePayments(clsVPayments objVPayments, DataTable tTable)
        {
            string tQuery = "";

            tQuery = "UPDATE [FundTrans] SET [FundTransId]=" + objVPayments.PayId + ",[Date]='" + objVPayments.PayDate.ToShortDateString() + "',[TransDesc]= '" + objVPayments.Rem + "',[P_R_A_SRC_DST]=" + objVPayments.P_R_A_SRC_DST + ",[CHNo] = '" + objVPayments.ChNo + "',[CHDate]='" + objVPayments.CHDate.ToShortDateString() + "',[CHDateStatus]=" + objVPayments.CHDateStatus + ",[rBank]=" + objVPayments.rBank + ",[BankId]=" + objVPayments.BankId + " WHERE [Id] = " + objVPayments.Id + "";

            return (General.Execute_Query(tQuery));
        }

        public bool CountDcInvoice()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select Count(*) from [FundTrans] where CompanyId = " + Variabl.gCompanyId + "");

            return tResult;
        }

        public clsVPayments GetDcInv(string tPayId)
        {
            clsVPayments objVPayments = new clsVPayments();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from FundTrans where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " and FundTransId=" + tPayId);

            if (table.Rows.Count > 0)
            {
                objVPayments.Id = Convert.ToInt32(table.Rows[0]["Id"].ToString());
                objVPayments.PayId = Convert.ToInt32(table.Rows[0]["FundTransId"].ToString());
                objVPayments.PayDate = Convert.ToDateTime(table.Rows[0]["Date"].ToString());
                objVPayments.ExpIncId = Convert.ToInt32(table.Rows[0]["ExpIncId"].ToString());
                objVPayments.ToWhom = table.Rows[0]["PartyName"].ToString();
                objVPayments.rBank = Convert.ToBoolean(table.Rows[0]["rBank"].ToString());
                objVPayments.BankId = Convert.ToInt32(table.Rows[0]["BankId"].ToString());
                objVPayments.ChNo = table.Rows[0]["CHNo"].ToString();
                objVPayments.CHDate = Convert.ToDateTime(table.Rows[0]["CHDate"].ToString());
                objVPayments.CHDateStatus = Convert.ToInt32(table.Rows[0]["CHDateStatus"].ToString());
                objVPayments.Rem = table.Rows[0]["TransDesc"].ToString();
                objVPayments.P_R_A = Convert.ToInt32(table.Rows[0]["P_R_A"].ToString());
                objVPayments.P_R_A_SRC_DST = Convert.ToInt32(table.Rows[0]["P_R_A_SRC_DST"].ToString());
                objVPayments.SlNo = Convert.ToInt32(table.Rows[0]["SlNo"].ToString());
                objVPayments.P_R_A_Type = Convert.ToInt32(table.Rows[0]["P_R_A_Type"].ToString());
                objVPayments.Amount = Convert.ToDecimal(table.Rows[0]["Amt"].ToString());
                objVPayments.TrackBill = table.Rows[0]["TrackBill"].ToString();
                objVPayments.AmtBal = Convert.ToDecimal(table.Rows[0]["AmtBal"].ToString());
                objVPayments.CompanyId = Variabl.gCompanyId;
            }
            return objVPayments;
        }


        public DataTable GetGridFundTrans(string tPayId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select SlNo as SlNo, TrackBill as BillNo,Amt as Amount from FundTrans where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " and FundTransId=" + tPayId);
            return table;
        }







    }
}
