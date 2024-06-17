using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using MySql.Data.MySqlClient;
using System.Text;
using System.Windows.Forms;

using Excel = Microsoft.Office.Interop.Excel;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using MySql.Data.MySqlClient;

namespace eTrans.Forms
{
    public partial class frmPurchaseSCN : Form
    {
        public frmPurchaseSCN()
        {
            InitializeComponent();
        }


        DataTable PurchaseSCNTable = new DataTable();
        int User_Value = 0;
        int Screen_Id = 0;
        //int NoOfItems = 0;
        //bool InvCancl = false;
        //bool IsRoundoff = false;
       // bool PO = false;
        bool DeleteRow_flag = false;
        bool new_flag = false;
        int SourceStoreId = 0;
        private const int _blinkFrequency = 250;
        private const int _maxNumberOfBlinks = 1000;
       // private int _blinkCount = 0;
        private DataTable PurchaseSCNGridDetails = new DataTable();

        FrmPurchaseSCNGridDetails chFrmPurchaseSCNGridDetails = new FrmPurchaseSCNGridDetails();


        private enum Enum_SetFormState
        {
            eReset = 0,
            eAdd = 1,
            eSave = 2,
            eEdit = 3,
            eUpdate = 4,
            eBrows = 5,
            eLoad = 6,
            eDelete = 7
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
                    //btnCreditNote.Visible = false;
                    //lnklblRejRework.Visible = false;
                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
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
                    groupBox1.Enabled = false;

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
                    groupBox1.Enabled = false;

                    break;
            }
        }

        private void frmPurchaseSCN_Load(object sender, EventArgs e)
        {
            new_flag = false;
            User_Value = General.Retrieve_Id("select mnuPurchaseStoreCreditNote from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmPurchaseSCN'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            ClearFields();
            LoadDefaults();


            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
        }
        public void LoadDefaults()
        {

            cmbSelectPurchaceGRNNo.SelectedIndex = -1;
           
            txtVendor.Text = "";
            txtDCNo.Text = "";
            cmbEmpId.Text = "";
            txtEmpName.Text = "";
            txtRemarks.Text = "";
            
            //cmbIssueFromStore.SelectedValue = 3;

            cmbSelectPurchaceGRNNo.Text = "";
            clsPurchaseSCN objPurchaseSCN = new clsPurchaseSCN();
            objPurchaseSCN.LoadComboDefaults(cmbSelectPurchaceGRNNo, cmbEmpId, cmbAddToStore);

            
            //General.Load_Combo(cmbIssueFromStore, "Select Id,StoreName from Stores where Id = 3 ");
            //cmbIssueFromStore.SelectedValue = 3;

            //cmbAddToStore.SelectedValue = 3;
            cmbIssueFromStore.SelectedValue = 1;
            cmbAddToStore.SelectedValue = 4;

        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);

                //PurchaseSCN = General.Clear_Grid("PuchaseSub", "InvId");   
                clsPurchaseSCN objPurchaseSCN = new clsPurchaseSCN();
                PurchaseSCNGridDetails = General.Clear_Grid("PurchaseSub", "InvId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = PurchaseSCNGridDetails; 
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
            new_flag = true;
            ClearFields();
            LoadDefaults();
            txtSCNPurchaseId.Text = General.Get_New_Id("purchasescn", "SCNPurchaseId");


            //txtStoreCreditNoteNo.Text = General.Get_New_Id("purchasescn", "SCNPurchaseId");

            if (General.Retrieve_Id("select SCNPurchaseId from purchasescn where SCNPurchaseDate between '" + General.get_FinYear(dtpStoreCreditDate.Value) + "/4/1' and '" + (General.get_FinYear(dtpStoreCreditDate.Value) + 1) + "/3/31 23:59'").ToString() == "0")
            {
                txtStoreCreditNoteNo.Text = "1";
            }
            else
            {
                txtStoreCreditNoteNo.Text = (Convert.ToInt32(General.Retrieve_Name("select PurchSCNNo from purchasescn where SCNPurchaseId = (select max(SCNPurchaseId) from purchasescn where SCNPurchaseDate between '" + General.get_FinYear(dtpStoreCreditDate.Value) + "/1/4' and '" + (General.get_FinYear(dtpStoreCreditDate.Value) + 1) + "/3/31 23:59')")) + 1).ToString();
            }

            cmbEmpId.SelectedValue = General.Retrieve_Id("select S.EmpId from staff S,user U where S.EmpId = U.EmpId and  U.UserId = " + Variabl.gUserId + " ");
            txtEmpName.Text = General.Retrieve_Name("Select EmpName from Staff where EmpId = " + Convert.ToInt32(cmbEmpId.SelectedValue) + " ");

            txtPrefix.Text = General.GetPfx_FrmMaster("Misc", "PrefixPO");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
          
        }

       

        //public void  Delete_Details_DcInvId_from_DB()
        //{
        //    General.Insert_Update_Delete("delete from PurchaseSub where SCNPurchaseId=" + txtSCNPurchaseId.Text);
        //}
        private void funSave()
        {
            try
            {

                //if chk_for_modification() = true Then
                if (isvalid() == true)
                {

                    clsVPurchaseSCN objVPurchaseSCN = new clsVPurchaseSCN();
                    clsPurchaseSCN objPurchaseSCN = new clsPurchaseSCN();
                    int NoOfItems;

                    objVPurchaseSCN.SCNPurchaseId = Convert.ToInt32(txtSCNPurchaseId.Text);
                    objVPurchaseSCN.GRNNo = Convert.ToInt32(cmbSelectPurchaceGRNNo.SelectedValue);
                    objVPurchaseSCN.GRNDate = dtpGRNDate.Value;
                    objVPurchaseSCN.Vendor = txtVendor.Text.Trim();
                    objVPurchaseSCN.DCNo = txtDCNo.Text.Trim();
                    objVPurchaseSCN.IssueFromStore = 3;
                    objVPurchaseSCN.StoreCreditNo = Convert.ToInt32(txtStoreCreditNoteNo.Text);
                    objVPurchaseSCN.Prefix = txtPrefix.Text.Trim();
                    objVPurchaseSCN.StoreCreditDate = dtpStoreCreditDate.Value;
                    objVPurchaseSCN.DCDate = dtpDCDate.Value;
                    objVPurchaseSCN.AddToStore = Convert.ToInt32(cmbAddToStore.SelectedValue);
                    objVPurchaseSCN.EmpId = Convert.ToInt32(cmbEmpId.SelectedValue);
                    objVPurchaseSCN.Remarks = txtRemarks.Text.Trim();
                    objVPurchaseSCN.CompanyId = Variabl.gCompanyId;
                    objVPurchaseSCN.CreatedBy = Variabl.gUserId;
                    objVPurchaseSCN.ModifiedBy = Variabl.gUserId;
                    objVPurchaseSCN.PurchSCNNo = (txtStoreCreditNoteNo.Text);

                    if (chkRetrackRej_ReW.Checked == true)
                        objVPurchaseSCN.TrackRej_Rew = true;
                    else
                        objVPurchaseSCN.TrackRej_Rew = false;

                    DataTable tabl = General.Grid_to_Table(dGridDetails);

                    DialogResult res;
                    if (btnAdd.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        //objVPurchaseSCN.SCNPurchaseId = Convert.ToInt32(txtSCNPurchaseId.Text.Trim());
                        //PurchaseSCNTable = objPurchaseSCN.GetGridSCN(txtSCNPurchaseId.Text.Trim());
                        NoOfItems = PurchaseSCNTable.Rows.Count;
                        if (objPurchaseSCN.SaveSalesEnquiry(objVPurchaseSCN, NoOfItems, btnAdd) == true)
                        {
                            string str_PO = General.Retrieve_Name("Select PONo from Purchase where InvId =" + Convert.ToInt32(cmbSelectPurchaceGRNNo.SelectedValue));
                            int l_poid = General.Retrieve_Id("Select POId from PurchPo where  PONo='" + str_PO + "'");//IsOpenPO=0 and
                            if (DeleteRow_flag == true)
                            {
                                General.Insert_Update_Delete("Delete from PurchaseSub where SCNPurchaseId=" + txtSCNPurchaseId.Text + "  and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                            }                               
                                if (l_poid != 0 && chkRetrackRej_ReW.Checked == true)
                                {
                                    //checking for the record whether there are Rejected Qty in this Record
                                    //if rejected qty is there in this record then we have to take care the
                                    //update Delete and Update with PurchPO
                                    double s_Curr_Tot_RejQty = 0;
                                    for (int i = 0; i < dGridDetails.Rows.Count; i++)
                                    {
                                        s_Curr_Tot_RejQty = s_Curr_Tot_RejQty + Convert.ToDouble(dGridDetails.Rows[i].Cells["QtyRej"].Value);
                                    }
                                    double s_Prev_Tot_RejQty = 0;
                                    s_Prev_Tot_RejQty = General.Retrieve_Double("Select sum(rejqty+RewQty) from PurchaseSub where InvId=" + Convert.ToInt32(cmbSelectPurchaceGRNNo.SelectedValue) + "");
                                    if (s_Prev_Tot_RejQty > 0 || s_Curr_Tot_RejQty > 0)
                                    {
                                        
                                        objPurchaseSCN.Update_dele_with_PurchPO(Convert.ToInt32(cmbSelectPurchaceGRNNo.SelectedValue));
                                        //PurchaseSCNTable = objPurchaseSCN.GetGridPurchSub(cmbSelectPurchaceGRNNo.Text.Trim());
                                        objPurchaseSCN.update_PurchPO(l_poid, 1, dGridDetails, Convert.ToInt32(cmbSelectPurchaceGRNNo.SelectedValue));
                                        
                                    }

                                }
                           
                           
                            
                            if ((new_flag == false))
                            {
                                objPurchaseSCN.DeletePurchaseSCNsub((txtSCNPurchaseId.Text).Trim(), dGridDetails, Convert.ToInt32(cmbSelectPurchaceGRNNo.SelectedValue));
                            }


                            objPurchaseSCN.UpdateGridSCN(dGridDetails, cmbSelectPurchaceGRNNo.SelectedValue.ToString(),Convert.ToInt32 (txtSCNPurchaseId.Text),new_flag, btnAdd, objVPurchaseSCN);
                            new_flag = false;
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                            ClearFields();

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

            
        

        private void btnEdit_Click(object sender, EventArgs e)
        {
            btnEditRow.Enabled = true;
            btnDeleteRow.Enabled = true;
            if (btnEdit.Text == "&Edit")
            {
                funEdit();
            }
            else
            {
                funSave();
            }
        }

        private void funEdit()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
        }

         public bool isvalid()
         {
             if (string.IsNullOrEmpty(cmbSelectPurchaceGRNNo.Text))
             {
                 MessageBox.Show(Form.ActiveForm, "Please select Purchase GRN No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                 if (cmbSelectPurchaceGRNNo.Enabled == true)
                 {
                     cmbSelectPurchaceGRNNo.Focus();
                 }
                 return false;
             }
             else if (string.IsNullOrEmpty(cmbAddToStore.Text))
             {
                 MessageBox.Show(Form.ActiveForm, "Please Select a Store to which Stocks to be added.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                 
                 return false;
             }
             else if (cmbAddToStore.Text == cmbIssueFromStore.Text)
             {
                 MessageBox.Show(Form.ActiveForm, "Both Stores should not be the same ... ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                 
                 return false;
             }
             else if (string.IsNullOrEmpty(cmbEmpId.Text))
             {
                 MessageBox.Show(Form.ActiveForm, "Please Select Emp Id.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                 return false;
             }
             else if (dGridDetails.RowCount == 0)
             {
                 MessageBox.Show(Form.ActiveForm, "Please! Select the Items.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                 return false;
             }

             // it is confusion with the (msflex, 8, 9) of VB6 bcoz col 8 is remarks and col 9 is qtyTostock. One is string and another is Double datatype. Cannot be comparable
             // so confirm and write the validation 
             //If clsobj.msf_RowQty_OK_with_StockPO(msflex, 8, 9) = False Then  'function true means no rows exceeding the Stock qty, else 'msf_RowQty_OK_with_StockPO' is false where qty exceeds Stock qty
             //Exit Function
             //End If

             return true;
            
         }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadDefaults();
            ViewFunction();
        }

        private void ViewFunction()
        {
            try
            {
                clsVPurchaseSCN objVPurchaseSCN = new clsVPurchaseSCN();
                clsPurchaseSCN objPurchaseSCN = new clsPurchaseSCN();


                new_flag = false;
                if (objPurchaseSCN.CountSCNDetails() == true)
                {
                    
                    Variabl.gViewForm = "frmPurchaseSCN";
                    FrmView cfFrmView = new FrmView();
                    cfFrmView.StartPosition = FormStartPosition.CenterParent;
                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        
                        txtSCNPurchaseId.Text = Variabl.gViewValue;
                        objVPurchaseSCN = objPurchaseSCN.GetSCNDetails(txtSCNPurchaseId.Text.Trim());
                      if (objVPurchaseSCN.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVPurchaseSCN.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVPurchaseSCN.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVPurchaseSCN.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVPurchaseSCN.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " +  objVPurchaseSCN.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        txtSCNPurchaseId.Text = objVPurchaseSCN.SCNPurchaseId.ToString();
                        //General.Load_Combo(cmbSelectPurchaceGRNNo, "Select distinct(InvId),InvId from Purchase where SCNPurchaseId= " + objVPurchaseSCN.SCNPurchaseId + "");
                        //cmbSelectPurchaceGRNNo.SelectedValue = General.Retrieve_Id("select InvId from purchasescn where SCNPurchaseId = "+ objVPurchaseSCN.SCNPurchaseId + "").ToString();
                        General.Load_Combo(cmbSelectPurchaceGRNNo, "Select distinct P.InvId ,P.GRNNo from Purchase P,Purchasesub PS where PS.SCNPurchaseId > 0 and PS.InwardInspectionId > 0 and PS.InvId = P.InvId  order by InvId desc");
                        cmbSelectPurchaceGRNNo.SelectedValue = objVPurchaseSCN.GRNNo.ToString();
                        cmbSelectPurchaceGRNNo_SelectionChangeCommitted(null, null);
                        dtpGRNDate.Value = objVPurchaseSCN.GRNDate;
                        txtVendor.Text = objVPurchaseSCN.Vendor;
                        txtDCNo.Text = objVPurchaseSCN.DCNo;
                        string storeName = General.Retrieve_Name("select StoreName from Stores where Id = " + objVPurchaseSCN.IssueFromStore + "");
                        cmbIssueFromStore.Text = storeName;
                        txtStoreCreditNoteNo.Text = objVPurchaseSCN.PurchSCNNo.ToString();
                        dtpStoreCreditDate.Value = objVPurchaseSCN.StoreCreditDate;
                        dtpDCDate.Value = objVPurchaseSCN.GRNDate;
                        cmbAddToStore.SelectedValue = objVPurchaseSCN.AddToStore;
                        cmbEmpId.SelectedValue = objVPurchaseSCN.EmpId;
                        txtPrefix.Text = objVPurchaseSCN.Prefix;

                        if (objVPurchaseSCN.TrackRej_Rew == true)
                            chkRetrackRej_ReW.Checked = true;
                        else
                            chkRetrackRej_ReW.Checked = false;

                        txtEmpName.Text = General.Retrieve_Name("Select EmpName from Staff where EmpId = " + objVPurchaseSCN.EmpId + "");
                        txtRemarks.Text = objVPurchaseSCN.Remarks;

                        PurchaseSCNTable = objPurchaseSCN.GetGridSCN(txtSCNPurchaseId.Text.Trim());
                        dGridDetails.DataSource = PurchaseSCNTable;



                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            dGridDetails.Rows[i].Cells["InspectionID"].Value = General.Retrieve_Id(" select InsNo from inwardinspection where Id = " + dGridDetails.Rows[i].Cells["InspectionNo"].Value + " ");
                            int tItemId = Convert.ToInt32(PurchaseSCNTable.Rows[i]["ItemId"]);
                            DataTable table = new DataTable();
                            table = objPurchaseSCN.LoadItemCodeName(tItemId);

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemcodePartNo"].Value = table.Rows[0]["ItemCode"];
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"];
                                dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("select ItemCode from item  where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value + " ");
                                dGridDetails.Rows[i].Cells["SCNId"].Value = txtSCNPurchaseId.Text;


                            }

                        }

                          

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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            funDelete();
        }
        private void funDelete()
        {
            try
            {
                clsPurchaseSCN objPurchaseSCN = new clsPurchaseSCN();

                string str_PO;
                int l_poid;
                if (objPurchaseSCN.chk_for_modi_or_Del(Convert.ToInt32(txtSCNPurchaseId.Text), true) == false)
                {
                    return;

                }
                
                //getGvDetailsIntoTable();

                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
               
                if (res == DialogResult.Yes)
                {

                    //str_PO = General.Retrieve_Name("Select PONo from Purchase where InvId =" + Convert.ToInt32(cmbSelectPurchaceGRNNo.Text) );
                    //l_poid = General.Retrieve_Id("Select POId from PurchPo where IsOpenPO=0 and PONo='" + str_PO + "'");
                    l_poid = Convert.ToInt32(General.Retrieve_Name("Select PONo from Purchase where InvId =" + Convert.ToInt32(cmbSelectPurchaceGRNNo.Text)));
                    if (l_poid != 0)
                    {
                        //checking for the record whether there are Rejected Qty in this Record
                        //if rejected qty is there in this record then we have to take care the
                        //update Delete and Update with PurchPO

                        if (General.Retrieve_Double("Select sum(rejqty+RewQty) from PurchaseSub where InvId=" + Convert.ToInt32(cmbSelectPurchaceGRNNo.Text) +"") > 0)
                        {
                            objPurchaseSCN.Update_dele_with_PurchPO(Convert.ToInt32(cmbSelectPurchaceGRNNo.SelectedValue));
                            PurchaseSCNTable = objPurchaseSCN.GetGridSCN(txtSCNPurchaseId.Text.Trim());
                            objPurchaseSCN.update_PurchPO(l_poid, 2, dGridDetails, Convert.ToInt32(cmbSelectPurchaceGRNNo.SelectedValue));
                        }

                    }
                    if (objPurchaseSCN.DeletePurchaseSCN(txtSCNPurchaseId.Text.Trim(), dGridDetails, Convert.ToInt32(cmbSelectPurchaceGRNNo.SelectedValue)) == true)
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

        public bool check_For_Duplication()
        {

            int CurrentYear1 = 0;
            int CurrentYear2 = 0;
            int GRNNo = 0;
            CurrentYear1 = General.get_FinYear(dtpStoreCreditDate.Value);
            CurrentYear2 = CurrentYear1 + 1;
            GRNNo = Convert.ToInt32(cmbSelectPurchaceGRNNo.SelectedValue);
            if (General.Chk_Rec_Exist("select count(*) from Purchase where SCNPurchaseId ='" + dtpStoreCreditDate.Text.Replace("'", "''") + "' and GRNNo = " + GRNNo + " and  SCNPurchaseDate between '4/1/" + CurrentYear1.ToString() + "' and '3/31/" + CurrentYear2.ToString() + " 23:59'") == true)
            {
                MessageBox.Show(Form.ActiveForm, " A Record with same Store Credit Note No. already exists!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return true;
            }

            return false;
        }

        public void getGvDetailsIntoTable()
        {
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    PurchaseSCNTable.Rows[i]["SCNId"] = txtSCNPurchaseId.Text.Trim().ToString();
                    PurchaseSCNTable.Rows[i]["StoreCrediteNo"] = txtStoreCreditNoteNo .Text.Trim().ToString();
                    PurchaseSCNTable.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    PurchaseSCNTable.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    PurchaseSCNTable.Rows[i]["QtyDN"] = dGridDetails.Rows[i].Cells["QtyDN"].Value;
                    PurchaseSCNTable.Rows[i]["QtyRecd"] = dGridDetails.Rows[i].Cells["QtyRecd"].Value;
                    PurchaseSCNTable.Rows[i]["AccQty"] = dGridDetails.Rows[i].Cells["QtyAcc"].Value;
                    PurchaseSCNTable.Rows[i]["RejQty"] = dGridDetails.Rows[i].Cells["QtyRej"].Value;
                    PurchaseSCNTable.Rows[i]["RewQty"] = dGridDetails.Rows[i].Cells["QtyRew"].Value;
                    PurchaseSCNTable.Rows[i]["Remarks"] = dGridDetails.Rows[i].Cells["Remarks"].Value;
                    PurchaseSCNTable.Rows[i]["QtyToStock"] = dGridDetails.Rows[i].Cells["QtyToStock"].Value;
                    PurchaseSCNTable.Rows[i]["StkQty"] = dGridDetails.Rows[i].Cells["StkQty"].Value;
                    PurchaseSCNTable.Rows[i]["BatchNo"] = dGridDetails.Rows[i].Cells["BatchNo"].Value;
                    PurchaseSCNTable.Rows[i]["InspectionNo"] = dGridDetails.Rows[i].Cells["InspectionNo"].Value;
                    PurchaseSCNTable.Rows[i]["NRCNo"] = dGridDetails.Rows[i].Cells["NRCNo"].Value;
                    PurchaseSCNTable.Rows[i]["DebitNote"] = dGridDetails.Rows[i].Cells["DebitNote"].Value;
                    PurchaseSCNTable.Rows[i]["RackNo"] = dGridDetails.Rows[i].Cells["RackNo"].Value;
                    PurchaseSCNTable.Rows[i]["SubLocation"] = dGridDetails.Rows[i].Cells["SubLocation"].Value;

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

            ClearFields();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            funClear();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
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

      

      
        private void btnAddRow_Click(object sender, EventArgs e)
        {
            Variabl.gGridAddOrUpdate = true;
            Variabl.gGridSlNo = dGridDetails.Rows.Count;
            Variabl.gGRNNo = (cmbSelectPurchaceGRNNo.SelectedValue).ToString();
            Variabl.gDcNo = txtDCNo.Text.ToString();
            int storeId = General.Retrieve_Id("select Id from Stores where StoreName = '" + cmbIssueFromStore.Text + "'");
            (Variabl.gCurrStoreId) = storeId;
            chFrmPurchaseSCNGridDetails.ItemId = 0;


            chFrmPurchaseSCNGridDetails.StartPosition = FormStartPosition.CenterParent;
            //cfFrmSalesEnquiryGridDetails.ShowDialog(Me)
            chFrmPurchaseSCNGridDetails.ShowDialog(this);
            if (Variabl.gExit == false)
            {
                if (chFrmPurchaseSCNGridDetails.ItemId > 0)
                {
                    //PurchaseSCNGridDetails = General.Clear_Grid("PurchaseSub", "InvId");
                    // dGridDetails.AutoGenerateColumns = false;
                    //dGridDetails.DataSource = PurchaseSCNGridDetails; 
                    Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));
                }
            }
        }

          
        private void btnEditRow_Click(object sender, EventArgs e)
        {
            clsPurchaseSCN objPurchaseSCN = new clsPurchaseSCN();
            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;
            int storeId = General.Retrieve_Id("select Id from Stores where StoreName = '" + cmbIssueFromStore.Text + "'");
            (Variabl.gCurrStoreId) = storeId;
            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);

            if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RackNo"].Value != null && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SubLocation"].Value != null)
            {
                chFrmPurchaseSCNGridDetails.RackNo = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RackNo"].Value).ToString();
                chFrmPurchaseSCNGridDetails.SubLocation = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SubLocation"].Value).ToString();
            }
            Variabl.gPSCN = Convert.ToInt32(txtSCNPurchaseId.Text);
            Variabl.gDcNo = txtDCNo.Text.ToString();
            Variabl.gGRNNo = (cmbSelectPurchaceGRNNo.SelectedValue).ToString();
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value);

            chFrmPurchaseSCNGridDetails.AccQty = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyAcc"].Value);
            chFrmPurchaseSCNGridDetails.RejQty = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyRej"].Value);
            chFrmPurchaseSCNGridDetails.RewQty = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyRew"].Value);
            chFrmPurchaseSCNGridDetails.QtyToStock = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyToStock"].Value);
            chFrmPurchaseSCNGridDetails.DebitNote = Convert.ToString(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["DebitNote"].Value);
            chFrmPurchaseSCNGridDetails.StkQty = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["StkQty"].Value);
            chFrmPurchaseSCNGridDetails.Remarks = Convert.ToString(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Remarks"].Value);
            chFrmPurchaseSCNGridDetails.BatchNo = Convert.ToString(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BatchNo"].Value);
            chFrmPurchaseSCNGridDetails.NRCNo = Convert.ToString(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["NRCNo"].Value);
            chFrmPurchaseSCNGridDetails.InspectionNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InspectionNo"].Value);
           
            //  Variabl.gPartType = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["PartType"].Value.ToString();
           // Variabl.gFeasibility = Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Feasibility"].Value);
            chFrmPurchaseSCNGridDetails.StartPosition = FormStartPosition.CenterParent;
            chFrmPurchaseSCNGridDetails.ShowDialog(this);
            if (Variabl.gExit == false)
            {
                if (chFrmPurchaseSCNGridDetails.ItemId > 0)
                {
                    // PurchaseSCNGridDetails = General.Get_DBRec_Details("Select SCNPurchaseId,InvId,SlNo,ItemId,QtyDN,QtyRecd,BatchNo,InspectionNo,NRCNo,DebitNote,AccQty,RejQty,RewQty,QtyToStock,StkQty,Remarks from PurchaseSub where InvId = " + cmbSelectPurchaceGRNNo.Text + "" );
                    //and ItemId = " + chFrmPurchaseSCNGridDetails.ItemId + "");
                    // dGridDetails.AutoGenerateColumns = false;
                    // dGridDetails.DataSource = PurchaseSCNGridDetails; 
                    Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));
                    //for (int i = 0; i < dGridDetails.Rows.Count; i++)
                    //{
                    //    int tItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
                    //    DataTable table = new DataTable();
                    //    table = objPurchaseSCN.LoadItemCodeName(tItemId);

                    //    if (table.Rows.Count > 0)
                    //    {
                    //        dGridDetails.Rows[i].Cells["ItemcodePartNo"].Value = table.Rows[0]["ItemCode"];
                    //        dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"];

                    //    }

                    //}

                }
            }

        }

        protected internal void Add_Or_Update_Row_Grid(DataTable dGridTable)
        {
            DataTable Table = null;
            // int n;
            //for (int i = 0; i < dGridDetails.RowCount; i++)
            //{
                DataColumnCollection columns = dGridTable.Columns;
                if (columns.Contains("ItemName") == false)
                {
                   
                    dGridTable.Columns.Add("ItemName");

                }
            if (columns.Contains("ItemcodePartNo") == false)
            {
                dGridTable.Columns.Add("ItemcodePartNo");

            }
            if (columns.Contains("RackNo") == false)
            {
                dGridTable.Columns.Add("RackNo");
                
            }
            if (columns.Contains("SubLocation") == false)
            {
                dGridTable.Columns.Add("SubLocation");

            }


            Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + chFrmPurchaseSCNGridDetails.ItemId);

                DataRow dRow;

                if (Variabl.gGridAddOrUpdate == true)
                {
                    // Add Values to the new row ...
                    dRow = dGridTable.NewRow();
                }
                else
                {
                    dRow = dGridTable.Rows[Variabl.gGridSlNo - 1];
            }
            if (columns.Contains("SCNId") == false)
            {
                dGridTable.Columns.Add("SCNId");

            }
            if (columns.Contains("QtyAcc") == false)
            {
                dGridTable.Columns.Add("QtyAcc");

            }
            if (columns.Contains("QtyRej") == false)
            {
                dGridTable.Columns.Add("QtyRej");

            }
            if (columns.Contains("QtyRew") == false)
            {
                dGridTable.Columns.Add("QtyRew");

            }
            if (columns.Contains("InvId") == false)
            {
                dGridTable.Columns.Add("InvId");

            }
           if  (columns.Contains("ForPartId") == false)
            {
                dGridTable.Columns.Add("ForPartId");

            }
            if (columns.Contains("ForPartNo") == false)
            {
                dGridTable.Columns.Add("ForPartNo");

            }
            if (columns.Contains("InspectionID") == false)
            {
                dGridTable.Columns.Add("InspectionID");

            }

            dRow["ForPartId"] = chFrmPurchaseSCNGridDetails.ForPartId;
            dRow["ForPartNo"] = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + chFrmPurchaseSCNGridDetails.ForPartId + " ");

            dRow["InvId"] = Variabl.gGRNNo;


                dRow["ItemId"] = chFrmPurchaseSCNGridDetails.ItemId;
                dRow["SlNo"] = chFrmPurchaseSCNGridDetails.SlNo;
                dRow["SCNId"] = Convert.ToInt32(txtSCNPurchaseId.Text);
                dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
                dRow["ItemcodePartNo"] = Table.Rows[0]["ItemCode"].ToString();
                dRow["QtyDN"] = chFrmPurchaseSCNGridDetails.QtyDN;
                dRow["QtyRecd"] = chFrmPurchaseSCNGridDetails.QtyRecd;
                dRow["QtyAcc"] = chFrmPurchaseSCNGridDetails.AccQty;




                dRow["QtyRej"] = chFrmPurchaseSCNGridDetails.RejQty;
                dRow["QtyRew"] = chFrmPurchaseSCNGridDetails.RewQty;
                dRow["Remarks"] = chFrmPurchaseSCNGridDetails.Remarks;



                dRow["QtyToStock"] = chFrmPurchaseSCNGridDetails.QtyToStock;
                dRow["StkQty"] = chFrmPurchaseSCNGridDetails.StkQty;
                dRow["BatchNo"] = chFrmPurchaseSCNGridDetails.BatchNo;
                dRow["InspectionID"] = General.Retrieve_Id(" select InsNo from inwardinspection where Id = "+ chFrmPurchaseSCNGridDetails.InspectionNo +"");
                dRow["InspectionNo"] = chFrmPurchaseSCNGridDetails.InspectionNo;
                dRow["NRCNo"] = chFrmPurchaseSCNGridDetails.NRCNo;
                dRow["DebitNote"] = chFrmPurchaseSCNGridDetails.DebitNote;

            dRow["RackNo"] = chFrmPurchaseSCNGridDetails.RackNo;
            dRow["SubLocation"] = chFrmPurchaseSCNGridDetails.SubLocation;

            if (Variabl.gGridAddOrUpdate == true)
                {
                    dGridTable.Rows.Add(dRow);
                }
                dGridDetails.DataSource = dGridTable;


               
           // }
            
            //calc_row_amt();
            //FunCalculate();
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            clsVPurchaseSCN objVPurchaseSCN = new clsVPurchaseSCN();
            clsPurchaseSCN objPurchaseSCN = new clsPurchaseSCN();
            Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();

            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {

                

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

        private void cmbSelectPurchaceGRNNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbSelectPurchaceGRNNo.SelectedIndex > -1)
            {
                //if (!string.IsNullOrEmpty(cmbSelectPurchaceGRNNo.Text) && cmbSelectPurchaceGRNNo.Text != "System.Data.DataRowView")
                {
                    DataTable table = General.Get_DBRec_Details("Select * from Purchase where InvId = " + Convert.ToInt32(cmbSelectPurchaceGRNNo.SelectedValue) + "");
                    dtpGRNDate.Value = Convert.ToDateTime(table.Rows[0]["GRNDate"]);
                    txtVendor.Text = General.Retrieve_Name("Select VendName from Vendor where VendId = " + table.Rows[0]["VendId"] + " ");
                    txtDCNo.Text = table.Rows[0]["DcNo"].ToString();
                    dtpDCDate.Value = Convert.ToDateTime(table.Rows[0]["GRNDcNoDate"]);
                    cmbIssueFromStore.Text = General.Retrieve_Name("Select StoreName from Stores where Id = " + table.Rows[0]["TmpStoreId"] + " ");
                    //Show_Enquiry_Details_in_Grid(Convert.ToInt16(cmbSelectPurchaceGRNNo.Text));
                    //DC.CustId = I.CustId to match the coustmer as to  be addeded in where condition
                    General.Load_Combo(cmbInspectionNo, "select I.Id,I.InsNo from inwardinspection I, purchasesub PS,purchase P  where P.DcNo = I.DCNo and PS.BatchNo = I.BatchNo and  PS.ForPartId = I.ItemId  and  PS.InvId = P.InvId and I.DCNo = '" + txtDCNo.Text + "'    ");
                }
            }
        }




        private void Show_Enquiry_Details_in_Grid(int GRNNo,int InsNo)
        {
            //General.Get_DBRec_BindGrid(dGridDetails, " select IW.AcceptedQty as AccpQty,IW.RejectedQty as RejQty,P.InvId as GRNNo,IW.Id as InspectionNo from Purchase P,Inwardinspection IW,Purchasesub PS where P.DcNo = IW.DCNo and IW.Id = PS.InwardInspectionId and IW.Id = " + cmbInspectionNo.SelectedValue + "  ");
            dGridDetails.DataSource = null;
            dGridDetails.Rows.Clear();
            DataTable Table = General.Get_DBRec_Details("Select * from PurchaseSub where SCNPurchaseId= 0 and InwardInspectionId = "+ cmbInspectionNo.SelectedValue + "  and InvId = " + Convert.ToInt32(cmbSelectPurchaceGRNNo.Text) + " Order by SlNo");
            DataColumnCollection columns = Table.Columns;
            dGridDetails.DataSource = Table;
            
            if (Table.Rows.Count > 0)
            {
                for (int i = 0; i < Table.Rows.Count; i++)
                {
                    if (columns.Contains("ItemCode") == false)
                    {
                        Table.Columns.Add("ItemCode");
                        Table.Columns.Add("ItemName");

                    }
                    //        dGridDetails.Rows.Add();
                    //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["SCNId"].Value = txtSCNPurchaseId.Text.Trim().ToString();
                    //      //  dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["StoreCrediteNo"].Value = txtStoreCreditNoteNo.Text.Trim().ToString();
                    //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["SlNo"].Value = Table.Rows[i]["SlNo"];
                    //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["ItemId"].Value = Table.Rows[i]["ItemId"];
                    dGridDetails.Rows[i].Cells["ItemId"].Value = Table.Rows[i]["ItemId"].ToString();
                    dGridDetails.Rows[i].Cells["ForPartId"].Value = Table.Rows[i]["ForPartId"].ToString();
                    dGridDetails.Rows[i].Cells["ItemcodePartNo"].Value = General.Retrieve_Name("select ItemCode from Item where ItemId=" + Table.Rows[i]["ItemId"]);
                    dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("select ItemName from Item where ItemId=" + Table.Rows[i]["ItemId"]);
                    //dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["ItemcodePartNo"].Value = General.Retrieve_Name("select ItemCode from Item where ItemId=" + Table.Rows[i]["ItemId"]);
                    //dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["ItemName"].Value = General.Retrieve_Name("select ItemName from Item where ItemId=" + Table.Rows[i]["ItemId"]);
            //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["QtyDN"].Value = Table.Rows[i]["QtyDN"];
                    dGridDetails.Rows[i].Cells["QtyRecd"].Value = Table.Rows[i]["Qty"];
                    dGridDetails.Rows[i].Cells["QtyAcc"].Value = General.Retrieve_Double("Select IW.AcceptedQty from Inwardinspection IW where IW.Id = " + InsNo + "   ").ToString();
                    dGridDetails.Rows[i].Cells["QtyRej"].Value = General.Retrieve_Double("Select IW.RejectedQty from Inwardinspection IW where IW.Id = " + InsNo + "   ").ToString();
                    dGridDetails.Rows[i].Cells["GRNNo"].Value = General.Retrieve_Id("Select P.InvId from Purchase P,Purchasesub PS,Inwardinspection IW where P.DcNo = IW.DCNo and IW.Id = PS.InwardInspectionId and IW.Id = " + InsNo + "").ToString();
                    dGridDetails.Rows[i].Cells["InspectionNo"].Value = General.Retrieve_Id("select IW.Id from Inwardinspection IW where IW.Id = " + InsNo + "   ").ToString();
                    //dGridDetails.Rows[i].Cells["GRNNo"].Value = Table.Rows[i]["Qty"];

                    //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["QtyAcc"].Value = Table.Rows[i]["AccQty"];
                    //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["QtyRej"].Value = Table.Rows[i]["RejQty"];  //General.Retrieve_Id("Select PiecePrice from EnquirySalesSub Where ItemId = " + Table.Rows[i]["ItemId"] + " and EnquiryId = " + EnqId);
                    //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["QtyRew"].Value = Table.Rows[i]["RewQty"];
                    //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["Remarks"].Value = Table.Rows[i]["Remarks"];
                    //        // Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["NRC"]) ? "0" : Table.Rows[0]["NRC"]);
                    //        if (Convert.ToDouble(Convert.IsDBNull(Table.Rows[i]["QtyConv"]) ?  "0" : Table.Rows[i]["QtyConv"]) <= 0)
                    //        {
                    //            dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["QtyToStock"].Value = 0;
                    //        }
                    //        else
                    //        {
                    //            dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["QtyToStock"].Value = Table.Rows[i]["QtyConv"];
                    //        }
                    //        //dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["StkQty"].Value = Table.Rows[i]["StkQty"];
                    //        //int StoreId = General.Retrieve_Id("Select Id from Stores ");
                    //        SourceStoreId = General.Retrieve_Id("Select Id from Stores where StoreName = '" + cmbIssueFromStore.Text + "'");
                    dGridDetails.Rows[i].Cells["StkQty"].Value = General.Retrieve_Double("Select Sum(BalQty) from StoreAddSub where Id in (Select Id from StoreAdd where StoreId = " + SourceStoreId + ") and ItemId =  " + Table.Rows[i]["ItemId"] + "");
            //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["BatchNo"].Value = Table.Rows[i]["BatchNo"];

            //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["InspectionNo"].Value = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["InspectionNo"]) ? "0" : Table.Rows[0]["InspectionNo"]);
            //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["NRCNo"].Value = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["NRCNo"]) ? "0" : Table.Rows[0]["NRCNo"]);
            //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["DebitNote"].Value = Table.Rows[i]["DebitNote"];

                }
                //General.Get_DBRec_BindGrid(dGridDetails, " select IW.AcceptedQty as AccpQty,IW.RejectedQty as RejQty,P.InvId as GRNNo,IW.Id as InspectionNo from Purchase P,Inwardinspection IW,Purchasesub PS where P.DcNo = IW.DCNo and IW.Id = PS.InwardInspectionId and IW.Id = " + cmbInspectionNo.SelectedValue + "  ");


            }
        }

        private void cmbEmpId_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (!string.IsNullOrEmpty(cmbSelectPurchaceGRNNo.Text) && cmbSelectPurchaceGRNNo.SelectedIndex > -1 && cmbSelectPurchaceGRNNo.Text != "System.Data.DataRowView")
            //{
                
            //    txtEmpName.Text = General.Retrieve_Name("Select EmpName from Staff where EmpId = " + Convert.ToInt32(cmbEmpId.Text) + " ");

            //}
        }

        private void dGridDetails_Paint(object sender, PaintEventArgs e)
        {
            //var DispStr = "Part Envolope";
            //Rectangle r1 = new Rectangle();
            //StringFormat format = null;

            //r1 = dGridDetails.GetCellDisplayRectangle(ColumnIndex, -1, true);
            //r1.X += 1;
            //r1.Y += 1;
            //r1.Width = r1.Width * 3 - 2;
            //r1.Height = Convert.ToInt32(r1.Height / 2.0 - 1);
            //e.Graphics.FillRectangle(new SolidBrush(this.dGridDetails.ColumnHeadersDefaultCellStyle.BackColor), r1);
            //format = new StringFormat();
            //format.Alignment = StringAlignment.Center;
            //format.LineAlignment = StringAlignment.Center;
            //e.Graphics.DrawString(DispStr, dGridDetails.ColumnHeadersDefaultCellStyle.Font, new SolidBrush(this.dGridDetails.ColumnHeadersDefaultCellStyle.ForeColor), r1, format);
        }

        private void cmbSelectPurchaceGRNNo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbInspectionNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Show_Enquiry_Details_in_Grid(Convert.ToInt16(cmbSelectPurchaceGRNNo.SelectedValue), Convert.ToInt16(cmbInspectionNo.SelectedValue));



        }

        private void cmbEmpId_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtEmpName.Text = General.Retrieve_Name("Select EmpName from Staff where EmpId = " + Convert.ToInt32(cmbEmpId.SelectedValue) + " ");

        }









        //private void btnDeleteRow_Click(object sender, EventArgs e) ++++++++++++++
        //{
        //   if (dGridDetails.CurrentRow.Index < 0)
        //     {
        //         MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
        //         return;
        //     }
        //     DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //     if (res == DialogResult.Yes)
        //     {

        //         General.Insert_Update_Delete("Delete from PurchaseSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());

        //     }
        //}


    }
}
