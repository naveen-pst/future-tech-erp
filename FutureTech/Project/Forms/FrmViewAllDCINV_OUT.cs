using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using MySql.Data.MySqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;


using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

using Excel = Microsoft.Office.Interop.Excel;

namespace eTrans.Forms
{
    public partial class FrmViewAllDCINV_OUT : Form
    {
        public FrmViewAllDCINV_OUT()
        {
            InitializeComponent();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void FrmViewAllDCINV_OUT_Load(object sender, EventArgs e)
        {
            groupBox7.Visible = false;
            rdbInvoice.Checked = true;
            btnView.Enabled = false;
            load_listValues();
            dtpFromDate.Value = Convert.ToDateTime("1/" + Convert.ToDateTime(DateTime.Now).Month + "/" + Convert.ToDateTime(DateTime.Now).Year);             
            dtpToDate.Value = DateTime.Now;
        }

        private void load_listValues()
        {
            lstTopics.Items.Add("ALL");
            lstTopics.Items.Add("TRADING/MANUFACTURING");
            lstTopics.Items.Add("LABOUR WORK");
            lstTopics.Items.Add("SUB CONTRACT");
            //lstTopics.Items.Add("PURCHASE");
        }

        private void lstTopics_Click(object sender, EventArgs e)
        {
            dGridDetails.Visible = false;
            btnView.Enabled = false;
            //btnPrint.Enabled = false;
            load_fields();
            //lblPendAmt.Text = "";
            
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
                case 1:  //"Trading/Manufacturing"
                    tQuery = "select CustId,CustName from Customer where CustId in (select distinct (custid) from dcinv where DcDate between #" + dtpFromDate.Value.ToString("MM/dd/yyyy") + "# and #" + dtpToDate.Value.ToString("MM/dd/yyyy") + "# OR InvDate between #" + dtpFromDate.Value.ToString("MM/dd/yyyy") + "# and #" + dtpToDate.Value.ToString("MM/dd/yyyy") + "#) Order by CustName";
                    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                    table = new DataTable();
                    adapter.Fill(table);
                    //If UCase(lstFields.Text) = UCase("manufacturing") Then
                    //Call clsobj.load_list(lstName, "select  custid,custname from customer where custid in (select distinct (custid) from dcinv where DCdatet between #" & Format(dtpFrom.Value, "mm/dd/yyyy") & "# and #" & Format(dtpTo.Value, "mm/dd/yyyy") & "#) order by custname")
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
                        MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    break;
            }


        }

        private void lstFields_Click(object sender, EventArgs e)
        {
            groupBox7.Visible = true;
            rdbInvoice.Checked = true;
            btnView.Enabled = false;
            if (rdbDC.Checked == true)
                rdbDC_Click(sender,e);
            else
                rdbInvoice_Click(sender,e);


        }

        private void rdbDC_Click(object sender, EventArgs e)
        {

        }

        private void rdbInvoice_Click(object sender, EventArgs e)
        {
            lstDcInv.DataSource = null;
            string tQuery = "";
            int cnt;
            string TotcustIds="";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();
            lstDcInv.Refresh();
            if (lstFields.SelectedIndex > 0)
            {
                switch (lstTopics.SelectedIndex)
                {
                    case 1:  //"Trading/Manufacturing"
                        tQuery = "select DcInvid,InvNo from DcInv where Custid=" + lstFields.SelectedValue + " and InvNo is not null  and InvDate between #" + dtpFromDate.Value.ToString("MM/dd/yyyy") + "# and #" + dtpToDate.Value.ToString("MM/dd/yyyy") + " 23:59#  order by InvNo ";
                        adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                        table = new DataTable();
                        adapter.Fill(table);
                        if (table.Rows.Count > 0)
                        {
                            DataRow dr = table.NewRow();
                            dr[1] = "ALL";
                            table.Rows.InsertAt(dr, 0);
                            lstDcInv.DataSource = table;
                            lstDcInv.DisplayMember = "InvNo";
                            lstDcInv.ValueMember = "DcInvId";
                        }
                        else
                            MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        break;
                }
            }
            else
                switch (lstTopics.SelectedIndex)
                {
                    case 1:  //"Trading/Manufacturing"
                        for (cnt = 1; cnt < lstFields.Items.Count; cnt++)
                        {
                            lstFields.SetSelected(cnt, true);
                            if (TotcustIds == "")
                                TotcustIds = Convert.ToString(lstFields.SelectedValue);
                            else
                                TotcustIds = TotcustIds + " , " + lstFields.SelectedValue;
                        }
                        //TotcustIds = TotcustIds.Substring(0, TotcustIds.Length - 1);
                        tQuery = "select DcInvid,InvNo from DcInv where Custid in (" + TotcustIds + ") and InvNo is not null  and InvDate between #" + dtpFromDate.Value.ToString("MM/dd/yyyy") + "# and #" + dtpToDate.Value.ToString("MM/dd/yyyy") + " 23:59#  order by InvNo ";
                        adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                        table = new DataTable();
                        adapter.Fill(table);
                        if (table.Rows.Count > 0)
                        {
                            DataRow dr = table.NewRow();
                            dr[1] = "ALL";
                            table.Rows.InsertAt(dr, 0);
                            lstDcInv.DataSource = table;
                            lstDcInv.DisplayMember = "InvNo";
                            lstDcInv.ValueMember = "DcInvId";
                        }
                        else
                            MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        break;
                }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            int cnt;
            if (rdbInvoice.Checked == true)
            {
                if (lstDcInv.Visible == true && lstDcInv.SelectedIndex > 0)
                {
                    dGridDetails.Rows.Clear();
                    Disp_Recs_For("select * from DcInvSub where DcInvId in (" + lstDcInv.SelectedValue + ")", "DcInvId", "DcInvSub");
                }
                else
                {
                    dGridDetails.Rows.Clear();
                    for (cnt = 1; cnt < lstDcInv.Items.Count; cnt++)
                    {
                        lstDcInv.SetSelected(cnt, true);
                        Disp_Recs_For("select * from DcInvSub where DcInvId in (" + lstDcInv.SelectedValue + ")", "DcInvId", "DcInvSub");
                    }
                    lstDcInv.SetSelected(0, true);
                }
            }
            Cursor.Current = Cursors.Default;
        }


        private void Disp_Recs_For(string tQuery, string tmp_fld, string tmp_tbl)
        {
            dGridDetails.Visible = true;
            //dGridDetails.Rows.Clear();
            DataTable Table = General.Get_DBRec_Details(tQuery);
            if (Table.Rows.Count != 0)
            {
                for (int i = 0; i < Table.Rows.Count; i++)
                {
                    int rows = Convert.ToInt32(dGridDetails.Rows.Count);
                    dGridDetails.Rows.Add();

                    dGridDetails.Rows[rows].Cells["CustId"].Value = General.Retrieve_Name("Select CustName from Customer Where CustId =(Select CustId from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + ")");
                    dGridDetails.Rows[rows].Cells["PONo"].Value = General.Retrieve_Name("Select PoNo from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + "");  //Table.Rows[i]["PONo"].ToString();
                    dGridDetails.Rows[rows].Cells["PoDate"].Value = Convert.ToDateTime(General.Retrieve_Name("Select PoDate from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + "")).ToShortDateString();  //Table.Rows[i]["PoDate"].ToString();
                    dGridDetails.Rows[rows].Cells["ProfInvNo"].Value = General.Retrieve_Name("Select ProfInvNo from MfgPO Where PONo =(Select PONo from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + ")");   //Table.Rows[i]["ProfInvNo"].ToString();
                    dGridDetails.Rows[rows].Cells["ProfInvDate"].Value = Convert.ToString(General.Retrieve_Name("Select ProfInvDate from MfgPO Where PONo =(Select PONo from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + ")")).ToString();  //Table.Rows[i]["ProfInvDate"].ToString();
                    dGridDetails.Rows[rows].Cells["InvNo"].Value = General.Retrieve_Name("Select InvNo from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + "");   //Table.Rows[i]["InvNo"].ToString();
                    dGridDetails.Rows[rows].Cells["InvDate"].Value = Convert.ToDateTime(General.Retrieve_Name("Select InvDate from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + "")).ToShortDateString();   //Table.Rows[i]["InvDate"].ToString();
                    dGridDetails.Rows[rows].Cells["TotVal"].Value = General.Retrieve_Name("Select TotVal from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + "");   //Table.Rows[i]["TotVal"].ToString();
                    dGridDetails.Rows[rows].Cells["DebitAmt"].Value = General.Retrieve_Name("Select DebitAmt from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + "");   //Table.Rows[i]["DebitAmt"].ToString();
                    dGridDetails.Rows[rows].Cells["DebitRem"].Value = General.Retrieve_Name("Select DebitRem from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + "");   //Table.Rows[i]["DebitRem"].ToString();
                    dGridDetails.Rows[rows].Cells["Balance"].Value = General.Retrieve_Name("Select Balance from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + "");   //Table.Rows[i]["Balance"].ToString();
                    dGridDetails.Rows[rows].Cells["CST"].Value = General.Retrieve_Name("Select CST from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + "");   //Table.Rows[i]["CST"].ToString();
                    dGridDetails.Rows[rows].Cells["IsFormC"].Value = General.Retrieve_Name("Select IsFormC from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + "");   //Table.Rows[i]["IsFormC"].ToString();
                    dGridDetails.Rows[rows].Cells["Excise"].Value = General.Retrieve_Name("Select Excise from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + "");   //Table.Rows[i]["Excise"].ToString();
                    dGridDetails.Rows[rows].Cells["CessOnED"].Value = General.Retrieve_Name("Select CessOnED from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + "");   //Table.Rows[i]["CessOnED"].ToString();
                    dGridDetails.Rows[rows].Cells["VAT"].Value = General.Retrieve_Name("Select VAT from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + "");   //Table.Rows[i]["VAT"].ToString();
                    dGridDetails.Rows[rows].Cells["HighCessOnED"].Value = General.Retrieve_Name("Select HighCessOnED from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + "");   //Table.Rows[i]["HighCessOnED"].ToString();
                    dGridDetails.Rows[rows].Cells["IsFormH"].Value = General.Retrieve_Name("Select IsFormH from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + "");   //Table.Rows[i]["IsFormH"].ToString();
                    dGridDetails.Rows[rows].Cells["PackForwdPer"].Value = General.Retrieve_Name("Select PackForwdPer from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + "");   //Table.Rows[i]["PackForwdPer"].ToString();
                    dGridDetails.Rows[rows].Cells["TransCharge"].Value = General.Retrieve_Name("Select TransCharge from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + "");   //Table.Rows[i]["TransCharge"].ToString();
                    dGridDetails.Rows[rows].Cells["AnyOtherChrg"].Value = General.Retrieve_Name("Select AnyOtherChrg from DcInv Where DcInvId =" + Table.Rows[i]["DcInvId"].ToString() + "");   //Table.Rows[i]["AnyOtherChrg"].ToString();

                    dGridDetails.Rows[rows].Cells["SlNo"].Value = Table.Rows[i]["SlNo"].ToString();
                    dGridDetails.Rows[rows].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId =" + Table.Rows[i]["ItemId"].ToString());
                    dGridDetails.Rows[rows].Cells["ProdName"].Value = General.Retrieve_Name("Select ProdName from ProductS Where ItemId =" + Table.Rows[i]["ItemId"].ToString());  //Table.Rows[i]["ProdName"].ToString();
                    dGridDetails.Rows[rows].Cells["Size"].Value = Table.Rows[i]["Size"].ToString();
                    dGridDetails.Rows[rows].Cells["Colour"].Value = Table.Rows[i]["Colour"].ToString();
                    dGridDetails.Rows[rows].Cells["Qty"].Value = Table.Rows[i]["Qty"].ToString();
                    dGridDetails.Rows[rows].Cells["Rate"].Value = Table.Rows[i]["Rate"].ToString();
                    dGridDetails.Rows[rows].Cells["Discount"].Value = Table.Rows[i]["Discount"].ToString();
                    dGridDetails.Rows[rows].Cells["Amount"].Value = Table.Rows[i]["Amount"].ToString();
                }
            }
        }

        private void lstDcInv_Click(object sender, EventArgs e)
        {
            btnView.Enabled = true;
        }

        private void btnPrintTaxInv_Click(object sender, EventArgs e)
        {
            if (dGridDetails.Rows.Count > 0)
            {
                string column;
                int Index = dGridDetails.Columns.Count - 1;
                char letter = (char)('A' + (char)(Index % 26));
                string row = "A4";
                if(Index>26)
                    column = "A" + letter + "4";
                else
                    column = "" + letter + "4";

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
                    worksheet.Name = "View Pending List";

                    Excel.Range range = worksheet.get_Range(row, column);

                    range = worksheet.Range[(Excel.Range)worksheet.Cells[1, 1], (Excel.Range)worksheet.Cells[1, Index + 1]];

                    //string temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
                    //((Excel.Range)worksheet.Cells[2, 1]).Value2 = temp;
                    worksheet.Range[(Excel.Range)worksheet.Cells[2, 1], (Excel.Range)worksheet.Cells[2, Index + 1]].Merge();
                    worksheet.Range[(Excel.Range)worksheet.Cells[2, 1], (Excel.Range)worksheet.Cells[2, Index + 1]].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    worksheet.Range[(Excel.Range)worksheet.Cells[2, 1], (Excel.Range)worksheet.Cells[2, Index + 1]].Font.Bold = true;
                    //((Excel.Range)worksheet.Cells[3, 1]).Value2 = "From : " + dtpFrom.Value.ToShortDateString() + " To : " + dtpTo.Value.ToShortDateString();
                    //worksheet.Range[(Excel.Range)worksheet.Cells[3, 1], (Excel.Range)worksheet.Cells[3, Index + 1]].Font.Bold = true;
                    //worksheet.Range[(Excel.Range)worksheet.Cells[3, 1], (Excel.Range)worksheet.Cells[3, Index + 1]].Merge();
                    //worksheet.Range[(Excel.Range)worksheet.Cells[3, 1], (Excel.Range)worksheet.Cells[3, Index + 1]].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                    range.Merge();
                    range.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    range.Font.Bold = true;//Sets the Bold

                    ((Excel.Range)worksheet.Cells[1, 1]).Value2 = Variabl.gCompanyName;

                    //worksheet.Range["A1", column].Merge();
                    // storing header part in Excel
                    int m = 1;
                    for (int i = 1; i < dGridDetails.Columns.Count + 1; i++)
                    {
                        if (dGridDetails.Columns[i - 1].Visible == true)
                        {
                            worksheet.Cells[4, m] = dGridDetails.Columns[i - 1].HeaderText;
                            m = m + 1;
                        }


                    }

                    worksheet.PageSetup.CenterHeader = "Center Page Header";
                    range = worksheet.get_Range(row, column);
                    range.Interior.ColorIndex = 15;//This sets it to gray
                    range.Font.Bold = true;//Sets the Bold
                    range.NumberFormat = "@";//Sets it to numeric
                    int n = 1;
                    
                    for (int i = 1; i < dGridDetails.Rows.Count + 1; i++)
                    {
                        

                        for (int j = 1; j < dGridDetails.Columns.Count + 1; j++)
                        {
                            if (dGridDetails.Columns[j-1].Visible == true)
                            {
                                worksheet.Cells[i + 5, n] = dGridDetails.Rows[i-1].Cells[j-1].Value == null ? "" : dGridDetails.Rows[i-1].Cells[j-1].Value.ToString();
                                n++;
                                
                            }
                        }
                        n = 1;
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
