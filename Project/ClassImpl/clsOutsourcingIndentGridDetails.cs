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
    class clsOutsourcingIndentGridDetails
    {

        public void LoadComboDefaults(ComboBox cmbPartNo)
        {
            General.Load_Combo(cmbPartNo, "select ItemId, ItemCode from Item order by ItemCode");
        }

    }

 }

