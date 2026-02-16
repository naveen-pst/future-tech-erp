using System;
using System.IO;
using System.Text;

namespace eTrans.Modules
{
    /// <summary>
    /// Simple file-based logging framework for database operations and errors
    /// Logs to: {AppDirectory}\Logs\eTrans_{YYYY-MM-DD}.log
    /// </summary>
    public static class Logger
    {
        private static readonly object _lockObj = new object();
        private static string _logDirectory;
        private static bool _isInitialized = false;

        /// <summary>
        /// Initialize logger - creates log directory if needed
        /// </summary>
        public static void Initialize()
        {
            if (_isInitialized) return;

            try
            {
                _logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
                if (!Directory.Exists(_logDirectory))
                {
                    Directory.CreateDirectory(_logDirectory);
                }
                _isInitialized = true;
            }
            catch
            {
                // Silently fail initialization - logging is not critical
                _isInitialized = false;
            }
        }

        /// <summary>
        /// Log informational message
        /// </summary>
        public static void Info(string message, string context = "")
        {
            WriteLog("INFO", message, context);
        }

        /// <summary>
        /// Log warning message
        /// </summary>
        public static void Warning(string message, string context = "")
        {
            WriteLog("WARN", message, context);
        }

        /// <summary>
        /// Log error message
        /// </summary>
        public static void Error(string message, string context = "", Exception ex = null)
        {
            string errorMsg = message;
            if (ex != null)
            {
                errorMsg += " | Exception: " + ex.Message;
                if (ex.InnerException != null)
                {
                    errorMsg += " | Inner: " + ex.InnerException.Message;
                }
                errorMsg += " | StackTrace: " + ex.StackTrace;
            }
            WriteLog("ERROR", errorMsg, context);
        }

        /// <summary>
        /// Log database operation
        /// </summary>
        public static void DbOperation(string operation, string query, int rowsAffected, string context = "")
        {
            string message = string.Format("Operation: {0} | Rows: {1} | Query: {2}",
                operation, rowsAffected, TruncateQuery(query));
            WriteLog("DB", message, context);
        }

        /// <summary>
        /// Log database error
        /// </summary>
        public static void DbError(string operation, string query, Exception ex, string context = "")
        {
            string message = string.Format("Operation: {0} FAILED | Query: {1} | Error: {2}",
                operation, TruncateQuery(query), ex.Message);
            WriteLog("DB_ERROR", message, context);
        }

        /// <summary>
        /// Log transaction event
        /// </summary>
        public static void Transaction(string action, string context = "")
        {
            WriteLog("TRANSACTION", action, context);
        }

        /// <summary>
        /// Core logging method - thread-safe file write
        /// </summary>
        private static void WriteLog(string level, string message, string context)
        {
            if (!_isInitialized) Initialize();
            if (!_isInitialized) return; // Still failed, give up

            try
            {
                lock (_lockObj)
                {
                    string logFileName = string.Format("eTrans_{0:yyyy-MM-dd}.log", DateTime.Now);
                    string logFilePath = Path.Combine(_logDirectory, logFileName);

                    StringBuilder logEntry = new StringBuilder();
                    logEntry.AppendFormat("[{0:yyyy-MM-dd HH:mm:ss.fff}] ", DateTime.Now);
                    logEntry.AppendFormat("[{0}] ", level.PadRight(12));

                    if (!string.IsNullOrEmpty(context))
                    {
                        logEntry.AppendFormat("[{0}] ", context);
                    }

                    logEntry.AppendFormat("User:{0} | Company:{1} | ",
                        Variabl.gUserId, Variabl.gCompanyId);
                    logEntry.Append(message);
                    logEntry.AppendLine();

                    File.AppendAllText(logFilePath, logEntry.ToString());
                }
            }
            catch
            {
                // Silently fail - logging should never crash the application
            }
        }

        /// <summary>
        /// Truncate long SQL queries for logging
        /// </summary>
        private static string TruncateQuery(string query)
        {
            if (string.IsNullOrEmpty(query)) return "";
            if (query.Length <= 200) return query;
            return query.Substring(0, 197) + "...";
        }

        /// <summary>
        /// Log user action
        /// </summary>
        public static void UserAction(string action, string details = "")
        {
            string message = "Action: " + action;
            if (!string.IsNullOrEmpty(details))
            {
                message += " | Details: " + details;
            }
            WriteLog("USER", message, "");
        }

        /// <summary>
        /// Log validation failure
        /// </summary>
        public static void ValidationFailure(string field, string failureReason, string context = "")
        {
            string message = string.Format("Field: {0} | Reason: {1}", field, failureReason);
            WriteLog("VALIDATION", message, context);
        }

        /// <summary>
        /// Log stock operation for traceability
        /// </summary>
        public static void StockOperation(string operation, int itemId, decimal quantity, string issueId, string context = "")
        {
            string message = string.Format("Operation: {0} | ItemId: {1} | Qty: {2} | IssueId: {3}",
                operation, itemId, quantity, issueId);
            WriteLog("STOCK", message, context);
        }
    }
}
