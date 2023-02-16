using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVSalesEnquiryMachiningGridDetails
    {
        public int SlNo;
        public string MachiningOP;
        public double FixtureCost;
        public double ToolingCost;
        public double MachiningCost;
        public double AddOnCost;
        public double MachiningTypeCost;
        public double SetupCost;
        public double TotalCost;
        public string MachineType;

        public double OPSetupMin;
        public double JobSetupMins;
        public double MachiningMins;
        public string AddOnCostComment;

        public double CuttingToolHrlyrate;
        public double MachineWearMarkup;
        //public double NoOfHoles;
        //public double TimeInMin;

        public double AccurateHoles;
        public double AccurateHoleMin;
        public double ThreadHoles;
        public double ThreadedHoleMin;
        public double TotalMachiningMin;
        public double NoOfFixtureHrs;
        public double FixtureRate;
        public double SpecialToolCost;
        public string SpecialToolCostComment;
        //public double TimeInMin;


    }
}
