using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVProdFGReturn
    {
        public int Id;
        public int STNNo;
        public DateTime ReturnDate;
        public int RefStoreIssId; // Reference to original material issue
        public string RouteCardNo;
        public string WorkOrderNo;
        public int ReceivedBy; // Employee Id
        public string Remarks;
        public int CompanyId;
        public int CreatedBy;
        public DateTime CreatedOn;
    }
}
