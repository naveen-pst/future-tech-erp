using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using eTrans.Modules;
using System.Windows.Forms;

using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsIn_ProcessInspection
    {
        public bool SaveInProcessInspection(clsVIn_ProcessInspection objVIn_ProcessInspection, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "insert into in_process_inspection_template(ItemId) values ( " + objVIn_ProcessInspection.ItemId + ")";
            }
            else
            {
                tQuery = "UPDATE in_process_inspection_template set ItemId ='" + objVIn_ProcessInspection.ItemId + "'   WHERE InprocessinspectionId= " + objVIn_ProcessInspection.InprocessinspectionId + "";
            }
            return (General.Execute_Query(tQuery));
        }

        public void SaveGridInProcessInspection(DataTable tTable, string tInprocessinspectionId, bool new_flag)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {

                if (new_flag == true)
                {
                    tQuery = "Insert into in_process_inspection_templatesub(InprocessinspectionId,DimensionRowId,InstrumentId,SlNo,Grid,DrwaingDimension,StageInspection,Parameters,DrawingDimension,Lower,Upper,Min,Max,Dimension) Values (LAST_INSERT_ID()," + dRow["DimensionRowId"] + ", " + dRow["InstrumentId"] + ",'" + dRow["SlNo"] + "','" + dRow["Grid"] + "','" + dRow["DrwaingDimension"] +"','" + dRow["StageInspection"] + "','" + dRow["Parameters"] +"','" + dRow["DrawingDimension"] + "','" + dRow["Lower"] +"','" +dRow["Upper"] + "','" + dRow["Min"] +"','" + dRow["Max"] +"','" + dRow ["Dimension"] +"')";
                }
                else
                {
                    tQuery = "Insert into in_process_inspection_templatesub(InprocessinspectionId,DimensionRowId,InstrumentId,SlNo,Grid,DrwaingDimension,StageInspection,Parameters,DrawingDimension,Lower,Upper,Min,Max,Dimension) Values (" + tInprocessinspectionId + "," + dRow["DimensionRowId"] + "," + dRow["InstrumentId"] + ",'" + dRow["SlNo"] + "','" + dRow["Grid"] + "','" + dRow["DrwaingDimension"] + "','" + dRow["StageInspection"] + "','" + dRow["Parameters"] + "','" + dRow["DrawingDimension"] + "','" + dRow["Lower"] + "','" + dRow["Upper"] + "','" + dRow["Min"] + "','" + dRow["Max"] + "','" + dRow["Dimension"] + "')";

                }

                General.Execute_Query(tQuery);

            }
        }


        public void LoadProjects(ListBox lstNames)
        {
            try
            {
                General.Load_List(lstNames, "Select Projects.Id,CONCAT(Projects.ProjectName,'-',Customer.CustName) as ProjectName from Projects,Customer " + 
                    "Where Projects.CustId = Customer.CustId Order by ProjectName");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public DataTable GetProjectsDetails(string tId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from Projects where Id= " + tId + " ");

            return table;
        }

        public clsVIn_ProcessInspection GetIn_ProcessInspection(string tInprocessinspectionId)
        {


            clsVIn_ProcessInspection objVIn_ProcessInspection = new clsVIn_ProcessInspection();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from in_process_inspection_template where InprocessinspectionId = " + tInprocessinspectionId + " ");

            objVIn_ProcessInspection.InprocessinspectionId = Convert.ToInt32(table.Rows[0]["InprocessinspectionId"].ToString());
            objVIn_ProcessInspection.ItemId = Convert.ToInt32(table.Rows[0]["ItemId"].ToString());
            //objVPurIndent.IndentId = table.Rows[0]["IndentId"].ToString();
            //objVPurIndent.IndntNo = table.Rows[0]["IndentNo"].ToString();
            ////objVPurIndent.RefQuoteId = Convert.ToInt32(table.Rows[0]["RefQuoteId"]);
            //objVPurIndent.IndenterId = Convert.ToInt32(table.Rows[0]["IndenterId"].ToString());
            //objVPurIndent.DtpIndntDate = Convert.ToDateTime(table.Rows[0]["IndentDate"].ToString());
            //objVPurIndent.ApprovedBy = Convert.ToInt32(table.Rows[0]["ApprovedBy"].ToString());
            //objVPurIndent.ReviewdBy = Convert.ToInt32(table.Rows[0]["ReviewdBy"].ToString());
            //objVPurIndent.VendId = (Convert.ToInt16((table.Rows[0]["VendId"])) == 0 ? 0 : Convert.ToInt16(table.Rows[0]["VendId"]));
            //objVPurIndent.ProjectId = (Convert.ToInt16((table.Rows[0]["ProjectId"])) == 0 ? 0 : Convert.ToInt16(table.Rows[0]["ProjectId"]));
            //objVPurIndent.Remarks = (Convert.IsDBNull(table.Rows[0]["Remarks"]) ? "" : table.Rows[0]["Remarks"]).ToString();
            //objVPurIndent.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
            //if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            //{
            //    objVPurIndent.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
            //    objVPurIndent.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            //}
            //if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            //{
            //    objVPurIndent.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
            //    objVPurIndent.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            //}

            //objVPurIndent.Department = Convert.ToInt32(table.Rows[0]["Department"]);

            //objVPurIndent.MarketPurchase = Convert.ToBoolean(table.Rows[0]["MarketPurchase"]);
            //objVPurIndent.ForwardToPurchase = Convert.ToBoolean(table.Rows[0]["ForwardToPurchase"]);
            //objVPurIndent.ShortClose = Convert.ToBoolean(table.Rows[0]["ShortClose"]);
            //objVPurIndent.Prefix = table.Rows[0]["IndentPrefix"].ToString();


            return objVIn_ProcessInspection;



        }

        public DataTable GetGridIn_ProcessInspection(string tIndentId)
        {
            string tQuery = "";
            tQuery = "select * from in_process_inspection_templatesub where InprocessinspectionId= " + tIndentId + " order by SlNo";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public bool CountPurchaseIndentDetails()
        {
            string tQuery = "";
            tQuery = "Select Count(*) as tCount from in_process_inspection_template ";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
            {
                return false;
            }
            else
            {
                return true;
            }
        }


















    }
}
