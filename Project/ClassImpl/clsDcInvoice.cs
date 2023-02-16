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
    class clsDcInvoice
    {
        public bool tIsPoAvail;
        public clsVDcInvoice GetCustomerDetails(string CustName, ComboBox cmbPONo, DataGridViewComboBoxColumn ItemCode, bool tnew_flag)
        {
            int CustId;
            CustId = General.Retrieve_Id("Select CustId from customer where CustName='" + CustName.Replace("'", "''") + "'");

            General.Load_GridCombo(ItemCode, "select * from Item where itemid in (select ItemId from Itemsub where nameid =" + CustId + " and classId=1)and  Hide=false ");
            if (ItemCode.Items.Count == 0)
                General.Load_GridCombo(ItemCode, "select * from Item  where Hide=false order by ItemCode");

            if (tnew_flag == true)
            {
                General.Load_Combo(cmbPONo, "select * from MfgPO where poid in(select poid from mfgposub where itmcancl=false and QtyToSend<>0) and CustId=" + CustId + " and ProfInvNo is not null and POTally=false and cancl=false");
            }

            clsVDcInvoice objVDcInvoice = new clsVDcInvoice();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("Select * from DcInv Where DcInvId = (Select Max(DcInvId) from DcInv Where InvNo is not Null and InvNo<>'Nil' and CustId=" + CustId + ")");
            if (table.Rows.Count > 0)
            {
                objVDcInvoice.PFAmt = Convert.ToDecimal(table.Rows[0]["PackForwdRS"].ToString());
                if (objVDcInvoice.PFAmt > 0)
                    objVDcInvoice.PFPerc = 0;
                objVDcInvoice.PFPerc = Convert.ToDecimal(table.Rows[0]["PackForwdPer"].ToString());
                if (objVDcInvoice.PFPerc > 0)
                    objVDcInvoice.PFAmt = 0;
                objVDcInvoice.Excise = Convert.ToDecimal(table.Rows[0]["Excise"].ToString());
                objVDcInvoice.CessED = Convert.ToDecimal(table.Rows[0]["cessOnED"].ToString());
                objVDcInvoice.HighCessED = Convert.ToDecimal(table.Rows[0]["HighCessOnED"].ToString());
                objVDcInvoice.VATPerc = Convert.ToDecimal(table.Rows[0]["VAT"].ToString());

                objVDcInvoice.SGST = Convert.ToDecimal(table.Rows[0]["SGST"].ToString());
                objVDcInvoice.CGST = Convert.ToDecimal(table.Rows[0]["CGST"].ToString());
                objVDcInvoice.IGST = Convert.ToDecimal(table.Rows[0]["IGST"].ToString());
                objVDcInvoice.SGSTValues = Convert.ToDecimal(table.Rows[0]["SGSTValues"].ToString());
                objVDcInvoice.IGSTValues = Convert.ToDecimal(table.Rows[0]["CGSTValues"].ToString());
                objVDcInvoice.IGSTValues = Convert.ToDecimal(table.Rows[0]["IGSTValues"].ToString());
                
                objVDcInvoice.CSTPerc = Convert.ToDecimal(table.Rows[0]["CST"].ToString());
                objVDcInvoice.InvRem = table.Rows[0]["InvRem"].ToString();
                objVDcInvoice.TransChrgs = Convert.ToDecimal(table.Rows[0]["TransCharge"].ToString());
                if (General.Chk_Rec_Exist("Select Count(*) from DCInv Where IsFormC=True and CustId=" + CustId) == true)
                    objVDcInvoice.CST = Convert.ToBoolean(table.Rows[0]["IsFormC"]);
            }

            return objVDcInvoice;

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

        public clsVDcInvoice Laod_GridDetails_ItemName_Change(int tItemId,string tSize,string tColour, int tCustId, Int32 tPOId, int tDcInvId, bool tredStock, Button tbtnEdit)
        {
            decimal BalQtyToSend;
            clsVDcInvoice objVDcInvoice = new clsVDcInvoice();
            
            if (tIsPoAvail == true)
            {
                if (tItemId != 0)
                {
                    //BalQtyToSend = General.Retrieve_Decimal("select sum(QtyToSend) from [MfgPOsub] where ItemId=" + tItemId + " And Size='" + tSize + "' And Colour='" + tColour + "' and POId = (select POId from MfgPO where CustId=" + tCustId + " and PoId=" + tPOId + " and POTally=false)");
                    BalQtyToSend = General.Retrieve_Decimal("select sum(QtyToSend) from [MfgPOsub] where [ItemId]=" + tItemId + " And [Size]='" + tSize.Replace("'", "''") + "' And [Colour]='" + tColour.Replace("'", "''") + "' and [POId] =" + tPOId + " ");
                    if (tPOId != 0)
                    {
                        objVDcInvoice.Rate = General.Retrieve_Decimal("select Rate from MfgPOSub where POId =(select POId from MfgPO where CustId=" + tCustId + " and PoId=" + tPOId + ") and ItemId=" + tItemId + " ");
                        objVDcInvoice.Discount = General.Retrieve_Decimal("select Discount from MfgPOSub where POId =(select POId from MfgPO where CustId=" + tCustId + " and PoId=" + tPOId + ") and ItemId=" + tItemId + " ");
                    }
                    if (objVDcInvoice.Rate == 0)
                        objVDcInvoice.Rate = General.Retrieve_Decimal("select Rate from ItemSub where ItemId=" + tItemId + " and NameId=" + tCustId + "");

                    if (objVDcInvoice.Rate == 0)
                    {
                        objVDcInvoice.Rate = General.Retrieve_Decimal("select Rate from DcInvSub where ItemId=" + tItemId + "and DcInvId=(select max(DcInvId) from DCINVSUB where rate<>0 and ItemId=" + tItemId + ")");
                        objVDcInvoice.Discount = General.Retrieve_Decimal("select Discount from DcInvSub where ItemId=" + tItemId + "and DcInvId=(select max(DcInvId) from DCINVSUB where rate<>0 and ItemId=" + tItemId + ")");
                    }

                    if (tbtnEdit.Enabled == true)
                        if (General.Chk_Rec_Exist("select Count(*)  from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  PoId=" + tPOId + "  and custId=" + tCustId + " and DcInvid=" + tDcInvId + ")") == true)
                            objVDcInvoice.POBalQty = BalQtyToSend + General.Retrieve_Decimal("select Qty from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  PoId=" + tPOId + "  and CustId=" + tCustId + " and DcInvid=" + tDcInvId + ")");
                        //chng_cell_color 12, vbRed, True, 3
                        else
                            objVDcInvoice.POBalQty = BalQtyToSend;
                    //chng_cell_color 12, &H0, False, 3
                    else
                        objVDcInvoice.POBalQty = BalQtyToSend;
                    //chng_cell_color 12, &H0, False, 3
                }
                else
                {
                    objVDcInvoice.POBalQty = 0;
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
                            objVDcInvoice.StkQty = General.Retrieve_Decimal("select sum(balqty) from StoreAddSub where ItemId=" + tItemId) + General.Retrieve_Decimal("select Qty from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where CustId=" + tCustId + " and DcInvid=" + tDcInvId + ")");
                        //chng_cell_color 11, vbRed, True, 3
                        else
                            objVDcInvoice.StkQty = General.Retrieve_Decimal("select sum(balqty) from StoreAddSub where ItemId=" + tItemId);
                    //chng_cell_color 11, &H0, False, 3
                    else
                        objVDcInvoice.StkQty = General.Retrieve_Decimal("select sum(BalQty) from StoreAddSub where ItemId=" + tItemId);
                    //chng_cell_color 11, &H0, False, 3
                }
                else
                {
                    objVDcInvoice.StkQty = 0;
                    //chng_cell_color 11, &H0, False, 3
                }
            }
            return objVDcInvoice;
        }


        public DataTable LoadDrwCodeDescriptionDetls(string tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }

        public bool SaveDCInvoice(clsVDcInvoice objVDcInvoice, int NoOfItems,Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {

                //tQuery = "INSERT INTO [DcInv] ([DcInvId],[InvNo],[InvDate],[CustId],[CustIdTemp],[PONo],[PODate],[eSugamNo],[eSugamDt],[CT3NO],[Transport],[Vehicleno],[Transfrom]" +
                //        ",[TransTo],[PayTerm],[PLANo],[InvRem],[DcInv],[DiscountPer],[DiscountRs],[PackForwdPer],[PackForwdRS],[Excise],[cessOnED],[HighCessOnED],[VAT],[CST],[ServiceTax],[TaxAtSource],[TransCharge],[AnyOtherChrg],[TotVal],[Balance],[IsFormH],[IsFormC],[CompanyId],[NoOfItems]) VALUES " +
                //        "(" + objVDcInvoice.DcInvId + ",'" + objVDcInvoice.InvNo + "','" + objVDcInvoice.InvDate.ToShortDateString() + "'," + objVDcInvoice.CustomerId + "," + objVDcInvoice.Consignee + ",'" + objVDcInvoice.PONo + "','" + objVDcInvoice.PODate.ToShortDateString() + "','" + objVDcInvoice.eSugam + "','" + objVDcInvoice.eSugamDate.ToShortDateString() + "','" + objVDcInvoice.ct3 + "','" + objVDcInvoice.Transport + "','" + objVDcInvoice.Vehicleno + "','" + objVDcInvoice.Transfrom + "'" +
                //        ",'" + objVDcInvoice.TransTo + "','" + objVDcInvoice.PayTerm + "'," + objVDcInvoice.PLA + ",'" + objVDcInvoice.InvRem + "'," + objVDcInvoice.DcInv + "," + objVDcInvoice.discPerc + "," + objVDcInvoice.discAmt + "," + objVDcInvoice.PFPerc + "," + objVDcInvoice.PFAmt + "," + objVDcInvoice.Excise + " ," + objVDcInvoice.CessED + "," + objVDcInvoice.HighCessED + "," + objVDcInvoice.VATPerc + "," + objVDcInvoice.CSTPerc + "," + objVDcInvoice.ServTax + "," + objVDcInvoice.TDS + "," + objVDcInvoice.TransChrgs + "," + objVDcInvoice.OtherChrgs + "," + objVDcInvoice.Val + "," + objVDcInvoice.Val + "," + objVDcInvoice.FormH + "," + objVDcInvoice.CST + "," + objVDcInvoice.CompanyId + "," + NoOfItems + ")";
                tQuery = "INSERT INTO [DcInv] ([DcInvId],[InvNo],[InvDate],[CustId],[CustIdTemp],[PONo],[PODate],[DispatchDate],[eSugamNo],[eSugamDt],[CT3NO],[Transport],[Vehicleno],[Transfrom]" +
                        ",[TransTo],[PayTerm],[PLANo],[InvRem],[DcInv],[DiscountPer],[DiscountRs],[PackForwdPer],[PackForwdRS],[Excise],[cessOnED],[HighCessOnED],[VAT],[CST],[ServiceTax],[TaxAtSource],[TransCharge],[AnyOtherChrg],[TotVal],[Balance],[IsFormH],[IsFormC],[CompanyId],[NoOfItems],[SGST],[CGST],[IGST],[SGSTValues],[CGSTValues],[IGSTValues]) VALUES " +
                        "(" + objVDcInvoice.DcInvId + ",'" + objVDcInvoice.InvNo + "','" + objVDcInvoice.InvDate + "'," + objVDcInvoice.CustomerId + "," + objVDcInvoice.Consignee + ",'" + objVDcInvoice.PONo + "','" + objVDcInvoice.PODate.ToShortDateString() + "','" + objVDcInvoice.DispatchDate.ToShortDateString() + "','" + objVDcInvoice.eSugam + "','" + objVDcInvoice.eSugamDate.ToShortDateString() + "','" + objVDcInvoice.ct3 + "','" + objVDcInvoice.Transport + "','" + objVDcInvoice.Vehicleno + "','" + objVDcInvoice.Transfrom + "'" +
                        ",'" + objVDcInvoice.TransTo + "','" + objVDcInvoice.PayTerm + "'," + objVDcInvoice.PLA + ",'" + objVDcInvoice.InvRem + "'," + objVDcInvoice.DcInv + "," + objVDcInvoice.discPerc + "," + objVDcInvoice.discAmt + "," + objVDcInvoice.PFPerc + "," + objVDcInvoice.PFAmt + "," + objVDcInvoice.Excise + " ," + objVDcInvoice.CessED + "," + objVDcInvoice.HighCessED + "," + objVDcInvoice.VATPerc + "," + objVDcInvoice.CSTPerc + "," + objVDcInvoice.ServTax + "," + objVDcInvoice.TDS + "," + objVDcInvoice.TransChrgs + "," + objVDcInvoice.OtherChrgs + "," + objVDcInvoice.Val + "," + objVDcInvoice.Val + "," + objVDcInvoice.FormH + "," + objVDcInvoice.CST + "," + objVDcInvoice.CompanyId + "," + NoOfItems + "," + objVDcInvoice.SGST + "," + objVDcInvoice.CGST + "," + objVDcInvoice.IGST + "," + objVDcInvoice.SGSTValues + "," + objVDcInvoice.CGSTValues + "," + objVDcInvoice.IGSTValues + ")";
            }
            else
            {
                tQuery = "UPDATE [DcInv] set [DcInvId]=" + objVDcInvoice.DcInvId + ",[InvNo]='" + objVDcInvoice.InvNo + "',[InvDate]='" + objVDcInvoice.InvDate.ToShortDateString() + "',[CustId]=" + objVDcInvoice.CustomerId + ",[CustIdTemp]=" + objVDcInvoice.Consignee + ",[PONo]='" + objVDcInvoice.PONo + "',[PODate]='" + objVDcInvoice.PODate.ToShortDateString() + "',[DispatchDate]='" + objVDcInvoice.DispatchDate.ToShortDateString() + "', [eSugamNo]='" + objVDcInvoice.eSugam + "',[eSugamDt]='" + objVDcInvoice.eSugamDate.ToShortDateString() + "',[CT3NO]='" + objVDcInvoice.ct3 + "',[Transport]='" + objVDcInvoice.Transport + "',[Vehicleno]='" + objVDcInvoice.Vehicleno + "',[Transfrom]='" + objVDcInvoice.Transfrom + "'" +
                    ",[TransTo]='" + objVDcInvoice.TransTo + "',[PayTerm]='" + objVDcInvoice.PayTerm + "',[PLANo]=" + objVDcInvoice.PLA + ",[InvRem]='" + objVDcInvoice.InvRem + "',[DcInv]=" + objVDcInvoice.DcInv + ",[DiscountPer]=" + objVDcInvoice.discPerc + ",[DiscountRs]=" + objVDcInvoice.discAmt + ",[PackForwdPer]=" + objVDcInvoice.PFPerc + ",[PackForwdRS]=" + objVDcInvoice.PFAmt + ",[Excise]=" + objVDcInvoice.Excise + ",[cessOnED]=" + objVDcInvoice.CessED + ",[HighCessOnED]=" + objVDcInvoice.HighCessED + ",[VAT]=" + objVDcInvoice.VATPerc + ",[CST]=" + objVDcInvoice.CSTPerc + ",[ServiceTax]=" + objVDcInvoice.ServTax + ",[TaxAtSource]=" + objVDcInvoice.TDS + ",[TransCharge]=" + objVDcInvoice.TransChrgs + ",[AnyOtherChrg]=" + objVDcInvoice.OtherChrgs + ",[TotVal]=" + objVDcInvoice.Val + ",[Balance]=" + objVDcInvoice.Val + ",[IsFormH]=" + objVDcInvoice.FormH + ",[IsFormC]=" + objVDcInvoice.CST + ",[CompanyId]=" + objVDcInvoice.CompanyId + ",[NoOfItems]=" + NoOfItems + ",[SGST]=" + objVDcInvoice.SGST + ",[CGST]=" + objVDcInvoice.CGST + ",[IGST]=" + objVDcInvoice.IGST + ",[SGSTValues]=" + objVDcInvoice.SGSTValues + ",[CGSTValues]=" + objVDcInvoice.CGSTValues + ",[IGSTValues]=" + objVDcInvoice.IGSTValues + " WHERE [DcInvId] = " + objVDcInvoice.DcInvId + "";
            }
            return (General.Execute_Query(tQuery));
        }

       
        public void SaveGridDCInvoice(DataTable tTable, string tDcInvId)
        {           
            string tQuery = "";
            //General.Insert_Update_Delete("delete from DcInvSub where DcInvId = " + tDcInvId + "");
            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO [DcInvSub] ([DcInvId],[SlNo],[ItemId],[ProductId],[UOM],[Qty],[Rate],[Discount],[Size],[Colour],[Tax],[Amount],[GrossWt],[QtyPkt],[DcRowRem],[DcInvSub],[RejQty],[RewQty],[RejRowRem],[SGST],[CGST],[IGST],[SGSTValues],[CGSTValues],[IGSTValues]) VALUES " +
                          "(" + dRow["DcInvId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + "," + dRow["ProductId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," + dRow["Rate"] + "," + dRow["Discount"] + ",'" + dRow["Size"].ToString().Replace("'", "''") + "','" + dRow["Colour"].ToString().Replace("'", "''") + "'," + dRow["Tax"] + "," + dRow["Amount"] + "," + dRow["GrossWt"] + ",'" + dRow["QtyPkt"] + "','" + dRow["DcRowRem"] + "'," + dRow["DcInvSub"] + "," + dRow["RejQty"] + "," + dRow["RewQty"] + ",'" + dRow["RejRowRem"] + "','" + dRow["SGST"] + "','" + dRow["CGST"] + "','" + dRow["IGST"] + "','" + dRow["SGSTValues"] + "','" + dRow["CGSTValues"] + "','" + dRow["IGSTValues"] + "')";

                General.Execute_Query(tQuery);
                //General.Insert_Update_Delete("update QuoteSub set QuoteTally=True  where  ItemId=" + dRow["ItemId"] + " And QuoteId =" + dRow["QuoteId"] + "");
            }
        }
                
        public void Udate_Stock_StoreIssueSub(DataTable tTable, string tDcInvId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO [StoreIssSub] ([Id],[SlNo],[ItemId],[CatC],[IssQty],[Rate]) VALUES " +
                          "(" + dRow["Id"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + "," + dRow["catC"] + "," + dRow["IssQty"] + "," + dRow["Rate"] + ")";

                General.Execute_Query(tQuery);
            }
        }


        public void Update_Dele_With_MfgPO(string tDcInvId)
        {
            int poIDD;
            if (General.Chk_Rec_Exist("select Count(*) from MfgPO where PONo=(select pono from DcInv where DcInvId=" + tDcInvId + ") and CustID=(select custid from dcinv where dcinvid=" + tDcInvId + ")") == true)
            {
                poIDD = General.Retrieve_Id("select POId from MfgPO where PONo=(select pono from DcInv where DcInvId=" + tDcInvId + ") and CustID=(select custid from dcinv where dcinvid=" + tDcInvId + ")");
                DataTable tbl = General.Get_DBRec_Details("select * from dcInvSub where dcinvId =" + tDcInvId);
                if (tbl.Rows.Count != 0)
                {
                    for (int i = 0; i < tbl.Rows.Count; i++)
                    {
                        General.Insert_Update_Delete("update MfgPOSub set qtytosend = qtytosend + " + tbl.Rows[i]["Qty"].ToString() + " where ItemId=" + tbl.Rows[i]["ItemId"].ToString() + " And [Size]='" + tbl.Rows[i]["Size"].ToString() + "' And [Colour]='" + tbl.Rows[i]["Colour"].ToString().Replace("'", "''") + "' and POId = " + poIDD);
                    }
                }
                ////'to set the POtally=false whether is false or true already
                General.Insert_Update_Delete("Update MfgPO set POtally=false where POId=" + poIDD);
            }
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

        public long add_New_rec_StoreIss(DateTime tInvDate ,string tCust)
        {
            clsDcInvoice objDcInvoice = new clsDcInvoice();
            long REC_NO;
            string tQuery = "";
            DataTable Table = General.Get_DBRec_Details("select * from StoreIss");
            REC_NO = objDcInvoice.add_rec_to_Tabl_AutoCITI();
            tQuery = "INSERT INTO [StoreIss] ([Id],[DOI],[TI],[ToWhom]) VALUES (" + REC_NO + "," + tInvDate.ToShortDateString() + "," + 2 + ",'" + tCust + "')";
            General.Execute_Query(tQuery);
            return REC_NO;
        }


        public bool CountDcInvoice()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select Count(*) from [DcInv] where CompanyId = " + Variabl.gCompanyId + "");

            return tResult;
        }

        public clsVDcInvoice GetDcInv(string tDcInvId)
        {
            clsVDcInvoice objVDcInvoice = new clsVDcInvoice();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from DcInv where DcInvId = " + tDcInvId + " ");

            if (table.Rows.Count > 0)
            {
                objVDcInvoice.DcInvId = Convert.ToInt32(table.Rows[0]["DcInvId"].ToString());
                objVDcInvoice.CustomerId = Convert.ToInt32(table.Rows[0]["CustId"].ToString());
                objVDcInvoice.InvNo = table.Rows[0]["InvNo"].ToString();
                objVDcInvoice.InvDate = Convert.ToDateTime(table.Rows[0]["InvDate"].ToString());
                objVDcInvoice.Consignee = table.Rows[0]["CustIdTemp"].ToString();
                objVDcInvoice.PONo = table.Rows[0]["PoNo"].ToString();
                objVDcInvoice.PODate = Convert.ToDateTime(table.Rows[0]["PoDate"].ToString());
                objVDcInvoice.DispatchDate = table.Rows[0]["DispatchDate"]==DBNull.Value? Convert.ToDateTime("01/01/2000") : Convert.ToDateTime(table.Rows[0]["DispatchDate"].ToString());
                objVDcInvoice.eSugam = table.Rows[0]["eSugamNo"].ToString();
                objVDcInvoice.eSugamDate = Convert.ToDateTime(table.Rows[0]["eSugamDt"].ToString());
                objVDcInvoice.ct3 = table.Rows[0]["CT3NO"].ToString();
                objVDcInvoice.Transport = table.Rows[0]["Transport"].ToString();
                objVDcInvoice.Vehicleno = table.Rows[0]["VehicleNo"].ToString();
                objVDcInvoice.Transfrom = table.Rows[0]["TransFrom"].ToString();
                objVDcInvoice.TransTo = table.Rows[0]["TransTo"].ToString();
                objVDcInvoice.PayTerm = table.Rows[0]["PayTerm"].ToString();
                objVDcInvoice.InvRem = table.Rows[0]["InvRem"].ToString();
                objVDcInvoice.PLA = Convert.ToInt16(table.Rows[0]["PLANo"].ToString());
                objVDcInvoice.discPerc = Convert.ToDecimal(table.Rows[0]["DiscountPer"].ToString());
                objVDcInvoice.discAmt = Convert.ToDecimal(table.Rows[0]["DiscountRs"].ToString());
                objVDcInvoice.PFPerc = Convert.ToDecimal(table.Rows[0]["PackForwdPer"].ToString());
                objVDcInvoice.PFAmt = Convert.ToDecimal(table.Rows[0]["PackForwdRS"].ToString());
                objVDcInvoice.Excise = Convert.ToDecimal(table.Rows[0]["Excise"].ToString());
                objVDcInvoice.CessED = Convert.ToDecimal(table.Rows[0]["cessOnED"].ToString());
                objVDcInvoice.HighCessED = Convert.ToDecimal(table.Rows[0]["HighCessOnED"].ToString());
                objVDcInvoice.VATPerc = Convert.ToDecimal(table.Rows[0]["VAT"].ToString());
                // for gst
                objVDcInvoice.SGST = Convert.ToDecimal(table.Rows[0]["SGST"].ToString());
                objVDcInvoice.SGSTValues = Convert.ToDecimal(table.Rows[0]["SGSTValues"].ToString());
                objVDcInvoice.CGST = Convert.ToDecimal(table.Rows[0]["CGST"].ToString());
                objVDcInvoice.CGSTValues = Convert.ToDecimal(table.Rows[0]["CGSTValues"].ToString());
                objVDcInvoice.IGST = Convert.ToDecimal(table.Rows[0]["IGST"].ToString());
                objVDcInvoice.IGSTValues = Convert.ToDecimal(table.Rows[0]["IGSTValues"].ToString());
                  // end of gst

                objVDcInvoice.CSTPerc = Convert.ToDecimal(table.Rows[0]["CST"].ToString());
                objVDcInvoice.ServTax = Convert.ToDecimal(table.Rows[0]["ServiceTax"].ToString());
                objVDcInvoice.TDS = Convert.ToDecimal(table.Rows[0]["TaxAtSource"].ToString());
                objVDcInvoice.TransChrgs = Convert.ToDecimal(table.Rows[0]["TransCharge"].ToString());
                objVDcInvoice.OtherChrgs = Convert.ToDecimal(table.Rows[0]["AnyOtherChrg"].ToString());
                objVDcInvoice.Val = Convert.ToDecimal(table.Rows[0]["TotVal"].ToString());
                objVDcInvoice.FormH = Convert.ToBoolean(table.Rows[0]["IsFormH"].ToString());
                objVDcInvoice.CST = Convert.ToBoolean(table.Rows[0]["IsFormC"].ToString());
                objVDcInvoice.InvCancl = Convert.ToBoolean(table.Rows[0]["InvCancl"].ToString());
                objVDcInvoice.Sent = Convert.ToBoolean(table.Rows[0]["Sent"].ToString());
                objVDcInvoice.SentDate = Convert.ToDateTime(table.Rows[0]["SentDate"].ToString());
                objVDcInvoice.CompanyId = Variabl.gCompanyId;
            }
            return objVDcInvoice;
        }

        //public DataTable GetGridDcInvoice(string tDcInvId,int tPOId, Button btnView)
        //{
        //    DataTable table = new DataTable();
        //    if (btnView.Enabled == true)

        //        table = General.Get_DBRec_Details("select * from DCINVSUB where  DcInvId in(select DcInvId from DCINV where InvNo='" + tDcInvId + "' ) order by DcInvId,SlNo");
        //    else


        //        table = General.Get_DBRec_Details("select * from MfgPOsub where POId =" + tDcInvId + " And QtyToSend>0 And ItmCancl=false");
            
        //        //table = General.Get_DBRec_Details("select * from MfgPOsub where POId =" + tPOId + " And QtyToSend>0 And ItmCancl=false");
        //    //table = General.Get_DBRec_Details("select * from DcInvsub where DcInvId = " + tDcInvId + " order by SlNo");
        //    return table;
        //}




        public DataTable GetGridDcInvoice(string tDcInvId, int tPOId, Button btnView)
        {
            DataTable table = new DataTable();
            if (btnView.Enabled == true)

                table = General.Get_DBRec_Details("select * from DCINVSUB where  DcInvId in(select DcInvId from DCINV where InvNo='" + tDcInvId + "' ) order by DcInvId,SlNo");
            else


              table = General.Get_DBRec_Details("select * from DCINVSUB where  DcInvId in(select DcInvId from DCINV where InvNo='" + tDcInvId + "' ) order by DcInvId,SlNo");// =" + tDcInvId + " And QtyToSend>0 And ItmCancl=false");

            //table = General.Get_DBRec_Details("select * from MfgPOsub where POId =" + tPOId + " And QtyToSend>0 And ItmCancl=false");
            //table = General.Get_DBRec_Details("select * from DcInvsub where DcInvId = " + tDcInvId + " order by SlNo");
            return table;
        }


        public Boolean chk_for_modi_or_Del(int tDcInvId,string tInvNo)
        {
            if (General.Retrieve_Id("SELECT Sum(rejqty+rewqty) from dcinvsub WHERE DcInvId=" + tDcInvId) > 0)
            {
                MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC No: " + tInvNo + ", since Rejection and Rework Qty from Customer has been made!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                return false;
            }
            else if (General.Chk_Rec_Exist("SELECT count(*) FROM DcInv WHERE DcInvId=" + tDcInvId + " AND TotVal<>Balance") == true)
            {
                MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC No: " + tInvNo + ", since some Cash flow has been made in this regard!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                return false;
            }
            return true;
        }

        public bool DeleteDcInvoice(int tDcInvId)
        {
            string tQuery = "";
            //tQuery = " delete from MfgPOsub where POId = " + tPOId + "";
            //General.Execute_Query(tQuery);
            //foreach (DataRow dRow in tTable.Rows)
            //{
            //    tQuery = "";
            //    tQuery = " update QuoteSub set QuoteTally=False  where  QuoteId= " + tQuoteId + " And ItemId = " + dRow["ItemId"] + "";
            //    General.Execute_Query(tQuery);
            //}
            //tQuery = "";
            tQuery = "delete from [DcInv] where DcInvId = " + tDcInvId + "";
            return (General.Execute_Query(tQuery));
        }













    }
}