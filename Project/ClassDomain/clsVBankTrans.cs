using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVBankTrans
    {
        public int TransId;
        public int BankId;
        public int DrawAmt;
        public int DeptAmt;
        public string CHNo;
        public string Descr;
        //public int Id;
        public DateTime DateT;
        public DateTime CHDate;
        public bool IsHiddenTrans;
        public int CompanyId;
        public string BankName;
    }
}
