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
    }
}
