using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using eTrans.Modules;
using eTrans.Forms;
using eTrans.Reports;
using System.IO;
using MySql.Data.MySqlClient;




namespace eTrans
{
    public partial class HomePage : Form
    {
       
        public static int BookTypeDC;
        public static int BookTypeINV;
        public static int User_Value;
      

        public HomePage()
        {
            InitializeComponent();
        }

        private void HomePage_Load(object sender, EventArgs e)
        {
            //Change background colour for Test Copy    'Jagannath  22/12/2023
            if(ModConnection.GeneraloCon.Database == "test-ft")
            {
                this.BackColor = Color.RoyalBlue;
                this.BackgroundImage = null;
                this.label2.Text = "This is Testing Copy";
                this.label2.Visible = true;
            }
            //else
            //{
            //    this.label2.Visible = false;
            //}
            //End of Change background colour for Test Copy   'Jagannath  22/12/2023


            //=====================
            //to get which type of books using for DC  i.e combined book or separate books
            BookTypeDC = General.Retrieve_Id("select BookTypeDC from Misc");

            //to get which type of books using for INVOICE  i.e combined book or separate books
            BookTypeINV = General.Retrieve_Id("select BookTypeINV from Misc");
            //=====================


            MdiClient ctlMDI;
            foreach (Control ctl in this.Controls)
            {
                try
                {
                    ctlMDI = (MdiClient)ctl;
                    ctlMDI.BackColor = this.BackColor;
                }
                catch (InvalidCastException exc)
                {

                }
            }

            lblFinancialYear.Text = Variabl.gFinacialyear.ToString();
            lblUserType.Text = Variabl.gUserName.ToString();

            DateTime dt = System.DateTime.Now;
            string Date = dt.ToString("dd/MM/yyyy");
            lblCurrentDate.Text = Date;

            //To Display side Panel for Pending Indent for Purchase
            User_Value = General.Retrieve_Id("select mnuPurchPOout from UserRights where userid=" + Variabl.gUserId + "");
            Variabl.PendingDocsForSidePanel = "frmPurchaseIndent";
            if (User_Value == 3 | User_Value == 7 | User_Value == 12)
            {
                frmSidePanel chFrmSidePanel = new frmSidePanel();
                chFrmSidePanel.MdiParent = this;
                //chFrmSidePanel.Dock = DockStyle.Right;
                chFrmSidePanel.StartPosition = FormStartPosition.Manual;
                chFrmSidePanel.Location = new Point(this.Width-(chFrmSidePanel.Width), 0);
                chFrmSidePanel.Show();
            }
            Variabl.PendingDocsForSidePanel = "";
            //End of  Display side Panel for Pending Indent for Purchase

            //To Display side Panel for Pending Indent for Stores
            User_Value = General.Retrieve_Id("select mnuStkIssueBill from UserRights where userid=" + Variabl.gUserId + "");
            if (User_Value == 3 | User_Value == 7 | User_Value == 12)
            {
                frmSidePanelForIndents chFrmSidePanelForIndents = new frmSidePanelForIndents();
                chFrmSidePanelForIndents.MdiParent = this;
                //chFrmSidePanel.Dock = DockStyle.Right;
                chFrmSidePanelForIndents.StartPosition = FormStartPosition.Manual;
                chFrmSidePanelForIndents.Location = new Point(this.Width - (chFrmSidePanelForIndents.Width), 190);
                chFrmSidePanelForIndents.Show();
            }
            //End of  Display side Panel for Pending Indent for Stores



            //To Display side Panel For Purchase GRN
            //User_Value = General.Retrieve_Id("select mnuPurchaseGRN from UserRights where userid=" + Variabl.gUserId + "");
            //if (User_Value == 3 | User_Value == 7 | User_Value == 12)
            if(General.Chk_Rec_Exist("Select I.IndentId,I.IndentNo from PurchaseIndent I, Purchase P, PurchPO PO Where P.PONo = PO.PONo and PO.IndentId = I.IndentId and P.SCNPurchaseId=0 and I.CreatedBy=" + Variabl.gUserId)==true)
            {
                frmSidePanelForPurchGRN chFrmSidePanelForPurchGRN = new frmSidePanelForPurchGRN();
                chFrmSidePanelForPurchGRN.MdiParent = this;
                //chFrmSidePanel.Dock = DockStyle.Right;
                chFrmSidePanelForPurchGRN.StartPosition = FormStartPosition.Manual;
                chFrmSidePanelForPurchGRN.Location = new Point(this.Width - (chFrmSidePanelForPurchGRN.Width), 380);
                chFrmSidePanelForPurchGRN.Show();
            }
            Variabl.PendingDocsForSidePanel = "";
            //End of  Display side Panel For Purchase GRN
        }

        FrmUserEntry chFrmUserEntry = new FrmUserEntry();

        FrmCustomer chFrmCustomer = new FrmCustomer();
        FrmSupplier chFrmSupplier = new FrmSupplier();
        frmVendor chFrmVendor = new frmVendor();

        FrmCodeSetup chFrmCodeSetup = new FrmCodeSetup();
        FrmItem chFrmItemMaster = new FrmItem();
        FrmStaff chFrmStaff = new FrmStaff();
        FrmMisc chMisc = new FrmMisc();

        FrmPurchasePO chFrmPurchasePO = new FrmPurchasePO();
        frmPurchaseInvoice chFrmPurchase = new frmPurchaseInvoice();
        frmPurchaseGRN chFrmPurchaseGRN = new frmPurchaseGRN();
        frmPurchaseSCN chFrmPurchaseSCN = new frmPurchaseSCN();
        frmPurchaseRFQ chFPurchaseRFQ = new frmPurchaseRFQ();
        frmPurchaseQuotation chFPurchaseQuotation = new frmPurchaseQuotation();
        frmSubConQuotation chFSubConQuotation = new frmSubConQuotation();
        frmMasterforRawMaterials chfrmMasterforRawMaterials = new frmMasterforRawMaterials();






        FrmAttendance chFrmAttendance = new FrmAttendance();
        FrmStock chFrmStock = new FrmStock();
        FrmLabourPO chFrmLabourPO = new FrmLabourPO();
        FrmSubConPO chFrmSubConPO = new FrmSubConPO();


        FrmDCInvoice chFrmDCInvoice = new FrmDCInvoice();
        FrmDC chFrmDC = new FrmDC();
        FrmInvoice chFrmInvoice = new FrmInvoice();

        FrmDCIncoming chFrmDCIncoming = new FrmDCIncoming();
        FrmDCOutgoing chFrmDCOutgoing = new FrmDCOutgoing();       
        FrmInvoiceL chFrmInvoiceL = new FrmInvoiceL();
        FrmStockIssue chFrmStockIssue = new FrmStockIssue();
        FrmSTN chFrmSTN = new FrmSTN();
        FrmServiceBills chFrmServiceBills = new FrmServiceBills();
        FrmRptTaxDetails chFrmRptTaxDetails = new FrmRptTaxDetails();
        frmRptOpeningBal chfrmRptOpeningBal = new frmRptOpeningBal();
        FrmViewPOPendg chFrmViewPOPendg = new FrmViewPOPendg();
        FrmCformPending chFrmCformPending = new FrmCformPending();
        FrmRptViewPending chFrmRptViewPending = new FrmRptViewPending();
        FrmDCSubConOut chFrmDCSubConOut = new FrmDCSubConOut();
        frmDCSubConIn chFrmDCSubConIn = new frmDCSubConIn();
        FrmInvoiceSC chFrmInvoiceSC = new FrmInvoiceSC();
        FrmPayments chFrmPayments = new FrmPayments();
        FrmReceipts chFrmReceipts = new FrmReceipts();
        FrmInvoiceProforma chFrmInvoiceProforma = new FrmInvoiceProforma();
        FrmUserRights chFrmUserRights = new FrmUserRights();
        FrmViewAllDCINV_OUT chFrmViewAllDCINV_OUT = new FrmViewAllDCINV_OUT();
        FrmBanks chFrmBanks = new FrmBanks();
        FrmDbCrNote chFrmDbCrNote = new FrmDbCrNote();
        FrmIncome chFrmIncome = new FrmIncome();
        FrmExpense chFrmExpense = new FrmExpense();
        FrmMiscellenious chFrmMiscellenious = new FrmMiscellenious();
        FrmMiscelleniousItems chFrmMiscelleniousItems = new FrmMiscelleniousItems();
        FrmBankTrans chFrmBankTrans = new FrmBankTrans();
        FrmCnfrmAcc chFrmCnfrmAcc = new FrmCnfrmAcc();
       
       
        
        frmMachine chFrmMachine = new frmMachine();
        frmCommunicationMode chFrmCommunicationMode = new frmCommunicationMode();
        frmConsumable chFrmConsumable = new frmConsumable();
        frmCurrencyType chFrmCurrencyType = new frmCurrencyType();
        frmSpecialProcess chFrmSpecialProcess = new frmSpecialProcess();
        frmMainProcess chFrmMainProcess = new frmMainProcess();
        frmPartShape chFrmPartShape = new frmPartShape();
        frmPartType chFrmPartType = new frmPartType();
        frmStore chFrmStore = new frmStore();
        frmContractReview chFrmContractReview = new frmContractReview();
        frmConsiderationView chFrmConsiderationReview = new frmConsiderationView();
        frmSalesEnquiry chFrmSalesEnquiry = new frmSalesEnquiry();
        frmQuotation chFrmQuotation = new frmQuotation();
        FrmMfgPO chFrmMfgPO = new FrmMfgPO();
        FrmDCInwardsLGRN chFrmDCInwardsLGRN = new FrmDCInwardsLGRN();
        frmDcInwardsLSCN chFrmDcInwardsLSCN = new frmDcInwardsLSCN();
        FrmBOM chFrmBOM = new FrmBOM();
        frmShiftAllocation chFrmShiftAllocation = new frmShiftAllocation();
        FrmSalary chFrmSalary = new FrmSalary();
        frmSubConRFQ chFrmSubConRFQ = new frmSubConRFQ();
        FrmEnquiryItem chFrmEnquiryItem = new FrmEnquiryItem();
        FrmInwardInspectionParams chInwardInspectionParameters = new FrmInwardInspectionParams();
        frmInwardInspection chFrmInwardInspection = new frmInwardInspection();
        frmSubConInwardInspection chFrmSubConInwardInspection = new frmSubConInwardInspection();
        FrmTermsAndConditions chFrmTermsAndConditions = new FrmTermsAndConditions();
        FrmProjects chFrmProjects = new FrmProjects();
        frmPurchaseIndent chFrmPurchaseIndent = new frmPurchaseIndent();
        frmIssueOfMaterials chFrmIssueOfMaterials = new frmIssueOfMaterials();



        frmRouteCardPlanning chFrmRouteCardPlanning = new frmRouteCardPlanning();
        frmRootCardView chfrmRootCardView = new frmRootCardView();
        frmRouteCardTemplate chFrmRouteCardTemplate = new frmRouteCardTemplate();
        frmDepartment chFrmDepartment = new frmDepartment();
        frmInstrumentCalibration chFrmInstrumentCalibration = new frmInstrumentCalibration();
        FrmInstrumentList chFrmInstrumentList = new FrmInstrumentList();
        frmInstrumentType chFrmInstrumentType = new frmInstrumentType();
        FrmMailApprovalRequest chFrmMailApprovalRequest = new FrmMailApprovalRequest();
        frmResumeMangement chfrmResumeMangement = new frmResumeMangement();
        frmHiringCriteria chfrmHiringCriteria = new frmHiringCriteria();
        frmInterviewQuestions chfrmInterviewQuestions = new frmInterviewQuestions();
        frmLeaveType chfrmLeaveType = new frmLeaveType();
        frmSkillType chfrmSkillType = new frmSkillType();
        frmSkillMatrix chfrmSkillMatrix = new frmSkillMatrix();
        FrmSkillMatrixLIst chFrmSkillMatrixLIst = new FrmSkillMatrixLIst();
        frmOPInstructions chfrmOPInstructions = new frmOPInstructions();
        frmLeaveFrom chfrmLeaveFrom = new frmLeaveFrom();
        FrmPPCconfiguration chfrmPPCconfiguration = new FrmPPCconfiguration();
        frmRootCardGeneration chFrmRootCardGeneration = new frmRootCardGeneration();
        frmHSN_Number chfrmHSN_Number = new frmHSN_Number();
        frmSCNforFinishedMaterials chfrmSCNforFinishedMaterials = new frmSCNforFinishedMaterials();
        FrmMachinesReports ChFrmMachinesReports = new FrmMachinesReports();
        frmRCDepartment ChfrmRCDepartment = new frmRCDepartment();
        FrmIn_ProcessInspection ChfrmInProcessInspection = new FrmIn_ProcessInspection();
        frmOutsourcingIndent ChfrmOutsourcingIndent = new frmOutsourcingIndent();
        FrmOnlineUsers ChfrmOnlineUsers = new FrmOnlineUsers();
        FrmCurrencyConversion chfrmCurrencyConversion = new FrmCurrencyConversion();

        frmServiceIndent chfrmServiceIndent = new frmServiceIndent();
        frmServiceRFQ chfrmServiceRFQ = new frmServiceRFQ();
        frmServiceQuotation chfrmServiceQuotation = new frmServiceQuotation();
        frmServiceGRN chfrmServiceGRN = new frmServiceGRN();
        frmAdvanceLicense chfrmAdvanceLicense = new frmAdvanceLicense();
        FrmToolCribIssue chFrmToolCribIssue = new FrmToolCribIssue();
        frmUpdateRC chfrmUpdateRC = new frmUpdateRC();
        frmLedgerReport chfrmLedgerReport = new frmLedgerReport();


        private void mnuUser_Click(object sender, EventArgs e)
        {
            if (chFrmUserEntry.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmUserEntry = new FrmUserEntry();
                chFrmUserEntry.MaximizeBox = false;
                chFrmUserEntry.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmUserEntry.StartPosition = FormStartPosition.CenterScreen;
                chFrmUserEntry.MdiParent = this;
                chFrmUserEntry.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmUserEntry.BringToFront();
                chFrmUserEntry.WindowState = FormWindowState.Normal;
            }
        }


        private void mnuCustomer_Click(object sender, EventArgs e)
        {
            if (chFrmCustomer.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmCustomer = new FrmCustomer();
                chFrmCustomer.MaximizeBox = false;
                chFrmCustomer.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmCustomer.StartPosition = FormStartPosition.CenterScreen;
                chFrmCustomer.MdiParent = this;
                chFrmCustomer.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmCustomer.BringToFront();
                chFrmCustomer.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuSupplier_Click(object sender, EventArgs e)
        {
            if (chFrmSupplier.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmSupplier = new FrmSupplier();
                chFrmSupplier.MaximizeBox = false;
                chFrmSupplier.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmSupplier.StartPosition = FormStartPosition.CenterScreen;
                chFrmSupplier.MdiParent = this;
                chFrmSupplier.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmSupplier.BringToFront();
                chFrmSupplier.WindowState = FormWindowState.Normal;
            }
        }


        private void mnuVendor_Click(object sender, EventArgs e)
        {
            if (chFrmVendor.Visible == false)
            {
               
                chFrmVendor = new frmVendor();
                chFrmVendor.MaximizeBox = false;
                chFrmVendor.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmVendor.StartPosition = FormStartPosition.CenterScreen;
                chFrmVendor.MdiParent = this;
                chFrmVendor.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmVendor.BringToFront();
                chFrmVendor.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuCategory_Click(object sender, EventArgs e)
        {
            if (chFrmCodeSetup.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmCodeSetup = new FrmCodeSetup();
                chFrmCodeSetup.MaximizeBox = false;
                chFrmCodeSetup.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmCodeSetup.StartPosition = FormStartPosition.CenterScreen;
                chFrmCodeSetup.MdiParent = this;
                chFrmCodeSetup.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmCodeSetup.BringToFront();
                chFrmCodeSetup.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuItem_Click(object sender, EventArgs e)
        {
            if (chFrmItemMaster.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmItemMaster = new FrmItem();
                chFrmItemMaster.MaximizeBox = false;
                chFrmItemMaster.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmItemMaster.StartPosition = FormStartPosition.CenterScreen;
                chFrmItemMaster.MdiParent = this;
                chFrmItemMaster.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmItemMaster.BringToFront();
                chFrmItemMaster.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuStaff_Click(object sender, EventArgs e)
        {
            if (chFrmStaff.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmStaff = new FrmStaff();
                chFrmStaff.MaximizeBox = false;
                chFrmStaff.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmStaff.StartPosition = FormStartPosition.CenterScreen;
                chFrmStaff.MdiParent = this;
                chFrmStaff.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmStaff.BringToFront();
                chFrmStaff.WindowState = FormWindowState.Normal;
            }
        }       


        private void mnuMisc_Click(object sender, EventArgs e)
        {
            if (chMisc.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chMisc = new FrmMisc();
                chMisc.MaximizeBox = false;
                chMisc.FormBorderStyle = FormBorderStyle.FixedDialog;
                chMisc.StartPosition = FormStartPosition.CenterScreen;
                chMisc.MdiParent = this;
                chMisc.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chMisc.BringToFront();
                chMisc.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuPurchPOout_Click(object sender, EventArgs e)
        {
            if (chFrmPurchasePO.Visible == false) 
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmPurchasePO = new FrmPurchasePO();
                chFrmPurchasePO.MaximizeBox = false;
                chFrmPurchasePO.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmPurchasePO.StartPosition = FormStartPosition.CenterScreen;
                chFrmPurchasePO.MdiParent = this;
                chFrmPurchasePO.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmPurchasePO.BringToFront();
                chFrmPurchasePO.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuPurchBills_Click(object sender, EventArgs e)
        {
            if (chFrmPurchase.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmPurchase = new frmPurchaseInvoice();
                chFrmPurchase.MaximizeBox = false;
                chFrmPurchase.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmPurchase.StartPosition = FormStartPosition.CenterScreen;
                chFrmPurchase.MdiParent = this;
                chFrmPurchase.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmPurchase.BringToFront();
                chFrmPurchase.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuQuote_Click(object sender, EventArgs e)
        {
            if (chFrmQuotation.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmQuotation = new frmQuotation();
                chFrmQuotation.MaximizeBox = false;
                chFrmQuotation.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmQuotation.StartPosition = FormStartPosition.CenterScreen;
                chFrmQuotation.MdiParent = this;
                chFrmQuotation.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmQuotation.BringToFront();
                chFrmQuotation.WindowState = FormWindowState.Normal;
            }
        }


        private void mnuMfgPO_Click(object sender, EventArgs e)
        {
            if (chFrmMfgPO.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmMfgPO = new FrmMfgPO();
                chFrmMfgPO.MaximizeBox = false;
                chFrmMfgPO.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmMfgPO.StartPosition = FormStartPosition.CenterScreen;
                chFrmMfgPO.MdiParent = this;
                chFrmMfgPO.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmMfgPO.BringToFront();
                chFrmMfgPO.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuLabPOIn_Click(object sender, EventArgs e) 
        {
            if (chFrmLabourPO.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmLabourPO = new FrmLabourPO();
                chFrmLabourPO.MaximizeBox = false;
                chFrmLabourPO.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmLabourPO.StartPosition = FormStartPosition.CenterScreen;
                chFrmLabourPO.MdiParent = this;
                chFrmLabourPO.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmLabourPO.BringToFront();
                chFrmLabourPO.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuAttendance_Click(object sender, EventArgs e)
        {
            if (chFrmAttendance.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmAttendance = new FrmAttendance();
                chFrmAttendance.MaximizeBox = false;
                chFrmAttendance.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmAttendance.StartPosition = FormStartPosition.CenterScreen;
                chFrmAttendance.MdiParent = this;
                chFrmAttendance.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmAttendance.BringToFront();
                chFrmAttendance.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuStock_Click(object sender, EventArgs e)
        {
            if (chFrmStock.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmStock = new FrmStock();
                chFrmStock.MaximizeBox = false;
                chFrmStock.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmStock.StartPosition = FormStartPosition.CenterScreen;
                chFrmStock.MdiParent = this;
                chFrmStock.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmStock.BringToFront();
                chFrmStock.WindowState = FormWindowState.Normal;
            }
        }


        private void mnuSubConPOOut_Click(object sender, EventArgs e)
        {
            if (chFrmSubConPO.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmSubConPO = new FrmSubConPO();
                chFrmSubConPO.MaximizeBox = false;
                chFrmSubConPO.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmSubConPO.StartPosition = FormStartPosition.CenterScreen;
                chFrmSubConPO.MdiParent = this;
                chFrmSubConPO.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmSubConPO.BringToFront();
                chFrmSubConPO.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuMfgDcInvoice_Click(object sender, EventArgs e)
        {
            if (chFrmDCInvoice.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmDCInvoice = new FrmDCInvoice();
                chFrmDCInvoice.MaximizeBox = false;
                chFrmDCInvoice.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmDCInvoice.StartPosition = FormStartPosition.CenterScreen;
                chFrmDCInvoice.MdiParent = this;
                chFrmDCInvoice.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmDCInvoice.BringToFront();
                chFrmDCInvoice.WindowState = FormWindowState.Normal;
            }
        }


        private void mnuMfgDc_Click(object sender, EventArgs e)
        {
            if (chFrmDC.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmDC = new FrmDC();
                chFrmDC.MaximizeBox = false;
                chFrmDC.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmDC.StartPosition = FormStartPosition.CenterScreen;
                chFrmDC.MdiParent = this;
                chFrmDC.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmDC.BringToFront();
                chFrmDC.WindowState = FormWindowState.Normal;
            }
        }



        private void mnuMfgInvoice_Click(object sender, EventArgs e)
        {
            if (chFrmInvoice.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmInvoice = new FrmInvoice();
                chFrmInvoice.MaximizeBox = false;
                chFrmInvoice.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmInvoice.StartPosition = FormStartPosition.CenterScreen;
                chFrmInvoice.MdiParent = this;
                chFrmInvoice.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmInvoice.BringToFront();
                chFrmInvoice.WindowState = FormWindowState.Normal;
            }
        }

        //private void mnuLabDCIn_Click(object sender, EventArgs e)
        //{
        //    if (chFrmDCIncoming.Visible == false)
        //    {
        //        this.Cursor = Cursors.WaitCursor;
        //        chFrmDCIncoming = new FrmDCIncoming();
        //        chFrmDCIncoming.MaximizeBox = false;
        //        chFrmDCIncoming.FormBorderStyle = FormBorderStyle.FixedDialog;
        //        chFrmDCIncoming.StartPosition = FormStartPosition.CenterScreen;
        //        chFrmDCIncoming.MdiParent = this;
        //        chFrmDCIncoming.Show();
        //        //this.TopMost = true;
        //        this.Cursor = Cursors.Default;
        //    }
        //    else
        //    {
        //        chFrmDCIncoming.BringToFront();
        //        chFrmDCIncoming.WindowState = FormWindowState.Normal;
        //    }
        //}

        private void mnuLabDcOut_Click(object sender, EventArgs e)
        {
            if (chFrmDCOutgoing.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmDCOutgoing = new FrmDCOutgoing();
                chFrmDCOutgoing.MaximizeBox = false;
                chFrmDCOutgoing.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmDCOutgoing.StartPosition = FormStartPosition.CenterScreen;
                chFrmDCOutgoing.MdiParent = this;
                chFrmDCOutgoing.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmDCOutgoing.BringToFront();
                chFrmDCOutgoing.WindowState = FormWindowState.Normal;
            }
        }


        private void mnuMfgInvoiceL_Click(object sender, EventArgs e)
        {
            if (chFrmInvoiceL.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmInvoiceL = new FrmInvoiceL();
                chFrmInvoiceL.MaximizeBox = false;
                chFrmInvoiceL.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmInvoiceL.StartPosition = FormStartPosition.CenterScreen;
                chFrmInvoiceL.MdiParent = this;
                chFrmInvoiceL.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmInvoiceL.BringToFront();
                chFrmInvoiceL.WindowState = FormWindowState.Normal;
            }
        }


        private void mnuStkIssueBill_Click(object sender, EventArgs e)
        {
            if (chFrmStockIssue.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmStockIssue = new FrmStockIssue();
                chFrmStockIssue.MaximizeBox = false;
                chFrmStockIssue.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmStockIssue.StartPosition = FormStartPosition.CenterScreen;
                chFrmStockIssue.MdiParent = this;
                chFrmStockIssue.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmStockIssue.BringToFront();
                chFrmStockIssue.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuSTN_Click(object sender, EventArgs e)
        {
            if (chFrmSTN.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmSTN = new FrmSTN();
                chFrmSTN.MaximizeBox = false;
                chFrmSTN.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmSTN.StartPosition = FormStartPosition.CenterScreen;
                chFrmSTN.MdiParent = this;
                chFrmSTN.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmSTN.BringToFront();
                chFrmSTN.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuServiceBills_Click(object sender, EventArgs e)
        {
            if (chFrmServiceBills.Visible == false)
            {
                if (!chFrmServiceBills.Visible)
                {
                    Variabl.gServiceBillsIn = true;
                    this.Cursor = Cursors.WaitCursor;
                    chFrmServiceBills = new FrmServiceBills();
                    chFrmServiceBills.MaximizeBox = false;
                    chFrmServiceBills.FormBorderStyle = FormBorderStyle.FixedDialog;
                    chFrmServiceBills.StartPosition = FormStartPosition.CenterScreen;
                    chFrmServiceBills.MdiParent = this;
                    chFrmServiceBills.Show();
                    //this.TopMost = true;
                    this.Cursor = Cursors.Default;
                }
            }
            else
            {
                chFrmServiceBills.BringToFront();
                chFrmServiceBills.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuServiceBillsOut_Click(object sender, EventArgs e)
        {
            if (chFrmServiceBills.Visible == false)
            {

                Variabl.gServiceBillsIn = false;
                this.Cursor = Cursors.WaitCursor;
                chFrmServiceBills = new FrmServiceBills();
                chFrmServiceBills.MaximizeBox = false;
                chFrmServiceBills.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmServiceBills.StartPosition = FormStartPosition.CenterScreen;
                chFrmServiceBills.MdiParent = this;

                chFrmServiceBills.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;

            }
            else
            {
                chFrmServiceBills.BringToFront();
                chFrmServiceBills.WindowState = FormWindowState.Normal;
            }
        }





        private void mnuRptTaxDetails_Click(object sender, EventArgs e)
        {

            if (chFrmRptTaxDetails.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmRptTaxDetails = new FrmRptTaxDetails();
                chFrmRptTaxDetails.MaximizeBox = false;
                chFrmRptTaxDetails.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmRptTaxDetails.StartPosition = FormStartPosition.CenterScreen;
                chFrmRptTaxDetails.MdiParent = this;
                chFrmRptTaxDetails.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmRptTaxDetails.BringToFront();
                chFrmRptTaxDetails.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuRptOpenBal_Click(object sender, EventArgs e)
        {
            if (chfrmRptOpeningBal.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmRptOpeningBal = new frmRptOpeningBal();
                chfrmRptOpeningBal.MaximizeBox = false;
                chfrmRptOpeningBal.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmRptOpeningBal.StartPosition = FormStartPosition.CenterScreen;
                chfrmRptOpeningBal.MdiParent = this;
                chfrmRptOpeningBal.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chfrmRptOpeningBal.BringToFront();
                chfrmRptOpeningBal.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuPOPndg_Click(object sender, EventArgs e)
        {
            if (chFrmViewPOPendg.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmViewPOPendg = new FrmViewPOPendg();
                chFrmViewPOPendg.MaximizeBox = false;
                chFrmViewPOPendg.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmViewPOPendg.StartPosition = FormStartPosition.CenterScreen;
                chFrmViewPOPendg.MdiParent = this;
                chFrmViewPOPendg.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmViewPOPendg.BringToFront();
                chFrmViewPOPendg.WindowState = FormWindowState.Normal;
            }
        }


        private void mnucpending_Click(object sender, EventArgs e)
        {
            if (chFrmCformPending.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmCformPending = new FrmCformPending();
                chFrmCformPending.MaximizeBox = false;
                chFrmCformPending.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmCformPending.StartPosition = FormStartPosition.CenterScreen;
                chFrmCformPending.MdiParent = this;
                chFrmCformPending.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmCformPending.BringToFront();
                chFrmCformPending.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuRptPendBills_Click(object sender, EventArgs e)
        {
            if (chFrmRptViewPending.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmRptViewPending = new FrmRptViewPending();
                chFrmRptViewPending.MaximizeBox = false;
                chFrmRptViewPending.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmRptViewPending.StartPosition = FormStartPosition.CenterScreen;
                chFrmRptViewPending.MdiParent = this;
                chFrmRptViewPending.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmRptViewPending.BringToFront();
                chFrmRptViewPending.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuDcSubConOut_Click(object sender, EventArgs e)
        {
            if (chFrmDCSubConOut.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmDCSubConOut = new FrmDCSubConOut();
                chFrmDCSubConOut.MaximizeBox = false;
                chFrmDCSubConOut.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmDCSubConOut.StartPosition = FormStartPosition.WindowsDefaultLocation;
                chFrmDCSubConOut.MdiParent = this;

                chFrmDCSubConOut.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;

            }
            else
            {
                chFrmDCSubConOut.BringToFront();
                chFrmDCSubConOut.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuPayments_Click(object sender, EventArgs e)
        {

            if (chFrmPayments.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmPayments = new FrmPayments();
                chFrmPayments.MaximizeBox = false;
                chFrmPayments.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmPayments.StartPosition = FormStartPosition.CenterScreen;
                chFrmPayments.MdiParent = this;
                chFrmPayments.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmPayments.BringToFront();
                chFrmPayments.WindowState = FormWindowState.Normal;
            }
        }


        private void mnuReceipts_Click(object sender, EventArgs e)
        {
            if (chFrmReceipts.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmReceipts = new FrmReceipts();
                chFrmReceipts.MaximizeBox = false;
                chFrmReceipts.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmReceipts.StartPosition = FormStartPosition.CenterScreen;
                chFrmReceipts.MdiParent = this;
                chFrmReceipts.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmReceipts.BringToFront();
                chFrmReceipts.WindowState = FormWindowState.Normal;
            }
        }

        public void MmExit_Click(object sender, EventArgs e)
        {
            General.Insert_Update_Delete("Delete from OnlineUsers where Userid=" + Variabl.gUserId);

            General.Insert_Update_Delete("update logs set OutTime='" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' where id=" + Variabl.LOG_ID);

            //Code to Create MYSQL Backup
            //string constring = "server=localhost;user=root;pwd=qwerty;database=test;";
            string file = "C:\\backup.sql";
            //using (MySqlConnection conn = new MySqlConnection(constring))
            //{
            //    using (MySqlCommand cmd = new MySqlCommand())
            //    {
            //using (MySqlBackup mb = new MySqlBackup())
            //        {
            //            cmd.Connection = conn;
            //            conn.Open();
                         //mb.ExportToFile(file);
            //            conn.Close();
            //        }
            //    }
            //}
            //end of Code to Create MYSQL Backup

            ////Code to create DB Backup

            //string[] arrDBPath; // declare ll
            //arrDBPath = new String[10];
            //int i = 0;
            //DataTable Table = General.Get_DBRec_Details("select * from DBPath");
            //int x = Table.Rows.Count;
            //for (i = 0; i < x; i++)
            //{
            //    arrDBPath[i] = Convert.ToString(Table.Rows[i]["dataBasePath"]);
            //}

            //if (arrDBPath[0] != "" && arrDBPath[0] != null)
            //{
            //    for (i = 0; i <= Table.Rows.Count; i++)
            //    {
            //        if (arrDBPath[i] != "" && arrDBPath[i] != null)
            //        {
            //            string a = arrDBPath[i];
            //            //Backup(a);
            //        }
            //    }
            //}
            //MessageBox.Show(Form.ActiveForm, "Don't Forget to Take the backup of your Database Frequently...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Exit the Application? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

            if (res == DialogResult.Yes)
            {
                ModConnection.DBStartoCon.Close();
                ModConnection.GeneraloCon.Close();
                this.Close();
            }
        }

        private void Backup(string b)   //str in vb is 'b' in c#,b in vb is 'u' in C#
        {
            int i;
            string st;
            int tmpHIGH;


            DirectoryInfo directory = new DirectoryInfo(b);
            if (Directory.Exists(b) == false)
            {
                DialogResult res;
                res = MessageBox.Show(Form.ActiveForm, "Directory does not exists to create backup! Do you want to create now? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (res == DialogResult.Yes)
                {
                    DirectoryInfo di = Directory.CreateDirectory(b);
                }
                else
                {
                    return;
                }
            }

            FileInfo[] files = directory.GetFiles("*.*");
            tmpHIGH = 1;


            if (files.Length != 0)
            {
                for (i = 0; i < files.Length; i++)
                {
                    st = files[i].Name.Substring(files[i].Name.IndexOf('-') + 1, files[i].Name.IndexOf(".") - (files[i].Name.IndexOf('-') + 1));
                    if (tmpHIGH < Convert.ToInt16(st))
                        tmpHIGH = Convert.ToInt16(st);
                }


                string oldestFile = files[0].Name;
                //DateTime oldestDate = files[0].CreationTime;    To get file Created Date
                DateTime oldestDate = files[0].LastWriteTime;

                for (i = 0; i < files.Length; i++)
                {
                    DateTime date = files[i].LastWriteTime;
                    if (date < oldestDate)
                    {
                        oldestDate = date;
                        oldestFile = files[i].Name;
                    }
                }


                FileInfo firstfile = files[0];
                FileInfo lastfile = files[files.Length - 1];

                if (tmpHIGH == 09)
                    st = st = oldestFile.Substring(oldestFile.IndexOf('-') + 1, oldestFile.IndexOf(".") - (oldestFile.IndexOf('-') + 1));
                else
                    st = (tmpHIGH + 1).ToString("00");
            }
            else
                st = "01";


            System.IO.File.Copy(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\DataBase\\eTrans-" + Variabl.gFinacialyear + ".mdb", b + "\\Backup-" + st + ".mdb", true);

            //System.IO.DirectoryInfo dir = new System.IO.DirectoryInfo("SourcePath");
            //int count = dir.GetFiles().Length;

        }
        private void HomePage_FormClosed(object sender, FormClosedEventArgs e)
        {
            //General.Insert_Update_Delete("update logs set OutTime='" + DateTime.Now.ToString() + "' where id=" + Variabl.LOG_ID);
           
                Application.Exit();
          
        }

        private void HomePage_FormClosing(object sender, FormClosingEventArgs e)
        {
           
           // MmExit_Click(sender,e);
            //General.Insert_Update_Delete("update logs set OutTime='" + DateTime.Now.ToString() + "' where id=" + Variabl.LOG_ID);
            
                 Application.Exit();
           
        }

        private void mnuDcSubConIn_Click(object sender, EventArgs e)
        {
            if (chFrmDCSubConIn.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmDCSubConIn = new frmDCSubConIn();
                chFrmDCSubConIn.MaximizeBox = false;
                chFrmDCSubConIn.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmDCSubConIn.StartPosition = FormStartPosition.WindowsDefaultLocation;
                chFrmDCSubConIn.MdiParent = this;
                chFrmDCSubConIn.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmDCSubConIn.BringToFront();
                chFrmDCSubConIn.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuInvSubConIn_Click(object sender, EventArgs e)
        {
            if (chFrmInvoiceSC.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmInvoiceSC = new FrmInvoiceSC();
                chFrmInvoiceSC.MaximizeBox = false;
                chFrmInvoiceSC.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmInvoiceSC.StartPosition = FormStartPosition.CenterScreen;
                chFrmInvoiceSC.MdiParent = this;
                chFrmInvoiceSC.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmInvoiceSC.BringToFront();
                chFrmInvoiceSC.WindowState = FormWindowState.Normal;
            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (chFrmInvoiceProforma.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmInvoiceProforma = new FrmInvoiceProforma();
                chFrmInvoiceProforma.MaximizeBox = false;
                chFrmInvoiceProforma.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmInvoiceProforma.StartPosition = FormStartPosition.CenterScreen;
                chFrmInvoiceProforma.MdiParent = this;
                chFrmInvoiceProforma.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmInvoiceProforma.BringToFront();
                chFrmInvoiceProforma.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuUserRight_Click(object sender, EventArgs e)
        {
            if (chFrmUserRights.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmUserRights = new FrmUserRights();
                chFrmUserRights.MaximizeBox = false;
                chFrmUserRights.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmUserRights.StartPosition = FormStartPosition.CenterScreen;
                chFrmUserRights.MdiParent = this;
                chFrmUserRights.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmUserRights.BringToFront();
                chFrmUserRights.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuAllDCsAndInvoicesOut_Click(object sender, EventArgs e)
        {
            if (chFrmViewAllDCINV_OUT.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmViewAllDCINV_OUT = new FrmViewAllDCINV_OUT();
                chFrmViewAllDCINV_OUT.MaximizeBox = false;
                chFrmViewAllDCINV_OUT.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmViewAllDCINV_OUT.StartPosition = FormStartPosition.CenterScreen;
                chFrmViewAllDCINV_OUT.MdiParent = this;
                chFrmViewAllDCINV_OUT.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmViewAllDCINV_OUT.BringToFront();
                chFrmViewAllDCINV_OUT.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuBOM_Click(object sender, EventArgs e)
        {
            if (chFrmBOM.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmBOM = new FrmBOM();
                chFrmBOM.MaximizeBox = false;
                chFrmBOM.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmBOM.StartPosition = FormStartPosition.CenterScreen;
                chFrmBOM.MdiParent = this;
                chFrmBOM.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmBOM.BringToFront();
                chFrmBOM.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuBankDetails_Click(object sender, EventArgs e)
        {
            if (chFrmBanks.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmBanks = new FrmBanks();
                chFrmBanks.MaximizeBox = false;
                chFrmBanks.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmBanks.StartPosition = FormStartPosition.CenterScreen;
                chFrmBanks.MdiParent = this;
                chFrmBanks.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmBanks.BringToFront();
                chFrmBanks.WindowState = FormWindowState.Normal;
            }

        }

        private void mnuDrCrNote_Click(object sender, EventArgs e)
        {
            if (chFrmDbCrNote.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmDbCrNote = new FrmDbCrNote();
                chFrmDbCrNote.MaximizeBox = false;
                chFrmDbCrNote.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmDbCrNote.StartPosition = FormStartPosition.CenterScreen;
                chFrmDbCrNote.MdiParent = this;
                chFrmDbCrNote.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmDbCrNote.BringToFront();
                chFrmDbCrNote.WindowState = FormWindowState.Normal;
            }

        }

        private void mnuCrNote_Click(object sender, EventArgs e)
        {
            if (chFrmDbCrNote.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                //Variabl.gload = 1;
                Variabl.gdcRinvRpo = "PURCH";
                chFrmDbCrNote = new FrmDbCrNote();
                chFrmDbCrNote.MaximizeBox = false;
                chFrmDbCrNote.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmDbCrNote.StartPosition = FormStartPosition.CenterScreen;
                chFrmDbCrNote.MdiParent = this;
                chFrmDbCrNote.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmDbCrNote.BringToFront();
                chFrmDbCrNote.WindowState = FormWindowState.Normal;
            }
        }
        private void mnuCrNote2_Click(object sender, EventArgs e)
        {
            if (chFrmDbCrNote.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                //Variabl.gload = 1;
                Variabl.gdcRinvRpo = "SC";
                chFrmDbCrNote = new FrmDbCrNote();
                chFrmDbCrNote.MaximizeBox = false;
                chFrmDbCrNote.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmDbCrNote.StartPosition = FormStartPosition.CenterScreen;
                chFrmDbCrNote.MdiParent = this;
                chFrmDbCrNote.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmDbCrNote.BringToFront();
                chFrmDbCrNote.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuDbNote_Click(object sender, EventArgs e)
        {
            if (chFrmDbCrNote.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                //Variabl.gload = 1;
                Variabl.gdcRinvRpo = "MFG";
                chFrmDbCrNote = new FrmDbCrNote();
                chFrmDbCrNote.MaximizeBox = false;
                chFrmDbCrNote.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmDbCrNote.StartPosition = FormStartPosition.CenterScreen;
                chFrmDbCrNote.MdiParent = this;
                chFrmDbCrNote.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmDbCrNote.BringToFront();
                chFrmDbCrNote.WindowState = FormWindowState.Normal;
            }


        }

        private void mnuDrrNote_Click(object sender, EventArgs e)
        {
            if (chFrmDbCrNote.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                Variabl.gdcRinvRpo = "LAB";
                chFrmDbCrNote = new FrmDbCrNote();
                chFrmDbCrNote.MaximizeBox = false;
                chFrmDbCrNote.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmDbCrNote.StartPosition = FormStartPosition.CenterScreen;
                chFrmDbCrNote.MdiParent = this;
                chFrmDbCrNote.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmDbCrNote.BringToFront();
                chFrmDbCrNote.WindowState = FormWindowState.Normal;
            }

        }

        private void mnuIncome_Click(object sender, EventArgs e)
        {
            if (chFrmIncome.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmIncome = new FrmIncome();
                chFrmIncome.MaximizeBox = false;
                chFrmIncome.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmIncome.StartPosition = FormStartPosition.CenterScreen;
                chFrmIncome.MdiParent = this;
                chFrmIncome.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmIncome.BringToFront();
                chFrmIncome.WindowState = FormWindowState.Normal;
            }

        }

        private void mnuExpense_Click(object sender, EventArgs e)
        {
            if (chFrmExpense.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmExpense = new FrmExpense();
                chFrmExpense.MaximizeBox = false;
                chFrmExpense.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmExpense.StartPosition = FormStartPosition.CenterScreen;
                chFrmExpense.MdiParent = this;
                chFrmExpense.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmExpense.BringToFront();
                chFrmExpense.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuMiscellenious_Click(object sender, EventArgs e)
        {
            if (chFrmMiscellenious.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmMiscellenious = new FrmMiscellenious();
                chFrmMiscellenious.MaximizeBox = false;
                chFrmMiscellenious.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmMiscellenious.StartPosition = FormStartPosition.CenterScreen;
                chFrmMiscellenious.MdiParent = this;
                chFrmMiscellenious.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmMiscellenious.BringToFront();
                chFrmMiscellenious.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuMiscelleniousItems_Click(object sender, EventArgs e)
        {
            if (chFrmMiscelleniousItems.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmMiscelleniousItems = new FrmMiscelleniousItems();
                chFrmMiscelleniousItems.MaximizeBox = false;
                chFrmMiscelleniousItems.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmMiscelleniousItems.StartPosition = FormStartPosition.CenterScreen;
                chFrmMiscelleniousItems.MdiParent = this;
                chFrmMiscelleniousItems.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmMiscelleniousItems.BringToFront();
                chFrmMiscelleniousItems.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuBankTransactions_Click(object sender, EventArgs e)
        {
            if (chFrmBankTrans.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmBankTrans = new FrmBankTrans();
                chFrmBankTrans.MaximizeBox = false;
                chFrmBankTrans.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmBankTrans.StartPosition = FormStartPosition.CenterScreen;
                chFrmBankTrans.MdiParent = this;
                chFrmBankTrans.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmBankTrans.BringToFront();
                chFrmBankTrans.WindowState = FormWindowState.Normal;
            }

        }

        private void mnuConfrmAcc_Click(object sender, EventArgs e)
        {
            if (chFrmCnfrmAcc.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmCnfrmAcc = new FrmCnfrmAcc();
                chFrmCnfrmAcc.MaximizeBox = false;
                chFrmCnfrmAcc.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmCnfrmAcc.StartPosition = FormStartPosition.CenterScreen;
                chFrmCnfrmAcc.MdiParent = this;
                chFrmCnfrmAcc.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmCnfrmAcc.BringToFront();
                chFrmCnfrmAcc.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuPurchase_Click(object sender, EventArgs e)
        {

        }

        private void mnuSalesEnquiry_Click(object sender, EventArgs e)
        {
            if (chFrmSalesEnquiry.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmSalesEnquiry = new frmSalesEnquiry();
                chFrmSalesEnquiry.MaximizeBox = false;
                chFrmSalesEnquiry.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmSalesEnquiry.StartPosition = FormStartPosition.Manual;
                //chFrmSalesEnquiry.WindowState = FormWindowState.Maximized;
                chFrmSalesEnquiry.MdiParent = this;
                chFrmSalesEnquiry.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmSalesEnquiry.BringToFront();
                chFrmSalesEnquiry.WindowState = FormWindowState.Normal;
            }

        }

        private void mnuPurchaseGRN_Click(object sender, EventArgs e)
        {

            if (chFrmPurchaseGRN.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmPurchaseGRN = new frmPurchaseGRN();
                chFrmPurchaseGRN.MaximizeBox = false;
                chFrmPurchaseGRN.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmPurchaseGRN.StartPosition = FormStartPosition.CenterScreen;
                chFrmPurchaseGRN.MdiParent = this;
                chFrmPurchaseGRN.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmPurchaseGRN.BringToFront();
                chFrmPurchaseGRN.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuPurchaseStoreCreditNote_Click(object sender, EventArgs e)
        {
            if (chFrmPurchaseSCN.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmPurchaseSCN = new frmPurchaseSCN();
                chFrmPurchaseSCN.MaximizeBox = false;
                chFrmPurchaseSCN.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmPurchaseSCN.StartPosition = FormStartPosition.CenterScreen;
                chFrmPurchaseSCN.MdiParent = this;
                chFrmPurchaseSCN.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmPurchaseSCN.BringToFront();
                chFrmPurchaseSCN.WindowState = FormWindowState.Normal;
            }

        }

        private void mnuMachine_Click(object sender, EventArgs e)
        {
            if (chFrmMachine.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmMachine = new frmMachine();
                chFrmMachine.MaximizeBox = false;
                chFrmMachine.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmMachine.StartPosition = FormStartPosition.CenterScreen;
                chFrmMachine.MdiParent = this;
                chFrmMachine.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmMachine.BringToFront();
                chFrmMachine.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuCommunicationMode_Click(object sender, EventArgs e)
        {
            if (chFrmCommunicationMode.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmCommunicationMode = new frmCommunicationMode();
                chFrmCommunicationMode.MaximizeBox = false;
                chFrmCommunicationMode.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmCommunicationMode.StartPosition = FormStartPosition.CenterScreen;
                chFrmCommunicationMode.MdiParent = this;
                chFrmCommunicationMode.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmCommunicationMode.BringToFront();
                chFrmCommunicationMode.WindowState = FormWindowState.Normal;
            }

        }

        private void mnuCurrency_Click(object sender, EventArgs e)
        {
            if (chFrmCurrencyType.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmCurrencyType = new frmCurrencyType();
                chFrmCurrencyType.MaximizeBox = false;
                chFrmCurrencyType.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmCurrencyType.StartPosition = FormStartPosition.CenterScreen;
                chFrmCurrencyType.MdiParent = this;
                chFrmCurrencyType.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmCurrencyType.BringToFront();
                chFrmCurrencyType.WindowState = FormWindowState.Normal;
            }

        }

        private void mnuConsumable_Click(object sender, EventArgs e)
        {
            if (chFrmConsumable.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmConsumable = new frmConsumable();
                chFrmConsumable.MaximizeBox = false;
                chFrmConsumable.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmConsumable.StartPosition = FormStartPosition.CenterScreen;
                chFrmConsumable.MdiParent = this;
                chFrmConsumable.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmConsumable.BringToFront();
                chFrmConsumable.WindowState = FormWindowState.Normal;
            }

        }

        private void mnuSpecialProcess_Click(object sender, EventArgs e)
        {
            if (chFrmSpecialProcess.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmSpecialProcess = new frmSpecialProcess();
                chFrmSpecialProcess.MaximizeBox = false;
                chFrmSpecialProcess.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmSpecialProcess.StartPosition = FormStartPosition.CenterScreen;
                chFrmSpecialProcess.MdiParent = this;
                chFrmSpecialProcess.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmSpecialProcess.BringToFront();
                chFrmSpecialProcess.WindowState = FormWindowState.Normal;
            }

        }

        private void mnuPartShape_Click(object sender, EventArgs e)
        {
            if (chFrmPartShape.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmPartShape = new frmPartShape();
                chFrmPartShape.MaximizeBox = false;
                chFrmPartShape.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmPartShape.StartPosition = FormStartPosition.CenterScreen;
                chFrmPartShape.MdiParent = this;
                chFrmPartShape.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmPartShape.BringToFront();
                chFrmPartShape.WindowState = FormWindowState.Normal;
            }

        }

        private void mnuPartType_Click(object sender, EventArgs e)
        {
            if (chFrmPartType.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmPartType = new frmPartType();
                chFrmPartType.MaximizeBox = false;
                chFrmPartType.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmPartType.StartPosition = FormStartPosition.CenterScreen;
                chFrmPartType.MdiParent = this;
                chFrmPartType.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmPartType.BringToFront();
                chFrmPartType.WindowState = FormWindowState.Normal;
            }

        }

        private void mnuStores_Click(object sender, EventArgs e)
        {
            if (chFrmStore.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmStore = new frmStore();
                chFrmStore.MaximizeBox = false;
                chFrmStore.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmStore.StartPosition = FormStartPosition.CenterScreen;
                chFrmStore.MdiParent = this;
                chFrmStore.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmStore.BringToFront();
                chFrmStore.WindowState = FormWindowState.Normal;
            }


        }

        private void mnuContractReview_Click(object sender, EventArgs e)
        {
            if (chFrmContractReview.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmContractReview = new frmContractReview();
                chFrmContractReview.MaximizeBox = false;
                chFrmContractReview.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmContractReview.StartPosition = FormStartPosition.CenterScreen;
                chFrmContractReview.MdiParent = this;
                chFrmContractReview.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmContractReview.BringToFront();
                chFrmContractReview.WindowState = FormWindowState.Normal;
            }

        }

        private void mnuConsiderationReview_Click(object sender, EventArgs e)
        {
            if (chFrmConsiderationReview.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmConsiderationReview = new frmConsiderationView();
                chFrmConsiderationReview.MaximizeBox = false;
                chFrmConsiderationReview.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmConsiderationReview.StartPosition = FormStartPosition.CenterScreen;
                chFrmConsiderationReview.MdiParent = this;
                chFrmConsiderationReview.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmConsiderationReview.BringToFront();
                chFrmConsiderationReview.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuPurchaseQuote_Click(object sender, EventArgs e)
        {
            if (chFPurchaseQuotation.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFPurchaseQuotation = new frmPurchaseQuotation();
                chFPurchaseQuotation.MaximizeBox = false;
                chFPurchaseQuotation.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFPurchaseQuotation.StartPosition = FormStartPosition.CenterScreen;
                chFPurchaseQuotation.MdiParent = this;
                chFPurchaseQuotation.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFPurchaseQuotation.BringToFront();
                chFPurchaseQuotation.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuPurchaseRFQ_Click(object sender, EventArgs e)
        {
            if (chFPurchaseRFQ.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFPurchaseRFQ = new frmPurchaseRFQ();
                chFPurchaseRFQ.MaximizeBox = false;
                chFPurchaseRFQ.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFPurchaseRFQ.StartPosition = FormStartPosition.CenterScreen;
                chFPurchaseRFQ.MdiParent = this;
                chFPurchaseRFQ.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFPurchaseRFQ.BringToFront();
                chFPurchaseRFQ.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuDelivaryChallanInwards_Click(object sender, EventArgs e)
        {
            if (chFrmDCInwardsLGRN.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmDCInwardsLGRN = new FrmDCInwardsLGRN();
                chFrmDCInwardsLGRN.MaximizeBox = false;
                chFrmDCInwardsLGRN.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmDCInwardsLGRN.StartPosition = FormStartPosition.CenterScreen;
                chFrmDCInwardsLGRN.MdiParent = this;
                chFrmDCInwardsLGRN.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFPurchaseRFQ.BringToFront();
                chFPurchaseRFQ.WindowState = FormWindowState.Normal;
            }
        }

        //private void mnuLabourStoreCreditNote_Click(object sender, EventArgs e)
        //{
        //    if (chFrmDcInwardsLSCN.Visible == false)
        //    {
        //        this.Cursor = Cursors.WaitCursor;
        //        chFrmDcInwardsLSCN = new frmDcInwardsLSCN();
        //        chFrmDcInwardsLSCN.MaximizeBox = false;
        //        chFrmDcInwardsLSCN.FormBorderStyle = FormBorderStyle.FixedDialog;
        //        chFrmDcInwardsLSCN.StartPosition = FormStartPosition.CenterScreen;
        //        chFrmDcInwardsLSCN.MdiParent = this;
        //        chFrmDcInwardsLSCN.Show();
        //        //this.TopMost = true;
        //        this.Cursor = Cursors.Default;
        //    }
        //    else
        //    {
        //        chFPurchaseRFQ.BringToFront();
        //        chFPurchaseRFQ.WindowState = FormWindowState.Normal;
        //    }
        //}

       

        private void mnuLabourStoreCreditNote_Click(object sender, EventArgs e)
        {
            if (chFrmDcInwardsLSCN.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmDcInwardsLSCN = new frmDcInwardsLSCN();
                chFrmDcInwardsLSCN.MaximizeBox = false;
                chFrmDcInwardsLSCN.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmDcInwardsLSCN.StartPosition = FormStartPosition.CenterScreen;
                chFrmDcInwardsLSCN.MdiParent = this;
                chFrmDcInwardsLSCN.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFPurchaseRFQ.BringToFront();
                chFPurchaseRFQ.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuProcess_Click(object sender, EventArgs e)
        {
            if (chFrmMainProcess.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmMainProcess = new frmMainProcess();
                chFrmMainProcess.MaximizeBox = false;
                chFrmMainProcess.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmMainProcess.StartPosition = FormStartPosition.CenterScreen;
                chFrmMainProcess.MdiParent = this;
                chFrmMainProcess.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmMainProcess.BringToFront();
                chFrmMainProcess.WindowState = FormWindowState.Normal;
            }
        }

        

        private void mnuFreight_Click(object sender, EventArgs e)
        {
            Variabl.gCodeSetup = "2";
            if (chFrmCodeSetup.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmCodeSetup = new FrmCodeSetup();
                chFrmCodeSetup.MaximizeBox = false;
                chFrmCodeSetup.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmCodeSetup.StartPosition = FormStartPosition.CenterScreen;
                chFrmCodeSetup.MdiParent = this;
                chFrmCodeSetup.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmCodeSetup.BringToFront();
                chFrmCodeSetup.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuShiftAllocation_Click(object sender, EventArgs e)
        {
            if (chFrmShiftAllocation.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmShiftAllocation = new frmShiftAllocation();
                chFrmShiftAllocation.MaximizeBox = false;
                chFrmShiftAllocation.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmShiftAllocation.StartPosition = FormStartPosition.CenterScreen;
                chFrmCodeSetup.MdiParent = this;
                chFrmShiftAllocation.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmShiftAllocation.BringToFront();
                chFrmShiftAllocation.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuSalary_Click(object sender, EventArgs e)
        {
            if (chFrmSalary.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmSalary = new FrmSalary();
                chFrmSalary.MaximizeBox = false;
                chFrmSalary.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmSalary.StartPosition = FormStartPosition.CenterScreen;
                chFrmSalary.MdiParent = this;
                chFrmSalary.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmSalary.BringToFront();
                chFrmSalary.WindowState = FormWindowState.Normal;
            }
        }

        
        private void mnuSubConRFQ_Click(object sender, EventArgs e)
        {
            if (chFrmSubConRFQ.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmSubConRFQ = new frmSubConRFQ();
                chFrmSubConRFQ.MaximizeBox = false;
                chFrmSubConRFQ.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmSubConRFQ.StartPosition = FormStartPosition.CenterScreen;
                chFrmSubConRFQ.MdiParent = this;
                chFrmSubConRFQ.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmSubConRFQ.BringToFront();
                chFrmSubConRFQ.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuEnquiryItem_Click(object sender, EventArgs e)
        {
            if (chFrmItemMaster.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmEnquiryItem = new FrmEnquiryItem();
                chFrmEnquiryItem.MaximizeBox = false;
                chFrmEnquiryItem.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmEnquiryItem.StartPosition = FormStartPosition.CenterScreen;
                chFrmEnquiryItem.MdiParent = this;
                chFrmEnquiryItem.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmEnquiryItem.BringToFront();
                chFrmEnquiryItem.WindowState = FormWindowState.Normal;
            }
        }

        private void inwardInspecionParametersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (chInwardInspectionParameters.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chInwardInspectionParameters = new FrmInwardInspectionParams();
                chInwardInspectionParameters.MaximizeBox = false;
                chInwardInspectionParameters.FormBorderStyle = FormBorderStyle.FixedDialog;
                chInwardInspectionParameters.StartPosition = FormStartPosition.CenterScreen;
                chInwardInspectionParameters.MdiParent = this;
                chInwardInspectionParameters.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chInwardInspectionParameters.BringToFront();
                chInwardInspectionParameters.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuInwardInspection_Click(object sender, EventArgs e)
        {
            if (chFrmInwardInspection.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmInwardInspection = new frmInwardInspection();
                chFrmInwardInspection.MaximizeBox = false;
                chFrmInwardInspection.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmInwardInspection.StartPosition = FormStartPosition.CenterScreen;
                chFrmInwardInspection.MdiParent = this;
                chFrmInwardInspection.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmInwardInspection.BringToFront();
                chFrmInwardInspection.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuProjects_Click(object sender, EventArgs e)
        {
            if (chFrmProjects.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmProjects = new FrmProjects();
                chFrmProjects.MaximizeBox = false;
                chFrmProjects.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmProjects.StartPosition = FormStartPosition.CenterScreen;
                chFrmProjects.MdiParent = this;
                chFrmProjects.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmProjects.BringToFront();
                chFrmProjects.WindowState = FormWindowState.Normal;
            }

        }

        private void mnuPurchaseIndent_Click(object sender, EventArgs e)
        {
            if (chFrmPurchaseIndent.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmPurchaseIndent = new frmPurchaseIndent();
                chFrmPurchaseIndent.MaximizeBox = false;
                chFrmPurchaseIndent.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmPurchaseIndent.StartPosition = FormStartPosition.CenterScreen;
                chFrmPurchaseIndent.MdiParent = this;
                chFrmPurchaseIndent.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmPurchaseIndent.BringToFront();
                chFrmPurchaseIndent.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuSubConQuote_Click(object sender, EventArgs e)
        {
            if (chFSubConQuotation.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFSubConQuotation = new frmSubConQuotation();
                chFSubConQuotation.MaximizeBox = false;
                chFSubConQuotation.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFSubConQuotation.StartPosition = FormStartPosition.CenterScreen;
                chFSubConQuotation.MdiParent = this;
                chFSubConQuotation.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFSubConQuotation.BringToFront();
                chFSubConQuotation.WindowState = FormWindowState.Normal;
            }

        }
        private void mnuRootCardPlanning_Click(object sender, EventArgs e)
        {
            if (chFrmRouteCardPlanning.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmRouteCardPlanning = new frmRouteCardPlanning();
                chFrmRouteCardPlanning.MaximizeBox = false;
                chFrmRouteCardPlanning.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmRouteCardPlanning.StartPosition = FormStartPosition.CenterScreen;
                chFrmRouteCardPlanning.MdiParent = this;
                chFrmRouteCardPlanning.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmRouteCardPlanning.BringToFront();
                chFrmRouteCardPlanning.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuRootCardGeneration_Click(object sender, EventArgs e)
        {
            if (chfrmRootCardView.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmRootCardView = new frmRootCardView();
                chfrmRootCardView.MaximizeBox = false;
                chfrmRootCardView.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmRootCardView.StartPosition = FormStartPosition.CenterScreen;
                chfrmRootCardView.MdiParent = this;
                chfrmRootCardView.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chfrmRootCardView.BringToFront();
                chfrmRootCardView.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuProductionPlanningControl_Click(object sender, EventArgs e)
        {
            if (chFrmRootCardGeneration.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmRootCardGeneration = new frmRootCardGeneration();
                chFrmRootCardGeneration.MaximizeBox = false;
                chFrmRootCardGeneration.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmRootCardGeneration.StartPosition = FormStartPosition.CenterScreen;
                chFrmRootCardGeneration.MdiParent = this;
                chFrmRootCardGeneration.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmRootCardGeneration.BringToFront();
                chFrmRootCardGeneration.WindowState = FormWindowState.Normal;
            }

        }
        private void mnuMaster_Click(object sender, EventArgs e)
        {

        }

        private void mnuUserStatus_Click(object sender, EventArgs e)
        {
            if (ChfrmOnlineUsers.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                ChfrmOnlineUsers = new Forms.FrmOnlineUsers();
                ChfrmOnlineUsers.MaximizeBox = false;
                ChfrmOnlineUsers.FormBorderStyle = FormBorderStyle.FixedDialog;
                ChfrmOnlineUsers.StartPosition = FormStartPosition.CenterScreen;
                ChfrmOnlineUsers.MdiParent = this;
                ChfrmOnlineUsers.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                ChfrmOnlineUsers.BringToFront();
                ChfrmOnlineUsers.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuGeneral_Click(object sender, EventArgs e)
        {

        }

        private void mnuInventory_Click(object sender, EventArgs e)
        {

        }

        private void mnuHumanResource_Click(object sender, EventArgs e)
        {

        }

        private void issueOfMaterialsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Redirected to open FrmProdMaterialIssue (correct form with Route Card, WO, Expected FG)
            // Legacy frmIssueOfMaterials deprecated (had incorrect FT-LOT/FT-PartCode fields)
            try
            {
                this.Cursor = Cursors.WaitCursor;
                FrmProdMaterialIssue frm = new FrmProdMaterialIssue();
                frm.MaximizeBox = false;
                frm.FormBorderStyle = FormBorderStyle.FixedDialog;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.ShowDialog();
                this.Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Cursor = Cursors.Default;
            }
        }

        private void mnuRouteCardTemplate_Click(object sender, EventArgs e)
        {

        }

        private void mnuSubConInwardInspection_Click(object sender, EventArgs e)
        {
            if (chFrmSubConInwardInspection.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmSubConInwardInspection = new frmSubConInwardInspection();
                chFrmSubConInwardInspection.MaximizeBox = false;
                chFrmSubConInwardInspection.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmSubConInwardInspection.StartPosition = FormStartPosition.CenterScreen;
                chFrmSubConInwardInspection.MdiParent = this;
                chFrmSubConInwardInspection.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmSubConInwardInspection.BringToFront();
                chFrmSubConInwardInspection.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuTermsAndConditions_Click(object sender, EventArgs e)
        {
            if (chFrmTermsAndConditions.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmTermsAndConditions = new FrmTermsAndConditions();
                chFrmTermsAndConditions.MaximizeBox = false;
                chFrmTermsAndConditions.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmTermsAndConditions.StartPosition = FormStartPosition.CenterScreen;
                chFrmTermsAndConditions.MdiParent = this;
                chFrmTermsAndConditions.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmTermsAndConditions.BringToFront();
                chFrmTermsAndConditions.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuDepartment_Click(object sender, EventArgs e)
        {
            if (chFrmDepartment.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmDepartment = new frmDepartment();
                chFrmDepartment.MaximizeBox = false;
                chFrmDepartment.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmDepartment.StartPosition = FormStartPosition.CenterScreen;
                chFrmDepartment.MdiParent = this;
                chFrmDepartment.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmDepartment.BringToFront();
                chFrmDepartment.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuInstrumentCalibration_Click(object sender, EventArgs e)
        {
            if (chFrmInstrumentCalibration.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmInstrumentCalibration = new frmInstrumentCalibration();
                chFrmInstrumentCalibration.MaximizeBox = false;
                chFrmInstrumentCalibration.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmInstrumentCalibration.StartPosition = FormStartPosition.CenterScreen;
                chFrmInstrumentCalibration.MdiParent = this;
                chFrmInstrumentCalibration.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmInstrumentCalibration.BringToFront();
                chFrmInstrumentCalibration.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuInstrumentList_Click(object sender, EventArgs e)
        {
            if (chFrmInstrumentList.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmInstrumentList = new FrmInstrumentList();
                chFrmInstrumentList.MaximizeBox = false;
                chFrmInstrumentList.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmInstrumentList.StartPosition = FormStartPosition.CenterScreen;
                chFrmInstrumentList.MdiParent = this;
                chFrmInstrumentList.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmInstrumentList.BringToFront();
                chFrmInstrumentList.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuInstrumentType_Click(object sender, EventArgs e)
        {
            if (chFrmInstrumentType.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmInstrumentType = new frmInstrumentType();
                chFrmInstrumentType.MaximizeBox = false;
                chFrmInstrumentType.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmInstrumentType.StartPosition = FormStartPosition.CenterScreen;
                chFrmInstrumentType.MdiParent = this;
                chFrmInstrumentType.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmInstrumentType.BringToFront();
                chFrmInstrumentType.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuMailApprovalRequestReport_Click(object sender, EventArgs e)
        {
             if (chFrmMailApprovalRequest.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmMailApprovalRequest = new FrmMailApprovalRequest();
                chFrmMailApprovalRequest.MaximizeBox = false;
                chFrmMailApprovalRequest.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmMailApprovalRequest.StartPosition = FormStartPosition.CenterScreen;
                chFrmMailApprovalRequest.MdiParent = this;
                chFrmMailApprovalRequest.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmMailApprovalRequest.BringToFront();
                chFrmMailApprovalRequest.WindowState = FormWindowState.Normal;
            }
        }



       
      

        private void resumeManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
            if (chfrmResumeMangement.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmResumeMangement = new frmResumeMangement();
                chfrmResumeMangement.MaximizeBox = false;
                chfrmResumeMangement.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmResumeMangement.StartPosition = FormStartPosition.CenterScreen;
                chfrmResumeMangement.MdiParent = this;
                chfrmResumeMangement.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
             }
      
            else
            {
                chfrmResumeMangement.BringToFront();
                chfrmResumeMangement.WindowState = FormWindowState.Normal;
            }

        }

        private void oHiringCriteriaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (chfrmHiringCriteria.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmHiringCriteria = new frmHiringCriteria();
                chfrmHiringCriteria.MaximizeBox = false;
                chfrmHiringCriteria.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmHiringCriteria.StartPosition = FormStartPosition.CenterScreen;
                chfrmHiringCriteria.MdiParent = this;
                chfrmHiringCriteria.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chfrmHiringCriteria.BringToFront();
                chfrmHiringCriteria.WindowState = FormWindowState.Normal;
            }
        }

        private void interiewQuestionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (chfrmInterviewQuestions.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmInterviewQuestions = new frmInterviewQuestions();
                chfrmInterviewQuestions.MaximizeBox = false;
                chfrmInterviewQuestions.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmInterviewQuestions.StartPosition = FormStartPosition.CenterScreen;
                chfrmInterviewQuestions.MdiParent = this;
                chfrmInterviewQuestions.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chfrmInterviewQuestions.BringToFront();
                chfrmInterviewQuestions.WindowState = FormWindowState.Normal;
            }
        }

        private void leaveTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (chfrmInterviewQuestions.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmLeaveType = new frmLeaveType();
                chfrmLeaveType.MaximizeBox = false;
                chfrmLeaveType.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmLeaveType.StartPosition = FormStartPosition.CenterScreen;
                chfrmLeaveType.MdiParent = this;
                chfrmLeaveType.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chfrmLeaveType.BringToFront();
                chfrmLeaveType.WindowState = FormWindowState.Normal;
            }
        }

        private void skillTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (chfrmSkillType.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmSkillType = new frmSkillType();
                chfrmSkillType.MaximizeBox = false;
                chfrmSkillType.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmSkillType.StartPosition = FormStartPosition.CenterScreen;
                chfrmSkillType.MdiParent = this;
                chfrmSkillType.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chfrmSkillType.BringToFront();
                chfrmSkillType.WindowState = FormWindowState.Normal;
            }

        }

        private void skillMatrixToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (chfrmSkillType.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmSkillMatrix = new frmSkillMatrix();
                chfrmSkillMatrix.MaximizeBox = false;
                chfrmSkillMatrix.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmSkillMatrix.StartPosition = FormStartPosition.CenterScreen;
                chfrmSkillMatrix.MdiParent = this;
                chfrmSkillMatrix.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chfrmSkillMatrix.BringToFront();
                chfrmSkillMatrix.WindowState = FormWindowState.Normal;
            }
        }

        private void skillMatrixListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (chfrmSkillType.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmSkillMatrixLIst = new FrmSkillMatrixLIst();
                chFrmSkillMatrixLIst.MaximizeBox = false;
                chFrmSkillMatrixLIst.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmSkillMatrixLIst.StartPosition = FormStartPosition.CenterScreen;
                chFrmSkillMatrixLIst.MdiParent = this;
                chFrmSkillMatrixLIst.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chFrmSkillMatrixLIst.BringToFront();
                chFrmSkillMatrixLIst.WindowState = FormWindowState.Normal;
            }
        }

       

        private void instructionsForOPToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (chfrmSkillType.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmOPInstructions = new frmOPInstructions();
                chfrmOPInstructions.MaximizeBox = false;
                chfrmOPInstructions.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmOPInstructions.StartPosition = FormStartPosition.CenterScreen;
                chfrmOPInstructions.MdiParent = this;
                chfrmOPInstructions.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chfrmOPInstructions.BringToFront();
                chfrmOPInstructions.WindowState = FormWindowState.Normal;
            }
        }

        private void routeCardTemplateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (chfrmSkillType.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmRouteCardTemplate = new frmRouteCardTemplate();
                chFrmRouteCardTemplate.MaximizeBox = false;
                chFrmRouteCardTemplate.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmRouteCardTemplate.StartPosition = FormStartPosition.CenterScreen;
                chFrmRouteCardTemplate.MdiParent = this;
                chFrmRouteCardTemplate.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chFrmRouteCardTemplate.BringToFront();
                chFrmRouteCardTemplate.WindowState = FormWindowState.Normal;
            }
        }

        private void leavefromToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (chfrmSkillType.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmLeaveFrom = new frmLeaveFrom();
                chfrmLeaveFrom.MaximizeBox = false;
                chfrmLeaveFrom.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmLeaveFrom.StartPosition = FormStartPosition.CenterScreen;
                chfrmLeaveFrom.MdiParent = this;
                chfrmLeaveFrom.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chfrmLeaveFrom.BringToFront();
                chfrmLeaveFrom.WindowState = FormWindowState.Normal;
            }

        }

        frmServices chkfrmServices = new frmServices();
        private void mnuServices_Click(object sender, EventArgs e)
        {
            if (chkfrmServices.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chkfrmServices = new frmServices();
                chkfrmServices.MaximizeBox = false;
                chkfrmServices.FormBorderStyle = FormBorderStyle.FixedDialog;
                chkfrmServices.StartPosition = FormStartPosition.CenterScreen;
                chkfrmServices.MdiParent = this;
                chkfrmServices.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chkfrmServices.BringToFront();
                chkfrmServices.WindowState = FormWindowState.Normal;
            }
        }

        FrmServicePO chkfrmServicePO = new FrmServicePO();
        private void mnuServicePO_Click(object sender, EventArgs e)
        {
            if (chkfrmServicePO.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chkfrmServicePO = new FrmServicePO();
                chkfrmServicePO.MaximizeBox = false;
                chkfrmServicePO.FormBorderStyle = FormBorderStyle.FixedDialog;
                chkfrmServicePO.StartPosition = FormStartPosition.CenterScreen;
                chkfrmServicePO.MdiParent = this;
                chkfrmServicePO.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chkfrmServicePO.BringToFront();
                chkfrmServicePO.WindowState = FormWindowState.Normal;
            }
        }

        frmServiceQuotation chkfrmServiceQuotation = new frmServiceQuotation();
        private void mnuServiceQuote_Click(object sender, EventArgs e)
        {
            if (chkfrmServiceQuotation.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chkfrmServiceQuotation = new frmServiceQuotation();
                chkfrmServiceQuotation.MaximizeBox = false;
                chkfrmServiceQuotation.FormBorderStyle = FormBorderStyle.FixedDialog;
                chkfrmServiceQuotation.StartPosition = FormStartPosition.CenterScreen;
                chkfrmServiceQuotation.MdiParent = this;
                chkfrmServiceQuotation.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chkfrmServiceQuotation.BringToFront();
                chkfrmServiceQuotation.WindowState = FormWindowState.Normal;
            }
        }

        FrmServiceBills chFrmServiceBill = new FrmServiceBills();
        private void mnuSeriveBillsInward_Click(object sender, EventArgs e)
        {
            Variabl.gServiceBillsIn = true;
            if (chFrmServiceBill.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmServiceBill = new FrmServiceBills();
                chFrmServiceBill.MaximizeBox = false;
                chFrmServiceBill.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmServiceBill.StartPosition = FormStartPosition.CenterScreen;
                chFrmServiceBill.MdiParent = this;
                chFrmServiceBill.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chFrmServiceBill.BringToFront();
                chFrmServiceBill.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuReports_Click(object sender, EventArgs e)
        {

        }

        FrmSpecialPermission chfrmSpecialPermission = new FrmSpecialPermission();
        private void specialPermissionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (chfrmSpecialPermission.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmSpecialPermission = new FrmSpecialPermission();
                chfrmSpecialPermission.MaximizeBox = false;
                chfrmSpecialPermission.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmSpecialPermission.StartPosition = FormStartPosition.CenterScreen;
                chfrmSpecialPermission.MdiParent = this;
                chfrmSpecialPermission.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chfrmSpecialPermission.BringToFront();
                chfrmSpecialPermission.WindowState = FormWindowState.Normal;
            }
        }

        private void productionToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void pPCConfigaretionToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void mnuQC_Click(object sender, EventArgs e)
        {

        }

        private void mnuLabour_Click(object sender, EventArgs e)
        {

        }

        private void hSNCodeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (chfrmHSN_Number.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmHSN_Number = new frmHSN_Number();
                chfrmHSN_Number.MaximizeBox = false;
                chfrmHSN_Number.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmHSN_Number.StartPosition = FormStartPosition.CenterScreen;
                chfrmHSN_Number.MdiParent = this;
                chfrmHSN_Number.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chfrmHSN_Number.BringToFront();
                chfrmHSN_Number.WindowState = FormWindowState.Normal;
            }
        }

        private void finishedMaterialsSCNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (chfrmSCNforFinishedMaterials.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmSCNforFinishedMaterials = new frmSCNforFinishedMaterials();
                chfrmSCNforFinishedMaterials.MaximizeBox = false;
                chfrmSCNforFinishedMaterials.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmSCNforFinishedMaterials.StartPosition = FormStartPosition.CenterScreen;
                chfrmSCNforFinishedMaterials.MdiParent = this;
                chfrmSCNforFinishedMaterials.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chfrmSCNforFinishedMaterials.BringToFront();
                chfrmSCNforFinishedMaterials.WindowState = FormWindowState.Normal;
            }
        }

        private void recieptOfProducedMaterialsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void rootCardToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void mnuGeneralReports_Click(object sender, EventArgs e)
        {

        }

        private void machinesStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ChFrmMachinesReports.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                ChFrmMachinesReports = new FrmMachinesReports();
                ChFrmMachinesReports.MaximizeBox = false;
                ChFrmMachinesReports.FormBorderStyle = FormBorderStyle.FixedDialog;
                ChFrmMachinesReports.StartPosition = FormStartPosition.CenterScreen;
                ChFrmMachinesReports.MdiParent = this;
                ChFrmMachinesReports.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                ChFrmMachinesReports.BringToFront();
                ChFrmMachinesReports.WindowState = FormWindowState.Normal;
            }
        }

        private void pPCConfigaretionToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (ChfrmRCDepartment.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                ChfrmRCDepartment = new frmRCDepartment();
                ChfrmRCDepartment.MaximizeBox = false;
                ChfrmRCDepartment.FormBorderStyle = FormBorderStyle.FixedDialog;
                ChfrmRCDepartment.StartPosition = FormStartPosition.CenterScreen;
                ChfrmRCDepartment.MdiParent = this;
                ChfrmRCDepartment.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                ChfrmRCDepartment.BringToFront();
                ChfrmRCDepartment.WindowState = FormWindowState.Normal;
            }
        }

        private void rawMaterialSpecificationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (chfrmMasterforRawMaterials.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmMasterforRawMaterials = new frmMasterforRawMaterials();
                chfrmMasterforRawMaterials.MaximizeBox = false;
                chfrmMasterforRawMaterials.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmMasterforRawMaterials.StartPosition = FormStartPosition.CenterScreen;
                chfrmMasterforRawMaterials.MdiParent = this;
                chfrmMasterforRawMaterials.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chfrmMasterforRawMaterials.BringToFront();
                chfrmMasterforRawMaterials.WindowState = FormWindowState.Normal;
            }
        }

        private void pPCConfigarationToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void inProcessInspectionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ChfrmInProcessInspection.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                ChfrmInProcessInspection = new FrmIn_ProcessInspection();
                ChfrmInProcessInspection.MaximizeBox = false;
                ChfrmInProcessInspection.FormBorderStyle = FormBorderStyle.FixedDialog;
                ChfrmInProcessInspection.StartPosition = FormStartPosition.CenterScreen;
                ChfrmInProcessInspection.MdiParent = this;
                ChfrmInProcessInspection.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                ChfrmInProcessInspection.BringToFront();
                ChfrmInProcessInspection.WindowState = FormWindowState.Normal;
            }

        }

        private void inProcessInspectionToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (ChfrmInProcessInspection.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                ChfrmInProcessInspection = new FrmIn_ProcessInspection();
                ChfrmInProcessInspection.MaximizeBox = false;
                ChfrmInProcessInspection.FormBorderStyle = FormBorderStyle.FixedDialog;
                ChfrmInProcessInspection.StartPosition = FormStartPosition.CenterScreen;
                ChfrmInProcessInspection.MdiParent = this;
                ChfrmInProcessInspection.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                ChfrmInProcessInspection.BringToFront();
                ChfrmInProcessInspection.WindowState = FormWindowState.Normal;
            }
        }

        private void outsourcingIndentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ChfrmOutsourcingIndent.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                ChfrmOutsourcingIndent = new frmOutsourcingIndent();
                ChfrmOutsourcingIndent.MaximizeBox = false;
                ChfrmOutsourcingIndent.FormBorderStyle = FormBorderStyle.FixedDialog;
                ChfrmOutsourcingIndent.StartPosition = FormStartPosition.CenterScreen;
                ChfrmOutsourcingIndent.MdiParent = this;
                ChfrmOutsourcingIndent.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                ChfrmOutsourcingIndent.BringToFront();
                ChfrmOutsourcingIndent.WindowState = FormWindowState.Normal;
            }
        }

        private void currencyRateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (chfrmCurrencyConversion.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmCurrencyConversion = new FrmCurrencyConversion();
                chfrmCurrencyConversion.MaximizeBox = false;
                chfrmCurrencyConversion.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmCurrencyConversion.StartPosition = FormStartPosition.CenterScreen;
                chfrmCurrencyConversion.MdiParent = this;
                chfrmCurrencyConversion.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chfrmCurrencyConversion.BringToFront();
                chfrmCurrencyConversion.WindowState = FormWindowState.Normal;
            }
        }

        private void serviceIndentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (chfrmServiceIndent.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmServiceIndent = new frmServiceIndent();
                chfrmServiceIndent.MaximizeBox = false;
                chfrmServiceIndent.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmServiceIndent.StartPosition = FormStartPosition.CenterScreen;
                chfrmServiceIndent.MdiParent = this;
                chfrmServiceIndent.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chfrmServiceIndent.BringToFront();
                chfrmServiceIndent.WindowState = FormWindowState.Normal;
            }
        }

        private void serviceRFQToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (chfrmServiceRFQ.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmServiceRFQ = new frmServiceRFQ();
                chfrmServiceRFQ.MaximizeBox = false;
                chfrmServiceRFQ.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmServiceRFQ.StartPosition = FormStartPosition.CenterScreen;
                chfrmServiceRFQ.MdiParent = this;
                chfrmServiceRFQ.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chfrmServiceRFQ.BringToFront();
                chfrmServiceRFQ.WindowState = FormWindowState.Normal;
            }
        }
        
        private void serviceQuotattionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (chfrmServiceQuotation.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmServiceQuotation = new frmServiceQuotation();
                chfrmServiceQuotation.MaximizeBox = false;
                chfrmServiceQuotation.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmServiceQuotation.StartPosition = FormStartPosition.CenterScreen;
                chfrmServiceQuotation.MdiParent = this;
                chfrmServiceQuotation.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chfrmServiceQuotation.BringToFront();
                chfrmServiceQuotation.WindowState = FormWindowState.Normal;
            }
        }

        private void serviceGRNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (chfrmServiceGRN.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmServiceGRN = new frmServiceGRN();
                chfrmServiceGRN.MaximizeBox = false;
                chfrmServiceGRN.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmServiceGRN.StartPosition = FormStartPosition.CenterScreen;
                chfrmServiceGRN.MdiParent = this;
                chfrmServiceGRN.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chfrmServiceGRN.BringToFront();
                chfrmServiceGRN.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuAdvanceLicense_Click(object sender, EventArgs e)
        {
            if (chfrmAdvanceLicense.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmAdvanceLicense = new frmAdvanceLicense();
                chfrmAdvanceLicense.MaximizeBox = false;
                chfrmAdvanceLicense.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmAdvanceLicense.StartPosition = FormStartPosition.CenterScreen;
                chfrmAdvanceLicense.MdiParent = this;
                chfrmAdvanceLicense.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chfrmAdvanceLicense.BringToFront();
                chfrmAdvanceLicense.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuServiceBills_Click_1(object sender, EventArgs e)
        {

        }

        private Timer _shutdownTimer;
        private DateTime? CloseTime = null;


        private void InitializeShutdownChecker()
        {
            _shutdownTimer = new Timer();
            _shutdownTimer.Interval = 5000; // Check every 5 seconds
            _shutdownTimer.Tick += CheckForShutdownCommand;
            _shutdownTimer.Start();
        }

        private void CheckForShutdownCommand(object sender, EventArgs e)
        {
            string shutdownFilePath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Close\\ShutDown.txt"; // Path to the shared file

            try
            {
                if (File.Exists(shutdownFilePath))
                {
                    string fileContent = File.ReadAllText(shutdownFilePath).Trim();

                    // Check if content is a valid number
                    if (fileContent!=null | fileContent !="")
                    {
                        // Calculate the shutdown time only if not already set

                        CloseTime = DateTime.Now.AddMinutes(Convert.ToInt32(fileContent));
                        MessageBox.Show("The application will close in {shutdownMinutes} minutes. Please save unsaved data", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }

                    // Check if it's time to close the application
                    if (DateTime.Now >= CloseTime)
                    {
                        ForceCloseApplication();
                    }
                }
                
            }
            catch (Exception ex)
            {
                // Handle any exceptions (e.g., file access issues)
                Console.WriteLine($"Error checking shutdown file: {ex.Message}");
            }
        }


        private void ForceCloseApplication()
        {
            MessageBox.Show("The application is closing now.", "Shutdown", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            Application.Exit();

            // Optionally force close (if necessary)
            Environment.Exit(0);
        }

        private void mnuToolCribIssue_Click(object sender, EventArgs e)
        {
            if (chFrmToolCribIssue.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chFrmToolCribIssue = new FrmToolCribIssue();
                chFrmToolCribIssue.MaximizeBox = false;
                chFrmToolCribIssue.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmToolCribIssue.StartPosition = FormStartPosition.CenterScreen;
                chFrmToolCribIssue.MdiParent = this;
                chFrmToolCribIssue.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chFrmToolCribIssue.BringToFront();
                chFrmToolCribIssue.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuUpdateRC_Click(object sender, EventArgs e)
        {
            if (chfrmUpdateRC.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmUpdateRC = new frmUpdateRC();
                chfrmUpdateRC.MaximizeBox = false;
                chfrmUpdateRC.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmUpdateRC.StartPosition = FormStartPosition.CenterScreen;
                chfrmUpdateRC.MdiParent = this;
                chfrmUpdateRC.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }
            else
            {
                chfrmUpdateRC.BringToFront();
                chfrmUpdateRC.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuReportGeneral_Click(object sender, EventArgs e)
        {
            if (chfrmLedgerReport.Visible == false)
            {
                this.Cursor = Cursors.WaitCursor;
                chfrmLedgerReport = new frmLedgerReport();
                chfrmLedgerReport.MaximizeBox = false;
                chfrmLedgerReport.FormBorderStyle = FormBorderStyle.FixedDialog;
                chfrmLedgerReport.StartPosition = FormStartPosition.CenterScreen;
                chfrmLedgerReport.MdiParent = this;
                chfrmLedgerReport.Show();
                //this.TopMost = true;
                this.Cursor = Cursors.Default;
            }

            else
            {
                chfrmLedgerReport.BringToFront();
                chfrmLedgerReport.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuProdMaterialIssue_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                FrmProdMaterialIssue frm = new FrmProdMaterialIssue();
                frm.MaximizeBox = false;
                frm.FormBorderStyle = FormBorderStyle.FixedDialog;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.ShowDialog();
                this.Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Cursor = Cursors.Default;
            }
        }

        private void mnuProdFGReturn_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                FrmProdFGReturn frm = new FrmProdFGReturn();
                frm.MaximizeBox = false;
                frm.FormBorderStyle = FormBorderStyle.FixedDialog;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.ShowDialog();
                this.Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Cursor = Cursors.Default;
            }
        }
    }
}

