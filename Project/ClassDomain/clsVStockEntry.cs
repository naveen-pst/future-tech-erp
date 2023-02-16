using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVStockEntry
    {
        public string PartNo;       
        public string Category;
        public string Description;
        public string MaxQty;
        public double MonthlyReqd;
        public double MinStock;
        public string Unit;
        public string FYEAR;

        public double TotalStockQty;
        public double StockEntry;
        public double StockQty;      
    }
}
