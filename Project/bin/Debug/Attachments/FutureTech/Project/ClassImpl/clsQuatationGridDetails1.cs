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
    class clsQuatationGridDetails1
    {
        public void LoadComboDefaults(ComboBox CmbItemName, ComboBox cmbPartNo, ComboBox cmbUOM)
        {
            //General.Load_Combo(cmbPartNo,"select ItemId,ItemCode from Item order by ItemCode");
           // General.Load_Combo(cmbPartNo, "Select ItemId,ItemCode from Item where ItemId in(select CustName from customer where CustId=" + cmbPartNo.Text + " order by ItemCode");
            General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
            General.Load_ComboBox_DispNValue("select * from EnquiryItem Where ItemId in (Select ItemId from EnquirySalesSub where EnquiryId = " + Variabl.gRefEnquiryIdForQuote + " and AssemblyId=0) order by ItemCode", cmbPartNo, "ItemCode", "ItemId");
            //General.Load_ComboBox_DispNValue("select * from EnquiryItem order by ItemCode", cmbPartNo, "ItemCode", "ItemId");


            

        }
    }
}
