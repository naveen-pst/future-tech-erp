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
    class clsDCSubConOut
    {
        public bool tIsPoAvail;
        public void GetVendorDetails(ComboBox cmbVendor, ComboBox cmbPONo, DataGridViewComboBoxColumn ItemCode, bool tnew_flag)
        {
            int VendId;
            VendId = General.Retrieve_Id("Select VendId from Vendor where VendName='" + cmbVendor.Text.Replace("'", "''") + "'");

            General.Load_GridCombo(ItemCode, "select * from Item where itemid in (select ItemId from Itemsub where nameid =" + VendId + " and classId=1)and  Hide=false ");
            if (ItemCode.Items.Count == 0)
                General.Load_GridCombo(ItemCode, "select * from Item  where Hide=false order by ItemCode");

            if (tnew_flag == true)
            {
                General.Load_Combo(cmbPONo, "select POId,PONo from subconpo where poid in(select poid from Subconposub where itmcancl=false and QtyToSend<>0) and VendId=" + VendId + " and PoTallyS=false and cancl=false");
            }
        }

        public void IsPoAvail(Control C, int POId, int SuppId)
        {
            foreach (Control c in C.Controls)
            {
                if (c is Button)
                {
                    if (c.Name == "btnAdd" && c.Enabled == true)

                        if (General.Chk_Rec_Exist("Select * from subconpo where PoTallyS=false and VendId=" + SuppId + " and POId=" + POId + "") == false)
                            tIsPoAvail = false;
                        else
                            tIsPoAvail = true;

                    else if (c.Name == "btnEdit" && c.Enabled == true)

                        if (General.Chk_Rec_Exist("Select * from subconpo where  VendId=" + SuppId + " and POId=" + POId + "") == false)
                            tIsPoAvail = false;
                        else
                            tIsPoAvail = true;
                }
            }
        }

        public void Laod_GridDetails(Button btnAdd ,DataGridViewComboBoxColumn ItemCode, DataGridViewTextBoxColumn ItemName, DataGridViewTextBoxColumn UOM, int POId, int SuppId)
        {
            if (tIsPoAvail == true)
            {
                if (btnAdd.Enabled==true)
                    General.Load_GridCombo(ItemCode, "select * from Item WHERE  ItemId in (select ItemId from SubConPOsub where QtyToSend>0 and ItmCancl=false and  Poid=(select poid from SubConPO where VendId=" + SuppId + " and POid=" + POId + "))and Hide=false Order by ItemCode");
                else
                    General.Load_GridCombo(ItemCode, "select * from Item WHERE  ItemId in (select ItemId from SubConPOsub where ItmCancl=false and  Poid=(select poid from SubConPO where VendId=" + SuppId + " and POid=" + POId + "))and Hide=false Order by ItemCode");

                //General.Load_GridCombo1(ItemName, "select ProdName from ProductS Order by ProdName");
                //General.Load_GridCombo1(ItemName, "select ItemName from Item  where Hide=false order by ItemCode");
            }
            else
            {
                General.Load_GridCombo(ItemCode, "select * from Item where itemid in (select ItemId from Itemsub where nameid=" + SuppId + " and classId=1) and  Hide=false  Order by ItemCode");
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
                table = General.Get_DBRec_Details("select * from SubConPOsub where ItemId = " + tItemId + " and POId =" + tPOId + " and ItmCancl=false");
            }
            return table;
        }

        public clsVDCSubConOut Laod_GridDetails_ItemName_Change(int tItemId, int tSuppId, string tPONo, int tDcId, Button tbtnEdit)
        {
            decimal BalQtyToSend;
            clsVDCSubConOut objVDCSubConOut = new clsVDCSubConOut();
            BalQtyToSend = General.Retrieve_Decimal("select sum(QtyToSend) from subconposub where ItemId=" + tItemId + " and POId = (select POId from subconpo where VendId=" + tSuppId + " and pono='" + tPONo.Replace("'", "''") + "' and PoTallyS=false)");
            if (tIsPoAvail == true)
            {
                if (tItemId != 0)
                {
                    if (tbtnEdit.Enabled == true)
                        if (General.Chk_Rec_Exist("select *  from dcSubConOutgoingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcSubConOutgoing  where  PONO='" + tPONo.Replace("'", "''") + "'  and SuppId=" + tSuppId + " and Dcid=" + tDcId + ")") == true)
                            objVDCSubConOut.POBalQty = BalQtyToSend + General.Retrieve_Decimal("select Qty from dcSubConOutgoingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from dcSubConOutgoing  where  PONO='" + tPONo.Replace("'", "''") + "'  and SuppId=" + tSuppId + " and Dcid=" + tDcId + ")");
                        //chng_cell_color 12, vbRed, True, 3
                        else
                            objVDCSubConOut.POBalQty = BalQtyToSend;
                    //chng_cell_color 12, &H0, False, 3
                    else
                        objVDCSubConOut.POBalQty = BalQtyToSend;
                    //chng_cell_color 12, &H0, False, 3
                }
                else
                {
                    objVDCSubConOut.POBalQty = 0;
                    //objVDcInvoice.CellColour = System.Drawing.Color.White;
                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor = System.Drawing.Color.White.Name;
                    //chng_cell_color 12, &H0, False, 3
                }
            }
            return objVDCSubConOut;
        }

        public DataTable LoadDrwCodeDescriptionDetls(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit,CompRefNo from Item where ItemId=" + tItemId + "");
            return table;
        }

        public void update_dele_with_SubconPO(string tDcId)
        {
            int poIDD;
            if (General.Chk_Rec_Exist("select * from SubConPO where POId=(select POId from DCSubConOutgoing where DcId=" + tDcId + ") and VendId=(select VendId from DCSubConOutgoing where DcId=" + tDcId + ")") == true)
            {
                poIDD = General.Retrieve_Id("select POId from SubConPO where POId=(select POId from DCSubConOutgoing where DcId=" + tDcId + ") and VendId=(select VendId from DCSubConOutgoing where DcId=" + tDcId + ")");
                DataTable tbl = General.Get_DBRec_Details("select ItemId,Qty from DcSubConOutgoingSub where DcId =" + tDcId);
                if (tbl.Rows.Count != 0)
                {
                    for (int i = 0; i < tbl.Rows.Count; i++)
                    {
                        General.Insert_Update_Delete("update SubConPOSub set QtyToSend = QtyToSend + " + tbl.Rows[i]["Qty"].ToString() + " where ItemId=" + tbl.Rows[i]["ItemId"].ToString() + " and POId = " + poIDD);
                    }
                }
                ////'to set the POtally=false whether is false or true already
                General.Insert_Update_Delete("Update subConPO set POtallyS=false where POId=" + poIDD);
            }
        }

        public bool SaveDCSubConOut(clsVDCSubConOut objVDCSubConOut, int NoOfItems, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "INSERT INTO DcSubConOutgoing (DcId,DcNo,DcDate,DueDateT,VendId,POId,PODate,Transport,Vehicleno,Transfrom" +
                        ",TransTo,DcRem,eSugamNo,eSugamDt,DcTally,CompanyId,NoOfItems,CreatedBy,CreatedOn) VALUES " +
                        "(" + objVDCSubConOut.DcId + ",'" + objVDCSubConOut.DCNo + "','" + objVDCSubConOut.DCDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVDCSubConOut.DueDateT.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVDCSubConOut.VendId + ",'" + objVDCSubConOut.PONo + "','" + objVDCSubConOut.PODate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVDCSubConOut.Transport + "','" + objVDCSubConOut.Vehicleno + "','" + objVDCSubConOut.Transfrom + "'" +
                        ",'" + objVDCSubConOut.TransTo + "','" + objVDCSubConOut.Rem + "','" + objVDCSubConOut.eSugamNo + "','" + objVDCSubConOut.eSugamDt.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVDCSubConOut.DcTally + "," + objVDCSubConOut.CompanyId + "," + NoOfItems + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "')";
            }
            //{
            //    tQuery = "INSERT INTO DcSubConOutgoing (DcId,DcNo,DcDate,DueDateT,VendId,PONo,PODate,Transport,Vehicleno,Transfrom" +
            //            ",TransTo,DcRem,eSugamNo,eSugamDt,DcTally,CompanyId,NoOfItems,CreatedBy,CreatedOn) VALUES " +
            //            "(" + objVDCSubConOut.DcId + ",'" + objVDCSubConOut.DCNo + "','" + objVDCSubConOut.DCDate.ToShortDateString() + "','" + objVDCSubConOut.DueDateT.ToShortDateString() + "'," + objVDCSubConOut.VendId + ",'" + objVDCSubConOut.PONo + "','" + objVDCSubConOut.PODate.ToShortDateString() + "','" + objVDCSubConOut.Transport + "','" + objVDCSubConOut.Vehicleno + "','" + objVDCSubConOut.Transfrom + "'" +
            //            ",'" + objVDCSubConOut.TransTo + "','" + objVDCSubConOut.Rem + "','" + objVDCSubConOut.eSugamNo + "','" + objVDCSubConOut.eSugamDt.ToShortDateString() + "'," + objVDCSubConOut.DcTally + "," + objVDCSubConOut.CompanyId + "," + NoOfItems + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "')";
            //}
            else
            {
                tQuery = "UPDATE DcSubConOutgoing set DcId=" + objVDCSubConOut.DcId + ",DcNo='" + objVDCSubConOut.DCNo + "',DcDate='" + objVDCSubConOut.DCDate.ToString("yyyy/MM/dd hh:mm:ss") + "',DueDateT='" + objVDCSubConOut.DueDateT.ToString("yyyy/MM/dd hh:mm:ss") + "',VendId=" + objVDCSubConOut.VendId + ",POId='" + objVDCSubConOut.PONo + "',PODate='" + objVDCSubConOut.PODate.ToString("yyyy/MM/dd hh:mm:ss") + "',Transport='" + objVDCSubConOut.Transport + "',Vehicleno='" + objVDCSubConOut.Vehicleno + "',Transfrom='" + objVDCSubConOut.Transfrom + "'" +
                    ",TransTo='" + objVDCSubConOut.TransTo + "',DcRem='" + objVDCSubConOut.Rem + "',eSugamNo='" + objVDCSubConOut.eSugamNo + "',eSugamDt='" + objVDCSubConOut.eSugamDt.ToString("yyyy/MM/dd hh:mm:ss") + "',CompanyId=" + objVDCSubConOut.CompanyId + ",NoOfItems=" + NoOfItems + ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn='" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' WHERE DcId = " + objVDCSubConOut.DcId + "";
            }
            return (General.Execute_Query(tQuery));
        }


        public long add_New_rec_StoreIss(DateTime tInvDate, string tSupp)
        {
            clsDCOutgoing objDCOutgoing = new clsDCOutgoing();
            long REC_NO;
            string tQuery = "";
            DataTable Table = General.Get_DBRec_Details("select * from StoreIss");
            REC_NO = objDCOutgoing.add_rec_to_Tabl_AutoCITI();
            tQuery = "INSERT INTO StoreIss (Id,DOI,TI,ToWhom) VALUES (" + REC_NO + "," + tInvDate.ToShortDateString() + "," + 3 + ",'" + tSupp + "')";
            General.Execute_Query(tQuery);
            return REC_NO;
        }

        public int add_rec_to_Tabl_AutoCITI()
        {
            int MaxNo;
            string tQuery = "";
            tQuery = "INSERT INTO AutoCITI (TopicTI) VALUES (" + 3 + ")";
            General.Execute_Query(tQuery);
            MaxNo = General.Retrieve_Id("select Max(CurrNo) from AutoCITI where TopicTI=3");
            return MaxNo;
        }

        public void Update_Stock_StoreIssueSub(DataTable tTable, string tDcId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO StoreIssSub (Id,SlNo,ItemId,CatC,IssQty,Rate) VALUES " +
                          "(" + dRow["Id"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + "," + dRow["catC"] + "," + dRow["IssQty"] + "," + dRow["Rate"] + ")";

                General.Execute_Query(tQuery);
            }
        }

        public void SaveGridDCSubConOut(DataTable tTable, string tDcInvId, string tPONo, Int32 tSuppId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {

                tQuery = "INSERT INTO DcSubConOutgoingSub (DcId,SlNo,ItemId,POId,ProductId,Qty,BalQty,POBalQty,Rate,SGST,CGST,IGST,Amount,QtyOut,DueDate,Remarks,ProcID,SProcessid,RouteCardNo) VALUES " +
                          "(" + dRow["DcId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + "," + dRow["POId"] + "," + dRow["ProductId"] + "," + dRow["Qty"] + "," + dRow["Qty"] + "," + dRow["POBalQty"] + "," + dRow["Rate"] + "," + dRow["SGST"] + "," + dRow["CGST"] + "," + dRow["IGST"] +
                          "," + dRow["Amount"] + "," + dRow["Qty"] + ",'" + (Convert.ToDateTime(dRow["DueDate"])).ToString("yyyy/MM/dd hh:mm:ss") + "','" + dRow["Remarks"] + "'," + dRow["ProcID"] + "," + dRow["SProcessid"] + ",'" + dRow["RouteCardNo"] + "')";

                General.Execute_Query(tQuery);

                if (tIsPoAvail == true)
                {
                    DataTable Table = General.Get_DBRec_Details("select QtyToSend from SubConPOSub where ItemId=" + dRow["ItemId"] + " and QtyToSend>0  and POId in (select POId from SubConPO where PONo='" + tPONo.Replace("'", "''") + "' and VendId=" + tSuppId + " ) order by POId");
                    if (Table.Rows.Count != 0)
                    {
                        decimal tQtyToSend;
                        tQtyToSend = Convert.ToInt16(Table.Rows[0]["QtyToSend"]) - Convert.ToInt16(dRow["Qty"]);
                        General.Insert_Update_Delete("update SubConPOSub set QtyToSend = " + tQtyToSend + " where ItemId=" + dRow["ItemId"] + " And QtyToSend>0  and POId in (select POId from SubConPO where PONo='" + tPONo.Replace("'", "''") + "' and VendId=" + tSuppId + " ) ");
                    }
                }               

            }
        }

        public void ModifyGridDC(DataTable tTable, string tDcInvId, string tPONo, Int32 tSuppId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                DataTable tmpTable = General.Get_DBRec_Details("select * from DcSubConOutgoingSub where dcid=" + tDcInvId + " and slno=" + dRow["SlNo"]);
                if (tmpTable.Rows.Count != 0)
                {
                    decimal tBalQty;
                    tBalQty = Convert.ToInt16(dRow["Qty"]) - (Convert.ToInt16(tmpTable.Rows[0]["Qty"]) - Convert.ToInt16(tmpTable.Rows[0]["BalQty"]));

                    if (tIsPoAvail == true)
                    {
                        General.Insert_Update_Delete("update LabPOsub set QtyToReci = QtyToReci- " + dRow["Qty"] + " where ItemId=" + tmpTable.Rows[0]["ItemId"] + " And POId = (select POId from LabPO where PONo='" + tPONo.Replace("'", "''") + "' and SuppId=" + tSuppId + " ) ");
                    }

                    tQuery = "UPDATE DcSubConOutgoingSub set  Qty=" + dRow["Qty"] + ",QtyOut=" + tBalQty + ",Rate=" + dRow["Rate"] + ",DcRowRem='" + dRow["DcRowRem"] + "',JobOrder='" + dRow["JobOrder"] + "' where dcid=" + tDcInvId + " and slno=" + dRow["SlNo"] + "";

                    General.Execute_Query(tQuery);
                }
                else
                {
                    tQuery = "INSERT INTO DcSubConOutgoingSub (DcId,SlNo,ItemId,ProductId,Qty,QtyOut,Rate,DcRowRem) VALUES " +
                          "(" + dRow["DcId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + "," + dRow["ProductId"] + "," + dRow["Qty"] + "," + dRow["Qty"] + "," + dRow["Rate"] + ",'" + dRow["DcRowRem"] + "')";

                    General.Execute_Query(tQuery);

                    if (tIsPoAvail == true)
                    {
                        DataTable Table = General.Get_DBRec_Details("select QtyToSend from SubConPOSub where ItemId=" + dRow["ItemId"] + " and QtyToSend>0  and POId = (select POId from SubConPO where PONo='" + tPONo.Replace("'", "''") + "' and VendId=" + tSuppId + " ) order by POId");
                        if (Table.Rows.Count != 0)
                        {
                            decimal tQtyToSend;
                            tQtyToSend = Convert.ToInt16(Table.Rows[0]["QtyToSend"]) - Convert.ToInt16(dRow["Qty"]);
                            General.Insert_Update_Delete("update SubConPOSub set QtyToSend = " + tQtyToSend + " where ItemId=" + dRow["ItemId"] + " And QtyToSend>0  and POId = (select POId from SubConPO where PONo='" + tPONo.Replace("'", "''") + "' and VendId=" + tSuppId + " ) ");
                        }
                    }         
                }
            }
        }

        public bool CountDcInvoice()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select * from DCSubConOutgoing where CompanyId = " + Variabl.gCompanyId + "");

            return tResult;
        }

        public clsVDCSubConOut GetDcIncoming(string tDcId)
        {
            clsVDCSubConOut objVDCSubConOut = new clsVDCSubConOut();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from DcSubConOutgoing where DcId = " + tDcId + " ");

            if (table.Rows.Count > 0)
            {
                objVDCSubConOut.DcId = Convert.ToInt32(table.Rows[0]["DcId"].ToString());
                objVDCSubConOut.VendId = Convert.ToInt32(table.Rows[0]["VendId"].ToString());
                objVDCSubConOut.DCNo = table.Rows[0]["DCNo"].ToString();
                objVDCSubConOut.DCDate = Convert.ToDateTime(table.Rows[0]["DCDate"].ToString());
                objVDCSubConOut.PONo = table.Rows[0]["POId"].ToString();
                objVDCSubConOut.PODate = Convert.ToDateTime(table.Rows[0]["PoDate"].ToString());
                objVDCSubConOut.DueDateT = Convert.ToDateTime(table.Rows[0]["DueDateT"].ToString());
                objVDCSubConOut.Transport = table.Rows[0]["Transport"].ToString();
                objVDCSubConOut.Vehicleno = table.Rows[0]["VehicleNo"].ToString();
                objVDCSubConOut.Transfrom = table.Rows[0]["TransFrom"].ToString();
                objVDCSubConOut.TransTo = table.Rows[0]["TransTo"].ToString();
                objVDCSubConOut.Rem = table.Rows[0]["DcRem"].ToString();
                objVDCSubConOut.eSugamNo = table.Rows[0]["eSugamNo"].ToString();
                objVDCSubConOut.eSugamDt = Convert.ToDateTime(table.Rows[0]["eSugamDt"].ToString());
                if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
                {
                    objVDCSubConOut.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                    objVDCSubConOut.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
                }
                if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
                {
                    objVDCSubConOut.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                    objVDCSubConOut.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
                }


                objVDCSubConOut.CompanyId = Variabl.gCompanyId;
            }
            return objVDCSubConOut;
        }

        public DataTable GetGridDCSubConOut(string tDcId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from DcSubConOutgoingSub where DcId = " + tDcId + "");
            return table;
        }

        public Boolean chk_for_modi_or_Del(int tDcId, string tDCNo)
        {
            //sunil changed the balqty to qtyout on requirement bases ..date 22/11/2021
            if (General.Chk_Rec_Exist("SELECT * FROM DcSubConOutgoingSub WHERE DcId=" + Convert.ToInt32(tDcId) + " AND QtyOut<>Qty ") == true)
            //if (General.Chk_Rec_Exist("SELECT * FROM DcSubConOutgoingSub WHERE DcId=" + Convert.ToInt32(tDcId) + " AND BalQty<>Qty ") == true)
            {
                MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC No: " + tDCNo + ",  since some Finished Items has been returned back to the customer  !!!!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                return false;
            }
            //else if (General.Chk_Rec_Exist("SELECT Count(*) FROM StoreAddSub WHERE  BalQty <> Qty AND id=(select StoreAddId from DcIncoming where dcid=" + Convert.ToInt32(tDcId) + ")") == true)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC No: " + tDCNo + ", since some Cash flow has been made in this regard!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            //    return false;
            //}

            return true;
        }

        public bool DeleteDcSubConInv(int tDcId)
        {
            string tQuery = "";
            tQuery = "delete from DcSubConOutgoing where DcId = " + tDcId + "";
            return (General.Execute_Query(tQuery));
        }
        


    }
}
