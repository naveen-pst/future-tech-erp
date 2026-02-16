using System;
using System.Data;
using MySql.Data.MySqlClient;
using eTrans.ClassDomain;
using eTrans.Modules;

namespace eTrans.ClassImpl
{
    /// <summary>
    /// Business logic for ConsumptionLog - Normalized batch traceability
    /// Replaces trak string field with relational tracking
    /// Enables bidirectional traceability: FG → RM and RM → FG
    /// </summary>
    public class clsConsumptionLog
    {
        /// <summary>
        /// Logs consumption of a stock batch by a material issue (Feature 3)
        /// Called during material issue to record which batches were consumed
        /// </summary>
        /// <param name="storeIssId">Material issue ID (FK to StoreIss)</param>
        /// <param name="stockAddSubId">Stock batch ID (FK to StoreAddSub)</param>
        /// <param name="consumedQty">Quantity consumed from this batch</param>
        /// <param name="transaction">Optional transaction for atomic operations</param>
        public void LogConsumption(int storeIssId, int stockAddSubId, decimal consumedQty, MySqlTransaction transaction = null)
        {
            try
            {
                MySqlCommand cmd;
                if (transaction != null)
                {
                    cmd = new MySqlCommand(
                        "INSERT INTO ConsumptionLog (StoreIssId, StockAddSubId, ConsumedQuantity, ConsumedDate) " +
                        "VALUES (@StoreIssId, @StockAddSubId, @ConsumedQty, @ConsumedDate)",
                        transaction.Connection, transaction);
                }
                else
                {
                    cmd = new MySqlCommand(
                        "INSERT INTO ConsumptionLog (StoreIssId, StockAddSubId, ConsumedQuantity, ConsumedDate) " +
                        "VALUES (@StoreIssId, @StockAddSubId, @ConsumedQty, @ConsumedDate)",
                        ModConnection.GeneraloCon);
                }

                cmd.Parameters.AddWithValue("@StoreIssId", storeIssId);
                cmd.Parameters.AddWithValue("@StockAddSubId", stockAddSubId);
                cmd.Parameters.AddWithValue("@ConsumedQty", consumedQty);
                cmd.Parameters.AddWithValue("@ConsumedDate", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));

                if (cmd.ExecuteNonQuery() == 0)
                {
                    throw new Exception("Failed to log consumption for StoreIssId=" + storeIssId + ", StockAddSubId=" + stockAddSubId);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("LogConsumption failed: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Deletes consumption log entries when reversing a material issue (Feature 4 + 3)
        /// Called during material issue reversal to clean up consumption history
        /// </summary>
        /// <param name="storeIssId">Material issue ID to reverse</param>
        /// <param name="transaction">Optional transaction for atomic operations</param>
        public void DeleteConsumptionLog(int storeIssId, MySqlTransaction transaction = null)
        {
            try
            {
                MySqlCommand cmd;
                if (transaction != null)
                {
                    cmd = new MySqlCommand(
                        "DELETE FROM ConsumptionLog WHERE StoreIssId=@StoreIssId",
                        transaction.Connection, transaction);
                }
                else
                {
                    cmd = new MySqlCommand(
                        "DELETE FROM ConsumptionLog WHERE StoreIssId=@StoreIssId",
                        ModConnection.GeneraloCon);
                }

                cmd.Parameters.AddWithValue("@StoreIssId", storeIssId);
                cmd.ExecuteNonQuery(); // May return 0 if no records (acceptable)
            }
            catch (Exception ex)
            {
                throw new Exception("DeleteConsumptionLog failed: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Gets consumption history for a specific material issue
        /// Shows which batches were consumed to fulfill this issue
        /// </summary>
        /// <param name="storeIssId">Material issue ID</param>
        /// <returns>DataTable with consumption details</returns>
        public DataTable GetConsumptionByIssue(int storeIssId)
        {
            try
            {
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT CL.Id, CL.StoreIssId, CL.StockAddSubId, CL.ConsumedQuantity, CL.ConsumedDate, " +
                    "SAS.ItemId, I.ItemCode, I.ItemName, SAS.BalQty as RemainingBalance " +
                    "FROM ConsumptionLog CL " +
                    "INNER JOIN StoreAddSub SAS ON CL.StockAddSubId = SAS.Id " +
                    "INNER JOIN Item I ON SAS.ItemId = I.ItemId " +
                    "WHERE CL.StoreIssId=@StoreIssId " +
                    "ORDER BY CL.ConsumedDate",
                    ModConnection.GeneraloCon);

                cmd.Parameters.AddWithValue("@StoreIssId", storeIssId);

                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);

                return table;
            }
            catch (Exception ex)
            {
                throw new Exception("GetConsumptionByIssue failed: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Gets consumption history for a specific stock batch
        /// Shows which material issues consumed from this batch (bidirectional traceability)
        /// </summary>
        /// <param name="stockAddSubId">Stock batch ID</param>
        /// <returns>DataTable with consumption details</returns>
        public DataTable GetConsumptionByBatch(int stockAddSubId)
        {
            try
            {
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT CL.Id, CL.StoreIssId, CL.StockAddSubId, CL.ConsumedQuantity, CL.ConsumedDate, " +
                    "SI.IssNo, SI.RouteCardNo, SI.WorkOrderNo, SI.DOI as IssueDate " +
                    "FROM ConsumptionLog CL " +
                    "INNER JOIN StoreIss SI ON CL.StoreIssId = SI.Id " +
                    "WHERE CL.StockAddSubId=@StockAddSubId AND (SI.IsDeleted IS NULL OR SI.IsDeleted=0) " +
                    "ORDER BY CL.ConsumedDate",
                    ModConnection.GeneraloCon);

                cmd.Parameters.AddWithValue("@StockAddSubId", stockAddSubId);

                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);

                return table;
            }
            catch (Exception ex)
            {
                throw new Exception("GetConsumptionByBatch failed: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Gets total consumed quantity for a specific item across all issues
        /// Useful for reporting and analytics
        /// </summary>
        /// <param name="itemId">Item ID</param>
        /// <param name="startDate">Start date filter (optional)</param>
        /// <param name="endDate">End date filter (optional)</param>
        /// <returns>Total consumed quantity</returns>
        public decimal GetTotalConsumedByItem(int itemId, DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                string query = "SELECT COALESCE(SUM(CL.ConsumedQuantity), 0) " +
                              "FROM ConsumptionLog CL " +
                              "INNER JOIN StoreAddSub SAS ON CL.StockAddSubId = SAS.Id " +
                              "INNER JOIN StoreIss SI ON CL.StoreIssId = SI.Id " +
                              "WHERE SAS.ItemId=@ItemId AND (SI.IsDeleted IS NULL OR SI.IsDeleted=0)";

                if (startDate.HasValue)
                {
                    query += " AND CL.ConsumedDate >= @StartDate";
                }

                if (endDate.HasValue)
                {
                    query += " AND CL.ConsumedDate <= @EndDate";
                }

                MySqlCommand cmd = new MySqlCommand(query, ModConnection.GeneraloCon);
                cmd.Parameters.AddWithValue("@ItemId", itemId);

                if (startDate.HasValue)
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate.Value.ToString("yyyy/MM/dd 00:00:00"));
                }

                if (endDate.HasValue)
                {
                    cmd.Parameters.AddWithValue("@EndDate", endDate.Value.ToString("yyyy/MM/dd 23:59:59"));
                }

                object result = cmd.ExecuteScalar();
                return result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("GetTotalConsumedByItem failed: " + ex.Message, ex);
            }
        }
    }
}
