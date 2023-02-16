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
    public partial class frmMultiRMQtySpec : Form
    {
        public int CheckValue { get; set; }




        public frmMultiRMQtySpec()
        {
            InitializeComponent();
        }

      
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                //cmbPartType.SelectedIndex = -1;
                //cmbPartForm.SelectedIndex = -1;

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        private void LoadDefaults()
        {
            General.Load_Combo(cmbPartForm, "select Id,PShape from PartShape Order By PShape");
            lblRMSpec.Text = "RMSpec: " + General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + Variabl.gGridRowItemId);

            //clsVPurchPO objVPurchPO = new clsVPurchPO();
            cmbPartForm.SelectedValue = Variabl.MultiPartFormId;
            cmbPartForm_SelectionChangeCommitted(null, null);

            txtRMLength.Text = Variabl.MultiRMLength.ToString();
            txtRMWidth.Text = Variabl.MultiRMWidth.ToString();
            txtRMThickness.Text = Variabl.MultiRMThickness.ToString();
            txtRMWeight.Text = Variabl.MultiRMWeigth.ToString();
            txtRMQty.Text = Variabl.MultiRMQty.ToString();
            

            // //General.Load_Combo(cmbPartType, "select * from PartType Order By PartType");
            // General.Load_Combo(cmbPartForm, "select Id,PShape from PartShape Order By PShape");
            // //General.Load_ComboBox_DispNValue("Select * from Item Where Active = 0 and CategoryCode = (Select CategoryCode from Category Where CategoryName like '%Raw Material%')", cmbRawMaterial, "ItemCode", "ItemId");

            // //cmbPartType.SelectedValue = General.Retrieve_Id("Select PartTypeId from Item Where ItemId=" + Variabl.gItemIdForRMDetails);
            // //cmbPartType_SelectionChangeCommitted(null, null);
            // cmbPartForm.SelectedValue = General.Retrieve_Id("Select PartFormId from Item Where ItemId=" + Variabl.gItemIdForRMDetails);
            // cmbPartForm_SelectionChangeCommitted(null, null);
            // //cmbRawMaterial.SelectedValue = General.Retrieve_Id("Select RawMaterialId from Item Where ItemId=" + Variabl.gItemIdForRMDetails);
            // //cmbRawMaterial_SelectionChangeCommitted(null, null);
            // //if(cmbRawMaterial.SelectedValue != null)
            // //{
            // //    txtFTCode.Text = "FT-I-" + (General.Retrieve_Id("Select FTCode from Item Where ItemId = " + cmbRawMaterial.SelectedValue)).ToString("000000");
            // //}
            // //txtFTCode.Text = "FT-I-" + (General.Retrieve_Id("Select FTCode from Item Where ItemId = " + cmbRawMaterial.SelectedValue)).ToString("000000");
            // txtRMWeight.Text = General.Retrieve_Double("Select RmWeight from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();

            //CheckValue = General.Retrieve_Id("Select CheckValue from Item Where ItemId=" + Variabl.gItemIdForRMDetails);
            // if (CheckValue == 1)
            // {
            //     //chkGrainFlow.Checked = true;
            //     //lblL.Visible = true;
            //     //lblLT.Visible = true;
            //     //lblST.Visible = true;

            //     txtRMLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
            //     txtRMWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
            //     txtRMThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
            // }
            // else
            // {
            //     txtRMLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
            //     txtRMWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
            //     txtRMThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
            // }
            // //txtNesting.Text = General.Retrieve_Double("Select RMNesting from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
            // //txtMBQ.Text = General.Retrieve_Double("Select RMMBQ from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
            // //txtPartQtyFromRM.Text = General.Retrieve_Double("Select PartQtyFromRM from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();


            FunWeightCalc();
        }


        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (isvalid() == true)
                {
                    clsVPurchPO objVPurchPO = new clsVPurchPO();

                    //if (General.Retrieve_Id("Select FTCode from Item Where ItemId=" + cmbRawMaterial.SelectedValue)==0)
                    //{
                    //    txtFTCode.Text = "FT-I-" + (General.Retrieve_Id("Select FTCode from Item Where ItemId = (select Max(ItemId) from Item Where FTCode<>0)") + 1).ToString("000000");
                    //}

                    //objVItem.PartTypeId = Convert.ToInt32( cmbPartType.SelectedValue);
                    Variabl.MultiPartFormId = Convert.ToInt32(cmbPartForm.SelectedValue);
                    Variabl.MultiRMWeigth = General.Val(txtRMWeight.Text);
                    Variabl.MultiRMLength = General.Val(txtRMLength.Text);
                    Variabl.MultiRMWidth = General.Val(txtRMWidth.Text);
                    Variabl.MultiRMThickness = General.Val(txtRMThickness.Text);
                    Variabl.MultiRMQty = Convert.ToInt32(txtRMQty.Text);

                    //objVItem.RawMaterialId = Convert.ToInt32(cmbRawMaterial.SelectedValue);
                    //objVItem.Nesting = General.Val(txtNesting.Text);
                    //objVItem.MBQ = General.Val(txtMBQ.Text);
                    //objVItem.GrainCheckvalue = CheckValue;
                    //if (txtFTCode.Text.Length > 5)
                    //    objVItem.FTCode = Convert.ToInt32(txtFTCode.Text.Substring(5, txtFTCode.Text.Length - 5));  //To eliminate first five characters i.e "FT-I-"
                    //objVItem.PartQtyFromRM = General.Val(txtPartQtyFromRM.Text);

                    //General.Insert_Update_Delete("Update Item Set FTCode=" + objVItem.FTCode + " Where ItemId=" + cmbRawMaterial.SelectedValue); 
                    //General.Insert_Update_Delete("Update Item Set PartTypeId = " + objVItem.PartTypeId + ",PartFormId=" + objVItem.PartShapeId + ",RMWeight = " + objVItem.RmWeight +
                    //    ",RawMaterialSize_L = " + objVItem.RMLength + ",RawMaterialSize_W = " + objVItem.RMWidth + ",RawMaterialSize_T = " + objVItem.RMThickness +
                    //    ",RawMaterialId=" + objVItem.RawMaterialId + ",RMNesting=" + objVItem.Nesting + ",RMMBQ=" + objVItem.MBQ + ",PartQtyFromRM=" + objVItem.PartQtyFromRM +
                    //    ",CheckValue ='" + objVItem.GrainCheckvalue + "' Where ItemId = " + Variabl.gItemIdForRMDetails);

                    MessageBox.Show(Form.ActiveForm, "Information added Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    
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

            if(RMweightValid() ==  false)
            {
                return false;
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
                return true;
            //}


        }


        private bool RMweightValid()
        {

            double totWeightpercent = 0;
            double instotWeightpercent = 0;
            

            totWeightpercent = ( Convert.ToDouble(txtRMWeight.Text)/ Variabl.gtotWeight) * 100;
            if (totWeightpercent > 100)
            {


                instotWeightpercent = totWeightpercent - 100;
                instotWeightpercent = Math.Truncate(instotWeightpercent);
                DialogResult res = MessageBox.Show(Form.ActiveForm, " The Ordering PO Qty% is " + instotWeightpercent + " greater than required Qty Do you want to Change the Qty  ? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (res == DialogResult.Yes)
                {
                    return false;
                }
                else
                {
                    return true;
                }





            }
            if (totWeightpercent < 100)
            {
                instotWeightpercent = 100 - totWeightpercent;
                instotWeightpercent = Math.Truncate(instotWeightpercent);
                MessageBox.Show(Form.ActiveForm, "The Ordering PO Qty% is " + instotWeightpercent + "  less than required Qty.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;

            }
            else
            {
                return true;
            }

        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }


        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        

        private void cmbPartType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //if (cmbPartType.SelectedIndex > -1)
            //{
            //    if (Convert.ToInt16(cmbPartType.SelectedValue) == 1 | Convert.ToInt16(cmbPartType.SelectedValue) == 4)
            //        General.Load_Combo(cmbPartForm, "Select * from PartShape where PartTypeId = 1 Order by PShape");
            //    else
            //        General.Load_Combo(cmbPartForm, "Select * from PartShape where PartTypeId = " + cmbPartType.SelectedValue + " Order by PShape");
            //}
        }

        private void cmbPartForm_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbPartForm.Text == "Cuboid")
            {
                lblLength.Text = "Length";
                lblWidth.Text = "Width";
                lblThickness.Text = "Thickness";
                lblThickness.Visible = true;
                txtRMThickness.Visible = true;
                txtRMLength.Text = "0";
                txtRMThickness.Text = "0";
                txtRMWidth.Text = "0";
            }
            else if (cmbPartForm.Text == "Cylinder")
            {
                lblLength.Text = "Length";
                lblWidth.Text = "OD";
                lblThickness.Visible = false;
                txtRMThickness.Visible = false;
                txtRMLength.Text = "0";
                txtRMThickness.Text = "0";
                txtRMWidth.Text = "0";

            }
            else if (cmbPartForm.Text == "Tube")
            {
                lblLength.Text = "Length";
                lblWidth.Text = "OD";
                lblThickness.Text = "ID";
                lblThickness.Visible = true;
                txtRMThickness.Visible = true;
                txtRMLength.Text = "0";
                txtRMThickness.Text = "0";
                txtRMWidth.Text = "0";
            }

            lblRMMeasureUnit.Text = "Measuring Unit: " + General.Retrieve_Name("Select DrawingUnit from Item Where ItemId=" + Variabl.gGridRowItemId);

        }




        private void FunWeightCalc()
        {
            Double density ;
            int PartShapeId;
            int RMId = 0;
            String DrawingUnit;
            string PartShape;
            double Weight = 0;

            //if (Convert.ToInt32(cmbRawMaterial.SelectedValue) > 0 & Convert.ToInt32(cmbPartType.SelectedValue) > 0 & Convert.ToInt32(cmbPartForm.SelectedValue) > 0)
            //{
                 RMId =  Variabl.gGridRowItemId;//General.Retrieve_Id("Select RawMaterialId from EnquiryItem where ItemId =" + Variabl.gSalesEnquiryItemId);
                // DataTable Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + Variabl.gItemId + "");
                //lblRMUnit.Text = General.Retrieve_Name("Select MeasureUnit from Item where ItemId = " + RMId + "");
                density = General.Retrieve_Double("Select Density from Item where ItemId = " + RMId + "");

            DrawingUnit = General.Retrieve_Name("Select DrawingUnit from Item where ItemId = " + RMId + "");
            PartShapeId = Convert.ToInt32(cmbPartForm.SelectedValue); // General.Retrieve_Id("Select  PartFormId from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " ");

                PartShape = General.Retrieve_Name("select PShape from PartShape where Id = " + PartShapeId + "");

                if (PartShape == "Cuboid" | PartShape == "Rectangle")
                {
                if (DrawingUnit == "mm")
                {
                    Weight = ((Convert.ToDouble(txtRMLength.Text) * Convert.ToDouble(txtRMWidth.Text) * Convert.ToDouble(txtRMThickness.Text)) / 1000000) * density;
                    }
                else if (DrawingUnit == "Inch")
                {
                        Weight = (((Convert.ToDouble(txtRMLength.Text) * 25.4) * (Convert.ToDouble(txtRMWidth.Text) * 25.4) * (Convert.ToDouble(txtRMThickness.Text) * 25.4)) / 1000000) * density;
                    }

                }

               if (PartShape == "Cylinder")
                {
                if (DrawingUnit == "mm")
                {
                        Weight = ((((3.142 * ((Convert.ToDouble(txtRMWidth.Text) / 2) * (Convert.ToDouble(txtRMWidth.Text) / 2))) * Convert.ToDouble(txtRMLength.Text))) / 1000000) * density;
                 }
                else if (DrawingUnit == "Inch")
                {
                        //Weight = (((3.142 * (((Convert.ToDouble(txtRMWidth.Text) / 25.4) / 2) * ((Convert.ToDouble(txtRMWidth.Text) / 25.4) / 2))) * (Convert.ToDouble(txtRMLength.Text) / 25.4)) / 1000000) * density;
                        Weight = (((3.142 * (((Convert.ToDouble(txtRMWidth.Text) * 25.4) / 2) * ((Convert.ToDouble(txtRMWidth.Text) * 25.4) / 2))) * (Convert.ToDouble(txtRMLength.Text) * 25.4)) / 1000000) * density;
                }

                }

                if (PartShape == "Tube")
                {

                if (DrawingUnit == "mm")
                {
                        //Weight = ((((3.142 * ((Convert.ToDouble(txtRMWidth.Text) / 2) * (Convert.ToDouble(txtRMWidth.Text) / 2))) * Convert.ToDouble(txtRMLength.Text)) / 1000000) * density) - ((((3.142 * ((Convert.ToDouble(txtRMThickness.Text) / 2) * (Convert.ToDouble(txtRMThickness.Text) / 2))) * Convert.ToDouble(txtRMLength.Text)) / 1000000) * density);
                        Weight = (((3.142 / 4) * (((Convert.ToDouble(txtRMWidth.Text)) * (Convert.ToDouble(txtRMWidth.Text))) - ((Convert.ToDouble(txtRMThickness.Text)) * (Convert.ToDouble(txtRMThickness.Text)))) * ((Convert.ToDouble(txtRMLength.Text))) * density)) / 1000000;
                 }
                else if (DrawingUnit == "Inch")
                {
                        double OD2 = Math.Pow((Convert.ToDouble(txtRMWidth.Text) * 25.4), 2);
                        double ID2 = Math.Pow((Convert.ToDouble(txtRMThickness.Text) * 25.4), 2);

                        //Weight = ((((3.142 * (((Convert.ToDouble(txtRMWidth.Text) * 25.4) / 2) * ((Convert.ToDouble(txtRMWidth.Text) * 25.4) / 2))) * (Convert.ToDouble(txtRMLength.Text) * 25.4)) / 1000000) * density) - ((((3.142 * (((Convert.ToDouble(txtRMThickness.Text) * 25.4) / 2) * ((Convert.ToDouble(txtRMThickness.Text) * 25.4) / 2))) * (Convert.ToDouble(txtRMLength.Text) * 25.4)) / 1000000) * density);
                        Weight = (((3.142 / 4) * (((Convert.ToDouble(txtRMWidth.Text) * 25.4) * (Convert.ToDouble(txtRMWidth.Text) * 25.4)) - ((Convert.ToDouble(txtRMThickness.Text) * 25.4) * (Convert.ToDouble(txtRMThickness.Text) * 25.4))) * (Convert.ToDouble(txtRMLength.Text) * 25.4) * density)) / 1000000;
                        //Weight = ((3.142 / 4) * (OD2 - ID2) * (Convert.ToDouble(txtRMLength.Text) * 25.4) * density) / 1000000;

                 }

                }

                Weight = Weight * Convert.ToDouble(txtRMQty.Text);

                txtRMWeight.Text = Weight.ToString("0.00") ;
            }

       

        private void frmMultiRMQtySpec_Load_1(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();
        }

        private void txtRMLength_TextChanged(object sender, EventArgs e)
        {
            FunWeightCalc();
        }

        private void txtRMWidth_TextChanged(object sender, EventArgs e)
        {
            FunWeightCalc();
        }

        private void txtRMThickness_TextChanged(object sender, EventArgs e)
        {
            FunWeightCalc();
        }

        private void txtRMWeight_TextChanged(object sender, EventArgs e)
        {

            double totWeightpercent = 0;
            double instotWeightpercent = 0;

            totWeightpercent = (Variabl.gtotWeight / Convert.ToDouble(txtRMWeight.Text)) * 100;
            if (totWeightpercent > 100)
            {
                

                instotWeightpercent = totWeightpercent - 100;
                MessageBox.Show(Form.ActiveForm, "The Ordering PO Qty% is " + instotWeightpercent + "  greater than required Qty.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
                
                   

                

            }
            if(totWeightpercent < 100)
            {
                instotWeightpercent =  100 - totWeightpercent ;
                MessageBox.Show(Form.ActiveForm, "The Ordering PO Qty% is " + instotWeightpercent + "  less than required Qty.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;

            }

        }

        private void txtRMQty_TextChanged(object sender, EventArgs e)
        {
            FunWeightCalc();

        }





        //private void txtRMLength_TextChanged(object sender, EventArgs e)
        //{
        //    FunWeightCalc();
        //}

        //private void txtRMWidth_TextChanged(object sender, EventArgs e)
        //{
        //    FunWeightCalc();
        //}

        //private void txtRMThickness_TextChanged(object sender, EventArgs e)
        //{
        //    FunWeightCalc();
        //}

        //private void cmbRawMaterial_SelectionChangeCommitted(object sender, EventArgs e)
        //{
        //    if (Convert.ToInt32(cmbRawMaterial.SelectedValue) > 0)
        //    {
        //        txtFTCode.Text = "FT-I-" + General.Retrieve_Id("Select FTCode from Item Where ItemId=" + cmbRawMaterial.SelectedValue);
        //        lblRMMeasureUnit.Text = "Measuring Unit: " + General.Retrieve_Name("Select DrawingUnit from Item Where ItemId=" + cmbRawMaterial.SelectedValue);
        //    }
        //}

        //private void chkGrainFlow_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkGrainFlow.Checked == true)
        //    {
        //        CheckValue = 1;

        //        lblL.Visible = true;
        //        lblLT.Visible = true;
        //        lblST.Visible = true;

        //        txtRMLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
        //        txtRMWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
        //        txtRMThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
        //    }

        //    else
        //    {
        //        CheckValue = 2;

        //        lblL.Visible = false;
        //        lblLT.Visible = false;
        //        lblST.Visible = false;
        //        txtRMLength.Text = "0";
        //        txtRMWidth.Text = "0";
        //        txtRMThickness.Text = "0";


        //    }


        //}

    }
}

