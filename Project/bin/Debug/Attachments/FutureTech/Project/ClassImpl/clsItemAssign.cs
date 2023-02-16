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
    class clsItemAssign
    {
        string SubTable = "";
        public void LoadAssignToDefaults(DataGridViewComboBoxColumn tName, string tType)
        {
            try
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter();
                DataTable table = new DataTable();
                string tQuery = "";
                if (tType == "Customer")
                {
                    tQuery = "select CustId, CustName from Customer where  IsActive=false order by CustName";
                    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                    table = new DataTable();
                    adapter.Fill(table);

                    tName.DataSource = table;
                    tName.DisplayMember = "CustName";
                    //tName.ValueMember = "CustId";
                }

                if (tType == "Supplier")
                {
                    tQuery = "select SuppId, SuppName from Supplier where IsActive=false order by SuppName";
                    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                    table = new DataTable();
                    adapter.Fill(table);

                    tName.DataSource = table;
                    tName.DisplayMember = "SuppName";
                    //tName.ValueMember = "SuppId";
                }

                if (tType == "Vendor")
                {
                    tQuery = "select VendId, VendName from Vendor where IsActive=false order by VendName";
                    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                    table = new DataTable();
                    adapter.Fill(table);

                    tName.DataSource = table;
                    tName.DisplayMember = "VendName";
                    //tName.ValueMember = "VendId";
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public DataTable LoadAssignToCustomer(string tItemId)
        {
            DataTable table = new DataTable();
            try
            {
                if (Variabl.gAssignToEnquiryItemSub == true)
                    SubTable = "EnquiryItemSub";
                else
                    SubTable = "ItemSub";

                DataColumn dataColumn = new DataColumn();
                dataColumn.ColumnName = "DataBase";
                dataColumn.DefaultValue = "Yes";

                string tQuery = "";
                tQuery = "Select * from " + SubTable + " Ta Where ClassId=1 and ItemId=" + tItemId + "";
                MySqlDataAdapter adapter = new MySqlDataAdapter();
                

                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                adapter.Fill(table);
                table.Columns.Add(dataColumn);
               
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
            return table;
        }

        public DataTable LoadCustName(string tNameId)
        {
            string tQuery = "";
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            tQuery = "select CustId,CustName from customer where CustId=" + tNameId + "";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);
            return table;
        }

        public DataTable LoadAssignToSupplier(string tItemId)
        {
            DataTable table = new DataTable();
            try
            {
                if (Variabl.gAssignToEnquiryItemSub == true)
                    SubTable = "EnquiryItemSub";
                else
                    SubTable = "ItemSub";

                DataColumn dataColumn = new DataColumn();
                dataColumn.ColumnName = "DataBase";
                dataColumn.DefaultValue = "Yes";

                string tQuery = "";
                tQuery = "Select * from " + SubTable + " Where ClassId=2 and ItemId=" + tItemId + "";
                MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
               
                adapter.Fill(table);
                table.Columns.Add(dataColumn);
                
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
            return table;
        }

        public DataTable LoadSuppName(string tNameId)
        {
            string tQuery = "";
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            tQuery = "select SuppId,SuppName from Supplier where SuppId=" + tNameId + "";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);
            return table;
        }

        public DataTable LoadAssignToVendor(string tItemId)
        {
            DataTable table = new DataTable();
            try
            {
                if (Variabl.gAssignToEnquiryItemSub == true)
                    SubTable = "EnquiryItemSub";
                else
                    SubTable = "ItemSub";

                DataColumn dataColumn = new DataColumn();
                dataColumn.ColumnName = "DataBase";
                dataColumn.DefaultValue = "Yes";

                string tQuery = "";
                tQuery = "Select * from " + SubTable + " Where ClassId=3 and ItemId=" + tItemId + "";
                MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
               
                adapter.Fill(table);
                table.Columns.Add(dataColumn);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
            return table;
        }

        public DataTable LoadVendName(string tNameId)
        {
            string tQuery = "";
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            tQuery = "select VendId,VendName from Vendor where VendId=" + tNameId + "";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);
            return table;
        }

        public DataTable ClearAssignToGrid()
        {
            if (Variabl.gAssignToEnquiryItemSub == true)
                SubTable = "EnquiryItemSub";
            else
                SubTable = "ItemSub";

            DataColumn dataColumn = new DataColumn();

            dataColumn.ColumnName = "DataBase";
            dataColumn.DefaultValue = "No";

            string tQuery = "";
            tQuery = "select * from " + SubTable + " where Id =0";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            table.Columns.Add(dataColumn);
            return table;
        }

        public void SaveGridAssignTo(DataTable tTable, string tType)
        {
            string tQuery = "";
            string Ref = "";
            string CompRef = "";
            string CompRefCode = "";
            

            if (Variabl.gAssignToEnquiryItemSub == true)
                SubTable = "EnquiryItemSub";
            else
                SubTable = "ItemSub";

            foreach (DataRow dRow in tTable.Rows)
            {
                if (dRow["DataBase"].ToString() == "No")
                {
                    if (tType == "Customer")
                    {
                        Ref = General.Retrieve_Name("Select CustReff from Customer where CustId = " + dRow["NameId"] + "");
                        CompRef = General.Retrieve_Name("Select CompRefCode from " + SubTable + " where NameId = " + dRow["NameId"] + " and ClassId = 1 order by ItemId Desc");
                      if (CompRef != "")
                      {
                          CompRefCode = CompRef.Substring(CompRef.Length - 4);
                          CompRefCode = Ref + "." + (Convert.ToDouble(CompRefCode) + 1).ToString("0000");
                      }
                      else
                      {
                          CompRefCode = Ref + ".0001";
                      }

                      tQuery = "INSERT INTO " + SubTable + " (ItemId,NameId,Rate,ClassId,CompRefCode) VALUES " +
                                 "(" + dRow["ItemId"] + ",'" + dRow["NameId"] + "'," + dRow["Rate"] + ",1,'"+ CompRefCode +"')";

                        General.Execute_Query(tQuery);
                    }
                    else if(tType == "Supplier")
                    {
                        tQuery = "INSERT INTO " + SubTable + " (ItemId,NameId,Rate,ClassId,CompRefCode) VALUES " +
                                 "(" + dRow["ItemId"] + ",'" + dRow["NameId"] + "'," + dRow["Rate"] + ",2,'" + CompRefCode + "')";

                        General.Execute_Query(tQuery);
                    }
                    else if (tType == "Vendor")
                    {
                        tQuery = "INSERT INTO " + SubTable + " (ItemId,NameId,Rate,ClassId,CompRefCode) VALUES " +
                                 "(" + dRow["ItemId"] + ",'" + dRow["NameId"] + "'," + dRow["Rate"] + ",3,'" + CompRefCode + "')";

                        General.Execute_Query(tQuery);
                    }
                }
                else if (dRow["DataBase"].ToString() == "Yes")
                {
                    if (tType == "Customer")
                    {
                        tQuery = "UPDATE " + SubTable + " SET NameId= '" + dRow["NameId"] + "',Rate= " + dRow["Rate"] + ",ClassId=1,CompRefCode = '" + dRow["CompRefCode"] + "' WHERE Id = " + dRow["Id"] + " and ItemId = " + dRow["ItemId"] + "";

                        General.Execute_Query(tQuery);
                    }
                    else if (tType == "Supplier")
                    {
                        tQuery = "UPDATE " + SubTable + " SET NameId= '" + dRow["NameId"] + "',Rate= " + dRow["Rate"] + ",ClassId=2,CompRefCode = '" + dRow["CompRefCode"] + "' WHERE Id = " + dRow["Id"] + " and ItemId = " + dRow["ItemId"] + "";

                       General.Execute_Query(tQuery);
                    }
                    else if (tType == "Vendor")
                    {
                        tQuery = "UPDATE " + SubTable + " SET NameId= '" + dRow["NameId"] + "',Rate= " + dRow["Rate"] + ",ClassId=3,CompRefCode = '" + dRow["CompRefCode"] + "' WHERE Id = " + dRow["Id"] + " and ItemId = " + dRow["ItemId"] + "";
                     
                        General.Execute_Query(tQuery);                       
                    }
                }
            }           
        }

        public bool DeleteGridViewAssignTo(int tId)
        {
            if (Variabl.gAssignToEnquiryItemSub == true)
                SubTable = "EnquiryItemSub";
            else
                SubTable = "ItemSub";

            string tQuery = "";

            tQuery = " delete from " + SubTable + " where Id = " + tId + "";
            return (General.Execute_Query(tQuery));

        }

        public DataTable LoadCusId(string tName)
        {
            string tQuery = "";
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            tQuery = "select CustId from Customer where CustName='" + tName + "'";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);
            return table;
        }


        public DataTable LoadSupId(string tName)
        {
            string tQuery = "";
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            tQuery = "select SuppId from Supplier where SuppName='" + tName + "'";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);
            return table;
        }

        public DataTable LoadSubId(string tName)
        {
            string tQuery = "";
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            tQuery = "select VendId from Vendor where VendName='" + tName + "'";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);
            return table;
        }

    }
}
