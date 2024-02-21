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
    class clsSubConPO
    {
        public void Load_Supplier(ComboBox cmbVendor)
        {
            General.Load_Combo(cmbVendor, "select VendId,VendName from Vendor Order by VendName");
        }


        //public void Load_GridDetails(DataGridViewComboBoxColumn ItemCode, DataGridViewTextBoxColumn ItemName, DataGridViewTextBoxColumn UOM)
        //{
        //    General.Load_GridCombo(ItemCode, "select distinct ItemId,ItemCode from Item order by ItemCode");
        //    //General.Load_GridCombo1(ItemName, "select ItemName from [Item] order by ItemCode");
        //    //General.Load_GridCombo1(UOM, "select distinct MeasureName from Measurement");
        //}

        public clsVSubConPO GetVendId(string tVendName)
        {
            clsVSubConPO objVSubPO = new clsVSubConPO();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select VendId,VendAddr from Vendor where IsActive=false and VendName='" + tVendName + "'");
            if (table.Rows.Count > 0)
            {
                objVSubPO.VendId = Convert.ToInt16(table.Rows[0]["VendId"].ToString());
                objVSubPO.Address = table.Rows[0]["VendAddr"].ToString();
                objVSubPO.KindAttn = General.Retrieve_Name("Select KindAttn From SubConPO where VendId= " + Convert.ToInt16(table.Rows[0]["VendId"].ToString()) + " ");
            }
            
            return objVSubPO;
        }
        public void Load_Cust(ComboBox cboCustomerName)
        {
        
        }
        public clsVSubConPO GetCustomerId(string tCustomerName)
        {
            clsSubConPO objSubPO = new clsSubConPO();
            clsVSubConPO objVSubPO = new clsVSubConPO();
            {
              

                DataTable table = new DataTable();
                table = General.Get_DBRec_Details("select CustId,CustAddr from Customer where IsActive=false and CustName='" + tCustomerName + "'");
                if (table.Rows.Count > 0)
                {

                    objVSubPO.CustomerId = table.Rows[0]["CustId"].ToString();
                    //objSubPO.Address = table.Rows[0]["CustAddr"].ToString();
                }
                return objVSubPO;
            }
        }

        public void LoadKindAttnDefaults(ComboBox cboKindAttn)
        {
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();

            tQuery = "select Contact from  vendor where VendId= " + Variabl.gVendId + "";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            cboKindAttn.DataSource = table;
            cboKindAttn.DisplayMember = "Contact";
            //cboKindAttn.ValueMember = "VendId";
            cboKindAttn.SelectedIndex = -1;
        }
        public void LoadQuotDetails(clsVSubConPO objVSubPO)
        {


            //General.Load_Combo(cboQuote, "select QuoteId,QuoteNo from Quote where CustId= " + txtCustomerCode.Text + " and Cancl=false order by QuoteNo");          
            // General.Load_Combo(cmbQuote, "select QuoteId,QuoteNo from Quote where MfgORlab=true and CustId= " + objVSubPO.CustomerId   + " and Cancl=false and QuoteId in(select QuoteId from QuoteSub where QuoteTally=false and QtyToSend<>0) order by QuoteNo");          
            //General.Load_ComboBox_DispNValue("select * from Quote where MfgORlab=true and CustId= " + objVSubPO.CustomerId + " and Cancl=false and QuoteId in(select QuoteId from QuoteSub where QuoteTally=false and QtyToSend<>0) ", cmbQuote, "QuoteNo", "QuoteId");


        }
        public void delete_details_POId_from_DB(string tPOId)
        {
            General.Insert_Update_Delete("delete from SubConPOsub where POId = " + tPOId + "");
            General.Insert_Update_Delete("delete from SubConPOProcessDetails where RefPOId = " + tPOId + "");
        }

        public bool SaveSubPO(clsVSubConPO objVSubConPO, int NoOfItems, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "INSERT INTO SubConPO (POId,PONo,PODate,VendId,ValidFrom,ValidTo,Remark,ReTrkRej,PurchVal,NoOfItems,KindAttn,companyId,IsOpenPO,IsSchedulePO,CustId," +
                        "RefQuoteNo,QuoteDate,CustomerPoNO,IsFromMfg,POType,SGST,CGST,IGST,Amount,WoNo,CreatedBy,CreatedOn,CurrencyId,PaymentTerms,TermsId,termsconditons,Note," +
                        "SelectProcess,DeliveryDate,RefOpenPOId,ScopeOfSupplyId,IsRegularPO) VALUES " +
                        "(" + objVSubConPO.POId + ",'" + objVSubConPO.PONo + "','" + objVSubConPO.PODate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVSubConPO.VendId + ",'" + 
                        objVSubConPO.ValidFrom.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVSubConPO.ValidTo.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVSubConPO.Remark + "'," + 
                        objVSubConPO.ReTrkRej + "," + objVSubConPO.Val + "" +
                        "," + NoOfItems + ",'" + objVSubConPO.KindAttn + "'," + objVSubConPO.CompanyId + "," + objVSubConPO.IsOpenPO + "," + objVSubConPO.IsSchedulePO + ",'" + 
                        objVSubConPO.CustomerId + "', '" + objVSubConPO.Quote + "', '" + objVSubConPO.QuoteDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVSubConPO.CusPONo + "'," + 
                        objVSubConPO.Type + ",'" + objVSubConPO.PoType +
                        "'," + objVSubConPO.SGST + "," + objVSubConPO.CGST + "," + objVSubConPO.IGST + "," + objVSubConPO.Val + ",'" + objVSubConPO.WorkOrderNo + "'," + 
                        Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "', " + objVSubConPO.CurrencyType + "," + objVSubConPO.PaymentTerms + ", " + 
                        objVSubConPO.TermsId + ",'" + objVSubConPO.termsconditons + "','" + objVSubConPO.Note + "'," + objVSubConPO.SelectProcess + ",'" + 
                        objVSubConPO.DeliveryDate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVSubConPO.RefOpenPOId + "," + objVSubConPO.ScopeOfSupplyId + "," + objVSubConPO.IsRegularPO + ")";
            }
            else
            {
                tQuery = "UPDATE SubConPO SET PONo = '" + objVSubConPO.PONo + "', PODate='" + objVSubConPO.PODate.ToString("yyyy/MM/dd hh:mm:ss") + "',VendId = " + objVSubConPO.VendId + 
                         ",ValidFrom='" + objVSubConPO.ValidFrom.ToString("yyyy/MM/dd hh:mm:ss") + "'" + ",ValidTo='" + objVSubConPO.ValidTo.ToString("yyyy/MM/dd hh:mm:ss") + 
                         "',Remark='" + objVSubConPO.Remark + "',ReTrkRej=" + objVSubConPO.ReTrkRej + ",PurchVal = " + objVSubConPO.Val + ",NoOfItems = " + NoOfItems + "" +
                         ",CompanyId= " + objVSubConPO.CompanyId + ",IsOpenPO=" + objVSubConPO.IsOpenPO + ",IsSchedulePO=" + objVSubConPO.IsSchedulePO + 
                         ",CustId= '" + objVSubConPO.CustomerId + "',RefQuoteNo='" + objVSubConPO.Quote + "',QuoteDate='" + objVSubConPO.QuoteDate.ToString("yyyy/MM/dd hh:mm:ss") +
                         "',CustomerPoNO='" + objVSubConPO.CusPONo + "',IsFromMfg=" + objVSubConPO.Type + ",POType ='" + objVSubConPO.PoType + "',SGST = " + objVSubConPO.SGST + 
                         ",CGST = " + objVSubConPO.CGST + ",IGST=" + objVSubConPO.IGST + ",Amount =" + objVSubConPO.Val + ", WoNo ='" + objVSubConPO.WorkOrderNo + 
                         "',ModifiedBy=" + Variabl.gUserId + ",ModifiedOn='" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',ReviewedBy=" + objVSubConPO.ReviewedBy + 
                         ",ApprovedBy=" + objVSubConPO.ApprovedBy + ",CurrencyId =" + objVSubConPO.CurrencyType + ",PaymentTerms = " + objVSubConPO.PaymentTerms + 
                         ",TermsId = " + objVSubConPO.TermsId + ",termsconditons ='" + objVSubConPO.termsconditons + "',Note =' " + objVSubConPO.Note + 
                         "',SelectProcess=" + objVSubConPO.SelectProcess + ",DeliveryDate='" + objVSubConPO.DeliveryDate.ToString("yyyy/MM/dd hh:mm:ss") + 
                         "',RefOpenPOId=" + objVSubConPO.RefOpenPOId + ",ScopeOfSupplyId=" + objVSubConPO.ScopeOfSupplyId + ",IsRegularPO=" + objVSubConPO.IsRegularPO + 
                         " WHERE POId = " + objVSubConPO.POId + "";
            }
            return (General.Execute_Query(tQuery));
        }

        public void SaveGridSubPO(DataTable tTable, string tPOId)
        {
            string tQuery = "";

            //General.Insert_Update_Delete("delete from SubConPOsub where POId = " + tPOId + "");
            foreach (DataRow dRow in tTable.Rows)
            {
                //if(dRow["ItmCancl"]) == false)
                //bool chk = false;
                //if (Convert.ToBoolean(dRow["ItmCancl"]) == false)
              
                //    chk = false;
                //else
                //    chk = true;
                tQuery = "INSERT INTO SubConPOsub(POId,SlNo,ItemId,UOM,Qty,Rate,Discount,QtyToReci,QtyToSend,ItmCancl,SGST,CGST,IGST,DueDate,Amount,QuoteId,ForPartId) VALUES " +
                      "(" + dRow["POId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," + dRow["Rate"] + "," + dRow["Discount"] + "," + 
                      dRow["Qty"] + "," + dRow["Qty"] + "," + dRow["ItmCancl"] + ",'" + dRow["SGST"] + "','" + dRow["CGST"] + "','" + dRow["IGST"] + "','" + 
                      Convert.ToDateTime(dRow["DueDate"]).ToString("yyyy/MM/dd hh:mm:ss") + "'," + dRow["Amount"] + "," + dRow["QuoteId"] + "," + dRow["ForPartId"] + ")";

                General.Execute_Query(tQuery);


                //tQuery = "INSERT INTO PurchPOsub(POId,SlNo,ItemId,UOM,Qty,Rate,QtyToReci,ItmCancl,SGST,CGST,IGST,DueDate,IndentId,QuoteId,ChangeQuote,ForPartId,HSNId,BCD,CustomsCess_Surcharge) VALUES " +
                //                  "(" + dRow.Cells["PoId"].Value + "," + dRow.Cells["SlNo"].Value + "," + dRow.Cells["ItemId"].Value + ",'" + dRow.Cells["UOM"].Value + "'," + dRow.Cells["Qty"].Value + "," + dRow.Cells["Rate"].Value +
                //                  "," + dRow.Cells["Qty"].Value + "," + Convert.ToInt32(dRow.Cells["ItmCancl"].Value) + "," + dRow.Cells["SGST"].Value + "," + dRow.Cells["CGST"].Value + "," + dRow.Cells["IGST"].Value +
                //                 ",'" + (Convert.ToDateTime(dRow.Cells["DueDate"].Value)).ToString("yyyy/MM/dd hh:mm:ss") + "'," + dRow.Cells["IndentId"].Value + "," + dRow.Cells["QuoteId"].Value + "," + Convert.ToInt32(dRow.Cells["ChangeQuote"].Value) + "," + dRow.Cells["ForPartId"].Value + "," + (dRow.Cells["HSNId"].Value == null ? 0 : dRow.Cells["HSNId"].Value) + "," + (dRow.Cells["BCD"].Value == null ? 0 : dRow.Cells["BCD"].Value) + "," + (dRow.Cells["CustomsCess_Surcharge"].Value == null ? 0 : dRow.Cells["CustomsCess_Surcharge"].Value) + ")";
                ////,'" +  (Convert.ToDateTime(dRow.Cells["DueDate"].Value)).ToString("yyyy/MM/dd hh:mm:ss") + "'
                //General.Execute_Query(tQuery);
            }

            foreach (DataTable Tbl in Variabl.gSubConPOProcessDetails)
            {
                if (Tbl != null && Tbl.Rows.Count>0)
                {
                    General.Insert_Update_Delete("Delete from SubConPOProcessDetails Where RefPOId=" + Tbl.Rows[0]["RefPOId"] + " and RefItemId=" + Tbl.Rows[0]["RefItemId"]);
                    foreach (DataRow dRowProcess in Tbl.Rows)
                    {

                        tQuery = "INSERT INTO SubConPOProcessDetails (RefPOId,RefItemId,ProcId,SProcessid,RefForPartId) VALUES " +
                           "(" + dRowProcess["RefPOId"] + "," + dRowProcess["RefItemId"] + "," + dRowProcess["ProcId"] + "," + dRowProcess["SProcessid"] + "," +
                             dRowProcess["RefForPartId"] + ")";

                        General.Execute_Query(tQuery);
                    }
                }
            }

        }

        public bool check_For_Duplication(string tPONo, int tVendId, int tPOId, bool new_flag)
        {
            bool tResult;
            if (new_flag == true)
            {
                tResult = General.Chk_Rec_Exist("select * from SubConPO where PONo='" + tPONo.Trim(' ').Replace("'", "''") + "' and VendId=" + tVendId);
            }
            else
            {
                tResult = General.Chk_Rec_Exist("select * from SubConPO where PONo='" + tPONo.Trim(' ').Replace("'", "''") + "' and VendId=" + tVendId + " and PoId <>" + tPOId);
            }
            return tResult;
        }

        public DataTable LoadDrwCodeDescriptionDetls(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,CompRefNo,DrawingRevNo from Item where ItemId=" + tItemId + "");
            return table;
        }

        public bool CountSubConPO()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select * from SubConPO where CompanyId = " + Variabl.gCompanyId + "");

            return tResult;
        }

        public clsVSubConPO GetSubConPO(string tPOId)
        {
            clsVSubConPO objVSubConPO = new clsVSubConPO();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from SubConPO where POId = " + tPOId + " ");

            if (table.Rows.Count > 0)
            {
                objVSubConPO.POId = Convert.ToInt32(table.Rows[0]["POId"].ToString());
                objVSubConPO.PONo = table.Rows[0]["PONo"].ToString();
                objVSubConPO.PODate = Convert.ToDateTime(table.Rows[0]["PODate"].ToString());
                objVSubConPO.VendId = Convert.ToInt32(table.Rows[0]["VendId"].ToString());
                objVSubConPO.ValidFrom = Convert.ToDateTime(table.Rows[0]["ValidFrom"].ToString());
                objVSubConPO.ValidTo = Convert.ToDateTime(table.Rows[0]["ValidTo"].ToString());
                objVSubConPO.Remark = table.Rows[0]["Remark"].ToString();
                objVSubConPO.ReTrkRej = Convert.ToBoolean(table.Rows[0]["ReTrkRej"].ToString());
                objVSubConPO.Val = Convert.ToDecimal(table.Rows[0]["PurchVal"].ToString());
                if (table.Rows[0]["Cancl"]==null)
                {
                    table.Rows[0]["Cancl"] = 0;
                }
                else
                {
                  objVSubConPO.cncl = Convert.ToBoolean(table.Rows[0]["Cancl"]);
                }
               
                objVSubConPO.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
                objVSubConPO.CusPONo = (table.Rows[0]["CustomerPoNO"].ToString());
                objVSubConPO.CustomerId = (table.Rows[0]["CustId"].ToString());
                objVSubConPO.Quote = (table.Rows[0]["RefQuoteNo"].ToString());
                objVSubConPO.WorkOrderNo = (table.Rows[0]["WoNo"].ToString());
                objVSubConPO.QuoteDate = Convert.ToDateTime(table.Rows[0]["QuoteDate"].ToString());
                objVSubConPO.IsOpenPO = Convert.ToBoolean(table.Rows[0]["IsOpenPO"]);
                objVSubConPO.IsSchedulePO = Convert.ToBoolean(table.Rows[0]["IsSchedulePO"]);
                objVSubConPO.PoType = (table.Rows[0]["POType"].ToString());
                objVSubConPO.SGST = Convert.ToDecimal(table.Rows[0]["SGST"].ToString());
                objVSubConPO.CGST = Convert.ToDecimal(table.Rows[0]["CGST"].ToString());
                objVSubConPO.IGST = Convert.ToDecimal(table.Rows[0]["IGST"].ToString());
                objVSubConPO.CurrencyType = Convert.ToInt32(table.Rows[0]["CurrencyId"]);
                objVSubConPO.DeliveryDate = Convert.ToDateTime(table.Rows[0]["DeliveryDate"].ToString());
                objVSubConPO.PaymentTerms = Convert.ToDouble(table.Rows[0]["PaymentTerms"].ToString());
                objVSubConPO.TermsId = Convert.ToInt32(table.Rows[0]["TermsId"].ToString());
                objVSubConPO.termsconditons = Convert.ToString(table.Rows[0]["termsconditons"].ToString());
                objVSubConPO.Note = Convert.ToString(table.Rows[0]["Note"].ToString());

                if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
                {
                    objVSubConPO.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                    objVSubConPO.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
                }
                if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
                {
                    objVSubConPO.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                    objVSubConPO.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
                }
                if (Convert.ToInt16(table.Rows[0]["ReviewedBy"].ToString()) > 0)
                    objVSubConPO.ReviewedBy = Convert.ToInt16(table.Rows[0]["ReviewedBy"].ToString());
                if (Convert.ToInt16(table.Rows[0]["ApprovedBy"].ToString()) > 0)
                    objVSubConPO.ApprovedBy = Convert.ToInt16(table.Rows[0]["ApprovedBy"].ToString());

                objVSubConPO.KindAttn = (table.Rows[0]["KindAttn"].ToString());
                objVSubConPO.SelectProcess = Convert.ToInt32(table.Rows[0]["SelectProcess"].ToString());
                objVSubConPO.ScopeOfSupplyId = Convert.ToInt32(table.Rows[0]["ScopeOfSupplyId"].ToString());
                objVSubConPO.IsRegularPO = Convert.ToBoolean(table.Rows[0]["IsRegularPO"]);
                objVSubConPO.RefOpenPOId= Convert.ToInt32(table.Rows[0]["RefOpenPOId"].ToString());
            }
            return objVSubConPO;
        }


        public DataTable GetGridSubConPO(string tPOId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from SubConPOsub where POId = " + tPOId + " order by SlNo");
            return table;
        }

        public bool DeleteSubConPO(string tPOId, DataTable tTable)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {               
                tQuery = " delete from SubConPOsub where POId = " + tPOId + "";               
                General.Execute_Query(tQuery);
            }
            tQuery = "";
            tQuery = " delete from SubConPO where POId = " + tPOId + "";
            return (General.Execute_Query(tQuery));
        }

        public bool cnclpo(string POId)
        {
            string tquery;
            tquery = "UPDATE SubConPO SET Cancl= true  WHERE POId = " + POId + "";
            return (General.Execute_Query(tquery));
        }

        public void ModifyGridSubPO(DataTable tTable, int tPOId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                bool chk = false;
                if (Convert.ToBoolean(dRow["ItmCancl"]) == false)
                    chk = false;
                else
                    chk = true;
                DataTable table = General.Get_DBRec_Details("select * from SubConPOsub where poid=" + tPOId + " and slno=" + dRow["SlNo"]);
                if (table.Rows.Count > 0)
                {
                    tQuery = "UPDATE SubConPOsub set Qty =" + dRow["Qty"] + ",Rate =" + dRow["Rate"] + ",Discount =" + dRow["Discount"] + ",QtyToSend =" + (Convert.ToDecimal(dRow["Qty"]) - (Convert.ToDecimal(table.Rows[0]["Qty"].ToString()) - Convert.ToDecimal(table.Rows[0]["QtyToSend"].ToString()))) + ",QtyToReci=" + (Convert.ToDecimal(dRow["Qty"]) - (Convert.ToDecimal(table.Rows[0]["Qty"].ToString()) - Convert.ToDecimal(table.Rows[0]["QtyToReci"].ToString()))) + ",ItmCancl=" + chk + ",SGST='" + dRow["SGST"] + "',CGST ='" + dRow["CGST"] + "',IGST ='" + dRow["IGST"] + "',DueDate ='" + Convert.ToDateTime(dRow["DueDate"]).ToString("yyyy/MM/dd hh:mm:ss") + "',Amount=" + dRow["Amount"] + ",Process='" + dRow["Process"] + "',Specification='" + dRow["Specification"] + "'    where poid=" + tPOId + " and slno=" + dRow["SlNo"] + "";
                }
                else
                {
                    tQuery = "INSERT INTO SubConPOsub(POId,SlNo,ItemId,UOM,Qty,Rate,Discount,QtyToSend,QtyToReci,ItmCancl,SGST,CGST,IGST,DueDate,AmountProcess,Specification,ForPartId ) VALUES " +
                          "(" + dRow["POId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," + dRow["Rate"] + "," + dRow["Discount"] + "," + dRow["Qty"] + "," + dRow["Qty"] + "," + chk + ",'" + dRow["SGST"] + "','" + dRow["CGST"] + "','" + dRow["IGST"] + "','" + Convert.ToDateTime(dRow["DueDate"]).ToString("yyyy/MM/dd hh:mm:ss") + "'," + dRow["Amount"] + ",'" + dRow["Process"] + "','" + dRow["Specification"] + "'," + dRow["ForPartId"] + ")";
                }
                General.Execute_Query(tQuery);
            }
            chk_for_POId_for_completion_of_work(tPOId);
        }


        public void chk_for_POId_for_completion_of_work(int tPOId) //'finished the table names
        {
            try
            {
                DataTable Table = General.Get_DBRec_Details("select sum(QtyToReci) As QtyToReci from SubConPOsub where POId=" + tPOId);
                if (Table.Rows.Count != 0)
                {
                    if (Table.Rows[0]["QtyToReci"].ToString() != null)
                        if (Convert.ToInt16(Table.Rows[0]["QtyToReci"].ToString()) <= 0)
                            General.Insert_Update_Delete("update SubConPO set POTally=True where POId=" + tPOId);
                        else
                            General.Insert_Update_Delete("update SubConPO set POTally=false where POId=" + tPOId);
                }

                Table = General.Get_DBRec_Details("select sum(QtyToSend) As QtyToSend from SubConPOsub where POId=" + tPOId);
                if (Table.Rows.Count != 0)
                {
                    if (Table.Rows[0]["QtyToSend"].ToString() != null)
                        if (Convert.ToInt16(Table.Rows[0]["QtyToSend"].ToString()) <= 0)
                            General.Insert_Update_Delete("update SubConPO set POTallyS=True where POId=" + tPOId);
                        else
                            General.Insert_Update_Delete("update SubConPO set POTallyS=false where POId=" + tPOId);
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        public DataTable LoadDescriptionDetails(int tItemId)
        {
            DataTable table = new DataTable();

            table = General.Get_DBRec_Details("select * from Item where ItemId=" + tItemId + "");

            return table;
        }


    }
}
