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
    class clsSalesEnquiryGridDetails
    {
        public void LoadPartMasterDefaults(ComboBox cmbDrawingNo, ComboBox cmbPartNo, ComboBox cmbPartName, ComboBox cmbUOM, ComboBox cmbPartForm, ComboBox cmbPartType, ComboBox cmbRMSpecification)
        {
            try
            {

                //string tQuery = "";
                //MySqlDataAdapter adapter = new MySqlDataAdapter();
                //DataTable table = new DataTable();

                //tQuery = "select CustId, CustName from Customer where IsActive=false and CompanyId = " + Variabl.gCompanyId + " order by CustName";
                //adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                //table = new DataTable();
                //adapter.Fill(table);

                //cboCustomerName.DataSource = table;
                //cboCustomerName.DisplayMember = "CustName";
                //cboCustomerName.ValueMember = "CustId";
                //cboCustomerName.SelectedIndex = -1;
                General.Load_Combo(cmbDrawingNo, "select ItemId,DrawingNo from EnquiryItem order by DrawingNo");
                General.Load_Combo(cmbPartNo, "select ItemId,ItemCode from EnquiryItem order by ItemCode");
                General.Load_Combo1(cmbPartName, "select Distinct (ItemName) from EnquiryItem order by ItemName");
                General.Load_Combo(cmbUOM, "select MeasureCode,MeasureName from Measurement order by MeasureName");
                General.Load_Combo(cmbPartType, "select * from PartType Order By PartType");
                General.Load_Combo(cmbRMSpecification, "select ItemId,ItemCode from Item where  CategoryCode in (Select CategoryCode from Category Where CategoryName like 'Raw Material%') order by ItemCode");
                General.Load_Combo(cmbPartForm, "select Id,PShape from PartShape Order By PShape");

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }









        public bool SavePartMaster(clsVItem objVItem)
        {
            string tQuery = "";

            tQuery = "INSERT INTO EnquiryItem (ItemId,ItemCode,CategoryCode,ItemName,MeasureUnit,Rate,CompanyId,IsActive,HSNCode,PartNo,CompRefNo,NoCompRefNo,DrawingNo,RawMaterialId," +
                "RawMaterialShape,RawMaterialSize_L,RawMaterialSize_W,RawMaterialSize_T,DrawingUnit,PartTypeId,PartFormId,DrawingRevNo,PartRevisionNo,RevisionNotes,RevisionSheetNo,CustId,OneOff,OneTimeOrder,CustOrStandardPart) VALUES " +
                " (" + objVItem.ItemId + ",'" + objVItem.ItemCode.Replace("'", "''") + "'," + objVItem.Category + ",'" + objVItem.ItemName.Replace("'", "''") + "','" + objVItem.Unit + "'" + "," + 
                objVItem.UnitRate + "," + objVItem.CompanyId + "," + objVItem.IsActive + ",'" + objVItem.HSNCode + "','" + objVItem.PartNo + "','" + objVItem.ComponentRef + "'," +
                objVItem.NoCompRefNo + ",'" + objVItem.DrawingNo + "'," + objVItem.RawMaterialId + ",'" + objVItem.RawMaterialShape + "'," + objVItem.RawMaterialSize_L + "," + 
                objVItem.RawMaterialSize_W + "," + objVItem.RawMaterialSize_T + ",'" + objVItem.DrawingUnit + "'," + objVItem.PartTypeId + "," + objVItem.PartShapeId + ",'" +
                objVItem.DrawingRevNo + "','" + objVItem.PartRevNo + "','" + objVItem.RevisionNotes + "','" + objVItem.RevisionSheetNo + "'," + objVItem.CustId + "," + objVItem.OneOff + "," + objVItem.OneTimeOrder + "," + objVItem.CustOrStandardPart + ")";

            return (General.Execute_Query(tQuery));
        }

        public bool SavePartFromItemToEnquiryItem(clsVItem objVItem)
        {
            string tQuery = "";

            tQuery = "INSERT INTO EnquiryItem (ItemId,MainItemId,ItemCode,ItemName,CategoryCode,MeasureUnit,RackNo,ROL,Rate,AltMeasureUnit,IsActive,HSNCode,DrawingNo,DrawingRevNo,CADModelNo," +
            "CADModelDate,PartNo,NoCompRefNo,RawMaterialId,RawMaterialShape,RawMaterialSize_L,RawMaterialSize_W,RawMaterialSize_T,SpecialProcessIds,RmRate,SGST,CGST,IGST,BOM," +
            "RmWeight,BasicCustomsDuty,Cess,LogisticFactor,DrawingUnit,ConsumableSelfLife,UnitConvert,Density,PurchaseUnit,ItemCode2,CompRefNo,CustId,OneOff,OneTimeOrder,PartRevisionNo,RevisionNotes,RevisionSheetNo,CustOrStandardPart) VALUES " +
                " (" + objVItem.ItemId + "," + objVItem.MainItemId + ",'" + objVItem.ItemCode.Replace("'", "''") + "','" + objVItem.ItemName.Replace("'", "''") + "'," + objVItem.Category + "," +
                "'" + objVItem.Unit + "','" + objVItem.RackNo + "'," + objVItem.ROL + "," + objVItem.UnitRate + ",'" + objVItem.AltUnit + "'," + objVItem.IsActive +
                ",'" + objVItem.HSNCode + "','" + objVItem.DrawingNo + "','" + objVItem.DrawingRevNo + "','" + objVItem.CADModelNo + "','" + objVItem.CADModelDate.ToString("yyyy/MM/dd hh:mm:ss") +
                "','" + objVItem.PartNo + "'," + objVItem.NoCompRefNo + "," + objVItem.RawMaterialId + ",'" + objVItem.RawMaterialShape + "'," + objVItem.RawMaterialSize_L +
                "," + objVItem.RawMaterialSize_W + "," + objVItem.RawMaterialSize_T + ",'" + objVItem.SpecialProcessIds + "'," + objVItem.RmRate + "," + objVItem.SGST + "," + objVItem.CGST +
                "," + objVItem.IGST + "," + objVItem.IsBOM + "," + objVItem.RmWeight + "," + objVItem.BasicCustomsDuty + "," + objVItem.Cess + "," + objVItem.LogisticFactor +
                ",'" + objVItem.DrawingUnit + "'," + objVItem.ConsumableSelfLife + "," + objVItem.UnitConvert + "," + objVItem.Density + ",'" + objVItem.PurchaseUnit + "','" + objVItem.ItemCode2 +
                "','" + objVItem.CompRefCode + "'," + Variabl.gSalesEnquiryCustId + "," + objVItem.OneOff + "," + objVItem.OneTimeOrder + ",'" + objVItem.PartRevNo + "','" + objVItem.RevisionNotes + "','" + objVItem.RevisionSheetNo + "'," + objVItem.CustOrStandardPart + ")";
             
            return (General.Execute_Query(tQuery));
        }

        public bool SaveToAssemblyDef(clsVItem objVItem)
        {
            string tQuery = "";

            tQuery = "INSERT INTO EnquirySalesAssemblyDef (AssmblyId,ItemId,UtilQty,SlNo,CustId) VALUES " +
                " (" + Variabl.gSalesEnquiryAssyId + "," + objVItem.ItemId + "," + objVItem.MainItemId + ",'" + objVItem.ItemCode.Replace("'", "''") + "','" + objVItem.ItemName.Replace("'", "''") + "',"  + "')";

            return (General.Execute_Query(tQuery));
        }


        //public bool UpdateMainTable(clsVItem objVItem)
        //{
        //    string tQuery = "";

        //    tQuery = "Update enquirysalessub Set RMType = RMTypeValue  Where ItemId=" + Variabl.gSalesEnquiryItemId + "  and EnquiryId = " + Variabl.gSalesEnquiryId;


        //    return (General.Execute_Query(tQuery));
        //}

        public bool UpdatePartMaster(clsVItem objVItem)
        {
            string tQuery = "";

            tQuery = "Update EnquiryItem Set ItemCode='" + objVItem.ItemCode.Replace("'", "''") + "', CategoryCode = " + objVItem.Category +
                ",ItemName = '" + objVItem.ItemName.Replace("'", "''") + "',MeasureUnit='" + objVItem.Unit + "',Rate = " + objVItem.UnitRate +
                ",CompanyId=" + objVItem.CompanyId + ",IsActive=" + objVItem.IsActive + ",HSNCode ='" + objVItem.HSNCode + "',PartNo='" + objVItem.PartNo +
                "',CompRefNo='" + objVItem.ComponentRef + "',NoCompRefNo=" + objVItem.NoCompRefNo + ",DrawingNo='" + objVItem.DrawingNo + 
                "',RawMaterialId=" + objVItem.RawMaterialId + ",RawMaterialShape='" + objVItem.RawMaterialShape +"',RawMaterialSize_L=" + objVItem.RawMaterialSize_L + 
                ",RawMaterialSize_W=" + objVItem.RawMaterialSize_W + ",RawMaterialSize_T=" + objVItem.RawMaterialSize_T +
                ",DrawingUnit = '" + objVItem.DrawingUnit + "',PartTypeId=" + objVItem.PartTypeId + ",PartFormId=" + objVItem.PartShapeId  + ",CustId=" + Variabl.gSalesEnquiryCustId +
                ",DrawingRevNo='" + objVItem.DrawingRevNo + "',PartRevisionNo='" + objVItem.PartRevNo + "',RevisionNotes='" + objVItem.RevisionNotes + "',RevisionSheetNo='" + objVItem.RevisionSheetNo +
                "',OneOff=" + objVItem.OneOff + ",OneTimeOrder=" + objVItem.OneTimeOrder +
                " Where ItemId=" + objVItem.ItemId;

            return (General.Execute_Query(tQuery));
        }

    }
}
