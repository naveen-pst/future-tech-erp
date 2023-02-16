using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVDCSubConIn
    {
        public int VendId;
        public int DcId;
        public string DCNo;
        public DateTime DCDate;
        public string RefDcNo;
        public DateTime RefDcDate;
        public string Supp;
        public string PONo;
        public DateTime PODate;
        public string Transport;
        public string Vehicleno;
        public string Transfrom;
        public string TransTo;
        public string Rem;
        public int TmpStoreAddId;


        public decimal POBalQty;
        public decimal DCBalQty;

        //public const color CellColour;

        public int CompanyId;
        public int CreatedBy;
        public DateTime CreatedOn;
        public int ModifiedBy;
        public DateTime ModifiedOn;
        public Boolean DCReturnRM;
        public Boolean DCSigned;
    }
}
