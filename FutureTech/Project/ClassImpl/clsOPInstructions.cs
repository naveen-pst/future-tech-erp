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
    class clsOPInstructions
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

        public bool SaveOPInstructions(clsVOPInstructions objVOPInstructions)
        {
            string tQuery = "";

            tQuery = "INSERT INTO opinstructions (OPInstructionId,InstructEnglish,InstructKannada,CompanyId) VALUES " +
                " (" + objVOPInstructions.OPInstructionId + ",'" + objVOPInstructions.InstructEnglish + "','" + objVOPInstructions.InstructKannada + "'," + Variabl.gCompanyId + ")";

            return (General.Execute_Query(tQuery));
        }

        public bool UpdateOPInstructions(clsVOPInstructions objVOPInstructions)
        {
            string tQuery = "";
            tQuery = "UPDATE opinstructions SET OPInstructionId= " + objVOPInstructions.OPInstructionId + ",InstructEnglish='" + objVOPInstructions.InstructEnglish + "',InstructKannada ='" + objVOPInstructions.InstructKannada + "',CompanyId =" + Variabl.gCompanyId + " where OPInstructionId= " + objVOPInstructions.OPInstructionId + " ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeleteOPInstructions(int tOPInstructionsId)
        {
            string tQuery = "";
            tQuery = "delete from opinstructions where OPInstructionId=" + tOPInstructionsId + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVOPInstructions GetOPInstructionsDetails(string tOPInstructionsId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from opinstructions where OPInstructionId = " + tOPInstructionsId + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVOPInstructions objVOPInstructions = new clsVOPInstructions();

            objVOPInstructions.OPInstructionId = Convert.ToInt32(table.Rows[0]["OPInstructionId"].ToString());
            objVOPInstructions.InstructEnglish = table.Rows[0]["InstructEnglish"].ToString();
            objVOPInstructions.InstructKannada = table.Rows[0]["InstructKannada"].ToString();

            return objVOPInstructions;
        }

        public bool CountProductDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from opinstructions where CompanyId = " + Variabl.gCompanyId + "";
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

        public bool GetItemDetails(TextBox txtOPInstructionId)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from opinstructions where OPInstructionId ='" + txtOPInstructionId.Text + "'";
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
