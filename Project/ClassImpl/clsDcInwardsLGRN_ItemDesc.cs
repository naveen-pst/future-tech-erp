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
    class clsDcInwardsLGRN_ItemDesc
    {

        public void LoadComboDefaults(ComboBox cmbShape, ComboBox cmbUOM, ComboBox cmbRMSpec)
        {
            try
            {
                General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
                General.Load_ComboBox_DispNValue("select * from PartShape order by PShape", cmbShape, "PShape", "Id");
                General.Load_ComboBox_DispNValue("select I.ItemId,I.ItemCode from Item I, ItemRMDetails IR Where I.ItemId=IR.RMId and IR.RefCompId=" + Variabl.gItemId + 
                    " and I.CategoryCode = (Select CategoryCode from Category Where CategoryName like '%RAW MATERIAL%' ) order by I.ItemCode", cmbRMSpec, "ItemCode", "ItemId");
               
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool SaveItemDesc(clsVDcInwardsLGRN_ItemDesc objVItemDesc,Button btnAdd)
        {
            string tQuery = "";
             if (Variabl.gGridAddOrUpdate == true)
             {
                 tQuery = "INSERT INTO DcIncomingSubItemDesc (DCId,ItemId,UOM,Qty,ShapeId,CompoPerBlock,BlockAsPerReqmt,Length,Width,Thickness,Remarks,BatchNo,CompanyId,RMSpecification) VALUES " +
                    " (" + objVItemDesc.DCId + "," + objVItemDesc.ItemId+ ",'" + objVItemDesc.UOM + "'," + objVItemDesc.Qty+ "," + objVItemDesc.ShapeId + "," + objVItemDesc.CompoPerBlock +
                    "," + objVItemDesc.BlockAsPerReqmt + "," + objVItemDesc.Length + "," + objVItemDesc.Width + "," + objVItemDesc.Thickness + ",'" + objVItemDesc.Remarks +
                    "','" + objVItemDesc.BatchNo + "'," + objVItemDesc.CompanyId + "," + objVItemDesc.Specification + ")";
             }
            else
            {
                  tQuery = "UPDATE DcIncomingSubItemDesc SET UOM='" + objVItemDesc.UOM + "',Qty = " + objVItemDesc.Qty + 
                      ",ShapeId =" + objVItemDesc.ShapeId + ",CompoPerBlock=" + objVItemDesc.CompoPerBlock + ",BlockAsPerReqmt = " + objVItemDesc.BlockAsPerReqmt + ",Length=" + objVItemDesc.Length +
                    ",Width =" + objVItemDesc.Width + ",Thickness=" + objVItemDesc.Thickness + ",Remarks = '" + objVItemDesc.Remarks + "',BatchNo = '" + objVItemDesc.BatchNo + "',RMSpecification = '" + objVItemDesc.Specification +
                    "',CompanyId=" + objVItemDesc.CompanyId + " WHERE DCId = " + objVItemDesc.DCId + " and ItemId=" + objVItemDesc.ItemId + " and BatchNo = '" + objVItemDesc.BatchNo + "' "  ;
            }

            return (General.Execute_Query(tQuery));
        }
    }
}
