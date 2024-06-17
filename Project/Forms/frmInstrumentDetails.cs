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
    public partial class frmInstrumentDetails : Form
    {

        int InstrumentSlNo = 0;
        


        public frmInstrumentDetails()
        {
            InitializeComponent();
        }

        private void frmInstrumentDetails_Load(object sender, EventArgs e)
        {

            ClearFields();
            LoadDefaults();

            lblItemId.Text = Variabl.gItemIdForInstrumentDetails.ToString();
            if (General.Chk_Rec_Exist("Select * from Item Where ItemId = " + Variabl.gItemIdForInstrumentDetails) == true)
            {
                btnAdd.Text = "&Update";
                DisplayValues();
            }
            else
            {
                btnAdd.Text = "&Save";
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
            General.Load_Combo(cmbInstrumentType, "select Id,Description from instrument_type Group By Description");
            General.Load_Combo(cmbCustomer, "select * from Customer Order By CustName");
            General.Load_Combo(cmbDepartment, "select * from Department Order By DeptName");
            General.Load_Combo(cmbProject, "select Id,ProjectName from Projects Order By ProjectName");
            General.Load_Combo(cmbUOM, "Select MeasureCode,MeasureName from Measurement");
            General.Load_Combo(cmbDisplayType, "Select Id,Description from Instrument_Display_Type");

        }

        private void DisplayValues()
        {
            DataTable Table = new DataTable();
            DataTable ItemTable = new DataTable();
            Table = General.Get_DBRec_Details("Select * from Instrument_Details Where ItemId = " + lblItemId.Text);
            ItemTable = General.Get_DBRec_Details("Select * from Item Where ItemId = " + lblItemId.Text);
            if (Table.Rows.Count > 0)
            {
                cmbInstrumentType.SelectedValue = Table.Rows[0]["InstrumentTypeId"].ToString();
                cmbInstrumentType_SelectionChangeCommitted(null, null);
                txtInstrumentCode.Text = ItemTable.Rows[0]["ItemCode"].ToString();
                txtInstrumentName.Text = ItemTable.Rows[0]["ItemName"].ToString();
                txtMakeModel.Text = Table.Rows[0]["MakeModel"].ToString();
                cmbCustomer.SelectedValue = Table.Rows[0]["CustId"].ToString();
                txtRangeMin.Text = Table.Rows[0]["RangeMin"].ToString();
                txtRangeFrom.Text = Table.Rows[0]["RangeFrom"].ToString();
                txtRangeTo.Text = Table.Rows[0]["RangeTo"].ToString();
                cmbLeastCount.Text = Table.Rows[0]["LeastCount"].ToString();
                txtTotalRange.Text = Table.Rows[0]["TotalRange"].ToString();
                txtRemarks.Text = Table.Rows[0]["Remarks"].ToString();
                cmbDepartment.SelectedValue = Table.Rows[0]["DepartmentId"].ToString();
                cmbProject.SelectedValue = ItemTable.Rows[0]["ProjectId"].ToString();
                cmbUOM.Text = ItemTable.Rows[0]["MeasureUnit"].ToString();
                cmbUnits.Text = ItemTable.Rows[0]["DrawingUnit"].ToString();
                cmbDisplayType.SelectedValue = Table.Rows[0]["DisplayTypeId"].ToString();
            }
        }


        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnAdd.Text == "&Save")
                    GenerateSlNo();
                if (isvalid() == true)
                {
                    clsItem objItem = new clsItem();
                    clsVItem objVItem = new clsVItem();

                    objVItem.ItemId = Convert.ToInt32(lblItemId.Text);
                    objVItem.ItemCode = txtInstrumentCode.Text.Trim();
                    objVItem.FTCode = Variabl.gFTCodeForInstrumentDetails;
                    objVItem.DrawingNo = ""; //txtDrawingNo.Text.Trim();
                    objVItem.DrawingRevNo = ""; // txtDrawingRevNo.Text.Trim();
                    objVItem.PartRevNo = ""; // txtPartRevNo.Text.Trim();
                    objVItem.RevisionNotes = ""; // txtRevisionNotes.Text.Trim();
                    objVItem.RevisionSheetNo = ""; // txtRevisionSheetNo.Text.Trim();
                    objVItem.HSNCode = "0"; // txtHSNCode.Text.Trim();
                    objVItem.SGST = 0; // Convert.ToDecimal(txtSGST.Text.Trim());
                    objVItem.CGST = 0; // Convert.ToDecimal(txtCGST.Text.Trim());
                    objVItem.IGST = 0; // Convert.ToDecimal(txtIGST.Text.Trim());
                    //if (cmbConsumableSelfLife.SelectedIndex > -1)
                    //    objVItem.ConsSelfLife = Convert.ToDouble(cmbConsumableSelfLife.Text);
                    //else
                        objVItem.ConsSelfLife = 0;

                    //if (cboCategory.Text == null)
                        objVItem.Category = 18;  //Hard Coded for 'Instruments' Category
                    //else
                    //    objVItem.Category = Convert.ToInt32(cboCategory.SelectedValue.ToString());

                    objVItem.ItemName = txtInstrumentName.Text.Trim().ToString();

                    if (cmbUOM.SelectedIndex == -1)
                        objVItem.Unit = "";
                    else
                        objVItem.Unit = cmbUOM.Text.ToString();

                    //if (cboAltUnit.SelectedIndex == -1)
                        objVItem.AltUnit = "";
                    //else
                    //    objVItem.AltUnit = cboAltUnit.Text.ToString();

                    //if (txtUnitRate.Text == "")
                        objVItem.UnitRate = 0;
                    //else
                    //    objVItem.UnitRate = Convert.ToDecimal(txtUnitRate.Text.Trim().ToString());


                    //if (txtOrderLevel.Text == "")
                        objVItem.OrderLevel = 0;
                    //else
                    //    objVItem.OrderLevel = Convert.ToDecimal(txtOrderLevel.Text.Trim().ToString());


                    //if (rdbCustomerPart.Checked == true)
                        objVItem.CustOrStandardPart = 0;
                    //else if (rdbStandardPart.Checked == true)
                    //    objVItem.CustOrStandardPart = 1;



                        objVItem.RackNo = ""; //txtRackNo.Text.Trim();

                    //if (chIsBOM.Checked == true)
                    //    objVItem.IsBOM = true;
                    //else
                        objVItem.IsBOM = false;

                    //if (chIsActive.Checked == true)
                        objVItem.IsActive = true;
                    //else
                    //    objVItem.IsActive = false;

                    //if (cboUnit.Text.Trim().ToUpper() == cboAltUnit.Text.Trim().ToUpper())
                    //{
                        objVItem.UnitConvert = 1;
                    //}
                    //else
                    //{
                    //    objVItem.UnitConvert = Convert.ToDouble(txtEquate.Text.Trim());
                    //}


                    objVItem.BasicCustomsDuty = 0; //Convert.ToDecimal(txtBasicCustomsDuty.Text);
                    objVItem.Cess = 0; // Convert.ToDecimal(txtCess.Text);
                    objVItem.LogisticFactor = 0; // Convert.ToDecimal(txtLogisticFactor.Text);
                    objVItem.DrawingUnit = cmbUnits.Text;

                    objVItem.Density = 0; // Convert.ToDouble(txtDensity.Text.Trim());
                    //objVItem.RawMaterialId = Convert.ToInt32(cmbRawMaterial.SelectedValue);

                    //if (chkOneOff.Checked == true)
                    //    objVItem.OneOff = true;
                    //else
                        objVItem.OneOff = false;

                    objVItem.ItemNameForAnnexure = "";


                    objVItem.CompanyId = Variabl.gCompanyId;
                    objVItem.CreatedBy = Variabl.gUserId;

                    //if (txtFTCode.Text.Length > 5)
                    //    objVItem.FTCode = Convert.ToInt32(txtFTCode.Text.Substring(5, txtFTCode.Text.Length - 5));  //To eliminate first five characters i.e "FT-I-"

                    if (Convert.ToInt32(cmbCustomer.SelectedValue) > 0)
                        objVItem.CustId = Convert.ToInt32(cmbCustomer.SelectedValue);
                    else
                        objVItem.CustId = 0;

                    if (Convert.ToInt32(cmbProject.SelectedValue) > 0)
                        objVItem.ProjectId = Convert.ToInt32(cmbProject.SelectedValue);
                    else
                        objVItem.ProjectId = 0;

                    if (btnAdd.Text == "&Save")
                    {
                        
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                        if (res == DialogResult.Yes)
                        {
                            objVItem.ItemId = Int32.Parse(lblItemId.Text.Trim());

                            if (objItem.SavePartMaster(objVItem) == true)
                            {
                                SaveToInstrumentDetails();
                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                General.CloseForm(this);
                            }
                            else
                            {
                                MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            }
                        }
                    }
                    else if (btnAdd.Text == "&Update")
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                        if (res == DialogResult.Yes)
                        {
                            if (objItem.UpdatePartMaster(objVItem) == true)
                            {
                                UpdateToInstrumentDetails();
                                MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                General.CloseForm(this);
                            }
                            else
                            {
                                MessageBox.Show(Form.ActiveForm, "Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            }
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }

        }

        public void SaveToInstrumentDetails()
        {
            General.Insert_Update_Delete("Insert Into Instrument_Details (ItemId,InstrumentTypeId,MakeModel,RangeMin,RangeFrom,RangeTo,LeastCount,TotalRange,DepartmentId,CustId," +
                "Remarks,SlNo,DisplayTypeId) Values (" + lblItemId.Text + "," + cmbInstrumentType.SelectedValue + ",'" + 
                txtMakeModel.Text + "'," + txtRangeMin.Text + "," + txtRangeFrom.Text + "," + txtRangeTo.Text + "," + cmbLeastCount.Text + "," + txtTotalRange.Text + "," + 
                (Convert.ToInt32(cmbDepartment.SelectedValue)>0?cmbDepartment.SelectedValue.ToString():"0") + "," +  
                (Convert.ToInt32(cmbCustomer.SelectedValue)>0?cmbCustomer.SelectedValue.ToString():"0") + ",'" + txtRemarks.Text  + "'," + lblSlNo.Text + 
                ","  + cmbDisplayType.SelectedValue + ")");
        }

        public void UpdateToInstrumentDetails()
        {
            General.Insert_Update_Delete("Update Instrument_Details Set ItemId=" + lblItemId.Text + ",MakeModel='" + txtMakeModel.Text + "',RangeMin=" + txtRangeMin.Text +
            ",RangeFrom=" + txtRangeFrom.Text +",RangeTo=" + txtRangeTo.Text + ",LeastCount=" + cmbLeastCount.Text + ",TotalRange=" + txtTotalRange.Text + ",DepartmentId=" +
            cmbDepartment.SelectedValue + ",CustId=" + (Convert.ToInt32(cmbCustomer.SelectedValue) > 0 ? cmbCustomer.SelectedValue.ToString() : "0") + 
            ",Remarks='" + txtRemarks.Text + "',InstrumentTypeId=" + cmbInstrumentType.SelectedValue + ",DisplayTypeId=" + cmbDisplayType.SelectedValue +
            " Where ItemId=" + lblItemId.Text);
        }



        public bool isvalid()
        {
            if (string.IsNullOrEmpty(cmbInstrumentType.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Instrument Type!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbInstrumentType.Focus();
                return false;
            }
            else if (string.IsNullOrEmpty(txtInstrumentCode.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Instrument Code", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (string.IsNullOrEmpty(cmbUOM.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select UOM", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbUOM.Focus();
                return false;
            }
            //else if (InstrumentSlNo==0 & btnAdd.Text == "&Save")
            //{
            //    MessageBox.Show(Form.ActiveForm, "Instrument SlNo not generated. Please try again!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtInstrumentCode.Focus();
            //    return false;
            //}
            else if (string.IsNullOrEmpty(txtRangeMin.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please enter Range Min!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtRangeMin.Focus();
                return false;
            }
            else if (string.IsNullOrEmpty(txtRangeFrom.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please enter Range From!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtRangeFrom.Focus();
                return false;
            }
            else if (string.IsNullOrEmpty(txtRangeTo.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please enter Range To!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtRangeTo.Focus();
                return false;
            }
            else if (string.IsNullOrEmpty(cmbLeastCount.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please enter Least Count!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbLeastCount.Focus();
                return false;
            }
            else if (string.IsNullOrEmpty(txtTotalRange.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please enter Total Range!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtTotalRange.Focus();
                return false;
            }

           
            else if (btnAdd.Text == "&Save")
            {
                double RangeMin = General.Val(txtRangeMin.Text);
                double LeastCount = General.Val(cmbLeastCount.Text);
                double RangeFrom = General.Val(txtRangeFrom.Text);
                double RangeTo = General.Val(txtRangeTo.Text);
                double TotalRange = General.Val(txtTotalRange.Text);
                int DisplayTypeId = Convert.ToInt32(cmbDisplayType.SelectedValue);
                string MeasuringUnit = cmbUnits.Text;

                if (General.Chk_Rec_Exist("Select * from  Item where ItemCode='" + txtInstrumentCode.Text + "'") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Instrument Already Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    return false;
                }
                else if (General.Chk_Rec_Exist("Select ID.ItemId from Instrument_Details ID,Item I Where I.ItemId=ID.ItemId and I.DrawingUnit='" + MeasuringUnit +
                    "' and ID.DisplayTypeId=" + cmbDisplayType.SelectedValue + " and ID.InstrumentTypeId=" + cmbInstrumentType.SelectedValue + " and RangeMin=" + RangeMin +
                    " and LeastCount=" + LeastCount + " and RangeFrom=" + RangeFrom + " and RangeTo=" + RangeTo + " and TotalRange=" + TotalRange) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Range,Leastcount,Total Range, Instrument Type, Measuring Unit and Display Type already exists for one of the prevous Instrument. Please try with different parameters!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    return false;
                }


            }

            //else if (General.Chk_Rec_Exist("Select * from subconrfqsub Where RfqId =  " + Variabl.gPRfqId + " and ItemId = " + Variabl.gPGridRowItemId + "") == true && Variabl.gGridAddOrUpdate == true)
            //{
            //    MessageBox.Show(Form.ActiveForm, "  Part Name Already Exist For this RFQ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    return false;
            //}
            //else
            //{
                return true;
            //}


        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void cmbInstrumentType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            
        }

        private void txtRangeMin_MouseHover(object sender, EventArgs e)
        {
            DisplayToolTip(txtRangeMin);
        }

        private void DisplayToolTip(TextBox textbox)
        {
            ToolTip tt = new ToolTip();
            tt.Show("Enter 0 in case of Not Applicable", textbox, textbox.Width, 0, 2000);
        }

        private void txtLeastCount_MouseHover(object sender, EventArgs e)
        {
            //DisplayToolTip(txtLeastCount);
        }

        private void txtRangeFrom_MouseHover(object sender, EventArgs e)
        {
            DisplayToolTip(txtRangeFrom);
        }

        private void txtTotalRange_MouseHover(object sender, EventArgs e)
        {
            DisplayToolTip(txtTotalRange);
        }

        private void txtRangeTo_MouseHover(object sender, EventArgs e)
        {
            DisplayToolTip(txtRangeTo);
        }

        private void txtRangeFrom_TextChanged(object sender, EventArgs e)
        {
            TotalRangeCal();
        }

        public void TotalRangeCal()
        {
            if (txtRangeFrom.Text != "" && txtRangeTo.Text != "")
            {
                txtTotalRange.Text = (Convert.ToDouble(txtRangeTo.Text) - Convert.ToDouble(txtRangeFrom.Text)).ToString();
            }
            if (txtRangeFrom.Text != "" && cmbLeastCount.Text != "")
            {
                txtRangeMin.Text = (Convert.ToDouble(txtRangeFrom.Text) + Convert.ToDouble(cmbLeastCount.Text)).ToString();
            }
        }
        private void txtRangeTo_TextChanged(object sender, EventArgs e)
        {
            TotalRangeCal();
        }

        private void cmbLeastCount_SelectionChangeCommitted(object sender, EventArgs e)
        {
            TotalRangeCal();
        }

        private void GenerateSlNo()
        {
            if (Convert.ToInt32(cmbInstrumentType.SelectedValue) > 0 & btnAdd.Text == "&Save")
            {
                InstrumentSlNo = 0;
                string TypeCode = General.Retrieve_Name("Select Code from Instrument_Type Where Id =" + cmbInstrumentType.SelectedValue);
                
                InstrumentSlNo = General.Retrieve_Id("Select Max(SlNo) from Instrument_Details Where InstrumentTypeId=" + cmbInstrumentType.SelectedValue);
                if (InstrumentSlNo == 0)
                    InstrumentSlNo = 1;
                else
                    InstrumentSlNo = InstrumentSlNo + 1;

                txtInstrumentCode.Text = TypeCode + "(" + InstrumentSlNo + ")";
                //+ "-" +  InstrumentSlNo.ToString("000") ;
                lblSlNo.Text = InstrumentSlNo.ToString();
                

            }
        }
    }
}

