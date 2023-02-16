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
    
    public partial class frmMfgPOGridDetails : Form
    {
        clsMfgPOGridDetails objMfgPOGridDetails = new clsMfgPOGridDetails();
        public int ItemId { get; set; }
        public int SlNo { get; set; }
        public string Uom { get; set; }
        public double Qty { get; set; }
        public double Rate { get; set; }
        public DateTime DueDate { get; set; }
        public double SGST { get; set; }
        public double CGST { get; set; }
        public double IGST { get; set; }
        public double Amount { get; set; }
        public bool ItemCancel { get; set; }

        public double Size { get; set; }

        public String Color { get; set; }
        public int QuoteId { get; set; }


        //FrmMfgPO mainFrmMfgPO = new FrmMfgPO();
       
       
       
        
        

        public frmMfgPOGridDetails()
        {
            InitializeComponent();
        }

        private void frmMfgPOGridDetails_Load(object sender, EventArgs e)
        {

            ClearFields();
            LoadDefaults();
        }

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

            objMfgPOGridDetails.LoadComboDefaults(cmbUOM, cmbItemCode, cmbItemName, cmbDrawingNo);
            General.Load_Combo(cmbQuote, "Select QuoteId,QuoteNo from Quote Where CustId = " + Variabl.gCustId + " and MfgORlab=true");
          //  objMfgPOGridDetails.Laod_GridDetails(cmbUOM, cmbItemCode, Variabl.gQuotationId);

            txtQty.Text = "0";

            txtUnitPrice.Text = "0";
            txtSGST.Text = "0";
            txtCGST.Text = "0";
            txtIGST.Text = "0";
            txtAmount.Text = "0";
            cmbUOM.Text = "";
            txtDrawingRevNo.Text = "";
            txtPLRevNo.Text = "";
            txtDLRevNo.Text = "";
            txtDModelRevNo.Text = "";
            txtOEMRevNo.Text = "";
            txtPartRevNo.Text = "";

            cmbDrawingNo.Text = "";
            cmbItemName.Text = "";
            cmbItemCode.Text = "";

          
            //  chkItmCancl.Text = "0";
            if (Variabl.gGridAddOrUpdate == true)
            {

                btnAdd.Text = "&Add";
                btnContractReview.Enabled = false;
                txtSlNo.Text = (Variabl.gGridSlNo + 1).ToString();
            }
            else
            {

                //DataTable Table = General.Get_DBRec_Details("Select * from MfgPOSub where POId = " + Variabl.gPOId + " and  SlNo = " + Variabl.gGridSlNo + " ");
                btnAdd.Text = "&Update";
                btnContractReview.Enabled = true;
                txtSlNo.Text = Variabl.gGridSlNo.ToString();

                General.Load_ComboBox_DispNValue("select * from Item where ItemId in (Select ItemId from MfgPOSub where POId=" + Variabl.gPOId + ") ", cmbItemCode, "ItemCode", "ItemId");
                General.Load_ComboBox_DispNValue("select * from Item where ItemId in (Select ItemId from MfgPOSub where POId=" + Variabl.gPOId + ") ", cmbItemName, "ItemName", "ItemId");

                cmbQuote.SelectedValue = QuoteId;
                cmbItemCode.SelectedValue = Variabl.gGridRowItemId;
                cmbItemCode_SelectionChangeCommitted(null, null);
                cmbItemName.SelectedValue = Variabl.gGridRowItemId;

                //cmbQuote.SelectedValue =General.Retrieve_Id("Select QuoteId from MfgPOSub where POId = " + Variabl.gPOId + " and  SlNo = " + Variabl.gGridSlNo + " ");
                

                cmbUOM.Text = Convert.ToString(Uom);
                txtQty.Text = Convert.ToString(Qty);
                dtpDueDate.Text = Convert.ToString(DueDate);
                txtColor.Text = Convert.ToString(Color);
                txtSize.Text = Convert.ToString(Size);
                txtUnitPrice.Text = Convert.ToString(Rate);
                txtSGST.Text = Convert.ToString(SGST);
                txtCGST.Text = Convert.ToString(CGST);
                txtIGST.Text = Convert.ToString(IGST);
                if (ItemCancel == false)
                {
                    chkItmCancl.Checked = false;
                }
                else
                {
                    chkItmCancl.Checked = true;
                }
                
               
                
              

            }



        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (isvalid() == true)
                {



                    if (!string.IsNullOrEmpty(cmbItemCode.Text))
                    {
                        //ItemId = General.Retrieve_Id("Select ItemId from EnquiryItem where ItemCode ='" + cmbItemCode.Text + "'");
                        ItemId = (Convert.ToInt32((cmbItemCode.SelectedValue).ToString()));
                        SGST = Convert.ToDouble(txtSGST.Text);
                        CGST = Convert.ToDouble(txtCGST.Text);
                        IGST = Convert.ToDouble(txtIGST.Text);
                        Qty = Convert.ToDouble(txtQty.Text);
                        Rate = Convert.ToDouble(txtUnitPrice.Text);

                        DueDate = Convert.ToDateTime(dtpDueDate.Text);
                        SlNo = Convert.ToInt32(txtSlNo.Text);
                        Amount = Convert.ToDouble(txtAmount.Text);
                        Uom = (cmbUOM.Text);
                        ItemCancel = (chkItmCancl.Checked == true) ? true : false;
                        Size = Convert.ToDouble(txtSize.Text);
                        Color = txtColor.Text;
                        QuoteId = (Convert.ToInt32((cmbQuote.SelectedValue).ToString()));
                        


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
            if (string.IsNullOrEmpty(cmbQuote.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select QuoteNo.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbQuote.Enabled == true)
                {
                    cmbQuote.Focus();
                }
                return false;
            }

            else if (string.IsNullOrEmpty(cmbItemCode.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Item Code.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbItemCode.Enabled == true)
                {
                    cmbItemCode.Focus();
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
            else if (string.IsNullOrEmpty(txtUnitPrice.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Unit Price .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //if (txtUnitPrice.Enabled == true)
                //{
                //    txtUnitPrice.Focus();
                //}
                return false;
            }
            else
            {
                return true;
            }


        }

        private void FunCalculate()
        {
            try
            {
                if (txtUnitPrice.Text != "" && txtUnitPrice.Text != " " && txtQty.Text != "" && txtQty.Text != " ")
                {
                    if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
                    {
                        decimal tot = 0;
                        decimal SGST = 0;
                        decimal CGST = 0;
                        decimal IGST = 0;
                        decimal SGSTValue;
                        decimal CGSTValue;
                        decimal IGSTValue;
                        // decimal TotalGST;
                        double Qty;
                        double Rate;
                        decimal GSTValue;


                       
                        Qty = Convert.ToDouble(txtQty.Text);
                        Rate = Convert.ToDouble(txtUnitPrice.Text);


                        tot = Convert.ToDecimal(Qty * Rate);
                        SGST = (Convert.ToDecimal(tot) * (Convert.ToDecimal(txtSGST.Text) / 100));
                        CGST = (Convert.ToDecimal(tot) * (Convert.ToDecimal(txtCGST.Text) / 100));
                        IGST = (Convert.ToDecimal(tot) * Convert.ToDecimal(txtIGST.Text) / 100);
                        SGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtSGST.Text)) / 100);
                        CGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtCGST.Text)) / 100);
                        IGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtIGST.Text)) / 100);
                        GSTValue = tot + SGST + CGST + IGST;


                        //tot = tot + SGST + CGST + IGST;
                        //TotalGST = SGST + CGST + IGST;



                        // tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(tot)));
                        GSTValue = Math.Round(GSTValue);
                        txtAmount.Text = GSTValue.ToString("0.00");/// including QTY and RATE and gst
                    }
                }
            }
            catch (Exception ee1)
            {
                MessageBox.Show(ee1.Message);
            }

        }

        private void btnQuit_Click(object sender, EventArgs e)
        {

            General.CloseForm(this);
            ItemId = 0;
        }

        private void txtUnitPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtSGST_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
            {
                if (Convert.ToDecimal(txtSGST.Text) > 0)
                {
                    txtIGST.Text = "0";
                }
            }
        }

        private void txtCGST_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
            {
                if (Convert.ToDecimal(txtSGST.Text) > 0)
                {
                    txtIGST.Text = "0";
                }
            }
        }

        private void txtIGST_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
            {
                if (Convert.ToDecimal(txtIGST.Text) > 0)
                {
                    txtSGST.Text = "0";
                    txtCGST.Text = "0";
                }
            }
        }

        private void txtUnitPrice_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }

 
        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }

        private void txtSGST_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtCGST_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtIGST_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtSize_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

      
        private void cmbDrawingNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbDrawingNo.SelectedIndex >= 0)
            //if (!string.IsNullOrEmpty(cmbDrawingNo.Text) && cmbDrawingNo.SelectedIndex > -1 && cmbDrawingNo.Text != "System.Data.DataRowView")
            {
                DataTable Table;
                if (btnAdd.Text == "&Add")
                {
                    Table = General.Get_DBRec_Details("Select * from EnquiryItem where ItemId ='" + cmbDrawingNo.SelectedValue + "'");
                    txtDrawingRevNo.Text = General.Retrieve_Name("select DrawingRevNo from EnquiryItem where ItemId = " + cmbDrawingNo.SelectedValue + " and DrawingNo = '" + cmbDrawingNo.Text + "' ");

                }
                else
                {
                    Table = General.Get_DBRec_Details("Select * from Item where ItemId =" + cmbDrawingNo.SelectedValue + "");
                    txtDrawingRevNo.Text = General.Retrieve_Name("select DrawingRevNo from Item where ItemId = " + cmbDrawingNo.SelectedValue + " and DrawingNo = '" + cmbDrawingNo.Text + "' ");
                }
                cmbItemCode.Text = Table.Rows[0]["ItemCode"].ToString();
                cmbItemName.Text = Table.Rows[0]["ItemName"].ToString();
                cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();
                if (Variabl.gQuotationId > 0)
                {
                    txtUnitPrice.Text = General.Retrieve_Name("Select Rate from QuoteSub where ItemId=" + cmbItemCode.SelectedValue + " and QuoteId =" + Variabl.gQuotationId + "");
                }
                else if (General.Chk_Rec_Exist("Select NameId from ItemSub where NameId= " + Variabl.gCustId + "") == true)
                {
                    txtUnitPrice.Text = General.Retrieve_Name("Select Rate from ItemSub where ItemId=" + cmbItemCode.SelectedValue + " and NameId =" + Variabl.gCustId + "");
                }

            }
        }

        private void cmbItemCode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbItemCode.SelectedIndex >= 0)
            //if (!string.IsNullOrEmpty(cmbItemCode.Text) && cmbItemCode.SelectedIndex > -1 && cmbItemCode.Text != "System.Data.DataRowView")
            {
                DataTable Table;

                if (btnAdd.Text=="&Add")
                    Table = General.Get_DBRec_Details("Select * from EnquiryItem where ItemId =" + cmbItemCode.SelectedValue + "");
                else
                    Table = General.Get_DBRec_Details("Select * from Item where ItemId =" + cmbItemCode.SelectedValue + "");

                cmbDrawingNo.Text = Table.Rows[0]["DrawingNo"].ToString();

                txtDrawingRevNo .Text = Table.Rows[0]["DrawingRevNo"].ToString();

                txtPartRevNo.Text = Table.Rows[0]["PartRevisionNo"].ToString();

                cmbItemName.Text = Table.Rows[0]["ItemName"].ToString();
                cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();

                txtPLRevNo.Text = General.Retrieve_Name("Select PartlistRevNo from Item where ItemId =" + cmbItemCode.SelectedValue + "  ");
                txtDLRevNo.Text = General.Retrieve_Name("Select DatasheetRevNo from Item where ItemId =" + cmbItemCode.SelectedValue + "  "); 
                txtDModelRevNo.Text = General.Retrieve_Name("Select 3DmodelRevNo from Item where ItemId =" + cmbItemCode.SelectedValue + "  "); 
                txtOEMRevNo.Text = General.Retrieve_Name("Select OEMdrawingRevNo from Item where ItemId =" + cmbItemCode.SelectedValue + "  ");

                if (Convert.ToInt32(cmbQuote.SelectedValue) != 0)
                {
                    txtUnitPrice.Text = General.Retrieve_Name("Select Rate from QuoteSub where ItemId=" + cmbItemCode.SelectedValue + " and QuoteId =" + cmbQuote.SelectedValue + "");
                }
                //if (General.Chk_Rec_Exist("Select NameId from ItemSub where NameId= " + Variabl.gCustId + "") == true)
                //{
                //    txtUnitPrice.Text = General.Retrieve_Name("Select Rate from ItemSub where ItemId=" + cmbItemCode.SelectedValue + " and NameId =" + Variabl.gCustId + "");
                //}

            }
        }

        private void cmbQuote_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Variabl.gCustId > 0)
            {
                //if (Variabl.gQuotationId > 0)
                //{
                    if (General.Chk_Rec_Exist("Select QuoteId from QuoteSub where QuoteId = " + cmbQuote.SelectedValue + "") == true)
                    {
                        General.Load_ComboBox_DispNValue("select * from EnquiryItem where ItemId in (Select ItemId from QuoteSub where QuoteId=" + cmbQuote.SelectedValue + ") ", cmbItemCode, "ItemCode", "ItemId");
                        General.Load_ComboBox_DispNValue("select * from EnquiryItem where ItemId in (Select ItemId from QuoteSub where QuoteId=" + cmbQuote.SelectedValue + ") ", cmbItemName, "ItemName", "ItemId");
                        General.Load_ComboBox_DispNValue("select * from EnquiryItem where ItemId in (Select ItemId from QuoteSub where QuoteId=" + cmbQuote.SelectedValue + ") ", cmbDrawingNo, "DrawingNo", "ItemId");
                    }
                    if (cmbItemCode.Items.Count == 0)
                    {
                        General.Load_ComboBox_DispNValue("select * from EnquiryItem where ItemId in (Select ItemId from QuoteSub where QuoteId=" + cmbQuote.SelectedValue + ") ", cmbItemCode, "ItemCode", "ItemId");
                        General.Load_ComboBox_DispNValue("select * from EnquiryItem where ItemId in (Select ItemId from QuoteSub where QuoteId=" + cmbQuote.SelectedValue + ") ", cmbItemName, "ItemName", "ItemId");
                        General.Load_ComboBox_DispNValue("select * from EnquiryItem where ItemId in (Select ItemId from QuoteSub where QuoteId=" + cmbQuote.SelectedValue + ") ", cmbDrawingNo, "DrawingNo", "ItemId");
                    }

                //}
                //else if (General.Chk_Rec_Exist("Select NameId from ItemSub where NameId= " + Variabl.gCustId + "") == true)
                //{
                //    General.Load_ComboBox_DispNValue("select * from Item where ItemId in (select ItemId from ItemSub where NameId=" + (Variabl.gCustId) + "  and classId=1)", cmbItemName, "ItemName", "ItemId");
                //    General.Load_ComboBox_DispNValue("select * from Item where ItemId in (select ItemId from Itemsub where NameId=" + Variabl.gCustId + " and classId=1)", cmbItemCode, "ItemCode", "ItemId");
                //    General.Load_ComboBox_DispNValue("select * from Item where ItemId in (select ItemId from ItemSub where NameId=" + (Variabl.gCustId) + "  and classId=1)", cmbDrawingNo, "DrawingNo", "ItemId");
                //}

                //else
                //{
                //    General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbItemCode, "ItemCode", "ItemId");
                //    General.Load_ComboBox_DispNValue("select * from Item order by ItemName", cmbItemName, "ItemName", "ItemId");
                //    General.Load_ComboBox_DispNValue("select * from Item order by DrawingNo", cmbDrawingNo, "DrawingNo", "ItemId");

                //}
            }
        }

        private void cmbItemName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnContractReview_Click(object sender, EventArgs e)
        {
            Variabl.gContractReview = "1";  //if you are open MfgPo
            //Variabl.gPOId = txtPOId.Text;

            frmMfgPOContractReview chFrmSalesEnquiryPOContract = new frmMfgPOContractReview();

            chFrmSalesEnquiryPOContract.StartPosition = FormStartPosition.CenterScreen;
            //chFrmContractReview.Show();
            // ReviewButtonFunction();

            chFrmSalesEnquiryPOContract.ShowDialog(this);
        }

//         If Y = 10 Then 'For auto populating 4th column of msflex 'Jagannath
//                itmid = clsobj.Retrieve_Id("SELECT ItemId FROM Item WHERE ItemCode='" & Replace(msflex.TextMatrix(x, 9), "'", "''") & "'")
//                RMId = clsobj.Retrieve_Id("SELECT ItemId FROM Item WHERE ItemCode='" & Replace(msflex.TextMatrix(x, 1), "'", "''") & "'")
//                If clsobj.chk_rec_exst("SELECT weight FROM CompMaster WHERE ItemId=" & itmid & " and RMId= " & RMId) = True Then
//                    tmpunit = clsobj.Retrieve_Name("SELECT weight FROM CompMaster WHERE ItemId=" & itmid)
//                    msflex.TextMatrix(x, 10) = Val(msflex.TextMatrix(x, 2)) * tmpunit
                    
//                    If msflex.TextMatrix(msflex.row, 10) = Val(msflex.TextMatrix(msflex.row, 16)) Then
//'                    If Val(msflex.TextMatrix(X, 8)) > 0 And Val(msflex.TextMatrix(X, 4)) > Val(msflex.TextMatrix(X, 8)) Then
//'                        MsgBox "Qty should not be greater than " & Val(msflex.TextMatrix(msflex.Row, 8)), vbCritical, mdiSSI.msgtxt
//                        msflex.TextMatrix(x, 10) = Val(msflex.TextMatrix(x, 16))
//                    End If
//                Else
//                    msflex.TextMatrix(x, 10) = Val(msflex.TextMatrix(x, 2))
//                End If
//         End If


   

    
    }
}
