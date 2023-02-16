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
    public partial class frmRouteCardPlanningGridDetails : Form
    {

        clsRootCardPlanningGridDetails objRootCardPlanningGridDetails = new clsRootCardPlanningGridDetails();
        clsVRootCardPlanningGridDeatils objVRootCardPlanningGridDetails = new clsVRootCardPlanningGridDeatils();

        public int SLNO { get; set; }
        public int RCPId { get; set; }
        public int SlNoOfWONo { get; set; }
        public double QtyRequired { get; set; }
        public double QtyInStock { get; set; }
        public double RMBlocksQty { get; set; }
        public string Remarks { get; set; }
        public string WONo { get; set; }
        public int Nesting { get; set; }
        public int MachiningHRs { get; set; }


        public frmRouteCardPlanningGridDetails()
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
            objRootCardPlanningGridDetails.LoadComboDefaults(cmbWONO);

            txtMachiningHrs.Text = "0";
            txtQtyReqd.Text = "0"; 
            //cmbPartNo.Text = "";
            cmbWONO.Text = "";
            txtNesting.Text = "0";
            txtMachiningHrs.Text = "0";



            if (Variabl.gGridAddOrUpdate == true)
            {

                btnAdd.Text = "&Add";

                txSlNo.Text = (Variabl.gPGridSlNo + 1).ToString();
                txtRCPId.Text = Variabl.gRCPId.ToString();
            }
            else
            {
                
                int MainStoreId = 0;
                DataTable Table = General.Get_DBRec_Details("Select * from RootCardPlanningSub where RCPId = " + Variabl.gRCPId + " and  SlNo = " + Variabl.gPGridSlNo + " and WoNo='" + Variabl.gPGridRowWONO + "' ");
                btnAdd.Text = "&Update";
                txtRCPId.Text = Variabl.gRCPId.ToString();
                txSlNo.Text = Variabl.gPGridSlNo.ToString();
                cmbWONO.Text = General.Retrieve_Name("Select WONo from DcincomingSub Where WONo='" + Variabl.gPGridRowWONO + "' and BalQty>0 ");
                //cmbWONO.SelectedValue = Convert.ToInt32(Variabl.gPGridRowWONO.ToString());
                txtQtyReqd.Text = Convert.ToString(Table.Rows[0]["QtyRequired"].ToString());
                txtQtystk.Text = Convert.ToString(Table.Rows[0]["QtyInStock"].ToString());
                txtNesting.Text = Convert.ToString(Table.Rows[0]["Nesting"].ToString());
                txtRMBlocksQty.Text = Convert.ToString(Table.Rows[0]["RMBlocksQty"].ToString());
                txtMachiningHrs.Text = Convert.ToString(Table.Rows[0]["MachiningHRs"].ToString());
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


                    if (!string.IsNullOrEmpty(cmbWONO.Text))
                    {
                        SLNO = Convert.ToInt32(txSlNo.Text);
                        RCPId = Convert.ToInt32(txtRCPId.Text.Trim());
                        SlNoOfWONo = General.Retrieve_Id("Select SlNoOfWONo from DcIncomingSub where SlNoOfWONo ='" + cmbWONO.Text + "'");
                        WONo = General.Retrieve_Name("Select WONo from DcIncomingSub where WONo ='" + cmbWONO.Text + "'").ToString();
                        QtyRequired = General.Val(txtQtyReqd.Text);
                        QtyInStock = General.Val(txtQtystk.Text);
                        RMBlocksQty = General.Val(txtRMBlocksQty.Text);
                        Nesting = Convert.ToInt32(txtNesting.Text.Trim());
                        MachiningHRs = Convert.ToInt32(txtMachiningHrs.Text.Trim());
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
            if (string.IsNullOrEmpty(cmbWONO.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Part No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbWONO.Enabled == true)
                {
                    cmbWONO.Focus();
                }
                return false;
            }
            else if (string.IsNullOrEmpty(txtMachiningHrs.Text))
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
            //else if (General.Chk_Rec_Exist("Select * from RootCradPlanningSub Where RCPId =  " + Variabl.gRCPId + " and  WONO=" + Variabl.gPGridRowWONO + " ") == true && Variabl.gGridAddOrUpdate == true)
            //{
            //    MessageBox.Show(Form.ActiveForm, "  Part Name Already Exist For this Indent", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    return false;
            //}
            else
            {
                return true;
            }


        }

        private void btnQuit_Click(object sender, EventArgs e)
        {


            General.CloseForm(this);
            //ItemId = 0;
        }


        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            //{
            //    e.Handled = true;
            //}
        }

        private void cmbWONO_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtQtystk.Text = General.Retrieve_Name("select BalQty from dcincomingsub where ItemId="+Variabl.gRCPItemId+" and BalQty>0 and WONo<>'' ");
                //txtQtystk.Text = General.Retrieve_Double("Select Sum(BalQty) from dcincomingsub Where cmbWONO = " + cmbWONO.SelectedValue + " ").ToString("0.00");  
            txtNesting.Text = General.Retrieve_Name("Select DSI.CompoPerBlock from DcIncomingSubItemDesc DSI where DSI.ItemId=(Select DCS.ItemId from dcincomingsub DCS where DCS.WONo=9 and DCS.ItemId>0) ");  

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
                txtRMBlocksQty.Text = (General.Val(txtQtyReqd.Text) * General.Val(txtNesting.Text)).ToString();
            }
        }

        //private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        //{
        //    int MainStoreId = 0;
        //    MainStoreId = General.Retrieve_Id("Select Id from Stores Where StoreName like '%Main store%'");

        //    txtQtystk.Text = General.Retrieve_Double("Select Sum(BalQty) from StoreAddSub Where ItemId = " + cmbPartNo.SelectedValue + " and Id in (Select Id from StoreAdd Where StoreId=" + MainStoreId + ")").ToString("0.00");  //Convert.ToString(Table.Rows[0]["QtyInsStock"]);
        //}

        //private void chkTools_CheckedChanged(object sender, EventArgs e)
        //{
        //    if(chkTools.Checked==true)
        //    {
        //        label1.Visible = true;
        //        cmbToolType.Visible = true;
        //        General.Load_Combo(cmbToolType, "Select Type_SNo,Type from Settings_tools_type Order By Type_SNo");
        //    }
        //    else
        //    {
        //        label1.Visible = false;
        //        cmbToolType.Visible = false;
        //    }
        //}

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



