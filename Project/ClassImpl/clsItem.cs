using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;


namespace eTrans.ClassImpl
{
    class clsItem
    {
        public void LoadPartMasterDefaults(ComboBox cboCategory, ComboBox cbounit, ComboBox cboAltUnit)
        {
            try
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter();
                DataTable table = new DataTable();
                string tQuery = "";

                tQuery = "select * from Category where IsActive=true order by CategoryName";
                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                table = new DataTable();
                adapter.Fill(table);

                cboCategory.DataSource = table;
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryCode";
                cboCategory.SelectedIndex = -1;

                tQuery = "select * from Measurement where IsActive=true order by MeasureName";
                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                table = new DataTable();
                adapter.Fill(table);

                cbounit.DataSource = table;
                cbounit.DisplayMember = "MeasureName";
                cbounit.ValueMember = "MeasureCode";
                cbounit.SelectedIndex = -1;

                tQuery = "select * from Measurement where IsActive=true order by MeasureName";
                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                table = new DataTable();
                adapter.Fill(table);

                cboAltUnit.DataSource = table;
                cboAltUnit.DisplayMember = "MeasureName";
                cboAltUnit.ValueMember = "MeasureCode";
                cboAltUnit.SelectedIndex = -1;

                //General.Load_ComboBox_DispNValue("Select * from PartShape order by PShape", cmbPartForm, "PShape", "Id");

                //tQuery = "Select distinct(Tariffsubhead) from Item where tariffsubhead <> '' and Hide=false order by tariffsubhead Asc";
                //adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                //table = new DataTable();
                //adapter.Fill(table);

                //cboTariffNo.DataSource = table;
                //cboTariffNo.DisplayMember = "tariffsubhead";
                //cboTariffNo.ValueMember = "tariffsubhead";
                //cboTariffNo.SelectedIndex = -1;

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool SavePartMaster(clsVItem objVItem)
        {
            string tQuery = "",TableName="";

            if (Variabl.gItemOpenedFrom == "EnquiryItemGauges")
                TableName = "EnquiryItem";
            else
                TableName = "Item";

            tQuery = "INSERT INTO " + TableName + " (ItemId,ItemCode,CategoryCode,ItemName,MeasureUnit,AltMeasureUnit,Rate,ROL,RmWeight,RackNo,CompanyId,Active,BOM,Hide,HSNCode,SGST,CGST," +
                "IGST,BasicCustomsDuty,Cess,LogisticFactor,PartShapeId,DrawingUnit,ConsumableSelfLife,UnitConvert,Density,CustOrStandardPart,OneOff,DrawingNo," +
                "DrawingRevNo,PartRevisionNo,RevisionNotes,RevisionSheetNo,Createdby,CreatedOn,RawMaterialSize_L,RawMaterialSize_W,RawMaterialSize_T,PartFormId,PartTypeId,FTCode,ProjectId," + 
                "PartlistRevNo,DatasheetRevNo,3DmodelRevNo,OEMdrawingRevNo,ItemNameForAnnexure,MainPartIdForIntermediatePart,NameCharacteristics,CustSlno,AutoGenCustSlno,RefMakeId) VALUES " +
                " (" + objVItem.ItemId + ",'" + objVItem.ItemCode.Replace("'", "''") + "'," + objVItem.Category + ",'" + objVItem.ItemName.Replace("'", "''") + "','" + objVItem.Unit + "'" +
                ",'" + objVItem.AltUnit + "'," + objVItem.UnitRate + "," + objVItem.OrderLevel + "," + objVItem.RMWeight + ",'" + objVItem.RackNo +
                "'," + objVItem.CompanyId + "," + objVItem.IsActive + "," + objVItem.IsBOM + ",0,'" + objVItem.HSNCode + "'," + objVItem.SGST + "," + objVItem.CGST + "," +
                objVItem.IGST + "," + objVItem.BasicCustomsDuty + "," + objVItem.Cess + "," + objVItem.LogisticFactor + "," + objVItem.PartShapeId + ",'" +
                objVItem.DrawingUnit + "','" + objVItem.ConsSelfLife + "'," + objVItem.UnitConvert + "," + objVItem.Density + "," + objVItem.CustOrStandardPart + "," + objVItem.OneOff +
                 ",'" + objVItem.DrawingNo + "','" + objVItem.DrawingRevNo + "','" + objVItem.PartRevNo +
                "','" + objVItem.RevisionNotes + "','" + objVItem.RevisionSheetNo + "'," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," +
                objVItem.RMLength + "," + objVItem.RMWidth + "," + objVItem.RMThickness + "," + objVItem.PartShapeId + "," + objVItem.PartTypeId + "," + objVItem.FTCode +
                "," + objVItem.ProjectId + ",'" + objVItem.PLRevNo + "','" + objVItem.DLRevNo + "','" + objVItem.DModelRevNo + "','" + objVItem.OEMRevNo + "','" + 
                objVItem.ItemNameForAnnexure.Replace("'", "?") + "'," + objVItem.MainPartIdForIntermediatePart + ",'" + objVItem.NameCharacteristics.Replace("'", "?")+"'," + 
                objVItem.CustSlno + ","+ objVItem.AutoGenCustSlno + "," + objVItem.RefMakeId + ")";
            
            return (General.Execute_Query(tQuery));
        }

        public void SaveToGaugeDetails(clsVItem objVItem)
        {
            int EnquiryOrItem = 0;
            if (Variabl.gItemOpenedFrom == "EnquiryItemGauges")
                EnquiryOrItem = 1;
            else
                EnquiryOrItem = 0;

            if (General.Chk_Rec_Exist("Select * from ItemGaugeDetails Where ItemId =" + objVItem.ItemId) == true)
                General.Insert_Update_Delete("Delete from ItemGaugeDetails Where ItemId =" + objVItem.ItemId);

            General.Insert_Update_Delete("INSERT INTO ItemGaugeDetails (ItemId,GaugeGo,GaugeNoGo,GaugeGoTolerance,GaugeNoGoTolerance,GaugeLength,GaugeAngleLength,GaugeSingelOrSplit,GoGaugeLength,NoGoGaugeLength,HandleDia,SourceTable) VALUES " +
                       "(" + objVItem.ItemId + ",'" + objVItem.GaugeGo  + "','" + objVItem.GaugeNoGo + "'," + objVItem.GaugeGoTolerance + "," + objVItem.GaugeNoGoTolerance +
                       "," + objVItem.GaugeLength + "," + objVItem.GaugeAngleLength + "," + objVItem.GaugeSingelOrSplit + "," + objVItem.GoGaugeLength + "," 
                       + objVItem.NoGoGaugeLength + "," + objVItem.HandleDia + "," + EnquiryOrItem + ")");
        }

        public bool UpdatePartMaster(clsVItem objVItem)
        {
            string tQuery = "";
            tQuery = "UPDATE Item SET ItemCode= '" + objVItem.ItemCode.Replace("'", "''") + "',CategoryCode=" + objVItem.Category + 
                ",ItemName='" + objVItem.ItemName.Replace("'", "''") + "',MeasureUnit='" + objVItem.Unit + "',AltMeasureUnit= '" + objVItem.AltUnit + "'" +
                ", Rate= " + objVItem.UnitRate + ",ROL=" + objVItem.OrderLevel + ",RackNo='" + objVItem.RackNo + 
                "',Active = " + objVItem.IsActive + ", BOM=" + objVItem.IsBOM + ",HSNCode='" + objVItem.HSNCode + "',SGST=" + objVItem.SGST + 
                ",CGST=" + objVItem.CGST + ",IGST=" + objVItem.IGST + ",BasicCustomsDuty=" + objVItem.BasicCustomsDuty + ",Cess=" + objVItem.Cess +
                ",LogisticFactor=" + objVItem.LogisticFactor + ",PartShapeId = " + objVItem.PartShapeId + ",DrawingUnit = '" + objVItem.DrawingUnit + 
                "',ConsumableSelfLife='" + objVItem.ConsSelfLife + "',UnitConvert = " + objVItem.UnitConvert + ",Density = " + objVItem.Density + 
                ",CustOrStandardPart = " + objVItem.CustOrStandardPart + ",OneOff = " + objVItem.OneOff  + 
                ",DrawingNo = '" + objVItem.DrawingNo + "',DrawingRevNo = '" + objVItem.DrawingRevNo  + "',PartRevisionNo = '" + objVItem.PartRevNo + 
                "',RevisionNotes = '" + objVItem.RevisionNotes + "',RevisionSheetNo = '" + objVItem.RevisionSheetNo +
                "',ModifiedBy=" + Variabl.gUserId + ",ModifiedOn='" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss")  + "',ProjectId=" + objVItem.ProjectId +
                " ,FTCode = " + objVItem.FTCode + ",PartlistRevNo ='" + objVItem.PLRevNo + "',DatasheetRevNo ='" + objVItem.DLRevNo + "',3DmodelRevNo ='" + objVItem.DModelRevNo +
                "',OEMdrawingRevNo ='" + objVItem.OEMRevNo + "',NameCharacteristics = '" + objVItem.NameCharacteristics.Replace("'", "?") + 
                "',ItemNameForAnnexure = '" + objVItem.ItemNameForAnnexure.Replace("'", "?") + "',MainPartIdForIntermediatePart = "+ objVItem.MainPartIdForIntermediatePart + 
                ",CustSlno = "+ objVItem.CustSlno + ",AutoGenCustSlno = "+ objVItem.AutoGenCustSlno + ",RefMakeId = " + objVItem.RefMakeId + " where ItemId=" + objVItem.ItemId + " ";
            return(General.Execute_Query(tQuery));
        }

        public bool DeletePartMaster(string tItemId)
        {
            if(General.Retrieve_Name("Select C.CategoryName from Category C, Item I Where C.CategoryCode=I.CategoryCode and I.ItemId=" + tItemId)== "Fixtures")
            {
                General.Insert_Update_Delete("Delete from Fixture_Details Where ItemId=" + tItemId);
            }

            string tQuery = "";
            tQuery = "delete from Item where ItemId=" + tItemId + "";           
            return(General.Execute_Query(tQuery));
        }

        public clsVItem GetPartMasterDetails(string tItemId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from Item where ItemId = " + tItemId + " "; 
                // and Hide = false or Hide = true

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVItem objVItem = new clsVItem();

            objVItem.ItemId = Convert.ToInt32(table.Rows[0]["ItemId"].ToString());
            objVItem.ItemCode = table.Rows[0]["ItemCode"].ToString();
            objVItem.Category = Convert.ToInt32(table.Rows[0]["CategoryCode"].ToString());
            objVItem.ItemName = table.Rows[0]["ItemName"].ToString();
            objVItem.HSNCode = (table.Rows[0]["HSNCode"]).ToString();
            objVItem.PLRevNo = table.Rows[0]["PartlistRevNo"].ToString();
            objVItem.DLRevNo = table.Rows[0]["DatasheetRevNo"].ToString();
            objVItem.DModelRevNo = table.Rows[0]["3DmodelRevNo"].ToString();
            objVItem.OEMRevNo = table.Rows[0]["OEMdrawingRevNo"].ToString();
            objVItem.CustSlno = Convert.ToDouble(table.Rows[0]["CustSlno"] == null?0: table.Rows[0]["CustSlno"]);
            objVItem.AutoGenCustSlno = Convert.ToBoolean(table.Rows[0]["AutoGenCustSlno"]);


            objVItem.Unit = table.Rows[0]["MeasureUnit"].ToString();
            objVItem.AltUnit = table.Rows[0]["AltMeasureUnit"].ToString();            
            objVItem.UnitRate = Convert.ToDecimal(table.Rows[0]["Rate"].ToString());
           // objVItem.RMRate = Convert.ToDecimal(table.Rows[0]["RmRate"].ToString());

            // for gst
            objVItem.SGST = Convert.ToDecimal(table.Rows[0]["SGST"].ToString());
            objVItem.CGST = Convert.ToDecimal(table.Rows[0]["CGST"].ToString());
            objVItem.IGST = Convert.ToDecimal(table.Rows[0]["IGST"].ToString());
            //gst ends

            objVItem.BasicCustomsDuty = Convert.ToDecimal(table.Rows[0]["BasicCustomsDuty"].ToString());
            objVItem.Cess = Convert.ToDecimal(table.Rows[0]["Cess"].ToString());
            objVItem.LogisticFactor = Convert.ToDecimal(table.Rows[0]["LogisticFactor"].ToString());
            objVItem.PartShapeId = Convert.ToInt32(Convert.IsDBNull(table.Rows[0]["PartShapeId"]) ? "0" : table.Rows[0]["PartShapeId"]);
            objVItem.ConsSelfLife =Convert.ToDouble( (table.Rows[0]["ConsumableSelfLife"]).ToString());
           
         
           
            objVItem.OrderLevel = Convert.ToDecimal(table.Rows[0]["ROL"].ToString());
            objVItem.RMWeight = Convert.ToDecimal(table.Rows[0]["RmWeight"].ToString());
           // objVItem.TariffNo = table.Rows[0]["TariffSubHead"].ToString();
            objVItem.RackNo = table.Rows[0]["RackNo"].ToString();
            objVItem.IsBOM = Convert.ToBoolean(table.Rows[0]["BOM"]);
            objVItem.IsActive = Convert.ToBoolean(table.Rows[0]["Active"]);
            objVItem.UnitConvert = Convert.ToDouble(table.Rows[0]["UnitConvert"]);
            objVItem.DrawingUnit = (table.Rows[0]["DrawingUnit"]).ToString();
            objVItem.Density = Convert.ToDouble(table.Rows[0]["Density"]);
            objVItem.CustOrStandardPart = Convert.ToInt32(table.Rows[0]["CustOrStandardPart"]);
            objVItem.CustId = Convert.ToInt32(table.Rows[0]["CustId"]);
            objVItem.CompRefCode = table.Rows[0]["CompRefNo"].ToString();
            objVItem.OneOff = Convert.ToBoolean(table.Rows[0]["OneOff"]);
            if(table.Rows[0]["RawMaterialId"].ToString()==null)
            {
                objVItem.RawMaterialId = Convert.ToInt32(table.Rows[0]["RawMaterialId"]);
            }
            else
            {
                objVItem.RawMaterialId = 0;
            }

            objVItem.DrawingNo = table.Rows[0]["DrawingNo"].ToString();
            objVItem.DrawingRevNo = table.Rows[0]["DrawingRevNo"].ToString();
            objVItem.PartRevNo = table.Rows[0]["PartRevisionNo"].ToString();
            objVItem.RevisionNotes = table.Rows[0]["RevisionNotes"].ToString();
            objVItem.RevisionSheetNo = table.Rows[0]["RevisionSheetNo"].ToString();
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVItem.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVItem.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVItem.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVItem.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }

            objVItem.RMLength = Convert.ToDouble(table.Rows[0]["RawMaterialSize_L"]);
            objVItem.RMWidth = Convert.ToDouble(table.Rows[0]["RawMaterialSize_W"]);
            objVItem.RMThickness = Convert.ToDouble(table.Rows[0]["RawMaterialSize_T"]);
            objVItem.FTCode = Convert.ToInt32(table.Rows[0]["FTCode"]);
            objVItem.ProjectId = Convert.ToInt32(table.Rows[0]["ProjectId"]);
            objVItem.ItemNameForAnnexure = table.Rows[0]["ItemNameForAnnexure"].ToString().Replace("?", "'");
            objVItem.NameCharacteristics = table.Rows[0]["NameCharacteristics"].ToString().Replace("?", "'");
            objVItem.MainPartIdForIntermediatePart = Convert.ToInt32(table.Rows[0]["MainPartIdForIntermediatePart"]);
            objVItem.RefMakeId = Convert.ToInt32(table.Rows[0]["RefMakeId"]);

            return objVItem;
        }

        public bool CountProductDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from Item where CompanyId = " + Variabl.gCompanyId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public bool GetItemDetails(TextBox txtItemCode)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from  Item where ItemCode='" + txtItemCode.Text + "'";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
       

    }
}
