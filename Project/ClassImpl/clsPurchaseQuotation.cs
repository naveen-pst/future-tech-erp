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
    class clsPurchaseQuotation
    {

        public DataTable ClearQuotationGrid()
        {
            string tQuery = "";
            tQuery = "select * from purchasequotesub where QuoteId =0";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public void LoadQuotationDefaults(ComboBox cmbVendorId, ComboBox cmbVendorRFQNo, ComboBox cmbKindAttn)
        {
            // General.Load_Combo1(cmbRefCustEnqNo, "select EnquiryId from enquirysales order by EnquiryId");
            General.Load_ComboBox_DispNValue("select Distinct V.VendId, V.VendName from Vendor V,VendorPurchaseDetails VPD where V.VendId=VPD.VendorId and  V.IsActive=false and V.CompanyId = " + Variabl.gCompanyId + " order by V.VendName", cmbVendorId, "VendName", "VendId");
            //General.Load_ComboBox_DispNValue("Select * from PurchaseRfq order by RfqNo", cmbVendorRFQNo, "RfqNo", "RfqId");
            General.Load_ComboBox_DispNValue("select Distinct V.VendId, V.VendName from Vendor V,VendorPurchaseDetails VPD where V.VendId=VPD.VendorId and  V.IsActive=false and V.CompanyId = " + Variabl.gCompanyId + " order by V.VendName", cmbKindAttn, "Contact", "VendId");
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



        public bool SavePurchQuote(clsVPurchaseQuotation objVPurchquote, int NoOfItems)
        {
            string tQuery = "";

            tQuery = "INSERT INTO PurchaseQuote (QuoteNo,QuoteDate,VendId,RfqId,TermsConditions,Remark,CompanyId,NoofItems,TotQuoteValue,CurrencyId,CreatedBy,CreatedOn," +
                    "Note,TermsId,PaymentTerms,RevisionNo,IsLocked) VALUES " +
                    "('" + objVPurchquote.QuoteNo + "','" + objVPurchquote.PurchaseQuoteDate.ToString("yyyy/MM/dd hh:mm:ss") +
                    "'," + objVPurchquote.VendorId + ",'" + objVPurchquote.VendorRFQNo + "','" + objVPurchquote.Terms + "','" + objVPurchquote.Remarks +
                    "'," + objVPurchquote.CompanyId + ", " + NoOfItems + ", " + objVPurchquote.TotQuoteValue + ", " + objVPurchquote.CurrencyId +
                    "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss").ToString() + "','" + objVPurchquote.Note + "'," + objVPurchquote.TermsId +
                    "," + objVPurchquote.PaymentTerms + "," + objVPurchquote.RevisionNo + "," + (objVPurchquote.IsLocked ? 1 : 0) + ")";

            return (General.Execute_Query(tQuery));
        }


        public void SaveGridPurchQuote(DataTable tTable, string tQuoteId, bool new_flag)
        {
            string tQuery = "";

            foreach (DataRow dRow in tTable.Rows)
            {
                if (Convert.IsDBNull(dRow["Selected"]) == false)
                {
                    if (Convert.ToBoolean(dRow["Selected"]) == true)
                    {
                        if (new_flag == true)
                        {

                            tQuery = "INSERT INTO PurchaseQuoteSub (SlNo,QuoteId, VendId,ItemId,UOM,Qty,Rate,ForPartId,RefEnquiryItemId,RefEnquiryAssyId) VALUES " +
                                    "(" + dRow["SlNo"] + ",LAST_INSERT_ID()," + dRow["VendorId"] + "," + dRow["ItemId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," +
                                    dRow["Rate"] + "," + dRow["ForPartId"] + "," + dRow["RefEnquiryItemId"] + "," + dRow["RefEnquiryAssyId"] + ")";
                        }
                        else

                            tQuery = "INSERT INTO PurchaseQuoteSub (SlNo,QuoteId, VendId,ItemId,UOM,Qty,Rate,ForPartId,RefEnquiryItemId,RefEnquiryAssyId) VALUES " +
                                    "(" + dRow["SlNo"] + "," + dRow["QuoteId"] + "," + dRow["VendorId"] + "," + dRow["ItemId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," +
                                    dRow["Rate"] + "," + dRow["ForPartId"] + "," + dRow["RefEnquiryItemId"] + "," + dRow["RefEnquiryAssyId"] + ")";


                        General.Execute_Query(tQuery);
                    }
                }
            }
        }

        public bool CountPurRfqDetails()
        {
            string tQuery = "";
            tQuery = "Select Count(*) as tCount from PurchaseQuote where CompanyId = " + Variabl.gCompanyId + "";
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

        public clsVPurchaseQuotation GetPurchQuote(string tQuoteId)
        {

            clsVPurchaseQuotation objVPurchquote = new clsVPurchaseQuotation();
            //clsVPurchaseRFq objVPurchquote = new clsVPurchaseRFq();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from PurchaseQuote where QuoteId = " + tQuoteId + " ");


           
            objVPurchquote.VendorId = Convert.ToInt32(table.Rows[0]["VendId"].ToString());
            objVPurchquote.QuoteNo = table.Rows[0]["QuoteNo"].ToString();
            objVPurchquote.QuoteId = table.Rows[0]["QuoteId"].ToString();
            objVPurchquote.PurchaseQuoteDate = Convert.ToDateTime(table.Rows[0]["QuoteDate"].ToString());
            objVPurchquote.VendorRFQNo = (Convert.ToInt32(table.Rows[0]["RfqId"])).ToString();
            //objVQuotation.EnqDate = Convert.ToDateTime(table.Rows[0]["RefEnqDate"].ToString());
            objVPurchquote.KindAttn = General.Retrieve_Name("Select Contact from Vendor where VendId = " + objVPurchquote.VendorId +"");
            objVPurchquote.Remarks = table.Rows[0]["Remark"].ToString();
            objVPurchquote.Terms = table.Rows[0]["TermsConditions"].ToString();
            objVPurchquote.TotQuoteValue = Convert.ToDouble(table.Rows[0]["TotQuoteValue"]);
            objVPurchquote.CurrencyId = Convert.ToInt16(table.Rows[0]["CurrencyId"]);
            objVPurchquote.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVPurchquote.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVPurchquote.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVPurchquote.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVPurchquote.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }

            objVPurchquote.Note = table.Rows[0]["Note"].ToString();
            objVPurchquote.TermsId = (Convert.ToInt32(table.Rows[0]["TermsId"].ToString()));
            objVPurchquote.PaymentTerms = (Convert.ToInt32(table.Rows[0]["PaymentTerms"].ToString()));
            objVPurchquote.RevisionNo = table.Rows[0]["RevisionNo"] != DBNull.Value ? Convert.ToInt32(table.Rows[0]["RevisionNo"].ToString()) : 0;
            objVPurchquote.IsLocked = table.Rows[0]["IsLocked"] != DBNull.Value ? Convert.ToBoolean(table.Rows[0]["IsLocked"]) : false;
            return objVPurchquote;
        }

        public DataTable GetGridPurchRfq(string tQuoteId)
        {
            string tQuery = "";
            tQuery = "select * from PurchaseQuoteSub where QuoteId= " + tQuoteId + "";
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
            tQuery = "select ItemCode,ItemName from " + TableName + " where ItemId=" + tPartNo + "";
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

        public bool UpdatePurchQuote(clsVPurchaseQuotation objVPurchquote, int NoOfItems)
        {
            string tQuery = "";
            tQuery = "UPDATE PurchaseQuote SET  RfqId=" + objVPurchquote.VendorRFQNo + " , VendId= " + objVPurchquote.VendorId + ",QuoteNo='" + objVPurchquote.QuoteNo +
                "',QuoteDate= '" + objVPurchquote.PurchaseQuoteDate.ToString("yyyy/MM/dd hh:mm:ss") + "',TermsConditions='" + objVPurchquote.Terms +
                "',Remark ='" + objVPurchquote.Remarks + "',CompanyId=" + objVPurchquote.CompanyId + ",TotQuoteValue=" + objVPurchquote.TotQuoteValue +
                ",CurrencyId=" + objVPurchquote.CurrencyId + ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") +
                "',Note='" + objVPurchquote.Note + "',TermsId =" + objVPurchquote.TermsId + ",PaymentTerms=" + objVPurchquote.PaymentTerms +
                ",RevisionNo=" + objVPurchquote.RevisionNo + ",IsLocked=" + (objVPurchquote.IsLocked ? 1 : 0) +
                " where QuoteId=" + objVPurchquote.QuoteId + " ";


            return (General.Execute_Query(tQuery));
        }

        public bool DeleteQuotation(string tQuoteId, DataTable tTable)
        {
            // Check if quotation is locked or referenced by PO
            clsVPurchaseQuotation objQuote = GetPurchQuote(tQuoteId);
            if (objQuote.IsLocked || CheckIfQuotationReferencedByPO(tQuoteId))
            {
                MessageBox.Show("Cannot delete this quotation. It is locked or referenced by a Purchase Order.",
                    "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string tQuery = "";
            string tQuery1 = "";

            foreach (DataRow dRow in tTable.Rows)
            {

                tQuery = " delete from PurchaseQuoteSub where QuoteId = " + dRow["QuoteId"] + "";
                General.Execute_Query(tQuery);

            }
            tQuery1 = " delete from PurchaseQuote where QuoteId = " + tQuoteId + "";
            return (General.Execute_Query(tQuery1));
        }

        public bool DeleteGridViewPurRfgq(string tQuoteId, DataTable tTable)
        {
            string tQuery = "";
            tQuery = " delete from PurchaseQuoteSub where QuoteId = " + tQuoteId + "";
            return (General.Execute_Query(tQuery));

            tQuery = "";
            tQuery = " delete from PurchaseQuote where  QuoteId = " + tQuoteId + "";
            return (General.Execute_Query(tQuery));
        }

        public DataTable LoadItemCodeName(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }

        // Quotation Versioning Methods

        public bool CheckIfQuotationReferencedByPO(string tQuoteId)
        {
            string tQuery = "SELECT COUNT(*) as POCount FROM purchposub WHERE QuoteId = " + tQuoteId;
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details(tQuery);

            if (table.Rows.Count > 0)
            {
                int poCount = Convert.ToInt32(table.Rows[0]["POCount"].ToString());
                return (poCount > 0);
            }
            return false;
        }

        public bool LockQuotation(string tQuoteId)
        {
            string tQuery = "UPDATE PurchaseQuote SET IsLocked = 1 WHERE QuoteId = " + tQuoteId;
            return General.Execute_Query(tQuery);
        }

        public bool CreateQuotationRevision(string tOriginalQuoteId, out string newQuoteId)
        {
            newQuoteId = "0";
            bool success = false;

            try
            {
                // Get the original quotation details
                clsVPurchaseQuotation objOriginal = GetPurchQuote(tOriginalQuoteId);

                // Get the maximum revision number for this QuoteNo
                string getMaxRevQuery = "SELECT IFNULL(MAX(RevisionNo), -1) as MaxRev FROM PurchaseQuote WHERE QuoteNo = '" + objOriginal.QuoteNo + "'";
                DataTable maxRevTable = General.Get_DBRec_Details(getMaxRevQuery);
                int newRevisionNo = Convert.ToInt32(maxRevTable.Rows[0]["MaxRev"].ToString()) + 1;

                // Create new quotation record with incremented RevisionNo
                string insertQuery = "INSERT INTO PurchaseQuote (QuoteNo, QuoteDate, VendId, RfqId, TermsConditions, Remark, CompanyId, " +
                    "NoofItems, TotQuoteValue, CurrencyId, CreatedBy, CreatedOn, Note, TermsId, PaymentTerms, RevisionNo, IsLocked) " +
                    "SELECT QuoteNo, QuoteDate, VendId, RfqId, TermsConditions, Remark, CompanyId, NoofItems, TotQuoteValue, CurrencyId, " +
                    Variabl.gUserId + ", '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "', Note, TermsId, PaymentTerms, " +
                    newRevisionNo + ", 0 FROM PurchaseQuote WHERE QuoteId = " + tOriginalQuoteId;

                success = General.Execute_Query(insertQuery);

                if (success)
                {
                    // Get the newly inserted QuoteId
                    string getNewIdQuery = "SELECT LAST_INSERT_ID() as NewQuoteId";
                    DataTable newIdTable = General.Get_DBRec_Details(getNewIdQuery);
                    newQuoteId = newIdTable.Rows[0]["NewQuoteId"].ToString();

                    // Copy line items from original quotation
                    string copyItemsQuery = "INSERT INTO PurchaseQuoteSub (SlNo, QuoteId, VendId, ItemId, UOM, Qty, Rate, ForPartId, RefEnquiryItemId, RefEnquiryAssyId) " +
                        "SELECT SlNo, " + newQuoteId + ", VendId, ItemId, UOM, Qty, Rate, ForPartId, RefEnquiryItemId, RefEnquiryAssyId " +
                        "FROM PurchaseQuoteSub WHERE QuoteId = " + tOriginalQuoteId;

                    success = General.Execute_Query(copyItemsQuery);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating quotation revision: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                success = false;
            }

            return success;
        }

    }
}
