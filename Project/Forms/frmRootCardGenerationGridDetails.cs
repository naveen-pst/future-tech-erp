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
    public partial class frmRootCardGenerationGridDetails : Form
    {

        clsRootCardGenerationGridDetails objRootCardGenerationGridDetails = new clsRootCardGenerationGridDetails();
        clsVRootCardGenerationGridDeatils objVRootCardGenerationGridDetails = new clsVRootCardGenerationGridDeatils();

        public int SLNO { get; set; }
        public int IndentId { get; set; }
        public int ItemId { get; set; }
        public double QtyRequired { get; set; }
        public double QtyInsStock { get; set; }
        public double QtyToBeProcured { get; set; }
        public string Remarks { get; set; }


        public frmRootCardGenerationGridDetails()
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
            objRootCardGenerationGridDetails.LoadComboDefaults(cmbPartNo);

            txtQtyProcd.Text = "0";
            txtQtyReqd.Text = "0"; 
            cmbPartNo.Text = "";



            if (Variabl.gGridAddOrUpdate == true)
            {

                btnAdd.Text = "&Add";

                txSlNo.Text = (Variabl.gPGridSlNo + 1).ToString();
                txtIndentId.Text = Variabl.gIndentId.ToString();
            }
            else
            {
                
                int MainStoreId = 0;
                DataTable Table = General.Get_DBRec_Details("Select * from PurchaseIndentSub where IndentId = " + Variabl.gIndentId + " and  SlNo = " + Variabl.gPGridSlNo + " and ItemId=" + Variabl.gPGridRowItemId + " ");
                btnAdd.Text = "&Update";
                txtIndentId.Text = Variabl.gIndentId.ToString();
                txSlNo.Text = Variabl.gPGridSlNo.ToString();
                cmbPartNo.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gPGridRowItemId + " ");
                cmbPartNo.SelectedValue = Variabl.gPGridRowItemId;
                txtQtyReqd.Text = Convert.ToString(Table.Rows[0]["QtyRequired"].ToString());
                txtQtystk.Text = Convert.ToString(Table.Rows[0]["QtyInStock"].ToString());
                txtQtyProcd.Text = Convert.ToString(Table.Rows[0]["QtyToBeProcured"].ToString());
                txtRemarks.Text = Table.Rows[0]["Remarks"].ToString();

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
                        ItemId = General.Retrieve_Id("Select ItemId from Item where ItemCode ='" + cmbPartNo.Text + "'");
                        //ItemName = (General.Retrieve_Name("Select ItemName from Item where ItemCode ='" + cmbPartNo.Text + "'").ToString());
                        QtyRequired = General.Val(txtQtyReqd.Text);
                        QtyInsStock = General.Val(txtQtystk.Text);
                        QtyToBeProcured = General.Val(txtQtyProcd.Text);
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
            }
        }

        private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int MainStoreId = 0;
            MainStoreId = General.Retrieve_Id("Select Id from Stores Where StoreName like '%Main store%'");

            txtQtystk.Text = General.Retrieve_Double("Select Sum(BalQty) from StoreAddSub Where ItemId = " + cmbPartNo.SelectedValue + " and Id in (Select Id from StoreAdd Where StoreId=" + MainStoreId + ")").ToString("0.00");  //Convert.ToString(Table.Rows[0]["QtyInsStock"]);
        }

        private void chkTools_CheckedChanged(object sender, EventArgs e)
        {
            if(chkTools.Checked==true)
            {
                label1.Visible = true;
                cmbToolType.Visible = true;
                General.Load_Combo(cmbToolType, "Select Type_SNo,Type from Settings_tools_type Order By Type_SNo");
            }
            else
            {
                label1.Visible = false;
                cmbToolType.Visible = false;
            }
        }

        private void lblQtyInsStock_Click(object sender, EventArgs e)
        {

        }

        private void txtQtystk_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }  

       
    }
  }



