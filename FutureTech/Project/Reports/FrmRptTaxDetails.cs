using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Globalization;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

using Excel = Microsoft.Office.Interop.Excel;

namespace eTrans.Forms
{
    public partial class FrmRptTaxDetails : Form
    {
        string strSalestype;
        string CustQry;
        string Critqry;
        string NameQry;
        int rg1orexc;
        string BasQry;      
        string ExciseQry;
        string ExAvgQry;
        string TaxAvgQry;
        string TaxQry;
        DataTable TaxDetailsTable = new DataTable();

        public FrmRptTaxDetails()
        {
            InitializeComponent();
        }

        private void FrmRptTaxDetails_Load(object sender, EventArgs e)
        {
            dGridDetails.Visible = false;
            dGridDetailsLab.Visible = false;
            dGridDetailsService.Visible = false;
            dGridDetailsSubCon.Visible = false;
            dtpTo.Value = DateTime.Now;
            dtpFrom.Value = Convert.ToDateTime("1/" + Convert.ToDateTime(DateTime.Now).Month + "/" + Convert.ToDateTime(DateTime.Now).Year);
            btnSales.Checked = true;
            if (btnLabour.Checked == true)
                strSalestype = "Labour";
            else if (btnSales.Checked == true)
                strSalestype = "Sales";
            else if (btnPurchase.Checked == true)
                strSalestype = "Purchase";
            else if (btnSubCon.Checked == true)
                strSalestype = "Sub-Contract";
            else
                strSalestype = "Service";
        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {
            Init_Combos_RecordSet(strSalestype);
        }

        private void dtpTo_ValueChanged(object sender, EventArgs e)
        {
            Init_Combos_RecordSet(strSalestype);
        }

        public void Init_Combos_RecordSet(string strRptType)
        {
            if (strRptType == "Sales")
            {
                CustQry = "select custName from customer where custid=dcinv.custid";
                Critqry = "InvDate Is Not Null And dcinv.InvDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# ";
                General.Load_Combo1(cmbParty, "SELECT distinct(" + CustQry + ") FROM dcinv WHERE " + Critqry);
                //cmbParty.AddItem "All", 0;
                NameQry = "select custName  from customer where custid=dcinv.custid";
                Critqry = "InvDate Is Not Null And dcinv.InvDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + "  23:59# and DCinvId in (Select Max(DCinvId)  from DcInv Group by InvNo,custId) order by invdate,invno  "; //"order by dcinvid"

                if (rg1orexc == 1)
                {
                    //if (cmbTariff.Text == "All")
                    //    clsobj.open_temp_rec2("SELECT VAT,CST,Excise,cessOnED,KST,CessOnKST,HighCessOnED,Surcharge,AmtORPer,AnyOtherChrg,PackForwd,TotVal,InvNo,DiscountAmt,DiscountRs,InvAsPerRej,(" + NameQry + ") as partyname,InvDateT,TariffNo,DcInvId FROM dcinv WHERE invcancl=false and " + Critqry);
                    //else
                    //    clsobj.open_temp_rec2("SELECT VAT,CST,Excise,cessOnED,KST,CessOnKST,HighCessOnED,Surcharge,AmtORPer,AnyOtherChrg,PackForwd,TotVal,InvNo,DiscountAmt,DiscountRs,InvAsPerRej,(" + NameQry + ") as partyname,InvDateT,TariffClass,DcInvId FROM dcinv WHERE Invcancl=false and Tariffno='" + cmbTariff.Text.Trim(' ') + "' and " + Critqry);
                }
                else
                {
                    TaxDetailsTable = General.Get_DBRec_Details("SELECT VAT,CST,Excise,cessOnED,HighCessOnED,TransCharge,PackForwdRS,AnyOtherChrg,PackForwdPer,TotVal,InvNo,DiscountPer,DiscountRs,InvAsPerRej,(" + NameQry + ") as partyname,InvDate,TariffClass,DcInvId FROM dcinv WHERE invcancl=false and " + Critqry);
                }
            }
            else if (strRptType == "Labour")
            {
                CustQry = "select custName from customer where custid=DCOutGoingInv.custid";
                Critqry = "InvDate Is Not Null And DCOutGoingInv.InvDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# ";

                General.Load_Combo1(cmbParty, "SELECT distinct(" + CustQry + ") FROM DCOutGoingInv WHERE " + Critqry);
                //cmbParty.AddItem "All", 0;
                NameQry = "select custName  from customer where custid=DCOutgoingInv.custid";
                Critqry = "InvDate Is Not Null And DCOutgoingInv.InvDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# and DCId in (Select Max(DCId)  from DcOutgoingInv Group by InvNo,custId) order by invdate,invno  "; //"order by dcid"

                TaxDetailsTable = General.Get_DBRec_Details("SELECT VAT,ServTax,CessOnServTax,HighCessOnServTax,PFPerc,PFAmt,AnyOtherChrg,DiscPerc,DiscAmt,TotVal,InvNo,InvAsPerRej,(" + NameQry + ") as partyname,InvDate,TDS,dcid FROM DCOutgoingInv WHERE Invcancl=false and " + Critqry);
            }
            else if (strRptType == "Service")
            {
                CustQry = "select CustName from ServiceCustomer where custid= ServiceInv.custid";
                Critqry = "InvDate Is Not Null And ServiceInv.InvDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# ";
                General.Load_Combo1(cmbParty, "SELECT distinct(" + CustQry + ") FROM ServiceInv WHERE " + Critqry);
                //cmbParty.AddItem "All", 0;
                NameQry = "select CustName from ServiceCustomer where custid= ServiceInv.custid";
                Critqry = "InvDate Is Not Null And ServiceInv.InvDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# and ServiceId in (Select Max(ServiceId)  from ServiceInv Group by InvNo,custId) order by invdate,invno  "; //"order by dcid"
                TaxDetailsTable = General.Get_DBRec_Details("SELECT KVAT,ServTax,CessOnServTax,HighCessOnServTax,PFPerc,PFAmt,AnyOtherChrg,DiscPerc,DiscAmt,TotVal,InvNo,(" + NameQry + ") as partyname,InvDate,TDS,ServiceId,InvNoIn FROM ServiceInv WHERE Invcancl=false and " + Critqry);
            }
            else if (strRptType == "Sub-Contract")
            {
                CustQry = "select SuppName from Supplier where SuppId=DcSubConIncoming.SuppId";
                Critqry = "InvDateT Is Not Null And DcSubConIncoming.InvDateT between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59#";
                General.Load_Combo1(cmbParty, "SELECT distinct(" + CustQry + ") FROM DcSubConIncoming WHERE " + Critqry);
                //cmbParty.AddItem "All", 0;
                NameQry = "select SuppName  from Supplier where SuppId=DCSubConIncoming.SuppId";
                Critqry = "InvDateT Is Not Null And DCSubConIncoming.InvDateT between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# and DCId in (Select Max(DCId)  from DCSubConIncoming Group by InvNo,SuppId) order by invdateT,invno "; //order by dcid
                TaxDetailsTable = General.Get_DBRec_Details("SELECT VAT,ServTax,CessOnServTax,HighCessOnServTax,PackForwd,AnyOtherChrg,TotVal,InvNo,InvAsPerRej,(" + NameQry + ") as partyname,InvDateT,TDS,suppid FROM DCSubConIncoming WHERE Invcancl=false and " + Critqry);
            }
            else if (strRptType == "Purchase")
            {
                string AVG_EDcessQry;
                string EDcessQry ;
                string AVG_HEDcessQry ;
                string HEDcessQry ;
                string TotQtySupQry ;

                object purchaltqty ;

                CustQry = "select VendName from vendor where VendId=purchase.VendId";
                Critqry = "InvDate Is Not Null And Purchase.InvDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# ";
                General.Load_Combo1(cmbParty, "SELECT distinct(" + CustQry + ") FROM purchase WHERE " + Critqry);
                //cmbParty.AddItem "All", 0;

                BasQry = "(select sum((altqty*rate) - (altqty*rate*(discount/100)) ) from purchasesub where InvId=purchase.InvId)";

                TotQtySupQry = "(select sum(Qty) from purchasesub where InvId=purchase.InvId)";

                purchaltqty = "(select sum(altQty) from purchasesub where InvId=purchase.InvId)";

                NameQry = "(select VendName from vendor where VendId=purchase.VendId)";

                ExciseQry = "(select sum(ExcisePer)  from purchasesub where InvId= purchase.InvId)";


                ExAvgQry = "(select AVG(Excise) from purchasesub where InvId=purchase.InvId)";
                TaxAvgQry = "(select AVG(Taxes) from purchasesub where InvId=purchase.InvId)";


                TaxQry = "(select  (sum((" + BasQry + " + (excisePer ) + (excisePer * cessOnED / 100) + (excisePer  * HighCessOnED/100)) * (Taxes/100))) from purchasesub where InvId=purchase.InvId)";

                Critqry = " from Purchase where InvDate Is Not Null And InvDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59#  and InvId in (Select Max(InvId) from Purchase Group by InvNo,VendId) order by invdate,invno"; //order by InvId"

                EDcessQry = "(select sum((Excise)* (cessOnED/100))  from purchasesub where InvId= purchase.InvId)";
                AVG_EDcessQry = "(select AVG(cessOnED) from purchasesub where InvId=purchase.InvId)";

                HEDcessQry = "(select sum((Excise)* (HighCessOnED/100))  from purchasesub where InvId= purchase.InvId)";
                AVG_HEDcessQry = "(select AVG(HighCessOnED) from purchasesub where InvId=purchase.InvId)";

                TaxDetailsTable = General.Get_DBRec_Details("Select" + NameQry + " as partyname,InvNo,InvDate," + BasQry + " as BasicQty," + TaxAvgQry + " as TaxAvgQry," + TaxQry + " as TaxQry," + ExAvgQry + " as ExAvgQry," + ExciseQry + " as ExciseQry,TotVal,PFPerc,PF,TransChrgs,TINPerc,CSTPerc,OtherChrgs,InvId,ExcisePer,Excise,CessOnEDPer,HighCessEDPer,Discount,DiscountPerc,FinalDiscPer,FinalDiscAmt, " + AVG_EDcessQry + " as avgEDCess," + EDcessQry + " as EDCess," + AVG_HEDcessQry + " as avgHEDCess," + HEDcessQry + " as HEDCess, " + TotQtySupQry + " as TotQtySupQry," + purchaltqty + " as purchaltqty  " + Critqry + " ");
            }

        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            lblParty.Text = "Select a Customer";
            strSalestype = "Sales";
            Init_Combos_RecordSet(strSalestype);
        }

        private void btnLabour_Click(object sender, EventArgs e)
        {
            lblParty.Text = "Select a Customer";
            strSalestype = "Labour";
            Init_Combos_RecordSet(strSalestype);
        }

        private void btnSubCon_Click(object sender, EventArgs e)
        {
            lblParty.Text = "Select a SubContract";
            strSalestype = "Sub-Contract";
            Init_Combos_RecordSet(strSalestype);
        }

        private void btnPurchase_Click(object sender, EventArgs e)
        {
            lblParty.Text = "Select a Vendor";
            strSalestype = "Purchase";
            Init_Combos_RecordSet(strSalestype);
        }

        private void btnService_Click(object sender, EventArgs e)
        {
            lblParty.Text = "Select a Customer/Vendor";
            strSalestype = "Service";
            Init_Combos_RecordSet(strSalestype);
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            //Init_Grid();
            if (btnSales.Checked==true)
                load_Sales();
            else if (btnLabour.Checked == true)
                load_labour();
            else if (btnService.Checked == true)
                load_Service();
            else if (btnSubCon.Checked == true)
                load_Subcontract();
            else //If optPurchase.Value Then
                load_Purchase();
            Cursor.Current = Cursors.Default;
        }

        public void load_Purchase()
        {
            decimal T_PKG = 0;
            decimal T_INS = 0;
            decimal BASnPKG = 0;
            decimal MainEx = 0;
            decimal BasVAT = 0;
            decimal FinalDiscAmt = 0;
            decimal Basic = 0;
            decimal[] Tot_Val = new decimal[13];
            dGridDetails.Visible = false;
            dGridDetailsLab.Visible = false;
            dGridDetailsService.Visible = false;
            dGridDetailsSubCon.Visible = false;
            dGridDetailsPurch.Visible = true;
            dGridDetailsPurch.Rows.Clear();
            if (cmbParty.SelectedIndex == -1)
                TaxDetailsTable.DefaultView.RowFilter = TaxDetailsTable.ToString();
            else
                TaxDetailsTable.DefaultView.RowFilter = "partyname='" + cmbParty.Text.Trim() + "'";
            if (TaxDetailsTable.DefaultView.Count > 0)
            {
                int i = 0;                
                foreach (DataRowView dRow in TaxDetailsTable.DefaultView)
                {
                    if (Convert.ToDecimal(dRow["Discount"]) > 0)
                    {
                        Basic = Convert.ToDecimal(dRow["BasicQty"]) - Convert.ToDecimal(dRow["Discount"]);
                    }
                    else
                    {
                        Basic = (Convert.ToDecimal(dRow["BasicQty"]) - (Convert.ToDecimal(dRow["BasicQty"]) * (Convert.ToDecimal(dRow["DiscountPerc"]) / 100)));
                    }

                    if (Convert.ToDecimal(dRow["PFPerc"]) > 0)
                    {
                        T_PKG = (Basic + Convert.ToDecimal(dRow["PF"]) + Convert.ToDecimal(dRow["TaxAvgQry"])) * (Convert.ToDecimal(dRow["PFPerc"]) / 100);
                    }
                    else
                    {
                        T_PKG = Convert.ToDecimal(dRow["PF"]);
                    }

                    T_INS = ((Basic + Convert.ToDecimal(dRow["PF"]) + Convert.ToDecimal(dRow["TaxAvgQry"])) * (Convert.ToDecimal(dRow["TransChrgs"]) / 100));

                    dGridDetailsPurch.Rows.Add();
                    dGridDetailsPurch.Rows[i].Cells["InvIdP"].Value = i + 1;

                    dGridDetailsPurch.Rows[i].Cells["InvDateP"].Value = Convert.ToDateTime(dRow["InvDate"]).ToShortDateString(); //Invoice Date
                    dGridDetailsPurch.Rows[i].Cells["PartyNameP"].Value = dRow["partyname"]; //Vendor Name
                    dGridDetailsPurch.Rows[i].Cells["InvNoP"].Value = dRow["InvNo"]; //Invoice Noo
                    dGridDetailsPurch.Rows[i].Cells["BasicP"].Value = Basic.ToString("0.00"); //Basic Rate
                    Tot_Val[0] = Tot_Val[0] + Basic;
                    BasVAT = 0;
                    if (Convert.ToDecimal(dRow["ExAvgQry"]) > 0) //Taxes will be fetched from PurchaseSub Table
                    {
                        dGridDetailsPurch.Rows[i].Cells["ExcisePerP"].Value = Convert.ToDecimal(dRow["ExciseQry"]).ToString("0.00"); //AVG EX %
                        dGridDetailsPurch.Rows[i].Cells["ExciseValP"].Value = Convert.ToDecimal(dRow["ExAvgQry"]).ToString("0.00"); //EX VALUE

                        Tot_Val[1] = Tot_Val[1] + Convert.ToDecimal(dRow["ExAvgQry"]);

                        dGridDetailsPurch.Rows[i].Cells["CessOnEDPerP"].Value = Convert.ToDecimal(dRow["avgEDCess"]).ToString("0.00"); //AVG ED CESS %
                        dGridDetailsPurch.Rows[i].Cells["CessEDValP"].Value = Convert.ToDecimal(dRow["EDCess"]).ToString("0.00"); //EDCESS VALUE

                        Tot_Val[2] = Tot_Val[2] + Convert.ToDecimal(dRow["EDCess"]);


                        dGridDetailsPurch.Rows[i].Cells["HighCessEDPerP"].Value = Convert.ToDecimal(dRow["avgHEDCess"]).ToString("0.00"); //AVG HED CESS %
                        dGridDetailsPurch.Rows[i].Cells["HighCessEDP"].Value = Convert.ToDecimal(dRow["HEDCess"]).ToString("0.00"); //HED CESS VALUE

                        Tot_Val[3] = Tot_Val[3] + Convert.ToDecimal(dRow["HEDCess"]);


                        BasVAT = Basic + Convert.ToDecimal(dRow["ExAvgQry"]) + Convert.ToDecimal(dRow["EDCess"]) + Convert.ToDecimal(dRow["HEDCess"]);
                        if (Convert.ToDecimal(dRow["TINPercP"]) > 0)
                        {
                            dGridDetailsPurch.Rows[i].Cells["TINPercP"].Value = Convert.ToDecimal(dRow["TaxAvgQry"]).ToString("0.00"); //AVG VAT %
                            dGridDetailsPurch.Rows[i].Cells["TINValP"].Value = (BasVAT * Convert.ToDecimal(dRow["TaxAvgQry"]) / 100).ToString("0.00"); //VAT VALUE
                        }
                        else
                        {
                            dGridDetailsPurch.Rows[i].Cells["CSTPercP"].Value = Convert.ToDecimal(dRow["TaxAvgQry"]).ToString("0.00"); //AVG CST %
                            dGridDetailsPurch.Rows[i].Cells["CSTValP"].Value = (BasVAT * Convert.ToDecimal(dRow["TaxAvgQry"]) / 100).ToString("0.00"); //CST VALUE
                        }
                    }
                    else //Taxes will be fetched from Purchase Table
                    {
                        BASnPKG = Basic + T_PKG;

                        dGridDetailsPurch.Rows[i].Cells["ExcisePerP"].Value = Convert.ToDecimal(dRow["ExcisePer"]).ToString("0.00"); //Excise
                        if (Convert.ToDecimal(dRow["ExcisePer"]) > 0)
                        {
                            dGridDetailsPurch.Rows[i].Cells["ExciseValP"].Value = ((BASnPKG * Convert.ToDecimal(dRow["ExcisePer"])) / 100).ToString("0.00"); //Excise Val
                        }
                        else
                        {
                            dGridDetailsPurch.Rows[i].Cells["ExciseValP"].Value = Convert.ToDecimal(dRow["Excise"]).ToString("0.00"); //Excise Val
                        }

                        MainEx = Convert.ToDecimal(dGridDetailsPurch.Rows[i].Cells["ExciseValP"].Value);
                        Tot_Val[1] = Tot_Val[1] + MainEx;

                        dGridDetailsPurch.Rows[i].Cells["CessOnEDPerP"].Value = Convert.ToDecimal(dRow["CessOnEDPer"]).ToString("0.00"); //CessOnED
                        dGridDetailsPurch.Rows[i].Cells["CessEDValP"].Value = ((MainEx * Convert.ToDecimal(dRow["CessOnEDPer"])) / 100).ToString("0.00"); //CessOnED Value
                        Tot_Val[2] = Tot_Val[2] + (Convert.ToDecimal(dGridDetailsPurch.Rows[i].Cells["CessEDValP"].Value));

                        dGridDetailsPurch.Rows[i].Cells["HighCessEDPerP"].Value = Convert.ToDecimal(dRow["HighCessEDPer"]).ToString("0.00"); //HED
                        dGridDetailsPurch.Rows[i].Cells["HighCessEDP"].Value = ((MainEx * Convert.ToDecimal(dRow["HighCessEDPer"])) / 100).ToString("0.00"); //HED Value
                        Tot_Val[3] = Tot_Val[3] + (Convert.ToDecimal(dGridDetailsPurch.Rows[i].Cells["HighCessEDP"].Value));

                        BasVAT = BASnPKG + MainEx + Convert.ToDecimal(dGridDetailsPurch.Rows[i].Cells["CessEDValP"].Value) + Convert.ToDecimal(dGridDetailsPurch.Rows[i].Cells["HighCessEDP"].Value) + Convert.ToDecimal(dRow["TransChrgs"]);
                        if (Convert.ToDecimal(dRow["TINPerc"]) > 0)
                        {
                            dGridDetailsPurch.Rows[i].Cells["TINPercP"].Value = Convert.ToDecimal(dRow["TINPerc"]).ToString("0.00"); //AVG VAT %
                            dGridDetailsPurch.Rows[i].Cells["TINValP"].Value = ((BasVAT * Convert.ToDecimal(dRow["TINPerc"])) / 100).ToString("0.00"); //VAT VALUE
                        }
                        else
                        {
                            dGridDetailsPurch.Rows[i].Cells["CSTPercP"].Value = Convert.ToDecimal(dRow["CSTPerc"]).ToString("0.00"); //AVG CST %
                            dGridDetailsPurch.Rows[i].Cells["CSTValP"].Value = ((BasVAT * Convert.ToDecimal(dRow["CSTPerc"])) / 100).ToString("0.00"); //CST VALUE
                        }
                    }
                    Tot_Val[4] = Tot_Val[4] + Convert.ToDecimal(dGridDetailsPurch.Rows[i].Cells["TINValP"].Value);
                    Tot_Val[5] = Tot_Val[5] + Convert.ToDecimal(dGridDetailsPurch.Rows[i].Cells["CSTValP"].Value);


                    dGridDetailsPurch.Rows[i].Cells["PFPercP"].Value = Convert.ToDecimal(dRow["PFPerc"]).ToString("0.00"); //PKG %
                    dGridDetailsPurch.Rows[i].Cells["PFValP"].Value = T_PKG.ToString("0.00"); //PKG FORWARDING VALUE
                    Tot_Val[6] = Tot_Val[6] + T_PKG;

                    dGridDetailsPurch.Rows[i].Cells["TransChrgsP"].Value = Convert.ToDecimal(dRow["TransChrgs"]).ToString("0.00"); //INS %
                    Tot_Val[7] = Tot_Val[7] + T_INS;

                    dGridDetailsPurch.Rows[i].Cells["OtherChrgsP"].Value = Convert.ToDecimal(dRow["OtherChrgs"]).ToString("0.00"); //OTHER CHARGES
                    Tot_Val[8] = Tot_Val[8] + Convert.ToDecimal(dRow["OtherChrgs"]);


                    if (Convert.ToDecimal(dRow["FinalDiscPer"]) > 0)
                    {
                        dGridDetailsPurch.Rows[i].Cells["FinalDiscPerP"].Value = Convert.ToDecimal(dRow["FinalDiscPer"]).ToString("0.00"); //Final Disc %
                        if (Convert.ToDecimal(dRow["FinalDiscPer"]) > 0)
                        {
                            FinalDiscAmt = (BasVAT + Convert.ToDecimal(dGridDetailsPurch.Rows[i].Cells["TINValP"].Value) + Convert.ToDecimal(dGridDetailsPurch.Rows[i].Cells["CSTValP"].Value)) * Convert.ToDecimal(dRow["FinalDiscPer"]) / 100;
                        }
                        else
                        {
                            FinalDiscAmt = Convert.ToDecimal(dRow["TotVal"]) * Convert.ToDecimal(dRow["FinalDiscAmt"]) / 100;
                        }
                    }
                    else
                    {
                        dGridDetailsPurch.Rows[i].Cells["FinalDiscPerP"].Value = "0.00";
                        FinalDiscAmt = Convert.ToDecimal(dRow["FinalDiscAmt"]);
                    }
                    dGridDetailsPurch.Rows[i].Cells["FinalDiscAmtP"].Value = FinalDiscAmt.ToString("0.00"); //Final Disc VALUE
                    Tot_Val[9] = Tot_Val[9] + FinalDiscAmt;


                    dGridDetailsPurch.Rows[i].Cells["TotValP"].Value = Convert.ToDecimal(dRow["TotVal"]).ToString("0.00"); //Total Value
                    Tot_Val[10] = Tot_Val[10] + Convert.ToDecimal(dRow["TotVal"]);
                    //msflex.TextMatrix(msflex.Rows - 1, 16) = Format(.Fields("TDS"), "0.00")             'TDS Value

                    dGridDetailsPurch.Rows[i].Cells["GoodsQtyP"].Value = Convert.ToDecimal(dRow["TotQtySupQry"]);
                    Tot_Val[11] = Tot_Val[11] + Convert.ToDecimal(dRow["TotQtySupQry"]);

                    dGridDetailsPurch.Rows[i].Cells["NoOfItemsP"].Value = Convert.ToDecimal(dRow["purchaltqty"]);
                    Tot_Val[12] = Tot_Val[12] + Convert.ToDecimal(dRow["purchaltqty"]);

                    if (cmbParty.Text == "All")
                    {
                        dGridDetailsPurch.Rows[i].Cells["VATRegNoP"].Value = General.Retrieve_Name("select VATRegNo from vendor where VendName='" + Convert.ToDecimal(dRow["partyName"]).ToString().Replace("'", "''") + "'");
                    }
                    else
                    {
                        dGridDetailsPurch.Rows[i].Cells["VATRegNoP"].Value = General.Retrieve_Name("select VATRegNo from vendor where VendName='" + cmbParty.Text.Replace("'", "''") + "'");
                    }
                    i = i + 1;                    
                }
            }
        }

        public void load_Service()
        {
            decimal T_ST = 0; //ST
            decimal T_KVAT = 0; //KVAT
            decimal T_PKG = 0; //PKG
            decimal T_CessST = 0;
            decimal T_HighCessST = 0;
            decimal Bas_InvVAL = 0;
            decimal[] Tot_Val = new decimal[9]; //Totaling Heads
            decimal intQtySupplied = 0;
            dGridDetails.Visible = false;
            dGridDetailsLab.Visible = false;
            dGridDetailsService.Visible = true;
            dGridDetailsSubCon.Visible = false;
            dGridDetailsPurch.Visible = false;
            dGridDetailsService.Rows.Clear();
            if (cmbParty.SelectedIndex == -1)
                TaxDetailsTable.DefaultView.RowFilter = TaxDetailsTable.ToString();
            else
                TaxDetailsTable.DefaultView.RowFilter = "partyname='" + cmbParty.Text.Trim() + "'";
            if (TaxDetailsTable.DefaultView.Count > 0)
            {
                int i = 0;
                foreach (DataRowView dRow in TaxDetailsTable.DefaultView)
                {
                    if (dRow["InvNo"] == null)
                    {
                        Bas_InvVAL = General.Retrieve_Decimal("SELECT Sum((qty*rate)-(qty*rate*(discount/100))) FROM ServiceInvSub WHERE  ServiceId in (select ServiceId from ServiceInv where invnoIn='" + dRow["InvnoIn"].ToString().Replace("'", "''") + "')");
                        intQtySupplied = General.Retrieve_Decimal("SELECT Sum(qty) FROM ServiceInvSub WHERE  Serviceid in (select ServiceId from ServiceInv where invnoIn='" + dRow["InvnoIn"].ToString().Replace("'", "''") + "')");
                    }
                    else
                    {
                        Bas_InvVAL = General.Retrieve_Decimal("SELECT Sum((qty*rate)-(qty*rate*(discount/100))) FROM ServiceInvSub WHERE  ServiceId in (select ServiceId from ServiceInv where invno='" + dRow["Invno"].ToString().Replace("'", "''") + "')");
                        intQtySupplied = General.Retrieve_Decimal("SELECT Sum(qty) FROM ServiceInvSub WHERE  Serviceid in (select ServiceId from ServiceInv where invno='" + dRow["Invno"].ToString().Replace("'", "''") + "')");
                    }

                    // Calculate Discount
                    if (Convert.ToDecimal(dRow["DiscPerc"]) > 0)
                    {
                        Bas_InvVAL = Bas_InvVAL - (Bas_InvVAL * Convert.ToDecimal(dRow["DiscPerc"]) / 100);
                    }
                    else
                    {
                        Bas_InvVAL = Bas_InvVAL - Convert.ToDecimal(dRow["DiscAmt"]);
                    }
                    //PackForwarding Value
                    if (Convert.ToDecimal(dRow["PFAmt"]) > 0)
                    {
                        T_PKG = Convert.ToDecimal(dRow["PFAmt"]);
                    }
                    else
                    {
                        T_PKG = (Bas_InvVAL) * Convert.ToDecimal(dRow["PFPerc"]) / 100;
                    }

                    Bas_InvVAL = Bas_InvVAL + T_PKG;

                    //KVAT Value
                    T_KVAT = (Bas_InvVAL * (Convert.ToDecimal(dRow["KVAT"]) / 100));

                    //Service TAX Value
                    T_ST = (Bas_InvVAL + T_KVAT) * (Convert.ToDecimal(dRow["ServTAX"]) / 100);

                    //cess on service tax
                    T_CessST = T_ST * (Convert.ToDecimal(dRow["cessonServTAX"]) / 100);

                    //Higher Ed. cess on service tax
                    T_HighCessST = T_ST * (Convert.ToDecimal(dRow["HighCessOnServTax"]) / 100);

                    dGridDetailsService.Rows.Add();
                    dGridDetailsService.Rows[i].Cells["ServiceId"].Value = i + 1;
                    dGridDetailsService.Rows[i].Cells["InvDateSR"].Value = Convert.ToDateTime(dRow["InvDate"]).ToShortDateString(); //Invoice Date
                    dGridDetailsService.Rows[i].Cells["PartySR"].Value = dRow["PartyName"]; //Customer Name
                    if (dRow["InvNo"] == null || dRow["InvNo"] == "")
                    {
                        dGridDetailsService.Rows[i].Cells["InvNoSR"].Value = Convert.ToDecimal(dRow["InvNoIn"]); //Invoice No
                    }
                    else
                    {
                        dGridDetailsService.Rows[i].Cells["InvNoIn"].Value = Convert.ToDecimal(dRow["InvNo"]); //Invoice No
                    }

                    dGridDetailsService.Rows[i].Cells["BasicSR"].Value = (Bas_InvVAL - T_PKG).ToString("0.00"); //Basic Rate
                    Tot_Val[0] = Tot_Val[0] + Bas_InvVAL;

                    dGridDetailsService.Rows[i].Cells["KVATSR"].Value = Convert.ToDecimal(dRow["KVAT"]).ToString("0.00"); //VAT %
                    dGridDetailsService.Rows[i].Cells["KVATValSR"].Value = T_KVAT.ToString("0.00"); //VAT Val
                    Tot_Val[1] = Tot_Val[1] + T_KVAT;

                    dGridDetailsService.Rows[i].Cells["ServTaxSR"].Value = Convert.ToDecimal(dRow["ServTax"]).ToString("0.00"); //Serve TAX %
                    dGridDetailsService.Rows[i].Cells["ServTaxValSR"].Value = T_ST.ToString("0.00"); //Serve TAX Val
                    Tot_Val[2] = Tot_Val[2] + T_ST;

                    dGridDetailsService.Rows[i].Cells["CessOnServTaxSR"].Value = Convert.ToDecimal(dRow["CessOnServTax"]).ToString("0.00"); //Serve TAX %
                    dGridDetailsService.Rows[i].Cells["CessOnServTaxValSR"].Value = T_CessST.ToString("0.00"); //Serve TAX Val
                    Tot_Val[3] = Tot_Val[3] + T_CessST;

                    //High Cess on Serv Tax
                    dGridDetailsService.Rows[i].Cells["HighCessOnServTaxSR"].Value = Convert.ToDecimal(dRow["HighCessOnServTax"]).ToString("0.00"); //High Cess on Serve TAX %
                    dGridDetailsService.Rows[i].Cells["HighCessOnServTaxValSR"].Value = T_HighCessST.ToString("0.00"); //High Cess on Serve TAX Val
                    Tot_Val[4] = Tot_Val[4] + T_HighCessST;


                    dGridDetailsService.Rows[i].Cells["PFPercSR"].Value = Convert.ToDecimal(dRow["PFPerc"]).ToString("0.00"); //PackForwd %
                    dGridDetailsService.Rows[i].Cells["PFAmtSR"].Value = T_PKG.ToString("0.00"); //PackForwd VAL
                    Tot_Val[5] = Tot_Val[5] + T_PKG;

                    dGridDetailsService.Rows[i].Cells["AnyOtherChrgSR"].Value = Convert.ToDecimal(dRow["AnyOtherChrg"]).ToString("0.00"); //Total Value
                    Tot_Val[6] = Tot_Val[6] + Convert.ToDecimal(dRow["AnyOtherChrg"]);

                    dGridDetailsService.Rows[i].Cells["TotValSR"].Value = Convert.ToDecimal(dRow["TotVal"]).ToString("0.00"); //Total Value
                    Tot_Val[7] = Tot_Val[7] + Convert.ToDecimal(dRow["TotVal"]);

                    dGridDetailsService.Rows[i].Cells["TDSSR"].Value = Convert.ToDecimal(dRow["TDS"]).ToString("0.00"); //TDS Value
                    Tot_Val[8] = Tot_Val[8] + Convert.ToDecimal(dRow["TDS"]);

                    dGridDetailsService.Rows[i].Cells["NoOfItemsSR"].Value = intQtySupplied.ToString("0.00");
                }
                i = i + 1;
            }
        }
        public void load_Subcontract()
        {
            decimal T_ST = 0; //ST
            decimal T_KVAT = 0; //KVAT
            decimal T_PKG = 0; //PKG
            decimal T_CessST = 0;
            decimal T_HighCessST = 0;
            decimal Bas_InvVAL = 0;
            decimal[] Tot_Val = new decimal[9];
            decimal intQtySupplied = 0;
            decimal altqtysupplied = 0;
            dGridDetails.Visible = false;
            dGridDetailsLab.Visible = false;
            dGridDetailsService.Visible = false;
            dGridDetailsSubCon.Visible = true;
            dGridDetailsPurch.Visible = false;
            dGridDetailsSubCon.Rows.Clear();
            if (cmbParty.SelectedIndex == -1)
                TaxDetailsTable.DefaultView.RowFilter = TaxDetailsTable.ToString();
            else
                TaxDetailsTable.DefaultView.RowFilter = "partyname='" + cmbParty.Text.Trim() + "'";
            if (TaxDetailsTable.DefaultView.Count > 0)
            {
                int i = 0;
                foreach (DataRowView dRow in TaxDetailsTable.DefaultView)
                {
                    if (Convert.ToBoolean(dRow["InvAsPerRej"]) == true) // This is to consider the Rejections
                    {
                        Bas_InvVAL = General.Retrieve_Decimal("SELECT Sum(((Altqty-(RejQty+RewQty))*rate)-((altqty-(RejQty+RewQty))*rate*(discount/100))) FROM DCSubConIncomingSub WHERE  dcid in (select dcid from DCSubConIncoming where suppid=" + dRow["SuppId"] + " and invno='" + dRow["Invno"].ToString().Replace("'", "''") + "')");
                        intQtySupplied = General.Retrieve_Decimal("SELECT Sum(((qty-(RejQty+RewQty)))) FROM DCSubConIncomingSub WHERE  dcid in (select dcid from DCSubConIncoming where suppid=" + dRow["SuppId"] + " and invno='" + dRow["Invno"].ToString().Replace("'", "''") + "')");
                        altqtysupplied = General.Retrieve_Decimal("SELECT Sum(((altqty-(RejQty+RewQty)))) FROM DCSubConIncomingSub WHERE  dcid in (select dcid from DCSubConIncoming where suppid=" + dRow["SuppId"] + " and invno='" + dRow["Invno"].ToString().Replace("'", "''") + "')");
                    }
                    else
                    {
                        Bas_InvVAL = General.Retrieve_Decimal("SELECT Sum((altqty*rate)-(altqty*rate*(discount/100))) FROM DCSubConIncomingSub WHERE  dcid in (select dcid from DCSubConIncoming where suppid=" + dRow["SuppId"] + " and invno='" + dRow["Invno"].ToString().Replace("'", "''") + "')");
                        intQtySupplied = General.Retrieve_Decimal("SELECT Sum(qty) FROM DCSubConIncomingSub WHERE  dcid in (select dcid from DCSubConIncoming where suppid=" + dRow["SuppId"] + " and invno='" + dRow["Invno"].ToString().Replace("'", "''") + "')");
                        altqtysupplied = General.Retrieve_Decimal("SELECT Sum(altqty) FROM DCSubConIncomingSub WHERE  dcid in (select dcid from DCSubConIncoming where suppid=" + dRow["SuppId"] + " and invno='" + dRow["Invno"].ToString().Replace("'", "''") + "')");
                    }

                    //PackForwarding Value
                    if (Convert.ToDecimal(dRow["PFAmt"]) > 0)
                    {
                        T_PKG = Convert.ToDecimal(dRow["PFAmt"]);
                    }
                    else
                    {
                        T_PKG = (Bas_InvVAL) * Convert.ToDecimal(dRow["PFPerc"]) / 100;
                    }

                    Bas_InvVAL = Bas_InvVAL + T_PKG;

                    //KVAT Value
                    T_KVAT = (Bas_InvVAL * (Convert.ToDecimal(dRow["VAT"]) / 100));

                    //Service TAX Value
                    T_ST = (Bas_InvVAL + T_KVAT) * (Convert.ToDecimal(dRow["ServTAX"]) / 100);

                    //cess on service tax
                    T_CessST = T_ST * (Convert.ToDecimal(dRow["cessonServTAX"]) / 100);

                    //Higher Ed. cess on service tax			
                    T_HighCessST = T_ST * (Convert.ToDecimal(dRow["HighCessOnServTax"]) / 100);

                    dGridDetailsSubCon.Rows.Add();
                    dGridDetailsSubCon.Rows[i].Cells["DcIdSC"].Value = i + 1;
                    dGridDetailsSubCon.Rows[i].Cells["InvDateSC"].Value = Convert.ToDateTime(dRow["InvDateT"]).ToShortDateString(); //Invoice Date
                    dGridDetailsSubCon.Rows[i].Cells["PartyNameSC"].Value = dRow["partyname"]; //Supplier Name
                    dGridDetailsSubCon.Rows[i].Cells["InvNoSC"].Value = Convert.ToDecimal(dRow["InvNo"]); //Invoice No
                    dGridDetailsSubCon.Rows[i].Cells["BasicSC"].Value = Bas_InvVAL.ToString("0.00"); //Basic Rate
                    Tot_Val[0] = Tot_Val[0] + Bas_InvVAL;

                    dGridDetailsSubCon.Rows[i].Cells["VATSC"].Value = Convert.ToDecimal(dRow["VAT"]).ToString("0.00"); //KVAT %
                    dGridDetailsSubCon.Rows[i].Cells["VATValSC"].Value = T_KVAT.ToString("0.00"); //KVAT Val
                    Tot_Val[1] = Tot_Val[1] + T_KVAT;

                    dGridDetailsSubCon.Rows[i].Cells["ServTaxSC"].Value = Convert.ToDecimal(dRow["ServTax"]).ToString("0.00"); //Serve TAX %
                    dGridDetailsSubCon.Rows[i].Cells["ServTaxValSC"].Value = T_ST.ToString("0.00"); //Serve TAX Val
                    Tot_Val[2] = Tot_Val[2] + T_ST;

                    dGridDetailsSubCon.Rows[i].Cells["CessOnServTaxSC"].Value = Convert.ToDecimal(dRow["CessOnServTax"]).ToString("0.00"); //Serve TAX %
                    dGridDetailsSubCon.Rows[i].Cells["CessOnServTaxValSC"].Value = T_CessST.ToString("0.00"); //Serve TAX Val
                    Tot_Val[3] = Tot_Val[3] + T_CessST;

                    //High Cess on Serv Tax
                    dGridDetailsSubCon.Rows[i].Cells["HighCessOnServTaxSC"].Value = Convert.ToDecimal(dRow["HighCessOnServTax"]).ToString("0.00"); //High Cess on Serve TAX %
                    dGridDetailsSubCon.Rows[i].Cells["HighCessOnServTaxValSC"].Value = T_HighCessST.ToString("0.00"); //High Cess on Serve TAX Val
                    Tot_Val[4] = Tot_Val[4] + T_HighCessST;


                    dGridDetailsSubCon.Rows[i].Cells["PFPercSC"].Value = Convert.ToDecimal(dRow["PFPerc"]).ToString("0.00"); //PackForwd %
                    dGridDetailsSubCon.Rows[i].Cells["PFAmtSC"].Value = T_PKG.ToString("0.00"); //KST VAL
                    Tot_Val[5] = Tot_Val[5] + T_PKG;

                    dGridDetailsSubCon.Rows[i].Cells["AnyOtherChrgSC"].Value = Convert.ToDecimal(dRow["AnyOtherChrg"]).ToString("0.00"); //Total Value
                    Tot_Val[6] = Tot_Val[6] + Convert.ToDecimal(dRow["AnyOtherChrg"]);

                    dGridDetailsSubCon.Rows[i].Cells["TotValSC"].Value = Convert.ToDecimal(dRow["TotVal"]).ToString("0.00"); //Total Value
                    Tot_Val[7] = Tot_Val[7] + Convert.ToDecimal(dRow["TotVal"]);

                    dGridDetailsSubCon.Rows[i].Cells["TDSSC"].Value = Convert.ToDecimal(dRow["TDS"]).ToString("0.00"); //TDS Value
                    Tot_Val[8] = Tot_Val[8] + Convert.ToDecimal(dRow["TDS"]);

                    dGridDetailsSubCon.Rows[i].Cells["GoodsQtySC"].Value = intQtySupplied.ToString("0.00");
                    dGridDetailsSubCon.Rows[i].Cells["NoOfItemsSC"].Value = altqtysupplied.ToString("0.00");

                    if (cmbParty.Text == "All")
                    {
                        dGridDetailsSubCon.Rows[i].Cells["VATRegNoSC"].Value = General.Retrieve_Name("select VATRegNo from Supplier where SuppName='" + Convert.ToDecimal(dRow["partyname"]).ToString().Replace("'", "''") + "'");
                    }
                    else
                    {
                        dGridDetailsSubCon.Rows[i].Cells["VATRegNoSC"].Value = General.Retrieve_Name("select VATRegNo from Supplier where SuppName='" + cmbParty.Text.Replace("'", "''") + "'");
                    }
                    i = i + 1;
                }
            }
        }

        public void load_labour()
        {
            decimal T_ST = 0; //ST
            decimal T_KVAT = 0; //KVAT
            decimal T_PKG = 0; //PKG
            decimal T_CessST = 0;
            decimal T_HighCessST = 0;
            decimal Bas_InvVAL = 0;
            decimal[] Tot_Val = new decimal[9]; //Totaling Heads
            decimal intQtySupplied = 0;
            decimal altqtysupplied = 0;
            dGridDetails.Visible = false;
            dGridDetailsLab.Visible = true;
            dGridDetailsService.Visible = false;
            dGridDetailsSubCon.Visible = false;
            dGridDetailsPurch.Visible = false;
            dGridDetailsLab.Rows.Clear();
            if (cmbParty.SelectedIndex == -1)
                TaxDetailsTable.DefaultView.RowFilter = TaxDetailsTable.ToString();
            else
                TaxDetailsTable.DefaultView.RowFilter = "partyname='" + cmbParty.Text.Trim() + "'";
            if (TaxDetailsTable.DefaultView.Count > 0)
            {
                int i = 0;
                foreach (DataRowView dRow in TaxDetailsTable.DefaultView)
                {
                    if (Convert.ToBoolean(dRow["InvAsPerRej"]) == true) // This is to consider the Rejections
                    {
                        Bas_InvVAL = General.Retrieve_Decimal("SELECT Sum(((AltQty-(RejQty+RewQty+RejQty1+RewQty1))*rate)-((AltQty-(RejQty+RewQty+RejQty1+RewQty1))*rate*(discount/100))) FROM DCOutgoingSubInv WHERE  dcid in (select dcid from dcoutgoinginv where invno='" + dRow["InvNo"].ToString().Replace("'", "''") + "')");
                        intQtySupplied = General.Retrieve_Decimal("SELECT Sum(((qty-(RejQty+RewQty+RejQty1+RewQty1)))) FROM DCOutgoingSubInv WHERE  dcid in (select dcid from dcoutgoinginv where invno='" + dRow["InvNo"].ToString().Replace("'", "''") + "')");
                        altqtysupplied = General.Retrieve_Decimal("SELECT Sum(((altqty-(RejQty+RewQty+RejQty1+RewQty1)))) FROM DCOutgoingSubInv WHERE  dcid in (select dcid from dcoutgoinginv where invno='" + dRow["InvNo"].ToString().Replace("'", "''") + "')");
                    }
                    else
                    {
                        Bas_InvVAL = General.Retrieve_Decimal("SELECT Sum((AltQty*rate)-(AltQty*rate*(discount/100))) FROM DCOutgoingSubInv WHERE  dcid in (select dcid from dcoutgoinginv where invno='" + dRow["InvNo"].ToString().Replace("'", "''") + "')");
                        intQtySupplied = General.Retrieve_Decimal("SELECT Sum(qty) FROM DCOutgoingSubInv WHERE  dcid in (select dcid from dcoutgoinginv where invno='" + dRow["InvNo"].ToString().Replace("'", "''") + "')");
                        altqtysupplied = General.Retrieve_Decimal("SELECT Sum(altqty) FROM DCOutgoingSubInv WHERE  dcid in (select dcid from dcoutgoinginv where invno='" + dRow["InvNo"].ToString().Replace("'", "''") + "')");
                    }
                    // Calculate Discount
                    if (Convert.ToDecimal(dRow["DiscPerc"]) > 0)
                    {
                        Bas_InvVAL = Bas_InvVAL - (Bas_InvVAL * Convert.ToDecimal(dRow["DiscPerc"]) / 100);
                    }
                    else
                    {
                        Bas_InvVAL = Bas_InvVAL - Convert.ToDecimal(dRow["DiscAmt"]);
                    }
                    //PackForwarding Value
                    if (Convert.ToDecimal(dRow["PFAmt"]) > 0)
                    {
                        T_PKG = Convert.ToDecimal(dRow["PFAmt"]);
                    }
                    else
                    {
                        T_PKG = (Bas_InvVAL) * Convert.ToDecimal(dRow["PFPerc"]) / 100;
                    }

                    Bas_InvVAL = Bas_InvVAL + T_PKG;

                    //KVAT Value
                    T_KVAT = (Bas_InvVAL * (Convert.ToDecimal(dRow["VAT"]) / 100));

                    //Service TAX Value
                    T_ST = (Bas_InvVAL + T_KVAT) * (Convert.ToDecimal(dRow["ServTAX"]) / 100);

                    //cess on service tax
                    T_CessST = T_ST * (Convert.ToDecimal(dRow["cessonServTAX"]) / 100);

                    //Higher Ed. cess on service tax
                    T_HighCessST = T_ST * (Convert.ToDecimal(dRow["HighCessOnServTax"]) / 100);


                    dGridDetailsLab.Rows.Add();
                    dGridDetailsLab.Rows[i].Cells["DcId"].Value = i + 1;
                    dGridDetailsLab.Rows[i].Cells["InvDateL"].Value = Convert.ToDateTime(dRow["InvDate"]).ToShortDateString(); //Invoice Date
                    dGridDetailsLab.Rows[i].Cells["PartyNameL"].Value = dRow["PartyName"]; //Customer Name
                    dGridDetailsLab.Rows[i].Cells["InvNoL"].Value = Convert.ToDecimal(dRow["InvNo"]); //Invoice No

                    dGridDetailsLab.Rows[i].Cells["BasicL"].Value = (Bas_InvVAL - T_PKG).ToString("0.00"); //Basic Rate
                    Tot_Val[0] = Tot_Val[0] + Bas_InvVAL;

                    dGridDetailsLab.Rows[i].Cells["VATL"].Value = Convert.ToDecimal(dRow["VAT"]).ToString("0.00"); //VAT %
                    dGridDetailsLab.Rows[i].Cells["VATValL"].Value = T_KVAT.ToString("0.00"); //VAT Val
                    Tot_Val[1] = Tot_Val[1] + T_KVAT;

                    dGridDetailsLab.Rows[i].Cells["ServTax"].Value = Convert.ToDecimal(dRow["ServTax"]).ToString("0.00"); //Serve TAX %
                    dGridDetailsLab.Rows[i].Cells["ServTaxValL"].Value = T_ST.ToString("0.00"); //Serve TAX Val
                    Tot_Val[2] = Tot_Val[2] + T_ST;

                    dGridDetailsLab.Rows[i].Cells["CessOnServTax"].Value = Convert.ToDecimal(dRow["CessOnServTax"]).ToString("0.00"); //Serve TAX %
                    dGridDetailsLab.Rows[i].Cells["CessOnServTaxValL"].Value = T_CessST.ToString("0.00"); //Serve TAX Val
                    Tot_Val[3] = Tot_Val[3] + T_CessST;

                    //High Cess on Serv Tax
                    dGridDetailsLab.Rows[i].Cells["HighCessOnServTaxL"].Value = Convert.ToDecimal(dRow["HighCessOnServTax"]).ToString("0.00"); //High Cess on Serve TAX %
                    dGridDetailsLab.Rows[i].Cells["HighCessOnServTaxValL"].Value = T_HighCessST.ToString("0.00"); //High Cess on Serve TAX Val
                    Tot_Val[4] = Tot_Val[4] + T_HighCessST;


                    dGridDetailsLab.Rows[i].Cells["PFPercL"].Value = Convert.ToDecimal(dRow["PFPerc"]).ToString("0.00"); //PackForwd %
                    dGridDetailsLab.Rows[i].Cells["PFAmtL"].Value = T_PKG.ToString("0.00"); //PackForwd VAL
                    Tot_Val[5] = Tot_Val[5] + T_PKG;

                    dGridDetailsLab.Rows[i].Cells["AnyOtherChrgL"].Value = Convert.ToDecimal(dRow["AnyOtherChrg"]).ToString("0.00"); //Total Value
                    Tot_Val[6] = Tot_Val[6] + Convert.ToDecimal(dRow["AnyOtherChrg"]);

                    dGridDetailsLab.Rows[i].Cells["TotValL"].Value = Convert.ToDecimal(dRow["TotVal"]).ToString("0.00"); //Total Value
                    Tot_Val[7] = Tot_Val[7] + Convert.ToDecimal(dRow["TotVal"]);

                    dGridDetailsLab.Rows[i].Cells["TDSL"].Value = Convert.ToDecimal(dRow["TDS"]).ToString("0.00"); //TDS Value
                    Tot_Val[8] = Tot_Val[8] + Convert.ToDecimal(dRow["TDS"]);

                    dGridDetailsLab.Rows[i].Cells["GoodsQtyL"].Value = intQtySupplied.ToString("0.00");
                    dGridDetailsLab.Rows[i].Cells["NoOfItemsL"].Value = altqtysupplied.ToString("0.00");
                    if (cmbParty.Text == "All")
                    {
                        dGridDetailsLab.Rows[i].Cells["VATRegNoL"].Value = General.Retrieve_Name("select VATRegNo from customer where custname='" + dRow["partyname"].ToString().Replace("'", "''") + "'");
                    }
                    else
                    {
                        dGridDetailsLab.Rows[i].Cells["VATRegNoL"].Value = General.Retrieve_Name("select VATRegNo from customer where custname='" + cmbParty.Text.Replace("'", "''") + "'");
                    }
                    i = i + 1;
                }
            }
        }
        public void load_Sales()
        {
            decimal TotBasic = 0;
            decimal Basic = 0;
            decimal dbl_Bas_total = 0;
            decimal T_E = 0; //Excise
            decimal T_E_ED = 0; //Ed on Excise
            decimal T_E_HED = 0; //Higher Ed on Excise
            decimal T_VAT = 0; //VAT
            decimal T_CST = 0; //CST
            decimal T_PKG = 0; //PKG
            decimal TotalSGST = 0;
            decimal TotalCGST = 0;
            decimal TotalIGST = 0;
            decimal SGST = 0; //SGST
            decimal SGSTValue = 0; //SGSTValue
            decimal CGST = 0; //CGST
            decimal CGSTValue = 0; //CGSTValue
            decimal IGST = 0; //IGST
            decimal IGSTValue = 0; //IGSTValue
            decimal[] Tot_Val = new decimal[13];
            decimal tmptot = 0;
            decimal intQtySupplied = 0;
            dGridDetails.Visible = true;
            dGridDetailsLab.Visible = false;
            dGridDetailsService.Visible = false;
            dGridDetailsSubCon.Visible = false;
            dGridDetailsPurch.Visible = false;
            dGridDetails.Rows.Clear();
            if(cmbParty.SelectedIndex == -1)
                TaxDetailsTable.DefaultView.RowFilter = TaxDetailsTable.ToString();
            else
                TaxDetailsTable.DefaultView.RowFilter = "partyname='" + cmbParty.Text.Trim() + "'";
            if (TaxDetailsTable.DefaultView.Count > 0)
            {
                int i = 0;
                foreach (DataRowView dRow in TaxDetailsTable.DefaultView)
                {
                    if (Convert.ToBoolean(dRow["InvAsPerRej"]) == true) // This is to consider the Rejections
                    {
                        dbl_Bas_total = General.Retrieve_Decimal("SELECT Sum(((qty-(RejQty+RewQty))*rate)-((qty-(RejQty+RewQty))*rate*(discount/100))) FROM dcinvsub WHERE dcinvsub.DcInvId in (select dcinv.dcinvid from dcinv where invno='" + dRow["InvNo"].ToString().Replace("'", "''") + "')");
                        intQtySupplied = General.Retrieve_Decimal("SELECT Sum(((qty-(RejQty+RewQty)))) FROM dcinvsub WHERE dcinvsub.DcInvId in (select dcinv.dcinvid from dcinv where invno='" + dRow["InvNo"].ToString().Replace("'", "''") + "')");
                    }
                    else
                    {
                        dbl_Bas_total = General.Retrieve_Decimal("SELECT Sum((qty*rate)-(qty*rate*(discount/100))) FROM dcinvsub WHERE dcinvsub.DcInvId in (select dcinv.dcinvid from dcinv where invno='" + dRow["InvNo"].ToString().Replace("'", "''") + "' )");
                        intQtySupplied = General.Retrieve_Decimal("SELECT Sum(qty) FROM dcinvsub WHERE dcinvsub.DcInvId in (select dcinv.dcinvid from dcinv where invno='" + dRow["InvNo"].ToString().Replace("'", "''") + "')");
                    }

                    if (Convert.ToDecimal(dRow["DiscountPer"]) > 0)
                    {
                        dbl_Bas_total = dbl_Bas_total - (dbl_Bas_total * Convert.ToDecimal(dRow["DiscountPer"]) / 100);
                    }
                    else
                    {
                        dbl_Bas_total = dbl_Bas_total - Convert.ToDecimal(dRow["DiscountRs"]);
                    }

                    if (Convert.ToDecimal(dRow["PackForwdRS"]) > 0)
                    {
                        T_PKG = Convert.ToDecimal(dRow["PackForwdRS"]);
                    }
                    else
                    {
                        T_PKG = (dbl_Bas_total) * Convert.ToDecimal(dRow["PackForwdPer"]) / 100;
                    }
                    tmptot = dbl_Bas_total + T_PKG;
                    //Excise Value
                    T_E = ((tmptot * (Convert.ToDecimal(dRow["Excise"]) / 100)));

                    //CESS Excise Value
                    T_E_ED = (T_E * (Convert.ToDecimal(dRow["cessOnED"]) / 100));

                    //Higher Ed.CESS Excise Value
                    T_E_HED = (T_E * (Convert.ToDecimal(dRow["highcessOnED"]) / 100));

                    //VAT Value
                    T_VAT = (tmptot + T_E + T_E_ED + T_E_HED + Convert.ToDecimal(dRow["TransCharge"])) * (Convert.ToDecimal(dRow["VAT"]) / 100);

                    //CST Value
                    T_CST = (tmptot + T_E + T_E_ED + T_E_HED) * (Convert.ToDecimal(dRow["CST"]) / 100);


                    //TaxDetailsTable.Rows.Clear();
                    //DataRow dr = TaxDetailsTable.NewRow();
                    //dr["InvNo"] = 0;
                    //TaxDetailsTable.Rows.InsertAt(dr, 0);
                    //dGridDetails.DataSource = TaxDetailsTable;

                    dGridDetails.Rows.Add();
                    dGridDetails.Rows[i].Cells["DcInvId"].Value = i + 1;
                    dGridDetails.Rows[i].Cells["InvDate"].Value = Convert.ToDateTime(dRow["InvDate"]).ToShortDateString(); //Invoice Date
                    dGridDetails.Rows[i].Cells["partyname"].Value = dRow["partyname"]; //Customer Name
                    dGridDetails.Rows[i].Cells["InvNo"].Value = dRow["InvNo"].ToString(); //Invoice No
                    dGridDetails.Rows[i].Cells["Basic"].Value = dbl_Bas_total.ToString("0.00"); //Basic Rate
                    Tot_Val[0] = Tot_Val[0] + dbl_Bas_total;

                    //double BasicGST1 = General.Retrieve_Double("SELECT sum(Rate*Qty) FROM dcinvsub WHERE dcinvsub.DcInvId in (select dcinv.dcinvid from dcinv where invno='" + dRow["InvNo"].ToString().Replace("'", "''") + "' NAInvoice = False ) and SGST=2.5");
                    //if (BasicGST1 > 0)
                    //{
                    //    dGridDetails.Rows[i].Cells["Basic"].Value = BasicGST1.ToString();
                    //    dGridDetails.Rows[i].Cells["SGST"].Value = "2.5 %";
                    //    dGridDetails.Rows[i].Cells["SGSTValue"].Value = ((BasicGST1) * (2.5 / 100)).ToString("0.00");
                    //    dGridDetails.Rows[i].Cells["CGST"].Value = "2.5%";
                    //    dGridDetails.Rows[i].Cells["CGSTValue"].Value = ((BasicGST1) * (2.5 / 100)).ToString("0.00");
                    //}

                    //double BasicGST2 = General.Retrieve_Double("SELECT sum(Rate*Qty) FROM dcinvsub WHERE dcinvsub.DcInvId in (select dcinv.dcinvid from dcinv where invno='" + dRow["InvNo"].ToString().Replace("'", "''") + "' NAInvoice = False) and SGST=2.5");
                    //if (BasicGST2 > 0)
                    //{
                    //    dGridDetails.Rows[i].Cells["Basic"].Value = BasicGST2.ToString();
                    //    dGridDetails.Rows[i].Cells["SGST"].Value = "2.5%";
                    //    dGridDetails.Rows[i].Cells["SGSTValue"].Value = ((BasicGST2) * (2.5 / 100)).ToString("0.00");
                    //    dGridDetails.Rows[i].Cells["CGST"].Value = "2.5%";
                    //    dGridDetails.Rows[i].Cells["CGSTValue"].Value = ((BasicGST2) * (2.5 / 100)).ToString("0.00");
                    //}



                    //double BasicIGST1 = General.Retrieve_Double("SELECT sum(Rate*Qty) FROM dcinvsub WHERE dcinvsub.DcInvId in (select dcinv.dcinvid from dcinv where invno='" + dRow["InvNo"].ToString().Replace("'", "''") + "' and NAInvoice = False ) and IGST=5.0");
                    //if (BasicIGST1 > 0)
                    //{
                    //    dGridDetails.Rows[i].Cells["Basic"].Value = BasicIGST1.ToString();
                    //    dGridDetails.Rows[i].Cells["IGST"].Value = "5.0%";
                    //    dGridDetails.Rows[i].Cells["IGSTValue"].Value = ((BasicIGST1) * (5.0) / 100).ToString("0.00");
                    //}

                    //double BasicIGST2 = General.Retrieve_Double("SELECT sum(Rate*Qty) FROM dcinvsub WHERE dcinvsub.DcInvId in (select dcinv.dcinvid from dcinv where invno='" + dRow["InvNo"].ToString().Replace("'", "''") + "' NAInvoice = False ) and IGST=5.0");
                    //if (BasicIGST2 > 0)
                    //{
                    //    dGridDetails.Rows[i].Cells["Basic"].Value = BasicIGST2.ToString();
                    //    dGridDetails.Rows[i].Cells["IGST"].Value = "5.0%";
                    //    dGridDetails.Rows[i].Cells["IGSTValue"].Value = ((BasicIGST2) * (5.0) / 100).ToString("0.00");
                    //}




                    //double BasicGST1 = General.Retrieve_Double("SELECT sum(Rate*Qty) FROM dcinvsub WHERE dcinvsub.DcInvId in (select dcinv.dcinvid from dcinv where invno='" + dRow["InvNo"].ToString().Replace("'", "''") + "'  SGST=9.0");
                    //if (BasicGST1 > 0)
                    //{
                    //    dGridDetails.Rows[i].Cells["Basic"].Value = BasicGST1.ToString();
                    //    dGridDetails.Rows[i].Cells["SGST"].Value = "9 %";
                    //    dGridDetails.Rows[i].Cells["SGSTValue"].Value = ((BasicGST1) * (9 / 100)).ToString("0.00");
                    //    dGridDetails.Rows[i].Cells["CGST"].Value = "9 %";
                    //    dGridDetails.Rows[i].Cells["CGSTValue"].Value = ((BasicGST1) * (9 / 100)).ToString("0.00");
                    //}

                    //double BasicGST2 = General.Retrieve_Double("SELECT sum(Rate*Qty) FROM dcinvsub WHERE dcinvsub.DcInvId in (select dcinv.dcinvid from dcinv where invno='" + dRow["InvNo"].ToString().Replace("'", "''") + "' SGST=9.0");
                    //if (BasicGST2 > 0)
                    //{
                    //    dGridDetails.Rows[i].Cells["Basic"].Value = BasicGST2.ToString();
                    //    dGridDetails.Rows[i].Cells["SGST"].Value = "9 %";
                    //    dGridDetails.Rows[i].Cells["SGSTValue"].Value = ((BasicGST2) * (9 / 100)).ToString("0.00");
                    //    dGridDetails.Rows[i].Cells["CGST"].Value = "9%";
                    //    dGridDetails.Rows[i].Cells["CGSTValue"].Value = ((BasicGST2) * (9 / 100)).ToString("0.00");
                    //}



                    //double BasicIGST1 = General.Retrieve_Double("SELECT sum(Rate*Qty) FROM dcinvsub WHERE dcinvsub.DcInvId in (select dcinv.dcinvid from dcinv where invno='" + dRow["InvNo"].ToString().Replace("'", "''") + "'  IGST=9.0");
                    //if (BasicIGST1 > 0)
                    //{
                    //    dGridDetails.Rows[i].Cells["Basic"].Value = BasicIGST1.ToString();
                    //    dGridDetails.Rows[i].Cells["IGST"].Value = "9%";
                    //    dGridDetails.Rows[i].Cells["IGSTValue"].Value = ((BasicIGST1) * (9.0) / 100).ToString("0.00");
                    //}

                    //double BasicIGST2 = General.Retrieve_Double("SELECT sum(Rate*Qty) FROM dcinvsub WHERE dcinvsub.DcInvId in (select dcinv.dcinvid from dcinv where invno='" + dRow["InvNo"].ToString().Replace("'", "''") + "' NAInvoice = False ) and IGST=9.0");
                    //if (BasicIGST2 > 0)
                    //{
                    //    dGridDetails.Rows[i].Cells["Basic"].Value = BasicIGST2.ToString();
                    //    dGridDetails.Rows[i].Cells["IGST"].Value = "9%";
                    //    dGridDetails.Rows[i].Cells["IGSTValue"].Value = ((BasicIGST2) * (9.0) / 100).ToString("0.00");
                    //}



                    dGridDetails.Rows[i].Cells["Excise"].Value = Convert.ToDecimal(dRow["Excise"]).ToString("0.00"); //Ex %
                    dGridDetails.Rows[i].Cells["ExciseVal"].Value = T_E.ToString("0.00"); //Ex Val
                    Tot_Val[1] = Tot_Val[1] + T_E;

                    dGridDetails.Rows[i].Cells["CessonED"].Value = Convert.ToDecimal(dRow["CessonED"]).ToString("0.00"); //EX ED %
                    dGridDetails.Rows[i].Cells["CessOnEDVal"].Value = T_E_ED.ToString("0.00"); //Ex_ED Val
                    Tot_Val[2] = Tot_Val[2] + T_E_ED;

                    dGridDetails.Rows[i].Cells["HighCessOnED"].Value = Convert.ToDecimal(dRow["HighCessonED"]).ToString("0.00"); //EX ED %
                    dGridDetails.Rows[i].Cells["HighCessOnEDVal"].Value = T_E_HED.ToString("0.00"); //Ex_ED Val
                    Tot_Val[3] = Tot_Val[3] + T_E_HED;

                    dGridDetails.Rows[i].Cells["VAT"].Value = Convert.ToDecimal(dRow["VAT"]).ToString("0.00"); //VAT %
                    dGridDetails.Rows[i].Cells["VATVal"].Value = T_VAT.ToString("0.00"); //VAT Val
                    Tot_Val[6] = Tot_Val[6] + T_VAT;

                    dGridDetails.Rows[i].Cells["CST"].Value = Convert.ToDecimal(dRow["CST"]).ToString("0.00"); //CST %
                    dGridDetails.Rows[i].Cells["CSTVal"].Value = T_CST.ToString("0.00"); //CST Val
                    Tot_Val[7] = Tot_Val[7] + T_CST;

                    dGridDetails.Rows[i].Cells["TransCharge"].Value = Convert.ToDecimal(dRow["TransCharge"]).ToString("0.00"); //S/C Val
                    Tot_Val[9] = Tot_Val[9] + Convert.ToDecimal(dRow["TransCharge"]);

                    dGridDetails.Rows[i].Cells["PackForwdPer"].Value = Convert.ToDecimal(dRow["PackForwdPer"]).ToString("0.00"); //PKG %
                    dGridDetails.Rows[i].Cells["PackForwdRs"].Value = T_PKG.ToString("0.00"); //PKG Val
                    Tot_Val[8] = Tot_Val[8] + T_PKG;

                    dGridDetails.Rows[i].Cells["AnyOtherChrg"].Value = Convert.ToDecimal(dRow["AnyOtherChrg"]).ToString("0.00"); //Total Value
                    Tot_Val[10] = Tot_Val[10] + Convert.ToDecimal(dRow["AnyOtherChrg"]);

                    dGridDetails.Rows[i].Cells["TotVal"].Value = Convert.ToDecimal(dRow["TotVal"]).ToString("0.00"); //Total Value
                    Tot_Val[11] = Tot_Val[11] + Convert.ToDecimal(dRow["TotVal"]);

                    dGridDetails.Rows[i].Cells["NoOfItems"].Value = intQtySupplied.ToString("0.00"); //Total Qty Supplier
                    if (cmbParty.Text == "All" || cmbParty.SelectedIndex==-1)
                    {
                        dGridDetails.Rows[i].Cells["VATRegNo"].Value = General.Retrieve_Name("select VATRegNo from customer where custname='" + dRow["partyname"].ToString().Replace("'", "' '") + "'");
                        dGridDetails.Rows[i].Cells["CustAddress"].Value = General.Retrieve_Name("select CustAddr from customer where custname='" + dRow["partyname"].ToString().Replace("'", "' '") + "'");
                    }
                    else
                    {
                        dGridDetails.Rows[i].Cells["VATRegNo"].Value = General.Retrieve_Name("select VATRegNo from customer where custname='" + cmbParty.Text.Replace("'", "''") + "'");
                        dGridDetails.Rows[i].Cells["CustAddress"].Value = General.Retrieve_Name("select CustAddr from customer where custname='" + cmbParty.Text.Replace("'", "''") + "'");
                    }
                    i = i + 1;
                }

            
              
                decimal TotExciseVal = 0;
                decimal TotCessOnEDVal = 0;
                decimal TotHighCessOnEDVal = 0;
                decimal TotVATVal = 0;
                decimal TotCSTVal = 0;
                decimal TotTransCharge = 0;
                decimal TotPackForwdRs = 0;
                decimal TotAnyOtherChrg = 0;
                decimal TTotVal = 0;
                decimal TotNoOfItems = 0;
                for (int j = 0; j < dGridDetails.Rows.Count; j++)
                {

                     Basic = Convert.ToDecimal(dGridDetails.Rows[j].Cells["Basic"].Value);
                    TotBasic = TotBasic + Basic;
                    //dGridDetails.Rows[row].Cells["Basic"].Value = TotBasic.ToString("0.00");

                    decimal ExciseVal = Convert.ToDecimal(dGridDetails.Rows[j].Cells["ExciseVal"].Value);
                    TotExciseVal = TotExciseVal + ExciseVal;

                    decimal CessOnEDVal = Convert.ToDecimal(dGridDetails.Rows[j].Cells["CessOnEDVal"].Value);
                    TotCessOnEDVal = TotCessOnEDVal + CessOnEDVal;

                    decimal HighCessOnEDVal = Convert.ToDecimal(dGridDetails.Rows[j].Cells["HighCessOnEDVal"].Value);
                    TotHighCessOnEDVal = TotHighCessOnEDVal + HighCessOnEDVal;

                    decimal VATVal = Convert.ToDecimal(dGridDetails.Rows[j].Cells["VATVal"].Value);
                    TotVATVal = TotVATVal + VATVal;

                    decimal CSTVal = Convert.ToDecimal(dGridDetails.Rows[j].Cells["CSTVal"].Value);
                    TotCSTVal = TotCSTVal + CSTVal;

                    decimal TransCharge = Convert.ToDecimal(dGridDetails.Rows[j].Cells["TransCharge"].Value);
                    TotTransCharge = TotTransCharge + TransCharge;

                    decimal PackForwdRs = Convert.ToDecimal(dGridDetails.Rows[j].Cells["PackForwdRs"].Value);
                    TotPackForwdRs = TotPackForwdRs + PackForwdRs;

                    decimal AnyOtherChrg = Convert.ToDecimal(dGridDetails.Rows[j].Cells["AnyOtherChrg"].Value);
                    TotAnyOtherChrg = TotAnyOtherChrg + AnyOtherChrg;

                    decimal TotVal = Convert.ToDecimal(dGridDetails.Rows[j].Cells["TotVal"].Value);
                    TTotVal = TTotVal + TotVal;

                    decimal NoOfItems = Convert.ToDecimal(dGridDetails.Rows[j].Cells["NoOfItems"].Value);
                    TotNoOfItems = TotNoOfItems + NoOfItems;

                }
                dGridDetails.Rows.Add();
                dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["partyname"].Value = "Total";
                dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["Basic"].Value = TotBasic.ToString("0.00");
                dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["ExciseVal"].Value = TotExciseVal.ToString("0.00");
                dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["CessOnEDVal"].Value = TotCessOnEDVal.ToString("0.00");
                dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["HighCessOnEDVal"].Value = TotHighCessOnEDVal.ToString("0.00");
                dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["VATVal"].Value = TotVATVal.ToString("0.00");
                dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["CSTVal"].Value = TotCSTVal.ToString("0.00");
                dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["TransCharge"].Value = TotTransCharge.ToString("0.00");
                dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["PackForwdRs"].Value = TotPackForwdRs.ToString("0.00");
                dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["AnyOtherChrg"].Value = TotAnyOtherChrg.ToString("0.00");
                dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["TotVal"].Value = TTotVal.ToString("0.00");
                dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["NoOfItems"].Value = TotNoOfItems.ToString("0.00");
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
           
        
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dGridDetails.Rows.Count > 0)
            {
                int Index = dGridDetails.Columns.Count - 1;
                char letter = (char)('A' + (char)(Index % 26));
                string row = "A4";
                string column = "" + letter + "4";
                DateTime dateTime;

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
                   
                    ((Excel.Range)worksheet.Cells[3, 1]).Value2 = "From : " + dtpFrom.Value.ToShortDateString() + " To : " + dtpTo.Value.ToShortDateString();
                    worksheet.Range[(Excel.Range)worksheet.Cells[3, 1], (Excel.Range)worksheet.Cells[3, Index + 1]].Font.Bold = true;
                    worksheet.Range[(Excel.Range)worksheet.Cells[3, 1], (Excel.Range)worksheet.Cells[3, Index + 1]].Merge();
                    worksheet.Range[(Excel.Range)worksheet.Cells[3, 1], (Excel.Range)worksheet.Cells[3, Index + 1]].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                    range.Merge();
                    range.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    range.Font.Bold = true;//Sets the Bold
                    //worksheet.Range["A1", column].Merge();
                    // storing header part in Excel
                    for (int i = 1; i < dGridDetails.Columns.Count + 1; i++)
                    {
                        worksheet.Cells[4, i] = dGridDetails.Columns[i - 1].HeaderText;
                    }

                    worksheet.PageSetup.CenterHeader = "Center Page Header";
                    range = worksheet.get_Range(row, column);
                    range.Interior.ColorIndex = 15;//This sets it to gray
                    range.Font.Bold = true;//Sets the Bold
                    range.NumberFormat = "@";//Sets it to numeric

                    // storing Each row and column value to excel sheet
                    for (int i = 0; i < dGridDetails.Rows.Count; i++)
                    {
                        for (int j = 0; j < dGridDetails.Columns.Count; j++)
                        {
                            if (i <= dGridDetails.Rows.Count - 1 && dGridDetails.Rows[i].Cells[j].Value!=null && DateTime.TryParseExact(dGridDetails.Rows[i].Cells[j].Value.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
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

        //private void btnSales_CheckedChanged(object sender, EventArgs e)
        //{

        //}

        //private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        //{

        //}

        
       

















    }
}
