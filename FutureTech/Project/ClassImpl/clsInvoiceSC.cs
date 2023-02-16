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
    class clsInvoiceSC
    {
       
             public clsVInvoiceSC GetSupplierDetails(ComboBox cmbSupp, ListBox lstDcNo, bool tnew_flag)
        {
            int SuppId;
            SuppId = General.Retrieve_Id("Select SuppId from Supplier where SuppName='" + cmbSupp.Text.Replace("'", "''") + "'");         
            General.Load_List(lstDcNo, "select DcId,DcNo from DcSubConIncoming where suppId=" + SuppId + " and InvNo is Null or InvNo = '' Order by DcNo Asc");
            clsVInvoiceSC objVInvoiceSC = new clsVInvoiceSC();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("Select * from DcSubConIncoming Where DcId = (Select Max(DcId) from DcSubConIncoming Where InvNo is not Null and InvNo<>'Nil' or InvNo <> '' and SuppId=" + SuppId + ")");
            if (table.Rows.Count > 0)
            {
                objVInvoiceSC.PFAmt = Convert.ToDecimal(table.Rows[0]["PFAmt"].ToString());
                if (objVInvoiceSC.PFAmt > 0)
                    objVInvoiceSC.PFPerc = 0;
                objVInvoiceSC.PFPerc = Convert.ToDecimal(table.Rows[0]["PFPerc"].ToString());
                if (objVInvoiceSC.PFPerc > 0)
                    objVInvoiceSC.PFAmt = 0;             
                objVInvoiceSC.InvRem = table.Rows[0]["InvRem"].ToString();
                objVInvoiceSC.OtherChrg = Convert.ToDecimal(table.Rows[0]["OtherChrg"].ToString());
                objVInvoiceSC.SGST = Convert.ToDecimal(table.Rows[0]["SGST"].ToString());
                objVInvoiceSC.CGST= Convert.ToDecimal(table.Rows[0]["CGST"].ToString());
                objVInvoiceSC.IGST = Convert.ToDecimal(table.Rows[0]["IGST"].ToString());

            }
            return objVInvoiceSC;
        }

        public bool CountInvoice()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select * from DcSubConIncoming where CompanyId = " + Variabl.gCompanyId + "");
            return tResult;
        }


        public clsVInvoiceSC DcSubConIncoming(string tDcNo, int tSuppId, Button btnView)
        {
            clsVInvoiceSC objVInvoiceSC = new clsVInvoiceSC();
            DataTable table = new DataTable();
            if (btnView.Enabled == true)
                table = General.Get_DBRec_Details("select * from DcSubConIncoming where DcId = " + tDcNo + " and SuppId = " + tSuppId + "");
            else
                table = General.Get_DBRec_Details("select * from DcSubConIncoming where DcNo = '" + tDcNo + "' and SuppId = " + tSuppId + "");

            if (table.Rows.Count > 0)
            {
                objVInvoiceSC.DcId = Convert.ToInt32(table.Rows[0]["DcId"].ToString());
                objVInvoiceSC.SuppId = Convert.ToInt32(table.Rows[0]["SuppId"].ToString());
                objVInvoiceSC.InvNo = table.Rows[0]["InvNo"].ToString();
                if (table.Rows[0]["InvDate"].ToString() != "")
                    objVInvoiceSC.InvDate = Convert.ToDateTime(table.Rows[0]["InvDate"].ToString());
                objVInvoiceSC.PayTerm = table.Rows[0]["PayTerm"].ToString();
                objVInvoiceSC.InvRem = table.Rows[0]["InvRem"].ToString();
                objVInvoiceSC.PFPerc = Convert.ToDecimal(table.Rows[0]["PFPerc"].ToString());
                objVInvoiceSC.PFAmt = Convert.ToDecimal(table.Rows[0]["PFAmt"].ToString());              
                objVInvoiceSC.OtherChrg = Convert.ToDecimal(table.Rows[0]["OtherChrg"].ToString());
                objVInvoiceSC.SGST = Convert.ToDecimal(table.Rows[0]["SGST"].ToString());
                objVInvoiceSC.CGST = Convert.ToDecimal(table.Rows[0]["CGST"].ToString());
                objVInvoiceSC.IGST = Convert.ToDecimal(table.Rows[0]["IGST"].ToString());
                objVInvoiceSC.TotVal = Convert.ToDecimal(table.Rows[0]["TotVal"].ToString());
                objVInvoiceSC.CompanyId = Variabl.gCompanyId;
            }
            return objVInvoiceSC;
        }

        


        public DataTable GetGridInvoiceSC(string tTmp, int tSuppId, Button btnView)
        {
            DataTable table = new DataTable();
            if (btnView.Enabled == true)
                table = General.Get_DBRec_Details("select * from DcSubConIncomingSub where  DcId in(select DcId from dcSubConIncoming where InvNo='" + tTmp + "'and suppid=" + tSuppId + ")" + " and DcRowRem<>\"NV\" order by SlNo ");
            else
                table = General.Get_DBRec_Details("select * from DcSubConIncomingSub where DcId = " + tTmp + " and DcRowRem<>\"NV\" order by SlNo");
            return table;
        }

        public DataTable LoadDrwCodeDescriptionDetls(string tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }

        public bool UpdateInvoiceSC(clsVInvoiceSC objVInvoiceSC, int NoOfItems)
        {
            string tQuery = "";
            tQuery = "UPDATE DcSubConIncoming set InvNo='" + objVInvoiceSC.InvNo + "',InvDate ='" + objVInvoiceSC.InvDate.ToString("yyyy/MM/dd hh:mm:ss") + "'" +
              ",PayTerm ='" + objVInvoiceSC.PayTerm + "',InvRem ='" + objVInvoiceSC.InvRem + "',PFPerc =" + objVInvoiceSC.PFPerc + ",PFAmt =" + objVInvoiceSC.PFAmt + ",SGST=" + objVInvoiceSC.SGST + ", CGST=" + objVInvoiceSC.CGST + ", IGST=" + objVInvoiceSC.IGST + ",OtherChrg =" + objVInvoiceSC.OtherChrg +
              ",TotVal =" + objVInvoiceSC.TotVal + ", Balance =" + objVInvoiceSC.TotVal + ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' WHERE DcId = " + objVInvoiceSC.DcId + " ";             
            return (General.Execute_Query(tQuery));
        }

        public bool UpdateGridInvoiceSC(clsVInvoiceSC objVInvoiceSC, int tDcId, int tSlNo)
        {
            string tQuery = "";
            tQuery = "UPDATE DcSubConIncomingSub set Rate =" + objVInvoiceSC.Rate + ",Discount =" + objVInvoiceSC.Discount + ",SGST =" + objVInvoiceSC.SGST + ",CGST =" + objVInvoiceSC.CGST + ",IGST =" + objVInvoiceSC.IGST + ",AltQty =" + objVInvoiceSC.AltQty + " WHERE DcId = " + tDcId + " And SlNo = " + tSlNo + " ";
            return (General.Execute_Query(tQuery));
        }

        public clsVInvoiceSC DcSubConIn(string tTmp, int tSuppId, Button btnView)
        {
            clsVInvoiceSC objVInvoiceSC = new clsVInvoiceSC();
            DataTable table = new DataTable();
            if (btnView.Enabled == true)
                table = General.Get_DBRec_Details("select * from DcSubConIncoming where DcId = " + tTmp + " and SuppId = " + tSuppId + "");
            else
                table = General.Get_DBRec_Details("select * from DcSubConIncoming where DcNo = '" + tTmp + "' and SuppId = " + tSuppId + "");

            if (table.Rows.Count > 0)
            {
                objVInvoiceSC.DcId = Convert.ToInt32(table.Rows[0]["DcId"].ToString());
                objVInvoiceSC.SuppId = Convert.ToInt32(table.Rows[0]["SuppId"].ToString());
                objVInvoiceSC.InvNo = table.Rows[0]["InvNo"].ToString();
                if (table.Rows[0]["InvDate"].ToString() != "")
                    objVInvoiceSC.InvDate = Convert.ToDateTime(table.Rows[0]["InvDate"].ToString());
                objVInvoiceSC.PayTerm = table.Rows[0]["PayTerm"].ToString();
                objVInvoiceSC.InvRem = table.Rows[0]["InvRem"].ToString();
                objVInvoiceSC.PFPerc = Convert.ToDecimal(table.Rows[0]["PFPerc"].ToString());
                objVInvoiceSC.PFAmt = Convert.ToDecimal(table.Rows[0]["PFAmt"].ToString());         
                objVInvoiceSC.OtherChrg = Convert.ToDecimal(table.Rows[0]["OtherChrg"].ToString());
                objVInvoiceSC.SGST = Convert.ToDecimal(table.Rows[0]["SGST"].ToString());
                objVInvoiceSC.CGST = Convert.ToDecimal(table.Rows[0]["CGST"].ToString());
                objVInvoiceSC.IGST = Convert.ToDecimal(table.Rows[0]["IGST"].ToString());
                objVInvoiceSC.TotVal = Convert.ToDecimal(table.Rows[0]["TotVal"].ToString());
                if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
                {
                    objVInvoiceSC.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                    objVInvoiceSC.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
                }
                if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
                {
                    objVInvoiceSC.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                    objVInvoiceSC.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
                }
                objVInvoiceSC.CompanyId = Variabl.gCompanyId;
            }
            return objVInvoiceSC;
        }

        public bool DeleteInvoiceSC(clsVInvoiceSC objVInvoiceSC, String tInvNo, int tSuppId)
        {
            string tQuery = "";

            tQuery = "UPDATE DcSubConIncoming set InvNo ='" + objVInvoiceSC.InvNo + "',InvDate ='" + objVInvoiceSC.InvDate.ToString("yyyy/MM/dd hh:mm:ss") + "'" +
                ",PayTerm ='" + objVInvoiceSC.PayTerm + "',InvRem ='" + objVInvoiceSC.InvRem + "',PFPerc =" + objVInvoiceSC.PFPerc + ",PFAmt=" + objVInvoiceSC.PFAmt + ",ServTax =" + objVInvoiceSC.ServTax + ",CessOnServTax =" + objVInvoiceSC.CessOnServTax + ",HighCessOnServTax =" + objVInvoiceSC.HighCessOnServTax + ",VAT =" + objVInvoiceSC.VAT + ",KVATTaxableAmt =" + objVInvoiceSC.KVATTaxableAmt + ",OtherChrg =" + objVInvoiceSC.OtherChrg + ",SGST=" + objVInvoiceSC.SGST + ",CGST=" + objVInvoiceSC.CGST + ",IGST=" + objVInvoiceSC.IGST + ",TotVal =" + objVInvoiceSC.TotVal + ",Balance =" + objVInvoiceSC.TotVal + " WHERE InvNo = '" + tInvNo + "' and SuppId =" + tSuppId + "";

            return (General.Execute_Query(tQuery));
        }

        public bool DeleteGridInvoiceSC(clsVInvoiceSC objVInvoiceSC, int tDcId)
        {
            string tQuery = "";
            tQuery = "UPDATE DcSubConIncomingSub set Rate=" + objVInvoiceSC.Rate + ",Discount =" + objVInvoiceSC.Discount + ",SGST =" + objVInvoiceSC.SGST + ",CGST =" + objVInvoiceSC.CGST + ",IGST =" + objVInvoiceSC.IGST + ",AltQty =" + objVInvoiceSC.AltQty + " WHERE DcId = " + tDcId + " ";
            return (General.Execute_Query(tQuery));
        }








    }
}
