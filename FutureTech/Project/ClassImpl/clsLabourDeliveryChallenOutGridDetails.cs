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
    class clsLabourDeliveryChallenOutGridDetails
    {

        public void LoadComboDefaults(ComboBox cmbUOM, ComboBox cmbItemCode, ComboBox cmbItemName, ComboBox CmbWoNo)
        {
            General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
            if (Convert.ToInt32(Variabl.gDcId) > 0  && (Variabl.gCustId)> 0 && (Convert.ToString(Variabl.gWoNo))!= "")
            {
                General.Load_ComboBox_DispNValue("select * from dcincomingsub where DcId in  (select DcId from DcIncoming where custid=" + Variabl.gCustId + " and DcId='" + Variabl.gDcId + "' and DcTally = 0 )  And BalQty>0  order by WONo", CmbWoNo, "WONo", "DcId");
               
           }
            else if (General.Chk_Rec_Exist("Select NameId from ItemSub where NameId= " + Variabl.gCustId + "") == true)
            {
                General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbItemCode, "ItemCode", "ItemId");
                General.Load_ComboBox_DispNValue("select * from Item order by ItemName", cmbItemName, "ItemCode", "ItemId");


            }


        }
        public void LoadComboDefaultsPoAndDc(ComboBox cmbUOM, ComboBox cmbItemCode, ComboBox cmbItemName, ComboBox CmbWoNo)
        {
            General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
          
             if (Convert.ToInt32(Variabl.gDcId) > 0 && (Variabl.gCustId) > 0 )
            {
                  General.Load_ComboBox_DispNValue("select * from dcincomingsub where DcId ="+ Variabl.gDcId   +"   And BalQty>0  order by WONo", CmbWoNo, "WONo", "DcId");
          
            }
            else if (General.Chk_Rec_Exist("Select NameId from ItemSub where NameId= " + Variabl.gCustId + "") == true)
            {
                General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbItemCode, "ItemCode", "ItemId");
                General.Load_ComboBox_DispNValue("select * from Item order by ItemName", cmbItemName, "ItemCode", "ItemId");


            }


        }
       public void LoadComboDefaultsPo(ComboBox cmbUOM, ComboBox cmbItemCode, ComboBox cmbItemName, ComboBox CmbWoNo )
        {
           
             if ( Variabl.gDcId !=""  )
             {
                 General.Load_ComboBox_DispNValue("select * from dcincomingsub where DcId = (select DcId from DcIncoming where  DcId=" + Variabl.gDcId + "  and DcTally = 0 )  And BalQty>0  order by WONo", CmbWoNo, "WONo", "DcId");

             }
               else
             {
                 if(Convert.ToInt32  (Variabl.gPOId )> 0)
                 { 
                
                 General.Load_ComboBox_DispNValue("select * from dcincomingsub where DcId in  (select DcId from DcIncoming where custid=" + Variabl.gCustId + " and PoNo='" + Variabl.gPOId + "' and DcTally = 0 )  And BalQty>0  order by WONo", CmbWoNo, "WONo", "DcId");
                  
                 }
        }
           
           



        }



        public void LoadComboDefaultsPoItemINDC(ComboBox cmbUOM, ComboBox cmbItemCode, ComboBox cmbItemName)
        {


            General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
            if ( (Variabl.gWorkOrderNo) != "")
            {
                

                    DataTable TablePoDC = General.Get_DBRec_Details("select * from dcincomingSub where WONo='" + Variabl.gWorkOrderNo + "' ");
                    int DcId = Convert.ToInt32(TablePoDC.Rows[0]["DcId"]);
                    //string WoNo = (TablePoDC.Rows[0]["WONo"]).ToString();
                    DataTable tab = General.Get_DBRec_Details("select * from dcincomingsub where DcId=" + DcId + " And BalQty>0  And ItemId>0 ");
                    int a = tab.Rows.Count;
                    if (a > 0)
                    {
                        for (int i = 0; i < a; i++)
                        {

                            int ItemId = Convert.ToInt32((tab.Rows[0]["ItemId"]).ToString());
                            double SlNo = Convert.ToDouble((tab.Rows[0]["SlNo"]).ToString());
                            {
                                General.Load_ComboBox_DispNValue("select  * from Item where ItemId in (Select ItemId from dcincomingsub where DcId=" + DcId + " And ItemId= " + ItemId + " And SlNo=" + SlNo + " And BalQty>0  ) ", cmbItemCode, "ItemCode", "ItemId");
                                General.Load_ComboBox_DispNValue("select * from Item where ItemId in (Select ItemId from dcincomingsub where  DcId=" + DcId + " And ItemId= " + ItemId + " And SlNo=" + SlNo + " And BalQty>0  ) ", cmbItemName, "ItemName", "ItemId");
                            }
                        }
                    }
               
                else if (General.Chk_Rec_Exist("Select NameId from ItemSub where NameId= " + Variabl.gCustId + "") == true)
                {
                    General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbItemCode, "ItemCode", "ItemId");
                    General.Load_ComboBox_DispNValue("select * from Item order by ItemName", cmbItemName, "ItemCode", "ItemId");
                }

            }
            //General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
            //if  ( (Variabl.gCustId) > 0 && (Convert.ToString(Variabl.gPoID)) != "")
            //{
            //    if (General.Chk_Rec_Exist("Select CustId from LabPo where CustId = " + Variabl.gCustId + "  and PONo=" + Variabl.gPoID + "") == true)
            //    {
            //        DataTable Tab = General.Get_DBRec_Details("select * from LabpoSub  where POId= " + Variabl.gPoID + "");

            //        int ItemId=Convert.ToInt32(Tab.Rows[0]["ItemId"]);
            //        int SlNo = Convert.ToInt32(Tab.Rows[0]["SlNo"]);

            //        {

            //            General.Load_ComboBox_DispNValue("select  * from Item where ItemId in (Select ItemId from LabpoSub where PoId=" + Variabl.gPoID + " And ItemId= " + ItemId + " And SlNo=" + SlNo + " ) ", cmbItemCode, "ItemCode", "ItemId");
            //            General.Load_ComboBox_DispNValue("select * from Item where ItemId in (Select ItemId from LabpoSub where PoId=" + Variabl.gPoID + " And ItemId= " + ItemId + " And SlNo=" + SlNo + " ) ", cmbItemName, "ItemName", "ItemId");
            //        }

            //    }
            //}
            //else if (General.Chk_Rec_Exist("Select NameId from ItemSub where NameId= " + Variabl.gCustId + "") == true)
            //{
            //    General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbItemCode, "ItemCode", "ItemId");
            //    General.Load_ComboBox_DispNValue("select * from Item order by ItemName", cmbItemName, "ItemCode", "ItemId");


            //}


        }





    }
}
