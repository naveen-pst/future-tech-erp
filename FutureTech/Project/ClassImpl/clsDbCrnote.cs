using System;
using System.Collections.Generic;

using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

using eTrans.Modules;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsDbCrnote
    {
       public int VendId; //for purchase
       public int InvId;
       public string InvNo;
        
       public int ItemId;
       public string PONo;
       public decimal Qty;
       public decimal Qty1;
       public int POId;
       public int RejQty;
       public string Rem;

       public int SuppId; //for subcontract
       public int DcId;

       public int CustId;//for sales manufac
       public int DcInvId; 

        


       public void Load_Vend(ComboBox cboVendorName, string tQuery)
        {
            General.Load_Combo(cboVendorName, "select VendId,VendName from [Vendor] where VendId in (" + tQuery + ") Order by VendName");
        }

        public void Load_Supp(ComboBox cboSupplierName,string tQuery)
        {
            General.Load_Combo(cboSupplierName, "select SuppId,SuppName from [Supplier] where SuppId in (" + tQuery  + ") Order by SuppName");
        }

        public void Load_Cust(ComboBox cboCustomerName, string tQuery)
        {
            General.Load_Combo(cboCustomerName, "select CustId,CustName from [Customer] where CustId in (" + tQuery + ") Order by CustName");
        }

        public void Load_InvNo(ComboBox cmbInv)
        {
            switch (Variabl.gdcRinvRpo)
            {
                case "PURCH":
                    General.Load_Combo(cmbInv, "select InvId,InvNo from Purchase where VendId = " + VendId + " ");
                    break;
                case "SC":
                    General.Load_Combo(cmbInv, "select DcId,DcNo from DcSubConIncoming where SuppId = " + SuppId + " ");
                    break;
                case "MFG":
                    General.Load_Combo(cmbInv, "select DcInvId,DcNo from DcInv where CustId = " + CustId + " ");
                    break;
                case "LAB":
                    General.Load_Combo(cmbInv, "select DcId,DcNo from DcOutgoingInv where CustId = " + CustId + " ");

                    break;
            }
        }



        public void Laod_GridDetails(DataGridViewTextBoxColumn InvId, DataGridViewComboBoxColumn cboInvNo)
        {
            //VendId = General.Retrieve_Id("Select VendId from Vendor where VendName = " + cmbVend + " ");
            //General.Load_
            //VendId = General.Retrieve_Id("Select VendId from Vendor where VendName = '" + cmbVend.Text + "' ");
            switch (Variabl.gdcRinvRpo)
            {
                case "PURCH":
                    General.Load_GridCombo(cboInvNo, "select InvId,InvNo from [Purchase] where VendId = " + VendId + " ");
                    break;
                case "SC":
                    General.Load_GridCombo(cboInvNo, "select DcId,InvNo from [DcSubConIncoming] where SuppId = " + SuppId + " ");
                    break;
                case "MFG":
                    General.Load_GridCombo(cboInvNo, "select DcInvId,InvNo from [DcInv] where CustId = " + CustId + " ");
                    break;
                case "LAB":
                    General.Load_GridCombo(cboInvNo, "select DcId,InvNo from [DcOutgoingInv] where CustId = " + CustId + " ");
                    break;
            }
        }



        public void Laod_GridDetails1(DataGridViewTextBoxColumn ItemId, DataGridViewComboBoxColumn ItemCode)
        {
            switch (Variabl.gdcRinvRpo)
            {
                case "PURCH":
                    General.Load_GridCombo(ItemCode, "select * from Item where ItemId in( select ItemId from [PurchaseSub] where InvId = " + InvId + " ) ");
                    break;
                case "SC":
                    General.Load_GridCombo(ItemCode, "select * from Item where ItemId in( select ItemId from [DcSubConIncomingSub] where DcId = " + DcId + " ) ");
                    break;
                case "MFG":
                    General.Load_GridCombo(ItemCode, "select * from Item where ItemId in( select ItemId from [DcInvSub] where DcInvId = " + DcInvId + " ) ");
                    break;
                case "LAB":
                    General.Load_GridCombo(ItemCode, "select * from Item where ItemId in( select ItemId from [DcOutgoingSubInv] where DcId = " + DcId + " ) ");
                    break;
            }
        }




        //public DataTable LoadDescriptionDetls(string tINvNo, int cmbInv)
        //{
        //    DataTable table = new DataTable();
        //    table = General.Get_DBRec_Details("select InvId from Purchase where InvNo= " + tINvNo + "");
        //    return table;
        //}
        public DataTable LoadDescriptionDetls(int tINvId)
        {
            DataTable table = new DataTable();
            switch (Variabl.gdcRinvRpo)
            {
                case "PURCH":
                    table = General.Get_DBRec_Details("Select InvId,InvNo,Balance,TotVal,Credit,TDS,CreditAmt from Purchase where InvId= " + tINvId + " ");
                    break;
                case "SC":
                    table = General.Get_DBRec_Details("Select DcId,InvNo,Balance,TotVal,Credit,TDS,CreditAmt from DcSubConIncoming where DcId= " + tINvId + " ");
                    break;
                case "MFG":
                    table = General.Get_DBRec_Details("Select DcInvId,InvNo,Balance,TotVal,Debit,TDS,DebitAmt from DcInv where DcInvId= " + tINvId + " ");
                    break;
                case "LAB":
                    table = General.Get_DBRec_Details("Select DcId,InvNo,Balance,TotVal,Debit,TDS,DebitAmt from DcOutgoingInv where DcId= " + tINvId + " ");
                    break;
            }
            return table;
        }


        public DataTable LoadDescriptionDetls1(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("Select ItemName,ItemId,MeasureUnit, Rate from Item where ItemId= " + tItemId + " ");
            return table;
        }


        public DataTable LoadDrwCodeDescriptionDetls(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName from Item where ItemId=" + tItemId + "");
            return table;
        }



        public clsVDbCrnote GetDbCrnote(int tDcInvID)
        {
            clsVDbCrnote objVDbCrnote = new clsVDbCrnote();
            DataTable table = new DataTable();
            if (Variabl.gdcRinvRpo == "MFG")
            {
                table = General.Get_DBRec_Details("select * from DcInv where DcInvId = " + tDcInvID + " and DcInv=false ");
                if (table.Rows.Count > 0)
                {
                    if (Convert.ToDecimal(table.Rows[0]["Debit"]) != 0)
                        objVDbCrnote.Debit = Convert.ToInt16(table.Rows[0]["Debit"]);
                    else
                        objVDbCrnote.Debit = 0;

                    //if (Convert.ToDecimal(table.Rows[0]["credit"]) != 0)
                    //    objVDbCrnote.Credit = Convert.ToInt16(table.Rows[0]["credit"]);
                    //else
                    //    objVDbCrnote.Credit = 0;

                    if (Convert.ToDecimal(table.Rows[0]["TDS"]) != 0)
                        objVDbCrnote.TDS = Convert.ToInt16(table.Rows[0]["TDS"]);
                    else
                        objVDbCrnote.TDS = 0;

                    if (Convert.ToDecimal(table.Rows[0]["Balance"]) != 0)
                        objVDbCrnote.Balance = Convert.ToInt32(table.Rows[0]["Balance"]);
                    else
                        objVDbCrnote.Balance = 0;

                    if (Convert.ToDecimal(table.Rows[0]["DebitAmt"]) != 0)
                        objVDbCrnote.DebitAmt = Convert.ToInt32(table.Rows[0]["DebitAmt"]);
                    else
                        objVDbCrnote.DebitAmt = 0;

                    //if (Convert.ToDecimal(table.Rows[0]["CreditAmt"]) != 0)
                    //    objVDbCrnote.CreditAmt = Convert.ToInt32(table.Rows[0]["CreditAmt"]);
                    //else
                    //    objVDbCrnote.CreditAmt = 0;

                    if (table.Rows[0]["DebitRem"].ToString() != "")
                        objVDbCrnote.DebitRem = table.Rows[0]["DebitRem"].ToString();
                    else
                        objVDbCrnote.DebitRem = "";

                    //if (table.Rows[0]["CreditRem"].ToString() != "")
                    //    objVDbCrnote.CreditRem = table.Rows[0]["CreditRem"].ToString();
                    //else
                    //    objVDbCrnote.CreditRem = "";

                    if (Convert.ToDecimal(table.Rows[0]["DebitAmt"]) != 0)
                        objVDbCrnote.MaxDbCrAmt = objVDbCrnote.Balance + objVDbCrnote.DebitAmt;
                    else
                        objVDbCrnote.MaxDbCrAmt = 0;

                    objVDbCrnote.FromToWhom = "From Customer    : " + General.Retrieve_Name("select CustName from Customer where custId=" + table.Rows[0]["CustId"].ToString());
                    objVDbCrnote.CfromInvNo = "Towards Inv. No. : " + table.Rows[0]["InvNo"].ToString();
                }
            }
            else if (Variabl.gdcRinvRpo == "DCINV")
            {
                table = General.Get_DBRec_Details("select * from DcInv where DcInvId = " + tDcInvID + " and DcInv=true ");
                if (table.Rows.Count > 0)
                {
                    if (Convert.ToDecimal(table.Rows[0]["Debit"]) != 0)
                        objVDbCrnote.Debit = Convert.ToInt16(table.Rows[0]["Debit"]);
                    else
                        objVDbCrnote.Debit = 0;

                    //if (Convert.ToDecimal(table.Rows[0]["credit"]) != 0)
                    //    objVDbCrnote.Credit = Convert.ToInt16(table.Rows[0]["credit"]);
                    //else
                    //    objVDbCrnote.Credit = 0;

                    if (Convert.ToDecimal(table.Rows[0]["TDS"]) != 0)
                        objVDbCrnote.TDS = Convert.ToInt16(table.Rows[0]["TDS"]);
                    else
                        objVDbCrnote.TDS = 0;

                    if (Convert.ToDecimal(table.Rows[0]["Balance"]) != 0)
                        objVDbCrnote.Balance = Convert.ToInt32(table.Rows[0]["Balance"]);
                    else
                        objVDbCrnote.Balance = 0;

                    if (Convert.ToDecimal(table.Rows[0]["DebitAmt"]) != 0)
                        objVDbCrnote.DebitAmt = Convert.ToInt32(table.Rows[0]["DebitAmt"]);
                    else
                        objVDbCrnote.DebitAmt = 0;

                    //if (Convert.ToDecimal(table.Rows[0]["CreditAmt"]) != 0)
                    //    objVDbCrnote.CreditAmt = Convert.ToInt32(table.Rows[0]["CreditAmt"]);
                    //else
                    //    objVDbCrnote.CreditAmt = 0;

                    if (table.Rows[0]["DebitRem"].ToString() != "")
                        objVDbCrnote.DebitRem = table.Rows[0]["DebitRem"].ToString();
                    else
                        objVDbCrnote.DebitRem = "";

                    //if (table.Rows[0]["CreditRem"].ToString() != "")
                    //    objVDbCrnote.CreditRem = table.Rows[0]["CreditRem"].ToString();
                    //else
                    //    objVDbCrnote.CreditRem = "";

                    if (Convert.ToDecimal(table.Rows[0]["DebitAmt"]) != 0)
                        objVDbCrnote.MaxDbCrAmt = objVDbCrnote.Balance + objVDbCrnote.DebitAmt;
                    else
                        objVDbCrnote.MaxDbCrAmt = 0;

                    objVDbCrnote.FromToWhom = "From Customer    : " + General.Retrieve_Name("select CustName from Customer where custId=" + table.Rows[0]["CustId"].ToString());
                    objVDbCrnote.CfromInvNo = "Towards Inv. No. : " + table.Rows[0]["InvNo"].ToString();
                }
            }
            else if (Variabl.gdcRinvRpo == "LAB")
            {
            }
            else if (Variabl.gdcRinvRpo == "SC")
            {
            }
            else if (Variabl.gdcRinvRpo == "PURCH")
            {
                table = General.Get_DBRec_Details("select CreditAmt,CreditRem,Balance,InvNo,VendId,credit,tds from Purchase where InvId=" + Variabl.gDcInvoiceID + "");
                if (table.Rows.Count > 0)
                {
                    //if (Convert.ToDecimal(table.Rows[0]["Debit"]) != 0)
                    //    objVDbCrnote.Debit = Convert.ToInt16(table.Rows[0]["Debit"]);
                    //else
                    //    objVDbCrnote.Debit = 0;

                    if (Convert.ToDecimal(table.Rows[0]["credit"]) != 0)
                        objVDbCrnote.Credit = Convert.ToInt16(table.Rows[0]["credit"]);
                    else
                        objVDbCrnote.Credit = 0;

                    if (Convert.ToDecimal(table.Rows[0]["TDS"]) != 0)
                        objVDbCrnote.TDS = Convert.ToInt16(table.Rows[0]["TDS"]);
                    else
                        objVDbCrnote.TDS = 0;

                    if (Convert.ToDecimal(table.Rows[0]["Balance"]) != 0)
                        objVDbCrnote.Balance = Convert.ToInt32(table.Rows[0]["Balance"]);
                    else
                        objVDbCrnote.Balance = 0;

                    //if (Convert.ToDecimal(table.Rows[0]["DebitAmt"]) != 0)
                    //    objVDbCrnote.DebitAmt = Convert.ToInt32(table.Rows[0]["DebitAmt"]);
                    //else
                    //    objVDbCrnote.DebitAmt = 0;

                    if (Convert.ToDecimal(table.Rows[0]["CreditAmt"]) != 0)
                        objVDbCrnote.CreditAmt = Convert.ToInt32(table.Rows[0]["CreditAmt"]);
                    else
                        objVDbCrnote.CreditAmt = 0;

                    //if (table.Rows[0]["DebitRem"].ToString() != "")
                    //    objVDbCrnote.DebitRem = table.Rows[0]["DebitRem"].ToString();
                    //else
                    //    objVDbCrnote.DebitRem = "";

                    if (table.Rows[0]["CreditRem"].ToString() != "")
                        objVDbCrnote.CreditRem = table.Rows[0]["CreditRem"].ToString();
                    else
                        objVDbCrnote.CreditRem = "";

                    if (Convert.ToDecimal(table.Rows[0]["CreditAmt"]) != 0)
                        objVDbCrnote.MaxDbCrAmt = objVDbCrnote.Balance + objVDbCrnote.CreditAmt;
                    else
                        objVDbCrnote.MaxDbCrAmt = 0;

                    objVDbCrnote.FromToWhom = "From Customer    : " + General.Retrieve_Name("select VendName from Vendor where VendId=" + table.Rows[0]["VendId"].ToString());
                    objVDbCrnote.CfromInvNo = "Towards Inv. No. : " + table.Rows[0]["InvNo"].ToString();
                }
            }
            else if (Variabl.gdcRinvRpo == "SER")
            {
            }
            
            return objVDbCrnote;
        }


        public bool SaveDbCrNote(clsVDbCrnote objVDbCrnote)
        {
            string tQuery = "";
            if (Variabl.gdcRinvRpo == "MFG")
            {
                tQuery = "UPDATE [DcInv] set [Debit]=" + objVDbCrnote.Debit + ",[TDS]=" + objVDbCrnote.TDS + ",[Balance]=" + objVDbCrnote.Balance + ",[DebitAmt]=" + objVDbCrnote.DebitAmt + ",[DebitRem]='" + objVDbCrnote.DebitRem + "' WHERE [InvNo] = '" + Variabl.gC_InvoiceNo + "'";
            }
            else if (Variabl.gdcRinvRpo == "DCINV")
            {
                tQuery = "UPDATE [DcInv] set [Debit]=" + objVDbCrnote.Debit + ",[TDS]=" + objVDbCrnote.TDS + ",[Balance]=" + objVDbCrnote.Balance + ",[DebitAmt]=" + objVDbCrnote.DebitAmt + ",[DebitRem]='" + objVDbCrnote.DebitRem + "' WHERE  [DcInv] = true And [InvNo] = '" + Variabl.gC_InvoiceNo + "'";
            }
            else if (Variabl.gdcRinvRpo == "LAB")
            {
                tQuery = "UPDATE [DcOutgoingInv] set [Debit]=" + objVDbCrnote.Debit + ",[TDS]=" + objVDbCrnote.TDS + ",[Balance]=" + objVDbCrnote.Balance + ",[DebitAmt]=" + objVDbCrnote.DebitAmt + ",[DebitRem]='" + objVDbCrnote.DebitRem + "' WHERE   [InvNo] = '" + Variabl.gC_InvoiceNo + "'";
            }
            else if (Variabl.gdcRinvRpo == "SC")
            {
                tQuery = "UPDATE [DcSubConIncoming] set [Credit]=" + objVDbCrnote.Credit + ",[TDS]=" + objVDbCrnote.TDS + ",[Balance]=" + objVDbCrnote.Balance + ",[CreditAmt]=" + objVDbCrnote.CreditAmt + ",[CreditRem]='" + objVDbCrnote.CreditRem + "' WHERE   [InvNo] = '" + Variabl.gC_InvoiceNo + "'";
            }
            //else if (Variabl.gdcRinvRpo == "PURCH")
            //{
            //    tQuery = "UPDATE [Purchase] set [credit]=" + objVDbCrnote.Credit + ",[TDS]=" + objVDbCrnote.TDS + ",[Balance]=" + objVDbCrnote.Balance + ",[CreditAmt]=" + objVDbCrnote.CreditAmt + " WHERE [InvId] = " + Variabl.InvId + "";  //where InvId=" + Variabl.InvId + "
            //}
            else if (Variabl.gdcRinvRpo == "SER")
            {
                if (Variabl.gServiceBillsIn == true)
                    tQuery = "UPDATE [ServiceInv] set [Debit]=" + objVDbCrnote.Debit + ",[TDS]=" + objVDbCrnote.TDS + ",[Balance]=" + objVDbCrnote.Balance + ",[DebitAmt]=" + objVDbCrnote.DebitAmt + ",[DebitRem]='" + objVDbCrnote.DebitRem + "' WHERE [InvNoIn] = '" + Variabl.gC_InvoiceNo + "'";
                else
                    tQuery = "UPDATE [ServiceInv] set [Debit]=" + objVDbCrnote.Debit + ",[TDS]=" + objVDbCrnote.TDS + ",[Balance]=" + objVDbCrnote.Balance + ",[DebitAmt]=" + objVDbCrnote.DebitAmt + ",[DebitRem]='" + objVDbCrnote.DebitRem + "' WHERE [InvNo] = '" + Variabl.gC_InvoiceNo + "'";
            }

            return (General.Execute_Query(tQuery));
        }
    }
}
