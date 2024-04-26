using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Configuration;
using System.Media;
using System.Text.RegularExpressions;
using System.Management;
using System.Net;
using System.Linq;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Net.NetworkInformation;
using System.IO;
using System.Collections.Generic;
using Microsoft.Win32;

using eTrans.Modules;


namespace eTrans
{
    public partial class FrmLogin : Form
    { 
        public static string MsgText = "";
        public static string LicText = "";
        public static int NO_OF_LIC_USERS = 0;
        public static int SYS_ID = 0;
        public static string SystemName = "";
        public static string IPAddress = "";
        public static string OSName = "";     
        public static string BoardSlNo = "";
        public static string ModelNo = "";
        public static int NO_OF_IMPS = 0;
        public static string SYSInfo = "";
        public static int curr_runOver = 0;

        //To create Rounded corners for form
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
        (
            int nLeftRect, // x-coordinate of upper-left corner
            int nTopRect, // y-coordinate of upper-left corner
            int nRightRect, // x-coordinate of lower-right corner
            int nBottomRect, // y-coordinate of lower-right corner
            int nWidthEllipse, // height of ellipse
            int nHeightEllipse // width of ellipse
        );

        public FrmLogin()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 20, 20));
        }

        // Rounded Corners

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            DateTime TodaysDate = DateTime.Now;
            var tTodaysDate = TodaysDate.ToString("d");
            var tTodaysTime = TodaysDate.ToString("hh:mm tt");

            if (tTodaysDate != TodaysDate.ToString("dd/MM/yyyy"))
            {
                MessageBox.Show(Form.ActiveForm, "Software System date format should be dd/MM/yyyy" + Environment.NewLine + "To change the system date format go to Windows menu " + Environment.NewLine + " Start-->Control Panel-->Regional & Langauge Options-->English (United States) change as English (United Kingdom)", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                //if (ModConnection.DBStartoCon != null)
                //    ModConnection.DBStartoCon.Close();
                Environment.Exit(0);
            }

            DialogResult res1 = MessageBox.Show(Form.ActiveForm, "YOUR SYSTEM  DATE IS: " + tTodaysDate +"\n"+ " TIME IS: " + tTodaysTime + Environment.NewLine + "TODAY IS: " + TodaysDate.DayOfWeek + "", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
            if (res1 == DialogResult.No)
            {
                MessageBox.Show(Form.ActiveForm, "Please Change the System Date and Try Again to Login !!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                //if (ModConnection.DBStartoCon != null)
                //    ModConnection.DBStartoCon.Close();
                Environment.Exit(0);

            }
            Get_Values();
            ClearFields();
            LoadDefaults();
            REGISTER_SYSTEM();

            SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + BoardSlNo + "'");
            MySqlCommand cm = new MySqlCommand();
            cm.CommandType = CommandType.Text;
            cm.CommandText = "delete  from OnLineUsers Where SysId=" + SYS_ID +"";
            cm.Connection = ModConnection.GeneraloCon;
            cm.ExecuteNonQuery();


            var tMaxDate="";
            tMaxDate = General.Retrieve_Max_Date("Logs", "Dates");
            DateTime CurrentDate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy"));
            DateTime PrevDate = DateTime.ParseExact(tMaxDate, "dd/MM/yyyy", CultureInfo.CurrentCulture);
            if (CurrentDate < PrevDate)
             {
                 MessageBox.Show(Form.ActiveForm, "Your System Date is Not Correct!!! " + Environment.NewLine + "Please Change it and again run this Package" + Environment.NewLine + "The LAST DATE you run this e-Trans Software Package is " + tMaxDate + "", "e-Trans SOFTWARE LOGIN FAILED", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                 Environment.Exit(0);
             }
        }

        public void ClearFields()
        {
            try
            {
                cboUserName.Text = "";
                //txtPassword.Text = "Admin";
                cboCompany.SelectedIndex = -1;
                cboFinacialYear.SelectedIndex = -1;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            string tQuery = "";          

            int FYear=0;
            int MaxMinyr = 0;

            ModConnection obj = new ModConnection();
            obj.DBStartOpenConnection();

            FYear = General.get_FinYear(DateTime.Now);
            MaxMinyr = General.RetrieveMax_Minyr("select Max(MinYear) from DB_Years");
                        

            if (MaxMinyr != FYear)
            {
                MessageBox.Show(Form.ActiveForm, "We recommend you to close this software for this moment and Proceed with 'MaintainFinYear.Exe' Software Kit (Supplied along with this Software)" + Environment.NewLine + " This will help you to create a new database for this Financial Year (" + FYear + "-" + (FYear + 1) + ")", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (ModConnection.DBStartoCon != null)
                    ModConnection.DBStartoCon.Close();
                Environment.Exit(1);
            }
            else
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter();
                tQuery = "SELECT CONCAT(MinYear,'-',Right(MaxYear,2)) AS MaxYear FROM DB_Years";

                DataTable table = new DataTable();
                adapter = new MySqlDataAdapter(tQuery, ModConnection.DBStartoCon);
                adapter.Fill(table);

                cboFinacialYear.DataSource = table;
                cboFinacialYear.ValueMember = "MaxYear";
                cboFinacialYear.DisplayMember = "MaxYear";


                cboFinacialYear.Text = RetrieveChkd("select CONCAT(MinYear,'-',Right(MaxYear,2)) AS MaxYear from DB_Years where CurrYear=true");

                if (ModConnection.DBStartoCon != null)
                    ModConnection.DBStartoCon.Close();
                
                Variabl.gFinacialyear = cboFinacialYear.Text;
                obj = new ModConnection();
                obj.GeneralOpenConnection();
                adapter = new MySqlDataAdapter();
                tQuery = "SELECT UserId, UserName FROM User ORDER BY UserName";

                table = new DataTable();
                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                adapter.Fill(table);

                cboUserName.DataSource = table;
                cboUserName.ValueMember = "UserId";
                cboUserName.DisplayMember = "UserName";


                adapter = new MySqlDataAdapter();
                tQuery = "select CompanyId,PrintHead from Misc order by PrintHead";

                table = new DataTable();
                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                adapter.Fill(table);

                cboCompany.DataSource = table;
                cboCompany.ValueMember = "CompanyId";
                cboCompany.DisplayMember = "PrintHead";

                //if (General.Chk_Rec_Exist("select Count(*) from license where CompName is null ") == true)  //init_DB_ok() starts
                //{
                //    this.Hide();
                //    FrmLicense chFrmLicense = new FrmLicense();
                //    chFrmLicense.ShowDialog();
                //}   //init_DB_ok() ends

                //***********************************
                //cboUserName.Text = "Admin";
                  //txtPassword.Text = "Admin";
                //***********************************

                ToolStripStatusLabel.Text = "Ready...... ";
                ToolStripStatusLabel.Visible = true;
            }
        }

        public string GetMACAddress()
        {
            NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
            String sMacAddress = string.Empty;
            foreach (NetworkInterface adapter in nics)
            {
                if (sMacAddress == String.Empty)// only return MAC Address from first card  
                {
                    IPInterfaceProperties properties = adapter.GetIPProperties();
                    sMacAddress = adapter.GetPhysicalAddress().ToString();
                }
            } return sMacAddress;
        }

        public void REGISTER_SYSTEM()
        {
            string MacAddress = GetMACAddress();
            string tQuery = "";
            SystemName = Environment.MachineName;   //Host Name
            Variabl.gSystemName = SystemName;

            IPHostEntry ipEntry = Dns.GetHostEntry(SystemName);
            IPAddress[] addr = ipEntry.AddressList;
            foreach (IPAddress ip in ipEntry.AddressList)
            {
                IPAddress = ip.ToString();  //IP Address
            }
            Variabl.gIPAddress = IPAddress;
            OSName = getOSName(IPAddress);

           
            BoardSlNo = GetBoardSerNo();    // MBoard SlNo
            Variabl.gBoardSlNo = BoardSlNo;
            ModelNo = GetModelNo();     //HDD ModelNo
            Variabl.gModelNo = ModelNo;

            NO_OF_IMPS = Int32.Parse(General.Get_New_Id("ImpSystems", "SysId"));
            
            DataTable tblSysIP = new DataTable();
            tblSysIP = General.Get_DBRec_Details("Select * from ImpSystems Where BoardSlNo='" + BoardSlNo + "' and MacAddress = '"+ MacAddress +"'");
            if (tblSysIP.Rows.Count == 0)
            {
                if (NO_OF_IMPS > NO_OF_LIC_USERS)
                {
                    //DataTable tblImpsystems = new DataTable();
                    //tblImpsystems = General.Get_DBRec_Details("select * from Impsystems");
                    //if (tblImpsystems.Rows.Count != 0)
                    //{
                    //    SYSInfo = "System IP ADDRESS  :  System Name  :  System BoardSlNo" + Environment.NewLine;
                    //    for (int i = 0; i < tblImpsystems.Rows.Count; i++)
                    //    {
                    //        SYSInfo = SYSInfo + tblImpsystems.Rows[i]["SysIp"].ToString() + "  :  " + tblImpsystems.Rows[i]["SysName"].ToString() + "  :  " + tblImpsystems.Rows[i]["BoardSlNo"].ToString() + Environment.NewLine;
                    //    }
                    //    MessageBox.Show(Form.ActiveForm, "No of Licenses Completed. Please Contact Your Vendor!!!!! " + Environment.NewLine + SYSInfo);
                    //    Environment.Exit(0);
                    //}
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "Thanks for adding the e-Trans Software Package in Your System...!", "SYSTEM LICENSE ADDED", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                  
                    tQuery = "insert into ImpSystems(SysId,SysName,SysIp,SysDateT,BoardSlNo,ModelNo,MacAddress)VALUES " +
                            "(" + (NO_OF_IMPS) + ",'" + SystemName + "','" + IPAddress + "','" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "','" + BoardSlNo + "','" + ModelNo + "','" + MacAddress + "')";

                    General.Execute_Query(tQuery);
                }
            }
            tQuery = "";
            tQuery = "update ImpSystems set SysName= '" + SystemName + "',SysIp= '" + IPAddress + "',SysDateT= '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',BoardSlNo= '" + BoardSlNo + "',ModelNo= '" + ModelNo + "' where SysIp= '" + IPAddress + "'";
                  
            General.Execute_Query(tQuery);
        }

        public string getOSName(string MyIp)
        {
            string result = "";
            ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT Caption FROM Win32_OperatingSystem");
            foreach (ManagementObject os in searcher.Get())
            {
                result = os["Caption"].ToString();
                break;
            }
           return(result);
        }

        private static string GetBoardSerNo()
        {
            ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT SerialNumber, Product FROM Win32_BaseBoard");

            ManagementObjectCollection information = searcher.Get();
            string serialNumber = string.Empty;

            foreach (ManagementObject obj in information)
            {
                if (obj.Properties["SerialNumber"].Value.ToString().Trim() != string.Empty)
                    serialNumber = obj.Properties["SerialNumber"].Value.ToString().Trim();
                else
                    serialNumber = obj.Properties["Product"].Value.ToString().Trim();
                break;
            }

            searcher.Dispose();

            return serialNumber;
        }

        private static string GetModelNo()
        {
            var disks = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive");
            string Model = "";
           
            foreach (ManagementObject disk in disks.Get())
            {
                 // Model = disk["Model"].ToString();
                  
            }
            return Model;          
        }

    

        public void Get_Values()
        {
            txtMsg.Text = "S08-50-030000-04-00300-50; Future Tech Engg LLP. (e-Trans 1.0)"; // For Licensed
            if (txtMsg.Text != "")
            {                
                MsgText = txtMsg.Text.Split(';')[1].Trim();
                LicText = txtMsg.Text.Split(';')[0].Trim();
                NO_OF_LIC_USERS = Convert.ToInt32(LicText.Substring(4,2));
            }
            else if (txtMsg.Text == "")
            {
                txtMsg.Text = "S08-05-010000-04-00300-05; Prayukti Software Technologies (e-Trans 1.0)"; // For Trial Comment Licensed
                MsgText = txtMsg.Text.Split(';')[1].Trim();
                LicText = txtMsg.Text.Split(';')[0].Trim();               
                NO_OF_LIC_USERS = 1;     
            }  
        }

        public void dO_tRIAL()
        {
            if (General.Chk_Rec_Exist("Select Dates from Trial") == false)
            {
                this.Cursor = Cursors.WaitCursor;
                lblTrialVer.Visible = true;                               
                System.Threading.Thread.Sleep(2000);
                write_First_date();
            }
            else
            {
                if (!write_date())
                {
                    MessageBox.Show(Form.ActiveForm, "Sorry!!! Evaluation Period for this Package has been Expired" + Environment.NewLine + "Contact Your Vendor for Registration!!!! " + Environment.NewLine + "", "LOGIN FAILED", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    Environment.Exit(0);
                }
            }
        }

        public void write_First_date()
        {
            string tQuery = "insert into Trial(Dates,RunOver)VALUES " +
                    "('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',1)";

            General.Execute_Query(tQuery);
        }

        public bool write_date()
        {

            if (check_it())
            {
                string tQuery = "insert into Trial(Dates,RunOver)VALUES " +
                       "('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + curr_runOver + ")";
                General.Execute_Query(tQuery);
                return true;
            }
            else
            {
                string tQuery = "insert into Trial(Dates,RunOver)VALUES " +
                       "('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + curr_runOver + ")";
                General.Execute_Query(tQuery);
                return false;
            }            
        }

        public bool check_it()
        {
            DataTable tmp_Rec = General.Get_DBRec_Details("Select max(Dates),min(Dates),max(RunOver) from Trial");
            if (tmp_Rec.Rows.Count > 0)
            {
                DateTime tMaxDates = DateTime.Now;
                DateTime tMinDates = DateTime.Now;
                DateTime Today = DateTime.Now;
                var tTodaysDate = Today.ToString("d");

                int tMaxRunOver = 0;

                tMaxDates = Convert.ToDateTime(tmp_Rec.Rows[0][0]);
                var tmpMaxDates = tMaxDates.ToString("d");
                tMinDates = Convert.ToDateTime(tmp_Rec.Rows[0][1]);
               
                tMaxRunOver = Int32.Parse(tmp_Rec.Rows[0][2].ToString());
                TimeSpan span = tMaxDates.Date.Subtract(tMinDates.Date);
                TimeSpan span1 = Today.Date.Subtract(tMinDates.Date);
                curr_runOver = (tMaxRunOver + 1);
                if ((span.Days > 15) || (span1.Days) > 15)
                {
                    if (span.Days > 15)
                    {
                        MessageBox.Show(Form.ActiveForm, "Sorry!!! Evaluation Period for this Package has been Expired" + Environment.NewLine + "Contact Your Vendor for your Registration!!!!", "LOGIN FAILED", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        Environment.Exit(0);
                    }
                    return false;
                    
                }
                else if (tTodaysDate.CompareTo(tmpMaxDates) < 0)
                {
                    MessageBox.Show(Form.ActiveForm, "Your System Date is Not Correct!!! " + Environment.NewLine + "Please Change it and run this Package", "LOGIN FAILED", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    Environment.Exit(0);
                }
                if (tMaxRunOver >= 60)
                {
                    return false;
                }               
            }
            return true; 
        }
     
    
            

        

        

       

        public string RetrieveChkd(string tQuery)
        {           
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string ChkdYear = "";
            DataTable table = new DataTable();
            adapter = new MySqlDataAdapter(tQuery, ModConnection.DBStartoCon);
            adapter.Fill(table);
            if (table.Rows.Count > 0)
            {
                ChkdYear = table.Rows[0]["MaxYear"].ToString();
            }
            return ChkdYear;
        }
        
        public bool PageValid()
        {
            if (cboUserName.Text.Trim() == "" && txtPassword.Text.Trim() == "" && cboFinacialYear.Text.Trim() == "")
            {
                ToolStripStatusLabel.Text = "Ready...... ";
                ToolStripProgressBar.Step = 10;
                for (int i = ToolStripProgressBar.Minimum; i <= 10000; i++)
                {
                    ToolStripProgressBar.PerformStep();
                }
                MessageBox.Show(Form.ActiveForm, "Username & Password & Financial Year Cannot be blank!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cboUserName.Focus();
                ToolStripProgressBar.Value = ToolStripProgressBar.Minimum;
                ToolStripProgressBar.Visible = false;
                return false;
            }
            else if (cboUserName.Text.Trim() == "" || txtPassword.Text.Trim() == "" || cboFinacialYear.Text.Trim() == "")
            {
                ToolStripStatusLabel.Text = "Ready...... ";
                ToolStripProgressBar.Step = 10;
                for (int i = ToolStripProgressBar.Minimum; i <= 10000; i++)
                {
                    ToolStripProgressBar.PerformStep();
                }
                if (cboUserName.Text.Trim() == "")
                {
                    MessageBox.Show(Form.ActiveForm, "Username Cannot be blank... !", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    cboUserName.Focus();
                    ToolStripProgressBar.Visible = false;
                }
                else if (txtPassword.Text.Trim() == "")
                {
                    MessageBox.Show(Form.ActiveForm, "Password Cannot be blank... !", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtPassword.Focus();
                    ToolStripProgressBar.Visible = false;
                }
                else if (cboFinacialYear.Text.Trim() == "")
                {
                    MessageBox.Show(Form.ActiveForm, "Financial Year Cannot be blank... !", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    cboFinacialYear.Focus();
                    ToolStripProgressBar.Visible = false;
                }
                ToolStripProgressBar.Visible = false;
                ToolStripProgressBar.Value = ToolStripProgressBar.Minimum;
                return false;
            }
            else if (cboUserName.Text.Trim().ToString() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please! Enter the User Name.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                cboUserName.Focus();
                return false;
            }
            else if (txtPassword.Text.Trim().ToString() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please! Enter the Password.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtPassword.Focus();
                return false;
            }            
            else
            {
                return true;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //int j = 0;

            //NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
            ////for each j you can get the MAC
            //PhysicalAddress address = nics[j].GetPhysicalAddress();
           

            ////



            Variabl.gFinacialyear = cboFinacialYear.Text;
            Variabl.gUserId = Convert.ToInt32(cboUserName.SelectedValue);
            DateTime EndDate = new DateTime(2025, 04, 2);
            DateTime ThisDate = DateTime.Now; //new DateTime(2017, 10, 14);
            try
            {
                if (Convert.ToDouble((EndDate - ThisDate).Days) < 4 & Convert.ToDouble((EndDate - ThisDate).Days) >= 1)
                {
                    MessageBox.Show(Form.ActiveForm, "Your Liscence will Expire Soon. Please contact Vendor!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                }
                if (Convert.ToDouble((EndDate - ThisDate).Days) <= 0)
                {
                    MessageBox.Show(Form.ActiveForm, "Your Liscence Period Expired. Please contact Vendor!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    return;
                }

                if (PageValid() == true)
                {
                    int CurrentMonth = 0;
                    int CurrentYear = 0;
                   
                    if (cboFinacialYear.SelectedIndex != -1)
                    {                        
                        DateTime TodaysDate = DateTime.Now;

                        CurrentMonth = TodaysDate.Month;
                        if (CurrentMonth > 3)
                            CurrentYear = TodaysDate.Year;
                        else
                            CurrentYear = TodaysDate.Year - 1;
                    }

                    if (Convert.ToInt32(cboFinacialYear.Text.ToString().Substring(0, 4)) < CurrentYear)
                    {

                        DialogResult res = MessageBox.Show(Form.ActiveForm, "YOU TRY TO OPEN THE PREVIOUS YEAR DATA ! (" + cboFinacialYear.Text + ") !!! " + Environment.NewLine + "Press 'Yes' to continue, 'No' to continue with current year", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                        if (res == DialogResult.Yes)
                        {
                            if (MsgText == "Prayukti Software Technologies (eTrans Software Ver. 1.0)")
                            {
                                dO_tRIAL();
                            }
                            write_log_to_DB();
                            LoginFunc();                           

                        }
                        else if (res == DialogResult.No)
                        {
                            cboFinacialYear.SelectedIndex = cboFinacialYear.Items.Count - 1;                          
                            cboFinacialYear_SelectionChangeCommitted(cboFinacialYear, new EventArgs());
                            return;
                        }                        
                    }
                    else
                    {

                        if (MsgText == "Prayukti Software Technologies (eTrans Software Ver. 1.0)")
                        {
                            dO_tRIAL();
                        }
                        load_weeks();
                        write_log_to_DB();
                        LoginFunc();
                    }
                    
                    
                    ToolStripProgressBar.Visible = false;
                    ToolStripStatusLabel.Text = "Ready...  ";
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void load_weeks()
        {
            if (General.Chk_Rec_Exist("Select * from WeeksOfTheYear") == false)
            {
                //DateTime jan1 = new DateTime(DateTime.Today.Year, 1, 1);
                //DateTime startOfFirstWeek = jan1.AddDays(1 - (int)(jan1.DayOfWeek));
                //var weeks =
                //    Enumerable
                //        .Range(0, 54)
                //        .Select(i => new
                //        {
                //            weekStart = startOfFirstWeek.AddDays(i * 7)
                //        })
                //        .TakeWhile(x => x.weekStart.Year <= jan1.Year)
                //        .Select(x => new
                //        {
                //            x.weekStart,
                //            weekFinish = x.weekStart.AddDays(5)
                //        })
                //        .SkipWhile(x => x.weekFinish.Year < jan1.Year)
                //        .Select((x, i) => new
                //        {
                //            WeekStart = x.weekStart.ToString("dddd, d, MMMM"),
                //            WeekFinish = x.weekFinish.ToString("dddd, d, MMMM"),
                //            weekNum = i + 1
                //        });

                

                //List<DateTime[]> weeks = new List<DateTime[]>();

                //DateTime beginDate = new DateTime(2018, 01, 01);
                //DateTime endDate = new DateTime(2019, 01, 01);

                //DateTime monday = DateTime.Today;
                //DateTime saturday = DateTime.Today;

                //while (beginDate < endDate)
                //{
                //    beginDate = beginDate.AddDays(1);

                //    if (beginDate.DayOfWeek == DayOfWeek.Monday)
                //    {
                //        monday = beginDate;
                //    }
                //    else if (beginDate.DayOfWeek == DayOfWeek.Saturday)
                //    {
                //        saturday = beginDate;
                //    }
                //    else if (beginDate.DayOfWeek == DayOfWeek.Saturday)
                //    {
                //        weeks.Add(new DateTime[] { monday, saturday });
                //    }
                //}

                //for (int x = 0; x < weeks.Count; x++)
                //{
                //    MessageBox.Show((weeks[x][0].Date.ToShortDateString() + " - " + weeks[x][1].Date.ToShortDateString()));
                //}






            DateTime start = new DateTime(2018, 1, 1);
            DateTime end = new DateTime(2018, 12, 31);
            DateTime current = start;
            GregorianCalendar calendar = new GregorianCalendar(GregorianCalendarTypes.Localized);
            CalendarWeekRule rule = CalendarWeekRule.FirstDay;
            DayOfWeek firstDayOfWeek = DayOfWeek.Monday;

            List<Week> weeks = Week.GetAllWeeks(
                start,
                end,
                rule,
                firstDayOfWeek,
                GregorianCalendarTypes.Localized);

                for (int x = 0; x < weeks.Count; x++)
                {
                    DateTime StartDate = weeks[x].Start;
                    DateTime EndDate = weeks[x].End;
                    string Num = weeks[x].Number.ToString();

                    General.Insert_Update_Delete("Insert into WeeksOfTheYear (WeekNumber,StartDate,EndDate) Values (" + 
                          Num + ",'" + StartDate.ToString("yyyy/MM/dd hh:mm:ss") +  "','" + EndDate.ToString("yyyy/MM/dd hh:mm:ss") + "')");
                }
                

            }

        }

        public void LoginFunc()
        {           
            Variabl.gFinacialyear = cboFinacialYear.Text.Trim();
            Variabl.gUserName = cboUserName.Text.Trim();
            Variabl.gCompanyId = Convert.ToInt16(cboCompany.SelectedValue);
            Variabl.gCompanyName = cboCompany.Text.Trim();

            Variabl.FinYearFrom = Variabl.gFinacialyear.Substring(0,4) + "/04/01";
            Variabl.FinYearTo = (Convert.ToInt32(Variabl.gFinacialyear.Substring(0, 4)) + 1) + "/03/31 23:59:59";

            //Variabl.FinYearFrom =

            ToolStripProgressBar.Visible = true;

            if (ToolStripProgressBar.Value >= ToolStripProgressBar.Maximum)
            {
                ToolStripProgressBar.Value = ToolStripProgressBar.Minimum;
            }


            string Query = "";
            MySqlDataAdapter adapter;
            DataTable table = new DataTable();

            string tUsr = cboUserName.Text.Trim().ToString();
            string tPsw = txtPassword.Text.Trim().ToString();
            string DBUsr = "";
            string DBPsw = "";
            Query = "select * from User where UserName = '" + cboUserName.Text.Trim() + "' and UserPassword = '" + txtPassword.Text.Trim() + "'";
            adapter = new MySqlDataAdapter(Query, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                DBUsr = table.Rows[0]["UserName"].ToString();
                DBPsw = table.Rows[0]["UserPassword"].ToString();
            }

            if (table.Rows.Count == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Sorry! Invalid User Name & Password..!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            }
            else if (DBUsr.ToString() != tUsr)
            {
                MessageBox.Show(Form.ActiveForm, "Sorry! Invalid User Name, Try again..!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            }
            else if (DBPsw.ToString() != tPsw)
            {
                MessageBox.Show(Form.ActiveForm, "Sorry! Invalid Password, Try again..!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            }
            else
            {                
                
                Variabl.gCompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
                Variabl.gUserName = table.Rows[0]["UserName"].ToString();
                Variabl.gUserId = Convert.ToInt32(table.Rows[0]["UserId"].ToString());
                Variabl.gPassword = table.Rows[0]["UserPassword"].ToString();

                ToolStripStatusLabel.Text = "Loading...... ";
                ToolStripProgressBar.Step = 1;
                for (int i = ToolStripProgressBar.Minimum; i <= ToolStripProgressBar.Maximum; i++)
                {
                    ToolStripProgressBar.PerformStep();
                }

                HomePage chHomePage = new HomePage();
                chHomePage.Text = MsgText + "  Financial Year - " + Variabl.gFinacialyear;
                chHomePage.Show();

                this.Visible = false;
            } 
        }

       public void write_log_to_DB()
       {
           //log will always retain the  Last 500 records only
           int tmp = Convert.ToInt32(General.Get_New_Id("Logs", "Id"));
            if(tmp > 500)   //The latest 500 log records will be maintained always
            {
                MySqlCommand cm = new MySqlCommand();
            cm.CommandType = CommandType.Text;
            //cm.CommandText = "delete from logs where id=(select min(id) from logs)";  //delete the very first log of the current 500 records FIFO rule
            cm.CommandText = "DELETE FROM m1 USING logs AS m1 LEFT OUTER JOIN logs AS m2 ON m1.id > m2.id WHERE m2.id IS NULL";
            cm.Connection = ModConnection.GeneraloCon;
            cm.ExecuteNonQuery();
              
            }

            //Check whether user has logged out previously using exit or Logout  Jagannath: 08-09-2022
            if (General.Chk_Rec_Exist("Select * from Logs Where OutTime is null and UserId=" + Variabl.gUserId) == true)
            {
                DialogResult res1 = MessageBox.Show(Form.ActiveForm, "Last time you did not logged out from ERP system properly. Will you logout before closing ERP this time?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (res1 == DialogResult.No)
                {
                    MessageBox.Show(Form.ActiveForm, "You can not continue!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    Environment.Exit(0);

                }
                else if (res1 == DialogResult.Yes)
                {
                    General.Insert_Update_Delete("Update Logs Set OutTime=Dates Where UserId=" + Variabl.gUserId);
                }
            }

            string tQuery = "insert into logs(Id,UserId,Dates)VALUES " +
                     "(" + tmp + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "')";

            General.Execute_Query(tQuery);
            Variabl.LOG_ID = tmp; //this will be useful to logout time when user logs off
       }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Exit the Application?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
            if (res == DialogResult.Yes)
            {

                if (ModConnection.DBStartoCon != null && ModConnection.GeneraloCon != null)
                {
                    ModConnection.DBStartoCon.Close();
                    ModConnection.GeneraloCon.Close();
                }
                Application.Exit();
            }        
        }

        private void cboFinacialYear_SelectionChangeCommitted(object sender, EventArgs e)   //init_DB_ok() starts
        {            

            Variabl.gFinacialyear = cboFinacialYear.Text;
            string first = "";
            int retString = 0;
            first = Variabl.gFinacialyear;
            retString = Convert.ToInt32(first.Substring(0, 4));
           
            string tQuery = "";
            tQuery = "update DB_Years set CurrYear=false where CurrYear=true";
            Execute_Query(tQuery);
            tQuery = "update DB_Years set CurrYear=true where MinYear=" + retString + " and maxYear=" + (retString + 1) + "";
            Execute_Query(tQuery);

        }   // init_DB_ok() ends


        public void Execute_Query(string tQuery)
        {
            MySqlCommand cmdSQL = new MySqlCommand();
         
            MySqlTransaction tMySqlTransaction = null;
            try
            {
                ModConnection.DBStartoCon.Open();
                tMySqlTransaction = ModConnection.DBStartoCon.BeginTransaction();

                cmdSQL = new MySqlCommand(tQuery, ModConnection.DBStartoCon, tMySqlTransaction);
                cmdSQL.ExecuteNonQuery();
                tMySqlTransaction.Commit();
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
                tMySqlTransaction.Rollback();
            }
            finally
            {
                ModConnection.DBStartoCon.Close();
                tMySqlTransaction.Dispose();
            }
        }

        private void grpLogin_Enter(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

       

       

       

        

       



       

    }
}