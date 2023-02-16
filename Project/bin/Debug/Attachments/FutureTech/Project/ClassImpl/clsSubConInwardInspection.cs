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
    class clsSubConInwardInspection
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


        public bool SaveInspection(clsVSubConInwardInspection objVSubConInspection,bool new_flag)
        {
            string tQuery = "";

            //Update for SCN along with this inspection automatically

            if (objVSubConInspection.DcType == 1) //update for Purchase Table
            {

            }
            else if (objVSubConInspection.DcType == 2) //update for Dcincoming Table //Labour
            {
                // StoreId is 4 by default since we are adding to main store from labour store
                // IsRejRetrack is true by default 
                // IsShortClose is false by default 
                //if ((new_flag == false))
                //{
                //    objDCInwardsLSCN.DeleteLabourSCN((txtSCNId.Text).Trim(), SCNTable, Convert.ToInt32((cmbLabourGRNNo.Text.Trim())));
                //}
                tQuery = "UPDATE DCIncoming SET SCNLabId=" + objVSubConInspection.SCNLabId + ",SCNNo = '" + objVSubConInspection.SCNLabId +
                "',SCNDate='" + objVSubConInspection.InsDate.ToString("yyyy/MM/dd hh:mm:ss") + "',PreparedBy= '" + objVSubConInspection.InsBy + "',StoreId=" + 4 +
                ",SCNRemarks='" + objVSubConInspection.Remarks + "',CompanyId=" + Variabl.gCompanyId + ", IsRejRetrack = " + true + ",IsShortClose = " + false +
               " WHERE DcId = " + General.Retrieve_Id("Select DcId from DcIncoming Where DcNo = '" + objVSubConInspection.DcNo + "' and CustId=" + objVSubConInspection.CustId);

                General.Execute_Query(tQuery);
            }
            else if (objVSubConInspection.DcType == 3) //update for SubConDcIncoming Table //Subcontract
            {

            }

            tQuery = "INSERT INTO SubConInwardInspection (Id,InsNo,InsDate,DcType,DcNo,DcDate,Qty,CustId,ItemId,InsBy,Remarks,AcceptedQty,RejectedQty,CompanyId,CreatedBy,CreatedOn) VALUES " +
                    "(" + objVSubConInspection.Id + ",'" + objVSubConInspection.InsNo + "','" + objVSubConInspection.InsDate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVSubConInspection.DcType + ",'" +
                    objVSubConInspection.DcNo + "','" + objVSubConInspection.DcDate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVSubConInspection.Qty + "," + objVSubConInspection.CustId + "," + objVSubConInspection.ItemId + "," + objVSubConInspection.InsBy + ",'" + objVSubConInspection.Remarks + "'," +
                     objVSubConInspection.AcceptedQty + "," + objVSubConInspection.RejectedQty + "," + Variabl.gCompanyId + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "')";

            return (General.Execute_Query(tQuery));

            //End of update for SCN
        }

        public void SaveGridInspection(DataGridView dGridDetails, string tInspectionId, clsVSubConInwardInspection objVSubConInspection, bool new_flag)
        {

            // dRow.Cells["PartType"].Value
            string tQuery = "";
            int DcId=0;


            foreach (DataGridViewRow dRow in dGridDetails.Rows)
            {


                tQuery = "INSERT INTO SubConInwardinspectionsub (Id,SlNo,Characteristics,RequiredParameters,InstrumentUsed,HighTolerance,LowTolerance,ObservedVal1,ObservedVal2,ObservedVal3,ObservedVal4,ObservedVal5,ObservedVal6,ObservedVal7,ObservedVal8,ObservedVal9,ObservedVal10) VALUES " +
                        "(" + tInspectionId + "," + dRow.Cells["SlNo"].Value + ",'" + dRow.Cells["Characteristics"].Value + "'," + dRow.Cells["RequiredParameters"].Value +
                        ",'" + dRow.Cells["InstrumentUsed"].Value + "'," + dRow.Cells["HighTolerance"].Value + "," + dRow.Cells["LowTolerance"].Value + "," + dRow.Cells["ObservedVal1"].Value +
                        "," + dRow.Cells["ObservedVal2"].Value + "," + dRow.Cells["ObservedVal3"].Value + "," + dRow.Cells["ObservedVal4"].Value + "," + dRow.Cells["ObservedVal5"].Value + "," + dRow.Cells["ObservedVal6"].Value +
                        "," + dRow.Cells["ObservedVal7"].Value + "," + dRow.Cells["ObservedVal8"].Value + "," + dRow.Cells["ObservedVal9"].Value + "," + dRow.Cells["ObservedVal10"].Value + ")";

                General.Execute_Query(tQuery);

                //Update for SCN(DcIncomingSub) along with this inspection

                if (objVSubConInspection.DcType == 1)
                {

                }
                else if (objVSubConInspection.DcType == 2)
                {
                    bool RejRetrack, ShortClose;
                    tQuery = "UPDATE DCIncomingSub set SCNLabId = " + objVSubConInspection.SCNLabId + ", AccpQty= " + objVSubConInspection.AcceptedQty + ", RejQty =  " + objVSubConInspection.RejectedQty +
                            ", StkQty = " + objVSubConInspection.AcceptedQty + ", QtyConv = " + objVSubConInspection.AcceptedQty + ",RejRowRem = '' where DcId =" + General.Retrieve_Id("Select DcId from DcIncoming Where DcNo = '" + objVSubConInspection.DcNo + "' and CustId=" + objVSubConInspection.CustId) + " and ItemIdIN=" + objVSubConInspection.ItemId;
                    General.Execute_Query(tQuery);

                    //RejRetrack = Convert.ToBoolean(General.Retrieve_Name("Select IsRejRetrack from DcIncoming where SCNLabId = " + tSCNId + ""));
                    //ShortClose = Convert.ToBoolean(General.Retrieve_Name("Select IsShortClose from DcIncoming where SCNLabId = " + tSCNId + ""));
                    RejRetrack = true;  //set to true by default since we are updating from inspection
                    ShortClose = false;  //set to false by default since we are updating from inspection
                    DcId = General.Retrieve_Id("Select DcId from DcIncoming Where DcNo = '" + objVSubConInspection.DcNo + "' and CustId=" + objVSubConInspection.CustId);
                    string PONo = General.Retrieve_Name("Select PoNo from DcIncoming where DcId = " + DcId);
                    int POId = General.Retrieve_Id("Select PoId from  LabPO where PoNo = '" + PONo + "'");
                    double QtyToReci = General.Retrieve_Double("Select QtyToReci from LabPOSub where PoId = " + POId + " ");
                    if (RejRetrack == true)
                    {

                        double RejQtytoPO = QtyToReci + Convert.ToDouble(objVSubConInspection.RejectedQty);
                        General.Insert_Update_Delete("Update LabPOSub set QtyToReci = " + RejQtytoPO + "   where PoId = " + POId + " ");
                        General.Insert_Update_Delete("Update LabPO set PoTallyR = 0 where PoId = " + POId + " ");

                    }

                    //General.Execute_Query(tQuery);
                }
                else if (objVSubConInspection.DcType == 3)
                {

                }
                //End of Update for SCN
            }

            if (objVSubConInspection.DcType == 1)
            {

            }
            else if (objVSubConInspection.DcType == 2)
            {
                update_stk_in_StoreAddSub_StoreIss_for_Labour(objVSubConInspection.SCNLabId, new_flag, objVSubConInspection, DcId);
                Create_stk_in_StoreAdd_for_Labour(objVSubConInspection.SCNLabId, new_flag, objVSubConInspection, DcId);
            }
            else if (objVSubConInspection.DcType == 3)
            {

            }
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

        public clsVSubConInwardInspection GetInspection(string tInspectionId)
        {
            clsVSubConInwardInspection objVSubConInspection = new clsVSubConInwardInspection();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";
            tQuery = "select * from InwardInspection where Id = " + tInspectionId + " ";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            objVSubConInspection.Id = Convert.ToInt32(table.Rows[0]["Id"].ToString());
            objVSubConInspection.InsNo = table.Rows[0]["InsNo"].ToString();
            objVSubConInspection.InsDate = Convert.ToDateTime(table.Rows[0]["InsDate"].ToString());
            objVSubConInspection.DcType = Convert.ToInt32(table.Rows[0]["DcType"].ToString());
            objVSubConInspection.DcNo = table.Rows[0]["DCNo"].ToString();
            objVSubConInspection.Qty = Convert.ToDouble(table.Rows[0]["Qty"].ToString());
            objVSubConInspection.CustId = Convert.ToInt32(table.Rows[0]["CustId"].ToString());
            objVSubConInspection.ItemId = Convert.ToInt32(table.Rows[0]["ItemId"].ToString());
            objVSubConInspection.InsBy = Convert.ToInt32(table.Rows[0]["InsBy"].ToString());
            objVSubConInspection.Remarks = table.Rows[0]["Remarks"].ToString();
            objVSubConInspection.AcceptedQty = Convert.ToDouble(table.Rows[0]["AcceptedQty"]);
            objVSubConInspection.RejectedQty = Convert.ToDouble(table.Rows[0]["RejectedQty"]);
            objVSubConInspection.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVSubConInspection.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVSubConInspection.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVSubConInspection.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVSubConInspection.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }
            return objVSubConInspection;
        }

        public DataTable GetGridInspection(string tInspecionId)
        {           
            string tQuery = "";
            tQuery = "select * from SubConInwardInspectionsub where Id = " + tInspecionId + " Order by SlNo";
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

        public bool UpdateInspection(clsVSubConInwardInspection objVSubConInspection)
        {
            
            string tQuery = "";
            tQuery = "UPDATE SubConInwardInspection SET InsNo= '" + objVSubConInspection.InsNo + "',InsDate='" + objVSubConInspection.InsDate.ToString("yyyy/MM/dd hh:mm:ss") + "',DcType= " + objVSubConInspection.DcType +
                     ",DCNo = '" + objVSubConInspection.DcNo + "',DcDate='" + objVSubConInspection.DcDate.ToString("yyyy/MM/dd hh:mm:ss") + "',Qty=" + objVSubConInspection.Qty + ",CustId=" + Convert.ToInt32(objVSubConInspection.CustId) + ",ItemId = " + objVSubConInspection.ItemId + "" +
                     ",InsBy= " + objVSubConInspection.InsBy + ",Remarks= '" + objVSubConInspection.Remarks + "',AcceptedQty= " + objVSubConInspection.AcceptedQty + ",RejectedQty= " + objVSubConInspection.RejectedQty +
                     ",CompanyId= " + Variabl.gCompanyId + ",ModifiedBy= " + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' Where Id = " + objVSubConInspection.Id;

            return (General.Execute_Query(tQuery));
        }

        public bool DeleteQuotation(string tQuotationId, DataTable tTable)
        {
            string tQuery = "";
            string tQuery1 = "";

            foreach (DataRow dRow in tTable.Rows)
            {
                General.Insert_Update_Delete("Update EnquirySalesSub Set QuoteId =0 Where EnquiryId = (Select RefEnqId from Quote Where QuoteId" + dRow["QuoteId"] +
                                            " and ItemId = " + dRow["ItemId"]);
            }

            tQuery = " delete from QuoteSub where QuoteId = " + tQuotationId;
                    General.Execute_Query(tQuery);
                
            
            tQuery1 = " delete from Quote where QuoteId = " + tQuotationId + "";
            return (General.Execute_Query(tQuery1));
        }

        public bool DeleteGridViewQuotation(int tQuotationDetailsId)
        {
            string tQuery = "";
            tQuery = " delete from QuoteSub where QuotationDetailsId = " + tQuotationDetailsId + "";
            return (General.Execute_Query(tQuery));
        }

      
        public DataTable LoadItemCodeName(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }



        private void update_stk_in_StoreAddSub_StoreIss_for_Labour(int tSCNId, bool new_flag, clsVSubConInwardInspection objVSubConInspection,int DcId)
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

                double IssQty = objVSubConInspection.AcceptedQty + objVSubConInspection.RejectedQty;
                    //slno hardcoded for 1
                    tQuery = " Insert into StoreIssSub (Id,SlNo,ItemId,IssQty,BatchNo,WONo) values (" + new_storIss_id + ", " + 1 +
                        "," + objVSubConInspection.ItemId + "," + IssQty + ",'" + General.Retrieve_Name("Select BatchNo from DcIncomingSub Where DcId=" + DcId + " and ItemIdIn = " + objVSubConInspection.ItemId) +
                        "','" + General.Retrieve_Name("Select WONo from DcIncomingSub Where DcId=" + DcId + " and ItemIdIn = " + objVSubConInspection.ItemId) + "')";
                    General.Execute_Query(tQuery);
                //}



                //'code to update the stock ie reduce it in StoreAdd and StoreAddSub

                tmpStoreAddId = General.Retrieve_Id("select tmpStoreAddID from DCIncoming where SCNLabId= " + tSCNId + " "); //using this particular tmpStoreAddId (stored by Purchase GRN)  is used to reduce the stock when that particular GRNId is Selected
                //foreach (DataGridViewRow dRow in tTable.Rows)
                //{
                ItemId = Convert.ToInt32(objVSubConInspection.ItemId);


                // ============This statment has to be considered in future
                //  when user types the follg sum(col 5 + col 6) qty if lesser than Qty (available in GRN) then
                // remaining will be always in the store as Pending
                //so in  future this can be altered as           curr_Qty = Val(msflex.TextMatrix(i, 4))  'Qty received from GRN
                CurrQty = Convert.ToDouble(objVSubConInspection.AcceptedQty) + Convert.ToDouble(objVSubConInspection.RejectedQty); //+ Convert.ToDouble(dRow.Cells["RewQty"].Value);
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

        private void Create_stk_in_StoreAdd_for_Labour(int tSCNId, bool new_flag, clsVSubConInwardInspection objVSubConInspection, int DcId)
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
                Double Rate = General.Retrieve_Double("Select Rate from StoreAddSub where ItemId = " + objVSubConInspection.ItemId + " and Id = (Select tmpStoreAddID from DCIncoming where DcId = " + DcId + ")");
                    // Sl No Hard Code for 1
                    tQuery = " Insert into StoreAddSub (Id,SlNo,ItemId,Qty,Rate,BalQty,BatchNo,WONo) values (" + newStoreAddId + ", " + 1 +
                            "," + objVSubConInspection.ItemId + "," + objVSubConInspection.AcceptedQty + "," + Rate + "," + objVSubConInspection.AcceptedQty + ",'" + General.Retrieve_Name("Select BatchNo from DcIncomingSub Where DcId=" + DcId + " and ItemIdIn = " + objVSubConInspection.ItemId) +
                            "','" + General.Retrieve_Name("Select WONo from DcIncomingSub Where DcId=" + DcId + " and ItemIdIn = " + objVSubConInspection.ItemId) + "')";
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
                if (Convert.ToDouble(objVSubConInspection.RejectedQty) > 0)
                    {
                        string tQuery1 = "";
                        double Rate2 = General.Retrieve_Id("select Rate from Item where ItemId=" + objVSubConInspection.ItemId);
                    //SlNo Hard Code for 1
                        tQuery1 = tQuery = " Insert into StoreAddSub (Id,SlNo,ItemId,Qty,BalQty,Rate) values (" + newStoreAddId + ", " + 1 +
                        "," + objVSubConInspection.ItemId + "," + objVSubConInspection.RejectedQty + "," + objVSubConInspection.RejectedQty + "," + Rate2 + ")";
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
            REC_NO = add_rec_to_Tabl_AutoCITS();
            tQuery = "INSERT INTO StoreAdd (Id,STNdate,TS,StoreId,PrepBy,RemAny,ADDNo) VALUES " +
                 "(" + REC_NO + ",'" + now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + 11 + "," + table.Rows[0]["StoreId"] +
                 ",'" + table.Rows[0]["PreparedBy"] + "', '" + table.Rows[0]["SCNRemarks"] + "'," + tSCNId + ")";


            General.Execute_Query(tQuery);

            return REC_NO;

        }

        private int add_rec_to_Tabl_AutoCITS()
        {

            string tQuery = "";
            tQuery = "INSERT INTO AutoCITS (TopicTS) VALUES (" + 11 + ")"; //for Inter-Store Transfer - code for CI (To Store)

            General.Execute_Query(tQuery);


            return General.Retrieve_Id("select Max(CurrNo) from AutoCITS where TopicTS=11");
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
        //public void LoadComboGrnDeFault(ComboBox cmbParty)      //load customers into partyTextBox in frmInwardInspection
        //{
        //    string tQuery = "";
        //    MySqlDataAdapter adapter = new MySqlDataAdapter();
        //    DataTable table = new DataTable();

        //    tQuery = "select * from storeadd order by PrepBy"; 
        //    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //    table = new DataTable();
        //    adapter.Fill(table);

        //    cmbParty.DataSource = table;
        //    cmbParty.DisplayMember = "CustName";
        //    cmbParty.ValueMember = "PrepBy";
        //    cmbParty.SelectedIndex = -1;
    }
    }

