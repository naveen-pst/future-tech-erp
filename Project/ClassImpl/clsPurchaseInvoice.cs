using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

using eTrans.ClassDomain;
using eTrans.ClassImpl;
using eTrans.Modules;
using eTrans.Forms;

namespace eTrans.ClassImpl
{
    class clsPurchaseInvoice
    {
        string tInvDate="";
        int tVendId=0;
        public DataTable Load_GridDetails_ItemCode_Change(string tItemCode)
        {
           
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from Item where ItemCode='" + tItemCode.Replace("'", "''") + "'");           
            return table;
        }
        public DataTable LoadItemCodeName(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }
        public void LoadVendorDcDefaults(CheckedListBox chklstDcVendor)
        {
            try
            {



                MySqlDataAdapter adapter = new MySqlDataAdapter();
                DataTable table = new DataTable();
                string tQuery = "";
                tQuery = "select DcNo from Purchaseinvoice where VendId= " + Variabl.gVendId + " and InvNo is Null and SCNPurchaseId>0 and DcNo in(select InvId from Purchasesub where AccQty>0)Order by DcNo desc";
                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                table = new DataTable();
                adapter.Fill(table);

                chklstDcVendor.DataSource = table;
                chklstDcVendor.DisplayMember = "DcNo";
                chklstDcVendor.ValueMember = "InvId";
                chklstDcVendor.SelectedIndex = -1;

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
    
        public void Load_Combobox(ComboBox cmbVendor, ComboBox cmbAltVendor)
        {
            //General.Load_Combo(cmbVendor, "select Distinct V.VendId,V.VendName from Vendor V, Purchase P Where P.VendId=V.VendId and P.InvNo is Null and SCNPurchaseId>0 Order by VendName");
            General.Load_Combo(cmbVendor, "select Distinct V.VendId,V.VendName from Vendor V,Purchase P,Purchasescn PSCN where P.VendId=V.VendId and PSCN.InvId = P.InvId and PSCN.Invoiceid = 0");
            General.Load_Combo(cmbAltVendor, "select VendId,AltVendName from VendorIndirect Order by AltVendName");
           
        }
        public bool SavePurchase(clsVPurchase objVPurchase, int NoOfItems)
        {
            string tQuery = "";
            tQuery = tQuery = "INSERT INTO Purchaseinvoice (VendId,InvNo,InvDate,PONo,PODate,eSugamNo,eSugamDate,Transport,Remark,VehicleNo,PayTerm,TransChrgs,SGST,CGST,IGST,OtherChrgs,TotVal,Balance,IsFormC,CompanyId,NoOfItems,AltVendorCode,ModifiedBy,ModifiedOn,Prefix,InvNoself,InvSelfDate) values " + 
                "(" + objVPurchase.VendorId + ",'" + objVPurchase.InvNo + "','" + objVPurchase.InvDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVPurchase.PONo + "','" + objVPurchase.PODate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVPurchase.eSugam + "','" +
                objVPurchase.eSugamDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVPurchase.Transport + "','" + objVPurchase.Remarks + "','" + objVPurchase.VehicleNo + "','" + objVPurchase.PayTerm + "'," + objVPurchase.TransChrgs + "," + objVPurchase.SGST + "," + 
                objVPurchase.CGST + "," + objVPurchase.IGST + "," + objVPurchase.OtherChrgs + "," + objVPurchase.TotVal + "," + objVPurchase.TotVal + "," + objVPurchase.IsFormC + ", " + objVPurchase.CompanyId + ", " + NoOfItems + ", " + objVPurchase.AltVendorConsignee + ","
                + Variabl.gUserId + ", '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVPurchase.Prefix + "','" + objVPurchase.InvNoself + "','" +objVPurchase.InvSelfDate.ToString("yyyy/MM/dd hh:mm:ss") + "')";



            //tQuery = "UPDATE Purchase SET VendId= " + objVPurchase.VendorId + ",InvNo='" + objVPurchase.InvNo + "',InvDate= '" + objVPurchase.InvDate.ToString("yyyy/MM/dd hh:mm:ss") + "',PONo='" + objVPurchase.PONo + "',PODate='" + objVPurchase.PODate.ToString("yyyy/MM/dd hh:mm:ss") + "',eSugamNo='" + 
            //    objVPurchase.eSugam + "',eSugamDate='" + objVPurchase.eSugamDate.ToString("yyyy/MM/dd hh:mm:ss") + "',Transport= '" + objVPurchase.Transport + "',Remark= '" + objVPurchase.Remarks + "'" +
            //         ",VehicleNo = '" + objVPurchase.VehicleNo + "',PayTerm='" + objVPurchase.PayTerm + "',TransChrgs=" + objVPurchase.TransChrgs + ",SGST=" + objVPurchase.SGST + ", CGST=" + objVPurchase.CGST + ", IGST=" + objVPurchase.IGST + ",OtherChrgs= " + objVPurchase.OtherChrgs + ",TotVal=" + 
            //         objVPurchase.TotVal + ",Balance=" + objVPurchase.TotVal + ",IsFormC=" + objVPurchase.IsFormC + ",CompanyId= " + objVPurchase.CompanyId + ",NoOfItems= " + NoOfItems + ",AltVendorCode = " + objVPurchase.AltVendorConsignee + ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn = '" +
            //         DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',Prefix = '" + objVPurchase.Prefix + "',InvNoself ='" + objVPurchase.InvNoself + "',InvSelfDate='" + objVPurchase.InvSelfDate.ToString("yyyy/MM/dd hh:mm:ss") + "'  WHERE InvId = " + objVPurchase.InvId + "";
            return (General.Execute_Query(tQuery));
       }
        public void SaveGridPurchase(DataTable tabl, string tInvId, bool PO,  bool Update)
        {

            string PONo = Variabl.gPONo;
            string VendorId = Variabl.gVendorId;
            string tQuery = "";

            //string tQuery = "";

            foreach (DataRow dRow in tabl.Rows)
            {
                   tQuery = "INSERT INTO purchaseinvoicesub(SlNo,InvId,PoNo,ItemId,Qty,AltQty,StkQty,Rate,Discount,BatchNo,SGST,CGST,IGST,Amount) values(" + dRow["SlNo"] + "," + tInvId + "," + dRow["PoNo"] + "," + dRow["ItemId"] + "," + dRow["Qty"] + "," + dRow["AltQty"] + "," + dRow["Qty"] + "," + dRow["Rate"] + "," + dRow["Discount"] + ",'" + dRow["BatchNo"] + "'," + dRow["SGST"] + "," + dRow["CGST"] + "," + dRow["IGST"] + "," + dRow["Amount"] + ")";
                  
                //int ItemId = General.Retrieve_Id("select ItemId from item where ItemCode='" + dRow["ItemCode"].ToString().Replace("'", "''") + "'");
                //tQuery = "UPDATE PurchaseinvoiceSub SET SlNo=" + dRow["SlNo"] + ",Qty=" + dRow["Qty"] + ",AltQty=" + dRow["AltQty"] + ",StkQty=" + dRow["Qty"] + ",Rate=" + dRow["Rate"] + ",Discount=" + dRow["Discount"] + ",BatchNo='" + dRow["BatchNo"] + "',SGST=" + dRow["SGST"] + ",CGST=" + dRow["CGST"] + ",IGST=" + dRow["IGST"] + " where InvId=" + tInvId + " And ItemId=" + ItemId + "";
                General.Execute_Query(tQuery);
               
            }
           
        }


        public bool chk_for_modi_or_Del(string val, clsVPurchase objVPurchase)
        {
              if (General.Chk_Rec_Exist("SELECT count(*) FROM Purchaseinvoice WHERE InvId=" + objVPurchase.InvId + " AND TotVal <> Balance") == true)
            {
                MessageBox.Show(val + " not allowed , since some cash flow has been made in this Purchaseinvoice Bill: " + objVPurchase.InvNo, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
              else if (General.Chk_Rec_Exist("SELECT count(*) FROM PurchaseinvoiceSub WHERE (rejqty+rewqty)>0 and InvId=" + objVPurchase.InvId) == true)
              {
                  MessageBox.Show(val + " is not Allowed, since some Rejection and Replacement has been made in this Bill : " + objVPurchase.InvNo, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);  //since some stock is used for process from this purchase bill
                  return false;
              }
              else if (General.Chk_Rec_Exist("SELECT count(*) FROM StoreAddSub WHERE  BalQty <> Qty AND id=(select stnid from Purchaseinvoice where InvId=" + objVPurchase.InvId + ")") == true)
              {
                  MessageBox.Show(val + " is not Allowed, Since Some material has been issued  from this Purchase Bill: " + objVPurchase.InvNo, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);  //since some stock is used for process from this purchase bill
                  return false;
              }
           else if (General.Chk_Rec_Exist("SELECT count(*) FROM Purchaseinvoice WHERE InvId=" + objVPurchase.InvId + " AND TotVal <> Balance") == true)
            {
                MessageBox.Show(val + " not allowed , since some cash flow has been made in this Purchase Bill: " + objVPurchase.InvNo, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            else
                return true;
        }


        public clsVPurchase GetPurchase(string tInvId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";
            tQuery = "select * from Purchaseinvoice where InvId = " + tInvId + " ";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            clsVPurchase objVPurchase = new clsVPurchase();
            objVPurchase.InvId = Convert.ToInt32(table.Rows[0]["InvId"].ToString());
            objVPurchase.InvNo = table.Rows[0]["InvNo"].ToString();
            objVPurchase.DcNo = table.Rows[0]["DcNo"].ToString();
            objVPurchase.InvDate = Convert.ToDateTime(table.Rows[0]["InvDate"].ToString());
            objVPurchase.VendorId = Convert.ToInt32(table.Rows[0]["VendId"].ToString());
            objVPurchase.PONo = table.Rows[0]["PONo"].ToString();
            objVPurchase.PODate = Convert.ToDateTime(table.Rows[0]["PODate"].ToString());
            objVPurchase.eSugam = table.Rows[0]["eSugamNo"].ToString();
            objVPurchase.eSugamDate = Convert.ToDateTime(table.Rows[0]["eSugamDate"].ToString());
            objVPurchase.Transport = table.Rows[0]["Transport"].ToString();
            objVPurchase.Remarks = table.Rows[0]["Remark"].ToString();
            objVPurchase.VehicleNo = table.Rows[0]["VehicleNo"].ToString();
            objVPurchase.PayTerm = table.Rows[0]["PayTerm"].ToString();
            objVPurchase.AltVendorConsignee = table.Rows[0]["AltVendorCode"].ToString();
            objVPurchase.SGST = Convert.ToDecimal(table.Rows[0]["SGST"].ToString());
            objVPurchase.SGSTValue = Convert.ToDecimal(table.Rows[0]["SGSTValue"].ToString());
            objVPurchase.CGST = Convert.ToDecimal(table.Rows[0]["CGST"].ToString());
            objVPurchase.CGSTValue = Convert.ToDecimal(table.Rows[0]["CGSTValue"].ToString());
            objVPurchase.IGST = Convert.ToDecimal(table.Rows[0]["IGST"].ToString());
            objVPurchase.IGSTValue = Convert.ToDecimal(table.Rows[0]["IGSTValue"].ToString());
            objVPurchase.TransChrgs = Convert.ToDecimal(table.Rows[0]["TransChrgs"].ToString());
            objVPurchase.OtherChrgs = Convert.ToInt16(table.Rows[0]["OtherChrgs"].ToString());
            objVPurchase.Discount = Convert.ToDecimal(table.Rows[0]["DiscountPerc"].ToString());
            objVPurchase.DiscountAmt = Convert.ToInt16(table.Rows[0]["Discount"].ToString());
            objVPurchase.FinalDiscPer = Convert.ToDecimal(table.Rows[0]["FinalDiscPer"].ToString());
            objVPurchase.FinalDiscAmt = Convert.ToDecimal(table.Rows[0]["FinalDiscAmt"].ToString());
            objVPurchase.TotVal = Convert.ToDecimal(table.Rows[0]["TotVal"].ToString());         
            objVPurchase.InvCancl = Convert.ToBoolean(table.Rows[0]["InvCancl"].ToString());
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVPurchase.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVPurchase.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVPurchase.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVPurchase.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }
            objVPurchase.Prefix = table.Rows[0]["Prefix"].ToString();
            objVPurchase.InvNoself = Convert.ToInt16(table.Rows[0]["InvNoself"].ToString());
            objVPurchase.InvSelfDate = Convert.ToDateTime(table.Rows[0]["InvSelfDate"].ToString());
            return objVPurchase;
        }


        public DataTable GetGridPurchase(string tInvId)
        {
            string tQuery = "";
                   
            tQuery = "select * from PurchaseinvoiceSub where InvId = " + tInvId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            table.Columns.Add("ItemCode");
            table.Columns.Add("ItemName");
            return table;
        }


        public bool UpdatePurchase(clsVPurchase objVPurchase, int NoOfItems)
        {
            string tQuery = "";
            tQuery = "UPDATE Purchaseinvoice SET VendId= " + objVPurchase.VendorId + ",InvNo='" + objVPurchase.InvNo + "',InvDate= '" + objVPurchase.InvDate.ToString("yyyy/MM/dd hh:mm:ss") + "',PONo='" + objVPurchase.PONo + "',PODate='" + objVPurchase.PODate.ToString("yyyy/MM/dd hh:mm:ss") + "',eSugamNo='" + objVPurchase.eSugam + "',eSugamDate='" + objVPurchase.eSugamDate.ToString("yyyy/MM/dd hh:mm:ss") + "',Transport= '" + objVPurchase.Transport + "',Remark= '" + objVPurchase.Remarks + "'" +
                     ",VehicleNo = '" + objVPurchase.VehicleNo + "',PayTerm='" + objVPurchase.PayTerm + "',TransChrgs=" + objVPurchase.TransChrgs +
                     ",OtherChrgs= " + objVPurchase.OtherChrgs + ",SGST= " + objVPurchase.SGST + ", CGST= " + objVPurchase.CGST + ",IGST= " + objVPurchase.IGST + ",TotVal=" + objVPurchase.TotVal + ",Balance=" + objVPurchase.TotVal + 
                     ",IsFormC=" + objVPurchase.IsFormC + ",CompanyId= " + objVPurchase.CompanyId + ",NoOfItems= " + NoOfItems + ",AltVendorCode = " + objVPurchase.AltVendorConsignee +
                     " ,Prefix = '" + objVPurchase.Prefix + "',InvNoself ='" + objVPurchase.InvNoself + "',InvSelfDate='" + objVPurchase.InvSelfDate.ToString("yyyy/MM/dd hh:mm:ss") + "' WHERE InvId = " + objVPurchase.InvId + "";
            return (General.Execute_Query(tQuery));
            //,DcNo = " + objVPurchase.DcNo + "
        }

        public void UpdateGridPurchase(DataTable tTable, string tInvId, bool PO, bool Update)
        {

            string PONo = Variabl.gPONo;
            string VendorId = Variabl.gVendorId;
            string tQuery = "";

            foreach (DataRow dRow in tTable.Rows)
            {
                int CategoryCode = General.Retrieve_Id("select CategoryCode from item where ItemCode='" + dRow["ItemCode"].ToString().Replace("'", "''") + "'");
                int ItemId = General.Retrieve_Id("select ItemId from item where ItemCode='" + dRow["ItemCode"].ToString().Replace("'", "''") + "'");
                tQuery = "UPDATE PurchaseinvoiceSub SET SlNo=" + dRow["SlNo"] + ",CategoryCode=" + CategoryCode + ",ItemId=" + dRow["ItemId"] + ",Qty=" + dRow["Qty"] + ",AltQty=" + dRow["AltQty"] + ",StkQty=" + dRow["Qty"] + ",Rate=" + dRow["Rate"] + ",Discount=" + dRow["Discount"] + ",SGST=" + dRow["SGST"] + ",CGST=" + dRow["CGST"] + ",IGST=" + dRow["IGST"] + ",BatchNo='" + dRow["BatchNo"] + "' where InvId=" + tInvId + " And ItemId=" + ItemId + " ";
                General.Execute_Query(tQuery);
            }
        }
             
          public bool DeletePurchaseInvoice(string tInvId)
        {
            string tQuery = "";
            string tQuery1 = "";
            string InvNo="";
            int VendId=0;
            string VendName="";
            DataTable table = General.Get_DBRec_Details("select * from Purchaseinvoice where  InvId = " + tInvId + " ");
             if (table.Rows.Count > 0)
             {

             InvNo=(table.Rows[0]["InvNo"]).ToString();
             VendId=Convert.ToInt32(table.Rows[0]["VendId"]);
             }
           
            DataTable tab=General.Get_DBRec_Details("select * from Purchaseinvoice where InvNo='" + InvNo + "' and VendId=(select VendId from vendor where VendId='" + VendId + "') ");
            {
              if (table.Rows.Count > 0)
              {
                DeleteAndupdatePurchaseInvoice(InvNo,VendId,tInvId );
                updatedeletepurchasesub(tInvId);
              }
            
            }
            return true;
   }
          public bool DeleteAndupdatePurchaseInvoice(string tInvNo, int VendId, string tInvId)
          {

              string tQuery = "";
              tQuery = "UPDATE Purchaseinvoice SET InvNo=0,InvDate=null,PayTerm=0,PFPerc=0,PF=0,CreditAmt=0,CreditRem=null,TransChrgs=0,OtherChrgs= 0,SGST=0,CGST=0,IGST=0,TotVal=0,Balance=0,AltVendorCode = 0,Remark=null WHERE InvId =" + tInvId + "  And  InvNo='" + tInvNo + "'  And VendId=" + VendId + "";
              return (General.Execute_Query(tQuery));
          }


    public bool updatedeletepurchasesub(string tInvId)
    {
        DataTable tab = General.Get_DBRec_Details(" select * from PurchaseinvoiceSub where InvId = " + tInvId + "");
        {
            if (tab.Rows.Count > 0)
            {
                for (int i = 0; i <= tab.Rows.Count; i++)
                {
                   General.Insert_Update_Delete("update Purchaseinvoicesub set rate=0, discount=0,SGST=0,CGST=0,IGST=0 where InvId =" + tInvId + "");
                }

            }
        }
        return true;
        }
  }
}
