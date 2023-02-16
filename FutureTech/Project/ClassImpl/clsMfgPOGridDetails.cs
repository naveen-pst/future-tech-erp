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
    class clsMfgPOGridDetails
    {

        public void LoadComboDefaults(ComboBox cmbUOM, ComboBox cmbItemCode, ComboBox cmbItemName, ComboBox cmbDrawingNo)
        {
            General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
           
            
        }





        //public void Laod_GridDetails(ComboBox cmbUOM, ComboBox cmbItemCode, int cboQuote)
        //{
        //    if (cboQuote == 0)
        //    {
        //        General.Load_Combo(cmbItemCode, "select distinct ItemId,ItemCode from Item order by ItemCode");
        //        //General.Load_GridCombo1(UOM, "select distinct MeasureName from Measurement");
        //    }
        //    else
        //    {
        //        //General.Load_GridCombo(ItemCode, "select distinct ItemId,ItemCode from [Item] where ItemId in (Select ItemId from [QuoteSub] where QuoteId=" + cboQuote + ") order by ItemId");
        //        General.Load_Combo(cmbItemCode, "select distinct ItemId,ItemCode from Item where ItemId in (Select ItemId from QuoteSub where QuoteTally=false And QuoteId in(select QuoteId from Quote where QuoteId =" + cboQuote + " and MfgORlab=true)) order by ItemId");
        //        //General.Load_GridCombo1(UOM, "select distinct UOM from QuoteSub");
        //    }
        //}

    }
}
