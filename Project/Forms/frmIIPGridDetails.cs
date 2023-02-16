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
    
    public partial class frmIIPGridDetails : Form
    {
        clsMfgPOGridDetails objMfgPOGridDetails = new clsMfgPOGridDetails();
        public int ItemId { get; set; }
        public int SlNo { get; set; }
        public string Material { get; set; }
        public string Characteristics { get; set; }
        public double RequiredParameters { get; set; }
        public string MethodOfInspection { get; set; }
        public double HighTolerance { get; set; }
        public double LowTolerance { get; set; }
        public string Uom { get; set; }
        public string RequiredDocuments { get; set; }
        public string Remarks { get; set; }
        public int SelectType { get; set; }
        public int InstrumentId { get; set; }






        //FrmMfgPO mainFrmMfgPO = new FrmMfgPO();






        public frmIIPGridDetails()
        {
            InitializeComponent();
        }

        private void frmIIPGridDetails_Load(object sender, EventArgs e)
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


            General.Load_ComboBox_DispNValue("select * from Item Where Active = 0 and CategoryCode=(Select CategoryCode from Category where CategoryName like '%Raw Material%') order by ItemCode ", cmbItemName, "ItemName", "RawMaterialId");
            //General.Load_ComboBox_DispNValue("select EI.RawMaterialId, EI.ItemName from enquiryitem EI, Category CT where EI.CategoryCode=CT.CategoryCode and RawMaterialId= " + Variabl.gQualityPlanItemId + " order by ItemId ", cmbItemName, "ItemName", "RawMaterialId");
            General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
            // int InstrumentCategory = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName like '%INSTRUMENT%'");
            // General.Load_ComboBox_DispNValue("select * from instrument_type order by ItemCode", cmbIstrumentUsed, "Code", "Id");
            General.Load_ComboBox_DispNValue("select * from instrument_type order by Code", cmbIstrumentUsed, "Code", "Id");

            txtRequiredParameters.Text = "0";

            txtHighTolerance.Text = "0";
            txtLowTolerance.Text = "0";
            cmbItemName.Text = "";
            //cmbUOM.Text = "";
            cmbMeasure.Text = "";

          
            //  chkItmCancl.Text = "0";
            if (Variabl.gGridAddOrUpdate == true)
            {

                btnAdd.Text = "&Add";

                txtSlNo.Text = (Variabl.gGridSlNo + 1).ToString();
            }
            else
            {

                //DataTable Table = General.Get_DBRec_Details("Select * from MfgPOSub where POId = " + Variabl.gPOId + " and  SlNo = " + Variabl.gGridSlNo + " ");
                btnAdd.Text = "&Update";
                txtSlNo.Text = Variabl.gGridSlNo.ToString();

                lblItemCode.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gQualityPlanItemId + " ");

                txtSlNo.Text = Convert.ToString(SlNo);
               // cmbItemName.Text = Material;
                //cmbItemName.Text = Material;                              
                txtCharacteristics.Text = Characteristics;
                txtRequiredParameters.Text = RequiredParameters.ToString();
                txtHighTolerance.Text = Convert.ToString(HighTolerance);
                txtLowTolerance.Text = Convert.ToString(LowTolerance);
                cmbMeasure.Text = MethodOfInspection;
                cmbMeasure_SelectionChangeCommitted(null, null);
                cmbIstrumentUsed.SelectedValue = Convert.ToString(InstrumentId);
                cmbUOM.SelectedValue = General.Retrieve_Id("Select MeasureCode from Measurement Where MeasureName='" + Convert.ToString(Uom) + "'");
                //cmbUOM.Text = Uom;
               
                txtRemarks.Text = Convert.ToString(Remarks);
                if (RequiredDocuments.Contains('1') == true)
                    chkDC.Checked = true;
                else
                    chkDC.Checked = false;

                if (RequiredDocuments.Contains('2') == true)
                    chkInvoice.Checked = true;
                else
                    chkInvoice.Checked = false;

                if (RequiredDocuments.Contains('3') == true)
                    chkRC.Checked = true;
                else
                    chkRC.Checked = false;

                if (RequiredDocuments.Contains('4') == true)
                    chkReviewMaterial.Checked = true;
                else
                    chkReviewMaterial.Checked = false;

                if (SelectType == 1)
                    rdbManual.Checked = true;
                else
                    rdbManual.Checked = false;
               

                if (SelectType == 2)
                    rdbVisual.Checked = true;
                else
                    rdbVisual.Checked = false;
                //rdbManual_CheckedChanged(null, null);
            }

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (isvalid() == true)
                {

                    if (!string.IsNullOrEmpty(txtSlNo.Text))
                    {
                        
                        //ItemId = General.Retrieve_Id("Select ItemId from EnquiryItem where ItemCode ='" + cmbItemCode.Text + "'");
                        //ItemId = (Convert.ToInt32((cmbItemCode.SelectedValue).ToString()));
                        Variabl.gRawMaterialId = Convert.ToInt32(cmbItemName.SelectedValue);
                        SlNo = Convert.ToInt32(txtSlNo.Text);
                        //Material = cmbItemName.SelectedValue.ToString();
                        //Material = (cmbItemName.Text);                                 //Change Combo
                        Characteristics = (txtCharacteristics.Text);
                        RequiredParameters = Convert.ToDouble(txtRequiredParameters.Text);
                        HighTolerance = Convert.ToDouble(txtHighTolerance.Text);
                        LowTolerance = Convert.ToDouble(txtLowTolerance.Text);
                        InstrumentId = Convert.ToInt32(cmbIstrumentUsed.SelectedValue);
                        if (Convert.ToInt32(cmbUOM.SelectedValue) > 0)
                            Uom = General.Retrieve_Name("Select MeasureName from MeasureMent Where MeasureCode = " + cmbUOM.SelectedValue.ToString());
                        else
                            Uom = "";
                        MethodOfInspection = (cmbMeasure.Text);
                        RequiredDocuments = "";
                        if (chkDC.Checked == true)
                        {
                            RequiredDocuments = "1";
                        }
                        if(chkInvoice.Checked==true)
                        {
                            if (RequiredDocuments != "")
                                RequiredDocuments = RequiredDocuments + "," + "2";
                            else
                                RequiredDocuments = "2";
                        }
                        if (chkRC.Checked == true)
                        {
                            if (RequiredDocuments != "")
                                RequiredDocuments = RequiredDocuments + "," + "3";
                            else
                                RequiredDocuments = "3";
                        }

                        if (chkReviewMaterial.Checked == true)
                        {
                            if (RequiredDocuments != "")
                                RequiredDocuments = RequiredDocuments + "," + "4";
                            else
                                RequiredDocuments = "4";
                        }

                        
                        if (rdbManual.Checked == true)
                        {
                            SelectType =1;
                        }

                        if (rdbVisual.Checked == true)
                        {
                            SelectType = 2;
                        }
                        
                        Remarks = txtRemarks.Text;
                        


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
            //if (string.IsNullOrEmpty(cmbDrawingNo.Text))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please select Drawing No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    if (cmbDrawingNo.Enabled == true)
            //    {
            //        cmbDrawingNo.Focus();
            //    }
            //    return false;
            //}

            if (string.IsNullOrEmpty(txtCharacteristics.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please enter Characteristics!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtCharacteristics.Focus();

                return false;
            }
            if (rdbVisual.Checked == false && rdbManual.Checked ==false) 
                { 
                 // if (General.Val(txtRequiredParameters.Text) <= 0)
                  //  {
                    MessageBox.Show(Form.ActiveForm, "Please Select  Type!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    txtRequiredParameters.Focus();
                    return false;
                     //}
                }
            //if (chkDC.Checked == false && chkInvoice.Checked == false && chkRC.Checked==false)
            //{
            //   // if (General.Val(txtRequiredParameters.Text) <= 0)
            //   // {
            //        MessageBox.Show(Form.ActiveForm, "Please Enter Required Documents!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //        txtRequiredParameters.Focus();
            //        return false;
            //   // }
            //}
            //if (Convert.ToInt32(cmbUOM.SelectedValue) == 0)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please select UOM!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    cmbUOM.Focus();
            //    return false;
            //}
            //else if (rdbVisual.Checked == true)
            //{
            //    if (General.Val(txtRequiredParameters.Text) <= 0)
            //    {
            //        MessageBox.Show(Form.ActiveForm, "Please Enter Required Documents!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //        txtRequiredParameters.Focus();
            //        return false;

        //    }
            //}
            else
            {
                return true;
            }
            return true;
        }


            
        

        

        private void btnQuit_Click(object sender, EventArgs e)
        {

            General.CloseForm(this);
            SlNo = 0;
        }

        private void cmbItemName_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //if (cmbItemName.SelectedIndex >= 0)
            //{
            //    DataTable Table = null;
            //    Table = General.Get_DBRec_Details("Select * from Item where ItemId =" + cmbItemName.SelectedValue + "");
            //    cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();
            //}
        }

        private void txtHighTolerance_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar!='.'))
            {
                e.Handled=true;
            }
        }

        private void txtLowTolerance_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            //{
            //    e.Handled = true;
            //}
        }

        private void rdbManual_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbManual.Checked == true)
            {
                txtRequiredParameters.Enabled = true;
                cmbUOM.Enabled = true;
                txtHighTolerance.Enabled = true;
                txtLowTolerance.Enabled = true;
                //txtMethodOfInspection.Text = "Manual";
                General.Load_ComboBox_DispNValue("select * from Item Where CategoryCode=(Select CategoryCode from Category where CategoryName like '%Raw Material%') order by ItemCode ", cmbItemName, "ItemName", "RawMaterialId");
                //General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
                //General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=1 Order by ProcName");
                //General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=1 order by ProcessName");
            }
        }

        private void rdbVisual_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbVisual.Checked == true)
            {
                //txtRequiredParameters.Enabled = false;
                cmbUOM.Enabled = false;
                txtHighTolerance.Enabled = false;
                txtLowTolerance.Enabled = false;
                //txtCharacteristics.Text = "Surface Defect";
                //txtMethodOfInspection.Text = "Visual";
                General.Load_ComboBox_DispNValue("select * from Item Where CategoryCode=(Select CategoryCode from Category where CategoryName like '%Raw Material%') order by ItemCode ", cmbItemName, "ItemName", "RawMaterialId");
                //General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
                //General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=0 Order by ProcName");
                //General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=0 order by ProcessName");


            }
        }

        private void rdbManual_Click(object sender, EventArgs e)
        {
            if (rdbManual.Checked == false & rdbVisual.Checked == false)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Process Type!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                rdbManual.Focus();
                return;
            }
        }

        private void rdbVisual_Click(object sender, EventArgs e)
        {
            if (rdbManual.Checked == false & rdbVisual.Checked == false)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Process Type!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                rdbVisual.Focus();
                return;
            }
        }

        private void cmbMeasure_SelectionChangeCommitted(object sender, EventArgs e)
        {
            
            if (cmbMeasure.SelectedIndex == 1 )
            {
                cmbIstrumentUsed.Enabled = false;
               
            }
            if (cmbMeasure.SelectedIndex == 0)
            {
                cmbIstrumentUsed.Enabled = true;
            }

            
        }
    }
}
