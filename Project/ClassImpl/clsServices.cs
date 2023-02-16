using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;


namespace eTrans.ClassImpl
{
    class clsServices
    {
        

        public bool SaveServices(clsVServices objVServices)
        {
            string tQuery = "";

            tQuery = "INSERT INTO Services (ServiceCode,ServiceDescn,UOM,Annexure,HSNCode) VALUES " +
                " ('" + objVServices.ServiceCode + "','" + objVServices.ServiceDescn.ToString().Replace("'","?") + "'," + 
                objVServices.UOM + ",'" + objVServices.Annexure.ToString().Replace("'", "?") + "'," + objVServices.HSNId + ")";

            return (General.Execute_Query(tQuery));
        }

        public bool UpdateServicesMaster(clsVServices objVServices)
        {
            string tQuery = "";
            tQuery = "UPDATE Services SET ServiceCode='" + objVServices.ServiceCode  +
                    "',ServiceDescn = '" + objVServices.ServiceDescn.ToString().Replace("'", "?") + "',UOM=" + objVServices.UOM + 
                    ",Annexure = '" + objVServices.Annexure.ToString().Replace("'", "?") + "',HSNCode=" + objVServices.HSNId +
                    " where Id=" + objVServices.ServiceId + " ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeleteServicesMaster(int tServiceId)
        {
            string tQuery = "";
            tQuery = "delete from Services where Id=" + tServiceId + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVServices GetServicesMasterDetails(int tPartId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from Services where Id = " + tPartId + "";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVServices objVServices = new clsVServices();

            objVServices.ServiceId = Convert.ToInt32(table.Rows[0]["Id"].ToString());
            objVServices.ServiceCode = table.Rows[0]["ServiceCode"].ToString();
            objVServices.ServiceDescn = table.Rows[0]["ServiceDescn"].ToString();
            objVServices.UOM = Convert.ToInt32(table.Rows[0]["UOM"].ToString());
            objVServices.Annexure = table.Rows[0]["Annexure"].ToString();
            objVServices.HSNId = Convert.ToInt32(table.Rows[0]["HSNCode"].ToString());

            return objVServices;
        }

        public bool CountServicesDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from Services";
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

        public bool GetServiceDetails(TextBox txtServiceCode,TextBox txtServiceDescription)
        {
            string tQuery = "";

            //tQuery = "Select Count(*) as tCount  from Services where ServiceCode='" + txtServiceCode.Text + "'and ServiceDescn = '"+ txtServiceDescription.Text.ToString().Replace("'","?") + "' ";
            tQuery = "Select Count(*) as tCount  from Services where ServiceCode='" + txtServiceCode.Text.Replace("'", "?") + "'";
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
