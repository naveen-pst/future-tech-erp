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
    public partial class frmAdvanceLicenseGridDetails : Form
    {

        clsAdvanceLicenseGridDetails objpurchIndentGridDetails = new clsAdvanceLicenseGridDetails();
        clsVAdvanceLicenseGridDetails objVpurchaseIndentGridDetails = new clsVAdvanceLicenseGridDetails();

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

        //new req

        public int RawMaterialId { get; set; }

        public double RMQuantity { get; set; }

        public double NestingQuantity { get; set; }

        public double ComponentQty { get; set; }

        public double ReqGrossRMWt { get; set; }

        public double NtWtAfterTuringProcess { get; set; }

        public double NtWtinKGSAterMillingProcess { get; set; }

        public double NtWtinKGSAterDeburringProcess { get; set; }

        public double NtWtinKGSAterPolishingProcess { get; set; }

        public double NtWtinKGSAterSurfaceTmntProcess { get; set; }

        public double NtWtinKGSAterFinalInspectionProcess { get; set; }

        public double WastageInkgs { get; set; }

        public double NtWtinKGSOfEndProduct { get; set; }

        public double TotalGrossRMWtReq { get; set; }

        public double TotalNtWtinKgsofEndProduct { get; set; }

        public double TotalWastageInkgs { get; set; }

        public double PerOfScarp { get; set; }

        public double RmPiecePrice { get; set; }

        public double SellingPiecePrice { get; set; }

        public double PurchaseHsn { get; set; }

        public double SaleHsn { get; set; }

        public int AdvanceLiscId { get; set; }

        public double TotalExportVal { get; set; }



        public frmAdvanceLicenseGridDetails()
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
                ///*cmbPartNo.SelectedIndex = -*/1;

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        private void LoadDefaults()
        {
            //objpurchIndentGridDetails.LoadComboDefaults(cmbPartNo);
            //General.Load_Combo(cmbCategory, "Select CategoryCode,CategoryName from Category Order by CategoryName");
            //added the ForPartNo to Grid on 22/06/2021
            //General.Load_Combo(cmbForPart, "Select I.ItemId,I.ItemCode from Item I,ProjectItemDetails P Where P.ProjectId=" + Variabl.gIndentNo +
            //    " and P.PartId=I.ItemId Order by ItemCode");

            if(Variabl.gAdvancelisc_JobWork_or_Manufacturing == 1)
            {
                General.Load_Combo(cmbCompRefNo, "select I.Itemid,I.Comprefno from item I,labposub LBS where LBS.ItemID = I.ItemId and LBS.Poid =" + Variabl.gAdvancelisc_PO_ID + " ");
            }
            else
            {
                General.Load_Combo(cmbCompRefNo, "select I.Itemid,I.Comprefno from item I,mfgposub MFG where MFG.ItemID = I.ItemId and MFG.Poid =" + Variabl.gAdvancelisc_PO_ID + " ");
            }
            

            
            

            if (Variabl.gGridAddOrUpdate == true)
            {
                
                btnAdd.Text = "&Add";

                txSlNo.Text = (Variabl.gPGridSlNo + 1).ToString();
                txtIndentId.Text = Variabl.gAdvanceLiscId.ToString();
                //txtQtyProcd.ReadOnly = true;
            }
            else
            {

                //objpurchIndentGridDetails.LoadComboDefaults(cmbPartNo);
                int MainStoreId = 0;
                DataTable Table = General.Get_DBRec_Details("Select * from advance_license_sub where ID = " + Variabl.gAdvanceLiscId + " and  SlNo = " + Variabl.gPGridSlNo + " and CompId=" + Variabl.gItemId + " ");
                btnAdd.Text = "&Update";

                //added the ForPartNo to Grid on 22/06/2021
                General.Load_Combo(cmbCompRefNo, "Select I.ItemId,I.CompRefNo from Item I,advance_license_sub ADL where I.ItemId = ADL.CompId  ");
                cmbCompRefNo.SelectedValue = Variabl.gItemId;
                cmbCompRefNo_SelectionChangeCommitted(null, null);

                txtIndentId.Text = Variabl.gAdvanceLiscId.ToString();
                txSlNo.Text = Variabl.gPGridSlNo.ToString();


                txtRMQty.Text = Convert.ToString(Table.Rows[0]["ImportQty"].ToString()); 
                txtNestingQty.Text = Convert.ToString(Table.Rows[0]["NestingQuantity"].ToString());
                txtComponentQty.Text = Convert.ToString(Table.Rows[0]["ComponentQty"].ToString()); 
                txtReqGrossImpRMWieght.Text = Convert.ToString(Table.Rows[0]["RMImportWtPerUnit"].ToString()); 
                txtNtWtAterTuringProces.Text = Convert.ToString(Table.Rows[0]["NtWtAfterTurningProcess"].ToString()); 
                txtNtWtInKGSMillingProcess.Text = Convert.ToString(Table.Rows[0]["NtWtInkgsAfterMillingProcess"].ToString()); 
                txtNtWtInKGSDeburrinPorces.Text = Convert.ToString(Table.Rows[0]["NtWtInkgsAfterDeburringProcess"].ToString()); 
                txtNtWtInKGSPolishingProcess.Text = Convert.ToString(Table.Rows[0]["NtWtInkgsAfterPolishingProcess"].ToString());
                txtNtWtinKGSSurfaceTrearProcess.Text = Convert.ToString(Table.Rows[0]["NtWtInkgsAfterSurfaceTmntProcess"].ToString()); 
                txtNtWtinKGSFinalInspectionPro.Text = Convert.ToString(Table.Rows[0]["NtWtInkgsAfterFinalInspectionProcess"].ToString()); 
                txtPerofScrap.Text = Convert.ToString(Table.Rows[0]["PerOfScrap"].ToString()); 
                txtWastage.Text = Convert.ToString(Table.Rows[0]["WastageInkgs"].ToString()); 
                txtNtWtInKGSofEndProduct.Text = Convert.ToString(Table.Rows[0]["NtWtinkgsoftheEndProduct"].ToString()); 
                txtRMWtRequired.Text = Convert.ToString(Table.Rows[0]["TotalGrossRmWtReq"].ToString()); 
                txtTotNtWtOfEndProduct.Text = Convert.ToString(Table.Rows[0]["TotalNtWtoftheEndProduct"].ToString());
                txtTotalWastage.Text = Convert.ToString(Table.Rows[0]["TotalWastage"].ToString()); 
                txtRMPiecePrice.Text = Convert.ToString(Table.Rows[0]["RMPiecePrice"].ToString());
                txtSellingPiecePrice.Text= Convert.ToString(Table.Rows[0]["SellingPiecePrice"].ToString());
                txtTotalExportVal.Text = Convert.ToString(Table.Rows[0]["TotalExportVal"].ToString());
                txtPurchaseHsn.Text ="" ;
                txtSaleHsn.Text = "";
                //cmbCategory.SelectedValue = General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + Variabl.gItemId + " ");
                //cmbCategory_SelectionChangeCommitted(null, null);
                //General.Load_Combo(cmbPartNo, "Select itemId,ItemCode from Item Where ItemId = " + Variabl.gItemId + "  ");
                //cmbPartNo.SelectedValue = Variabl.gItemId;
                //cmbPartNo_SelectionChangeCommitted_1(null, null);
                //cmbPartNo.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gItemId + " ");

                //cmbFTCodeWithToolTip.SelectedValue = Variabl.gItemId;
                //txtQtyReqd.Text = Convert.ToString(Table.Rows[0]["QtyRequired"].ToString());
                //txtQtystk.Text = Convert.ToString(Table.Rows[0]["QtyInStock"].ToString());
                //txtQtyProcd.Text = Convert.ToString(Table.Rows[0]["QtyToBeProcured"].ToString());
                //txtRemarks.Text = Table.Rows[0]["Remarks"].ToString();
                //txtQtyProcd.ReadOnly = false;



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


                    if (!string.IsNullOrEmpty(cmbCompRefNo.Text))
                    {
                        SLNO = Convert.ToInt32(txSlNo.Text);
                        AdvanceLiscId = Convert.ToInt32(txtIndentId.Text.Trim());
                        ItemId = Convert.ToInt32(cmbCompRefNo.SelectedValue);
                        RawMaterialId = General.Retrieve_Id("select RawMaterialId from Item where ItemId = " + cmbCompRefNo.SelectedValue + "");
                        RMQuantity = General.Val(txtRMQty.Text);
                        NestingQuantity = General.Val(txtNestingQty.Text);
                        ComponentQty = General.Val(txtComponentQty.Text);
                        ReqGrossRMWt = General.Val(txtReqGrossImpRMWieght.Text);
                        NtWtAfterTuringProcess = General.Val(txtNtWtAterTuringProces.Text);
                        NtWtinKGSAterMillingProcess = General.Val(txtNtWtInKGSMillingProcess.Text);
                        NtWtinKGSAterDeburringProcess = General.Val(txtNtWtInKGSDeburrinPorces.Text);
                        NtWtinKGSAterPolishingProcess = General.Val(txtNtWtInKGSPolishingProcess.Text);
                        NtWtinKGSAterSurfaceTmntProcess = General.Val(txtNtWtinKGSSurfaceTrearProcess.Text);
                        NtWtinKGSAterFinalInspectionProcess = General.Val(txtNtWtinKGSFinalInspectionPro.Text);
                        WastageInkgs = General.Val(txtWastage.Text);
                        NtWtinKGSOfEndProduct =General.Val(txtNtWtInKGSofEndProduct.Text);
                        TotalGrossRMWtReq =General.Val(txtRMWtRequired.Text);
                        TotalNtWtinKgsofEndProduct = General.Val(txtTotNtWtOfEndProduct.Text);
                        TotalWastageInkgs = General.Val(txtTotalWastage.Text);
                        PerOfScarp = General.Val(txtPerofScrap.Text);
                        RmPiecePrice = General.Val(txtRMPiecePrice.Text);
                        SellingPiecePrice = General.Val(txtSellingPiecePrice.Text);
                        PurchaseHsn = General.Val(txtPurchaseHsn.Text);
                        SaleHsn = General.Val(txtSaleHsn.Text);
                        TotalExportVal = General.Val(txtTotalExportVal.Text);

                    }

                    //    //ItemId = General.Retrieve_Id("Select ItemId from Item where ItemCode ='" + cmbPartNo.Text + "'");
                    //    ItemId = Convert.ToInt32(cmbPartNo.SelectedValue);

                    //    //ItemName = (General.Retrieve_Name("Select ItemName from Item where ItemCode ='" + cmbPartNo.Text + "'").ToString());
                    //    QtyRequired = General.Val(txtQtyReqd.Text);
                    //    QtyInsStock = General.Val(txtQtystk.Text);
                    //    QtyToBeProcured = General.Val(txtQtyProcd.Text);
                    //    Length = General.Val(txtLength.Text);
                    //    Width = General.Val(txtWidth.Text);
                    //    Thickness = General.Val(txtThickness.Text);
                    //    Remarks = txtRemarks.Text;
                    //    ToolType = cmbCategory.Text.ToString();
                    //    //added the ForPartNo to Grid on 22/06/2021
                    //    ForPartNoId = Convert.ToInt32(cmbCompRefNo.SelectedValue);
                    //}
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
            return true;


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
            //if (!string.IsNullOrEmpty(cmbPartNo.Text) && cmbPartNo.SelectedIndex > -1 && cmbPartNo.Text != "System.Data.DataRowView")
            //{

            //    DataTable Table = General.Get_DBRec_Details("Select * from Item where ItemCode ='" + cmbPartNo.Text + "'");

            //    //CmbItemName.Text = Table.Rows[0]["ItemName"].ToString();
            //    //txtQtyReqd.Text = Table.Rows[0]["QtyRequired"].ToString();

            //}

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

        }

        private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            
                //cmbFTCodeWithToolTip.SelectedValue = cmbPartNo.SelectedValue;
                //int MainStoreId = 0;
                //MainStoreId = General.Retrieve_Id("Select Id from Stores Where StoreName like '%Main store%'");

                //txtQtystk.Text = General.Retrieve_Double("Select Sum(BalQty) from StoreAddSub Where ItemId = " + cmbPartNo.SelectedValue + " and Id in (Select Id from StoreAdd Where StoreId=" + MainStoreId + ")").ToString("0.00");  //Convert.ToString(Table.Rows[0]["QtyInsStock"]);
                //txtItemName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId  = " + cmbPartNo.SelectedValue);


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

                if (Convert.ToInt32(cmbCompRefNo.SelectedValue) > 0)
                {
                    //txtItemName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId  = " + cmbForPart.SelectedValue);
                    if (General.Retrieve_Id("Select RawMaterialId from Item Where ItemId=" + cmbCompRefNo.SelectedValue) > 0)
                    {
                        int CheckVAlue = General.Retrieve_Id("Select CheckValue from Item Where ItemId = '" + cmbCompRefNo.SelectedValue + "'");
                        int CategoryCodeRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                        //if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId=" + cmbPartNo.SelectedValue) == CategoryCodeRM)
                        {
                            if (CheckVAlue == 1)
                            {
                                //lblL.Visible = true;
                                //lblLT.Visible = true;
                                //lblST.Visible = true;
                                //txtLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId =" + cmbCompRefNo.SelectedValue).ToString();
                                //txtWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId =" + cmbCompRefNo.SelectedValue).ToString();
                                //txtThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId =" + cmbCompRefNo.SelectedValue).ToString();
                            }


                            else
                            {
                                //lblL.Visible = false;
                                //lblLT.Visible = false;
                                //lblST.Visible = false;
                                //txtLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId =" + cmbCompRefNo.SelectedValue).ToString();
                                //txtWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId =" + cmbCompRefNo.SelectedValue).ToString();
                                //txtThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId =" + cmbCompRefNo.SelectedValue).ToString();
                            }
                        }
                    }

                    else
                    {
                        //txtLength.Text = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();
                        //txtWidth.Text = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();
                        //txtThickness.Text = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId =" + cmbPartNo.SelectedValue).ToString();

                        //int CheckVAlue = General.Retrieve_Id("Select CheckValue from Item Where ItemId = '" + cmbPartNo.SelectedValue + "'");
                        //if (CheckVAlue == 1)
                        //{

                        //    lblL.Visible = true;
                        //    lblLT.Visible = true;
                        //    lblST.Visible = true;
                        //}
                        //else
                        //{
                        //    lblL.Visible = false;
                        //    lblLT.Visible = false;
                        //    lblST.Visible = false;

                        //}


                    }


                }

                //lblMeasureUnit.Text = "Measuring Unit:" + General.Retrieve_Name("Select DrawingUnit from Item Where ItemId =" + cmbPartNo.SelectedValue);
                change_Part_Enovolope_lables();
            

        }

        private void change_Part_Enovolope_lables()
        {
            //int PartFormId = General.Retrieve_Id("Select PartFormId from Item Where ItemId=" + cmbCompRefNo.SelectedValue);
            //lblPartForm.Text = "Part Form: " + General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId);
            //if (General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId) == "Cuboid")
            //{
            //    lblLength.Text = "Length";
            //    lblWidth.Text = "Width";
            //    lblThickness.Text = "Thickness";
            //    lblThickness.Visible = true;
            //    txtThickness.Visible = true;
            //}
            //else if (General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId) == "Cylinder")
            //{
            //    lblLength.Text = "Length";
            //    lblWidth.Text = "OD";
            //    lblThickness.Visible = false;
            //    txtThickness.Visible = false;

            //}
            //else if (General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId) == "Tube")
            //{
            //    lblLength.Text = "Length";
            //    lblWidth.Text = "OD";
            //    lblThickness.Text = "ID";
            //    lblThickness.Visible = true;
            //    txtThickness.Visible = true;
            //}
        }

        private void chkTools_CheckedChanged(object sender, EventArgs e)
        {
          
        }

        private void cmbCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            
            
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
            
            
    
        }

        private void cmbFTCodeWithToolTip_SelectionChangeCommitted(object sender, EventArgs e)
        {

        }

        private void cmbForPart_SelectionChangeCommitted(object sender, EventArgs e)
        {
        }

        private void cmbPartNo_SelectionChangeCommitted_1(object sender, EventArgs e)
        {

        }


        private void txtRMQty_TextChanged(object sender, EventArgs e)
        {
            //txtNestingQty.Text = Convert.ToString(General.Retrieve_Double("select RMNesting from item where Itemid ="));
            txtNestingQty.Text = Convert.ToString(General.Retrieve_Double("select RMNesting from item  where Itemid = (select RawMaterialId from item  where Itemid = " + cmbCompRefNo.SelectedValue + ")"));
            if (txtNestingQty.Text != "")
            {
                txtComponentQty.Text = (General.Val(txtRMQty.Text) * General.Val(txtNestingQty.Text)).ToString();
                //txtQtyProcd.Text = "0";
            }
        }

        private void txtWastage_TextChanged(object sender, EventArgs e)
        {
            if (txtReqGrossImpRMWieght.Text != "" && txtWastage.Text !="")
            {
                txtNtWtInKGSofEndProduct.Text = (General.Val(txtReqGrossImpRMWieght.Text) - General.Val(txtWastage.Text)).ToString();
            }
        }

        private void txtReqGrossImpRMWieght_TextChanged(object sender, EventArgs e)
        {
            if(txtReqGrossImpRMWieght.Text != "")
            {
                txtRMWtRequired.Text = (General.Val(txtReqGrossImpRMWieght.Text) * General.Val(txtComponentQty.Text)).ToString();
            }
        }

        private void txtNtWtInKGSofEndProduct_TextChanged(object sender, EventArgs e)
        {
            if (txtNtWtInKGSofEndProduct.Text != "")
            {
                txtTotNtWtOfEndProduct.Text = (General.Val(txtNtWtInKGSofEndProduct.Text) * General.Val(txtComponentQty.Text)).ToString();
            }
            if (txtRMWtRequired.Text != "" && txtTotNtWtOfEndProduct.Text != "")
            {
                txtTotalWastage.Text = (General.Val(txtRMWtRequired.Text) - General.Val(txtTotNtWtOfEndProduct.Text)).ToString();
            }
        }

        private void txtTotNtWtOfEndProduct_TextChanged(object sender, EventArgs e)
        {
            if(txtRMWtRequired.Text!="" && txtTotNtWtOfEndProduct.Text != "")
            {
                txtTotalWastage.Text = (General.Val(txtRMWtRequired.Text) - General.Val(txtTotNtWtOfEndProduct.Text)).ToString();
            }
        }

        private void txtTotalWastage_TextChanged(object sender, EventArgs e)
        {
            //if(txtTotalWastage.Text !="" && txtRMWtRequired.Text != "")
            //{
            //    txtPerofScrap.Text = (General.Val(txtTotalWastage.Text) / General.Val(txtRMWtRequired.Text)).ToString() + "%";
            //}
        }

        private void txtSellingPiecePrice_TextChanged(object sender, EventArgs e)
        {
            if(txtSellingPiecePrice.Text != "")
            {
                txtTotalExportVal.Text = (General.Val(txtSellingPiecePrice.Text) * General.Val(txtRMQty.Text)).ToString();
            } 
        }

        private void txtPerofScrap_TextChanged(object sender, EventArgs e)
        {
            txtWastage.Text = ((General.Val(txtReqGrossImpRMWieght.Text) * General.Val(txtPerofScrap.Text)) / 100).ToString();
        }

        private void cmbCompRefNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbCompRefNo.SelectedValue) > 0)
            {
                txtPartNo.Text = General.Retrieve_Name("select ItemCode from Item where ItemId = " + cmbCompRefNo.SelectedValue + "");
            }
            txtPartName.Text = General.Retrieve_Name("select ItemName from Item where ItemId = " + cmbCompRefNo.SelectedValue + "");
            txtRM_Description.Text = General.Retrieve_Name("select ItemCode from Item where ItemId =(select RawMaterialId from Item where ItemId = " + cmbCompRefNo.SelectedValue + ")");
            //txtRm_Desc_AdvLisc.Text = General.Retrieve_Name("select Rm_Desc_For_AdvLisc from Item where ItemId = " + cmbCompRefNo.SelectedValue + "");
            txtRm_Desc_AdvLisc.Text = General.Retrieve_Name("select Description from rm_descn_for_adv_lic where id = (select Rm_Desc_For_AdvLisc from Item where Itemid =(select RawMaterialId from Item where ItemId = " + cmbCompRefNo.SelectedValue + "))");


            string CompRefNo = "";
            int AdvLicenseId = 0;
            int AdvLicenseSlNo = 0;
            if (General.Chk_Rec_Exist("select * from advance_license_sub where CompId= " + cmbCompRefNo.SelectedValue + "") == true)
            {
                CompRefNo = General.Retrieve_Name("select CompRefNo from Item where ItemId = " + cmbCompRefNo.SelectedValue + "");

                AdvLicenseId = General.Retrieve_Id("select Id from advance_license_sub where CompId= " + cmbCompRefNo.SelectedValue + " order by Id desc ");
                AdvLicenseSlNo = General.Retrieve_Id("select SlNo from advance_license_sub where CompId= " + cmbCompRefNo.SelectedValue + " order by SlNo desc ");
                DataTable Table = General.Get_DBRec_Details("Select * from advance_license_sub where ID = " + AdvLicenseId + " and  SlNo = " + AdvLicenseSlNo + " and CompId=" + cmbCompRefNo.SelectedValue + " ");
                btnAdd.Text = "&Update";

                //added the ForPartNo to Grid on 22/06/2021
                //General.Load_Combo(cmbCompRefNo, "Select I.ItemId,I.CompRefNo from Item I,advance_license_sub ADL where I.ItemId = ADL.CompId  ");
                //cmbCompRefNo.SelectedValue = Variabl.gItemId;
                //cmbCompRefNo_SelectionChangeCommitted(null, null);

                txtIndentId.Text = Variabl.gAdvanceLiscId.ToString();
                txSlNo.Text = Variabl.gPGridSlNo.ToString();
                if (Convert.ToInt32(cmbCompRefNo.SelectedValue) > 0)
                {
                    txtPartNo.Text = General.Retrieve_Name("select ItemCode from Item where ItemId = " + cmbCompRefNo.SelectedValue + "");
                }
                txtPartName.Text = General.Retrieve_Name("select ItemName from Item where ItemId = " + cmbCompRefNo.SelectedValue + "");
                txtRM_Description.Text = General.Retrieve_Name("select ItemCode from Item where ItemId =(select RawMaterialId from Item where ItemId = " + cmbCompRefNo.SelectedValue + ")");
                //txtRm_Desc_AdvLisc.Text = General.Retrieve_Name("select Rm_Desc_For_AdvLisc from Item where ItemId = " + cmbCompRefNo.SelectedValue + "");
                txtRm_Desc_AdvLisc.Text = General.Retrieve_Name("select Description from rm_descn_for_adv_lic where id = (select Rm_Desc_For_AdvLisc from Item where Itemid =(select RawMaterialId from Item where ItemId = " + cmbCompRefNo.SelectedValue + "))");

                txtRMQty.Text = Convert.ToString(Table.Rows[0]["ImportQty"].ToString());
                txtNestingQty.Text = Convert.ToString(Table.Rows[0]["NestingQuantity"].ToString());
                txtComponentQty.Text = Convert.ToString(Table.Rows[0]["ComponentQty"].ToString());
                txtReqGrossImpRMWieght.Text = Convert.ToString(Table.Rows[0]["RMImportWtPerUnit"].ToString());
                txtNtWtAterTuringProces.Text = Convert.ToString(Table.Rows[0]["NtWtAfterTurningProcess"].ToString());
                txtNtWtInKGSMillingProcess.Text = Convert.ToString(Table.Rows[0]["NtWtInkgsAfterMillingProcess"].ToString());
                txtNtWtInKGSDeburrinPorces.Text = Convert.ToString(Table.Rows[0]["NtWtInkgsAfterDeburringProcess"].ToString());
                txtNtWtInKGSPolishingProcess.Text = Convert.ToString(Table.Rows[0]["NtWtInkgsAfterPolishingProcess"].ToString());
                txtNtWtinKGSSurfaceTrearProcess.Text = Convert.ToString(Table.Rows[0]["NtWtInkgsAfterSurfaceTmntProcess"].ToString());
                txtNtWtinKGSFinalInspectionPro.Text = Convert.ToString(Table.Rows[0]["NtWtInkgsAfterFinalInspectionProcess"].ToString());
                txtPerofScrap.Text = Convert.ToString(Table.Rows[0]["PerOfScrap"].ToString());
                txtWastage.Text = Convert.ToString(Table.Rows[0]["WastageInkgs"].ToString());
                txtNtWtInKGSofEndProduct.Text = Convert.ToString(Table.Rows[0]["NtWtinkgsoftheEndProduct"].ToString());
                txtRMWtRequired.Text = Convert.ToString(Table.Rows[0]["TotalGrossRmWtReq"].ToString());
                txtTotNtWtOfEndProduct.Text = Convert.ToString(Table.Rows[0]["TotalNtWtoftheEndProduct"].ToString());
                txtTotalWastage.Text = Convert.ToString(Table.Rows[0]["TotalWastage"].ToString());
                txtRMPiecePrice.Text = Convert.ToString(Table.Rows[0]["RMPiecePrice"].ToString());
                txtSellingPiecePrice.Text = Convert.ToString(Table.Rows[0]["SellingPiecePrice"].ToString());
                txtTotalExportVal.Text = Convert.ToString(Table.Rows[0]["TotalExportVal"].ToString());
                txtPurchaseHsn.Text = "";
                txtSaleHsn.Text = "";


            }

        }
    }
  }



