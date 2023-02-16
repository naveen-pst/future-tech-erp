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
    class clsServiceQuotation
    {

        public DataTable ClearQuotationGrid()
        {
            string tQuery = "";
            tQuery = "select * from ServiceQuotationSub where QuoteID =0";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public void LoadQuotationDefaults(ComboBox cmbVendorId,  ComboBox cmbKindAttn)
        {
           // General.Load_Combo1(cmbRefCustEnqNo, "select EnquiryId from enquirysales order by EnquiryId");
            General.Load_ComboBox_DispNValue("select V.VendId, V.VendName from Vendor V where V.CompanyId = " + Variabl.gCompanyId + " order by V.VendName", cmbVendorId, "VendName", "VendId");
            General.Load_ComboBox_DispNValue("select Distinct V.VendId, V.VendName from Vendor V,VendorPurchaseDetails VPD where V.VendId=VPD.VendorId and  V.IsActive=false and V.CompanyId = " + Variabl.gCompanyId + " order by V.VendName", cmbKindAttn, "Contact", "VendId");
            //General.Load_Combo(cmbKindAttn, "select V.VendId, V.VendName from Vendor V where V.CompanyId = " + Variabl.gCompanyId + " order by V.VendName");
            //General.Load_ComboBox_DispNValue("Select * from ServiceRfq order by RfqNo", cmbVendorRFQNo, "RfqId", "RfqNo" );

            //General.Load_Combo(cmbCurrency, "select CurrencyId,CurrencyName from Currencytype Order by CurrencyName");
            //General.Load_Combo(cmbKindAttn, "select VendId,Contact from Vendor Order by VendName");

        }




        public bool SaveServiceQuote(clsVServiceQuotation objVServicequote, int NoOfItems)
        {
            string tQuery = "";

            tQuery = "INSERT INTO ServiceQuotation (QuoteNo,QuoteDate,VendId,RefEnquiryNo,TermsConditions,Remark,CompanyId,TotQuoteValue,CurrencyId,CreatedBy,CreatedOn," +
                    "TermsId,PaymentTerms,AMCorOneTime) VALUES " +
                    "('" + objVServicequote.QuoteNo + "','" + objVServicequote.PurchaseQuoteDate.ToString("yyyy/MM/dd hh:mm:ss") +
                    "'," + objVServicequote.VendorId + ",'" + objVServicequote.VendorRFQNo + "','" + objVServicequote.Terms + "','" + objVServicequote.Remarks +
                    "'," + objVServicequote.CompanyId + ", " + objVServicequote.TotQuoteValue + ", " + objVServicequote.CurrencyId +
                    "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss").ToString() + "'," + objVServicequote.TermsId +
                    "," + objVServicequote.PaymentTerms + "," + objVServicequote.AMCorOneTime + ")";

            return (General.Execute_Query(tQuery));
        }


        public void SaveGridPurchQuote(DataTable tTable, string tQuoteId, bool new_flag)
        {
            string tQuery = "";

            foreach (DataRow dRow in tTable.Rows)
            {
                //if (Convert.IsDBNull(dRow["Selected"]) == false)
                //{
                //    if (Convert.ToBoolean(dRow["Selected"]) == true)
                //    {
                        if (new_flag == true)
                        {

                    //    tQuery = "INSERT INTO ServiceQuotationSub (SlNo,Id, ServiceId,Qty,Rate) VALUES " +
                    //            "(" + dRow["SlNo"] + ",LAST_INSERT_ID(),"  + dRow["ServiceId"] + "," + dRow["Qty"] + "," +
                    //            dRow["Rate"] + ")";
                    //}
                    //else
                    //{
                    //    tQuery = "INSERT INTO ServiceQuotationSub (SlNo,Id,ServiceId,Qty,Rate) VALUES " +
                    //            "(" + dRow["SlNo"] + "," + dRow["Id"] + "," + dRow["ServiceId"] + "," + dRow["Qty"] + "," +
                    //            dRow["Rate"] + ")";
                    //}
                            tQuery = "INSERT INTO ServiceQuotationSub (SlNo,QuoteId,ItemId,Qty,Rate) VALUES " +
                                       "(" + dRow["SlNo"] + ",LAST_INSERT_ID()," + dRow["ItemId"] + "," + dRow["Qty"] + "," +
                                       dRow["Rate"] + ")";
                        }
                        else

                            tQuery = "INSERT INTO ServiceQuotationSub (SlNo,QuoteId,ItemId,Qty,Rate) VALUES " +
                                    "(" + dRow["SlNo"] + "," + dRow["QuoteId"] + "," + dRow["ItemId"] + "," + dRow["Qty"] + "," +
                                    dRow["Rate"] + ")";

                General.Execute_Query(tQuery);
                //    }
                //}
            }
        }

        public bool CountPurRfqDetails()
        {
            string tQuery = "";
            tQuery = "Select Count(*) as tCount from ServiceQuotation";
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
       

        public clsVServiceQuotation GetServiceQuote(string tQuoteId)
        {

            clsVServiceQuotation objVServicequote = new clsVServiceQuotation();
            //clsVPurchaseRFq objVServicequote = new clsVPurchaseRFq();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from ServiceQuotation where QuoteId = " + tQuoteId + " ");


           
            objVServicequote.VendorId = Convert.ToInt32(table.Rows[0]["VendId"].ToString());
            objVServicequote.QuoteNo = table.Rows[0]["QuoteNo"].ToString();
            objVServicequote.QuoteId = table.Rows[0]["QuoteId"].ToString();
            objVServicequote.PurchaseQuoteDate = Convert.ToDateTime(table.Rows[0]["QuoteDate"].ToString());
            //objVQuotation.EnqDate = Convert.ToDateTime(table.Rows[0]["RefEnqDate"].ToString());
            objVServicequote.KindAttn = General.Retrieve_Name("Select Contact from Vendor where VendId = " + objVServicequote.VendorId +"");
            objVServicequote.Remarks = table.Rows[0]["Remark"].ToString();
            objVServicequote.Terms = table.Rows[0]["TermsConditions"].ToString();
            objVServicequote.TotQuoteValue = Convert.ToDouble(table.Rows[0]["TotQuoteValue"]);
            objVServicequote.CurrencyId = Convert.ToInt16(table.Rows[0]["CurrencyId"]);
            objVServicequote.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVServicequote.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVServicequote.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVServicequote.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVServicequote.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }

            //objVServicequote.Note = table.Rows[0]["Note"].ToString();
            objVServicequote.TermsId = (Convert.ToInt32(table.Rows[0]["TermsId"].ToString()));
            objVServicequote.PaymentTerms = (Convert.ToInt32(table.Rows[0]["PaymentTerms"].ToString()));
            objVServicequote.VendorRFQNo = table.Rows[0]["RefEnquiryNo"].ToString();
            return objVServicequote;
        }

        public DataTable GetGridPurchRfq(string tQuoteId)
        {
            string tQuery = "";
            tQuery = "select * from ServiceQuotationSub where QuoteId= " + tQuoteId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public DataTable LoadDrwCodeDescriptionDetls(string tPartNo, string TableName)
        {
            string tQuery = "";
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            tQuery = "select * from " + TableName + " where Id=" + tPartNo + "";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);
            return table;
        }


        //public void LoadCustomer(TextBox txtCustomerId, ComboBox cboCustomerName)
        //{
        //    string tQuery = "";
        //    MySqlDataAdapter adapter = new MySqlDataAdapter();
        //    DataTable table = new DataTable();

        //    tQuery = "select CustName from Customer where CustId= " + txtCustomerId.Text + "";
        //    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //    table = new DataTable();
        //    adapter.Fill(table);

        //    cboCustomerName.DataSource = table;
        //    cboCustomerName.DisplayMember = "CustName";

        //}

        public bool UpdateServiceQuote(clsVServiceQuotation objVServicequote, int NoOfItems)
        {
            string tQuery = "";
            tQuery = "UPDATE ServiceQuotation SET QuoteNo='" + objVServicequote.QuoteNo + "', QuoteDate= '" + objVServicequote.PurchaseQuoteDate.ToString("yyyy/MM/dd hh:mm:ss") + "', RefEnquiryNo = '" + objVServicequote.VendorRFQNo + "' , PaymentTerms=" + objVServicequote.PaymentTerms + 
                     ",AMCorOneTime=" + objVServicequote.AMCorOneTime + ",TermsConditions='" + objVServicequote.Terms + "',VendId= " + objVServicequote.VendorId + ",ModifiedBy=" + Variabl.gUserId + 
                     ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',Remark ='" + objVServicequote.Remarks + "',CompanyId =" + objVServicequote.CompanyId + ",TotQuoteValue=" + objVServicequote.TotQuoteValue +           
                     ",CurrencyId=" + objVServicequote.CurrencyId + ",TermsId =" + objVServicequote.TermsId + " where QuoteId=" + objVServicequote.QuoteId + " ";

            return (General.Execute_Query(tQuery));
        }

        public bool DeleteQuotation(string tQuoteId, DataTable tTable)
        {
            string tQuery = "";
            string tQuery1 = "";

            foreach (DataRow dRow in tTable.Rows)
            {

                tQuery = " delete from ServiceQuotationSub where QuoteId = " + dRow["Id"] + "";
                General.Execute_Query(tQuery);

            }
            tQuery1 = " delete from ServiceQuotation where QuoteId = " + tQuoteId + "";
            return (General.Execute_Query(tQuery1));
        }

        public bool DeleteGridViewPurRfgq(string tQuoteId, DataTable tTable)
        {
            string tQuery = "";
            tQuery = " delete from ServiceQuotationSub where QuoteId = " + tQuoteId + "";
            return (General.Execute_Query(tQuery));

            tQuery = "";
            tQuery = " delete from ServiceQuotation where QuoteId = " + tQuoteId + "";
            return (General.Execute_Query(tQuery));
        }

        public DataTable LoadItemCodeName(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ServiceCode as ItemCode,Service Descn as ItemName from Services where Id=" + tItemId + "");
            return table;
        }

    }
}
