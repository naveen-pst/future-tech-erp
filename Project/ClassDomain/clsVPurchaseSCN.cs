using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVPurchaseSCN
    {
        public int SCNPurchaseId;
        public int GRNNo;
        public DateTime GRNDate;
        public string Vendor;
        public string DCNo;
        
        //public string RFQMode;
        public DateTime DCDate;
        public int StoreCreditNo;
        public DateTime StoreCreditDate;
        public string Remarks;
        public int IssueFromStore;
        public int AddToStore;
        public int EmpId;
       

        public int NoOfItems;
        public int CompanyId;
        public int CreatedBy;
        public int ModifiedBy;
        public DateTime CreatedOn;
        public DateTime ModifiedOn;
        public string PurchSCNNo;
        public string Prefix;
        public bool TrackRej_Rew;
    }
}
