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
    class clsSubConQuotation
    {

        public DataTable ClearQuotationGrid()
        {
            string tQuery = "";
            tQuery = "select * from SubConquotesub where QuoteId =0";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public void LoadQuotationDefaults(ComboBox cmbVendorId, ComboBox cmbVendorRFQNo, ComboBox cmbKindAttn)
        {
           // General.Load_Combo1(cmbRefCustEnqNo, "select EnquiryId from enquirysales order by EnquiryId");
            General.Load_ComboBox_DispNValue("Select * from Vendor order by VendName", cmbVendorId, "VendName", "VendId");
            General.Load_ComboBox_DispNValue("Select * from SubConRfq order by RfqNo", cmbVendorRFQNo, "RfqNo", "RfqId");
            General.Load_ComboBox_DispNValue("select * from  Vendor order by Contact", cmbKindAttn, "Contact", "VendId");
            //General.Load_Combo(cmbCurrency, "select CurrencyId,CurrencyName from Currencytype Order by CurrencyName");
            //General.Load_Combo(cmbKindAttn, "select VendId,Contact from Vendor Order by VendName");

        }
        //public void LoadQuotationDefaults(ComboBox cboCustomerName)
        //{
        //    string tQuery = "";
        //    MySqlDataAdapter adapter = new MySqlDataAdapter();
        //    DataTable table = new DataTable();

        //    tQuery = "select VendId, VendName from Vendor where IsActive=false and CompanyId = " + Variabl.gCompanyId + " order by VendName";
        //    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //    table = new DataTable();
        //    adapter.Fill(table);

        //    cboCustomerName.DataSource = table;
        //    cboCustomerName.DisplayMember = "VendName";
        //    cboCustomerName.ValueMember = "VendId";
        //    cboCustomerName.SelectedIndex = -1;
        //}

        //public clsVPurchaseRFq GetCustomerId(string tCustomerName)
        //{
        //    string tQuery = "";
        //    tQuery = "select CustId,CustAddr from Customer where IsActive=false and CustName='" + tCustomerName + "'";
        //    MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //    DataTable table = new DataTable();
        //    adapter.Fill(table);
        //    clsVPurchaseRFq clsVPurchaseRFq = new clsVPurchaseRFq();

        //    //objVQuotation.CustomerId = table.Rows[0]["CustId"].ToString();
        //    //objVQuotation.Address = table.Rows[0]["CustAddr"].ToString();

        //    return clsVPurchaseRFq;
        //}

        
        //public void LoadDrwItemCode(ListBox lstItemCode)
        //{
        //    string tQuery = "";
        //    MySqlDataAdapter adapter = new MySqlDataAdapter();
        //    DataTable table = new DataTable();

        //    tQuery = "select distinct ItemCode, ItemId from Item order by ItemCode";
        //    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //    table = new DataTable();
        //    adapter.Fill(table);

        //    lstItemCode.DataSource = table;
        //    lstItemCode.DisplayMember = "ItemCode";
        //    lstItemCode.ValueMember = "ItemId";
        //    lstItemCode.SelectedIndex = -1;
        //}

        //public DataTable LoadDescriptionDetls(string tDrwItemCode)
        //{
        //    string tQuery = "";
        //    DataTable table = new DataTable();
        //    MySqlDataAdapter adapter = new MySqlDataAdapter();
        //    tQuery = "select ItemId,ItemName,MeasureUnit,Rate from Item where ItemCode='" + tDrwItemCode + "'";
        //    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //    adapter.Fill(table);
        //    return table;
        //}

        //public double LoadRate(string tPartNo, string tCustomerId)
        //{
        //    string tQuery = "";
        //    double Rate = 0;
        //    DataTable table = new DataTable();
        //    MySqlDataAdapter adapter = new MySqlDataAdapter();
        //    tQuery = "select Rate from ItemSub where ItemId=" + tPartNo + " and NameId=" + tCustomerId + "";
        //    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //    adapter.Fill(table);
        //    if (table.Rows.Count > 0)
        //        Rate = Convert.ToDouble(table.Rows[0]["Rate"].ToString());
        //    else
        //        Rate = 0;
        //    return Rate;
        //}



        public bool SaveSubConQuote(clsVSubConQuotation objVSubConquote, int NoOfItems)
        {
            string tQuery = "";

            tQuery = "INSERT INTO SubConQuote (QuoteId,QuoteNo,QuoteDate,VendId,RfqId,TermsConditions,Remark,CompanyId,NoofItems,TotQuoteValue,CurrencyId,CreatedBy,CreatedOn,SelectProcess) VALUES " +
                    "(" + objVSubConquote.QuoteId + ",'" + objVSubConquote.QuoteNo + "','" + objVSubConquote.SubConQuoteDate.ToString("yyyy/MM/dd hh:mm:ss") +
                    "'," + objVSubConquote.VendorId + ",'" + objVSubConquote.VendorRFQNo + "','" + objVSubConquote.Terms + "','" + objVSubConquote.Remarks +
                    "'," + objVSubConquote.CompanyId + ", " + NoOfItems + ", " + objVSubConquote.TotQuoteValue + ", " + objVSubConquote.CurrencyId + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss").ToString() + "', '" + objVSubConquote.SelectProcess + "')";

            return (General.Execute_Query(tQuery));
            }


        public void SaveGridSubConQuote(DataTable tTable, string tQuoteId)
        {
            string tQuery = "";
           
            foreach (DataRow dRow in tTable.Rows)
            {
                if (Convert.IsDBNull(dRow["Selected"]) == false)
                {
                    if (Convert.ToBoolean(dRow["Selected"]) == true)
                    {
                        tQuery = "INSERT INTO SubConQuoteSub (SlNo,QuoteId, VendId,ItemId,UOM,Qty,Rate,ProcID,SProcessId,ForPartId) VALUES " +
                                "(" + dRow["SlNo"] + "," + dRow["QuoteId"] + "," + dRow["VendorId"] + "," + dRow["ItemId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," + dRow["Rate"] + "," + dRow["ProcID"] + "," + dRow["SProcessId"] + "," + dRow["ForPartId"] + ")";

                        General.Execute_Query(tQuery);
                    }
                }
            }
        }

        public bool CountPurRfqDetails()
        {
            string tQuery = "";
            tQuery = "Select Count(*) as tCount from SubConQuote where CompanyId = " + Variabl.gCompanyId + "";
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

        public clsVSubConQuotation GetSubConQuote(string tQuoteId)
        {

            clsVSubConQuotation objVSubConquote = new clsVSubConQuotation();
            //clsVPurchaseRFq objVPurchquote = new clsVPurchaseRFq();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from SubConQuote where QuoteId = " + tQuoteId + " ");



            objVSubConquote.VendorId = Convert.ToInt32(table.Rows[0]["VendId"].ToString());
            objVSubConquote.QuoteNo = table.Rows[0]["QuoteNo"].ToString();
            objVSubConquote.QuoteId = table.Rows[0]["QuoteId"].ToString();
            objVSubConquote.SubConQuoteDate = Convert.ToDateTime(table.Rows[0]["QuoteDate"].ToString());
            objVSubConquote.VendorRFQNo = (Convert.ToInt32(table.Rows[0]["RfqId"])).ToString();
            //objVQuotation.EnqDate = Convert.ToDateTime(table.Rows[0]["RefEnqDate"].ToString());
            objVSubConquote.KindAttn = General.Retrieve_Name("Select Contact from Vendor where VendId = " + objVSubConquote.VendorId + "");
            objVSubConquote.Remarks = table.Rows[0]["Remark"].ToString();
            objVSubConquote.Terms = table.Rows[0]["TermsConditions"].ToString();
            objVSubConquote.TotQuoteValue = Convert.ToDouble(table.Rows[0]["TotQuoteValue"]);
            objVSubConquote.CurrencyId = Convert.ToInt16(table.Rows[0]["CurrencyId"]);
            objVSubConquote.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVSubConquote.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVSubConquote.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVSubConquote.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVSubConquote.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }
            objVSubConquote.SelectProcess = Convert.ToInt32(table.Rows[0]["SelectProcess"].ToString());
            return objVSubConquote;
        }

        public DataTable GetGridSubConRfq(string tQuoteId)
        {
            string tQuery = "";
            tQuery = "select * from SubConQuoteSub where QuoteId= " + tQuoteId + "";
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
            tQuery = "select ItemCode,ItemName,CompRefNo from " + TableName + " where ItemId=" + tPartNo + "";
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

        public bool UpdateSubConQuote(clsVSubConQuotation objVSubConquote, int NoOfItems)
        {
            string tQuery = "";
            tQuery = "UPDATE SubConQuote SET  RfqId=" + objVSubConquote.VendorRFQNo + " , VendId= " + objVSubConquote.VendorId + ",QuoteNo='" + objVSubConquote.QuoteNo +
                "',QuoteDate= '" + objVSubConquote.SubConQuoteDate.ToString("yyyy/MM/dd hh:mm:ss") + "',TermsConditions='" + objVSubConquote.Terms +
                "',Remark ='" + objVSubConquote.Remarks + "',CompanyId=" + objVSubConquote.CompanyId + ",TotQuoteValue=" + objVSubConquote.TotQuoteValue +
                ",CurrencyId=" + objVSubConquote.CurrencyId + ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',SelectProcess = '" + objVSubConquote.SelectProcess + "' where QuoteId=" + objVSubConquote.QuoteId + " ";


            return (General.Execute_Query(tQuery));
        }

        public bool DeleteQuotation(string tQuoteId, DataTable tTable)
        {
            string tQuery = "";
            string tQuery1 = "";

            foreach (DataRow dRow in tTable.Rows)
            {

                tQuery = " delete from subconquotesub where QuoteId = " + dRow["QuoteId"] + "";
                General.Execute_Query(tQuery);

            }
            tQuery1 = " delete from SubConQuote where QuoteId = " + tQuoteId + "";
            return (General.Execute_Query(tQuery1));
        }

        public bool DeleteGridViewPurRfgq(string tQuoteId, DataTable tTable)
        {
            string tQuery = "";
            tQuery = " delete from SubConQuoteSub where QuoteId = " + tQuoteId + "";
            return (General.Execute_Query(tQuery));

            tQuery = "";
            tQuery = " delete from SubConQuote where  QuoteId = " + tQuoteId + "";
            return (General.Execute_Query(tQuery));
        }

        //public DataTable LoadItemCodeName(int tItemId)
        //{
        ////    DataTable table = new DataTable();
        ////    table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
        ////    return table;
        //}

    }
}
