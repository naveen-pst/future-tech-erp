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
    public partial class frmIssueOfMaterialsOPGridDetails : Form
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
        public string RouteCard { get; set; }
        public string ToolType { get; set; }

        //added the ForPartNo to Grid on 22/06/2021
        public int ForPartNoId { get; set; }

        
        
        public frmIssueOfMaterialsOPGridDetails()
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
                //cmbPartNo.SelectedIndex = -1;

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
            General.Load_Combo(cmbRouteCard, " select RCPId,RouteCardNo from productionplanningsub where RCPId = " + Variabl.glotno + "  ");

            txtItemCode.Text = General.Retrieve_Name(" select ItemCode from item where itemid = "+ Variabl.gForPartId + " ");
            txtItemName.Text = General.Retrieve_Name(" select ItemName from item where itemid = " + Variabl.gForPartId + " ");
            txtRMSpec.Text = General.Retrieve_Name(" select ItemCode from item where itemid = (select RawMaterialId from item where itemid = " + Variabl.gForPartId + ") ");

            //General.Load_Combo(cmbOPno, "select OP_Num,Operation from RC_OP_Ref RC,rc_summary RS where RC.RefRCSummaryId = RS.ID and RS.ItemId = " + Variabl.gForPartId+ " and RS.RC_Rev = (select max(RC_Rev) from rc_summary RS where RS.ItemId = "+Variabl.gForPartId+" )   ");

            //txtQtyProcd.Text = "0";
            //txtRCQty.Text = "0"; 
            //cmbPartNo.Text = "";
            //cmbCategory.Text = "";
            //txtLength.Text = "0";
            //txtWidth.Text = "0";
            //txtThickness.Text = "0";


            if (Variabl.gGridAddOrUpdate == true)
            {
                
                btnAdd.Text = "&Add";

                txSlNo.Text = (Variabl.gPGridSlNo + 1).ToString();
                //txtIndentId.Text = Variabl.gIndentId.ToString();
                //txtQtyProcd.ReadOnly = true;
            }
            else
            {

                //objpurchIndentGridDetails.LoadComboDefaults(cmbPartNo);
                int MainStoreId = 0;
                DataTable Table = General.Get_DBRec_Details("Select * from PurchaseIndentSub where IndentId = " + Variabl.gIndentId + " and  SlNo = " + Variabl.gPGridSlNo + " and ItemId=" + Variabl.gItemId + " ");
                btnAdd.Text = "&Update";

                //added the ForPartNo to Grid on 22/06/2021
                //General.Load_Combo(cmbOPno, "Select I.ItemId,I.ItemCode from Item I,ProjectItemDetails P Where P.ProjectId=" + Variabl.gIndentNo +
                //" and P.PartId=I.ItemId Order by ItemCode");
                //cmbOPno.SelectedValue = Variabl.gForPartNoId;
                cmbForPart_SelectionChangeCommitted(null, null);


                //txtIndentId.Text = Variabl.gIndentId.ToString();
                //txSlNo.Text = Variabl.gPGridSlNo.ToString();
                //cmbCategory.SelectedValue = General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + Variabl.gItemId + " ");
                //cmbCategory_SelectionChangeCommitted(null, null);
                //cmbPartNo.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gItemId + " ");
                //cmbPartNo.SelectedValue = Variabl.gItemId;
                //cmbPartNo_SelectionChangeCommitted(null, null);
                //cmbFTCodeWithToolTip.SelectedValue = Variabl.gItemId;
                //txtRCQty.Text = Convert.ToString(Table.Rows[0]["QtyRequired"].ToString());
                //txtQtystk.Text = Convert.ToString(Table.Rows[0]["QtyInStock"].ToString());
                //txtQtyProcd.Text = Convert.ToString(Table.Rows[0]["QtyToBeProcured"].ToString());
                //txtRemarks.Text = Table.Rows[0]["Remarks"].ToString();
                //txtQtyProcd.ReadOnly = false;
               
                //cmbOPno.SelectedValue = Variabl.gForPartNoId;
               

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


                    if (!string.IsNullOrEmpty(cmbRouteCard.Text))
                    {

                        RouteCard = cmbRouteCard.Text;
                        SLNO = Convert.ToInt32(txSlNo.Text);
                        QtyRequired = General.Val(txtIssueQty.Text);
                        //IndentId = Convert.ToInt32(txtIndentId.Text.Trim());
                        ////ItemId = General.Retrieve_Id("Select ItemId from Item where ItemCode ='" + cmbPartNo.Text + "'");
                        //ItemId = Convert.ToInt32(cmbPartNo.SelectedValue);
                        ////ItemName = (General.Retrieve_Name("Select ItemName from Item where ItemCode ='" + cmbPartNo.Text + "'").ToString());
                        //QtyRequired = General.Val(txtRCQty.Text);
                        //QtyInsStock = General.Val(txtQtystk.Text);
                        //QtyToBeProcured = General.Val(txtQtyProcd.Text);
                        //Length = General.Val(txtLength.Text);
                        //Width = General.Val(txtWidth.Text);
                        //Thickness = General.Val(txtThickness.Text);
                        //RouteCard = txtRemarks.Text;
                        //ToolType = cmbCategory.Text.ToString();
                        ////added the ForPartNo to Grid on 22/06/2021
                        //ForPartNoId = Convert.ToInt32(cmbOPno.SelectedValue);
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
            if (string.IsNullOrEmpty(cmbRouteCard.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Part No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbRouteCard.Enabled == true)
                {
                    cmbRouteCard.Focus();
                }
                return false;
            }
            else if (string.IsNullOrEmpty(cmbRouteCard.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Qty .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //if (txtQty.Enabled == true)
                //{
                //    txtQty.Focus();
                //}
                return false;
            }

           else if (string.IsNullOrEmpty(cmbRouteCard.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select ForPart No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbRouteCard.Enabled == true)
                {
                    cmbRouteCard.Focus();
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
            else if (General.Chk_Rec_Exist("Select * from PurchaseIndentSub Where IndentId =  " + Variabl.gPurchaseIndentId + " and ItemId = " + cmbRouteCard.SelectedValue + "") == true && Variabl.gGridAddOrUpdate == true)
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
            if (txtRCQty.Text != "")
            {
                //txtQtyProcd.Text = (General.Val(txtQtyReqd.Text) - General.Val(txtQtystk.Text)).ToString();
                cmbRouteCard.Text = "0";
            }
        }

        private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {

        }

        private void change_Part_Enovolope_lables()
        {
            int PartFormId = General.Retrieve_Id("Select PartFormId from Item Where ItemId=" + cmbRouteCard.SelectedValue);
            cmbRouteCard.Text = "Part Form: " + General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId);
            if (General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId) == "Cuboid")
            {
                //lblLength.Text = "Length";
                //lblWidth.Text = "Width";
                //lblThickness.Text = "Thickness";
                //lblThickness.Visible = true;
                //txtThickness.Visible = true;
            }
            else if (General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId) == "Cylinder")
            {
                //lblLength.Text = "Length";
                //lblWidth.Text = "OD";
                //lblThickness.Visible = false;
                //txtThickness.Visible = false;

            }
            else if (General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId) == "Tube")
            {
                //    lblLength.Text = "Length";
                //    lblWidth.Text = "OD";
                //    lblThickness.Text = "ID";
                //    lblThickness.Visible = true;
                //    txtThickness.Visible = true;
            }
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

        private void grpMain_Enter(object sender, EventArgs e)
        {

        }

        private void cmbRouteCard_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtRCQty.Text = General.Retrieve_Double("select EDCQty from productionplanningsub where RouteCardNo = '" + cmbRouteCard.Text + "'").ToString();
            txtBatchNo.Text = General.Retrieve_Name("select RMBatchCode from productionplanningsub where RouteCardNo = '" + cmbRouteCard.Text + "'").ToString();
            txtFtWoRo.Text = General.Retrieve_Name("select FTWoNo from productionplanningsub where RouteCardNo = '" + cmbRouteCard.Text + "'").ToString();

        }

        private void lblQtyInsStock_Click(object sender, EventArgs e)
        {

        }

        private void txtQtystk_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtRemarks_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtQtyProcd_TextChanged(object sender, EventArgs e)
        {

        }
    }
  }



