using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVReceipts
    {
        public int Id;
        public int PayId;
        public DateTime PayDate;
        public int ExpIncId;
        public bool rBank;
        public int BankId;
        public string ChNo;
        public DateTime CHDate;
        public int P_R_A_SRC_DST;
        public int ExpType;
        public string ToWhom;
        public int P_R_A;
        public string PayType;
        public decimal Amount;
        public string Rem;
        public int SlNo;
        public decimal AmtBal;
        public string TrackBill;
        public int P_R_A_Type;
        public int CHDateStatus;
        public int CompanyId;

        public bool IsExpense;
    }
}
