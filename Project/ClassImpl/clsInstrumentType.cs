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
    class clsInstrumentType
    {
        public void LoadPartMasterDefaults(ComboBox cboPartTypeId)
        {
            try
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter();
                DataTable table = new DataTable();
                string tQuery = "";

                tQuery = "select * from PartType   order by PartType";
                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                table = new DataTable();
                adapter.Fill(table);
                cboPartTypeId.DataSource = table;
                cboPartTypeId.DisplayMember = "PartType";
                cboPartTypeId.ValueMember = "Id";
                cboPartTypeId.SelectedIndex = -1;

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool SaveInstrumentType(clsVInstrumentType objVInstrumentType)
        {
            string tQuery = "";

            tQuery = "INSERT INTO Instrument_Type(Id,Description,Code,SlNo) VALUES " +
                " (" + objVInstrumentType.Id + ",'" + objVInstrumentType.Description + "','" + objVInstrumentType.Code + "', " + objVInstrumentType.SlNo + " )";

            return (General.Execute_Query(tQuery));
        }

        public bool UpdateInstrumentType(clsVInstrumentType objVInstrumentType)
        {
            string tQuery = "";
            tQuery = "UPDATE Instrument_Type SET Id=" + objVInstrumentType.Id + ", Description= '" + objVInstrumentType.Description +
                "', Code = '" + objVInstrumentType.Code + "',SlNo=" + objVInstrumentType.SlNo + " where Id=" + objVInstrumentType.Id + " ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeletePartMaster(int PartShapeId)
        {
            string tQuery = "";
            tQuery = "delete from Instrument_Type where Id=" + PartShapeId + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVInstrumentType GetPartInstrumentTypeDetails(string tPartShapeId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from Instrument_Type where Id  = " + tPartShapeId + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVInstrumentType objVInstrumentType = new clsVInstrumentType();

            objVInstrumentType.Id = Convert.ToInt32(table.Rows[0]["Id"].ToString());
            objVInstrumentType.Description = table.Rows[0]["Description"].ToString();
            objVInstrumentType.Code = table.Rows[0]["Code"].ToString();
            objVInstrumentType.SlNo = Convert.ToInt32(table.Rows[0]["SlNo"].ToString());


            return objVInstrumentType;
        }

        public bool CountInstrumentTypeDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from Instrument_Type ";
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

        public bool GetInstrumentTypeDetails(TextBox txtId)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from Instrument_Type  where  Id='" + txtId.Text + "'";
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
