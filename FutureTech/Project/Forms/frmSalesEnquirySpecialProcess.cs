using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
//using System.Windows.Forms;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using Excel = Microsoft.Office.Interop.Excel;
using MySql.Data.MySqlClient;


namespace eTrans.Forms
{
    public partial class frmSalesEnquirySpecialProcess : Form
    {
        frmSalesEnquirySpecialProcessGridDetails cfFrmSalesEnquirySpecialProcessGridDetails = new frmSalesEnquirySpecialProcessGridDetails();

        public frmSalesEnquirySpecialProcess()
        {
            InitializeComponent();
        }

        private void dGridDetails_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex == -1 && e.ColumnIndex == 0)
            {
                e.PaintBackground(e.CellBounds, true);
                e.Graphics.TranslateTransform(e.CellBounds.Left, e.CellBounds.Bottom);
                e.Graphics.RotateTransform(270);
                e.Graphics.DrawString(e.FormattedValue.ToString(), e.CellStyle.Font, Brushes.Black, 5, 5);
                e.Graphics.ResetTransform();
                e.Handled = true;
            }

        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            string SpecialProcessString = "";
            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            {
                if(SpecialProcessString.Length==0)
                    SpecialProcessString=dGridDetails.Rows[i].Cells["ProcessSpecification"].Value.ToString();
                else
                    SpecialProcessString = SpecialProcessString + System.Environment.NewLine + dGridDetails.Rows[i].Cells["ProcessSpecification"].Value.ToString();
            }
            General.Insert_Update_Delete("Update EnquirySalesSub set SpecialProcessDetails='" + SpecialProcessString + "' where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " and AssemblyId=" + Variabl.gSalesEnquiryAssyId);
            this.Close();
        }

        private void frmSalesEnquirySpecialProcess_Load(object sender, EventArgs e)
        {
            int i = 0;
            dGridDetails.Refresh();
            dGridDetails.RowCount = 0;
            //Dim x As Integer = dGridDetails.Rows.Count
            //For i As Integer = 1 To x
            //    dGridDetails.Rows(i - 1).Cells[0].Value = i.ToString()
            //Next
            DataTable Table = General.Get_DBRec_Details("Select * from salesenquiryspecialprocess Where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " and AssemblyId=" + Variabl.gSalesEnquiryAssyId + " Order by SlNo");

            for (i = 0; i < Table.Rows.Count; i++)
            {
                dGridDetails.Rows.Add();

                dGridDetails.Rows[i].Cells["SlNo"].Value = Table.Rows[i]["SlNo"];
                
              //  dGridDetails.Rows[i].Cells["ProcessSlNo"].Value = General.Retrieve_Name("Select ProcessSlNo from SpecialProcess Where SProcessId = " + Table.Rows[i]["SProcessId"]).ToString();
                dGridDetails.Rows[i].Cells["SpecialShortName"].Value = General.Retrieve_Name("Select ProcessName from SpecialProcess Where SProcessid = " + Table.Rows[i]["SProcessId"]).ToString();
                dGridDetails.Rows[i].Cells["ProcessSpecification"].Value = General.Retrieve_Name("Select ProcName from Process Where ProcId = (Select MainProcessId from SpecialProcess Where SProcessid = " + Table.Rows[i]["SProcessId"] + ")").ToString(); //General.Retrieve_Name("Select ProcessSpecification from SpecialProcess Where SProcessId = " + Table.Rows[i]["SProcessId"]).ToString();
                dGridDetails.Rows[i].Cells["ProcessCost"].Value = General.Retrieve_Id("Select ProcessCost from SpecialProcess Where SProcessId = " + Table.Rows[i]["SProcessId"]).ToString();
            //    dGridDetails.Rows[i].Cells["ProcessVendorId"].Value = General.Retrieve_Name("Select VendName from Vendor Where VendId = " + Table.Rows[i]["ProcessVendId"]).ToString();

                
                
                dGridDetails.Rows[i].Cells["AddOnCost"].Value = Table.Rows[i]["AddOnCost"];
                // dGridDetails.Rows[i].Cells["RFQRef"].Value = Table.Rows[i]("JobSetupMins")
                dGridDetails.Rows[i].Cells["VendorQuoteRef"].Value = Table.Rows[i]["ProcessVenQuote"];
                dGridDetails.Rows[i].Cells["AddOnCostComment"].Value = Table.Rows[i]["AddOnCostRem"];
                dGridDetails.Rows[i].Cells["ConsumableDescription"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Table.Rows[i]["ConsumablecDescription"].ToString());
                dGridDetails.Rows[i].Cells["ConsumableUnits"].Value = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId = " + Table.Rows[i]["ConsumablecDescription"]).ToString();
                dGridDetails.Rows[i].Cells["ConsumableQty"].Value = Table.Rows[i]["ConsumableQty"];
                dGridDetails.Rows[i].Cells["ConsumableCost"].Value = Table.Rows[i]["ConsumableCost"];
                dGridDetails.Rows[i].Cells["ConsumableShelfLIfe"].Value = Table.Rows[i]["ConsumableSelfLife"];
                dGridDetails.Rows[i].Cells["TotalSpclProcCost"].Value = Table.Rows[i]["TotalSpclProcCost"]; 
            }

        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            Variabl.gGridAddOrUpdate = true;

            cfFrmSalesEnquirySpecialProcessGridDetails.StartPosition = FormStartPosition.CenterParent;
            //cfFrmSalesEnquiryGridDetails.ShowDialog(Me)
            cfFrmSalesEnquirySpecialProcessGridDetails.ShowDialog(this);
            if (Variabl.gSalesEnquiryItemId > 0)
            {
                frmSalesEnquirySpecialProcess_Load(sender, e);
            }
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


            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());

            Variabl.gGridRowItemId = Variabl.gSalesEnquiryItemId;
            Variabl.gSalesEnquiryId = Variabl.gSalesEnquiryId;

            cfFrmSalesEnquirySpecialProcessGridDetails.StartPosition = FormStartPosition.CenterParent;
            cfFrmSalesEnquirySpecialProcessGridDetails.ShowDialog(this);
            if (Variabl.gSalesEnquiryItemId > 0)
            {
                frmSalesEnquirySpecialProcess_Load(sender, e);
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
                General.Insert_Update_Delete("Delete from SalesEnquirySpecialProcess where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                dGridDetails.RowCount = 0;
                frmSalesEnquirySpecialProcess_Load(sender, e);

            }

        }

        private void dGridDetails_CellContentClick(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {

        }

        
    }
}
