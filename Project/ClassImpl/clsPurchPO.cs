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
    class clsPurchPO
    {
        public void Load_Vendor(ComboBox cmbVendor, ComboBox cmbCurrency, ComboBox cmbKindAttn)
        {
            //General.Load_Combo(cmbVendor, "select VendId,VendName from Vendor Where Purchase=true Order by VendName");
            
            General.Load_Combo(cmbVendor, "select Distinct V.VendId,V.VendName from Vendor V,PurchaseQuote PQ Where V.VendId=PQ.VendId  Order by V.VendName");
            General.Load_Combo(cmbCurrency, "select CurrencyId,CurrencyName from Currencytype Order by CurrencyName");
            General.Load_Combo(cmbKindAttn, "select VendId,Contact from Vendor Where Purchase=true Order by VendName");

        }

       


        public clsVPurchPO GetVendorId(string tVendorName)
        {
            clsVPurchPO objVPurchPO = new clsVPurchPO();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select VendId,VendAddr from Vendor where IsActive=false and VendName='" + tVendorName + "'");
            if (table.Rows.Count > 0)
            {
                objVPurchPO.VendorId = Convert.ToInt16(table.Rows[0]["VendId"].ToString());
                objVPurchPO.Address = table.Rows[0]["VendAddr"].ToString();
            }          
           
            return objVPurchPO;
        }



        public DataTable LoadDescriptionDetails(string tItemCode)
        {
            DataTable table = new DataTable();

            table = General.Get_DBRec_Details("select * from Item where ItemCode='" + tItemCode.Replace("'", "''") + "'");

            return table;
        }


        public bool SavePurchPO(clsVPurchPO objVPurchPO, int NoOfItems)
        {
            string tQuery = "";

            tQuery = "INSERT INTO PurchPO (PONo,PODate,VendId,Remark,PurchVal,NoOfItems,RefQuoteNo,RefQuoteDate,KindAttn,body,companyId,SGST,CGST,IGST,IsOpenPO," +
                "IsSchedulePO,CurrencyId,CreatedBy,CreatedOn,TermsId,PaymentTerms,IndentId,PackingCharges,TransportCharges,DeliveryDate,Note,MultiRMLength," + 
                "MultiRMWidth,MultiRMThickness,MultiPartFormId,MultiRMWeigth,MultiForPartNoQty,MultiRMQty,POPrefix,VendorTypeId,ImportPO,DeliveryTerms,PriceTerms,RevisionNo,IsRegularPO) VALUES " +
                "('" + objVPurchPO.PONo + "','" + objVPurchPO.PODate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVPurchPO.VendorId + ",'" + 
                objVPurchPO.Remarks + "'," + objVPurchPO.Val + "" + "," + NoOfItems + ",'" + objVPurchPO.RefQuoteNo + "','" + 
                objVPurchPO.RefQuoteDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVPurchPO.KindAttn + "','" + objVPurchPO.Terms + "'," + objVPurchPO.CompanyId + 
                "," + objVPurchPO.SGST + "," + objVPurchPO.CGST + "," + objVPurchPO.IGST + "," + objVPurchPO.OpenPO + "," + objVPurchPO.SchedulePO + ", " + 
                objVPurchPO.CurrencyType + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVPurchPO.TermsId + "," +
                objVPurchPO.PaymentTerms + "," + objVPurchPO.RefIndentId + "," + objVPurchPO.PackingCharges + "," + objVPurchPO.TransportCharges +
                ",'" + objVPurchPO.DeliveryDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVPurchPO.Note + "'," + objVPurchPO.MultiRMLength + "," + objVPurchPO.MultiRMWidth + "," + objVPurchPO.MultiRMThickness +
                "," + objVPurchPO.MultiPartFormId + "," + objVPurchPO.MultiRMWeigth + "," + objVPurchPO.MultiForPartNoQty + "," + objVPurchPO.MultiRMQty + ",'" + 
                objVPurchPO.Prefix + "',"+ objVPurchPO.VendorTypeId + "," + objVPurchPO.ImportPO + ",'"+ objVPurchPO.DeliveryTerms + "','"+ 
                objVPurchPO.PriceTerms + "'," + objVPurchPO.RevisionNo + "," + objVPurchPO.RegularPO + ")";
      
            return (General.Execute_Query(tQuery));
        }


        public void delete_details_POId_from_DB(string tPOId)
        {
            General.Insert_Update_Delete("delete from PurchPOSub where POId = " + tPOId + "");
        }


        public void SaveGridPurchPO(DataGridView tTable, string tPOId, bool NewRecord)
        {
            string tQuery = "";

            foreach (DataGridViewRow dRow in tTable.Rows)
            {
              
                if (Convert.IsDBNull(dRow.Cells["Selected"].Value) == false)
                {
                    if (Convert.ToBoolean(dRow.Cells["Selected"].Value) == true)
                    {
                        if (NewRecord == true)
                        {
                            tQuery = "INSERT INTO PurchPOsub(POId,SlNo,ItemId,UOM,Qty,Rate,QtyToReci,ItmCancl,SGST,CGST,IGST,DueDate,IndentId,QuoteId,ChangeQuote,ForPartId,HSNId,BCD,CustomsCess_Surcharge,Remarks) VALUES " +
                                  "(LAST_INSERT_ID()," + dRow.Cells["SlNo"].Value + "," + dRow.Cells["ItemId"].Value + ",'" + dRow.Cells["UOM"].Value + "'," + dRow.Cells["Qty"].Value + "," + dRow.Cells["Rate"].Value +
                                  "," + dRow.Cells["Qty"].Value + "," + Convert.ToInt32(dRow.Cells["ItmCancl"].Value) + "," + dRow.Cells["SGST"].Value + "," + dRow.Cells["CGST"].Value + "," + dRow.Cells["IGST"].Value +
                                 ",'" + (Convert.ToDateTime(dRow.Cells["DueDate"].Value)).ToString("yyyy/MM/dd hh:mm:ss") + "'," + dRow.Cells["IndentId"].Value + "," + dRow.Cells["QuoteId"].Value + "," + 
                                 Convert.ToInt32(dRow.Cells["ChangeQuote"].Value) + "," + dRow.Cells["ForPartId"].Value + "," + (dRow.Cells["HSNId"].Value == null?0: dRow.Cells["HSNId"].Value) + 
                                 "," + (dRow.Cells["BCD"].Value == null?0:dRow.Cells["BCD"].Value) + "," + (dRow.Cells["CustomsCess_Surcharge"].Value == null?0:dRow.Cells["CustomsCess_Surcharge"].Value) + 
                                 ",'" + dRow.Cells["Remarks"].Value + "')";
                            //,'" +  (Convert.ToDateTime(dRow.Cells["DueDate"].Value)).ToString("yyyy/MM/dd hh:mm:ss") + "'
                            General.Execute_Query(tQuery);
                        }
                        else
                        {
                            tQuery = "INSERT INTO PurchPOsub(POId,SlNo,ItemId,UOM,Qty,Rate,QtyToReci,ItmCancl,SGST,CGST,IGST,DueDate,IndentId,QuoteId,ChangeQuote,ForPartId,HSNId,BCD,CustomsCess_Surcharge,Remarks) VALUES " +
                                  "(" + dRow.Cells["PoId"].Value  + "," + dRow.Cells["SlNo"].Value + "," + dRow.Cells["ItemId"].Value + ",'" + dRow.Cells["UOM"].Value + "'," + dRow.Cells["Qty"].Value + "," + dRow.Cells["Rate"].Value +
                                  "," + dRow.Cells["Qty"].Value + "," + Convert.ToInt32(dRow.Cells["ItmCancl"].Value) + "," + dRow.Cells["SGST"].Value + "," + dRow.Cells["CGST"].Value + "," + dRow.Cells["IGST"].Value +
                                 ",'" + (Convert.ToDateTime(dRow.Cells["DueDate"].Value)).ToString("yyyy/MM/dd hh:mm:ss") + "'," + dRow.Cells["IndentId"].Value + "," + dRow.Cells["QuoteId"].Value + "," + 
                                 Convert.ToInt32(dRow.Cells["ChangeQuote"].Value) + "," + dRow.Cells["ForPartId"].Value + "," + (dRow.Cells["HSNId"].Value == null?0: dRow.Cells["HSNId"].Value) + 
                                 "," + (dRow.Cells["BCD"].Value == null?0: dRow.Cells["BCD"].Value )+ "," + (dRow.Cells["CustomsCess_Surcharge"].Value == null ? 0 : dRow.Cells["CustomsCess_Surcharge"].Value) + 
                                 ",'" + dRow.Cells["Remarks"].Value + "')";
                            //,'" +  (Convert.ToDateTime(dRow.Cells["DueDate"].Value)).ToString("yyyy/MM/dd hh:mm:ss") + "'
                            General.Execute_Query(tQuery);
                        }


                        //Update to Indent Sub Table
                        General.Insert_Update_Delete("update PurchaseIndentSub set POBalQty = POBalQty - " + dRow.Cells["Qty"].Value + " where ForPartNoId = " + dRow.Cells["ForPartId"].Value + " and  ItemId=" + dRow.Cells["ItemId"].Value + " and IndentId= " + dRow.Cells["IndentId"].Value);

                        if (General.Retrieve_Double("Select Sum(POBalQty) from PurchaseIndentSub Where IndentId=" + dRow.Cells["IndentId"].Value) == 0)
                        {
                            General.Insert_Update_Delete("Update PurchaseIndent Set IndentTally=true Where IndentId=" + dRow.Cells["IndentId"].Value);
                        }
                        //End of Update to IndentSub Table
                    }
                }

            }
        }
    
        public bool UpdatePurchPO(clsVPurchPO objVPurchPO, int NoOfItems)
        {
            string tQuery = "";
            //Jagannath 16/01/2020 Once PO is approved and then edited, it need to be approved again. Hence during update ApprovedBy will be 0
            tQuery = "UPDATE PurchPO SET PONo= '" + objVPurchPO.PONo + "',PODate='" + objVPurchPO.PODate.ToString("yyyy/MM/dd hh:mm:ss")  + "',VendId = " + objVPurchPO.VendorId + 
                ",RefQuoteNo='" + objVPurchPO.RefQuoteNo + "',RefQuoteDate='" + objVPurchPO.RefQuoteDate.ToString("yyyy/MM/dd hh:mm:ss")  + "',KindAttn='" + objVPurchPO.KindAttn + "',body='" + objVPurchPO.Terms + "'" +
                         ",Remark='" + objVPurchPO.Remarks + "',PurchVal = " + objVPurchPO.Val + ",NoOfItems= " + NoOfItems + "" +
                         ",CompanyId= " + objVPurchPO.CompanyId + ",SGST= " + objVPurchPO.SGST + ",CGST= " + objVPurchPO.CGST + ",IGST= " + objVPurchPO.IGST + 
                         ", CurrencyId = " + objVPurchPO.CurrencyType + ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + 
                         "',IndentId=" + objVPurchPO.IndentId + ",TermsId=" + objVPurchPO.TermsId + ",PaymentTerms=" + objVPurchPO.PaymentTerms +
                         //",ReviewedBy=" + objVPurchPO.ReviewedBy + ",ApprovedBy=" + objVPurchPO.ApprovedBy + ",PackingCharges=" + objVPurchPO.PackingCharges +
                         ",ReviewedBy=" + objVPurchPO.ReviewedBy + ",ApprovedBy=" + objVPurchPO.ApprovedBy + ",PackingCharges=" + objVPurchPO.PackingCharges +
                         ",TransportCharges=" + objVPurchPO.TransportCharges + ",DeliveryDate='" + objVPurchPO.DeliveryDate.ToString("yyyy/MM/dd hh:mm:ss") + 
                         "',Note='" + objVPurchPO.Note + "',MultiRMLength =" + objVPurchPO.MultiRMLength + ",MultiRMWidth= " + objVPurchPO.MultiRMWidth + ",MultiRMThickness = " + objVPurchPO.MultiRMThickness +
                         ",MultiPartFormId = " + objVPurchPO.MultiPartFormId + ",MultiRMWeigth = " + objVPurchPO.MultiRMWeigth + ",MultiForPartNoQty = " + objVPurchPO.MultiForPartNoQty + 
                         ",MultiRMQty = " + objVPurchPO.MultiRMQty + ",POPrefix = '" + objVPurchPO.Prefix + "',VendorTypeId = " + objVPurchPO.VendorTypeId + 
                         ",ImportPO = " + objVPurchPO.ImportPO + ",DeliveryTerms = '" + objVPurchPO.DeliveryTerms +
                         "',PriceTerms = '" + objVPurchPO.PriceTerms + "',RevisionNo=" + objVPurchPO.RevisionNo + ",IsRegularPO=" + objVPurchPO.RegularPO +
                         ",IsSchedulePO=" + objVPurchPO.SchedulePO + ",IsOpenPO=" + objVPurchPO.OpenPO + " WHERE POId = " + objVPurchPO.POId + "";

            return (General.Execute_Query(tQuery));
        }


        public bool check_For_Duplication(string tPONo, int tVendId, int tPOId, bool new_flag)
        {
            bool tResult;
            if (new_flag == true)
            {
                tResult = General.Chk_Rec_Exist("select Count(*) from PurchPO where PONo='" + tPONo.Trim(' ').Replace("'", "''") + "' and VendId=" + tVendId);
            }
            else
            {
                tResult = General.Chk_Rec_Exist("select Count(*) from PurchPO where PONo='" + tPONo.Trim(' ').Replace("'", "''") + "' and VendId=" + tVendId + " and PoId <>" + tPOId);
            }
            return tResult;
        }



        public bool DeletePurchPO(string tPOId,DataGridView tTable)
        {
            double Qty;
            foreach (DataGridViewRow dRow in tTable.Rows)
            {
               
                        Qty = General.Retrieve_Double("Select Qty from PurchPoSub Where POId = " + tPOId + " and  ItemId = " + dRow.Cells["ItemId"].Value + " and IndentId = " + dRow.Cells["IndentId"].Value + " and  ForPartId = " + dRow.Cells["ForPartId"].Value + " and  SlNo = " + dRow.Cells["SlNo"].Value);
                        General.Insert_Update_Delete("Update PurchaseIndentSub Set POBalQty= POBalQty +" + Qty + " Where ItemId = " + dRow.Cells["ItemId"].Value + " and ForPartNoId = " + dRow.Cells["ForPartId"].Value + " and IndentId = " + dRow.Cells["IndentId"].Value);
                        
                        General.Insert_Update_Delete("Update PurchaseIndent Set IndentTally=false Where IndentId= " + dRow.Cells["IndentId"].Value);
                  
            }
            string tQuery = "";

            tQuery = " delete from PurchPOsub where POId = " + tPOId + "";



            //tQuery = " update PurchPO set Delete = true,DeleteDate = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' from PurchPO  where POId = " + tPOId + "";
            //General.Execute_Query(tQuery);

            tQuery = "";
            tQuery = " delete from PurchPO where POId = " + tPOId + "";
            return (General.Execute_Query(tQuery));

        }

        public bool CountPurchPO()
        {
            //bool tResult;
            //tResult = General.Chk_Rec_Exist("Select count(*) from PurchPO where CompanyId = " + Variabl.gCompanyId + "");

            //return tResult;
            string tQuery = "";

            tQuery = "Select Count(*) As tCount from PurchPO where CompanyId = " + Variabl.gCompanyId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
                return false;
            else
                return true;


          
        }




        public clsVPurchPO GetPurchPO(string tPOId)
        {
            clsVPurchPO objVPurchPO = new clsVPurchPO();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from PurchPO where POId = " + tPOId + " ");


            objVPurchPO.POId = Convert.ToInt32(table.Rows[0]["POId"].ToString());
            //objVPurchPO.Prefix = General.Retrieve_Name("select PrefixPO from misc");
            objVPurchPO.PONo = table.Rows[0]["PONo"].ToString();
            objVPurchPO.PODate = Convert.ToDateTime(table.Rows[0]["PODate"].ToString());

            objVPurchPO.VendorId = Convert.ToInt32(table.Rows[0]["VendId"].ToString());
           // objVPurchPO.Address = General.Retrieve_Name("Select VendAddr from VENDOR where VendId="+ objVPurchPO.VendorId + "");
            //objVPurchPO.ValidFrom = Convert.ToDateTime(table.Rows[0]["ValidFrom"].ToString());
            //objVPurchPO.ValidTo = Convert.ToDateTime(table.Rows[0]["ValidTo"].ToString());
            objVPurchPO.RefQuoteNo = table.Rows[0]["RefQuoteNo"].ToString();
            objVPurchPO.RefQuoteDate = Convert.ToDateTime(table.Rows[0]["RefQuoteDate"].ToString());
            objVPurchPO.KindAttn = table.Rows[0]["KindAttn"].ToString();
            objVPurchPO.SGST = Convert.ToDecimal(table.Rows[0]["SGST"].ToString());
            //objVPurchPO.SGSTValue = Convert.ToDecimal(table.Rows[0]["SGSTValue"].ToString());
            objVPurchPO.CGST = Convert.ToDecimal(table.Rows[0]["CGST"].ToString());
           // objVPurchPO.CGSTValue = Convert.ToDecimal(table.Rows[0]["CGSTValue"].ToString());
            objVPurchPO.IGST = Convert.ToDecimal(table.Rows[0]["IGST"].ToString());
          //  objVPurchPO.IGSTValue = Convert.ToDecimal(table.Rows[0]["IGSTValue"].ToString());
            objVPurchPO.Remarks = table.Rows[0]["Remark"].ToString();
            //objVPurchPO.TestCert = Convert.ToBoolean(table.Rows[0]["IsTestCert"].ToString());
            //objVPurchPO.ReTrkRej = Convert.ToBoolean(table.Rows[0]["ReTrkRej"].ToString());
            objVPurchPO.Val = Convert.ToDecimal(table.Rows[0]["PurchVal"].ToString());
            objVPurchPO.Terms = table.Rows[0]["body"].ToString();
            objVPurchPO.PaymentTerms = Convert.ToDouble(table.Rows[0]["PaymentTerms"].ToString());
            objVPurchPO.TermsId = Convert.ToInt32(table.Rows[0]["TermsId"].ToString());
            objVPurchPO.CurrencyType = Convert.ToInt32(table.Rows[0]["CurrencyId"]);
            // Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["RMCost"]) ? "0" : Table.Rows[0]["RMCost"]);
            objVPurchPO.Cancl = Convert.ToBoolean(Convert.IsDBNull(table.Rows[0]["Cancl"]) ? false : table.Rows[0]["Cancl"]);
            objVPurchPO.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVPurchPO.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVPurchPO.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVPurchPO.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVPurchPO.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ReviewedBy"].ToString()) > 0)
                objVPurchPO.ReviewedBy = Convert.ToInt16(table.Rows[0]["ReviewedBy"].ToString());
            if (Convert.ToInt16(table.Rows[0]["ApprovedBy"].ToString()) > 0)
                objVPurchPO.ApprovedBy = Convert.ToInt16(table.Rows[0]["ApprovedBy"].ToString());
            if (Convert.ToBoolean(table.Rows[0]["IsOpenPO"]) == true)
                objVPurchPO.OpenPO = true;
            if (Convert.ToBoolean(table.Rows[0]["IsSchedulePO"]) == true)
                objVPurchPO.SchedulePO = true;

            objVPurchPO.RefIndentId = Convert.ToInt16(table.Rows[0]["IndentId"].ToString());
            objVPurchPO.PackingCharges = Convert.ToDouble(table.Rows[0]["PackingCharges"].ToString());
            objVPurchPO.TransportCharges = Convert.ToDouble(table.Rows[0]["TransportCharges"].ToString());
            
            objVPurchPO.DeliveryDate = Convert.ToDateTime(table.Rows[0]["DeliveryDate"].ToString());
            objVPurchPO.Note = table.Rows[0]["Note"].ToString();
            objVPurchPO.Prefix = table.Rows[0]["POPrefix"].ToString();
            Variabl.MultiRMLength = Convert.ToDouble(table.Rows[0]["MultiRMLength"].ToString());
            Variabl.MultiRMThickness = Convert.ToDouble(table.Rows[0]["MultiRMThickness"].ToString());
            Variabl.MultiRMWeigth = Convert.ToDouble(table.Rows[0]["MultiRMWeigth"].ToString());
            Variabl.MultiRMWidth = Convert.ToDouble(table.Rows[0]["MultiRMWidth"].ToString());
            Variabl.MultiPartFormId = Convert.ToInt32(table.Rows[0]["MultiPartFormId"].ToString());
            Variabl.MultiRMQty = Convert.ToInt32(table.Rows[0]["MultiRMQty"].ToString());
            objVPurchPO.VendorTypeId = Convert.ToInt32(table.Rows[0]["VendorTypeId"].ToString());
            objVPurchPO.ImportPO = Convert.ToBoolean(table.Rows[0]["ImportPO"]);
            objVPurchPO.DeliveryTerms = table.Rows[0]["DeliveryTerms"].ToString();
            objVPurchPO.PriceTerms = table.Rows[0]["PriceTerms"].ToString();
            objVPurchPO.RevisionNo= Convert.ToInt32(table.Rows[0]["RevisionNo"].ToString());

            if (Convert.ToBoolean(table.Rows[0]["MultiForPartNoQty"]) == true)
                objVPurchPO.MultiForPartNoQty = true;

            if (Convert.ToBoolean(table.Rows[0]["IsRegularPO"]) == true)
                objVPurchPO.RegularPO = true;






            return objVPurchPO;
        }

        public DataTable GetGridPurchPO(string tPOId)
        {

            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from PurchPOsub POS where POId = " + tPOId + " order by SlNo");

            table.Columns.Add("ItemCode");
            table.Columns.Add("ItemName");
            return table;
        }


        public DataTable LoadItemCodeName(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit,FTCode from Item where ItemId=" + tItemId + "");
            return table;
        }


        public void write_details_POId_to_DB_POModified(DataGridView tTable, string tPOId)
        {
            string tQuery = "";
            foreach (DataGridViewRow dRow in tTable.Rows)
            {
                
                //bool chk = false;
                //if (Convert.ToBoolean(dRow.Cells["ItmCancl"]) == false)
                //    chk = false;
                //else
                //    chk = true;

                                                            //select * from PurchPoSub where poid=" & Val(txtId) & " and slno=" & Val(msflex.TextMatrix(i, 0)
                DataTable table = General.Get_DBRec_Details("select * from PurchPOSub where poid=" + tPOId + " and slno=" + dRow.Cells["SlNo"].Value);
                if (table.Rows.Count > 0)
                {
                    tQuery = "UPDATE PurchPOSub set Qty=" + dRow.Cells["Qty"].Value + ",Rate=" + dRow.Cells["Rate"].Value + 

                        ", QtyToReci =  " + dRow.Cells["Qty"].Value + ", ItmCancl=" + Convert.ToInt32(dRow.Cells["ItmCancl"].Value) + ",DueDate='" + (Convert.ToDateTime(dRow.Cells["DueDate"].Value)).ToString("yyyy/MM/dd hh:mm:ss") + "' where poid=" + tPOId + " and slno=" + dRow.Cells["SlNo"].Value + "";
                }
                  //  QtyToReci=" + (Convert.ToDecimal(dRow.Cells["Qty"].Value) - (Convert.ToDecimal(table.Rows[0]["Qty"].ToString()) - Convert.ToDecimal(table.Rows[0]["QtyToReci"].ToString())))
                else
                {
                    tQuery = "INSERT INTO PurchPOSub (POId,SlNo,ItemId,Qty,Rate,QtyToReci,ItmCancl,DueDate) VALUES " +
                          "(" + Variabl.gViewValue + "," + dRow.Cells["SlNo"].Value + "," + dRow.Cells["ItemId"].Value + "," + dRow.Cells["Qty"].Value +
                          "," + dRow.Cells["Rate"].Value + "," + dRow.Cells["Qty"].Value + "," + Convert.ToInt32(dRow.Cells["ItmCancl"].Value) + ",'" + (Convert.ToDateTime(dRow.Cells["DueDate"].Value)).ToString("yyyy/MM/dd hh:mm:ss") + "')";
                }
                General.Execute_Query(tQuery);
            }
            chk_for_POId_for_completion_of_work(tPOId);
        }

        public void chk_for_POId_for_completion_of_work(string tPOId) //'finished the table names
        {
            try
            {
                //select sum(QtyToReci) from PurchPOSub where POId=" & Val(txtId.Text)
                DataTable Table = General.Get_DBRec_Details("select sum(QtyToReci) as QtyToReci from PurchPOSub where POId=" + tPOId);
                if (Table.Rows.Count != 0)
                {
                    if (Table.Rows[0]["QtyToReci"].ToString() != null)
                        if (Convert.ToInt16(Table.Rows[0]["QtyToReci"].ToString()) <= 0)
                            //update PurchPO set POTally=True where POId=" & Val(txtId.Text)
                            General.Insert_Update_Delete("update PurchPO set POTally=True where POId=" + tPOId);
                        else
                            //Update PurchPO set POtally=false where POId=" & Val(txtId.Text)
                            General.Insert_Update_Delete("update PurchPO set POTally=false where POId=" + tPOId);
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


      

    }
}