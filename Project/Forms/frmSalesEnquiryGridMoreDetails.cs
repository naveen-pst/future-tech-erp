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

namespace eTrans.Forms
{
    public partial class frmSalesEnquiryGridMoreDetails : Form
    {
        clsSalesEnquiryGridMoreDdetails objSalesEnquiryGridMoreDetails = new clsSalesEnquiryGridMoreDdetails();

        double YearlyQty = 0;

        public frmSalesEnquiryGridMoreDetails()
        {
            InitializeComponent();
        }

        private void frmSalesEnquiryGridMoreDetails_Load(object sender, EventArgs e)
        {
                ClearFields();
                LoadDefaults();



                //float widthRatio = Screen.PrimaryScreen.Bounds.Width / 1280;
                //float heightRatio = Screen.PrimaryScreen.Bounds.Height / 800f;
                //SizeF scale = new SizeF(widthRatio, heightRatio);
                //this.Scale(scale);
                //foreach (Control control in this.Controls)
                //{
                //    control.Font = new Font("Verdana", control.Font.SizeInPoints * heightRatio * widthRatio);
                //}


               
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);


            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void LoadDefaults()
        {
            string  RMId;
            objSalesEnquiryGridMoreDetails.LoadComboDefaults(cmbGrainDirection, cmbRMType,cmbCurrency);
            General.Load_Combo(cmbFAIMachining, "Select * from FAIMcIteration");
            General.Load_Combo(cmbTransportType, "Select * from Freight");



            Label1.Visible = false;  //As per confirmation with Abhay on 29/12/2018
            cmbRMType.Visible = false; // Madhav Wanted this due to some reason but Abhay asked to remove this

            txtRMSizeToBeProcured_L.Text = "0";
            txtRMSizeToBeProcured_W.Text = "0";
            txtRMSizeToBeProcured_T.Text = "0";
            txtNestingX.Text = "1";
            txtNestingY.Text = "1";
            txtPartEnvelope_L.Text = "0";
            txtPartEnvelope_W.Text = "0";
            txtPartEnvelope_T.Text = "0";
            txtMachiningAllOnRM_L.Text = "0";
            txtMachiningAllOnRM_W.Text = "0";
            txtMachiningAllOnRM_T.Text = "0";
            txtMinimumRequiredRM_L.Text = "0";
            txtMinimumRequiredRM_W.Text = "0";
            txtMinimumRequiredRM_T.Text = "0";
            txtNRC.Text = "0";
            txtRMPieceCost.Text = "0";
            txtMachiningCost.Text = "0";
            txtSpecialProcessCost.Text = "0";
            //txtFixtureCost.Text = "0";
            txtFinishingBenchCost.Text = "0";
            txtCMMCost.Text = "0";
            txtInspectionCost.Text = "0";
            //txtToolingCost.Text = "0";
            txtAdditionalCost.Text = "0";
            txtTransportCost.Text = "0";
            txtDeburrCost.Text = "0";
            cmbGrainDirection.Text = "NA";
            txtWeight.Text = "0";
            txtCurrencyExchange.Text = "0";
            txtFixtureCostPerKG.Text = "0";
            txtNoOfFixtures.Text = "0";
            txtFixtureCostPerHr.Text = "0";
            txtNoOfFixtureHrs.Text = "0";
            txtMachiningNDesigningCostPerHr.Text = "0";
            txtNoOfMachiningNDesigningHrs.Text = "0";
            txtCAMProgCostPerHr.Text = "0";
            txtNoOfCAMProgHrs.Text = "0";
            txtCAMDevpCostPerHr.Text = "0";
            txtNoOfCAMDevpHrs.Text = "0";
            txtVisualInspectionCostPerHr.Text = "0";
            txtNoOfVisualIspectionHrs.Text= "0";
            txtInspectionCostPerHr.Text = "0";
            txtNoOfInspectionHrs.Text = "0";
            txtPolishNDeburrCostPerHr.Text = "0";
            txtNoOfPolishNDeburrHrs.Text = "0";
            txtAssemblyCostPerHr.Text = "0";
            NoOfAssemblyHrs.Text = "0";
            txtNoOfPepoleForAssy.Text = "0";
            txtPackageCostPerBox.Text = "0";
            txtNoOfPackageBoxes.Text = "0";
            txtQtyPerPackageBox.Text = "0";
            txtPackageCost.Text = "0";
            txtAdvLicensePer.Text = "0";
            txtFixtureRMWtAddnlPer.Text = "10";
            txtTransportPartNetWt.Text = "0";
            txtTransportDespQty.Text = "0";
            txtTransportRate.Text = "0";




            RMId = General.Retrieve_Name("Select RMSpec from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " and AssemblyId =" + Variabl.gSalesEnquiryAssyId);

            if (RMId == "")
            {
                HideControlsForStandardItem(false); //Hide controls
                this.Height = 421;
                btnAdd.Top = 310;
                btnQuit.Top = 310;
            }
            else
            {
                HideControlsForStandardItem(true); //Show Controls
                this.Height=607;
                btnAdd.Top=684;
                btnQuit.Top = 684;
            }


            //grp.Text = "PartNo: " + General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gSalesEnquiryItemId);
            //grp.Text = "RM: " + General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + RMId);

            lblPart.Text = "PartNo: " + General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + Variabl.gSalesEnquiryItemId);
            lblRM.Text = "RM: " + RMId;
            YearlyQty = General.Retrieve_Id("Select YearlyQty from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " and AssemblyId =" + Variabl.gSalesEnquiryAssyId);
            lblYearlyQty.Text = "Total Qty:" + YearlyQty.ToString("0.00");

            if(General.Retrieve_Double("Select TotalAdvLicense from EnquirySales Where EnquiryId = " + Variabl.gSalesEnquiryId)>0)
            {
                double TotlalAdvLicenseCost = 0, ItemAdvLicenseCost = 0;
                TotlalAdvLicenseCost = General.Retrieve_Double("Select TotalAdvLicense from EnquirySales Where EnquiryId = " + Variabl.gSalesEnquiryId);
                rdbAdvance.Checked = true;
            }

            DataTable RMTable;
            if (General.Retrieve_Double("Select RMBasicRate from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " and AssemblyId =" + Variabl.gSalesEnquiryAssyId) > 0)
            {
                RMTable = General.Get_DBRec_Details("Select * from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " and AssemblyId =" + Variabl.gSalesEnquiryAssyId);
                if (RMTable.Rows.Count > 0)
                {
                    txtRMBasicRate.Text = Convert.ToDouble(RMTable.Rows[0]["RMBasicRate"]).ToString("0.00");
                    txtRMInsurance.Text = Convert.ToDouble(RMTable.Rows[0]["RMInsurance"]).ToString("0.00");
                    txtRMLogisticFactor.Text = Convert.ToDouble(RMTable.Rows[0]["RMLogisticFactor"]).ToString("0.00");
                    txtRMCess.Text = Convert.ToDouble(RMTable.Rows[0]["RMBasicCustomDuty"]).ToString("0.00");
                    txtRMSGST.Text = Convert.ToDouble(RMTable.Rows[0]["RMSGST"]).ToString("0.00");
                    txtRMCGST.Text = Convert.ToDouble(RMTable.Rows[0]["RMCGST"]).ToString("0.00");
                    txtRMIGST.Text = Convert.ToDouble(RMTable.Rows[0]["RMIGST"]).ToString("0.00");

                }
            }

            else
            {
                RMTable = General.Get_DBRec_Details("Select * from Item Where ItemCode = '" + RMId + "'");
                if (RMTable.Rows.Count > 0)
                {
                    txtRMBasicRate.Text = Convert.ToDouble(RMTable.Rows[0]["Rate"]).ToString("0.00");
                    //txtRMInsurance.Text = Convert.ToDouble(RMTable.Rows[0]["Insurance"]).ToString("0.00");
                    txtRMLogisticFactor.Text = Convert.ToDouble(RMTable.Rows[0]["LogisticFactor"]).ToString("0.00");
                    txtRMCess.Text = Convert.ToDouble(RMTable.Rows[0]["BasicCustomsDuty"]).ToString("0.00");
                    txtRMSGST.Text = Convert.ToDouble(RMTable.Rows[0]["SGST"]).ToString("0.00");
                    txtRMCGST.Text = Convert.ToDouble(RMTable.Rows[0]["CGST"]).ToString("0.00");
                    txtRMIGST.Text = Convert.ToDouble(RMTable.Rows[0]["IGST"]).ToString("0.00");
                }
            }
           

            

            //grp.Text = lblPart + General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gSalesEnquiryItemId);
            //grp.Text = lblRM + General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + RMId);

        



            //rdbAdvance.Text = "false";
            //rdbWithDuty.Text = "false";
            //txtFinanceCost.Text = "0";
            //txtRMHoldingPeriod.Text = "0";
            //txtTotalfinanceCost.Text = "0";
            //txtIndicativeCost.Text = "0";
            //txtRMBlockCost.Text = "0";
            //txtRMPieceCost.Text = "0";
            //txtRMPrice.Text = "0";


            //rdbSeperateNRC.Text = "false";
            //rdbAmortisedNRC.Text = "false";
            //txtNRCRMCost.Text = "0";
            //txtNRCFixtureDesignCost.Text = "0";
            //txtNRCSpecialTools.Text = "0";
            //txtNRCCMMCost.Text = "0";
            //txtNRCFixtureMachinCost.Text = "0";
            //txtNRCProgingCost.Text = "0";
            //txtNRCGuages.Text = "0";
            //txtAmortisationYears.Text = "0";


            txtCMMRate.Text = "0";
            txtCMMProgTime.Text = "0";
            txtCMMPartSetUpTime.Text = "0";
            txtCMMInspectionTime.Text = "0";
           // txtTotalCMMCost.Text = "0";
         




            txtNRC.Text = "0";
            DataTable Table = new DataTable();
            DataTable Table2 = new DataTable();
            //if (Variabl.gGridAddOrUpdate == true)
            //{
            if (General.Retrieve_Double("Select RMCost from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " and AssemblyId=" + Variabl.gSalesEnquiryAssyId) == 0)
            {
                Table = General.Get_DBRec_Details("Select * from EnquirySalesSub where ItemId =" + Variabl.gSalesEnquiryItemId + " and AssemblyId=" + Variabl.gSalesEnquiryAssyId + " Order by EnquiryId Desc");
                btnAdd.Text = "&Add";
                //sending record of prevous enquiry to load as default values
                //Table.AsEnumerable().Take(1).CopyToDataTable(Table2, LoadOption.OverwriteChanges);  

                Table2 = Table.Clone();
                var row = Table.Rows[0];
                Table2.ImportRow(row);
                Display_Values_from_Table(Table2);
            }
            else
            {
                Table = General.Get_DBRec_Details("Select * from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " and AssemblyId=" + Variabl.gSalesEnquiryAssyId);
                btnAdd.Text = "&Update";

                Display_Values_from_Table(Table);
            }
            //}
            //else
            //{

            //    DataTable Table = General.Get_DBRec_Details("Select * from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " and AssemblyId=" + Variabl.gSalesEnquiryAssyId);
            //    btnAdd.Text = "&Update";

            //    Display_Values_from_Table(Table);
           
            //}
            PartEnvolope();
          //  txtWeight.Text = FunWeightCalc().ToString("0.00");

        }

        private void Display_Values_from_Table(DataTable Table)
        {
            txtRMSizeToBeProcured_L.Text = (Convert.IsDBNull(Table.Rows[0]["RMSizeToBeProcured_L"]) ? "0" : Table.Rows[0]["RMSizeToBeProcured_L"]).ToString();
            txtRMSizeToBeProcured_W.Text = (Convert.IsDBNull(Table.Rows[0]["RMSizeToBeProcured_W"]) ? "0" : Table.Rows[0]["RMSizeToBeProcured_W"]).ToString();
            txtRMSizeToBeProcured_T.Text = (Convert.IsDBNull(Table.Rows[0]["RMSizeToBeProcured_T"]) ? "0" : Table.Rows[0]["RMSizeToBeProcured_W"]).ToString();
            txtNestingX.Text = (Convert.IsDBNull(Table.Rows[0]["NestingX"]) ? "1" : Table.Rows[0]["NestingX"]).ToString();
            txtNestingY.Text = (Convert.IsDBNull(Table.Rows[0]["NestingY"]) ? "1" : Table.Rows[0]["NestingY"]).ToString();
            txtQtyFromBlock.Text = (Convert.ToDouble(txtNestingX.Text) * Convert.ToDouble(txtNestingY.Text)).ToString();
            cmbGrainDirection.Text = (Convert.IsDBNull(Table.Rows[0]["GrainDirection"]) ? "0" : Table.Rows[0]["GrainDirection"]).ToString();
            cmbRMType.Text = (Convert.IsDBNull(Table.Rows[0]["RMType"]) ? "0" : Table.Rows[0]["RMType"]).ToString();

            //Always load PartEnvelope Details from existing Enquiry
            DataTable PartEnvelopeTable = General.Get_DBRec_Details("Select * from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " and AssemblyId=" + Variabl.gSalesEnquiryAssyId);
            if (PartEnvelopeTable.Rows.Count > 0)
            {
                txtPartEnvelope_L.Text = (Convert.IsDBNull(Table.Rows[0]["PartEnvelope_L"]) ? "0" : PartEnvelopeTable.Rows[0]["PartEnvelope_L"]).ToString();
                txtPartEnvelope_W.Text = (Convert.IsDBNull(Table.Rows[0]["PartEnvelope_W"]) ? "0" : PartEnvelopeTable.Rows[0]["PartEnvelope_W"]).ToString();
                txtPartEnvelope_T.Text = (Convert.IsDBNull(Table.Rows[0]["PartEnvelope_T"]) ? "0" : PartEnvelopeTable.Rows[0]["PartEnvelope_T"]).ToString();

                //Following details should always come from same enquiry. It should not come from previous enquiry
                txtMachiningCost.Text = (Convert.IsDBNull(PartEnvelopeTable.Rows[0]["MachiningCost"]) ? "0" : PartEnvelopeTable.Rows[0]["MachiningCost"]).ToString();
                txtSpecialProcessCost.Text = (Convert.IsDBNull(PartEnvelopeTable.Rows[0]["TotalSpclProcCost"]) ? "0" : PartEnvelopeTable.Rows[0]["TotalSpclProcCost"]).ToString();
            }

            txtMachiningAllOnRM_L.Text = (Convert.IsDBNull(Table.Rows[0]["MachiningAllOnRM_L"]) ? "0" : Table.Rows[0]["MachiningAllOnRM_L"]).ToString();
            txtMachiningAllOnRM_W.Text = (Convert.IsDBNull(Table.Rows[0]["MachiningAllOnRM_W"]) ? "0" : Table.Rows[0]["MachiningAllOnRM_W"]).ToString();
            txtMachiningAllOnRM_T.Text = (Convert.IsDBNull(Table.Rows[0]["MachiningAllOnRM_T"]) ? "0" : Table.Rows[0]["MachiningAllOnRM_T"]).ToString();

            txtMinimumRequiredRM_L.Text = (Convert.IsDBNull(Table.Rows[0]["MinimumRequiredRM_L"]) ? "0" : Table.Rows[0]["MinimumRequiredRM_L"]).ToString();
            txtMinimumRequiredRM_W.Text = (Convert.IsDBNull(Table.Rows[0]["MinimumRequiredRM_W"]) ? "0" : Table.Rows[0]["MinimumRequiredRM_W"]).ToString();
            txtMinimumRequiredRM_T.Text = (Convert.IsDBNull(Table.Rows[0]["MinimumRequiredRM_T"]) ? "0" : Table.Rows[0]["MinimumRequiredRM_T"]).ToString();

            txtNRC.Text = (Convert.IsDBNull(Table.Rows[0]["NRC"]) ? "0" : Table.Rows[0]["NRC"]).ToString();
            txtRMPieceCost.Text = (Convert.IsDBNull(Table.Rows[0]["RMCost"]) ? "0" : Table.Rows[0]["RMCost"]).ToString();

            //txtFixtureCost.Text = (Convert.IsDBNull(Table.Rows[0]["FixtureCost"]) ? "0" : Table.Rows[0]["FixtureCost"]).ToString();
            txtFinishingBenchCost.Text = (Convert.IsDBNull(Table.Rows[0]["FinishingBenchCost"]) ? "0" : Table.Rows[0]["FinishingBenchCost"]).ToString();
            txtInspectionCost.Text = (Convert.IsDBNull(Table.Rows[0]["InspectionCost"]) ? "0" : Table.Rows[0]["InspectionCost"]).ToString();
            txtCMMCost.Text = (Convert.IsDBNull(Table.Rows[0]["CMMCost"]) ? "0" : Table.Rows[0]["CMMCost"]).ToString();
            //txtToolingCost.Text = (Convert.IsDBNull(Table.Rows[0]["ToolingCost"]) ? "0" : Table.Rows[0]["ToolingCost"]).ToString();
            txtAdditionalCost.Text = (Convert.IsDBNull(Table.Rows[0]["AdditionalCost"]) ? "0" : Table.Rows[0]["AdditionalCost"]).ToString();
            txtTransportCost.Text = (Convert.IsDBNull(Table.Rows[0]["TransportCost"]) ? "0" : Table.Rows[0]["TransportCost"]).ToString();
            txtDeburrCost.Text = (Convert.IsDBNull(Table.Rows[0]["DeburrCost"]) ? "0" : Table.Rows[0]["DeburrCost"]).ToString();
            txtPLDrawingNotes.Text = (Convert.IsDBNull(Table.Rows[0]["PL_DrawingNotes"]) ? " " : Table.Rows[0]["PL_DrawingNotes"]).ToString();
            txtSpecialProcessDetails.Text = (Convert.IsDBNull(Table.Rows[0]["SpecialProcessDetails"]) ? "" : Table.Rows[0]["SpecialProcessDetails"]).ToString();
            txtStandardRef.Text = (Convert.IsDBNull(Table.Rows[0]["StandardRef"]) ? " " : Table.Rows[0]["StandardRef"]).ToString();
            txtAddnlEquipmentRequirement.Text = (Convert.IsDBNull(Table.Rows[0]["AddnlEquipmentRequirement"]) ? " " : Table.Rows[0]["AddnlEquipmentRequirement"]).ToString();
            //txtWeight.Text = (Convert.IsDBNull(Table.Rows[0]["Weight"]) ? "0" : Convert.ToDouble(Table.Rows[0]["Weight"]).ToString("0.00")).ToString();

            rdbAdvance.Checked = Convert.ToBoolean(Convert.IsDBNull(Table.Rows[0]["IsAdvance"]) ? "false" : Table.Rows[0]["IsAdvance"]);
            rdbWithDuty.Checked = Convert.ToBoolean(Convert.IsDBNull(Table.Rows[0]["IsWithDuty"]) ? "false" : Table.Rows[0]["IsWithDuty"]);
            rdbLocal.Checked = Convert.ToBoolean(Convert.IsDBNull(Table.Rows[0]["IsLocal"]) ? "false" : Table.Rows[0]["IsLocal"]);
            txtFinanceCost.Text = (Convert.IsDBNull(Table.Rows[0]["FinanceCost"]) ? "0" : Table.Rows[0]["FinanceCost"]).ToString();
            txtRMHoldingPeriod.Text = (Convert.IsDBNull(Table.Rows[0]["RMHoldingPeriod"]) ? "0" : Table.Rows[0]["RMHoldingPeriod"]).ToString();
            txtTotalfinanceCost.Text = (Convert.IsDBNull(Table.Rows[0]["TotalFinanceCost"]) ? "0" : Table.Rows[0]["TotalFinanceCost"]).ToString();
            txtIndicativeCost.Text = (Convert.IsDBNull(Table.Rows[0]["IndicativeRMCost"]) ? "0" : Table.Rows[0]["IndicativeRMCost"]).ToString();
            txtRMBlockCost.Text = (Convert.IsDBNull(Table.Rows[0]["RMBlockCost"]) ? "0" : Table.Rows[0]["RMBlockCost"]).ToString();
            //txtRMPieceCost.Text = (Convert.IsDBNull(Table.Rows[0]["RMPieceCost"]) ? "0" : Table.Rows[0]["RMPieceCost"]).ToString();
            txtRMPrice.Text = (Convert.IsDBNull(Table.Rows[0]["RMPrice"]) ? "0" : Table.Rows[0]["RMPrice"]).ToString();


            rdbSeperateNRC.Checked = Convert.ToBoolean(Convert.IsDBNull(Table.Rows[0]["IsSeperateNRC"]) ? "false" : Table.Rows[0]["IsSeperateNRC"]);
            rdbAmortisedNRC.Checked = Convert.ToBoolean(Convert.IsDBNull(Table.Rows[0]["IsAmortisedNRC"]) ? "false" : Table.Rows[0]["IsAmortisedNRC"]);
            txtNRCRMCost.Text = (Convert.IsDBNull(Table.Rows[0]["NRCRMCost"]) ? "0" : Table.Rows[0]["NRCRMCost"]).ToString();
            txtNRCFixtureDesignCost.Text = (Convert.IsDBNull(Table.Rows[0]["NRCFixtureDesignCost"]) ? "0" : Table.Rows[0]["NRCFixtureDesignCost"]).ToString();
            txtNRCSpecialTools.Text = (Convert.IsDBNull(Table.Rows[0]["NRCSpecialTools"]) ? "0" : Table.Rows[0]["NRCSpecialTools"]).ToString();
            txtNRCCMMCost.Text = (Convert.IsDBNull(Table.Rows[0]["NRCCMMCost"]) ? "0" : Table.Rows[0]["NRCCMMCost"]).ToString();
            txtNRCFixtureMachinCost.Text = (Convert.IsDBNull(Table.Rows[0]["NRCFixtureMachinCost"]) ? "0" : Table.Rows[0]["NRCFixtureMachinCost"]).ToString();
            txtNRCProgingCost.Text = (Convert.IsDBNull(Table.Rows[0]["NRCProgingCost"]) ? "0" : Table.Rows[0]["NRCProgingCost"]).ToString();
            txtNRCGuages.Text = (Convert.IsDBNull(Table.Rows[0]["Gauges"]) ? "0" : Table.Rows[0]["Gauges"]).ToString();
            txtAmortisationYears.Text = (Convert.IsDBNull(Table.Rows[0]["AmortisationYears"]) ? "0" : Table.Rows[0]["AmortisationYears"]).ToString();


            if (Convert.ToBoolean(Table.Rows[0]["ConsiderBlockRMCost"]) == true)
            {
                rdbConsiderBlockCost.Checked = true;
            }
            else
            {
                rdbConsiderFinalRMPrice.Checked = true;
            }

            if (Convert.ToBoolean(Table.Rows[0]["CMMApplicableOrNot"]) == true)
            {
                rdbCMMApplicable.Checked = true;
            }
            else
            {
                rdbCMMNotApplicable.Checked = true;
            }
            //rdbCMMApplicable.Checked = Convert.ToBoolean(Convert.IsDBNull(Table.Rows[0]["CMMApplicableOrNot"]) ? "false" : Table.Rows[0]["CMMApplicableOrNot"]);
            //rdbCMMNotApplicable.Checked = Convert.ToBoolean(Convert.IsDBNull(Table.Rows[0]["CMMApplicableOrNot"]) ? "false" : Table.Rows[0]["CMMApplicableOrNot"]);
            txtCMMRate.Text = (Convert.IsDBNull(Table.Rows[0]["CMMRate"]) ? "0" : Table.Rows[0]["CMMRate"]).ToString();
            txtCMMProgTime.Text = (Convert.IsDBNull(Table.Rows[0]["CMMTime"]) ? "0" : Table.Rows[0]["CMMTime"]).ToString();
            txtCMMPartSetUpTime.Text = (Convert.IsDBNull(Table.Rows[0]["CMMPartSetUpTime"]) ? "0" : Table.Rows[0]["CMMPartSetUpTime"]).ToString();
            txtCMMInspectionTime.Text = (Convert.IsDBNull(Table.Rows[0]["CMMInspectionTime"]) ? "0" : Table.Rows[0]["CMMInspectionTime"]).ToString();
            cmbCurrency.SelectedValue = (Convert.IsDBNull(Table.Rows[0]["RMCurrencyId"]) ? "0" : Table.Rows[0]["RMCurrencyId"]).ToString();

            txtFixtureCostPerKG.Text = (Convert.IsDBNull(Table.Rows[0]["FixtureCostPerKG"]) ? "0" : Table.Rows[0]["FixtureCostPerKG"]).ToString();
            txtNoOfFixtures.Text = (Convert.IsDBNull(Table.Rows[0]["NoOfFixtures"]) ? "0" : Table.Rows[0]["NoOfFixtures"]).ToString();
            txtFixtureCostPerHr.Text = (Convert.IsDBNull(Table.Rows[0]["FixtureCostPerHr"]) ? "0" : Table.Rows[0]["FixtureCostPerHr"]).ToString();
            txtNoOfFixtureHrs.Text = (Convert.IsDBNull(Table.Rows[0]["NoOfFixtureHrs"]) ? "0" : Table.Rows[0]["NoOfFixtureHrs"]).ToString();
            txtMachiningNDesigningCostPerHr.Text = (Convert.IsDBNull(Table.Rows[0]["MachiningNDesigningCostPerHr"]) ? "0" : Table.Rows[0]["MachiningNDesigningCostPerHr"]).ToString();
            txtNoOfMachiningNDesigningHrs.Text = (Convert.IsDBNull(Table.Rows[0]["NoOfMachiningNDesigningHrs"]) ? "0" : Table.Rows[0]["NoOfMachiningNDesigningHrs"]).ToString();
            txtCAMProgCostPerHr.Text = (Convert.IsDBNull(Table.Rows[0]["CAMProgCostPerHr"]) ? "0" : Table.Rows[0]["CAMProgCostPerHr"]).ToString();
            txtNoOfCAMProgHrs.Text = (Convert.IsDBNull(Table.Rows[0]["NoOfCAMProgHrs"]) ? "0" : Table.Rows[0]["NoOfCAMProgHrs"]).ToString();
            txtCAMDevpCostPerHr.Text = (Convert.IsDBNull(Table.Rows[0]["CAMDevpCostPerHr"]) ? "0" : Table.Rows[0]["CAMDevpCostPerHr"]).ToString();
            txtNoOfCAMDevpHrs.Text = (Convert.IsDBNull(Table.Rows[0]["NoOfCAMDevpHrs"]) ? "0" : Table.Rows[0]["NoOfCAMDevpHrs"]).ToString();
            txtVisualInspectionCostPerHr.Text = (Convert.IsDBNull(Table.Rows[0]["VisualInspectionCostPerHr"]) ? "0" : Table.Rows[0]["VisualInspectionCostPerHr"]).ToString();
            txtNoOfVisualIspectionHrs.Text = (Convert.IsDBNull(Table.Rows[0]["NoOfVisualIspectionHrs"]) ? "0" : Table.Rows[0]["NoOfVisualIspectionHrs"]).ToString();
            txtInspectionCostPerHr.Text = (Convert.IsDBNull(Table.Rows[0]["InspectionCostPerHr"]) ? "0" : Table.Rows[0]["InspectionCostPerHr"]).ToString();
            txtNoOfInspectionHrs.Text = (Convert.IsDBNull(Table.Rows[0]["NoOfInspectionHrs"]) ? "0" : Table.Rows[0]["NoOfInspectionHrs"]).ToString();
            txtPolishNDeburrCostPerHr.Text = (Convert.IsDBNull(Table.Rows[0]["PolishNDeburrCostPerHr"]) ? "0" : Table.Rows[0]["PolishNDeburrCostPerHr"]).ToString();
            txtNoOfPolishNDeburrHrs.Text = (Convert.IsDBNull(Table.Rows[0]["NoOfPolishNDeburrHrs"]) ? "0" : Table.Rows[0]["NoOfPolishNDeburrHrs"]).ToString();
            txtAssemblyCostPerHr.Text = (Convert.IsDBNull(Table.Rows[0]["AssemblyCostPerHr"]) ? "0" : Table.Rows[0]["AssemblyCostPerHr"]).ToString();
            NoOfAssemblyHrs.Text = (Convert.IsDBNull(Table.Rows[0]["NoOfAssemblyHrs"]) ? "0" : Table.Rows[0]["NoOfAssemblyHrs"]).ToString();
            txtNoOfPepoleForAssy.Text = (Convert.IsDBNull(Table.Rows[0]["NoOfPepoleForAssy"]) ? "0" : Table.Rows[0]["NoOfPepoleForAssy"]).ToString();
            txtPackageCostPerBox.Text = (Convert.IsDBNull(Table.Rows[0]["PackageCostPerBox"]) ? "0" : Table.Rows[0]["PackageCostPerBox"]).ToString();
            txtNoOfPackageBoxes.Text = (Convert.IsDBNull(Table.Rows[0]["NoOfPackageBoxes"]) ? "0" : Table.Rows[0]["NoOfPackageBoxes"]).ToString();
            txtQtyPerPackageBox.Text = (Convert.IsDBNull(Table.Rows[0]["QtyPerPackageBox"]) ? "0" : Table.Rows[0]["QtyPerPackageBox"]).ToString();
            txtPackageCost.Text = (Convert.IsDBNull(Table.Rows[0]["PackageCost"]) ? "0" : Table.Rows[0]["PackageCost"]).ToString();
            txtAdvLicensePer.Text = (Convert.IsDBNull(Table.Rows[0]["AdvLicensePer"]) ? "0" : Table.Rows[0]["AdvLicensePer"]).ToString();
            cmbFAIMachining.SelectedValue = Convert.ToInt16(Convert.IsDBNull(Table.Rows[0]["FAIMcIteration"]) ? "0" : Table.Rows[0]["FAIMcIteration"]);
            txtFixtureRMWtAddnlPer.Text = (Convert.IsDBNull(Table.Rows[0]["FixtureRMWtAddnlPer"]) ? "0" : Table.Rows[0]["FixtureRMWtAddnlPer"]).ToString();
            cmbFixtrueRMWtThickness.Text = (Convert.IsDBNull(Table.Rows[0]["FixtureRMWtThickness"]) ? "" : Table.Rows[0]["FixtureRMWtThickness"]).ToString();
            txtTransportPartNetWt.Text = (Convert.IsDBNull(Table.Rows[0]["TransportPartNetWt"]) ? "0" : Table.Rows[0]["TransportPartNetWt"]).ToString();
            txtTransportDespQty.Text = (Convert.IsDBNull(Table.Rows[0]["TransportDespQty"]) ? "0" : Table.Rows[0]["TransportDespQty"]).ToString();
            txtTransportRate.Text = (Convert.IsDBNull(Table.Rows[0]["TransportRate"]) ? "0" : Table.Rows[0]["TransportRate"]).ToString();
            cmbTransportType.SelectedValue = (Convert.IsDBNull(Table.Rows[0]["TransportTypeId"]) ? "0" : Table.Rows[0]["TransportTypeId"]).ToString();

            if (Convert.ToInt32(cmbCurrency.SelectedValue) > 1)
            {
                lblCurrencySymbol.Text = "1 " + General.Retrieve_Name("Select Symbol from CurrencyType Where CurrencyId=" + cmbCurrency.SelectedValue) + " = ";
                grbCurrency.Visible = true;
                txtCurrencyExchange.Text = (Convert.IsDBNull(Table.Rows[0]["RMCurrencyExchangeVal"]) ? "0" : Table.Rows[0]["RMCurrencyExchangeVal"]).ToString();
            }
            else
            {
                grbCurrency.Visible = false;
            }

            funNRCCalculation();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if ((IsValidData()) == true)
            {
                DialogResult res = MessageBox.Show("Do you want to update Data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (res == DialogResult.Yes)
                {
                    clsVSalesEnquiryGridMoreDdetails objVSalesEnquiryGridMoreDetails = new clsVSalesEnquiryGridMoreDdetails();

                    objVSalesEnquiryGridMoreDetails.RMSizeToBeProcured_L = string.IsNullOrEmpty(txtRMSizeToBeProcured_L.Text) ? 0 : Convert.ToDouble(txtRMSizeToBeProcured_L.Text);
                    objVSalesEnquiryGridMoreDetails.RMSizeToBeProcured_W = Convert.ToDouble(txtRMSizeToBeProcured_W.Text);
                    objVSalesEnquiryGridMoreDetails.RMSizeToBeProcured_T = Convert.ToDouble(txtRMSizeToBeProcured_T.Text);
                    objVSalesEnquiryGridMoreDetails.NestingX = Convert.ToDouble(txtNestingX.Text);
                    objVSalesEnquiryGridMoreDetails.NestingY = Convert.ToDouble(txtNestingY.Text);
                    objVSalesEnquiryGridMoreDetails.GrainDirection = cmbGrainDirection.Text;
                    objVSalesEnquiryGridMoreDetails.RMType = cmbRMType.Text;
                    objVSalesEnquiryGridMoreDetails.QtyFromBlock = txtQtyFromBlock.Text;
                    //=====Part Envolope=====//
                    objVSalesEnquiryGridMoreDetails.PartEnvelope_L = Convert.ToDouble(txtPartEnvelope_L.Text);
                    objVSalesEnquiryGridMoreDetails.PartEnvelope_W = Convert.ToDouble(txtPartEnvelope_W.Text);
                    objVSalesEnquiryGridMoreDetails.PartEnvelope_T = Convert.ToDouble(txtPartEnvelope_T.Text);
                    //=====Part Envolope=====//

                    objVSalesEnquiryGridMoreDetails.MachiningAllOnRM_L = Convert.ToDouble(txtMachiningAllOnRM_L.Text);
                    objVSalesEnquiryGridMoreDetails.MachiningAllOnRM_W = Convert.ToDouble(txtMachiningAllOnRM_W.Text);
                    objVSalesEnquiryGridMoreDetails.MachiningAllOnRM_T = Convert.ToDouble(txtMachiningAllOnRM_T.Text);

                    objVSalesEnquiryGridMoreDetails.MinimumRequiredRM_L = Convert.ToDouble(txtMinimumRequiredRM_L.Text);
                    objVSalesEnquiryGridMoreDetails.MinimumRequiredRM_W = Convert.ToDouble(txtMinimumRequiredRM_W.Text);
                    objVSalesEnquiryGridMoreDetails.MinimumRequiredRM_T = Convert.ToDouble(txtMinimumRequiredRM_T.Text);

                    objVSalesEnquiryGridMoreDetails.NRC = Convert.ToDouble(txtNRC.Text);
                    objVSalesEnquiryGridMoreDetails.RMCost = Convert.ToDouble(txtRMPrice.Text);
                    objVSalesEnquiryGridMoreDetails.MachiningCost = Convert.ToDouble(txtMachiningCost.Text);
                    objVSalesEnquiryGridMoreDetails.SpecialProcessCost = Convert.ToDouble(txtSpecialProcessCost.Text);
                    //objVSalesEnquiryGridMoreDetails.FixtureCost = Convert.ToDouble(txtFixtureCost.Text);
                    objVSalesEnquiryGridMoreDetails.FininshingBenchCost = Convert.ToDouble(txtFinishingBenchCost.Text);
                    objVSalesEnquiryGridMoreDetails.InspectionCost = Convert.ToDouble(txtInspectionCost.Text);
                    objVSalesEnquiryGridMoreDetails.CMMCost = Convert.ToDouble(txtCMMCost.Text);
                    //objVSalesEnquiryGridMoreDetails.ToolingCost = Convert.ToDouble(txtToolingCost.Text);
                    objVSalesEnquiryGridMoreDetails.AdditionalCost = Convert.ToDouble(txtAdditionalCost.Text);
                    objVSalesEnquiryGridMoreDetails.TransportCost = Convert.ToDouble(txtTransportCost.Text);
                    objVSalesEnquiryGridMoreDetails.DeburrCost = Convert.ToDouble(txtDeburrCost.Text);
                    objVSalesEnquiryGridMoreDetails.PL_DrawingNotes = txtPLDrawingNotes.Text;
                    objVSalesEnquiryGridMoreDetails.SpecialProcessDetails = txtSpecialProcessDetails.Text;
                    objVSalesEnquiryGridMoreDetails.StandardRef = txtStandardRef.Text;
                    objVSalesEnquiryGridMoreDetails.AddnlEquipmentRequirement = txtAddnlEquipmentRequirement.Text;

                    objVSalesEnquiryGridMoreDetails.Weight = Convert.ToDouble(txtWeight.Text);


                    objVSalesEnquiryGridMoreDetails.IsAdvance = Convert.ToBoolean(rdbAdvance.Checked);
                    objVSalesEnquiryGridMoreDetails.IsWithDuty = Convert.ToBoolean(rdbWithDuty.Checked);
                    objVSalesEnquiryGridMoreDetails.IsLocal = Convert.ToBoolean(rdbLocal.Checked);
                    objVSalesEnquiryGridMoreDetails.FinanceCost = Convert.ToDouble(txtFinanceCost.Text);
                    objVSalesEnquiryGridMoreDetails.RMHoldingPeriod = Convert.ToDouble(txtRMHoldingPeriod.Text);
                    objVSalesEnquiryGridMoreDetails.TotalfinanceCost = Convert.ToDouble(txtTotalfinanceCost.Text);
                    objVSalesEnquiryGridMoreDetails.IndicativeCost = Convert.ToDouble(txtIndicativeCost.Text);
                    objVSalesEnquiryGridMoreDetails.RMBlockCost = Convert.ToDouble(txtRMBlockCost.Text);
                    objVSalesEnquiryGridMoreDetails.RMPieceCost = Convert.ToDouble(txtRMPieceCost.Text);
                    objVSalesEnquiryGridMoreDetails.RMPrice = Convert.ToDouble(txtRMPrice.Text);


                    objVSalesEnquiryGridMoreDetails.IsSeperateNRC = Convert.ToBoolean(rdbSeperateNRC.Checked);
                    objVSalesEnquiryGridMoreDetails.IsAmortisedNRC = Convert.ToBoolean(rdbAmortisedNRC.Checked);
                    objVSalesEnquiryGridMoreDetails.NRCRMCost = Convert.ToDouble(txtNRCRMCost.Text);
                    objVSalesEnquiryGridMoreDetails.NRCFixtureDesignCost = Convert.ToDouble(txtNRCFixtureDesignCost.Text);
                    objVSalesEnquiryGridMoreDetails.NRCCMMCost = Convert.ToDouble(txtNRCCMMCost.Text);
                    objVSalesEnquiryGridMoreDetails.NRCFixtureMachinCost = Convert.ToDouble(txtNRCFixtureMachinCost.Text);
                    objVSalesEnquiryGridMoreDetails.NRCProgingCost = Convert.ToDouble(txtNRCProgingCost.Text);
                    objVSalesEnquiryGridMoreDetails.NRCGuages = Convert.ToDouble(txtNRCGuages.Text);
                    objVSalesEnquiryGridMoreDetails.AmortisationYears = Convert.ToDouble(txtAmortisationYears.Text);
                    objVSalesEnquiryGridMoreDetails.NRCSpecialTools = Convert.ToDouble(txtNRCSpecialTools.Text);

                    objVSalesEnquiryGridMoreDetails.RMCurrencyId = Convert.ToInt32(cmbCurrency.SelectedValue);
                    objVSalesEnquiryGridMoreDetails.RMCurrencyExchangeVal =txtCurrencyExchange.Text.Trim()==""?0:Convert.ToInt32(txtCurrencyExchange.Text);
                    
                   



                    if (rdbSeperateNRC.Checked == true)
                    {
                        objVSalesEnquiryGridMoreDetails.SeperateNRC = true;
                    }
                    else
                    {
                        objVSalesEnquiryGridMoreDetails.SeperateNRC = false;
                    }

                    if (chkPLExistence.Checked == true)
                    {
                        objVSalesEnquiryGridMoreDetails.PLExistence = true;
                    }
                    else
                    {
                        objVSalesEnquiryGridMoreDetails.PLExistence = false;
                    }


                    if (rdbCMMApplicable.Checked == true)
                        objVSalesEnquiryGridMoreDetails.CMMApplicableOrNot = true;
                    else if (rdbCMMNotApplicable.Checked == true)
                        objVSalesEnquiryGridMoreDetails.CMMApplicableOrNot = false;

                    
                    //Piece Price Calculation : Below code is to determine whether Block Cost without nesting or Final RM Price with nesting should be considered for Piece Price Calculation in frmSalesEnquiry
                    if (rdbConsiderBlockCost.Checked == true)
                    {
                        objVSalesEnquiryGridMoreDetails.ConsiderBlockCost = true;
                    }
                    else if(rdbConsiderFinalRMPrice.Checked==true)
                    {
                        objVSalesEnquiryGridMoreDetails.ConsiderBlockCost = false;
                    } //End of //Piece Price Calculation :

                    objVSalesEnquiryGridMoreDetails.CMMRate = Convert.ToDouble(txtCMMRate.Text);
                    objVSalesEnquiryGridMoreDetails.CMMTime = Convert.ToDouble(txtCMMProgTime.Text);
                    objVSalesEnquiryGridMoreDetails.CMMPartSetUpTime = Convert.ToDouble(txtCMMPartSetUpTime.Text);
                    objVSalesEnquiryGridMoreDetails.CMMInspectionTime = Convert.ToDouble(txtCMMInspectionTime.Text);

                    objVSalesEnquiryGridMoreDetails.FixtureCostPerKG = txtFixtureCostPerKG.Text.Trim() == "" ? 0 : Convert.ToDouble(txtFixtureCostPerKG.Text);
                    objVSalesEnquiryGridMoreDetails.NoOfFixtures = txtNoOfFixtures.Text.Trim() == "" ? 0 : Convert.ToDouble(txtNoOfFixtures.Text);
                    objVSalesEnquiryGridMoreDetails.FixtureCostPerHr = txtFixtureCostPerHr.Text.Trim() == "" ? 0 : Convert.ToDouble(txtFixtureCostPerHr.Text);
                    objVSalesEnquiryGridMoreDetails.NoOfFixtureHrs = txtNoOfFixtureHrs.Text.Trim() == "" ? 0 : Convert.ToDouble(txtNoOfFixtureHrs.Text);
                    objVSalesEnquiryGridMoreDetails.MachiningNDesigningCostPerHr = txtMachiningNDesigningCostPerHr.Text.Trim() == "" ? 0 : Convert.ToDouble(txtMachiningNDesigningCostPerHr.Text);
                    objVSalesEnquiryGridMoreDetails.NoOfMachiningNDesigningHrs = txtNoOfMachiningNDesigningHrs.Text.Trim() == "" ? 0 : Convert.ToDouble(txtNoOfMachiningNDesigningHrs.Text);
                    objVSalesEnquiryGridMoreDetails.CAMProgCostPerHr = txtCAMProgCostPerHr.Text.Trim() == "" ? 0 : Convert.ToDouble(txtCAMProgCostPerHr.Text);
                    objVSalesEnquiryGridMoreDetails.NoOfCAMProgHrs = txtNoOfCAMProgHrs.Text.Trim() == "" ? 0 : Convert.ToDouble(txtNoOfCAMProgHrs.Text);
                    objVSalesEnquiryGridMoreDetails.CAMDevpCostPerHr = txtCAMDevpCostPerHr.Text.Trim() == "" ? 0 : Convert.ToDouble(txtCAMDevpCostPerHr.Text);
                    objVSalesEnquiryGridMoreDetails.NoOfCAMDevpHrs = txtNoOfCAMDevpHrs.Text.Trim() == "" ? 0 : Convert.ToDouble(txtNoOfCAMDevpHrs.Text);
                    objVSalesEnquiryGridMoreDetails.VisualInspectionCostPerHr = txtVisualInspectionCostPerHr.Text.Trim() == "" ? 0 : Convert.ToDouble(txtVisualInspectionCostPerHr.Text);
                    objVSalesEnquiryGridMoreDetails.NoOfVisualIspectionHrs = txtNoOfVisualIspectionHrs.Text.Trim() == "" ? 0 : Convert.ToDouble(txtNoOfVisualIspectionHrs.Text);
                    objVSalesEnquiryGridMoreDetails.InspectionCostPerHr = txtInspectionCostPerHr.Text.Trim() == "" ? 0 : Convert.ToDouble(txtInspectionCostPerHr.Text);
                    objVSalesEnquiryGridMoreDetails.NoOfInspectionHrs = txtNoOfInspectionHrs.Text.Trim() == "" ? 0 : Convert.ToDouble(txtNoOfInspectionHrs.Text);
                    objVSalesEnquiryGridMoreDetails.PolishNDeburrCostPerHr = txtPolishNDeburrCostPerHr.Text.Trim() == "" ? 0 : Convert.ToDouble(txtPolishNDeburrCostPerHr.Text);
                    objVSalesEnquiryGridMoreDetails.NoOfPolishNDeburrHrs = txtNoOfPolishNDeburrHrs.Text.Trim() == "" ? 0 : Convert.ToDouble(txtNoOfPolishNDeburrHrs.Text);
                    objVSalesEnquiryGridMoreDetails.AssemblyCostPerHr = txtAssemblyCostPerHr.Text.Trim() == "" ? 0 : Convert.ToDouble(txtAssemblyCostPerHr.Text);
                    objVSalesEnquiryGridMoreDetails.NoOfAssemblyHrs = NoOfAssemblyHrs.Text.Trim() == "" ? 0 : Convert.ToDouble(NoOfAssemblyHrs.Text);
                    objVSalesEnquiryGridMoreDetails.NoOfPepoleForAssy = txtNoOfPepoleForAssy.Text.Trim() == "" ? 0 : Convert.ToDouble(txtNoOfPepoleForAssy.Text);
                    objVSalesEnquiryGridMoreDetails.AssemblyCost = txtAssemblyCost.Text.Trim() == "" ? 0 : Convert.ToDouble(txtAssemblyCost.Text);
                    objVSalesEnquiryGridMoreDetails.FAIMachiningCost = txtFAIMachiningCost.Text.Trim() == "" ? 0 : Convert.ToDouble(txtFAIMachiningCost.Text);
                    objVSalesEnquiryGridMoreDetails.PackageCostPerBox = txtPackageCostPerBox.Text.Trim() == "" ? 0 : Convert.ToDouble(txtPackageCostPerBox.Text);
                    objVSalesEnquiryGridMoreDetails.NoOfPackageBoxes = txtNoOfPackageBoxes.Text.Trim() == "" ? 0 : Convert.ToDouble(txtNoOfPackageBoxes.Text);
                    objVSalesEnquiryGridMoreDetails.QtyPerPackageBox = txtQtyPerPackageBox.Text.Trim() == "" ? 0 : Convert.ToDouble(txtQtyPerPackageBox.Text);
                    objVSalesEnquiryGridMoreDetails.PackageCost = txtPackageCost.Text.Trim() == "" ? 0 : Convert.ToDouble(txtPackageCost.Text);
                    objVSalesEnquiryGridMoreDetails.RMBasicRate = txtRMBasicRate.Text.Trim() == "" ? 0 : Convert.ToDouble(txtRMBasicRate.Text);
                    objVSalesEnquiryGridMoreDetails.RMLogisticFactor = txtRMLogisticFactor.Text.Trim() == "" ? 0 : Convert.ToDouble(txtRMLogisticFactor.Text);
                    objVSalesEnquiryGridMoreDetails.RMInsurance = txtRMInsurance.Text.Trim() == "" ? 0 : Convert.ToDouble(txtRMInsurance.Text);
                    objVSalesEnquiryGridMoreDetails.RMBasicCustomDuty = txtRMCess.Text.Trim() == "" ? 0 : Convert.ToDouble(txtRMCess.Text);
                    objVSalesEnquiryGridMoreDetails.RMSGST = txtRMSGST.Text.Trim() == "" ? 0 : Convert.ToDouble(txtRMSGST.Text);
                    objVSalesEnquiryGridMoreDetails.RMCGST = txtRMCGST.Text.Trim() == "" ? 0 : Convert.ToDouble(txtRMCGST.Text);
                    objVSalesEnquiryGridMoreDetails.RMIGST = txtRMIGST.Text.Trim() == "" ? 0 : Convert.ToDouble(txtRMIGST.Text);
                    objVSalesEnquiryGridMoreDetails.RMCostWithDuty = General.Val(txtRMCostwithDuty.Text);
                    objVSalesEnquiryGridMoreDetails.FAIMcIteration = Convert.ToInt16(cmbFAIMachining.SelectedValue);
                    objVSalesEnquiryGridMoreDetails.FixtureRMWtAddnlPer = General.Val(txtFixtureRMWtAddnlPer.Text);
                    objVSalesEnquiryGridMoreDetails.FixtureRMwtThickness = cmbFixtrueRMWtThickness.Text;
                    objVSalesEnquiryGridMoreDetails.TransportNetWt = General.Val(txtTransportPartNetWt.Text);
                    objVSalesEnquiryGridMoreDetails.TransportDespQty = General.Val(txtTransportDespQty.Text);
                    objVSalesEnquiryGridMoreDetails.TransportRate = General.Val(txtTransportRate.Text);
                    objVSalesEnquiryGridMoreDetails.TransportTypeId = Convert.ToInt16(cmbTransportType.SelectedValue);
                    


                    if (objSalesEnquiryGridMoreDetails.UpdatePartMaster(objVSalesEnquiryGridMoreDetails) == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    }
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Not Updated. Please try again!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }

                    this.Close();

                }
            }

        }

        private bool IsValidData()
        {
            if (rdbAdvance.Checked == false & rdbWithDuty.Checked == false & rdbLocal.Checked == false & General.Chk_Rec_Exist("Select MfgOrLab from EnquirySales Where EnquiryId = " + Variabl.gSalesEnquiryId) == true)
            {
                MessageBox.Show(Form.ActiveForm, "Pleaes Select License Type!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            if (rdbSeperateNRC.Checked == false & rdbAmortisedNRC.Checked == false)
            {
                MessageBox.Show(Form.ActiveForm, "Pleaes Select Type of NRC!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
           
            return true;
        }

        private double funNRCCalculation()
        {
            double TotQty = 0;
            int AmortiseYrs = 0;
            if (txtAmortisationYears.Text.Length >= 1 & txtAmortisationYears.Text != "0")
                AmortiseYrs = Convert.ToInt16(txtAmortisationYears.Text);

            if (AmortiseYrs == 1)
                TotQty = General.Retrieve_Double("Select (FirstYearForecast) from EnquirySalesSub Where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " and AssemblyId = " + Variabl.gSalesEnquiryAssyId);
            else if (AmortiseYrs == 2)
                TotQty = General.Retrieve_Double("Select (FirstYearForecast+SecondYearForecast) from EnquirySalesSub Where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " and AssemblyId = " + Variabl.gSalesEnquiryAssyId);
            else if (AmortiseYrs == 3)
                TotQty = General.Retrieve_Double("Select (FirstYearForecast+SecondYearForecast+ThirdYearForecast) from EnquirySalesSub Where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " and AssemblyId = " + Variabl.gSalesEnquiryAssyId);
            //else
            //{
            //    txtNRC.Text = "0";
            //    return (0);
            //}

           // txtNRC.Text = (Convert.ToDouble(txtToolingCost.Text) + Convert.ToDouble(txtFixtureCost.Text) + Convert.ToDouble(txtAdditionalCost.Text)).ToString();

            //if (txtNRCRMCost.Text != "" && txtNRCRMCost.Text != " " && txtNRCFixtureDesignCost.Text != "" && txtNRCFixtureDesignCost.Text != " " && txtNRCSpecialTools.Text != "" && txtNRCSpecialTools.Text != " " && txtNRCCMMCost.Text != "" && txtNRCCMMCost.Text != " "
            //    && txtNRCFixtureMachinCost.Text != "" && txtNRCFixtureMachinCost.Text != " " && txtNRCProgingCost.Text != "" && txtNRCProgingCost.Text != " " && txtNRCGuages.Text != "" && txtNRCGuages.Text != " " && TotQty>0)
            //{
                if (rdbAmortisedNRC.Checked == true & TotQty>0)
                {
                    txtNRC.Text = ((Convert.ToDouble(txtNRCRMCost.Text) + Convert.ToDouble(txtNRCFixtureDesignCost.Text) + Convert.ToDouble(txtNRCSpecialTools.Text) + Convert.ToDouble(txtNRCCMMCost.Text)
                         + Convert.ToDouble(txtNRCProgingCost.Text) + Convert.ToDouble(txtNRCGuages.Text) + Convert.ToDouble(txtNRCTotCMMCost.Text) + Convert.ToDouble(txtFAIMachiningCost.Text)) / TotQty).ToString("0.00");
                    //txtNRC.Text = ((Convert.ToDouble(txtNRCRMCost.Text) + Convert.ToDouble(txtNRCFixtureDesignCost.Text) + Convert.ToDouble(txtNRCSpecialTools.Text) + Convert.ToDouble(txtNRCCMMCost.Text)
                    //    + Convert.ToDouble(txtNRCFixtureMachinCost.Text) + Convert.ToDouble(txtNRCProgingCost.Text) + Convert.ToDouble(txtNRCGuages.Text) + Convert.ToDouble(txtNRCTotCMMCost.Text) + Convert.ToDouble(txtFAIMachiningCost.Text)) / TotQty).ToString("0.00");
                    txtTotalNRC.Text = ((Convert.ToDouble(txtNRCRMCost.Text) + Convert.ToDouble(txtNRCFixtureDesignCost.Text) + Convert.ToDouble(txtNRCSpecialTools.Text) + Convert.ToDouble(txtNRCCMMCost.Text)
                         + Convert.ToDouble(txtNRCProgingCost.Text) + Convert.ToDouble(txtNRCGuages.Text) + Convert.ToDouble(txtNRCTotCMMCost.Text) + Convert.ToDouble(txtFAIMachiningCost.Text))).ToString("0.00");
                }
                else if (rdbSeperateNRC.Checked == true)
                {
                    //txtNRC.Text = ((Convert.ToDouble(txtNRCRMCost.Text) + Convert.ToDouble(txtNRCFixtureDesignCost.Text) + Convert.ToDouble(txtNRCSpecialTools.Text) + Convert.ToDouble(txtNRCCMMCost.Text)
                    //    + Convert.ToDouble(txtNRCFixtureMachinCost.Text) + Convert.ToDouble(txtNRCProgingCost.Text) + Convert.ToDouble(txtNRCGuages.Text) + Convert.ToDouble(txtNRCTotCMMCost.Text) + Convert.ToDouble(txtFAIMachiningCost.Text))).ToString("0.00");
                    txtNRC.Text = ((Convert.ToDouble(txtNRCRMCost.Text) + Convert.ToDouble(txtNRCFixtureDesignCost.Text) + Convert.ToDouble(txtNRCSpecialTools.Text) + Convert.ToDouble(txtNRCCMMCost.Text)
                         + Convert.ToDouble(txtNRCProgingCost.Text) + Convert.ToDouble(txtNRCGuages.Text) + Convert.ToDouble(txtNRCTotCMMCost.Text) + Convert.ToDouble(txtFAIMachiningCost.Text))).ToString("0.00");

                    txtTotalNRC.Text = ((Convert.ToDouble(txtNRCRMCost.Text) + Convert.ToDouble(txtNRCFixtureDesignCost.Text) + Convert.ToDouble(txtNRCSpecialTools.Text) + Convert.ToDouble(txtNRCCMMCost.Text)
                         + Convert.ToDouble(txtNRCProgingCost.Text) + Convert.ToDouble(txtNRCGuages.Text) + Convert.ToDouble(txtNRCTotCMMCost.Text) + Convert.ToDouble(txtFAIMachiningCost.Text))).ToString("0.00");
                }


               
            //}
            return (Convert.ToDouble(txtNRC.Text));
        }

        private void txtMachiningCost_TextChanged(object sender, EventArgs e)
        {
            funNRCCalculation();
        }

        private void txtFixtureCost_TextChanged(object sender, EventArgs e)
        {
            funNRCCalculation();
        }

        private void txtToolingCost_TextChanged(object sender, EventArgs e)
        {
            funNRCCalculation();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void txtNRCRMCost_TextChanged(object sender, EventArgs e)
        {
           
            funNRCCalculation();
        }

        private void txtNRCFixtureMachinCost_TextChanged(object sender, EventArgs e)
        {
            funNRCCalculation();
        }

        private void txtNRCFixtureDesignCost_TextChanged(object sender, EventArgs e)
        {
            funNRCCalculation();
        }

        private void txtNRCProgingCost_TextChanged(object sender, EventArgs e)
        {
            funNRCCalculation();
        }

        private void txtNRCSpecialTools_TextChanged(object sender, EventArgs e)
        {
            funNRCCalculation();
        }

        private void txtNRCGuages_TextChanged(object sender, EventArgs e)
        {
            funNRCCalculation();
        }

        private void txtNRCCMMCost_TextChanged(object sender, EventArgs e)
        {
            funNRCCalculation();
        }

        private void txtMachiningAllOnRM_L_TextChanged(object sender, EventArgs e)
        {
            if (txtMachiningAllOnRM_L.Text != "." && txtMachiningAllOnRM_L.Text.Length>=1  && txtPartEnvelope_L.Text != "." && txtPartEnvelope_L.Text.Length>=1 )
            {
                txtMinimumRequiredRM_L.Text = (((((Convert.ToDouble(txtPartEnvelope_L.Text))*Convert.ToDouble( txtNestingX.Text)))  +( ((Convert.ToDouble(txtMachiningAllOnRM_L.Text) * Convert.ToDouble(txtNestingX.Text)))))).ToString("0.000");
            }
            //return;
        }

        private void txtMachiningAllOnRM_W_TextChanged(object sender, EventArgs e)
        {
            if (txtMachiningAllOnRM_W.Text != "." && txtMachiningAllOnRM_W.Text.Length>=1 && txtPartEnvelope_W.Text != "." && txtPartEnvelope_W.Text.Length>=1)
            {
                txtMinimumRequiredRM_W.Text = (((((Convert.ToDouble(txtPartEnvelope_W.Text)) * Convert.ToDouble(txtNestingY.Text))) + (((Convert.ToDouble(txtMachiningAllOnRM_W.Text) * Convert.ToDouble(txtNestingY.Text))))) + Convert.ToDouble(txtMachiningAllOnRM_W.Text)).ToString("0.000");
            }
        }

        private void txtMachiningAllOnRM_T_TextChanged(object sender, EventArgs e)
        {
            if (txtMachiningAllOnRM_T.Text != "." && txtMachiningAllOnRM_T.Text.Length>=1 && txtPartEnvelope_T.Text != "." && txtPartEnvelope_T.Text.Length>=1)
            {
                txtMinimumRequiredRM_T.Text = ((Convert.ToDouble(txtPartEnvelope_T.Text)) + (Convert.ToDouble(txtMachiningAllOnRM_T.Text) * 2)).ToString("0.000");
            }
        }



        //private double funCalcMinReqRM() // to calc Minimum Required RM(txtPartEnvelope_L+txtMachiningAllOnRM_L,txtPartEnvelope_W+txtMachiningAllOnRM_W,txtPartEnvelope_T+txtMachiningAllOnRM_T)
        //{
        //    // txtNRC.Text = (Convert.ToDouble(txtToolingCost.Text) + Convert.ToDouble(txtFixtureCost.Text) + Convert.ToDouble(txtAdditionalCost.Text)).ToString();

        //    txtMinimumRequiredRM_L.Text = txtPartEnvelope_L.Text + txtMachiningAllOnRM_L.Text;
        //    txtMinimumRequiredRM_W.Text = txtPartEnvelope_W.Text  + txtMachiningAllOnRM_W.Text;
        //    txtMinimumRequiredRM_T.Text = txtPartEnvelope_T.Text + txtMachiningAllOnRM_T.Text;



        //    return (Convert.ToDouble(txtMinimumRequiredRM_L.Text));
        //    return (Convert.ToDouble(txtMinimumRequiredRM_W.Text));
        //    return (Convert.ToDouble(txtMinimumRequiredRM_T.Text));
        //}

        private void FunWeightCalc()
        {
            Double density;
            int PartShapeId;
            int RMId = 0;
            String DrawingUnit;
            string PartShape;
            double Weight = 0;

            RMId = General.Retrieve_Id("Select RawMaterialId from EnquiryItem where ItemId =" + Variabl.gSalesEnquiryItemId);
           // DataTable Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + Variabl.gItemId + "");
            lblRMUnit.Text = General.Retrieve_Name("Select MeasureUnit from Item where ItemId = " + RMId + "");
            density =General.Retrieve_Double("Select Density from Item where ItemId = " + RMId + "");
            DrawingUnit = General.Retrieve_Name("Select DrawingUnit from EnquiryItem where ItemId = " + Variabl.gGridRowItemId + "");
            PartShapeId = General.Retrieve_Id("Select  PartFormId from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " ");

            PartShape = General.Retrieve_Name("select PShape from PartShape where Id = " + PartShapeId + "");

            if (PartShape == "Cuboid" | PartShape == "Rectangle")
            {
                if(DrawingUnit == "mm")
                {
                    Weight = ((Convert.ToDouble(txtMinimumRequiredRM_L.Text) * Convert.ToDouble(txtMinimumRequiredRM_W.Text) * Convert.ToDouble(txtMinimumRequiredRM_T.Text)) / 1000000) * density;
                }
                else if(DrawingUnit == "Inch")
                {
                    Weight = (((Convert.ToDouble(txtMinimumRequiredRM_L.Text) * 25.4) * (Convert.ToDouble(txtMinimumRequiredRM_W.Text)*25.4) * (Convert.ToDouble(txtMinimumRequiredRM_T.Text)*25.4)) / 1000000) * density;
                }
              
            }

            if (PartShape == "Cylinder")
            {
                if (DrawingUnit == "mm")
                {
                    Weight = ((((3.142 * ((Convert.ToDouble(txtMinimumRequiredRM_W.Text)/2) * (Convert.ToDouble(txtMinimumRequiredRM_W.Text)/2)))* Convert.ToDouble(txtMinimumRequiredRM_L.Text))) / 1000000) * density;
                }
                else if (DrawingUnit == "Inch")
                {
                    //Weight = (((3.142 * (((Convert.ToDouble(txtMinimumRequiredRM_W.Text) / 25.4) / 2) * ((Convert.ToDouble(txtMinimumRequiredRM_W.Text) / 25.4) / 2))) * (Convert.ToDouble(txtMinimumRequiredRM_L.Text) / 25.4)) / 1000000) * density;
                    Weight = (((3.142 * (((Convert.ToDouble(txtMinimumRequiredRM_W.Text) * 25.4) / 2) * ((Convert.ToDouble(txtMinimumRequiredRM_W.Text) * 25.4) / 2))) * (Convert.ToDouble(txtMinimumRequiredRM_L.Text) * 25.4)) / 1000000) * density;
                }

            }

            if (PartShape == "Tube")
            {
                
                if (DrawingUnit == "mm")
                {
                    //Weight = ((((3.142 * ((Convert.ToDouble(txtMinimumRequiredRM_W.Text) / 2) * (Convert.ToDouble(txtMinimumRequiredRM_W.Text) / 2))) * Convert.ToDouble(txtMinimumRequiredRM_L.Text)) / 1000000) * density) - ((((3.142 * ((Convert.ToDouble(txtMinimumRequiredRM_T.Text) / 2) * (Convert.ToDouble(txtMinimumRequiredRM_T.Text) / 2))) * Convert.ToDouble(txtMinimumRequiredRM_L.Text)) / 1000000) * density);
                    Weight = (((3.142 / 4) * (((Convert.ToDouble(txtMinimumRequiredRM_W.Text)) * (Convert.ToDouble(txtMinimumRequiredRM_W.Text))) - ((Convert.ToDouble(txtMinimumRequiredRM_T.Text)) * (Convert.ToDouble(txtMinimumRequiredRM_T.Text)))) * ((Convert.ToDouble(txtMinimumRequiredRM_L.Text))) * density)) / 1000000;
                }
                else if (DrawingUnit == "Inch")
                {
                    double OD2=Math.Pow((Convert.ToDouble(txtMinimumRequiredRM_W.Text) * 25.4),2);
                    double ID2=Math.Pow((Convert.ToDouble(txtMinimumRequiredRM_T.Text) * 25.4),2);

                    //Weight = ((((3.142 * (((Convert.ToDouble(txtMinimumRequiredRM_W.Text) * 25.4) / 2) * ((Convert.ToDouble(txtMinimumRequiredRM_W.Text) * 25.4) / 2))) * (Convert.ToDouble(txtMinimumRequiredRM_L.Text) * 25.4)) / 1000000) * density) - ((((3.142 * (((Convert.ToDouble(txtMinimumRequiredRM_T.Text) * 25.4) / 2) * ((Convert.ToDouble(txtMinimumRequiredRM_T.Text) * 25.4) / 2))) * (Convert.ToDouble(txtMinimumRequiredRM_L.Text) * 25.4)) / 1000000) * density);
                    Weight = (((3.142 / 4) * (((Convert.ToDouble(txtMinimumRequiredRM_W.Text) * 25.4) * (Convert.ToDouble(txtMinimumRequiredRM_W.Text) * 25.4)) - ((Convert.ToDouble(txtMinimumRequiredRM_T.Text) * 25.4) * (Convert.ToDouble(txtMinimumRequiredRM_T.Text) * 25.4))) * (Convert.ToDouble(txtMinimumRequiredRM_L.Text) * 25.4) * density)) / 1000000;
                    //Weight = ((3.142 / 4) * (OD2 - ID2) * (Convert.ToDouble(txtMinimumRequiredRM_L.Text) * 25.4) * density) / 1000000;
                    
                }

            }


            txtWeight.Text = Weight.ToString("0.00");
            //lblWeight.Text = "Wt: " + Weight.ToString("0.00") + " X ";
            //return(Convert.ToDouble(txtWeight.Text));
        }

        private void txtMinimumRequiredRM_L_TextChanged(object sender, EventArgs e)
        {
            if (txtMinimumRequiredRM_L.Text != "." && txtMinimumRequiredRM_L.Text.Length>=1)
            {
                FunWeightCalc();
                txtRMSizeToBeProcured_L.Text = txtMinimumRequiredRM_L.Text;
            }
        }

        private void txtMinimumRequiredRM_W_TextChanged(object sender, EventArgs e)
        {
            if (txtMinimumRequiredRM_W.Text != "." && txtMinimumRequiredRM_W.Text.Length>=1)
            {
                FunWeightCalc();
                txtRMSizeToBeProcured_W.Text = txtMinimumRequiredRM_W.Text;
            }
        }

        private void txtMinimumRequiredRM_T_TextChanged(object sender, EventArgs e)
        {
            if (txtMinimumRequiredRM_T.Text != "." && txtMinimumRequiredRM_T.Text.Length>=1)
            {
                FunWeightCalc();
                txtRMSizeToBeProcured_T.Text = txtMinimumRequiredRM_T.Text;
            }
        }

        private void txtNestingX_TextChanged(object sender, EventArgs e)
        {
            if (txtNestingX.Text != "." & txtNestingX.Text.Length>=1)
            {
                txtMachiningAllOnRM_L_TextChanged(sender, e);
                txtQtyFromBlock.Text = (Convert.ToDouble(txtNestingX.Text) * Convert.ToDouble(txtNestingY.Text)).ToString("0.00");
                FunCalcIndicativeRMCost();
                FunCalcRMPrice();
            }
        }

        private void txtNestingY_TextChanged(object sender, EventArgs e)
        {
            if (txtNestingY.Text != "." & txtNestingY.Text.Length>=1)
            {
                txtMachiningAllOnRM_W_TextChanged(sender, e);
                txtQtyFromBlock.Text = (Convert.ToDouble(txtNestingX.Text) * Convert.ToDouble(txtNestingY.Text)).ToString("0.00");
                FunCalcIndicativeRMCost();
                FunCalcRMPrice();
            }
        }

        private void txtPLDrawingNotes_TextChanged(object sender, EventArgs e)
        {

        }

        

        

        

        private void lblWidth_Click(object sender, EventArgs e)
        {
            frmSalesEnquiryGridDetails RefSalesEnquiryGridDetails = new frmSalesEnquiryGridDetails();
           // RefSalesEnquiryGridDetails.lblWidth.
        }

        //===== Shweta======//
        private void PartEnvolope()
        {
            frmSalesEnquiryGridDetails RefSalesEnquiryGridDetails = new frmSalesEnquiryGridDetails();
          
            int PartTypeId;
            int PartShapeId;

            PartTypeId = General.Retrieve_Id("Select  PartType from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " ");

            PartShapeId = General.Retrieve_Id("Select  PartFormId from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " ");

          
            //if ((PartTypeId == General.Retrieve_Id("Select Id from PartType where PartType = 'Machined' ")) && PartShapeId == General.Retrieve_Id("Select Id from PartShape where PShape = 'Cuboid' "))
            if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId)=="Cuboid")
            {
                lblLength.Text = "Length";
                lblWidth.Text = "Width";
                lblThickness.Text = "Thickness";
                //txtPartEnvelope_T.Enabled = true;

                lblMachiningAllowanceOnRM_L.Text = "Length";
                lblMachiningAllowanceOnRM_W.Text = "Width";
                lblMachiningAllowanceOnRM_T.Text = "Thickness";
                txtMachiningAllOnRM_T.Enabled = true;

                lblMinRequiredRM_L.Text = "Length";
                lblMinRequiredRM_W.Text = "Width";
                lblMinRequiredRM_T.Text = "Thickness";
                txtMinimumRequiredRM_T.Enabled = true;

                lblRMSizeToBeProcured_L.Text = "Length";
                lblRMSizeToBeProcured_W.Text = "Width";
                lblRMSizeToBeProcured_T.Text = "Thickness";
                txtRMSizeToBeProcured_T.Enabled = true;


               
            }
            //else if ((PartTypeId == General.Retrieve_Id("Select Id from PartType where PartType = 'Machined' "))
            // && (PartShapeId == General.Retrieve_Id("Select Id from PartShape where PShape = 'Rectangle' ")))
            
            //{
            //    lblLength.Text = "Length";
            //    lblWidth.Text = "Width";
            //    lblThickness.Text = "Thickness";
            //    //txtPartEnvelope_T.Enabled = true;

            //    lblMachiningAllowanceOnRM_L.Text = "Length";
            //    lblMachiningAllowanceOnRM_W.Text = "Width";
            //    lblMachiningAllowanceOnRM_T.Text = "Thickness";
            //    txtMachiningAllOnRM_T.Enabled = true;

            //    lblMinRequiredRM_L.Text = "Length";
            //    lblMinRequiredRM_W.Text = "Width";
            //    lblMinRequiredRM_T.Text = "Thickness";
            //    txtMinimumRequiredRM_T.Enabled = true;

            //    lblRMSizeToBeProcured_L.Text = "Length";
            //    lblRMSizeToBeProcured_W.Text = "Width";
            //    lblRMSizeToBeProcured_T.Text = "Thickness";
            //    txtRMSizeToBeProcured_T.Enabled = true;
            //}
            //else if ((PartTypeId == General.Retrieve_Id("Select Id from PartType where PartType = 'Machined' "))
            //    && (PartShapeId == General.Retrieve_Id("Select Id from PartShape where PShape = 'Cylinder' ")))
            else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cylinder")
            {
                lblLength.Text = "Length";
                lblWidth.Text = "OD";
                txtPartEnvelope_T.Text = "0";
                txtPartEnvelope_T.Enabled = false;

                lblMachiningAllowanceOnRM_L.Text = "Length";
                lblMachiningAllowanceOnRM_W.Text = "OD";
                lblMachiningAllowanceOnRM_T.Text = "Thickness";
                txtMachiningAllOnRM_T.Enabled = false;

                lblMinRequiredRM_L.Text = "Length";
                lblMinRequiredRM_W.Text = "OD";
                lblMinRequiredRM_T.Text = "Thickness";
                txtMinimumRequiredRM_T.Enabled = false;

                lblRMSizeToBeProcured_L.Text = "Length";
                lblRMSizeToBeProcured_W.Text = "OD";
                lblRMSizeToBeProcured_T.Text = "Thickness";
                txtRMSizeToBeProcured_T.Enabled = false;
                

            }
            //else if ((PartTypeId == General.Retrieve_Id("Select Id from PartType where PartType = 'Machined' "))
            //    && (PartShapeId == General.Retrieve_Id("Select Id from PartShape where PShape = 'Tube' ")))
            else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Tube")
            {
                lblLength.Text = "Length";
                lblWidth.Text = "OD";
                lblThickness.Text = "ID";
                //txtPartEnvelope_T.Text = "0";
                //txtPartEnvelope_T.Enabled = false;

                lblMachiningAllowanceOnRM_L.Text = "Length";
                lblMachiningAllowanceOnRM_W.Text = "OD";
                lblMachiningAllowanceOnRM_T.Text = "ID";
                //txtMachiningAllOnRM_T.Enabled = false;

                lblMinRequiredRM_L.Text = "Length";
                lblMinRequiredRM_W.Text = "OD";
                lblMinRequiredRM_T.Text = "ID";
                //txtMinimumRequiredRM_T.Enabled = false;

                lblRMSizeToBeProcured_L.Text = "Length";
                lblRMSizeToBeProcured_W.Text = "OD";
                lblRMSizeToBeProcured_T.Text = "ID";
                //txtRMSizeToBeProcured_T.Enabled = false;
                
               
            }

            //else if (PartTypeId == General.Retrieve_Id("Select Id from PartType where PartType = 'Bought Out' "))
            //{
            //    txtPartEnvelope_L.Text = "0";
            //    txtPartEnvelope_W.Text = "0";
            //    txtPartEnvelope_T.Text = "0";

            //    txtMachiningAllOnRM_L.Text = "0";
            //    txtMachiningAllOnRM_W.Text = "0";
            //    txtMachiningAllOnRM_T.Text = "0";
            //    GroupBox2.Enabled = false;

            //    txtMinimumRequiredRM_L.Text = "0";
            //    txtMinimumRequiredRM_W.Text = "0";
            //    txtMinimumRequiredRM_T.Text = "0";
            //    GroupBox3.Enabled = false;

            //    txtRMSizeToBeProcured_L.Text = "0";
            //    txtRMSizeToBeProcured_W.Text = "0";
            //    txtRMSizeToBeProcured_T.Text = "0";
            //    GroupBox1.Enabled = false;


                
            //}

        }

        private void txtWeight_TextChanged(object sender, EventArgs e)
        {
            if (txtWeight.Text != "" && txtWeight.Text != " ")
            {
               // FunCalcFinanceCost();
                FunCalcIndicativeRMCost();
            }
        }

        private double FunCalcFinanceCost(string RMMasterOrRMBlock)
        {
           // Finance Cost = ( (weight * RMMaster Rate) + Logistic%) + Finance Cost%....Canceled
            // New Formula... Total Fin Cost = (Cost of RM+Logistics+Duty+gst) * (1.0134)^RM Holding Perioad in Yrs
            
            int RawMaterialId = General.Retrieve_Id("Select RawMaterialId from EnquiryItem where ItemId = "+ Variabl.gSalesEnquiryItemId +"");
            double RMMasterRate = 0;
            double LogisticPerc = 0;
            double LogisticValue = 0;
          //  double FinanceValue = 0;
            double BCDPerc = 0;
            double BCDValue = 0;
            double SGST = 0;
            double CGST = 0;
            double IGST = 0;
            double GSTPerc = 0;
            double GSTValue = 0;
            double RMHoldingPeriod = 0;
            double RateOfInt = 0;
            double AdvLicence = 0;
            double InsurancePerc = 0, InsuranceValue = 0;


            //DataTable table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + RawMaterialId + "");
            //if (table.Rows.Count != 0)
            //{
            //    //if (txtIndicativeCost.Text != txtRMBlockCost.Text)
            //    if (RMMasterOrRMBlock=="RMBlock")
            //        RMMasterRate = Convert.ToDouble(txtRMBlockCostinRs.Text);  //Consider RM Block Cost as RM Master Rate
            //    else
            //        RMMasterRate = Convert.ToDouble(table.Rows[0]["Rate"]);

            //    LogisticPerc = Convert.ToDouble(table.Rows[0]["LogisticFactor"]);
            //    BCDPerc = Convert.ToDouble(table.Rows[0]["BasicCustomsDuty"]);
            //    // CessPerc = Convert.ToDouble(table.Rows[0]["Cess"]);
            //    SGST = Convert.ToDouble(table.Rows[0]["SGST"]);
            //    CGST = Convert.ToDouble(table.Rows[0]["CGST"]);
            //    IGST = Convert.ToDouble(table.Rows[0]["IGST"]);
            //}

            RMMasterRate = Convert.ToDouble(txtRMBasicRate.Text);
            LogisticPerc = Convert.ToDouble(txtRMLogisticFactor.Text);
            InsurancePerc = Convert.ToDouble(txtRMInsurance.Text);
            BCDPerc = Convert.ToDouble(txtRMCess.Text);
            SGST = Convert.ToDouble(txtRMSGST.Text);
            CGST = Convert.ToDouble(txtRMCGST.Text);
            IGST = Convert.ToDouble(txtRMIGST.Text);


            if (txtRMHoldingPeriod.Text != "." & txtRMHoldingPeriod.Text.Length>=1)
                RMHoldingPeriod = Convert.ToDouble(txtRMHoldingPeriod.Text);

            AdvLicence = Convert.ToDouble(txtAdvanceLicence.Text);

            RateOfInt =Convert.ToDouble( txtFinanceCost.Text);
            GSTPerc = SGST + CGST + IGST;
            LogisticValue = ((RMMasterRate * LogisticPerc) / 100);
            InsuranceValue = ((RMMasterRate + LogisticValue) * InsurancePerc) / 100;
            BCDValue = ((RMMasterRate + LogisticValue + InsuranceValue) * BCDPerc) / 100;
            GSTValue = ((RMMasterRate + LogisticValue + InsuranceValue + BCDValue) * GSTPerc) / 100;

            txtRMCostwithDuty.Text = (RMMasterRate + LogisticValue + InsuranceValue + BCDValue + GSTValue).ToString("0.00");
            // Finance Cost = ( (weight * RMMaster Rate) + Logistic%) + Finance Cost%....Canceled
            // New Formula... Total Fin Cost = (Cost of RM+Logistics+Duty+gst) * (1.0134)^RM Holding Perioad in Yrs  //By Sachin
            //txtTotalfinanceCost.Text = ((RMMasterRate + LogisticValue + BCDValue + GSTValue) * Math.Pow(1.0134, RMHoldingPeriod)).ToString("0.00");
            if (RateOfInt > 0 & RMHoldingPeriod > 0)
                //return ((RMMasterRate + LogisticValue + BCDValue + GSTValue + AdvLicence) * (Math.Pow((1 + RateOfInt / 12), RMHoldingPeriod) - 1)) - (RMMasterRate + LogisticValue + BCDValue + GSTValue + AdvLicence);
                // Above formula changed by Abhay on 29/12/2018
                return (((RMMasterRate + LogisticValue + InsuranceValue + BCDValue + GSTValue) * ((RateOfInt / 12) * RMHoldingPeriod)) / 100);
            else
                return 0;

        }

        private void txtFinanceCost_TextChanged(object sender, EventArgs e)
        {
            if (txtFinanceCost.Text.Length >= 1 & txtFinanceCost.Text != "0" & txtRMHoldingPeriod.Text.Length >= 1 & txtRMHoldingPeriod.Text != "0")
            {
                txtTotalfinanceCost.Text = FunCalcFinanceCost("RMMaster").ToString("0.00");
                FunCalcIndicativeRMCost();
                FunCalcRMPrice();
            }
        }


       

        private double FunCalcIndicativeRMCost()
        {
            // Indicative RM Cost = If (Advance,( (weight * RMMaster Rate) + Logistic%) + finance Cost, 
            //else (weight * RMMaster Rate)+BCD%+Cess on BCD%+Logistic+Finance Cost+Finance Cot on GST

            int RawMaterialId = General.Retrieve_Id("Select RawMaterialId from EnquiryItem where ItemId = " + Variabl.gSalesEnquiryItemId + "");
            double RMMasterRate = 0; //=== It Contains  Unit Rate For Raw Material From Item Master
            double LogisticPerc = 0; //=== It is taken from Item Master
            double BCDPerc = 0; //=== It is Basic Custom Duty taken from Item Master
            double CessPerc = 0; //=== It is also taken from Item Master
            double BCDValue = 0;
            double CessValue = 0;
            double LogisticValue = 0;
            double SGST = 0;
            double CGST = 0;
            double IGST = 0;
            double GSTPerc = 0;
            double GSTValue = 0;
            double FinanceCost = 0;
            double AdvanceLicenseCost = 0;
            double InsurancePerc = 0, InsuranceValue = 0;
            



            //DataTable table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + RawMaterialId + "");
            //if (table.Rows.Count != 0)
            //{
            //    RMMasterRate = Convert.ToDouble(table.Rows[0]["Rate"]);
            //    LogisticPerc = Convert.ToDouble(table.Rows[0]["LogisticFactor"]);
            //    BCDPerc = Convert.ToDouble(table.Rows[0]["BasicCustomsDuty"]);
            //    CessPerc = Convert.ToDouble(table.Rows[0]["Cess"]);
            //    SGST = Convert.ToDouble(table.Rows[0]["SGST"]);
            //    CGST = Convert.ToDouble(table.Rows[0]["CGST"]);
            //    IGST = Convert.ToDouble(table.Rows[0]["IGST"]);
            //}


            RMMasterRate = Convert.ToDouble(txtRMBasicRate.Text);
            LogisticPerc = Convert.ToDouble(txtRMLogisticFactor.Text);
            InsurancePerc = Convert.ToDouble(txtRMInsurance.Text);
            BCDPerc = Convert.ToDouble(txtRMCess.Text);
            SGST = Convert.ToDouble(txtRMSGST.Text);
            CGST = Convert.ToDouble(txtRMCGST.Text);
            IGST = Convert.ToDouble(txtRMIGST.Text);



           

            double Weight = Convert.ToDouble(txtWeight.Text);
            FinanceCost =  Convert.ToDouble(txtTotalfinanceCost.Text);
            BCDValue = (((Weight * RMMasterRate) * BCDPerc) / 100);
            CessValue = (((Weight * RMMasterRate) + BCDValue) * CessPerc) / 100;
            LogisticValue = (((Weight * RMMasterRate) + BCDValue + CessValue) * LogisticPerc) / 100;
            GSTPerc = SGST + CGST + IGST;
            GSTValue = FinanceCost * (GSTPerc/100);
            AdvanceLicenseCost = Convert.ToDouble(txtAdvanceLicence.Text);


            //if (rdbAdvance.Checked == true)
            //{

                //txtIndicativeCost.Text = ((WeightRate + Log)+ Finance).ToString("0.00");
                //txtIndicativeCost.Text = ((WeightRate + Log)+ (Convert.ToDouble(txtTotalfinanceCost.Text))).ToString("0.00");
                //txtIndicativeCost.Text = ((Weight * RMMasterRate) + ((Weight * RMMasterRate * LogisticPerc) / 100) + FinanceCost + AdvanceLicenseCost).ToString("0.00");
                //txtIndicativeCost.Text = (Convert.ToDouble(txtRMCostwithDuty.Text) + Convert.ToDouble(txtTotalfinanceCost.Text)).ToString("0.00");
                txtIndicativeCost.Text = ((Convert.ToDouble(txtRMCostwithDuty.Text) + Convert.ToDouble(txtTotalfinanceCost.Text)) * General.Val(txtWeight.Text)).ToString("0.00");
            //}
            //else
            //{
            //    //txtIndicativeCost.Text = (LogisticValue + FinanceCost +  GSTValue).ToString("0.00");
            //    txtIndicativeCost.Text = ((Weight * RMMasterRate) + BCDValue + CessValue + LogisticValue + FinanceCost + GSTValue).ToString("0.00");
            //}

            if (txtQtyFromBlock.Text.Length >= 1 & txtQtyFromBlock.Text != "0")
                txtRMBlockCost.Text = (Convert.ToDouble(txtIndicativeCost.Text) / Convert.ToDouble(txtQtyFromBlock.Text)).ToString("0.00");
            else
                txtRMBlockCost.Text = txtIndicativeCost.Text;

            //if (Convert.ToInt16(cmbCurrency.SelectedValue) > 1)
            //    label99.Text = General.Retrieve_Name("Select Symbol from CurrencyType Where CurrencyId=" + cmbCurrency.SelectedValue);
            //else
            //    label99.Text = "`";

            return (Convert.ToDouble(txtIndicativeCost.Text));
        }

        private void txtTotalfinanceCost_TextChanged(object sender, EventArgs e)
        {
            if (txtTotalfinanceCost.Text != "" && txtTotalfinanceCost.Text != " ")
            {
                if (Convert.ToDouble(txtIndicativeCost.Text)==0)
                    FunCalcIndicativeRMCost();
                
           
                FunCalcRMPrice();
            }

        }

        private void txtCMMRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtCMMRate.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.') )
            {
                e.Handled = true;
            }
           //string  countChar = this.txtCMMRate.Text;
           // if (String.IsNullOrEmpty(this.txtCMMRate.Text))
           // {
           //     e.Handled = (char.IsLetter(e.KeyChar));
           // }
           // else if (countChar.Length == 1 || countChar.Length == 2)
           // {
           //     e.Handled = e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == (char)8;
           // }
           // e.Handled = false;
        }

        private void txtCMMTime_KeyPress(object sender, KeyPressEventArgs e)
        {
            
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtCMMPartSetUpTime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtCMMPartSetUpTime.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtCMMInspectionTime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtCMMInspectionTime.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private double FunCalcTotalCMMCost()
        {
           if (rdbCMMApplicable.Checked == true)
           {
               //double Batch = General.Retrieve_Id("Select BatchSize from EnquirySalesSub Where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId);
               double ProgTime = Convert.ToDouble(txtCMMProgTime.Text);
               double YearlyQty = General.Retrieve_Id("Select BatchSize from EnquirySalesSub Where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " and AssemblyId = " + Variabl.gSalesEnquiryAssyId);
               double PartSetupTime= Convert.ToDouble(txtCMMPartSetUpTime.Text);
               double InsTime = Convert.ToDouble(txtCMMInspectionTime.Text);
               double CMMRate = Convert.ToDouble(txtCMMRate.Text);
               //if (YearlyQty > 0)
               //{
                   //txtCMMCost.Text = (((Convert.ToDouble(txtCMMPartSetUpTime.Text) / Batch) + Convert.ToDouble(txtCMMInspectionTime.Text))*(Convert.ToDouble(txtCMMRate.Text)/60)).ToString("0.00");
                   //((Prog Time/YrlyQty)+ (PartSetupTime+CMMInsTime))*(CMM Rate/60)  //Given by sachin, authorised by Madhav on phone Dt: 18/09/2018
                   //txtCMMCost.Text = (((ProgTime / YearlyQty) + (PartSetupTime + InsTime)) * CMMRate).ToString("0.00");
                   txtCMMCost.Text = (((PartSetupTime/60) + (InsTime/60)) * CMMRate).ToString("0.00");
               //}
               
           
           }
           else
           {
               txtCMMCost.Text = "0";
           }



           return (Convert.ToDouble(txtCMMCost.Text));
        }

        private void txtCMMPartSetUpTime_TextChanged(object sender, EventArgs e)
        {
            if (txtCMMPartSetUpTime.Text != "" && txtCMMPartSetUpTime.Text != ".")
            {
                FunCalcTotalCMMCost();
            }
        }

        private void txtCMMInspectionTime_TextChanged(object sender, EventArgs e)
        {
            if (txtCMMInspectionTime.Text != "" && txtCMMInspectionTime.Text != ".")
            {
                FunCalcTotalCMMCost();
            }
        }

        private void rdbCMMNotApplicable_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbCMMNotApplicable.Checked == true)
            {
                txtCMMRate.Enabled = false;
                txtCMMProgTime.Enabled = false;
                txtCMMPartSetUpTime.Enabled = false;
                txtCMMInspectionTime.Enabled = false;
            }
        }

        private void rdbCMMApplicable_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbCMMApplicable.Checked == true)
            {
                txtCMMRate.Enabled = true;
                txtCMMProgTime.Enabled = true;
                txtCMMPartSetUpTime.Enabled = true;
                txtCMMInspectionTime.Enabled = true;
            }
        }

        private void txtAmortisationYears_TextChanged(object sender, EventArgs e)
        {
            if (txtAmortisationYears.Text != "" && txtAmortisationYears.Text != ".")
            {
                funNRCCalculation();
            }
        }

        private void FunCalcNRCTotalCMMCost()
        {
            txtNRCTotCMMCost.Text = (Convert.ToDouble(txtCMMProgTime.Text) * (Convert.ToDouble(txtCMMRate.Text)/60)).ToString("0.00");
        }

        private void txtCMMProgTime_TextChanged(object sender, EventArgs e)
        {
            if (txtCMMProgTime.Text != "" && txtCMMProgTime.Text != ".")
            {
                FunCalcNRCTotalCMMCost();
            }
        }

        private void txtCMMRate_TextChanged(object sender, EventArgs e)
        {
            if (txtCMMRate.Text != "" && txtCMMRate.Text != ".")
            {
                FunCalcNRCTotalCMMCost();
            }
        }

        private void txtNRCTotCMMCost_TextChanged(object sender, EventArgs e)
        {
            if (txtNRCTotCMMCost.Text != "" && txtNRCTotCMMCost.Text != ".")
            {
                funNRCCalculation();
            }
        }

        private void txtNRCTotCMMCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNRCTotCMMCost.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        //RM Piece Cost = RM Block Cost/Qty from Block
        private void FunCalcRMPieceCost()
        {
            if(Convert.ToDouble(txtQtyFromBlock.Text) > 0)
            {
                txtRMPieceCost.Text = (Convert.ToDouble(txtRMBlockCostinRs.Text) + Convert.ToDouble(txtFinanceCostOnRMBlockCost.Text) / Convert.ToDouble(txtQtyFromBlock.Text)).ToString("0.00");
            }
            else
            {
                txtRMPieceCost.Text = "0";
            }

        }

        private void txtQtyFromBlock_TextChanged(object sender, EventArgs e)
        {
            if (txtQtyFromBlock.Text != "" && txtQtyFromBlock.Text != ".")
            {
                FunCalcIndicativeRMCost();
                FunCalcRMPieceCost();
            }
        }

        private void txtRMBlockCost_TextChanged(object sender, EventArgs e)
        {
            
            if (txtRMBlockCost.Text != "0" & txtRMBlockCost.Text.Trim() != "")
            {
                if(txtCurrencyExchange.Text=="" | txtCurrencyExchange.Text=="0")
                    txtRMBlockCostinRs.Text = Convert.ToDouble(txtRMBlockCost.Text) .ToString();
                else
                    txtRMBlockCostinRs.Text = (Convert.ToDouble(txtRMBlockCost.Text) * Convert.ToDouble(txtCurrencyExchange.Text)).ToString();
                if (txtIndicativeCost.Text != txtRMBlockCost.Text)
                    txtFinanceCostOnRMBlockCost.Text = FunCalcFinanceCost("RMBlock").ToString("0.00");
                else
                    txtFinanceCostOnRMBlockCost.Text = "0";

                FunCalcRMPieceCost();
                FunCalcRMPrice();
            }
        }

        private void txtRMHoldingPeriod_TextChanged(object sender, EventArgs e)
        {
            if (txtRMHoldingPeriod.Text != "" && txtRMHoldingPeriod.Text != ".")
            {
                txtTotalfinanceCost.Text = FunCalcFinanceCost("RMMaster").ToString("0.00");
                FunCalcIndicativeRMCost();
                FunCalcRMPrice();
            }
        }

        //Final RM Price = RM PiecePrice + (TotalFinanceCost/YearlyQty)
        private void FunCalcRMPrice()
        {
            //double RMPiecePrice = Convert.ToDouble(txtRMPieceCost.Text);
            //double TotalFinanceCost = Convert.ToDouble(txtTotalfinanceCost.Text);
            //if (YearlyQty > 0)
            //{
            //    txtRMPrice.Text = (RMPiecePrice + (TotalFinanceCost/YearlyQty)).ToString("0.00");
            //}
            //else
            //{
            //    txtRMPrice.Text = "0";
            //}

            // 29/12/2018 After a disucssion with Abhay Finalised following calculation. Commeted above code and implemented following.

            if (Convert.ToInt16(cmbCurrency.SelectedValue) > 1 & General.Val(txtCurrencyExchange.Text)>0)
                txtRMPrice.Text=(Convert.ToDouble(txtRMBlockCost.Text) * Convert.ToDouble(txtCurrencyExchange.Text)).ToString("0.00");
            else
                txtRMPrice.Text=Convert.ToDouble(txtRMBlockCost.Text).ToString("0.00");
        }

        private void txtRMPieceCost_TextChanged(object sender, EventArgs e)
        {
            if (txtRMPieceCost.Text != "" && txtRMPieceCost.Text != ".")
            {
                FunCalcRMPrice();
            }
        }

        private void txtFinanceCost_Leave(object sender, EventArgs e)
        {
            txtFinanceCost.Text = AddZeroInFirstPlace(txtFinanceCost.Text);
        }

        private void txtFinanceCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtFinanceCost.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private string AddZeroInFirstPlace(string Val)
        {
            if (Val.ToString().Trim() == "")
            {
                return "0";
            }
            else if (Val[0].ToString() == ".")
            {
                Val = "0" + Val;
                return Val;
            }
            
            return Val;
        }

        private void txtMachiningAllOnRM_L_MouseLeave(object sender, EventArgs e)
        {
            txtMachiningAllOnRM_L.Text = AddZeroInFirstPlace(txtMachiningAllOnRM_L.Text);
        }

        private void txtMachiningAllOnRM_W_MouseLeave(object sender, EventArgs e)
        {
            txtMachiningAllOnRM_W.Text = AddZeroInFirstPlace(txtMachiningAllOnRM_W.Text);
        }

        private void txtMachiningAllOnRM_T_MouseLeave(object sender, EventArgs e)
        {
            txtMachiningAllOnRM_T.Text = AddZeroInFirstPlace(txtMachiningAllOnRM_T.Text);
        }

        private void txtRMSizeToBeProcured_L_MouseLeave(object sender, EventArgs e)
        {
            txtRMSizeToBeProcured_L.Text = AddZeroInFirstPlace(txtRMSizeToBeProcured_L.Text);
        }

        private void txtMachiningAllOnRM_L_Leave(object sender, EventArgs e)
        {
            txtMachiningAllOnRM_L.Text = AddZeroInFirstPlace(txtMachiningAllOnRM_L.Text);
        }

        private void txtMachiningAllOnRM_W_Leave(object sender, EventArgs e)
        {
            txtMachiningAllOnRM_W.Text = AddZeroInFirstPlace(txtMachiningAllOnRM_W.Text);
        }

        private void txtMachiningAllOnRM_T_Leave(object sender, EventArgs e)
        {
            txtMachiningAllOnRM_T.Text = AddZeroInFirstPlace(txtMachiningAllOnRM_T.Text);
        }

        private void txtRMSizeToBeProcured_L_Leave(object sender, EventArgs e)
        {
            
            txtRMSizeToBeProcured_L.Text = AddZeroInFirstPlace(txtRMSizeToBeProcured_L.Text);
            if (txtRMSizeToBeProcured_L.Text != "." & txtRMSizeToBeProcured_L.Text.Length >= 1)
                if (Convert.ToDouble(txtRMSizeToBeProcured_L.Text) < Convert.ToDouble(txtMinimumRequiredRM_L.Text))
                {
                    MessageBox.Show("Value can not be less than minimum required value!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                    txtRMSizeToBeProcured_L.Text = txtMinimumRequiredRM_L.Text;
                    return;
                }
        }

        private void txtRMSizeToBeProcured_W_Leave(object sender, EventArgs e)
        {
            txtRMSizeToBeProcured_W.Text = AddZeroInFirstPlace(txtRMSizeToBeProcured_W.Text);
            if (txtRMSizeToBeProcured_W.Text != "." & txtRMSizeToBeProcured_W.Text.Length >= 1)
                if (Convert.ToDouble(txtRMSizeToBeProcured_W.Text) < Convert.ToDouble(txtMinimumRequiredRM_W.Text))
                {
                    MessageBox.Show("Value can not be less than minimum required value!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                    txtRMSizeToBeProcured_W.Text = txtMinimumRequiredRM_W.Text;
                    return;
                }
        }

        private void txtRMSizeToBeProcured_T_Leave(object sender, EventArgs e)
        {
            txtRMSizeToBeProcured_T.Text = AddZeroInFirstPlace(txtRMSizeToBeProcured_T.Text);
            if (txtRMSizeToBeProcured_T.Text != "." & txtRMSizeToBeProcured_T.Text.Length >= 1)
                if (Convert.ToDouble(txtRMSizeToBeProcured_T.Text) < Convert.ToDouble(txtMinimumRequiredRM_T.Text))
                {
                    MessageBox.Show("Value can not be less than minimum required value!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                    txtRMSizeToBeProcured_T.Text = txtMinimumRequiredRM_T.Text;
                    return;
                }
        }

        private void txtRMBlockCost_Leave(object sender, EventArgs e)
        {
            txtRMBlockCost.Text = AddZeroInFirstPlace(txtRMBlockCost.Text);
        }

        private void txtRMHoldingPeriod_Leave(object sender, EventArgs e)
        {
            txtRMHoldingPeriod.Text = AddZeroInFirstPlace(txtRMHoldingPeriod.Text);
        }

        private void txtRMPieceCost_Leave(object sender, EventArgs e)
        {
            txtRMPieceCost.Text = AddZeroInFirstPlace(txtRMPieceCost.Text);
        }

        private void txtTransportCost_Leave(object sender, EventArgs e)
        {
            txtTransportCost.Text = AddZeroInFirstPlace(txtTransportCost.Text);
        }

        private void txtSpecialProcessCost_Leave(object sender, EventArgs e)
        {
            txtSpecialProcessCost.Text = AddZeroInFirstPlace(txtSpecialProcessCost.Text);
        }

        private void txtFinishingBenchCost_Leave(object sender, EventArgs e)
        {
            txtFinishingBenchCost.Text = AddZeroInFirstPlace(txtFinishingBenchCost.Text);
        }

        private void txtInspectionCost_Leave(object sender, EventArgs e)
        {
            txtInspectionCost.Text = AddZeroInFirstPlace(txtInspectionCost.Text);
        }

        private void txtDeburrCost_Leave(object sender, EventArgs e)
        {
            txtDeburrCost.Text = AddZeroInFirstPlace(txtDeburrCost.Text);
        }

        private void txtAdditionalCost_Leave(object sender, EventArgs e)
        {
            txtAdditionalCost.Text = AddZeroInFirstPlace(txtAdditionalCost.Text);
        }

        private void txtNRCRMCost_Leave(object sender, EventArgs e)
        {
            txtNRCRMCost.Text = AddZeroInFirstPlace(txtNRCRMCost.Text);
        }

        private void txtNRCFixtureMachinCost_Leave(object sender, EventArgs e)
        {
            txtNRCFixtureMachinCost.Text = AddZeroInFirstPlace(txtNRCFixtureMachinCost.Text);
        }

        private void txtNRCFixtureDesignCost_Leave(object sender, EventArgs e)
        {
            txtNRCFixtureDesignCost.Text = AddZeroInFirstPlace(txtNRCFixtureDesignCost.Text);
        }

        private void txtNRCProgingCost_Leave(object sender, EventArgs e)
        {
            txtNRCProgingCost.Text = AddZeroInFirstPlace(txtNRCProgingCost.Text);
        }

        private void txtNRCSpecialTools_Leave(object sender, EventArgs e)
        {
            txtNRCSpecialTools.Text = AddZeroInFirstPlace(txtNRCSpecialTools.Text);
        }

        private void txtNRCGuages_Leave(object sender, EventArgs e)
        {
            txtNRCGuages.Text = AddZeroInFirstPlace(txtNRCGuages.Text);
        }

        private void txtNRCCMMCost_Leave(object sender, EventArgs e)
        {
            txtNRCCMMCost.Text = AddZeroInFirstPlace(txtNRCCMMCost.Text);
        }

        private void txtNRCTotCMMCost_Leave(object sender, EventArgs e)
        {
            txtNRCTotCMMCost.Text = AddZeroInFirstPlace(txtNRCTotCMMCost.Text);
        }

        private void txtAmortisationYears_Leave(object sender, EventArgs e)
        {
            txtAmortisationYears.Text = AddZeroInFirstPlace(txtAmortisationYears.Text);
        }

        private void txtNRC_MouseLeave(object sender, EventArgs e)
        {
            txtNRC.Text = AddZeroInFirstPlace(txtNRC.Text);
        }

        private void txtCMMRate_Leave(object sender, EventArgs e)
        {
            txtCMMRate.Text = AddZeroInFirstPlace(txtCMMRate.Text);
        }

        private void txtCMMProgTime_Leave(object sender, EventArgs e)
        {
            txtCMMProgTime.Text = AddZeroInFirstPlace(txtCMMProgTime.Text);
        }

        private void txtCMMPartSetUpTime_Leave(object sender, EventArgs e)
        {
            txtCMMPartSetUpTime.Text = AddZeroInFirstPlace(txtCMMPartSetUpTime.Text);
        }

        private void txtCMMInspectionTime_Leave(object sender, EventArgs e)
        {
            txtCMMInspectionTime.Text = AddZeroInFirstPlace(txtCMMInspectionTime.Text);
        }

        private void txtCMMCost_Leave(object sender, EventArgs e)
        {
            txtCMMCost.Text = AddZeroInFirstPlace(txtCMMCost.Text);
        }

        private void txtNestingX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNestingX.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNestingX_Leave(object sender, EventArgs e)
        {
            txtNestingX.Text = AddZeroInFirstPlace(txtNestingX.Text);
        }

        private void txtNestingY_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNestingY.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNestingY_Leave(object sender, EventArgs e)
        {
            txtNestingY.Text = AddZeroInFirstPlace(txtNestingY.Text);
        }

        private void txtMachiningAllOnRM_L_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtMachiningAllOnRM_L.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (txtMachiningAllOnRM_L.Text.Contains(".")==true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtMachiningAllOnRM_W_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtMachiningAllOnRM_W.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtMachiningAllOnRM_T_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtMachiningAllOnRM_T.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtRMSizeToBeProcured_L_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtRMSizeToBeProcured_L.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtRMSizeToBeProcured_W_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtRMSizeToBeProcured_W.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtRMSizeToBeProcured_T_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtRMSizeToBeProcured_T.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtRMBlockCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtRMBlockCost.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtRMHoldingPeriod_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtRMHoldingPeriod.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtTransportCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtTransportCost.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtSpecialProcessCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtSpecialProcessCost.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtFinishingBenchCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtFinishingBenchCost.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtInspectionCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtInspectionCost.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtDeburrCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtDeburrCost.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtAdditionalCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtAdditionalCost.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNRCRMCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNRCRMCost.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNRCFixtureMachinCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNRCFixtureMachinCost.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNRCFixtureDesignCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNRCFixtureDesignCost.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNRCProgingCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNRCProgingCost.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNRCSpecialTools_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNRCSpecialTools.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNRCGuages_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNRCGuages.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNRCCMMCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNRCCMMCost.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtAmortisationYears_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtAmortisationYears.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNRC_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNRC.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void cmbCurrency_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbCurrency.SelectedValue) > 1)
            {
                //txtCurrencyExchange.Text = "0";
                grbCurrency.Visible = true;
                lblCurrencySymbol.Text = "1 " + General.Retrieve_Name("Select Symbol from CurrencyType Where CurrencyId=" + cmbCurrency.SelectedValue) + " = ";
                lblCurrency.Text = General.Retrieve_Name("Select Symbol from CurrencyType Where CurrencyId=" + cmbCurrency.SelectedValue);
                txtRMHoldingPeriod_TextChanged(sender, e);
                FunCalcIndicativeRMCost();
                FunCalcRMPrice();
                //label40.Text = "RM Block Cost in " + General.Retrieve_Name("Select Symbol from CurrencyType Where CurrencyId=" + cmbCurrency.SelectedValue);
            }
            else
            {
                grbCurrency.Visible = false;
                txtCurrencyExchange.Text = "0";
            }
        }

        private void txtRMBlockCost_Enter(object sender, EventArgs e)
        {
            if (cmbCurrency.Text != "INR" & Convert.ToInt32(cmbCurrency.SelectedValue)>0 & (txtCurrencyExchange.Text == "0" | txtCurrencyExchange.Text.Trim() == ""))
            {
                MessageBox.Show(Form.ActiveForm, "Pleaes enter currency exchange value!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtCurrencyExchange.Focus();
                return;
            }
            
        }

        private void rdbConsiderBlockCost_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void rdbConsiderFinalRMPrice_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void rdbConsiderBlockCost_MouseHover(object sender, EventArgs e)
        {
            //int VisibleTime = 1000;
            //ToolTip tt = new ToolTip();
            //tt.Show("Consider this for Piece Price Calculation", rdbConsiderBlockCost, 0, 0, VisibleTime);
        }

        private void rdbConsiderFinalRMPrice_MouseHover(object sender, EventArgs e)
        {
            //int VisibleTime = 1000;
            //ToolTip tt = new ToolTip();
            //tt.Show("Consider this for Piece Price Calculation", rdbConsiderFinalRMPrice, 0, 0, VisibleTime);
        }


        double FixtureWeight = 0;
        private void txtFixtureCostPerKG_TextChanged_1(object sender, EventArgs e)
        {
            if (txtFixtureCostPerKG.Text != "0" & txtFixtureCostPerKG.Text.Trim() != "")
            {
                FunCalcFuxtureWeight();
                //lblWeight.Text = "Wt: " + FixtureWeight.ToString("0.00") + " X ";
                FunCalcFixtureCost();
            }
        }

        private void txtNoOfFixtures_TextChanged(object sender, EventArgs e)
        {
            if (txtNoOfFixtures.Text != "0" & txtNoOfFixtures.Text.Trim() != "")
            {
                //lblWeight.Text = "Wt: " + txtWeight.Text + " X ";
                FunCalcFuxtureWeight();
                FunCalcFixtureCost();
            }
        }

        private void FunCalcFixtureCost()
        {
            if (Convert.ToDouble(txtFixtureCostPerKG.Text) > 0 & Convert.ToDouble(txtNoOfFixtures.Text) > 0)
                if (FixtureWeight>0)
                    txtNRCRMCost.Text = (FixtureWeight * Convert.ToDouble(txtFixtureCostPerKG.Text) * Convert.ToDouble(txtNoOfFixtures.Text)).ToString("0.00");
                else
                    txtNRCRMCost.Text = ( Convert.ToDouble(txtFixtureCostPerKG.Text) * Convert.ToDouble(txtNoOfFixtures.Text)).ToString("0.00");
            else
                txtNRCRMCost.Text = "0";
        }

        private void txtFixtureCostPerKG_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtFixtureCostPerKG.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtFixtureCostPerKG_Leave(object sender, EventArgs e)
        {
            txtFixtureCostPerKG.Text = AddZeroInFirstPlace(txtFixtureCostPerKG.Text);
        }

        private void txtNoOfFixtures_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNoOfFixtures.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNoOfFixtures_Leave(object sender, EventArgs e)
        {
            txtNoOfFixtures.Text = AddZeroInFirstPlace(txtNoOfFixtures.Text);
        }

        private void txtFixtureCostPerHr_TextChanged(object sender, EventArgs e)
        {
            if (txtFixtureCostPerHr.Text != "0" & txtFixtureCostPerHr.Text.Trim() != "")
            {
                FunCalcFixtureDesigningCost();
            }
        }

        private void txtFixtureCostPerHr_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtFixtureCostPerHr.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtFixtureCostPerHr_Leave(object sender, EventArgs e)
        {
            txtFixtureCostPerHr.Text = AddZeroInFirstPlace(txtFixtureCostPerHr.Text);
        }

        private void txtNoOfFixtureHrs_TextChanged(object sender, EventArgs e)
        {
            if (txtNoOfFixtureHrs.Text != "0" & txtNoOfFixtureHrs.Text.Trim() != "")
            {
                FunCalcFixtureDesigningCost();
            }
        }

        private void txtNoOfFixtureHrs_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNoOfFixtureHrs.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNoOfFixtureHrs_Leave(object sender, EventArgs e)
        {
            txtNoOfFixtureHrs.Text = AddZeroInFirstPlace(txtNoOfFixtureHrs.Text);
        }

        private void FunCalcFixtureDesigningCost()
        {
            if (Convert.ToDouble(txtFixtureCostPerHr.Text) > 0 & Convert.ToDouble(txtNoOfFixtureHrs.Text) > 0)
            {
                txtNRCFixtureDesignCost.Text = (Convert.ToDouble(txtFixtureCostPerHr.Text) * Convert.ToDouble(txtNoOfFixtureHrs.Text)).ToString("0.00");
            }
            else
                txtNRCFixtureDesignCost.Text = "0";
        }

        private void txtMachiningNDesigningCostPerHr_TextChanged(object sender, EventArgs e)
        {
            if (txtMachiningNDesigningCostPerHr.Text != "0" & txtMachiningNDesigningCostPerHr.Text.Trim() != "")
            {
                FunCalcMachiningNDesigningCost();
            }
        }

        private void txtMachiningNDesigningCostPerHr_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtMachiningNDesigningCostPerHr.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtMachiningNDesigningCostPerHr_Leave(object sender, EventArgs e)
        {
            txtMachiningNDesigningCostPerHr.Text = AddZeroInFirstPlace(txtMachiningNDesigningCostPerHr.Text);
        }

        private void txtNoOfMachiningNDesigningHrs_TextChanged(object sender, EventArgs e)
        {
            if (txtNoOfMachiningNDesigningHrs.Text != "0" & txtNoOfMachiningNDesigningHrs.Text.Trim() != "")
            {
                FunCalcMachiningNDesigningCost();
            }
        }

        private void txtNoOfMachiningNDesigningHrs_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNoOfMachiningNDesigningHrs.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNoOfMachiningNDesigningHrs_Leave(object sender, EventArgs e)
        {
            txtNoOfMachiningNDesigningHrs.Text = AddZeroInFirstPlace(txtNoOfMachiningNDesigningHrs.Text);
        }

        private void FunCalcMachiningNDesigningCost()
        {
            if (Convert.ToDouble(txtMachiningNDesigningCostPerHr.Text) > 0 & Convert.ToDouble(txtNoOfMachiningNDesigningHrs.Text) > 0)
            {
                txtNRCCMMCost.Text = (Convert.ToDouble(txtMachiningNDesigningCostPerHr.Text) * Convert.ToDouble(txtNoOfMachiningNDesigningHrs.Text)).ToString("0.00");
            }
            else
                txtNRCCMMCost.Text = "0";
        }

        private void txtCAMProgCostPerHr_TextChanged(object sender, EventArgs e)
        {
            if (txtCAMProgCostPerHr.Text != "0" & txtCAMProgCostPerHr.Text.Trim() != "")
            {
                FunCalcCAMProgCost();
            }
        }

        private void txtCAMProgCostPerHr_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtCAMProgCostPerHr.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtCAMProgCostPerHr_Leave(object sender, EventArgs e)
        {
            txtCAMProgCostPerHr.Text = AddZeroInFirstPlace(txtCAMProgCostPerHr.Text);
        }

        private void txtNoOfCAMProgHrs_TextChanged(object sender, EventArgs e)
        {
            if (txtNoOfCAMProgHrs.Text != "0" & txtNoOfCAMProgHrs.Text.Trim() != "")
            {
                FunCalcCAMProgCost();
            }
        }

        private void txtNoOfCAMProgHrs_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNoOfCAMProgHrs.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNoOfCAMProgHrs_Leave(object sender, EventArgs e)
        {
            txtNoOfCAMProgHrs.Text = AddZeroInFirstPlace(txtNoOfCAMProgHrs.Text);
        }

        private void FunCalcCAMProgCost()
        {
            if (Convert.ToDouble(txtCAMProgCostPerHr.Text) > 0 & Convert.ToDouble(txtNoOfCAMProgHrs.Text) > 0)
            {
                txtNRCProgingCost.Text = (Convert.ToDouble(txtCAMProgCostPerHr.Text) * Convert.ToDouble(txtNoOfCAMProgHrs.Text)).ToString("0.00");
            }
            else
                txtNRCProgingCost.Text = "0";
        }

        private void txtCAMDevpCostPerHr_TextChanged(object sender, EventArgs e)
        {
            if (txtCAMDevpCostPerHr.Text != "0" & txtCAMDevpCostPerHr.Text.Trim() != "")
            {
                FunCalcCAMDevpCost();
            }
        }

        private void txtCAMDevpCostPerHr_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtCAMDevpCostPerHr.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtCAMDevpCostPerHr_Leave(object sender, EventArgs e)
        {
            txtCAMDevpCostPerHr.Text = AddZeroInFirstPlace(txtCAMDevpCostPerHr.Text);
        }

        private void txtNoOfCAMDevpHrs_TextChanged(object sender, EventArgs e)
        {
            if (txtNoOfCAMDevpHrs.Text != "0" & txtNoOfCAMDevpHrs.Text.Trim() != "")
            {
                FunCalcCAMDevpCost();
            }
        }

        private void txtNoOfCAMDevpHrs_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNoOfCAMDevpHrs.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNoOfCAMDevpHrs_Leave(object sender, EventArgs e)
        {
            txtNoOfCAMDevpHrs.Text = AddZeroInFirstPlace(txtNoOfCAMDevpHrs.Text);
        }

        private void FunCalcCAMDevpCost()
        {
            if (Convert.ToDouble(txtCAMDevpCostPerHr.Text) > 0 & Convert.ToDouble(txtNoOfCAMDevpHrs.Text) > 0)
            {
                txtNRCTotCMMCost.Text = (Convert.ToDouble(txtCAMDevpCostPerHr.Text) * Convert.ToDouble(txtNoOfCAMDevpHrs.Text)).ToString("0.00");
            }
            else
                txtNRCTotCMMCost.Text = "0";
        }

        private void label34_MouseHover(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void label34_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void label34_Click(object sender, EventArgs e)
        {
            Variabl.gItemCategory = "Special Tools";
            FrmAssignItems chFrmAssingItems = new FrmAssignItems();
            chFrmAssingItems.StartPosition = FormStartPosition.CenterParent;
            chFrmAssingItems.ShowDialog(this);
            txtNRCSpecialTools.Text = (General.Retrieve_Double("Select Sum(Qty*Rate) from EnquiryItemSpecialTools Where EnquiryId=" + Variabl.gSalesEnquiryId + " and EnquiryItemId =" + Variabl.gSalesEnquiryItemId + " and EnquiryAssyId = " + Variabl.gSalesEnquiryAssyId)).ToString("0.00");
        }

        private void label33_MouseHover(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void label33_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void label33_Click(object sender, EventArgs e)
        {
            Variabl.gItemCategory = "Gauges";
            FrmAssignItems chFrmAssingItems = new FrmAssignItems();
            chFrmAssingItems.StartPosition = FormStartPosition.CenterParent;
            chFrmAssingItems.ShowDialog(this);
            txtNRCGuages.Text = (General.Retrieve_Double("Select Sum(Qty*Rate) from EnquiryItemGauges Where EnquiryId=" + Variabl.gSalesEnquiryId + " and EnquiryItemId =" + Variabl.gSalesEnquiryItemId + " and EnquiryAssyId = " + Variabl.gSalesEnquiryAssyId)).ToString("0.00");
        }

        

        private void txtVisualInspectionCostPerHr_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtVisualInspectionCostPerHr.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtVisualInspectionCostPerHr_Leave(object sender, EventArgs e)
        {
            txtVisualInspectionCostPerHr.Text = AddZeroInFirstPlace(txtVisualInspectionCostPerHr.Text);
        }

        private void txtVisualInspectionCostPerHr_TextChanged(object sender, EventArgs e)
        {
            if (txtVisualInspectionCostPerHr.Text != "0" & txtVisualInspectionCostPerHr.Text.Trim() != "")
            {
                FunCalcVisualInsPectionCost();
            }
        }

        private void FunCalcVisualInsPectionCost()
        {
            if (Convert.ToDouble(txtVisualInspectionCostPerHr.Text) > 0 & Convert.ToDouble(txtNoOfVisualIspectionHrs.Text) > 0)
            {
                txtFinishingBenchCost.Text = (Convert.ToDouble(txtVisualInspectionCostPerHr.Text) * (Convert.ToDouble(txtNoOfVisualIspectionHrs.Text)/60)).ToString("0.00");
            }
            else
                txtFinishingBenchCost.Text = "0";
        }

        private void txtNoOfVisualIspectionHrs_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNoOfVisualIspectionHrs.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNoOfVisualIspectionHrs_Leave(object sender, EventArgs e)
        {
            txtNoOfVisualIspectionHrs.Text = AddZeroInFirstPlace(txtNoOfVisualIspectionHrs.Text);
        }

        private void txtNoOfVisualIspectionHrs_TextChanged(object sender, EventArgs e)
        {
            if (txtNoOfVisualIspectionHrs.Text != "0" & txtNoOfVisualIspectionHrs.Text.Trim() != "")
            {
                FunCalcVisualInsPectionCost();
            }
        }

        private void txtInspectionCostPerHr_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtInspectionCostPerHr.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtInspectionCostPerHr_Leave(object sender, EventArgs e)
        {
            txtInspectionCostPerHr.Text = AddZeroInFirstPlace(txtInspectionCostPerHr.Text);
        }

        private void txtInspectionCostPerHr_TextChanged(object sender, EventArgs e)
        {
            if (txtInspectionCostPerHr.Text != "0" & txtInspectionCostPerHr.Text.Trim() != "")
            {
                FunCalcInspectionCost();
            }
        }

        private void FunCalcInspectionCost()
        {
            if (Convert.ToDouble(txtInspectionCostPerHr.Text) > 0 & Convert.ToDouble(txtNoOfInspectionHrs.Text) > 0)
            {
                txtInspectionCost.Text = (Convert.ToDouble(txtInspectionCostPerHr.Text) * (Convert.ToDouble(txtNoOfInspectionHrs.Text)/60)).ToString("0.00");
            }
            else
                txtInspectionCost.Text = "0";
        }

        private void txtNoOfInspectionHrs_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNoOfInspectionHrs.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNoOfInspectionHrs_Leave(object sender, EventArgs e)
        {
            txtNoOfInspectionHrs.Text = AddZeroInFirstPlace(txtNoOfInspectionHrs.Text);
        }

        private void txtNoOfInspectionHrs_TextChanged(object sender, EventArgs e)
        {
            if (txtNoOfInspectionHrs.Text != "0" & txtNoOfInspectionHrs.Text.Trim() != "")
            {
                FunCalcInspectionCost();
            }
        }

        private void txtPolishNDeburrCostPerHr_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtPolishNDeburrCostPerHr.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtPolishNDeburrCostPerHr_Leave(object sender, EventArgs e)
        {
            txtPolishNDeburrCostPerHr.Text = AddZeroInFirstPlace(txtPolishNDeburrCostPerHr.Text);
        }

        private void txtPolishNDeburrCostPerHr_TextChanged(object sender, EventArgs e)
        {
            if (txtPolishNDeburrCostPerHr.Text != "0" & txtPolishNDeburrCostPerHr.Text.Trim() != "")
            {
                FunCalcPolishNDeburrCost();
            }
        }

        private void FunCalcPolishNDeburrCost()
        {
            if (Convert.ToDouble(txtPolishNDeburrCostPerHr.Text) > 0 & Convert.ToDouble(txtNoOfPolishNDeburrHrs.Text) > 0)
            {
                txtDeburrCost.Text = (Convert.ToDouble(txtPolishNDeburrCostPerHr.Text) * (Convert.ToDouble(txtNoOfPolishNDeburrHrs.Text)/60)).ToString("0.00");
            }
            else
                txtDeburrCost.Text = "0";
        }

        private void txtNoOfPolishNDeburrHrs_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNoOfPolishNDeburrHrs.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNoOfPolishNDeburrHrs_Leave(object sender, EventArgs e)
        {
            txtNoOfPolishNDeburrHrs.Text = AddZeroInFirstPlace(txtNoOfPolishNDeburrHrs.Text);
        }

        private void txtNoOfPolishNDeburrHrs_TextChanged(object sender, EventArgs e)
        {
            if (txtNoOfPolishNDeburrHrs.Text != "0" & txtNoOfPolishNDeburrHrs.Text.Trim() != "")
            {
                FunCalcPolishNDeburrCost();
            }
        }

        private void txtAssemblyCostPerHr_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtAssemblyCostPerHr.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtAssemblyCostPerHr_Leave(object sender, EventArgs e)
        {
            txtAssemblyCostPerHr.Text = AddZeroInFirstPlace(txtAssemblyCostPerHr.Text);
        }

        private void txtAssemblyCostPerHr_TextChanged(object sender, EventArgs e)
        {
            if (txtAssemblyCostPerHr.Text != "0" & txtAssemblyCostPerHr.Text.Trim() != "")
            {
                FunCalcAssemblyCost();
            }
        }

        private void FunCalcAssemblyCost()
        {
            if (Convert.ToDouble(txtAssemblyCostPerHr.Text) > 0 & Convert.ToDouble(NoOfAssemblyHrs.Text) > 0 & Convert.ToDouble(txtNoOfPepoleForAssy.Text) > 0)
            {
                txtAssemblyCost.Text = (Convert.ToDouble(txtAssemblyCostPerHr.Text) * Convert.ToDouble(NoOfAssemblyHrs.Text) * Convert.ToDouble(txtNoOfPepoleForAssy.Text)).ToString("0.00");
            }
            else
                txtAssemblyCost.Text = "0";
        }

        private void NoOfAssemblyHrs_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (NoOfAssemblyHrs.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void NoOfAssemblyHrs_Leave(object sender, EventArgs e)
        {
            NoOfAssemblyHrs.Text = AddZeroInFirstPlace(NoOfAssemblyHrs.Text);
        }

        private void NoOfAssemblyHrs_TextChanged(object sender, EventArgs e)
        {
            if (NoOfAssemblyHrs.Text != "0" & NoOfAssemblyHrs.Text.Trim() != "")
            {
                FunCalcAssemblyCost();
            }
        }

        private void txtNoOfPepoleForAssy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNoOfPepoleForAssy.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNoOfPepoleForAssy_Leave(object sender, EventArgs e)
        {
            txtNoOfPepoleForAssy.Text = AddZeroInFirstPlace(txtNoOfPepoleForAssy.Text);
        }

        private void txtNoOfPepoleForAssy_TextChanged(object sender, EventArgs e)
        {
            if (txtNoOfPepoleForAssy.Text != "0" & txtNoOfPepoleForAssy.Text.Trim() != "")
            {
                FunCalcAssemblyCost();
            }
        }

        private void rdbAdvance_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbAdvance.Checked == true)
            {
                //txtAdvanceLicence.Text = "100000";
                //txtRMLogisticFactor.Text = "0";
                //txtRMCess.Text = "0";
                //txtRMCGST.Text = "0";
                //txtRMSGST.Text = "0";
                //txtRMIGST.Text = "0";
            }

            else
                txtAdvanceLicence.Text = "0";
        }

        private void rdbWithDuty_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbWithDuty.Checked == true)
                txtAdvanceLicence.Text = "0";
        }

        private void rdbLocal_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbLocal.Checked == true)
                txtAdvanceLicence.Text = "0";
        }
        private void txtRMSizeToBeProcured_L_TextChanged(object sender, EventArgs e)
        {
            //if (txtRMSizeToBeProcured_L.Text != "" & txtRMSizeToBeProcured_L.Text != "." & txtRMSizeToBeProcured_L.Text.Length > 0)
            //{
            //    FunCalcFuxtureWeight();
            //}
        }

        private void txtRMSizeToBeProcured_W_TextChanged(object sender, EventArgs e)
        {
            //if (txtRMSizeToBeProcured_W.Text != "" & txtRMSizeToBeProcured_W.Text != "." & txtRMSizeToBeProcured_W.Text.Length > 0)
            //{
            //    FunCalcFuxtureWeight();
            //}
        }

        private void txtRMSizeToBeProcured_T_TextChanged(object sender, EventArgs e)
        {
            //if (txtRMSizeToBeProcured_T.Text != "" & txtRMSizeToBeProcured_T.Text != "." & txtRMSizeToBeProcured_T.Text.Length > 0)
            //{
            //    FunCalcFuxtureWeight();
            //}
        }

        private void FunCalcFuxtureWeight()
        {
            string DrawingUnit="mm";
            DrawingUnit = General.Retrieve_Name("Select DrawingUnit from EnquiryItem where ItemId = " + Variabl.gGridRowItemId + "");
            double Lenght=0,Width=0,Thickness=0,TotQty=0,Density=0;
            DataTable Table = General.Get_DBRec_Details("Select * from EnquirySalesSub Where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " and AssemblyId = " + Variabl.gSalesEnquiryAssyId);
            if (Table.Rows.Count>0)
            {
                if (DrawingUnit == "Inch")
                {
                    Lenght = Convert.ToDouble(Table.Rows[0]["RMSizeToBeProcured_L"]) + ((Convert.ToDouble(Table.Rows[0]["RMSizeToBeProcured_L"]) * General.Val(txtFixtureRMWtAddnlPer.Text)) / 100);
                    Lenght = Lenght * 25.4;
                    Width = Convert.ToDouble(Table.Rows[0]["RMSizeToBeProcured_W"]) + ((Convert.ToDouble(Table.Rows[0]["RMSizeToBeProcured_W"]) * General.Val(txtFixtureRMWtAddnlPer.Text)) / 100);
                    Width = Width * 25.4;
                }
                else
                {
                    Lenght = Convert.ToDouble(Table.Rows[0]["RMSizeToBeProcured_L"]) + ((Convert.ToDouble(Table.Rows[0]["RMSizeToBeProcured_L"]) * General.Val(txtFixtureRMWtAddnlPer.Text)) / 100);
                    Width = Convert.ToDouble(Table.Rows[0]["RMSizeToBeProcured_W"]) + ((Convert.ToDouble(Table.Rows[0]["RMSizeToBeProcured_W"]) * General.Val(txtFixtureRMWtAddnlPer.Text)) / 100);
                }

                Thickness=General.Val(cmbFixtrueRMWtThickness.Text);
                //DrawingUnit=Table.Rows[0]["RMSizeToBeProcured_T"].ToString();
                Density = General.Retrieve_Double("Select Density from Item where ItemCode = '" + Table.Rows[0]["RMSpec"] + "'");
                TotQty = Convert.ToDouble(Table.Rows[0]["FirstYearForecast"]) + Convert.ToDouble(Table.Rows[0]["SecondYearForecast"]) + Convert.ToDouble(Table.Rows[0]["ThirdYearForecast"]);
            }

            //if (Lenght > 0 & Width > 0 & Thickness > 0 & TotQty > 0 & General.Val(txtFixtureRMWtAddnlPer.Text)>0)
            if (Lenght > 0 & Width > 0 & Thickness > 0 & TotQty > 0 )
            {
                //FixtureWeight = (3.142 * ((Lenght * Width * Thickness) / 1000000)) * Density;
                FixtureWeight = ((Lenght * Width * Thickness) / 1000000) * Density;
            }
            else
            {
                FixtureWeight = 0;
            }
            lblWeight.Text = "Wt: " + FixtureWeight.ToString("0.00") + " X ";
        }

        private void cmbFAIMachining_SelectionChangeCommitted(object sender, EventArgs e)
        {
            double MachiningCost = Convert.ToDouble(txtMachiningCost.Text);
            lblMachinigCost.Text= "X Tot Mc Cost " + Convert.ToDouble(txtMachiningCost.Text).ToString("0.00");
            if (cmbFAIMachining.SelectedIndex != -1 & MachiningCost>0)
            {
                if (cmbFAIMachining.SelectedIndex == 0)
                {
                    txtFAIMachiningCost.Text = ((5 * MachiningCost) + (4 * MachiningCost) + (3 * MachiningCost) + (2 * MachiningCost) + (MachiningCost)).ToString();
                }
                else if (cmbFAIMachining.SelectedIndex == 1)
                {
                    txtFAIMachiningCost.Text = ((4 * MachiningCost) + (3 * MachiningCost) + (2 * MachiningCost) + (MachiningCost)).ToString();
                }
                else if (cmbFAIMachining.SelectedIndex == 2)
                {
                    txtFAIMachiningCost.Text = ((3 * MachiningCost) + (2 * MachiningCost) + (MachiningCost)).ToString();
                }
                else if (cmbFAIMachining.SelectedIndex == 3)
                {
                    txtFAIMachiningCost.Text = ( (2 * MachiningCost) + (MachiningCost)).ToString();
                }
                else if (cmbFAIMachining.SelectedIndex == 4)
                {
                    txtFAIMachiningCost.Text = (MachiningCost).ToString();
                }
            }
        }

        private void txtFAIMachiningCost_MouseHover(object sender, EventArgs e)
        {
            ToolTip Tip = new ToolTip();
            Tip.Show(txtFAIMachiningCost.Text,txtFAIMachiningCost,1000);
        }

        private void txtPackageCostPerBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtPackageCostPerBox.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtPackageCostPerBox_Leave(object sender, EventArgs e)
        {
            txtPackageCostPerBox.Text = AddZeroInFirstPlace(txtPackageCostPerBox.Text);
        }

        private void txtPackageCostPerBox_TextChanged(object sender, EventArgs e)
        {
            if (txtPackageCostPerBox.Text != "" & txtNoOfPackageBoxes.Text != "." & txtQtyPerPackageBox.Text.Length > 0)
            {
                FunCalcPackageCost();
            }
        }

        private void FunCalcPackageCost()
        {
            if (Convert.ToDouble(txtPackageCostPerBox.Text) > 0 & Convert.ToDouble(txtNoOfPackageBoxes.Text) > 0 & Convert.ToDouble(txtQtyPerPackageBox.Text) > 0)
            {
                txtPackageCost.Text = ((Convert.ToDouble(txtPackageCostPerBox.Text) * Convert.ToDouble(txtNoOfPackageBoxes.Text)) / Convert.ToDouble(txtQtyPerPackageBox.Text)).ToString("0.00");
            }
            else
                txtPackageCost.Text = "0";
        }

        private void txtNoOfPackageBoxes_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtNoOfPackageBoxes.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNoOfPackageBoxes_Leave(object sender, EventArgs e)
        {
            txtNoOfPackageBoxes.Text = AddZeroInFirstPlace(txtNoOfPackageBoxes.Text);
        }

        private void txtNoOfPackageBoxes_TextChanged(object sender, EventArgs e)
        {
            if (txtNoOfPackageBoxes.Text != "" & txtNoOfPackageBoxes.Text != "." & txtNoOfPackageBoxes.Text.Length > 0)
            {
                FunCalcPackageCost();
            }
        }

        private void txtQtyPerPackageBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtQtyPerPackageBox.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtQtyPerPackageBox_Leave(object sender, EventArgs e)
        {
            txtQtyPerPackageBox.Text = AddZeroInFirstPlace(txtQtyPerPackageBox.Text);
        }

        private void txtQtyPerPackageBox_TextChanged(object sender, EventArgs e)
        {
            if (txtQtyPerPackageBox.Text != "" & txtQtyPerPackageBox.Text != "." & txtQtyPerPackageBox.Text.Length > 0)
            {
                FunCalcPackageCost();
            }
        }

        private void txtFinanceCost_Enter(object sender, EventArgs e)
        {
            if (cmbCurrency.Text != "INR" & Convert.ToInt32(cmbCurrency.SelectedValue) > 0 & (txtCurrencyExchange.Text == "0" | txtCurrencyExchange.Text.Trim() == ""))
            {
                MessageBox.Show(Form.ActiveForm, "Pleaes enter currency exchange value!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtCurrencyExchange.Focus();
                return;
            }
        }

        private void chkPLExistence_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPLExistence.Checked == true)
                txtPLDrawingNotes.ReadOnly = false;
            else
                txtPLDrawingNotes.ReadOnly = true;
        }

        private void label97_Click(object sender, EventArgs e)
        {

        }

        private void txtRMBasicRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtRMBasicRate.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtRMBasicRate_Leave(object sender, EventArgs e)
        {
            txtRMBasicRate.Text = AddZeroInFirstPlace(txtRMBasicRate.Text);
        }

        private void txtRMBasicRate_TextChanged(object sender, EventArgs e)
        {
            if (txtRMBasicRate.Text != "" & txtRMBasicRate.Text != "." & txtRMBasicRate.Text.Length > 0)
            {
                txtTotalfinanceCost.Text = FunCalcFinanceCost("RMMaster").ToString("0.00");
                FunCalcIndicativeRMCost();
                FunCalcRMPrice();
            }
        }

        private void txtRMLogisticFactor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtRMLogisticFactor.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtRMLogisticFactor_Leave(object sender, EventArgs e)
        {
            txtRMLogisticFactor.Text = AddZeroInFirstPlace(txtRMLogisticFactor.Text);
        }

        private void txtRMLogisticFactor_TextChanged(object sender, EventArgs e)
        {
            if (txtRMLogisticFactor.Text != "" & txtRMLogisticFactor.Text != "." & txtRMLogisticFactor.Text.Length > 0)
            {
                txtTotalfinanceCost.Text = FunCalcFinanceCost("RMMaster").ToString("0.00");
                FunCalcIndicativeRMCost();
                FunCalcRMPrice();
            }
        }

        private void txtRMInsurance_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtRMInsurance.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtRMInsurance_Leave(object sender, EventArgs e)
        {
            txtRMInsurance.Text = Convert.ToDouble(AddZeroInFirstPlace(txtRMInsurance.Text)).ToString("0.00");
        }

        private void txtRMInsurance_TextChanged(object sender, EventArgs e)
        {
            if (txtRMInsurance.Text != "" & txtRMInsurance.Text != "." & txtRMInsurance.Text.Length > 0)
            {
                txtTotalfinanceCost.Text = FunCalcFinanceCost("RMMaster").ToString("0.00");
                FunCalcIndicativeRMCost();
                FunCalcRMPrice();
            }
        }

        private void txtRMCess_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtRMCess.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtRMCess_Leave(object sender, EventArgs e)
        {
            txtRMCess.Text = AddZeroInFirstPlace(txtRMCess.Text);
        }

        private void txtRMCess_TextChanged(object sender, EventArgs e)
        {
            if (txtRMCess.Text != "" & txtRMCess.Text != "." & txtRMCess.Text.Length > 0)
            {
                txtTotalfinanceCost.Text = FunCalcFinanceCost("RMMaster").ToString("0.00");
                FunCalcIndicativeRMCost();
                FunCalcRMPrice();
            }
        }

        private void txtRMSGST_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtRMSGST.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtRMSGST_Leave(object sender, EventArgs e)
        {
            txtRMSGST.Text = AddZeroInFirstPlace(txtRMSGST.Text);
        }

        private void txtRMSGST_TextChanged(object sender, EventArgs e)
        {
            if (txtRMSGST.Text != "" & txtRMSGST.Text != "." & txtRMSGST.Text.Length > 0)
            {
                if(Convert.ToDouble(txtRMSGST.Text)>0)
                    txtRMIGST.Text = "0";
                txtTotalfinanceCost.Text = FunCalcFinanceCost("RMMaster").ToString("0.00");
                FunCalcIndicativeRMCost();
                FunCalcRMPrice();
            }
        }

        private void txtRMCGST_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtRMCGST.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtRMCGST_Leave(object sender, EventArgs e)
        {
            txtRMCGST.Text = AddZeroInFirstPlace(txtRMCGST.Text);
        }

        private void txtRMCGST_TextChanged(object sender, EventArgs e)
        {
            if (txtRMCGST.Text != "" & txtRMCGST.Text != "." & txtRMCGST.Text.Length > 0)
            {
                if (Convert.ToDouble(txtRMCGST.Text) > 0)
                    txtRMIGST.Text = "0";
                txtTotalfinanceCost.Text = FunCalcFinanceCost("RMMaster").ToString("0.00");
                FunCalcIndicativeRMCost();
                FunCalcRMPrice();
            }
        }

        private void txtRMIGST_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtRMIGST.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtRMIGST_Leave(object sender, EventArgs e)
        {
            txtRMIGST.Text = AddZeroInFirstPlace(txtRMIGST.Text);
        }

        private void txtRMIGST_TextChanged(object sender, EventArgs e)
        {
            if (txtRMIGST.Text != "" & txtRMIGST.Text != "." & txtRMIGST.Text.Length > 0)
            {
                if (Convert.ToDouble(txtRMIGST.Text) > 0)
                {
                    txtRMSGST.Text = "0";
                    txtRMCGST.Text = "0";
                }
                txtTotalfinanceCost.Text = FunCalcFinanceCost("RMMaster").ToString("0.00");
                FunCalcIndicativeRMCost();
                FunCalcRMPrice();
            }
        }

        private void txtAdvanceLicence_TextChanged(object sender, EventArgs e)
        {
            if (General.Val(txtAdvanceLicence.Text)>0)
            {
                txtRMCess.Text = "0";
                txtRMSGST.Text = "0";
                txtRMCGST.Text = "0";
                txtRMIGST.Text = "0";
                rdbAdvance.Checked = true;
            }
        }

        private void txtAdvLicensePer_TextChanged(object sender, EventArgs e)
        {
            if(General.Val(txtAdvLicensePer.Text )>0)
            {
                double TotalAdvLicenseCost = 0;
                TotalAdvLicenseCost = General.Retrieve_Double("Select (TotalAdvLicense*NoOfAdvLicense) from EnquirySales Where EnquiryId = " + Variabl.gSalesEnquiryId);
                YearlyQty = General.Retrieve_Id("Select YearlyQty from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " and AssemblyId =" + Variabl.gSalesEnquiryAssyId);
                txtAdvanceLicence.Text = (((TotalAdvLicenseCost * General.Val(txtAdvLicensePer.Text)) / 100) / YearlyQty).ToString("0.00");
            }
        }

        private void cmbFAIMachining_SelectedValueChanged(object sender, EventArgs e)
        {
            cmbFAIMachining_SelectionChangeCommitted(sender, e);
        }

        private void cmbFixtrueRMWtThickness_TextChanged(object sender, EventArgs e)
        {
            FunCalcFuxtureWeight();
            FunCalcFixtureCost();
        }

        private void txtFixtureRMWtAddnlPer_TextChanged(object sender, EventArgs e)
        {
            FunCalcFuxtureWeight();
            FunCalcFixtureCost();
        }

        private void rdbSeperateNRC_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbSeperateNRC.Checked == true)
                txtAmortisationYears.Text = "0";

            funNRCCalculation();
        }

        private void rdbAmortisedNRC_CheckedChanged(object sender, EventArgs e)
        {
            funNRCCalculation();
        }

        private void txtCurrencyExchange_TextChanged(object sender, EventArgs e)
        {
            FunCalcIndicativeRMCost();
            FunCalcRMPrice();
        }

        private void txtTransportPartNetWt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtTransportPartNetWt.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtTransportPartNetWt_Leave(object sender, EventArgs e)
        {
            txtTransportPartNetWt.Text = AddZeroInFirstPlace(txtTransportPartNetWt.Text);
        }

        private void txtTransportPartNetWt_TextChanged(object sender, EventArgs e)
        {
            if (General.Val(txtTransportPartNetWt.Text) > 0)
            {
                FunCalcTrnasportTotalWt();
                FunCalcTransportTotalCost();
                FunCalcTransportPieceCost();
            }

        }

        private void FunCalcTrnasportTotalWt()
        {
            if(General.Val(txtTransportPartNetWt.Text)>0 & General.Val(txtTransportDespQty.Text)>0)
            {
                txtTransportTotWt.Text = (General.Val(txtTransportPartNetWt.Text) * General.Val(txtTransportDespQty.Text)).ToString("0.00");
            }
        }

        private void FunCalcTransportTotalCost()
        {
            if (General.Val(txtTransportPartNetWt.Text) > 0 & General.Val(txtTransportDespQty.Text) > 0 & General.Val(txtTransportRate.Text) > 0)
            {
                txtTransportTotCost.Text = (General.Val(txtTransportTotWt.Text) * General.Val(txtTransportRate.Text)).ToString("0.00");
            }
        }

        private void FunCalcTransportPieceCost()
        {
            if (General.Val(txtTransportPartNetWt.Text) > 0 & General.Val(txtTransportDespQty.Text) > 0 & General.Val(txtTransportRate.Text) > 0) 
            {
                txtTransportCost.Text = (General.Val(txtTransportTotCost.Text) / General.Val(txtTransportDespQty.Text)).ToString("0.00");
            }
        }

        private void txtTransportDespQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtTransportDespQty.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtTransportDespQty_Leave(object sender, EventArgs e)
        {
            txtTransportDespQty.Text = AddZeroInFirstPlace(txtTransportDespQty.Text);
        }

        private void txtTransportDespQty_TextChanged(object sender, EventArgs e)
        {
            FunCalcTrnasportTotalWt();
            FunCalcTransportTotalCost();
            FunCalcTransportPieceCost();
        }

        private void txtTransportRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtTransportRate.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtTransportRate_Leave(object sender, EventArgs e)
        {
            txtTransportRate.Text = AddZeroInFirstPlace(txtTransportRate.Text);
        }

        private void txtTransportRate_TextChanged(object sender, EventArgs e)
        {
            FunCalcTrnasportTotalWt();
            FunCalcTransportTotalCost();
            FunCalcTransportPieceCost();
        }

        private void txtRMLogisticFactor_MouseHover(object sender, EventArgs e)
        {
            if (General.Val(txtRMBasicRate.Text)>0 & General.Val(txtRMLogisticFactor.Text )>0)
            {
                ToolTip tt = new ToolTip();
                tt.Show(((General.Val(txtRMBasicRate.Text) * General.Val(txtRMLogisticFactor.Text))/100).ToString("0.00"), txtRMLogisticFactor, 0, 0, 1000);
            }
        }

        private void HideControlsForStandardItem(bool TF)
        {
            groupBox5.Visible = TF;
            groupBox11.Visible = TF;
            GroupBox2.Visible = TF;
            GroupBox3.Visible = TF;
            GroupBox1.Visible = TF;
            grpCMMCost.Visible = TF;
            groupBox12.Visible = TF;
            groupBox13.Visible = TF;
            groupBox4.Visible = TF;
            groupBox10.Visible = TF;
            groupBox14.Visible = TF;
        }

        private void label106_MouseHover(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void label106_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void label106_Click(object sender, EventArgs e)
        {
            Variabl.gItemCategory = "Standard Part";
            Variabl.gItemRMId = Variabl.gSalesEnquiryItemId;
            FrmAssignVendors chFrmAssingVendors = new FrmAssignVendors();
            chFrmAssingVendors.StartPosition = FormStartPosition.CenterParent;
            chFrmAssingVendors.ShowDialog(this);
        }

        private void groupBox13_Enter(object sender, EventArgs e)
        {

        }

        private void txtFAIMachiningCost_TextChanged(object sender, EventArgs e)
        {
            funNRCCalculation();
        }

        private void grpSalesEnquiryMoreDetials_Enter(object sender, EventArgs e)
        {

        }

        private void txtRMCostwithDuty_TextChanged(object sender, EventArgs e)
        {

        }


        
        

        




    }
}
