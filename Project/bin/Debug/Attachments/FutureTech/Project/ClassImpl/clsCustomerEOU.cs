using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using eTrans.Modules;

using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsCustomerEOU
    {
        public bool SaveEOU(clsVCustomerEOU objVEOU)
        {
            string tQuery = "";

            tQuery = "insert into tblCustomerEOU(CustId,LicenseNo,LicenseDate,LicenseUpTo,FormType,FormNo,FormDate,Amount,LUTNo,LutDate,NotificationNo,NotificatioDate" +
                     ",AuthorisedPerson,ContactNo,Remarks,CompanyId) VALUES " +
                    "(" + objVEOU.CustomerId + ",'" + objVEOU.LicenseNo + "','" + objVEOU.LicenseDate.ToShortDateString() + "','" + objVEOU.LicenseUpTo.ToShortDateString() + "','" + objVEOU.FormType + "','" + objVEOU.FormNo + "'" +
                    ",'" + objVEOU.FormDate.ToShortDateString() + "'," + objVEOU.Amount + ",'" + objVEOU.LUTNo + "','" + objVEOU.LutDate.ToShortDateString() + "','" + objVEOU.NotificationNo + "','" + objVEOU.NotificatioDate.ToShortDateString() + "'" +
                    ",'" + objVEOU.AuthorisedPerson + "','" + objVEOU.ContactNo + "','" + objVEOU.Remarks + "'," + objVEOU.CompanyId + ")";

            return (General.Execute_Query(tQuery));
        }

        public bool CountEOUDetails()
        {

            string tQuery = "";
            tQuery = "Select Count(*) as tCount  from  tblCustomerEOU where CompanyId = " + Variabl.gCompanyId + "";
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

        public bool GetEOU()
        {
            string tQuery = "";
            tQuery = "Select Count(*) as tCount from tblCustomerEOU where CompanyId = " + Variabl.gCompanyId + "";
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

        public clsVCustomerEOU GetEOUDetails(string tCustomerId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";
            tQuery = "select * from  tblCustomerEOU where CustId = " + tCustomerId + " ";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVCustomerEOU objVEOU = new clsVCustomerEOU();

            objVEOU.CustomerId = Convert.ToInt32(table.Rows[0]["CustId"].ToString());
            objVEOU.LicenseNo = table.Rows[0]["LicenseNo"].ToString();

            objVEOU.LicenseDate = Convert.ToDateTime(table.Rows[0]["LicenseDate"].ToString());
            objVEOU.LicenseUpTo = Convert.ToDateTime(table.Rows[0]["LicenseUpTo"].ToString());
            objVEOU.FormType = table.Rows[0]["FormType"].ToString();
            objVEOU.FormNo = table.Rows[0]["FormNo"].ToString();
            objVEOU.FormDate = Convert.ToDateTime(table.Rows[0]["TinNo"].ToString());
            objVEOU.Amount = Convert.ToDecimal(table.Rows[0]["Amount"].ToString());
            objVEOU.LUTNo = table.Rows[0]["LUTNo"].ToString();
            objVEOU.LutDate = Convert.ToDateTime(table.Rows[0]["LutDate"].ToString());
            objVEOU.NotificationNo = table.Rows[0]["NotificationNo"].ToString();
            objVEOU.NotificatioDate = Convert.ToDateTime(table.Rows[0]["NotificatioDate"].ToString());

            objVEOU.AuthorisedPerson = table.Rows[0]["AuthorisedPerson"].ToString();
            objVEOU.ContactNo = table.Rows[0]["ContactNo"].ToString();
            objVEOU.Remarks = table.Rows[0]["Remarks"].ToString();
            
            return objVEOU;
        }


        public bool UpdateEOU(clsVCustomerEOU objVEOU)
        {
            string tQuery = "";

            tQuery = " UPDATE tblCustomerEOU SET LicenseNo='" + objVEOU.LicenseNo + "',LicenseDate = '" + objVEOU.LicenseDate.ToShortDateString() + "',LicenseUpTo = '" + objVEOU.LicenseUpTo.ToShortDateString() + "',FormType= '" + objVEOU.FormType + "',FormNo ='" + objVEOU.FormNo + "',FormDate=" + objVEOU.FormDate.ToShortDateString() + "'" +
                     ",Amount =" + objVEOU.Amount + ",LUTNo = '" + objVEOU.LUTNo + "',LutDate='" + objVEOU.LutDate.ToShortDateString() + "',NotificationNo = '" + objVEOU.NotificationNo + "',NotificatioDate = '" + objVEOU.NotificatioDate.ToShortDateString() + "',AuthorisedPerson = '" + objVEOU.AuthorisedPerson + "'" +
                     ",ContactNo='" + objVEOU.ContactNo + "',Remarks= '" + objVEOU.Remarks + "' WHERE CustId = " + objVEOU.CustomerId + "";

            return (General.Execute_Query(tQuery));
        }

        public bool DeletEOU(string tCustomerId)
        {
            string tQuery = "";

            tQuery = "delete from tblCustomerEOU where CustId =  " + tCustomerId + "";
            return (General.Execute_Query(tQuery));
        }


    }
}
