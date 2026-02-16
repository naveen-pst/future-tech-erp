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
    public partial class FrmDCInwardsLGRN : Form
    {
        public FrmDCInwardsLGRN()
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
        public int DcId { get; set; }
        //private bool FromSave = false;
        bool new_flag = true;
        frmDcInwardsLGRNGridDetails chfrmDcInwardsLGRNGridDetails = new frmDcInwardsLGRNGridDetails();
        //frmPurchaseGRNGridDetails chfrmDcInwardsLGRNGridDetails = new frmPurchaseGRNGridDetails();
        //private DataTable SalesLabourGRNGRNGridDetails = new DataTable();

        private DataTable SalesLabourGRNGRNGridDetails = new DataTable();
        private const int _maxNumberOfBlinks = 1000;
        private int _blinkCount = 0;
        public int PONO { get; set; }
       
        public int DCNO { get; set; }

        //public int ItemIdIn { get; set; }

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

                    btnAdd.Enabled = false;
                    if (User_Value != 4 && (User_Value != 1 || User_Value != 0))
                    {
                        btnAdd.Enabled = true;
                        btnAdd.Text = "&Add";
                    }
                    if (User_Value == 1)
                    {
                        btnAdd.Enabled = false;
                    }

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpGRN.Enabled = false;

                    break;

                case 1:
                    //Add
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

                    grpGRN.Enabled = true;

                    break;

                case 2:
                    //Save
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpGRN.Enabled = false;

                    break;

                case 3:
                    //Edit
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Update";
                    }
                    if (User_Value == 1)
                    {
                        btnEdit.Enabled = false;
                    }

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;

                    grpGRN.Enabled = true;

                    break;

                case 4:
                    //Update
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpGRN.Enabled = false;

                    break;

                

                case 5:
                    //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;

                        btnEdit.Text = "&Edit";
                    }
                    if (User_Value == 1)
                    {
                        btnEdit.Enabled = false;
                    }
                    if (User_Value == 3)
                    {
                        btnAdd.Enabled = true;
                    }
                    if (User_Value == 0)
                    {
                        btnView.Enabled = false;
                    }

                    btnView.Enabled = false;
                    if (User_Value == 12 || User_Value == 4)
                    {
                        btnDelete.Enabled = true;
                    }
                    btnReset.Enabled = true;

                    grpGRN.Enabled = false;

                    break;

                case 6:
                    //load
                    if (User_Value != 4)
                    {
                        if (User_Value == 1 || User_Value == 0)
                        {
                            btnAdd.Enabled = false;
                            btnAdd.Text = "&Add";
                            btnView.Enabled = true;
                            btnEdit.Enabled = false;
                            btnDelete.Enabled = false;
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

        private void FrmDCInwardsLGRN_Load(object sender, EventArgs e)
        {
            //new_flag = false;
            User_Value = General.Retrieve_Id("Select mnuDelivaryChallanInwards from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmDCInwardsLGRN'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            //Variabl.gIs1DCto1Inv_MFGSALES = Convert.ToBoolean(General.Retrieve_Name("select sales1to1 from MiscMore"));
            //IsRoundoff = Convert.ToBoolean(General.Retrieve_Name("select RoffSales from Misc"));
            ClearFields();
            LoadDefaults();
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
        }

        public void LoadDefaults()
        {
            clsDcInwardsLGrn objDcInwardsLGrn = new clsDcInwardsLGrn();
           
            objDcInwardsLGrn.LoadComboDefaults( cmbCustId, cmbTransport, cmbVehicleNo, cmbAddToStore, cmbFromPlace, cmbToPlace);
            objDcInwardsLGrn.LoadComboGrnDeFault(cmbCustId);
            objDcInwardsLGrn.LoadComboGrnDeFaultForOperations(CmbOperations);
            cmbAddToStore.SelectedValue = 3;
            cmbTransport.SelectedValue = 1;
            CmbOperations.SelectedValue = 1;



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
            cmbCustId.Enabled = val;
            
            //txtGrnNo.Enabled = val;
            //dtpInvDate.Enabled = val;
            cmbPONo.Enabled = val;


        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Add")
            {

                funAdd();
               // unfreeze_controls(true);
                //btnEditRow.Enabled = false;
                //btnDeleteRow.Enabled = false;
                ////btnAddRow.Enabled = false;
                //new_flag = true;
            }
            else
            {
                funSave();
                //new_flag = false;
            }


        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            
                if (btnEdit.Text == "&Edit")
                {
                    //if (ValidationBeforeEdit() == true)
                    //{
                        btnAddRow.Enabled = true;
                        btnEditRow.Enabled = true;
                        btnDeleteRow.Enabled = true;
                        funEdit();
                    //}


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
                //if (General.Chk_Rec_Exist("Select * from DcIncoming where PONo='"+ cmbPONo.SelectedText +"' and CustId=" +  cmbCustId.SelectedValue +" ") == true)
                //if (General.Chk_Rec_Exist("Select * from DcIncoming where PONo='" + cmbPONo.Text + "' and CustId=" + cmbCustId.SelectedValue + " ") == true)
                //{
                //    if (General.Chk_Rec_Exist("select * from LabPO where POId ="+ Variabl.gPoID + " and CustId=" +  cmbCustId.SelectedValue +"") == true)
                //    {
                //        MessageBox.Show(Form.ActiveForm, "Some transactions has been made already with this purchase order!!!  @  Now you cannot change this OPEN PO Status' !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                       
                //    }
                    
                   
                //}


                if (General.Chk_Rec_Exist("SELECT * FROM DcIncomingSub WHERE DcId=" + Convert.ToInt32(txtDcId.Text) + " AND BalQty<>Qty ") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "You cannot delete this DC , since some Finished items has been returned back to the customer : " + cmbCustId.SelectedText + " !!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    return false;
                }
                else if (General.Chk_Rec_Exist("SELECT * from StoreAddSub WHERE  BalQty <> Qty and Id=(Select StoreAddId from DcIncoming where DcId=" + Convert.ToInt32(txtDcId.Text) + ")") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Deletion is not Allowed, Since Some material has been issued  after receiving this DC No.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    return false;
                }
                else if (General.Chk_Rec_Exist("SELECT * from DcIncoming WHERE  DcId=" + Convert.ToInt32(txtDcId.Text) + " And SCNLabId>0") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Deletion is not Allowed, Since Some SCN is already made for this DC.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    return false;
                }
                else
                {
                    return true;
                }
                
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
        //private void btnAddRow_Click(object sender, EventArgs e)
        //{

        //    
        //}
        //

        public void ClearFields()
        {
            try
            {
                //General.ClearControls(this);
               // new_flag = false;

                txtDcId.Text = "";
                //txtCustomerId.Text = "";
                CmbOperations.Text = "";
                cmbTransport.Text = "";
                cmbVehicleNo.Text = "";
                cmbFromPlace.Text = "";
                cmbToPlace.Text = "";
                txtRemarks.Text = "";
                cmbPONo.Text = "";
                cmbCustId.Text = "";
                txtDCNo.Text = "";
                //txtGRNNo.Text = "";
               
                
                cmbVehicleNo.Text = "";
                cmbFromPlace.Text = "";
                cmbToPlace.Text = "";

                txtGatePass.Text = "";
                txtDrawingName.Text = "";
                txtDrawingRevNo.Text = "";
                txtRemarksDraw.Text = "";
                chkOutSourcing.Checked = false;
               
                //clsVPurchaseGRN objVDcInwardsLGRN = new clsVPurchaseGRN();
                //clsPurchaseGRN objDcInwardsLGrn = new clsPurchaseGRN();
                SalesLabourGRNGRNGridDetails = General.Clear_Grid("DcIncomingSub", "DcId ");

                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = SalesLabourGRNGRNGridDetails;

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
            txtDcId.Text = General.Get_New_Id("DcIncoming", "DcId ");
            if (General.Retrieve_Id("select DcId from dcincoming where DcDate between '" + General.get_FinYear(dtpDCNo.Value) + "/4/1' and '" + (General.get_FinYear(dtpDCNo.Value) + 1) + "/3/31 23:59'").ToString() == "0")
            {
                txtGRNo.Text = "1";
            }
            else
            {
                txtGRNo.Text = (Convert.ToInt32(General.Retrieve_Name("select GRNo from dcincoming where DcId = (select max(DcId) from DcIncoming where DcDate between '" + General.get_FinYear(dtpDCNo.Value) + "/1/4' and '" + (General.get_FinYear(dtpDCNo.Value) + 1) + "/3/31 23:59')")) + 1).ToString();
            }


            //txtDCNo.Text= (General.Retrieve_Id("Select max(DcId) from DcIncoming") + 1).ToString();

            cmbCustId.Focus();
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));

        }
        private void funSave()
        {

            try
            {
                if (isvalid() == true)
                {

                    
                    clsDcInwardsLGrn objDcInwardsLGrn = new clsDcInwardsLGrn();
                    clsVDcInwardsLGRN objVDcInwardsLGRN = new clsVDcInwardsLGRN();
                    int NoOfItems;
                    objVDcInwardsLGRN.DcId = txtDcId.Text.ToString();
                    objVDcInwardsLGRN.CustId = Convert.ToInt32(cmbCustId.SelectedValue.ToString());
                    objVDcInwardsLGRN.DCNo = (txtDCNo.Text).ToString();
                    objVDcInwardsLGRN.DCDate = dtpDCNo.Value;
                    objVDcInwardsLGRN.PONo = cmbPONo.Text;
                    objVDcInwardsLGRN.PONoDate = dtpPONo.Value;
                    objVDcInwardsLGRN.SalesGRNNo = Convert.ToInt32(txtGRNo.Text);

                    //objVDcInwardsLGRN.Operations = CmbOperations.SelectedText;
                    objVDcInwardsLGRN.StoreId = Convert.ToInt32(cmbAddToStore.SelectedValue);
                    objVDcInwardsLGRN.Operations = CmbOperations.Text;
                   
                    objVDcInwardsLGRN.GatePass = txtGatePass.Text;
                    objVDcInwardsLGRN.DrawingName = txtDrawingName.Text.ToString();
                    objVDcInwardsLGRN.DrawingRevNo = txtDrawingRevNo.Text.ToString();
                    objVDcInwardsLGRN.CADModelName = txtCADModelName.Text.ToString();
                    objVDcInwardsLGRN.CADModeldate = dtpCadModel.Value;
                    objVDcInwardsLGRN.RemarksDraw = txtRemarksDraw.Text.ToString();

                    Variabl.gPoID = General.Retrieve_Id("Select POId from LabPO where PONo = '" + (cmbPONo.Text).Trim() + "'").ToString();
                    //
                    Variabl.gGrngridchildDcId = txtDcId.Text.ToString();
                    Variabl.gSlDcId = txtDcId.Text.ToString();
                    Variabl.gPoNo = Convert.ToInt32(cmbPONo.SelectedValue);
                    //Variabl.gGrngridchildPoNo = (cmbPONo.Text).ToString();
                    //Variabl.gGrngridchildDcId = (txtGrnNo.Text).ToString();// GrnNO is specified as DcId  as per the table dcIncoming Feilds1
                    Variabl.gGrngridchildDcNo = (txtDCNo.Text).ToString();
                    Variabl.gCustId = Convert.ToInt32(cmbCustId.SelectedValue.ToString());
                   
                    //objVDcInwardsLGRN.QouteNo = (cmbQuote.SelectedValue).ToString();
                    //objVDcInwardsLGRN.ValidFrom = dtpValidFrom.Value;
                    //objVDcInwardsLGRN.ValidTo = dtpValidTo.Value;
                   
                        
                  
                   

                    if (cmbTransport.Text == null)
                    {
                        cmbTransport.Text = "";

                    }
                    else
                    {
                        objVDcInwardsLGRN.ModeOfTrans = (cmbTransport.Text).ToString();
                    }

                    if (cmbVehicleNo.Text == null)
                    {

                        cmbVehicleNo.Text = "";

                    }
                    else
                    {
                        objVDcInwardsLGRN.VehicleNo = (cmbVehicleNo.Text).ToString();
                    }

                    if (cmbFromPlace.Text == null)
                    {
                        cmbFromPlace.Text = "";
                    }
                    else
                    {
                        objVDcInwardsLGRN.FromPlace = (cmbFromPlace.Text).ToString();
                    }


                    if (cmbToPlace.Text == null)
                    {
                        cmbToPlace.Text = "";
                    }
                    else
                    {
                        objVDcInwardsLGRN.ToPlace = (cmbToPlace.Text).ToString();
                    }

                    if ((txtRemarks.Text) == null)
                    {
                        txtRemarks.Text = "";
                    }
                    else
                    {
                        objVDcInwardsLGRN.GRNRemarks = (txtRemarks.Text).ToString();
                    }



                    if (chkOpenPO.Checked == true)
                        objVDcInwardsLGRN.IsOpenPO = true;
                    else
                        objVDcInwardsLGRN.IsOpenPO = false;

                    if (chkScheduledPO.Checked == true)
                        objVDcInwardsLGRN.IsSchedulePO = true;
                    else
                        objVDcInwardsLGRN.IsSchedulePO = false;

                    //if (chkReTrkRej.Checked == true)
                    //    objVDcInwardsLGRN.ReTrkRej = true;

                   

                    objVDcInwardsLGRN.CompanyId = Variabl.gCompanyId;
                    objVDcInwardsLGRN.CreatedBy = Variabl.gUserId;
                    objVDcInwardsLGRN.ModifiedBy = Variabl.gUserId;
                    DialogResult res;
                    if (btnAdd.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                            objVDcInwardsLGRN.DcId=(txtDcId.Text).ToString();
                           // getGvDetailsIntoTable();

                            NoOfItems = SalesLabourGRNGRNGridDetails.Rows.Count;
                            
                            if (objDcInwardsLGrn.SaveSalesLaboureGRN(objVDcInwardsLGRN, NoOfItems, btnAdd) == true)
                            {
                                Variabl.gPoID = General.Retrieve_Id("Select POId from LabPO where PONo = '" + (cmbPONo.Text).Trim() + "'").ToString(); //Convert.ToInt32(cmbPONo.Text).ToString();
                                Variabl.gCustId = Convert.ToInt32(cmbCustId.SelectedValue.ToString());
                                objDcInwardsLGrn.IsPoAvail(this, (txtDcId.Text).Trim());
                                if (General.Chk_Rec_Exist("Select * from DCIncomingSub where DCId = " + Convert.ToInt32(txtDcId.Text) + " and Qty <> BalQty") == false)
                                {
                                    if (new_flag == false) //for modify status
                                    {
                                        //if (General.Chk_Rec_Exist("Select  * from  DcIncoming where SCNLabId>0 and DcId = " + Convert.ToInt32(txtDcId.Text)) == true)
                                        //{
                                        //    MessageBox.Show(Form.ActiveForm, "You cannot Modify this DC , since SCN is already created for this DC !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                        //    SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                                        //    ClearFields();
                                        //}
                                        //else
                                        //{
                                            
                                        objDcInwardsLGrn.delete_details_DcId_from_DB((txtDcId.Text).Trim());
                                        //}
                                        //WorkOrder_Generation();

                                    }
                                    objDcInwardsLGrn.SaveGridSalesLaboureGRN(SalesLabourGRNGRNGridDetails, (txtDcId.Text).Trim(),new_flag);
                                }
                                else
                                {
                                    //WorkOrder_Generation();
                                   objDcInwardsLGrn.SaveGridSalesLabourGRNUpdated(SalesLabourGRNGRNGridDetails, (txtDcId.Text).Trim(),new_flag);  //+++++++++++++++ have to clarify with Sir
                                }


                                new_flag = true;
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
        public bool isvalid()
        {
            if (string.IsNullOrEmpty(cmbCustId.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Customer name!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbCustId.Enabled == true)
                {
                    cmbCustId.Focus();
                }
                return false;
            }
           
            else if (txtDCNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "DC No. should not be empty...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
               
                return false;
            }

            //else if (cmbPONo.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "Po No should not be empty Select the Po Number From the List ...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    cmbPONo.Focus();
            //    return false;
            //}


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



            else if (check_For_DuplicationGRRNo() == true)
            {
                MessageBox.Show(Form.ActiveForm, "A Record with same GRN Number already exists ...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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
        public bool check_For_DuplicationGRRNo()
        {

            int CurrentYear1 = 0;
            int CurrentYear2 = 0;
            int CustId = 0;
            CurrentYear1 = General.get_FinYear(dtpDCNo.Value);
            CurrentYear2 = CurrentYear1 + 1;
            CustId = Variabl.gCustId;
            if (General.Chk_Rec_Exist("select * from dcincoming where DcId='" + txtDcId.Text.Replace("'", "''") + "'   and   CustId= '" + Variabl.gCustId + "' and  DcDate between '4/1/" + CurrentYear1.ToString() + "' and '3/31/" + CurrentYear2.ToString() + " 23:59'") == true)
            {
                MessageBox.Show(Form.ActiveForm, " A Record with same GRRNO No. already exists with this customer !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return true;
            }

            return false;
        }
        public bool check_For_DuplicationVendor()
        {
            string tQuery = "";
            //if (new_flag == true)

            //    tQuery = "select count(*) from Purchase where VendId=" + cmbCustId.SelectedValue + " and DcId =" + txtGrnNo.Text + "";
            //else
            //    //tQuery = "select count(*) from Purchase where VendId=" + cmbCustId.SelectedValue + " and DcId ='" + ( txtGrnNo.Text) + "'";
            //    ////tQuery = "select count(*) from Purchase where VendId=" + cmbCustId.SelectedValue + " and DcId ='" + ( txtGrnNo.Text) + "' and InvDate=" + dtpInvDate.Value.ToString("yyyy/MM/dd hh:mm:ss") + " and DcId  <>" + txtGrnNo.Text;
            if (General.Chk_Rec_Exist("select count(*) from dcincoming where CustId=" + cmbCustId.SelectedValue + " and DcId=" + txtDcId.Text + "") == true)
                return true;
            else
                return false;
        }
        public void getGvDetailsIntoTable()
        {
            
            clsDcInwardsLGrn objDcInwardsLGrn = new clsDcInwardsLGrn();
            clsVDcInwardsLGRN objVDcInwardsLGRN = new clsVDcInwardsLGRN();
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {

                    SalesLabourGRNGRNGridDetails.Rows[i]["DcId"] = txtDcId.Text;
                   SalesLabourGRNGRNGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                   //SalesLabourGRNGRNGridDetails.Rows[i]["ItemName"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                   SalesLabourGRNGRNGridDetails.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                   SalesLabourGRNGRNGridDetails.Rows[i]["BalQty"] = dGridDetails.Rows[i].Cells["BalQtyOUT"].Value;
                   SalesLabourGRNGRNGridDetails.Rows[i]["ItemIdIN"] = dGridDetails.Rows[i].Cells["ItemIdIN"].Value;
                   SalesLabourGRNGRNGridDetails.Rows[i]["QtyIN"] = dGridDetails.Rows[i].Cells["QtyIN"].Value;
                   SalesLabourGRNGRNGridDetails.Rows[i]["AccpQty"] = dGridDetails.Rows[i].Cells["AccpQty"].Value;
                   SalesLabourGRNGRNGridDetails.Rows[i]["BatchNo"] = dGridDetails.Rows[i].Cells["BatchNo"].Value;
                   SalesLabourGRNGRNGridDetails.Rows[i]["QtyDN"] = dGridDetails.Rows[i].Cells["QtyDN"].Value;
                   SalesLabourGRNGRNGridDetails.Rows[i]["QtyConv"] = dGridDetails.Rows[i].Cells["QtyConv"].Value;
                   SalesLabourGRNGRNGridDetails.Rows[i]["QtyConv"] = dGridDetails.Rows[i].Cells["QtyConv"].Value;
                   //SalesLabourGRNGRNGridDetails.Rows[i]["RejQty"] = dGridDetails.Rows[i].Cells["RejQty"].Value;
                   SalesLabourGRNGRNGridDetails.Rows[i]["RejQtyIn"] = dGridDetails.Rows[i].Cells["RejQtyIn"].Value;
                   SalesLabourGRNGRNGridDetails.Rows[i]["RewQty"] = dGridDetails.Rows[i].Cells["RewQty"].Value;
                   SalesLabourGRNGRNGridDetails.Rows[i]["scrapwt"] = dGridDetails.Rows[i].Cells["scrapwt"].Value;
                   SalesLabourGRNGRNGridDetails.Rows[i]["QtyRecd"] = dGridDetails.Rows[i].Cells["QtyRecd"].Value;
                   SalesLabourGRNGRNGridDetails.Rows[i]["StkQty"] = dGridDetails.Rows[i].Cells["StkQty"].Value;
                   SalesLabourGRNGRNGridDetails.Rows[i]["WONo"] = dGridDetails.Rows[i].Cells["WONo"].Value;
                  // SalesLabourGRNGRNGridDetails.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                   SalesLabourGRNGRNGridDetails.Rows[i]["SlNoOfWONo"] = dGridDetails.Rows[i].Cells["SlNoOfWONo"].Value;
                   SalesLabourGRNGRNGridDetails.Rows[i]["SubConBal"] = dGridDetails.Rows[i].Cells["SubConBal"].Value;
                   SalesLabourGRNGRNGridDetails.Rows[i]["CustomerWONo"] = dGridDetails.Rows[i].Cells["CustomerWONo"].Value;


                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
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
                clsDcInwardsLGrn objDcInwardsLGrn = new clsDcInwardsLGrn();
                clsVDcInwardsLGRN objVDcInwardsLGRN = new clsVDcInwardsLGRN();
                new_flag = false;
                if (objDcInwardsLGrn.CountGRNDetails() == true)
                {
                    Variabl.gViewForm = "FrmDCInwardsLGRN";
                    FrmView cfFrmView = new FrmView();
                    cfFrmView.StartPosition = FormStartPosition.CenterParent;
                    cfFrmView.ShowDialog(this);
                    if (Variabl.gIdSelection == true)
                    {
                        txtDcId.Text = Variabl.gViewValue;
                        objVDcInwardsLGRN = objDcInwardsLGrn.GetSalesLabourGRN((txtDcId.Text).Trim());
                        //cmbPONo.Text =objVDcInwardsLGRN .PONo.ToString();
                        if (objVDcInwardsLGRN.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVDcInwardsLGRN.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVDcInwardsLGRN.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVDcInwardsLGRN.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVDcInwardsLGRN.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVDcInwardsLGRN.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }
                       
                        txtDcId.Text = objVDcInwardsLGRN.DcId.ToString();
                        txtDCNo.Text = objVDcInwardsLGRN.DCNo.ToString();
                        dtpDCNo.Text = objVDcInwardsLGRN.DCDate.ToString();
                        cmbCustId.SelectedValue = objVDcInwardsLGRN.CustId;
                        cmbPONo.Text = objVDcInwardsLGRN.PONo.ToString();
                        dtpPONo.Text = objVDcInwardsLGRN.PONoDate.ToString();
                        //CmbOperations.Text = General.Retrieve_Name("select OperationType from operations where OPNo=" + objVDcInwardsLGRN.Operations + "");
                        CmbOperations.Text = objVDcInwardsLGRN.Operations;
                        cmbAddToStore.Text = General.Retrieve_Name("select StoreName from stores where Id=" + objVDcInwardsLGRN.AdToStore + "");

                        txtGatePass.Text = objVDcInwardsLGRN.GatePass.ToString();
                        txtDrawingName.Text = objVDcInwardsLGRN.DrawingName.ToString();
                        txtDrawingRevNo.Text = objVDcInwardsLGRN.DrawingRevNo.ToString();
                        txtCADModelName.Text = objVDcInwardsLGRN.CADModelName.ToString();
                        dtpCadModel.Value = objVDcInwardsLGRN.CADModeldate;
                        txtRemarksDraw.Text = objVDcInwardsLGRN.RemarksDraw.ToString();

                        cmbTransport.Text = objVDcInwardsLGRN.ModeOfTrans;
                        cmbFromPlace.Text = objVDcInwardsLGRN.FromPlace.ToString();
                        cmbToPlace.Text = objVDcInwardsLGRN.ToPlace.ToString();
                        cmbVehicleNo.Text = objVDcInwardsLGRN.VehicleNo.ToString();
                        txtRemarks.Text = objVDcInwardsLGRN.GRNRemarks.ToString();
                        txtGRNo.Text = objVDcInwardsLGRN.SalesGRNNo.ToString();

                        if (objVDcInwardsLGRN.IsOpenPO == true)
                            chkOpenPO.Checked = true;
                        else
                            chkOpenPO.Checked = false;

                        if (objVDcInwardsLGRN.IsSchedulePO == true)
                            chkScheduledPO.Checked = true;
                        else
                            chkScheduledPO.Checked = false;
                        Variabl.gGrngridchildDcId = objVDcInwardsLGRN.DcId.ToString();
                        Variabl.gCustId = objVDcInwardsLGRN.CustId;
                        Variabl.gSlDcId = (objVDcInwardsLGRN.DcId).ToString();
                        //Variabl.gPoID = General.Retrieve_Id("Select POId from LabPO where PONo = '" + (cmbPONo.Text).Trim() + "'").ToString();
                        //Variabl.gPoNo = Convert.ToInt32(cmbPONo.Text);
                        //Variabl.gGrngridchildPoNo = (cmbPONo.Text).ToString();
                        //Variabl.gGrngridchildDcId = (txtGrnNo.Text).ToString();
                        Variabl.gGrngridchildDcNo = (txtDCNo.Text).ToString();

                        Grid_details((DataTable) dGridDetails.DataSource);
                       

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
        private void funDelete()
        {
            try
            {
                
                clsDcInwardsLGrn objDcInwardsLGrn = new clsDcInwardsLGrn();
                clsVDcInwardsLGRN objVDcInwardsLGRN = new clsVDcInwardsLGRN();
                //getGvDetailsIntoTable();
                objVDcInwardsLGRN = objDcInwardsLGrn.GetSalesLabourGRN((txtDcId.Text).Trim());
                DataTable Table = null;
                DialogResult res = System.Windows.Forms.DialogResult.Yes;  
               if ( General.Chk_Rec_Exist("SELECT * FROM DcIncomingSub WHERE DcId=" + Convert.ToInt32(txtDcId.Text) + " AND BalQty<>Qty ") == true)
               {
                   MessageBox.Show(Form.ActiveForm, "You cannot delete this DC , since some Finished items has been returned back to the customer : " + cmbCustId.SelectedText +" !!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
               }
                else if (General.Chk_Rec_Exist("SELECT * from StoreAddSub WHERE  BalQty <> Qty and Id=(Select StoreAddId from DcIncoming where DcId=" + Convert.ToInt32(txtDcId.Text) + ")") == true)
               {
                   MessageBox.Show(Form.ActiveForm, "Deletion is not Allowed, Since Some material has been issued  after receiving this DC No.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
               }
               else if(General.Chk_Rec_Exist("SELECT * from DcIncoming WHERE  DcId=" + Convert.ToInt32(txtDcId.Text) + " And SCNLabId>0")== true)
               {
                   MessageBox.Show(Form.ActiveForm, "Deletion is not Allowed, Since Some SCN is already made for this DC.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
               }
               else 
                res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (res == DialogResult.Yes)
                {
                    objDcInwardsLGrn.Update_Dele_With_LabPO(txtDcId.Text, General.Retrieve_Id("Select POId from LabPO Where PoNo = '" + cmbPONo.Text + "'"));
                    Table = General.Get_DBRec_Details("Select * from LabPO where POId="+ cmbPONo.SelectedValue);
                    //objDcInwardsLGrn.delete_details_POId_from_DB();
                    objDcInwardsLGrn.delete_details_DcId_from_DB(txtDcId.Text);
                    if (objDcInwardsLGrn.DeleteSalesLabourGRN(txtDcId.Text.Trim()) == true)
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

                //if (objDcInwardsLGrn.chk_for_modi_or_Del("Deletion", objVDcInwardsLGRN) == true)
                //{

                //    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                //    if (res == DialogResult.Yes)
                //    {

                //        objDcInwardsLGrn.update_dele_with_purchPO(objVDcInwardsLGRN);

                //        //objDcInwardsLGrn.delete_STN_rec(objVDcInwardsLGRN);
                //        if (objDcInwardsLGrn.DeleteSalesLabourGRN(txtDcId.Text.Trim()) == true)
                //        {
                //            MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //            funClear();
                //            btnAdd.Enabled = true;
                //        }
                //        else
                //        {
                //            MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                //        }
                //    }
                //}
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
            General.ClearControls(this);

            new_flag = false;
            txtDcId.Text = "";
            txtGRNo.Text = "";
            CmbOperations.Text = "";
            cmbAddToStore.Text = "";
            
            cmbPONo.Text = "";
            cmbCustId.Text = "";
          
            txtDCNo.Text = "";
            txtRemarks.Text = "";
            cmbVehicleNo.Text = "";
            cmbFromPlace.Text = "";
            cmbToPlace.Text = "";
           // SalesLabourGRNGRNGridDetails = General.Clear_Grid("LabPOSub", "DcId");
            dGridDetails.AutoGenerateColumns = false;
            dGridDetails.DataSource = SalesLabourGRNGRNGridDetails;
        }
       
      
      
        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            funClear();
        }
      

       

        private void cmbCustId_SelectionChangeCommitted(object sender, EventArgs e)
        {
            {
                DataTable table;
                string PONo = "";
                if (cmbCustId.SelectedIndex >= 0)
                {

                    General.Load_ComboBox_DispNValue("select * from LabPO where CustId= " + cmbCustId.SelectedValue + " and PoTallyR=false and cancl= false",cmbPONo,"PONo","POId");
                    //txtPaymentTerms.Text = General.Retrieve_Name("Select PayTerm from LabPO where CustId=" + cmbCustId.SelectedValue + "");
                }
               // unfreeze_controls(true);
            }

            {
                if (!string.IsNullOrEmpty(cmbCustId.Text) && cmbCustId.SelectedIndex > -1 && cmbCustId.Text != "System.Data.DataRowView")
                {

                    DataTable Table = General.Get_DBRec_Details("Select * from customer Where CustName = '" + cmbCustId.Text + "'");
                    Variabl.gCustId = Convert.ToInt16(Table.Rows[0]["CustId"]);
                    Variabl.gSalesLabourCustomer= (Table.Rows[0]["CustName"]).ToString();
                }

            }   
        }
        private void cmbPONo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //if (!string.IsNullOrEmpty(cmbPONo.Text) && cmbPONo.SelectedIndex > -1 && cmbPONo.Text != "System.Data.DataRowView")
            if (cmbPONo.SelectedIndex > -1 && cmbPONo.Text != "System.Data.DataRowView")
            {

                //DataRowView row = (DataRowView)cmbPONo.SelectedItem;
                //string PONo = row["PONo"].ToString();
                //Variabl.gPoNo = (Convert.ToInt32(row["PONo"])).ToString();
                //DataRowView row = (DataRowView)cmbPONo.SelectedItem;
                //string PONo = row["PONo"].ToString();
                //Variabl.gPoNo = (Convert.ToInt32(row["PONo"])).ToString();
                //DataTable tab = General.Get_DBRec_Details("select * from Labpo where PONo='" + cmbPONo.Text + "' ");
                //string PoId = tab.Rows[0]["POId"].ToString();
                //if (General.Chk_Rec_Exist("select IsOpenPO from LabPO where POId = " + PoId + "") == true)
                //{
                //    chkOpenPO.Checked = true;
                //}
                //Variabl.gPoNo = Convert.ToInt32(cmbPONo.Text);
                //dtpPONo.Value = Convert.ToDateTime(General.Retrieve_Name("select PODate from LabPO where PONo='" + Variabl.gPoNo + "'"));
                //SalesLabourGRNGRNGridDetails = General.Clear_Grid("LabPOSub", "POId");

            
              
                //DataTable Table = General.Get_DBRec_Details("select * from LabpoSub where POId='" +PoId + "' ");
                //dGridDetails.DataSource = Table;
                //SalesLabourGRNGRNGridDetails.Columns.Add("ItemCode");
                //SalesLabourGRNGRNGridDetails.Columns.Add("ItemName");
                //dGridDetails.AutoGenerateColumns = false;
                //dGridDetails.DataSource = SalesLabourGRNGRNGridDetails;
                if (cmbPONo.SelectedValue != null)
                    dtpPONo.Value = General.Retrieve_Date("Select PODate from LabPO Where POId=" + cmbPONo.SelectedValue);
            }


        }
        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            funDelete();
        }
       
        private void cmbPONo_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cmbPONo.SelectedValue != null)
            //    dtpPONo.Value = General.Retrieve_Date("Select PODate from LabPO Where POId=" + cmbPONo.SelectedValue);

           // IsPoAvail();

        }
        //private void IsPoAvail()
        //{

        //    if (General.Chk_Rec_Exist("Select CustId from labPo where POTally=false and cancl=false and CustId=" + cmbCustId.SelectedValue) == true)
        //    {
        //        PO = true;
        //    }
        //    else
        //    {
        //        PO = false;
        //    }
        //}
        private void chkOpenPO_CheckedChanged(object sender, EventArgs e)
        {
            if (chkOpenPO.Checked == true && chkScheduledPO.Checked == true)
            {
                MessageBox.Show(Form.ActiveForm, "Generally Scheduled PO cannot be a Open PO. Check the PO Type !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                chkScheduledPO.Checked = false;
            }

        }

        private void chkScheduledPO_CheckedChanged(object sender, EventArgs e)
        {
            if (chkOpenPO.Checked == true && chkScheduledPO.Checked == true)
            {
                MessageBox.Show(Form.ActiveForm, "Generally Open PO cannot be a Scheduled PO.  Check the PO Type !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                chkOpenPO.Checked = false;

            }
        }

      

       

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            if (isvalid() == true)
            {
                {
                    Variabl.gGridSlNo = dGridDetails.Rows.Count;
                    Variabl.gPoID = General.Retrieve_Id("Select POId from LabPO where PONo = '" + (cmbPONo.Text).Trim() +"'").ToString();//Convert.ToInt32(cmbPONo.Text).ToString();
                    Variabl.gCustId = Convert.ToInt32(cmbCustId.SelectedValue.ToString());
                   // Variabl.gGRNNo = (txtGrnNo.Text).ToString();
                    Variabl.gGridAddOrUpdate = true;
                    Variabl.gPoNo = Convert.ToInt32(cmbPONo.SelectedValue); //Actuall POId not PONo //Wrong Name by Prashant
                   // Variabl.gGrngridchildPoNo = (cmbPONo.Text).ToString();
                    Variabl.gGrngridchildDcId = (txtDcId.Text).ToString();
                    Variabl.gGrngridchildDcNo = ((txtDCNo.Text).ToString());
                    //for (int i = 0; i < dGridDetails.Rows.Count; i++ )
                    //{
                       // if (dGridDetails.Rows[i].Cells["ItemCodeOUT"]).ValueType  ;
                    //}
                    //Variabl.gGridSlNo = dGridDetails.CurrentRow.Index;
                    chfrmDcInwardsLGRNGridDetails.StartPosition = FormStartPosition.CenterParent;
                    chfrmDcInwardsLGRNGridDetails.ShowDialog(this);
                    





                    if (chfrmDcInwardsLGRNGridDetails.Add == true)
                    {
                        if (chfrmDcInwardsLGRNGridDetails.ItemIdIn > 0)
                        {
                            Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                        }



                    }
                }
            }

        }
            protected internal void Add_Or_Update_Row_Grid(DataTable dGridTable)
            {
            DataTable Table = null;
            DataColumnCollection columns = dGridTable.Columns;
            if (columns.Contains("ItemCodeIn") == false)
            {
                dGridTable.Columns.Add("ItemCodeIn");
                

            }
            if (columns.Contains("ComponentSlNo") == false)
            {
                dGridTable.Columns.Add("ComponentSlNo");


            }


            if (columns.Contains("ItemCodeOut") == false)
            {
                dGridTable.Columns.Add("ItemCodeOut");


            }
            if (columns.Contains("InwardInspectionId") == false)
            {
                dGridTable.Columns.Add("InwardInspectionId");


            }
            if (columns.Contains("SCNLabId") == false)
            {
                dGridTable.Columns.Add("SCNLabId");


            }


            Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + chfrmDcInwardsLGRNGridDetails.ItemIdIn);
            DataRow dRow;
            if (Variabl.gGridAddOrUpdate == true)
            {
                // Add Values to the new row ...
                dRow = dGridTable.NewRow();
                dRow["InwardInspectionId"] = "0";
                dRow["SCNLabId"] = "0";

            }
            else
            {
                //dGridDetails.Rows[].Selected = true;
                dRow = dGridTable.Rows[Variabl.gGridSlNo - 1];
            }



            dRow["SlNo"] = chfrmDcInwardsLGRNGridDetails.SLNO;
            dRow["DcId"] = txtDcId.Text;
            if (columns.Contains("RawMaterialId") == false)
            {
                dGridTable.Columns.Add("RawMaterialId");


            }

            if (columns.Contains("ForPartId") == false)
            {
                dGridTable.Columns.Add("ForPartId");


            }
            if (columns.Contains("RawMaterialDtls") == false)
            {
                dGridTable.Columns.Add("RawMaterialDtls");


            }
            if (columns.Contains("SlNoOfWONo") == false)
            {
                dGridTable.Columns.Add("SlNoOfWONo");


            }
            if (columns.Contains("Rate") == false)
            {
                dGridTable.Columns.Add("Rate");


            }
            if (columns.Contains("DcRowRem") == false)
            {
                dGridTable.Columns.Add("DcRowRem");


            }
            if (columns.Contains("ItemId") == false)
            {
                dGridTable.Columns.Add("ItemId");


            }
            if (columns.Contains("ForPartcode") == false)
            {
                dGridTable.Columns.Add("ForPartcode");


            }





            dRow["ForPartId"] = chfrmDcInwardsLGRNGridDetails.ForPartId;
            dRow["ForPartcode"] = General.Retrieve_Name("Select ItemCode from Item where ItemId =" + chfrmDcInwardsLGRNGridDetails.ForPartId + " ");


            dRow["RawMaterialId"] = chfrmDcInwardsLGRNGridDetails.ItemIdIn;
            dRow["ItemCodeIn"] = General.Retrieve_Name("Select ItemCode from Item where ItemId =" + chfrmDcInwardsLGRNGridDetails.ItemIdIn + " "); 
            dRow["QtyIn"] = chfrmDcInwardsLGRNGridDetails.QtyIn;
            dRow["BatchNo"] = chfrmDcInwardsLGRNGridDetails.BatchNo;
            dRow["ComponentSlNo"] = chfrmDcInwardsLGRNGridDetails.ComponentSlno;


            DataTable ItemDesc = General.Get_DBRec_Details("Select * from DcIncomingSubItemDesc Where DcId = " + txtDcId.Text + " and ItemId =" + chfrmDcInwardsLGRNGridDetails.ForPartId + " and BatchNo = '" + chfrmDcInwardsLGRNGridDetails.BatchNo + "'  ");
            if (ItemDesc.Rows.Count>0)
            {
                //dRow["BatchNo"] = ItemDesc.Rows[0]["BatchNo"].ToString();
                //dRow["RawMaterialDtls"] = chfrmDcInwardsLGRNGridDetails.RawMaterial;
                //General.Retrieve_Name("Select ItemName from Item where ItemId =" + ItemDesc.Rows[0]["RMSpecification"] + " ");

                dRow["RawMaterialDtls"] = General.Retrieve_Name("Select ItemCode from Item where ItemId =" + ItemDesc.Rows[0]["RMSpecification"] + " "); //ItemDesc.Rows[0]["RMSpecification"].ToString();
                dRow["Length"] = ItemDesc.Rows[0]["Length"].ToString();
                dRow["Width"] = ItemDesc.Rows[0]["Width"].ToString();
                dRow["Thickness"] = ItemDesc.Rows[0]["Thickness"].ToString();
                //dRow["Difference"] = chfrmDcInwardsLGRNGridDetails.Difference;
            }
            dRow["Rate"] = chfrmDcInwardsLGRNGridDetails.Rate;
            dRow["ItemId"] = chfrmDcInwardsLGRNGridDetails.ItemIdOut;
            dRow["ItemCodeOut"] = General.Retrieve_Name("Select ItemCode from Item where ItemId =" + chfrmDcInwardsLGRNGridDetails.ItemIdOut + " ");
            dRow["Qty"] = chfrmDcInwardsLGRNGridDetails.QtyOut;
            
            dRow["WONo"] = chfrmDcInwardsLGRNGridDetails.WoNo;
            dRow["DcRowRem"] = chfrmDcInwardsLGRNGridDetails.Remarks;
            //dRow["Width"] = chfrmDcInwardsLGRNGridDetails.Width;
            //dRow["Thickness"] = chfrmDcInwardsLGRNGridDetails.Thickness;
            //dRow["Difference"] = chfrmDcInwardsLGRNGridDetails.Difference;
            //dRow["ItemName"] = chfrmDcInwardsLGRNGridDetails.ItemName;
            //dRow["ItemId"] = chfrmDcInwardsLGRNGridDetails.ItemId;
            //dRow["ItemCode"] = chfrmDcInwardsLGRNGridDetails.ItemCode;
           
            //dRow["Qty"] = chfrmDcInwardsLGRNGridDetails.Qty;
            //dRow["DNQty"] = chfrmDcInwardsLGRNGridDetails.QtyDN;
            //
            //
            //double AQty = chfrmDcInwardsLGRNGridDetails.QtyIn;
            //double BQty = chfrmDcInwardsLGRNGridDetails.PoBalQTy;
            //double CQty = BQty - AQty;
            
            dRow["POBalQty"] = chfrmDcInwardsLGRNGridDetails.PoBalQTy;
            dRow["BalQtyForRCPlanning"] = chfrmDcInwardsLGRNGridDetails.QtyIn;
            //dRow["BalqtyOut"] = chfrmDcInwardsLGRNGridDetails.BalQTyOut;
            //dRow["RejQty"] = chfrmDcInwardsLGRNGridDetails.rejQty;
            dRow["TargetDate"] = chfrmDcInwardsLGRNGridDetails.TargetDate;
            dRow["SlNoOfWONo"] = chfrmDcInwardsLGRNGridDetails.ItemSlNo;
            dRow["CustomerWONo"] = chfrmDcInwardsLGRNGridDetails.CustomerWoNo;
            
            if (Variabl.gGridAddOrUpdate == true)
            {

                dGridTable.Rows.Add(dRow);

            }
            dGridDetails.DataSource = dGridTable;
        }

          private void dGridDetails_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
          {
            //if (e.RowIndex == -1 && (e.ColumnIndex == 0 || e.ColumnIndex == 1 || e.ColumnIndex == 2 || e.ColumnIndex == 15 || e.ColumnIndex == 20))
            //{
            //    e.PaintBackground(e.CellBounds, true);
            //    e.Graphics.TranslateTransform(e.CellBounds.Left, e.CellBounds.Bottom);
            //    e.Graphics.RotateTransform(270);
            //    e.Graphics.DrawString(e.FormattedValue.ToString(), e.CellStyle.Font, Brushes.White, 5, 5);
            //    e.Graphics.ResetTransform();
            //    e.Handled = true;

            //}
        }
        private void dGridDetails_Paint(string DispStr, int ColumnIndex, PaintEventArgs e)
        {
            //// var DispStr = "Part Envolope";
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
        private void btnEditRow_Click(object sender, EventArgs e)
        {
            if ((dGridDetails.CurrentRow.Index <= -1))
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gPoID = General.Retrieve_Id("Select POId from LabPO where PONo = '" + (cmbPONo.Text).Trim() + "'").ToString(); //Convert.ToInt32(cmbPONo.Text).ToString();
            Variabl.gCustId = Convert.ToInt32(cmbCustId.SelectedValue.ToString());
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value);
            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            
                // Variabl.gGrngridchildDcId = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["DcId "].Value).ToString();
                // Variabl.gGrngridchildPoNo = (cmbPONo.Text).ToString();
            Variabl.gGrngridchildDcId = (Convert.ToInt32(txtDcId.Text)).ToString();
            Variabl.gGrngridchildDcNo = (txtDCNo.Text).ToString();
            chfrmDcInwardsLGRNGridDetails.StartPosition = FormStartPosition.CenterParent;
            

            chfrmDcInwardsLGRNGridDetails.ShowDialog(this);
            if (chfrmDcInwardsLGRNGridDetails.ItemIdOut > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);

                //if (dGridDetails.Columns.Contains("RawMaterialDtls") == true)
                //{
                //    dGridDetails.Columns.Add(RawMaterialDtls);


                //}

                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    int tItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
                    DataTable table = new DataTable();
                    table = General.Get_DBRec_Details("Select * from item where ItemId =" + tItemId + "");
                    //if (table.Rows.Count > 0)
                    //{


                    //    dGridDetails.Rows[i].Cells["RawMaterialDtls"].Value = table.Rows[0]["ItemName"].ToString();


                    //}
                }
                    }
        }
        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            clsDcInwardsLGrn objDcInwardsLGrn = new clsDcInwardsLGrn();
            clsVDcInwardsLGRN objVDcInwardsLGRN = new clsVDcInwardsLGRN();
            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {
                //if (btnAdd.Enabled == false)
                //{
                    //if (General.Chk_Rec_Exist("Select * from DcIncomingSub where DcId = " + Variabl.gDcId + " and SCNId <> null ") == true)
                    {
                        Variabl.gDcIdGrid = (txtDcId.Text).ToString();
                        Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
                        General.Insert_Update_Delete("Delete from DcIncomingSub where DcId = " + Variabl.gDcIdGrid + " and ForPartId = " + Variabl.gGridRowItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString()  );

                        SalesLabourGRNGRNGridDetails = objDcInwardsLGrn.GetGridSalesLabourGRN(txtDcId.Text.Trim());

                        dGridDetails.DataSource = SalesLabourGRNGRNGridDetails;
                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            int tItemId = Convert.ToInt32(SalesLabourGRNGRNGridDetails.Rows[i]["ForPartId"]);
                            DataTable table = new DataTable();
                            table = objDcInwardsLGrn.LoadItemCodeName_IN(tItemId);

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"];
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"];

                            }

                        }


                    }
                    //else
                    //{
                    //    MessageBox.Show(Form.ActiveForm, "You Cannot delete this Row As SCN already done on this item", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //    return;
                    //}
                }
                //else
                //{
                //    SalesLabourGRNGRNGridDetails = General.Clear_Grid("DcIncomingSub", "DcId ");

                //    dGridDetails.AutoGenerateColumns = false;
                //    dGridDetails.DataSource = SalesLabourGRNGRNGridDetails;
                //}

            
        }

       
        private void WorkOrder_Generation()
        {
            string  WorkOrderNo = "";
            string Slno = "";
            string tmpyear = "";
            string CustCode= "";
            int ItemId = 0;
            string CompRefCode= "";
            //Dim i As Integer
            //Dim j As Integer
            int tmp = 0;
            int tmp1 = 0;
            string OPCode= "";
            string nt= "";
            string Ref= "";
            string cmpref = "";
            string strWoNo= "";
            string WorkOrderNoFromMfg= "";
            string SLNO2 = "";
            string SlWo;
            int DcId;
            int ItemIdIn;
            string BatchNo;
            int InwardInspectionId;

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
                if(WorkOrderNoFromMfg != "")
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
                WorkOrderNo = General.Retrieve_Name("Select WONO from DcIncomingSub where DcId = " + Convert.ToInt32(txtDcId.Text) + " And SlNo=(select Max(SlNo) from DcIncomingSub where WONo <> '' And DcId =" + Convert.ToInt32(txtDcId.Text) + " )");
                //if (WorkOrderNo != "")
                //{
                strWoNo = WorkOrderNo.Substring(0, 1);
              
                Slno = (Convert.ToDouble(strWoNo)).ToString();
                    
                //}
            }

            string SearchedItemCode = "";
            for (int i = 0; i < dGridDetails.Rows.Count ; i++)
            {
                string CurrentItemCode = "";
                int count = 0;
                //int TestPos = 0;
                //tmpyear = Right(clsobj.get_FinYear(Date) + 1, 2)

               // tmpyear = Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Substring(Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Length - 2);
                CurrentItemCode = dGridDetails.Rows[i].Cells["ItemCodeOUT"].Value.ToString();
                tmp = 0;
                count = 0;
                if (SearchedItemCode.Contains(CurrentItemCode) ==false)
                {
                    SearchedItemCode = SearchedItemCode + CurrentItemCode + ",";
                    for (int j = 0; j < dGridDetails.Rows.Count; j++)
                    {
                        if(CurrentItemCode == dGridDetails.Rows[j].Cells["ItemCodeOUT"].Value.ToString())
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
                                dGridDetails.Rows[k].Cells["ItemSlNo"].Value = Slno ;
                            }
                        }
                    }
                }

            }

            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                ItemId = General.Retrieve_Id("select ItemId from Item where ItemCode='" + dGridDetails.Rows[i].Cells["ItemCodeOUT"].Value + "'");
                CustCode = General.Retrieve_Name("select CustReff from Customer where CustId =" + cmbCustId.SelectedValue + "");
                //CompRefCode = General.Retrieve_Name("select CompRefCode from ItemSub where ItemId =" + ItemId + " and NameId = " + cmbCustId.SelectedValue + " And ClassId=1");
                CompRefCode = General.Retrieve_Name("select CompRefNo from Item where ItemId =" + ItemId);
                OPCode = General.Retrieve_Name("select OPCode from operations where OPNo = "+ CmbOperations.SelectedValue +"");
                tmpyear =(Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Substring(Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Length - 2));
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

                Ref = General.Retrieve_Name("select CustReff from Customer where CustId =" + cmbCustId.SelectedValue + "");
                //cmpref = CompRefCode.Substring(CompRefCode.Length - 4);

              
            }
           

           
        }

       

     //    msflex.FormatString = " SlNo |       Item Code/Part No. - IN            |  Qty-IN  | Rej Qty | Item Code/Part No. - OUT | Qty-OUT |Remarks |Bal.QtyOUT | PO Rate  | PO Due Date | PO Bal.Qty |BatchNo| WO No    | FT Code     | ItemSlNo | Length   | Width   |Thickness   | Difference    "
     //                         ''00                 1                                 2     3          4                                   5       6            7            8             9                            10     11                        12           13         14              15         16               17        18            19
     //msflex.FormatString = " SlNo |       Item Code/Part No. - IN            |  Qty-IN  | BatchNo | RawMaterial Details                       | Width   |Thickness | Difference |  PO Rate |   Item Code/Part No. - OUT|   Qty-OUT |         WO No          |  FT Code |   Remarks  | Target Date | PO Bal.Qty  | Bal.QtyOUT  | Rej Qty  | ItemSlNo   | CustomerWONo "

        protected internal void Grid_details(DataTable dGridTable)
        {
            DataTable Table = null;
            clsDcInwardsLGrn objDcInwardsLGrn = new clsDcInwardsLGrn();
            clsVDcInwardsLGRN objVDcInwardsLGRN = new clsVDcInwardsLGRN();
            DataTable table = new DataTable();
            //table = General.Get_DBRec_Details("select * from DCIncomingSub where DcId = " + Convert.ToInt32(txtDcId.Text) + "");
            table = General.Get_DBRec_Details("select * from DCIncomingSub where DcId = " + Convert.ToInt32(txtDcId.Text) + " order by SlNo");

            //table.Columns.Add("ItemCodeIn");
            //table.Columns.Add("ItemCodeOut");
            double SlNo = 0;
            DataRow dRow;
            //if (Variabl.gGridAddOrUpdate == true)
            //{
            // Add Values to the new row ...

            //}
            //else
            //{
            //   dRow = ((dGridDetails.SelectedCells[i].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            //}

            for (int i = 0; i < table.Rows.Count; i++)
            {


                SlNo = Convert.ToDouble(table.Rows[i]["SlNo"]);


                DataColumnCollection columns = dGridTable.Columns;
                if (columns.Contains("ItemCodeIn") == false)
                {
                    dGridTable.Columns.Add("ItemCodeIn");


                }

                if (columns.Contains("ItemCodeOut") == false)
                {
                    dGridTable.Columns.Add("ItemCodeOut");


                }

                if (columns.Contains("ForPartId") == false)
                {
                    dGridTable.Columns.Add("ForPartId");


                }
                if (columns.Contains("ForPartcode") == false)
                {
                    dGridTable.Columns.Add("ForPartcode");


                }
                if (columns.Contains("RawMaterialId") == false)
                {
                    dGridTable.Columns.Add("RawMaterialId");


                }
                if (columns.Contains("ItemId") == false)
                {
                    dGridTable.Columns.Add("ItemId");


                }
                if (columns.Contains("ComponentSlNo") == false)
                {
                    dGridTable.Columns.Add("ComponentSlNo");


                }





                if (Convert.ToInt32(table.Rows[i]["SlNo"]) == SlNo)
                {
                    dRow = dGridTable.NewRow();
                }
                else
                {
                    //dRow = ((dGridDetails.SelectedCells[dGridDetails.RowCount-1].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
                    if (dGridDetails.Rows.Count > 0 && dGridTable.Rows.Count > 0)
                    {
                        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Selected = true;
                        dRow = ((DataRowView)dGridDetails.SelectedRows[0].DataBoundItem).Row;
                    }
                    else
                    {
                        dRow = dGridTable.NewRow();
                    }
                }


                if (Convert.ToInt32(table.Rows[i]["SlNo"]) == SlNo)
                {

                    dRow["SlNo"] = Convert.ToInt32(Convert.IsDBNull(table.Rows[i]["SlNo"]) ? "0" : table.Rows[i]["SlNo"]);
                    dRow["DcId"] = Convert.ToInt32(Convert.IsDBNull(table.Rows[i]["DcId"]) ? "0" : table.Rows[i]["DcId"]);
                    //dRow["ItemIdIn"] = Convert.ToInt32(Convert.IsDBNull(table.Rows[i]["ItemIdIN"]) ? "0" : table.Rows[i]["ItemIdIN"]);
                    dRow["ItemCodeIn"] = General.Retrieve_Name("select ItemCode from Item where ItemId =" + Convert.ToInt32(table.Rows[i]["RawMaterialId"]));
                    dRow["QtyIn"] = Convert.ToInt32(Convert.IsDBNull(table.Rows[i]["QtyIN"]) ? "0" : table.Rows[i]["QtyIN"]);
                    dRow["DcRowRem"] = (Convert.IsDBNull(table.Rows[i]["DcRowRem"]) ? "" : table.Rows[i]["DcRowRem"]).ToString();
                    dRow["BatchNo"] = (Convert.IsDBNull(table.Rows[i]["BatchNo"]) ? "" : table.Rows[i]["BatchNo"]).ToString();
                    dRow["InwardInspectionId"] = Convert.ToInt32(Convert.IsDBNull(table.Rows[i]["InwardInspectionId"]) ? "0" : table.Rows[i]["InwardInspectionId"]);
                    dRow["SCNLabId"] = Convert.ToInt32(Convert.IsDBNull(table.Rows[i]["SCNLabId"]) ? "0" : table.Rows[i]["SCNLabId"]);

                    dRow["WONo"] = (Convert.IsDBNull(table.Rows[i]["WONo"]) ? "" : table.Rows[i]["WONo"]).ToString();
                    dRow["ComponentSlNo"] = (Convert.IsDBNull(table.Rows[i]["ComponentSlNo"]) ? "" : table.Rows[i]["ComponentSlNo"]).ToString();

                }
                else
                {

                    //dRow["SlNo"] = table.Rows[i]["SlNo"]; // Convert.IsDBNull(table.Rows[i]["SlNo"]) ? "0" : 
                    dRow["ItemId"] = Convert.ToInt32(Convert.IsDBNull(table.Rows[i]["ForPartId"]) ? "0" : table.Rows[i]["ForPartId"]);
                    dRow["ItemCodeOUT"] = General.Retrieve_Name("select ItemCode from Item where ItemId =" + Convert.ToInt32(table.Rows[i]["ForPartId"])).ToString();
                    dRow["Qty"] = Convert.ToDouble(Convert.IsDBNull(table.Rows[i]["Qty"]) ? "0" : (table.Rows[i]["Qty"]));

                    dRow["BalQty"] = Convert.ToDouble(Convert.IsDBNull(table.Rows[i]["BalQty"]) ? "0" : table.Rows[i]["BalQty"]);
                    dRow["TargetDate"] = Convert.IsDBNull(table.Rows[i]["TargetDate"]) ? DBNull.Value : table.Rows[i]["TargetDate"];
                    DataTable ItemDesc = General.Get_DBRec_Details("Select * from DcIncomingSubItemDesc Where DcId = " + txtDcId.Text + " and ItemId =" + table.Rows[i]["ForPartId"] + " ");
                    if (ItemDesc.Rows.Count > 0)
                    {
                        //dRow["BatchNo"] = ItemDesc.Rows[0]["BatchNo"].ToString();
                        dRow["RawMaterialDtls"] = General.Retrieve_Name("select ItemCode from Item where ItemId =" + ItemDesc.Rows[0]["RMSpecification"].ToString());
                        dRow["Length"] = ItemDesc.Rows[0]["Length"].ToString();
                        dRow["Width"] = ItemDesc.Rows[0]["Width"].ToString();
                        dRow["Thickness"] = ItemDesc.Rows[0]["Thickness"].ToString();
                        //dRow["Difference"] = chfrmDcInwardsLGRNGridDetails.Difference;
                    }
                    //dRow["RawMaterialDtls"] = Convert.ToString(Convert.IsDBNull(table.Rows[i]["RawMaterialDtls"]) ? "0" : table.Rows[i]["RawMaterialDtls"]);
                    //dRow["Width"] = Convert.ToDouble(Convert.IsDBNull(table.Rows[i]["Width"]) ? "0" : table.Rows[i]["Width"]);
                    //dRow["Thickness"] = Convert.ToDouble(Convert.IsDBNull(table.Rows[i]["Thickness"]) ? "0" : table.Rows[i]["Thickness"]);
                    //dRow["Difference"] = Convert.ToDouble(Convert.IsDBNull(table.Rows[i]["Difference"]) ? "0" : table.Rows[i]["Difference"]);

                    dRow["ForPartId"] = Convert.ToInt32(Convert.IsDBNull(table.Rows[i]["ForPartId"]) ? "0" : table.Rows[i]["ForPartId"]);
                    dRow["ForPartcode"] = General.Retrieve_Name("select ItemCode from Item where ItemId =" + Convert.ToInt32(table.Rows[i]["ForPartId"]));
                    dRow["RawMaterialId"]= Convert.ToInt32(Convert.IsDBNull(table.Rows[i]["RawMaterialId"]) ? "0" : table.Rows[i]["RawMaterialId"]);

                    dRow["SlNoOfWONo"] = Convert.ToString(Convert.IsDBNull(table.Rows[i]["SlNoOfWONo"]) ? "0" : table.Rows[i]["SlNoOfWONo"]);
                    dRow["CustomerWONo"] = Convert.ToString(Convert.IsDBNull(table.Rows[i]["CustomerWONo"]) ? "0" : table.Rows[i]["CustomerWONo"]);
                    dRow["ComponentSlNo"] = Convert.ToString(Convert.IsDBNull(table.Rows[i]["ComponentSlNo"]) ? "0" : table.Rows[i]["ComponentSlNo"]);
                    //dRow["PORate"] = ;
                    int POId = General.Retrieve_Id("Select POId from LabPO where PONo = '" + cmbPONo.Text + "'");
                    dRow["POBalQty"] = Convert.ToDouble(General.Retrieve_Name("select QtyToReci from LabPosub where POId=" + POId + " And ItemId=" + table.Rows[i]["ForPartId"] + ""));


                }

                if (!Convert.IsDBNull(dRow["SlNo"]) && Convert.ToInt32(dRow["SlNo"]) == SlNo)
                {
                    dGridTable.Rows.Add(dRow);
                }

                dGridDetails.DataSource = dGridTable;





            }
            //dGridDetails.Rows[dGridDetails.Rows.Count - 1].Selected = false;
        }

        private void cmbPONo_TextChanged(object sender, EventArgs e)
        {
            //if (cmbPONo.Text != "" & cmbPONo.Text.Contains("System.Data")==false)
            //    dtpPONo.Value = General.Retrieve_Date("Select PODate from LabPO Where POId=" + cmbPONo.Text);
        }

        private void NewWorkOrder_Generation( int cRowindex)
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
            int DcId;
            int ItemIdIn;
            string BatchNo;
            int InwardInspectionId;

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
                WorkOrderNoFromMfg = General.Retrieve_Name("Select PPCS.FTWoNo from productionplanningsub PPCS,productionplanning PPC where PPCS.RCPId = (select Max(PPC.RCPId) from productionplanningsub PPCS,productionplanning PPC where PPC.RCPId = PPCS.RCPId and PPC.TypeOfPPC = 1 and PPCS.FTWoNo <> '') And PPCS.SlNo = (select Max(PPCS.SlNo) from productionplanningsub PPCS,productionplanning PPC where PPCS.FTWoNo <> '') And PPC.RCPId = (select Max(PPC.RCPId) from productionplanningsub PPCS,productionplanning PPC where PPC.RCPId = PPCS.RCPId and PPC.TypeOfPPC = 1 and PPCS.FTWoNo <> '')");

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
                WorkOrderNo = General.Retrieve_Name("Select WONO from DcIncomingSub where DcId = " + Convert.ToInt32(txtDcId.Text) + " And SlNo=(select Max(SlNo) from DcIncomingSub where WONo <> '' And DcId =" + Convert.ToInt32(txtDcId.Text) + " )");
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
                tmp = 0;
                count = 0;
                if (SearchedItemCode.Contains(CurrentItemCode) == false)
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
                        DcId = (Convert.ToInt32(txtDcId.Text));
                        ItemIdIn = Convert.ToInt32(dGridDetails.Rows[k].Cells["ItemId"].Value);
                        BatchNo = dGridDetails.Rows[k].Cells["BatchNo"].Value.ToString();
                        InwardInspectionId = General.Retrieve_Id("select InwardInspectionId from dcincomingsub where ForPartId = " + ItemIdIn + " and DcId = " + DcId + " and BatchNo = '" + BatchNo + "' ");
                        if (InwardInspectionId > 0 && dGridDetails.Rows[k].Cells["ItemSlNo"].Value.ToString() == "0")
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

            }

            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {

                ItemId = General.Retrieve_Id("select ItemId from Item where ItemCode='" + dGridDetails.Rows[i].Cells["ItemCodeOUT"].Value + "'");
                CustCode = General.Retrieve_Name("select CustReff from Customer where CustId =" + cmbCustId.SelectedValue + "");
                //CompRefCode = General.Retrieve_Name("select CompRefCode from ItemSub where ItemId =" + ItemId + " and NameId = " + cmbCustId.SelectedValue + " And ClassId=1");
                CompRefCode = General.Retrieve_Name("select CompRefNo from Item where ItemId =" + ItemId);
                OPCode = General.Retrieve_Name("select OPCode from operations where OPNo = " + CmbOperations.SelectedValue + "");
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
                    DcId = (Convert.ToInt32(txtDcId.Text));
                    ItemIdIn = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
                    BatchNo = dGridDetails.Rows[i].Cells["BatchNo"].Value.ToString();
                    InwardInspectionId = General.Retrieve_Id("select InwardInspectionId from dcincomingsub where ForPartId = " + ItemIdIn + " and DcId = " + DcId + " and BatchNo = '" + BatchNo + "' ");
                    if (InwardInspectionId > 0 && dGridDetails.Rows[i].Cells["WONo"].Value.ToString() == "" )
                    {
                        dGridDetails.Rows[i].Cells["WONo"].Value = dGridDetails.Rows[i].Cells["ItemSlNo"].Value + "-" + tmpyear + CompRefCode;
                    }

                    //dGridDetails.Rows[i].Cells["WONo"].Value = dGridDetails.Rows[i].Cells["ItemSlNo"].Value + "-" + tmpyear + CompRefCode ;
                }

                if ((dGridDetails.Rows[i].Cells["BatchNo"].Value).ToString() == "")
                {
                    dGridDetails.Rows[i].Cells["BatchNo"].Value = "NO TRACE";
                }

                Ref = General.Retrieve_Name("select CustReff from Customer where CustId =" + cmbCustId.SelectedValue + "");
                //cmpref = CompRefCode.Substring(CompRefCode.Length - 4);


            }




        }

        private void btnWoNo_Click(object sender, EventArgs e)
        {
            if ((dGridDetails.CurrentRow.Index <= -1))
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }

            int DcId = (Convert.ToInt32(txtDcId.Text));
            int ItemId =Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            string BatchNo = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BatchNo"].Value.ToString();
            int InwardInspectionId = General.Retrieve_Id("select InwardInspectionId from dcincomingsub where ForPartId = " + ItemId + " and DcId = " + DcId + " and BatchNo = '" + BatchNo + "' "); 
            if(InwardInspectionId > 0)
            {
                NewWorkOrder_Generation(dGridDetails.CurrentRow.Index);
                //WorkOrder_Generation();
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "InwardInspection is not done for this BatchNo", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                
            }
        }

        private void cmbCustId_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtDcId_TextChanged(object sender, EventArgs e)
        {

        }
    }


    //protected internal void Grid_details(DataTable dGridTable)
    //{
    //    DataTable Table = null;
    //    clsDcInwardsLGrn objDcInwardsLGrn = new clsDcInwardsLGrn();
    //    clsVDcInwardsLGRN objVDcInwardsLGRN = new clsVDcInwardsLGRN();
    //    DataTable table = new DataTable();
    //    //table = General.Get_DBRec_Details("select * from DCIncomingSub where DcId = " + Convert.ToInt32(txtDcId.Text) + "");
    //    table = General.Get_DBRec_Details("select * from DCIncomingSub where DcId = " + Convert.ToInt32(txtDcId.Text) + " order by SlNo");

    //    //table.Columns.Add("ItemCodeIn");
    //    //table.Columns.Add("ItemCodeOut");
    //    double SlNo = 0;

    //    //if (Variabl.gGridAddOrUpdate == true)
    //    //{
    //    // Add Values to the new row ...

    //    //}
    //    //else
    //    //{
    //    //   dRow = ((dGridDetails.SelectedCells[i].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
    //    //}

    //    for (int i = 0; i < table.Rows.Count; i++)
    //    {
    //         DataRow dRow;

    //        SlNo = Convert.ToDouble(table.Rows[i]["SlNo"]);


    //        DataColumnCollection columns = dGridTable.Columns;
    //        if (columns.Contains("ItemCodeIn") == false)
    //        {
    //            dGridTable.Columns.Add("ItemCodeIn");


    //        }

    //        if (columns.Contains("ItemCodeOut") == false)
    //        {
    //            dGridTable.Columns.Add("ItemCodeOut");


    //        }

    //        if (Convert.ToInt32(table.Rows[i]["SlNo"]) == SlNo)
    //        {
    //            dRow = dGridTable.NewRow();
    //        }
    //        else
    //        {
    //            dRow = ((dGridDetails.SelectedCells[i].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
    //        }


    //        if (Convert.ToInt32(table.Rows[i]["SlNo"]) == SlNo)
    //        {

    //            dRow["SlNo"] = Convert.ToInt32(Convert.IsDBNull(table.Rows[i]["SlNo"]) ? "0" : table.Rows[i]["SlNo"]);
    //            dRow["DcId"] = Convert.ToInt32(Convert.IsDBNull(table.Rows[i]["DcId"]) ? "0" : table.Rows[i]["DcId"]);
    //            dRow["ItemIdIn"] = Convert.ToInt32(Convert.IsDBNull(table.Rows[i]["ItemIdIN"]) ? "0" : table.Rows[i]["ItemIdIN"]);
    //            dRow["ItemCodeIn"] = General.Retrieve_Name("select ItemCode from Item where ItemId =" + Convert.ToInt32(table.Rows[i]["ItemIdIN"]));
    //            dRow["QtyIn"] = Convert.ToInt32(Convert.IsDBNull(table.Rows[i]["QtyIN"]) ? "0" : table.Rows[i]["QtyIN"]);
    //            dRow["DcRowRem"] = (Convert.IsDBNull(table.Rows[i]["DcRowRem"]) ? "" : table.Rows[i]["DcRowRem"]).ToString();
    //            dRow["BatchNo"] = (Convert.IsDBNull(table.Rows[i]["BatchNo"]) ? "" : table.Rows[i]["BatchNo"]).ToString();

    //            dRow["WONo"] = (Convert.IsDBNull(table.Rows[i]["WONo"]) ? "" : table.Rows[i]["WONo"]).ToString();

    //        }
    //         if (Convert.ToInt32(dRow["SlNo"]) == SlNo)
    //        {
    //            dGridTable.Rows.Add(dRow);
    //        }

    //        dGridDetails.DataSource = dGridTable;

    //    }
    //    for (int i = 0; i < table.Rows.Count; i++)
    //    {

    //        foreach(DataRow dRow in dGridTable.Rows)
    //        {


    //                SlNo = Convert.ToDouble(table.Rows[i]["SlNo"]);
    //                if (Convert.ToInt32(table.Rows[i]["SlNo"]) != SlNo)
    //                {

    //                    //dRow["SlNo"] = table.Rows[i]["SlNo"]; // Convert.IsDBNull(table.Rows[i]["SlNo"]) ? "0" : 
    //                    dRow["ItemId"] = Convert.ToInt32(Convert.IsDBNull(table.Rows[i]["ItemId"]) ? "0" : table.Rows[i]["ItemId"]);
    //                    dRow["ItemCodeOUT"] = General.Retrieve_Name("select ItemCode from Item where ItemId =" + Convert.ToInt32(table.Rows[i]["ItemId"])).ToString();
    //                    dRow["Qty"] = Convert.ToDouble(Convert.IsDBNull(table.Rows[i]["Qty"]) ? "0" : (table.Rows[i]["Qty"]));

    //                    dRow["BalQty"] = Convert.ToDouble(Convert.IsDBNull(table.Rows[i]["BalQty"]) ? "0" : table.Rows[i]["BalQty"]);
    //                    dRow["TargetDate"] = Convert.ToDateTime(Convert.IsDBNull(table.Rows[i]["TargetDate"]) ? "0" : table.Rows[i]["TargetDate"]);
    //                    dRow["RawMaterialDtls"] = Convert.ToString(Convert.IsDBNull(table.Rows[i]["RawMaterialDtls"]) ? "0" : table.Rows[i]["RawMaterialDtls"]);
    //                    dRow["Width"] = Convert.ToDouble(Convert.IsDBNull(table.Rows[i]["Width"]) ? "0" : table.Rows[i]["Width"]);
    //                    dRow["Thickness"] = Convert.ToDouble(Convert.IsDBNull(table.Rows[i]["Thickness"]) ? "0" : table.Rows[i]["Thickness"]);
    //                    dRow["Difference"] = Convert.ToDouble(Convert.IsDBNull(table.Rows[i]["Difference"]) ? "0" : table.Rows[i]["Difference"]);
    //                    dRow["SlNoOfWONo"] = Convert.ToString(Convert.IsDBNull(table.Rows[i]["SlNoOfWONo"]) ? "0" : table.Rows[i]["SlNoOfWONo"]);
    //                    dRow["CustomerWONo"] = Convert.ToString(Convert.IsDBNull(table.Rows[i]["CustomerWONo"]) ? "0" : table.Rows[i]["CustomerWONo"]);
    //                    //dRow["PORate"] = ;
    //                    int POId = General.Retrieve_Id("Select POId from LabPO where PONo = '" + cmbPONo.Text + "'");
    //                    dRow["POBalQty"] = Convert.ToDouble(General.Retrieve_Name("select QtyToReci from LabPosub where POId=" + POId + " And ItemId=" + table.Rows[i]["ItemId"] + ""));
    //                }
    //                dGridDetails.DataSource = dGridTable;
    //            }


    //        }






    //    }









}

