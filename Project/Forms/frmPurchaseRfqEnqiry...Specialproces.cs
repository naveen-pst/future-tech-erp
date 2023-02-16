using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.Windows.Forms;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using Excel = Microsoft.Office.Interop.Excel;
using MySql.Data.MySqlClient;

namespace eTrans.Forms
{
    public partial class frmPurchaseRfqEnqiry : Form
    {
      
        frmPurchaseRfqEnquiryMoreDetails chPurchaseRfqEnquiryMoreDetails = new frmPurchaseRfqEnquiryMoreDetails();
        public frmPurchaseRfqEnqiry()
        {
            InitializeComponent();
        }
        private void dGridDetails_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex == -1 && ((e.ColumnIndex == 3 || e.ColumnIndex == 5 || e.ColumnIndex == 6 || e.ColumnIndex == 7) || (e.ColumnIndex > 14 && e.ColumnIndex < 25)))
            {
                e.PaintBackground(e.CellBounds, true);
                e.Graphics.TranslateTransform(e.CellBounds.Left, e.CellBounds.Bottom);
                e.Graphics.RotateTransform(270);
                e.Graphics.DrawString(e.FormattedValue.ToString(), e.CellStyle.Font, Brushes.Black, 5, 5);
                e.Graphics.ResetTransform();
                e.Handled = true;
              
            }

        }

      
        //private void btnQuit_Click(object sender, EventArgs e)
        //{

        //    this.Close();
        //}
        private void frmPurchaseRfqEnqiry_Load(object sender, EventArgs e)
        {
            int i = 0;
            dGridDetails.Refresh();
            dGridDetails.RowCount = 0;

            DataTable Table = General.Get_DBRec_Details("Select * from purchaserfqspecialproces Where EnquiryId = " + Variabl.gPurchaseRfqEnquiryId + " and ItemId = " + Variabl.gPurchaseRfqEnquiryItemId + " Order by SlNo");
        
            for (i = 0; i < Table.Rows.Count; i++)
            {
                {


                    dGridDetails.Rows.Add();
                    dGridDetails.Rows[i].Cells["SlNo"].Value = Table.Rows[i]["SlNo"];
                    //  dGridDetails.Rows[i].Cells["ProcessSlNo"].Value = General.Retrieve_Name("Select ProcessSlNo from SpecialProcess Where SProcessId = " + Table.Rows[i]["SProcessId"]).ToString();
                    dGridDetails.Rows[i].Cells["SpecialShortName"].Value = General.Retrieve_Name("Select ProcessName from SpecialProcess Where SProcessid = " + Table.Rows[i]["SProcessId"]).ToString();
                    dGridDetails.Rows[i].Cells["ProcessSpecification"].Value = General.Retrieve_Name("Select ProcessSpecification from SpecialProcess Where SProcessId = " + Table.Rows[i]["SProcessId"]).ToString();
                    dGridDetails.Rows[i].Cells["ProcessCost"].Value = General.Retrieve_Id("Select ProcessCost from SpecialProcess Where SProcessId = " + Table.Rows[i]["SProcessId"]).ToString();
                    //dGridDetails.Rows[i].Cells["ProcessVendorId"].Value = General.Retrieve_Name("Select VendName from Vendor Where VendId = " + Table.Rows[i]["ProcessVendorId"]).ToString();
                    dGridDetails.Rows[i].Cells["AddOnCost"].Value = Table.Rows[i]["AddOnCost"];
                    // dGridDetails.Rows[i].Cells["RFQRef"].Value = Table.Rows[i]("JobSetupMins")
                    //dGridDetails.Rows[i].Cells["VendorQuoteRef"].Value = Table.Rows[i]["ProcessVenQuote"];
                    dGridDetails.Rows[i].Cells["AddOnCostComment"].Value = Table.Rows[i]["AddOnCostRem"];
                }

            }
        }
       
        private void btnAddRow_Click(object sender, EventArgs e)
        {
            Variabl.gGridAddOrUpdate = true;

            chPurchaseRfqEnquiryMoreDetails.StartPosition = FormStartPosition.CenterParent;
            //cfFrmSalesEnquiryGridDetails.ShowDialog(Me)
            chPurchaseRfqEnquiryMoreDetails.ShowDialog(this);
              frmPurchaseRfqEnqiry_Load(sender, e);
        }
        private void btnEditRow_Click(object sender, EventArgs e)
        {
            if (dGridDetails.RowCount == 0)
            {
                MessageBox.Show(Form.ActiveForm, " There is no row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            else if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }


            Variabl.gGridAddOrUpdate = false; 
            Variabl.gPGridRowItemId = dGridDetails.CurrentRow.Index;
            Variabl.gPGridSlNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gPGridRowItemId].Cells["SlNo"].Value.ToString());

           //Variabl.gPGridRowItemId = Variabl.gSalesEnquiryItemId;
           // Variabl.gSalesEnquiryId = Variabl.gSalesEnquiryId;

            Variabl.gPGridRowItemId=Variabl.gPurchaseRfqEnquiryItemId;
            //Variabl.gPurchaseEnquiryId=Variabl.gPurchaseEnquiryId;
            chPurchaseRfqEnquiryMoreDetails.StartPosition = FormStartPosition.CenterParent;
            chPurchaseRfqEnquiryMoreDetails.ShowDialog(this);
            if (Variabl.gPurchaseRfqEnquiryItemId > 0)
            {
                frmPurchaseRfqEnqiry_Load(sender, e);
            }
        }
        private void btnDeleteRow_Click(object sender, EventArgs e)
        {

            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {
                General.Insert_Update_Delete("Delete from purchaserfqspecialproces where EnquiryId = " + Variabl.gPurchaseRfqEnquiryId + " and ItemId = " + Variabl.gPurchaseRfqEnquiryItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                dGridDetails.RowCount = 0;
                frmPurchaseRfqEnqiry_Load(sender, e);

            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
       
       }

      

    }
}
