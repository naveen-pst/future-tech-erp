using System;
using System.Collections.Generic;

using System.Text;

namespace eTrans.ClassDomain
{
    class clsVInvoice
    {
        public int CustomerId;
        public int DcInvId;
        public string InvNo;
        public DateTime InvDate;
        public string Cust;
        public string Consignee;
        public string DcNo;
        public string eSugam;
        public DateTime eSugamDate;
        public string ct3;
        public string PayTerm;
        public string TestCertificateNo;
        public int PLA;
        public string InvRem;        
       

        public decimal discPerc;
        public decimal discAmt;
        public decimal PFPerc;
        public decimal PFAmt;
        public decimal Excise;
        public decimal CessED;
        public decimal HighCessED;
        public decimal VATPerc;
        public decimal CSTPerc;
        public decimal SGST;
        public decimal CGST;
        public decimal IGST;
        public decimal SGSTValue;
        public decimal CGSTValue;
        public decimal IGSTValue;
        public decimal ServTax;
        public decimal TDS;
        public decimal TransChrgs;
        public decimal OtherChrgs;
        public decimal Val;

        public decimal Rate;
        public decimal Discount;
        public decimal Amount;
        //public const color CellColour;
        public Boolean InvCancl;

        public int CompanyId;


        public Boolean FormH;
        public Boolean CST;
        public Boolean DcInv;
    }
}
