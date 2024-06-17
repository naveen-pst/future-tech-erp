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
    class clsServiceBills
    {


        public clsVServiceBills GetCustomerDetails(int tPartyNameId)
        {          

            clsVServiceBills objVServiceBills = new clsVServiceBills();

            objVServiceBills.CustAddr = General.Retrieve_Name("Select CustAddr from ServiceCustomer where CustId=" + tPartyNameId + " ");
            objVServiceBills.CSTno = General.Retrieve_Name("Select CSTno from ServiceCustomer where CustId=" + tPartyNameId + " ");
            objVServiceBills.TINno = General.Retrieve_Name("Select TinNo from ServiceCustomer where CustId=" + tPartyNameId + " ");

            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from ServiceInv where CustId=" + tPartyNameId + " ");

            if (table.Rows.Count > 0)
            {
                objVServiceBills.DiscAmt = Convert.ToDecimal(table.Rows[0]["DiscAmt"].ToString());
                if (objVServiceBills.DiscAmt > 0)
                    objVServiceBills.DiscPerc = 0;
                objVServiceBills.DiscPerc = Convert.ToDecimal(table.Rows[0]["DiscPerc"].ToString());
                if (objVServiceBills.DiscPerc > 0)
                    objVServiceBills.DiscAmt = 0;
                objVServiceBills.PFAmt = Convert.ToDecimal(table.Rows[0]["PFAmt"].ToString());
                if (objVServiceBills.PFAmt > 0)
                    objVServiceBills.PFPerc = 0;
                objVServiceBills.PFPerc = Convert.ToDecimal(table.Rows[0]["PFPerc"].ToString());
                if (objVServiceBills.PFPerc > 0)
                    objVServiceBills.PFAmt = 0;
                objVServiceBills.ServTax = Convert.ToDecimal(table.Rows[0]["ServTax"].ToString());
                objVServiceBills.CessOnServTax = Convert.ToDecimal(table.Rows[0]["CessOnServTax"].ToString());
                objVServiceBills.HighCessOnServTax = Convert.ToDecimal(table.Rows[0]["HighCessOnServTax"].ToString());
                objVServiceBills.KVAT = Convert.ToDecimal(table.Rows[0]["KVAT"].ToString());
                objVServiceBills.KVATTaxableAmt = Convert.ToDecimal(table.Rows[0]["KVATTaxableAmt"].ToString());                
                objVServiceBills.AnyOtherChrg = Convert.ToDecimal(table.Rows[0]["AnyOtherChrg"].ToString());
                objVServiceBills.InvRem = table.Rows[0]["InvRem"].ToString();
            }
            return objVServiceBills;
        }


        //public void Laod_GridDetails(DataGridViewComboBoxColumn ItemCode, DataGridViewTextBoxColumn ItemName, DataGridViewTextBoxColumn UOM)
        //{
        //    General.Load_GridCombo1(ItemCode, "select ItemCode from ServiceItems  where Hide=false order by ItemCode");
        //    //General.Load_GridCombo1(ItemName, "select ItemName from ServiceItems where Hide=false Order by ItemCode");
        //    //General.Load_GridCombo1(UOM, "select MeasureUnit from ServiceItems  where Hide=false order by ItemCode");
        //}

        public bool SaveServiceInv(clsVServiceBills objVServiceBills, int NoOfItems, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "INSERT INTO ServiceInv (ServiceId,InvNo,InvNoIn,InvDate,CustId,CustAddr,RefPOId,PODate,DcNo,DcDate,Transport,Vehicleno" +
                        ",CSTno,TINno,PayTerm,InvRem,OutBill,InBill,DiscPerc,DiscAmt,PFPerc,PFAmt,ServTax,CessOnServTax,HighCessOnServTax,KVAT,KVATTaxableAmt,AnyOtherChrg,TotVal," + 
                        "Balance,CompanyId,NoOfItems,CreatedBy,CreatedOn) VALUES " +
                        "(" + objVServiceBills.ServiceId + ",'" + objVServiceBills.InvNo + "','" + objVServiceBills.InvNoIn + "','" + 
                        objVServiceBills.InvDate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVServiceBills.CustomerId + ",'" + objVServiceBills.CustAddr + "','"+ 
                        objVServiceBills.PoNo +"','" + objVServiceBills.PoDate.ToShortDateString() + 
                        "','" + objVServiceBills.DcNo + "','" + objVServiceBills.DcDate.ToShortDateString() + "','" + objVServiceBills.Transport + "','" + 
                        objVServiceBills.VehicleNo + "'" +",'" + objVServiceBills.CSTno + "','" + objVServiceBills.TINno + "','" + objVServiceBills.PayTerm + "','" + 
                        objVServiceBills.InvRem + "'," + objVServiceBills.OutBill + "," + objVServiceBills.InBill + 
                        "," + objVServiceBills.DiscPerc + "," + objVServiceBills.DiscAmt + "," + objVServiceBills.PFPerc + "," + objVServiceBills.PFAmt + "," + 
                        objVServiceBills.ServTax + " ," + objVServiceBills.CessOnServTax + "," + objVServiceBills.HighCessOnServTax + "," + objVServiceBills.KVAT + "," + 
                        objVServiceBills.KVATTaxableAmt + "," + objVServiceBills.AnyOtherChrg + "," + objVServiceBills.TotVal +
                        "," + objVServiceBills.TotVal + "," + objVServiceBills.CompanyId + "," + NoOfItems + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + 
                        "')";
            }
            else
            {
                tQuery = "UPDATE ServiceInv set ServiceId=" + objVServiceBills.ServiceId + ",InvNo='" + objVServiceBills.InvNo + "',InvNoIn='" + objVServiceBills.InvNoIn + 
                    "',InvDate='" + objVServiceBills.InvDate.ToString("yyyy/MM/dd hh:mm:ss") + "',CustId=" + objVServiceBills.CustomerId + ",CustAddr='" + objVServiceBills.CustAddr + 
                    "',RefPOId='" + objVServiceBills.PoNo + "',PODate='" + objVServiceBills.PoDate.ToShortDateString() + 
                    "',DcNo='" + objVServiceBills.DcNo + "',DcDate='" + objVServiceBills.DcDate.ToShortDateString() + "',Transport='" + objVServiceBills.Transport + 
                    "',Vehicleno='" + objVServiceBills.VehicleNo + "'" +",CSTno='" + objVServiceBills.CSTno + "',TINno='" + objVServiceBills.TINno + 
                    "',PayTerm='" + objVServiceBills.PayTerm + "',InvRem='" + objVServiceBills.InvRem + "',OutBill=" + objVServiceBills.OutBill + 
                    ",InBill=" + objVServiceBills.InBill + ",DiscPerc=" + objVServiceBills.DiscPerc + ",DiscAmt=" + objVServiceBills.DiscAmt + 
                    ",PFPerc=" + objVServiceBills.PFPerc + ",PFAmt=" + objVServiceBills.PFAmt + ",ServTax=" + objVServiceBills.ServTax + 
                    ",CessOnServTax=" + objVServiceBills.CessOnServTax + ",HighCessOnServTax=" + objVServiceBills.HighCessOnServTax + ",KVAT=" + objVServiceBills.KVAT +
                    ",KVATTaxableAmt=" + objVServiceBills.KVATTaxableAmt + ",AnyOtherChrg=" + objVServiceBills.AnyOtherChrg + ",TotVal=" + objVServiceBills.TotVal + 
                    ",Balance=" + objVServiceBills.TotVal + ",CompanyId=" + objVServiceBills.CompanyId + ",NoOfItems=" + NoOfItems + ",ModifiedBy=" + Variabl.gUserId + 
                    ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',ReviewedBy=" + objVServiceBills.ReviewedBy + ",ApprovedBy=" + objVServiceBills.ApprovedBy + 
                    " WHERE ServiceId = " + objVServiceBills.ServiceId + "";
            }
            return (General.Execute_Query(tQuery));
        }


        public void SaveGridServiceInv(DataTable tTable, string ServiceId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO ServiceInvSub (ServiceId,SlNo,ItemId,UOM,Qty,Rate,Discount,Amount,RowRem) VALUES " +
                          "(" + dRow["ServiceId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," + dRow["Rate"] + "," + dRow["Discount"] + "," + dRow["Amount"] + ",'" + dRow["RowRem"] + "')";

                General.Execute_Query(tQuery);
            }
        }

        public void Delete_Details_ServiceId_from_DB(int tServiceId)
        {
            General.Insert_Update_Delete("Delete from ServiceInvSub where ServiceId=" + tServiceId + "");
        }

        public bool DeleteServiceInv(int tServiceId)
        {
            string tQuery = "";
            General.Insert_Update_Delete("Delete from ServiceInvSub where ServiceId=" + tServiceId + "");
            tQuery = "Delete from ServiceInv where ServiceId = " + tServiceId + "";
            return (General.Execute_Query(tQuery));
        }

        public bool CountDcInvoice()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select * from ServiceInv where CompanyId = " + Variabl.gCompanyId + "");

            return tResult;
        }

        public clsVServiceBills GetServiceInv(string tServiceId)
        {
            clsVServiceBills objVServiceBills = new clsVServiceBills();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from ServiceInv where ServiceId = " + tServiceId + " ");

            if (table.Rows.Count > 0)
            {
                objVServiceBills.ServiceId = Convert.ToInt32(table.Rows[0]["ServiceId"].ToString());
                objVServiceBills.CustomerId = Convert.ToInt32(table.Rows[0]["CustId"].ToString());
                objVServiceBills.InvNo = table.Rows[0]["InvNo"].ToString();
                if (objVServiceBills.InvNo == "")
                    objVServiceBills.InvNoIn = table.Rows[0]["InvNoIn"].ToString();
                objVServiceBills.InvDate = Convert.ToDateTime(table.Rows[0]["InvDate"].ToString());
                objVServiceBills.CustAddr = table.Rows[0]["CustAddr"].ToString();
                objVServiceBills.PoNo = table.Rows[0]["RefPOId"].ToString();
                objVServiceBills.PoDate = Convert.ToDateTime(table.Rows[0]["PoDate"].ToString());
                objVServiceBills.DcNo = table.Rows[0]["DcNo"].ToString();
                objVServiceBills.DcDate = Convert.ToDateTime(table.Rows[0]["DcDate"].ToString());
                objVServiceBills.Transport = table.Rows[0]["Transport"].ToString();
                objVServiceBills.VehicleNo = table.Rows[0]["VehicleNo"].ToString();
                objVServiceBills.CSTno = table.Rows[0]["CSTno"].ToString();
                objVServiceBills.TINno = table.Rows[0]["TINno"].ToString();
                objVServiceBills.OutBill = Convert.ToBoolean(table.Rows[0]["OutBill"].ToString());
                objVServiceBills.InBill = Convert.ToBoolean(table.Rows[0]["InBill"].ToString());
                objVServiceBills.PayTerm = table.Rows[0]["PayTerm"].ToString();
                objVServiceBills.InvRem = table.Rows[0]["InvRem"].ToString();
                objVServiceBills.DiscPerc = Convert.ToDecimal(table.Rows[0]["DiscPerc"].ToString());
                objVServiceBills.DiscAmt = Convert.ToDecimal(table.Rows[0]["DiscAmt"].ToString());
                objVServiceBills.PFPerc = Convert.ToDecimal(table.Rows[0]["PFPerc"].ToString());
                objVServiceBills.PFAmt = Convert.ToDecimal(table.Rows[0]["PFAmt"].ToString());
                objVServiceBills.ServTax = Convert.ToDecimal(table.Rows[0]["ServTax"].ToString());
                objVServiceBills.CessOnServTax = Convert.ToDecimal(table.Rows[0]["CessOnServTax"].ToString());
                objVServiceBills.HighCessOnServTax = Convert.ToDecimal(table.Rows[0]["HighCessOnServTax"].ToString());
                objVServiceBills.KVAT = Convert.ToDecimal(table.Rows[0]["KVAT"].ToString());
                objVServiceBills.KVATTaxableAmt = Convert.ToDecimal(table.Rows[0]["KVATTaxableAmt"].ToString());
                objVServiceBills.AnyOtherChrg = Convert.ToDecimal(table.Rows[0]["AnyOtherChrg"].ToString());
                objVServiceBills.TotVal = Convert.ToDecimal(table.Rows[0]["TotVal"].ToString());
                objVServiceBills.CompanyId = Variabl.gCompanyId;
                if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
                {
                    objVServiceBills.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                    objVServiceBills.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
                }
                if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
                {
                    objVServiceBills.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                    objVServiceBills.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
                }

            }
            return objVServiceBills;
        }

        public DataTable GetGridServiceInv(string tServiceId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from ServiceInvSub where ServiceId = " + tServiceId + "");
            return table;
        }

        public DataTable LoadDrwCodeDescriptionDetls(string tItemId)
        {
            DataTable table = new DataTable();

            //doing new one for new requirement
            table = General.Get_DBRec_Details("select S.ServiceCode as ItemName,S.ServiceDescn as ItemCode from Services S where S.Id=" + tItemId + "");


            //old query used for old requirement
            //table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from ServiceItems where ItemId=" + tItemId + "");
            return table;
        }














    }
}
