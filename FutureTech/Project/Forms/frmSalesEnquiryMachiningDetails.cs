using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;


namespace eTrans.Forms
{
    public partial class frmSalesEnquiryMachiningDetails : Form
    {
        frmSalesEnquiryMachiningGridDetails cfFrmSalesEnqiryMachiningGridDetails = new frmSalesEnquiryMachiningGridDetails();
        public frmSalesEnquiryMachiningDetails()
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
           // CalculateCosts();
            General.CloseForm(this);
        }

      

        private void frmSalesEnquiryMachiningDetails_Load(object sender, EventArgs e)
        {
            int i = 0;
            dGridDetails.Refresh();
            dGridDetails.RowCount=0;
            
            DataTable Table = General.Get_DBRec_Details("Select * from EnquirySalesMachiningDetails Where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " Order by SlNo");

            for (i = 0; i < Table.Rows.Count; i++)
            {
                dGridDetails.Rows.Add();

                dGridDetails.Rows[i].Cells["SlNo"].Value = Table.Rows[i]["SlNo"];
                dGridDetails.Rows[i].Cells["MachiningOP"].Value = Table.Rows[i]["MachiningOP"];
                dGridDetails.Rows[i].Cells["FixtureCost"].Value = Table.Rows[i]["FixtureCost"];
                dGridDetails.Rows[i].Cells["ToolingCost"].Value = Table.Rows[i]["ToolingCost"];
                dGridDetails.Rows[i].Cells["MachineType"].Value = Table.Rows[i]["MachinigType"];
                dGridDetails.Rows[i].Cells["OPSetupMin"].Value = Table.Rows[i]["OPSetupMins"];
                dGridDetails.Rows[i].Cells["JobSetupMins"].Value = Table.Rows[i]["JobSetupMins"];
                dGridDetails.Rows[i].Cells["MachiningMins"].Value = Table.Rows[i]["MachiningMins"];
                dGridDetails.Rows[i].Cells["MachiningCost"].Value = Table.Rows[i]["MachiningCost"];
                dGridDetails.Rows[i].Cells["SetupCost"].Value = Table.Rows[i]["SetupCost"];
                dGridDetails.Rows[i].Cells["AddOnCost"].Value = Table.Rows[i]["AddOnCost"];
                dGridDetails.Rows[i].Cells["AddOnCostComment"].Value = Table.Rows[i]["AddOnCostComment"];
                dGridDetails.Rows[i].Cells["TotalCost"].Value = Table.Rows[i]["TotalCost"];
               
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

            cfFrmSalesEnqiryMachiningGridDetails.StartPosition = FormStartPosition.CenterParent;
            cfFrmSalesEnqiryMachiningGridDetails.ShowDialog(this);
            //If Variabl.gSalesEnquiryItemId > 0 Then
            frmSalesEnquiryMachiningDetails_Load(sender, e);


        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            Variabl.gGridAddOrUpdate = true;
             Variabl.gGridRowItemId = Variabl.gSalesEnquiryItemId;
            Variabl.gSalesEnquiryId = Variabl.gSalesEnquiryId;

            cfFrmSalesEnqiryMachiningGridDetails.StartPosition = FormStartPosition.CenterParent;
            //cfFrmSalesEnquiryGridDetails.ShowDialog(Me)
            cfFrmSalesEnqiryMachiningGridDetails.ShowDialog(this);

            frmSalesEnquiryMachiningDetails_Load(sender, e);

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
                General.Insert_Update_Delete("Delete from EnquirySalesMachiningDetails where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                dGridDetails.RowCount = 0;
                frmSalesEnquiryMachiningDetails_Load(sender, e);


            }

        }

        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        //public void CalculateCosts()
        //{

        //    Double totFixtureCost = 0;
        //    Double totToolingCost = 0;
        //    Double totAddOnCost = 0;
        //    Double totMachiningCost = 0;


        //    for (int i = 0; i < dGridDetails.Rows.Count; i++)
        //    {
        //        //Convert.IsDBNull(Table.Rows[0]["AdditionalCost"]) ? "0" : Table.Rows[0]["AdditionalCost"])
        //        if (Convert.IsDBNull((dGridDetails.Rows[i].Cells["FixtureCost"].Value)))
        //        {
        //            dGridDetails.Rows[i].Cells["FixtureCost"].Value = "0";
        //        }
        //        else
        //        {
        //            totFixtureCost = totFixtureCost +  (Convert.ToDouble(dGridDetails.Rows[i].Cells["FixtureCost"].Value));
        //        }
        //        if (Convert.IsDBNull((dGridDetails.Rows[i].Cells["ToolingCost"].Value)))
        //        {
        //            dGridDetails.Rows[i].Cells["ToolingCost"].Value = "0";
        //        }
        //        else
        //        {
        //            totToolingCost = totToolingCost + (Convert.ToDouble(dGridDetails.Rows[i].Cells["ToolingCost"].Value));
        //        }
        //        if (Convert.IsDBNull((dGridDetails.Rows[i].Cells["AddOnCost"].Value)))
        //        {
        //            dGridDetails.Rows[i].Cells["AddOnCost"].Value = "0";
        //        }
        //        else
        //        {
        //            totAddOnCost = totAddOnCost + (Convert.ToDouble(dGridDetails.Rows[i].Cells["AddOnCost"].Value));
        //        }
        //        if (Convert.IsDBNull((dGridDetails.Rows[i].Cells["MachiningCost"].Value)))
        //        {
        //            dGridDetails.Rows[i].Cells["MachiningCost"].Value = "0";
        //        }
        //        else
        //        {
        //            totMachiningCost = totMachiningCost + (Convert.ToDouble(dGridDetails.Rows[i].Cells["MachiningCost"].Value));
        //        }

               

              
               
              
        //    }
          
        //    General.Insert_Update_Delete("Update EnquirySalesSub Set  MachiningCost =  " + totMachiningCost + ", FixtureCost= " + totFixtureCost +
        //    ", ToolingCost =  " + totToolingCost + ",AdditionalCostFromMachining = " + totAddOnCost +
        //    "  WHERE EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gGridRowItemId + "");
            
        //}


       


    }


}
