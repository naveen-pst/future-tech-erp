using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using eTrans.Modules;
using eTrans.ClassImpl;
using eTrans.ClassDomain;

namespace eTrans.Forms
{
    public partial class frmDcInwardsLGRN_ItemDesc : Form
    {
        
        public frmDcInwardsLGRN_ItemDesc()
        {
            InitializeComponent();
        }

        FrmDCInwardsLGRN RefFrmDCInwardsLGRN = new FrmDCInwardsLGRN();
        bool new_flag = false;
        public string BatchNo_Itemdesc { get; set; }
        public string RawMaterial_Itemdesc { get; set; }
        public double Width { get; set; }
        public double Thickness { get; set; }
        public double Difference { get; set; }

        public int Qty { get; set; }


        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                //EnquiryTable = General.Clear_Grid("EnquirySalesSub", "EnquiryId");
                rdbOK.Checked = true;

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }



        }

        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int ItemId = 0;
                //if chk_for_modification() = true Then
                
                    clsDcInwardsLGRN_ItemDesc objItemDesc = new clsDcInwardsLGRN_ItemDesc();

                    clsVDcInwardsLGRN_ItemDesc objVItemDesc = new clsVDcInwardsLGRN_ItemDesc();
                    int NoOfItems;
                    //" (" + objVItemDesc.DCId + "," + objVItemDesc.ItemId + ",'" + objVItemDesc.UOM + "'," + objVItemDesc.Qty + "," + objVItemDesc.ShapeId + "," + "," + objVItemDesc.CompoPerBlock +

                    //"','" + objVItemDesc.BlockAsPerReqmt + "'," + objVItemDesc.Length + "," + objVItemDesc.Width + "," + objVItemDesc.Thickness + ",'" + objVItemDesc.Remarks +
                    //"','" + objVItemDesc.BatchNo + "','" + objVItemDesc.Specification + "'," + objVItemDesc.CompanyId + ")";
                    ItemId = General.Retrieve_Id("Select ItemId From Item where ItemCode = '" + lblItemId.Text + "'");
                    objVItemDesc.DCId = Convert.ToInt32(txtDCId.Text.Trim());
                    objVItemDesc.ItemId = ItemId;
                    objVItemDesc.UOM = cmbUOM.SelectedText;
                    objVItemDesc.Qty = Convert.ToDouble(txtQty.Text.Trim());
                    objVItemDesc.ShapeId = Convert.ToInt32(cmbShape.SelectedValue);
                   
                    objVItemDesc.CompoPerBlock = Convert.ToDouble(txtCompPerBlock.Text.Trim());
                    //objVItemDesc.BlockAsPerReqmt = dtpRFQDate.Value;
                    objVItemDesc.Length = Convert.ToDouble(txtLength.Text.Trim());
                    objVItemDesc.Width = Convert.ToDouble(txtWidth.Text.Trim());
                    objVItemDesc.Thickness = Convert.ToDouble(txtThickness.Text.Trim());
                    objVItemDesc.Remarks = txtRemarks.Text;
                    //   objVItemDesc.RFQMode = txtRFQMode.Text.Trim();
                    objVItemDesc.BatchNo = txtBatchNo.Text.Trim();

                    objVItemDesc.Specification = Convert.ToInt32(cmbRMSpec.SelectedValue);
                    
                    if (rdbOK.Checked == true)
                        objVItemDesc.BlockAsPerReqmt = true;
                    else if (rdbNotOk.Checked == true)
                        objVItemDesc.BlockAsPerReqmt = false;

                    objVItemDesc.CompanyId = Variabl.gCompanyId;

                    DialogResult res;
                    if (btnAdd.Text == "&Add")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        //objVItemDesc.DCId = Convert.ToInt32(txtEnquiryId.Text.Trim());
                        //NoOfItems = EnquiryTable.Rows.Count;
                        
                        if (objItemDesc.SaveItemDesc(objVItemDesc, btnAdd) == true)
                        {
                            //if ((new_flag == false))
                            //{
                            //    Delete_Details_DcInvId_from_DB();
                            //}
                            
                            new_flag = false;
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            
                            ClearFields();

                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                        }

                }
                    BatchNo_Itemdesc = objVItemDesc.BatchNo;
                    RawMaterial_Itemdesc = lblItemId.Text + "*" + objVItemDesc.Length + "*" + objVItemDesc.Width + "*" + objVItemDesc.Thickness;
                    Width = Convert.ToDouble(objVItemDesc.Width);
                    Thickness = Convert.ToDouble(objVItemDesc.Thickness);
                    Qty = Convert.ToInt32(objVItemDesc.Qty);
                    

                    this.Close();
            }


            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
   
        }

        private void LWT_LblChange()
        {
            // Dim objSalesEnquiryGridMoreDetails As New frmSalesEnquiryGridMoreDetails()
            
            int ShapeId1 = 0;

            int ShapeId2 = 0;

            

            ShapeId1 = General.Retrieve_Id("Select Id from PartShape where PShape = 'Cuboid' ");

           

            ShapeId2 = General.Retrieve_Id("Select Id from PartShape where PShape = 'Cylinder' ");




            // If cmbPartType.SelectedValue = PartTypeId1 Then

            if ((Convert.ToInt32(cmbShape.SelectedValue) == ShapeId1))
            {
                lblLength.Text = "Length";
                lblWidth.Text = "Width";
                lblThickness.Text = "Thickness";
                txtLength.Enabled = true;
                txtWidth.Enabled = true;
                txtThickness.Enabled = true;
                GroupBox1.Enabled = true;


                //General.Load_ComboBox_DispNValue("Select RM_Type from Rm_Type where PartShape_Id = " & cmbPartForm.SelectedValue & "  Order by PartShape_Id", objSalesEnquiryGridMoreDetails.cmbRMType, "RM_Type", "Id")



            }
            else if ((Convert.ToInt32(cmbShape.SelectedValue) == General.Retrieve_Id("Select Id from PartShape where PShape = 'Rectangle' ")))
            {
                lblLength.Text = "Length";
                lblWidth.Text = "Width";
                lblThickness.Text = "Thickness";
                txtLength.Enabled = true;
                txtWidth.Enabled = true;
                txtThickness.Enabled = true;
                GroupBox1.Enabled = true;
            }
            else if (Convert.ToInt32(cmbShape.SelectedValue) == General.Retrieve_Id("Select Id from PartShape where PShape = 'Cylinder' "))
            {
                lblLength.Text = "Length";
                lblWidth.Text = "OD";
                txtThickness.Text = "0.00";
                txtThickness.Enabled = false;
                GroupBox1.Enabled = true;

            }
            else if ( Convert.ToInt32(cmbShape.SelectedValue) == General.Retrieve_Id("Select Id from PartShape where PShape = 'Tube' "))
            {
                lblLength.Text = "Length";
                lblWidth.Text = "OD";
                txtThickness.Text = "0.00";
                txtThickness.Enabled = false;
                GroupBox1.Enabled = true;
            }

          
        }

        private void cmbShape_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LWT_LblChange();
        }

        private void LoadDefaults()
        {
            clsDcInwardsLGRN_ItemDesc objItemDesc = new clsDcInwardsLGRN_ItemDesc();
            objItemDesc.LoadComboDefaults(cmbShape, cmbUOM,cmbRMSpec);
            //Fetch values from Enquiry with respect to this Item and PO/Quote
            //Variabl.gPoID
            //End of fetching values from Enquiry
            
            string ItemCode = General.Retrieve_Name("Select ItemCode from Item where ItemId = " + Variabl.gItemId + "");
            //if (Variabl.gGridAddOrUpdate == true)
            if (General.Chk_Rec_Exist("Select * from DcIncomingSubItemDesc where ItemId = " + Variabl.gItemId + " and DCId = " + Variabl.gGrngridchildDcId + " and BatchNo = '"+ Variabl.gBatchNo +"' ") == false)
            {
               
                txtDCId.Text = Variabl.gGrngridchildDcId;

                txtLength.Text = General.Retrieve_Name("select RawMaterialSize_L from Item where ItemId = " + Variabl.gItemId + "");
                txtWidth.Text = General.Retrieve_Name("select RawMaterialSize_W from Item where ItemId = " + Variabl.gItemId + "");
                txtThickness.Text = General.Retrieve_Name("select RawMaterialSize_T from Item where ItemId = " + Variabl.gItemId + "");
                cmbShape.SelectedValue = General.Retrieve_Id("Select PartShapeId from Item where ItemId = " + Variabl.gItemId + "");
                //txtCompPerBlock.Text = General.Retrieve_Name("select NoOfComps from CompMaster where ItemId = (Select ItemId from Item where ItemCode = '" & lblItemCode & "')")
                cmbRMSpec.SelectedValue = General.Retrieve_Id("Select RawMaterialId from Item Where ItemId = " + Variabl.gItemId + "");
                txtRemarks.Text = "";
                rdbOK.Checked = true;
                txtBatchNo.Text = "";
                txtQty.Text = "0";
                lblItemId.Text = ItemCode;
            }
            else
            {
                DataTable Table = General.Get_DBRec_Details("Select * from DcIncomingSubItemDesc where ItemId = " + Variabl.gItemId + " and DCId = " + Variabl.gGrngridchildDcId + "");
                btnAdd.Text = "&Update";
                txtDCId.Text = Variabl.gGrngridchildDcId;
                lblItemId.Text = ItemCode;
                txtLength.Text = General.Retrieve_Name("select Length from DcIncomingSubItemDesc where ItemId = " + Variabl.gItemId + " and BatchNo = '" + Variabl.gBatchNo + "' and DCId = " + Variabl.gGrngridchildDcId + "   ");
                txtWidth.Text = General.Retrieve_Name("select Width from DcIncomingSubItemDesc where ItemId = " + Variabl.gItemId + " and BatchNo = '" + Variabl.gBatchNo + "' and DCId = " + Variabl.gGrngridchildDcId + " ");
                txtThickness.Text = General.Retrieve_Name("select Thickness from DcIncomingSubItemDesc where ItemId = " + Variabl.gItemId + " and BatchNo = '" + Variabl.gBatchNo + "' and DCId = " + Variabl.gGrngridchildDcId + "  ");
                cmbShape.Text = General.Retrieve_Name("Select PShape from PartShape where Id in (Select ShapeId from DcIncomingSubItemDesc where ItemId = " + Variabl.gItemId + " and DCId = " + Variabl.gGrngridchildDcId + ")");
                //txtCompPerBlock.Text = General.Retrieve_Name("select NoOfComps from CompMaster where ItemId = (Select ItemId from Item where ItemCode = '" & lblItemCode & "')")
                txtRemarks.Text = Convert.ToString(Table.Rows[0]["Remarks"]);
                //rdbOK.Checked = Convert.ToBoolean(Table.Rows[0][""]);
                txtBatchNo.Text = Convert.ToString(Table.Rows[0]["BatchNo"]);
                txtQty.Text = Convert.ToString(Table.Rows[0]["Qty"]);
                txtCompPerBlock.Text = Convert.ToString(Table.Rows[0]["CompoPerBlock"]);
                if (Convert.ToBoolean(Table.Rows[0]["BlockAsPerReqmt"]) == true)
                    rdbOK.Checked = true;
                else 
                    rdbNotOk.Checked = false;

                
            }
           
          }

        private void frmDcInwardsLGRN_ItemDesc_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void lblItemId_TextChanged(object sender, EventArgs e)
        {
            txtLength.Text = General.Retrieve_Name("select RawMaterialSize_L from Item where ItemCode = '" + lblItemId.Text + "'");
            txtWidth.Text = General.Retrieve_Name("select RawMaterialSize_W from Item where ItemCode = '" + lblItemId.Text + "'");
            txtThickness.Text = General.Retrieve_Name("select RawMaterialSize_T from Item where ItemCode = '" + lblItemId.Text + "'");
            cmbShape.SelectedValue = General.Retrieve_Id("Select PartShapeId from Item where ItemCode = '" + lblItemId.Text + "'");
            cmbUOM.Text = General.Retrieve_Name("select MeasureUnit from Item where ItemCode = '" + lblItemId.Text + "'");
            cmbRMSpec.SelectedValue = General.Retrieve_Id("Select RawMaterialId from Item Where ItemCode = '" + lblItemId.Text + "'");
        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            if (General.Val(txtQty.Text) > 0)
            {
                txtCompPerBlock.Text = Convert.ToDouble(General.Retrieve_Id("Select RMNesting from Item where ItemId = " + Variabl.gItemId + "") * General.Val(txtQty.Text)).ToString();
            }
        }

        private void chkChangeSize_CheckedChanged(object sender, EventArgs e)
        {
            txtThickness.Enabled = true;
            txtWidth.Enabled = true;
            txtLength.Enabled = true;
        }
    }
}
