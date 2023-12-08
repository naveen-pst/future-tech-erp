using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVInwardInspection
    {
        public int Id;
        public string InsNo;
        public DateTime InsDate;
        public int DcType;
        
        public string DcNo;
        public DateTime DcDate;
        public double Qty;
        public int CustId;
        public int ItemId;
        public int InsBy;
        public string Remarks;
        public string Note;
        public double AcceptedQty;
        public double RejectedQty;
        public int SCNId;

        public int CompanyId;
        public int CreatedBy;
        public int ModifiedBy;
        public DateTime CreatedOn;
        public DateTime ModifiedOn;

        public int RangeFrom;
        public int RangeTo;
        public int InspectionType;
        public int AcceptQty;  //Accept qty irrespective of inspection
        public string BatchNo;
        public int RMShapeSlNo;
        public string CustWoRo;

        public double ReWorkQty; //New textbox created by darshan



    }
}
