using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Data;
using MySql.Data.MySqlClient;
using eTrans.Modules;
using eTrans.ClassImpl;
using eTrans.ClassDomain;
namespace eTrans.ClassImpl
{
    class clsLabourPoGridDetails
    {

        public void LoadComboDefaults(ComboBox cmbUOM, ComboBox cmbItemCode, ComboBox cmbItemName)
        {
            General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
            //General.Load_ComboBox_DispNValue("select * from Quote where MfgORlab=false and CustId= " + Variabl.gCustId + " ", cmbQuote, "QuoteNo", "QuoteId");
            //cmbQuote.SelectedIndex = -1;

        }

    }
}

