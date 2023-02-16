using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Data;
using MySql.Data.MySqlClient;
using eTrans.Modules;
using System.Windows.Forms;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsMiscMore
    {
        public DataTable ClearMoreDetailsGrid()
        {           
            string tQuery = "";
            tQuery = "select * from MiscMoreSub where CompanyId =0";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);         
            return table;
        }

        public clsVMiscMore GetMoreDetails(string tCompanyId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";
            tQuery = "select * from MiscMore where CompanyId = " + tCompanyId + " ";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVMiscMore objVMoreDetails = new clsVMiscMore();
            if (table.Rows.Count > 0)
            {
                objVMoreDetails.CompanyId = Variabl.gCompanyId;
                objVMoreDetails.chIsManfSales = Convert.ToBoolean(table.Rows[0]["Sales1to1"].ToString());
                objVMoreDetails.chIsLabourSales = Convert.ToBoolean(table.Rows[0]["Labour1to1"].ToString());
                objVMoreDetails.chIsSubcontractJob = Convert.ToBoolean(table.Rows[0]["SubCon1to1"].ToString());
                objVMoreDetails.chIsManfDC = Convert.ToBoolean(table.Rows[0]["MfgPreFormatDC"].ToString());
                objVMoreDetails.chIsLabourDC = Convert.ToBoolean(table.Rows[0]["LbrPreFormatDC"].ToString());
                objVMoreDetails.chIsManfInvoice = Convert.ToBoolean(table.Rows[0]["MfgPreFormatInvoice"].ToString());
                objVMoreDetails.chIsLabourInvoice = Convert.ToBoolean(table.Rows[0]["LbrPreFormatInvoice"].ToString());
                objVMoreDetails.chkPDF = Convert.ToBoolean(table.Rows[0]["PDF"].ToString());
                objVMoreDetails.OBalance = Convert.ToDecimal(table.Rows[0]["OpenBal"].ToString());
                objVMoreDetails.ODate = Convert.ToDateTime(table.Rows[0]["DateOpenBal"].ToString());
                objVMoreDetails.PF = Convert.ToDecimal(table.Rows[0]["PF"].ToString());
                objVMoreDetails.PFSealing = Convert.ToDecimal(table.Rows[0]["MaxPF"].ToString());
                objVMoreDetails.ESI = Convert.ToDecimal(table.Rows[0]["ESI"].ToString());
                objVMoreDetails.ESISealing = Convert.ToDecimal(table.Rows[0]["MaxESI"].ToString());
                objVMoreDetails.chIsBasic = Convert.ToBoolean(table.Rows[0]["Basic"].ToString());
                objVMoreDetails.chIsDA = Convert.ToBoolean(table.Rows[0]["DA"].ToString());
                objVMoreDetails.chIsHRA = Convert.ToBoolean(table.Rows[0]["HRA"].ToString());
                objVMoreDetails.chIsConveyance = Convert.ToBoolean(table.Rows[0]["Conveyance"].ToString());

                objVMoreDetails.chIsMedicalAllow = Convert.ToBoolean(table.Rows[0]["MedicalAllow"].ToString());
                objVMoreDetails.chIsAttdBonus = Convert.ToBoolean(table.Rows[0]["salAttBonus"].ToString());
                objVMoreDetails.chIsSplAllow = Convert.ToBoolean(table.Rows[0]["SplAllow"].ToString());
                objVMoreDetails.chIsOTTime = Convert.ToBoolean(table.Rows[0]["OTtimes"].ToString());

                objVMoreDetails.chIsMiscEarn = Convert.ToBoolean(table.Rows[0]["MiscEarning"].ToString());
                objVMoreDetails.chIsOtherAllow = Convert.ToBoolean(table.Rows[0]["OtherAllow"].ToString());
                objVMoreDetails.UserName = table.Rows[0]["eSugamId"].ToString();
                objVMoreDetails.Password = table.Rows[0]["eSugamPwd"].ToString();
                objVMoreDetails.CommodityCode = table.Rows[0]["eSugamComm"].ToString();

                objVMoreDetails.EmailFrom = table.Rows[0]["EmailFrom"].ToString();
                objVMoreDetails.EmailCC = table.Rows[0]["EmailCC"].ToString();
                objVMoreDetails.EmailSMTP = table.Rows[0]["EmailSMTP"].ToString();
                objVMoreDetails.EmailUN = table.Rows[0]["EmailUN"].ToString();
                objVMoreDetails.EmailPWD = table.Rows[0]["EmailPWD"].ToString();
                objVMoreDetails.OTGraceMins = Convert.ToInt16( table.Rows[0]["OTGraceMins"].ToString());
                objVMoreDetails.Profit = Convert.ToDecimal(table.Rows[0]["Profit"].ToString());
                objVMoreDetails.EmailSMTPPort = Convert.ToInt16(table.Rows[0]["EmailSMTPPort"].ToString());
                objVMoreDetails.GeneralTerms = table.Rows[0]["GeneralTerms"].ToString();
            }

            return objVMoreDetails;
        }

        public DataTable GetGridMoreDetails(string tCompanyId)
        {
            string tQuery = "";
            tQuery = "select * from MiscMoreSub where CompanyId =" + tCompanyId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);           
            return table;
        }

        public bool UpdateMoreDetails(clsVMiscMore objVMoreDetails)
        {
            string tQuery = "";

            tQuery = " UPDATE MiscMore SET Sales1to1=" + objVMoreDetails.chIsManfSales + ",Labour1to1 = " + objVMoreDetails.chIsLabourSales + ",SubCon1to1 = " + objVMoreDetails.chIsSubcontractJob + 
                     ",MfgPreFormatDC= " + objVMoreDetails.chIsManfDC + ",LbrPreFormatDC =" + objVMoreDetails.chIsLabourDC + ",MfgPreFormatInvoice=" + objVMoreDetails.chIsManfInvoice + "" +
                     ",LbrPreFormatInvoice =" + objVMoreDetails.chIsLabourInvoice + ",PDF =" + objVMoreDetails.chkPDF + ",OpenBal = " + objVMoreDetails.OBalance +
                     ",DateOpenBal='" + objVMoreDetails.ODate.ToString("yyyy/MM/dd hh:mm:ss") + "',PF = " + objVMoreDetails.PF + ",MaxPF = " + objVMoreDetails.PFSealing + ",ESI = " + objVMoreDetails.ESI + "" +
                     ",MaxESI=" + objVMoreDetails.ESISealing + ",Basic= " + objVMoreDetails.chIsBasic + ",DA= " + objVMoreDetails.chIsDA + ",HRA = " + objVMoreDetails.chIsHRA + 
                     ",Conveyance= " + objVMoreDetails.chIsConveyance + ",MedicalAllow=" + objVMoreDetails.chIsMedicalAllow + "" + ",salAttBonus=" + objVMoreDetails.chIsAttdBonus + 
                     ",SplAllow=" + objVMoreDetails.chIsSplAllow + ",OTtimes = " + objVMoreDetails.chIsOTTime + ",MiscEarning = " + objVMoreDetails.chIsMiscEarn + 
                     ",OtherAllow =" + objVMoreDetails.chIsOtherAllow + ",eSugamId='" + objVMoreDetails.UserName + "',eSugamPwd='" + objVMoreDetails.Password + 
                     "',eSugamComm='" + objVMoreDetails.CommodityCode + "',EmailFrom='" + objVMoreDetails.EmailFrom + "',EmailCC='" + objVMoreDetails.EmailCC + 
                     "',EmailSMTP='" + objVMoreDetails.EmailSMTP + "',EmailUN='" + objVMoreDetails.EmailUN + "',EmailPWD='" + objVMoreDetails.EmailPWD + "' " +
                     ",OTGraceMins=" + objVMoreDetails.OTGraceMins + ",GeneralTerms = '" + objVMoreDetails.GeneralTerms + "',Profit=" + objVMoreDetails.Profit + ",EmailSMTPPort=" + objVMoreDetails.EmailSMTPPort +
                    " WHERE CompanyId = " + objVMoreDetails.CompanyId + "";

            return (General.Execute_Query(tQuery));
        }

        public void SaveGridMoreDetails(DataTable tTable, clsVMiscMore objVMoreDetails)
        {
            string tQuery = "";

            MySqlCommand cm = new MySqlCommand();
            cm.CommandType = CommandType.Text;
            cm.CommandText = "delete from MiscMoreSub where CompanyId = " + objVMoreDetails.CompanyId + "";
            cm.Connection = ModConnection.GeneraloCon;
            cm.ExecuteNonQuery();

            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO MiscMoreSub (CompanyId,SlNo,SalesLabour,SubconDc,MfgInv,LabInv) VALUES " +
                         "(" + dRow["CompanyId"] + "," + dRow["SlNo"] + ",'" + dRow["SalesLabour"] + "','" + dRow["SubconDc"] + "','" + dRow["MfgInv"] + "','" + dRow["LabInv"] + "')";

                General.Execute_Query(tQuery);
            }
        }


        public bool DeleteGridViewMoreDetails(int tMoreMDetailsId)
        {
            string tQuery = "";

            tQuery = " delete from tblMoreMasterDetails where MoreMDetailsId = " + tMoreMDetailsId + "";
            return (General.Execute_Query(tQuery));

        }
    }
}
