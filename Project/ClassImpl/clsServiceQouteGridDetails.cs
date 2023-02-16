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
    class clsServiceQouteGridDetails
    {

        public void LoadComboDefaults(ComboBox cmbMaterialSpecification, ComboBox cmbPartNo)
        {
            string tQuery = "";
            General.Load_Combo(cmbPartNo, "select Id,ServiceCode from Services order By ServiceCode");
        }

     }
}

