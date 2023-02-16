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
    class clsServicePOGridDetails
    {
        public void LoadComboDefaults(ComboBox cmbMaterialSpecification, ComboBox cmbPartNo, ComboBox cmbUOM, ComboBox cmbQuote)
        {

            
                    //General.Load_ComboBox_DispNValue("select * from Item where ItemId in (Select ItemId from PurchaseQuoteSub where VendId = " + Variabl.gVendId + ") ", cmbPartNo, "ItemCode", "ItemId");
                    //General.Load_ComboBox_DispNValue("select * from Item where ItemId in (Select ItemId from PurchaseQuoteSub where VendId = " + Variabl.gVendId + ") ", cmbMaterialSpecification, "ItemName", "ItemId");
                    //General.Load_ComboBox_DispNValue("Select * from Item where ItemId in (Select ItemId from PurchaseQuoteSub where QuoteId=" + Variabl.gQuoteId + " and VendId=" + Variabl.gVendId + ")", cmbPartNo, "ItemCode", "ItemId");  
               
                    //General.Load_Combo(cmbPartNo,"select ItemId,ItemCode from Item order by ItemCode");
                    General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
                //General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbPartNo, "ItemCode", "ItemId");
                //General.Load_ComboBox_DispNValue("select * from Item order by ItemName", cmbMaterialSpecification, "ItemName", "ItemId");
                General.Load_ComboBox_DispNValue("Select * from servicequotation where VendId=" + Variabl.gVendId + "", cmbQuote, "QuoteNo", "QuoteId");

            }

                //public bool SavePurchasePoGridDetails (clsVPurchasePOGridDetails objVGridDetails)
                //{
                //    string tQuery = "";
                //    tQuery = "INSERT INTO PurchPoSub (POId,SlNo,ItemId,UOM,Qty,Rate,QtyToReci,SGST,CGST,IGST,MatSpecificationItemid,DueDate) Values " + "(" + objVGridDetails.POId + "," + objVGridDetails.SlNo + 
                //        ", " + objVGridDetails.PartNo+ " , " + objVGridDetails.UOM + ", " + objVGridDetails.Qty + ", " + objVGridDetails.UnitPrice +
                //        ", " + objVGridDetails.QtyToRecieve + ", " + objVGridDetails.SGST + ", " + objVGridDetails.CGST + ", " + objVGridDetails.IGST + "," + objVGridDetails.MatSpecification + ",'" + objVGridDetails.DueDate.ToString("yyyy/MM/dd hh:mm:ss")+"')";

                //    return (General.Execute_Query(tQuery));

                //}

                //public bool UpdatePurchasePoGridDetails(clsVPurchasePOGridDetails objVGridDetails)
                //{
                //    string tQuery = "";
                //    tQuery = "Update PurchPoSub Set ItemId =  " + objVGridDetails.PartNo+ " , UOM = " + objVGridDetails.UOM + 
                //        ",Qty = " + objVGridDetails.Qty + ", Rate = " + objVGridDetails.UnitPrice + ", QtyToReci = " + objVGridDetails.QtyToRecieve + ",SGST = " + objVGridDetails.SGST +
                //        ",CGST = " + objVGridDetails.CGST + ", IGST = " + objVGridDetails.IGST + ", MatSpecificationItemid= " + objVGridDetails.MatSpecification + ",DueDate=' " + objVGridDetails.DueDate.ToString("yyyy/MM/dd hh:mm:ss") + "' where  POId = " + Variabl.gPOId + " and SlNo = " + objVGridDetails.SlNo + "";

                //    return (General.Execute_Query(tQuery));
                //}
            }
        }
    


