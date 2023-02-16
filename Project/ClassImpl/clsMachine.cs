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
    class clsMachine
    {
        //public void LoadPartMasterDefaults(ComboBox cboCategory, ComboBox cbounit, ComboBox cboAltUnit, ComboBox cboTariffNo)
        //{
        //    try
        //    {
        //        MySqlDataAdapter adapter = new MySqlDataAdapter();
        //        DataTable table = new DataTable();
        //        string tQuery = "";

        //        tQuery = "select * from Category where IsActive=true order by CategoryName";
        //        adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //        table = new DataTable();
        //        adapter.Fill(table);

        //        cboCategory.DataSource = table;
        //        cboCategory.DisplayMember = "CategoryName";
        //        cboCategory.ValueMember = "CategoryCode";
        //        cboCategory.SelectedIndex = -1;

        //        tQuery = "select * from Measurement where IsActive=true order by MeasureName";
        //        adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //        table = new DataTable();
        //        adapter.Fill(table);

        //        cbounit.DataSource = table;
        //        cbounit.DisplayMember = "MeasureName";
        //        cbounit.ValueMember = "MeasureCode";
        //        cbounit.SelectedIndex = -1;

        //        tQuery = "select * from Measurement where IsActive=true order by MeasureName";
        //        adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //        table = new DataTable();
        //        adapter.Fill(table);

        //        cboAltUnit.DataSource = table;
        //        cboAltUnit.DisplayMember = "MeasureName";
        //        cboAltUnit.ValueMember = "MeasureCode";
        //        cboAltUnit.SelectedIndex = -1;

        //        tQuery = "Select distinct(Tariffsubhead) from Item where tariffsubhead <> '' and Hide=false order by tariffsubhead Asc";
        //        adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //        table = new DataTable();
        //        adapter.Fill(table);

        //        cboTariffNo.DataSource = table;
        //        cboTariffNo.DisplayMember = "tariffsubhead";
        //        cboTariffNo.ValueMember = "tariffsubhead";
        //        cboTariffNo.SelectedIndex = -1;

        //    }
        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }
        //}

        public bool SavePartMaster(clsVMachine objVMachine)
        {
            string tQuery = "";

            tQuery = "INSERT INTO machine (MachId,MachineSerialNumber,MakeAndModel,MachineType,MaximumXstroke,MaximumYstroke,MaximumZstroke,MachineMaximumRPM,SplindeTaper,MachineInstallationDate,MachineWarrantyExpiryDate,ControllerMake,ControllerSerailNumber,AddititonalSpecialOptions,ControllerWarrantyExpiryDate,ControllerAMCExpiryDate,MachineModel,MachineAccuracy,OtherDetails,Rate,CompanyId) VALUES " +
                " (" + objVMachine.MachineNameandId + ",'" + objVMachine.MachineSerialNumber + "','" + objVMachine.MakeAndModel  + "','" + objVMachine.MachineType + "','" + objVMachine.MaximumXstroke + "','" + objVMachine.MaximumYstroke + "','" + objVMachine.MaximumZstroke + "','" + objVMachine.MachineMaximumRPM + "','" + objVMachine.SplindeTaper + "','" + objVMachine.MachineInstallationDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVMachine.MachineWarrantyExpiryDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVMachine.ControllerMake + "','" + objVMachine.ControllerSerailNumber + "','" + objVMachine.AddititonalSpecialOptions + "','" + objVMachine.ControllerWarrantyExpiryDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVMachine.ControllerAMCExpiryDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVMachine.MacModel + "','" + objVMachine.MachineMaximumRPM + "','" + objVMachine.MachineOtherDetails + "'," + objVMachine.MachineRatePerHr + "," + Variabl.gCompanyId + " )";
            
            return (General.Execute_Query(tQuery));
        }

        public bool UpdatePartMaster(clsVMachine objVMachine)
        {
            string tQuery = "";
            tQuery = "UPDATE machine SET  MachId= " + objVMachine.MachineNameandId + ",MachineSerialNumber='" + objVMachine.MachineSerialNumber 
                + "',MakeAndModel='" + objVMachine.MakeAndModel + "',MachineCapacity='" + objVMachine.MachineCap + "', MachineType='" + objVMachine.MachineType + 
                "',MaximumXstroke='" + objVMachine.MaximumXstroke + "',MaximumYstroke='" + objVMachine.MaximumYstroke + "',MaximumZstroke='" + objVMachine.MaximumZstroke + 
                "',MachineMaximumRPM='" + objVMachine.MachineMaximumRPM + "',SplindeTaper='" + objVMachine.SplindeTaper + 
                "',MachineInstallationDate='" + objVMachine.MachineInstallationDate.ToString("yyyy/MM/dd hh:mm:ss") + 
                "',MachineWarrantyExpiryDate='" + objVMachine.MachineWarrantyExpiryDate.ToString("yyyy/MM/dd hh:mm:ss") + 
                "',ControllerMake='" + objVMachine.ControllerMake + "',ControllerSerailNumber='" + objVMachine.ControllerSerailNumber + 
                "',AddititonalSpecialOptions='" + objVMachine.AddititonalSpecialOptions + 
                "',ControllerWarrantyExpiryDate='" + objVMachine.ControllerWarrantyExpiryDate.ToString("yyyy/MM/dd hh:mm:ss") + 
                "',ControllerAMCExpiryDate='" + objVMachine.ControllerWarrantyExpiryDate.ToString("yyyy/MM/dd hh:mm:ss") + 
                "',MachineModel='" + objVMachine.MacModel + "',MachineAccuracy= '" + objVMachine.MachineMaximumRPM + 
                "', OtherDetails= '" + objVMachine.MachineOtherDetails + "',Rate=" + objVMachine.MachineRatePerHr + 
                ",CompanyId=" + Variabl.gCompanyId + " where MachId='" + objVMachine.MachineNameandId + "' ";
            return(General.Execute_Query(tQuery));
        }

        public bool DeletePartMaster(int tMacNameandId )
        {
            string tQuery = "";
            tQuery = "delete from machine where  MachId=" + tMacNameandId + "";           
            return(General.Execute_Query(tQuery));
        }

        public clsVMachine GetPartMasterDetails(int tMacNameandId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from machine where MachId = " + tMacNameandId + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVMachine objVMachine = new clsVMachine();
            objVMachine.MachineNameandId = Convert.ToInt32(table.Rows[0]["MachId"].ToString());
            objVMachine.MachineSerialNumber = table.Rows[0]["MachineSerialNumber"].ToString();
            objVMachine.MakeAndModel = table.Rows[0]["MakeAndModel"].ToString();
            objVMachine.MachineCap= table.Rows[0]["MachineCapacity"].ToString();
            objVMachine.MachineType= table.Rows[0]["MachineType"].ToString();
            objVMachine.MaximumXstroke= table.Rows[0]["MaximumXstroke"].ToString();
            objVMachine.MaximumYstroke= table.Rows[0]["MaximumYstroke"].ToString();
            objVMachine.MaximumZstroke= table.Rows[0]["MaximumZstroke"].ToString();
            objVMachine.MachineMaximumRPM= table.Rows[0]["MachineMaximumRPM"].ToString();
            objVMachine.SplindeTaper= table.Rows[0]["SplindeTaper"].ToString();
            if (table.Rows[0]["MachineInstallationDate"].ToString()!="")
                objVMachine.MachineInstallationDate=Convert.ToDateTime (table.Rows[0]["MachineInstallationDate"].ToString());
            if (table.Rows[0]["MachineWarrantyExpiryDate"].ToString() != "")
                objVMachine.MachineWarrantyExpiryDate=Convert.ToDateTime (table.Rows[0]["MachineWarrantyExpiryDate"].ToString());
            objVMachine.ControllerMake= table.Rows[0]["ControllerMake"].ToString();
            objVMachine.ControllerSerailNumber= table.Rows[0]["ControllerSerailNumber"].ToString();
            objVMachine.AddititonalSpecialOptions= table.Rows[0]["AddititonalSpecialOptions"].ToString();
            if (table.Rows[0]["ControllerWarrantyExpiryDate"].ToString() != "")
                objVMachine.ControllerWarrantyExpiryDate=Convert.ToDateTime (table.Rows[0]["ControllerWarrantyExpiryDate"].ToString());
            if (table.Rows[0]["ControllerAMCExpiryDate"].ToString() != "")
                objVMachine.ControllerAMCExpiryDate = Convert.ToDateTime(table.Rows[0]["ControllerAMCExpiryDate"].ToString());
            //objVMachine.MachineType = table.Rows[0]["MachineModel"].ToString();
            objVMachine.MachineMaximumRPM = table.Rows[0]["MachineAccuracy"].ToString();
            objVMachine.MachineRatePerHr = Convert.ToDouble(table.Rows[0]["Rate"]);
            objVMachine.MachineOtherDetails = table.Rows[0]["OtherDetails"].ToString();
            objVMachine.MacModel = table.Rows[0]["MachineModel"].ToString();
            return objVMachine;
        }

        public bool CountProductDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from Item where CompanyId = " + Variabl.gCompanyId + "";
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

        public bool GetMachineDetails(TextBox txtMacNameandId)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from  machine where MachId='" + txtMacNameandId.Text + "'";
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
