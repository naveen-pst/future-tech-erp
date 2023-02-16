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
    class clsServiceRfqGridDetails
    {

        public void LoadComboDefaults(ComboBox CmbItemName, ComboBox cmbPartNo, ComboBox cmbUOM, ComboBox cmbForPartNo)
        {
              General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
              if (Variabl.gSubConRfqEnquiryId > 0)
              {
                  General.Load_ComboBox_DispNValue("select * from EnquiryItem EI, enquirysalessub ESS Where EI.ItemId=ESS.ItemId and ESS.EnquiryId = " + Variabl.gSubConRfqEnquiryId + "  order by EI.ItemCode", cmbForPartNo, "ItemCode", "ItemId");
                  General.Load_ComboBox_DispNValue("select * from EnquiryItem EI, enquirysalessub ESS Where EI.ItemId=ESS.ItemId and ESS.EnquiryId = " + Variabl.gSubConRfqEnquiryId + "  order by EI.ItemCode", CmbItemName, "ItemName", "ItemId");
                  //General.Load_ComboBox_DispNValue("select * from Item I, PurchaseIndentSub PIS Where I.ItemId=PIS.ItemId and PIS.IndentId = " + Variabl.gIndentIdinRFQ + "  order by I.ItemCode", cmbPartNo, "ItemCode", "ItemId");
              }
              else if (Variabl.gIndentIdinRFQ > 0)
              {
                  General.Load_ComboBox_DispNValue("select * from Services I, ServiceIndentSub PIS Where I.ID=PIS.ItemId and PIS.IndentId = " + Variabl.gIndentIdinRFQ + "  order by I.ServiceCode", cmbForPartNo, "ServiceCode", "Id");
                  General.Load_ComboBox_DispNValue("select * from Services I, ServiceIndentSub PIS Where I.ID=PIS.ItemId and PIS.IndentId = " + Variabl.gIndentIdinRFQ + "  order by I.ServiceCode", CmbItemName, "ServiceDescn", "Id");
                  General.Load_ComboBox_DispNValue("select * from Services I, ServiceIndentSub PIS Where I.ID=PIS.ItemId and PIS.IndentId = " + Variabl.gIndentIdinRFQ + "  order by I.ServiceCode", cmbPartNo, "ServiceCode", "Id");
                 
              }
              else
              {
                  General.Load_ComboBox_DispNValue("select * from Services order by ServiceDescn", CmbItemName, "ServiceDescn", "Id");
                  General.Load_ComboBox_DispNValue("select * from Services order by ServiceCode", cmbPartNo, "ServiceCode", "Id");
                  General.Load_ComboBox_DispNValue("select * from Services   order by ServiceCode ", cmbForPartNo, "ServiceCode", "Id");  // For Component
              }
        }
           
           
           
          
        }

    }

