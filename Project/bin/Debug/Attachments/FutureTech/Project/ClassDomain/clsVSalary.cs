using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVSalary
    {
        public int RowId;
        public int SalYear;
        public int SalMonth;
        public DateTime SalDate;
        public int StaffId;
        public string Dept;
        public double DaysPresent;
        public double WorkingDays;
        public double LeaveDays;
        public double OT;
        public double Basic;
        public double EarnedBasic;
        public double DA;
        public double EarnedDA;
        public Boolean IsOTunderBasic;
        public double OT_times_now;
        public double EarnedOT;
        public Boolean IsAttBonus;
        public double EarnedAttBonus;
        public Boolean IsHRAPerc;
        public double HRA;
        public double EarnedHRA;
        public Boolean IsConveyDayFix;
        public double Conveyance;
        public double EarnedConveyance;
        public double MedicalAllow;
        public double SplAllow;
        public double EarnedSplAllow;
        public double MiscEarning;
        public double OtherAllow;
        public double TotalEarnings;
        public Boolean IsPF;
        public double EarnedPF;
        public Boolean IsESI;
        public double EarnedESI;
        public double PT;
        public double TDS;
        public double Society;
        public double Insurance;
        public double SalAdvance;
        public double Fines;
        public double DamageLoss;
        public double OtherDed;
        public double LoanId;
        public double LoanAmtDed;
        public double LoanBalB4;
        public double TotalDed;
        public double NetPay;
        public double OldBal;
        public double paidAmt;
        public double AttBonus;
        public double LoanDedId;        
        public Boolean IsDAtoPF;
        public Boolean IsPT;
        public double EarnedMiscEarning;       

        public int CompanyId;
        public int CreatedBy;
        public DateTime CreatedOn;
        public int ModifiedBy;
        public DateTime ModifiedOn;
    }
}
