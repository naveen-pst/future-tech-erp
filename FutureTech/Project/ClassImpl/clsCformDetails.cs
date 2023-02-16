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
    class clsCformDetails
    {

        public clsVCformDetails GetCformDetails(int tDcInvID)
        {
            clsVCformDetails objVCformDetails = new clsVCformDetails();
            DataTable table = new DataTable();
            if (Variabl.gC_FORMVAL == 1)
            {
                table = General.Get_DBRec_Details("select * from Purchase where InvId = " + tDcInvID + "  ");
                objVCformDetails.FromToWhom = "From Customer    : " + General.Retrieve_Name("select VendName from Vendor where VendId=" + table.Rows[0]["VendId"].ToString());
                objVCformDetails.CfromInvNo = "Towards Inv. No. : " + table.Rows[0]["InvNo"].ToString();
            }
            else if (Variabl.gC_FORMVAL == 2)
            {
                table = General.Get_DBRec_Details("select * from DcInv where DcInvId = " + tDcInvID + " and DcInv=False ");
            }
            else if (Variabl.gC_FORMVAL == 3)
            {
                table = General.Get_DBRec_Details("select * from DcInv where DcInvId = " + tDcInvID + " and DcInv=true ");
            }

            if (table.Rows.Count > 0)
            {
                if (table.Rows[0]["CformrefNo"].ToString() != "")
                    objVCformDetails.CformrefNo = table.Rows[0]["CformrefNo"].ToString();
                else
                    objVCformDetails.CformrefNo = "";

                if (Convert.ToDecimal(table.Rows[0]["CformAmt"]) != 0)
                    objVCformDetails.CformAmt = Convert.ToInt16(table.Rows[0]["CformAmt"]);
                else
                    objVCformDetails.CformAmt = 0;

                if (table.Rows[0]["CformRefDate"].ToString() != "")
                    objVCformDetails.CformRefDate = Convert.ToDateTime(table.Rows[0]["CformRefDate"].ToString());
                else
                    objVCformDetails.CformRefDate = Convert.ToDateTime(DateTime.Now.ToShortDateString());

                objVCformDetails.CformRemarks = table.Rows[0]["CformRemarks"].ToString();
                if (Variabl.gC_FORMVAL == 2 || Variabl.gC_FORMVAL == 3)
                {
                    objVCformDetails.FromToWhom = "From Customer    : " + General.Retrieve_Name("select CustName from Customer where custId=" + table.Rows[0]["CustId"].ToString());
                    objVCformDetails.CfromInvNo = "Towards Inv. No. : " + table.Rows[0]["InvNo"].ToString();
                }
            }
            return objVCformDetails;
        }

      
        public bool SaveDCInvoice(clsVCformDetails objVCformDetails)
        {
            string tQuery = "";
            if (Variabl.gC_FORMVAL == 1)
            {
                tQuery = "UPDATE [Purchase] set [CformrefNo]='" + objVCformDetails.CformrefNo + "',[CformRefDate]='" + objVCformDetails.CformRefDate.ToShortDateString() + "',[CformAmt]=" + objVCformDetails.CformAmt + ",[CformRemarks]='" + objVCformDetails.CformRemarks + "',[CformValidation]=" + objVCformDetails.CformValidation + " WHERE [InvNo] = '" + Variabl.gC_InvoiceNo + "'";
            }
            else if (Variabl.gC_FORMVAL == 2)
            {
                tQuery = "UPDATE [DcInv] set [CformrefNo]='" + objVCformDetails.CformrefNo + "',[CformRefDate]='" + objVCformDetails.CformRefDate.ToShortDateString() + "',[CformAmt]=" + objVCformDetails.CformAmt + ",[CformRemarks]='" + objVCformDetails.CformRemarks + "',[CformValidation]=" + objVCformDetails.CformValidation + " WHERE [DcInv] = False And [InvNo] = '" + Variabl.gC_InvoiceNo + "'";
            }
            else if (Variabl.gC_FORMVAL == 3)
            {
                tQuery = "UPDATE [DcInv] set [CformrefNo]='" + objVCformDetails.CformrefNo + "',[CformRefDate]='" + objVCformDetails.CformRefDate.ToShortDateString() + "',[CformAmt]=" + objVCformDetails.CformAmt + ",[CformRemarks]='" + objVCformDetails.CformRemarks + "',[CformValidation]=" + objVCformDetails.CformValidation + " WHERE [DcInv] = True And [InvNo] = '" + Variabl.gC_InvoiceNo + "'";
            }
           
            return (General.Execute_Query(tQuery));
        }



    }
}
