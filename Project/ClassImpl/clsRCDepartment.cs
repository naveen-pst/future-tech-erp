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
    class clsRCDepartment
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

        public bool SaveDepartmentMaster(clsVRCDepartment objVRCDepartment)
        {
            string tQuery = "";

            tQuery = "INSERT INTO rcdepartment (Id,Department,DeptWorkingHrs,Factor,AvailableResources,TotalAvailableResources) VALUES " +
                " (" + objVRCDepartment.DepartmentId + ",'" + objVRCDepartment.Department + "'," + objVRCDepartment.DepartmentWorkingHr + "," + objVRCDepartment.Factor + "," + objVRCDepartment.AvailableResources + "," + objVRCDepartment.TotAvailableHrs + ")";

            return (General.Execute_Query(tQuery));
        }

        public bool UpdateDeptMaster(clsVRCDepartment objVRCDepartment)
        {
            string tQuery = "";
            tQuery = "UPDATE rcdepartment SET Id= " + objVRCDepartment.DepartmentId + ",Department='" + objVRCDepartment.Department +
                    "',DeptWorkingHrs = " + objVRCDepartment.DepartmentWorkingHr + ",Factor = " + objVRCDepartment.Factor + ",AvailableResources = " + objVRCDepartment.AvailableResources + ",TotalAvailableResources = " + objVRCDepartment.TotAvailableHrs + " where Id = " + objVRCDepartment.DepartmentId + " ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeleteDeptMaster(int tDeptId)
        {
            string tQuery = "";
            tQuery = "delete from rcdepartment where Id=" + tDeptId + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVRCDepartment GetDeptMasterDetails(int tPartId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from rcdepartment where Id = " + tPartId + "";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVRCDepartment objVRCDepartment = new clsVRCDepartment();

            objVRCDepartment.DepartmentId = Convert.ToInt32(table.Rows[0]["Id"].ToString());
            objVRCDepartment.Department = table.Rows[0]["Department"].ToString();
            objVRCDepartment.DepartmentWorkingHr = Convert.ToDouble(table.Rows[0]["DeptWorkingHrs"]);
            objVRCDepartment.Factor = Convert.ToDouble(table.Rows[0]["Factor"]);
            objVRCDepartment.AvailableResources = Convert.ToInt32(table.Rows[0]["AvailableResources"]);
            objVRCDepartment.TotAvailableHrs = Convert.ToDouble(table.Rows[0]["TotalAvailableResources"]);
            return objVRCDepartment;
        }

        public bool CountDeptDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from rcdepartment ";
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

        public bool GetItemDetails(TextBox txtPartId)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from rcdepartment where Id='" + txtPartId.Text + "'";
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
