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
    class clsMfgPO
    {
        public void Load_Cust(ComboBox cboCustomerName, ComboBox cmbCurrency)
        {
            General.Load_Combo(cboCustomerName, "select CustId,CustName from Customer Order by CustName");
            General.Load_ComboBox_DispNValue("select * from Currencytype Order by CurrencyName", cmbCurrency, "CurrencyName", "CurrencyId");
        }

        public bool check_For_Duplication(string tPONo, int tCust, int tPOId, bool new_flag)
        {
            bool tResult;
            if (new_flag == true)
            {
                tResult = General.Chk_Rec_Exist("select * from MfgPO where PONo='" + tPONo.Trim(' ').Replace("'", "''") + "' and CustId=" + tCust);
            }
            else
            {
                tResult = General.Chk_Rec_Exist("select * from MfgPO where PONo='" + tPONo.Trim(' ').Replace("'", "''") + "' and CustId=" + tCust + " and PoId <>" + tPOId);
            }
            return tResult;
        }

        public clsVMfgPO GetCustomerId(string tCustomerName)
        {
            clsVMfgPO objVMfgPO = new clsVMfgPO();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select CustId,CustAddr from Customer where IsActive=false and CustName='" + tCustomerName + "'");
            if (table.Rows.Count > 0)
            {                
                objVMfgPO.CustomerId = table.Rows[0]["CustId"].ToString();
                objVMfgPO.Address = table.Rows[0]["CustAddr"].ToString();
            }
            return objVMfgPO;
        }

        //, TextBox txtCustomerCode
        public void LoadQuotDetails(clsVMfgPO objVMfgPO,ComboBox cmbQuote)
        {

            
            //General.Load_Combo(cboQuote, "select QuoteId,QuoteNo from Quote where CustId= " + txtCustomerCode.Text + " and Cancl=false order by QuoteNo");          
           // General.Load_Combo(cmbQuote, "select QuoteId,QuoteNo from Quote where MfgORlab=true and CustId= " + objVMfgPO.CustomerId   + " and Cancl=false and QuoteId in(select QuoteId from QuoteSub where QuoteTally=false and QtyToSend<>0) order by QuoteNo");          
            //General.Load_ComboBox_DispNValue("select * from Quote where MfgORlab=true and CustId= " + objVMfgPO.CustomerId + " and Cancl=false and QuoteId in(select QuoteId from QuoteSub where QuoteTally=false and QtyToSend<>0) ", cmbQuote, "QuoteNo", "QuoteId");
        
        
        }



        public bool SaveMfgPO(clsVMfgPO objVMfgPO, int NoOfItems, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                //Excise,CessOnED,HighCessOnED,TINPerc,CSTPerc,TransChrgs,OtherChrg,PFPerc,PFAmount,
                //" + objVMfgPO.Excise + "," + objVMfgPO.CessED + "," + objVMfgPO.HighCessED + "," + objVMfgPO.TINPerc + "," + objVMfgPO.CSTPerc + "," + objVMfgPO.TransChrgs + "," + objVMfgPO.OtherChrgs + "," + objVMfgPO.PFPerc + " ," + objVMfgPO.PFAmount + ",
                tQuery = "INSERT INTO MfgPO (POId,PONo,PODate,CustId,ValidFrom,ValidTo,PayTerm,Remark,ReTrkRej,PurchVal" +
                        ",NoOfItems,CompanyId,SGST,CGST,IGST,CurrencyId,DueDays,IsOpenPO,IsSchedulePO,CreatedBy,CreatedOn) VALUES " +
                        "(" + objVMfgPO.POId + ",'" + objVMfgPO.PONo + "','" + objVMfgPO.PODate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVMfgPO.CustomerId + ",'" + objVMfgPO.ValidFrom.ToString("yyyy/MM/dd hh:mm:ss") + 
                        "','" + objVMfgPO.ValidTo.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVMfgPO.PayTerm + "','" + objVMfgPO.Remarks +
                        "'," + objVMfgPO.ReTrkRej + "," + objVMfgPO.Val + "" +"," + NoOfItems + "," + objVMfgPO.CompanyId + "," + objVMfgPO.SGST +
                        "," + objVMfgPO.CGST + "," + objVMfgPO.IGST + ",'" + objVMfgPO.Currency + "','" + objVMfgPO.DueDays + "'," + objVMfgPO.IsOpenPO + "," + objVMfgPO.IsSchedulePO + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "')";
            }
            else
            {
                tQuery = "UPDATE MfgPO SET PONo= '" + objVMfgPO.PONo + "',PODate='" + objVMfgPO.PODate.ToString("yyyy/MM/dd hh:mm:ss") + "',CustId = " + objVMfgPO.CustomerId + ",ValidFrom='" + objVMfgPO.ValidFrom.ToString("yyyy/MM/dd hh:mm:ss") + "'" +
                         ",ValidTo='" + objVMfgPO.ValidTo.ToString("yyyy/MM/dd hh:mm:ss") + "',PayTerm='" + objVMfgPO.PayTerm + "',Remark='" + objVMfgPO.Remarks + "',ReTrkRej=" + objVMfgPO.ReTrkRej + 
                         ",PurchVal = " + objVMfgPO.Val + ",NoOfItems= " + NoOfItems +  ",CompanyId= " + objVMfgPO.CompanyId + ",SGST= " + objVMfgPO.SGST + ",CGST= " + objVMfgPO.CGST +
                         ",IGST= " + objVMfgPO.IGST + ",CurrencyId = '" + objVMfgPO.Currency + "',DueDays = '" + objVMfgPO.DueDays + "',IsOpenPO = " + objVMfgPO.IsOpenPO +
                         " ,IsSchedulePO = " + objVMfgPO.IsSchedulePO + ",ModifiedBy= " + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'  WHERE POId = " + objVMfgPO.POId + "";

            }
            return (General.Execute_Query(tQuery));
        }

        public void SaveGridMfgPO(DataTable tTable, string tPOId)
        {  
            string tQuery = "";
            //, int QuoteId
            foreach (DataRow dRow in tTable.Rows)
            {
                bool NewRow = false;
                if (dRow["NewRow"].ToString() == "")
                    NewRow = false;
                else if (Convert.ToBoolean(dRow["NewRow"]) == false)
                    NewRow = false;
                else
                    NewRow = true;

                if (NewRow == true)
                {
                    tQuery = "INSERT INTO MfgPOsub(POId,SlNo,ItemId,UOM,Qty,Rate,QtyToSend,QuoteId,ItmCancl,SGST,CGST,IGST,DueDate) VALUES " +
                              "(" + dRow["POId"] + "," + dRow["SlNo"] + "," + General.Retrieve_Id("Select MainItemId from EnquiryItem Where ItemId=" + dRow["ItemId"]) + ",'" + dRow["UOM"] +
                              "'," + dRow["Qty"] + "," + dRow["Rate"] + "," + dRow["Qty"] +
                              "," + dRow["QuoteId"] + "," + dRow["ItmCancl"] + "," + dRow["SGST"] + "," + dRow["CGST"] + "," + dRow["IGST"] +
                              ",'" + (Convert.ToDateTime(dRow["DueDate"])).ToString("yyyy/MM/dd hh:mm:ss") + "')";
                }
                else
                {
                    tQuery = "INSERT INTO MfgPOsub(POId,SlNo,ItemId,UOM,Qty,Rate,QtyToSend,QuoteId,ItmCancl,SGST,CGST,IGST,DueDate) VALUES " +
                          "(" + dRow["POId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] +
                          "," + dRow["Rate"] + "," + dRow["Qty"] + "," + dRow["QuoteId"] + "," + dRow["ItmCancl"] + "," + dRow["SGST"] + "," + dRow["CGST"] + "," + dRow["IGST"] +
                          ",'" + Convert.ToDateTime(dRow["DueDate"]).ToString("yyyy/MM/dd hh:mm:ss") + "')";
                }

                General.Execute_Query(tQuery);
                //General.Insert_Update_Delete("update QuoteSub set QuoteTally=True where ItemId=" + dRow.Cells["ItemId"].Value + " and QuoteId=" + dRow.Cells["QuoteId"].Value + "");
            }            
        }

      
        public void delete_details_POId_from_DB(string tPOId)
        {
            General.Insert_Update_Delete("delete from MfgPOsub where POId = " + tPOId + "");
        }


        public void ModifyGridMfgPO(DataGridView tTable, int tPOId)
        {
            string tQuery = "";
            foreach (DataGridViewRow dRow in tTable.Rows)
            {
                bool chk = false;
                if (Convert.ToBoolean(dRow.Cells["ItmCancl"].Value) == false)
                    chk = false;
                else
                    chk = true;
                DataTable table = General.Get_DBRec_Details("select * from MfgPoSub where poid=" + tPOId + " and slno=" + dRow.Cells["SlNo"].Value);
                if (table.Rows.Count > 0)
                {
                    tQuery = "UPDATE MfgPoSub set Qty=" + dRow.Cells["Qty"].Value + ",Rate=" + dRow.Cells["Rate"].Value + 
                        ",Discount=" + dRow.Cells["Discount"].Value + ",QtyToSend=" + (Convert.ToDecimal(dRow.Cells["Qty"].Value) - (Convert.ToDecimal(table.Rows[0]["Qty"].ToString()) - Convert.ToDecimal(table.Rows[0]["QtyToSend"].ToString()))) +
                        ",ItmCancl=" + chk + ", SGST = " + dRow.Cells["SGST"].Value + ",CGST = " + dRow.Cells["CGST"].Value +
                        " ,IGST = " + dRow.Cells["IGST"].Value + ",DueDate = '" + (Convert.ToDateTime(dRow.Cells["DueDate"].Value)).ToString("yyyy/MM/dd hh:mm:ss") +
                        "',Size = " + dRow.Cells["Size"].Value + ",Color = '" + dRow.Cells["Color"].Value + "' where poid=" + tPOId + " and slno=" + dRow.Cells["SlNo"].Value + "";
                }
                else
                {
                    tQuery = "INSERT INTO MfgPoSub(POId,SlNo,ItemId,UOM,Qty,Rate,Discount,QtyToSend,ItmCancl,SGST,CGST,IGST,DueDate,Size,Color) VALUES " +
                          "(" + dRow.Cells["POId"].Value + "," + dRow.Cells["SlNo"].Value + "," + dRow.Cells["ItemId"].Value + 
                          ",'" + dRow.Cells["UOM"].Value + "'," + dRow.Cells["Qty"].Value + "," + dRow.Cells["Rate"].Value + 
                          "," + dRow.Cells["Discount"].Value + "," + dRow.Cells["Qty"].Value + "," + chk +
                          "," + dRow.Cells["SGST"].Value + "," + dRow.Cells["CGST"].Value + "," + dRow.Cells["IGST"].Value +
                          ",'" + (Convert.ToDateTime(dRow.Cells["DueDate"].Value)).ToString("yyyy/MM/dd hh:mm:ss") + "'," + dRow.Cells["Size"].Value +",'" + dRow.Cells["Color"].Value + "')";
                }
                General.Execute_Query(tQuery);
            }
            chk_for_POId_for_completion_of_work(tPOId);
        }


        public void chk_for_POId_for_completion_of_work(int tPOId) //'finished the table names
        {
            try
            {

                DataTable Table = General.Get_DBRec_Details("select sum(QtyToSend) as QtyToSend from MfgPOSub where POId=" + tPOId);
                if (Table.Rows.Count != 0)
                {
                    if (Table.Rows[0]["QtyToSend"].ToString() != null)
                        if (Convert.ToInt16(Table.Rows[0]["QtyToSend"].ToString()) <= 0)
                            General.Insert_Update_Delete("update MfgPO set POTally=True where POId=" + tPOId);
                        else
                            General.Insert_Update_Delete("update MfgPO set POTally=false where POId=" + tPOId);
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void UpdateQuoteMaster(DataTable tTable)
        {           
            foreach (DataRow dRow in tTable.Rows)
            {
                General.Insert_Update_Delete("update QuoteSub set QuoteTally=false where QuoteId =" + dRow["QuoteId"] + " and ItemId=" + dRow["ItemId"] + "");
            }
        }

        private decimal GetPreviousMfgPOQty(int POId, int ItemId)
        {
            decimal Qty = 0;
            Qty = General.Retrieve_Decimal("select Qty from MfgPOsub where [POId] = " + POId + " and [ItemId]=" + ItemId + "");
            return Qty;
        }


        //public void Laod_GridDetails(clsVMfgPOGridDetails UOM, DataGridViewComboBoxColumn ItemCode, int cboQuote)
        //{
        //    if (cboQuote == 0)
        //    {
        //        General.Load_GridCombo(ItemCode, "select distinct ItemId,ItemCode from Item order by ItemCode");
        //        //General.Load_GridCombo1(UOM, "select distinct MeasureName from Measurement");
        //    }
        //    else
        //    {
        //        //General.Load_GridCombo(ItemCode, "select distinct ItemId,ItemCode from [Item] where ItemId in (Select ItemId from [QuoteSub] where QuoteId=" + cboQuote + ") order by ItemId");
        //        General.Load_GridCombo(ItemCode, "select distinct ItemId,ItemCode from Item where ItemId in (Select ItemId from QuoteSub where QuoteTally=false And QuoteId in(select QuoteId from Quote where QuoteId =" + cboQuote + " and MfgORlab=true)) order by ItemId");
        //        //General.Load_GridCombo1(UOM, "select distinct UOM from QuoteSub");
        //    }            
        //}

        public DataTable LoadItemCodeName(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }

        public DataTable LoadDescriptionDetls(int tItemId, int cboQuote)
        {
            DataTable table = new DataTable();
            if (cboQuote == 0)
            {
                table = General.Get_DBRec_Details("select ItemId,ItemName,MeasureUnit,Rate from Item where ItemId= " + tItemId + "");
            }
            else
            {
                //table = General.Get_DBRec_Details("select * from QuoteSub where ItemId in (Select ItemId from Item where Itemcode= '" + tItemCode.Replace("'", "''") + "') and QtyToSend > 0 and ItmCancl=false");                                         
                table = General.Get_DBRec_Details("select * from QuoteSub where ItemId = " + tItemId + " and QuoteId = " + cboQuote + " and ItmCancl=false");
            }
            return table;
        }


        public void Laod_MfgPODetails(ComboBox cmbQuote,string cmbCust)
        {
            General.Load_Combo(cmbQuote,"select QuoteId,QuoteNo from Quote where CustId= (select CustId from Customer where CustName ='" + cmbCust + "')");
        }

        public bool CountMfgPO()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select * from MfgPO where CompanyId = " + Variabl.gCompanyId + "");

            return tResult;
        }


        public void LoadCustomer(TextBox txtCustomerId, ComboBox cboCustomerName)
        { 
            General.Load_Combo1(cboCustomerName, "select CustName from Customer where CustId= " + txtCustomerId.Text + "");  
        }

        public clsVMfgPO GetMfgPO(string tPOId)
        {
            clsVMfgPO objVMfgPO = new clsVMfgPO();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from MfgPO where POId = " + tPOId + " ");

            if (table.Rows.Count > 0)
            {
                objVMfgPO.POId = Convert.ToInt32(table.Rows[0]["POId"].ToString());
                objVMfgPO.PONo = table.Rows[0]["PONo"].ToString();
                objVMfgPO.PODate = Convert.ToDateTime(table.Rows[0]["PODate"].ToString());

                
                objVMfgPO.CustomerId = table.Rows[0]["CustId"].ToString();
                objVMfgPO.ValidFrom = Convert.ToDateTime(table.Rows[0]["ValidFrom"].ToString());
                objVMfgPO.ValidTo = Convert.ToDateTime(table.Rows[0]["ValidTo"].ToString());
                objVMfgPO.PayTerm = table.Rows[0]["PayTerm"].ToString();
                objVMfgPO.Remarks = table.Rows[0]["Remark"].ToString();
                objVMfgPO.ReTrkRej = Convert.ToBoolean(table.Rows[0]["ReTrkRej"].ToString());
                objVMfgPO.Val = Convert.ToDecimal(table.Rows[0]["PurchVal"].ToString());
                objVMfgPO.Currency = Convert.ToInt32(table.Rows[0]["CurrencyId"].ToString());
                objVMfgPO.DueDays = table.Rows[0]["DueDays"].ToString();
                objVMfgPO.IsOpenPO = Convert.ToBoolean(table.Rows[0]["IsOpenPO"]);
                objVMfgPO.IsSchedulePO = Convert.ToBoolean(table.Rows[0]["IsSchedulePO"]);
                //objVMfgPO.Excise = Convert.ToDecimal(table.Rows[0]["Excise"].ToString());
                //objVMfgPO.CessED = Convert.ToDecimal(table.Rows[0]["CessOnED"].ToString());
                //objVMfgPO.HighCessED = Convert.ToDecimal(table.Rows[0]["HighCessOnED"].ToString());
                //objVMfgPO.TINPerc = Convert.ToDecimal(table.Rows[0]["TINPerc"].ToString());
                objVMfgPO.SGST = Convert.ToDecimal(table.Rows[0]["SGST"].ToString());
               // objVMfgPO.SGSTValue = Convert.ToDecimal(table.Rows[0]["SGSTValue"].ToString());
                objVMfgPO.CGST = Convert.ToDecimal(table.Rows[0]["CGST"].ToString());
              //  objVMfgPO.CGSTValue = Convert.ToDecimal(table.Rows[0]["CGSTValue"].ToString());
                objVMfgPO.IGST = Convert.ToDecimal(table.Rows[0]["IGST"].ToString());
               // objVMfgPO.IGSTValue = Convert.ToDecimal(table.Rows[0]["IGSTValue"].ToString());
                //objVMfgPO.CSTPerc = Convert.ToDecimal(table.Rows[0]["CSTPerc"].ToString());
                //objVMfgPO.TransChrgs = Convert.ToDecimal(table.Rows[0]["TransChrgs"].ToString());
                //objVMfgPO.OtherChrgs = Convert.ToDecimal(table.Rows[0]["OtherChrg"].ToString());
                //objVMfgPO.PFPerc = Convert.ToDecimal(table.Rows[0]["PFPerc"].ToString());
                //objVMfgPO.PFAmount = Convert.ToDecimal(table.Rows[0]["PFAmount"].ToString());
                objVMfgPO.InvCancl = Convert.ToBoolean(table.Rows[0]["Cancl"].ToString());

                objVMfgPO.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
                if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
                {
                    objVMfgPO.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                    objVMfgPO.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
                }
                if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
                {
                    objVMfgPO.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                    objVMfgPO.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
                }
               
            }
            return objVMfgPO;
        }

        public DataTable GetGridMfgPO(string tPOId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from MfgPOsub where POId = " + tPOId + " Order by SlNo");
            table.Columns.Add("ItemCode");
            table.Columns.Add("ItemName");
            return table;
           
        }

      

        public DataTable LoadDrwCodeDescriptionDetls(int tItemId)
        {            
            DataTable table = new DataTable();
            //table = General.Get_DBRec_Details("select ItemCode,ItemName from Item where ItemId=" + tItemId + "");
            table = General.Get_DBRec_Details("select * from Item where ItemId=" + tItemId + ""); 
            return table;
        }


        
        public bool DeleteMfgPO(string tPOId, DataTable tTable)
        {
            string tQuery = "";

            tQuery = " delete from MfgPOsub where POId = " + tPOId + "";
            General.Execute_Query(tQuery);

            //foreach (DataRow dRow in tTable.Rows)
            //{
            //    tQuery = "";
            //    tQuery = " update QuoteSub set QuoteTally=False where QuoteId= " + tQuoteId + " And ItemId = " + dRow["ItemId"] + "";
            //    General.Execute_Query(tQuery);
            //}

            tQuery = "";
            tQuery = " delete from MfgPO where POId = " + tPOId + "";
            return (General.Execute_Query(tQuery));
        }

        //============================================================= Contract Review ============================================================================//
        public void SaveContractReview(DataGridView dGridDetails, string tPOId, int SlNo, int ContRevId, clsVMfgPO objVMfgPO)
        {
            string tQuery = "";
            //DataGridViewRow dRow ;
            // tTable.Rows = dRow;
            //foreach(DataGridViewRow dRow in tTable.Rows)
            //{
            //var i = dGridDetails.SelectedCells[0].RowIndex;
            //tQuery = "INSERT INTO salesenquirypocontractreview(POId,SlNo,ContractReviewId,Accepted,Rejected) VALUES " +
            //            "(" + tPOId + "," + dRow.Cells["SlNo"].Value + "," + dRow.Cells["ContractReviewId"].Value + "," + Convert.ToInt32(dRow.Cells["Accepted"].Value) + "," + Convert.ToInt32(dRow.Cells["Rejected"].Value) + ")";
            //tQuery = "INSERT INTO SalesEnquiryPOContractReview(POId,SlNo,ContractReviewId,Accepted,Rejected,CompanyId) VALUES " +
            //           "(" + tPOId + "," + dGridDetails.Rows[i].Cells["SlNo"].Value + "," + dGridDetails.Rows[i].Cells["ContractReviewId"].Value + "," + Convert.ToInt32(dGridDetails.Rows[i].Cells["Accepted"].Value) + "," + Convert.ToInt32(dGridDetails.Rows[i].Cells["Rejected"].Value) + "," + Variabl.gCompanyId + ")";
            tQuery = "INSERT INTO SalesEnquiryPOContractReview(POId,SlNo,ContractReviewId,Accepted,Rejected,NA,Remarks,CompanyId,MfgORLabPO,HighRisk,MediumRisk,LowRisk,RiskRegisterRefHighRisk,ApprovedBy1,ApprovedOn1,ApprovedBy2,ApprovedOn2,ApprovedBy3,ApprovedOn3,ApprovedBy4,ApprovedOn4,ApprovedBy5,ApprovedOn5,ApproveMangMnt,ApproveOnMangMnt,ItemId) VALUES " +
                       "(" + tPOId + "," + SlNo + "," + ContRevId + "," + Convert.ToInt32(dGridDetails.Rows[SlNo - 1].Cells["Accepted"].Value) + "," + Convert.ToInt32(dGridDetails.Rows[SlNo - 1].Cells["Rejected"].Value) + "," + Convert.ToInt32(dGridDetails.Rows[SlNo - 1].Cells["NA"].Value) + ",'" + dGridDetails.Rows[SlNo - 1].Cells["Remarks"].Value +"'," + Variabl.gCompanyId + "," + Variabl.gContractReview +
                       "," + Convert.ToInt32(dGridDetails.Rows[SlNo - 1].Cells["HighRisk"].Value) + "," + Convert.ToInt32(dGridDetails.Rows[SlNo - 1].Cells["MediumRisk"].Value) + "," + Convert.ToInt32(dGridDetails.Rows[SlNo - 1].Cells["LowRisk"].Value) + ",'" + dGridDetails.Rows[SlNo - 1].Cells["RiskRegisterRefHighRisk"].Value +
                       "'," +objVMfgPO.ApprovedBy1 + ",'" + objVMfgPO.ApprovedOn1.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVMfgPO.ApprovedBy2 + ",'" + objVMfgPO.ApprovedOn2.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVMfgPO.ApprovedBy3 + ",'" + objVMfgPO.ApprovedOn3.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVMfgPO.ApprovedBy4 +
                       ",'" + objVMfgPO.ApprovedOn4.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVMfgPO.ApprovedBy5 + ",'" + objVMfgPO.ApprovedOn5.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVMfgPO.ApprovedByMangMnt + ",'" + objVMfgPO.ApprovedOnMangMnt.ToString("yyyy/MM/dd hh:mm:ss") + "'," + Variabl.gGridRowItemId + ")";
            General.Execute_Query(tQuery);
            
            //}
        }

        //public void UpdateContractReview(DataGridView tTable, string tPOId)
        //{
        //    string tQuery = "";

        //    foreach (DataGridViewRow dRow in tTable.Rows)
        //    {

        //        tQuery = "UPDATE salesenquirypocontractreview SET Accepted= " + dRow.Cells["Accepted"].Value + ",Rejected=" + dRow.Cells["Rejected"].Value +
        //            " WHERE POId = " + tPOId + " and SlNo = " + dRow.Cells["SlNo"].Value + " and ContractReviewId = " + dRow.Cells["ContractReviewId"].Value + "";

        //        General.Execute_Query(tQuery);
                
        //    }
        //}
       
        public void delete_details_ContractId_from_DB(DataGridView dGridDetails, string tPOId)
        {
            //foreach (DataGridViewRow dRow in tTable.Rows)
            //{
            var i = dGridDetails.SelectedCells[0].RowIndex;
            General.Insert_Update_Delete("delete from SalesEnquiryPOContractReview where POId = " + tPOId + " and ItemId=" + Variabl.gGridRowItemId);  
            //}
        }
        public DataTable GetGridContractReview(string tPOId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from SalesEnquiryPOContractReview where POId = " + tPOId + " and ItemId=" + Variabl.gGridRowItemId);  
             
            return table;
        }

        public bool CountContractReview()
        {
           
            string tQuery = "";

            tQuery = "Select Count(*) As tCount from SalesEnquiryPOContractReview where POId = " + Variabl.gPOId + " and ItemId = " + Variabl.gGridRowItemId;
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
                return false;
            else
                return true;
        }

        public void UpdateEnquiryAndItemMaster(DataTable tTable, string tPOId)
        {
            DataTable EnquiryItemTable;

            //General.Insert_Update_Delete("Update EnquirySales Set PoId = " + tPOId + " Where EnquiryId = (Select RefEnqId from Quote where QuoteNo ='" + cmbQuote.Text + "')");  //since QuoteId is in Child table this line Moved into for loop 
            string tQuery;
            int ItemId, CustId, MainItemId;
            DataTable AsseblyDef;
            //foreach (DataRow dRow in EnquiryItemTable.Rows)
            foreach (DataRow GridRow in tTable.Rows)
            {
                if (Convert.ToBoolean(GridRow["NewRow"]) == true)
                {
                    General.Insert_Update_Delete("Update EnquirySales Set PoId = " + tPOId + " Where EnquiryId = (Select RefEnqId from Quote where QuoteNo ='" + GridRow["QuoteNo"] + "')");  //from above comment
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
                        dRow["IGST"] + "," + dRow["BasicCustomsDuty"] + "," + dRow["Cess"] + "," + dRow["LogisticFactor"] + "," + dRow["PartShapeId"] + ",'" +
                        dRow["DrawingUnit"] + "'," + dRow["ConsumableSelfLife"] + "," + dRow["UnitConvert"] + "," + dRow["Density"] + "," + dRow["CustId"] + ",'" + dRow["PartRevisionNo"] +
                        "','" + dRow["RevisionNotes"] + "','" + dRow["RevisionSheetNo"] + "'," + dRow["ItemId"] + "," + dRow["OneOff"] + ")";

                        General.Execute_Query(tQuery);

                        //Code to generate CompRefCode after creating Item in Main Item Master
                        string Ref = "";
                        string CompRef = "";
                        string CompRefCode = "";

                        Ref = General.Retrieve_Name("Select CustReff from Customer where CustId = " + CustId + "");
                        CompRef = General.Retrieve_Name("Select CompRefNo from Item where CustId = " + CustId + " and ItemId not in (" + MainItemId + ") and (CompRefNo is not null Or CompRefNo<>'') order by ItemId Desc");
                        bool OneOff = Convert.ToBoolean(General.Retrieve_Id("Select Oneoff form EnquiryItem Where ItemId = " + dRow["ItemId"]));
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
                }
            }

            //To create bill of meterial with new ItemIds created in ItemMaster

            foreach (DataRow GridRow in tTable.Rows)
            {
                EnquiryItemTable = General.Get_DBRec_Details("Select * from EnquirySalesSub  Where EnquiryId = (Select RefEnqId from Quote where QuoteNo ='" + GridRow["QuoteNo"] + "') and ItemId = " + GridRow["ItemId"]);
                CustId = General.Retrieve_Id("Select CustId from EnquirySales  Where EnquiryId = (Select RefEnqId from Quote where QuoteNo ='" + GridRow["QuoteNo"] + "')");
                if (EnquiryItemTable.Rows.Count > 0)
                {
                    DataRow dRow = EnquiryItemTable.Rows[0];
                    int AssemblyId, SlNo;
                    if (Convert.ToInt32(dRow["AssemblyId"]) > 0)
                    {
                        AssemblyId = General.Retrieve_Id("Select MainItemId from EnquiryItem Where ItemId =" + dRow["AssemblyId"]);
                        MainItemId = General.Retrieve_Id("Select MainItemId from EnquiryItem Where ItemId =" + dRow["ItemId"]);
                        SlNo = General.Retrieve_Id("Select Max(SlNo) from AssemblyDef Where AssmblyID = " + AssemblyId) + 1;
                        tQuery = "INSERT INTO AssemblyDef (AssmblyID,ItemId,UtilQty,SlNo,CustId) VALUES " +
                        " (" + AssemblyId + "," + MainItemId + "," + dRow["UtilQty"] + "," + SlNo + "," + CustId + ")";

                        General.Execute_Query(tQuery);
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
                            dRow["IGST"] + "," + dRow["BasicCustomsDuty"] + "," + dRow["Cess"] + "," + dRow["LogisticFactor"] + "," + dRow["PartShapeId"] + ",'" +
                            dRow["DrawingUnit"] + "'," + dRow["ConsumableSelfLife"] + "," + dRow["UnitConvert"] + "," + dRow["Density"] + "," + dRow["CustId"] + ",'" + dRow["PartRevisionNo"] +
                            "','" + dRow["RevisionNotes"] + "','" + dRow["RevisionSheetNo"] + "'," + dRow["ItemId"] + "," + dRow["OneOff"] + ")";

                            General.Execute_Query(tQuery);


                        }

                        General.Insert_Update_Delete("Update EnquiryItem Set MainItemId = " + MainItemId + " Where ItemId = " + ItemId);
                    }


                }
            }
        }


        //public DataTable LoadContractDesc(DataGridView tTable, int ContractReviewId)
        //{
        //    DataTable table = new DataTable();
        //    foreach (DataGridViewRow dRow in tTable.Rows)
        //    {
        //        table = General.Get_DBRec_Details("select ReviewDescription as ReviewDescription  from ContractReview where Id=" + dRow.Cells["ContractReviewId"].Value + "");
        //        return table;
        //    }
        //}
    }

}
