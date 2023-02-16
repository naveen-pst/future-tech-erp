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
    class clsPurchaseInvoiceGridDetails
    {
        public void LoadComboDefaults(ComboBox cmbMaterialSpecification, ComboBox cmbPartNo, ComboBox cmbUOM)
        {



            ////General.Load_Combo(cmbPartNo,"select ItemId,ItemCode from Item order by ItemCode");
            //General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
            //General.Load_ComboBox_DispNValue("select * from Item order by ItemName", cmbMaterialSpecification, "ItemName", "ItemId");
            //General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbPartNo, "ItemCode", "ItemId");

            if (General.Chk_Rec_Exist("Select InvId  from Purchase where InvId=" + Variabl.gDcInvId + " and VendId=" + Variabl.gVendId + " ") == true)
            //if (General.Chk_Rec_Exist("Select InvId  from Purchase where InvId=" + Variabl.gInvId + " and VendId=" + Variabl.gVendId + " ") == true)
            {

                //General.Load_Combo(cmbPartNo, "select * from Item WHERE  ItemId in (select ItemId from Purchaseinvoicesub where  InvId=" + Variabl.gDcInvId + ")");
                General.Load_Combo(cmbPartNo, "select * from Item WHERE  ItemId in (select ItemId from Purchasesub where  InvId=" + Variabl.gDcInvId + ")");



                //Boolean Ex = false ;
                // Ex = false;
                //if (Variabl.gDcInvId != "") 
                // {
                //       Ex = Convert.ToBoolean(General.Retrieve_Name("Select IsOpenPO from Purchpo where POId=" + Variabl.gPOId + ""));
                // }
                //if (Ex == true)
                //{

                //    General.Load_Combo(cmbPartNo, "select * from Item WHERE  ItemId in (select ItemId from PurchPOsub where  POId= " + Variabl.gPOId + " ) Order by ItemCode");

                //}
                //else
                //{
                //    //If cmdSave.Enabled = True Then
                //    General.Load_Combo(cmbPartName, "select * from Item WHERE  ItemId in (select ItemId from purchPOsub where  POId= " + Variabl.gPOId + " and QtyToReci>0) Order by ItemCode");
                //    //Else
                //    //    Call clsobj.load_list(lstItem, "select * from Item WHERE  ItemId in (select ItemId from purchPOsub where  Poid=(select poid from purchPO where pono='" & Replace(CmbPoNo.Text, "'", "''") & "'))   and Hide=0 Order by ItemCode")
                //    //End If
                //}
            }

            else
            {
                      
                 if (General.Chk_Rec_Exist("select NameId from ItemSub where NameId = "+ Variabl.gVendId +"")== true)
                 {
                     General.Load_Combo(cmbPartNo, "select * from Item where itemid in (select ItemId from Itemsub where NameId= " + Variabl.gVendId + " and  classId=3)");
                 }
                 else
                 {
                     General.Load_Combo(cmbPartNo, "select ItemId,ItemCode from Item  where Hide=0 order by ItemCode");
                 }
                       
                    
            }

        }
   }


    }

