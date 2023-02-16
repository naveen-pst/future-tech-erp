using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using MySql.Data.MySqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;

using eTrans.Modules;
using Excel = Microsoft.Office.Interop.Excel;

namespace eTrans.Reports
{
    public partial class FrmViewPOPendg : Form
    {
        public FrmViewPOPendg()
        {
            InitializeComponent();
        }

        private void lstTopics_Click(object sender, EventArgs e)
        {
            dGridDetails.Visible = false;
            btnPrint.Enabled = false;
            load_fields();
            lblPendAmt.Text = "";
        }

        private void load_fields()
        {
            lstFields.DataSource = null;
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();
            lstFields.Refresh();
            switch (lstTopics.SelectedIndex)
            {
                case 0:  //"MFG & LAB WORK"
                    tQuery = "select CustId,CustName from Customer where CustId in (select CustId from MfgPO where PoTally=false and Cancl=false) UNION (select CustId, CustName from Customer where CustId in (select CustId from LabPO where PoTally=false and Cancl=false)) Order by CustName";
                    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                    table = new DataTable();
                    adapter.Fill(table);
                    if (table.Rows.Count > 0)
                    {
                        DataRow dr = table.NewRow();
                        dr[1] = "ALL";
                        table.Rows.InsertAt(dr, 0);
                        lstFields.DataSource = table;
                        lstFields.DisplayMember = "CustName";
                        lstFields.ValueMember = "CustId";
                    }
                    else
                        MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    break;
                case 1:  //"MANUFACTURING"
                    tQuery = "select CustId,CustName from Customer where CustId in (select CustId from MfgPO where PoTally=false and Cancl=false) order by CustName";
                    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                    table = new DataTable();
                    adapter.Fill(table);
                    if (table.Rows.Count > 0)
                    {
                        DataRow dr = table.NewRow();
                        dr[1] = "ALL";
                        table.Rows.InsertAt(dr, 0);
                        lstFields.DataSource = table;
                        lstFields.DisplayMember = "CustName";
                        lstFields.ValueMember = "CustId";
                    }
                    else
                        MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    break;
                case 2: //"LABOUR WORK"
                    tQuery = "select CustId,CustName from customer where CustId in (select CustId from Labpo where potally=false and cancl=false) order by CustName";
                    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                    table = new DataTable();
                    adapter.Fill(table);
                    if (table.Rows.Count > 0)
                    {
                        DataRow dr = table.NewRow();
                        dr[1] = "ALL";
                        table.Rows.InsertAt(dr, 0);
                        lstFields.DataSource = table;
                        lstFields.DisplayMember = "CustName";
                        lstFields.ValueMember = "CustId";
                    }
                    else
                        MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    break;
                case 3: //"SUB CONTRACT"
                    tQuery = "select SuppId,Suppname from Supplier where suppid in (select Suppid from SubConpo where potally=false and cancl=false) order by Suppname";
                    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                    table = new DataTable();
                    adapter.Fill(table);
                    if (table.Rows.Count > 0)
                    {
                        DataRow dr = table.NewRow();
                        dr[1] = "ALL";
                        table.Rows.InsertAt(dr, 0);
                        lstFields.DataSource = table;
                        lstFields.DisplayMember = "Suppname";
                        lstFields.ValueMember = "suppid";
                    }
                    else
                        MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    break;
                case 4:  //"PURCHASE"
                    tQuery = "select VendId,VendName from Vendor where VendId in (select VendId from Purchpo where potally=false and cancl=false) order by VendName";
                    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                    table = new DataTable();
                    adapter.Fill(table);
                    if (table.Rows.Count > 0)
                    {
                        DataRow dr = table.NewRow();
                        dr[1] = "ALL";
                        table.Rows.InsertAt(dr, 0);
                        lstFields.DataSource = table;
                        lstFields.DisplayMember = "VendName";
                        lstFields.ValueMember = "VendId";
                    }
                    else
                        MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    break;
            }
        }

        private void FrmViewPOPendg_Load(object sender, EventArgs e)
        {
            load_listValues();
            dGridDetails.Visible = false;
            btnPrint.Enabled = false;
            txtSrch.Visible = false;
            btnSearch.Visible = false;
            chkExact.Visible = false;
            dGridDetails.Rows.Clear();
           
        }

        private void load_listValues()
        {
            lstTopics.Items.Add("MFG. & LABOUR WORK");
            lstTopics.Items.Add("MANUFACTURING");
            lstTopics.Items.Add("LABOUR WORK");
            lstTopics.Items.Add("SUB CONTRACT");
            lstTopics.Items.Add("PURCHASE");
        }

        private void lstFields_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            decimal summ = 0;
            chkDistinct.Checked = false;
            dGridDetails.Rows.Clear();
            if (lstFields.SelectedIndex == 0)  //if selection is 'ALL'
            {
                for (int z = 1; z <= lstFields.Items.Count - 1; z++)
                {
                    //lstFields.GetSelected(z);
                    //lstFields.Items.Add(lstFields.Items[z]);
                    lstFields.SetSelected(z, true);
                    cal_pendings_and_balance(z);
                   
                }
                lstFields.SetSelected(0, true);
            }
            else
                cal_pendings_and_balance(lstFields.SelectedIndex);

            dGridDetails.Visible = true;
            if (dGridDetails.Rows.Count < 0)
            {
                MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );

                txtSrch.Visible = false;
                btnSearch.Visible = false;
                chkExact.Visible = false;
            }
            else         //to make a distinct view, if repetitive data of columns will be emptied
            {
                chkDistinct.Checked = true;

                //IF Result is having More than 2 rows then
                txtSrch.Visible = true;
                btnSearch.Visible = true;
                chkExact.Visible = true;
            }
            btnPrint.Enabled = true;
            chkDistinct.Checked = false;
          
            for (int z = 0; z < dGridDetails.Rows.Count; z++)
            {
                summ = summ + Convert.ToDecimal(dGridDetails.Rows[z].Cells["BalAmt"].Value);
            }

            if (summ > 0)
                lblPendAmt.Text = "Rs. " + Math.Round(summ, 2);
            else
                lblPendAmt.Text = "Nil";
            Cursor.Current = Cursors.Default;

           

        }

        private void cal_pendings_and_balance(int indx)
        {//pavan2
            if(lstTopics.SelectedIndex!= -1)
                switch (lstTopics.SelectedIndex)
                {
                    case 0:    //MANUFACTURING & LABOUR WORK
                        Disp_recs_for("Select * from MfgPOSub where QtyToSend>0  and itmcancl=false and POId in (select POId from MfgPO where CustId= " + lstFields.SelectedValue + " and POTally=false and cancl=false order by POdate)", "MfgPO", indx);
                        Disp_recs_for("Select * from LabPOSub where QtyToSend>0  and itmcancl=false  and POId in (select POId from LabPO where CustId= " + lstFields.SelectedValue + " and POTally=false  and cancl=false order by POdate)", "LabPO", indx);
                        break;
                    case 1:    //MANUFACTURING
                        Disp_recs_for("Select * from MfgPOSub where QtyToSend>0  and itmcancl=false  and POId in (select POId from MfgPO where CustId= " + lstFields.SelectedValue + " and POTally=false and cancl=false order by POdate)", "MfgPO", indx);
                        dGridDetails.Columns["QtyToReceive"].Visible = false;            
                        break;
                    case 2:    //LABOUR WORK
                        Disp_recs_for("Select * from LabPOSub where QtyToSend>0  and itmcancl=false  and POId in (select POId from LabPO where CustId= " + lstFields.SelectedValue + " and POTally=false and cancl=false order by POdate)", "LabPO", indx);
                        break;
                    case 3:     //SUB CONTRACT
                        Disp_recs_for("Select * from SUBConPOSub where QtyToReci>0 and itmcancl=false and POId in (select POId from SubConPO where suppId= " + lstFields.SelectedValue + " and POTally=false and cancl=false order by POdate)", "SubConPO", indx);
                        break;
                    case 4:
                        Disp_recs_for("Select * from PurchPOSub where  QtyToReci>0 and itmcancl=false and POId in (select POId from PurchPO where VendId= " + lstFields.SelectedValue + " and POTally=false   and cancl=false order by POdate) and QtytoReci>0", "PurchPO", indx);
                        break;
                }
        }

        private void Disp_recs_for(string qry, string tbl, int indx)
        {
            string PONoInv;
            string InvNos = "";
             DataTable table = new DataTable();
             table = General.Get_DBRec_Details(qry);

             if (table.Rows.Count > 0)
             {
                 for (int i = 0; i < table.Rows.Count; i++)
                 {

                     dGridDetails.Rows.Add();
                     int rows = dGridDetails.Rows.Count - 1;
                     dGridDetails.Rows[rows].Cells["Name"].Value = lstFields.Text;
                     dGridDetails.Rows[rows].Cells["PONo"].Value = General.Retrieve_Name("select PONO from " + tbl + " where poid=" + table.Rows[i]["POId"] + " And Cancl = False");
                     dGridDetails.Rows[rows].Cells["PINo"].Value = General.Retrieve_Name("select ProfInvNo from " + tbl + " where poid=" + table.Rows[i]["POId"] + " And Cancl = False");
                     PONoInv = General.Retrieve_Name("select PONO from " + tbl + " where poid=" + table.Rows[i]["POId"] + " And Cancl = False");
                     dGridDetails.Rows[rows].Cells["Date"].Value = General.Retrieve_Name("select PODate from " + tbl + " where poid=" + table.Rows[i]["POId"]);
                     dGridDetails.Columns["Date"].DefaultCellStyle.Format = "dd/MM/yyyy";
                   
                     dGridDetails.Rows[rows].Cells["ItemCode"].Value = General.Retrieve_Name("select Itemcode from Item where ItemId=" + table.Rows[i]["ItemId"]);
                     dGridDetails.Rows[rows].Cells["ItemName"].Value = General.Retrieve_Name("select ItemName from Item where ItemId=" + table.Rows[i]["ItemId"]);
                  
                     dGridDetails.Rows[rows].Cells["OrdQty"].Value = table.Rows[i]["Qty"];
                     //dGridDetails.Rows[rows].Cells["Qty"].Value = table.Rows[i]["Qty"];

                     if (lstTopics.SelectedIndex == 3)  //for case sub contract
                     {
                         dGridDetails.Rows[rows].Cells["QtyToReceive"].Value = table.Rows[i]["QtyToReci"];
                         dGridDetails.Rows[rows].Cells["QtyToSend"].Value = table.Rows[i]["QtyToSend"];
                     }
                     else if (lstTopics.SelectedIndex == 4) //Purchase
                         dGridDetails.Rows[rows].Cells["QtyToReceive"].Value = table.Rows[i]["QtyToReci"];

                     else if (lstTopics.SelectedIndex == 1)  //Manufacturing
                         dGridDetails.Rows[rows].Cells["QtyToSend"].Value = table.Rows[i]["QtyToSend"];

                     else if ((lstTopics.SelectedIndex == 0 || lstTopics.SelectedIndex == 2) && tbl != "MfgPO")
                     {// labour
                         dGridDetails.Rows[rows].Cells["QtyToSend"].Value = table.Rows[i]["QtyToSend"];
                         dGridDetails.Rows[rows].Cells["QtyToReceive"].Value = table.Rows[i]["QtyToReci"];
                     }
                     else
                     {
                         dGridDetails.Rows[rows].Cells["QtyToSend"].Value = table.Rows[i]["QtyToSend"];
                         dGridDetails.Rows[rows].Cells["QtyToReceive"].Value = 0;
                     }


                     dGridDetails.Rows[rows].Cells["DueDate"].Value = string.Format(General.Retrieve_Name("select ValidTO from " + tbl + " where PoId=" + table.Rows[i]["POId"]), "dd/MM/yyyy");
                     dGridDetails.Columns["DueDate"].DefaultCellStyle.Format = "dd/MM/yyyy";

                     if (lstTopics.SelectedIndex == 3 || lstTopics.SelectedIndex == 4)   //for case SubContract
                         dGridDetails.Rows[rows].Cells["BalAmt"].Value = (Convert.ToDecimal(table.Rows[i]["QtyToReci"]) * Convert.ToDecimal(table.Rows[i]["Rate"])) - (Convert.ToDecimal(table.Rows[i]["QtyToReci"]) * Convert.ToDecimal(table.Rows[i]["Rate"]) * Convert.ToDecimal(table.Rows[i]["Discount"])) / 100;
                     else   //i.e case 1 and 2 for mfg. and Labour
                         dGridDetails.Rows[rows].Cells["BalAmt"].Value = (Convert.ToDecimal(table.Rows[i]["QtytoSend"]) * Convert.ToDecimal(table.Rows[i]["Rate"])) - (Convert.ToDecimal(table.Rows[i]["QtytoSend"]) * Convert.ToDecimal(table.Rows[i]["Rate"]) * Convert.ToDecimal(table.Rows[i]["Discount"])) / 100;



                     if (Convert.ToDouble(table.Rows[i]["QtyToSend"]) > 0 && table.Rows[i]["QtyToSend"].ToString() != table.Rows[i]["Qty"].ToString())
                     {
                        
                         InvNos = "";
                         DataTable Table1 = General.Get_DBRec_Details("Select InvNo from DcInv Where PONo in ('" + PONoInv + "')");
                         if (Table1.Rows.Count > 1)
                         {
                             for (int n = 0; n < Table1.Rows.Count; n++)
                             {
                                 InvNos = InvNos + "," + Table1.Rows[n]["InvNo"].ToString();
                             }
                         }
                         else if (Table1.Rows.Count > 0)
                         {
                             InvNos = Table1.Rows[0]["InvNo"].ToString();
                         }

                         dGridDetails.Rows[rows].Cells["InvNo"].Value = InvNos;
                         //DateTime invDate = invDate;                    //dGridDetails.Rows[i].Cells[j].Value == null ? "" : dGridDetails.Rows[i].Cells[j].Value.ToString();
                         dGridDetails.Rows[rows].Cells["InvoiceDate"].Value = Convert.ToDateTime(General.Retrieve_Name("Select InvDate from DcInv Where PONo ='" + PONoInv + "'")).ToShortDateString() == null ? "" : Convert.ToDateTime(General.Retrieve_Name("Select InvDate from DcInv Where PONo ='" + PONoInv + "'")).ToShortDateString();  //Table.Rows[i]["InvNo"].ToString();;
                        

                     }

                     
                     
                     dGridDetails.Update();
                 }

             }
        }


        private void chkPartial_CheckedChanged(object sender, EventArgs e)
        {
            int j = 0;

            if (chkPartial.Checked == true)
            {
                decimal summ = 0;
                //float Count = dGridDetails.Rows.Count;
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                   //if (dGridDetails.Rows[i].Cells["InvNo"].Value.ToString() == "" || dGridDetails.Rows[i].Cells["InvNo"].Value == null   && Convert.ToDouble(dGridDetails.Rows[i].Cells["QtyToSend"].Value) == Convert.ToDouble(dGridDetails.Rows[i].Cells["OrdQty"].Value))
                   //if (dGridDetails.Rows[i].Cells["InvNo"].Value == "" )
                       if (Convert.ToDouble(dGridDetails.Rows[i].Cells["QtyToSend"].Value) == Convert.ToDouble(dGridDetails.Rows[i].Cells["OrdQty"].Value))
                    {
                        if (dGridDetails.Rows[i].Cells["InvNo"].Value == null || dGridDetails.Rows[i].Cells["InvNo"].Value.ToString() == "")
                            dGridDetails.Rows[i].Visible = false;
                        //Count = Count - 1;
                        //j = Count;

                    }
                    else
                    {                                              
                        summ = summ + Convert.ToDecimal(dGridDetails.Rows[i].Cells["BalAmt"].Value);                       
                    }

                } 

                //decimal summ = 0;
                //for (Count = 0; Count < j; Count++)
                //{
                //    summ = summ + Convert.ToDecimal(dGridDetails.Rows[Count].Cells["BalAmt"].Value);
                //}

                if (summ > 0)
                    lblPendAmt.Text = "Rs. " + Math.Round(summ, 2);
                else
                    lblPendAmt.Text = "Nil";

            }
            else
            {
                lstFields_Click(sender, e);
                dGridDetails.Rows.Clear();
                cal_pendings_and_balance(lstFields.SelectedIndex);
            }
        }
        


        private void dGridDetails_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dGridDetails.Columns[e.ColumnIndex].Name == "Date" || dGridDetails.Columns[e.ColumnIndex].Name == "DueDate")
            {
                ShortFormDateFormat(e);
            }
        }

        private static void ShortFormDateFormat(DataGridViewCellFormattingEventArgs formatting)
        {
            if (formatting.Value != null)
            {
                try
                {
                    System.Text.StringBuilder dateString = new System.Text.StringBuilder();
                    DateTime theDate = DateTime.Parse(formatting.Value.ToString());

                    dateString.Append(theDate.Day);
                    dateString.Append("/");
                    dateString.Append(theDate.Month);                   
                    dateString.Append("/");
                    dateString.Append(theDate.Year.ToString().Substring(0));
                    formatting.Value = dateString.ToString();
                    formatting.FormattingApplied = true;
                }
                catch (FormatException)
                {
                    // Set to false in case there are other handlers interested trying to 
                    // format this DataGridViewCellFormattingEventArgs instance.
                    formatting.FormattingApplied = false;
                }
            }
        }

        private void chkDistinct_CheckedChanged(object sender, EventArgs e)
        {
            if (e != null) 
                chkDistinct_Click(sender, e);
        }

        private void chkDistinct_Click(object sender, EventArgs e)
        {
            int z, Y, j;
            if (dGridDetails.Rows.Count > 1)
                if (chkDistinct.Checked == false)
                {
                    //code to replace all the empty cells with previous row values
                    for (z = 1; z < dGridDetails.RowCount; z++)  //till the last but one row
                    {
                        for (Y = 0; Y < 6; Y++)  //only 6 columns to be made for distinct values
                        {
                            if (dGridDetails.Rows[z].Cells[Y].Value.ToString() == "")
                                dGridDetails.Rows[z].Cells[Y].Value = dGridDetails.Rows[z - 1].Cells[Y].Value;
                        }
                    }
                }
                else
                {
                    for (z = dGridDetails.Rows.Count - 1; z >= 1; z--)
                    {
                        for (j = 0; j < 6; j++) //only 6 columns to be made for distinct values
                        {
                            if (dGridDetails.Rows[z].Cells[j].Value.ToString().Trim(' ') == dGridDetails.Rows[z - 1].Cells[j].Value.ToString().Trim(' '))
                                dGridDetails.Rows[z].Cells[j].Value = "";
                        }
                    }
                }

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int z, i, j;

            if (txtSrch.Text != "")
            {
                if (dGridDetails.Rows.Count > 1)  //if only 2 rows(only one row with data) no need to search
                {

                    this.Cursor = Cursors.WaitCursor;
                    //code to fill the empty cells with the previous row value. since after each display of records we make distinct views
                    chkDistinct.Checked = false;
                    //Note at the end again distinct value is set 1

                    if (chkExact.Checked == false)
                    {
                        for (i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            if (i >= dGridDetails.RowCount)  //don't delete this line                            
                                break;

                            for (j = 0; j <= dGridDetails.ColumnCount - 1; j++)
                            {
                                if (dGridDetails.Rows[i].Cells[j].Value.ToString().Trim(' ').ToUpper().IndexOf(txtSrch.Text.Trim(' ').ToUpper()) + 1 < 1)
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
                                        dGridDetails.Rows[i].Cells[j].Selected = true;
                                        dGridDetails.DefaultCellStyle.BackColor = Color.Beige;
                                        j = dGridDetails.Columns.Count;   //set the next j to lastcol+1, so it Exit to next row i
                                        //the above can also be replaced with 'exit for'
                                    }
                                }
                            }
                        }
                        for (j = 0; j < dGridDetails.ColumnCount - 1; j++)
                        {
                            if (dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells[j].Value.ToString().Trim(' ').ToUpper().IndexOf(txtSrch.Text.Trim(' ').ToUpper()) + 1 < 1)
                            {
                                if (j == dGridDetails.ColumnCount - 1)
                                    dGridDetails.RowCount = dGridDetails.RowCount - 1;  // MSFlex.RemoveItem (msflex.Rows - 1)
                            }
                            else if (dGridDetails.Columns[j].Width != 0)  //search should be made for only visible columns                                   
                                dGridDetails.DefaultCellStyle.BackColor = Color.Beige;
                        }
                    }

                    else  //if chkExact is checked then
                    {
                        for (i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            if (i >= dGridDetails.Rows.Count )  //don't delete this line
                                break;

                            for (j = 0; j <= dGridDetails.ColumnCount - 1; j++)
                            {
                                if (dGridDetails.Rows[i].Cells[j].Value.ToString().ToUpper().Trim(' ') != txtSrch.Text.Trim(' ').ToUpper())
                                {


                                    if (j == dGridDetails.ColumnCount - 1)
                                    {
                                        dGridDetails.Rows.RemoveAt(i);
                                        i = i - 1;
                                    }
                                }
                                else if (dGridDetails.Columns[j].Width != 0)    //if the search string is found in any column & search should be made for only visible columns
                                {
                                    dGridDetails.Rows[i].Cells[j].Selected = true;
                                    dGridDetails.DefaultCellStyle.BackColor = Color.Beige;
                                    j = dGridDetails.ColumnCount;    //set the next j to lastcol+1, so it Exit to next row i
                                    //the above can also be replaced with 'exit for'
                                }
                            }

                        }
                        for (j = 0; j < dGridDetails.ColumnCount - 1; j++)
                        {
                            if (dGridDetails.Rows[dGridDetails.RowCount - 1].Cells[j].Value.ToString().ToUpper().Trim(' ') != txtSrch.Text.Trim(' ').ToUpper())
                            {

                                if (j == dGridDetails.ColumnCount - 1)
                                {
                                    dGridDetails.RowCount = dGridDetails.RowCount - 1; // MSFlex.RemoveItem (msflex.Rows - 1)
                                }
                            }
                            else if (dGridDetails.Columns[j].Width != 0) //search should be made for only visible columns
                                dGridDetails.DefaultCellStyle.BackColor = Color.Beige;
                        }
                    }
                }
                //code to empty cells which is duplicating with the previous row value. since after each display of records we make distinct views
                chkDistinct.Checked = true;

                this.Cursor = Cursors.Default;
            }

            else
            {
                MessageBox.Show(Form.ActiveForm, "No text to Search!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DateTime dateTime;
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
                //Funny
                app.Visible = true;
                // get the reference of first sheet. By default its name is Sheet1.
                // store its reference to worksheet
                try
                {
                    //Fixed:(Microsoft.Office.Interop.Excel.Worksheet)
                    worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.Sheets["Sheet1"];
                    worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.ActiveSheet;
                    // changing the name of active sheet
                    worksheet.Name = "PO Pending List";

                    Excel.Range range = worksheet.get_Range(row, column);

                    range = worksheet.Range[(Excel.Range)worksheet.Cells[1, 1], (Excel.Range)worksheet.Cells[1, Index + 1]];

                    worksheet.Range[(Excel.Range)worksheet.Cells[1, 1], (Excel.Range)worksheet.Cells[1, Index + 1]].Merge();
                    worksheet.Range[(Excel.Range)worksheet.Cells[1, 1], (Excel.Range)worksheet.Cells[1, Index + 1]].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    worksheet.Range[(Excel.Range)worksheet.Cells[1, 1], (Excel.Range)worksheet.Cells[1, Index + 1]].Font.Bold = true;

                    ((Excel.Range)worksheet.Cells[1, 1]).Value2 = Variabl.gCompanyName;
                    string temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
                    //((Excel.Range)worksheet.Cells[2, 1]).Value2 = temp;
                 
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
                            if (i <= dGridDetails.Rows.Count - 1 && dGridDetails.Rows[i].Cells[j].Value != null && DateTime.TryParseExact(dGridDetails.Rows[i].Cells[j].Value.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
                                worksheet.Cells[i + 5, j + 1] = "'" + dGridDetails.Rows[i].Cells[j].Value.ToString();
                            else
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

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

       

        private void lstTopics_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lstFields_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //private void chkPartial_CheckedChanged(object sender, EventArgs e)
        //{
        //    int j = 0;

        //    if (chkPartial.Checked == true)
        //    {
        //        decimal summ = 0;
        //        int Count = dGridDetails.Rows.Count;
        //        for (int i = 0; i < dGridDetails.Rows.Count; i++)
        //        {
        //            if (dGridDetails.Rows[i].Cells["InvNo"].Value == "")
        //            {
        //                dGridDetails.Rows[i].Visible = false;
        //                //Count = Count - 1;
        //                //j = Count;

        //            }
        //            else
        //            {

        //                summ = summ + Convert.ToDecimal(dGridDetails.Rows[i].Cells["BalAmt"].Value);

        //            }

        //        }

        //        decimal summ = 0;
        //        for (Count = 0; Count < j; Count++)
        //        {
        //            summ = summ + Convert.ToDecimal(dGridDetails.Rows[Count].Cells["BalAmt"].Value);
        //        }

        //        if (summ > 0)
        //            lblPendAmt.Text = "Rs. " + Math.Round(summ, 2);
        //        else
        //            lblPendAmt.Text = "Nil";

        //    }
        //    else
        //    {
        //        lstFields_Click(sender, e);
        //        dGridDetails.Rows.Clear();
        //        cal_pendings_and_balance(lstFields.SelectedIndex);
        //    }
        //}

             
             

       
    }
}
