using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

using eTrans.Modules;
using eTrans.ClassImpl;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsSalesEnquirySpecialProcessGridDetails
    {
        public void LoadComboDefaults( ComboBox cmbConsumableDescription, ComboBox cmbSpecialShorName, ComboBox cmbConsumableUnits, ComboBox cmbProcessVendId, ComboBox cmbMainProcess)
        {

            try
            {

                //MySqlDataAdapter adapter = new MySqlDataAdapter();
                //DataTable table = new DataTable();
                //string tQuery = "";

               // General.Load_Combo(cmbProcessSlNo, "select SProcessid,ProcessSlNo from SpecialProcess order by ProcessSlNo");
                General.Load_Combo(cmbConsumableDescription, "Select ItemId,ItemCode from item where CategoryCode in (select CategoryCode from category where CategoryName like 'Consumable%')");
                General.Load_ComboBox_DispNValue("select * from consumable order by ConsumableUnits", cmbConsumableUnits, "ConsumableUnits", "ConsumableId");
                //General.Load_Combo(cmbConsumableUnits, "select ConsumableId,ConsumableUnits from consumable order by ConsumableUnits");
                General.Load_Combo(cmbSpecialShorName,"select SProcessid,ProcessName from SpecialProcess order by ProcessName");
                General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Order by ProcName");
               // General.Load_Combo(cmbProcessVendId,"select VendId,VendName from vendor order by VendName");



            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool SaveEquirySpecialProcessDetails(clsVSalesEnquirySpecialProcessGridDetails objVGridDetails)
        {
            string tQuery = "";

            tQuery = "INSERT INTO SalesEnquirySpecialProcess (SlNo,EnquiryId,ItemId,SProcessId,SProcessCost,ProcessVendId,ProcessVenQuote,AddOnCost,AddOnCostRem,ConsumablecDescription,ConsumableQty," +
                "ConsumableCost,ConsumableSelfLife,ConsumableMOQ,TotalSpclProcCost,AssemblyId,RefVendId,RefVendQuoteId) VALUES " + " (" + objVGridDetails.SlNo + "," + Variabl.gSalesEnquiryId + "," + Variabl.gSalesEnquiryItemId +
                ",'" + objVGridDetails.SpecialShortName + "'," + objVGridDetails.ProcessCost + ",'" + objVGridDetails.ProcessVendId + "','" + objVGridDetails.VendorQuoteRef + "'," + objVGridDetails.AddOnCost +
                ",'" + objVGridDetails.AddOnCostComment + "'," + objVGridDetails.ConsumableDescription + "," + objVGridDetails.ConsumableQty + "," + objVGridDetails.ConsumableCost +
                ",'" + objVGridDetails.ConsumableShelfLIfe + "'," + objVGridDetails.ConsumableMOQ + ", " + objVGridDetails.TotalSpclProcCost + ", " + Variabl.gSalesEnquiryAssyId + ", " + objVGridDetails.RefVendId + ", " + objVGridDetails.RefQuoteId  + " )";
            return (General.Execute_Query(tQuery));
            // objVGridDetails.ConsumableShelfLIfe

            
        }
        //public bool UpdateMainTable(clsVSalesEnquirySpecialProcessGridDetails objVGridDetails)
        //{
        //    string tQuery = "";


        //tQuery = "Update EnquirySalesSub Set  SpecialProcessCost = " + objVGridDetails.ProcessCost +
        //      ", TotalSpclProcCost = TotalSpclProcCost + " + objVGridDetails.TotalSpclProcCost + " WHERE EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gSalesEnquiryItemId + "";

           


        //    return (General.Execute_Query(tQuery));
        //}

        public bool UpdateEquirySpecialProcessDetails(clsVSalesEnquirySpecialProcessGridDetails objVGridDetails)
        {
            string tQuery = "";

            tQuery = "Update SalesEnquirySpecialProcess Set EnquiryId =" + Variabl.gSalesEnquiryId + " ,ItemId =" + Variabl.gSalesEnquiryItemId + ",SProcessId =" + objVGridDetails.SpecialShortName + " , ProcessVendId ='" + objVGridDetails.ProcessVendId + "',ProcessVenQuote='" + objVGridDetails.VendorQuoteRef +
                  "', AddOnCost= " + objVGridDetails.AddOnCost + ",AddOnCostRem ='" + objVGridDetails.AddOnCostComment + "',ConsumablecDescription = " + objVGridDetails.ConsumableDescription + ",ConsumableQty =" + objVGridDetails.ConsumableQty +
                  " ,ConsumableCost=" + objVGridDetails.ConsumableCost + ",ConsumableSelfLife=" + objVGridDetails.ConsumableShelfLIfe + ",ConsumableMOQ = " + objVGridDetails.ConsumableMOQ + ",SProcessCost = " + objVGridDetails.ProcessCost +
                  ", TotalSpclProcCost = " + objVGridDetails.TotalSpclProcCost + ", AssemblyId = " + Variabl.gSalesEnquiryAssyId + ", RefVendId = " + objVGridDetails.RefVendId + ", RefVendQuoteId = " + objVGridDetails.RefQuoteId +
                  "  WHERE  SlNo=" + objVGridDetails.SlNo + " AND EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gSalesEnquiryItemId;



            return (General.Execute_Query(tQuery));
        }

       


    }
}
