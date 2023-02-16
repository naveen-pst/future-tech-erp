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
    class clsMainProcess
    {

        public bool SaveProcess(clsVMainProcess objVMainProcess)
        {
            string tQuery = "";

            tQuery = "INSERT INTO Process (ProcID,ProcName,CompanyId,ProcessType,ProcessCost) VALUES " +
                " (" + objVMainProcess.ProcId + ",'" + objVMainProcess.ProcName + "'," + Variabl.gCompanyId + "," + objVMainProcess.ProcessType + "," + objVMainProcess.ProcessCost + ")";

            if (objVMainProcess.ProcessType == 1 | objVMainProcess.ProcessType == 2)
            {
                General.Execute_Query(tQuery);
                int SProcessId = Convert.ToInt32( General.Get_New_Id("SpecialProcess", "SProcessId"));

                tQuery = "INSERT INTO SpecialProcess (SProcessid,ProcessName,ProcessSpecification,ProcessCost,CompanyId,MainProcessId,ProcessType) VALUES " +
                " (" + SProcessId + ",'" + objVMainProcess.ProcName + "','" + objVMainProcess.ProcName + "'," + objVMainProcess.ProcessCost + ", " +
                Variabl.gCompanyId + "," + objVMainProcess.ProcId + "," + objVMainProcess.ProcessType + " )";

                return (General.Execute_Query(tQuery));
            }
            else
                return (General.Execute_Query(tQuery));
            
        }

        public bool UpdateProcess(clsVMainProcess objVMainProcess)
        {
            string tQuery = "";
            tQuery = "UPDATE Process SET ProcID = " + objVMainProcess.ProcId + ",ProcName='" + objVMainProcess.ProcName + "',CompanyId =" + Variabl.gCompanyId +
                ",ProcessType=" + objVMainProcess.ProcessType + ",ProcessCost=" + objVMainProcess.ProcessCost + " Where ProcId =" + objVMainProcess.ProcId;

            if (objVMainProcess.ProcessType == 1)
            {
                General.Execute_Query(tQuery);

                int SProcessId = General.Retrieve_Id("Select SProcessId from SpecialProcess Where MainProcessId = " + objVMainProcess.ProcId);

                tQuery = "UPDATE SpecialProcess SET SProcessid = " + SProcessId + ",ProcessName='" + objVMainProcess.ProcName +
                "',ProcessSpecification='" + objVMainProcess.ProcName + "',ProcessCost=" + objVMainProcess.ProcessCost + ",MainProcessId=" + objVMainProcess.ProcId +
                ",ProcessType=" + objVMainProcess.ProcessType + " , CompanyId = " + Variabl.gCompanyId + " where SProcessid=" + SProcessId + " ";

                return (General.Execute_Query(tQuery));
            }
            else
                return (General.Execute_Query(tQuery));
        }

        public bool DeleteProcessMaster(int tSProcessid )
        {
            string tQuery = "";
            tQuery = "delete from Process where ProcID=" + tSProcessid + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVMainProcess GetProcessMasterDetails(string tSProcessid)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from Process where ProcID  = " + tSProcessid + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVMainProcess objVMainProcess = new clsVMainProcess();

            objVMainProcess.ProcId = Convert.ToInt32(table.Rows[0]["ProcID"].ToString());
            objVMainProcess.ProcName = table.Rows[0]["ProcName"].ToString();
            objVMainProcess.ProcessType = Convert.ToInt32(table.Rows[0]["ProcessType"]);
            objVMainProcess.ProcessCost = Convert.ToDouble(table.Rows[0]["ProcessCost"]);


            return objVMainProcess;
        }

        public bool CountProcessDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from Process Where CompanyId=" + Variabl.gCompanyId;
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

        public bool GetProcessDetails(TextBox txtId)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from Process where  ProcID='" + txtId.Text + "'";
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
