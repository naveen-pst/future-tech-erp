using System;
using System.Collections.Generic;

using System.Text;
using System.Windows.Forms;
using System.Data;
using MySql.Data.MySqlClient;

using eTrans.Modules;
using eTrans.ClassImpl;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsInvoice
    {
        public clsVInvoice GetCustomerDetails(ComboBox cmbCust, ListBox lstDcNo, DataGridViewComboBoxColumn ItemCode, bool tnew_flag)
        {
            int CustId;
            CustId = General.Retrieve_Id("Select CustId from customer where CustName='" + cmbCust.Text.Replace("'", "''") + "'");

            General.Load_GridCombo(ItemCode, "select * from Item where itemid in (select ItemId from Itemsub where nameid =" + CustId + " and classId=1)and  Hide=false ");
            if (ItemCode.Items.Count == 0)
                General.Load_GridCombo(ItemCode, "select * from Item  where Hide=false order by ItemCode");

            General.Load_List(lstDcNo, "select DcInvId,DcNo from DcInv where CustId=" + CustId + " and InvNo is Null Order by DcNo Asc");

            clsVInvoice objVInvoice = new clsVInvoice();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("Select * from DcInv Where DcInvId = (Select Max(DcInvId) from DcInv Where InvNo is not Null and InvNo<>'Nil' and CustId=" + CustId + ")");
            if (table.Rows.Count > 0)
            {
                objVInvoice.PFAmt = Convert.ToDecimal(table.Rows[0]["PackForwdRS"].ToString());
                if (objVInvoice.PFAmt > 0)
                    objVInvoice.PFPerc = 0;
                objVInvoice.PFPerc = Convert.ToDecimal(table.Rows[0]["PackForwdPer"].ToString());
                if (objVInvoice.PFPerc > 0)
                objVInvoice.PFAmt = 0;
                objVInvoice.Excise = Convert.ToDecimal(table.Rows[0]["Excise"].ToString());
                objVInvoice.CessED = Convert.ToDecimal(table.Rows[0]["cessOnED"].ToString());
                objVInvoice.HighCessED = Convert.ToDecimal(table.Rows[0]["HighCessOnED"].ToString());
                objVInvoice.VATPerc = Convert.ToDecimal(table.Rows[0]["VAT"].ToString());
                objVInvoice.CSTPerc = Convert.ToDecimal(table.Rows[0]["CST"].ToString());
                objVInvoice.InvRem = table.Rows[0]["InvRem"].ToString();
                objVInvoice.TransChrgs = Convert.ToDecimal(table.Rows[0]["TransCharge"].ToString());
                if (General.Chk_Rec_Exist("Select Count(*) from DCInv Where IsFormC=True and CustId=" + CustId) == true)
                    objVInvoice.CST = Convert.ToBoolean(table.Rows[0]["IsFormC"]);
            }
            return objVInvoice;
        }

        public bool CountInvoice()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select * from [DcInv] where CompanyId = " + Variabl.gCompanyId + "");

            return tResult;
        }

        public clsVInvoice GetDcInv(string tDcNo, int tCustId, Button btnView)
        {
            clsVInvoice objVInvoice = new clsVInvoice();
            DataTable table = new DataTable();
            if (btnView.Enabled == true)
                table = General.Get_DBRec_Details("select * from DcInv where DcInvId = " + tDcNo + " and CustId = " + tCustId + "and dcinv=false");
            else
                table = General.Get_DBRec_Details("select * from DcInv where DcNo = '" + tDcNo + "' and CustId = " + tCustId + "");

            if (table.Rows.Count > 0)
            {
                objVInvoice.DcInvId = Convert.ToInt32(table.Rows[0]["DcInvId"].ToString());
                objVInvoice.CustomerId = Convert.ToInt32(table.Rows[0]["CustId"].ToString());
                objVInvoice.InvNo = table.Rows[0]["InvNo"].ToString();
                objVInvoice.DcNo = tDcNo;
                if (table.Rows[0]["InvDate"].ToString() != "")
                    objVInvoice.InvDate = Convert.ToDateTime(table.Rows[0]["InvDate"].ToString());
                objVInvoice.Consignee = table.Rows[0]["CustIdTemp"].ToString();
                objVInvoice.eSugam = table.Rows[0]["eSugamNo"].ToString();
                if (table.Rows[0]["eSugamDt"].ToString() != "")
                    objVInvoice.eSugamDate = Convert.ToDateTime(table.Rows[0]["eSugamDt"].ToString());
                objVInvoice.ct3 = table.Rows[0]["CT3NO"].ToString();
                objVInvoice.PayTerm = table.Rows[0]["PayTerm"].ToString();
                objVInvoice.InvRem = table.Rows[0]["InvRem"].ToString();
                objVInvoice.PLA = Convert.ToInt16(table.Rows[0]["PLANo"].ToString());
                if (table.Rows[0]["DiscountPer"].ToString() != "")
                    objVInvoice.discPerc = Convert.ToDecimal(table.Rows[0]["DiscountPer"].ToString());
                objVInvoice.discAmt = Convert.ToDecimal(table.Rows[0]["DiscountRs"].ToString());
                objVInvoice.PFPerc = Convert.ToDecimal(table.Rows[0]["PackForwdPer"].ToString());
                objVInvoice.PFAmt = Convert.ToDecimal(table.Rows[0]["PackForwdRS"].ToString());
                objVInvoice.Excise = Convert.ToDecimal(table.Rows[0]["Excise"].ToString());
                objVInvoice.CessED = Convert.ToDecimal(table.Rows[0]["cessOnED"].ToString());
                objVInvoice.HighCessED = Convert.ToDecimal(table.Rows[0]["HighCessOnED"].ToString());
                objVInvoice.VATPerc = Convert.ToDecimal(table.Rows[0]["VAT"].ToString());
                objVInvoice.CSTPerc = Convert.ToDecimal(table.Rows[0]["CST"].ToString());
                objVInvoice.ServTax = Convert.ToDecimal(table.Rows[0]["ServiceTax"].ToString());
                objVInvoice.TDS = Convert.ToDecimal(table.Rows[0]["TaxAtSource"].ToString());
                objVInvoice.TransChrgs = Convert.ToDecimal(table.Rows[0]["TransCharge"].ToString());
                objVInvoice.OtherChrgs = Convert.ToDecimal(table.Rows[0]["AnyOtherChrg"].ToString());
                objVInvoice.Val = Convert.ToDecimal(table.Rows[0]["TotVal"].ToString());
                objVInvoice.FormH = Convert.ToBoolean(table.Rows[0]["IsFormH"].ToString());
                objVInvoice.CST = Convert.ToBoolean(table.Rows[0]["IsFormC"].ToString());
                objVInvoice.InvCancl = Convert.ToBoolean(table.Rows[0]["InvCancl"].ToString());
                objVInvoice.CompanyId = Variabl.gCompanyId;
            }
            return objVInvoice;
        }

        //public DataTable GetGridDcInvoice(string tDcInvId, Button btnView)
        //{
        //    DataTable table = new DataTable();
        //    if (btnView.Enabled == true)
        //        table = General.Get_DBRec_Details("select * from DCINVSUB where  DcInvId in(select DcInvId from DCINV where InvNo='" + tDcInvId + "' ) and DcInvSub=false order by DcInvId,SlNo");
        //    else
        //        table = General.Get_DBRec_Details("select * from DcInvsub where DcInvId = " + tDcInvId + " and dcinvsub=false order by SlNo");
        //    return table;
        //}

        public DataTable GetGridDcInvoice(string tDcInvId, Button btnView)
        {
            DataTable table = new DataTable();
            if (btnView.Enabled == true)
                table = General.Get_DBRec_Details("select * from DCINVSUB where  DcInvId in(select DcInvId from DCINV where InvNo='" + tDcInvId + "' ) and DcInvSub=false order by DcInvId,SlNo");
            else
                table = General.Get_DBRec_Details("select * from DcInvsub where DcInvId In( " + tDcInvId + ") and dcinvsub=false order by SlNo");
            return table;
        }


        public void Laod_GridDetails(DataGridViewComboBoxColumn ItemCode, DataGridViewTextBoxColumn ItemName, DataGridViewTextBoxColumn UOM)
        {
            //General.Load_GridCombo1(ItemName, "select ItemName from Item where Hide=false Order by ItemCode");
            General.Load_GridCombo(ItemCode, "select * from Item  where Hide=false order by ItemCode");
            //General.Load_GridCombo1(UOM, "select MeasureUnit from Item  where Hide=false order by ItemCode");
        }

        public DataTable LoadDrwCodeDescriptionDetls(string tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }



        public bool UpdateInvoice(clsVInvoice objVInvoice, int NoOfItems)
        {
            string tQuery = "";
            
                tQuery = "UPDATE [DcInv] set [InvNo]='" + objVInvoice.InvNo + "',[InvDate]='" + objVInvoice.InvDate.ToShortDateString() + "',[CustIdTemp]=" + objVInvoice.Consignee + ",[eSugamNo]='" + objVInvoice.eSugam + "',[eSugamDt]='" + objVInvoice.eSugamDate.ToShortDateString() + "',[CT3NO]='" + objVInvoice.ct3 + "'" +
                    ",[PayTerm]='" + objVInvoice.PayTerm + "',[TestCertificateNo]='" + objVInvoice.TestCertificateNo + "',[PLANo]=" + objVInvoice.PLA + ",[InvRem]='" + objVInvoice.InvRem + "',[DiscountPer]=" + objVInvoice.discPerc + ",[DiscountRs]=" + objVInvoice.discAmt + ",[PackForwdPer]=" + objVInvoice.PFPerc + ",[PackForwdRS]=" + objVInvoice.PFAmt + ",[Excise]=" + objVInvoice.Excise + ",[cessOnED]=" + objVInvoice.CessED + ",[HighCessOnED]=" + objVInvoice.HighCessED + ",[VAT]=" + objVInvoice.VATPerc + ",[CST]=" + objVInvoice.CSTPerc + ",[ServiceTax]=" + objVInvoice.ServTax + ",[TaxAtSource]=" + objVInvoice.TDS + ",[TransCharge]=" + objVInvoice.TransChrgs + ",[AnyOtherChrg]=" + objVInvoice.OtherChrgs + ",[TotVal]=" + objVInvoice.Val + ",[Balance]=" + objVInvoice.Val + ",[IsFormH]=" + objVInvoice.FormH + ",[IsFormC]=" + objVInvoice.CST + ",[SGST]=" + objVInvoice.SGST + ",[SGSTValues]=" + objVInvoice.SGSTValue + ",[CGST]=" + objVInvoice.CGST + ",[CGSTValues]=" + objVInvoice.CGSTValue + ",[IGST]=" + objVInvoice.IGST + ",[IGSTValues]=" + objVInvoice.IGSTValue + " WHERE [DcInvId] = " + objVInvoice.DcInvId + " and [DcInv]=false";
           
            return (General.Execute_Query(tQuery));
        }

        public bool UpdateGridDCInvoice(clsVInvoice objVInvoice, int tDcInvId, int tSlNo)
        {
            string tQuery = "";
            //foreach (DataRow dRow in tTable.Rows)
            //{
            tQuery = "UPDATE [DcInvSub] set [Rate]=" + objVInvoice.Rate + ",[Discount]=" + objVInvoice.Discount + ",[Amount]=" + objVInvoice.Amount + ",[SGST]=" + objVInvoice.SGST + ",[SGSTValues]=" + objVInvoice.SGSTValue + ",[CGST]=" + objVInvoice.CGST + ",[CGSTValues]=" + objVInvoice.CGSTValue + ",[IGST]=" + objVInvoice.IGST + ",[IGSTValues]=" + objVInvoice.IGSTValue + " WHERE [DcInvId] = " + tDcInvId + " And [SlNo] = " + tSlNo + " And [DcInvSub]=false";

            return (General.Execute_Query(tQuery));
            //}
        }




        public bool DeleteInvoice(clsVInvoice objVInvoice, String tInvNo, int tCustId)
        {
            string tQuery = "";

            tQuery = "UPDATE [DcInv] set [InvNo]='" + objVInvoice.InvNo + "',[InvDate]='" + objVInvoice.InvDate.ToShortDateString() + "',[CustIdTemp]=" + objVInvoice.Consignee + ",[eSugamNo]='" + objVInvoice.eSugam + "',[eSugamDt]='" + objVInvoice.eSugamDate.ToShortDateString() + "',[CT3NO]='" + objVInvoice.ct3 + "'" +
                ",[PayTerm]='" + objVInvoice.PayTerm + "',[TestCertificateNo]='" + objVInvoice.TestCertificateNo + "',[PLANo]=" + objVInvoice.PLA + ",[InvRem]='" + objVInvoice.InvRem + "',[DiscountPer]=" + objVInvoice.discPerc + ",[DiscountRs]=" + objVInvoice.discAmt + ",[PackForwdPer]=" + objVInvoice.PFPerc + ",[PackForwdRS]=" + objVInvoice.PFAmt + ",[Excise]=" + objVInvoice.Excise + ",[cessOnED]=" + objVInvoice.CessED + ",[HighCessOnED]=" + objVInvoice.HighCessED + ",[VAT]=" + objVInvoice.VATPerc + ",[CST]=" + objVInvoice.CSTPerc + ",[ServiceTax]=" + objVInvoice.ServTax + ",[TaxAtSource]=" + objVInvoice.TDS + ",[TransCharge]=" + objVInvoice.TransChrgs + ",[AnyOtherChrg]=" + objVInvoice.OtherChrgs + ",[TotVal]=" + objVInvoice.Val + ",[Balance]=" + objVInvoice.Val + ",[IsFormH]=" + objVInvoice.FormH + ",[IsFormC]=" + objVInvoice.CST + " WHERE [InvNo] = '" + tInvNo + "' and [CustId]=" + tCustId + "";

            return (General.Execute_Query(tQuery));
        }

        public void DeleteGridDCInvoice(clsVInvoice objVInvoice, int tDcInvId)
        {
            string tQuery = "";
            //foreach (DataRow dRow in tTable.Rows)
            //{
            tQuery = "UPDATE [DcInvSub] set [Rate]=" + objVInvoice.Rate + ",[Discount]=" + objVInvoice.Discount + ",[Amount]=" + objVInvoice.Amount + " WHERE [DcInvId] = " + tDcInvId + " And [DcInvSub]=false";

            General.Execute_Query(tQuery);
            //}
        }



    }
}
