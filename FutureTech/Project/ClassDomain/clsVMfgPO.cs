using System;
using System.Collections.Generic;

using System.Text;

namespace eTrans.ClassDomain
{
    class clsVMfgPO
    {
        public int POId;
        public string PONo;
        public DateTime PODate;
        
        
        public DateTime ValidFrom;
        public DateTime ValidTo;
        public string CustomerId;
        public string Address;
        public string PayTerm;
        public string Remarks;
        //public decimal Excise;
        //public decimal CessED;
        //public decimal HighCessED;
        //public decimal TINPerc;
        public decimal SGST;
        public decimal CGST;
        public decimal IGST;
        //public decimal SGSTValue;
        //public decimal CGSTValue;
        //public decimal IGSTValue;
        //public decimal CSTPerc;
        //public decimal TransChrgs;
        //public decimal OtherChrgs;
        //public decimal PFPerc;
        //public decimal PFAmount;
        public decimal Val;
        public bool ReTrkRej;
        public bool InvCancl;
        public int CompanyId;
        public int Currency;
        public string DueDays;
        public bool IsOpenPO;
        public bool IsSchedulePO;
        public int CreatedBy;
        public int ModifiedBy;
        public DateTime CreatedOn;
        public DateTime ModifiedOn;
        public int ApprovedBy1;
        public DateTime ApprovedOn1;
        public int ApprovedBy2;
        public DateTime ApprovedOn2;
        public int ApprovedBy3;
        public DateTime ApprovedOn3;
        public int ApprovedBy4;
        public DateTime ApprovedOn4;
        public int ApprovedBy5;
        public DateTime ApprovedOn5;
        public int ApprovedByMangMnt;
        public DateTime ApprovedOnMangMnt;
        public int ItemId;
        


    }
}
