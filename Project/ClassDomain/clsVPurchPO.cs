using System;
using System.Collections.Generic;

using System.Text;

namespace eTrans.ClassDomain
{
    class clsVPurchPO
    {
        public int VendorId;
        public string Address;
        public bool OpenPO;
        public bool RegularPO;
        public bool SchedulePO;
        public bool ImportPO;
        public int POId;
        public string Prefix;
        public string PONo;
        public int RevisionNo;
        public DateTime PODate;
       
      
        //public DateTime ValidFrom;
        //public DateTime ValidTo;
        public string RefQuoteNo;
        public DateTime RefQuoteDate;
        public decimal SGST;
        public decimal CGST;
        public decimal IGST;
        public decimal SGSTValue;
        public decimal CGSTValue;
        public decimal IGSTValue;
      
      
        public string Remarks;
        public string KindAttn;
        public string Terms;
        public int CurrencyType;
       
        public decimal Val;
        //public bool ReTrkRej;
        //public bool TestCert;
        //public bool Cancl;
        public int CompanyId;
        public int CreatedBy;
        public DateTime CreatedOn;
        public int ModifiedBy;
        public DateTime ModifiedOn;
        public int IndentId;
        public int QuoteId;
        public double PaymentTerms;
        public string DeliveryTerms;
        public string PriceTerms;
        public int Days;
        public bool Cancl { get; set; }
        public int ReviewedBy;
        public int ApprovedBy;
        public int RefIndentId;
        public int TermsId;
        public double PackingCharges;
        public double TransportCharges;
        public DateTime DeliveryDate;
        public string Note;
        public double MultiRMLength;
        public double MultiRMWidth;
        public double MultiRMThickness;
        public int MultiPartFormId;
        public double MultiRMWeigth;
        public bool MultiForPartNoQty;
        public int MultiRMQty;
        public int VendorTypeId;

    }
}
