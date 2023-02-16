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
    class clsRouteCardView
    {
         public DataTable ClearIndentGrid()
        {
            string tQuery = "";
            tQuery = "select * from PurchaseIndentSub where IndentId =0";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);           
            return table;
        }
         
        public void LoadQuotationDefaults(ComboBox cmbVendorId)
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
     

        public clsVPurchaseRFq GetCustomerId(string tCustomerName)
        {
            string tQuery = "";
            tQuery = "select CustId,CustAddr from Customer where IsActive=false and CustName='" + tCustomerName + "'";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            clsVPurchaseRFq clsVPurchaseRFq = new clsVPurchaseRFq();
          
            //objVQuotation.CustomerId = table.Rows[0]["CustId"].ToString();
            //objVQuotation.Address = table.Rows[0]["CustAddr"].ToString();

            return clsVPurchaseRFq;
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



        public bool SaveRouteCardTemplate(clsVRouteCardView objVRouteCardView, int NoOfItems)
        {
            string tQuery = "";


            tQuery = "INSERT INTO rc_status (PPCId,RCQty,RCNO,RCStatusDate) VALUES " +
                    "("+ objVRouteCardView .PPCID+ ","+ objVRouteCardView.RCQty + ",'"+ objVRouteCardView.RCNO + "','"+ objVRouteCardView.RCStatusDate.ToString("yyyy/MM/dd HH:mm:ss") + "')";

            return (General.Execute_Query(tQuery));
        }


        public void SaveGridRouteCardTemplate(DataTable tTable, string tIndentId, clsVRouteCardView objVRouteCardView,bool Save_update)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                if(Save_update == true)
                {

                    tQuery = "INSERT INTO rc_statussub (ID,OPNo,OPQty,BalQty) VALUES " +
                            "(LAST_INSERT_ID()," + dRow["OPNo"].ToString().Split('-')[1] + "," + dRow["OPQty"] + "," + dRow["BalQty"] + ")";

                }
                else
                {

                    tQuery = "INSERT INTO rc_statussub (ID,OPNo,OPQty,BalQty) VALUES " +
                            "("+ tIndentId + "," + dRow["OPNo"].ToString().Split('-')[1] + "," + dRow["OPQty"] + "," + dRow["BalQty"] + ")";

                }


                General.Execute_Query(tQuery);
            }
              
        }

        public bool CountPurchaseIndentDetails(bool Add_View)
        {
            string tQuery = "";
            if(Add_View == false)
            {
                tQuery = "Select Count(*) as tCount from rc_status ";
            }
            else
            {
                tQuery = "Select Count(*) as tCount from rc_summary ";
            }
          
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

        public clsVRouteCardView GetRouteCardTemplate(string tRCTId,bool AddOrViewStatus) 
        {


            clsVRouteCardView objVRouteCardView = new clsVRouteCardView();
            DataTable table = new DataTable();
           
            
                table = General.Get_DBRec_Details("select * from Rc_Summary RC where ID = " + tRCTId + " ");
            


            if (AddOrViewStatus == false)
            {
               DataTable tabRCsummary = General.Get_DBRec_Details("select * from rc_status  where ID = " + tRCTId + " ");
                objVRouteCardView.RCTId = Convert.ToInt32(tabRCsummary.Rows[0]["ID"].ToString());
                objVRouteCardView.RCQty = Convert.ToDouble(tabRCsummary.Rows[0]["RCQty"].ToString());
                objVRouteCardView.PPCID = Convert.ToInt32(tabRCsummary.Rows[0]["PPCId"].ToString());
                objVRouteCardView.RCStatusDate = Convert.ToDateTime(tabRCsummary.Rows[0]["RCStatusDate"].ToString());
                objVRouteCardView.RCNO = (tabRCsummary.Rows[0]["RCNO"].ToString());
                table = General.Get_DBRec_Details("select * from Rc_Summary RC where ID = (Select RC_TempletId from productionplanning where RCPId = "+ objVRouteCardView.PPCID + ")");

            }
           

            
           


            objVRouteCardView.RCTId = Convert.ToInt32(table.Rows[0]["ID"].ToString());
            objVRouteCardView.RCTNo = table.Rows[0]["ID"].ToString();
            objVRouteCardView.RevNo = Convert.ToInt32(table.Rows[0]["RC_Rev"].ToString());
            objVRouteCardView.DtpRCTDate = Convert.ToDateTime(table.Rows[0]["Template_Date_Time"].ToString());
            objVRouteCardView.PartCode = table.Rows[0]["Part_Code"].ToString();
            objVRouteCardView.PartName = table.Rows[0]["Part_Name"].ToString();
            objVRouteCardView.DrawingNo = table.Rows[0]["Drawing_Number"].ToString();
            objVRouteCardView.DrawingRevNo = table.Rows[0]["Drawing_Number"].ToString();
            objVRouteCardView.ItemId = (Convert.ToInt16((table.Rows[0]["ItemId"])) == 0 ? 0 : Convert.ToInt16(table.Rows[0]["ItemId"]));
            objVRouteCardView.PartNo = table.Rows[0]["Part_Number"].ToString();
            //objVRouteCardTemplate.PartRevNo = table.Rows[0]["Part_Number"].ToString();
            objVRouteCardView.MatSpec = table.Rows[0]["Material_Spec"].ToString();
            objVRouteCardView.MatSize = table.Rows[0]["Material_Size_and_Grain_Direction"].ToString();
            objVRouteCardView.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
            if(objVRouteCardView.RevNo >0)
            {
                objVRouteCardView.RCTReviseNote = table.Rows[0]["ReviseNote"].ToString();
            }
            //bjVRouteCardTemplate.RCTReviseNote = table.Rows[0]["ReviseNote"].ToString();
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVRouteCardView.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVRouteCardView.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVRouteCardView.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVRouteCardView.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }

            return objVRouteCardView;


            
        }

        public DataTable GetGridRouteCardTemplate(string ItemId, string tRCTId)
        {
            string tQuery = "";
            //tQuery = "select * from rc_OP_Ref where ItemId= " + ItemId + " order by ID";
            tQuery = "select * from rc_OP_Ref where RefRCSummaryId= " + tRCTId + " order by OP_Num";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();

            adapter.Fill(table);
            return table;
        }
      
        public DataTable LoadDrwCodeDescriptionDetls(string tOpId)
        {
            string tQuery = "";
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            tQuery = "select * from SpecialProcess where SprocessId=" + tOpId + "";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);
            return table;
        }
        //int RFQType=General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId = " + RFQId);
        //if (RFQType == 1 )
        //{
        //    tQuery = "select * from Item where ItemId=" + tPartNo + "";
        //}
        //else if (RFQType == 2 | RFQType == 3 | RFQType == 4)
        //{
        //    tQuery = "select * from EnquiryItem where ItemId=" + tPartNo + "";
        //}
        

        public void delete_details_POId_from_DB(string tRfqId)
        {
            General.Insert_Update_Delete("delete from PurchaseRfqSub where RfqId = " + tRfqId + "");
        }

        public bool UpdateRouteCardTemplate(clsVRouteCardView objVRouteCardView, int NoOfItems)
        {
            string tQuery = "";

            tQuery = " update rc_status set Id = "+ objVRouteCardView .RCTId+ ",PPCId ="+ objVRouteCardView .PPCID + ",RCQty =" + objVRouteCardView.RCQty + ",RCNO ="+ objVRouteCardView.RCNO + ",RCStatusDate ='"+ objVRouteCardView.RCStatusDate + "' where Id = " + objVRouteCardView.RCTId + "";
            return (General.Execute_Query(tQuery));
        }

        public bool DeleteRCTempalate(string tRCTId, DataTable tTable,string Part_Code)
        {
            //string tQuery = "";
            //string tQuery1 = "";

            //General.Insert_Update_Delete("delete from PurchaseRfqSpecialProces where EnquiryId = " + tRfqId);
            General.Insert_Update_Delete("delete from RC_Summary where Part_Code = '" + Part_Code + "'");
            General.Insert_Update_Delete("delete from RC_OP_Ref where Part_Code = '" + Part_Code + "'");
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
            tQuery = " delete from purchaserfqsub where RfqId = " + tRfqId + "";
            return (General.Execute_Query(tQuery));

            tQuery = "";
            tQuery = " delete from purchaserfq where  RfqId = " + tRfqId + "";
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





    


