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
    class clsProjects
    {
        public bool SaveProjectMaster(clsVProjects objVProjects, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "insert into Projects (Id,ProjectName,ProjectDescription,CustId,CompanyId,CreatedBy,CreatedOn) VALUES" +
                        "(" + objVProjects.Id + ",'" + objVProjects.ProjectName + "','" + objVProjects.ProjectDescription + "'," + objVProjects.CustId + "," + Variabl.gCompanyId + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "')";
            }
            else
            {
                tQuery = "UPDATE Projects set ProjectName='" + objVProjects.ProjectName + "',ProjectDescription='" + objVProjects.ProjectDescription +
                    "',CustId=" + objVProjects.CustId + ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn='" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' WHERE Id = " + objVProjects.Id + "";
            }
            return (General.Execute_Query(tQuery));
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


















    }
}
