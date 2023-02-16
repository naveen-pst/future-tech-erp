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
    class clsInvoiceL
    {
        public clsVInvoiceL GetCustomerDetails(ComboBox cmbCust, ListBox lstDcNo, DataGridViewComboBoxColumn ItemCode, bool tnew_flag)
        {
            int CustId;
            CustId = General.Retrieve_Id("Select CustId from customer where CustName='" + cmbCust.Text.Replace("'", "''") + "'");

            General.Load_GridCombo(ItemCode, "select * from Item where itemid in (select ItemId from Itemsub where nameid =" + CustId + " and classId=1)and  Hide=false ");
            if (ItemCode.Items.Count == 0)
                General.Load_GridCombo(ItemCode, "select * from Item  where Hide=false order by ItemCode");

            General.Load_List(lstDcNo, "select DcId,DcNo from DcOutgoingInv where CustId=" + CustId + " and (InvNo is Null or InvNo = '') Order by DcNo Asc");

            clsVInvoiceL objVInvoiceL = new clsVInvoiceL();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("Select * from DcOutgoingInv Where DcId = (Select Max(DcId) from DcOutgoingInv Where InvNo is not Null and InvNo<>'Nil' or InvNo <> '' and CustId=" + CustId + ")");
            if (table.Rows.Count > 0)
            {
                objVInvoiceL.DiscAmt = Convert.ToDecimal(table.Rows[0]["DiscAmt"].ToString());
                if (objVInvoiceL.DiscAmt > 0)
                    objVInvoiceL.DiscPerc = 0;
                objVInvoiceL.DiscPerc = Convert.ToDecimal(table.Rows[0]["DiscPerc"].ToString());
                if (objVInvoiceL.DiscPerc > 0)
                    objVInvoiceL.DiscAmt = 0;

                objVInvoiceL.PFAmt = Convert.ToDecimal(table.Rows[0]["PFAmt"].ToString());
                if (objVInvoiceL.PFAmt > 0)
                    objVInvoiceL.PFPerc = 0;
                objVInvoiceL.PFPerc = Convert.ToDecimal(table.Rows[0]["PFPerc"].ToString());
                if (objVInvoiceL.PFPerc > 0)
                    objVInvoiceL.PFAmt = 0;
                objVInvoiceL.ServTax = Convert.ToDecimal(table.Rows[0]["ServTax"].ToString());
                objVInvoiceL.CessOnServTax = Convert.ToDecimal(table.Rows[0]["CessOnServTax"].ToString());
                objVInvoiceL.HighCessOnServTax = Convert.ToDecimal(table.Rows[0]["HighCessOnServTax"].ToString());
                objVInvoiceL.VAT = Convert.ToDecimal(table.Rows[0]["VAT"].ToString());
                objVInvoiceL.KVATTaxableAmt = Convert.ToDecimal(table.Rows[0]["KVATTaxableAmt"].ToString());
                objVInvoiceL.InvRem = table.Rows[0]["InvRem"].ToString();
                objVInvoiceL.AnyOtherChrg = Convert.ToDecimal(table.Rows[0]["AnyOtherChrg"].ToString());
                
            }
            return objVInvoiceL;
        }

        public bool CountInvoice()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select * from [DcOutgoingInv] where CompanyId = " + Variabl.gCompanyId + "");

            return tResult;
        }

        public clsVInvoiceL DcOutgoingInv(string tDcNo, int tCustId, Button btnView)
        {
            clsVInvoiceL objVInvoiceL = new clsVInvoiceL();
            DataTable table = new DataTable();
            if (btnView.Enabled == true)
                table = General.Get_DBRec_Details("select * from DcOutgoingInv where DcId = " + tDcNo + " and CustId = " + tCustId + "");
            else
                table = General.Get_DBRec_Details("select * from DcOutgoingInv where DcNo = '" + tDcNo + "' and CustId = " + tCustId + "");

            if (table.Rows.Count > 0)
            {
                objVInvoiceL.DcId = Convert.ToInt32(table.Rows[0]["DcId"].ToString());
                objVInvoiceL.CustomerId = Convert.ToInt32(table.Rows[0]["CustId"].ToString());
                objVInvoiceL.InvNo = table.Rows[0]["InvNo"].ToString();

                if (table.Rows[0]["InvDate"].ToString() != "")
                    objVInvoiceL.InvDate = Convert.ToDateTime(table.Rows[0]["InvDate"].ToString());
                objVInvoiceL.eSugam = table.Rows[0]["eSugamNo"].ToString();
                if (table.Rows[0]["eSugamDt"].ToString() != "")
                    objVInvoiceL.eSugamDate = Convert.ToDateTime(table.Rows[0]["eSugamDt"].ToString());
                objVInvoiceL.PayTerm = table.Rows[0]["PayTerm"].ToString();
                objVInvoiceL.InvRem = table.Rows[0]["InvRem"].ToString();
                if (table.Rows[0]["DiscPerc"].ToString() != "")
                    objVInvoiceL.DiscPerc = Convert.ToDecimal(table.Rows[0]["DiscPerc"].ToString());
                objVInvoiceL.DiscAmt = Convert.ToDecimal(table.Rows[0]["DiscAmt"].ToString());
                objVInvoiceL.PFPerc = Convert.ToDecimal(table.Rows[0]["PFPerc"].ToString());
                objVInvoiceL.PFAmt = Convert.ToDecimal(table.Rows[0]["PFAmt"].ToString());
                objVInvoiceL.ServTax = Convert.ToDecimal(table.Rows[0]["ServTax"].ToString());
                objVInvoiceL.CessOnServTax = Convert.ToDecimal(table.Rows[0]["CessOnServTax"].ToString());
                objVInvoiceL.HighCessOnServTax = Convert.ToDecimal(table.Rows[0]["HighCessOnServTax"].ToString());
                objVInvoiceL.VAT = Convert.ToDecimal(table.Rows[0]["VAT"].ToString());
                objVInvoiceL.KVATTaxableAmt = Convert.ToDecimal(table.Rows[0]["KVATTaxableAmt"].ToString());
                objVInvoiceL.AnyOtherChrg = Convert.ToDecimal(table.Rows[0]["AnyOtherChrg"].ToString());
                objVInvoiceL.TotVal = Convert.ToDecimal(table.Rows[0]["TotVal"].ToString());              

                objVInvoiceL.CompanyId = Variabl.gCompanyId;
            }
            return objVInvoiceL;
        }

        public void Laod_GridDetails(DataGridViewComboBoxColumn ItemCode, DataGridViewTextBoxColumn ItemName, DataGridViewTextBoxColumn UOM)
        {
            //General.Load_GridCombo1(ItemName, "select ItemName from Item where Hide=false Order by ItemCode");
            General.Load_GridCombo(ItemCode, "select * from Item  where Hide=false order by ItemCode");
            //General.Load_GridCombo1(UOM, "select MeasureUnit from Item  where Hide=false order by ItemCode");
        }

        public DataTable GetGridInvoiceL(string tTmp,int tCustId, Button btnView)
        {
            DataTable table = new DataTable();
            if (btnView.Enabled == true)
                table = General.Get_DBRec_Details("select * from DcOutgoingSubInv where  DcId in(select DcId from DcOutgoingInv where InvNo='" + tTmp + "'and CustId=" + tCustId + ")" + " and DcRowRem<>\"NV\" ");
            else
                table = General.Get_DBRec_Details("select * from DcOutgoingSubInv where DcId = " + tTmp + " and DcRowRem<>\"NV\" order by SlNo");
            return table;
        }

        public bool UpdateInvoiceL(clsVInvoiceL objVInvoiceL, int NoOfItems)
        {
            string tQuery = "";

            tQuery = "UPDATE [DcOutgoingInv] set [InvNo]='" + objVInvoiceL.InvNo + "',[InvDate]='" + objVInvoiceL.InvDate.ToShortDateString() + "',[eSugamNo]='" + objVInvoiceL.eSugam + "',[eSugamDt]='" + objVInvoiceL.eSugamDate.ToShortDateString() + "'" +
                ",[PayTerm]='" + objVInvoiceL.PayTerm + "',[InvRem]='" + objVInvoiceL.InvRem + "',[DiscPerc]=" + objVInvoiceL.DiscPerc + ",[DiscAmt]=" + objVInvoiceL.DiscAmt + ",[PFPerc]=" + objVInvoiceL.PFPerc + ",[PFAmt]=" + objVInvoiceL.PFAmt + ",[ServTax]=" + objVInvoiceL.ServTax + ",[CessOnServTax]=" + objVInvoiceL.CessOnServTax + ",[HighCessOnServTax]=" + objVInvoiceL.HighCessOnServTax + ",[VAT]=" + objVInvoiceL.VAT + ",[KVATTaxableAmt]=" + objVInvoiceL.KVATTaxableAmt + ",[AnyOtherChrg]=" + objVInvoiceL.AnyOtherChrg + ",[TotVal]=" + objVInvoiceL.TotVal + ",[Balance]=" + objVInvoiceL.TotVal + " WHERE [DcId] = " + objVInvoiceL.DcId + " ";

            return (General.Execute_Query(tQuery));
        }

        public bool UpdateGridInvoiceL(clsVInvoiceL objVInvoiceL, int tDcId, int tSlNo)
        {
            string tQuery = "";
            tQuery = "UPDATE [DcOutgoingSubInv] set [Rate]=" + objVInvoiceL.Rate + ",[Discount]=" + objVInvoiceL.Discount + ",[AltQty]=" + objVInvoiceL.AltQty + " WHERE [DcId] = " + tDcId + " And [SlNo] = " + tSlNo + " ";

            return (General.Execute_Query(tQuery));
        }

        public clsVInvoiceL GetDcInv(string tTmp, int tCustId, Button btnView)
        {
            clsVInvoiceL objVInvoiceL = new clsVInvoiceL();
            DataTable table = new DataTable();
            if (btnView.Enabled == true)
                table = General.Get_DBRec_Details("select * from DcOutgoingInv where DcId = " + tTmp + " and CustId = " + tCustId + "");
            else
                table = General.Get_DBRec_Details("select * from DcOutgoingInv where DcNo = '" + tTmp + "' and CustId = " + tCustId + "");

            if (table.Rows.Count > 0)
            {
                objVInvoiceL.DcId = Convert.ToInt32(table.Rows[0]["DcId"].ToString());
                objVInvoiceL.CustomerId = Convert.ToInt32(table.Rows[0]["CustId"].ToString());
                objVInvoiceL.InvNo = table.Rows[0]["InvNo"].ToString();
                if (table.Rows[0]["InvDate"].ToString() != "")
                    objVInvoiceL.InvDate = Convert.ToDateTime(table.Rows[0]["InvDate"].ToString());
                objVInvoiceL.eSugam = table.Rows[0]["eSugamNo"].ToString();
                if (table.Rows[0]["eSugamDt"].ToString() != "")
                    objVInvoiceL.eSugamDate = Convert.ToDateTime(table.Rows[0]["eSugamDt"].ToString());
                objVInvoiceL.PayTerm = table.Rows[0]["PayTerm"].ToString();
                objVInvoiceL.InvRem = table.Rows[0]["InvRem"].ToString();
                if (table.Rows[0]["DiscPerc"].ToString() != "")
                    objVInvoiceL.DiscPerc = Convert.ToDecimal(table.Rows[0]["DiscPerc"].ToString());
                objVInvoiceL.DiscAmt = Convert.ToDecimal(table.Rows[0]["DiscAmt"].ToString());
                objVInvoiceL.PFPerc = Convert.ToDecimal(table.Rows[0]["PFPerc"].ToString());
                objVInvoiceL.PFAmt = Convert.ToDecimal(table.Rows[0]["PFAmt"].ToString());
                objVInvoiceL.ServTax = Convert.ToDecimal(table.Rows[0]["ServTax"].ToString());
                objVInvoiceL.CessOnServTax = Convert.ToDecimal(table.Rows[0]["CessOnServTax"].ToString());
                objVInvoiceL.HighCessOnServTax = Convert.ToDecimal(table.Rows[0]["HighCessOnServTax"].ToString());
                objVInvoiceL.VAT = Convert.ToDecimal(table.Rows[0]["VAT"].ToString());
                objVInvoiceL.KVATTaxableAmt = Convert.ToDecimal(table.Rows[0]["KVATTaxableAmt"].ToString());
                objVInvoiceL.AnyOtherChrg = Convert.ToDecimal(table.Rows[0]["AnyOtherChrg"].ToString());
                objVInvoiceL.TotVal = Convert.ToDecimal(table.Rows[0]["TotVal"].ToString());

                objVInvoiceL.CompanyId = Variabl.gCompanyId;
            }
            return objVInvoiceL;
        }

        public bool DeleteInvoiceL(clsVInvoiceL objVInvoiceL, String tInvNo, int tCustId)
        {
            string tQuery = "";

            tQuery = "UPDATE [DcOutgoingInv] set [InvNo]='" + objVInvoiceL.InvNo + "',[InvDate]='" + objVInvoiceL.InvDate.ToShortDateString() + "',[eSugamNo]='" + objVInvoiceL.eSugam + "',[eSugamDt]='" + objVInvoiceL.eSugamDate.ToShortDateString() + "'" +
                ",[PayTerm]='" + objVInvoiceL.PayTerm + "',[InvRem]='" + objVInvoiceL.InvRem + "',[DiscPerc]=" + objVInvoiceL.DiscPerc + ",[DiscAmt]=" + objVInvoiceL.DiscAmt + ",[PFPerc]=" + objVInvoiceL.PFPerc + ",[PFAmt]=" + objVInvoiceL.PFAmt + ",[ServTax]=" + objVInvoiceL.ServTax + ",[CessOnServTax]=" + objVInvoiceL.CessOnServTax + ",[HighCessOnServTax]=" + objVInvoiceL.HighCessOnServTax + ",[VAT]=" + objVInvoiceL.VAT + ",[KVATTaxableAmt]=" + objVInvoiceL.KVATTaxableAmt + ",[AnyOtherChrg]=" + objVInvoiceL.AnyOtherChrg + ",[TotVal]=" + objVInvoiceL.TotVal + ",[Balance]=" + objVInvoiceL.TotVal + " WHERE [InvNo] = '" + tInvNo + "' and [CustId]=" + tCustId + "";

            return (General.Execute_Query(tQuery));
        }

        public bool DeleteGridInvoiceL(clsVInvoiceL objVInvoiceL, int tDcId)
        {
            string tQuery = "";
            tQuery = "UPDATE [DcOutgoingSubInv] set [Rate]=" + objVInvoiceL.Rate + ",[Discount]=" + objVInvoiceL.Discount + ",[AltQty]=" + objVInvoiceL.AltQty + " WHERE [DcId] = " + tDcId + " ";

            return (General.Execute_Query(tQuery));
        }



    }
}
