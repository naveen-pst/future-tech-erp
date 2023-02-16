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
    class clsServicePO
    {
        public void Load_Vendor(ComboBox cmbVendor, ComboBox cmbCurrency, ComboBox cmbKindAttn)
        {
            //General.Load_Combo(cmbVendor, "select VendId,VendName from Vendor Where Purchase=true Order by VendName");
            General.Load_Combo(cmbVendor, "select Distinct V.VendId,V.VendName from Vendor V,ServiceQuotation PQ Where V.VendId=PQ.VendId  Order by V.VendName");
            General.Load_Combo(cmbCurrency, "select CurrencyId,CurrencyName from Currencytype Order by CurrencyName");
            General.Load_Combo(cmbKindAttn, "select VendId,Contact from Vendor Where Purchase=true Order by VendName");

        }

       


        public clsVServicePO GetVendorId(string tVendorName)
        {
            clsVServicePO objVServicePO = new clsVServicePO();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select VendId,VendAddr from Vendor where IsActive=false and VendName='" + tVendorName + "'");
            if (table.Rows.Count > 0)
            {
                objVServicePO.VendorId = Convert.ToInt16(table.Rows[0]["VendId"].ToString());
                objVServicePO.Address = table.Rows[0]["VendAddr"].ToString();
            }

            return objVServicePO;
        }



        public DataTable LoadDescriptionDetails(string tItemCode)
        {
            DataTable table = new DataTable();

            table = General.Get_DBRec_Details("select * from Services where ServiceCode='" + tItemCode.Replace("'", "''") + "'");

            return table;
        }


        public bool SavePurchPO(clsVServicePO objVServicePO, int NoOfItems)
        {
            string tQuery = "";

            tQuery = "INSERT INTO ServicePO (PONo,PODate,VendId,Remark,PurchVal,NoOfItems,RefQuoteNo,RefQuoteDate,KindAttn,body,companyId,SGST,CGST,IGST,IsOpenPO," +
                "IsSchedulePO,CurrencyId,CreatedBy,CreatedOn,TermsId,PaymentTerms,PackingCharges,Note,POPrefix,DeliveryDate,DeliveryTerms,PriceTerms) VALUES " +
                "('" + objVServicePO.PONo + "','" + objVServicePO.PODate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVServicePO.VendorId + ",'" + 
                objVServicePO.Remarks + "'," + objVServicePO.Val + "" + "," + NoOfItems + ",'" + objVServicePO.RefQuoteNo + "','" + 
                objVServicePO.RefQuoteDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVServicePO.KindAttn + "','" + objVServicePO.Terms + "'," + objVServicePO.CompanyId + 
                "," + objVServicePO.SGST + "," + objVServicePO.CGST + "," + objVServicePO.IGST + "," + objVServicePO.OpenPO + "," + objVServicePO.SchedulePO + ", " + 
                objVServicePO.CurrencyType + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVServicePO.TermsId + "," +
                objVServicePO.PaymentTerms  + "," + objVServicePO.PackingCharges + ",'" + objVServicePO.Note + "','" + objVServicePO.Prefix + "','"+ objVServicePO.DeliveryDate.ToString("yyyy/MM/dd HH:mm:ss") + "','"+ objVServicePO.DeliveryTerms + "','" + objVServicePO.PriceTerms + "')";
      
            return (General.Execute_Query(tQuery));
        }


        public void delete_details_POId_from_DB(string tPOId)
        {
            General.Insert_Update_Delete("delete from ServicePOSub where POId = " + tPOId + "");
        }


        public void SaveGridPurchPO(DataGridView tTable, string tPOId, bool NewRecord)
        {
            string tQuery = "";

            foreach (DataGridViewRow dRow in tTable.Rows)
            {
              
                //if (Convert.IsDBNull(dRow.Cells["Selected"].Value) == false)
                //{
                //    if (Convert.ToBoolean(dRow.Cells["Selected"].Value) == true)
                //    {
                        if (NewRecord == true)
                        {
                            tQuery = "INSERT INTO ServicePOsub(POId,SlNo,ItemId,Qty,Rate,QtyToReci,ItmCancl,SGST,CGST,IGST,DueDate,QuoteId,ChangeQuote,HSNId) VALUES " +
                                  "(LAST_INSERT_ID()," + dRow.Cells["SlNo"].Value + "," + dRow.Cells["ItemId"].Value + "," + dRow.Cells["Qty"].Value + "," + dRow.Cells["Rate"].Value +
                                  "," + dRow.Cells["Qty"].Value + "," +  Convert.ToInt32(dRow.Cells["ItmCancl"].Value) +
                                  "," + dRow.Cells["SGST"].Value + "," + dRow.Cells["CGST"].Value + "," + dRow.Cells["IGST"].Value + ",'" + (Convert.ToDateTime(dRow.Cells["DueDate"].Value)).ToString("yyyy/MM/dd hh:mm:ss") + "',"  + dRow.Cells["QuoteId"].Value + "," + (dRow.Cells["ChangeQuote"].Value==null?0:Convert.ToInt32(dRow.Cells["ChangeQuote"].Value)) + "," + dRow.Cells["HSNId"].Value + ")";
                            //,'" +  (Convert.ToDateTime(dRow.Cells["DueDate"].Value)).ToString("yyyy/MM/dd hh:mm:ss") + "'
                            General.Execute_Query(tQuery);
                        }
                        else
                        {
                            tQuery = "INSERT INTO ServicePOsub(POId,SlNo,ItemId,Qty,Rate,QtyToReci,ItmCancl,SGST,CGST,IGST,DueDate,QuoteId,ChangeQuote,HSNId) VALUES " +
                                  "(" + dRow.Cells["PoId"].Value + "," + dRow.Cells["SlNo"].Value + "," + dRow.Cells["ItemId"].Value + "," + dRow.Cells["Qty"].Value + "," + dRow.Cells["Rate"].Value +
                                  "," + dRow.Cells["Qty"].Value + "," + Convert.ToInt32(dRow.Cells["ItmCancl"].Value) +
                                 "," + dRow.Cells["SGST"].Value + "," + dRow.Cells["CGST"].Value + "," + dRow.Cells["IGST"].Value +" ,'" + (Convert.ToDateTime(dRow.Cells["DueDate"].Value)).ToString("yyyy/MM/dd hh:mm:ss") + "'," + dRow.Cells["QuoteId"].Value + "," + Convert.ToInt32(dRow.Cells["ChangeQuote"].Value) + "," + dRow.Cells["HSNId"].Value +")";
                            //,'" +  (Convert.ToDateTime(dRow.Cells["DueDate"].Value)).ToString("yyyy/MM/dd hh:mm:ss") + "'
                            General.Execute_Query(tQuery);
                        }


                //    }
                //}

            }
        }
    
        public bool UpdatePurchPO(clsVServicePO objVServicePO, int NoOfItems)
        {
            string tQuery = "";
            //General.Insert_Update_Delete("Delete from ApproveByMail Where DocumentType=2 and DocumentId=" + objVServicePO.POId);

            //Jagannath 16/01/2020 Once PO is approved and then edited, it need to be approved again. Hence during update ApprovedBy will be 0

            tQuery = "UPDATE ServicePO SET PONo= '" + objVServicePO.PONo + "',PODate='" + objVServicePO.PODate.ToString("yyyy/MM/dd hh:mm:ss") + "',VendId = " + objVServicePO.VendorId + 
                ",RefQuoteNo='" + objVServicePO.RefQuoteNo + "',RefQuoteDate='" + objVServicePO.RefQuoteDate.ToString("yyyy/MM/dd hh:mm:ss")  + "',KindAttn='" + objVServicePO.KindAttn + "',body='" + objVServicePO.Terms + "'" +
                         ",Remark='" + objVServicePO.Remarks + "',PurchVal = " + objVServicePO.Val + ",NoOfItems= " + NoOfItems + "" +
                         ",CompanyId= " + objVServicePO.CompanyId + ",SGST= " + objVServicePO.SGST + ",CGST= " + objVServicePO.CGST + ",IGST= " + objVServicePO.IGST + 
                         ", CurrencyId = " + objVServicePO.CurrencyType + ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + 
                         "',IndentId=" + objVServicePO.IndentId + ",TermsId=" + objVServicePO.TermsId + ",PaymentTerms=" + objVServicePO.PaymentTerms +
                         //",ReviewedBy=" + objVServicePO.ReviewedBy + ",ApprovedBy=" + objVServicePO.ApprovedBy + ",PackingCharges=" + objVServicePO.PackingCharges +
                         ",ReviewedBy=" + objVServicePO.ReviewedBy + ",ApprovedBy=" + objVServicePO.ApprovedBy + ",PackingCharges=" + objVServicePO.PackingCharges +
                         ",Note='" + objVServicePO.Note + "',POPrefix='" + objVServicePO.Prefix + "',DeliveryDate = '" + objVServicePO.DeliveryDate.ToString("yyyy/MM/dd HH:mm:ss") + "',DeliveryTerms = '"+ objVServicePO.DeliveryTerms + "',PriceTerms = '" + objVServicePO.PriceTerms + "'  WHERE POId = " + objVServicePO.POId + "";

            return (General.Execute_Query(tQuery));
        }


        public bool check_For_Duplication(string tPONo, int tVendId, int tPOId, bool new_flag)
        {
            bool tResult;
            if (new_flag == true)
            {
                tResult = General.Chk_Rec_Exist("select Count(*) from ServicePO where PONo='" + tPONo.Trim(' ').Replace("'", "''") + "' and VendId=" + tVendId);
            }
            else
            {
                tResult = General.Chk_Rec_Exist("select Count(*) from ServicePO where PONo='" + tPONo.Trim(' ').Replace("'", "''") + "' and VendId=" + tVendId + " and PoId <>" + tPOId);
            }
            return tResult;
        }



        public bool DeletePurchPO(string tPOId, DataTable tTable)
        {
            string tQuery = "";

            tQuery = " delete from ServicePOsub where POId = " + tPOId + "";
            General.Execute_Query(tQuery);

            tQuery = "";
            tQuery = " delete from ServicePO where POId = " + tPOId + "";
            return (General.Execute_Query(tQuery));
        }

        public bool CountPurchPO()
        {
            //bool tResult;
            //tResult = General.Chk_Rec_Exist("Select count(*) from PurchPO where CompanyId = " + Variabl.gCompanyId + "");

            //return tResult;
            string tQuery = "";

            tQuery = "Select Count(*) As tCount from ServicePO where CompanyId = " + Variabl.gCompanyId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
                return false;
            else
                return true;


          
        }




        public clsVServicePO GetPurchPO(string tPOId)
        {
            clsVServicePO objVServicePO = new clsVServicePO();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from ServicePO where POId = " + tPOId + "  ");


            objVServicePO.POId = Convert.ToInt32(table.Rows[0]["POId"].ToString());
            //objVServicePO.Prefix = General.Retrieve_Name("select PrefixPO from misc");
            objVServicePO.Prefix = table.Rows[0]["POPrefix"].ToString();
            objVServicePO.PONo = table.Rows[0]["PONo"].ToString();
            objVServicePO.PODate = Convert.ToDateTime(table.Rows[0]["PODate"].ToString());

            objVServicePO.VendorId = Convert.ToInt32(table.Rows[0]["VendId"].ToString());
           // objVServicePO.Address = General.Retrieve_Name("Select VendAddr from VENDOR where VendId="+ objVServicePO.VendorId + "");
            //objVServicePO.ValidFrom = Convert.ToDateTime(table.Rows[0]["ValidFrom"].ToString());
            //objVServicePO.ValidTo = Convert.ToDateTime(table.Rows[0]["ValidTo"].ToString());
            objVServicePO.RefQuoteNo = table.Rows[0]["RefQuoteNo"].ToString();
            objVServicePO.RefQuoteDate = Convert.ToDateTime(table.Rows[0]["RefQuoteDate"].ToString());
            
            objVServicePO.KindAttn = table.Rows[0]["KindAttn"].ToString();
            objVServicePO.SGST = Convert.ToDecimal(table.Rows[0]["SGST"].ToString());
            //objVServicePO.SGSTValue = Convert.ToDecimal(table.Rows[0]["SGSTValue"].ToString());
            objVServicePO.CGST = Convert.ToDecimal(table.Rows[0]["CGST"].ToString());
           // objVServicePO.CGSTValue = Convert.ToDecimal(table.Rows[0]["CGSTValue"].ToString());
            objVServicePO.IGST = Convert.ToDecimal(table.Rows[0]["IGST"].ToString());
          //  objVServicePO.IGSTValue = Convert.ToDecimal(table.Rows[0]["IGSTValue"].ToString());
            objVServicePO.Remarks = table.Rows[0]["Remark"].ToString();
            //objVServicePO.TestCert = Convert.ToBoolean(table.Rows[0]["IsTestCert"].ToString());
            //objVServicePO.ReTrkRej = Convert.ToBoolean(table.Rows[0]["ReTrkRej"].ToString());
            objVServicePO.Val = Convert.ToDecimal(table.Rows[0]["PurchVal"].ToString());
            objVServicePO.Terms = table.Rows[0]["body"].ToString();
            objVServicePO.PaymentTerms = Convert.ToDouble(table.Rows[0]["PaymentTerms"].ToString());
            objVServicePO.TermsId = Convert.ToInt32(table.Rows[0]["TermsId"].ToString());
            objVServicePO.CurrencyType = Convert.ToInt32(table.Rows[0]["CurrencyId"]);
            // Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["RMCost"]) ? "0" : Table.Rows[0]["RMCost"]);
            objVServicePO.Cancl = Convert.ToBoolean(Convert.IsDBNull(table.Rows[0]["Cancl"]) ? false : table.Rows[0]["Cancl"]);
            objVServicePO.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVServicePO.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVServicePO.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVServicePO.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVServicePO.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ReviewedBy"].ToString()) > 0)
                objVServicePO.ReviewedBy = Convert.ToInt16(table.Rows[0]["ReviewedBy"].ToString());
            if (Convert.ToInt16(table.Rows[0]["ApprovedBy"].ToString()) > 0)
                objVServicePO.ApprovedBy = Convert.ToInt16(table.Rows[0]["ApprovedBy"].ToString());
            if (Convert.ToBoolean(table.Rows[0]["IsOpenPO"]) == true)
                objVServicePO.OpenPO = true;
            if (Convert.ToBoolean(table.Rows[0]["IsSchedulePO"]) == true)
                objVServicePO.SchedulePO = true;

            objVServicePO.RefIndentId = Convert.ToInt16(table.Rows[0]["IndentId"].ToString());
            objVServicePO.PackingCharges = Convert.ToDouble(table.Rows[0]["PackingCharges"].ToString());
            objVServicePO.TransportCharges = Convert.ToDouble(table.Rows[0]["TransportCharges"].ToString());
            
            //objVServicePO.DeliveryDate = Convert.ToDateTime(table.Rows[0]["DeliveryDate"].ToString());
            objVServicePO.Note = table.Rows[0]["Note"].ToString();


            //if (table.Rows[0]["DeliveryDate"] == )
            //{
            //    objVServicePO.DeliveryDate = Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss"));
            //}
            //else
            //{
            objVServicePO.DeliveryDate = Convert.ToDateTime(table.Rows[0]["DeliveryDate"]);
            //}
            objVServicePO.DeliveryTerms = table.Rows[0]["DeliveryTerms"].ToString();
            objVServicePO.PriceTerms = table.Rows[0]["PriceTerms"].ToString();

            return objVServicePO;
        }

        public DataTable GetGridPurchPO(string tPOId)
        {

            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from ServicePOsub POS where POId = " + tPOId + " order by SlNo");

            table.Columns.Add("ItemCode");
            table.Columns.Add("ItemName");
            return table;
        }


        public DataTable LoadItemCodeName(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ServiceCode as ItemCode,ServiceDescn as ItemName,UOM from Services where Id=" + tItemId + "");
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
                DataTable table = General.Get_DBRec_Details("select * from ServicePOSub where poid=" + tPOId + " and slno=" + dRow.Cells["SlNo"].Value);
                if (table.Rows.Count > 0)
                {
                    tQuery = "UPDATE ServicePOSub set Qty=" + dRow.Cells["Qty"].Value + ",Rate=" + dRow.Cells["Rate"].Value + 

                        ", QtyToReci =  " + dRow.Cells["Qty"].Value + ", ItmCancl=" + Convert.ToInt32(dRow.Cells["ItmCancl"].Value) + ",DueDate='" + (Convert.ToDateTime(dRow.Cells["DueDate"].Value)).ToString("yyyy/MM/dd hh:mm:ss") + "' where poid=" + tPOId + " and slno=" + dRow.Cells["SlNo"].Value + "";
                }
                  //  QtyToReci=" + (Convert.ToDecimal(dRow.Cells["Qty"].Value) - (Convert.ToDecimal(table.Rows[0]["Qty"].ToString()) - Convert.ToDecimal(table.Rows[0]["QtyToReci"].ToString())))
                else
                {
                    tQuery = "INSERT INTO ServicePOSub (POId,SlNo,ItemId,Qty,Rate,QtyToReci,ItmCancl,DueDate) VALUES " +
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
                DataTable Table = General.Get_DBRec_Details("select sum(QtyToReci) as QtyToReci from ServicePOSub where POId=" + tPOId);
                if (Table.Rows.Count != 0)
                {
                    if (Table.Rows[0]["QtyToReci"].ToString() != null)
                        if (Convert.ToInt16(Table.Rows[0]["QtyToReci"].ToString()) <= 0)
                            //update PurchPO set POTally=True where POId=" & Val(txtId.Text)
                            General.Insert_Update_Delete("update ServicePO set POTally=True where POId=" + tPOId);
                        else
                            //Update PurchPO set POtally=false where POId=" & Val(txtId.Text)
                            General.Insert_Update_Delete("update ServicePO set POTally=false where POId=" + tPOId);
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


      

    }
}