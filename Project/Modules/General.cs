using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using MySql.Data.MySqlClient;
using eTrans.Modules;
using System.Configuration;
using System.Windows.Forms;

namespace eTrans.Modules
{
    static public class General
    {
        static public DataTable Get_DBRec_Details(string tQuery)
        {
            try
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
            catch (Exception ex)
            {
                throw; // Re-throw to maintain existing behavior
            }
        }

        /// <summary>
        /// Transaction-aware Get_DBRec_Details overload - uses external transaction
        /// </summary>
        static public DataTable Get_DBRec_Details(string tQuery, MySqlTransaction transaction)
        {
            try
            {
                if (transaction == null)
                {
                    // If no transaction provided, use the non-transaction version
                    return Get_DBRec_Details(tQuery);
                }

                MySqlCommand cmd = new MySqlCommand(tQuery, transaction.Connection, transaction);
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
            catch (Exception ex)
            {
                throw; // Re-throw to maintain existing behavior
            }
        }

        static public void Get_DBRec_BindGrid(DataGridView tDataGrid, string tQuery)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);
            tDataGrid.DataSource = table;
        }

        static public int Retrieve_Id(string tQuery)
        {
            int tId = 0;
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            
            adapter.Fill(table);
            if (table.Rows.Count > 0)
            {
                object tObject = table.Rows[0][0];

                if (tObject.ToString() == "" )
                {
                    tId = 0;
                }
                else if (table.Rows.Count > 0)
                {
                    tId = Convert.ToInt32(table.Rows[0][0].ToString());
                }
            }
            return tId;
         }

        static public bool Retrieve_Boolean(string tQuery)
        {
            bool tId = false;
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();

            adapter.Fill(table);
            if (table.Rows.Count > 0)
            {
                object tObject = table.Rows[0][0];

                if (Convert.ToBoolean(tObject) == false)
                {
                    tId = false;
                }
                else if (table.Rows.Count > 0)
                {
                    tId = Convert.ToBoolean(table.Rows[0][0]);
                }
            }
            return tId;
        }

        static public DateTime Retrieve_Date(string tQuery)
        {
            DateTime tDate = DateTime.Now;
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();

            adapter.Fill(table);
            if (table.Rows.Count > 0)
            {
                object tObject = table.Rows[0][0];

                if (tObject.ToString() == "")
                {
                    tDate = DateTime.Now;
                }
                else if (table.Rows.Count > 0)
                {
                    tDate = Convert.ToDateTime(table.Rows[0][0].ToString());
                }
            }
            return tDate;
        }

        static public decimal Retrieve_Decimal(string tQuery)
        {
            decimal tId = 0;
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            if (table.Rows.Count > 0)
            {
                object tObject = table.Rows[0][0];

                if (tObject.ToString() == "")
                {
                    tId = 0;
                }
                else if (table.Rows.Count > 0)
                {
                    tId = Convert.ToDecimal(table.Rows[0][0].ToString());
                }
            }
            return tId;
        }
        static public double Retrieve_Double(string tQuery)
        {
            double tId = 0;
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            if (table.Rows.Count > 0)
            {
                object tObject = table.Rows[0][0];

                if (tObject.ToString() == "")
                {
                    tId = 0;
                }
                else if (table.Rows.Count > 0)
                {
                    tId = Convert.ToDouble(table.Rows[0][0].ToString());
                }
            }
            return tId;
        }

        

        static public string Retrieve_Name(string tQuery)
        {
            string tName = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            if (table.Rows.Count > 0)
            {
                tName = table.Rows[0][0].ToString();
            }
            return tName;
        }

        public static string Retrieve_ItemCode_On_ItemId(int tItemId)
        {
            string Name = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter("Select ItemCode from Item Where ItemId=" + tItemId, ModConnection.GeneraloCon);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            if (dataTable.Rows.Count > 0)
            {
                object obj2 = dataTable.Rows[0][0];
                if (string.IsNullOrEmpty(obj2.ToString()))
                {
                    return "0";
                }
                if (dataTable.Rows.Count > 0)
                {
                    Name = dataTable.Rows[0][0].ToString();
                }
            }
            return Name;
        }

        //Returns ItemId given ItemCode
        public static int Retrieve_ItemId_On_ItemCode(string tItemCode)
        {
            int num = 0;
            MySqlDataAdapter adapter = new MySqlDataAdapter("Select ItemId from Item Where ItemCode='" + tItemCode + "'", ModConnection.GeneraloCon);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            if (dataTable.Rows.Count > 0)
            {
                object obj2 = dataTable.Rows[0][0];
                if (string.IsNullOrEmpty(obj2.ToString()))
                {
                    return 0;
                }
                if (dataTable.Rows.Count > 0)
                {
                    num = Convert.ToInt32(dataTable.Rows[0][0].ToString());
                }
            }
            return num;
        }

        public static string Retrieve_ItemName_On_ItemId(int tItemId)
        {
            string Name = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter("Select ItemName from Item Where ItemId=" + tItemId, ModConnection.GeneraloCon);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            if (dataTable.Rows.Count > 0)
            {
                object obj2 = dataTable.Rows[0][0];
                if (string.IsNullOrEmpty(obj2.ToString()))
                {
                    return "0";
                }
                if (dataTable.Rows.Count > 0)
                {
                    Name = dataTable.Rows[0][0].ToString();
                }
            }
            return Name;
        }

        static public void Load_Combo(ComboBox tComboBox, string tQuery)
        {
            try
            {
                MySqlCommand cmdSQL = new MySqlCommand();
                MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);

                DataTable table = new DataTable();
                adapter.Fill(table);
                
                tComboBox.DataSource = table;
                tComboBox.DisplayMember = table.Columns[1].Caption.ToString();
                tComboBox.ValueMember = table.Columns[0].Caption.ToString();

                tComboBox.SelectedIndex = -1;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        static public void Load_Combo_Add_Row_At_End(ComboBox tComboBox, string tQuery)
        {
            try
            {
                MySqlCommand cmdSQL = new MySqlCommand();
                MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);

                DataTable table = new DataTable();
                adapter.Fill(table);

                DataRow newRow = table.NewRow();
                newRow[0] = -1; // Use a unique value
                newRow[1] = "Add New";
                table.Rows.Add(newRow);

                tComboBox.DataSource = table;
                tComboBox.DisplayMember = table.Columns[1].Caption.ToString();
                tComboBox.ValueMember = table.Columns[0].Caption.ToString();

                tComboBox.SelectedIndex = -1;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        static public void Load_CheckList(CheckedListBox chklstBox, string tQuery)
        {
            try
            {
                MySqlCommand cmdSQL = new MySqlCommand();
                MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);

                DataTable table = new DataTable();
                adapter.Fill(table);

                chklstBox.DataSource = table;
                chklstBox.DisplayMember = table.Columns[1].Caption.ToString();
                chklstBox.ValueMember = table.Columns[0].Caption.ToString();
                chklstBox.SelectedIndex = -1;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

       
        static public void Load_Combo1(ComboBox tComboBox, string tQuery)
        {
            try
            {
                MySqlCommand cmdSQL = new MySqlCommand();
                MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);

                DataTable table = new DataTable();
                adapter.Fill(table);

                tComboBox.DataSource = table;
                tComboBox.DisplayMember = table.Columns[0].Caption.ToString();
                tComboBox.SelectedIndex = -1;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        public static void Load_ComboBox_DispNValue(string tQuery, ComboBox cmbBox, string DisplayMember, string ValueMember)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            cmbBox.DataSource = table;
            cmbBox.DisplayMember = DisplayMember;
            cmbBox.ValueMember = ValueMember;
            cmbBox.SelectedIndex = -1;
        }

        static public void Load_GridCombo(DataGridViewComboBoxColumn tComboBox, string tQuery)
        {
            try
            {
                MySqlCommand cmdSQL = new MySqlCommand();
                MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                DataTable table = new DataTable();
                adapter.Fill(table);

                tComboBox.DataSource = table;
                tComboBox.DisplayMember = table.Columns[1].Caption.ToString();
                tComboBox.ValueMember = table.Columns[0].Caption.ToString();
               
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        static public void Load_GridCombo1(DataGridViewComboBoxColumn tComboBox, string tQuery)
        {
            try
            {
                MySqlCommand cmdSQL = new MySqlCommand();
                MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                DataTable table = new DataTable();
                adapter.Fill(table);

                tComboBox.DataSource = table;
                tComboBox.DisplayMember = table.Columns[0].Caption.ToString();

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        static public void Load_List(ListBox tListBox, string tQuery)
        {
            try
            {
                MySqlCommand cmdSQL = new MySqlCommand();
                MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);

                DataTable table = new DataTable();
                adapter.Fill(table);

                tListBox.DataSource = table;
                tListBox.DisplayMember = table.Columns[1].Caption.ToString();
                tListBox.ValueMember = table.Columns[0].Caption.ToString();
                

                //foreach(ListViewItem Item in tListBox.Items)
                //{
                   
                //}
               
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        static public void Load_List1(ListBox tListBox, string tQuery)
        {
            try
            {
                MySqlCommand cmdSQL = new MySqlCommand();
                MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);

                DataTable table = new DataTable();
                adapter.Fill(table);

                tListBox.DataSource = table;
                tListBox.DisplayMember = table.Columns[0].Caption.ToString();               
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        static public void SetListText(ListBox lst, TextBox txt)
        {
            if (lst.SelectedIndex != -1)
            {
                txt.Text = lst.Text;
            }
            else
            {
                txt.Text = "";
                txt.Focus();
            }
            SendKeys.Send("{End}");
            lst.Visible = false;
        }

        static public void GetTextFromList(ListBox lstList, TextBox txtText)
        {
            try
            {
                string tBuf;
                int iCnt;
                int tStrLen;
                int tBufLen;

                if (lstList.Items.Count > 0 && ((txtText.Text.Trim()).Length) > 0)
                {
                    lstList.Visible = true;
                    tStrLen = txtText.Text.Length;

                    for (iCnt = 0; iCnt <= lstList.Items.Count - 1; iCnt++)
                    {
                        lstList.SelectedIndex = iCnt;
                        tBuf = lstList.Text;
                        tBufLen = tBuf.Length;

                        if (tStrLen <= tBufLen)
                        {
                            if (tBuf.Substring(0, tStrLen).ToLower() == txtText.Text.ToLower())
                            {
                                lstList.SelectedIndex = iCnt;
                                break;
                            }
                            else
                            {
                                lstList.SelectedIndex = -1;
                            }
                        }
                        else
                        {
                            lstList.SelectedIndex = -1;
                        }
                    }
                }
                else
                {
                    lstList.Visible = false;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        static public bool Execute_Query(string tQuery)
        {
            MySqlCommand cmdSQL = new MySqlCommand();
            MySqlTransaction tMySqlTransaction = null;

            int ra;
            bool tResult;

            try
            {
                tMySqlTransaction = ModConnection.GeneraloCon.BeginTransaction();

                cmdSQL = new MySqlCommand(tQuery, ModConnection.GeneraloCon, tMySqlTransaction);
                ra = cmdSQL.ExecuteNonQuery();

                tMySqlTransaction.Commit();

                if (ra == 0)
                {
                    tResult = false;
                }
                else
                {
                    tResult = true;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
                tMySqlTransaction.Rollback();
                tResult = false;
            }
            finally
            {
                tMySqlTransaction.Dispose();
            }
            return tResult;
        }

        /// <summary>
        /// Transaction-aware Execute_Query overload - uses external transaction
        /// </summary>
        static public bool Execute_Query(string tQuery, MySqlTransaction transaction)
        {
            MySqlCommand cmdSQL = new MySqlCommand();
            int ra;
            bool tResult;

            try
            {
                if (transaction == null)
                {
                    // If no transaction provided, use the non-transaction version
                    return Execute_Query(tQuery);
                }

                cmdSQL = new MySqlCommand(tQuery, transaction.Connection, transaction);
                ra = cmdSQL.ExecuteNonQuery();

                if (ra == 0)
                {
                    tResult = false;
                }
                else
                {
                    tResult = true;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
                tResult = false;
            }
            return tResult;
        }

        static public string  Get_New_Id(string tTableName, string tFieldName)
        {
            MySqlCommand cmdSQL = new MySqlCommand();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();
            string tQuery = "";

            tQuery = "select max(" + tFieldName + ") + 1  from " + tTableName;

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);

            adapter.Fill(table);

            object tObject = table.Rows[0][0];

            string tReturn = "";

            if (tObject.ToString() == "")
            {
                tReturn = "1";
            }
            else
            {
                tReturn = table.Rows[0][0].ToString();
            }
            return (tReturn);

        }


        static public string Retrieve_Max_Date(string tTableName, string tFieldName)
        {
            MySqlCommand cmdSQL = new MySqlCommand();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();
            string tQuery = "";

            tQuery = "select max(" + tFieldName + ") from " + tTableName + "";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);

            DateTime tvar;
            var tmptvar = "";
            if (table.Rows[0][0].ToString() == "")
            {
                tvar = DateTime.Now;
                tmptvar = tvar.ToString("d");
            }
            else
            {
                tvar = Convert.ToDateTime(table.Rows[0][0]);
                tmptvar = tvar.ToString("d");
            }
            return (tmptvar);
        }

        static public string Get_Pfx_IndentNo(string tTableName, string tFieldName)
        {
            MySqlCommand cmdSQL = new MySqlCommand();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();
            string tQuery = "";

            int iCode = 0;

            string tNewCode = "";

            tQuery = "select isnull( max( convert(int,substring(" + tFieldName + ",9,5)) ),0)+1 as GenNewCode from " + tTableName + "  where Finacialyear =  '" + Variabl.gFinacialyear + "'";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);

            iCode = Convert.ToInt16(table.Rows[0]["GenNewCode"].ToString());

            if (iCode < 10)
                tNewCode = "0000" + iCode.ToString();
            else if (iCode >= 10 && iCode < 100)
                tNewCode = "000" + iCode.ToString();
            else if (iCode >= 100 && iCode < 1000)
                tNewCode = "00" + iCode.ToString();
            else if (iCode >= 1000 && iCode < 10000)
                tNewCode = "0" + iCode.ToString();
            else if (iCode >= 10000 && iCode < 100000)
                tNewCode = iCode.ToString();
            return (tNewCode);
        }


        public static void CloseForm(Form myFormControl)
        {
            //DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Close the form?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
            //if (res == DialogResult.Yes)
            //{
            myFormControl.Close();
            //}
        }

        static public void ClearDatetimePicker(DateTimePicker tTextBox)
        {
            string str = tTextBox.Text.ToString();
            tTextBox.Format = DateTimePickerFormat.Custom;
            tTextBox.CustomFormat = " ";
        }

        static public string GetPfx_FrmMaster(string tTableName, string tFieldName)
        {
            MySqlCommand cmdSQL = new MySqlCommand();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();
            string tQuery = "";

            tQuery = "select " + tFieldName + " as Pfx from " + tTableName + " ";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);

            return (table.Rows[0]["Pfx"].ToString());
        }

        static public int RetrieveMax_Minyr(string tQuery)
        {
            int MaxMinyr = 0;

            MySqlDataAdapter adapter = new MySqlDataAdapter();
            //string tQuery = "select Max(" + tFieldName + ") as MinYear from " + tTableName + "";

            DataTable table = new DataTable();
            adapter = new MySqlDataAdapter(tQuery, ModConnection.DBStartoCon);
            adapter.Fill(table);
            if (table.Rows.Count > 0)
            {
                MaxMinyr = Convert.ToInt32(table.Rows[0][0].ToString());
            }
            return MaxMinyr;
        }

        static public bool Chk_Rec_Exist(string tQuery)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows.Count == 0)
            {
                return false;
            }
            else if (string.IsNullOrEmpty(table.Rows[0][0].ToString()) | table.Rows[0][0].ToString() == "False" )
            {
                return false;
            }
            return true;
            //{
            //    return true;
            //}
        }

        static public void Insert_Update_Delete(string tQuery)
        {
            MySqlCommand cmdSQL = new MySqlCommand();
            MySqlTransaction tMySqlTransaction = null;

            try
            {
                tMySqlTransaction = ModConnection.GeneraloCon.BeginTransaction();

                cmdSQL = new MySqlCommand(tQuery, ModConnection.GeneraloCon, tMySqlTransaction);
                cmdSQL.ExecuteNonQuery();

                tMySqlTransaction.Commit();
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
                tMySqlTransaction.Rollback();
            }
            finally
            {
                tMySqlTransaction.Dispose();
            }
        }

        static public DataTable Clear_Grid(string tTableName, string tFieldName)
        {
            string tQuery = "";

            tQuery = "select * from " + tTableName + " where " + tFieldName + " = 0";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        static public DataTable Grid_ItemDetls(string tDrwItemCode)
        {
            string tQuery = "";
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            tQuery = "select ItemId,ItemName,MeasureUnit,Rate from Item where Itemcode= '" + tDrwItemCode.Replace("'", "''") + "'";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);
            return table;
        }

             


        static public bool GridChk_Dupl_Item(DataGridView dGridDetails, string Col)
        {
            for (int i = 0; i < dGridDetails.Rows.Count - 1; i++)
            {
                for (int j = i + 1; j < dGridDetails.Rows.Count; j++)
                {
                    if (Convert.ToInt32(dGridDetails.Rows[i].Cells[Col].Value) == Convert.ToInt32(dGridDetails.Rows[j].Cells[Col].Value))
                    {
                        MessageBox.Show(Form.ActiveForm, "Duplication of Item Code is not Allowed...!" + Environment.NewLine + "See Rows: " + Convert.ToInt32(i+1) + " and  " + Convert.ToInt32(j+1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        return false;
                    }
                }
            }
            return true;
        }

        static public bool GridChk_Dupl_3Cols(DataGridView dGridDetails, string Col1,string Col2,string Col3)
        {
            for (int i = 0; i < dGridDetails.Rows.Count - 1; i++)
            {
                for (int j = i + 1; j < dGridDetails.Rows.Count; j++)
                {
                    if (dGridDetails.Rows[i].Cells[Col1].Value == dGridDetails.Rows[j].Cells[Col1].Value && dGridDetails.Rows[i].Cells[Col2].Value == dGridDetails.Rows[j].Cells[Col2].Value && dGridDetails.Rows[i].Cells[Col3].Value == dGridDetails.Rows[j].Cells[Col3].Value.ToString())
                    {
                        MessageBox.Show(Form.ActiveForm, "Duplication of Item," + Col2 +"," + Col3 +" is not Allowed...!" + Environment.NewLine + "See Rows: " + i + " and  " + j, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        return false;
                    }
                }
            }
            return true;
        }

        static public bool GridChk_Dupl_2Cols(DataGridView dGridDetails, string Col1, string Col2)
        {
            for (int i = 0; i < dGridDetails.Rows.Count - 1; i++)
            {
                for (int j = i + 1; j < dGridDetails.Rows.Count; j++)
                {
                    if (dGridDetails.Rows[i].Cells[Col1].Value == dGridDetails.Rows[j].Cells[Col1].Value && dGridDetails.Rows[i].Cells[Col2].Value == dGridDetails.Rows[j].Cells[Col2].Value)
                    {
                        MessageBox.Show(Form.ActiveForm, "Duplication of Item," + Col2  + " is not Allowed...!" + Environment.NewLine + "See Rows: " + i + " and  " + j, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        return false;
                    }
                }
            }
            return true;
        }

        static public bool GridChk_RowQty_OK_if_red(DataGridView tDataGrid, string Co1, string Co2)
        {
            //this function is used to check for  the rows which are in Yellow data i.e POBALqty in msflex, to check with user typed 'Qty' with 'POBalQty' (only if POBALqty is yellow it will be checked with Qty)
            int i;
            //tDataGrid.Co1 = Co2;
            for (i = 1; i < tDataGrid.Rows.Count; i++)
            {
                //tDataGrid.Rows = i;dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor
                if (tDataGrid.Rows[i].Cells[Co1].Style.BackColor == System.Drawing.Color.Red) //'if yellow color
                {
                    decimal tQty1 = Convert.ToDecimal(tDataGrid.Rows[i].Cells[Co1].Value);
                    decimal tQty2 = Convert.ToDecimal(tDataGrid.Rows[i].Cells[Co2].Value);
                    if (Convert.ToDecimal(tDataGrid.Rows[i].Cells[Co1].Value) > Convert.ToDecimal(tDataGrid.Rows[i].Cells[Co2].Value))
                    {
                        MessageBox.Show(Form.ActiveForm, "In Row: " + i + " , Qty should not be greater than " + tDataGrid.Rows[i].Cells[Co2].Value, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        return false;
                    }
                }
            }
            return true;

        }

        static public bool GridChk_RowQty_OK_with_StockPO(DataGridView tDataGrid, string Co1, string Co2)
        {
            //this function is used to check for all the rows in msflex, with user typed 'Qty' with 'StkQty' or 'POBalQty' based on the request.
            int i;
            for (i = 1; i < tDataGrid.Rows.Count; i++)
            {
                if (Convert.ToDecimal(tDataGrid.Rows[i].Cells[Co1].Value) > Convert.ToDecimal(tDataGrid.Rows[i].Cells[Co2].Value))
                {
                    MessageBox.Show(Form.ActiveForm, "In Row: " + i + " , Qty should not be greater than " + tDataGrid.Rows[i].Cells[Co2].Value, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    return false;
                }
            }
            return true;
        }

        static public void ClearControls(Control control)
        {
            decimal number = 0;
            bool IsIntOrNot = false;
            foreach (Control c in control.Controls)
            {
                if (c is TextBox)
                {
                    IsIntOrNot = decimal.TryParse(c.Text, out number);
                    if (IsIntOrNot)                    
                        c.Text = "0";                    
                    else
                        ((TextBox)c).Clear();
                }

                if (c is ListBox)
                {
                    ((ListBox)c).DataSource=null;
                }

                if (c is DateTimePicker)
                {
                    ((DateTimePicker)c).Value = DateTime.Now;
                }                

                if (c is ComboBox)
                {
                    ((ComboBox)c).SelectedIndex = -1;
                }

                if (c is CheckBox)
                {
                    ((CheckBox)c).Checked = false;
                }

                if (c is RadioButton)
                {
                    ((RadioButton)c).Checked = false;
                }

                if (c.HasChildren)
                {
                    ClearControls(c);
                }
            }
        }

        static public double cal_Leave_days(string tVal)
        {
            double cal_Leave_days = 0;           
            string[] a = new string[tVal.Length];
            for (int i = 0; i < tVal.Length; i++)
            {
                a[i] = tVal[i].ToString();
            }
            if (tVal.Length == 0)
                cal_Leave_days = 0;
            else
            {
                foreach (string i in a)
                {
                    if (i.Contains("L") == true)
                        cal_Leave_days = cal_Leave_days + 1;
                    else if (i.Contains("M") == true)
                        cal_Leave_days = cal_Leave_days + 0.5;

                }
            }
            return cal_Leave_days;
        }

       static public double cal_days_Present(string tVal)
       {
         double cal_days_Present = 0;
            string[] a = new string[tVal.Length];
            for (int i = 0; i < tVal.Length; i++)
            {
                a[i] = tVal[i].ToString();
            }
            if (tVal.Length == 0)
                cal_days_Present = 0;
            else
            {
                foreach (string i in a)
                {
                    if (i.Contains("P") == true)
                        cal_days_Present = cal_days_Present + 1;
                    else if (i.Contains("N") || i.Contains("M"))
                        cal_days_Present = cal_days_Present + 0.5;
                }
            }
            return cal_days_Present;
        }

        static public int get_FinYear(DateTime Dt)
        {
            int CurrentMonth = 0;
            int CurrentYear = 0;
            DateTime TodaysDate = Dt;

            CurrentMonth = Dt.Month;
            if (CurrentMonth > 3)
                CurrentYear = Dt.Year;
            else
                CurrentYear = Dt.Year - 1;
            return CurrentYear;
        }

        static public int Get_New_DCNo(string tTableName)
        {
            int tmp = 0;
            int tmp2 = 0;
            string DcNo = "";
            int CurrentYear;
            int PresentYear;
            CurrentYear = get_FinYear(DateTime.Now);
            PresentYear = CurrentYear + 1;

            switch (HomePage.BookTypeDC)
            {
                case 1: //'booktype1 uses all three separate
                    switch (tTableName.ToUpper())
                    {   
                        case ("DCINV"):
                            if (Chk_Rec_Exist("select count(*) from " + tTableName))
                                DcNo = Retrieve_Name("SELECT dcno from dcinv where dcinvid=(select max(dcinvid) from dcinv where dcinv = False and dcdate between 4/1/" + CurrentYear + " and 3/31/" + PresentYear + " )");
                            if (DcNo == "")
                                tmp = 0;
                            else
                                tmp = Int32.Parse(DcNo);
                            break;
                        case ("DCOUTGOINGINV"):
                            if (Chk_Rec_Exist("select count(*) from " + tTableName))
                                DcNo = Retrieve_Name(" select max(dcid) +1 from dcoutgoinginv ");
                                //DcNo = Retrieve_Name("SELECT dcno from dcOUTGOINGinv where dcid=(select max(dcid) from dcoutgoinginv where dcdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59#)");
                            if (DcNo == "")
                                tmp = 0;
                            else
                                tmp = Int32.Parse(DcNo);
                            break;
                        case ("DCSUBCONOUTGOING"):
                            if (Chk_Rec_Exist("select count(*) from " + tTableName))
                                DcNo = Retrieve_Name(" select max(dcid) +1 from dcoutgoinginv ");
                                //DcNo = Retrieve_Name("SELECT dcno from dcsubconOUTGOING where dcid=(select max(dcid) from dcsubconOUTGOING where dcdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59#)");
                            if (DcNo == "")
                                tmp = 0;
                            else
                                tmp = Int32.Parse(DcNo);
                            break;
                    }
                    break;
                case 2:   //'booktype2 uses mfg and lab one combined book and subcon separate book
                    {
                        switch (tTableName.ToUpper())
                        {
                            case ("DCINV"):
                                {
                                    if (Chk_Rec_Exist("select count(*) from dcinv"))
                                        DcNo = Retrieve_Name("SELECT dcno from dcinv where dcinvid=(select max(dcinvid) from dcinv where dcdate between 4/1/" + CurrentYear + " and 3/31/" + PresentYear + " )");
                                    if (DcNo == "")
                                        tmp = 0;
                                    else
                                        tmp = Int32.Parse(DcNo);
                                    if (Chk_Rec_Exist("select count(*) from DCOUTGOINGINV"))
                                        DcNo = Retrieve_Name(" select max(dcid) +1 from dcoutgoinginv ");
                                        //DcNo = Retrieve_Name("SELECT dcno from dcOUTGOINGinv where dcid=(select max(dcid) from dcoutgoinginv where dcdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59#)");
                                    if (DcNo == "")
                                        tmp2 = 0;
                                    else
                                        tmp2 = Int32.Parse(DcNo);
                                    if (tmp2 > tmp)
                                        tmp = tmp2;
                                }
                                break;
                            case ("DCOUTGOINGINV"):
                                {
                                    if (Chk_Rec_Exist("select count(*) from DCOUTGOINGINV"))
                                        DcNo = Retrieve_Name(" select max(dcid) +1 from dcoutgoinginv ");
                                        //DcNo = Retrieve_Name("SELECT dcno from dcOUTGOINGinv where dcid=(select max(dcid) from dcoutgoinginv where dcdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59#)");
                                    if (DcNo == "")
                                        tmp = 0;
                                    else
                                        tmp = Int32.Parse(DcNo);
                                    if (Chk_Rec_Exist("select count(*) from dcinv"))
                                        DcNo = Retrieve_Name("SELECT dcno from dcinv where dcinvid=(select max(dcinvid) from dcinv where dcdate between 4/1/" + CurrentYear + " and 3/31/" + PresentYear + ")");
                                    if (DcNo == "")
                                        tmp2 = 0;
                                    else
                                        tmp2 = Int32.Parse(DcNo);
                                    if (tmp2 > tmp)
                                        tmp = tmp2;
                                }
                                break;
                            case ("DCSUBCONOUTGOING"):
                                {
                                    if (Chk_Rec_Exist("select * from dcsubconOUTGOING"))
                                        DcNo = Retrieve_Name("SELECT dcno from dcsubconOUTGOING where dcid=(select max(dcid) from dcsubconOUTGOING)");
                                    //DcNo = Retrieve_Name("SELECT dcno from dcsubconOUTGOING where dcid=(select max(dcid) from dcsubconOUTGOING where dcdate between 4/1/" + CurrentYear + " and 3/31/" + PresentYear + ")");
                                    if (DcNo == "")
                                        tmp = 0;
                                    else
                                        tmp = Int32.Parse(DcNo);
                                }
                                break;
                        }
                    }
                    break;
                case 3:  // 'booktype3 uses all three combined in one 
                    {
                        if (Chk_Rec_Exist("select count(*) from DCINV"))
                            DcNo = Retrieve_Name("SELECT dcno from dcinv where dcinvid=(select max(dcinvid) from dcinv where dcdate between 4/1/" + CurrentYear + " and 3/31/" + PresentYear + ")");
                        if (DcNo == "")
                            tmp = 0;
                        else
                            tmp = Int32.Parse(DcNo);
                        if (Chk_Rec_Exist("select count(*) from DCOUTGOINGINV"))
                            DcNo = Retrieve_Name(" select max(dcid) +1 from dcoutgoinginv ");
                            //DcNo = Retrieve_Name("SELECT dcno from dcOUTGOINGinv where dcid=(select max(dcid) from dcoutgoinginv where dcdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59#)");
                        if (DcNo == "")
                            tmp2 = 0;
                        else
                            tmp2 = Int32.Parse(DcNo);
                        if (tmp2 > tmp)
                            tmp = tmp2;


                        if (Chk_Rec_Exist("select count(*) from DCSUBCONOUTGOING"))
                            DcNo = Retrieve_Name("SELECT dcno from dcsubconOUTGOING where dcid=(select max(dcid) from dcsubconOUTGOING where dcdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59#)");
                        if (DcNo == "")
                            tmp2 = 0;
                        else
                            tmp2 = Int32.Parse(DcNo);
                        if (tmp2 > tmp)
                            tmp = tmp2;
                    }
                    break;
            }

            tmp = tmp + 1;

            if (tmp == 1)
            {
                MessageBox.Show(Form.ActiveForm, "You are about to start New Records for this FINANCIAL YEAR " + CurrentYear + "-" + PresentYear + "", "eTrans - Alert", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            }
            string first = "";
            int retString = 0;
            first = Variabl.gFinacialyear;
            retString = Convert.ToInt32(first.Substring(0, 4));
            if (retString != CurrentYear)
            {
                MessageBox.Show(Form.ActiveForm, " !!!  STOP PROCEEDING FURTHER --- Please Read the Following  !!!  We recommend you to close this software and Proceed with 'MaintainFinYear.Exe' Software Kit supplied along with this e-Trans Software", "eTrans - Alert", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            }
            return tmp;
        }


        static public int Get_New_InvoiceNo(string tTableName, string tFieldName)
        {
            int tmp = 0;
            int tmp2=0;
            int CurrentYear;
            int PresentYear;
            CurrentYear = get_FinYear(DateTime.Now);
            PresentYear = CurrentYear + 1;

            switch (HomePage.BookTypeINV)
            {
                case 2:  //'booktype2 uses 2 type of books for mfg and labour
                    {
                        switch (tTableName.ToUpper())
                        {
                            case ("DCINV"):
                                {
                                    if (Chk_Rec_Exist("select count(*) from DCINV"))
                                    {
                                        tmp = Convert.ToInt16(Retrieve_Name("SELECT max(invno) from dcinv where invdate=(select max(invdate) from dcinv where invno is not null and InvNo<>'Nil' and invdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59#)"));
                                    }
                                }
                                break;
                            case ("DCOUTGOINGINV"):
                                {
                                    if (Chk_Rec_Exist("select count(*) from DCOUTGOINGINV"))
                                    {
                                        tmp = Convert.ToInt16(Retrieve_Name("SELECT max(invno) from dcOUTGOINGinv where  invdate=(select max(invdate) from dcoutgoinginv where invno is not null and InvNo<>'Nil' and invdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59#)"));
                                    }
                                    break;
                                }
                        }
                        break;
                    }
                case 1:  // 'booktype1 uses one book for both type of invoices
                    {
                        // 'booktype3 uses all three combined in one
                        if (Chk_Rec_Exist("select count(*) from DCINV"))
                        {
                            tmp = Convert.ToInt32(Retrieve_Id("SELECT max(invno) from dcinv where  invdate=(select max(invdate) from dcinv where invno is not null and InvNo<>'Nil' and IsProforma<>True and invdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59#)"));
                        }
                        if (Chk_Rec_Exist("select count(*) from DCOUTGOINGINV"))
                        {
                            string InvNo = Retrieve_Name("SELECT max(invno) from dcOUTGOINGinv where  invdate=(select max(invdate) from dcoutgoinginv where invno is not null and InvNo<>'Nil' and invdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59#)");
                            if (InvNo == "")
                                InvNo = "0";

                            tmp2 = Convert.ToInt16(InvNo);      // Convert.ToInt16(Retrieve_Name("SELECT invno from dcOUTGOINGinv where  invdatet=(select max(invdatet) from dcoutgoinginv where invno is not null and InvNo<>'Nil' and invdatet between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59#)"));
                            if (tmp2 > tmp)
                                tmp = tmp2;
                        }
                        break;
                    }
            }
            tmp = tmp + 1;
            if (tmp == 1)
            {
                MessageBox.Show(Form.ActiveForm, "You are about to start New Records for this FINANCIAL YEAR " + CurrentYear + "-" + PresentYear + "", "eTrans - Alert", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            }
            string first = "";
            int retString = 0;
            first = Variabl.gFinacialyear;
            retString = Convert.ToInt32(first.Substring(0, 4));
            if (retString != CurrentYear)
            {
                MessageBox.Show(Form.ActiveForm, " !!!  STOP PROCEEDING FURTHER --- Please Read the Following  !!!  We recommend you to close this software and Proceed with 'MaintainFinYear.Exe' Software Kit supplied along with this e-Trans Software", "eTrans - Alert", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            }
            return tmp;
        }


        static public String Str_Split_Using_Separator(string Src_Str, char sep, int pos)
        {
            string var = "";
            try
            {
                string[] a = Src_Str.Split(sep);
                var = a[pos];
            }
            catch (Exception e)
            {
                var = "";
            }
            return var;
        }

        static public String ReplStr(string sSrcStr, string sFind, string sReplaceWith)
        {
            long nStart;
            //string sStr;
            long nStrLen;

            nStart = 1;
            nStrLen = sReplaceWith.Length;
            while (nStart > 0)
            {
                nStart = sSrcStr.IndexOf(sFind);
                if (nStart > 0)
                {
                    int tmp = Convert.ToInt16(nStart - 1);
                    int tmp1 = Convert.ToInt16(nStart + sFind.Length);
                    sSrcStr = sSrcStr.Substring(0, tmp) + sReplaceWith + sSrcStr.Substring(tmp1);
                    nStart = nStart + nStrLen;
                }
            }
            return sSrcStr;
        }

       //introduced for alt.Qty
        static public int disp_Alt_Qty(int tItemId, int AltQty, bool flag)
        {
            flag = true;
            //PURPOSE: to calculate the alternate Qty for the given Qty or ViceVersa  (two diff. units for the same ItemId)
            //arguments
            //l_itemId  - is the itemId for which the alternate Qty to be calculated
            //sng_Qty_to_Conv - is the qty for which the alt.Qty has to be calculated (Note: this sng_Qty_to_Conv may be the UOM or Alternate UOM qty --> calculation should be vice versa)
            //b_Conv_To_alt_UOM -> true means  calculation from Qty --> Alt.Qty
            //b_Conv_To_alt_UOM -> false means  calculation from Alt.Qty --> Qty

            if (flag == true) //qty to alt.Qty Calculation   (given   qty * unitConvert)
                return AltQty * Retrieve_Id("select  UnitConvert from Item where itemid=" + tItemId);
            else                             //alt.qty to Qty Calculation   (given   Alt.qty * (1/unitConvert))
                return AltQty * (1 / Retrieve_Id("select  UnitConvert from Item where itemid=" + tItemId));
        }

        static public string Write_Money_In_Words(double Val)
        {
            string Words;
            NumberToEnglish on = new eTrans.NumberToEnglish();

            Words = on.changeCurrencyToWords(Val);
            return (Words);
        }

        static public string Write_Money_In_Words(double Val,bool isCurrency,int CurrencyId)
        {
            string Words;
            NumberToEnglish on = new eTrans.NumberToEnglish();
            string subcurrency = Retrieve_Name("select currencysub from currencytype where currencyid = " + CurrencyId + "");
            if (CurrencyId == 1)
                Words = on.changeCurrencyToWords(Val, subcurrency);
            else
                Words = on.DecimalToWordsDollar(Convert.ToDecimal(Val), subcurrency);

            return (Words);
        }

        public static bool IsDate(Object obj)
        {
            string strDate = obj.ToString();
            try
            {
                DateTime dt = DateTime.Parse(strDate);
                if (dt != DateTime.MinValue && dt != DateTime.MaxValue)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                //throw ex;
                return false;
            }
        }

        public static string AddZeroInFirstPlace(string Val)
        {
            if (Val.ToString().Trim() == "")
            {
                return "0";
            }
            else if (Val[0].ToString() == ".")
            {
                Val = "0" + Val;
                return Val;
            }
            return Val;
        }

        public static Double Val(string value)
        {
            String result = String.Empty;

            if (string.IsNullOrWhiteSpace(value))
                return 0;
            foreach (char c in value)
            {
                if (Char.IsNumber(c) || c.Equals('.'))
                    result += c;
                else if (!c.Equals(' '))
                    return String.IsNullOrEmpty(result) ? 0 : Convert.ToDouble(result);
            }
            return String.IsNullOrEmpty(result) ? 0 : Convert.ToDouble(result);
        }


        public static DataTable Grid_to_Table(DataGridView dGrid)
        {
            DataTable Table = new DataTable();
            foreach (DataGridViewColumn col in dGrid.Columns)
            {
                if(Table.Columns.Contains(col.Name)==false)
                    Table.Columns.Add(col.Name);
            }

            foreach (DataGridViewRow row in dGrid.Rows)
            {
                DataRow dRow = Table.NewRow();
                foreach (DataGridViewCell cell in row.Cells)
                {
                    dRow[cell.ColumnIndex] = cell.Value;
                }
                Table.Rows.Add(dRow);
            }

            return Table;
        }

        public static DataTable Grid_to_Table_Checked(DataGridView dGrid,DataGridViewColumn Col)
        {
            DataTable Table = new DataTable();
            foreach (DataGridViewColumn col in dGrid.Columns)
            {
                if (Table.Columns.Contains(col.Name) == false)
                    Table.Columns.Add(col.Name);
            }

            foreach (DataGridViewRow row in dGrid.Rows)
            {
                if (Convert.IsDBNull(row.Cells["Selected"].Value) == false)
                {
                    if (Convert.ToBoolean(row.Cells["Selected"].Value) == true)
                    {
                        DataRow dRow = Table.NewRow();
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            dRow[cell.ColumnIndex] = cell.Value;
                        }
                        Table.Rows.Add(dRow);
                    }
                }
            }

            return Table;
        }





        public static string RandomCodeGeneration(int length)
        {
            //var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var stringChars = new char[length];
            var random = new Random();

            for (int i = 0; i < stringChars.Length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            string finalString = new String(stringChars);
            return finalString;
        }

        public static int NoOfSundays(DateTime StartDate, DateTime EndDate)
        {
            int SunCount = 0;
            if (StartDate < EndDate)
            {
                int a = 0;
                TimeSpan St_End_daysDiff = (EndDate - StartDate);
                double Tdays = St_End_daysDiff.TotalDays;
                for (int i = 0; i < Tdays; i++)
                {

                    DateTime currentDate = StartDate.AddDays(a++);
                    if (currentDate.DayOfWeek == DayOfWeek.Sunday)
                    {
                        SunCount++;
                    }

                }
                EndDate = EndDate.AddDays(SunCount);
                if (EndDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    SunCount = SunCount + 1;
                }
            }
            else if (StartDate == EndDate)
            {
                SunCount = 0;
            }
            return SunCount;
        }



        static public bool GridChk_Dupl_2Cols2(DataGridView dGridDetails, string Col1, string Col2)
        {
            for (int i = 0; i < dGridDetails.Rows.Count - 1; i++)
            {
                for (int j = i + 1; j < dGridDetails.Rows.Count; j++)
                {
                    int a = Convert.ToInt32(dGridDetails.Rows[i].Cells[Col1].Value.ToString()) + Convert.ToInt32(dGridDetails.Rows[i].Cells[Col2].Value.ToString());
                    int b = Convert.ToInt32(dGridDetails.Rows[j].Cells[Col1].Value.ToString()) + Convert.ToInt32(dGridDetails.Rows[j].Cells[Col2].Value.ToString());
                    if (a == b)
                    {
                        MessageBox.Show(Form.ActiveForm, "Duplication of Item," + Col2 + " is not Allowed...!" + Environment.NewLine + "See Rows: " + i + " and  " + j, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        return false;
                    }
                }
            }
            return true;
        }









    }
}