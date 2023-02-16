using System;
using System.Collections.Generic;
using System.Text;

using System.Data;
using MySql.Data.MySqlClient;
using eTrans.Modules;
using System.Windows.Forms;

using eTrans.ClassDomain;


namespace eTrans.ClassImpl
{
    class clsCustomer
    {
        public DataTable ClearCustomerMasterGrid()
        {          

            string tQuery = "";

            tQuery = "select * from CustomerIndirect where CustId = 0";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
          
            return table;
        }

        public void LoadCustomerMasterDefaults(ComboBox cboBusinessType)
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

        public bool SaveCustomerMaster(clsVCustomer objVCustomer)
        {
            string tQuery = "";
            tQuery = "insert into Customer(CstDateStatus,CustId,VendCode,CustName,CustAddr,LSTno,Phone,OpenBal,GSTno,CERegNo,BusiType,CstNo,CstDate" +
                              ",Email,Rng,Divi,Commission,Contact,Scope,TDSExmptdAmt,TDSBillval,TDSDeductper,CompanyId,IsActive,TdsDeduct,CreatedBy,CreatedOn,CustReff)VALUES " +
                             "(" + objVCustomer.CstDateStatus + "," + objVCustomer.CustomerId + ",'" + objVCustomer.VendorCode + "','" + objVCustomer.CustomerName + "','" + objVCustomer.Address + "','" + objVCustomer.LstNo + "','" + objVCustomer.TelNo + "'" +
                             "," + objVCustomer.OBalance + ",'" + objVCustomer.TinNo + "','" + objVCustomer.CExRegNo + "'," + objVCustomer.BusinessType + ",'" + objVCustomer.CstNo + "','" + objVCustomer.CstDate.ToString("yyyy/MM/dd hh:mm:ss") + "'" +
                             ",'" + objVCustomer.Email + "','" + objVCustomer.Range + "','" + objVCustomer.Division + "','" + objVCustomer.Commissionerate + "','" + objVCustomer.ContactPerson + "','" + objVCustomer.SupplyScope + "'," + objVCustomer.TDSExempted + "," + objVCustomer.MaxValue + "," + objVCustomer.TDSDeduct + "" +
                             "," + objVCustomer.CompanyId + "," + objVCustomer.IsActive + "," + objVCustomer.IsTDS + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVCustomer.VendorCode + "')";

            return (General.Execute_Query(tQuery));
        }

        public void SaveGridCustomerMaster(DataTable tTable, clsVCustomer objVCustomer)
        {
            string tQuery = "";

            General.Insert_Update_Delete("delete from CustomerIndirect where CustId = " + objVCustomer.CustomerId + "");


            foreach (DataRow dRow in tTable.Rows)
            {

                tQuery = "INSERT INTO CustomerIndirect (CustId,AltCustName,AltCustAddr,City,Country,Phone" +
                                  ",Email,VATRegNo,CERegNo) VALUES " +
                                  "(" + dRow["CustId"] + ",'" + dRow["AltCustName"] + "','" + dRow["AltCustAddr"] + "','" + dRow["City"] + "','" + dRow["Country"] + "'" +
                                  ",'" + dRow["Phone"] + "','" + dRow["Email"] + "','" + dRow["VATRegNo"] + "','" + dRow["CERegNo"] + "')";

                General.Execute_Query(tQuery);
            }
        }           

        public bool UpdateCustomerMaster(clsVCustomer objVCustomer)
        {
            string tQuery = "";

            tQuery = " UPDATE Customer SET VendCode='" + objVCustomer.VendorCode + "',CustName = '" + objVCustomer.CustomerName + "',CustAddr = '" + objVCustomer.Address + "',LSTno= '" + objVCustomer.LstNo + "',Phone ='" + objVCustomer.TelNo + "',OpenBal=" + objVCustomer.OBalance + "" +
                      ",GSTno ='" + objVCustomer.TinNo + "',CERegNo = '" + objVCustomer.CExRegNo + "',BusiType= " + objVCustomer.BusinessType + ",CSTno = '" + objVCustomer.CstNo + "',CstDate = '" + objVCustomer.CstDate.ToString("yyyy/MM/dd hh:mm:ss") + "',Email = '" + objVCustomer.Email + "'" +
                      ",Rng='" + objVCustomer.Range + "',Divi= '" + objVCustomer.Division + "',Commission= '" + objVCustomer.Commissionerate + "',Contact = '" + objVCustomer.ContactPerson + "',Scope= '" + objVCustomer.SupplyScope + "',TDSExmptdAmt=" + objVCustomer.TDSExempted + "" +
                      ",TDSBillval=" + objVCustomer.MaxValue + ",TDSDeductper=" + objVCustomer.TDSDeduct + ",CstDateStatus = " + objVCustomer.CstDateStatus + ",CompanyId = " + objVCustomer.CompanyId + ",IsActive =" + objVCustomer.IsActive + ",TdsDeduct=" + objVCustomer.IsTDS + " " +
                     ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',CustReff = '" + objVCustomer.VendorCode + "'  WHERE CustId = " + objVCustomer.CustomerId + "";

            return (General.Execute_Query(tQuery));
        }

        public bool DeleteCustomerMasterDetails(string tCustomerId, DataTable tTable)
        {
            string tQuery = "";

            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = " delete from CustomerIndirect where CustId = " + dRow["CustId"] + "";
                General.Execute_Query(tQuery);
            }
            tQuery = "";
            tQuery = "delete from Customer where CustId = " + tCustomerId + "";
            return (General.Execute_Query(tQuery));
        }

        public bool CountCustomerMasterDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from  Customer where CompanyId =  " + Variabl.gCompanyId + "";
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

        public clsVCustomer GetCustomerMasterDetails(string tCustomerId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";
            tQuery = "select * from Customer where CustId = " + tCustomerId + " and IsActive = false or IsActive = true";           
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVCustomer objVCustomer = new clsVCustomer();

            objVCustomer.CustomerId = Convert.ToInt32(table.Rows[0]["CustId"].ToString());
            objVCustomer.VendorCode = table.Rows[0]["VendCode"].ToString();
            objVCustomer.CustomerName = table.Rows[0]["CustName"].ToString();
            objVCustomer.Address = table.Rows[0]["CustAddr"].ToString();
            objVCustomer.LstNo = table.Rows[0]["LSTno"].ToString();
            objVCustomer.TelNo = table.Rows[0]["Phone"].ToString();
            objVCustomer.OBalance = Convert.ToDecimal(table.Rows[0]["OpenBal"].ToString());
            objVCustomer.TinNo = table.Rows[0]["GSTno"].ToString();
            objVCustomer.CExRegNo = table.Rows[0]["CERegNo"].ToString();
            objVCustomer.BusinessType = Convert.ToInt32(table.Rows[0]["BusiType"].ToString());
            //objVCustomer.CstNo = table.Rows[0]["CSTno"].ToString();
            //objVCustomer.CstDate = Convert.ToDateTime(table.Rows[0]["CstDate"]);
            objVCustomer.Email = table.Rows[0]["Email"].ToString();

            objVCustomer.Range = table.Rows[0]["Rng"].ToString();
            objVCustomer.Division = table.Rows[0]["Divi"].ToString();
            objVCustomer.Commissionerate = table.Rows[0]["Commission"].ToString();
            objVCustomer.ContactPerson = table.Rows[0]["Contact"].ToString();
            objVCustomer.SupplyScope = table.Rows[0]["Scope"].ToString();

            objVCustomer.TDSExempted = Convert.ToDecimal(table.Rows[0]["TDSExmptdAmt"].ToString());
            objVCustomer.MaxValue = Convert.ToDecimal(table.Rows[0]["TDSBillval"].ToString());
            objVCustomer.TDSDeduct = Convert.ToDecimal(table.Rows[0]["TDSDeductper"].ToString());           
            objVCustomer.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());

            objVCustomer.CstDateStatus = Convert.ToInt16(table.Rows[0]["CstDateStatus"]);
            objVCustomer.IsActive = Convert.ToBoolean(table.Rows[0]["IsActive"]);
            objVCustomer.IsTDS = Convert.ToBoolean(table.Rows[0]["TdsDeduct"]);
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVCustomer.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVCustomer.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVCustomer.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVCustomer.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }
            return objVCustomer;
        }

        public DataTable GetGridCustomerMaster(string tCustomerId)
        {
            string tQuery = "";
            tQuery = "select * from CustomerIndirect where CustId = " + tCustomerId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);            
            return table;
        }


        public bool DeleteGridViewCustomerMaster(int tCustomerMDetailsId)
        {
            string tQuery = "";

            tQuery = " delete from tblCustomerMasterDetails where CustomerMDetailsId = " + tCustomerMDetailsId + "";
            return (General.Execute_Query(tQuery));

        }

    }
}
