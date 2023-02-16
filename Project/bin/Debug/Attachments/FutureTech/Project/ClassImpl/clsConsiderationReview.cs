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
    class clsConsidearionReview
    {

        public bool SaveContractMaster(clsVConsiderationReview objVConsiderationReview)
        {
            string tQuery = "";
            tQuery = "INSERT INTO considerationview (Id,ConsiderationDescription,CompanyId) Values (" + objVConsiderationReview.Id + ", '" + objVConsiderationReview.ConsiderationDescription +
                "', " + Variabl.gCompanyId + ")";
            return(General.Execute_Query(tQuery));
            
        }

        public bool UpdateContractMaster(clsVConsiderationReview objVConsiderationReview)
        {
            string tQuery = "";
            tQuery = "UPDATE considerationview SET ConsiderationDescription ='" + objVConsiderationReview.ConsiderationDescription +
                "', CompanyId = " + Variabl.gCompanyId + "  where Id=" + objVConsiderationReview.Id + " ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeleteContractMaster(int tId)
        {
            string tQuery = "";
            tQuery = "delete from considerationview where Id=" + tId + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVConsiderationReview GetContractMasterDetails(string tId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from considerationview where Id  = " + tId + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVConsiderationReview objVConsiderationReview = new clsVConsiderationReview();

            objVConsiderationReview.Id = Convert.ToInt32(table.Rows[0]["Id"].ToString());
            objVConsiderationReview.ConsiderationDescription = table.Rows[0]["ConsiderationDescription"].ToString();
            return objVConsiderationReview;


           
        }

        public bool CountContractReviewDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from considerationview  where CompanyId = " + Variabl.gCompanyId + "";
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

            tQuery = "Select Count(*) as tCount  from considerationview  where  Id='" + txtId.Text + "'";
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


