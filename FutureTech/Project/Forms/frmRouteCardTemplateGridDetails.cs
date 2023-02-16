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

namespace eTrans.Forms
{
    public partial class frmRouteCardTemplateGridDetails : Form
    {

        clsPurchaseIndentGridDetails objpurchIndentGridDetails = new clsPurchaseIndentGridDetails();
        clsVPurchaseIndentGridDeatils objVpurchaseIndentGridDetails = new clsVPurchaseIndentGridDeatils();

        frmOPInstructionList chfrmOPInstructionList = new frmOPInstructionList();

        public int SLNO { get; set; }
        public int OPId { get; set; }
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

        public int FixtureItemId { get; set; }

        public int StatusValue { get; set; }

        public string EstLoadUnloadOP  { get; set; }
        public string EstIPTime { get; set; }
        public string EstJobUnload { get; set; }
        public string EstFixtureUnload { get; set; }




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
            General.Load_Combo(cmbDepartment, "Select Id,DeptName from Department order by DeptName");
            General.Load_Combo(cmbFixtures, "Select ItemId,ItemCode from item where CategoryCode = "+ 23 +" order by ItemCode");

            lblEstimatedMinsinFormatted.Text = "0.00";
            lblOpSetupTimeFormatted.Text = "0.00";
            lblToolSetupTimeFormatted.Text = "0.00";
            lblPartSetupTimeFormatted.Text = "0.00";
            lblTotalEsitimatedTimeFormatted.Text = "0.00";
            lblLoadUnloadOPFormatted.Text = "0.00";
            lblIPTimeFormatted.Text = "0.00";
            lblJobUnloadFormatted.Text = "0.00";
            lblFixtureUnlaodFormatted.Text = "0.00";


            if (Variabl.gGridAddOrUpdate == true)
            {

                btnAdd.Text = "&Add";

                txSlNo.Text = (Variabl.gPGridSlNo + 1).ToString();
                txtRTCId.Text = Variabl.gRouteCardTemplateId.ToString();
                txtNestingQty.Text = "1";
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
                cmbOperation.SelectedValue = Variabl.gOperationId;
                cmbOperation_SelectionChangeCommitted(null, null);
                cmbFixtures.SelectedValue = Variabl.gFixtureItemId;
                if(Variabl.StatusValue == 1 )
                {
                    rdbContinue.Checked = true;
                }
                else if(Variabl.StatusValue == 2 )
                {
                    rdbReload.Checked = true;
                }
                else if (Variabl.StatusValue == 3)
                {
                    rbdUnload.Checked = true;
                }



                string text = General.Retrieve_Name(" select R.InstructionsIDs from RC_OP_Ref R Where R.OPId = " + Variabl.gOperationId + " and ItemId=" + Variabl.gRCItemIdId);
                if (text.Length > 0)
                {
                    string s = text;
                    if (text.Contains(",") == true)
                    {
                        string[] values = s.Split(',');

                        for (int i = 0; i < values.Length; i++)
                        {
                            values[i] = values[i].Trim();

                            if (txtInstructions1.Text == "" | txtInstructions1.Text == null)
                                txtInstructions1.Text = General.Retrieve_Name("Select O.InstructEnglish from opinstructions O Where  O.OPInstructionId = " + values[i]).Replace("PartCode",General.Retrieve_Name("Select CompRefNo from Item Where ItemId=" + Variabl.gRCItemIdId));
                            else
                                txtInstructions1.Text = txtInstructions1.Text + Environment.NewLine +
                                    General.Retrieve_Name("Select O.InstructEnglish from opinstructions O Where  O.OPInstructionId = " + values[i].Replace("PartCode", General.Retrieve_Name("Select CompRefNo from Item Where ItemId=" + Variabl.gRCItemIdId)));

                        }
                    }
                    else
                    {
                        txtInstructions1.Text = General.Retrieve_Name("Select O.InstructEnglish from opinstructions O Where  O.OPInstructionId = " + text).Replace("PartCode", General.Retrieve_Name("Select CompRefNo from Item Where ItemId=" + Variabl.gRCItemIdId));
                    }
                }

                       
                
                //txtVerification.Text = Convert.ToString(Table.Rows[0]["Ve"].ToString());
                txtInstructions2.Text = General.Retrieve_Name(" select Instructions2 from RC_OP_Ref Where OPId = " + Variabl.gOperationId + " and ItemId=" + Variabl.gRCItemIdId);
                txtSPInstructions.Text = General.Retrieve_Name(" select SPInstructions from RC_OP_Ref Where OPId = " + Variabl.gOperationId + " and ItemId=" + Variabl.gRCItemIdId);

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
                        FixtureItemId = Convert.ToInt32(cmbFixtures.SelectedValue);
                        if(rdbContinue.Checked)
                        {
                            StatusValue = 1;
                        }
                        else if(rdbReload.Checked )
                        {
                            StatusValue = 2;
                        }
                        else if (rbdUnload.Checked)
                        {
                            StatusValue = 3;
                        }
                        EstLoadUnloadOP = txtLoadUnloadOP.Text;
                        EstIPTime = txtIPTime.Text;
                        EstJobUnload = txtJobUnload.Text;
                        EstFixtureUnload = txtFixtureUnload.Text;



                        


                    }
                    this.Close();
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }


        }
        public bool isvalid()
        {
            if (string.IsNullOrEmpty(cmbOperation.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Operation!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbOperation.Enabled == true)
                {
                    cmbOperation.Focus();
                }
                return false;
            }
            else if (txtOPNo.Text.Length <= 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter OP Number ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtOPNo.Focus();
                return false;
            }
            //else if (General.Chk_Rec_Exist("Select * from PurchaseIndentSub Where IndentId =  " + Variabl.gPurchaseIndentId + " and ItemId = " + cmbOperation.SelectedValue + "") == true && Variabl.gGridAddOrUpdate == true)
            //{
            //    MessageBox.Show(Form.ActiveForm, "  Part Name Already Exist For this Indent", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    return false;
            //}
            else
            {
                return true;
            }


        }

        private void btnQuit_Click(object sender, EventArgs e)
        {


            General.CloseForm(this);
            OPId = 0;
        }


        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            //{
            //    e.Handled = true;
            //}
        }

        



        private void cmbOperation_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbOperation.SelectedValue) > 0)
            {
                if (General.Retrieve_Id("Select P.ProcessType from Process P,SpecialProcess SP Where P.ProcId=SP.MainProcessId and SP.SProcessid=" + cmbOperation.SelectedValue) == 0)
                {
                    txtSPInstructions.Text = General.Retrieve_Name("Select Instructions1 from SpecialProcess Where SProcessId = " + cmbOperation.SelectedValue);
                }
                //txtInstructions1.Text = Load_Instructions(Convert.ToInt32(cmbOperation.SelectedValue), "Instructions1");
               // txtInstructions1.Text = General.Retrieve_Name("Select Instructions1 from SpecialProcess Where SProcessId = " + cmbOperation.SelectedValue).Replace("  ",Environment.NewLine);
                //txtInstructions2.Text = General.Retrieve_Name("Select Instructions2 from SpecialProcess Where SProcessId = " + cmbOperation.SelectedValue);
               // txtInstructions1.Text = General.Retrieve_Name("Select O.InstructEnglish from opinstructions O, RC_OP_Ref R Where OPInstructionId = " + cmbOperation.SelectedValue).Replace("  ", Environment.NewLine);     
            }

        }

        

        private void cmbDepartment_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbDepartment.SelectedValue) > 0)
            {
                General.Load_Combo(cmbOperation, "Select SP.SProcessid,CONCAT(P.ProcName,':',SP.ProcessName) As ProcessName from SpecialProcess SP,Process P Where P.ProcId=SP.MainProcessId and SP.DeptId = " + cmbDepartment.SelectedValue + " order by ProcessName");
                General.Load_Combo(cmbOperator, "Select EmpId,EmpName from Staff Where Dept Like '%" + cmbDepartment.SelectedText + "%' Order by EmpName");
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
        private void totaltime()
        {
           

            double TotMins = General.Val(txtEstimatedTime.Text) + General.Val(txtOPSetupTime.Text) + General.Val(txtToolSetupTime.Text) + General.Val(txtPartSetupTime.Text) + General.Val(txtLoadUnloadOP.Text) + General.Val(txtIPTime.Text) + General.Val(txtJobUnload.Text) + General.Val(txtFixtureUnload.Text);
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
            funCalculateMinToHrs(General.Val(txtLoadUnloadOP.Text), lblLoadUnloadOPFormatted);
            totaltime();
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

            chfrmOPInstructionList.StartPosition = FormStartPosition.CenterParent;
            chfrmOPInstructionList.ShowDialog(this);
            
            String Instruction;
            txtInstructions1.Text = chfrmOPInstructionList.Gap.Replace("PartCode", General.Retrieve_Name("Select CompRefNo from Item Where ItemId=" + Variabl.gRCItemIdId));
            OPInstructionIdsGrid = chfrmOPInstructionList.OPInstructionIds;

            
            
            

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
    
        
        
       
    }
    
  }



