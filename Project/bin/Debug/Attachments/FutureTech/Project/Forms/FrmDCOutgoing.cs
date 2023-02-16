using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Excel = Microsoft.Office.Interop.Excel;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;



namespace eTrans.Forms
{
    public partial class FrmDCOutgoing : Form
    {
        frmLabourDeliveryChallenOutGridDetails chFLabourDeliveryChallenOutGridDetails = new frmLabourDeliveryChallenOutGridDetails();
        bool IsRoundoff;
        //bool redStock;
        bool redStock= true;
        bool new_flag;
        bool key_used;
      
        //bool editSet=false;
        public bool PO = false;
  

        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;

        String sysGenDCs = "";
        String sysGenJO = "";
        String sysGenJOItemWise;
        String sysGenDCsItemWise;
        String sysGenDCDatesItemWise;

        DataTable DCOutGridDetails = new DataTable();
        public int storeId { set; get; }

        //gIssuedStoreId{Set;get;}
        public FrmDCOutgoing()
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
                    //lblForm39.Visible = false;
                    lblRejRework.Visible = false;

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
                    //lblForm39.Visible = false;
                    lblRejRework.Visible = false;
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
                    //lblForm39.Visible = false;
                    lblRejRework.Visible = false;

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
                    //lblForm39.Visible = true;
                    lblRejRework.Visible = true;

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
                    //lblForm39.Visible = false;
                    lblRejRework.Visible = false;

                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";
                        btnPrintTaxInv.Enabled = true;
                        //lblForm39.Visible = false;
                        lblRejRework.Visible = false;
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
                    //lblForm39.Visible = true;
                    lblRejRework.Visible = true;

                    break;
            }
        }

        private void FrmDCOutgoing_Load(object sender, EventArgs e)
        {
            dGridDetails.Refresh();
            dGridDetails.RowCount = 0;
            new_flag = false;
            key_used = false;
            User_Value = General.Retrieve_Id("select mnuLabDCOut from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmDCOutgoing'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            General.Load_Combo(cmbAddToStore, "select * from Stores order by StoreName");
            cmbAddToStore.SelectedValue = 4;
            storeId = 4;
            Variabl.gAddStore = 4;

            ClearFields();
            LoadDefaults();
            if (redStock == false)
                dGridDetails.Columns["StkQty"].Visible = false;

            SetFormState(Convert.ToInt32(Enum_SetFormState.eLoad), Convert.ToInt32(User_Value));


        }

        public void ClearFields()
        {
            try
            {

                DCOutGridDetails = General.Clear_Grid("DcOutgoingSubInv", "DcId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = DCOutGridDetails;
                General.ClearControls(this);
                txtSGST.Text = "0";
                txtSGSTValue.Text = "0";
                txtCGST.Text = "0";
                txtCGSTValue.Text = "0";
                txtIGST.Text = "0";
                txtIGSTValue.Text = "0";
                cmbRefDCno.Text = "";
                CmbWorkOderNo.Text= "";
                cmbAddToStore.Text = "";
                cmbPONo.Text = "";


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
                btnEditRow.Enabled = true;
                Variabl.geditSet = true;

                btnAddRow.Enabled = false;
                btnDeleteRow.Enabled = false;
                funEdit();
            }
            else
            {
                funSave();
            }
        }

        private void funEdit()
        {
            SetFormState(Convert.ToInt32(Enum_SetFormState.eEdit), Convert.ToInt32(User_Value));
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
                new_flag = false;
                clsDCOutgoing objDCOutgoing = new clsDCOutgoing();
                clsVDCOutgoing objVDCOutgoing = new clsVDCOutgoing();

                if ((objDCOutgoing.CountDcInvoice()) == true)
                {
                    Variabl.gViewForm = "FrmDCOutgoing";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        LoadDefaults();
                        txtDcId.Text = Variabl.gViewValue;

                        objVDCOutgoing = objDCOutgoing.GetDcOutgoingInv(txtDcId.Text.Trim());

                        txtDcId.Text = objVDCOutgoing.DcId.ToString();
                        Variabl.gDcInvoiceID =  Convert.ToInt32(objVDCOutgoing.DcId.ToString());
                        cmbCust.Text = objVDCOutgoing.CustomerId.ToString();
                        cmbCust.Text = General.Retrieve_Name("select CustName from Customer where CustId=" + objVDCOutgoing.CustomerId + "");
                        if (objVDCOutgoing.PONo != "")
                        {
                            General.Load_Combo(cmbPONo, "select * from LabPO where poid in(select poid from Labposub where itmcancl=false)and CustId=" + objVDCOutgoing.CustomerId + "  and cancl=false");
                            cmbPONo.Text = objVDCOutgoing.PONo.ToString();
                        }
                        txtDCNo.Text = objVDCOutgoing.DCNo.ToString();
                        //cmbRefDCno.SelectedValue = objVDCOutgoing.RefDcNo.ToString();

                        //if (objVDCOutgoing.RefDcNo!= "")
                        //{
                        //    //General.Load_Combo1(cmbRefDCno, "select RefDcNo from dcoutgoinginv  where DcId=" + Variabl.gDcInvoiceID + "");
                        //    //cmbRefDCno.SelectedValue = General.Retrieve_Name("select RefDcNo from dcoutgoinginv  where DcId=" + Variabl.gDcInvoiceID + "");
                        //    cmbRefDCno.Text = General.Retrieve_Name("select RefDcNo from dcoutgoinginv  where DcId=" + Variabl.gDcInvoiceID + "");
                        //    //cmbRefDCno.Text = objVDCOutgoing.RefDcNo.ToString();

                        //}
                        cmbRefDCno.Text = objVDCOutgoing.RefDcNo.ToString();

                        dtpDCDate.Value = Convert.ToDateTime(objVDCOutgoing.DCDate);

                        txtInvId.Text = objVDCOutgoing.InvId.ToString();
                        dtpInvNo.Value = Convert.ToDateTime(objVDCOutgoing.InvDate);
                        //dtpInvNo.Value = objVDCOutgoing.InvDate;
                        int GrnNo =Convert.ToInt32 (txtDcId.Text);
                        txtGrnNo.Text = (GrnNo).ToString();
                        //CmbWorkOderNo.SelectedValue = objVDCOutgoing.WorkOrderNo.Trim();
                        CmbWorkOderNo.Text = objVDCOutgoing.WorkOrderNo.Trim();
                        cmbAddToStore.SelectedValue = objVDCOutgoing.AddToStore;
                        Variabl.gStoreId = objVDCOutgoing.AddToStore;
                        Variabl.gAddStore =Convert.ToInt32(objVDCOutgoing.AddToStore.Trim());

                        txtEwayNo.Text = objVDCOutgoing.EwayBilNo.ToString();
                        DtpEWay.Value = Convert.ToDateTime( objVDCOutgoing.EwayBillDate);

                      

                        //CmbExWork.SelectedValue = objVDCOutgoing.ExWorks;
                        txtPaymentTerms.Text = objVDCOutgoing.PaymentTerms.ToString();
                        //objVDcInvoice.Cust = cmbCust.Text.Trim();
                        dtpPODate.Value = Convert.ToDateTime(objVDCOutgoing.PODate);
                        //txteSugam.Text = objVDCOutgoing.eSugam;
                        //dtpeSugam.Value = Convert.ToDateTime(objVDCOutgoing.eSugamDate);
                        Variabl.gCustId = Convert.ToInt32(cmbCust.SelectedValue);
                        Variabl.gDcInvoiceID = Convert.ToInt32(txtDcId.Text.Trim());
                        Variabl.gDcNo = txtDCNo.Text.Trim();
                        Variabl.gRefDcNo = cmbRefDCno.Text.Trim();
                        Variabl.gPONo = cmbPONo.Text.Trim();
                        Variabl.gInvId = txtInvId.Text.Trim();
                        Variabl.gGrnNo = txtGrnNo.Text.Trim();
                        Variabl.gWorkOrderNo = CmbWorkOderNo.Text.ToString();
                        CmbTransport.Text = objVDCOutgoing.Transport;
                        cmbVehicleno.Text = objVDCOutgoing.Vehicleno;
                        CmbTransfrom.Text = objVDCOutgoing.Transfrom;
                        txtRem.Text = objVDCOutgoing.Rem;
                        CmbTransTo.Text = objVDCOutgoing.TransTo;
                        //if (objVDCOutgoing.DCSigned == true)
                        //    chkDCSigned.Checked = true;
                        txtdiscPerc.Text = objVDCOutgoing.DiscPerc.ToString();
                        txtSGST.Text = objVDCOutgoing.SGST.ToString();
                        txtCGST.Text = objVDCOutgoing.CGST.ToString();
                        txtIGST.Text = objVDCOutgoing.IGST.ToString();
                        txtdiscAmt.Text = objVDCOutgoing.DiscAmt.ToString();
                        txtPFPerc.Text = objVDCOutgoing.PFPerc.ToString();
                        txtPFAmt.Text = objVDCOutgoing.PFAmt.ToString();
                        txtOtherChrgs.Text = objVDCOutgoing.AnyOtherChrg.ToString();
                        txtTotVal.Text = objVDCOutgoing.TotVal.ToString();

                        //if (General.Chk_Rec_Exist("select custid from LabPo where custid=" + objVDCOutgoing.CustomerId + " and poNo='" + objVDCOutgoing.PONo.Replace("'", "''") + "'") == true)
                        //{
                        objDCOutgoing.GetDCDetails(Convert.ToInt32(cmbCust.SelectedValue), cmbPONo, cmbRefDCno, new_flag);
                        //}

                        objDCOutgoing.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                        Laod_GridDetails();
                        //objDCOutgoing.Laod_GridDetails(ItemCode, ItemName, UOM, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));

                        DCOutGridDetails = objDCOutgoing.GetGridDCOut(txtDcId.Text.Trim());
                        dGridDetails.DataSource = DCOutGridDetails;

                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                            DataTable table = new DataTable();
                            table = objDCOutgoing.LoadDrwCodeDescriptionDetls(tItemId);

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                                dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("select ProdName from productL where prodid= " + Convert.ToInt32(DCOutGridDetails.Rows[i]["productid"])); //table.Rows[0]["ItemName"].ToString();
                                dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
                                dGridDetails.Rows[i].Cells["Qty"].Value = Convert.ToInt32(DCOutGridDetails.Rows[i]["Qty"]);
                                if (redStock == true)
                                    dGridDetails.Rows[i].Cells["StkQty"].Value = General.Retrieve_Id("select sum(balqty) from StoreAddSub where ItemId=" + tItemId);
                                if (objVDCOutgoing.PONo != "")
                                    dGridDetails.Rows[i].Cells["POBalQty"].Value = General.Retrieve_Id("select QtyToSend from LabPOSub where ItemId=" + tItemId + " and POId = (select POId from LabPO where CustId=" + cmbCust.SelectedValue + " and pono='" + cmbPONo.Text.Replace("'", "''") + "' and POTally=false)");
                            }
                        }
                        SetFormState(Convert.ToInt32(Enum_SetFormState.eBrows), Convert.ToInt32(User_Value));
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



        private void btnReset_Click(object sender, EventArgs e)
        {
            funClear();
        }

        private void funClear()
        {
            SetFormState(Convert.ToInt32(Enum_SetFormState.eReset), Convert.ToInt32(User_Value));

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
                clsDCOutgoing objDCOutgoing = new clsDCOutgoing();
                //if (objDCOutgoing.chk_for_modi_or_Del(Convert.ToInt32(txtDcId.Text), txtDCNo.Text, "Deletion") == true)
                //{
                  
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        objDCOutgoing.update_dele_with_LabPO_LabDCs(txtDcId.Text);
                        objDCOutgoing.Delete_Details_DcInvId_from_DB(txtDcId.Text.Trim()); //'delete the child records in dcInvSub                        
                        if (objDCOutgoing.DeleteDcInvoice(Convert.ToInt32(txtDcId.Text)) == true)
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
           // }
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
                btnDeleteRow.Enabled = false;
                btnEditRow.Enabled = false;
                cmbPONo.Enabled = true;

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
           // General.Load_Combo(cmbCust, ("select * from Customer where custId in(select max(CustId) as custId from DcIncoming,DcIncomingSub where balQty>0 and DcIncomingSub.DcId=DcIncoming.Dcid group by CustId)"));

            SetFormState(Convert.ToInt32(Enum_SetFormState.eAdd), Convert.ToInt32(User_Value));

            txtDCNo.Text = General.Get_New_DCNo("DcOutgoingInv").ToString();
            txtDcId.Text = General.Get_New_Id("DcOutgoingInv", "DcId");
            string NewID  = General.Get_New_Id("DcOutgoingInv", "DcId");
            txtInvId.Text = ("FTP18/19INVID/" + "" + NewID).ToString();
            cmbCust.Focus();
        }


        public void LoadDefaults()
        {

            General.Load_Combo(cmbCust, ("select * from Customer where CustId in (select CustId as custId from DcIncoming,DcIncomingSub where DcIncomingSub.DcId=DcIncoming.Dcid group by CustId)"));

            General.Load_Combo1(CmbTransport, "Select distinct(Transport) from dcincoming where  Transport<>'' ");
            General.Load_Combo1(cmbVehicleno, "Select distinct(VehicleNo) from dcincoming where  VehicleNo<>'' ");
            General.Load_Combo1(CmbTransfrom, "Select distinct(TransFrom) from dcincoming where  TransFrom<>'' ");
            General.Load_Combo1(CmbTransTo, "Select distinct(TransTo) from dcincoming where  TransTo<>'' ");
            General.Load_Combo(cmbAddToStore, "select * from Stores order by StoreName");
            cmbAddToStore.SelectedValue = 4;
            Variabl.gStoreId = (cmbAddToStore.SelectedValue).ToString();
        }

        private void cmbCust_SelectionChangeCommitted(object sender, EventArgs e)
        {
            clsDCOutgoing objDCOutgoing = new clsDCOutgoing();
            clsVDCOutgoing objVDCOutgoing = new clsVDCOutgoing();
            DataRowView row = (DataRowView)cmbCust.SelectedItem;
            string CustName = row["CustName"].ToString();
            cmbCust.Text = CustName;
            if (cmbCust.Text != "" && cmbCust.Text != "System.Data.DataRowView")
            {
                int CustId = General.Retrieve_Id("Select CustId from customer where CustName='" + cmbCust.Text.Replace("'", "''") + "'");
                General.Load_Combo(cmbPONo, "select POId,PONo from LabPO where poid in(select poid from labposub where itmcancl=false and QtyToSend<>0)and CustId=" + CustId + " and POTally=false and cancl=false");
                Load_WO_NOs();
                cmbPONo.Enabled = true;
                //objDCOutgoing.GetCustomerDetails(cmbCust, cmbPONo, cmbRefDCno, ItemCode, new_flag);
                //objDCOutgoing.GetCustomerDetails(cmbCust, cmbPONo, cmbRefDCno, new_flag);
                objDCOutgoing.GetDCDetails(Convert.ToInt32(cmbCust.SelectedValue), cmbPONo, cmbRefDCno, new_flag);
                cmbPONo.SelectedIndex = -1;
                //objDCOutgoing.GetDCDetails(Convert.ToInt32(cmbCust.SelectedValue), cmbPONo, cmbRefDCno, new_flag);
                //txtPaymentTerms.Text = General.Retrieve_Name("Select PayTerms from Customer WHere CustName  = '" + cmbCust.Text + "'");  //to display payterm correspond to a customer
      
           
            }
        }
        //}
        public void Load_WO_NOs()
        {

            int custo;
            string WoNoWithoutComma;
            string SlNoOfWONO = ""; ;
            string SlNoOfWONO2 = "";
            custo = General.Retrieve_Id("Select CustId from customer where CustName='" + cmbCust.Text + "'");
            Variabl.gCustId = custo;
            //DataTable table = General.Get_DBRec_Details("select * from DcIncomingSub where DcId In (select DcId from DcIncoming where CustId=" + Variabl.gCustId + " and DcTally = false )");
            DataTable tab = General.Get_DBRec_Details("select Distinct(SlNoOfWONo) from DcIncomingSub where DcId In (select DcId from DcIncoming where CustId=" + Variabl.gCustId + " and DcTally = false )");
            string SinowoNo = Convert.ToString(tab.Rows[0]["SlNoOfWONo"]);
            //Variabl.gWoNo= SinowoNo;
         
            General.Load_Combo1(CmbWorkOderNo, " select Distinct(SlNoOfWONo) from  DcIncomingSub where SlNoOfWONo=" + SinowoNo + "  And BalQty>0 And ItemId>0");
            //DataTable DcIdTable = General.Get_DBRec_Details("select * from DcIncomingSub where SlNoOfWONo=" + SinowoNo + " ");
            //txtGrnNo.Text = Convert.ToString(tab.Rows[0]["DcId"]);


            //Note :you Can use this code if YOU WANT TO Split WONO/ here AM direclty using SlNoOf WorkOrderNo
            //WoNoWithoutComma = General.Str_Split_Using_Separator(WONO, ',', 1).ToString();
            //CmbWorkOderNo.SelectedValue = WoNoWithoutComma;
            //if ((tab.Rows[0]["SlNoOfWONo"] == ""))
            //{
            //    string SlNoOfWONo = (tab.Rows[0]["SlNoOfWONo"]).ToString();
            //    WoNoWithoutComma = "0";


            //}
            //else
            //{
            //    string SlNoOfWONo = (tab.Rows[0]["SlNoOfWONo"]).ToString();
            //    WoNoWithoutComma = General.Str_Split_Using_Separator(SlNoOfWONo, ',', 1);
            //    SlNoOfWONO = General.Str_Split_Using_Separator(WoNoWithoutComma, '-', 1);
            //}

            //if (InStr((tab.Rows[0]["SlNoOfWONo"]).ToString(), SlNoOfWONO) > 0)
            //{
            //    SlNoOfWONO = General.Str_Split_Using_Separator(SlNoOfWONO, '(', 1);

            //}


            //if (InStr((tab.Rows[0]["SlNoOfWONo"]).ToString(), SlNoOfWONO) <= 1)
            //{

            //    SlNoOfWONO2 = SlNoOfWONO2 + "," + SlNoOfWONO;
            //    CmbWorkOderNo.SelectedValue = (SlNoOfWONO);
            //}
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            clsDCOutgoing objDCOutgoing = new clsDCOutgoing();
            clsVDCOutgoing objVDCOutgoing = new clsVDCOutgoing();

            if (cmbCust.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select From Customer...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCust.Focus();
            }
            if (cmbPONo.Items.Count > 0 && cmbPONo.SelectedIndex == -1)
            {
                MessageBox.Show(Form.ActiveForm, "Please select  a PONo from the List...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbPONo.Focus();
            }
            else
            {
                if (CheckblankRow() == false)
                {
                    DataRow dRow;
                    dRow = DCOutGridDetails.NewRow();
                    dRow["DcId"] = txtDcId.Text.Trim();
                    //dRow["ItemCode"] = "";
                    //dRow["ItemName"] = "";
                    //dRow["UOM"] = "";
                    dRow["ItemID"] = 0;
                    dRow["Qty"] = 0;
                    dRow["Rate"] = 0;
                    dRow["SGST"] = 0;
                    dRow["CGST"] = 0;
                    dRow["IGST"] = 0;
                    //dRow["UOM"] = "";
                    dRow["DCNos"] = "";
                    dRow["DCsDate"] = "";
                    dRow["JobOrder"] = "";
                    dRow["DcRowRem"] = "";
                    DCOutGridDetails.Rows.Add(dRow);
                    dGridDetails.DataSource = DCOutGridDetails;
                    dGridAddSlno();
                }
                objDCOutgoing.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                Laod_GridDetails();
            }
        }

        private void Laod_GridDetails()
        {
            long custo = 0;
            if (cmbCust.SelectedIndex == -1)
            {
                custo = General.Retrieve_Id("Select CustId from customer where CustName='" + cmbCust.Text.Replace("'", "''") + "'");
                if (custo == 0)
                {
                    return;
                }
            }
            else
            {
                custo = Convert.ToInt32(cmbCust.SelectedValue);
            }
            if (btnAdd.Enabled == true)
            {
                if (General.Chk_Rec_Exist("Select Count(*) from LabPo where potally=false and custid=" + custo) == false)
                {

                    //if (cmbRefDCno.SelectedIndex == -1)
                    //    General.Load_GridCombo(ItemCode, "select * from Item where ItemId in (select Distinct(ItemId) from DcIncomingsub where DcId in (select DcId from DcIncoming where CustId=" + custo + " and DcTally=false) and BalQty >0 )");
                    //else
                    //    General.Load_GridCombo(ItemCode, "select * from Item where ItemId in (select Distinct(ItemId) from DcIncomingsub where DcId = (select DcId from DcIncoming where CustId=" + custo + " and dcNo='" + cmbRefDCno.Text.Replace("'", "''") + "') and BalQty >0)");
                }
                else
                {

                    if (cmbPONo.SelectedIndex == -1 && !string.IsNullOrEmpty(cmbPONo.Text.Trim(' ')))
                    {
                        MessageBox.Show(Form.ActiveForm, "check 'CUSTOMER P.O. NO' i.e Purchase Order ...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        if (cmbPONo.Enabled)
                        {
                            cmbPONo.Focus();
                        }
                        return;
                    }
                    //if (cmbRefDCno.SelectedIndex == -1)
                    //{
                    //    General.Load_GridCombo(ItemCode, "select * from Item where ItemId in (select Distinct(ItemId) from labposub where poid in (select poid from labpo where CustId=" + custo + " and cancl=false and poNo='" + cmbPONo.Text.Replace("'", "''") + "')  and QtyToSend>0 and ItmCancl=false)");
                    //}
                    //else
                    //{
                    //    General.Load_GridCombo(ItemCode, "select * from Item where ItemId in (select Distinct(ItemId) from DcIncomingsub where DcId = (select DcId from DcIncoming where CustId=" + custo + " and dcNo='" + cmbRefDCno.Text.Replace("'", "''") + "' and poNo='" + cmbPONo.Text.Replace("'", "''") + "') and BalQty >0)");
                    //}
                }
            }
            else
            {
                if (General.Chk_Rec_Exist("Select count(*) from LabPo where  custid=" + custo) == false)
                {
                    //PO = false;
                    //if (cmbRefDCno.SelectedIndex == -1)
                    //{
                    //    General.Load_GridCombo(ItemCode, "select Distinct(ItemId),ItemCode from DcIncomingsub where DcId in (select DcId from DcIncoming where CustId=" + custo + ") and BalQty >0");
                    //}
                    //else
                    //{
                    //    General.Load_GridCombo(ItemCode, "select Distinct(ItemId),ItemCode from DcIncomingsub where DcId = (select DcId from DcIncoming where CustId=" + custo + " and dcNo='" + cmbRefDCno.Text.Replace("'", "''") + "') and BalQty >0");
                    //}
                }
                else
                {
                    //PO = true;
                    //if (cmbRefDCno.SelectedIndex == -1)
                    //{
                    //    General.Load_GridCombo(ItemCode, "select Distinct(ItemId),ItemCode from labposub where poid in (select poid from labpo where CustId=" + custo + " and cancl=false and poNo='" + cmbPONo.Text.Replace("'", "''") + "')  and QtyToSend>0 and ItmCancl=false");
                    //}
                    //else
                    //{
                    //    General.Load_GridCombo(ItemCode, "select Distinct(ItemId),ItemCode from DcIncomingsub where DcId = (select DcId from DcIncoming where CustId=" + custo + " and dcNo='" + cmbRefDCno.Text.Replace("'", "''") + "' and poNo='" + cmbPONo.Text.Replace("'", "''") + "') and BalQty >0");
                    //}
                }
            }
            //General.Load_GridCombo1(ItemName, "select ItemName from Item where Hide=false Order by ItemCode");
            //General.Load_GridCombo1(UOM, "select MeasureUnit from Item  where Hide=false order by ItemCode");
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
                calc_row_amt();
                //FunCalculate();
            }
        }

        private void dGridDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dGridDetails.IsCurrentCellDirty)
            {
                dGridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void cmbPONo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            clsDCOutgoing objDCOutgoing = new clsDCOutgoing();
            DataRowView row = (DataRowView)cmbPONo.SelectedItem;
            string PONo = row["PONo"].ToString();
            cmbPONo.Text = PONo;
            Variabl.gPOId = PONo;

            Variabl.gPoID = PONo;
            //cmbPONo.Text = PONo;
            DCOutGridDetails = General.Clear_Grid("DcOutgoingSubInv", "DcId");
            dGridDetails.DataSource = DCOutGridDetails;
            cmbRefDCno.SelectedIndex = -1;
            if (cmbPONo.SelectedIndex != -1 && cmbCust.SelectedIndex != -1)
            {
                dtpPODate.Value = Convert.ToDateTime(General.Retrieve_Name("select PODate from LabPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and  CustId=" + Convert.ToInt32(cmbCust.SelectedValue)));
            }
            objDCOutgoing.GetCustomerDetails(cmbCust, cmbPONo, cmbRefDCno, new_flag);
            objDCOutgoing.GetDCDetails(Convert.ToInt32(cmbCust.SelectedValue), cmbPONo, cmbRefDCno, new_flag);
            cmbRefDCno.Enabled = true;
            cmbRefDCno.SelectedIndex = -1;
            Variabl.gDcId = "";
            CmbWorkOderNo.Enabled = false;
            IsPoAvail();
            Variabl.gCustId = Convert.ToInt32(cmbCust.SelectedValue);
            Variabl.glDcId = Variabl.gDcId;
            Variabl.glInvId = txtInvId.Text.Trim();
            //Variabl.gGridAddOrUpdate = true;


            ////Variabl.gGridAddOrUpdate = false;

            //chFLabourDeliveryChallenOutGridDetails.cmbItemCode.Enabled = true;
            //if (cmbCust.Text != "")
            //{
            //    chFLabourDeliveryChallenOutGridDetails.StartPosition = FormStartPosition.CenterParent;
            //    chFLabourDeliveryChallenOutGridDetails.ShowDialog(this);
            //}
            //else
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please Enter Customer Name", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            //    return;
            //}



            //if (chFLabourDeliveryChallenOutGridDetails.ItemId > 0)
            //{
            //    //Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);

            //}



        }
        private void IsPoAvail()
        {

            if (General.Chk_Rec_Exist("Select CustId from LabPo where POTally=false and CustId=" + cmbCust.SelectedValue) == true)
            {
                PO = true;
                Variabl.PO = true;
            }
            else
            {
                PO = false;
                Variabl.PO = false;
                    
            }
        }

        private void grpGRN_Enter(object sender, EventArgs e)
        {

        }



        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                clsDCOutgoing objDCOutgoing = new clsDCOutgoing();
                clsVDCOutgoing objVDCOutgoing = new clsVDCOutgoing();

                int tItemId = 0;
                string tItemCode;
                dGridDetails.Refresh();
                dGridDetails.RowCount = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = 0;
                if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value))
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = 0;
                //FunCalculate1();
                calc_row_amt();
                FunCalculate();
                //if (e.ColumnIndex == dGridDetails.Columns["ItemCode"].Index && e.RowIndex >= 0)
                if (e.ColumnIndex == dGridDetails.Columns["ItemId"].Index && e.RowIndex >= 0)
                {
                    //tItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value);
                    tItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
                    tItemCode = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();

                    DataTable table = new DataTable();
                    table = objDCOutgoing.LoadDescriptionDetls(tItemId, Convert.ToInt32(cmbPONo.SelectedValue));
                    objDCOutgoing.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                    objVDCOutgoing = objDCOutgoing.Laod_GridDetails_ItemName_Change(tItemId, Convert.ToInt32(cmbCust.SelectedValue), cmbPONo.Text, cmbRefDCno.Text, Convert.ToInt32(txtDcId.Text), redStock, btnEdit);
                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        if (cmbPONo.Text != "")
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POId"].Value = table.Rows[0]["POId"].ToString();
                        //tRate = Convert.ToDecimal(table.Rows[0]["Rate"].ToString());
                    }


                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = objVDCOutgoing.POBalQty;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyOnHand"].Value = objVDCOutgoing.DCBalQty;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value = objVDCOutgoing.StkQty;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor = objVDcInvoice.CellColour;

                    //added for old data retrival
                    //If tmp = 0 Then
                    //    msflex.TextMatrix(msflex.Row, 4) = ""
                    //Else
                    //    Call get_existing_data(tmp)
                    //End If
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
            dGridDetails_CurrentCellDirtyStateChanged(sender, new EventArgs());
        }

        private void dGridDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            dGridDetails_CurrentCellDirtyStateChanged(sender, new EventArgs());
            clsDCOutgoing objDCOutgoing = new clsDCOutgoing();
            clsVDCOutgoing objVDCOutgoing = new clsVDCOutgoing();
            int tItemId = 0;
            string tItemCode;
            decimal BalQtyToSend;
            decimal DCBalQtyToSend = 0;
            bool refDC;
            string tQuery = "";
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = 0;
            FunCalculate();
            calc_row_amt();
            if (e.ColumnIndex == dGridDetails.Columns["Qty"].Index && e.RowIndex >= 0)
            {
                tItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
                tItemCode = General.Retrieve_Name("select ItemCode from Item where ItemId=" + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value + " ");
                BalQtyToSend = General.Retrieve_Decimal("select sum(QtyToSend) from LabPOsub where ItemId=" + tItemId + " and POId = (select POId from LabPO where CustId=" + cmbCust.SelectedValue + " and pono='" + cmbPONo.Text.Replace("'", "''") + "' and POTally=false)");
                if (redStock == true)
                {

                    if (btnEdit.Enabled == true && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Style.BackColor == System.Drawing.Color.Red)
                    {
                        if (tItemId != 0)
                            if (General.Chk_Rec_Exist("select Count(*)  from DcOutgoingSubInv where ItemId=" + tItemId + " and DcId=( select DcId  from DcOutgoingInv  where  custId=" + cmbCust.SelectedValue + " and Dcid=" + txtDcId.Text + ")") == true)
                                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value = General.Retrieve_Id("select sum(balqty) from StoreAddSub where ItemId=" + tItemId) + General.Retrieve_Id("select Qty from DcOutgoingSubInv where ItemId=" + tItemId + " and dcid=( select dcid  from DcOutgoingInv  where CustId=" + cmbCust.SelectedValue + " and dcid=" + Convert.ToInt32(txtDcId.Text) + ")");

                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Style.ForeColor = System.Drawing.Color.Red;
                    }

                    if (Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) > Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value))
                    {
                        MessageBox.Show(Form.ActiveForm, "Qty should not be greater than " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value, "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value;
                        
                    }
                }
                objDCOutgoing.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));

                if (btnEdit.Enabled == true)
                {
                    if (tItemId != 0)
                    {
                        if (General.Chk_Rec_Exist("select Count(*) from dcincoming where custid=" + cmbCust.SelectedValue + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "'") == true)
                            refDC = true;
                        else
                            refDC = false;
                        if (objDCOutgoing.tIsPoAvail == false)
                        {
                            if (refDC == false)
                                DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcIncomingsub where ItemId=" + tItemId + " and DcId in (select DcId from DcIncoming where CustId=" + cmbCust.SelectedValue + " and DcTally=false )");
                            else
                                DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcIncomingsub where ItemId=" + tItemId + " and DcId = (select DcId from DcIncoming where CustId=" + cmbCust.SelectedValue + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "')");
                        }
                        else
                        {
                            if (refDC == false)
                                DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcIncomingsub where ItemId=" + tItemId + " and DcId in (select DcId from DcIncoming where CustId=" + cmbCust.SelectedValue + " and DcTally=false and PONo='" + cmbPONo.Text.Replace("'", "''") + "')");
                            else
                                DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcIncomingsub where ItemId=" + tItemId + " and DcId = (select DcId from DcIncoming where CustId=" + cmbCust.SelectedValue + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "' and PONo='" + cmbPONo.Text.Replace("'", "''") + "')");
                        }
                        if (btnEdit.Enabled == true)
                        {
                            if (General.Chk_Rec_Exist("select Count(*) from dcincoming where custId=" + cmbCust.SelectedValue + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "'") == true)
                                tQuery = "select Qty  from DcOutgoingSubInv where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcOutgoingInv  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and custId=" + cmbCust.SelectedValue + " and Dcid=" + txtDcId.Text + " and RefDcNO='" + cmbRefDCno.Text.Replace("'", "''") + "')";
                            else
                                tQuery = "select Qty  from DcOutgoingSubInv where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcOutgoingInv  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and custId=" + cmbCust.SelectedValue + " and Dcid=" + txtDcId.Text + ")";
                        }
                        if (General.Chk_Rec_Exist(tQuery) == true)
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyOnHand"].Value = DCBalQtyToSend + General.Retrieve_Decimal(tQuery);
                        else
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyOnHand"].Value = DCBalQtyToSend;
                    }
                    else
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyOnHand"].Value = DCBalQtyToSend;

                }
                else
                {
                    objVDCOutgoing.DCBalQty = 0;
                }

                if (objDCOutgoing.tIsPoAvail == true)
                {

                    //if (btnEdit.Enabled == true && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor == System.Drawing.Color.Red)
                    if (btnEdit.Enabled == true)
                    {
                        if (tItemId != 0)
                        {
                            if (General.Chk_Rec_Exist("select Count(*) from dcincoming where custId=" + cmbCust.SelectedValue + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "'") == true)
                                tQuery = "select Qty  from DcOutgoingSubInv where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcOutgoingInv  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and custId=" + cmbCust.SelectedValue + " and Dcid=" + txtDcId.Text + " and RefDcNO='" + cmbRefDCno.Text.Replace("'", "''") + "')";
                            else
                                tQuery = "select Qty  from DcOutgoingSubInv where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcOutgoingInv  where  PONO='" + cmbPONo.Text.Replace("'", "''") + "'  and custId=" + cmbCust.SelectedValue + " and Dcid=" + txtDcId.Text + ")";
                        }
                        if (General.Chk_Rec_Exist(tQuery) == true)
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = BalQtyToSend + General.Retrieve_Decimal(tQuery);

                        else
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = BalQtyToSend;
                    }
                }
                if (Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) > Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyOnHand"].Value))
                {
                    MessageBox.Show(Form.ActiveForm, "Qty should not be greater than " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyOnHand"].Value, "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyOnHand"].Value;
                }

            }
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"])
            {
                ClassValidation.validFloat_Gridview_Validating(e);
            }

            dGridDetails.RefreshEdit();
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

        private void CheckKey(object sender, KeyPressEventArgs e)
        {
            if (dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["JobOrder"] && dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["DcRowRem"] && dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["ItemName"])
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
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"])
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    e.Control.KeyPress += new KeyPressEventHandler(CheckKey);
                }
            }
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"])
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

        private void dGridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            clsDCOutgoing objDcOutgoing = new clsDCOutgoing();
            if (e.Exception.Message == "DataGridViewComboBoxCell value is not valid.")
            {
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                    DataTable table = new DataTable();
                    table = objDcOutgoing.LoadDrwCodeDescriptionDetls(tItemId);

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

        public bool isvalid()
        {
            if (cmbCust.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Select a customer Name.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbCust.Enabled == true)
                    cmbCust.Focus();
                return false;
            }
            //else if (cmbPONo.Text == "" || CmbWorkOderNo.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "select Either PONumber Or WorkOrderNumber  .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    if (cmbPONo.Enabled == true && CmbWorkOderNo.Enabled == true)
            //    cmbPONo.Focus();
            //    CmbWorkOderNo.Focus();
            //    if (cmbPONo.Text != "" || CmbWorkOderNo.Text != "")
            //    {

            //        return true;
            //    }
            //    else
            //        return false;
                
                
               
            //}

            //else if (txtDCNo.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "Enter the Invoice Number .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    if (txtDCNo.Enabled == true)
            //        txtDCNo.Focus();
            //    return false;
            //}
            //else if (txtGrnNo.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "Enter the GRN Number .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    if (txtGrnNo.Enabled == true)
            //        txtGrnNo.Focus();
            //    return false;
            //}
            else if (txtInvId.Text =="")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the Invoice Number .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtInvId.Enabled == true)
                    txtInvId.Focus();
                return false;
            }
           

            //else if (CmbWorkOderNo.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, " Select  The WorkOrderNo Number .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    if (CmbWorkOderNo.Enabled == true)
            //        CmbWorkOderNo.Focus();
            //    return false;
            //}

            else if (Convert.ToString(cmbAddToStore.SelectedIndex)== "")
            {
                MessageBox.Show(Form.ActiveForm, "Select a IssuedStore Name.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbAddToStore.Enabled == true)
                    Variabl.gStoreId = (cmbAddToStore.SelectedValue).ToString();
                cmbAddToStore.Focus();
                return false;
            }
            //else if (cmbPONo.Items.Count > 0 && cmbPONo.SelectedIndex == -1 && btnAdd.Enabled == true)
            //{
            //    MessageBox.Show(Form.ActiveForm, "You have to select a PO Number from the list.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    cmbPONo.Focus();

            //    return false;
            //}
            else if (getValidForFlex() == false)
            {
                return false;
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
                        int ItemId = Convert.ToInt32(General.Get_New_Id("Item", "ItemId"));
                        string tQuery = "INSERT INTO Item (ItemId,ItemCode,ItemName,CategoryCode,MeasureUnit,AltMeasureUnit) VALUES " +
                            "(" + ItemId + ",'" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "','" + dRow.Cells["ItemName"].FormattedValue.ToString().Replace("'", "''") + "','2','" + dRow.Cells["UOM"].FormattedValue + "','" + dRow.Cells["UOM"].FormattedValue + "')";
                        General.Execute_Query(tQuery);
                    }
                }
            }

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {

                //if (tGVRow.Cells["ItemName"].Value.ToString() == null || tGVRow.Cells["ItemName"].Value.ToString() == "" || tGVRow.Cells["ItemName"].Value.ToString() == "0")
                //{
                //    MessageBox.Show(Form.ActiveForm, "Enter the ItemName .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                //    return false;
                //}
                //else if (tGVRow.Cells["ItemCode"].Value.ToString() == null || tGVRow.Cells["ItemCode"].Value.ToString() == "" || tGVRow.Cells["ItemCode"].Value.ToString() == "0")
                //{
                //    MessageBox.Show(Form.ActiveForm, "Enter the ItemCode .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                //    return false;
                //}
                //else if (tGVRow.Cells["UOM"].Value.ToString() == null || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["UOM"].Value.ToString() == "0")
                //{
                //    MessageBox.Show(Form.ActiveForm, "Enter the MeasureUnit .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                //    return false;
                //}
            }
            return true;
        }

        public bool check_For_Duplication()
        {

            if (HomePage.BookTypeDC == 1 || HomePage.BookTypeDC == 2 || HomePage.BookTypeDC == 3)
            {
                if (General.Chk_Rec_Exist("select count(*) from DcOutgoingInv where DcNo='" + txtDCNo.Text.Replace("'", "''") + "' and dcdate between 4/1/" + General.get_FinYear(dtpDCDate.Value) + " and 3/31/" + (General.get_FinYear(dtpDCDate.Value) + 1) + "  and DcId <>" + txtDcId.Text) == true)
                {
                    MessageBox.Show(Form.ActiveForm, " A Record with same DC NO. already exists ...", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    return false;
                }
            }
            if (HomePage.BookTypeDC == 2 || HomePage.BookTypeDC == 3)
            {
                if (General.Chk_Rec_Exist("select count(*) from DcInv where dcno='" + txtDCNo.Text.Replace("'", "''") + "' and dcdate between 4/1/" + General.get_FinYear(dtpDCDate.Value) + " and 3/31/" + (General.get_FinYear(dtpDCDate.Value) + 1) + " ") == true) //check with dcno only
                {
                    MessageBox.Show(Form.ActiveForm, " A Record with Same DC NO. already made for SALES - Labour Work .", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    return false;
                }
            }
            if (HomePage.BookTypeDC == 3)
            {
                if (General.Chk_Rec_Exist("select count(*) from DCSubConOutgoing where DcNo='" + txtDCNo.Text.Replace("'", "''") + "' and dcdate between #4/1/" + General.get_FinYear(dtpDCDate.Value) + "# and #3/31/" + (General.get_FinYear(dtpDCDate.Value) + 1) + " 23:59#") == true) //check with dcno only
                {
                    MessageBox.Show(Form.ActiveForm, " A Record with Same DC NO. already made for SUB CONTRACT .", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    return false;
                }
            }
            return true;
        }


        private void funSave()
        {
            clsDCOutgoing objDCOutgoing = new clsDCOutgoing();
            clsVDCOutgoing objVDCOutgoing = new clsVDCOutgoing();
            try
            {
                bool ckh_Modi = true;
                if (btnEdit.Enabled == true)
                {
                   
                   Variabl.gUpdate = true;
                   ckh_Modi = objDCOutgoing.chk_for_modi_or_Del(Convert.ToInt32(txtDcId.Text.Trim()), txtDCNo.Text.Trim(), "Modification");
                }

                if (ckh_Modi == true)
                {
                    if (isvalid() == true)
                    {
                        if (check_For_Duplication() == false)
                        {
                            MessageBox.Show(Form.ActiveForm, "Invoice Number already exists...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            txtDCNo.Focus();
                            return;
                        }
                        objVDCOutgoing.DcId = Convert.ToInt32(txtDcId.Text.Trim());
                        objVDCOutgoing.CustomerId = Convert.ToInt32(cmbCust.SelectedValue);
                        if (txtDCNo.Text == "" )
                        {

                            txtDCNo.Text = "0";
                        }
                        else
                        {
                            objVDCOutgoing.DCNo = txtDCNo.Text.Trim();
                        }
                        objVDCOutgoing.DCNo = txtDCNo.Text.Trim();
                        objVDCOutgoing.DCDate = dtpDCDate.Value;
                        objVDCOutgoing.RefDcNo = cmbRefDCno.Text.Trim();
                        objVDCOutgoing.RefDcDate = dtpRefDcDate.Value;
                        objVDCOutgoing.PONo = cmbPONo.Text.Trim();
                        objVDCOutgoing.PODate = dtpPODate.Value;
                        objVDCOutgoing.InvId = txtInvId.Text.ToString();
                        objVDCOutgoing.InvDate = dtpInvNo.Value;
                        objVDCOutgoing.GrnNo = txtGrnNo.Text.Trim();
                        if( CmbWorkOderNo.SelectedValue==null)
                        {
                            //CmbWorkOderNo.SelectedValue = "0";
                            objVDCOutgoing.WorkOrderNo = "0";

                        }
                        else
                        {
                            objVDCOutgoing.WorkOrderNo = CmbWorkOderNo.SelectedText.ToString();
                         objVDCOutgoing.WorkOrderNo = CmbWorkOderNo.SelectedValue.ToString();
                         objVDCOutgoing.WorkOrderNo = CmbWorkOderNo.Text.ToString();

                        }
                        if (txtEwayNo.Text=="")
                        {
                            objVDCOutgoing.EwayBilNo = "0";

                        } 
                        else

                        objVDCOutgoing.EwayBilNo = (txtEwayNo.Text).ToString();
                        objVDCOutgoing.EwayBillDate = DtpEWay.Value;
                       
                        //objVDCOutgoing.WorkOrderNo = CmbWorkOderNo.Text.ToString();
                        objVDCOutgoing.AddToStore = (cmbAddToStore.SelectedValue).ToString();
                        Variabl.gStoreId = objVDCOutgoing.AddToStore;
                        //objVDCOutgoing.ExWorks = (CmbExWork.SelectedValue).ToString();
                        objVDCOutgoing.PaymentTerms = txtPaymentTerms.Text.Trim();
                        objVDCOutgoing.InvDate = dtpInvNo.Value;
                        objVDCOutgoing.Transport = CmbTransport.Text.Trim();
                        objVDCOutgoing.Vehicleno = cmbVehicleno.Text.Trim();
                        objVDCOutgoing.Transfrom = CmbTransfrom.Text.Trim();
                        objVDCOutgoing.TransTo = CmbTransTo.Text.Trim();
                        Variabl.gCustId = Convert.ToInt32(cmbCust.SelectedValue);
                        Variabl.gDcInvoiceID = Convert.ToInt32(txtDcId.Text.Trim());
                        Variabl.gDcNo = txtDCNo.Text.Trim();
                        Variabl.gRefDcNo = cmbRefDCno.Text.Trim();
                        Variabl.gPONo = cmbPONo.Text.Trim();
                        Variabl.gInvId = txtInvId.Text.Trim();
                        Variabl.gGrnNo = txtGrnNo.Text.Trim();
                        Variabl.gdtpDcdate = dtpDCDate.Value;

                        Variabl.gWorkOrderNo = CmbWorkOderNo.Text.ToString();
                        objVDCOutgoing.Rem = txtRem.Text.Trim();
                        if (Convert.ToInt32(txtdiscAmt.Text) <= 0)
                            txtdiscAmt.Text = objVDCOutgoing.DiscAmt.ToString();
                        if (Convert.ToInt32(txtdiscPerc.Text) <= 0)
                            txtdiscPerc.Text = objVDCOutgoing.DiscPerc.ToString();

                        if (Convert.ToInt32(txtPFAmt.Text) <= 0)
                            txtPFAmt.Text = objVDCOutgoing.PFAmt.ToString();
                        if (Convert.ToInt32(txtPFPerc.Text) <= 0)
                            txtPFPerc.Text = objVDCOutgoing.PFPerc.ToString();
                        txtOtherChrgs.Text = objVDCOutgoing.AnyOtherChrg.ToString();

                        if (txtSGST.Text.Trim() != "")
                            objVDCOutgoing.SGST = Convert.ToDecimal(txtSGST.Text.Trim());
                        else
                            objVDCOutgoing.SGST = 0;

                        if (txtCGST.Text.Trim() != "")
                            objVDCOutgoing.CGST = Convert.ToDecimal(txtCGST.Text.Trim());
                        else
                            objVDCOutgoing.CGST = 0;

                        if (txtIGST.Text.Trim() != "")
                            objVDCOutgoing.IGST = Convert.ToDecimal(txtIGST.Text.Trim());
                        else
                            objVDCOutgoing.IGST = 0;

                        objVDCOutgoing.TotVal = Convert.ToDecimal(txtTotVal.Text.Trim());



                        //if (chkDCSigned.Checked == true)
                        //    objVDCOutgoing.DCSigned = false;
                        //else
                        //    objVDCOutgoing.DCSigned = false;

                        objVDCOutgoing.CompanyId = Variabl.gCompanyId;

                        DialogResult res;
                        if (btnAdd.Text == "&Save")
                            res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                        else
                            res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                        if (res == DialogResult.Yes)
                        {
                        
                            objVDCOutgoing.DcId = Convert.ToInt32(txtDcId.Text.Trim());
                            txtDcId.Text = objVDCOutgoing.DcId.ToString();
                            objDCOutgoing.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                            if (new_flag == false)
                             objDCOutgoing.Update_Dele_with_LabPO_LabDCs(txtDcId.Text.Trim());
                            NoOfItems = DCOutGridDetails.Rows.Count;
                            if (objDCOutgoing.SaveDCOutgoing(objVDCOutgoing, NoOfItems, btnAdd) == true)
                            {
                                if (new_flag == false)
                                    objDCOutgoing.Delete_Details_DcInvId_from_DB(txtDcId.Text.Trim());

                                getGvDetailsIntoTable();
                                objDCOutgoing.SaveGridDCOutgoing(DCOutGridDetails, txtDcId.Text.Trim());
                                Update_DcRowRem();

                                objDCOutgoing.chk_for_each_dcId_for_completion_of_work();

                                if (objDCOutgoing.tIsPoAvail == true)
                                    objDCOutgoing.chk_for_each_POId_for_completion_of_work((Convert.ToInt32(cmbPONo.SelectedValue)).ToString(), ((Convert.ToInt32(cmbCust.SelectedValue).ToString())));

                                if (redStock == true)
                                    objDCOutgoing.update_stk_in_StoreAddSub_StoreIss((Convert.ToInt32(txtDcId.Text.Trim()).ToString()), (Convert.ToInt32(cmbCust.SelectedValue).ToString()), new_flag, dtpDCDate.Value, DCOutGridDetails);// 'for updating the current qty in StoreAddSub table and create a Issue record in StoreIss table
                                new_flag = false;

                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                SetFormState(Convert.ToInt32(Enum_SetFormState.eSave), Convert.ToInt32(User_Value));
                                ClearFields();
                            }
                            else
                            {
                                MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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

        public void Update_DcRowRem()
        {
            try
            {


                string[] dcno = null;
                string dcnos = null;
                string[] dcnoqty = null;
                string RowRem = null;
                bool blnNV = false;
                int i = 0;
                int x = dGridDetails.Rows.Count;
                string InvNoU = "Nil";
                for (i = 1; i < dGridDetails.Rows.Count; i++)
                {
                    if (dGridDetails.Rows[i].Cells["DcRowRem"].Value.ToString().ToUpper().Trim(' ') != "NV")
                    {
                        break;
                    }
                }

                string InvNo = General.Retrieve_Name("select InvNo from DcOutgoingInv where dcId=" + Convert.ToInt32(txtDcId.Text));
                if (i == dGridDetails.Rows.Count)
                {
                    // General.Insert_Update_Delete("update DcOutgoingInv set InvNo = " + InvNoU + " where dcId=" + Convert.ToInt32(txtDcId.Text));
                }
                else if (btnEdit.Enabled == false || InvNo == "Nil")
                {

                    General.Insert_Update_Delete("update DcOutgoingInv set InvNo = Null where dcId=" + Convert.ToInt32(txtDcId.Text));
                }
                int a = 1;
                for (i = 0; i < x; i++)
                {
                    DataTable Table1 = General.Get_DBRec_Details("select DcRowRem,DCNos from DcOutgoingSubInv where DcId=" + Convert.ToInt32(txtDcId.Text) + " and ItemId= " + dGridDetails.Rows[i].Cells["ItemId"].Value + "");
                    if (string.IsNullOrEmpty(Convert.ToString(dGridDetails.Rows[i].Cells["DcRowRem"].Value)))
                    {
                        DCOutGridDetails.Rows[i]["DcRowRem"] = dGridDetails.Rows[i].Cells["DcRowRem"].Value;
                        if (btnEdit.Enabled == false)
                        {
                            dcnos = DCOutGridDetails.Rows[i]["DcNos"].ToString();
                            if (dcnos.Substring(0, dcnos.Length - 1).IndexOf(",") + 1 == 0)
                            {
                                dcno = dcnos.Split('(');
                                DCOutGridDetails.Rows[i]["DcRowRem"] = General.Retrieve_Name("select DcRowRem from DcIncomingsub where ItemId= " + dGridDetails.Rows[i].Cells["ItemId"].Value + " and DcId = (select DcId from DcIncoming where CustId=(select CustId from Customer where CustName='" + cmbCust.Text.Replace("'", "''") + "') and dcno='" + dcno[0] + "')");
                            }
                            else
                            {
                                dcnoqty = dcnos.Split(',');
                                blnNV = true;
                                for (var j = 0; j <= dcnoqty.GetUpperBound(0) - 1; j++)
                                {
                                    dcno = dcnoqty[j].Split('(');
                                    RowRem = Convert.ToString(General.Retrieve_Name("select DcRowRem from DcIncomingsub where  ItemId= " + dGridDetails.Rows[i].Cells["ItemId"].Value + " and DcId = (select DcId from DcIncoming where CustId=(select CustId from Customer where CustName='" + cmbCust.Text.Replace("'", "''") + "') and dcno='" + dcno[0] + "')")).Trim(' ');
                                    if (RowRem != "NV")
                                    {
                                        blnNV = false;
                                        break;
                                    }
                                }
                                if (blnNV == true)
                                {
                                    DCOutGridDetails.Rows[i]["DcRowRem"] = "NV";
                                }
                            }
                        }
                    }
                    else if (dGridDetails.Rows[i].Cells["DcRowRem"].Value.ToString().ToUpper().Trim(' ') == "NV")
                    {
                        DCOutGridDetails.Rows[i]["DcRowRem"] = "NV";
                    }
                    else
                    {
                        DCOutGridDetails.Rows[i]["DcRowRem"] = dGridDetails.Rows[i].Cells["DcRowRem"].Value;
                    }

                    General.Insert_Update_Delete("update DcOutgoingSubInv set DcRowRem ='" + DCOutGridDetails.Rows[i]["DcRowRem"] + "' where DcId=" + Convert.ToInt32(txtDcId.Text) + " and ItemId= " + dGridDetails.Rows[i].Cells["ItemId"].Value + "");
                }

                for (i = 1; i < x; i++)
                {

                    if (dGridDetails.Rows[i].Cells["DcRowRem"].Value.ToString().ToUpper().Trim(' ') == "NV")
                    {
                        break;
                    }
                }
                if (i == x)
                {
                    string Invno = " ";
                    //General.Insert_Update_Delete("update DcOutgoingInv set InvNo = " + Invno + " where dcId=" + Convert.ToInt32(txtDcId.Text));
                }
                else if (btnEdit.Enabled == false || General.Retrieve_Name("select InvNo from DcOutgoingInv where dcId=" + Convert.ToInt32(txtDcId.Text)) == "Nil")
                {
                    General.Insert_Update_Delete("update DcOutgoingInv set InvNo = Null where dcId=" + Convert.ToInt32(txtDcId.Text));
                }

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public void getGvDetailsIntoTable()
        {
            clsDCOutgoing objDCOutgoing = new clsDCOutgoing();
            try
            {
                string tmpdc;
                string tmpdcdate;
                string tmpJO;
                string IdsStr = "";
                //dGridDetails.Refresh();
                //dGridDetails.RowCount = 0;
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    sysGenDCsItemWise = "";
                    sysGenDCDatesItemWise = "";
                    sysGenJOItemWise = "";
                    IdsStr = "";
                    DataRow dRow;
                    dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
                   // dRow = DCOutGridDetails.NewRow();
                    //dRow["DcId"] = ((txtDcId.Text).Trim()).ToString();
                    dRow["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    dRow["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    int IId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
                    string IteMName = General.Retrieve_Name("select ItemName from Item where ItemId=" + IId + "");
                    if (General.Chk_Rec_Exist("select count(*) from ProductL where ProdName='" + IteMName + "'") == false)
                    {
                        int ProdId;
                        ProdId = General.Retrieve_Id("Select max(ProdId) from ProductL") + 1;

                        string tQuery = "INSERT INTO ProductL (ProdId,ProdName,ItemId) VALUES " +
                            "(" + ProdId + ",'" + dGridDetails.Rows[i].Cells["ItemName"].Value + "'," + dGridDetails.Rows[i].Cells["ItemId"].Value + ")";

                        General.Execute_Query(tQuery);
                    }
                    //dRow["ProductId"] =  Convert.ToInt32(General.Retrieve_Id("select ProdId from ProductL where ProdName='" + dGridDetails.Rows[i].Cells["ItemName"].Value + "'"));
                    dRow["ProductId"] = General.Retrieve_Id("select ProdId from ProductL where ProdName='" + dGridDetails.Rows[i].Cells["ItemName"].Value + "'").ToString();
                    dRow["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    dRow["QtyInHand"] = dGridDetails.Rows[i].Cells["QtyInHand"].Value;
                    dRow["StkQty"] = dGridDetails.Rows[i].Cells["StkQty"].Value;
                    dRow["POBalQty"] = dGridDetails.Rows[i].Cells["POBalQty"].Value;
                    dRow["BalQTy"] = dGridDetails.Rows[i].Cells["BalQTy"].Value;
                    //dRow["AltQty"] = dGridDetails.Rows[i].Cells["AltQty"].Value;
                    //dRow["UOM"] = dGridDetails.Rows[i].Cells["UOM"].Value;
                    dRow["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                    dRow["Amount"] = dGridDetails.Rows[i].Cells["Amount"].Value;
                  //dRow["Discount"] = dGridDetails.Rows[i].Cells["Discount"].Value;
                    dRow["SGST"] = dGridDetails.Rows[i].Cells["SGST"].Value;
                    dRow["CGST"] = dGridDetails.Rows[i].Cells["CGST"].Value;
                    dRow["IGST"] = dGridDetails.Rows[i].Cells["IGST"].Value;
                    dRow["WONo"] = dGridDetails.Rows[i].Cells["JobOrder"].Value;
                    dRow["SlNoOfWONo"] = dGridDetails.Rows[i].Cells["SlNoOfWONo"].Value;
                    dRow["DcRowRem"] = dGridDetails.Rows[i].Cells["DcRowRem"].Value;
                    if (string.IsNullOrEmpty(Convert.ToString(dGridDetails.Rows[i].Cells["DcRowRem"].Value).Trim(' ')))
                        dRow["DcRowRem"] = dGridDetails.Rows[i].Cells["DcRowRem"].Value;
                    else if (dGridDetails.Rows[i].Cells["DcRowRem"].ToString().ToUpper().Trim(' ') == "NV")
                        dRow["DcRowRem"] = "NV";
                    else
                        dRow["DcRowRem"] = dGridDetails.Rows[i].Cells["DcRowRem"].Value;

                    int compo = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
                    objDCOutgoing.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                    objDCOutgoing.IsPoAvail(this, Convert.ToInt32(cmbPONo.Text), Convert.ToInt32(cmbCust.SelectedValue));
                    DataTable Table1;
                    if (objDCOutgoing.tIsPoAvail == false)
                    {
                        if (cmbRefDCno.SelectedIndex == -1) //Not using particular Ref DcNO
                            Table1 = General.Get_DBRec_Details("select dcid,BalQty,JobOrder from DcIncomingsub where ItemId=" + compo + " and balQty>0  and DcId in (select DcId from DcIncoming where custid=" + cmbCust.SelectedValue + " ) order by DcId");
                        else
                            Table1 = General.Get_DBRec_Details("select dcid,BalQty,JobOrder from DcIncomingsub where ItemId=" + compo + " and balQty>0  and DcId = (select DcId from DcIncoming where custid=" + cmbCust.SelectedValue + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "' ) ");
                    }
                    else
                    {
                        if (cmbRefDCno.SelectedIndex == -1) //Not using particular Ref DcNO
                            Table1 = General.Get_DBRec_Details("select dcid,BalQty,JobOrder from DcIncomingsub where ItemId=" + compo + " and balQty>0  and DcId in (select DcId from DcIncoming where poNo='" + cmbPONo.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " ) order by DcId");
                        else
                            Table1 = General.Get_DBRec_Details("select dcid,BalQty,JobOrder from DcIncomingsub where ItemId=" + compo + " and balQty>0  and DcId =(select DcId from DcIncoming where poNo='" + cmbPONo.Text.Replace("'", "''") + "' and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " ) ");
                    }

                    decimal tmpQty = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value);
                    if (Table1.Rows.Count != 0)
                    {
                        for (int j = 0; j < Table1.Rows.Count; j++)
                        {
                            tmpdc = General.Retrieve_Name("select dcno from dcincoming where dcid=" + Convert.ToInt32(Table1.Rows[j]["dcid"]));
                            tmpdcdate = Convert.ToDateTime(General.Retrieve_Name("select dcdate from dcincoming where dcid=" + Convert.ToInt32(Table1.Rows[j]["dcid"]))).ToString("yyyy/MM/dd hh:mm:ss");

                            tmpJO = General.Retrieve_Name("select JobOrder from DcIncomingSub where dcid=" + Convert.ToInt32(Table1.Rows[j]["dcid"]) + "  and ItemId=" + compo);
                            if (tmpQty > Convert.ToDecimal(Table1.Rows[j]["BalQty"]))
                            {
                                IdsStr = IdsStr + Convert.ToInt32(Table1.Rows[j]["dcid"]) + "," + Convert.ToDecimal(Table1.Rows[j]["BalQty"]) + ",";
                                if (cmbRefDCno.SelectedIndex == -1)
                                {
                                    if (sysGenDCs.Length > 0)
                                    {
                                        //int a = InStr("," + sysGenDCs + ",", "," + tmpdc + ",");
                                        //if (Convert.ToInt32("," + sysGenDCs + ",".IndexOf("," + tmpdc + ",") + 1) > 0)
                                        string comp = "," + sysGenDCs + ",";
                                        if (comp.IndexOf("," + tmpdc + ",") + 1 > 0)
                                        {
                                            sysGenDCsItemWise = sysGenDCsItemWise + tmpdc + "(" + Convert.ToDecimal(Table1.Rows[j]["BalQty"]) + ")" + ",";
                                            sysGenDCDatesItemWise = sysGenDCDatesItemWise + tmpdcdate.ToString() + ",";
                                            if (tmpJO != "")
                                            {
                                                sysGenJOItemWise = sysGenJOItemWise + tmpJO + "(" + Convert.ToDecimal(Table1.Rows[j]["BalQty"]) + ")" + ",";
                                            }
                                        }
                                        else
                                        {
                                            sysGenDCs = sysGenDCs + tmpdc + ",";
                                            sysGenJO = sysGenJO + tmpJO + ",";
                                            sysGenDCsItemWise = sysGenDCsItemWise + tmpdc + "(" + Convert.ToDecimal(Table1.Rows[j]["BalQty"]) + ")" + ",";
                                            sysGenDCDatesItemWise = sysGenDCDatesItemWise + tmpdcdate.ToString() + ",";
                                            if (tmpJO != "")
                                            {
                                                sysGenJOItemWise = sysGenJOItemWise + tmpJO + "(" + Convert.ToDecimal(Table1.Rows[j]["BalQty"]) + ")" + ",";
                                            }
                                        }
                                    }
                                    else
                                    {
                                        sysGenDCs = sysGenDCs + tmpdc + ",";
                                        sysGenJO = sysGenJO + tmpJO + ",";
                                        sysGenDCsItemWise = sysGenDCsItemWise + tmpdc + "(" + Convert.ToDecimal(Table1.Rows[j]["BalQty"]) + ")" + ",";
                                        sysGenDCDatesItemWise = sysGenDCDatesItemWise + tmpdcdate.ToString() + ",";
                                        if (tmpJO != "")
                                        {
                                            sysGenJOItemWise = sysGenJOItemWise + tmpJO + "(" + Convert.ToDecimal(Table1.Rows[j]["BalQty"]) + ")" + ",";
                                        }
                                    }
                                }

                                tmpQty = tmpQty - Convert.ToDecimal(Table1.Rows[j]["BalQty"]);
                                if (objDCOutgoing.tIsPoAvail == false)
                                {
                                    if (cmbRefDCno.SelectedIndex == -1)
                                        General.Insert_Update_Delete("update DcIncomingsub set BalQty = 0 where ItemId=" + compo + " And balQty>0  and DcId in (select DcId from DcIncoming where custid=" + cmbCust.SelectedValue + " And dcid=" + Convert.ToInt32(Table1.Rows[j]["dcid"]) + " )");
                                    else
                                        General.Insert_Update_Delete("update DcIncomingsub set BalQty = 0 where ItemId=" + compo + " And balQty>0  and DcId = (select DcId from DcIncoming where custid=" + cmbCust.SelectedValue + " And dcid=" + Convert.ToInt32(Table1.Rows[j]["dcid"]) + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "') ");
                                }
                                else
                                {
                                    if (cmbRefDCno.SelectedIndex == -1)
                                        General.Insert_Update_Delete("update DcIncomingsub set BalQty = 0 where ItemId=" + compo + " And balQty>0  and DcId in (select DcId from DcIncoming where poNo='" + cmbPONo.Text.Replace("'", "''") + "' And dcid=" + Convert.ToInt32(Table1.Rows[j]["dcid"]) + " and custid=" + cmbCust.SelectedValue + " ) ");
                                    else
                                        General.Insert_Update_Delete("update DcIncomingsub set BalQty = 0 where ItemId=" + compo + " And balQty>0  and DcId = (select DcId from DcIncoming where poNo='" + cmbPONo.Text.Replace("'", "''") + "' And dcid=" + Convert.ToInt32(Table1.Rows[j]["dcid"]) + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " ) ");
                                }

                            }
                            else
                            {
                                IdsStr = IdsStr + Convert.ToInt32(Table1.Rows[j]["dcid"]) + "," + tmpQty + ",";
                                if (cmbRefDCno.SelectedIndex == -1)
                                {
                                    if (sysGenDCs.Length > 0)
                                    {
                                        string comp = "," + sysGenDCs + ",";
                                        if (comp.IndexOf("," + tmpdc + ",") + 1 > 0)
                                        {
                                            sysGenDCsItemWise = sysGenDCsItemWise + tmpdc + "(" + tmpQty + ")" + ",";
                                            sysGenDCDatesItemWise = sysGenDCDatesItemWise + tmpdcdate.ToString() + ",";
                                            if (tmpJO != "")
                                            {
                                                sysGenJOItemWise = sysGenJOItemWise + tmpJO + "(" + tmpQty + ")" + ",";
                                            }
                                        }
                                        else
                                        {
                                            sysGenDCs = sysGenDCs + tmpdc + ",";
                                            sysGenJO = sysGenJO + tmpJO + ",";
                                            sysGenDCsItemWise = sysGenDCsItemWise + tmpdc + "(" + tmpQty + ")" + ",";
                                            sysGenDCDatesItemWise = sysGenDCDatesItemWise + tmpdcdate.ToString() + ",";
                                            if (tmpJO != "")
                                            {
                                                sysGenJOItemWise = sysGenJOItemWise + tmpJO + "(" + tmpQty + ")" + ",";
                                            }
                                        }
                                    }
                                    else
                                    {
                                        sysGenDCs = sysGenDCs + tmpdc + ",";
                                        sysGenJO = sysGenJO + tmpJO + ",";
                                        sysGenDCsItemWise = sysGenDCsItemWise + tmpdc + "(" + tmpQty + ")" + ",";
                                        sysGenDCDatesItemWise = sysGenDCDatesItemWise + tmpdcdate.ToString() + ",";
                                        if (tmpJO != "")
                                        {
                                            sysGenJOItemWise = sysGenJOItemWise + tmpJO + "(" + tmpQty + ")" + ",";
                                        }
                                    }
                                }
                                else
                                {
                                    sysGenDCsItemWise = sysGenDCsItemWise + tmpdc + "(" + tmpQty + ")" + ",";
                                    sysGenDCDatesItemWise = sysGenDCDatesItemWise + tmpdcdate.ToString() + ",";
                                    if (tmpJO != "")
                                    {
                                        sysGenJOItemWise = sysGenJOItemWise + "(" + tmpQty + ")" + ",";
                                    }
                                }
                                decimal BalQty = Convert.ToDecimal(Table1.Rows[j]["BalQty"]) - tmpQty;
                                if (objDCOutgoing.tIsPoAvail == false)
                                {
                                    if (cmbRefDCno.SelectedIndex == -1)
                                        General.Insert_Update_Delete("update DcIncomingsub set BalQty = " + BalQty + " where ItemId=" + compo + " And balQty>0  and DcId = (select DcId from DcIncoming where custid=" + cmbCust.SelectedValue + " And dcid=" + Convert.ToInt32(Table1.Rows[j]["dcid"]) + ") ");
                                    else
                                        General.Insert_Update_Delete("update DcIncomingsub set BalQty = " + BalQty + " where ItemId=" + compo + " And balQty>0  and DcId = (select DcId from DcIncoming where custid=" + cmbCust.SelectedValue + " And dcid=" + Convert.ToInt32(Table1.Rows[j]["dcid"]) + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "') ");
                                }
                                else
                                {
                                    if (cmbRefDCno.SelectedIndex == -1)
                                        General.Insert_Update_Delete("update DcIncomingsub set BalQty = " + BalQty + " where ItemId=" + compo + " And balQty>0  and DcId = (select DcId from DcIncoming where poNo='" + cmbPONo.Text.Replace("'", "''") + "' And dcid=" + Convert.ToInt32(Table1.Rows[j]["dcid"]) + " and custid=" + cmbCust.SelectedValue + " ) ");
                                    else
                                        General.Insert_Update_Delete("update DcIncomingsub set BalQty = " + BalQty + " where ItemId=" + compo + " And balQty>0  and DcId = (select DcId from DcIncoming where poNo='" + cmbPONo.Text.Replace("'", "''") + "' And dcid=" + Convert.ToInt32(Table1.Rows[j]["dcid"]) + " and dcno='" + cmbRefDCno.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " ) ");
                                }
                                break;
                            }

                        }
                        IdsStr = IdsStr.Substring(0, IdsStr.Length - 1);
                    }


                    if (objDCOutgoing.tIsPoAvail == true)
                    {
                        DataTable Table = General.Get_DBRec_Details("select QtyToSend from LabPOsub where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + " and QtyToSend>0  and POId = (select POId from LabPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " ) order by POId");
                        if (Table.Rows.Count != 0)
                        {
                            decimal tQtyToSend;
                            tQtyToSend = Convert.ToInt32(Table.Rows[0]["QtyToSend"]) - Convert.ToInt32(dGridDetails.Rows[i].Cells["Qty"].Value);
                            General.Insert_Update_Delete("update LabPOsub set QtyToSend = " + tQtyToSend + " where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value + " And QtyToSend>0  and POId = (select POId from LabPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and custid=" + cmbCust.SelectedValue + " ) ");
                            int l_poid;
                            l_poid= General.Retrieve_Id("select POId from LabPO where PONo='" + cmbPONo.Text.Replace("'", "''") + "' and custId="+ cmbCust.SelectedValue +"");
                            double s_tmpQty;
                            s_tmpQty = Convert.ToDouble(dGridDetails.Rows[i].Cells["Qty"].Value);
                            DataTable tablesl = General.Get_DBRec_Details("select *from labposub where PoId=" + l_poid + "");
                            int slno = Convert.ToInt32(tablesl.Rows[0]["SlNo"]);
                            int l_ItemId;
                            l_ItemId= Convert.ToInt32 (dGridDetails.Rows[i].Cells["ItemId"].Value);
                            string DcIdForPoTrack= txtDcId.Text;
                            DateTime DcDate;
                            DcDate = (dtpDCDate.Value);
                            if(s_tmpQty >= Convert.ToDouble(tQtyToSend))
                            {
                                objDCOutgoing.add_row_to_POTrack_Tbl(l_poid, DcIdForPoTrack, slno, l_ItemId, Convert.ToDouble(tQtyToSend), DcDate);
                                s_tmpQty = s_tmpQty - (Convert.ToDouble(tQtyToSend))  ;
                            }
                            else
                          
                            {
                                  tQtyToSend = tQtyToSend - Convert.ToDecimal(s_tmpQty);
                                  objDCOutgoing.add_row_to_POTrack_Tbl(l_poid, DcIdForPoTrack, slno, l_ItemId, Convert.ToDouble(s_tmpQty), DcDate);
                            }

                         }
                    }
                   
                    
                    dRow["RejQty"] = 0;
                    dRow["RewQty"] = 0;
                    dRow["RejRowRem"] = "";
                    dRow["UpdateTrack"] = IdsStr;
                    dRow["JobOrder"] = sysGenJOItemWise;
                    dRow["DcNos"] = sysGenDCsItemWise;
                    dRow["DCsDate"] = sysGenDCDatesItemWise;
                    dGridDetails.DataSource = DCOutGridDetails;
                    //dGridDetails.Refresh();
                    //dGridDetails.RowCount = 0;
                    //dGridDetails.DataSource = DCOutGridDetails;

                }
                if (cmbRefDCno.SelectedIndex == -1)
                {
                    sysGenDCs = sysGenDCs.Substring(0, sysGenDCs.Length - 1);

                    int tmpdc1 = sysGenDCs.IndexOf(",") + 1;
                    //sysGenDCs = sysGenDCs.Substring(0, 200);
                    if (tmpdc1 > 0)
                    {
                        General.Insert_Update_Delete("update dcOutgoingInv set refdcno='" + sysGenDCs + "' where dcid=" + Convert.ToInt32(txtDcId.Text));
                    }
                    else
                    {
                        string tmpDate = Convert.ToDateTime(General.Retrieve_Name("select dcdate from DcIncoming where dcno='" + sysGenDCs.Replace("'", "''") + "' and custid=(select custId from Customer where custName='" + cmbCust.Text.Replace("'", "''") + "')")).ToString("yyyy/MM/dd hh:mm:ss");
                        General.Insert_Update_Delete("update dcOutgoingInv set refdcno='" + sysGenDCs + "' , refdcdate='" + tmpDate.ToString() + "' where dcid=" + Convert.ToInt32(txtDcId.Text));
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public int InStr(string original, string contains)
        {
            if (original.IndexOf(contains) > -1)
            {
                return original.IndexOf(contains);
            }
            else
            {
                return 0;
            }
        }

        private void dGridDetails_Click(object sender, EventArgs e)
        {
            if (dGridDetails.RowCount == 0)
                btnAddRecord_Click(sender, e);
            calc_row_amt();
        }

        private void cmbRefDCno_SelectionChangeCommitted(object sender, EventArgs e)
        {
            dGridDetails.DataSource = DCOutGridDetails;
            DataRowView row = (DataRowView)cmbRefDCno.SelectedItem;
            string dcno = row["dcno"].ToString();
            cmbRefDCno.Text = dcno;
            int Dcid = General.Retrieve_Id("Select DcId from DcIncoming where DcNo=" + dcno + "");
            Variabl.gDcId =( Dcid).ToString();
            //cmbRefDCno.SelectedIndex = -1;
            if (General.Chk_Rec_Exist("select count(*)from Customer where custName='" + cmbCust.Text.Replace("'", "''") + "'") == true)
            {
                dtpRefDcDate.Value = Convert.ToDateTime(General.Retrieve_Name("select dcdate from DcIncoming where dcno='" + dcno.Trim(' ').ToString().Replace("'", "''") + "' and custid=(select custId from Customer where custName='" + cmbCust.Text.ToString().Replace("'", "''") + "')"));
            }
            //if (cmbRefDCno.SelectedText == "" || cmbRefDCno.SelectedValue==null)
            //{
            //    Variabl.gDcId = "0";
            //}
               
            //else
            //{
            //    Variabl.gDcId = cmbRefDCno.Text;
            //    Variabl.gDcId = cmbRefDCno.SelectedText.ToString();
            //}

            
        }

        private void lblForm39_Click(object sender, EventArgs e)
        {
            Variabl.gpr_table = "DCOUTGOINGINV";
            Variabl.gDcInvoiceID = Convert.ToInt32(txtDcId.Text.Trim());
            Variabl.gC_FORMVAL = 3;

            clsVForm39 objVForm39 = new clsVForm39();
            clsVForm39.TransMode = CmbTransport.Text;
            clsVForm39.VehicleNo = cmbVehicleno.Text;
            clsVForm39.InvDate = dtpDCDate.Value;
            objVForm39.DocuNature = "INV No:" + txtDCNo.Text + " Dated: " + dtpDCDate.Value.ToString("dd/MM/yyyy");
            int Good_val = 0;
            int sng_totQty = 0;
            for (int i = 0; i < dGridDetails.RowCount; i++)
            {

                sng_totQty = sng_totQty + Convert.ToInt32(dGridDetails.Rows[i].Cells["Qty"].Value);
                //Good_val = Good_val + Convert.ToInt32(dGridDetails.Rows[i].Cells["Amount"].Value);
            }
            clsVForm39.GoodsQty = sng_totQty + " " + General.Retrieve_Name("select Measureunit from Item where ItemId=" + dGridDetails.Rows[0].Cells["ItemId"].Value + "");
            clsVForm39.GoodsVal = Good_val;

            FrmForm39 FrmForm39 = new FrmForm39();
            FrmForm39.ShowDialog();
        }

        private void lblRejRework_Click(object sender, EventArgs e)
        {
            Variabl.gpr_table = "DCOUTGOINGINV";
            Variabl.gdcRinvRpo = "LAB";
            Variabl.gDcInvoiceID = Convert.ToInt32(txtDCNo.Text.Trim());
            Variabl.gC_FORMVAL = 3;
            FrmRejection FrmRejection = new FrmRejection(cmbCust.Text.Trim());
            FrmRejection.ShowDialog();
        }

        private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            dGridDetails.CurrentCell.Style.BackColor = Color.SkyBlue;
        }

        private void dGridDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            calc_row_amt();
            //FunCalculate();
        }

        private void btnPrintTaxInv_Click(object sender, EventArgs e)
        {
            //Variabl.gPrintId = txtDcId.Text.Trim();
            //Variabl.gFormNameView = "FrmDCOutgoing";
            //Reports.FrmReportViewer Rpt = new Reports.FrmReportViewer();
            //Rpt.ShowDialog(this);

            int MaxRows;
            int int_itemid;
            int CurrSheet = 1;
            double calc_no_of_sheets;
            int X;
            int rc;
            int a;
            int i;
            string tmpId, tmpREC, ans;
            string tmp, tmp1, tmp2, tmp3;
            string tmp4 = "";
            double dblTotalQty;


            if (dGridDetails.Rows.Count > 0)
            {
                if (General.Chk_Rec_Exist("Select * from Misc") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\LabDcOut.xlt";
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

                    a = 29;
                    MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='LabDc'");

                    // Print Company Address
                    worksheet.Cells[2, 1] = Variabl.gCompanyName;
                    string temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
                    string[] arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    int AddLineNo = 3;
                    int Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 1] = arr[i];
                    }
                    // Endof Print Company Addresss


                    // Print Customer Address
                    worksheet.Cells[14, 6] = cmbCust.Text;
                    temp = General.Retrieve_Name("select CustAddr from Customer where CustName='" + General.ReplStr(cmbCust.Text, "'", "''") + "'");
                    arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    AddLineNo = 15;
                    Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 7] = arr[i];
                    }
                    // Endof Print Customer Addresss

                    if (General.Retrieve_Name("select VendCode from Customer where CustName='" + General.ReplStr(cmbCust.Text, "'", "''") + "'") != "")
                        worksheet.Cells[20, 7] = "Vendor Code: " + General.Retrieve_Name("select VendCode from Customer where CustName='" + General.ReplStr(cmbCust.Text, "'", "''") + "'");

                    worksheet.Cells[13, 11] = txtDCNo.Text;
                    worksheet.Cells[14, 11] = dtpDCDate.Value.ToString("yyyy/MM/dd hh:mm:ss");

                    //We have to write code for Remove_setBrackets_N_duplicates(cmbPONo.Text) function-------------






                    //-----------------------------------------------------------------------------------------------

                    worksheet.Cells[17, 10] = "Reff. PO No: " + cmbPONo.Text;
                    worksheet.Cells[15, 10] = "Reff. DC No: " + cmbRefDCno.Text + " " + "Date: " + dtpRefDcDate.Text;

                    //
                    //cmbTowards-----------------------
                    //
                    worksheet.Cells[19, 11] = CmbTransport.Text;
                    worksheet.Cells[20, 11] = cmbVehicleno.Text;
                    temp = txtRem.Text;
                    AddLineNo = 50;
                    arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    for (i = 0; i < arr.Length; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 6] = arr[i];
                    }

                    //
                    //eSugam
                    //

                    DataTable Table = General.Get_DBRec_Details("Select * from Misc");
                    if (Table.Rows.Count != 0)
                    {
                        if (Table.Rows[0]["MyVATRegNo"].ToString() != "")
                        {
                            worksheet.Cells[6, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString();
                            if (Table.Rows[0]["MyPANNo"].ToString() != "")
                            {
                                worksheet.Cells[6, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString();
                                if (Table.Rows[0]["MyCSTNo"].ToString() != "")
                                    worksheet.Cells[6, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString() + " CST : " + Table.Rows[0]["MyCSTNo"].ToString();
                            }
                        }
                    }

                    Table = General.Get_DBRec_Details("select CSTno,LSTno, VATRegNo from Customer where CustName = '" + General.ReplStr(cmbCust.Text, "'", "''") + "'");
                    if (Table.Rows[0]["VATRegNo"].ToString() != "")
                    {
                        worksheet.Cells[19, 6] = "TIN : " + Table.Rows[0]["VATRegNo"].ToString();
                        if (Table.Rows[0]["CSTno"].ToString() != "")
                        {
                            worksheet.Cells[19, 6] = "TIN : " + Table.Rows[0]["VATRegNo"].ToString() + " CST No : " + Table.Rows[0]["CSTno"].ToString();
                        }
                    }

                    worksheet.Cells[54, 8] = "For" + Variabl.gCompanyName;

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
                            worksheet.Cells[61, 1] = "Page " + X + " of " + CurrSheet;

                        }

                    }
                    else
                    {
                        worksheet.Cells[61, 1] = "";
                    }

                    int CustId;
                    string strUnitofMeasure;
                    string[] arrDC;
                    //arrDC = dGridDetails.Rows[X].Cells["DC Dates"];//(msflex.TextMatrix(X, 8).Substring(0, msflex.TextMatrix(X, 8).Length - 1), ",");
                    dblTotalQty = 0;
                    rc = 0;
                    CurrSheet = 1;
                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();

                    for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
                    {
                        CustId = General.Retrieve_Id("Select CustId from Customer Where CustName = '" + cmbCust.Text + "'");
                        worksheet.Cells[rc + a, 1] = dGridDetails.Rows[X].Cells["SlNo"].Value.ToString();
                        if (dGridDetails.Rows[X].Cells["JobOrder"].Value.ToString() != "")
                            worksheet.Cells[rc + a, 2] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + " " + dGridDetails.Rows[X].Cells["ItemName"].Value.ToString() + "   : JON - " + dGridDetails.Rows[X].Cells["JobOrder"].Value.ToString();
                        else
                            worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + " " + dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();

                        strUnitofMeasure = General.Retrieve_Name("select measureUnit from Item where ItemId=" + dGridDetails.Rows[X].Cells["ItemId"].Value.ToString());
                        worksheet.Cells[rc + a, 11] = dGridDetails.Rows[X].Cells["Qty"].Value.ToString() + " " + strUnitofMeasure;
                        dblTotalQty = dblTotalQty + Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value.ToString());


                        worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["DcNos"].Value.ToString() + ":" + dGridDetails.Rows[X].Cells["DCsDate"].Value.ToString();




                        // Need to write the code to check dates for each dc and Print for time being Dc No and date are print as they are displayed in grid
                        //tmp2 = dGridDetails.Rows[X].Cells["JobOrder"].Value.ToString().Replace(",", "");
                        //If msflex.TextMatrix(X, 8) <> "" Then
                        //    Dim s, e As Integer
                        //    Dim b As String
                        //    Dim j As Double
                        //        For j = 0 To UBound(arrDC)
                        //            If InStr(arrDC(j), "{") > 0 Then
                        //                s = InStr(arrDC(j), "{")
                        //                e = InStr(arrDC(j), "}") - InStr(arrDC(j), "{") + 1
                        //                b = Mid(arrDC(j), s, e)
                        //                arrDC(j) = Replace(arrDC(j), b, "")
                        //            End If
                        //            If j = 0 Then
                        //                strDCnDCDate = arrDC(j) & ":" & Format(arrDCDate(j), "dd/mm/yy")
                        //            Else
                        //                strDCnDCDate = strDCnDCDate & Chr(10) & arrDC(j) & ":" & Format(arrDCDate(j), "dd/mm/yy")
                        //            End If
                        //        Next
                        //End If

                        //.activesheet.cells(rc + a, 6).Value = strDCnDCDate

                        worksheet.Cells[rc + a, 12] = General.Retrieve_Id("Select RejQty from DcOutgoingSubInv where DcId=" + txtDcId.Text + " and SlNo = " + dGridDetails.Rows[X].Cells["SlNo"].Value.ToString());
                        worksheet.Cells[rc + a, 13] = General.Retrieve_Id("Select RewQty from DcOutgoingSubInv where DcId=" + txtDcId.Text + " and SlNo = " + dGridDetails.Rows[X].Cells["SlNo"].Value.ToString());
                        if (dGridDetails.Rows[X].Cells["DcRowRem"].Value.ToString().ToUpper() != "NV")
                            worksheet.Cells[rc + a, 14] = dGridDetails.Rows[X].Cells["DcRowRem"].Value.ToString();



                        rc = rc + 1;
                        if (rc == MaxRows)
                        {
                            rc = 0;
                            CurrSheet = CurrSheet + 1;

                            if (CurrSheet <= excelSheets.Count)
                            {

                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                            }
                        }
                        worksheet.Cells[49, 11] = dblTotalQty + " " + strUnitofMeasure;
                    }

                    // If chkPreformat.Value = 0 Then
                    //    'Code for generating different copies for original, duplicate... etc in same work book 'Jagannath
                    int sheets, h;

                    sheets = excelSheets.Count;
                    for (h = 1; h <= General.Retrieve_Id("Select count(SalesLabour) from MiscMoreSub Where SalesLabour<>''") - 1; h++)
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
                    Table = General.Get_DBRec_Details("Select * from MiscMoreSub Where SalesLabour<>''");
                    if (Table.Rows.Count != 0)
                    {
                        for (n = 1; n <= Table.Rows.Count; n++)
                        {
                            for (i = m; i <= k; i++)
                            {
                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[i]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(i);
                                worksheet.PageSetup.RightHeader = Table.Rows[n - 1]["SalesLabour"].ToString();
                                m = m + 1;
                                worksheet.Cells[61, 1] = "Page " + i + " of " + excelSheets.Count;
                            }
                            k = k + sheets;
                        }
                    }
                    //End of code for generating different copies for original, duplicate... etc in same work book 'Jagannath
                    //End If




                    excelWorkbook.Sheets.Select();
                    excelWorkbook.PrintPreview();
                    //worksheet.PrintPreview();
                    excelWorkbook = null;
                    app = null;
                    this.Cursor = Cursors.Default;

                }

                catch (System.Exception ex)
                {
                    MessageBox.Show(Form.ActiveForm, "Print Error", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "No data to print!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }



        }

        private void FrmDCOutgoing_KeyUp(object sender, KeyEventArgs e)
       {
            if (e.KeyCode == Keys.F5)
            {
                FrmItem cfFrmItem = new FrmItem();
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
                rows = DCOutGridDetails.Select("SlNo = '" + row + "'");
                foreach (DataRow r in rows)
                    DCOutGridDetails.Rows.Remove(r);
            }
        }
        private void FunCalculate()
        {
            try
            {
                decimal tot = 0;
                decimal pack_forwd = 0;
                decimal vat = 0;
                decimal ServTax = 0;
                decimal CessonServTax = 0;
                decimal HighCessOnST = 0;
                decimal SGST = 0;
                decimal CGST = 0;
                decimal IGST = 0;
                decimal SGSTValue;
                decimal CGSTValue;
                decimal IGSTValue;
                int a = dGridDetails.RowCount;

                if (a > 0)
                {
                    for (int i = 0; i < a; i++)
                    {
                        //tot = tot + Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value);
                        //tot = tot + ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));
                      tot = tot + ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)));
                        //dGridDetails.Rows[i].Cells["Amount"].Value = ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100)); ;
                        dGridDetails.Rows[i].Cells["Amount"].Value = ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)));
                    }
                }

                if (Convert.ToDecimal(txtdiscAmt.Text == "" || txtdiscAmt.Text == "0" ? 0 : Convert.ToDecimal(txtdiscAmt.Text)) > 0)
                    tot = tot - Convert.ToDecimal(txtdiscAmt.Text == "" ? 0 : Convert.ToDecimal(txtdiscAmt.Text));
                else
                    tot = tot - (tot * Convert.ToDecimal(txtdiscPerc.Text == "" ? 0 : Convert.ToDecimal(txtdiscPerc.Text)) / 100);

                if (Convert.ToDecimal(txtPFPerc.Text == "" || txtPFPerc.Text == "0" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
                    pack_forwd = (tot * Convert.ToDecimal(txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) / 100);  //'THIS WILL BE AN EXTRA NOT HAVING ANY CONDITIONS WITH TAXES
                else
                    pack_forwd = Convert.ToDecimal(txtPFAmt.Text == "" ? 0 : Convert.ToDecimal(txtPFAmt.Text));
                tot = tot + pack_forwd;



                SGST = tot * Convert.ToDecimal(txtSGST.Text) / 100;
                CGST = tot * Convert.ToDecimal(txtCGST.Text) / 100;
                IGST = tot * Convert.ToDecimal(txtIGST.Text) / 100;
                txtSGSTValue.Text = ((tot * Convert.ToDecimal(txtSGST.Text)) / 100).ToString("0.00");
                txtCGSTValue.Text = ((tot * Convert.ToDecimal(txtCGST.Text)) / 100).ToString("0.00");
                txtIGSTValue.Text = ((tot * Convert.ToDecimal(txtIGST.Text)) / 100).ToString("0.00");
                txtTotalGST.Text = (SGST + CGST + IGST).ToString();
                tot = (tot + vat + ServTax + HighCessOnST + CessonServTax); //'
                tot = (tot + Convert.ToDecimal(txtOtherChrgs.Text == "" ? 0 : Convert.ToDecimal(txtOtherChrgs.Text)));
                if (IsRoundoff == true)
                    txtTotVal.Text = ((int)Math.Floor((double)(tot + (tot - (int)Math.Floor((double)tot))))).ToString("0.00");
                else
                    txtTotVal.Text = tot.ToString("0.00");
            
                

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public void calc_row_amt()
            {
            int a = dGridDetails.RowCount;
            if (a > 0)
            {
                for (int i = 0; i < a; i++)
                {
                    decimal tot = 0;
                    decimal SGST = 0;
                    decimal CGST = 0;
                    decimal IGST = 0;
                    decimal GSTValue = 0;
                    double Qty;
                    double Rate;
                    Qty = Convert.ToDouble(dGridDetails.Rows[i].Cells["Qty"].Value);
                    Rate = Convert.ToDouble(dGridDetails.Rows[i].Cells["Rate"].Value);
                    tot = Convert.ToDecimal(Qty * Rate);
                    SGST = (Convert.ToDecimal(tot) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["SGST"].Value) / 100));
                    CGST = (Convert.ToDecimal(tot) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["CGST"].Value) / 100));
                    IGST = (Convert.ToDecimal(tot) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGST"].Value) / 100);
                    //SGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtSGST.Text)) / 100);
                    //CGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtCGST.Text)) / 100);
                    //IGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtIGST.Text)) / 100);
                    GSTValue = (tot + SGST + CGST + IGST);
                    //tot = tot + SGST + CGST + IGST;
                    //TotalGST = SGST + CGST + IGST;
                    // tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(tot)));
                    //GSTValue = Math.Round(GSTValue);
                    //txtAmount.Text = GSTValue.ToString("0.00");/// including QTY and RATE and gst
                    //  tmp = (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));
                    //dGridDetails.Rows[i].Cells["Amount"].Value = Convert.ToDecimal(GSTValue.ToString("0.00"));
                    txtTotVal.Text = (GSTValue.ToString("0.00"));

                }
            }

        }
        private void txtdiscPerc_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtdiscPerc, e);
        }

        private void txtdiscAmt_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtdiscAmt, e);
        }

        private void txtPFPerc_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtPFPerc, e);
        }

        private void txtPFAmt_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtPFAmt, e);
        }
        private void txtOtherChrgs_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtOtherChrgs);
        }

        private void txtdiscPerc_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (Convert.ToDecimal(txtdiscPerc.Text == "" ? 0 : Convert.ToDecimal(txtdiscPerc.Text)) > 0)
                txtdiscAmt.Text = "0";
        }

        private void txtdiscAmt_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (Convert.ToDecimal(txtdiscAmt.Text == "" ? 0 : Convert.ToDecimal(txtdiscAmt.Text)) > 0)
                txtdiscPerc.Text = "0";
        }

        private void txtPFPerc_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (Convert.ToDecimal(txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
                txtPFAmt.Text = "0";
        }

        private void txtPFAmt_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (Convert.ToDecimal(txtPFAmt.Text == "" ? 0 : Convert.ToDecimal(txtPFAmt.Text)) > 0)
                txtPFPerc.Text = "0";
        }
        private void txtSGST_TextChanged(object sender, EventArgs e)
        {
            if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
            {
                if (Convert.ToDecimal(txtSGST.Text) > 0 || txtSGST.Text != "0")
                {
                    EmptyGrid();
                }
            }


            FunCalculate();
            calc_row_amt();

        }
        private void txtCGST_TextChanged_1(object sender, EventArgs e)
        {

            if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
            {

                if (Convert.ToDecimal(txtCGST.Text) > 0 | txtCGST.Text != "0")
                {
                    EmptyGrid();
                }
            }

            FunCalculate();
            calc_row_amt();

        }

        private void txtIGST_TextChanged_1(object sender, EventArgs e)
        {

            if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
            {
                if (Convert.ToDecimal(txtIGST.Text) > 0 | txtIGST.Text != "0")
                {
                    for (int i = 0; i < dGridDetails.Rows.Count; i++)
                    {
                        dGridDetails.Rows[i].Cells["SGST"].Value = "0";
                        dGridDetails.Rows[i].Cells["CGST"].Value = "0";
                        dGridDetails.Rows[i].Cells["IGST"].Value = "0";
                    }
                    txtSGST.Text = "0";
                    txtCGST.Text = "0";
                }

            }
            FunCalculate();
            calc_row_amt();
        }
        private void EmptyGrid()
        {
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {


                dGridDetails.Rows[i].Cells["SGST"].Value = "0";
                dGridDetails.Rows[i].Cells["CGST"].Value = "0";
                dGridDetails.Rows[i].Cells["IGST"].Value = "0";
            }
            txtIGST.Text = "0";
        }
        private void txtSGST_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtCGST_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

        }

        private void txtIGST_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }
        protected internal void Add_Or_Update_Row_Grid(DataTable dGridTable)
        {
            DataTable Table = null;
            // int n;

            DataColumnCollection columns = dGridTable.Columns;
            if (columns.Contains("ItemCode") == false)
            {
                dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("ItemName");

            }


            Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + chFLabourDeliveryChallenOutGridDetails.ItemId);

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
           
            Variabl.gCustId = Convert.ToInt32(cmbCust.SelectedValue);
            Variabl.gDcInvoiceID = Convert.ToInt32(txtDcId.Text.Trim());
            Variabl.gDcNo = txtDCNo.Text.Trim();
            Variabl.gRefDcNo = cmbRefDCno.Text.Trim();
            Variabl.gPONo = cmbPONo.Text.Trim();
            Variabl.gInvId = txtInvId.Text.Trim();
            Variabl.gGrnNo = txtGrnNo.Text.Trim();
            Variabl.gWorkOrderNo = CmbWorkOderNo.Text.ToString();
            //dRow["ItemId"] = chFLabourDeliveryChallenOutGridDetails.cmbItemCode.SelectedValue;
            dRow["DcId"] = Convert.ToInt32 (txtDcId.Text);
            dRow["ItemId"] = chFLabourDeliveryChallenOutGridDetails.ItemId;


            //int itemid = chFLabourDeliveryChallenOutGridDetails.ItemId;
            //dRow["ProductId"] = General.Retrieve_Id("select ProdId from ProductL where ProdName=" + itemid + "");
            dRow["SlNo"] = chFLabourDeliveryChallenOutGridDetails.SlNo;
            dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            dRow["Qty"] = chFLabourDeliveryChallenOutGridDetails.Qty;
            double A;
            double B;
            double PBalQty;
            A = chFLabourDeliveryChallenOutGridDetails.Qty;
            B = chFLabourDeliveryChallenOutGridDetails.PoBalQTy;
            PBalQty= B-A;
            dRow["POBalQty"] =PBalQty;
            double x;
            x = chFLabourDeliveryChallenOutGridDetails.BalQTy;
            double y;
            y = chFLabourDeliveryChallenOutGridDetails.Qty;
            double z;
            z = x - y;
            dRow["QtyInHand"] = z;
            dRow["BalQTy"] = z;
            dRow["DcRowRem"] = chFLabourDeliveryChallenOutGridDetails.DcRowRem;
            dRow["StkQty"] = chFLabourDeliveryChallenOutGridDetails.StkQty;
            dRow["JobOrder"] = chFLabourDeliveryChallenOutGridDetails.WoNo;
            dRow["SlNoOfWONo"] = chFLabourDeliveryChallenOutGridDetails.SlNoOfWONo;
            dRow["Rate"] = chFLabourDeliveryChallenOutGridDetails.Rate;
            dRow["SGST"] = chFLabourDeliveryChallenOutGridDetails.SGST;
            dRow["CGST"] = chFLabourDeliveryChallenOutGridDetails.CGST;
            dRow["IGST"] = chFLabourDeliveryChallenOutGridDetails.IGST;
   
            if (chFLabourDeliveryChallenOutGridDetails.SGST > 0 || chFLabourDeliveryChallenOutGridDetails.CGST > 0 || chFLabourDeliveryChallenOutGridDetails.IGST > 0)
            {
                txtSGST.Text = "0";
                txtCGST.Text = "0";
                txtIGST.Text = "0";
            }
            if (columns.Contains("Amount") == false)
            {
                dGridTable.Columns.Add("Amount");
            }
            dRow["Amount"] = chFLabourDeliveryChallenOutGridDetails.Amount;

            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetails.DataSource = dGridTable;

            calc_row_amt();
      
        }
        private void btnAddRow_Click(object sender, EventArgs e)
        {

            if (isvalid() == true)
            {
                Variabl.gCustId = Convert.ToInt32(cmbCust.SelectedValue);
                //if (cmbRefDCno.SelectedText == "")
                //    Variabl.gDcId = "0";
                //else
                //{
                //    //Variabl.gDcId = cmbRefDCno.Text;
                //  //Variabl.gDcId = cmbRefDCno.SelectedText.ToString();
                //}
            
                 Variabl.gGridAddOrUpdate = true;
                 Variabl.gGridRowsCount = dGridDetails.Rows.Count;
                 Variabl.gStoreId = (cmbAddToStore.SelectedValue).ToString();
              

                 //if (Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value) == null || Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value) == 0)
                 //{
                 //    Variabl.gGridRowItemId = 0;

                 //}
                 //else

                 //Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
       
                
                chFLabourDeliveryChallenOutGridDetails.cmbItemCode.Enabled = true;

                if (cmbCust.Text != "")
                {
                    chFLabourDeliveryChallenOutGridDetails.StartPosition = FormStartPosition.CenterParent;
                    chFLabourDeliveryChallenOutGridDetails.ShowDialog(this);
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "Please Enter Customer Name", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    return;
                }

                if (chFLabourDeliveryChallenOutGridDetails.Add == true)
                {

                    if (chFLabourDeliveryChallenOutGridDetails.ItemId > 0)
                    {

                        Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                        //dGridDetails.Refresh();
                        //dGridDetails.RowCount = 0;

                    }
                }
            }
        }
        private void btnEditRow_Click(object sender, EventArgs e)
        {
            Variabl.gCustId = Convert.ToInt32(cmbCust.SelectedValue);
            //Variabl.gDcId = (cmbRefDCno.SelectedValue).ToString();
            Variabl.glDcId = txtDcId.Text.Trim();
            Variabl.glInvId = txtInvId.Text.Trim();
            Variabl.geditSet = true;

            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gGridAddOrUpdate = false;
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;

            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());

            chFLabourDeliveryChallenOutGridDetails.cmbItemCode.Enabled = false;

            chFLabourDeliveryChallenOutGridDetails.StartPosition = FormStartPosition.CenterParent;
            chFLabourDeliveryChallenOutGridDetails.ShowDialog(this);
            if (chFLabourDeliveryChallenOutGridDetails.Add == true)
            {
                if (chFLabourDeliveryChallenOutGridDetails.ItemId > 0)
                {
                    Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                }
            }
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {

            Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();
            Variabl.gCustId = Convert.ToInt32(cmbCust.SelectedValue);
            Variabl.glDcId = txtDcId.Text.Trim();
            Variabl.glInvId = txtInvId.Text.Trim();
            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {

                General.Insert_Update_Delete("Delete from dcincomingsub where DcId = " + Variabl.glDcId + " and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());

                clsDCOutgoing objDCOutgoing = new clsDCOutgoing();
                clsVDCOutgoing objVDCOutgoing = new clsVDCOutgoing();

            }
        }

        private void cmbAddToStore_Click(object sender, EventArgs e)
        {
            clsVDCOutgoing objVDCOutgoing = new clsVDCOutgoing();
            objVDCOutgoing.AddToStore = General.Retrieve_Id("select Id from stores where storename='" + cmbAddToStore.Text + "'").ToString();
            Variabl.gStoreId = objVDCOutgoing.AddToStore;

            /// note you can use this code for Modifie and get the s_stkQty  from StoreAddsub table.
            //double s_stkQty = General.Retrieve_Id("select sum(balqty) from StoreAddsub where id in (select id from StoreAdd where storeid=" + Variabl.gStoreId + ") and ItemId=" & tmp);
            //double s_stkQty = General.Retrieve_Id("select sum(balqty) from StoreAddsub where id in (select id from StoreAdd where storeid=" + Variabl.gStoreId + "") ;

        }

        //private void CmbWorkOderNo_Click(object sender, EventArgs e)
        //{
        //    cmbPONo.Enabled = false;
        //    cmbRefDCno.Enabled = false;
        //    //cmbPONo.Text = General.Retrieve_Name("Select PoNo from DcIncoming where DcId = (Select Distinct(DcId) from DcIncomingSub where SlNo= int(SlNo) and SlNoofWoNo = '" + CmbWorkOderNo.Text + "')");
        //    //cmbRefDCno.Text = General.Retrieve_Name("Select DCNo from DcIncoming where DcId = (Select Distinct(DcId) from DcIncomingSub where SlNo= int(SlNo) and SlNoofWoNo = '" + CmbWorkOderNo.Text + "')");
        //    cmbPONo.Text = General.Retrieve_Name("Select PoNo from DcIncoming where DcId = (Select Distinct(DcId) from DcIncomingSub where SlNo= int(SlNo) and WONo = '" + CmbWorkOderNo.Text + "')");
        //    cmbRefDCno.Text = General.Retrieve_Name("Select DCNo from DcIncoming where DcId = (Select Distinct(DcId) from DcIncomingSub where SlNo= int(SlNo) and WONo = '" + CmbWorkOderNo.Text + "')";
        //}

        private void CmbWorkOderNo_SelectionChangeCommitted(object sender, EventArgs e)
        {

            //if (CmbWorkOderNo.SelectedIndex >-1)
            //{
            if (!string.IsNullOrEmpty(CmbWorkOderNo.Text) && CmbWorkOderNo.SelectedIndex > -1 && CmbWorkOderNo.Text != "System.Data.DataRowView") 
            { 
            int custo;
            cmbPONo.Enabled = false;
            cmbRefDCno.Enabled = false;
            //cmbPONo.Text = General.Retrieve_Name("Select PoNo from DcIncoming where DcId = (Select Distinct(DcId) from DcIncomingSub where SlNo= int(SlNo) and SlNoofWoNo = '" + CmbWorkOderNo.Text + "')");
            //cmbRefDCno.Text = General.Retrieve_Name("Select DCNo from DcIncoming where DcId = (Select Distinct(DcId) from DcIncomingSub where SlNo= int(SlNo) and SlNoofWoNo = '" + CmbWorkOderNo.Text + "')");
            //DataTable table = General.Get_DBRec_Details("selet * from DcIncomingSub where WONo='" + CmbWorkOderNo.Text + "' and SlNoofWoNo="++" ");
            custo = General.Retrieve_Id("Select CustId from customer where CustName='" + Variabl.gCustId + "'");
            DataTable tab = General.Get_DBRec_Details("select Distinct(SlNoOfWONo) from DcIncomingSub where DcId In (select DcId from DcIncoming where CustId=" + Variabl.gCustId + " and DcTally = false )");
            string SinowoNo = Convert.ToString(tab.Rows[0]["SlNoOfWONo"]);
            Variabl.gWoNo = SinowoNo;
            Variabl.gSlNoWoNo = Convert.ToString(tab.Rows[0]["SlNoOfWONo"]);
            DataTable TabA = General.Get_DBRec_Details("select * from DcIncomingSub where  SlNoOfWONo= " + SinowoNo + " ");
            txtGrnNo.Text = Convert.ToString(TabA.Rows[0]["DcId"]);
            //Variabl.gDcId = Convert.ToString(TabA.Rows[0]["DcId"]);
            Variabl.gItemId = Convert.ToString(TabA.Rows[0]["ItemId"]);
            Variabl.gSlNo = Convert.ToString(TabA.Rows[0]["SlNo"]);
            DataTable tabA = General.Get_DBRec_Details("select * from DcIncoming where DcId=" + Variabl.gDcId + " ");
            Variabl.gDcId = Convert.ToString(tabA.Rows[0]["DcId"]);
            Variabl.gDcNo = Convert.ToString(tabA.Rows[0]["DcNo"]);
            Variabl.gPONo = Convert.ToString(tabA.Rows[0]["PoNo"]);
            dtpRefDcDate.Value = Convert.ToDateTime(tabA.Rows[0]["DcDate"]);
            cmbPONo.Text = Convert.ToString(tabA.Rows[0]["PoNo"]);
            cmbRefDCno.Text = Convert.ToString(tabA.Rows[0]["DcNo"]);
            dtpPODate.Value = Convert.ToDateTime(tabA.Rows[0]["PoDate"]);
            btnEdit.Enabled = false;
            btnAddRow.Enabled = true;
                //incase if you use to fetch all dc  details Based on workorder number,  into grid use this commented codes
            //General.Load_Combo1(cmbPONo, "select PoNo from  DcIncoming where CustId='" + Variabl.gCustId + "'  and WONo=" + Variabl.gWoNo + "");
            //General.Load_Combo1(cmbRefDCno, "select DcNo from  DcIncoming where CustId='" + Variabl.gCustId + "'  and WONo=" + Variabl.gWoNo + "");
            //DataTable tableMain = General.Get_DBRec_Details("select * from  DcIncomingSub where SlNoOfWONo=" + SinowoNo + " and WONo=" + Variabl.gWoNo + "  ");
            //string DcIdw;
            //DcIdw = Convert.ToString(tab.Rows[0]["DcId"]);
            //string SlNow;
            //SlNow = Convert.ToString(tab.Rows[0]["SlNo"]);
            //string ItemIdw;
            //ItemIdw = Convert.ToString(tab.Rows[0]["ItemId"]);
            //string ProductIdw;
            //ProductIdw = Convert.ToString(tab.Rows[0]["ProductId"]);
            //double Qtyw;
            //Qtyw = Convert.ToDouble(tab.Rows[0]["Qty"]);
            //string DcRowRemw;
            //DcRowRemw = Convert.ToString(tab.Rows[0]["DcRowRem"]);
            //double BalQtyw;
            //BalQtyw = Convert.ToDouble(tab.Rows[0]["BalQty"]);
            //string JobOrderw;
            //JobOrderw = Convert.ToString(tab.Rows[0]["JobOrder"]);
            //int CompanyIdw;
            //CompanyIdw = Convert.ToInt32(tab.Rows[0]["CompanyId"]);
            //string ItemIdINw;
            //ItemIdINw = Convert.ToString(tab.Rows[0]["ItemIdIN"]);
            //double QtyINw;
            //QtyINw = Convert.ToDouble(tab.Rows[0]["QtyIN"]);
            //double AccpQty;
            //AccpQty = Convert.ToDouble(tab.Rows[0]["AccpQty"]);
            //string BatchNow;
            //BatchNow = Convert.ToString(tab.Rows[0]["BatchNo"]);
            //string CommonDcNow;
            //CommonDcNow = Convert.ToString(tab.Rows[0]["CommonDcNo"]);
            //double DNQty;
            //DNQty = Convert.ToDouble(tab.Rows[0]["DNQty"]);
            //double QtyConv;
            //QtyConv = Convert.ToDouble(tab.Rows[0]["QtyConv"]);
            //double RejQtyw;
            //RejQtyw = Convert.ToDouble(tab.Rows[0]["RejQty"]);
            //double RejQtyInw;
            //RejQtyInw = Convert.ToDouble(tab.Rows[0]["RejQtyIn"]);
            //string RejRowRemw;
            //RejRowRemw = Convert.ToString(tab.Rows[0]["RejRowRem"]);
            //double RewQtyw;
            //RewQtyw = Convert.ToDouble(tab.Rows[0]["Rate"]);
            //string scrapwtw;
            //scrapwtw=Convert.ToString(tab.Rows[0]["WONo"]);
            //string WONow;
            //WONow = Convert.ToString(tab.Rows[0]["WONo"]);
            //double Ratew;
            //Ratew = Convert.ToDouble(tab.Rows[0]["Rate"]);
            //string SlNoOfWONow;
            //SlNoOfWONow= Convert.ToString(tab.Rows[0]["SlNoOfWONo"]);
            //double SubConBalw;
            //SubConBalw = Convert.ToDouble(tab.Rows[0]["SubConBal"]);
            //string CustomerWONow;
            //CustomerWONow = Convert.ToString(tab.Rows[0]["CustomerWONo"]);
            //dGridDetails.DataSource = tableMain;


            //Add_Or_Update_Row_Grid_for_WoNo((DataTable)dGridDetails.DataSource);
           
                     }
                  
        }
   //     protected internal void Add_Or_Update_Row_Grid_for_WoNo(DataTable dGridTable)
   //     {
   //         string ItemIdw = "";
   //         string DcIdw = "";
   //         string SlNow = "";
   //         string ProductIdw = "";
   //         double Qtyw = 0.00;
   //         string DcRowRemw = "";
   //         double BalQtyw = 0.00;
   //         string JobOrderw = "";
   //         int CompanyIdw = 0;
   //         string ItemIdINw = "";
   //         double QtyINw = 0.00;
   //         double AccpQtyw = 0.00;
   //         string BatchNow = "";
   //         string CommonDcNow = "";
   //         double DNQty = 0.00;
   //         double QtyConv = 0.00;
   //         double RejQtyw = 0.00;
   //         double RejQtyInw = 0.00;
   //         string RejRowRemw = "";
   //         double RewQtyw = 0.00;
   //         string scrapwtw = "";
   //         string WONow = "";
   //         double Ratew = 0.00;
   //         string SlNoOfWONow = "";
   //         double SubConBalw = 0.00;
   //         string CustomerWONow = "";
   //         int SGSTW = 0;
   //         int CGSTW = 0;
   //         int IGSTW = 0;
   //         double AmountW;
   //         DataTable table = null;
   //         DataColumnCollection columns = dGridTable.Columns;
   //         if (columns.Contains("ItemCode") == false)
   //         {
   //             dGridTable.Columns.Add("ItemCode");
   //             dGridTable.Columns.Add("ItemName");

   //         }
   //         //if (Convert.ToInt32(CmbWorkOderNo.SelectedIndex > -1) > 0)
   //         {
   //             if (!string.IsNullOrEmpty(CmbWorkOderNo.Text) && CmbWorkOderNo.SelectedIndex > -1 && CmbWorkOderNo.Text != "System.Data.DataRowView")
   //             {

   //                 if (!string.IsNullOrEmpty(CmbWorkOderNo.Text) && CmbWorkOderNo.SelectedIndex > -1 && CmbWorkOderNo.Text != "System.Data.DataRowView")
   //                 {
   //                     table = General.Get_DBRec_Details("Select* from DcincomingSub where WONo=" + Variabl.gWoNo + " and SlNoOfWONo= " + Variabl.gSlNoWoNo + " ");
   //                     //dGridDetails.DataSource = table;
   //                     for (int i = 0; i < table.Rows.Count; i++)
   //                     {

   //                         DcIdw = Convert.ToString(table.Rows[0]["DcId"]);
   //                         SlNow = Convert.ToString(table.Rows[0]["SlNo"]);
   //                         ItemIdw = Convert.ToString(table.Rows[0]["ItemId"]);
   //                         ProductIdw = Convert.ToString(table.Rows[0]["ProductId"]);
   //                         Qtyw = Convert.ToDouble(table.Rows[0]["Qty"]);
   //                         DcRowRemw = Convert.ToString(table.Rows[0]["DcRowRem"]);
   //                         BalQtyw = Convert.ToDouble(table.Rows[0]["BalQty"]);
   //                         JobOrderw = Convert.ToString(table.Rows[0]["JobOrder"]);
   //                         CompanyIdw = Convert.ToInt32(table.Rows[0]["CompanyId"]);
   //                         ItemIdINw = Convert.ToString(table.Rows[0]["ItemIdIN"]);
   //                         QtyINw = Convert.ToDouble(table.Rows[0]["QtyIN"]);
   //                         AccpQtyw = Convert.ToDouble(table.Rows[0]["AccpQty"]);
   //                         BatchNow = Convert.ToString(table.Rows[0]["BatchNo"]);
   //                         CommonDcNow = Convert.ToString(table.Rows[0]["CommonDcNo"]);
   //                         DNQty = Convert.ToDouble(table.Rows[0]["DNQty"]);
   //                         QtyConv = Convert.ToDouble(table.Rows[0]["QtyConv"]);
   //                         RejQtyw = Convert.ToDouble(table.Rows[0]["RejQty"]);
   //                         RejQtyInw = Convert.ToDouble(table.Rows[0]["RejQtyIn"]);
   //                         RejRowRemw = Convert.ToString(table.Rows[0]["RejRowRem"]);
   //                         RewQtyw = Convert.ToDouble(table.Rows[0]["Rate"]);
   //                         scrapwtw = Convert.ToString(table.Rows[0]["WONo"]);
   //                         WONow = Convert.ToString(table.Rows[0]["WONo"]);
   //                         Ratew = Convert.ToDouble(table.Rows[0]["Rate"]);
   //                         SlNoOfWONow = Convert.ToString(table.Rows[0]["SlNoOfWONo"]);
   //                         SubConBalw = Convert.ToDouble(table.Rows[0]["SubConBal"]);
   //                         CustomerWONow = Convert.ToString(table.Rows[0]["CustomerWONo"]);
                          
   //                         SGSTW = Convert.ToInt32(table.Rows[0]["SGST"]);
   //                         CGSTW = Convert.ToInt32(table.Rows[0]["CGST"]);
   //                         IGSTW = Convert.ToInt32(table.Rows[0]["IGST"]);
   //                         //AmountW = Convert.ToDouble(table.Rows[0]["AmountW "]);
   //                     }
   //                     funAdToDCoutGridDetails(table);
   //                 }
   //             }
   //         }
   //     }
                
                     
                    
   //public void funAdToDCoutGridDetails(DataTable table)
   //    {

   //        clsDCOutgoing objDCOutgoing = new clsDCOutgoing();

   //        try {
   //            if (table.Rows.Count > 0)
   //            {
   //                int x = table.Rows.Count;

   //                for (int i = 0; i <= table.Rows.Count - 1; i++)
   //                {
   //                    DataRow dRow;
   //                    dRow = DCOutGridDetails.NewRow();
   //                    dRow["DcId"] = txtDcId.Text.Trim().ToString();
   //                    dRow["SlNo"] = Convert.ToString(table.Rows[0]["SlNo"]);
   //                    dRow["ItemId"] = (table.Rows[0]["ItemId"]).ToString();
   //                    //dRow["ItemName"] = General.Retrieve_Name("Select ItemName from Item where ItemId=" + Convert.ToString(table.Rows[0]["ItemId"] + ""));
   //                    //dRow["ItemCode"] = General.Retrieve_Name("Select ItemCode from Item where ItemId=" + Convert.ToString(table.Rows[0]["ItemId"] + ""));
   //                    dRow["Qty"] = Convert.ToString(table.Rows[0]["Qty"]);
   //                    dRow["Rate"] = Convert.ToString(table.Rows[0]["Rate"]);
   //                    //dRow["DcNo"] = cmbRefDCno.Text;
   //                    //dRow["DCsDate"] =dtpRefDcDate.Text ;
   //                    dRow["DcRowRem"] = Convert.ToString(table.Rows[0]["DcRowRem"]);
   //                    dRow["POBalQty"] = Convert.ToDouble(table.Rows[0]["BalQty"]);// later change it to po balqty,write a qry to lab po to retrive po bal qty for perticular po and item id
   //                    dRow["QtyOnHand"] = Convert.ToDouble(table.Rows[0]["BalQty"]); ;
   //                    dRow["StkQty"] = Convert.ToDouble(table.Rows[0]["BalQty"]); ;
   //                    dRow["JobOrder"] = Convert.ToString(table.Rows[0]["JobOrder"]);
   //                    if (Convert.IsDBNull(table.Rows[0]["SGST"]))
   //                        dRow["SGST"] = 0;
   //                    else
   //                    dRow["SGST"] = Convert.ToString(table.Rows[0]["SGST"]);


   //                    if (Convert.IsDBNull(table.Rows[0]["CGST"]))
   //                        dRow["CGST"] = 0;
   //                    else
   //                        dRow["CGST"] = Convert.ToString(table.Rows[0]["CGST"]);


   //                    if (Convert.IsDBNull(table.Rows[0]["IGST"]))
   //                        dRow["IGST"] = 0;
   //                    else
   //                        dRow["IGST"] = Convert.ToString(table.Rows[0]["IGST"]);

                      

   //                    //dRow["SGST"] = Convert.ToString(table.Rows[0]["SGST"]);
   //                    //dRow["CGST"] = Convert.ToString(table.Rows[0]["SGST"]);
   //                    //dRow["IGST"] = Convert.ToString(table.Rows[0]["SGST"]);
   //                    //dRow["DcNo"] = Variabl.gDcNo;
   //                    //dRow["POId"] = Variabl.gPONo;
   //                    //dRow["POId"] = Variabl.gPONo;
   //                    //dRow["DcId"] = Variabl.gDcId;
           

   //                    DCOutGridDetails.Rows.Add(dRow);
   //                    dGridDetails.DataSource = DCOutGridDetails;
   //                    calc_row_amt();
   //                    FunCalculate();
   //                }
   //            }
   //        }
   //        catch (Exception ee)
   //        {
   //            MessageBox.Show(ee.Message);
   //        }

   //                 }


   private void dGridDetails_RowEnter(object sender, DataGridViewCellEventArgs e)
   {
       calc_row_amt();
       //FunCalculate();
   }

   private void btnAddRow_Click_1(object sender, EventArgs e)
   {

   }

   private void CmbWorkOderNo_SelectedIndexChanged(object sender, EventArgs e)
   {
       if (CmbWorkOderNo.SelectedIndex > -1)
       {
       if (!string.IsNullOrEmpty(CmbWorkOderNo.Text) && CmbWorkOderNo.SelectedIndex > -1 && CmbWorkOderNo.Text != "System.Data.DataRowView")
       {
           int custo;
           cmbPONo.Enabled = false;
           cmbRefDCno.Enabled = false;
           //cmbPONo.Text = General.Retrieve_Name("Select PoNo from DcIncoming where DcId = (Select Distinct(DcId) from DcIncomingSub where SlNo= int(SlNo) and SlNoofWoNo = '" + CmbWorkOderNo.Text + "')");
           //cmbRefDCno.Text = General.Retrieve_Name("Select DCNo from DcIncoming where DcId = (Select Distinct(DcId) from DcIncomingSub where SlNo= int(SlNo) and SlNoofWoNo = '" + CmbWorkOderNo.Text + "')");
           //DataTable table = General.Get_DBRec_Details("selet * from DcIncomingSub where WONo='" + CmbWorkOderNo.Text + "' and SlNoofWoNo="++" ");
           custo = General.Retrieve_Id("Select CustId from customer where CustName='" + Variabl.gCustId + "'");
           DataTable tab = General.Get_DBRec_Details("select Distinct(SlNoOfWONo) from DcIncomingSub where DcId In (select DcId from DcIncoming where CustId=" + Variabl.gCustId + " and DcTally = false)");
           string SinowoNo = Convert.ToString(tab.Rows[0]["SlNoOfWONo"]);
           Variabl.gWoNo = SinowoNo;
           Variabl.gSlNoWoNo = Convert.ToString(tab.Rows[0]["SlNoOfWONo"]);
           DataTable TabA = General.Get_DBRec_Details("select * from DcIncomingSub where  SlNoOfWONo= " + SinowoNo + " ");
           //Variabl.gWoNo = Convert.ToString(TabA.Rows[0]["WONo"]);

           Variabl.gDcId = Convert.ToString(TabA.Rows[0]["DcId"]);
           txtGrnNo.Text = Convert.ToString(TabA.Rows[0]["DcId"]);
           Variabl.gItemId = Convert.ToString(TabA.Rows[0]["ItemId"]);
           Variabl.gSlNo = Convert.ToString(TabA.Rows[0]["SlNo"]);
           DataTable tabA = General.Get_DBRec_Details("select * from DcIncoming where DcId =" +Variabl.gDcId+ " ");
           Variabl.gDcId = Convert.ToString(tabA.Rows[0]["DcId"]);
           Variabl.gDcNo = Convert.ToString(tabA.Rows[0]["DcNo"]);
           Variabl.gPONo = Convert.ToString(tabA.Rows[0]["PoNo"]);
           //dtpRefDcDate.Value = Convert.ToDateTime(tabA.Rows[0]["DcDate"]);
           cmbPONo.Text = Convert.ToString(tabA.Rows[0]["PoNo"]);
           //cmbRefDCno.Text = Convert.ToString(tabA.Rows[0]["DcNo"]);
           dtpPODate.Value = Convert.ToDateTime(tabA.Rows[0]["PoDate"]);
           btnEdit.Enabled = false;
           btnAddRow.Enabled = true;
           //General.Load_Combo1(cmbPONo, "select PoNo from  DcIncoming where CustId='" + Variabl.gCustId + "'  and WONo=" + Variabl.gWoNo + "");
           //General.Load_Combo1(cmbRefDCno, "select DcNo from  DcIncoming where CustId='" + Variabl.gCustId + "'  and WONo=" + Variabl.gWoNo + "");
           //DataTable tableMain = General.Get_DBRec_Details("select * from  DcIncomingSub where SlNoOfWONo=" + SinowoNo + " and WONo=" + Variabl.gWoNo + "  ");
           //string DcIdw;
           //DcIdw = Convert.ToString(tab.Rows[0]["DcId"]);
           //string SlNow;
           //SlNow = Convert.ToString(tab.Rows[0]["SlNo"]);
           //string ItemIdw;
           //ItemIdw = Convert.ToString(tab.Rows[0]["ItemId"]);
           //string ProductIdw;
           //ProductIdw = Convert.ToString(tab.Rows[0]["ProductId"]);
           //double Qtyw;
           //Qtyw = Convert.ToDouble(tab.Rows[0]["Qty"]);
           //string DcRowRemw;
           //DcRowRemw = Convert.ToString(tab.Rows[0]["DcRowRem"]);
           //double BalQtyw;
           //BalQtyw = Convert.ToDouble(tab.Rows[0]["BalQty"]);
           //string JobOrderw;
           //JobOrderw = Convert.ToString(tab.Rows[0]["JobOrder"]);
           //int CompanyIdw;
           //CompanyIdw = Convert.ToInt32(tab.Rows[0]["CompanyId"]);
           //string ItemIdINw;
           //ItemIdINw = Convert.ToString(tab.Rows[0]["ItemIdIN"]);
           //double QtyINw;
           //QtyINw = Convert.ToDouble(tab.Rows[0]["QtyIN"]);
           //double AccpQty;
           //AccpQty = Convert.ToDouble(tab.Rows[0]["AccpQty"]);
           //string BatchNow;
           //BatchNow = Convert.ToString(tab.Rows[0]["BatchNo"]);
           //string CommonDcNow;
           //CommonDcNow = Convert.ToString(tab.Rows[0]["CommonDcNo"]);
           //double DNQty;
           //DNQty = Convert.ToDouble(tab.Rows[0]["DNQty"]);
           //double QtyConv;
           //QtyConv = Convert.ToDouble(tab.Rows[0]["QtyConv"]);
           //double RejQtyw;
           //RejQtyw = Convert.ToDouble(tab.Rows[0]["RejQty"]);
           //double RejQtyInw;
           //RejQtyInw = Convert.ToDouble(tab.Rows[0]["RejQtyIn"]);
           //string RejRowRemw;
           //RejRowRemw = Convert.ToString(tab.Rows[0]["RejRowRem"]);
           //double RewQtyw;
           //RewQtyw = Convert.ToDouble(tab.Rows[0]["Rate"]);
           //string scrapwtw;
           //scrapwtw=Convert.ToString(tab.Rows[0]["WONo"]);
           //string WONow;
           //WONow = Convert.ToString(tab.Rows[0]["WONo"]);
           //double Ratew;
           //Ratew = Convert.ToDouble(tab.Rows[0]["Rate"]);
           //string SlNoOfWONow;
           //SlNoOfWONow= Convert.ToString(tab.Rows[0]["SlNoOfWONo"]);
           //double SubConBalw;
           //SubConBalw = Convert.ToDouble(tab.Rows[0]["SubConBal"]);
           //string CustomerWONow;
           //CustomerWONow = Convert.ToString(tab.Rows[0]["CustomerWONo"]);
           //dGridDetails.DataSource = tableMain;


           //Add_Or_Update_Row_Grid_for_WoNo((DataTable)dGridDetails.DataSource);
}
       }

   }

   private void cmbAddToStore_SelectionChangeCommitted(object sender, EventArgs e)
   {
       clsVDCOutgoing objVDCOutgoing = new clsVDCOutgoing();
       objVDCOutgoing.AddToStore = General.Retrieve_Id("select Id from stores where storename='" + cmbAddToStore.Text + "'").ToString();
       Variabl.gStoreId = objVDCOutgoing.AddToStore;
   }

              }


            }
        

     


       
    


