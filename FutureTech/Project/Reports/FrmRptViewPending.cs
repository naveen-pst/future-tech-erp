using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using eTrans.Modules;
using System.Globalization;

using Excel = Microsoft.Office.Interop.Excel;

namespace eTrans.Reports
{
    public partial class FrmRptViewPending : Form
    {
        public FrmRptViewPending()
        {
            InitializeComponent();
        }

        private void FrmRptViewPending_Load(object sender, EventArgs e)
        {
            load_listValues();
            dGridDetails.Visible = false;
            btnPrint.Enabled = true;
            //txtSrch.Visible = false;
            //btnSearch.Visible = false;
            //chkExact.Visible = false;
            dGridDetails.Rows.Clear();
        }

        private void load_listValues()
        {
            lstTopics.Items.Add("MANUFACTURING");
            lstTopics.Items.Add("LABOUR WORK");
            lstTopics.Items.Add("SUB CONTRACT");
            lstTopics.Items.Add("PURCHASE");
            lstTopics.Items.Add("SERVICE BILLS (In)");
            lstTopics.Items.Add("SERVICE BILLS (Out)");
            lstTopics.Items.Add("MFG. & LABOUR WORK");
        }

        private void lstTopics_Click(object sender, EventArgs e)
        {
            dGridDetails.Visible = false;
            create_msflexHeading();
            btnPrint.Enabled = true;
            load_fields();
            //lblPendAmt.Text = "";
        }

        private void create_msflexHeading()
        {
            if (lstTopics.Text.ToUpper().Trim(' ') == "PURCHASE")
            {
                dGridDetails.Columns["CustName"].HeaderText = "Vendor Name";
                dGridDetails.Columns["CreditDebit"].HeaderText = "Credit Note";
                dGridDetails.Columns["AmtPaidRecd"].HeaderText = "Amt. Paid";
            }
            else if (lstTopics.Text.ToUpper().Trim(' ') == "SUB CONTRACT")
            {
                dGridDetails.Columns["CustName"].HeaderText = "SUB CONTRACT";
                dGridDetails.Columns["CreditDebit"].HeaderText = "Credit Note";
                dGridDetails.Columns["AmtPaidRecd"].HeaderText = "Amt. Paid";
            }
            else //if (lstTopics.Text.ToUpper().Trim(' ') == "MANUFACTURING")
            {
                dGridDetails.Columns["CustName"].HeaderText = "Customer Name";
                dGridDetails.Columns["CreditDebit"].HeaderText = "Debit Note";
                dGridDetails.Columns["AmtPaidRecd"].HeaderText = "Amt. Recd";
            }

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

                case 0:  //"MANUFACTURING"
                    tQuery = "select CustId,CustName from Customer where CustId in (select CustId from DcInv where InvNo is not null and InvNo<>'Nil' and balance>0) order by CustName";
                    // clsobj.load_list(lstFields, "select * from customer where custid in (select custid from DcInv where InvNo is not null and InvNo<>'Nil' and balance>0) order by custname")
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
                case 1: //"LABOUR WORK"
                    tQuery = "select CustId,CustName from customer where CustId in (select CustId from DcOutgoingInv where InvNo is not null and InvNo<>'Nil' and balance>0) order by CustName";
                    // clsobj.load_list(lstFields, "select * from customer where custid in (select custid from DcOutgoingInv where InvNo is not null and InvNo<>'Nil' and balance>0) order by custname")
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
                case 2: //"SUB CONTRACT"
                    tQuery = "select SuppId,Suppname from Supplier where suppid in (select Suppid from DcSubConIncoming where InvNo is not null and InvNo<>'Nil' and balance>0) order by Suppname";
                    // clsobj.load_list(lstFields, "select * from Supplier where suppid in (select Suppid from DcSubConIncoming where InvNo is not null and InvNo<>'Nil' and balance>0) order by Suppname")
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
                case 3:  //"PURCHASE"
                    tQuery = "select VendId,VendName from Vendor where VendId in (select VendId from Purchase where balance>0) order by VendName";
                    // clsobj.load_list(lstFields, "select * from Vendor where vendorcode in (select vendorcode from Purchase where balance>0) order by VendorName")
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
                case 4:  //"SERVICE BILLS (In)"
                    tQuery = "select distinct CustId,CustName from ServiceCustomer where CustId in (select distinct(CustId) from ServiceInv where InvNoIn is not Null and InvNoIn<>'Nil' and Balance>0) Order by CustName";
                    //Call clsobj.load_list1(lstFields, "Select distinct(CustName) from ServiceInv Where InvNoIn is not Null and InvNoIn<>'Nil' and Balance>0 Order by CustName")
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
                case 5:  //"SERVICE BILLS (Out)"
                    tQuery = "select distinct CustId,CustName from ServiceCustomer where CustId in (select distinct(CustId) from ServiceInv Where InvNo is not Null and InvNo<>'Nil' and Balance>0) Order by CustName";
                    //clsobj.load_list1(lstFields, "Select distinct(CustName) from ServiceInv Where InvNo is not Null and InvNo<>'Nil' and Balance>0 Order by CustName")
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
                case 6:  //"MFG & LAB WORK"
                    tQuery = "(select CustId,CustName from Customer where CustId in (select CustId from DcInv where InvNo is not null and InvNo<>'Nil' and balance>0) order by custname) UNION (select CustId,CustName from customer where custid in (select custid from DcOutgoingInv where InvNo is not null and InvNo<>'Nil' and balance>0) order by custname) order by custname";
                    //Call clsobj.load_list(lstFields, "(select * from customer where custid in (select custid from DcInv where InvNo is not null and InvNo<>'Nil' and balance>0) order by custname) UNION (select * from customer where custid in (select custid from DcOutgoingInv where InvNo is not null and InvNo<>'Nil' and balance>0) order by custname) order by custname")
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
            }
        }

        private void lstFields_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            //if (lstFields.ListIndex > 0)
            //{
            //    msflex.ColWidth(0) = 0;
            //}
            //else
            //{
            //    msflex.ColWidth(0) = 1750;
            //}
            cal_pendings_and_balance();
            dGridDetails.Visible = true;
            Cursor.Current = Cursors.Default;

        }

        private void cal_pendings_and_balance()
        {
            int duedays = 0;
            int cnt = 0;
            //INSTANT C# TODO TASK: The 'On Error Resume Next' statement is not converted by Instant C#:
            if (lstTopics.SelectedIndex != -1 && lstFields.SelectedIndex != -1)
            {
                if (rdbZero.Checked == true)
                {
                    duedays = 0;
                }
                else if (rdb30.Checked == true)
                {
                    duedays = 30;
                }
                else if (rdb45.Checked == true)
                {
                    duedays = 45;
                }
                else if (rdb60.Checked == true)
                {
                    duedays = 60;
                }

                dGridDetails.Rows.Clear();
                switch (lstTopics.SelectedIndex)
                {
                    case 0: //MANUFACTURING 'DcInv
                        if (lstFields.SelectedIndex > 0) //except ALL selection
                        {
                            //                            If clsobj.chk_rec_exst("select * from DcInv where CustId=" & lstFields.ListIndex & " and Balance> 0") = True Then
                            //'''''''''''Call Disp_recs_for("Select CustId,InvNo,InvDate,TotVal,DebitAmt,TotVal-Balance-DebitAmt,Balance from DcInv where CustId=" & lstFields.ItemData(lstFields.ListIndex) & " and Balance> 0 and datediff(""y"",InvDateT,now())>=" & duedays & " order by InvDateT,InvNo ", "CUSTOMER")

                            Disp_recs_for("Select CustId,InvNo,InvDate,(Select ProfInvNo from MfgPO where PONo = DcInv.PoNo)as PI,TotVal,Debit,TDS,TotVal-Balance-DebitAmt,Balance from DcInv where invcancl=false and DcInvId in(Select Max(DcInvId) from DcInv Group By InvNo) and CustId=" + lstFields.SelectedValue + " and Balance> 0 and datediff(\"y\",InvDate,now())>=" + duedays + " order by InvDate,InvNo ", "CUSTOMER");
                        }
                        else
                        {
                            for (cnt = 1; cnt < lstFields.Items.Count; cnt++)
                            {
                                lstFields.SetSelected(cnt, true);
                                Disp_recs_for("Select CustId,InvNo,InvDate,(Select ProfInvNo from MfgPO where PONo = DcInv.PoNo)as PI,TotVal,Debit,TDS,TotVal-Balance-DebitAmt,Balance from DcInv where invcancl=false and DcInvId in(Select Max(DcInvId) from DcInv Group By InvNo) and CustId=" + lstFields.SelectedValue + " and Balance> 0 and datediff(\"y\",InvDate,now())>=" + duedays + " order by InvDate,InvNo ", "CUSTOMER");
                            }
                            lstFields.SetSelected(0, true);
                        }
                        break;
                    case 1: //LABOUR WORK 'DcOutgoingInv
                        if (lstFields.SelectedIndex > 0) //except ALL selection
                        {
                            Disp_recs_for("Select CustId,InvNo,InvDate,TotVal,Debit,TDS,TotVal-Balance-DebitAmt,Balance from DcOutgoingInv where  DcId in(Select Max(DcId) from DcOutgoingInv Group By InvNo) and CustId=" + lstFields.SelectedValue + " and Balance> 0 and datediff(\"y\",InvDate,now())>=" + duedays + " order by InvDate,InvNo ", "CUSTOMER");
                        }
                        else
                        {
                            for (cnt = 1; cnt < lstFields.Items.Count - 1; cnt++)
                            {
                                lstFields.SetSelected(cnt, true);
                                Disp_recs_for("Select CustId,InvNo,InvDate,TotVal,Debit,TDS,TotVal-Balance-DebitAmt,Balance from DcOutgoingInv where DcId in(Select Max(DcId) from DcOutgoingInv Group By InvNo) and CustId=" + lstFields.SelectedValue + " and Balance> 0 and datediff(\"y\",InvDate,now())>=" + duedays + " order by InvDate,InvNo ", "CUSTOMER");
                            }
                            lstFields.SetSelected(0, true);
                        }
                        break;
                    case 2: //SUB CONTRACT 'DcSubConIncoming
                        if (lstFields.SelectedIndex > 0) //except ALL selection
                        {
                            Disp_recs_for("Select SuppId,InvNo,InvDate,TotVal,Credit,TDS,TotVal-Balance-creditAmt,Balance from DcSubConIncoming where DcId in(Select Max(DcId) from DcSubConIncoming Group By InvNo,SuppId) and  suppId=" + lstFields.SelectedValue + " and Balance> 0 and datediff(\"y\",InvDate,now())>=" + duedays + " order by InvDate,InvNo ", "SUPPLIER");
                        }
                        else
                        {
                            for (cnt = 1; cnt < lstFields.Items.Count - 1; cnt++)
                            {
                                lstFields.SetSelected(cnt, true);
                                Disp_recs_for("Select suppid,InvNo,InvDate,TotVal,Credit,TDS,TotVal-Balance-creditAmt,Balance from DcSubConIncoming where DcId in(Select Max(DcId) from DcSubConIncoming Group By InvNo,SuppId) and suppId=" + lstFields.SelectedValue + " and Balance> 0 and datediff(\"y\",InvDateT,now())>=" + duedays + " order by InvDate,InvNo ", "SUPPLIER");
                            }
                            lstFields.SetSelected(0, true);
                        }
                        break;
                    case 3: //PURCHASE 'Purchase
                        if (lstFields.SelectedIndex > 0) //except ALL selection
                        {
                            Disp_recs_for("Select VendId,InvNo,InvDate,TotVal,Credit,TDS,TotVal-Balance-creditAmt,Balance from Purchase where InvId in(Select Max(InvId) from Purchase Group By InvNo,VendId) and VendId=" + lstFields.SelectedValue + " and Balance> 0 and datediff(\"y\",InvDate,now())>=" + duedays + " order by InvDate,InvNo ", "PURCHASE");
                        }
                        else
                        {
                            for (cnt = 1; cnt < lstFields.Items.Count - 1; cnt++)
                            {
                                lstFields.SetSelected(cnt, true);
                                Disp_recs_for("Select VendId,InvNo,InvDate,TotVal,Credit,TDS,TotVal-Balance-creditAmt,Balance from Purchase where PurchId in(Select Max(PurchId) from Purchase Group By InvNo,VendId) and VendId=" + lstFields.SelectedValue + " and Balance> 0 and datediff(\"y\",InvDate,now())>=" + duedays + " order by InvDate,InvNo ", "PURCHASE");
                            }
                            lstFields.SetSelected(0, true);
                        }
                        break;
                    case 4: //Srvice Bills Incoming
                        if (lstFields.SelectedIndex > 0) //except ALL selection
                        {
                            Disp_recs_for("Select CustId,InvNoIn,InvDate,TotVal,Debit,TDS,TotVal-Balance-DebitAmt,Balance from ServiceInv where ServiceId in(Select Max(ServiceId) from ServiceInv Where InvNoIn is not Null and InvNoIn<>'Nil' Group By InvNoIn,CustId) and CustId=" + lstFields.SelectedValue + " and Balance> 0 and datediff(\"y\",InvDate,now())>=" + duedays + " order by InvDate,InvNoIn ", "SERVICEINV");
                        }
                        else
                        {
                            for (cnt = 1; cnt < lstFields.Items.Count - 1; cnt++)
                            {
                                lstFields.SetSelected(cnt, true);
                                Disp_recs_for("Select CustId,InvNoIn,InvDate,TotVal,Debit,TDS,TotVal-Balance-DebitAmt,Balance from ServiceInv where ServiceId in(Select Max(ServiceId) from ServiceInv Where InvNoIn is not Null and InvNoIn<>'Nil' Group By InvNoIn,CustId) and CustId=" + lstFields.SelectedValue + " and Balance> 0 and datediff(\"y\",InvDate,now())>=" + duedays + " order by InvDate,InvNoIn ", "SERVICEINV");
                            }
                            lstFields.SetSelected(0, true);
                        }
                        break;
                    case 5: //Srvice Bills Outgoing
                        if (lstFields.SelectedIndex > 0) //except ALL selection
                        {
                            Disp_recs_for("Select CustId,InvNo,InvDate,TotVal,Debit,TDS,TotVal-Balance-DebitAmt,Balance from ServiceInv where ServiceId in(Select Max(ServiceId) from ServiceInv Where InvNo is not Null and InvNo<>'Nil' Group By InvNo,CustId) and CustId=" + lstFields.SelectedValue + " and Balance> 0 and datediff(\"y\",InvDate,now())>=" + duedays + " order by InvDate,InvNo ", "SERVICEINV");
                        }
                        else
                        {
                            for (cnt = 1; cnt < lstFields.Items.Count - 1; cnt++)
                            {
                                lstFields.SetSelected(cnt, true);
                                Disp_recs_for("Select CustId,InvNo,InvDate,TotVal,Debit,TDS,TotVal-Balance-DebitAmt,Balance from ServiceInv where ServiceId in(Select Max(ServiceId) from ServiceInv Where InvNo is not Null and InvNo<>'Nil' Group By InvNo,CustId) and CustId=" + lstFields.SelectedValue + " and Balance> 0 and datediff(\"y\",InvDate,now())>=" + duedays + " order by InvDate,InvNo ", "SERVICEINV");
                            }
                            lstFields.SetSelected(0, true);
                        }

                        break;
                    case 6:
                        if (lstFields.SelectedIndex > 0) //except ALL selection
                        {

                            Disp_recs_for("Select CustId,InvNo,InvDate,TotVal,Debit,TDS,TotVal-Balance-DebitAmt,Balance from DcInv where DcInvId in(Select Max(DcInvId) from DcInv Group By InvNo) and CustId=" + lstFields.SelectedValue + " and Balance> 0 and datediff(\"y\",InvDate,now())>=" + duedays + " order by InvDate,InvNo ", "CUSTOMER");
                            Disp_recs_for("Select CustId,InvNo,InvDate,TotVal,Debit,TDS,TotVal-Balance-DebitAmt,Balance from DcOutgoingInv where  DcId in(Select Max(DcId) from DcOutgoingInv Group By InvNo) and CustId=" + lstFields.SelectedValue + " and Balance> 0 and datediff(\"y\",InvDate,now())>=" + duedays + " order by InvDate,InvNo ", "CUSTOMER");
                        }
                        else
                        {
                            for (cnt = 1; cnt < lstFields.Items.Count - 1; cnt++)
                            {
                                lstFields.SetSelected(cnt, true);
                                Disp_recs_for("Select CustId,InvNo,InvDate,TotVal,Debit,TDS,TotVal-Balance-DebitAmt,Balance from DcInv where DcInvId in(Select Max(DcInvId) from DcInv Group By InvNo) and CustId=" + lstFields.SelectedValue + " and Balance> 0 and datediff(\"y\",InvDate,now())>=" + duedays + " order by InvDate,InvNo ", "CUSTOMER");
                                Disp_recs_for("Select CustId,InvNo,InvDate,TotVal,Debit,TDS,TotVal-Balance-DebitAmt,Balance from DcOutgoingInv where DcId in(Select Max(DcId) from DcOutgoingInv Group By InvNo) and CustId=" + lstFields.SelectedValue + " and Balance> 0 and datediff(\"y\",InvDate,now())>=" + duedays + " order by InvDate,InvNo ", "CUSTOMER");
                            }
                            lstFields.SetSelected(0, true);
                        }
                        break;
                }
                //if (msflex.rows < 2)
                //{
                //    MsgBox "No Records to Display...", Microsoft.VisualBasic.Constants.vbInformation, mdiSSI.msgTxt;
                //}
            }

        }

        private void Disp_recs_for(string qry, string Ref_tbl)
        {
            DataTable table = new DataTable();
            decimal tot = 0;
            string namE = null;
            table = General.Get_DBRec_Details(qry);
            if (table.Rows.Count > 0)
            {

                //clsobj.tmp_Rec.MoveFirst;
                if (Ref_tbl == "CUSTOMER")
                {
                    namE = General.Retrieve_Name("select CustName from Customer where CustId=" + Convert.ToInt32(table.Rows[0]["CustId"]));

                }
                else if (Ref_tbl == "SUPPLIER")
                {
                    namE = General.Retrieve_Name("select SUPPName from SUPPLIER where suppId=" + Convert.ToInt32(table.Rows[0]["suppId"]));

                }
                else if (Ref_tbl == "VENDOR")
                {
                    namE = General.Retrieve_Name("select VendName from Vendor where VendId=" + Convert.ToInt32(table.Rows[0]["VendId"]));

                }
                else if (Ref_tbl == "PURCHASE")
                {
                    namE = General.Retrieve_Name("select VendName from Vendor where VendId=" + Convert.ToInt32(table.Rows[0]["VendId"]));

                }
                else
                {
                    namE = General.Retrieve_Name("select CustName from ServiceCustomer where CustId=" + Convert.ToInt32(table.Rows[0]["CustId"]));

                }
                tot = 0;
                foreach (DataRow dRow in table.Rows)
                {
                    //msflex.rows = msflex.rows + 1;
                    dGridDetails.Rows.Add();
                    for (var i = 0; i < dGridDetails.ColumnCount - 3; i++)
                    {
                        int rows = dGridDetails.Rows.Count - 1;
                        if (i == 0)
                        {
                            //msflex.TextMatrix(msflex.rows - 1, 0) = namE;                     

                            dGridDetails.Rows[rows].Cells["CustName"].Value = namE;
                        }
                        else if (i == 1 || i == 2 || i == 3)
                        {
                            //msflex.TextMatrix(msflex.rows - 1, i) = clsobj.tmp_Rec.Fields(i);
                            dGridDetails.Rows[rows].Cells[i].Value = dRow[i];
                            if (i == 2)
                            {
                                dGridDetails.Rows[rows].Cells[i].Value = Convert.ToDateTime(dRow[i]).ToShortDateString();
                                //msflex.TextMatrix(msflex.Rows - 1, 6) = DateDiff("d", CDate(Format(msflex.TextMatrix(msflex.Rows - 1, 2), "MM/dd/yyyy")), Date)

                                //cdate is the conversion which converts the format of regional settings
                                //therefore cdate(format()) does not have any effect which is equal to cdate() only.dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells[2]
                                TimeSpan span = new TimeSpan();

                                //span = DateTime.Now.Subtract(Convert.ToDateTime(dGridDetails.Rows[rows].Cells[2].Value)); //original

                                span = DateTime.Now.Subtract(Convert.ToDateTime(dGridDetails.Rows[rows].Cells[2].Value));
                                
                                int tmpThisSession = span.Days;
                                dGridDetails.Rows[rows].Cells["DueDays"].Value = tmpThisSession;
                                //dGridDetails.Rows[rows].Cells["DueDays"].Value = Simulate.DateDiff(Simulate.DateInterval.Day, (msflex.TextMatrix(msflex.rows - 1, 2)).ToString("dd/mm/yyyy"), DateTime.ToString("dd/mm/yyyy"));
                            }
                        }
                        else
                        {
                            dGridDetails.Rows[rows].Cells[i].Value = Math.Round(Convert.ToDecimal(dRow[i]), 2).ToString("0.00");
                        }
                    }
                    tot = tot + Convert.ToDecimal(dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells[dGridDetails.ColumnCount - 3].Value);
                }
                dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells[dGridDetails.ColumnCount - 2].Value = Math.Round(tot, 3);
            }
        }

        private void rdbZero_Click(object sender, EventArgs e)
        {
            cal_pendings_and_balance();
        }

        private void rdb30_Click(object sender, EventArgs e)
        {
            cal_pendings_and_balance();
        }

        private void rdb45_Click(object sender, EventArgs e)
        {
            cal_pendings_and_balance();
        }

        private void rdb60_Click(object sender, EventArgs e)
        {
            cal_pendings_and_balance();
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
                    worksheet.Name = "View Pending List";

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






    }
}
