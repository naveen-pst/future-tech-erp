using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVInvoiceL
    {
        public int CustomerId;
        public int DcId;
        public string InvNo;
        public DateTime InvDate;
        public string Cust;
        public string DcNo;
        public string eSugam;
        public DateTime eSugamDate;
        public string PayTerm;
        public string InvRem;


        public decimal DiscPerc;
        public decimal DiscAmt;
        public decimal PFPerc;
        public decimal PFAmt;
        public decimal ServTax;
        public decimal CessOnServTax;
        public decimal HighCessOnServTax;
        public decimal VAT;
        public decimal KVATTaxableAmt;
        public decimal AnyOtherChrg;
        public decimal TotVal;

        public decimal Rate;
        public decimal Discount;
        public decimal Amount;
        public decimal AltQty;

        //public const color CellColour;

        public int CompanyId;
    }
}
