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
    class clsDcInwardsLGRNGridDetails
    {

        public void LoadComboDefaults(ComboBox cmbItemCodeIN, ComboBox cmbItemCodeOut)
        {
            General.Load_ComboBox_DispNValue("select * from Item WHERE  ItemId in (select ItemId from LabPOsub where  POId = " + Variabl.gPoID + " and QtyToReci>0)", cmbItemCodeOut, "ItemCode", "ItemId");

            //if (General.Chk_Rec_Exist("Select CustId from LabPo where POTally=false and CustId=" + Variabl.gCustId) == true)
            //{
            //    General.Load_ComboBox_DispNValue("select * from Item WHERE  ItemId in (select ItemId from LabPOsub where  POId = " + Variabl.gPoID + " and QtyToReci>0)", cmbItemCodeIN, "ItemCode", "ItemId");
            //}
            //else
            //{
                if (General.Chk_Rec_Exist("Select NameId from ItemSub where NameId= " + Variabl.gCustId + "") == true)
                {
                    //General.Load_ComboBox_DispNValue("select * from Item where ItemId in (select ItemId from ItemSub where NameId=" + (Variabl.gCustId) + "  and classId=1)", cmbItemName, "ItemName", "ItemId");
                    General.Load_ComboBox_DispNValue("select * from Item where ItemId in (select ItemId from Itemsub where NameId=" + Variabl.gCustId + " and classId=1)", cmbItemCodeIN, "ItemCode", "ItemId");
                    
                }
               
                else
                {
                    General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbItemCodeIN, "ItemCode", "ItemId");
                }


            //}
                //Overriding the above code for cmbItemCodeIN since the requirement is to have same items as in cmbItemCodeOut
                General.Load_ComboBox_DispNValue("select * from Item WHERE  ItemId in (select ItemId from LabPOsub where  POId = " + Variabl.gPoID + " and QtyToReci>0)", cmbItemCodeIN, "ItemCode", "ItemId");
        }


    }
}


