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
    class clsLeaveType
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

        public bool SaveLeaveType(clsVLeaveType objVLeaveType)
        {
            string tQuery = "";

            tQuery = "INSERT INTO leavetype (LeaveTypeId,LeaveType,MinimumLeaveDays,MaximumLeaveDays,CompanyId) VALUES " +
                " (" + objVLeaveType.LeaveTypeId + ",'" + objVLeaveType.LeaveType + "',"+ objVLeaveType.MiniLDays+","+objVLeaveType.MaxLDays+" ,"+ Variabl.gCompanyId + ")";

            return (General.Execute_Query(tQuery));
        }

        public bool UpdateLeaveType(clsVLeaveType objVLeaveType)
        {
            string tQuery = "";
            tQuery = "UPDATE leavetype SET LeaveTypeId= " + objVLeaveType.LeaveTypeId + ",LeaveType='"  + objVLeaveType.LeaveType + "',MinimumLeaveDays = "+ objVLeaveType.MiniLDays+",MaximumLeaveDays = "+objVLeaveType.MaxLDays+" "+
                    ",CompanyId = " + Variabl.gCompanyId + " where LeaveTypeId=" + objVLeaveType.LeaveTypeId + " ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeleteLeaveType(int tLeaveType)
        {
            string tQuery = "";
            tQuery = "delete from leavetype where LeaveTypeId=" + tLeaveType + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVLeaveType GetLeaveTypeDetails(int tLeaveTypeId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from leavetype where LeaveTypeId = " + tLeaveTypeId + "";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVLeaveType objVLeaveType = new clsVLeaveType();

            objVLeaveType.LeaveTypeId = Convert.ToInt32(table.Rows[0]["LeaveTypeId"].ToString());
            objVLeaveType.LeaveType = table.Rows[0]["LeaveType"].ToString();
            objVLeaveType.MiniLDays = Convert.ToInt32(table.Rows[0]["MinimumLeaveDays"].ToString());
            objVLeaveType.MaxLDays = Convert.ToInt32(table.Rows[0]["MaximumLeaveDays"].ToString());

            return objVLeaveType;
        }

        public bool CountProductDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from leavetype where CompanyId = " + Variabl.gCompanyId + "";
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

        public bool GetItemDetails(TextBox txtLeaveTypeId)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from leavetype where LeaveTypeId ='" + txtLeaveTypeId.Text + "'";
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
