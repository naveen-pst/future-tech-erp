using System;
using System.Collections.Generic;

using System.Text;

namespace eTrans.ClassDomain
{
    class clsVDcInvoice
    {
        public int CustomerId;
        public int DcInvId;
        public string InvNo;
        public DateTime InvDate;
        public string Cust;
        public string Consignee;
        public string PONo;
        public DateTime PODate;
        public DateTime DispatchDate;
        public string eSugam;
        public DateTime eSugamDate;
        public string ct3;
        public string Transport;
        public string Vehicleno;
        public string Transfrom;
        public string TransTo;
        public string PayTerm;
        public int PLA;
        public string InvRem;

        public decimal discPerc;
        public decimal discAmt;
        public decimal SGST;
        public decimal CGST;
        public decimal IGST;
        public decimal SGSTValues;
        public decimal CGSTValues;
        public decimal IGSTValues;
        public decimal PFPerc;
        public decimal PFAmt;
        public decimal Excise;
        public decimal CessED;
        public decimal HighCessED;
        public decimal VATPerc;
        public decimal CSTPerc;
        public decimal ServTax;
        public decimal TDS;        
        public decimal TransChrgs;
        public decimal OtherChrgs;       
        public decimal Val;

        public decimal POBalQty;
        public decimal Qty;
        public decimal StkQty;
        public decimal Rate;
        public decimal Discount;
        //public const color CellColour;
        public bool Sent;
        public DateTime SentDate;

        public int CompanyId;
        public bool InvCancl;

        public Boolean FormH;
        public Boolean CST;
        public Boolean DcInv;
    }
}
