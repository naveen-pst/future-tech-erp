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
    class clsDCSubConIn
    {
        public bool tIsPoAvail;
        public void GetVendorDetails(ComboBox cmbVendor, ComboBox cmbPONo, ComboBox cmbRefDCno,  bool tnew_flag)
        {
            int VendId;
            VendId = General.Retrieve_Id("Select VendId from vendor where VendName='" + cmbVendor.Text.Replace("'", "''") + "'");

            //General.Load_Combo(cmbPONo, "select POId,PONo from SubConPO where poid in(select poid from Subconposub where itmcancl=false and QtyToReci<>0) and VendId=" + VendId + " and POTally=false and cancl=false");
            General.Load_Combo(cmbPONo, "select SP.POId,SP.PONo from SubConPO SP,DCSubconOutgoingsub DCSS,dcsubconoutgoing DCS,subconposub SSD where DCS.POID =SP.POId and SP.POId=SSD.POId and SSD.ItemId=DCSS.ItemId and DCSS.DcId = DCS.DcId and SP.VendId= " + VendId + " and POTally=false and cancl=false");

        }

        public void GetDCDetails(int tVendId, ComboBox cmbPONo, ComboBox cmbRefDCno, bool tnew_flag)
        {

            if (General.Chk_Rec_Exist("Select * from SubConPo where VendId=" + tVendId + " and PONo='" + cmbPONo.Text.Replace("'", "''") + "'") == false && tnew_flag == true)
            {
                General.Load_Combo(cmbRefDCno, "Select DcId,DCno  from DCSubconOutgoing where DCtally=false and VendId=" + tVendId);
            }
            else
            {
                General.Load_Combo(cmbRefDCno, "Select DcId,DCno  from DCSubconOutgoing where DCtally=false and VendId=" + tVendId + " ");
                //and PONo = " + cmbPONo.SelectedValue + "
            }
        }

        public void IsPoAvail(Control C, int POId, int Vendid)
        {
            foreach (Control c in C.Controls)
            {
                if (c is Button)
                {
                    if (c.Name == "btnAdd" && c.Enabled == true)

                        if (General.Chk_Rec_Exist("Select * from SubConPo where potally=false and VendId=" + Vendid + " and POId=" + POId + "") == false)
                            tIsPoAvail = false;
                        else
                            tIsPoAvail = true;

                    else if (c.Name == "btnEdit" && c.Enabled == true)

                        if (General.Chk_Rec_Exist("Select * from SubConPo where  VendId=" + Vendid + " and POId=" + POId + "") == false)
                            tIsPoAvail = false;
                        else
                            tIsPoAvail = true;
                }
            }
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
                table = General.Get_DBRec_Details("select * from SubConPOsub where ItemId = " + tItemId + " and POId =" + tPOId + " and ItmCancl=false");
            }
            return table;
        }


        public clsVDCSubConIn Laod_GridDetails_ItemName_Change(int tItemId, int tVendId, string tPONo, string tDCNo, int tDcId, bool tredStock, Button tbtnEdit)
        {
            decimal BalQtyToSend;
            decimal DCBalQtyToSend;
            string tQuery;
            bool refDC;
            clsVDCSubConIn objVDCSubConIn = new clsVDCSubConIn();
            BalQtyToSend = General.Retrieve_Decimal("select sum(QtyToReci) from SubConPOsub where ItemId=" + tItemId + " and POId = (select POId from SubConPO where VendId=" + tVendId + " and pono='" + tPONo.Replace("'", "''") + "' and POTally=false)");
            if (tItemId != 0)
            {
                if (General.Chk_Rec_Exist("select Count(*) from dcsubconoutgoing where VendId=" + tVendId + " and dcno='" + tDCNo.Replace("'", "''") + "'") == true)
                    refDC = true;
                else
                    refDC = false;
                if (tIsPoAvail == false)
                {
                    if (refDC == false)
                        DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" + tItemId + " and DcId in (select DcId from DcSubConOutgoing where VendId=" + tVendId + " and DcTally=false )");
                    else
                        DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" + tItemId + " and DcId = (select DcId from DcSubConOutgoing where VendId=" + tVendId + " and dcno='" + tDCNo.Replace("'", "''") + "')");
                }
                else
                {
                    if (refDC == false)
                        DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" + tItemId + " and DcId in (select DcId from DcSubConOutgoing where VendId=" + tVendId + " and DcTally=false and PONo='" + tPONo.Replace("'", "''") + "')");
                    else
                        DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" + tItemId + " and DcId = (select DcId from DcSubConOutgoing where VendId=" + tVendId + " and dcno='" + tDCNo.Replace("'", "''") + "' and PONo='" + tPONo.Replace("'", "''") + "')");
                }

                if (tbtnEdit.Enabled == true)
                {
                    if (General.Chk_Rec_Exist("select * from dcSubConOutgoing where VendId=" + tVendId + " and dcno='" + tDCNo.Replace("'", "''") + "'") == true)
                    {
                        if (tIsPoAvail == true)
                            tQuery = "select Qty  from DcsubconIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcsubconIncoming  where  PONO='" + tPONo.Replace("'", "''") + "'  and VendId=" + tVendId + " and Dcid=" + tDcId + " and RefDcNO='" + tDCNo.Replace("'", "''") + "')";
                        else
                            tQuery = "select Qty  from DcsubconIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcsubconIncoming  where  VendId=" + tVendId + " and Dcid=" + tDcId + " and RefDcNO='" + tDCNo.Replace("'", "''") + "')";
                    }
                    else
                    {
                        if (tIsPoAvail == true)
                            tQuery = "select Qty  from DcsubconIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcsubconIncoming  where  PONO='" + tPONo.Replace("'", "''") + "'  and VendId=" + tVendId + " and Dcid=" + tDcId + ")";
                        else
                            tQuery = "select Qty  from DcsubconIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcsubconIncoming  where  VendId=" + tVendId + " and Dcid=" + tDcId + ")";
                    }
                    if (General.Chk_Rec_Exist(tQuery) == true)
                        objVDCSubConIn.DCBalQty = DCBalQtyToSend + General.Retrieve_Decimal(tQuery);
                    //chng_cell_color 12, vbRed, True, 3
                    else
                        objVDCSubConIn.DCBalQty = DCBalQtyToSend;
                    //chng_cell_color 12, &H0, False, 3
                }
                else
                    objVDCSubConIn.DCBalQty = DCBalQtyToSend;
                //chng_cell_color 12, &H0, False, 3
            }
            else
            {
                objVDCSubConIn.DCBalQty = 0;
                //objVDcInvoice.CellColour = System.Drawing.Color.White;
                //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor = System.Drawing.Color.White.Name;
                //chng_cell_color 12, &H0, False, 3
            }

            if (tIsPoAvail == true)
            {

                if (tItemId != 0)
                {
                    if (tbtnEdit.Enabled == true)
                    {
                        if (General.Chk_Rec_Exist("select * from dcSubConOutgoing where VendId=" + tVendId + " and dcno='" + tDCNo.Replace("'", "''") + "'") == true)
                            tQuery = "select Qty  from DcsubconIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcsubconIncoming  where  PONO='" + tPONo.Replace("'", "''") + "'  and VendId=" + tVendId + " and Dcid=" + tDcId + " and RefDcNO='" + tDCNo.Replace("'", "''") + "')";
                        else
                            tQuery = "select Qty  from DcsubconIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcsubconIncoming  where  PONO='" + tPONo.Replace("'", "''") + "'  and VendId=" + tVendId + " and Dcid=" + tDcId + ")";

                        if (General.Chk_Rec_Exist(tQuery) == true)
                            objVDCSubConIn.POBalQty = BalQtyToSend + General.Retrieve_Decimal(tQuery);
                        //chng_cell_color 12, vbRed, True, 3
                        else
                            objVDCSubConIn.POBalQty = BalQtyToSend;
                        //chng_cell_color 12, &H0, False, 3
                    }
                    else
                        objVDCSubConIn.POBalQty = BalQtyToSend;
                    //chng_cell_color 12, &H0, False, 3
                }
                else
                {
                    objVDCSubConIn.POBalQty = 0;
                }
            }            
            return objVDCSubConIn;
        }
//      
        public Boolean chk_for_modi_or_Del(int tDcId, string tDCNo, string tName, bool tredStock)
        {
            if (tName == "Deletion")
            {
                if (General.Chk_Rec_Exist("SELECT * FROM DcSubConIncoming WHERE DcId=" + tDcId + " AND invno is not null and invno <>'nil'") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC NO: " + tDCNo + ", since Invoice is made already with this DC!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    return false;
                }
            }
            if (General.Chk_Rec_Exist("SELECT * FROM DcSubConIncoming WHERE DcId=" + tDcId + " AND SCNSubConId > 0") == true)
            {
                MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC NO: " + tDCNo + ", since Invoice is made already with this DC!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (General.Retrieve_Id("SELECT Sum(rejqty+rewqty) from DcSubConIncomingSub WHERE DcId=" + tDcId) > 0)
            {
                MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC No: " + tDCNo + ", since Rejection and Rework Qty from Customer has been made!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                return false;
            }
            else if (General.Chk_Rec_Exist("SELECT * FROM DcSubConIncoming WHERE DcId=" + tDcId + " AND TotVal<>Balance") == true)
            {
                MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC No: " + tDCNo + ", since some Cash flow has been made in this regard!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                return false;
            }
            else if (General.Chk_Rec_Exist("SELECT * from StoreAddSub WHERE  BalQty <> Qty AND id=(select TmpStoreAddId from DcSubConIncoming where dcid=" + tDcId + ")") == true && tredStock == true)
            {
                MessageBox.Show(Form.ActiveForm, "Deletion not allowed , Since Some material has been issued  after receiving this challan:DC No: " + tDCNo + "", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                return false;
            }

            return true;
        }

        public void update_dele_with_SubconPO_SubconDCs(string tDcId)
        {
            try
            {
                int poIDD;
                DataTable table = new DataTable();
                if (General.Chk_Rec_Exist("select * from SubconPO where PONo=(select pono from DcSubConIncoming where DcId=" + tDcId + ") and VendId=(select VendId from DcSubConIncoming where dcid=" + tDcId + ")") == true)
                {
                    poIDD = General.Retrieve_Id("select POId from SubConPO where PONo=(select pono from DcSubConIncoming where DcId=" + tDcId + ") and VendId=(select VendId from DcSubConIncoming where dcid=" + tDcId + ")");
                    DataTable tbl = General.Get_DBRec_Details("select ItemId,Qty,updateTrack from dcSubConIncomingSub where dcId =" + tDcId);
                    if (tbl.Rows.Count != 0)
                    {
                        for (int i = 0; i < tbl.Rows.Count; i++)
                        {
                            update_delete(Convert.ToInt32(tbl.Rows[i]["ItemId"].ToString()), tbl.Rows[i]["updateTrack"].ToString());
                            General.Insert_Update_Delete("update SubConPOSub set QtyToReci = QtyToReci + " + tbl.Rows[i]["Qty"].ToString() + " where ItemId=" + tbl.Rows[i]["ItemId"].ToString() + " and POId = " + poIDD);
                        }
                    }
                    ////'to set the POtally=false whether is false or true already
                    General.Insert_Update_Delete("Update SubConPO set POtally=false where POId=" + poIDD);
                }
                else
                {
                    table = General.Get_DBRec_Details("select ItemId,Qty,updateTrack from dcSubConIncomingSub where dcId =" + tDcId);
                    if (table.Rows.Count != 0)
                    {
                        for (int i = 0; i < table.Rows.Count; i++)
                        {
                            update_delete(Convert.ToInt32(table.Rows[i]["ItemId"].ToString()), table.Rows[i]["updateTrack"].ToString());
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool DeleteDcInvoice(int tDcId)
        {
            string tQuery = "";
            tQuery = "delete from DcOutgoingInv where DcId = " + tDcId + "";
            return (General.Execute_Query(tQuery));
        }

        public void update_delete(int ItemId, string IdsStr)
        {
            string T_Dcid = null;
            string T_Val = null;
            int i = 0;
            DataTable table = new DataTable();
            for (i = 0; i <= 200; i += 2) // considering max 100 dc can be deducted in one bill, if it is less then exit for is used
            {
                char sep = ',';
                T_Dcid = General.Str_Split_Using_Separator(IdsStr, sep, i);
                if (!string.IsNullOrEmpty(T_Dcid))
                {
                    T_Val = General.Str_Split_Using_Separator(IdsStr, sep, i + 1);
                    table = General.Get_DBRec_Details("select BalQty from dcSubConOutgoingsub where dcid=" + T_Dcid + " and ItemId=" + ItemId);
                    if (table.Rows.Count != 0)
                    {
                        //for (int j = 0; j < table.Rows.Count; j++)
                        //{
                        decimal BalQty = Convert.ToDecimal(table.Rows[0]["BalQty"].ToString()) + Convert.ToDecimal(T_Val);
                        General.Insert_Update_Delete("update dcSubConOutgoingsub set BalQty = " + BalQty + " where ItemId=" + ItemId + " and DcId = " + T_Dcid);
                        General.Insert_Update_Delete("Update DcSubconOutgoing set DcTally=false where DcId=" + T_Dcid);
                        //}
                    }
                }
                else
                {
                    break;
                }
            }
        }

        public bool SaveDcSubConIn(clsVDCSubConIn objVDCSubConIn, int NoOfItems, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "INSERT INTO DcSubConIncoming (DcId,DcNo,DcDate,RefDcNo,RefDcDate,VendId,PONo,PODate,Transport,Vehicleno,Transfrom" +
                        ",TransTo,DcRem,DcSign,CompanyId,NoOfItems,DCReturnRM,TmpStoreAddId,CreatedBy,CreatedOn) VALUES " +
                        "(" + objVDCSubConIn.DcId + ",'" + objVDCSubConIn.DCNo + "','" + objVDCSubConIn.DCDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVDCSubConIn.RefDcNo + "','" + objVDCSubConIn.RefDcDate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVDCSubConIn.VendId + ",'" + objVDCSubConIn.PONo + "','" + objVDCSubConIn.PODate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVDCSubConIn.Transport + "','" + objVDCSubConIn.Vehicleno + "','" + objVDCSubConIn.Transfrom + "'" +
                        ",'" + objVDCSubConIn.TransTo + "','" + objVDCSubConIn.Rem + "'," + objVDCSubConIn.DCSigned + "," + objVDCSubConIn.CompanyId + "," + NoOfItems + "," + objVDCSubConIn.DCReturnRM + "," + objVDCSubConIn.TmpStoreAddId + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "')";
            }
            else
            {
                tQuery = "UPDATE DcSubConIncoming set DcId=" + objVDCSubConIn.DcId + ",DcNo='" + objVDCSubConIn.DCNo + "',DcDate='" + objVDCSubConIn.DCDate.ToString("yyyy/MM/dd hh:mm:ss") + "',RefDcNo='" + objVDCSubConIn.RefDcNo + "',RefDcDate='" + objVDCSubConIn.RefDcDate.ToString("yyyy/MM/dd hh:mm:ss") + "',VendId=" + objVDCSubConIn.VendId + ",PONo='" + objVDCSubConIn.PONo + "',PODate='" + objVDCSubConIn.PODate.ToString("yyyy/MM/dd hh:mm:ss") + "',Transport='" + objVDCSubConIn.Transport + "',Vehicleno='" + objVDCSubConIn.Vehicleno + "',Transfrom='" + objVDCSubConIn.Transfrom + "'" +
                    ",TransTo='" + objVDCSubConIn.TransTo + "',DcRem='" + objVDCSubConIn.Rem + "',DcSign=" + objVDCSubConIn.DCSigned + ",CompanyId=" + objVDCSubConIn.CompanyId + ",NoOfItems=" + NoOfItems + ",DCReturnRM = " + objVDCSubConIn.DCReturnRM + ",TmpStoreAddId = " + objVDCSubConIn.TmpStoreAddId + ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn='" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' WHERE DcId = " + objVDCSubConIn.DcId + "";
            }
            return (General.Execute_Query(tQuery));
        }

        //''                        0                       1                                    2                         3                   4        5        6                7        8        9
        //msflex.FormatString = " Sl No|         WoNo          |         Item Code / Part No.            |           Item Name             | DC Qty |Qty Recd.|Qty Rej.|Qty.Left W/Supp| POBalQty |Remarks |BatchNo   "


        public void SaveGridDcSubConIn(DataTable tTable, string tDcId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                //if (dRow)
                tQuery = "INSERT INTO DcSubConIncomingSub (DcId,SlNo,ItemId,DNQty,QtyRecd,POBalQty,dateTrack,Remarks,BatchNo) VALUES " +
                          "(" + dRow["DcId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + "," + dRow["DNQty"] + "," + dRow["QtyRecd"] + "," + dRow["POBalQty"] + ",'" + dRow["UpdateTrack"] + "','" + dRow["Remarks"] + "','" + dRow["BatchNo"] + "')";


                //QtyUp,RejQty,RewQty,RejRowRem (columns)," + dRow["RejQty"] + "," + dRow["RewQty"] + ",'" + dRow["RejRowRem"] + "'
                General.Execute_Query(tQuery);
                //WoNo,= '" + dRow["WoNo"] + "'


            }
        }



        public long Add_New_Rec_StoreAdd(DateTime tInvDate, string tSupp)
        {
            clsDCSubConIn objDCIncoming = new clsDCSubConIn();
            long REC_NO;
            string tQuery = "";
            DataTable Table = General.Get_DBRec_Details("select * from StoreAdd");
            REC_NO = objDCIncoming.Add_Rec_To_Tabl_AutoCITS();
            tQuery = "INSERT INTO StoreAdd (Id,Addno,Adddate,TS,PrepBy) VALUES (" + REC_NO + "," + REC_NO + "," + tInvDate.ToString("yyyy/MM/dd hh:mm:ss") + "," + 3 + ",'" + tSupp + "')";
            General.Execute_Query(tQuery);
            return REC_NO;
        }
//        Private Function add_New_rec_StoreAdd() As Long
//    Dim REC_NO As Long
//    Dim tRec As ADODB.Recordset
//    Set tRec = New ADODB.Recordset
//    With tRec
//          REC_NO = add_rec_to_Tabl_AutoCITS
//          .Open "select * from StoreAdd", clsobj.dbconnection, adOpenDynamic, adLockOptimistic
//          .AddNew
//          'IT IS ASSUMED THAT THE DAY WHEN THEY ENTER THE DcSubConIncoming BILL IS ASSUMED AS STOCK INPUT DATE
//          .Fields("Id") = REC_NO
//          .Fields("DOA") = Now     'dtpInvDate.Value
//          .Fields("TS") = 3  'for DC subconIn- code for Storeissue
//          .Fields("CostCntrId") = clsobj.Retrieve_Id("select id from costcenter where costcntr='" & lblCostCntr.Caption & "'")
//           .Fields("StoreId") = cmbStore.ItemData(cmbStore.ListIndex)
//          .Fields("PrepBy") = cmbSupp.Text
//          .Fields("RemAny") = " "
//          .Fields("AddNo") = Trim(txtDCNo.Text)
//          .Update
//    End With
//    tRec.Close
//    Set tRec = Nothing
//    add_New_rec_StoreAdd = REC_NO
//End Function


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
            tResult = General.Chk_Rec_Exist("Select Count(*) from DcSubConIncoming where CompanyId = " + Variabl.gCompanyId + "");
            return tResult;
        }

        public clsVDCSubConIn GetDCSubConIn(string tDcId)
        {
            clsVDCSubConIn objVDCSubConIn = new clsVDCSubConIn();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from DcSubConIncoming where DcId = " + tDcId + " ");

            if (table.Rows.Count > 0)
            {
                objVDCSubConIn.DcId = Convert.ToInt32(table.Rows[0]["DcId"].ToString());
                objVDCSubConIn.VendId = Convert.ToInt32(table.Rows[0]["VendId"].ToString());
                objVDCSubConIn.DCNo = table.Rows[0]["DCNo"].ToString();
                objVDCSubConIn.DCDate = Convert.ToDateTime(table.Rows[0]["DCDate"].ToString());
                objVDCSubConIn.PONo = table.Rows[0]["PoNo"].ToString();
                objVDCSubConIn.PODate = Convert.ToDateTime(table.Rows[0]["PoDate"].ToString());
                objVDCSubConIn.RefDcNo = table.Rows[0]["RefDcNo"].ToString();
                objVDCSubConIn.RefDcDate = Convert.ToDateTime(table.Rows[0]["RefDcDate"].ToString());
                objVDCSubConIn.Transport = table.Rows[0]["Transport"].ToString();
                objVDCSubConIn.Vehicleno = table.Rows[0]["VehicleNo"].ToString();
                objVDCSubConIn.Transfrom = table.Rows[0]["TransFrom"].ToString();
                objVDCSubConIn.TransTo = table.Rows[0]["TransTo"].ToString();
                objVDCSubConIn.Rem = table.Rows[0]["DcRem"].ToString();
                objVDCSubConIn.DCSigned = Convert.ToBoolean(table.Rows[0]["DcSign"].ToString());
                if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
                {
                    objVDCSubConIn.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                    objVDCSubConIn.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
                }
                if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
                {
                    objVDCSubConIn.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                    objVDCSubConIn.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
                }
                objVDCSubConIn.CompanyId = Variabl.gCompanyId;
            }
            return objVDCSubConIn;
        }

        public DataTable GetGridDCSubConIn(string tDcId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from DcSubConIncomingSub where DcId = " + tDcId + " order by SlNo");
            return table;
        }

        public DataTable LoadDrwCodeDescriptionDetls(string tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }

        public bool DeleteDcSubConIn(int tDcId)
        {
            string tQuery = "";
            tQuery = "delete from DcSubConIncoming where DcId = " + tDcId + "";
            return (General.Execute_Query(tQuery));
        }




        public void Delete_Details_DcId_from_DB(bool redStock, int tDcId)
        {
            if (redStock == true)
                Delete_StoreAdd_Rec(tDcId);
            General.Insert_Update_Delete("Delete from DcSubConIncomingSub where DcId=" + tDcId + "");
        }

        private void Delete_StoreAdd_Rec(int tDcId)
        {
            long TmpStoreAddId = 0;
            TmpStoreAddId = General.Retrieve_Id("select TmpStoreAddId from DcSubConIncoming where dcid=" + tDcId);
            if (TmpStoreAddId != 0)
            {
                General.Insert_Update_Delete("Delete from StoreAddSub where Id=" + TmpStoreAddId);
                General.Insert_Update_Delete("Delete from StoreAdd where Id=" + TmpStoreAddId);
            }
        }





        public void Add_Row_to_POTrack_Tb1(int tDcId, int tPoId, int SlNo, int tItemId, double QtyReduced)
        {
            string tQuery = "";
            tQuery = "Insert Into subconpotrack DcId,POId,SlNo,ItemId,QtyReduced values (" + tDcId + "," + tPoId + "," + SlNo + "," + tItemId + "," + QtyReduced + ")";
            General.Execute_Query(tQuery);
        }


















    }
}
