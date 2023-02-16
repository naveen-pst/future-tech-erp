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
    public partial class frmServiceRfqGridDetails : Form
    {

        clsServiceRfqGridDetails objpurchRfqGridDetails = new clsServiceRfqGridDetails();
        clsVServiceRfqGridDetails objVpurchRfqGridDetails = new clsVServiceRfqGridDetails();
        public int ItemId { get; set; }
        public int ForItemId { get; set; }
        public double Qty { get; set; }
        public double BatchQty { get; set; }
        public int SLNO { get; set; }
        public string Uom { get; set; }
        public string ItemName { get; set; }
        public string Remarks { get; set; }
        public string ToolType { get; set; }
        public string ForPartNo { get; set; }


        public frmServiceRfqGridDetails()
        {
            InitializeComponent();
        }

        private void frmPurchRfqGridDetails_Load(object sender, EventArgs e)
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
            General.Load_Combo(cmbCategory, "Select CategoryCode,CategoryName from Category Order by CategoryName");
            objpurchRfqGridDetails.LoadComboDefaults(CmbItemName, cmbPartNo, cmbUOM,cmbForPartNo);
            
            txtQty.Text = "0"; 
            cmbUOM.Text = "";
            //CmbItemName.Text = "";
            cmbPartNo.Text = "";
            cmbCategory.Text = "";


            if (Variabl.gGridAddOrUpdate == true)
            {

                btnAdd.Text = "&Add";
                txtSlNo.Text = (Variabl.gPGridSlNo + 1).ToString();
            }
            else
            {

                DataTable Table = General.Get_DBRec_Details("Select * from Servicerfqsub where RfqId = " + Variabl.gPRfqId + " and  SlNo = " + Variabl.gPGridSlNo + " and ItemId=" + Variabl.gPGridRowItemId + " ");
                btnAdd.Text = "&Update";
                txtSlNo.Text = Variabl.gPGridSlNo.ToString();
                cmbPartNo.Text = General.Retrieve_Name("Select ServiceCode from Services Where ID = " + Table.Rows[0]["ItemId"] + " ");
                cmbForPartNo.Text = General.Retrieve_Name("Select ServiceCode from Services Where ID = " + Table.Rows[0]["ItemId"] + " ");
                CmbItemName.Text = General.Retrieve_Name("Select ServiceDescn from Services Where ID = " + Table.Rows[0]["ItemId"] + " ");
                txtQty.Text = Convert.ToString(Table.Rows[0]["Qty"]);
                txtBatchQty.Text = Convert.ToString(Table.Rows[0]["BatchQty"]);
                txtRemarks.Text = Convert.ToString(Table.Rows[0]["Remarks"]);
                //cmbUOM.Text = Convert.ToString(Table.Rows[0]["UOM"]);
                cmbUOM.Text = Variabl.gpGridUom;
                //cmbCategory.SelectedValue = General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + Variabl.gPGridRowItemId + " ");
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
                        ItemId = General.Retrieve_Id("Select Id from Services where ServiceCode ='" + cmbPartNo.Text + "'");
                        ForItemId = Convert.ToInt32(cmbForPartNo.SelectedValue);
                        ItemName = (General.Retrieve_Name("Select ServiceDescn from Services where ServiceCode ='" + cmbForPartNo.Text + "'").ToString());
                        Qty = Convert.ToDouble(txtQty.Text);
                        BatchQty = Convert.ToDouble(txtBatchQty.Text);
                        Remarks = txtRemarks.Text;
                        SLNO = Convert.ToInt32(txtSlNo.Text);
                        Uom = (cmbUOM.Text);
                        ToolType = cmbCategory.Text.ToString();
                        //ForPartNo = (General.Retrieve_Name("Select RefEnquiryItemId from Purchaserfqsub where ItemId ='" + cmbPartNo.Text + "'").ToString());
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
            else if (string.IsNullOrEmpty(txtQty.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Qty .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //if (txtQty.Enabled == true)
                //{
                //    txtQty.Focus();
                //}
                return false;
            }
            else if (string.IsNullOrEmpty(cmbUOM.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Unit Price .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //if (txtUnitPrice.Enabled == true)
                //{
                //    txtUnitPrice.Focus();
                //}
                return false;
            }
            else if (General.Chk_Rec_Exist("Select * from ServiceRfqSub Where RfqId =  " + Variabl.gPurchaseRfqEnquiryId + " and ItemId = " + cmbPartNo.SelectedValue + "") == true && Variabl.gGridAddOrUpdate == true)
            {
                MessageBox.Show(Form.ActiveForm, "  Part Name Already Exist For this RFQ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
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
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void cmbPartNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (!string.IsNullOrEmpty(cmbPartNo.Text) && cmbPartNo.SelectedIndex > -1 && cmbPartNo.Text != "System.Data.DataRowView")
            //{

            //    DataTable Table = General.Get_DBRec_Details("Select * from Item where ItemCode ='" + cmbPartNo.Text + "'");

            //    CmbItemName.Text = Table.Rows[0]["ItemName"].ToString();
            //    cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();

            //}

        }

        private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbPartNo.SelectedIndex >= 0 && Variabl.WithoutRFQ == true)
            {
                DataTable Table;
                Table = General.Get_DBRec_Details("Select * from Services where ID =" + cmbPartNo.SelectedValue + "");

                //General.Load_Combo(cmbPartNo, "Select ItemId,ItemCode from Item Where CategoryCode =" + cmbCategory.SelectedValue);
                CmbItemName.Text = Table.Rows[0]["ItemName"].ToString();
                cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();
            }
        }

        private void lblCreateTool_MouseHover(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void lblCreateTool_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void lblCreateTool_Click(object sender, EventArgs e)
        {
            //Transfering Values to Tools Creation Application
            //if (General.Chk_Rec_Exist("Select * from Temp_SpecialTools") == true)
            //    General.Insert_Update_Delete("Delete from Temp_SpecialTools");
            //General.Insert_Update_Delete("Insert into Temp_SpecialTools (EnquiryItemId,UserId,EnquiryOrItemMaster) Values " +
            //    "(" + Variabl.gSalesEnquiryId + "," + Variabl.gSalesEnquiryItemId + "," + Variabl.gUserId + "," + 0 + ")");
            System.Diagnostics.Process.Start(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Special Tools\\Cutting Tools Manager.exe");
        }

        private void lblLoadNewItem_Click(object sender, EventArgs e)
        {
            //LoadDefaults();
            cmbForPartNo.SelectedValue = General.Retrieve_Id("Select NewEnqiryItemId from temp_specialtools");
            //cmbForPartNo_SelectionChangeCommitted(sender, e);
            cmbPartNo.SelectedValue = General.Retrieve_Id("Select NewEnqiryItemId from temp_specialtools");
            cmbPartNo_SelectionChangeCommitted(sender, e);
            General.Insert_Update_Delete("Delete from temp_specialtools");
        }

        private void lblEditTool_Click(object sender, EventArgs e)
        {
            //Transfering Values to Tools Creation Application
            if (General.Chk_Rec_Exist("Select * from Temp_SpecialTools") == true)
                General.Insert_Update_Delete("Delete from Temp_SpecialTools");
            General.Insert_Update_Delete("Insert into Temp_SpecialTools (UserId,EditItemId) Values " +
                "(" + Variabl.gUserId + "," + cmbPartNo.SelectedValue + ")");

            System.Diagnostics.Process.Start(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Special Tools\\Cutting Tools Manager.exe");
        }

        private void cmbCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbCategory.SelectedValue) > 0 && Variabl.WithoutRFQ == true)
            {
                //General.Load_Combo(cmbForPartNo, "Select ItemId,ItemCode from Item Where CategoryCode =" + cmbCategory.SelectedValue);
                General.Load_Combo(cmbPartNo, "Select ItemId,ItemCode from Item Where CategoryCode =" + cmbCategory.SelectedValue);
            }
         
        }

        private void cmbForPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbForPartNo.SelectedIndex >= 0 && Variabl.WithoutRFQ == true)
            {
                DataTable Table;
                Table = General.Get_DBRec_Details("Select * from Item where ItemId =" + cmbForPartNo.SelectedValue + "");

                //General.Load_Combo(cmbPartNo, "Select ItemId,ItemCode from Item Where CategoryCode =" + cmbCategory.SelectedValue);
                //CmbItemName.Text = Table.Rows[0]["ItemName"].ToString();
                //cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();
            }
            if (Variabl.gIndentIdinRFQ > 0)
            {
                
                DataTable Table;
                Table = General.Get_DBRec_Details("Select * from Item where ItemId =" + cmbForPartNo.SelectedValue + "");
                CmbItemName.Text = Table.Rows[0]["ItemName"].ToString();
                cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();
            }
            if (Variabl.gSubConRfqEnquiryId > 0)
            {
                //General.Load_Combo(cmbPartNo, "Select ItemId,ItemCode from Item Where CategoryCode =" + cmbCategory.SelectedValue);
                DataTable Table;
                Table = General.Get_DBRec_Details("Select * from EnquiryItem where ItemId =" + cmbForPartNo.SelectedValue + "");
                CmbItemName.Text = Table.Rows[0]["ItemName"].ToString();
                cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();
            }
        }
    }
}

