using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVQuotation
    {
        public int QuotationId;
        public string QuotationNo;
        public DateTime QuotationDate;
        public int EnqNo;
        //public DateTime EnqDate;
        public string CustomerId;
        public string Address;
        public string KindAttn;
        public decimal TotalAmount;
        public string Remarks;
        public bool Type;
        public string TermsConditions;

        public int CompanyId;
        public string FinancialYear;
        public int IndId;
        public int CurrencyId;
        public int CreatedBy;
        public int ModifiedBy;
        public DateTime CreatedOn;
        public DateTime ModifiedOn;
    }
}
