using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVPurchase
    {
        public int InvId;
        public string InvNo;
        public DateTime InvDate;
        public string PONo;
        public string DcNo;
        public DateTime PODate;
        public string eSugam;
        public DateTime eSugamDate;
        public int VendorId;
        public string Transport;
        public string VehicleNo;
        public string Remarks;
        public string PayTerm;
        public decimal Excise;
        public decimal ExciseAmt;
        public decimal CessED;
        public decimal CessEDAmt;
        public decimal HighCessED;
        public decimal HighCessEDAmt;
        public decimal TINPerc;
        public decimal TINAmt;
        public decimal SGST;
        public decimal CGST;
        public decimal IGST;
        public decimal SGSTValue;
        public decimal CGSTValue;
        public decimal IGSTValue;
        public decimal CSTPerc;
        public decimal CSTAmt;
        public decimal TransChrgs;
        public decimal OtherChrgs;
        public decimal PFPerc;
        public decimal PFAmt;
        public decimal Discount;
        public decimal DiscountAmt;
        public decimal FinalDiscPer;
        public decimal FinalDiscAmt;
        public decimal TotVal;
       // public bool ReTrkRej;
      //  public bool Cancl;
        public bool IsFormC;
        public bool InvCancl;
        public int CompanyId;
        public string AltVendorConsignee;
        public int CreatedBy;
        public int ModifiedBy;
        public DateTime CreatedOn;
        public DateTime ModifiedOn;

        public string Prefix;
        public int InvNoself;
        public DateTime InvSelfDate;
    }
}
