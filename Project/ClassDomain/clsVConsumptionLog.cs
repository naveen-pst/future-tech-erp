using System;

namespace eTrans.ClassDomain
{
    /// <summary>
    /// Domain model for ConsumptionLog table
    /// Tracks which material batches (StoreAddSub records) were consumed in each production material issue
    /// Replaces the string-based trak field with normalized relational data
    /// </summary>
    public class clsVConsumptionLog
    {
        /// <summary>
        /// Primary key
        /// </summary>
        public int Id;

        /// <summary>
        /// Foreign key to StoreIss.Id - which production material issue consumed this batch
        /// </summary>
        public int StoreIssId;

        /// <summary>
        /// Foreign key to StoreAddSub.Id - which stock batch was consumed
        /// </summary>
        public int StockAddSubId;

        /// <summary>
        /// Quantity consumed from this specific batch
        /// </summary>
        public decimal ConsumedQuantity;

        /// <summary>
        /// Timestamp when this batch was consumed
        /// </summary>
        public DateTime ConsumedDate;
    }
}
