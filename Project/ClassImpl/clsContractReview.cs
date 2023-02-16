using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.ClassImpl
{
    class clsContractReview
    {

        public bool SaveContractMaster(clsVContractReview objVContractReview)
        {
            string tQuery = "";
            tQuery = "INSERT INTO contractreview (Id,ReviewDescription,CompanyId) Values (" + objVContractReview.Id + ", '" + objVContractReview.ReviewDescription +
                "', " + Variabl.gCompanyId + ")";
            return(General.Execute_Query(tQuery));
            
        }

        public bool UpdateContractMaster(clsVContractReview objVContractReview)
        {
            string tQuery = "";
            tQuery = "UPDATE contractreview SET ReviewDescription ='" + objVContractReview.ReviewDescription +
                "', CompanyId = " + Variabl.gCompanyId + "  where Id=" + objVContractReview.Id + " ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeleteContractMaster(int tId)
        {
            string tQuery = "";
            tQuery = "delete from contractreview where Id=" + tId + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVContractReview GetContractMasterDetails(string tId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from contractreview where Id  = " + tId + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVContractReview objVContractReview = new clsVContractReview();

            objVContractReview.Id = Convert.ToInt32(table.Rows[0]["Id"].ToString());
            objVContractReview.ReviewDescription = table.Rows[0]["ReviewDescription"].ToString();
            return objVContractReview;


           
        }

        public bool CountContractReviewDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from contractreview  where CompanyId = " + Variabl.gCompanyId + "";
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

        public bool GetContractReviewDetails(TextBox txtId)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from contractreview  where  Id='" + txtId.Text + "'";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

      
            
        }
    }


