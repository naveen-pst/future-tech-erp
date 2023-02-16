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
    class clsQuotation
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

        public void LoadQuotationDefaults(ComboBox cboCustomerName)
        {
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();
            tQuery = "select CustId, CustName from Customer where IsActive=false and CompanyId = " + Variabl.gCompanyId + " order by CustName";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);
            cboCustomerName.DataSource = table;
            cboCustomerName.DisplayMember = "CustName";
            cboCustomerName.ValueMember = "CustId";
            cboCustomerName.SelectedIndex = -1;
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


        public bool SaveQuotation(clsVQuotation objVQuotation, int NoOfItems)
        {
            string tQuery = "";

            tQuery = "INSERT INTO Quote (QuoteId,QuoteNo,QuoteDate,RefEnqId,CustId,KindAttn,Remark,MfgORlab,TotVal" +
                    ",Termsconditions,CompanyId,NoOfItems,CurrencyId,CreatedBy,CreatedOn) VALUES " +
                    "(" + objVQuotation.QuotationId + ",'" + objVQuotation.QuotationNo + "','" + objVQuotation.QuotationDate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVQuotation.EnqNo + "," + objVQuotation.CustomerId + ",'" + objVQuotation.KindAttn + "','" + objVQuotation.Remarks + "','" +Convert.ToInt32(objVQuotation.Type) + "'," + objVQuotation.TotalAmount + "" +
                    ",'" + objVQuotation.TermsConditions + "'," + objVQuotation.CompanyId + "," + NoOfItems + "," + objVQuotation.CurrencyId + "," + Variabl.gUserId + ",'"+ DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "')";

            return (General.Execute_Query(tQuery));
        }

        public void SaveGridQuotation(DataGridView dGridDetails, string tQuotationId,int EnquiryId)
       {

           // dRow.Cells["PartType"].Value
            string tQuery = "";
           
            foreach (DataGridViewRow dRow in dGridDetails.Rows)
            {
                tQuery = "INSERT INTO QuoteSub (QuoteId,SlNo,ItemId,UOM,Qty,Rate,QtyToSend,Remarks,ImportCurrencyVal,ExportCurrencyVal) VALUES " +
                        "(" + dRow.Cells["QuoteId"].Value + "," + dRow.Cells["SlNo"].Value + "," + dRow.Cells["ItemId"].Value + ",'" + dRow.Cells["UOM"].Value +
                        "'," + dRow.Cells["Qty"].Value + "," + dRow.Cells["Rate"].Value + "," + dRow.Cells["Qty"].Value + ",'" + dRow.Cells["Remarks"].Value +
                        "'," + dRow.Cells["ImportCurrencyVal"].Value + "," + dRow.Cells["ExportCurrencyVal"].Value + ")";

                General.Execute_Query(tQuery);

                General.Insert_Update_Delete("Update EnquirySalesSub Set QuoteId =" + dRow.Cells["QuoteId"].Value + " Where EnquiryId = " + EnquiryId +
                                            " and ItemId = " + dRow.Cells["ItemId"].Value);
            }
        }

        public bool CountQuotationDetails()
        {
            string tQuery = "";
            tQuery = "Select Count(*) as tCount from Quote where CompanyId = " + Variabl.gCompanyId + "";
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

        public clsVQuotation GetQuotation(string tQuotationId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";
            tQuery = "select * from Quote where QuoteId = " + tQuotationId + " ";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            clsVQuotation objVQuotation = new clsVQuotation();
            objVQuotation.QuotationId = Convert.ToInt32(table.Rows[0]["QuoteId"].ToString());
            objVQuotation.QuotationNo = table.Rows[0]["QuoteNo"].ToString();
            objVQuotation.QuotationDate = Convert.ToDateTime(table.Rows[0]["QuoteDate"].ToString());
            objVQuotation.EnqNo =Convert.ToInt32( table.Rows[0]["RefEnqId"].ToString());
            //objVQuotation.EnqDate = Convert.ToDateTime(table.Rows[0]["RefEnqDate"].ToString());
            objVQuotation.CustomerId = table.Rows[0]["CustId"].ToString();
            objVQuotation.KindAttn = table.Rows[0]["KindAttn"].ToString();
            objVQuotation.Remarks = table.Rows[0]["Remark"].ToString();
            objVQuotation.Type = Convert.ToBoolean(table.Rows[0]["MfgORlab"].ToString());
            objVQuotation.TotalAmount = Convert.ToDecimal(table.Rows[0]["TotVal"].ToString());           
            objVQuotation.TermsConditions = table.Rows[0]["TermsConditions"].ToString();
            objVQuotation.CurrencyId = Convert.ToInt16(table.Rows[0]["CurrencyId"]);
            objVQuotation.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVQuotation.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVQuotation.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVQuotation.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVQuotation.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }
            
            return objVQuotation;
        }

        public DataTable GetGridQuotation(string tQuotationId)
        {
            // by Suresh load values to Grid order by slno
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from QuoteSub where QuoteId = " + tQuotationId + " Order by SlNo");
            table.Columns.Add("ItemCode");
            table.Columns.Add("ItemName");
            return table;
            
            //string tQuery = "";
            //tQuery = "select * from QuoteSub where QuoteId = " + tQuotationId + " Order by SlNo";
            //MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            //DataTable table = new DataTable();
            //adapter.Fill(table);           
            //return table;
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
            cboCustomerName.ValueMember = "CustId";
            cboCustomerName.SelectedIndex = 0;


        }

        public bool UpdateQuotation(clsVQuotation objVQuotation, int NoOfItems)
        {
            string tQuery = "";
            tQuery = "UPDATE Quote SET QuoteNo= '" + objVQuotation.QuotationNo + "',QuoteDate='" + objVQuotation.QuotationDate.ToString("yyyy/MM/dd hh:mm:ss") + "',RefEnqId= " + objVQuotation.EnqNo + 
                     ",CustId = " + objVQuotation.CustomerId + ",KindAttn='" + objVQuotation.KindAttn + "',Remark='" + objVQuotation.KindAttn + "',MfgORlab=" + Convert.ToInt32 (objVQuotation.Type) + ",TotVal = " + objVQuotation.TotalAmount + "" +
                     ",TermsConditions= '" + objVQuotation.TermsConditions + "',CompanyId= " + objVQuotation.CompanyId + ",NoOfItems= " + NoOfItems +
                     ",CurrencyId= " + objVQuotation.CurrencyId + ",ModifiedBy= " + Variabl.gUserId + ",ModifiedOn='" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' WHERE QuoteId = " + objVQuotation.QuotationId + "";

            return (General.Execute_Query(tQuery));
        }

        


        public bool DeleteQuotation(string tId, DataTable tTable)
        {
            string tQuery = "";
            string tQuery1 = "";



            tQuery = " delete from QuoteSub where QuoteId = " + tId;
            General.Execute_Query(tQuery);


            tQuery1 = " delete from Quote where QuoteId = " + tId + "";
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
    }
}
