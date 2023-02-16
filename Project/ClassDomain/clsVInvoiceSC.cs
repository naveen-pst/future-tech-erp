using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVInvoiceSC
    {
        public int SuppId;
        public int DcId;
        public string InvNo;
        public DateTime InvDate;
        public string Cust;
        public string DcNo;
        public string PayTerm;
        public string InvRem;
        public decimal PFPerc;
        public decimal PFAmt;
        public decimal ServTax;
        public decimal SGST;
        public decimal CGST;
        public decimal IGST;
        public decimal SGSTValue;
        public decimal CGSTValue;
        public decimal IGSTValue;
        public decimal CessOnServTax;
        public decimal HighCessOnServTax;
        public decimal VAT;
        public decimal KVATTaxableAmt;
        public decimal OtherChrg;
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
    }
}
