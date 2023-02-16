using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using Excel = Microsoft.Office.Interop.Excel;

//using Spire.Xls;

namespace eTrans.Forms
{
    public partial class FrmSalary : Form
    {
        string[] monnt = new string[12];
        bool new_flag;
        bool key_used;
        double curr_PF;
        double curr_ESI;

        int User_Value = 0;
        int Screen_Id = 0;

        double sub_tot_PLUS = 0;
        double sub_tot_MINUS = 0;
        int monn = 0;
        int yearr = 0;
        double esical_sal = 0;
        double prevLoanDed = 0; //in order to retain the old value of Loan deduction IF user wants to change the Loan deduction Amount i.e modification
        DataTable SalaryTable = new DataTable();

        public FrmSalary()
        {
            InitializeComponent();
        }

        private void FrmSalary_Load(object sender, EventArgs e)
        {
            DateTime dt = DateTime.Now;
            monnt[0] = "JANUARY";
            monnt[1] = "FEBRUARY";
            monnt[2] = "MARCH";
            monnt[3] = "APRIL";
            monnt[4] = "MAY";
            monnt[5] = "JUNE";
            monnt[6] = "JULY";
            monnt[7] = "AUGUST";
            monnt[8] = "SEPTEMBER";
            monnt[9] = "OCTOBER";
            monnt[10] = "NOVEMBER";
            monnt[11] = "DECEMBER";

            txtLoan.Enabled = false;
            new_flag = false;
            key_used = false;

            fill_msflex_hdgs();
            dtpSalDate.Value = DateTime.Now;
            curr_PF = General.Retrieve_Double("select PF from MiscMore");
            curr_ESI = General.Retrieve_Double("select esi from MiscMore");
            //Call clsobj.load_list(lstStaff, "select * from staff where StatusC=true Order by EmpId")

            updownYear.Value = dt.Year;   //Convert.ToDateTime(DateTime.Now).Year;
            txtSalYear.Text = dt.Year.ToString();  //updownYear.Value.ToString();
            updownMonth.Value = dt.Month; // Convert.ToDateTime(DateTime.Now).Month;
            txtSalMonth.Text = updownMonth.Value.ToString();
            lblMonth.Text = monnt[Convert.ToInt32(txtSalMonth.Text) - 1];
            Load_staff_list_for_selected_Month();

            rdbOTBasic.Checked = true;
            if (lstStaff.Items.Count > 0)
                lstStaff.SelectedIndex = 0; //this will click a staff name and hence the data is displayed
            else
                MessageBox.Show(Form.ActiveForm, "Without Employee List, You cannot work in this screen", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //btnAdd.Enabled = false;
            User_Value = General.Retrieve_Id("select mnuSalary from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmSalary'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            

        }

        private void Load_staff_list_for_selected_Month()
        {
            int No_Of_days = 0;
            DateTime D1 = Convert.ToDateTime("1/" + Convert.ToInt32(txtSalMonth.Text) + "/" + txtSalYear.Text);
            DateTime D2 = new DateTime();
            if (Convert.ToInt32(txtSalMonth.Text) != 12)
            {
                D2 = Convert.ToDateTime("1/" + (Convert.ToInt16(txtSalMonth.Text) + 1) + "/" + txtSalYear.Text);
            }

            if (Convert.ToInt32(txtSalMonth.Text) != 12)
                No_Of_days = Convert.ToInt16((D2 - D1).TotalDays);
            else
                No_Of_days = 31;
            General.Load_List(lstStaff, "select * from staff WHERE EmpId IN (SELECT EmpId FROM STAFF WHERE DOJ<='" + (No_Of_days + "/" + txtSalMonth.Text + "/" + txtSalYear.Text) + "' and DOL>='" + (No_Of_days + "/" + txtSalMonth.Text + "/" + txtSalYear.Text) + "' or DOL is null) order by EmpName"); //based on attendance register hardcopy 'order by staffid' is better rather than 'order by staffName'
        }


        private void fill_msflex_hdgs()
        {
            int i = 0;
            dGridDetails.Rows.Add(12);
            dGridDetails.Rows[0].Cells[0].Value = "Basic";
            dGridDetails.Rows[1].Cells[0].Value = "D.A";
            dGridDetails.Rows[2].Cells[0].Value = "H.R.A";
            dGridDetails.Rows[3].Cells[0].Value = "Conveyance";
            dGridDetails.Rows[4].Cells[0].Value = "Medical Allowance";
            dGridDetails.Rows[5].Cells[0].Value = "Attendance Bonus";
            dGridDetails.Rows[6].Cells[0].Value = "Special Allowance";
            dGridDetails.Rows[7].Cells[0].Value = "Over Time";
            dGridDetails.Rows[8].Cells[0].Value = "Miscellenary Earnings";
            dGridDetails.Rows[9].Cells[0].Value = "Others";
            dGridDetails.Rows[11].Cells[0].Value = "TOTAL EARNINGS";
            dGridDetails.Rows[0].Cells[2].Value = "E.S.I";
            dGridDetails.Rows[1].Cells[2].Value = "P.F";
            dGridDetails.Rows[2].Cells[2].Value = "P.T";
            dGridDetails.Rows[3].Cells[2].Value = "T.D.S";
            dGridDetails.Rows[4].Cells[2].Value = "Society";
            dGridDetails.Rows[5].Cells[2].Value = "Insurance";
            dGridDetails.Rows[6].Cells[2].Value = "Salary Advance";
            dGridDetails.Rows[7].Cells[2].Value = "Fines";
            dGridDetails.Rows[8].Cells[2].Value = "Damage/Loss";
            dGridDetails.Rows[9].Cells[2].Value = "Others";
            dGridDetails.Rows[10].Cells[2].Value = "Loan";
            dGridDetails.Rows[11].Cells[2].Value = "TOTAL DEDUCTIONS";
            for (i = 1; i < dGridDetails.Rows.Count; i++)
            {
                //CellColor(i, 2, 0xE0E0E0, 0x0L);
            }
        }

        private void updownMonth_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                txtSalMonth.Text = updownMonth.Value.ToString();
                //txtSalYear.Text = updownYear.Value.ToString();
                lblMonth.Text = monnt[Convert.ToInt32(txtSalMonth.Text) - 1];
                //lblMonth.Text = monnt[Convert.ToInt32(txtSalMonth.Text)];
                if (lstStaff.SelectedIndex != -1)
                {
                    create_rec_set_to_display_Rec("Select * from Salary where SalYear=" + txtSalYear.Text + " and SalMonth=" + txtSalMonth.Text + " and EmpId=" + lstStaff.SelectedValue);
                }
                else
                {
                    clear_values();
                }
                return;

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        private void updownYear_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                txtSalYear.Text = updownYear.Value.ToString();
                if (lstStaff.SelectedIndex != -1)
                {
                    create_rec_set_to_display_Rec("Select * from Salary where SalYear=" + txtSalYear.Text + " and SalMonth=" + txtSalMonth.Text + " and EmpId=" + lstStaff.SelectedValue);
                }
                else
                {
                    clear_values();
                }
                return;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void disp_bal_loan(Int32 StaffId)
        {
            lblLoanBal.Text = (General.Retrieve_Id("select sum(Balance) from StaffLoan where EmpId=" + StaffId)).ToString("0.00");
        }

        private void get_loan_details()
        {

            string strqry = null;
            string txtDate = null;

            disp_bal_loan(Convert.ToInt32(lstStaff.SelectedValue));

            //design: It is assumed that ONLY one loan can be pending or ONLY one loan can be issued at a time"
            txtDate = "1/" + Convert.ToInt32(txtSalMonth.Text) + "/" + Convert.ToInt32(txtSalYear.Text);
            txtLoan.ReadOnly = false;
            if (General.Chk_Rec_Exist("select * from StaffLoan where EmpId=" + lstStaff.SelectedValue + " and Balance>0") == true)
            {
                //IF LOAN EXISTS THEN DISPLAY AND SET CAPTION TO 'MODIFY' ALSO DISPLAY DETAILS IN MSFLEX
                strqry = "select sum(va1+va2) as val1 from ";
                strqry = strqry + " (select sum (amt/NoofMonRec) as va1, 0 as va2 From staffloan ";
                strqry = strqry + " Where EmpId =" + lstStaff.SelectedValue;
                strqry = strqry + " And cdate(DOI)< '" + Convert.ToDateTime(txtDate).ToString("MMMM dd, yyyy") + "' And balance > 0 And balance >= (Amt / NoofMonRec) ";

                strqry = strqry + " Union ";

                strqry = strqry + "select  0 as va1,sum (balance) as va2 From staffloan ";
                strqry = strqry + " WHERE EmpId=" + lstStaff.SelectedValue;
                strqry = strqry + " And cdate(DOI)< '" + Convert.ToDateTime(txtDate).ToString("MMMM dd, yyyy") + "' and  balance>0 and balance<(amt/NoofMonRec) )";

                DataTable Table = General.Get_DBRec_Details(strqry);
                if (Table.Rows.Count != 0)
                {
                    txtLoan.Text = Table.Rows[0]["val1"].ToString(); // clsobj.tmp_Rec.Fields(0) + "";
                }

                if (Convert.ToInt32(txtLoan.Text) == 0)
                {
                    txtLoan.ReadOnly = true;
                }
            }
            else //if no loan is available then lock the txtbox
            {
                txtLoan.ReadOnly = true;
            }
        }

        private double Holi_for_a_staff(string Lstr)
        {
            double tempHoli_for_a_staff = 0;
            //if Holiday is overrided by the enduser
            //i.e if he/she types P on the Holiday then it will be considered as holiday as well as Present
            //if we take the actual holidays marked in the month
            //So this function will help to trap the Holidays used by the staff by
            //seeing the legend 'H' available or not
            //this function will return the no. of the holidays which is marked as "H"
            int i = 0;
            tempHoli_for_a_staff = 0;
            if (Lstr.Length == 0)
            {
                tempHoli_for_a_staff = 0;
            }
            else
            {
                for (i = 1; i <= Lstr.Length; i++)
                {
                    if (Lstr.Substring(i - 1, 1) == "H")
                    {
                        tempHoli_for_a_staff = tempHoli_for_a_staff + 1;
                    }
                }
            }
            return tempHoli_for_a_staff;
        }


        private void get_calculated_days()
        {
            string tmp = "";
            if (lstStaff.SelectedIndex != -1)
            {
                DataTable Table = General.Get_DBRec_Details("Select * from Attendance where Year=" + txtSalYear.Text + " and Monthid=" + txtSalMonth.Text + " and EmpId=" + lstStaff.SelectedValue);
                if (Table.Rows.Count != 0)
                {
                    //for the salary calculation of actual working days 'NOT CONSIDERING HOLIDAYS
                    //txtDaysPresent.Text = clsobj.cal_days_Present(.Fields("LDetail"))
                    //for the salary calculation of actual working days AND WITH HOLIDAYS
                    double DaysPresent = General.cal_days_Present(Table.Rows[0]["LDetail"].ToString());
                    txtDaysPresent.Text = DaysPresent.ToString();
                    txtDaysPresent.Text = (Convert.ToDouble(txtDaysPresent.Text) + Convert.ToDouble(Holi_for_a_staff(Table.Rows[0]["LDetail"].ToString()))).ToString();
                    txtOT.Text = cal_OT_Hrs(Table.Rows[0]["OtDetail"].ToString()).ToString("0.00");
                    
                  
                    //for the salary calculation of actual working days 'NOT CONSIDERING HOLIDAYS
                    //txtWorkingDays.Text = clsobj.cal_Holidays(clsobj.Retrieve_Name("select Holidays from Holidays where Year=" & txtSalYear.Text & " and Monthid=" & txtSalMonth.Text))

                    //for the salary calculation of working days with Holidays
                    if (Convert.ToInt32(txtSalMonth.Text) != 12)
                    {
                        DateTime D1 = Convert.ToDateTime("1/" + Convert.ToInt32(txtSalMonth.Text) + "/" + Convert.ToInt32(txtSalYear.Text));
                        DateTime D2 = Convert.ToDateTime("1/" + (Convert.ToInt32(txtSalMonth.Text) + 1) + "/" + Convert.ToInt32(txtSalYear.Text));
                        txtWorkingDays.Text = Convert.ToInt16((D2 - D1).TotalDays).ToString();   //Simulate.DateDiff(Simulate.DateInterval.Day, ("1/" + Simulate.Val(txtSalMonth.Text) + "/" + Simulate.Val(txtSalYear.Text)).ToString("dd/mm/yyyy"), ("1/" + (Simulate.Val(txtSalMonth.Text) + 1) + "/" + Simulate.Val(txtSalYear.Text)).ToString("dd/mm/yyyy")).ToString();
                    }
                    else
                    {
                        txtWorkingDays.Text = 31.ToString(); //difference between december and january will be -332 days
                    }
                    txtLeaveDays.Text = General.cal_Leave_days(Table.Rows[0]["LDetail"].ToString()).ToString();
                }
                else
                {
                    txtWorkingDays.Text = "";
                    txtDaysPresent.Text = "";
                    txtOT.Text = "";
                    txtLeaveDays.Text = "";
                }
            }
        }

        private double cal_OT_Hrs(string OTstr)
        {
            double tempcal_OT_Hrs = 0;
            string tmpVal = null;
            string Mins = null;
            string Hours = null;
            double CorrectMins = 0;



            tempcal_OT_Hrs = 0;
            if (OTstr.Length == 0)
            {
                tempcal_OT_Hrs = 0;
            }
            else
            {
                for (var i = 0; i <= 40; i++) //ASSUME 40 DAYS IN ACCIDENTAL DATA
                {
                    char tmp = ',';

                    tmpVal = General.Str_Split_Using_Separator(OTstr, tmp, i);
                    Mins = General.Str_Split_Using_Separator(tmpVal, '.', 1);
                    if (Mins == string.Empty)
                    {
                        Mins = "0";
                    }
                    if (string.IsNullOrEmpty(tmpVal))
                    {
                        break;
                    }
                    else
                    {
                        tempcal_OT_Hrs = Convert.ToDouble(tempcal_OT_Hrs + Convert.ToDouble(Mins));
                    }
                }
                //tempcal_OT_Hrs = Convert.ToDouble((tempcal_OT_Hrs % 60).ToString("0.00"));

                Double Hrs = Convert.ToDouble(tempcal_OT_Hrs / 60);
                if (Hrs > 1)
                    Hrs = Convert.ToInt16(Hrs);
                else
                    Hrs = 0;

                CorrectMins = Convert.ToDouble(tempcal_OT_Hrs % 60) / 100;  //Str_Split_Using_Separator(tempcal_OT_Hrs.ToString(), '.', 1);

                tempcal_OT_Hrs = Convert.ToDouble(Hrs + CorrectMins);
                //if (CorrectMins != string.Empty)
                //{
                //    CorrectMins = (Convert.ToDouble(CorrectMins) * 60 / 10000).ToString("0.00");
                //    tempcal_OT_Hrs = Convert.ToDouble(Str_Split_Using_Separator(tempcal_OT_Hrs.ToString(), '.', 0)) + Convert.ToDouble(CorrectMins);
                //}
                //for (var i = 0; i <= 40; i++)
                for (var i = 0; i <= 40; i++) //ASSUME 40 DAYS IN ACCIDENTAL DATA
                {
                    char tmp = ',';

                    tmpVal = General.Str_Split_Using_Separator(OTstr, tmp, i);
                    Hours = General.Str_Split_Using_Separator(tmpVal, '.', 0);
                    if (string.IsNullOrEmpty(tmpVal))
                    {
                        break;
                    }
                    else
                    {




                        tempcal_OT_Hrs = Convert.ToDouble(tempcal_OT_Hrs + Convert.ToDouble(Hours));



                    }
                }
            }
            return tempcal_OT_Hrs;
        }

        private void get_advance_amt()
        {
            //this procedure will calculate the advance amount for the previous month only
            int get_mon = 0;
            int get_year = 0;
            if (lstStaff.SelectedIndex != -1)
            {
                if (Convert.ToInt32(txtSalMonth.Text) - 1 == 0)
                {
                    get_mon = 12;
                    get_year = Convert.ToInt32(Convert.ToInt32(txtSalYear.Text) - 1);
                }
                else
                {
                    get_mon = Convert.ToInt32(Convert.ToInt32(txtSalMonth.Text) - 1);
                    get_year = Convert.ToInt32(Convert.ToInt32(txtSalYear.Text));
                }
                //   NO PROVISION GIVEN IN THE SALARY SCREEN FOR SMALL ADVANCE BY THE EMPLOYEES
                txtSalAdvance.Text = General.Retrieve_Decimal("Select sum(Amt) from fundtrans where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " AND EXPINCID=" + Variabl.EXP_ID_SALADV + " and PartyName='" + lstStaff.Text.Replace("'", "''") + "'  and  month(date)=" + Convert.ToInt32(txtSalMonth.Text) + " and year(date)=" + Convert.ToInt32(txtSalYear.Text)).ToString();
            }
        }

        private void create_rec_set_to_display_Rec(string sqll)
        {
            int i = 0;
            monn = 0;
            yearr = 0;
            clear_values(); //to clear the text boxes
            get_loan_details(); //don't replace or move this line somewhere
            //follg line will be for existing record as well as new record since the columns are locked for ot,daysworked,dayspresent
            get_calculated_days(); //to display the OT hrs,daysPresent,WorkingDays,leaveDays

            get_advance_amt(); //to display the advance amount provided to the staff for the current month
            //    msflex.Rows = 1
            DataTable Table = General.Get_DBRec_Details(sqll);
            if (Table.Rows.Count == 0)
            {
                //try to get the previous month data for the same staffid ie, year,month-1,staffid
                if (Convert.ToInt32(txtSalMonth.Text) - 1 == 0)
                {
                    monn = 12;
                    yearr = Convert.ToInt32(txtSalYear.Text) - 1;
                }
                else
                {
                    monn = Convert.ToInt32(txtSalMonth.Text) - 1;
                    yearr = Convert.ToInt32(txtSalYear.Text);
                }
                fill_prev_month_data();
                txtOldBal.Text = General.Retrieve_Decimal("select payoldbal from Staff where EmpId=" + lstStaff.SelectedValue).ToString();
                cal_sal_values();
                btnSave.Text = "&Save";
            }
            else //if the data is available
            {
                //display the colHeadings
                fill_exstng_data(Table); //code to display the existing record
                btnSave.Text = "&Modify";
            }
            IS_allow_for_Modi(); //th check whether allowed for modification
        }

        private double CHANGE_TO_RNDpf_esi(double PF)
        {
            double tempCHANGE_TO_RNDpf_esi = 0;
            tempCHANGE_TO_RNDpf_esi = PF;
            if (PF != Convert.ToSingle(Math.Floor(PF))) //if decimal paise comes
            {
                tempCHANGE_TO_RNDpf_esi = Convert.ToSingle(Math.Floor(PF)) + 1;
            }
            return tempCHANGE_TO_RNDpf_esi;
        }

        private void calc_total_deductions()
        {
           
            int i = 0;
            double MaxESI = 0; //To fetch maximum slot to calculate ESI and PF
            double MaxPF = 0;
            sub_tot_MINUS = 0;
            MaxESI = General.Retrieve_Id("Select MaxESI from MiscMore");
            MaxPF = General.Retrieve_Id("Select MaxPF from MiscMore");
            double Basic = Convert.ToDouble(dGridDetails.Rows[0].Cells[1].Value);
            double DA = Convert.ToDouble(dGridDetails.Rows[1].Cells[1].Value);
            //===========deductions===========================================

            if (Convert.ToDouble(txtGross.Text) < MaxESI)
            {
                dGridDetails.Rows[0].Cells[3].Value = (chkESI.Checked != false) ? Convert.ToDouble(CHANGE_TO_RNDpf_esi((curr_ESI / 100) * (esical_sal)).ToString("0.00")) : 0; //ESI 'esi
            }
            else
            {
                dGridDetails.Rows[0].Cells[3].Value = 0;
            }


            //            If chkDA2PF.Value = vbChecked And Val(Val(.TextMatrix(1, 1)) + Val(.TextMatrix(2, 1))) < MaxPF Then
            if (chkDA2PF.Checked == true)
            {
                //                If chkDA2PF.Value = vbChecked Then
                if (Convert.ToDouble(Convert.ToDouble(dGridDetails.Rows[0].Cells[1].Value) + Convert.ToDouble(dGridDetails.Rows[1].Cells[1].Value)) > MaxPF)
                {
                    dGridDetails.Rows[1].Cells[3].Value = (chkPF.Checked != false) ? Convert.ToDouble((CHANGE_TO_RNDpf_esi((MaxPF) * (curr_PF / 100))).ToString("0.00")) : 0; //PF
                }
                else
                {

                    dGridDetails.Rows[1].Cells[3].Value = chkPF.Checked != false ? Convert.ToDouble(CHANGE_TO_RNDpf_esi(Convert.ToDouble((Basic + DA) * (curr_PF / 100)))) : 0; //PF
                }
                //                ElseIf chkDA2PF.Value = vbUnchecked And Val(Val(.TextMatrix(1, 1))) < MaxPF Then
            }
            else if (chkDA2PF.Checked == false)
            {
                if (Convert.ToDouble(dGridDetails.Rows[0].Cells[1].Value) > MaxPF)
                {
                    dGridDetails.Rows[1].Cells[3].Value = (chkPF.Checked != false) ? Convert.ToDouble((CHANGE_TO_RNDpf_esi((MaxPF) * (curr_PF / 100))).ToString("0.00")) : 0; //PF
                }
                else
                {
                    dGridDetails.Rows[1].Cells[3].Value = (chkPF.Checked != false) ? Convert.ToDouble((CHANGE_TO_RNDpf_esi(Convert.ToDouble(dGridDetails.Rows[0].Cells[1].Value) * (curr_PF / 100)))) : 0; //PF
                }
            }
            calc_PT(); //the following block will fill 3,3 in msflex i.e for PT
            dGridDetails.Rows[3].Cells[3].Value = Convert.ToDouble(txtTDS.Text == "" ? 0 : Convert.ToDouble(txtTDS.Text)).ToString("0.00");
            dGridDetails.Rows[4].Cells[3].Value = Convert.ToDouble(txtSociety.Text == "" ? 0 : Convert.ToDouble(txtSociety.Text)).ToString("0.00"); //SOCIETY
            dGridDetails.Rows[5].Cells[3].Value = Convert.ToDouble(txtInsurance.Text == "" ? 0 : Convert.ToDouble(txtInsurance.Text)).ToString("0.00"); //INSURANCE
            dGridDetails.Rows[6].Cells[3].Value = Convert.ToDouble(txtSalAdvance.Text == "" ? 0 : Convert.ToDouble(txtSalAdvance.Text)).ToString("0.00"); //Salary advance
            dGridDetails.Rows[7].Cells[3].Value = Convert.ToDouble(txtFines.Text == "" ? 0 : Convert.ToDouble(txtFines.Text)).ToString("0.00"); //Fines
            dGridDetails.Rows[8].Cells[3].Value = Convert.ToDouble(txtDamageLoss.Text == "" ? 0 : Convert.ToDouble(txtDamageLoss.Text)).ToString("0.00"); //DamageLoss
            dGridDetails.Rows[9].Cells[3].Value = Convert.ToDouble(txtOtherDed.Text == "" ? 0 : Convert.ToDouble(txtOtherDed.Text)).ToString("0.00"); //OTHER DEDUCTIONS
            dGridDetails.Rows[10].Cells[3].Value = Convert.ToDouble(txtLoan.Text == "" ? 0 : Convert.ToDouble(txtLoan.Text)).ToString("0.00"); //Loan Amount
            for (i = 0; i <= 10; i++)
            {
                sub_tot_MINUS = sub_tot_MINUS + Convert.ToDouble(dGridDetails.Rows[i].Cells[3].Value == "" ? 0 : Convert.ToDouble(dGridDetails.Rows[i].Cells[3].Value));
            }
            dGridDetails.Rows[11].Cells[3].Value = sub_tot_MINUS; //TOTAL DEDUCTIONS
            //========================================================================
        }

        private void calc_PT()
        {
            double lngPTAmount = 0;

            lngPTAmount = Convert.ToDouble(General.Retrieve_Decimal("Select ProfessionalTaxAmount from ProfessionalTax where " + Convert.ToDouble(txtGross.Text) + " between GrossAmountLowerRange And GrossAmountUpperRange "));
            //Debug.Print lngPTAmount;

            if (chkPT.Checked == false)
            {
                dGridDetails.Rows[2].Cells[3].Value = "0.00";
            }
            else
            {
                dGridDetails.Rows[2].Cells[3].Value = lngPTAmount.ToString("0.00");
            }
        }

        private double CHANGE_TO_RNDnett(double nett)
        {
            double tempCHANGE_TO_RNDnett = 0;
            if ((Convert.ToSingle(Math.Floor(nett)) % 10) >= 5) //Money is greater than 5 Rupees so round off to 10
            {
                tempCHANGE_TO_RNDnett = nett + (10 - Convert.ToSingle(Math.Floor(nett)) % 10); //Round(nett / 10) * 10 + 10
            }
            else //Money is lesser than 5 Rupees so round off to previous 10
            {
                tempCHANGE_TO_RNDnett = nett - Convert.ToSingle(Math.Floor(nett)) % 10; //Round(nett / 10) * 10
            }
            return Convert.ToSingle(Math.Floor(tempCHANGE_TO_RNDnett));
        }

        private void cal_sal_values()
        {
            try
            {
                if (Convert.ToInt32(txtWorkingDays.Text == "" ? 0 : Convert.ToDouble(txtWorkingDays.Text)) != 0 && Convert.ToDouble(txtBasic.Text == "" ? 0 : Convert.ToDouble(txtBasic.Text)) != 0)
                {
                    calc_total_earnings();
                    calc_total_deductions();
                    txtNetPay.Text = (sub_tot_PLUS - sub_tot_MINUS + Convert.ToDouble(txtOldBal.Text == "" ? 0 : Convert.ToDouble(txtOldBal.Text))).ToString("0.00");
                    txtPaid.Text = CHANGE_TO_RNDnett(Convert.ToDouble(txtNetPay.Text == "" ? 0 : Convert.ToDouble(txtNetPay.Text))).ToString();
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void calc_total_earnings()
        {
            int i = 0;
            int k = 0;
            sub_tot_PLUS = 0;
            esical_sal = 0;
            //=========all Earnings===================================================
            //ALL earned values Convert.ToDecimal(txtExcise.Text == "" ? 0 : Convert.ToDecimal(txtExcise.Text))
            dGridDetails.Rows[0].Cells[1].Value = ((Convert.ToDouble(txtBasic.Text == "" ? 0 : Convert.ToDouble(txtBasic.Text)) / Convert.ToDouble(txtWorkingDays.Text == "" ? 0 : Convert.ToDouble(txtWorkingDays.Text))) * (Convert.ToDouble(txtDaysPresent.Text == "" ? 0 : Convert.ToDouble(txtDaysPresent.Text)) + Convert.ToDouble(txtLeaveDays.Text == "" ? 0 : Convert.ToDouble(txtLeaveDays.Text)))).ToString("0.00"); //BASIC
            dGridDetails.Rows[1].Cells[1].Value = ((Convert.ToDouble(txtDA.Text == "" ? 0 : Convert.ToDouble(txtDA.Text)) / Convert.ToDouble(txtWorkingDays.Text == "" ? 0 : Convert.ToDouble(txtWorkingDays.Text))) * (Convert.ToDouble(txtDaysPresent.Text == "" ? 0 : Convert.ToDouble(txtDaysPresent.Text)) + Convert.ToDouble(txtLeaveDays.Text == "" ? 0 : Convert.ToDouble(txtLeaveDays.Text)))).ToString("0.00"); //DA
            dGridDetails.Rows[2].Cells[1].Value = (rdbHRABasic.Checked == true) ? (Convert.ToInt32(txtDaysPresent.Text == "" ? 0 : Convert.ToDouble(txtDaysPresent.Text)) * Convert.ToDouble(txtHRA.Text == "" ? 0 : Convert.ToDouble(txtHRA.Text))).ToString("0.00") : Convert.ToDouble(txtHRA.Text == "" ? 0 : Convert.ToDouble(txtHRA.Text)).ToString("0.00");
            dGridDetails.Rows[3].Cells[1].Value = (rdbConveyDay.Checked == true) ? (Convert.ToInt32(txtDaysPresent.Text == "" ? 0 : Convert.ToDouble(txtDA.Text == "" ? 0 : Convert.ToDouble(txtDA.Text))) * Convert.ToDouble(txtConveyance.Text == "" ? 0 : Convert.ToDouble(txtConveyance.Text))).ToString("0.00") : Convert.ToDouble(txtConveyance.Text == "" ? 0 : Convert.ToDouble(txtConveyance.Text)).ToString("0.00");
            dGridDetails.Rows[4].Cells[1].Value = Convert.ToDouble(txtMedicalAllow.Text == "" ? 0 : Convert.ToDouble(txtMedicalAllow.Text)).ToString("0.00"); //MEDICAL ALLOWANCE
            dGridDetails.Rows[5].Cells[1].Value = (Convert.ToDouble(txtDaysPresent.Text == "" ? 0 : Convert.ToDouble(txtDaysPresent.Text)) >= Convert.ToDouble(txtWorkingDays.Text == "" ? 0 : Convert.ToDouble(txtWorkingDays.Text)) && chkAttBonus.Checked == true) ? Convert.ToDouble(txtAttBonus.Text == "" ? 0 : Convert.ToDouble(txtAttBonus.Text)).ToString("0.00") : "0.00"; //clsobj.Retrieve_Id("select attbonus from Misc"), 0) 'ATTENDANCE BONUS
            dGridDetails.Rows[6].Cells[1].Value = ((Convert.ToDouble(txtSplAllow.Text == "" ? 0 : Convert.ToDouble(txtSplAllow.Text)) * Convert.ToDouble(txtDaysPresent.Text == "" ? 0 : Convert.ToDouble(txtDaysPresent.Text)))).ToString("0.00"); //Special ALLOWANCE
            dGridDetails.Rows[7].Cells[1].Value = (rdbOTBasic.Checked == true) ? (Convert.ToDouble(txtOT.Text == "" ? 0 : Convert.ToDouble(txtOT.Text)) * Convert.ToDouble(txtOTtimes.Text == "" ? 0 : Convert.ToDouble(txtOTtimes.Text)) * (Convert.ToDouble(txtBasic.Text == "" ? 0 : Convert.ToDouble(txtBasic.Text)) / Convert.ToDouble(txtWorkingDays.Text == "" ? 0 : Convert.ToDouble(txtWorkingDays.Text))) / 8).ToString("0.00") : (Convert.ToDouble(txtOT.Text == "" ? 0 : Convert.ToDouble(txtOT.Text)) * Convert.ToDouble(txtOTtimes.Text == "" ? 0 : Convert.ToDouble(txtOTtimes.Text))).ToString("0.00");
            dGridDetails.Rows[8].Cells[1].Value = ((Convert.ToDouble(txtMiscEarning.Text == "" ? 0 : Convert.ToDouble(txtMiscEarning.Text)) * Convert.ToDouble(txtDaysPresent.Text == "" ? 0 : Convert.ToDouble(txtDaysPresent.Text)))).ToString("0.00"); //MISC EARNINGS
            dGridDetails.Rows[9].Cells[1].Value = Convert.ToDouble(txtOtherAllow.Text == "" ? 0 : Convert.ToDouble(txtOtherAllow.Text)).ToString("0.00"); //OTHER ALLOWANCES
            for (i = 0; i <= 9; i++)
            {
                sub_tot_PLUS = sub_tot_PLUS + Convert.ToDouble(dGridDetails.Rows[i].Cells[1].Value);
            }
            dGridDetails.Rows[11].Cells[1].Value = sub_tot_PLUS; //TOTAL EARNINGS

            if (General.Chk_Rec_Exist("select Count(*) from MiscMore where basic=true") == true)
            {
                esical_sal = esical_sal + Convert.ToDouble(dGridDetails.Rows[0].Cells[1].Value);
            }
            if (General.Chk_Rec_Exist("select Count(*) from MiscMore where DA=true") == true)
            {
                esical_sal = esical_sal + Convert.ToDouble(dGridDetails.Rows[1].Cells[1].Value);
            }
            if (General.Chk_Rec_Exist("select Count(*) from MiscMore where HRA=true") == true)
            {
                esical_sal = esical_sal + Convert.ToDouble(dGridDetails.Rows[2].Cells[1].Value);
            }
            if (General.Chk_Rec_Exist("select Count(*) from MiscMore where Conveyance=true") == true)
            {
                esical_sal = esical_sal + Convert.ToDouble(dGridDetails.Rows[3].Cells[1].Value);
            }
            if (General.Chk_Rec_Exist("select Count(*) from MiscMore where MedicalAllow=true") == true)
            {
                esical_sal = esical_sal + Convert.ToDouble(dGridDetails.Rows[4].Cells[1].Value);
            }
            if (General.Chk_Rec_Exist("select Count(*) from MiscMore where salAttBonus=true") == true)
            {
                esical_sal = esical_sal + Convert.ToDouble(dGridDetails.Rows[5].Cells[1].Value);
            }
            if (General.Chk_Rec_Exist("select Count(*) from MiscMore where SplAllow=true") == true)
            {
                esical_sal = esical_sal + Convert.ToDouble(dGridDetails.Rows[6].Cells[1].Value);
            }
            if (General.Chk_Rec_Exist("select Count(*) from MiscMore where OTtimes=true") == true)
            {
                esical_sal = esical_sal + Convert.ToDouble(dGridDetails.Rows[7].Cells[1].Value);
            }
            if (General.Chk_Rec_Exist("select Count(*) from MiscMore where MiscEarning=true") == true)
            {
                esical_sal = esical_sal + Convert.ToDouble(dGridDetails.Rows[8].Cells[1].Value);
            }
            if (General.Chk_Rec_Exist("select Count(*) from MiscMore where OtherAllow=true") == true)
            {
                esical_sal = esical_sal + Convert.ToDouble(dGridDetails.Rows[9].Cells[1].Value);
            }
            txtGross.Text = sub_tot_PLUS.ToString();
            //============================================================================
        }

        private void fill_exstng_data(DataTable Table1)
        {
            dtpSalDate.Value = Convert.ToDateTime(Table1.Rows[0]["salDate"].ToString());
            txtBasic.Text = Table1.Rows[0]["Basic"].ToString();

            chkDA2PF.Checked = (Convert.ToBoolean(Table1.Rows[0]["IsDAtoPF"].ToString()) == true) ? true : false;

            txtDA.Text = Table1.Rows[0]["DA"].ToString();

            //optOTBasic.Value = IIf(.Fields("IsOTUnderBasic") = True, True, False)
            if (Convert.ToBoolean(Table1.Rows[0]["IsOTUnderBasic"].ToString()) == true)
                rdbOTBasic.Checked = true;
            else
                rdbOTFixed.Checked = true;
            txtOTtimes.Text = Table1.Rows[0]["OT_Times_Now"].ToString();
            chkAttBonus.Checked = (Convert.ToBoolean(Table1.Rows[0]["IsAttBonus"].ToString()) == true) ? true : false;
            txtAttBonus.Text = Table1.Rows[0]["AttBonus"].ToString();
            if (Convert.ToBoolean(Table1.Rows[0]["IsHRAperc"].ToString()) == true)
                rdbHRABasic.Checked = true;
            else
                rdbHRAFixed.Checked = true;
            txtHRA.Text = Table1.Rows[0]["HRA"].ToString();
            if (Convert.ToBoolean(Table1.Rows[0]["IsConveyDayFix"].ToString()) == true)
                rdbConveyDay.Checked = true;
            else
                rdbConveyMonth.Checked = true;
            txtConveyance.Text = Table1.Rows[0]["Conveyance"].ToString();
            txtMedicalAllow.Text = Table1.Rows[0]["MedicalAllow"].ToString();
            txtSplAllow.Text = Table1.Rows[0]["SplAllow"].ToString();
            txtMiscEarning.Text = Table1.Rows[0]["MiscEarning"].ToString();
            txtOtherAllow.Text = Table1.Rows[0]["OtherAllow"].ToString();
            chkPF.Checked = Convert.ToBoolean(Table1.Rows[0]["IsPF"].ToString()) == true ? true : false;
            chkESI.Checked = Convert.ToBoolean(Table1.Rows[0]["IsESI"].ToString()) == true ? true : false;
            chkPT.Checked = Convert.ToBoolean(Table1.Rows[0]["IsPT"].ToString()) == true ? true : false;
            txtTDS.Text = Table1.Rows[0]["TDS"].ToString();
            txtSociety.Text = Table1.Rows[0]["Society"].ToString();
            txtInsurance.Text = Table1.Rows[0]["Insurance"].ToString();
            txtSalAdvance.Text = Table1.Rows[0]["SalAdvance"].ToString();
            txtFines.Text = Table1.Rows[0]["Fines"].ToString();
            txtDamageLoss.Text = Table1.Rows[0]["DamageLoss"].ToString();
            txtOtherDed.Text = Table1.Rows[0]["OtherDed"].ToString();
            txtLoan.Text = Table1.Rows[0]["LoanAmtDed"].ToString();
            prevLoanDed = Convert.ToDouble(Table1.Rows[0]["LoanAmtDed"].ToString());
            txtOldBal.Text = Table1.Rows[0]["OldBal"].ToString();
            txtPaid.Text = Table1.Rows[0]["paidamt"].ToString();
            txtGross.Text = Table1.Rows[0]["totalearnings"].ToString();
            txtNetPay.Text = Table1.Rows[0]["NetPay"].ToString();

            //ALL earned values
            dGridDetails.Rows[0].Cells[1].Value = Table1.Rows[0]["EarnedBasic"].ToString(); //BASIC
            dGridDetails.Rows[1].Cells[1].Value = Table1.Rows[0]["EarnedDA"].ToString(); //DA
            dGridDetails.Rows[2].Cells[1].Value = Table1.Rows[0]["EarnedHRA"].ToString(); //HRA
            dGridDetails.Rows[3].Cells[1].Value = Table1.Rows[0]["EarnedConveyance"].ToString(); //CONVEYANCE
            dGridDetails.Rows[4].Cells[1].Value = Table1.Rows[0]["MedicalAllow"].ToString(); //MEDICAL ALLOWANCE
            dGridDetails.Rows[5].Cells[1].Value = Table1.Rows[0]["EarnedAttBonus"].ToString(); //ATTENDANCE BONUS
            dGridDetails.Rows[6].Cells[1].Value = Table1.Rows[0]["EarnedSplAllow"].ToString(); //Special ALLOWANCE
            dGridDetails.Rows[7].Cells[1].Value = Table1.Rows[0]["EarnedOT"].ToString(); //OT
            dGridDetails.Rows[8].Cells[1].Value = Table1.Rows[0]["EarnedMiscEarning"].ToString(); //MISC EARNINGS
            dGridDetails.Rows[9].Cells[1].Value = Table1.Rows[0]["OTHERallow"].ToString(); //OTHER ALLOWANCES
            dGridDetails.Rows[11].Cells[1].Value = Table1.Rows[0]["TotalEarnings"].ToString(); //TOTAL EARNINGS


            dGridDetails.Rows[0].Cells[3].Value = Table1.Rows[0]["EarnedESI"].ToString(); //esi
            dGridDetails.Rows[1].Cells[3].Value = Table1.Rows[0]["EarnedPF"].ToString(); //PF
            dGridDetails.Rows[2].Cells[3].Value = Table1.Rows[0]["PT"].ToString(); //PT
            dGridDetails.Rows[3].Cells[3].Value = Table1.Rows[0]["TDS"].ToString(); //TDS
            dGridDetails.Rows[4].Cells[3].Value = Table1.Rows[0]["SOCIETY"].ToString(); //SOCIETY
            dGridDetails.Rows[5].Cells[3].Value = Table1.Rows[0]["INSURANCE"].ToString(); //INSURANCE
            dGridDetails.Rows[6].Cells[3].Value = Table1.Rows[0]["SalAdvance"].ToString(); //Salary advance
            dGridDetails.Rows[7].Cells[3].Value = Table1.Rows[0]["Fines"].ToString(); //Fines
            dGridDetails.Rows[8].Cells[3].Value = Table1.Rows[0]["DamageLoss"].ToString(); //DamageLoss
            dGridDetails.Rows[9].Cells[3].Value = Table1.Rows[0]["OtherDed"].ToString(); //OTHER DEDUCTIONS
            dGridDetails.Rows[10].Cells[3].Value = Table1.Rows[0]["LoanAmtDed"].ToString(); //Loan Amount
            dGridDetails.Rows[11].Cells[3].Value = Table1.Rows[0]["TotalDed"].ToString(); //TOTAL deductions


            if ((txtWorkingDays.Text == "" ? 0 : Convert.ToDouble(txtWorkingDays.Text)) != Convert.ToDouble(Table1.Rows[0]["WorkingDays"]) || Convert.ToDouble(txtDaysPresent.Text == "" ? 0 : Convert.ToDouble(txtDaysPresent.Text)) != Convert.ToDouble(Table1.Rows[0]["dayspresent"]) || Convert.ToDouble(txtLeaveDays.Text == "" ? 0 : Convert.ToDouble(txtLeaveDays.Text)) != Convert.ToDouble(Table1.Rows[0]["LeaveDays"]) || Convert.ToDouble(txtOT.Text == "" ? 0 : Convert.ToDouble(txtOT.Text)) != Convert.ToDouble(Table1.Rows[0]["OT"]))
            {
                if (MessageBox.Show(Form.ActiveForm, "System has found the Changes in Attendance... " + Environment.NewLine + Environment.NewLine + "Do you want display the altered data ?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cal_sal_values();
                }
                else
                {
                    txtWorkingDays.Text = Table1.Rows[0]["WorkingDays"].ToString();
                    txtDaysPresent.Text = Table1.Rows[0]["dayspresent"].ToString();
                    txtLeaveDays.Text = Table1.Rows[0]["LeaveDays"].ToString();
                    txtOT.Text = Table1.Rows[0]["OT"].ToString();
                }
            }
            else
            {
                txtWorkingDays.Text = Table1.Rows[0]["WorkingDays"].ToString();
                txtDaysPresent.Text = Table1.Rows[0]["dayspresent"].ToString();
                txtLeaveDays.Text = Table1.Rows[0]["LeaveDays"].ToString();
                txtOT.Text = Table1.Rows[0]["OT"].ToString();
            }
        }

        private void fill_prev_month_data()
        {
            SalaryTable = General.Get_DBRec_Details("Select * from Salary where SalYear=" + yearr + " and salMonth=" + monn + " and EmpId=" + lstStaff.SelectedValue);
            //check whether the data  available is for the same RowId for the Previous Month
            //if same rowid then display the previous values else leave the msflex as it is
            if (SalaryTable.Rows.Count != 0)
            {
                //code to display the previous month record
                //except OT hrs,Gross,Advance,Nett,daysPresent,WorkingDays
                txtBasic.Text = SalaryTable.Rows[0]["Basic"].ToString();
                chkDA2PF.Checked = (Convert.ToBoolean(SalaryTable.Rows[0]["IsDAtoPF"].ToString()) == true) ? true : false;
                txtDA.Text = SalaryTable.Rows[0]["DA"].ToString();
                //        optOTBasic.Value = IIf(.Fields("IsOTUnderBasic") = True, True, False)
                if (Convert.ToBoolean(SalaryTable.Rows[0]["IsOTUnderBasic"].ToString()) == true)
                    rdbOTBasic.Checked = true;
                else
                    rdbOTFixed.Checked = true;
                txtOTtimes.Text = SalaryTable.Rows[0]["OT_Times_Now"].ToString();
                chkAttBonus.Checked = (Convert.ToBoolean(SalaryTable.Rows[0]["IsAttBonus"].ToString()) == true) ? true : false;
                txtAttBonus.Text = SalaryTable.Rows[0]["AttBonus"].ToString();
                if (Convert.ToBoolean(SalaryTable.Rows[0]["IsHRAperc"].ToString()) == true)
                    rdbHRABasic.Checked = true;
                else
                    rdbHRAFixed.Checked = true;

                txtHRA.Text = SalaryTable.Rows[0]["HRA"].ToString();
                if (Convert.ToBoolean(SalaryTable.Rows[0]["IsConveyDayFix"].ToString()) == true)
                    rdbConveyDay.Checked = true;
                else
                    rdbConveyMonth.Checked = true;

                txtConveyance.Text = SalaryTable.Rows[0]["Conveyance"].ToString();
                txtMedicalAllow.Text = SalaryTable.Rows[0]["MedicalAllow"].ToString();
                txtSplAllow.Text = SalaryTable.Rows[0]["SplAllow"].ToString();
                txtMiscEarning.Text = SalaryTable.Rows[0]["MiscEarning"].ToString();
                txtOtherAllow.Text = SalaryTable.Rows[0]["OtherAllow"].ToString();
                chkPF.Checked = (Convert.ToBoolean(SalaryTable.Rows[0]["IsPF"].ToString()) == true) ? true : false;
                chkESI.Checked = (Convert.ToBoolean(SalaryTable.Rows[0]["IsESI"].ToString()) == true) ? true : false;
                chkPT.Checked = (Convert.ToBoolean(SalaryTable.Rows[0]["IsPT"].ToString()) == true) ? true : false;
                txtTDS.Text = SalaryTable.Rows[0]["TDS"].ToString();
                txtSociety.Text = SalaryTable.Rows[0]["Society"].ToString();
                txtInsurance.Text = SalaryTable.Rows[0]["Insurance"].ToString();
                if (string.IsNullOrEmpty(txtSalAdvance.Text) || Convert.ToInt32(txtSalAdvance.Text) == 0)
                    txtSalAdvance.Text = SalaryTable.Rows[0]["SalAdvance"].ToString();
                txtFines.Text = SalaryTable.Rows[0]["Fines"].ToString();
                txtDamageLoss.Text = SalaryTable.Rows[0]["DamageLoss"].ToString();
                txtOtherDed.Text = SalaryTable.Rows[0]["OtherDed"].ToString();
            }
        }

        private void IS_allow_for_Modi()
        {
            //if the salary is made for a month then previous month salary(if exists) cannot be altered.
            int tmpmon = 0;
            int tmpyear = 0;
            if (Convert.ToInt32(txtSalMonth.Text) == 12)
            {
                tmpmon = 1;
                tmpyear = Convert.ToInt32(txtSalYear.Text) + 1;
            }
            else
            {
                tmpmon = Convert.ToInt32(txtSalMonth.Text) + 1;
                tmpyear = Convert.ToInt32(txtSalYear.Text);
            }
            //check whether the data  available is for the same RowId for the Next Month also 'i.e  while user is scrolling the old records
            if (General.Chk_Rec_Exist("Select * from Salary where salYear=" + tmpyear + " and salMonth=" + tmpmon + " and EmpId=" + lstStaff.SelectedValue) == true)
                btnSave.Enabled = false;
            else
                btnSave.Enabled = true;
        }


        public void clear_values()
        {
            try
            {
                //General.ClearControls(this);
                txtBasic.Text = "";
                txtDA.Text = "";
                txtWorkingDays.Text = "";
                txtDaysPresent.Text = "";
                txtOT.Text = "";
                txtGross.Text = "";
                txtSalAdvance.Text = "";
                txtNetPay.Text = "";
                txtLeaveDays.Text = "";
                txtOTtimes.Text = "";

                txtAttBonus.Text = "";
                chkAttBonus.Checked = false;

                chkPF.Checked = false;
                chkESI.Checked = false;
                chkPT.Checked = false;
                txtLoan.Text = "";
                lblLoanAmt.Text = "";
                lblLoanBal.Text = "";
                txtPaid.Text = "";
                txtOldBal.Text = "";
                txtHRA.Text = "";
                txtConveyance.Text = "";
                txtMedicalAllow.Text = "";
                txtSplAllow.Text = "";
                txtMiscEarning.Text = "";
                txtOtherAllow.Text = "";
                txtOtherDed.Text = "";
                txtTDS.Text = "";
                txtSociety.Text = "";
                txtInsurance.Text = "";
                txtFines.Text = "";
                txtDamageLoss.Text = "";

                for (var i = 0; i <= 11; i++)
                {
                    dGridDetails.Rows[i].Cells[1].Value = "";
                    dGridDetails.Rows[i].Cells[3].Value = "";
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void lstStaff_Click(object sender, EventArgs e)
        {
            if (lstStaff.SelectedIndex != -1)
            {
                create_rec_set_to_display_Rec("Select * from Salary where SalYear=" + txtSalYear.Text + " and SalMonth=" + txtSalMonth.Text + " and EmpId=" + lstStaff.SelectedValue);
                btnPrint.Text = "&Printer";
                //rtbPreview.Visible = false;
            }
        }



        private void txtSalYear_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToDouble(txtSalMonth.Text) > 0 && Convert.ToDouble(txtSalYear.Text) > 0)
            {
                Load_staff_list_for_selected_Month();
            }
        }

        private void txtSalMonth_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToDouble(txtSalMonth.Text) > 0 && Convert.ToDouble(txtSalYear.Text) > 0)
            {
                Load_staff_list_for_selected_Month();
            }
        }

        private void chkAttBonus_Click(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void chkAttBonus_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtAttBonus.Focus();
        }

        private void chkDA2PF_Click(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void chkESI_Click(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void chkESI_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                if (txtLoan.Enabled == true)
                    txtLoan.Focus();
                else
                    txtPaid.Focus();
        }

        private void chkPF_Click(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void chkPF_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                chkESI.Focus();
        }

        private void chkPT_Click(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void chkPT_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                chkPF.Focus();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            if (txtWorkingDays.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Without attendance Entry... Salary cannot be made!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            else if (txtBasic.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the Basic Salary...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtBasic.Focus();
            }
            //else if ((Convert.ToDouble(txtOT.Text) != 0 && Convert.ToDouble(txtOTtimes.Text) == 0) || txtOT.Text == "" || txtOTtimes.Text == "")'Original
            else if (txtOT.Text == "" || txtOTtimes.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the OT times...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtOTtimes.Focus();
            }
            else
                cal_sal_values();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void dtpSalDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtWorkingDays.Enabled)
                {
                    txtWorkingDays.Focus();
                }
            }
        }

        private void lstStaff_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtBasic.Focus();
        }

        private void rdbConveyDay_Click(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void rdbConveyMonth_Click(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void rdbHRABasic_Click(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void rdbHRAFixed_Click(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void rdbOTBasic_Click(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void rdbOTFixed_Click(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtAttBonus_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtAttBonus);
        }

        private void txtBasic_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtBasic);
        }

        private void txtBasic_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtConveyance_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtConveyance);
        }

        private void txtConveyance_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtDA_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtDA);
        }

        private void txtDA_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtDamageLoss_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtDamageLoss);
        }

        private void txtDamageLoss_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtDaysPresent_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtDaysPresent);
        }

        private void txtDaysPresent_KeyUp(object sender, KeyEventArgs e)
        {
            if (Convert.ToDouble(txtDaysPresent.Text == "" ? 0 : Convert.ToDecimal(txtDaysPresent.Text)) > Convert.ToDouble(txtWorkingDays.Text == "" ? 0 : Convert.ToDecimal(txtWorkingDays.Text)))
            {
                MessageBox.Show(Form.ActiveForm, "No. of Working Days should not exceed " + Convert.ToDouble(txtWorkingDays.Text == "" ? 0 : Convert.ToDecimal(txtWorkingDays.Text)), "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtDaysPresent.Text = txtWorkingDays.Text;
            }
            else if (Convert.ToDouble(txtDaysPresent.Text == "" ? 0 : Convert.ToDecimal(txtDaysPresent.Text)) + Convert.ToDouble(txtLeaveDays.Text == "" ? 0 : Convert.ToDecimal(txtLeaveDays.Text)) > Convert.ToDouble(txtWorkingDays.Text == "" ? 0 : Convert.ToDecimal(txtWorkingDays.Text)))
            {
                MessageBox.Show(Form.ActiveForm, "Sum of DaysPresent and LeaveDays should not exceed the Total Working Days", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtLeaveDays.Text = "0";
            }
            else
            {
                cal_sal_values();
            }
        }

        private void txtFines_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtFines);
        }

        private void txtFines_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtGross_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtGross);
        }

        private void txtHRA_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtHRA);
        }

        private void txtHRA_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtInsurance_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtInsurance);
        }

        private void txtInsurance_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtLeaveDays_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtLeaveDays);
        }

        private void txtLeaveDays_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToDouble(txtDaysPresent.Text == "" ? 0 : Convert.ToDouble(txtDaysPresent.Text)) + Convert.ToDouble(txtLeaveDays.Text == "" ? 0 : Convert.ToDouble(txtLeaveDays.Text)) > Convert.ToDouble(txtWorkingDays.Text == "" ? 0 : Convert.ToDouble(txtWorkingDays.Text)))
            {
                MessageBox.Show(Form.ActiveForm, "Sum of DaysPresent and LeaveDays should not exceed the Total Working Days", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtLeaveDays.Text = "0";
            }
            else
            {
                cal_sal_values();
            }

        }

        private void txtLoan_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtLoan);
        }

        private void txtLoan_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtMedicalAllow_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtMedicalAllow);
        }

        private void txtMedicalAllow_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtMiscEarning_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtMiscEarning);
        }

        private void txtMiscEarning_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtNetPay_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtNetPay);
        }

        private void txtNetPay_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtOT_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtOT);
        }

        private void txtOT_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtOtherAllow_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtOtherAllow);
        }

        private void txtOtherAllow_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtOtherDed_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtOtherDed);
        }

        private void txtOtherDed_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtOTtimes_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtOTtimes);
        }

        private void txtOTtimes_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtPaid_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtPaid);
        }

        private void txtSalAdvance_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtSalAdvance);
        }

        private void txtSalAdvance_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtSociety_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtSociety);
        }

        private void txtSociety_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtSplAllow_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtSplAllow);
        }

        private void txtSplAllow_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtTDS_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtTDS);
        }

        private void txtTDS_TextChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void txtWorkingDays_Validated(object sender, EventArgs e)
        {
            ClassValidation.validFloat_Validating(txtWorkingDays);
        }

        private void txtWorkingDays_KeyUp(object sender, KeyEventArgs e)
        {
            int tmpInt = 0;
            if (Convert.ToDouble(txtSalMonth.Text) != 12)
            {
                DateTime D1 = Convert.ToDateTime("1/" + Convert.ToInt32(txtSalMonth.Text) + "/" + txtSalYear.Text);
                DateTime D2 = Convert.ToDateTime("1/" + (Convert.ToInt16(txtSalMonth.Text) + 1) + "/" + txtSalYear.Text);
                tmpInt = Convert.ToInt16((D2 - D1).TotalDays);  //Convert.ToInt32(Simulate.DateDiff(Simulate.DateInterval.Day, ("1/" + Simulate.Val(txtSalMonth.Text) + "/" + Simulate.Val(txtSalYear.Text)).ToString("dd/mm/yyyy"), ("1/" + (Simulate.Val(txtSalMonth.Text) + 1) + "/" + Simulate.Val(txtSalYear.Text)).ToString("dd/mm/yyyy")));
            }
            else
            {
                tmpInt = 31; //difference between december and january will be -332 days
            }
            if (Convert.ToDouble(txtWorkingDays.Text) > 0 && Convert.ToDouble(txtWorkingDays.Text) <= tmpInt)
            {
                cal_sal_values();
            }
            else if (Convert.ToDouble(txtWorkingDays.Text == "" ? 0 : Convert.ToDecimal(txtWorkingDays.Text)) < (Convert.ToDouble(txtDaysPresent.Text == "" ? 0 : Convert.ToDecimal(txtDaysPresent.Text)) + Convert.ToDouble(txtLeaveDays.Text == "" ? 0 : Convert.ToDecimal(txtLeaveDays.Text))))
            {
                MessageBox.Show(Form.ActiveForm, "'WorkingDays' cannot be lesser than 'Presentdays + LeaveDays'", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtWorkingDays.Text = tmpInt.ToString();
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "No. of Working Days in this month should between 1 and  " + tmpInt, "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtWorkingDays.Text = tmpInt.ToString();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //if (btnSave.Text == "&Add")
            //{
            //    funAdd();
            //}
            //else
            //{
            funSave();
            //}
        }

        private bool isvalid()
        {
            bool tempisvalid = false;
            //assuming the salary should be isssued either on 28th of the same month or above
            if (btnSave.Text == "&Save")
            {
                if (Convert.ToDouble(txtLoan.Text == "" ? 0 : Convert.ToDecimal(txtLoan.Text)) > Convert.ToDouble(lblLoanBal.Text == "" ? 0 : Convert.ToDecimal(lblLoanBal.Text)))
                {
                    MessageBox.Show(Form.ActiveForm, "Your Loan deduction exceeds the Balance...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    txtLoan.Focus();
                    return tempisvalid;
                }
            }
            else
            {
                //if present amount (loan deduction) is greater than sum(previous amount + Balance available) then
                if (Convert.ToDouble(txtLoan.Text == "" ? 0 : Convert.ToDecimal(txtLoan.Text)) > (prevLoanDed + Convert.ToDouble(lblLoanBal.Text == "" ? 0 : Convert.ToDecimal(lblLoanBal.Text))))
                {
                    MessageBox.Show(Form.ActiveForm, "Your Loan deduction Exceeding Loan Amount...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    txtLoan.Focus();
                    return tempisvalid;
                }
            }
            if (lstStaff.SelectedIndex == -1)
            {
                MessageBox.Show(Form.ActiveForm, "Select a Employee Name..... ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                lstStaff.Focus();
                return tempisvalid;
            }
            else if (Convert.ToDouble(txtBasic.Text == "" ? 0 : Convert.ToDouble(txtBasic.Text)) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Enter the valid Basic Salary .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtBasic.Focus();
                return tempisvalid;
                //        ElseIf Val(txtEarnedBasic.Text) = 0 Then
                //                MsgBox "Earned Basic is ZERO... check Your Salary Details !!! ", vbCritical, mdiSSI.msgTxt
                //                txtBasic.SetFocus
                //                Exit Function
            }
            else if (dtpSalDate.Value <= Convert.ToDateTime(("28/" + Convert.ToDouble(txtSalMonth.Text == "" ? 0 : Convert.ToDouble(txtSalMonth.Text)) + "/" + Convert.ToDouble(txtSalYear.Text == "" ? 0 : Convert.ToDouble(txtSalYear.Text)))))
            {
                MessageBox.Show(Form.ActiveForm, "Check Your Salary Date.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                dtpSalDate.Focus();
                return tempisvalid;
            }
            else if (Convert.ToDouble(txtOT.Text == "" ? 0 : Convert.ToDouble(txtOT.Text)) != 0 && Convert.ToDouble(txtOTtimes.Text == "" ? 0 : Convert.ToDouble(txtOTtimes.Text)) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Enter the OverTime.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtOTtimes.Focus();
                return tempisvalid;
            }
            else if (string.IsNullOrEmpty(txtWorkingDays.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Check with your Salary Month and Year.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return tempisvalid;
            }
            else if (Convert.ToDouble(txtNetPay.Text == "" ? 0 : Convert.ToDouble(txtNetPay.Text)) < 0)
            {
                MessageBox.Show(Form.ActiveForm, "Reduce the Loan deductions !!!" + Environment.NewLine + Environment.NewLine + "Max. Loan deductions can be Rs. " + ((Convert.ToDouble(txtLoan.Text == "" ? 0 : Convert.ToDouble(txtLoan.Text)) + Convert.ToDouble(txtNetPay.Text == "" ? 0 : Convert.ToDouble(txtNetPay.Text)))).ToString("0.00"), "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return tempisvalid;
            }
            else if (Convert.ToDouble(txtGross.Text == "" ? 0 : Convert.ToDouble(txtGross.Text)) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Gross salary is Zero!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtGross.Focus();
                return tempisvalid;
                ///        ElseIf Val(txtNetPay.Text) = 0 Then
                ///            MsgBox "Enter the Nett Salary", vbInformation
                ///            txtNetPay.SetFocus
                ///            Exit Function
            }
            else if (Convert.ToDouble(txtPaid.Text == "" ? 0 : Convert.ToDouble(txtPaid.Text)) == 0)
            {
                DialogResult res = MessageBox.Show(Form.ActiveForm, "Since \"Paid Amount\" is Zero!!!  This Nett salary will be c/f to next month Salary." + Environment.NewLine + Environment.NewLine + "If it is OK, press 'YES'  (OR) press NO to change the \"Paid Amount\"   ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (res == DialogResult.Yes) ;
                {
                    txtPaid.Focus();
                    return tempisvalid;
                }
            }
            return true;
        }



        private void funSave()
        {
            clsSalary objSalary = new clsSalary();
            clsVSalary objVSalary = new clsVSalary();
            try
            {
                if (isvalid() == true)
                {
                    objVSalary.SalYear = Convert.ToInt32(txtSalYear.Text);
                    objVSalary.SalMonth = Convert.ToInt32(txtSalMonth.Text);
                    objVSalary.SalDate = dtpSalDate.Value;
                    objVSalary.RowId = 1;
                    objVSalary.IsDAtoPF = (chkDA2PF.Checked == true) ? true : false;
                    objVSalary.StaffId = Convert.ToInt32(lstStaff.SelectedValue);
                    objVSalary.Dept = General.Retrieve_Name("select dept from Staff where EmpId=" + lstStaff.SelectedValue);
                    objVSalary.DaysPresent = Convert.ToDouble(txtDaysPresent.Text == "" ? 0 : Convert.ToDouble(txtDaysPresent.Text));
                    objVSalary.WorkingDays = Convert.ToDouble(txtWorkingDays.Text == "" ? 0 : Convert.ToDouble(txtWorkingDays.Text));
                    objVSalary.LeaveDays = Convert.ToDouble(txtLeaveDays.Text == "" ? 0 : Convert.ToDouble(txtLeaveDays.Text));
                    objVSalary.OT = Convert.ToDouble(txtOT.Text == "" ? 0 : Convert.ToDouble(txtOT.Text));
                    objVSalary.Basic = Convert.ToDouble(txtBasic.Text == "" ? 0 : Convert.ToDouble(txtBasic.Text));
                    objVSalary.DA = Convert.ToDouble(txtDA.Text == "" ? 0 : Convert.ToDouble(txtDA.Text));
                    objVSalary.IsOTunderBasic = (rdbOTBasic.Checked == true) ? true : false;
                    objVSalary.OT_times_now = Convert.ToDouble(txtOTtimes.Text == "" ? 0 : Convert.ToDouble(txtOTtimes.Text)); //either to calculate the single/double or OT value /hour
                    objVSalary.IsAttBonus = (chkAttBonus.Checked == true) ? true : false;
                    objVSalary.AttBonus = Convert.ToDouble(txtAttBonus.Text == "" ? 0 : Convert.ToDouble(txtAttBonus.Text));
                    objVSalary.IsHRAPerc = (rdbHRABasic.Checked == true) ? true : false;
                    objVSalary.HRA = Convert.ToDouble(txtHRA.Text == "" ? 0 : Convert.ToDouble(txtHRA.Text));
                    objVSalary.IsConveyDayFix = (rdbConveyDay.Checked == true) ? true : false;
                    objVSalary.Conveyance = Convert.ToDouble(txtConveyance.Text == "" ? 0 : Convert.ToDouble(txtConveyance.Text));
                    objVSalary.MedicalAllow = Convert.ToDouble(txtMedicalAllow.Text == "" ? 0 : Convert.ToDouble(txtMedicalAllow.Text));
                    objVSalary.SplAllow = Convert.ToDouble(txtSplAllow.Text == "" ? 0 : Convert.ToDouble(txtSplAllow.Text));
                    objVSalary.MiscEarning = Convert.ToDouble(txtMiscEarning.Text == "" ? 0 : Convert.ToDouble(txtMiscEarning.Text));
                    objVSalary.OtherAllow = Convert.ToDouble(txtOtherAllow.Text == "" ? 0 : Convert.ToDouble(txtOtherAllow.Text));
                    objVSalary.TotalEarnings = Convert.ToDouble(txtGross.Text == "" ? 0 : Convert.ToDouble(txtGross.Text)); //or val(msflex.textmatrix(12,1))
                    objVSalary.IsPF = (chkPF.Checked == true) ? true : false;
                    objVSalary.IsESI = (chkESI.Checked == true) ? true : false;
                    objVSalary.IsPT = (chkPT.Checked == true) ? true : false;
                    objVSalary.TDS = Convert.ToDouble(txtTDS.Text == "" ? 0 : Convert.ToDouble(txtTDS.Text));
                    objVSalary.Society = Convert.ToDouble(txtSociety.Text == "" ? 0 : Convert.ToDouble(txtSociety.Text));
                    objVSalary.Insurance = Convert.ToDouble(txtInsurance.Text == "" ? 0 : Convert.ToDouble(txtInsurance.Text));
                    objVSalary.SalAdvance = Convert.ToDouble(txtSalAdvance.Text == "" ? 0 : Convert.ToDouble(txtSalAdvance.Text));
                    objVSalary.Fines = Convert.ToDouble(txtFines.Text == "" ? 0 : Convert.ToDouble(txtFines.Text));
                    objVSalary.DamageLoss = Convert.ToDouble(txtDamageLoss.Text == "" ? 0 : Convert.ToDouble(txtDamageLoss.Text));
                    objVSalary.OtherDed = Convert.ToDouble(txtOtherDed.Text == "" ? 0 : Convert.ToDouble(txtOtherDed.Text));
                    objVSalary.LoanAmtDed = Convert.ToDouble(txtLoan.Text == "" ? 0 : Convert.ToDouble(txtLoan.Text));
                    if (btnSave.Text == "&Save")
                    {
                        objVSalary.LoanBalB4 = Convert.ToDouble(lblLoanBal.Text == "" ? 0 : Convert.ToDouble(lblLoanBal.Text));
                    }
                    objVSalary.TotalDed = Convert.ToDouble(dGridDetails.Rows[11].Cells[3].Value);
                    objVSalary.NetPay = Convert.ToDouble(txtNetPay.Text == "" ? 0 : Convert.ToDouble(txtNetPay.Text));
                    objVSalary.OldBal = Convert.ToDouble(txtOldBal.Text == "" ? 0 : Convert.ToDouble(txtOldBal.Text));
                    objVSalary.paidAmt = Convert.ToDouble(txtPaid.Text == "" ? 0 : Convert.ToDouble(txtPaid.Text));

                    objVSalary.EarnedBasic = Convert.ToDouble(dGridDetails.Rows[0].Cells[1].Value == "" ? 0 : Convert.ToDouble(dGridDetails.Rows[0].Cells[1].Value));
                    objVSalary.EarnedDA = Convert.ToDouble(dGridDetails.Rows[1].Cells[1].Value == "" ? 0 : Convert.ToDouble(dGridDetails.Rows[1].Cells[1].Value));
                    objVSalary.EarnedHRA = Convert.ToDouble(dGridDetails.Rows[2].Cells[1].Value == "" ? 0 : Convert.ToDouble(dGridDetails.Rows[2].Cells[1].Value));
                    objVSalary.EarnedConveyance = Convert.ToDouble(dGridDetails.Rows[3].Cells[1].Value == "" ? 0 : Convert.ToDouble(dGridDetails.Rows[3].Cells[1].Value));
                    objVSalary.EarnedAttBonus = Convert.ToDouble(dGridDetails.Rows[5].Cells[1].Value == "" ? 0 : Convert.ToDouble(dGridDetails.Rows[5].Cells[1].Value));
                    objVSalary.EarnedSplAllow = Convert.ToDouble(dGridDetails.Rows[6].Cells[1].Value == "" ? 0 : Convert.ToDouble(dGridDetails.Rows[6].Cells[1].Value));
                    objVSalary.EarnedOT = Convert.ToDouble(dGridDetails.Rows[7].Cells[1].Value == "" ? 0 : Convert.ToDouble(dGridDetails.Rows[7].Cells[1].Value));
                    objVSalary.EarnedMiscEarning = Convert.ToDouble(dGridDetails.Rows[8].Cells[1].Value == "" ? 0 : Convert.ToDouble(dGridDetails.Rows[8].Cells[1].Value));

                    objVSalary.EarnedESI = Convert.ToDouble(dGridDetails.Rows[0].Cells[3].Value == "" ? 0 : Convert.ToDouble(dGridDetails.Rows[0].Cells[3].Value));
                    objVSalary.EarnedPF = Convert.ToDouble(dGridDetails.Rows[1].Cells[3].Value == "" ? 0 : Convert.ToDouble(dGridDetails.Rows[1].Cells[3].Value));
                    objVSalary.PT = Convert.ToDouble(dGridDetails.Rows[2].Cells[3].Value == "" ? 0 : Convert.ToDouble(dGridDetails.Rows[2].Cells[3].Value));

                    objVSalary.CompanyId = Variabl.gCompanyId;
                    objVSalary.CreatedBy = Variabl.gUserId;
                    objVSalary.ModifiedBy = Variabl.gUserId;
                    DialogResult res;
                    if (btnSave.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (btnSave.Text == "&Modify")
                            Update_del_Loan_when_SAL_Modi();

                        if (objSalary.SaveSalary(objVSalary, btnSave) == true)
                        {
                            General.Execute_Query("update staff set payoldbal=" + (Convert.ToDouble(txtNetPay.Text == "" ? 0 : Convert.ToDouble(txtNetPay.Text)) - Convert.ToDouble(txtPaid.Text == "" ? 0 : Convert.ToDouble(txtPaid.Text))) + " where EmpId=" + lstStaff.SelectedValue);

                            if (Convert.ToDouble(txtLoan.Text == "" ? 0 : Convert.ToDouble(txtLoan.Text)) > 0)
                            {
                                Update_loan_ded_records();
                            }
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            btnSave.Text = "&Modify";
                            if (lstStaff.SelectedIndex != -1)
                            {
                                disp_bal_loan(Convert.ToInt32(lstStaff.SelectedValue));
                            }

                            //SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));

                            //ClearFields();
                            //reset_buttons();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }
                }
            }

            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void Update_del_Loan_when_SAL_Modi()
        {
            long LoanDedId = 0;
            LoanDedId = General.Retrieve_Id("select LoanDedId from Salary where  SalYear=" + txtSalYear.Text + " and SalMonth=" + txtSalMonth.Text + " and EmpId=" + lstStaff.SelectedValue);

            DataTable Table = General.Get_DBRec_Details("select * from StaffLoanDedTrack where LoanDedId=" + LoanDedId);
            if (Table.Rows.Count != 0)
            {
                for (int i = 0; i < Table.Rows.Count; i++)
                {
                    General.Execute_Query("update staffloan set balance=balance+ " + Table.Rows[i]["AmtDed"] + " where loanid=" + Table.Rows[i]["LoanId"]);
                }
            }
            //to delete the records from staffloanDedTrack
            General.Execute_Query("delete * from staffloanDedTrack where LoanDedId=" + LoanDedId);
        }

        private void Update_loan_ded_records()
        {
            string strqry = "";
            double tmpTotLoanDed = 0;
            string txtDate = "";
            long MaxLoanDedId = 0;
            long CurrRowId = 0; //salary rowid for current record
            tmpTotLoanDed = Convert.ToSingle(txtLoan.Text); //assigning the total Loan ded amt to a variable
            txtDate = "1/" + Convert.ToInt32(txtSalMonth.Text) + "/" + Convert.ToInt32(txtSalYear.Text);
            
            strqry = "select  * From staffloan  WHERE ";
            strqry = strqry + " EmpId=" + lstStaff.SelectedValue + " And cdate(DOI)< '" + Convert.ToDateTime(txtDate).ToString("MMMM dd,yyyy") + "' and  ";
            strqry = strqry + " balance>0 and balance<=(amt/NoofMonRec)";
            strqry = strqry + " Union ";
            strqry = strqry + " select * From staffloan  Where ";
            strqry = strqry + " EmpId = " + lstStaff.SelectedValue + "  And CDate(DOI) < '" + Convert.ToDateTime(txtDate).ToString("MMMM dd,yyyy") + "' And ";
            strqry = strqry + " balance > 0 And balance > (Amt / NoofMonRec)";

            MaxLoanDedId = General.Retrieve_Id("select max(LoanDedId) from StaffLoanDedTrack") + 1;
            CurrRowId = General.Retrieve_Id("select rowid from Salary where SalYear=" + txtSalYear.Text + " and SalMonth=" + txtSalMonth.Text + " and EmpId=" + lstStaff.SelectedValue);

            //update the records in StaffLoanDedTrack table w.r.to the LoadId in StaffLoan table and RowId in Salary table
            DataTable Table = General.Get_DBRec_Details(strqry);
            if (Table.Rows.Count != 0)
            {
                for (int i = 0; i < Table.Rows.Count; i++)
                {
                    //if (Table.Rows[i]["balance"].ToString("0.00").CompareTo((Table.Rows[i]["amt"] / Table.Rows[i]["NoofMonRec"]).ToString("0.00")) >= 0)
                    if (Convert.ToDouble(Table.Rows[i]["balance"]) >= Convert.ToDouble(Convert.ToDouble(Table.Rows[i]["amt"]) / Convert.ToDouble(Table.Rows[i]["NoofMonRec"])))
                    {
                        if (tmpTotLoanDed >= Convert.ToDouble((Convert.ToDouble(Table.Rows[i]["amt"]) / Convert.ToDouble(Table.Rows[i]["NoofMonRec"])).ToString("0.00")))
                        {
                            //                            update balance field here using loanId field
                            General.Execute_Query("update staffloan set balance=balance-" + (Convert.ToDouble(Table.Rows[i]["amt"]) / Convert.ToDouble(Table.Rows[i]["NoofMonRec"])).ToString("0.00") + " where loanid=" + Convert.ToDouble(Table.Rows[i]["LoanId"]));
                            //                            add a new Recordset in table StaffLoanDedTrack with new MaxLoanDedId
                            addRowTo_StaffLoanDedTrack(CurrRowId, MaxLoanDedId, Convert.ToDouble(Table.Rows[i]["LoanId"]), (Convert.ToDouble(Table.Rows[i]["amt"]) / Convert.ToDouble(Table.Rows[i]["NoofMonRec"])));
                            tmpTotLoanDed = Convert.ToSingle(tmpTotLoanDed - Convert.ToDouble((Convert.ToDouble(Table.Rows[i]["amt"]) / Convert.ToDouble(Table.Rows[i]["NoofMonRec"])).ToString("0.00")));
                        }
                        else
                        {
                            //                            update balance field here using loanId field
                            General.Execute_Query("update staffloan set balance=balance-" + tmpTotLoanDed.ToString("0.00") + " where loanid=" + Convert.ToDouble(Table.Rows[i]["LoanId"]));
                            //                            add a new Recordset in table StaffLoanDedTrack with new MaxLoanDedId
                            addRowTo_StaffLoanDedTrack(CurrRowId, MaxLoanDedId, Convert.ToDouble(Table.Rows[i]["LoanId"]), tmpTotLoanDed);
                            tmpTotLoanDed = 0;
                            break;
                        }
                    }
                    else
                    {
                        if (tmpTotLoanDed >= Convert.ToDouble(Table.Rows[i]["balance"]))
                        {
                            //                            update balance field here using loanId field
                            General.Execute_Query("update staffloan set balance=0 where loanid=" + Convert.ToDouble(Table.Rows[i]["LoanId"]));
                            //                            add a new Recordset in table StaffLoanDedTrack with new MaxLoanDedId
                            addRowTo_StaffLoanDedTrack(CurrRowId, MaxLoanDedId, Convert.ToDouble(Table.Rows[i]["LoanId"]), Convert.ToDouble(Table.Rows[i]["Balance"]));
                            tmpTotLoanDed = Convert.ToSingle(tmpTotLoanDed - Convert.ToDouble(Table.Rows[i]["Balance"]));

                        }
                        else
                        {
                            //                            update balance field here using loanId field
                            General.Execute_Query("update staffloan set balance=balance-" + tmpTotLoanDed.ToString("0.00") + " where loanid=" + Convert.ToDouble(Table.Rows[i]["LoanId"]));
                            //                            add a new Recordset in table StaffLoanDedTrack with new MaxLoanDedId
                            addRowTo_StaffLoanDedTrack(CurrRowId, MaxLoanDedId, Convert.ToDouble(Table.Rows[i]["LoanId"]), tmpTotLoanDed);
                            tmpTotLoanDed = 0F;
                            break;
                        }
                    }
                }
            }
            //instead of the following technique we can do a while loop for the above block
            //so that it will continously fill the data again and again for each inner while loop
            //until tmpTotLoanDed becomes zero, so loan deductions will be evenly distributed.
            //
            //here this alternate technique will try to deduct the loan fully if excess amount is there
            //if excess amount is typed by the user then
            //tmpTotLoanDed will not be zero, so we manually pick each and every record and fill the extra loan

            //update the records in StaffLoanDedTrack table w.r.to the LoadId in StaffLoan table and RowId in Salary table
            Table = General.Get_DBRec_Details(strqry);
            if (Table.Rows.Count != 0)
            {
                for (int i = 0; i < Table.Rows.Count; i++)
                {
                    if (Convert.ToDouble(Table.Rows[i]["balance"]) >= tmpTotLoanDed)
                    {
                        //                            update balance field here using loanId field
                        General.Execute_Query("update staffloan set balance=balance-" + tmpTotLoanDed.ToString("0.00") + " where loanid=" + Convert.ToDouble(Table.Rows[i]["LoanId"]));
                        //                           update the existing Recordset in table StaffLoanDedTrack with new MaxLoanDedId
                        General.Execute_Query("update StaffLoanDedTrack set AmtDed=AmtDed+" + tmpTotLoanDed.ToString("0.00") + " where LoanDedId=" + MaxLoanDedId + " and RowId=" + CurrRowId + " and LoanId=" + Convert.ToDouble(Table.Rows[i]["LoanId"]));
                        tmpTotLoanDed = 0F;
                        break;
                    }
                    else
                    {
                        //                            update balance field here using loanId field
                        General.Execute_Query("update staffloan set balance=0 where loanid=" + Convert.ToDouble(Table.Rows[i]["LoanId"]));
                        //                            update the existing Recordset in table StaffLoanDedTrack with new MaxLoanDedId
                        General.Execute_Query("update StaffLoanDedTrack set AmtDed=AmtDed+" + Convert.ToDouble(Table.Rows[i]["Balance"]) + " where LoanDedId=" + MaxLoanDedId + " and RowId=" + CurrRowId + " and LoanId=" + Convert.ToDouble(Table.Rows[i]["LoanId"]));
                        tmpTotLoanDed = Convert.ToSingle(tmpTotLoanDed - Convert.ToDouble(Table.Rows[i]["balance"]));
                    }

                }
            }
            //finally to set the LoanDedId in salary table
            General.Execute_Query("update salary set LoanDedId=" + MaxLoanDedId + " where SalYear=" + txtSalYear.Text + " and SalMonth=" + txtSalMonth.Text + " and EmpId=" + lstStaff.SelectedValue);
            //the above updation will be useful for deletion or modifying
        }

        private void addRowTo_StaffLoanDedTrack(long CurrRowId, long MaxLoanDedId, double currLoanId, double AmtDed)
        {
            string tQuery = "INSERT INTO StaffLoanDedTrack (LoanDedId,RowId,LoanId,AmtDed) VALUES " +
                            "(" + MaxLoanDedId + "," + CurrRowId + "," + currLoanId + "," + AmtDed + ")";

            General.Execute_Query(tQuery);

            //clsobj.open_temp_rec2("select * from StaffLoanDedTrack where LoanDedId=0");
            //clsobj.tmp_Rec2.AddNew;
            //clsobj.tmp_Rec2.Fields("LoanDedId") = MaxLoanDedId;
            //clsobj.tmp_Rec2.Fields("RowId") = CurrRowId;
            //clsobj.tmp_Rec2.Fields("LoanId") = currLoanId;
            //clsobj.tmp_Rec2.Fields("AmtDed") = AmtDed;
            //clsobj.tmp_Rec2.Update;
            //clsobj.close_temp_rec2;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            funDelete();
        }


        private void funDelete()
        {
            try
            {
                if (btnSave.Text == "&Save" || lstStaff.SelectedIndex == -1)
                {
                    MessageBox.Show(Form.ActiveForm, "No Data to Delete!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
                else if (btnSave.Enabled == true)
                {
                    DialogResult res = MessageBox.Show("Are You Sure To Delete?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        Update_del_Loan_when_SAL_Modi();

                        //to adjust the oldbalance in the staff table
                        decimal tmpOldBal = General.Retrieve_Decimal("select OldBal from Salary where EmpId=" + lstStaff.SelectedValue + " and salMonth=" + Convert.ToInt32(txtSalMonth.Text) + " and SalYear=" + Convert.ToInt32(txtSalYear.Text) + " ");
                        General.Insert_Update_Delete("update staff set payoldbal=" + tmpOldBal + " where EmpId=" + lstStaff.SelectedValue + "");

                        General.Insert_Update_Delete("delete * from Salary where salYear=" + txtSalYear.Text + " and salMonth=" + txtSalMonth.Text + " and EmpId=" + lstStaff.SelectedValue);

                        btnSave.Text = "&Save";
                        lstStaff.SelectedIndex = -1;
                        clear_values();
                        MessageBox.Show(Form.ActiveForm, "Record Deleted successfully.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "You Cannot Delete this Salary!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void fill_sal_at_XL_WITH_HEADS()
        {
            String SqlQry, tmp;
            long a, X;
            int j;
            int MaxRows;
            int CurrSheet = 1;
            double calc_no_of_sheets;
            int rc;
            if (dGridDetails.Rows.Count > 0)
            {
                if (General.Chk_Rec_Exist("Select * from Misc") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Please enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }
                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\SalarySlip.xlt";
                Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);
                Excel.Sheets excelSheets = excelWorkbook.Worksheets;
                Microsoft.Office.Interop.Excel._Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                app.Visible = true;



                DataTable Table = General.Get_DBRec_Details("Select * from Salary Where SalMonth =" + Convert.ToInt32(txtSalMonth.Text) + " and SalYear=" + Convert.ToInt32(txtSalYear.Text) + " Order By EmpId Desc");
                if (Table.Rows.Count != 0)
                {
                    // Print Company Address
                    worksheet.Cells[1, 1] = Variabl.gCompanyName;
                    string temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
                    string[] arr = temp.Replace("\r\n", "\t").Split("\n".ToCharArray());
                    int AddLineNo = 2;
                    int Lines = arr.Length;
                    for (j = 0; j < Lines; j++)
                    {
                        worksheet.Cells[AddLineNo + j, 1] = arr[j];
                    }
                    // End of Print Company Address

                    worksheet.Cells[3, 5] = lblMonth.Text;
                    worksheet.Cells[3, 7] = txtSalYear.Text;

                 

                    X = 0;
                    int startrow = 1, count = 18;
                    foreach (DataRow dRow in Table.Rows)
                    {
                        X = X + 1;
                        if (X > 1)
                        {
                            Excel.Range oRange = worksheet.get_Range(String.Format("{0}:{1}", startrow, count), System.Type.Missing);
                            oRange.Select();
                            oRange.Copy();
                            //startrow = count;
                            //count = count + 18;
                            //oRange = worksheet.get_Range(String.Format("{0}:{1}", startrow + 2, count), System.Type.Missing);
                            //oRange.Select();
                            oRange.Insert(-4121);
                        }


                        DataTable Table2 = General.Get_DBRec_Details("Select * from SalaryPrint Where IsPrint=True Order By Type,Id");
                        if (Table2.Rows.Count != 0)
                        {
                            for (int i = 0; i < Table2.Rows.Count; i++)
                            {
                                //INSTANT C# NOTE: The following VB 'Select Case' included either a non-ordinal switch expression or non-ordinal, range-type, or non-constant 'Case' expressions and was converted to C# 'if-else' logic:
                                //							Select Case UCase(clsobj.tmp_Rec2.Fields("FieldName"))
                                //ORIGINAL LINE: Case UCase("StaffName")
                                if (Table2.Rows[i]["FieldName"].ToString().ToUpper() == "EmpName".ToUpper())
                                {
                                    worksheet.Cells[Table2.Rows[i]["StrRow"], Table2.Rows[i]["StrCol"]] = General.Retrieve_Name("Select EmpName from Staff WHere EmpId=" + dRow["EmpId"]);
                                }
                                //ORIGINAL LINE: Case UCase("DOJ")
                                else if (Table2.Rows[i]["FieldName"].ToString().ToUpper() == "DOJ".ToUpper())
                                {
                                    var doj = DateTime.Parse(General.Retrieve_Name("Select DOJ from Staff WHere EmpId=" + dRow["EmpId"])).ToString("dd/MM/yyyy");

                                    worksheet.Cells[Table2.Rows[i]["StrRow"], Table2.Rows[i]["StrCol"]] = "'" + doj;
                                    
                                }
                                else if (Table2.Rows[i]["FieldName"].ToString().ToUpper() == "DOJ".ToUpper())
                                {
                                    var doj = DateTime.Parse(General.Retrieve_Name("Select DOJ from Staff WHere EmpId=" + dRow["EmpId"])).ToString("dd/MM/yyyy");

                                    worksheet.Cells[Table2.Rows[i]["StrRow"], Table2.Rows[i]["StrCol"]] = "'" + doj;

                                }
                                //ORIGINAL LINE: Case UCase("LoanBalB4")
                                else if (Table2.Rows[i]["FieldName"].ToString().ToUpper() == "LoanBalB4".ToUpper())
                                {
                                    worksheet.Cells[Table2.Rows[i]["StrRow"], Table2.Rows[i]["StrCol"]] = Table2.Rows[i]["PrintName"];
                                    worksheet.Cells[Table2.Rows[i]["StrRow"], Table2.Rows[i]["StrCol"]] = Convert.ToInt32(dRow["LoanBalB4"]) - Convert.ToInt32(dRow["LoanAmtDed"]);
                                }
                                //ORIGINAL LINE: Case Else
                                else
                                {
                                    if (Convert.ToInt32(Table2.Rows[i]["Type"]) == Variabl.SAL_TYPE_GEN)
                                    {
                                        worksheet.Cells[Table2.Rows[i]["StrRow"], Table2.Rows[i]["StrCol"]] = dRow["" + Table2.Rows[i]["FieldName"] + ""];
                                    }
                                    else
                                    {
                                        worksheet.Cells[Table2.Rows[i]["StrRow"], Table2.Rows[i]["StrCol"]] = Table2.Rows[i]["PrintName"];
                                        worksheet.Cells[Table2.Rows[i]["StrRow"], Table2.Rows[i]["StrCol"]] = dRow["" + Table2.Rows[i]["FieldName"] + ""];
                                    }
                                }
                            }

                        }
                    }

                    for (int l = 1; l <= X; l++)
                    {
                        //to insert automatic page breaks after every 3 payslips
                        //each payslip holds 18 rows
                        if (((l - 1) % 3) == 0 && l > 1)
                        {
                            Excel.Range oRange = worksheet.get_Range(String.Format("{0}:{0}", 18 * (l - 1) + 1), System.Type.Missing);
                            oRange.Select();
                            excelSheets.HPageBreaks.Add(oRange);
                        }
                    }
                }
                excelWorkbook.PrintPreview();
            }
        }




        private void btnPrintAll_Click(object sender, EventArgs e)
        {
            //bool opt = false;
            //DialogResult res = DialogResult.No;
            //if (btnSave.Text == "&Save")
            //{
            //    res = MessageBox.Show(Form.ActiveForm,"Do you want to save changes?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            //}
            //if (res == DialogResult.Yes)
            //{
            //    btnSave_Click(sender, e);
            //    res = DialogResult.No;
            //}
            //else
            //{
                fill_sal_at_XL_WITH_HEADS();
            //}
        }

        private void chkPF_CheckedChanged(object sender, EventArgs e)
        {
            cal_sal_values();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void chkDA2PF_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        

       

        

        

        

    }
}
