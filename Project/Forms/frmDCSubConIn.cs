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
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class frmDCSubConIn : Form
    {
        bool new_flag;
        bool key_used;
        bool redStock;

        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;

        String sysGenDCs = "";
        String sysGenJO = "";
        String sysGenJOItemWise;
        String sysGenDCsItemWise;
        String sysGenDCDatesItemWise;

        DataTable SubConDCInGridDetails = new DataTable();
        frmDCSubConInGridDetails chFrmDCSubConInGridDetails = new frmDCSubConInGridDetails();
        
        public frmDCSubConIn()
        {
            InitializeComponent();
        }

        private enum Enum_SetFormState
        {
            eReset = 0,
            eAdd = 1,
            eSave = 2,
            eEdit = 3,
            eUpdate = 4,
            eBrows = 5,
            eLoad = 6
        }

        public void SetFormState(int eFlag, int User_Value)
        {
            switch (eFlag)
            {
                case 0: //Clear  
                    if (User_Value != 4 && (User_Value != 1 || User_Value != 0))
                    {
                        btnAdd.Enabled = true;
                        btnAdd.Text = "&Add";
                    }

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    btnPrintTaxInv.Enabled = false;
                    groupBox1.Enabled = false;

                    break;

                case 1: //Add
                    if (User_Value != 4 && (User_Value != 1 || User_Value != 0))
                    {
                        btnAdd.Enabled = true;
                        btnAdd.Text = "&Save";
                    }

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    btnPrintTaxInv.Enabled = false;
                    groupBox1.Enabled = true;
                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    btnPrintTaxInv.Enabled = true;
                    groupBox1.Enabled = false;

                    break;

                case 3: //Edit
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Update";
                    }

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    btnPrintTaxInv.Enabled = false;
                    groupBox1.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    btnPrintTaxInv.Enabled = true;
                    groupBox1.Enabled = false;

                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";
                        btnPrintTaxInv.Enabled = true;
                    }
                    btnView.Enabled = false;
                    if (User_Value == 12 || User_Value == 4)
                    {
                        btnDelete.Enabled = true;
                    }
                    btnReset.Enabled = true;
                    groupBox1.Enabled = false;

                    break;

                case 6: //load
                    if (User_Value != 4)
                    {
                        if (User_Value == 1 || User_Value == 0)
                        {
                            btnAdd.Enabled = false;
                            btnAdd.Text = "&Add";
                        }
                        else
                        {
                            btnAdd.Enabled = true;
                            btnAdd.Text = "&Add";
                        }
                    }

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    btnPrintTaxInv.Enabled = false;
                    groupBox1.Enabled = false;

                    break;
            }
        }

        private void FrmDCSubConIn_Load(object sender, EventArgs e)
        {
            new_flag = false;
            key_used = false;
            User_Value = General.Retrieve_Id("select mnuDcSubConIn from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmDCSubConIn'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
        }

        public void ClearFields()
        {
            try
            {

                General.ClearControls(this);
                SubConDCInGridDetails = General.Clear_Grid("DcSubConIncomingSub", "DcId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = SubConDCInGridDetails;
                General.ClearControls(this);
                txtDCNo.Text = "";
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Add")
            {
                funAdd();
            }
            else
            {
                funSave();
            }
        }

        private void funAdd()
        {
            //unfreeze_controls(true);
            new_flag = true;

            ClearFields();
            LoadDefaults();
           

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));

            txtDcId.Text = General.Get_New_Id("DcSubConIncoming", "DcId");           

            cmbVendor.Focus();
        }

        public void LoadDefaults()
        {
            General.Load_Combo(cmbVendor, ("select * from vendor where VendId in (select max(VendId) as VendId from DcSubConOutgoing,DcSubConOutgoingSub where balQty>0 And DcSubConOutgoingSub.DcId=DcSubConOutgoing.Dcid group by VendId)"));
            General.Load_Combo(cmbAddToStore, "select * from stores order by StoreName");
            General.Load_Combo1(cmbTransport, "Select distinct(Transport) from DcSubConOutgoing where  Transport<>'' ");
            General.Load_Combo1(cmbVehicleNo, "Select distinct(VehicleNo) from DcSubConOutgoing where  VehicleNo<>'' ");
            General.Load_Combo1(cmbTransfrom, "Select distinct(TransFrom) from DcSubConOutgoing where  TransFrom<>'' ");
            General.Load_Combo1(CmbTransTo, "Select distinct(TransTo) from DcSubConOutgoing where  TransTo<>'' ");

            cmbVendor.SelectedIndex = -1;
            cmbPONo.SelectedIndex = -1;
            cmbRefDCno.SelectedIndex = -1;
            cmbVehicleNo.Text = "";
            cmbTransfrom.Text = "";
            CmbTransTo.Text = "";
            txtDCNo.Text = "";
            txtRemarks.Text = "";
            cmbAddToStore.SelectedValue = 6;

        }

       

        private void cmbSupp_SelectionChangeCommitted(object sender, EventArgs e)
        {
            clsDCSubConIn objDCSubConIn = new clsDCSubConIn();
            clsVDCSubConIn objVDCSubConIn = new clsVDCSubConIn();
            DataRowView row = (DataRowView)cmbVendor.SelectedItem;
            string VendName = row["VendName"].ToString();
            cmbVendor.Text = VendName;
            if (cmbVendor.Text != "" && cmbVendor.Text != "System.Data.DataRowView")
            {
                objDCSubConIn.GetVendorDetails(cmbVendor, cmbPONo, cmbRefDCno, new_flag);
                objDCSubConIn.GetDCDetails(Convert.ToInt32(cmbVendor.SelectedValue), cmbPONo, cmbRefDCno, new_flag);
                //SubConDCInGridDetails = General.Clear_Grid("DcSubConIncoming", "DcId");
                //dGridDetails.DataSource = SubConDCInGridDetails;
                cmbPONo.SelectedIndex = -1;
                //btnAddRecord.Enabled = true;
            }
        }

        private void cmbPONo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            clsDCSubConIn objDCSubConIn = new clsDCSubConIn();
            DataRowView row = (DataRowView)cmbPONo.SelectedItem;
            string PONo = row["PONo"].ToString();
            cmbPONo.Text = PONo;
            //SubConDCInGridDetails = General.Clear_Grid("DcSubConIncomingSub", "DcId");
            //dGridDetails.DataSource = SubConDCInGridDetails;
            cmbRefDCno.SelectedIndex = -1;
            if (cmbPONo.SelectedIndex != -1 && cmbVendor.SelectedIndex != -1)
            {
                dtpPODate.Value = Convert.ToDateTime(General.Retrieve_Name("select PODate from SubConPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and  VendId=" + Convert.ToInt32(cmbVendor.SelectedValue)));
            }
           // objDCSubConIn.GetDCDetails(Convert.ToInt32(cmbSupp.SelectedValue), cmbPONo, cmbRefDCno, new_flag);

            General.Load_Combo(cmbRefDCno, "Select DcId,DCno  from DCSubconOutgoing where DCtally=false and VendId=" + cmbVendor.SelectedValue + " and POId ='" + cmbPONo.SelectedValue + "'"); //cmbPONo.Text.Replace("'", "''")

           // General.Load_Combo("Select * from");
        }

        private void cmbRefDCno_SelectionChangeCommitted(object sender, EventArgs e)
        {
            dGridDetails.DataSource = SubConDCInGridDetails;
            DataRowView row = (DataRowView)cmbRefDCno.SelectedItem;
            string dcno = row["dcno"].ToString();
            cmbRefDCno.Text = dcno;
            //cmbRefDCno.SelectedIndex = -1;
            if (General.Chk_Rec_Exist("select * from Vendor where VendName='" + cmbVendor.Text.Replace("'", "''") + "'") == true)
            {
                //INSTANT C# TODO TASK: The 'On Error Resume Next' statement is not converted by Instant C#:
                dtpRefDcDate.Value = Convert.ToDateTime(General.Retrieve_Name("select DcDate from DcSubConOutgoing where POId='" + cmbPONo.SelectedValue + "' and  VendId=" + Convert.ToInt32(cmbVendor.SelectedValue)));
                //dtpRefDcDate.Value = Convert.ToDateTime(General.Retrieve_Name("select dcdate from DcSubConOutgoing where dcno='" + dcno.Trim(' ').ToString().Replace("'", "''") + "' and VendId = (select VendId from vendor where VendName='" + cmbVendor.Text.ToString().Replace("'", "''") + "')"));
            }
            //General.Get_DBRec_BindGrid(dGridDetails, "Select Distinct DCS.POId as PoId,DCS.DcId as DcId,DCS.ItemId as ItemId, 0 as DNQty ,0 as QtyLeft,DCS.QtyOut as POBalQty ,DCS.Rate as Rate ,DCS.Amount as Amount,0 as QtyRecd,DCS.RouteCardNo as RouteCardNo,0 as QtyToStock,DCS.QtyOut as POQty from dcsubconoutgoing DC ,dcsubconoutgoingsub DCS where DCS.DcId=DC.DcId and DCS.POId=DC.POId and DC.DcNo= " + cmbRefDCno.Text + "");
           //for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            //{
                //dGridDetails.Rows[i].Cells["Selected"].Value = false;
                //dGridDetails.Rows[i].Cells["InvId"].Value = (txtInvId.Text).ToString();
                //dGridDetails.Rows[i].Cells["GRNNo"].Value = (txtGRNNo.Text).ToString();
                //dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                //dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                //dGridDetails.Rows[i].Cells["RouteCardNo"].Value = General.Retrieve_Name("select PPS.RouteCardNo from productionplanningsub PPS,productionplanning PP where PP.RefItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value + " and PPS.RCPId = PP.RCPId ");
            //}
        }

        private void dGridDetails_Click(object sender, EventArgs e)
        {
            //if (dGridDetails.RowCount == 0)
            //    btnAddRecord_Click(sender, e);
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            clsDCSubConIn objDCSubConIn = new clsDCSubConIn();
            clsVDCSubConIn objVDCSubConIn = new clsVDCSubConIn();
            //clsMfgPO objMfgPO = new clsMfgPO();
            if (cmbVendor.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select From Supplier...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                cmbVendor.Focus();
            }
            if (cmbPONo.Items.Count > 0 && cmbPONo.SelectedIndex == -1)
            {
                MessageBox.Show(Form.ActiveForm, "Please select  a PONo from the List...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                cmbPONo.Focus();
            }
            else
            {
                if (CheckblankRow() == false)
                {
                    DataRow dRow;
                    dRow = SubConDCInGridDetails.NewRow();
                                        
                    dRow["DcId"] = txtDcId.Text.Trim();
                    //dRow["ItemCode"] = "";
                    //dRow["ItemName"] = "";
                    //dRow["UOM"] = "";
                    dRow["ItemID"] = 0;
                    dRow["Qty"] = 0;
                    //dRow["UOM"] = "";
                    dRow["DcRowRem"] = "";
                    SubConDCInGridDetails.Rows.Add(dRow);
                    dGridDetails.DataSource = SubConDCInGridDetails;
                    dGridAddSlno();
                }
                objDCSubConIn.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbVendor.SelectedValue));
                Laod_GridDetails();
            }
        }

        private void  Laod_GridDetails()
        {
            long Suppo = 0;
            if (cmbVendor.SelectedIndex == -1)
            {
                Suppo = General.Retrieve_Id("Select VendName from vendor where VendName='" + cmbVendor.Text.Replace("'", "''") + "'");
                if (Suppo == 0)
                {
                    return;
                }
            }
            else
            {
                Suppo = Convert.ToInt32(cmbVendor.SelectedValue);
            }
            if (btnAdd.Enabled == true)
            {
                //if (General.Chk_Rec_Exist("Select Count(*) from SubConPO where potally=false and SuppId=" + Suppo) == false)
                //{
                //    //PO = false;
                //    if (cmbRefDCno.SelectedIndex == -1)
                //        General.Load_GridCombo(ItemCode, "select * from Item where ItemId in (select Distinct(ItemId) from DcSubConOutgoingsub where DcId in (select DcId from DcSubConOutgoing where SuppId=" + Suppo + " and DcTally=false) and BalQty >0 )");
                //    else
                //        General.Load_GridCombo(ItemCode, "select * from Item where ItemId in (select Distinct(ItemId) from DcSubConOutgoingsub where DcId = (select DcId from DcSubConOutgoing where SuppId=" + Suppo + " and dcNo='" + cmbRefDCno.Text.Replace("'", "''") + "') and BalQty >0)");
                //}
                //else
                {
                    //PO = true;
                    if (cmbPONo.SelectedIndex == -1 && !string.IsNullOrEmpty(cmbPONo.Text.Trim(' ')))
                    {
                        MessageBox.Show(Form.ActiveForm, "check 'CUSTOMER P.O. NO' i.e Purchase Order ...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        if (cmbPONo.Enabled)
                        {
                            cmbPONo.Focus();
                        }
                        return;
                    }
                    //if (cmbRefDCno.SelectedIndex == -1)
                    //{
                    //    General.Load_GridCombo(ItemCode, "select * from Item where ItemId in (select Distinct(ItemId) from SubConPoSub where poid in (select poid from SubConPo where SuppId=" + Suppo + " and PoTally=false and poNo='" + cmbPONo.Text.Replace("'", "''") + "')  and QtyToReci>0 and ItmCancl=false)");
                    //}
                    //else
                    //{
                    //    General.Load_GridCombo(ItemCode, "select * from Item where ItemId in (select Distinct(ItemId) from DcSubConOutgoingsub where DcId = (select DcId from DcSubConOutgoing where SuppId=" + Suppo + " and dcNo='" + cmbRefDCno.Text.Replace("'", "''") + "' and poNo='" + cmbPONo.Text.Replace("'", "''") + "') and BalQty >0)");
                    //}
                }
            }
            //else //if cmdmodify.enabled then
            //{
            //    if (General.Chk_Rec_Exist("Select count(*) from SubConPO where  SuppId=" + Suppo) == false)
            //    {
            //        //PO = false;
            //        if (cmbRefDCno.SelectedIndex == -1)
            //        {
            //            General.Load_GridCombo(ItemCode, "select * from Item where ItemId in(select Distinct(ItemId) from DcSubConOutgoingsub where DcId in (select DcId from DcSubConOutgoing where SuppId=" + Suppo + ") and BalQty >0)");
            //        }
            //        else
            //        {
            //            General.Load_GridCombo(ItemCode, "select * from Item where ItemId in(select Distinct(ItemId) from DcSubConOutgoingsub where DcId = (select DcId from DcSubConOutgoing where SuppId=" + Suppo + " and dcNo='" + cmbRefDCno.Text.Replace("'", "''") + "') and BalQty >0)");
            //        }
            //    }
            //    else
            //    {
            //        //PO = true;
            //        if (cmbRefDCno.SelectedIndex == -1)
            //        {
            //            General.Load_GridCombo(ItemCode, "select * from Item where ItemId in (select Distinct(ItemId) from SubConPoSub where poid in (select poid from SubConPo where SuppId=" + Suppo + " and PoTally=false and poNo='" + cmbPONo.Text.Replace("'", "''") + "')  and QtyToReci>0 and ItmCancl=false)");
            //        }
            //        else
            //        {
            //            General.Load_GridCombo(ItemCode, "select * from Item where ItemId in (select Distinct(ItemId) from DcSubConOutgoingsub where DcId = (select DcId from DcSubConOutgoing where SuppId=" + Suppo + " and dcNo='" + cmbRefDCno.Text.Replace("'", "''") + "' and poNo='" + cmbPONo.Text.Replace("'", "''") + "'))");
            //        }
            //    }
            //}
            ////General.Load_GridCombo1(ItemName, "select ItemName from Item where Hide=false Order by ItemCode");
            ////General.Load_GridCombo1(UOM, "select MeasureUnit from Item  where Hide=false order by ItemCode");
            //if (ItemCode.Items.Count == 0)
            //    General.Load_GridCombo(ItemCode, "select * from Item  where Hide=false order by ItemCode");
        }

        public bool CheckblankRow()
        {
            bool res = false;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {

                if (tGVRow.Cells["ItemId"].Value.ToString() == "0" || tGVRow.Cells["Qty"].Value.ToString() == "0" || tGVRow.Cells["UOM"].Value.ToString() == "")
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

        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells[0].Value = i.ToString();
            }
        }

        private void dGridDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dGridDetails.IsCurrentCellDirty)
            {
                dGridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dGridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            //clsDCSubConIn objDCSubConIn = new clsDCSubConIn();
            //if (e.Exception.Message == "DataGridViewComboBoxCell value is not valid.")
            //{
            //    for (int i = 0; i < dGridDetails.Rows.Count; i++)
            //    {
            //        string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
            //        DataTable table = new DataTable();
            //        table = objDCSubConIn.LoadDrwCodeDescriptionDetls(tItemId);

            //        if (table.Rows.Count > 0)
            //        {
            //            dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
            //            //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
            //            //dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
            //        }
            //    }
            //    e.ThrowException = false;
            //}
        }

        private void CheckKey(object sender, KeyPressEventArgs e)
        {
            if ( dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["ItemCode"] && dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["ItemName"])
                //dGridDetails.CurrentRow.Cells["DcRowRem"]
            {
                if (!char.IsControl(e.KeyChar)
                    && !char.IsDigit(e.KeyChar)
                    && e.KeyChar != '.')
                {
                    e.Handled = true;
                }
            }
        }

        private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["DNQty"])
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    e.Control.KeyPress += new KeyPressEventHandler(CheckKey);
                }
            }

            if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["ItemCode"].Index)
            {
                ComboBox combo = e.Control as ComboBox;

                if (combo == null)
                    return;

                combo.DropDownStyle = ComboBoxStyle.DropDown;

            }
        }

        private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                int iColumn = dGridDetails.CurrentCell.ColumnIndex;
                int iRow = dGridDetails.CurrentCell.RowIndex;
                int iRowCount = dGridDetails.Rows.Count;
                if (iColumn == dGridDetails.Columns["DcRowRem"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value) != 0)
                {
                    btnAddRecord_Click(sender, e);
                    if (dGridDetails.Rows.Count == iRowCount + 1)
                        dGridDetails.CurrentCell = dGridDetails["ItemCode", iRow + 1];
                }
                //else
                //{

                //    dGridDetails.CurrentCell = dGridDetails[iColumn + 1, iRow];
                //}

            }
        }

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dGridDetails.Columns["DNQty"].Index && e.RowIndex >= 0)
            {
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyRecd"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["DNQty"].Value.ToString();
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyToStock"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyRecd"].Value.ToString();

                double POBalQty = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value) - Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyToStock"].Value);
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = POBalQty.ToString();


            }
            if (e.ColumnIndex == dGridDetails.Columns["QtyRecd"].Index && e.RowIndex >= 0)
            {
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyToStock"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyRecd"].Value.ToString();
            }
            //try
            //{
            //    clsDCSubConIn objDCSubConIn = new clsDCSubConIn();
            //    clsVDCSubConIn objVDCSubConIn = new clsVDCSubConIn();

            //    int tItemId = 0;
            //    string tItemCode;
            //    if (e.ColumnIndex == dGridDetails.Columns["ItemCode"].Index && e.RowIndex >= 0)
            //    {
            //        tItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value);
            //        tItemCode = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();

            //        DataTable table = new DataTable();
            //        table = objDCSubConIn.LoadDescriptionDetls(tItemId, Convert.ToInt32(cmbPONo.SelectedValue));
            //        objDCSubConIn.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbSupp.SelectedValue));
            //        objVDCSubConIn = objDCSubConIn.Laod_GridDetails_ItemName_Change(tItemId, Convert.ToInt16(cmbSupp.SelectedValue), cmbPONo.Text, cmbRefDCno.Text, Convert.ToInt16(txtDcId.Text), redStock, btnEdit);
            //        if (table.Rows.Count > 0)
            //        {
            //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
            //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
            //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
            //            if (cmbPONo.Text != "")
            //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POId"].Value = table.Rows[0]["POId"].ToString();
            //            //tRate = Convert.ToDecimal(table.Rows[0]["Rate"].ToString());
            //        }

            //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = objVDCSubConIn.POBalQty;
            //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BalQty"].Value = objVDCSubConIn.DCBalQty;
            //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
            //        //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor = objVDcInvoice.CellColour;

            //        //added for old data retrival
            //        //If tmp = 0 Then
            //        //    msflex.TextMatrix(msflex.Row, 4) = ""
            //        //Else
            //        //    Call get_existing_data(tmp)
            //        //End If
            //    }
            //}
            //catch (Exception ee)
            //{
            //    MessageBox.Show(ee.Message);
            //}
            //dGridDetails_CurrentCellDirtyStateChanged(sender, new EventArgs());
        }

        private void dGridDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            dGridDetails_CurrentCellDirtyStateChanged(sender, new EventArgs());
            clsDCSubConIn objDCSubConIn = new clsDCSubConIn();
            clsVDCSubConIn objVDCSubConIn = new clsVDCSubConIn();
            int tItemId = 0;
            string tItemCode;
            decimal BalQtyToSend;
            decimal DCBalQtyToSend = 0;
            bool refDC;
            string tQuery = "";
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["DNQty"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["DNQty"].Value = 0;
            if (e.ColumnIndex == dGridDetails.Columns["DNQty"].Index && e.RowIndex >= 0)
            {
                tItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
                tItemCode = General.Retrieve_Name("select ItemCode from Item where ItemId=" + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value + " ");
                BalQtyToSend = General.Retrieve_Decimal("select sum(QtyToReci) from SubConPOsub where ItemId=" + tItemId + " and POId = (select POId from SubConPO where VendId=" + cmbVendor.SelectedValue + " and pono='" + cmbPONo.Text.Replace("'", "''") + "' and POTally=false)");
                

                objDCSubConIn.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbVendor.SelectedValue));
                if (btnEdit.Enabled == true)
                {
                    if (tItemId != 0)
                    {
                        if (General.Chk_Rec_Exist("select Count(*) from dcsubconoutgoing where VendId=" + cmbVendor.SelectedValue + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "'") == true)
                            refDC = true;
                        else
                            refDC = false;
                        if (objDCSubConIn.tIsPoAvail == false)
                        {
                            if (refDC == false)
                                DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" + tItemId + " and DcId in (select DcId from DcSubConOutgoing where VendId=" + cmbVendor.SelectedValue + " and DcTally=false )");
                            else
                                DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" + tItemId + " and DcId = (select DcId from DcSubConOutgoing where VendId=" + cmbVendor.SelectedValue + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "')");
                        }
                        else
                        {
                            if (refDC == false)
                                DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" + tItemId + " and DcId in (select DcId from DcSubConOutgoing where VendId=" + cmbVendor.SelectedValue + " and DcTally=false and PONo='" + cmbPONo.Text.Replace("'", "''") + "')");
                            else
                                DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" + tItemId + " and DcId = (select DcId from DcSubConOutgoing where VendId=" + cmbVendor.SelectedValue + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "' and PONo='" + cmbPONo.Text.Replace("'", "''") + "')");
                        }
                        if (btnEdit.Enabled == true)
                        {
                            if (General.Chk_Rec_Exist("select Count(*) from dcSubConOutgoing where VendId=" + cmbVendor.SelectedValue + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "'") == true)
                                tQuery = "select Qty  from DcsubconIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcsubconIncoming  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and VendId=" + cmbVendor.SelectedValue + " and Dcid=" + txtDcId.Text + " and RefDcNO='" + cmbRefDCno.Text.Replace("'", "''") + "')";
                            else
                                tQuery = "select Qty  from DcsubconIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcsubconIncoming  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and VendId=" + cmbVendor.SelectedValue + " and Dcid=" + txtDcId.Text + ")";
                        }
                        if (General.Chk_Rec_Exist(tQuery) == true)
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BalQty"].Value = DCBalQtyToSend + General.Retrieve_Decimal(tQuery);
                        //chng_cell_color 12, vbRed, True, 3
                        else
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BalQty"].Value = DCBalQtyToSend;
                        //chng_cell_color 12, &H0, False, 3
                    }
                    else
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BalQty"].Value = DCBalQtyToSend;
                    //chng_cell_color 12, &H0, False, 3
                }
                else
                {
                    objVDCSubConIn.DCBalQty = 0;
                }

                if (objDCSubConIn.tIsPoAvail == true)
                {
                    //msflex.Col = 12  //'this statement is used to avoid the following block to work repeatedly. using msflex.cellfontbold
                    //if (btnEdit.Enabled == true && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor == System.Drawing.Color.Red)
                    if (btnEdit.Enabled == true)
                    {
                        if (tItemId != 0)
                        {
                            if (General.Chk_Rec_Exist("select Count(*) from dcSubConOutgoing where VendId=" + cmbVendor.SelectedValue + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "'") == true)
                                tQuery = "select Qty  from DcsubconIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcsubconIncoming  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and VendId=" + cmbVendor.SelectedValue + " and Dcid=" + txtDcId.Text + " and RefDcNO='" + cmbRefDCno.Text.Replace("'", "''") + "')";
                            else
                                tQuery = "select Qty  from DcsubconIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcsubconIncoming  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and VendId=" + cmbVendor.SelectedValue + " and Dcid=" + txtDcId.Text + ")";
                        }
                        if (General.Chk_Rec_Exist(tQuery) == true)
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = BalQtyToSend + General.Retrieve_Decimal(tQuery);
                        //chng_cell_color 12, vbRed, True, 3
                        else
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = BalQtyToSend;
                    }
                    //msflex.Col = 5 'resetting col to 5 which was set to 6 above
                    if (Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["DNQty"].Value) > Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value))
                    {
                        MessageBox.Show(Form.ActiveForm, "Qty should not be greater than " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value, "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["DNQty"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value;
                    }
                }
            }
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["DNQty"])
            {
                ClassValidation.validFloat_Gridview_Validating(e);
            }

            dGridDetails.RefreshEdit();
        }

        public bool isvalid()
        {
            if (cmbVendor.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Select a Customer Name.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (cmbVendor.Enabled == true)
                    cmbVendor.Focus();
                return false;
            }
            else if (txtDCNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the DC Number .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (txtDCNo.Enabled == true)
                    txtDCNo.Focus();
                return false;
            }
            else if (cmbPONo.Items.Count > 0 && cmbPONo.SelectedIndex == -1 && btnAdd.Enabled == true)
            {
                MessageBox.Show(Form.ActiveForm, "You have to select a PO Number from the list.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                cmbPONo.Focus();

                return false;
            }
            else if (General.GridChk_Dupl_Item(dGridDetails, "ItemId") == false)
            {
                return false;
            }

            //else if (getValidForFlex() == false)
            //{
            //    return false;
            //}
            return true;
        }

        public bool getValidForFlex()
        {
            // foreach (DataRow dRow in DCInvoiceGridDetails.Rows)
            foreach (DataGridViewRow dRow in dGridDetails.Rows)
            {
                if (General.Chk_Rec_Exist("select Count(*) from Item where ItemCode='" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "'") == false)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Item does not exist ... Do you want to create?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    if (res == DialogResult.Yes)
                    {
                        int ItemId = Convert.ToInt16(General.Get_New_Id("Item", "ItemId"));
                        string tQuery = "INSERT INTO Item (ItemId,ItemCode,ItemName,CategoryCode,MeasureUnit,AltMeasureUnit) VALUES " +
                            "(" + ItemId + ",'" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "','" + dRow.Cells["ItemName"].FormattedValue.ToString().Replace("'", "''") + "','2','" + dRow.Cells["UOM"].FormattedValue + "','" + dRow.Cells["UOM"].FormattedValue + "')";
                        General.Execute_Query(tQuery);
                    }
                }
            }

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {

                if (tGVRow.Cells["ItemName"].Value.ToString() == null || tGVRow.Cells["ItemName"].Value.ToString() == "" || tGVRow.Cells["ItemName"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemName .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return false;
                }
                else if (tGVRow.Cells["ItemCode"].Value.ToString() == null || tGVRow.Cells["ItemCode"].Value.ToString() == "" || tGVRow.Cells["ItemCode"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemCode .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return false;
                }
                else if (tGVRow.Cells["UOM"].Value.ToString() == null || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["UOM"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the MeasureUnit .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return false;
                }
                else if (tGVRow.Cells["Qty"].Value.ToString() == "0" || Convert.ToInt16(tGVRow.Cells["Qty"].Value.ToString()) > Convert.ToInt16(tGVRow.Cells["BalQty"].Value.ToString()) && btnAdd.Enabled == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Qty should be greater than zero and less than" + Convert.ToInt16(tGVRow.Cells["BalQty"].Value.ToString()) + "", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return false;
                }
            }
            return true;
        }

        public bool check_For_Duplication()
        {
            bool tempcheck_For_Duplication = false;
            string strquery = null;
            int VendPO = 0;

            if (cmbVendor.SelectedIndex == -1) //during the record navigation ie display the index will be zero
            {
                VendPO = General.Retrieve_Id("Select VendId from vendor where VendName='" + cmbVendor.Text.Replace("'", "''") + "'");
            }
            else
            {
                VendPO = int.Parse(cmbVendor.SelectedValue.ToString());
            }

            if (new_flag == true)
            {
                                                                                                                       
                strquery = "select * from DcSubConIncoming where DcNo='" + txtDCNo.Text.Replace("'", "''") + "' and VendId=" + VendPO; //check with dcno & custname
            }
            else
            {
                strquery = "select * from DcSubConIncoming where DcNo='" + txtDCNo.Text.Replace("'", "''") + "' and VendId=" + VendPO + "  and DcId <>" + Convert.ToInt32(txtDcId.Text);
            }
            if (General.Chk_Rec_Exist(strquery) == true)
            {
                tempcheck_For_Duplication = true;
            }
            else
            {
                tempcheck_For_Duplication = false;
            }
            return tempcheck_For_Duplication;
        }

        private void funSave()
        {
            clsDCSubConIn objDCSubConIn = new clsDCSubConIn();
            clsVDCSubConIn objVDCSubConIn = new clsVDCSubConIn();
            try
            {
                bool ckh_Modi = true;
                if (btnEdit.Enabled == true)
                {
                    ckh_Modi = objDCSubConIn.chk_for_modi_or_Del(Convert.ToInt32(txtDcId.Text.Trim()), txtDCNo.Text.Trim(), "Modification",redStock);
                }

                if (ckh_Modi == true)
                {
                    if (isvalid() == true)
                    {
                        if (check_For_Duplication() == true)
                        //{
                        //    MessageBox.Show(Form.ActiveForm, "Invoice Number already exists...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        //    txtDCNo.Focus();
                        //    return;
                        //}
                        objVDCSubConIn.DcId = Convert.ToInt32(txtDcId.Text.ToString());
                        objVDCSubConIn.VendId = Convert.ToInt32(cmbVendor.SelectedValue);
                        objVDCSubConIn.DCNo = txtDCNo.Text.Trim();
                        objVDCSubConIn.DCDate = dtpDCDate.Value;
                        objVDCSubConIn.RefDcNo = cmbRefDCno.Text.Trim();
                        objVDCSubConIn.RefDcDate = dtpRefDcDate.Value;
                        objVDCSubConIn.PONo = cmbPONo.SelectedValue.ToString();
                        objVDCSubConIn.PODate = dtpPODate.Value;
                        objVDCSubConIn.Transport = cmbTransport.Text.Trim();
                        objVDCSubConIn.Vehicleno = cmbVehicleNo.Text.Trim();
                        objVDCSubConIn.Transfrom = cmbTransfrom.Text.Trim();
                        objVDCSubConIn.TransTo = CmbTransTo.Text.Trim();
                        objVDCSubConIn.Rem = txtRemarks.Text.Trim();
                        objVDCSubConIn.TmpStoreAddId = Convert.ToInt32(cmbAddToStore.SelectedValue);
                        if (chkReturnRM.Checked == true)
                            objVDCSubConIn.DCReturnRM = false;
                        else
                            objVDCSubConIn.DCReturnRM = false;

                        if (chkDCSigned.Checked == true)
                            objVDCSubConIn.DCSigned = false;
                        else
                            objVDCSubConIn.DCSigned = false;
                        objVDCSubConIn.CompanyId = Variabl.gCompanyId;
                        objVDCSubConIn.CreatedBy = Variabl.gUserId;
                        DialogResult res;
                        if (btnAdd.Text == "&Save")
                            res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                        else
                            res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                        if (res == DialogResult.Yes)
                        {
                            objVDCSubConIn.DcId = Convert.ToInt32(txtDcId.Text.Trim());
                            txtDcId.Text = objVDCSubConIn.DcId.ToString();
                            objDCSubConIn.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbVendor.SelectedValue));

                            if (new_flag == false)//if suppose user changes any customer name etc, SO updation first
                                objDCSubConIn.update_dele_with_SubconPO_SubconDCs(txtDcId.Text.Trim());


                            NoOfItems = SubConDCInGridDetails.Rows.Count;

                            if (objDCSubConIn.SaveDcSubConIn(objVDCSubConIn, NoOfItems, btnAdd) == true)
                            {

                                if (new_flag == false)   //'since NV may takes place in the changes the following code should not be disturbed  for modify status
                                    objDCSubConIn.Delete_Details_DcId_from_DB(redStock, Convert.ToInt32(txtDcId.Text.Trim()));

                                //getGvDetailsIntoTable();

                                objDCSubConIn.SaveGridDcSubConIn(SubConDCInGridDetails, txtDcId.Text.Trim());
                                //Update_DcRowRem();
                                chk_for_each_dcId_for_completion_of_work();
                                if (objDCSubConIn.tIsPoAvail == true)
                                    chk_for_each_POId_for_completion_of_work();
                                if (redStock == true)
                                    Create_stk_in_StoreAdd();// 'for updating the current qty in StoreAddSub table and create a Issue record in StoreIss table

                                new_flag = false;
                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );

                                SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));

                             ClearFields();
                            }
                            else
                            {
                                MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                            }
                        }
                    }
                }

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void Create_stk_in_StoreAdd()
        {
            long New_StoreAdd_Id = 0;
            long tmpStoreAddId = 0;
            clsDCSubConIn objDCSubConIn = new clsDCSubConIn();
            tmpStoreAddId = General.Retrieve_Id("select TmpStoreAddId from DcSubConIncoming where DcId=" + Convert.ToInt32(txtDcId.Text));
            if (new_flag == true || tmpStoreAddId != 0)
            {
                New_StoreAdd_Id = objDCSubConIn.Add_New_Rec_StoreAdd(dtpDCDate.Value, cmbVendor.Text);
                General.Insert_Update_Delete("update DcSubConIncoming set StoreAddId=" + New_StoreAdd_Id + " where DcId=" + Convert.ToInt32(txtDcId.Text));

                //to add the all the rows in this DC to StoreIssSub with the Latest new_storeIss_Id
                DataTable StoreAddTbl = General.Get_DBRec_Details("select * from StoreAddSub where ItemId =0");
                int x = dGridDetails.Rows.Count;
                DataRow dr;
                for (int i = 0; i < x; i++)
                {
                    dr = StoreAddTbl.NewRow();
                    StoreAddTbl.Rows.Add(dr);
                    StoreAddTbl.Rows[i]["Id"] = New_StoreAdd_Id;
                    StoreAddTbl.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    StoreAddTbl.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    StoreAddTbl.Rows[i]["catC"] = General.Retrieve_Id("select CategoryCode from Item where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + "");
                    StoreAddTbl.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    StoreAddTbl.Rows[i]["BalQty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    StoreAddTbl.Rows[i]["trak"] = "";
                }
                objDCSubConIn.Update_Stock_StoreAddSub(StoreAddTbl, txtDcId.Text.Trim());

            }
        }
        //        Private Sub Create_stk_in_StoreAdd(ByVal isPO As Boolean, ByVal POnum As String, ByVal suppid As Long)
        //'    NOTE:  stock : TS=1 ---> Production(StoreAdd)       Issue : TI=1 ---> Matl. Issue Note
        //'                   TS=2 ---> Purchase                      TI=2 ---> Sales
        //'                   TS=3 ---> SubCon In                     TI=3 ---> SubCon-Out
        //'                   TS=4 ---> Labour In                     TI=4 ---> Labour-Out
        //'           =================================
        //    Dim i As Integer
        //    Dim new_StoreAdd_Id As Long
        //    Dim t_recc As New ADODB.Recordset
        //    Dim tmpStoreAddId As Long
        //    Dim l_ItemId As Long
        //    Me.MousePointer = vbHourglass

        //    tmpStoreAddId = clsobj.Retrieve_Id("select tmpStoreAddId from DcSubConIncoming where dcid=" & Val(txtDcID))
        //    If new_flag = True Or tmpStoreAddId <> 0 Then
        //            new_StoreAdd_Id = add_New_rec_StoreAdd
        //            clsobj.update_rec ("update DcSubConIncoming set tmpStoreAddId=" & new_StoreAdd_Id & " where dcid=" & Val(txtDcID))

        //            'to add the all the rows in this DC to StoreIssSub with the Latest new_storeIss_Id
        //            clsobj.open_temp_rec ("select * from StoreAddSub")
        //               With clsobj.tmp_Rec
        //                    For i = 1 To msflex.Rows - 1
        //                        .AddNew
        //                        .Fields("Id") = new_StoreAdd_Id
        //                        .Fields("SlNo") = msflex.TextMatrix(i, 0)
        //                        l_ItemId = clsobj.Retrieve_Id("select ItemId from Item where ItemCode='" & Replace(Trim(msflex.TextMatrix(i, 2)), "'", "''") & "'")
        //                        .Fields("ItemId") = clsobj.Retrieve_Id("select ItemId from Item where ItemCode='" & Replace(Trim(msflex.TextMatrix(i, 2)), "'", "''") & "'")
        //                                '========HELPFUL for EndUser write this in Help===============
        //                                'the following qty also should be taken as BalQty for StoreAdd
        //                                'whether the rejection qty is there or not
        //                                'StoreAdd qty from this purchase bill will be always QTY-RejQty-RewQty
        //                                'because it is assumed, before taking into store  rejections are found
        //                                'so after rejections deductions from Bill Qty only taken for store
        //                                'SUPPOSE user takes all the qty to store and he wants to inspect at store and
        //                                'rejects from store, he has to use Material Issue Note for Rejecting the Material
        //                                'so Both way rejections can be carried out by the user
        //                                'SO REQUEST USER TO USE THE PURCHASE SCREEN ENTRY AND REJECTION ENTRY AT THE SAME TIME
        //                                'OR HE CAN ENTER ONLY PURCHASE BILLS AND REJECTIONS CAN BE MADE AT STORE END 'i.e he can reject the materials Using Material Issue Note
        //                                'see also Rejection form
        //                                'VERY IMPORTANT: The rows containing "NV" remarks is only for CASH purpose
        //                                'it will be accounted to store always, user has to re-enter the rejections in rejection screen

        //                                .Fields("Qty") = Val(msflex.TextMatrix(i, 5)) - Val(msflex.TextMatrix(i, 6))  'Val(msflex.TextMatrix(i, 4)) 'clsObj.Retrieve_Id("SELECT stkQTY from DcSubConIncomingsub where txtdcid=" & Val(txtdcid) & " and ItemId=" & t_recc.Fields("ItemId"))    'since rejection screen also using this function avoiding the screen value Val(msflex.TextMatrix(i, 3))  'msflex.TextMatrix(i, 3)
        //                                .Fields("balQty") = Val(msflex.TextMatrix(i, 5)) - Val(msflex.TextMatrix(i, 6)) 'Val(msflex.TextMatrix(i, 4)) 'clsObj.Retrieve_Id("SELECT stkQTY from DcSubConIncomingsub where txtdcid=" & Val(txtdcid) & " and ItemId=" & t_recc.Fields("ItemId"))    'since rejection screen also using this function avoiding the screen value Val(msflex.TextMatrix(i, 3)) 'msflex.TextMatrix(i, 3)

        //                                'NOTE above two lines is always taking the QTY and BALQTY as (DcSubConIncomingBill Qty - RejQty - RewQty)
        //                                .Fields("Rate") = GET_PREVIOUS_DATA(isPO, POnum, l_ItemId, suppid) 'clsobj.Retrieve_Id("select rate from Item where itemcode='" & Replace(Trim(msflex.TextMatrix(i, 1)), "'", "''") & "'")
        //                                '============================================
        //                                 .Fields("BatchNo") = msflex.TextMatrix(i, 10)
        //                        '.Fields("Rate") =
        //                        .Update
        //                    Next i
        //               End With
        //            clsobj.close_temp_rec
        //    End If
        //    '++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //    Me.MousePointer = vbDefault
        //End Sub
        public void chk_for_each_dcId_for_completion_of_work() //'finished the table names
        {
            try
            {
                DataTable Table = General.Get_DBRec_Details("select DcTally,DcId from DcSubConOutgoing where  DcTally=false");
                if (Table.Rows.Count != 0)
                {
                    foreach (DataRow dRow in Table.Rows)
                    {
                        DataTable Table1 = General.Get_DBRec_Details("select sum(BalQty) As BalQty from DcSubConOutgoingsub where DcId=" + dRow["DcId"] + "");
                        if (Table1.Rows.Count != 0)
                            if (Table1.Rows[0]["BalQty"].ToString() != null)
                                if (Convert.ToInt16(Table1.Rows[0]["BalQty"].ToString()) <= 0)
                                    General.Insert_Update_Delete("update DcSubConOutgoing set DcTally=True where DcTally=false And DcId=" + dRow["DcId"] + " ");
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
     

        public void chk_for_each_POId_for_completion_of_work() //'finished the table names
        {
            try
            {
                DataTable Table = General.Get_DBRec_Details("select sum(QtyToReci) as QtyToReci  from SubConPOSub where POId=(select POId from SubConPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and VendId=" + cmbVendor.SelectedValue + " )");
                if (Table.Rows.Count != 0)
                {
                    if (Table.Rows[0]["QtyToReci"].ToString() != null)
                        if (Convert.ToInt16(Table.Rows[0]["QtyToReci"].ToString()) <= 0)
                            General.Insert_Update_Delete("update SubConPO set POTally=True where POId=(select POId from SubConPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and VendId=" + cmbVendor.SelectedValue + " )");
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void Update_DcRowRem()
        {
            try
            {
                //========= The follg. code will be used for both save and modify status
                int i = 0;
                int x = dGridDetails.Rows.Count;
                //++++++++++++++++++++++++++++++++ Code to update if the total dc is REJECTED then INVOICE is  named as Nil
                for (i = 1; i < dGridDetails.Rows.Count; i++)
                {
                    //If clsobj.tmp_rec.Fields("dcrowRem") <> "NV" Then Exit For   'leave the corresponding dcid of dcsubconIncoming record as such
                    if (dGridDetails.Rows[i].Cells["DcRowRem"].Value.ToString().ToUpper().Trim(' ') != "NV") //leave the corresponding dcid of dcsubconIncoming record as such
                    {
                        break;
                    }
                }
                string InvNo = General.Retrieve_Name("select InvNo from DcSubConIncoming where dcId=" + Convert.ToInt32(txtDcId.Text));
                if (i == dGridDetails.Rows.Count) //update the corresponding dcid in dcsubconincoming table
                {
                    //clsobj.tmp_Rec.Fields("InvNo") = "Nil";

                    // General.Insert_Update_Delete("update DcOutgoingInv set InvNo = " + InvNoU + " where dcId=" + Convert.ToInt32(txtDcId.Text));
                }
                else if (btnEdit.Enabled == false || InvNo == "Nil")
                {
                    //clsobj.tmp_Rec.Fields("InvNo") = Null;
                    General.Insert_Update_Delete("update DcSubConIncoming set InvNo = Null where dcId=" + Convert.ToInt32(txtDcId.Text));
                }
                //+++++++++++++++++++++++++++++++++
                int a = 1;
                for (i = 0; i < x; i++)
                {
                    DataTable Table1 = General.Get_DBRec_Details("select DcRowRem from DcSubConIncomingSub where DcId=" + Convert.ToInt32(txtDcId.Text) + " and ItemId= " + dGridDetails.Rows[i].Cells["ItemId"].Value + "");
                    if (string.IsNullOrEmpty(Convert.ToString(dGridDetails.Rows[i].Cells["DcRowRem"].Value)))
                    {
                        SubConDCInGridDetails.Rows[i]["DcRowRem"] = dGridDetails.Rows[i].Cells["DcRowRem"].Value;
                    }
                    else if (dGridDetails.Rows[i].Cells["DcRowRem"].Value.ToString().ToUpper().Trim(' ') == "NV")
                    {
                        SubConDCInGridDetails.Rows[i]["DcRowRem"] = "NV";
                    }
                    else
                    {
                        SubConDCInGridDetails.Rows[i]["DcRowRem"] = dGridDetails.Rows[i].Cells["DcRowRem"].Value;
                    }

                    General.Insert_Update_Delete("update DcSubConIncomingSub set DcRowRem ='" + SubConDCInGridDetails.Rows[i]["DcRowRem"] + "' where DcId=" + Convert.ToInt32(txtDcId.Text) + " and ItemId= " + dGridDetails.Rows[i].Cells["ItemId"].Value + "");
                }

                //++++++++++++++++++++++++++++++++ Code to update if the total dc is REJECTED then INVOICE is  named as Nil
                for (i = 1; i < x; i++)
                {
                    //If clsobj.tmp_rec.Fields("dcrowRem") <> "NV" Then Exit For   'leave the corresponding dcid of dcsubconIncoming record as such
                    if (dGridDetails.Rows[i].Cells["DcRowRem"].Value.ToString().ToUpper().Trim(' ') == "NV") //leave the corresponding dcid of dcsubconIncoming record as such
                    {
                        break;
                    }
                }
                if (i == x) //update the corresponding dcid in dcsubconincoming table
                {
                    string Invno = " ";
                    //General.Insert_Update_Delete("update DcOutgoingInv set InvNo = " + Invno + " where dcId=" + Convert.ToInt32(txtDcId.Text));
                }
                else if (btnEdit.Enabled == false || General.Retrieve_Name("select InvNo from DcSubConIncoming where dcId=" + Convert.ToInt32(txtDcId.Text)) == "Nil")
                {
                    General.Insert_Update_Delete("update DcSubConIncoming set InvNo = Null where dcId=" + Convert.ToInt32(txtDcId.Text));
                }
                //+++++++++++++++++++++++++++++++++
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

       


        public void getGvDetailsIntoTable()
        {
            clsDCSubConIn objDCSubConIn = new clsDCSubConIn();
            try
            {
                string tmpdc;
                string tmpdcdate;
                string tmpJO;
                string IdsStr = "";
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                 
                    sysGenDCDatesItemWise = "";
                    sysGenJOItemWise = "";
                    IdsStr = "";
                    SubConDCInGridDetails.Rows[i]["DcId"] = txtDcId.Text.Trim().ToString();
                    SubConDCInGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    //DCInvoiceGridDetails.Rows[i]["POId"] = dGridDetails.Rows[i].Cells["POId"].Value;
                    //DCInvoiceGridDetails.Rows[i]["DcNo"] = dGridDetails.Rows[i].Cells["DcNo"].Value;
                    SubConDCInGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    
                    //if (General.Chk_Rec_Exist("select count(*) from ProductL where ProdName='" + dGridDetails.Rows[i].Cells["ItemName"].Value + "'") == false)
                    //{
                    //    int ProdId;
                    //    ProdId = General.Retrieve_Id("Select max(ProdId) from ProductL") + 1;

                    //    string tQuery = "INSERT INTO ProductL (ProdId,ProdName,ItemId) VALUES " +
                    //        "(" + ProdId + ",'" + dGridDetails.Rows[i].Cells["ItemName"].Value + "'," + dGridDetails.Rows[i].Cells["ItemId"].Value + ")";

                    //    General.Execute_Query(tQuery);
                    //}
                    //SubConDCInGridDetails.Rows[i]["ProductId"] = General.Retrieve_Id("select ProdId from ProductL where ProdName='" + dGridDetails.Rows[i].Cells["ItemName"].Value + "'");
                    SubConDCInGridDetails.Rows[i]["DNQty"] = dGridDetails.Rows[i].Cells["DNQty"].Value;
                    SubConDCInGridDetails.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["QtyRecd"].Value;
                    SubConDCInGridDetails.Rows[i]["DcRowRem"] = "";
                    //if (string.IsNullOrEmpty(Convert.ToString(dGridDetails.Rows[i].Cells["DcRowRem"].Value).Trim(' ')))
                    //    SubConDCInGridDetails.Rows[i]["DcRowRem"] = dGridDetails.Rows[i].Cells["DcRowRem"].Value;
                    //else if (dGridDetails.Rows[i].Cells["DcRowRem"].ToString().ToUpper().Trim(' ') == "NV")
                    //    SubConDCInGridDetails.Rows[i]["DcRowRem"] = "NV";
                    //else
                    //    SubConDCInGridDetails.Rows[i]["DcRowRem"] = dGridDetails.Rows[i].Cells["DcRowRem"].Value;
       
                  
                    if (chkReturnRM.Checked == false)
                    {
                        int compo = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
                        objDCSubConIn.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbVendor.SelectedValue));
                        DataTable Table1;
                        if (objDCSubConIn.tIsPoAvail == false)
                        {
                            if (cmbRefDCno.SelectedIndex == -1) //Not using particular Ref DcNO
                                Table1 = General.Get_DBRec_Details("select DcId,BalQty from DcSubConOutgoingsub where ItemId=" + compo + " and balQty>0  and DcId in (select DcId from DcSubConOutgoing where VendId=" + cmbVendor.SelectedValue + " ) order by DcId");
                            else
                                Table1 = General.Get_DBRec_Details("select DcId,BalQty from DcSubConOutgoingsub where ItemId=" + compo + " and balQty>0  and DcId = (select DcId from DcSubConOutgoing where VendId=" + cmbVendor.SelectedValue + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "' ) ");
                        }
                        else
                        {
                            if (cmbRefDCno.SelectedIndex == -1) //Not using particular Ref DcNO
                                Table1 = General.Get_DBRec_Details("select dcid,BalQty from DcSubConOutgoingsub where ItemId=" + compo + " and balQty>0  and DcId in (select DcId from DcSubConOutgoing where poNo='" + cmbPONo.Text.Replace("'", "''") + "' and VendId=" + cmbVendor.SelectedValue + " ) order by DcId");
                            else
                                Table1 = General.Get_DBRec_Details("select dcid,BalQty from DcSubConOutgoingsub where ItemId=" + compo + " and balQty>0  and DcId =(select DcId from DcSubConOutgoing where poNo='" + cmbPONo.Text.Replace("'", "''") + "' and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "' and VendId=" + cmbVendor.SelectedValue + " ) ");
                        }
             
                        decimal tmpQty = Convert.ToDecimal(dGridDetails.Rows[i].Cells["QtyRecd"].Value);
                        if (Table1.Rows.Count != 0)
                        {
                            for (int j = 0; j < Table1.Rows.Count; j++)
                            {
                                tmpdc = General.Retrieve_Name("select DcNo from dcsubconOutgoing where DcId=" + Convert.ToInt16(Table1.Rows[j]["dcid"]));
                                tmpdcdate = General.Retrieve_Name("select dcdate from dcsubconOutgoing where dcid=" + Convert.ToInt16(Table1.Rows[j]["dcid"]));
                                if (tmpQty > Convert.ToDecimal(Table1.Rows[j]["BalQty"]))
                                {
                                    IdsStr = IdsStr + Convert.ToInt16(Table1.Rows[j]["dcid"]) + "," + Convert.ToDecimal(Table1.Rows[j]["BalQty"]) + ",";
                                    if (cmbRefDCno.SelectedIndex == -1)
                                    {
                                        if (sysGenDCs.Length > 0)
                                        {
                                            //int a = InStr("," + sysGenDCs + ",", "," + tmpdc + ",");
                                            //if (Convert.ToInt16("," + sysGenDCs + ",".IndexOf("," + tmpdc + ",") + 1) > 0)
                                            string comp = "," + sysGenDCs + ",";
                                            if (comp.IndexOf("," + tmpdc + ",") + 1 > 0)
                                            {
                                                //sysGenDCsItemWise = sysGenDCsItemWise + tmpdc + "(" + Convert.ToDecimal(Table1.Rows[j]["BalQty"]) + ")" + ",";
                                                //sysGenDCDatesItemWise = sysGenDCDatesItemWise + tmpdcdate + ",";
                                            }
                                            else
                                            {
                                                sysGenDCs = sysGenDCs + tmpdc + ",";
                                                //sysGenDCsItemWise = sysGenDCsItemWise + tmpdc + "(" + Convert.ToDecimal(Table1.Rows[j]["BalQty"]) + ")" + ",";
                                                //sysGenDCDatesItemWise = sysGenDCDatesItemWise + tmpdcdate + ",";
                                            }
                                        }
                                        else
                                        {
                                            sysGenDCs = sysGenDCs + tmpdc + ",";
                                            //sysGenDCsItemWise = sysGenDCsItemWise + tmpdc + "(" + Convert.ToDecimal(Table1.Rows[j]["BalQty"]) + ")" + ",";
                                            //sysGenDCDatesItemWise = sysGenDCDatesItemWise + tmpdcdate + ",";
                                        }
                                    }
                                    tmpQty = tmpQty - Convert.ToDecimal(Table1.Rows[j]["BalQty"]);
                                    if (objDCSubConIn.tIsPoAvail == false)
                                    {
                                        if (cmbRefDCno.SelectedIndex == -1)
                                            General.Insert_Update_Delete("update DcSubConOutgoingsub set BalQty = 0 where ItemId=" + compo + " And balQty>0  and DcId in (select DcId from DcSubConOutgoing where VendId=" + cmbVendor.SelectedValue + " And dcid=" + Convert.ToInt16(Table1.Rows[j]["dcid"]) + " ");
                                        else
                                            General.Insert_Update_Delete("update DcSubConOutgoingsub set BalQty = 0 where ItemId=" + compo + " And balQty>0  and DcId = (select DcId from DcSubConOutgoing where VendId=" + cmbVendor.SelectedValue + " And dcid=" + Convert.ToInt16(Table1.Rows[j]["dcid"]) + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "') ");
                                    }
                                    else
                                    {
                                        if (cmbRefDCno.SelectedIndex == -1)
                                            General.Insert_Update_Delete("update DcSubConOutgoingsub set BalQty = 0 where ItemId=" + compo + " And balQty>0  and DcId in (select DcId from DcSubConOutgoing where poNo='" + cmbPONo.Text.Replace("'", "''") + "' And dcid=" + Convert.ToInt16(Table1.Rows[j]["dcid"]) + " and VendId=" + cmbVendor.SelectedValue + " ) ");
                                        else
                                            General.Insert_Update_Delete("update DcSubConOutgoingsub set BalQty = 0 where ItemId=" + compo + " And balQty>0  and DcId = (select DcId from DcSubConOutgoing where poNo='" + cmbPONo.Text.Replace("'", "''") + "' And dcid=" + Convert.ToInt16(Table1.Rows[j]["dcid"]) + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "' and VendId=" + cmbVendor.SelectedValue + " ) ");
                                    }
                                }
                            
                                else
                                {
                                    IdsStr = IdsStr + Convert.ToInt16(Table1.Rows[j]["DcId"]) + "," + tmpQty + ",";
                                    if (cmbRefDCno.SelectedIndex == -1)
                                    {
                                        if (sysGenDCs.Length > 0)
                                        {
                                            string comp = "," + sysGenDCs + ",";
                                            if (comp.IndexOf("," + tmpdc + ",") + 1 > 0)
                                            {
                                                //sysGenDCsItemWise = sysGenDCsItemWise + tmpdc + "(" + tmpQty + ")" + ",";
                                                //sysGenDCDatesItemWise = sysGenDCDatesItemWise + tmpdcdate + ",";
                                            }
                                            else
                                            {
                                                sysGenDCs = sysGenDCs + tmpdc + ",";
                                                //sysGenDCsItemWise = sysGenDCsItemWise + tmpdc + "(" + tmpQty + ")" + ",";
                                                //sysGenDCDatesItemWise = sysGenDCDatesItemWise + tmpdcdate + ",";                                            
                                            }
                                        }
                                        else
                                        {
                                            sysGenDCs = sysGenDCs + tmpdc + ",";
                                            //sysGenDCsItemWise = sysGenDCsItemWise + tmpdc + "(" + tmpQty + ")" + ",";
                                            //sysGenDCDatesItemWise = sysGenDCDatesItemWise + tmpdcdate + ",";                                        
                                        }
                                    }
                                    //else
                                    //{
                                    //    sysGenDCsItemWise = sysGenDCsItemWise + tmpdc + "(" + tmpQty + ")" + ",";
                                    //    sysGenDCDatesItemWise = sysGenDCDatesItemWise + tmpdcdate + ",";
                                    //}
                                    decimal BalQty = Convert.ToDecimal(Table1.Rows[j]["BalQty"]) - tmpQty;
                                    if (objDCSubConIn.tIsPoAvail == false)
                                    {
                                        if (cmbRefDCno.SelectedIndex == -1)
                                            General.Insert_Update_Delete("update DcSubConOutgoingsub set BalQty = " + BalQty + " where ItemId=" + compo + " And balQty>0  and DcId in (select DcId from DcSubConOutgoing where VendId=" + cmbVendor.SelectedValue + " And dcid=" + Convert.ToInt16(Table1.Rows[j]["dcid"]) + " ");
                                        else
                                            General.Insert_Update_Delete("update DcSubConOutgoingsub set BalQty = " + BalQty + " where ItemId=" + compo + " And balQty>0  and DcId = (select DcId from DcSubConOutgoing where VendId=" + cmbVendor.SelectedValue + " And dcid=" + Convert.ToInt16(Table1.Rows[j]["dcid"]) + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "') ");
                                    }
                                    else
                                    {
                                        if (cmbRefDCno.SelectedIndex == -1)
                                            General.Insert_Update_Delete("update DcSubConOutgoingsub set BalQty = " + BalQty + " where ItemId=" + compo + " And balQty>0  and DcId in (select DcId from DcSubConOutgoing where poNo='" + cmbPONo.Text.Replace("'", "''") + "' And dcid=" + Convert.ToInt16(Table1.Rows[j]["dcid"]) + " and VendId=" + cmbVendor.SelectedValue + " ) ");
                                        else
                                            General.Insert_Update_Delete("update DcSubConOutgoingsub set BalQty = " + BalQty + " where ItemId=" + compo + " And balQty>0  and DcId = (select DcId from DcSubConOutgoing where poNo='" + cmbPONo.Text.Replace("'", "''") + "' And dcid=" + Convert.ToInt16(Table1.Rows[j]["dcid"]) + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "' and VendId=" + cmbVendor.SelectedValue + " ) ");
                                    }
                                    break;
                                }
                            }
                            IdsStr = IdsStr.Substring(0, IdsStr.Length - 1);
                        }
                     
                        if (objDCSubConIn.tIsPoAvail == true)
                        {
                            decimal tQtyToReci;
                            double S_tmpQty = 0;
                            if (new_flag == true)
                            {
                                S_tmpQty = Convert.ToDouble(dGridDetails.Rows[i].Cells["QtyRecd"].Value);
                            }

                            DataTable Table = General.Get_DBRec_Details("select QtyToReci,SlNo from SubConPOsub where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + " and QtyToReci>0  and POId = (select POId from SubConPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and VendId=" + cmbVendor.SelectedValue + " ) order by POId");
                            if (Table.Rows.Count != 0)
                            {
                                int POId = General.Retrieve_Id("select POId from SubConPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and VendId=" + cmbVendor.SelectedValue + " ");
                                if (S_tmpQty >= Convert.ToDouble(Table.Rows[0]["QtyToReci"]))
                                {
                                  
                                    objDCSubConIn.Add_Row_to_POTrack_Tb1(Convert.ToInt32(txtDcId.Text), POId, Convert.ToInt16(Table.Rows[0]["SlNo"]), compo, Convert.ToDouble(Table.Rows[0]["QtyToReci"]));
                                    S_tmpQty = S_tmpQty - Convert.ToDouble(Table.Rows[0]["QtyToReci"]);
                                    General.Insert_Update_Delete("update SubConPOsub set QtyToReci = 0 where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + " And QtyToReci>0  and POId = (select POId from SubConPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and VendId=" + cmbVendor.SelectedValue + " ) ");
                                }
                                else
                                {
                                    tQtyToReci = Convert.ToInt16(Table.Rows[0]["QtyToReci"]) - Convert.ToInt16(dGridDetails.Rows[i].Cells["QtyRecd"].Value);
                                    General.Insert_Update_Delete("update SubConPOsub set QtyToReci = " + tQtyToReci + " where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + " And QtyToReci>0  and POId = (select POId from SubConPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and VendId=" + cmbVendor.SelectedValue + " ) ");
                                    objDCSubConIn.Add_Row_to_POTrack_Tb1(Convert.ToInt32(txtDcId.Text), POId, Convert.ToInt16(Table.Rows[0]["SlNo"]), compo, Convert.ToDouble(Table.Rows[0]["QtyToReci"]));
                                }
                            
                                
                                
                            }
                        }
                    }
                   
                    SubConDCInGridDetails.Rows[i]["RejQty"] = 0;
                    SubConDCInGridDetails.Rows[i]["RewQty"] = 0;
                    SubConDCInGridDetails.Rows[i]["RejRowRem"] = "";
                    SubConDCInGridDetails.Rows[i]["Remarks"] = dGridDetails.Rows[i].Cells["Remarks"].Value;
                    SubConDCInGridDetails.Rows[i]["BatchNo"] = dGridDetails.Rows[i].Cells["BatchNo"].Value;
                    SubConDCInGridDetails.Rows[i]["UpdateTrack"] = IdsStr;
                    SubConDCInGridDetails.Rows[i]["WoNo"] = dGridDetails.Rows[i].Cells["WoNo"].Value; ;
                }
                if (cmbRefDCno.SelectedIndex == -1)
                {
                    sysGenDCs = sysGenDCs.Substring(0, sysGenDCs.Length - 1);

                    int tmpdc1 = sysGenDCs.IndexOf(",") + 1;
                    //sysGenDCs = sysGenDCs.Substring(0, 200);
                    if (tmpdc1 > 0)
                    {
                        General.Insert_Update_Delete("update dcSUBCONIncoming set refdcno='" + sysGenDCs + "' where dcid=" + Convert.ToInt32(txtDcId.Text));
                    }
                    else
                    {
                        DateTime tmpDate = Convert.ToDateTime(General.Retrieve_Name("select dcdate from DcSubConOutgoing where dcno='" + sysGenDCs.Replace("'", "''") + "' and VendId=(select VendId from vendor where VendName='" + cmbVendor.Text.Replace("'", "''") + "')"));
                        General.Insert_Update_Delete("update dcSUBCONIncoming set refdcno='" + sysGenDCs + "' , refdcdate='" + tmpDate + "' where dcid=" + Convert.ToInt32(txtDcId.Text));
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

     
        private void btnView_Click(object sender, EventArgs e)
        {
            btnAddRecord.Enabled = true;
            ViewFunction();
        }

        private void ViewFunction()
        {
            try
            {
                decimal DCBalQtyToSend = 0;
                bool refDC;

                new_flag = false;
                clsDCSubConIn objDCSubConIn = new clsDCSubConIn();
                clsVDCSubConIn objVDCSubConIn = new clsVDCSubConIn();

                if ((objDCSubConIn.CountDcInvoice()) == true)
                {
                    Variabl.gViewForm = "FrmDCSubConIn";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        LoadDefaults();
                        txtDcId.Text = Variabl.gViewValue;

                        objVDCSubConIn = objDCSubConIn.GetDCSubConIn(txtDcId.Text.Trim());
                        if (objVDCSubConIn.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVDCSubConIn.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVDCSubConIn.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVDCSubConIn.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVDCSubConIn.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVDCSubConIn.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }
                        

                        txtDcId.Text = objVDCSubConIn.DcId.ToString();
                        cmbVendor.Text = objVDCSubConIn.VendId.ToString();
                        cmbVendor.Text = General.Retrieve_Name("select VendName from vendor where VendId=" + objVDCSubConIn.VendId + "");
                        if (objVDCSubConIn.PONo != "")
                        {
                            General.Load_Combo(cmbPONo, "select * from SubConPO where poid in(select poid from SubConPOsub where itmcancl=false)and VendId=" + objVDCSubConIn.VendId + "");
                            cmbPONo.Text = objVDCSubConIn.PONo.ToString();
                        }
                        dtpPODate.Value = Convert.ToDateTime(objVDCSubConIn.PODate);
                        if (General.Chk_Rec_Exist("select * from SubConPo where VendId=" + objVDCSubConIn.VendId + " and poNo='" + cmbPONo.Text.Replace("'", "''") + "'") == true)
                            objDCSubConIn.GetDCDetails(Convert.ToInt32(cmbVendor.SelectedValue), cmbPONo, cmbRefDCno, new_flag);
                        txtDCNo.Text = objVDCSubConIn.DCNo.ToString();
                        dtpDCDate.Value = Convert.ToDateTime(objVDCSubConIn.DCDate);
                        cmbRefDCno.Text = objVDCSubConIn.RefDcNo.ToString();
                        dtpRefDcDate.Value = Convert.ToDateTime(objVDCSubConIn.RefDcDate);
                        cmbTransport.Text = objVDCSubConIn.Transport;
                        cmbVehicleNo.Text = objVDCSubConIn.Vehicleno;
                        cmbTransfrom.Text = objVDCSubConIn.Transfrom;
                        txtRemarks.Text = objVDCSubConIn.Rem;
                        CmbTransTo.Text = objVDCSubConIn.TransTo;
                        if (objVDCSubConIn.DCSigned == true)
                            chkDCSigned.Checked = true;

                        if (objVDCSubConIn.DCReturnRM == true)
                            chkReturnRM.Checked = true;

                        if (General.Chk_Rec_Exist("select Count(*) from SubConPo where VendId=" + objVDCSubConIn.VendId + " and poNo='" + objVDCSubConIn.PONo.Replace("'", "''") + "'") == true)
                        {
                            objDCSubConIn.GetDCDetails(Convert.ToInt32(cmbVendor.SelectedValue), cmbPONo, cmbRefDCno, new_flag);
                        }

                        objDCSubConIn.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbVendor.SelectedValue));
                        Laod_GridDetails();
                        //objDCOutgoing.Laod_GridDetails(ItemCode, ItemName, UOM, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));

                        SubConDCInGridDetails = objDCSubConIn.GetGridDCSubConIn(txtDcId.Text.Trim());
                        dGridDetails.DataSource = SubConDCInGridDetails;

                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                            DataTable table = new DataTable();
                            table = objDCSubConIn.LoadDrwCodeDescriptionDetls(tItemId);

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                                dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("select ProdName from productL where prodid= " + Convert.ToInt16(SubConDCInGridDetails.Rows[i]["productid"])); //table.Rows[0]["ItemName"].ToString();
                                dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
                                dGridDetails.Rows[i].Cells["Qty"].Value = Convert.ToInt16(SubConDCInGridDetails.Rows[i]["Qty"]);
                                if (objVDCSubConIn.PONo != "")
                                    dGridDetails.Rows[i].Cells["POBalQty"].Value = General.Retrieve_Id("select QtyToReci from SubConPOSub where ItemId=" + tItemId + " and POId = (select POId from SubConPO where VendId=" + cmbVendor.SelectedValue + " and pono='" + cmbPONo.Text.Replace("'", "''") + "' and POTally=false)");

                                if (General.Chk_Rec_Exist("select Count(*) from dcsubconoutgoing where VendId=" + cmbVendor.SelectedValue + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "'") == true)
                                    refDC = true;
                                else
                                    refDC = false;
                                if (objDCSubConIn.tIsPoAvail == false)
                                {
                                    if (refDC == false)
                                        DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" + tItemId + " and DcId in (select DcId from DcSubConOutgoing where VendId=" + cmbVendor.SelectedValue + " and DcTally=false )");
                                    else
                                        DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" + tItemId + " and DcId = (select DcId from DcSubConOutgoing where VendId=" + cmbVendor.SelectedValue + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "')");
                                }
                                else
                                {
                                    if (refDC == false)
                                        DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" + tItemId + " and DcId in (select DcId from DcSubConOutgoing where VendId=" + cmbVendor.SelectedValue + " and DcTally=false and PONo='" + cmbPONo.Text.Replace("'", "''") + "')");
                                    else
                                        DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" + tItemId + " and DcId = (select DcId from DcSubConOutgoing where VendId=" + cmbVendor.SelectedValue + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "' and PONo='" + cmbPONo.Text.Replace("'", "''") + "')");
                                }
                                dGridDetails.Rows[i].Cells["BalQty"].Value = DCBalQtyToSend;
                            }
                        }
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (btnEdit.Text == "&Edit")
            {
                if (ValidationBeforeEdit() == true)
                {
                    funEdit();
                }
               
            }
            else
            {
                funSave();
            }
        }
        public bool ValidationBeforeEdit()
        {

            if (new_flag == false)
            {
                if (General.Chk_Rec_Exist("Select * from DcSubConIncoming where SCNSubConId > 0 and DcId = "+ Convert.ToInt32(txtDcId.Text)+" ") == true)
                {

                    MessageBox.Show(Form.ActiveForm, "Modification  not allowed , since Store Credit Note  already raised for this GRN!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                }
                return false;
            }
            else if (General.Chk_Rec_Exist("Select * from DcSubConIncoming where SCNSubConId > 0 and DcId = " + Convert.ToInt32(txtDcId.Text) + " and InvNo <> null ") == true)
            {
                MessageBox.Show(Form.ActiveForm, "Modification not allowed with this DC, since Invoice is made against this DC!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (General.Chk_Rec_Exist("Select * from DcSubConIncoming where SCNSubConId > 0 and DcId = " + Convert.ToInt32(txtDcId.Text) + " and TotVal <> Balance ") == true)
            {
                MessageBox.Show(Form.ActiveForm, "Modification not allowed with this DC, since some Cash Flow has been made in this regard!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
                 
            else
            {
                return true;
            }


        }

      
        private void funEdit()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            funClear();
        }

        private void funClear()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));

            ClearFields();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            funDelete();
        }


        private void funDelete()
        {
            try
            {
                clsDCSubConIn objDCSubConIn = new clsDCSubConIn();
                if (objDCSubConIn.chk_for_modi_or_Del(Convert.ToInt16(txtDcId.Text), txtDCNo.Text, "Deletion",redStock) == true)
                {
                    //getGvDetailsIntoTable();
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    if (res == DialogResult.Yes)
                    {
                        objDCSubConIn.update_dele_with_SubconPO_SubconDCs(txtDcId.Text);
                        objDCSubConIn.Delete_Details_DcId_from_DB(redStock, Convert.ToInt32(txtDcId.Text)); //'delete the child records in dcInvSub                        
                        if (objDCSubConIn.DeleteDcSubConIn(Convert.ToInt16(txtDcId.Text)) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            funClear();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        private void lblRejRework_Click(object sender, EventArgs e)
        {
            Variabl.gpr_table = "DcSubConIncoming";
            Variabl.gdcRinvRpo = "SC";
            Variabl.gDcInvoiceID = Convert.ToInt32(txtDcId.Text.Trim());
            Variabl.gC_FORMVAL = 3;
            FrmRejection FrmRejection = new FrmRejection(cmbVendor.Text.Trim());
            FrmRejection.ShowDialog();
        }

        private void FrmDCSubConIn_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                FrmItem cfFrmItem = new FrmItem();//frm item master
                cfFrmItem.ShowDialog(this);
            }
        }

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 46)
            {
                String row;
                row = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString();
                DataRow[] rows;
                rows = SubConDCInGridDetails.Select("SlNo = '" + row + "'");
                foreach (DataRow r in rows)
                    SubConDCInGridDetails.Rows.Remove(r);
            }
        }

        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtDCNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            if (cmbVendor.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select Vendor...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbVendor.Focus();
                return;
            }
            if (cmbPONo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select  a PONo from the List...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbPONo.Focus();
                return;
            }
            //select POId,PONo from SubConPO where poid in(select poid from Subconposub where itmcancl=false and QtyToReci<>0) and SuppId=" + SuppId + " and POTally=false and cancl=false"
            Variabl.gPOId = (General.Retrieve_Id("Select POId from SubConPO where PONo = '" + (cmbPONo.Text) + "'")).ToString();
            Variabl.gPONo = (cmbPONo.Text);
            Variabl.gSupplierId = Convert.ToInt32(cmbVendor.SelectedValue.ToString());
            Variabl.gDcIdGrid = (txtDcId.Text).ToString();
            Variabl.gDcNo = cmbRefDCno.Text;
            Variabl.gGridAddOrUpdate = true;
            Variabl.gGrngridchildPoNo = Convert.ToInt32(cmbPONo.Text);
            if(chkReturnRM.Checked == true)
            {
                Variabl.gReturnRM = true;
            }
            else
            {
                Variabl.gReturnRM = false;    
            }
            

            //Variabl.gGrngridchildInvId = Convert.ToInt32(txtInvId.Text);
            //Variabl.gGrngridchildDcNo = (txtDCNo.Text).Trim();

            //Variabl.gGridSlNo = dGridDetails.RowCount;

            chFrmDCSubConInGridDetails.StartPosition = FormStartPosition.CenterParent;
            chFrmDCSubConInGridDetails.ShowDialog(this);

            //if (chFrmDCSubConInGridDetails.Add == true)
            //{
                if (chFrmDCSubConInGridDetails.ItemId > 0)
                {
                    Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                   
                    
                }
            //}
        }

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            if ((dGridDetails.CurrentRow.Index <= -1))
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
           
           
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value);
            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);

            Variabl.gPOId = (General.Retrieve_Id("Select POId from SubConPO where PONo = '" + (cmbPONo.Text) + "'")).ToString();
            Variabl.gPONo = (cmbPONo.Text);
            Variabl.gSupplierId = Convert.ToInt32(cmbVendor.SelectedValue.ToString());
            Variabl.gDcIdGrid = (txtDcId.Text).ToString();
            Variabl.gDcNo = cmbRefDCno.Text;
            
            Variabl.gGrngridchildPoNo = Convert.ToInt32(cmbPONo.Text);
            if (chkReturnRM.Checked == true)
            {
                Variabl.gReturnRM = true;
            }
            else
            {
                Variabl.gReturnRM = false;
            }

            chFrmDCSubConInGridDetails.ItemId = Variabl.gGridRowItemId;
            chFrmDCSubConInGridDetails.QtyDC = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["DNQty"].Value);
            chFrmDCSubConInGridDetails.QtyRecd = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyRecd"].Value);
            chFrmDCSubConInGridDetails.QtyLeft = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyLeft"].Value);
            chFrmDCSubConInGridDetails.PoBalQTy = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value);
            chFrmDCSubConInGridDetails.BatchNo = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BatchNo"].Value).ToString();
            chFrmDCSubConInGridDetails.WoNo = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["WoNo"].Value).ToString();
            chFrmDCSubConInGridDetails.Remarks = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Remarks"].Value).ToString();
            //Variabl.gGrngridchildInvId = Convert.ToInt32(txtInvId.Text);
            //Variabl.gGrngridchildDcNo = (txtDCNo.Text).Trim();

            //Variabl.gGridSlNo = dGridDetails.RowCount;

            chFrmDCSubConInGridDetails.StartPosition = FormStartPosition.CenterParent;
            chFrmDCSubConInGridDetails.ShowDialog(this); 

            //if (chFrmDCSubConInGridDetails.Add == true)
            //{
            if (chFrmDCSubConInGridDetails.ItemId > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                clsDCSubConIn objDCSubConIn = new clsDCSubConIn();
                clsVDCSubConIn objVDCSubConIn = new clsVDCSubConIn();
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                    DataTable table = new DataTable();
                    table = objDCSubConIn.LoadDrwCodeDescriptionDetls(tItemId);

                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                        dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                        //General.Retrieve_Name("select ProdName from productL where prodid= " + Convert.ToInt16(SubConDCInGridDetails.Rows[i]["productid"])); //
                        // dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
                        // dGridDetails.Rows[i].Cells["Qty"].Value = Convert.ToInt16(SubConDCInGridDetails.Rows[i]["Qty"]);
                        if (objVDCSubConIn.PONo != "")
                            dGridDetails.Rows[i].Cells["POBalQty"].Value = General.Retrieve_Id("select QtyToReci from SubConPOSub where ItemId=" + tItemId + " and POId = (select POId from SubConPO where VendId=" + cmbVendor.SelectedValue + " and pono='" + cmbPONo.Text.Replace("'", "''") + "' and POTally=false)");

                    }
                }
            }
        }

        protected internal void Add_Or_Update_Row_Grid(DataTable dGridTable)
        {
            DataTable Table = null;
            DataColumnCollection columns = dGridTable.Columns;
            if (columns.Contains("ItemCode") == false)
            {
                dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("ItemName");

            }

            Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + chFrmDCSubConInGridDetails.ItemId);
            DataRow dRow;
            if (Variabl.gGridAddOrUpdate == true)
            {
                // Add Values to the new row ...
                dRow = dGridTable.NewRow();
            }
            else
            {
                dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            }

            dRow["SlNo"] = chFrmDCSubConInGridDetails.SLNo;
            dRow["DcId"] = (txtDcId.Text).ToString();
            //dRow["DCNo"] = (txtDCNo.Text).ToString();
            dRow["ItemId"] = chFrmDCSubConInGridDetails.ItemId;
            dRow["ItemCode"] = General.Retrieve_Name("select ItemCode from Item where ItemId = " + chFrmDCSubConInGridDetails.ItemId + "");
            dRow["ItemName"] = General.Retrieve_Name("select ItemName from Item where ItemId = " + chFrmDCSubConInGridDetails.ItemId + "");
            if (columns.Contains("QtyToStock") == false)
            {
                dGridTable.Columns.Add("QtyToStock");
            }

            dRow["DNQty"] = chFrmDCSubConInGridDetails.QtyDC;
            dRow["QtyRecd"] = chFrmDCSubConInGridDetails.QtyRecd;
            dRow["QtyToStock"] = chFrmDCSubConInGridDetails.QtyRecd;
            //if (columns.Contains("POQty") == false)
            //{
            //    dGridTable.Columns.Add("POQty");
            //}
            //dRow["POQty"] =General.Retrieve_Double(" select Qty from dcsubconoutgoingsub where ItemId = " + chFrmDCSubConInGridDetails.ItemId + "");
            //dRow["QtyToStock"] = chFrmDCSubConInGridDetails.QtyToStock;
            //double AQty = chFrmPurchaseGRNGridDetails.QtyRecd;
            //double BQty = chFrmPurchaseGRNGridDetails.PoBalQTy;
            //double CQty = BQty - AQty;
            if (columns.Contains("QtyLeft") == false)
            {
                dGridTable.Columns.Add("QtyLeft");
                dGridTable.Columns.Add("POBalQty");

            }
            dRow["QtyLeft"] = chFrmDCSubConInGridDetails.QtyLeft;
            dRow["POBalQty"] = chFrmDCSubConInGridDetails.PoBalQTy;

            ////dRow["POBalQty"] = chFrmPurchaseGRNGridDetails.PoBalQTy;
            dRow["BatchNo"] = chFrmDCSubConInGridDetails.BatchNo;
            dRow["WONo"] = chFrmDCSubConInGridDetails.WoNo;
            dRow["Remarks"] = chFrmDCSubConInGridDetails.Remarks;

            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetails.DataSource = dGridTable;
        }

        private void cmbPONo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPONo.SelectedIndex > -1)
            {
                //cmbRefDCno.Text = General.Load_Combo();
            }
            
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            clsDCSubConIn objDCSubConIn = new clsDCSubConIn();
            clsVDCSubConIn objVDCSubConIn = new clsVDCSubConIn();
            if (objDCSubConIn.chk_for_modi_or_Del(Convert.ToInt16(txtDcId.Text), txtDCNo.Text, "Deletion", redStock) == true)
            {
                
                Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();

                if (dGridDetails.CurrentRow.Index < 0)
                {
                    MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    return;
                }
                DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (res == DialogResult.Yes)
                {
                            int poIDD;
                        DataTable table = new DataTable();
                        if (General.Chk_Rec_Exist("select Count(*) from SubconPO where PONo=(select pono from DcSubConIncoming where DcId=" + Convert.ToInt16(txtDcId.Text) + ") and VendId=(select VendId from DcSubConIncoming where dcid=" + Convert.ToInt16(txtDcId.Text) + ")") == true)
                        {
                            poIDD = General.Retrieve_Id("select POId from SubConPO where PONo=(select pono from DcSubConIncoming where DcId=" + Convert.ToInt16(txtDcId.Text) + ") and VendId=(select VendId from DcSubConIncoming where dcid=" + Convert.ToInt16(txtDcId.Text) + ")");
                            DataTable tbl = General.Get_DBRec_Details("select ItemId,Qty,updateTrack from dcSubConIncomingSub where dcId =" + Convert.ToInt16(txtDcId.Text) +" and ItemId = "+ Variabl.gItemId +"");
                            if (tbl.Rows.Count != 0)
                            {
                                for (int i = 0; i < tbl.Rows.Count; i++)
                                {
                                    objDCSubConIn.update_delete(Convert.ToInt32(tbl.Rows[i]["ItemId"].ToString()), tbl.Rows[i]["updateTrack"].ToString());
                                    General.Insert_Update_Delete("update SubConPOSub set QtyToReci = QtyToReci + " + tbl.Rows[i]["Qty"].ToString() + " where ItemId=" + tbl.Rows[i]["ItemId"].ToString() + " and POId = " + poIDD);
                                }
                            }
                            ////'to set the POtally=false whether is false or true already
                            General.Insert_Update_Delete("Update SubConPO set POtally=false where POId=" + poIDD);
                        }
                        else
                        {
                            table = General.Get_DBRec_Details("select ItemId,Qty,updateTrack from dcSubConIncomingSub where dcId =" + Convert.ToInt16(txtDcId.Text)+" and ItemId = "+ Variabl.gItemId +"");
                            if (table.Rows.Count != 0)
                            {
                                for (int i = 0; i < table.Rows.Count; i++)
                                {
                                    objDCSubConIn.update_delete(Convert.ToInt32(table.Rows[i]["ItemId"].ToString()), table.Rows[i]["updateTrack"].ToString());
                                }
                            }
                        }
                        General.Insert_Update_Delete("Select * from StoreAddSub where ItemId = " + Variabl.gItemId + " and WONo = '" + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["WoNo"].Value.ToString() + "'");
                        General.Insert_Update_Delete("Delete from DCSubconIncomingSub where DcId = " + Convert.ToInt32(txtDcId.Text) + "  and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());

                        SubConDCInGridDetails = objDCSubConIn.GetGridDCSubConIn(txtDcId.Text.Trim());
                        dGridDetails.DataSource = SubConDCInGridDetails;
                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            int tItemId = Convert.ToInt32(SubConDCInGridDetails.Rows[i]["ItemId"]);
                            DataTable table1 = new DataTable();
                            table1 = objDCSubConIn.LoadDrwCodeDescriptionDetls(Convert.ToString(tItemId));

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table1.Rows[0]["ItemCode"];
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table1.Rows[0]["ItemName"];

                            }

                        }
                
                
                
                }

               


               }
            }

        private void lblCreatedOn_Click(object sender, EventArgs e)
        {

        }
        







      
    //''                        0                       1                                    2                         3                   4        5        6                7        8        9
    //msflex.FormatString = " Sl No|         WoNo          |         Item Code / Part No.            |           Item Name             | DC Qty |Qty Recd.|Qty Rej.|Qty.Left W/Supp| POBalQty |Remarks |BatchNo   "








    }
}
