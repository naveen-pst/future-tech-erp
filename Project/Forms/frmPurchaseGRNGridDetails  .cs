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
    public partial class frmPurchaseGRNGridDetails : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;
        public bool Add = false;
        //public DataTable EnquiryTable = new DataTable();
        FrmPurchaseDGRNGridDetails chFrmPurchaseDivideGRN = new FrmPurchaseDGRNGridDetails();
        clsVPurchaseGRNGridDeatils objVPurchaseGRNGridDetails = new clsVPurchaseGRNGridDeatils();
        clsPurchaseGRN ObjPurchaseGRNGridDetails = new clsPurchaseGRN();
        clsPurchaseGRNGridDetails ObjPPurchaseGRNGridDetails = new clsPurchaseGRNGridDetails();

        public int ItemId { get; set; }
        public double QtyDN { get; set; }
        public string ForPartNo { get; set; }
        public string ItemName { get; set; }
        public string ItemCode { get; set; }
        public string Remarks { get; set; }

        public string BatchNo { get; set; }
        public int WoNo { get; set; }
        public double QtyRecd { get; set; }
        public double PoBalQTy { get; set; }
        public double QtyToStock { get; set; }
        public int SLNO { get; set; }
        public string InvNo { get; set; }
        //public bool Add { get; set; }
        public int ForPartId { get; set; }

        public frmPurchaseGRNGridDetails()
        {
            InitializeComponent();
        }


        public void ClearFields()
        {
            try
            {
                //General.ClearControls(this);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }

            txtQtyRecd.Text = "";
            txtQtyDN.Text = "";
            txtQtyToStock.Text = "";
            txtRemark.Text = "";
            txtWoNo.Text = "";
        }

        private void frmPurchaseGRNGridDetails_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();
        }

        private void LoadDefaults()
        {

            ObjPPurchaseGRNGridDetails.LoadComboDefaults(cmbPartName);

            if (Variabl.gGridAddOrUpdate == true)
            {
                //int Count;
                btnAdd.Text = "&Add";
                // txtSlNo.Text = (Variabl.gGridSlNo + 1).ToString(); 


                txtSlNo.Text = (Variabl.gGridSlNo + 1).ToString();

                txtRefPo.Text = Variabl.gGrngridchildPoNo.ToString();
                txtInvId.Text = Variabl.gGrngridchildInvId.ToString();
                txtRefDcNo.Text = Variabl.gGrngridchildDcNo.ToString();
                int PID = Convert.ToInt32(txtRefPo.Text);
                //txtBatchNo.Text = Variabl.gGrngridchildInvId.ToString();
                //txtPoBalQTy.Text = General.Retrieve_Name("select QtyToReci from purchasesub where POId=" + PID + "and  ItemId = " + Variabl.gGridRowItemId);

                //int GridPobalQtyA = Convert.ToInt32(txtPoBalQTy.Text);
                //int  Qtydn=Convert.ToInt32(txtQtyRecd.Text);
                //int GridPobalQtyb = GridPobalQtyA - Qtydn;

            }

            else
            {
                DataTable Table = General.Get_DBRec_Details("Select * from purchasesub where InvId = " + Variabl.InvId + " and  SlNo = " + Variabl.gGridSlNo + "  and  ItemId = " + Variabl.gGridRowItemId + " ");
                btnAdd.Text = "&Update";
                txtSlNo.Text = Variabl.gGridSlNo.ToString();
                txtInvId.Text = Variabl.gInvIdGrid.ToString();
                cmbPartName.SelectedValue = Variabl.gGridRowItemId;
                     //General.Retrieve_Name("select ItemCode from Item Where ItemId=" + Variabl.gGridRowItemId + "");

                if (cmbPartName.Text != null)
                {

                    txtItemName.Text = General.Retrieve_Name("select ItemName from Item Where ItemId = " + Variabl.gGridRowItemId + "");
                }

                txtQtyDN.Text = Convert.ToString(QtyDN);
                txtQtyRecd.Text = Convert.ToString(QtyRecd);
                txtQtyToStock.Text = Convert.ToString(QtyToStock);
                txtBatchNo.Text = Convert.ToString(BatchNo);
                txtWoNo.Text = Convert.ToString(WoNo);
                txtRemark.Text = Convert.ToString(Remarks);
                txtRefPo.Text = Variabl.gGrngridchildPoNo.ToString();
                txtInvId.Text = Variabl.gGrngridchildInvId.ToString();
                txtRefDcNo.Text = Variabl.gGrngridchildDcNo.ToString();
                int PID = Variabl.gGrngridchildPoNo;
                txtPoBalQTy.Text = Convert.ToString(PoBalQTy);




            }
        }



        private void btnAdd_Click(object sender, EventArgs e)
        {

            Add = true;
            clsVPurchaseGRNGridDeatils objVGridDetails = new clsVPurchaseGRNGridDeatils();
            clsVPurchaseGRN objVPurchaseGRN = new clsVPurchaseGRN();
            try
            {
                if (isvalid() == true)
                {
                    //if (checkForDuplication() == true)
                    //{

                    objVGridDetails.SLNO = Convert.ToInt32(txtSlNo.Text);
                    objVGridDetails.PartNo = Convert.ToInt32( cmbPartName.SelectedValue);
                    //objVGridDetails.ItemName = (txtItemName.Text);
                    objVGridDetails.ItemId = Convert.ToInt32(cmbItemCode.SelectedValue);
                    objVGridDetails.QtyDN = Convert.ToDouble(txtQtyDN.Text);
                    objVGridDetails.QtyRecd = Convert.ToDouble(txtQtyRecd.Text);
                    objVGridDetails.QtyToStock = Convert.ToDouble(txtQtyRecd.Text);
                    objVGridDetails.PoBalQTy = Convert.ToDouble(txtPoBalQTy.Text);
                    

                    if ((txtBatchNo.Text) == "")
                    {
                        txtBatchNo.Text = "0";
                    }
                    objVGridDetails.BatchNo = (txtBatchNo.Text).ToString();

                    if (txtWoNo.Text == "")
                    {

                        txtWoNo.Text = "0";

                    }
                    objVGridDetails.WoNo = Convert.ToInt32(txtWoNo.Text);


                    if (txtRemark.Text == null)
                    {
                        txtRemark.Text = ".";

                    }
                    objVGridDetails.Remarks = (txtRemark.Text).ToString();


                    if (!string.IsNullOrEmpty(cmbPartName.Text))
                    {
                        SLNO = Convert.ToInt32(txtSlNo.Text);
                        ForPartNo = (cmbPartName.Text).ToString();
                        //ItemId = Variabl.PurcItemID;
                        ItemId = Convert.ToInt32(cmbItemCode.SelectedValue);
                        ItemName = (txtItemName.Text);
                        QtyDN = Convert.ToDouble(txtQtyDN.Text);
                        QtyRecd = Convert.ToDouble(txtQtyRecd.Text);
                        QtyToStock = Convert.ToDouble(txtQtyToStock.Text);
                        // PoBalQTy = Convert.ToDouble(txtPoBalQTy.Text);  calcPOBalQty(double POBalQty)
                        double POBalQty = 0;
                        PoBalQTy = calcPOBalQty(POBalQty);
                        BatchNo = (txtBatchNo.Text).ToString();
                        ForPartId = Convert.ToInt32(cmbPartName.SelectedValue);
                        if (txtWoNo.Text == null)
                        {
                            txtWoNo.Text = "0";
                        }
                        WoNo = Convert.ToInt32(txtWoNo.Text);

                        if (txtRemark.Text == null)
                        {

                            txtRemark.Text = "";
                        }
                        Remarks = (txtRemark.Text).ToString();
                    }
                    this.Close();
                }
                // }

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        private void cmbPartName_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedId;
            if (cmbPartName.SelectedIndex > -1 && cmbPartName.SelectedValue != null && int.TryParse(cmbPartName.SelectedValue.ToString(), out selectedId) && selectedId > 0)
                    General.Load_Combo(cmbItemCode,"Select * from Item Where ItemId in (Select ItemId from PurchPOSub Where ForPartId=" + cmbPartName.SelectedValue + " and POId=" + txtRefPo.Text + ")");
        }

        private void txtRefPo_TextChanged(object sender, EventArgs e)
        {
            //if (Convert.ToInt32(cmbItemCode.SelectedValue) > 0)
            //{
            //    int PID = Convert.ToInt32(txtRefPo.Text);
            //    //int ItemID = Convert.ToInt32(General.Retrieve_Id("select ItemId from purchposub where POId=" + PID + ""));
            //    int ItemID = Convert.ToInt32(cmbItemCode.SelectedValue);
            //    Variabl.gPurchasePogrnItemId = ItemID;
            //    DataTable Table = General.Get_DBRec_Details("select * from Item where ItemId=" + ItemID + "");
            //    cmbPartName.Text = Table.Rows[0]["ItemCode"].ToString();
            //    txtItemName.Text = Table.Rows[0]["ItemName"].ToString();
            //}
        }

        public bool isvalid()
        {
            if (string.IsNullOrEmpty(txtQtyDN.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter QtyDn ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtQtyDN.Enabled == true)
                    txtQtyDN.Focus();
                return false;
            }
            else if (Convert.ToDouble(txtQtyRecd.Text) > Convert.ToDouble(txtQtyDN.Text) && Variabl.gGridAddOrUpdate == true)
            {

                MessageBox.Show(" QtyRecid should be greater than QtyDN ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //if (txtQtyRecd.Enabled == true)
                //    txtQtyRecd.Focus();
                return false;
            }
            else if (Convert.ToDouble(txtQtyRecd.Text) > Convert.ToDouble(txtQtyDN.Text) || (Convert.ToDouble(txtQtyRecd.Text) != Convert.ToDouble(txtQtyToStock.Text)) && Variabl.gGridAddOrUpdate == true)
            {
                MessageBox.Show(" QtyRecid should be less than QtyDN And should also be Equal to QtyTo Stock  ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtQtyRecd.Enabled == true)
                    txtQtyRecd.Focus();
                txtQtyToStock.Focus();
                return false;
            }
            // else if ((txtQtyToStock.Text) == "" || (Convert.ToInt32(txtQtyToStock.Text) != Convert.ToInt32(txtQtyRecd.Text)))
            // {
            //     MessageBox.Show(" QtytoStcok Must  Same as QtyRecid ?", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //     if (txtQtyToStock.Enabled == true)
            //         txtQtyToStock.Focus();
            //        return false;

            //}
            else if (txtPoBalQTy.Text == "")
            {
                MessageBox.Show(" PoBalQty Must be Greater than Zero?", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtPoBalQTy.Enabled == true)
                    txtPoBalQTy.Focus();
                return false;
            }
            else if (Convert.ToDouble(txtQtyDN.Text) > Convert.ToDouble(txtPoBalQTy.Text) && Variabl.gGridAddOrUpdate == true)
            {
                MessageBox.Show(" DN Qty Should Not Be Greater PO Bal Qty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtPoBalQTy.Enabled == true)
                    txtPoBalQTy.Focus();
                return false;
            }
            else if (Convert.ToDouble(txtQtyRecd.Text) > Convert.ToDouble(txtPoBalQTy.Text) && Variabl.gGridAddOrUpdate == true)
            {
                MessageBox.Show(" Recieved Qty Should Not Be Greater PO Bal Qty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtPoBalQTy.Enabled == true)
                    txtPoBalQTy.Focus();
                return false;
            }
            else
            {
                return true;
            }
            //return true;
        }

        private void txtQtyRecd_TextChanged(object sender, EventArgs e)
        {

            txtQtyToStock.Text = txtQtyRecd.Text;
        }


        private void txtQtyRecd_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtQtyToStock.Text = txtQtyRecd.Text;
        }
        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
            Add = false;
        }

        private void txtPoBalQTy_TextChanged(object sender, EventArgs e)
        {

        }

        //private bool checkForDuplication()
        //{
        //    frmPurchaseGRN objVPurchaseGRN = new frmPurchaseGRN();
        //    DataGridView table = null;
        //    table = objVPurchaseGRN.dGridDetails;

        //    bool Res = true;
        //    for (int i = 0; i <= table.Rows.Count; i++)
        //    {
        //        string ItemName = txtItemName.SelectedText;
        //        if (Convert.ToString(objVPurchaseGRN.dGridDetails.Rows[i].Cells["ItemCode"].Value) == ItemName)
        //        {
        //            MessageBox.Show(" This Item already exists for this GRN NO.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //            Res = false;

        //        }
        //        else
        //        {
        //            Res = true;
        //        }

        //    }
        //    return(Res);


        //}

        private double calcPOBalQty(double POBalQty)
        {
            double qtyrec = General.Retrieve_Double("Select QtyRecd from PurchaseSub where InvId = " + Variabl.InvId + " and ItemId = " + cmbPartName.SelectedValue + " and  SlNo = " + Variabl.gGridSlNo + " ");
            if (Variabl.gGridAddOrUpdate == true)
            {
                POBalQty = (Convert.ToDouble(txtPoBalQTy.Text) - Convert.ToDouble(txtQtyRecd.Text));
            }
            else
            {
                POBalQty = ((Convert.ToDouble(txtPoBalQTy.Text) + qtyrec) - Convert.ToDouble(txtQtyRecd.Text));
            }
            return (POBalQty);
        }

        private void txtQtyRecd_ModifiedChanged(object sender, EventArgs e)
        {
            // calcPOBalQty();
        }

        private void txtQtyRecd_Leave(object sender, EventArgs e)
        {
            //calcPOBalQty();
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            if ((btnAdd.Text == "&Update") == true)
            {

                Variabl.gSLNO = Convert.ToInt32(txtSlNo.Text);
                Variabl.gPartNo = (cmbPartName.Text).ToString();
                Variabl.gGrngridchildInvId = Convert.ToInt32(txtInvId.Text);
                Variabl.gItemId = Convert.ToInt32(cmbPartName.SelectedValue).ToString();
                Variabl.gItemName = (txtItemName.Text);
                //Variabl.gQtyDN = Convert.ToDouble(txtQtyDN.Text);

                chFrmPurchaseDivideGRN.StartPosition = FormStartPosition.CenterParent;
                chFrmPurchaseDivideGRN.ShowDialog(this);

                //if (chFrmPurchaseDivideGRN.Add == true)
                //{
                // if (chFrmPurchaseDivideGRN.ItemId > 0)
                //{
                //    //Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                //     //Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));
                // }
                //}
            }

        }

        private void cmbItemCode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            var row = cmbItemCode.SelectedItem as System.Data.DataRowView;
            if (row == null) return;

            int itemId;
            if (int.TryParse(row["ItemId"].ToString(), out itemId) && itemId > 0)
            {

                DataTable Table = General.Get_DBRec_Details("Select * from Item Where ItemCode = '" + cmbItemCode.Text + "'");
                txtItemName.Text = Table.Rows[0]["ItemName"].ToString();
                ItemCode = Table.Rows[0]["ItemCode"].ToString();
                Variabl.PurcItemID = Convert.ToInt16(Table.Rows[0]["ItemId"]);
                txtRefPo.Text = Variabl.gGrngridchildPoNo.ToString();
                txtInvId.Text = Variabl.gGrngridchildInvId.ToString();
                txtRefDcNo.Text = Variabl.gGrngridchildDcNo.ToString();
                int PID = Variabl.gPOIdForGRN;
                txtPoBalQTy.Text = General.Retrieve_Name("select QtyToReci from purchposub where POId=" + PID + " and ItemId=" + Variabl.PurcItemID + "");
            }
        }
    }
}

    


