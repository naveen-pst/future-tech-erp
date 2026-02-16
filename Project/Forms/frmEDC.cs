using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
//using ExcelMicrosoft.Office.Interop.Excel;
using MySql.Data.MySqlClient;

namespace eTrans.Forms
{
    public partial class frmEDC : Form
    {
        DateTimePicker dtp1 = new DateTimePicker();
        Rectangle displaycalander;


        DateTimePicker dtp2 = new DateTimePicker();
        DateTimePicker dtp3 = new DateTimePicker();

        public DateTime CustReqDate { get; set; }
        public DateTime EDCDate { get; set; }

        public double StartDays { get; set; }

        public double MCDays { get; set; }

        public double SPDays { get; set; }

        public double DPDays { get; set; }

        public double InspTwoDays { get; set; }

        public double InsponeDays { get; set; }

        public double AsmDays { get; set; }

        public double CMMDays { get; set; }

        public double InspThreeDays { get; set; }

        public double TotalDays { get; set; }

        public double TOtalRMLotQty { get; set; }


        public double TOtalPartLotQty { get; set; }

        public int SelectedRMId { get; set; }

        public string CustomerAssemblyNo { get; set; }

        public string ASM_Slno { get; set; }
        public string ASM_Prifix { get; set; }

        public int DPResources { get; set; }
        public int InsponeResources { get; set; }
        public int InspTwoResources { get; set; }
        public int InspThreeResources { get; set; }
        public int CMMResources { get; set; }
        public int AsmResources { get; set; }



        public double Time_for_MC_EndDate_Calc;
        public DateTime EndMcdate { get; set; }
        public DateTime DPDate { get; set; }
        public DateTime StgInspectionOneDate { get; set; }
        public DateTime CMMdate { get; set; }
        public DateTime SPdate { get; set; }
        public DateTime StgInspectionTwoDate { get; set; }
        public DateTime Asmdate { get; set; }
        public DateTime StgInspectionThreeDate { get; set; }

        frmResourceAllocation chfrmResourceAllocation = new frmResourceAllocation();
        bool Add_update_row;

        public frmEDC()


        {
            InitializeComponent();

            dGridPrimaryMCDetails.Controls.Add(dtp1);
            dtp1.Format = DateTimePickerFormat.Custom;
            dtp1.Visible = false;
            dtp1.CustomFormat = "dd/MM/yyyy HH:mm";
            dtp1.TextChanged += new EventHandler(dtp1_TextChange);

            dGridAddOnMCDetails.Controls.Add(dtp2);
            dtp2.Format = DateTimePickerFormat.Custom;
            dtp2.CustomFormat = "dd/MM/yyyy HH:mm";
            dtp2.TextChanged += new EventHandler(dtp2_TextChange);
            dtp2.Visible = false;

            dGridForResource.Controls.Add(dtp3);
            dtp3.Format = DateTimePickerFormat.Custom;
            dtp3.Visible = false;
            dtp3.CustomFormat = "dd/MM/yyyy HH:mm";
            dtp3.TextChanged += new EventHandler(dtp3_TextChange);

        }


        private void frmEDC_Load(object sender, EventArgs e)
        {
            if (Variabl.gGridAddOrUpdate == true)
            {
                //ClearFields();
                LoadDefaults();

            }
            else
            {
                //General.Get_DBRec_BindGrid(dGridDetails, "Select DIS.ForPartId as ItemId,DI.DCId,DIS.WONo,DIS.BatchNo as RMBatchCode,DIS.CustomerWONo,DIS.ComponentSlNo as ComponentSlNo,SAS.BalQty as RMBalQty, 0 as EDCQty," +
                //    " Di.DcDate as DCRMGatePassDate " +
                //    " from Scnlabsub SS,Scnlab S,DcInComingSub DIS,DcIncoming DI,StoreAdd SA,StoreAddSub SAS " +
                //   "  Where SAS.WONo = DIS.WONo and DIS.BatchNo = SAS.BatchNo  and SA.ID = DI.StoreAddId and SA.Id = SAS.Id and SAS.BalQty > 0 and SS.AccpQty > 0 and DIS.QtyIN > 0 and SS.SCNLabId = S.SCNLabId and S.DCId = DI.DCId and DI.DCId = DIS.DCId and DIS.ForPartId = SS.ForPartId and DIS.SCNLabId > 0 and  DI.CustId = " + Variabl.gCustIdforRoutCardPlanning + "  and SS.ForPartId = " + Variabl.gPartIdforRoutCardPlanning + "");

                if (Variabl.gLabRoutecardPlanning == true)
                {
                    dGridDetails.Columns["CustomerWONo"].Visible = true;
                    dGridDetails.Columns["ComponentSlNo"].Visible = true;
                    dGridDetails.Columns["GenerateWoRo"].Visible = false;
                }
                else
                {
                    dGridDetails.Columns["CustomerWONo"].Visible = false;
                    dGridDetails.Columns["ComponentSlNo"].Visible = false;
                    dGridDetails.Columns["GenerateWoRo"].Visible = true;
                }
                //DataTable RCTEDCGridDetails = General.Get_DBRec_Details("select * from productionplanningsub where RCPId = " + Variabl.gRCPId + " ");
                General.Load_ComboBox_DispNValue("Select * from Item Where ItemId in (Select RMId from ItemRMDetails Where RefCompId=" + Variabl.gPartIdforRoutCardPlanning + ")", cmbRawMaterial, "ItemCode", "ItemId");

                // Auto-select RM from main form if provided
                if (SelectedRMId > 0)
                {
                    cmbRawMaterial.SelectedValue = SelectedRMId;
                }
                else
                {
                    cmbRawMaterial.SelectedValue = General.Retrieve_Id("Select RawMaterialId from Item Where ItemId=" + Variabl.gPartIdforRoutCardPlanning);
                }
                txtFTCode.Text = "FT-I-" + (General.Retrieve_Id("Select FTCode from Item Where ItemId = " + cmbRawMaterial.SelectedValue)).ToString("000000");
                General.Get_DBRec_BindGrid(dGridDetails, "select DCId as DCId,FTWoNo as WONo,RMBatchCode as RMBatchCode,CustomerWONo as CustomerWONo, RMBalQty as RMBalQty ,EDCQty as EDCQty from productionplanningsub PPCS where  PPCS.RCPId = " + Variabl.gRCPId + "   ");
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    if (dGridDetails.Columns.Contains(ComponentSlNo) == false)
                    {
                        //dGridDetails.Columns.Add(ComponentSlNo);
                        DataGridViewColumn column = new DataGridViewTextBoxColumn();
                        column.DataPropertyName = "ComponentSlNo";
                        column.Name = "ComponentSlNo";
                        dGridDetails.Columns.Add(column);
                    }
                    if (dGridDetails.Columns.Contains(DCRMGatePassDate) == false)
                    {
                        //dGridDetails.Columns.Add(DCRMGatePassDate);
                        DataGridViewColumn column = new DataGridViewTextBoxColumn();
                        column.DataPropertyName = "DCRMGatePassDate";
                        column.Name = "DCRMGatePassDate";
                        dGridDetails.Columns.Add(column);
                    }
                    //if (dGridDetails.Columns.Contains(SelectMachine) == false)
                    //{
                    //    //dGridDetails.Columns.Add(SelectMachine);
                    //    DataGridViewColumn column = new DataGridViewTextBoxColumn();
                    //    column.DataPropertyName = "SelectMachine";
                    //    column.Name = "SelectMachine";
                    //    dGridForResource.Columns.Add(column);
                    //}
                    //if (dGridDetails.Columns.Contains(BalanceHrs) == false)
                    //{
                    //    DataGridViewColumn column = new DataGridViewTextBoxColumn();
                    //    column.DataPropertyName = "BalanceHrs";
                    //    column.Name = "BalanceHrs";
                    //    dGridForResource.Columns.Add(column);
                    //    //dGridDetails.Columns.Add(BalanceHrs);
                    //}
                    if (Variabl.gLabRoutecardPlanning == true)
                    {
                        dGridDetails.Rows[i].Cells["ComponentSlNo"].Value = General.Retrieve_Name("select ComponentSlNo from DcInComingSub where DCId = " + dGridDetails.Rows[i].Cells["DCId"].Value + " and ForPartId = " + Variabl.gPartIdforRoutCardPlanning + " and WONo = '" + dGridDetails.Rows[i].Cells["WONo"].Value + "'and QtyIN > 0 ");
                        dGridDetails.Rows[i].Cells["DCRMGatePassDate"].Value = General.Retrieve_Date("select DcDate from DcIncoming where DCId = " + dGridDetails.Rows[i].Cells["DCId"].Value + " ");
                    }
                    else
                    {
                        dGridDetails.Columns["CustomerWONo"].Visible = false;
                        dGridDetails.Columns["ComponentSlNo"].Visible = false;
                        dGridDetails.Rows[i].Cells["ComponentSlNo"].Value = "";
                        dGridDetails.Rows[i].Cells["CustomerWONo"].Value = "";
                        dGridDetails.Rows[i].Cells["DCRMGatePassDate"].Value = General.Retrieve_Date(" select GRNDate from purchase where InvId = " + dGridDetails.Rows[i].Cells["DCId"].Value + " ");

                    }


                }

                if (ASM_Prifix != "" && ASM_Prifix != null)
                {
                    if (Variabl.gAsm_PrifixorSlNo == 0)
                    {
                        txtSlno.Text = ASM_Prifix;
                    }
                    else
                    {
                        txtProjectAssemblyNo.Text = ASM_Prifix;
                    }
                }
                txtRMQty.Text = General.Retrieve_Double("select TotalLotRMQty from productionplanning where RCPId = " + Variabl.gRCPId + "").ToString();
                txtRMQty_TextChanged(sender, e);



                General.Get_DBRec_BindGrid(dGridPrimaryMCDetails, "select PrimaryMcMachineId as PrimaryMcMachineId,PrimaryMcFreeFrom as PrimaryMcFreeFrom,PrimaryMcLoadsOn as PrimaryMcLoadsOn,PrimaryMcEndsOn as PrimaryMcEndsOn,PrimaryMcLoad as PrimaryMcLoad,PrimaryMcDays as PrimaryMcDays from ppcprimarymcdetails where PryMCRCPId = " + Variabl.gRCPId + " ");
                if (dGridPrimaryMCDetails.Columns.Contains(PrimaryMcMachineName) == false)
                {
                    dGridPrimaryMCDetails.Columns.Add(PrimaryMcMachineName);
                }
                for (int i = 0; i < dGridPrimaryMCDetails.Rows.Count; i++)
                {
                    dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcMachineName"].Value = General.Retrieve_Name("select M.MachineSerialNumber from ItemMachineDetails IMD,Machine M  where IMD.MachId = " + dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcMachineId"].Value + " and IMD.ItemId = " + Variabl.gPartIdforRoutCardPlanning + " and M.MachId=IMD.MachId   ");


                }

                General.Get_DBRec_BindGrid(dGridAddOnMCDetails, "select AddOnMcMachineId as AddOnMcMachineId,AddOnMcFreeFrom as AddOnMcFreeFrom,AddOnMcLoadsOn as AddOnMcLoadsOn,AddOnMcEndsOn as AddOnMcEndsOn,AddOnMcLoad as AddOnMcLoad,AddOnMcDays as AddOnMcDays from ppcaddonmcdetails where AddonMCRCPId = " + Variabl.gRCPId + " ");
                if (dGridAddOnMCDetails.Columns.Contains(AddOnMcMachineName) == false)
                {
                    dGridAddOnMCDetails.Columns.Add(AddOnMcMachineName);
                }

                if (dGridAddOnMCDetails.Rows.Count > 0)
                {
                    for (int i = 0; i < dGridAddOnMCDetails.Rows.Count; i++)
                    {

                        dGridAddOnMCDetails.Rows[i].Cells["AddOnMcMachineName"].Value = General.Retrieve_Name("select M.MachineSerialNumber from ItemMachineDetails IMD,Machine M  where IMD.AddOnMachineId = " + dGridAddOnMCDetails.Rows[i].Cells["AddOnMcMachineId"].Value + " and IMD.ItemId = " + Variabl.gPartIdforRoutCardPlanning + " and M.MachId=IMD.AddOnMachineId   ");

                    }
                }



                dGridForResource.DataSource = General.Get_DBRec_Details("select DaysSlNo,concat('OP-',OP_Num) as OP_Num,DepartmentId,NoEmpBooked,BookedFrom,BookedTill,OperationDays,TotEstTime,TotalResource,ResourceAllocation,MachineId,BalanceHrs  from ppcdaysdetails where DaysRCPID = " + Variabl.gRCPId + " ");
                for (int i = 0; i < dGridForResource.Rows.Count; i++)
                {
                    if (dGridForResource.Columns.Contains(Department) == false)
                    {
                        dGridForResource.Columns.Add(Department);
                    }
                    if (dGridForResource.Columns.Contains(Operation) == false)
                    {
                        dGridForResource.Columns.Add(Operation);
                    }
                    if (dGridForResource.Columns.Contains(MachineName) == false)
                    {
                        dGridForResource.Columns.Add(MachineName);
                    }
                    //if (dGridDetails.Columns.Contains(SelectMachine) == false)
                    //{
                    //    //dGridDetails.Columns.Add(SelectMachine);
                    //    DataGridViewColumn column = new DataGridViewTextBoxColumn();
                    //    column.DataPropertyName = "SelectMachine";
                    //    column.Name = "SelectMachine";
                    //    dGridForResource.Columns.Add(column);
                    //}
                    //if (dGridDetails.Columns.Contains(BalanceHrs) == false)
                    //{
                    //    DataGridViewColumn column = new DataGridViewTextBoxColumn();
                    //    column.DataPropertyName = "BalanceHrs";
                    //    column.Name = "BalanceHrs";
                    //    dGridForResource.Columns.Add(column);
                    //    //dGridDetails.Columns.Add(BalanceHrs);
                    //}

                    dGridForResource.Rows[i].Cells["Operation"].Value = General.Retrieve_Name("select Operation from rc_op_ref where RefRCSummaryId = " + Convert.ToInt32(Variabl.gRoutecardTempid) + " and OP_Num = " + (dGridForResource.Rows[i].Cells["OP_Num"].Value).ToString().Split('-')[1] + " ");

                    dGridForResource.Rows[i].Cells["Department"].Value = General.Retrieve_Name("select Department from rcdepartment where  id = " + dGridForResource.Rows[i].Cells["DepartmentId"].Value + " ");

                    string Machineid = dGridForResource.Rows[i].Cells["MachineId"].Value.ToString();
                    string MachineNames = "";
                    if (Machineid.Contains(",") == true)
                    {
                        string[] id = Machineid.Split(',');
                        for (int j = 0; j < id.Length; j++)
                        {
                            MachineNames = MachineNames + (j <= id.Length - 1 ? (j == 0 ? "" : ",") : "") + General.Retrieve_Name("Select MachineSerialNumber from machine where MachId = " + id[j].Trim() + " ");

                        }
                        dGridForResource.Rows[i].Cells["MachineName"].Value = MachineNames;
                    }
                    else if (Machineid != "0" & Machineid.Trim() != "")
                    {
                        dGridForResource.Rows[i].Cells["MachineName"].Value = General.Retrieve_Name("Select MachineSerialNumber from machine where MachId = " + Machineid + " ");

                    }

                }



                //{
                //    if(PPCdays.Rows.Count > 0)
                //    {
                //        txtMCDays.Text = PPCdays.Rows[0]["MCDays"].ToString();
                //        txtDPDays.Text = PPCdays.Rows[0]["DPDays"].ToString();
                //        txtDPEmp.Text = PPCdays.Rows[0]["DPResources"].ToString();
                //        txtInsp1Days.Text = PPCdays.Rows[0]["InsponeDays"].ToString();
                //        txtStOneEmp.Text = PPCdays.Rows[0]["InsponeResources"].ToString();
                //        txtInsp2Days.Text = PPCdays.Rows[0]["InspTwoDays"].ToString();
                //        txtStgTwoEmp.Text = PPCdays.Rows[0]["InspTwoResources"].ToString();
                //        txtInsp3Days.Text = PPCdays.Rows[0]["InspThreeDays"].ToString();
                //        txtSPDays.Text = PPCdays.Rows[0]["SPDays"].ToString();
                //        txtAsmDays.Text = PPCdays.Rows[0]["AsmDays"].ToString();
                //        txtAsmEmp.Text = PPCdays.Rows[0]["AsmResources"].ToString();
                //        txtCMMDays.Text = PPCdays.Rows[0]["CMMDays"].ToString();
                //        txtCMMEmp.Text = PPCdays.Rows[0]["CMMResources"].ToString();
                //        txtTotalDays.Text = PPCdays.Rows[0]["TotalDays"].ToString();

                //    }


                //}
                //string PONo;
                //if (Variabl.gLabRoutecardPlanning == true)
                //{
                //     PONo = General.Retrieve_Name("select PoNo from DcIncoming where DcId = " + dGridDetails.CurrentRow.Cells["DcId"].Value + "  ");
                //    dtpCustReqDate.Value = General.Retrieve_Date("Select LS.DueDate from labposub LS,labpo L where LS.ItemId = " + Variabl.gPartIdforRoutCardPlanning + " and L.CustId = " + Variabl.gCustIdforRoutCardPlanning + " and L.PONo =  '" + PONo + "' and L.POId = LS.PoId ");

                //}
                //else
                //{
                //    PONo = General.Retrieve_Name("select PoNo from DcIncoming where DcId = " + dGridDetails.CurrentRow.Cells["DcId"].Value + "  ");
                dtpCustReqDate.Value = General.Retrieve_Date("Select CustReqDate from ProductionPlanning where RCPId = " + Variabl.gRCPId + " ");

                //}
                //PONo = General.Retrieve_Name("select PoNo from DcIncoming where DcId = " + dGridDetails.CurrentRow.Cells["DcId"].Value + "  ");
                //dtpCustReqDate.Value = General.Retrieve_Date("Select LS.DueDate from labposub LS,labpo L where LS.ItemId = " + Variabl.gPartIdforRoutCardPlanning + " and L.CustId = " + Variabl.gCustIdforRoutCardPlanning + " and L.PONo =  '" + PONo + "' and L.POId = LS.PoId ");
                dtpEDCDate.Value = General.Retrieve_Date("select EDCDate from productionplanning where RCPId = " + Variabl.gRCPId + "");
                //txtRMQty.Text = General.Retrieve_Double("select TotalLotRMQty from productionplanning where RCPId = " + Variabl.gRCPId + "").ToString();
                //txtRMQty_TextChanged(sender, e);
                cmbWeekDay.Text = (Convert.ToDateTime(dtpEDCDate.Value).DayOfWeek).ToString();






                //if (ASM_Prifix != "" && ASM_Prifix != null)
                //{
                //    if(Variabl.gAsm_PrifixorSlNo == 0)
                //    {
                //        txtSlno.Text = ASM_Prifix;
                //    }
                //    else
                //    {
                //        txtProjectAssemblyNo.Text = ASM_Prifix;
                //    }
                //}
                //txtRMQty.Text = General.Retrieve_Double("select TotalLotRMQty from productionplanning where RCPId = " + Variabl.gRCPId + "").ToString();
                //txtRMQty_TextChanged(sender, e);



            }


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
            //General.Load_ComboBox_DispNValue("Select * from Item Where CategoryCode = (Select CategoryCode from Category Where CategoryName like '%Raw Material%')", cmbRawMaterial, "ItemCode", "ItemId");
            //cmbRawMaterial.SelectedValue = General.Retrieve_Id("Select RawMaterialId from Item Where ItemId=" + Variabl.gPartIdforRoutCardPlanning);
            //General.Load_ComboBox_DispNValue("Select * from Item Where CategoryCode = (Select CategoryCode from Category Where CategoryName like '%Raw Material%')", cmbRawMaterial, "ItemCode", "ItemId");
            General.Load_ComboBox_DispNValue("Select * from Item Where ItemId in (Select RMId from ItemRMDetails Where RefCompId=" + Variabl.gPartIdforRoutCardPlanning + ")", cmbRawMaterial, "ItemCode", "ItemId");

            // Auto-select RM from main form if provided
            if (SelectedRMId > 0)
            {
                cmbRawMaterial.SelectedValue = SelectedRMId;
            }
            else
            {
                cmbRawMaterial.SelectedValue = General.Retrieve_Id("Select ItemId from Item Where ItemId=(Select RMId from ItemRMDetails Where RefCompId=" + Variabl.gPartIdforRoutCardPlanning + ")");
            }
            cmbRawMaterial_SelectionChangeCommitted(null, null);

            txtFTCode.Text = "FT-I-" + (General.Retrieve_Id("Select FTCode from Item Where ItemId = " + cmbRawMaterial.SelectedValue)).ToString("000000");
            cmbWeekDay.Text = "ALL";
            string AsmPrefix = General.Retrieve_Name("Select PID.AsmPrefix from  Projects P, ProjectItemDetails PID  where P.Id = PID.ProjectId and P.Id = " + Variabl.gProjectIdforRoutCardPlanning + " and PID.PartId = " + Variabl.gPartIdforRoutCardPlanning + " ");
            txtProjectAssemblyNo.Text = AsmPrefix;
            if (AsmPrefix != "" && AsmPrefix != null && AsmPrefix != "0")
            {
                txtSlno.Enabled = false;
                //txtSlno.ReadOnly = true;
            }
            else
            {
                txtSlno.Enabled = true;
                //txtSlno.ReadOnly = true;
            }
            //General.Load_Combo(cmbWeekDay,"Select ");


            if (Variabl.gLabRoutecardPlanning == true)
            {

                General.Get_DBRec_BindGrid(dGridDetails, "Select DIS.ForPartId as ItemId,DI.DCId,SS.WONo,DIS.BatchNo as RMBatchCode,DIS.CustomerWONo,DIS.ComponentSlNo as ComponentSlNo,SAS.EDCQty as RMBalQty,SAS.SlNo as DCSlNo, 0 as EDCQty," +
                     " Di.DcDate as DCRMGatePassDate " +
                     " from Scnlabsub SS,Scnlab S,DcInComingSub DIS,DcIncoming DI,StoreAdd SA,StoreAddSub SAS " +
                    "  Where SAS.WONo = SS.WONo and DIS.BatchNo = SAS.BatchNo and SA.ID = DI.StoreAddId and SA.Id = SAS.Id and SAS.BalQty > 0 and SS.AccpQty > 0 and DIS.QtyIN > 0 and SS.SCNLabId = S.SCNLabId and S.DCId = DI.DCId and DI.DCId = DIS.DCId and DIS.ForPartId = SS.ForPartId and DIS.SCNLabId > 0 and  DI.CustId = " + Variabl.gCustIdforRoutCardPlanning + "  and SS.ForPartId = " + Variabl.gPartIdforRoutCardPlanning + "");
                dGridDetails.Columns["CustomerWONo"].Visible = true;
                dGridDetails.Columns["ComponentSlNo"].Visible = true;
                dGridDetails.Columns["GenerateWoRo"].Visible = false;

                //General.Get_DBRec_BindGrid(dGridDetails, "Select DIS.ForPartId as ItemId,DI.DCId,DIS.WONo,DIS.BatchNo as RMBatchCode,DIS.CustomerWONo,SAS.BalQty, 0 as EDCQty," +
                //    " Di.DcDate as DCRMGatePassDate" +
                //    " from DcInComingSub DIS,DcIncoming DI,StoreAdd SA,StoreAddSub SAS " +
                //    " Where SA.ID=DI.StoreAddId and SA.Id=SAS.Id and SAS.BalQty>0 and DIS.AccpQty>0 and DI.DCId=DIS.DCId and DI.CustId=" + Variabl.gCustIdforRoutCardPlanning +
                //    " and DIS.BalQtyForRCPlanning>0 Order By DI.DcDate");
            }
            else
            {
                //General.Get_DBRec_BindGrid(dGridDetails, "Select PS.ForPartId as ItemId,P.InvId as DCId,PS.WONo,PS.BatchNo as RMBatchCode,SAS.BalQty as RMBalQty, 0 as EDCQty," +
                //    " P.GRNDate as DCRMGatePassDate" +
                //    " from purchasescnsub PSCNS,purchasescn PSCN,PurchaseSub PS,Purchase P,StoreAdd SA,StoreAddSub SAS " +
                //    " Where SA.ID = P.StoreAddId and SA.Id=SAS.Id and SAS.BalQty>0 and PS.AccQty>0 and P.InvId=PS.InvId and P.VendId=" + Variabl.gCustIdforRoutCardPlanning +
                //    " and PS.ItemId = SAS.ItemId  and PSCNS.SCNPurchaseId = PSCN.SCNPurchaseId and PS.ForPartId = PSCNS.ForPartId and P.InvId = PSCN.InvId and " +
                //    " PSCNS.SCNPurchaseId = PSCN.SCNPurchaseId  and PS.BatchNo = SAS.BatchNo and PS.ForPartId = " + Variabl.gPartIdforRoutCardPlanning + 
                //    " and  PS.SCNPurchaseId>0 Order By P.SCNPurchaseDate");
                 
                General.Get_DBRec_BindGrid(dGridDetails, "select PS.ForPartId as ItemId, P.InvId as DCId, '' as WONo, PS.BatchNo as RMBatchCode, SAS.EDCQty as RMBalQty, 0 as EDCQty, " + 
                    " P.GRNDate as DCRMGatePassDate,'' as CustomerWONo,'' as ComponentSlNo from purchasescnsub PSCNS, purchasescn PSCN, Purchase P, PurchaseSub PS, StoreAdd SA, " + 
                    " StoreAddSub SAS where SA.Id = P.StoreAddId and SA.Id = SAS.Id and SAS.ItemId = PS.ItemId and SAS.BatchNo = PS.BatchNo and PS.SCNPurchaseId = PSCNS.SCNPurchaseId " + 
                    " and PSCNS.SCNPurchaseId = PSCN.SCNPurchaseId and PS.ForPartId = PSCNS.ForPartId and PS.BatchNo = PSCNS.BatchNo and P.InvId = PS.InvId and PS.SCNPurchaseId > 0 " + 
                    " and SAS.BalQty > 0  and P.ForCustId = " + Variabl.gCustIdforRoutCardPlanning + "  and PS.ForPartId = " + Variabl.gPartIdforRoutCardPlanning + 
                    "  Order By P.SCNPurchaseDate ");

                {
                    int x = dGridDetails.RowCount;

                    for (int i = 1; i <= x; i++)
                    {
                        dGridDetails.Rows[i - 1].Cells["SlNo"].Value = i.ToString();
                    }
                }

                dGridDetails.Columns["CustomerWONo"].Visible = false;
                dGridDetails.Columns["ComponentSlNo"].Visible = false;
                dGridDetails.Columns["GenerateWoRo"].Visible = true;

            }
            if(Variabl.gGridAddOrUpdate==true)
            {
                DataTable GridOPTable = new DataTable();
                GridOPTable = General.Get_DBRec_Details("select * from PPCDaysDetails where DaysRCPID =0");
                dGridForResource.AutoGenerateColumns = false;
                dGridForResource.DataSource= GridOPTable;
            }
            //lblDp.Text = General.Retrieve_Double("select (select AvailableResources from ppcconfiguration where Department =' BENCH WORK') - Coalesce(sum(NoEmpBooked),0) from ppcresourcestracker where Department ='BENCH WORK' and BookedTill <= '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' ").ToString();
            //lblSt1.Text = General.Retrieve_Double("select (select AvailableResources from ppcconfiguration where Department =' QC') - Coalesce(sum(NoEmpBooked),0) from ppcresourcestracker where Department ='QC' and BookedTill <= '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' ").ToString();
            //lblCmm.Text = General.Retrieve_Double("select (select AvailableResources from ppcconfiguration where Department =' CMM') - Coalesce(sum(NoEmpBooked),0) from ppcresourcestracker where Department = 'CMM' and BookedTill <= '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' ").ToString();
            //lblSt2.Text = General.Retrieve_Double("select (select AvailableResources from ppcconfiguration where Department =' QC') - Coalesce(sum(NoEmpBooked),0) from ppcresourcestracker where Department ='QC' and BookedTill <= '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' ").ToString();
            ////txtAsmEmp.Text = General.Retrieve_Double("select (select AvailableResources from ppcconfiguration where Department ='QC') - sum(NoEmpBooked) from ppcresourcestracker where Department = 'special process Recieved inspection' and BookedTill <= '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' ").ToString();
            //lblSt3.Text = General.Retrieve_Double("select (select AvailableResources from ppcconfiguration where Department =' QC') - Coalesce(sum(NoEmpBooked),0) from ppcresourcestracker where Department = 'QC' and BookedTill <= '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' ").ToString();

            //string PONo = General.Retrieve_Name("select PoNo from DcIncoming where DcId = " + dGridDetails.CurrentRow.Cells["DcId"] + "  ");
            //dtpCustReqDate.Value = General.Retrieve_Date("Select LS.DueDate from labposub LS,labpo L where LS.ItemId = " + Variabl.gPartIdforRoutCardPlanning + " and L.CustId = " + Variabl.gCustIdforRoutCardPlanning + " and L.PONo =  '" + PONo + "' and L.POId = LS.PoId ");
        }



        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (isvalid() == true)
                {
                    clsVItem objVItem = new clsVItem();

                    if (General.Retrieve_Id("Select FTCode from Item Where ItemId=" + cmbRawMaterial.SelectedValue) == 0)
                    {
                        txtFTCode.Text = "FT-I-" + (General.Retrieve_Id("Select FTCode from Item Where ItemId = (select Max(ItemId) from Item Where FTCode<>0)") + 1).ToString("000000");
                    }

                    CustReqDate = dtpCustReqDate.Value;
                    EDCDate = dtpEDCDate.Value;
                    //StartDays = Convert.ToDouble(txtStartDays.Text);
                    //MCDays = Convert.ToDouble(txtMCDays.Text);
                    //SPDays = Convert.ToDouble(txtSPDays.Text);
                    //DPDays = Convert.ToDouble(txtDPDays.Text);
                    //InspTwoDays = Convert.ToDouble(txtInsp2Days.Text);
                    //InsponeDays = Convert.ToDouble(txtInsp1Days.Text);
                    //AsmDays = Convert.ToDouble(txtAsmDays.Text);
                    //CMMDays = Convert.ToDouble(txtCMMDays.Text);
                    //InspThreeDays = Convert.ToDouble(txtInsp3Days.Text);
                    TotalDays = Convert.ToDouble(txtTotalDays.Text);
                    TOtalRMLotQty = Convert.ToDouble(txtRMQty.Text);
                    TOtalPartLotQty = Convert.ToDouble(txtPartsQty.Text);
                    CustomerAssemblyNo = txtCustomerAssemblyNo.Text;
                    if (txtProjectAssemblyNo.Text != "" || txtSlno.Text != "")
                    {
                        if (txtProjectAssemblyNo.Text == "")
                        {

                            ASM_Prifix = txtSlno.Text;
                            Variabl.gAsm_PrifixorSlNo = 0;
                        }
                        else if (txtSlno.Text == "")
                        {

                            ASM_Prifix = txtProjectAssemblyNo.Text;
                            Variabl.gAsm_PrifixorSlNo = 1;

                        }
                    }
                    else
                    {
                        Variabl.gAsm_PrifixorSlNo = 2;
                    }
                    Variabl.gDaysDetailes = General.Grid_to_Table(dGridForResource);
                    Variabl.gEDCDetails = General.Grid_to_Table(dGridDetails);



                    //DPResources = Convert.ToInt32(txtDPEmp.Text);
                    //InsponeResources = Convert.ToInt32(txtStOneEmp.Text);
                    //InspTwoResources = Convert.ToInt32(txtStgTwoEmp.Text);
                    //InspThreeResources = Convert.ToInt32(txtStgThreeEmp.Text);
                    //CMMResources = Convert.ToInt32(txtCMMEmp.Text);
                    //AsmResources = Convert.ToInt32(txtAsmEmp.Text);

                    //DPDate = (EndMcdate).AddDays(Convert.ToDouble(txtDPDays.Text));
                    //int FinSunday = NoOfSundays(Convert.ToDateTime(EndMcdate), DPDate);
                    //DPDate = DPDate.AddDays(FinSunday);
                    //StgInspectionOneDate = DPDate.AddDays(Convert.ToDouble(txtInsp1Days.Text));
                    // FinSunday = NoOfSundays(DPDate, StgInspectionOneDate);
                    //StgInspectionOneDate = StgInspectionOneDate.AddDays(FinSunday);
                    //CMMdate = StgInspectionOneDate.AddDays(Convert.ToDouble(txtCMMDays.Text));
                    //FinSunday = NoOfSundays(StgInspectionOneDate, CMMdate);
                    //CMMdate = CMMdate.AddDays(FinSunday);
                    //SPdate = CMMdate.AddDays(Convert.ToDouble(txtSPDays.Text));
                    //FinSunday = NoOfSundays(CMMdate, SPdate);
                    //SPdate = SPdate.AddDays(FinSunday);
                    //StgInspectionTwoDate = SPdate.AddDays(Convert.ToDouble(txtInsp2Days.Text));
                    //FinSunday = NoOfSundays(SPdate, StgInspectionTwoDate);
                    //StgInspectionTwoDate = StgInspectionTwoDate.AddDays(FinSunday);
                    //Asmdate = StgInspectionTwoDate.AddDays(Convert.ToDouble(txtAsmDays.Text));
                    //FinSunday = NoOfSundays(StgInspectionTwoDate, Asmdate);
                    //Asmdate = Asmdate.AddDays(FinSunday);
                    //StgInspectionThreeDate = Asmdate.AddDays(Convert.ToDouble(txtInsp3Days.Text));
                    //FinSunday = NoOfSundays(Asmdate, StgInspectionThreeDate);
                    //StgInspectionThreeDate = StgInspectionThreeDate.AddDays(FinSunday);

                    objVItem.RawMaterialId = Convert.ToInt32(cmbRawMaterial.SelectedValue);
                    if (txtFTCode.Text.Length > 5)
                        objVItem.FTCode = Convert.ToInt32(txtFTCode.Text.Substring(5, txtFTCode.Text.Length - 5));  //To eliminate first five characters i.e "FT-I-"

                    removerows();
                    Variabl.gExit = false;

                    MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                    this.Close();
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }


        }


        private void removerows()
        {
            //DataTable table = General.Grid_to_Table(dGridDetails);
            //for (int i = 0; i < table.Rows.Count; i++)
            //{
            //    string a = Convert.ToString(table.Rows[i]["Selected"]);
            //    if (a == "false" || a == "")
            //    {
            //        table.Rows.RemoveAt(i);
            //    }



            //}
            //dGridDetails.DataSource = table;
            //    for (int i = 0; i < dGridDetails.Rows.Count; i++)


            //{
            //    string a = Convert.ToString(dGridDetails.Rows[i].Cells["Selected"].Value);

            //    if (a == "false" || a == "")
            //    {
            //        //int rowindex = dGridDetails.Rows["Selected"].Index;
            //        //dGridDetails.Rows.RemoveAt(rowindex);
            //        foreach (DataGridViewRow item in this.dGridDetails.Rows[i])
            //        {

            //            dGridDetails.Rows.RemoveAt(item.Index);
            //        }

            //    }
            //}

            //foreach (DataGridViewRow rows in this.dGridDetails.Rows)
            //{
            //    foreach (DataGridViewCell cell in rows.Cells)
            //    {
            //         string a = (cell.Value).ToString();
            //        if()
            //        {

            //        }
            //    }
            //    //string a = item.Cells.
            //    dGridDetails.Rows.RemoveAt(item.Index);
            //}
            //DataTable table = General.Grid_to_Table(dGridDetails);
            for (int i = dGridDetails.Rows.Count - 1; i >= 0; i--)
            {
                bool a = Convert.ToBoolean(dGridDetails.Rows[i].Cells["Selected"].Value);

                if (a == false)
                {
                    int rowindex = dGridDetails.Rows[i].Index;
                    dGridDetails.Rows.RemoveAt(rowindex);
                }
            }

            for (int i = dGridPrimaryMCDetails.Rows.Count - 1; i >= 0; i--)
            {
                bool a = Convert.ToBoolean(dGridPrimaryMCDetails.Rows[i].Cells["MachineSelected"].Value);

                if (a == false)
                {
                    int rowindex = dGridPrimaryMCDetails.Rows[i].Index;
                    dGridPrimaryMCDetails.Rows.RemoveAt(rowindex);

                }
            }
            for (int i = dGridAddOnMCDetails.Rows.Count - 1; i >= 0; i--)
            {
                bool a = Convert.ToBoolean(dGridAddOnMCDetails.Rows[i].Cells["AddOnMcSelected"].Value);

                if (a == false)
                {
                    int rowindex = dGridAddOnMCDetails.Rows[i].Index;
                    dGridAddOnMCDetails.Rows.RemoveAt(rowindex);

                }
            }
        }

        public bool isvalid()
        {


            if (DepartmentValidation() == false)
            {

                return false;
            }
            else
            {
                return true;
            }




            //if (string.IsNullOrEmpty(cmbPartNo.Text))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please select Part No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    if (cmbPartNo.Enabled == true)
            //    {
            //        cmbPartNo.Focus();
            //    }
            //    return false;
            //}
            //else if (string.IsNullOrEmpty(txtQty.Text))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please Enter Qty .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            //    return false;
            //}
            //else if (string.IsNullOrEmpty(cmbUOM.Text))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please Enter Unit Price .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    //if (txtUnitPrice.Enabled == true)
            //    //{
            //    //    txtUnitPrice.Focus();
            //    //}
            //    return false;
            //}
            ////else if (General.Chk_Rec_Exist("Select * from subconrfqsub Where RfqId =  " + Variabl.gPRfqId + " and ItemId = " + Variabl.gPGridRowItemId + "") == true && Variabl.gGridAddOrUpdate == true)
            ////{
            ////    MessageBox.Show(Form.ActiveForm, "  Part Name Already Exist For this RFQ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            ////    return false;
            ////}
            //else
            //{

            //}


        }
        public bool DepartmentValidation()
        {
            int RCTemplateId = General.Retrieve_Id("Select Id from RC_Summary Where ItemId = " + Variabl.gPartIdforRoutCardPlanning);

            DataTable table = General.Get_DBRec_Details("select OP_Num from rc_op_ref  where  RefRCSummaryId = " + RCTemplateId + " ");
            List<string> _data = new List<string>();
            DataTable gtable = General.Grid_to_Table(dGridForResource);
            if (gtable.Rows.Count > 0 && table.Rows.Count > 0)
            {
                foreach (DataRow row in gtable.Rows)
                {
                    _data.Add(Convert.ToString(row["OP_Num"]));
                }
                Array test = _data.ToArray();

                for (int i = 0; i < table.Rows.Count; i++)
                {

                    if (_data.Contains("OP-" + table.Rows[i]["OP_Num"].ToString()) == false)
                    {

                        MessageBox.Show(Form.ActiveForm, "Please add " + General.Retrieve_Name("Select Department from rcdepartment where Id = " + Convert.ToInt32(table.Rows[i]["RefDepartment"]) + "") + "Department .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        return false;
                    }
                }
                return true;
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "Please add department to days detailes  .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                return false;

            }


        }


        private void btnQuit_Click(object sender, EventArgs e)
        {
            Variabl.gExit = true;
            General.CloseForm(this);
        }


        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }









        private void cmbRawMaterial_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //if (Convert.ToInt32(cmbRawMaterial.SelectedValue) > 0)
            //{
            //    txtFTCode.Text = "FT-I-" + General.Retrieve_Id("Select FTCode from Item Where ItemId=" + cmbRawMaterial.SelectedValue);
            //    lblRMMeasureUnit.Text = "Measuring Unit: " + General.Retrieve_Name("Select DrawingUnit from Item Where ItemId=" + cmbRawMaterial.SelectedValue);
            //}
        }

        private void dGridDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (dGridDetails.CurrentCell != null)
                if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Selected"])
                {
                    if (Convert.IsDBNull(dGridDetails.CurrentRow.Cells["Selected"].Value) == false)
                    {
                        if (Convert.ToBoolean(dGridDetails.CurrentRow.Cells["Selected"].Value) == true)
                        {
                            dGridDetails.Columns["EDCQty"].ReadOnly = false;
                        }
                    }
                }
        }

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["EDCQty"])
            {
                double TotEDCQty = 0;
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    TotEDCQty = TotEDCQty + Convert.ToDouble(dGridDetails.Rows[i].Cells["EDCQty"].Value);
                }
                txtRMQty.Text = TotEDCQty.ToString();
                //txtRMQty_TextChanged(sender, e);
            }
        }

        private void txtRMQty_TextChanged(object sender, EventArgs e)
        {
            txtNestingQty.Text = General.Retrieve_Double("Select RMNesting from Item Where ItemId = " + cmbRawMaterial.SelectedValue).ToString();
            txtPartsQty.Text = (General.Val(txtRMQty.Text) * General.Val(txtNestingQty.Text)).ToString();
            //string PONo = General.Retrieve_Name("select PoNo from DcIncoming where DcId = " + dGridDetails.CurrentRow.Cells["DcId"].Value + "  ");
            //dtpCustReqDate.Value = General.Retrieve_Date("Select LS.DueDate from labposub LS,labpo L where LS.ItemId = " + Variabl.gPartIdforRoutCardPlanning + " and L.CustId = " + Variabl.gCustIdforRoutCardPlanning + " and L.PONo =  '" + PONo + "' and L.POId = LS.PoId ");
            txtPartsQty_TextChanged(sender, e);
            //dGridPrimaryMCDetails.CurrentRow.Cells["EDCQty"].Value = (txtPartsQty.Text);
            if (Variabl.gGridAddOrUpdate == true)
            {
                if (General.Val(txtNestingQty.Text) > 0 & General.Val(txtPartsQty.Text) > 0)
                {
                    load_days_details();
                    load_Primary_Machine_Details();
                    McStartdate();
                    //dGridForResource.CurrentCell = dGridForResource.Rows[0].Cells["ResourceAllocation"];
                    if (Variabl.gGridAddOrUpdate == true)
                    {
                        Adding_RouteCardTemp_OPs();
                        if (dGridForResource.Rows.Count > 0)
                        {
                            dGridForResource.Rows[0].Cells["ResourceAllocation"].Selected = true;
                            RouteCardTemp_OPs_Resourcecalculations();
                            McStartdate();
                        }
                    }


                }
            }
        }


        private void load_days_details()
        {

            int RCTemplateId = 0;
            double NestingQty = General.Val(txtNestingQty.Text);
            double PartsQty = General.Val(txtPartsQty.Text);
            RCTemplateId = General.Retrieve_Id("Select Id from RC_Summary Where ItemId = " + Variabl.gPartIdforRoutCardPlanning + " and RC_Rev=(select Max(RC_Rev) from RC_Summary Where ItemId=" + Variabl.gPartIdforRoutCardPlanning + ")");
            //.Retrieve_Id("Select Id from RC_Summary Where ItemId = " + Variabl.gPartIdforRoutCardPlanning);


            double Tot_Mc_Time_in_Mins = 0;
            double Tot_Time_in_Days = 0;
            double DeptWorkingHrs = 0;
            double Factor = 0;
            double NoOfEmp = 0;
            double FilnalDay;



            DeptWorkingHrs = General.Retrieve_Double("Select DeptWorkingHrs from rcdepartment where Department Like '%MC - SHOP%'  ");
            Factor = General.Retrieve_Double("Select Factor from rcdepartment where Department Like '%MC - SHOP%'  ");
            Tot_Mc_Time_in_Mins = General.Retrieve_Double("Select Sum(TotEstTime) from RC_Op_Ref Where RefDepartment = 3 and RefRCSummaryId =" + RCTemplateId);
            Tot_Time_in_Days = Convert.ToDouble((((((Tot_Mc_Time_in_Mins / 60) / NestingQty) * PartsQty))) / (DeptWorkingHrs));
            Time_for_MC_EndDate_Calc = (Tot_Time_in_Days + (Tot_Time_in_Days * Factor));

            //Tot_Time_in_Days = Convert.ToDouble(((((Tot_Mc_Time_in_Mins / NestingQty) * PartsQty)) / 1440) / (DeptWorkingHrs));
            //FilnalDay = Math.Ceiling(Tot_Time_in_Days + (Tot_Time_in_Days * Factor));
            //txtMCDays.Text = FilnalDay.ToString("0.00");


            double Tot_DP_Time_in_Mins = 0;
            if (Convert.ToInt32(txtDPEmp.Text) > 0)
            {
                DeptWorkingHrs = General.Retrieve_Double("Select DeptWorkingHrs from ppcconfiguration where Department Like '%BENCH WORK%'  ");
                Factor = General.Retrieve_Double("Select Factor from ppcconfiguration where Department Like '%BENCH WORK%'  ");
                Tot_DP_Time_in_Mins = General.Retrieve_Double("Select Sum(TotEstTime) from RC_Op_Ref Where RefDepartment = 7 and RefRCSummaryId =" + RCTemplateId);
                Tot_Time_in_Days = Convert.ToDouble((Tot_DP_Time_in_Mins * PartsQty) / 60) / (DeptWorkingHrs * Convert.ToDouble(txtDPEmp.Text));
                FilnalDay = Math.Ceiling(Tot_Time_in_Days + (Tot_Time_in_Days * Factor));
                txtDPDays.Text = FilnalDay.ToString("0.00");
            }

            double Tot_SP_Time_in_Mins = 0;
            Tot_SP_Time_in_Mins = General.Retrieve_Double("Select Sum(EstLeadDays) from RC_Op_Ref Where RefDepartment = 4 and RefRCSummaryId =" + RCTemplateId);
            txtSPDays.Text = ((Tot_SP_Time_in_Mins)).ToString("0.00");

            double Tot_CMM_Time_in_Mins = 0;
            if (Convert.ToInt32(txtCMMEmp.Text) > 0)
            {
                DeptWorkingHrs = General.Retrieve_Double("Select DeptWorkingHrs from ppcconfiguration where Department Like '%CMM%'  ");
                Factor = General.Retrieve_Double("Select Factor from ppcconfiguration where Department Like '%CMM%'  ");
                //Tot_CMM_Time_in_Mins = General.Retrieve_Double("Select Sum(TotEstTime)/CMMNestingQTY from RC_Op_Ref Where RefDepartment = 13 and RefRCSummaryId =" + RCTemplateId);
                Tot_Time_in_Days = Convert.ToDouble((Tot_CMM_Time_in_Mins * PartsQty) / 60) / (DeptWorkingHrs * Convert.ToDouble(txtCMMEmp.Text));
                FilnalDay = Math.Ceiling(Tot_Time_in_Days + (Tot_Time_in_Days * Factor));
                txtCMMDays.Text = FilnalDay.ToString("0.00");
            }
            double Tot_S1_Insp_Time_in_Mins = 0;
            if (Convert.ToInt32(txtStOneEmp.Text) > 0)
            {
                DeptWorkingHrs = General.Retrieve_Double("Select DeptWorkingHrs from ppcconfiguration where Department Like '%QC%' ");
                Factor = General.Retrieve_Double("Select Factor from ppcconfiguration where Department Like '%QC%'  ");
                Tot_S1_Insp_Time_in_Mins = General.Retrieve_Double("Select Sum(TotEstTime) from RC_Op_Ref Where RefDepartment = 1 and Operation Like '%stage inspection%' and RefRCSummaryId =" + RCTemplateId);
                Tot_Time_in_Days = Convert.ToDouble((Tot_S1_Insp_Time_in_Mins * PartsQty) / 60) / (DeptWorkingHrs * Convert.ToDouble(txtStOneEmp.Text));
                FilnalDay = Math.Ceiling(Tot_Time_in_Days + (Tot_Time_in_Days * Factor));

                txtInsp1Days.Text = FilnalDay.ToString("0.00");
            }
            double Tot_S2_Insp_Time_in_Mins = 0;
            if (Convert.ToInt32(txtStgTwoEmp.Text) > 0)
            {
                DeptWorkingHrs = General.Retrieve_Double("Select DeptWorkingHrs from ppcconfiguration where Department Like '%QC%' ");
                Factor = General.Retrieve_Double("Select Factor from ppcconfiguration where Department Like '%QC%'  ");
                Tot_S2_Insp_Time_in_Mins = General.Retrieve_Double("Select Sum(TotEstTime) from RC_Op_Ref Where RefDepartment = 1 and Operation Like '%final inspection%' and RefRCSummaryId =" + RCTemplateId);
                Tot_Time_in_Days = Convert.ToDouble((Tot_S2_Insp_Time_in_Mins * PartsQty) / 60) / (DeptWorkingHrs * Convert.ToDouble(txtStgTwoEmp.Text));
                FilnalDay = Math.Ceiling(Tot_Time_in_Days + (Tot_Time_in_Days * Factor));

                txtInsp2Days.Text = FilnalDay.ToString("0.00");
            }

            double Tot_S3_Insp_Time_in_Mins = 0;
            if (Convert.ToInt32(txtStgThreeEmp.Text) > 0)
            {
                Tot_S3_Insp_Time_in_Mins = General.Retrieve_Double("Select Sum(TotEstTime) from RC_Op_Ref Where RefDepartment = 1 and Operation Like '%special process Recieved inspection%' and RefRCSummaryId =" + RCTemplateId);
                DeptWorkingHrs = General.Retrieve_Double("Select DeptWorkingHrs from ppcconfiguration where Department Like '%QC%' ");
                Factor = General.Retrieve_Double("Select Factor from ppcconfiguration where Department Like '%QC%' ");

                Tot_Time_in_Days = Convert.ToDouble((Tot_S3_Insp_Time_in_Mins * PartsQty) / 60) / (DeptWorkingHrs * Convert.ToDouble(txtStgThreeEmp.Text));
                FilnalDay = Math.Ceiling(Tot_Time_in_Days + (Tot_Time_in_Days * Factor));


                txtInsp3Days.Text = FilnalDay.ToString("0.00");
            }

            //txtTotalDays.Text = (Convert.ToDouble(txtMCDays.Text) + Convert.ToDouble(txtDPDays.Text) + Convert.ToDouble(txtSPDays.Text) + Convert.ToDouble(txtCMMDays.Text) + Convert.ToDouble(txtInsp1Days.Text) + Convert.ToDouble(txtInsp2Days.Text) + Convert.ToDouble(txtInsp3Days.Text)).ToString("0.00");



        }

        private void load_Primary_Machine_Details()
        {

            //General.Get_DBRec_BindGrid(dGridPrimaryMCDetails, " Select IMD.MachId as PrimaryMcMachineId,IMD.MachineLoad as PrimaryMcLoad,M.MachineSerialNumber As PrimaryMcMachineName " +
            //    " from ItemMachineDetails IMD,Machine M,rc_op_ref RC Where M.MachId=IMD.MachId and IMD.ItemId=" + Variabl.gPartIdforRoutCardPlanning);


            General.Get_DBRec_BindGrid(dGridPrimaryMCDetails, "Select IMD.MachId as PrimaryMcMachineId,IMD.MachineLoad as PrimaryMcLoad,M.MachineSerialNumber As PrimaryMcMachineName " +
                " from ItemMachineDetails IMD,Machine M Where M.MachId=IMD.MachId and IMD.ItemId=" + Variabl.gPartIdforRoutCardPlanning);

            General.Get_DBRec_BindGrid(dGridAddOnMCDetails, "Select IMD.AddOnMachineId as AddOnMcMachineId,IMD.AddOnMachineLoad as AddOnMcLoad,M.MachineSerialNumber As AddOnMcMachineName" +
                " from ItemMachineDetails IMD,Machine M Where M.MachId=IMD.AddOnMachineId and IMD.ItemId=" + Variabl.gPartIdforRoutCardPlanning);
        }

        private void dtp1_TextChange(object sender, EventArgs e)
        {
            DateTime McLoadOn;
            DateTime McEndsOn;
            double LoadPer = 0;
            double EndMcTime = 0;
            int Sdays;
            int i = 0;
            //dGridPrimaryMCDetails.CurrentCell.Value = dtp1.Text.ToString();


            if (dGridPrimaryMCDetails.CurrentCell == dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcLoadsOn"] && chkManualEDC.Checked == true)
            {
                dGridPrimaryMCDetails.CurrentCell.Value = dtp1.Text.ToString();

                i = dGridPrimaryMCDetails.CurrentCell.RowIndex;
                LoadPer = Convert.ToDouble(dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcLoad"].Value);
                //dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcLoadsOn"].Value = dGridPrimaryMCDetails.CurrentCell.Value.ToString();
                EndMcTime = Math.Ceiling(((Time_for_MC_EndDate_Calc) * Convert.ToDouble(LoadPer / 100)));
                McLoadOn = Convert.ToDateTime(dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcLoadsOn"].Value);

                McEndsOn = McLoadOn.AddHours(EndMcTime);
                Sdays = NoOfSundays(McLoadOn, McEndsOn);
                dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcEndsOn"].Value = McEndsOn.AddDays(Sdays);
                McEndsOn = McEndsOn.AddDays(Sdays);

                if (McEndsOn.Date != McLoadOn.Date)
                {
                    dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcDays"].Value = Convert.ToInt32((McEndsOn.Date - McLoadOn.Date).Days);
                }
                else
                {
                    dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcDays"].Value = 1;
                }

                if (dGridAddOnMCDetails.Rows.Count > 0)
                {
                    //to check the addonMCgrid contain same row index as primaryMcgrid to pass the value
                    int Rowcount = dGridAddOnMCDetails.Rows.Count - 1;
                    if (Rowcount >= i)
                    {
                        DateTime addonMcdate = General.Retrieve_Date("select max(AddOnMcEndsOn) from ppcaddonmcdetails ");
                        if (Convert.ToDateTime(dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcEndsOn"].Value) >= addonMcdate)
                        {

                            dGridAddOnMCDetails.Rows[i].Cells["AddOnMcFreeFrom"].Value = dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcEndsOn"].Value;
                            dGridAddOnMCDetails.Rows[i].Cells["AddOnMcLoadsOn"].Value = dGridAddOnMCDetails.Rows[i].Cells["AddOnMcFreeFrom"].Value;
                            EndMcTime = Math.Ceiling(((Time_for_MC_EndDate_Calc) * Convert.ToDouble(Convert.ToDouble(dGridAddOnMCDetails.Rows[i].Cells["AddOnMcLoad"].Value) / 100)));
                            McLoadOn = Convert.ToDateTime(dGridAddOnMCDetails.Rows[i].Cells["AddOnMcLoadsOn"].Value);
                            McEndsOn = McLoadOn.AddHours(EndMcTime);
                            Sdays = NoOfSundays(McLoadOn, McEndsOn);
                            dGridAddOnMCDetails.Rows[i].Cells["AddOnMcEndsOn"].Value = McEndsOn.AddDays(Sdays);
                            McEndsOn = McEndsOn.AddDays(Sdays);
                        }
                        else
                        {
                            dGridAddOnMCDetails.Rows[i].Cells["AddOnMcFreeFrom"].Value = addonMcdate;
                            dGridAddOnMCDetails.Rows[i].Cells["AddOnMcLoadsOn"].Value = dGridAddOnMCDetails.Rows[i].Cells["AddOnMcFreeFrom"].Value;
                            EndMcTime = Math.Ceiling(((Time_for_MC_EndDate_Calc) * Convert.ToDouble(Convert.ToDouble(dGridAddOnMCDetails.Rows[i].Cells["AddOnMcLoad"].Value) / 100)));
                            McLoadOn = Convert.ToDateTime(dGridAddOnMCDetails.Rows[i].Cells["AddOnMcLoadsOn"].Value);
                            McEndsOn = McLoadOn.AddHours(EndMcTime);
                            Sdays = NoOfSundays(McLoadOn, McEndsOn);
                            dGridAddOnMCDetails.Rows[i].Cells["AddOnMcEndsOn"].Value = McEndsOn.AddDays(Sdays);
                            McEndsOn = McEndsOn.AddDays(Sdays);
                        }

                        if (McEndsOn.Date != McLoadOn.Date)
                        {
                            dGridAddOnMCDetails.CurrentRow.Cells["AddOnMcDays"].Value = Convert.ToInt32((McEndsOn.Date - McLoadOn.Date).Days);
                        }
                        else
                        {
                            dGridAddOnMCDetails.CurrentRow.Cells["AddOnMcDays"].Value = 1;
                        }

                    }
                }

            }

            McDays();
            dtp1.Visible = false;

        }
        private void dtp3_TextChange(object sender, EventArgs e)
        {

            DialogResult res = MessageBox.Show(Form.ActiveForm, "This may change other saved schedules. Please check other schedules after saving. ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {

                TimeSpan Min;
                int Sunday = NoOfSundays(Convert.ToDateTime(dGridForResource.Rows[dGridForResource.CurrentRow.Index].Cells["BookedFrom"].Value), Convert.ToDateTime(dGridForResource.Rows[dGridForResource.CurrentRow.Index].Cells["BookedTill"].Value));
                Convert.ToDateTime(dGridForResource.Rows[dGridForResource.CurrentRow.Index].Cells["BookedTill"].Value).AddDays(Sunday == 0 ? 0 : (-Sunday));

                Min = Convert.ToDateTime(dGridForResource.Rows[dGridForResource.CurrentRow.Index].Cells["BookedTill"].Value).Subtract(Convert.ToDateTime(dGridForResource.Rows[dGridForResource.CurrentRow.Index].Cells["BookedFrom"].Value));
                dGridForResource.CurrentCell.Value = dtp3.Text.ToString();
                dGridForResource.Rows[dGridForResource.CurrentRow.Index].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.CurrentCell.Value).Add(Min);
                dGridForResource.Rows[dGridForResource.CurrentRow.Index].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[dGridForResource.CurrentRow.Index].Cells["BookedTill"].Value).AddDays(NoOfSundays(Convert.ToDateTime(dGridForResource.Rows[dGridForResource.CurrentRow.Index].Cells["BookedFrom"].Value), Convert.ToDateTime(dGridForResource.Rows[dGridForResource.CurrentRow.Index].Cells["BookedTill"].Value)));

                Min = Convert.ToDateTime(dGridForResource.Rows[dGridForResource.CurrentRow.Index].Cells["BookedTill"].Value).Subtract(Convert.ToDateTime(dGridForResource.Rows[dGridForResource.CurrentRow.Index].Cells["BookedFrom"].Value));
                dGridForResource.Rows[dGridForResource.CurrentRow.Index].Cells["OperationDays"].Value = Min.TotalDays;



                for (int i = dGridForResource.CurrentRow.Index + 1; i < dGridForResource.RowCount; i++)
                {
                    Sunday = NoOfSundays(Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value), Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value));
                    Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).AddDays(Sunday == 0 ? 0 : (-Sunday));

                    Min = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).Subtract(Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value));

                    //dGridForResource.Rows[i].Cells["BookedFrom"].Value = Convert.ToDateTime(dGridForResource.Rows[i - 1].Cells["BookedTill"].Value);

                    if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%MC - SHOP%'  ") != Convert.ToInt32(dGridForResource.Rows[i].Cells["DepartmentId"].Value) &
                            (dGridForResource.Rows[i].Cells["MachineId"].Value.ToString().Trim() != "" & dGridForResource.Rows[i].Cells["MachineId"].Value.ToString() != "0"))
                    {
                        dGridForResource.Rows[i].Cells["BookedFrom"].Value = General.Retrieve_Date("Select Max(BookedTill) from PPCMachineDetailes Where MachineId=" + dGridForResource.Rows[i].Cells["MachineId"].Value).ToString();
                    }
                    else if (Convert.ToDouble(dGridForResource.Rows[i].Cells["BalanceHrs"].Value) >= Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value))
                    {
                        if (i == 0)
                            dGridForResource.Rows[i].Cells["BookedFrom"].Value = DateTime.Now;
                        else
                            dGridForResource.Rows[i].Cells["BookedFrom"].Value = dGridForResource.Rows[i - 1].Cells["BookedTill"].Value;

                        dGridForResource.Rows[i].Cells["BalanceHrs"].Value = Convert.ToDouble(dGridForResource.Rows[i].Cells["BalanceHrs"].Value) - Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value);
                    }
                    else
                    {
                        dGridForResource.Rows[i].Cells["BookedFrom"].Value = General.Retrieve_Date("Select Max(BookedTill) from PPCMachineDetailes Where DepartmentId=" + dGridForResource.Rows[i].Cells["DepartmentId"].Value).ToString();
                    }

                    dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).Add(Min);
                    dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).AddDays(NoOfSundays(Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value), Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value)));

                    Min = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).Subtract(Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value));
                    dGridForResource.Rows[i].Cells["OperationDays"].Value = Min.TotalDays;

                }

                if (Variabl.gGridAddOrUpdate == false && General.Chk_Rec_Exist("Select * from RootCardPlanning Where RCPId>" + Variabl.gRCPId) == true)
                {
                    Variabl.gUpdateSavedPPCs = true;
                    Variabl.gLastBookedFrom = Convert.ToDateTime(dGridForResource.Rows[dGridForResource.Rows.Count - 1].Cells["BookedFrom"].Value);
                    Variabl.gLastBookedTill = Convert.ToDateTime(dGridForResource.Rows[dGridForResource.Rows.Count - 1].Cells["BookedTill"].Value);
                }

                dtp3.Visible = false;
            }
        }


        private void dtp2_TextChange(object sender, EventArgs e)
        {

            if (dGridAddOnMCDetails.CurrentCell.RowIndex >= 0)
            {
                //dGridAddOnMCDetails.CurrentCell.Value = dtp2.Text.ToString();
                //if (dGridAddOnMCDetails.CurrentCell == dGridAddOnMCDetails.CurrentRow.Cells["AddOnMcFreeFrom"] && chkManualEDC.Checked == false)
                //{
                //    dGridAddOnMCDetails.CurrentRow.Cells["AddOnMcLoadsOn"].Value = dGridAddOnMCDetails.CurrentCell.Value.ToString();
                //}

                if (dGridAddOnMCDetails.CurrentCell == dGridAddOnMCDetails.CurrentRow.Cells["AddOnMcLoadsOn"] && chkManualEDC.Checked == true)
                {
                    dGridAddOnMCDetails.CurrentCell.Value = dtp2.Text.ToString();
                    DateTime McLoadOn;
                    DateTime McEndsOn;
                    double LoadPer = 0;
                    double EndMcTime = 0;
                    int Sdays;
                    int i = 0;

                    //dGridAddOnMCDetails.Rows[i].Cells["AddOnMcLoadsOn"].Value = dGridAddOnMCDetails.Rows[i].Cells["AddOnMcFreeFrom"].Value;
                    EndMcTime = Math.Ceiling(((Time_for_MC_EndDate_Calc) * Convert.ToDouble(Convert.ToDouble(dGridAddOnMCDetails.Rows[i].Cells["AddOnMcLoad"].Value) / 100)));
                    McLoadOn = Convert.ToDateTime(dGridAddOnMCDetails.Rows[i].Cells["AddOnMcLoadsOn"].Value);
                    McEndsOn = McLoadOn.AddHours(EndMcTime);
                    Sdays = NoOfSundays(McLoadOn, McEndsOn);
                    dGridAddOnMCDetails.Rows[i].Cells["AddOnMcEndsOn"].Value = McEndsOn.AddDays(Sdays);
                    McEndsOn = McEndsOn.AddDays(Sdays);
                    if (McEndsOn.Date != McLoadOn.Date)
                    {
                        dGridAddOnMCDetails.CurrentRow.Cells["AddOnMcDays"].Value = Convert.ToInt32((McEndsOn.Date - McLoadOn.Date).Days);
                    }
                    else
                    {
                        dGridAddOnMCDetails.CurrentRow.Cells["AddOnMcDays"].Value = 1;
                    }

                }


            }
            dtp2.Visible = false;

        }





        private void dGridPrimaryMCDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (dGridPrimaryMCDetails.CurrentCell == dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcFreeFrom"] && chkManualEDC.Checked == true)
            {

                displaycalander = dGridPrimaryMCDetails.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
                dtp1.Size = new Size(displaycalander.Width, displaycalander.Height);
                dtp1.Location = new Point(displaycalander.X, displaycalander.Y);
                dtp1.Visible = true;
            }
            if (dGridPrimaryMCDetails.CurrentCell == dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcLoadsOn"] && chkManualEDC.Checked == true)
            {

                displaycalander = dGridPrimaryMCDetails.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
                dtp1.Size = new Size(displaycalander.Width, displaycalander.Height);
                dtp1.Location = new Point(displaycalander.X, displaycalander.Y);
                dtp1.Visible = true;
            }
            if (dGridPrimaryMCDetails.CurrentCell == dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcEndsOn"] && chkManualEDC.Checked == true)
            {

                displaycalander = dGridPrimaryMCDetails.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
                dtp1.Size = new Size(displaycalander.Width, displaycalander.Height);
                dtp1.Location = new Point(displaycalander.X, displaycalander.Y);
                dtp1.Visible = true;
            }
            if (dGridPrimaryMCDetails.CurrentCell == dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcDays"])
            {
                DateTime PrimaryMcEndsOn = Convert.ToDateTime(dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcEndsOn"].Value);

                DateTime PrimaryMcLoadsOn = Convert.ToDateTime(dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcLoadsOn"].Value);

                int PrimaryMcDays = Convert.ToInt32((PrimaryMcEndsOn.Date - PrimaryMcLoadsOn.Date).Days);

                if (PrimaryMcEndsOn.Date != PrimaryMcLoadsOn.Date)
                {
                    dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcDays"].Value = (PrimaryMcDays).ToString();
                }
                else
                {
                    dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcDays"].Value = 1;
                }



            }



        }

        private void dGridAddOnMCDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dGridAddOnMCDetails.CurrentCell == dGridAddOnMCDetails.CurrentRow.Cells["AddOnMcFreeFrom"] && chkManualEDC.Checked == true)
            {
                displaycalander = dGridAddOnMCDetails.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
                dtp2.Size = new Size(displaycalander.Width, displaycalander.Height);
                dtp2.Location = new Point(displaycalander.X, displaycalander.Y);
                dtp2.Visible = true;

            }
            if (dGridAddOnMCDetails.CurrentCell == dGridAddOnMCDetails.CurrentRow.Cells["AddOnMcLoadsOn"] && chkManualEDC.Checked == true)
            {

                displaycalander = dGridAddOnMCDetails.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
                dtp2.Size = new Size(displaycalander.Width, displaycalander.Height);
                dtp2.Location = new Point(displaycalander.X, displaycalander.Y);
                dtp2.Visible = true;

            }
            if (dGridAddOnMCDetails.CurrentCell == dGridAddOnMCDetails.CurrentRow.Cells["AddOnMcEndsOn"] && chkManualEDC.Checked == true)
            {

                displaycalander = dGridAddOnMCDetails.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
                dtp2.Size = new Size(displaycalander.Width, displaycalander.Height);
                dtp2.Location = new Point(displaycalander.X, displaycalander.Y);
                dtp2.Visible = true;

            }
            if (dGridAddOnMCDetails.CurrentCell == dGridAddOnMCDetails.CurrentRow.Cells["AddOnMcDays"])
            {
                DateTime AddOnMcEndsOn = Convert.ToDateTime(dGridAddOnMCDetails.CurrentRow.Cells["AddOnMcEndsOn"].Value);

                DateTime AddOnMcLoadsOn = Convert.ToDateTime(dGridAddOnMCDetails.CurrentRow.Cells["AddOnMcLoadsOn"].Value);

                int AddOnMcDays = Convert.ToInt32((AddOnMcEndsOn.Date - AddOnMcLoadsOn.Date).Days);
                if (AddOnMcEndsOn.Date != AddOnMcLoadsOn.Date)
                {
                    dGridAddOnMCDetails.CurrentRow.Cells["AddOnMcDays"].Value = (AddOnMcDays).ToString();
                }
                else
                {
                    dGridAddOnMCDetails.CurrentRow.Cells["AddOnMcDays"].Value = 1;
                }



            }



        }

        private void txtTotalDays_Click(object sender, EventArgs e)
        {
            txtTotalDays.Text = (Convert.ToDouble(txtMCDays.Text) + Convert.ToDouble(txtDPDays.Text) + Convert.ToDouble(txtSPDays.Text) + Convert.ToDouble(txtCMMDays.Text) + Convert.ToDouble(txtInsp1Days.Text) + Convert.ToDouble(txtInsp2Days.Text) + Convert.ToDouble(txtInsp3Days.Text)).ToString("0.00");


        }

        private void txtPartsQty_TextChanged(object sender, EventArgs e)
        {
            double PartQty = 0;
            int QPA = 0;
            PartQty = Convert.ToDouble(txtPartsQty.Text);
            QPA = Variabl.gProjectQPA;
            string AsmPrefix;
            AsmPrefix = txtProjectAssemblyNo.Text;
            txtCustomerAssemblyNo.Text = "";
            int i = 1;
            System.Text.StringBuilder CustomerAssemblyNo = new System.Text.StringBuilder();
            if (AsmPrefix != "" && AsmPrefix != null && AsmPrefix != "0")
            {

                int IdForAsmTracker = General.Retrieve_Id("select max(Id) from ppcasmtraker where ItemId = " + Variabl.gPartIdforRoutCardPlanning + " and AsmPrefixNo = '" + AsmPrefix + "' and RefProjectId = " + Variabl.gProjectIdforRoutCardPlanning + "");
                if (IdForAsmTracker > 0)
                {
                    int TrackerSlno = General.Retrieve_Id("select max(Slno) from ppcasmtrakersub PPC,ppcasmtraker PPCS where PPC.Id = PPCS.Id and PPCS.ItemId = " + Variabl.gPartIdforRoutCardPlanning + "  and PPCS.Id = " + IdForAsmTracker + " ");
                    int RemaingRefQty = General.Retrieve_Id("select (RefQty % AsnShipSetQty) from ppcasmtraker where Id = " + IdForAsmTracker + " ");

                    RemaingRefQty = QPA - RemaingRefQty;
                    if (PartQty <= RemaingRefQty)
                    {
                        CustomerAssemblyNo.Append(AsmPrefix + "-" + TrackerSlno + ":" + RemaingRefQty.ToString() + ",");
                    }
                    else if (PartQty > RemaingRefQty)
                    {
                        if (RemaingRefQty > 0)
                        {
                            CustomerAssemblyNo.Append(AsmPrefix + "-" + TrackerSlno + ":" + RemaingRefQty.ToString() + ",");
                            PartQty = PartQty - RemaingRefQty;
                            TrackerSlno++;
                        }

                        for (PartQty = PartQty; PartQty >= QPA; PartQty = PartQty - QPA)
                        {
                            CustomerAssemblyNo.Append(AsmPrefix + "-" + TrackerSlno++ + ":" + QPA.ToString() + ",");


                            double ifPartQtyLess = PartQty - QPA;
                            if (ifPartQtyLess < QPA && ifPartQtyLess != 0)
                            {

                                CustomerAssemblyNo.Append(AsmPrefix + "-" + TrackerSlno++ + ":" + ifPartQtyLess.ToString() + ",");

                            }

                        }


                    }
                    txtCustomerAssemblyNo.Text = CustomerAssemblyNo.ToString();



                }
                else
                {

                    //General.Retrieve_Double("select PID.QPA from  Projects P, ProjectItemDetails PID  where P.Id = PID.ProjectId and P.Id = " + Variabl.gProjectIdforRoutCardPlanning + " and PID.PartId = " + Variabl.gPartIdforRoutCardPlanning + "");

                    // General.Retrieve_Name("Select PID.AsmPrefix from  Projects P, ProjectItemDetails PID  where P.Id = PID.ProjectId and P.Id = " + Variabl.gProjectIdforRoutCardPlanning + " and PID.PartId = " + Variabl.gPartIdforRoutCardPlanning + " ");


                    //txtProjectAssemblyNo.Enabled = true;
                    txtProjectAssemblyNo.ReadOnly = true;
                    txtSlno.Enabled = false;
                    txtSlno.ReadOnly = true;

                    if (PartQty < QPA)
                    {
                        txtCustomerAssemblyNo.Text = (AsmPrefix + "-" + i + ":" + PartQty.ToString() + ",");

                    }
                    else
                    {

                        //System.Text.StringBuilder CustomerAssemblyNo = new System.Text.StringBuilder();

                        for (PartQty = Convert.ToDouble(txtPartsQty.Text); PartQty >= QPA; PartQty = PartQty - QPA)
                        {
                            CustomerAssemblyNo.Append(AsmPrefix + "-" + i++ + ":" + QPA.ToString() + ",");

                            double ifPartQtyLess = PartQty - QPA;
                            if (ifPartQtyLess < QPA && ifPartQtyLess != 0)
                            {

                                CustomerAssemblyNo.Append(AsmPrefix + "-" + i++ + ":" + ifPartQtyLess.ToString() + ",");

                            }

                        }
                        txtCustomerAssemblyNo.Text = CustomerAssemblyNo.ToString();

                    }


                }
            }


            //Variabl.ForAsm = General.Grid_to_Table(Asm_series);


            //else
            //{
            //    txtProjectAssemblyNo.Enabled = false;
            //    txtProjectAssemblyNo.ReadOnly = true;
            //    txtSlno.Enabled = true;
            //    txtSlno.ReadOnly = false;
            //    if (txtSlno.Text != "" && txtSlno.Text != null)
            //    {
            //        for (PartQty = Convert.ToDouble(txtPartsQty.Text); PartQty > 0; PartQty++)
            //        {
            //            int Slno = Convert.ToInt32(txtSlno.Text) + i;
            //            CustomerAssemblyNo.Append(Slno + ",");
            //            i++;
            //        }
            //        txtCustomerAssemblyNo.Text = CustomerAssemblyNo.ToString();
            //    }

            //}



        }

        private void cmbWeekDay_SelectionChangeCommitted(object sender, EventArgs e)
        {
            btnCalcEDC_Click(null, null);
            if (cmbWeekDay.Text != "ALL")
            {

                DayOfWeek strDay;
                string Day;
                Day = (cmbWeekDay.Text);
                Enum.TryParse<DayOfWeek>(Day, out strDay);

                DateTime EDCDate = dtpEDCDate.Value;
                DayOfWeek EDCDay = EDCDate.DayOfWeek;

                if (strDay != EDCDay)
                {

                    int Nextday = (strDay - EDCDay + 7) % 7;
                    DateTime NextEDCdate = EDCDate.AddDays(Nextday);

                    dtpEDCDate.Value = NextEDCdate;
                }

            }

        }

        private void dGridPrimaryMCDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dGridPrimaryMCDetails.CurrentCell == dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcFreeFrom"] && dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcFreeFrom"].Value != null)
            {
                dGridPrimaryMCDetails.CurrentRow.Cells["PrimaryMcLoadsOn"].Value = dGridPrimaryMCDetails.CurrentCell.Value.ToString();
            }

        }

        private void dGridAddOnMCDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dGridAddOnMCDetails.CurrentCell == dGridAddOnMCDetails.CurrentRow.Cells["AddOnMcFreeFrom"] && dGridAddOnMCDetails.CurrentRow.Cells["AddOnMcFreeFrom"].Value != null)
            {
                dGridAddOnMCDetails.CurrentRow.Cells["AddOnMcLoadsOn"].Value = dGridAddOnMCDetails.CurrentCell.Value.ToString();
            }
        }

        private void btnCalcEDC_Click(object sender, EventArgs e)
        {
            //txtTotalDays_Click(null, null);
            int actualdays = 0;
            DateTime BookedTill = Convert.ToDateTime(dGridForResource.Rows[dGridForResource.Rows.Count - 1].Cells["BookedTill"].Value);
            DateTime BookedFrom = Convert.ToDateTime(dGridForResource.Rows[0].Cells["BookedFrom"].Value);
            actualdays = (BookedTill - BookedFrom).Days;
            //actualdays = (Convert.ToDateTime(dGridForResource.Rows[dGridForResource.Rows.Count - 1].Cells["BookedTill"].Value) - Convert.ToDateTime(dGridForResource.Rows[0].Cells["BookedFrom"].Value)).Days;
            txtTotalDays.Text = actualdays.ToString();
            //actualdays = Convert.ToInt32(Convert.ToDouble(txtTotalDays.Text) - Convert.ToDouble(txtMCDays.Text));
            DateTime EDCDate = Convert.ToDateTime(EndMcdate);

            EDCDate = EDCDate.AddDays(actualdays);
            actualdays = NoOfSundays(Convert.ToDateTime(EndMcdate), EDCDate);
            EDCDate = EDCDate.AddDays(actualdays);
            dtpEDCDate.Value = EDCDate;
            if (cmbWeekDay.Text == "ALL")
            {
                cmbWeekDay.Text = (EDCDate.DayOfWeek).ToString();
            }




        }



        private void McStartdate()
        {
            DateTime McLoadOn = DateTime.Now;
            DateTime McEndsOn;
            DateTime MaxPrimaryMcEndsOn;
            DateTime MaxAddOnMcEndsOn;
            DateTime addonMcdate = Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss"));
            int i;

            for (i = 0; i < dGridForResource.Rows.Count; i++)
            {
                if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%MC - SHOP%'  ") == Convert.ToInt32(dGridForResource.Rows[i].Cells["DepartmentId"].Value))
                {
                    McLoadOn = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value);
                    i = dGridForResource.Rows.Count;

                }
            }

            double LoadPer = 0;
            double EndMcTime = 0;
            int Sdays;
            i = 0;
            if (dGridPrimaryMCDetails.Rows.Count > 0)
            {
                MaxPrimaryMcEndsOn = General.Retrieve_Date("select max(PrimaryMcEndsOn) from ppcprimarymcdetails where PrimaryMcMachineId = " + dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcMachineId"].Value + " ");
                MaxAddOnMcEndsOn = General.Retrieve_Date("select max(AddOnMcEndsOn) from ppcaddonmcdetails where AddOnMcMachineId = " + dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcMachineId"].Value + " ");

                if (MaxPrimaryMcEndsOn == null && MaxAddOnMcEndsOn == null)
                {
                    dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcFreeFrom"].Value = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");

                }
                else
                {
                    //if (MaxPrimaryMcEndsOn >= MaxAddOnMcEndsOn)
                    {
                        dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcFreeFrom"].Value = MaxPrimaryMcEndsOn;
                    }
                }
                LoadPer = Convert.ToDouble(dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcLoad"].Value);
                EndMcTime = Math.Ceiling(((Time_for_MC_EndDate_Calc) * Convert.ToDouble(LoadPer / 100)));
                if (McLoadOn >= Convert.ToDateTime(dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcFreeFrom"].Value))
                {
                    dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcLoadsOn"].Value = McLoadOn;
                }
                else
                {
                    dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcLoadsOn"].Value = dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcFreeFrom"].Value.ToString();
                }
                McLoadOn = Convert.ToDateTime(dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcLoadsOn"].Value);

                McEndsOn = McLoadOn.AddDays(EndMcTime);
                Sdays = NoOfSundays(McLoadOn, McEndsOn);
                dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcEndsOn"].Value = McEndsOn.AddDays(Sdays);
                McEndsOn = McEndsOn.AddDays(Sdays);

                if (McEndsOn.Date != McLoadOn.Date)
                {
                    dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcDays"].Value = Convert.ToInt32((McEndsOn.Date - McLoadOn.Date).Days);
                }
                else
                {
                    dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcDays"].Value = 1;
                }

                if (dGridAddOnMCDetails.Rows.Count > 0)
                {
                    //to check the addonMCgrid contain same row index as primaryMcgrid to pass the value
                    int Rowcount = dGridAddOnMCDetails.Rows.Count - 1;
                    if (Rowcount >= i)
                    {
                        MaxPrimaryMcEndsOn = General.Retrieve_Date("select max(PrimaryMcEndsOn) from ppcprimarymcdetails where PrimaryMcMachineId = " + dGridAddOnMCDetails.Rows[i].Cells["AddOnMcMachineId"].Value + " ");
                        MaxAddOnMcEndsOn = General.Retrieve_Date("select max(AddOnMcEndsOn) from ppcaddonmcdetails where AddOnMcMachineId = " + dGridAddOnMCDetails.Rows[i].Cells["AddOnMcMachineId"].Value + " ");

                        if (MaxPrimaryMcEndsOn == null && MaxAddOnMcEndsOn == null)
                        {
                            addonMcdate = Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss"));

                        }
                        else
                        {
                            if (MaxPrimaryMcEndsOn >= MaxAddOnMcEndsOn)
                            {
                                addonMcdate = MaxPrimaryMcEndsOn;
                            }
                            else if (MaxPrimaryMcEndsOn <= MaxAddOnMcEndsOn)
                            {
                                addonMcdate = MaxAddOnMcEndsOn;
                            }
                        }



                        //addonMcdate = General.Retrieve_Date("select max(AddOnMcEndsOn) from ppcaddonmcdetails ");

                        if (Convert.ToDateTime(dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcEndsOn"].Value) >= addonMcdate)
                        {

                            dGridAddOnMCDetails.Rows[i].Cells["AddOnMcFreeFrom"].Value = dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcEndsOn"].Value;
                            dGridAddOnMCDetails.Rows[i].Cells["AddOnMcLoadsOn"].Value = dGridAddOnMCDetails.Rows[i].Cells["AddOnMcFreeFrom"].Value;
                            EndMcTime = Math.Ceiling(((Time_for_MC_EndDate_Calc) * Convert.ToDouble(Convert.ToDouble(dGridAddOnMCDetails.Rows[i].Cells["AddOnMcLoad"].Value) / 100)));
                            McLoadOn = Convert.ToDateTime(dGridAddOnMCDetails.Rows[i].Cells["AddOnMcLoadsOn"].Value);
                            McEndsOn = McLoadOn.AddDays(EndMcTime);
                            Sdays = NoOfSundays(McLoadOn, McEndsOn);
                            dGridAddOnMCDetails.Rows[i].Cells["AddOnMcEndsOn"].Value = McEndsOn.AddDays(Sdays);
                            McEndsOn = McEndsOn.AddDays(Sdays);
                        }
                        else
                        {
                            dGridAddOnMCDetails.Rows[i].Cells["AddOnMcFreeFrom"].Value = addonMcdate;
                            dGridAddOnMCDetails.Rows[i].Cells["AddOnMcLoadsOn"].Value = dGridAddOnMCDetails.Rows[i].Cells["AddOnMcFreeFrom"].Value;
                            EndMcTime = Math.Ceiling(((Time_for_MC_EndDate_Calc) * Convert.ToDouble(Convert.ToDouble(dGridAddOnMCDetails.Rows[i].Cells["AddOnMcLoad"].Value) / 100)));
                            McLoadOn = Convert.ToDateTime(dGridAddOnMCDetails.Rows[i].Cells["AddOnMcLoadsOn"].Value);
                            McEndsOn = McLoadOn.AddDays(EndMcTime);
                            Sdays = NoOfSundays(McLoadOn, McEndsOn);
                            dGridAddOnMCDetails.Rows[i].Cells["AddOnMcEndsOn"].Value = McEndsOn.AddDays(Sdays);
                            McEndsOn = McEndsOn.AddDays(Sdays);
                        }

                        if (McEndsOn.Date != McLoadOn.Date)
                        {
                            dGridAddOnMCDetails.Rows[i].Cells["AddOnMcDays"].Value = Convert.ToInt32((McEndsOn.Date - McLoadOn.Date).Days);
                        }
                        else
                        {
                            dGridAddOnMCDetails.Rows[i].Cells["AddOnMcDays"].Value = 1;
                        }

                    }
                }
                McDays();
            }
        }

        private void McStartdate_New()
        {






        }

        private void McStartdate_New(DateTime BookedFrom, int MachineId)
        {
            DateTime McLoadOn = DateTime.Now;
            DateTime McEndsOn;
            DateTime MaxPrimaryMcEndsOn;
            DateTime MaxAddOnMcEndsOn;
            DateTime addonMcdate = Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss"));
            double LoadPer = 0;
            double EndMcTime = 0;
            int Sdays;


            // to find machineid is Primary or Addon M/C
            // For Primary M/C
            if (MachineId == General.Retrieve_Id("select MachId from itemmachinedetails where ItemId = " + Variabl.gPartIdforRoutCardPlanning + ""))
            {
                //to find from when given Primary M/c is free 
                MaxPrimaryMcEndsOn = General.Retrieve_Date("select max(PrimaryMcEndsOn) from ppcprimarymcdetails where PrimaryMcMachineId = " + MachineId + " ");
                dGridPrimaryMCDetails.Rows[0].Cells["PrimaryMcFreeFrom"].Value = MaxPrimaryMcEndsOn;

                //to compare OP BookedFrom date and Actual M/C free date and assigne it M/C load date
                if (BookedFrom >= Convert.ToDateTime(dGridPrimaryMCDetails.Rows[0].Cells["PrimaryMcFreeFrom"].Value))
                {
                    dGridPrimaryMCDetails.Rows[0].Cells["PrimaryMcLoadsOn"].Value = BookedFrom;
                }
                else
                {
                    dGridPrimaryMCDetails.Rows[0].Cells["PrimaryMcLoadsOn"].Value = dGridPrimaryMCDetails.Rows[0].Cells["PrimaryMcFreeFrom"].Value.ToString();
                }
                LoadPer = Convert.ToDouble(dGridPrimaryMCDetails.Rows[0].Cells["PrimaryMcLoad"].Value);
                EndMcTime = Math.Ceiling(((Time_for_MC_EndDate_Calc) * Convert.ToDouble(LoadPer / 100)));
                McLoadOn = Convert.ToDateTime(dGridPrimaryMCDetails.Rows[0].Cells["PrimaryMcLoadsOn"].Value);

                McEndsOn = McLoadOn.AddDays(EndMcTime);
                Sdays = NoOfSundays(McLoadOn, McEndsOn);
                dGridPrimaryMCDetails.Rows[0].Cells["PrimaryMcEndsOn"].Value = McEndsOn.AddDays(Sdays);
                McEndsOn = McEndsOn.AddDays(Sdays);
                if (McEndsOn.Date != McLoadOn.Date)
                {
                    dGridPrimaryMCDetails.Rows[0].Cells["PrimaryMcDays"].Value = Convert.ToInt32((McEndsOn.Date - McLoadOn.Date).Days);
                }
                else
                {
                    dGridPrimaryMCDetails.Rows[0].Cells["PrimaryMcDays"].Value = 1;
                }
            }
            //AddOn M/C
            if (MachineId == General.Retrieve_Id("select AddOnMachineId from itemmachinedetails where ItemId = " + Variabl.gPartIdforRoutCardPlanning + ""))
            {
                //to find from when given AddOn M/c is free 
                MaxAddOnMcEndsOn = General.Retrieve_Date("select max(AddOnMcEndsOn) from ppcaddonmcdetails where AddOnMcMachineId = " + dGridPrimaryMCDetails.Rows[0].Cells["PrimaryMcMachineId"].Value + " ");



            }

            for (int i = 0; i < dGridForResource.Rows.Count; i++)
            {
                if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%MC - SHOP%'  ") == Convert.ToInt32(dGridForResource.Rows[i].Cells["DepartmentId"].Value))
                {
                    McLoadOn = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value);
                    i = dGridForResource.Rows.Count;

                }
            }



        }
        private void RouteCardTemp_OPs_EditeBookedFrom()
        {
            double Resourcealloted = Convert.ToDouble(dGridForResource.CurrentRow.Cells["ResourceAllocation"].Value);
            string[] Splitvalue;
            double deciValue;
            double DeptWorkingHrs;
            double a;
            DateTime BookedFrom;
            int MachineId;



            if ((dGridForResource.CurrentRow.Cells["ResourceAllocation"].Value).ToString() != "" && (dGridForResource.CurrentRow.Cells["BookedFrom"].Value).ToString() != "")
            {
                for (int i = dGridForResource.CurrentRow.Index; i <= dGridForResource.RowCount - 1; i++)
                {
                    DeptWorkingHrs = General.Retrieve_Double("Select DeptWorkingHrs from rcdepartment where Id = " + dGridForResource.Rows[i].Cells["DepartmentId"].Value + "  ");
                    a = DeptWorkingHrs * Resourcealloted;


                    if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%MC - SHOP%'  ") == Convert.ToInt32(dGridForResource.Rows[i].Cells["DepartmentId"].Value))
                    {
                        dGridForResource.Rows[i].Cells["ResourceAllocation"].Value = 1;
                        for (int j = 0; j < dGridForResource.RowCount; j++)
                        {

                            BookedFrom = Convert.ToDateTime(dGridForResource.Rows[j].Cells["BookedFrom"].Value);
                            MachineId = General.Retrieve_Id(" select RefMachineId from rc_op_ref where OP_Num = " + dGridForResource.Rows[j].Cells["OP_Num"].Value.ToString().Split('-')[1] + " and RefRCSummaryId = " + Variabl.gRCPId + "");
                            //to find first m/cing OP 
                            McStartdate_New(BookedFrom, MachineId);


                        }



                    }



                    string Value = (Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value) / a).ToString();
                    if (Value.Contains(".") == true)
                    {
                        Splitvalue = Value.Split('.');
                        deciValue = Convert.ToDouble(Value) - Convert.ToDouble(Splitvalue[0]);
                        Value = Splitvalue[0];
                        dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).AddDays(Convert.ToDouble(Value));
                        dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).AddHours(deciValue * a);
                        dGridForResource.Rows[i].Cells["NoEmpBooked"].Value = (Convert.ToDouble(Value) * Convert.ToDouble(dGridForResource.Rows[i].Cells["ResourceAllocation"].Value)) + Convert.ToDouble(dGridForResource.Rows[i].Cells["ResourceAllocation"].Value);

                    }
                    else
                    {
                        dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).AddDays(Convert.ToDouble(Value));
                        dGridForResource.Rows[i].Cells["NoEmpBooked"].Value = (Convert.ToDouble(Value) * Convert.ToDouble(dGridForResource.Rows[i].Cells["ResourceAllocation"].Value));
                    }

                }


            }


        }

        private void RouteCardTemp_OPs_Resourcecalculations()
        {
            if ((dGridForResource.CurrentRow.Cells["ResourceAllocation"].Value).ToString() != "")
            {

                double Resourcealloted = Convert.ToDouble(dGridForResource.CurrentRow.Cells["ResourceAllocation"].Value);
                string[] Splitvalue;
                double deciValue, BookedHrs;
                double DeptWorkingHrs;
                double RequiredTimeforCompletion;



                //if (dGridForResource.CurrentRow.Index == 0)
                //{
                //    dGridForResource.CurrentRow.Cells["BookedFrom"].Value = DateTime.Now;
                //}
                //else
                //{
                //    dGridForResource.CurrentRow.Cells["BookedFrom"].Value = dGridForResource.Rows[dGridForResource.CurrentRow.Index - 1].Cells["BookedTill"].Value;
                //}

                for (int i = 0; i <= dGridForResource.RowCount - 1; i++)
                {
                    DataTable dGridTable = General.Grid_to_Table(dGridForResource);

                    DeptWorkingHrs = General.Retrieve_Double("Select DeptWorkingHrs from rcdepartment where Id = " + dGridForResource.Rows[i].Cells["DepartmentId"].Value + "  ");
                    RequiredTimeforCompletion = DeptWorkingHrs * Resourcealloted;

                    //if (i != 0)
                    //{
                    //    dGridForResource.Rows[i].Cells["BookedFrom"].Value = dGridForResource.Rows[i - 1].Cells["BookedTill"].Value;
                    //}


                    //dGridForResource.Rows[i].Cells["BalanceHrs"].Value = General.Retrieve_Double("Select Sum(BalanceHrs) from PPCDaysDetails Where DepartmentId=" + dGridForResource.Rows[i].Cells["DepartmentId"].Value;

                    if ((dGridForResource.Rows[i].Cells["ResourceAllocation"].Value).ToString() == "")
                    {
                        dGridForResource.Rows[i].Cells["ResourceAllocation"].Value = Resourcealloted;
                    }

                    if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%MC - SHOP%'  ") == Convert.ToInt32(dGridForResource.Rows[i].Cells["DepartmentId"].Value))
                    {
                        dGridForResource.Rows[i].Cells["ResourceAllocation"].Value = 1;
                    }




                    //if (General.Chk_Rec_Exist("Select * from PPCDaysDetails Where DepartmentId=" + dGridForResource.Rows[i].Cells["DepartmentId"].Value) == true)
                    //{

                    if (Convert.ToDouble(dGridForResource.Rows[i].Cells["BalanceHrs"].Value) >= RequiredTimeforCompletion)
                    {
                        if (i == 0)
                            dGridForResource.Rows[i].Cells["BookedFrom"].Value = DateTime.Now;
                        else
                            dGridForResource.Rows[i].Cells["BookedFrom"].Value = dGridForResource.Rows[i - 1].Cells["BookedTill"].Value;

                        

                        

                        //dGridForResource.Rows[i].Cells["BalanceHrs"].Value = Convert.ToDouble(dGridForResource.Rows[i].Cells["BalanceHrs"].Value) - Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value);
                    }
                    //else if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%MC - SHOP%'  ") == Convert.ToInt32(dGridForResource.Rows[i].Cells["DepartmentId"].Value) &
                    //    (dGridForResource.Rows[i].Cells["MachineId"].Value.ToString().Trim() != "" & dGridForResource.Rows[i].Cells["MachineId"].Value.ToString() != "0"))
                    if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%MC - SHOP%'  ") == Convert.ToInt32(dGridForResource.Rows[i].Cells["DepartmentId"].Value))
                    {
                        //Check if the same Machine is already used in table
                        DataRow rw = dGridTable.AsEnumerable().FirstOrDefault(tt => tt.Field<string>("MachineId") == Convert.ToInt32(dGridForResource.Rows[i].Cells["MachineId"].Value).ToString());
                        if (rw != null & Convert.ToInt32(dGridForResource.Rows[i].Cells["MachineId"].Value) > 0 & rw["BookedTill"].ToString() != "")
                        {
                            if (i == 0)
                                dGridForResource.Rows[i].Cells["BookedFrom"].Value = DateTime.Now;
                            else
                                dGridForResource.Rows[i].Cells["BookedFrom"].Value=dGridForResource.Rows[i - 1].Cells["BookedTill"].Value;
                            //dGridForResource.Rows[i].Cells["BookedFrom"].Value = rw["BookedTill"];
                        }
                        DateTime OPEndTime = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).AddHours(RequiredTimeforCompletion);
                        if (General.Chk_Rec_Exist("Select * from PPCDaysDetails Where ('" + Convert.ToDateTime( dGridForResource.Rows[i].Cells["BookedFrom"].Value).ToString("yyyy/MM/dd hh:mm") + 
                            "' between BookedFrom AND BookedTill) and ('" + OPEndTime + "' between BookedFrom AND BookedTill) and MachineId=" + dGridForResource.Rows[i].Cells["MachineId"].Value.ToString())==true)
                        {
                            //dGridForResource.Rows[i].Cells["BookedFrom"].Value = General.Retrieve_Date("Select Max(BookedTill) from PPCMachineDetailes Where MachineId=" + dGridForResource.Rows[i].Cells["MachineId"].Value).ToString();
                            dGridForResource.Rows[i].Cells["BookedFrom"].Value = General.Retrieve_Date("Select Max(BookedTill) from PPCDaysDetails Where MachineId=" + dGridForResource.Rows[i].Cells["MachineId"].Value).ToString();
                        }
                    }
                    else
                    {
                        //Check if the same Department is already used in table
                        DataRow rw = dGridTable.AsEnumerable().FirstOrDefault(tt => tt.Field<string>("DepartmentId") == Convert.ToInt32(dGridForResource.Rows[i].Cells["DepartmentId"].Value).ToString());
                        if (rw != null)
                        {
                            if (i == 0)
                                dGridForResource.Rows[i].Cells["BookedFrom"].Value = DateTime.Now;
                            else
                                dGridForResource.Rows[i].Cells["BookedFrom"].Value = dGridForResource.Rows[i - 1].Cells["BookedTill"].Value;
                        }
                        else
                            dGridForResource.Rows[i].Cells["BookedFrom"].Value = General.Retrieve_Date("Select Max(BookedTill) from PPCMachineDetailes Where DepartmentId=" + dGridForResource.Rows[i].Cells["DepartmentId"].Value).ToString();
                    }
                    //}


                    //Change Booked from according to Department Work Time
                    DateTime DeptWorkFrom, DeptWorkTill;
                    DeptWorkFrom = General.Retrieve_Date("Select DepartmentWorkFrom From RCDepartment Where Id=" + dGridForResource.Rows[i].Cells["DepartmentId"].Value);
                    DeptWorkTill = General.Retrieve_Date("Select DepartmentWorkTill From RCDepartment Where Id=" + dGridForResource.Rows[i].Cells["DepartmentId"].Value);

                    if (General.Retrieve_Double("Select DeptWorkingHrs from RCDepartment Where Id=" + dGridForResource.Rows[i].Cells["DepartmentId"].Value) != 24)
                    {
                        if ((Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).TimeOfDay < DeptWorkFrom.TimeOfDay) || (Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).TimeOfDay > DeptWorkTill.TimeOfDay))
                        {
                            if(i == 0 & Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).ToString("tt") == "PM")
                            {
                                dGridForResource.Rows[i].Cells["BookedFrom"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).AddDays(1).Date;
                                dGridForResource.Rows[i].Cells["BookedFrom"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).Add(new TimeSpan(09, 00, 00));
                            }
                            else if (Convert.ToDateTime(dGridForResource.Rows[i - 1].Cells["BookedTill"].Value).ToString("tt") =="PM")
                                dGridForResource.Rows[i].Cells["BookedFrom"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).AddDays(1).Date;
                            //dGridForResource.Rows[i].Cells["BookedFrom"].Value = DateTime.Now.Date.Add(new TimeSpan(09, 00, 00));
                            dGridForResource.Rows[i].Cells["BookedFrom"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).Add(new TimeSpan(09, 00, 00));

                        }
                    }
                    //End of Change Booked from according to Department Work Time

                    if (Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).DayOfWeek == DayOfWeek.Sunday)
                    {
                        dGridForResource.Rows[i].Cells["BookedFrom"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).AddDays(1);
                    }


                    if ((dGridForResource.Rows[i].Cells["TotEstTime"].Value).ToString() != "0" && (dGridForResource.Rows[i].Cells["TotEstTime"].Value).ToString() != " ")
                    {
                        if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%VENDOR%'  ") != Convert.ToInt32(dGridForResource.Rows[i].Cells["DepartmentId"].Value))
                        {
                            if ((dGridForResource.Rows[i].Cells["TotalResource"].Value).ToString() != "0" && (dGridForResource.Rows[i].Cells["TotalResource"].Value).ToString() != " ")
                            {
                                if (RequiredTimeforCompletion <= Convert.ToDouble(dGridForResource.Rows[i].Cells["TotalResource"].Value))
                                {

                                    if (Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value) <= RequiredTimeforCompletion)
                                    {

                                        dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).AddHours(Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value) / Convert.ToDouble(dGridForResource.Rows[i].Cells["ResourceAllocation"].Value));
                                        dGridForResource.Rows[i].Cells["NoEmpBooked"].Value = dGridForResource.Rows[i].Cells["ResourceAllocation"].Value;
                                        //dGridForResource.Rows[i].Cells["OperationDays"].Value = Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value) / 24;

                                    }
                                    else
                                    {
                                        if (General.Val(dGridForResource.Rows[i].Cells["TotEstTime"].Value.ToString()) > 0 & RequiredTimeforCompletion > 0)
                                        {
                                            string Value = (Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value) / RequiredTimeforCompletion).ToString();
                                            if (Value.Contains(".") == true)
                                            {
                                                Splitvalue = Value.Split('.');
                                                deciValue = Convert.ToDouble(Value) - Convert.ToDouble(Splitvalue[0]);
                                                Value = Splitvalue[0];
                                                dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).AddDays(Convert.ToDouble(Value));
                                                dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).AddHours(deciValue * RequiredTimeforCompletion);
                                                dGridForResource.Rows[i].Cells["NoEmpBooked"].Value = (Convert.ToDouble(Value) * Convert.ToDouble(dGridForResource.Rows[i].Cells["ResourceAllocation"].Value)) + Convert.ToDouble(dGridForResource.Rows[i].Cells["ResourceAllocation"].Value);

                                            }
                                            else
                                            {
                                                dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).AddDays(Convert.ToDouble(Value));
                                                dGridForResource.Rows[i].Cells["NoEmpBooked"].Value = (Convert.ToDouble(Value) * Convert.ToDouble(dGridForResource.Rows[i].Cells["ResourceAllocation"].Value));
                                            }
                                        }

                                    }


                                }
                                else
                                {
                                    dGridForResource.Rows[i].Cells["BookedTill"].Value = dGridForResource.Rows[i].Cells["BookedFrom"].Value;
                                    dGridForResource.Rows[i].Cells["ResourceAllocation"].Value = 0;
                                    dGridForResource.Rows[i].Cells["NoEmpBooked"].Value = 0;
                                    dGridForResource.Rows[i].Cells["ResourceAllocation"].Style.BackColor = Color.IndianRed;
                                }
                            }
                            else
                            {
                                dGridForResource.Rows[i].Cells["BookedTill"].Value = dGridForResource.Rows[i].Cells["BookedFrom"].Value;
                                dGridForResource.Rows[i].Cells["ResourceAllocation"].Value = 0;
                                dGridForResource.Rows[i].Cells["NoEmpBooked"].Value = 0;
                                dGridForResource.Rows[i].Cells["ResourceAllocation"].Style.BackColor = Color.IndianRed;
                            }
                        }
                        else
                        {
                            dGridForResource.Rows[i].Cells["ResourceAllocation"].Value = 0;
                            dGridForResource.Rows[i].Cells["NoEmpBooked"].Value = 0;
                            dGridForResource.Rows[i].Cells["BookedTill"].Value = (Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).AddHours(Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value)));

                        }

                    }
                    else
                    {
                        dGridForResource.Rows[i].Cells["BookedTill"].Value = dGridForResource.Rows[i].Cells["BookedFrom"].Value;
                        dGridForResource.Rows[i].Cells["ResourceAllocation"].Value = 0;
                        dGridForResource.Rows[i].Cells["NoEmpBooked"].Value = 0;

                    }

                    //If there are any Sundays between BookedFrom and Booked Till
                    if (dGridForResource.Rows[i].Cells["BookedTill"].Value != null & dGridForResource.Rows[i].Cells["BookedFrom"].Value != null & dGridForResource.Rows[i].Cells["BookedTill"].Value.ToString() != "" & dGridForResource.Rows[i].Cells["BookedFrom"].Value.ToString() != "")
                    {
                        //dGridForResource.Rows[i].Cells["BookedFrom"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).AddDays(NoOfSundays(Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value), Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value)));
                        dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).AddDays(NoOfSundays(Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value), Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value)));

                        //if (Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value) >= a)
                        //{
                        //    dGridForResource.Rows[i].Cells["OperationDays"].Value = (Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value) - Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value)).Days;
                        //}
                    }

                    //If BookecTill is grater than closing hrs of department
                    if (General.Retrieve_Double("Select DeptWorkingHrs from RCDepartment Where Id=" + dGridForResource.Rows[i].Cells["DepartmentId"].Value) != 24)
                    {
                        if ((Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).TimeOfDay > DeptWorkFrom.TimeOfDay) & (Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).TimeOfDay > DeptWorkTill.TimeOfDay))
                        {
                            //if (Convert.ToDateTime(dGridForResource.Rows[i - 1].Cells["BookedTill"].Value).ToString("tt") == "PM")
                            TimeSpan Diff = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).TimeOfDay.Subtract(Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).TimeOfDay);
                            dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).AddDays(1).Date;
                            //dGridForResource.Rows[i].Cells["BookedFrom"].Value = DateTime.Now.Date.Add(new TimeSpan(09, 00, 00));
                            dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).Add(new TimeSpan(09,00,00));

                        }
                    }
                    //End of If BookecTill is grater than closing hrs of department


                    dGridForResource.Rows[i].Cells["OperationDays"].Value = ((Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value) - Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value)).TotalHours / 24).ToString("0.00");
                }
            }


        }

        private void Adding_RouteCardTemp_OPs()
        {
            DataTable OPTable = General.Get_DBRec_Details("select RefDepartment,OP_Num,RefMachineId,Operation from rc_op_ref where RefRCSummaryId = " + Variabl.gRoutecardTempid + "");
            if (OPTable.Rows.Count == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Route Card Template does not exists for this part. Please create and try again!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }

            while (dGridForResource.Rows.Count > 0)
            {
                dGridForResource.Rows.Remove(dGridForResource.Rows[0]);
            }
            //dGridForResource.DataSource = null;
            Variabl.PartsQty = General.Val(txtPartsQty.Text);
            DataTable GridOPtable = General.Grid_to_Table(dGridForResource);
            for (int i = 0; i < OPTable.Rows.Count; i++)
            {

                DataRow dRow = GridOPtable.NewRow();
                dRow["OP_Num"] = "OP-" + OPTable.Rows[i]["OP_Num"];
                dRow["Department"] = General.Retrieve_Name("Select Department from rcdepartment where Id = " + OPTable.Rows[i]["RefDepartment"] + " ");
                dRow["Operation"] = OPTable.Rows[i]["Operation"];
                dRow["DepartmentId"] = OPTable.Rows[i]["RefDepartment"];

                if (dRow["Department"].ToString().Contains("MC - SHOP") == true)
                {
                    string NC_Summary_MachineId = General.Retrieve_Name("Select Mc_Num from NC_Summary_Header Where OP_Num_Start=" + OPTable.Rows[i]["OP_Num"]);
                    string MachineName = NC_Summary_MachineId.Replace("V", "").Replace("_", "-");
                    if (MachineName.Trim() == "")
                        dRow["MachineId"] = 0;
                    else
                        dRow["MachineId"] = General.Retrieve_Id("Select MachId from Machine Where MachineSerialNumber='" + MachineName + "'");   //OPTable.Rows[i]["RefMachineId"];

                    dRow["MachineName"] = MachineName; // General.Retrieve_Name("Select MachineSerialNumber from Machine where MachId = "+ OPTable.Rows[i]["RefMachineId"]+"");
                }

                double Tot_DP_Time_in_Mins;
                double Tot_Time_in_Hrs;
                double TOT_FilnalTime_in_Hrs;



                int RCTemplateId = Variabl.gRoutecardTempid;
                //General.Retrieve_Id("Select Id from RC_Summary Where ItemId = " + Variabl.gPartIdforRoutCardPlanning);
                double DeptWorkingHrs = General.Retrieve_Double("Select TotalAvailableResources from rcdepartment where Id = " + OPTable.Rows[i]["RefDepartment"] + "  ");
                double Factor = General.Retrieve_Double("Select Factor from rcdepartment where Id = " + OPTable.Rows[i]["RefDepartment"] + "  ");

                if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%CMM%'  ") == Convert.ToInt32(OPTable.Rows[i]["RefDepartment"]))
                {
                    Tot_DP_Time_in_Mins = General.Retrieve_Double("Select (TotEstTime/CMMNestingQTY)  from RC_Op_Ref Where OP_Num = " + OPTable.Rows[i]["OP_Num"] + " and  RefDepartment = " + OPTable.Rows[i]["RefDepartment"] + " and RefRCSummaryId = " + RCTemplateId);
                }
                else if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%VENDOR%'  ") == Convert.ToInt32(OPTable.Rows[i]["RefDepartment"]))
                {
                    double Tot_DP_Time_in_Days = General.Retrieve_Double("Select EstLeadDays from RC_Op_Ref Where  OP_Num = " + OPTable.Rows[i]["OP_Num"] + " and RefDepartment = " + OPTable.Rows[i]["RefDepartment"] + " and RefRCSummaryId = " + RCTemplateId);
                    Tot_DP_Time_in_Mins = Tot_DP_Time_in_Days * 1440;
                }
                else
                {
                    Tot_DP_Time_in_Mins = General.Retrieve_Double("Select TotEstTime from RC_Op_Ref Where OP_Num = " + OPTable.Rows[i]["OP_Num"] + " and  RefDepartment = " + OPTable.Rows[i]["RefDepartment"] + " and RefRCSummaryId = " + RCTemplateId);
                }
                if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%VENDOR%'  ") == Convert.ToInt32(OPTable.Rows[i]["RefDepartment"]))
                {
                    Tot_Time_in_Hrs = Convert.ToDouble((Tot_DP_Time_in_Mins) / 60);
                    //TOT_FilnalTime_in_Hrs = Math.Ceiling(Tot_Time_in_Hrs + (Tot_Time_in_Hrs * Factor));
                    TOT_FilnalTime_in_Hrs = Tot_Time_in_Hrs + (Tot_Time_in_Hrs * Factor);
                    DeptWorkingHrs = TOT_FilnalTime_in_Hrs;

                }
                else
                {
                    Tot_Time_in_Hrs = Convert.ToDouble((Tot_DP_Time_in_Mins * Variabl.PartsQty) / 60);
                    //TOT_FilnalTime_in_Hrs = Math.Ceiling(Tot_Time_in_Hrs + (Tot_Time_in_Hrs * Factor));
                    TOT_FilnalTime_in_Hrs = Tot_Time_in_Hrs + (Tot_Time_in_Hrs * Factor);

                }
                dRow["EstimatedTimeInMins"] = Tot_DP_Time_in_Mins;
                dRow["TotEstTime"] = TOT_FilnalTime_in_Hrs.ToString("0.00");
                dRow["TotalResource"] = DeptWorkingHrs;
                dRow["ResourceAllocation"] = 1;

                if (i > 0)
                {
                    var LastBalanceHrs = (from row in GridOPtable.AsEnumerable()
                                          where row.Field<string>("DepartmentId") == Convert.ToString(dRow["DepartmentId"])
                                          //row.Field<DateTime>("BookedFrom") >= DateTime.Now &
                                          //row.Field<DateTime>("BookedTill") <= DateTime.Now
                                          select row.Field<string>("BalanceHrs")).Min();
                    if (string.IsNullOrEmpty(LastBalanceHrs))
                    {
                        if (General.Chk_Rec_Exist("Select BalanceHrs from PPCDaysDetails Where DepartmentId=" + dRow["DepartmentId"]) == true)
                            dRow["BalanceHrs"] = General.Retrieve_Double("Select Min(BalanceHrs) from PPCDaysDetails Where DepartmentId=" + dRow["DepartmentId"]).ToString("0.00");
                        //" & BookedTill<=" + Convert.ToDateTime(dRow["BookedTill"]).ToString("0.00");
                        else
                            dRow["BalanceHrs"] = DeptWorkingHrs.ToString("0.00"); ;
                    }
                    else
                        dRow["BalanceHrs"] = (General.Val(LastBalanceHrs) - Convert.ToDouble(dRow["TotEstTime"])).ToString("0.00"); 
                }
                else if (i == 0)
                {
                    if (General.Chk_Rec_Exist("Select BalanceHrs from PPCDaysDetails Where DepartmentId=" + dRow["DepartmentId"]) == true)
                        dRow["BalanceHrs"] = General.Retrieve_Double("Select Min(BalanceHrs) from PPCDaysDetails Where DepartmentId=" + dRow["DepartmentId"]).ToString("0.00");
                    //" & BookedFrom>=" + Convert.ToDateTime(dRow["BookedFrom"]) + " & BookedTill<=" + Convert.ToDateTime(dRow["BookedTill"])).ToString("0.00");
                    else
                        dRow["BalanceHrs"] = DeptWorkingHrs.ToString("0.00"); 
                }


                GridOPtable.Rows.Add(dRow);
            }
            dGridForResource.DataSource = GridOPtable;

        }

        private void McDays()
        {
          
            int a = 0;
            int i = 0;
            int ActualMcDays = 0;
            a = dGridPrimaryMCDetails.Rows.Count - 1;
            if (dGridAddOnMCDetails.Rows.Count > 0)
            {
                i = dGridAddOnMCDetails.Rows.Count - 1;

                
                if (i >= a)
                {

                    ActualMcDays = ((Convert.ToDateTime(dGridAddOnMCDetails.Rows[i].Cells["AddOnMcEndsOn"].Value).Date - (Convert.ToDateTime(dGridPrimaryMCDetails.Rows[0].Cells["PrimaryMcLoadsOn"].Value).Date)).Days);
                    
                    EndMcdate = Convert.ToDateTime(dGridAddOnMCDetails.Rows[i].Cells["AddOnMcEndsOn"].Value);

                }
                else if (i < a)
                {
                   

                    ActualMcDays = ((Convert.ToDateTime(dGridPrimaryMCDetails.Rows[a].Cells["PrimaryMcEndsOn"].Value).Date - (Convert.ToDateTime(dGridPrimaryMCDetails.Rows[0].Cells["PrimaryMcLoadsOn"].Value).Date)).Days);
                    
                    EndMcdate = Convert.ToDateTime(dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcEndsOn"].Value);
                }
            }
            else
            {
               
                ActualMcDays = ((Convert.ToDateTime(dGridPrimaryMCDetails.Rows[a].Cells["PrimaryMcEndsOn"].Value).Date - (Convert.ToDateTime(dGridPrimaryMCDetails.Rows[0].Cells["PrimaryMcLoadsOn"].Value).Date)).Days);

                EndMcdate = Convert.ToDateTime(dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcEndsOn"].Value);
            }
            if (ActualMcDays != 0)
            {
                txtMCDays.Text = ActualMcDays.ToString();
            }
            else
            {
                txtMCDays.Text = 1.ToString();
            }
            dtpMC.Value = EndMcdate;

            //DataTable Table = General.Grid_to_Table(dGridForResource);
            //DataRow dRow;
            //dRow = Table.NewRow();
            
            //dRow["Department"] = "MC - SHOP";
            //dRow["DepartmentId"] = General.Retrieve_Id("select Id from rcdepartment where Department = 'MC - SHOP' ");
            //dRow["OperationDays"]= ActualMcDays;
            //dRow["NoEmpBooked"] = 0;
            //dRow["BookedFrom"] = (Convert.ToDateTime(dGridPrimaryMCDetails.Rows[0].Cells["PrimaryMcLoadsOn"].Value));
            //dRow["BookedTill"] = (Convert.ToDateTime(dGridPrimaryMCDetails.Rows[0].Cells["PrimaryMcLoadsOn"].Value)).AddDays(ActualMcDays);
            //Table.Rows.Add(dRow);
            //dGridForResource.DataSource = Table;
        }
        private void Emp_Calu_for_Inspection()
        {
            if (txtStOneEmp.Text != "" && txtStgTwoEmp.Text != "" && txtStgThreeEmp.Text != "")
            {
         
                double QCEmp = General.Retrieve_Double("select (select AvailableResources from ppcconfiguration where Department ='QC') - sum(NoEmpBooked) from ppcresourcestracker where Department ='QC' and BookedTill <= '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' ") - (Convert.ToDouble(txtStOneEmp.Text) + Convert.ToDouble(txtStgTwoEmp.Text) + Convert.ToDouble(txtStgThreeEmp.Text));
                lblSt1.Text = QCEmp.ToString();
                lblSt2.Text = QCEmp.ToString();
                lblSt3.Text = QCEmp.ToString();
            }
        }
       

        private void txtDPEmp_TextChanged(object sender, EventArgs e)
        {
            if(Convert.ToDouble(txtDPEmp.Text) > Convert.ToDouble(lblDp.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Employes Assigned should not be more than " + lblDp.Text, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }
            else
            {
                load_days_details();
            }

        }

        private void txtStOneEmp_TextChanged(object sender, EventArgs e)
        {

            if (Convert.ToDouble(txtStOneEmp.Text) > Convert.ToDouble(lblSt1.Text) )
            {
                MessageBox.Show(Form.ActiveForm, "Employes Assigned should not be more than " + lblSt1.Text, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }
            else
            {
                load_days_details();
                Emp_Calu_for_Inspection();
            }
        }

        private void txtCMMEmp_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToDouble(txtCMMEmp.Text) > Convert.ToDouble(lblCmm.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Employes Assigned should not be more than " + lblCmm.Text, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }
            else
            {
                load_days_details();
                
            }
        }

        private void txtStgTwoEmp_TextChanged(object sender, EventArgs e)
        {

            if (Convert.ToDouble(txtStgTwoEmp.Text) > Convert.ToDouble(lblSt2.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Employes Assigned should not be more than " + lblSt2.Text, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }
            else
            {
                load_days_details();
                Emp_Calu_for_Inspection();
            }
        }

        private void txtStgThreeEmp_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToDouble(txtStgThreeEmp.Text) > Convert.ToDouble(lblSt3.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Employes Assigned should not be more than " + lblSt3.Text, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }
            else
            {
                load_days_details();
                Emp_Calu_for_Inspection();
            }
        }

        private void txtSlno_TextChanged(object sender, EventArgs e)
        {
            System.Text.StringBuilder CustomerAssemblyNo = new System.Text.StringBuilder();
            double PartQty = 0;
            if (txtSlno.Text != "" && txtSlno.Text != null && (txtPartsQty.Text).ToString() != "")
            {
                int i = 0;
                
                if (txtSlno.Text != "" && txtSlno.Text != null)
                {
                    for (PartQty = Convert.ToDouble(txtPartsQty.Text); PartQty > 0; PartQty--)
                    {
                        int Slno = Convert.ToInt32(txtSlno.Text) + i;
                        CustomerAssemblyNo.Append(Slno + ",");
                        i++;
                    }
                    txtCustomerAssemblyNo.Text = CustomerAssemblyNo.ToString();
                }

            }

        }
        public int NoOfSundays(DateTime StartDate, DateTime EndDate)
        {
            int SunCount = 0;
            if (StartDate < EndDate)
            {
                int a = 0;
                TimeSpan St_End_daysDiff = (EndDate - StartDate);
                double Tdays = St_End_daysDiff.TotalDays;
                for (int i = 0; i < Tdays; i++) 
                {
                    
                    DateTime currentDate = StartDate.AddDays(a++);
                    if(currentDate.DayOfWeek == DayOfWeek.Sunday)
                    {
                        SunCount++;
                    }

                }
                EndDate = EndDate.AddDays(SunCount);
                if (EndDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    SunCount = SunCount + 1;
                }
            }
            else if(StartDate == EndDate)
            {
                SunCount = 0;
            }
            return SunCount;
        }

        private void chkManualEDC_CheckedChanged(object sender, EventArgs e)
        {
            if (chkManualEDC.Checked == true)
            {
                dGridPrimaryMCDetails.Columns["PrimaryMcLoad"].ReadOnly = false;
                dGridAddOnMCDetails.Columns["AddOnMcLoad"].ReadOnly = false;
            }
            else
            {
                dGridPrimaryMCDetails.Columns["PrimaryMcLoad"].ReadOnly = true;
                dGridAddOnMCDetails.Columns["AddOnMcLoad"].ReadOnly = true;
            }

        }

        private void newWorkOrder_Generation()
        {
            string WorkOrderNo = "";
            string Slno = "";
            string tmpyear = "";
            string CustCode = "";
            int ItemId = 0;
            string CompRefCode = "";
            //Dim i As Integer
            //Dim j As Integer
            string tmp = "";
            int tmp1 = 0;
            string OPCode = "";
            string nt = "";
            string Ref = "";
            string cmpref = "";
            string[] strWoNo ;
            string WorkOrderNoFromMfg = "";
            string SLNO2 = "";
            string SlWo;
            int InvId;
            int RMItemId;
            int ForPartId;
            string batchno;
            string ItemSlNo = "";


            //if (new_flag == false)
            
                WorkOrderNo = General.Retrieve_Name("Select WONO from scnlabsub where SCNLabId =(Select Max(SCNLabId) from scnlabsub where WONO<>'' and WONO <> 0 ) And SlNo = (select Max(SlNo) from scnlabsub where WONo <> '' and WONO<> 0 And SCNLabId =(select Max(SCNLabId) from scnlabsub where WONO<>'' and  WONO<> 0) )");
            if (WorkOrderNo != "")
                {
                if (WorkOrderNo.Contains("(") == true)
                {
                    strWoNo = WorkOrderNo.Split('(');
                    SlWo = strWoNo[0];

                }
                else
                {
                    strWoNo = WorkOrderNo.Split('-');
                    SlWo = strWoNo[0];

                }
                Slno = (Convert.ToDouble(SlWo) + 1).ToString();
                }
                else
                {
                    Slno = "1";
                }

            //WorkOrderNoFromMfg = General.Retrieve_Name("Select WONO from ProdnIWOIssSub where DcId =(select Max(DcId) from ProdnIWOIssSub where WONO<>'') And SlNo=(select Max(SlNo) from ProdnIWOIssSub where WONo <> '' And DcId =(select Max(DcId) from ProdnIWOIssSub where WONO<>''))");
            //WorkOrderNoFromMfg = General.Retrieve_Name("Select WONO from PurchaseSub where InvId =(select Max(InvId) from PurchaseSub where WONO<>'') And SlNo=(select Max(SlNo) from PurchaseSub where WONo <> '' And InvId =(select Max(InvId) from PurchaseSub where WONO<>''))");
           int RCId = General.Retrieve_Id("select max(RCPId) from productionplanning");
            WorkOrderNoFromMfg = General.Retrieve_Name("select PPCS.FTWoNo from productionplanningsub PPCS, productionplanning PPC where PPCS.RCPId = " + RCId + "  and PPCS.SlNo = (select max(SlNo) from productionplanningsub where RCPId ="+ RCId + " and FTWoNo <> '' and FTWoNo is not Null  ) and PPC.TypeOfPPC = 1");

            if (WorkOrderNoFromMfg != "")
                {

                if(WorkOrderNoFromMfg.Contains("(") == true )
                {
                    strWoNo = WorkOrderNoFromMfg.Split('(');
                    SlWo = strWoNo[0];

                }
                else
                {
                    strWoNo = WorkOrderNoFromMfg.Split('-');
                    SlWo = strWoNo[0];

                }
                //SlWo = strWoNo.Substring(4, 5);
                //SlWo = Convert.ToDouble();
                SLNO2 = (Convert.ToDouble(SlWo) + 1).ToString();

                }
                else
                {
                    SLNO2 = "1";
                }

                if (Convert.ToDouble(Slno) < Convert.ToDouble(SLNO2))
                {
                    Slno = SLNO2;
                }
               else
                {
                    //int DcId = General.Retrieve_Id("Select Max(DcId) from DcIncomingSub");
                //WorkOrderNo = General.Retrieve_Name("Select WONO from DcIncomingSub where DcId = " + Convert.ToInt32(txtDcId.Text) + " And SlNo=(select Max(SlNo) from DcIncomingSub where WONo <> '' And DcId =" + Convert.ToInt32(txtDcId.Text) + " )");
                WorkOrderNo = General.Retrieve_Name("Select WONO from scnlabsub where SCNLabId =(Select Max(SCNLabId) from scnlabsub where WONO<>'' and WONO <> 0 ) And SlNo = (select Max(SlNo) from scnlabsub where WONo <> '' and WONO<> 0 And SCNLabId =(select Max(SCNLabId) from scnlabsub where WONO<>'' and  WONO<> 0) )");
                //if (WorkOrderNo != "")
                //{
                if (WorkOrderNo.Contains("(") == true)
                {
                    strWoNo = WorkOrderNo.Split('(');
                    SlWo = strWoNo[0];

                }
                else
                {
                    strWoNo = WorkOrderNo.Split('-');
                    SlWo = strWoNo[0];

                }

                Slno = (Convert.ToDouble(SlWo) + 1).ToString();

                    //}
                }
           if(dGridDetails.CurrentRow.Cells["WONo"].Value.ToString() == "" )
            {
                //tmp = (dGridDetails.CurrentRow.Cells["SlNo"].Value).ToString();
                tmp = (dGridDetails.CurrentRow.Index + 1).ToString();
                tmpyear = ((Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Substring(Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Length - 2))).ToString();
                CompRefCode = General.Retrieve_Name("select CompRefNo from Item where ItemId =" + Variabl.gPartIdforRoutCardPlanning);
                //string woro = Slno;
                string woro = (Slno + "(" + tmp + ")" + "-" + tmpyear + CompRefCode).ToString();
                dGridDetails.CurrentRow.Cells["WONo"].Value = woro;
            }
            
           

            //string SearchedItemCode = "";
            //for (int i = 0; i < dGridDetails.Rows.Count; i++)
            //{
            //    RMItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);

            //    int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
            //    if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + RMItemId) == CatgoryIdForRM)
            //    {



            //        string CurrentItemCode = "";
            //        int count = 0;
            //        //int TestPos = 0;
            //        //tmpyear = Right(clsobj.get_FinYear(Date) + 1, 2)

            //        // tmpyear = Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Substring(Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Length - 2);
            //        CurrentItemCode = dGridDetails.Rows[i].Cells["ItemCode"].Value.ToString() + dGridDetails.Rows[i].Cells["ForPartNo"].Value.ToString();
            //        if (SearchedItemCode.IndexOf(CurrentItemCode) + 1 < 1)
            //        {
            //            SearchedItemCode = SearchedItemCode + CurrentItemCode + ",";
            //            for (int j = 0; j < dGridDetails.Rows.Count; j++)
            //            {
            //                if (CurrentItemCode == (dGridDetails.Rows[j].Cells["ItemCode"].Value.ToString() + dGridDetails.Rows[j].Cells["ForPartNo"].Value.ToString()))
            //                {
            //                    count = count + 1;
            //                }
            //            }

            //            for (int k = 0; k < dGridDetails.Rows.Count; k++)
            //            {

            //                InvId = (Convert.ToInt32(txtInvId.Text));
            //                RMItemId = Convert.ToInt32(dGridDetails.Rows[k].Cells["ItemId"].Value);
            //                ForPartId = Convert.ToInt32(dGridDetails.Rows[k].Cells["ForPartId"].Value);
            //                batchno = (dGridDetails.Rows[k].Cells["BatchNo"].Value).ToString();



            //                int InwardInspectionId = General.Retrieve_Id("select InwardInspectionId from PurchaseSub where ItemId = " + RMItemId + " and  InvId = " + InvId + " and ForPartId = " + ForPartId + " and BatchNo = '" + batchno + "'  ");
            //                if (InwardInspectionId > 0 && dGridDetails.Rows[k].Cells["WONo"].Value.ToString() == "")
            //                {

            //                    if (count > 1)
            //                    {
            //                        if (CurrentItemCode == (dGridDetails.Rows[k].Cells["ItemCode"].Value.ToString() + dGridDetails.Rows[k].Cells["ForPartNo"].Value.ToString()))
            //                        {


            //                            tmp = tmp + 1;
            //                            dGridDetails.Rows[k].Cells["ItemSlNo"].Value = Slno + "(" + tmp + ")";




            //                        }
            //                    }
            //                    else
            //                    {
            //                        if (CurrentItemCode == (dGridDetails.Rows[k].Cells["ItemCode"].Value.ToString() + dGridDetails.Rows[k].Cells["ForPartNo"].Value.ToString()))
            //                        {
            //                            //tmp = tmp + 1;
            //                            dGridDetails.Rows[k].Cells["ItemSlNo"].Value = Slno;


            //                        }
            //                    }
            //                }
            //            }
            //        }
            //    }

            //}

            //for (int i = 0; i < dGridDetails.Rows.Count; i++)
            //{
            //    RMItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);

            //    int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
            //    if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + RMItemId) == CatgoryIdForRM)
            //    {
            //        ItemId = General.Retrieve_Id("select ItemId from Item where ItemCode='" + dGridDetails.Rows[i].Cells["ForPartNo"].Value + "'");
            //        CustCode = General.Retrieve_Name("select CustReff from Customer where CustId =" + cmbCustomer.SelectedValue + "");
            //        //CompRefCode = General.Retrieve_Name("select CompRefCode from ItemSub where ItemId =" + ItemId + " and NameId = " + cmbCustId.SelectedValue + " And ClassId=1");
            //        CompRefCode = General.Retrieve_Name("select CompRefNo from Item where ItemId =" + ItemId);
            //        //OPCode = General.Retrieve_Name("select OPCode from operations where OPNo = " + CmbOperations.SelectedValue + "");



            //        //int PurchaseQuoteId = General.Retrieve_Id("Select QuoteId from purchposub PS,purchpo P Where P.POId = PS.POId  and  P.PONo = " + cmbPONo.Text);
            //        //int RefEnquiryId = General.Retrieve_Id("Select RefEnquiryId from PurchaseRFQ Where RfqId = (Select RfqId from PurchaseQuote Where QuoteId = " + PurchaseQuoteId +")");
            //        //int CustId = General.Retrieve_Id("Select CustId from EnquirySales Where EnquiryId = " + RefEnquiryId);
            //        //ItemId = General.Retrieve_Id("select ItemId from Item where ItemCode='" + dGridDetails.Rows[i].Cells["ForPartNo"].Value + "'");
            //        //CustCode = General.Retrieve_Name("select CustReff from Customer where CustId =" + cmbCustomer.SelectedValue + "");
            //        ////CompRefCode = General.Retrieve_Name("select CompRefCode from ItemSub where ItemId =" + ItemId + " and NameId = " + cmbCustId.SelectedValue + " And ClassId=1");
            //        //CompRefCode = General.Retrieve_Name("select CompRefCode from ItemSub where ItemId =" + ItemId + " and NameId = " + CustId + " And ClassId=1");
            //        ////OPCode = General.Retrieve_Name("select OPCode from operations where OPNo = " + CmbOperations.SelectedValue + "");
            //        tmpyear = (Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Substring(Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Length - 2));
            //        if (CompRefCode == null)
            //        {

            //            MessageBox.Show(Form.ActiveForm, "In order to generate Work Order No. please Assign Customer for This Item. For that Go to Item Master And Assign. ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //            return;


            //        }


            //        else if (WorkOrderNo == "ConcRW")
            //        {
            //            dGridDetails.Rows[i].Cells["WONo"].Value = dGridDetails.Rows[i].Cells["ItemSlNo"].Value + "-" + tmpyear + CompRefCode + "(RW)";
            //        }
            //        else
            //        {
            //            InvId = (Convert.ToInt32(dGridPrimaryMCDetails.CurrentRow.Cells["DCId"].Value));
            //            RMItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
            //            ForPartId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ForPartId"].Value);
            //            batchno = (dGridDetails.Rows[i].Cells["BatchNo"].Value).ToString();



            //            int InwardInspectionId = General.Retrieve_Id("select InwardInspectionId from PurchaseSub where ItemId = " + RMItemId + " and  InvId = " + InvId + " and ForPartId = " + ForPartId + " and BatchNo = '" + batchno + "'  ");
            //            if (InwardInspectionId > 0 && dGridDetails.Rows[i].Cells["WONo"].Value.ToString() == "")
            //            {
            //                dGridDetails.Rows[i].Cells["WONo"].Value = dGridDetails.Rows[i].Cells["ItemSlNo"].Value + "-" + tmpyear + CompRefCode;
            //            }




            //        }



            //        if ((dGridDetails.Rows[i].Cells["BatchNo"].Value).ToString() == "")
            //        {
            //            dGridDetails.Rows[i].Cells["BatchNo"].Value = "NO TRACE";
            //        }

            //        //Ref = General.Retrieve_Name("select CustReff from Customer where CustId =" + cmbCustId.SelectedValue + "");
            //        Ref = General.Retrieve_Name("select CustReff from Customer where CustId = " + Variabl.gCustIdforRoutCardPlanning + "");
            //        //cmpref = CompRefCode.Substring(CompRefCode.Length - 4);


            //    }

            //}

        }
        private void dGridDetails_Click(object sender, EventArgs e)
        {
            if (dGridDetails.Rows.Count > 0)
            {
                if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["GenerateWoRo"])
                {
                    newWorkOrder_Generation();
                }
            }
        }

        private void txtDPEmp_Click(object sender, EventArgs e)
        {
            Variabl.McDateTime = dtpMC.Value;
            Variabl.CustReqDate = dtpCustReqDate.Value;
            frmResourceAllocation chfrmResourceAllocation = new frmResourceAllocation();
            chfrmResourceAllocation.ShowDialog();

        }



        private void btnAddRow_Click(object sender, EventArgs e)
        {

            Variabl.gBookedFrom = Convert.ToDateTime(dGridDetails.CurrentRow.Cells["BookedFrom"].Value); 
            Variabl.gBookedtill = Convert.ToDateTime(dGridDetails.CurrentRow.Cells["BookedTill"].Value);
            Variabl.NestingQty = General.Val(txtNestingQty.Text);
            Variabl.PartsQty = General.Val(txtPartsQty.Text);
            if (dGridForResource.Rows.Count > 0)
            {
                if (dGridForResource.CurrentRow.Cells["BookedTill"].Value.ToString() != "")
                {

                    Variabl.gBookedtill = Convert.ToDateTime(dGridForResource.Rows[dGridForResource.Rows.Count - 1].Cells["BookedTill"].Value);
                    
                    if (Variabl.CustReqDate > Variabl.gBookedtill)
                    {
                        Add_update_row = true;
                        chfrmResourceAllocation.StartPosition = FormStartPosition.CenterParent;
                        chfrmResourceAllocation.ShowDialog();
                        Add_Or_Update_Row_Grid((DataTable)dGridForResource.DataSource);

                    }
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "Cutomer required Date is less,To start the next operation ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        return;
                    }

                }
            }
        }
        protected internal void Add_Or_Update_Row_Grid(DataTable Resourcedata)
        {
           
            DataRow dRow;
            DataColumnCollection columns = Resourcedata.Columns;
            dRow = Resourcedata.Rows[Variabl.gGridSlNo];
            TimeSpan value_afteradding_MC;
            TimeSpan Min;
            //if(Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedTill"].Value) >= chfrmResourceAllocation.maxMachineTime)
            //{
            //    value_afteradding_MC = Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedTill"].Value).Subtract(chfrmResourceAllocation.maxMachineTime) ;
            //    dGridForResource.CurrentRow.Cells["BookedTill"].Value  = Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedTill"].Value).Subtract(value_afteradding_MC);

            //}
            //else
            //{
            //    value_afteradding_MC = chfrmResourceAllocation.maxMachineTime.Subtract(Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedTill"].Value));
            //    dGridForResource.CurrentRow.Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedTill"].Value).Add(value_afteradding_MC);

            //}
            dGridForResource.CurrentRow.Cells["BookedTill"].Value = chfrmResourceAllocation.maxMachineTime;
            //Min = (Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedTill"].Value).Subtract(chfrmResourceAllocation.maxMachineTime));
            dGridForResource.CurrentRow.Cells["MachineId"].Value = chfrmResourceAllocation.Machineid;
            dGridForResource.CurrentRow.Cells["MachineName"].Value = chfrmResourceAllocation.MachineName;
            Min = Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedTill"].Value).Subtract(Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedFrom"].Value));
            dGridForResource.CurrentRow.Cells["OperationDays"].Value = Min.TotalDays;

            for (int i = dGridForResource.CurrentRow.Index + 1; i< dGridForResource.RowCount; i++)
            {
                int Sunday = NoOfSundays(Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value), Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value));
                Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).AddDays(Sunday == 0?0:(-Sunday));

                Min = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).Subtract(Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value));

                dGridForResource.Rows[i].Cells["BookedFrom"].Value = Convert.ToDateTime(dGridForResource.Rows[i-1].Cells["BookedTill"].Value);
               
                dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).Add(Min );
                dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).AddDays(NoOfSundays(Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value), Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value)));

                Min = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).Subtract(Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value));
                dGridForResource.Rows[i].Cells["OperationDays"].Value = Min.TotalDays;

            }
            //if (columns.Contains("Department") == false)
            //{
            //    Resourcedata.Columns.Add("Department");
            //    Resourcedata.Columns.Add("DepartmentId");
            //    Resourcedata.Columns.Add("NoEmpBooked");
            //    Resourcedata.Columns.Add("BookedFrom");
            //    Resourcedata.Columns.Add("BookedTill");
            //    Resourcedata.Columns.Add("OperationDays");
            //}
            //dRow["Department"] = General.Retrieve_Name("select Department from rcdepartment where Id = " + chfrmResourceAllocation.DepId + " ");
            //dRow["DepartmentId"] = chfrmResourceAllocation.DepId;
            //dRow["NoEmpBooked"] = chfrmResourceAllocation.TotEmp;
            //dRow["BookedFrom"] = chfrmResourceAllocation.BookedFrom;
            //dRow["BookedTill"] = chfrmResourceAllocation.BookedTill;
            //dRow["OperationDays"] = (chfrmResourceAllocation.BookedTill - chfrmResourceAllocation.BookedFrom).Days;
            //if (Add_update_row == true)
            //{
            //    Resourcedata.Rows.Add(dRow);
            //}

            //dGridForResource.DataSource = Resourcedata;

        }

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            Variabl.McDateTime = dtpMC.Value;
            Variabl.CustReqDate = dtpCustReqDate.Value;
            Variabl.NestingQty = General.Val(txtNestingQty.Text);
            Variabl.PartsQty = General.Val(txtPartsQty.Text);
            Variabl.gBookedFrom = Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedFrom"].Value);
            Variabl.gBookedtill = Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedTill"].Value);
            //Variabl.gMachineId = Convert.ToInt32(dGridForResource.CurrentRow.Cells["MachineId"].Value);
            Variabl.gOPNO = Convert.ToInt32(dGridForResource.CurrentRow.Cells["OP_Num"].Value.ToString().Split('-')[1]);
            Variabl.gTotalEstTime = Convert.ToDouble(dGridForResource.CurrentRow.Cells["TotEstTime"].Value);

            


            if (dGridForResource.Rows.Count > 0)
            {
                if (dGridForResource.CurrentRow.Cells["BookedFrom"].Value.ToString() != "")
                {
                    //Variabl.gBookedtill = Convert.ToDateTime(dGridForResource.Rows[dGridForResource.CurrentRow.Index].Cells["BookedFrom"].Value);
                    Variabl.gDepId = Convert.ToInt32(dGridForResource.Rows[dGridForResource.CurrentRow.Index].Cells["DepartmentId"].Value);

                    if (Variabl.CustReqDate > Variabl.gBookedtill)
                    {
                        Variabl.Add_update_row = false;
                        chfrmResourceAllocation.StartPosition = FormStartPosition.CenterParent;
                        chfrmResourceAllocation.ShowDialog();
                        Add_Or_Update_Row_Grid((DataTable)dGridForResource.DataSource);

                    }
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "Customer required Date is less,To start the next operation ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        return;
                    }

                }
            }
        }

        private void dGridForResource_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dGridForResource.Columns["ResourceAllocation"].Index)
            {
                
                //#######################################################
                if ((dGridForResource.CurrentRow.Cells["ResourceAllocation"].Value).ToString() != "")
                {

                    double Resourcealloted = Convert.ToDouble(dGridForResource.CurrentRow.Cells["ResourceAllocation"].Value);
                    string[] Splitvalue;
                    double deciValue;
                    double DeptWorkingHrs;
                    double ReqdTimeToFinish;

                   
                    if (dGridForResource.CurrentRow.Index == 0)
                    {
                        dGridForResource.CurrentRow.Cells["BookedFrom"].Value = DateTime.Now;

                    }
                    else
                    {
                        dGridForResource.CurrentRow.Cells["BookedFrom"].Value = dGridForResource.Rows[dGridForResource.CurrentRow.Index - 1].Cells["BookedTill"].Value;
                    }

                    for (int i = dGridForResource.CurrentRow.Index; i <= dGridForResource.RowCount - 1; i++)
                    {

                        DeptWorkingHrs = General.Retrieve_Double("Select DeptWorkingHrs from rcdepartment where Id = " + dGridForResource.Rows[i].Cells["DepartmentId"].Value + "  ");
                        ReqdTimeToFinish = DeptWorkingHrs * Resourcealloted;

                        if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%MC - SHOP%'  ") != Convert.ToInt32(dGridForResource.Rows[i].Cells["DepartmentId"].Value) &
                            (dGridForResource.Rows[i].Cells["MachineId"].Value.ToString().Trim() != "" & dGridForResource.Rows[i].Cells["MachineId"].Value.ToString() != "0"))
                        {
                            dGridForResource.Rows[i].Cells["BookedFrom"].Value = General.Retrieve_Date("Select Max(BookedTill) from PPCMachineDetailes Where MachineId=" + dGridForResource.Rows[i].Cells["MachineId"].Value).ToString();
                        }
                        else if (Convert.ToDouble(dGridForResource.Rows[i].Cells["BalanceHrs"].Value) >= Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value))
                        {
                            if (i == 0)
                                dGridForResource.Rows[i].Cells["BookedFrom"].Value = DateTime.Now;
                            else
                                dGridForResource.Rows[i].Cells["BookedFrom"].Value = dGridForResource.Rows[i - 1].Cells["BookedTill"].Value;

                            dGridForResource.Rows[i].Cells["BalanceHrs"].Value = Convert.ToDouble(dGridForResource.Rows[i].Cells["BalanceHrs"].Value) - Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value);
                        }
                        else
                        {
                            dGridForResource.Rows[i].Cells["BookedFrom"].Value = General.Retrieve_Date("Select Max(BookedTill) from PPCMachineDetailes Where DepartmentId=" + dGridForResource.Rows[i].Cells["DepartmentId"].Value).ToString();
                        }

                        DateTime DeptWorkFrom, DeptWorkTill;
                        DeptWorkFrom = General.Retrieve_Date("Select DepartmentWorkFrom From RCDepartment Where Id=" + dGridForResource.Rows[i].Cells["DepartmentId"].Value);
                        DeptWorkTill = General.Retrieve_Date("Select DepartmentWorkTill From RCDepartment Where Id=" + dGridForResource.Rows[i].Cells["DepartmentId"].Value);

                        if(default(DateTime).Add(Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).TimeOfDay) < DeptWorkFrom)
                            dGridForResource.Rows[i].Cells["BookedFrom"].Value= Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).AddDays(1);
                        //if (i != 0)
                        //{
                        //    dGridForResource.Rows[i].Cells["BookedFrom"].Value = dGridForResource.Rows[i - 1].Cells["BookedTill"].Value;
                        //}

                        if ((dGridForResource.Rows[i].Cells["ResourceAllocation"].Value).ToString() == "")
                        {
                            dGridForResource.Rows[i].Cells["ResourceAllocation"].Value = Resourcealloted;
                        }

                        if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%MC - SHOP%'  ") == Convert.ToInt32(dGridForResource.Rows[i].Cells["DepartmentId"].Value))
                        {

                            dGridForResource.Rows[i].Cells["ResourceAllocation"].Value = 1;

                        }



                        if ((dGridForResource.Rows[i].Cells["TotEstTime"].Value).ToString() != "0" && (dGridForResource.Rows[i].Cells["TotEstTime"].Value).ToString() != " ")
                        {
                            if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%VENDOR%'  ") != Convert.ToInt32(dGridForResource.Rows[i].Cells["DepartmentId"].Value))
                            {
                                


                                if ((dGridForResource.Rows[i].Cells["TotalResource"].Value).ToString() != "0" && (dGridForResource.Rows[i].Cells["TotalResource"].Value).ToString() != " ")
                                {
                                    if (ReqdTimeToFinish <= Convert.ToDouble(dGridForResource.Rows[i].Cells["TotalResource"].Value))
                                    {

                                        if (Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value) <= ReqdTimeToFinish)
                                        {

                                            dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).AddHours(Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value) / Convert.ToDouble(dGridForResource.Rows[i].Cells["ResourceAllocation"].Value));
                                            dGridForResource.Rows[i].Cells["NoEmpBooked"].Value = dGridForResource.Rows[i].Cells["ResourceAllocation"].Value;
                                            //dGridForResource.Rows[i].Cells["OperationDays"].Value = Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value) / 24;

                                        }
                                        else
                                        {

                                            string Value = (Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value) / ReqdTimeToFinish).ToString();
                                            if (Value.Contains(".") == true)
                                            {
                                                Splitvalue = Value.Split('.');
                                                deciValue = Convert.ToDouble(Value) - Convert.ToDouble(Splitvalue[0]);
                                                Value = Splitvalue[0];
                                                dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).AddDays(Convert.ToDouble(Value));
                                                dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).AddHours(deciValue * ReqdTimeToFinish);
                                                dGridForResource.Rows[i].Cells["NoEmpBooked"].Value = (Convert.ToDouble(Value) * Convert.ToDouble(dGridForResource.Rows[i].Cells["ResourceAllocation"].Value)) + Convert.ToDouble(dGridForResource.Rows[i].Cells["ResourceAllocation"].Value);

                                            }
                                            else
                                            {
                                                dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).AddDays(Convert.ToDouble(Value));
                                                dGridForResource.Rows[i].Cells["NoEmpBooked"].Value = (Convert.ToDouble(Value) * Convert.ToDouble(dGridForResource.Rows[i].Cells["ResourceAllocation"].Value));
                                            }

                                        }

                                        
                                    }
                                    else
                                    {
                                        dGridForResource.Rows[i].Cells["BookedTill"].Value = dGridForResource.Rows[i].Cells["BookedFrom"].Value;
                                        dGridForResource.Rows[i].Cells["ResourceAllocation"].Value = 0;
                                        dGridForResource.Rows[i].Cells["NoEmpBooked"].Value = 0;
                                        dGridForResource.Rows[i].Cells["ResourceAllocation"].Style.BackColor = Color.IndianRed;
                                    }
                                }
                                else
                                {
                                    dGridForResource.Rows[i].Cells["BookedTill"].Value = dGridForResource.Rows[i].Cells["BookedFrom"].Value;
                                    dGridForResource.Rows[i].Cells["ResourceAllocation"].Value = 0;
                                    dGridForResource.Rows[i].Cells["NoEmpBooked"].Value = 0;
                                    dGridForResource.Rows[i].Cells["ResourceAllocation"].Style.BackColor = Color.IndianRed;
                                }
                            }
                            else
                            {
                                dGridForResource.Rows[i].Cells["ResourceAllocation"].Value = 0;
                                dGridForResource.Rows[i].Cells["NoEmpBooked"].Value = 0;
                                dGridForResource.Rows[i].Cells["BookedTill"].Value = (Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value).AddHours(Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value)));
                                
                            }

                        }
                        else
                        {
                            dGridForResource.Rows[i].Cells["BookedTill"].Value = dGridForResource.Rows[i].Cells["BookedFrom"].Value;
                            dGridForResource.Rows[i].Cells["ResourceAllocation"].Value = 0;
                            dGridForResource.Rows[i].Cells["NoEmpBooked"].Value = 0;

                        }
                        dGridForResource.Rows[i].Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value).AddDays(NoOfSundays(Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value), Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value)));

                        //if (Convert.ToDouble(dGridForResource.Rows[i].Cells["TotEstTime"].Value) >= ReqdTimeToFinish)
                        //{
                        //    dGridForResource.Rows[i].Cells["OperationDays"].Value = (Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value) - Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value)).Days;
                        //}

                        dGridForResource.Rows[i].Cells["OperationDays"].Value = (Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedTill"].Value) - Convert.ToDateTime(dGridForResource.Rows[i].Cells["BookedFrom"].Value)).TotalHours/24;

                    }
                }

                //#######################################################
                //*************************** 
                //if ((dGridForResource.CurrentRow.Cells["ResourceAllocation"].Value).ToString() != "")
                //{


                //    string[] Splitvalue;
                //    double deciValue;
                //    double DeptWorkingHrs = General.Retrieve_Double("Select DeptWorkingHrs from rcdepartment where Id = " + dGridForResource.CurrentRow.Cells["DepartmentId"].Value + "  ");
                //    double a = DeptWorkingHrs * Convert.ToDouble(dGridForResource.CurrentRow.Cells["ResourceAllocation"].Value);
                //    if (dGridForResource.CurrentRow.Index == 0)
                //    {
                //        dGridForResource.CurrentRow.Cells["BookedFrom"].Value = DateTime.Now;
                //        //NoEmpBooked
                //    }
                //    else
                //    {
                //        dGridForResource.CurrentRow.Cells["BookedFrom"].Value = dGridForResource.Rows[dGridForResource.CurrentRow.Index - 1].Cells["BookedTill"].Value;

                //    }


                //    if (Convert.ToDouble(dGridForResource.CurrentRow.Cells["TotEstTime"].Value) <= a)
                //    {
                //        //dGridForResource.CurrentRow.Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedFrom"].Value).AddDays(Convert.ToDouble(dGridForResource.CurrentRow.Cells["TotEstTime"].Value) / a);

                //        dGridForResource.CurrentRow.Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedFrom"].Value).AddHours(Convert.ToDouble(dGridForResource.CurrentRow.Cells["TotEstTime"].Value) / Convert.ToDouble(dGridForResource.CurrentRow.Cells["ResourceAllocation"].Value));
                //        dGridForResource.CurrentRow.Cells["NoEmpBooked"].Value = dGridForResource.CurrentRow.Cells["ResourceAllocation"].Value;
                //        dGridForResource.CurrentRow.Cells["OperationDays"].Value = Convert.ToDouble(dGridForResource.CurrentRow.Cells["TotEstTime"].Value) / 24;

                //    }
                //    else
                //    {

                //        string Value = (Convert.ToDouble(dGridForResource.CurrentRow.Cells["TotEstTime"].Value) / a).ToString();
                //        if (Value.Contains(".") == true)
                //        {
                //            Splitvalue = Value.Split('.');
                //            deciValue = Convert.ToDouble(Value) - Convert.ToDouble(Splitvalue[0]);
                //            Value = Splitvalue[0];
                //            dGridForResource.CurrentRow.Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedFrom"].Value).AddDays(Convert.ToDouble(Value));
                //            dGridForResource.CurrentRow.Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedTill"].Value).AddHours(deciValue * a);
                //            dGridForResource.CurrentRow.Cells["NoEmpBooked"].Value = (Convert.ToDouble(Value) * Convert.ToDouble(dGridForResource.CurrentRow.Cells["ResourceAllocation"].Value)) + Convert.ToDouble(dGridForResource.CurrentRow.Cells["ResourceAllocation"].Value);

                //        }
                //        else
                //        {
                //            dGridForResource.CurrentRow.Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedFrom"].Value).AddDays(Convert.ToDouble(Value));
                //            dGridForResource.CurrentRow.Cells["NoEmpBooked"].Value = (Convert.ToDouble(Value) * Convert.ToDouble(dGridForResource.CurrentRow.Cells["ResourceAllocation"].Value));
                //        }
                //        dGridForResource.CurrentRow.Cells["BookedTill"].Value = Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedTill"].Value).AddDays(NoOfSundays(Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedFrom"].Value), Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedTill"].Value)));
                //        dGridForResource.CurrentRow.Cells["OperationDays"].Value = (Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedTill"].Value) - Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedFrom"].Value)).Days;

                //    }
                //}


                //**********************

                //int D_Pdays = (Variabl.CustReqDate - Variabl.gBookedtill).Days;
                //DataTable Resourcedata = new DataTable();
                //Resourcedata.Columns.Clear();
                ////DataTable Resourcedata = new DataTable();
                //Resourcedata.Columns.Add("Date");
                //Resourcedata.Columns.Add("TotalResource");
                //Resourcedata.Columns.Add("RemainingResource");
                //Resourcedata.Columns.Add("ResourceAllocation");
                //Resourcedata.Columns.Add("OperationTime");
                //Resourcedata.Columns.Add("RemainingOperationTime");
                //Resourcedata.Columns.Add("DepartmentId");
                //Resourcedata.Columns.Add("RCPID");

                //DateTime NowDatetime = Variabl.gBookedtill;
                //for (int i = 0; i <= D_Pdays; i++)
                //{
                //    if (NowDatetime.DayOfWeek == DayOfWeek.Sunday)
                //    {
                //        NowDatetime = NowDatetime.AddDays(1);
                //    }
                //    DataRow dRow;
                //    dRow = Resourcedata.NewRow();
                //    dRow["Date"] = NowDatetime;
                //    dRow["TotalResource"] = dGridForResource.CurrentRow.Cells["TotalResource"].Value;
                //    dRow["RemainingResource"] = dGridForResource.CurrentRow.Cells["TotalResource"].Value;
                //    dRow["ResourceAllocation"] = 0;
                //    dRow["RemainingOperationTime"] = dGridForResource.CurrentRow.Cells["TotEstTime"].Value;
                //    dRow["OperationTime"] = dGridForResource.CurrentRow.Cells["TotEstTime"].Value;
                //    dRow["DepartmentId"] = dGridForResource.CurrentRow.Cells["DepartmentId"].Value;
                //    dRow["RCPID"] = Variabl.gRCPId;
                //    Resourcedata.Rows.Add(dRow);
                //    if (Variabl.CustReqDate == NowDatetime)
                //    {
                //        break;
                //    }
                //    NowDatetime = NowDatetime.AddDays(1);
                //}



                //double DeptWorkingHrs = General.Retrieve_Double("Select DeptWorkingHrs from rcdepartment where Id = " + dGridForResource.CurrentRow.Cells["DepartmentId"].Value + "  ");
                //int currentrow = dGridForResource.CurrentRow.Index;
                //if ((dGridForResource.CurrentRow.Cells["ResourceAllocation"].Value).ToString() != "")
                //{

                //    double a = DeptWorkingHrs * Convert.ToDouble(dGridForResource.CurrentRow.Cells["ResourceAllocation"].Value);
                //    if ((Convert.ToDouble(dGridForResource.Rows[currentrow].Cells["TotalResource"].Value) - a) >= 0)
                //    {
                //        if ((Convert.ToDouble(dGridForResource.Rows[currentrow].Cells["OperationTime"].Value) - a) >= 0)
                //        {
                //            if (a <= Convert.ToDouble(dGridForResource.CurrentRow.Cells["TotalResource"].Value))
                //            {
                //                for (int i = currentrow; i <= Resourcedata.Rows.Count - 2; i++)
                //                {

                //                    Resourcedata.Rows[currentrow]["RemainingResource"] = Convert.ToDouble(Resourcedata.Rows[currentrow]["TotalResource"]) - a;
                //                    if ((Convert.ToDouble(Resourcedata.Rows[currentrow]["OperationTime"]) - a) < 0)
                //                    {
                //                        dGridDetails.Rows[i + 1].Cells["OperationTime"].Value = 0;
                //                    }
                //                    else
                //                    {
                //                        dGridDetails.Rows[i + 1].Cells["OperationTime"].Value = Convert.ToDouble(dGridDetails.Rows[i].Cells["OperationTime"].Value) - a;
                //                    }


                //                    if ((Convert.ToDouble(dGridDetails.Rows[i].Cells["OperationTime"].Value) - a) < 0)
                //                    {
                //                        dGridDetails.Rows[i].Cells["RemainingOperationTime"].Value = 0;
                //                    }
                //                    else
                //                    {
                //                        dGridDetails.Rows[i].Cells["RemainingOperationTime"].Value = Convert.ToDouble(dGridDetails.Rows[i].Cells["OperationTime"].Value) - a;
                //                    }


                //                }
                //            }
                //        }
                //        else
                //        {
                //            MessageBox.Show(Form.ActiveForm, " Not Available...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                //        }

                //    }
                //    else
                //    {
                //        MessageBox.Show(Form.ActiveForm, "Resource Not Available...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                //    }


                //}




            }


        }

       

        private void dGridForResource_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dGridForResource.Columns["ResourceAllocation"].Index)
            {
                if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%MC - SHOP%'  ") == Convert.ToInt32(dGridForResource.CurrentRow.Cells["DepartmentId"].Value))
                {

                    dGridForResource.CurrentRow.Cells["ResourceAllocation"].Value = 1;

                }
            }
            if (dGridForResource.CurrentCell == dGridForResource.CurrentRow.Cells["BookedFrom"])
            {

                displaycalander = dGridForResource.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
                dtp3.Size = new Size(displaycalander.Width, displaycalander.Height);
                dtp3.Location = new Point(displaycalander.X, displaycalander.Y);
                dtp3.Visible = true;
            }
            if (dGridForResource.CurrentCell != dGridForResource.CurrentRow.Cells["BookedFrom"])
            {
                dtp3.Visible = false ;
            }

            if (dGridForResource.CurrentCell == dGridForResource.CurrentRow.Cells["SelectMachine"])
            {
                Variabl.gEDCMachineId = dGridForResource.CurrentRow.Cells["MachineId"].Value.ToString();
                Variabl.gEDCOperation = dGridForResource.CurrentRow.Cells["OP_Num"].Value.ToString();
                Variabl.gEDCEstTimeInMin = Convert.ToDouble(dGridForResource.CurrentRow.Cells["EstimatedTimeInMins"].Value.ToString());
                Variabl.gOPBookedFrom= Convert.ToDateTime(dGridForResource.CurrentRow.Cells["BookedFrom"].Value.ToString());
                Variabl.gEDCDepartmentId = Convert.ToInt32(dGridForResource.CurrentRow.Cells["DepartmentId"].Value.ToString());
                Variabl.gEDCTotQty = Convert.ToInt32(txtRMQty.Text);
                Variabl.gEDCCurrentRowNo = dGridForResource.CurrentRow.Index;
                Variabl.gEDCPPCId = Variabl.gRCPId;


                frmMachineDetailsForEDC chFrmMachineDetialsForEDC = new frmMachineDetailsForEDC();
                chFrmMachineDetialsForEDC.ShowDialog();

                if (Variabl.gEDCLastDate != null)
                {
                    dGridForResource.CurrentRow.Cells["BookedTill"].Value = Variabl.gEDCLastDate;
                    dtp3.Value= Variabl.gEDCLastDate;
                    dtp3_TextChange(sender, e);
                }
            }

        }



        private void dGridForResource_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            dtp3.Visible = false;
        }

        private void dGridForResource_Leave(object sender, EventArgs e)
        {
            dtp3.Visible = false;
        }

        private void dGridForResource_Scroll(object sender, ScrollEventArgs e)
        {
            dtp3.Visible = false;
        }
    }
}

