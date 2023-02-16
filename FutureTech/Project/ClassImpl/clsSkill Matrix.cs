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
    class clsSkillMatrix
    {
        public void LoadSkillMatrixDefaults(ComboBox cmbEmplyeCode, ComboBox cmbDepartment, ComboBox cmbDesig)
        {
            try
            {

            
                General.Load_Combo(cmbEmplyeCode, "select EmpId,EmpCode from staff order by EmpCode");
                General.Load_Combo(cmbDepartment, "Select Id,DeptName from Department order by DeptName  ");
                General.Load_Combo(cmbDesig, "Select Id,Designation from Designation order by Designation");
            }
           catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public DataTable ClearHiringCriteriaGrid()
        {
            string tQuery = "";
            tQuery = "select  SkillType,Gap,ExistingSkill,RequiredSkill from skillmatrixsub where SkillMatrixId = 0 ";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public bool SaveSkillMatrix(clsVSkillMatrix objVSkillMatrix)
        {
            string tQuery = "";


            tQuery = "INSERT INTO skillmatrix (EmployeeCode,Department,CreatedBy,Remark,CompanyId,Designation) VALUES " +
                " (" + objVSkillMatrix.EmployeeCode + "," + objVSkillMatrix.Department + "," + objVSkillMatrix.createdBy + ",'" + objVSkillMatrix.Remarks + "',CompanyId =" + Variabl.gCompanyId + "," + objVSkillMatrix.Designation + ")";

            return (General.Execute_Query(tQuery));
        }

        public void SaveGridSkillMatrix(DataTable tTable, string tSkillMatrixID, bool new_flag)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                if (new_flag == true)
                {


                    tQuery = "INSERT INTO skillmatrixsub(SkillMatrixId,SlNo,SkillType,Gap,ExistingSkill,RequiredSkill) VALUES " +
                        "(LAST_INSERT_ID()," + dRow["SlNo"] + "," + dRow["SkillTypeId"] + ",'" + dRow["Gap"] + "'," + dRow["ExistingSkill"] + "," + dRow["RequiredSkill"] + ")";
                }
                else
                {
                    tQuery = "INSERT INTO skillmatrixsub(SkillMatrixId,SlNo,SkillType,Gap,ExistingSkill,RequiredSkill) VALUES " +
                        "(" + dRow["SkillMatrixId"] + "," + dRow["SlNo"] + "," + dRow["SkillTypeId"] + " ,'" + dRow["Gap"] + "'," + dRow["ExistingSkill"] + "," + dRow["RequiredSkill"] + ")";
                }
                General.Execute_Query(tQuery);


                }
            }





        public bool UpdateSkillMatrix(clsVSkillMatrix objVSkillMatrix)
        {
            string tQuery = "";
            tQuery = "UPDATE skillmatrix SET SkillMatrixId =" + objVSkillMatrix.SkillMatrixID + ", EmployeeCode = " + objVSkillMatrix.EmployeeCode + ",Department =" + objVSkillMatrix.Department + ",CreatedBy = " + objVSkillMatrix.createdBy + ",ApprovedBy = " + objVSkillMatrix.ApprovedBy + ",Remark ='" + objVSkillMatrix.Remarks + "' "
                + ",CompanyId = " + Variabl.gCompanyId + ",Designation= " + objVSkillMatrix.Designation + " where SkillMatrixId = " + objVSkillMatrix.SkillMatrixID + " ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeleteSkillMatrix(int tSkillMatrix)
        {
            string tQuery = "";
            tQuery = "delete from skillmatrix where SkillMatrixId = " + tSkillMatrix + "";
            tQuery = "delete from skillmatrixsub where SkillMatrixId = " + tSkillMatrix + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVSkillMatrix GetSkillMatrixDetails(string tSkillMatrixID)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from skillmatrix where SkillMatrixId = " + tSkillMatrixID + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVSkillMatrix objVSkillMatrix = new clsVSkillMatrix();


            objVSkillMatrix.SkillMatrixID = Convert.ToInt32(table.Rows[0]["SkillMatrixId"].ToString());
            objVSkillMatrix.EmployeeCode = Convert.ToInt32(table.Rows[0]["EmployeeCode"].ToString());
            objVSkillMatrix.Department = Convert.ToInt32(table.Rows[0]["Department"].ToString());
            objVSkillMatrix.Remarks = table.Rows[0]["Remark"].ToString();
            objVSkillMatrix.createdBy = Convert.ToInt32(table.Rows[0]["CreatedBy"].ToString());
            objVSkillMatrix.Designation = Convert.ToInt32(table.Rows[0]["Designation"].ToString());
            return objVSkillMatrix;
        }
        public DataTable GetGridSkillMatrixDetails(string tSkillmatrixID)
        {
            string tQuery = "";

            tQuery = "select * from skillmatrixsub where SkillMatrixId = " + tSkillmatrixID + " ";


           
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
     
        public bool CountProductDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from skillmatrix where CompanyId = " + Variabl.gCompanyId + "";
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

        public bool GetItemDetails(TextBox txtSkillMatrixID)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from skillmatrix where SkillMatrixId ='" + txtSkillMatrixID.Text + "'";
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
