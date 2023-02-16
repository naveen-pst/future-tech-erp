using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

using eTrans.Modules;
using eTrans.ClassImpl;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsSalesEnquiryMachiningGridDetails
    {
        public void LoadComboDefaults(ComboBox cmbMachiningOP, ComboBox cmbMachineType)
        {
            try
            {

                //MySqlDataAdapter adapter = new MySqlDataAdapter();
                //DataTable table = new DataTable();
                //string tQuery = "";

                General.Load_Combo(cmbMachiningOP, "select OperationId,OperationCode from MachiningOP order by OperationCode");
                General.Load_Combo(cmbMachineType, "select MachId,MachineSerialNumber from Machine order by MachineSerialNumber");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool SaveMachiningDetails(clsVSalesEnquiryMachiningGridDetails objVGridDetails)
        {
            string tQuery = "";

            tQuery = "INSERT INTO EnquirySalesMachiningDetails (SlNo,EnquiryId,ItemId,MachiningOP,FixtureCost,ToolingCost,MachinigType,MachiningTypeCost,OPSetupMins,JobSetupMins,MachiningMins,MachiningCost,SetupCost,AddOnCost," +
                "AddOnCostComment,TotalCost,CuttingToolHrlyrate,MachineWearMarkup,AccurateHoles,AccurateHoleMin,ThreadHoles,ThreadedHoleMin,TotalMachiningMin,AssemblyId,NoOfFixtureHrs,FixtureRate,SpecialToolCost,SpecialToolCostComment) VALUES " +
                " (" + objVGridDetails.SlNo +"," + Variabl.gSalesEnquiryId + "," + Variabl.gSalesEnquiryItemId + ",'" + objVGridDetails.MachiningOP + "'," + objVGridDetails.FixtureCost + "," + objVGridDetails.ToolingCost + ",'" + objVGridDetails.MachineType +
                "'," + objVGridDetails.MachiningTypeCost + "," + objVGridDetails.OPSetupMin + "," + objVGridDetails.JobSetupMins + "," + objVGridDetails.MachiningMins + "," + objVGridDetails.MachiningCost + "," + objVGridDetails.SetupCost + "," + objVGridDetails.AddOnCost +
                ",'" + objVGridDetails.AddOnCostComment + "'," + objVGridDetails.TotalCost + "," + objVGridDetails.CuttingToolHrlyrate + "," + objVGridDetails.MachineWearMarkup + "," + objVGridDetails.AccurateHoles + "," + objVGridDetails.AccurateHoleMin +
                "," + objVGridDetails.ThreadHoles + "," + objVGridDetails.ThreadedHoleMin + "," + objVGridDetails.TotalMachiningMin + "," + Variabl.gSalesEnquiryAssyId + "," + objVGridDetails.NoOfFixtureHrs + "," + objVGridDetails.FixtureRate + "," + objVGridDetails.SpecialToolCost + ",'" + objVGridDetails.SpecialToolCostComment + "')";
            return (General.Execute_Query(tQuery));



        }
                                                                               
        //public bool UpdateMainTable(clsVSalesEnquiryMachiningGridDetails objVGridDetails)
        //{
        //    string tQuery = "";
            

        //    tQuery = "Update EnquirySalesSub Set  MachiningCost = MachiningCost + " + objVGridDetails.MachiningCost + ", FixtureCost= FixtureCost + " + objVGridDetails.FixtureCost +
        //        ", ToolingCost = ToolingCost + " + objVGridDetails.ToolingCost +",AdditionalCostFromMachining = AdditionalCostFromMachining + " + objVGridDetails.AddOnCost + 
        //        "  WHERE EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gSalesEnquiryItemId + "";


        //    return (General.Execute_Query(tQuery));
        //}

        public bool UpdateMachiningDetails(clsVSalesEnquiryMachiningGridDetails objVGridDetails)
        {
            string tQuery = "";

            tQuery = "Update EnquirySalesMachiningDetails Set EnquiryId =" + Variabl.gSalesEnquiryId + " ,ItemId =" + Variabl.gSalesEnquiryItemId + ",MachiningOP='" + objVGridDetails.MachiningOP +
                  "', FixtureCost= " + objVGridDetails.FixtureCost + ",ToolingCost =" + objVGridDetails.ToolingCost + ",MachinigType = '" + objVGridDetails.MachineType + "',MachiningTypeCost =" + objVGridDetails.MachiningTypeCost +
                  " ,OPSetupMins=" + objVGridDetails.OPSetupMin + ",JobSetupMins=" + objVGridDetails.JobSetupMins + ", MachiningMins = " + objVGridDetails.MachiningMins + ", MachiningCost = " + objVGridDetails.MachiningCost +
                  ",SetupCost = " + objVGridDetails.SetupCost + ",AddOnCost =" + objVGridDetails.AddOnCost + ",AddOnCostComment ='" + objVGridDetails.AddOnCostComment + "' ,TotalCost = " + objVGridDetails.TotalCost +
                  ",CuttingToolHrlyrate = " + objVGridDetails.CuttingToolHrlyrate + ",MachineWearMarkup = " + objVGridDetails.MachineWearMarkup + ",AccurateHoles = " + objVGridDetails.AccurateHoles + ",AccurateHoleMin = " + objVGridDetails.AccurateHoleMin +
                   ",ThreadHoles = " + objVGridDetails.ThreadHoles + ",ThreadedHoleMin = " + objVGridDetails.ThreadedHoleMin + ",TotalMachiningMin = " + objVGridDetails.TotalMachiningMin + ",AssemblyId = " + Variabl.gSalesEnquiryAssyId + 
                   ",SpecialToolCost = " + objVGridDetails.SpecialToolCost + ",SpecialToolCostComment = '" + objVGridDetails.SpecialToolCostComment + "'" +
                  " WHERE EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gSalesEnquiryItemId + " AND AssemblyId = " + Variabl.gSalesEnquiryAssyId;


            return (General.Execute_Query(tQuery));
        }

    }
}
