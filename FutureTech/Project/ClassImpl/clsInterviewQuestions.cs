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
            tQuery = "select  Questions from interviewquestionssub where InterviewQuestionsId = 0 ";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public DataTable GetGridInterviewQuestions(string tIntervieQuestions)
        {
            string tQuery = "";
            tQuery = "select * from interviewquestionssub where InterviewQuestionsId = " + tIntervieQuestions + " order by SlNo";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public bool SaveIntervieQuestions(clsVInterviewQuestions objVIntervieQuestions)
        {
            string tQuery = "";
            

                tQuery = "INSERT INTO interviewquestions (Department,CompanyId,CreatedBy,CreatedOn) VALUES " +
                " (" + objVIntervieQuestions.Department + "," + Variabl.gCompanyId + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "')";

            return (General.Execute_Query(tQuery));
        }

        public void SaveGridIntervieQuestions(DataTable tTable, string tIntervieQuestionsID, bool new_flag)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                if (new_flag == true)
                {
                    tQuery = "INSERT INTO interviewquestionssub (InterviewQuestionsId,SlNo,Questions) VALUES " +
                        "(LAST_INSERT_ID()," + dRow["SlNo"] + ",'" + dRow["Questions"] + "')";
                }
                else
                {
                    tQuery = "INSERT INTO interviewquestionssub (InterviewQuestionsId,SlNo,Questions) VALUES " +
                        "(" + dRow["InterviewQuestionsId"] + ", " + dRow["SlNo"] + ", '" + dRow["Questions"] + "' )";
                }
                General.Execute_Query(tQuery);
            }
        }
      





        public bool UpdateInterviewQuestions(clsVInterviewQuestions objVIntervieQuestions)
        {
             
            string tQuery = "";


            tQuery = "UPDATE interviewquestions SET IntervieQuestionsId = " + objVIntervieQuestions.InterviewQuestionsId + ",Department=" + objVIntervieQuestions.Department + ",CompanyId =" + Variabl.gCompanyId + ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' where IntervieQuestionsId=" + objVIntervieQuestions.InterviewQuestionsId + " ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeleteIntervieQuestions(int tIntervieQuestions)
        {
            string tQuery = "";

            tQuery = "delete from interviewquestionssub where InterviewQuestionsId = " + tIntervieQuestions + "";
            tQuery = "delete from interviewquestions where IntervieQuestionsId = " + tIntervieQuestions + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVInterviewQuestions GetIntervieQuestionsDetails(string tIntervieQuestions)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from interviewquestions where IntervieQuestionsId = " + tIntervieQuestions + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVInterviewQuestions objVIntervieQuestions = new clsVInterviewQuestions();

            objVIntervieQuestions.InterviewQuestionsId = Convert.ToInt32(table.Rows[0]["IntervieQuestionsId"].ToString());
            objVIntervieQuestions.Department = Convert.ToInt32(table.Rows[0]["Department"].ToString());


            return objVIntervieQuestions;
        }

        public bool CountProductDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from interviewquestions where CompanyId = " + Variabl.gCompanyId + "";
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

            tQuery = "Select Count(*) as tCount  from interviewquestions where IntervieQuestionsId='" + txtInterviewQusId.Text + "'";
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
