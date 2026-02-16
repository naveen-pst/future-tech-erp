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
    class clsToolCribIssue
    {
        public bool tIsPoAvail;
        

        public void Laod_GridDetails(DataGridViewComboBoxColumn ItemCode, DataGridViewTextBoxColumn ItemName, DataGridViewTextBoxColumn UOM, int POId, int CustId)
        {
            if (tIsPoAvail == true)
            {
                General.Load_GridCombo(ItemCode, "select * from Item WHERE  ItemId in (select ItemId from MfgPOsub where QtyToSend<>0 and  Poid=(select poid from MfgPO where CUSTID=" + CustId + " and POid=" + POId + "))and Hide=false Order by ItemCode");
                //General.Load_GridCombo1(ItemName, "select ProdName from ProductS Order by ProdName");
                //General.Load_GridCombo1(ItemName, "select ItemName from Item  where Hide=false order by ItemCode");
            }
            else
            {
                General.Load_GridCombo(ItemCode, "select * from Item where itemid in (select ItemId from Itemsub where nameid=" + CustId + " and classId=1) and  Hide=false  Order by ItemCode");
                //General.Load_GridCombo1(ItemName, "select ItemName from Item where Hide=false Order by ItemCode");
                if (ItemCode.Items.Count == 0)
                    General.Load_GridCombo(ItemCode, "select * from Item  where Hide=false order by ItemCode");

            }
            //General.Load_GridCombo1(UOM, "select MeasureUnit from Item  where Hide=false order by ItemCode");
        }

        public DataTable LoadDescriptionDetls(int tItemId, int tPOId)
        {
            DataTable table = new DataTable();
            if (tPOId == 0)
            {
                table = General.Get_DBRec_Details("select ItemId,ItemName,MeasureUnit,Rate from Item where ItemId= " + tItemId + "");
            }
            else
            {
                table = General.Get_DBRec_Details("select * from MfgPOsub where ItemId = " + tItemId + " and POId =" + tPOId + " and ItmCancl=false");
            }
            return table;
        }

        public clsVDC Laod_GridDetails_ItemName_Change(int tItemId, int tCustId, string tPONo, int tDcInvId, bool tredStock, Button tbtnEdit)
        {
            decimal BalQtyToSend;
            clsVDC objVDC = new clsVDC();
            BalQtyToSend = General.Retrieve_Decimal("select sum(QtyToSend) from MfgPOsub where ItemId=" + tItemId + " and POId = (select POId from MfgPO where CustId=" + tCustId + " and pono='" + tPONo.Replace("'", "''") + "' and POTally=false)");
            if (tIsPoAvail == true)
            {
                if (tItemId != 0)
                {
                    
                    if (tbtnEdit.Enabled == true)
                        if (General.Chk_Rec_Exist("select Count(*)  from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  PONO='" + tPONo.Replace("'", "''") + "'  and custId=" + tCustId + " and DcInvid=" + tDcInvId + ")") == true)
                            objVDC.POBalQty = BalQtyToSend + General.Retrieve_Decimal("select Qty from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  PONO='" + tPONo.Replace("'", "''") + "'  and CustId=" + tCustId + " and DcInvid=" + tDcInvId + ")");
                        //chng_cell_color 12, vbRed, True, 3
                        else
                            objVDC.POBalQty = BalQtyToSend;
                    //chng_cell_color 12, &H0, False, 3
                    else
                        objVDC.POBalQty = BalQtyToSend;
                    //chng_cell_color 12, &H0, False, 3
                }
                else
                {
                    objVDC.POBalQty = 0;
                    //objVDcInvoice.CellColour = System.Drawing.Color.White;
                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor = System.Drawing.Color.White.Name;
                    //chng_cell_color 12, &H0, False, 3
                }
            }
            if (tredStock == true)
            {
                if (tItemId != 0)
                {
                    if (tbtnEdit.Enabled == true)
                        if (General.Chk_Rec_Exist("select Count(*)  from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  custId=" + tCustId + " and DcInvid=" + tDcInvId + ")") == true)
                            objVDC.StkQty = General.Retrieve_Decimal("select sum(balqty) from StoreAddSub where ItemId=" + tItemId) + General.Retrieve_Decimal("select Qty from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where CustId=" + tCustId + " and DcInvid=" + tDcInvId + ")");
                        //chng_cell_color 11, vbRed, True, 3
                        else
                            objVDC.StkQty = General.Retrieve_Decimal("select sum(balqty) from StoreAddSub where ItemId=" + tItemId);
                    //chng_cell_color 11, &H0, False, 3
                    else
                        objVDC.StkQty = General.Retrieve_Decimal("select sum(BalQty) as BalQty from StoreAddSub where ItemId=" + tItemId);
                    //chng_cell_color 11, &H0, False, 3
                }
                else
                {
                    objVDC.StkQty = 0;
                    //chng_cell_color 11, &H0, False, 3
                }
            }
            return objVDC;
        }

        

        public long add_New_rec_StoreIss(DateTime tInvDate, int tCust)
        {
            long REC_NO;
            string tQuery = "";
            DataTable Table = General.Get_DBRec_Details("select * from StoreIss");
            REC_NO = add_rec_to_Tabl_AutoCITI();
            tQuery = "INSERT INTO StoreIss (Id,DOI,TI,ToWhom) VALUES (" + REC_NO + ",'" + tInvDate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + 13 + ",'" + tCust + "')";
            General.Execute_Query(tQuery);
            return REC_NO;
        }        

        public int add_rec_to_Tabl_AutoCITI()
        {
            int MaxNo;
            string tQuery = "";
            tQuery = "INSERT INTO AutoCITI (TopicTI) VALUES (" + 2 + ")";
            General.Execute_Query(tQuery);
            MaxNo = General.Retrieve_Id("select Max(CurrNo) from AutoCITI where TopicTI=2");
            return MaxNo;
        }

        public void Update_Stock_StoreIssueSub(DataTable tTable, string tDcInvId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO StoreIssSub (Id,SlNo,ItemId,CatC,IssQty,Rate) VALUES " +
                          "(" + dRow["Id"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + "," + dRow["catC"] + "," + dRow["IssQty"] + "," + 0 + ")";

                General.Execute_Query(tQuery);
            }
        }


        public bool SaveToolCribIssue(clsVToolCribIssue objVToolCribIssue, int NoOfItems, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "INSERT INTO ToolCribIssue (IssId,IssNo,IssuedDate,IssuedBy) VALUES " +
                        "(" + objVToolCribIssue.IssId + ",'" + objVToolCribIssue.IssNo + "','" + objVToolCribIssue.IssDate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVToolCribIssue.IssuedBy + ")";
            }
            else
            {
                tQuery = "UPDATE ToolCribIssue set IssId=" + objVToolCribIssue.IssId + ",IssNo='" + objVToolCribIssue.IssNo + "',IssuedDate='" + objVToolCribIssue.IssDate.ToString("yyyy/MM/dd hh:mm:ss") +
                    "',IssuedBy=" + objVToolCribIssue.IssuedBy  + "";
            }
            return (General.Execute_Query(tQuery));
        }

        public void SaveGridToolCribIssue(DataTable tTable, string tDcInvId)
        {
            string tQuery = "";
            //General.Insert_Update_Delete("delete from DcInvSub where DcInvId = " + tDcInvId + "");
            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO ToolCribIssueSub (IssId,SlNo,ItemId,Qty,GRNId,SCNId,StoreAddId) VALUES " +
                          "(" + dRow["IssId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + "," + dRow["Qty"] + "," + 
                          (dRow["GRNId"]==null?0: dRow["GRNId"]) + "," + (dRow["GRNId"] == null ? 0 : dRow["SCNId"]) + "," + (dRow["StoreAddId"] == null ? 0 : dRow["StoreAddId"]) + ")";

                General.Execute_Query(tQuery);
                //General.Insert_Update_Delete("update QuoteSub set QuoteTally=True  where  ItemId=" + dRow["ItemId"] + " And QuoteId =" + dRow["QuoteId"] + "");
            }
        }

        public bool CountToolCribIssue()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select Count(*) from ToolCribIssue ");
            return tResult;
        }

        public clsVToolCribIssue GetToolCribIssue(string tIssId)
        {
            clsVToolCribIssue objVDC = new clsVToolCribIssue();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from ToolCribIssue where IssId = " + tIssId + " ");

            if (table.Rows.Count > 0)
            {
                objVDC.IssId = Convert.ToInt32(table.Rows[0]["IssId"].ToString());
                objVDC.IssNo = table.Rows[0]["IssNo"].ToString();
                objVDC.IssDate = Convert.ToDateTime(table.Rows[0]["IssuedDate"].ToString());
                objVDC.IssuedBy = Convert.ToInt32(table.Rows[0]["IssuedBy"].ToString());
            }
            return objVDC;
        }

        public DataTable GetGridToolCribIssue(string tDcInvId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from ToolCribIssueSub where IssId = " + tDcInvId + "");
            return table;
        }

        public DataTable LoadDrwCodeDescriptionDetls(string tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,FTCode from Item where ItemId=" + tItemId + "");
            return table;
        }

        //public Boolean chk_for_modi_or_Del(int tDcInvId, string tDCNo, string tName)
        //{
        //    if (tName == "Deletion")
        //    {
        //        if (General.Chk_Rec_Exist("SELECT Count(*) FROM DcInv WHERE DcInvId=" + tDcInvId + " AND invno <> '' AND invno is not null and invno <>'nil'") == true)
        //        {
        //            MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC NO: " + tDCNo + ", since Invoice is made already with this DC!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
        //            return false;
        //        }
        //    }
        //    if (General.Retrieve_Id("SELECT Sum(rejqty+rewqty) from dcinvsub WHERE DcInvId=" + tDcInvId) > 0)
        //    {
        //        MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC No: " + tDCNo + ", since Rejection and Rework Qty from Customer has been made!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
        //        return false;
        //    }
        //    else if (General.Chk_Rec_Exist("SELECT count(*) FROM DcInv WHERE DcInvId=" + tDcInvId + " AND TotVal<>Balance") == true)
        //    {
        //        MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC No: " + tDCNo + ", since some Cash flow has been made in this regard!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
        //        return false;
        //    }

        //    return true;
        //}

        public bool DeleteToolCribIssue(int tDcInvId)
        {
            string tQuery = "";            
            tQuery = "delete from ToolCribIssue where IssId = " + tDcInvId + "";
            return (General.Execute_Query(tQuery));
        }

        public DataTable GetGridToolCribIssue(int tPOId, Button btnView)
        {
            DataTable table = new DataTable();
            //if (btnView.Enabled == true)
            //    //table = General.Get_DBRec_Details("select * from DCINVSUB where  DcInvId in(select DcInvId from DCINV where InvNo='" + tDcInvId + "' ) order by DcInvId,SlNo");
            //else
                table = General.Get_DBRec_Details("select * from MfgPOsub where POId =" + tPOId + " And QtyToSend>0 And ItmCancl=false");
            //table = General.Get_DBRec_Details("select * from DcInvsub where DcInvId = " + tDcInvId + " order by SlNo");
            return table;
        }
        


































    }
}
