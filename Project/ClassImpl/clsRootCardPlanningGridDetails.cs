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
    class clsRootCardPlanningGridDetails
    {

        public void LoadComboDefaults(ComboBox cmbWONO)
        {
            //General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
            General.Load_ComboBox_DispNValue("select DCS.DCId, DCS.WONo from dcincomingSub DCS where DCS.DcId in (select DC.DCId from Dcincoming DC where DC.CustId="+Variabl.gCustId+" ) and WONo<>'' and WONo is not null and BalQty>0 ", cmbWONO, "WONo", "DCId");
           //General.Load_ComboBox_DispNValue("select * from Dcincomingsub where SlNoOfWONo>0 order by WONo", cmbWONO, "WONo", "SlNoOfWONo");
        }
    }

 }

