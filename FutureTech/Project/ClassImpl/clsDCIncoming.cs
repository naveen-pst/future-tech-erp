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
    class clsDCIncoming
    {
        public bool tIsPoAvail;
        public void GetCustomerDetails(ComboBox cmbCust, ComboBox cmbPONo, DataGridViewComboBoxColumn ItemCode, bool tnew_flag)
        {
            int CustId;
            CustId = General.Retrieve_Id("Select CustId from customer where CustName='" + cmbCust.Text.Replace("'", "''") + "'");

            General.Load_GridCombo(ItemCode, "select * from Item where itemid in (select ItemId from Itemsub where nameid =" + CustId + " and classId=1)and  Hide=false ");
            if (ItemCode.Items.Count == 0)
                General.Load_GridCombo(ItemCode, "select * from Item  where Hide=false order by ItemCode");

            if (tnew_flag == true)
            {
                General.Load_Combo(cmbPONo, "select POId,PONo from LabPO where poid in(select poid from labposub where itmcancl=false and QtyToSend<>0) and CustId=" + CustId + " and PoTallyR=false and cancl=false");
            }
        }

        public void IsPoAvail(Control C, int POId, int CustId)
        {
            foreach (Control c in C.Controls)
            {
                if (c is Button)
                {
                    if (c.Name == "btnAdd" && c.Enabled == true)

                        if (General.Chk_Rec_Exist("Select Count(*) from LabPo where PoTallyR=false and custid=" + CustId + " and POId=" + POId + "") == false)
                            tIsPoAvail = false;
                        else
                            tIsPoAvail = true;

                    else if (c.Name == "btnEdit" && c.Enabled == true)

                        if (General.Chk_Rec_Exist("Select Count(*) from LabPo where  custid=" + CustId + " and POId=" + POId + "") == false)
                            tIsPoAvail = false;
                        else
                            tIsPoAvail = true;
                }
            }
        }

        public void Laod_GridDetails(DataGridViewComboBoxColumn ItemCode, DataGridViewTextBoxColumn ItemName, DataGridViewTextBoxColumn UOM, int POId, int CustId)
        {
            if (tIsPoAvail == true)
            {
                General.Load_GridCombo(ItemCode, "select * from Item WHERE  ItemId in (select ItemId from LabPOsub where QtyToReci>0 and ItmCancl=false and  Poid=(select poid from LabPO where CUSTID=" + CustId + " and POid=" + POId + "))and Hide=false Order by ItemCode");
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

        public DataTable LoadDrwCodeDescriptionDetls(string tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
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
                table = General.Get_DBRec_Details("select * from LabPOsub where ItemId = " + tItemId + " and POId =" + tPOId + " and ItmCancl=false");
            }
            return table;
        }

        public clsVDCIncoming Laod_GridDetails_ItemName_Change(int tItemId, int tCustId, string tPONo, int tDcId, Button tbtnEdit)
        {
            decimal BalQtyToSend;
            clsVDCIncoming objVDCIncoming = new clsVDCIncoming();
            BalQtyToSend = General.Retrieve_Decimal("select sum(QtyToReci) from LabPOsub where ItemId=" + tItemId + " and POId = (select POId from LabPO where CustId=" + tCustId + " and pono='" + tPONo.Replace("'", "''") + "' and PoTallyR=false)");
            if (tIsPoAvail == true)
            {
                if (tItemId != 0)
                {

                    if (tbtnEdit.Enabled == true)
                        if (General.Chk_Rec_Exist("select Count(*)  from DcIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcIncoming  where  PONO='" + tPONo.Replace("'", "''") + "'  and custId=" + tCustId + " and Dcid=" + tDcId + ")") == true)
                            objVDCIncoming.POBalQty = BalQtyToSend + General.Retrieve_Decimal("select Qty from DcIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcIncoming  where  PONO='" + tPONo.Replace("'", "''") + "'  and CustId=" + tCustId + " and Dcid=" + tDcId + ")");
                        //chng_cell_color 12, vbRed, True, 3
                        else
                            objVDCIncoming.POBalQty = BalQtyToSend;
                    //chng_cell_color 12, &H0, False, 3
                    else
                        objVDCIncoming.POBalQty = BalQtyToSend;
                    //chng_cell_color 12, &H0, False, 3
                }
                else
                {
                    objVDCIncoming.POBalQty = 0;
                    //objVDcInvoice.CellColour = System.Drawing.Color.White;
                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor = System.Drawing.Color.White.Name;
                    //chng_cell_color 12, &H0, False, 3
                }
            }
            return objVDCIncoming;
        }


        public void Update_Dele_With_LabPO(string tDcId)
        {
            int poIDD;
            if (General.Chk_Rec_Exist("select Count(*) from LabPO where PONo=(select pono from DcIncoming where DcId=" + tDcId + ") and CustID=(select custid from dcincoming where DcId=" + tDcId + ")") == true)
            {
                poIDD = General.Retrieve_Id("select POId from LabPO where PONo=(select pono from DcIncoming where DcId=" + tDcId + ") and CustID=(select custid from dcincoming where DcId=" + tDcId + ")");
                DataTable tbl = General.Get_DBRec_Details("select ItemId,Qty from DcIncomingSub where DcId =" + tDcId);
                if (tbl.Rows.Count != 0)
                {
                    for (int i = 0; i < tbl.Rows.Count; i++)
                    {
                        General.Insert_Update_Delete("update LabPOSub set QtyToReci = QtyToReci + " + tbl.Rows[i]["Qty"].ToString() + " where ItemId=" + tbl.Rows[i]["ItemId"].ToString() + " and POId = " + poIDD);
                    }
                }
                ////'to set the POtally=false whether is false or true already
                General.Insert_Update_Delete("Update LabPO set POtallyR=false where POId=" + poIDD);
            }
        }

        public bool SaveDCIncoming(clsVDCIncoming objVDCIncoming, int NoOfItems, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "INSERT INTO DcIncoming (DcId,DcNo,DcDate,CustId,PONo,PODate,Transport,Vehicleno,Transfrom" +
                        ",TransTo,DcRem,DcTally,CompanyId,NoOfItems,CreatedBy,CreatedOn,ExitDays) VALUES " +
                        "(" + objVDCIncoming.DcId + ",'" + objVDCIncoming.DCNo + "','" + objVDCIncoming.DCDate.ToShortDateString() + "'," + objVDCIncoming.CustomerId + ",'" + objVDCIncoming.PONo + "','" + objVDCIncoming.PODate.ToShortDateString() + "','" + objVDCIncoming.Transport + "','" + objVDCIncoming.Vehicleno + "','" + objVDCIncoming.Transfrom + "'" +
                        ",'" + objVDCIncoming.TransTo + "','" + objVDCIncoming.Rem + "'," + objVDCIncoming.DcTally + "," + objVDCIncoming.CompanyId + "," + NoOfItems + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVDCIncoming.ExitDays + ")";
            }
            else
            {
                tQuery = "UPDATE DcIncoming set DcId=" + objVDCIncoming.DcId + ",DcNo='" + objVDCIncoming.DCNo + "',DcDate='" + objVDCIncoming.DCDate.ToShortDateString() + "',CustId=" + objVDCIncoming.CustomerId + ",PONo='" + objVDCIncoming.PONo + "',PODate='" + objVDCIncoming.PODate.ToShortDateString() + "',Transport='" + objVDCIncoming.Transport + "',Vehicleno='" + objVDCIncoming.Vehicleno + "',Transfrom='" + objVDCIncoming.Transfrom + "'" +
                    ",TransTo='" + objVDCIncoming.TransTo + "',DcRem='" + objVDCIncoming.Rem + "',CompanyId=" + objVDCIncoming.CompanyId + ",NoOfItems=" + NoOfItems + ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',ExtiDays=" + objVDCIncoming.ExitDays + " WHERE DcId = " + objVDCIncoming.DcId + "";
            }
            return (General.Execute_Query(tQuery));
        }

        public void SaveGridDC(DataTable tTable, string tDcInvId)
        {
            string tQuery = "";
            //General.Insert_Update_Delete("delete from DcInvSub where DcInvId = " + tDcInvId + "");
            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO DcIncomingSub (DcId,SlNo,ItemId,ProductId,Qty,BalQty,DcRowRem,JobOrder) VALUES " +
                          "(" + dRow["DcId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + "," + dRow["ProductId"] + "," + dRow["Qty"] + "," + dRow["Qty"] + ",'" + dRow["DcRowRem"] + "','" + dRow["JobOrder"] + "')";

                General.Execute_Query(tQuery);
                //General.Insert_Update_Delete("update QuoteSub set QuoteTally=True  where  ItemId=" + dRow["ItemId"] + " And QuoteId =" + dRow["QuoteId"] + "");
            }
        }

        public long Add_New_Rec_StoreAdd(DateTime tInvDate, string tCust)
        {
            clsDCIncoming objDCIncoming = new clsDCIncoming();
            long REC_NO;
            string tQuery = "";
            DataTable Table = General.Get_DBRec_Details("select * from StoreAdd");
            REC_NO = objDCIncoming.Add_Rec_To_Tabl_AutoCITS();
            tQuery = "INSERT INTO StoreAdd (Id,Addno,Adddate,TS,PrepBy) VALUES (" + REC_NO + "," + REC_NO + "," + tInvDate.ToShortDateString() + "," + 3 + ",'" + tCust + "')";
            General.Execute_Query(tQuery);
            return REC_NO;
        }


        public int Add_Rec_To_Tabl_AutoCITS()
        {
            int MaxNo;
            string tQuery = "";
            tQuery = "INSERT INTO AutoCITS (TopicTS) VALUES (" + 3 + ")";
            General.Execute_Query(tQuery);
            MaxNo = General.Retrieve_Id("select Max(CurrNo) from AutoCITS where TopicTS=3");
            return MaxNo;
        }


        public void Update_Stock_StoreAddSub(DataTable tTable, string tDcInvId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO StoreAddSub (Id,SlNo,ItemId,CatC,Qty,BalQty) VALUES " +
                          "(" + dRow["Id"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + "," + dRow["catC"] + "," + dRow["Qty"] + "," + dRow["Qty"] + " )";

                General.Execute_Query(tQuery);
            }
        }

        public bool CountDcInvoice()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select Count(*) from DcIncoming where CompanyId = " + Variabl.gCompanyId + "");

            return tResult;
        }

        public clsVDCIncoming GetDcIncoming(string tDcId)
        {
            clsVDCIncoming objVDCIncoming = new clsVDCIncoming();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from DcIncoming where DcId = " + tDcId + " ");

            if (table.Rows.Count > 0)
            {
                objVDCIncoming.DcId = Convert.ToInt32(table.Rows[0]["DcId"].ToString());
                objVDCIncoming.CustomerId = Convert.ToInt32(table.Rows[0]["CustId"].ToString());
                objVDCIncoming.DCNo = table.Rows[0]["DCNo"].ToString();
                objVDCIncoming.DCDate = Convert.ToDateTime(table.Rows[0]["DCDate"].ToString());
                objVDCIncoming.PONo = table.Rows[0]["PoNo"].ToString();
                objVDCIncoming.PODate = Convert.ToDateTime(table.Rows[0]["PoDate"].ToString());
                objVDCIncoming.Transport = table.Rows[0]["Transport"].ToString();
                objVDCIncoming.Vehicleno = table.Rows[0]["VehicleNo"].ToString();
                objVDCIncoming.Transfrom = table.Rows[0]["TransFrom"].ToString();
                objVDCIncoming.TransTo = table.Rows[0]["TransTo"].ToString();
                objVDCIncoming.Rem = table.Rows[0]["DcRem"].ToString();

                objVDCIncoming.CompanyId = Variabl.gCompanyId;
                if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
                {
                    objVDCIncoming.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                    objVDCIncoming.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
                }
                if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
                {
                    objVDCIncoming.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                    objVDCIncoming.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
                }
            }
            return objVDCIncoming;
        }

        public DataTable GetGridDCIncoming(string tDcId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from DcIncomingSub where DcId = " + tDcId + "");
            return table;
        }

        public Boolean chk_for_modi_or_Del(int tDcId, string tDCNo)
        {
            if (General.Chk_Rec_Exist("SELECT Count(*) FROM DcIncomingSub WHERE DcId=" + Convert.ToInt32(tDcId) + " AND BalQty<>Qty ")==true)
            {
                MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC No: " + tDCNo + ",  since some Finished Items has been returned back to the customer  !!!!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                return false;
            }
            else if (General.Chk_Rec_Exist("SELECT Count(*) FROM StoreAddSub WHERE  BalQty <> Qty AND id=(select StoreAddId from DcIncoming where dcid=" + Convert.ToInt32(tDcId) + ")") == true)
            {
                MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC No: " + tDCNo + ", since some Cash flow has been made in this regard!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                return false;
            }

            return true;
        }

        public bool DeleteDcInvoice(int tDcId)
        {
            string tQuery = "";
            tQuery = "delete from DcIncoming where DcId = " + tDcId + "";
            return (General.Execute_Query(tQuery));
        }


      

//        Private Sub add_row_to_POTrack_Tbl(ByVal l_poid As Long, ByVal l_DocId As Long, ByVal Slno As Integer, ByVal l_ItemId As Long, ByVal QtyReduced As Single)
//    clsobj.open_temp_rec3 ("select * from  SubconPOTrack")
//    With clsobj.tmp_Rec3
//        .AddNew
//            .Fields("DCId") = l_DocId
//            .Fields("POId") = l_poid
//            .Fields("SlNo") = Slno
//            .Fields("ItemId") = l_ItemId
//            .Fields("QtyReduced") = QtyReduced
//        .Update
//    End With
//    clsobj.close_temp_rec3
//End Sub








    }
}
