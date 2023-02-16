using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

using eTrans.Modules;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsStaff
    {
        public void LoadDeptDesig(ComboBox cmbDept, ComboBox cmbDesig,ComboBox cmbHiringId)
        {
            try
            {                
                //General.Load_Combo1(cmbDept, "Select distinct(Dept) from staff where dept is not null and trim(dept)<>'' order by dept Asc");
                //General.Load_Combo1(cmbDesig, "Select distinct(Desig) from staff where Desig is not null and trim(Desig)<>'' order by Desig Asc");

                General.Load_Combo(cmbDept, "Select Id,DeptName from Department order by DeptName");
                General.Load_Combo(cmbDesig, "Select Id,Designation from Designation order by Designation");
                General.Load_Combo(cmbHiringId, "Select  HiringcriteriaID,HiringcriteriaID from hiringcriteria where ApprovedBy>0 order by HiringcriteriaID ");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool SaveStaff(clsVStaff objVStaff)
        {
            string tQuery = "";

            tQuery = "INSERT INTO Staff (EmpId, EmpName, EmpAddr, FatherHusbName, DOB, DOJ, Dept, Desig, Sex, PFCodeNo, ESICodeNo, Phone, Email, OtherDet, StatusC, CompanyId,EmpCode,CreatedBy,CreatedOn,HiringcriteriaID,BloodGroup,personalmail)VALUES " +
                    "(" + objVStaff.EmpId + ",'" + objVStaff.EmpName + "','" + objVStaff.EmpAddr + "','" + objVStaff.FatherHusbName + "','" + objVStaff.DOB.ToString("yyyy/MM/dd hh:mm:ss") + 
                    "','" + objVStaff.DOJ.ToString("yyyy/MM/dd hh:mm:ss") + "'" +  "," + objVStaff.Dept + "," + objVStaff.Desig + "," + objVStaff.Sex + ",'" + objVStaff.PFCodeNo + "','" +
                    objVStaff.ESICodeNo + "','" + objVStaff.Phone + "','" + objVStaff.Email + "','" + objVStaff.OtherDet + "', true," + objVStaff.CompanyId + ",'" + objVStaff.EmpCode + "'," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVStaff.HiringId + ",'" + objVStaff.BloodGroup+ "', '" + objVStaff.PersnlMail + "')";

            funInsertUpdateUsers("Insert", objVStaff);

            return (General.Execute_Query(tQuery));
        }

        public bool check_For_Duplication(TextBox txtEmpId)
        {
            bool tResult;

            tResult = General.Chk_Rec_Exist("select * from staff where EmpId=" + txtEmpId.Text + " ");

            return tResult;
        }

        public void funInsertUpdateUsers(string InsertOrUpdate,clsVStaff objVStaff)
        {
            string tQuery = "";
            if (InsertOrUpdate == "Insert")
            {
                tQuery = "Insert into User (UserName,UserPassword,EmpId,CompanyId) Values ('" + objVStaff.UserName + "','" + objVStaff.Password + "'," + objVStaff.EmpId + "," + Variabl.gCompanyId + ")";
                General.Execute_Query(tQuery);
            }
            else if (InsertOrUpdate == "Update")
            {
                if (General.Chk_Rec_Exist("Select * from User Where EmpId=" + objVStaff.EmpId) == false)
                {
                    tQuery = "Insert into User (UserName,UserPassword,EmpId,CompanyId) Values ('" + objVStaff.UserName + "','" + objVStaff.Password + "'," + objVStaff.EmpId + "," + Variabl.gCompanyId + ")";
                }
                else
                {
                    tQuery = "Update User Set UserName='" + objVStaff.UserName + "',UserPassword='" + objVStaff.Password + "' Where EmpId=" + objVStaff.EmpId;
                }
                General.Execute_Query(tQuery);
            }

        }
   
        public bool UpdateStaff(clsVStaff objVStaff)
        {
            string tQuery = "";
            string tmpName;

            tmpName = General.Retrieve_Name("Select EmpName from Staff Where EmpId=" + objVStaff.EmpId + "");
            General.Insert_Update_Delete("Update FundTrans Set PartyName='" + objVStaff.EmpName + "' Where IsExpense=true and (ExpIncId=" + Variabl.gEXP_ID_SAL + " Or ExpIncId=" + Variabl.gEXP_ID_SALADV + ") and PartyName='" + tmpName + "'");

            tQuery = "UPDATE  Staff SET EmpName='" + objVStaff.EmpName + "', EmpAddr='" + objVStaff.EmpAddr + "', FatherHusbName='" + objVStaff.FatherHusbName + "', DOB='" + 
                objVStaff.DOB.ToString("yyyy/MM/dd hh:mm:ss") + "', DOJ='" + objVStaff.DOJ.ToString("yyyy/MM/dd hh:mm:ss") + "'" + ",Dept=" + objVStaff.Dept + ", Desig=" + 
                objVStaff.Desig + ", Sex=" + objVStaff.Sex + ", PFCodeNo='" + objVStaff.PFCodeNo + "', ESICodeNo='" + objVStaff.ESICodeNo + "', Phone='" + objVStaff.Phone + 
                "', Email='" + objVStaff.Email + "', OtherDet='" + objVStaff.OtherDet + "', StatusC=true, CompanyId=" + objVStaff.CompanyId + ", EmpCode = '" + objVStaff.EmpCode +
                    "',ModifiedBy=" + Variabl.gUserId + ",ModifiedOn='" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',HiringcriteriaID = " + objVStaff.HiringId + ",BloodGroup = '" + objVStaff.BloodGroup + "',personalmail ='" + objVStaff .PersnlMail + "'  WHERE EmpId =" + objVStaff.EmpId + "";

            if (objVStaff.UserName !="" & objVStaff.Password!="")
                funInsertUpdateUsers("Update", objVStaff);

            return (General.Execute_Query(tQuery));
        }

        public DataTable GetStaffDetails(string tEmpId)
        {
            clsVStaff objVStaff = new clsVStaff();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from Staff where EmpId= " + tEmpId + " ");
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVStaff.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVStaff.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVStaff.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVStaff.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }
               
            return table;
        }

        public void LoadStaff(ListBox lstNames, CheckBox chIsActive)
        {
            try
            {
                if (chIsActive.Checked == false)
                    General.Load_List(lstNames, "select EmpId,EmpName from Staff order by EmpName");
                else
                    General.Load_List(lstNames, "select EmpId,EmpName from Staff where statusC=true order by EmpName");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        

       

       
    }
}
