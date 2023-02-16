using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Data;
using MySql.Data.MySqlClient;
using eTrans.Modules;
using System.Windows.Forms;

using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsSupplier
    {
        public void LoadSubContractorMasterDefaults(ComboBox cboBusinessType)
        {
            try
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter();
                DataTable table = new DataTable();
                string tQuery = "";

                tQuery = "select * from  BusinessType where IsActive=false and Supp=true order by BusiTypeName";
                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                table = new DataTable();
                adapter.Fill(table);

                cboBusinessType.DataSource = table;
                cboBusinessType.DisplayMember = "BusiTypeName";
                cboBusinessType.ValueMember = "BusiType";
                cboBusinessType.SelectedIndex = -1;

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        public bool SaveSubContractorMaster(clsVSupplier objVSupplier)
        {
            string tQuery = "";

            tQuery = "insert into Supplier(CstDateStatus,SuppId,VendCode,SuppName,SuppAddr,LstNo,Phone,OpenBal,VATRegNo,CERegNo,BusiType,CstNo,CstDate" +
                     ",Email,Rng,Divi,Commission,Contact,Scope,TDSExmptdAmt,TDSBillval,TDSDeductper,CompanyId,IsActive,TdsDeduct,IsSSI,CreatedBy,CreatedOn)VALUES " +
                    "(" + objVSupplier.CstDateStatus + "," + objVSupplier.SupplierId + ",'" + objVSupplier.VendorCode + "','" + objVSupplier.SupplierName + "','" + objVSupplier.Address + "','" + objVSupplier.LstNo + "','" + objVSupplier.TelNo + "'" +
                    "," + objVSupplier.OBalance + ",'" + objVSupplier.TinNo + "','" + objVSupplier.CExRegNo + "'," + objVSupplier.BusinessType + ",'" + objVSupplier.CstNo + "','" + objVSupplier.CstDate.ToShortDateString() + "'" +
                    ",'" + objVSupplier.Email + "','" + objVSupplier.Range + "','" + objVSupplier.Division + "','" + objVSupplier.Commissionerate + "','" + objVSupplier.ContactPerson + "','" + objVSupplier.SupplyScope + "'," + objVSupplier.TDSExempted + "," + objVSupplier.MaxValue + "," + objVSupplier.TDSDeduct + "" +
                    "," + objVSupplier.CompanyId + "," + objVSupplier.IsActive + "," + objVSupplier.IsTDS + "," + objVSupplier.IsSSI + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "')";

            return (General.Execute_Query(tQuery));
        }


        public bool CountSubContractorDetails()
        {

            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from  Supplier where CompanyId = " + Variabl.gCompanyId + "";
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


        public clsVSupplier GetSubContractorMasterDetails(string tSupplierId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";
            tQuery = "select * from  Supplier where SuppId = " + tSupplierId + " and IsActive = false or IsActive = true";
            //tQuery = "SELECT SM.*,BT.BusiTypeName FROM BusinessType BT INNER JOIN Supplier SM ON BT.BusiType = SM.BusiType where SuppId = " + tSupplierId + " and SM.IsActive = true";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVSupplier objVSupplier = new clsVSupplier();

            objVSupplier.SupplierId = Convert.ToInt32(table.Rows[0]["SuppId"].ToString());
            objVSupplier.VendorCode = table.Rows[0]["VendCode"].ToString();
            objVSupplier.SupplierName = table.Rows[0]["SuppName"].ToString();
            objVSupplier.Address = table.Rows[0]["SuppAddr"].ToString();
            objVSupplier.LstNo = table.Rows[0]["LstNo"].ToString();
            objVSupplier.TelNo = table.Rows[0]["Phone"].ToString();
            objVSupplier.OBalance = Convert.ToDecimal(table.Rows[0]["OpenBal"].ToString());
            objVSupplier.TinNo = table.Rows[0]["VATRegNo"].ToString();
            objVSupplier.CExRegNo = table.Rows[0]["CERegNo"].ToString();
            objVSupplier.BusinessType = Convert.ToInt32(table.Rows[0]["BusiType"].ToString());
            objVSupplier.CstNo = table.Rows[0]["CstNo"].ToString();
            objVSupplier.CstDate = Convert.ToDateTime(table.Rows[0]["CstDate"]);
            objVSupplier.Email = table.Rows[0]["Email"].ToString();

            objVSupplier.Range = table.Rows[0]["Rng"].ToString();
            objVSupplier.Division = table.Rows[0]["Divi"].ToString();
            objVSupplier.Commissionerate = table.Rows[0]["Commission"].ToString();
            objVSupplier.ContactPerson = table.Rows[0]["Contact"].ToString();
            objVSupplier.SupplyScope = table.Rows[0]["Scope"].ToString();

            objVSupplier.TDSExempted = Convert.ToDecimal(table.Rows[0]["TDSExmptdAmt"].ToString());
            objVSupplier.MaxValue = Convert.ToDecimal(table.Rows[0]["TDSBillval"].ToString());
            objVSupplier.TDSDeduct = Convert.ToDecimal(table.Rows[0]["TDSDeductper"].ToString());
            objVSupplier.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());

            objVSupplier.CstDateStatus = Convert.ToInt16(table.Rows[0]["CstDateStatus"]);
            objVSupplier.IsActive = Convert.ToBoolean(table.Rows[0]["IsActive"].ToString());
            objVSupplier.IsTDS = Convert.ToBoolean(table.Rows[0]["TdsDeduct"].ToString());
            objVSupplier.IsSSI = Convert.ToBoolean(table.Rows[0]["IsSSI"].ToString());
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVSupplier.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVSupplier.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVSupplier.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVSupplier.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }
            return objVSupplier;
        }

        public bool UpdateSubContractorMaster(clsVSupplier objVSupplier)
        {
            string tQuery = "";

            tQuery = " UPDATE Supplier SET VendCode='" + objVSupplier.VendorCode + "',SuppName = '" + objVSupplier.SupplierName + "',SuppAddr = '" + objVSupplier.Address + "',LstNo= '" + objVSupplier.LstNo + "',Phone ='" + objVSupplier.TelNo + "',OpenBal=" + objVSupplier.OBalance + "" +
                     ",VATRegNo ='" + objVSupplier.TinNo + "',CERegNo = '" + objVSupplier.CExRegNo + "',BusiType=" + objVSupplier.BusinessType + ",CstNo = '" + objVSupplier.CstNo + "',CstDate = '" + objVSupplier.CstDate.ToShortDateString() + "',Email = '" + objVSupplier.Email + "'" +
                     ",Rng='" + objVSupplier.Range + "',Divi= '" + objVSupplier.Division + "',Commission= '" + objVSupplier.Commissionerate + "',Contact = '" + objVSupplier.ContactPerson + "',Scope= '" + objVSupplier.SupplyScope + "',TDSExmptdAmt=" + objVSupplier.TDSExempted + "" +
                     ",TDSBillval=" + objVSupplier.MaxValue + ",TDSDeductper=" + objVSupplier.TDSDeduct + ",CstDateStatus = " + objVSupplier.CstDateStatus + ",CompanyId = " + objVSupplier.CompanyId + ",IsActive =" + objVSupplier.IsActive + ",TdsDeduct=" + objVSupplier.IsTDS + ",IsSSI=" + objVSupplier.IsSSI + " " +
                    ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn='" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' WHERE SuppId = " + objVSupplier.SupplierId + "";

            return (General.Execute_Query(tQuery));
        }

        public bool DeleteSubContractorMasterDetails(string tSupplierId)
        {
            string tQuery = "";

            tQuery = "delete from Supplier where SuppId = " + tSupplierId + "";
            return (General.Execute_Query(tQuery));
        }

    }
}
