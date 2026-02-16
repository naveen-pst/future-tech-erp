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
using Excel = Microsoft.Office.Interop.Excel;
using MySql.Data.MySqlClient;
using Microsoft.Office.Core;

namespace eTrans.Forms
{
    public partial class frmRouteCardTemplateGridDetails : Form
    {


        frmOPInstructionList chfrmOPInstructionList = new frmOPInstructionList();

        public int SLNO { get; set; }
        public int OPId { get; set; }
        public string ProcessType{ get; set; }
        public bool Outsourced { get; set; }
        public int OperatorId { get; set; }
        public string OPNo { get; set; }
        public string EstimatedTime { get; set; }
        public string OPSetupTime { get; set; }
        public string PartSetupTime { get; set; }
        public string ToolSetupTime { get; set; }
        public double NestingQty { get; set; }
        public string Verification { get; set; }
        public string TotEstTime { get; set; }
        public string Remarks { get; set; }
        public string Instruction2 { get; set; }
        public string Instruction1 { get; set; }
        public string SPInstructions { get; set; }

        public int IntermediatePartId { get; set; }

        public int FixtureItemId { get; set; }
        public int MachineId { get; set; }
        public int LoadAllMachines { get; set; }

        public string StatusValue { get; set; }

        public string EstLoadUnloadOP  { get; set; }
        public string EstIPTime { get; set; }
        public string EstJobUnload { get; set; }
        public string EstFixtureUnload { get; set; }

        public double EstLeadDays { get; set; }

        public int PoType { get; set; }

        public int CMMNestingQty { get; set; }
        public int Department { get; set; }

        public string InstrumentsId { get; set; }




        public string OPInstructionIdsGrid { get; set; }
        public double AHrs;
        public double AReminderMins;

        public frmRouteCardTemplateGridDetails()
        {
            InitializeComponent();
        }

         private void frmRouteCardTemplateGridDetails_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();
            rdEnglish.Checked = true;
            OPInstructionIdsGrid = "";

        }  

            
        
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                cmbOperation.SelectedIndex = -1;
                //txtEstimatedTime.Text = "00:00";
                txtNestingQty.Text = "0";
                //txtOPSetupTime.Text = "00:00";
                //txtPartSetupTime.Text = "00:00";
                //txtToolSetupTime.Text = "00:00";
                //txtVerification.Text = "00:00";
                //txtTotalEstimatedTime.Text = "00:00";

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        private void LoadDefaults()
        {
            General.Load_Combo(cmbDepartment, "Select Id,Department from rcdepartment order by Department");
            //General.Load_Combo(cmbFixtures, "select I.Itemid, I.Itemcode from Item I, Fixtureitemdetails F where F.FixtureId = I.ItemId and F.PartId = "+ Variabl.gRCItemIdId + "");
            General.Load_Combo(cmbFixtures, "select I.Itemid, I.Itemcode from Item I, Fixture_Details F where F.ItemId = I.ItemId and (F.RefCompId like '%" + Variabl.gRCItemIdId + "%' Or F.CommonFixtureOrJig=1)");
            General.Load_Combo(cmbMachine, "Select M.MachId,M.MachineSerialNumber from Machine M,ItemMachineDetails IMD Where M.MachId=IMD.MachId and IMD.ItemId=" + Variabl.gRCItemIdId +
                 " order by M.MachineSerialNumber");
            General.Load_Combo(cmbIntermediatePart,"select ItemId,ItemCode from item where CategoryCode = 2  and MainPartIdForIntermediatePart = " + Variabl.gRCItemIdId + " ");
            

            lblEstimatedMinsinFormatted.Text = "0.00";
            lblOpSetupTimeFormatted.Text = "0.00";
            lblToolSetupTimeFormatted.Text = "0.00";
            lblPartSetupTimeFormatted.Text = "0.00";
            lblTotalEsitimatedTimeFormatted.Text = "0.00";
            lblIPTimeFormatted.Text = "0.00";
            lblJobUnloadFormatted.Text = "0.00";
            lblFixtureUnlaodFormatted.Text = "0.00";
            OPInstructionIdsGrid = "";


            if (Variabl.gGridAddOrUpdate == true)
            {

                btnAdd.Text = "&Add";

                txSlNo.Text = (Variabl.gPGridSlNo + 1).ToString();
                txtRTCId.Text = Variabl.gRouteCardTemplateId.ToString();
                txtNestingQty.Text = "1";
                if (Variabl.gGridInsertBetweenRows == true)
                {
                    txSlNo.Text = (Variabl.gPGridSlNo).ToString();
                    txtOPNo.Text = Variabl.gGridInsertingOPNo.ToString();
                    //txtEstimatedTime.Text = Variabl.gRCTEstMctime;
                    //txtOPSetupTime.Text = Variabl.gRCTEstOptime;
                    //txtToolSetupTime.Text = Variabl.gRCTEstTooltime;
                    //txtPartSetupTime.Text = Variabl.gRCTEstParttime;
                    //txtIPTime.Text = Variabl.gRCTEstIptime;
                    //txtJobUnload.Text = Variabl.gRCTEstJobtime;
                    //txtFixtureUnload.Text = Variabl.gRCTEstFixturetime;
                    //txtTotalEstimatedTime.Text  = Variabl.gRCTEstTotaltime;
                    //txtEstLeaddays.Text = (Variabl.gRCTEstLeadtime).ToString();
                    //if (Variabl.gRCTType == 1)
                    //{
                    //    rdbManual.Checked = true;
                    //}
                    //else if (Variabl.gRCTType == 2)
                    //{
                    //    rdbAutomatic.Checked = true;
                    //}
                    //else
                    //{
                    //    rdbManual.Checked = false;
                    //    rdbAutomatic.Checked = false;
                    //}




                }
            }
            else
            {
                
                btnAdd.Text = "&Update";
                txtRTCId.Text = Variabl.gRouteCardTemplateId.ToString();
                txSlNo.Text = Variabl.gPGridSlNo.ToString();
                txtOPNo.Text = Variabl.gOPNo.Substring(3,Variabl.gOPNo.Length-3);
                //cmbOperation.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gPGridRowItemId + " ");
                cmbDepartment.SelectedValue = Variabl.gDepartmentId;
                cmbDepartment_SelectionChangeCommitted(null, null);
                int ProcessType = General.Retrieve_Id("Select P.ProcessType from Process P, SpecialProcess SP Where SP.SProcessid=" + Variabl.gOperationId + " and SP.MainProcessId=P.ProcID");
                if (ProcessType == 0)
                    cmbProcessType.Text = "Special Process";
                else if (ProcessType == 1)
                    cmbProcessType.Text = "Machine Process";
                else if (ProcessType == 2)
                    cmbProcessType.Text = "General Process";
                cmbProcessType_SelectedIndexChanged(null, null);
                cmbOperation.SelectedValue = Variabl.gOperationId;
                cmbOperation_SelectionChangeCommitted(null, null);
                cmbFixtures.SelectedValue = Variabl.gFixtureItemId;
                cmbIntermediatePart.SelectedValue = Variabl.gIntermediatePartId;

                

                //string text = General.Retrieve_Name(" select R.InstructionsIDs from RC_OP_Ref R Where R.OPId = " + Variabl.gOperationId + " and ItemId=" + Variabl.gRCItemIdId);
                //if (text.Length > 0)
                //{
                //    string s = text;
                //    if (text.Contains(",") == true)
                //    {
                //        string[] values = s.Split(',');

                //        for (int i = 0; i < values.Length; i++)
                //        {
                //            values[i] = values[i].Trim();

                //            if (txtInstructions1.Text == "" | txtInstructions1.Text == null)
                //                txtInstructions1.Text = General.Retrieve_Name("Select O.InstructEnglish from opinstructions O Where  O.OPInstructionId = " + values[i]).Replace("PartCode",General.Retrieve_Name("Select CompRefNo from Item Where ItemId=" + Variabl.gRCItemIdId));
                //            else
                //                txtInstructions1.Text = txtInstructions1.Text + Environment.NewLine +
                //                    General.Retrieve_Name("Select O.InstructEnglish from opinstructions O Where  O.OPInstructionId = " + values[i].Replace("PartCode", General.Retrieve_Name("Select CompRefNo from Item Where ItemId=" + Variabl.gRCItemIdId)));

                //        }
                //    }
                //    else
                //    {
                //        txtInstructions1.Text = General.Retrieve_Name("Select O.InstructEnglish from opinstructions O Where  O.OPInstructionId = " + text).Replace("PartCode", General.Retrieve_Name("Select CompRefNo from Item Where ItemId=" + Variabl.gRCItemIdId));
                //    }
                //}

                       
                
                //txtVerification.Text = Convert.ToString(Table.Rows[0]["Ve"].ToString());
                txtInstructions2.Text = General.Retrieve_Name(" select Instructions2 from RC_OP_Ref Where OP_Num = " + Variabl.gOPNo.Remove(0, 3) + " and ItemId=" + Variabl.gRCItemIdId);
                //txtInstructions1.Text = General.Retrieve_Name(" select Instructions1 from RC_OP_Ref Where OP_Num = " + Variabl.gOPNo.Remove(0, 3) + " and ItemId=" + Variabl.gRCItemIdId);
                txtInstructions1.Text = Variabl.gInstructions1;
                txtSPInstructions.Text = General.Retrieve_Name(" select SPInstructions from RC_OP_Ref Where OP_Num = " + Variabl.gOPNo.Remove(0, 3) + " and ItemId=" + Variabl.gRCItemIdId);
                txtEstimatedTime.Text = Variabl.gRCTEstMctime;
                txtOPSetupTime.Text = Variabl.gRCTEstOptime;
                txtToolSetupTime.Text = Variabl.gRCTEstTooltime;
                txtPartSetupTime.Text = Variabl.gRCTEstParttime;
                txtIPTime.Text = Variabl.gRCTEstIptime;
                txtJobUnload.Text = Variabl.gRCTEstJobtime;
                txtFixtureUnload.Text = Variabl.gRCTEstFixturetime;
                txtTotalEstimatedTime.Text = Variabl.gRCTEstTotaltime;
                txtEstLeaddays.Text = (Variabl.gRCTEstLeadtime).ToString();
                txtNestingQty.Text = (Variabl.gRCTNestingQty).ToString();
                txtCMMnNestingQty.Text = (Variabl.gCMMNestingQty).ToString();
                //cmbDepartment.SelectedValue = Variabl.gRCDepartment;

                if (Variabl.gRCTType == 1)
                {
                    rdbManual.Checked = true;
                }
                else if (Variabl.gRCTType == 2)
                {
                    rdbAutomatic.Checked = true;
                }
                else
                {
                    rdbManual.Checked = false;
                    rdbAutomatic.Checked = false;
                }


                DataTable OPRefTable = General.Get_DBRec_Details("Select * from RC_OP_Ref Where OP_Num = " + Variabl.gOPNo.Remove(0,3)  + " and ItemId=" + Variabl.gRCItemIdId + " and RefRCSummaryId=" + Variabl.gRCTRefRC_SummaryId);
                if (OPRefTable.Rows.Count > 0)
                {
                    txtEstimatedTime.Text = OPRefTable.Rows[0]["EstimatedTime"].ToString();
                    txtOPSetupTime.Text = OPRefTable.Rows[0]["OP_Setup_Time"].ToString();
                    txtToolSetupTime.Text = OPRefTable.Rows[0]["ToolSetupTime"].ToString();
                    txtPartSetupTime.Text = OPRefTable.Rows[0]["Job_Setup_Time"].ToString();
                    txtIPTime.Text = OPRefTable.Rows[0]["In_Process_Inspection"].ToString();
                    txtJobUnload.Text = OPRefTable.Rows[0]["Job_Unloading_Time"].ToString();
                    txtFixtureUnload.Text = OPRefTable.Rows[0]["Fixture_Unloading_Time"].ToString();
                    txtEstLeaddays.Text = OPRefTable.Rows[0]["EstLeadDays"].ToString();
                    txtNestingQty.Text = OPRefTable.Rows[0]["Nesting_Qty"].ToString();

                    // added new radio button for PoType
                    PoType = Convert.ToInt32(OPRefTable.Rows[0]["PoType"]);
                    if (PoType == 1)
                    {
                        rdbManual.Checked = true;
                    }
                    else if (PoType == 2)
                    {
                        rdbAutomatic.Checked = true;
                    }
                    else
                    {
                        rdbManual.Checked = false;
                        rdbAutomatic.Checked = false;
                    }




                    totaltime();
                    if (OPRefTable.Rows[0]["LoadAllMachines"].ToString() == "1")
                        chkLoadAllMachines.Checked = true;
                    else
                        chkLoadAllMachines.Checked = false;

                    chkLoadAllMachines_CheckedChanged(null, null);
                    cmbMachine.SelectedValue = OPRefTable.Rows[0]["RefMachineId"].ToString();

                    if (OPRefTable.Rows[0]["Loading_Condition"].ToString() == "L")
                        rdbLoad.Checked = true;
                    else if (OPRefTable.Rows[0]["Loading_Condition"].ToString() == "M")
                        rdbMidOP.Checked = true;
                    else if (OPRefTable.Rows[0]["Loading_Condition"].ToString() == "U")
                        rdbUnload.Checked = true;
                    else if (OPRefTable.Rows[0]["Loading_Condition"].ToString() == "L & U")
                        rdbLoadUnload.Checked = true;

                    if (OPRefTable.Rows[0]["InstrumentsId"].ToString().Length>0)
                    {
                        string[] InstrumentsIds = OPRefTable.Rows[0]["InstrumentsId"].ToString().Split(',');
                        for (int i = 0; i <= InstrumentsIds.Length - 1; i++)
                        {
                            for (int k = 0; k < chklstInstruments.Items.Count; k++)
                            {
                                if (InstrumentsIds[i] == ((DataRowView)chklstInstruments.Items[k])[0].ToString())
                                {
                                    chklstInstruments.SetItemChecked(k, true);
                                }
                            }
                        }
                    }
                    cmbProcessType.Text = OPRefTable.Rows[0]["ProcessType"].ToString();

                    if (Convert.ToInt16(OPRefTable.Rows[0]["Outsourced"]) == 1)
                        chkVendorDepartment.Checked = true;
                    else
                        chkVendorDepartment.Checked = false;
                }

            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (isvalid() == true)
                {

                    if (!string.IsNullOrEmpty(cmbOperation.Text))
                    {
                        SLNO = Convert.ToInt32(txSlNo.Text);
                        OPId = Convert.ToInt32(cmbOperation.SelectedValue);
                        ProcessType = cmbProcessType.Text;
                        if (chkVendorDepartment.Checked == true)
                            Outsourced = true;
                        else
                            Outsourced = false;
                        OperatorId = Convert.ToInt32(cmbOperator.SelectedValue);
                        OPNo = txtOPNo.Text;
                        EstimatedTime = txtEstimatedTime.Text;
                        TotEstTime = txtTotalEstimatedTime.Text;
                        OPSetupTime = txtOPSetupTime.Text;
                        PartSetupTime = txtPartSetupTime.Text;
                        ToolSetupTime = txtToolSetupTime.Text;
                        NestingQty = General.Val(txtNestingQty.Text);
                        Verification = txtVerification.Text;
                        Remarks = txtRemarks.Text;
                        Instruction2 = txtInstructions2.Text;
                        Instruction1 = txtInstructions1.Text;
                        SPInstructions = txtSPInstructions.Text;
                        FixtureItemId = Convert.ToInt32(cmbFixtures.SelectedValue == null ? 0 : cmbFixtures.SelectedValue);
                        EstLeadDays = Convert.ToDouble(txtEstLeaddays.Text);
                        CMMNestingQty = Convert.ToInt32(txtCMMnNestingQty.Text);
                        Department = Convert.ToInt32(cmbDepartment.SelectedValue);
                        IntermediatePartId = Convert.ToInt32(cmbIntermediatePart.SelectedValue == null ? 0 : cmbIntermediatePart.SelectedValue);


                        if (rdbLoad.Checked == true)
                        {
                            StatusValue = "L";
                        }
                        else if (rdbMidOP.Checked == true)
                        {
                            StatusValue = "M";
                        }
                        else if (rdbUnload.Checked == true)
                        {
                            StatusValue = "U";
                        }
                        else if (rdbLoadUnload.Checked == true)
                        {
                            StatusValue = "L & U";
                        }
                        else
                        {
                            StatusValue = "";  // Clear Load Condition for non-Machining operations
                        }
                        EstIPTime = txtIPTime.Text;
                        EstJobUnload = txtJobUnload.Text;
                        EstFixtureUnload = txtFixtureUnload.Text;
                        if (cmbMachine.SelectedValue != null)
                        {
                            MachineId = Convert.ToInt32(cmbMachine.SelectedValue);
                            if (chkLoadAllMachines.Checked == true)
                                LoadAllMachines = 1;
                            else
                                LoadAllMachines = 0;
                        }
                        else
                        {
                            MachineId = 0;
                            LoadAllMachines = 0;
                        }
                        InstrumentsId = "";
                        foreach (object itemChecked in chklstInstruments.CheckedItems)
                        {
                            //CheckState st = chklstInstruments.GetItemCheckState(chklstInstruments.Items.IndexOf(i));
                            DataRowView castedItem = itemChecked as DataRowView;
                            if (InstrumentsId == "")
                                InstrumentsId = castedItem["Id"].ToString();
                            else
                                InstrumentsId = InstrumentsId + "," + castedItem["Id"].ToString();
                        }
                    }

                    this.Close();
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }



        public bool Loadcondition()
        {
            if(General.Retrieve_Id("select ProcessType from Process where ProcID =" + cmbOperation.SelectedValue.ToString()) == 1)
            {
                if(rdbLoad.Checked == false && rdbMidOP.Checked == false && rdbUnload.Checked == false && rdbLoadUnload.Checked == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Select Load condition! .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return true;
            }
        }

        public bool  OP_DuplicationCheck()
        {
            if (Variabl.gGridAddOrUpdate == true && Variabl.Tabdata.Contains(txtOPNo.Text) == true)
            {
                    MessageBox.Show(Form.ActiveForm, "OP Number already exists! .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    return false;
            }
            //else if( Variabl.gOPNo.ToString().Split('-')[1] != txtOPNo.Text && Variabl.Tabdata.Contains(txtOPNo.Text) == true)
            //{
                   
            //            MessageBox.Show(Form.ActiveForm, "OP Number already exists! .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //            return false;
            //}
            else
            {
                return true;
            }


        }
        public bool isvalid()
        {
            if (string.IsNullOrEmpty(cmbOperation.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Operation!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                if (cmbOperation.Enabled == true)
                {
                    cmbOperation.Focus();
                }
                return false;
            }
            else if (txtOPNo.Text.Length <= 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter OP Number ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtOPNo.Focus();
                return false;
            }
            else if (OP_DuplicationCheck() == false) 
            {
                return false;
            }
            else if (Loadcondition() == false)
            {
                return false;
            }
            else if(OPS() == false)
            {
                return false;
            }
            else if((Variabl.gPreviousFixtureId!= Convert.ToInt32(cmbFixtures.SelectedValue) && Convert.ToInt32(cmbFixtures.SelectedValue)>0 && Convert.ToInt32(cmbMachine.SelectedValue)>0) && 
                (General.Val(txtFixtureUnload.Text)==0 || General.Val(txtJobUnload.Text) == 0))
            {
                MessageBox.Show(Form.ActiveForm, "Since fixture is changed, Please enter values for Fixture Unload and Job Unload ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if(rdbUnload.Checked==true & General.Val( txtJobUnload.Text)==0)
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Job Unload Time ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtJobUnload.Focus();
                return false;
            }
            else if ((General.Retrieve_Id("select ProcessType from Process where ProcID =" + cmbOperation.SelectedValue.ToString()) == 1) & Convert.ToInt32(cmbFixtures.SelectedValue)<=0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Fixture ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                cmbFixtures.Focus();
                return false;
            }
            else if (!string.IsNullOrEmpty(txtEstimatedTime.Text) && !IsInteger(txtEstimatedTime.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Est Mins must be an integer value!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtEstimatedTime.Focus();
                return false;
            }
            else if (!string.IsNullOrEmpty(txtOPSetupTime.Text) && !IsInteger(txtOPSetupTime.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Est. OP Setup Mins must be an integer value!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtOPSetupTime.Focus();
                return false;
            }
            else if (!string.IsNullOrEmpty(txtToolSetupTime.Text) && !IsInteger(txtToolSetupTime.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Est. Tool Setup Mins must be an integer value!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtToolSetupTime.Focus();
                return false;
            }
            else if (!string.IsNullOrEmpty(txtPartSetupTime.Text) && !IsInteger(txtPartSetupTime.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Est. Part Setup Time/Part must be an integer value!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtPartSetupTime.Focus();
                return false;
            }
            else if (!string.IsNullOrEmpty(txtNestingQty.Text) && !IsInteger(txtNestingQty.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Nesting Qty must be an integer value!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtNestingQty.Focus();
                return false;
            }
            else if (!string.IsNullOrEmpty(txtVerification.Text) && !IsInteger(txtVerification.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Verification must be an integer value!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtVerification.Focus();
                return false;
            }
            else if (!string.IsNullOrEmpty(txtIPTime.Text) && !IsInteger(txtIPTime.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Est. IP Time must be an integer value!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtIPTime.Focus();
                return false;
            }
            else if (!string.IsNullOrEmpty(txtJobUnload.Text) && !IsInteger(txtJobUnload.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Est. Job Unload must be an integer value!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtJobUnload.Focus();
                return false;
            }
            else if (!string.IsNullOrEmpty(txtFixtureUnload.Text) && !IsInteger(txtFixtureUnload.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Est. Fixture Unload must be an integer value!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtFixtureUnload.Focus();
                return false;
            }
            //else if (!string.IsNullOrEmpty(txtLoadUnloadOP.Text) && !IsInteger(txtLoadUnloadOP.Text))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Est. Load Unload OP must be an integer value!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    txtLoadUnloadOP.Focus();
            //    return false;
            //}
            else if (!string.IsNullOrEmpty(txtTotalEstimatedTime.Text) && !IsInteger(txtTotalEstimatedTime.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Total Est. Time(Min) must be an integer value!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtTotalEstimatedTime.Focus();
                return false;
            }
            //else if (!string.IsNullOrEmpty(txtNestingQtyForCMM.Text) && !IsInteger(txtNestingQtyForCMM.Text))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Nesting Qty For CMM must be an integer value!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    txtNestingQtyForCMM.Focus();
            //    return false;
            //}
            else if (!string.IsNullOrEmpty(txtEstLeaddays.Text) && !IsInteger(txtEstLeaddays.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Est. Lead Time(Days) must be an integer value!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtEstLeaddays.Focus();
                return false;
            }
            //else if (!string.IsNullOrEmpty(txtAgeing.Text) && !IsInteger(txtAgeing.Text))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Ageing Time(Hrs) must be an integer value!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    txtAgeing.Focus();
            //    return false;
            //}
            else
            {
                return true;
            }
        }

        private bool IsInteger(string value)
        {
            int result;
            return int.TryParse(value, out result);
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            DialogResult res;
            res = MessageBox.Show(Form.ActiveForm, "Do you want to close the form? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {
                General.CloseForm(this);
                OPId = 0;
            }
        }


        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        



        private void cmbOperation_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbOperation.SelectedValue) > 0)
            {
                // Clear Load Condition for non-Machining Operations
                int processType = General.Retrieve_Id("Select P.ProcessType from Process P,SpecialProcess SP Where P.ProcId=SP.MainProcessId and SP.SProcessid=" + cmbOperation.SelectedValue);
                if (processType != 1)  // Not a Machine Process
                {
                    rdbLoad.Checked = false;
                    rdbMidOP.Checked = false;
                    rdbUnload.Checked = false;
                    rdbLoadUnload.Checked = false;
                }

                //if (General.Retrieve_Id("Select P.ProcessType from Process P,SpecialProcess SP Where P.ProcId=SP.MainProcessId and SP.SProcessid=" + cmbOperation.SelectedValue) == 0)
                //{
                //    txtSPInstructions.Text = General.Retrieve_Name("Select Instructions1 from SpecialProcess Where SProcessId = " + cmbOperation.SelectedValue);
                //}
                //txtInstructions1.Text = Load_Instructions(Convert.ToInt32(cmbOperation.SelectedValue), "Instructions1");
                // txtInstructions1.Text = General.Retrieve_Name("Select Instructions1 from SpecialProcess Where SProcessId = " + cmbOperation.SelectedValue).Replace("  ",Environment.NewLine);
                //txtInstructions2.Text = General.Retrieve_Name("Select Instructions2 from SpecialProcess Where SProcessId = " + cmbOperation.SelectedValue);
                // txtInstructions1.Text = General.Retrieve_Name("Select O.InstructEnglish from opinstructions O, RC_OP_Ref R Where OPInstructionId = " + cmbOperation.SelectedValue).Replace("  ", Environment.NewLine);
                label18.Visible = false;
                chklstInstruments.Visible = false;
                if (cmbOperation.Text == "INSPECTION:CMM INSPECTION")
                {
                    txtCMMnNestingQty.Enabled = true;
                    txtCMMnNestingQty.Text = "1";
                }
                //if (Convert.ToInt32(cmbOperation.SelectedValue)==84)
                if (cmbOperation.Text.Contains("RM Verification")==true)
                {
                    label18.Visible = true;
                    chklstInstruments.Visible = true;
                    General.Load_CheckList(chklstInstruments, "Select Id,Description from Instrument_Type Order By Description");
                }
                else
                {
                    txtCMMnNestingQty.Enabled = false;
                    txtCMMnNestingQty.Text = "0";
                }

                if(Variabl.gUploadingTemplatePath!="")      //Uploading excel
                {
                    int row, column;
                    bool found = clsExcelPrint.GetCellAddressInExcel(txtOPNo.Text, out row);
                    if(found==true)
                    {
                        int CurrSheet = 1;

                        Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
                        app.AutomationSecurity = MsoAutomationSecurity.msoAutomationSecurityForceDisable;
                        //string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\PurchaseRFQ.xlt";
                        string workbookPath = Variabl.gUploadingTemplatePath;
                        Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);
                        Excel.Sheets excelSheets = excelWorkbook.Worksheets;
                        Excel.Range range = null;
                        Microsoft.Office.Interop.Excel.Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);

                        if (Convert.ToInt32(cmbDepartment.SelectedValue) == 4)
                        {
                            txtEstLeaddays.Text = General.Val(worksheet.Cells[row - 1, 13].Value.ToString()).ToString();
                            txtOPSetupTime.Text = "0";
                        }
                        else
                        {
                            txtEstimatedTime.Text = General.Val(worksheet.Cells[row - 1, 13].Value.ToString()).ToString();
                            txtOPSetupTime.Text = worksheet.Cells[row - 1, 14].Value == null ? "0" : General.Val(worksheet.Cells[row - 1, 14].Value.ToString()).ToString();

                        }
                        txtPartSetupTime.Text = worksheet.Cells[row - 1, 15].Value==null?"0":General.Val(worksheet.Cells[row - 1, 15].Value.ToString()).ToString();
                        txtToolSetupTime.Text = worksheet.Cells[row - 1, 16].Value==null?"0": General.Val(worksheet.Cells[row - 1, 16].Value.ToString()).ToString();
                        txtIPTime.Text = worksheet.Cells[row - 1, 21].Value==null?"0": General.Val(worksheet.Cells[row - 1, 21].Value.ToString()).ToString();
                        txtJobUnload.Text = worksheet.Cells[row - 1, 22].Value==null?"0": General.Val(worksheet.Cells[row - 1, 22].Value.ToString()).ToString();
                        txtFixtureUnload.Text = worksheet.Cells[row - 1, 23].Value==null?"0": General.Val(worksheet.Cells[row - 1, 23].Value.ToString()).ToString();
                        txtNestingQty.Text = worksheet.Cells[row - 1, 20].Value == null ? "0" : General.Val(worksheet.Cells[row - 1, 20].Value.ToString()).ToString();

                        totaltime();

                        if (worksheet.Cells[row - 2, 19].Value != null)
                        {
                            if (worksheet.Cells[row - 2, 19].Value.ToString() == "Load_OP")
                                rdbLoad.Checked = true;
                            else if (worksheet.Cells[row - 2, 19].Value.ToString() == "Unload_OP")
                                rdbUnload.Checked = true;
                            else if (worksheet.Cells[row - 2, 19].Value.ToString() == "Load_OP & Unload_OP")
                                rdbLoadUnload.Checked = true;
                            else if (worksheet.Cells[row - 2, 19].Value.ToString() == "Mid_OP")
                                rdbMidOP.Checked = true;
                        }




                        //Upload Instructions
                        range = worksheet.UsedRange;
                        int emptyCount = 0;
                        StringBuilder result = new StringBuilder();
                        while (true)
                        {
                            var colBCell = (Excel.Range)range.Cells[row+2, 2]; // Column B
                            var colACell = (Excel.Range)range.Cells[row+2, 1]; // Column A

                            bool isBEmpty = colBCell == null || colBCell.Value2 == null || string.IsNullOrWhiteSpace(colBCell.Value2.ToString());

                            if (isBEmpty)
                            {
                                emptyCount++;
                                if (emptyCount >= 1)
                                    break;
                            }
                            else
                            {
                                emptyCount = 0; // Reset if non-empty cell found

                                string textA = (colACell != null && colACell.Value2 != null) ? colACell.Value2.ToString().Trim() + " " : "";
                                string textB = colBCell.Value2.ToString().Trim();

                                result.AppendLine(textA + textB);
                                result.AppendLine();
                                //if (txtInstructions1.Text == "")
                                    //if(btnAdd.Text=="&Add")
                                    txtInstructions1.Text = result.ToString();
                            }

                            row++;
                        }

                        //End of Upload Instructions


                        
                    }
                }

                //string OPDetailsId;
                //string FixtureId = General.Retrieve_Name("select FixtureId from fixtureitemdetails where PartId = " + Variabl.gRCItemIdId + " ");


                //if (FixtureId != "")
                //{
                //    if (FixtureId.Contains(',') == true)
                //    {
                //        foreach (var items in FixtureId.Split(','))
                //        {
                //            OPDetailsId = General.Retrieve_Name("select OPDetailsId from fixtureitemdetails where FixtureId = " + items + "");
                //            if (OPDetailsId.Contains(cmbOperation.SelectedValue.ToString()) == true)
                //            {
                //                cmbFixtures.SelectedValue = items;
                //                break;
                //            }
                //        }
                //    }
                //    else
                //    {
                //        OPDetailsId = General.Retrieve_Name("select OPDetailsId from fixtureitemdetails where FixtureId = " + FixtureId + "");
                //        if (OPDetailsId.Contains(cmbOperation.SelectedValue.ToString()) == true)
                //        {
                //            cmbFixtures.SelectedValue = FixtureId;
                //        }
                //    }
                //}
            }

        }



        private void cmbDepartment_SelectionChangeCommitted(object sender, EventArgs e)
        {

            if (Convert.ToInt32(cmbDepartment.SelectedValue) > 0)
            {
                //if (Variabl.OPValidations.Contains(5) == false)
                //{

                //    MessageBox.Show(Form.ActiveForm, "Machining OP Cannot Be selected before OP-05 " + Variabl.gPreviousLoadStatus == "U" ? "Unload" : Variabl.gPreviousLoadStatus == null ? "First M/c OP" : "Load & Unload" + "! .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //    cmbDepartment.Text = "";
                //    return;
                //}
                //else
                //{
                    //General.Load_Combo(cmbOperation, "Select SP.SProcessid,CONCAT(P.ProcName,':',SP.ProcessName) As ProcessName from SpecialProcess SP,Process P Where P.ProcId=SP.MainProcessId and SP.DeptId = " + cmbDepartment.SelectedValue + " order by ProcessName");
                    General.Load_Combo(cmbOperator, "Select EmpId,EmpName from Staff Where Dept Like '%" + cmbDepartment.SelectedText + "%' Order by EmpName");

                //}

                if (Convert.ToInt32(cmbDepartment.SelectedValue) == 1 | Convert.ToInt32(cmbDepartment.SelectedValue) == 7)
                    cmbProcessType.Text = "General Process";
                else if (Convert.ToInt32(cmbDepartment.SelectedValue) == 3 ) 
                    cmbProcessType.Text = "Machine Process";
                else if (Convert.ToInt32(cmbDepartment.SelectedValue) == 4)
                    cmbProcessType.Text = "Special Process";

                cmbProcessType_SelectedIndexChanged(sender, e);
            }

            if (Convert.ToInt32(cmbDepartment.SelectedValue) == 4)   //Vendor
            {
                txtEstimatedTime.Enabled = false;
                txtOPSetupTime.Enabled = false;
                txtToolSetupTime.Enabled = false;
                txtPartSetupTime.Enabled = false;
                txtIPTime.Enabled = false;
                txtJobUnload.Enabled = false;
                txtFixtureUnload.Enabled = false;
                txtTotalEstimatedTime.Enabled = false;
                txtEstLeaddays.Enabled = true;

                groupBox2.Enabled = false;
                chkLoadAllMachines.Enabled = false;
                lblMachine.Enabled = false;
                cmbMachine.Enabled = false;
            }
            else if(Convert.ToInt32(cmbDepartment.SelectedValue) == 3)
            {
                txtEstimatedTime.Enabled = true;
                txtOPSetupTime.Enabled = true;
                txtToolSetupTime.Enabled = true;
                txtPartSetupTime.Enabled = true;
                txtIPTime.Enabled = true;
                txtJobUnload.Enabled = true;
                txtFixtureUnload.Enabled = true;
                txtTotalEstimatedTime.Enabled = true;
                txtEstLeaddays.Enabled = false;

                groupBox2.Enabled = true;
                chkLoadAllMachines.Enabled = true;
                lblMachine.Enabled = true;
                cmbMachine.Enabled = true;
            }
            else
            {
                txtEstimatedTime.Enabled = true;
                txtOPSetupTime.Enabled = true;
                txtToolSetupTime.Enabled = true;
                txtPartSetupTime.Enabled = true;
                txtIPTime.Enabled = true;
                txtJobUnload.Enabled = true;
                txtFixtureUnload.Enabled = true;
                txtTotalEstimatedTime.Enabled = true;
                txtEstLeaddays.Enabled = false;

                groupBox2.Enabled = false;
                chkLoadAllMachines.Enabled = false;
                lblMachine.Enabled = false;
                cmbMachine.Enabled = false;
            }
        


        }
        

        private string Load_Instructions(int OPId, string Instruction)
        {
            string Instructions = "";

            return Instructions;

        }

        private void txtTotalEstimatedTime_MouseClick(object sender, MouseEventArgs e)
        {
            //txtTotalEstimatedTime.Text = General.Retrieve_Double(Convert.ToInt32(txtEstimatedTime.Text) + Convert.ToInt32(txtOPSetupTime.Text) + Convert.ToInt32(txtToolSetupTime.Text) + Convert.ToInt32(txtPartSetupTime.Text)).ToString();
        }

        private void txtOPSetupTime_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEstimatedTime_Leave(object sender, EventArgs e)
        {
            funCalculateMinToHrs(General.Val(txtEstimatedTime.Text), lblEstimatedMinsinFormatted);
            totaltime();
        }

        private void funCalculateMinToHrs(double Mins, Label DisplayHrs)
        {
            double Hrs = 0;
            double ReminderMins = 0;
            ReminderMins = Mins % 60;
            Hrs=(int)(Mins/60);
 
            DisplayHrs.Text = Hrs + ":" + ReminderMins;

        }

        public  bool OPS()
        {

            //if (Variabl.OPValidations.Contains(5) == false && Convert.ToInt32(txtOPNo.Text) < 5 && Convert.ToInt32(cmbDepartment.SelectedValue) == 3)
            if (Convert.ToInt32(txtOPNo.Text) < 5 && Convert.ToInt32(cmbDepartment.SelectedValue) == 3)
            {
                MessageBox.Show(Form.ActiveForm, "Machining OP can not Be selected before OP-05.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtOPNo.Text = "";
                return false;

            }

            else if (General.Retrieve_Id("select SProcessid from specialprocess where ProcessName = 'Deburr & Polish'") == Convert.ToInt32(cmbOperation.SelectedValue) ||
                General.Retrieve_Id("select SProcessid from specialprocess where ProcessName = 'Deburring'") == Convert.ToInt32(cmbOperation.SelectedValue) ||
                General.Retrieve_Id("select SProcessid from specialprocess where ProcessName = 'Visual Inspection'") == Convert.ToInt32(cmbOperation.SelectedValue) ||
                //General.Retrieve_Id("select SProcessid from specialprocess where ProcessName = 'PACKING'") == Convert.ToInt32(cmbOperation.SelectedValue) ||
                General.Retrieve_Id("select SProcessid from specialprocess where ProcessName = 'STAGE INSPECTION'") == Convert.ToInt32(cmbOperation.SelectedValue))
            {
                if (Convert.ToInt32(txtOPNo.Text) % 10 == 0 || Convert.ToInt32(txtOPNo.Text) % 5 == 0)
                {
                    return true;
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "OP No  should be divisible by 5 or 10.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    txtOPNo.Text = "";
                    return false;
                }
            }

            else if (Convert.ToInt32(txtOPNo.Text) >= 10 && Convert.ToInt32(txtOPNo.Text) % 10 != 0)
            {
                MessageBox.Show(Form.ActiveForm, "OP No should be divisible by 10.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtOPNo.Text = "";
                return false;
            }
            else
            {
                return true;
            }
        }
        private void totaltime()
        {
           

            double TotMins = General.Val(txtEstimatedTime.Text) + General.Val(txtOPSetupTime.Text) + General.Val(txtToolSetupTime.Text) + General.Val(txtPartSetupTime.Text)  + General.Val(txtIPTime.Text) + General.Val(txtJobUnload.Text) + General.Val(txtFixtureUnload.Text);
            double TotHrs;
            double TotReminderMins;

            //TotReminderMins = TotMins % 60;
            //TotHrs = (int)(TotMins / 60);
            txtTotalEstimatedTime.Text = TotMins.ToString();


        }


        private void txtOPSetupTime_Leave(object sender, EventArgs e)
        {
            funCalculateMinToHrs(General.Val(txtOPSetupTime.Text), lblOpSetupTimeFormatted);
            totaltime();
        }

        private void txtToolSetupTime_Leave(object sender, EventArgs e)
        {
            funCalculateMinToHrs(General.Val(txtToolSetupTime.Text), lblToolSetupTimeFormatted);
            totaltime();
        }

        private void txtPartSetupTime_Leave(object sender, EventArgs e)
        {
            funCalculateMinToHrs(General.Val(txtPartSetupTime.Text), lblPartSetupTimeFormatted);
            totaltime();
        }

        private void txtTotalEstimatedTime_Leave(object sender, EventArgs e)
        {
            funCalculateMinToHrs(General.Val(txtTotalEstimatedTime.Text), lblTotalEsitimatedTimeFormatted);
            totaltime();
        }

        private void txtLoadUnloadOP_Leave(object sender, EventArgs e)
        {
            //funCalculateMinToHrs(General.Val(txtLoadUnloadOP.Text), lblLoadUnloadOPFormatted);
            //totaltime();
        }

        private void txtIPTime_Leave(object sender, EventArgs e)
        {
            funCalculateMinToHrs(General.Val(txtIPTime.Text), lblIPTimeFormatted);
            totaltime();
        }

        private void txtJobUnload_Leave(object sender, EventArgs e)
        {
            funCalculateMinToHrs(General.Val(txtJobUnload.Text), lblJobUnloadFormatted);
            totaltime();
        }

        private void txtFixtureUnload_Leave(object sender, EventArgs e)
        {
            funCalculateMinToHrs(General.Val(txtFixtureUnload.Text), lblFixtureUnlaodFormatted);
            totaltime();
        }

        private void lblInstruction1_Click(object sender, EventArgs e)
        {

            if (rdEnglish.Checked == false && rdKannada.Checked == false)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Language!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            if (rdEnglish.Checked)
            {
                Variabl.gInsturctionInEnglish = true;
            }

            else if (rdKannada.Checked)
            {
                Variabl.gInsturctionInEnglish = false;
            }

            Variabl.gOPInstructionPurpose = "OP-Instructions";
            chfrmOPInstructionList.StartPosition = FormStartPosition.CenterParent;
            chfrmOPInstructionList.ShowDialog(this);
            
            String Instruction;
            txtInstructions1.Text = chfrmOPInstructionList.Gap.Replace("PartCode", General.Retrieve_Name("Select CompRefNo from Item Where ItemId=" + Variabl.gRCItemIdId));
            OPInstructionIdsGrid = chfrmOPInstructionList.OPInstructionIds;


            Variabl.gOPInstructionPurpose = "";
            //for (int i = 0; i < chfrmOPInstructionList.OPTable.Rows.Count; i++)
            //{

            //    Instruction = ","+chfrmOPInstructionList.OPTable.Rows[i]["Instructions"].ToString();

            //    txtInstructions1.Text = Instruction; 
            //}


        }

        private void txtEstimatedTime_TextChanged(object sender, EventArgs e)
        {
            totaltime();
            if (General.Val(txtEstimatedTime.Text) > 0)
                funCalculateMinToHrs(General.Val(txtEstimatedTime.Text), lblTotalEsitimatedTimeFormatted);
        }

        private void lblInstruction2_Click(object sender, EventArgs e)
        {
            chfrmOPInstructionList.StartPosition = FormStartPosition.CenterParent;
            chfrmOPInstructionList.ShowDialog(this);

            txtInstructions2.Text = chfrmOPInstructionList.Gap;
            //OPInstructionIdsGrid = chfrmOPInstructionList.OPInstructionIds;
        }

        

        private void chkLoadAllMachines_CheckedChanged(object sender, EventArgs e)
        {
            if(chkLoadAllMachines.Checked==true)
                General.Load_Combo(cmbMachine, "Select M.MachId,M.MachineSerialNumber from Machine M order by M.MachineSerialNumber");
            else
                General.Load_Combo(cmbMachine, "Select M.MachId,M.MachineSerialNumber from Machine M,ItemMachineDetails IMD Where M.MachId=IMD.MachId and IMD.ItemId=" + Variabl.gRCItemIdId +
                 " order by M.MachineSerialNumber");
        }

        

        private void rdbMidOP_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbMidOP.Checked == true)
            {
                cmbFixtures.SelectedValue = Variabl.gPreviousFixtureId;
                if (Variabl.gPreviousLoadAllMachinesStatus == 1 & Variabl.gGridAddOrUpdate == true)
                {
                    chkLoadAllMachines.Checked = true;
                    chkLoadAllMachines_CheckedChanged(sender, e);
                    cmbMachine.SelectedValue = Variabl.gPreviousMachineId;
                }

                if ( Variabl.gPreviousLoadStatus == "L" || Variabl.gPreviousLoadStatus == "M")
                {
                    rdbMidOP.Checked = true;
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "Cannot select MidOP  because previous MachinigOP loading condition is " + (Variabl.gPreviousLoadStatus == "U" ? "Unload" : "Load & Unload"), "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    rdbMidOP.Checked = false;
                }
            }
            else
            {
                cmbFixtures.SelectedValue = 0;
                cmbMachine.SelectedValue = 0;
            }
        }

        private void rdbUnload_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbUnload.Checked == true)
            {
                cmbFixtures.SelectedValue = Variabl.gPreviousFixtureId;
                if (Variabl.gPreviousLoadAllMachinesStatus == 1 & Variabl.gGridAddOrUpdate == true)
                {
                    chkLoadAllMachines.Checked = true;
                    chkLoadAllMachines_CheckedChanged(sender, e);
                    cmbMachine.SelectedValue = Variabl.gPreviousMachineId;
                }
                if (Variabl.gPreviousLoadStatus == "L" || Variabl.gPreviousLoadStatus == "M")
                {
                    rdbUnload.Checked = true;
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "Cannot select UNLOAD  because previous MachinigOP loading condition is " + (Variabl.gPreviousLoadStatus == "U" ? "Unload" :"Load & Unload"), "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                    rdbUnload.Checked = false;
                }



            }
            else
            {
                cmbFixtures.SelectedValue = 0;
                cmbMachine.SelectedValue = 0;
            }
        }
        //Added new radio button for Potype
        private void rdbManual_CheckedChanged(object sender, EventArgs e)
        {
            if(rdbManual.Checked == true)
            {
                PoType = 1;
            }
        }
        //Added new radio button for Potype
        private void rdbAutomatic_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbAutomatic.Checked == true)
            {
                PoType = 2;
            }
        }

        private void rdbLoad_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbLoad.Checked == true)
            {
                if (Variabl.gPreviousLoadStatus == null || Variabl.gPreviousLoadStatus == ""  || Variabl.gPreviousLoadStatus == "U" || Variabl.gPreviousLoadStatus == "L & U")
                {
                    rdbLoad.Checked = true;
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "Cannot select Load  because previous MachinigOP loading condition is "+ (Variabl.gPreviousLoadStatus == "L"?"Load": "Load & Unload"), "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    rdbLoad.Checked = false;
                }
            }

        }

        private void rdbLoadUnload_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbLoadUnload.Checked == true)
            {
                if (Variabl.gPreviousLoadStatus == null || Variabl.gPreviousLoadStatus == "U" || Variabl.gPreviousLoadStatus == "L & U")
                {
                    rdbLoadUnload.Checked = true;
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "Can not select LOAD & UNLOAD  because previous MachinigOP loading condition is " + (Variabl.gPreviousLoadStatus == "L" ? "Load" : (Variabl.gPreviousLoadStatus == "M"?"MidOP": "Load & Unload")) + "! .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                    rdbLoadUnload.Checked = false;
                }
            }


        }

        private void chkEditInstruction_CheckedChanged(object sender, EventArgs e)
        {
            if(chkEditInstruction.Checked==true)
            {
                txtInstructions1.Enabled = true;
            }
            else
            {
                txtInstructions1.Enabled = false;
            }
        }

        private void cmbFixtures_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if(Convert.ToInt32(cmbFixtures.SelectedValue)>0)
            {
                lblFixtureRev.Text = "Rev:" + General.Retrieve_Name("Select MakeModelRevNo from fixture_details Where ItemId=" + cmbFixtures.SelectedValue);
            }
        }

        private void cmbProcessType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //if(cmbProcessType.Text== "Special Process")
            //{
            //    General.Load_Combo(cmbOperation, "Select SP.SProcessid,CONCAT(P.ProcName,':',SP.ProcessName) As ProcessName from SpecialProcess SP,Process P Where P.ProcId=SP.MainProcessId and SP.DeptId = " + cmbDepartment.SelectedValue + " order by ProcessName");
            //}
        }

        private void cmbProcessType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProcessType.Text == "Special Process")
            {
                //General.Load_Combo(cmbOperation, "Select SP.SProcessid,CONCAT(P.ProcName,':',SP.ProcessName) As ProcessName from SpecialProcess SP,Process P Where P.ProcId=SP.MainProcessId and P.ProcessType=0 and SP.RCProcess=true order by ProcessName");
                General.Load_Combo(cmbOperation, "Select SP.SProcessid,SP.ProcessName As ProcessName from SpecialProcess SP,Process P Where P.ProcId=SP.MainProcessId and P.ProcessType=0 and SP.RCProcess=true order by ProcessName");
            }
            else if (cmbProcessType.Text == "Machine Process")
            {
                //General.Load_Combo(cmbOperation, "Select SP.SProcessid,CONCAT(P.ProcName,':',SP.ProcessName) As ProcessName from SpecialProcess SP,Process P Where P.ProcId=SP.MainProcessId and P.ProcessType=1 and SP.RCProcess=true order by ProcessName");
                General.Load_Combo(cmbOperation, "Select SP.SProcessid,SP.ProcessName As ProcessName from SpecialProcess SP,Process P Where P.ProcId=SP.MainProcessId and P.ProcessType=1 and SP.RCProcess=true order by ProcessName");
            }
            else if (cmbProcessType.Text == "General Process")
            {
                //General.Load_Combo(cmbOperation, "Select ProcID,ProcName from Process Where ProcessType=2 order by ProcName");
                //General.Load_Combo(cmbOperation, "Select SP.SProcessid,CONCAT(P.ProcName,':',SP.ProcessName) As ProcessName from SpecialProcess SP,Process P Where P.ProcId=SP.MainProcessId and P.ProcessType=2 and SP.RCProcess=true order by ProcessName");
                General.Load_Combo(cmbOperation, "Select SP.SProcessid,SP.ProcessName As ProcessName from SpecialProcess SP,Process P Where P.ProcId=SP.MainProcessId and P.ProcessType=2 and SP.RCProcess=true order by ProcessName");
            }
        }

        private void cmbFixtures_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) { return; }
            string text = cmbFixtures.GetItemText(cmbFixtures.Items[e.Index]);
            e.DrawBackground();
            using (SolidBrush br = new SolidBrush(e.ForeColor))
            {
                e.Graphics.DrawString(text, e.Font, br, e.Bounds);
            }
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                toolTip1.Show(text, cmbFixtures, e.Bounds.Right, e.Bounds.Bottom);
            }
            e.DrawFocusRectangle();
        }

        private void cmbFixtures_DropDownClosed(object sender, EventArgs e)
        {
            toolTip1.Hide(cmbFixtures);
        }

        private void label13_Click(object sender, EventArgs e)
        {
            Variabl.gOPInstructionPurpose = "SpecialProcess";
            txtSPInstructions.Text = "";
            chfrmOPInstructionList.StartPosition = FormStartPosition.CenterParent;
            chfrmOPInstructionList.ShowDialog(this);

            txtSPInstructions.Text = chfrmOPInstructionList.Gap;

            Variabl.gOPInstructionPurpose = "";

        }

        private void cmbOperation_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
    
  }



