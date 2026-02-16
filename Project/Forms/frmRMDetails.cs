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
    public partial class frmRMDetails : Form
    {
        public int CheckValue { get; set; }
        public int RawMaterialId;
        DataTable RMShapeDetails = new DataTable();



        public frmRMDetails()
        {
            InitializeComponent();
        }

        private void frmRMDetails_Load(object sender, EventArgs e)
        {

            ClearFields();
            LoadDefaults();

        }
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                cmbPartType.SelectedIndex = -1;
                cmbPartForm.SelectedIndex = -1;
                txtRMLength.Text = "0";
                txtRMWidth.Text = "0";
                txtRMThickness.Text = "0";
                txtNesting.Text = "0";
                txtMBQ.Text = "0";
                txtPartQtyFromRM.Text = "0";
                txtUnitRate.Text = "0";
                txtOrderLevel.Text = "0";
                cmbdrawingUnit.SelectedIndex = -1;
                cboUnit.SelectedIndex = -1;
                txtDensity.Text = "0";
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void LoadDefaults()
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();
            string tQuery = "";
            ClearFields();
            General.Load_Combo(cmbPartType, "select * from PartType Order By PartType");
            General.Load_Combo(cmbPartForm, "select Id,PShape from PartShape Order By PShape");
            General.Load_Combo(cmbCurrency, "Select * from CurrencyType Order by CurrencyId");
            //cmbCurrency.SelectedValue = 1;
            General.Load_Combo(cmbRm_Desc_For_AdvLisc, "select Id,Description from rm_descn_for_adv_lic");

            tQuery = "select * from Measurement where IsActive=true order by MeasureName";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            cboUnit.DataSource = table;
            cboUnit.DisplayMember = "MeasureName";
            cboUnit.ValueMember = "MeasureCode";

            cboUnit.SelectedValue = General.Retrieve_Id("select MeasureCode from Measurement where MeasureName =  'Nos'");
            General.Load_Combo(cmbMaterialName, "Select Min(ID),MaterialName from rawmaterialspec GROUP BY MaterialName Order by MaterialName ");
            
            

            if (Variabl.RawMaterialId == 0)
            {
              txtItemId.Text =(General.Get_New_Id("Item", "ItemId")).ToString();
              btnAdd.Text = "&Add";

            }
            else
            {

                 btnAdd.Text = "&Update";
                General.Load_Combo(cmbRawMaterial, "Select ID,concat(MaterialName ,Description ,Specification) from rawmaterialspec ");
                cmbRawMaterial.SelectedValue = Variabl.RawMaterialId;
                
                //General.Load_ComboBox_DispNValue("Select * from Item Where Active = 0 and CategoryCode = (Select CategoryCode from Category Where CategoryName like '%Raw Material%')", cmbRawMaterial, "ItemCode", "ItemId");

                cmbPartType.SelectedValue = General.Retrieve_Id("Select PartTypeId from Item Where ItemId=" + Variabl.gItemIdForRMDetails);
                cmbPartType_SelectionChangeCommitted(null, null);
                cmbPartForm.SelectedValue = General.Retrieve_Id("Select PartFormId from Item Where ItemId=" + Variabl.gItemIdForRMDetails);
                cmbPartForm_SelectionChangeCommitted(null, null);


                cmbRm_Desc_For_AdvLisc.SelectedValue = General.Retrieve_Id("select Rm_Desc_For_AdvLisc from Item Where ItemId= (Select RawMaterialId from item where Itemid = " + Variabl.gItemIdForRMDetails + " )");
                //cmbRawMaterial.SelectedValue = General.Retrieve_Id("Select RawMaterialId from Item Where ItemId=" + Variabl.gItemIdForRMDetails);

                //else
                //{
                //    cmbRawMaterial.SelectedValue = General.Retrieve_Id("Select RawMaterialId from Item Where ItemId=" + Variabl.gItemIdForRMDetails);

                //}
                //cmbRawMaterial.SelectedValue = General.Retrieve_Id("Select RawMaterialId from Item Where ItemId=" + Variabl.gItemIdForRMDetails);
                cmbRawMaterial_SelectionChangeCommitted(null, null);
                if (cmbRawMaterial.SelectedValue != null)
                {
                    txtFTCode.Text = "FT-I-" + (General.Retrieve_Id("Select FTCode from Item Where ItemId = (Select RawMaterialId from item where Itemid = " + Variabl.gItemIdForRMDetails + " )")).ToString("000000");
    
                //txtFTCode.Text = "FT-I-" + (General.Retrieve_Id("Select FTCode from Item Where ItemId = " + cmbRawMaterial.SelectedValue)).ToString("000000");
                }
                //txtFTCode.Text = "FT-I-" + (General.Retrieve_Id("Select FTCode from Item Where ItemId = " + cmbRawMaterial.SelectedValue)).ToString("000000");
                txtRMWeight.Text = General.Retrieve_Double("Select RmWeight from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
                
                CheckValue = General.Retrieve_Id("Select CheckValue from Item Where ItemId=" + Variabl.gItemIdForRMDetails);
                if (CheckValue == 1)
                {
                    chkGrainFlow.Checked = true;
                    lblL.Visible = true;
                    lblLT.Visible = true;
                    lblST.Visible = true;

                    txtRMLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
                    txtRMWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
                    txtRMThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
                }
                else
                {
                    txtRMLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId = " + Variabl.gItemIdForRMDetails + " ").ToString();
                    txtRMWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
                    txtRMThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
                }
                txtNesting.Text = General.Retrieve_Double("Select RMNesting from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
                txtMBQ.Text = General.Retrieve_Double("Select RMMBQ from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
                txtPartQtyFromRM.Text = General.Retrieve_Double("Select PartQtyFromRM from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
                txtDensity.Text = General.Retrieve_Double("Select Density from item where ItemId = (Select RawMaterialId from item where Itemid = " + Variabl.gItemIdForRMDetails + ")").ToString();

                cmbCurrency.SelectedValue = General.Retrieve_Id("Select CurrencyId from Item Where ItemId = (Select RawMaterialId from item where Itemid = " + Variabl.gItemIdForRMDetails + " )").ToString();
                txtCurrencyamt.Text = General.Retrieve_Double("select CurrencyRate from Item Where ItemId= (Select RawMaterialId from item where Itemid = " + Variabl.gItemIdForRMDetails + " )").ToString();

                //Adding DrawingNo and LeadTime Jagannath  15/12/2022
                txtDrawingNo.Text = General.Retrieve_Name("Select DrawingNo from Item Where ItemId = (Select RawMaterialId from item where Itemid = " + Variabl.gItemIdForRMDetails + " )").ToString();
                txtLeadTime.Text = General.Retrieve_Id("Select RMLeadTime from Item Where ItemId = (Select RawMaterialId from item where Itemid = " + Variabl.gItemIdForRMDetails + " )").ToString();
                //End of Adding DrawingNo and LeadTime Jagannath  15/12/2022

                txtRMDescription.Text = General.Retrieve_Name("Select RMDescription from Item Where ItemId = (Select RawMaterialId from item where Itemid = " + Variabl.gItemIdForRMDetails + " )").ToString();

                //RMShapeDetails = General.Get_DBRec_Details("Select * from RMShapeDetails Where RMId = " + Variabl.gItemIdForRMDetails);

                FunWeightCalc();
                
                //if ((General.Retrieve_Id("Select RefRawMaterialSpecId from item where Itemid = " + Variabl.gItemIdForRMDetails + "") == 0))
                //{
                //    ClearFields();
                //}
            }



        }
        public bool GetItemDetails(TextBox txtItemCode)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from  Item where ItemCode='" + txtItemCode.Text + "'";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
            {
                return true;
            }
            else
            {
                return false;
            }
        }



        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (isvalid() == true)
                {
                    clsVItem objVItem = new clsVItem();

                    objVItem.PartTypeId = Convert.ToInt32( cmbPartType.SelectedValue);
                    objVItem.PartShapeId = Convert.ToInt32(cmbPartForm.SelectedValue);
                    objVItem.RmWeight = General.Val(txtRMWeight.Text);
                    objVItem.RMLength = General.Val(txtRMLength.Text);
                    objVItem.RMWidth = General.Val(txtRMWidth.Text);
                    objVItem.RMThickness = General.Val(txtRMThickness.Text);
                    objVItem.RawmaterialSpecId = Convert.ToInt32(cmbRawMaterial.SelectedValue);
                    objVItem.Nesting = General.Val(txtNesting.Text);
                    objVItem.MBQ = General.Val(txtMBQ.Text);
                    objVItem.GrainCheckvalue = CheckValue;
                    objVItem.Category = 1;
                    objVItem.DrawingUnit = cmbdrawingUnit.Text;
                    objVItem.DrawingNo = txtDrawingNo.Text;
                    //objVItem.ItemCode = 
                    if (cboUnit.SelectedIndex == -1)
                        objVItem.Unit = "";
                    else
                        objVItem.Unit = cboUnit.Text.ToString();

                    if (txtUnitRate.Text == "")
                        objVItem.UnitRate = 0;
                    else
                        objVItem.UnitRate = Convert.ToDecimal(txtUnitRate.Text.Trim().ToString());

                    if (txtOrderLevel.Text == "")
                        objVItem.OrderLevel = 0;
                    else
                        objVItem.OrderLevel = Convert.ToDecimal(txtOrderLevel.Text.Trim().ToString());


                    if (txtFTCode.Text.Length > 5)
                    objVItem.FTCode = Convert.ToInt32(txtFTCode.Text.Substring(5, txtFTCode.Text.Length - 5));  //To eliminate first five characters i.e "FT-I-"
                    objVItem.PartQtyFromRM = General.Val(txtPartQtyFromRM.Text);
                    objVItem.ItemId = Convert.ToInt32(txtItemId.Text);
                    objVItem.ItemCode = txtCode.Text;
                    objVItem.ItemName = txtName.Text;
                    objVItem.RawMaterialId = objVItem.ItemId;
                    objVItem.Density= Convert.ToDouble(txtDensity.Text);


                    objVItem.Rm_Desc_For_AdvLisc = Convert.ToInt32(cmbRm_Desc_For_AdvLisc.SelectedValue);
                    objVItem.RMDescription = txtRMDescription.Text;

                    // as per madhava requirement date - 22-09-2022
                    objVItem.CurrencyId = Convert.ToInt16(cmbCurrency.SelectedValue);
                    if (txtCurrencyamt.Text.Trim() != "")
                        objVItem.CurrencyRate = Convert.ToDouble(txtCurrencyamt.Text.Trim());
                    else
                        objVItem.CurrencyRate = 0;
                    //end of req
                    string tQuery = "";
                    if (General.Retrieve_Id("Select Count(*) as tCount  from  Item where ItemCode='" + txtCode.Text + "'") == 0)
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "New RawMaterial Will be Created.  Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                        if (res == DialogResult.Yes)
                        {

                            objVItem.ItemId = Convert.ToInt32(General.Get_New_Id("Item", "ItemId"));
                            objVItem.RawMaterialId = objVItem.ItemId;
                            txtFTCode.Text = "FT-I-" + (General.Retrieve_Id("Select FTCode from Item Where ItemId = (select Max(ItemId) from Item Where FTCode<>0)") + 1).ToString("000000");
                            objVItem.FTCode = Convert.ToInt32(txtFTCode.Text.Substring(5, txtFTCode.Text.Length - 5));  //To eliminate first five characters i.e "FT-I-"


                            tQuery = "INSERT INTO Item (ItemId,ItemCode,CategoryCode,ItemName,MeasureUnit,DrawingUnit,Rate,ROL,PartTypeId,PartFormId,RMWeight," + 
                                "RawMaterialSize_L,RawMaterialSize_W,RawMaterialSize_T,RMNesting,RMMBQ,PartQtyFromRM,CheckValue,CreatedBy,CreatedOn,FTCode,RefRawMaterialSpecId,Density,"  + 
                                "CurrencyId,CurrencyRate,Rm_Desc_For_AdvLisc,DrawingNo,RMLeadTime,RMDescription) VALUES " +
                                    "(" + objVItem.ItemId + ",'" + objVItem.ItemCode.Replace("'", "''") + "'," + objVItem.Category + ",'" + objVItem.ItemName.Replace("'", "''") +
                                    "','" + objVItem.Unit + "','" + objVItem.DrawingUnit + "'," + objVItem.UnitRate + "," + objVItem.OrderLevel + "," + objVItem.PartTypeId +
                                    "," + objVItem.PartShapeId + "," + objVItem.RMWeight + "," + objVItem.RMLength + "," + objVItem.RMWidth + ", " + objVItem.RMThickness + "," + 
                                    objVItem.Nesting + "," + objVItem.MBQ + "," + objVItem.PartQtyFromRM + ",'" + objVItem.GrainCheckvalue + "'," + Variabl.gUserId + ",'" + 
                                    DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVItem.FTCode + "," + objVItem.RawmaterialSpecId + "," + objVItem.Density + ", " + 
                                    objVItem.CurrencyId + "," + objVItem.CurrencyRate + "," + objVItem.Rm_Desc_For_AdvLisc + ",'" + objVItem.DrawingNo + "'," + objVItem.RMLeadTime + 
                                    ",'" + objVItem.RMDescription + "')";
                            General.Execute_Query(tQuery);

                            
                        }
                        else
                        {
                            return;
                        }
                    }
                    else
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "There is Raw material created with same description previously. Do you want to use same RM? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                        if (res == DialogResult.Yes)
                        {
                            objVItem.RawMaterialId = General.Retrieve_Id("Select ItemId from  Item where ItemCode='" + txtCode.Text + "'");
                            General.Insert_Update_Delete("UPDATE Item SET ItemCode= '" + objVItem.ItemCode.Replace("'", "''") + "',CategoryCode=" + objVItem.Category +
                            ",ItemName='" + objVItem.ItemName.Replace("'", "''") + "',MeasureUnit='" + objVItem.Unit +
                            "', Rate= " + objVItem.UnitRate + ",ROL=" + objVItem.OrderLevel +
                            ",DrawingUnit = '" + objVItem.DrawingUnit + "',ModifiedBy=" + Variabl.gUserId + ",ModifiedOn='" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") +
                            "',PartTypeId = " + objVItem.PartTypeId + ",PartFormId=" + objVItem.PartShapeId + ",RMWeight = " + objVItem.RmWeight +
                            ",RawMaterialSize_L = " + objVItem.RMLength + ",RawMaterialSize_W = " + objVItem.RMWidth + ",RawMaterialSize_T = " + objVItem.RMThickness +
                            ",RawMaterialId=" + objVItem.RawMaterialId + ",RMNesting=" + objVItem.Nesting + ",RMMBQ=" + objVItem.MBQ + ",PartQtyFromRM=" + objVItem.PartQtyFromRM +
                            ",CheckValue ='" + objVItem.GrainCheckvalue + "',FTCode = " + objVItem.FTCode + ",RefRawMaterialSpecId = " + objVItem.RawmaterialSpecId +
                            ",Density = " + objVItem.Density + ", CurrencyId =" + objVItem.CurrencyId + ", CurrencyRate =" + objVItem.CurrencyRate +
                            ",Rm_Desc_For_AdvLisc =" + objVItem.Rm_Desc_For_AdvLisc + ",DrawingNo='" + objVItem.DrawingNo + "',RMLeadTime=" + objVItem.RMLeadTime +
                            ",RMDescription='" + objVItem.RMDescription + "' where ItemId=" + objVItem.RawMaterialId + " ");
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Description can not be repeated. Please create RM with different description and try again ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return;
                        }
                    }
                    {

                        //General.Insert_Update_Delete("Update Item Set FTCode=" + objVItem.FTCode + " Where ItemId=" + cmbRawMaterial.SelectedValue);
                        General.Insert_Update_Delete("Update Item Set PartTypeId = " + objVItem.PartTypeId + ",PartFormId=" + objVItem.PartShapeId + ",RMWeight = " + objVItem.RmWeight +
                            ",RawMaterialSize_L = " + objVItem.RMLength + ",RawMaterialSize_W = " + objVItem.RMWidth + ",RawMaterialSize_T = " + objVItem.RMThickness +
                            ",RawMaterialId=" + objVItem.RawMaterialId + ",RMNesting=" + objVItem.Nesting + ",RMMBQ=" + objVItem.MBQ + ",PartQtyFromRM=" + objVItem.PartQtyFromRM +
                            ",CheckValue ='" + objVItem.GrainCheckvalue + "' Where ItemId = " + Variabl.gItemIdForRMDetails);
                    }
                    MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    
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
            if (string.IsNullOrEmpty(cmbRawMaterial.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Part No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbRawMaterial.Enabled == true)
                {
                    cmbRawMaterial.Focus();
                }
                return false;
            }
            else if (string.IsNullOrEmpty(cmbdrawingUnit.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Measuring Unit .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                return false;
            }
            else if (string.IsNullOrEmpty(cboUnit.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select UOM.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cboUnit.Enabled == true)
                {
                    cboUnit.Focus();
                }
                return false;
            }
            else if (string.IsNullOrEmpty(cmbPartType.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select PartType.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbPartType.Enabled == true)
                {
                    cmbPartType.Focus();
                }
                return false;
            }
            else if (string.IsNullOrEmpty(cmbPartForm.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select PartForm.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbPartForm.Enabled == true)
                {
                    cmbPartForm.Focus();
                }
                return false;
            }
            else if (string.IsNullOrEmpty(txtDensity.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Density.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtDensity.Enabled == true)
                {
                    txtDensity.Focus();
                }
                return false;
            }
            // as madhava told ..requirement completed below . unitrate and currency mandatory  // date - 22-09-2022
            else if (txtUnitRate.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Unit Rate should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                txtUnitRate.Focus();
                return false;
            }
            else if (cmbCurrency.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Currency Type", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                cmbCurrency.Focus();
                return false;
            }

            else if (string.IsNullOrEmpty(cmbRm_Desc_For_AdvLisc.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Raw Material Description For Advance Licensing Unit .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                return false;
            }
            // end of above req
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
            if (cmbPartType.SelectedIndex > -1)
            {
                if (Convert.ToInt16(cmbPartType.SelectedValue) == 1 | Convert.ToInt16(cmbPartType.SelectedValue) == 4)
                    General.Load_Combo(cmbPartForm, "Select * from PartShape where PartTypeId = 1 Order by PShape");
                else
                    General.Load_Combo(cmbPartForm, "Select * from PartShape where PartTypeId = " + cmbPartType.SelectedValue + " Order by PShape");

                if (Convert.ToInt16(cmbPartType.SelectedValue) > 1)
                {
                    txtRMDescription.Text = "";
                    txtRMDescription.ReadOnly = false;
                }
                else
                    txtRMDescription.ReadOnly = true;
            }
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
                txtRMWeight.Enabled = false;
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
                txtRMWeight.Enabled = false;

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
                txtRMWeight.Enabled = false;
            }
            else
                txtRMWeight.Enabled = true;
        }

        //private void itemcodeValidation()
        //{
        //    if ( General.Retrieve_Id("Select Count(*) as tCount  from  Item where ItemId ='" + txtItemId.Text + "'") == 0)
        //    {
        //        if (General.Retrieve_Id("Select Count(*) as tCount  from  Item where ItemCode='" + txtCode.Text + "'") == 0)
        //        {
        //            MessageBox.Show(Form.ActiveForm, "Item Already Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //            txtCode.Focus();
        //            
        //        }
        //    }

        //}


        private void FunWeightCalc()
        {
            Double density;
            int PartShapeId;
            int RMId = 0;
            String DrawingUnit;
            string PartShape;
            double Weight = 0;

            if (Convert.ToInt32(cmbRawMaterial.SelectedValue) > 0 & Convert.ToInt32(cmbPartType.SelectedValue) > 0 & Convert.ToInt32(cmbPartForm.SelectedValue) > 0 & (txtDensity.Text).ToString() != "")
            {
                RMId = General.Retrieve_Id("Select RawMaterialId from item where Itemid = " + Variabl.gItemIdForRMDetails + ""); //General.Retrieve_Id("Select RawMaterialId from EnquiryItem where ItemId =" + Variabl.gSalesEnquiryItemId);
                //General.Retrieve_Id("Select RawMaterialId from EnquiryItem where ItemId =" + Variabl.gSalesEnquiryItemId);
                // DataTable Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + Variabl.gItemId + "");
                //lblRMUnit.Text = General.Retrieve_Name("Select MeasureUnit from Item where ItemId = " + RMId + "");
                //density = General.Retrieve_Double("Select Density from Item where ItemId = " + RMId + "");
                density = Convert.ToDouble(txtDensity.Text);
                //DrawingUnit = General.Retrieve_Name("Select DrawingUnit from Item where ItemId = " + RMId + "");
               DrawingUnit = cmbdrawingUnit.Text;
               PartShapeId = Convert.ToInt32(cmbPartForm.SelectedValue); // General.Retrieve_Id("Select  PartFormId from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " ");

                PartShape = General.Retrieve_Name("select PShape from PartShape where Id = " + PartShapeId + "");

                if (PartShape == "Cuboid")
                {
                    if ((txtRMLength.Text).ToString() != "" & txtRMWidth.Text != "" & txtRMThickness.Text != "")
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

                }

                if (PartShape == "Cylinder")
                {
                    if ((txtRMLength.Text).ToString() != "" & txtRMWidth.Text != "")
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

                }

                if (PartShape == "Tube")
                {
                    if ((txtRMLength.Text).ToString() != "" & txtRMWidth.Text != "" & txtRMThickness.Text != "")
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

                }


                txtRMWeight.Text = Weight.ToString("0.00");
            }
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

        private void cmbRawMaterial_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbRawMaterial.SelectedValue) > 0)
            {
                    if (Variabl.RawMaterialId != 0 && Convert.ToInt32(cmbRawMaterial.SelectedValue) == Variabl.RawMaterialId)
                    {
                        RawMaterialId = General.Retrieve_Id("Select RawMaterialId from item where Itemid = " + Variabl.gItemIdForRMDetails + "");
                        txtItemId.Text = RawMaterialId.ToString();
                        //txtFTCode.Text = "FT-I-" + (General.Retrieve_Id("Select FTCode from Item Where ItemId = (select Max(ItemId) from Item Where FTCode<>0)") + 1).ToString("000000");
                        cmbdrawingUnit.Text = General.Retrieve_Name("select DrawingUnit from Item where itemId = " + RawMaterialId + "");
                        cboUnit.Text = General.Retrieve_Name("select MeasureUnit from Item where itemId = " + RawMaterialId + "");
                        txtUnitRate.Text = General.Retrieve_Double("select Rate from Item where itemId = " + RawMaterialId + " ").ToString();
                        txtOrderLevel.Text = General.Retrieve_Double("select ROL from Item where  itemId = " + RawMaterialId + " ").ToString();
                        txtCode.Text = General.Retrieve_Name(" Select ItemCode from Item where ItemId = " + RawMaterialId + " ") +"-"+ General.Retrieve_Name("Select CompRefNo from Item where Itemid = "+ Variabl.gItemIdForRMDetails + " ");
                        txtName.Text = General.Retrieve_Name(" Select ItemName from Item where ItemId = " + RawMaterialId + " ");
                    }
                    else
                    {
                        txtFTCode.Text = "FT-I-" + (General.Retrieve_Id("Select FTCode from Item Where ItemId = (select Max(ItemId) from Item Where FTCode<>0)") + 1).ToString("000000");
                        txtCode.Text = General.Retrieve_Name(" Select  concat(Description,' ',Specification) from rawmaterialspec where ID = " + cmbRawMaterial.SelectedValue + " ")+"-" + General.Retrieve_Name("Select CompRefNo from Item where Itemid = " + Variabl.gItemIdForRMDetails + " ");
                        txtName.Text = General.Retrieve_Name(" Select MaterialName from rawmaterialspec where ID = " + cmbRawMaterial.SelectedValue + " ");
                        txtRMLength.Text = "0";
                        txtRMWidth.Text = "0";
                        txtRMThickness.Text = "0";
                        txtNesting.Text = "0";
                        txtMBQ.Text = "0";
                        txtPartQtyFromRM.Text = "0";
                    }
              }
        }

        private void chkGrainFlow_CheckedChanged(object sender, EventArgs e)
        {
            if (chkGrainFlow.Checked == true)
            {
                CheckValue = 1;

                lblL.Visible = true;
                lblLT.Visible = true;
                lblST.Visible = true;

                txtRMLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
                txtRMWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
                txtRMThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId=" + Variabl.gItemIdForRMDetails).ToString();
            }

            else
            {
                CheckValue = 2;

                lblL.Visible = false;
                lblLT.Visible = false;
                lblST.Visible = false;
                txtRMLength.Text = "0";
                txtRMWidth.Text = "0";
                txtRMThickness.Text = "0";


            }


        }
        private void ItemCodeCreation()
        {
            if (Convert.ToInt32(cmbRawMaterial.SelectedValue) > 0)
            {
                txtCode.Text = General.Retrieve_Name("Select concat(Description ,Specification) from rawmaterialspec where id = " + cmbRawMaterial.SelectedValue + " ") + " - (" + lblL.Text + ")" + General.Val(txtRMLength.Text) + "X (" + lblLT.Text + ")" + General.Val(txtRMWidth.Text) + " X (" + lblST.Text + ")" + General.Val(txtRMThickness.Text) + "(" + cmbdrawingUnit.Text + ")" + "-" + cmbPartForm.Text;
            }
        }

        private void txtRMLength_TextChanged_1(object sender, EventArgs e)
        {
            if (txtRMLength.Text != "")
            {
                ItemCodeCreation();
                FunWeightCalc();
            }
        }

        private void txtRMWidth_TextChanged_1(object sender, EventArgs e)
        {
            if (txtRMWidth.Text != "")
            {
                ItemCodeCreation();
                FunWeightCalc();
            }
        }

        private void txtRMThickness_TextChanged_1(object sender, EventArgs e)
        {
            if (txtRMThickness.Text != "")
            {
                ItemCodeCreation();
                FunWeightCalc();
            }
        }

        private void txtDensity_TextChanged(object sender, EventArgs e)
        {
            FunWeightCalc();
        }

        private void cmbCurrency_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if(cmbCurrency.SelectedValue != null )
            {
                if (Convert.ToInt32(cmbCurrency.SelectedValue) == 1)
                {

                    groupBox1.Visible = false;
                }
                else
                {

                    lblSymbol.Text = General.Retrieve_Name("Select Symbol from CurrencyType where CurrencyId = "+ cmbCurrency.SelectedValue +" ");
                    groupBox1.Visible = true;
                }
            }
           
        }

        private void cmbMaterialName_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if(Convert.ToInt32(cmbMaterialName.SelectedValue)>0)
            {
                General.Load_Combo(cmbDescription, "Select Distinct(ID),Description from rawmaterialspec Where MaterialName='" + cmbMaterialName.Text + "'");
            }
        }

        private void cmbDescription_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbDescription.SelectedValue) > 0)
            {
                General.Load_Combo(cmbRawMaterial, "Select ID,concat(MaterialName,' ',Description,' ',Specification) from rawmaterialspec Where Description='" + cmbDescription.Text + "' and MaterialName='" + cmbMaterialName.Text + "'");
            }
        }
    }
}

