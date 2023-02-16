using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using MySql.Data.MySqlClient;

//18000008282
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using Excel = Microsoft.Office.Interop.Excel;

namespace eTrans.Forms
{
    public partial class FrmStock : Form
    {
        int User_Value = 0;
        int Screen_Id = 0;
        
        public FrmStock() 
        {
            InitializeComponent();
        }


        private void FrmStock_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnustock from UserRights Where UserId=" + Variabl.gUserId + "");

            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmStock'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");

            General.Load_Combo(cmbCategory, "select CategoryCode,CategoryName from Category Order by CategoryName");
            General.Load_Combo(cmbStores, "select Id,StoreName from Stores Order by StoreName");
            dGridDetails.Columns["Category"].Visible = false;
            dGridDetails.DataSource = null;
            
           
        }


        private void cmbCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {

            chkShowAllInStk.Checked = false;
            groupBox3.Visible = false;

            if (cmbCategory.SelectedIndex != -1)
            {

                dGridDetails.DataSource = null;
                dGridDetails.Refresh();
                //General.load_combo(cmbItem, "Select * from Item Where CategoryCode=" + cmbCategory.SelectedIndex + " Order by ItemCode");
                MySqlDataAdapter adapter = new MySqlDataAdapter("Select ItemId,ItemCode from Item Where CategoryCode=" + cmbCategory.SelectedValue + " Order by ItemCode", ModConnection.GeneraloCon);

                DataTable table = new DataTable();
                adapter.Fill(table);
                if (table.Rows.Count > 0)
                {
                    DataRow dr = table.NewRow();
                    dr["ItemId"] = 0;
                    dr["ItemCode"] = "All";
                    table.Rows.InsertAt(dr, 0);
                    cmbItem.DataSource = table;
                    cmbItem.DisplayMember = table.Columns[1].Caption.ToString();
                    cmbItem.ValueMember = table.Columns[0].Caption.ToString();
                }
                dGridDetails.DataSource = null;
                cmbItem.SelectedIndex = -1;
                cmbItem.Focus();
                chkShowAll.Checked = false;
            }
            else
            {
                //MessageBox.Show("Please select any category", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                //cmbCategory.Focus();
            }
        }

    


       


        private void cmbItem_SelectionChangeCommitted(object sender, EventArgs e)
        {
            chkShowAll.Checked = false;
            chkShowAllInStk.Checked = false;
            groupBox3.Visible = false;

            if (cmbCategory.SelectedIndex == -1)
            {
                groupBox3.Visible = false;
                MessageBox.Show(Form.ActiveForm, "Please select a Category...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                cmbCategory.Focus();
            }

            else if (cmbItem.SelectedIndex == -1)
            {
                //dGridDetails.DataSource = null;
                dGridDetails.Rows.Clear();
                dGridDetails.Refresh();
                groupBox3.Visible = false; 
                MessageBox.Show(Form.ActiveForm, "Please select a Item...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                cmbItem.Focus();  
            }
            else
            {
                load_data(); //for msflex visible
                groupBox3.Visible = true;               
            }
        }
        

        private void load_data()
        {
            decimal tmpROL, defQty;
            long ItemId;
            groupBox3.Visible = false;
            dGridDetails.DataSource = null;
            dGridDetails.Rows.Clear();
            dGridDetails.Refresh();
            if (cmbItem.SelectedIndex == 0)
            {
                for (int i = 1; i < cmbItem.Items.Count; i++)
                {
                    dGridDetails.Rows.Add();
                    dGridDetails.Rows[i - 1].Cells["SlNo"].Value = i;
                    dGridDetails.Rows[i - 1].Cells["ItemCode"].Value = cmbItem.GetItemText(cmbItem.Items[i]);
                    ItemId = General.Retrieve_Id("Select ItemId from Item Where ItemCode = '" + cmbItem.GetItemText(cmbItem.Items[i]).Replace("'", "''") + "'");
                    dGridDetails.Rows[i - 1].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item Where ItemCode = '" + cmbItem.GetItemText(cmbItem.Items[i]).Replace("'", "''") + "'");
                    dGridDetails.Rows[i - 1].Cells["StockQty"].Value = General.Retrieve_Decimal("select sum(SAS.BalQty) from StoreAddSub SAS,StoreAdd SA where SA.Id=SAS.Id and SA.StoreId=" + 
                        cmbStores.SelectedValue + " and SAS.balqty>0 and SAS.ItemId=" + ItemId).ToString("0.00");

                    //To display PI Bal Qty and Deficit qty depending on MfgPo Bal Qty
                    dGridDetails.Rows[i - 1].Cells["PIBalQty"].Value = General.Retrieve_Decimal("select sum(POBalQty) from PurchaseIndentSub where POBalQty>0 and ItemId=" + ItemId).ToString("0.00");
                    //defQty = (Convert.ToDecimal(dGridDetails.Rows[i - 1].Cells["PIBalQty"].Value) - Convert.ToDecimal(dGridDetails.Rows[i - 1].Cells["StockQty"].Value));
                    if (Convert.ToDecimal(dGridDetails.Rows[i - 1].Cells["PIBalQty"].Value) > 0)
                    {
                        defQty = Convert.ToDecimal(dGridDetails.Rows[i - 1].Cells["StockQty"].Value) - (Convert.ToDecimal(dGridDetails.Rows[i - 1].Cells["PIBalQty"].Value));
                        dGridDetails.Rows[i - 1].Cells["DeficitQty"].Value = defQty.ToString("0.00");
                        if (defQty < 0)
                        {
                            dGridDetails.Rows[i - 1].Cells["SlNo"].Style.BackColor = System.Drawing.Color.Red;
                            dGridDetails.Rows[i - 1].Cells["DeficitQty"].Style.BackColor = System.Drawing.Color.Red;
                        }
                    }
                    //End of To display PI Bal Qty and Deficit qty depending on MfgPo Bal Qty

                    dGridDetails.Rows[i - 1].Cells["UOM"].Value = General.Retrieve_Name("select MeasureUnit from Item where ItemId=" + ItemId);
                    tmpROL = General.Retrieve_Decimal("Select ROL from Item Where ItemId =" + ItemId);
                    if (tmpROL > 0)
                        dGridDetails.Rows[i - 1].Cells["ROL"].Value = tmpROL;
                    else
                        dGridDetails.Rows[i - 1].Cells["ROL"].Value = "0";
                    dGridDetails.Rows[i - 1].Cells["RackNo"].Value = General.Retrieve_Name("Select RackNo from Item Where ItemId =" + ItemId);
                    dGridDetails.Rows[i - 1].Cells["Value"].Value = (General.Retrieve_Decimal("Select Avg(Rate) from StoreAddSub Where ItemId in(" + ItemId + ")") * Convert.ToDecimal(dGridDetails.Rows[i - 1].Cells["StockQty"].Value)).ToString("0.00");
                }
                if (dGridDetails.Rows.Count > 2)
                {
                    groupBox3.Visible = true;
                    optAllStocks.Enabled = true;
                    optAvailStocks.Enabled = true;
                    optAllStocks.Checked = true;
                    optROLStocks.Enabled = true;
                }
            }
            else
            {
                dGridDetails.Rows.Add();
                dGridDetails.Rows[0].Cells["SlNo"].Value = 1;
                dGridDetails.Rows[0].Cells["ItemCode"].Value = cmbItem.GetItemText(cmbItem.SelectedItem);
                ItemId = General.Retrieve_Id("Select ItemId from Item Where ItemCode = '" +  cmbItem.GetItemText(cmbItem.SelectedItem).Replace("'", "''") + "'");
                dGridDetails.Rows[0].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item Where ItemCode = '" + cmbItem.GetItemText(cmbItem.SelectedItem).Replace("'", "''") + "'");
                dGridDetails.Rows[0].Cells["StockQty"].Value = General.Retrieve_Decimal("select sum(SAS.BalQty) from StoreAddSub SAS,StoreAdd SA where SA.Id=SAS.Id and SA.StoreId=" +
                        cmbStores.SelectedValue + " and SAS.balqty>0 and SAS.ItemId=" + ItemId).ToString("0.00");

                //To display PI Bal Qty and Deficit qty depending on MfgPo Bal Qty
                dGridDetails.Rows[0].Cells["PIBalQty"].Value = General.Retrieve_Decimal("select sum(POBalQty) from PurchaseIndentSub where POBalQty>0 and ItemId=" + ItemId).ToString("0.00");
                if (Convert.ToDecimal(dGridDetails.Rows[0].Cells["PIBalQty"].Value) > 0)
                {
                    dGridDetails.Rows[0].Cells["DeficitQty"].Value = (Convert.ToDecimal(dGridDetails.Rows[0].Cells["StockQty"].Value) - Convert.ToDecimal(dGridDetails.Rows[0].Cells["PIBalQty"].Value)).ToString("0.000");
                    if (Convert.ToDecimal(dGridDetails.Rows[0].Cells["DeficitQty"].Value) < 0)
                    {
                        dGridDetails.Rows[0].Cells["SlNo"].Style.BackColor = System.Drawing.Color.Red;
                        dGridDetails.Rows[0].Cells["DeficitQty"].Style.BackColor = System.Drawing.Color.Red;
                    }
                }
                //End of To display PI Bal Qty and Deficit qty depending on MfgPo Bal Qty

                dGridDetails.Rows[0].Cells["UOM"].Value = General.Retrieve_Name("select MeasureUnit from Item where ItemId=" + ItemId);
                tmpROL = General.Retrieve_Decimal("Select ROL from Item Where ItemId =" + ItemId);
                if (tmpROL > 0)
                    dGridDetails.Rows[0].Cells["ROL"].Value = tmpROL;
                else
                    dGridDetails.Rows[0].Cells["ROL"].Value = "0";

                dGridDetails.Rows[0].Cells["RackNo"].Value = General.Retrieve_Name("Select RackNo from Item Where ItemId =" + ItemId);
                dGridDetails.Rows[0].Cells["Value"].Value = (General.Retrieve_Decimal("Select Avg(Rate) from StoreAddSub Where ItemId in(" + ItemId + ")") * Convert.ToDecimal(dGridDetails.Rows[0].Cells["StockQty"].Value)).ToString("0.00");

            }
        }

       

        private void cmdQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void chkShowAllInStk_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowAll.Checked == true || chkShowAllInStk.Checked == true)
                dGridDetails.Columns["Category"].Visible = true;
            else
                dGridDetails.Columns["Category"].Visible = false;

            if (chkShowAll.Checked == false && chkShowAllInStk.Checked == false)
                dGridDetails.DataSource = null;

            if (chkShowAllInStk.Checked == true)
            {
                this.Cursor = Cursors.WaitCursor;
                chkShowAll.Checked = false;
                load_data_showALLavailItems();
                if (dGridDetails.Rows.Count > 1)
                {
                    groupBox3.Visible = true;
                    optAllStocks.Enabled = false;
                    optAvailStocks.Enabled = false;
                    optROLStocks.Enabled = false;
                }
                else                
                    groupBox3.Visible = false;
               

                this.Cursor = Cursors.Default;
            }
        }

        private void chkShowAll_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowAll.Checked == true || chkShowAllInStk.Checked == true)
                dGridDetails.Columns["Category"].Visible = true;
            else
                dGridDetails.Columns["Category"].Visible = false;

            if (chkShowAll.Checked == false && chkShowAllInStk.Checked == false)
                dGridDetails.DataSource = null;
          
            if (chkShowAll.Checked == true)
            {
                this.Cursor = Cursors.WaitCursor;
                chkShowAllInStk.Checked = false;
                load_data_showALLavailItems();
                if (dGridDetails.Rows.Count > 1)
                {
                    groupBox3.Visible = true;
                    optAllStocks.Enabled = false;
                    optAvailStocks.Enabled = false;
                    optROLStocks.Enabled = false;
                }
                else
                    groupBox3.Visible = false;


                this.Cursor = Cursors.Default;
            }
          
           
        }

        private void load_data_showALLavailItems()
        {

            string tQuery = "";
            decimal defQty;
            dGridDetails.DataSource = null;
            if (chkShowAllInStk.Checked == true)
                tQuery = "select * from Item where ItemId in (Select Distinct(ItemId) from StoreAddSub Where BalQty>0) and Hide = 0";
            else if (chkShowAll.Checked == true)
                tQuery = "select * from Item where ItemId and Hide = 0";

            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            dGridDetails.AutoGenerateColumns = false;
            dGridDetails.DataSource = table;
            if (table.Rows.Count > 0)
            {
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    dGridDetails.Rows[i].Cells["SlNo"].Value = i + 1;
                    dGridDetails.Rows[i].Cells["Category"].Value = General.Retrieve_Name("select CategoryName from Category where CategoryCode =(Select CategoryCode from Item where ItemCode='" + table.Rows[i]["ItemCode"].ToString().Replace("'", "''") + "')");
                    dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[i]["ItemCode"].ToString();
                    dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[i]["ItemName"].ToString();
                    dGridDetails.Rows[i].Cells["StockQty"].Value = General.Retrieve_Decimal("select sum(SAS.BalQty) from StoreAddSub SAS,StoreAdd SA where SA.Id=SAS.Id and SA.StoreId=" +
                        cmbStores.SelectedValue + " and SAS.balqty>0 and SAS.ItemId=" + table.Rows[i]["ItemId"].ToString()).ToString("0.00");
                    //dGridDetails.Rows[i].Cells["StockQty"].Value = General.Retrieve_Decimal("select sum(BalQty) from StoreAddSub where balqty>0 and ItemId=" + table.Rows[i]["ItemId"].ToString()).ToString("0.000");

                    //To display PI Bal Qty and Deficit qty depending on MfgPo Bal Qty
                    dGridDetails.Rows[0].Cells["PIBalQty"].Value = General.Retrieve_Decimal("select sum(POBalQty) from PurchaseIndentSub where POBalQty>0 and ItemId=" + table.Rows[i]["ItemId"].ToString()).ToString("0.00");
                    //dGridDetails.Rows[i].Cells["PIBalQty"].Value = General.Retrieve_Decimal("select sum(QtyToSend) from MfgPOSub where QtyToSend>0 and POId in (Select POId from MfgPO Where ProfInvNo is not null) and ItemId=" + table.Rows[i]["ItemId"].ToString()).ToString("0.000");
                    //dGridDetails.Rows[i].Cells["DeficitQty"].Value = (Convert.ToDecimal(dGridDetails.Rows[i].Cells["PIBalQty"].Value) - Convert.ToDecimal(dGridDetails.Rows[i].Cells["StockQty"].Value)).ToString("0.000");
                    if (Convert.ToDecimal(dGridDetails.Rows[i].Cells["PIBalQty"].Value) > 0)
                    {
                        defQty = (Convert.ToDecimal(dGridDetails.Rows[i].Cells["StockQty"].Value) - Convert.ToDecimal(dGridDetails.Rows[i].Cells["PIBalQty"].Value));//PIBalQty
                        dGridDetails.Rows[i].Cells["DeficitQty"].Value = defQty.ToString("0.00");
                        if (defQty < 0)
                        {
                            dGridDetails.Rows[i].Cells["SlNo"].Style.BackColor = System.Drawing.Color.Red;
                            dGridDetails.Rows[i].Cells["DeficitQty"].Style.BackColor = System.Drawing.Color.Red;
                        }
                    }
                    //End of To display PI Bal Qty and Deficit qty depending on MfgPo Bal Qty


                    dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[i]["MeasureUnit"].ToString();
                    if (Convert.ToInt32(table.Rows[i]["ROL"]) > 0)
                        dGridDetails.Rows[i].Cells["ROL"].Value = table.Rows[i]["ROL"].ToString();
                    else
                        dGridDetails.Rows[i].Cells["ROL"].Value = "0";

                    dGridDetails.Rows[i].Cells["RackNo"].Value = table.Rows[i]["RackNo"].ToString();
                    dGridDetails.Rows[i].Cells["Value"].Value = (General.Retrieve_Decimal("Select Avg(Rate) from StoreAddSub Where ItemId in(" + table.Rows[i]["ItemId"].ToString() + ")") * Convert.ToDecimal(dGridDetails.Rows[i].Cells["StockQty"].Value)).ToString("0.00");
                }            
            }
        }

      

       

        private void Unhide_Rows()
        {
            foreach (DataGridViewRow row in dGridDetails.Rows)
            {
                row.Visible = true;
            }
        }



        private void Hide_Rows(String Col)
        {
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                if (Convert.ToDouble(dGridDetails.Rows[i].Cells[Col].Value) >= Convert.ToDouble(dGridDetails.Rows[i].Cells["StockQty"].Value) && Convert.ToDouble(dGridDetails.Rows[i].Cells[Col].Value) > 0)
                    dGridDetails.Rows[i].Visible = true;
                else
                    dGridDetails.Rows[i].Visible = false;
            }
        }

        private void optAllStocks_Click(object sender, EventArgs e)
        {
            if (optAllStocks.Checked == true)
                Unhide_Rows();
        }

        private void optAvailStocks_Click(object sender, EventArgs e)
        {
            if (optAvailStocks.Checked == true)
                Hide_Rows("StockQty");
        }

        private void optROLStocks_Click(object sender, EventArgs e)
        {
            if (optROLStocks.Checked == true)
                Hide_Rows("ROL");
        }

        private void cmdSrch_Click(object sender, EventArgs e)
        {
              int z, i, j ;
              if (txtsrch.Text != "")
              {
                  if (dGridDetails.Rows.Count > 1)
                  {
                      this.Cursor = Cursors.WaitCursor;

                      if (chkExact.Checked == false)
                      {
                          for (i = 0; i < dGridDetails.Rows.Count; i++)
                          {
                              if (i >= dGridDetails.RowCount)  //don't delete this line
                              {
                                  break;
                              }
                              for (j = 1; j <= dGridDetails.ColumnCount - 1; j++)
                              {// if (msflex.TextMatrix(i, j).ToUpper().IndexOf(Convert.ToString(txtsrch).Trim(' ').ToUpper()) + 1 < 1)
                                  dGridDetails.Rows[i].Cells[j].Value = (dGridDetails.Rows[i].Cells[j].Value) == null ? "" : dGridDetails.Rows[i].Cells[j].Value.ToString();
                                  if (dGridDetails.Rows[i].Cells[j].Value.ToString().Trim(' ').ToUpper().IndexOf(txtsrch.Text.Trim(' ').ToUpper()) + 1 < 1)
                                  {
                                      if (j == dGridDetails.ColumnCount - 1)
                                      {
                                          dGridDetails.Rows.RemoveAt(i);
                                          i = i - 1;
                                      }
                                  }
                                  else    //if the search string is found in any column
                                  {
                                      if (dGridDetails.Columns[j].Width != 0)  //search should be made for only visible columns
                                      {
                                          //dGridDetails.Rows[i].Cells[j].Selected = true;

                                          dGridDetails.DefaultCellStyle.BackColor = Color.Beige;
                                          j = dGridDetails.Columns.Count;   //set the next j to lastcol+1, so it Exit to next row i
                                          //the above can also be replaced with 'exit for'
                                      }
                                  }
                              }
                          }

                          for (j = 1; j < dGridDetails.ColumnCount - 1; j++)
                          {
                              if (dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells[j].Value.ToString().Trim(' ').ToUpper().IndexOf(txtsrch.Text.Trim(' ').ToUpper()) + 1 < 1)
                              {
                                  if (j == dGridDetails.ColumnCount - 1)
                                      dGridDetails.RowCount = dGridDetails.RowCount; // MSFlex.RemoveItem (msflex.Rows - 1)
                              }
                              else if (dGridDetails.Columns[j].Width != 0)  //search should be made for only visible columns
                              {
                                  //dGridDetails.Rows[i].Cells[j].Selected = true;
                                  dGridDetails.DefaultCellStyle.BackColor = Color.Beige;
                              }
                          }
                      }
                      else // if chkExact is checked then
                      {
                          for (i = 0; i < dGridDetails.Rows.Count; i++)
                          {
                              if (i >= dGridDetails.Rows.Count)
                                  break; //don't delete this line
                              for (j = 1; j <= dGridDetails.ColumnCount - 1; j++)
                              {                                  
                                  dGridDetails.Rows[i].Cells[j].Value = (dGridDetails.Rows[i].Cells[j].Value) == null ? "" : dGridDetails.Rows[i].Cells[j].Value.ToString();

                                      if (dGridDetails.Rows[i].Cells[j].Value.ToString().ToUpper().Trim(' ') != txtsrch.Text.Trim(' ').ToUpper())
                                      {
                                          if (j == dGridDetails.ColumnCount - 1)
                                          {
                                              dGridDetails.Rows.RemoveAt(i);
                                              i = i - 1;
                                          }
                                      }

                                      else if (dGridDetails.Columns[j].Width != 0)   //if the search string is found in any column & search should be made for only visible columns
                                      {
                                          //dGridDetails.Rows[i].Cells[j].Selected = true;
                                          dGridDetails.DefaultCellStyle.BackColor = Color.Beige;
                                          j = dGridDetails.ColumnCount;    //set the next j to lastcol+1, so it Exit to next row i
                                      }
                                  }                              
                          }
                          //for (j = 1; j < dGridDetails.ColumnCount - 1; j++)
                          //{
                          //    dGridDetails.Rows[j-1].Cells[j].Value = dGridDetails.Rows[j-1].Cells[j].Value == null ? "" : dGridDetails.Rows[j-1].Cells[j].Value.ToString();
                          //    if (dGridDetails.Rows[dGridDetails.RowCount - 1].Cells[j].Value.ToString().ToUpper().Trim(' ') != txtsrch.Text.Trim(' ').ToUpper())
                          //    {
                          //        if (j == dGridDetails.ColumnCount - 1)
                          //        {
                          //            dGridDetails.RowCount = dGridDetails.RowCount;  //MSFlex.RemoveItem (msflex.Rows - 1)
                          //        }
                          //    }
                          //    else if (dGridDetails.Columns[j].Width != 0)  //search should be made for only visible columns
                          //    {
                          //        //dGridDetails.Rows[i].Cells[j].Selected = true;
                          //        dGridDetails.DefaultCellStyle.BackColor = Color.Beige;
                          //    }
                          //}
                      }
                  }
                  this.Cursor = Cursors.Default;
              }

              else
              {
                  MessageBox.Show(Form.ActiveForm, "No text to Search!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
              }
        }

        private void cmdPrint_Click(object sender, EventArgs e)
        {
            if (dGridDetails.Rows.Count > 0)
            {
                int Index = dGridDetails.Columns.Count - 1;
                char letter = (char)('A' + (char)(Index % 26));
                string row = "A4";
                string column = "" + letter + "4";

                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
                // creating new WorkBook within Excel application
                Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);
                // creating new Excelsheet in workbook
                Microsoft.Office.Interop.Excel._Worksheet worksheet = null;
                // see the excel sheet behind the program
                
                app.Visible = true;
                // get the reference of first sheet. By default its name is Sheet1.
                // store its reference to worksheet
                try
                {
                    //Fixed:(Microsoft.Office.Interop.Excel.Worksheet)
                    worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.Sheets["Sheet1"];
                    worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.ActiveSheet;
                    // changing the name of active sheet
                    worksheet.Name = "Stock List";

                    Excel.Range range = worksheet.get_Range(row, column);

                    range = worksheet.Range[(Excel.Range)worksheet.Cells[1, 1], (Excel.Range)worksheet.Cells[1, Index + 1]];
                    ((Excel.Range)worksheet.Cells[1, 1]).Value2 = Variabl.gCompanyName;
                    string temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
                    ((Excel.Range)worksheet.Cells[2, 1]).Value2 = temp;
                    worksheet.Range[(Excel.Range)worksheet.Cells[2, 1], (Excel.Range)worksheet.Cells[2, Index + 1]].Merge();
                    worksheet.Range[(Excel.Range)worksheet.Cells[2, 1], (Excel.Range)worksheet.Cells[2, Index + 1]].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    worksheet.Range[(Excel.Range)worksheet.Cells[2, 1], (Excel.Range)worksheet.Cells[2, Index + 1]].Font.Bold = true;
                    //((Excel.Range)worksheet.Cells[3, 1]).Value2 = "From : " + dtpFrom.Value.ToShortDateString() + " To : " + dtpTo.Value.ToShortDateString();


                    range.Merge();
                    range.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    range.Font.Bold = true;//Sets the Bold
                    //worksheet.Range["A1", column].Merge();
                    // storing header part in Excel
                    for (int i = 1; i < dGridDetails.Columns.Count + 1; i++)
                    {
                        worksheet.Cells[4, i] = dGridDetails.Columns[i - 1].HeaderText;
                    }



                    range = worksheet.get_Range(row, column);
                    range.Interior.ColorIndex = 15;//This sets it to gray
                    range.Font.Bold = true;//Sets the Bold
                    range.NumberFormat = "@";//Sets it to numeric

                    // storing Each row and column value to excel sheet
                    for (int i = 0; i < dGridDetails.Rows.Count; i++)
                    {
                        for (int j = 0; j < dGridDetails.Columns.Count; j++)
                        {
                            worksheet.Cells[i + 5, j + 1] = dGridDetails.Rows[i].Cells[j].Value == null ? "" : dGridDetails.Rows[i].Cells[j].Value.ToString();
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    //app.Quit();
                    worksheet.PrintPreview();
                    workbook = null;
                    app = null;
                }
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "No Data To Print....");
            }
        }

       

        

       

      
      

       

       

      
    }
}
