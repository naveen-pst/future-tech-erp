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
    public partial class frmSalesEnquiryBOMDetails : Form
    {
        frmSalesEnquiryGridDetails cfFrmSalesEnquiryGridDetails = new frmSalesEnquiryGridDetails();
        private DataTable SalesEnqiryBOMDetails = new DataTable();
        
        public frmSalesEnquiryBOMDetails()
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
            Variabl.gSalesEnquiryAssyId = 0;
            Variabl.gSalesEnquiryBOMLevel = 0;
            General.CloseForm(this);
        }

      

        private void frmSalesEnquiryBOMDetails_Load(object sender, EventArgs e)
        {
            int i = 0;
            dGridDetails.Refresh();
            dGridDetails.RowCount=0;

            SalesEnqiryBOMDetails = General.Clear_Grid("EnquirySalesSub", "EnquiryId");
            dGridDetails.DataSource = SalesEnqiryBOMDetails;

            //DataTable Table = General.Get_DBRec_Details("Select * from EnquirySalesAssemblyDef Where AssmblyID = " + Variabl.gSalesEnquiryAssyId + " and CustId =" +Variabl.gSalesEnquiryCustId + " Order by SlNo");

            DataTable Table = General.Get_DBRec_Details("Select EnquiryItem.ItemId,EnquiryItem.DrawingNo,EnquiryItem.ItemCode,EnquiryItem.ItemName,EnquiryItem.Measureunit," +
                //"EnquiryItem.RawMaterialId,EnquiryItem.RawMaterialShape,EnquiryItem.RawMaterialSize_L,EnquiryItem.RawMaterialSize_W,EnquiryItem.RawMaterialSize_T,"+
             "ESS.RMSpec,ESS.PartEnvelope_L,ESS.PartEnvelope_W,ESS.PartEnvelope_T, ESAD.UtilQty" +
             ",ESS.SlNo,ESS.EnquiryId, ESS.YearlyQty,ESS.BatchSize,ESS.PiecePrice,ESS.PartType,ESS.SpecialProcessCount,ESS.FirstYearForecast," +
             "ESS.SecondYearForecast,ESS.ThirdYearForecast,ESS.PartFormId from ((EnquirySalesSub ESS inner join enquirysalesassemblydef ESAD on ESS.ItemId = ESAD.ItemId and ESAD.AssmblyID=" + 
             Variabl.gSalesEnquiryAssyId + " and ESAD.CustId=" + Variabl.gSalesEnquiryCustId + " and ESS.EnquiryId=" + Variabl.gSalesEnquiryId + ") Inner Join EnquiryItem On EnquiryItem.ItemId = ESAD.ItemId)");

            dGridDetails.DataSource = Table;

            dGridAddSlno();
            //for (i = 0; i < Table.Rows.Count; i++)
            //{
            //    dGridDetails.Rows.Add();

            //    dGridDetails.Rows[i].Cells["SlNo"].Value = Table.Rows[i]["SlNo"];
            //    dGridDetails.Rows[i].Cells["MachiningOP"].Value = Table.Rows[i]["MachiningOP"];
            //    dGridDetails.Rows[i].Cells["FixtureCost"].Value = Table.Rows[i]["FixtureCost"];
            //    dGridDetails.Rows[i].Cells["ToolingCost"].Value = Table.Rows[i]["ToolingCost"];
            //    dGridDetails.Rows[i].Cells["MachineType"].Value = Table.Rows[i]["MachinigType"];
            //    dGridDetails.Rows[i].Cells["OPSetupMin"].Value = Table.Rows[i]["OPSetupMins"];
            //    dGridDetails.Rows[i].Cells["JobSetupMins"].Value = Table.Rows[i]["JobSetupMins"];
            //    dGridDetails.Rows[i].Cells["MachiningMins"].Value = Table.Rows[i]["MachiningMins"];
            //    dGridDetails.Rows[i].Cells["MachiningCost"].Value = Table.Rows[i]["MachiningCost"];
            //    dGridDetails.Rows[i].Cells["SetupCost"].Value = Table.Rows[i]["SetupCost"];
            //    dGridDetails.Rows[i].Cells["AddOnCost"].Value = Table.Rows[i]["AddOnCost"];
            //    dGridDetails.Rows[i].Cells["AddOnCostComment"].Value = Table.Rows[i]["AddOnCostComment"];
            //    dGridDetails.Rows[i].Cells["TotalCost"].Value = Table.Rows[i]["TotalCost"];
               
            //}

        }

        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells[4].Value = i.ToString();
                Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[i - 1].Cells[4].Value);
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
            Variabl.gSalesEnquiryItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            Variabl.gYearlyQty = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["YearlyQty"].Value);
            Variabl.gBatchQty = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BatchSize"].Value);
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value);
            Variabl.gSalesEnquiryAssyPartUitlQty = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UtilQty"].Value);
            //Variabl.gFirstYrFC = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BatchSize"].Value);
            //Variabl.gs
            //  Variabl.gPartType = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["PartType"].Value.ToString();
            cfFrmSalesEnquiryGridDetails.StartPosition = FormStartPosition.CenterParent;
            cfFrmSalesEnquiryGridDetails.ShowDialog(this);
            if (cfFrmSalesEnquiryGridDetails.ItemId > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
            }


        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            
            Variabl.gGridAddOrUpdate = true;
            Variabl.gGridRowItemId = Variabl.gSalesEnquiryItemId;

            Variabl.gGridSlNo = (dGridDetails.Rows.Count);
            
            cfFrmSalesEnquiryGridDetails.StartPosition = FormStartPosition.CenterParent;
            //cfFrmSalesEnquiryGridDetails.ShowDialog(Me)
            cfFrmSalesEnquiryGridDetails.ShowDialog(this);
            if (cfFrmSalesEnquiryGridDetails.ItemId > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
            }
            dGridAddSlno();

        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;
            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {
                General.Insert_Update_Delete("Delete from EnquirySalesAssemblyDef where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gGridRowItemId + " and CustId = " + Variabl.gSalesEnquiryCustId);
                General.Insert_Update_Delete("Delete from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gGridRowItemId);
                //frmSalesEnquiryMachiningDetails_Load(sender, e);


            }

        }


        protected internal void Add_Or_Update_Row_Grid(DataTable dGridTable)
        {
            DataTable Table = null;
            // int n;
            DataColumnCollection columns = dGridTable.Columns;
            if (columns.Contains("ItemCode") == false)
            {
                dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("DrawingNo");
                dGridTable.Columns.Add("ItemName");

            }
            Table = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemId = " + cfFrmSalesEnquiryGridDetails.ItemId);
            DataRow dRow;
            if (Variabl.gGridAddOrUpdate == true)
            {
                // Add Values to the new row ...
                dRow = dGridTable.NewRow();
                dRow["SlNo"] = dGridDetails.Rows.Count + 1; //General.Retrieve_Id("select count(distinct(SlNo)) from enquirysalessub where EnquiryId = " + Variabl.gSalesEnquiryId + "  order by SlNo") + 1;
            }
            else
            {
                dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
                dRow["SlNo"] = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value);
            }
            //if (btnAddRow.Enabled == true)
            //{
            //    dRow["SlNo"] = dGridDetails.Rows.Count + 1; //General.Retrieve_Id("select count(distinct(SlNo)) from enquirysalessub where EnquiryId = " + Variabl.gSalesEnquiryId + "  order by SlNo") + 1;
            //}
            //else
            //{
            //    dRow["SlNo"] = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value);
            //}
            //dRow["EnquiryId"] = txtEnquiryId.Text;
            //dRow["SlNo"] = General.Retrieve_Id("select count(distinct(SlNo)) from enquirysalessub where EnquiryId = " + Variabl.gSalesEnquiryId + "  order by SlNo") + 1;
            dRow["ItemId"] = cfFrmSalesEnquiryGridDetails.ItemId;
            dRow["DrawingNo"] = Table.Rows[0]["DrawingNo"].ToString();
            dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            if (columns.Contains("UOM") == false)
            {
                dGridTable.Columns.Add("UOM");
            }
            dRow["UOM"] = cfFrmSalesEnquiryGridDetails.UOM;
            dRow["YearlyQty"] = cfFrmSalesEnquiryGridDetails.YearlyQty;
            dRow["BatchSize"] = cfFrmSalesEnquiryGridDetails.BatchQty;

            //Table.Rows[0]["RawMaterialShape"].ToString() cfFrmSalesEnquiryGridDetails.PartType;
            dRow["PartType"] = cfFrmSalesEnquiryGridDetails.PartType;
            if (columns.Contains("PartTypeName") == false)
            {
                dGridTable.Columns.Add("PartTypeName");
            }
            dRow["PartTypeName"] = General.Retrieve_Name("Select PartType from parttype where Id = " + cfFrmSalesEnquiryGridDetails.PartType + "");

            dRow["PartFormId"] = cfFrmSalesEnquiryGridDetails.PartForm;
            if (columns.Contains("PartForm") == false)
            {
                dGridTable.Columns.Add("PartForm");
            }
            dRow["PartForm"] = General.Retrieve_Name("Select PShape from PartShape where Id = " + cfFrmSalesEnquiryGridDetails.PartForm + "");
            dRow["RMSpec"] = cfFrmSalesEnquiryGridDetails.RMSpec;
            dRow["PartEnvelope_L"] = cfFrmSalesEnquiryGridDetails.L;
            dRow["PartEnvelope_W"] = cfFrmSalesEnquiryGridDetails.W;
            dRow["PartEnvelope_T"] = cfFrmSalesEnquiryGridDetails.T;
            //dRow["Feasibility"] = cfFrmSalesEnquiryGridDetails.Feasibility;
            dRow["FirstYearForecast"] = cfFrmSalesEnquiryGridDetails.FirstYearForeCast;
            dRow["SecondYearForecast"] = cfFrmSalesEnquiryGridDetails.SecondYearForeCast;
            dRow["ThirdYearForecast"] = cfFrmSalesEnquiryGridDetails.ThirdYearForeCast;
            dRow["UtilQty"] = cfFrmSalesEnquiryGridDetails.UtilQty;
            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetails.DataSource = dGridTable;

            General.Insert_Update_Delete("Delete from EnquirySalesSub Where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + dRow["ItemId"] + " and AssemblyId =" + Variabl.gSalesEnquiryAssyId);

            General.Insert_Update_Delete("INSERT INTO EnquirySalesSub (EnquiryId,SlNo,ItemId,YearlyQty,BatchSize,PiecePrice,Feasibility,PartType,PartEnvelope_L,PartEnvelope_T," + 
                "PartEnvelope_W,RMSpec,FirstYearForecast,SecondYearForecast,ThirdYearForecast,PartFormId,IsBOMChild,UtilQty,AssemblyId) VALUES " +
                "(" + Variabl.gSalesEnquiryId + "," + dRow["SlNo"] + "," + dRow["ItemId"] + "," + dRow["YearlyQty"] + "," + dRow["BatchSize"] +
                "," + 0 + "," + false + ",'" + dRow["PartType"] + "'," + dRow["PartEnvelope_L"] +
                "," + dRow["PartEnvelope_T"] + "," + dRow["PartEnvelope_W"] + ",'" + dRow["RMSpec"] + "'," + dRow["FirstYearForecast"] + "," + dRow["SecondYearForecast"] +
                "," + dRow["ThirdYearForecast"] + "," + cfFrmSalesEnquiryGridDetails.PartForm + ", True, " + dRow["UtilQty"] + "," + Variabl.gSalesEnquiryAssyId + ")");
        }



        public void CalculatePiecePrice()
        {
            var i = dGridDetails.SelectedCells[0].RowIndex;
            DataTable Table = null;
            Table = General.Get_DBRec_Details("select * from enquirysalessub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gGridRowItemId + " ");
            //Table.Rows[0]["DrawingNo"].ToString()
            if (Table.Rows.Count > 0)
            {
                if (Convert.ToInt32(Table.Rows[0]["AssemblyId"]) > 0)  //Item is Component
                {
                    Double NestingX = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["NestingX"]) ? "0" : Table.Rows[0]["NestingX"]);
                    Double NestingY = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["NestingY"]) ? "0" : Table.Rows[0]["NestingY"]);
                    Double NRC = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["NRC"]) ? "0" : Table.Rows[0]["NRC"]);
                    Double RMCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["RMCost"]) ? "0" : Table.Rows[0]["RMCost"]);
                    Double MachininCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["MachiningCost"]) ? "0" : Table.Rows[0]["MachiningCost"]);
                    //   Double SpecialProcessCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["SpecialProcessCost"]) ? "0" : Table.Rows[0]["SpecialProcessCost"]);
                    Double FixtureCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["FixtureCost"]) ? "0" : Table.Rows[0]["FixtureCost"]);
                    Double FinishingBenchCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["FinishingBenchCost"]) ? "0" : Table.Rows[0]["FinishingBenchCost"]);
                    Double InspectionCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["InspectionCost"]) ? "0" : Table.Rows[0]["InspectionCost"]);
                    Double CMMCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["CMMCost"]) ? "0" : Table.Rows[0]["CMMCost"]);
                    Double ToolingCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["ToolingCost"]) ? "0" : Table.Rows[0]["ToolingCost"]);
                    Double AdditionalCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["AdditionalCost"]) ? "0" : Table.Rows[0]["AdditionalCost"]);
                    // Double SpecialProcessDetails = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["SpecialProcessDetails"]) ? " " : Table.Rows[0]["SpecialProcessDetails"]);
                    Double YearlyQty = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["YearlyQty"]) ? "0" : Table.Rows[0]["YearlyQty"]);
                    Double TotalSpclProcCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["TotalSpclProcCost"]) ? "0" : Table.Rows[0]["TotalSpclProcCost"]);
                    Double AdditionalCostFromMachining = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["AdditionalCostFromMachining"]) ? "0" : Table.Rows[0]["AdditionalCostFromMachining"]);
                    Double TransportCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["TransportCost"]) ? "0" : Table.Rows[0]["TransportCost"]);
                    Double DeburrCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["DeburrCost"]) ? "0" : Table.Rows[0]["DeburrCost"]);

                    if (Convert.IsDBNull(dGridDetails.Rows[i].Cells["PiecePrice"].Value))
                    {
                        dGridDetails.Rows[i].Cells["PiecePrice"].Value = "0";
                    }

                    double PiecePrice = Convert.ToDouble(dGridDetails.Rows[i].Cells["PiecePrice"].Value);

                    double RMCostAndNesting = (RMCost / (NestingX * NestingY));
                    if (RMCost == 0 && NestingX == 0 && NestingY == 0)
                    {

                        RMCostAndNesting = 0;
                    }

                    double FixtureAndTooling = (FixtureCost + ToolingCost + AdditionalCostFromMachining) / YearlyQty;
                    if (FixtureCost == 0 && ToolingCost == 0 && AdditionalCost == 0)
                    {
                        FixtureAndTooling = 0;
                    }

                    if (NRC > 0)
                    {
                        PiecePrice = (RMCostAndNesting + MachininCost + FinishingBenchCost + TotalSpclProcCost + CMMCost + InspectionCost + AdditionalCost + TransportCost + DeburrCost);
                    }
                    else
                    {
                        PiecePrice = (RMCostAndNesting + MachininCost + FinishingBenchCost + TotalSpclProcCost + CMMCost + InspectionCost + FixtureAndTooling + AdditionalCost + TransportCost + DeburrCost);
                    }

                    dGridDetails.Rows[i].Cells["PiecePrice"].Value = PiecePrice.ToString("0.00");
                    General.Insert_Update_Delete("Update enquirysalessub Set PiecePrice=" + PiecePrice + " where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gGridRowItemId + " ");
                } // end of Item is Component
                else
                {
                    double PiecePrice = General.Retrieve_Double("Select Sum(PiecePrice) from EnquirySalesSub Where EnquiryId = " + Variabl.gSalesEnquiryId + " and AssemblyId = " + Variabl.gSalesEnquiryItemId + " ");
                    dGridDetails.Rows[i].Cells["PiecePrice"].Value = PiecePrice.ToString("0.00");
                    General.Insert_Update_Delete("Update enquirysalessub Set PiecePrice=" + PiecePrice + " where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gGridRowItemId + " ");
                }

            }
        }

        public void CalculateFromMachineOp()
        {
            Double totFixtureCost = 0;
            Double totToolingCost = 0;
            Double totAddOnCost = 0;
            Double totMachiningCost = 0;

            totFixtureCost = General.Retrieve_Double("Select Sum(FixtureCost) from EnquirySalesMachiningDetails where  EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gGridRowItemId + "");
            totToolingCost = General.Retrieve_Double("Select Sum(ToolingCost) from EnquirySalesMachiningDetails where  EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gGridRowItemId + "");
            totAddOnCost = General.Retrieve_Double("Select Sum(AddOnCost) from EnquirySalesMachiningDetails where  EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gSalesEnquiryItemId + "");
            totMachiningCost = General.Retrieve_Double("Select Sum(MachiningCost) from EnquirySalesMachiningDetails where  EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gGridRowItemId + "");

            General.Insert_Update_Delete("Update EnquirySalesSub Set  MachiningCost =  " + totMachiningCost + ", FixtureCost= " + totFixtureCost +
           ", ToolingCost =  " + totToolingCost + ",AdditionalCostFromMachining = " + totAddOnCost + "  WHERE EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gGridRowItemId + "");

        }

        public void CalculateFromSpecialProcess()
        {

            Double totalSpecialProcessCost = 0;
            totalSpecialProcessCost = General.Retrieve_Double("Select Sum(TotalSpclProcCost) from SalesEnquirySpecialProcess where  EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gGridRowItemId + "");
            General.Insert_Update_Delete("Update EnquirySalesSub Set TotalSpclProcCost = " + totalSpecialProcessCost + " WHERE EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gGridRowItemId + "");
        }

        private void frmSalesEnquiryBOMDetails_Activated(object sender, EventArgs e)
        {
            //CalculateFromMachineOp();
            //CalculateFromSpecialProcess();
            //CalculatePiecePrice();
        }

        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Variabl.gSalesEnquiryItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            if (dGridDetails.CurrentCell.ColumnIndex == 0) //To dispaly More Details
            {
                frmSalesEnquiryMoreDetails chFrmSalesEnquiryDetails = new frmSalesEnquiryMoreDetails();
                var i = dGridDetails.SelectedCells[0].RowIndex;
                var r = dGridDetails.Rows[i];
                chFrmSalesEnquiryDetails.StartPosition = FormStartPosition.Manual;
                var rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, false));
                chFrmSalesEnquiryDetails.Location = new Point(rect.Left, rect.Bottom);
                chFrmSalesEnquiryDetails.ShowDialog(this);
                CalculatePiecePrice();
            }
            else if (dGridDetails.CurrentCell.ColumnIndex == 1) // To display Machining Details
            {
                frmSalesEnquiryMachiningDetails chFrmSalesEnquiryDetails = new frmSalesEnquiryMachiningDetails();
                var i = dGridDetails.SelectedCells[0].RowIndex;
                var r = dGridDetails.Rows[i];
                chFrmSalesEnquiryDetails.StartPosition = FormStartPosition.Manual;
                var rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, false));
                chFrmSalesEnquiryDetails.Location = new Point(rect.Left, rect.Bottom);
                chFrmSalesEnquiryDetails.ShowDialog(this);
                CalculateFromMachineOp();
                CalculatePiecePrice();
                //Refresh_Grid();

            }
            else if (dGridDetails.CurrentCell.ColumnIndex == 2) // To display Special Process
            {
                frmSalesEnquirySpecialProcess chFrmSalesEnquiryDetails = new frmSalesEnquirySpecialProcess();
                var i = dGridDetails.SelectedCells[0].RowIndex;
                var r = dGridDetails.Rows[i];
                chFrmSalesEnquiryDetails.StartPosition = FormStartPosition.Manual;
                var rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, false));
                chFrmSalesEnquiryDetails.Location = new Point(rect.Left, rect.Bottom);
                chFrmSalesEnquiryDetails.ShowDialog(this);
                CalculateFromSpecialProcess();
                CalculatePiecePrice();
                // Refresh_Grid();
            }

            else if (dGridDetails.CurrentCell.ColumnIndex == 3) // To display BOM Items
            {
                Variabl.gSalesEnquiryAssyId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
                Variabl.gSalesEnquiryBOMLevel = Variabl.gSalesEnquiryBOMLevel + 1;

                var i = dGridDetails.SelectedCells[0].RowIndex;
                var r = dGridDetails.Rows[i];
                var rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, false));

                frmSalesEnquiryBOMDetails chFrmSalesEnquiryDetails = new frmSalesEnquiryBOMDetails();
                chFrmSalesEnquiryDetails.StartPosition = FormStartPosition.Manual;
                chFrmSalesEnquiryDetails.Location = new Point(rect.Left, rect.Bottom);
                chFrmSalesEnquiryDetails.ShowDialog(this);
                //CalculateFromSpecialProcess();
                CalculatePiecePrice();

            }
        }



       


    }


}
