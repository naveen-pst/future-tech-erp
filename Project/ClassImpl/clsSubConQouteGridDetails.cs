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
    class clsSubConQouteGridDetails
    {

        public void LoadComboDefaults( ComboBox cmbPartNo, ComboBox cmbUOM,ComboBox cmbFTCode)
        {
            General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
            if (Variabl.gRfqId > 0)
            {
                //General.Load_ComboBox_DispNValue("select * from Item I, PurchaseIndentSub PIS, PurchaseIndent PI Where I.ItemId=PIS.ItemId and PI.IndentId = PIS.IndentId and PI.VendId = " + Variabl.gVendId + "  order by I.ItemCode", CmbItemName, "ItemName", "ItemId");
                //General.Load_ComboBox_DispNValue("select * from Item I, PurchaseIndentSub PIS, PurchaseIndent PI Where I.ItemId=PIS.ItemId and PI.IndentId = PIS.IndentId and PI.VendId = " + Variabl.gVendId + "  order by I.ItemCode", cmbPartNo, "ItemCode", "ItemId");
                //General.Load_Combo(cmbPartNo, "select  * from EnquiryItem  where ItemId=(select ItemId form SubConRfq where RfqId= " + Variabl.gVendorRFQNo);
                int RefEnquiryId = 0;
                RefEnquiryId = General.Retrieve_Id("Select RfqId from SubConRFQ Where RFQId=" + Variabl.gVendorRFQNo);
                if(RefEnquiryId>0)
                    General.Load_ComboBox_DispNValue("select ItemId, Itemcode from EnquiryItem where ItemId in (select ItemId From SubConRfqSub where VendId=" + Variabl.gVendId + " and Rfqid=" + Variabl.gVendorRFQNo + ")", cmbPartNo, "Itemcode", "ItemId");
                else
                    General.Load_ComboBox_DispNValue("select ItemId, Itemcode from Item where ItemId in (select ItemId From SubConRfqSub where VendId=" + Variabl.gVendId + " and Rfqid=" + Variabl.gVendorRFQNo + ")", cmbPartNo, "Itemcode", "ItemId");
                
               
            }
            else
            {
                General.Load_Combo(cmbPartNo,"select ItemId, Itemcode from Item order by ItemCode");
                General.Load_Combo(cmbPartNo, "select ItemId, ItemName from Item order by ItemName");
                General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
                General.Load_Combo(cmbFTCode, "select ItemId,CompRefNo from Item  ");
            }

        }
    }
}






















    //        string tQuery = "";

    //       int RFQType = General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RfqId = " + Variabl.gPRfqId);
           
    //        //General.Load_Combo(cmbPartNo, "select  * from EnquiryItem where ItemId in (Select ItemId from purchaserfqsub where RfqId= " + Variabl.gPRfqId + ") order by ItemCode");
    //        //General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
    //        //General.Load_ComboBox_DispNValue("select * from Item order by ItemName", cmbMaterialSpecification, "ItemName", "ItemId");
    //        //General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbPartNo, "ItemCode", "ItemId");



    //        if (General.Chk_Rec_Exist("Select NameId from ItemSub where NameId= " + Variabl.gVendId + " and classId = 3 ") == true)
    //        {
    //            //if (RFQType == 1)
    //            //{
    //                //    tQuery = "select * from Item where ItemId=" + tPartNo + "";
    //                General.Load_ComboBox_DispNValue("select * from Item where ItemId in (select ItemId from ItemSub where NameId=" + (Variabl.gVendId) + "  and classId=3)", cmbMaterialSpecification, "ItemName", "ItemId");
    //                General.Load_ComboBox_DispNValue("select * from Item where ItemId in (select ItemId from Itemsub where NameId=" + Variabl.gVendId + " and classId=3)", cmbPartNo, "ItemCode", "ItemId");
    //                //   General.Load_ComboBox_DispNValue("select * from Item where ItemId in (select ItemId from ItemSub where NameId=" + (Variabl.gVendId) + "  and classId=3)", cmbDrawingNo, "DrawingNo", "ItemId");

    //            }
    //            else if (Variabl.gRfqId > 0)
    //            {
    //                if (General.Chk_Rec_Exist("Select VendId from SubConrfq where RfqId = " + Variabl.gRfqId + "") == true)
    //                {
                        

    //                    if (RFQType == 2 | RFQType == 3 | RFQType == 4)
    //                    {
    //                        tQuery = "select * from EnquiryItem where ItemId in (Select ItemId from SubConrfqsub where RfqId=" + Variabl.gPRfqId + ") order By ItemCode";
    //                        General.Load_Combo(cmbPartNo, tQuery);

    //                        // General.Load_ComboBox_DispNValue("select  * from Item where ItemId in (Select ItemId from purchaserfqsub where RfqId=" + Variabl.gRfqId + ") ", cmbPartNo, "ItemCode", "ItemId");
    //                        General.Load_ComboBox_DispNValue("select * from Item where ItemId in (Select ItemId from SubConrfqsub where RfqId=" + Variabl.gRfqId + ") ", cmbMaterialSpecification, "ItemName", "ItemId");
    //                        //  General.Load_ComboBox_DispNValue("select * from Item where ItemId in (Select ItemId from purchaserfqsub where RfqId=" + Variabl.gRfqId + ") ", cmbDrawingNo, "DrawingNo", "ItemId");
    //                    }
    //                    else
    //                    {
                           
    //                        General.Load_ComboBox_DispNValue("select * from Item where ItemId in (Select ItemId from SubConRFQSub where VendId = " + Variabl.gVendId + ") ", cmbPartNo, "ItemCode", "ItemId");
    //                        General.Load_ComboBox_DispNValue("select * from Item where ItemId in (Select ItemId from SubConRFQSub where VendId = " + Variabl.gVendId + ") ", cmbMaterialSpecification, "ItemName", "ItemId");
    //                        //General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbPartNo, "ItemCode", "ItemId");
    //                        //General.Load_ComboBox_DispNValue("select * from Item order by ItemName", cmbMaterialSpecification, "ItemCode", "ItemId");
    //                        // General.Load_ComboBox_DispNValue("select * from Item order by DrawingNo", cmbDrawingNo, "DrawingNo", "ItemId");

    //                    }

    //                }
    //                else
    //                {
    //                    General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbPartNo, "ItemCode", "ItemId");
    //                    General.Load_ComboBox_DispNValue("select * from Item order by ItemName", cmbMaterialSpecification, "ItemName", "ItemId");
    //                    // General.Load_ComboBox_DispNValue("select * from Item order by DrawingNo", cmbDrawingNo, "DrawingNo", "ItemId");

    //                }
    //            }

    //        }
    //    }
    //}

