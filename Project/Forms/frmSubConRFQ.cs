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
    public partial class frmSubConRFQ : Form
    {
        DataTable SubConRFQGridDetails = new DataTable();
        frmSubConRfqGridDetails chfrmSubConRfqGridDetails = new frmSubConRfqGridDetails();

        bool DeleteRow_flag = false;
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        string tmp;

        public frmSubConRFQ()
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
                    btnPrint.Enabled = false;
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
                    btnPrint.Enabled = false;
                    groupBox1.Enabled = true;
                    //rdbManufacturing.Checked = true;
                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    btnPrint.Enabled = true;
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
                    btnPrint.Enabled = false;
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
                    btnPrint.Enabled = true;
                    groupBox1.Enabled = false;

                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";
                        btnPrint.Enabled = true;
                    }

                    btnView.Enabled = false;
                    if (User_Value == 12 || User_Value == 4)
                    {
                        btnDelete.Enabled = true;
                    }
                    btnReset.Enabled = true;
                    btnEdit.Enabled = true;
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
                    btnPrint.Enabled = false;
                    groupBox1.Enabled = false;

                    break;
            }
        }


        public void setKeys_ready(int User_Value)
        {
            switch (User_Value)
            {
                case 12: //Read & Write & Modify & Delete i.e., All Rights
                    btnAdd.Enabled = true;
                    btnDelete.Enabled = true;
                    btnView.Enabled = true;
                    btnEdit.Enabled = true;
                    btnReset.Enabled = true;
                    break;
                case 7: //Read & Write & Modify
                    btnAdd.Enabled = true;
                    btnView.Enabled = true;
                    btnEdit.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    break;
                case 4:  // Read & Modify &  Delete
                    btnAdd.Enabled = false;
                    btnView.Enabled = true;
                    btnEdit.Enabled = true;
                    btnDelete.Enabled = true;
                    btnReset.Enabled = true;
                    break;
                case 3: //Read & Write
                    btnAdd.Enabled = true;
                    btnView.Enabled = true;
                    btnEdit.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    btnQuit.Enabled = true;
                    break;
                case 1://Read Only printing Not Allowed
                case 0:
                    btnAdd.Enabled = false;
                    btnView.Enabled = true;
                    btnEdit.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    btnQuit.Enabled = true;
                    break;
            }
        }

        private void frmSubConRFQ_Load(object sender, EventArgs e)
         {
            User_Value = General.Retrieve_Id("select mnuSubConRFQ from UserRights Where UserId=" + Variabl.gUserId + "");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();

            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmSubConRFQ'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
        }

        public void ClearFields()
        {
            try
            {
                txtRFQNo.Text = "";
                //txtQuotationNo.Text = "";
                dtpRFQDate.Value = DateTime.Now;


                cmbKindAttn.Text = "";
                cmbVendorId.Text = "";
                txtTerms.Text = "";
                txtRem.Text = "";
                cmbRefCustEnqNo.Text = "";
                cmbVendorId.SelectedIndex = -1;
                cmbKindAttn.SelectedIndex = -1;
                rdbGeneralProcess.Checked = false;
                rdbSpecialProcess.Checked = false;
                rdbMachiningProcess.Checked = false;



                clsSubConRfq objSubConRfq = new clsSubConRfq();
                SubConRFQGridDetails = objSubConRfq.ClearQuotationGrid();
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = SubConRFQGridDetails;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            clsSubConRfq objSubConRfq = new clsSubConRfq();
            objSubConRfq.LoadRFQDefaults(cmbVendorId);
            objSubConRfq.LoadRFQDefaults1(cmbRefCustEnqNo);
            General.Load_Combo(cmbProject, "Select Projects.Id,CONCAT(Projects.ProjectName,'-',Customer.CustName) as ProjectName from Projects,Customer " +
                    "Where Projects.CustId = Customer.CustId Order by ProjectName");
            General.Load_ComboBox_DispNValue("select  * from outsourcingindent Where ApprovedBy>0", cmbIndentNo, "IndentNo", "IndentId");


            //objPurRfq.LoadDrwItemCode(lstItemCode);            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            btnEditRow.Enabled = false;
            btnDeleteRow.Enabled = true;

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
            ClearFields();
            LoadDefaults();

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtRfqId.Text = General.Get_New_Id("SubConRFQ", "RfqId");
            txtRFQNo.Text = General.Get_New_Id("SubConRFQ", "RfqId");
            //txtQuotationNo.Text = General.Get_New_Id("Quote", "QuoteNo");
            cmbVendorId.Focus();
        }


        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    if (check_For_Duplication() == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "A Record with same No. already exist...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        cmbVendorId.Focus();
                    }
                    clsSubConRfq objSubConRfq = new clsSubConRfq();
                    clsVSubConRFq objVSubConRfq = new clsVSubConRFq();

                    objVSubConRfq.RfqId = Convert.ToInt32(txtRfqId.Text).ToString();
                    objVSubConRfq.RFQNo = Convert.ToInt32(txtRFQNo.Text).ToString();
                    objVSubConRfq.DtpRFQDate = dtpRFQDate.Value;
                    objVSubConRfq.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue);
                    if (cmbKindAttn.Text != "")
                        objVSubConRfq.KindAttn = cmbKindAttn.Text.Trim();
                    else
                        objVSubConRfq.KindAttn = "";

                    if (rdbMachiningProcess.Checked == true)
                        objVSubConRfq.SelectProcess = 1;
                    else if (rdbSpecialProcess.Checked == true)
                        objVSubConRfq.SelectProcess = 2;
                    else
                        objVSubConRfq.SelectProcess = 3;


                    objVSubConRfq.IndentId = Convert.ToInt32(cmbIndentNo.SelectedValue);
                    //objVSubConRfq.ProcID = Convert.ToInt32(cmbMainProcess.SelectedValue);
                    //bjVSubConRfq.SProcessId = Convert.ToInt32(cmbSpecialShortName.SelectedValue);
                    //objVSubConRfq.General = txtGeneral.Text.ToString();
                    objVSubConRfq.RefCustEnqNo = cmbRefCustEnqNo.Text;
                    objVSubConRfq.Rem = txtRem.Text.Trim();
                    objVSubConRfq.Terms = txtTerms.Text.Replace(Environment.NewLine, ",");
                    objVSubConRfq.CompanyId = Variabl.gCompanyId;
                    objVSubConRfq.ProjectId = Convert.ToInt32(cmbProject.SelectedValue);
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        objVSubConRfq.RfqId = txtRfqId.Text.Trim();
                        txtRfqId.Text = objVSubConRfq.RfqId.ToString();
                        //objVPurRfq.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue); ++++
                        //txtVendorId.Text = objVPurRfq.VendorId.ToString();+++

                        // getGvDetailsIntoTable();
                        SubConRFQGridDetails = General.Grid_to_Table(dGridDetails);
                        NoOfItems = SubConRFQGridDetails.Rows.Count;
                        if (objSubConRfq.SavePurRfq(objVSubConRfq, NoOfItems) == true)
                        {



                            objSubConRfq.SaveGridPurchFfq(SubConRFQGridDetails, (Convert.ToInt32(txtRfqId.Text).ToString()));

                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));

                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {

                    SubConRFQGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    SubConRFQGridDetails.Rows[i]["VendId"] = dGridDetails.Rows[i].Cells["VendorId"].Value;
                    SubConRFQGridDetails.Rows[i]["ItemCode"] = dGridDetails.Rows[i].Cells["ItemCode"].Value;
                    SubConRFQGridDetails.Rows[i]["UOM"] = dGridDetails.Rows[i].Cells["UOM"].Value;
                    SubConRFQGridDetails.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    SubConRFQGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    SubConRFQGridDetails.Rows[i]["ItemName"] = dGridDetails.Rows[i].Cells["ItemName"].Value;
                    SubConRFQGridDetails.Rows[i]["RfqId"] = dGridDetails.Rows[i].Cells["RfqId"].Value;
                    SubConRFQGridDetails.Rows[i]["ProcID"] = dGridDetails.Rows[i].Cells["ProcID"].Value;
                    SubConRFQGridDetails.Rows[i]["ProcName"] = dGridDetails.Rows[i].Cells["ProcName"].Value;
                    SubConRFQGridDetails.Rows[i]["SProcessid"] = dGridDetails.Rows[i].Cells["SProcessid"].Value;
                    SubConRFQGridDetails.Rows[i]["ProcessName"] = dGridDetails.Rows[i].Cells["ProcessName"].Value;
                    SubConRFQGridDetails.Rows[i]["SelectProcess"] = dGridDetails.Rows[i].Cells["SelectProcess"].Value;

                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public bool PageValid()
        {
            if (cmbVendorId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Vendor should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbVendorId.Focus();
                return false;
            }
            //else if (cmbRefCustEnqNo.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "CustomerRef Number should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    cmbVendorId.Focus();
            //    return false;
            //}
            else if (dGridDetails.RowCount == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please! Select the Items.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                return false;
            }
            //else if (General.GridChk_Dupl_Item(dGridDetails, "ItemId") == false)
            //{
            //    return false;
            //}
            else if (check_Duplicate_Item_and_Process()==false)
                return false;
            else
            {
                return true;
            }
        }

        private bool check_Duplicate_Item_and_Process()
        {
            for (int i = 0; i < dGridDetails.Rows.Count - 1; i++)
            {
                for (int j = i + 1; j < dGridDetails.Rows.Count; j++)
                {
                    if ((Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value) == Convert.ToInt32(dGridDetails.Rows[j].Cells["ItemId"].Value)) & (Convert.ToInt32(dGridDetails.Rows[i].Cells["SProcessid"].Value) == Convert.ToInt32(dGridDetails.Rows[j].Cells["SProcessid"].Value)))
                    //if ((Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value) == Convert.ToInt32(dGridDetails.Rows[j].Cells["ItemId"].Value)))
                    {
                        MessageBox.Show(Form.ActiveForm, "Duplication of Item Code and Process is not Allowed...!" + Environment.NewLine + "See Rows: " + Convert.ToInt32(i + 1) + " and  " + Convert.ToInt32(j + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        return false;
                    }
                }
            }
            return true;
        }
        private bool CheckNoDrumsGrid()
        {
            bool res = true;
            bool res1 = true;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["QuoteId"].Value != null)
                {
                    if (tGVRow.Cells["MOQ"].Value == null || tGVRow.Cells["MOQ"].Value.ToString() == "" || tGVRow.Cells["MOQ"].Value.ToString() == "0")
                    {
                        res = false;
                    }
                    //else if (tGVRow.Cells["Rate"].Value == null || tGVRow.Cells["Rate"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                    //{
                    //    res1 = false;
                    //}
                }
            }

            if (res == false)
            {
                MessageBox.Show(Form.ActiveForm, "MOQ should be more than zero.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (res1 == false)
            {
                MessageBox.Show(Form.ActiveForm, "Rate should be more than zero.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else
            {
                return true;
            }
        }


        public bool CheckblankRow()
        {
            bool res = false;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {

                if (tGVRow.Cells["ItemId"].Value.ToString() == "0" || tGVRow.Cells["MOQ"].Value.ToString() == "0" || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                {
                    res = true;
                }
            }
            return res;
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

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
        }

        private void ViewFunction()
        {
            try
            {

                clsSubConRfq objSubConRfq = new clsSubConRfq();
                clsVSubConRFq objVSubConRfq = new clsVSubConRFq();
                if ((objSubConRfq.CountSubConRfqDetails()) == true)
                {
                    Variabl.gViewForm = "frmSubConRFQ";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {

                        // string VendorName2;
                        txtRfqId.Text = Variabl.gViewValue;
                        objVSubConRfq = objSubConRfq.GetSubConRfq((Convert.ToInt32(txtRfqId.Text).ToString()));
                        if (objVSubConRfq.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Created By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVSubConRfq.CreatedBy + " ");
                            lblCreatedOn.Text = "Created On : " + objVSubConRfq.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVSubConRfq.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVSubConRfq.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVSubConRfq.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        txtRFQNo.Text = objVSubConRfq.RFQNo.ToString();
                        txtRfqId.Text = objVSubConRfq.RfqId.ToString();
                        dtpRFQDate.Value = Convert.ToDateTime(objVSubConRfq.DtpRFQDate);

                        if (objVSubConRfq.SelectProcess == 1)
                            rdbMachiningProcess.Checked = true;

                        else if (objVSubConRfq.SelectProcess == 2)
                            rdbSpecialProcess.Checked = true;

                        else if (objVSubConRfq.SelectProcess == 3)
                            rdbGeneralProcess.Checked = true;

                        //cmbVendorId.Text = General.Retrieve_Name("select VendName from Vendor where VendId=" + objVSubConRfq.VendorId + "");
                        cmbVendorId.SelectedValue = objVSubConRfq.VendorId;
                        cmbKindAttn.Text = objVSubConRfq.KindAttn;
                        cmbVendorId_SelectionChangeCommitted(null,null);
                        cmbRefCustEnqNo.SelectedValue = General.Retrieve_Id("Select RefEnquiryId from subconrfq where RfqId = " + txtRfqId.Text + "");
                        txtRem.Text = objVSubConRfq.Rem.ToString();
                        txtTerms.Text = objVSubConRfq.Terms.ToString().Replace(",", Environment.NewLine);
                        cmbProject.SelectedValue = objVSubConRfq.ProjectId;

                        cmbIndentNo.SelectedValue = objVSubConRfq.IndentId;
                        txtGeneral.Text = objVSubConRfq.General;
                        SubConRFQGridDetails = objSubConRfq.GetGridPurchRfq((Convert.ToInt32(txtRfqId.Text).ToString()));
                        dGridDetails.AutoGenerateColumns = false;
                        dGridDetails.DataSource = SubConRFQGridDetails;
                        
                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            string tPartNo = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                            DataTable table = new DataTable();
                            table = objSubConRfq.LoadDrwCodeDescriptionDetls(tPartNo, Convert.ToInt32(txtRfqId.Text));

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from item where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value + " ");

                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                                //if (General.Retrieve_Id("Select RefEnquiryId from SubConRFQ Where RFQId = " + txtRfqId.Text) > 0)
                                //    dGridDetails.Rows[i].Cells["RMSpec"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = (Select RawMaterialId from EnquiryItem Where ItemId =" + tPartNo + ")");
                                //else
                                //dGridDetails.Rows[i].Cells["RMSpec"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = (Select RawMaterialId from Item Where ItemId =" + tPartNo + ")");

                               

                                dGridDetails.Rows[i].Cells["SpecialProcess"].Value = General.Retrieve_Name("Select ProcessName from SpecialProcess Where SProcessid= " + SubConRFQGridDetails.Rows[i]["SProcessId"]);
                                dGridDetails.Rows[i].Cells["FTCode"].Value = General.Retrieve_Name("select CONCAT('FT-S-',LPAD(FTCode,6,0)) from SpecialProcess Where SProcessid=" + SubConRFQGridDetails.Rows[i]["SProcessId"]);
                                dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select AltUOM from SpecialProcess Where SProcessid= " + SubConRFQGridDetails.Rows[i]["SProcessId"]);
                                //dGridDetails.Rows[i].Cells["Process"].Value = General.Retrieve_Name("Select ProcName from Process Where ProcID =" + SubConRFQGridDetails.Rows[i]["ProcID"]);
                                //dGridDetails.Rows[i].Cells["SpecialProcess"].Value = General.Retrieve_Name("Select ProcessName from SpecialProcess Where SProcessid=" + dGridDetails.Rows[i].Cells["SpecialProcessId"].Value +")");
                                dGridDetails.Rows[i].Cells["Process"].Value = General.Retrieve_Name("Select ProcName from Process Where ProcID = (Select MainProcessId from SpecialProcess Where SProcessid=" + SubConRFQGridDetails.Rows[i]["SProcessId"] + ")");
                                dGridDetails.Rows[i].Cells["FTPartcode"].Value = General.Retrieve_Name("Select CompRefNo from item where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value + "");

                                if (objVSubConRfq.SelectProcess == 2)
                                {
                                    table = General.Get_DBRec_Details("select S.SProcessid,CONCAT(P.ProcName,':',S.ProcessName) As ProcessName,S.Instructions1,S.Instructions2 from specialprocess S,process P where   P.ProcID = S.MainProcessId and P.ProcessType = 0 and S.SProcessid = " + SubConRFQGridDetails.Rows[i]["SProcessId"] + "");
                                    //dRow["SProcessid"] = chfrmSubConRfqGridDetails.SProcessid;
                                    dGridDetails.Rows[i].Cells["SpecialProcess"].Value = table.Rows[0]["ProcessName"].ToString();
                                    dGridDetails.Rows[i].Cells["ProcessInstruction"].Value = table.Rows[0]["Instructions1"].ToString() + System.Environment.NewLine + table.Rows[0]["Instructions2"].ToString();
                                    dGridDetails.Columns["ProcessInstruction"].Visible = true;
                                }
                                else
                                {
                                    dGridDetails.Columns["ProcessInstruction"].Visible = false;
                                }


                                //cmbMainProcess.Text = dGridDetails.Rows[i].Cells["Process"].Value.ToString();
                                //cmbSpecialShortName.Text = dGridDetails.Rows[i].Cells["SpecialProcess"].Value.ToString();
                            }
                        }
                       
                        //FunAmount();

                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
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

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (btnEdit.Text == "&Edit")
            {
                funEdit();
            }
            else
            {
                funUpdate();
            }
        }

        private void funEdit()
        {
            btnAddRow.Enabled = true;
            btnEditRow.Enabled = true;
            btnDeleteRow.Enabled = true;
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsSubConRfq objSubConRfq = new clsSubConRfq();
                    clsVSubConRFq objVSubConRfq = new clsVSubConRFq();

                    objVSubConRfq.RfqId = txtRfqId.Text.ToString();
                    objVSubConRfq.RFQNo = Convert.ToInt32(txtRFQNo.Text).ToString();
                    objVSubConRfq.DtpRFQDate = dtpRFQDate.Value;
                    objVSubConRfq.RefCustEnqNo = (cmbRefCustEnqNo.Text).ToString();

                    objVSubConRfq.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue);
                    objVSubConRfq.Rem = txtRem.Text.Trim();

                    objVSubConRfq.Terms = txtTerms.Text.Replace(Environment.NewLine, ",");
                    if (cmbKindAttn.Text != "")
                        objVSubConRfq.KindAttn = cmbKindAttn.Text.Trim();
                    else
                        objVSubConRfq.KindAttn = "";

                    if (rdbMachiningProcess.Checked == true)
                        objVSubConRfq.SelectProcess = 1;
                    //else
                    //    objVSubConRfq.SelectProcess = 2;

                    if (rdbSpecialProcess.Checked == true)
                        objVSubConRfq.SelectProcess = 2;
                    //else
                    //    objVSubConRfq.SelectProcess = 1;

                    if (rdbGeneralProcess.Checked == true)
                        objVSubConRfq.SelectProcess = 3;
                    //else
                    //    objVSubConRfq.SelectProcess = 1;

                    //objVSubConRfq.ProcID = Convert.ToInt32(cmbMainProcess.SelectedValue);
                    //objVSubConRfq.SProcessId = Convert.ToInt32(cmbSpecialShortName.SelectedValue);
                   // objVSubConRfq.General = txtGeneral.Text.ToString();
                    objVSubConRfq.FinancialYear = Variabl.gFinacialyear;
                    objVSubConRfq.CompanyId = Variabl.gCompanyId;
                    objVSubConRfq.ModifiedBy = Variabl.gUserId;
                    objVSubConRfq.ProjectId = Convert.ToInt32(cmbProject.SelectedValue);


                    //  getGvDetailsIntoTable();
                    SubConRFQGridDetails = General.Grid_to_Table(dGridDetails);
                    NoOfItems = SubConRFQGridDetails.Rows.Count;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (objSubConRfq.UpdateSubConRfq(objVSubConRfq, NoOfItems) == true)
                        {
                            if (DeleteRow_flag == true)
                            {
                                General.Insert_Update_Delete("Delete from subconrfqsub where RfqId=" + txtRfqId.Text + "  and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                                General.Insert_Update_Delete("Delete from PurchaseRfqSpecialProces where EnquiryId=" + txtRfqId.Text + "  and ItemId = " + Variabl.gItemId);
                            }

                            General.Insert_Update_Delete("delete from subconrfqsub where RfqId = " + Convert.ToInt32(txtRfqId.Text) + "");

                            objSubConRfq.SaveGridPurchFfq(SubConRFQGridDetails, ((Convert.ToInt32(txtRfqId.Text).ToString())));

                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));

                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }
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
                //getGvDetailsIntoTable();

                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (res == DialogResult.Yes)
                {
                    clsSubConRfq objSubConRfq = new clsSubConRfq();
                    if (objSubConRfq.DeleteQuotation((Convert.ToInt32(txtRfqId.Text).ToString()), SubConRFQGridDetails) == true)
                    {

                        MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        funClear();
                    }

                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }
                }
            }


            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ClearFields();
            funClear();
        }

        private void funClear()
        {
            ClearFields();
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));
            ClearFields();


        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            
            clsSubConRfq objSubConRfq = new clsSubConRfq();
            clsVSubConRFq objVSubConRfq = new clsVSubConRFq();

            if (cmbVendorId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Vendor Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbVendorId.Focus();
            }
            if (cmbProject.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Project Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbProject.Focus();
            }
            //Variabl.gSubConRfqEnquiryId = Convert.ToInt32(txtRfqId.Text);
            Variabl.gVendId = Convert.ToInt32(cmbVendorId.SelectedValue);
            Variabl.gGridAddOrUpdate = true;
            Variabl.gPGridSlNo = dGridDetails.Rows.Count;
            Variabl.gVendId = Convert.ToInt32(cmbVendorId.SelectedValue);
            Variabl.gRFQId = Convert.ToInt32(cmbProject.SelectedValue);
            Variabl.gRefCustEnqNo = Convert.ToInt32(cmbRefCustEnqNo.SelectedValue);
            if (rdbMachiningProcess.Checked==true)
            {
                Variabl.gProcessId = 1;
            }
            if (rdbSpecialProcess.Checked == true)
            {
                Variabl.gProcessId = 2;
            }
            if (rdbGeneralProcess.Checked == true)
            {
                Variabl.gProcessId = 3;
            }
            //Variabl.gProcessId = objVSubConRfq.SelectProcess;
            chfrmSubConRfqGridDetails.cmbPartNo.Enabled = true;
            chfrmSubConRfqGridDetails.StartPosition = FormStartPosition.CenterParent;

            chfrmSubConRfqGridDetails.ShowDialog(this);


            if (chfrmSubConRfqGridDetails.ItemId > 0)
            {
                //Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));
            }
            if (Variabl.gAddNewRecord == true)
            {
                Variabl.gAddNewRecord = false;
                //chFrmSubConQuotation.ShowDialog(this);
                btnAddRow_Click(sender, e);

            }

        }

        protected internal void Add_Or_Update_Row_Grid(DataTable dGridTable)
        {
            clsVSubConRFq objVSubConRfq = new clsVSubConRFq();
            DataTable Table = null;
            // int n;
         

            if (Variabl.gRefCustEnqNo > 0)
            {
                Table = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemId = " + chfrmSubConRfqGridDetails.ItemId);
            }
            else
            {
                Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + chfrmSubConRfqGridDetails.ItemId);
            }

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

            DataColumnCollection columns = dGridTable.Columns;
            if (columns.Contains("ItemCode") == false)
            {
                dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("ItemName");

            }
            if (columns.Contains("Process") == false)
            {
                dGridTable.Columns.Add("Process");
                dGridTable.Columns.Add("SpecialProcess");

            }
            if (columns.Contains("VendorId") == false)
            {
                //dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("VendorId");

            }
            if (columns.Contains("RMSpec") == false)
            {
                //dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("RMSpec");

            }
            if (columns.Contains("FTCode") == false)
            {
                //dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("FTCode");

            }
            if (columns.Contains("FTPartcode") == false)
            {
                dGridTable.Columns.Add("FTPartcode");
            }

            if (columns.Contains("ForPartNo") == false)
            {
                dGridTable.Columns.Add("ForPartNo");
            }
            if (columns.Contains("ForPartId") == false)
            {
                dGridTable.Columns.Add("ForPartId");
            }

            dRow["SlNo"] = chfrmSubConRfqGridDetails.SLNO;
            dRow["ItemId"] = chfrmSubConRfqGridDetails.ItemId;
            dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            dRow["UOM"] = chfrmSubConRfqGridDetails.Uom;
            dRow["Qty"] = chfrmSubConRfqGridDetails.Qty;
            dRow["BatchQty"] = chfrmSubConRfqGridDetails.BatchQty;
            dRow["VendId"] = (Convert.ToInt32(cmbVendorId.SelectedValue).ToString());
            dRow["RfqId"] = txtRfqId.Text;
            //dRow["RMSpec"] = General.Retrieve_Name("Select ItemCode from Item Where ItemId = (select RawMaterialId from item where ItemId = " + chfrmSubConRfqGridDetails.ItemId +" ) ");

            dRow["ForPartNo"] = General.Retrieve_Name("Select ItemCode from item where ItemId = " + chfrmSubConRfqGridDetails.ForPartNoId + " ");
            dRow["ForPartId"] = chfrmSubConRfqGridDetails.ForPartNoId;

            //}

            dRow["FTPartcode"] = General.Retrieve_Name("Select CompRefNo from item where ItemId = " + chfrmSubConRfqGridDetails.ForPartNoId + " ");

            dRow["FTPartcode"] = Table.Rows[0]["CompRefNo"].ToString();
            //if (rdbMachiningProcess.Checked==true)
            //{
            //    dRow["SelectProcess"] = 1;
            //}
            //if(rdbSpecialProcess.Checked==true)
            //{
            //    dRow["SelectProcess"] = 2;
            //}
            //if (rdbGeneralProcess.Checked == true)
            //{
            //    dRow["SelectProcess"] = 3;
            //}

            //dRow["ProcID"] = General.Retrieve_Id("select ProcID from Process Where ProcID=" + cmbMainProcess.SelectedValue +" ");
            //dRow["Process"] = General.Retrieve_Name("select ProcName from Process Where ProcID=" + cmbMainProcess.SelectedValue);
            //dRow["SProcessid"] = General.Retrieve_Id("select SProcessid from Specialprocess Where SProcessid=" + cmbSpecialShortName.SelectedValue + " ");
            //dRow["SpecialProcess"] = General.Retrieve_Name("select ProcessName from SpecialProcess Where SProcessid=" + cmbSpecialShortName.SelectedValue);
            //dRow["SelectProcess"] = chfrmSubConRfqGridDetails.SelectProcess;

            if (rdbSpecialProcess.Checked == true)
            {
                Table = General.Get_DBRec_Details("select S.SProcessid,CONCAT(P.ProcName,':',S.ProcessName) As ProcessName,S.Instructions1,S.Instructions2 from specialprocess S,process P where   P.ProcID = S.MainProcessId and P.ProcessType = 0 and S.SProcessid = " + chfrmSubConRfqGridDetails.SProcessid + "");
                dRow["SProcessid"] = chfrmSubConRfqGridDetails.SProcessid;
                dRow["SpecialProcess"] = Table.Rows[0]["ProcessName"].ToString();
                dRow["ProcID"] = General.Retrieve_Id("select S.MainProcessId,P.ProcName from process P,specialprocess S where   S.MainProcessId = P.ProcID and  S.SProcessid = "+ chfrmSubConRfqGridDetails.SProcessid  +"");
                if (columns.Contains("ProcessInstruction") == false)
                {
                    dGridTable.Columns.Add("ProcessInstruction");
                }
                dRow["ProcessInstruction"] = Table.Rows[0]["Instructions1"].ToString() + System.Environment.NewLine + Table.Rows[0]["Instructions2"].ToString();
                dRow["SelectProcess"] = chfrmSubConRfqGridDetails.SelectProcess;
                dGridDetails.Columns["ProcessInstruction"].Visible = true;
            }
            else
            {

                dRow["ProcID"] = chfrmSubConRfqGridDetails.ProcID;
                dRow["Process"] = General.Retrieve_Name("select ProcName from Process Where ProcID=" + chfrmSubConRfqGridDetails.ProcID);
                dRow["SProcessid"] = chfrmSubConRfqGridDetails.SProcessid;
                dRow["SpecialProcess"] = General.Retrieve_Name("select ProcessName from SpecialProcess Where SProcessid=" + chfrmSubConRfqGridDetails.SProcessid);
                dRow["FTCode"] = General.Retrieve_Name("select CONCAT('FT-S-',LPAD(FTCode,6,0)) from SpecialProcess Where SProcessid=" + chfrmSubConRfqGridDetails.SProcessid);
                dRow["SelectProcess"] = chfrmSubConRfqGridDetails.SelectProcess;
                dGridDetails.Columns["ProcessInstruction"].Visible = false;
            }
            //dRow["FTCode"] = General.Retrieve_Name("select CONCAT('FT-S-',LPAD(FTCode,6,0)) from SpecialProcess Where SProcessid=" + chfrmSubConRfqGridDetails.SProcessid);
            dRow["FTCode"] = "FT-S-" + General.Retrieve_Id("Select FTCode from SpecialProcess Where SProcessid = " + chfrmSubConRfqGridDetails.SProcessid).ToString("000000");

            //if (columns.Contains("Amount") == false)
            //{
            //    dGridTable.Columns.Add("Amount");
            //}
            //dRow["Amount"] = chfrmSubConRfqGridDetails.Amount;


            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetails.DataSource = dGridTable;
        }

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            clsSubConRfq objSubConRfq = new clsSubConRfq();
            clsVSubConRFq objVSubConRfq = new clsVSubConRFq();

            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gVendId = (Convert.ToInt32(cmbVendorId.SelectedValue));
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gPGridRowItemId = dGridDetails.CurrentRow.Index;
            //Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();
            Variabl.gPGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            Variabl.gPGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
            Variabl.gPGridQty = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value.ToString());
            Variabl.gRFQId = Convert.ToInt32(cmbProject.SelectedValue);
            Variabl.gIndentId = Convert.ToInt32(cmbIndentNo.SelectedValue);
            chfrmSubConRfqGridDetails.BatchQty = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BatchQty"].Value.ToString());
            Variabl.gpGridUom = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value.ToString());
            Variabl.gPRfqId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RfqId"].Value.ToString());
            Variabl.gForPartNoId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ForPartId"].Value.ToString());
            //chfrmSubConRfqGridDetails.SelectProcess = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SelectProcess"].Value.ToString());
            chfrmSubConRfqGridDetails.cmbPartNo.Enabled = true;
            chfrmSubConRfqGridDetails.CmbItemName.Enabled = false;
            chfrmSubConRfqGridDetails.cmbUOM.Enabled = false;
            chfrmSubConRfqGridDetails.txtQty.Enabled = true;

            if (rdbMachiningProcess.Checked == true)
            {
                Variabl.gProcessId = 1;
            }
            if (rdbSpecialProcess.Checked == true)
            {
                Variabl.gProcessId = 2;
            }
            if (rdbGeneralProcess.Checked == true)
            {
                Variabl.gProcessId = 3;
            }

            chfrmSubConRfqGridDetails.StartPosition = FormStartPosition.CenterParent;
            chfrmSubConRfqGridDetails.ShowDialog(this);

            if (chfrmSubConRfqGridDetails.ItemId > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                //Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    string tPartNo = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                    DataTable table = new DataTable();
                    table = objSubConRfq.LoadDrwCodeDescriptionDetls(tPartNo, Convert.ToInt32(txtRfqId.Text));

                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                        dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                        dGridDetails.Rows[i].Cells["Process"].Value = General.Retrieve_Name("select ProcName from Process where ProcID=" + SubConRFQGridDetails.Rows[i]["ProcID"] + "");
                        dGridDetails.Rows[i].Cells["SpecialProcess"].Value = General.Retrieve_Name("select ProcessName from SpecialProcess where SProcessid=" + SubConRFQGridDetails.Rows[i]["SProcessid"] + "");
                        dGridDetails.Rows[i].Cells["FTPartcode"].Value = General.Retrieve_Name("Select CompRefNo from item where ItemId = " + SubConRFQGridDetails.Rows[i]["ForPartId"] + "");
                        //dGridDetails.Rows[i].Cells["RMSpec"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = (Select RawMaterialId from Item Where ItemId =" + tPartNo + ")");
                        //dGridDetails.Rows[i].Cells["FTCode"].Value = General.Retrieve_Name("select CONCAT('FT-S-',LPAD(FTCode,6,0)) from SpecialProcess Where SProcessid=" + SubConRFQGridDetails.Rows[i]["SProcessId"] + "");
                        dGridDetails.Rows[i].Cells["FTCode"].Value = General.Retrieve_Name("select CONCAT('FT-S-',LPAD(FTCode,6,0)) from SpecialProcess Where SProcessid=" + SubConRFQGridDetails.Rows[i]["SProcessid"] + "");

                    }
                }
            }
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            //clsPurchaseRfq objPurRfq = new clsPurchaseRfq();


            // return table;



            Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();

            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {

                //General.Insert_Update_Delete("Delete from purchaserfqsub where RfqId="+ txtRfqId.Text +"  and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                //General.Insert_Update_Delete("Delete from PurchaseRfqSpecialProces where RfqId=" + txtRfqId.Text + "  and ItemId = " + Variabl.gItemId ) ;

                if (dGridDetails.CurrentRow.Index > -1)
                {
                    DeleteRowUpdate((DataTable)dGridDetails.DataSource);
                    DeleteRow_flag = true;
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


        private bool check_For_Duplication()
        {
            string strQuery;

            int CurrentYear1 = 0;
            int CurrentYear2 = 0;

            CurrentYear1 = General.get_FinYear(dtpRFQDate.Value);
            CurrentYear2 = CurrentYear1 + 1;
            //DONE FOR AUTO NO For EVERY YEAR
            strQuery = "select * SubConRFQ where RfqNo='" + (txtRFQNo.Text).Replace("'", "''") + "' and RfqDateDateT between '4/1/" + CurrentYear1.ToString() + "' and '3/31/" + CurrentYear2.ToString() + " 23:59' and RfqId <>" + (txtRFQNo.Text);

            //DONE FOR CONTINUOUS No. EVERY YEAR
            strQuery = "select * from SubConRFQ where RfqNo='" + (txtRFQNo.Text).Replace("'", "''") + "' and RfqId <>" + (txtRFQNo.Text);

            if (General.Chk_Rec_Exist(strQuery) == true)
                return true;
            else
                return false;

        }

        private void cmbVendorId_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Variabl.gVendId = Convert.ToInt32(cmbVendorId.SelectedValue);
            clsSubConRfq objSubConRfq = new clsSubConRfq();
            objSubConRfq.LoadKindAttnDefaults(cmbKindAttn);

            if (Convert.ToInt32(cmbVendorId.SelectedValue) > 0)
            {

               // General.Load_ComboBox_DispNValue("select EnquiryId,EnquiryNo from enquirysales Where EnquiryId =" + cmbVendorId.SelectedValue, cmbRefCustEnqNo, "EnquiryNo", "EnquiryId");
                cmbKindAttn.Text = General.Retrieve_Name("Select Contact from vendor where VendId=" + cmbVendorId.SelectedValue + " ");
                //cmbVendorId.SelectedIndex = 0;
            }

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            int MaxRows;
            int CurrSheet = 1;
            double calc_no_of_sheets, dblTotalDCQty;
            int X;
            int rc;
            int a;
            int i;
            string tmp, strtempUnit;
            dblTotalDCQty = 0;
            if (dGridDetails.Rows.Count > 0)
            {
                if (General.Chk_Rec_Exist("Select * from Misc") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

                Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\SubConRFQ.xlt";
                //string workbookPath = "Z:\\ERP Templates\\SubConRFQ.xlt";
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
                    a = 35;
                    MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='PurchaseRFQ'");

                    // Print Company Address
                    worksheet.Cells[3, 1] = General.Retrieve_Name("Select PrintHead from Misc");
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
                    worksheet.Cells[18, 4] = cmbVendorId.Text;
                    temp = General.Retrieve_Name("select VendAddr from Vendor where VendName='" + General.ReplStr(cmbVendorId.Text, "'", "''") + "'");
                    arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    AddLineNo = 19;
                    Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 4] = arr[i];
                    }
                    // Endof Print Customer Addresss







                    DataTable Table = General.Get_DBRec_Details("Select * from Misc");
                    if (Table.Rows.Count != 0)
                    {
                        if (Table.Rows[0]["MyGSTRegNo"].ToString() != "")
                        {
                            worksheet.Cells[11, 1] = "GSTIN : " + Table.Rows[0]["MyGSTRegNo"].ToString();
                            if (Table.Rows[0]["MyPANNo"].ToString() != "")
                            {
                                worksheet.Cells[11, 1] = "GSTIN : " + Table.Rows[0]["MyGSTRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString();
                                if (Table.Rows[0]["MyCSTNo"].ToString() != "")
                                    worksheet.Cells[11, 1] = "GSTIN : " + Table.Rows[0]["MyGSTRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString() + " CST : " + Table.Rows[0]["MyCSTNo"].ToString();
                            }
                        }
                    }


                    Table = General.Get_DBRec_Details("select CSTno,LSTno, GSTNo from Vendor where VendName = '" + General.ReplStr(cmbVendorId.Text, "'", "''") + "'");
                    if (Table.Rows[0]["GSTNo"].ToString() != "")
                    {
                        worksheet.Cells[24, 4] = "GSTTIN : " + Table.Rows[0]["GSTNo"].ToString();
                        if (Table.Rows[0]["CSTno"].ToString() != "")
                        {
                            worksheet.Cells[24, 4] = "GSTTIN : " + Table.Rows[0]["GSTNo"].ToString() + " CST No : " + Table.Rows[0]["CSTno"].ToString();
                        }
                    }

                    worksheet.Cells[97, 10] = "For" + " " + Variabl.gCompanyName;
                    worksheet.Cells[23, 4] = "Vendor Code: " + General.Retrieve_Name("SELECT Vendcode FROM Vendor WHERE VendName='" + General.ReplStr(cmbVendorId.Text, "'", "''") + "'");
                    worksheet.Cells[18, 11] = txtRFQNo.Text;
                    worksheet.Cells[19, 11] = dtpRFQDate.Value;
                    //worksheet.Cells[15, 8] = CmbTransport.Text;
                    //worksheet.Cells[16, 8] = cmbVehicleno.Text;

                    //int RFQType = General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQNo='" + cmbVendorId.Text + "'");
                    //if (RFQType == 1)
                    //{
                    //    worksheet.Cells[34, 6] = "RM Specification";
                    //    worksheet.Cells[34, 10] = "RM Size";
                    //}
                    //else if (RFQType == 2)
                    //{
                    //    worksheet.Cells[34, 6] = "Gauge Description";
                    //    worksheet.Cells[34, 10] = "Gauge Size";
                    //}


                    //Have to write Remove_setBrackets_N_duplicates(txtDcNo.Text) function
                    string tmp2, tmp3, tmp4, tmp5;
                    char sep;
                    sep = Convert.ToChar(Keys.Return);
                    tmp = txtRem.Text;


                    if (tmp.Length > 2)
                    {
                        worksheet.Cells[76, 1] = General.Str_Split_Using_Separator(tmp, sep, 0);
                        tmp2 = General.Str_Split_Using_Separator(tmp, sep, 1);

                        if (tmp2.Length > 2)
                        {
                            worksheet.Cells[77, 1] = tmp2.Substring(1);
                            worksheet.Cells[78, 1] = tmp2.Substring(2);
                            worksheet.Cells[79, 1] = tmp2.Substring(3);

                        }

                    }

                    if (dGridDetails.Rows.Count > MaxRows + 1)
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
                            worksheet.Cells[103, 1] = "Page " + X + " of " + CurrSheet;

                        }

                    }
                    else
                    {
                        worksheet.Cells[103, 1] = "";
                    }

                    rc = 0;
                    CurrSheet = 1;
                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                    worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);

                    for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
                    {
                        if (X > 0)
                        {
                            worksheet.Range[worksheet.Cells[rc + a, 1], worksheet.Cells[rc + a, 1]].EntireRow.Hidden = false;
                        }

                        worksheet.Cells[rc + a, 1] = dGridDetails.Rows[X].Cells["SlNo"].Value.ToString();
                        worksheet.Cells[rc + a, 4] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + "\r\n" + "Part Rev:" + General.Retrieve_Name("Select PartRevisionNo from EnquiryItem where ItemCode='" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString().Replace("'", "''") + "'");
                        worksheet.Cells[rc + a, 5] = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
                        worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["RMSpec"].Value.ToString();
                        worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["Process"].Value.ToString();
                        worksheet.Cells[rc + a, 8] = dGridDetails.Rows[X].Cells["SpecialProcess"].Value.ToString();
                        //strtempUnit = General.Retrieve_Name("select UOM from SpecialProcess where ProcessName='" + dGridDetails.Rows[X].Cells["SpecialProcess"].Value.ToString().Replace("'", "''") + "'");  //(Trim(msflex.TextMatrix(X, 1)), "'", "''") & "'");
                        worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["UOM"].Value.ToString();

                        if (General.Retrieve_Boolean("Select ProcessType from Process Where ProcName = '" + dGridDetails.Rows[X].Cells["Process"].Value.ToString() + "'") == true) //Machining Process
                        {
                            worksheet.Cells[34, 7] = "Process Sequence";
                            worksheet.Cells[34, 8] = "RM Size";
                            worksheet.Cells[rc + a, 8] = General.Retrieve_Name("Select CONCAT(RMSizeToBeProcured_L,'X',RMSizeToBeProcured_W,'X',RMSizeToBeProcured_T) from EnquirySalesSub Where " +
                                        "ItemId=" + dGridDetails.Rows[X].Cells["ItemId"].Value.ToString() + " and AssemblyId = " + dGridDetails.Rows[X].Cells["AssemblyId"].Value.ToString() + " and EnquiryId = " + cmbRefCustEnqNo.SelectedValue);
                            worksheet.Cells[34, 10] = "Unit";
                        }


                        int EnquiryId, EnquiryItemId, EnquiryAssyId;
                        EnquiryId = Convert.ToInt16(cmbRefCustEnqNo.SelectedValue);
                        EnquiryItemId = Convert.ToInt16(dGridDetails.Rows[X].Cells["ItemId"].Value);
                        EnquiryAssyId = General.Retrieve_Id("Select AssemblyId from SubConRFQSub Where RFQId = " + txtRfqId.Text + " and SlNo= " + dGridDetails.Rows[X].Cells["SlNo"].Value.ToString());
                        double FirstYearForecast, SecondYearForecast, ThirdYearForecast;
                        FirstYearForecast = General.Retrieve_Double("Select FirstYearForecast from EnquirySalesSub Where EnquiryId = " + EnquiryId + " and ItemId=" + EnquiryItemId + " and AssemblyId = " + EnquiryAssyId);
                        SecondYearForecast = General.Retrieve_Double("Select SecondYearForecast from EnquirySalesSub Where EnquiryId = " + EnquiryId + " and ItemId=" + EnquiryItemId + " and AssemblyId = " + EnquiryAssyId);
                        ThirdYearForecast = General.Retrieve_Double("Select ThirdYearForecast from EnquirySalesSub Where EnquiryId = " + EnquiryId + " and ItemId=" + EnquiryItemId + " and AssemblyId = " + EnquiryAssyId);


                        //if (FirstYearForecast > 0 & SecondYearForecast > 0 & ThirdYearForecast > 0)
                        //    worksheet.Cells[rc + a, 13] = (FirstYearForecast + SecondYearForecast + ThirdYearForecast) / 3;
                        //else if (FirstYearForecast > 0 & SecondYearForecast > 0)
                        //    worksheet.Cells[rc + a, 13] = (FirstYearForecast + SecondYearForecast) / 2;
                        //else
                        //    worksheet.Cells[rc + a, 13] = FirstYearForecast;

                        string UOM = General.Retrieve_Name("Select UOM from SpecialProcess Where SProcessid =" + dGridDetails.Rows[X].Cells["SProcessId"].Value.ToString());
                        double UnitConvert = General.Retrieve_Double("Select UnitConvert from SpecialProcess Where SProcessid =" + dGridDetails.Rows[X].Cells["SProcessId"].Value.ToString());
                        double Qty = Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value);

                        if (UOM != dGridDetails.Rows[X].Cells["UOM"].Value.ToString())
                            worksheet.Cells[rc + a, 13] = Qty + "\r\n" + "(" + Qty * UnitConvert + " " + UOM + ")";
                        else
                            worksheet.Cells[rc + a, 13] = Qty;

                        worksheet.Cells[rc + a, 16] = Convert.ToDouble(dGridDetails.Rows[X].Cells["BatchQty"].Value).ToString("0.00");
                        //worksheet.Cells[rc + a, 15] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value).ToString("0.00");
                        //dblTotalDCQty = dblTotalDCQty + Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value);

                        rc = rc + 1;

                        if (rc == MaxRows)
                        {
                            rc = 0;
                            CurrSheet = CurrSheet + 1;

                            if (CurrSheet <= excelSheets.Count)
                            {

                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                                worksheet.Cells[rc + a - 1, 5] = "Bal. b/f ";//.activesheet.cells(rc + a - 1, 6).Value = "Bal. b/f "
                                //worksheet.Cells[75, 15] = dblTotalDCQty + " " + strtempUnit;//.activesheet.cells(rc + a - 1, 7).Value = dblTotalDCQty & " " & strtempUnit
                            }

                        }
                        else
                        {
                            //worksheet.Cells[75, 15] = dblTotalDCQty + " " + strtempUnit;
                        }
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
                                //worksheet.Cells[75, 1] = "Page " + i + " of " + excelSheets.Count;
                                m = m + 1;
                            }
                            k = k + sheets;
                        }
                    }
                    //    'End of code for generating different copies for original, duplicate... etc in same work book 'Jagannath
                    excelWorkbook.Sheets.Select();
                    excelWorkbook.PrintPreview();
                    //worksheet.PrintPreview();
                    excelWorkbook = null;
                    app = null;
                    this.Cursor = Cursors.Default;

                } //end try
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {

                }


            }
            else
            {
                //dGridDetails.Controls.Remove(this.txtItemCode);
            }
        }

        private void rdbSpecialProcess_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbSpecialProcess.Checked == true)
            {
                //cmbMainProcess.Visible = true;
                //label18.Visible = true;
                //General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=0 Order by ProcName");
                //General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=0 order by ProcessName");

                General.Load_Combo(cmbVendorId, "Select Distinct V.VendId,V.VendName from Vendor V, VendorProcessDetails VP, SpecialProcess SP Where V.VendId=VP.VendorId and VP.ProcessId = SP.SProcessid and SP.ProcessType=0");

            }
        }

        private void rdbMachiningProcess_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbMachiningProcess.Checked == true)
            {
                //cmbMainProcess.Visible = true;
                //label18.Visible = true;
                //General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=1 Order by ProcName");
                //General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=1 order by ProcessName");
                General.Load_Combo(cmbVendorId, "Select Distinct V.VendId,V.VendName from Vendor V, VendorProcessDetails VP, SpecialProcess SP Where V.VendId=VP.VendorId and VP.ProcessId = SP.SProcessid and SP.ProcessType=1");
            }
        }

        private void rdbSpecialProcess_Click(object sender, EventArgs e)
        {
            if (rdbMachiningProcess.Checked == false & rdbSpecialProcess.Checked == false & rdbGeneralProcess.Checked==false)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Process Type!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                rdbSpecialProcess.Focus();
                return;
            }
        }

        private void rdbMachiningProcess_Click(object sender, EventArgs e)
        {
            if (rdbMachiningProcess.Checked == false & rdbSpecialProcess.Checked == false & rdbGeneralProcess.Checked == false)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Process Type!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                rdbMachiningProcess.Focus();
                return;
            }
        }

        private void rdbGeneralProcess_Click(object sender, EventArgs e)
        {
            if (rdbMachiningProcess.Checked == false & rdbSpecialProcess.Checked == false & rdbGeneralProcess.Checked == false)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Process Type!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                rdbGeneralProcess.Focus();
                return;
            }

        }

        private void rdbGeneralProcess_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbGeneralProcess.Checked == true)
            {
                General.Load_Combo(cmbVendorId, "Select Distinct V.VendId,V.VendName from Vendor V, VendorProcessDetails VP, SpecialProcess SP Where V.VendId=VP.VendorId and VP.ProcessId = SP.SProcessid and SP.ProcessType=2");
            }
        }

        private void cmbIndentNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbIndentNo.SelectedValue) > 0)
            {
                //lblDepartment.Text = "Department: " + General.Retrieve_Name("Select D.DeptName from Department D,outsourcingindent PI Where PI.Department = D.Id and PI.IndentId = " + cmbIndentNo.SelectedValue);
                General.Load_Combo(cmbRefCustEnqNo, "select E.EnquiryId,E.EnquiryNo from outsourcingindent P,projects J,enquirysales E where P.ProjectId = J.Id and J.CustId = E.CustId and P.IndentId = " + cmbIndentNo.SelectedValue + "");
                txtRem.Text = General.Retrieve_Name("select Remarks from outsourcingindent where IndentId = " + cmbIndentNo.SelectedValue + "");

                //Load items to Grid from PurchaseIndent
                //General.Get_DBRec_BindGrid(dGridDetails, "Select IndentId,ItemId,(Select ForPartId from PurchaseIndent Where IndentId = " + cmbIndentNo.SelectedValue + " ) as ForPartId, QtyToBeProcured as Qty, QtyToBeProcured as IndentQty,ToolType from PurchaseIndentSub Where IndentId = " + cmbIndentNo.SelectedValue);

                //ForpartNoId  changed from purchaseindent tabel to  purchaseindentsub tabel on 23/6/2021
                General.Get_DBRec_BindGrid(dGridDetails, "Select IndentId,ItemId, QtyToBeProcured as Qty, QtyToBeProcured as IndentQty,ToolType,ForPartNoId as ForPartId,RMId as RMId,Remarks as Remarks,SProcessId,ProcId,QtyToBeProcured as BatchQty from outsourcingindentsub Where IndentId = " + cmbIndentNo.SelectedValue);
                for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                {
                    
                    dGridDetails.Rows[i].Cells["SlNo"].Value = (i + 1).ToString();
                    dGridDetails.Rows[i].Cells["RFQId"].Value = txtRfqId.Text;
                    dGridDetails.Rows[i].Cells["VendId"].Value = cmbVendorId.SelectedValue;
                    //dGridDetails.Rows[i].Cells["VendId"].Value = dGridDetails.Rows[i].Cells["SProcessId"].Value;
                    //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = "0";
                    //dGridDetails.Rows[i].Cells["RefEnquiryAssyId"].Value = "0";
                    dGridDetails.Rows[i].Cells["SpecialProcess"].Value = General.Retrieve_Name("Select ProcessName from SpecialProcess Where SProcessid= " + dGridDetails.Rows[i].Cells["SProcessId"].Value);
                    dGridDetails.Rows[i].Cells["Process"].Value = General.Retrieve_Name("Select ProcName from Process Where ProcID = (Select MainProcessId from SpecialProcess Where SProcessid=" + dGridDetails.Rows[i].Cells["SProcessId"].Value + ")");

                    //ForpartNoId  changed from purchaseindent tabel to  purchaseindentsub tabel on 23/6/2021

                    dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from item where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value + " ");
                    //DataTable tAble = new DataTable();
                    //tAble = General.Get_DBRec_Details("Select ForPartNoId from outsourcingindentsub Where IndentId = " + cmbIndentNo.SelectedValue + " and ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value + "  ");


                    //foreach (DataRow dRow in tAble.Rows)
                    //{
                    //    if (tAble.Rows.Count > 0)
                    //    {
                    //        dGridDetails.Rows[i].Cells["ForPartNoId"].Value = tAble.Rows[0]["ForPartNoId"].ToString();
                    //        dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from item where ItemId = " + tAble.Rows[0]["ForPartNoId"].ToString() + " ");
                    //    }
                    //}

                    //if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0" & General.Retrieve_Boolean("Select MarketPurchase from outsourcingindent Where IndentId = " + cmbIndentNo.SelectedValue + "") == false)
                    //    dGridDetails.Rows[i].Cells["RefEnquiryItemCode"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value + " ");
                    //else
                    //    dGridDetails.Rows[i].Cells["RefEnquiryItemCode"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                    dGridDetails.Rows[i].Cells["FTPartcode"].Value = General.Retrieve_Name("Select CompRefNo from item where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value + "");
                    //dGridDetails.Rows[i].Cells["RMSpec"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = (select RawMaterialId from Item where ItemId = " + tAble.Rows[0]["RMId"].ToString() + ")");
                    dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-S-" + General.Retrieve_Id("Select FTCode from SpecialProcess Where SProcessid =  " + dGridDetails.Rows[i].Cells["SProcessId"].Value).ToString("000000");
                    dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    dGridDetails.Rows[i].Cells["SelectProcess"].Value = General.Retrieve_Id("select SelectProcess from outsourcingindent where IndentId = " + cmbIndentNo.SelectedValue + " ");


                }
                Set_Grid_State();
            }
        }
        private void Set_Grid_State()
        {
            dGridDetails.ReadOnly = false;
            for (int j = 0; j <= dGridDetails.Columns.Count - 1; j++)
            {
                //dGridDetails.Columns["Selected"].ReadOnly = false;
                if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Qty"].Index)
                    dGridDetails.Columns[j].ReadOnly = false;
                else
                    dGridDetails.Columns[j].ReadOnly = true;
            }
        }
    }    
}


