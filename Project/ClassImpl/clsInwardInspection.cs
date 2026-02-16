using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;
using eTrans.Modules;
using eTrans.ClassImpl;
using eTrans.ClassDomain;
namespace eTrans.ClassImpl
{
    class clsInwardInspection
    {
        public DataTable ClearQuotationGrid()
        {
            string tQuery = "";
            tQuery = "select * from QuoteSub where QuoteId =0";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);           
            return table;
        }

        

        public clsVQuotation GetCustomerId(string tCustomerName)
        {
            string tQuery = "";
            tQuery = "select CustId,CustAddr from Customer where IsActive=false and CustName='" + tCustomerName + "'";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            clsVQuotation objVQuotation = new clsVQuotation();
            objVQuotation.CustomerId = table.Rows[0]["CustId"].ToString();
            objVQuotation.Address = table.Rows[0]["CustAddr"].ToString();
            return objVQuotation;
        }

        public void LoadKindAttnDefaults(TextBox txtCustomerId, ComboBox cboKindAttn)
        {
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();
            tQuery = "select Contact from Customer where CustId= " + txtCustomerId.Text + "";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);
            cboKindAttn.DataSource = table;
            cboKindAttn.DisplayMember = "Contact";
            cboKindAttn.ValueMember = "CustId";
            cboKindAttn.SelectedIndex = -1;
        }

        public void LoadDrwItemCode(ListBox lstItemCode)
        {
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();
            tQuery = "select distinct ItemCode, ItemId from Item order by ItemCode";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);
            lstItemCode.DataSource = table;
            lstItemCode.DisplayMember = "ItemCode";
            lstItemCode.ValueMember = "ItemId";
            lstItemCode.SelectedIndex = -1;
        }

        public DataTable LoadDescriptionDetls(string tDrwItemCode)
        {
            string tQuery = "";
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            tQuery = "select ItemId,ItemName,MeasureUnit,Rate from Item where ItemCode='" + tDrwItemCode + "'";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);
            return table;
        }

        public double LoadRate(string tPartNo, string tCustomerId)
        {
            string tQuery = "";
            double Rate = 0;
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            tQuery = "select Rate from ItemSub where ItemId=" + tPartNo + " and NameId=" + tCustomerId + "";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);
            if (table.Rows.Count > 0)
            Rate = Convert.ToDouble(table.Rows[0]["Rate"].ToString());
            else
                Rate = 0;
            return Rate;
        }


        public bool SaveInspection(clsVInwardInspection objVInspection,bool new_flag)
        {
            string tQuery = "";

            //Update for SCN along with this inspection automatically

            if (objVInspection.DcType == 1) //update for Purchase Table  //Purchase
            {
                //tQuery = "UPDATE Purchase SET SCNPurchaseId=" + objVInspection.SCNId + ",SCNPurchaseDate='" + objVInspection.InsDate.ToString("yyyy/MM/dd hh:mm:ss") + 
                //    "',StoreId=" + 4 + ",CompanyId=" + Variabl.gCompanyId + ",EmpId=" +objVInspection.InsBy +
                //    " WHERE InvId = " + General.Retrieve_Id("Select InvId from Purchase Where DcNo = '" + objVInspection.DcNo + "' and VendId=" + objVInspection.CustId);

                //General.Execute_Query(tQuery);


                //// Jangannath 17/11/2020
                ////if ItemId is under Instrument category need to generate SlNo for instrumnet in table instrument_SlNo_Details
                //for (int i = 1; i <= objVInspection.AcceptedQty; i++)
                //{
                //    int CategoryCode = General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + objVInspection.ItemId);
                //    if (CategoryCode == General.Retrieve_Id("Select CategoryCode from Category Where CategoryName Like '%INSTRUMENTS%'"))
                //    {
                //        int InstrumentTypeId = General.Retrieve_Id("Select InstrumentTypeId from Instrument_Details Where ItemId = " + objVInspection.ItemId);
                //        int SlNo = General.Retrieve_Id("Select Max(SlNo) from Instrument_SlNo_Details Where ItemId=" + objVInspection.ItemId +
                //                                        " and InstrumentTypeId =" + InstrumentTypeId);
                //        if (General.Val(SlNo.ToString()) == 0)
                //            SlNo = 1;
                //        else
                //            SlNo = SlNo + 1;

                //        General.Insert_Update_Delete("Insert into instrument_SlNo_Details (ItemId,InstrumentTypeId,SlNo,RefSCNId) Values (" + objVInspection.ItemId +
                //            "," + InstrumentTypeId + "," + SlNo +  ")");

                //    }
                //}
                // End of Jangannath 17/11/2020
            }
            else if (objVInspection.DcType == 2) //update for Dcincoming Table //Labour
            {
                // StoreId is 4 by default since we are adding to main store from labour store
                // IsRejRetrack is true by default 
                // IsShortClose is false by default 
                //if ((new_flag == false))
                //{
                //    objDCInwardsLSCN.DeleteLabourSCN((txtSCNId.Text).Trim(), SCNTable, Convert.ToInt32((cmbLabourGRNNo.Text.Trim())));
                //}
               // tQuery = "UPDATE DCIncoming SET SCNLabId=" + objVInspection.SCNId + ",SCNNo = '" + objVInspection.SCNId +
               // "',SCNDate='" + objVInspection.InsDate.ToString("yyyy/MM/dd hh:mm:ss") + "',PreparedBy= '" + objVInspection.InsBy + "',StoreId=" + 4 +
               // ",SCNRemarks='" + objVInspection.Remarks + "',CompanyId=" + Variabl.gCompanyId + ", IsRejRetrack = " + true + ",IsShortClose = " + false +
               //" WHERE DcId = " + General.Retrieve_Id("Select DcId from DcIncoming Where DcNo = '" + objVInspection.DcNo + "' and CustId=" + objVInspection.CustId);

               // General.Execute_Query(tQuery);
            }
            else if (objVInspection.DcType == 3) //update for SubConDcIncoming Table //Subcontract
            {

            }

            //tQuery = "INSERT INTO InwardInspection (Id,InsNo,InsDate,DcType,DcNo,DcDate,Qty,CustId,ItemId,InsBy,Remarks,AcceptedQty,RejectedQty,CompanyId,CreatedBy,CreatedOn," +
            //         "RangeFrom,RangeTo,InspectionType,AcceptQty,Note) VALUES " +
            //        "(" + objVInspection.Id + ",'" + objVInspection.InsNo + "','" + objVInspection.InsDate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVInspection.DcType + ",'" +
            //        objVInspection.DcNo + "','" + objVInspection.DcDate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVInspection.Qty + "," + objVInspection.CustId + "," + objVInspection.ItemId + "," + objVInspection.InsBy + ",'" + objVInspection.Remarks + "'," +
            //         objVInspection.AcceptedQty + "," + objVInspection.RejectedQty + "," + Variabl.gCompanyId + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") +
            //         "'," + objVInspection.RangeFrom + "," + objVInspection.RangeTo + "," + objVInspection.InspectionType + "," + objVInspection.AcceptQty + ",'" + objVInspection.Note + "')";

            tQuery = "INSERT INTO InwardInspection (InsNo,InsDate,DcType,DcNo,DcDate,Qty,CustId,ItemId,InsBy,Remarks,AcceptedQty,RejectedQty,CompanyId,CreatedBy,CreatedOn," +
                     "RangeFrom,RangeTo,InspectionType,AcceptQty,Note,BatchNo,ReWorkQty,CustWoRo,RMShapeSlNo) VALUES " +
                    "('" + objVInspection.InsNo + "','" + objVInspection.InsDate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVInspection.DcType + ",'" +
                    objVInspection.DcNo + "','" + objVInspection.DcDate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVInspection.Qty + "," + objVInspection.CustId + "," + objVInspection.ItemId + "," + objVInspection.InsBy + ",'" + objVInspection.Remarks + "'," +
                     objVInspection.AcceptedQty + "," + objVInspection.RejectedQty + "," + Variabl.gCompanyId + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") +
                     "'," + objVInspection.RangeFrom + "," + objVInspection.RangeTo + "," + objVInspection.InspectionType + "," + objVInspection.AcceptQty + ",'" + objVInspection.Note + 
                     "','" + objVInspection.BatchNo + "',"+objVInspection.ReWorkQty + ",'" + objVInspection.CustWoRo + "'," + objVInspection.RMShapeSlNo + ")";

            return (General.Execute_Query(tQuery));

            //End of update for SCN
        }

        public void SaveGridInspection(DataGridView dGridDetails, string tInspectionId, clsVInwardInspection objVInspection, bool new_flag,int invId)
        {

            // dRow.Cells["PartType"].Value
            string tQuery = "";
            int DcId=0;


            foreach (DataGridViewRow dRow in dGridDetails.Rows)
            {

                
                //tQuery = "INSERT INTO inwardinspectionsub (Id,SlNo,Characteristics,RequiredParameters,InstrumentUsed,HighTolerance,LowTolerance,InstrumentSlNo) VALUES " +
                //        "(" + tInspectionId + "," + dRow.Cells["SlNo"].Value + ",'" + dRow.Cells["Characteristics"].Value + "'," + dRow.Cells["RequiredParameters"].Value +
                //        "," + (dRow.Cells["InstrumentUsed"].Value==null?"0":dRow.Cells["InstrumentUsed"].Value) + "," + dRow.Cells["HighTolerance"].Value + "," + dRow.Cells["LowTolerance"].Value + "," +
                //        (dRow.Cells["InstrumentSlNo"].Value == null ? "0" : dRow.Cells["InstrumentSlNo"].Value) + ")";
                if (new_flag == true)
                {
                    tQuery = "INSERT INTO inwardinspectionsub (Id,SlNo,Characteristics,RequiredParameters,InstrumentId,HighTolerance,LowTolerance,InstrumentSlNoId) VALUES " +
                            "(LAST_INSERT_ID()," + dRow.Cells["SlNo"].Value + ",'" + dRow.Cells["Characteristics"].Value + "'," + dRow.Cells["RequiredParameters"].Value + "," +
                            dRow.Cells["InstrumentId"].Value + "," + (dRow.Cells["HighTolerance"].Value == null ? "0" : dRow.Cells["HighTolerance"].Value) + "," + 
                            (dRow.Cells["LowTolerance"].Value == null ? "0" : dRow.Cells["LowTolerance"].Value) + "," +
                            (dRow.Cells["InstrumentSlNoId"].Value == null ? "0" : dRow.Cells["InstrumentSlNoId"].Value) +  ")";
                }
                else
                {
                    tQuery = "INSERT INTO inwardinspectionsub (Id,SlNo,Characteristics,RequiredParameters,InstrumentId,HighTolerance,LowTolerance,InstrumentSlNoId) VALUES " +
                             "(" + tInspectionId + "," + dRow.Cells["SlNo"].Value + ",'" + dRow.Cells["Characteristics"].Value + "'," + dRow.Cells["RequiredParameters"].Value +
                            "," + dRow.Cells["InstrumentId"].Value + "," + (dRow.Cells["HighTolerance"].Value == null ? "0" : dRow.Cells["HighTolerance"].Value) + "," +
                            (dRow.Cells["LowTolerance"].Value == null ? "0" : dRow.Cells["LowTolerance"].Value) + "," +
                            (dRow.Cells["InstrumentSlNoId"].Value == null ? "0" : dRow.Cells["InstrumentSlNoId"].Value) + ")";

                }
                
               
               
                General.Execute_Query(tQuery);

                //tInspectionId = General.Get_New_Id("InwardInspection", "Id");
                //tInspectionId = (Convert.ToInt32(tInspectionId) - 1).ToString();

                //Jagannath 23/11/2020
                //Update Observed Values
                for (int i = 12; i <= dGridDetails.Columns.Count-1; i++)
                {
                    tQuery = "Update InwardInspectionSub Set " + dGridDetails.Columns[i].Name + "='" + dRow.Cells[dGridDetails.Columns[i].Name].Value + "' Where SlNo=" + dRow.Cells["SlNo"].Value +" and Id = " + tInspectionId  ;
                    General.Execute_Query(tQuery);
                }
                //End of Jagannath 23/11/2020


                //Update for SCN along with this inspection
                //if (objVInspection.DcType == 1)   //Purchase
                //{
                //    tQuery = "UPDATE PurchaseSub set SCNPurchaseId = " + objVInspection.SCNId + ", AccQty= " + objVInspection.AcceptedQty + ", RejQty =  " + objVInspection.RejectedQty +
                //            ", StkQty = " + objVInspection.AcceptedQty +
                //            " where InvId =" + General.Retrieve_Id("Select InvId from Purchase Where DcNo = '" + objVInspection.DcNo + "' and VendId=" + objVInspection.CustId) +
                //            " and ItemId=" + objVInspection.ItemId;
                //    General.Execute_Query(tQuery);

                //    DcId = General.Retrieve_Id("Select InvId from Purchase Where DcNo = '" + objVInspection.DcNo + "' and VendId=" + objVInspection.CustId);
                //    string PONo = General.Retrieve_Name("Select PoNo from Purchase where InvId = " + DcId);
                //    int POId = General.Retrieve_Id("Select PoId from  PurchPO where PoNo = '" + PONo + "'");
                //    double QtyToReci = General.Retrieve_Double("Select QtyToReci from PurchPOSub where PoId = " + POId + " ");
                //    //if (RejRetrack == true)
                //    //{

                //        double RejQtytoPO = QtyToReci + Convert.ToDouble(objVInspection.RejectedQty);
                //        General.Insert_Update_Delete("Update PurchPOSub set QtyToReci = " + RejQtytoPO + "   where PoId = " + POId + " ");
                //        General.Insert_Update_Delete("Update PurchPO set PoTally = 0 where PoId = " + POId + " ");

                //    //}

                    

                //}
                //else if (objVInspection.DcType == 2)  //Lab DC
                //{
                //    bool RejRetrack, ShortClose;
                //    tQuery = "UPDATE DCIncomingSub set SCNLabId = " + objVInspection.SCNId + ", AccpQty= " + objVInspection.AcceptedQty + ", RejQty =  " + 
                //        objVInspection.RejectedQty + ", StkQty = " + objVInspection.AcceptedQty + ", QtyConv = " + objVInspection.AcceptedQty + ",RejRowRem = '' where DcId =" + 
                //        General.Retrieve_Id("Select DcId from DcIncoming Where DcNo = '" + objVInspection.DcNo + "' and CustId=" + objVInspection.CustId) + " and ItemIdIN=" + 
                //        objVInspection.ItemId;
                //    General.Execute_Query(tQuery);

                //    //RejRetrack = Convert.ToBoolean(General.Retrieve_Name("Select IsRejRetrack from DcIncoming where SCNLabId = " + tSCNId + ""));
                //    //ShortClose = Convert.ToBoolean(General.Retrieve_Name("Select IsShortClose from DcIncoming where SCNLabId = " + tSCNId + ""));
                //    RejRetrack = true;  //set to true by default since we are updating from inspection
                //    ShortClose = false;  //set to false by default since we are updating from inspection
                //    DcId = General.Retrieve_Id("Select DcId from DcIncoming Where DcNo = '" + objVInspection.DcNo + "' and CustId=" + objVInspection.CustId);
                //    string PONo = General.Retrieve_Name("Select PoNo from DcIncoming where DcId = " + DcId);
                //    int POId = General.Retrieve_Id("Select PoId from  LabPO where PoNo = '" + PONo + "'");
                //    double QtyToReci = General.Retrieve_Double("Select QtyToReci from LabPOSub where PoId = " + POId + " ");
                //    if (RejRetrack == true)
                //    {

                //        double RejQtytoPO = QtyToReci + Convert.ToDouble(objVInspection.RejectedQty);
                //        General.Insert_Update_Delete("Update LabPOSub set QtyToReci = " + RejQtytoPO + "   where PoId = " + POId + " ");
                //        General.Insert_Update_Delete("Update LabPO set PoTallyR = 0 where PoId = " + POId + " ");

                //    }

                //    //General.Execute_Query(tQuery);
                //}
                //else if (objVInspection.DcType == 3)
                //{

                //}
                //End of Update for SCN
            }

            // Use LAST_INSERT_ID() for new records, otherwise use passed tInspectionId
            string inspectionIdToUse = new_flag ? "LAST_INSERT_ID()" : tInspectionId;

            if (objVInspection.DcType == 1)
            {
                if (General.Retrieve_Id(" select CategoryCode from category where CategoryName Like '%COMPONENT%'") == General.Retrieve_Id(" select distinct(CategoryCode) from  item where ItemId = " + objVInspection.ItemId + ""))
                {

                    int RawMaterialId = General.Retrieve_Id("select ItemId from  purchasesub  where InvId = " + invId + " and ForPartId = " + objVInspection.ItemId + "   and BatchNo = '" + objVInspection.BatchNo + "'    ");

                    General.Insert_Update_Delete("Update purchasesub set InwardInspectionId = " + inspectionIdToUse + " where InvId = " + invId + " and ItemId = " + RawMaterialId + " and ForPartId = " + objVInspection.ItemId + " and BatchNo = '" + objVInspection.BatchNo + "'     ");
                }
                else
                {
                    General.Insert_Update_Delete("Update purchasesub set InwardInspectionId = " + inspectionIdToUse + " where InvId = " + invId + " and ItemId = " + objVInspection.ItemId + " ");
                }

                //update_stk_in_StoreAddSub_StoreIss_for_Purchase(objVInspection.SCNId, new_flag, objVInspection, DcId);
                //Create_stk_in_StoreAdd_for_Purchase(objVInspection.SCNId, new_flag, objVInspection, DcId);
            }
            else if (objVInspection.DcType == 2)  //Labour
            {
                if(objVInspection.CustWoRo == "")
                {
                    objVInspection.CustWoRo = "0";
                }
                General.Insert_Update_Delete("Update dcincomingsub set InwardInspectionId = " + inspectionIdToUse + " where DcId = " + invId + " and ForPartId = " + objVInspection.ItemId + " and BatchNo = '" + objVInspection.BatchNo + "' and CustomerWONo = '" + objVInspection.CustWoRo + "'   ");

                //update_stk_in_StoreAddSub_StoreIss_for_Labour(objVInspection.SCNId, new_flag, objVInspection, DcId);
                //    Create_stk_in_StoreAdd_for_Labour( objVInspection.SCNId, new_flag,objVInspection,DcId);
            }
            //else if (objVInspection.DcType == 3)
            //{

            //}
        }

        public bool CountInspectionDetails()
        {
            string tQuery = "";
            tQuery = "Select Count(*) as tCount from inwardinspection where CompanyId = " + Variabl.gCompanyId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        //public bool CountQuotationDetailsGrid()
        //{
        //    string tQuery = "";
        //    tQuery = "Select Count(*) as tCount from quotesub where SlNo = " + Variabl.gGridSlNo + "";
        //    MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //    DataTable table = new DataTable();
        //    adapter.Fill(table);

        //    if (table.Rows[0]["tCount"].ToString() == "0")
        //    {
        //        return false;
        //    }
        //    else
        //    {
        //        return true;
        //    }
        //}

        public clsVInwardInspection GetInspection(string tInspectionId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";
            tQuery = "select * from InwardInspection where Id = " + tInspectionId + " ";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            clsVInwardInspection objVInspection = new clsVInwardInspection();
            objVInspection.Id = Convert.ToInt32(table.Rows[0]["Id"].ToString());
            objVInspection.InsNo = table.Rows[0]["InsNo"].ToString();
            objVInspection.InsDate = Convert.ToDateTime(table.Rows[0]["InsDate"].ToString());
            objVInspection.DcType = Convert.ToInt32(table.Rows[0]["DcType"].ToString());
            objVInspection.DcNo = table.Rows[0]["DCNo"].ToString();
            objVInspection.Qty = Convert.ToDouble(table.Rows[0]["Qty"].ToString());
            objVInspection.CustId = Convert.ToInt32( table.Rows[0]["CustId"].ToString());
            objVInspection.ItemId = Convert.ToInt32(table.Rows[0]["ItemId"].ToString());
            objVInspection.InsBy = Convert.ToInt32(table.Rows[0]["InsBy"].ToString());
            objVInspection.Remarks = table.Rows[0]["Remarks"].ToString();
            objVInspection.Note = table.Rows[0]["Note"].ToString();
            objVInspection.AcceptedQty = Convert.ToDouble(table.Rows[0]["AcceptedQty"]);
            objVInspection.RejectedQty = Convert.ToDouble(table.Rows[0]["RejectedQty"]);
            objVInspection.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
            objVInspection.RangeFrom = Convert.ToInt32(table.Rows[0]["RangeFrom"].ToString());
            objVInspection.RangeTo = Convert.ToInt32(table.Rows[0]["RangeTo"].ToString());
            objVInspection.InspectionType = Convert.ToInt32(table.Rows[0]["InspectionType"].ToString());
            objVInspection.AcceptQty =Convert.ToInt32( Convert.ToBoolean(table.Rows[0]["AcceptQty"].ToString()));
            objVInspection.BatchNo = table.Rows[0]["BatchNo"].ToString();
            objVInspection.ReWorkQty = Convert.ToDouble(table.Rows[0]["ReWorkQty"]);
            objVInspection.CustWoRo = table.Rows[0]["CustWoRo"].ToString();
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVInspection.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVInspection.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVInspection.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVInspection.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }
            objVInspection.RMShapeSlNo = Convert.ToInt32(table.Rows[0]["RMShapeSlNo"].ToString());
            return objVInspection;
        }

        public DataTable GetGridInspection(string tInspecionId)
        {           
            string tQuery = "";
            tQuery = "select * from InwardInspectionsub where Id = " + tInspecionId + " Order by SlNo";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);           
            return table;
        }

        public DataTable LoadDrwCodeDescriptionDetls(string tPartNo)
        {
            if(Variabl.gItemMaster==true)
            {
            // TO LOAD ALL ITEMS FROM Item  MASTER TABLE//PRASHANT
                string tQuery = "";
                DataTable table = new DataTable();
                MySqlDataAdapter adapter = new MySqlDataAdapter();
                tQuery = "select ItemCode,ItemName from Item where ItemId=" + tPartNo + "";
                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                adapter.Fill(table);
                return table;
            }
            else
            { 

            // TO LOAD ALL ITEMS FROM Enquiryitem  MASTER TABLE//PRASHANT
            string tQuery = "";
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            tQuery = "select ItemCode,ItemName from Enquiryitem  where ItemId=" + tPartNo + "";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);
            return table;
            }
        }


        public void LoadCustomer(TextBox txtCustomerId, ComboBox cboCustomerName)
        {
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();
            tQuery = "select CustName from Customer where CustId= " + txtCustomerId.Text + "";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);
            cboCustomerName.DataSource = table;
            cboCustomerName.DisplayMember = "CustName";
            
        }

        public bool UpdateInspection(clsVInwardInspection objVInspection)
        {
            
            string tQuery = "";
            tQuery = "UPDATE InwardInspection SET InsNo= '" + objVInspection.InsNo + "',InsDate='" + objVInspection.InsDate.ToString("yyyy/MM/dd hh:mm:ss") + 
                "',DcType= " + objVInspection.DcType +
                     ",DCNo = '" + objVInspection.DcNo + "',DcDate='" + objVInspection.DcDate.ToString("yyyy/MM/dd hh:mm:ss") + "',Qty=" + objVInspection.Qty + 
                     ",CustId=" + Convert.ToInt32(objVInspection.CustId) + ",ItemId = " + objVInspection.ItemId + "" +
                     ",InsBy= " + objVInspection.InsBy + ",Remarks= '" + objVInspection.Remarks + "',AcceptedQty= " + objVInspection.AcceptedQty + 
                     ",RejectedQty= " + objVInspection.RejectedQty +
                     ",CompanyId= " + Variabl.gCompanyId + ",ModifiedBy= " + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") +
                     "',RangeFrom=" + objVInspection.RangeFrom + ",RangeTo=" + objVInspection.RangeTo + ",InspectionType=" + objVInspection.InspectionType +
                     ",AcceptQty=" + objVInspection.AcceptQty + ",Note='" + objVInspection.Note + "',BatchNo ='" + objVInspection.BatchNo + "',ReWorkQty= " + objVInspection.ReWorkQty + 
                     ",CustWoRo = '"+ objVInspection.CustWoRo + "',RMShapeSlNo = " + objVInspection.RMShapeSlNo + " Where Id = " + objVInspection.Id;

            return (General.Execute_Query(tQuery));
        }

        public bool DeleteInspecion(string tId, DataTable tTable)
        {
            string tQuery = "";
            string tQuery1 = "";



            tQuery = " delete from InwardInspectionSub where Id = " + tId;
            General.Execute_Query(tQuery);


            tQuery1 = " delete from InwardInspection where Id = " + tId + "";
            return (General.Execute_Query(tQuery1));
        }

        

      
        public DataTable LoadItemCodeName(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }



        private void update_stk_in_StoreAddSub_StoreIss_for_Labour(int tSCNId, bool new_flag, clsVInwardInspection objVInspection,int DcId)
        {

            string tQuery = "";
            DataTable table = null;
            int ItemId = 0;
            string tmpstr = "";
            int new_storIss_id = 0;
            DataTable table1 = null;
            int tmpStoreAddId = 0;
            double CurrQty = 0;
            string IDsStr = "";
            clsVDCInwardsLSCN objVDCInwardsLSCN = new clsVDCInwardsLSCN();


            //    'NOTE: THE TRACK OF UPDATING OR REDUCING THE QTY IN StoreAddSub is stored in 2 places as follows (i.e StoreAddId and QTY)
            //    '       In DCINVSUB table and STOREISSSUB table also
            //    '       In future we can avoid storing the data in DCINVSUB
            //    '       but also corresponding changes has to be made in update_dele_in_StoreAddSub_StoreIss also i.e there also remove the DCINVSUB

            //    '++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
            //    'code to create a new record in StoreIss table and also in StoreIssSub table
            //    'w.r.to each row in dgridDetails in frmDC
            //    'corresponding rows will be created in StoreIssSub
            //    'and their tracks in terms of  StoreAddId and Qty also stored in StoreIssSub table trak field

            int storIssId = 0;
            storIssId = General.Retrieve_Id("Select StoreIssueId from DCIncoming where SCNLabId= " + tSCNId + "");
            if (new_flag == true || storIssId != 0)
            {
                new_storIss_id = add_New_rec_StoreIss_for_Labour(tSCNId);
                General.Insert_Update_Delete("Update DCIncoming set StoreIssueId = " + new_storIss_id + " where SCNLabId = " + tSCNId + " ");
                //foreach (DataGridViewRow dRow in tTable.Rows)
                //{

                    double IssQty = objVInspection.AcceptedQty +objVInspection.RejectedQty;
                    //slno hardcoded for 1
                    tQuery = " Insert into StoreIssSub (Id,SlNo,ItemId,IssQty,BatchNo,WONo) values (" + new_storIss_id + ", " + 1 +
                        "," + objVInspection.ItemId + "," + IssQty + ",'" + General.Retrieve_Name("Select BatchNo from DcIncomingSub Where DcId=" + DcId + " and ItemIdIn = " + objVInspection.ItemId) + 
                        "','" + General.Retrieve_Name("Select WONo from DcIncomingSub Where DcId=" + DcId + " and ItemIdIn = " + objVInspection.ItemId) + "')";
                    General.Execute_Query(tQuery);
                //}



                //'code to update the stock ie reduce it in StoreAdd and StoreAddSub

                tmpStoreAddId = General.Retrieve_Id("select tmpStoreAddID from DCIncoming where SCNLabId= " + tSCNId + " "); //using this particular tmpStoreAddId (stored by Purchase GRN)  is used to reduce the stock when that particular GRNId is Selected
                //foreach (DataGridViewRow dRow in tTable.Rows)
                //{
                    ItemId = Convert.ToInt32(objVInspection.ItemId);


                // ============This statment has to be considered in future
                //  when user types the follg sum(col 5 + col 6) qty if lesser than Qty (available in GRN) then
                // remaining will be always in the store as Pending
                //so in  future this can be altered as           curr_Qty = Val(msflex.TextMatrix(i, 4))  'Qty received from GRN
                CurrQty = Convert.ToDouble(objVInspection.AcceptedQty) + Convert.ToDouble(objVInspection.RejectedQty); //+ Convert.ToDouble(dRow.Cells["RewQty"].Value);
                    IDsStr = "";
                    // USE THE TABLE StoreAddSub for deduction of stock
                    // =============================COMMON StoreAddId DEDUCTION==================================================
                    //the following code will generate the recordset in common where the balqty is available
                    //so this will not take the Particular tmpStoreAddId of the Purchase GRN
                    //t_rs.Open "select balqty,Id,trak from StoreAddSUB where id in (select id from StoreAdd where storeid=" & m_currStoreId & ") and ItemId=" & ItemId & " and Balqty>0 order by Id", clsobj.dbconnection, adOpenDynamic, adLockOptimistic

                    //=============================PARTICULAR StoreAddId DEDUCTION==============================================
                    //so we take the particular tmpStoreAddId of the Purchase-GRN data i.e (from Purchase Table)
                    //i.e using this particular tmpStoreAddId (stored by Purchase GRN screen)  is used to reduce the stock when user selects a particular GRNId from StoreCreditNote-Purchase screen
                    //t_rs.Open "select balqty,Id,trak from StoreAddSUB where id =" & tmpStoreAddId & " and ItemId=" & ItemId & " and Balqty>0", clsobj.dbconnection, adOpenDynamic, adLockOptimistic
                    table = General.Get_DBRec_Details("Select BalQty,Id,trak from StoreAddSub where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0");
                if (table.Rows.Count == 0)
                {
                    if (CurrQty > 0)
                    {
                        if (CurrQty > Convert.ToDouble(table.Rows[0]["BalQty"]))
                        {
                            if (IDsStr != "")
                            {
                                IDsStr = IDsStr + "," + Convert.ToString(table.Rows[0]["Id"]) + "," + Convert.ToString(table.Rows[0]["BalQty"]) + ",";
                            }
                            else
                            {
                                IDsStr = Convert.ToString(table.Rows[0]["Id"]) + "," + Convert.ToString(table.Rows[0]["BalQty"]);
                            }

                            CurrQty = CurrQty - Convert.ToDouble(table.Rows[0]["BalQty"]);
                            //'IN FUTURE IF THIS IS NOT FRUITFUL DELETE ==== issue data track is stored in Stock transfer records in order to retrieve the history of any Stock record for eg purchase bill history
                            if (table.Rows[0]["trak"] != null)
                            {
                                string track = Convert.ToString(table.Rows[0]["trak"]) + "," + new_storIss_id + "," + Convert.ToString(table.Rows[0]["BalQty"]);
                                General.Insert_Update_Delete("Update StoreAddSub set trak = '" + track + "' where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0");// and Balqty>0

                            }
                            else
                            {
                                string track = new_storIss_id + "," + Convert.ToString(table.Rows[0]["BalQty"]);
                                General.Insert_Update_Delete("Update StoreAddSub set trak = '" + track + "' where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0");// and Balqty>0
                            }
                            General.Insert_Update_Delete("Update StoreAddSub set BalQty = 0 where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0 ");//and Balqty>0
                        }
                        else
                        {
                            if (IDsStr != "")
                            {
                                IDsStr = IDsStr + "," + Convert.ToString(table.Rows[0]["Id"]) + "," + CurrQty + ",";
                            }
                            else
                            {
                                IDsStr = Convert.ToString(table.Rows[0]["Id"]) + "," + Convert.ToString(table.Rows[0]["BalQty"]);
                            }
                            // IDsStr = IDsStr + "," + Convert.ToString(table.Rows[0]["Id"]) + "," + CurrQty + ",";
                            double BalQty = Convert.ToDouble(table.Rows[0]["BalQty"]) - CurrQty;
                            General.Insert_Update_Delete("Update StoreAddSub set BalQty =" + BalQty + " where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0");// and Balqty>0
                            if (table.Rows[0]["trak"] != null)
                            {
                                string track = Convert.ToString(table.Rows[0]["trak"]) + "," + new_storIss_id + "," + CurrQty;
                                General.Insert_Update_Delete("Update StoreAddSub set trak = '" + track + "' where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0 ");//and Balqty>0

                            }
                            else
                            {
                                string track = new_storIss_id + "," + CurrQty;
                                General.Insert_Update_Delete("Update StoreAddSub set trak = '" + track + "' where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0");// and Balqty>0
                            }
                            CurrQty = 0;
                        }
                    }
                }
                    //code to update the same idsStr in StockIssSub table for eachRow
                    if (IDsStr != "")
                    {
                        General.Insert_Update_Delete("Update StoreIssSub set trak = '" + IDsStr.Substring(0, IDsStr.Length - 1) + "' where Id=" + new_storIss_id + " and ItemId=" + ItemId);
                    }
                    IDsStr = "";

                //}  //End of for loop
            }
        }

        private int add_New_rec_StoreIss_for_Labour(int tSCNId)
        {
            string tQuery = "";
            int REC_NO = 0;
            DateTime now = DateTime.Now;
            //clsVDCInwardsLSCN objVDCInwardsLSCN = new clsVDCInwardsLSCN();
            DataTable table = General.Get_DBRec_Details("Select * from DCIncoming  where SCNLabId  = " + tSCNId + "");

            REC_NO = add_rec_to_Tabl_AutoCITI_for_Labour();//StoreId
            tQuery = "Insert INTO StoreIss (Id, DOI,TI,StoreIssId,ToWhom,RemAny) values (" + REC_NO +
                      ",'" + now.ToString("yyyy/MM/dd hh:mm:ss") + "', 11," + table.Rows[0]["tmpStoreId"] +
                      ",'" + table.Rows[0]["CustId"] + "', '" + table.Rows[0]["SCNRemarks"] + "')";


            General.Execute_Query(tQuery);

            return REC_NO;
        }

        private int add_rec_to_Tabl_AutoCITI_for_Labour()
        {

            string tQuery = "";
            tQuery = "INSERT INTO AutoCITI (TopicTI) VALUES (" + 11 + ")"; //'for StoreCreditNote-Purchase  i.e StoreIssue Part

            General.Execute_Query(tQuery);


            return General.Retrieve_Id("select Max(CurrNo) from AutoCITI where TopicTI=11");
        }

        private void Create_stk_in_StoreAdd_for_Labour(int tSCNId, bool new_flag, clsVInwardInspection objVInspection, int DcId)
        {
            //NOTE:  stock : TS=1 ---> Production(StoreAdd)       Issue : TI=1 ---> Matl. Issue Note
            //              TS=2 ---> Purchase                      TI=2 ---> Sales
            //             TS=3 ---> SubCon In                     TI=3 ---> SubCon-Out
            //             TS=4 ---> Labour In                     TI=4 ---> Labour-Out
            //                                                      TI=5--->ToolCrib
            //==========================================================================================
            string tQuery = "";
            DataTable table = null;
            int newStoreAddId = 0;
            int StoreAddId = 0;
            int ItemId = 0;
            clsVDCInwardsLSCN objVDCInwardsLSCN = new clsVDCInwardsLSCN();
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
            //code to create a new record in StoreAdd Table and also in StoreAddSub table
            //w.r.to each row in msflex in frmDC
            //corresponding rows in this purchase screen will be created in StoreAddSub

            //during modification we have to check, during the saving(new) of this record whether stock option is true or not, just by checking StoreAddId in DcIncoming

            StoreAddId = General.Retrieve_Id("select StoreAddId from DCIncoming where SCNLabId=" + tSCNId + "");

            if (new_flag == true || StoreAddId != 0)
            {
                newStoreAddId = add_New_rec_StoreAdd_for_Labour(tSCNId);
                //clsobj.update_rec ("update Purchase set StoreAddId=" & new_StoreAdd_Id & " where SCNPurchId=" & Val(txtId))

                General.Insert_Update_Delete("Update DCIncoming set StoreAddId = " + newStoreAddId + " where SCNLabId = " + tSCNId + " ");
                //foreach (DataGridViewRow dRow in tTable.Rows)
                //{

                    //String MeasureUnit = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId= " + dRow.Cells["ItemId"].Value);
                    //string PurchaseUnit = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId= " + dRow.Cells["ItemId"].Value);

                    // If clsobj.Retrieve_Name("Select MeasureUnit from Item Where ItemId= " & ItemId) <> clsobj.Retrieve_Name("Select PurchaseUnit from Item Where ItemId= " & ItemId) Then
                    //.Fields("Rate") = clsobj.Retrieve_Id("Select AltRate from Item Where ItemId= " & ItemId)
                    //Else
                    //.Fields("Rate") = clsobj.Retrieve_Id("Select Rate from StoreAddSub Where ItemId = " & ItemId & " and Id in(Select Id from StoreAdd Where AddNo = '" & cmbPurchGRNId.Text & "' and TS=2)") 'clsobj.Retrieve_Id("select rate from Item where itemcode='" & Replace(Trim(msflex.TextMatrix(i, 1)), "'", "''") & "'")
                    //End If


                    //int DcId = General.Retrieve_Id("Select DcId from DcIncoming Where DcNo = '" + objVInspection.DcNo + " and CustId=" + objVInspection.CustId);
                    Double Rate = General.Retrieve_Double("Select Rate from StoreAddSub where ItemId = " + objVInspection.ItemId + " and Id = (Select tmpStoreAddID from DCIncoming where DcId = " + DcId + ")");
                    // Sl No Hard Code for 1
                    tQuery = " Insert into StoreAddSub (Id,SlNo,ItemId,Qty,Rate,BalQty,BatchNo,WONo) values (" + newStoreAddId + ", " + 1 +
                            "," + objVInspection.ItemId + "," + objVInspection.AcceptedQty + "," + Rate + "," + objVInspection.AcceptedQty + ",'" + General.Retrieve_Name("Select BatchNo from DcIncomingSub Where DcId=" + DcId + " and ItemIdIn = " + objVInspection.ItemId) +
                            "','" + General.Retrieve_Name("Select WONo from DcIncomingSub Where DcId=" + DcId + " and ItemIdIn = " + objVInspection.ItemId) + "')";
                    General.Execute_Query(tQuery);
                    //   'To add the Rew Item

                    //if (Convert.ToDouble(objVInspection.RejectedQty) > 0)
                    //{
                    //    string tQuery1 = "";
                    //    double Rate1 = General.Retrieve_Id("select Rate from Item where ItemId=" + objVInspection.ItemId);
                    //    tQuery1 = tQuery = " Insert into StoreAddSub (Id,SlNo,ItemId,Qty,BalQty,Rate) values (" + newStoreAddId + ", " + dRow.Cells["SlNo"].Value +
                    //    "+1," + objVInspection.ItemId + "," + objVInspection.RejectedQty + "," + objVInspection.RejectedQty + "," + Rate1 + ")";
                    //    General.Execute_Query(tQuery);
                    //}

                    // 'To add the Rej Item
                    if (Convert.ToDouble(objVInspection.RejectedQty) > 0)
                    {
                        string tQuery1 = "";
                        double Rate2 = General.Retrieve_Double("select Rate from Item where ItemId=" + objVInspection.ItemId);
                    //SlNo Hard Code for 1
                        tQuery1 = tQuery = " Insert into StoreAddSub (Id,SlNo,ItemId,Qty,BalQty,Rate) values (" + newStoreAddId + ", " + 1 +
                        "," + objVInspection.ItemId + "," + objVInspection.RejectedQty + "," + objVInspection.RejectedQty + "," + Rate2 + ")";
                        General.Execute_Query(tQuery);
                    }
                //}
            }
        }

        private int add_New_rec_StoreAdd_for_Labour(int tSCNId)
        {
            DataTable table = General.Get_DBRec_Details("Select * from DCIncoming  where SCNLabId  = " + tSCNId + "");


            // clsVDCInwardsLSCN objVDCInwardsLSCN = new clsVDCInwardsLSCN();
            string tQuery = "";
            DateTime now = DateTime.Now;
            int REC_NO = 0;
            REC_NO = add_rec_to_Tabl_AutoCITS_for_Labour();
            tQuery = "INSERT INTO StoreAdd (Id,STNdate,TS,StoreId,PrepBy,RemAny,ADDNo) VALUES " +
                 "(" + REC_NO + ",'" + now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + 11 + "," + table.Rows[0]["StoreId"] +
                 ",'" + table.Rows[0]["PreparedBy"] + "', '" + table.Rows[0]["SCNRemarks"] + "'," + tSCNId + ")";


            General.Execute_Query(tQuery);

            return REC_NO;

        }

        private int add_rec_to_Tabl_AutoCITS_for_Labour()
        {

            string tQuery = "";
            tQuery = "INSERT INTO AutoCITS (TopicTS) VALUES (" + 11 + ")"; //for Inter-Store Transfer - code for CI (To Store)

            General.Execute_Query(tQuery);


            return General.Retrieve_Id("select Max(CurrNo) from AutoCITS where TopicTS=11");
        }



        private void update_stk_in_StoreAddSub_StoreIss_for_Purchase(int tSCNId, bool new_flag, clsVInwardInspection objVInspection, int DcId)
        {
            //    '============================================================================================
            //    '       VERY IMPORTANT : the stock is reduced from the storeId stored in   'm_currStoreId'
            //    '============================================================================================

            //'    NOTE:  stock : TS=1 ---> Production(StoreAdd)       Issue : TI=1 ---> Matl. Issue Note
            //'                   TS=2 ---> Purchase                      TI=2 ---> Sales
            //'                   TS=3 ---> SubCon In                     TI=3 ---> SubCon-Out
            //'                   TS=4 ---> Labour In                     TI=4 ---> Labour-Out
            //'                                                           TI=5--->ToolCrib
            //'           =====================================================================================

            string tQuery = "";
            DataTable table = null;
            int ItemId = 0;
            string tmpstr = "";
            int new_storIss_id = 0;
            DataTable table1 = null;
            int tmpStoreAddId = 0;
            double CurrQty = 0;
            string IDsStr = "";
            clsVPurchaseSCN objVPurchaseSCN = new clsVPurchaseSCN();


            //    'NOTE: THE TRACK OF UPDATING OR REDUCING THE QTY IN StoreAddSub is stored in 2 places as follows (i.e StoreAddId and QTY)
            //    '       In DCINVSUB table and STOREISSSUB table also
            //    '       In future we can avoid storing the data in DCINVSUB
            //    '       but also corresponding changes has to be made in update_dele_in_StoreAddSub_StoreIss also i.e there also remove the DCINVSUB

            //    '++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
            //    'code to create a new record in StoreIss table and also in StoreIssSub table
            //    'w.r.to each row in dgridDetails in frmDC
            //    'corresponding rows will be created in StoreIssSub
            //    'and their tracks in terms of  StoreAddId and Qty also stored in StoreIssSub table trak field

            int storIssId = 0;
            storIssId = General.Retrieve_Id("Select StoreIssueId from Purchase where SCNPurchaseId= " + tSCNId + "");
            if (new_flag == true || storIssId != 0)
            {
                new_storIss_id = add_New_rec_StoreIss_for_Purchase(tSCNId);
                General.Insert_Update_Delete("Update Purchase set StoreIssueId = " + new_storIss_id + " where SCNPurchaseId = " + tSCNId + " ");
                //foreach (DataGridViewRow dRow in tTable.Rows)
                //{

                double IssQty = objVInspection.AcceptedQty + objVInspection.RejectedQty;
                //slno hardcoded for 1
                tQuery = " Insert into StoreIssSub (Id,SlNo,ItemId,IssQty,BatchNo) values (" + new_storIss_id + ", " + 1 +
                    "," + objVInspection.ItemId + "," + IssQty + ",'" +
                    General.Retrieve_Name("Select BatchNo from PurchaseSub Where InvId=" + DcId + " and ItemId = " + objVInspection.ItemId) + "')";
                General.Execute_Query(tQuery);
                //}



                //'code to update the stock ie reduce it in StoreAdd and StoreAddSub

                tmpStoreAddId = General.Retrieve_Id("select STNId from Purchase where SCNPurchaseId= " + tSCNId + " "); //using this particular tmpStoreAddId (stored by Purchase GRN)  is used to reduce the stock when that particular GRNId is Selected
                //foreach (DataGridViewRow dRow in tTable.Rows)
                //{
                ItemId = Convert.ToInt32(objVInspection.ItemId);


                // ============This statment has to be considered in future
                //  when user types the follg sum(col 5 + col 6) qty if lesser than Qty (available in GRN) then
                // remaining will be always in the store as Pending
                //so in  future this can be altered as           curr_Qty = Val(msflex.TextMatrix(i, 4))  'Qty received from GRN
                CurrQty = Convert.ToDouble(objVInspection.AcceptedQty) + Convert.ToDouble(objVInspection.RejectedQty); //+ Convert.ToDouble(dRow.Cells["RewQty"].Value);
                IDsStr = "";
                // USE THE TABLE StoreAddSub for deduction of stock
                // =============================COMMON StoreAddId DEDUCTION==================================================
                //the following code will generate the recordset in common where the balqty is available
                //so this will not take the Particular tmpStoreAddId of the Purchase GRN
                //t_rs.Open "select balqty,Id,trak from StoreAddSUB where id in (select id from StoreAdd where storeid=" & m_currStoreId & ") and ItemId=" & ItemId & " and Balqty>0 order by Id", clsobj.dbconnection, adOpenDynamic, adLockOptimistic

                //=============================PARTICULAR StoreAddId DEDUCTION==============================================
                //so we take the particular tmpStoreAddId of the Purchase-GRN data i.e (from Purchase Table)
                //i.e using this particular tmpStoreAddId (stored by Purchase GRN screen)  is used to reduce the stock when user selects a particular GRNId from StoreCreditNote-Purchase screen
                //t_rs.Open "select balqty,Id,trak from StoreAddSUB where id =" & tmpStoreAddId & " and ItemId=" & ItemId & " and Balqty>0", clsobj.dbconnection, adOpenDynamic, adLockOptimistic
                table = General.Get_DBRec_Details("Select BalQty,Id,trak from StoreAddSub where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0");

                if (table.Rows.Count > 0)
                { 

                if (CurrQty > 0)
                {
                    if (CurrQty > Convert.ToDouble(table.Rows[0]["BalQty"]))
                    {
                        if (IDsStr != "")
                        {
                            IDsStr = IDsStr + "," + Convert.ToString(table.Rows[0]["Id"]) + "," + Convert.ToString(table.Rows[0]["BalQty"]) + ",";
                        }
                        else
                        {
                            IDsStr = Convert.ToString(table.Rows[0]["Id"]) + "," + Convert.ToString(table.Rows[0]["BalQty"]);
                        }

                        CurrQty = CurrQty - Convert.ToDouble(table.Rows[0]["BalQty"]);
                        //'IN FUTURE IF THIS IS NOT FRUITFUL DELETE ==== issue data track is stored in Stock transfer records in order to retrieve the history of any Stock record for eg purchase bill history
                        if (table.Rows[0]["trak"] != null)
                        {
                            string track = Convert.ToString(table.Rows[0]["trak"]) + "," + new_storIss_id + "," + Convert.ToString(table.Rows[0]["BalQty"]);
                            General.Insert_Update_Delete("Update StoreAddSub set trak = '" + track + "' where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0");// and Balqty>0

                        }
                        else
                        {
                            string track = new_storIss_id + "," + Convert.ToString(table.Rows[0]["BalQty"]);
                            General.Insert_Update_Delete("Update StoreAddSub set trak = '" + track + "' where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0");// and Balqty>0
                        }
                        General.Insert_Update_Delete("Update StoreAddSub set BalQty = 0 where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0 ");//and Balqty>0
                    }
                    else
                    {
                        if (IDsStr != "")
                        {
                            IDsStr = IDsStr + "," + Convert.ToString(table.Rows[0]["Id"]) + "," + CurrQty + ",";
                        }
                        else
                        {
                            IDsStr = Convert.ToString(table.Rows[0]["Id"]) + "," + Convert.ToString(table.Rows[0]["BalQty"]);
                        }
                        // IDsStr = IDsStr + "," + Convert.ToString(table.Rows[0]["Id"]) + "," + CurrQty + ",";
                        double BalQty = Convert.ToDouble(table.Rows[0]["BalQty"]) - CurrQty;
                        General.Insert_Update_Delete("Update StoreAddSub set BalQty =" + BalQty + " where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0");// and Balqty>0
                        if (table.Rows[0]["trak"] != null)
                        {
                            string track = Convert.ToString(table.Rows[0]["trak"]) + "," + new_storIss_id + "," + CurrQty;
                            General.Insert_Update_Delete("Update StoreAddSub set trak = '" + track + "' where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0 ");//and Balqty>0

                        }
                        else
                        {
                            string track = new_storIss_id + "," + CurrQty;
                            General.Insert_Update_Delete("Update StoreAddSub set trak = '" + track + "' where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0");// and Balqty>0
                        }
                        CurrQty = 0;
                    }
                }
            }
                //code to update the same idsStr in StockIssSub table for eachRow
                if (IDsStr != "")
                {
                    General.Insert_Update_Delete("Update StoreIssSub set trak = '" + IDsStr.Substring(0, IDsStr.Length - 1) + "' where Id=" + new_storIss_id + " and ItemId=" + ItemId);
                }
                IDsStr = "";

                //}  //End of for loop
            }
        }



        private int add_New_rec_StoreIss_for_Purchase(int tSCNId)
        {
            string tQuery = "";
            int REC_NO = 0;
            DateTime now = DateTime.Now;
            //clsVDCInwardsLSCN objVDCInwardsLSCN = new clsVDCInwardsLSCN();
            DataTable table = General.Get_DBRec_Details("Select * from Purchase  where SCNPurchaseId  = " + tSCNId + "");

            REC_NO = add_rec_to_Tabl_AutoCITI_for_Purchase();//StoreId
            tQuery = "Insert INTO StoreIss (Id, DOI,TI,StoreIssId,IssNo) values (" + REC_NO +
                      ",'" + now.ToString("yyyy/MM/dd hh:mm:ss") + "', 10," + table.Rows[0]["tmpStoreId"] + ",'" + tSCNId +  "')";


            General.Execute_Query(tQuery);

            return REC_NO;
        }


        private int add_rec_to_Tabl_AutoCITI_for_Purchase()
        {

            string tQuery = "";
            tQuery = "INSERT INTO AutoCITI (TopicTI) VALUES (" + 10 + ")"; //'for StoreCreditNote-Purchase  i.e StoreIssue Part

            General.Execute_Query(tQuery);


            return General.Retrieve_Id("select Max(CurrNo) from AutoCITI where TopicTI=10");
        }



        private void Create_stk_in_StoreAdd_for_Purchase(int tSCNId, bool new_flag, clsVInwardInspection objVInspection, int DcId)
        {
            //NOTE:  stock : TS=1 ---> Production(StoreAdd)       Issue : TI=1 ---> Matl. Issue Note
            //              TS=2 ---> Purchase                      TI=2 ---> Sales
            //             TS=3 ---> SubCon In                     TI=3 ---> SubCon-Out
            //             TS=4 ---> Labour In                     TI=4 ---> Labour-Out
            //                                                      TI=5--->ToolCrib
            //==========================================================================================
            string tQuery = "";
            DataTable table = null;
            int newStoreAddId = 0;
            int StoreAddId = 0;
            int ItemId = 0;
            //clsVDCInwardsLSCN objVDCInwardsLSCN = new clsVDCInwardsLSCN();
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
            //code to create a new record in StoreAdd Table and also in StoreAddSub table
            //w.r.to each row in msflex in frmDC
            //corresponding rows in this purchase screen will be created in StoreAddSub

            //during modification we have to check, during the saving(new) of this record whether stock option is true or not, just by checking StoreAddId in DcIncoming

            StoreAddId = General.Retrieve_Id("select StoreAddId from Purchase where SCNPurchaseId=" + tSCNId + "");

            if (new_flag == true || StoreAddId != 0)
            {
                newStoreAddId = add_New_rec_StoreAdd_for_Purchase(tSCNId);
                //clsobj.update_rec ("update Purchase set StoreAddId=" & new_StoreAdd_Id & " where SCNPurchId=" & Val(txtId))

                General.Insert_Update_Delete("Update Purchase set StoreAddId = " + newStoreAddId + " where SCNPurchaseId = " + tSCNId + " ");
                Double Rate = General.Retrieve_Double("Select Rate from StoreAddSub where ItemId = " + objVInspection.ItemId + " and Id = (Select tmpStoreAddID from DCIncoming where DcId = " + DcId + ")");
                // Sl No Hard Code for 1
                tQuery = " Insert into StoreAddSub (Id,SlNo,ItemId,Qty,Rate,BalQty,BatchNo) values (" + newStoreAddId + ", " + 1 +
                        "," + objVInspection.ItemId + "," + objVInspection.AcceptedQty + "," + Rate + "," + objVInspection.AcceptedQty + ",'" + 
                        General.Retrieve_Name("Select BatchNo from PurchaseSub Where InvId=" + DcId + " and ItemId = " + objVInspection.ItemId) + "')";
                General.Execute_Query(tQuery);
                //   'To add the Rew Item


                // 'To add the Rej Item
                if (Convert.ToDouble(objVInspection.RejectedQty) > 0)
                {
                    string tQuery1 = "";
                    double Rate2 = General.Retrieve_Id("select Rate from Item where ItemId=" + objVInspection.ItemId);
                    //SlNo Hard Code for 1
                    tQuery1 = tQuery = " Insert into StoreAddSub (Id,SlNo,ItemId,Qty,BalQty,Rate) values (" + newStoreAddId + ", " + 1 +
                    "," + objVInspection.ItemId + "," + objVInspection.RejectedQty + "," + objVInspection.RejectedQty + "," + Rate2 + ")";
                    General.Execute_Query(tQuery);
                }
                //}
            }
        }


        private int add_New_rec_StoreAdd_for_Purchase(int tSCNId)
        {
            DataTable table = General.Get_DBRec_Details("Select * from Purchase  where SCNPurchaseId  = " + tSCNId + "");


            // clsVDCInwardsLSCN objVDCInwardsLSCN = new clsVDCInwardsLSCN();
            string tQuery = "";
            DateTime now = DateTime.Now;
            int REC_NO = 0;
            REC_NO = add_rec_to_Tabl_AutoCITS_for_Purchase();
            tQuery = "INSERT INTO StoreAdd (Id,STNdate,TS,StoreId) VALUES " +
                 "(" + REC_NO + ",'" + now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + 2 + "," + table.Rows[0]["StoreId"] + ")";


            General.Execute_Query(tQuery);

            return REC_NO;

        }


        private int add_rec_to_Tabl_AutoCITS_for_Purchase()
        {

            string tQuery = "";
            tQuery = "INSERT INTO AutoCITS (TopicTS) VALUES (" + 10 + ")"; //for Inter-Store Transfer - code for CI (To Store)

            General.Execute_Query(tQuery);


            return General.Retrieve_Id("select Max(CurrNo) from AutoCITS where TopicTS=10");
        }




    }
    }

