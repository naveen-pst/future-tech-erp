using System;
using System.Collections.Generic;

using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.Forms;

namespace eTrans.ClassImpl
{
    class clsForm39
    {
        FrmDCInvoice otherForm = new FrmDCInvoice();

        public clsVForm39 GetForm39(int tDcInvID)
        {
            clsVForm39 objVForm39 = new clsVForm39();
            FrmDCInvoice FrmDCInvoice = new FrmDCInvoice();
            
            DataTable table = new DataTable();
            if (Variabl.gpr_table == "DCINV")
            {
                table = General.Get_DBRec_Details("select * from DcInv where dcinvid=" + tDcInvID);
                objVForm39.FromToWhom = "From Customer    : " + General.Retrieve_Name("select CustName from Customer where custId=" + table.Rows[0]["CustId"].ToString());
                objVForm39.CfromInvNo = "Towards Dc. No. : " + table.Rows[0]["DcNo"].ToString();
            }
            else if (Variabl.gpr_table == "DCCUMINV")
            {
                table = General.Get_DBRec_Details("select * from DcInv where DcInvId = " + tDcInvID + " and DcInv=true ");
                objVForm39.FromToWhom = "From Customer    : " + General.Retrieve_Name("select CustName from Customer where custId=" + table.Rows[0]["CustId"].ToString());
                objVForm39.CfromInvNo = "Towards Inv. No. : " + table.Rows[0]["InvNo"].ToString();
            }
            else if (Variabl.gpr_table == "DCOUTGOINGINV")
            {
                table = General.Get_DBRec_Details("select * from DcOutgoingInv where DcId=" + tDcInvID);
                objVForm39.FromToWhom = "From Customer    : " + General.Retrieve_Name("select CustName from Customer where custId=" + table.Rows[0]["CustId"].ToString());
                objVForm39.CfromInvNo = "Towards Dc. No. : " + table.Rows[0]["DcNo"].ToString();
            }
            else
            {
                table = General.Get_DBRec_Details("select * from  DcSubConOutgoing where DcId=" + tDcInvID);
                objVForm39.FromToWhom = "From Supplier    : " + General.Retrieve_Name("select SuppName from Supplier where SuppId=" + table.Rows[0]["SuppId"].ToString());
                objVForm39.CfromInvNo = "Towards Dc. No. : " + table.Rows[0]["DcNo"].ToString();
            }

            if (Convert.ToDecimal(table.Rows[0]["Form39No"]) > 0)
            {
                if (Convert.ToDecimal(table.Rows[0]["Form39No"]) != 0)
                    objVForm39.Form39No = Convert.ToInt16(table.Rows[0]["Form39No"]);
                else
                    objVForm39.Form39No = 0;

                if (table.Rows[0]["GoodsName"].ToString() != "")
                    objVForm39.GoodsName = table.Rows[0]["GoodsName"].ToString();
                else
                    objVForm39.GoodsName = "";

                if (table.Rows[0]["GoodsQty"].ToString() != "")
                    clsVForm39.GoodsQty = table.Rows[0]["GoodsQty"].ToString();
                else
                    clsVForm39.GoodsQty = "";

                if (table.Rows[0]["GoodsVal"].ToString() != "")
                    clsVForm39.GoodsVal = Convert.ToInt16(table.Rows[0]["GoodsVal"].ToString());
                else
                    clsVForm39.GoodsVal = 0;

                if (table.Rows[0]["Form39LRNo"].ToString() != "")
                    objVForm39.Form39LRNo = table.Rows[0]["Form39LRNo"].ToString();
                else
                    objVForm39.Form39LRNo = "";

                if (table.Rows[0]["Purpose"].ToString() != "")
                    objVForm39.Purpose = table.Rows[0]["Purpose"].ToString();
                else
                    objVForm39.Purpose = "";

                if (table.Rows[0]["DocuNature"].ToString() != "")
                    objVForm39.DocuNature = table.Rows[0]["DocuNature"].ToString();
                else
                    objVForm39.DocuNature = "";               
            }           
           
            return objVForm39;
        }


        public bool SaveForm39(clsVForm39 objVForm39)
        {
            string tQuery = "";

            if (Variabl.gpr_table == "DCINV")
            {
                tQuery = "UPDATE [DcInv] set [Form39No]=" + objVForm39.Form39No + ",[GoodsName]='" + objVForm39.GoodsName + "',[GoodsQty]='" + clsVForm39.GoodsQty + "',[GoodsVal]='" + clsVForm39.GoodsVal + "',[Form39LRNo]='" + objVForm39.Form39LRNo + "',[Purpose]='" + objVForm39.Purpose + "',[DocuNature]='" + objVForm39.DocuNature + "' WHERE [DcInvId] = " + Variabl.gDcInvoiceID + "";
            }
            else if (Variabl.gpr_table == "DCCUMINV")
            {
                tQuery = "UPDATE [DcInv] set [Form39No]=" + objVForm39.Form39No + ",[VehicleNo]= '" + clsVForm39.VehicleNo + "' ,[GoodsName]='" + objVForm39.GoodsName + "',[GoodsQty]='" + clsVForm39.GoodsQty + "',[GoodsVal]='" + clsVForm39.GoodsVal + "',[Form39LRNo]='" + objVForm39.Form39LRNo + "',[Purpose]='" + objVForm39.Purpose + "',[DocuNature]='" + objVForm39.DocuNature + "' WHERE [DcInv]=true and [DcInvId] = " + Variabl.gDcInvoiceID + "";
            }
            else if (Variabl.gpr_table == "DCOUTGOINGINV")
            {
                tQuery = "UPDATE [DcOutgoingInv] set [Form39No]=" + objVForm39.Form39No + ",[GoodsName]='" + objVForm39.GoodsName + "',[GoodsQty]='" + clsVForm39.GoodsQty + "',[GoodsVal]='" + clsVForm39.GoodsVal + "',[Form39LRNo]='" + objVForm39.Form39LRNo + "',[Purpose]='" + objVForm39.Purpose + "',[DocuNature]='" + objVForm39.DocuNature + "' WHERE [DcId] = " + Variabl.gDcInvoiceID + "";
            }
            else
            {
                tQuery = "UPDATE [DcSubConOutgoing] set [Form39No]=" + objVForm39.Form39No + ",[GoodsName]='" + objVForm39.GoodsName + "',[GoodsQty]='" + clsVForm39.GoodsQty + "',[GoodsVal]='" + clsVForm39.GoodsVal + "',[Form39LRNo]='" + objVForm39.Form39LRNo + "',[Purpose]='" + objVForm39.Purpose + "',[DocuNature]='" + objVForm39.DocuNature + "' WHERE [DcId] = " + Variabl.gDcInvoiceID + "";
            }

            return (General.Execute_Query(tQuery));
        }

    }
}
