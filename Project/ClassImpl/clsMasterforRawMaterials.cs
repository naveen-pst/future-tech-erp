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
    class clsMasterforRawMaterials
    {

        public bool SaveProcess(clsVMasterForRawMaterials objVMasterforRawMaterials)
        {
            string tQuery = "";

            tQuery = "INSERT INTO rawmaterialspec (MaterialName,Description,Specification) VALUES " +
                " ('" + objVMasterforRawMaterials.MaterialName + "','" + objVMasterforRawMaterials.description + "','" + objVMasterforRawMaterials.Specification + "')";

          
                return (General.Execute_Query(tQuery));
            
        }

        public bool UpdateProcess(clsVMasterForRawMaterials objVMasterforRawMaterials)
        {
            string tQuery = "";
            tQuery = "UPDATE rawmaterialspec SET ID = " + objVMasterforRawMaterials.MaterialId + ",MaterialName='" + objVMasterforRawMaterials.MaterialName +
                "',Description = '" + objVMasterforRawMaterials.description + "',Specification='" + objVMasterforRawMaterials.Specification + "' Where Id =" + objVMasterforRawMaterials.MaterialId +" ";

                return (General.Execute_Query(tQuery));
        }

        public bool DeleteProcessMaster(int tSProcessid )
        {
            string tQuery = "";
            tQuery = "delete from rawmaterialspec where ID=" + tSProcessid + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVMasterForRawMaterials GetMaterialMasterDetails(string tSProcessid)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from rawmaterialspec where ID  = " + tSProcessid + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVMasterForRawMaterials objVMasterforRawMaterials = new clsVMasterForRawMaterials();

            objVMasterforRawMaterials.MaterialId = Convert.ToInt32(table.Rows[0]["ID"].ToString());
            objVMasterforRawMaterials.MaterialName = table.Rows[0]["MaterialName"].ToString();
            objVMasterforRawMaterials.description = (table.Rows[0]["Description"]).ToString();
            objVMasterforRawMaterials.Specification = (table.Rows[0]["Specification"]).ToString();


            return objVMasterforRawMaterials;
        }

        public bool CountProcessDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from rawmaterialspec ";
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

            tQuery = "Select Count(*) as tCount  from rawmaterialspec where  ID='" + txtId.Text + "'";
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
