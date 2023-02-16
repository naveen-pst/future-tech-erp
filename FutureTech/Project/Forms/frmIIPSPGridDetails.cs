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
    
    public partial class frmIIPSPGridDetails : Form
    {
        //clsMfgPOGridDetails objMfgPOGridDetails = new clsMfgPOGridDetails();
        public int ItemId { get; set; }
        public int SlNo { get; set; }
        public int ProcID { get; set; }
        public int SProcessid { get; set; }
        public string Remarks { get; set; }
        public string Process { get; set; }
        public string SpecialProcess { get; set; }
        public double RequiredParameters { get; set; }
        public string MethodOfInspection { get; set; }
        public double HighTolerance { get; set; }
        public double LowTolerance { get; set; }
        public string Uom { get; set; }
        public string RequiredDocuments { get; set; }
        
        public int SelectType { get; set; }

        //FrmMfgPO mainFrmMfgPO = new FrmMfgPO();
       
        public frmIIPSPGridDetails()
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


            General.Load_ComboBox_DispNValue("select * from Item Where CategoryCode=(Select CategoryCode from Category where CategoryName like '%Raw Material%') order by ItemCode ", cmbItemCode, "ItemName", "RawMaterialId");
            //General.Load_ComboBox_DispNValue("select EI.RawMaterialId, EI.ItemName from enquiryitem EI, Category CT where EI.CategoryCode=CT.CategoryCode and RawMaterialId= " + Variabl.gQualityPlanItemId + " order by ItemId ", cmbItemName, "ItemName", "RawMaterialId");
            General.Load_ComboBox_DispNValue("select * from Process order by ProcName", cmbProcess, "ProcName", "ProcID");
            General.Load_ComboBox_DispNValue("select * from SpecialProcess order by ProcessName", cmbSpecialProcess, "ProcessName", "SProcessid");
            cmbProcess.Text = "";
            cmbSpecialProcess.Text = "";

          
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

                //lblItemCode.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gQualityPlanItemId + " ");

                txtSlNo.Text = Convert.ToString(SlNo);
                cmbProcess.Text = Process.ToString();
                cmbSpecialProcess.Text = SpecialProcess.ToString();
                txtRemarks.Text = Remarks.ToString();
                //txtCharacteristics.Text = Characteristics;
                //txtRequiredParameters.Text = RequiredParameters.ToString();
                //txtHighTolerance.Text = Convert.ToString(HighTolerance);
                //txtLowTolerance.Text = Convert.ToString(LowTolerance);
                //cmbUOM.Text = Convert.ToString(Uom);
                //txtMethodOfInspection.Text = Convert.ToString(cmbSpecialProcess.Text);
                //txtRemarks.Text = Convert.ToString(Remarks);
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
                rdbManual_CheckedChanged(null, null);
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
                        ItemId = Variabl.gQualityPlanItemId;
                        SlNo = Convert.ToInt32(txtSlNo.Text);
                        ProcID = General.Retrieve_Id("Select ProcID from Process where ProcName ='" + cmbProcess.Text + "'");
                        Process = General.Retrieve_Name("select ProcName from Process where ProcID=" + cmbProcess.SelectedValue + "");
                        SProcessid = General.Retrieve_Id("Select SProcessid from SpecialProcess where ProcessName ='" + cmbSpecialProcess.Text + "'");
                        SpecialProcess = General.Retrieve_Name("select ProcessName from SpecialProcess where SProcessid=" + cmbSpecialProcess.SelectedValue + "");
                        Remarks = txtRemarks.Text;

                        RequiredDocuments = "";
                        if (chkDC.Checked == true)
                        {
                            RequiredDocuments = "1";
                        }
                        if (chkInvoice.Checked == true)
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
                            SelectType = 1;
                        }

                        if (rdbVisual.Checked == true)
                        {
                            SelectType = 2;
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

            //if (string.IsNullOrEmpty(txtCharacteristics.Text))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please enter Characteristics!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtCharacteristics.Focus();

            //    return false;
            //}
            //else if (rdbVisual.Checked == false && rdbManual.Checked ==false) 
            //    { 
            //     // if (General.Val(txtRequiredParameters.Text) <= 0)
            //      //  {
            //        MessageBox.Show(Form.ActiveForm, "Please Select  Type!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //        txtRequiredParameters.Focus();
            //        return false;
            //         //}
            //    }
            //else if (chkDC.Checked == false && chkInvoice.Checked == false && chkReviewMaterial.Checked==false)
            //{
            //   // if (General.Val(txtRequiredParameters.Text) <= 0)
            //   // {
            //        MessageBox.Show(Form.ActiveForm, "Please Enter Required Documents!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //        txtRequiredParameters.Focus();
            //        return false;
            //   // }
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
            //else
            //{
            //    return true;
            //}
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
            //if (rdbManual.Checked == true)
            //{
            //    txtRequiredParameters.Enabled = true;
            //    cmbUOM.Enabled = true;
            //    txtHighTolerance.Enabled = true;
            //    txtLowTolerance.Enabled = true;
            //    //txtMethodOfInspection.Text = "Manual";
            //    General.Load_ComboBox_DispNValue("select * from Item Where CategoryCode=(Select CategoryCode from Category where CategoryName like '%Raw Material%') order by ItemCode ", cmbProcess, "ItemName", "RawMaterialId");
            //    General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
            //    //General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=1 Order by ProcName");
            //    //General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=1 order by ProcessName");
            //}
        }

        private void rdbVisual_CheckedChanged(object sender, EventArgs e)
        {
            //if (rdbVisual.Checked == true)
            //{
            //    txtRequiredParameters.Enabled = false;
            //    cmbUOM.Enabled = false;
            //    txtHighTolerance.Enabled = false;
            //    txtLowTolerance.Enabled = false;
            //    //txtCharacteristics.Text = "Surface Defect";
            //    //txtMethodOfInspection.Text = "Visual";
            //    General.Load_ComboBox_DispNValue("select * from Item Where CategoryCode=(Select CategoryCode from Category where CategoryName like '%Raw Material%') order by ItemCode ", cmbProcess, "ItemName", "RawMaterialId");
            //    General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
            //    //General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=0 Order by ProcName");
            //    //General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=0 order by ProcessName");


            //}
        }

        private void rdbManual_Click(object sender, EventArgs e)
        {
            //if (rdbManual.Checked == false & rdbVisual.Checked == false)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please select Process Type!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    rdbManual.Focus();
            //    return;
            //}
        }

        private void rdbVisual_Click(object sender, EventArgs e)
        {
            //if (rdbManual.Checked == false & rdbVisual.Checked == false)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please select Process Type!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    rdbVisual.Focus();
            //    return;
            //}
        }

        private void cmbProcess_SelectionChangeCommitted(object sender, EventArgs e)
        {
            General.Load_Combo(cmbSpecialProcess, "Select SProcessId,ProcessName from SpecialProcess Where MainProcessId=" + cmbProcess.SelectedValue);
        }

        

        

      
    
    }
}
