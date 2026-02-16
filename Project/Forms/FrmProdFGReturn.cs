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
    public partial class FrmProdFGReturn : Form
    {
        int User_Value = 0;
        int Screen_Id = 0;

        clsProdFGReturn objFGR = new clsProdFGReturn();
        DataTable ReturnGridDetails = new DataTable();

        public FrmProdFGReturn()
        {
            InitializeComponent();
        }

        private void FrmProdFGReturn_Load(object sender, EventArgs e)
        {
            try
            {
                // Load employees
                objFGR.LoadEmployees(cmbReceivedBy);

                // Set default date
                dtpReturnDate.Value = DateTime.Now;

                // Initialize grids
                InitializeIssueHistoryGrid();
                InitializeReturnGrid();

                // Disable return entry until issue is selected
                grpReturnHeader.Enabled = false;
                dGridReturnDetails.Enabled = false;
                btnSave.Enabled = false;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void InitializeIssueHistoryGrid()
        {
            dgvIssueHistory.Columns.Clear();
            dgvIssueHistory.AutoGenerateColumns = false;

            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.DataPropertyName = "Id";
            colId.HeaderText = "Issue ID";
            colId.Name = "Id";
            colId.Visible = false;
            dgvIssueHistory.Columns.Add(colId);

            DataGridViewTextBoxColumn colIssNo = new DataGridViewTextBoxColumn();
            colIssNo.DataPropertyName = "IssNo";
            colIssNo.HeaderText = "Issue No";
            colIssNo.Name = "IssNo";
            colIssNo.Width = 80;
            dgvIssueHistory.Columns.Add(colIssNo);

            DataGridViewTextBoxColumn colDOI = new DataGridViewTextBoxColumn();
            colDOI.DataPropertyName = "DOI";
            colDOI.HeaderText = "Issue Date";
            colDOI.Name = "DOI";
            colDOI.Width = 100;
            dgvIssueHistory.Columns.Add(colDOI);

            DataGridViewTextBoxColumn colRC = new DataGridViewTextBoxColumn();
            colRC.DataPropertyName = "RouteCardNo";
            colRC.HeaderText = "Route Card";
            colRC.Name = "RouteCardNo";
            colRC.Width = 120;
            dgvIssueHistory.Columns.Add(colRC);

            DataGridViewTextBoxColumn colWO = new DataGridViewTextBoxColumn();
            colWO.DataPropertyName = "WorkOrderNo";
            colWO.HeaderText = "Work Order";
            colWO.Name = "WorkOrderNo";
            colWO.Width = 120;
            dgvIssueHistory.Columns.Add(colWO);

            DataGridViewTextBoxColumn colItemCode = new DataGridViewTextBoxColumn();
            colItemCode.DataPropertyName = "ItemCode";
            colItemCode.HeaderText = "FG Code";
            colItemCode.Name = "ItemCode";
            colItemCode.Width = 100;
            dgvIssueHistory.Columns.Add(colItemCode);

            DataGridViewTextBoxColumn colFG = new DataGridViewTextBoxColumn();
            colFG.DataPropertyName = "ExpectedFG";
            colFG.HeaderText = "Expected FG";
            colFG.Name = "ExpectedFG";
            colFG.Width = 150;
            dgvIssueHistory.Columns.Add(colFG);

            DataGridViewTextBoxColumn colIssued = new DataGridViewTextBoxColumn();
            colIssued.DataPropertyName = "TotalIssued";
            colIssued.HeaderText = "Issued Qty";
            colIssued.Name = "TotalIssued";
            colIssued.Width = 80;
            dgvIssueHistory.Columns.Add(colIssued);

            DataGridViewTextBoxColumn colReturned = new DataGridViewTextBoxColumn();
            colReturned.DataPropertyName = "TotalReturned";
            colReturned.HeaderText = "Returned Qty";
            colReturned.Name = "TotalReturned";
            colReturned.Width = 100;
            dgvIssueHistory.Columns.Add(colReturned);

            DataGridViewTextBoxColumn colBalance = new DataGridViewTextBoxColumn();
            colBalance.DataPropertyName = "Balance";
            colBalance.HeaderText = "Balance";
            colBalance.Name = "Balance";
            colBalance.Width = 80;
            dgvIssueHistory.Columns.Add(colBalance);

            DataGridViewTextBoxColumn colFGItemId = new DataGridViewTextBoxColumn();
            colFGItemId.DataPropertyName = "ExpectedFGItemId";
            colFGItemId.HeaderText = "FG ItemId";
            colFGItemId.Name = "ExpectedFGItemId";
            colFGItemId.Visible = false;
            dgvIssueHistory.Columns.Add(colFGItemId);
        }

        private void InitializeReturnGrid()
        {
            dGridReturnDetails.Rows.Clear();
            dGridReturnDetails.Columns.Clear();

            DataGridViewTextBoxColumn colSlNo = new DataGridViewTextBoxColumn();
            colSlNo.HeaderText = "Sl No";
            colSlNo.Name = "SlNo";
            colSlNo.ReadOnly = true;
            colSlNo.Width = 50;
            dGridReturnDetails.Columns.Add(colSlNo);

            DataGridViewComboBoxColumn colItemType = new DataGridViewComboBoxColumn();
            colItemType.HeaderText = "Item Type";
            colItemType.Name = "ItemType";
            colItemType.Width = 120;
            colItemType.Items.AddRange(new string[] { "Finished Goods", "Unused RM", "Rejection" });
            dGridReturnDetails.Columns.Add(colItemType);

            DataGridViewTextBoxColumn colItemId = new DataGridViewTextBoxColumn();
            colItemId.HeaderText = "ItemId";
            colItemId.Name = "ItemId";
            colItemId.Visible = false;
            dGridReturnDetails.Columns.Add(colItemId);

            DataGridViewTextBoxColumn colItemCode = new DataGridViewTextBoxColumn();
            colItemCode.HeaderText = "Item Code";
            colItemCode.Name = "ItemCode";
            colItemCode.Width = 120;
            dGridReturnDetails.Columns.Add(colItemCode);

            DataGridViewTextBoxColumn colItemName = new DataGridViewTextBoxColumn();
            colItemName.HeaderText = "Item Name";
            colItemName.Name = "ItemName";
            colItemName.ReadOnly = true;
            colItemName.Width = 180;
            dGridReturnDetails.Columns.Add(colItemName);

            DataGridViewTextBoxColumn colUOM = new DataGridViewTextBoxColumn();
            colUOM.HeaderText = "UOM";
            colUOM.Name = "UOM";
            colUOM.ReadOnly = true;
            colUOM.Width = 60;
            dGridReturnDetails.Columns.Add(colUOM);

            DataGridViewTextBoxColumn colReturnQty = new DataGridViewTextBoxColumn();
            colReturnQty.HeaderText = "Return Qty";
            colReturnQty.Name = "ReturnQty";
            colReturnQty.Width = 80;
            dGridReturnDetails.Columns.Add(colReturnQty);

            DataGridViewTextBoxColumn colBatchNo = new DataGridViewTextBoxColumn();
            colBatchNo.HeaderText = "Batch No";
            colBatchNo.Name = "BatchNo";
            colBatchNo.Width = 100;
            dGridReturnDetails.Columns.Add(colBatchNo);

            DataGridViewTextBoxColumn colSerialNo = new DataGridViewTextBoxColumn();
            colSerialNo.HeaderText = "Serial No";
            colSerialNo.Name = "SerialNo";
            colSerialNo.Width = 120;
            dGridReturnDetails.Columns.Add(colSerialNo);

            DataGridViewTextBoxColumn colRemarks = new DataGridViewTextBoxColumn();
            colRemarks.HeaderText = "Remarks";
            colRemarks.Name = "Remarks";
            colRemarks.Width = 150;
            dGridReturnDetails.Columns.Add(colRemarks);

            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.HeaderText = "Id";
            colId.Name = "Id";
            colId.Visible = false;
            dGridReturnDetails.Columns.Add(colId);

            DataGridViewTextBoxColumn colWONo = new DataGridViewTextBoxColumn();
            colWONo.HeaderText = "WO No";
            colWONo.Name = "WONo";
            colWONo.Visible = false;
            dGridReturnDetails.Columns.Add(colWONo);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string routeCardNo = txtSearchRouteCard.Text.Trim();
                string workOrderNo = txtSearchWorkOrder.Text.Trim();

                if (string.IsNullOrEmpty(routeCardNo) && string.IsNullOrEmpty(workOrderNo))
                {
                    MessageBox.Show("Please enter Route Card Number or Work Order Number to search");
                    return;
                }

                DataTable results = objFGR.SearchMaterialIssues(routeCardNo, workOrderNo);
                dgvIssueHistory.DataSource = results;

                if (results.Rows.Count == 0)
                {
                    MessageBox.Show("No pending material issues found for the given criteria");
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void dgvIssueHistory_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                DataGridViewRow row = dgvIssueHistory.Rows[e.RowIndex];

                // Populate header details
                txtOriginalIssueId.Text = row.Cells["Id"].Value.ToString();
                txtRouteCardNo.Text = row.Cells["RouteCardNo"].Value.ToString();
                txtWorkOrderNo.Text = row.Cells["WorkOrderNo"].Value.ToString();
                txtFGItemCode.Text = row.Cells["ItemCode"].Value?.ToString();
                txtFGItemName.Text = row.Cells["ExpectedFG"].Value.ToString();
                txtIssuedQty.Text = row.Cells["TotalIssued"].Value.ToString();
                txtPrevReturnedQty.Text = row.Cells["TotalReturned"].Value.ToString();
                txtBalanceToReturn.Text = row.Cells["Balance"].Value.ToString();

                // Store FG ItemId for later use
                int fgItemId = Convert.ToInt32(row.Cells["ExpectedFGItemId"].Value);
                txtFGItemId.Text = fgItemId.ToString();

                // Generate new return ID and number
                txtReturnId.Text = General.Get_New_Id("StoreAdd", "Id").ToString();
                txtSTNNo.Text = objFGR.GetNextSTNNo(dtpReturnDate.Value);

                // Clear return grid
                dGridReturnDetails.Rows.Clear();

                // Enable return entry
                grpReturnHeader.Enabled = true;
                dGridReturnDetails.Enabled = true;
                btnSave.Enabled = true;
                btnAddReturnRow.Enabled = true;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnAddReturnRow_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtOriginalIssueId.Text))
                {
                    MessageBox.Show("Please select a material issue first");
                    return;
                }

                int rowIndex = dGridReturnDetails.Rows.Add();
                dGridReturnDetails.Rows[rowIndex].Cells["SlNo"].Value = rowIndex + 1;
                dGridReturnDetails.Rows[rowIndex].Cells["Id"].Value = txtReturnId.Text;
                dGridReturnDetails.Rows[rowIndex].Cells["WONo"].Value = txtWorkOrderNo.Text;

                // Default to Finished Goods
                dGridReturnDetails.Rows[rowIndex].Cells["ItemType"].Value = "Finished Goods";
                dGridReturnDetails.Rows[rowIndex].Cells["ItemId"].Value = txtFGItemId.Text;
                dGridReturnDetails.Rows[rowIndex].Cells["ItemCode"].Value = txtFGItemCode.Text;
                dGridReturnDetails.Rows[rowIndex].Cells["ItemName"].Value = txtFGItemName.Text;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void dGridReturnDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == dGridReturnDetails.Columns["ItemType"].Index)
                {
                    string itemType = dGridReturnDetails.Rows[e.RowIndex].Cells["ItemType"].Value?.ToString();

                    if (itemType == "Finished Goods")
                    {
                        // Use the expected FG item
                        dGridReturnDetails.Rows[e.RowIndex].Cells["ItemId"].Value = txtFGItemId.Text;
                        dGridReturnDetails.Rows[e.RowIndex].Cells["ItemCode"].Value = txtFGItemCode.Text;
                        dGridReturnDetails.Rows[e.RowIndex].Cells["ItemName"].Value = txtFGItemName.Text;
                    }
                    else
                    {
                        // Clear for user to enter (Unused RM or Rejection)
                        dGridReturnDetails.Rows[e.RowIndex].Cells["ItemId"].Value = "";
                        dGridReturnDetails.Rows[e.RowIndex].Cells["ItemCode"].Value = "";
                        dGridReturnDetails.Rows[e.RowIndex].Cells["ItemName"].Value = "";
                    }
                }

                if (e.ColumnIndex == dGridReturnDetails.Columns["ItemCode"].Index)
                {
                    string itemCode = dGridReturnDetails.Rows[e.RowIndex].Cells["ItemCode"].Value?.ToString();

                    if (!string.IsNullOrEmpty(itemCode))
                    {
                        // Get item details
                        string query = "SELECT ItemId, ItemName, MeasureUnit FROM Item " +
                                      "WHERE ItemCode = '" + itemCode.Replace("'", "''") + "'";

                        DataTable dt = General.Get_DBRec_Details(query);

                        if (dt.Rows.Count > 0)
                        {
                            dGridReturnDetails.Rows[e.RowIndex].Cells["ItemId"].Value = dt.Rows[0]["ItemId"];
                            dGridReturnDetails.Rows[e.RowIndex].Cells["ItemName"].Value = dt.Rows[0]["ItemName"];
                            dGridReturnDetails.Rows[e.RowIndex].Cells["UOM"].Value = dt.Rows[0]["MeasureUnit"];
                        }
                        else
                        {
                            MessageBox.Show("Item Code not found");
                            dGridReturnDetails.Rows[e.RowIndex].Cells["ItemCode"].Value = "";
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isvalid())
                    return;

                clsVProdFGReturn objV = new clsVProdFGReturn();

                // Populate domain object
                objV.Id = Convert.ToInt32(txtReturnId.Text);
                objV.STNNo = Convert.ToInt32(txtSTNNo.Text);
                objV.ReturnDate = dtpReturnDate.Value;
                objV.RefStoreIssId = Convert.ToInt32(txtOriginalIssueId.Text);
                objV.RouteCardNo = txtRouteCardNo.Text.Trim();
                objV.WorkOrderNo = txtWorkOrderNo.Text.Trim();
                objV.ReceivedBy = Convert.ToInt32(cmbReceivedBy.SelectedValue);
                objV.Remarks = txtReturnRemarks.Text.Trim();
                objV.CompanyId = Variabl.gCompanyId;

                // Get grid data
                ReturnGridDetails = General.Grid_to_Table(dGridReturnDetails);

                // Validate return quantities
                if (!objFGR.ValidateReturnQuantities(objV.RefStoreIssId, ReturnGridDetails))
                    return;

                // Save return
                if (objFGR.SaveFGReturn(objV, btnSave))
                {
                    // Save grid details
                    objFGR.SaveGridFGReturn(ReturnGridDetails, txtReturnId.Text, objV.RefStoreIssId);

                    // Calculate totals and update tracker
                    decimal fgQty = CalculateTotalByType(ReturnGridDetails, "Finished Goods");
                    decimal unusedQty = CalculateTotalByType(ReturnGridDetails, "Unused RM");
                    decimal rejQty = CalculateTotalByType(ReturnGridDetails, "Rejection");

                    objFGR.UpdateReturnTracker(objV.RefStoreIssId, objV.Id, objV.RouteCardNo,
                                               objV.WorkOrderNo, fgQty, unusedQty, rejQty,
                                               objV.ReturnDate);

                    MessageBox.Show("FG Return Saved Successfully");
                    ClearForm();
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private decimal CalculateTotalByType(DataTable tbl, string itemType)
        {
            decimal total = 0;
            foreach (DataRow row in tbl.Rows)
            {
                if (row["ItemType"].ToString() == itemType)
                {
                    total += Convert.ToDecimal(row["ReturnQty"]);
                }
            }
            return total;
        }

        private bool isvalid()
        {
            if (string.IsNullOrEmpty(txtOriginalIssueId.Text))
            {
                MessageBox.Show("Please select a material issue");
                return false;
            }

            if (cmbReceivedBy.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Received By Employee");
                cmbReceivedBy.Focus();
                return false;
            }

            if (dGridReturnDetails.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one return item");
                return false;
            }

            // Validate grid data
            for (int i = 0; i < dGridReturnDetails.Rows.Count; i++)
            {
                if (dGridReturnDetails.Rows[i].Cells["ItemId"].Value == null ||
                    string.IsNullOrEmpty(dGridReturnDetails.Rows[i].Cells["ItemId"].Value.ToString()))
                {
                    MessageBox.Show("Please select item in row " + (i + 1));
                    return false;
                }

                if (dGridReturnDetails.Rows[i].Cells["ReturnQty"].Value == null ||
                    string.IsNullOrEmpty(dGridReturnDetails.Rows[i].Cells["ReturnQty"].Value.ToString()))
                {
                    MessageBox.Show("Please enter return quantity in row " + (i + 1));
                    return false;
                }

                decimal returnQty = Convert.ToDecimal(dGridReturnDetails.Rows[i].Cells["ReturnQty"].Value);
                if (returnQty <= 0)
                {
                    MessageBox.Show("Return quantity must be greater than zero in row " + (i + 1));
                    return false;
                }
            }

            return true;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtSearchRouteCard.Text = "";
            txtSearchWorkOrder.Text = "";
            txtReturnId.Text = "";
            txtSTNNo.Text = "";
            dtpReturnDate.Value = DateTime.Now;
            txtOriginalIssueId.Text = "";
            txtRouteCardNo.Text = "";
            txtWorkOrderNo.Text = "";
            txtFGItemId.Text = "";
            txtFGItemCode.Text = "";
            txtFGItemName.Text = "";
            txtIssuedQty.Text = "";
            txtPrevReturnedQty.Text = "";
            txtBalanceToReturn.Text = "";
            cmbReceivedBy.SelectedIndex = -1;
            txtReturnRemarks.Text = "";
            dGridReturnDetails.Rows.Clear();
            dgvIssueHistory.DataSource = null;

            grpReturnHeader.Enabled = false;
            dGridReturnDetails.Enabled = false;
            btnSave.Enabled = false;
            btnAddReturnRow.Enabled = false;
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
