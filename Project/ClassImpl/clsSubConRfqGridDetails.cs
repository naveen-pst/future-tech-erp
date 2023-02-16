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
    class clsSubConRfqGridDetails
    {

        public void LoadComboDefaults(ComboBox CmbItemName, ComboBox cmbPartNo, ComboBox cmbUOM, ComboBox cmbMainProcess, ComboBox cmbSpecialShortName, ComboBox cmbFTCode)
        {
              General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
              if (Variabl.gRefCustEnqNo > 0)
              {
                  General.Load_ComboBox_DispNValue("select ItemId,Itemcode from EnquiryItem where ItemId in (Select ItemId from enquirysalessub where EnquiryId="+Variabl.gRefCustEnqNo+") ", cmbPartNo, "ItemCode", "ItemId");
                  General.Load_ComboBox_DispNValue("select * from EnquiryItem order by ItemName", CmbItemName, "ItemName", "ItemId");
                 if (Variabl.gProcessId == 1)
                 {
                     cmbMainProcess.Visible = true;

                     General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=1 Order by ProcName");
                     General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=1 order by ProcessName");

                 }

                 if (Variabl.gProcessId == 2)
                 {
                     cmbSpecialShortName.Visible = true;

                     General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=0 Order by ProcName");
                     General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=0 order by ProcessName");
                 }

                 if (Variabl.gProcessId == 3)
                 {
                     //cmbSpecialShortName.Visible = true;

                     General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=2 Order by ProcName");
                     General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where MainProcessId in (select ProcId from Process Where ProcessType=2) order by ProcessName");
                 }
                  //General.Load_ComboBox_DispNValue("select * from Item I, PurchaseIndentSub PIS, PurchaseIndent PI Where I.ItemId=PIS.ItemId and PI.IndentId = PIS.IndentId and PI.VendId = " + Variabl.gVendId + "  order by I.ItemCode", CmbItemName, "ItemName", "ItemId");
                 //General.Load_ComboBox_DispNValue("select * from Item I, PurchaseIndentSub PIS, PurchaseIndent PI Where I.ItemId=PIS.ItemId and PI.IndentId = PIS.IndentId and PI.VendId = " + Variabl.gVendId + "  order by I.ItemCode", cmbPartNo, "ItemCode", "ItemId");
              }
              else
              {
                //General.Load_ComboBox_DispNValue("select * from Item order by ItemName", CmbItemName, "ItemName", "ItemId");
                //General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbPartNo, "ItemCode", "ItemId");
                  int gcode =  General.Retrieve_Id("select CategoryCode from category where CategoryName like 'COMPONENT%' ");

                //General.Load_Combo(cmbPartNo, "Select ItemId,ItemCode from Item  where CategoryCode = "+ gcode + "   Order by ItemCode");
                General.Load_Combo(cmbPartNo, "Select I.ItemId,I.ItemCode from Item I,ProjectItemDetails P Where P.ProjectId=" + Variabl.gRFQId +
              " and P.PartId=I.ItemId Order by ItemCode");
                General.Load_Combo(CmbItemName, "Select ItemId,ItemName from Item Order by ItemName");
                General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=0 Order by ProcName");
                General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=0 order by ProcessName");
                General.Load_Combo(cmbFTCode, "select ItemId,CompRefNo from Item  ");
//General.Load_Combo(cmbFTCode, "select SProcessid,CONCAT('FT-S-',FTCode) from SpecialProcess Where ProcessType=0 order by FTCode");
              }
        }
            //General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbPartNo, "ItemName", "ItemName");

            ////General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbPartNo, "ItemCode", "ItemId");
            ////General.Load_ComboBox_DispNValue("select * from Item order by ItemName", CmbItemName, "ItemName", "ItemId");
            //General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
           
           
          
        }

    }

