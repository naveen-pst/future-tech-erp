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
    class clsServiceIndentGridDetails
    {

        public void LoadComboDefaults(ComboBox cmbPartNo, ComboBox cmbUom)
        {
            //General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
            // General.Load_ComboBox_DispNValue("select * from Item order by ItemName", CmbItemName, "ItemName", "ItemId");
            if(Variabl.gPurchQuoteId==0)
                //General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbPartNo, "ItemCode", "ItemId");
                General.Load_Combo(cmbPartNo,"select ItemId, ItemCode from Item order by ItemCode");
            else
                General.Load_ComboBox_DispNValue("select * from Item Where ItemId in (Select ItemId from PurchaseQuoteSub Where QuoteId = "  + Variabl.gPurchQuoteId + ") order by ItemCode", cmbPartNo, "ItemCode", "ItemId");

            General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUom, "MeasureName", "MeasureCode");
        }
    }

 }

