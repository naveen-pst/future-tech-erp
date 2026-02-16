using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace eTrans.Modules
{
    class Variabl
    {
        //===========================================================
        //Usage      :   Id's for Payment or Receipt Or AdvanceAdjustments
        //Table      :   FundFlow
        //Screens    :   frmPayments / frmReceipts / frmAdvAjust

        public const float LOCALE_SSHORTDATE = 0x1F; // for Date Format changes

        //FUNDTRANS.P_R_A
        public const int P_R_A_PAYMENT = 1; //Towards Payments
        public const int P_R_A_RECEIPT = 2; //Towards Receipts
        public const int P_R_A_ADVADJT = 3; //Towards Advance Adjustments

        //FUNDTRANS.P_R_A_TYPE
        public const int P_R_A_TYPE_NULL = 0;
        public const int P_R_A_TYPE_AGST_AUTO = 1; //Against Bills-Automatic
        public const int P_R_A_TYPE_AGST_BILL = 2; //Against Bills-By-Bills
        public const int P_R_A_TYPE_OPEN_BAL = 3; //Against Opening Balance
        public const int P_R_A_TYPE_ADVN_PAY = 4; //Towards Advance-Payments
        public const int P_R_A_TYPE_ADVN_RCPT = 5; //Towards Advance-Receipts

        //FUNDTRANS.P_R_A_SRC_DST
        public const int P_R_A_SRC_DST_NULL = 0;
        public const int P_R_A_SRC_DST_BANK = 1; //To/From Bank
        public const int P_R_A_SRC_DST_CASH = 2; //To/From Cash
        public const int P_R_A_SRC_DST_AUTO = 3; //To/From Auto
        public const int P_R_A_SRC_DST_BILL = 4; //To/From Bills

        //===========================================================

        //===========================================================
        //Usage      :   Id's for Screen Purpose Only
        //Table      :
        //Screens    :   frmPayments / frmReceipts

        public const string STR_P_R_TYPE_AGST_AUTO = "Automatic Selection";
        public const string STR_P_R_TYPE_AGST_BILL = "Manual Selection";
        public const string STR_P_R_TYPE_OPEN_BAL = "Opening Balance";
        public const string STR_P_R_TYPE_ADVANCE_PAY = "Pay - Advance";
        public const string STR_P_R_TYPE_ADVANCE_RCPT = "Receive - Advance";

        public const string STR_OPEN_BAL = "Opening Balance";
        public const string STR_ADVN_BAL = "Advance Balance";
        public const string STR_BILL_BAL = "All Bill Balance";
        //===========================================================


        //===========================================================
        //Usage      :   Identify the Expense Types
        //Table      :   FundFlow / Expense
        //Screens    :   frmPayments / frmReceipts / frmAdvAjust / Expense

        public const int EXP_ID_SAL = 1;
        public const int EXP_ID_SALADV = 2;
        public const int EXP_ID_PURCH = 3;
        public const int EXP_ID_SUBCON = 4;
        public const int EXP_ID_SERVICEINV = 5;
        public const int EXP_ID_NULL = 0;
        //===========================================================

        //===========================================================
        //Usage      :   Identify the Income Types
        //Table      :   FundFlow / Income
        //Screens    :   frmPayments / frmReceipts / frmAdvAjust / Income

        public const int INC_ID_SALES_MFG = 1;
        public const int INC_ID_SALES_LAB = 2;
        public const int INC_ID_SERVICE_OUTGOING = 3;
        public const int INC_ID_NULL = 0;
        //===========================================================

        //===========================================================
        //Usage      :   Identify the Salary Print Types
        //Table      :   SalaryPrint
        //Screens    :   frmSalHeads / frmSalary
        public const int SAL_TYPE_GEN = 1;
        public const int SAL_TYPE_EAR = 2;
        public const int SAL_TYPE_DED = 3;
        public const int TICK_COL = 3;
        //===========================================================

        public const bool FILE_CORR_ENABLE = true;
        public const int FILE_CORR_TOP = 1450;
        public const int FILE_CORR_LEFT = 3250;


        public const string AREtype1 = "A.R.E.3";
        public const string AREtype2 = "A.R. 3-A";
        public const string AREtype3 = "A.R.E. 1";
        public const string AREtype4 = "A.R. 1-A";

        public static int LOG_ID;  
        public static int gCustomerCode;
        public static int gVendorCode;
        public static string gViewValue;
        public static string gFinacialyear;
        public static int gCompanyId;
        public static string gViewForm;
        public static string gCompanyName;
        public static bool gIdSelection;
        public static int gUserId;
        public static string gUserName;
        public static Int32 gUserType;
        public static string gPrintValue;
        public static string gFormNameView;
        public static string gColourNonColourView;
        public static string gRawConsumableView;
        public static string gPrintId;
        public static string gTopTypeView;
        public static string gFormType;
        public static string gPassword;
        public static string gItemId;
        public static string gBatchNo;

        public static bool gAssignToEnquiryItemSub;  //To mention whether it should be assingned to EnquiryItemSub
        public static string gCodeSetup;  //1-Add Unit, 2-Add Freight
        public static string gReportDetails;
        public static string gSystemName;
        public static string gIPAddress;        
        public static string gBoardSlNo;
        public static string gModelNo;
        public const int gEXP_ID_SAL = 1;
        public const int gEXP_ID_SALADV = 2;
        public static int gDcInvoiceID;
        public static int gC_FORMVAL;
        public static string gC_InvoiceNo;
        public static bool gIs1DCto1Inv_MFGSALES;
        public static bool gIs1DCto1Inv_LABOUR;
        public static bool gIs1DCto1Inv_SUBCON;
        public static string gpr_table;
        public static string gdcRinvRpo;
        public static DateTime gFromDate;
        public static DateTime gToDate;
        public static string gSCriteria;
        public static double gRoundedAmount;
        public static int gEmpId;
        public static string gEmpName;
        public static string gInvNo;
        public static string gViewValueInvNo;
        public static bool gServiceBillsIn; //Used to determine whether service bill is inwards
        public static int EXCISE_INV_PRINT;
        public static int gCustId;  // Used in Proforma Inv screen
        public static string gPOId;  // Used to Pass selected POId from Podetails screen to Proforma Inv Screen

        public static int gPOIdForGRN;

        public string  result;
        public static string cmbVendor;  //for debit credit
        public static string InvNo;    //for debit credit
        public static string gAssemby;

        // Following variable is used to determine from which form frmItem is opened. Data will be saved accordingly
        // If it is opened from frmAddItems Data will be saved to temporary talble Jagannath 05/03/2019
        public static string gItemOpenedFrom;  


        //public static bool gGridAddOrUpdate;
        //===========================================================

        //===========================================================
        //for debit credit note---- By pavan

        public static int gload;  //when the form is loaded from purchase path

        public static int VendId;
        public static int InvId;
        public static int ItemId;
  

        //for debit credit note---- By pavan end



        


        public int Id { get; set; }
        public string Name { get; set; }
        //===========================================================

        //===========================================================
        //Usage      :   generating Sales Enquiry Details
        //Table      :   EnquirySales / EnquirySalesSub
        //Screens    :   frmSalesEnquiry/ frmSalesEnquiryGridDetails
        //public static int gGridRowItemId;
        public static int gYearlyQty;
        public static int gBatchQty;
        public static int gSalesEnquiryItemId;
        public static int gSalesEnquiryId;
        public static string gRefEnquiryNo;
        public static int gRefCustEnqNo;
        //public static int gGridRowIdForUpdate;
        public static string gPartType;
        public static bool gFeasibility;
        public static int gGridSlNo;
        public static int gSalesEnquiryAssyId;
        public static int gSalesEnquiryBOMLevel=0;
        public static int gSalesEnquiryCustId;
        public static double gSalesEnquiryAssyPartUitlQty;
        public static int gItemType;
        public static bool gCallView;  //call view function programatically


        //===========================================================
        //Usage      :   generating Sales Enquiry Feasibility
        //Table      :   MfgPO / MfgPOSub
        //Screens    :   frmSalesEnquiryGridDetails
        public static string gEnquiryFeasibility;
        //public static string gSalesEnquiryId;
        //===========================================================
        //Usage      :   generating Sales Enquiry Customer PO
        //Table      :   MfgPO / MfgPOSub
        //Screens    :   frmMfgPO/ frmMfgPOGridDetails
        public static string gContractReview;
        public static int gQuotationId;
        public static bool gItemMaster;

        ////===========================================================

        ////===========================================================
        ////Usage      :   generating Purchase Enquiry Details for RFQ
        ////Table      :   Purchase Enquiry / Purchase Enquirsub
        ////Screens    :   frmPurchaseRFQ/ frmPurchaseRFQGridDetails
        //public static int gGridRowItemId;
        //public static int gYearlyQty;
        //public static int gBatchQty;
        public static int gPurchaseRfqEnquiryItemId;
        public static int gPurchaseRfqEnquiryId;
        public static int gPGridRowIdForUpdate;
        //public static string gPartType;
       // public static bool gFeasibility;
        public static int gPGridSlNo;
        public static int gPGridSelectedRowIndex;
        
        public static int gPGridQty;
        public static string gpGridUom;
        public static int gPRfqId;
        public static string gPurchaseVendor;
        public static int gVendId;
        public static int gRFQId;
        public static int gRfqId;
        public static int gIndentIdinRFQ;
        public static double gSpecificGravity;

        //Used in frmMBQRates form
        public static int gQuoteType;  // 1. Purchase   2. Subcontract;
        public static int gQuoteId;
        public static int gQuoteItemId;
        public static double gQuoteItemQty;
        //End of Used in frmMBQRates form

        //=======================================//
        ////Usage      :   generating Purchase Indent Details for Indent
        ////Table      :   PurchaseIndent / PurchaseIndent Sub
        ////Screens    :   frmPurchaseIndent/ frmPurchaseIndentGridDetails
        public static int gIndentId;
        public static int gPurchaseIndentId;
        public static int gIndentNo;
        public static int gPurchQuoteId;
        public static int gProjectId;
        public static int gPGridRowItemId;
        public static int gForPartId;
        public static int gForPartNoId;
        public static double MultiRMLength;
        public static double MultiRMWidth;
        public static double MultiRMThickness;
        public static int MultiPartFormId;
        public static double MultiRMWeigth;
        public static bool MultiForPartNoQty;
        public static string gMultiRMSize;
        public static int MultiRMQty;





        //public static int gYearlyQty;
        //public static int gBatchQty; 

        //========================================//

        public static int gInvIdGrid;
        public static int gPurchaseGRNIDItemId;
        public static int gPurchaseGRNIDId;
     
        public static short PurcItemID;

        public static int gGrngridchildPoNo;
        public static int gGrngridchildInvId;
        public static string gGrngridchildDcNo;
        public static int gPurchasePogrnItemId;

        public static int gPoNo;
      
        public static string gDcNo;
        //public static string gPONo;
        //public static string gInvId;
        public static string gGRNNo;
        public static int gPSCN;
        

        public static string tQtyToReciUpdate1;
        //public static int gCustId;
        // Used in Proforma Inv screen
        public static string gPoID;
        public static string gSlDcId;
        //public static string glDcId;
        //public static string glInvId;
        public static string gCustIdDcInvOutgoing;

        public static string gSLCustomer;
        //public static string gPOId;
        public static string gSLC;

        public static string gSalesLabourCustomer;


        //public static int gQuotationId;
        //public static string gDcNo;
        public static string gVendorId;
        //public static string gPoNo;
        //public static string gPONo;
        //public static string gGrnNo;
        //public static string gWorkOrderNo;
        //public static string gInvId;
        public static string gInvNO;
        public static string gDcInvId;
        //public static string gPoId;
        //public static string gInvNo;// Used to Pass selected POId from Podetails screen to Proforma Inv Screen
        //public string result;
        //public static string cmbVendor;  //for debit credit
        //public static string InvNo;    //for debit credit
        public static bool gGridAddOrUpdate;
        public static int gGridRowIdForUpdate;
        public static int gGridRowsCount;
        public static int gGridRowCount;
        public static bool gGridInsertBetweenRows=false;  //Inserting Between Two Rows
        public static int gGridInsertingRowIndex;
        public static string gGridInsertingOPNo;
     
        public static bool gGridAddOrUpdate1;
        //===========================================================

        //===========================================================
        //for debit credit note---- By pavan

        //public static int gload;  //when the form is loaded from purchase path

        //public static int VendId;
        //public static int InvId;
        //public static int ItemId;
        //public static string glDcId;
        //public static string glInvId;
        //public static string gCustIdDcInvOutgoing;


        //for debit credit note---- By pavan end






        //public int Id { get; set; }
        //public string Name { get; set; }
        //===========================================================

        //===========================================================
        //Usage      :   generating Sales Enquiry Details
        //Table      :   EnquirySales / EnquirySalesSub
        //Screens    :   frmSalesEnquiry/ frmSalesEnquiryGridDetails
        public static int gGridRowItemId;
        public static int gInspectionNo;
        public static string gRackNo;
        public static string gSubLocation;



        public static string gItemCategory;  //Used in frmItemAssign and frmSalesEnquiryGridMoreDetials
        public static int gItemRMId;  //Used in frmItemVendor and frmSalesEnquiryGridDetials
        public static string gMachiningHoles;  //Used in frmSalesEnquiryMachiningGridDetails
      
        public static int SaleslItemID;

        public static string gGrngridchildDcId;
      
        public static int gsalesPogrnItemId;

        public static int gCurrStoreId;

        public static string gDcIdGrid;
        //public static string gPONo;
        public static string gGrnNo;
        public static string gWorkOrderNo;
        public static string gWno;
        public static string gInvId;
        //public static string gInvNO;
        //public static string gDcInvId;
        public static string gSlNoWoNo;
        public static string gSlNo;
        public static string gDcId;
        public static int gSentItemId;
        public static string gWoNo;
        public static string gStoreId;
        public static DateTime gdtpDcdate;
        public static bool geditSet;
        public static string glDcId;
        public static string glInvId;
        //public static string gCustIdDcInvOutgoing;
        public static bool PO;
        public static string gRefDcNo;
        public static int gAddStore;
        public static int gIssuedStoreId;
        public static string gPONo;
        public static bool gUpdate;
        public static double gdisc;

        public static int gSupplierId; //by Shweta
        public static bool gReturnRM;
        //// subconpo varibles
        public static string gPotypeString;
        public static int gSubConPOItemId;
        public static int gSubConPOId;
        public static string gSubConPONo;
        public static int gSubConPOForPartId;
        public static int gSubConPOSlNo;
        public static bool checkstring;
        public static DataTable[] gSubConPOProcessDetails = new DataTable[500];  //Array of Tables to Store temporary data untill saved  'Jagannath 04012024

        public static bool Manufacture;
        public static bool Labour;
        public static int gDcSubconInComeId;

        public static bool gFormAsPopUp=false;

        public static int gCustIdEnquiryToBOM = 0;

        //Varialbels for frmQuotationGridDetials1 Jagannath 
        public static int gThisQuoteId;
        public static int gRefEnquiryIdForQuote;
        public static int gRefCurrencyIdForQuote;
        // End of Varialbels for frmQuotationGridDetials1

        //===========================================================
        //Usage      :   generating Inward Quality Plan Details
        //Table      :   InwardQualityPlan / InwardQualityPlanSub
        //Screens    :   frmInwardQualityPlan
        public static int gQualityPlanItemId;
        public static int gRawMaterialId;
       public static string gVendorRFQNo;
       public static int gSubConRfqEnquiryId;
       public static int gProcessId;
       public static int gInwardQualityPlanId;


      //================================================================
      //Usage      :   generating Production Planning Control Details
      //Table      :   RootCardPlanning / RootCardPlanningSub
      //Screens    :   frmRootCardPlanning
        public static int gRCPId;
       public static String gPGridRowWONO;
       public static int gRCPNo;
       public static int gRCPItemId;




        //=======================================
        // Using PurchaseDivideGRNGridDetails
       public static String gPartNo;
       public static int gSLNO;
       public static Double gQtyDN;
       public static String gItemName;

       //=======================================//
       ////Usage      :   generating Purchase for Indent
       ////Table      :   PurchaseIndent / PurchaseIndent Sub
       ////Screens    :   frmPurchaseIndent/ frmPurchaseIndentGridDetails
       public static int gRouteCardTemplateId;
       public static string gOPNo;
       public static int gOperationId;
       public static int gDepartmentId;
       public static int gRCItemIdId;
       public static int gPreviousFixtureId;
       public static int gPreviousLoadAllMachinesStatus;
        public static string gPreviousLoadStatus;
        public static int gPreviousMachineId;
       public static int gNewReviseRoutecardTemplateNo;
        public static String gRCTEstMctime;
        public static String gRCTEstOptime;
        public static String gRCTEstTooltime;
        public static String gRCTEstParttime;
        public static String gRCTEstIptime;
        public static String gRCTEstJobtime;
        public static String gInstructions1;
        public static String gRCTEstFixturetime;
        public static String gRCTEstTotaltime;
        public static Double gRCTEstLeadtime;
        public static int gRCTType;
        public static int gRCTNestingQty;
        public static int gCMMNestingQty;
        public static List<string> Tabdata;
        public static List<double> OPValidations;
        public static int gIntermediatePartId;
        public static String gRCTFetchMoreDetails;
        public static int gRCTRefRC_SummaryId;
        public static string gOPInstructionPurpose;
        public static bool gUploadTemplate = false;
        public static string gUploadingTemplatePath = "";







        //=====================================//

        public static bool gAddNewRecord = false;
       public static int gRMaterial;
       public static int gSProcess;
       public static int gQualityPlanId;
       public static bool WithoutRFQ;
       public static string PendingDocsForSidePanel = ""; //Used to Pass Table name for pending documents in side panel

        //Variables for File Upload
       public static int gFileUploadScreenId = 0;
       public static int gFileUploadDocumentId = 0;
       //public static int gFileUploadedBy = 0;
        //End of Variables for File Upload

        //Variables for generating automatic RFQ/PO from PurchaseIndent Form
       public static int gPurchIndentIdForAutoGeneration = 0;
        //End of Variables for generating automatic RFQ/PO from PurchaseIndent Form


       //Variables for frmRMDetails in Item Master
       public static int gItemIdForRMDetails = 0;
        public static int gItemIdForMoreDetails = 0;
        public static int RawMaterialId = 0;
       public static int gItemIdForInstrumentDetails = 0;
       public static int gFTCodeForInstrumentDetails = 0;
       public static int gItemIdForFixtureDetails = 0;
       public static int gFTCodeForFixtureDetails = 0;
       public static int gItemIdForFixtureElementDetails = 0;
       public static int gFTCodeForFixtureElementDetails = 0;
        public static string gItemNameForAnnexure;
        public static bool gCompOrRM;   //True - Called from Component    False - Called from RM
        //End of Variables for frmRMDetails in Item Master

        //Variables for Approval by mail  Jagannath 07/01/2021
        public static int gDocumentTypeIdForApproval = 0;   //Type of document 1-Purchase PO Approval  2-Service PO Approval
       public static int gDocumentTypeIdForApprovalAlert = 0;   //1-Purchase PO approval alert   2-Service PO approval alert
       public static int gDocumentIdForApproval = 0; //Document Id
       public static int gApproverId = 0;
        //public static string gNotes;
        //End of Variables for Approval by mail

       //Variables for frmRouteCardPlanning and frmRouteCardMachineDetails Jagannath 02/02/2021
       public static int gRPId = 0;   //Type of document
       //public static int gDocumentIdForApproval = 0; //Document Id
        //End of Variables for frmRouteCardPlanning and frmRouteCardMachineDetails Jagannath 02/02/2021

       //Variables for frmProjects and frmProjectItemDetails Jagannath 02/02/2021
       public static int gProjectIdForItemDetails = 0;   //Type of document
        //public static int gDocumentIdForApproval = 0; //Document Id
        //End of Variables for frmProjects and frmProjectItemDetails Jagannath 02/02/2021

       // Variables for frmResumeMangement  Darshan 26/02/2021
       public static int gattachements = 0;

        // Variables for frmSkillMatrix/frmSkillMatrixGridDetails  Darshan 25/03/2021
       public static int gSKGridSlNo;
       public static int gSkillMatrixId;
       public static string gSkillType;
       public static string gGap;
       public static int gExisting;
       public static int gRequired;


       //Variables for FrmSkillMatrix/FrmSkillMatrixGridDetails  sunil 16/09/2021
       public static object gSkillTypeDepartmentId;


        public static String OPInstructionIds;
       public static bool gInsturctionInEnglish = true;
       public static int gFixtureItemId;
       public static int StatusValue;

        //Variable for frmBillOfFixtureElementDetails
        public static int RefFixtureId = 0;
        //End of Variable for frmBillOfFixtureElementDetails

        //Variable for frmBillOfFixtureElementDetails
        public static int gItemIdforSpecialProcess = 0;
        //End of Variable for frmBillOfFixtureElementDetails

        //Variable for frmFixtureItemDetails
        public static int gFixtureIdForItemDetails = 0;
        //End of Variable for frmFixtureItemDetails

        //Variables for frmRouteCardPlanning and frmEDC forms
        public static int gPartIdforRoutCardPlanning = 0;
        public static int gCustIdforRoutCardPlanning = 0;
        public static bool gLabRoutecardPlanning = false;  //false-Manufacturing  true-Labour/Jobwork
        public static int gProjectIdforRoutCardPlanning = 0;
        public static int gProjectQPA = 0;
        public static  int gAsm_PrifixorSlNo ;
        public static string gEDCMachineId;
        public static bool gUpdateSavedPPCs = false;  //To update subsequent saved schecules
        public static DateTime gLastBookedFrom;
        public static DateTime gLastBookedTill;
        public static string gEDCOperation;
        public static double gEDCEstTimeInMin;
        public static DateTime gOPBookedFrom;
        public static int gEDCDepartmentId;
        public static double gEDCTotQty;
        public static DateTime gEDCLastDate;
        public static int gEDCCurrentRowNo;
        public static int gEDCPPCId;
        public static DataTable[] gEDC_OP_Details = new DataTable[50];


        //End of Variables for frmRouteCardPlanning and frmEDC forms


        //Variable for frmItemMachineDetails
        public static int gItemIdForItemMachineDetails = 0;
        //End of Variable for frmItemMachineDetails

        //Variable for frmAlternativeMachineDetails
        public static int gMachineIdForAlternativeMachineDetails = 0;
        //End of Variable for frmAlternativeMachineDetails

        //Variable for FrmPurchasePO
        public static double gtotWeight = 0;
        //End of Variable for FrmPurchasePO
        public static int gRCDepartment;
        public static int gslnoId;
        public static string gGrNo;
        public static DataTable ForAsm;
        public static bool gExit = false;

        public static int glotno;

        public static DateTime McDateTime;
        public static DateTime CustReqDate;
        public static double NestingQty;
        public static double PartsQty;
        public static int gDepId;
        public static DateTime gBookedtill;
        public static DateTime gBookedFrom;
        public static double gTotalEstTime;
        public static double gResourseAlloted;

        public static DataTable EMP_ResourseDatatable;
        public static DataTable gDaysDetailes;
        public static DataTable gEDCDetails;
        public static bool Add_update_row;
        public static int gRoutecardTempid;
        public static int gMachineId;
        public static int gOPNO;

        public static string gRCNo;
        public static int gRCQty;
        public static int gBalQty;
        public static int gOPQty;
        public static int gRC_StatusId;
        public static int gCategoryId = 0;

        public static int FixtureDetailsFixOrJig;
        public static int FixtureElementDetalsFEOrJE;    //Variable to determine whether form is called for Fixture or Jig Element // 0-for JE 1-FE

        //Variable for handling Advance License Grid Form   //Jagannath 25/10/2022
        public static int gAdvLicenseId = 0;
        public static int gAdvLicenseCustId = 0;
        //End of Variable for handling Advance License Grid Form 


        public static int gAdvancelisc_PO_No ;
        public static int gAdvancelisc_PO_ID;
        public static int gAdvancelisc_JobWork_or_Manufacturing;


        public static int gAdvanceLiscId;

        public static int gRm_Desc_For_AdvLiscId;

        public static string FinYearFrom = "";
        public static string FinYearTo = "";


    }
}
