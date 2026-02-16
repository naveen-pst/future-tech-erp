using System;
using System.Collections.Generic;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVItem
    {
        public int ItemId;
        public string ItemCode;
        public string CompRefCode;
        public int Category;
        public string ItemName;
        public string ItemNameForAnnexure;
        public string NameCharacteristics ="";
        public string HSNCode;
        public decimal SGST;
        public decimal CGST;
        public decimal IGST;
       
        public string Unit;
        public string AltUnit;
        public decimal UnitRate;
        public decimal RMRate;
        public decimal OrderLevel;
        public decimal RMWeight;
     //   public string TariffNo;
        public string RackNo;
        public int ROL;
        public int CompanyId;
        public Int32 IndId;
        public bool IsBOM;
        public bool AutoGenCustSlno;
        public bool IsActive;
        public String DrawingNo;
        
        public string DrawingRevNo;
        public string PartRevNo;
        public string RevisionNotes;
        public string RevisionSheetNo;
        public string CADModelNo;
        public DateTime CADModelDate;
        public bool NoCompRefNo;
        public int RawMaterialId;
        public string RawMaterialShape;
        public double RawMaterialSize_L;
        public double RawMaterialSize_W;
        public double RawMaterialSize_T;
        public int PartTypeId;
        public String ComponentRef;
        public string PartNo;
        public decimal BasicCustomsDuty;
        public decimal Cess;
        public decimal LogisticFactor;
        public int PartShapeId;
        public string DrawingUnit;

        public double ConsSelfLife;
        public double UnitConvert;
        public double Density;
        public int MainItemId;
        public int EnquiryItemId;
        public string SpecialProcessIds;
        public decimal RmRate;
        public double RmWeight;
        public double ConsumableSelfLife;
        public string PurchaseUnit;
        public string ItemCode2;
        public int CustOrStandardPart;
        public int CustId;
        public bool OneOff;
        public bool OneTimeOrder;

        public string GaugeGo;
        public string GaugeNoGo;
        public double GaugeGoTolerance;
        public double GaugeNoGoTolerance;
        public double GaugeLength;
        public double GaugeAngleLength;
        public double GaugeSingelOrSplit;
        public double GoGaugeLength;
        public double NoGoGaugeLength;
        public double HandleDia;

        public double RMLength;
        public double RMWidth;
        public double RMThickness;

        public int CreatedBy;
        public DateTime CreatedOn;
        public int ModifiedBy;
        public DateTime ModifiedOn;
        public double Nesting;
        public double MBQ;
        public int FTCode;
        public double PartQtyFromRM;
        public int ProjectId;
        public int GrainCheckvalue;

        public string PLRevNo = "";
        public string DLRevNo = "";
        public string DModelRevNo = "";
        public string OEMRevNo ="";
        public int RawmaterialSpecId = 0;
        public int MainPartIdForIntermediatePart = 0;
        public double CustSlno = 0;

        public int CurrencyId;
        public double CurrencyRate;
        public string Operations;
        public string OPNos;

        public int Rm_Desc_For_AdvLisc;
        public int RMLeadTime = 0;
        public string RMDescription = "";
        public int RefMakeId;




    }
}
