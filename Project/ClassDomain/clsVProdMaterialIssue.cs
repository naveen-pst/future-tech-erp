using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVProdMaterialIssue
    {
        public int Id;
        public string IssueNo;
        public DateTime IssueDate;
        public string RouteCardNo;
        public string WorkOrderNo;
        public int IssueType; // 1=Auto-generated, 2=Manual override
        public int ExpectedFGItemId;
        public decimal ExpectedFGQty;
        public int IssuedTo; // Employee Id
        public string Remarks;
        public int CompanyId;
        public int CreatedBy;
        public DateTime CreatedOn;
        public int ModifiedBy;
        public DateTime ModifiedOn;

        // Feature 4: Reversal Validation (from FEASIBILITY_WEB_Process_in_DESKTOP_Architecture.md)
        public int IsReversed;         // 0=active, 1=reversed. Prevents duplicate reversals

        // Feature 6: Soft Delete with Audit Trail
        public int IsDeleted;          // 0=active, 1=deleted/reversed
        public string DeletedReason;   // Reason for deletion/reversal
        public int DeletedBy;          // User ID who deleted
        public DateTime DeletedOn;     // Timestamp of deletion
    }
}
