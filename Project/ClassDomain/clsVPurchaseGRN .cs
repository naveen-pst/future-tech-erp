using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVPurchaseGRN
    {
       
        public int PurchaseGRNNo;
        public DateTime dtpPurchaseGRNNo ;
        public string DCNo ;
        public DateTime dtpDCNo ;
        public string PONo ;
        public DateTime dtpPONo ;
        //public string RFQMode;
        public DateTime dateTransFrom;
        public DateTime dateTransTo;
        public string ModeOfTrans;
        public string VehicleNo;
        public string GRNType; 
        public string Remarks;
        public string PartNo;
        public string AdToStore;
        public int VendorId;
        public string FromPlace;
        public string ToPlace;
        public string GRNRemarks;
        public string InvId;
        public string GrnId;
        public string dtpInvDate;
        public int CompanyId;
        public int GPurchaseGRNNO;
        public int StoreId;
        public int VendorCode;
        public int PONO;
        public int INVID;
        public int DCNO;
        public int CreatedBy;
        public DateTime CreatedOn;
        public int ModifiedBy;
        public DateTime ModifiedOn;
        public int ForCustId;

        //***********************
        //Table ItemDivideDesc
        public int SLNO;
        public int ItemId;
        public double QtyDN;
        public double QtyReq;
        public string UOM;
        public string ItemCode;
        public string Prefix;
        public bool DirectInward;





        internal bool chk_for_modi_or_Del(string p, clsVPurchaseGRN objPurchaseGRN)
        {
            throw new NotImplementedException();
        }

        internal bool UpdatePurchase(clsVPurchaseGRN objPurchaseGRN, int NoOfItems)
        {
            throw new NotImplementedException();
        }

        internal void update_dele_with_purchPO(clsVPurchaseGRN objPurchaseGRN)
        {
            throw new NotImplementedException();
        }

        internal void delete_details_PurchId_from_DB(clsVPurchaseGRN objPurchaseGRN)
        {
            throw new NotImplementedException();
        }

       
    }
}

