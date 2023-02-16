using System;
using System.Collections.Generic;
using System.Text;

using System.Windows.Forms;
using System.Data;
using MySql.Data.MySqlClient;
using eTrans.Modules;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsVendor
    {
        public DataTable ClearVendorMasterGrid()
        {

            string tQuery = "";

            tQuery = "select * from VendorIndirect where VendId =0";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public DataTable ClearCheckedItems()
        {
            string tQuery = "";

            tQuery = "select * from SpecialProcess Order by ProcessName";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public void LoadVendorMasterDefaults(ComboBox cboBusinessType, CheckedListBox chklstVendorMaster)
        {
            try
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter();
                DataTable table = new DataTable();
                string tQuery = "";

                tQuery = "select * from BusinessType where IsActive=false and Vendor=true order by BusiTypeName";
                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                table = new DataTable();
                adapter.Fill(table);

                cboBusinessType.DataSource = table;
                cboBusinessType.DisplayMember = "BusiTypeName";
                cboBusinessType.ValueMember = "BusiType";
                cboBusinessType.SelectedIndex = -1;

                //tQuery = "select * from VendorProcess Order by ProcessDescn";
                //adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                //table = new DataTable();
                //adapter.Fill(table);

                //chklstVendorMaster.DataSource = table;
                //chklstVendorMaster.DisplayMember = "ProcessDescn";
                //chklstVendorMaster.ValueMember = "ProcessId";
                //chklstVendorMaster.SelectedIndex = -1;

                tQuery = "select * from SpecialProcess Order by ProcessName";
                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                table = new DataTable();
                adapter.Fill(table);

                chklstVendorMaster.DataSource = table;
                chklstVendorMaster.DisplayMember = "ProcessName";
                chklstVendorMaster.ValueMember = "SProcessid";
                chklstVendorMaster.SelectedIndex = -1;

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public bool CountMachineMaster()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from  Vendor where CompanyId = " + Variabl.gCompanyId + "";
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

        public clsVVendor GetVendorMasterDetails(string tVendorId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from  Vendor where VendId = " + tVendorId + "";
            //tQuery = "SELECT VM.*,BT.BusiTypeName FROM BusinessType BT INNER JOIN Vendor VM ON BT.BusiType = VM.BusiType where VM.VendId = " + tVendorId + " and VM.IsActive = true";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVVendor objVVendor = new clsVVendor();

            objVVendor.VendorId = Convert.ToInt32(table.Rows[0]["VendId"].ToString());
            objVVendor.VendorCode = table.Rows[0]["VendorRef"].ToString();
            objVVendor.VendorName = table.Rows[0]["VendName"].ToString();
            objVVendor.Address = table.Rows[0]["VendAddr"].ToString();
            objVVendor.LstNo = table.Rows[0]["LSTno"].ToString();
            objVVendor.TelNo = table.Rows[0]["Phone"].ToString();
            objVVendor.OBalance = Convert.ToDecimal(table.Rows[0]["OpenBal"].ToString());
            objVVendor.TinNo = table.Rows[0]["GSTNo"].ToString();
            objVVendor.CExRegNo = table.Rows[0]["CERegNo"].ToString();
            objVVendor.BusinessType = Convert.ToInt32(table.Rows[0]["BusiType"].ToString());
            objVVendor.CstNo = table.Rows[0]["CSTno"].ToString();
            objVVendor.CstDate = Convert.ToDateTime(table.Rows[0]["CstDate"]);
            objVVendor.Email = table.Rows[0]["Email"].ToString();
            objVVendor.PANNo = table.Rows[0]["PANNo"].ToString();
            objVVendor.UTNNo = table.Rows[0]["UTNNo"].ToString();
            objVVendor.DueDays =Convert.ToInt32( table.Rows[0]["DueDays"]);
            objVVendor.Range = table.Rows[0]["Rng"].ToString();
            objVVendor.Division = table.Rows[0]["Divi"].ToString();
            objVVendor.Commissionerate = table.Rows[0]["Commission"].ToString();
            objVVendor.ContactPerson = table.Rows[0]["Contact"].ToString();
            objVVendor.SupplyScope = table.Rows[0]["Scope"].ToString();


            objVVendor.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());

            objVVendor.CstDateStatus = Convert.ToInt16(table.Rows[0]["CstDateStatus"]);
            objVVendor.IsActive = Convert.ToBoolean(table.Rows[0]["IsActive"].ToString());
            objVVendor.IsSSI = Convert.ToBoolean(table.Rows[0]["IsSSI"].ToString());
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVVendor.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVVendor.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVVendor.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVVendor.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }

            objVVendor.MarketPurchase = Convert.ToBoolean(table.Rows[0]["MarketPurchase"].ToString());
            objVVendor.SelectProcess = Convert.ToInt32(table.Rows[0]["SelectProcess"].ToString());
            //objVVendor.Purchase = Convert.ToBoolean(table.Rows[0]["Purchase"].ToString());

            return objVVendor;
        }

        public DataTable GetGridVendorMaster(string tVendorId)
        {

            string tQuery = "";
            tQuery = "select * from VendorIndirect where VendId = " + tVendorId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public bool DeleteVendorMaster(string tVendorId, DataTable tTable)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = " delete from VendorIndirect where VendId = " + dRow["VendId"] + "";
                General.Execute_Query(tQuery);
            }
            tQuery = "";
            tQuery = "delete from Vendor where VendId =  " + tVendorId + "";
            return (General.Execute_Query(tQuery));
        }

        public bool DeleteGridViewVendorMaster(int tVendorMDetailsId)
        {

            string tQuery = "";

            tQuery = " delete from tblVendorMasterDetails where VendorMDetailsId = " + tVendorMDetailsId + "";
            return (General.Execute_Query(tQuery));
        }

        public bool SaveVendorMaster(clsVVendor objVVendor)
        {
            string tQuery = "";
            tQuery = "INSERT INTO Vendor (CstDateStatus,VendId,VendorRef,VendName,VendAddr,LSTno,Phone,OpenBal,GSTNo,CERegNo,BusiType" +
                    ",CSTno,CstDate,Email,PANno,UTNno,Rng,Divi,Commission,Contact,Scope,CompanyId,IsActive,IsSSI,DueDays,CreatedBy,CreatedOn,MarketPurchase,SelectProcess)" +
                    "VALUES (" + objVVendor.CstDateStatus + "," + objVVendor.VendorId + ",'" + objVVendor.VendorCode + "','" + objVVendor.VendorName + "','" + objVVendor.Address + "'" +
                    ",'" + objVVendor.LstNo + "','" + objVVendor.TelNo + "'," + objVVendor.OBalance + ",'" + objVVendor.TinNo + "','" + objVVendor.CExRegNo + "'," + objVVendor.BusinessType + "" +
                    ",'" + objVVendor.CstNo + "','" + objVVendor.CstDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVVendor.Email + "','" + objVVendor.PANNo + "','" + objVVendor.UTNNo + "'" +
                    ",'" + objVVendor.Range + "','" + objVVendor.Division + "','" + objVVendor.Commissionerate + "','" + objVVendor.ContactPerson + "','" + objVVendor.SupplyScope + "'" +
                    "," + objVVendor.CompanyId + "," + objVVendor.IsActive + "," + objVVendor.IsSSI + "," + objVVendor.DueDays + "," + Variabl.gUserId + 
                    ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVVendor.MarketPurchase + ","+ objVVendor.SelectProcess + ")";

            return (General.Execute_Query(tQuery));
        }

        public void SaveGridVendorMaster(DataTable tTable, clsVVendor objVVendor)
        {
            string tQuery = "";

            MySqlCommand cm = new MySqlCommand();
            cm.CommandType = CommandType.Text;
            cm.CommandText = "delete from VendorIndirect where VendId = " + objVVendor.VendorId + "";
            cm.Connection = ModConnection.GeneraloCon;
            cm.ExecuteNonQuery();

            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO VendorIndirect (VendId,AltVendName,AltVendAddr,City,Country,Phone" +
                         ",Email,VATRegNo,CERegNo) VALUES " +
                         "(" + dRow["VendId"] + ",'" + dRow["AltVendName"] + "','" + dRow["AltVendAddr"] + "','" + dRow["City"] + "','" + dRow["Country"] + "'" +
                         ",'" + dRow["Phone"] + "','" + dRow["Email"] + "','" + dRow["VATRegNo"] + "','" + dRow["CERegNo"] + "')";

                General.Execute_Query(tQuery);
            }
        }

        public void SaveVendorProcess(CheckedListBox tTable, clsVVendor objVVendor,bool IsPurchase)
        {
            string tQuery = "";

            MySqlCommand cm = new MySqlCommand();
            cm.CommandType = CommandType.Text;
            if (IsPurchase==true)
                cm.CommandText = "delete from VendorPurchaseDetails where VendorId = " + objVVendor.VendorId + "";
            else
                cm.CommandText = "delete from VendorProcessDetails where VendorId = " + objVVendor.VendorId + "";
            cm.Connection = ModConnection.GeneraloCon;
            cm.ExecuteNonQuery();

            for (int i = 0; i < tTable.CheckedItems.Count; i++)
            {
                DataRow r;
                r = ((DataRowView)tTable.CheckedItems[i]).Row;
                if (IsPurchase == true)
                    tQuery = "INSERT INTO VendorPurchaseDetails (VendorId,CategoryId) VALUES " + "(" + objVVendor.VendorId + "," + r[tTable.ValueMember] + ")";
                else
                    tQuery = "INSERT INTO VendorProcessDetails (VendorId,ProcessId) VALUES " + "(" + objVVendor.VendorId + "," + r[tTable.ValueMember] + ")";
                General.Execute_Query(tQuery);

            }



            //foreach (int item in tTable.CheckedIndices)
            //{
            //    tQuery = "INSERT INTO VendorProcessDetails (VendorId,ProcessId) VALUES " + "(" + objVVendor.VendorId + "," + tTable[item].value  + ")";

            //    General.Execute_Query(tQuery);


            //}

            //foreach (DataRow dRow in tTable.Rows)
            //{
            //    tQuery = "INSERT INTO VendorProcessDetails (VendId,ProcessId) VALUES " + "(" + objVVendor.VendorId + "," + dRow["AltVendName"]  + ")";

            //    General.Execute_Query(tQuery);
            //}
        }

        public bool UpdateVendorMaster(clsVVendor objVVendor)
        {
            string tQuery = "";

            tQuery = " UPDATE Vendor SET VendorRef='" + objVVendor.VendorCode + "',VendName = '" + objVVendor.VendorName + "',VendAddr = '" + objVVendor.Address + "',LstNo= '" + objVVendor.LstNo + "',Phone ='" + objVVendor.TelNo + "',OpenBal=" + objVVendor.OBalance + "" +
                     ",GSTNo ='" + objVVendor.TinNo + "',CERegNo = '" + objVVendor.CExRegNo + "',BusiType=" + objVVendor.BusinessType + ",CstNo = '" + objVVendor.CstNo + "',CstDate = '" + objVVendor.CstDate.ToString("yyyy/MM/dd hh:mm:ss") + "',Email = '" + objVVendor.Email + "'" +
                     ",Rng='" + objVVendor.Range + "',Divi= '" + objVVendor.Division + "',Commission= '" + objVVendor.Commissionerate + "',Contact = '" + objVVendor.ContactPerson + "',Scope= '" + objVVendor.SupplyScope + "',PANNo='" + objVVendor.PANNo + "'" +
                     ",UTNNo='" + objVVendor.UTNNo + "',CstDateStatus = " + objVVendor.CstDateStatus + ",CompanyId = " + objVVendor.CompanyId + ",IsActive =" + objVVendor.IsActive + ",IsSSI=" + objVVendor.IsSSI + " " +
                    ",DueDays = " + objVVendor.DueDays + ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn='" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + 
                    "',MarketPurchase=" + objVVendor.MarketPurchase + ",SelectProcess = " +objVVendor.SelectProcess + " WHERE VendId = " + objVVendor.VendorId + "";

            return (General.Execute_Query(tQuery));
        }

        public void LoadVendorMasterDefaults(ComboBox cboCity, ComboBox cboStae, ComboBox cboContry)
        {
            try
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter();
                DataTable table = new DataTable();
                string tQuery = "";

                tQuery = "select * from  tblCSCity where  IsActive=false order by CodeParameter";
                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                table = new DataTable();
                adapter.Fill(table);

                cboCity.DataSource = table;
                cboCity.DisplayMember = "CodeParameter";
                cboCity.ValueMember = "CodeNo";
                cboCity.SelectedIndex = -1;

                tQuery = "select * from  tblCSState where  IsActive=false order by CodeParameter";
                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                table = new DataTable();
                adapter.Fill(table);

                cboStae.DataSource = table;
                cboStae.DisplayMember = "CodeParameter";
                cboStae.ValueMember = "CodeNo";
                cboStae.SelectedIndex = -1;

                tQuery = "select * from  tblCSContry where  IsActive=false order by CodeParameter";
                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                table = new DataTable();
                adapter.Fill(table);

                cboContry.DataSource = table;
                cboContry.DisplayMember = "CodeParameter";
                cboContry.ValueMember = "CodeNo";
                cboContry.SelectedIndex = -1;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void Set_CheckedItems(CheckedListBox chklstVendorProcess, int VendId)
        {
            DataTable dt = General.Get_DBRec_Details("Select * from VendorProcessDetails Where VendorId = " + VendId);
            foreach (DataRow dr in dt.Rows)
            {
                for (int i = 0; i < chklstVendorProcess.Items.Count; i++)
                {
                    if (dr["ProcessId"].ToString() == ((DataRowView)chklstVendorProcess.Items[i])[0].ToString())
                    {
                        chklstVendorProcess.SetItemChecked(i, true);
                    }
                }
            }
        }
        public void Set_UnChecked(CheckedListBox chklstVendorProcess, int VendId)
        {
            DataTable dt = General.Get_DBRec_Details("Select * from VendorProcessDetails Where VendorId = " + VendId);
            foreach (DataRow dr in dt.Rows)
            {
                for (int i = 0; i < chklstVendorProcess.Items.Count; i++)
                {
                    if (dr["ProcessId"].ToString() == ((DataRowView)chklstVendorProcess.Items[i])[0].ToString())
                    {
                        chklstVendorProcess.SetItemChecked(i, false);
                    }
                }
            }
        }

    }
}
