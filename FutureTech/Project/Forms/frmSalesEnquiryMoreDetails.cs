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
    public partial class frmSalesEnquiryMoreDetails : Form
    {

        frmSalesEnquiryGridMoreDetails cfFrmSalesEnquiryGridMoreDetails = new frmSalesEnquiryGridMoreDetails();

        public frmSalesEnquiryMoreDetails()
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
                //dGridDetails.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True
            }

        }


        private void frmSalesEnquiryDetails_Load(object sender, EventArgs e)
        {
            int i = 0;

            dGridDetails.Refresh();
            dGridDetails.RowCount = 0;
            DataTable Table = General.Get_DBRec_Details("Select * from EnquirySalesSub Where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId);
            for (i = 0; i < Table.Rows.Count; i++)
            {
                {
                    dGridDetails.Rows.Add();
                    //If dGridDetails.RowCount >= 0 Then
                    dGridDetails.Rows[i].Cells["RMSizeToBeProcured_L"].Value = Table.Rows[i]["RMSizeToBeProcured_L"];
                    dGridDetails.Rows[i].Cells["RMSizeToBeProcured_W"].Value = Table.Rows[i]["RMSizeToBeProcured_W"];
                    dGridDetails.Rows[i].Cells["RMSizeToBeProcured_T"].Value = Table.Rows[i]["RMSizeToBeProcured_T"];
                    dGridDetails.Rows[i].Cells["GrainDirection"].Value = Table.Rows[i]["GrainDirection"];
                    dGridDetails.Rows[i].Cells["RMType"].Value = Table.Rows[i]["RMType"];
                    dGridDetails.Rows[i].Cells["NestingX"].Value = Table.Rows[i]["NestingX"];
                    dGridDetails.Rows[i].Cells["NestingY"].Value = Table.Rows[i]["NestingY"];
                    dGridDetails.Rows[i].Cells["QtyFromBlock"].Value = Table.Rows[i]["QtyFromBlock"];
                   // dGridDetails.Rows[i].Cells["QtyFromBlock"].Value = Table.Rows[i]["QtyFromBlock"];
                    dGridDetails.Rows[i].Cells["PartEnvelope_L"].Value = Table.Rows[i]["PartEnvelope_L"];
                    dGridDetails.Rows[i].Cells["PartEnvelope_W"].Value = Table.Rows[i]["PartEnvelope_W"];
                    dGridDetails.Rows[i].Cells["PartEnvelope_T"].Value = Table.Rows[i]["PartEnvelope_T"];
                    dGridDetails.Rows[i].Cells["MachiningAllowanceOnRM_L"].Value = Table.Rows[i]["MachiningAllOnRM_L"];
                    dGridDetails.Rows[i].Cells["MachiningAllowanceOnRM_W"].Value = Table.Rows[i]["MachiningAllOnRM_W"];
                    dGridDetails.Rows[i].Cells["MachiningAllowanceOnRM_T"].Value = Table.Rows[i]["MachiningAllOnRM_T"];
                    dGridDetails.Rows[i].Cells["MinimumRequiredRM_L"].Value = Table.Rows[i]["MinimumRequiredRM_L"];
                    dGridDetails.Rows[i].Cells["MinimumRequiredRM_W"].Value = Table.Rows[i]["MinimumRequiredRM_W"];
                    dGridDetails.Rows[i].Cells["MinimumRequiredRM_T"].Value = Table.Rows[i]["MinimumRequiredRM_T"];
                    dGridDetails.Rows[i].Cells["NRC"].Value = Table.Rows[i]["NRC"];
                    dGridDetails.Rows[i].Cells["RMCost"].Value = Table.Rows[i]["RMCost"];
                    dGridDetails.Rows[i].Cells["MachiningCost"].Value = Table.Rows[i]["MachiningCost"];
                    dGridDetails.Rows[i].Cells["SpecialProcessCost"].Value = Table.Rows[i]["TotalSpclProcCost"];
                    dGridDetails.Rows[i].Cells["FixtureCost"].Value = Table.Rows[i]["FixtureCost"];
                    dGridDetails.Rows[i].Cells["FinishingBenchCost"].Value = Table.Rows[i]["FinishingBenchCost"];
                    dGridDetails.Rows[i].Cells["CMMCost"].Value = Table.Rows[i]["CMMCost"];
                    dGridDetails.Rows[i].Cells["InspectionCost"].Value = Table.Rows[i]["InspectionCost"];
                    dGridDetails.Rows[i].Cells["ToolingCost"].Value = Table.Rows[i]["ToolingCost"];
                    dGridDetails.Rows[i].Cells["SeperateNRC"].Value = Table.Rows[i]["SeperateNRC"];
                    dGridDetails.Rows[i].Cells["PLDrawingNotes"].Value = Table.Rows[i]["PL_DrawingNotes"];
                    dGridDetails.Rows[i].Cells["SpecialProcessDetails"].Value = Table.Rows[i]["SpecialProcessDetails"];
                    dGridDetails.Rows[i].Cells["StandardRef"].Value = Table.Rows[i]["StandardRef"];
                    dGridDetails.Rows[i].Cells["PLExistence"].Value = Table.Rows[i]["PLExistence"];
                    dGridDetails.Rows[i].Cells["AdditionalEquipmentRequirement"].Value = Table.Rows[i]["AddnlEquipmentRequirement"];
                    dGridDetails.Rows[i].Cells["AECost"].Value = Table.Rows[i]["AECost"];
                    dGridDetails.Rows[i].Cells["TransportCost"].Value = Table.Rows[i]["TransportCost"];
                    dGridDetails.Rows[i].Cells["DeburrCost"].Value = Table.Rows[i]["DeburrCost"];

                   


                }
            }
            PartEnvolope();
        }

       private void dGridDetails_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
           
            Create_New_Header("Part Envolope", 5, e);
            Create_New_Header("Machining Allowance on RM", 8, e);
            Create_New_Header("Minimum Required RM", 11, e);
            Create_New_Header("RM size to be procured", 14, e);

        }

        private void Create_New_Header(string DispStr, int ColumnIndex, PaintEventArgs e)
        {
            Rectangle r1 = new Rectangle();
            StringFormat format = null;
            r1 = dGridDetails.GetCellDisplayRectangle(ColumnIndex, -1, true);
            r1.X += 1;
            r1.Y += 1;
            r1.Width = r1.Width * 3 - 2;
            r1.Height = Convert.ToInt32(r1.Height / 2.0 - 1);
            e.Graphics.FillRectangle(new SolidBrush(this.dGridDetails.ColumnHeadersDefaultCellStyle.BackColor), r1);
            format = new StringFormat();
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            e.Graphics.DrawString(DispStr, dGridDetails.ColumnHeadersDefaultCellStyle.Font, new SolidBrush(this.dGridDetails.ColumnHeadersDefaultCellStyle.ForeColor), r1, format);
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

            Variabl.gGridRowItemId = Variabl.gSalesEnquiryItemId;
            Variabl.gSalesEnquiryId = Variabl.gSalesEnquiryId; 
            //Variabl.gItemId = 

            cfFrmSalesEnquiryGridMoreDetails.StartPosition = FormStartPosition.CenterParent; 
            cfFrmSalesEnquiryGridMoreDetails.ShowDialog(this);
            //If Variabl.gSalesEnquiryItemId > 0 Then
            frmSalesEnquiryDetails_Load(sender, e);
            //End If
        }


        protected internal void Add_Or_Update_Row_Grid()
        {

            DataTable Table = null;
            int n = 0;

            //Table = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemId = " & cfFrmSalesEnquiryGridMoreDetails.ItemId)
            //If Variabl.gGridAddOrUpdate = True Then
            //    ' Add Values to the new row ...
            //    n = dGridDetails.Rows.Add()
            //    dGridDetails.Rows.Item(n).Cells(3).Value = dGridDetails.Rows.Count
            //Else
            //    n = Variabl.gGridRowIdForUpdate
            //End If

            //dGridDetails.Rows.Item(n).Cells(4).Value = txtEnquiryId.Text
            //dGridDetails.Rows.Item(n).Cells(5).Value = cfFrmSalesEnquiryGridDetails.ItemId
            //dGridDetails.Rows.Item(n).Cells(6).Value = Table.Rows(0)("DrawingNo").ToString()
            //dGridDetails.Rows.Item(n).Cells(7).Value = Table.Rows(0)("ItemCode").ToString()
            //dGridDetails.Rows.Item(n).Cells(8).Value = Table.Rows(0)("ItemName").ToString()
            //dGridDetails.Rows.Item(n).Cells(9).Value = Table.Rows(0)("MeasureUnit").ToString()
            //dGridDetails.Rows.Item(n).Cells(9).Value = Table.Rows(0)("MeasureUnit").ToString()
            //dGridDetails.Rows.Item(n).Cells(10).Value = cfFrmSalesEnquiryGridDetails.YearlyQty
            //dGridDetails.Rows.Item(n).Cells(11).Value = cfFrmSalesEnquiryGridDetails.BatchQty
            //dGridDetails.Rows.Item(n).Cells(12).Value = cfFrmSalesEnquiryGridDetails.PartType
            //dGridDetails.Rows.Item(n).Cells(13).Value = Table.Rows(0)("RawMaterialShape").ToString()
            //dGridDetails.Rows.Item(n).Cells(14).Value = General.Retrieve_ItemCode_On_ItemId(Convert.ToInt32(Table.Rows(0)("RawMaterialId").ToString()))      'General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId =" & Table.Rows(0)("RawMaterialId").ToString())
            //dGridDetails.Rows.Item(n).Cells(15).Value = 0 ' Piece Price
            //dGridDetails.Rows.Item(n).Cells(16).Value = Table.Rows(0)("RawMaterialSize_L").ToString()
            //dGridDetails.Rows.Item(n).Cells(17).Value = Table.Rows(0)("RawMaterialSize_W").ToString()
            //dGridDetails.Rows.Item(n).Cells(18).Value = Table.Rows(0)("RawMaterialSize_T").ToString()
            //dGridDetails.Rows.Item(n).Cells(19).Value = cfFrmSalesEnquiryGridDetails.Feasibility

        }

        private void dGridDetails_DefaultValuesNeeded(object sender, System.Windows.Forms.DataGridViewRowEventArgs e)
        {
            dGridDetails.Rows[0].Cells["FixtureCost"].Value = "0";
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
          
            General.CloseForm(this);
        }

        private void PartEnvolope()
        {
            frmSalesEnquiryGridDetails RefSalesEnquiryGridDetails = new frmSalesEnquiryGridDetails();

            int PartTypeId;
            int PartShapeId;

            PartTypeId = General.Retrieve_Id("Select  PartType from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " ");

            PartShapeId = General.Retrieve_Id("Select  PartFormId from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId + " ");

            //PartTypeId1 = General.Retrieve_Id("Select PartType from PartType where PartType = 'Machined' ");

            //PartFormId1 = General.Retrieve_Id("Select Id from PartShape where PShape = 'Cuboid' ");

            //PartTypeId2 = General.Retrieve_Id("Select Id from PartType where PartType = 'Bought Out' ");

            //PartFormId2 = General.Retrieve_Id("Select Id from PartShape where PShape = 'Cylindar' ");




            // If cmbPartType.SelectedValue = PartTypeId1 Then

            if ((PartTypeId == General.Retrieve_Id("Select Id from PartType where PartType = 'Machined' ")) && PartShapeId == General.Retrieve_Id("Select Id from PartShape where PShape = 'Cuboid' "))
            {
                PartEnvelope_L.HeaderText = "Length";
                PartEnvelope_W.HeaderText = "Width";
                PartEnvelope_T.HeaderText = "Thickness";

                MachiningAllowanceOnRM_L.HeaderText = "Length";
                MachiningAllowanceOnRM_W.HeaderText = "Width";
                MachiningAllowanceOnRM_T.HeaderText = "Thickness";

                MinimumRequiredRM_L.HeaderText = "Length";
                MinimumRequiredRM_W.HeaderText = "Width";
                MinimumRequiredRM_T.HeaderText = "Thickness";

                RMSizeToBeProcured_L.HeaderText = "Length";
                RMSizeToBeProcured_W.HeaderText = "Width";
                RMSizeToBeProcured_T.HeaderText = "Thickness";

               



                //General.Load_ComboBox_DispNValue("Select RM_Type from Rm_Type where PartShape_Id = " & cmbPartForm.SelectedValue & "  Order by PartShape_Id", objSalesEnquiryGridMoreDetails.cmbRMType, "RM_Type", "Id")
            }
            else if ((PartTypeId == General.Retrieve_Id("Select Id from PartType where PartType = 'Machined' "))
             && (PartShapeId == General.Retrieve_Id("Select Id from PartShape where PShape = 'Rectangle' ")))
            {
                PartEnvelope_L.HeaderText = "Length";
                PartEnvelope_W.HeaderText = "Width";
                PartEnvelope_T.HeaderText = "Thickness";

                MachiningAllowanceOnRM_L.HeaderText = "Length";
                MachiningAllowanceOnRM_W.HeaderText = "Width";
                MachiningAllowanceOnRM_T.HeaderText = "Thickness";

                MinimumRequiredRM_L.HeaderText = "Length";
                MinimumRequiredRM_W.HeaderText = "Width";
                MinimumRequiredRM_T.HeaderText = "Thickness";

                RMSizeToBeProcured_L.HeaderText = "Length";
                RMSizeToBeProcured_W.HeaderText = "Width";
                RMSizeToBeProcured_T.HeaderText = "Thickness";






               
            }
            else if ((PartTypeId == General.Retrieve_Id("Select Id from PartType where PartType = 'Machined' "))
                && (PartShapeId == General.Retrieve_Id("Select Id from PartShape where PShape = 'Cylindar' ")))
            {
                PartEnvelope_L.HeaderText = "Length";
                PartEnvelope_W.HeaderText = "OD";
                PartEnvelope_T.HeaderText = "Thickness";

                MachiningAllowanceOnRM_L.HeaderText = "Length";
                MachiningAllowanceOnRM_W.HeaderText = "OD";
                MachiningAllowanceOnRM_T.HeaderText = "Thickness";

                MinimumRequiredRM_L.HeaderText = "Length";
                MinimumRequiredRM_W.HeaderText = "OD";
                MinimumRequiredRM_T.HeaderText = "Thickness";

                RMSizeToBeProcured_L.HeaderText = "Length";
                RMSizeToBeProcured_W.HeaderText = "OD";
                RMSizeToBeProcured_T.HeaderText = "Thickness";

                


            }
            else if ((PartTypeId == General.Retrieve_Id("Select Id from PartType where PartType = 'Machined' "))
                && (PartShapeId == General.Retrieve_Id("Select Id from PartShape where PShape = 'Tube' ")))
            {
                PartEnvelope_L.HeaderText = "Length";
                PartEnvelope_W.HeaderText = "OD";
                PartEnvelope_T.HeaderText = "Thickness";

                MachiningAllowanceOnRM_L.HeaderText = "Length";
                MachiningAllowanceOnRM_W.HeaderText = "OD";
                MachiningAllowanceOnRM_T.HeaderText = "Thickness";
                

                MinimumRequiredRM_L.HeaderText = "Length";
                MinimumRequiredRM_W.HeaderText = "OD";
                MinimumRequiredRM_T.HeaderText = "Thickness";

                RMSizeToBeProcured_L.HeaderText = "Length";
                RMSizeToBeProcured_W.HeaderText = "OD";
                RMSizeToBeProcured_T.HeaderText = "Thickness";
                

            }

            //else if (PartTypeId == General.Retrieve_Id("Select Id from PartType where PartType = 'Bought Out' "))
            //{
            //    txtPartEnvelope_L.Text = "0";
            //    txtPartEnvelope_W.Text = "0";
            //    txtPartEnvelope_T.Text = "0";



            //}

        }
    }
}
