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
    class clsStockIssue
    {
        public void Laod_GridDetails(DataGridViewComboBoxColumn ItemCode, DataGridViewTextBoxColumn ItemName, DataGridViewTextBoxColumn UOM)
        {
            //General.Load_GridCombo(ItemCode, "select * from Item Where hide=0 and ItemId in(Select distinct(ItemId) from StoreAddSub Where BalQty>0) order by ItemCode");
            //General.Load_GridCombo1(ItemName, "select ItemName from Item  where hide=0 and ItemId in(Select distinct(ItemId) from StoreAddSub Where BalQty>0) order by ItemCode");
            //General.Load_GridCombo1(UOM, "select MeasureUnit from Item  where Hide=false order by ItemCode");
        }

        public clsVStockIssue Laod_GridDetails_ItemName_Change(int tItemId, int tId, Button tbtnEdit)
        {
            clsVStockIssue objVStockIssue = new clsVStockIssue();
              
                if (tItemId != 0)
                {
                    if (tbtnEdit.Enabled == true)
                        if (General.Chk_Rec_Exist("select count(*)  from StoreIssSub where ItemId=" + tItemId + " and id=" + tId) == true)
                            objVStockIssue.StkQty = 0;
                        //chng_cell_color 11, vbRed, True, 3
                        else
                            objVStockIssue.StkQty = General.Retrieve_Decimal("select sum(BalQty) as BalQty from StoreAddSub where ItemId=" + tItemId);
                    //chng_cell_color 11, &H0, False, 3
                    else
                        objVStockIssue.StkQty = General.Retrieve_Decimal("select sum(BalQty) as BalQty from StoreAddSub where ItemId=" + tItemId);
                    //chng_cell_color 11, &H0, False, 3
                }
                else
                {
                    objVStockIssue.StkQty = 0;
                    //chng_cell_color 11, &H0, False, 3
                }

                return objVStockIssue;
        }

        public bool SaveStoreIss(clsVStockIssue objVStockIssue, int NoOfItems, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "INSERT INTO StoreIss (Id,StoreIssid,IssNo,DOI,TI,ToWhom,RemAny,CompanyId,NoOfItems,CreatedBy,CreatedOn,Category) VALUES " +
                        "(" + objVStockIssue.Id + "," + objVStockIssue.Id + ",'" + objVStockIssue.IssNo + "','" + objVStockIssue.DOI.ToString("yyyy/MM/dd hh:mm:ss") + 
                        "'," + 1 + ",'" + objVStockIssue.ToWhom + "','" + objVStockIssue.RemAny + "'," + objVStockIssue.CompanyId + "," + NoOfItems + "," + Variabl.gUserId + 
                        ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVStockIssue.Category + ")";
            }
            else
            {
                tQuery = "UPDATE StoreIss set Id=" + objVStockIssue.Id + ",StoreIssid=" + objVStockIssue.Id + ",IssNo='" + objVStockIssue.IssNo + 
                    "',DOI='" + objVStockIssue.DOI.ToString("yyyy/MM/dd hh:mm:ss") + "',TI=" + 1 + ",ToWhom='" + objVStockIssue.ToWhom + 
                    "',RemAny='" + objVStockIssue.RemAny + "',CompanyId=" + objVStockIssue.CompanyId + ",NoOfItems=" + NoOfItems +
                    ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn='" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',Category = " + objVStockIssue.Category + " WHERE Id = " + objVStockIssue.Id + "";
            }
            return (General.Execute_Query(tQuery));
        }

        public void SaveGridDC(DataTable tTable, string tDcInvId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO StoreIssSub (Id,SlNo,ItemId,IssQty,DcRowRem) VALUES " +
                          "(" + dRow["Id"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + "," + dRow["IssQty"] + ",'" + dRow["DcRowRem"] + "')";

                General.Execute_Query(tQuery);
            }
        }

        public bool CountDcInvoice()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select Count(*) from StoreIss where CompanyId = " + Variabl.gCompanyId + "");
            return tResult;
        }

        public clsVStockIssue GetDcInv(string tId)
        {
            clsVStockIssue objVStockIssue = new clsVStockIssue();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from StoreIss where Id = " + tId + " ");

            if (table.Rows.Count > 0)
            {
                objVStockIssue.Id = Convert.ToInt32(table.Rows[0]["Id"].ToString());
                objVStockIssue.IssNo = table.Rows[0]["IssNo"].ToString();
                objVStockIssue.DOI = Convert.ToDateTime(table.Rows[0]["DOI"].ToString());
                objVStockIssue.ToWhom = table.Rows[0]["ToWhom"].ToString();
                objVStockIssue.RemAny = table.Rows[0]["RemAny"].ToString();
                objVStockIssue.Category = Convert.ToInt32(table.Rows[0]["Category"]);
                if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
                {
                    objVStockIssue.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                    objVStockIssue.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
                }
                if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
                {
                    objVStockIssue.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                    objVStockIssue.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
                }
                objVStockIssue.CompanyId = Variabl.gCompanyId;
            }
            return objVStockIssue;
        }

        public DataTable GetGridDC(string tId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from StoreIssSub where Id = " + tId + " order by SlNo");
            return table;
        }

        public DataTable LoadDrwCodeDescriptionDetls(string tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }

        public bool DeleteStoreIss(int tId)
        {
            string tQuery = "";
            tQuery = "delete from StoreIss where Id = " + tId + "";
            return (General.Execute_Query(tQuery));
        }

        public long add_New_rec_StoreIss(DateTime tInvDate, string tCust)
        {
            clsStockIssue objStockIssue = new clsStockIssue();
            long REC_NO;
            string tQuery = "";
            DataTable Table = General.Get_DBRec_Details("select * from StoreIss");
            REC_NO = objStockIssue.add_rec_to_Tabl_AutoCITI();
            tQuery = "INSERT INTO StoreIss (Id,DOI,TI,ToWhom) VALUES (" + REC_NO + "," + tInvDate.ToShortDateString() + "," + 1 + ",'" + tCust + "')";
            General.Execute_Query(tQuery);
            return REC_NO;
        }

        public int add_rec_to_Tabl_AutoCITI()
        {
            int MaxNo;
            string tQuery = "";
            tQuery = "INSERT INTO AutoCITI (TopicTI) VALUES (" + 1 + ")";
            General.Execute_Query(tQuery);
            MaxNo = General.Retrieve_Id("select Max(CurrNo) from AutoCITI where TopicTI=1");
            return MaxNo;
        }
       








    }
}
