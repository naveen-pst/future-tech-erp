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
    class clsDC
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
                General.Load_Combo(cmbPONo, "select * from MfgPO where poid in(select poid from mfgposub where itmcancl=false and QtyToSend<>0)and CustId=" + CustId + " and POTally=false and cancl=false");
            }
        }

        public void IsPoAvail(Control C, int POId, int CustId)
        {
            foreach (Control c in C.Controls)
            {
                if (c is Button)
                {
                    if (c.Name == "btnAdd" && c.Enabled == true)

                        if (General.Chk_Rec_Exist("Select Count(*) from MfgPo where potally=false and custid=" + CustId + " and POId=" + POId + "") == false)
                            tIsPoAvail = false;
                        else
                            tIsPoAvail = true;

                    else if (c.Name == "btnEdit" && c.Enabled == true)

                        if (General.Chk_Rec_Exist("Select Count(*) from MfgPo where  custid=" + CustId + " and POId=" + POId + "") == false)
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

        public void Update_Dele_With_MfgPO(string tDcInvId)
        {
            int poIDD;
            if (General.Chk_Rec_Exist("select Count(*) from MfgPO where PONo=(select pono from DcInv where DcInvId=" + tDcInvId + ") and CustID=(select custid from dcinv where dcinvid=" + tDcInvId + ")") == true)
            {
                poIDD = General.Retrieve_Id("select POId from MfgPO where PONo=(select pono from DcInv where DcInvId=" + tDcInvId + ") and CustID=(select custid from dcinv where dcinvid=" + tDcInvId + ")");
                DataTable tbl = General.Get_DBRec_Details("select ItemId,Qty from dcInvSub where dcinvId =" + tDcInvId);
                if (tbl.Rows.Count != 0)
                {
                    for (int i = 0; i < tbl.Rows.Count; i++)
                    {
                        General.Insert_Update_Delete("update MfgPOSub set qtytosend = qtytosend + " + tbl.Rows[i]["Qty"].ToString() + " where ItemId=" + tbl.Rows[i]["ItemId"].ToString() + " and POId = " + poIDD);
                    }
                }
                ////'to set the POtally=false whether is false or true already
                General.Insert_Update_Delete("Update MfgPO set POtally=false where POId=" + poIDD);
            }
        }

        public long add_New_rec_StoreIss(DateTime tInvDate, string tCust)
        {
            clsDC objDC = new clsDC();
            long REC_NO;
            string tQuery = "";
            DataTable Table = General.Get_DBRec_Details("select * from StoreIss");
            REC_NO = objDC.add_rec_to_Tabl_AutoCITI();
            tQuery = "INSERT INTO [StoreIss] ([Id],[DOI],[TI],[ToWhom]) VALUES (" + REC_NO + "," + tInvDate.ToShortDateString() + "," + 2 + ",'" + tCust + "')";
            General.Execute_Query(tQuery);
            return REC_NO;
        }        

        public int add_rec_to_Tabl_AutoCITI()
        {
            int MaxNo;
            string tQuery = "";
            tQuery = "INSERT INTO [AutoCITI] ([TopicTI]) VALUES (" + 2 + ")";
            General.Execute_Query(tQuery);
            MaxNo = General.Retrieve_Id("select Max(CurrNo) from AutoCITI where TopicTI=2");
            return MaxNo;
        }

        public void Update_Stock_StoreIssueSub(DataTable tTable, string tDcInvId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO [StoreIssSub] ([Id],[SlNo],[ItemId],[CatC],[IssQty],[Rate]) VALUES " +
                          "(" + dRow["Id"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + "," + dRow["catC"] + "," + dRow["IssQty"] + "," + 0 + ")";

                General.Execute_Query(tQuery);
            }
        }


        public bool SaveDC(clsVDC objVDC, int NoOfItems, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "INSERT INTO [DcInv] ([DcInvId],[DcNo],[DcDate],[CustId],[PONo],[PODate],[eSugamNo],[eSugamDt],[Transport],[Vehicleno],[Transfrom]" +
                        ",[TransTo],[DcRem],[DcSign],[CompanyId],[NoOfItems]) VALUES " +
                        "(" + objVDC.DcInvId + ",'" + objVDC.DCNo + "','" + objVDC.DCDate.ToShortDateString() + "'," + objVDC.CustomerId + ",'" + objVDC.PONo + "','" + objVDC.PODate.ToShortDateString() + "','" + objVDC.eSugam + "','" + objVDC.eSugamDate.ToShortDateString() + "','" + objVDC.Transport + "','" + objVDC.Vehicleno + "','" + objVDC.Transfrom + "'" +
                        ",'" + objVDC.TransTo + "','" + objVDC.Rem + "'," + objVDC.DCSigned + "," + objVDC.CompanyId + "," + NoOfItems + ")";
            }
            else
            {
                tQuery = "UPDATE [DcInv] set [DcInvId]=" + objVDC.DcInvId + ",[DcNo]='" + objVDC.DCNo + "',[DcDate]='" + objVDC.DCDate.ToShortDateString() + "',[CustId]=" + objVDC.CustomerId + ",[PONo]='" + objVDC.PONo + "',[PODate]='" + objVDC.PODate.ToShortDateString() + "',[eSugamNo]='" + objVDC.eSugam + "',[eSugamDt]='" + objVDC.eSugamDate.ToShortDateString() + "',[Transport]='" + objVDC.Transport + "',[Vehicleno]='" + objVDC.Vehicleno + "',[Transfrom]='" + objVDC.Transfrom + "'" +
                    ",[TransTo]='" + objVDC.TransTo + "',[DcRem]='" + objVDC.Rem + "',[DcSign]=" + objVDC.DCSigned + ",[CompanyId]=" + objVDC.CompanyId + ",[NoOfItems]=" + NoOfItems + " WHERE [DcInvId] = " + objVDC.DcInvId + "";
            }
            return (General.Execute_Query(tQuery));
        }

        public void SaveGridDC(DataTable tTable, string tDcInvId)
        {
            string tQuery = "";
            //General.Insert_Update_Delete("delete from DcInvSub where DcInvId = " + tDcInvId + "");
            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO [DcInvSub] ([DcInvId],[SlNo],[ItemId],[ProductId],[UOM],[Qty],[GrossWt],[QtyPkt],[DcRowRem],[RejQty],[RewQty],[RejRowRem]) VALUES " +
                          "(" + dRow["DcInvId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + "," + dRow["ProductId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," + dRow["GrossWt"] + ",'" + dRow["QtyPkt"] + "','" + dRow["DcRowRem"] + "'," + dRow["RejQty"] + "," + dRow["RewQty"] + ",'" + dRow["RejRowRem"] + "')";

                General.Execute_Query(tQuery);
                //General.Insert_Update_Delete("update QuoteSub set QuoteTally=True  where  ItemId=" + dRow["ItemId"] + " And QuoteId =" + dRow["QuoteId"] + "");
            }
        }

        public bool CountDcInvoice()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select Count(*) from [DcInv] where CompanyId = " + Variabl.gCompanyId + "");
            return tResult;
        }

        public clsVDC GetDcInv(string tDcInvId)
        {
            clsVDC objVDC = new clsVDC();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from DcInv where DcInvId = " + tDcInvId + " ");

            if (table.Rows.Count > 0)
            {
                objVDC.DcInvId = Convert.ToInt32(table.Rows[0]["DcInvId"].ToString());
                objVDC.CustomerId = Convert.ToInt32(table.Rows[0]["CustId"].ToString());
                objVDC.DCNo = table.Rows[0]["DCNo"].ToString();
                objVDC.DCDate = Convert.ToDateTime(table.Rows[0]["DCDate"].ToString());
                objVDC.PONo = table.Rows[0]["PoNo"].ToString();
                objVDC.PODate = Convert.ToDateTime(table.Rows[0]["PoDate"].ToString());
                objVDC.eSugam = table.Rows[0]["eSugamNo"].ToString();
                objVDC.eSugamDate = Convert.ToDateTime(table.Rows[0]["eSugamDt"].ToString());
                objVDC.Transport = table.Rows[0]["Transport"].ToString();
                objVDC.Vehicleno = table.Rows[0]["VehicleNo"].ToString();
                objVDC.Transfrom = table.Rows[0]["TransFrom"].ToString();
                objVDC.TransTo = table.Rows[0]["TransTo"].ToString();
                objVDC.Rem = table.Rows[0]["DcRem"].ToString();
                objVDC.DCSigned = Convert.ToBoolean(table.Rows[0]["DcSign"].ToString());

                objVDC.CompanyId = Variabl.gCompanyId;
            }
            return objVDC;
        }

        public DataTable GetGridDC(string tDcInvId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from DcInvsub where DcInvId = " + tDcInvId + "");
            return table;
        }

        public DataTable LoadDrwCodeDescriptionDetls(string tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }

        public Boolean chk_for_modi_or_Del(int tDcInvId, string tDCNo, string tName)
        {
            if (tName == "Deletion")
            {
                if (General.Chk_Rec_Exist("SELECT Count(*) FROM DcInv WHERE DcInvId=" + tDcInvId + " AND invno <> '' AND invno is not null and invno <>'nil'") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC NO: " + tDCNo + ", since Invoice is made already with this DC!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    return false;
                }
            }
            if (General.Retrieve_Id("SELECT Sum(rejqty+rewqty) from dcinvsub WHERE DcInvId=" + tDcInvId) > 0)
            {
                MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC No: " + tDCNo + ", since Rejection and Rework Qty from Customer has been made!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                return false;
            }
            else if (General.Chk_Rec_Exist("SELECT count(*) FROM DcInv WHERE DcInvId=" + tDcInvId + " AND TotVal<>Balance") == true)
            {
                MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC No: " + tDCNo + ", since some Cash flow has been made in this regard!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                return false;
            }

            return true;
        }

        public bool DeleteDcInvoice(int tDcInvId)
        {
            string tQuery = "";            
            tQuery = "delete from [DcInv] where DcInvId = " + tDcInvId + "";
            return (General.Execute_Query(tQuery));
        }

        public DataTable GetGridDcInvoice(int tPOId, Button btnView)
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
