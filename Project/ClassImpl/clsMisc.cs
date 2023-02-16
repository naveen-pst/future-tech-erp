using System;
using System.Collections.Generic;
using System.Text;

using System.Data;
using MySql.Data.MySqlClient;
using eTrans.ClassDomain;
using eTrans.Modules;


namespace eTrans.ClassImpl
{
    class clsMisc
    {
        public bool UpdateCompanyInformation(clsVMisc objVMisc)
        {
            string tQuery = "";

            tQuery = "UPDATE Misc SET PrintHead= '" + objVMisc.PageAddress.Replace("'", "''") + "',PrintShortAddr = '" + objVMisc.PrintAddress.Replace("'", "''") + "',RoffPurch =" + objVMisc.chIsPurchase + ",RoffSales=" + objVMisc.chIsManfSales + ",RoffLabour=" + objVMisc.chIsLabour + ",RoffSubCon=" + objVMisc.chIsSubcontractJob + "" +
                    ",ReTrkRejPurch= " + objVMisc.chIsPOPurchase + ",ReTrkRejMfgSale=" + objVMisc.chIsPOManfSales + ",ReTrkRejLabourSale=" + objVMisc.chIsPOLabourJob + ",ReTrkRejSubCon=" + objVMisc.chIsPOSubContract + ",BookTypeDC=" + objVMisc.DCOutType + ",BookTypeINV=" + objVMisc.InvType + ",RedStkM=" + objVMisc.chIsStockSales + "" +
                    ",MyLSTNo='" + objVMisc.LSTNo + "',MyCSTNo='" + objVMisc.CSTNo + "',MyGSTRegNo='" + objVMisc.TinNo + "',MyServRegNo='" + objVMisc.ServRegnNo + "',MyPANNo='" + objVMisc.PANNo + "',Rng= '" + objVMisc.Range + "',Divi= '" + objVMisc.Division + "',Commission= '" + objVMisc.Commissionerate + "'" +
                    ",AcctCircle = '" + objVMisc.LVONo + "',PrefixQuote = '" + objVMisc.PfxQutNo + "',PrefixPO = '" + objVMisc.PfxPOPurchase + "',PrefixWO = '" + objVMisc.PfxPOSubCont + "',PrefixProInvoice = '" + objVMisc.PfxProInvoice + "',PrefixMfgInvoice = '" + objVMisc.PfxMfgInvoice + "' WHERE CompanyId = " + objVMisc.CompanyId + "";

            return (General.Execute_Query(tQuery));
        }

        public bool DeleteCompanyInformation(string tCompanyId)
        {
            string tQuery = "";

            tQuery = "delete from Misc where CompanyId = " + tCompanyId + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVMisc GetCompanyInformationDetails(string tCompanyId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";
            tQuery = "select * from Misc where CompanyId = " + tCompanyId + " ";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVMisc objVMisc = new clsVMisc();
            if (table.Rows.Count > 0)
            {
                objVMisc.CompanyId = Convert.ToInt32(table.Rows[0]["CompanyId"].ToString());
                objVMisc.PageAddress = table.Rows[0]["PrintHead"].ToString();
                objVMisc.PrintAddress = table.Rows[0]["PrintShortAddr"].ToString();
                objVMisc.chIsPurchase = Convert.ToBoolean(table.Rows[0]["RoffPurch"].ToString());
                objVMisc.chIsManfSales = Convert.ToBoolean(table.Rows[0]["RoffSales"].ToString());
                objVMisc.chIsLabour = Convert.ToBoolean(table.Rows[0]["RoffLabour"].ToString());
                objVMisc.chIsSubcontractJob = Convert.ToBoolean(table.Rows[0]["RoffSubCon"].ToString());
                objVMisc.chIsPOPurchase = Convert.ToBoolean(table.Rows[0]["ReTrkRejPurch"].ToString());
                objVMisc.chIsPOManfSales = Convert.ToBoolean(table.Rows[0]["ReTrkRejMfgSale"].ToString());
                objVMisc.chIsPOLabourJob = Convert.ToBoolean(table.Rows[0]["ReTrkRejLabourSale"].ToString());
                objVMisc.chIsPOSubContract = Convert.ToBoolean(table.Rows[0]["ReTrkRejSubCon"].ToString());
                objVMisc.DCOutType = Convert.ToInt32(table.Rows[0]["BookTypeDC"].ToString());
                objVMisc.InvType = Convert.ToInt32(table.Rows[0]["BookTypeINV"].ToString());
                objVMisc.chIsStockSales = Convert.ToBoolean(table.Rows[0]["RedStkM"].ToString());
                objVMisc.LSTNo = table.Rows[0]["MyLSTNo"].ToString();
                objVMisc.CSTNo = table.Rows[0]["MyCSTNo"].ToString();
                objVMisc.TinNo = table.Rows[0]["MyGSTRegNo"].ToString();
                objVMisc.ServRegnNo = table.Rows[0]["MyServRegNo"].ToString();
                objVMisc.PANNo = table.Rows[0]["MyPANNo"].ToString();
                objVMisc.Range = table.Rows[0]["Rng"].ToString();
                objVMisc.Division = table.Rows[0]["Divi"].ToString();
                objVMisc.Commissionerate = table.Rows[0]["Commission"].ToString();

                objVMisc.LVONo = table.Rows[0]["AcctCircle"].ToString();
                objVMisc.PfxQutNo = table.Rows[0]["PrefixQuote"].ToString();

                objVMisc.PfxPOPurchase = table.Rows[0]["PrefixPO"].ToString();
                objVMisc.PfxPOSubCont = table.Rows[0]["PrefixWO"].ToString();
                objVMisc.PfxProInvoice = table.Rows[0]["PrefixProInvoice"].ToString();
                objVMisc.PfxMfgInvoice = table.Rows[0]["PrefixMfgInvoice"].ToString();
            }
            return objVMisc;
        }

    }
}
