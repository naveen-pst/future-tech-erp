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
    public partial class FrmProdMaterialIssue : Form
    {
        bool new_flag;

        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;

        DataTable MaterialIssueGridDetails = new DataTable();
        clsProdMaterialIssue objMI = new clsProdMaterialIssue();

        public FrmProdMaterialIssue()
        {
            InitializeComponent();
        }

        private enum Enum_SetFormState
        {
            eReset = 0,
            eAdd = 1,
            eSave = 2,
            eEdit = 3,
            eUpdate = 4,
            eBrows = 5,
            eLoad = 6
        }

        public void SetFormState(int eFlag, int User_Value)
        {
            switch (eFlag)
            {
                case 0: //Clear
                    if (User_Value != 4 && (User_Value != 1 && User_Value != 0))
                    {
                        btnAdd.Enabled = true;
                        btnAdd.Text = "&Add";
                    }

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    grpIssueHeader.Enabled = false;
                    dGridMaterialDetails.Enabled = false;
                    break;

                case 1: //Add
                    if (User_Value != 4 && (User_Value != 1 && User_Value != 0))
                    {
                        btnAdd.Enabled = true;
                        btnAdd.Text = "&Save";
                    }

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    grpIssueHeader.Enabled = true;
                    dGridMaterialDetails.Enabled = true;
                    break;

                case 2: //Save
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    grpIssueHeader.Enabled = false;
                    dGridMaterialDetails.Enabled = false;
                    break;

                case 3: //Edit
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    if (User_Value != 3 && (User_Value != 1 && User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Update";
                    }

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    grpIssueHeader.Enabled = true;
                    dGridMaterialDetails.Enabled = true;
                    break;

                case 4: //Update
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    grpIssueHeader.Enabled = false;
                    dGridMaterialDetails.Enabled = false;
                    break;

                case 5: //Browse
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    if (User_Value != 3 && (User_Value != 1 && User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";
                    }

                    btnView.Enabled = false;

                    if (User_Value == 12 || User_Value == 4)
                    {
                        btnDelete.Enabled = true;
                    }

                    btnReset.Enabled = true;
                    grpIssueHeader.Enabled = false;
                    dGridMaterialDetails.Enabled = false;
                    break;

                case 6: //Load
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    grpIssueHeader.Enabled = false;
                    dGridMaterialDetails.Enabled = false;
                    break;
            }
        }

        private void FrmProdMaterialIssue_Load(object sender, EventArgs e)
        {
            try
            {
                // Load defaults
                objMI.LoadExpectedFGItems(cmbExpectedFG);
                objMI.LoadEmployees(cmbIssuedTo);

                // Set default date
                dtpIssueDate.Value = DateTime.Now;

                // Initialize grid
                InitializeGrid();

                // Set initial form state
                SetFormState((int)Enum_SetFormState.eLoad, User_Value);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void InitializeGrid()
        {
            dGridMaterialDetails.Rows.Clear();
            dGridMaterialDetails.Columns.Clear();

            // Add columns
            DataGridViewTextBoxColumn colSlNo = new DataGridViewTextBoxColumn();
            colSlNo.HeaderText = "Sl No";
            colSlNo.Name = "SlNo";
            colSlNo.ReadOnly = true;
            colSlNo.Width = 50;
            dGridMaterialDetails.Columns.Add(colSlNo);

            DataGridViewTextBoxColumn colItemId = new DataGridViewTextBoxColumn();
            colItemId.HeaderText = "ItemId";
            colItemId.Name = "ItemId";
            colItemId.Visible = false;
            dGridMaterialDetails.Columns.Add(colItemId);

            DataGridViewTextBoxColumn colItemCode = new DataGridViewTextBoxColumn();
            colItemCode.HeaderText = "Item Code";
            colItemCode.Name = "ItemCode";
            colItemCode.Width = 120;
            dGridMaterialDetails.Columns.Add(colItemCode);

            DataGridViewTextBoxColumn colItemName = new DataGridViewTextBoxColumn();
            colItemName.HeaderText = "Item Name";
            colItemName.Name = "ItemName";
            colItemName.ReadOnly = true;
            colItemName.Width = 200;
            dGridMaterialDetails.Columns.Add(colItemName);

            DataGridViewTextBoxColumn colUOM = new DataGridViewTextBoxColumn();
            colUOM.HeaderText = "UOM";
            colUOM.Name = "UOM";
            colUOM.ReadOnly = true;
            colUOM.Width = 60;
            dGridMaterialDetails.Columns.Add(colUOM);

            DataGridViewTextBoxColumn colBalQty = new DataGridViewTextBoxColumn();
            colBalQty.HeaderText = "Bal Qty";
            colBalQty.Name = "BalQty";
            colBalQty.ReadOnly = true;
            colBalQty.Width = 80;
            dGridMaterialDetails.Columns.Add(colBalQty);

            DataGridViewTextBoxColumn colIssueQty = new DataGridViewTextBoxColumn();
            colIssueQty.HeaderText = "Issue Qty";
            colIssueQty.Name = "IssQty";
            colIssueQty.Width = 80;
            dGridMaterialDetails.Columns.Add(colIssueQty);

            DataGridViewTextBoxColumn colBatchNo = new DataGridViewTextBoxColumn();
            colBatchNo.HeaderText = "Batch No";
            colBatchNo.Name = "BatchNo";
            colBatchNo.Width = 100;
            dGridMaterialDetails.Columns.Add(colBatchNo);

            DataGridViewTextBoxColumn colWONo = new DataGridViewTextBoxColumn();
            colWONo.HeaderText = "WO No";
            colWONo.Name = "WONo";
            colWONo.Width = 100;
            dGridMaterialDetails.Columns.Add(colWONo);

            DataGridViewTextBoxColumn colRemarks = new DataGridViewTextBoxColumn();
            colRemarks.HeaderText = "Remarks";
            colRemarks.Name = "Remarks";
            colRemarks.Width = 150;
            dGridMaterialDetails.Columns.Add(colRemarks);

            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.HeaderText = "Id";
            colId.Name = "Id";
            colId.Visible = false;
            dGridMaterialDetails.Columns.Add(colId);
        }

        private void btnAutoGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                txtRouteCardNo.Text = objMI.GenerateRouteCardNo(dtpIssueDate.Value);
                txtWorkOrderNo.Text = objMI.GenerateWorkOrderNo(dtpIssueDate.Value);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void chkManualOverride_CheckedChanged(object sender, EventArgs e)
        {
            txtRouteCardNo.ReadOnly = !chkManualOverride.Checked;
            txtWorkOrderNo.ReadOnly = !chkManualOverride.Checked;

            if (!chkManualOverride.Checked)
            {
                txtRouteCardNo.BackColor = SystemColors.Control;
                txtWorkOrderNo.BackColor = SystemColors.Control;
            }
            else
            {
                txtRouteCardNo.BackColor = SystemColors.Window;
                txtWorkOrderNo.BackColor = SystemColors.Window;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnAdd.Text == "&Add")
                {
                    txtIssueId.Text = General.Get_New_Id("StoreIss", "Id").ToString();
                    txtIssueNo.Text = objMI.GetNextIssueNo(dtpIssueDate.Value);

                    // Auto-generate RC/WO by default
                    btnAutoGenerate.PerformClick();

                    // Clear grid
                    dGridMaterialDetails.Rows.Clear();

                    SetFormState((int)Enum_SetFormState.eAdd, User_Value);
                    new_flag = true;
                }
                else // &Save
                {
                    funSave();
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void funSave()
        {
            MySqlConnection connection = null;
            MySqlTransaction transaction = null;

            try
            {
                string action = btnAdd.Text == "&Save" ? "CREATE" : "UPDATE";

                // Server-side permission check (prevent UI bypass)
                if (User_Value == 0 || User_Value == 1)
                {
                    MessageBox.Show("You do not have permission to save material issues");
                    return;
                }

                // Validate CompanyId (prevent multi-tenant data leakage)
                if (Variabl.gCompanyId <= 0)
                {
                    MessageBox.Show("Invalid Company ID. Please log in again.");
                    return;
                }

                if (!isvalid())
                    return;

                clsVProdMaterialIssue objV = new clsVProdMaterialIssue();

                // Populate domain object
                objV.Id = Convert.ToInt32(txtIssueId.Text);
                objV.IssueNo = txtIssueNo.Text.Trim();
                objV.IssueDate = dtpIssueDate.Value;
                objV.RouteCardNo = txtRouteCardNo.Text.Trim();
                objV.WorkOrderNo = txtWorkOrderNo.Text.Trim();
                objV.IssueType = chkManualOverride.Checked ? 2 : 1;
                objV.ExpectedFGItemId = Convert.ToInt32(cmbExpectedFG.SelectedValue);
                objV.ExpectedFGQty = string.IsNullOrEmpty(txtExpectedFGQty.Text) ? 0 : Convert.ToDecimal(txtExpectedFGQty.Text);
                objV.IssuedTo = Convert.ToInt32(cmbIssuedTo.SelectedValue);
                objV.Remarks = txtRemarks.Text.Trim();
                objV.CompanyId = Variabl.gCompanyId;

                // Get grid data
                MaterialIssueGridDetails = General.Grid_to_Table(dGridMaterialDetails);
                NoOfItems = MaterialIssueGridDetails.Rows.Count;

                // Validate stock availability BEFORE starting transaction
                if (!objMI.ValidateStockAvailability(MaterialIssueGridDetails))
                {
                    return;
                }

                // ==========================================
                // BEGIN TRANSACTION
                // ==========================================
                // BUG FIX: Reuse existing connection from pool instead of creating new one with hardcoded credentials
                connection = ModConnection.GeneraloCon;
                transaction = connection.BeginTransaction();

                try
                {
                    // Step 1: Save header
                    if (!objMI.SaveMaterialIssueWithTransaction(objV, NoOfItems, btnAdd, transaction))
                    {
                        throw new Exception("Failed to save material issue header");
                    }

                    // Step 2: Save grid details
                    objMI.SaveGridMaterialIssueWithTransaction(MaterialIssueGridDetails, txtIssueId.Text, transaction);

                    // Step 3: Update stock
                    objMI.UpdateStockForMaterialIssueWithTransaction(MaterialIssueGridDetails, txtIssueId.Text, transaction);

                    // All steps succeeded - COMMIT
                    transaction.Commit();

                    MessageBox.Show("Material Issue Saved Successfully");
                    SetFormState((int)Enum_SetFormState.eSave, User_Value);
                    ClearForm();
                }
                catch (Exception transEx)
                {
                    // Any step failed - ROLLBACK
                    transaction.Rollback();
                    MessageBox.Show("Save failed: " + transEx.Message + "\n\nAll changes have been rolled back.");
                }
                finally
                {
                    // BUG FIX: Don't close/dispose shared connection (ModConnection.GeneraloCon)
                    // Only dispose the transaction object
                    if (transaction != null)
                    {
                        transaction.Dispose();
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show("Error: " + ee.Message);
            }
        }

        private bool isvalid()
        {
            // Validate Issue Date
            if (dtpIssueDate.Value > DateTime.Now)
            {
                MessageBox.Show("Issue Date cannot be in the future.\n\nCurrent Date: " + DateTime.Now.ToString("yyyy-MM-dd"),
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpIssueDate.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtRouteCardNo.Text.Trim()))
            {
                MessageBox.Show("Route Card Number is required.\n\nRoute Card Number identifies this production order and must be unique.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRouteCardNo.Focus();
                return false;
            }

            // Validate RouteCard length (prevent database truncation)
            if (txtRouteCardNo.Text.Trim().Length > 50)
            {
                MessageBox.Show("Route Card Number is too long (maximum 50 characters).\n\nCurrent length: " + txtRouteCardNo.Text.Trim().Length,
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRouteCardNo.Focus();
                return false;
            }

            // Validate RouteCard format (alphanumeric with hyphens/slashes allowed)
            if (!string.IsNullOrEmpty(txtRouteCardNo.Text.Trim()))
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(txtRouteCardNo.Text.Trim(), @"^[A-Za-z0-9\-\/]+$"))
                {
                    MessageBox.Show("Route Card Number contains invalid characters.\n\nOnly letters, numbers, hyphens (-) and slashes (/) are allowed.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtRouteCardNo.Focus();
                    return false;
                }
            }

            if (string.IsNullOrEmpty(txtWorkOrderNo.Text.Trim()))
            {
                MessageBox.Show("Work Order Number is required.\n\nWork Order Number tracks this production job and must be unique.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtWorkOrderNo.Focus();
                return false;
            }

            // Validate WorkOrder length (prevent database truncation)
            if (txtWorkOrderNo.Text.Trim().Length > 50)
            {
                MessageBox.Show("Work Order Number is too long (maximum 50 characters).\n\nCurrent length: " + txtWorkOrderNo.Text.Trim().Length,
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtWorkOrderNo.Focus();
                return false;
            }

            // Validate WorkOrder format (alphanumeric with hyphens/slashes allowed)
            if (!string.IsNullOrEmpty(txtWorkOrderNo.Text.Trim()))
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(txtWorkOrderNo.Text.Trim(), @"^[A-Za-z0-9\-\/]+$"))
                {
                    MessageBox.Show("Work Order Number contains invalid characters.\n\nOnly letters, numbers, hyphens (-) and slashes (/) are allowed.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtWorkOrderNo.Focus();
                    return false;
                }
            }

            if (cmbExpectedFG.SelectedIndex == -1)
            {
                MessageBox.Show("Expected Finished Goods item must be selected.\n\nThis indicates what product will be manufactured from these materials.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbExpectedFG.Focus();
                return false;
            }

            if (!string.IsNullOrEmpty(txtExpectedFGQty.Text.Trim()))
            {
                decimal expectedQty;
                if (!decimal.TryParse(txtExpectedFGQty.Text.Trim(), out expectedQty))
                {
                    MessageBox.Show("Expected FG Quantity must be a valid number");
                    txtExpectedFGQty.Focus();
                    return false;
                }
                if (expectedQty <= 0)
                {
                    MessageBox.Show("Expected FG Quantity must be greater than zero");
                    txtExpectedFGQty.Focus();
                    return false;
                }
            }

            if (cmbIssuedTo.SelectedIndex == -1)
            {
                MessageBox.Show("Employee receiving materials must be selected.\n\nThis tracks who is responsible for these materials.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbIssuedTo.Focus();
                return false;
            }

            // Validate Remarks length (prevent database truncation)
            if (txtRemarks.Text.Trim().Length > 100)
            {
                MessageBox.Show("Remarks is too long (maximum 100 characters).\n\nCurrent length: " + txtRemarks.Text.Trim().Length,
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRemarks.Focus();
                return false;
            }

            if (dGridMaterialDetails.Rows.Count == 0)
            {
                MessageBox.Show("At least one material item must be added.\n\nUse the grid below to add items to be issued for production.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate grid data
            for (int i = 0; i < dGridMaterialDetails.Rows.Count; i++)
            {
                if (dGridMaterialDetails.Rows[i].Cells["ItemId"].Value == null ||
                    string.IsNullOrEmpty(dGridMaterialDetails.Rows[i].Cells["ItemId"].Value.ToString()))
                {
                    MessageBox.Show("Item must be selected in row " + (i + 1) + ".\n\nEach row must have an item selected from the item master.",
                        "Grid Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (dGridMaterialDetails.Rows[i].Cells["IssQty"].Value == null ||
                    string.IsNullOrEmpty(dGridMaterialDetails.Rows[i].Cells["IssQty"].Value.ToString()))
                {
                    MessageBox.Show("Issue quantity is required in row " + (i + 1) + ".\n\nEnter the quantity of this item to be issued.",
                        "Grid Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                decimal issQty = Convert.ToDecimal(dGridMaterialDetails.Rows[i].Cells["IssQty"].Value);
                if (issQty <= 0)
                {
                    MessageBox.Show("Issue quantity must be greater than zero in row " + (i + 1) + ".\n\nCurrent value: " + issQty,
                        "Grid Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            // Check for duplicate ItemIds
            for (int i = 0; i < dGridMaterialDetails.Rows.Count; i++)
            {
                int itemId = Convert.ToInt32(dGridMaterialDetails.Rows[i].Cells["ItemId"].Value);
                string itemCode = dGridMaterialDetails.Rows[i].Cells["ItemCode"].Value.ToString();

                for (int j = i + 1; j < dGridMaterialDetails.Rows.Count; j++)
                {
                    int compareItemId = Convert.ToInt32(dGridMaterialDetails.Rows[j].Cells["ItemId"].Value);
                    if (itemId == compareItemId)
                    {
                        MessageBox.Show("Duplicate item detected!\n\n" +
                            "Item: " + itemCode + "\n" +
                            "Found in rows: " + (i + 1) + " and " + (j + 1) + "\n\n" +
                            "Each item can only be issued once per material issue.\n" +
                            "If you need to issue different quantities, combine them into one row.",
                            "Duplicate Item Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }

            // Check for duplicate RouteCard number (only when adding new record)
            // Feature 6: Exclude soft-deleted records (allows reuse of deleted RC numbers)
            if (btnAdd.Text == "&Save" && !string.IsNullOrEmpty(txtRouteCardNo.Text.Trim()))
            {
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM StoreIss WHERE RouteCardNo=@RouteCardNo AND TI=6 AND (IsDeleted IS NULL OR IsDeleted=0)",
                    ModConnection.GeneraloCon);
                cmd.Parameters.AddWithValue("@RouteCardNo", txtRouteCardNo.Text.Trim());

                object result = cmd.ExecuteScalar();
                int count = result != null ? Convert.ToInt32(result) : 0;

                if (count > 0)
                {
                    MessageBox.Show("Route Card Number '" + txtRouteCardNo.Text.Trim() + "' already exists. Please use a unique Route Card Number.");
                    txtRouteCardNo.Focus();
                    return false;
                }
            }

            // Check for duplicate Work Order number (only when adding new record)
            // Feature 6: Exclude soft-deleted records (allows reuse of deleted WO numbers)
            if (btnAdd.Text == "&Save" && !string.IsNullOrEmpty(txtWorkOrderNo.Text.Trim()))
            {
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM StoreIss WHERE WorkOrderNo=@WorkOrderNo AND TI=6 AND (IsDeleted IS NULL OR IsDeleted=0)",
                    ModConnection.GeneraloCon);
                cmd.Parameters.AddWithValue("@WorkOrderNo", txtWorkOrderNo.Text.Trim());

                object result = cmd.ExecuteScalar();
                int count = result != null ? Convert.ToInt32(result) : 0;

                if (count > 0)
                {
                    MessageBox.Show("Work Order Number '" + txtWorkOrderNo.Text.Trim() + "' already exists. Please use a unique Work Order Number.");
                    txtWorkOrderNo.Focus();
                    return false;
                }
            }

            return true;
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            try
            {
                int rowIndex = dGridMaterialDetails.Rows.Add();
                dGridMaterialDetails.Rows[rowIndex].Cells["SlNo"].Value = rowIndex + 1;
                dGridMaterialDetails.Rows[rowIndex].Cells["Id"].Value = txtIssueId.Text;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void dGridMaterialDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == dGridMaterialDetails.Columns["ItemCode"].Index)
                {
                    string itemCode = dGridMaterialDetails.Rows[e.RowIndex].Cells["ItemCode"].Value?.ToString();

                    if (!string.IsNullOrEmpty(itemCode))
                    {
                        // Get item details
                        string query = "SELECT I.ItemId, I.ItemName, I.MeasureUnit, COALESCE(SUM(SA.BalQty), 0) as BalQty " +
                                      "FROM Item I " +
                                      "LEFT JOIN StoreAddSub SA ON I.ItemId = SA.ItemId " +
                                      "WHERE I.ItemCode = '" + itemCode.Replace("'", "''") + "' " +
                                      "GROUP BY I.ItemId";

                        DataTable dt = General.Get_DBRec_Details(query);

                        if (dt.Rows.Count > 0)
                        {
                            dGridMaterialDetails.Rows[e.RowIndex].Cells["ItemId"].Value = dt.Rows[0]["ItemId"];
                            dGridMaterialDetails.Rows[e.RowIndex].Cells["ItemName"].Value = dt.Rows[0]["ItemName"];
                            dGridMaterialDetails.Rows[e.RowIndex].Cells["UOM"].Value = dt.Rows[0]["MeasureUnit"];
                            dGridMaterialDetails.Rows[e.RowIndex].Cells["BalQty"].Value = dt.Rows[0]["BalQty"];
                        }
                        else
                        {
                            MessageBox.Show("Item Code not found");
                            dGridMaterialDetails.Rows[e.RowIndex].Cells["ItemCode"].Value = "";
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnEdit.Text == "&Edit")
                {
                    SetFormState((int)Enum_SetFormState.eEdit, User_Value);
                }
                else // &Update
                {
                    funSave();
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                if (objMI.CountMaterialIssues())
                {
                    frmViewMaterialIssues viewForm = new frmViewMaterialIssues();
                    viewForm.ShowDialog();

                    if (!string.IsNullOrEmpty(viewForm.SelectedId))
                    {
                        LoadIssueDetails(viewForm.SelectedId);
                        SetFormState((int)Enum_SetFormState.eBrows, User_Value);
                    }
                }
                else
                {
                    MessageBox.Show("No records found");
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void LoadIssueDetails(string issueId)
        {
            try
            {
                // Load header
                clsVProdMaterialIssue objV = objMI.GetMaterialIssue(issueId);

                txtIssueId.Text = objV.Id.ToString();
                txtIssueNo.Text = objV.IssueNo;
                dtpIssueDate.Value = objV.IssueDate;
                txtRouteCardNo.Text = objV.RouteCardNo;
                txtWorkOrderNo.Text = objV.WorkOrderNo;
                chkManualOverride.Checked = (objV.IssueType == 2);
                cmbExpectedFG.SelectedValue = objV.ExpectedFGItemId;
                txtExpectedFGQty.Text = objV.ExpectedFGQty.ToString();
                cmbIssuedTo.SelectedValue = objV.IssuedTo;
                txtRemarks.Text = objV.Remarks;

                // Load grid
                DataTable gridData = objMI.GetGridMaterialIssue(issueId);
                dGridMaterialDetails.Rows.Clear();

                for (int i = 0; i < gridData.Rows.Count; i++)
                {
                    int rowIndex = dGridMaterialDetails.Rows.Add();
                    dGridMaterialDetails.Rows[rowIndex].Cells["SlNo"].Value = gridData.Rows[i]["SlNo"];
                    dGridMaterialDetails.Rows[rowIndex].Cells["Id"].Value = gridData.Rows[i]["Id"];
                    dGridMaterialDetails.Rows[rowIndex].Cells["ItemId"].Value = gridData.Rows[i]["ItemId"];
                    dGridMaterialDetails.Rows[rowIndex].Cells["ItemCode"].Value = gridData.Rows[i]["ItemCode"];
                    dGridMaterialDetails.Rows[rowIndex].Cells["ItemName"].Value = gridData.Rows[i]["ItemName"];
                    dGridMaterialDetails.Rows[rowIndex].Cells["UOM"].Value = gridData.Rows[i]["UOM"];
                    dGridMaterialDetails.Rows[rowIndex].Cells["IssQty"].Value = gridData.Rows[i]["IssQty"];
                    dGridMaterialDetails.Rows[rowIndex].Cells["BatchNo"].Value = gridData.Rows[i]["BatchNo"];
                    dGridMaterialDetails.Rows[rowIndex].Cells["WONo"].Value = gridData.Rows[i]["WONo"];
                    dGridMaterialDetails.Rows[rowIndex].Cells["Remarks"].Value = gridData.Rows[i]["Remarks"];
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // Server-side permission check (prevent UI bypass)
                if (User_Value == 0 || User_Value == 1 || User_Value == 3)
                {
                    MessageBox.Show("You do not have permission to delete material issues");
                    return;
                }

                if (string.IsNullOrEmpty(txtIssueId.Text))
                {
                    MessageBox.Show("Please select a record to delete");
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this Material Issue?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Call transaction-aware delete (will create its own transaction)
                    objMI.ReverseStockForMaterialIssueWithTransaction(txtIssueId.Text, null);
                    ClearForm();
                    SetFormState((int)Enum_SetFormState.eReset, User_Value);
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show("Delete failed: " + ee.Message);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ClearForm();
            SetFormState((int)Enum_SetFormState.eReset, User_Value);
        }

        private void ClearForm()
        {
            txtIssueId.Text = "";
            txtIssueNo.Text = "";
            dtpIssueDate.Value = DateTime.Now;
            txtRouteCardNo.Text = "";
            txtWorkOrderNo.Text = "";
            chkManualOverride.Checked = false;
            cmbExpectedFG.SelectedIndex = -1;
            txtExpectedFGQty.Text = "";
            cmbIssuedTo.SelectedIndex = -1;
            txtRemarks.Text = "";
            dGridMaterialDetails.Rows.Clear();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

    // View form for browsing material issues
    public partial class frmViewMaterialIssues : Form
    {
        public string SelectedId = "";

        public frmViewMaterialIssues()
        {
            InitializeComponent();
        }

        private void frmViewMaterialIssues_Load(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT Id, IssNo as [Issue No], DOI as [Issue Date], " +
                              "RouteCardNo as [Route Card], WorkOrderNo as [Work Order] " +
                              "FROM StoreIss WHERE TI=6 AND CompanyId=" + Variabl.gCompanyId + " " +
                              "ORDER BY DOI DESC";
                General.Get_DBRec_BindGrid(dgvIssues, query);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void dgvIssues_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SelectedId = dgvIssues.Rows[e.RowIndex].Cells["Id"].Value.ToString();
                this.Close();
            }
        }

        private void InitializeComponent()
        {
            this.dgvIssues = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIssues)).BeginInit();
            this.SuspendLayout();

            // dgvIssues
            this.dgvIssues.AllowUserToAddRows = false;
            this.dgvIssues.AllowUserToDeleteRows = false;
            this.dgvIssues.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIssues.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvIssues.Location = new System.Drawing.Point(0, 0);
            this.dgvIssues.Name = "dgvIssues";
            this.dgvIssues.ReadOnly = true;
            this.dgvIssues.Size = new System.Drawing.Size(800, 450);
            this.dgvIssues.TabIndex = 0;
            this.dgvIssues.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvIssues_CellDoubleClick);

            // frmViewMaterialIssues
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvIssues);
            this.Name = "frmViewMaterialIssues";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "View Material Issues";
            this.Load += new System.EventHandler(this.frmViewMaterialIssues_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIssues)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dgvIssues;
    }
}
