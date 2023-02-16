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
    class clsInstrumentCalibration
    {
        

        public bool SaveCalibration(clsVInstrumentCalibration objVInstCalibration)
        {
            string tQuery = "";

            tQuery = "INSERT INTO Instrument_Calibration_Details (Id,InstrumentId,PrevCalibrationDate,CalibrationDueDate,CalibrationAgency) VALUES " +
                " (" + objVInstCalibration.Id + "," + objVInstCalibration.InstrumentId + ",'" + objVInstCalibration.PrevCalibrationDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" +
                objVInstCalibration.CalibrationDueDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVInstCalibration.CalibrationAgency + "')";

            return (General.Execute_Query(tQuery));
        }

        public bool UpdateCalibration(clsVInstrumentCalibration objVInstCalibration)
        {
            string tQuery = "";
            tQuery = "UPDATE Instrument_Calibration_Details SET Id= " + objVInstCalibration.Id + ",InstrumentId=" + objVInstCalibration.InstrumentId +
                    ",PrevCalibrationDate='" + objVInstCalibration.PrevCalibrationDate.ToString("yyyy/MM/dd hh:mm:ss") + 
                    "',CalibrationDueDate='" + objVInstCalibration.CalibrationDueDate.ToString("yyyy/MM/dd hh:mm:ss") +
                    "',CalibrationAgency='" + objVInstCalibration.CalibrationAgency + "' where Id=" + objVInstCalibration.Id + " ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeleteCalibration(int tPartId)
        {
            string tQuery = "";
            tQuery = "delete from Instrument_Calibration_Details where Id=" + tPartId + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVInstrumentCalibration GetCalibrationDetails(int tPartId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from instrument_Calibration_Details where Id = " + tPartId + "";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVInstrumentCalibration objVInstCalibration = new clsVInstrumentCalibration();

            objVInstCalibration.Id = Convert.ToInt32(table.Rows[0]["Id"].ToString());
            objVInstCalibration.InstrumentId = Convert.ToInt32(table.Rows[0]["InstrumentId"].ToString());
            objVInstCalibration.PrevCalibrationDate = Convert.ToDateTime(table.Rows[0]["PrevCalibrationDate"].ToString());
            objVInstCalibration.CalibrationDueDate = Convert.ToDateTime(table.Rows[0]["CalibrationDueDate"].ToString());
            objVInstCalibration.CalibrationAgency = table.Rows[0]["CalibrationAgency"].ToString();

            return objVInstCalibration;
        }

        public bool CountClibrationDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from instrument_Calibration_Details ";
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

       

      
    }
}
