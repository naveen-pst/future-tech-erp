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
    class clsLabourPO
    {
        public void Load_Customer(ComboBox cmbCust)
        {
            General.Load_Combo(cmbCust, "select CustId,CustName from Customer Order by CustName");
        }

        //public void Load_GridDetails(DataGridViewTextBoxColumn UOM, DataGridViewComboBoxColumn ItemCode, DataGridViewTextBoxColumn ItemName)
        //{
        //    General.Load_GridCombo(ItemCode, "select distinct ItemId,ItemCode from Item order by ItemCode");
        ////    General.Load_GridCombo1(ItemName, "select ItemName from [Item] order by ItemCode");
        ////    General.Load_GridCombo1(UOM, "select distinct MeasureName from Measurement");
        //}
        public void LoadQuotDetails(clsVLabourPO objVLabourPO, ComboBox cmbQuote)
        {


            //General.Load_Combo(cboQuote, "select QuoteId,QuoteNo from Quote where CustId= " + txtCustomerCode.Text + " and Cancl=false order by QuoteNo");          
            //General.Load_Combo(cmbQuote, "select QuoteId,QuoteNo from Quote where MfgORlab=true and CustId= " + objVMfgPO.CustomerId   + " and Cancl=false and QuoteId in(select QuoteId from QuoteSub where QuoteTally=false and QtyToSend<>0) order by QuoteNo");          
            //General.Load_ComboBox_DispNValue("select * from Quote where MfgORlab=true and CustId= " + objVLabourPO.CustId + " and Cancl=false and QuoteId in(select QuoteId from QuoteSub where QuoteTally=false and QtyToSend<>0) ", cmbQuote, "QuoteNo", "QuoteId");
            //General.Load_ComboBox_DispNValue("select * from Quote where MfgORlab=false and CustId= " + objVLabourPO.CustId + " and Cancl=false and QuoteId in(select QuoteId from QuoteSub where QuoteTally=false and QtyToSend<>0) ", cmbQuote, "QuoteNo", "QuoteId");
            //cmbQuote.SelectedIndex = -1;


        }
        public void LoadcmbQuote(ComboBox cmbQuote)
        {
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();

            tQuery = "select * from Quote  order by QuoteId";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            cmbQuote.DataSource = table;
            cmbQuote.DisplayMember = "QuoteNo";
            cmbQuote.ValueMember = "QuoteId";
            cmbQuote.SelectedIndex = -1;
        }

        public DataTable LoadItemCodeName(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }
        public bool SaveLabourPO(clsVLabourPO objVLabourPO, int NoOfItems, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "INSERT INTO LabPO (POId,PONo,PODate,CustId,ValidFrom,ValidTo,Remark,ReTrkRej,PayTerm,SGST,CGST,IGST,PurchVal,NoOfItems,companyId,IsOpenPO,IsSchedulePO,WorkOrderNo,CreatedBy,CreatedOn) VALUES " +
                        "(" + objVLabourPO.POId + ",'" + objVLabourPO.PONo + "','" + objVLabourPO.PODate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVLabourPO.CustId + ",'" + objVLabourPO.ValidFrom.ToString("yyyy/MM/dd hh:mm:ss") + 
                        "','" + objVLabourPO.ValidTo.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVLabourPO.Remark + "'," + objVLabourPO.ReTrkRej + ",'" + objVLabourPO.PayTerm + 
                        "','" + objVLabourPO.SGST + "','" + objVLabourPO.CGST + "','" + objVLabourPO.IGST + "'," + objVLabourPO.Val + "" +
                          "," + NoOfItems + "," + objVLabourPO.CompanyId + "," + objVLabourPO.IsOpenPO + "," + objVLabourPO.IsSchedulePO + ",'" + objVLabourPO.WorkOrderNo.ToString() + "'," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "')";
                
            }
            else
            {
                tQuery = "UPDATE LabPO SET PONo= '" + objVLabourPO.PONo + "',PODate='" + objVLabourPO.PODate.ToString("yyyy/MM/dd hh:mm:ss")  + "',CustId = " + objVLabourPO.CustId + ",ValidFrom='" + objVLabourPO.ValidFrom.ToString("yyyy/MM/dd hh:mm:ss")  + "'" +
                    ",ValidTo='" + objVLabourPO.ValidTo.ToString("yyyy/MM/dd hh:mm:ss") + "',Remark='" + objVLabourPO.Remark + "',ReTrkRej=" + objVLabourPO.ReTrkRej + ",  PayTerm = '" + objVLabourPO.PayTerm + "',SGST='" + objVLabourPO.SGST + "', CGST='" + objVLabourPO.CGST + 
                    "',IGST='" + objVLabourPO.IGST + "',PurchVal = " + objVLabourPO.Val + ",NoOfItems= " + NoOfItems + "" +
                    ",CompanyId= " + objVLabourPO.CompanyId + ", IsOpenPO =" + objVLabourPO.IsOpenPO + ",IsSchedulePO =" + objVLabourPO.IsSchedulePO + ",WorkOrderNo ='" + objVLabourPO.WorkOrderNo.ToString() + "',ModifiedBy= " + Variabl.gUserId + ",ModifiedOn= '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'  WHERE POId = " + objVLabourPO.POId + "";
            }
            return (General.Execute_Query(tQuery));
        }

        public void delete_details_POId_from_DB(string tPOId)
        {
            General.Insert_Update_Delete("delete from LabPOsub where POId = " + tPOId + "");
        }

        public void SaveGridLabourPO(DataTable tTable, string tPOId)
        {
            string tQuery = "";            
            foreach (DataRow dRow in tTable.Rows)
            {
                bool chk = false;
                if (Convert.ToBoolean(dRow["ItmCancl"]) == false )
                    chk = false;
                else
                    chk = true;
                //tQuery = "INSERT INTO LabPOsub(POId,SlNo,ItemId,UOM,Qty,Rate, SGST,CGST,IGST,Discount,QtyToSend,QtyToReci,ItmCancl,DueDate) VALUES " +
                //      "(" + dRow["POId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," + dRow["Rate"] + "," + dRow["SGST"] + "," + dRow["CGST"] + "," + dRow["IGST"] + "," + dRow["Discount"] + "," + dRow["Qty"] + "," + dRow["Qty"] + "," + chk + ",'" + Convert.ToDateTime(dRow["DueDate"]).ToString("yyyy/MM/dd hh:mm:ss") + "')";
                //DataGridViewCheckBoxCell cell = row.Cells[0] as DataGridViewCheckBoxCell;
                bool NewRow = false;
                if (dRow["NewRow"].ToString()=="")
                    NewRow = false;
                else if (Convert.ToBoolean(dRow["NewRow"]) == false)
                    NewRow = false;
                else
                    NewRow = true;

                if (NewRow == true)
                {
                    tQuery = "INSERT INTO LabPOsub(POId,SlNo,QuoteId,ItemId,UOM,Qty,Rate, SGST,CGST,IGST,Discount,QtyToSend,QtyToReci,ItmCancl,DueDate,ItemSlNo) VALUES " +
                          "(" + dRow["POId"] + "," + dRow["SlNo"] + "," + dRow["QuoteId"] + "," + General.Retrieve_Id("Select MainItemId from EnquiryItem Where ItemId=" + dRow["ItemId"]) + ",'" + dRow["UOM"] +
                          "'," + dRow["Qty"] + "," + dRow["Rate"] + "," + dRow["SGST"] + "," + dRow["CGST"] + "," + dRow["IGST"] + "," + dRow["Discount"] + "," + dRow["Qty"] + "," +
                          dRow["Qty"] + "," + chk + ",'" + Convert.ToDateTime(dRow["DueDate"]).ToString("yyyy/MM/dd hh:mm:ss") + "','" + dRow["ItemSlNo"] + "')";
                }
                else 
                {
                    tQuery = "INSERT INTO LabPOsub(POId,SlNo,QuoteId,ItemId,UOM,Qty,Rate, SGST,CGST,IGST,Discount,QtyToSend,QtyToReci,ItmCancl,DueDate,ItemSlNo) VALUES " +
                          "(" + dRow["POId"] + "," + dRow["SlNo"] + "," + dRow["QuoteId"] + "," +  dRow["ItemId"] + ",'" + dRow["UOM"] +
                          "'," + dRow["Qty"] + "," + dRow["Rate"] + "," + dRow["SGST"] + "," + dRow["CGST"] + "," + dRow["IGST"] + "," + dRow["Discount"] + "," + dRow["Qty"] + "," +
                          dRow["Qty"] + "," + chk + ",'" + Convert.ToDateTime(dRow["DueDate"]).ToString("yyyy/MM/dd hh:mm:ss") + "','" + dRow["ItemSlNo"] + "')";
                }

                

                General.Execute_Query(tQuery);
            }
        }

        public void ModifyGridLabourPO(DataTable tTable, int tPOId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                bool chk = false;
                if (Convert.ToBoolean(dRow["ItmCancl"]) == false)
                    chk = false;
                else
                    chk = true;
                DataTable table = General.Get_DBRec_Details("select * from LabPoSub where poid=" + tPOId + " and slno=" + dRow["SlNo"]);
                if (table.Rows.Count > 0)
                {
                    tQuery = "UPDATE LabPOsub set Qty=" + dRow["Qty"] + ",Rate=" + dRow["Rate"] + ",SGST=" + dRow["SGST"] + ",CGST=" + dRow["CGST"] + ",IGST=" + dRow["IGST"] + ",Discount=" + dRow["Discount"] + ",QtyToSend=" + (Convert.ToDecimal(dRow["Qty"]) - (Convert.ToDecimal(table.Rows[0]["Qty"].ToString()) - Convert.ToDecimal(table.Rows[0]["QtyToSend"].ToString()))) + ",QtyToReci=" + (Convert.ToDecimal(dRow["Qty"]) - (Convert.ToDecimal(table.Rows[0]["Qty"].ToString()) - Convert.ToDecimal(table.Rows[0]["QtyToReci"].ToString()))) + ",ItmCancl=" + chk + " , ItemSlNo = '" + dRow["ItemSlNo"] + "' where poid=" + tPOId + " and slno=" + dRow["SlNo"] + "";
                }
                else
                {
                    //tQuery = "INSERT INTO LabPOsub(POId,SlNo,ItemId,UOM,Qty,Rate,SGST,CGST,IGST,Discount,QtyToSend,QtyToReci,ItmCancl,ItemSlNo) VALUES " +
                    //      "(" + dRow["POId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," + dRow["Rate"] + "," + dRow["SGST"] + "," + dRow["CGST"] + "," + dRow["IGST"] + "," + dRow["Discount"] + "," + dRow["Qty"] + "," + dRow["Qty"] + "," + chk + ",'" + dRow["ItemSlNo"] + "')";
                    tQuery = "INSERT INTO LabPOsub(POId,SlNo,QuoteId,ItemId,UOM,Qty,Rate, SGST,CGST,IGST,Discount,QtyToSend,QtyToReci,ItmCancl,DueDate,ItemSlNo) VALUES " +
                          "(" + dRow["POId"] + "," + dRow["SlNo"] + "," + dRow["QuoteId"] + "," + General.Retrieve_Id("Select MainItemId from EnquiryItem Where ItemId=" + dRow["ItemId"]) + ",'" + dRow["UOM"] +
                          "'," + dRow["Qty"] + "," + dRow["Rate"] + "," + dRow["SGST"] + "," + dRow["CGST"] + "," + dRow["IGST"] + "," + dRow["Discount"] + "," + dRow["Qty"] + "," +
                          dRow["Qty"] + "," + chk + ",'" + Convert.ToDateTime(dRow["DueDate"]).ToString("yyyy/MM/dd hh:mm:ss") + "','" + dRow["ItemSlNo"] + "')";
                }
                General.Execute_Query(tQuery);
            }
            chk_for_POId_for_completion_of_work(tPOId);
        }


        public void chk_for_POId_for_completion_of_work(int tPOId) //'finished the table names
        {
            try
            {
                if (General.Retrieve_Boolean("Select IsOpenPO from LabPO Where POId=" + tPOId) == false)
                {
                    DataTable Table = General.Get_DBRec_Details("select sum(QtyToReci) as QtyToReci from LabPOSub where POId=" + tPOId);
                    if (Table.Rows.Count != 0)
                    {
                        if (Table.Rows[0]["QtyToReci"].ToString() != null)
                            if (Convert.ToInt16(Table.Rows[0]["QtyToReci"].ToString()) <= 0)
                                General.Insert_Update_Delete("update LabPO set POTallyR=True where POId=" + tPOId);
                            else
                                General.Insert_Update_Delete("update LabPO set POTallyR=false where POId=" + tPOId);
                    }

                    Table = General.Get_DBRec_Details("select sum(QtyToSend) as QtyToSend from LabPOSub where POId=" + tPOId);
                    if (Table.Rows.Count != 0)
                    {
                        if (Table.Rows[0]["QtyToSend"].ToString() != null)
                            if (Convert.ToInt16(Table.Rows[0]["QtyToSend"].ToString()) <= 0)
                                General.Insert_Update_Delete("update LabPO set POTally=True where POId=" + tPOId);
                            else
                                General.Insert_Update_Delete("update LabPO set POTally=false where POId=" + tPOId);
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool check_For_Duplication(string tPONo, int tCust, int tPOId, bool new_flag)
        {
            bool tResult;
            if (new_flag == true)
            {
                tResult = General.Chk_Rec_Exist("select * from LabPO where PONo='" + tPONo.Trim(' ').Replace("'", "''") + "' and CustId=" + tCust);
            }
            else
            {
                tResult = General.Chk_Rec_Exist("select * from LabPO where PONo='" + tPONo.Trim(' ').Replace("'", "''") + "' and CustId=" + tCust + " and PoId <>" + tPOId);
            }
            return tResult;
        }

        public clsVLabourPO GetCustId(string tCustName)
        {
            clsVLabourPO objVLabourPO = new clsVLabourPO();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select CustId,CustAddr,CSTno,VATRegNo from Customer where IsActive=false and CustName='" + tCustName + "'");
            if (table.Rows.Count > 0)
            {
                objVLabourPO.CustId = Convert.ToInt16(table.Rows[0]["CustId"].ToString());
                objVLabourPO.Address = table.Rows[0]["CustAddr"].ToString();
                objVLabourPO.CSTNo = table.Rows[0]["CSTno"].ToString();
                objVLabourPO.TINNo = table.Rows[0]["VATRegNo"].ToString();
            }
           
            return objVLabourPO;
        }

        public DataTable LoadDrwCodeDescriptionDetls(int tItemId)
        {
            DataTable table = new DataTable();
            //table = General.Get_DBRec_Details("select ItemCode,ItemName from Item where ItemId=" + tItemId + "");
            table = General.Get_DBRec_Details("select * from Item where ItemId=" + tItemId + "");
            return table;
        }

        public DataTable LoadDescriptionDetails(int tItemId)
        {
            DataTable table = new DataTable();

            table = General.Get_DBRec_Details("select ItemId,ItemName,Rate from Item where ItemId= " + tItemId + "");


            return table;
        }

        public bool CountLabourPO()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select count(*) from LabPO where CompanyId = " + Variabl.gCompanyId + "");

            return tResult;
        }

        public clsVLabourPO GetLabourPO(string tPOId)
        {
            clsVLabourPO objVLabourPO = new clsVLabourPO();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from LabPO where POId = " + tPOId + " ");

            if (table.Rows.Count > 0)
            {
                objVLabourPO.POId = Convert.ToInt32(table.Rows[0]["POId"].ToString());
                objVLabourPO.PONo = table.Rows[0]["PONo"].ToString();
                objVLabourPO.WorkOrderNo = table.Rows[0]["WorkOrderNo"].ToString();
                //objVLabourPO.QouteNo = table.Rows[0]["QuoteNo"].ToString();
                objVLabourPO.PODate = Convert.ToDateTime(table.Rows[0]["PODate"].ToString());
                objVLabourPO.IsOpenPO = Convert.ToBoolean(table.Rows[0]["IsOpenPO"]);
                objVLabourPO.IsSchedulePO = Convert.ToBoolean(table.Rows[0]["IsSchedulePO"]);
                objVLabourPO.CustId = Convert.ToInt32(table.Rows[0]["CustId"].ToString());
                objVLabourPO.ValidFrom = Convert.ToDateTime(table.Rows[0]["ValidFrom"].ToString());
                objVLabourPO.ValidTo = Convert.ToDateTime(table.Rows[0]["ValidTo"].ToString());
                objVLabourPO.CSTNo = Convert.ToString(table.Rows[0]["ValidTo"]);
                objVLabourPO.TINNo = Convert.ToString(table.Rows[0]["ValidTo"]);
                objVLabourPO.SGST = Convert.ToDecimal(table.Rows[0]["SGST"].ToString());
                objVLabourPO.CGST = Convert.ToDecimal(table.Rows[0]["CGST"].ToString());
                objVLabourPO.IGST = Convert.ToDecimal(table.Rows[0]["IGST"].ToString());
                objVLabourPO.Remark = table.Rows[0]["Remark"].ToString();
                objVLabourPO.PayTerm = table.Rows[0]["PayTerm"].ToString();
                objVLabourPO.ReTrkRej = Convert.ToBoolean(table.Rows[0]["ReTrkRej"]);
                objVLabourPO.Val = Convert.ToDecimal(table.Rows[0]["PurchVal"]);
                objVLabourPO.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
                if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
                {
                    objVLabourPO.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                    objVLabourPO.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
                }
                if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
                {
                    objVLabourPO.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                    objVLabourPO.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
                }


            }
            return objVLabourPO;
        }

        public DataTable GetGridLabourPO(string tPOId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from LabPOsub where POId = " + tPOId + " Order by SlNo");
            return table;
        }


        public bool DeleteLabourPO(string tPOId, DataTable tTable)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {

                tQuery = " delete from LabPOsub where POId = " + tPOId + "";

                General.Execute_Query(tQuery);
            }

            tQuery = "";
            tQuery = " delete from LabPO where POId = " + tPOId + "";
            return (General.Execute_Query(tQuery));
        }

        public bool cnclpo(string POId)
        {
            string tquery;
            tquery = "UPDATE LabPO SET Cancl= true  WHERE POId= " + POId + "";
            return (General.Execute_Query(tquery));
        }


        public void UpdateEnquiryAndItemMaster(DataTable tTable, string tPOId)
        {
            DataTable EnquiryItemTable;
           // General.Insert_Update_Delete("Update EnquirySales Set PoId = " + tPOId + " Where EnquiryId = (Select RefEnqId from Quote where QuoteNo ='" + QuoteNo + "')");
            string tQuery;
            int ItemId,CustId,MainItemId;
            DataTable  AsseblyDef;
            //foreach (DataRow dRow in EnquiryItemTable.Rows)
            foreach (DataRow GridRow in tTable.Rows)
            {
                if (Convert.ToBoolean(GridRow["NewRow"]) == true)
                {
                    string QuoteNo;
                    QuoteNo = General.Retrieve_Name("Select * from Quote Where QuoteId = " + GridRow["QuoteId"].ToString());
                    General.Insert_Update_Delete("Update EnquirySales Set PoId = " + tPOId + " Where EnquiryId = (Select RefEnqId from Quote where QuoteNo ='" + QuoteNo + "')");
                    EnquiryItemTable = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemId =" + GridRow["ItemId"]);
                    DataRow dRow = EnquiryItemTable.Rows[0];
                    ItemId = Convert.ToInt32(dRow["ItemId"]);
                    CustId = Convert.ToInt32(dRow["CustId"]);

                    if (General.Chk_Rec_Exist("Select ItemId from Item Where ItemCode='" + dRow["ItemCode"] + "'") == true)
                        MainItemId = General.Retrieve_Id("Select ItemId from Item Where ItemCode='" + dRow["ItemCode"] + "'");
                    else
                    {
                        MainItemId = Convert.ToInt32(General.Get_New_Id("Item", "ItemId"));
                        tQuery = "INSERT INTO Item (ItemId,ItemCode,CategoryCode,ItemName,MeasureUnit,AltMeasureUnit,Rate,ROL,RmWeight,RackNo,CompanyId,Active,BOM,Hide,HSNCode,SGST,CGST," +
                        "IGST,BasicCustomsDuty,Cess,LogisticFactor,PartShapeId,DrawingUnit,ConsumableSelfLife,UnitConvert,Density,CustId,PartRevisionNo,RevisionNotes,RevisionSheetNo" +
                        ",EnquiryItemId,OneOff,DrawingNo,DrawingRevNo,RawMaterialId,RawMaterialSize_L,RawMaterialSize_W,RawMaterialSize_T,SpecialProcessIds" +
                        ",PartTypeId,RmRate,CustOrStandardPart) VALUES " +
                        " (" + MainItemId + ",'" + dRow["ItemCode"].ToString().Replace("'", "''") + "'," + dRow["CategoryCode"] + ",'" + dRow["ItemName"].ToString().Replace("'", "''") + "','" +
                        dRow["MeasureUnit"] + "','" + dRow["AltMeasureUnit"] + "'," + dRow["Rate"] + "," + dRow["ROL"] + "," + dRow["RMWeight"] + ",'" + dRow["RackNo"] +
                        "'," + dRow["CompanyId"] + "," + dRow["IsActive"] + "," + dRow["BOM"] + ",0,'" + dRow["HSNCode"] + "'," + dRow["SGST"] + "," + dRow["CGST"] + "," +
                        dRow["IGST"] + "," + dRow["BasicCustomsDuty"] + "," + dRow["Cess"] + "," + dRow["LogisticFactor"] + "," + dRow["PartFormId"] + ",'" +
                        dRow["DrawingUnit"] + "'," + dRow["ConsumableSelfLife"] + "," + dRow["UnitConvert"] + "," + dRow["Density"] + "," + dRow["CustId"] + ",'" + dRow["PartRevisionNo"] +
                        "','" + dRow["RevisionNotes"] + "','" + dRow["RevisionSheetNo"] + "'," + dRow["ItemId"] + "," + dRow["OneOff"] + ",'" + dRow["DrawingNo"] +
                        "','" + dRow["DrawingRevNo"] + "'," + dRow["RawMaterialId"] + "," + dRow["RawMaterialSize_L"] + "," + dRow["RawMaterialSize_W"] + "," +
                        dRow["RawMaterialSize_T"] + ",'" + dRow["SpecialProcessIds"] + "'," + dRow["PartTypeId"] + "," + dRow["RmRate"] + "," + dRow["CustOrStandardPart"] + ")";

                        General.Execute_Query(tQuery);

                        //Code to generate CompRefCode after creating Item in Main Item Master
                        string Ref = "";
                        string CompRef = "";
                        string CompRefCode = "";

                        Ref = General.Retrieve_Name("Select CustReff from Customer where CustId = " + CustId + "");
                        CompRef = General.Retrieve_Name("Select CompRefNo from Item where CustId = " + CustId + " and ItemId not in (" + MainItemId + ") and (CompRefNo is not null Or CompRefNo<>'') order by ItemId Desc");
                        bool OneOff = General.Retrieve_Boolean("Select Oneoff from EnquiryItem Where ItemId = " + dRow["ItemId"]);
                        if (OneOff == true)
                        {
                            if (CompRef != "")
                            {
                                CompRefCode = CompRef.Substring(CompRef.Length - 4);
                                CompRefCode = Ref + "." + (Convert.ToDouble(CompRefCode) + 1).ToString("0000");
                            }
                            else if (CompRef == "" | CompRef == ".9999")
                            {
                                CompRefCode = Ref + ".9901";
                            }
                        }
                        else
                        {
                            if (CompRef != "")
                            {
                                CompRefCode = CompRef.Substring(CompRef.Length - 4);
                                CompRefCode = Ref + "." + (Convert.ToDouble(CompRefCode) + 1).ToString("0000");
                            }
                            else
                            {
                                CompRefCode = Ref + ".0001";
                            }
                        }
                        General.Insert_Update_Delete("Update Item Set CompRefNo = '" + CompRefCode + "', CustId=" + CustId + " Where ItemId = " + MainItemId);
                        //End Code to generate CompRefCode after creating Item in Main Item Master
                    }



                    General.Insert_Update_Delete("Update EnquiryItem Set MainItemId = " + MainItemId + " Where ItemId = " + ItemId);





                    //To create bill of meterial with new ItemIds created in ItemMaster

                    foreach (DataRow GridRow1 in tTable.Rows)
                    {
                        EnquiryItemTable = General.Get_DBRec_Details("Select * from EnquirySalesSub  Where EnquiryId = (Select RefEnqId from Quote where QuoteNo ='" + GridRow1["QuoteNo"] + "') and ItemId = " + GridRow1["ItemId"]);
                        CustId = General.Retrieve_Id("Select CustId from EnquirySales  Where EnquiryId = (Select RefEnqId from Quote where QuoteNo ='" + GridRow1["QuoteNo"] + "')");
                        if (EnquiryItemTable.Rows.Count > 0)
                        {
                            DataRow dRow1 = EnquiryItemTable.Rows[0];
                            int AssemblyId, SlNo;
                            if (Convert.ToInt32(dRow1["AssemblyId"]) > 0)
                            {
                                AssemblyId = General.Retrieve_Id("Select MainItemId from EnquiryItem Where ItemId =" + dRow1["AssemblyId"]);
                                MainItemId = General.Retrieve_Id("Select MainItemId from EnquiryItem Where ItemId =" + dRow1["ItemId"]);
                                SlNo = General.Retrieve_Id("Select Max(SlNo) from AssemblyDef Where AssmblyID = " + AssemblyId) + 1;
                                tQuery = "INSERT INTO AssemblyDef (AssmblyID,ItemId,UtilQty,SlNo,CustId) VALUES " +
                                " (" + AssemblyId + "," + MainItemId + "," + dRow1["UtilQty"] + "," + SlNo + "," + CustId + ")";

                                General.Execute_Query(tQuery);
                            }
                        }
                    }
                }
            }
        }

        public void UpdateEnquiryAndItemMasterForToolsAndGuages(DataTable GridTable, string ToolsOrGuages)
        {
            DataTable EnquiryItemTable;
            //General.Insert_Update_Delete("Update EnquirySales Set PoId = " + tPOId + " Where EnquiryId = (Select RefEnqId from Quote where QuoteNo ='" + QuoteNo + "')");

            //EnquiryItemTable = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemId in (Select ItemId from EnquirySalesSub  Where EnquiryId = (Select RefEnqId from Quote where QuoteNo ='" + QuoteNo + "'))");
            string tQuery;
            int ItemId, CustId, MainItemId;
            string TableName = "";

            if (ToolsOrGuages == "SpecialTools")
                TableName = "EnquiryItemSpecialTools";
            else if (ToolsOrGuages == "Guages")
                TableName = "EnquiryItemGauges";

            foreach (DataRow GridTableRow in GridTable.Rows)
            {
                if (Convert.ToBoolean(GridTableRow["NewRow"]) == true)
                {
                    DataTable tTable = new DataTable();

                    tTable = General.Get_DBRec_Details("Select * from " + TableName + " Where EnquiryId = (Select RefEnqId from Quote where QuoteNo ='" + GridTableRow["QuoteNo"] + "') and EnquiryItemId = " + GridTableRow["ItemId"]);

                    //foreach (DataRow dRow in EnquiryItemTable.Rows)
                    foreach (DataRow GridRow in tTable.Rows)
                    {


                        EnquiryItemTable = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemId =" + GridRow["ItemId"]);
                        DataRow dRow = EnquiryItemTable.Rows[0];
                        ItemId = Convert.ToInt32(dRow["ItemId"]);
                        CustId = Convert.ToInt32(dRow["CustId"]);

                        if (General.Chk_Rec_Exist("Select ItemId from Item Where ItemCode='" + dRow["ItemCode"] + "'") == true)
                            MainItemId = General.Retrieve_Id("Select ItemId from Item Where ItemCode='" + dRow["ItemCode"] + "'");
                        else
                        {
                            MainItemId = Convert.ToInt32(General.Get_New_Id("Item", "ItemId"));
                            tQuery = "INSERT INTO Item (ItemId,ItemCode,CategoryCode,ItemName,MeasureUnit,AltMeasureUnit,Rate,ROL,RmWeight,RackNo,CompanyId,Active,BOM,Hide,HSNCode,SGST,CGST," +
                            "IGST,BasicCustomsDuty,Cess,LogisticFactor,PartShapeId,DrawingUnit,ConsumableSelfLife,UnitConvert,Density,CustId,PartRevisionNo,RevisionNotes,RevisionSheetNo,EnquiryItemId,OneOff) VALUES " +
                            " (" + MainItemId + ",'" + dRow["ItemCode"].ToString().Replace("'", "''") + "'," + dRow["CategoryCode"] + ",'" + dRow["ItemName"].ToString().Replace("'", "''") + "','" +
                            dRow["MeasureUnit"] + "','" + dRow["AltMeasureUnit"] + "'," + dRow["Rate"] + "," + dRow["ROL"] + "," + dRow["RMWeight"] + ",'" + dRow["RackNo"] +
                            "'," + dRow["CompanyId"] + "," + dRow["IsActive"] + "," + dRow["BOM"] + ",0,'" + dRow["HSNCode"] + "'," + dRow["SGST"] + "," + dRow["CGST"] + "," +
                            dRow["IGST"] + "," + dRow["BasicCustomsDuty"] + "," + dRow["Cess"] + "," + dRow["LogisticFactor"] + "," + dRow["PartFormId"] + ",'" +
                            dRow["DrawingUnit"] + "'," + dRow["ConsumableSelfLife"] + "," + dRow["UnitConvert"] + "," + dRow["Density"] + "," + dRow["CustId"] + ",'" + dRow["PartRevisionNo"] +
                            "','" + dRow["RevisionNotes"] + "','" + dRow["RevisionSheetNo"] + "'," + dRow["ItemId"] + "," + dRow["OneOff"] + ")";

                            General.Execute_Query(tQuery);


                        }

                        General.Insert_Update_Delete("Update EnquiryItem Set MainItemId = " + MainItemId + " Where ItemId = " + ItemId);
                    }


                }
            }
        }


        public string QouteNo { get; set; }
    }

    

}
