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
    class clsProdFGReturn
    {
        /// <summary>
        /// Searches for material issues by Route Card or Work Order number
        /// Returns pending issues with balance to return
        /// </summary>
        public DataTable SearchMaterialIssues(string routeCardNo, string workOrderNo)
        {
            try
            {
                string query = "SELECT SI.Id, SI.IssNo, SI.DOI, SI.RouteCardNo, SI.WorkOrderNo, " +
                               "SI.ExpectedFGItemId, I.ItemCode, I.ItemName as ExpectedFG, " +
                               "SUM(SIS.IssQty) as TotalIssued, " +
                               "COALESCE(SUM(PRT.ReturnedQty + PRT.RejectionQty + PRT.UnusedRMQty), 0) as TotalReturned, " +
                               "(SUM(SIS.IssQty) - COALESCE(SUM(PRT.ReturnedQty + PRT.RejectionQty + PRT.UnusedRMQty), 0)) as Balance " +
                               "FROM StoreIss SI " +
                               "INNER JOIN StoreIssSub SIS ON SI.Id = SIS.Id " +
                               "LEFT JOIN Item I ON SI.ExpectedFGItemId = I.ItemId " +
                               "LEFT JOIN prodissuereturntracker PRT ON SI.Id = PRT.IssueId " +
                               "WHERE SI.TI = 6 AND SI.CompanyId=" + Variabl.gCompanyId + " ";

                if (!string.IsNullOrEmpty(routeCardNo))
                    query += " AND SI.RouteCardNo = '" + routeCardNo.Replace("'", "''") + "'";
                if (!string.IsNullOrEmpty(workOrderNo))
                    query += " AND SI.WorkOrderNo = '" + workOrderNo.Replace("'", "''") + "'";

                query += " GROUP BY SI.Id HAVING Balance > 0 ORDER BY SI.DOI DESC";

                return General.Get_DBRec_Details(query);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
                return new DataTable();
            }
        }

        /// <summary>
        /// Gets total previously returned quantity for an issue
        /// </summary>
        public decimal GetPreviousReturnedQty(int issueId)
        {
            try
            {
                return General.Retrieve_Decimal(
                    "SELECT COALESCE(SUM(ReturnedQty + RejectionQty + UnusedRMQty), 0) " +
                    "FROM prodissuereturntracker WHERE IssueId=" + issueId);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
                return 0;
            }
        }

        /// <summary>
        /// Gets issued items for a specific material issue
        /// </summary>
        public DataTable GetIssuedItems(int issueId)
        {
            try
            {
                string query = "SELECT SIS.ItemId, I.ItemCode, I.ItemName, I.MeasureUnit as UOM, SIS.IssQty " +
                              "FROM StoreIssSub SIS " +
                              "INNER JOIN Item I ON SIS.ItemId = I.ItemId " +
                              "WHERE SIS.Id = " + issueId + " ORDER BY SIS.SlNo";
                return General.Get_DBRec_Details(query);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
                return new DataTable();
            }
        }

        /// <summary>
        /// Gets the next STN (Stock Receipt Note) Number
        /// </summary>
        public string GetNextSTNNo(DateTime returnDate)
        {
            try
            {
                int finYear = General.get_FinYear(returnDate);
                DateTime fyStart = new DateTime(finYear, 4, 1);
                DateTime fyEnd = new DateTime(finYear + 1, 3, 31, 23, 59, 59);

                string query = "SELECT COUNT(*) FROM StoreAdd WHERE TS=5 AND STNdate BETWEEN '" +
                               fyStart.ToString("yyyy/MM/dd HH:mm:ss") + "' AND '" +
                               fyEnd.ToString("yyyy/MM/dd HH:mm:ss") + "'";

                bool exists = General.Chk_Rec_Exist(query);

                if (exists)
                {
                    query = "SELECT MAX(CAST(STNno AS UNSIGNED)) FROM StoreAdd WHERE TS=5 AND STNdate BETWEEN '" +
                            fyStart.ToString("yyyy/MM/dd HH:mm:ss") + "' AND '" +
                            fyEnd.ToString("yyyy/MM/dd HH:mm:ss") + "'";
                    int maxSTNNo = General.Retrieve_Id(query);
                    return (maxSTNNo + 1).ToString();
                }
                else
                {
                    return "1";
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
                return "1";
            }
        }

        /// <summary>
        /// Saves FG return header record
        /// </summary>
        public bool SaveFGReturn(clsVProdFGReturn objV, Button btnSave)
        {
            string tQuery = "";
            try
            {
                tQuery = "INSERT INTO StoreAdd (Id, STNno, STNdate, TS, PrepBy, RemAny, " +
                        "RefStoreIssId, RouteCardNo, WorkOrderNo, CompanyId, CreatedBy, CreatedOn) " +
                        "VALUES (" + objV.Id + "," + objV.STNNo + ",'" +
                        objV.ReturnDate.ToString("yyyy/MM/dd HH:mm:ss") + "',5,'" + objV.ReceivedBy +
                        "','" + objV.Remarks.Replace("'", "''") + "'," + objV.RefStoreIssId + ",'" +
                        objV.RouteCardNo.Replace("'", "''") + "','" + objV.WorkOrderNo.Replace("'", "''") +
                        "'," + objV.CompanyId + "," + Variabl.gUserId + ",'" +
                        DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + "')";

                return General.Execute_Query(tQuery);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
                return false;
            }
        }

        /// <summary>
        /// Saves FG return detail grid records and updates stock
        /// </summary>
        public void SaveGridFGReturn(DataTable tTable, string tReturnId, int refIssueId)
        {
            string tQuery = "";
            try
            {
                foreach (DataRow dRow in tTable.Rows)
                {
                    string itemType = dRow["ItemType"].ToString();
                    decimal returnQty = Convert.ToDecimal(dRow["ReturnQty"]);
                    decimal rejQty = 0;
                    decimal unusedRMQty = 0;

                    // Determine quantity type
                    if (itemType == "Rejection")
                        rejQty = returnQty;
                    else if (itemType == "Unused RM")
                        unusedRMQty = returnQty;

                    string batchNo = dRow["BatchNo"] != DBNull.Value ? dRow["BatchNo"].ToString() : "";
                    string serialNo = dRow["SerialNo"] != DBNull.Value ? dRow["SerialNo"].ToString() : "";
                    string woNo = dRow["WONo"] != DBNull.Value ? dRow["WONo"].ToString() : "";

                    tQuery = "INSERT INTO StoreAddSub (Id, SlNo, ItemId, Qty, BalQty, " +
                            "RejectionQty, UnusedRMQty, BatchNo, FGSerialNo, WONo) VALUES (" +
                            dRow["Id"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + "," +
                            returnQty + "," + returnQty + "," + rejQty + "," + unusedRMQty + ",'" +
                            batchNo.Replace("'", "''") + "','" + serialNo.Replace("'", "''") + "','" +
                            woNo.Replace("'", "''") + "')";

                    General.Execute_Query(tQuery);
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        /// <summary>
        /// Updates the return tracker table with return details
        /// </summary>
        public void UpdateReturnTracker(int issueId, int returnId, string routeCardNo,
                                        string workOrderNo, decimal fgQty, decimal unusedQty,
                                        decimal rejQty, DateTime returnDate)
        {
            try
            {
                decimal issuedQty = General.Retrieve_Decimal(
                    "SELECT COALESCE(SUM(IssQty), 0) FROM StoreIssSub WHERE Id=" + issueId);

                decimal totalReturned = fgQty + unusedQty + rejQty;
                decimal prevReturned = GetPreviousReturnedQty(issueId);
                decimal balance = issuedQty - totalReturned - prevReturned;

                string tQuery = "INSERT INTO prodissuereturntracker (IssueId, ReturnId, RouteCardNo, " +
                                "WorkOrderNo, IssuedQty, ReturnedQty, RejectionQty, UnusedRMQty, " +
                                "ReturnDate, BalanceQty) VALUES (" + issueId + "," + returnId + ",'" +
                                routeCardNo.Replace("'", "''") + "','" + workOrderNo.Replace("'", "''") + "'," +
                                issuedQty + "," + fgQty + "," + rejQty + "," + unusedQty + ",'" +
                                returnDate.ToString("yyyy/MM/dd HH:mm:ss") + "'," + balance + ")";

                General.Execute_Query(tQuery);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        /// <summary>
        /// Validates that return quantities don't exceed balance
        /// </summary>
        public bool ValidateReturnQuantities(int issueId, DataTable tTable)
        {
            try
            {
                // Get total issued quantity
                decimal issuedQty = General.Retrieve_Decimal(
                    "SELECT COALESCE(SUM(IssQty), 0) FROM StoreIssSub WHERE Id=" + issueId);

                // Get previously returned quantity
                decimal prevReturned = GetPreviousReturnedQty(issueId);

                // Calculate balance available for return
                decimal balanceQty = issuedQty - prevReturned;

                // Sum up return quantities from grid
                decimal totalReturnQty = 0;
                foreach (DataRow dRow in tTable.Rows)
                {
                    totalReturnQty += Convert.ToDecimal(dRow["ReturnQty"]);
                }

                if (totalReturnQty > balanceQty)
                {
                    MessageBox.Show("Return quantity (" + totalReturnQty + ") exceeds balance available (" +
                                  balanceQty + ")");
                    return false;
                }

                if (totalReturnQty <= 0)
                {
                    MessageBox.Show("Please enter at least one return item");
                    return false;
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
        /// Gets FG return header details for viewing
        /// </summary>
        public clsVProdFGReturn GetFGReturn(string tId)
        {
            clsVProdFGReturn objV = new clsVProdFGReturn();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("SELECT * FROM StoreAdd WHERE Id = " + tId + " AND TS=5");

            if (table.Rows.Count > 0)
            {
                objV.Id = Convert.ToInt32(table.Rows[0]["Id"].ToString());
                objV.STNNo = Convert.ToInt32(table.Rows[0]["STNno"].ToString());
                objV.ReturnDate = Convert.ToDateTime(table.Rows[0]["STNdate"].ToString());
                objV.RefStoreIssId = table.Rows[0]["RefStoreIssId"] != DBNull.Value ? Convert.ToInt32(table.Rows[0]["RefStoreIssId"]) : 0;
                objV.RouteCardNo = table.Rows[0]["RouteCardNo"] != DBNull.Value ? table.Rows[0]["RouteCardNo"].ToString() : "";
                objV.WorkOrderNo = table.Rows[0]["WorkOrderNo"] != DBNull.Value ? table.Rows[0]["WorkOrderNo"].ToString() : "";
                objV.ReceivedBy = table.Rows[0]["PrepBy"] != DBNull.Value ? Convert.ToInt32(table.Rows[0]["PrepBy"]) : 0;
                objV.Remarks = table.Rows[0]["RemAny"] != DBNull.Value ? table.Rows[0]["RemAny"].ToString() : "";
                objV.CompanyId = Convert.ToInt32(table.Rows[0]["CompanyId"]);
            }

            return objV;
        }

        /// <summary>
        /// Gets FG return detail grid for viewing
        /// </summary>
        public DataTable GetGridFGReturn(string tId)
        {
            DataTable table = new DataTable();
            string query = "SELECT SAS.Id, SAS.SlNo, SAS.ItemId, I.ItemCode, I.ItemName, I.MeasureUnit as UOM, " +
                          "SAS.Qty as ReturnQty, SAS.RejectionQty, SAS.UnusedRMQty, " +
                          "CASE WHEN SAS.RejectionQty > 0 THEN 'Rejection' " +
                          "     WHEN SAS.UnusedRMQty > 0 THEN 'Unused RM' " +
                          "     ELSE 'Finished Goods' END as ItemType, " +
                          "SAS.BatchNo, SAS.FGSerialNo as SerialNo, SAS.WONo " +
                          "FROM StoreAddSub SAS " +
                          "INNER JOIN Item I ON SAS.ItemId = I.ItemId " +
                          "WHERE SAS.Id = " + tId + " ORDER BY SAS.SlNo";
            table = General.Get_DBRec_Details(query);
            return table;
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
