using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVStockIssue
    {
        public int Id;
        public string IssNo;
        public DateTime DOI;
        public string ToWhom;
        public string RemAny;

        public decimal StkQty;

        public int CompanyId;
        public int CreatedBy;
        public DateTime CreatedOn;
        public int ModifiedBy;
        public DateTime ModifiedOn;
        public int Category;
    }
}
