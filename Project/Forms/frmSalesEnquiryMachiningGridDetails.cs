using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class frmSalesEnquiryMachiningGridDetails : Form
    {
        clsSalesEnquiryMachiningGridDetails objSalesEnqiryMachiningGridDetails = new clsSalesEnquiryMachiningGridDetails();
        public frmSalesEnquiryMachiningGridDetails()
        {
            InitializeComponent();
        }

        private void frmSalesEnquiryMachiningGridDetails_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();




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
            int Count = 0;
            //Dim Perhour As Integer = Min
            //Dim objVGridDetails As New clsVSalesEnquiryMachiningGridDetails()
            txtMachiningTypeCost.Text = "0";
            txtFixtureCost.Text = "0";
            txtToolingCost.Text = "0";
            txtMachiningCost.Text = "0";
            txtAddOnCost.Text = "0";
            txtSetupCost.Text = "0";
            txtCuttingToolHrlyrate.Text = "0";
            txtOPSetupMin.Text = "0";
            txtJobSetupMins.Text = "0";
            txtMachiningMins.Text = "0";
            // MachiningCostCal()

            txtCuttingToolHrlyrate.Text = "0";
            txtMachineWearMarkup.Text = "0";
            txtMachineWearMarkUpCost.Text = "0";

            //txtNoOfHoles.Text = "0";
            //txtTimeInMin.Text = "0";
            txtAccurateHoles.Text = "0";
            txtAccurateHoleMin.Text = "0";
            txtThreadHoles.Text = "0";
            txtThreadedHoleMin.Text = "0";
            txtTotalMachiningMin.Text = "0";
            txtNoOfFixtureHrs.Text = "0";
            txtFixtureRate.Text = "0";
            txtSpecialToolCost.Text = "0";
            txtSpecialToolCostComment.Text = "";


            objSalesEnqiryMachiningGridDetails.LoadComboDefaults(cmbMachiningOP, cmbMachineType);
            DataTable Table1 = General.Get_DBRec_Details("Select * from EnquirySalesSub Where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " and AssemblyId =" + Variabl.gSalesEnquiryAssyId);
            txtBatchSize.Text = Convert.ToString(Table1.Rows[0]["BatchSize"]);
            if (Variabl.gGridAddOrUpdate == true)
            {
                btnAdd.Text = "&Add";
                Count = General.Retrieve_Id("Select count(*) from EnquirySalesMachiningDetails where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " and AssemblyId =" + Variabl.gSalesEnquiryAssyId) + 1;
                txtSlNo.Text = Count.ToString();
            }
            else
            {
                DataTable Table = General.Get_DBRec_Details("Select * from EnquirySalesMachiningDetails where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " and SlNo = " + Variabl.gGridSlNo  +" and AssemblyId =" + Variabl.gSalesEnquiryAssyId);
                btnAdd.Text = "&Update";
                txtSlNo.Text = Variabl.gGridSlNo.ToString();
                cmbMachiningOP.Text = Convert.ToString(Table.Rows[0]["MachiningOP"]);
                txtFixtureCost.Text = Convert.ToString(Table.Rows[0]["FixtureCost"]);
                txtToolingCost.Text = Convert.ToString(Table.Rows[0]["ToolingCost"]);
                txtMachiningCost.Text = Convert.ToString(Table.Rows[0]["MachiningCost"]);
                txtAddOnCost.Text = Convert.ToString(Table.Rows[0]["AddOnCost"]);
                txtSetupCost.Text = Convert.ToString(Table.Rows[0]["SetupCost"]);
                txtTotalCost.Text = Convert.ToString(Table.Rows[0]["TotalCost"]);
                cmbMachineType.Text = Convert.ToString(Table.Rows[0]["MachinigType"]);
                txtMachiningTypeCost.Text = Convert.ToString(Table.Rows[0]["MachiningTypeCost"]);
                txtOPSetupMin.Text = Convert.ToString(Table.Rows[0]["OPSetupMins"]);
                txtJobSetupMins.Text = Convert.ToString(Table.Rows[0]["JobSetupMins"]);
                txtMachiningMins.Text = Convert.ToString(Table.Rows[0]["MachiningMins"]);
                txtAddOnCostComment.Text = Convert.ToString(Table.Rows[0]["AddOnCostComment"]);
                txtCuttingToolHrlyrate.Text = Convert.ToString(Table.Rows[0]["CuttingToolHrlyrate"]);
                txtMachineWearMarkup.Text = Convert.ToString(Table.Rows[0]["MachineWearMarkup"]);
                //txtNoOfHoles.Text = Convert.ToString(Table.Rows[0]["NoOfHoles"]);
                //txtTimeInMin.Text = Convert.ToString(Table.Rows[0]["TimeInMin"]);
                txtAccurateHoles.Text = Convert.ToString(Table.Rows[0]["AccurateHoles"]);
                txtAccurateHoleMin.Text = Convert.ToString(Table.Rows[0]["AccurateHoleMin"]);
                txtThreadHoles.Text = Convert.ToString(Table.Rows[0]["ThreadHoles"]);
                txtThreadedHoleMin.Text = Convert.ToString(Table.Rows[0]["ThreadedHoleMin"]);
                txtTotalMachiningMin.Text = Convert.ToString(Table.Rows[0]["TotalMachiningMin"]);
                txtNoOfFixtureHrs.Text = Convert.ToString(Table.Rows[0]["NoOfFixtureHrs"]);
                txtFixtureRate.Text = Convert.ToString(Table.Rows[0]["FixtureRate"]);
                txtSpecialToolCost.Text = Convert.ToString(Table.Rows[0]["SpecialToolCost"]);
                txtSpecialToolCostComment.Text = Convert.ToString(Table.Rows[0]["SpecialToolCostComment"]);

            }
            
           
            funSetUpCostCalculation();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //if (General.Chk_Rec_Exist("Select * from EnquirySalesMachiningDetails Where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " and MachiningOP = " + cmbMachiningOP.Text + " and AssemblyId =" + Variabl.gSalesEnquiryAssyId) == true)
            //{
            //    MessageBox.Show(Form.ActiveForm, " Machining OP Already Exist For This Part Name", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //}
            //else
            //{
                clsVSalesEnquiryMachiningGridDetails objVGridDetails = new clsVSalesEnquiryMachiningGridDetails();

                objVGridDetails.SlNo = Convert.ToInt32(txtSlNo.Text);
                objVGridDetails.MachiningOP = cmbMachiningOP.Text;
                objVGridDetails.MachineType = cmbMachineType.Text;
                objVGridDetails.MachiningTypeCost = Convert.ToDouble(txtMachiningTypeCost.Text);
                objVGridDetails.FixtureCost = Convert.ToDouble(txtFixtureCost.Text);
                objVGridDetails.OPSetupMin = Convert.ToDouble(txtOPSetupMin.Text);
                objVGridDetails.ToolingCost = Convert.ToDouble(txtToolingCost.Text);
                objVGridDetails.JobSetupMins = Convert.ToDouble(txtJobSetupMins.Text);
                objVGridDetails.MachiningCost = Convert.ToDouble(txtMachiningCost.Text);
                objVGridDetails.MachiningMins = Convert.ToDouble(txtMachiningMins.Text);
                objVGridDetails.AddOnCost = Convert.ToDouble(txtAddOnCost.Text);
                objVGridDetails.AddOnCostComment = txtAddOnCostComment.Text;
                objVGridDetails.TotalCost = Convert.ToDouble(txtCuttingToolHrlyrate.Text);

                objVGridDetails.CuttingToolHrlyrate = Convert.ToDouble(txtCuttingToolHrlyrate.Text);
                objVGridDetails.MachineWearMarkup = Convert.ToDouble(txtMachineWearMarkup.Text);
                //objVGridDetails.NoOfHoles = Convert.ToDouble(txtNoOfHoles.Text);
                //objVGridDetails.TimeInMin = Convert.ToDouble(txtTimeInMin.Text);

                objVGridDetails.SetupCost = Convert.ToDouble(txtSetupCost.Text);
                objVGridDetails.TotalCost = Convert.ToDouble(txtTotalCost.Text);

                objVGridDetails.AccurateHoles = Convert.ToDouble(txtAccurateHoles.Text);
                objVGridDetails.AccurateHoleMin = Convert.ToDouble(txtAccurateHoleMin.Text);
                objVGridDetails.ThreadHoles = Convert.ToDouble(txtThreadHoles.Text);
                objVGridDetails.ThreadedHoleMin = Convert.ToDouble(txtThreadedHoleMin.Text);
                objVGridDetails.TotalMachiningMin = Convert.ToDouble(txtTotalMachiningMin.Text);
                objVGridDetails.NoOfFixtureHrs = Convert.ToDouble(txtNoOfFixtureHrs.Text);
                objVGridDetails.FixtureRate = Convert.ToDouble(txtFixtureRate.Text);
                objVGridDetails.SpecialToolCost = Convert.ToDouble(txtSpecialToolCost.Text);
                objVGridDetails.SpecialToolCostComment = txtSpecialToolCostComment.Text;                                                                                                                                                                                                                            




                if (btnAdd.Text == "&Add")
                {
                    if (IsValid() == true)
                    {
                        DialogResult res = MessageBox.Show("Do you want to save data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        if (res == DialogResult.Yes)
                        {
                            if (objSalesEnqiryMachiningGridDetails.SaveMachiningDetails(objVGridDetails) == true) // && objSalesEnqiryMachiningGridDetails.UpdateMainTable(objVGridDetails) == true)
                            {
                                General.Insert_Update_Delete("Update EnquirySalesSub Set MachiningOPDetialsCount = MachiningOPDetialsCount + 1 Where EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gSalesEnquiryItemId + " and AssemblyId =" + Variabl.gSalesEnquiryAssyId);

                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                            }
                            else
                            {
                                MessageBox.Show(Form.ActiveForm, "Information Not Saved. Please try again!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                            }

                        }
                    }
                    else
                    {
                        return;
                    }

                }
                else if (btnAdd.Text == "&Update")
                {
                    DialogResult res = MessageBox.Show("Do you want to update data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                    if (objSalesEnqiryMachiningGridDetails.UpdateMachiningDetails(objVGridDetails) == true) // && objSalesEnqiryMachiningGridDetails.UpdateMainTable(objVGridDetails) == true)
                    {

                        MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    }
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Not Updated. Please try again!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }
                }
            //}

            this.Close();

        }

        private void OPValidation()
        {
            General.Get_DBRec_Details("select MachiningOP from EnquirySalesMachiningDetails where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " ");


        }

        private bool IsValid()
        {
            if (string.IsNullOrEmpty(cmbMachiningOP.Text))
            {
                MessageBox.Show(Form.ActiveForm, "No data to Save!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;

            }
            else if (Convert.ToDouble(string.CompareOrdinal(txtAddOnCost.Text, "0") > 0) != 0 && string.IsNullOrEmpty(txtAddOnCostComment.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please enter Addon Cost Comment for Addon Cost", "e-Trance", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtAddOnCostComment.Focus();
                return false;
            }
            return true;
        }



        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void cmbMachineType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbMachineType.SelectedIndex >= 0)
            {

                txtMachiningTypeCost.Text = General.Retrieve_Name("select  Rate from Machine where MachId = " + cmbMachineType.SelectedValue + "");
            }

        }

        private void txtMachiningTypeCost_TextChanged(object sender, EventArgs e)
        {
            if (txtMachiningTypeCost.Text != "" && txtMachiningTypeCost.Text != " ")
            {
                funMachiningCostCal();
                funSetUpCostCalculation();
                funCalcMachiningWearmarkUpCost();
            }
        }

        private void funMachiningCostCal()
        {

                if (txtJobSetupMins.Text != "" && txtJobSetupMins.Text != " " && txtMachiningTypeCost.Text != "" && txtMachiningTypeCost.Text != " " && txtMachiningMins.Text != "" && txtMachiningMins.Text != " ")
                {
                    double MachiningperMinCost, ActualMachiningPerMinCost,AfterBatchsize;
                    MachiningperMinCost = ((Convert.ToDouble(txtMachiningTypeCost.Text) / 60) * (Convert.ToDouble(txtOPSetupMin.Text)));
                    //ActualMachiningPerMinCost = MachiningperMinCost * Convert.ToDouble(txtOPSetupMin.Text);
                    AfterBatchsize = MachiningperMinCost / Convert.ToDouble(txtBatchSize.Text);

                    //txtMachiningCost.Text = (AfterBatchsize + ((Convert.ToDouble(txtMachiningTypeCost.Text) / 60) * ((Convert.ToDouble(txtTotalMachiningMin.Text) + Convert.ToDouble(txtJobSetupMins.Text))))).ToString("0.00");
                    txtMachiningCost.Text = ((General.Val(txtGenMachiningMin.Text) * ((General.Val(txtMachiningTypeCost.Text))/60))+General.Val(txtSpecialToolCost.Text)) .ToString("0.00");
                }
   
        }


        private void funSetUpCostCalculation()
        {
            //if (txtOPSetupMin.Text != "" && txtOPSetupMin.Text != " " && txtMachiningTypeCost.Text != "" && txtMachiningTypeCost.Text != " ")
            //{

            //    txtSetupCost.Text = ((Convert.ToDouble(txtMachiningTypeCost.Text) / 60) * Convert.ToDouble(txtOPSetupMin.Text)).ToString("0.00");
            //    //return (Convert.ToDouble(txtSetupCost.Text));


            //}
            if (General.Val(txtOPSetupMin.Text) > 0 & General.Val(txtBatchSize.Text) > 0 & General.Val(txtJobSetupMins.Text) > 0 & General.Val(txtMachiningTypeCost.Text)>0)
            {


                //return (Convert.ToDouble(txtSetupCost.Text));
                //txtSetupCost.Text = ((Convert.ToDouble(txtBatchSize.Text) / 60) * Convert.ToDouble(txtOPSetupMin.Text)).ToString("0.00");
                txtSetupCost.Text = (((General.Val(txtOPSetupMin.Text) / General.Val(txtBatchSize.Text)) + Convert.ToDouble(txtJobSetupMins.Text)) * (General.Val(txtMachiningTypeCost.Text)/60)).ToString("0.00");

            }

        }

        private void txtJobSetupMins_TextChanged(object sender, EventArgs e)
        {
            FunCalculateTotlaMachiningMin();
            funMachiningCostCal();
            funSetUpCostCalculation();

        }

        private void txtMachiningMins_TextChanged(object sender, EventArgs e)
        {
            if (txtMachiningMins.Text != "" && txtMachiningMins.Text != " ")
            {
                funCalcGenMachiningMin();
                funMachiningCostCal();
                FunCalculateTotlaMachiningMin();
            }
        }

        private void txtOPSetupMin_TextChanged(object sender, EventArgs e)
        {
            if (txtOPSetupMin.Text != "" && txtOPSetupMin.Text != " ")
            {
                funMachiningCostCal();
                funSetUpCostCalculation();
                FunCalculateTotlaMachiningMin();

            }
        }

        private void funTotalCalculation()
        {
            if (txtAddOnCost.Text != "" && txtAddOnCost.Text != " " && txtMachiningCost.Text != "" && txtMachiningCost.Text != " ")
            {
                txtTotalCost.Text = (Convert.ToDouble(txtMachiningCost.Text) + Convert.ToDouble(txtAddOnCost.Text) + Convert.ToDouble(txtSetupCost.Text) + General.Val(txtCuttingToolHrlyrate.Text) + General.Val(txtMachineWearMarkUpCost.Text)).ToString("0.00");

                //INSTANT C# NOTE: Inserted the following 'return' since all code paths must return a value in C#:
                // return (Convert.ToDouble(txtTotalCost.Text));
            }
        }

        private void txtMachiningCost_TextChanged(object sender, EventArgs e)
        {
            funTotalCalculation();
            funCalcMachiningWearmarkUpCost();
        }

        private void txtAddOnCost_TextChanged(object sender, EventArgs e)
        {
            funTotalCalculation();
        }


        // to calculate markup cost= machining cost*markup% ===== shweta //
        private void funCalcMachiningWearmarkUpCost()
        {
            if (txtMachineWearMarkup.Text != "" && txtMachineWearMarkup.Text != " " && txtMachiningCost.Text != "" && txtMachiningCost.Text != " ")
            {
                txtMachineWearMarkUpCost.Text = (((Convert.ToDouble(txtMachiningTypeCost.Text) * (Convert.ToDouble(txtMachineWearMarkup.Text) / 100))/60)*General.Val(txtGenMachiningMin.Text)).ToString("0.00");

                //INSTANT C# NOTE: Inserted the following 'return' since all code paths must return a value in C#:
                // return (Convert.ToDouble(txtTotalCost.Text));
            }
        }

        // to calculateAccurateHoles= tNoOfHoles*TimeInMin% ===== shweta //
        //private void funCalcAccurateHoles()
        //{
        //    if (txtNoOfHoles.Text != "" && txtNoOfHoles.Text != " " && txtTimeInMin.Text != "" && txtTimeInMin.Text != " ")
        //    {
        //        txtAccurateHoles.Text = (Convert.ToDouble(txtNoOfHoles.Text) * Convert.ToDouble(txtTimeInMin.Text)).ToString("0.00");

        //        //INSTANT C# NOTE: Inserted the following 'return' since all code paths must return a value in C#:
        //        // return (Convert.ToDouble(txtTotalCost.Text));
        //    }
        //}


        // to calculateThreadHoles= tNoOfHoles*TimeInMin% ===== shweta //
        //private void funCalcThreadHoles()
        //{
        //    if (txtNoOfHoles.Text != "" && txtNoOfHoles.Text != " " && txtTimeInMin.Text != "" && txtTimeInMin.Text != " ")
        //    {
        //        txtThreadHoles.Text = (Convert.ToDouble(txtNoOfHoles.Text) * Convert.ToDouble(txtTimeInMin.Text)).ToString("0.00");

        //        //INSTANT C# NOTE: Inserted the following 'return' since all code paths must return a value in C#:
        //        // return (Convert.ToDouble(txtTotalCost.Text));
        //    }
        //}

        private void txtMachineWearMarkup_TextChanged(object sender, EventArgs e)
        {
            funCalcMachiningWearmarkUpCost();
        }

        private void txtNoOfHoles_TextChanged(object sender, EventArgs e)
        {
            //funCalcAccurateHoles();
            //funCalcThreadHoles();
        }

        private void txtTimeInMin_TextChanged(object sender, EventArgs e)
        {
            //funCalcAccurateHoles();
            //funCalcThreadHoles();
        }

        private void txtAccurateHoles_TextChanged(object sender, EventArgs e)
        {
            FunCalculateTotlaMachiningMin();
        }

        private void FunCalculateTotlaMachiningMin()
        {
            //if (General.Val(txtAccurateHoleMin.Text)>0 | txtAccurateHoles.Text != "" && txtThreadedHoleMin.Text != "" && txtThreadHoles.Text != "")
            //{
                //txtTotalMachiningMin.Text = ((Convert.ToDouble(txtAccurateHoles.Text) * Convert.ToDouble(txtAccurateHoleMin.Text)) + (Convert.ToDouble(txtThreadHoles.Text) * Convert.ToDouble(txtThreadedHoleMin.Text)) + Convert.ToDouble(txtMachiningMins.Text)).ToString("0.00");
            txtTotalMachiningMin.Text = (((General.Val(txtOPSetupMin.Text) / General.Val(txtBatchSize.Text)) + General.Val(txtJobSetupMins.Text)) + General.Val(txtGenMachiningMin.Text)).ToString("0.00");
            //}
        }


        private void txtThreadHoles_TextChanged(object sender, EventArgs e)
        {
            FunCalculateTotlaMachiningMin();
        }

        private void txtAccurateHoleMin_TextChanged(object sender, EventArgs e)
        {
            if (General.Val(txtAccurateHoleMin.Text)>0)
            {
                funCalcGenMachiningMin();
                FunCalculateTotlaMachiningMin();
            }
        }

        private void funCalcGenMachiningMin()
        {
            if (General.Val(txtMachiningMins.Text)>0 | General.Val(txtAccurateHoleMin.Text)>0 | General.Val(txtThreadedHoleMin.Text)>0)
                txtGenMachiningMin.Text = (Convert.ToDouble(txtMachiningMins.Text) + Convert.ToDouble(txtAccurateHoleMin.Text) + Convert.ToDouble(txtThreadedHoleMin.Text)).ToString("0.00");
        }

        private void txtThreadedHoleMin_TextChanged(object sender, EventArgs e)
        {
            if (txtThreadedHoleMin.Text != "" && txtThreadedHoleMin.Text != "")
            {
                funCalcGenMachiningMin();
                FunCalculateTotlaMachiningMin();
            }

        }

        private void txtFixtureCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtToolingCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtAddOnCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtAccurateHoles_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtAccurateHoleMin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtThreadHoles_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtThreadedHoleMin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtMachiningTypeCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtOPSetupMin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtJobSetupMins_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtJobSetupMins_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtMachiningMins_KeyDown(object sender, KeyEventArgs e)
        {
           
        }

        private void txtTotalMachiningMin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtMachiningMins_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtMachiningCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtSetupCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtCuttingToolHrlyrate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtMachineWearMarkup_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtTotalMachiningMin_TextChanged(object sender, EventArgs e)
        {
            funMachiningCostCal();
        }

        private void txtBatchSize_TextChanged(object sender, EventArgs e)
        {
            funSetUpCostCalculation();
            funMachiningCostCal();

        }

        private void txtMachiningTypeCost_Validated(object sender, EventArgs e)
        {
            double MachiningTypeCost = 0;
            MachiningTypeCost = Convert.ToDouble(General.Retrieve_Name("select  Rate from Machine where MachId = " + cmbMachineType.SelectedValue + ""));

            if (Convert.ToDouble(txtMachiningTypeCost.Text) < MachiningTypeCost)
            {
                MessageBox.Show(Form.ActiveForm, "MachiningTypeCost Should Not be Less than the" + MachiningTypeCost, "e-Trance", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }
        }

        private void txtMachineWearMarkUpCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtAccurateHoles_Leave(object sender, EventArgs e)
        {
            txtAccurateHoles.Text = General.AddZeroInFirstPlace(txtAccurateHoles.Text);
        }

        private void txtAccurateHoleMin_Leave(object sender, EventArgs e)
        {
            txtAccurateHoleMin.Text = General.AddZeroInFirstPlace(txtAccurateHoleMin.Text);
        }

        private void txtThreadHoles_Leave(object sender, EventArgs e)
        {
            txtThreadHoles.Text = General.AddZeroInFirstPlace(txtThreadHoles.Text);
        }

        private void txtThreadedHoleMin_Leave(object sender, EventArgs e)
        {
            txtThreadedHoleMin.Text = General.AddZeroInFirstPlace(txtThreadedHoleMin.Text);
        }

        private void txtMachiningTypeCost_Leave(object sender, EventArgs e)
        {
            txtMachiningTypeCost.Text = General.AddZeroInFirstPlace(txtMachiningTypeCost.Text);
        }

        private void txtOPSetupMin_Leave(object sender, EventArgs e)
        {
            txtOPSetupMin.Text = General.AddZeroInFirstPlace(txtOPSetupMin.Text);
        }

        private void txtJobSetupMins_Layout(object sender, LayoutEventArgs e)
        {
            txtJobSetupMins.Text = General.AddZeroInFirstPlace(txtJobSetupMins.Text);
        }

        private void txtMachiningMins_Leave(object sender, EventArgs e)
        {
            txtMachiningMins.Text = General.AddZeroInFirstPlace(txtMachiningMins.Text);
        }

        private void txtTotalMachiningMin_Leave(object sender, EventArgs e)
        {
            txtTotalMachiningMin.Text = General.AddZeroInFirstPlace(txtTotalMachiningMin.Text);
        }

        private void txtMachiningCost_Leave(object sender, EventArgs e)
        {
            txtMachiningCost.Text = General.AddZeroInFirstPlace(txtMachiningCost.Text);
        }

        private void txtBatchSize_Leave(object sender, EventArgs e)
        {
            txtBatchSize.Text = General.AddZeroInFirstPlace(txtBatchSize.Text);
        }

        private void txtSetupCost_Leave(object sender, EventArgs e)
        {
            txtSetupCost.Text = General.AddZeroInFirstPlace(txtSetupCost.Text);
        }

        private void txtCuttingToolHrlyrate_Leave(object sender, EventArgs e)
        {
            txtCuttingToolHrlyrate.Text = General.AddZeroInFirstPlace(txtCuttingToolHrlyrate.Text);
        }

        private void txtMachineWearMarkup_Leave(object sender, EventArgs e)
        {
            txtMachineWearMarkup.Text = General.AddZeroInFirstPlace(txtMachineWearMarkup.Text);
        }

        private void txtMachineWearMarkUpCost_Leave(object sender, EventArgs e)
        {
            txtMachineWearMarkUpCost.Text = General.AddZeroInFirstPlace(txtMachineWearMarkUpCost.Text);
        }

        private void txtFixtureCost_Leave(object sender, EventArgs e)
        {
            txtFixtureCost.Text = General.AddZeroInFirstPlace(txtFixtureCost.Text);
        }

        private void txtToolingCost_Leave(object sender, EventArgs e)
        {
            txtToolingCost.Text = General.AddZeroInFirstPlace(txtToolingCost.Text);
        }

        private void txtAddOnCost_Leave(object sender, EventArgs e)
        {
            txtToolingCost.Text = General.AddZeroInFirstPlace(txtToolingCost.Text);
        }

        private void label16_MouseHover(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void label16_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void label16_Click(object sender, EventArgs e)
        {
            Variabl.gMachiningHoles = "Accurate Holes";
            FrmSalesEnquiryMachiningAccurateHoles chFrmSalesEnquiryMachiningAccurateHoles = new FrmSalesEnquiryMachiningAccurateHoles();
            chFrmSalesEnquiryMachiningAccurateHoles.StartPosition = FormStartPosition.CenterParent;
            chFrmSalesEnquiryMachiningAccurateHoles.ShowDialog(this);
            txtAccurateHoles.Text = (General.Retrieve_Double("Select Sum(Holes) from EnquiryItemMachiningAccurateHoles Where EnquiryId=" + Variabl.gSalesEnquiryId + " and EnquiryItemId =" + Variabl.gSalesEnquiryItemId + " and EnquiryAssyId = " + Variabl.gSalesEnquiryAssyId)).ToString("0.00");
            txtAccurateHoleMin.Text = (General.Retrieve_Double("Select Sum(Holes*Min) from EnquiryItemMachiningAccurateHoles Where EnquiryId=" + Variabl.gSalesEnquiryId + " and EnquiryItemId =" + Variabl.gSalesEnquiryItemId + " and EnquiryAssyId = " + Variabl.gSalesEnquiryAssyId)).ToString("0.00");
        }

        private void label17_Click(object sender, EventArgs e)
        {
            Variabl.gMachiningHoles = "Thread Holes";
            FrmSalesEnquiryMachiningAccurateHoles chFrmSalesEnquiryMachiningAccurateHoles = new FrmSalesEnquiryMachiningAccurateHoles();
            chFrmSalesEnquiryMachiningAccurateHoles.StartPosition = FormStartPosition.CenterParent;
            chFrmSalesEnquiryMachiningAccurateHoles.ShowDialog(this);
            txtThreadHoles.Text = (General.Retrieve_Double("Select Sum(Holes) from EnquiryItemMachiningThreadHoles Where EnquiryId=" + Variabl.gSalesEnquiryId + " and EnquiryItemId =" + Variabl.gSalesEnquiryItemId + " and EnquiryAssyId = " + Variabl.gSalesEnquiryAssyId)).ToString("0.00");
            txtThreadedHoleMin.Text = (General.Retrieve_Double("Select Sum(Holes*Min) from EnquiryItemMachiningThreadHoles Where EnquiryId=" + Variabl.gSalesEnquiryId + " and EnquiryItemId =" + Variabl.gSalesEnquiryItemId + " and EnquiryAssyId = " + Variabl.gSalesEnquiryAssyId)).ToString("0.00");
        }

        private void label17_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void label17_MouseHover(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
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
            txtNoOfFixtureHrs.Text = General.AddZeroInFirstPlace(txtNoOfFixtureHrs.Text);
        }

        private void txtNoOfFixtureHrs_TextChanged(object sender, EventArgs e)
        {
            if (txtNoOfFixtureHrs.Text != "0" & txtNoOfFixtureHrs.Text.Trim() != "")
            {
                FunCalcFixtureCost();
            }
        }

        private void txtFixtureRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtFixtureRate.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtFixtureRate_Leave(object sender, EventArgs e)
        {
            txtFixtureRate.Text = General.AddZeroInFirstPlace(txtFixtureRate.Text);
        }

        private void txtFixtureRate_TextChanged(object sender, EventArgs e)
        {
            if (txtFixtureRate.Text != "0" & txtFixtureRate.Text.Trim() != "")
            {
                FunCalcFixtureCost();
            }
        }

        private void FunCalcFixtureCost()
        {
            txtFixtureCost.Text = (Convert.ToDouble(txtNoOfFixtureHrs.Text) * Convert.ToDouble(txtFixtureRate.Text)).ToString("0.00");
        }

        private void txtSpecialToolCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtSpecialToolCost.Text.Contains(".") == true & e.KeyChar == '.')
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtSpecialToolCost_Leave(object sender, EventArgs e)
        {
            txtSpecialToolCost.Text = General.AddZeroInFirstPlace(txtSpecialToolCost.Text);
        }

        private void txtToolingCost_TextChanged(object sender, EventArgs e)
        {
            FunCalcCuttingToolCost();
            funTotalCalculation();
        }

        private void FunCalcCuttingToolCost()
        {
            if (General.Val(txtGenMachiningMin.Text) > 0 | General.Val(txtToolingCost.Text) > 0)
                txtCuttingToolHrlyrate.Text = ((General.Val(txtToolingCost.Text) / 60) * General.Val(txtGenMachiningMin.Text)).ToString("0.00");
        }

        private void txtGenMachiningMin_MouseHover(object sender, EventArgs e)
        {
            ToolTip tt = new ToolTip();
            tt.Show("Mc Min+Accurate Hole Min + Threaded Hole Min", txtGenMachiningMin, 0, 0, 2000);
        }

        private void txtTotalMachiningMin_MouseHover(object sender, EventArgs e)
        {
            ToolTip tt = new ToolTip();
            tt.Show("((OP Setup Min/Batch Size)+Job Setup Min) + Mc Min Subtotal", txtTotalMachiningMin, 0, 0, 2000);
        }

        private void txtMachiningCost_MouseHover(object sender, EventArgs e)
        {
            ToolTip tt = new ToolTip();
            tt.Show("(Mc Min Subtotal * ((Machine Hr Rate/Hr)/60))) + SplToolCost", txtMachiningCost, 0, 0, 2000);
            
        }

        private void txtSetupCost_MouseHover(object sender, EventArgs e)
        {
            ToolTip tt = new ToolTip();
            tt.Show("((OP Setup Min/Batch Size)+Job Setup Min)* (Machine Hr Rate/60)", txtSetupCost, 0, 0, 2000);
        }

        private void txtCuttingToolHrlyrate_MouseHover(object sender, EventArgs e)
        {
            ToolTip tt = new ToolTip();
            tt.Show("(Tooling Cost/60) * Mc Min Subtotal", txtCuttingToolHrlyrate, 0, 0, 2000);
        }

        private void txtMachineWearMarkUpCost_MouseHover(object sender, EventArgs e)
        {
            ToolTip tt = new ToolTip();
            tt.Show("((McRate * WerMarkuoRatePer)/60)*SubTotal", txtMachineWearMarkUpCost, 0, 0, 2000);
            
        }

        private void txtTotalCost_MouseHover(object sender, EventArgs e)
        {
            ToolTip tt = new ToolTip();
            tt.Show("Mc Cost+AddOn Cost+SetupCost+CuttingToolCost+Mc WearMarkupCost", txtTotalCost, 0, 0, 2000);

        }

        private void txtTotalCost_TextChanged(object sender, EventArgs e)
        {
            txtTimeForQuote.Text = ((General.Val(txtTotalCost.Text) / General.Val(txtMachiningTypeCost.Text))*60).ToString("0.00");
        }

        private void txtTimeForQuote_MouseHover(object sender, EventArgs e)
        {
            ToolTip tt = new ToolTip();
            tt.Show("TotlaCost/Mc Rate*60", txtTimeForQuote, 0, 0, 2000);
        }

        private void txtGenMachiningMin_TextChanged(object sender, EventArgs e)
        {
            FunCalculateTotlaMachiningMin();
            funMachiningCostCal();
            FunCalcCuttingToolCost();
            funCalcMachiningWearmarkUpCost();
        }

        private void txtSpecialToolCost_TextChanged(object sender, EventArgs e)
        {
            funMachiningCostCal();
            funTotalCalculation();
        }

        private void txtSetupCost_TextChanged(object sender, EventArgs e)
        {
            funTotalCalculation();
        }

        private void txtCuttingToolHrlyrate_TextChanged(object sender, EventArgs e)
        {
            funTotalCalculation();
        }

        private void txtMachineWearMarkUpCost_TextChanged(object sender, EventArgs e)
        {
            funTotalCalculation();
        }

        private void cmbMachiningOP_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Variabl.gGridAddOrUpdate == true)
            {
                DataTable Table = new DataTable();
                string MachgOP = General.Retrieve_Name("Select OperationCode from MachiningOP Where OperationId=" + cmbMachiningOP.SelectedValue);
                Table = General.Get_DBRec_Details("Select * from EnquirySalesMachiningDetails where MachiningOP='" + MachgOP + "' and ItemId =" + Variabl.gSalesEnquiryItemId + " and AssemblyId =" + Variabl.gSalesEnquiryAssyId + " Order by EnquiryId Desc Limit 1");
                if (Table.Rows.Count > 0)
                {
                    txtNoOfFixtureHrs.Text= Convert.ToString(Table.Rows[0]["NoOfFixtureHrs"]);
                    txtFixtureRate.Text = Convert.ToString(Table.Rows[0]["FixtureRate"]);
                    txtToolingCost.Text = Convert.ToString(Table.Rows[0]["ToolingCost"]);
                    txtSpecialToolCost.Text = Convert.ToString(Table.Rows[0]["SpecialToolCost"]);
                    txtSpecialToolCostComment.Text = Convert.ToString(Table.Rows[0]["SpecialToolCostComment"]);
                    txtAddOnCost.Text = Convert.ToString(Table.Rows[0]["AddOnCost"]);
                    txtAddOnCostComment.Text = Convert.ToString(Table.Rows[0]["AddOnCostComment"]);
                    txtMachiningTypeCost.Text = Convert.ToString(Table.Rows[0]["MachiningTypeCost"]);
                    txtOPSetupMin.Text = Convert.ToString(Table.Rows[0]["OPSetupMins"]);
                    txtJobSetupMins.Text = Convert.ToString(Table.Rows[0]["JobSetupMins"]);
                    txtMachiningMins.Text = Convert.ToString(Table.Rows[0]["MachiningMins"]);
                    txtMachineWearMarkup.Text = Convert.ToString(Table.Rows[0]["MachineWearMarkup"]);
                    cmbMachineType.SelectedValue = General.Retrieve_Id("Select MachId from Machine where MachineSerialNumber='" + Table.Rows[0]["MachinigType"] + "'");
                }
            }
        }

        
    }
}
