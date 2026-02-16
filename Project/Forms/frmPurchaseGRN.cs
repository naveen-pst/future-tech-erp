using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.Windows.Forms;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using Excel = Microsoft.Office.Interop.Excel;
using MySql.Data.MySqlClient;

namespace eTrans.Forms
{
    public partial class frmPurchaseGRN : Form
    {
        public frmPurchaseGRN()
        {
            InitializeComponent();
        }
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        bool InvCancl = false;
        bool IsRoundoff = false;
        bool PO = false;
        bool Update = false;

        //private bool FromSave = false;
        bool DeleteRow_flag = false;
        bool new_flag = false;
        frmPurchaseGRNGridDetails chFrmPurchaseGRNGridDetails = new frmPurchaseGRNGridDetails();
        private DataTable PurchaseGRNGRNGridDetails = new DataTable();
        private const int _maxNumberOfBlinks = 1000;
        private int _blinkCount = 0;
        public int PONO { get; set; }
        public int INVID { get; set; }
        public int DCNO { get; set; }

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
                    grpGRN.Enabled = false;

                    break;

                case 1: //Add
                    if (User_Value != 4 && (User_Value != 1 || User_Value != 0))
                    {
                        btnAdd.Enabled = true;
                        btnAdd.Text = "&Save";
                    }
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    //btnCreditNote.Visible = false;
                    //lnklblRejRework.Visible = false;
                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    //chkDirectInwardEntry.Enabled = true;
                    grpGRN.Enabled = true;

                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    grpGRN.Enabled = false;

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
                    grpGRN.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    grpGRN.Enabled = false;

                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";
                    }

                    btnView.Enabled = false;
                    if (User_Value == 12 || User_Value == 4)
                    {
                        btnDelete.Enabled = true;
                    }
                    btnReset.Enabled = true;

                    grpGRN.Enabled = false;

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
                    grpGRN.Enabled = false;

                    break;
            }
        }

        private void frmPurchaseGRN_Load(object sender, EventArgs e)
        {
            new_flag = false;
            User_Value = General.Retrieve_Id("select mnuPurchaseGRN from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmPurchaseGRN'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");


            ClearFields();
            LoadDefaults();
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
        }


        public void LoadDefaults()
        {
            clsPurchaseGRN objPurchaseGRN = new clsPurchaseGRN();
            objPurchaseGRN.LoadComboDefaults(cmbPartNo, cmbVendorId, cmbTransport, cmbVehicleNo, cmbAddToStore, cmbFromPlace, cmbToPlace);
            //objPurchaseGRN.LoadComboGrnDeFault(cmbVendorId);
            General.Load_Combo(cmbCustomer, "Select distinct(C.CustId), C.CustName from Customer C,projects P where P.CustId = C.CustId Order by CustName ");

            cmbAddToStore.SelectedValue = 1;
            cmbTransport.SelectedValue = 1;
        }
        public void reset_buttons()
        {
            new_flag = false;
            if (InvCancl)  // if the current PO in the screen is cancelled already then
            {
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
                //lblCancel.Visible = true;
            }
            else
            {
                //lblCancel.Visible = false;
            }
        }
        public void unfreeze_controls(bool val)
        {
            //cmbVendorId.Enabled = val;
            txtInvId.Enabled = val;
            //dtpInvDate.Enabled = val;
            //cmbPONo.Enabled = val;


        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Add")
            {
                btnEditRow.Enabled = false;
                btnDeleteRow.Enabled = false;
                funAdd();
                unfreeze_controls(true);
                btnWoNo.Enabled = false;

            }
            else
            {
                funSave();

            }


        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            //if (ValidationBeforeEdit() == true)
            //{
                if (btnEdit.Text == "&Edit")
                {

                    //btnAddRow.Enabled = false;
                    //btnEditRow.Enabled = true;
                    btnDeleteRow.Enabled = true;
                    funEdit();
                    //btnWoNo.Enabled = false;

                }
                else
                {
                    funSave();
                }
            //}
        }
        private void funEdit()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {

            if (Convert.ToInt32(cmbPONo.SelectedValue )>0)
            {

                Variabl.gPOIdForGRN = Convert.ToInt32(cmbPONo.SelectedValue);
                Variabl.gVendId = Convert.ToInt32(cmbVendorId.SelectedValue.ToString());
                Variabl.gGRNNo = (txtGRNNo.Text).ToString();
                Variabl.gGridAddOrUpdate = true;
                Variabl.gGrngridchildPoNo = Convert.ToInt32(cmbPONo.SelectedValue);
                Variabl.gGrngridchildInvId = Convert.ToInt32(txtInvId.Text);
                Variabl.gGrngridchildDcNo = (txtDCNo.Text).Trim();

                Variabl.gGridSlNo = dGridDetails.RowCount;

                chFrmPurchaseGRNGridDetails.StartPosition = FormStartPosition.CenterParent;
                chFrmPurchaseGRNGridDetails.ShowDialog(this);

                if (chFrmPurchaseGRNGridDetails.Add == true)
                {
                    if (chFrmPurchaseGRNGridDetails.ItemId > 0)
                    {
                        //Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                        Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));
                    }
                }

            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "Please select PO No", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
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
                dGridTable.Columns.Add("ForPartNo");
                dGridTable.Columns.Add("ForPartId");
            }

            Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + chFrmPurchaseGRNGridDetails.ItemId);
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

            dRow["SlNo"] = chFrmPurchaseGRNGridDetails.SLNO;
            dRow["InvId"] = (txtInvId.Text).ToString();
            dRow["GRNNo"] = (txtGRNNo.Text).ToString();
            dRow["ItemName"] = chFrmPurchaseGRNGridDetails.ItemName;
            dRow["ItemId"] = chFrmPurchaseGRNGridDetails.ItemId;
            dRow["ItemCode"] = chFrmPurchaseGRNGridDetails.ItemCode;
            dRow["ForPartId"] = chFrmPurchaseGRNGridDetails.ForPartId;
            dRow["ForPartNo"] = General.Retrieve_ItemCode_On_ItemId(chFrmPurchaseGRNGridDetails.ForPartId);
            dRow["QtyDN"] = chFrmPurchaseGRNGridDetails.QtyDN;
            dRow["QtyRecd"] = chFrmPurchaseGRNGridDetails.QtyRecd;
            dRow["QtyToStock"] = chFrmPurchaseGRNGridDetails.QtyToStock;
            //double AQty = chFrmPurchaseGRNGridDetails.QtyRecd;
            //double BQty = chFrmPurchaseGRNGridDetails.PoBalQTy;
            //double CQty = BQty - AQty;
            dRow["POBalQty"] = chFrmPurchaseGRNGridDetails.PoBalQTy;
            dRow["POQty"] = General.Retrieve_Double("Select Qty from PurchPOSub Where ItemId=" + chFrmPurchaseGRNGridDetails.ItemId + " and POId=" + cmbPONo.SelectedValue);
            ////dRow["POBalQty"] = chFrmPurchaseGRNGridDetails.PoBalQTy;
            dRow["BatchNo"] = chFrmPurchaseGRNGridDetails.BatchNo;
            dRow["WONo"] = chFrmPurchaseGRNGridDetails.WoNo;
            dRow["Remarks"] = chFrmPurchaseGRNGridDetails.Remarks;

            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetails.DataSource = dGridTable;
        }

        private void dGridDetails_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex == -1 && (e.ColumnIndex == 0 || e.ColumnIndex == 1 || e.ColumnIndex == 2 || e.ColumnIndex == 15 || e.ColumnIndex == 20))
            {
                e.PaintBackground(e.CellBounds, true);
                e.Graphics.TranslateTransform(e.CellBounds.Left, e.CellBounds.Bottom);
                e.Graphics.RotateTransform(270);
                e.Graphics.DrawString(e.FormattedValue.ToString(), e.CellStyle.Font, Brushes.White, 5, 5);
                e.Graphics.ResetTransform();
                e.Handled = true;

            }
        }
        private void dGridDetails_Paint(string DispStr, int ColumnIndex, PaintEventArgs e)
        {
            // var DispStr = "Part Envolope";
            Rectangle r1 = new Rectangle();
            StringFormat format = null;

            r1 = dGridDetails.GetCellDisplayRectangle(ColumnIndex, -1, true);
            r1.X += 1;
            r1.Y += 1;
            r1.Width = r1.Width * 3 - 2;
            r1.Height = Convert.ToInt32(r1.Height / 2.0 - 1);
            e.Graphics.FillRectangle(new SolidBrush(this.dGridDetails.ColumnHeadersDefaultCellStyle.BackColor), r1);
            format = new StringFormat();
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            e.Graphics.DrawString(DispStr, dGridDetails.ColumnHeadersDefaultCellStyle.Font, new SolidBrush(this.dGridDetails.ColumnHeadersDefaultCellStyle.ForeColor), r1, format);
        }
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                new_flag = false;
                txtInvId.Text = "";
                cmbPONo.Text = "";
                cmbVendorId.Text = "";
                txtGRNNo.Text = "";
                txtDCNo.Text = "";
                txtRemarks.Text = "";
                cmbVehicleNo.Text = "";
                cmbFromPlace.Text = "";
                cmbToPlace.Text = "";
                clsVPurchaseGRN objVPurchaseGRN = new clsVPurchaseGRN();
                clsPurchaseGRN objPurchaseGRN = new clsPurchaseGRN();
                PurchaseGRNGRNGridDetails = General.Clear_Grid("PurchaseSub", "InvId");

                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = PurchaseGRNGRNGridDetails;
                dGridDetails.Columns["DGRN"].Visible = false;
                dGridDetails.Columns["BatchNo"].ReadOnly = false;
                dGridDetails.Columns["MillReport_coc"].ReadOnly = false;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void funAdd()
        {

            new_flag = true;
            ClearFields();
            LoadDefaults();
            txtInvId.Text = General.Get_New_Id("Purchase", "InvId");
            if (General.Retrieve_Id("select InvId from Purchase where GRNDate between '" + General.get_FinYear(dtpPurchaseGRNNo.Value) + "/4/1' and '" + (General.get_FinYear(dtpPurchaseGRNNo.Value) + 1) + "/3/31 23:59'").ToString() == "0")
            {
                txtGRNo.Text = "1";
            }
            else
            {
                txtGRNo.Text = (Convert.ToInt32(General.Retrieve_Name("select GRNNo from Purchase where InvId = (select max(InvId) from Purchase where GRNDate between '" + General.get_FinYear(dtpPurchaseGRNNo.Value) + "/1/4' and '" + (General.get_FinYear(dtpPurchaseGRNNo.Value) + 1) + "/3/31 23:59')")) + 1).ToString();
            }
            txtPrefix.Text = General.GetPfx_FrmMaster("Misc", "PrefixPO");

            cmbVendorId.Focus();
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));

        }

        private void funSave()
        {

            try
            {
                if (isvalid() == true)
                {

                    clsVPurchaseGRN objVPurchaseGRN = new clsVPurchaseGRN();
                    clsPurchaseGRN objPurchaseGRN = new clsPurchaseGRN();
                    int NoOfItems;
                    objVPurchaseGRN.dtpPurchaseGRNNo = dtpPurchaseGRNNo.Value;
                    objVPurchaseGRN.DCNo = (txtDCNo.Text).ToString();
                    objVPurchaseGRN.dtpDCNo = dtpDCNo.Value;

                    objVPurchaseGRN.PONo = Convert.ToInt32(cmbPONo.SelectedValue).ToString();
                    //if (chkDirectInwardEntry.Checked == false)
                    //    objVPurchaseGRN.PONo = Convert.ToInt32(cmbPONo.SelectedValue).ToString();
                    //else
                    //    objVPurchaseGRN.PONO = cmbPONo.Text;

                    objVPurchaseGRN.Prefix = txtPrefix.Text.Trim();

                    Variabl.gPOId = Convert.ToInt32(cmbPONo.SelectedValue).ToString();
                    Variabl.gGrngridchildPoNo = Convert.ToInt32(cmbPONo.SelectedValue);
                    Variabl.gGrngridchildInvId = Convert.ToInt32(txtInvId.Text);
                    Variabl.gGrngridchildDcNo = (txtDCNo.Text).Trim();
                    Variabl.gVendId = Convert.ToInt32(cmbVendorId.SelectedValue.ToString());
                    objVPurchaseGRN.dtpPONo = dtpPONo.Value;
                    objVPurchaseGRN.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue.ToString());
                    Variabl.VendId = Convert.ToInt32(cmbVendorId.SelectedValue);
                    objVPurchaseGRN.VendorId = Variabl.VendId;
                    objVPurchaseGRN.PurchaseGRNNo = Convert.ToInt32(txtGRNo.Text.Trim());
                    objVPurchaseGRN.StoreId = Convert.ToInt32(cmbAddToStore.SelectedValue.ToString());
                    objVPurchaseGRN.InvId = (txtInvId.Text).ToString();

                    if (cmbTransport.Text == null)
                    {
                        cmbTransport.Text = "";

                    }
                    else
                    {
                        objVPurchaseGRN.ModeOfTrans = (cmbTransport.Text).ToString();
                    }

                    if (cmbVehicleNo.Text == null)
                    {

                        cmbVehicleNo.Text = "";

                    }
                    else
                    {
                        objVPurchaseGRN.VehicleNo = (cmbVehicleNo.Text).ToString();
                    }

                    if (cmbFromPlace.Text == null)
                    {
                        cmbFromPlace.Text = "";
                    }
                    else
                    {
                        objVPurchaseGRN.FromPlace = (cmbFromPlace.Text).ToString();
                    }


                    if (cmbToPlace.Text == null)
                    {
                        cmbToPlace.Text = "";
                    }
                    else
                    {
                        objVPurchaseGRN.ToPlace = (cmbToPlace.Text).ToString();
                    }

                    if ((txtRemarks.Text) == null)
                    {
                        txtRemarks.Text = "";
                    }
                    else
                    {
                        objVPurchaseGRN.GRNRemarks = (txtRemarks.Text).ToString();
                    }



                    if (txtGRNNo.Text == "")
                    {

                        txtGRNNo.Text = "0";

                    }
                    else
                    {
                        objVPurchaseGRN.GPurchaseGRNNO = Convert.ToInt32(txtInvId.Text);
                    }

                    objVPurchaseGRN.CompanyId = Variabl.gCompanyId;
                    objVPurchaseGRN.CreatedBy = Variabl.gUserId;
                    objVPurchaseGRN.ForCustId = Convert.ToInt32(cmbCustomer.SelectedValue);

                    //if (chkDirectInwardEntry.Checked == true)
                    //    objVPurchaseGRN.DirectInward = true;
                    //else
                    //    objVPurchaseGRN.DirectInward = false;

                    if (btnAdd.Enabled)
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                        if (res == DialogResult.Yes)
                        {

                            objVPurchaseGRN.InvId = (txtInvId.Text).ToString();
                            //getGvDetailsIntoTable();
                            PurchaseGRNGRNGridDetails = General.Grid_to_Table(dGridDetails);
                            NoOfItems = PurchaseGRNGRNGridDetails.Rows.Count;
                            if (objPurchaseGRN.SavePurchaseGRN(objVPurchaseGRN, NoOfItems, btnAdd) == true)
                            {
                                Update = false;
                                objPurchaseGRN.IsPoAvail(this, (txtInvId.Text).Trim());
                                objPurchaseGRN.SaveGridPurchaseGRN(PurchaseGRNGRNGridDetails, (txtInvId.Text).Trim(), Update);


                                new_flag = false;
                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                                ClearFields();
                                btnReset.Enabled = true;
                                btnQuit.Enabled = true;
                                btnEdit.Enabled = false;
                            }
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                        }

                    }

                    if (btnEdit.Enabled == true)
                    {

                        ValidationBeforeEdit();
                        if (objPurchaseGRN.chk_for_modi_or_Del("Modification", objVPurchaseGRN) == true)
                        {
                            //if (check_For_DuplicationGRRNo() == true)
                            //    MessageBox.Show(Form.ActiveForm, "Your Modification conflicts with some existing records !!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);


                            DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                            if (res == DialogResult.Yes)
                            {


                                objVPurchaseGRN.InvId = (txtInvId.Text).ToString();
                                //getGvDetailsIntoTable();
                                PurchaseGRNGRNGridDetails = General.Grid_to_Table(dGridDetails);
                                NoOfItems = PurchaseGRNGRNGridDetails.Rows.Count;
                                if (objPurchaseGRN.UpdatePurchase(objVPurchaseGRN, NoOfItems, btnEdit) == true)
                                {
                                    if (objPurchaseGRN.chk_for_modi_or_Del("Update", objVPurchaseGRN) == true)
                                    {
                                        objPurchaseGRN.IsPoAvail(this, (txtInvId.Text).Trim());
                                        if (new_flag == false)
                                        {
                                            if (btnEdit.Enabled == true)
                                            {
                                                Update = true;
                                            }
                                            else
                                            {
                                                Update = false;
                                            }
                                            if (DeleteRow_flag == true)
                                            {
                                                General.Insert_Update_Delete("Delete from purchasesub where InvId = " + Variabl.gInvIdGrid + " and ItemId = " + Variabl.gGridRowItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());

                                            }

                                            // This Code is  to Read and Update to PurchPOsub from Previous data table before Updateing.
                                            //objPurchaseGRN.ReadGridSalesLabourGRNPreTable((txtInvId.Text).Trim(),Update);

                                            //if ((new_flag == false))
                                            //{
                                            //    Delete_Details_InvId_from_DB();
                                            //}


                                            objPurchaseGRN.update_dele_with_purchPO(objVPurchaseGRN);
                                            objPurchaseGRN.delete_details_PurchId_from_DB(objVPurchaseGRN);
                                        }


                                        if (btnEdit.Enabled == true)
                                        {
                                            Update = true;
                                        }
                                        else
                                        {
                                            Update = false;
                                        }

                                        // This code is to save And update the updatedGrid to the PurchseSub table.
                                        objPurchaseGRN.SaveGridPurchaseGRNUpdated(PurchaseGRNGRNGridDetails, (txtInvId.Text).Trim(), Update);



                                        //objPurchaseGRN.SaveGridPurchaseGRN(PurchaseGRNGRNGridDetails, (txtInvId.Text).Trim(), PO, Update);

                                        MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                        SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));
                                        //SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                                        ClearFields();



                                    }
                                }

                                else
                                {
                                    MessageBox.Show(Form.ActiveForm, "Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                }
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


        public void Delete_Details_InvId_from_DB()
        {
            General.Insert_Update_Delete("delete from PurchaseSub where InvID=" + txtInvId.Text);
        }

        public bool isvalid()
        {
            if (string.IsNullOrEmpty(cmbVendorId.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Vendor name!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbVendorId.Enabled == true)
                {
                    cmbVendorId.Focus();
                }
                return false;
            }
            else if (txtInvId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Invoice No should not be empty...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtInvId.Focus();
                return false;
            }
            else if (Convert.ToInt32(cmbAddToStore.SelectedValue) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Store!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbAddToStore.Focus();
                return false;
            }
            else if (txtDCNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "DC No. should not be empty...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtInvId.Focus();
                return false;
            }

            else if (cmbPONo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Po No should not be empty Select the Po Number From the List ...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbPONo.Focus();
                return false;
            }
            else if (Convert.ToInt32(cmbCustomer.SelectedValue) ==0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Customer!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbPONo.Focus();
                return false;
            }


            //else if (cmbTransport.Text== "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "Transport should not be empty...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    cmbTransport.Focus();
            //    return false;
            //}
            //else if (cmbVehicleNo.SelectedValue == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "Vehicle No should not be empty...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    cmbVehicleNo.Focus();
            //    return false;
            //}


            //else if (cmbFromPlace.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "FromPlace No should not be empty...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    cmbFromPlace.Focus();
            //    return false;
            //}
            //else if (cmbToPlace.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, " To Place No should not be empty...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    cmbToPlace.Focus();
            //    return false;
            //}
            //else if (txtRemarks.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, " Remarks should not be empty...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtRemarks.Focus();
            //    return false;
            //}

            //else if (dGridDetails.RowCount == 0)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please! Select the Items.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            //    return false;
            //}



            else if (Get_Valid_For_Grid() == false)
            {
                return false;
            }

            // else if (check_For_DuplicationVendor() == true)
            //{
            //    MessageBox.Show(Form.ActiveForm, "A Record with same Vendor  already exists ...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    return false;
            //}
            else
            {
                return true;
            }
            // return true;

        }

        private bool Get_Valid_For_Grid()
        {
            bool NoneSelected = false;
            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            {
                if (Convert.ToBoolean(dGridDetails.Rows[i].Cells["Selected"].Value.ToString()) == false)
                {
                    NoneSelected = true;
                }
                else
                {
                    NoneSelected = false;
                    break;
                }
            }
            if (NoneSelected == true)
            {
                MessageBox.Show(Form.ActiveForm, "Select atleast one row to save!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            {
                if (Convert.ToBoolean(dGridDetails.Rows[i].Cells["Selected"].Value.ToString()) == true)
                { 
                    for (int j = 0; j <= dGridDetails.Columns.Count - 1; j++)
                    {
                        if (dGridDetails.Columns[j].Index == dGridDetails.Columns["QtyDN"].Index)
                        {
                            if (General.Val(dGridDetails.Rows[i].Cells["QtyDN"].Value.ToString()) == 0)
                            {
                                MessageBox.Show(Form.ActiveForm, "Qty can not be 0 in Row " + Convert.ToInt32(i + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                return false;
                            }
                        }

                        

                    }
                }
                
            }
            //if (General.GridChk_Dupl_2Cols2(dGridDetails, "BatchNo", "ItemId") == false)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Item and Batch No can not be repeated", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    return false;
            //}
            return true;

        }

        public bool check_For_DuplicationGRRNo()
        {

            int CurrentYear1 = 0;
            int CurrentYear2 = 0;
            int CustId = 0;
            CurrentYear1 = General.get_FinYear(dtpPurchaseGRNNo.Value);
            CurrentYear2 = CurrentYear1 + 1;
            CustId = Variabl.gVendId;
            if (General.Chk_Rec_Exist("select count(*) from Purchase where InvId='" + txtInvId.Text.Replace("'", "''") + "'   and   VendId= " + Variabl.gVendId + " and  GRNDate between '4/1/" + CurrentYear1.ToString() + "' and '3/31/" + CurrentYear2.ToString() + " 23:59'") == true)
            {
                MessageBox.Show(Form.ActiveForm, " A Record with same GRRNO No. already exists with this Vendor !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return true;
            }

            return false;
        }
        public bool check_For_DuplicationVendor()
        {
            string tQuery = "";
            //if (new_flag == true)

            //    tQuery = "select count(*) from Purchase where VendId=" + cmbVendorId.SelectedValue + " and InvId=" + txtInvId.Text + "";
            //else
            //    //tQuery = "select count(*) from Purchase where VendId=" + cmbVendorId.SelectedValue + " and InvId='" + (txtInvId.Text) + "'";
            //    ////tQuery = "select count(*) from Purchase where VendId=" + cmbVendorId.SelectedValue + " and InvId='" + (txtInvId.Text) + "' and InvDate=" + dtpInvDate.Value.ToString("yyyy/MM/dd hh:mm:ss") + " and InvId <>" + txtInvId.Text;
            if (General.Chk_Rec_Exist("select count(*) from Purchase where VendId=" + cmbVendorId.SelectedValue + " and DcNo=" + txtDCNo.Text + "") == true)
                return true;
            else
                return false;
        }

        public void getGvDetailsIntoTable()
        {
            clsPurchaseGRN objPurchaseGRN = new clsPurchaseGRN();
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {

                    PurchaseGRNGRNGridDetails.Rows[i]["InvId"] = dGridDetails.Rows[i].Cells["InvId"].Value;
                    PurchaseGRNGRNGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    //PurchaseGRNGRNGridDetails.Rows[i]["ItemName"] = dGridDetails.Rows[i].Cells["ItemId"].Value;   
                    PurchaseGRNGRNGridDetails.Rows[i]["GRNNo"] = dGridDetails.Rows[i].Cells["GRNNo"].Value;
                    PurchaseGRNGRNGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    PurchaseGRNGRNGridDetails.Rows[i]["QtyDN"] = dGridDetails.Rows[i].Cells["QtyDN"].Value;
                    PurchaseGRNGRNGridDetails.Rows[i]["QtyRecd"] = dGridDetails.Rows[i].Cells["QtyRecd"].Value;
                    PurchaseGRNGRNGridDetails.Rows[i]["POBalQty"] = dGridDetails.Rows[i].Cells["POBalQty"].Value;
                    PurchaseGRNGRNGridDetails.Rows[i]["QtyToStock"] = dGridDetails.Rows[i].Cells["QtyToStock"].Value;
                    PurchaseGRNGRNGridDetails.Rows[i]["BatchNo"] = dGridDetails.Rows[i].Cells["BatchNo"].Value;
                    PurchaseGRNGRNGridDetails.Rows[i]["WONo"] = dGridDetails.Rows[i].Cells["WONo"].Value;
                    PurchaseGRNGRNGridDetails.Rows[i]["Remarks"] = dGridDetails.Rows[i].Cells["Remarks"].Value;
                    PurchaseGRNGRNGridDetails.Rows[i]["ForPartId"] = dGridDetails.Rows[i].Cells["ForPartId"].Value;

                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public void ViewFunction()
        {
            try
            {
                clsPurchaseGRN objPurchaseGRN = new clsPurchaseGRN();
                clsVPurchaseGRN objVPurchaseGRN = new clsVPurchaseGRN();
                new_flag = false;
                if (objPurchaseGRN.CountEnquiryDetails() == true)
                {
                    Variabl.gViewForm = "frmPurchaseGRN";
                    FrmView cfFrmView = new FrmView();
                    cfFrmView.StartPosition = FormStartPosition.CenterParent;
                    cfFrmView.ShowDialog(this);
                    if (Variabl.gIdSelection == true)
                    {
                        txtInvId.Text = Variabl.gViewValue;
                        objVPurchaseGRN = objPurchaseGRN.GetPurchaseGRN((txtInvId.Text).Trim());
                        if (objVPurchaseGRN.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVPurchaseGRN.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVPurchaseGRN.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVPurchaseGRN.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVPurchaseGRN.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVPurchaseGRN.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }
                        General.Load_Combo(cmbVendorId, "select distinct(V.VendId),V.VendName from Vendor V,PurchPO PO,purchposub POS where PO.VendId = V.VendId and PO.POId = POS.POId  ");

                        //cmbPONo.Text = objVPurchaseGRN.PONo.ToString();
                        dtpPONo.Text = objVPurchaseGRN.dtpPONo.ToString();
                        txtDCNo.Text = objVPurchaseGRN.DCNo.ToString();
                        dtpDCNo.Text = objVPurchaseGRN.dtpDCNo.ToString();
                        dtpPurchaseGRNNo.Text = objVPurchaseGRN.dtpPurchaseGRNNo.ToString();
                        txtRemarks.Text = objVPurchaseGRN.Remarks.ToString();
                        cmbAddToStore.Text = objVPurchaseGRN.AdToStore.ToString();
                        cmbAddToStore.Text = General.Retrieve_Name("select StoreName from stores where Id=" + objVPurchaseGRN.AdToStore + "");
                        txtPrefix.Text = objVPurchaseGRN.Prefix;
                        Variabl.gVendId = objVPurchaseGRN.VendorId;
                       
                        cmbVendorId.SelectedValue = objVPurchaseGRN.VendorId.ToString();
                        cmbVendorId_SelectionChangeCommitted(null, null);
                        cmbPONo.SelectedValue = objVPurchaseGRN.PONo.ToString();
                        txtGRNo.Text = objVPurchaseGRN.PurchaseGRNNo.ToString();
                        //string vid = General.Retrieve_Name("select VendName from vendor where VendId=" + objVPurchaseGRN.VendorId + "");
                        //cmbVendorId.Text = vid.ToString();
                        txtInvId.Text = objVPurchaseGRN.InvId.ToString();
                        Variabl.InvId = Convert.ToInt32(objVPurchaseGRN.InvId);
                        Variabl.gPOId = Convert.ToInt32(cmbPONo.SelectedValue).ToString();
                        Variabl.gGrngridchildPoNo = Convert.ToInt32(cmbPONo.SelectedValue);
                        Variabl.gGrngridchildInvId = Convert.ToInt32(txtInvId.Text);
                        Variabl.gGrngridchildDcNo = (txtDCNo.Text).Trim();
                        cmbTransport.Text = objVPurchaseGRN.ModeOfTrans;
                        cmbFromPlace.Text = objVPurchaseGRN.FromPlace.ToString();
                        cmbToPlace.Text = objVPurchaseGRN.ToPlace.ToString();
                        cmbVehicleNo.Text = objVPurchaseGRN.VehicleNo.ToString();
                        cmbCustomer.SelectedValue = objVPurchaseGRN.ForCustId;
                        //if (objVPurchaseGRN.DirectInward == true)
                        //    chkDirectInwardEntry.Checked = true;
                        //else
                        //    chkDirectInwardEntry.Checked = false;

                        PurchaseGRNGRNGridDetails = objPurchaseGRN.GetGridPPurchaseGRN(txtInvId.Text);
                        dGridDetails.DataSource = PurchaseGRNGRNGridDetails;
                        dGridDetails.Columns["DGRN"].Visible = true;
                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            dGridDetails.Rows[i].Cells["Selected"].Value = true;
                            int tItemId = Convert.ToInt32(PurchaseGRNGRNGridDetails.Rows[i]["ItemId"]);
                            //if (General.Retrieve_Id("Select CategoryCode from Item where ItemId = " + tItemId) == 1)
                            //    btnWoNo.Visible = true;   //Only Raw Materials can have Work Order Numbers
                            //else
                            //    btnWoNo.Visible = false;
                            DataTable table = new DataTable();
                            table = objPurchaseGRN.LoadItemCodeName(tItemId);
                            dGridDetails.Rows[i].Cells["QtyToStock"].Value = PurchaseGRNGRNGridDetails.Rows[i]["QtyRecd"];
                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"];
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"];
                                dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                                double POBalQty = General.Retrieve_Id("select QtyToReci from PurchPOsub where ItemId= " + tItemId + " And POId = " + Variabl.gPOId + " and ForPartId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value +"  ");
                                dGridDetails.Rows[i].Cells["POBalQty"].Value = POBalQty;
                                dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" + General.Retrieve_Name("select FTCode from item where ItemId = " + tItemId + " ");
                               int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                                if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + tItemId) == CatgoryIdForRM)
                                {
                                    dGridDetails.Rows[i].Cells["DGRN"].ReadOnly = false;
                                    dGridDetails.Columns["DGRN"].Visible = true;
                                    dGridDetails.Columns["RMSize"].Visible = true;
                                    int PartShapeId = 0;
                                    PartShapeId = General.Retrieve_Id("Select  PartFormId from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value);

                                    if (PartShapeId == 0)
                                    {
                                        dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT(RawMaterialSize_L,'X',RawMaterialSize_W,'X',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                    }

                                    else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cuboid")
                                    {
                                        int CheckVAlues = General.Retrieve_Id("Select CheckValue from Item Where ItemId = '" + dGridDetails.Rows[i].Cells["ItemId"].Value + "'");
                                        if (CheckVAlues == 1)
                                        {
                                            dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT('L ','',RawMaterialSize_L,'(L) ','X','W ','',RawMaterialSize_W,'(LT) ','X','T ','',RawMaterialSize_T,'(ST) ') from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                        }
                                        else
                                        {
                                            dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT('L ',RawMaterialSize_L,'X','W ',RawMaterialSize_W,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                        }

                                        //dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RawMaterialSize_L,'X','W ',RawMaterialSize_W,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartId"].Value).ToString();
                                    }
                                    else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cylinder")
                                    {
                                        dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT('OD ',RawMaterialSize_W,'X','L ',RawMaterialSize_L,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                    }
                                    else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Tube")
                                    {
                                        dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT('OD ',RawMaterialSize_W,'X','ID ',RawMaterialSize_T,'X','L ',RawMaterialSize_L) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                    }
                                    dGridDetails.Rows[i].Cells["RMSize"].Value = dGridDetails.Rows[i].Cells["RMSize"].Value + Environment.NewLine + "Unit:" +
                                                 General.Retrieve_Name("Select DrawingUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);

                                    //dGridDetails.Columns["Length"].Visible = true;
                                    //dGridDetails.Columns["Width"].Visible = true;
                                    //dGridDetails.Columns["Thickness"].Visible = true;
                                    //dGridDetails.Rows[i].Cells["Length"].Value = General.Retrieve_Id("Select RawMaterialSize_L from Item Where ItemId =" + tItemId).ToString();
                                    //dGridDetails.Rows[i].Cells["Width"].Value = General.Retrieve_Id("Select RawMaterialSize_W from Item Where ItemId =" + tItemId).ToString();
                                    //dGridDetails.Rows[i].Cells["Thickness"].Value = General.Retrieve_Id("Select RawMaterialSize_T from Item Where ItemId =" + tItemId).ToString();
                                    
                                }
                                else
                                {
                                    dGridDetails.Rows[i].Cells["DGRN"].ReadOnly = true;
                                    dGridDetails.Columns["DGRN"].Visible = false;
                                    dGridDetails.Columns["RMSize"].Visible = false;
                                   // dGridDetails.Columns["FTCode"].Visible = true;
                                    dGridDetails.Rows[i].Cells["RMSize"].Value = "0";
                                    dGridDetails.Rows[i].Cells["BatchNo"].ReadOnly = false;





                                    //dGridDetails.Columns["Length"].Visible = false;
                                    //dGridDetails.Columns["Width"].Visible = false;
                                    //dGridDetails.Columns["Thickness"].Visible = false;
                                    //dGridDetails.Rows[i].Cells["Length"].Value = "0";
                                    //dGridDetails.Rows[i].Cells["Width"].Value = "0";
                                    //dGridDetails.Rows[i].Cells["Thickness"].Value = "0";
                                }
                                dGridDetails.Rows[i].Cells["BatchNo"].ReadOnly = false;
                            }
                            //int Pblqty = General.Retrieve_Id("select QtyToReci from PurchPOsub whereItemCode= " +tItemId + "");

                        }


                        //SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                        btnDelete.Enabled = true;
                        btnQuit.Enabled = true;
                        btnReset.Enabled = true;
                        btnEdit.Enabled = true;
                        btnView.Enabled = false;

                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        private void btnView_Click(object sender, EventArgs e)
        {
            LoadDefaults();

            ViewFunction();
            
        }


        private void funDelete()
        {
            try
            {
                clsPurchaseGRN objPurchaseGRN = new clsPurchaseGRN();
                clsVPurchaseGRN objVPurchaseGRN = new clsVPurchaseGRN();

                getGvDetailsIntoTable();
                objVPurchaseGRN = objPurchaseGRN.GetPurchaseGRN((txtInvId.Text).Trim());
                if (objPurchaseGRN.chk_for_modi_or_Del("Deletion", objVPurchaseGRN) == true)
                {

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        objPurchaseGRN.update_dele_with_purchPO(objVPurchaseGRN);
                        //     objPurchaseGRN.delete_details_PurchId_from_DB(objVPurchaseGRN);
                        //  objPurchaseGRN.update_dele_with_purchPO(objVPurchaseGRN);

                        objPurchaseGRN.delete_STN_rec(objVPurchaseGRN);
                        if (objPurchaseGRN.DeletePurchaseGRN(txtInvId.Text.Trim()) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            funClear();
                            btnAdd.Enabled = true;
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void funClear()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));
            //ClearFields();
            //General.ClearControls(this);
            new_flag = false;
            txtInvId.Text = "";
            cmbPONo.Text = "";
            cmbVendorId.Text = "";
            txtGRNNo.Text = "";
            txtDCNo.Text = "";
            txtRemarks.Text = "";
            cmbVehicleNo.Text = "";
            cmbFromPlace.Text = "";
            cmbToPlace.Text = "";
            PurchaseGRNGRNGridDetails = General.Clear_Grid("PurchaseSub", "InvId");
            dGridDetails.AutoGenerateColumns = false;
            dGridDetails.DataSource = PurchaseGRNGRNGridDetails;
        }



        private void btnEditRow_Click(object sender, EventArgs e)
        {
            clsPurchaseGRN objPurchaseGRN = new clsPurchaseGRN();
            clsVPurchaseGRN objVPurchaseGRN = new clsVPurchaseGRN();

            if ((dGridDetails.CurrentRow.Index <= -1))
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value);
            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            Variabl.gInvIdGrid = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InvId"].Value);
            Variabl.gGrngridchildPoNo = Convert.ToInt32(cmbPONo.SelectedValue);
            Variabl.gGrngridchildInvId = Convert.ToInt32(txtInvId.Text);
            Variabl.gGrngridchildDcNo = (txtDCNo.Text).Trim();


            chFrmPurchaseGRNGridDetails.QtyDN = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyDN"].Value);
            chFrmPurchaseGRNGridDetails.QtyRecd = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyRecd"].Value);
            chFrmPurchaseGRNGridDetails.QtyToStock = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyToStock"].Value);
            chFrmPurchaseGRNGridDetails.PoBalQTy = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value);
            //chFrmPurchaseGRNGridDetails.WoNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["WONo"].Value);
            chFrmPurchaseGRNGridDetails.BatchNo = Convert.ToString(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BatchNo"].Value);
            chFrmPurchaseGRNGridDetails.Remarks = Convert.ToString(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Remarks"].Value);

            chFrmPurchaseGRNGridDetails.StartPosition = FormStartPosition.CenterParent;
            chFrmPurchaseGRNGridDetails.ShowDialog(this);
            if (chFrmPurchaseGRNGridDetails.ItemId > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    int tItemId = Convert.ToInt32(PurchaseGRNGRNGridDetails.Rows[i]["ItemId"]);
                    DataTable table = new DataTable();
                    table = objPurchaseGRN.LoadItemCodeName(tItemId);

                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"];
                        dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"];

                    }

                }
            }
        }

        private void btnQuit_Click_1(object sender, EventArgs e)
        {
            General.CloseForm(this);

        }

        private void btnReset_Click_1(object sender, EventArgs e)
        {
            funClear();
        }

        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.ColumnIndex == dGridDetails.Columns["DGRN"].Index && e.RowIndex >= 0)
            {

                Variabl.gSLNO = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value);
                Variabl.gPartNo = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value.ToString();
                Variabl.gGrngridchildInvId = Convert.ToInt32(txtInvId.Text);
                Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString(); ;
                Variabl.gItemName = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value.ToString();
                //Variabl.gQtyDN = Convert.ToDouble(txtQtyDN.Text);

                FrmPurchaseDGRNGridDetails chFrmPurchaseDivideGRN = new FrmPurchaseDGRNGridDetails();
                chFrmPurchaseDivideGRN.StartPosition = FormStartPosition.CenterParent;
                chFrmPurchaseDivideGRN.ShowDialog(this);
            }

            //try
            //{
            //    clsPurchaseGRN objPurchaseGRN = new clsPurchaseGRN();
            //    clsVPurchaseGRN objVPurchaseGRN = new clsVPurchaseGRN();

            //    int tItemId = 0;
            //    string tItemCode = "";
            //    Variabl.gPurchaseGRNIDItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            //    Variabl.gPurchaseGRNIDId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["EnquiryId"].Value);
            //    if (dGridDetails.CurrentCell.ColumnIndex == 0) //To dispaly More Details
            //    {
            //        frmPurchaseGRN cfFrmPurchaseGRNDetails = new frmPurchaseGRN();
            //        var i = dGridDetails.SelectedCells[0].RowIndex;
            //        var r = dGridDetails.Rows[i];
            //        cfFrmPurchaseGRNDetails.StartPosition = FormStartPosition.Manual;
            //        cfFrmPurchaseGRNDetails.ShowDialog(this);
            //    }
            //}


            //catch (Exception ee)
            //{
            //    MessageBox.Show(ee.Message);
            //}
        }



        private void cmbVendorId_SelectionChangeCommitted(object sender, EventArgs e)
        {
            {
                DataTable table;
                string PONo = "";
                if (cmbVendorId.SelectedIndex >= 0)
                {
                    if (btnAdd.Text == "&Save")
                        General.Load_Combo(cmbPONo, "select distinct(PO.POId),PO.PONo from PurchPO PO,purchposub POS where POS.QtyToReci > 0 and PO.POId = POS.POId and  PO.ApprovedBy > 0 and PO.VendId= " + cmbVendorId.SelectedValue + " ");
                    else
                        General.Load_Combo(cmbPONo, "select POId,PONo from PurchPO where VendId= " + cmbVendorId.SelectedValue + "  ");


                }
                unfreeze_controls(true);


            }

            {
                if (!string.IsNullOrEmpty(cmbVendorId.Text) && cmbVendorId.SelectedIndex > -1 && cmbVendorId.Text != "System.Data.DataRowView")
                {

                    DataTable Table = General.Get_DBRec_Details("Select * from Vendor Where VendName = '" + cmbVendorId.Text + "'");
                    Variabl.VendId = Convert.ToInt16(Table.Rows[0]["VendId"]);
                    Variabl.gPurchaseVendor = (Table.Rows[0]["VendName"]).ToString();
                }

            }
        }
        private void cmbPONo_SelectionChangeCommitted(object sender, EventArgs e)
        {

            //DataRowView row = (DataRowView)cmbPONo.SelectedItem;
            //string PONo = row["PONo"].ToString();
            //Variabl.gPoNo = (Convert.ToInt32(row["PONo"]));
            
            dtpPONo.Value = Convert.ToDateTime(General.Retrieve_Name("select PODate from PurchPO where POId=" + Convert.ToInt32(cmbPONo.SelectedValue) + ""));
            int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
            int FirstItemId = General.Retrieve_Id("Select ItemId from PurchPOSub Where POId=" + cmbPONo.SelectedValue);
            if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + FirstItemId) != CatgoryIdForRM)
            { 
                //Load items to Grid from PurchasePO
                //General.Get_DBRec_BindGrid(dGridDetails, "Select Distinct PO.POId as PoId,POS.ItemId as ItemId,POS.ForPartId as ForPartId,POS.QtyToReci as QtyDN, POS.QtyToReci as QtyRecd,POS.QtyToReci as QtyToStock, " +
                //    "POS.QtyToReci as POBalQty from PurchPO PO, PurchPOSub POS Where POS.POId = PO.POId and POS.QtyToReci>0 and PO.POId = " + cmbPONo.SelectedValue);
                General.Get_DBRec_BindGrid(dGridDetails, "Select Distinct PO.POId as PoId,POS.ItemId as ItemId,POS.ForPartId as ForPartId,0 as QtyDN, 0 as QtyRecd,0 as QtyToStock, " +
               "POS.QtyToReci as POBalQty,POS.QtyToReci as POQty from PurchPO PO, PurchPOSub POS Where POS.POId = PO.POId and POS.QtyToReci>0 and PO.POId = " + cmbPONo.SelectedValue);
                (txtInvId.Text).ToString();

                for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                {
                    dGridDetails.Rows[i].Cells["Selected"].Value = false;
                    dGridDetails.Rows[i].Cells["InvId"].Value = (txtInvId.Text).ToString();
                    dGridDetails.Rows[i].Cells["GRNNo"].Value = (txtGRNNo.Text).ToString();
                    dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value);

                    //int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                    //if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value) == CatgoryIdForRM)
                    //{
                    //    dGridDetails.Columns["Length"].Visible = true;
                    //    dGridDetails.Columns["Width"].Visible = true;
                    //    dGridDetails.Columns["Thickness"].Visible = true;
                    //    dGridDetails.Rows[i].Cells["Length"].Value = General.Retrieve_Id("Select RawMaterialSize_L from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                    //    dGridDetails.Rows[i].Cells["Width"].Value = General.Retrieve_Id("Select RawMaterialSize_W from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                    //    dGridDetails.Rows[i].Cells["Thickness"].Value = General.Retrieve_Id("Select RawMaterialSize_T from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                    //}
                    //else
                    //{
                    //    dGridDetails.Columns["Length"].Visible = false;
                    //    dGridDetails.Columns["Width"].Visible = false;
                    //    dGridDetails.Columns["Thickness"].Visible = false;
                    //    dGridDetails.Rows[i].Cells["Length"].Value = "0";
                    //    dGridDetails.Rows[i].Cells["Width"].Value = "0";
                    //    dGridDetails.Rows[i].Cells["Thickness"].Value = "0";
                    //}

                    CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                    if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value) == CatgoryIdForRM)
                    {

                        dGridDetails.Columns["FTCode"].Visible = false;
                        dGridDetails.Columns["RMSize"].Visible = true;
                        int PartShapeId = 0;
                        PartShapeId = General.Retrieve_Id("Select  PartFormId from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        if (PartShapeId == 0)
                        {
                            dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT(RawMaterialSize_L,'X',RawMaterialSize_W,'X',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                        }
                        else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cuboid")
                        {
                            int CheckVAlues = General.Retrieve_Id("Select CheckValue from Item Where ItemId = '" + dGridDetails.Rows[i].Cells["ForPartId"].Value + "'");
                            if (CheckVAlues == 1)
                            {
                                dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT('L ','',RawMaterialSize_L,'(L) ','X','W ','',RawMaterialSize_W,'(LT) ','X','T ','',RawMaterialSize_T,'(ST) ') from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                            }
                            else
                            {
                                dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT('L ',RawMaterialSize_L,'X','W ',RawMaterialSize_W,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                            }

                        }
                        else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cylinder")
                        {
                            dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT('OD ',RawMaterialSize_W,'X','L ',RawMaterialSize_L,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                        }
                        else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Tube")
                        {
                            dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT('OD ',RawMaterialSize_W,'X','ID ',RawMaterialSize_T,'X','L ',RawMaterialSize_L) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                        }
                        dGridDetails.Rows[i].Cells["RMSize"].Value = dGridDetails.Rows[i].Cells["RMSize"].Value + Environment.NewLine + "Unit:" +
                                           General.Retrieve_Name("Select DrawingUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);


                    }

                    else
                    {

                        dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" + General.Retrieve_Id("Select FTCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString("000000");

                        dGridDetails.Columns["RMSize"].Visible = false;
                        dGridDetails.Columns["FTCode"].Visible = true;

                        dGridDetails.Rows[i].Cells["RMSize"].Value = "0";

                    }
                }



            }
            Set_Grid_State();
            dGridDetails.Columns["MillReport_coc"].ReadOnly = false;
            dGridDetails.Columns["BatchNo"].ReadOnly = false;
            //dGridDetails.Columns["Selected"].ReadOnly = false;
            //PurchaseGRNGRNGridDetails = General.Clear_Grid("PurchaseSub", "InvId");
            //PurchaseGRNGRNGridDetails.Columns.Add("ItemCode");
            //PurchaseGRNGRNGridDetails.Columns.Add("ItemName");
            //dGridDetails.AutoGenerateColumns = false;
            //dGridDetails.DataSource = PurchaseGRNGRNGridDetails;


        }

        private void Set_Grid_State()
        {
            dGridDetails.ReadOnly = false;
            for (int j = 0; j <= dGridDetails.Columns.Count - 1; j++)
            {
                dGridDetails.Columns["Selected"].ReadOnly = false;
                if (dGridDetails.Columns[j].Index == dGridDetails.Columns["QtyDN"].Index | dGridDetails.Columns[j].Index == dGridDetails.Columns["QtyRecd"].Index |
                    dGridDetails.Columns[j].Index == dGridDetails.Columns["Remarks"].Index | dGridDetails.Columns[j].Index == dGridDetails.Columns["BatchNo"].Index)
                    dGridDetails.Columns[j].ReadOnly = false;
                else
                    dGridDetails.Columns[j].ReadOnly = true;

            }
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            funDelete();
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            clsPurchaseGRN objPurchaseGRN = new clsPurchaseGRN();
            clsVPurchaseGRN objVPurchaseGRN = new clsVPurchaseGRN();
            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {


                {
                    Variabl.gInvIdGrid = Convert.ToInt32(txtInvId.Text);
                    Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);

                    //General.Insert_Update_Delete("Delete from purchasesub where InvId = " + Variabl.gInvIdGrid + " and ItemId = " + Variabl.gGridRowItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());

                    if (dGridDetails.CurrentRow.Index > -1)
                    {
                        DeleteRowUpdate((DataTable)dGridDetails.DataSource);
                        DeleteRow_flag = true;
                    }
                    //PurchaseGRNGRNGridDetails = objPurchaseGRN.GetGridPPurchaseGRN(txtInvId.Text.Trim());

                    //dGridDetails.DataSource = PurchaseGRNGRNGridDetails;
                    //for (int i = 0; i < dGridDetails.Rows.Count; i++)
                    //{
                    //    int tItemId = Convert.ToInt32(PurchaseGRNGRNGridDetails.Rows[i]["ItemId"]);
                    //    DataTable table = new DataTable();
                    //    table = objPurchaseGRN.LoadItemCodeName(tItemId);

                    //    if (table.Rows.Count > 0)
                    //    {
                    //        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"];
                    //        dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"];

                    //    }

                    //}


                }

            }
        }
        private void DeleteRowUpdate(DataTable dGridDtailT)
        {
            clsPurchPO objPurchPO = new clsPurchPO();
            //General.Insert_Update_Delete("Delete from purchposub where POId = " + Variabl.gPOId + " and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
            DataRow dRow;
            dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            int Index = Convert.ToInt32(dGridDetails.CurrentRow.Index);
            dGridDtailT.Rows.RemoveAt(Index);

            dGridDetails.DataSource = dGridDtailT;
        }

        private void cmbPONo_SelectedIndexChanged(object sender, EventArgs e)
        {


            //  IsPoAvail();

        }

        private bool ValidationBeforeEdit()
        {
            if (General.Chk_Rec_Exist(" Select * from Purchase where SCNPurchaseId > 0 and InvId = " + Variabl.InvId + "") == true)
            {
                MessageBox.Show(Form.ActiveForm, "Modification not allowed , since Store Credit Note  already raised for this GRN!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (General.Chk_Rec_Exist(" Select * from Purchase where InvId = " + Variabl.InvId + " and  InvNo is not null") == true)
            {
                MessageBox.Show(Form.ActiveForm, "Modification not allowed , since Invoice was made against this GRN!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (General.Chk_Rec_Exist(" Select * from Purchase where InvId = " + Variabl.InvId + " and  TotVal <> Balance") == true)
            {
                MessageBox.Show(Form.ActiveForm, "Modification is not Allowed in this context.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return false;
            }
            else
            {
                return true;
            }

        }

        private void dGridDetails_RowStateChanged(object sender, System.Windows.Forms.DataGridViewRowStateChangedEventArgs e)
        {
            dGridAddSlno();
        }

        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells["SlNo"].Value = i.ToString();
            }
        }



        private void txtmodifiedby_Click(object sender, EventArgs e)
        {

        }

        private void lblModifiedBy_Click(object sender, EventArgs e)
        {

        }

        private void btnWoNo_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbCustomer.SelectedValue) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Customer in order to generate the WorkOrder !", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbAddToStore.Focus();
            }
            else
            {
                newWorkOrder_Generation();

            }

            
               
            

               
        }

        private void WorkOrder_Generation()
        {
            string WorkOrderNo = "";
            string Slno = "";
            string tmpyear = "";
            string CustCode = "";
            int ItemId = 0;
            string CompRefCode = "";
            //Dim i As Integer
            //Dim j As Integer
            int tmp = 0;
            int tmp1 = 0;
            string OPCode = "";
            string nt = "";
            string Ref = "";
            string cmpref = "";
            string strWoNo = "";
            string WorkOrderNoFromMfg = "";
            string SLNO2 = "";
            string SlWo;
            if (new_flag == false)
            {
                WorkOrderNo = General.Retrieve_Name("Select WONO from DcIncomingSub where DcId =(Select Max(DcId) from DcIncomingSub where WONO<>'') And SlNo=(select Max(SlNo) from DcIncomingSub where WONo <> '' And DcId =(select Max(DcId) from DcIncomingSub where WONO<>'') )");
                if (WorkOrderNo != "")
                {
                    strWoNo = WorkOrderNo.Substring(0, 1);
                    //SlWo = strWoNo.Substring(4,5);
                    //SlWo = Convert.ToDouble();
                    Slno = (Convert.ToDouble(strWoNo) + 1).ToString();
                }
                else
                {
                    Slno = "1";
                }

                //WorkOrderNoFromMfg = General.Retrieve_Name("Select WONO from ProdnIWOIssSub where DcId =(select Max(DcId) from ProdnIWOIssSub where WONO<>'') And SlNo=(select Max(SlNo) from ProdnIWOIssSub where WONo <> '' And DcId =(select Max(DcId) from ProdnIWOIssSub where WONO<>''))");
                WorkOrderNoFromMfg = General.Retrieve_Name("Select WONO from PurchaseSub where InvId =(select Max(InvId) from PurchaseSub where WONO<>'') And SlNo=(select Max(SlNo) from PurchaseSub where WONo <> '' And InvId =(select Max(InvId) from PurchaseSub where WONO<>''))");
                if (WorkOrderNoFromMfg != "")
                {
                    strWoNo = WorkOrderNo.Substring(0, 1);
                    //SlWo = strWoNo.Substring(4, 5);
                    //SlWo = Convert.ToDouble();
                    Slno = (Convert.ToDouble(strWoNo) + 1).ToString();

                }
                else
                {
                    SLNO2 = "1";
                }

                if (Convert.ToDouble(Slno) < Convert.ToDouble(SLNO2))
                {
                    Slno = SLNO2;
                }


            }
            else
            {
                int DcId = General.Retrieve_Id("Select Max(DcId) from DcIncomingSub");
                //WorkOrderNo = General.Retrieve_Name("Select WONO from DcIncomingSub where DcId = " + Convert.ToInt32(txtDcId.Text) + " And SlNo=(select Max(SlNo) from DcIncomingSub where WONo <> '' And DcId =" + Convert.ToInt32(txtDcId.Text) + " )");
                WorkOrderNo = General.Retrieve_Name("Select WONO from DcIncomingSub where DcId = " + DcId + " And SlNo=(select Max(SlNo) from DcIncomingSub where WONo <> '' And DcId =" + DcId + " )");
                //if (WorkOrderNo != "")
                //{
                strWoNo = WorkOrderNo.Substring(0, 1);

                Slno = (Convert.ToDouble(strWoNo)).ToString();

                //}
            }

            string SearchedItemCode = "";
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                string CurrentItemCode = "";
                int count = 0;
                //int TestPos = 0;
                //tmpyear = Right(clsobj.get_FinYear(Date) + 1, 2)

                // tmpyear = Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Substring(Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Length - 2);
                CurrentItemCode = dGridDetails.Rows[i].Cells["ItemCodeOUT"].Value.ToString();
                if (SearchedItemCode.IndexOf(CurrentItemCode) + 1 < 1)
                {
                    SearchedItemCode = SearchedItemCode + CurrentItemCode + ",";
                    for (int j = 0; j < dGridDetails.Rows.Count; j++)
                    {
                        if (CurrentItemCode == dGridDetails.Rows[j].Cells["ItemCodeOUT"].Value.ToString())
                        {
                            count = count + 1;
                        }
                    }

                    for (int k = 0; k < dGridDetails.Rows.Count; k++)
                    {
                        if (count > 1)
                        {
                            if (CurrentItemCode == dGridDetails.Rows[k].Cells["ItemCodeOUT"].Value.ToString())
                            {

                                tmp = tmp + 1;
                                dGridDetails.Rows[k].Cells["ItemSlNo"].Value = Slno + "(" + tmp + ")";
                            }
                        }
                        else
                        {
                            if (CurrentItemCode == dGridDetails.Rows[k].Cells["ItemCodeOUT"].Value.ToString())
                            {
                                //tmp = tmp + 1;
                                dGridDetails.Rows[k].Cells["ItemSlNo"].Value = Slno;
                            }
                        }
                    }
                }

            }

            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                int PurchaseQuoteId= General.Retrieve_Id("Select IndentId from PurchPO Where PONo = " + cmbPONo.Text);
                int RefEnquiryId = General.Retrieve_Id("Select RefEnquiryId from PurchaseRFQ Where RfqId = (Select RfqId from PurchaseQuote Where QuoteId = " + PurchaseQuoteId);
                int CustId = General.Retrieve_Id("Select CustId from EnquirySales Where EnquiryId = " + RefEnquiryId);
                ItemId = General.Retrieve_Id("select ItemId from Item where ItemCode='" + dGridDetails.Rows[i].Cells["ItemCodeOUT"].Value + "'");
                CustCode = General.Retrieve_Name("select CustReff from Customer where CustId =" + cmbVendorId.SelectedValue + "");
                //CompRefCode = General.Retrieve_Name("select CompRefCode from ItemSub where ItemId =" + ItemId + " and NameId = " + cmbCustId.SelectedValue + " And ClassId=1");
                CompRefCode = General.Retrieve_Name("select CompRefCode from ItemSub where ItemId =" + ItemId + " and NameId = " + CustId + " And ClassId=1");
                //OPCode = General.Retrieve_Name("select OPCode from operations where OPNo = " + CmbOperations.SelectedValue + "");
                tmpyear = (Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Substring(Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Length - 2));
                if (CompRefCode == null)
                {

                    MessageBox.Show(Form.ActiveForm, "In order to generate Work Order No. please Assign Customer for This Item. For that Go to Item Master And Assign. ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    return;


                }


                else if (WorkOrderNo == "ConcRW")
                {
                    dGridDetails.Rows[i].Cells["WONo"].Value = dGridDetails.Rows[i].Cells["ItemSlNo"].Value + "-" + tmpyear + CompRefCode + "(RW)";
                }
                else
                {

                    dGridDetails.Rows[i].Cells["WONo"].Value = dGridDetails.Rows[i].Cells["ItemSlNo"].Value + "-" + tmpyear + CompRefCode;

                }



                if ((dGridDetails.Rows[i].Cells["BatchNo"].Value).ToString() == "")
                {
                    dGridDetails.Rows[i].Cells["BatchNo"].Value = "NO TRACE";
                }

                //Ref = General.Retrieve_Name("select CustReff from Customer where CustId =" + cmbCustId.SelectedValue + "");
                Ref = General.Retrieve_Name("select CustReff from Customer where CustId =" + CustId + "");
                //cmpref = CompRefCode.Substring(CompRefCode.Length - 4);


            }



        }

        private void dGridDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dGridDetails.IsCurrentCellDirty)
            {
                dGridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dGridDetails_CellValueChanged(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            if (dGridDetails.CurrentCell != null)
            {
                //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyRecd"].Value = General.Val(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyDN"].Value.ToString());
                if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["QtyDN"])
                {
                    if (General.Val(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyDN"].Value.ToString()) > General.Val(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POQty"].Value.ToString()))
                    {
                        MessageBox.Show(Form.ActiveForm, "Qty can not be more than PO Balance Qty in Row:" + (dGridDetails.CurrentRow.Index + 1).ToString(), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyDN"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POQty"].Value.ToString();
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyRecd"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POQty"].Value.ToString();
                        return;
                    }
                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyRecd"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyDN"].Value.ToString();
                }
                
            }
        }



        private void newWorkOrder_Generation()
        {
            string WorkOrderNo = "";
            string Slno = "";
            string tmpyear = "";
            string CustCode = "";
            int ItemId = 0;
            string CompRefCode = "";
            //Dim i As Integer
            //Dim j As Integer
            int tmp = 0;
            int tmp1 = 0;
            string OPCode = "";
            string nt = "";
            string Ref = "";
            string cmpref = "";
            string strWoNo = "";
            string WorkOrderNoFromMfg = "";
            string SLNO2 = "";
            string SlWo;
            int InvId;
            int RMItemId;
            int ForPartId;
            string batchno;
            string ItemSlNo = "";


            if (new_flag == false)
            {
                WorkOrderNo = General.Retrieve_Name("Select WONO from DcIncomingSub where DcId =(Select Max(DcId) from DcIncomingSub where WONO<>'') And SlNo=(select Max(SlNo) from DcIncomingSub where WONo <> '' And DcId =(select Max(DcId) from DcIncomingSub where WONO<>'') )");
                if (WorkOrderNo != "")
                {
                    strWoNo = WorkOrderNo.Substring(0, 1);
                    //SlWo = strWoNo.Substring(4,5);
                    //SlWo = Convert.ToDouble();
                    Slno = (Convert.ToDouble(strWoNo) + 1).ToString();
                }
                else
                {
                    Slno = "1";
                }

                //WorkOrderNoFromMfg = General.Retrieve_Name("Select WONO from ProdnIWOIssSub where DcId =(select Max(DcId) from ProdnIWOIssSub where WONO<>'') And SlNo=(select Max(SlNo) from ProdnIWOIssSub where WONo <> '' And DcId =(select Max(DcId) from ProdnIWOIssSub where WONO<>''))");
                WorkOrderNoFromMfg = General.Retrieve_Name("Select WONO from PurchaseSub where InvId =(select Max(InvId) from PurchaseSub where WONO<>'') And SlNo=(select Max(SlNo) from PurchaseSub where WONo <> '' And InvId =(select Max(InvId) from PurchaseSub where WONO<>''))");
                if (WorkOrderNoFromMfg != "")
                {
                    strWoNo = WorkOrderNo.Substring(0, 1);
                    //SlWo = strWoNo.Substring(4, 5);
                    //SlWo = Convert.ToDouble();
                    Slno = (Convert.ToDouble(strWoNo) + 1).ToString();

                }
                else
                {
                    SLNO2 = "1";
                }

                if (Convert.ToDouble(Slno) < Convert.ToDouble(SLNO2))
                {
                    Slno = SLNO2;
                }


            }
            else
            {
                int DcId = General.Retrieve_Id("Select Max(DcId) from DcIncomingSub");
                //WorkOrderNo = General.Retrieve_Name("Select WONO from DcIncomingSub where DcId = " + Convert.ToInt32(txtDcId.Text) + " And SlNo=(select Max(SlNo) from DcIncomingSub where WONo <> '' And DcId =" + Convert.ToInt32(txtDcId.Text) + " )");
                WorkOrderNo = General.Retrieve_Name("Select WONO from DcIncomingSub where DcId = " + DcId + " And SlNo=(select Max(SlNo) from DcIncomingSub where WONo <> '' And DcId =" + DcId + " )");
                //if (WorkOrderNo != "")
                //{
                strWoNo = WorkOrderNo.Substring(0, 1);

                Slno = (Convert.ToDouble(strWoNo)).ToString();

                //}
            }

            string SearchedItemCode = "";
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                 RMItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);

                int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + RMItemId) == CatgoryIdForRM)
                {



                    string CurrentItemCode = "";
                    int count = 0;
                    //int TestPos = 0;
                    //tmpyear = Right(clsobj.get_FinYear(Date) + 1, 2)

                    // tmpyear = Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Substring(Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Length - 2);
                    CurrentItemCode = dGridDetails.Rows[i].Cells["ItemCode"].Value.ToString() + dGridDetails.Rows[i].Cells["ForPartNo"].Value.ToString();
                    if (SearchedItemCode.IndexOf(CurrentItemCode) + 1 < 1)
                    {
                        SearchedItemCode = SearchedItemCode + CurrentItemCode + ",";
                        for (int j = 0; j < dGridDetails.Rows.Count; j++)
                        {
                            if (CurrentItemCode == (dGridDetails.Rows[j].Cells["ItemCode"].Value.ToString() + dGridDetails.Rows[j].Cells["ForPartNo"].Value.ToString()))
                            {
                                count = count + 1;
                            }
                        }

                        for (int k = 0; k < dGridDetails.Rows.Count; k++)
                        {

                            InvId = (Convert.ToInt32(txtInvId.Text));
                            RMItemId = Convert.ToInt32(dGridDetails.Rows[k].Cells["ItemId"].Value);
                            ForPartId = Convert.ToInt32(dGridDetails.Rows[k].Cells["ForPartId"].Value);
                            batchno = (dGridDetails.Rows[k].Cells["BatchNo"].Value).ToString();



                            int InwardInspectionId = General.Retrieve_Id("select InwardInspectionId from PurchaseSub where ItemId = " + RMItemId + " and  InvId = " + InvId + " and ForPartId = " + ForPartId + " and BatchNo = '" + batchno + "'  ");
                            if (InwardInspectionId > 0 && dGridDetails.Rows[k].Cells["WONo"].Value.ToString() == "")
                            {

                                if (count > 1)
                                {
                                    if (CurrentItemCode == (dGridDetails.Rows[k].Cells["ItemCode"].Value.ToString() + dGridDetails.Rows[k].Cells["ForPartNo"].Value.ToString()))
                                    {


                                        tmp = tmp + 1;
                                        dGridDetails.Rows[k].Cells["ItemSlNo"].Value = Slno + "(" + tmp + ")";




                                    }
                                }
                                else
                                {
                                    if (CurrentItemCode == (dGridDetails.Rows[k].Cells["ItemCode"].Value.ToString() + dGridDetails.Rows[k].Cells["ForPartNo"].Value.ToString()))
                                    {
                                        //tmp = tmp + 1;
                                        dGridDetails.Rows[k].Cells["ItemSlNo"].Value = Slno;


                                    }
                                }
                            }
                        }
                    }
                }

            }

            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                RMItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);

                int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + RMItemId) == CatgoryIdForRM)
                {
                    ItemId = General.Retrieve_Id("select ItemId from Item where ItemCode='" + dGridDetails.Rows[i].Cells["ForPartNo"].Value + "'");
                    CustCode = General.Retrieve_Name("select CustReff from Customer where CustId =" + cmbCustomer.SelectedValue + "");
                    //CompRefCode = General.Retrieve_Name("select CompRefCode from ItemSub where ItemId =" + ItemId + " and NameId = " + cmbCustId.SelectedValue + " And ClassId=1");
                    CompRefCode = General.Retrieve_Name("select CompRefNo from Item where ItemId =" + ItemId);
                    //OPCode = General.Retrieve_Name("select OPCode from operations where OPNo = " + CmbOperations.SelectedValue + "");



                    //int PurchaseQuoteId = General.Retrieve_Id("Select QuoteId from purchposub PS,purchpo P Where P.POId = PS.POId  and  P.PONo = " + cmbPONo.Text);
                    //int RefEnquiryId = General.Retrieve_Id("Select RefEnquiryId from PurchaseRFQ Where RfqId = (Select RfqId from PurchaseQuote Where QuoteId = " + PurchaseQuoteId +")");
                    //int CustId = General.Retrieve_Id("Select CustId from EnquirySales Where EnquiryId = " + RefEnquiryId);
                    //ItemId = General.Retrieve_Id("select ItemId from Item where ItemCode='" + dGridDetails.Rows[i].Cells["ForPartNo"].Value + "'");
                    //CustCode = General.Retrieve_Name("select CustReff from Customer where CustId =" + cmbCustomer.SelectedValue + "");
                    ////CompRefCode = General.Retrieve_Name("select CompRefCode from ItemSub where ItemId =" + ItemId + " and NameId = " + cmbCustId.SelectedValue + " And ClassId=1");
                    //CompRefCode = General.Retrieve_Name("select CompRefCode from ItemSub where ItemId =" + ItemId + " and NameId = " + CustId + " And ClassId=1");
                    ////OPCode = General.Retrieve_Name("select OPCode from operations where OPNo = " + CmbOperations.SelectedValue + "");
                    tmpyear = (Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Substring(Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Length - 2));
                    if (CompRefCode == null)
                    {

                        MessageBox.Show(Form.ActiveForm, "In order to generate Work Order No. please Assign Customer for This Item. For that Go to Item Master And Assign. ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        return;


                    }


                    else if (WorkOrderNo == "ConcRW")
                    {
                        dGridDetails.Rows[i].Cells["WONo"].Value = dGridDetails.Rows[i].Cells["ItemSlNo"].Value + "-" + tmpyear + CompRefCode + "(RW)";
                    }
                    else
                    {
                        InvId = (Convert.ToInt32(txtInvId.Text));
                        RMItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
                        ForPartId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ForPartId"].Value);
                        batchno = (dGridDetails.Rows[i].Cells["BatchNo"].Value).ToString();



                        int InwardInspectionId = General.Retrieve_Id("select InwardInspectionId from PurchaseSub where ItemId = " + RMItemId + " and  InvId = " + InvId + " and ForPartId = " + ForPartId + " and BatchNo = '" + batchno + "'  ");
                        if (InwardInspectionId > 0 && dGridDetails.Rows[i].Cells["WONo"].Value.ToString() == "")
                        {
                            dGridDetails.Rows[i].Cells["WONo"].Value = dGridDetails.Rows[i].Cells["ItemSlNo"].Value + "-" + tmpyear + CompRefCode;
                        }




                    }



                    if ((dGridDetails.Rows[i].Cells["BatchNo"].Value).ToString() == "")
                    {
                        dGridDetails.Rows[i].Cells["BatchNo"].Value = "NO TRACE";
                    }

                    //Ref = General.Retrieve_Name("select CustReff from Customer where CustId =" + cmbCustId.SelectedValue + "");
                    Ref = General.Retrieve_Name("select CustReff from Customer where CustId =" + cmbCustomer.SelectedValue + "");
                    //cmpref = CompRefCode.Substring(CompRefCode.Length - 4);


                }

            }

        }

        private void dGridDetails_CellEndEdit(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dGridDetails.Columns["QtyDN"].Index && e.RowIndex >= 0)
            {
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyRecd"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyDN"].Value.ToString();
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyToStock"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyRecd"].Value.ToString();

                double POBalQty = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POQty"].Value) - Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyToStock"].Value);
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = POBalQty.ToString();


            }
            if (e.ColumnIndex == dGridDetails.Columns["QtyRecd"].Index && e.RowIndex >= 0)
            {
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyToStock"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyRecd"].Value.ToString();
            }
        }

        private void cmbCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if(Convert.ToInt32(cmbCustomer.SelectedValue)>0)
            {
                General.Load_Combo(cmbAdvLic, "Select Id,AdvLicNo from Advance_License where RefCustId=" + cmbCustomer.SelectedValue);
            }
        }
    }
    }


