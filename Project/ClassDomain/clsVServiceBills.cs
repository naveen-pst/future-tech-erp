using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVServiceBills
    {
        public int CustomerId;
        public int ServiceId;
        public string InvNo;
        public string InvNoIn;
        public DateTime InvDate;
        public string CustAddr;
        public string PoNo;
        public DateTime PoDate;
        public string DcNo;
        public DateTime DcDate;
        public string Transport;
        public string VehicleNo;
        public string CSTno;
        public string TINno;
        public string PayTerm;
        public string InvRem;
        public bool OutBill;
        public bool InBill;

        public decimal DiscPerc;
        public decimal DiscAmt;
        public decimal PFPerc;
        public decimal PFAmt;
        public decimal ServTax;
        public decimal CessOnServTax;
        public decimal HighCessOnServTax;
        public decimal KVAT;
        public decimal KVATTaxableAmt;
        public decimal AnyOtherChrg;
        public decimal TotVal;

        public decimal Rate;
        public decimal Discount;
        public decimal Amount;
        public decimal AltQty;

        //public const color CellColour;

        public int CompanyId;
        public int CreatedBy;
        public DateTime CreatedOn;
        public int ModifiedBy;
        public DateTime ModifiedOn;
        public int ReviewedBy;
        public int ApprovedBy;
    }
}
