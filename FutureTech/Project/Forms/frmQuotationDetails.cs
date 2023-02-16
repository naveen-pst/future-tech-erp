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
    public partial class frmQuotationDetails : Form
    {
        public frmQuotationDetails()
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

        private void frmQuotationDetails_Load(object sender, EventArgs e)
        {
            int i = 0;

            dGridDetails.Refresh();
            dGridDetails.RowCount = 0;
            DataTable Table = General.Get_DBRec_Details("Select * from EnquirySalesSub Where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " and AssemblyId=" + Variabl.gSalesEnquiryAssyId);
            //DataTable tab = General.Get_DBRec_Details("select * from enquirysalessub where EnquiryId =" + Variabl.gSalesEnquiryId + " ");
            for (i = 0; i < Table.Rows.Count; i++)
            {
                {
                    dGridDetails.Rows.Add();       
                    dGridDetails.Rows[i].Cells["RMCost"].Value = Table.Rows[i]["RMCost"].ToString();
                    dGridDetails.Rows[i].Cells["MachiningCost"].Value = Table.Rows[i]["MachiningCost"];
                    dGridDetails.Rows[i].Cells["SpecialProcessCost"].Value = Table.Rows[i]["TotalSpclProcCost"];
                    dGridDetails.Rows[i].Cells["CMMCost"].Value = Table.Rows[i]["CMMCost"];
                    dGridDetails.Rows[i].Cells["InspectionCost"].Value = Table.Rows[i]["InspectionCost"];
                    dGridDetails.Rows[i].Cells["TransportCost"].Value = Table.Rows[i]["TransportCost"];
                    dGridDetails.Rows[i].Cells["PolishAndDeburr"].Value = Table.Rows[i]["DeburrCost"];
               }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Variabl.gSalesEnquiryItemId = 0;
            //Variabl.gRefEnquiryNo = "";
            //Variabl.gSalesEnquiryId = 0;
            //Variabl.gSalesEnquiryAssyId = 0;
            General.CloseForm(this);
        }
    
       
    }
}
