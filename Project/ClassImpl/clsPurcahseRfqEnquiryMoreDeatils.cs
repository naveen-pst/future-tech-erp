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
    class clsPurcahseRfqEnquiryMoreDeatils
    {
          public void LoadComboDefaults(ComboBox cmbSpecialShorName)
        {

            try
            {

                //MySqlDataAdapter adapter = new MySqlDataAdapter();
                //DataTable table = new DataTable();
                //string tQuery = "";

               // General.Load_Combo(cmbProcessSlNo, "select SProcessid,ProcessSlNo from SpecialProcess order by ProcessSlNo");
                
                General.Load_Combo(cmbSpecialShorName,"select SProcessid,ProcessName from SpecialProcess order by ProcessName");
             
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

          public bool SavePurchaseRFQEquiryMoreDetails(clsVPurchaseRfqEnquiryMoreDeatils objVGridDetails)
        {
            string tQuery = "";
      


            tQuery = "INSERT INTO purchaserfqspecialproces (SlNo,EnquiryId,SProcessId,AddOnCost,AddOnCostRem,ItemId) VALUES " + " (" + objVGridDetails.SlNo + "," + Variabl.gPurchaseRfqEnquiryId + ",'" + objVGridDetails.SpecialShortName + "'," + objVGridDetails.AddOnCost + ",'" + objVGridDetails.AddOnCostComment + "'," + Variabl.gPurchaseRfqEnquiryItemId + ")";
            return (General.Execute_Query(tQuery));

            
        }

          public bool UpdatePurchaseRFQEquiryMoreDetails(clsVPurchaseRfqEnquiryMoreDeatils objVGridDetails)
        {
            string tQuery = "";

            tQuery = "Update purchaserfqspecialproces Set EnquiryId =" + Variabl.gPurchaseRfqEnquiryId + " ,SProcessId =" + objVGridDetails.SpecialShortName + " ,  AddOnCost= " + objVGridDetails.AddOnCost + ",AddOnCostRem ='" + objVGridDetails.AddOnCostComment + "'   WHERE  SlNo=" + objVGridDetails.SlNo + " AND EnquiryId =" + Variabl.gPurchaseRfqEnquiryId + " AND ItemId =" + Variabl.gPurchaseRfqEnquiryItemId + "";



            return (General.Execute_Query(tQuery));
        }





    }





    }

