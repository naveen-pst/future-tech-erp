using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using System.Data;
using eTrans.Modules;
using eTrans.ClassImpl;
using eTrans.ClassDomain;


namespace eTrans.ClassImpl
{
    class ClsTaxMaster
    {
        public bool SaveTaxMaxter(ClsVTaxMaxter objVTaxMaxter)
        {
            string tQuery = "";

            tQuery = "INSERT INTO TermsAndConditions (Id,PartyType,PartyId,Terms,TermsId,PaymentTerms,Note)VALUES('" + objVTaxMaxter.Id + "','" + objVTaxMaxter.PartyType + "'," + 
                objVTaxMaxter.PartyId + ",'" + objVTaxMaxter.Terms + "'," + objVTaxMaxter.TermsId  + "," + objVTaxMaxter.PaymentTerms +  ",'" + objVTaxMaxter.Note + "')";
            return (General.Execute_Query(tQuery));

            tQuery = "INSERT INTO payment_priceterms (Id,Payment_terms,Price_terms)VALUES(" + objVTaxMaxter.Id + ",'" + objVTaxMaxter.PayTerms + "','" + objVTaxMaxter.PriceTerms + "')"; 
            return (General.Execute_Query(tQuery));


        }
        public bool UpdateTaxMaxter(ClsVTaxMaxter objVTaxMaxter)
        {
            string tQuery = "";

            tQuery = "UPDATE TermsAndConditions SET PartyType = '" + objVTaxMaxter.PartyType + "', PartyId = '" + objVTaxMaxter.PartyId + "',Terms = '" +
                objVTaxMaxter.Terms + "',TermsId=" + objVTaxMaxter.TermsId + ",PaymentTerms=" + objVTaxMaxter.PaymentTerms + ",Note='" + objVTaxMaxter.Note + 
                "' Where Id =" + objVTaxMaxter.Id;
            return (General.Execute_Query(tQuery));


            tQuery = "UPDATE payment_priceterms SET Id = " + objVTaxMaxter.Id + ", Payment_terms = '" + objVTaxMaxter.PayTerms + "',Price_terms = '" +
                objVTaxMaxter.PriceTerms + "' Where Id =" + objVTaxMaxter.Id;
           
            return (General.Execute_Query(tQuery));



        }

        public bool DeleteTaxMaxter(string tTaxid)
        {
            string tQuery = "";

            tQuery = " delete from TermsAndConditions  where Taxid = '" + tTaxid + "'";
            return (General.Execute_Query(tQuery));
        }

        public bool CountTaxMaster()
        {
            string tQuery = "";

            tQuery = "Select Count(Id) as tCount  from  TermsAndConditions ";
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

        public ClsVTaxMaxter GetTaxMaxter(string tTaxid)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";
            tQuery = "select * from  TermsAndConditions where Id = '" + tTaxid + "' ";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            ClsVTaxMaxter objVTaxMaxter = new ClsVTaxMaxter();

            objVTaxMaxter.Id = Convert.ToInt32(table.Rows[0]["Id"]);
            objVTaxMaxter.PartyType = Convert.ToInt32(table.Rows[0]["PartyType"].ToString());
            objVTaxMaxter.PartyId = Convert.ToInt32(table.Rows[0]["PartyId"].ToString());
            objVTaxMaxter.Terms = table.Rows[0]["Terms"].ToString();
            objVTaxMaxter.TermsId = Convert.ToInt32(table.Rows[0]["TermsId"].ToString());
            objVTaxMaxter.PaymentTerms = Convert.ToDouble(table.Rows[0]["PaymentTerms"].ToString());
            objVTaxMaxter.Note = table.Rows[0]["Note"].ToString();
            

            return objVTaxMaxter;
        }

    }
}
