using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;

using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Net;
using System.Net.Mail;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using Excel = Microsoft.Office.Interop.Excel;

namespace eTrans.Forms
{
    public partial class FrmDCInvoice : Form
    {
        bool IsRoundoff;
        bool redStock;
        bool new_flag;
        bool SendMail;

        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        bool InvCancl = false;
        private const int _blinkFrequency = 250;
        private const int _maxNumberOfBlinks = 1000;
        private int _blinkCount = 0;

        DataTable DCInvoiceGridDetails = new DataTable();

        public FrmDCInvoice()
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
                    btnMail.Enabled = false;
                    groupBox4.Enabled = false;

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    btnPrintExciseInv.Enabled = false;
                    btnPrintTaxInv.Enabled = false;
                    groupBox1.Enabled = false;
                    lblCformDetail.Visible = false;
                    lblDebitNote.Visible = false;
                    lblEOU.Visible = false;
                    lblForm39.Visible = false;

                    break;

                case 1: //Add
                    if (User_Value != 4 && (User_Value != 1 || User_Value != 0))
                    {
                        btnAdd.Enabled = true;
                        btnAdd.Text = "&Save";
                    }

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    btnMail.Enabled = false;
                    groupBox4.Enabled = false;

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    btnPrintExciseInv.Enabled = false;
                    btnPrintTaxInv.Enabled = false;
                    groupBox1.Enabled = true;
                    lblCformDetail.Visible = false;
                    lblDebitNote.Visible = false;
                    lblEOU.Visible = false;
                    lblForm39.Visible = false;
                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    btnMail.Enabled = false;
                    groupBox4.Enabled = false;

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    btnPrintExciseInv.Enabled = true;
                    btnPrintTaxInv.Enabled = true;
                    groupBox1.Enabled = false;
                    lblCformDetail.Visible = false;
                    lblDebitNote.Visible = false;
                    lblEOU.Visible = false;
                    lblForm39.Visible = false;

                    break;

                case 3: //Edit
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Update";
                        btnMail.Enabled = true;
                        groupBox4.Enabled = true;
                    }

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    btnPrintExciseInv.Enabled = false;
                    btnPrintTaxInv.Enabled = false;
                    groupBox1.Enabled = true;
                    lblCformDetail.Visible = true;
                    lblDebitNote.Visible = true;
                    lblEOU.Visible = true;
                    lblForm39.Visible = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    btnMail.Enabled = false;
                    groupBox4.Enabled = false;

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    btnPrintExciseInv.Enabled = true;
                    btnPrintTaxInv.Enabled = true;
                    groupBox1.Enabled = false;
                    lblCformDetail.Visible = false;
                    lblDebitNote.Visible = false;
                    lblEOU.Visible = false;
                    lblForm39.Visible = false;

                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";
                        btnMail.Enabled = true;
                        groupBox4.Enabled = true;
                        btnPrintExciseInv.Enabled = true;
                        btnPrintTaxInv.Enabled = true;
                        lblCformDetail.Visible = false;
                        lblDebitNote.Visible = false;
                        lblEOU.Visible = false;
                        lblForm39.Visible = false;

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
                    btnMail.Enabled = false;
                    groupBox4.Enabled = false;

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    btnPrintExciseInv.Enabled = false;
                    btnPrintTaxInv.Enabled = false;
                    groupBox1.Enabled = false;
                    lblCformDetail.Visible = true;
                    lblDebitNote.Visible = true;
                    lblEOU.Visible = true;
                    lblForm39.Visible = true;


                    break;
            }
        }



        private void FrmDCInvoice_Load(object sender, EventArgs e)
        {
            string ItmNa = "SM";
            DataTable tbl = General.Get_DBRec_Details("Select * from Item where ItemName like '%" + ItmNa + "%'");
            new_flag = false;
            reset_buttons();
            User_Value = General.Retrieve_Id("select mnuMfgDcInvoice from [UserRights] Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmDcInvoice'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into [OnLineUsers]([DateT],[SysId],[UserId],[UserVal],[ScreenId])VALUES ('" + DateTime.Now.ToShortDateString() + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");



            Variabl.gIs1DCto1Inv_MFGSALES = Convert.ToBoolean(General.Retrieve_Name("select sales1to1 from MiscMore"));
            IsRoundoff = Convert.ToBoolean(General.Retrieve_Name("select RoffSales from Misc"));
            redStock = Convert.ToBoolean(General.Retrieve_Name("select RedStkM from misc"));
            SendMail = false;


            ClearFields();
            //LoadDefaults(); 

            if (redStock == false)
                dGridDetails.Columns["StkQty"].Visible = false;

            if (Convert.ToBoolean(General.Retrieve_Name("Select PDF from MiscMore")) == true)
                chkPDF.Checked = true;
            else
                chkPDF.Checked = false;

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                txtCSTPerc.Text = "2";
                txtInvNo.Text = "";
                DCInvoiceGridDetails = General.Clear_Grid("DcInvSub", "DcInvId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = DCInvoiceGridDetails;
                txtPreFixNo.Text = General.Retrieve_Name("Select PrefixMfgInvoice from Misc Where CompanyId=" + Variabl.gCompanyId + "");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void cmbCust_SelectionChangeCommitted(object sender, EventArgs e)
        {


            clsDcInvoice objDCInvoice = new clsDcInvoice();
            clsVDcInvoice objVDCInvoice = new clsVDcInvoice();

            //DataRowView row = (DataRowView)cmbCust.SelectedItem;
            //string CustName = row["CustName"].ToString();

            objVDCInvoice = objDCInvoice.GetCustomerDetails(cmbCust.Text, cmbPONo, ItemCode, new_flag);

            DCInvoiceGridDetails = General.Clear_Grid("DcInvSub", "DcInvId");
            dGridDetails.DataSource = DCInvoiceGridDetails;
            cmbPONo.SelectedIndex = -1;


            if (Convert.ToInt16(txtPFAmt.Text) <= 0)
            {
                txtPFAmt.Text = objVDCInvoice.PFAmt.ToString();
                //txtPFAmt.Text = "";
            }

            if (Convert.ToInt16(txtPFPerc.Text) <= 0)
            {
                txtPFPerc.Text = objVDCInvoice.PFAmt.ToString();
                //txtPFPerc.Text = "";
            }

            txtExcise.Text = objVDCInvoice.Excise.ToString();
            txtCessED.Text = objVDCInvoice.CessED.ToString();
            txtHighCessED.Text = objVDCInvoice.HighCessED.ToString();
            txtVATPerc.Text = objVDCInvoice.VATPerc.ToString();
            txtCSTPerc.Text = objVDCInvoice.CSTPerc.ToString();
            chkCST.Checked = objVDCInvoice.CST;
            if (objVDCInvoice.InvRem != null)
                txtInvRem.Text = objVDCInvoice.InvRem.ToString();
            else
                txtInvRem.Text = "";

            txtTransChrgs.Text = objVDCInvoice.TransChrgs.ToString();
            btnAddRecord.Enabled = true;

        }

        public void reset_buttons()
        {
            new_flag = false;
            if (InvCancl)  // if the current PO in the screen is cancelled already then
            {
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
                lblCancel.Visible = true;
            }
            else
            {
                //    btnEdit.Enabled = true;
                //    btnDelete.Enabled = true;
                lblCancel.Visible = false;
            }
        }

        public void LoadDefaults()
        {
            General.Load_Combo(cmbCust, "select * from customer order by CustName");
            General.Load_Combo(cmbConsignee, "select * from Customer order by CustName");
            General.Load_Combo1(CmbTransport, "Select distinct(Transport) from Dcinv where dcinv=True and Transport<>'' ");
            General.Load_Combo1(cmbVehicleno, "Select distinct(VehicleNo) from Dcinv where dcinv=True and VehicleNo<>'' ");
            General.Load_Combo1(CmbTransfrom, "Select distinct(TransFrom) from Dcinv where dcinv=True and TransFrom<>'' ");
            General.Load_Combo1(CmbTransTo, "Select distinct(TransTo) from Dcinv where dcinv=True and TransTo<>'' ");
        }
        public void unfreeze_controls(bool TF)
        {
            cmbCust.Enabled = TF;
            //lstDcNo.Enabled = TF;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Add")
            {
                funAdd();
                if (Convert.ToBoolean(General.Retrieve_Name("Select PDF from MiscMore")) == true)
                    chkPDF.Checked = true;
                else
                    chkPDF.Checked = false;
            }
            else
            {
                funSave();
            }
        }

        private void funAdd()
        {
            unfreeze_controls(true);
            new_flag = true;

            ClearFields();
            LoadDefaults();

            lblDebitNote.Visible = false;
            lblCformDetail.Visible = false;
            lblForm39.Visible = false;
            lblEOU.Visible = false;

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));

            txtInvNo.Text = General.Get_New_InvoiceNo("DcInv", "DcInvId").ToString();
            txtDcInvId.Text = General.Get_New_Id("DcInv", "DcInvId");

            cmbCust.Focus();
        }

        private void funSave()
        {
            clsDcInvoice objDcInvoice = new clsDcInvoice();
            clsVDcInvoice objVDcInvoice = new clsVDcInvoice();
            try
            {

                if (chk_for_modification() == true)
                {
                    if (isvalid() == true)
                    {
                        if (check_For_Duplication() == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Invoice Number already exists...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            txtInvNo.Focus();
                            return;
                        }

                        objVDcInvoice.DcInvId = Convert.ToInt32(txtDcInvId.Text.Trim());
                        objVDcInvoice.CustomerId = Convert.ToInt32(cmbCust.SelectedValue);
                        objVDcInvoice.InvNo = txtInvNo.Text.Trim();
                        objVDcInvoice.InvDate = dtpInvDate.Value;
                        //objVDcInvoice.Cust = cmbCust.Text.Trim();
                        if (cmbConsignee.SelectedIndex == -1)
                            objVDcInvoice.Consignee = "0";
                        else
                            objVDcInvoice.Consignee = cmbConsignee.SelectedValue.ToString();

                        objVDcInvoice.PONo = cmbPONo.Text.Trim();
                        objVDcInvoice.PODate = dtpPODate.Value;
                        objVDcInvoice.DispatchDate = dtpDispatchDate.Value;
                        objVDcInvoice.eSugam = txteSugam.Text.Trim();
                        objVDcInvoice.eSugamDate = dtpeSugam.Value;
                        objVDcInvoice.ct3 = txtct3.Text.Trim();
                        objVDcInvoice.Transport = CmbTransport.Text.Trim();
                        objVDcInvoice.Vehicleno = cmbVehicleno.Text.Trim();
                        objVDcInvoice.Transfrom = CmbTransfrom.Text.Trim();
                        objVDcInvoice.TransTo = CmbTransTo.Text.Trim();
                        objVDcInvoice.PayTerm = txtPayTerm.Text.Trim();
                        objVDcInvoice.InvRem = txtInvRem.Text.Trim();
                        if (txtPLA.Text.Trim() != "")
                            objVDcInvoice.PLA = Convert.ToInt16(txtPLA.Text.Trim());
                        else
                            objVDcInvoice.PLA = 0;
                        if (txtdiscPerc.Text.Trim() != "")
                            objVDcInvoice.discPerc = Convert.ToDecimal(txtdiscPerc.Text.Trim());
                        else
                            objVDcInvoice.discPerc = 0;

                        if (txtdiscAmt.Text.Trim() != "")
                            objVDcInvoice.discAmt = Convert.ToDecimal(txtdiscAmt.Text.Trim());
                        else
                            objVDcInvoice.discAmt = 0;

                        if (txtPFPerc.Text.Trim() != "")
                            objVDcInvoice.PFPerc = Convert.ToDecimal(txtPFPerc.Text.Trim());
                        else
                            objVDcInvoice.PFPerc = 0;

                        if (txtPFAmt.Text.Trim() != "")
                            objVDcInvoice.PFAmt = Convert.ToDecimal(txtPFAmt.Text.Trim());
                        else
                            objVDcInvoice.PFAmt = 0;

                        if (txtExcise.Text.Trim() != "" || txtExcise.Text.Trim() != "0")
                        {
                            objVDcInvoice.Excise = 0;
                            objVDcInvoice.CessED = 0;
                            objVDcInvoice.HighCessED = 0;
                        }
                        else
                        {
                            if (txtExcise.Text.Trim() != "")
                                objVDcInvoice.Excise = Convert.ToDecimal(txtExcise.Text.Trim());
                            else
                                objVDcInvoice.Excise = 0;

                            if (txtCessED.Text.Trim() != "")
                                objVDcInvoice.CessED = Convert.ToDecimal(txtCessED.Text.Trim());
                            else
                                objVDcInvoice.CessED = 0;

                            if (txtHighCessED.Text.Trim() != "")
                                objVDcInvoice.HighCessED = Convert.ToDecimal(txtHighCessED.Text.Trim());
                            else
                                objVDcInvoice.HighCessED = 0;
                        }
                        if (txtVATPerc.Text.Trim() != "")
                            objVDcInvoice.VATPerc = Convert.ToDecimal(txtVATPerc.Text.Trim());
                        else
                            objVDcInvoice.VATPerc = 0;




                        if (txtCSTPerc.Text.Trim() != "")
                        {
                            objVDcInvoice.CSTPerc = Convert.ToDecimal(txtCSTPerc.Text.Trim());
                            if (chkCST.Checked == true)
                                objVDcInvoice.CST = true;
                            else
                                objVDcInvoice.CST = false;
                        }
                        else
                        {
                            objVDcInvoice.CSTPerc = 0;
                            objVDcInvoice.CST = false;
                        }

                        if (txtServTax.Text.Trim() != "")
                            objVDcInvoice.ServTax = Convert.ToDecimal(txtServTax.Text.Trim());
                        else
                            objVDcInvoice.ServTax = 0;

                        if (txtTDS.Text.Trim() != "")
                            objVDcInvoice.TDS = Convert.ToDecimal(txtTDS.Text.Trim());
                        else
                            objVDcInvoice.TDS = 0;

                        if (txtTransChrgs.Text.Trim() != "")
                            objVDcInvoice.TransChrgs = Convert.ToDecimal(txtTransChrgs.Text.Trim());
                        else
                            objVDcInvoice.TransChrgs = 0;

                        if (txtOtherChrgs.Text.Trim() != "")
                            objVDcInvoice.OtherChrgs = Convert.ToDecimal(txtOtherChrgs.Text.Trim());
                        else
                            objVDcInvoice.OtherChrgs = 0;

                        if (txtVal.Text.Trim() != "")
                            objVDcInvoice.Val = Convert.ToDecimal(txtVal.Text.Trim());
                        else
                            objVDcInvoice.Val = 0;


                        if (chkFormH.Checked == true)
                        {
                            objVDcInvoice.FormH = true;
                            objVDcInvoice.TransChrgs = 0;
                            objVDcInvoice.CSTPerc = 0;
                            objVDcInvoice.CST = false;
                            objVDcInvoice.VATPerc = 0;
                        }
                        else
                        objVDcInvoice.FormH = false;
                        objVDcInvoice.DcInv = true;
                        objVDcInvoice.CompanyId = Variabl.gCompanyId;
                        DialogResult res;
                        if (btnAdd.Text == "&Save")
                            res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                        else
                            res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                        if (res == DialogResult.Yes)
                        {
                            objVDcInvoice.DcInvId = Convert.ToInt32(txtDcInvId.Text.Trim());
                            txtDcInvId.Text = objVDcInvoice.DcInvId.ToString();
                            objDcInvoice.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));

                            if (new_flag == false)//if suppose user changes any customer name etc, SO updation first
                                objDcInvoice.Update_Dele_With_MfgPO(txtDcInvId.Text.Trim());

                            getGvDetailsIntoTable();
                            NoOfItems = DCInvoiceGridDetails.Rows.Count;

                            if (objDcInvoice.SaveDCInvoice(objVDcInvoice, NoOfItems, btnAdd) == true)
                            {
                                if (new_flag == false)   //'since NV may takes place in the changes the following code should not be disturbed  for modify status
                                    Delete_Details_DcInvId_from_DB();

                                objDcInvoice.SaveGridDCInvoice(DCInvoiceGridDetails, txtDcInvId.Text.Trim());
                                if (objDcInvoice.tIsPoAvail == true)
                                    chk_for_each_POId_for_completion_of_work();
                                if (redStock == true)
                                    update_stk_in_StoreAddSub_StoreIss();// 'for updating the current qty in StoreAddSub table and create a Issue record in StoreIss table
                                new_flag = false;
                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                                SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));

                                ClearFields();
                                reset_buttons();
                            }
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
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
                DataTable Table = General.Get_DBRec_Details("select sum(QtyToSend) as QtyToSend  from MfgPOSub where POId=(select POId from MfgPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " )");
                if (Table.Rows.Count != 0)
                {
                    if (Table.Rows[0]["QtyToSend"].ToString() != null)
                        if (Convert.ToInt16(Table.Rows[0]["QtyToSend"].ToString()) <= 0)
                            General.Insert_Update_Delete("update MfgPO set POTally=True where POId=(select POId from MfgPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " )");
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void update_stk_in_StoreAddSub_StoreIss()
        {
            //'    NOTE:  stock : TS=1 ---> Production(STN)       Issue : TI=1 ---> Matl. Issue Note
            //'                   TS=2 ---> Purchase                      TI=2 ---> Sales
            //'                   TS=3 ---> SubCon In                     TI=3 ---> SubCon-Out
            //'                   TS=4 ---> Labour In                     TI=4 ---> Labour-Out
            //'           =================================
            //Me.MousePointer = vbHourglass;
            try
            {
                String IdsStr = "";
                int curr_Qty;
                int ItemId;
                long new_storIss_id;
                long storIssId;
                clsDcInvoice objDcInvoice = new clsDcInvoice();
                storIssId = General.Retrieve_Id("select StoreIssId from DcInv where dcinvid=" + txtDcInvId.Text);
                if (new_flag == true || storIssId != 0)
                {
                    new_storIss_id = objDcInvoice.add_New_rec_StoreIss(dtpInvDate.Value, cmbCust.Text);
                    General.Insert_Update_Delete("update DcInv set storeIssId=" + new_storIss_id + " where dcinvid=" + txtDcInvId.Text);

                    //'to add the all the rows in this DC to StoreIssSub with the Latest new_storeIss_Id
                    DataTable Table = General.Get_DBRec_Details("select * from StoreIssSub where ItemId=0");
                    int x = dGridDetails.Rows.Count;
                    DataRow dr;
                    //dr = Table.NewRow();
                    for (int i = 0; i < x; i++)
                    {
                        dr = Table.NewRow();
                        Table.Rows.Add(dr);
                        Table.Rows[i]["Id"] = new_storIss_id;
                        Table.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                        Table.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;

                        Table.Rows[i]["catC"] = General.Retrieve_Id("select CategoryCode from Item where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + "");
                        Table.Rows[i]["IssQty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                        Table.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                        Table.Rows[i]["trak"] = "";
                        Table.Rows[i]["DcRowRem"] = "";
                    }
                    objDcInvoice.Udate_Stock_StoreIssueSub(Table, txtDcInvId.Text.Trim());
                    //'code to update the stock ie reduce it in StoreAdd and StoreAddSub
                    for (int j = 0; j < x; j++)
                    {
                        ItemId = Convert.ToInt16(dGridDetails.Rows[j].Cells["ItemId"].Value);
                        curr_Qty = Convert.ToInt16(dGridDetails.Rows[j].Cells["Qty"].Value);
                        IdsStr = "";
                        //' USE THE TABLE StoreAddSub for deduction of stock
                        DataTable Table1 = General.Get_DBRec_Details("select BalQty,Id,trak from StoreAddSub where ItemId=" + ItemId + " and Balqty>0 order by Id");
                        if (Table1.Rows.Count != 0)
                        {
                            for (int i = 0; i < Table1.Rows.Count; i++)
                            {
                                if (curr_Qty > 0)  //'if Qty is there to be deducted
                                {
                                    if (curr_Qty > Convert.ToInt16(Table1.Rows[i]["BalQty"]))
                                    {
                                        IdsStr = IdsStr + Table1.Rows[i]["Id"].ToString() + "," + Table1.Rows[i]["BalQty"].ToString() + ",";
                                        curr_Qty = curr_Qty - Convert.ToInt16(Table1.Rows[i]["BalQty"]);
                                        if (Table1.Rows[i]["trak"].ToString() != null)
                                            Table1.Rows[i]["trak"] = Table1.Rows[i]["trak"].ToString() + "," + new_storIss_id + "," + Table1.Rows[i]["BalQty"].ToString();
                                        else
                                            Table1.Rows[i]["trak"] = new_storIss_id + "," + Table1.Rows[i]["BalQty"].ToString();
                                        Table1.Rows[i]["BalQty"] = 0;
                                        General.Insert_Update_Delete("update StoreAddSub set Balqty=" + Table1.Rows[i]["Balqty"] + ",trak='" + Table1.Rows[i]["trak"] + "' ,Id=" + Table1.Rows[i]["Id"] + " where  Balqty >0 and ItemId=" + ItemId);
                                    }
                                    else
                                    {
                                        IdsStr = IdsStr + Table1.Rows[i]["Id"] + "," + curr_Qty + ",";
                                        Table1.Rows[i]["Balqty"] = Convert.ToInt16(Table1.Rows[i]["Balqty"]) - curr_Qty;
                                        //'IN FUTURE IF THIS IS NOT FRUITFUL DELETE ==== issue data track is stored in Stock transfer records in order to retrieve the history of any Stock record for eg purchase bill history
                                        if (Table1.Rows[i]["TRAK"] != null)
                                            Table1.Rows[i]["trak"] = Table1.Rows[i]["Balqty"] + "," + new_storIss_id + "," + curr_Qty;
                                        else
                                            Table1.Rows[i]["trak"] = new_storIss_id + "," + curr_Qty;
                                        curr_Qty = 0;
                                        General.Insert_Update_Delete("update StoreAddSub set Balqty=" + Table1.Rows[i]["Balqty"] + ",trak='" + Table1.Rows[i]["trak"] + "' ,Id=" + Table1.Rows[i]["Id"] + " where  Balqty >0 and ItemId=" + ItemId);
                                        break;  //'exiting the  while
                                    }

                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                        if (IdsStr != "")
                        {
                            string tmp = IdsStr.Substring(0, IdsStr.Length - 1);
                            General.Insert_Update_Delete("update StoreIssSub set Trak='" + tmp + "' where id=" + new_storIss_id + " and ItemId=" + ItemId);
                        }
                        IdsStr = "";
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }




        public void Delete_Details_DcInvId_from_DB()
        {
            update_dele_in_StoreAddSub_StoreIss();
            General.Insert_Update_Delete("Delete from DcInvSub where DcInvId=" + txtDcInvId.Text + " and DcInvSub=true");
        }


        public void update_dele_in_StoreAddSub_StoreIss()
        {
            try
            {
                //NOTE:  stock : TS=1 ---> Production(STN)       Issue : TI=1 ---> Matl. Issue Note
                //TS=2 ---> Purchase                      TI=2 ---> Sales
                //TS=3 ---> SubCon In                     TI=3 ---> SubCon-Out
                //TS=4 ---> Labour In                     TI=4 ---> Labour-Out
                //=================================
                //'for central inventory "sales -DC during Modify and Delete'
                //'1.this sales will update(add) the STN i,e add the stock with this record values in each row i.e using STNID and qty in the field 'Trak' table StoreIssSub
                //'2. Delete the record in StoreIss (Previously generated by system for this DCinvid) using the field 'StoreIssId' in table DCINV
                //'3.Now follow the steps what is being done in Save command
                //' the following 3 steps will be done automatically if user clicks modify or delete
                //'a.this sales will update(reduce) the STN i,e reduce the stock
                //'b. then it will create a issue note record(generated by system) in table StoreIss
                //'c.That Issue Note Record(generated) No. will be stored in DCINV table (using StoreIssId field)  for future operations such as modify and delete etc.
                string IdsStr;
                string StoreAdd_Id;
                string T_Val;
                //int i ;
                string tmpTrk;
                long storIssId;
                storIssId = General.Retrieve_Id("select StoreIssId from DcInv where DcInvId=" + txtDcInvId.Text + " And DcInv = True ");
                if (storIssId != 0)
                {
                    DataTable IssueTbl = General.Get_DBRec_Details("select ItemId,Trak from StoreIssSub where Id =" + storIssId);

                    // With clsobj.tmp_Rec
                    if (IssueTbl.Rows.Count != 0)
                    {
                        for (int i = 0; i < IssueTbl.Rows.Count; i++)
                        {
                            //'FOR StoreAddSub table updation
                            if (IssueTbl.Rows[i]["Trak"].ToString() != null)
                                IdsStr = IssueTbl.Rows[i]["Trak"].ToString();  //'all the respective STNIds
                            else
                                IdsStr = "";
                            for (int j = 0; j < 200; )
                            {
                                char sep = ',';
                                StoreAdd_Id = General.Str_Split_Using_Separator(IdsStr, sep, j); //' to get STN ids
                                if (StoreAdd_Id != "")
                                {
                                    T_Val = General.Str_Split_Using_Separator(IdsStr, sep, j + 1); //'to get deducted qty
                                    General.Insert_Update_Delete("update StoreAddSub set balQty=balQty + " + T_Val + " where ItemId=" + IssueTbl.Rows[i]["ItemId"].ToString() + " and id=" + StoreAdd_Id);

                                    tmpTrk = General.Retrieve_Name("select trak from StoreAddSub where  ItemId=" + IssueTbl.Rows[i]["ItemId"].ToString() + " and  id=" + StoreAdd_Id);
                                    if (tmpTrk.Length > 2)
                                    {
                                        if (tmpTrk.IndexOf(", + storIssId + , + T_Val") > 0)
                                        {
                                            tmpTrk = General.ReplStr(tmpTrk, ",+ storIssId + , + T_Val", "");
                                        }
                                        else if (tmpTrk.IndexOf("storIssId + , + T_Val") > 0)
                                        {
                                            tmpTrk = General.ReplStr(tmpTrk, "storIssId + , + T_Val", "");
                                        }
                                    }
                                    if (tmpTrk.Trim() != "")
                                        General.Insert_Update_Delete("update  StoreAddSub set Trak='" + tmpTrk + "' where ItemId=" + Convert.ToInt16(IssueTbl.Rows[i]["ItemId"].ToString()) + " and Id=" + StoreAdd_Id);
                                    else
                                        General.Insert_Update_Delete("update  StoreAddSub set Trak= null where ItemId=" + Convert.ToInt16(IssueTbl.Rows[i]["ItemId"].ToString()) + " and Id=" + StoreAdd_Id);
                                }

                                else
                                {
                                    break;
                                }

                                j = j + 2;
                            }
                        }
                    }

                    //'to delete the particular record in StoreIss table using the 'StoreIssId' field  from DcSubConOutgoing
                    General.Insert_Update_Delete("Delete from StoreIssSub where Id=" + storIssId);
                    General.Insert_Update_Delete("Delete from StoreIss where Id=" + storIssId);
                }
                else
                {
                    //MessageBox.Show("While creating this record, Stock option was not Choosen... So skipping UPDATING STOCK  for this Record....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void getGvDetailsIntoTable()
        {
            clsDcInvoice objDcInvoice = new clsDcInvoice();
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    DCInvoiceGridDetails.Rows[i]["DcInvId"] = txtDcInvId.Text.Trim().ToString();
                    DCInvoiceGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    DCInvoiceGridDetails.Rows[i]["Size"] = dGridDetails.Rows[i].Cells["Size"].Value;
                    DCInvoiceGridDetails.Rows[i]["Colour"] = dGridDetails.Rows[i].Cells["Colour"].Value;
                    DCInvoiceGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    // Introduce ProductID

                    if (General.Chk_Rec_Exist("select count(*) from ProductS where ProdName='" + dGridDetails.Rows[i].Cells["ItemName"].Value + "'") == false)
                    {
                        int ProdId;
                        ProdId = General.Retrieve_Id("Select max(ProdId) from ProductS") + 1;

                        string tQuery = "INSERT INTO [ProductS] ([ProdId],[ProdName],[ItemId]) VALUES " +
                            "(" + ProdId + ",'" + dGridDetails.Rows[i].Cells["ItemName"].Value + "'," + dGridDetails.Rows[i].Cells["ItemId"].Value + ")";

                        General.Execute_Query(tQuery);
                    }
                    DCInvoiceGridDetails.Rows[i]["ProductId"] = General.Retrieve_Id("select ProdId from ProductS where ProdName='" + dGridDetails.Rows[i].Cells["ItemName"].Value + "'");
                    //DCInvoiceGridDetails.Rows[i]["ItemCode"] = dGridDetails.Rows[i].Cells["ItemCode"].Value;
                    //DCInvoiceGridDetails.Rows[i]["ItemName"] = dGridDetails.Rows[i].Cells["ItemName"].Value;
                    DCInvoiceGridDetails.Rows[i]["UOM"] = dGridDetails.Rows[i].Cells["UOM"].Value;
                    DCInvoiceGridDetails.Rows[i]["Qty"] = Convert.ToDouble(dGridDetails.Rows[i].Cells["Qty"].Value);
                    DCInvoiceGridDetails.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                    if (!Convert.IsDBNull(dGridDetails.Rows[i].Cells["Discount"].Value))
                        DCInvoiceGridDetails.Rows[i]["Discount"] = dGridDetails.Rows[i].Cells["Discount"].Value;
                    else
                        DCInvoiceGridDetails.Rows[i]["Discount"] = 0;
                    if (!Convert.IsDBNull(dGridDetails.Rows[i].Cells["Tax"].Value))
                        DCInvoiceGridDetails.Rows[i]["Tax"] = dGridDetails.Rows[i].Cells["Tax"].Value;
                    else
                        DCInvoiceGridDetails.Rows[i]["Tax"] = 0;
                    if (!Convert.IsDBNull(dGridDetails.Rows[i].Cells["GrossWt"].Value))
                        DCInvoiceGridDetails.Rows[i]["GrossWt"] = dGridDetails.Rows[i].Cells["GrossWt"].Value;
                    else
                        DCInvoiceGridDetails.Rows[i]["GrossWt"] = 0;
                    DCInvoiceGridDetails.Rows[i]["Amount"] = dGridDetails.Rows[i].Cells["Amount1"].Value;
                    //DCInvoiceGridDetails.Rows[i]["POBalQty"] = dGridDetails.Rows[i].Cells["POBalQty"].Value;
                    //DCInvoiceGridDetails.Rows[i]["StkQty"] = dGridDetails.Rows[i].Cells["StkQty"].Value;                    
                    DCInvoiceGridDetails.Rows[i]["QtyPkt"] = dGridDetails.Rows[i].Cells["QtyPkt"].Value;
                    DCInvoiceGridDetails.Rows[i]["DcRowRem"] = dGridDetails.Rows[i].Cells["DcRowRem"].Value;
                    DCInvoiceGridDetails.Rows[i]["DcInvSub"] = true;

                    DCInvoiceGridDetails.Rows[i]["RejQty"] = 0;
                    DCInvoiceGridDetails.Rows[i]["RewQty"] = 0;
                    DCInvoiceGridDetails.Rows[i]["RejRowRem"] = "";
                    //objDcInvoice.SaveGridDCInvoice(DCInvoiceGridDetails, txtDcInvId.Text.Trim());
                    if (btnAdd.Text == "&Save" || btnEdit.Text == "&Update")
                    {
                        objDcInvoice.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                        if (objDcInvoice.tIsPoAvail == true)
                        {
                            DataTable Table = General.Get_DBRec_Details("select QtyToSend from MfgPOsub where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + " And [Size]='" + dGridDetails.Rows[i].Cells["Size"].Value + "' And [Colour]='" + dGridDetails.Rows[i].Cells["Colour"].Value.ToString().Replace("'", "''") + "' and QtyToSend>0  and POId = (select POId from MfgPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " ) order by POId");
                            if (Table.Rows.Count != 0)
                            {
                                decimal tQtyToSend;
                                tQtyToSend = Convert.ToInt32(Table.Rows[0]["QtyToSend"]) - Convert.ToInt32(dGridDetails.Rows[i].Cells["Qty"].Value);
                                General.Insert_Update_Delete("update MfgPOsub set QtyToSend = " + tQtyToSend + " where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + " And Size='" + dGridDetails.Rows[i].Cells["Size"].Value + "' And Colour='" + dGridDetails.Rows[i].Cells["Colour"].Value.ToString().Replace("'", "''") + "' And QtyToSend>0  and POId = (select POId from MfgPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " ) ");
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
        public bool chk_for_modification()
        {
            if (General.Chk_Rec_Exist("SELECT count(*) FROM DCINV WHERE DcInvId=" + txtDcInvId.Text + " AND TotVal<>Balance") == true)
            {
                MessageBox.Show(Form.ActiveForm, "Modification not allowed, since Some Cash Flow is made in this Regard!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else
                return true;

        }

        public bool isvalid()
        {
            if (cmbCust.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Select a customer Name.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbCust.Enabled == true)
                    cmbCust.Focus();
                return false;
            }
            else if (txtInvNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the Invoice Number .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtInvNo.Enabled == true)
                    txtInvNo.Focus();
                return false;
            }

            else if (txtVal.Text == "" || txtVal.Text == "0")
            {
                MessageBox.Show(Form.ActiveForm, "Enter a Valid  Invoice Value .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtVal.Focus();
                return false;
            }
            else if (getValidForFlex() == false)
            {
                return false;
            }
            //else if (POBalQty1() == false)
            //{
            //    return false;
            //}
            return true;
        }

        public bool POBalQty1()
        {
            clsDcInvoice objDcInvoice = new clsDcInvoice();
            objDcInvoice.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
            if ((objDcInvoice.tIsPoAvail) == true)
            {
                int x = dGridDetails.Rows.Count;
                for (int i = 0; i < x; i++)
                {
                    //int POID1 = General.Retrieve_Id("Select POId from MfgPo where PONo = "+cmbPONo.Text+"");
                    //decimal pobal = General.Retrieve_Decimal("Select QtyToSend from MfgPoSub where POId = " + POID1 + "");
                    //dGridDetails.Rows[i].Cells["POBalQty"].Value = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) + pobal;
                    if (Convert.ToDecimal(dGridDetails.Rows[i].Cells["POBalQty"].Value) < Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value))
                    {
                        MessageBox.Show(Form.ActiveForm, "Qty shold not be greater than POBalQty .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        dGridDetails.Rows[i].Cells["Qty"].Value = dGridDetails.Rows[i].Cells["POBalQty"].Value;
                        return false;
                    }
                }
            }
            return true;
        }

        public bool getValidForFlex()
        {
            // foreach (DataRow dRow in DCInvoiceGridDetails.Rows)
            foreach (DataGridViewRow dRow in dGridDetails.Rows)
            {
                if (General.Chk_Rec_Exist("select Count(*) from Item where ItemCode='" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "'") == false)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Item does not exist ... Do you want to create?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        int ItemId = Convert.ToInt16(General.Get_New_Id("Item", "ItemId"));
                        string tQuery = "INSERT INTO [Item] ([ItemId],[ItemCode],[ItemName],[CategoryCode],[MeasureUnit],[AltMeasureUnit]) VALUES " +
                            "(" + ItemId + ",'" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "','" + dRow.Cells["ItemName"].FormattedValue.ToString().Replace("'", "''") + "','2','" + dRow.Cells["UOM"].FormattedValue + "','" + dRow.Cells["UOM"].FormattedValue + "')";
                        General.Execute_Query(tQuery);
                    }
                }
            }

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["Rate"].Value == null || tGVRow.Cells["Rate"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the Valid Rate .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 6)
                    return false;
                }
                else if (tGVRow.Cells["ItemName"].Value.ToString() == null || tGVRow.Cells["ItemName"].Value.ToString() == "" || tGVRow.Cells["ItemName"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemName .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 3)
                    return false;
                }
                else if (tGVRow.Cells["ItemCode"].Value.ToString() == null || tGVRow.Cells["ItemCode"].Value.ToString() == "" || tGVRow.Cells["ItemCode"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemCode .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 4)
                    return false;
                }
                else if (tGVRow.Cells["UOM"].Value.ToString() == null || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["UOM"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the MeasureUnit .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 16)
                    return false;
                }

            }
            return true;
        }


        //'DONE FOR AUTO NO For EVERY YEAR (two Queries Below)
        public Boolean check_For_Duplication()
        {
            int CurrentYear;
            int PresentYear;
            CurrentYear = General.get_FinYear(dtpInvDate.Value);
            PresentYear = CurrentYear + 1;
            if (HomePage.BookTypeINV == 1 || HomePage.BookTypeINV == 2)
            {
                //'the following query will check with the multiple rows of DCid (except some Existing DCIds)
                if (General.Chk_Rec_Exist("select count(*) from DCINV where InvNo='" + txtInvNo.Text.Replace("'", "''") + "' and DcInv=True and  Invdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59# and DcInvId not in (" + getAllDcIdsFromInv() + ")") == true)
                {
                    MessageBox.Show(Form.ActiveForm, " A Record with Same Invoice No. already exists !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    return true;
                }
                if (HomePage.BookTypeINV == 1)    //'bookTypeINV = 1 means for mfg and lab one running number i,e one book only
                    if (General.Chk_Rec_Exist("select count(*) from DcOutgoingInv where invno='" + txtInvNo.Text.Replace("'", "''") + "' and Invdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59# ") == true)
                    {
                        MessageBox.Show(Form.ActiveForm, " A Record with Same Invoice No. already made for SALES - Labour Work !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                        return true;
                    }
            }
            return false;
        }

        public string getAllDcIdsFromInv()
        {
            string AllDcIds = "";
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                AllDcIds = AllDcIds + dGridDetails.Rows[i].Cells["DcInvId"].Value.ToString() + ",";
            }
            AllDcIds = AllDcIds.TrimEnd(',');
            return AllDcIds;
        }

        private void cmbPONo_Leave(object sender, EventArgs e)
        {
            
            clsDcInvoice objDCInvoice = new clsDcInvoice();
            objDCInvoice.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
            
            objDCInvoice.Laod_GridDetails(ItemCode, ItemName, UOM, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
       }


        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            clsDcInvoice objDCInvoice = new clsDcInvoice();
            clsVDcInvoice objVDCInvoice = new clsVDcInvoice();
            clsMfgPO objMfgPO = new clsMfgPO();

            if (cmbCust.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select From Customer...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCust.Focus();
            }
            if (cmbPONo.Items.Count > 0 && cmbPONo.SelectedIndex  == -1)// && Convert.ToInt32(cmbPONo.SelectedValue) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select  a PONo from the List...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbPONo.Focus();
            }
            else
            {
                if (CheckblankRow() == false)
                {
                    DataRow dRow;
                    dRow = DCInvoiceGridDetails.NewRow();
                    dRow["DcInvId"] = txtDcInvId.Text.Trim();
                    //dRow["ItemCode"] = "";
                    //dRow["ItemName"] = "";
                    //dRow["UOM"] = "";
                    dRow["ItemID"] = 0;
                    dRow["Qty"] = 0;
                    //dRow["UOM"] = "";
                    dRow["Rate"] = 0;
                    dRow["Tax"] = 0;
                    dRow["Discount"] = 0;
                    dRow["GrossWt"] = 0;
                    dRow["QtyPkt"] = "";
                    dRow["Amount"] = 0;

                    DCInvoiceGridDetails.Rows.Add(dRow);

                    dGridDetails.DataSource = DCInvoiceGridDetails;

                    dGridAddSlno();

                }
                objDCInvoice.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                objDCInvoice.Laod_GridDetails(ItemCode, ItemName, UOM, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));

            }

        }

        public bool CheckblankRow()
        {
            bool res = false;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {

                if (tGVRow.Cells["ItemId"].Value.ToString() == "0" || tGVRow.Cells["Qty"].Value.ToString() == "0" || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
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

        private void dGridDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            dGridDetails.EndEdit();
            clsDcInvoice objDcInvoice = new clsDcInvoice();
            clsVDcInvoice objVDcInvoice = new clsVDcInvoice();


            int tItemId = 0;
            string tItemCode;
            decimal BalQtyToSend;


            if (e.ColumnIndex == dGridDetails.Columns["Qty"].Index && e.RowIndex >= 0)
            {
                tItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
                BalQtyToSend = General.Retrieve_Decimal("select sum(QtyToSend) from MfgPOsub where ItemId=" + tItemId + " and POId = (select POId from MfgPO where CustId=" + cmbCust.SelectedValue + " and pono='" + cmbPONo.Text.Replace("'", "''") + "' and POTally=false)");
               
                tItemCode = General.Retrieve_Name("select ItemCode from Item where ItemId=" + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value + " "); //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();

                if (redStock == true)
                {
                    //msflex.Col = 11  //'this statement is used to avoid the following block to work repeatedly. using msflex.cellfontbold
                    if (btnEdit.Enabled == true && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Style.BackColor == System.Drawing.Color.Red)
                    {
                        if (tItemId != 0)
                            if (General.Chk_Rec_Exist("select dcInvId  from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  custId=" + cmbCust.SelectedValue + " and DcInvid=" + txtDcInvId + ")") == true)
                                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value = General.Retrieve_Id("select sum(balqty) from StoreAddSub where ItemId=" + tItemId);
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Style.ForeColor = System.Drawing.Color.Red;
                    }
                    //msflex.Col = 5 'resetting col to 5 which was set to 5 above
                    if (Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) > Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value))
                    {
                        MessageBox.Show(Form.ActiveForm, "Qty should not be greater than " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value, "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value;
                    }
                }
                objDcInvoice.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                if (objDcInvoice.tIsPoAvail == true)
                {
                    //msflex.Col = 12  //'this statement is used to avoid the following block to work repeatedly. using msflex.cellfontbold
                    if (btnEdit.Enabled == true )
                    {
                        if (tItemId != 0)
                            if (General.Chk_Rec_Exist("select dcInvId  from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and custId=" + cmbCust.SelectedValue + " and DcInvid=" + txtDcInvId.Text + ")") == true)
                                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value =  Convert.ToDouble(BalQtyToSend)  + General.Retrieve_Id("select Qty from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and custId=" + cmbCust.SelectedValue + " and DcInvid=" + txtDcInvId.Text + ")");

                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor = System.Drawing.Color.Red;
                    }
                    //msflex.Col = 5 'resetting col to 5 which was set to 6 above
                    if (Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) > Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value))
                    {
                        MessageBox.Show(Form.ActiveForm, "Qty should not be greater than " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value, "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value;
                    }
                }
            }

            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Discount"])
            {
                ClassValidation.validFloat_Gridview_Validating(e);
            }
            //FunCalculate();
        }

        private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Discount"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Tax"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["GrossWt"])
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

        private void CheckKey(object sender, KeyPressEventArgs e)
        {
            if (dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["QtyPkt"] && dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["DcRowRem"] && dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["ItemName"])
            {
                if (!char.IsControl(e.KeyChar)
                    && !char.IsDigit(e.KeyChar)
                    && e.KeyChar != '.')
                {
                    e.Handled = true;
                }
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

        private void dGridDetails_Click(object sender, EventArgs e)
        {
            if (dGridDetails.RowCount == 0)
                btnAddRecord_Click(sender, e);

        }


        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                clsDcInvoice objDcInvoice = new clsDcInvoice();
                clsVDcInvoice objVDcInvoice = new clsVDcInvoice();

                int tItemId = 0;
                string tItemCode;
                decimal tRate = 0;

                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGSTValues"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGSTValues"].Value = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGSTValues"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGSTValues"].Value = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGSTValues"].Value))
                     if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = 0;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGSTValues"].Value = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount1"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount1"].Value = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Tax"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Tax"].Value = 0;

                if (e.ColumnIndex == dGridDetails.Columns["ItemCode"].Index && e.RowIndex >= 0)
                {

                    tItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value);
                    tItemCode = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();

                    DataTable table = new DataTable();
                    table = objDcInvoice.LoadDescriptionDetls(tItemId, Convert.ToInt32(cmbPONo.SelectedValue));
                    objDcInvoice.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                    objVDcInvoice = objDcInvoice.Laod_GridDetails_ItemName_Change(tItemId, "", "", Convert.ToInt16(cmbCust.SelectedValue), Convert.ToInt16(cmbPONo.SelectedValue), Convert.ToInt16(txtDcInvId.Text), redStock, btnEdit);
                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = General.Retrieve_Decimal("Select SGST from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value = General.Retrieve_Decimal("Select CGST from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = General.Retrieve_Decimal("Select IGST from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["HSNCode"].Value = General.Retrieve_Name("Select HSNCode from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + ""); 
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        if (cmbPONo.Text != "")
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POId"].Value = table.Rows[0]["POId"].ToString();
                        tRate = Convert.ToDecimal(table.Rows[0]["Rate"].ToString());
                    }
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = objVDcInvoice.Rate;
                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["HSNCode"].Value = objVDcInvoice.HSNCode;

                     //for gst
                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = objVDcInvoice.SGST;
                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value = objVDcInvoice.CGST;
                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = objVDcInvoice.IGST;
                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGSTValue"].Value = objVDcInvoice.SGSTValue;
                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGSTValue"].Value = objVDcInvoice.CGSTValue;
                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGSTValue"].Value = objVDcInvoice.IGSTValue;
                   
                   
                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = objVDcInvoice.Rate;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = objVDcInvoice.Discount;
                    if (objVDcInvoice.Rate == 0)
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = tRate;

                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = objVDcInvoice.POBalQty;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value = objVDcInvoice.StkQty;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Tax"].Value = 0;
                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor = objVDcInvoice.CellColour;

                    //added for old data retrival
                    //If tmp = 0 Then
                    //    msflex.TextMatrix(msflex.Row, 4) = ""
                    //Else
                    //    Call get_existing_data(tmp)
                    //End If
                }
                //else if (e.ColumnIndex == dGridDetails.Columns["Qty"].Index && e.RowIndex >= 0)
                //{
                //    if (redStock == true)
                //        //msflex.Col = 11  //'this statement is used to avoid the following block to work repeatedly. using msflex.cellfontbold
                //        if (btnEdit.Enabled == true && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Style.BackColor == System.Drawing.Color.Red)
                //        {
                //            if (tItemId != 0)
                //                if (General.Chk_Rec_Exist("select dcInvId  from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  custId=" + cmbCust.SelectedValue + " and DcInvid=" + txtDcInvId + ")") == true)
                //                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value = General.Retrieve_Id("select sum(balqty) from StoreAddSub where ItemId=" + tItemId);
                //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Style.BackColor = System.Drawing.Color.Red;
                //        }
                //    //msflex.Col = 5 'resetting col to 5 which was set to 5 above
                //    if (Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) > Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value))
                //    {
                //        MessageBox.Show(Form.ActiveForm, "Qty should not be greater than " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value, "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value;
                //    }
                //    if (objDcInvoice.tIsPoAvail == true)
                //        //msflex.Col = 12  //'this statement is used to avoid the following block to work repeatedly. using msflex.cellfontbold
                //        if (btnEdit.Enabled == true && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor == System.Drawing.Color.Red)
                //        {
                //            if (tItemId != 0)
                //                if (General.Chk_Rec_Exist("select dcInvId  from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and custId=" + cmbCust.SelectedValue + " and DcInvid=" + txtDcInvId + ")") == true)
                //                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = " BalQtyToSend " + General.Retrieve_Id("select Qty from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and custId=" + cmbCust.SelectedValue + " and DcInvid=" + txtDcInvId + ")");

                //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor = System.Drawing.Color.Red;
                //        }
                //    //msflex.Col = 5 'resetting col to 5 which was set to 6 above
                //    if (Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) > Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value))
                //    {
                //        MessageBox.Show(Form.ActiveForm, "Qty should not be greater than " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value, "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value;
                //    }
                //}


                else if (e.ColumnIndex == dGridDetails.Columns["Tax"].Index && e.RowIndex >= 0)
                {
                    if (!Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Tax"].Value))
                        if (Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Tax"].Value) > 0)
                            txtVATPerc.Text = "0";
                }
                calc_row_amt();
                FunCalculate();
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void calc_row_amt()
        {
            decimal tmpAmt;
            decimal totSGstaAmount;
            decimal totCGstaAmount;
            decimal totIGstaAmount;
        

            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                tmpAmt = (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) - (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));
                tmpAmt = Convert.ToDecimal(string.Format("{0:0.00}", tmpAmt));
                dGridDetails.Rows[i].Cells["Amount1"].Value = tmpAmt + (tmpAmt * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Tax"].Value) / 100) ;


                if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["IGST"])
                {
                    if (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value) > 0)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = 0;
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value = 0;
                    }

                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value) + IGstAmount;
                }
                else if ((dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["SGST"]))
                {
                    if (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value) > 0)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = 0;
                    }
                }
                else if ((dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["CGST"]))
                {
                    if (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value) > 0)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = 0;
                    }
                }

                totSGstaAmount = (((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["SGST"].Value) / 100)));
                dGridDetails.Rows[i].Cells["SGSTValues"].Value = totSGstaAmount;
                //dGridDetails.Rows[i].Cells["Amount1"].Value = tmpAmt + totSGstaAmount;

                totCGstaAmount = (((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["CGST"].Value) / 100)));
                dGridDetails.Rows[i].Cells["CGSTValues"].Value = totCGstaAmount;
                //dGridDetails.Rows[i].Cells["Amount1"].Value = tmpAmt + totCGstaAmount;

                totIGstaAmount = (((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGST"].Value) / 100)));
                dGridDetails.Rows[i].Cells["IGSTValues"].Value = totIGstaAmount;

                dGridDetails.Rows[i].Cells["Amount1"].Value = tmpAmt + Convert.ToDecimal(dGridDetails.Rows[i].Cells["SGSTValues"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["CGSTValues"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGSTValues"].Value);


                //double IGST=Convert.ToDouble(dGridDetails.Rows[i].Cells["IGST"].Value);

                //if (((Convert.ToDouble(dGridDetails.Rows[i].Cells["IGST"].Value)) > 0) || ( (IGST)!= 0))
                //{
                //     dGridDetails.Rows[i].Cells["SGST"].Value = "0";
                //     dGridDetails.Rows[i].Cells["SGSTValues"].Value = "0";
                //     dGridDetails.Rows[i].Cells["CGST"].Value = "0";
                //     dGridDetails.Rows[i].Cells["CGSTValues"].Value = "0";
                //     totIGstaAmount = (((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGST"].Value) / 100)));
                //     dGridDetails.Rows[i].Cells["IGSTValues"].Value = totIGstaAmount;
                //     dGridDetails.Rows[i].Cells["Amount1"].Value = tmpAmt + totIGstaAmount;
                //     dGridDetails.Rows[i].Cells["Amount1"].Value = tmpAmt + Convert.ToDecimal(dGridDetails.Rows[i].Cells["SGSTValues"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["CGSTValues"].Value) + Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGSTValues"].Value);
                //}


            }
        }

        private void FunCalculate()
        {
            try
            {
                decimal tot = 0;
                decimal pack_forwd = 0;
                decimal CessEd = 0;
                decimal highcessED = 0;
                decimal Excise = 0;

                int a = dGridDetails.RowCount;
                calc_row_amt();
                if (a > 0)
                {
                    for (int i = 0; i < a; i++)
                        tot = tot + Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount1"].Value);
                    //tot = tot + ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));
                }


                //if (Convert.ToDecimal(txtdiscAmt.Text == "" || txtdiscAmt.Text == "0" ? 0 : Convert.ToDecimal(txtdiscAmt.Text)) > 0)
                //    tot = tot - Convert.ToDecimal(txtdiscAmt.Text == "" ? 0 : Convert.ToDecimal(txtdiscAmt.Text));
                //else
                //    tot = tot - (tot * Convert.ToDecimal(txtdiscPerc.Text == "" ? 0 : Convert.ToDecimal(txtdiscPerc.Text)) / 100);

                if (Convert.ToDecimal(txtExcise.Text == "" || txtExcise.Text == "0" ? 0 : Convert.ToDecimal(txtExcise.Text)) == 0)
                {
                    //if (Convert.ToDecimal(txtPFPerc.Text == "" || txtPFPerc.Text == "0" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
                    //    pack_forwd = (tot * Convert.ToDecimal(txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) / 100);  //'THIS WILL BE AN EXTRA NOT HAVING ANY CONDITIONS WITH TAXES
                    //else
                    //    pack_forwd = Convert.ToDecimal(txtPFAmt.Text == "" ? 0 : Convert.ToDecimal(txtPFAmt.Text));

                    //tot = tot + pack_forwd;
                    //CessEd = ((tot * Convert.ToDecimal(txtExcise.Text == "" ? 0 : Convert.ToDecimal(txtExcise.Text)) / 100) * Convert.ToDecimal(txtCessED.Text == "" ? 0 : Convert.ToDecimal(txtCessED.Text)) / 100);
                    //highcessED = ((tot * Convert.ToDecimal(txtExcise.Text == "" ? 0 : Convert.ToDecimal(txtExcise.Text)) / 100) * Convert.ToDecimal(txtHighCessED.Text == "" ? 0 : Convert.ToDecimal(txtHighCessED.Text)) / 100);
                    //tot = (tot + (tot * Convert.ToDecimal(txtExcise.Text == "" ? 0 : Convert.ToDecimal(txtExcise.Text)) / 100) + CessEd + highcessED);
                    tot = (tot + Convert.ToDecimal(txtTransChrgs.Text == "" ? 0 : Convert.ToDecimal(txtTransChrgs.Text)));
                    //if (Convert.ToDecimal(txtCSTPerc.Text == "" || txtCSTPerc.Text == "0" ? 0 : Convert.ToDecimal(txtCSTPerc.Text)) != 0)
                    //    tot = (tot + ((tot - Convert.ToDecimal(txtTransChrgs.Text == "" ? 0 : Convert.ToDecimal(txtTransChrgs.Text))) * Convert.ToDecimal(txtCSTPerc.Text == "" ? 0 : Convert.ToDecimal(txtCSTPerc.Text)) / 100));
                    //else if (Convert.ToDecimal(txtVATPerc.Text == "" || txtVATPerc.Text == "0" ? 0 : Convert.ToDecimal(txtVATPerc.Text)) != 0)
                    //    tot = (tot + (tot * Convert.ToDecimal(txtVATPerc.Text == "" ? 0 : Convert.ToDecimal(txtVATPerc.Text)) / 100));
                    tot = (tot + Convert.ToDecimal(txtOtherChrgs.Text == "" ? 0 : Convert.ToDecimal(txtOtherChrgs.Text)));
                }
                else
                {
                    //if (Convert.ToDecimal(txtPFPerc.Text == "" || txtPFPerc.Text == "0" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
                    //    pack_forwd = (tot * Convert.ToDecimal(txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) / 100);
                    //else
                    //    pack_forwd = Convert.ToDecimal(txtPFAmt.Text == "" ? 0 : Convert.ToDecimal(txtPFAmt.Text));

                    //pack_forwd = Math.Round(pack_forwd);
                    //tot = (tot + pack_forwd);
                    //Excise = ((tot * Convert.ToDecimal(txtExcise.Text == "" ? 0 : Convert.ToDecimal(txtExcise.Text)) / 100));
                    //Excise = Math.Round(Excise);
                    //CessEd = (Excise * Convert.ToDecimal(txtCessED.Text == "" ? 0 : Convert.ToDecimal(txtCessED.Text)) / 100);
                    //CessEd = Math.Round(CessEd);
                    //highcessED = ((tot * Convert.ToDecimal(txtExcise.Text == "" ? 0 : Convert.ToDecimal(txtExcise.Text)) / 100) * Convert.ToDecimal(txtHighCessED.Text == "" ? 0 : Convert.ToDecimal(txtHighCessED.Text)) / 100);
                    //highcessED = Math.Round(highcessED);
                    //tot = (tot + Excise + CessEd + highcessED);
                    //if (Convert.ToDecimal(txtCSTPerc.Text == "" || txtCSTPerc.Text == "0" ? 0 : Convert.ToDecimal(txtCSTPerc.Text)) != 0)
                    //{
                    //    Excise = ((tot * Convert.ToDecimal(txtCSTPerc.Text == "" ? 0 : Convert.ToDecimal(txtCSTPerc.Text)) / 100));
                    //    Excise = Math.Round(Excise);
                    //    tot = (tot + Excise + Convert.ToDecimal(txtTransChrgs.Text == "" ? 0 : Convert.ToDecimal(txtTransChrgs.Text)));
                    //}
                    //else if (Convert.ToDecimal(txtVATPerc.Text == "" || txtVATPerc.Text == "0" ? 0 : Convert.ToDecimal(txtVATPerc.Text)) != 0)
                    //{
                    //    tot = (tot + Convert.ToDecimal(txtTransChrgs.Text == "" ? 0 : Convert.ToDecimal(txtTransChrgs.Text)));
                    //    Excise = ((tot * Convert.ToDecimal(txtVATPerc.Text == "" ? 0 : Convert.ToDecimal(txtVATPerc.Text)) / 100));
                    //    Excise = Math.Round(Excise);
                    //    tot = tot + Excise;
                    //}
                    tot = (tot + Convert.ToDecimal(txtOtherChrgs.Text == "" ? 0 : Convert.ToDecimal(txtOtherChrgs.Text)));
                }
                   decimal ServTax = (Convert.ToDecimal(txtServTax.Text == "" ? 0 : Convert.ToDecimal(txtServTax.Text)));

                //tot = (tot + ServTax * Convert.ToDecimal(txtOtherChrgs.Text == "" ? 0 : Convert.ToDecimal(txtOtherChrgs.Text)) / 100);
                //tot = (tot + (tot * Convert.ToDecimal(txtTDS.Text == "" ? 0 : Convert.ToDecimal(txtTDS.Text)) / 100));
                if (IsRoundoff == true)
                tot = Math.Round(tot);
                txtVal.Text = tot.ToString("0.00");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }




        private void txtdiscPerc_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtdiscPerc);
        }




        private void txtdiscAmt_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtdiscAmt);
        }



        private void txtPFPerc_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtPFPerc);
        }



        private void txtPFAmt_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtPFAmt);
        }



        private void txtExcise_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtExcise);
        }



        private void txtCessED_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtCessED);
        }



        private void txtHighCessED_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtHighCessED);
        }



        private void txtVATPerc_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtVATPerc);
        }



        private void txtCSTPerc_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtCSTPerc);
        }



        private void txtServTax_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtServTax);
        }



        private void txtTDS_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtTDS);
        }


        private void txtTransChrgs_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtTransChrgs);
        }



        private void txtOtherChrgs_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtOtherChrgs);
        }

        private void txtPLA_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtPLA);
        }

        private void txtPLA_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtPLA);
        }

        private void txtVal_DoubleClick(object sender, EventArgs e)
        {
            FunCalculate();
        }


        private void dGridDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dGridDetails.IsCurrentCellDirty)
            {
                dGridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }


        //private void dGridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        //{
        //    clsDcInvoice objDcInvoice = new clsDcInvoice();
        //    if (e.Exception.Message == "DataGridViewComboBoxCell value is not valid.")
        //    {
        //        //object value = dGridDetails.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
        //        //if (!((DataGridViewComboBoxColumn)dGridDetails.Columns[e.ColumnIndex]).Items.Contains(value))
        //        //{
        //        //    ((DataGridViewComboBoxColumn)dGridDetails.Columns[e.ColumnIndex]).Items.Add(value);
        //        //    e.ThrowException = false;
        //        //}
        //        for (int i = 0; i < dGridDetails.Rows.Count; i++)
        //        {
        //            string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
        //            DataTable table = new DataTable();
        //            table = objDcInvoice.LoadDrwCodeDescriptionDetls(tItemId);

        //            if (table.Rows.Count > 0)
        //            {
        //                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
        //                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
        //            }
        //        }
        //        e.ThrowException = false;
        //    }
        //}


        private void btnView_Click(object sender, EventArgs e)
        {
            btnAddRecord.Enabled = true;
            ViewFunction();
            reset_buttons();
        }

        private void ViewFunction()
        {
            try
            {
                new_flag = false;
                clsDcInvoice objDcInvoice = new clsDcInvoice();
                clsVDcInvoice objVDcInvoice = new clsVDcInvoice();

                if ((objDcInvoice.CountDcInvoice()) == true)
                {
                    Variabl.gViewForm = "FrmDcInvoice";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        LoadDefaults();
                        txtDcInvId.Text = Variabl.gViewValue;

                        objVDcInvoice = objDcInvoice.GetDcInv(txtDcInvId.Text.Trim());

                        txtDcInvId.Text = objVDcInvoice.DcInvId.ToString();
                        cmbCust.Text = objVDcInvoice.CustomerId.ToString();
                        cmbCust.Text = General.Retrieve_Name("select CustName from Customer where CustId=" + objVDcInvoice.CustomerId + "");
                        if (objVDcInvoice.PONo != "")
                        {
                            General.Load_Combo(cmbPONo, "select * from MfgPO where poid in(select poid from mfgposub where itmcancl=false)and CustId=" + objVDcInvoice.CustomerId + " and cancl=false");
                            cmbPONo.Text = objVDcInvoice.PONo;
                        }
                        txtInvNo.Text = objVDcInvoice.InvNo.ToString();
                        dtpInvDate.Value = Convert.ToDateTime(objVDcInvoice.InvDate);
                        //objVDcInvoice.Cust = cmbCust.Text.Trim();
                        cmbConsignee.Text = General.Retrieve_Name("select CustName from Customer where CustId=" + objVDcInvoice.Consignee + "");
                        dtpPODate.Value = Convert.ToDateTime(objVDcInvoice.PODate);
                        dtpDispatchDate.Value = Convert.ToDateTime(objVDcInvoice.DispatchDate);
                        txteSugam.Text = objVDcInvoice.eSugam;
                        dtpeSugam.Value = Convert.ToDateTime(objVDcInvoice.eSugamDate);
                        txtct3.Text = objVDcInvoice.ct3;
                        CmbTransport.Text = objVDcInvoice.Transport;
                        cmbVehicleno.Text = objVDcInvoice.Vehicleno;
                        CmbTransfrom.Text = objVDcInvoice.Transfrom;
                        CmbTransTo.Text = objVDcInvoice.TransTo;
                        txtPayTerm.Text = objVDcInvoice.PayTerm;
                        txtInvRem.Text = objVDcInvoice.InvRem;
                        txtPLA.Text = objVDcInvoice.PLA.ToString();
                        txtdiscPerc.Text = objVDcInvoice.discPerc.ToString();
                        txtdiscAmt.Text = objVDcInvoice.discAmt.ToString();
                        txtPFPerc.Text = objVDcInvoice.PFPerc.ToString();
                        txtPFAmt.Text = objVDcInvoice.PFAmt.ToString();
                        txtExcise.Text = objVDcInvoice.Excise.ToString();
                        txtCessED.Text = objVDcInvoice.CessED.ToString();
                        txtHighCessED.Text = objVDcInvoice.HighCessED.ToString();
                        txtVATPerc.Text = objVDcInvoice.VATPerc.ToString();
                        txtCSTPerc.Text = objVDcInvoice.CSTPerc.ToString();
                        txtServTax.Text = objVDcInvoice.ServTax.ToString();
                        txtTDS.Text = objVDcInvoice.TDS.ToString();
                        txtTransChrgs.Text = objVDcInvoice.TransChrgs.ToString();
                        txtOtherChrgs.Text = objVDcInvoice.OtherChrgs.ToString();
                        txtVal.Text = objVDcInvoice.Val.ToString();

                        if (objVDcInvoice.FormH == true)
                            chkFormH.Checked = true;
                        if (objVDcInvoice.CST == true)
                            chkCST.Checked = true;

                        chkSent.Checked = objVDcInvoice.Sent;
                        dtpSentDate.Value = Convert.ToDateTime(objVDcInvoice.SentDate);

                        InvCancl = objVDcInvoice.InvCancl;

                        if (InvCancl == true)
                        {
                            lblCancel.Visible = true;

                            timer1.Interval = _blinkFrequency;
                            timer1.Start();
                        }
                        else
                            lblCancel.Visible = false;

                        //objVDcInvoice.CompanyId = Variabl.gCompanyId;

                        clsDcInvoice objDCInvoice = new clsDcInvoice();
                        objDCInvoice.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                        objDCInvoice.Laod_GridDetails(ItemCode, ItemName, UOM, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));

                        DCInvoiceGridDetails = objDcInvoice.GetGridDcInvoice(txtInvNo.Text.Trim(), Convert.ToInt32(cmbPONo.SelectedValue), btnView);
                        dGridDetails.DataSource = DCInvoiceGridDetails;
                        decimal tmpQty;
                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                            DataTable table = new DataTable();
                            table = objDcInvoice.LoadDrwCodeDescriptionDetls(tItemId);

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                                dGridDetails.Rows[i].Cells["HSNCode"].Value = General.Retrieve_Name("select HSNCode from Item where Itemid = " + tItemId);
                                //dGridDetails.Rows[i].Cells["SGST"].Value = table.Rows[0]["SGST"].ToString();
                                //dGridDetails.Rows[i].Cells["SGST"].Value = General.Retrieve_Decimal("select SGST from DcInvSub where DcInvId = " + Convert.ToDecimal(DCInvoiceGridDetails.Rows[i]["DcInvId"]));
                                //dGridDetails.Rows[i].Cells["SGST"].Value = General.Retrieve_Decimal("select SGST from DcInvSub where DcInvId = " + Convert.ToDecimal(DCInvoiceGridDetails.Rows[i]["DcInvId"]));
                                //dGridDetails.Rows[i].Cells["CGST"].Value = General.Retrieve_Decimal("select CGST from DcInvSub where DcInvId = " + Convert.ToDecimal(DCInvoiceGridDetails.Rows[i]["DcInvId"]));
                                //dGridDetails.Rows[i].Cells["IGST"].Value = General.Retrieve_Decimal("select IGST from DcInvSub where DcInvId = " + Convert.ToDecimal(DCInvoiceGridDetails.Rows[i]["DcInvId"]));
                                //dGridDetails.Rows[i].Cells["SGSTValues"].Value = General.Retrieve_Decimal("select SGSTValues from DcInvSub where DcInvId = " + Convert.ToDecimal(DCInvoiceGridDetails.Rows[i]["DcInvId"]));
                                //dGridDetails.Rows[i].Cells["CGSTValues"].Value = General.Retrieve_Decimal("select CGSTValues from DcInvSub where DcInvId = " + Convert.ToDecimal(DCInvoiceGridDetails.Rows[i]["DcInvId"]));
                                //dGridDetails.Rows[i].Cells["IGSTValues"].Value = General.Retrieve_Decimal("select IGSTValues from DcInvSub where DcInvId = " + Convert.ToDecimal(DCInvoiceGridDetails.Rows[i]["DcInvId"]));
                                dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("select ProdName from products where prodid= " + Convert.ToInt16(DCInvoiceGridDetails.Rows[i]["productid"])); //table.Rows[0]["ItemName"].ToString();
                                dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
                               

                                if (General.Chk_Rec_Exist("select count(*) from DcInv where InvAsPerRej=true and DcInvId=" + Convert.ToInt16(DCInvoiceGridDetails.Rows[i]["DcInvId"].ToString())) == true)
                                    tmpQty = Convert.ToDecimal(DCInvoiceGridDetails.Rows[i]["Qty"]) - Convert.ToDecimal(DCInvoiceGridDetails.Rows[i]["rejQty"]) - Convert.ToDecimal(DCInvoiceGridDetails.Rows[i]["rewQty"]);
                                else
                                    tmpQty = Convert.ToDecimal(DCInvoiceGridDetails.Rows[i]["Qty"]);
                                dGridDetails.Rows[i].Cells["Qty"].Value = tmpQty;
                                if (redStock == true)
                                    dGridDetails.Rows[i].Cells["StkQty"].Value = General.Retrieve_Decimal("select sum(balqty) from StoreAddSub where ItemId=" + tItemId);
                                if (objVDcInvoice.PONo != "")
                                    dGridDetails.Rows[i].Cells["POBalQty"].Value = General.Retrieve_Decimal("select sum(QtyToSend) from MfgPOsub where ItemId=" + tItemId + " And [Size]='" + DCInvoiceGridDetails.Rows[i]["Size"].ToString() + "' And [Colour]='" + DCInvoiceGridDetails.Rows[i]["Colour"].ToString().Replace("'", "''") + "' and POId = (select POId from MfgPO where CustId=" + cmbCust.SelectedValue + " and pono='" + cmbPONo.Text.Replace("'", "''") + "' and POTally=false)");
                            }
                        }
                        FunCalculate();
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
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
                funEdit();
            }
            else
            {
                funSave();
                txtCSTPerc.Text = "0";
            }
        }

        private void funEdit()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
        }


        private void btnReset_Click(object sender, EventArgs e)
        {
            funClear();

            if (Convert.ToBoolean(General.Retrieve_Name("Select PDF from MiscMore")) == true)
                chkPDF.Checked = true;
            else
                chkPDF.Checked = false;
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

        private void dGridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            clsDcInvoice objDcInvoice = new clsDcInvoice();
            if (e.Exception.Message == "DataGridViewComboBoxCell value is not valid.")
            {
                //object value = dGridDetails.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                //if (!((DataGridViewComboBoxColumn)dGridDetails.Columns[e.ColumnIndex]).Items.Contains(value))
                //{
                //    ((DataGridViewComboBoxColumn)dGridDetails.Columns[e.ColumnIndex]).Items.Add(value);
                //    e.ThrowException = false;
                //}
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                    DataTable table = new DataTable();
                    table = objDcInvoice.LoadDrwCodeDescriptionDetls(tItemId);

                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                        //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                        //dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
                    }
                }
                e.ThrowException = false;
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
                clsDcInvoice objDcInvoice = new clsDcInvoice();
                if (objDcInvoice.chk_for_modi_or_Del(Convert.ToInt16(txtDcInvId.Text), txtInvNo.Text) == true)
                {
                    getGvDetailsIntoTable();
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        objDcInvoice.Update_Dele_With_MfgPO(txtDcInvId.Text);
                        Delete_Details_DcInvId_from_DB(); //'delete the child records in dcInvSub                        
                        if (objDcInvoice.DeleteDcInvoice(Convert.ToInt16(txtDcInvId.Text)) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            funClear();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void lblCformDetail_Click(object sender, EventArgs e)
        {
            //if (txtDcInvId.Text.Trim() == "")
            //    MessageBox.Show(Form.ActiveForm, "Employee Name should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            //else
            //{
            Variabl.gC_FORMVAL = 3;
            Variabl.gDcInvoiceID = Convert.ToInt32(txtDcInvId.Text.Trim());
            Variabl.gC_InvoiceNo = txtInvNo.Text.Trim();
            FrmCformDetails chFrmCformDetails = new FrmCformDetails();
            chFrmCformDetails.ShowDialog();
            //}
        }

        private void lblForm39_Click(object sender, EventArgs e)
        {
            Variabl.gpr_table = "DCCUMINV";
            Variabl.gDcInvoiceID = Convert.ToInt32(txtDcInvId.Text.Trim());
            Variabl.gC_FORMVAL = 3;

            clsVForm39 objVForm39 = new clsVForm39();
            clsVForm39.TransMode = CmbTransport.Text;
            clsVForm39.VehicleNo = cmbVehicleno.Text;
            clsVForm39.InvDate = dtpInvDate.Value;
            objVForm39.DocuNature = "INV No:" + txtInvNo.Text + " Dated: " + dtpInvDate.Value.ToString("dd/MM/yyyy");
            int Good_val = 0;
            int sng_totQty = 0;
            for (int i = 0; i < dGridDetails.RowCount; i++)
            {

                sng_totQty = sng_totQty + Convert.ToInt16(dGridDetails.Rows[i].Cells["Qty"].Value);
                Good_val = Good_val + Convert.ToInt32(dGridDetails.Rows[i].Cells["Amount1"].Value);
            }
            clsVForm39.GoodsQty = sng_totQty + " " + General.Retrieve_Name("select Measureunit from Item where ItemId=" + dGridDetails.Rows[0].Cells["ItemId"].Value + "");
            clsVForm39.GoodsVal = Good_val;

            FrmForm39 FrmForm39 = new FrmForm39();
            FrmForm39.ShowDialog();
        }

        private void lblDebitNote_Click(object sender, EventArgs e)
        {
            Variabl.gdcRinvRpo = "DCINV";
            Variabl.gDcInvoiceID = Convert.ToInt32(txtDcInvId.Text.Trim());
            Variabl.gC_InvoiceNo = txtInvNo.Text.Trim();
            Variabl.gC_FORMVAL = 3;
            FrmDbCrNote FrmDbCrNote = new FrmDbCrNote();
            FrmDbCrNote.ShowDialog();
        }

        private void btnPrintTaxInv_Click(object sender, EventArgs e)
        {
            int MaxRows;

            int CurrSheet = 1;
            double calc_no_of_sheets;
            int X;
            int rc;
            int a;
            int i;


            if (dGridDetails.Rows.Count > 0)
            {
                if (General.Chk_Rec_Exist("Select * from Misc") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\MFGDcINV.xlt";
                Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);
                //Excel.Workbook excelWorkbook = app.Workbooks.Open(workbookPath,
                //        0, false, 5, "", "", false, Excel.XlPlatform.xlWindows, "",
                //        true, false, 0, true, false, false);
                Excel.Sheets excelSheets = excelWorkbook.Worksheets;
                Microsoft.Office.Interop.Excel._Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                app.Visible = true;

                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    a = 24;
                    MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='mfginv'");

                    // Print Company Address
                    worksheet.Cells[3, 1] = Variabl.gCompanyName;
                    string temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
                    string[] arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    int AddLineNo = 4;
                    int Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 1] = arr[i];
                    }
                    // Endof Print Company Addresss
                    


                    // Print Customer Address
                    worksheet.Cells[12, 2] = cmbCust.Text;
                    temp = General.Retrieve_Name("select custaddr from customer where custname='" + General.ReplStr(cmbCust.Text, "'", "''") + "'");
                    arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    AddLineNo = 13;
                    Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 2] = arr[i];
                    }
                    // Endof Print Customer Addresss
                     string cmbGSTNO = General.Retrieve_Name("Select VATRegNo from Customer Where CustId = (Select CustId from Customer Where CustName = '" + cmbCust.Text + "')");
                    //worksheet.Cells[21, 3] = cmbGSTNO;


                    worksheet.Cells[11, 6] = txtPreFixNo.Text + "" + txtInvNo.Text;
                    worksheet.Cells[12, 6] = "'" + dtpInvDate.Value.ToString("dd/MM/yyyy");

                    if (txtct3.Text == "")
                    {
                        worksheet.Cells[13, 6] = "";
                    }
                    else
                    {
                        worksheet.Cells[13, 6] = "Way Bill No:" + " " + txtct3.Text; //Way Bill No
                    }

                    
                    worksheet.Cells[14,7] =  CmbTransport.Text;

                    if (cmbPONo.Text != "")
                    {
                        worksheet.Cells[15, 5] = "Customer PO NO:" + " " + cmbPONo.Text;
                        worksheet.Cells[16, 5] = "Customer PO Date:" + " " + dtpPODate.Value.ToString("dd/MM/yyyy");


                        //Printing PI and PI Date 
                        worksheet.Cells[15, 8] = "Our Prof. Inv. No:" + " " + General.Retrieve_Name("select ProfInvNo from MfgPO where PONo = '" + cmbPONo.Text + "'");
                        string PIDate = General.Retrieve_Name("select ProfInvDate from MfgPO where PONo = '" + cmbPONo.Text + "'");

                        worksheet.Cells[16, 8] = "Our PI Date:" + " " + Convert.ToDateTime(PIDate).ToString("dd/MM/yyyy");

                        worksheet.Cells[17, 6] = "'" + dtpDispatchDate.Value.ToString("dd/MM/yyyy");
                    }
                    worksheet.Cells[55, 2] = txtInvRem.Text;
                    //if (General.Retrieve_Name("Select VendCode from Customer Where CustName = '" + General.ReplStr(cboCustomerName.Text, "'", "''") + "'") != "")
                    //    worksheet.Cells[20, 4] = "Cust Code : " + General.Retrieve_Name("Select VendCode from Customer Where CustName = '" + General.ReplStr(cboCustomerName.Text, "'", "''") + "'");

                    //worksheet.Cells[31, 3] = txtEnqNo.Text;
                    //if (txtEnqNo.Text != "")
                    //    worksheet.Cells[31, 6] = dtpEnqDate.Value;

                    //if (rdManufacturing.Checked == true)
                    //    worksheet.Cells[22, 5] = "Manufacturing";
                    //else
                    //    worksheet.Cells[22, 5] = "Labour";
                    DataTable Table = General.Get_DBRec_Details("Select * from Misc");
                    if (Table.Rows.Count != 0)
                    {
                        if (Table.Rows[0]["MyVATRegNo"].ToString() != "")
                        {
                            worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString();
                            if (Table.Rows[0]["MyPANNo"].ToString() != "")
                            {
                                worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString();
                                if (Table.Rows[0]["MyCSTNo"].ToString() != "")
                                    worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString() + " CST : " + Table.Rows[0]["MyCSTNo"].ToString();
                            }
                        }
                    }

                    worksheet.Cells[57, 5] = "For" + " " + Variabl.gCompanyName;
                    //worksheet.Cells[13, 5] = "Mode Of Transport:" + CmbTransport.Text;
                    //worksheet.Cells[14, 5] = "Vehicle No.:" + cmbVehicleno.Text;
                    worksheet.Cells[21, 3] = "Vendor Code: " + General.Retrieve_Name("SELECT VendCode FROM Customer WHERE CustName='" + General.ReplStr(cmbCust.Text, "'", "''") + "'");

                    Table = General.Get_DBRec_Details("select CSTno,LSTno, VATRegNo from Customer where CustName = '" + General.ReplStr(cmbCust.Text, "'", "''") + "'");
                    if (Table.Rows[0]["VATRegNo"].ToString() != "")
                    {
                        worksheet.Cells[17, 2] = "GSTIN : " + Table.Rows[0]["VATRegNo"].ToString();
                        if (Table.Rows[0]["CSTno"].ToString() != "")
                        {
                            worksheet.Cells[17, 2] = "GSTIN : " + Table.Rows[0]["VATRegNo"].ToString();
                            worksheet.Cells[21, 2] = " CST No : " + Table.Rows[0]["CSTno"].ToString();
                        }
                    }



                    //DataTable Table = General.Get_DBRec_Details("Select * from Misc");
                    //if (Table.Rows.Count != 0)
                    //{
                    //    if (Table.Rows[0]["MyVATRegNo"].ToString() != "")
                    //    {
                    //        worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString();
                    //        if (Table.Rows[0]["MyPANNo"].ToString() != "")
                    //        {
                    //            worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString();
                    //            if (Table.Rows[0]["MyCSTNo"].ToString() != "")
                    //                worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString() + " CST : " + Table.Rows[0]["MyCSTNo"].ToString();
                    //        }
                    //    }
                    //}

                    //worksheet.Cells[57, 5] = "For" + " " + Variabl.gCompanyName;
                    ////worksheet.Cells[13, 5] = "Mode Of Transport:" + CmbTransport.Text;
                    ////worksheet.Cells[14, 5] = "Vehicle No.:" + cmbVehicleno.Text;
                    //worksheet.Cells[21, 3] = "Vendor Code: " + General.Retrieve_Name("SELECT VendCode FROM Customer WHERE CustName='" + General.ReplStr(cmbCust.Text, "'", "''") + "'");

                    //Table = General.Get_DBRec_Details("select CSTno,LSTno, VATRegNo from Customer where CustName = '" + General.ReplStr(cmbCust.Text, "'", "''") + "'");
                    //if (Table.Rows[0]["VATRegNo"].ToString() != "")
                    //{
                    //    worksheet.Cells[17, 2] = "TIN : " + Table.Rows[0]["VATRegNo"].ToString();
                    //    if (Table.Rows[0]["CSTno"].ToString() != "")
                    //    {
                    //        worksheet.Cells[17, 2] = "TIN : " + Table.Rows[0]["VATRegNo"].ToString();
                    //        worksheet.Cells[21, 2] = " CST No : " + Table.Rows[0]["CSTno"].ToString();
                    //    }
                    //}



                    if (dGridDetails.Rows.Count > MaxRows)
                    {
                        //calc_no_of_sheets = dGridDetails.Rows.Count - MaxRows;
                        calc_no_of_sheets = (double)dGridDetails.Rows.Count / (double)MaxRows;

                        if (Convert.ToInt32(calc_no_of_sheets) != calc_no_of_sheets)
                            calc_no_of_sheets = Math.Floor(calc_no_of_sheets) + 1;

                        for (X = 1; X < calc_no_of_sheets; X++)
                        //for (var x = MaxRows + 2; x <= dGridDetails.Rows.Count; x += MaxRows)
                        {

                            worksheet.Copy(After: worksheet);
                            CurrSheet = CurrSheet + 1;
                        }


                        // Sorting Worksheets
                        List<Microsoft.Office.Interop.Excel._Worksheet> for_sort = new List<Microsoft.Office.Interop.Excel._Worksheet>();

                        foreach (Microsoft.Office.Interop.Excel._Worksheet ws in excelWorkbook.Worksheets)
                        {
                            for_sort.Add(ws);
                        }

                        for_sort.Sort(delegate(Microsoft.Office.Interop.Excel._Worksheet wst1, Microsoft.Office.Interop.Excel._Worksheet wst2)
                        {
                            return wst1.Name.CompareTo(wst2.Name);//sort by worksheet's name
                        });

                        Microsoft.Office.Interop.Excel._Worksheet ws1, ws2;

                        for (i = 0; i < for_sort.Count; i++)
                        {
                            for (int j = 1; j <= excelWorkbook.Worksheets.Count; j++)
                            {
                                ws1 = (Microsoft.Office.Interop.Excel._Worksheet)excelWorkbook.Worksheets[j];
                                if (for_sort[i].Name == ws1.Name)
                                {
                                    ws2 = (Microsoft.Office.Interop.Excel._Worksheet)excelWorkbook.Worksheets[i + 1];
                                    ws1.Move(ws2, Type.Missing);
                                }
                            }
                        }
                        //End of Sorting
                    }


                    if (CurrSheet > 1)
                    {
                        for (X = 1; X <= CurrSheet; X++)
                        {
                            ((Excel.Worksheet)app.ActiveWorkbook.Sheets[X]).Activate();
                            worksheet = (Excel.Worksheet)excelSheets.get_Item(X);
                            worksheet.Cells[63, 1] = "Page " + X + " of " + CurrSheet;

                        }

                    }
                    else
                    {
                        worksheet.Cells[79, 1] = "";
                    }

                    rc = 0;
                    CurrSheet = 1;
                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                    worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                    String tmpPO, tmp;
                    int tmpCust, int_itemid;
                    double TotSGST = 0;
                    double TotIGST = 0;
                    double TotCGST = 0;


                    double TotSCGST = 0;
                    double TotIIGST = 0;
                    Double TotAmt;
                    decimal Qty;
                  string HSN;
                    double dblTotalQty;
                    TotAmt = 0;
                    dblTotalQty = 0;

                    for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
                    {
                        int_itemid = General.Retrieve_Id("select ItemId from dcinvsub where dcinvid =" + dGridDetails.Rows[X].Cells["DcInvId"].Value + "and slno=" + dGridDetails.Rows[X].Cells["SlNo"].Value);
                        worksheet.Cells[rc + a, 1] = X + 1;

                        tmp = General.Retrieve_Name("select MeasureUnit from Item where ItemId=(select ItemId from DcInvSub where DcInvId = " + dGridDetails.Rows[X].Cells["DcInvId"].Value + " and SlNo = " + dGridDetails.Rows[X].Cells["SlNo"].Value + ")");
                        
                        worksheet.Cells[rc + a, 3] = dGridDetails.Rows[X].Cells["ItemCode"].Value + " " + dGridDetails.Rows[X].Cells["ItemName"].Value;
                        worksheet.Cells[rc + a, 4] = Convert.ToDouble(dGridDetails.Rows[X].Cells["HSNCode"].Value.ToString());
                        
                        worksheet.Cells[rc + a, 5] = dGridDetails.Rows[X].Cells["Size"].Value.ToString();
                        worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["Colour"].Value.ToString();
                        worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["Qty"].Value + " " + tmp;
                        //dblTotalQty = dblTotalQty + Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value);
                        dblTotalQty = dblTotalQty + Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value.ToString());
                        worksheet.Cells[rc + a, 8] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value.ToString());

                        worksheet.Cells[rc + a, 9] = Convert.ToDouble(dGridDetails.Rows[X].Cells["SGST"].Value);
                        worksheet.Cells[rc + a, 10] = Convert.ToDouble(dGridDetails.Rows[X].Cells["CGST"].Value);
                        worksheet.Cells[rc + a, 11] = Convert.ToDouble(dGridDetails.Rows[X].Cells["IGST"].Value);

                        TotSGST = TotSGST + Convert.ToDouble(dGridDetails.Rows[X].Cells["SGSTValues"].Value);
                        TotCGST = TotCGST + Convert.ToDouble(dGridDetails.Rows[X].Cells["CGSTValues"].Value);
                        TotIGST = TotIGST + Convert.ToDouble(dGridDetails.Rows[X].Cells["IGSTValues"].Value);

                        worksheet.Cells[rc + a, 12] = dGridDetails.Rows[X].Cells["Amount1"].Value.ToString();
                        TotAmt = TotAmt + Convert.ToDouble(dGridDetails.Rows[X].Cells["Amount1"].Value);
                        worksheet.Cells[44,7] = dblTotalQty +" "+tmp;
                        worksheet.Cells[44, 9] = TotAmt;
                        rc = rc + 1;

                        if (rc == MaxRows)
                        {
                            rc = 0;
                            worksheet.Cells[44, 7] = dblTotalQty + " " +tmp;
                            worksheet.Cells[44, 12] = TotAmt;
                            CurrSheet = CurrSheet + 1;

                            if (CurrSheet <= excelSheets.Count)
                            {

                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                                worksheet.Cells[rc + a - 1, 6] = "Previous Qty";
                                worksheet.Cells[rc + a - 1, 8] = "Bal B/F";
                                worksheet.Cells[rc + a - 1, 7] = dblTotalQty + " " + tmp;
                                worksheet.Cells[rc + a - 1, 9] = TotAmt;


                            }
                        }
                        worksheet.Cells[44, 11] = dblTotalQty +" "+ tmp;
                        worksheet.Cells[44, 12] = TotAmt;
                    }

                    double discAmount = 0;
                    var d = 0;// variable for storing product of TotAmt and txtdiscPerc
                    var v = 0;// variable for storing result d/100
                    if (Convert.ToInt32(txtdiscPerc.Text) > 0)
                    {
                        worksheet.Cells[45, 7] = "'" + Convert.ToInt32(txtdiscPerc.Text) + "%";
                        d = Convert.ToInt32(TotAmt) * Convert.ToInt32(txtdiscPerc.Text);
                        v = d / 100;
                        worksheet.Cells[45, 8] = v;
                        discAmount = v;
                    }
                    else
                    {
                        worksheet.Cells[45, 7] = "Rs.";
                        worksheet.Cells[45, 8] = Convert.ToInt32(txtdiscPerc.Text);
                        discAmount = Convert.ToInt32(txtdiscPerc.Text);
                    }

                    //if (Convert.ToInt32(txtPFPerc.Text) == 0 && Convert.ToInt32(txtPFAmt.Text) == 0)
                    //{
                    //    worksheet.Cells[46, 7] = "0.00";
                    //    worksheet.Cells[46, 8] = "0.00";
                    //}

                    //else if (Convert.ToInt32(txtPFPerc.Text) > 0)
                    //{
                    //    worksheet.Cells[46, 8] = (Convert.ToInt32(txtPFPerc.Text)) / 100;
                    //}

                    //else
                    //{
                    //    worksheet.Cells[46, 8] = "Rs. ";
                    //}

                    //worksheet.Cells[47, 7] = "'" + txtCSTPerc.Text + "%";
                    //worksheet.Cells[49, 7] = "'" +  txtVATPerc.Text + "%";
                    //worksheet.Cells[44, 9] = dblTotalQty;

                    if (Convert.ToInt32(txtOtherChrgs.Text) != 0) //Courier Charges
                    {
                        worksheet.Cells[47, 8] = Convert.ToInt32(txtOtherChrgs.Text);
                    }

                    else if (Convert.ToInt32(txtOtherChrgs.Text) == 0)
                    {
                        worksheet.Cells[47, 8] = "0.00";
                    }

                    //===================================To CALCULATE THE TOTAL of the invoice

                    double pack_forwd, vat, ServTax, cst, tot;
                    tot = 0;
                    if (dGridDetails.Rows.Count >= 1)
                    {
                        for (i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                        {
                            tot = tot + Convert.ToDouble(dGridDetails.Rows[i].Cells["Amount1"].Value);

                        }
                    }

                    if (Convert.ToDouble(txtdiscPerc.Text) != 0)
                    {
                        //worksheet.Cells[44, 5] = txtdiscPerc.Text + "%";

                    }
                    if (Convert.ToDouble(txtdiscPerc.Text) != 0)
                    {
                        worksheet.Cells[45, 7] = "'" + Convert.ToDouble(txtdiscPerc.Text) + "%";
                        worksheet.Cells[45, 8] = (Convert.ToDouble(dblTotalQty) * Convert.ToInt32(txtdiscPerc.Text)) / 100;
                        discAmount = (Convert.ToDouble(TotAmt) * Convert.ToDouble(txtdiscPerc.Text)) / 100;
                    }

                    tot = tot - discAmount;
                    if (Convert.ToDouble(txtPFPerc.Text) > 0)
                    {
                        pack_forwd = (tot * (Convert.ToDouble(txtPFPerc.Text)) / 100);
                    }
                    else
                    {
                        pack_forwd = Convert.ToDouble(txtPFAmt.Text);
                    }
                    pack_forwd = Convert.ToInt32(pack_forwd + (pack_forwd - Convert.ToDouble(pack_forwd)));
                    worksheet.Cells[46, 8] = pack_forwd;
                    tot = tot + pack_forwd;
                    worksheet.Cells[48, 8] = Convert.ToDouble(txtTransChrgs.Text);

                    if (Convert.ToDouble(txtCSTPerc.Text) == 0)
                    {
                        tot = tot + Convert.ToDouble(txtTransChrgs.Text);
                    }
                    //vat = (tot * Convert.ToDouble(txtVATPerc.Text) / 100);
                    //cst = (tot * Convert.ToDouble(txtCSTPerc.Text) / 100);
                    //if (vat == 0)
                    //{
                    //    vat = (tot * (Convert.ToDouble(txtCSTPerc.Text)) / 100);
                    //    worksheet.Cells[47, 8] = cst;
                    //}
                    //else
                    //{
                    //    worksheet.Cells[47, 8] = cst;
                    //    worksheet.Cells[48, 8] = Convert.ToDouble(txtTransChrgs.Text);
                    //    //worksheet.Cells[49, 8] = vat;
                    //}

                    worksheet.Cells[49, 8] = TotSGST.ToString("0.00");
                    worksheet.Cells[50, 8] = TotCGST.ToString("0.00");
                    worksheet.Cells[51, 8] = TotIGST.ToString("0.00");

                    if (Convert.ToDouble(txtCSTPerc.Text) != 0)
                    {
                        tot = tot + Convert.ToDouble(txtTransChrgs.Text);
                    }

                    //worksheet.Cells[51, 7] = Convert.ToDouble(txtServTax.Text) / 100;
                    //worksheet.Cells[47, 7] = (Convert.ToDouble(txtServTax.Text) * Convert.ToDouble(txtOtherChrgs.Text)) / 100;
                    tot = tot  + Convert.ToDouble(txtOtherChrgs.Text) + (Convert.ToDouble(txtServTax.Text) * Convert.ToDouble(txtOtherChrgs.Text)) / 100;

                    //============================================= END OF CALCULATING THE INVOICE VALUE

                    if (IsRoundoff == true)
                    {
                        //worksheet.Cells[53, 8] = ((tot - Convert.ToInt32(Math.Floor(Convert.ToDouble(tot)))) >= 0.5) ? (1 - (tot - Convert.ToInt32(Math.Floor(Convert.ToDouble(tot))))).ToString("0.00") : (-1 * (tot - Convert.ToInt32(Math.Floor(Convert.ToDouble(tot))))).ToString("0.00");
                        ////Original---->>worksheet.Cells[53, 8] = (Convert.ToDouble(tot) + (tot - Convert.ToDouble(tot))).ToString("0.00");
                        //worksheet.Cells[52, 8] = ((tot - Convert.ToDouble(tot)) >= 0.5 ? (1 - (tot - Convert.ToDouble(tot))).ToString("0.00") : (tot - Convert.ToDouble(tot)).ToString("0.00"));
                        worksheet.Cells[52, 8] = ((tot - Convert.ToInt32(Math.Floor(Convert.ToDouble(tot)))) >= 0.5) ? (1 - (tot - Convert.ToInt32(Math.Floor(Convert.ToDouble(tot))))).ToString("0.00") : (-1 * (tot - Convert.ToInt32(Math.Floor(Convert.ToDouble(tot))))).ToString("0.00");

                        string word = (Convert.ToInt32(Math.Floor(Convert.ToDouble(tot + (tot - Convert.ToInt32(Math.Floor(Convert.ToDouble(tot)))))))).ToString("0.00");
                        worksheet.Cells[53, 8] = word;
                        tot = Convert.ToDouble(word);

                        worksheet.Cells[54, 1] = "RUPEES" + " " + General.Write_Money_In_Words(tot);
                    }
                    else
                    {
                        worksheet.Cells[53, 8] = tot.ToString("0.00");
                    }

                    if (IsRoundoff == false && Convert.ToDouble(tot) != Convert.ToInt32(Convert.ToDouble(tot)))
                    {
                        tmp = "AND PAISE " + General.Write_Money_In_Words(Convert.ToDouble(Convert.ToDouble(tot) - Convert.ToInt32(Convert.ToDouble(tot))));
                    }
                    else
                    {
                        tmp = "";
                    }
                    if (IsRoundoff == false && Convert.ToDouble(tot) != Convert.ToDouble(Convert.ToDouble(tot)))
                    {
                        string aaa = tot.ToString("0.00");
                        tot = Convert.ToDouble(aaa);
                        //worksheet.Cells[54, 1] = ("RUPEES ." + General.Write_Money_In_Words(Convert.ToInt32(Convert.ToDouble(tot))) + tmp + "ONLY").ToUpper();
                        worksheet.Cells[54, 1] = "RUPEES ." + General.Write_Money_In_Words(tot);
                    }
                    else
                    {
                        string aaa = tot.ToString("0.00");
                        tot = Convert.ToDouble(aaa);
                        worksheet.Cells[54, 1] = "RUPEES ." + General.Write_Money_In_Words(tot);
                    }
                    int chk = chkFormH.Checked ? 1 : 0;
                    if (chk == 1)
                    {
                        worksheet.Cells[49, 3] = "No Taxes under Form H";
                    }

                    int chk1 = chkCST.Checked ? 1 : 0;
                    if (chk1 == 1)
                    {
                        worksheet.Cells[47, 3] = "Against Form 'C'";
                    }
                    worksheet.Cells[51, 1] = "PLA/RGA No: " + txtPLA.Text;


                    // If chkPreformat.Value = 0 Then
                    //    'Code for generating different copies for original, duplicate... etc in same work book 'Jagannath
                    int sheets, h;

                    sheets = excelSheets.Count;
                    for (h = 1; h <= General.Retrieve_Id("Select count(MfgInv) from MiscMoreSub Where MfgInv<>''") - 1; h++)
                    {
                        for (i = 1; i <= sheets; i++)
                        {
                            ((Excel.Worksheet)app.ActiveWorkbook.Sheets[i]).Activate();
                            worksheet = (Excel.Worksheet)excelSheets.get_Item(i);
                            worksheet.Copy(After: excelSheets[excelSheets.Count]);
                        }
                    }

                    int k, n;
                    int m = 1;
                    k = sheets;
                    Table = General.Get_DBRec_Details("Select * from MiscMoreSub Where MfgInv<>''");
                    if (Table.Rows.Count != 0)
                    {
                        for (n = 1; n <= Table.Rows.Count; n++)
                        {
                            for (i = m; i <= k; i++)
                            {
                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[i]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(i);
                                worksheet.PageSetup.RightHeader = Table.Rows[n - 1]["MfgInv"].ToString();
                                // worksheet.Cells[63, 1] = "Page " + i + " of " + excelSheets.Count;
                                //.activesheet.cells(58, 1).Value = "Page " & X & " of " & CurrSheet
                                //worksheet.PageSetup.RightFooter = "&P/&N"; // This worked correctly
                                //worksheet.Cells[63, 1] = "Page " + X + " of " + excelSheets.Count;
                                m = m + 1;
                            }
                            k = k + sheets;
                        }
                    }


                    //    'End of code for generating different copies for original, duplicate... etc in same work book 'Jagannath


                    excelWorkbook.Sheets.Select();

                    if (chkPDF.Checked == true || SendMail == true)
                    {
                        excelWorkbook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\SalesInv\\" + txtPreFixNo.Text + txtInvNo.Text + ".pdf");
                        app.DisplayAlerts = false;
                        app.Quit();
                        app.DisplayAlerts = true;
                        if (SendMail == false)
                            System.Diagnostics.Process.Start(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\SalesInv\\" + txtPreFixNo.Text + txtInvNo.Text + ".pdf");
                        else
                        {
                            //Send Mail to customer's email id using pdf file as an attachment

                            string filename;

                            filename=System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\SalesInv\\" + txtPreFixNo.Text + txtInvNo.Text + ".pdf";
                            MailMessage mail = new MailMessage();
                            SmtpClient SmtpServer = new SmtpClient(General.Retrieve_Name("Select EmailSMTP from MiscMore"));

                            mail.From = new MailAddress(General.Retrieve_Name("Select EmailFrom from MiscMore"));
                            //mail.To.Add (General.Retrieve_Name("Select Email from Customer Where CustName = '" + cmbCust.Text + "'"));
                            mail.To.Add (General.Retrieve_Name("Select Email from Customer Where CustName = '" + cmbCust.Text + "'"));
                            mail.Subject = "Invoice";
                            mail.Body = "Please find attached";
                            Attachment attachment = new Attachment(filename);
                            mail.Attachments.Add(attachment);
                            SmtpServer.Port = 465;
                            SmtpServer.Credentials = new System.Net.NetworkCredential(General.Retrieve_Name("Select EmailUN from MiscMore"), General.Retrieve_Name("Select EmailPWD from MiscMore"));
                            SmtpServer.EnableSsl= false;
                            SmtpServer.Send(mail);
                            MessageBox.Show(Form.ActiveForm, "e-Mail sent successfully!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        }
                    }
                    else
                    {
                        //excelWorkbook.PrintPreview();
                        //excelWorkbook = null;
                        //app = null;



                        excelWorkbook.PrintPreview();
                        excelWorkbook = null;
                        app = null;









                        //excelWorkbook.Worksheets.PrintOutEx();
                        //app.DisplayAlerts = false;
                        //app.Quit();
                        //app.DisplayAlerts = true;
                        //excelWorkbook = null;
                        //app = null;
                        //this.Cursor = Cursors.Default;










                    }

                    this.Cursor = Cursors.Default;


                } //end try
                catch (System.Exception ex)
                {
                    MessageBox.Show("Print Error!");
                    return;
                }



                //}
                //else
                //{
                //    dGridDetails.Controls.Remove(this.txtItemCode);
                //}

            }
        }

        private void txtdiscAmt_TextChanged(object sender, EventArgs e)
        {
            //if (txtdiscAmt.Text == "")
            //    txtdiscAmt.Text = "0";
            if (Convert.ToDecimal(txtdiscAmt.Text == "" ? 0 : Convert.ToDecimal(txtdiscAmt.Text)) > 0)
                txtdiscPerc.Text = "0";
            FunCalculate();
        }

        private void txtdiscPerc_TextChanged(object sender, EventArgs e)
        {


            //if (txtdiscPerc.Text == "")
            //    txtdiscPerc.Text = "0";
            if (Convert.ToDecimal(txtdiscPerc.Text == "" ? 0 : Convert.ToDecimal(txtdiscPerc.Text)) > 0)
                txtdiscAmt.Text = "0";
            FunCalculate();

        }

        private void txtPFPerc_TextChanged(object sender, EventArgs e)
        {
            //if (txtPFPerc.Text == "")
            //    txtPFPerc.Text = "0";
            if (Convert.ToDecimal(txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
                txtPFAmt.Text = "0";
            FunCalculate();
        }

        private void txtPFAmt_TextChanged(object sender, EventArgs e)
        {
            //if (txtPFAmt.Text == "")
            //    txtPFAmt.Text = "0";
            if (Convert.ToDecimal(txtPFAmt.Text == "" ? 0 : Convert.ToDecimal(txtPFAmt.Text)) > 0)
                txtPFPerc.Text = "0";
            FunCalculate();
        }

        private void txtExcise_TextChanged(object sender, EventArgs e)
        {
            //if (txtExcise.Text == "")
            //    txtExcise.Text = "0";          
            FunCalculate();

        }

        private void txtCessED_TextChanged(object sender, EventArgs e)
        {
            //if (txtCessED.Text == "")
            //    txtCessED.Text = "0";
            FunCalculate();

        }

        private void txtHighCessED_TextChanged(object sender, EventArgs e)
        {
            //if (txtHighCessED.Text == "")
            //    txtHighCessED.Text = "0";
            FunCalculate();

        }

        private void txtVATPerc_TextChanged(object sender, EventArgs e)
        {
            //if (txtVATPerc.Text == "")
            //    txtVATPerc.Text = "0";
            if (Convert.ToDecimal(txtVATPerc.Text == "" ? 0 : Convert.ToDecimal(txtVATPerc.Text)) > 0)
                txtCSTPerc.Text = "0";
            FunCalculate();
        }

        private void txtCSTPerc_TextChanged(object sender, EventArgs e)
        {
            //if (txtCSTPerc.Text == "")
            //    txtCSTPerc.Text = "0";
            if (Convert.ToDecimal(txtCSTPerc.Text == "" ? 0 : Convert.ToDecimal(txtCSTPerc.Text)) > 0)
                txtVATPerc.Text = "0";
            FunCalculate();
        }

        private void txtServTax_TextChanged(object sender, EventArgs e)
        {
            //if(txtServTax.Text == "")
            //txtServTax.Text = "0";
            FunCalculate();

        }

        private void txtTDS_TextChanged(object sender, EventArgs e)
        {
            //if (txtTDS.Text == "")
            //    txtTDS.Text = "0";
            FunCalculate();

        }

        private void txtTransChrgs_TextChanged(object sender, EventArgs e)
        {
            //if (txtTransChrgs.Text == "")
            //    txtTransChrgs.Text = "0";
            FunCalculate();
        }

        private void txtOtherChrgs_TextChanged(object sender, EventArgs e)
        {
            if (txtOtherChrgs.Text == "")
               txtOtherChrgs.Text = "0";
            FunCalculate();

        }

        private void FrmDCInvoice_KeyUp(object sender, KeyEventArgs e)
        {
            if (btnAdd.Enabled == false)
            {
                if (e.KeyCode == Keys.F10)
                {
                    if (lblCancel.Visible == false)
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Cancel this Invoice Bill? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                        if (res == DialogResult.Yes)
                        {
                            InvCancl = true;
                            lblCancel.Visible = true;
                            lblCancel.Text = "Cancelled...";
                            General.Execute_Query("update Dcinv set InvCancl=true  where dcinv=true And DcInvId=" + Convert.ToInt32(txtDcInvId.Text));
                        }
                    }
                    else //imgCancel.Visible = True
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Revert this Cancelled Invoice Bill?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                        if (res == DialogResult.Yes)
                        {
                            InvCancl = false;
                            lblCancel.Visible = false;
                            lblCancel.Text = "Cancelled...";
                            General.Execute_Query("update Dcinv set InvCancl=false   where dcinv=true And DcInvId=" + Convert.ToInt32(txtDcInvId.Text));
                        }
                    }
                    reset_buttons();
                }
            }
            if (e.KeyCode == Keys.F5)
            {
                FrmItem cfFrmItem = new FrmItem();//frm item master
                cfFrmItem.ShowDialog(this);
            }
        }

        private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            dGridDetails.CurrentCell.Style.BackColor = Color.SkyBlue;
        }

        private void dGridDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnPrintExciseInv_Click(object sender, EventArgs e)
        {

        }

        private void btnMail_Click(object sender, EventArgs e)
        {
            SendMail = true;
            btnPrintTaxInv_Click(sender, e);
            chkSent.Checked = true;
            dtpPODate.Value = DateTime.Now;
            General.Execute_Query("update DcInv set [Sent]=" + true + ",[SentDate]='" + DateTime.Now.ToShortDateString() + "' where DcInvId=" + txtDcInvId.Text.Trim() + "");
        }


        private void DispCurrRec()
        {
            try
            {
                //new_flag = false;
                clsDcInvoice objDcInvoice = new clsDcInvoice();
                clsVDcInvoice objVDcInvoice = new clsVDcInvoice();

                if (General.Chk_Rec_Exist("Select Count(*) from [MfgPo] where CompanyId = " + Variabl.gCompanyId + "") == true)
                {
                    DCInvoiceGridDetails = General.Clear_Grid("DcInvSub", "DcInvId");
                    dGridDetails.AutoGenerateColumns = false;
                    dGridDetails.DataSource = DCInvoiceGridDetails;


                    int POId = Convert.ToInt32(cmbPONo.SelectedValue);



                    objDcInvoice.Laod_GridDetails(ItemCode, ItemName, UOM, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                    


                    DataTable Table = new DataTable();
                    Table = objDcInvoice.GetGridDcInvoice(txtInvNo.Text.Trim(), Convert.ToInt32(cmbPONo.SelectedValue), btnView);
                    int tmpQty;
                    for (int i = 0; i < Table.Rows.Count; i++)
                    {

                        if (Table.Rows.Count > 0)
                        {
                            btnAddRecord_Click(null, null);
                            dGridDetails.Rows[i].Cells["SlNo"].Value = Table.Rows[i]["SlNo"].ToString();
                            dGridDetails.Rows[i].Cells["POId"].Value = Table.Rows[i]["POId"].ToString();
                            //dRow["DcInvId"] = Table.Rows[i]["DcInvId"].ToString();
                            dGridDetails.Rows[i].Cells["ItemId"].Value = Table.Rows[i]["ItemId"].ToString();
                            dGridDetails.Rows[i].Cells["UOM"].Value = Table.Rows[i]["UOM"].ToString();
                            dGridDetails.Rows[i].Cells["Size"].Value = Table.Rows[i]["Size"].ToString();
                            dGridDetails.Rows[i].Cells["Colour"].Value = Table.Rows[i]["Colour"].ToString();
                            dGridDetails.Rows[i].Cells["Qty"].Value = Convert.ToDouble(Table.Rows[i]["QtyToSend"]);
                            dGridDetails.Rows[i].Cells["Rate"].Value = Convert.ToDouble(Table.Rows[i]["Rate"]);
                            dGridDetails.Rows[i].Cells["Discount"].Value = Convert.ToDouble(Table.Rows[i]["Discount"]);
                            dGridDetails.Rows[i].Cells["DcNo"].Value = DcNo;
                            dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from Item where ItemId=" + Convert.ToInt32(Table.Rows[i]["ItemId"].ToString()) + "");
                            dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item where ItemId=" + Convert.ToInt32(Table.Rows[i]["ItemId"].ToString()) + "");  //tmp + ' ' + General.Retrieve_Name("Select ProdName from ProductS where prodid=" + Convert.ToInt32(Table.Rows[i]["productId"].ToString()) + "");
                            dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + Convert.ToInt32(Table.Rows[i]["ItemId"].ToString()) + "");
                            objDcInvoice.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                            objVDcInvoice = objDcInvoice.Laod_GridDetails_ItemName_Change(Convert.ToInt16(Table.Rows[i]["ItemId"]), Table.Rows[i]["Size"].ToString(), Table.Rows[i]["Colour"].ToString(), Convert.ToInt16(cmbCust.SelectedValue), Convert.ToInt16(cmbPONo.SelectedValue), Convert.ToInt16(txtDcInvId.Text), redStock, btnEdit);
                            dGridDetails.Rows[i].Cells["POBalQty"].Value = objVDcInvoice.POBalQty;
                            dGridDetails.Rows[i].Cells["StkQty"].Value = objVDcInvoice.StkQty;
                        }
                    }
                    calc_row_amt();
                    FunCalculate();
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void cmbPONo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //txtInvNo.Text = General.Retrieve_Name("select ProfInvNo from MfgPO where PONo='" + cmbPONo.Text + "'");
            clsVDcInvoice objVDcInvoice = new clsVDcInvoice();
            int CustId = General.Retrieve_Id("select CustId from Customer where CustName = '" + cmbCust.Text + "' ");
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from ProformaInv where InvNo = (Select ProfInvNo from MfgPo Where PoNo ='" + cmbPONo.Text + "' and CustId = " + CustId + ")");
            if (table.Rows.Count > 0)
            {
                txtPFPerc.Text = Convert.ToString(Convert.ToDecimal(table.Rows[0]["PFAmount"].ToString()));
                if (Convert.ToDecimal(txtPFAmt.Text) > 0)
                    txtPFPerc.Text = "0";
                txtPFPerc.Text = Convert.ToString(Convert.ToDecimal(table.Rows[0]["PFPerc"].ToString()));
                if (Convert.ToDecimal(txtPFPerc.Text) > 0)
                    txtPFAmt.Text = "0";
                txtExcise.Text = Convert.ToString(Convert.ToDecimal(table.Rows[0]["Excise"].ToString()));
                txtCessED.Text = Convert.ToString(Convert.ToDecimal(table.Rows[0]["cessOnED"].ToString()));
                txtHighCessED.Text = Convert.ToString(Convert.ToDecimal(table.Rows[0]["HighCessOnED"].ToString()));
                txtVATPerc.Text = Convert.ToString(Convert.ToDecimal(table.Rows[0]["TINPerc"].ToString()));
                txtCSTPerc.Text = Convert.ToString(Convert.ToDecimal(table.Rows[0]["CSTPerc"].ToString()));
                txtOtherChrgs.Text = Convert.ToString(Convert.ToDecimal(table.Rows[0]["OtherChrg"].ToString()));
                 //objVDcInvoice.InvRem = table.Rows[0]["InvRem"].ToString();
                txtTransChrgs.Text = Convert.ToString(Convert.ToDecimal(table.Rows[0]["TransChrgs"].ToString()));
                 //if (General.Chk_Rec_Exist("Select Count(*) from DCInv Where IsFormC=True and CustId=" + CustId) == true)
                chkCST.Checked = Convert.ToBoolean(table.Rows[0]["IsFormC"]);
                txtInvRem.Text = Convert.ToString(table.Rows[0]["Remark"].ToString());
            }

            DispCurrRec();
        }

        private void chkFormH_CheckedChanged(object sender, EventArgs e)
        {
            clsDcInvoice objDCInvoice = new clsDcInvoice();
            clsVDcInvoice objVDCInvoice = new clsVDcInvoice();

            int chk1 = chkFormH.Checked ? 1 : 0;
            if (chk1 == 1)
            {
                chkCST.Checked = false;
                //chkCST.Enabled = false;
                chkFormH.Enabled = true;
                lblCformDetail.Enabled = false;

                txtVATPerc.Text = "0";
                txtCSTPerc.Text = "0";
                txtServTax.Text = "0";
                objVDCInvoice.FormH = true;
                objVDCInvoice.ServTax = 0;
                objVDCInvoice.CSTPerc = 0;
                objVDCInvoice.CST = false;
                objVDCInvoice.VATPerc = 0;

            }
            else
            {
                chkCST.Enabled = true;
                chkFormH.Enabled = true;
                lblCformDetail.Enabled = false;
            }
        }

        private void chkCST_CheckedChanged(object sender, EventArgs e)
        {
            clsDcInvoice objDCInvoice = new clsDcInvoice();
            clsVDcInvoice objVDCInvoice = new clsVDcInvoice();

            int chk1 = chkCST.Checked ? 1 : 0;
            if (chk1 == 1)
            {
                chkFormH.Checked = false;
                //chkFormH.Enabled = false;
                chkCST.Enabled = true;
                lblCformDetail.Enabled = true;

                txtVATPerc.Text = "0";
                txtServTax.Text = "0";
                objVDCInvoice.VATPerc = 0;
                objVDCInvoice.ServTax = 0;
            }

            else
            {
                chkCST.Enabled = true;
                chkFormH.Enabled = true;
                lblCformDetail.Enabled = false;
            }
        }

        

        private void txtVATPerc_Click(object sender, EventArgs e)
        {
            chkCST.Checked = false;
        }

        private void cmbPONo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 46)
            {
                String row;
                row = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString();
                DataRow[] rows;
                rows = DCInvoiceGridDetails.Select("SlNo = '" + row + "'");
                foreach (DataRow r in rows)
                    DCInvoiceGridDetails.Rows.Remove(r);
            }
        }

       

        

     

      

        
       
    }
}


//int tItemId;
//decimal BalQtyToSend;
//if (objDcInvoice.tIsPoAvail == true)
//{
//    if (tItemId != 0)
//    {
//        if (btnEdit.Enabled == true)
//            if (General.Chk_Rec_Exist("select Count(*)  from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and custId=" + cmbCust.SelectedIndex + " and DcInvid=" + txtDcInvId + ")") == true)
//                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = BalQtyToSend + General.Retrieve_Id("select Qty from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and CustId=" + cmbCust.SelectedIndex + " and DcInvid=" + txtDcInvId + ")");
//            //chng_cell_color 12, vbRed, True, 3
//            else
//                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = BalQtyToSend;
//        //chng_cell_color 12, &H0, False, 3

//        else
//            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = BalQtyToSend;
//        //chng_cell_color 12, &H0, False, 3
//    }
//    else
//    {
//        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = 0;
//        //chng_cell_color 12, &H0, False, 3
//    }

//}


//if (redStock == true)
//{
//    if (tItemId != 0)
//    {
//        if (btnEdit.Enabled == true)
//            if (General.Chk_Rec_Exist("select Count(*)  from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where  custId=" + cmbCust.SelectedIndex + " and DcInvid=" + txtDcInvId + ")") == true)
//                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value = General.Retrieve_Id("select sum(balqty) from StoreAddSub where ItemId=" + tItemId) + General.Retrieve_Id("select Qty from DcInvSub where ItemId=" + tItemId + " and DcInvid=( select DcInvid  from DcInv  where CustId=" + cmbCust.SelectedIndex + " and DcInvid=" + txtDcInvId + ")");
//            //chng_cell_color 11, vbRed, True, 3
//            else
//                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value = General.Retrieve_Id("select sum(balqty) from StoreAddSub where ItemId=" + tItemId);
//        //chng_cell_color 11, &H0, False, 3

//        else
//            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value = General.Retrieve_Id("select sum(balqty) from StoreAddSub where ItemId=" + tItemId);
//        //chng_cell_color 11, &H0, False, 3
//    }
//    else
//    {
//        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value = 0;
//        //chng_cell_color 11, &H0, False, 3

//    }
//}