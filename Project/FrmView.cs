using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using System.Data.SqlClient;
using eTrans.Modules;
using Excel = Microsoft.Office.Interop.Excel;


namespace eTrans
{
    public partial class 
        FrmView : Form
    {
        string frmName;

        public FrmView()
        {
            InitializeComponent();
        }

        private void FrmView_Load(object sender, EventArgs e)
        {
            frmName = Variabl.gViewForm;
            Variabl.gViewValue = "";
            string tQuery = "";

            //dGridView.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.EnableResizing;
            //dGridView.AutoSize = false;
            //dGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            //dGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            if (frmName == "FrmCustomer" || frmName == "FrmItem" || frmName == "FrmEnquiryItem" || frmName == "FrmSupplier" || frmName == "FrmVendor")
                chIsactive.Visible = true;
            else
                chIsactive.Visible = false;

            switch (frmName)
            {
                case "FrmInwardInspectionParams":
                    tQuery = "select IIP.Id as Id, (Select IT.Itemcode from Item IT where IT.ItemId=IIP.ItemId) as PartNo,(Select IT.ItemName from Item IT where IT.ItemId=IIP.ItemId) as PartName, if(IIP.Process=1,'RM','SP') as Type from inwardqualityplan IIP where IIP.CompanyId = " + Variabl.gCompanyId + "";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "FrmMisc":
                    tQuery = "select CompanyId as SlNo, CompanyId as CompanyId, PrintHead as CompanyName from Misc";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    break;

                case "FrmUserEntry":
                    tQuery = "select UserId as SlNo, UserId as UserId, UserName as UserName from User where CompanyId = " + Variabl.gCompanyId + "";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["UserId"].Visible = false;
                    break;

                case "FrmAlterUser":
                    tQuery = "select  UserId as SlNo, UserId as User_Id, UserName as User_Name from tblCreateUser where CompanyId = " + Variabl.gCompanyId + "";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    break;

                case "FrmCustomer":
                    tQuery = "select CustId as SlNo, CustId as CustomerId, VendCode as CustomerCode, CustName as CustomerName, CustAddr as Address, VATRegNo as TinNo, CSTno as CSTNo" +
                             " from Customer  where CompanyId = " + Variabl.gCompanyId + " and IsActive=false";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["CustomerId"].Visible = false;
                    break;

                case "FrmCustomerEOU":
                    tQuery = "select CustId as SlNo, CustId as CustomerId, LicenseNo as LicenseNo,FormNo as FormNo, LUTNo as LUTNo" +
                             " from tblCustomerEOU where CompanyId = " + Variabl.gCompanyId + "";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    break;

                case "FrmVendor":
                    tQuery = "select VendId as SlNo, VendId as VendorId, VendorRef as VendorCode, VendName as VendorName, VendAddr as Address, VATRegNo as TinNo, CSTno as CSTNo" +
                             " from Vendor where CompanyId = " + Variabl.gCompanyId + " and IsActive=false";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["VendorId"].Visible = false;
                    break;

                case "FrmVendorEOU":
                    tQuery = "select VendId as SlNo, VendId as VendorId, LicenseNo as LicenseNo,FormNo as FormNo, LUTNo as LUTNo" +
                             " from tblVendorEOU where CompanyId = " + Variabl.gCompanyId + "";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    break;
                    
                case "FrmSupplier":
                    tQuery = "select SuppId as SlNo, SuppId as SupplierId, VendCode as SupplierCode, SuppName as SupplierName, SuppAddr as Address, VATRegNo as TinNo, CstNo as CSTNo" +
                             " from Supplier where CompanyId = " + Variabl.gCompanyId + " and IsActive=false";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["SupplierId"].Visible = false;
                    break;
                        
                case "FrmTaxMaster":
                    tQuery = "select Taxid as SlNo, Taxid as Tax_Id, TaxType as TaxType, TaxPercentage as Tax_Percent from tblTaxMaxter where CompanyId = " + Variabl.gCompanyId + "";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    break;

                case "FrmTermsAndConditions":
                    tQuery = "select Id as SlNo, Id as Tax_Id, (Case When PartyType='1' Then 'General' When PartyType='2' Then 'Customer' When PartyType='3' Then 'Supplier' End) as PartyType," +
                        " (Case When PartyType='2' Then (Select CustName from Customer C Where C.CustId=TC.PartyId)" + 
                        " When PartyType='3' Then(Select VendName from Vendor V Where V.VendId=TC.PartyId)  End) as PartyName from TermsAndConditions TC";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    break;

                case "FrmItem":
                    //tQuery = "select PartNo as SlNo,PartNo as PartNo,DrwCode as DrwCode,Category as Category,Description as Description,Unit as Unit,UnitRate as UnitRate from tblProductDetails where CompanyId =  '" + Variabl.gCompanyId + "'";
                    tQuery = "SELECT PD.ItemId as SlNo,ItemId,PD.ItemCode as PartNumber ,PD.CompRefNo as CompRefCode ,PD.FTCode as FTCode  ,CC.CategoryName as Category, PD.ItemName as ItemName, PD.MeasureUnit as Unit, PD.Rate as Rate " +
                             "FROM Category CC INNER JOIN Item PD ON CC.CategoryCode = PD.CategoryCode where PD.CompanyId = " + Variabl.gCompanyId + "  and PD.Hide=false order by PD.ItemId";                 
                   General.Get_DBRec_BindGrid(dGridView, tQuery);
                   dGridView.Columns["ItemId"].Visible = false;
                    break;

                case "FrmEnquiryItem":
                    //tQuery = "select PartNo as SlNo,PartNo as PartNo,DrwCode as DrwCode,Category as Category,Description as Description,Unit as Unit,UnitRate as UnitRate from tblProductDetails where CompanyId =  '" + Variabl.gCompanyId + "'";
                    tQuery = "SELECT PD.ItemId as SlNo,ItemId,PD.ItemCode as ItemCode, CC.CategoryName as Category, PD.ItemName as ItemName, PD.MeasureUnit as Unit, PD.Rate as Rate " +
                             "FROM Category CC INNER JOIN EnquiryItem PD ON CC.CategoryCode = PD.CategoryCode where PD.CompanyId = " + Variabl.gCompanyId + "  and PD.Hide=false order by PD.ItemId";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["ItemId"].Visible = false;
                    break;

                case "frmMachine":
                    tQuery = "select MachId as SlNo, MachId as MachineId,  MachineSerialNumber,MakeAndModel, MachineCapacity,MachineType,MaximumXstroke,MaximumYstroke,MaximumZstroke, MachineModel, MachineAccuracy" +
                             " from Machine where CompanyId = " + Variabl.gCompanyId + " ";

                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["MachineId"].Visible = false;
                    break;

                case "frmConsumable":
                    tQuery = "select Consumableid as SlNo, Consumableid as Id, ConsumablecDescription as ConsumableDescription" +
                             " from Consumable where CompanyId = " + Variabl.gCompanyId + " ";

                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "frmCurrencyType":
                    tQuery = "select CurrencyId as SlNo, CurrencyId as Id, CurrencyName,Symbol" +
                             " from CurrencyType where CompanyId = " + Variabl.gCompanyId + " ";

                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;


                //new form 
                case "FrmCurrencyConversion":
                    tQuery = "select CurrencyId as SlNo, CurrencyId as Id,Currdate as CurrencyDate ,CurrencyRate, (select CurrencyName from currencytype where CurrencyId = CC.CurrencyId) as CustName" +
                             " from currencyconversion CC ";

                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;


                case "frmStores":
                    tQuery = "select Id as SlNo,Id as Id, StoreName" +
                             " from Stores where CompanyId = " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;


                case "frmCommunicationMode":
                    tQuery = "select Id as SlNo,Id, CommunicationMode" +
                             " from CommunicationMode where CompanyId = " + Variabl.gCompanyId + " ";

                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "frmSpecialprocess":
                    tQuery = "select SProcessid as SlNo,SProcessid as Id,(select ProcName from Process where ProcID=MainProcessId) as ProcessName," +
                             " ProcessName as SpecialProcessName from specialprocess where CompanyId = " + Variabl.gCompanyId + "  ";

                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "frmMainProcess":
                    tQuery = "select ProcId as SlNo,ProcId as Id,ProcName as ProcessName" +
                             " from Process where CompanyId = " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "frmPartShape":
                    tQuery = "select Id as SlNo,Id as Id, PShape as PartShape" +
                             " from PartShape where CompanyId = " + Variabl.gCompanyId + " ";

                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "frmPartType":
                    tQuery = "select Id as SlNo,Id,PartType " +
                             " from PartType where CompanyId = " + Variabl.gCompanyId + " ";

                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "frmServices":
                    tQuery = "select Id as SlNo,Id,ServiceCode,ServiceDescn " +
                             " from Services " ;

                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "frmDepartment":
                    tQuery = "select Id as SlNo,Id,Department as Department, " +
                             " from Department  ";

                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "frmRCDepartment":
                    tQuery = "select Id as SlNo,Id,Department as Department,DeptWorkingHrs as DepartmentWorkingHrs,AvailableResources,TotalAvailableResources " +
                             " from rcdepartment  ";

                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "frmContractReview":
                    tQuery = "select Id as SlNo,Id,ReviewDescription " +
                             " from ContractReview where CompanyId = " + Variabl.gCompanyId + " ";

                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "frmConsiderationView":
                    tQuery = "select Id as SlNo,Id,ConsiderationDescription " +
                             " from considerationview where CompanyId = " + Variabl.gCompanyId + " ";

                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "frmPurchaseIndent":
                   
                    tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ItemCode from item I where PSI.ForPartNoId = I.ItemId) as ForPratNo from PurchaseIndent PI,purchaseindentsub PSI where PI.IndentId =PSI.IndentId AND PI.CompanyId = " + Variabl.gCompanyId + " ";
                    //tQuery = "select IndentId as SlNo,IndentId as Id, IndentNo as IndentNo " +
                    //         ",(select ProjectName from Projects where Id = PI.ProjectId) as Project,(select CustName from Customer where CustId = (select CustId from Projects Where Id = PI.ProjectId)) as Customer " +
                    //         ",(select DeptName from Department where Id = PI.Department) as Department, (select UserName from User where UserId = PI.IndenterId) as Indenter" +
                    //         ",(Select GROUP_CONCAT(FTCode) from Item,PurchaseIndentSub PIS Where Item.ItemId=PIS.ItemId and PIS.IndentId=PI.IndentId) As FTCodes from PurchaseIndent PI where CompanyId = " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["IndentId"].Visible = false;
                    break;


                //service indent 08-10-2022

                case "frmServiceIndent":

                    tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ServiceCode from services I where PSI.ItemId = I.Id) as PartNo from serviceindent PI,serviceindentsub PSI where PI.IndentId =PSI.IndentId AND PI.CompanyId = " + Variabl.gCompanyId + " ";
                    //tQuery = "select IndentId as SlNo,IndentId as Id, IndentNo as IndentNo " +
                    //         ",(select ProjectName from Projects where Id = PI.ProjectId) as Project,(select CustName from Customer where CustId = (select CustId from Projects Where Id = PI.ProjectId)) as Customer " +
                    //         ",(select DeptName from Department where Id = PI.Department) as Department, (select UserName from User where UserId = PI.IndenterId) as Indenter" +
                    //         ",(Select GROUP_CONCAT(FTCode) from Item,PurchaseIndentSub PIS Where Item.ItemId=PIS.ItemId and PIS.IndentId=PI.IndentId) As FTCodes from PurchaseIndent PI where CompanyId = " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["IndentId"].Visible = false;
                    break;
                case "frmPurchaseRFQ":
                    tQuery = "select RfqId as SlNo,RfqId as Id, (Select IndentNo from PurchaseIndent Where IndentId=PI.IndentId) as IndentNo ,(Select EnquiryNo from EnquirySales Where EnquiryId=PI.RefEnquiryId) as EnquiryNo, RfqNo as RFQNo,RfqDate as RFQDate,(select VendName from Vendor where VendId = PI.VendId) as VendorName  " +
                             " from purchaserfq PI where CompanyId = " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "frmServiceRFQ":
                    tQuery = "select RfqId as SlNo,RfqId as Id, (Select IndentNo from ServiceIndent Where IndentId=PI.IndentId) as IndentNo ,(Select EnquiryNo from EnquirySales Where EnquiryId=PI.RefEnquiryId) as EnquiryNo, RfqNo as RFQNo,RfqDate as RFQDate,(select VendName from Vendor where VendId = PI.VendId) as VendorName  " +
                             " from ServiceRFQ PI where CompanyId = " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "frmPurchaseQuotation":
                    tQuery = "select QuoteId as SlNo,QuoteId as Id, (Select RfqNo from PurchaseRFQ Where PurchaseRFQ.RFQId= PQ.RfqId) as RFQNo, QuoteNo as QuoteNo,QuoteDate as QuoteDate,(select VendName from Vendor where VendId = PQ.VendId) as VendorName  " +
                    "from purchasequote PQ where CompanyId =  " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "frmServiceQuotation":
                    tQuery = "select QuoteId as SlNo,QuoteId as Id,  QuoteNo as QuoteNo,QuoteDate as QuoteDate,(select VendName from Vendor where VendId = PQ.VendId) as VendorName  " +
                    "from ServiceQuotation PQ where CompanyId =  " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "FrmPurchasePO":
                    tQuery = "select PO.POId as SlNo,PO.POId as POId, PO.PONo as PONo,RevisionNo as RevNo,PODate as PODate,(select IndentNo from PurchaseIndent where IndentId = PO.IndentId) as IndentNo," +
                    "(select VendName from Vendor where VendId = PO.VendId) as VendName, PO.PurchVal as PurchVal " +
                    "from PurchPO PO where CompanyId =  " + Variabl.gCompanyId + " Order by PODate ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["POId"].Visible = false;
                    break;

                case "FrmServicePO":
                    tQuery = "select PO.POId as SlNo,PO.POId as POId, PO.PONo as PONo,PODate as PODate," +
                    "(select VendName from Vendor where VendId = PO.VendId) as VendName, PO.PurchVal as PurchVal " +
                    "from ServicePO PO where CompanyId =  " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["POId"].Visible = false;
                    break;

                case "frmPurchaseGRN":
                    tQuery = "select InvId as SlNo,InvId as Invid,GRNNo as GRNNo ,GRNDate as GRNDate,DcNo as DcNo,(select PONo from purchpo where POId = GRN.PONo ) as PONo," +
                    "(select VendName from Vendor where VendId = GRN.VendId) as Vendorname from purchase GRN where CompanyId = " + Variabl.gCompanyId + " And  ord(InvId ) And ord(GRNDate)  ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["SlNo"].Visible = false;
                    break;

                case "frmPurchaseSCN":

                    tQuery = "select SCN.SCNPurchaseId as Slno,SCN.SCNPurchaseId as SCNId,SCN.PurchSCNNo as SCNNo,P.GRNNo as GRNNo, V.VendName as VendorName from PurchaseSCN SCN,purchase P,Vendor V where P.InvId = SCN.InvId and P.VendId = V.VendId";
                    //tQuery = "select SCN.SCNPurchaseId as SlNo,SCN.SCNPurchaseId as SCNPurchaseId,SCN.PurchSCNNo as PurchaseSCNNo ,SCN.InvId as GRNNo,SCN.SCNPurchaseDate as SCNDate," +
                    //"(select distinct(V.VendName)  from Vendor V,purchase P where V.VendId = P.VendId and P.InvId = SCN.InvId ) as VendorName" +
                    //" from purchasescn SCN where SCN.SCNPurchaseId != 0  order by  SCN.SCNPurchaseId";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["SlNo"].Visible = false;
                    dGridView.Columns["SCNId"].Visible = false;
                    break;

                case "FrmPurchase":
                    tQuery = "select InvId as SlNo,InvId as InvId,InvNo as InvoiceNo,InvDate as InvoiceDate," +
                    "(select VendName from Vendor where VendId = PI.VendId) as VendorName,PONo as PONo,TotVal as TotVal from purchaseinvoice PI where CompanyId = " + Variabl.gCompanyId + " order by InvoiceDate  ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["InvId"].Visible = false;
                    break;

                case "FrmQuotation":
                    tQuery = "select QuoteId as SlNo,QuoteId as QuoteId,QuoteNo as QuoteNo,QuoteDate as QuoteDate,(select EnquiryNo from Enquirysales where EnquiryId = TQ.RefEnqId) as EnquiryNo,  " +
                    "(select CustName from Customer where CustId = TQ.CustId) as CustName,TotVal as TotVal from Quote TQ where CompanyId = " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["QuoteId"].Visible = false;
                    break;

                case "FrmMfgPO":
                    tQuery = "select POId as SlNo,POId as POId,PONo as PONo,PODate  as PODate," +
                    "(select CustName from Customer where CustId = PO.CustId) as CustName,PurchVal as PurchVal " +
                    "from MfgPO PO where CompanyId =  " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["POId"].Visible = false;
                    break;

                case "FrmLabourPO":
                    tQuery = "select POId as SlNo,POId as POId,PONo as PONo,PODate as PODate," +
                    "(select CustName from Customer where CustId = PO.CustId) as CustName, PurchVal as PurchVal " +
                    "from LabPO PO where CompanyId =  " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["POId"].Visible = false;
                    break;

               

                case "frmSubConRFQ":
                    tQuery = "select RfqId as SlNo,RfqId as Id,  RfqNo as RFQNo,RfqDate as RFQDate,(select VendName from Vendor where VendId = PI.VendId) as VendorName  " +
                             " from SubConRFQ PI where CompanyId = " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "frmSubConQuotation":
                    tQuery = "select QuoteId as SlNo,QuoteId as Id, QuoteNo as QuoteNo,QuoteDate as QuoteDate,(select VendName from Vendor where VendId = PQ.VendId) as VendorName  " +
                    "from SubConquote PQ where CompanyId =  " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "FrmDCInwardsLGRN":
                    tQuery = "Select DcId as SlNo,DcId as DcId,GRNo as GRNNo,DcNo as DcNo,DcDate as DcDate," +
                    "(Select CustName from Customer where CustId = DC.CustId) as CustomerName " +
                    "from DCIncoming DC where CompanyId =  " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    
                    dGridView.Columns["DcId"].Visible = false;
                    break;

                
                case "FrmInwardInspection":
                    tQuery = "Select Id as SlNo,Id as Id,InsNo as InsNo,DcNo as DcNo,InsDate as InsDate," +
                    "(Select ItemCode from item where ItemId = II.ItemId) as PartNo " +
                    "from inwardinspection II where CompanyId =  " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;


                case "frmDcInwardsLSCN":
                    tQuery = "select SCN.SCNLabId as SlNo,SCN.SCNLabId as SCNLabId,DC.GRNo as GRNNo,SCN.SCNDate as SCNDate," +
                    "(select C.CustName from Customer C where C.CustId = DC.CustId) as CustomerName" +
                    " from scnlab SCN,Dcincoming DC where SCN.DcId = DC.DcId and SCN.SCNLabId != 0 and SCN.CompanyId =  " + Variabl.gCompanyId + " order by SCN.SCNLabId ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["SCNLabId"].Visible = false;
                    break;

                         

                case "FrmStockEntry":
                    tQuery = "select PD.PartNo,PD.Category,PD.Description,PD.MaxQty,PD.Unit,RM.StockQty,RM.MonthlyReqd,RM.MinStock from tblProductDetails PD, tblRawMaterialStock RM " +
                    " WHERE PD.PartNo = RM.PartNo order by PD.Description";                   
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    break;               

                case "FrmSubConPO":
                    tQuery = "select POId as SlNo,POId as POId,PONo as PONo,Format(PODate ,'dd/mm/yyyy') as PODate," +
                    "(select VendName from Vendor where VendId = PO.VendId) as VendName, PurchVal as PurchVal " +
                    "from SubConPO PO where CompanyId =  " + Variabl.gCompanyId + " Order by POId ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["POId"].Visible = false;
                    break;

                case "FrmDcInvoice":
                    //tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,InvNo as InvNo,Format(InvDate ,'dd/mm/yyyy') as InvDate," +
                    //"(select CustName from Customer where CustId = DcInvoice.CustId) as CustName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate, (select Distinct(ProfInvNo) from [MfgPO] Where PONo = DcInvoice.PoNo) as ProfInvNo,TotVal as TotVal " +
                    //"from [DcInv] DcInvoice where CompanyId =  " + Variabl.gCompanyId + " And DcInv=true order by DcInvId ";
                    //LoadCriteria();
                    tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,InvNo as InvNo,Format(InvDate ,'dd/mm/yyyy') as InvDate," +
                    "(select CustName from Customer where CustId = DcInvoice.CustId) as CustName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate,'' as ProfInvNo, TotVal as TotVal " +
                    "from DcInv DcInvoice where CompanyId =  " + Variabl.gCompanyId + " And DcInv=true order by DcInvId ";
                    

                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["DcInvId"].Visible = false;
                    //try
                    //{
                        for (int i = 0; i <= dGridView.Rows.Count-1; i++)
                        {
                            dGridView.Rows[i].Cells["ProfInvNo"].Value = General.Retrieve_Name("Select Distinct(ProfInvNo) from MfgPO Where PONO = '" + dGridView.Rows[i].Cells["PoNo"].Value + "'");
                        }
                    //}
                    //catch (Exception ee)
                    //{
                    //    //MessageBox.Show(ee.Message);
                    //}
                    LoadCriteria();
                    break;

                case "FrmDC":
                    tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate," +
                    "(select CustName from Customer where CustId = DcInvoice.CustId) as CustName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate,TotVal as TotVal " +
                    "from DcInv DcInvoice where CompanyId =  " + Variabl.gCompanyId + " And DcInv=false order by DcInvId"; 

                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["DcInvId"].Visible = false;
                    break;


                case "FrmInvoice":
                    tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,InvNo as InvNo,Format(InvDate ,'dd/mm/yyyy') as InvDate," +
                    "(select CustName from Customer where CustId = DcInvoice.CustId) as CustName,TotVal as TotVal " +
                    "from DcInv DcInvoice where CompanyId =  " + Variabl.gCompanyId + " And InvNo is not null and invno<> 'Nil' and invno<> '' And DcInv=false order by DcInvId";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["DcInvId"].Visible = false;
                    break;
                case "FrmDCOutgoing":
                    tQuery = "select DcId as SlNo,DcId as DcId,DCNo as DCNo,DCDate  as DCDate," +
                    "(select CustName from Customer where CustId = DcOut.CustId) as CustName, PoNo as PoNo,PoDate as PoDate,TotVal as TotVal " +
                    "from DcOutgoingInv DcOut where CompanyId =  " + Variabl.gCompanyId + " order by DcId";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["DcId"].Visible = false;
                    break;

                case "FrmDCIncoming":
                    tQuery = "select DcId as SlNo,DcId as DcId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate," +
                    "(select CustName from Customer where CustId = DCIncoming.CustId) as CustName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate " +
                    "from DCIncoming DCIncoming where CompanyId =  " + Variabl.gCompanyId + "  order by DcId";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["DcId"].Visible = false;
                    break;

                //case "FrmDCOutgoing":
                //    tQuery = "select DcId as SlNo,DcId as DcId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate," +
                //    "(select CustName from Customer where CustId = DcOut.CustId) as CustName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate,TotVal as TotVal " +
                //    "from [DcOutgoingInv] DcOut where CompanyId =  " + Variabl.gCompanyId + " order by DcId";
                //    General.Get_DBRec_BindGrid(dGridView, tQuery);
                //    dGridView.Columns["DcId"].Visible = false;
                //    break;

                case "FrmInvoiceL":
                    tQuery = "select DcId as SlNo,DcId as DcId,InvNo as InvNo,Format(InvDate ,'dd/mm/yyyy') as InvDate," +
                    "(select CustName from Customer where CustId = DcOutgoingInv.CustId) as CustName,TotVal as TotVal " +
                    "from DcOutgoingInv DcOutgoingInv where CompanyId =  " + Variabl.gCompanyId + " And InvNo is not null and invno<> 'Nil' and invno<> ''  order by DcId";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["DcId"].Visible = false;
                    break;

                case "FrmStockIssue":
                    tQuery = "select Id as SlNo,Id as Id,IssNo as IssNo,Format(DOI ,'dd/mm/yyyy') as IssueDate,ToWhom as IssueToWhom" +
                    " from StoreIss StoreIss where CompanyId =  " + Variabl.gCompanyId + "  order by Id";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;
          

                case "FrmSTN":
                    tQuery = "select Id as SlNo,Id as Id,STNno as STNno,Format(STNdate ,'dd/mm/yyyy') as STNdate,PrepBy as PrepBy" +
                    " from StoreAdd StoreAdd where CompanyId =  " + Variabl.gCompanyId + "  order by Id";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "FrmServiceBills":
                    //rdbInBill.Visible = true;
                    //rdbOutBill.Visible = true;
                    //if (Variabl.gServiceBillsIn == true)
                    //    rdbInBill.Checked = true;
                    //else
                    //    //rdbOutBill.Checked = true;
                    tQuery = "select SI.ServiceId as SlNo,SI.ServiceId as ServiceId,SI.InvNo as InvNoOut,SI.InvNoIn as InvNo,Format(InvDate ,'dd/mm/yyyy') as InvDate, SI.InBill as ServiceInBill," +
                    "(select VM.VendName from Vendor VM where VM.VendId = SI.CustId) as VendName,TotVal as TotVal " +
                    "from  ServiceInv SI where CompanyId =  " + Variabl.gCompanyId + " order by ServiceId";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["ServiceId"].Visible = false;
                    if (Variabl.gServiceBillsIn == true)
                    {
                        dGridView.Columns["InvNoOut"].Visible = false;
                        dGridView.Columns["InvNo"].Visible = true;
                    }
                    else
                    {
                        dGridView.Columns["InvNoOut"].Visible = true;
                        dGridView.Columns["InvNo"].Visible = false;
                    }
                    break;
                                

                case "FrmDCSubConOut":
                    tQuery = "select DSCO.DcId as SlNo,DSCO.DcId as DcId,DSCO.DCNo as DCNo,DSCO.DCDate as DCDate, " +
                    "(select VM.VendName from Vendor VM where VM.VendId = DSCO.VendId) as VendName,(Select SP.PONo from subconpo SP where SP.POId=DSCO.POId) as PONo,DSCO.PoDate as PoDate " +
                    "from DCSubConOutgoing DSCO where DSCO.CompanyId =  " + Variabl.gCompanyId + " order by DcId";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["SlNo"].Visible = false;
                    dGridView.Columns["DcId"].Visible = false;
                    break;

                case "FrmDCSubConIn":
                    tQuery = "select DcId as SlNo,DcId as DcId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate," +
                    "(select SuppName from Supplier where SuppId = DcSubConIn.VendId) as SuppName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate " +
                    "from DcSubConIncoming DcSubConIn where CompanyId =  " + Variabl.gCompanyId + " order by DcId";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["DcId"].Visible = false;
                    break;
                case "FrmInvoiceSC":
                    tQuery = "select DcId as SlNo,DcId as DcId,InvNo as InvNo,Format(InvDate ,'dd/mm/yyyy') as InvDate," +
                    "(select SuppName from Supplier where SuppId = DcSubConIn.SuppId) as CustName,TotVal as TotVal " +
                    "from DcSubConIncoming DcSubConIn where CompanyId =  " + Variabl.gCompanyId + " And InvNo is not null and invno<> 'Nil' and invno<> ''  order by DcId";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["DcId"].Visible = false;
                    break;
                case "FrmPayments":
                    tQuery = "select distinct(FundTransId) ,PartyName,Format(Date ,'dd/mm/yyyy') As PaymentDate,Amt,CHNo as CheckNo" +
                    " from [FundTrans] FundTrans where CompanyId =  " + Variabl.gCompanyId + " And IsExpense=True order by FundTransId";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    //dGridView.Columns["FundTransId"].Visible = false;
                    break;
                case "FrmReceipts":
                    tQuery = "select distinct(FundTransId) ,PartyName,Format(Date ,'dd/mm/yyyy') As PaymentDate,Amt,CHNo as CheckNo" +
                    " from FundTrans FundTrans where CompanyId =  " + Variabl.gCompanyId + " And IsExpense=False order by FundTransId";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    //dGridView.Columns["FundTransId"].Visible = false;
                    break;

                case "FrmMiscellenious":
                    tQuery = "select CustId as CustomerId, CustName as CustomerName, CustAddr as Address, VendCode as VendorCode" +
                             " from ServiceCustomer where CompanyId = " + Variabl.gCompanyId + " order by CustId ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    //dGridView.Columns["CustomerId"].Visible = false;
                    break;

                case "FrmMiscelleniousItems":
                    tQuery = "select  ItemId as  ItemId, ItemName as ItemName, RackNo as RackNo, CategoryCode as CategoryCode,Rate as Rate" +
                             " from ServiceItems where CompanyId = " + Variabl.gCompanyId + " order by ItemId ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    //dGridView.Columns["CustomerId"].Visible = false;
                    break;


                case "frmSalesEnquiry":
                    tQuery = "SELECT PD.EnquiryId as SlNo, PD.EnquiryId as EnquiryId, PD.EnquiryNo as EnquiryNo, PD.EnquiryDate as EnquiryDate, PD.InternalRefEnqNo as IntRefEnqNo,(select CustName from Customer where CustId = PD.CustId) as CustName " +
                        "FROM EnquirySales PD Where PD.CompanyId = " + Variabl.gCompanyId.ToString() + " order by PD.EnquiryId Desc";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["EnquiryId"].Visible = false;
                    break;

                case "FrmBankTrans":
                    tQuery = "select  TransId as  TransId, BankId as BankId, DrawAmt as DrawAmt, CHNo as CHNo,Descr as Descr" +
                             " from BankTrans where CompanyId = " + Variabl.gCompanyId + " order by TransId ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    //dGridView.Columns["CustomerId"].Visible = false;
                    break;
                
                case "FrmInvoiceProforma":
                    
                    tQuery = "select PInvId as SlNo,PInvId as PInvId," + "InvNo as ProfInvNo,InvDate as ProfInvDate, (select PONo from MfgPO where POId = PI.RefPOId) as RefPO, (select PODate from MfgPO where POId = PI.RefPOId) as RefPODate," +
                        "(select CustName from Customer where CustId = PI.CustId) as CustName,TotVal as TotVal" +
                        " from ProformaInv PI where CompanyId =  " + Variabl.gCompanyId + " Order by InvDate Desc";

                   
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["PInvId"].Visible = false;
                    break;

                //case "FrmInwardInspectionParams":

                //    tQuery = "select Id as SlNo,Id as Id," + "InvNo as ProfInvNo,InvDate as ProfInvDate, (select PONo from MfgPO where POId = PI.RefPOId) as RefPO, (select PODate from MfgPO where POId = PI.RefPOId) as RefPODate," +
                //        "(select CustName from Customer where CustId = PI.CustId) as CustName,TotVal as TotVal" +
                //        " from ProformaInv PI where CompanyId =  " + Variabl.gCompanyId + " Order by InvDate Desc";


                //    General.Get_DBRec_BindGrid(dGridView, tQuery);
                //    dGridView.Columns["PInvId"].Visible = false;
                //    break;

                case "frmRootCardPlanning":
                    tQuery = "select RCPId as SlNo,PPCNo as PPCNo,EDCDate as EDCDate," +
                    "(select CustName from Customer where CustId = RCP.RefCustId) as CustName, (select ItemCode from Item where ItemId = RCP.RefItemId) as PartNo " +
                    "from ProductionPlanning RCP  ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    //dGridView.Columns["POId"].Visible = false;
                    break;

                case "frmRouteCardTemplate":
                    tQuery = "select ID as RCTNo,Part_Code as FT_PartCode,(select ItemCode from Item where ItemId = RCT.ItemId) as PartNo," + 
                        " RC_Rev,Template_Date_Time as RCTDate,Material_Spec as MaterialSpec,Drawing_Number as DrawingNo" +
                    "  " +
                    "from rc_summary RCT where CompanyId =  " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    //dGridView.Columns["POId"].Visible = false;
                    break;


                case "frmRouteCardView":
                    tQuery = "Select Id as Slno,Id as ID,RCNO as RouteCardNumber,RCStatusDate as RCStatusDate from rc_status ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    //dGridView.Columns["POId"].Visible = false;
                    break;

                case "FrmInstrumentCalibration":
                    tQuery = "select ID as SlNo,ID as Id,PrevCalibrationDate as PrevCalibrationDate,CalibrationDueDate as CalibrationDueDate,CalibrationAgency as CalibrationAgency," +
                    " (select ItemCode from Item where ItemId = ICD.InstrumentId) as Instrument " +
                    "from instrument_Calibration_Details ICD ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "frmInstrumentType":
                    tQuery = "select ID as SNo,ID as Id,Description as Description,Code as Code" +
                    " from instrument_Type ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["Id"].Visible = false;
                    break;

                case "frmResumeMangement":
                    tQuery = "select RMId as SlNo,RMId as ResumeMangementId,FirstName as FirstName,LastName as LastName,DOBDate as DOB,Education as Education,YearofExp as YearsofExp,Refrence as Refrence,Position as Position,Gender as Gender,MaritalStatus as MaritalStatus,PhysicallyChallenged as PhysicallyChallenged" +
                             " from resumemanagement where CompanyId = " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    // dGridView.Columns["RMId"].Visible = false;
                    break;

                case "frmInterviewQuestions":
                    tQuery = "select IntervieQuestionsId as InterviewQuestionsId ,(Select DeptName from Department where Id = IQ.Department) as Department from interviewquestions IQ where CompanyId = " + Variabl.gCompanyId + "  ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    break;

                case "frmHiringCriteria":

                    tQuery = "select distinct(HC.HiringcriteriaID) as HiringcriteriaID, RM.FirstName as FirstName,RM.LastName as LastName,(select DeptName from department where Id =(select distinct (Department) from interviewquestions where IntervieQuestionsId = HCS.refInterviewQuestionsId)) as Department from  resumemanagement RM,interviewquestions IQ,hiringcriteria HC,hiringcriteriasub HCS where IQ.IntervieQuestionsId = HCS.refInterviewQuestionsId and RM.RMId = HC.refResumeManagementID  and IQ.Department = HC.Department ";
                    //tQuery = "select HC.HiringcriteriaID as HiringcriteriaID, RM.FirstName as FirstName,RM.LastName as LastName,(select DeptName from department where Id =(select Department from interviewquestions where IntervieQuestionsId = HCS.refInterviewQuestionsId)) as Department from " +
                    //    " resumemanagement RM,interviewquestions IQ,hiringcriteria HC,hiringcriteriasub HCS where IQ.IntervieQuestionsId = HCS.refInterviewQuestionsId and RM.RMId = HC.refResumeManagementID "; 
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    break;

                case "frmLeaveType":
                    tQuery = "select LeaveTypeId as LeaveTypeId,LeaveType as LeaveType ,MinimumLeaveDays as MinimumLeaveDays ,MaximumLeaveDays as MaximumLeaveDays from leavetype where CompanyId = " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    break;

                case "frmMasterforRawMaterials":
                    tQuery = "select ID as ID,MaterialName as MaterialName ,Description as Description ,Specification as Specification from rawmaterialspec  ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    break;



                case "frmHSN_Number":
                    tQuery = "select HSNId as HSNId,HSN_Number as HSNCode ,BCD as BCD  from hsn_number  ";
                     General.Get_DBRec_BindGrid(dGridView, tQuery);
                    break;

                case "frmSkillType":
                    tQuery = "select SkillTypeId as SkillTypeId,SkillType as SkillType  from skilltype where CompanyId = " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    break;



                case "frmSkillMatrix":
                    tQuery = "select SkillMatrixId as SkillMatrixId, S.EmpCode as EmployeeCode, D.DeptName as Department, S.EmpName as EmployeeName  from skillmatrix SM,Department D,staff S where S.EmpId = SM.EmployeeCode and D.Id = SM.Department  ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    break;

                case "frmOPInstructions":
                    tQuery = "select OPInstructionId as OPInstructionId, InstructEnglish as InstructionEnglish, InstructKannada as InstructionKannada from opinstructions where CompanyId = " + Variabl.gCompanyId + "   ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    break;


                case "frmLeaveFrom":
                    tQuery = "select L.LeaveFormID as LeaveFormID, S.EmpName as EmployeeName, S.EmpCode as EmployeeCode, D.DeptName as Department from leaveform L , Department D,staff S where S.EmpId = L.EmployeeId and D.Id = L.Department   ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    break;

                case "FrmPPCconfiguration":
                    tQuery = "";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);

                    break;

                case "FrmIn_ProcessInspection":
                    tQuery = "select INP.InprocessinspectionId,(select CompRefNo from Item where ItemId =INP.ItemId) as PartNo from in_process_inspection_template INP";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);

                    break;



                case "frmOutsourcingIndent":

                    tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ItemCode from item I where PSI.ForPartNoId = I.ItemId) as ForPratNo from outsourcingindent PI,outsourcingindentsub PSI where PI.IndentId =PSI.IndentId AND PI.CompanyId = " + Variabl.gCompanyId + " ";
                    //tQuery = "select IndentId as SlNo,IndentId as Id, IndentNo as IndentNo " +
                    //         ",(select ProjectName from Projects where Id = PI.ProjectId) as Project,(select CustName from Customer where CustId = (select CustId from Projects Where Id = PI.ProjectId)) as Customer " +
                    //         ",(select DeptName from Department where Id = PI.Department) as Department, (select UserName from User where UserId = PI.IndenterId) as Indenter" +
                    //         ",(Select GROUP_CONCAT(FTCode) from Item,PurchaseIndentSub PIS Where Item.ItemId=PIS.ItemId and PIS.IndentId=PI.IndentId) As FTCodes from PurchaseIndent PI where CompanyId = " + Variabl.gCompanyId + " ";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["IndentId"].Visible = false;
                    break;

                case "frmAdvanceLicense":
                    tQuery = "select Ad.Id as Id,AD.AdvLicNo as AdvanceLiscNo,(select C.CustName from Customer C where C.CustId = Ad.RefCustId) as Customer,(select I.ItemName from Item I where I.ItemId = ADL.CompId) as PartName from advance_license AD,advance_license_sub ADL where AD.Id = ADL.Id";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);

                    break;
                case "frmBOM":
                    tQuery = "(select Distinct(I.ItemCode) from Item I where I.ItemId = AD.AssmblyID) as Assebmly,(select C.CustName from Customer C where C.CustId = AD.CustId) as Customer from AssemblyDef AD";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);

                    break;

                case "FrmToolCribIssue":
                    tQuery = "select TC.IssId as SlNo,TC.IssId as IssId,TC.IssNo as IssueNo,TC.IssuedDate as IssuedDate,(select UserName from User U  where TC.IssuedBy = U.UserId) as IssuedBy from ToolCribIssue TC";
                    General.Get_DBRec_BindGrid(dGridView, tQuery);
                    dGridView.Columns["IssId"].Visible = false;
                    break;

            }

           LoadCriteria();

            //dGridView.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.EnableResizing;
            //dGridView.AutoSize = true;
            //dGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            //dGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells; 


        }

        public void LoadCriteria()
        {
            frmName = Variabl.gViewForm;
            Variabl.gViewValue = "";
            cboSelectCriterea.Items.Clear();

            switch (frmName)
            {                   
                case "FrmMisc":                    
                    cboSelectCriterea.Items.Add("CompanyName");                   
                    break;

                case "FrmUserEntry":
                    cboSelectCriterea.Items.Add("UserName");
                    break;

                case "FrmAlterUser":                  
                    cboSelectCriterea.Items.Add("User Name");
                    break;

                case "FrmCustomer":                 
                    cboSelectCriterea.Items.Add("Customer Name");
                    cboSelectCriterea.Items.Add("Customer Code");
                    cboSelectCriterea.Items.Add("Address");
                    cboSelectCriterea.Items.Add("TinNo");
                    cboSelectCriterea.Items.Add("CSTNo");
                    break;

                case "FrmCustomerEOU":
                    cboSelectCriterea.Items.Add("License No");
                    break;

                case "FrmVendorEOU":
                    cboSelectCriterea.Items.Add("License No");
                    break;

                case "FrmVendor":           //     
                    cboSelectCriterea.Items.Add("Vendor Name");
                    cboSelectCriterea.Items.Add("Vendor Code");
                    cboSelectCriterea.Items.Add("Address");
                    cboSelectCriterea.Items.Add("TinNo");
                    cboSelectCriterea.Items.Add("CSTNo");
                    break;

                case "FrmSupplier": //
                    cboSelectCriterea.Items.Add("Supplier Name");
                    cboSelectCriterea.Items.Add("Supplier Code");
                    cboSelectCriterea.Items.Add("Address");
                    cboSelectCriterea.Items.Add("TinNo");
                    cboSelectCriterea.Items.Add("CSTNo");
                    break;
                         
                case "FrmTaxMaster":
                    cboSelectCriterea.Items.Add("Tax Type");
                    cboSelectCriterea.Items.Add("Tax Pecentage");
                    break;
                    
                case "FrmItem":
                    
                    cboSelectCriterea.Items.Add("PartNumber");
                    cboSelectCriterea.Items.Add("Category");
                    cboSelectCriterea.Items.Add("ItemName");
                    cboSelectCriterea.Items.Add("CompRefCode");
                    cboSelectCriterea.Items.Add("FTCode");
                    break;

                case "FrmEnquiryItem":
                    cboSelectCriterea.Items.Add("ItemCode");
                    cboSelectCriterea.Items.Add("Category");
                    cboSelectCriterea.Items.Add("ItemName");
                    break;

                case "frmMachine":
                    cboSelectCriterea.Items.Add("MachineName");
                    cboSelectCriterea.Items.Add("MachineModel");
                    break;

                case "frmConsumable":
                    cboSelectCriterea.Items.Add("ConsumableDescription");
                    break;

                case "frmCurrencyType":
                    cboSelectCriterea.Items.Add("CurrencyName");
                    break;

                case "FrmCurrencyConversion":
                    cboSelectCriterea.Items.Add("CurrencyName");
                    break;

                case "frmStores":
                    cboSelectCriterea.Items.Add("StoreName");
                    break;

                case "frmCommunicationMode":
                    cboSelectCriterea.Items.Add("CommunicationMode");
                    break;

                case "frmSpecialprocess":
                    cboSelectCriterea.Items.Add("SpecialProcessName");
                    cboSelectCriterea.Items.Add("ProcessSpecification");
                    break;

                case "frmPartShape":
                    cboSelectCriterea.Items.Add("PartShape");
                    break;

                case "frmPartType":
                    cboSelectCriterea.Items.Add("PartType");
                    break;

                case "frmServices":
                    cboSelectCriterea.Items.Add("ServiceCode");
                    break;

                case "frmDepartment":
                    cboSelectCriterea.Items.Add("DeptName");
                    break;
                case "frmRCDepartment":
                    cboSelectCriterea.Items.Add("Department");
                    break;

                case "frmContractReview":
                    cboSelectCriterea.Items.Add("ReviewDescription");
                    break;

                case "frmConsiderationview":
                    cboSelectCriterea.Items.Add("ConsiderationDescription");
                    break;

                


                case "FrmPurchase":
                    cboSelectCriterea.Items.Add("Inv No");
                    cboSelectCriterea.Items.Add("VendorName");
                    break;

                case "frmPurchaseIndent":
                    cboSelectCriterea.Items.Add("Indent No");
                    cboSelectCriterea.Items.Add("For Part No");
                    cboSelectCriterea.Items.Add("Project");
                    //cboSelectCriterea.Items.Add("VendorName");
                    break;


                case "frmServiceIndent":
                    cboSelectCriterea.Items.Add("Indent No");
                    cboSelectCriterea.Items.Add("PartNo");
                    cboSelectCriterea.Items.Add("Project");
                    //cboSelectCriterea.Items.Add("VendorName");
                    break;
                case "frmPurchaseRFQ":
                    cboSelectCriterea.Items.Add("Indent No");
                    cboSelectCriterea.Items.Add("Rfq No");
                    cboSelectCriterea.Items.Add("Rfq Date");
                    cboSelectCriterea.Items.Add("VendorName");
                    break;

                case "frmServiceRFQ":
                    cboSelectCriterea.Items.Add("Indent No");
                    cboSelectCriterea.Items.Add("Rfq No");
                    cboSelectCriterea.Items.Add("Rfq Date");
                    cboSelectCriterea.Items.Add("VendorName");
                    break;

                case "frmPurchaseQuotation":
                    cboSelectCriterea.Items.Add("RFQ No");
                    cboSelectCriterea.Items.Add("Quote No");
                    cboSelectCriterea.Items.Add("Quote Date");
                    cboSelectCriterea.Items.Add("VendorName");
                    break;

                case "frmServiceQuotation":
                    cboSelectCriterea.Items.Add("Quote Id");
                    cboSelectCriterea.Items.Add("Quote No");
                    cboSelectCriterea.Items.Add("VendorName");
                    break;

                case "FrmPurchasePO":
                    cboSelectCriterea.Items.Add("PO No");
                    cboSelectCriterea.Items.Add("VendorName");
                    cboSelectCriterea.Items.Add("IndentNo");
                    break;

                case "FrmServicePO":
                    cboSelectCriterea.Items.Add("PO No");
                    cboSelectCriterea.Items.Add("VendorName");
                    break;

                case "frmPurchaseGRN":
                    
                    cboSelectCriterea.Items.Add("GRN No");
                    cboSelectCriterea.Items.Add("GRN Date");
                    cboSelectCriterea.Items.Add("Dc No");
                    cboSelectCriterea.Items.Add("PO No");
                    cboSelectCriterea.Items.Add("VendorName");
                    break;

                case "FrmQuotation":                 
                    cboSelectCriterea.Items.Add("Quotation No");
                    cboSelectCriterea.Items.Add("CustomerName");
                    break;

                case "FrmMfgPO":
                    cboSelectCriterea.Items.Add("PO No");
                    cboSelectCriterea.Items.Add("PO Date");
                    cboSelectCriterea.Items.Add("CustomerName");
                    break;

                case "frmPurchaseSCN":
                    cboSelectCriterea.Items.Add("SCNPurchaseNo");
                    cboSelectCriterea.Items.Add("GRNNo");
                    break;

                case "FrmLabourPO":
                    cboSelectCriterea.Items.Add("PO No");
                    cboSelectCriterea.Items.Add("CustomerName");
                    break;

                case "FrmDcInvoice":
                    cboSelectCriterea.Items.Add("Invoice No");
                    cboSelectCriterea.Items.Add("Invoice Date");
                    cboSelectCriterea.Items.Add("PO No");
                    cboSelectCriterea.Items.Add("CustomerName");
                    break;

                case "frmSubConRFQ":
                    cboSelectCriterea.Items.Add("Rfq No");
                    cboSelectCriterea.Items.Add("Rfq Date");
                    cboSelectCriterea.Items.Add("VendorName");
                    break;

                case "frmSubConQuotation":
                    cboSelectCriterea.Items.Add("Quote No");
                    cboSelectCriterea.Items.Add("Quote Date");
                    cboSelectCriterea.Items.Add("VendorName");
                    break;

                case "FrmDCInwardsLGRN":
                    cboSelectCriterea.Items.Add("DC No");
                    cboSelectCriterea.Items.Add("DC Date");
                   // cboSelectCriterea.Items.Add("Operations");
                    cboSelectCriterea.Items.Add("CustomerName");
                    break;

                case "FrmInwardInspection":
                    cboSelectCriterea.Items.Add("II No");
                    cboSelectCriterea.Items.Add("II Date");
                    // cboSelectCriterea.Items.Add("Operations");
                    cboSelectCriterea.Items.Add("PartNo");
                    break;

                case "frmDcInwardsLSCN":
                    cboSelectCriterea.Items.Add("SCNLabId");
                    cboSelectCriterea.Items.Add("GRNNo");
                    cboSelectCriterea.Items.Add("CustomerName");
                    break;
               

                case "FrmDC":
                    cboSelectCriterea.Items.Add("DC No");
                    cboSelectCriterea.Items.Add("DC Date");
                    cboSelectCriterea.Items.Add("PO No");
                    cboSelectCriterea.Items.Add("PO Date");
                    cboSelectCriterea.Items.Add("CustomerName");
                    break;

                case "FrmInvoice":
                    cboSelectCriterea.Items.Add("Invoice No");
                    cboSelectCriterea.Items.Add("CustomerName");
                    break;

                case "FrmDCIncoming":
                    cboSelectCriterea.Items.Add("DC No");
                    cboSelectCriterea.Items.Add("CustomerName");
                    break;

                case "FrmDCOutgoing":
                    cboSelectCriterea.Items.Add("DC No");
                    cboSelectCriterea.Items.Add("CustomerName");
                    break;

                case "FrmInvoiceL":
                    cboSelectCriterea.Items.Add("Invoice No");
                    cboSelectCriterea.Items.Add("CustomerName");
                    break;

                case "FrmStockIssue":
                    cboSelectCriterea.Items.Add("Issue No");
                    cboSelectCriterea.Items.Add("ToWhom");
                    break;


                case "FrmSTN":
                    cboSelectCriterea.Items.Add("STN No");
                    cboSelectCriterea.Items.Add("PrepBy");
                    break;

                case "FrmServiceBills":
                    cboSelectCriterea.Items.Add("Invoice No");
                    cboSelectCriterea.Items.Add("CustomerName");
                    break;

                case "FrmSubConPO":
                    cboSelectCriterea.Items.Add("PO No");
                    cboSelectCriterea.Items.Add("VendorName");
                    break;

                case "FrmDCSubConOut":
                    cboSelectCriterea.Items.Add("DC No");
                    cboSelectCriterea.Items.Add("SupplierName");
                    break;

                case "FrmDCSubConIn":
                    cboSelectCriterea.Items.Add("DC No");
                    cboSelectCriterea.Items.Add("SupplierName");
                    break;
                case "FrmInvoiceSC":
                    cboSelectCriterea.Items.Add("Invoice No");
                    cboSelectCriterea.Items.Add("SupplierName");
                    break;
                case "FrmPayments":
                    cboSelectCriterea.Items.Add("FundTransId");
                    cboSelectCriterea.Items.Add("PartyName");
                    break;
                case "FrmReceipts":
                    cboSelectCriterea.Items.Add("FundTransId");
                    cboSelectCriterea.Items.Add("PartyName");
                    break;

                case "FrmInvoiceProforma":
                    cboSelectCriterea.Items.Add("ProfInvNo");
                    cboSelectCriterea.Items.Add("ProfInvDate");
                    cboSelectCriterea.Items.Add("Customer Name");
                    break;

                case "frmSalesEnquiry":
                    cboSelectCriterea.Items.Add("Enquiry No");
                    cboSelectCriterea.Items.Add("Enquiry Date");
                    cboSelectCriterea.Items.Add("InternalRef EnqNo");
                    cboSelectCriterea.Items.Add("Customer");
                    break;


                case "FrmBankTrans":
                    cboSelectCriterea.Items.Add("BankName");
                    break;
                case "FrmInwardInspectionParams":
                    cboSelectCriterea.Items.Add("Part No");
                    cboSelectCriterea.Items.Add("FT Part Code");
                    break;

                case "frmResumeMangement":
                    cboSelectCriterea.Items.Add("RMId");
                    cboSelectCriterea.Items.Add("FirstName");
                    cboSelectCriterea.Items.Add("LastName");
                    break;

                case "frmInterviewQuestions":
                    cboSelectCriterea.Items.Add("Department");
                    break;

                case "frmHiringCriteria":
                    cboSelectCriterea.Items.Add("Department");
                    cboSelectCriterea.Items.Add("FirstName");
                    cboSelectCriterea.Items.Add("LastName");
                    break;
                case "frmRouteCardTemplate":
                    cboSelectCriterea.Items.Add("RCTNo");
                    cboSelectCriterea.Items.Add("FTPartCode");
                    cboSelectCriterea.Items.Add("PartNo");
                    break;

                    case "frmRouteCardView":
                    cboSelectCriterea.Items.Add("RCTNo");
                    cboSelectCriterea.Items.Add("RCStatusDate");
                    
                    break;



                case "frmLeaveType":
                    cboSelectCriterea.Items.Add("LeaveType");
                    break;

                case "frmMasterforRawMaterials":
                    cboSelectCriterea.Items.Add("MaterialName");
                    cboSelectCriterea.Items.Add("Description");
                    cboSelectCriterea.Items.Add("Specification");

                    break;

                case "frmHSN_Number":
                    cboSelectCriterea.Items.Add("HSNCode");
                    break;

                case "frmSkillType":
                    cboSelectCriterea.Items.Add("SkillType");
                    break;

                case "frmSkillMatrix":
                    cboSelectCriterea.Items.Add("EmployeeName");
                    cboSelectCriterea.Items.Add("EmployeeCode");
                    cboSelectCriterea.Items.Add("Department");
                    break;

                case "frmLeaveFrom":
                    cboSelectCriterea.Items.Add("EmployeeName");
                    cboSelectCriterea.Items.Add("Department");
                    cboSelectCriterea.Items.Add("EmployeeCode");
                   
                    break;

                case "FrmPPCconfiguration":

                    break;

                case "FrmTermsAndConditions":
                    cboSelectCriterea.Items.Add("PartyName");
                    //cboSelectCriterea.Items.Add("");

                    break;

                case "FrmIn_ProcessInspection":
                    cboSelectCriterea.Items.Add("In_ProcessInspectionId");
                    cboSelectCriterea.Items.Add("PartNo");

                    break;


                case "frmOutsourcingIndent":
                    cboSelectCriterea.Items.Add("Indent No");
                    cboSelectCriterea.Items.Add("For Part No");
                    cboSelectCriterea.Items.Add("Project");
                    //cboSelectCriterea.Items.Add("VendorName");
                    break;

                case "frmAdvanceLicense":

                    cboSelectCriterea.Items.Add("AdvanceLiscNo");
                    cboSelectCriterea.Items.Add("Customer");
                    cboSelectCriterea.Items.Add("PartName");
                    //cboSelectCriterea.Items.Add("VendorName");
                    break;

                case "frmMainProcess":
                    cboSelectCriterea.Items.Add("ProcessName");
                    break;

                case "frmInstrumentType":
                    cboSelectCriterea.Items.Add("Description");
                    break;

                case "FrmToolCribIssue":

                    cboSelectCriterea.Items.Add("IssNo");
                    cboSelectCriterea.Items.Add("IssuedDate");
                    cboSelectCriterea.Items.Add("IssuedBy");
                    //cboSelectCriterea.Items.Add("VendorName");
                    break;

            }
        }        

        private void txtSelectText_KeyPress(object sender, KeyPressEventArgs e)
        {
            //ClassValidation.validAlphaNumarric(e);
        }

        private void dGridAddSlno()
        {
            int x = dGridView.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridView.Rows[i - 1].Cells[0].Value = i.ToString();
            }
        }

        private void dGridView_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            dGridAddSlno();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            funSelectGridItem();
        }

        public void funSelectGridItem()
        {
            if (dGridView.RowCount > 0)
            {

                string tId = dGridView.CurrentRow.Cells[1].Value.ToString();
                Variabl.gViewValue = tId;
                Variabl.gIdSelection = true;
                this.Close();
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "No Item is there. Please! Quit.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            Variabl.gIdSelection = false;
            this.Close();
        }

        private void txtSelectText_KeyDown(object sender, KeyEventArgs e)
       {
            if (e.KeyCode == Keys.Enter)
            {
                if (PageValid() == true)
                {
                    LoadGridOnCriteria();
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (PageValid() == true)
            {
                LoadGridOnCriteria();
            }
        }

        private void dGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            funSelectGridItem();
        }


        public bool PageValid()
        {
            if (cboSelectCriterea.SelectedIndex == -1)
            {
                MessageBox.Show(Form.ActiveForm, "Please! Select the Criteria.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                cboSelectCriterea.Focus();
                return false;
            }
            else
            {
                return true;
            }
        }

        public void LoadGridOnCriteria()
        {
            frmName = Variabl.gViewForm;
            Variabl.gViewValue = "";
            string tSelectedCriteria = "";
            string tSelectedTex = "";

            tSelectedCriteria = cboSelectCriterea.Text.Trim();
            tSelectedTex = txtSelectText.Text.Trim();

            tSelectedTex = "%" + tSelectedTex + "%";

            string tQuery = "";
            switch (frmName)
            {
                case "FrmMisc": //Clear
                    switch (tSelectedCriteria)
                    {
                        case "CompanyName":
                            tQuery = "select CompanyId as SlNo, CompanyId as CompanyId, PrintHead as CompanyName from Misc where PrintHead like '" + tSelectedTex + "'";
                            break;
                    }
                    break;


                case "FrmUserEntry": //Clear
                    switch (tSelectedCriteria) 
                    {
                        case "UserName":
                            tQuery = "select UserId as SlNo, UserId as UserId, UserName as UserName from [User] where UserName like  '" + tSelectedTex + "' and  CompanyId = " + Variabl.gCompanyId + "";
                            dGridView.Columns["UserId"].Visible = false;
                            break;
                    }
                    break;

                case "FrmAlterUser": //Clear
                    switch (tSelectedCriteria)
                    {
                        case "User Name":
                            tQuery = "select UserId as User_Id, UserName as User_Name from [tblCreateUser] where UserName like '" + tSelectedTex + "' and  CompanyId = " + Variabl.gCompanyId + "";
                            break;

                        case "Employee Name":
                            tQuery = " select UserId as User_Id, UserName as User_Name ,EM.EmpName as Employee_Name " +
                            " from tblCreateUser CU left outer join tblEmployeeMaster EM on CU.EmpId  = EM.EmpCode " +
                            " where EM.EmpName like '" + tSelectedTex + "' and CU.CompanyId = " + Variabl.gCompanyId + "";
                            break;
                    }
                    break;

                case "FrmCustomer": //Clear
                    switch (tSelectedCriteria)
                    {
                        case "Customer Name":
                            tQuery = "select CustId as SlNo, CustId as CustomerId, VendCode as CustomerCode, CustName as CustomerName, CustAddr as Address, VATRegNo as TinNo, CSTno as CSTNo" +
                                    " from Customer where CustName like  '" + tSelectedTex + "' and CompanyId =  " + Variabl.gCompanyId + " and IsActive=false";
                            dGridView.Columns["CustomerId"].Visible = false;
                            break;

                        case "Customer Code":
                            tQuery = "select CustId as SlNo, CustId as CustomerId, VendCode as CustomerCode, CustName as CustomerName, CustAddr as Address, VATRegNo as TinNo, CSTno as CSTNo" +
                                    " from Customer where VendCode like  '" + tSelectedTex + "' and CompanyId =  " + Variabl.gCompanyId + " and IsActive=false";
                            dGridView.Columns["CustomerId"].Visible = false;
                            break;

                        case "Address":
                            tQuery = "select CustId as SlNo, CustId as CustomerId, VendCode as CustomerCode, CustName as CustomerName, CustAddr as Address, VATRegNo as TinNo, CSTno as CSTNo" +
                                    " from Customer where CustAddr like  '" + tSelectedTex + "' and CompanyId =  " + Variabl.gCompanyId + " and IsActive=false";
                            dGridView.Columns["CustomerId"].Visible = false;
                            break;


                        case "TinNo":
                            tQuery = "select CustId as SlNo, CustId as CustomerId, VendCode as CustomerCode, CustName as CustomerName, CustAddr as Address, VATRegNo as TinNo, CSTno as CSTNo" +
                                    " from Customer where VATRegNo like  '" + tSelectedTex + "' and CompanyId =  " + Variabl.gCompanyId + " and IsActive=false";
                            dGridView.Columns["CustomerId"].Visible = false;
                            break;

                        case "CSTNo":
                            tQuery = "select CustId as SlNo, CustId as CustomerId, VendCode as CustomerCode, CustName as CustomerName, CustAddr as Address, VATRegNo as TinNo, CSTno as CSTNo" +
                                    " from Customer where CSTno like  '" + tSelectedTex + "' and CompanyId =  " + Variabl.gCompanyId + " and IsActive=false";
                            dGridView.Columns["CustomerId"].Visible = false;
                            break;


                    }
                    break;

                case "FrmVendor": //Clear
                    switch (tSelectedCriteria)
                    {
                        case "Vendor Name":
                            tQuery = "select VendId as SlNo, VendId as VendorId, VendorRef as VendorCode, VendName as VendorName, VendAddr as Address, VATRegNo as TinNo, CSTno as CSTNo" +
                                   " from Vendor where VendName like  '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " and IsActive=false";
                            dGridView.Columns["VendorId"].Visible = false;
                            break;

                        case " Vendor Code":
                            tQuery = "select VendId as SlNo, VendId as VendorId, VendorRef as VendorCode, VendName as VendorName, VendAddr as Address, VATRegNo as TinNo, CSTno as CSTNo" +
                                    " from Vendor where VendCode like  '" + tSelectedTex + "' and CompanyId =  " + Variabl.gCompanyId + " and IsActive=false";
                            dGridView.Columns["VendorId"].Visible = false;
                            break;

                        case "Address":
                            tQuery = "select VendId as SlNo, VendId as VendorId, VendorRef as VendorCode, VendName as VendorName, VendAddr as Address, VATRegNo as TinNo, CSTno as CSTNo" +
                                    " from Vendor where CustAddr like  '" + tSelectedTex + "' and CompanyId =  " + Variabl.gCompanyId + " and IsActive=false";
                            dGridView.Columns["VendorId"].Visible = false;
                            break;


                        case "TinNo":
                            tQuery = "select VendId as SlNo, VendId as VendorId, VendorRef as VendorCode, VendName as VendorName, VendAddr as Address, VATRegNo as TinNo, CSTno as CSTNo" +
                                    " from Vendor where VATRegNo like  '" + tSelectedTex + "' and CompanyId =  " + Variabl.gCompanyId + " and IsActive=false";
                            dGridView.Columns["VendorId"].Visible = false;
                            break;

                        case "CSTNo":
                            tQuery = "select VendId as SlNo, VendId as VendorId, VendorRef as VendorCode, VendName as VendorName, VendAddr as Address, VATRegNo as TinNo, CSTno as CSTNo" +
                                    " from Vendor where CSTno like  '" + tSelectedTex + "' and CompanyId =  " + Variabl.gCompanyId + " and IsActive=false";
                            dGridView.Columns["VendorId"].Visible = false;
                            break;
                    }
                    break;
             



                case "FrmCustomerEOU": //Clear
                    switch (tSelectedCriteria)
                    {
                        case "License No":
                            tQuery = "select CustomerId as SlNo, CustomerId as CustomerId, LicenseNo as LicenseNo,FormNo as FormNo, LUTNo as LUTNo" +
                          " from tblCustomerEOU where LicenseNo like  '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + "";

                            break;
                    }
                    break;


                case "FrmVendorEOU": //Clear
                    switch (tSelectedCriteria)
                    {
                        case "License No":
                            tQuery = "select VendId as SlNo, VendId as VendorId, LicenseNo as LicenseNo,FormNo as FormNo, LUTNo as LUTNo" +
                          " from [tblVendorEOU] where LicenseNo like  '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + "";

                            break;
                    }
                    break;

                case "frmSalesEnquiry":
                    switch (tSelectedCriteria)
                    {
                        case "Enquiry No":
                            tQuery = "select ES.EnquiryId as SlNo, ES.EnquiryId as EnquiryId,ES.EnquiryNo as EnquiryNo,ES.EnquiryDate as EnquiryDate,ES.InternalRefEnqNo as InternalRefEnqNo," +
                                    "(select CustName from Customer where CustId = ES.CustId) as CustName" +
                                    " from enquirysales ES where ES.EnquiryNo like '%" + tSelectedTex + "' AND ES.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["EnquiryId"].Visible = false;
                            break;

                        case "Enquiry Date":
                            tQuery = "select ES.EnquiryId as EnquiryId,ES.EnquiryNo as EnquiryNo,ES.EnquiryDate as EnquiryDate,ES.InternalRefEnqNo as InternalRefEnqNo," +
                                    "(select CustName from Customer where CustId = ES.CustId) as CustName" +
                                    " from enquirysales ES where ES.EnquiryDate like '%" + tSelectedTex + "' AND ES.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["EnquiryId"].Visible = false;
                            break;

                        case "InternalRef EnqNo":
                            tQuery = "select ES.EnquiryId as EnquiryId,ES.EnquiryNo as EnquiryNo,ES.EnquiryDate as EnquiryDate,ES.InternalRefEnqNo as InternalRefEnqNo," +
                                    "(select CustName from Customer where CustId = ES.CustId) as CustName" +
                                    " from enquirysales ES where ES.InternalRefEnqNo like '%" + tSelectedTex + "' AND ES.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["EnquiryId"].Visible = false;
                            break;

                        case "Customer":

                            tQuery = "select ES.EnquiryId as EnquiryId,ES.EnquiryNo as EnquiryNo,ES.EnquiryDate as EnquiryDate,ES.InternalRefEnqNo as InternalRefEnqNo," +
                                     "CM.CustName as CustName from Customer CM INNER JOIN enquirysales ES ON CM.CustId = ES.CustId " +
                                     "where CM.CustName like '" + tSelectedTex + "' and ES.CompanyId=" + Variabl.gCompanyId + "";
                            dGridView.Columns["EnquiryId"].Visible = false;
                            break;

                    }
                    break;



                case "FrmSupplier": //Clear
                    switch (tSelectedCriteria)
                    {
                        case "Supplier Name":
                            tQuery = "select SuppId as SlNo, SuppId as SupplierId, VendCode as SupplierCode, SuppName as SupplierName, SuppAddr as Address, VATRegNo as TinNo, CstNo as CSTNo" +
                                   " from [Supplier] where SuppName like  '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " and IsActive=false";
                            dGridView.Columns["SupplierId"].Visible = false;
                            break;

                        case "Supplier Code":
                            tQuery = "select SuppId as SlNo, SuppId as SupplierId, VendCode as SupplierCode, SuppName as SupplierName, SuppAddr as Address, VATRegNo as TinNo, CstNo as CSTNo" +
                                    " from [Supplier] where VendCode like  '" + tSelectedTex + "' and CompanyId =  " + Variabl.gCompanyId + " and IsActive=false";
                            dGridView.Columns["SupplierId"].Visible = false;
                            break;

                        case "Address":
                            tQuery = "select SuppId as SlNo, SuppId as SupplierId, VendCode as SupplierCode, SuppName as SupplierName, SuppAddr as Address, VATRegNo as TinNo, CstNo as CSTNo" +
                                    " from [Supplier] where SuppAddr like  '" + tSelectedTex + "' and CompanyId =  " + Variabl.gCompanyId + " and IsActive=false";
                            dGridView.Columns["SupplierId"].Visible = false;
                            break;


                        case "TinNo":
                            tQuery = "select SuppId as SlNo, SuppId as SupplierId, VendCode as SupplierCode, SuppName as SupplierName, SuppAddr as Address, VATRegNo as TinNo, CstNo as CSTNo" +
                                    " from [Supplier] where VATRegNo like  '" + tSelectedTex + "' and CompanyId =  " + Variabl.gCompanyId + " and IsActive=false";
                            dGridView.Columns["SupplierId"].Visible = false;
                            break;

                        case "CSTNo":
                            tQuery = "select SuppId as SlNo, SuppId as SupplierId, VendCode as SupplierCode, SuppName as SupplierName, SuppAddr as Address, VATRegNo as TinNo, CstNo as CSTNo" +
                                    " from [Supplier] where CSTno like  '" + tSelectedTex + "' and CompanyId =  " + Variabl.gCompanyId + " and IsActive=false";
                            dGridView.Columns["SupplierId"].Visible = false;
                            break;

                    }
                    break;

                case "FrmTaxMaster":
                    switch (tSelectedCriteria)
                    {
                        case "Tax Type":
                            tQuery = "select Taxid as SlNo, Taxid as Tax_Id, TaxType as TaxType, TaxPercentage as Tax_Percent from tblTaxMaxter " +
                           "where TaxType like  '" + tSelectedTex + "' and CompanyId =  '" + Variabl.gCompanyId + "'";
                            break;

                        case "Tax Pecentage":
                            tQuery = "select Taxid as SlNo, Taxid as Tax_Id, TaxType as TaxType, TaxPercentage as Tax_Percent from tblTaxMaxter " +
                           "where TaxPercentage like  '" + tSelectedTex + "' and CompanyId =  '" + Variabl.gCompanyId + "'";
                            break;
                    }
                    break;


                case "FrmItem":
                    switch (tSelectedCriteria)
                    {
                        case "FTCode":
                            tQuery = "SELECT PD.ItemId as SlNo, PD.ItemId as ItemId, PD.ItemCode as PartNumber ,PD.CompRefNo as CompRefCode ,CONCAT('FT-I-',PD.FTCode) as FTCode  , PD.ItemName as ItemName, PD.MeasureUnit as Unit, PD.Rate as Rate " +
                           "FROM Item PD  where PD.FTCode like '" + tSelectedTex + "' and PD.CompanyId = " + Variabl.gCompanyId + " and PD.Hide=false order by PD.ItemId";
                            dGridView.Columns["ItemId"].Visible = false;
                            break;


                        case "CompRefCode":
                            tQuery = "SELECT PD.ItemId as SlNo, PD.ItemId as ItemId, PD.ItemCode as PartNumber ,PD.CompRefNo as FTPartCode ,CONCAT('FT-I-',PD.FTCode) as FTCode  , PD.ItemName as ItemName, PD.MeasureUnit as Unit, PD.Rate as Rate " +
                           "FROM Item PD  where PD.CompRefNo like '" + tSelectedTex + "' and PD.CompanyId = " + Variabl.gCompanyId + " and PD.Hide=false order by PD.ItemId";
                            dGridView.Columns["ItemId"].Visible = false;
                            break;


                        case "PartNumber":
                            tQuery = "SELECT PD.ItemId as SlNo, PD.ItemId as ItemId, PD.ItemCode as PartNumber ,PD.CompRefNo as FTPartCode ,CONCAT('FT-I-',PD.FTCode) as FTCode  , PD.ItemName as ItemName, PD.MeasureUnit as Unit, PD.Rate as Rate " +
                           "FROM Item PD  where PD.ItemCode like '" + tSelectedTex + "' and PD.CompanyId = " + Variabl.gCompanyId + " and PD.Hide=false order by PD.ItemId";
                            dGridView.Columns["ItemId"].Visible = false;
                            break;

                        case "Category":                          
                            tQuery = "SELECT PD.ItemId as SlNo, PD.ItemId as ItemId,PD.ItemCode as PartNumber ,PD.CompRefNo as FTPartCode ,CONCAT('FT-I-',PD.FTCode) as FTCode  , CC.CategoryName as Category, PD.ItemName as ItemName, PD.MeasureUnit as Unit, PD.Rate as Rate " +
                           "FROM Category CC INNER JOIN Item PD ON CC.CategoryCode = PD.CategoryCode where CC.CategoryName like '" + tSelectedTex + "' and PD.CompanyId = " + Variabl.gCompanyId + " and PD.Hide=false order by PD.ItemId";
                            dGridView.Columns["ItemId"].Visible = false;
                            break;

                        case "ItemName": 
                            tQuery = "SELECT PD.ItemId as SlNo, PD.ItemId as ItemId, PD.ItemCode as PartNumber ,PD.CompRefNo as FTPartCode , CC.CategoryName as Category, PD.ItemName as ItemName, PD.MeasureUnit as Unit, PD.Rate as Rate " +
                            "FROM Category CC INNER JOIN Item PD ON CC.CategoryCode = PD.CategoryCode where PD.ItemName like '" + tSelectedTex + "' and PD.CompanyId = " + Variabl.gCompanyId + " and PD.Hide=false order by PD.ItemId";
                            dGridView.Columns["ItemId"].Visible = false;
                            break;
                    }
                    break;

                case "FrmEnquiryItem":
                    switch (tSelectedCriteria)
                    {
                        case "ItemCode":
                            tQuery = "SELECT PD.ItemId as SlNo, PD.ItemId as ItemId, PD.ItemCode as ItemCode, CC.CategoryName as Category, PD.ItemName as ItemName, PD.MeasureUnit as Unit, PD.Rate as Rate " +
                           "FROM Category CC INNER JOIN EnquiryItem PD ON CC.CategoryCode = PD.CategoryCode where PD.ItemCode like '" + tSelectedTex + "' and PD.CompanyId = " + Variabl.gCompanyId + " and PD.Hide=false order by PD.ItemId";
                            dGridView.Columns["ItemId"].Visible = false;
                            break;

                        case "Category":
                            tQuery = "SELECT PD.ItemId as SlNo, PD.ItemId as ItemId, PD.ItemCode as ItemCode, CC.CategoryName as Category, PD.ItemName as ItemName, PD.MeasureUnit as Unit, PD.Rate as Rate " +
                           "FROM Category CC INNER JOIN EnquiryItem PD ON CC.CategoryCode = PD.CategoryCode where CC.CategoryName like '" + tSelectedTex + "' and PD.CompanyId = " + Variabl.gCompanyId + " and PD.Hide=false order by PD.ItemId";
                            dGridView.Columns["ItemId"].Visible = false;
                            break;

                        case "ItemName":
                            tQuery = "SELECT PD.ItemId as SlNo, PD.ItemId as ItemId, PD.ItemCode as ItemCode, CC.CategoryName as Category, PD.ItemName as ItemName, PD.MeasureUnit as Unit, PD.Rate as Rate " +
                            "FROM Category CC INNER JOIN EnquiryItem PD ON CC.CategoryCode = PD.CategoryCode where PD.ItemName like '" + tSelectedTex + "' and PD.CompanyId = " + Variabl.gCompanyId + " and PD.Hide=false order by PD.ItemId";
                            dGridView.Columns["ItemId"].Visible = false;
                            break;
                    }
                    break;


                case "frmMachine":
                    switch (tSelectedCriteria)
                    {
                        case "MachineName":

                            tQuery = "select MachId as SlNo,  MachId as MachineId, MachineName, MachineCapacity, MachineModel, MachineAccuracy" +
                                 " from Machine where MachineName like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["MachineId"].Visible = false;
                            break;

                        case "MachineModel":
                            tQuery = "select MachId as SlNo, MachId as MachineId,  MachineName, MachineCapacity, MachineModel, MachineAccuracy" +
                                 " from Machine where MachineModel like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["MachineId"].Visible = false;
                            break;
                    }
                    break;

                case "frmConsumable":
                    switch (tSelectedCriteria)
                    {
                        case "ConsumableDescription":
                            tQuery = "select Consumableid as SlNo, Consumableid as Id, ConsumablecDescription as ConsumableDescription" +
                                " from Consumable where ConsumablecDescription like '" + tSelectedTex + "' and  CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["Id"].Visible = false;
                            break;   
                    }
                    break;


                case "frmCurrencyType":
                    switch (tSelectedCriteria)
                    {
                        case "CurrencyName":
                            tQuery = "select CurrencyId as SlNo,CurrencyId as Id, CurrencyName,Symbol" +
                                     "from CurrencyType where CurrencyName like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["Id"].Visible = false;
                            break;

                       
                    }
                    break;


                case "FrmCurrencyConversion":
                    switch (tSelectedCriteria)
                    {
                        case "CurrencyName":
                            tQuery = "select CurrencyId as SlNo,CurrencyId as Id,(select CurrencyName from currencytype where CurrencyId = CC.CurrencyId) as CustName" +
                                     "from currencyconversion CC where (select CurrencyName from currencytype where CurrencyId = CC.CurrencyId) like '" + tSelectedTex + "'  ";

                            dGridView.Columns["Id"].Visible = false;
                            break;


                    }
                    break;

                case "frmStores":
                    switch (tSelectedCriteria)
                    {
                        case "StoreName":
                            tQuery = "select Id as SlNo,Id as Id,  StoreName" +
                                     " from Stores where  StoreName like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["Id"].Visible = false;
                            break;
                    }
                    break;

                case "frmCommunicationMode":
                    switch (tSelectedCriteria)
                    {
                        case "CommunicationMode":
                            tQuery = "select Id as SlNo,Id, CommunicationMode" +
                                     " from CommunicationMode where CommunicationMode like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";

                            dGridView.Columns["Id"].Visible = false;
                            break;

                    }
                    break;

                case "frmSpecialprocess":
                    switch (tSelectedCriteria)
                    {
                        case "SpecialProcessName":


                            tQuery = "select SProcessid as SlNo,SProcessid as Id,ProcessName as SpecialProcessName, ProcessSpecification" +
                                     " from specialprocess where ProcessName like '%" + tSelectedTex + "%' and  CompanyId = " + Variabl.gCompanyId + "  ";
                            dGridView.Columns["Id"].Visible = false;
                            break;

                        case "ProcessSpecification":
                            tQuery = "select SProcessid as SlNo,SProcessid as Id,ProcessName as SpecialProcessName, ProcessSpecification" +
                                      " from specialprocess where  ProcessSpecification like '%" + tSelectedTex + "%' and  CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["Id"].Visible = false;
                            break;
                    }
                    break;
                case "frmMainProcess":
                    switch (tSelectedCriteria)
                    {
                        case "ProcessName":
                            tQuery = "select ProcId as SlNo,ProcId as Id,ProcName as ProcessName" +
                             " from Process where ProcName like '%" + tSelectedTex + "%' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["Id"].Visible = false;
                            break;

                    }
                    break;

                //case "frmPurchaseSCN":
                //    cboSelectCriterea.Items.Add("SCNPurchaseId");
                //    cboSelectCriterea.Items.Add("VendorName");
                //    break;

                //case "frmPurchaseSCN":
                //    tQuery = "select SCN.SCNPurchaseId as SlNo,SCN.SCNPurchaseId as SCNPurchaseId, SCN.InvId as GRNNo,SCN.SCNPurchaseDate as SCNDate," +
                //    "(select VendName from Vendor where VendId = SCN.VendId) as VendorName" +
                //    " from Purchase SCN where SCNPurchaseId != 0 and CompanyId =  " + Variabl.gCompanyId + " ";
                //    General.Get_DBRec_BindGrid(dGridView, tQuery);
                //    //  dGridView.Columns["SCNPurchaseId"].Visible = false;
                //    break;





                case "frmPartShape":
                    switch (tSelectedCriteria)
                    {
                        case "PartShape":
                            tQuery = "select Id as SlNo,Id, PShape as PartShape" +
                                     " from PartShape where  PShape like '" + tSelectedTex + "' and  CompanyId = " + Variabl.gCompanyId + " ";

                            dGridView.Columns["Id"].Visible = false;
                            break;

                    }
                    break;

                case "frmPartType":
                    switch (tSelectedCriteria)
                    {
                        case "PartShape":

                            tQuery = "select Id as SlNo,Id,PartType " +
                                     " from PartType where  PartType like '" + tSelectedTex + "' and  CompanyId = " + Variabl.gCompanyId + " ";
                            

                            dGridView.Columns["Id"].Visible = false;
                            break;

                    }
                    break;

                case "frmServices":
                    switch (tSelectedCriteria)
                    {
                        case "ServiceCode":

                            tQuery = "select Id as SlNo,Id,ServiceCode,ServiceDesc " +
                                     " from Services where  ServiceCode like '" + tSelectedTex + "' ";


                            dGridView.Columns["Id"].Visible = false;
                            break;

                    }
                    break;

                case "frmDepartment":
                    switch (tSelectedCriteria)
                    {
                        case "DeptName":

                            tQuery = "select Id as SlNo,Id,DeptName " +
                                     " from Department where  DeptName like '" + tSelectedTex + "' and  CompanyId = " + Variabl.gCompanyId + " ";


                            dGridView.Columns["Id"].Visible = false;
                            break;

                    }
                    break;

                case "frmRCDepartment":
                    switch (tSelectedCriteria)
                    {
                        case "Department":

                            tQuery = "select Id as SlNo,Id,Department,DeptWorkingHrs as DepartmentWorkingHrs,AvailableResources,TotalAvailableResources " +
                                     " from rcdepartment where  Department like '" + tSelectedTex + "'  ";


                            dGridView.Columns["Id"].Visible = false;
                            break;

                    }
                    break;

                case "frmContractReview":
                    switch (tSelectedCriteria)
                    {
                        case "ReviewDescription":
                            tQuery = "select Id as SlNo,Id,ReviewDescription " +
                            " from ContractReview where ReviewDescription like '" + tSelectedTex + "' and   CompanyId = " + Variabl.gCompanyId + " "; 

                            dGridView.Columns["Id"].Visible = false;
                            break;

                    }
                    break;

                case "frmConsiderationview":
                    switch (tSelectedCriteria)
                    {
                        case "ConsiderationDescription":
                            tQuery = "select Id as SlNo,Id,ConsiderationDescription " +
                            " from considerationview where ConsiderationDescription like '" + tSelectedTex + "' and   CompanyId = " + Variabl.gCompanyId + " ";

                            dGridView.Columns["Id"].Visible = false;
                            break;

                    }
                    break;





               


                case "FrmPurchase":
                    switch (tSelectedCriteria)
                    {
                        case "Inv No":
                            tQuery = "select InvId as SlNo,InvId as InvId,InvNo as InvoiceNo,Format(InvDate,'dd/mm/yyyy') as InvoiceDate," +
                                     "(select VendName from Vendor where VendId = PI.VendId) as VendorName,PONo as PONo,TotVal as TotVal from purchaseinvoice PI where InvNo like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["InvId"].Visible = false;
                            break;


                        case "VendorName":
                            tQuery = "select InvId as SlNo,InvId as InvId,InvNo as InvoiceNo,Format(InvDate,'dd/mm/yyyy') as InvoiceDate,VM.VendName as VendName,PONo as PONo,TotVal as TotVal from [Vendor] VM INNER JOIN purchaseinvoice PI ON VM.VendId = PI.VendId" +
                                 " where VM.VendName like '" + tSelectedTex + "' and PI.CompanyId = " + Variabl.gCompanyId + "";
                            dGridView.Columns["InvId"].Visible = false;
                            break;
                    }
                    break;


                case "frmPurchaseIndent":
                   switch (tSelectedCriteria)
                    {
                        case "Indent No":
                            tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ServiceCode from services I where PSI.ItemId = I.Id) as ForPartNo from serviceindent PI,serviceindentsub PSI where PI.IndentId =PSI.IndentId  AND PI.IndentNo like '" + tSelectedTex + "' AND PI.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "PartNo":
                            tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ServiceCode from services I where PSI.ItemId = I.Id) as ForPartNo from serviceindent PI,serviceindentsub PSI, Item I where PI.IndentId =PSI.IndentId AND PSI.ItemId = I.Id AND I.ServiceCode like '%" + tSelectedTex + "' AND PI.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "Project":
                            tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ServiceCode from services I where PSI.ItemId = I.Id) as ForPartNo from serviceindent PI,serviceindentsub PSI,projects P where PI.ProjectId = P.Id and  P.ProjectName like '" + tSelectedTex + "'   And  PI.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        //case "VendorName":

                        //    tQuery = "select PI.IndentId as SlNo, PI.IndentId as IndentId, PI.IndentNo as IndentNo, PI.IndentDate as IndentDate," +
                        //             "VM.VendName as VendName from Vendor VM INNER JOIN PurchaseIndent PI ON VM.VendId = PI.VendId " +
                        //             "where VM.VendName like '" + tSelectedTex + "' and PI.CompanyId=" + Variabl.gCompanyId + "";
                        //    dGridView.Columns["SlNo"].Visible = false;
                        //    break;
                    }
                    break;

                case "frmServiceIndent":
                    switch (tSelectedCriteria)
                    {
                        case "Indent No":
                            tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ItemCode from item I where PSI.ForPartNoId = I.ItemId) as ForPartNo from PurchaseIndent PI,purchaseindentsub PSI where PI.IndentId =PSI.IndentId  AND PI.IndentNo like '" + tSelectedTex + "' AND PI.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "For Part No":
                            tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ItemCode from item I where PSI.ForPartNoId = I.ItemId) as ForPartNo from PurchaseIndent PI,purchaseindentsub PSI, Item I where PI.IndentId =PSI.IndentId AND PSI.ForPartNoId = I.ItemId AND I.ItemCode like '%" + tSelectedTex + "' AND PI.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "Project":
                            tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ItemCode from item I where PSI.ForPartNoId = I.ItemId) as ForPartNo from PurchaseIndent PI,purchaseindentsub PSI,projects P where PI.ProjectId = P.Id and  P.ProjectName like '" + tSelectedTex + "'   And  PI.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                            //case "VendorName":

                            //    tQuery = "select PI.IndentId as SlNo, PI.IndentId as IndentId, PI.IndentNo as IndentNo, PI.IndentDate as IndentDate," +
                            //             "VM.VendName as VendName from Vendor VM INNER JOIN PurchaseIndent PI ON VM.VendId = PI.VendId " +
                            //             "where VM.VendName like '" + tSelectedTex + "' and PI.CompanyId=" + Variabl.gCompanyId + "";
                            //    dGridView.Columns["SlNo"].Visible = false;
                            //    break;
                    }
                    break;

                case "frmPurchaseRFQ":
                    switch (tSelectedCriteria)
                    {
                        case "Indent No":
                            tQuery = "select PQ.RfqId as SlNo,PQ.RfqId as RfqId, (Select IndentNo from PurchaseIndent Where IndentId=PQ.IndentId) as IndentNo , PQ.RfqNo as RfqNo,PQ.RfqDate as RfqDate," +
                                    "(select VendName from Vendor where VendId = PQ.VendId) as VendName" +
                                    " from purchaserfq PQ where PQ.IndentId in (select IndentId from PurchaseIndent Where IndentNo like '" + tSelectedTex + "') AND PQ.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "Rfq No":
                            tQuery = "select PQ.RfqId as SlNo,PQ.RfqId as RfqId,PQ.RfqNo as RfqNo,PQ.RfqDate as RfqDate," +
                                    "(select VendName from Vendor where VendId = PQ.VendId) as VendName" +
                                    " from purchaserfq PQ where PQ.RfqNo like '%" + tSelectedTex + "' AND PQ.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "Rfq Date":
                            tQuery = "select PQ.RfqId as SlNo,PQ.RfqId as RfqId,PQ.RfqNo as RfqNo,PQ.RfqDate as RfqDate," +
                                    "(select VendName from Vendor where VendId = PQ.VendId) as VendName" +
                                    " from purchaserfq PQ where PQ.RfqDate like '%" + tSelectedTex + "' AND PQ.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "VendorName":

                            tQuery = "select PQ.RfqId as SlNo, PQ.RfqId as RfqId, PQ.RfqNo as RfqNo, PQ.RfqDate as RfqDate," +
                                     "VM.VendName as VendName from Vendor VM INNER JOIN purchaserfq PQ ON VM.VendId = PQ.VendId " +
                                     "where VM.VendName like '" + tSelectedTex + "' and PQ.CompanyId=" + Variabl.gCompanyId + "";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;
                    }
                    break;

                case "frmServiceRFQ":
                    switch (tSelectedCriteria)
                    {
                        case "Indent No":
                            tQuery = "select PQ.RfqId as SlNo,PQ.RfqId as RfqId, (Select IndentNo from ServiceIndent Where IndentId=PQ.IndentId) as IndentNo , PQ.RfqNo as RfqNo,PQ.RfqDate as RfqDate," +
                                    "(select VendName from Vendor where VendId = PQ.VendId) as VendName" +
                                    " from ServiceRFQ PQ where PQ.IndentId in (select IndentId from ServiceIndent Where IndentNo like '" + tSelectedTex + "') AND PQ.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "Rfq No":
                            tQuery = "select PQ.RfqId as SlNo,PQ.RfqId as RfqId,PQ.RfqNo as RfqNo,PQ.RfqDate as RfqDate," +
                                    "(select VendName from Vendor where VendId = PQ.VendId) as VendName" +
                                    " from ServiceRFQ PQ where PQ.RfqNo like '%" + tSelectedTex + "' AND PQ.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "Rfq Date":
                            tQuery = "select PQ.RfqId as SlNo,PQ.RfqId as RfqId,PQ.RfqNo as RfqNo,PQ.RfqDate as RfqDate," +
                                    "(select VendName from Vendor where VendId = PQ.VendId) as VendName" +
                                    " from ServiceRFQ PQ where PQ.RfqDate like '%" + tSelectedTex + "' AND PQ.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "VendorName":

                            tQuery = "select PQ.RfqId as SlNo, PQ.RfqId as RfqId, PQ.RfqNo as RfqNo, PQ.RfqDate as RfqDate," +
                                     "VM.VendName as VendName from Vendor VM INNER JOIN ServiceRFQ PQ ON VM.VendId = PQ.VendId " +
                                     "where VM.VendName like '" + tSelectedTex + "' and PQ.CompanyId=" + Variabl.gCompanyId + "";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;
                    }
                    break;

                case "frmPurchaseQuotation":
                    switch (tSelectedCriteria)
                    {
                        case "RFQ No":
                            tQuery = "select PQ.QuoteId as SlNo,PQ.QuoteId as QuoteId, (Select RfqNo from PurchaseRFQ Where PurchaseRFQ.RFQId= PQ.RfqId) as RFQNo, PQ.QuoteNo as QuoteNo,PQ.QuoteDate as QuoteDate," +
                                    "(select VendName from Vendor where VendId = PQ.VendId) as VendName" +
                                    " from purchasequote PQ where PQ.RfqId in (Select RfqId from PurchaseRFQ Where RFQNo like '%" + tSelectedTex + "') AND PQ.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "Quote No":
                            tQuery = "select PQ.QuoteId as SlNo,PQ.QuoteId as QuoteId,PQ.QuoteNo as QuoteNo,PQ.QuoteDate as QuoteDate," +
                                    "(select VendName from Vendor where VendId = PQ.VendId) as VendName" +
                                    " from purchasequote PQ where PQ.QuoteNo like '%" + tSelectedTex + "' AND PQ.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "Quote Date":
                            tQuery = "select PQ.QuoteId as SlNo,PQ.QuoteId as QuoteId,PQ.QuoteNo as QuoteNo,PQ.QuoteDate as QuoteDate," +
                                    "(select VendName from Vendor where VendId = PQ.VendId) as VendName" +
                                    " from purchasequote PQ where PQ.QuoteDate like '%" + tSelectedTex + "' AND PQ.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "VendorName":

                            tQuery = "select PQ.QuoteId as SlNo, PQ.QuoteId as QuoteId, PQ.QuoteNo as QuoteNo, PQ.QuoteDate as QuoteDate," +
                                     "VM.VendName as VendName from Vendor VM INNER JOIN purchasequote PQ ON VM.VendId = PQ.VendId " +
                                     "where VM.VendName like '" + tSelectedTex + "' and PQ.CompanyId=" + Variabl.gCompanyId + "";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;
                    }
                    break;

                case "frmServiceQuotation":
                    switch (tSelectedCriteria)
                    {
                        case "Quote Id":
                            tQuery = "select PQ.QuoteId as SlNo,PQ.QuoteId as QuoteId,PQ.QuoteNo as QuoteNo,PQ.QuoteDate as QuoteDate," +
                                    "(select VendName from Vendor where VendId = PQ.VendId) as VendName" +
                                    " from ServiceQuotation PQ where PQ.QuoteId like '%" + tSelectedTex + "' AND PQ.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "Quote No":
                            tQuery = "select PQ.QuoteId as SlNo,PQ.QuoteId as QuoteId,PQ.QuoteNo as QuoteNo,PQ.QuoteDate as QuoteDate," +
                                    "(select VendName from Vendor where VendId = PQ.VendId) as VendName" +
                                    " from ServiceQuotation PQ where PQ.QuoteNo like '%" + tSelectedTex + "' AND PQ.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        

                        case "VendorName":

                            tQuery = "select PQ.QuoteId as SlNo, PQ.QuoteId as QuoteId, PQ.QuoteNo as QuoteNo, PQ.QuoteDate as QuoteDate," +
                                     "VM.VendName as VendName from Vendor VM INNER JOIN ServiceQuotation PQ ON VM.VendId = PQ.VendId " +
                                     "where VM.VendName like '" + tSelectedTex + "' and PQ.CompanyId=" + Variabl.gCompanyId + "";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;
                    }
                    break;

                case "FrmPurchasePO":
                    switch (tSelectedCriteria)
                    {
                        case "PO No":
                            tQuery = "select PO.POId as SlNo,PO.POId as POId,PO.PONo as PONo,RevisionNo as RevNo,PO.PODate as PODate," +
                                    "(select VendName from Vendor where VendId = PO.VendId) as VendName" +
                                    " from purchpo PO where PO.PONo like '%" + tSelectedTex + "' AND PO.CompanyId = " + Variabl.gCompanyId + " Order by PO.PODate ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;


                        case "VendorName":

                            tQuery = "select PO.POId as SlNo, PO.POId as POId, PO.PONo as PONo,RevisionNo as RevNo, PO.PODate as PODate," +
                                     "VM.VendName as VendName from Vendor VM INNER JOIN purchpo PO ON VM.VendId = PO.VendId " +
                                     "where VM.VendName like '" + tSelectedTex + "' and PO.CompanyId=" + Variabl.gCompanyId + "";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "IndentNo":

                            tQuery = "select PO.POId as SlNo, PO.POId as POId, PO.PONo as PONo,RevisionNo as RevNo, PO.PODate as PODate," +
                                     "VM.VendName as VendName, I.IndentNo as IndentNo from Vendor VM,purchpo PO,PurchaseIndent I Where VM.VendId = PO.VendId and I.IndentId=PO.IndentId " +
                                     "And I.IndentNo like '" + tSelectedTex + "' and PO.CompanyId=" + Variabl.gCompanyId + "";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;
                    }
                    break;

                case "FrmServicePO":
                    switch (tSelectedCriteria)
                    {
                        case "PO No":
                            tQuery = "select PO.POId as SlNo,PO.POId as POId,PO.PONo as PONo,PO.PODate as PODate," +
                                    "(select VendName from Vendor where VendId = PO.VendId) as VendName" +
                                    " from Servicepo PO where PO.PONo like '%" + tSelectedTex + "' AND PO.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;


                        case "VendorName":

                            tQuery = "select PO.POId as SlNo, PO.POId as POId, PO.PONo as PONo, PO.PODate as PODate," +
                                     "VM.VendName as VendName from Vendor VM INNER JOIN ServicePO PO ON VM.VendId = PO.VendId " +
                                     "where VM.VendName like '" + tSelectedTex + "' and PO.CompanyId=" + Variabl.gCompanyId + "";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;
                    }
                    break;

                case "frmPurchaseGRN":
                    switch (tSelectedCriteria)
                    {
                        case "GRN No":
                            tQuery = "select PS.InvId as SlNo,PS.InvId as Invid,PS.GRNNo as GRNNo,PS.GRNDate as GRNDate,PS.DcNo as DcNo,(select PONo from purchpo where POId = PS.PONo ) as PONo," +
                                    "(select VendName from Vendor where VendId = PS.VendId) as VendName" +
                                    " from purchase PS where PS.InvId like '%" + tSelectedTex + "' AND PS.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "GRN Date":
                            tQuery = "select PS.InvId as SlNo,PS.InvId as Invid,PS.GRNNo as GRNNo,PS.GRNDate as GRNDate,PS.DcNo as DcNo,(select PONo from purchpo where POId = PS.PONo ) as PONo," +
                                    "(select VendName from Vendor where VendId = PS.VendId) as VendName" +
                                    " from purchase PS where PS.GRNDate like '%" + tSelectedTex + "' AND PS.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "Dc No":
                            tQuery = "select PS.InvId as SlNo,PS.InvId as Invid,PS.GRNNo as GRNNo,PS.GRNDate as GRNDate,PS.DcNo as DcNo,(select PONo from purchpo where POId = PS.PONo ) as PONo," +
                                    "(select VendName from Vendor where VendId = PS.VendId) as VendName" +
                                    " from purchase PS where PS.DcNo like '%" + tSelectedTex + "' AND PS.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "PO No":
                            tQuery = "select PS.InvId as SlNo,PS.InvId as Invid,PS.GRNNo as GRNNo,PS.GRNDate as GRNDate,PS.DcNo as DcNo,(select PONo from purchpo where POId = PS.PONo ) as PONo," +
                                    "(select VendName from Vendor where VendId = PS.VendId) as VendName" +
                                    " from purchase PS,purchpo PO where PO.PONo like '%" + tSelectedTex + "' AND PS.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "VendorName":

                            tQuery = "select PS.InvId as SlNo,PS.InvId as Invid,PS.GRNNo as GRNNo,PS.GRNDate as GRNDate,PS.DcNo as DcNo,(select PONo from purchpo where POId = PS.PONo ) as PONo," +
                                     "VM.VendName as VendName from Vendor VM INNER JOIN purchase PS ON VM.VendId = PS.VendId " +
                                     "where VM.VendName like '" + tSelectedTex + "' and PS.CompanyId=" + Variabl.gCompanyId + "";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;
                    }
                    break;

                case "frmPurchaseSCN":
                    switch (tSelectedCriteria)
                    {
                        case "SCNPurchaseNo":

                            tQuery = "select SCN.SCNPurchaseId as Slno,SCN.SCNPurchaseId as SCNId,SCN.PurchSCNNo as SCNNo,P.GRNNo as GRNNo, V.VendName as VendorName from PurchaseSCN SCN,purchase P,Vendor V where P.InvId = SCN.InvId and P.VendId = V.VendId and SCN.PurchSCNNo like '%" + tSelectedTex + "'";

                            //tQuery = "select SCN.SCNPurchaseId as SlNo,SCN.SCNPurchaseId as SCNPurchaseId,SCN.PurchSCNNo as PurchaseSCNNo,SCN.InvId as GRNNo,SCN.SCNPurchaseDate as SCNDate," +
                            //        "(select distinct(V.VendName) as VendorName from Vendor V,purchase P where V.VendId = P.VendId and P.InvId = SCN.InvId ) as VendName" +
                            //        " from purchasescn SCN   where SCN.PurchSCNNo like '%" + tSelectedTex + "' ";
                            dGridView.Columns["SlNo"].Visible = false;
                            dGridView.Columns["SCNId"].Visible = false;
                            break;

                        case "GRNNo":

                            tQuery = "select SCN.SCNPurchaseId as Slno,SCN.SCNPurchaseId as SCNId,SCN.PurchSCNNo as SCNNo,P.GRNNo as GRNNo, V.VendName as VendorName from PurchaseSCN SCN,purchase P,Vendor V where P.InvId = SCN.InvId and P.VendId = V.VendId  and P.GRNNo like '%" + tSelectedTex + "'";

                            //tQuery = "select SCN.SCNPurchaseId as SlNo,SCN.SCNPurchaseId as SCNPurchaseId,SCN.PurchSCNNo as PurchaseSCNNo,SCN.InvId as GRNNo,SCN.SCNPurchaseDate as SCNDate," +
                            //        "(select distinct(V.VendName) as VendorName from Vendor V,purchase P where V.VendId = P.VendId and P.InvId = SCN.InvId ) as VendName" +
                            //        " from purchasescn SCN   where SCN.InvId like '%" + tSelectedTex + "' ";
                            dGridView.Columns["SlNo"].Visible = false;
                            dGridView.Columns["SCNId"].Visible = false;
                            break;

                        //case "VendorName":
                        //    tQuery = "select SCN.SCNPurchaseId as SlNo,select SCN.SCNPurchaseId as SCNPurchaseId,SCN.InvId as GRNNo,SCN.SCNPurchaseDate as SCNDate," +
                        //             "VM.VendName as VendName from Vendor VM INNER JOIN purchase SCN ON VM.VendId = SCN.VendId " +
                        //             "where VM.VendName like '%" + tSelectedTex + "' ";
                        //    dGridView.Columns["SlNo"].Visible = false;
                        //    break;
                    }
                    break;
                    


                 case "FrmQuotation":
                    switch (tSelectedCriteria)
                    {
                        case "Quotation No":
                            tQuery = "select QuoteId as SlNo,QuoteId as QuoteId,QuoteNo as QuoteNo,Format(QuoteDate,'dd/mm/yyyy') as QuoteDate," +
                                    "(select CustName from Customer where CustId = TQ.CustId) as CustName" +
                                    ",TotVal as TotVal from Quote TQ where QuoteNo like '" + tSelectedTex + "' AND CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["QuoteId"].Visible = false;
                            break;

                        case "CustomerName":

                            tQuery = "select QuoteId as SlNo, QuoteId as QuoteId, QuoteNo as QuoteNo, Format(QuoteDate,'dd/mm/yyyy') as QuoteDate," +
                                     "CM.CustName as CustName, TotVal as TotVal from Customer CM INNER JOIN Quote TQ ON CM.CustId = TQ.CustId " +
                                     "where CM.CustName like '" + tSelectedTex + "' and TQ.CompanyId=" + Variabl.gCompanyId + "";
                            dGridView.Columns["QuoteId"].Visible = false;
                            break;
                    }
                    break;


                 case "FrmMfgPO":
                    switch (tSelectedCriteria)
                    {
                        case "PO No":
                            tQuery = "select POId as SlNo,POId as POId,PONo as PONo,Format(PODate ,'dd/mm/yyyy') as PODate," +
                                    "(select CustName from Customer where CustId = PO.CustId) as CustName, QuoteNo as QuoteNo, Format(QuoteDate,'dd/mm/yyyy') as QuoteDate,PurchVal as PurchVal " +
                                    "from MfgPO PO where PONo like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["POId"].Visible = false;
                            break;

                        case "PO Date":
                            tQuery = "select PO.POId as SlNo,PO.POId as POId,PO.PONo as PONo,PO.PODate as PODate," +
                                    "(select CustName from Customer where CustId = PO.CustId) as CustName, PO.QuoteNo as QuoteNo, PO.QuoteDate as QuoteDate,PO.PurchVal as PurchVal " +
                                    "from MfgPO PO where PO.PODate like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["POId"].Visible = false;
                            break;

                        case "CustomerName":
                            
                            tQuery = "select PO.POId as SlNo,PO.POId as POId,PO.PONo as PONo,PO.PODate as PODate," +
                                     "(select CustName from Customer where CustId = PO.CustId) as CustName, PO.QuoteNo as QuoteNo,PO.QuoteDate as QuoteDate,PO.PurchVal as PurchVal " +
                                     "from MfgPO PO where (select CustName from Customer where CustId = PO.CustId) like '" + tSelectedTex + "' and  CompanyId =  " + Variabl.gCompanyId + " ";

                            dGridView.Columns["POId"].Visible = false;
                            break;
                    }
                    break;


                case "FrmLabourPO":
                    switch (tSelectedCriteria)
                    {
                        case "PO No":
                            tQuery = "select POId as SlNo,POId as POId,PONo as PONo,Format(PODate ,'dd/mm/yyyy') as PODate," +
                                    "(select CustName from Customer where CustId = PO.CustId) as CustName, PurchVal as PurchVal " +
                                    "from LabPO PO where PONo like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["POId"].Visible = false;
                            break;


                        case "CustomerName":
                            tQuery = "select POId as SlNo,POId as POId,PONo as PONo,Format(PODate ,'dd/mm/yyyy') as PODate,VM.CustName as CustName, PurchVal as PurchVal from Customer VM INNER JOIN LabPO PO ON VM.CustId = PO.CustId" +
                                 " where VM.CustName like '" + tSelectedTex + "' and PO.CompanyId = " + Variabl.gCompanyId + "";
                            dGridView.Columns["POId"].Visible = false;
                            break;
                    }
                    break;

                case "frmSubConRFQ":
                    switch (tSelectedCriteria)
                    {
                        case "Rfq No":
                            tQuery = "select SCR.RfqId as SlNo,SCR.RfqId as RfqId,SCR.RfqNo as RfqNo,SCR.RfqDate as RfqDate," +
                                    "(select VendName from Vendor where VendId = SCR.VendId) as VendName" +
                                    " from Subconrfq SCR where SCR.RfqNo like '%" + tSelectedTex + "' AND SCR.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "Rfq Date":
                            tQuery = "select SCR.RfqId as SlNo,SCR.RfqId as RfqId,SCR.RfqNo as RfqNo,SCR.RfqDate as RfqDate," +
                                    "(select VendName from Vendor where VendId = SCR.VendId) as VendName" +
                                    " from subconrfq SCR where SCR.RfqDate like '%" + tSelectedTex + "' AND SCR.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "VendorName":
                           
                            tQuery = "select SCR.RfqId as SlNo, SCR.RfqId as RfqId, SCR.RfqNo as RfqNo, SCR.RfqDate as RfqDate," +
                                     "VM.VendName as VendName from Vendor VM INNER JOIN Subconrfq SCR ON VM.VendId = SCR.VendId " +
                                     "where VM.VendName like '" + tSelectedTex + "' and SCR.CompanyId=" + Variabl.gCompanyId + "";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;
                    }
                    break;

                case "frmSubConQuotation":
                    switch (tSelectedCriteria)
                    {
                        case "Quote No":
                            tQuery = "select SCQ.QuoteId as SlNo,SCQ.QuoteId as QuoteId,SCQ.QuoteNo as QuoteNo,SCQ.QuoteDate as QuoteDate," +
                                    "(select VendName from Vendor where VendId = SCQ.VendId) as VendName" +
                                    " from SubConQuote SCQ where SCQ.QuoteNo like '%" + tSelectedTex + "' AND SCQ.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "Quote Date":
                            tQuery = "select SCQ.QuoteId as SlNo,SCQ.QuoteId as QuoteId,SCQ.QuoteNo as QuoteNo,SCQ.QuoteDate as QuoteDate," +
                                    "(select VendName from Vendor where VendId = SCQ.VendId) as VendName" +
                                    " from SubConQuote SCQ where SCQ.QuoteDate like '%" + tSelectedTex + "' AND SCQ.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "VendorName":

                            tQuery = "select SCQ.QuoteId as SlNo, SCQ.QuoteId as QuoteId, SCQ.QuoteNo as QuoteNo, SCQ.QuoteDate as QuoteDate," +
                                     "VM.VendName as VendName from Vendor VM INNER JOIN SubConQuote SCQ ON VM.VendId = SCQ.VendId " +
                                     "where VM.VendName like '" + tSelectedTex + "' and SCQ.CompanyId=" + Variabl.gCompanyId + "";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;
                    }
                    break;

                case "FrmStockEntry":
                    switch (tSelectedCriteria)
                    {
                        case "Category":
                            tQuery = "select PD.PartNo,PD.Category,PD.Description,PD.MaxQty,PD.Unit,RM.StockQty,RM.MonthlyReqd,RM.MinStock from tblProductDetails PD, tblRawMaterialStock RM " +
                                     " WHERE PD.PartNo = RM.PartNo and PD.Category like '" + tSelectedTex + "' order by PD.Description";
                            break;

                        case "Description":
                            tQuery = "select PD.PartNo,PD.Category,PD.Description,PD.MaxQty,PD.Unit,RM.StockQty,RM.MonthlyReqd,RM.MinStock from tblProductDetails PD, tblRawMaterialStock RM " +
                                     " WHERE PD.PartNo = RM.PartNo and PD.Description like '" + tSelectedTex + "' order by PD.Description";
                            break;
                    }
                    break;


                case "FrmSubConPO":
                    switch (tSelectedCriteria)
                    {
                        case "PO No":
                            tQuery = "select SCP.POId as SlNo,SCP.POId as POId,SCP.PONo as PONo,SCP.PODate as PODate," +
                                    "(select VendName from Vendor where VendId = SCP.VendId) as VendorName, SCP.PurchVal as PurchVal " +
                                    "from SubConPO SCP where SCP.PONo like '" + tSelectedTex + "' and SCP.CompanyId = " + Variabl.gCompanyId + " Order by POId";
                            dGridView.Columns["POId"].Visible = false;
                            break;


                        case "VendorName":
                            tQuery = "select SCP.POId as SlNo,SCP.POId as POId,SCP.PONo as PONo,SCP.PODate as PODate,VM.VendName as VendorName, SCP.PurchVal as PurchVal from Vendor VM INNER JOIN SubConPO SCP ON VM.VendId = SCP.VendId" +
                                 " where VM.VendName like '" + tSelectedTex + "' and SCP.CompanyId = " + Variabl.gCompanyId + "";
                            dGridView.Columns["POId"].Visible = false;
                            break;
                    }
                    break;



                case "FrmDcInvoice":
                    switch (tSelectedCriteria)
                    {
                        case "Invoice No":
                            tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,InvNo as InvNo,Format(InvDate ,'dd/mm/yyyy') as InvDate," +
                                    "(select CustName from Customer where CustId = DcInvoice.CustId) as CustName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate,TotVal as TotVal " +
                                    "from [DcInv] DcInvoice where InvNo like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";

                            dGridView.Columns["DcInvId"].Visible = true;
                            break;

                        case "Invoice Date":
                            tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,InvNo as InvNo,Format(InvDate ,'dd/mm/yyyy') as InvDate," +
                                    "(select CustName from Customer where CustId = DcInvoice.CustId) as CustName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate,TotVal as TotVal " +
                                    "from [DcInv] DcInvoice where InvDate like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";

                            dGridView.Columns["DcInvId"].Visible = true;
                            break;

                        case "PO No":
                            tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,InvNo as InvNo,Format(InvDate ,'dd/mm/yyyy') as InvDate," +
                                    "(select CustName from Customer where CustId = DcInvoice.CustId) as CustName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate,TotVal as TotVal " +
                                    "from [DcInv] DcInvoice where PoNo like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";

                            dGridView.Columns["DcInvId"].Visible = true;
                            break;

                        case "CustomerName":
                            //tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,InvNo as InvNo,Format(InvDate ,'dd/mm/yyyy') as InvDate,Cust.CustName as CustName, TotVal as TotVal from [Customer] Cust INNER JOIN [DcInv] DcInvoice" +
                            //     "where Cust.CustName  like  '" + tSelectedTex + "' and DcInvoice.CompanyId = " + Variabl.gCompanyId + "";

                            tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,InvNo as InvNo,Format(InvDate ,'dd/mm/yyyy') as InvDate," +
                                     "(select CustName from Customer where CustId = DcInvoice.CustId) as CustName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate,TotVal as TotVal " +
                                     "from [DcInv] DcInvoice where (select CustName from Customer where CustId = DcInvoice.CustId) like '" + tSelectedTex + "' And  CompanyId =  " + Variabl.gCompanyId + " And DcInv=true order by DcInvId ";
                            

                            dGridView.Columns["DcInvId"].Visible = true;
                            break;
                    }
                    break;
               

                case "FrmDCInwardsLGRN":
                    switch (tSelectedCriteria)
                    {
                        case "DC No":
                            tQuery = "Select DcId as SlNo,DcId as DcId,GRNo as GRNNo,DcNo as DcNo,DcDate as DcDate," +
                                    "(Select CustName from Customer where CustId = DC.CustId) as CustomerName, (Select OperationType from operations where OPNo= DC.Operations) as Operations " +
                                    "from DCIncoming DC where DcNo like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";

                            dGridView.Columns["DcId"].Visible = true;
                            break;

                        case "DC Date":
                            tQuery = "Select DcId as SlNo,DcId as DcId,GRNo as GRNNo,DcNo as DcNo,DcDate as DcDate," +
                                    "(Select CustName from Customer where CustId = DC.CustId) as CustomerName, (Select OperationType from operations where OPNo= DC.Operations) as Operations " +
                                    "from DCIncoming DC where DcDate like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";

                            dGridView.Columns["DcId"].Visible = true;
                            break;

                        //case "Operations":
                        //    tQuery ="Select DcId as SlNo,DcId as DcId,DcNo as DcNo,DcDate as DcDate," +
                        //            "(Select CustName from Customer where CustId = DC.CustId) as CustomerName, (Select OperationType from operations where OPNo= DC.Operations) as Operations " +
                        //            "from DCIncoming DC where Operations like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";

                        //    dGridView.Columns["DcInvId"].Visible = true;
                        //    break;

                        case "CustomerName":
                            //tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,InvNo as InvNo,Format(InvDate ,'dd/mm/yyyy') as InvDate,Cust.CustName as CustName, TotVal as TotVal from [Customer] Cust INNER JOIN [DcInv] DcInvoice" +
                            //     "where Cust.CustName  like  '" + tSelectedTex + "' and DcInvoice.CompanyId = " + Variabl.gCompanyId + "";

                            tQuery = "Select DcId as SlNo,DcId as DcId,GRNo as GRNNo,DcNo as DcNo,DcDate as DcDate," +
                                    "(Select CustName from Customer where CustId = DC.CustId) as CustomerName, (Select OperationType from operations where OPNo= DC.Operations) as Operations " +
                                    "from DCIncoming DC where CustomerName like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";


                            dGridView.Columns["DcId"].Visible = true;
                            break;
                    }
                    break;


                case "FrmInwardInspection":
                    switch (tSelectedCriteria)
                    {
                        case "II No":
                            tQuery = "Select Id as Id, Id as SlNo,InsNo as InsNo,DcNo as DcNo,InsDate as InsDate," +
                                     "(Select ItemCode from item where ItemId = II.ItemId) as PartNo " +
                                    "from inwardinspection II where InsNo like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";

                            dGridView.Columns["InsNo"].Visible = true;
                            break;

                        case "II Date":
                            tQuery = "Select Id as Id, Id as SlNo,InsNo as InsNo,DcNo as DcNo,InsDate as InsDate," +
                                     "(Select ItemCode from item where ItemId = II.ItemId) as PartNo " +
                                    "from inwardinspection II where InsDate like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";

                            dGridView.Columns["InsNo"].Visible = true;
                            break;


                        case "PartNo":
                            //tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,InvNo as InvNo,Format(InvDate ,'dd/mm/yyyy') as InvDate,Cust.CustName as CustName, TotVal as TotVal from [Customer] Cust INNER JOIN [DcInv] DcInvoice" +
                            //     "where Cust.CustName  like  '" + tSelectedTex + "' and DcInvoice.CompanyId = " + Variabl.gCompanyId + "";

                            tQuery = "Select Id as Id, Id as SlNo,InsNo as InsNo,DcNo as DcNo,InsDate as InsDate," +
                                     "(Select ItemCode from item where ItemId = II.ItemId) as PartNo " +
                                    "from inwardinspection II where PartNo like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";


                            dGridView.Columns["InsNo"].Visible = true;
                            break;
                    }
                    break;
                //case "frmDcInwardsLSCN":
                //    tQuery = "select SCN.SCNLabId as SlNo,SCN.SCNLabId as SCNLabId, SCN.DcId as GRNNo,SCN.SCNDate as SCNDate," +
                //    "(select CustName from Customer where CustId = SCN.CustId) as CustomerName" +
                //    " from DCIncoming SCN where SCNLabId != 0 and CompanyId =  " + Variabl.gCompanyId + " ";
                //    General.Get_DBRec_BindGrid(dGridView, tQuery);
                //    //  dGridView.Columns["SCNPurchaseId"].Visible = false;
                //    break;
                case "frmDcInwardsLSCN":
                    switch (tSelectedCriteria)
                    {
                        case "SCNLabId":

                            tQuery = "select SCN.SCNLabId as SlNo,SCN.SCNLabId as SCNLabId, DC.GRNo as GRNNo,SCN.SCNDate as SCNDate," +
                            "(select CustName from Customer C where C.CustId = DC.CustId) as CustomerName" +
                            " from  scnlab SCN,Dcincoming DC where SCN.DcId = DC.DcId and SCN.SCNLabId != 0 and SCN.SCNLabId like  '" + tSelectedTex + "' and SCN.CompanyId =  " + Variabl.gCompanyId + " ";


                            dGridView.Columns["SCNLabId"].Visible = true;
                            break;

                        case "CustomerName":
                            tQuery = "select SCN.SCNLabId as SlNo,SCN.SCNLabId as SCNLabId, DC.GRNo as GRNNo,SCN.SCNDate as SCNDate," +
                            "(select CustName from Customer C where C.CustId = DC.CustId) as CustomerName" +
                            " from  scnlab SCN,Dcincoming DC where SCN.DcId = DC.DcId and SCN.SCNLabId != 0 and SCN.CustomerName like  '" + tSelectedTex + "' and SCN.CompanyId =  " + Variabl.gCompanyId + " ";

                            dGridView.Columns["DcInvId"].Visible = true;
                            break;

                        case "GRNNo":

                            tQuery = "select SCN.SCNLabId as SlNo,SCN.SCNLabId as SCNLabId, DC.GRNo as GRNNo,SCN.SCNDate as SCNDate," +
                            "(select CustName from Customer C where C.CustId = DC.CustId) as CustomerName" +
                            " from  scnlab SCN,Dcincoming DC where SCN.DcId = DC.DcId and SCN.SCNLabId != 0 and GRNNo like  '" + tSelectedTex + "' and SCN.CompanyId =  " + Variabl.gCompanyId + " ";


                            dGridView.Columns["SCNLabId"].Visible = true;
                            break;

                    }
                    break;

                case "FrmDC":
                    switch (tSelectedCriteria)
                    {
                        case "DC No":
                            tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate," +
                                    "(select CustName from Customer where CustId = DcInvoice.CustId) as CustName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate,TotVal as TotVal " +
                                    "from [DcInv] DcInvoice where DCNo like '" + tSelectedTex + "' And DcInv=false And CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["DcInvId"].Visible = false;
                            break;

                        case "DC Date":
                            tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate," +
                                    "(select CustName from Customer where CustId = DcInvoice.CustId) as CustName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate,TotVal as TotVal " +
                                    "from [DcInv] DcInvoice where DCDate like '" + tSelectedTex + "' And DcInv=false And CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["DcInvId"].Visible = false;
                            break;

                        case "PO No":
                            tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate," +
                                    "(select CustName from Customer where CustId = DcInvoice.CustId) as CustName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate,TotVal as TotVal " +
                                    "from [DcInv] DcInvoice where PoNo like '" + tSelectedTex + "' And DcInv=false And CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["DcInvId"].Visible = false;
                            break;

                        case "PO Date":
                            tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate," +
                                    "(select CustName from Customer where CustId = DcInvoice.CustId) as CustName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate,TotVal as TotVal " +
                                    "from [DcInv] DcInvoice where PoDate like '" + tSelectedTex + "' And DcInv=false And CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["DcInvId"].Visible = false;
                            break;


                        case "CustomerName":
                            //tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate,Cust.CustName as CustName, TotVal as TotVal from [Customer] Cust INNER JOIN [DcInv] DcInvoice" +
                            //     "where Cust.CustName  like  '" + tSelectedTex + "' and DcInvoice.CompanyId = " + Variabl.gCompanyId + "";
                            tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate," +
                                     "(select CustName from Customer where CustId = DcInvoice.CustId) as CustName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate,TotVal as TotVal " +
                                     "from [DcInv] DcInvoice where (select CustName from Customer where CustId = DcInvoice.CustId) like '" + tSelectedTex + "' And DcInv=false And  CompanyId =  " + Variabl.gCompanyId + " ";

                            dGridView.Columns["DcInvId"].Visible = false;
                            break;
                    }
                    break;

                case "FrmInvoice":
                    switch (tSelectedCriteria)
                    {
                        case "Invoice No":
                            //tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,InvNo as InvoiceNo,Format(InvDate ,'dd/mm/yyyy') as InvoiceDate," +
                            //        "(select CustName from Customer where CustId = DcInvoice.CustId) as CustName,TotVal as TotVal " +
                            //        "from [DcInv] DcInvoice where InvNo like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,InvNo as InvNo,Format(InvDate ,'dd/mm/yyyy') as InvDate," +
                                     "(select CustName from Customer where CustId = DcInvoice.CustId) as CustName,TotVal as TotVal " +
                                     "from [DcInv] DcInvoice where InvNo like '" + tSelectedTex + "' And DcInv=false And CompanyId =  " + Variabl.gCompanyId + " ";
                            dGridView.Columns["DcInvId"].Visible = false;
                            break;


                        case "CustomerName":
                            //tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,InvNo as InvoiceNo,Format(InvDate ,'dd/mm/yyyy') as InvoiceDate,Cust.CustName as CustName, TotVal as TotVal from [Customer] Cust INNER JOIN [DcInv] DcInvoice" +
                            //     "where Cust.CustName like  '" + tSelectedTex + "' and DcInvoice.CompanyId = " + Variabl.gCompanyId + "";
                            tQuery = "select DcInvId as SlNo,DcInvId as DcInvId,InvNo as InvNo,Format(InvDate ,'dd/mm/yyyy') as InvDate," +
                                     "(select CustName from Customer where CustId = DcInvoice.CustId) as CustName,TotVal as TotVal " +
                                     "from [DcInv] DcInvoice where (select CustName from Customer where CustId = DcInvoice.CustId) like '" + tSelectedTex + "' And DcInv=false And CompanyId =  " + Variabl.gCompanyId + " ";
                            dGridView.Columns["DcInvId"].Visible = false;
                            break;
                    }
                    break;

                case "FrmDCIncoming":
                    switch (tSelectedCriteria)
                    {
                        case "DC No":
                            tQuery = "select DcId as SlNo,DcId as DcId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate," +
                                    "(select CustName from Customer where CustId = DcIncoming.CustId) as CustName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate " +
                                    "from [DcIncoming] DcIncoming where DCNo like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["DcId"].Visible = false;
                            break;


                        case "CustomerName":
                            //tQuery = "select DcId as SlNo,DcId as DcId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate,Cust.CustName as CustName from [Customer] Cust INNER JOIN [DcIncoming] DcIncoming" +
                            //     "where Cust.CustName  like  '" + tSelectedTex + "' and DcIncoming.CompanyId = " + Variabl.gCompanyId + "";

                            tQuery = "select DcId as SlNo,DcId as DcId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate," +
                                     "(select CustName from Customer where CustId = DCIncoming.CustId) as CustName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate " +
                                     "from [DCIncoming] DCIncoming where (select CustName from Customer where CustId = DCIncoming.CustId) like '" + tSelectedTex + "' and CompanyId =  " + Variabl.gCompanyId + " ";

                            dGridView.Columns["DcId"].Visible = false;
                            break;
                    }
                    break;


                case "FrmDCOutgoing":
                    switch (tSelectedCriteria)
                    {
                        case "DC No":
                            tQuery = "select DcId as SlNo,DcId as DcId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate," +
                                    "(select CustName from Customer where CustId = DCOut.CustId) as CustName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate,TotVal as TotVal " +
                                    "from [DcOutgoingInv] DCOut where DCNo like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["DcId"].Visible = false;
                            break;


                        case "CustomerName":
                            tQuery = "select DcId as SlNo,DcId as DcId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate,Cust.CustName as CustName, TotVal as TotVal from [Customer] Cust INNER JOIN [DcOutgoingInv] DCOut" +
                                 "where Cust.CustName like  '" + tSelectedTex + "' and DCOut.CompanyId = " + Variabl.gCompanyId + "";
                            dGridView.Columns["DcId"].Visible = false;
                            break;
                    }
                    break;

                case "FrmInvoiceL":
                    switch (tSelectedCriteria)
                    {
                        case "Invoice No":
                            tQuery = "select DcId as SlNo,DcId as DcId,InvNo as InvoiceNo,Format(InvDate ,'dd/mm/yyyy') as InvoiceDate," +
                                    "(select CustName from Customer where CustId = DcOutgoingInv.CustId) as CustName,TotVal as TotVal " +
                                    "from [DcOutgoingInv] DcOutgoingInv where InvNo like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["DcId"].Visible = false;
                            break;


                        case "CustomerName":
                            tQuery = "select DcId as SlNo,DcId as DcId,InvNo as InvoiceNo,Format(InvDate ,'dd/mm/yyyy') as InvoiceDate,Cust.CustName as CustName, TotVal as TotVal from [Customer] Cust INNER JOIN [DcOutgoingInv] DcOutgoingInv" +
                                 "where Cust.CustName like  '" + tSelectedTex + "' and DcOutgoingInv.CompanyId = " + Variabl.gCompanyId + "";
                            dGridView.Columns["DcId"].Visible = false;
                            break;
                    }
                    break;


                case "FrmStockIssue":
                    switch (tSelectedCriteria)
                    {
                        case "Issue No":
                            tQuery = "select Id as SlNo,Id as Id,IssNo as IssNo,Format(DOI ,'dd/mm/yyyy') as IssueDate,ToWhom as IssueToWhom" +
                                    " from [StoreIss] StoreIss where IssNo like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["Id"].Visible = false;
                            break;


                        case "ToWhom":
                            tQuery = "select Id as SlNo,Id as Id,IssNo as IssNo,Format(DOI ,'dd/mm/yyyy') as IssueDate,ToWhom as IssueToWhom " +
                                    " from [StoreIss] StoreIss where ToWhom like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["Id"].Visible = false;
                            break;
                    }
                    break;


                case "FrmSTN":
                    switch (tSelectedCriteria)
                    {
                        case "STN No":
                            tQuery = "select Id as SlNo,Id as Id,STNno as STNno,Format(STNdate ,'dd/mm/yyyy') as STNdate,PrepBy as PrepBy" +
                                    " from [StoreAdd] StoreAdd where STNno like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["Id"].Visible = false;
                            break;


                        case "PrepBy":
                            tQuery = "select Id as SlNo,Id as Id,STNno as STNno,Format(STNdate ,'dd/mm/yyyy') as STNdate,PrepBy as PrepBy" +
                                    " from [StoreAdd] StoreAdd where PrepBy like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["Id"].Visible = false;
                            break;
                    }
                    break;

                case "FrmServiceBills":
                    if (rdbInBill.Checked == true)
                    {
                        switch (tSelectedCriteria)
                        {
                            case "Invoice No":
                                tQuery = "select ServiceId as SlNo,ServiceId as ServiceId,InvNoIn as InvoiceNo,Format(InvDate ,'dd/mm/yyyy') as InvoiceDate," +
                                        "(select CustName from ServiceCustomer where CustId = ServiceInv.CustId) as CustName,TotVal as TotVal " +
                                        "from  ServiceInv where InvNoIn like '" + tSelectedTex + "' and InBill =true and CompanyId = " + Variabl.gCompanyId + " ";
                                dGridView.Columns["ServiceId"].Visible = false;
                                break;


                            case "CustomerName":
                                tQuery = "select ServiceId as SlNo,ServiceId as ServiceId,InvNoIn as InvoiceNo,Format(InvDate ,'dd/mm/yyyy') as InvoiceDate,Cust.CustName as CustName, TotVal as TotVal from [ServiceCustomer] Cust INNER JOIN [ServiceInv] ServiceInv" +
                                     " ON Cust.CustId = ServiceInv.CustId where Cust.CustName  like  '" + tSelectedTex + "'  and InBill =true and ServiceInv.CompanyId = " + Variabl.gCompanyId + "";
                                dGridView.Columns["ServiceId"].Visible = false;
                                break;
                         }
                        break;
                    }
                    else
                    {
                        switch (tSelectedCriteria)
                        {
                            case "Invoice No":
                                tQuery = "select ServiceId as SlNo,ServiceId as ServiceId,InvNo as InvoiceNo,Format(InvDate ,'dd/mm/yyyy') as InvoiceDate," +
                                        "(select CustName from ServiceCustomer where CustId = ServiceInv.CustId) as CustName,TotVal as TotVal " +
                                        "from [ServiceInv] ServiceInv where InvNo like '" + tSelectedTex + "'  and OutBill =true and CompanyId = " + Variabl.gCompanyId + " ";
                                dGridView.Columns["ServiceId"].Visible = false;
                                break;


                            case "CustomerName":
                                tQuery = "select ServiceId as SlNo,ServiceId as ServiceId,InvNo as InvoiceNo,Format(InvDate ,'dd/mm/yyyy') as InvoiceDate,Cust.CustName as CustName, TotVal as TotVal from [ServiceCustomer] Cust INNER JOIN [ServiceInv] ServiceInv" +
                                     " ON Cust.CustId = ServiceInv.CustId where Cust.CustName like  '" + tSelectedTex + "'  and OutBill =true and ServiceInv.CompanyId = " + Variabl.gCompanyId + "";
                                dGridView.Columns["ServiceId"].Visible = false;
                                break;
                        }
                        break;
                    }               


                case "FrmDCSubConOut":
                    switch (tSelectedCriteria)
                    {
                        case "DC No":
                            tQuery = "select DcId as SlNo,DcId as DcId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate," +
                                    "(select SuppName from Supplier where SuppId = DCSubConOut.SuppId) as SuppName, POId as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate " +
                                    "from [DCSubConOutgoing] DCSubConOut where DCNo like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["DcId"].Visible = false;
                            break;


                        case "SupplierName":
                            tQuery = "select DcId as SlNo,DcId as DcId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate,Supp.SuppName as SuppName from [Supplier] Supp INNER JOIN [DCSubConOutgoing] DCSubConOut" +
                                 "where Supp.SuppName like  '" + tSelectedTex + "' and DCSubConOut.CompanyId = " + Variabl.gCompanyId + "";
                            dGridView.Columns["DcId"].Visible = false;
                            break;
                    }
                    break;
                case "FrmDCSubConIn":
                    switch (tSelectedCriteria)
                    {
                        case "DC No":
                            tQuery = "select DcId as SlNo,DcId as DcId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate," +
                                    "(select SuppName from Supplier where SuppId = DCSubConIn.VendId) as SuppName, PoNo as PoNo, Format(PoDate,'dd/mm/yyyy') as PoDate " +
                                    "from DcSubConIncoming DCSubConIn where DCNo like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["DcId"].Visible = false;
                            break;


                        case "SupplierName":
                            tQuery = "select DcId as SlNo,DcId as DcId,DCNo as DCNo,Format(DCDate ,'dd/mm/yyyy') as DCDate,Supp.SuppName as SuppName from Supplier Supp INNER JOIN DcSubConIncoming DCSubConIn" +
                                 "where Supp.SuppName like  '" + tSelectedTex + "' and DCSubConIn.CompanyId = " + Variabl.gCompanyId + "";
                            dGridView.Columns["DcId"].Visible = false;
                            break;
                    }
                    break;

                case "FrmInvoiceSC":
                    switch (tSelectedCriteria)
                    {
                        case "Invoice No":
                            tQuery = "select DcId as SlNo,DcId as DcId,InvNo as InvoiceNo,Format(InvDate ,'dd/mm/yyyy') as InvoiceDate," +
                                    "(select SuppName from Supplier where SuppId = DcSubConIn.SuppId) as SuppName,TotVal as TotVal " +
                                    "from [DcSubConIncoming] DcSubConIn where InvNo like '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["DcId"].Visible = false;
                            break;


                        case "SupplierName":
                            tQuery = "select DcId as SlNo,DcId as DcId,InvNo as InvoiceNo,Format(InvDate ,'dd/mm/yyyy') as InvoiceDate,Supp.SuppName as SuppName, TotVal as TotVal from [Supplier] Supp INNER JOIN [DcSubConIncoming] DCSubConIn" +
                                 "where Supp.SuppName like  '" + tSelectedTex + "' and DCSubConIn.CompanyId = " + Variabl.gCompanyId + "";
                            dGridView.Columns["DcId"].Visible = false;
                            break;
                    }
                    break;
                case "FrmPayments":
                    switch (tSelectedCriteria)
                    {
                        case "FundTransId":
                            tQuery = "select FundTransId ,PartyName,Format(Date ,'dd/mm/yyyy') As FundDate ,Amt,CHNo as CheckNo" +
                                    " from [FundTrans] where FundTrans.FundTransId like '" + tSelectedTex + "' and FundTrans.CompanyId = " + Variabl.gCompanyId + " ";
                            //dGridView.Columns["DcId"].Visible = false;
                            break;
                        case "PartyName":
                            tQuery = "select FundTransId ,PartyName,Format(Date ,'dd/mm/yyyy') As FundDate,Amt,CHNo as CheckNo" +
                                " from [FundTrans] where PartyName like  '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + "";
                            //dGridView.Columns["DcId"].Visible = false;
                            break;
                    }
                    break;
                case "FrmReceipts":
                    switch (tSelectedCriteria)
                    {
                        case "FundTransId":
                            tQuery = "select FundTransId ,PartyName,Format(Date ,'dd/mm/yyyy') As FundDate ,Amt,CHNo as CheckNo" +
                                    " from [FundTrans] where FundTrans.FundTransId like '" + tSelectedTex + "' and FundTrans.CompanyId = " + Variabl.gCompanyId + " ";
                            //dGridView.Columns["DcId"].Visible = false;
                            break;
                        case "PartyName":
                            tQuery = "select FundTransId ,PartyName,Format(Date ,'dd/mm/yyyy') As FundDate,Amt,CHNo as CheckNo" +
                                " from [FundTrans] where PartyName like  '" + tSelectedTex + "' and CompanyId = " + Variabl.gCompanyId + "";
                            //dGridView.Columns["DcId"].Visible = false;
                            break;
                    }
                    break;
                case "FrmInvoiceProforma":
                    switch (tSelectedCriteria)
                    {
                        case "ProfInvNo":
                            //tQuery = "select PInvId as SlNo,PInvId as PInvId," + "InvNo,InvDate," +
                            //         "(select CustName from Customer where CustId = PI.CustId) as CustName,TotVal as TotVal " +
                            //         "from [ProformaInv] PI where PI.InvNo like '" + tSelectedTex + "' and  CompanyId =  " + Variabl.gCompanyId + " ";

                            tQuery = "select PInvId as SlNo,PInvId as PInvId," + "InvNo as ProfInvNo,InvDate as ProfInvDate, (select PONo from MfgPO where POId = PI.RefPOId) as RefPO, (select PODate from MfgPO where POId = PI.RefPOId) as RefPODate," +
                                     "(select CustName from Customer where CustId = PI.CustId) as CustName,TotVal as TotVal" +
                                     " from [ProformaInv] PI where PI.InvNo like '" + tSelectedTex + "' and CompanyId =  " + Variabl.gCompanyId + " ";
                            //dGridView.Columns["DcId"].Visible = false;
                            break;
                        case "ProfInvDate":
                            //tQuery = "select PInvId as SlNo,PInvId as PInvId," + "InvNo,InvDate," +
                            //         "(select CustName from Customer where CustId = PI.CustId) as CustName,TotVal as TotVal " +
                            //         "from [ProformaInv] PI where PI.InvDate like '" + tSelectedTex + "' and  CompanyId =  " + Variabl.gCompanyId + " ";
                            tQuery = "select PInvId as SlNo,PInvId as PInvId," + "InvNo as ProfInvNo,InvDate as ProfInvDate, (select PONo from MfgPO where POId = PI.RefPOId) as RefPO, (select PODate from MfgPO where POId = PI.RefPOId) as RefPODate," +
                                     "(select CustName from Customer where CustId = PI.CustId) as CustName,TotVal as TotVal" +
                                     " from [ProformaInv] PI where PI.InvDate like '" + tSelectedTex + "' and CompanyId =  " + Variabl.gCompanyId + " ";

                            //dGridView.Columns["DcId"].Visible = false;
                            break;
                        case "Customer Name":
                            //tQuery = "select PInvId as SlNo,PInvId as PInvId," + "InvNo,InvDate," +
                            //         "(select CustName from Customer where CustId = PI.CustId) as CustName,TotVal as TotVal " +
                            //         "from [ProformaInv] PI where (select CustName from Customer where CustId = PI.CustId) like '" + tSelectedTex + "' and  CompanyId =  " + Variabl.gCompanyId + " ";

                            tQuery = "select PInvId as SlNo,PInvId as PInvId," + "InvNo as ProfInvNo,InvDate as ProfInvDate, (select PONo from MfgPO where POId = PI.RefPOId) as RefPO, (select PODate from MfgPO where POId = PI.RefPOId) as RefPODate," +
                                     "(select CustName from Customer where CustId = PI.CustId) as CustName,TotVal as TotVal" +
                                     " from [ProformaInv] PI where CustId in (select CustId from Customer where CustName like '" + tSelectedTex + "') and CompanyId =  " + Variabl.gCompanyId + " ";

                            break;
                    }
                    break;

                case "FrmInwardInspectionParams":
                     switch (tSelectedCriteria)
                        {
                            case "Part No":
                                tQuery = "select IIP.Id as Id, (Select IT.Itemcode from Item IT where IT.ItemId=IIP.ItemId) as PartNo," + 
                                    "(Select IT.ItemName from Item IT where IT.ItemId=IIP.ItemId) as PartName, if(IIP.Process=1,'RM','SP') as Type " +
                                    "from inwardqualityplan IIP where IIp.ItemId in (Select ItemId from Item Where ItemCode like '" + tSelectedTex + "')";
                                General.Get_DBRec_BindGrid(dGridView, tQuery);
                                dGridView.Columns["Id"].Visible = false;
                                break;
                            case "FT Part Code":
                                tQuery = "select IIP.Id as Id, (Select IT.Itemcode from Item IT where IT.ItemId=IIP.ItemId) as PartNo," + 
                                    "(Select IT.ItemName from Item IT where IT.ItemId=IIP.ItemId) as PartName, if(IIP.Process=1,'RM','SP') as Type " +
                                    "from inwardqualityplan IIP where IIp.ItemId in (Select ItemId from Item Where CompRefNo like '" + tSelectedTex + "')";
                                General.Get_DBRec_BindGrid(dGridView, tQuery);
                                dGridView.Columns["Id"].Visible = false;
                                break;
                        }
                     break;



                case "frmResumeMangement":
                     switch (tSelectedCriteria)
                     {
                         case "RMId":
                             tQuery = "select RMId as SlNo,RMId as ResumeMangementId,FirstName as FirstName,LastName as LastName,Format(DOBDate,'dd/mm/yyyy') as DOB,Education as Education,YearofExp as YearsofExp," +
                            " Refrence as Refrence,Position as Position,Gender as Gender,MaritalStatus as MaritalStatus,PhysicallyChallenged as PhysicallyChallenged  from resumemanagement where RMId like '" + tSelectedTex + "'";
                             break;
                         case "FirstName":
                             tQuery = "select RMId as SlNo,RMId as ResumeMangementId,FirstName as FirstName,LastName as LastName,Format(DOBDate,'dd/mm/yyyy') as DOB,Education as Education,YearofExp as YearsofExp," +
                              " Refrence as Refrence,Position as Position,Gender as Gender,MaritalStatus as MaritalStatus,PhysicallyChallenged as PhysicallyChallenged  from resumemanagement where FirstName like '" + tSelectedTex + "'";
                             break;
                         case "LastName":
                             tQuery = "select RMId as SlNo,RMId as ResumeMangementId,FirstName as FirstName,LastName as LastName,Format(DOBDate,'dd/mm/yyyy') as DOB,Education as Education,YearofExp as YearsofExp," +
                             " Refrence as Refrence,Position as Position,Gender as Gender,MaritalStatus as MaritalStatus,PhysicallyChallenged as PhysicallyChallenged  from resumemanagement where LastName like '" + tSelectedTex + "'";
                             break;
                     }
                     break;

                case "frmInterviewQuestions":
                     switch (tSelectedCriteria)
                     {
                         case "Department":
                             tQuery = "select IntervieQuestionsId as IntervieQuestionsId,(Select  DeptName from Department where Id = IQ.Department) as Department  from interviewquestions IQ,Department D where IQ.Department = D.Id and DeptName like '" + tSelectedTex + "')";
                             break;
                     }
                     break;


                case "frmHiringCriteria":
                     switch (tSelectedCriteria)
                     {
                         case "Department":
                             tQuery = "select HiringcriteriaID as HiringcriteriaID,(select FirstName from resumemanagement where RMId = HC.refResumeManagementID ) as FirstName,(select LastName from resumemanagement where RMId = HC.refResumeManagementID)  as LastName,(select DeptName from department where Id =(select Department from interviewquestions where IntervieQuestionsId = HC.refInterviewQuestionsId)) as Department" +
                            " from hiringcriteria HC,interviewquestions IQ, department D  where HC.refInterviewQuestionsId = IQ.IntervieQuestionsId and D.Id=IQ.Department and D.DeptName like '" + tSelectedTex + "'";
                             break;
                         case "FirstName":
                             tQuery = "select HiringcriteriaID as HiringcriteriaID,(select FirstName from resumemanagement where RMId = HC.refResumeManagementID ) as FirstName,(select LastName from resumemanagement where RMId = HC.refResumeManagementID)  as LastName,(select DeptName from department where Id =(select Department from interviewquestions where IntervieQuestionsId = HC.refInterviewQuestionsId)) as Department" +
                            " from hiringcriteria HC,resumemanagement RM   where HC.refResumeManagementID = RM.RMId and RM.FirstName like '" + tSelectedTex + "'  ";
                             break;
                         case "LastName":
                             tQuery = "HiringcriteriaID as HiringcriteriaID,(select FirstName from resumemanagement where RMId = HC.refResumeManagementID ) as FirstName,(select LastName from resumemanagement where RMId = HC.refResumeManagementID)  as LastName,(select DeptName from department where Id =(select Department from interviewquestions where IntervieQuestionsId = HC.refInterviewQuestionsId)) as Department" +
                          " from hiringcriteria HC,resumemanagement RM    where HC.refResumeManagementID = RM.RMId and RM.LastName like '" + tSelectedTex + "'  ";
                             break;
                     }
                     break;
                       case "frmLeaveType":
                     switch (tSelectedCriteria)
                            {
                              case "LeaveType":
                                    tQuery = "select LeaveTypeId as LeaveTypeId,LeaveType as LeaveType ,MinimumLeaveDays as MinimumLeaveDays ,MaximumLeaveDays as MaximumLeaveDays from leavetype where LeaveType  like '" + tSelectedTex + "'   ";
                             break;
                               }
                             break;

                case "frmMasterforRawMaterials":
                    switch (tSelectedCriteria)
                    {
                        case "MaterialName":
                            tQuery = "select ID as ID,MaterialName as MaterialName ,Description as Description ,Specification as Specification from rawmaterialspec where MaterialName  like '" + tSelectedTex + "'   ";
                            break;
                   
                        case "Description":
                            tQuery = "select ID as ID,MaterialName as MaterialName ,Description as Description ,Specification as Specification from rawmaterialspec where Description  like '" + tSelectedTex + "'   ";
                            break;
                  
                        case "Specification":
                            tQuery = "select ID as ID,MaterialName as MaterialName ,Description as Description ,Specification as Specification from rawmaterialspec where Specification  like '" + tSelectedTex + "'   ";
                            break;
                    }



                    break;

                case "frmHSN_Number":
                    switch (tSelectedCriteria)
                    {
                        case "HSNCode":
                            tQuery = "select HSNId as HSNId,HSN_Number as HSNCode ,BCD as BCD  from hsn_number where HSN_Number like '" + tSelectedTex + "'    ";
                            break;
                    }
                    break;

                case "frmRouteCardView":
                    switch(tSelectedCriteria)
                    {
                        case "RCTNo":
                            tQuery = "Select Id as Slno,Id as ID,RCNO as RouteCardNumber,RCStatusDate as RCStatusDate from rc_status where RCTNo like '" + tSelectedTex + "'  ";
                            General.Get_DBRec_BindGrid(dGridView, tQuery);
                            break;
                        case "RCStatusDate":
                            tQuery = "Select Id as Slno,Id as ID,RCNO as RouteCardNumber,RCStatusDate as RCStatusDate from rc_status where RCStatusDate like '" + tSelectedTex + "'  ";
                            General.Get_DBRec_BindGrid(dGridView, tQuery);
                            break;
                    }
                    break;

                case "frmRouteCardTemplate":
                    switch (tSelectedCriteria)
                    {
                        case "RCTNo":
                            tQuery = "select ID as RCTNo,Part_Code as PartCode,(select ItemCode from Item where ItemId = RCT.ItemId) as PartNo," +
                             " RC_Rev,Template_Date_Time as RCTDate,Material_Spec as MaterialSpec,Drawing_Number as DrawingNo " +
                             "from rc_summary RCT where RCT.RCTNo like '" + tSelectedTex + "' ";
                            General.Get_DBRec_BindGrid(dGridView, tQuery);
                            break;
                        case "FTPartCode":
                            tQuery = "select ID as RCTNo,Part_Code as Part_Code,(select ItemCode from Item where ItemId = RCT.ItemId) as PartNo," +
                            " RC_Rev,Template_Date_Time as RCTDate,Material_Spec as MaterialSpec,Drawing_Number as DrawingNo " +
                            "from rc_summary RCT where RCT.Part_Code like '" + tSelectedTex + "' ";
                            General.Get_DBRec_BindGrid(dGridView, tQuery);
                            break;
                        case "PartNo":
                            tQuery = "select ID as RCTNo,Part_Code as Part_Code,(select ItemCode from Item where ItemId = RCT.ItemId) as PartNo," +
                            " RC_Rev,Template_Date_Time as RCTDate,Material_Spec as MaterialSpec,Drawing_Number as DrawingNo " +
                            "from rc_summary RCT where RCT.Part_Number like '" + tSelectedTex + "' ";
                            General.Get_DBRec_BindGrid(dGridView, tQuery);
                            break;

                    }
                    break;




                case "frmSkillType":
                    switch (tSelectedCriteria)
                    {
                        case "SkillType":
                            tQuery = "select SkillTypeId as SkillTypeId,SkillType as SkillType  from skilltype where SkillType like '" + tSelectedTex + "'   ";
                            break;
                    }
                    break;

                case "frmSkillMatrix":
                    switch (tSelectedCriteria)
                    {
                        case "EmployeeName":
                            tQuery = "select SM.SkillMatrixId as SkillMatrixId, S.EmpCode as EmployeeCode, D.DeptName as Department, S.EmpName as EmployeeName  from skillmatrix SM,Department D,staff S where S.EmpId = SM.EmployeeCode and D.Id = SM.Department and S.EmpName like '" + tSelectedTex + "'    ";
                            break;
                        case "EmployeeCode":
                            tQuery = "select SM.SkillMatrixId as SkillMatrixId, S.EmpCode as EmployeeCode, D.DeptName as Department, S.EmpName as EmployeeName  from skillmatrix SM,Department D,staff S where S.EmpId = SM.EmployeeCode and D.Id = SM.Department and S.EmpCode like '" + tSelectedTex + "'    ";
                            break;
                        case "Department":
                            tQuery = "select SM.SkillMatrixId as SkillMatrixId, S.EmpCode as EmployeeCode, D.DeptName as Department, S.EmpName as EmployeeName  from skillmatrix SM,Department D,staff S where S.EmpId = SM.EmployeeCode and D.Id = SM.Department and D.DeptName like '" + tSelectedTex + "'    ";
                            break;
                    }
                    break;


                case "frmLeaveFrom":
                    switch (tSelectedCriteria)
                    {
                        case "EmployeeName":
                            tQuery = "select L.LeaveFormID as LeaveFormID, S.EmpCode as EmployeeCode, D.DeptName as Department, S.EmpName as EmployeeName  from leaveform L , Department D,staff S where S.EmpId = L.EmployeeId and D.Id = L.Department and S.EmpName like '" + tSelectedTex + "'    ";
                            break;
                        case "EmployeeCode":
                            tQuery = "select L.LeaveFormID as LeaveFormID, S.EmpCode as EmployeeCode, D.DeptName as Department, S.EmpName as EmployeeName  from leaveform L , Department D,staff S  where S.EmpId = L.EmployeeId and D.Id = L.Department and S.EmpCode like '" + tSelectedTex + "'    ";
                            break;
                        case "Department":
                            tQuery = "select L.LeaveFormID as LeaveFormID, S.EmpCode as EmployeeCode, D.DeptName as Department, S.EmpName as EmployeeName  from leaveform L , Department D,staff S  where S.EmpId = L.EmployeeId and D.Id = L.Department and D.DeptName like '" + tSelectedTex + "'    ";
                            break;
                    }
                    break;


                case "FrmTermsAndConditions":
                    switch (tSelectedCriteria)
                    {
                        case "PartyName":
                            tQuery = "select Id as SlNo, Id as Id, (Case When PartyType='1' Then 'General' When PartyType='2' Then 'Customer' When PartyType='3' Then 'Supplier' End) as PartyType," +
                      " (Case When PartyType='2' Then (Select CustName from Customer C Where C.CustId=TC.PartyId)" +
                      " When PartyType='3' Then(Select VendName from Vendor V Where V.VendId=TC.PartyId)  End) as PartyName from TermsAndConditions TC  ";

                            break;
                    }



                 break;
                

                case "FrmIn_ProcessInspection":
                    switch (tSelectedCriteria)
                    {
                        case "In_ProcessInspectionId":
                            tQuery = "select INP.InprocessinspectionId,(select CompRefNo from Item where ItemId =INP.ItemId) as PartNo from in_process_inspection_template INP where INP.InprocessinspectionId like '" + tSelectedTex + "'";
                            break;

                        case "PartNo":
                            tQuery = "select INP.InprocessinspectionId,(select CompRefNo from Item where ItemId =INP.ItemId) as PartNo  from in_process_inspection_template INP where INP.ItemId in (Select ItemId from Item Where CompRefNo like '" + tSelectedTex + "') ";

                            break;
                    }
                    break;



                case "frmOutsourcingIndent":
                    switch (tSelectedCriteria)
                    {
                        case "Indent No":
                            tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ItemCode from item I where PSI.ForPartNoId = I.ItemId) as ForPartNo from outsourcingindent PI,outsourcingindentsub PSI where PI.IndentId =PSI.IndentId  AND PI.IndentNo like '" + tSelectedTex + "' AND PI.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "For Part No":
                            tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ItemCode from item I where PSI.ForPartNoId = I.ItemId) as ForPartNo from outsourcingindent PI,outsourcingindentsub PSI, Item I where PI.IndentId =PSI.IndentId AND PSI.ForPartNoId = I.ItemId AND I.ItemCode like '%" + tSelectedTex + "' AND PI.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "Project":
                            tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ItemCode from item I where PSI.ForPartNoId = I.ItemId) as ForPartNo from outsourcingindent PI,outsourcingindentsub PSI,projects P where PI.ProjectId = P.Id and  P.ProjectName like '" + tSelectedTex + "'   And  PI.CompanyId = " + Variabl.gCompanyId + " ";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                            //case "VendorName":

                            //    tQuery = "select PI.IndentId as SlNo, PI.IndentId as IndentId, PI.IndentNo as IndentNo, PI.IndentDate as IndentDate," +
                            //             "VM.VendName as VendName from Vendor VM INNER JOIN PurchaseIndent PI ON VM.VendId = PI.VendId " +
                            //             "where VM.VendName like '" + tSelectedTex + "' and PI.CompanyId=" + Variabl.gCompanyId + "";
                            //    dGridView.Columns["SlNo"].Visible = false;
                            //    break;
                    }
                    break;


                case "frmAdvanceLicense":

                    switch (tSelectedCriteria)
                    {
                        case "AdvanceLiscNo":
                            //tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ItemCode from item I where PSI.ForPartNoId = I.ItemId) as ForPartNo from outsourcingindent PI,outsourcingindentsub PSI where PI.IndentId =PSI.IndentId  AND PI.IndentNo like '" + tSelectedTex + "' AND PI.CompanyId = " + Variabl.gCompanyId + " ";
                            tQuery = "select AD.AdvLicNo as AdvanceLiscNo,(select C.CustName from Customer C where C.CustId = Ad.RefCustId) as Customer,(select I.ItemName from Item I where I.ItemId = ADL.CompId) as PartName from advance_license AD,advance_license_sub ADL where AD.Id = ADL.Id and AD.AdvLicNo like '" + tSelectedTex + "'";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "Customer":
                            //tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ItemCode from item I where PSI.ForPartNoId = I.ItemId) as ForPartNo from outsourcingindent PI,outsourcingindentsub PSI, Item I where PI.IndentId =PSI.IndentId AND PSI.ForPartNoId = I.ItemId AND I.ItemCode like '%" + tSelectedTex + "' AND PI.CompanyId = " + Variabl.gCompanyId + " ";
                            tQuery = "select AD.AdvLicNo as AdvanceLiscNo,(select C.CustName from Customer C where C.CustId = Ad.RefCustId) as Customer,(select I.ItemName from Item I where I.ItemId = ADL.CompId) as PartName from advance_license AD,advance_license_sub ADL where AD.Id = ADL.Id and  C.Customer like '%" + tSelectedTex + "'";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "PartName":
                            //tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ItemCode from item I where PSI.ForPartNoId = I.ItemId) as ForPartNo from outsourcingindent PI,outsourcingindentsub PSI,projects P where PI.ProjectId = P.Id and  P.ProjectName like '" + tSelectedTex + "'   And  PI.CompanyId = " + Variabl.gCompanyId + " ";
                            tQuery = "select AD.AdvLicNo as AdvanceLiscNo,(select C.CustName from Customer C where C.CustId = Ad.RefCustId) as Customer,(select I.ItemName from Item I where I.ItemId = ADL.CompId) as PartName from advance_license AD,advance_license_sub ADL where AD.Id = ADL.Id and  I.ItemName like '%" + tSelectedTex + "'";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                           
                    }
                    //cboSelectCriterea.Items.Add("AdvanceLiscNo");
                    //cboSelectCriterea.Items.Add("Customer");
                    //cboSelectCriterea.Items.Add("PartName");
                    //cboSelectCriterea.Items.Add("VendorName");
                    break;

                case "frmInstrumentType":
                    switch (tSelectedCriteria)
                    {
                        case "Description":
                            //tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ItemCode from item I where PSI.ForPartNoId = I.ItemId) as ForPartNo from outsourcingindent PI,outsourcingindentsub PSI where PI.IndentId =PSI.IndentId  AND PI.IndentNo like '" + tSelectedTex + "' AND PI.CompanyId = " + Variabl.gCompanyId + " ";
                            tQuery = "select ID as SNo,ID as Id,Description as Description,Code as Code from instrument_Type Where Description like '%" + tSelectedTex + "%' ";
                            General.Get_DBRec_BindGrid(dGridView, tQuery);
                            dGridView.Columns["Id"].Visible = false;
                            break;

                    }
                    //cboSelectCriterea.Items.Add("AdvanceLiscNo");
                    //cboSelectCriterea.Items.Add("Customer");
                    //cboSelectCriterea.Items.Add("PartName");
                    //cboSelectCriterea.Items.Add("VendorName");
                    break;

                case "FrmToolCribIssue":

                    switch (tSelectedCriteria)
                    {
                        case "IssNo":
                            //tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ItemCode from item I where PSI.ForPartNoId = I.ItemId) as ForPartNo from outsourcingindent PI,outsourcingindentsub PSI where PI.IndentId =PSI.IndentId  AND PI.IndentNo like '" + tSelectedTex + "' AND PI.CompanyId = " + Variabl.gCompanyId + " ";
                            tQuery = "select TC.IssId as SlNo,TC.IssId as IssId,TC.IssNo as IssueNo,TC.IssuedDate as IssuedDate,(select UserName from User U  where TC.IssuedBy = U.UserId) as IssuedBy from ToolCribIssue TC Where TC.IssNo like '%" + tSelectedTex + "%'";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "Customer":
                            //tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ItemCode from item I where PSI.ForPartNoId = I.ItemId) as ForPartNo from outsourcingindent PI,outsourcingindentsub PSI, Item I where PI.IndentId =PSI.IndentId AND PSI.ForPartNoId = I.ItemId AND I.ItemCode like '%" + tSelectedTex + "' AND PI.CompanyId = " + Variabl.gCompanyId + " ";
                            tQuery = "select TC.IssId as SlNo,TC.IssId as IssId,TC.IssNo as IssueNo,TC.IssuedDate as IssuedDate,(select UserName from User U  where TC.IssuedBy = U.UserId) as IssuedBy from ToolCribIssue TC Where TC.IssuedDate='" + tSelectedTex + "'";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;

                        case "PartName":
                            //tQuery = "select PI.IndentId as SlNo,PI.IndentId as IndentId,PI.IndentNo as IndentNo,(select P.ProjectName from Projects P where P.Id = PI.ProjectId) as Project,(select I.ItemCode from item I where PSI.ForPartNoId = I.ItemId) as ForPartNo from outsourcingindent PI,outsourcingindentsub PSI,projects P where PI.ProjectId = P.Id and  P.ProjectName like '" + tSelectedTex + "'   And  PI.CompanyId = " + Variabl.gCompanyId + " ";
                            tQuery = "select TC.IssId as SlNo,TC.IssId as IssId,TC.IssNo as IssueNo,TC.IssuedDate as IssuedDate,(select UserName from User U  where TC.IssuedBy = U.UserId) as IssuedBy from ToolCribIssue TC Where U.UserName like '%" + tSelectedTex + "%'";
                            dGridView.Columns["SlNo"].Visible = false;
                            break;


                    }
                    break;





                    //**********************************************    


            }
            General.Get_DBRec_BindGrid(dGridView, tQuery);
        }

        private void chIsactive_CheckedChanged(object sender, EventArgs e)
        {
            string tQuery = "";
            if (chIsactive.Checked == true)
            {
                switch (frmName)
                {
                    case "FrmCustomer":
                        tQuery = "select CustId as SlNo, CustId as CustomerId, VendCode as CustomerCode, CustName as CustomerName, CustAddr as Address, VATRegNo as TinNo, CSTno as CSTNo" +
                                 " from [Customer] CM  where CompanyId = " + Variabl.gCompanyId + " and IsActive=true";
                        General.Get_DBRec_BindGrid(dGridView, tQuery);
                        dGridView.Columns["CustomerId"].Visible = false;
                        break;

                    case "FrmVendor":
                        tQuery = "select VendId as SlNo, VendId as VendorId, VendorRef as VendorCode, VendName as VendorName, VendAddr as Address, VATRegNo as TinNo, CSTno as CSTNo" +
                                 " from [Vendor] where CompanyId = " + Variabl.gCompanyId + " and IsActive=true";
                        General.Get_DBRec_BindGrid(dGridView, tQuery);
                        dGridView.Columns["VendorId"].Visible = false;
                        break;

                    case "FrmSupplier":
                        tQuery = "select SuppId as SlNo, SuppId as SupplierId, VendCode as SupplierCode, SuppName as SupplierName, SuppAddr as Address, VATRegNo as TinNo, CstNo as CSTNo" +
                                 " from [Supplier] where CompanyId = " + Variabl.gCompanyId + " and IsActive=true";
                        General.Get_DBRec_BindGrid(dGridView, tQuery);
                        dGridView.Columns["SupplierId"].Visible = false;
                        break;

                    case "FrmItem":
                        tQuery = "SELECT PD.ItemId as SlNo, PD.ItemId as ItemId, PD.ItemCode as PartNumber ,PD.CompRefNo as FTPartCode ,PD.FTCode as FTCode  , CC.CategoryName as Category, PD.ItemName as ItemName, PD.MeasureUnit as Unit, PD.Rate as Rate " +
                          "FROM Category CC INNER JOIN Item PD ON CC.CategoryCode = PD.CategoryCode where PD.CompanyId = " + Variabl.gCompanyId + "  and PD.Hide=true";
                        General.Get_DBRec_BindGrid(dGridView, tQuery);
                        dGridView.Columns["ItemId"].Visible = false;
                        break;

                    case "FrmEnquiryItem":
                        tQuery = "SELECT PD.ItemId as SlNo, PD.ItemId as ItemId, PD.ItemCode as ItemCode, CC.CategoryName as Category, PD.ItemName as ItemName, PD.MeasureUnit as Unit, PD.Rate as Rate " +
                          "FROM Category CC INNER JOIN EnquiryItem PD ON CC.CategoryCode = PD.CategoryCode where PD.CompanyId = " + Variabl.gCompanyId + "  and PD.Hide=true";
                        General.Get_DBRec_BindGrid(dGridView, tQuery);
                        dGridView.Columns["ItemId"].Visible = false;
                        break;

                }
            }
            else
            {
                switch (frmName)
                {
                    case "FrmCustomer":
                        tQuery = "select CustId as SlNo, CustId as CustomerId,  VendCode as CustomerCode, CustName as CustomerName, CustAddr as Address, VATRegNo as TinNo, CSTno as CSTNo" +
                                 " from [Customer] CM  where CompanyId = " + Variabl.gCompanyId + " and IsActive=false";
                        General.Get_DBRec_BindGrid(dGridView, tQuery);
                        dGridView.Columns["CustomerId"].Visible = false;
                        break;

                    case "FrmVendor":
                        tQuery = "select VendId as SlNo, VendId as VendorId, VendorRef as VendorCode, VendName as VendorName, VendAddr as Address, VATRegNo as TinNo, CSTno as CSTNo" +
                               " from [Vendor] where CompanyId = " + Variabl.gCompanyId + " and IsActive=false";
                        General.Get_DBRec_BindGrid(dGridView, tQuery);
                        dGridView.Columns["VendorId"].Visible = false;
                        break;

                    case "FrmSupplier":
                        tQuery = "select SuppId as SlNo, SuppId as SupplierId, VendCode as SupplierCode, SuppName as SupplierName, SuppAddr as Address, VATRegNo as TinNo, CstNo as CSTNo" +
                                 " from [Supplier] where CompanyId = " + Variabl.gCompanyId + " and IsActive=false";
                        General.Get_DBRec_BindGrid(dGridView, tQuery);
                        dGridView.Columns["SupplierId"].Visible = false;
                        break;

                    case "FrmItem":
                        tQuery = "SELECT PD.ItemId as SlNo, PD.ItemId as ItemId,PD.ItemCode as PartNumber ,PD.CompRefNo as FTPartCode ,PD.FTCode as FTCode  , CC.CategoryName as Category, PD.ItemName as ItemName, PD.MeasureUnit as Unit, PD.Rate as Rate " +
                          "FROM Category CC INNER JOIN Item PD ON CC.CategoryCode = PD.CategoryCode where PD.CompanyId = " + Variabl.gCompanyId + "  and PD.Hide=false";
                        General.Get_DBRec_BindGrid(dGridView, tQuery);
                        dGridView.Columns["ItemId"].Visible = false;
                        break;

                    case "FrmEnquiryItem":
                        tQuery = "SELECT PD.ItemId as SlNo, PD.ItemId as ItemId, PD.ItemCode as ItemCode, CC.CategoryName as Category, PD.ItemName as ItemName, PD.MeasureUnit as Unit, PD.Rate as Rate " +
                          "FROM Category CC INNER JOIN EnquiryItem PD ON CC.CategoryCode = PD.CategoryCode where PD.CompanyId = " + Variabl.gCompanyId + "  and PD.Hide=false";
                        General.Get_DBRec_BindGrid(dGridView, tQuery);
                        dGridView.Columns["ItemId"].Visible = false;
                        break;

                    case "frmSpecialprocess":
                        tQuery = "SELECT SProcessid as SlNo, SProcessid As ProcessId, ProcessName as ProcessName, ProcessSpecification as ProcessSpecification,ProcessCost as ProcessCost" +
                          "FROM specialprocess  where PD.CompanyId = " + Variabl.gCompanyId + "";
                        General.Get_DBRec_BindGrid(dGridView, tQuery);
                        //dGridView.Columns["ItemId"].Visible = false;
                        break;

                    case "FrmPPCconfiguration":
                        tQuery = "";
                        General.Get_DBRec_BindGrid(dGridView, tQuery);
                        break;



                }
            }
        }

        private void rdbInBill_CheckedChanged(object sender, EventArgs e)
        {
            string tQuery = "select ServiceId as SlNo,ServiceId as ServiceId,InvNoIn as InvNo,Format(InvDate ,'dd/mm/yyyy') as InvDate," +
                    "(select CustName from ServiceCustomer where CustId = ServiceInv.CustId) as CustName,TotVal as TotVal " +
                    "from [ServiceInv] ServiceInv where CompanyId =  " + Variabl.gCompanyId + " And InvNoin is not null and invnoIn<> 'Nil'  And InBill=true order by ServiceId";
            General.Get_DBRec_BindGrid(dGridView, tQuery);
            dGridView.Columns["ServiceId"].Visible = false;
        }

        private void rdbOutBill_CheckedChanged(object sender, EventArgs e)
        {
            string tQuery = "select ServiceId as SlNo,ServiceId as ServiceId,InvNo as InvNo,Format(InvDate ,'dd/mm/yyyy') as InvDate," +
                    "(select CustName from ServiceCustomer where CustId = ServiceInv.CustId) as CustName,TotVal as TotVal " +
                    "from [ServiceInv] ServiceInv where CompanyId =  " + Variabl.gCompanyId + " And InvNo is not null and invno<> 'Nil' And OutBill=true order by ServiceId";
            General.Get_DBRec_BindGrid(dGridView, tQuery);
            dGridView.Columns["ServiceId"].Visible = false;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dGridView.Rows.Count > 0)
            {
                int Index = dGridView.Columns.Count - 1;
                char letter = (char)('A' + (char)(Index % 26));
                string row = "A2";
                string column = "" + letter + "2";

                Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
                // creating new WorkBook within Excel application
                Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);
                // creating new Excelsheet in workbook
                Microsoft.Office.Interop.Excel._Worksheet worksheet = null;
                // see the excel sheet behind the program

                app.Visible = true;
                // get the reference of first sheet. By default its name is Sheet1.
                // store its reference to worksheet
                try
                {
                    //Fixed:(Microsoft.Office.Interop.Excel.Worksheet)
                    worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.Sheets["Sheet1"];
                    worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.ActiveSheet;

                    // To print Comapny name and address in cell(1,1)
                    Excel.Range range = worksheet.get_Range(row, column);
                    //range = worksheet.Range[(Excel.Range)worksheet.Cells[1, 1], (Excel.Range)worksheet.Cells[1, Index + 1]];
                    //range.Merge();
                    //range.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    //range.Font.Bold = true;//Sets the Bold
                    //((Excel.Range)worksheet.Cells[1, 1]).Value = Variabl.gCompanyName;
                    range = worksheet.get_Range(row, column);
                    range.Interior.ColorIndex = 15;//This sets it to gray
                    range.Font.Bold = true;//Sets the Bold
                    range.NumberFormat = "@";//Sets it to numeric


                    
                    // storing header part in Excel
                    for (int i = 1; i < dGridView.Columns.Count + 1; i++)
                    {
                        worksheet.Cells[2, i] = dGridView.Columns[i - 1].HeaderText;
                    }

                    // storing Each row and column value to excel sheet
                    
                    for (int i = 0; i < dGridView.Rows.Count; i++)
                    {
                        for (int j = 0; j < dGridView.Columns.Count; j++)
                        {
                            
                            if(dGridView.Columns[j].HeaderText.IndexOf("Date")>0)
                                worksheet.Cells[i + 3, j + 1] = Convert.ToDateTime(dGridView.Rows[i].Cells[j].Value).ToString("dd/MM/yyyy");
                            else
                                worksheet.Cells[i + 3, j + 1] = dGridView.Rows[i].Cells[j].Value == null ? "" : dGridView.Rows[i].Cells[j].Value.ToString();
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    //app.Quit();
                    worksheet.PrintPreview();
                    workbook = null;
                    app = null;
                }
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "No Data To Print....");
            }
        }

        private void txtSelectText_TextChanged(object sender, EventArgs e)
        {
            if (cboSelectCriterea.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select Criteria...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cboSelectCriterea.Focus();
                return;
            }
            else
            {
                LoadGridOnCriteria();
            }
        }

        private void dGridView_Click(object sender, EventArgs e)
        {
            //dGridView.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.EnableResizing;
            //dGridView.AutoSize = true;
            //dGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            //dGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        
        


        

        
       

    }
}