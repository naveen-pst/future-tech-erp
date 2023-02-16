using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data;
using System.Data.OleDb;

using eTrans.Modules;
using eTrans.ClassImpl;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsSalary
    {
        public bool SaveSalary(clsVSalary objVSalary, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {

                tQuery = "INSERT INTO Salary (SalYear,SalMonth,SalDate,RowId,IsDAtoPF,EmpId,Dept,DaysPresent,WorkingDays,LeaveDays,OT,Basic,DA" +
                        ",IsOTunderBasic,OT_times_now,IsAttBonus,AttBonus,IsHRAperc,HRA,IsConveyDayFix,Conveyance,MedicalAllow,SplAllow,MiscEarning" +
                        ",otherAllow,TotalEarnings,IsPF,IsESI,IsPT,TDS,Society,Insurance,SalAdvance,Fines,DamageLoss,OtherDed" +
                        ",LoanAmtDed,LoanBalB4,TotalDed,NetPay,oldBal,PaidAmt,EarnedBasic,EarnedDA,EarnedHRA,EarnedConveyance,EarnedAttBonus,EarnedSplAllow,EarnedOT,EarnedMiscEarning,EarnedESI,EarnedPF,PT,CompanyId,CreatedBy,CreatedOn) VALUES " +
                        "(" + objVSalary.SalYear + "," + objVSalary.SalMonth + ",'" + objVSalary.SalDate.ToShortDateString() + "'," + objVSalary.RowId + "," + objVSalary.IsDAtoPF + "," + objVSalary.StaffId + ",'" + objVSalary.Dept + "'," + objVSalary.DaysPresent + "," + objVSalary.WorkingDays + "," + objVSalary.LeaveDays + "," + objVSalary.OT + "," + objVSalary.Basic + "," + objVSalary.DA + "" +
                        "," + objVSalary.IsOTunderBasic + "," + objVSalary.OT_times_now + "," + objVSalary.IsAttBonus + "," + objVSalary.AttBonus + "," + objVSalary.IsHRAPerc + "," + objVSalary.HRA + "," + objVSalary.IsConveyDayFix + "," + objVSalary.Conveyance + "," + objVSalary.MedicalAllow + "," + objVSalary.SplAllow + " ," + objVSalary.MiscEarning + " "+
                        "," + objVSalary.OtherAllow + "," + objVSalary.TotalEarnings + "," + objVSalary.IsPF + "," + objVSalary.IsESI + "," + objVSalary.IsPT + "," + objVSalary.TDS + "," + objVSalary.Society + "," + objVSalary.Insurance + "," + objVSalary.SalAdvance + "," + objVSalary.Fines + "," + objVSalary.DamageLoss + "," + objVSalary.OtherDed + "" +
                        "," + objVSalary.LoanAmtDed + "," + objVSalary.LoanBalB4 + "," + objVSalary.TotalDed + "," + objVSalary.NetPay + "," + objVSalary.OldBal + "," + objVSalary.paidAmt + "," + objVSalary.EarnedBasic + "," + objVSalary.EarnedDA + "," + objVSalary.EarnedHRA + "," + objVSalary.EarnedConveyance + "," + objVSalary.EarnedAttBonus + "," + objVSalary.EarnedSplAllow + "," + objVSalary.EarnedOT + "," + objVSalary.EarnedMiscEarning + "," + objVSalary.EarnedESI + "," + objVSalary.EarnedPF + "," + objVSalary.PT + "," + objVSalary.CompanyId + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "')";
            }
            else
            {
                tQuery = "UPDATE Salary set SalYear=" + objVSalary.SalYear + ",SalMonth=" + objVSalary.SalMonth + ",SalDate='" + objVSalary.SalDate.ToShortDateString() + "',RowId=" + objVSalary.RowId + ",IsDAtoPF=" + objVSalary.IsDAtoPF + ",EmpId=" + objVSalary.StaffId + ",Dept='" + objVSalary.Dept + "',DaysPresent=" + objVSalary.DaysPresent + ",WorkingDays=" + objVSalary.WorkingDays + ",LeaveDays=" + objVSalary.LeaveDays + ",OT=" + objVSalary.OT + ",Basic=" + objVSalary.Basic + ",DA=" + objVSalary.DA + " " +
                        ",IsOTunderBasic=" + objVSalary.IsOTunderBasic + ",OT_times_now=" + objVSalary.OT_times_now + ",IsAttBonus=" + objVSalary.IsAttBonus + ",AttBonus=" + objVSalary.AttBonus + ",IsHRAperc=" + objVSalary.IsHRAPerc + ",HRA=" + objVSalary.HRA + ",IsConveyDayFix=" + objVSalary.IsConveyDayFix + ",Conveyance=" + objVSalary.Conveyance + ",MedicalAllow=" + objVSalary.MedicalAllow + ",SplAllow=" + objVSalary.SplAllow + ",MiscEarning=" + objVSalary.MiscEarning + "" +
                        ",otherAllow=" + objVSalary.OtherAllow + ",TotalEarnings=" + objVSalary.TotalEarnings + ",IsPF=" + objVSalary.IsPF + ",IsESI=" + objVSalary.IsESI + ",IsPT=" + objVSalary.IsPT + ",TDS=" + objVSalary.TDS + ",Society=" + objVSalary.Society + ",Insurance=" + objVSalary.Insurance + ",SalAdvance=" + objVSalary.SalAdvance + ",Fines=" + objVSalary.Fines + ",DamageLoss=" + objVSalary.DamageLoss + ",OtherDed=" + objVSalary.OtherDed + "" +
                        ",LoanAmtDed=" + objVSalary.LoanAmtDed + ",LoanBalB4=" + objVSalary.LoanBalB4 + ",TotalDed=" + objVSalary.TotalDed + ",NetPay=" + objVSalary.NetPay + ",oldBal=" + objVSalary.OldBal + ",PaidAmt=" + objVSalary.paidAmt + ",EarnedBasic=" + objVSalary.EarnedBasic + ",EarnedDA=" + objVSalary.EarnedDA + ",EarnedHRA=" + objVSalary.EarnedHRA + ",EarnedConveyance=" + objVSalary.EarnedConveyance + ",EarnedAttBonus=" + objVSalary.EarnedAttBonus + ",EarnedSplAllow=" + objVSalary.EarnedSplAllow + ",EarnedOT=" + objVSalary.EarnedOT +
                        ",EarnedMiscEarning=" + objVSalary.EarnedMiscEarning + ",EarnedESI=" + objVSalary.EarnedESI + ",EarnedPF=" + objVSalary.EarnedPF + ",[PT]=" + objVSalary.PT + ",[CompanyId]=" + objVSalary.CompanyId + ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn='" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' where salYear = " + objVSalary.SalYear + " And salMonth = " + objVSalary.SalMonth + " And EmpId = " + objVSalary.StaffId + "";
            }
            return (General.Execute_Query(tQuery));
        }
    }
}
