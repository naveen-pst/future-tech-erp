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
    class clsMiscellenious
    {
       
        public void LoadMiscellenious(ComboBox cboBusinessType)
        {
            try
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter();
                DataTable table = new DataTable();
                string tQuery = "";

                tQuery = "select * from  BusinessType where IsActive=false and Cust=true order by BusiTypeName";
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


        public bool SaveMiscellenious(clsVMiscellenious objVMiscellenious)
        {
            string tQuery = "";

            tQuery = "insert into [ServiceCustomer]([CustId],[CustName],[CustAddr],[CstNo],[VendCode],[Phmail],[VATRegNo],[Email],[BusiType],[OpenBal],[OpenBalPndg],[IsCust],[IsVend],[IsActive],[CompanyId],[TelNo],[TinNo],[OpenBalDate],[CreatedDate],[CreatedBy],[CreatedOn])VALUES " +

                    "(" + objVMiscellenious.CustomerId + ",'" + objVMiscellenious.CustomerName + "','" + objVMiscellenious.Address + "','" + objVMiscellenious.CstNo + "','" + objVMiscellenious.VendorCode + "','" + objVMiscellenious.Phmail + "','" + objVMiscellenious.VATRegNo + "','" + objVMiscellenious.Email + "','" + objVMiscellenious.BusinessType + "'," + objVMiscellenious.OBalance + ",'" + objVMiscellenious.OpenBalPndg + "'" +
                    "," + objVMiscellenious.Customer + "," + objVMiscellenious.Vendor + "," + objVMiscellenious.Active + "," + objVMiscellenious.CompanyId + ",'" + objVMiscellenious.TelNo + "','" + objVMiscellenious.TinNo + "','" + objVMiscellenious.Date + "','" + objVMiscellenious.Date + "'," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "')";
                  
                   

            return (General.Execute_Query(tQuery));
        }

        public bool UpdateMiscellenious(clsVMiscellenious objVMiscellenious)
        {
            string tQuery = "";

            tQuery = " UPDATE [ServiceCustomer] SET [CustId]=" + objVMiscellenious.CustomerId + ",[CustName] = '" + objVMiscellenious.CustomerName + "',[CustAddr] = '" + objVMiscellenious.Address + "',[CstNo]= '" + objVMiscellenious.CstNo + "',[VendCode] ='" + objVMiscellenious.VendorCode + "',[Phmail]='" + objVMiscellenious.OpenBalPndg + "'" +
                     ",[VATRegNo] ='" + objVMiscellenious.VATRegNo + "',[Email]= '" + objVMiscellenious.Email + "',[BusiType] = " + objVMiscellenious.BusinessType + ",[OpenBal] = " + objVMiscellenious.OBalance + ",[OpenBalPndg] = " + objVMiscellenious.CustomerId + ",[IsCust] =" + objVMiscellenious.Customer + ",[IsVend] = " + objVMiscellenious.Vendor + ",[IsActive] = " + objVMiscellenious.Active + ",[CompanyId] = " + objVMiscellenious.CompanyId + ",[TelNo] = '" + objVMiscellenious.TelNo + "',[TinNo] = '" + objVMiscellenious.TinNo + "',[OpenBalDate] = '" + objVMiscellenious.Date + "',[CreatedDate] = '" + objVMiscellenious.Date + "' " +
                      ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn='" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' WHERE [CustId] = " + objVMiscellenious.CustomerId + "";
                     
                   

            return (General.Execute_Query(tQuery));
        }


        public bool CountMiscellenious()
        {
            string tQuery = "";

            tQuery = "Select count(*) as tcount  from  ServiceCustomer where CompanyId =  " + Variabl.gCompanyId + "";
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


        public clsVMiscellenious GetMiscellenious(string tCustomerId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";
            tQuery = "select * from ServiceCustomer where CustId = " + tCustomerId + " and IsActive = false";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVMiscellenious objVMiscellenious = new clsVMiscellenious();

            objVMiscellenious.CustomerId = Convert.ToInt32(table.Rows[0]["CustId"].ToString());
            objVMiscellenious.VendorCode = table.Rows[0]["VendCode"].ToString();
            objVMiscellenious.CustomerName = table.Rows[0]["CustName"].ToString();
            objVMiscellenious.Address = table.Rows[0]["CustAddr"].ToString();
            //objVMiscellenious.LstNo = table.Rows[0]["LSTno"].ToString();
            objVMiscellenious.TelNo = table.Rows[0]["TelNo"].ToString();
            objVMiscellenious.TinNo = table.Rows[0]["TinNo"].ToString();
            objVMiscellenious.OBalance = Convert.ToDecimal(table.Rows[0]["OpenBal"].ToString());
            objVMiscellenious.VATRegNo = Convert.ToInt32(table.Rows[0]["VATRegNo"].ToString());
            //objVMiscellenious.CExRegNo = table.Rows[0]["CERegNo"].ToString();
            objVMiscellenious.BusinessType = Convert.ToInt32(table.Rows[0]["BusiType"].ToString());
            objVMiscellenious.CstNo = table.Rows[0]["CSTno"].ToString();
            //objVMiscellenious.CstDate = Convert.ToDateTime(table.Rows[0]["CstDate"]);
            objVMiscellenious.Email = table.Rows[0]["Email"].ToString();




            objVMiscellenious.Customer = Convert.ToBoolean(table.Rows[0]["IsCust"]);
            objVMiscellenious.Vendor = Convert.ToBoolean(table.Rows[0]["IsVend"]);
            objVMiscellenious.Active = Convert.ToBoolean(table.Rows[0]["IsActive"]);
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVMiscellenious.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVMiscellenious.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVMiscellenious.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVMiscellenious.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }
            return objVMiscellenious;
        }

        public bool DeleteMiscellenious(string tCustomerId, DataTable tTable)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = " delete from CustomerIndirect where CustId = " + dRow["CustId"] + "";
                General.Execute_Query(tQuery);
            }
            
            tQuery = "";
            tQuery = "delete from ServiceCustomer where CustId = " + tCustomerId + "";
            return (General.Execute_Query(tQuery));
        }



       





































    }
}
