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
    class clsSubConRfq
    {
         public DataTable ClearQuotationGrid()
        {
            string tQuery = "";
            tQuery = "select * from SubConRFQSub where VendId =0";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);           
            return table;
        }
         public void LoadRFQDefaults1( ComboBox cmbRefCustEnqNo )
         {
             General.Load_Combo(cmbRefCustEnqNo, "select EnquiryId,EnquiryNo from enquirysales order by EnquiryId");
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
        public void LoadRFQDefaults(ComboBox cmbVendorId)
        {
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();

            tQuery = "select VendId, VendName from Vendor where IsActive=false and CompanyId = " + Variabl.gCompanyId + " order by VendName";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            cmbVendorId.DataSource = table;
            cmbVendorId.DisplayMember = "VendName";
            cmbVendorId.ValueMember = "VendId";
            cmbVendorId.SelectedIndex = -1;
        }
     

        public clsVSubConRFq GetCustomerId(string tCustomerName)
        {
            string tQuery = "";
            tQuery = "select CustId,CustAddr from Customer where IsActive=false and CustName='" + tCustomerName + "'";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            clsVSubConRFq clsVSubConRFq = new clsVSubConRFq();
          
            //objVQuotation.CustomerId = table.Rows[0]["CustId"].ToString();
            //objVQuotation.Address = table.Rows[0]["CustAddr"].ToString();

            return clsVSubConRFq;
        }

        public void LoadKindAttnDefaults( ComboBox cboKindAttn)
        {
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();

            tQuery = "select Contact from  Vendor where VendId= " + Variabl.gVendId + "";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            cboKindAttn.DataSource = table;
            cboKindAttn.DisplayMember = "Contact";
          //  cboKindAttn.ValueMember = "VendId";
            cboKindAttn.SelectedIndex = -1;
        }



        public bool SavePurRfq(clsVSubConRFq objVSubConRfq, int NoOfItems)
        {
            string tQuery = "";

            tQuery = "INSERT INTO SubConRfq (VendId,RfqNo,RfqDate,RefCustomerEnqNo,KindAttention,Remrk,Termsconditions,CompanyId,RfqId,General,CreatedBy,CreatedOn,SelectProcess,ProjectId,IndentId) VALUES " +
                    "(" + objVSubConRfq.VendorId + "," + objVSubConRfq.RFQNo + ",'" + objVSubConRfq.DtpRFQDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVSubConRfq.RefCustEnqNo +
                    "','" + objVSubConRfq.KindAttn + "','" + objVSubConRfq.Rem + "','" + objVSubConRfq.Terms + "'," + objVSubConRfq.CompanyId + ",'" + objVSubConRfq.RfqId + "','" + objVSubConRfq.General + "'," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVSubConRfq.SelectProcess + "," + objVSubConRfq.ProjectId + "," + objVSubConRfq.IndentId + ")";

            return (General.Execute_Query(tQuery));
        }


        public void SaveGridPurchFfq(DataTable tTable, string tRfqId)
        {
            string tQuery = "";
           // General.Insert_Update_Delete("delete from PurchaseRfqSub where RfqId = " + tRfqId + "");
            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO SubConRfqSub (SlNo,RfqId,VendId,UOM,Qty,ItemId,SProcessId,ProcID,SelectProcess,BatchQty,ForPartId) VALUES " +
                        "(" + dRow["SlNo"] + "," + dRow["RfqId"] + "," + dRow["VendId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," + dRow["ItemId"] + "," + dRow["SProcessId"] + "," + dRow["ProcID"] + "," + dRow["SelectProcess"] + "," + dRow["BatchQty"] + "," + dRow["ForPartId"] + ")";

                General.Execute_Query(tQuery);
            }
        }

        public bool CountSubConRfqDetails()
        {
            string tQuery = "";
            tQuery = "Select Count(*) as tCount from SubConRfq where CompanyId = " + Variabl.gCompanyId + "";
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

        public clsVSubConRFq GetSubConRfq(string tRfqId)
        {


            clsVSubConRFq objVSubConRfq = new clsVSubConRFq();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from SubConRfq where RfqId = " + tRfqId + " ");


            objVSubConRfq.VendorId = Convert.ToInt32(table.Rows[0]["VendId"].ToString());
            objVSubConRfq.RFQNo = table.Rows[0]["RfqNo"].ToString();
            objVSubConRfq.RfqId = table.Rows[0]["RfqId"].ToString();
            objVSubConRfq.DtpRFQDate = Convert.ToDateTime(table.Rows[0]["RfqDate"].ToString());
            objVSubConRfq.EnqNo = (Convert.ToInt16((table.Rows[0]["RefEnquiryId"])) == 0 ? 0 : Convert.ToInt16(table.Rows[0]["RefEnquiryId"]));
            //objVQuotation.EnqDate = Convert.ToDateTime(table.Rows[0]["RefEnqDate"].ToString());
            objVSubConRfq.KindAttn = (Convert.IsDBNull(table.Rows[0]["KindAttention"]) ? "" : table.Rows[0]["KindAttention"]).ToString();
            objVSubConRfq.Rem = (Convert.IsDBNull(table.Rows[0]["Remrk"]) ? "" : table.Rows[0]["Remrk"]).ToString();
            objVSubConRfq.Terms = (Convert.IsDBNull(table.Rows[0]["Remrk"]) ? "" : table.Rows[0]["Termsconditions"]).ToString();
            objVSubConRfq.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
            objVSubConRfq.SelectProcess = Convert.ToInt32(table.Rows[0]["SelectProcess"].ToString());
            objVSubConRfq.General = (Convert.IsDBNull(table.Rows[0]["General"]) ? "" : table.Rows[0]["General"]).ToString();
            objVSubConRfq.ProjectId = (Convert.ToInt16((table.Rows[0]["ProjectId"])) == 0 ? 0 : Convert.ToInt16(table.Rows[0]["ProjectId"]));
            objVSubConRfq.IndentId = (Convert.ToInt32((table.Rows[0]["IndentId"])) == 0 ? 0 : Convert.ToInt16(table.Rows[0]["IndentId"]));
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVSubConRfq.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVSubConRfq.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVSubConRfq.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVSubConRfq.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }
            return objVSubConRfq;


            
        }

        public DataTable GetGridPurchRfq(string tRfqId)
        {
            string tQuery = "";
            tQuery = "select * from SubConRfqSub where RfqId= " + tRfqId + " order by SlNo";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
      
        public DataTable LoadDrwCodeDescriptionDetls(string tPartNo,int RFQId)
        {
            string tQuery = "";
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            if (General.Retrieve_Id("Select RefEnquiryId from SubConRFQ Where RFQId = " + RFQId) > 0)
            {
                tQuery = "select ItemCode,ItemName,CompRefNo from EnquiryItem where ItemId=" + tPartNo + "";
            }
            else
            {
                tQuery = "select ItemCode,ItemName,CompRefNo from Item where ItemId=" + tPartNo + "";
            }
            
            //tQuery = "select ItemCode,ItemName from Item where ItemId=" + tPartNo + "";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);
            return table;
        }

        public void delete_details_POId_from_DB(string tRfqId)
        {
            General.Insert_Update_Delete("delete from SubConRfqSub where RfqId = " + tRfqId + "");
        }

        public bool UpdateSubConRfq(clsVSubConRFq objVSubConRfq, int NoOfItems)
        {
            string tQuery = "";
            tQuery = "UPDATE SubConRfq SET  RfqId=" + objVSubConRfq.RfqId + " , VendId= " + Variabl.gVendId + ",RfqNo=" + objVSubConRfq.RFQNo + ",RfqDate= '" + objVSubConRfq.DtpRFQDate.ToString("yyyy/MM/dd hh:mm:ss") +
                "',RefCustomerEnqNo='" + objVSubConRfq.RefCustEnqNo + "',KindAttention ='" + objVSubConRfq.KindAttn + "',Remrk='" + objVSubConRfq.Rem + "',Termsconditions='" + objVSubConRfq.Terms +
                "',CompanyId=" + objVSubConRfq.CompanyId + ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',General='" + objVSubConRfq.General + "',SelectProcess=" + objVSubConRfq.SelectProcess + ",ProjectId =" + objVSubConRfq.ProjectId + ", IndentId =" + objVSubConRfq.IndentId + " where RfqId=" + objVSubConRfq.RfqId + " ";

            return (General.Execute_Query(tQuery));
        }

        public bool DeleteQuotation(string tRfqId, DataTable tTable)
        {
            //string tQuery = "";
            //string tQuery1 = "";

            General.Insert_Update_Delete("delete from PurchaseRfqSpecialProces where EnquiryId = " + tRfqId);
            General.Insert_Update_Delete("delete from SubConRfqSub where RfqId = " + tRfqId);
            General.Insert_Update_Delete("delete from SubConRfq where RfqId = " + tRfqId);
            return true;

            //foreach (DataRow dRow in tTable.Rows)
            //{

            //    tQuery = " delete from purchaserfqsub where RfqId = " + dRow["RfqId"] + "";
            //        General.Execute_Query(tQuery);

            //}
            //tQuery1 = " delete from purchaserfq where RfqId = " + tRfqId + "";
            //return (General.Execute_Query(tQuery1));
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

     

        public bool DeleteGridViewPurRfgq(string tRfqId, DataTable tTable)
        {
            string tQuery = "";
            tQuery = " delete from SubConRfqsub where RfqId = " + tRfqId + "";
            return (General.Execute_Query(tQuery));

            tQuery = "";
            tQuery = " delete from SubConRfq where  RfqId = " + tRfqId + "";
            return (General.Execute_Query(tQuery));
        }

        public DataTable LoadItemCodeName(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }

        internal object DeleteQuotation(string p)
        {
            throw new NotImplementedException();
        }
    }
}





    


