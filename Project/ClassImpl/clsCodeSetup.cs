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
    class clsCodeSetup
    {
        public void LoadCodeSetupDefaults(ComboBox cboSetupType)
        {
            try
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter();

                DataTable table = new DataTable();
                string tQuery = "";

                tQuery = "select TableName,DisplayMember from tblCodeSetup order by PrintOrder";
                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                table = new DataTable();
                adapter.Fill(table);

                cboSetupType.DataSource = table;
                cboSetupType.DisplayMember = "DisplayMember";
                cboSetupType.ValueMember = "TableName";
                cboSetupType.SelectedIndex = -1;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadCodeSetup(ListBox lstCodeSetup, string tTableName)
        {
            try
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter();
                DataTable table = new DataTable();
                string tQuery = "";
                if (tTableName == "Category")
                {
                    tQuery = "select CategoryCode as ClassId,CategoryName as ClassDesc from " + tTableName + "  order by CategoryCode";
                }
                else if (tTableName == "Measurement")
                {
                    tQuery = "select MeasureCode as ClassId,MeasureName as ClassDesc from " + tTableName + "  order by MeasureCode";
                }
                else if (tTableName == "BusinessType")
                {
                    tQuery = "select BusiType as ClassId,BusiTypeName as ClassDesc from " + tTableName + "  order by BusiType";
                }
                else if (tTableName == "Freight")
                {
                    tQuery = "select Id as ClassId,FreightType as ClassDesc from " + tTableName + "  order by Id";
                }
                else if (tTableName == "Settings_Make")
                {
                    tQuery = "select eid as ClassId,Make as ClassDesc from " + tTableName + "  order by eid";
                }

                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                table = new DataTable();
                adapter.Fill(table);

                lstCodeSetup.DataSource = table;
                lstCodeSetup.DisplayMember = "ClassDesc";
                lstCodeSetup.ValueMember = "ClassId";
                lstCodeSetup.SelectedIndex = -1;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool AvailableCodeNameForUpdate(string tTable, string tCodeNo, string tCodeParameter, string tDescription)
        {
            string tQuery = "";
            if (tTable == "Category")
            {
                tQuery = "Select Count(*) as tCount from " + tTable + " where CategoryCode <> " + tCodeNo + " and CategoryName = '" + tCodeParameter + "' and CategoryDesc='" + tDescription + "'";
            }
            else if(tTable == "Measurement")
            {
                tQuery = "Select Count(*) as tCount from " + tTable + " where MeasureCode <> '" + tCodeNo + "' and MeasureName = '" + tCodeParameter + "'";
            }
            else if (tTable == "BusinessType")
            {
                tQuery = "Select Count(*) as tCount from " + tTable + " where BusiType <> " + tCodeNo + " and BusiTypeName = '" + tCodeParameter + "'";
            }
            else if (tTable == "Setting_Make")
            {
                tQuery = "Select Count(*) as tCount from " + tTable  + " where eid <> " + tCodeNo + " and Make = '" + tCodeParameter + "'";
            }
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

        public bool AvailableCodeNameForAdd(string tTable, string tCodeName, string tDescription)
        {
            string tQuery = "";
            if (tTable == "Category")
            {
                tQuery = "Select *  from " + tTable + " where CategoryName = '" + tCodeName + "' and CategoryDesc='" + tDescription + "'";
            }
            else if(tTable == "Measurement")
            {
                tQuery = "Select *  from " + tTable + " where MeasureName = '" + tCodeName + "'";
            }
            else if (tTable == "BusinessType")
            {
                tQuery = "Select *  from " + tTable + " where BusiTypeName = '" + tCodeName + "'";
            }
            else if (tTable == "Freight")
            {
                tQuery = "Select *  from " + tTable + " where FreightType = '" + tCodeName + "'";
            }
            else if (tTable == "Settings_Make")
            {
                tQuery = "Select *  from " + tTable + " where Make = '" + tCodeName + "'";
            }
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            if (table.Rows.Count == 0)
            {
                return false;
            }
            else if (table.Rows[0]["tCount"].ToString() == "0")
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public bool SaveCodeSetup(clsVCodeSetup objVCodeSetup)
        {
            string tQuery = "";
            if (objVCodeSetup.TableName == "Category")
            {
                tQuery = "INSERT INTO " + objVCodeSetup.TableName + " (CategoryCode,CategoryName,CategoryDesc,IsActive,CompanyId,MainCategory)VALUES " +
                   "(" + objVCodeSetup.CodeNo + ",'" + objVCodeSetup.CodeParameter + "','" + objVCodeSetup.Description + "'," + objVCodeSetup.IsActive + "," + Variabl.gCompanyId + "," + objVCodeSetup.MainCategory + ")";
               
            }
            else if (objVCodeSetup.TableName == "Measurement")
            {
                tQuery = "INSERT INTO " + objVCodeSetup.TableName + " (MeasureCode,MeasureName,IsActive)VALUES " +
                        "(" + objVCodeSetup.CodeNo + ",'" + objVCodeSetup.CodeParameter + "'," + objVCodeSetup.IsActive + ")";
               
            }
            else if (objVCodeSetup.TableName == "BusinessType")
            {
                tQuery = "INSERT INTO " + objVCodeSetup.TableName + " (BusiType,BusiTypeName,IsActive)VALUES " +
                        "(" + objVCodeSetup.CodeNo + ",'" + objVCodeSetup.CodeParameter + "'," + objVCodeSetup.IsActive + ")";

            }
            else if (objVCodeSetup.TableName == "Freight")
            {
                tQuery = "INSERT INTO " + objVCodeSetup.TableName + " (Id,FreightType)VALUES " +
                        "(" + objVCodeSetup.CodeNo + ",'" + objVCodeSetup.CodeParameter + "')";

            }
            else if (objVCodeSetup.TableName == "Settings_Make")
            {
                tQuery = "INSERT INTO " + objVCodeSetup.TableName + " (eid,Make)VALUES " +
                        "(" + objVCodeSetup.CodeNo + ",'" + objVCodeSetup.CodeParameter + "')";

            }
            return (General.Execute_Query(tQuery));
        }

        public bool UpdateCodeSetup(clsVCodeSetup objVCodeSetup)
        {
            string tQuery = "";
            if (objVCodeSetup.TableName == "Category")
            {
                tQuery = "UPDATE " + objVCodeSetup.TableName + " SET CategoryName = '" + objVCodeSetup.CodeParameter + "',CategoryDesc='" + objVCodeSetup.Description + "'" +
                        ",IsActive =" + objVCodeSetup.IsActive + ",MainCategory = "+ objVCodeSetup.MainCategory + " WHERE CategoryCode = " + objVCodeSetup.CodeNo + "";
               
            }
            else if(objVCodeSetup.TableName == "Measurement")
            {
                tQuery = "UPDATE " + objVCodeSetup.TableName + " SET MeasureName = '" + objVCodeSetup.CodeParameter + "'" +
                        ",IsActive =" + objVCodeSetup.IsActive + " WHERE MeasureCode = '" + objVCodeSetup.CodeNo + "'";
               
            }
            else if (objVCodeSetup.TableName == "BusinessType")
            {
                tQuery = "UPDATE " + objVCodeSetup.TableName + " SET BusiTypeName = '" + objVCodeSetup.CodeParameter + "'" +
                        ",IsActive =" + objVCodeSetup.IsActive + " WHERE BusiType = " + objVCodeSetup.CodeNo + "";

            }
            else if (objVCodeSetup.TableName == "Settings_Make")
            {
                tQuery = "UPDATE " + objVCodeSetup.TableName + " SET Make = '" + objVCodeSetup.CodeParameter + "'" +
                        " WHERE eid = " + objVCodeSetup.CodeNo + "";

            }
            return (General.Execute_Query(tQuery));
        }

        public clsVCodeSetup GetCodeSetupDetails(string tTable, string tCodeNo)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";
            if (tTable == "Category")
            {
                tQuery = "select * from " + tTable + " where CategoryCode = " + tCodeNo + "";
            }
            else if (tTable == "Measurement")
            {
                tQuery = "select * from " + tTable + " where MeasureCode = '" + tCodeNo + "' ";
            }
            else if (tTable == "BusinessType")
            {
                tQuery = "select * from " + tTable + " where BusiType = " + tCodeNo + "";
            }
            else if (tTable == "Freight")
            {
                tQuery = "select * from " + tTable + " where Id = " + tCodeNo + "";
            }
            else if (tTable == "Settings_Make")
            {
                tQuery = "select * from " + tTable + " where eid = " + tCodeNo + "";
            }
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVCodeSetup objVCodeSetup = new clsVCodeSetup();
                        
            if (tTable == "Category")
            {
                objVCodeSetup.CodeNo = table.Rows[0]["CategoryCode"].ToString();
                objVCodeSetup.CodeParameter = table.Rows[0]["CategoryName"].ToString();
                objVCodeSetup.Description = table.Rows[0]["CategoryDesc"].ToString();
                objVCodeSetup.IsActive = Convert.ToBoolean(table.Rows[0]["IsActive"]);
            }
            else if (tTable == "Measurement")
            {
                objVCodeSetup.CodeNo = table.Rows[0]["MeasureCode"].ToString();
                objVCodeSetup.CodeParameter = table.Rows[0]["MeasureName"].ToString();
                objVCodeSetup.IsActive = Convert.ToBoolean(table.Rows[0]["IsActive"]);
            }
            else if (tTable == "BusinessType")
            {
                objVCodeSetup.CodeNo = table.Rows[0]["BusiType"].ToString();
                objVCodeSetup.CodeParameter = table.Rows[0]["BusiTypeName"].ToString();
                objVCodeSetup.IsActive = Convert.ToBoolean(table.Rows[0]["IsActive"]);
            }
            else if (tTable == "Freight")
            {
                objVCodeSetup.CodeNo = table.Rows[0]["Id"].ToString();
                objVCodeSetup.CodeParameter = table.Rows[0]["FreightType"].ToString();
                //objVCodeSetup.IsActive = Convert.ToBoolean(table.Rows[0]["IsActive"]);
            }
            else if (tTable == "Settings_Make")
            {
                objVCodeSetup.CodeNo = table.Rows[0]["eid"].ToString();
                objVCodeSetup.CodeParameter = table.Rows[0]["Make"].ToString();
                //objVCodeSetup.IsActive = Convert.ToBoolean(table.Rows[0]["IsActive"]);
            }

            return objVCodeSetup;
        }
    }
}
