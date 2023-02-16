using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data;
using MySql.Data.MySqlClient;

using eTrans.Modules;
using eTrans.ClassImpl;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsSTN
    {
        public void Laod_GridDetails(DataGridViewComboBoxColumn ItemCode, DataGridViewTextBoxColumn ItemName, DataGridViewTextBoxColumn UOM)
        {
            General.Load_GridCombo1(ItemCode, "select distinct(ItemCode) from Item where Hide=false order by ItemCode");
            //General.Load_GridCombo1(ItemName, "select distinct(ItemName) from Item where Hide=false order by ItemName");
            //General.Load_GridCombo1(UOM, "select MeasureUnit from Item  where Hide=false order by ItemCode");
        }

        public bool SaveStoreAdd(clsVSTN objVSTN, int NoOfItems, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "INSERT INTO StoreAdd (Id,STNno,STNdate,TS,PrepBy,RemAny,CompanyId,NoOfItems,CreatedBy,CreatedOn,StoreId) VALUES " +
                        "(" + objVSTN.Id + ",'" + objVSTN.STNno + "','" + objVSTN.STNdate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + 1 + ",'" + objVSTN.PrepBy + "','" 
                        + objVSTN.RemAny + "'," + objVSTN.CompanyId + "," + NoOfItems + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + 
                        "'," + objVSTN.StoreId + ")";
            }
            else
            {
                tQuery = "UPDATE StoreAdd set Id=" + objVSTN.Id + ",STNno='" + objVSTN.STNno + "',STNdate='" + objVSTN.STNdate.ToString("yyyy/MM/dd hh:mm:ss") + "',TS=" + 1 + ",PrepBy='" + 
                    objVSTN.PrepBy + "',RemAny='" + objVSTN.RemAny + "',CompanyId=" + objVSTN.CompanyId + ",NoOfItems=" + NoOfItems + ",ModifiedBy=" + Variabl.gUserId +
                    ",ModifiedOn='" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',StoreId=" + objVSTN.StoreId + " WHERE Id = " + objVSTN.Id + "";
            }
            return (General.Execute_Query(tQuery));
        }

        public void SaveGridStoreAdd(DataTable tTable, string tDcInvId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                decimal Rate = 0;
                int CategoryCode = General.Retrieve_Id("Select CategoryCode from Item where ItemId = " + dRow["ItemId"] + "");
                if (General.Retrieve_Decimal("Select Rate from StoreAddSub Where Id = (Select Max(Id) from StoreAddSub Where ItemId = " + dRow["ItemId"] + ")") > 0)
                    Rate = General.Retrieve_Decimal("Select Rate from StoreAddSub Where Id = (Select Max(Id) from StoreAddSub Where ItemId = " + dRow["ItemId"] + ")");
                else
                    Rate = General.Retrieve_Decimal("Select Rate from Item where ItemId = " + dRow["ItemId"] + "");

                tQuery = "INSERT INTO StoreAddSub (Id,SlNo,CatC,ItemId,Qty,Rate,BalQty) VALUES " +
                          "(" + dRow["Id"] + "," + dRow["SlNo"] + "," + CategoryCode + "," + dRow["ItemId"] + "," + dRow["Qty"] + "," + Rate + "," + dRow["Qty"] + ")";

                General.Execute_Query(tQuery);
            }
        }

        public bool CountDcInvoice()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select * from StoreAdd where CompanyId = " + Variabl.gCompanyId + "");
            return tResult;
        }


        public clsVSTN GetStoreAdd(string tId)
        {
            clsVSTN objVSTN = new clsVSTN();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from StoreAdd where Id = " + tId + " ");

            if (table.Rows.Count > 0)
            {
                objVSTN.Id = Convert.ToInt32(table.Rows[0]["Id"].ToString());
                objVSTN.STNno = table.Rows[0]["STNno"].ToString();
                objVSTN.STNdate = Convert.ToDateTime(table.Rows[0]["STNdate"].ToString());
                objVSTN.PrepBy = table.Rows[0]["PrepBy"].ToString();
                objVSTN.RemAny = table.Rows[0]["RemAny"].ToString();
                objVSTN.StoreId = Convert.ToInt32(table.Rows[0]["StoreId"].ToString());
                if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
                {
                    objVSTN.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                    objVSTN.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
                }
                if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
                {
                    objVSTN.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                    objVSTN.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
                }

                objVSTN.CompanyId = Variabl.gCompanyId;
            }
            return objVSTN;
        }

        public DataTable GetGridStoreAdd(string tId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from StoreAddSub where Id = " + tId + " order by SlNo");
            return table;
        }

        public DataTable LoadDrwCodeDescriptionDetls(string tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }

        public int add_rec_to_Tabl_AutoCITS()
        {
            int MaxNo;
            string tQuery = "";
            tQuery = "INSERT INTO AutoCITS (TopicTS) VALUES (" + 1 + ")";
            General.Execute_Query(tQuery);
            MaxNo = General.Retrieve_Id("select Max(CurrNo) from AutoCITS where TopicTS=1");
            return MaxNo;
        }

        public bool DeleteStoreAdd(int tId)
        {
            string tQuery = "";
            tQuery = "delete from StoreAdd where Id = " + tId + "";
            return (General.Execute_Query(tQuery));
        }


    }
}
