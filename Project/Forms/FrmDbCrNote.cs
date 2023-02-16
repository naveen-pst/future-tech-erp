using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;

using System.Text;
using System.Windows.Forms;

using eTrans.ClassImpl;
using eTrans.ClassDomain;
using eTrans.Modules;

namespace eTrans.Forms
{
    public partial class FrmDbCrNote : Form
    {
        DataTable DbCrGridDetails = new DataTable();
        bool flag;
        int l_PartyId;
        string l_PartyName;
        public FrmDbCrNote()
        {
            InitializeComponent();
        }

        private void FrmDbCrNote_Load(object sender, EventArgs e)
        {
            if (rdbCrDb.Checked == false || rdbRej.Checked == false)
            {
                groupBox1.Enabled = false;
            }
            LoadDefaults();
        }

        public void LoadDefaults()
        {
            clsDbCrnote objDbCrnote = new clsDbCrnote();
            groupBox1.Text = "Credit Note";
            rdbCrDb.Text = "Credit Note";
            groupBox4.Text = "Credit Note/Rejection";
            switch (Variabl.gdcRinvRpo)
            {
                case "PURCH":
                     lblFromToWhom.Text = "Vendor";
                     objDbCrnote.Load_Vend(cmbVend, "Select VendId from Purchase where InvNo <> '' ");
                break;
                case "SC":
                     lblFromToWhom.Text = "Supplier";
                     if (rdbCrDb.Checked==true)
                        objDbCrnote.Load_Supp(cmbVend, "Select SuppId from DcSubConIncoming Where InvNo<>''");
                     else
                        objDbCrnote.Load_Supp(cmbVend, "Select SuppId from DcSubConIncoming Where DCNo<>''");
                break;
                case "MFG":
                lblFromToWhom.Text = "Customer";
                  break;
                case "LAB":
                  lblFromToWhom.Text = "Customer";
                  if (rdbCrDb.Checked == true)
                      objDbCrnote.Load_Cust(cmbVend, "Select CustId from DcOutgoingInv Where InvNo<>''");
                  else
                      objDbCrnote.Load_Cust(cmbVend, "Select CustId from DcOutgoingInv Where DCNo<>''");
                  break;
            }
        }

        public void ViewFunction()
        {
            clsDbCrnote objDbCrnote = new clsDbCrnote();
            clsVDbCrnote objVDbCrnote = new clsVDbCrnote();
            switch (Variabl.gdcRinvRpo)
            {
                case "PURCH":
                    break;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            funSave();
        }


        private bool isvalid()
        {
            if (!Convert.IsDBNull(dGridDetails.Rows[0].Cells["TotalAmount"].Value))
            {
                if (rdbCrDb.Checked == true)
                {
                    if (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TotalAmount"].Value) > Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Balance"].Value))
                    {
                        MessageBox.Show(Form.ActiveForm, "Total debit/Credit amount should not be greater than Invoice Balance  = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Balance"].Value + "see row: " + Convert.ToInt32(dGridDetails.CurrentRow.Index + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TotalAmount"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Balance"].Value;

                    }
                    if (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TotVal"].Value) < Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Balance"].Value))
                    {
                        MessageBox.Show(Form.ActiveForm, "Total Inv value must b less than INVOICE BALANCE " , "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    }
                }
                if (rdbRej.Checked == true)
                {
                    if (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) > Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InvQty"].Value))
                    {

                        MessageBox.Show(Form.ActiveForm, "Total RejQty value must b less than INVOICE Qty ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InvQty"].Value;
                        return false;
                    }
                }
            }
            return true;
        }

        private void funSave()
        {
            try
            {
                DataTable table = new DataTable();
                clsDbCrnote objDbCrnote = new clsDbCrnote();
                clsVDbCrnote objVDbCrnote = new clsVDbCrnote();
                switch (Variabl.gdcRinvRpo)
                {
                    case "PURCH":
                        if (isvalid())
                        {
                            if (rdbCrDb.Checked == true)
                            {
                                Variabl.gVendorCode = General.Retrieve_Id("Select VendId from Vendor where VendName = '" + cmbVend.Text + "' ");
                                int a = dGridDetails.RowCount;
                                if (a > 0)
                                {
                                    DialogResult res;
                                    if (btnSave.Text == "&Save")
                                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                    else
                                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                    if (res == DialogResult.Yes)
                                    {
                                        for (int i = 0; i < a; i++)
                                        {
                                            objVDbCrnote.CreditAmt = Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotalAmount"].Value);
                                            objVDbCrnote.Credit = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                                            objVDbCrnote.TDS = Convert.ToDecimal(dGridDetails.Rows[i].Cells["TDS"].Value);
                                            objVDbCrnote.Balance = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Balance"].Value) - Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotalAmount"].Value);
                                            string tQuery = "";
                                            tQuery = "UPDATE [Purchase] set [credit]=" + objVDbCrnote.Credit + ",[TDS]=" + objVDbCrnote.TDS + ",[Balance]=" + objVDbCrnote.Balance + ",[CreditAmt]=" + objVDbCrnote.CreditAmt + " WHERE [InvId] = " + dGridDetails.Rows[i].Cells["InvId"].Value + "";  //where InvId=" + Variabl.InvId + "
                                            General.Execute_Query(tQuery);
                                            string tQuery1 = "";
                                            objDbCrnote.Rem = Convert.ToString(dGridDetails.Rows[i].Cells["RejRowRem"].Value);
                                            tQuery1 = "UPDATE [PurchaseSub] set RejRowRem = '" + objDbCrnote.Rem + "' where [InvId] = " + dGridDetails.Rows[i].Cells["InvId"].Value + " ";
                                            General.Execute_Query(tQuery1);
                                        }
                                        MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                        clearfields();
                                    }
                                    else
                                    {
                                        MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                            if (rdbRej.Checked == true)
                            {
                                Variabl.gVendorCode = General.Retrieve_Id("Select VendId from Vendor where VendName = '" + cmbVend.Text + "' ");
                                int a = dGridDetails.RowCount;
                                if (a > 0)
                                {
                                    DialogResult res;
                                    if (btnSave.Text == "&Save")
                                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                    else
                                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                    if (res == DialogResult.Yes)
                                    {
                                        for (int i = 0; i < a; i++)
                                        {
                                            objVDbCrnote.CreditAmt = Convert.ToDecimal(txtAmount.Text);
                                            objDbCrnote.VendId = General.Retrieve_Id("Select VendId from Vendor where VendName = '" + cmbVend.Text + "' ");
                                            objDbCrnote.InvId = General.Retrieve_Id("select InvId from Purchase where VendId = " + objDbCrnote.VendId + " and InvNo = '"+ cmbInv.Text +"' ");
                                            string tQuery1 = "";
                                            string tQuery2 = "";
                                             string tQuery3 = "";
                                            objDbCrnote.PONo = Convert.ToString(General.Retrieve_Id("select PONo from Purchase where InvId = "+ objDbCrnote.InvId + " "));
                                            objDbCrnote.POId = General.Retrieve_Id("select POId from PurchPO where PONo = '" + objDbCrnote.PONo + "' ");
                                            tQuery1 = "UPDATE [PurchPO]  set [POTally] = false where PONo = '" + objDbCrnote.PONo + "'   ";
                                            objDbCrnote.Qty = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["RewQty"].Value);
                                            objDbCrnote.Qty1 = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value);
                                            tQuery2 = "UPDATE [PurchPOSub] set [QtyToReci] = [QtyToReci] + " + objDbCrnote.Qty + " where POId = " + objDbCrnote.POId + " and [ItemId] = " + dGridDetails.Rows[i].Cells["ItemId"].Value + "   ";
                                            objDbCrnote.Rem = Convert.ToString(dGridDetails.Rows[i].Cells["RejRowRem"].Value);
                                            tQuery3 = "UPDATE [PurchaseSub] set [RejQty] = " + objDbCrnote.Qty1 + ",[RejRowRem] = '" + objDbCrnote.Rem + "',[RewQty] =" + dGridDetails.Rows[i].Cells["RewQty"].Value + " where  InvId = " + objDbCrnote.InvId + "  and [ItemId] = " + dGridDetails.Rows[i].Cells["ItemId"].Value + "";
                                            General.Execute_Query(tQuery1);
                                            General.Execute_Query(tQuery2);
                                            General.Execute_Query(tQuery3);
                                        }
                                        string tQuery = "";
                                        tQuery = "UPDATE [Purchase] set [Balance]= [Balance]- " + Convert.ToDecimal(txtAmount.Text) + " , [CreditAmt]=" + objVDbCrnote.CreditAmt + " WHERE [InvId] = " + objDbCrnote.InvId + "";
                                        General.Execute_Query(tQuery);
                                        MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                        clearfields();
                                    }
                                    else
                                    {
                                        MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                        }
                        break;
                    case "SC":
                        if (isvalid())
                        {
                            if (rdbCrDb.Checked == true)
                            {
                                Variabl.gVendorCode = General.Retrieve_Id("Select SuppId from Supplier where SuppName = '" + cmbVend.Text + "' ");
                                int a = dGridDetails.RowCount;
                                if (a > 0)
                                {
                                     DialogResult res;
                                    if (btnSave.Text == "&Save")
                                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                    else
                                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                    if (res == DialogResult.Yes)
                                    {
                                        for (int i = 0; i < a; i++)
                                        {
                                            objVDbCrnote.CreditAmt = Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotalAmount"].Value);
                                            objVDbCrnote.Credit = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                                            objVDbCrnote.TDS = Convert.ToDecimal(dGridDetails.Rows[i].Cells["TDS"].Value);
                                            objVDbCrnote.Balance = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Balance"].Value) - Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotalAmount"].Value);
                                            string tQuery = "";
                                            tQuery = "UPDATE [DcSubConIncoming] set [credit]=" + objVDbCrnote.Credit + ",[TDS]=" + objVDbCrnote.TDS + ",[Balance]=" + objVDbCrnote.Balance + ",[CreditAmt]=" + objVDbCrnote.CreditAmt + " WHERE [DcId] = " + dGridDetails.Rows[i].Cells["InvId"].Value + "";  //where InvId=" + Variabl.InvId + "
                                            General.Execute_Query(tQuery);
                                            string tQuery1 = "";
                                            objDbCrnote.Rem = Convert.ToString(dGridDetails.Rows[i].Cells["RejRowRem"].Value);
                                            tQuery1 = "UPDATE [DcSubConIncomingSub] set RejRowRem = '" + objDbCrnote.Rem + "' where [DcId] = " + dGridDetails.Rows[i].Cells["InvId"].Value + " ";
                                            General.Execute_Query(tQuery1);
                                        }
                                        MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                        clearfields();
                                    }
                                    else
                                    {
                                        MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                            if (rdbRej.Checked == true)
                            {
                                Variabl.gVendorCode = General.Retrieve_Id("Select SuppId from Supplier where SuppName = '" + cmbVend.Text + "' ");
                                    int a = dGridDetails.RowCount;
                                    if (a > 0)
                                    {
                                         DialogResult res;
                                        
                                             if (btnSave.Text == "&Save")
                                                 res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                             else
                                                 res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                                 if (res == DialogResult.Yes)
                                                 {
                                                         for (int i = 0; i < a; i++)
                                                         {
                                                             objVDbCrnote.CreditAmt = Convert.ToDecimal(txtAmount.Text);
                                                             objDbCrnote.SuppId = General.Retrieve_Id("Select SuppId from Supplier where SuppName = '" + cmbVend.Text + "' ");
                                                             objDbCrnote.DcId = General.Retrieve_Id("select DcId from DcSubConIncoming where SuppId = " + objDbCrnote.SuppId + " and DcNo = '" + cmbInv.Text + "'  ");
                                                             string tQuery1 = "";
                                                             string tQuery2 = "";
                                                             string tQuery3 = "";
                                                             objDbCrnote.PONo = Convert.ToString(General.Retrieve_Id("select PONo from DcSubConIncoming where DcId = " + objDbCrnote.DcId + " "));
                                                             objDbCrnote.POId = General.Retrieve_Id("select POId from SubConPO where PONo = '" + objDbCrnote.PONo + "' ");
                                                             tQuery1 = "UPDATE [SubConPO]  set [POTally] = false where PONo = '" + objDbCrnote.PONo + "'   ";
                                                             objDbCrnote.Qty = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["RewQty"].Value);
                                                             objDbCrnote.Qty1 = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value);
                                                             tQuery2 = "UPDATE [SubConPOsub] set [QtyToReci] = [QtyToReci] + " + objDbCrnote.Qty + " where POId = " + objDbCrnote.POId + " and [ItemId] = " + dGridDetails.Rows[i].Cells["ItemId"].Value + "   ";
                                                             objDbCrnote.Rem = Convert.ToString(dGridDetails.Rows[i].Cells["RejRowRem"].Value);
                                                             tQuery3 = "UPDATE [DcSubConIncomingSub] set [RejQty] = " + objDbCrnote.Qty1 + ",[RejRowRem] = '" + objDbCrnote.Rem + "',[RewQty] =" + dGridDetails.Rows[i].Cells["RewQty"].Value + " where  DcId = " + objDbCrnote.DcId + "  and [ItemId] = " + dGridDetails.Rows[i].Cells["ItemId"].Value + "";
                                                             General.Execute_Query(tQuery1);
                                                             General.Execute_Query(tQuery2);
                                                             General.Execute_Query(tQuery3);
                                                         }
                                                         string tQuery = "";
                                                         tQuery = "UPDATE [DcSubConIncoming] set [Balance]= [Balance]- " + Convert.ToDecimal(txtAmount.Text) + " , [CreditAmt]=" + objVDbCrnote.CreditAmt + " WHERE [DcId] = " + objDbCrnote.DcId + "";
                                                         General.Execute_Query(tQuery);
                                                         MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                                         clearfields();
                                                 }
                                                 else
                                                 {
                                                     MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                                 }
                                    }
                            }
                        }
                        break;
                    case "MFG":
                        if (isvalid())
                        {
                            if (rdbCrDb.Checked == true)
                            {
                                Variabl.gVendorCode = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                                int a = dGridDetails.RowCount;
                                if (a > 0)
                                {
                                    DialogResult res;
                                    if (btnSave.Text == "&Save")
                                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                    else
                                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                    if (res == DialogResult.Yes)
                                    {
                                        for (int i = 0; i < a; i++)
                                        {
                                            objVDbCrnote.DebitAmt = Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotalAmount"].Value);
                                            objVDbCrnote.Debit = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                                            objVDbCrnote.TDS = Convert.ToDecimal(dGridDetails.Rows[i].Cells["TDS"].Value);
                                            objVDbCrnote.Balance = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Balance"].Value) - Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotalAmount"].Value);
                                            string tQuery = "";
                                            tQuery = "UPDATE [DcInv] set [Debit]=" + objVDbCrnote.Debit + ",[TDS]=" + objVDbCrnote.TDS + ",[Balance]=" + objVDbCrnote.Balance + ",[DebitAmt]=" + objVDbCrnote.DebitAmt + " WHERE [DcInvId] = " + dGridDetails.Rows[i].Cells["InvId"].Value + "";  //where InvId=" + Variabl.InvId + "
                                            General.Execute_Query(tQuery);
                                            string tQuery1 = "";
                                            objDbCrnote.Rem = Convert.ToString(dGridDetails.Rows[i].Cells["RejRowRem"].Value);
                                            tQuery1 = "UPDATE [DcInvSub] set RejRowRem = '" + objDbCrnote.Rem + "' where [DcInvId] = " + dGridDetails.Rows[i].Cells["InvId"].Value + " ";
                                            General.Execute_Query(tQuery1);
                                        }
                                        MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                        clearfields();
                                    }
                                    else
                                    {
                                        MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                            if (rdbRej.Checked == true)
                            {
                                Variabl.gVendorCode = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                                int a = dGridDetails.RowCount;
                                if (a > 0)
                                {
                                    DialogResult res;
                                    if (btnSave.Text == "&Save")
                                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                    else
                                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                    if (res == DialogResult.Yes)
                                    {
                                        for (int i = 0; i < a; i++)
                                        {
                                            objVDbCrnote.DebitAmt = Convert.ToDecimal(txtAmount.Text);
                                            objDbCrnote.CustId = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                                            objDbCrnote.DcInvId = General.Retrieve_Id("select DcInvId from DcInv where CustId = " + objDbCrnote.CustId + "  and DcNo = '" + cmbInv.Text + "'");
                                            string tQuery1 = "";
                                            string tQuery2 = "";
                                            string tQuery3 = "";
                                            objDbCrnote.PONo = Convert.ToString(General.Retrieve_Id("select PONo from DcInv where DcInvId = " + objDbCrnote.DcInvId + " "));
                                            objDbCrnote.POId = General.Retrieve_Id("select POId from MfgPO where PONo = '" + objDbCrnote.PONo + "' ");
                                            tQuery1 = "UPDATE [MfgPO]  set [POTally] = false where PONo = '" + objDbCrnote.PONo + "'   ";
                                            objDbCrnote.Qty = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["RewQty"].Value);
                                            objDbCrnote.Qty1 = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value);
                                            tQuery2 = "UPDATE [MfgPOsub] set [QtyToSend] = [QtyToSend] + " + objDbCrnote.Qty + " where POId = " + objDbCrnote.POId + " and [ItemId] = " + dGridDetails.Rows[i].Cells["ItemId"].Value + "   ";
                                            objDbCrnote.Rem = Convert.ToString(dGridDetails.Rows[i].Cells["RejRowRem"].Value);
                                            tQuery3 = "UPDATE [DcInvSub] set [RejQty] = " + objDbCrnote.Qty1 + ",[RejRowRem] = '" + objDbCrnote.Rem + "',[RewQty] =" + dGridDetails.Rows[i].Cells["RewQty"].Value + " where  DcInvId = " + objDbCrnote.DcInvId + "  and [ItemId] = " + dGridDetails.Rows[i].Cells["ItemId"].Value + "";
                                            General.Execute_Query(tQuery1);
                                            General.Execute_Query(tQuery2);
                                            General.Execute_Query(tQuery3);
                                        }
                                        string tQuery = "";
                                        tQuery = "UPDATE [DcInv] set [Balance]= [Balance]- " + Convert.ToDecimal(txtAmount.Text) + " , [DebitAmt]=" + objVDbCrnote.DebitAmt + " WHERE [DcInvId] = " + objDbCrnote.DcInvId + "";
                                        General.Execute_Query(tQuery);
                                        MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                        clearfields();
                                    }
                                    else
                                    {
                                        MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                        }
                        break;
                    case "LAB":
                        if (isvalid())
                        {
                            if (rdbCrDb.Checked == true)
                            {
                                Variabl.gVendorCode = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                                int a = dGridDetails.RowCount;
                                if (a > 0)
                                {
                                    DialogResult res;
                                    if (btnSave.Text == "&Save")
                                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                    else
                                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                    if (res == DialogResult.Yes)
                                    {
                                        for (int i = 0; i < a; i++)
                                        {
                                            objVDbCrnote.DebitAmt = Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotalAmount"].Value);
                                            objVDbCrnote.Debit = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                                            objVDbCrnote.TDS = Convert.ToDecimal(dGridDetails.Rows[i].Cells["TDS"].Value);
                                            objVDbCrnote.Balance = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Balance"].Value) - Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotalAmount"].Value);
                                            string tQuery = "";
                                            tQuery = "UPDATE [DcOutgoingInv] set [Debit]=" + objVDbCrnote.Debit + ",[TDS]=" + objVDbCrnote.TDS + ",[Balance]=" + objVDbCrnote.Balance + ",[DebitAmt]=" + objVDbCrnote.DebitAmt + " WHERE [DcId] = " + dGridDetails.Rows[i].Cells["InvId"].Value + "";  //where InvId=" + Variabl.InvId + "
                                            General.Execute_Query(tQuery);
                                            string tQuery1 = "";
                                            objDbCrnote.Rem = Convert.ToString(dGridDetails.Rows[i].Cells["RejRowRem"].Value);
                                            tQuery1 = "UPDATE [DcOutgoingSubInv] set RejRowRem = '" + objDbCrnote.Rem + "' where [DcId] = " + dGridDetails.Rows[i].Cells["InvId"].Value + " ";
                                            General.Execute_Query(tQuery1);
                                        }
                                        MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                        clearfields();
                                    }
                                    else
                                    {
                                        MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    }

                                }
                            }
                            if (rdbRej.Checked == true)
                            {
                                Variabl.gVendorCode = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                                int a = dGridDetails.RowCount;
                                if (a > 0)
                                {
                                    DialogResult res;
                                    if (btnSave.Text == "&Save")
                                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                    else
                                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                    if (res == DialogResult.Yes)
                                    {
                                        for (int i = 0; i < a; i++)
                                        {
                                            objVDbCrnote.DebitAmt = Convert.ToDecimal(txtAmount.Text);
                                            objDbCrnote.CustId = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                                            objDbCrnote.DcId = General.Retrieve_Id("select DcId from DcOutgoingInv where CustId = " + objDbCrnote.CustId + "  and DcNo = '" + cmbInv.Text + "'");
                                            string tQuery1 = "";
                                            string tQuery2 = "";
                                            string tQuery3 = "";
                                            objDbCrnote.PONo = Convert.ToString(General.Retrieve_Id("select PONo from DcOutgoingInv where DcId = " + objDbCrnote.DcId + " "));
                                            objDbCrnote.POId = General.Retrieve_Id("select POId from LabPO where PONo = '" + objDbCrnote.PONo + "' ");
                                            tQuery1 = "UPDATE [LabPO]  set [POTally] = false where PONo = '" + objDbCrnote.PONo + "'   ";
                                            objDbCrnote.Qty = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["RewQty"].Value);
                                            objDbCrnote.Qty1 = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value);
                                            tQuery2 = "UPDATE [LabPOsub] set [QtyToSend] = [QtyToSend] + " + objDbCrnote.Qty + " where POId = " + objDbCrnote.POId + " and [ItemId] = " + dGridDetails.Rows[i].Cells["ItemId"].Value + "   ";
                                            objDbCrnote.Rem = Convert.ToString(dGridDetails.Rows[i].Cells["RejRowRem"].Value);
                                            tQuery3 = "UPDATE [DcOutgoingSubInv] set [RejQty] = " + objDbCrnote.Qty1 + ",[RejRowRem] = '" + objDbCrnote.Rem + "',[RewQty] =" + dGridDetails.Rows[i].Cells["RewQty"].Value + " where  DcId = " + objDbCrnote.DcId + "  and [ItemId] = " + dGridDetails.Rows[i].Cells["ItemId"].Value + "";
                                            General.Execute_Query(tQuery1);
                                            General.Execute_Query(tQuery2);
                                            General.Execute_Query(tQuery3);
                                        }
                                        string tQuery = "";
                                        tQuery = "UPDATE [DcOutgoingInv] set [Balance]= [Balance]- " + Convert.ToDecimal(txtAmount.Text) + " , [DebitAmt]=" + objVDbCrnote.DebitAmt + " WHERE [DcId] = " + objDbCrnote.DcId + "";
                                        General.Execute_Query(tQuery);
                                        MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                        clearfields();
                                    }
                                    else
                                    {
                                        MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                        }
                        break;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            funDelete();
        }

        private void funDelete()
        {
            try
            {
                DataTable table = new DataTable();
                clsDbCrnote objDbCrnote = new clsDbCrnote();
                clsVDbCrnote objVDbCrnote = new clsVDbCrnote();
                int a = dGridDetails.RowCount;
                switch (Variabl.gdcRinvRpo)
                {
                    case "PURCH":
                         if (rdbCrDb.Checked == true)
                         {
                             if (a > 0)
                             {
                                 DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                 if (res == DialogResult.Yes)
                                 {
                                     for (int i = 0; i < a; i++)
                                     {
                                         objVDbCrnote.CreditAmt = Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotalAmount"].Value);
                                         objVDbCrnote.Credit = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                                         objVDbCrnote.TDS = Convert.ToDecimal(dGridDetails.Rows[i].Cells["TDS"].Value);
                                         objVDbCrnote.Balance = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Balance"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotalAmount"].Value);
                                         string tQuery = "";
                                         string tQuery1 = "";
                                         tQuery = "UPDATE [Purchase] set  [credit]= 0 ,[TDS]= 0 ,[Balance]=" + objVDbCrnote.Balance + ", [CreditAmt]= 0 WHERE [InvId] = " + dGridDetails.Rows[i].Cells["InvId"].Value + "";  //where InvId=" + Variabl.InvId + "
                                         tQuery1 = "UPDATE [PurchaseSub] set  [RejRowRem] = '' where  [InvId] = " + dGridDetails.Rows[i].Cells["InvId"].Value + " ";
                                         General.Execute_Query(tQuery);
                                         General.Execute_Query(tQuery1);
                                     }
                                     MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                     clearfields();
                                     dGridDetails.Enabled = true;
                                     btnSave.Enabled = true;
                                 }
                                 else
                                 {
                                     MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                 }
                             }
                         }
                         if (rdbRej.Checked == true)
                         {
                             if (a > 0)
                             {
                                   DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                   if (res == DialogResult.Yes)
                                   {
                                       for (int i = 0; i < a; i++)
                                       {
                                           objVDbCrnote.CreditAmt = Convert.ToDecimal(txtAmount.Text);
                                           objDbCrnote.VendId = General.Retrieve_Id("Select VendId from Vendor where VendName = '" + cmbVend.Text + "' ");
                                           objDbCrnote.InvId = General.Retrieve_Id("select InvId from Purchase where VendId = " + objDbCrnote.VendId + " ");
                                           string tQuery1 = "";
                                           string tQuery2 = "";
                                           string tQuery3 = "";
                                           objDbCrnote.PONo = Convert.ToString(General.Retrieve_Id("select PONo from Purchase where InvId = " + objDbCrnote.InvId + " "));
                                           objDbCrnote.POId = General.Retrieve_Id("select POId from PurchPO where PONo = '" + objDbCrnote.PONo + "' ");
                                           tQuery1 = "UPDATE [PurchPO]  set [POTally] = true where PONo = '" + objDbCrnote.PONo + "'   ";
                                           objDbCrnote.Qty = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["RewQty"].Value);
                                           objDbCrnote.Qty1 = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value);
                                           tQuery2 = "UPDATE [PurchPOSub] set [QtyToReci] = [QtyToReci] - " + objDbCrnote.Qty + " where POId = " + objDbCrnote.POId + " and [ItemId] = " + dGridDetails.Rows[i].Cells["ItemId"].Value + "   ";
                                           tQuery3 = "UPDATE [PurchaseSub] set [RejQty] = 0,[RewQty] = 0, [RejRowRem] = '' where  InvId = " + objDbCrnote.InvId + "  and [ItemId] = " + dGridDetails.Rows[i].Cells["ItemId"].Value + "";
                                           General.Execute_Query(tQuery1);
                                           General.Execute_Query(tQuery2);
                                           General.Execute_Query(tQuery3);
                                           dGridDetails.Rows[i].Cells["TotalAmount"].Value = 0;
                                           dGridDetails.Rows[i].Cells["Qty"].Value = 0;
                                       }
                                       string tQuery = "";
                                       tQuery = "UPDATE [Purchase] set [Balance]= [Balance] + " + Convert.ToDecimal(txtAmount.Text) + " , [CreditAmt]= 0 WHERE [InvId] = " + objDbCrnote.InvId + "";
                                       General.Execute_Query(tQuery);
                                       MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                       clearfields();
                                       dGridDetails.Enabled = true;
                                       btnSave.Enabled = true;
                                   }
                                   else
                                   {
                                       MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                   }
                             }
                         }
                        break;
                    case "SC":
                         if (rdbCrDb.Checked == true)
                         {
                             if (a > 0)
                             {
                                  DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                  if (res == DialogResult.Yes)
                                  {
                                      for (int i = 0; i < a; i++)
                                      {
                                          objVDbCrnote.CreditAmt = Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotalAmount"].Value);
                                          objVDbCrnote.Credit = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                                          objVDbCrnote.TDS = Convert.ToDecimal(dGridDetails.Rows[i].Cells["TDS"].Value);
                                          objVDbCrnote.Balance = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Balance"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotalAmount"].Value);
                                          string tQuery = "";
                                          string tQuery1 = "";
                                          tQuery = "UPDATE [DcSubConIncoming] set  [credit]= 0 ,[TDS]= 0 ,[Balance]=" + objVDbCrnote.Balance + ", [CreditAmt]= 0 WHERE [DcId] = " + dGridDetails.Rows[i].Cells["InvId"].Value + "";  //where InvId=" + Variabl.InvId + "
                                          tQuery1 = "UPDATE [DcSubConIncomingSub] set  [RejRowRem] = '' where  [DcId] = " + dGridDetails.Rows[i].Cells["InvId"].Value + " ";
                                          General.Execute_Query(tQuery);
                                          General.Execute_Query(tQuery1);
                                      }
                                      MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                      clearfields();
                                      dGridDetails.Enabled = true;
                                      btnSave.Enabled = true;
                                  }
                                  else
                                  {
                                      MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                  }
                             }
                         }
                         if (rdbRej.Checked == true)
                         {
                             if (a > 0)
                             {
                                   DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                   if (res == DialogResult.Yes)
                                   {
                                       for (int i = 0; i < a; i++)
                                       {
                                           objVDbCrnote.CreditAmt = Convert.ToDecimal(txtAmount.Text);
                                           objDbCrnote.SuppId = General.Retrieve_Id("Select SuppId from Supplier where SuppName = '" + cmbVend.Text + "' ");
                                           objDbCrnote.DcId = General.Retrieve_Id("select DcId from DcSubConIncoming where SuppId = " + objDbCrnote.SuppId + " and DcNo = '" + cmbInv.Text + "'  ");
                                           string tQuery1 = "";
                                           string tQuery2 = "";
                                           string tQuery3 = "";
                                           objDbCrnote.PONo = Convert.ToString(General.Retrieve_Id("select PONo from DcSubConIncoming where DcId = " + objDbCrnote.DcId + " "));
                                           objDbCrnote.POId = General.Retrieve_Id("select POId from SubConPO where PONo = '" + objDbCrnote.PONo + "' ");
                                           tQuery1 = "UPDATE [SubConPO]  set [POTally] = true where PONo = '" + objDbCrnote.PONo + "'   ";
                                           objDbCrnote.Qty = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["RewQty"].Value);
                                           objDbCrnote.Qty1 = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value);
                                           tQuery2 = "UPDATE [SubConPOsub] set [QtyToReci] = [QtyToReci] - " + objDbCrnote.Qty + " where POId = " + objDbCrnote.POId + " and [ItemId] = " + dGridDetails.Rows[i].Cells["ItemId"].Value + "   ";
                                           tQuery3 = "UPDATE [DcSubConIncomingSub] set [RejQty] = 0,[RewQty] = 0, [RejRowRem] = '' where  DcId = " + objDbCrnote.DcId + "  and [ItemId] = " + dGridDetails.Rows[i].Cells["ItemId"].Value + "";
                                           General.Execute_Query(tQuery1);
                                           General.Execute_Query(tQuery2);
                                           General.Execute_Query(tQuery3);
                                           dGridDetails.Rows[i].Cells["TotalAmount"].Value = 0;
                                           dGridDetails.Rows[i].Cells["Qty"].Value = 0;
                                       }
                                       string tQuery = "";
                                       tQuery = "UPDATE [DcSubConIncoming] set [Balance]= [Balance] + " + Convert.ToDecimal(txtAmount.Text) + " , [CreditAmt]= 0 WHERE [DcId] = " + objDbCrnote.DcId + "";
                                       General.Execute_Query(tQuery);
                                       MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                       clearfields();
                                       dGridDetails.Enabled = true;
                                       btnSave.Enabled = true;
                                   }
                                   else
                                   {
                                       MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                   }
                             }
                         }
                        break;
                    case "MFG":
                        if (rdbCrDb.Checked == true)
                        {
                            if (a > 0)
                            {
                                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                if (res == DialogResult.Yes)
                                {
                                    for (int i = 0; i < a; i++)
                                    {
                                        objVDbCrnote.DebitAmt = Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotalAmount"].Value);
                                        objVDbCrnote.Debit = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                                        objVDbCrnote.TDS = Convert.ToDecimal(dGridDetails.Rows[i].Cells["TDS"].Value);
                                        objVDbCrnote.Balance = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Balance"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotalAmount"].Value);
                                        string tQuery = "";
                                        string tQuery1 = "";
                                        tQuery = "UPDATE [DcInv] set  [Debit]= 0 ,[TDS]= 0 ,[Balance]=" + objVDbCrnote.Balance + ", [DebitAmt]= 0 WHERE [DcInvId] = " + dGridDetails.Rows[i].Cells["InvId"].Value + "";  //where InvId=" + Variabl.InvId + "
                                        tQuery1 = "UPDATE [DcInvSub] set  [RejRowRem] = '' where  [DcInvId] = " + dGridDetails.Rows[i].Cells["InvId"].Value + " ";
                                        General.Execute_Query(tQuery);
                                        General.Execute_Query(tQuery1);
                                    }
                                    MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                    clearfields();
                                    dGridDetails.Enabled = true;
                                    btnSave.Enabled = true;
                                }
                                else
                                {
                                    MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                }
                            }
                        }
                        if (rdbRej.Checked == true)
                        {
                            if (a > 0)
                            {
                                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                if (res == DialogResult.Yes)
                                {
                                    for (int i = 0; i < a; i++)
                                    {
                                        objVDbCrnote.DebitAmt = Convert.ToDecimal(txtAmount.Text);
                                        objDbCrnote.CustId = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                                        objDbCrnote.DcInvId = General.Retrieve_Id("select DcInvId from DcInv where CustId = " + objDbCrnote.CustId + "  and DcNo = '" + cmbInv.Text + "'");
                                        string tQuery1 = "";
                                        string tQuery2 = "";
                                        string tQuery3 = "";
                                        objDbCrnote.PONo = Convert.ToString(General.Retrieve_Id("select PONo from DcInv where DcInvId = " + objDbCrnote.DcInvId + " "));
                                        objDbCrnote.POId = General.Retrieve_Id("select POId from MfgPO where PONo = '" + objDbCrnote.PONo + "' ");
                                        tQuery1 = "UPDATE [MfgPO]  set [POTally] = true where PONo = '" + objDbCrnote.PONo + "'   ";
                                        objDbCrnote.Qty = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["RewQty"].Value);
                                        objDbCrnote.Qty1 = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value);
                                        tQuery2 = "UPDATE [MfgPOsub] set [QtyToSend] = [QtyToSend] - " + objDbCrnote.Qty + " where POId = " + objDbCrnote.POId + " and [ItemId] = " + dGridDetails.Rows[i].Cells["ItemId"].Value + "   ";
                                        tQuery3 = "UPDATE [DcInvSub] set [RejQty] = 0,[RewQty] = 0, [RejRowRem] = '' where  DcInvId = " + objDbCrnote.DcInvId + "  and [ItemId] = " + dGridDetails.Rows[i].Cells["ItemId"].Value + "";
                                        General.Execute_Query(tQuery1);
                                        General.Execute_Query(tQuery2);
                                        General.Execute_Query(tQuery3);
                                        dGridDetails.Rows[i].Cells["TotalAmount"].Value = 0;
                                        dGridDetails.Rows[i].Cells["Qty"].Value = 0;
                                    }
                                    string tQuery = "";
                                    tQuery = "UPDATE [DcInv] set [Balance]= [Balance] + " + Convert.ToDecimal(txtAmount.Text) + " , [DebitAmt]= 0 WHERE [DcInvId] = " + objDbCrnote.DcInvId + "";
                                    General.Execute_Query(tQuery);
                                    MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                    clearfields();
                                    dGridDetails.Enabled = true;
                                    btnSave.Enabled = true;
                                }
                                else
                                {
                                    MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                }
                            }
                        }
                        break;
                    case "LAB":
                        if (rdbCrDb.Checked == true)
                        {
                            if (a > 0)
                            {
                                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                if (res == DialogResult.Yes)
                                {
                                    for (int i = 0; i < a; i++)
                                    {
                                        objVDbCrnote.DebitAmt = Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotalAmount"].Value);
                                        objVDbCrnote.Debit = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                                        objVDbCrnote.TDS = Convert.ToDecimal(dGridDetails.Rows[i].Cells["TDS"].Value);
                                        objVDbCrnote.Balance = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Balance"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotalAmount"].Value);
                                        string tQuery = "";
                                        string tQuery1 = "";
                                        tQuery = "UPDATE [DcOutgoingInv] set  [Debit]= 0 ,[TDS]= 0 ,[Balance]=" + objVDbCrnote.Balance + ", [DebitAmt]= 0 WHERE [DcId] = " + dGridDetails.Rows[i].Cells["InvId"].Value + "";  //where InvId=" + Variabl.InvId + "
                                        tQuery1 = "UPDATE [DcOutgoingSubInv] set  [RejRowRem] = '' where  [DcId] = " + dGridDetails.Rows[i].Cells["InvId"].Value + " ";
                                        General.Execute_Query(tQuery);
                                        General.Execute_Query(tQuery1);
                                    }
                                    MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                    clearfields();
                                    dGridDetails.Enabled = true;
                                    btnSave.Enabled = true;
                                }
                                else
                                {
                                    MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                }
                            }
                        }
                        if (rdbRej.Checked == true)
                        {
                            if (a > 0)
                            {
                                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                                if (res == DialogResult.Yes)
                                {
                                    for (int i = 0; i < a; i++)
                                    {
                                        objVDbCrnote.DebitAmt = Convert.ToDecimal(txtAmount.Text);
                                        objDbCrnote.CustId = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                                        objDbCrnote.DcId = General.Retrieve_Id("select DcId from DcOutgoingInv where CustId = " + objDbCrnote.CustId + "  and DcNo = '" + cmbInv.Text + "'");
                                        string tQuery1 = "";
                                        string tQuery2 = "";
                                        string tQuery3 = "";
                                        objDbCrnote.PONo = Convert.ToString(General.Retrieve_Id("select PONo from DcOutgoingInv where DcId = " + objDbCrnote.DcId + " "));
                                        objDbCrnote.POId = General.Retrieve_Id("select POId from LabPO where PONo = '" + objDbCrnote.PONo + "' ");
                                        tQuery1 = "UPDATE [LabPO]  set [POTally] = true where PONo = '" + objDbCrnote.PONo + "'   ";
                                        objDbCrnote.Qty = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["RewQty"].Value);
                                        objDbCrnote.Qty1 = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value);
                                        tQuery2 = "UPDATE [LabPOsub] set [QtyToSend] = [QtyToSend] - " + objDbCrnote.Qty + " where POId = " + objDbCrnote.POId + " and [ItemId] = " + dGridDetails.Rows[i].Cells["ItemId"].Value + "   ";
                                        tQuery3 = "UPDATE [DcOutgoingSubInv] set [RejQty] = 0,[RewQty] = 0, [RejRowRem] = '' where  DcId = " + objDbCrnote.DcId + "  and [ItemId] = " + dGridDetails.Rows[i].Cells["ItemId"].Value + "";
                                        General.Execute_Query(tQuery1);
                                        General.Execute_Query(tQuery2);
                                        General.Execute_Query(tQuery3);
                                        dGridDetails.Rows[i].Cells["TotalAmount"].Value = 0;
                                        dGridDetails.Rows[i].Cells["Qty"].Value = 0;
                                    }
                                    string tQuery = "";
                                    tQuery = "UPDATE [DcOutgoingInv] set [Balance]= [Balance] + " + Convert.ToDecimal(txtAmount.Text) + " , [DebitAmt]= 0 WHERE [DcId] = " + objDbCrnote.DcId + "";
                                    General.Execute_Query(tQuery);
                                    MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                    clearfields();
                                    dGridDetails.Enabled = true;
                                    btnSave.Enabled = true;
                                }
                                else
                                {
                                    MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                }
                            }
                        }
                        break;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }
    
        private void FrmDbCrNote_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
                switch (Variabl.gdcRinvRpo)
                {
                    case "PURCH":
                    case "SC":
                        break;
                    case "MFG":
                    case "LAB":
                        break;
                }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

        }

        private void FrmDbCrNote_FormClosed(object sender, FormClosedEventArgs e)
        {
            Variabl.gload = 0;
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            clsDbCrnote objDbCrnote = new clsDbCrnote();
            switch (Variabl.gdcRinvRpo)
            {
                case "PURCH":
                    if (cmbVend.Text == "")
                    {
                        MessageBox.Show(Form.ActiveForm, "Please select Vendor...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        cmbVend.Focus();
                    }
                    else
                    {
                        if (CheckblankRow() == false)
                        {
                            DataRow dRow;
                            dRow = DbCrGridDetails.NewRow();
                            DbCrGridDetails.Rows.Add(dRow);
                            dGridDetails.DataSource = DbCrGridDetails;
                            objDbCrnote.VendId = General.Retrieve_Id("Select VendId from Vendor where VendName = '" + cmbVend.Text + "' ");
                            objDbCrnote.Laod_GridDetails(InvId, InvNo);
                            dGridAddSlno();
                        }
                    }
                    break;
                case "SC":
                    if (cmbVend.Text == "")
                    {
                        MessageBox.Show(Form.ActiveForm, "Please select Supplier...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        cmbVend.Focus();
                    }
                    else
                    {
                        if (CheckblankRow() == false)
                        {
                            DataRow dRow;
                            dRow = DbCrGridDetails.NewRow();
                            DbCrGridDetails.Rows.Add(dRow);
                            dGridDetails.DataSource = DbCrGridDetails;
                            objDbCrnote.SuppId = General.Retrieve_Id("Select SuppId from Supplier where SuppName = '" + cmbVend.Text + "' ");
                            objDbCrnote.Laod_GridDetails(InvId, InvNo);
                            dGridAddSlno();
                        }
                    }
                    break;
                case "MFG":
                        if (CheckblankRow() == false)
                        {
                            DataRow dRow;
                            dRow = DbCrGridDetails.NewRow();
                            DbCrGridDetails.Rows.Add(dRow);
                            dGridDetails.DataSource = DbCrGridDetails;
                            objDbCrnote.CustId = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                            objDbCrnote.Laod_GridDetails(InvId, InvNo);
                            dGridAddSlno();
                        }
                    break;
                case "LAB":
                    if (CheckblankRow() == false)
                    {
                        DataRow dRow;
                        dRow = DbCrGridDetails.NewRow();
                        DbCrGridDetails.Rows.Add(dRow);
                        dGridDetails.DataSource = DbCrGridDetails;
                        objDbCrnote.CustId = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                        objDbCrnote.Laod_GridDetails(InvId, InvNo);
                        dGridAddSlno();
                    }
                    break;
            }
        }


        private void btnAddRecord_Click1(object sender, EventArgs e)
        {
            clsDbCrnote objDbCrnote = new clsDbCrnote();
            switch (Variabl.gdcRinvRpo)
            {
                case "PURCH":
                    if (cmbInv.Text == "")
                    {
                        MessageBox.Show(Form.ActiveForm, "Please select Inv no...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        cmbInv.Focus();
                    }
                    else
                    {
                        if (CheckblankRow1() == false)
                        {
                            DataRow dRow;
                            dRow = DbCrGridDetails.NewRow();
                            DbCrGridDetails.Rows.Add(dRow);
                            dGridDetails.DataSource = DbCrGridDetails;
                            dGridAddSlno();
                        }
                    }
                    break;
                     case "SC":
                    if (cmbInv.Text == "")
                    {
                        MessageBox.Show(Form.ActiveForm, "Please select DC no...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        cmbInv.Focus();
                    }
                    else
                    {
                        if (CheckblankRow1() == false)
                        {
                            DataRow dRow;
                            dRow = DbCrGridDetails.NewRow();
                            DbCrGridDetails.Rows.Add(dRow);
                            dGridDetails.DataSource = DbCrGridDetails;
                            objDbCrnote.SuppId = General.Retrieve_Id("Select SuppId from Supplier where SuppName = '" + cmbVend.Text + "' ");
                            objDbCrnote.DcId = General.Retrieve_Id("select DcId from DcSubConIncoming where SuppId = " + objDbCrnote.SuppId + " ");
                            objDbCrnote.Laod_GridDetails1(ItemId, ItemCode);
                            dGridAddSlno();
                        }
                    }
                    break;
                case "MFG":
                    if (cmbInv.Text == "")
                    {
                        MessageBox.Show(Form.ActiveForm, "Please select DC no...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        cmbInv.Focus();
                    }
                    else
                    {
                        if (CheckblankRow1() == false)
                        {
                            DataRow dRow;
                            dRow = DbCrGridDetails.NewRow();
                            DbCrGridDetails.Rows.Add(dRow);
                            dGridDetails.DataSource = DbCrGridDetails;
                            objDbCrnote.CustId = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                            objDbCrnote.DcInvId = General.Retrieve_Id("select DcInvId from DcInv where CustId = " + objDbCrnote.CustId + " ");
                            objDbCrnote.Laod_GridDetails1(ItemId, ItemCode);
                            dGridAddSlno();

                        }
                    }
                break;
                case "LAB":
                if (cmbInv.Text == "")
                {
                    MessageBox.Show(Form.ActiveForm, "Please select DC no...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    cmbInv.Focus();
                }
                else
                {
                    if (CheckblankRow1() == false)
                    {
                        DataRow dRow;
                        dRow = DbCrGridDetails.NewRow();
                        DbCrGridDetails.Rows.Add(dRow);
                        dGridDetails.DataSource = DbCrGridDetails;
                        objDbCrnote.CustId = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                        objDbCrnote.DcId = General.Retrieve_Id("select DcId from DcOutgoingInv where CustId = " + objDbCrnote.CustId + " ");
                        objDbCrnote.Laod_GridDetails1(ItemId, ItemCode);
                        dGridAddSlno();
                    }
                }
                break;
            }
        }

        public bool CheckblankRow()
        {
            bool res = false;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["InvNo"].Value.ToString() == "0")
                {
                    res = true;
                }
            }
            return res;
        }

        public bool CheckblankRow1()
        {
            bool res = false;
            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["ItemCode"].Value.ToString() == "0")
                {
                    res = true;
                }
            }
            return res;
        }

        private void dGridDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            dGridAddSlno();
        }

        private void dGridDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dGridDetails.IsCurrentCellDirty)
            {
                dGridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells[0].Value = i.ToString();
            }
        }

        private void dGridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            clsDbCrnote objDbCrnote = new clsDbCrnote();
            if (e.Exception.Message == "DataGridViewComboBoxCell value is not valid.")
            {
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    int tItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
                    DataTable table = new DataTable();
                    table = objDbCrnote.LoadDrwCodeDescriptionDetls(tItemId);
                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                        dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                    }
                }
                e.ThrowException = false;
            }
        }

        private void chkRej_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void chkCrDb_CheckedChanged_1(object sender, EventArgs e)
        {
           
        }

        private void chkRej_CheckedChanged_1(object sender, EventArgs e)
        {
          
        }
     
        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TDS"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TDS"].Value = 0;
            FunCalculate();
        }

             private void FunCalculate()
             {
                 decimal tot = 0;
                 try
                 {
                     int a = dGridDetails.RowCount;

                     if (rdbCrDb.Checked == true)
                     {
                         if (a > 0)
                         {
                             for (int i = 0; i < a; i++)
                             {
                                 if (Convert.ToDecimal(dGridDetails.Rows[i].Cells["TDSP"].Value) > 0)
                                     dGridDetails.Rows[i].Cells["TDS"].Value = (((Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotVal"].Value)) * ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["TDSP"].Value)) / 100)));
                                 dGridDetails.Rows[i].Cells["TotalAmount"].Value = (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["TDS"].Value));
                                 tot = tot + Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotalAmount"].Value);
                                 (txtAmount.Text) = (tot.ToString("0.00"));
                             }
                         }
                     }
                     else
                     {
                         if (a > 0)
                         {
                             for (int i = 0; i < a; i++)
                             {
                                 dGridDetails.Rows[i].Cells["TotalAmount"].Value = (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value));
                                 tot = tot + Convert.ToDecimal(dGridDetails.Rows[i].Cells["TotalAmount"].Value);
                                 (txtAmount.Text) = (tot.ToString("0.00"));
                             }
                         }
                     }
                 }
                 catch (Exception ee)
                 {
                     MessageBox.Show(ee.Message);
                 }
             }
           

             private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
             {
                 e.Control.KeyPress -= new KeyPressEventHandler(Column_KeyPress);
                 if (dGridDetails.CurrentCell.ColumnIndex == 2) //Desired Column
                 {
                     TextBox tb = e.Control as TextBox;
                     if (tb != null)
                     {
                         tb.KeyPress += new KeyPressEventHandler(Column_KeyPress);
                     }
                 }
                 if (e.Control is DataGridViewComboBoxEditingControl)
                 {
                     ((ComboBox)e.Control).DropDownStyle = ComboBoxStyle.DropDownList;
                 }
                 if (dGridDetails.CurrentCell.ColumnIndex == 3 && e.Control is ComboBox)
                 {
                     ComboBox comboBox = e.Control as ComboBox;
                     comboBox.Leave += LastColumnComboSelectionChanged;
                 }
                 if (dGridDetails.CurrentCell.ColumnIndex == 0 && e.Control is ComboBox)
                 {
                     ComboBox comboBox = e.Control as ComboBox;
                     comboBox.Leave += LastColumnComboSelectionChanged1;
                 }
             }

             private void LastColumnComboSelectionChanged(object sender, EventArgs e)
             {
                 try
                 {
                     if (((ComboBox)sender).SelectedValue != null)
                     {
                         int InvId = 0;
                         InvId = Convert.ToInt32(((ComboBox)sender).SelectedValue);
                         Variabl.InvId = InvId;
                         clsDbCrnote objDbCrnote = new clsDbCrnote();
                         DataTable table = new DataTable();
                         switch (Variabl.gdcRinvRpo)
                         {
                             case "PURCH":
                                 table = objDbCrnote.LoadDescriptionDetls(InvId);
                                 if (table.Rows.Count > 0)
                                 {
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InvId"].Value = table.Rows[0]["InvId"].ToString();
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Balance"].Value = table.Rows[0]["Balance"].ToString();
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TotVal"].Value = table.Rows[0]["TotVal"].ToString();
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = table.Rows[0]["Credit"].ToString();
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TDS"].Value = table.Rows[0]["TDS"].ToString();
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TotalAmount"].Value = table.Rows[0]["CreditAmt"].ToString();
                                     DataTable table1 = new DataTable();
                                     objDbCrnote.VendId = General.Retrieve_Id("Select VendId from Vendor where VendName = '" + cmbVend.Text + "' ");
                                     objDbCrnote.InvId = General.Retrieve_Id("select InvId from Purchase where VendId = " + objDbCrnote.VendId + " ");
                                     table1 = General.Get_DBRec_Details("Select RejRowRem from PurchaseSub where InvId = " + objDbCrnote.InvId + " ");
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RejRowRem"].Value = table1.Rows[0]["RejRowRem"].ToString();
                                     if ((Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TotalAmount"].Value)) > 0)
                                     {
                                         dGridDetails.Enabled = false;
                                         btnSave.Enabled = false;
                                     }
                                 }
                                 break;
                             case "SC":
                                 table = objDbCrnote.LoadDescriptionDetls(InvId);
                                 if (table.Rows.Count > 0)
                                 {
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InvId"].Value = table.Rows[0]["DcId"].ToString();
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Balance"].Value = table.Rows[0]["Balance"].ToString();
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TotVal"].Value = table.Rows[0]["TotVal"].ToString();
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = table.Rows[0]["Credit"].ToString();
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TDS"].Value = table.Rows[0]["TDS"].ToString();
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TotalAmount"].Value = table.Rows[0]["CreditAmt"].ToString();
                                     DataTable table1 = new DataTable();
                                     objDbCrnote.SuppId = General.Retrieve_Id("Select SuppId from Supplier where SuppName = '" + cmbVend.Text + "' ");
                                     objDbCrnote.DcId = General.Retrieve_Id("select DcId from DcSubConIncoming where SuppId = " + objDbCrnote.SuppId + " ");
                                     table1 = General.Get_DBRec_Details("Select RejRowRem from DcSubConIncomingSub where DcId = " + objDbCrnote.DcId + " ");
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RejRowRem"].Value = table1.Rows[0]["RejRowRem"].ToString();
                                     if ((Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TotalAmount"].Value)) > 0)
                                     {
                                         dGridDetails.Enabled = false;
                                         btnSave.Enabled = false;
                                     }
                                 }
                                 break;
                             case "MFG":
                                 table = objDbCrnote.LoadDescriptionDetls(InvId);
                                 if (table.Rows.Count > 0)
                                 {
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InvId"].Value = table.Rows[0]["DcInvId"].ToString();
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Balance"].Value = table.Rows[0]["Balance"].ToString();
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TotVal"].Value = table.Rows[0]["TotVal"].ToString();
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = table.Rows[0]["Debit"].ToString();
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TDS"].Value = table.Rows[0]["TDS"].ToString();
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TotalAmount"].Value = table.Rows[0]["DebitAmt"].ToString();
                                     DataTable table1 = new DataTable();
                                     objDbCrnote.CustId = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                                     objDbCrnote.DcInvId = General.Retrieve_Id("select DcInvId from DcInv where CustId = " + objDbCrnote.CustId + " ");
                                     table1 = General.Get_DBRec_Details("Select RejRowRem from DcInvSub where DcInvId = " + objDbCrnote.DcInvId + " ");
                                     dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RejRowRem"].Value = table1.Rows[0]["RejRowRem"].ToString();
                                     if ((Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TotalAmount"].Value)) > 0)
                                     {
                                         dGridDetails.Enabled = false;
                                         btnSave.Enabled = false;
                                     }
                                 }
                                 break;
                             case "LAB":
                                  table = objDbCrnote.LoadDescriptionDetls(InvId);
                                  if (table.Rows.Count > 0)
                                  {
                                      dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InvId"].Value = table.Rows[0]["DcId"].ToString();
                                      dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Balance"].Value = table.Rows[0]["Balance"].ToString();
                                      dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TotVal"].Value = table.Rows[0]["TotVal"].ToString();
                                      dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = table.Rows[0]["Debit"].ToString();
                                      dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TDS"].Value = table.Rows[0]["TDS"].ToString();
                                      dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TotalAmount"].Value = table.Rows[0]["DebitAmt"].ToString();
                                      DataTable table1 = new DataTable();
                                      objDbCrnote.CustId = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                                      objDbCrnote.DcId = General.Retrieve_Id("select DcId from DcOutgoingInv where CustId = " + objDbCrnote.CustId + " ");
                                      table1 = General.Get_DBRec_Details("Select RejRowRem from DcOutgoingSubInv where DcId = " + objDbCrnote.DcId + " ");
                                      dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RejRowRem"].Value = table1.Rows[0]["RejRowRem"].ToString();
                                      if ((Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TotalAmount"].Value)) > 0)
                                      {
                                          dGridDetails.Enabled = false;
                                          btnSave.Enabled = false;
                                      }
                                  }
                                 break;
                         }
                     }
                 }
                 catch (Exception ee)
                 {
                     MessageBox.Show(ee.Message);
                 }
             }

             private void LastColumnComboSelectionChanged1(object sender, EventArgs e)
             {
                 try
                 {
                     if (((ComboBox)sender).SelectedValue != null)
                     {
                         int ItemId = 0;
                         ItemId = Convert.ToInt32(((ComboBox)sender).SelectedValue);
                         Variabl.ItemId = ItemId;
                         clsDbCrnote objDbCrnote = new clsDbCrnote();
                         if (rdbRej.Checked == true)
                         {
                             DataTable table = new DataTable();
                             switch (Variabl.gdcRinvRpo)
                             {
                                 case "PURCH":
                                     table = objDbCrnote.LoadDescriptionDetls1(ItemId);
                                     if (table.Rows.Count > 0)
                                     {
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["MeasureUnit"].Value = table.Rows[0]["MeasureUnit"].ToString();
                                         DataTable table1 = new DataTable();
                                         objDbCrnote.VendId = General.Retrieve_Id("Select VendId from Vendor where VendName = '" + cmbVend.Text + "' ");
                                         objDbCrnote.InvId = General.Retrieve_Id("select InvId from Purchase where VendId = " + objDbCrnote.VendId + "  and InvNo = '" + cmbInv.Text + "'");
                                         table1 = General.Get_DBRec_Details("Select RejQty,RejRowRem,Qty,RewQty,Rate from PurchaseSub where ItemId= " + ItemId + " and InvId = " + objDbCrnote.InvId + " ");
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = table1.Rows[0]["Rate"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InvQty"].Value = table1.Rows[0]["Qty"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = table1.Rows[0]["RejQty"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RewQty"].Value = table1.Rows[0]["RewQty"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RejRowRem"].Value = table1.Rows[0]["RejRowRem"].ToString();
                                         FunCalculate();
                                         if ((Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value)) > 0)
                                         {
                                             dGridDetails.Enabled = false;
                                             btnSave.Enabled = false;
                                         }
                                     }
                                     break;
                                 case "SC":
                                     table = objDbCrnote.LoadDescriptionDetls1(ItemId);
                                     if (table.Rows.Count > 0)
                                     {
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["MeasureUnit"].Value = table.Rows[0]["MeasureUnit"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = table.Rows[0]["Rate"].ToString();
                                         DataTable table1 = new DataTable();
                                         objDbCrnote.SuppId = General.Retrieve_Id("Select SuppId from Supplier where SuppName = '" + cmbVend.Text + "' ");
                                         objDbCrnote.DcId = General.Retrieve_Id("select DcId from DcSubConIncoming where SuppId = " + objDbCrnote.SuppId + " and DcNo = '" + cmbInv.Text + "'  ");
                                         table1 = General.Get_DBRec_Details("Select RejQty,RejRowRem,Qty,RewQty,Rate from DcSubConIncomingSub where ItemId= " + ItemId + " and DcId = " + objDbCrnote.DcId + " ");
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = table1.Rows[0]["Rate"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InvQty"].Value = table1.Rows[0]["Qty"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = table1.Rows[0]["RejQty"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RewQty"].Value = table1.Rows[0]["RewQty"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RejRowRem"].Value = table1.Rows[0]["RejRowRem"].ToString();
                                         FunCalculate();
                                         if ((Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value)) > 0)
                                         {
                                             dGridDetails.Enabled = false;
                                             btnSave.Enabled = false;
                                         }
                                     }
                                     break;
                                 case "MFG":
                                     table = objDbCrnote.LoadDescriptionDetls1(ItemId);
                                     if (table.Rows.Count > 0)
                                     {
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["MeasureUnit"].Value = table.Rows[0]["MeasureUnit"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = table.Rows[0]["Rate"].ToString();
                                         DataTable table1 = new DataTable();
                                         objDbCrnote.CustId = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                                         objDbCrnote.DcInvId = General.Retrieve_Id("select DcInvId from DcInv where CustId = " + objDbCrnote.CustId + "  and DcNo = '" + cmbInv.Text + "'");
                                         table1 = General.Get_DBRec_Details("Select RejQty,RejRowRem,Qty,RewQty,Rate from DcInvSub where ItemId= " + ItemId + " and DcInvId = " + objDbCrnote.DcInvId + " ");
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = table1.Rows[0]["Rate"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InvQty"].Value = table1.Rows[0]["Qty"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = table1.Rows[0]["RejQty"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RewQty"].Value = table1.Rows[0]["RewQty"].ToString();
                                         dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RejRowRem"].Value = table1.Rows[0]["RejRowRem"].ToString();
                                         FunCalculate();
                                         if ((Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value)) > 0)
                                         {
                                             dGridDetails.Enabled = false;
                                             btnSave.Enabled = false;
                                         }
                                     }
                                     break;
                                 case "LAB":
                                        table = objDbCrnote.LoadDescriptionDetls1(ItemId);
                                        if (table.Rows.Count > 0)
                                        {
                                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
                                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["MeasureUnit"].Value = table.Rows[0]["MeasureUnit"].ToString();
                                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = table.Rows[0]["Rate"].ToString();
                                            DataTable table1 = new DataTable();
                                            objDbCrnote.CustId = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                                            objDbCrnote.DcId = General.Retrieve_Id("select DcId from DcOutgoingInv where CustId = " + objDbCrnote.CustId + "  and DcNo = '" + cmbInv.Text + "'");
                                            table1 = General.Get_DBRec_Details("Select RejQty,RejRowRem,Qty,RewQty,Rate from DcOutgoingSubInv where ItemId= " + ItemId + " and DcId = " + objDbCrnote.DcId + " ");
                                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = table1.Rows[0]["Rate"].ToString();
                                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InvQty"].Value = table1.Rows[0]["Qty"].ToString();
                                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = table1.Rows[0]["RejQty"].ToString();
                                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RewQty"].Value = table1.Rows[0]["RewQty"].ToString();
                                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RejRowRem"].Value = table1.Rows[0]["RejRowRem"].ToString();
                                            FunCalculate();
                                            if ((Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value)) > 0)
                                            {
                                                dGridDetails.Enabled = false;
                                                btnSave.Enabled = false;
                                            }
                                        }
                                     break;
                             }
                         }
                     }
                 }
                 catch (Exception ee)
                 {
                     MessageBox.Show(ee.Message);
                 }
             }

             private void Column_KeyPress(object sender, KeyPressEventArgs e)
             {
                 if (dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["TotalAmount"])
                 {
                     if (!char.IsControl(e.KeyChar)
                         && !char.IsDigit(e.KeyChar)
                         && e.KeyChar != '.')
                     {
                         e.Handled = true;
                     }
                 }
             }

             private void rdbCrDb_CheckedChanged(object sender, EventArgs e)
             {
                 if (rdbCrDb.Checked == true)
                 {
                     clsDbCrnote objDbCrnote = new clsDbCrnote();
                     groupBox1.Text = "Credit Note";
                     groupBox2.Visible = false;
                     lblInvNo.Visible = false;
                     cmbInv.Visible = false;
                     dGridDetails.Columns["ItemName"].Visible = false;
                     dGridDetails.Columns["ItemCode"].Visible = false;
                     dGridDetails.Columns["MeasureUnit"].Visible = false;
                     dGridDetails.Columns["Qty"].Visible = false;
                     dGridDetails.Columns["Rate"].Visible = false;
                     dGridDetails.Columns["RewQty"].Visible = false;
                     dGridDetails.Columns["InvQty"].Visible = false;
                    
                     groupBox1.Enabled = true;
                     dGridDetails.Columns["InvNo"].Visible = true;
                     dGridDetails.Columns["TotVal"].Visible = true;
                     dGridDetails.Columns["Balance"].Visible = true;
                     dGridDetails.Columns["Amount"].Visible = true;
                     dGridDetails.Columns["TDSP"].Visible = true;
                     dGridDetails.Columns["TDS"].Visible = true;
                     dGridDetails.Columns["TotalAmount"].Visible = true;
                     switch (Variabl.gdcRinvRpo)
                     {
                         case "MFG":
                             objDbCrnote.Load_Cust(cmbVend, "Select CustId from DcInv Where InvNo<>''");
                             break;
                     }
                 }
             }

             private void rdbRej_CheckedChanged(object sender, EventArgs e)
             {
                 if (rdbRej.Checked == true)
                 {
                     clsDbCrnote objDbCrnote = new clsDbCrnote();
                     groupBox1.Text = "Rejection";
                     dGridDetails.Columns["InvNo"].Visible = false;
                     dGridDetails.Columns["TotVal"].Visible = false;
                     dGridDetails.Columns["Amount"].Visible = false;                    
                     dGridDetails.Columns["Balance"].Visible = false;
                     dGridDetails.Columns["TDS"].Visible = false;
                     dGridDetails.Columns["TDSP"].Visible = false;

                     groupBox2.Visible = true;
                     groupBox1.Enabled = true;
                     lblInvNo.Visible = true;
                     cmbInv.Visible = true;
                     dGridDetails.Columns["RewQty"].Visible = true;
                     dGridDetails.Columns["InvQty"].Visible = true;
                     dGridDetails.Columns["TotalAmount"].Visible = true;   
                    // dGridDetails.Columns["ItemId"].Visible = true;
                     dGridDetails.Columns["ItemName"].Visible = true;
                     dGridDetails.Columns["ItemCode"].Visible = true;
                     dGridDetails.Columns["MeasureUnit"].Visible = true;
                     dGridDetails.Columns["Qty"].Visible = true;
                     dGridDetails.Columns["Rate"].Visible = true;
                     //LoadDefaults();
                     switch (Variabl.gdcRinvRpo)
                     {
                         case "MFG":
                             lblInvNo.Text = "DC No";
                             objDbCrnote.Load_Cust(cmbVend, "Select CustId from DcInv Where DCNo<>'' and DcInv = false");
                             break;
                         case "LAB":
                             lblInvNo.Text = "DC No";
                             break;
                     }
                 }
             }

             private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
             {
                  dGridDetails.CurrentCell.Style.BackColor = Color.SkyBlue;
             }
        
        private void cmbVend_SelectedValueChanged(object sender, EventArgs e)
             {
                 clsDbCrnote objDbCrnote = new clsDbCrnote();
                switch (Variabl.gdcRinvRpo)
                {
                    case "PURCH":
                        objDbCrnote.VendId = General.Retrieve_Id("Select VendId from Vendor where VendName = '" + cmbVend.Text + "' ");
                        if (rdbCrDb.Checked == true)
                        {
                            //objDbCrnote.Laod_GridDetails(InvId, InvNo);
                            if (dGridDetails.RowCount == 0)
                                btnAddRecord_Click(sender, e);
                        }
                        if(rdbRej.Checked==true)
                        {
                        objDbCrnote.Load_InvNo(cmbInv);
                        }
                         break;
                  case "SC":
                         objDbCrnote.SuppId = General.Retrieve_Id("Select SuppId from Supplier where SuppName = '" + cmbVend.Text + "' ");
                         if (rdbCrDb.Checked == true)
                         {
                             if (dGridDetails.RowCount == 0)
                                 btnAddRecord_Click(sender, e);
                         }
                        if(rdbRej.Checked==true)
                        {
                            objDbCrnote.Load_InvNo(cmbInv);
                        }
                break;
                  case "MFG":
                objDbCrnote.CustId = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                if (rdbRej.Checked == true)
                {
                    objDbCrnote.Load_InvNo(cmbInv);
                }
                break;
                case "LAB":
                objDbCrnote.CustId = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                if (rdbRej.Checked == true)
                {
                    objDbCrnote.Load_InvNo(cmbInv);
                }
                break;
                }
             }
      
            private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
            {
                DataGrid dg = sender as DataGrid;
                var currentcell = dGridDetails.CurrentCellAddress;
                int iColumn = dGridDetails.CurrentCell.ColumnIndex;
                int iRow = dGridDetails.CurrentCell.RowIndex;
                int iRowCount = dGridDetails.Rows.Count;                
                if (rdbCrDb.Checked == true)
                {
                    if (e.KeyChar == 13)
                    {                     
                        if (iColumn == dGridDetails.Columns["TotalAmount"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InvNo"].Value) != 0)
                        {
                            btnAddRecord_Click(sender, e);
                        }
                    }
                }
                if (rdbRej.Checked == true)
                {
                    if (e.KeyChar == 13)
                    {
                        if (iColumn == dGridDetails.Columns["TotalAmount"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value) != 0)
                        {
                            btnAddRecord_Click1(sender, e);
                        }
                    }
                }
            }

            private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
            {

            }

            private void btnReset_Click(object sender, EventArgs e)
            {
                clearfields();
            }

            public void clearfields()
            {
                try
                {
                    General.ClearControls(this);
                    groupBox1.Enabled = false;
                    do
                    {
                        foreach (DataGridViewRow row in dGridDetails.Rows)
                        {
                            try
                            {
                                dGridDetails.Rows.Remove(row);
                            }
                            catch (Exception) { }
                        }
                    } while (dGridDetails.Rows.Count >= 1);

                }
                catch (Exception ee)
                {
                    MessageBox.Show(ee.Message);
                }
            }

            private void dGridDetails_Click(object sender, EventArgs e)
            {
                clsDbCrnote objDbCrnote = new clsDbCrnote();
                switch (Variabl.gdcRinvRpo)
                {
                    case "PURCH":
                        if (rdbRej.Checked == true)
                        {
                            if (cmbInv.Text == "")
                            {
                                MessageBox.Show(Form.ActiveForm, "Please select InvNo...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                cmbInv.Focus();
                            }
                            if (dGridDetails.RowCount == 0)
                                btnAddRecord_Click(sender, e);
                            objDbCrnote.VendId = General.Retrieve_Id("Select VendId from Vendor where VendName = '" + cmbVend.Text + "' ");
                            objDbCrnote.InvId = General.Retrieve_Id("select InvId from Purchase where VendId = " + objDbCrnote.VendId + " and InvNo = '" + cmbInv.Text+ "' ");
                            objDbCrnote.Laod_GridDetails1(ItemId, ItemCode);
                        }
                        break;
                    case "SC":
                        if (rdbRej.Checked == true)
                        {
                            if (cmbInv.Text == "")
                            {
                                MessageBox.Show(Form.ActiveForm, "Please select DC No...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                cmbInv.Focus();
                            }
                            if (dGridDetails.RowCount == 0)
                                btnAddRecord_Click1(sender, e);
                            objDbCrnote.SuppId = General.Retrieve_Id("Select SuppId from Supplier where SuppName = '" + cmbVend.Text + "' ");
                            objDbCrnote.DcId = General.Retrieve_Id("select DcId from DcSubConIncoming where SuppId = " + objDbCrnote.SuppId + " and DcNo = '"+ cmbInv.Text+"' ");
                            objDbCrnote.Laod_GridDetails1(ItemId, ItemCode);
                        }
                        break;
                    case "MFG":
                        objDbCrnote.CustId = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                        if (rdbCrDb.Checked == true)
                        {
                            if (cmbVend.Text == "")
                            {
                                MessageBox.Show(Form.ActiveForm, "Please select Customer...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                cmbVend.Focus();
                            }
                            if (dGridDetails.RowCount == 0)
                                btnAddRecord_Click(sender, e);
                        }
                        if (rdbRej.Checked == true)
                        {
                            if (cmbInv.Text == "")
                            {
                                MessageBox.Show(Form.ActiveForm, "Please select DC No...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                cmbInv.Focus();
                            }
                            if (dGridDetails.RowCount == 0)
                                btnAddRecord_Click1(sender, e);
                            objDbCrnote.CustId = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                            objDbCrnote.DcInvId = General.Retrieve_Id("select DcInvId from DcInv where CustId = " + objDbCrnote.CustId + " and DcNo = '" + cmbInv.Text + "' ");
                            objDbCrnote.Laod_GridDetails1(ItemId, ItemCode);
                        }
                        break;
                    case "LAB":
                        objDbCrnote.CustId = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                        if (rdbCrDb.Checked == true)
                        {
                            if (cmbVend.Text == "")
                            {
                                MessageBox.Show(Form.ActiveForm, "Please select Customer...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                cmbVend.Focus();
                            }
                            if (dGridDetails.RowCount == 0)
                                btnAddRecord_Click(sender, e);
                        }
                        if (rdbRej.Checked == true)
                        {
                            if (cmbInv.Text == "")
                            {
                                MessageBox.Show(Form.ActiveForm, "Please select DC No...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                cmbInv.Focus();
                            }
                            if (dGridDetails.RowCount == 0)
                                btnAddRecord_Click1(sender, e);
                            objDbCrnote.CustId = General.Retrieve_Id("Select CustId from Customer where CustName = '" + cmbVend.Text + "' ");
                            objDbCrnote.DcId = General.Retrieve_Id("select DcId from DcOutgoingInv where CustId = " + objDbCrnote.CustId + " and DcNo = '" + cmbInv.Text + "' ");
                            objDbCrnote.Laod_GridDetails1(ItemId, ItemCode);
                        }
                        break;
                }
            }

            private void cmbInv_Click(object sender, EventArgs e)
            {
                clsDbCrnote objDbCrnote = new clsDbCrnote();
                switch (Variabl.gdcRinvRpo)
                {
                    case "PURCH":
                        if (rdbRej.Checked == true)
                        {
                        }
                        break;
                    case "SC":
                        if (rdbRej.Checked == true)
                        {
                        }
                        break;
                }
            }

            private void cmbInv_SelectedValueChanged(object sender, EventArgs e)
            {
                
            }

            private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
            {
                if (e.KeyValue == 46)
                {
                    String row;
                    row = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value.ToString();
                    DataRow[] rows;
                    rows = DbCrGridDetails.Select("ItemCode = '" + row + "'");
                    foreach (DataRow r in rows)
                        DbCrGridDetails.Rows.Remove(r);
                }
            }

        
   
    }
}
