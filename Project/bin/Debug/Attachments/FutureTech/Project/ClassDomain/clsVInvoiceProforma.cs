using System;
using System.Collections.Generic;

using System.Text;

namespace eTrans.ClassDomain
{
    class clsVInvoiceProforma
    {
        public int PInvId;
        public string InvNo;
        public DateTime InvDate;
        public string Quote;
        public DateTime QuoteDate;
        public DateTime ValidFrom;
        public DateTime ValidTo;
        public string CustomerId;
        public string Address;
        public string PayTerm;
        public string Remarks;
        public decimal Excise;
        public decimal CessED;
        public decimal HighCessED;
        public decimal TINPerc;
        public decimal CSTPerc;
        public decimal SGST;
        public decimal CGST;
        public decimal IGST;
        public decimal SGSTValue;
        public decimal CGSTValue;
        public decimal IGSTValue;
        public decimal TransChrgs;
        public decimal OtherChrgs;
        public decimal PFPerc;
        public decimal PFAmount;
        public decimal Val;
        public bool ReTrkRej;
        public bool InvCancl;
        public bool chkCST;
        public bool chkFormH;

        public string RefPOId;

        public bool Sent;
        public bool Conformed;
        public DateTime SentDate;
        public DateTime ConformedDate;
        public DateTime DeliveryDate;

        public int CompanyId;
        public int PoNo;
        


    }
}
