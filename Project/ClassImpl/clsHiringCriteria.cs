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
    class clsHiringCriteria
    {
        public void LoadHiringCriteriaDefaults(ComboBox cmbRMID,ComboBox cmbDepartment)
        {
            try
            {

                //MySqlDataAdapter adapter = new MySqlDataAdapter();
                //DataTable table = new DataTable();
                //string tQuery = "";

                //tQuery = "select * from resumemanagement   order by RMId";
                //adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                //table = new DataTable();
                //adapter.Fill(table);
                //cmbRMID.DataSource = table;
                //cmbRMID.DisplayMember = "RMId";
                //cmbRMID.ValueMember = "Id";
                //cmbRMID.SelectedIndex = -1;
                General.Load_Combo(cmbRMID, "select RMId,RMId from resumemanagement   order by RMId");
                General.Load_Combo(cmbDepartment, "Select D.Id,D.DeptName from Department D,interviewquestions IQ  where D.Id = IQ.Department  order by DeptName  ");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public DataTable ClearHiringCriteriaGrid()
        {
            string tQuery = "";
            tQuery = "select  refInterviewQuestionsId,Answers from hiringcriteriasub where HiringcriteriaID = 0 ";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public bool SaveHiringCriteria( clsVHiringCriteria objVHiringCriteria)
        {
            string tQuery = "";


            tQuery = "INSERT INTO hiringcriteria (refResumeManagementID,Remarks,CompanyId,Department,ApprovedBy) VALUES " +
                " (" + objVHiringCriteria.RMId + ",'" + objVHiringCriteria.Remarks+ "',CompanyId =" + Variabl.gCompanyId + " ,"+objVHiringCriteria.Department +","+ objVHiringCriteria.ApprovedBy + ")";

            return (General.Execute_Query(tQuery));
        }

        public void SaveGridHiringCriteria(DataTable tTable, string tHirCriteriaID, bool new_flag)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                if (new_flag == true)
                {

                    tQuery = "INSERT INTO hiringcriteriasub(HiringcriteriaID,SlNo,refInterviewQuestionsId,Answers) VALUES " +
                        "(LAST_INSERT_ID()," + dRow["SlNo"] + "," + dRow["InterviewQuestionsId"] + ",'" + dRow["Answers"] + "')";
                }
                else
                {
                    tQuery = "INSERT INTO hiringcriteriasub(HiringcriteriaID,SlNo,refInterviewQuestionsId,Answers) VALUES " +
                        "(" + dRow["HiringCriteriaId"] + "," + dRow["SlNo"] + "," + dRow["InterviewQuestionsId"] + ",'" + dRow["Answers"] + "')";
                }
                General.Execute_Query(tQuery);
                
                }
            }


        
        public bool UpdateHiringCriteria(clsVHiringCriteria objVHiringCriteria)
        {
            string tQuery = "";
            tQuery = "UPDATE hiringcriteria SET HiringcriteriaID =" + objVHiringCriteria.HirCriteriaID + ", refResumeManagementID = " + objVHiringCriteria.RMId + ",,Remarks ='" + objVHiringCriteria.Remarks + "' ,ApprovedBy = "+objVHiringCriteria.ApprovedBy
                +",CompanyId =" + Variabl.gCompanyId + ",Department =" + objVHiringCriteria.Department + "  where  HiringcriteriaID = " + objVHiringCriteria.HirCriteriaID + "";
            return (General.Execute_Query(tQuery));
        }

        public bool DeleteHiringCriteria(int tHirCriteriaID)
        {
            string tQuery = "";
            tQuery = "delete from hiringcriteria where HiringcriteriaID = " + tHirCriteriaID + "";
            tQuery = "delete from hiringcriteriasub where HiringcriteriaID = " + tHirCriteriaID + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVHiringCriteria GetHiringCriteriaDetails(string tHirCriteriaID)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from hiringcriteria where HiringcriteriaID = " + tHirCriteriaID + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVHiringCriteria objVHiringCriteria = new clsVHiringCriteria();
            
            objVHiringCriteria.HirCriteriaID = Convert.ToInt32(table.Rows[0]["HiringcriteriaID"].ToString());
            objVHiringCriteria.RMId = Convert.ToInt32(table.Rows[0]["refResumeManagementID"].ToString());
            objVHiringCriteria.Department = Convert.ToInt32(table.Rows[0]["Department"].ToString());
            objVHiringCriteria.Remarks = table.Rows[0]["Remarks"].ToString();
            objVHiringCriteria.ApprovedBy = Convert.ToInt32(table.Rows[0]["ApprovedBy"].ToString());
            return objVHiringCriteria;
        }
        public DataTable GetGridHiringCriteria(string tHirCriteriaID)
        {
            string tQuery = "";

            tQuery = "select * from hiringcriteriasub where HiringcriteriaID = " + tHirCriteriaID + " order by SlNo ";

           // order by SlNo


           //tQuery = "select IQS.Questions,HCS.HiringcriteriaID,HCS.SlNo,HCS.refInterviewQuestionsId,HCS.Answers from hiringcriteriasub HCS,interviewquestionssub IQS"+
           //"where IQS.InterviewQuestionsId = HCS.refInterviewQuestionsId and HCS.HiringcriteriaID = " + tHirCriteriaID + " ";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
     
        public bool CountProductDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from hiringcriteria where CompanyId = " + Variabl.gCompanyId + "";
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

        public bool GetItemDetails(TextBox txtHirCriteriaID)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from hiringcriteria where HiringcriteriaID ='" + txtHirCriteriaID.Text + "'";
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
