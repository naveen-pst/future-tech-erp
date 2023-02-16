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
    class clsPurchaseGRNGridDetails
    {
        public void LoadComboDefaults(ComboBox cmbPartName )
        {

           // General.Load_Combo1(cmbPartName, "select Distinct (ItemCode) from Item order by ItemCode");
            //General.Load_Combo1(cmbPartName, "select Distinct (ItemName) from Item order by ItemName");
            //General.Load_Combo(cmbPartNo, "select ItemId,ItemCode from Item order by ItemCode");
           //General.Load_Combo(cmbPartNo,"select * from Item order by ItemCode");
 
            //General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbPartNo,"ItemCode","ItemId");
            //General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbPartNo, "ItemCode", "cmbPartNo");
            //General.Load_Combo(cmbUOM, "select MeasureCode,MeasureName from Measurement order by MeasureName");
            //General.Load_Combo(cmbMaterialSpecification, "select ItemId,ItemName from EnquiryItem order by ItemName");

             if (General.Chk_Rec_Exist("Select VendId from PurchPo where POTally=false and VendId=" + Variabl.gVendId ) == true)
             {
                    
                   Boolean openpo = false ;
                    openpo = false;
                    if (Variabl.gPOId != "") 
                     {
                            openpo = Convert.ToBoolean(General.Retrieve_Name("Select IsOpenPO from Purchpo where POId=" + Variabl.gPOId + ""));
                     }
                    if (openpo == true)
                    {

                        General.Load_Combo(cmbPartName, "select * from Item WHERE  ItemId in (select ItemId from PurchPOsub where  POId= " + Variabl.gPOId + " ) Order by ItemCode");
                        
                    }
                    else
                    {
                        //If cmdSave.Enabled = True Then
                        //General.Load_Combo(cmbPartName, "select * from Item WHERE  ItemId in (select ItemId from purchPOsub where  POId= " + Variabl.gPOId + " and QtyToReci>0) Order by ItemCode");

                    General.Load_Combo(cmbPartName, "select * from Item  Order by ItemCode");
                    //Else
                    //    Call clsobj.load_list(lstItem, "select * from Item WHERE  ItemId in (select ItemId from purchPOsub where  Poid=(select poid from purchPO where pono='" & Replace(CmbPoNo.Text, "'", "''") & "'))   and Hide=0 Order by ItemCode")
                    //End If
                }
            }
                    
            else
            {
                      
                 if (General.Chk_Rec_Exist("select  NameId from ItemSub where NameId = "+ Variabl.gVendId +"")== true)
                 {
                     General.Load_Combo(cmbPartName, "select * from Item where itemid in (select ItemId from Itemsub where NameId= " + Variabl.gVendId + ") and  classId=3)");
                 }
                 else
                 {
                     General.Load_Combo(cmbPartName, "select * from Item  where Hide=0 order by ItemCode");
                 }
                       
                    
            }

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
