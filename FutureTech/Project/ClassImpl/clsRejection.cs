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
    class clsRejection
    {
        int TS;
        public clsVRejection GetRejection(int tDcInvID)
        {
            clsVRejection objVRejection = new clsVRejection();
            DataTable table = new DataTable();
            switch (Variabl.gdcRinvRpo)
            {
                case "MFG":
                    table = General.Get_DBRec_Details("select * from DcInv where DcInvId = " + tDcInvID + " ");
                    if (table.Rows.Count > 0)
                    {
                        objVRejection.FromToWhom = "From Customer    : " + General.Retrieve_Name("select CustName from Customer where custId=" + table.Rows[0]["CustId"].ToString());
                        objVRejection.DcNo = "Towards DC No.: " + table.Rows[0]["DcNo"].ToString();
                        objVRejection.Rem = table.Rows[0]["RejRem"].ToString();
                        objVRejection.InvAlter = Convert.ToBoolean(table.Rows[0]["InvAsPerRej"].ToString());
                        objVRejection.InvNo = table.Rows[0]["InvNo"].ToString();
                    }
                    break;
                case "LAB":
                    table = General.Get_DBRec_Details("select * from DcOutgoingInv where DcId = " + tDcInvID + " ");
                    if (table.Rows.Count > 0)
                    {
                        objVRejection.FromToWhom = "From Customer    : " + General.Retrieve_Name("select CustName from Customer where custId=" + table.Rows[0]["CustId"].ToString());
                        objVRejection.DcNo = "Towards DC No.: " + table.Rows[0]["DcNo"].ToString();
                        objVRejection.Rem = table.Rows[0]["RejRem"].ToString();
                        objVRejection.InvAlter = Convert.ToBoolean(table.Rows[0]["InvAsPerRej"].ToString());
                        objVRejection.InvNo = table.Rows[0]["InvNo"].ToString();
                    }
                    break;
                case "SC":
                    table = General.Get_DBRec_Details("select * from DcSubconIncoming where DcId = " + tDcInvID + " ");
                    if (table.Rows.Count > 0)
                    {
                        objVRejection.FromToWhom = "From Supplier    : " + General.Retrieve_Name("select SuppName from Supplier where SuppId=" + table.Rows[0]["SuppId"].ToString());
                        objVRejection.DcNo = "Towards DC No.: " + table.Rows[0]["DcNo"].ToString();
                        objVRejection.Rem = table.Rows[0]["RejRem"].ToString();
                        objVRejection.InvAlter = Convert.ToBoolean(table.Rows[0]["InvAsPerRej"].ToString());
                        objVRejection.InvNo = table.Rows[0]["InvNo"].ToString();
                    }
                    break;
                case "PURCH":
                    table = General.Get_DBRec_Details("select * from Purchase where InvId = " + tDcInvID + " ");
                    if (table.Rows.Count > 0)
                    {
                        objVRejection.FromToWhom = "From Vendor    : " + General.Retrieve_Name("select VendName from Vendor where VendId=" + table.Rows[0]["VendId"].ToString());
                        objVRejection.DcNo = "Towards DC No.: " + table.Rows[0]["DcNo"].ToString();
                        objVRejection.Rem = table.Rows[0]["RejRem"].ToString();
                        objVRejection.InvAlter = Convert.ToBoolean(table.Rows[0]["InvAsPerRej"].ToString());
                        objVRejection.InvNo = table.Rows[0]["InvNo"].ToString();
                    }
                    break;
            }
            return objVRejection;
        }

        public DataTable GetGridRejection(int tDcInvId)
        {
            DataTable table = new DataTable();
            //table = General.Get_DBRec_Details("select * from DcInvsub where DcInvId = " + tDcInvId + "");
            switch (Variabl.gdcRinvRpo)
            {
                case "MFG":
                    table = General.Get_DBRec_Details("SELECT DcInvSub.*, Item.ItemCode FROM DcInvSub INNER JOIN Item ON DcInvSub.ItemId = Item.ItemId where DcInvSub.DcInvId = " + tDcInvId + " order by slno");
                    break;
                case "LAB":
                    table = General.Get_DBRec_Details("SELECT DcOutgoingsubInv.*, Item.ItemCode FROM DcOutgoingsubInv INNER JOIN Item ON DcOutgoingsubInv.ItemId = Item.ItemId where DcOutgoingsubInv.DcId = " + tDcInvId + " order by slno");
                    break;
                case "SC":
                    table = General.Get_DBRec_Details("SELECT DcSubConIncomingSub.*, Item.ItemCode FROM DcSubConIncomingSub INNER JOIN Item ON DcSubConIncomingSub.ItemId = Item.ItemId where DcSubConIncomingSub.DcId = " + tDcInvId + " order by slno");
                    break;
                case "PURCH":
                    table = General.Get_DBRec_Details("SELECT PurchaseSub.*, Item.ItemCode FROM PurchaseSub INNER JOIN Item ON PurchaseSub.ItemId = Item.ItemId where PurchaseSub.InvId = " + tDcInvId + " order by slno");
                    break;
            }
            return table;
        }

        public bool SaveRejection(clsVRejection objVRejection)
        {
            string tQuery = "";

            if (Variabl.gdcRinvRpo == "MFG")
            { 
                tQuery = "UPDATE [DcInv] set [rejrem]='" + objVRejection.Rem + "',[InvAsPerRej]=" + objVRejection.InvAlter + " WHERE [DcInvId] = " + Variabl.gDcInvoiceID + "";
            }
            else if (Variabl.gdcRinvRpo == "LAB")
            {
                tQuery = "UPDATE [DcOutgoingInv] set [rejrem]='" + objVRejection.Rem + "',[InvAsPerRej]=" + objVRejection.InvAlter + " WHERE [DcId] = " + Variabl.gDcInvoiceID + "";
            }
            else if (Variabl.gdcRinvRpo == "SC")
            {
                tQuery = "UPDATE [DcSubconIncoming] set [rejrem]='" + objVRejection.Rem + "',[InvAsPerRej]=" + objVRejection.InvAlter + " WHERE [DcId] = " + Variabl.gDcInvoiceID + "";
            }
            else if (Variabl.gdcRinvRpo == "PURCH")
            {
                tQuery = "UPDATE [purchase] set [rejrem]='" + objVRejection.Rem + "',[InvAsPerRej]=" + objVRejection.InvAlter + " WHERE [InvId] = " + Variabl.gDcInvoiceID + "";
            }
            return (General.Execute_Query(tQuery));
        }

        public void SaveGridRejection(DataTable tTable, string PrepBy)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                if (Variabl.gdcRinvRpo == "MFG")
                    tQuery = "UPDATE [DcInvSub] set [RejQty]=" + dRow["RejQty"] + ",[RewQty]=" + dRow["RewQty"] + ",[RejRowRem]='" + dRow["RejRowRem"] + "' WHERE [DcInvId] = " + Variabl.gDcInvoiceID + " And [ItemId]=" + dRow["ItemId"] + "";
                else if (Variabl.gdcRinvRpo == "LAB")
                    tQuery = "UPDATE [DcOutgoingsubInv] set [RejQty]=" + dRow["RejQty"] + ",[RewQty]=" + dRow["RewQty"] + ",[RejRowRem]='" + dRow["RejRowRem"] + "' WHERE [DcId] = " + Variabl.gDcInvoiceID + " And [ItemId]=" + dRow["ItemId"] + "";
                else if (Variabl.gdcRinvRpo == "SC")
                {
                    tQuery = "UPDATE [DcSubconIncomingSub] set [RejQty]=" + dRow["RejQty"] + ",[RewQty]=" + dRow["RewQty"] + ",[RejRowRem]='" + dRow["RejRowRem"] + "' WHERE [DcId] = " + Variabl.gDcInvoiceID + " And [ItemId]=" + dRow["ItemId"] + "";
                    delete_STN_rec(General.Retrieve_Id("select STNId from DcSubConIncoming where Dcid=" + Variabl.gDcInvoiceID));
                    Create_stk_in_STN(tTable, PrepBy);
                }
                else if (Variabl.gdcRinvRpo == "PURCH")
                {
                    tQuery = "UPDATE [PurchaseSub] set [RejQty]=" + dRow["RejQty"] + ",[RewQty]=" + dRow["RewQty"] + ",[RejRowRem]='" + dRow["RejRowRem"] + "' WHERE [PurchId] = " + Variabl.gDcInvoiceID + " And [ItemId]=" + dRow["ItemId"] + "";
                    delete_STN_rec(General.Retrieve_Id("select STNId from Purchase where InvId=" + Variabl.gDcInvoiceID));
                    Create_stk_in_STN(tTable, PrepBy);
                }
                General.Execute_Query(tQuery);
            }
        }

        private void delete_STN_rec(int STNId)
        {
            General.Insert_Update_Delete("Delete from STNSub where Id=" + STNId);
            General.Insert_Update_Delete("Delete from STN where Id=" + STNId);
        }

        private void Create_stk_in_STN(DataTable tTable, string PrepBy)
        {
            int new_STN_id = 0;
            new_STN_id = add_New_rec_STN(PrepBy);

            if (Variabl.gdcRinvRpo == "PURCH")
                General.Insert_Update_Delete("update Purchase set STNId=" + new_STN_id + " where InvId=" + Variabl.gDcInvoiceID);
            else if (Variabl.gdcRinvRpo == "SC")
                General.Insert_Update_Delete("update DcSubConIncoming set STNId=" + new_STN_id + " where Dcid=" + Variabl.gDcInvoiceID);

           foreach (DataRow dRow in tTable.Rows)            
            {
                DataTable tbl = General.Get_DBRec_Details("select ItemId,CategoryCode from Item where ItemId=" + dRow["ItemId"] + "");
                int CatId = Convert.ToInt32(tbl.Rows[0]["CategoryCode"]);
                int ItemId = Convert.ToInt32(tbl.Rows[0]["ItemId"]);
                decimal Qty = Convert.ToDecimal(dRow["Qty"]) - (Convert.ToDecimal(dRow["RejQty"]) + Convert.ToDecimal(dRow["RewQty"]));
                decimal BalQty = Convert.ToDecimal(dRow["Qty"]) - (Convert.ToDecimal(dRow["RejQty"]) + Convert.ToDecimal(dRow["RewQty"]));

                General.Insert_Update_Delete("insert into [StoreAddSub]([Id],[SlNo],[CatC],[ItemId],[Qty],[BalQty]) VALUES (" + new_STN_id + "," + dRow["SlNo"] + "," + CatId + ", " + ItemId + "," + Qty + "," + BalQty + ")");
            }
        }


        private int add_New_rec_STN(string PrepBy)
        {
            int REC_NO = 0;

            if (Variabl.gdcRinvRpo == "PURCH")
            {
                REC_NO = add_rec_to_Tabl_AutoCITS(2); //TS=2 for purchase Running no.(system generated)
                TS = 2;
            }
            else if (Variabl.gdcRinvRpo == "SC")
            {
                REC_NO = add_rec_to_Tabl_AutoCITS(3); //TS=3 for SubConIn Running no.(system generated)
                TS = 3;
            }

            General.Insert_Update_Delete("insert into [StoreAdd]([Id],[STNNo],[STNdate],[TS],[PrepBy],[RemAny]) VALUES (" + REC_NO + "," + REC_NO + ",'" + DateTime.Now.ToShortDateString() + "'," + TS + ",'" + PrepBy + "','')");
            return REC_NO;
        }

        private int add_rec_to_Tabl_AutoCITS(int ts)
        {
            General.Insert_Update_Delete("insert into [AutoCITS]([TopicTS]) VALUES (" + ts + ")");
            return General.Retrieve_Id("select Max(CurrNo) from AutoCITS where TopicTS=" + ts);
        }


       
       
    }
}
