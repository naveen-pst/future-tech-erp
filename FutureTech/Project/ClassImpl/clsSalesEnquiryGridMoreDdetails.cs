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
    class clsSalesEnquiryGridMoreDdetails
    {

        public void LoadComboDefaults(ComboBox cmbGrainDirection, ComboBox cmbRMType,ComboBox cmbCurrency)
        {
            try
            {
                General.Load_Combo(cmbGrainDirection, "select Id,GrainDirection from GrainDirection order by GrainDirection");
                General.Load_Combo(cmbRMType, "select Id,RM_Type from RM_Type order by RM_Type");
                General.Load_ComboBox_DispNValue("select * from CurrencyType order by CurrencyName", cmbCurrency, "CurrencyName", "CurrencyId");


            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }



        public bool UpdatePartMaster(clsVSalesEnquiryGridMoreDdetails objGridDetails)
        {
            string tQuery = "";

            tQuery = "Update EnquirySalesSub Set RMSizeToBeProcured_L=" + objGridDetails.RMSizeToBeProcured_L + ", RMSizeToBeProcured_W = " + objGridDetails.RMSizeToBeProcured_W + 
                ",RMSizeToBeProcured_T = " + objGridDetails.RMSizeToBeProcured_T + ",NestingX=" + objGridDetails.NestingX + ",NestingY = " + objGridDetails.NestingY + 
                ",GrainDirection='" + objGridDetails.GrainDirection + "',RMType='" + objGridDetails.RMType + "',MachiningAllOnRM_L =" + objGridDetails.MachiningAllOnRM_L + 
                ",MachiningAllOnRM_W=" + objGridDetails.MachiningAllOnRM_W + ",MachiningAllOnRM_T=" + objGridDetails.MachiningAllOnRM_T + ",MinimumRequiredRM_L=" + objGridDetails.MinimumRequiredRM_L + 
                ",MinimumRequiredRM_W=" + objGridDetails.MinimumRequiredRM_W + ",MinimumRequiredRM_T=" + objGridDetails.MinimumRequiredRM_T + ",NRC=" + objGridDetails.NRC +
                ",RMCost=" + objGridDetails.RMCost + ",MachiningCost=" + objGridDetails.MachiningCost + ",SpecialProcessCost=" + objGridDetails.SpecialProcessCost + 
                ",FixtureCost=" + objGridDetails.FixtureCost + ",FinishingBenchCost=" + objGridDetails.FininshingBenchCost + ",InspectionCost=" + objGridDetails.InspectionCost + 
                ",CMMCost=" + objGridDetails.CMMCost + ",ToolingCost=" + objGridDetails.ToolingCost + ",AdditionalCost=" + objGridDetails.AdditionalCost +
                ",PL_DrawingNotes='" + objGridDetails.PL_DrawingNotes + "',SpecialProcessDetails='" + objGridDetails.SpecialProcessDetails + "',StandardRef='" + objGridDetails.StandardRef +
                "',AddnlEquipmentRequirement='" + objGridDetails.AddnlEquipmentRequirement + "',SeperateNRC=" + objGridDetails.SeperateNRC + ",PLExistence=" + objGridDetails.PLExistence +
                ", PartEnvelope_L=" + objGridDetails.PartEnvelope_L + ",PartEnvelope_W=" + objGridDetails.PartEnvelope_W + ",PartEnvelope_T=" + objGridDetails.PartEnvelope_T +
                ",Weight=" + objGridDetails.Weight + ",IsAdvance=" + objGridDetails.IsAdvance + ",IsWithDuty=" + objGridDetails.IsWithDuty + ",IsLocal=" + objGridDetails.IsLocal + ",FinanceCost=" + objGridDetails.FinanceCost + 
                ",RMHoldingPeriod=" + objGridDetails.RMHoldingPeriod + ",TotalFinanceCost=" + objGridDetails.TotalfinanceCost + ",IndicativeRMCost=" + objGridDetails.IndicativeCost + ",RMBlockCost=" + objGridDetails.RMBlockCost +
                ",RMPieceCost=" + objGridDetails.RMPieceCost + ",RMPrice=" + objGridDetails.RMPrice + ",IsSeperateNRC=" + objGridDetails.IsSeperateNRC + ",IsAmortisedNRC=" + objGridDetails.IsAmortisedNRC +
                ",NRCRMCost=" + objGridDetails.NRCRMCost + ",NRCFixtureDesignCost=" + objGridDetails.NRCFixtureDesignCost + ",NRCSpecialTools=" + objGridDetails.NRCSpecialTools + ",NRCCMMCost=" + objGridDetails.NRCCMMCost +
                ",NRCFixtureMachinCost=" + objGridDetails.NRCFixtureMachinCost + ",NRCProgingCost=" + objGridDetails.NRCProgingCost + ",Gauges=" + objGridDetails.NRCGuages + ",AmortisationYears=" + objGridDetails.AmortisationYears +
                ",QtyFromBlock = '" + objGridDetails.QtyFromBlock + "',CMMApplicableOrNot=" + objGridDetails.CMMApplicableOrNot + ",CMMRate=" + objGridDetails.CMMRate + ",CMMTime=" + objGridDetails.CMMTime + 
                ",CMMPartSetUpTime=" + objGridDetails.CMMPartSetUpTime + ",CMMInspectionTime=" + objGridDetails.CMMInspectionTime + ", RMCurrencyId = " + objGridDetails.RMCurrencyId + ", TransPortCost = " + objGridDetails.TransportCost + 
                ", DeburrCost = " + objGridDetails.DeburrCost + ", RMCurrencyExchangeVal = " + objGridDetails.RMCurrencyExchangeVal  + ", ConsiderBlockRMCost = " + objGridDetails.ConsiderBlockCost +
                ", FixtureCostPerKG = " + objGridDetails.FixtureCostPerKG + ", NoOfFixtures = " + objGridDetails.NoOfFixtures +
                ", FixtureCostPerHr = " + objGridDetails.FixtureCostPerHr + ", NoOfFixtureHrs = " + objGridDetails.NoOfFixtureHrs +
                ", MachiningNDesigningCostPerHr = " + objGridDetails.MachiningNDesigningCostPerHr + ", NoOfMachiningNDesigningHrs = " + objGridDetails.NoOfMachiningNDesigningHrs +
                ", CAMProgCostPerHr = " + objGridDetails.CAMProgCostPerHr + ", NoOfCAMProgHrs = " + objGridDetails.NoOfCAMProgHrs +
                ", CAMDevpCostPerHr = " + objGridDetails.CAMDevpCostPerHr + ", NoOfCAMDevpHrs = " + objGridDetails.NoOfCAMDevpHrs +
                ", VisualInspectionCostPerHr = " + objGridDetails.VisualInspectionCostPerHr + ", NoOfVisualIspectionHrs = " + objGridDetails.NoOfVisualIspectionHrs +
                ", InspectionCostPerHr = " + objGridDetails.InspectionCostPerHr + ", NoOfInspectionHrs = " + objGridDetails.NoOfInspectionHrs +
                ", PolishNDeburrCostPerHr = " + objGridDetails.PolishNDeburrCostPerHr + ", NoOfPolishNDeburrHrs = " + objGridDetails.NoOfPolishNDeburrHrs +
                ", AssemblyCostPerHr = " + objGridDetails.AssemblyCostPerHr + ", NoOfAssemblyHrs = " + objGridDetails.NoOfAssemblyHrs + ", NoOfPepoleForAssy = " + objGridDetails.NoOfPepoleForAssy +
                ", AssemblyCost = " + objGridDetails.AssemblyCost + ", FAIMachiningCost = " + objGridDetails.FAIMachiningCost +
                ", PackageCostPerBox = " + objGridDetails.PackageCostPerBox + ", NoOfPackageBoxes = " + objGridDetails.NoOfPackageBoxes +
                ", QtyPerPackageBox = " + objGridDetails.QtyPerPackageBox + ", PackageCost = " + objGridDetails.PackageCost +
                ", RMBasicRate = " + objGridDetails.RMBasicRate + ", RMLogisticFactor = " + objGridDetails.RMLogisticFactor +
                ", RMInsurance = " + objGridDetails.RMInsurance + ", RMBasicCustomDuty = " + objGridDetails.RMBasicCustomDuty +
                ", RMSGST = " + objGridDetails.RMSGST + ", RMCGST = " + objGridDetails.RMCGST + ", RMIGST = " + objGridDetails.RMIGST +
                ", RMCostWithDuty = " + objGridDetails.RMCostWithDuty + ", FAIMcIteration = " + objGridDetails.FAIMcIteration +
                ", FixtureRMWtAddnlPer = " + objGridDetails.FixtureRMWtAddnlPer + ", FixtureRMWtThickness = '" + objGridDetails.FixtureRMwtThickness + "'" +
                ", TransportPartNetWt = " + objGridDetails.TransportNetWt + ", TransportDespQty = " + objGridDetails.TransportDespQty + ", TransportRate = " + objGridDetails.TransportRate +
                ", TransportTypeId = " + objGridDetails.TransportTypeId +
                "  Where ItemId=" + Variabl.gSalesEnquiryItemId + " and EnquiryId = " + Variabl.gSalesEnquiryId + " and AssemblyId=" + Variabl.gSalesEnquiryAssyId;

            return (General.Execute_Query(tQuery));
        }

    }
}
