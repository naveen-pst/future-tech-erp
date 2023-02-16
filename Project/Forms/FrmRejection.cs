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
    public partial class FrmRejection : Form
    {
        DataTable RejRewGridTable = new DataTable();
         
         string PrepBy;
        public FrmRejection(string Vendor)
        {
            InitializeComponent();
            PrepBy = Vendor;
        }

        private void FrmRejection_Load(object sender, EventArgs e)
        {
            ClearFields();
            ViewFunction();

        }

        public void ClearFields()
        {
            try
            {
                txtRem.Text = "";
                chkInvAlter.Checked = false;
                RejRewGridTable = General.Clear_Grid("DcInvSub", "DcInvId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = RejRewGridTable;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void ViewFunction()
        {
            RejRewGridTable = General.Clear_Grid("DcInvSub", "DcInvId");
            dGridDetails.AutoGenerateColumns = false;
            dGridDetails.DataSource = RejRewGridTable;

            clsRejection objRejection = new clsRejection();
            clsVRejection objVRejection = new clsVRejection();
            lblId.Text = Variabl.gDcInvoiceID.ToString();

            if (chkInvAlter.Visible == true)
            {
                chkInvAlter.Enabled = true;
            }
            switch (Variabl.gdcRinvRpo)
            {
                case "MFG":
                   
                    if (General.Retrieve_Id("select sum(RejQty + RewQty) from DcInvsub where dcinvid=" + Convert.ToInt32(lblId.Text)) > 0)                  
                        btnSave.Text = "&Modify";                   
                    else                   
                        btnSave.Text = "&Save";                   
                    break;

                case "LAB":
                    if (General.Retrieve_Id("select sum(RejQty + RewQty) from DcOutgoingsubInv where dcid=" + Convert.ToInt32(lblId.Text)) > 0)
                        btnSave.Text = "&Modify";
                    else
                        btnSave.Text = "&Save";
                    break;

                case "SC":
                    if (General.Retrieve_Id("select sum(RejQty + RewQty) from DcSubConIncomingSub where dcid=" + Convert.ToInt32(lblId.Text)) > 0)
                        btnSave.Text = "&Modify";
                    else
                        btnSave.Text = "&Save";                   
                    break;

                case "PURCH":
                  lblHead.Text = "Rejection and Replacement Details";
                  lblHeadShd.Text = "Rejection and Replacement Details";
                  dGridDetails.Columns["RewQty"].HeaderText = "ReplQty";

                  if (General.Retrieve_Id("select sum(RejQty + RewQty) from PurchaseSub where InvId=" + Convert.ToInt32(lblId.Text)) > 0)
                        btnSave.Text = "&Modify";
                    else
                        btnSave.Text = "&Save";

                    if (General.Chk_Rec_Exist("SELECT count(*) FROM StoreAddSub WHERE  BalQty <> Qty AND id=(select stnid from purchase where InvId=" + Convert.ToInt32(lblId.Text) + ")") == true)
                        btnSave.Enabled = false;
                    break;
            }

            objVRejection = objRejection.GetRejection(Variabl.gDcInvoiceID);

            lblFromToWhom.Text = objVRejection.FromToWhom.ToString();
            lblDcNo.Text = objVRejection.DcNo.ToString();
            txtRem.Text = objVRejection.Rem.ToString();
            if (objVRejection.InvAlter == true)
                chkInvAlter.Checked = true;
            else
                chkInvAlter.Checked = false;

            if (objVRejection.InvAlter == true)
            {
                chkInvAlter.Visible = true;
                if (!string.IsNullOrEmpty(objVRejection.InvNo))
                    chkInvAlter.Enabled = false;
                else if (string.IsNullOrEmpty(objVRejection.InvNo))
                    chkInvAlter.Visible = true;
                else
                    chkInvAlter.Visible = false;
            }


            RejRewGridTable = objRejection.GetGridRejection(Convert.ToInt32(lblId.Text));
            dGridDetails.DataSource = RejRewGridTable;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            funSave();
        }

        private bool isvalid()
        {
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                if (Convert.ToInt32(dGridDetails.Rows[i].Cells["Qty"].Value) < (Convert.ToInt32(dGridDetails.Rows[i].Cells["RejQty"].Value) + Convert.ToInt32(dGridDetails.Rows[i].Cells["RewQty"].Value)))
                {
                    if (Variabl.gdcRinvRpo != "PURCH")
                    {
                        MessageBox.Show(Form.ActiveForm, " At Row " + i + "  :  Rejected Qty + Rework Qty should not be  greater than " + dGridDetails.Rows[i].Cells["Qty"].Value, "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    }
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, " At Row " + i + "  :  Rejected Qty + Replacement Qty should not be  greater than " + dGridDetails.Rows[i].Cells["Qty"].Value, "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    }
                    return false;
                }
            }
            return true;
        }

        private void funSave()
        {
            try
            {
                clsRejection objRejection = new clsRejection();
                clsVRejection objVRejection = new clsVRejection();

                if (isvalid())
                {
                    objVRejection.Rem = txtRem.Text;
                    if (chkInvAlter.Checked == true)
                        objVRejection.InvAlter = true;
                    else
                        objVRejection.InvAlter = false;

                    objVRejection.FromToWhom = lblFromToWhom.Text;
                    objVRejection.DcNo = lblDcNo.Text;

                    getGvDetailsIntoTable();//// To Load GridDetails to Tmp Table

                    DialogResult res;
                    if (btnSave.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (objRejection.SaveRejection(objVRejection) == true)
                        {
                            objRejection.SaveGridRejection(RejRewGridTable, PrepBy);
                            
                            btnSave.Text = "&Update";
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                        }

                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void getGvDetailsIntoTable()
        {
            try
            {
                clsRejection objRejection = new clsRejection();
                DataTable Table = new DataTable();
                bool IsReTrkRej = false;
                Int32 IdCustRVend;
                string tmpPONo;
                int tmpPOId;
                int x = dGridDetails.Rows.Count;
                switch (Variabl.gdcRinvRpo)
                {
                    case "MFG":
                        IdCustRVend = General.Retrieve_Id("select custid from DcInv where dcinvid=" + Variabl.gDcInvoiceID);
                        tmpPONo = General.Retrieve_Name("select pono from DcInv where dcInvid=" + Variabl.gDcInvoiceID);
                        tmpPOId = General.Retrieve_Id("select POid from MfgPO where pono='" + tmpPONo.Replace("'", "''") + "' and custid=" + IdCustRVend);
                        if (tmpPOId != 0)
                        {
                            IsReTrkRej = (General.Chk_Rec_Exist("select Count(*) from MfgPO where poid=" + tmpPOId + " and ReTrkRej=true") == true) ? true : false;
                        }
                        for (int i = 0; i < x; i++)
                        {
                            if (IsReTrkRej)
                            {
                                Table = General.Get_DBRec_Details("select * from DcInvsub where dcinvid=" + Variabl.gDcInvoiceID + " And ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + " order by slno");
                                if (Table.Rows.Count != 0)
                                {
                                    decimal tot1 = Convert.ToDecimal(Table.Rows[0]["Qty"]) - Convert.ToDecimal(Table.Rows[0]["RejQty"]) - Convert.ToDecimal(Table.Rows[0]["RewQty"]);
                                    decimal tot = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) - Convert.ToDecimal(dGridDetails.Rows[i].Cells["RejQty"].Value) - Convert.ToDecimal(dGridDetails.Rows[i].Cells["RewQty"].Value);
                                    General.Insert_Update_Delete("update MfgPOsub set qtyTosend = QtyToSend + " + tot1 + " where ItemId=" + Table.Rows[0]["ItemId"] + " and POId = " + tmpPOId);
                                    General.Insert_Update_Delete("update MfgPOsub set qtyTosend = QtyToSend - (" + tot + ") where ItemId=" + Table.Rows[0]["ItemId"] + " and POId = " + tmpPOId);
                                }
                            }
                            RejRewGridTable.Rows[i]["RejQty"] = dGridDetails.Rows[i].Cells["RejQty"].Value;
                            RejRewGridTable.Rows[i]["RewQty"] = dGridDetails.Rows[i].Cells["RewQty"].Value;
                            RejRewGridTable.Rows[i]["RejRowRem"] = dGridDetails.Rows[i].Cells["RejRowRem"].Value;
                        }
                        if (IsReTrkRej)
                        {
                            if (General.Retrieve_Id("select sum(QtyToSend) from MfgPOSub where POId=" + tmpPOId) > 0)
                                General.Insert_Update_Delete("update MfgPO set POTally=false where POId=" + tmpPOId);
                            else
                                General.Insert_Update_Delete("update MfgPO set POTally=true where POId=" + tmpPOId);
                        }
                        break;

                    case "LAB":
                        IdCustRVend = General.Retrieve_Id("select CustId from DcOutgoingInv where DcId=" + Variabl.gDcInvoiceID);
                        tmpPONo = General.Retrieve_Name("select PoNo from DcOutgoingInv where DcId=" + Variabl.gDcInvoiceID);
                        tmpPOId = General.Retrieve_Id("select POId from LabPO where PoNo='" + tmpPONo.Replace("'", "''") + "' and custid=" + IdCustRVend);
                        if (tmpPOId != 0)
                        {
                            IsReTrkRej = (General.Chk_Rec_Exist("select Count(*) from LabPO where PoId=" + tmpPOId + " and ReTrkRej=true") == true) ? true : false;
                        }
                        for (int i = 0; i < x; i++)
                        {
                            if (IsReTrkRej)
                            {
                                Table = General.Get_DBRec_Details("select * from DcOutgoingsubInv where DcId=" + Variabl.gDcInvoiceID + " And ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + " order by slno");
                                if (Table.Rows.Count != 0)
                                {
                                    decimal tot1 = Convert.ToDecimal(Table.Rows[0]["Qty"]) - Convert.ToDecimal(Table.Rows[0]["RejQty"]) - Convert.ToDecimal(Table.Rows[0]["RewQty"]);
                                    decimal tot = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) - Convert.ToDecimal(dGridDetails.Rows[i].Cells["RejQty"].Value) - Convert.ToDecimal(dGridDetails.Rows[i].Cells["RewQty"].Value);

                                    General.Insert_Update_Delete("update LabPOSub set QtyToSend = QtyToSend + " + tot1 + " where ItemId=" + Table.Rows[0]["ItemId"] + " and POId = " + tmpPOId);
                                    General.Insert_Update_Delete("update LabPOSub set QtyToSend = QtyToSend - (" + tot + ") where ItemId=" + Table.Rows[0]["ItemId"] + " and POId = " + tmpPOId);

                                    General.Insert_Update_Delete("update LabPOSub set QtyToReci = QtyToReci + " + tot1 + " where ItemId=" + Table.Rows[0]["ItemId"] + " and POId = " + tmpPOId);
                                    General.Insert_Update_Delete("update LabPOSub set QtyToReci = QtyToReci - (" + tot + ") where ItemId=" + Table.Rows[0]["ItemId"] + " and POId = " + tmpPOId);
                                }
                            }
                            RejRewGridTable.Rows[i]["RejQty"] = dGridDetails.Rows[i].Cells["RejQty"].Value;
                            RejRewGridTable.Rows[i]["RewQty"] = dGridDetails.Rows[i].Cells["RewQty"].Value;
                            RejRewGridTable.Rows[i]["RejRowRem"] = dGridDetails.Rows[i].Cells["RejRowRem"].Value;
                        }
                        if (IsReTrkRej)
                        {
                            if (General.Retrieve_Id("select sum(QtyToSend) from LabPOSub where POId=" + tmpPOId) > 0)
                                General.Insert_Update_Delete("update LabPO set POTally=false,POTallyR=false where POId=" + tmpPOId);
                            else
                                General.Insert_Update_Delete("update LabPO set POTally=true,POTallyR=true where POId=" + tmpPOId);
                        }
                        break;

                    case "SC":
                        IdCustRVend = General.Retrieve_Id("select suppid from DcSubConIncoming where dcid=" + Variabl.gDcInvoiceID);
                        tmpPONo = General.Retrieve_Name("select pono from DcSubConIncoming where dcid=" + Variabl.gDcInvoiceID);
                        tmpPOId = General.Retrieve_Id("select POid from SubConPO where pono='" + tmpPONo.Replace("'", "''") + "' and suppid=" + IdCustRVend);

                        if (tmpPOId != 0)
                        {
                            IsReTrkRej = General.Chk_Rec_Exist("select Count(*) from SubConPO where poid=" + tmpPOId + " and ReTrkRej=true") == true ? true : false;
                        }

                        for (int i = 0; i < x; i++)
                        {
                            if (IsReTrkRej)
                            {
                                Table = General.Get_DBRec_Details("select * from DcSubconIncomingSub where dcid=" + Variabl.gDcInvoiceID + " And ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + " order by slno");
                                if (Table.Rows.Count != 0)
                                {
                                    General.Insert_Update_Delete("update SubConPOsub set qtyToReci = qtyToReci + (" + Convert.ToDecimal(Table.Rows[0]["Qty"]) + " - " + Convert.ToDecimal(Table.Rows[0]["RejQty"]) + " - " + Convert.ToDecimal(Table.Rows[0]["RewQty"]) + ") where ItemId=" + Table.Rows[0]["ItemId"] + " and POId = " + tmpPOId);


                                    General.Insert_Update_Delete("update SubConPOsub set qtyToReci = qtyToReci - (" + Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) + " - " + Convert.ToDecimal(dGridDetails.Rows[i].Cells["RejQty"].Value) + " - " + Convert.ToDecimal(dGridDetails.Rows[i].Cells["RewQty"].Value) + ") where ItemId=" + Table.Rows[0]["ItemId"] + " and POId = " + tmpPOId);


                                    General.Insert_Update_Delete("update SubConPOsub set qtyToSend = qtyToSend + (" + Convert.ToDecimal(Table.Rows[0]["Qty"]) + " - " + Convert.ToDecimal(Table.Rows[0]["RejQty"]) + " - " + Convert.ToDecimal(Table.Rows[0]["RewQty"]) + ") where ItemId=" + Table.Rows[0]["ItemId"] + " and POId = " + tmpPOId);


                                    General.Insert_Update_Delete("update SubConPOsub set qtyToSend = qtyToSend - (" + Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) + " - " + Convert.ToDecimal(dGridDetails.Rows[i].Cells["RejQty"].Value) + " - " + Convert.ToDecimal(dGridDetails.Rows[i].Cells["RewQty"].Value) + ") where ItemId=" + Table.Rows[0]["ItemId"] + " and POId = " + tmpPOId);
                                }
                            }
                            RejRewGridTable.Rows[i]["RejQty"] = dGridDetails.Rows[i].Cells["RejQty"].Value;
                            RejRewGridTable.Rows[i]["RewQty"] = dGridDetails.Rows[i].Cells["RewQty"].Value;
                            RejRewGridTable.Rows[i]["RejRowRem"] = dGridDetails.Rows[i].Cells["RejRowRem"].Value;
                        }

                        if (IsReTrkRej)
                        {
                            if (General.Retrieve_Id("select sum(QtyToReci) from SubConPOsub where POId=" + tmpPOId) > 0)
                                General.Insert_Update_Delete("update SubConPO set POTally=false,POTallyR=false where POId=" + tmpPOId);
                            else
                                General.Insert_Update_Delete("update SubConPO set POTally=true,POTallyR=true where POId=" + tmpPOId);
                        }
                        break;

                    case "PURCH":
                        IdCustRVend = General.Retrieve_Id("select VendId from Purchase where InvId=" + Variabl.gDcInvoiceID);
                        tmpPONo = General.Retrieve_Name("select PoNo from Purchase where InvId=" + Variabl.gDcInvoiceID);
                        tmpPOId = General.Retrieve_Id("select POId from PurchPO where PoNo='" + tmpPONo.Replace("'", "''") + "' and VendId=" + IdCustRVend);

                        if (tmpPOId != 0)
                        {
                            IsReTrkRej = General.Chk_Rec_Exist("select Count(*) from PurchPO where poid=" + tmpPOId + " and ReTrkRej=true") == true ? true : false;
                        }

                        for (int i = 0; i < x; i++)
                        {
                            Table = General.Get_DBRec_Details("select * from PurchaseSub where InvId=" + Variabl.gDcInvoiceID + " order by slno");
                            if (Table.Rows.Count > 0)
                            {

                                if (IsReTrkRej)
                                    General.Insert_Update_Delete("update PurchPOsub set QtyToReci = QtyToReci + (" + Convert.ToDecimal(Table.Rows[0]["Qty"]) + " -  " + Convert.ToDecimal(Table.Rows[0]["RejQty"]) + " - " + Convert.ToDecimal(Table.Rows[0]["RewQty"]) + ") where ItemId=" + Table.Rows[0]["ItemId"] + " and POId = " + tmpPOId);

                                General.Insert_Update_Delete("update PurchPOsub set qtyToreci = qtyToreci - (" + Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) + " - " + Convert.ToDecimal(dGridDetails.Rows[i].Cells["RejQty"].Value) + " -  " + Convert.ToDecimal(dGridDetails.Rows[i].Cells["RewQty"].Value) + ") where ItemId=" + Table.Rows[0]["ItemId"] + " and POId = " + tmpPOId);
                            }

                            RejRewGridTable.Rows[i]["RejQty"] = dGridDetails.Rows[i].Cells["RejQty"].Value;
                            RejRewGridTable.Rows[i]["RewQty"] = dGridDetails.Rows[i].Cells["RewQty"].Value;
                            RejRewGridTable.Rows[i]["RejRowRem"] = dGridDetails.Rows[i].Cells["RejRowRem"].Value;
                        }

                        if (IsReTrkRej)
                        {
                            if (General.Retrieve_Id("select sum(QtyToReci) from PurchPOSub where POId=" + tmpPOId) > 0)
                                General.Insert_Update_Delete("update PurchPO set POTally=false where POId=" + tmpPOId);
                            else
                                General.Insert_Update_Delete("update PurchPO set POTally=true where POId=" + tmpPOId);
                        }

                        //General.Insert_Update_Delete("update purchase set InvAsPerRej=" + (chkInvAlter.Checked == false ? false : true) + ",rejrem='" + txtRem.Text.Replace("'", "''") + " where  InvId=" + Variabl.gDcInvoiceID);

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

        private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            dGridDetails.CurrentCell.Style.BackColor = Color.SkyBlue;
        }

        private void dGridDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyValue == 46)
            {
                String row;
                row = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString();
                DataRow[] rows;
                rows = RejRewGridTable.Select("SlNo = '" + row + "'");
                foreach (DataRow r in rows)
                    RejRewGridTable.Rows.Remove(r);
            }
        }








    }
}
