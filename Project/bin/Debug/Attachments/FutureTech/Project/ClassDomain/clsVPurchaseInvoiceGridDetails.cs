using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVPurchaseInvoiceGridDetails
    {
        public int SlNo;
        public int PartNo;
        public String MatSpecification;
        public int Qty;
        public int UOM;
        public DateTime DueDate;
        public double UnitPrice;
        public Double SGST;
        public Double CGST;
        public Double IGST;
        public Double Amount;
        public int QtyToRecieve;
        public int POId;
    }
}
