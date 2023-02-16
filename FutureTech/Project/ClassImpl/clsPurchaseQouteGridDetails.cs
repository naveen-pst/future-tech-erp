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
    class clsPurchaseQouteGridDetails
    {

        public void LoadComboDefaults(ComboBox cmbMaterialSpecification, ComboBox cmbPartNo, ComboBox cmbUOM,ComboBox cmbForPartNo)
        {
            string tQuery = "";

            int RFQType = General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RfqId = " + Variabl.gRfqId);
           
            //General.Load_Combo(cmbPartNo, "select  * from EnquiryItem where ItemId in (Select ItemId from purchaserfqsub where RfqId= " + Variabl.gPRfqId + ") order by ItemCode");
            //General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
            //General.Load_ComboBox_DispNValue("select * from Item order by ItemName", cmbMaterialSpecification, "ItemName", "ItemId");
            //General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbPartNo, "ItemCode", "ItemId");



            //if (General.Chk_Rec_Exist("Select NameId from ItemSub where NameId= " + Variabl.gVendId + " and classId = 3 ") == true)
            //{
            //    //if (RFQType == 1)
            //    //{
            //        //    tQuery = "select * from Item where ItemId=" + tPartNo + "";
            //        General.Load_ComboBox_DispNValue("select * from Item where ItemId in (select ItemId from ItemSub where NameId=" + (Variabl.gVendId) + "  and classId=3)", cmbMaterialSpecification, "ItemName", "ItemId");
            //        General.Load_ComboBox_DispNValue("select * from Item where ItemId in (select ItemId from Itemsub where NameId=" + Variabl.gVendId + " and classId=3)", cmbPartNo, "ItemCode", "ItemId");
            //        //   General.Load_ComboBox_DispNValue("select * from Item where ItemId in (select ItemId from ItemSub where NameId=" + (Variabl.gVendId) + "  and classId=3)", cmbDrawingNo, "DrawingNo", "ItemId");

            //}
                if (Variabl.gRfqId > 0)
                {
                    if (General.Retrieve_Id("Select RefEnquiryId from purchaserfq where RfqId = " + Variabl.gRfqId + "") >0)
                    {

                        if (RFQType == 1 | RFQType == 0)
                        {
                            tQuery = "select * from Item where ItemId in (Select ItemId from purchaserfqsub where RfqId=" + Variabl.gRfqId + ") order By ItemCode";
                        }
                        else if (RFQType == 2 | RFQType == 3 | RFQType == 4)
                        {
                            tQuery = "select * from EnquiryItem where ItemId in (Select ItemId from purchaserfqsub where RfqId=" + Variabl.gRfqId + ") order By ItemCode";
                        }
                            General.Load_Combo(cmbPartNo, tQuery);
                        int EnquiryId=General.Retrieve_Id("Select RefEnquiryId from purchaserfq where RfqId = " + Variabl.gRfqId + "");
                        General.Load_Combo(cmbForPartNo, "Select * from EnquiryItem EI,EnquirySalesSub ESS Where EI.ItemId=ESS.ItemId and ESS.EnquiryId =" + EnquiryId);
                            
                    }
                    else
                    {
                        //General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbPartNo, "ItemCode", "ItemId");
                        //General.Load_ComboBox_DispNValue("select * from Item order by ItemName", cmbMaterialSpecification, "ItemName", "ItemId");
                        // General.Load_ComboBox_DispNValue("select * from Item order by DrawingNo", cmbDrawingNo, "DrawingNo", "ItemId");
                                
                        General.Load_Combo(cmbPartNo, "select * from Item where ItemId in (Select ItemId from purchaserfqsub where RfqId=" + Variabl.gRfqId + ") order By ItemCode");
                        General.Load_Combo(cmbForPartNo, "select * from Item where ItemId in (Select ForPartId from purchaserfqsub where RfqId=" + Variabl.gRfqId + ") order By ItemCode");
                            

                    }
                }

            }
        }
    }

