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
    public partial class frmPurchaseIndentGridDetails : Form
    {

        clsPurchaseIndentGridDetails objpurchIndentGridDetails = new clsPurchaseIndentGridDetails();
        clsVPurchaseIndentGridDeatils objVpurchaseIndentGridDetails = new clsVPurchaseIndentGridDeatils();

        public int SLNO { get; set; }
        public int IndentId { get; set; }
        public int ItemId { get; set; }
        public int CategoryCode { get; set; }
        public double QtyRequired { get; set; }
        public double QtyInsStock { get; set; }
        public double QtyToBeProcured { get; set; }
        public double Length { get; set; }
        public double Width { get; set; }
        public double Thickness { get; set; } 
        public string Remarks { get; set; }
        public string ToolType { get; set; }

        //added the ForPartNo to Grid on 22/06/2021
        public int ForPartNoId { get; set; }

        public frmPurchaseIndentGridDetails()
        {
            InitializeComponent();
        }

        private void frmPurchaseIndentGridDetails_Load(object sender, EventArgs e)
        {

            ClearFields();
            LoadDefaults();

        }
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                cmbPartNo.SelectedIndex = -1;

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        private void LoadDefaults()
        {
            objpurchIndentGridDetails.LoadComboDefaults(cmbPartNo);
            General.Load_Combo(cmbCategory, "Select CategoryCode,CategoryName from Category Order by CategoryName");
            //added the ForPartNo to Grid on 22/06/2021
            //General.Load_Combo(cmbForPart, "Select I.ItemId,I.ItemCode from Item I,ProjectItemDetails P Where P.ProjectId=" + Variabl.gIndentNo +
            //    " and P.PartId=I.ItemId Order by ItemCode");
            General.Load_Combo(cmbForPart, "Select I.ItemId,I.CompRefNo from Item I,ProjectItemDetails P Where P.ProjectId=" + Variabl.gIndentNo +
                " and P.PartId=I.ItemId Order by ItemCode");

            
            txtQtyProcd.Text = "0";
            txtQtyReqd.Text = "0"; 
            cmbPartNo.Text = "";
            cmbCategory.Text = "";
            txtLength.Text = "0";
            txtWidth.Text = "0";
            txtThickness.Text = "0";


            if (Variabl.gGridAddOrUpdate == true)
            {
                
                btnAdd.Text = "&Add";

                txSlNo.Text = (Variabl.gPGridSlNo + 1).ToString();
                txtIndentId.Text = Variabl.gIndentId.ToString();
                txtQtyProcd.ReadOnly = true;
            }
            else
            {

                objpurchIndentGridDetails.LoadComboDefaults(cmbPartNo);
                int MainStoreId = 0;
                DataTable Table = General.Get_DBRec_Details("Select * from PurchaseIndentSub where IndentId = " + Variabl.gIndentId + " and  SlNo = " + Variabl.gPGridSlNo + " and ItemId=" + Variabl.gItemId + " ");
                btnAdd.Text = "&Update";

                //added the ForPartNo to Grid on 22/06/2021
                General.Load_Combo(cmbForPart, "Select I.ItemId,I.CompRefNo from Item I,ProjectItemDetails P Where P.ProjectId=" + Variabl.gIndentNo +
                " and P.PartId=I.ItemId Order by ItemCode");
                cmbForPart.SelectedValue = Variabl.gForPartNoId;
                cmbForPart_SelectionChangeCommitted(null, null);

                txtIndentId.Text = Variabl.gIndentId.ToString();
                txSlNo.Text = Variabl.gPGridSlNo.ToString();
                cmbCategory.SelectedValue = General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + Variabl.gItemId + " ");
                cmbCategory_SelectionChangeCommitted(null, null);
                General.Load_Combo(cmbPartNo, "Select itemId,ItemCode from Item Where ItemId = " + Variabl.gItemId + "  ");
                cmbPartNo.SelectedValue = Variabl.gItemId;
                cmbPartNo_SelectionChangeCommitted_1(null, null);
                cmbPartNo.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gItemId + " ");
                
                cmbFTCodeWithToolTip.SelectedValue = Variabl.gItemId;
                txtQtyReqd.Text = Convert.ToString(Table.Rows[0]["QtyRequired"].ToString());
                txtQtystk.Text = Convert.ToString(Table.Rows[0]["QtyInStock"].ToString());
                txtQtyProcd.Text = Convert.ToString(Table.Rows[0]["QtyToBeProcured"].ToString());
                txtRemarks.Text = Table.Rows[0]["Remarks"].ToString();
                txtQtyProcd.ReadOnly = false;
               
                cmbForPart.SelectedValue = Variabl.gForPartNoId;
               

                //txtQtyReqd.Text = Convert.ToString(QtyRequired);
                //txtQtystk.Text = Convert.ToString(QtyInsStock);
                //txtQtyProcd.Text = Convert.ToString(QtyToBeProcured);
                //txtRemarks.Text = Convert.ToString(Remarks);

                // cmbUOM.Text = Variabl.gpGridUom;
            }



        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (isvalid() == true)
                {


                    if (!string.IsNullOrEmpty(cmbPartNo.Text))
                    {
                        SLNO = Convert.ToInt32(txSlNo.Text);
                        IndentId = Convert.ToInt32(txtIndentId.Text.Trim());
                        //ItemId = General.Retrieve_Id("Select ItemId from Item where ItemCode ='" + cmbPartNo.Text + "'");
                        ItemId = Convert.ToInt32(cmbPartNo.SelectedValue);
                        
                        //ItemName = (General.Retrieve_Name("Select ItemName from Item where ItemCode ='" + cmbPartNo.Text + "'").ToString());
                        QtyRequired = General.Val(txtQtyReqd.Text);
                        QtyInsStock = General.Val(txtQtystk.Text);
                        QtyToBeProcured = General.Val(txtQtyProcd.Text);
                        Length = General.Val(txtLength.Text);
                        Width = General.Val(txtWidth.Text);
                        Thickness = General.Val(txtThickness.Text);
                        Remarks = txtRemarks.Text;
                        ToolType = cmbCategory.Text.ToString();
                        //added the ForPartNo to Grid on 22/06/2021
                        ForPartNoId = Convert.ToInt32(cmbForPart.SelectedValue);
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
            if (string.IsNullOrEmpty(cmbPartNo.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Part No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbPartNo.Enabled == true)
                {
                    cmbPartNo.Focus();
                }
                return false;
            }
            else if (string.IsNullOrEmpty(txtQtyProcd.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Qty .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //if (txtQty.Enabled == true)
                //{
                //    txtQty.Focus();
                //}
                return false;
            }

           else if (string.IsNullOrEmpty(cmbForPart.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select ForPart No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbForPart.Enabled == true)
                {
                    cmbForPart.Focus();
                }
                return false;
            }
            //else if (string.IsNullOrEmpty("cmbUOM.Text"))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please Enter Unit Price .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    //if (txtUnitPrice.Enabled == true)
            //    //{
            //    //    txtUnitPrice.Focus();
            //    //}
            //    return false;
            // }
            else if (General.Chk_Rec_Exist("Select * from PurchaseIndentSub Where IndentId =  " + Variabl.gPurchaseIndentId + " and ItemId = " + cmbPartNo.SelectedValue + "") == true && Variabl.gGridAddOrUpdate == true)
            {
                MessageBox.Show(Form.ActiveForm, "  Part Name Already Exist For this Indent", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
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
            ItemId = 0;
        }


        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            //{
            //    e.Handled = true;
            //}
        }

        private void cmbPartNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(cmbPartNo.Text) && cmbPartNo.SelectedIndex > -1 && cmbPartNo.Text != "System.Data.DataRowView")
            {

                DataTable Table = General.Get_DBRec_Details("Select * from Item where ItemCode ='" + cmbPartNo.Text + "'");

                //CmbItemName.Text = Table.Rows[0]["ItemName"].ToString();
                //txtQtyReqd.Text = Table.Rows[0]["QtyRequired"].ToString();

            }

        }

        private void txtQtyReqd_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtQtyReqd_TextChanged(object sender, EventArgs e)
        {
            if (txtQtyReqd.Text != "")
            {
                txtQtyProcd.Text = (General.Val(txtQtyReqd.Text) - General.Val(txtQtystk.Text)).ToString();
                //txtQtyProcd.Text = "0";
            }
        }

        private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbPartNo.SelectedValue) > 0)
            {
                cmbFTCodeWithToolTip.SelectedValue = cmbPartNo.SelectedValue;
                int MainStoreId = 0;
                MainStoreId = General.Retrieve_Id("Select Id from Stores Where StoreName like '%Main store%'");

                txtQtystk.Text = General.Retrieve_Double("Select Sum(BalQty) from StoreAddSub Where ItemId = " + cmbPartNo.SelectedValue + " and Id in (Select Id from StoreAdd Where StoreId=" + MainStoreId + ")").ToString("0.00");  //Convert.ToString(Table.Rows[0]["QtyInsStock"]);
                txtItemName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId  = " + cmbPartNo.SelectedValue);


                //int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                //if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId=" + cmbPartNo.SelectedValue) == CatgoryIdForRM)
                //{
                //    if (General.Retrieve_Id("Select RawMaterialId from Item Where ItemId=" + Variabl.gForPartId) > 0)
                //    {
                //        txtLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId =" + Variabl.gForPartId).ToString();
                //        txtWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId =" + Variabl.gForPartId).ToString();
                //        txtThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId =" + Variabl.gForPartId).ToString();
                //    }
                //    else
                //    {
                //        txtLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();
                //        txtWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();
                //        txtThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();
                //    } 

                //    lblMeasureUnit.Text = "Measuring Unit:" + General.Retrieve_Name("Select DrawingUnit from Item Where ItemId =" + cmbPartNo.SelectedValue);
                //    change_Part_Enovolope_lables();
                //}

                if (Convert.ToInt32(cmbForPart.SelectedValue) > 0)
                {
                    //txtItemName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId  = " + cmbForPart.SelectedValue);
                    if (General.Retrieve_Id("Select RawMaterialId from Item Where ItemId=" + cmbForPart.SelectedValue) > 0)
                    {
                        int CheckVAlue = General.Retrieve_Id("Select CheckValue from Item Where ItemId = '" + cmbForPart.SelectedValue + "'");
                        int CategoryCodeRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                        if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId=" + cmbPartNo.SelectedValue) == CategoryCodeRM)
                        {
                            if (CheckVAlue == 1)
                            {
                                lblL.Visible = true;
                                lblLT.Visible = true;
                                lblST.Visible = true;
                                txtLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId =" + cmbForPart.SelectedValue).ToString();
                                txtWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId =" + cmbForPart.SelectedValue).ToString();
                                txtThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId =" + cmbForPart.SelectedValue).ToString();
                            }


                            else
                            {
                                lblL.Visible = false;
                                lblLT.Visible = false;
                                lblST.Visible = false;
                                txtLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId =" + cmbForPart.SelectedValue).ToString();
                                txtWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId =" + cmbForPart.SelectedValue).ToString();
                                txtThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId =" + cmbForPart.SelectedValue).ToString();
                            }
                        }
                    }

                    else
                    {
                        txtLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();
                        txtWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();
                        txtThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();

                        int CheckVAlue = General.Retrieve_Id("Select CheckValue from Item Where ItemId = '" + cmbPartNo.SelectedValue + "'");
                        if (CheckVAlue == 1)
                        {

                            lblL.Visible = true;
                            lblLT.Visible = true;
                            lblST.Visible = true;
                        }
                        else
                        {
                            lblL.Visible = false;
                            lblLT.Visible = false;
                            lblST.Visible = false;

                        }


                    }


                }

                lblMeasureUnit.Text = "Measuring Unit:" + General.Retrieve_Name("Select DrawingUnit from Item Where ItemId =" + cmbPartNo.SelectedValue);
                change_Part_Enovolope_lables();
            }

        }

        private void change_Part_Enovolope_lables()
        {
            int PartFormId = General.Retrieve_Id("Select PartFormId from Item Where ItemId=" + cmbForPart.SelectedValue);
            lblPartForm.Text = "Part Form: " + General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId);
            if (General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId) == "Cuboid")
            {
                lblLength.Text = "Length";
                lblWidth.Text = "Width";
                lblThickness.Text = "Thickness";
                lblThickness.Visible = true;
                txtThickness.Visible = true;
            }
            else if (General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId) == "Cylinder")
            {
                lblLength.Text = "Length";
                lblWidth.Text = "OD";
                lblThickness.Visible = false;
                txtThickness.Visible = false;

            }
            else if (General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId) == "Tube")
            {
                lblLength.Text = "Length";
                lblWidth.Text = "OD";
                lblThickness.Text = "ID";
                lblThickness.Visible = true;
                txtThickness.Visible = true;
            }
        }

        private void chkTools_CheckedChanged(object sender, EventArgs e)
        {
            if(chkTools.Checked==true)
            {
                label1.Visible = true;
                cmbCategory.Visible = true;
                General.Load_Combo(cmbCategory, "Select Type_SNo,Type from Settings_tools_type Order By Type_SNo");
            }
            else
            {
                label1.Visible = false;
                cmbCategory.Visible = false;
            }
        }

        private void cmbCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbCategory.SelectedValue) > 0)
            {
                if(Convert.ToInt32(cmbForPart.SelectedValue)>0)
                {
                    if (Convert.ToInt32(cmbCategory.SelectedValue) == 1)
                    {

                        if (General.Retrieve_Id("select RefRawMaterialSpecId from item  where itemid = (select RawMaterialId from item  where itemid = " + cmbForPart.SelectedValue + ") ") <= 0)
                        {

                            MessageBox.Show(Form.ActiveForm, "  Add RawMaterial to the COMPONENT ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            cmbForPart.Text = "";
                            return;
                        }
                        else
                        {
                            int rawmaterial = General.Retrieve_Id("Select RawMaterialId from Item Where ItemId=" + cmbForPart.SelectedValue);
                            General.Load_Combo(cmbPartNo, "select I.ItemId,(concat(R.MaterialName,R.Description,R.Specification)) as description from item I,rawmaterialspec R  where R.Id = I.RefRawMaterialSpecId and I.Active = 0 and  I.ItemId = " + rawmaterial + "");

                        }

                        ////General.Load_Combo(cmbPartNo, "select I.ItemId,I.ItemCode  from item I,Rawmaterialspec RS where Active = 0 and RS.ID = I.RefRawMaterialSpecId and  I.ItemId = '" + rawmaterial + "'");
                        //General.Load_Combo(cmbPartNo, "select I.ItemId,concat(R.MaterialName,R.Description,R.Specification) from item I,rawmaterialspec R  where R.Id = I.RefRawMaterialSpecId and I.Active = 0 and  I.ItemId = "+ rawmaterial + "");


                    }
                    else
                    {
                        General.Load_Combo(cmbPartNo, "Select ItemId,ItemCode from Item Where Active = 0 and CategoryCode =" + cmbCategory.SelectedValue);
                    }

                }


                //Jagannath Following query fetches FT Code if CategoryCode is not equal to  2
                //LPAD for formatting to 6 Digits
                //COMCAT is from Concatinating string
                //General.Load_Combo(cmbPartNo, "Select ItemId,IF(CategoryCode=2,ItemCode,CONCAT('FT-I-',LPAD(FTCode,6,0))) ItemCode from Item Where CategoryCode =" + cmbCategory.SelectedValue);
                //else
                //{
                //    General.Load_Combo(cmbPartNo, "Select ItemId,ItemCode from Item Where CategoryCode =" + cmbCategory.SelectedValue);
                //}
                //General.Load_Combo(cmbPartNo, "Select ItemId,ItemCode from Item Where CategoryCode =" + cmbCategory.SelectedValue);
                if (Convert.ToInt32(cmbCategory.SelectedValue) != 2)
                {
                    General.Load_Combo(cmbFTCodeWithToolTip, "Select ItemId,FTCode from Item Where CategoryCode =" + cmbCategory.SelectedValue);
                }
                else
                {
                    cmbFTCodeWithToolTip.Text = "";
                }
            }
        }

        private void cmbPartNo_TextUpdate(object sender, EventArgs e)
        {
            //General.Load_Combo(cmbPartNo, "Select ItemId,IF(CategoryCode=2,ItemCode,CONCAT('FT-I-',LPAD(FTCode,6,0))) As ItemCode from Item Where CategoryCode =" + cmbCategory.SelectedValue + " and ItemCode like '%" + cmbPartNo.Text + "%'");
            
        }

        private void cmbPartNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void cmbPartNo_TextChanged(object sender, EventArgs e)
        {
            //if (cmbPartNo.Text != "")
            //{
            //    DataTable Tbl = new DataTable();
            //    Tbl = General.Get_DBRec_Details("Select ItemId,IF(CategoryCode=2,ItemCode,CONCAT('FT-I-',LPAD(FTCode,6,0))) As ItemCode from Item Where CategoryCode =" + cmbCategory.SelectedValue + " and ItemCode like '%" + cmbPartNo.Text + "%'");
            //    cmbPartNo.DataSource = Tbl;
            //}
        }

        

        private void cmbFTCodeWithToolTip_DropdownItemSelected(object sender, MyComboBox.DropdownItemSelectedEventArgs e)
        {
            if (Convert.ToInt32(cmbFTCodeWithToolTip.SelectedValue) > 0)
            {
                string ToolTipText = General.Retrieve_Name("Select CONCAT(ItemCode,'/',ItemName) from Item Where ItemId=" + cmbFTCodeWithToolTip.SelectedValue.ToString());

                if (e.SelectedItem < 0 || e.Scrolled)
                    toolTip1.Hide(cmbFTCodeWithToolTip);
                else
                    toolTip1.Show(ToolTipText, cmbFTCodeWithToolTip, e.Bounds.Location);
            }
    
        }

        private void cmbFTCodeWithToolTip_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbFTCodeWithToolTip.SelectedValue) > 0)
            {
                cmbPartNo.SelectedValue = cmbFTCodeWithToolTip.SelectedValue;
                cmbPartNo_SelectionChangeCommitted(sender, e);
                txtItemName.Text = txtItemName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId  = " + cmbFTCodeWithToolTip.SelectedValue);
            }
        }

        private void cmbForPart_SelectionChangeCommitted(object sender, EventArgs e)
        {

            //if (General.Retrieve_Id("select RefRawMaterialSpecId from item  where itemid = (select RawMaterialId from item  where itemid = " + cmbForPart.SelectedValue + ") ") <= 0)
            //{

            //    MessageBox.Show(Form.ActiveForm, "  Add RawMaterial to the COMPONENT ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    cmbForPart.Text = "";
            //    return;
            //}
            if(Convert.ToInt32(cmbForPart.SelectedValue) > 0)
            {
                txtPartNo.Text = General.Retrieve_Name("select ItemCode from Item where ItemId = " + cmbForPart.SelectedValue + "");
            }

        }

        private void cmbPartNo_SelectionChangeCommitted_1(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbPartNo.SelectedValue) > 0)
            {
                if (General.Retrieve_Id("select RefRawMaterialSpecId from item  where itemid = (select RawMaterialId from item  where itemid = " + cmbForPart.SelectedValue + ") ") > 0)
                {

                    cmbFTCodeWithToolTip.SelectedValue = cmbPartNo.SelectedValue;
                    int MainStoreId = 0;
                    MainStoreId = General.Retrieve_Id("Select Id from Stores Where StoreName like '%Main store%'");

                    txtQtystk.Text = General.Retrieve_Double("Select Sum(BalQty) from StoreAddSub Where ItemId = " + cmbPartNo.SelectedValue + " and Id in (Select Id from StoreAdd Where StoreId=" + MainStoreId + ")").ToString("0.00");  //Convert.ToString(Table.Rows[0]["QtyInsStock"]);
                    txtItemName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId  = " + cmbPartNo.SelectedValue);


                    //int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                    //if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId=" + cmbPartNo.SelectedValue) == CatgoryIdForRM)
                    //{
                    //    if (General.Retrieve_Id("Select RawMaterialId from Item Where ItemId=" + Variabl.gForPartId) > 0)
                    //    {
                    //        txtLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId =" + Variabl.gForPartId).ToString();
                    //        txtWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId =" + Variabl.gForPartId).ToString();
                    //        txtThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId =" + Variabl.gForPartId).ToString();
                    //    }
                    //    else
                    //    {
                    //        txtLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();
                    //        txtWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();
                    //        txtThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();
                    //    } 

                    //    lblMeasureUnit.Text = "Measuring Unit:" + General.Retrieve_Name("Select DrawingUnit from Item Where ItemId =" + cmbPartNo.SelectedValue);
                    //    change_Part_Enovolope_lables();
                    //}

                    if (Convert.ToInt32(cmbForPart.SelectedValue) > 0)
                    {
                        //txtItemName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId  = " + cmbForPart.SelectedValue);
                        if (General.Retrieve_Id("Select RawMaterialId from Item Where ItemId=" + cmbForPart.SelectedValue) > 0)
                        {
                            int CheckVAlue = General.Retrieve_Id("Select CheckValue from Item Where ItemId = '" + cmbPartNo.SelectedValue + "'");
                            int CategoryCodeRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                            if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId=" + cmbPartNo.SelectedValue) == CategoryCodeRM)
                            {
                                if (CheckVAlue == 1)
                                {
                                    lblL.Visible = true;
                                    lblLT.Visible = true;
                                    lblST.Visible = true;
                                    txtLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();
                                    txtWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();
                                    txtThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();
                                }


                                else
                                {
                                    lblL.Visible = false;
                                    lblLT.Visible = false;
                                    lblST.Visible = false;
                                    txtLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();
                                    txtWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();
                                    txtThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();
                                }
                            }
                        }

                        else
                        {
                            txtLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();
                            txtWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();
                            txtThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();

                            int CheckVAlue = General.Retrieve_Id("Select CheckValue from Item Where ItemId = '" + cmbPartNo.SelectedValue + "'");
                            if (CheckVAlue == 1)
                            {

                                lblL.Visible = true;
                                lblLT.Visible = true;
                                lblST.Visible = true;
                            }
                            else
                            {
                                lblL.Visible = false;
                                lblLT.Visible = false;
                                lblST.Visible = false;

                            }


                        }


                    }

                    lblMeasureUnit.Text = "Measuring Unit:" + General.Retrieve_Name("Select DrawingUnit from Item Where ItemId =" + cmbPartNo.SelectedValue);
                    change_Part_Enovolope_lables();

                  }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "  Add RawMaterial to the COMPONENT ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);


                }
            }

        }
    }
  }



