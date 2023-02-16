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
    class clsServiceRFQ
    {
         public DataTable ClearQuotationGrid()
        {
            string tQuery = "";
            tQuery = "select * from Servicerfqsub where VendId =0";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);           
            return table;
        }
         public void LoadQuotationDefaults1( ComboBox cmbRefCustEnqNo )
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
        public void LoadQuotationDefaults(ComboBox cmbVendorId)
        {
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();

            tQuery = "select Distinct V.VendId, V.VendName from Vendor V,VendorPurchaseDetails VPD where V.VendId=VPD.VendorId and  V.IsActive=false and V.CompanyId = " + Variabl.gCompanyId + " order by V.VendName";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            cmbVendorId.DataSource = table;
            cmbVendorId.DisplayMember = "VendName";
            cmbVendorId.ValueMember = "VendId";
            cmbVendorId.SelectedIndex = -1;
        }
     

        public clsVServiceRFQ GetCustomerId(string tCustomerName)
        {
            string tQuery = "";
            tQuery = "select CustId,CustAddr from Customer where IsActive=false and CustName='" + tCustomerName + "'";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            clsVServiceRFQ clsVPurchaseRFq = new clsVServiceRFQ();
          
            //objVQuotation.CustomerId = table.Rows[0]["CustId"].ToString();
            //objVQuotation.Address = table.Rows[0]["CustAddr"].ToString();

            return clsVPurchaseRFq;
        }

        public void LoadKindAttnDefaults( ComboBox cboKindAttn)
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



        public bool SavePurRfq(clsVServiceRFQ objVPurRfq, int NoOfItems)
        {
            string tQuery = "";

            tQuery = "INSERT INTO Servicerfq (VendId,RfqNo,RfqDate,RefCustomerEnqNo,KindAttention,Remrk,Termsconditions,CompanyId,IndentId,CreatedBy,CreatedOn,RFQType,RFQPrefix) VALUES " +
                    "(" + objVPurRfq.VendId + "," + objVPurRfq.RFQNo + ",'" + objVPurRfq.DtpRFQDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVPurRfq.RefCustEnqNo +
                    "','" + objVPurRfq.KindAttn + "','" + objVPurRfq.Rem + "','" + objVPurRfq.Terms + "'," + objVPurRfq.CompanyId + "," + objVPurRfq.IndentId +
                    "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVPurRfq.RFQType + ",'" + objVPurRfq.Prefix + "')";

            return (General.Execute_Query(tQuery));
        }


        public void SaveGridPurchFfq(DataTable tTable, string tRfqId, bool new_flag)
        {
            string tQuery = "";
            // General.Insert_Update_Delete("delete from PurchaseRfqSub where RfqId = " + tRfqId + "");
            foreach (DataRow dRow in tTable.Rows)
            {
                if (Convert.IsDBNull(dRow["Selected"]) == false)
                {
                    if (Convert.ToBoolean(dRow["Selected"]) == true)
                    {
                        if (new_flag == true)
                        {
                            //Old One 
                            //tQuery = "INSERT INTO ServicerfqSub (SlNo,RfqId,VendId,UOM,Qty,ItemId,BatchQty,RefEnquiryAssyId,RefEnquiryItemId,SProcessId,Remarks,ForPartId) VALUES " +
                            //        "(" + dRow["SlNo"] + ",LAST_INSERT_ID()," + dRow["VendId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," + dRow["ItemId"] +
                            //        "," + dRow["BatchQty"] + "," + (dRow["RefEnquiryAssyId"].ToString() == "" ? "0" : dRow["RefEnquiryAssyId"]) + "," + (dRow["RefEnquiryItemId"].ToString() == "" ? "0" : dRow["RefEnquiryItemId"]) +
                            //        "," + dRow["SProcessId"] + ",'" + dRow["Remarks"] + "'," + dRow["ForPartId"] + ")";

                            //New one 
                            tQuery = "INSERT INTO ServicerfqSub (SlNo,RfqId,VendId,UOM,Qty,ItemId,BatchQty,Remarks) VALUES " +
                                    "(" + dRow["SlNo"] + ",LAST_INSERT_ID()," + dRow["VendId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," + dRow["ItemId"] +
                                    "," + dRow["BatchQty"] + ",'" + dRow["Remarks"] + "')";
                        }
                        else
                        {

                            //tQuery = "INSERT INTO ServicerfqSub (SlNo,RfqId,VendId,UOM,Qty,ItemId,BatchQty,RefEnquiryAssyId,RefEnquiryItemId,SProcessId,Remarks,ForPartId) VALUES " +
                            //                                  "(" + dRow["SlNo"] + "," + dRow["RfqId"] + "," + dRow["VendId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," + dRow["ItemId"] +
                            //                                  "," + dRow["BatchQty"] + "," + (dRow["RefEnquiryAssyId"].ToString() == "" ? "0" : dRow["RefEnquiryAssyId"]) + "," + (dRow["RefEnquiryItemId"].ToString() == "" ? "0" : dRow["RefEnquiryItemId"]) +
                            //                                  "," + dRow["SProcessId"] + ",'" + dRow["Remarks"] + "'," + dRow["ForPartId"] + ")";
                            tQuery = "INSERT INTO ServicerfqSub (SlNo,RfqId,VendId,UOM,Qty,ItemId,BatchQty,Remarks) VALUES " +
                                                              "(" + dRow["SlNo"] + "," + dRow["RfqId"] + "," + dRow["VendId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," + dRow["ItemId"] +
                                                              "," + dRow["BatchQty"] + ",'" + dRow["Remarks"] + "')";
                        }

                        General.Execute_Query(tQuery);
                    }
                }
            }
        }

        public bool CountPurRfqDetails()
        {
            string tQuery = "";
            tQuery = "Select Count(*) as tCount from Servicerfq where CompanyId = " + Variabl.gCompanyId + "";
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

        public clsVServiceRFQ GetPurcRfq(string tRfqId)
        {


            clsVServiceRFQ objVPurRfq = new clsVServiceRFQ();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from Servicerfq where RfqId = " + tRfqId + " ");


            objVPurRfq.VendId = Convert.ToInt32(table.Rows[0]["VendId"].ToString());
            objVPurRfq.RFQNo = table.Rows[0]["RfqNo"].ToString();
            objVPurRfq.Prefix = table.Rows[0]["RFQPrefix"].ToString();
            objVPurRfq.RfqId = table.Rows[0]["RfqId"].ToString();
            objVPurRfq.DtpRFQDate = Convert.ToDateTime(table.Rows[0]["RfqDate"].ToString());
            objVPurRfq.EnqNo = (Convert.ToInt16((table.Rows[0]["RefEnquiryId"]))==0 ? 0 : Convert.ToInt16(table.Rows[0]["RefEnquiryId"]));
            //objVQuotation.EnqDate = Convert.ToDateTime(table.Rows[0]["RefEnqDate"].ToString());
            objVPurRfq.KindAttn = (Convert.IsDBNull(table.Rows[0]["KindAttention"]) ? "" : table.Rows[0]["KindAttention"]).ToString();
            objVPurRfq.Rem = (Convert.IsDBNull(table.Rows[0]["Remrk"]) ? "" : table.Rows[0]["Remrk"]).ToString();
            objVPurRfq.Terms = (Convert.IsDBNull(table.Rows[0]["Remrk"]) ? "" : table.Rows[0]["Termsconditions"]).ToString();
            objVPurRfq.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
            objVPurRfq.RFQType = Convert.ToInt16(table.Rows[0]["RFQType"].ToString());
            objVPurRfq.IndentId = Convert.ToInt32(table.Rows[0]["IndentId"].ToString());

            //objVPurRfq.RefCustEnqNo = table.Rows[0]["RefCustomerEnqNo"].ToString();

            if (Convert.ToInt32(table.Rows[0]["CreatedBy"].ToString()) > 0)
            {
                objVPurRfq.CreatedBy = Convert.ToInt32(table.Rows[0]["CreatedBy"].ToString());
                objVPurRfq.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if(Convert.ToInt32(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVPurRfq.ModifiedBy = Convert.ToInt32(table.Rows[0]["ModifiedBy"].ToString());
                objVPurRfq.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }
            return objVPurRfq;
             

            
        }

        public DataTable GetGridPurchRfq(string tRfqId)
        {
            string tQuery = "";
            tQuery = "select * from ServicerfqSub where RfqId= " + tRfqId + " order by SlNo";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
      
        public DataTable LoadDrwCodeDescriptionDetls(string tPartNo, int RFQId,string TableName)
        {
            string tQuery = "";
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            //int RFQType=General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId = " + RFQId);
            //if (RFQType == 1 | RFQType == 0)
            //{
            //    tQuery = "select * from Item where ItemId=" + tPartNo + "";
            //}
            //else if (RFQType == 2 | RFQType == 3 | RFQType == 4)
            //{
                tQuery = "select * from " + TableName + " where Id=" + tPartNo + "";
            //}
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);
            return table;
        }

        public void delete_details_POId_from_DB(string tRfqId)
        {
            General.Insert_Update_Delete("delete from ServicerfqSub where RfqId = " + tRfqId + "");
        }

        public bool UpdatepurcRfq(clsVServiceRFQ objVPurRfq, int NoOfItems)
        {
            string tQuery = "";
            tQuery = "UPDATE Servicerfq SET  RfqId=" + objVPurRfq.RfqId + " , VendId= " + Variabl.gVendId + ",RfqNo=" + objVPurRfq.RFQNo + ",RfqDate= '" + objVPurRfq.DtpRFQDate.ToString("yyyy/MM/dd hh:mm:ss") +
                "',RefCustomerEnqNo='" + objVPurRfq.RefCustEnqNo + "',KindAttention ='" + objVPurRfq.KindAttn + "',Remrk='" + objVPurRfq.Rem + "',Termsconditions='" + objVPurRfq.Terms +
                "',CompanyId=" + objVPurRfq.CompanyId + ",ModifiedBy=" + Variabl.gUserId+ ",ModifiedOn='"+ DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") +"',RFQType=" + objVPurRfq.RFQType + ",RFQPrefix = '" + objVPurRfq.Prefix + "' where RfqId=" + objVPurRfq.RfqId + " ";

            return (General.Execute_Query(tQuery));
        }

        public bool DeleteQuotation(string tRfqId, DataTable tTable)
        {
            //string tQuery = "";
            //string tQuery1 = "";

            General.Insert_Update_Delete("delete from PurchaseRfqSpecialProces where EnquiryId = " + tRfqId);
            General.Insert_Update_Delete("delete from ServicerfqSub where RfqId = " + tRfqId);
            General.Insert_Update_Delete("delete from Servicerfq where RfqId = " + tRfqId);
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
            tQuery = " delete from Servicerfqsub where RfqId = " + tRfqId + "";
            return (General.Execute_Query(tQuery));

            tQuery = "";
            tQuery = " delete from Servicerfq where  RfqId = " + tRfqId + "";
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





    


