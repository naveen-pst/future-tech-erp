using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using MySql.Data.MySqlClient;
using System.Text;
using System.Windows.Forms;

using Excel = Microsoft.Office.Interop.Excel;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using MySql.Data.MySqlClient;
namespace eTrans.Forms
{
    public partial class FrmPurchaseSCNGridDetails : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;
        
       
        public DataTable PurchaseSCNTable = new DataTable();
        clsPurchaseSCNGridDetails objPurchaseSCNGridDetails = new clsPurchaseSCNGridDetails();

        public int ItemId { get; set; }
        public int SlNo { get; set; }
        public string BatchNo { get; set; }
        public double QtyDN { get; set; }
        public double QtyRecd { get; set; }
        public int InspectionNo { get; set; }
        public string NRCNo { get; set; }
        public double AccQty { get; set; }
        public double RejQty { get; set; }
        public double RewQty { get; set; }
        public double QtyToStock { get; set; }

        public string DebitNote { get; set; }

        public double StkQty { get; set; }
        public string Remarks { get; set; }
        public string RackNo { get; set; }

        public string SubLocation { get; set; }
        public int ForPartId { get; set; }




        public FrmPurchaseSCNGridDetails()
        {
            InitializeComponent();
        }

       

        //private void FrmPurchaseSCNGridDetails_Load(object sender, EventArgs e)
        //{
        //    ClearFields();
        //    LoadDefaults();
        //}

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

            txtBatchNo.Text = "0";
            cmbInspectionNo.Text = "0";

            txtNRCNo.Text = "0";
            txtQtyAcc.Text = "0";
            txtQtyRej.Text = "0";
            txtQtyRew.Text = "0";
            txtQtyToStock.Text = "0";
            txtDebitNote.Text = "";
            txtStockQty.Text = "0";
            txtRemarks.Text = "";
            txtRackNo.Text = "";
            txtSubLocation.Text = "";

            //General.Load_Combo(cmbInspectionNo, "select I.Id,I.InsNo from inwardinspection I, purchasesub PS,purchase P  where P.DcNo = I.DCNo and PS.BatchNo = I.BatchNo and  PS.ForPartId = I.ItemId  and  PS.InvId = P.InvId and I.DCNo = '" + Variabl.gDcNo + "'    ");
            General.Load_Combo(cmbInspectionNo, "select I.Id,I.InsNo from inwardinspection I,purchasesub PS,purchase P  where I.Id = PS.InwardInspectionId and P.DcNo = I.DCNo and PS.InvId = P.InvId and PS.SCNPurchaseId = 0 and PS.InwardInspectionId > 0 and P.InvId = " + Convert.ToInt32(Variabl.gGRNNo) + "    ");
            //  chkItmCancl.Text = "0";
            if (Variabl.gGridAddOrUpdate == true)
            {

                General.Load_Combo(cmbInspectionNo, "select I.Id,I.InsNo from inwardinspection I,purchasesub PS,purchase P  where I.Id = PS.InwardInspectionId and P.DcNo = I.DCNo and PS.InvId = P.InvId and PS.SCNPurchaseId = 0 and PS.InwardInspectionId > 0 and P.InvId = " + Convert.ToInt32(Variabl.gGRNNo) + "    ");

                btnAdd.Text = "&Add";

                txtSlNo.Text = (Variabl.gGridSlNo + 1).ToString();

            }
            else
            {
                General.Load_Combo(cmbInspectionNo, "select I.Id,I.InsNo from inwardinspection I,purchasesub PS,purchase P  where I.Id = PS.InwardInspectionId and P.DcNo = I.DCNo and PS.InvId = P.InvId and PS.SCNPurchaseId = " + Variabl.gPSCN + " and PS.InwardInspectionId > 0 and   P.InvId = " + Convert.ToInt32(Variabl.gGRNNo) + "    ");
                DataTable Table = General.Get_DBRec_Details("Select * from PurchaseSub where InvId = " + Variabl.gGRNNo + " and  ItemId = " + Variabl.gGridRowItemId + " and SlNo = " + Variabl.gGridSlNo + "");
                btnAdd.Text = "&Update";
                txtSlNo.Text = Variabl.gGridSlNo.ToString();
                
                txtItemCode.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Table.Rows[0]["ItemId"] + " ");
                txtItemName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + Table.Rows[0]["ItemId"] + " ");
                ForPartId = Convert.ToInt32(Table.Rows[0]["ForPartId"]);


                txtQtyDN.Text = Convert.ToString(Table.Rows[0]["QtyDN"]);
                txtQtyRecd.Text = Convert.ToString(Table.Rows[0]["QtyDN"]);

                txtBatchNo.Text = Convert.ToString(BatchNo);
                cmbInspectionNo.SelectedValue = Table.Rows[0]["InwardInspectionId"];

                txtNRCNo.Text = NRCNo.ToString();
                txtQtyAcc.Text = Convert.ToString(AccQty);
                txtQtyRej.Text = Convert.ToString(RejQty);
                txtQtyRew.Text = Convert.ToString(RewQty);
                if (Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["QtyConv"]) ? "0" : Table.Rows[0]["QtyConv"]) <= 0)
                {
                    txtQtyToStock.Text = "0";
                }
                else
                {
                    txtQtyToStock.Text = Convert.ToString(Table.Rows[0]["QtyConv"]);
                }
                txtQtyToStock.Text = Convert.ToString(QtyToStock);
                txtDebitNote.Text = Convert.ToString(DebitNote);
                txtStockQty.Text = Convert.ToString(General.Retrieve_Double("Select Sum(BalQty) from StoreAddSub where Id in (Select Id from StoreAdd where StoreId = " + Variabl.gCurrStoreId + ") and ItemId =  " + Table.Rows[0]["ItemId"] + ""));
                txtRemarks.Text = Convert.ToString(Remarks);
                if(RackNo != null)
                {
                    txtRackNo.Text = RackNo.ToString();
                }
                if (SubLocation != null)
                {
                    txtSubLocation.Text = SubLocation.ToString();
                }
                   


            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (isvalid() == true)
                {
                   


                    //if (!string.IsNullOrEmpty(cmbItemCode.Text))
                    //{
                    Double UnitConvert = General.Retrieve_Double("Select UnitConvert from Item where ItemId = " + Variabl.gGridRowItemId + " ");
                    ItemId = General.Retrieve_Id("Select ItemId from Item where ItemCode ='" + txtItemCode.Text + "'");
                    SlNo = Convert.ToInt32(txtSlNo.Text);
                    BatchNo = (txtBatchNo.Text);
                    QtyDN = Convert.ToDouble(txtQtyDN.Text);
                    QtyRecd = Convert.ToInt32(txtQtyRecd.Text);
                    InspectionNo = Convert.ToInt32(cmbInspectionNo.SelectedValue);

                    NRCNo = txtNRCNo.Text;
                    AccQty = Convert.ToDouble(txtQtyAcc.Text);
                    RejQty = Convert.ToDouble(txtQtyRej.Text);
                    RewQty = Convert.ToDouble(txtQtyRew.Text);
                    QtyToStock = Convert.ToDouble(txtQtyToStock.Text);
                    DebitNote = txtDebitNote.Text;
                    StkQty = Convert.ToDouble(txtStockQty.Text);
                    Remarks = txtRemarks.Text;
                    RackNo = txtRackNo.Text;
                    SubLocation = txtSubLocation.Text;
                    Variabl.gExit = false;
                    // }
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
           
            if ((Convert.ToDouble(txtQtyAcc.Text)  + Convert.ToDouble(txtQtyRej.Text) + Convert.ToDouble(txtQtyRew.Text)) == 0) 
            {
					//if Val(msflex.TextMatrix(i, 7)) = 0  ' this toStock qty may be zero since accepted is zero and rejected is full
					//so we are checking the (accp.qty + rej. Qty) should not be zero
                MessageBox.Show(Form.ActiveForm, " Both Accepted Qty and Rejected Qty should not be Zero...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
					
            else if ((Convert.ToDouble(txtQtyAcc.Text)  + Convert.ToDouble(txtQtyRej.Text) + Convert.ToDouble(txtQtyRew.Text)) > Convert.ToDouble(txtQtyToStock.Text))
            {
                 MessageBox.Show(Form.ActiveForm, " Sum Of (Accepted Qty + Rejected Qty + Rework Qty) should not be greater than Qty To Stock", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                
                return false;
            }
            else if (Convert.ToDouble(txtQtyRej.Text)  > 0 || Convert.ToDouble(txtQtyRew.Text) > 0)
            {
					if (txtNRCNo.Text  == " " || txtNRCNo.Text == "")
					{
					
                         MessageBox.Show(Form.ActiveForm, "Please Enter NRCNo.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                         return false;
					}
			}
           
            return true;
            


        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
            Variabl.gExit = true;
        }
       

        private void txtQtyDN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtQtyRecd_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtBatchNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtInspectionNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNRCNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtQtyAcc_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtQtyRej_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtQtyRew_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtQtyToStock_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtStockQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void PurchaseSCNGridDetails_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();
        }

        private void Edit_Change()
        {
            int tItemId = 0;
            double S_StkQty = 0;
            DataTable Table = General.Get_DBRec_Details("Select * from PurchaseSub where InvId = " + Variabl.gGRNNo + " and  ItemId = " + Variabl.gGridRowItemId + "");
            tItemId = Convert.ToInt32(Table.Rows[0]["ItemId"]);
            
            if (tItemId > 0)
            {
                int CurrStoreId = Variabl.gCurrStoreId;
                int DispStoreId = General.Retrieve_Id("Select TmpStoreId from Purchase where InvId = " + Variabl.gGRNNo + "");
                S_StkQty = General.Retrieve_Double("Select sum(BalQty) from StoreAddSub where Id in (Select Id from StoreAdd where StoreId = " + Variabl.gCurrStoreId +
                    ") and ItemId = " + tItemId + "");
                if (CurrStoreId != DispStoreId)
                {
                    txtStockQty.Text = S_StkQty.ToString("0.00");
                }
                else
                {
                    //here since the storeId is not altered, the Apparent Qty before Saving will be shown (i.e by adding the DC Qty while Saving)
                    txtStockQty.Text = (S_StkQty + Convert.ToDouble(Table.Rows[0]["Qty"])).ToString("0.00");
                }
            }

         
        }

        private void txtQtyAcc_TextChanged(object sender, EventArgs e)
        {
            //Edit_Change();
        }

        private void txtQtyAcc_Leave(object sender, EventArgs e)
        {
            if (txtQtyAcc.Text != "" && txtQtyAcc.Text != " ")
            {
                Edit_Change();
                ValidateForAcc_Rej_Rew_qty();
            }
        }

        private void ValidateForAcc_Rej_Rew_qty()
        {
            Double UnitConvert = General.Retrieve_Double("Select UnitConvert from Item where ItemId = " + Variabl.gGridRowItemId + " ");
            if ((Convert.ToDouble(txtQtyAcc.Text) + Convert.ToDouble(txtQtyRej.Text) + Convert.ToDouble(txtQtyRew.Text)) > Convert.ToDouble(txtStockQty.Text))
            {
                MessageBox.Show(Form.ActiveForm, " Sum Of (Accepted Qty + Rejected Qty + Rework Qty) should not be greater than Stock Qty", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
                //if (Convert.ToDouble(txtQtyAcc.Text) > Convert.ToDouble(txtStockQty.Text))
                //{
                //    //txtQtyAcc.Text = txtStockQty.Text;
                //    //txtQtyRej.Text = "0";
                //    //txtQtyRew.Text = "0";
                //    txtQtyToStock.Text = (Convert.ToDouble(txtQtyAcc.Text) * UnitConvert).ToString("0.00");

                //}
            }
            else if ((Convert.ToDouble(txtQtyAcc.Text) + Convert.ToDouble(txtQtyRej.Text) + Convert.ToDouble(txtQtyRew.Text)) > Convert.ToDouble(txtQtyRecd.Text))
            {
                MessageBox.Show(Form.ActiveForm, " Sum Of (Accepted Qty + Rejected Qty + Rework Qty) should not be greater than Recieved  Qty", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
                //if (Convert.ToDouble(txtQtyAcc.Text) > Convert.ToDouble(txtQtyRecd.Text))
                //{
                //    //txtQtyAcc.Text = txtQtyRecd.Text;
                //    //txtQtyRej.Text = "0";
                //    //txtQtyRew.Text = "0";
                //    txtQtyToStock.Text = (Convert.ToDouble(txtQtyAcc.Text) * UnitConvert).ToString("0.00");

                //}
            }
            txtQtyToStock.Text = (Convert.ToDouble(txtQtyAcc.Text) * UnitConvert).ToString("0.00");
        }

        private void txtQtyRej_Leave(object sender, EventArgs e)
        {
            if (txtQtyRej.Text != "" && txtQtyRej.Text != " ")
            {
                ValidateForAcc_Rej_Rew_qty();
            }
        }

        private void txtQtyRew_Leave(object sender, EventArgs e)
        {
            if (txtQtyRew.Text != "" && txtQtyRew.Text != " ")
            {
                ValidateForAcc_Rej_Rew_qty();
            }
        }

        private void cmbInspectionNo_SelectionChangeCommitted(object sender, EventArgs e)
        {

            DataTable Table = General.Get_DBRec_Details("Select * from PurchaseSub where  InwardInspectionId = " + cmbInspectionNo.SelectedValue + "  and InvId = " +  Variabl.gGRNNo  + " Order by SlNo");
           
            txtItemCode.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Table.Rows[0]["ItemId"] + " ");
            txtItemName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + Table.Rows[0]["ItemId"] + " ");
            ForPartId = Convert.ToInt32(Table.Rows[0]["ForPartId"]);
            //txtPartNo.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + ForPartId + " ");

            txtQtyDN.Text = Convert.ToString(Table.Rows[0]["QtyDN"]);
            txtQtyRecd.Text = Convert.ToString(Table.Rows[0]["QtyDN"]);

            txtBatchNo.Text = Convert.ToString(Table.Rows[0]["BatchNo"]);
            //cmbInspectionNo.SelectedValue = Convert.ToString(Table.Rows[0]["BatchNo"]);
            txtStockQty.Text = Convert.ToString(General.Retrieve_Double("Select Sum(BalQty) from StoreAddSub where Id in (Select Id from StoreAdd where StoreId = " + Variabl.gCurrStoreId + ") and ItemId =  " + Table.Rows[0]["ItemId"] + ""));
            

            txtQtyAcc.Text = General.Retrieve_Double("Select IW.AcceptedQty from Inwardinspection IW where IW.Id =  " + Convert.ToInt32(cmbInspectionNo.SelectedValue) + "").ToString();
            txtQtyRej.Text = General.Retrieve_Double("Select IW.RejectedQty from Inwardinspection IW where IW.Id =  " + Convert.ToInt32(cmbInspectionNo.SelectedValue) + "").ToString();
            txtQtyRew.Text = General.Retrieve_Double("Select IW.ReWorkQty from Inwardinspection IW where IW.Id =  " + Convert.ToInt32(cmbInspectionNo.SelectedValue) + "").ToString();



        }
    }

}
