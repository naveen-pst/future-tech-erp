using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVSalesEnquiryGridMoreDdetails
    {

        public double RMSizeToBeProcured_L;
        public double RMSizeToBeProcured_W;
        public double RMSizeToBeProcured_T;
        public double NestingX;
        public double NestingY;
        public string GrainDirection;
        public string RMType;

        public double PartEnvelope_L;
        public double PartEnvelope_T;
        public double PartEnvelope_W;

        public double MachiningAllOnRM_L;
        public double MachiningAllOnRM_W;
        public double MachiningAllOnRM_T;

        public double MinimumRequiredRM_L;
        public double MinimumRequiredRM_W;
        public double MinimumRequiredRM_T;

        public bool SeperateNRC;
        public bool PLExistence;
        public double NRC;
        public double RMCost;
        public double MachiningCost;
        public double SpecialProcessCost;
        public double FixtureCost;
        public double FininshingBenchCost;
        public double CMMCost;
        public double InspectionCost;
        public double ToolingCost;
        public double AdditionalCost;
        public double TransportCost;
        public double DeburrCost;

        public string PL_DrawingNotes;
        public string SpecialProcessDetails;
        public string StandardRef;
        public string AddnlEquipmentRequirement;

        public double FirstYearForecast;
        public double SecondYearForeCast;
        public double ThirdYearForeCast;
        public double Weight;


        public bool IsAdvance;
        public bool IsWithDuty;
        public bool IsLocal;
        public double FinanceCost;
        public double RMHoldingPeriod; 
        public double TotalfinanceCost;
        public double IndicativeCost;
        public double RMBlockCost; 
        public double RMPieceCost;
        public double RMPrice;

        public bool IsSeperateNRC;
        public bool IsAmortisedNRC;
        public double NRCRMCost;
        public double NRCFixtureDesignCost; 
        public double NRCCMMCost;
        public double NRCFixtureMachinCost;
        public double NRCProgingCost; 
        public double NRCGuages;
        public double AmortisationYears;
        public double NRCSpecialTools;
        public string QtyFromBlock;

        public bool CMMApplicableOrNot;
        public double CMMRate;
        public double CMMTime;
        public double CMMPartSetUpTime;
        public double CMMInspectionTime;
        public int RMCurrencyId;
        public double RMCurrencyExchangeVal;
        public bool ConsiderBlockCost;
        public double FixtureCostPerKG;
        public double NoOfFixtures;
        public double FixtureCostPerHr;
        public double NoOfFixtureHrs;
        public double MachiningNDesigningCostPerHr;
        public double NoOfMachiningNDesigningHrs;
        public double CAMProgCostPerHr;
        public double NoOfCAMProgHrs;
        public double CAMDevpCostPerHr;
        public double NoOfCAMDevpHrs;
        public double VisualInspectionCostPerHr;
        public double NoOfVisualIspectionHrs;
        public double InspectionCostPerHr;
        public double NoOfInspectionHrs;
        public double PolishNDeburrCostPerHr;
        public double NoOfPolishNDeburrHrs;
        public double AssemblyCostPerHr;
        public double NoOfAssemblyHrs;
        public double NoOfPepoleForAssy;
        public double AssemblyCost;
        public double FAIMachiningCost;
        public double PackageCostPerBox;
        public double NoOfPackageBoxes;
        public double QtyPerPackageBox;
        public double PackageCost;
        public double RMBasicRate;
        public double RMLogisticFactor;
        public double RMInsurance;
        public double RMBasicCustomDuty;
        public double RMSGST;
        public double RMCGST;
        public double RMIGST;
        public double RMCostWithDuty; //used for Calculating AdvLicense Cost
        public int FAIMcIteration;
        public double FixtureRMWtAddnlPer;
        public string FixtureRMwtThickness;
        public double TransportNetWt;
        public double TransportDespQty;
        public double TransportRate;
        public int TransportTypeId;
      


    }
}
