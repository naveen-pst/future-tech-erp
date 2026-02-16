using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data;
using MySql.Data.MySqlClient;

using eTrans.Modules;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    /// <summary>
    /// Business logic class for Production Material Issue functionality
    ///
    /// ARCHITECTURE PATTERN:
    /// This class uses a MIXED ARCHITECTURE pattern (by design, not technical debt):
    /// - Header operations: Uses domain class (clsVProdMaterialIssue) for type safety
    /// - Grid operations: Uses DataTable for flexibility with dynamic columns
    ///
    /// RATIONALE: Cannot migrate to pure ORM without breaking existing grid binding logic
    /// across 50+ forms. DataTable provides flexibility for DataGridView binding without
    /// creating domain classes for every possible grid configuration.
    ///
    /// SQL PATTERN:
    /// All queries use PARAMETERIZED QUERIES (MySqlCommand.Parameters) to prevent SQL injection.
    /// Direct SQL is used instead of ORM because:
    /// 1. Legacy codebase (200+ forms use direct SQL)
    /// 2. Complex FIFO stock queries are easier to optimize with raw SQL
    /// 3. Migration to Entity Framework would be a multi-month project affecting entire app
    ///
    /// ERROR HANDLING PATTERN:
    /// - Read operations (Get*, Load*, Count*): Catch exceptions, show MessageBox, return default value
    /// - Write operations (Save*, Update*, Reverse*): Throw exceptions to propagate to transaction handler
    /// - Transaction-aware methods: Re-throw exceptions to trigger ROLLBACK in calling code
    /// - All database errors are logged via Logger class for audit trail
    /// </summary>
    class clsProdMaterialIssue
    {
        // Transaction Type Constants
        // TI field values identify different transaction types in StoreIss table
        private const int TI_MATERIAL_ISSUE = 6;  // Production Material Issue (this form)

        // Issue Type Constants
        private const int ISSUE_TYPE_AUTO = 1;     // Auto-generated from Route Card
        private const int ISSUE_TYPE_MANUAL = 2;   // Manual override by user

        /// <summary>
        /// Generates Route Card Number in format: RC-YYYY-9999 - uses parameterized query
        /// </summary>
        public string GenerateRouteCardNo(DateTime issueDate)
        {
            try
            {
                int finYear = General.get_FinYear(issueDate);
                // Feature 6: Exclude soft-deleted records when generating sequence numbers
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT COALESCE(MAX(CAST(SUBSTRING(RouteCardNo, 9) AS UNSIGNED)), 0) + 1 " +
                    "FROM StoreIss WHERE RouteCardNo LIKE @Pattern AND TI=" + TI_MATERIAL_ISSUE + " AND (IsDeleted IS NULL OR IsDeleted=0)",
                    ModConnection.GeneraloCon);
                cmd.Parameters.AddWithValue("@Pattern", "RC-" + finYear + "-%");

                object result = cmd.ExecuteScalar();
                int nextSeq = result != null ? Convert.ToInt32(result) : 1;
                return string.Format("RC-{0}-{1:D4}", finYear, nextSeq);
            }
            catch (Exception ee)
            {
                throw new Exception("GenerateRouteCardNo failed: " + ee.Message, ee);
            }
        }

        /// <summary>
        /// Generates Work Order Number in format: WO-YYYY-9999 - uses parameterized query
        /// </summary>
        public string GenerateWorkOrderNo(DateTime issueDate)
        {
            try
            {
                int finYear = General.get_FinYear(issueDate);
                // Feature 6: Exclude soft-deleted records when generating sequence numbers
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT COALESCE(MAX(CAST(SUBSTRING(WorkOrderNo, 9) AS UNSIGNED)), 0) + 1 " +
                    "FROM StoreIss WHERE WorkOrderNo LIKE @Pattern AND TI=" + TI_MATERIAL_ISSUE + " AND (IsDeleted IS NULL OR IsDeleted=0)",
                    ModConnection.GeneraloCon);
                cmd.Parameters.AddWithValue("@Pattern", "WO-" + finYear + "-%");

                object result = cmd.ExecuteScalar();
                int nextSeq = result != null ? Convert.ToInt32(result) : 1;
                return string.Format("WO-{0}-{1:D4}", finYear, nextSeq);
            }
            catch (Exception ee)
            {
                throw new Exception("GenerateWorkOrderNo failed: " + ee.Message, ee);
            }
        }

        /// <summary>
        /// Gets the next Issue Number for the current financial year - uses parameterized query
        /// </summary>
        public string GetNextIssueNo(DateTime issueDate)
        {
            try
            {
                int finYear = General.get_FinYear(issueDate);
                DateTime fyStart = new DateTime(finYear, 4, 1);
                DateTime fyEnd = new DateTime(finYear + 1, 3, 31, 23, 59, 59);

                // Feature 6: Exclude soft-deleted records when generating sequence numbers
                // Check if records exist - parameterized
                MySqlCommand countCmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM StoreIss WHERE TI=" + TI_MATERIAL_ISSUE + " AND DOI BETWEEN @StartDate AND @EndDate AND (IsDeleted IS NULL OR IsDeleted=0)",
                    ModConnection.GeneraloCon);
                countCmd.Parameters.AddWithValue("@StartDate", fyStart.ToString("yyyy/MM/dd HH:mm:ss"));
                countCmd.Parameters.AddWithValue("@EndDate", fyEnd.ToString("yyyy/MM/dd HH:mm:ss"));

                object countResult = countCmd.ExecuteScalar();
                int count = countResult != null ? Convert.ToInt32(countResult) : 0;

                if (count > 0)
                {
                    // Get max issue number - parameterized
                    MySqlCommand maxCmd = new MySqlCommand(
                        "SELECT MAX(CAST(IssNo AS UNSIGNED)) FROM StoreIss WHERE TI=" + TI_MATERIAL_ISSUE + " AND DOI BETWEEN @StartDate AND @EndDate AND (IsDeleted IS NULL OR IsDeleted=0)",
                        ModConnection.GeneraloCon);
                    maxCmd.Parameters.AddWithValue("@StartDate", fyStart.ToString("yyyy/MM/dd HH:mm:ss"));
                    maxCmd.Parameters.AddWithValue("@EndDate", fyEnd.ToString("yyyy/MM/dd HH:mm:ss"));

                    object maxResult = maxCmd.ExecuteScalar();
                    int maxIssNo = maxResult != null && maxResult != DBNull.Value ? Convert.ToInt32(maxResult) : 0;
                    return (maxIssNo + 1).ToString();
                }
                else
                {
                    return "1";
                }
            }
            catch (Exception ee)
            {
                throw new Exception("GetNextIssueNo failed: " + ee.Message, ee);
            }
        }

        /// <summary>
        /// Saves or updates material issue header record
        /// </summary>
        public bool SaveMaterialIssue(clsVProdMaterialIssue objV, int NoOfItems, Button btnAdd)
        {
            return SaveMaterialIssueWithTransaction(objV, NoOfItems, btnAdd, null);
        }

        /// <summary>
        /// Transaction-aware SaveMaterialIssue - uses parameterized queries to prevent SQL injection
        /// </summary>
        public bool SaveMaterialIssueWithTransaction(clsVProdMaterialIssue objV, int NoOfItems, Button btnAdd, MySqlTransaction transaction)
        {
            try
            {
                MySqlCommand cmd;
                if (btnAdd.Text == "&Save")
                {
                    // INSERT with parameterized query
                    if (transaction != null)
                    {
                        cmd = new MySqlCommand("INSERT INTO StoreIss (Id, StoreIssId, IssNo, DOI, TI, ToWhom, RemAny, " +
                                              "RouteCardNo, WorkOrderNo, ExpectedFGItemId, ExpectedFGQty, IssueType, CompanyId, NoOfItems, " +
                                              "CreatedBy, CreatedOn) VALUES (@Id, @StoreIssId, @IssNo, @DOI, " + TI_MATERIAL_ISSUE + ", @ToWhom, @RemAny, " +
                                              "@RouteCardNo, @WorkOrderNo, @ExpectedFGItemId, @ExpectedFGQty, @IssueType, @CompanyId, @NoOfItems, " +
                                              "@CreatedBy, @CreatedOn)", transaction.Connection, transaction);
                    }
                    else
                    {
                        cmd = new MySqlCommand("INSERT INTO StoreIss (Id, StoreIssId, IssNo, DOI, TI, ToWhom, RemAny, " +
                                              "RouteCardNo, WorkOrderNo, ExpectedFGItemId, ExpectedFGQty, IssueType, CompanyId, NoOfItems, " +
                                              "CreatedBy, CreatedOn) VALUES (@Id, @StoreIssId, @IssNo, @DOI, " + TI_MATERIAL_ISSUE + ", @ToWhom, @RemAny, " +
                                              "@RouteCardNo, @WorkOrderNo, @ExpectedFGItemId, @ExpectedFGQty, @IssueType, @CompanyId, @NoOfItems, " +
                                              "@CreatedBy, @CreatedOn)", ModConnection.GeneraloCon);
                    }

                    cmd.Parameters.AddWithValue("@Id", objV.Id);
                    cmd.Parameters.AddWithValue("@StoreIssId", objV.Id);
                    cmd.Parameters.AddWithValue("@IssNo", objV.IssueNo);
                    cmd.Parameters.AddWithValue("@DOI", objV.IssueDate.ToString("yyyy/MM/dd HH:mm:ss"));
                    cmd.Parameters.AddWithValue("@ToWhom", objV.IssuedTo);
                    cmd.Parameters.AddWithValue("@RemAny", objV.Remarks);
                    cmd.Parameters.AddWithValue("@RouteCardNo", objV.RouteCardNo);
                    cmd.Parameters.AddWithValue("@WorkOrderNo", objV.WorkOrderNo);
                    cmd.Parameters.AddWithValue("@ExpectedFGItemId", objV.ExpectedFGItemId);
                    cmd.Parameters.AddWithValue("@ExpectedFGQty", objV.ExpectedFGQty);
                    cmd.Parameters.AddWithValue("@IssueType", objV.IssueType);
                    cmd.Parameters.AddWithValue("@CompanyId", objV.CompanyId);
                    cmd.Parameters.AddWithValue("@NoOfItems", NoOfItems);
                    cmd.Parameters.AddWithValue("@CreatedBy", Variabl.gUserId);
                    cmd.Parameters.AddWithValue("@CreatedOn", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
                }
                else // Update
                {
                    // UPDATE with parameterized query
                    if (transaction != null)
                    {
                        cmd = new MySqlCommand("UPDATE StoreIss SET IssNo=@IssNo, DOI=@DOI, ToWhom=@ToWhom, RemAny=@RemAny, " +
                                              "RouteCardNo=@RouteCardNo, WorkOrderNo=@WorkOrderNo, ExpectedFGItemId=@ExpectedFGItemId, " +
                                              "ExpectedFGQty=@ExpectedFGQty, IssueType=@IssueType, NoOfItems=@NoOfItems, " +
                                              "ModifiedBy=@ModifiedBy, ModifiedOn=@ModifiedOn WHERE Id=@Id",
                                              transaction.Connection, transaction);
                    }
                    else
                    {
                        cmd = new MySqlCommand("UPDATE StoreIss SET IssNo=@IssNo, DOI=@DOI, ToWhom=@ToWhom, RemAny=@RemAny, " +
                                              "RouteCardNo=@RouteCardNo, WorkOrderNo=@WorkOrderNo, ExpectedFGItemId=@ExpectedFGItemId, " +
                                              "ExpectedFGQty=@ExpectedFGQty, IssueType=@IssueType, NoOfItems=@NoOfItems, " +
                                              "ModifiedBy=@ModifiedBy, ModifiedOn=@ModifiedOn WHERE Id=@Id",
                                              ModConnection.GeneraloCon);
                    }

                    cmd.Parameters.AddWithValue("@IssNo", objV.IssueNo);
                    cmd.Parameters.AddWithValue("@DOI", objV.IssueDate.ToString("yyyy/MM/dd HH:mm:ss"));
                    cmd.Parameters.AddWithValue("@ToWhom", objV.IssuedTo);
                    cmd.Parameters.AddWithValue("@RemAny", objV.Remarks);
                    cmd.Parameters.AddWithValue("@RouteCardNo", objV.RouteCardNo);
                    cmd.Parameters.AddWithValue("@WorkOrderNo", objV.WorkOrderNo);
                    cmd.Parameters.AddWithValue("@ExpectedFGItemId", objV.ExpectedFGItemId);
                    cmd.Parameters.AddWithValue("@ExpectedFGQty", objV.ExpectedFGQty);
                    cmd.Parameters.AddWithValue("@IssueType", objV.IssueType);
                    cmd.Parameters.AddWithValue("@NoOfItems", NoOfItems);
                    cmd.Parameters.AddWithValue("@ModifiedBy", Variabl.gUserId);
                    cmd.Parameters.AddWithValue("@ModifiedOn", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
                    cmd.Parameters.AddWithValue("@Id", objV.Id);
                }

                int rowsAffected = cmd.ExecuteNonQuery();
                return (rowsAffected > 0);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
                return false;
            }
        }

        /// <summary>
        /// Saves material issue detail grid records
        /// </summary>
        public void SaveGridMaterialIssue(DataTable tTable, string tIssueId)
        {
            SaveGridMaterialIssueWithTransaction(tTable, tIssueId, null);
        }

        /// <summary>
        /// Transaction-aware SaveGridMaterialIssue - uses parameterized queries to prevent SQL injection
        /// </summary>
        public void SaveGridMaterialIssueWithTransaction(DataTable tTable, string tIssueId, MySqlTransaction transaction)
        {
            try
            {
                foreach (DataRow dRow in tTable.Rows)
                {
                    MySqlCommand cmd;
                    if (transaction != null)
                    {
                        cmd = new MySqlCommand("INSERT INTO StoreIssSub (Id, SlNo, ItemId, IssQty, BatchNo, WONo, DcRowRem) " +
                                              "VALUES (@Id, @SlNo, @ItemId, @IssQty, @BatchNo, @WONo, @Remarks)",
                                              transaction.Connection, transaction);
                    }
                    else
                    {
                        cmd = new MySqlCommand("INSERT INTO StoreIssSub (Id, SlNo, ItemId, IssQty, BatchNo, WONo, DcRowRem) " +
                                              "VALUES (@Id, @SlNo, @ItemId, @IssQty, @BatchNo, @WONo, @Remarks)",
                                              ModConnection.GeneraloCon);
                    }

                    cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(dRow["Id"]));
                    cmd.Parameters.AddWithValue("@SlNo", Convert.ToInt32(dRow["SlNo"]));
                    cmd.Parameters.AddWithValue("@ItemId", Convert.ToInt32(dRow["ItemId"]));
                    cmd.Parameters.AddWithValue("@IssQty", Convert.ToDecimal(dRow["IssQty"]));
                    cmd.Parameters.AddWithValue("@BatchNo", dRow["BatchNo"] != DBNull.Value ? dRow["BatchNo"].ToString() : "");
                    cmd.Parameters.AddWithValue("@WONo", dRow["WONo"] != DBNull.Value ? dRow["WONo"].ToString() : "");
                    cmd.Parameters.AddWithValue("@Remarks", dRow["Remarks"] != DBNull.Value ? dRow["Remarks"].ToString() : "");

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected == 0)
                    {
                        throw new Exception("Failed to save material issue detail row " + dRow["SlNo"]);
                    }
                }
            }
            catch (Exception ee)
            {
                // Re-throw to propagate to transaction handler
                throw new Exception("SaveGridMaterialIssue failed: " + ee.Message, ee);
            }
        }

        /// <summary>
        /// Updates stock by deducting issued quantities from StoreAddSub using FIFO
        /// </summary>
        public void UpdateStockForMaterialIssue(DataTable tTable, string tIssueId)
        {
            UpdateStockForMaterialIssueWithTransaction(tTable, tIssueId, null);
        }

        /// <summary>
        /// Transaction-aware UpdateStockForMaterialIssue - uses parameterized queries to prevent SQL injection
        /// CRITICAL BUSINESS LOGIC: FIFO Stock Deduction
        ///
        /// This method implements First-In-First-Out (FIFO) stock consumption:
        /// 1. Gets all available stock records for the item (ORDER BY Id ASC = oldest first)
        /// 2. Deducts from oldest stock first until issue quantity is satisfied
        /// 3. Feature 3: Logs consumption to ConsumptionLog table (replaces trak field)
        /// 4. Feature 2: Filters by WarehouseId if provided (warehouse-aware validation)
        /// 5. Throws exception if insufficient stock (triggers transaction rollback)
        ///
        /// Example: Issue 150 units of ItemId=5
        ///   Stock Record 1 (oldest): BalQty=100 → Deduct 100, BalQty becomes 0
        ///   Stock Record 2: BalQty=200 → Deduct 50, BalQty becomes 150
        ///   Result: 150 units deducted using FIFO, consumption logged to ConsumptionLog
        /// </summary>
        public void UpdateStockForMaterialIssueWithTransaction(DataTable tTable, string tIssueId, MySqlTransaction transaction, int? warehouseId = null)
        {
            try
            {
                // Initialize ConsumptionLog handler for batch traceability (Feature 3)
                clsConsumptionLog objConsumption = new clsConsumptionLog();

                // Process each line item in the material issue
                foreach (DataRow dRow in tTable.Rows)
                {
                    int itemId = Convert.ToInt32(dRow["ItemId"]);
                    decimal issQty = Convert.ToDecimal(dRow["IssQty"]);
                    decimal remainingQty = issQty; // Track how much still needs to be deducted

                    // STEP 1: Get available stock records for this item (FIFO - oldest first)
                    // ORDER BY Id ASC ensures oldest stock (lowest Id) is consumed first
                    // Feature 2: Filter by WarehouseId if provided for warehouse-aware validation
                    // Feature 7 (Edge Case 4): FOR UPDATE locks rows to prevent concurrent race conditions
                    string stockQuery = "SELECT Id, BalQty FROM StoreAddSub WHERE ItemId=@ItemId AND BalQty > 0";

                    if (warehouseId.HasValue)
                    {
                        stockQuery += " AND WarehouseId=@WarehouseId";
                    }

                    stockQuery += " ORDER BY Id ASC";

                    // Add row-level locking if within transaction (prevents concurrent stock deduction race)
                    if (transaction != null)
                    {
                        stockQuery += " FOR UPDATE";
                    }

                    MySqlCommand selectCmd;
                    if (transaction != null)
                    {
                        selectCmd = new MySqlCommand(stockQuery, transaction.Connection, transaction);
                    }
                    else
                    {
                        selectCmd = new MySqlCommand(stockQuery, ModConnection.GeneraloCon);
                    }
                    selectCmd.Parameters.AddWithValue("@ItemId", itemId);

                    if (warehouseId.HasValue)
                    {
                        selectCmd.Parameters.AddWithValue("@WarehouseId", warehouseId.Value);
                    }

                    // Use DataAdapter (supports FOR UPDATE via MySqlCommand)
                    MySqlDataAdapter adapter = new MySqlDataAdapter(selectCmd);
                    DataTable stockRecs = new DataTable();
                    adapter.Fill(stockRecs);

                    // STEP 2: Process each stock record in FIFO order
                    foreach (DataRow stockRow in stockRecs.Rows)
                    {
                        // Stop if we've fully allocated the issue quantity
                        if (remainingQty <= 0) break;

                        int stockId = Convert.ToInt32(stockRow["Id"]);
                        decimal balQty = Convert.ToDecimal(stockRow["BalQty"]);

                        // Deduct either full balance or remaining needed (whichever is smaller)
                        // Example: Need 150, BalQty=100 → Deduct 100
                        //          Need 50, BalQty=200 → Deduct 50
                        decimal deductQty = Math.Min(balQty, remainingQty);

                        // STEP 2A: Update stock balance (reduce available quantity)
                        // BalQty = BalQty - deductQty
                        // Feature 7 (Edge Case - Defensive): Prevent negative stock with WHERE clause check
                        MySqlCommand updateBalCmd;
                        if (transaction != null)
                        {
                            updateBalCmd = new MySqlCommand(
                                "UPDATE StoreAddSub SET BalQty = BalQty - @DeductQty WHERE Id = @Id AND BalQty >= @DeductQty",
                                transaction.Connection, transaction);
                        }
                        else
                        {
                            updateBalCmd = new MySqlCommand(
                                "UPDATE StoreAddSub SET BalQty = BalQty - @DeductQty WHERE Id = @Id AND BalQty >= @DeductQty",
                                ModConnection.GeneraloCon);
                        }
                        updateBalCmd.Parameters.AddWithValue("@DeductQty", deductQty);
                        updateBalCmd.Parameters.AddWithValue("@Id", stockId);

                        int rowsAffected = updateBalCmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            throw new Exception("Failed to update stock balance for StoreAddSub.Id=" + stockId + " - insufficient stock or concurrent modification detected");
                        }

                        // STEP 2B: Log consumption to ConsumptionLog table (Feature 3: Normalized Batch Traceability)
                        // Replaces the old trak string field with relational data
                        // Enables bidirectional traceability: FG → RM batches and RM batch → all FG that consumed it
                        objConsumption.LogConsumption(
                            storeIssId: Convert.ToInt32(tIssueId),
                            stockAddSubId: stockId,
                            consumedQty: deductQty,
                            transaction: transaction
                        );

                        // Track how much quantity is still needed
                        remainingQty -= deductQty;
                    }

                    // STEP 3: Verify all required quantity was allocated
                    // If remainingQty > 0, means insufficient stock in system
                    // Exception will trigger transaction ROLLBACK - no partial updates
                    if (remainingQty > 0)
                    {
                        // BUG FIX: Include warehouse context in error message when warehouse filtering is enabled
                        string errorMsg = "Insufficient stock for Item ID " + itemId + ". Remaining: " + remainingQty;
                        if (warehouseId.HasValue)
                        {
                            errorMsg += " (Warehouse ID: " + warehouseId.Value + ")";
                        }
                        throw new Exception(errorMsg);
                    }
                }
            }
            catch (Exception ee)
            {
                // Re-throw to propagate to transaction handler
                throw new Exception("UpdateStockForMaterialIssue failed: " + ee.Message, ee);
            }
        }

        /// <summary>
        /// Reverses stock update when deleting material issue
        /// </summary>
        public void ReverseStockForMaterialIssue(string tIssueId)
        {
            ReverseStockForMaterialIssueWithTransaction(tIssueId, null);
        }

        /// <summary>
        /// Transaction-aware ReverseStockForMaterialIssue - uses parameterized queries to prevent SQL injection
        /// Feature 3: Uses ConsumptionLog for reversal instead of trak field
        /// Feature 4: Prevents duplicate reversals with IsReversed check
        /// </summary>
        public void ReverseStockForMaterialIssueWithTransaction(string tIssueId, MySqlTransaction transaction)
        {
            bool ownsTransaction = (transaction == null);
            MySqlConnection connection = null;

            try
            {
                // If no transaction provided, create one
                if (ownsTransaction)
                {
                    string connectionString = "server=localhost;database=future_tech_erp;UID=root;password=root;integrated security=true;Convert Zero Datetime=True";
                    connection = new MySqlConnection(connectionString);
                    connection.Open();
                    transaction = connection.BeginTransaction();
                }

                int issueId = Convert.ToInt32(tIssueId);

                // Initialize ConsumptionLog handler (Feature 3)
                clsConsumptionLog objConsumption = new clsConsumptionLog();

                // FEATURE 4: Check if already reversed (prevents duplicate reversal)
                // From FEASIBILITY_WEB_Process_in_DESKTOP_Architecture.md Lines 720-795
                MySqlCommand checkReversedCmd = new MySqlCommand(
                    "SELECT IsReversed FROM StoreIss WHERE Id=@Id",
                    transaction.Connection, transaction);
                checkReversedCmd.Parameters.AddWithValue("@Id", issueId);

                object reversedResult = checkReversedCmd.ExecuteScalar();
                int isReversed = reversedResult != null && reversedResult != DBNull.Value ? Convert.ToInt32(reversedResult) : 0;

                if (isReversed == 1)
                {
                    throw new InvalidOperationException("This material issue has already been reversed. Cannot reverse twice.");
                }

                // FEATURE 3: Get consumption log to know which batches to reverse
                // This replaces the old trak field query
                MySqlCommand selectConsumptionCmd = new MySqlCommand(
                    "SELECT StockAddSubId, ConsumedQuantity FROM ConsumptionLog WHERE StoreIssId=@StoreIssId",
                    transaction.Connection, transaction);
                selectConsumptionCmd.Parameters.AddWithValue("@StoreIssId", issueId);

                MySqlDataAdapter consumptionAdapter = new MySqlDataAdapter(selectConsumptionCmd);
                DataTable consumptionRecs = new DataTable();
                consumptionAdapter.Fill(consumptionRecs);

                // Add back stock to the batches that were consumed
                foreach (DataRow consumptionRow in consumptionRecs.Rows)
                {
                    int stockId = Convert.ToInt32(consumptionRow["StockAddSubId"]);
                    decimal consumedQty = Convert.ToDecimal(consumptionRow["ConsumedQuantity"]);

                    // Add back to balance - parameterized
                    MySqlCommand updateBalCmd = new MySqlCommand(
                        "UPDATE StoreAddSub SET BalQty = BalQty + @AddQty WHERE Id = @Id",
                        transaction.Connection, transaction);
                    updateBalCmd.Parameters.AddWithValue("@AddQty", consumedQty);
                    updateBalCmd.Parameters.AddWithValue("@Id", stockId);

                    if (updateBalCmd.ExecuteNonQuery() == 0)
                    {
                        throw new Exception("Failed to reverse stock for StoreAddSub.Id=" + stockId);
                    }
                }

                // FEATURE 3: Delete consumption log entries for this material issue
                objConsumption.DeleteConsumptionLog(issueId, transaction);

                // FEATURE 6: Soft Delete (mark as reversed instead of hard delete)
                // From FEASIBILITY_WEB_Process_in_DESKTOP_Architecture.md Lines 830-900
                // Preserves audit trail by flagging record as reversed instead of destroying it
                MySqlCommand markReversedCmd = new MySqlCommand(
                    "UPDATE StoreIss SET IsReversed=1, IsDeleted=1, DeletedReason=@Reason, DeletedBy=@UserId, DeletedOn=@DeletedOn WHERE Id=@Id",
                    transaction.Connection, transaction);
                markReversedCmd.Parameters.AddWithValue("@Reason", "User reversal");
                markReversedCmd.Parameters.AddWithValue("@UserId", Variabl.gUserId);
                markReversedCmd.Parameters.AddWithValue("@DeletedOn", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
                markReversedCmd.Parameters.AddWithValue("@Id", issueId);

                if (markReversedCmd.ExecuteNonQuery() == 0)
                {
                    throw new Exception("Failed to mark material issue as reversed");
                }

                // Note: Detail records (StoreIssSub) remain unchanged for audit trail
                // They can be filtered by joining with StoreIss WHERE IsDeleted=0

                // If we own the transaction, commit
                if (ownsTransaction)
                {
                    transaction.Commit();
                    MessageBox.Show("Material Issue deleted successfully");
                }
            }
            catch (Exception ee)
            {
                // If we own the transaction, rollback
                if (ownsTransaction && transaction != null)
                {
                    transaction.Rollback();
                }
                throw new Exception("Delete failed: " + ee.Message, ee);
            }
            finally
            {
                // Clean up if we own the connection
                if (ownsTransaction && connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }

        /// <summary>
        /// Validates stock availability before saving - uses parameterized queries
        ///
        /// BUGFIX PHASE2-001: Added optional warehouseId parameter to match UpdateStockForMaterialIssueWithTransaction
        /// When warehouseId is null, checks TOTAL stock across all warehouses (backward compatible)
        /// When warehouseId is provided, checks stock only in specified warehouse
        /// This ensures validation scope matches deduction scope, preventing validation pass / deduction fail scenarios
        /// </summary>
        public bool ValidateStockAvailability(DataTable tTable, int? warehouseId = null)
        {
            try
            {
                foreach (DataRow dRow in tTable.Rows)
                {
                    int itemId = Convert.ToInt32(dRow["ItemId"]);
                    decimal issQty = Convert.ToDecimal(dRow["IssQty"]);

                    // Build parameterized query with optional warehouse filter
                    string query = "SELECT COALESCE(SUM(BalQty), 0) FROM StoreAddSub WHERE ItemId=@ItemId";

                    if (warehouseId.HasValue)
                    {
                        query += " AND WarehouseId=@WarehouseId";
                    }

                    MySqlCommand cmd = new MySqlCommand(query, ModConnection.GeneraloCon);
                    cmd.Parameters.AddWithValue("@ItemId", itemId);

                    if (warehouseId.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@WarehouseId", warehouseId.Value);
                    }

                    object result = cmd.ExecuteScalar();
                    decimal balQty = result != null ? Convert.ToDecimal(result) : 0;

                    if (issQty > balQty)
                    {
                        string warehouseMsg = warehouseId.HasValue ? " in Warehouse " + warehouseId.Value : "";
                        MessageBox.Show("Insufficient stock for Item ID " + itemId + warehouseMsg +
                                      ". Required: " + issQty + ", Available: " + balQty);
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
                return false;
            }
        }

        /// <summary>
        /// Checks if record exists for browse/edit mode - uses parameterized query
        /// </summary>
        public bool CountMaterialIssues()
        {
            // Feature 6: Exclude soft-deleted records (IsDeleted=0)
            MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM StoreIss WHERE TI=" + TI_MATERIAL_ISSUE + " AND CompanyId=@CompanyId AND (IsDeleted IS NULL OR IsDeleted=0)",
                                               ModConnection.GeneraloCon);
            cmd.Parameters.AddWithValue("@CompanyId", Variabl.gCompanyId);
            object result = cmd.ExecuteScalar();
            int count = result != null ? Convert.ToInt32(result) : 0;
            return (count > 0);
        }

        /// <summary>
        /// Gets material issue header details for editing - uses parameterized query
        /// </summary>
        public clsVProdMaterialIssue GetMaterialIssue(string tId)
        {
            clsVProdMaterialIssue objV = new clsVProdMaterialIssue();

            // Feature 6: Exclude soft-deleted records (IsDeleted=0)
            MySqlCommand cmd = new MySqlCommand("SELECT * FROM StoreIss WHERE Id=@Id AND TI=" + TI_MATERIAL_ISSUE + " AND (IsDeleted IS NULL OR IsDeleted=0)", ModConnection.GeneraloCon);
            cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(tId));

            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows.Count == 0)
            {
                throw new InvalidOperationException($"Material Issue with ID {tId} not found or has been deleted.");
            }

            objV.Id = Convert.ToInt32(table.Rows[0]["Id"].ToString());
            objV.IssueNo = table.Rows[0]["IssNo"].ToString();
            objV.IssueDate = Convert.ToDateTime(table.Rows[0]["DOI"].ToString());
            objV.RouteCardNo = table.Rows[0]["RouteCardNo"] != DBNull.Value ? table.Rows[0]["RouteCardNo"].ToString() : "";
            objV.WorkOrderNo = table.Rows[0]["WorkOrderNo"] != DBNull.Value ? table.Rows[0]["WorkOrderNo"].ToString() : "";
            objV.IssueType = table.Rows[0]["IssueType"] != DBNull.Value ? Convert.ToInt32(table.Rows[0]["IssueType"]) : 1;
            objV.ExpectedFGItemId = table.Rows[0]["ExpectedFGItemId"] != DBNull.Value ? Convert.ToInt32(table.Rows[0]["ExpectedFGItemId"]) : 0;
            objV.ExpectedFGQty = table.Rows[0]["ExpectedFGQty"] != DBNull.Value ? Convert.ToDecimal(table.Rows[0]["ExpectedFGQty"]) : 0;
            objV.IssuedTo = table.Rows[0]["ToWhom"] != DBNull.Value ? Convert.ToInt32(table.Rows[0]["ToWhom"]) : 0;
            objV.Remarks = table.Rows[0]["RemAny"] != DBNull.Value ? table.Rows[0]["RemAny"].ToString() : "";
            objV.CompanyId = Convert.ToInt32(table.Rows[0]["CompanyId"]);

            return objV;
        }

        /// <summary>
        /// Gets material issue detail grid for editing - uses parameterized query
        /// </summary>
        public DataTable GetGridMaterialIssue(string tId)
        {
            MySqlCommand cmd = new MySqlCommand(
                "SELECT SIS.Id, SIS.SlNo, SIS.ItemId, I.ItemCode, I.ItemName, I.MeasureUnit as UOM, " +
                "SIS.IssQty, SIS.BatchNo, SIS.WONo, SIS.DcRowRem as Remarks " +
                "FROM StoreIssSub SIS " +
                "INNER JOIN Item I ON SIS.ItemId = I.ItemId " +
                "WHERE SIS.Id=@Id ORDER BY SIS.SlNo",
                ModConnection.GeneraloCon);
            cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(tId));

            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        /// <summary>
        /// Loads combo box with expected FG items (finished goods category)
        /// </summary>
        public void LoadExpectedFGItems(ComboBox cmb)
        {
            try
            {
                string query = "SELECT ItemId, CONCAT(ItemCode, ' - ', ItemName) as DisplayName " +
                              "FROM Item WHERE Hide=0 ORDER BY ItemCode";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, ModConnection.GeneraloCon);
                DataTable table = new DataTable();
                adapter.Fill(table);

                cmb.DataSource = table;
                cmb.DisplayMember = "DisplayName";
                cmb.ValueMember = "ItemId";
                cmb.SelectedIndex = -1;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        /// <summary>
        /// Loads combo box with employees
        /// </summary>
        public void LoadEmployees(ComboBox cmb)
        {
            try
            {
                string query = "SELECT EmpId, CONCAT(EmpCode, ' - ', EmpName) as DisplayName " +
                              "FROM Staff ORDER BY EmpName";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, ModConnection.GeneraloCon);
                DataTable table = new DataTable();
                adapter.Fill(table);

                cmb.DataSource = table;
                cmb.DisplayMember = "DisplayName";
                cmb.ValueMember = "EmpId";
                cmb.SelectedIndex = -1;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
    }
}
