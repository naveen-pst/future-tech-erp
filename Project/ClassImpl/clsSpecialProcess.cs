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
    class clsSpecialProcess
    {
        //public void LoadPartMasterDefaults(ComboBox cboConsumableUnits)
        //{
        //    try
        //    {
        //        MySqlDataAdapter adapter = new MySqlDataAdapter();
        //        DataTable table = new DataTable();
        //        string tQuery = "";

        //        tQuery = "select * from Measurement where order by MeasureName";
        //        adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //        table = new DataTable();
        //        adapter.Fill(table);
        //        cboConsumableUnits.DataSource = table;
        //        cboConsumableUnits.DisplayMember = "MeasureName";
        //        cboConsumableUnits.ValueMember = "MeasureCode";
        //        cboConsumableUnits.SelectedIndex = -1;

        //    }
        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }
        //}

        public bool SavePartMaster(clsVSpecialProcess objVSpecialProcess)
        {
            string tQuery = "";

            tQuery = "INSERT INTO SpecialProcess (SProcessid,ProcessName,ProcessSpecification,ProcessCost,CompanyId,MainProcessId,UOM,AltUOM,UnitConvert,FTCode," + 
                "Instructions1,Instructions2,DeptId,Standards,HSNCode,RCProcess) VALUES " +
                " (" + objVSpecialProcess.SProcessId + ",'" + objVSpecialProcess.ProcessShortName +
                "','" + objVSpecialProcess.ProcessSpecification + "'," + objVSpecialProcess.ProcessCost + ", " + Variabl.gCompanyId + "," + 
                objVSpecialProcess.MainProcessId + ",'" + objVSpecialProcess.UOM + "','" + objVSpecialProcess.AltUOM + "'," + objVSpecialProcess.UnitConvert + "," +
                objVSpecialProcess.FTCode + ",'" + objVSpecialProcess.Instruction1  + "','"  +  objVSpecialProcess.Instruction2 + "'," + objVSpecialProcess.DeptId + ",'" + 
                objVSpecialProcess.Standards  + "','" + objVSpecialProcess.HSNCode + "',"  + objVSpecialProcess.RCProcess + " )";

            return (General.Execute_Query(tQuery));
        }

        public bool UpdatePartMaster(clsVSpecialProcess objVSpecialProcess)
        {
            string tQuery = "";
            tQuery = "UPDATE SpecialProcess SET SProcessid = " + objVSpecialProcess.SProcessId + ",ProcessName='" + objVSpecialProcess.ProcessShortName +
                "',ProcessSpecification='" + objVSpecialProcess.ProcessSpecification + "',ProcessCost=" + objVSpecialProcess.ProcessCost  +
                ",MainProcessId=" + objVSpecialProcess.MainProcessId + ",UOM='" + objVSpecialProcess.UOM + "',AltUOM='" + objVSpecialProcess.AltUOM + "',UnitConvert=" + objVSpecialProcess.UnitConvert +
                " , CompanyId = " + Variabl.gCompanyId + " , FTCode = " + objVSpecialProcess.FTCode + " , Instructions1 = '" + objVSpecialProcess.Instruction1  + 
                "',Instructions2='" + objVSpecialProcess.Instruction2  + "',DeptId=" + objVSpecialProcess.DeptId + ",Standards='" + objVSpecialProcess.Standards + 
                "',HSNCode='" + objVSpecialProcess.HSNCode + "',RCProcess=" + objVSpecialProcess.RCProcess + " where SProcessid=" + objVSpecialProcess.SProcessId + " ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeletePartMaster(int tSProcessid )
        {
            string tQuery = "";
            tQuery = "delete from SpecialProcess where SProcessid=" + tSProcessid + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVSpecialProcess GetProcessDetails(string tSProcessid)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from SpecialProcess where SProcessid  = " + tSProcessid + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVSpecialProcess objVSpecialProcess = new clsVSpecialProcess();

            objVSpecialProcess.SProcessId = Convert.ToInt32(table.Rows[0]["SProcessid"].ToString());
            objVSpecialProcess.MainProcessId = Convert.ToInt32(table.Rows[0]["MainProcessId"].ToString());
            objVSpecialProcess.ProcessShortName = table.Rows[0]["ProcessName"].ToString();
            objVSpecialProcess.ProcessSpecification = table.Rows[0]["ProcessSpecification"].ToString();
            objVSpecialProcess.ProcessCost =Convert.ToDouble (table.Rows[0]["ProcessCost"].ToString());
            objVSpecialProcess.UOM = table.Rows[0]["UOM"].ToString();
            objVSpecialProcess.AltUOM = table.Rows[0]["AltUOM"].ToString();
            objVSpecialProcess.UnitConvert = Convert.ToDouble(table.Rows[0]["UnitConvert"].ToString());
            objVSpecialProcess.FTCode = Convert.ToInt32(table.Rows[0]["FTCode"].ToString());
            objVSpecialProcess.Instruction1 = table.Rows[0]["Instructions1"].ToString();
            objVSpecialProcess.Instruction2 = table.Rows[0]["Instructions2"].ToString();
            objVSpecialProcess.DeptId = Convert.ToInt32(table.Rows[0]["DeptId"].ToString());
            objVSpecialProcess.Standards= table.Rows[0]["Standards"].ToString();
            objVSpecialProcess.HSNCode = table.Rows[0]["HSNCode"].ToString();
            objVSpecialProcess.RCProcess= Convert.ToBoolean(table.Rows[0]["RCProcess"].ToString());


            return objVSpecialProcess;
        }

        public bool CountProductDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from SpecialProcess where CompanyId = " + Variabl.gCompanyId + "";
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

        public bool GetPartMasterDetails(TextBox txtProcessName,int DeptId)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from SpecialProcess where  ProcessName='" + txtProcessName.Text + "' and DeptId=" + DeptId;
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
