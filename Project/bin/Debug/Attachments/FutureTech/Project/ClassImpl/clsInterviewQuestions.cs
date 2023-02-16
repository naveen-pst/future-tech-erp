using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;


namespace eTrans.ClassImpl
{
    class clsInterviewQuestions
    {
        //public void LoadPartMasterDefaults(ComboBox cboCategory, ComboBox cbounit, ComboBox cboAltUnit, ComboBox cboTariffNo)
        //{
        //    try
        //    {
        //        MySqlDataAdapter adapter = new MySqlDataAdapter();
        //        DataTable table = new DataTable();
        //        string tQuery = "";

        //        tQuery = "select * from Category where IsActive=true order by CategoryName";
        //        adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //        table = new DataTable();
        //        adapter.Fill(table);

        //        cboCategory.DataSource = table;
        //        cboCategory.DisplayMember = "CategoryName";
        //        cboCategory.ValueMember = "CategoryCode";
        //        cboCategory.SelectedIndex = -1;

        //        tQuery = "select * from Measurement where IsActive=true order by MeasureName";
        //        adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //        table = new DataTable();
        //        adapter.Fill(table);

        //        cbounit.DataSource = table;
        //        cbounit.DisplayMember = "MeasureName";
        //        cbounit.ValueMember = "MeasureCode";
        //        cbounit.SelectedIndex = -1;

        //        tQuery = "select * from Measurement where IsActive=true order by MeasureName";
        //        adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //        table = new DataTable();
        //        adapter.Fill(table);

        //        cboAltUnit.DataSource = table;
        //        cboAltUnit.DisplayMember = "MeasureName";
        //        cboAltUnit.ValueMember = "MeasureCode";
        //        cboAltUnit.SelectedIndex = -1;

        //        tQuery = "Select distinct(Tariffsubhead) from Item where tariffsubhead <> '' and Hide=false order by tariffsubhead Asc";
        //        adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //        table = new DataTable();
        //        adapter.Fill(table);

        //        cboTariffNo.DataSource = table;
        //        cboTariffNo.DisplayMember = "tariffsubhead";
        //        cboTariffNo.ValueMember = "tariffsubhead";
        //        cboTariffNo.SelectedIndex = -1;

        //    }
        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }
        //}
        public void LoadCombobox(ComboBox cmbDepartment)
         {
             General.Load_Combo(cmbDepartment, "Select Id,DeptName from Department Order by DeptName");
         }
        public DataTable ClearInterviewQuestionsGrid()
        {
            string tQuery = "";
            tQuery = "select  InterviewQuestionsId,Questions from interviewquestions where InterviewQuestionsId = 0 ";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public bool SaveIntervieQuestions(clsVInterviewQuestions objVIntervieQuestions,DataTable tTable)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)

                tQuery = "INSERT INTO Stores (InterviewQuestionsId,Department,Questions,CompanyId) VALUES " +
                " (" + objVIntervieQuestions.InterviewQuestionsId + ",'" + objVIntervieQuestions.Department + "','" + dRow["Questions"] + "'," + Variabl.gCompanyId + ")";

            return (General.Execute_Query(tQuery));
        }
        // public void SaveGridPurchaseGRN(DataTable tTable, string tInvId, bool Update)
        //{
        //    clsVInterviewQuestions objVIntervieQuestions = new clsVInterviewQuestions();
        //    string tQuery = "";





        public bool UpdateInterviewQuestions(clsVInterviewQuestions objVIntervieQuestions, DataTable tTable)
        {
             
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)

                tQuery = "UPDATE Stores SET InterviewQuestionsId = " + objVIntervieQuestions.InterviewQuestionsId + ",Department='" + objVIntervieQuestions.Department + "',Questions = '" + dRow["Questions"] + "',CompanyId =" + Variabl.gCompanyId + " where InterviewQuestionsId=" + objVIntervieQuestions.InterviewQuestionsId + " ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeleteIntervieQuestions(int tIntervieQuestions)
        {
            string tQuery = "";
            tQuery = "delete from interviewquestions where InterviewQuestionsId = " + tIntervieQuestions + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVInterviewQuestions GetIntervieQuestionsDetails(string tIntervieQuestions)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from interviewquestions where InterviewQuestionsId = " + tIntervieQuestions + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVInterviewQuestions objVIntervieQuestions = new clsVInterviewQuestions();

            objVIntervieQuestions.InterviewQuestionsId = Convert.ToInt32(table.Rows[0]["InterviewQuestionsId"].ToString());
            objVIntervieQuestions.Questions = table.Rows[0]["Questions"].ToString();

            return objVIntervieQuestions;
        }

        public bool CountProductDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from Stores where CompanyId = " + Variabl.gCompanyId + "";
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

        public bool GetItemDetails(TextBox txtInterviewQusId)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from Stores where InterviewQuestionsId='" + txtInterviewQusId.Text + "'";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
            {
                return true;
            }
            else
            {
                return false;
            }
        }


    }
}
