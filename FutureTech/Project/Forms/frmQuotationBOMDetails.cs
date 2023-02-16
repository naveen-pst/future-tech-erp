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
    public partial class frmQuotationBOMDetails : Form
    {
        public frmQuotationBOMDetails()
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

        private void frmQuotationBOMDetails_Load(object sender, EventArgs e)
        {
            int i = 0;

            dGridDetails.Refresh();
            dGridDetails.RowCount = 0;
            DataTable Table = General.Get_DBRec_Details("Select ESS.ItemId,EI.ItemCode,EI.ItemName,ESS.UtilQty,ESS.PiecePrice from EnquirySalesSub ESS,EnquiryItem EI Where ESS.ItemId=EI.ItemId and ESS.EnquiryId = " + Variabl.gSalesEnquiryId + " and ESS.AssemblyId = " + Variabl.gSalesEnquiryItemId);
            dGridDetails.DataSource = Table;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Variabl.gSalesEnquiryItemId = 0;
            //Variabl.gRefEnquiryNo = "";
            //Variabl.gSalesEnquiryId = 0;
            //Variabl.gSalesEnquiryAssyId = 0;
            General.CloseForm(this);
        }

        private void dGridDetails_CellContentClick(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            Variabl.gSalesEnquiryItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            //Variabl.gRefEnquiryNo = cmbEnqNo.Text;
            //Variabl.gSalesEnquiryId = General.Retrieve_Id("select EnquiryId from enquirysales where EnquiryNo='" + Variabl.gRefEnquiryNo + "'");
            if (dGridDetails.CurrentCell.ColumnIndex == 0) //To dispaly More Details
            {
                frmQuotationDetails chfrmQuotationDetails = new frmQuotationDetails();
                var i = dGridDetails.SelectedCells[0].RowIndex;
                var r = dGridDetails.Rows[i];
                chfrmQuotationDetails.StartPosition = FormStartPosition.Manual;
                var rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, false));
                chfrmQuotationDetails.Location = new Point(rect.Left, rect.Bottom);
                chfrmQuotationDetails.ShowDialog(this);

            }

            if (dGridDetails.CurrentCell.ColumnIndex == 1) //To dispaly BOM Details
            {
                Variabl.gSalesEnquiryAssyId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
                frmQuotationBOMDetails chfrmQuotationBOMDetails = new frmQuotationBOMDetails();
                var i = dGridDetails.SelectedCells[0].RowIndex;
                var r = dGridDetails.Rows[i];
                chfrmQuotationBOMDetails.StartPosition = FormStartPosition.Manual;
                var rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, false));
                chfrmQuotationBOMDetails.Location = new Point(rect.Left, rect.Bottom);
                chfrmQuotationBOMDetails.ShowDialog(this);

            }
        }
    
       
    }
}
