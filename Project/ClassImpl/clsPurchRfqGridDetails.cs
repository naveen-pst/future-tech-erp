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
    class clsPurchRfqGridDetails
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
                  General.Load_ComboBox_DispNValue("select * from Item I, PurchaseIndentSub PIS Where I.ItemId=PIS.ItemId and PIS.IndentId = " + Variabl.gIndentIdinRFQ + "  order by I.ItemCode", cmbForPartNo, "ItemCode", "ItemId");
                  General.Load_ComboBox_DispNValue("select * from Item I, PurchaseIndentSub PIS Where I.ItemId=PIS.ItemId and PIS.IndentId = " + Variabl.gIndentIdinRFQ + "  order by I.ItemCode", CmbItemName, "ItemName", "ItemId");
                  General.Load_ComboBox_DispNValue("select * from Item I, PurchaseIndentSub PIS Where I.ItemId=PIS.ItemId and PIS.IndentId = " + Variabl.gIndentIdinRFQ + "  order by I.ItemCode", cmbPartNo, "ItemCode", "ItemId");
                 
              }
              else
              {
                  General.Load_ComboBox_DispNValue("select * from Item order by ItemName", CmbItemName, "ItemName", "ItemId");
                  General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbPartNo, "ItemCode", "ItemId");
                  General.Load_ComboBox_DispNValue("select * from Item Where CategoryCode =2 order by ItemCode ", cmbForPartNo, "ItemCode", "ItemId");  // For Component
              }
        }
           
           
           
          
        }

    }

