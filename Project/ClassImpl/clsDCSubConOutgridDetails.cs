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
    class clsDCSubConOutgridDetails
    {
        public void LoadComboDefaults(ComboBox cmbProcesName, ComboBox CmbProcessSpecification, ComboBox cmbItemCode, ComboBox cmbItemName,ComboBox cmbFTPartcode)
        {

            try
            {
                
                //General.Load_ComboBox_DispNValue("select IT.ItemId,IT.ItemCode,SCQ.QuoteId from EnquiryItem IT,SubconquoteSub SCQ where IT.ItemId=SCQ.ItemId and QuoteId=" + cmbQuote.SelectedValue + " order by ItemCode", cmbItemCode, "ItemCode", "ItemId");
                //General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbItemCode, "ItemCode", "ItemId");
                General.Load_Combo(cmbItemCode, "select ItemId,ItemCode  from Item where ItemId in (select ItemId from subconposub where PoId =(select POId from subconpo where POId = " + Variabl.gPONo + "))");


                General.Load_ComboBox_DispNValue("select * from Item order by ItemName", cmbItemName, "ItemName", "ItemId");
                General.Load_Combo(cmbProcesName, "select ProcID,ProcName from Process order by ProcName");
                General.Load_Combo(CmbProcessSpecification, "select SProcessid,ProcessName from SpecialProcess order by ProcessName");
                General.Load_ComboBox_DispNValue("select * from Item order by CompRefNo", cmbFTPartcode, "CompRefNo", "ItemId");
                //General.Load_Combo(CmbWoNo, "select DcId,WONo from dcincomingSub where DcId in (Select DcId from dcincoming where PoNo='" + Variabl.gPONo + "') and WONo>0  ");

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        //public void LoadComboDefaults(ComboBox cmbUOM, ComboBox cmbItemCode, ComboBox cmbItemName, ComboBox CmbWoNo)
        //{
        //    General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
        //    if (Convert.ToInt32(Variabl.gDcId) > 0 && (Variabl.gCustId) > 0 && (Convert.ToString(Variabl.gWoNo)) != "")
        //    {
        //        General.Load_ComboBox_DispNValue("select * from dcincomingsub where DcId in  (select DcId from DcIncoming where custid=" + Variabl.gCustId + " and DcId='" + Variabl.gDcId + "' and DcTally = 0 )  And BalQty>0  order by WONo", CmbWoNo, "WONo", "DcId");

        //    }
        //    else if (General.Chk_Rec_Exist("Select NameId from ItemSub where NameId= " + Variabl.gCustId + "") == true)
        //    {
        //        General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbItemCode, "ItemCode", "ItemId");
        //        General.Load_ComboBox_DispNValue("select * from Item order by ItemName", cmbItemName, "ItemCode", "ItemId");


        //    }

        //}
        public void LoadComboDefaultsPoLab(ComboBox cmbUOM, ComboBox cmbItemCode, ComboBox cmbItemName)
        {
            General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
            if (Convert.ToInt32(Variabl.gPoNo) > 0 && (Variabl.gCustId) > 0)
            {
                {


                    DataTable TablePoLab = General.Get_DBRec_Details("select * from LabPo where PoId=" + Variabl.gPoNo + " And CustId= " + Variabl.gCustId + " ");
                    int PoId = Convert.ToInt32(TablePoLab.Rows[0]["PoId"]);
                    //string WoNo = (TablePoDC.Rows[0]["WONo"]).ToString();
                    DataTable tab = General.Get_DBRec_Details("select * from LabPoSub where PoId=" + Variabl.gPoNo + " And Qty>0 And QtyToSend>0 And  ItemId>0 ");
                    int a = tab.Rows.Count;
                    if (a > 0)
                    {
                        for (int i = 0; i < a; i++)
                        {

                            int ItemId = Convert.ToInt32((tab.Rows[0]["ItemId"]).ToString());
                            double SlNo = Convert.ToDouble((tab.Rows[0]["SlNo"]).ToString());
                            {
                                General.Load_ComboBox_DispNValue("select  * from Item where ItemId in (Select ItemId from LabPoSub  where PoId=" + Variabl.gPoNo + " And ItemId= " + ItemId + " And SlNo=" + SlNo + " And Qty>0  ) ", cmbItemCode, "ItemCode", "ItemId");
                                General.Load_ComboBox_DispNValue("select * from Item where ItemId in (Select ItemId from LabPoSub  where  PoId=" + Variabl.gPoNo + " And ItemId= " + ItemId + " And SlNo=" + SlNo + " And Qty>0  ) ", cmbItemName, "ItemName", "ItemId");
                            }
                        }
                    }

                    else if (General.Chk_Rec_Exist("Select NameId from ItemSub where NameId= " + Variabl.gCustId + "") == true)
                    {
                        General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbItemCode, "ItemCode", "ItemId");
                        General.Load_ComboBox_DispNValue("select * from Item order by ItemName", cmbItemName, "ItemCode", "ItemId");
                    }

                }

                //DataTable Table = General.Get_DBRec_Details(" select * from labposub where PoId= " + Variabl.gPoNo + "  ");


                //General.Load_ComboBox_DispNValue("select * from dcincomingsub where DcId in  (select DcId from DcIncoming where custid=" + Variabl.gCustId + " and DcId='" + Variabl.gDcId + "' and DcTally = 0 )  And BalQty>0  order by WONo", CmbWoNo, "WONo", "DcId");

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

            if (Convert.ToInt32(Variabl.gDcId) > 0 && (Variabl.gCustId) > 0)
            {
                General.Load_ComboBox_DispNValue("select * from dcincomingsub where DcId =" + Variabl.gDcId + "   And BalQty>0  order by WONo", CmbWoNo, "WONo", "DcId");

            }
            else if (General.Chk_Rec_Exist("Select NameId from ItemSub where NameId= " + Variabl.gCustId + "") == true)
            {
                General.Load_ComboBox_DispNValue("select * from Item order by ItemCode", cmbItemCode, "ItemCode", "ItemId");
                General.Load_ComboBox_DispNValue("select * from Item order by ItemName", cmbItemName, "ItemCode", "ItemId");


            }


        }
        public void LoadComboDefaultsPo(ComboBox cmbUOM, ComboBox cmbItemCode, ComboBox cmbItemName, ComboBox CmbWoNo)
        {

            if (Variabl.gDcId != "")
            {
                General.Load_ComboBox_DispNValue("select * from dcincomingsub where DcId = (select DcId from DcIncoming where  DcId=" + Variabl.gDcId + "  and DcTally = 0 )  And BalQty>0  order by WONo", CmbWoNo, "WONo", "DcId");

            }
            else
            {
                if (Convert.ToInt32(Variabl.gPOId) > 0)
                {

                    General.Load_ComboBox_DispNValue("select * from dcincomingsub where DcId in  (select DcId from DcIncoming where custid=" + Variabl.gCustId + " and PoNo='" + Variabl.gPOId + "' and DcTally = 0 )  And BalQty>0  order by WONo", CmbWoNo, "WONo", "DcId");

                }
            }





        }



        public void LoadComboDefaultsPoItemINDC(ComboBox cmbUOM, ComboBox cmbItemCode, ComboBox cmbItemName)
        {


            General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
            if ((Variabl.gWorkOrderNo) != "")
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
            


        }




    }
}
