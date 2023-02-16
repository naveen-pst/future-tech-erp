using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
namespace eTrans.Forms
{
    public partial class frmMachine : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;

        public frmMachine()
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
            lblAlternateMachines.Visible = false;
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

                    grpItem.Enabled = false;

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
                   
                    grpItem.Enabled = true;

                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpItem.Enabled = false;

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

                    grpItem.Enabled = true;
                    lblAlternateMachines.Visible = true;
                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpItem.Enabled = false;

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

                    grpItem.Enabled = false;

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

                    grpItem.Enabled = false;

                    break;
            }
        }

        private void FrmItemMaster_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuMachine from UserRights where userid=" + Variabl.gUserId + "");

            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmMachine'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value)); 

            ClearFields();
          
        }     
        public void ClearFields()
        {
            try
            {
               General.ClearControls(this);
               txtMachineSerialNumber.Text = "";
               txtMacNameandId.Text = "";
               txtMachineType.Text = "";
               txtMacModel.Text = "";
               txtMachineMaximumRPM.Text = "";
               txtMacRatePerHr.Text = "";
               txtOtherDetails.Text = "";
               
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
            ClearFields();
            txtMacNameandId.Text = General.Get_New_Id("Machine", "MachId");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtMachineSerialNumber.Focus();
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {

         
                    clsMachine objMachine= new clsMachine();
                    clsVMachine objVMachine = new clsVMachine();
                    objVMachine.MachineNameandId = Convert.ToInt32(txtMacNameandId.Text.Trim());
                    objVMachine.MachineSerialNumber = txtMachineSerialNumber.Text.Trim();
                    //objVMachine.MachineCap = txtmac.Text.Trim();
                    objVMachine.MachineType =(txtMachineType.Text.Trim());
                    objVMachine.MakeAndModel = txtMakeAndModel.Text.Trim();
                    objVMachine.MaximumXstroke = (txtMaximumXstroke.Text.Trim());
                    objVMachine.MaximumYstroke = (txtMaximumYstroke.Text.Trim());
                    objVMachine.MaximumZstroke = (txtMaximumZstroke.Text.Trim());
                    objVMachine.MachineMaximumRPM =(txtMachineMaximumRPM.Text.Trim());
                    objVMachine.SplindeTaper =(txtSpindleTaper.Text.Trim());
                    objVMachine.MachineInstallationDate =(dtpMachineInstallationDate.Value);
                    objVMachine.MachineWarrantyExpiryDate =(DtpMachineWarrantyExpiryDate.Value);
                    objVMachine.ControllerMake =(txtControllerMake.Text.Trim());
                    objVMachine.ControllerSerailNumber =(txtControllerSerialNumber.Text.Trim());
                    objVMachine.AddititonalSpecialOptions =(txtAdditionalSpecialOptions.Text.Trim());
                    objVMachine.ControllerWarrantyExpiryDate =(DtpControllerWarrantyExpirydate.Value);
                    objVMachine.ControllerAMCExpiryDate = (DtpControllerAMCExpirydate.Value);
                    objVMachine.MachineMaximumRPM = txtMachineMaximumRPM.Text.Trim();
                    objVMachine.MachineRatePerHr= Convert.ToDouble(txtMacRatePerHr.Text.Trim());
                    //objVMachine.MachineCompanyId= Convert.ToDecimal(txtMacCompanyId.Text.Trim());
                    objVMachine.MachineOtherDetails =txtOtherDetails.Text.Trim();
                    //objVMachine.MachineName = txtMacName.Text.Trim().ToString();
                    //objVMachine.MachineCap = txtMachCap.Text.Trim().ToString();
                    objVMachine.MacModel = txtMacModel.Text.Trim().ToString();
                    //objVMachine.MachineAccuracy = txtMacAccuracy.Text.Trim().ToString();
                    //objVMachine.MachineOtherDetails = txtOtherDetails.Text.Trim().ToString();
                    //if (txtMacNameandId.Text == null)
                    //    objVMachine.MachineNameandId = 0;
                    //else
                    //    objVMachine.MachineNameandId = Convert.ToInt32(txtMacNameandId.Text);

                    //if (txtMacRatePerHr.Text == "")
                    //    objVMachine.MachineRatePerHr = 0;
                    //else
                    //    objVMachine.MachineRatePerHr = Convert.ToDouble(txtMacRatePerHr.Text.Trim().ToString());
                    //    //objVMachine.CompanyId = Variabl.gCompanyId;  

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        objVMachine.MachineNameandId = Int32.Parse(txtMacNameandId.Text.Trim());
                        txtMacNameandId.Text = objVMachine.MachineNameandId.ToString();

                        if (objMachine.SavePartMaster(objVMachine) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool PageValid()
        {
            clsMachine objMachine = new clsMachine();
           
            if (txtMachineSerialNumber.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "MachineSerialNumber should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtMachineSerialNumber.Focus();
                return false;
            }
            else if (txtMakeAndModel.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Machine MakeAndModel should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtMakeAndModel.Focus();
                return false;
            }
            else if (txtMachineType.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "MachineType should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtMachineType.Focus();
                return false;
            }
            else if (txtMaximumXstroke.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Machine MaximumXstroke should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtMaximumXstroke.Focus();
                return false;
            }
            else if (txtMaximumYstroke.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Machine MaximumYstroke should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtMaximumYstroke.Focus();
                return false;
            }
            else if (txtMaximumZstroke.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Machine MaximumZstroke should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtMaximumZstroke.Focus();
                return false;
            }
            else if (txtMachineMaximumRPM.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "MachineMaximumRPM should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtMachineMaximumRPM.Focus();
                return false;
            }
            else if (txtSpindleTaper.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Machine SpindleTaper should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtSpindleTaper.Focus();
                return false;
            }
               
           else if (dtpMachineInstallationDate.Value == null)
            {
                MessageBox.Show(Form.ActiveForm, "MachineInstallationDate should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtSpindleTaper.Focus();
                return false;
            }
            else if (DtpMachineWarrantyExpiryDate.Value == null)
            {
                MessageBox.Show(Form.ActiveForm, "MachineWarrantyExpiryDateshould not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                DtpMachineWarrantyExpiryDate.Focus();
                return false;
            }
            else if (txtControllerMake.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Machine ControllerMake should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtControllerMake.Focus();
                return false;
            }

            else if (txtControllerSerialNumber.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Machine ControllerSerialNumber should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtControllerSerialNumber.Focus();
                return false;
            }
            else if (txtAdditionalSpecialOptions.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, " Machine AdditionalSpecialOptions should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtAdditionalSpecialOptions.Focus();
                return false;
            }
            else if (DtpControllerWarrantyExpirydate.Value == null)
            {
                MessageBox.Show(Form.ActiveForm, "Machine ControllerWarrantyExpirydate not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                DtpControllerWarrantyExpirydate.Focus();
                return false;
            }

            else if (DtpControllerAMCExpirydate.Value == null)
            {
                MessageBox.Show(Form.ActiveForm, "Machine ControllerAMCExpirydate not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                DtpControllerAMCExpirydate.Focus();
                return false;
            }
            else if (txtMacRatePerHr.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Machine PerHr Rate should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtMacRatePerHr.Focus();
                return false;
            }
            if (txtMachineType.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Machine Capacity should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtMachineType.Focus();
                return false;
            }

             if ( txtMacModel.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Machine Model should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtMacModel.Focus();
                return false;
            }
              if ( txtMachineMaximumRPM.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Machine Accuracy should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                 txtMachineMaximumRPM.Focus();
                return false;
            }

            else if (btnAdd.Text == "&Save")
            {
                if (objMachine.GetMachineDetails(txtMachineSerialNumber) == false)
                   
                {
                    MessageBox.Show(Form.ActiveForm, "Machine Already Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    txtMacNameandId.Focus();
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else
                return true;
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
        }

        private void ViewFunction()
        {
            try
            {
                clsMachine objMachine= new clsMachine();
                clsVMachine objVMachine = new clsVMachine();

                if ((objMachine.CountProductDetails()) == true)
                {
                    Variabl.gViewForm = "frmMachine";
                    FrmView cfFrmView = new FrmView();
                                                      
                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                      txtMacNameandId.Text = Variabl.gViewValue;
                      objVMachine= objMachine.GetPartMasterDetails(Convert.ToInt32(txtMacNameandId.Text));
                      txtMacNameandId.Text = objVMachine.MachineNameandId.ToString();
                      txtMachineSerialNumber.Text = objVMachine.MachineSerialNumber.ToString();
                      txtMakeAndModel.Text = objVMachine.MakeAndModel.ToString();
                      txtMachineType.Text = objVMachine.MachineType.ToString();
                      //txtMacModel.Text = objVMachine.MachineType.ToString();
                      txtMaximumXstroke.Text = objVMachine.MaximumXstroke.ToString();
                      txtMaximumYstroke.Text = objVMachine.MaximumYstroke.ToString();
                      txtMaximumZstroke.Text = objVMachine.MaximumZstroke.ToString();
                      txtMachineMaximumRPM.Text= objVMachine.MachineMaximumRPM.ToString();
                      txtSpindleTaper.Text=objVMachine.SplindeTaper.ToString();
                      if (DateTime.Parse(objVMachine.MachineInstallationDate.ToString("dd/MM/yyyy")).Year != 0001)
                        dtpMachineInstallationDate.Value= objVMachine.MachineInstallationDate;
                      if (DateTime.Parse(objVMachine.MachineWarrantyExpiryDate.ToString("dd/MM/yyyy")).Year != 0001)
                        DtpMachineWarrantyExpiryDate.Value=objVMachine.MachineWarrantyExpiryDate;
                      txtControllerMake.Text=objVMachine.ControllerMake.ToString();
                      txtControllerSerialNumber.Text=objVMachine.ControllerSerailNumber.ToString();
                      txtAdditionalSpecialOptions.Text=  objVMachine.AddititonalSpecialOptions.ToString();
                      if (DateTime.Parse(objVMachine.ControllerWarrantyExpiryDate.ToString("dd/MM/yyyy")).Year != 0001)
                        DtpControllerWarrantyExpirydate.Value= objVMachine.ControllerWarrantyExpiryDate;
                      if (DateTime.Parse(objVMachine.ControllerAMCExpiryDate.ToString("dd/MM/yyyy")).Year != 0001)
                        DtpControllerAMCExpirydate.Value=   objVMachine.ControllerAMCExpiryDate;
                      txtMachineMaximumRPM.Text=    objVMachine.MachineMaximumRPM;
                      txtMacModel.Text = objVMachine.MacModel.ToString();
                      txtMachineMaximumRPM.Text = objVMachine.MachineMaximumRPM.ToString();
                      txtMacRatePerHr.Text = objVMachine.MachineRatePerHr.ToString();
                      txtOtherDetails.Text = objVMachine.MachineOtherDetails.ToString();
                      //txtCompanyId.Text = objVMachine.HSNCode.ToString();
                      SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no Record Related to Machine in the table.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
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
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsMachine objMachine = new clsMachine();
                    clsVMachine objVMachine = new clsVMachine();
                    objVMachine.MachineNameandId = Convert.ToInt32(txtMacNameandId.Text.Trim());
                    objVMachine.MachineSerialNumber = txtMachineSerialNumber.Text.Trim();
                    //objVMachine.MachineCap = txtmac.Text.Trim();
                    objVMachine.MachineType = (txtMachineType.Text.Trim());
                    objVMachine.MakeAndModel = txtMakeAndModel.Text.Trim();
                    objVMachine.MaximumXstroke = (txtMaximumXstroke.Text.Trim());
                    objVMachine.MaximumYstroke = (txtMaximumYstroke.Text.Trim());
                    objVMachine.MaximumZstroke = (txtMaximumZstroke.Text.Trim());
                    objVMachine.MachineMaximumRPM = (txtMachineMaximumRPM.Text.Trim());
                    objVMachine.SplindeTaper = (txtSpindleTaper.Text.Trim());
                    objVMachine.MachineInstallationDate = (dtpMachineInstallationDate.Value);
                    objVMachine.MachineWarrantyExpiryDate = (DtpMachineWarrantyExpiryDate.Value);
                    objVMachine.ControllerMake = (txtControllerMake.Text.Trim());
                    objVMachine.ControllerSerailNumber = (txtControllerSerialNumber.Text.Trim());
                    objVMachine.AddititonalSpecialOptions = (txtAdditionalSpecialOptions.Text.Trim());
                    objVMachine.ControllerWarrantyExpiryDate = (DtpControllerWarrantyExpirydate.Value);
                    objVMachine.ControllerAMCExpiryDate = (DtpControllerAMCExpirydate.Value);
                    objVMachine.MachineMaximumRPM = txtMachineMaximumRPM.Text.Trim();
                    objVMachine.MachineRatePerHr = Convert.ToDouble(txtMacRatePerHr.Text.Trim());
                    //objVMachine.MachineCompanyId= Convert.ToDecimal(txtMacCompanyId.Text.Trim());
                    objVMachine.MachineOtherDetails = txtOtherDetails.Text.Trim();
                    //objVMachine.MachineName = txtMacName.Text.Trim().ToString();
                    //objVMachine.MachineCap = txtMachCap.Text.Trim().ToString();
                    objVMachine.MacModel = txtMacModel.Text.Trim().ToString();
                    //objVMachine.MachineAccuracy = txtMacAccuracy.Text.Trim().ToString();
                    //objVMachine.MachineOtherDetails = txtOtherDetails.Text.Trim().ToString();
                    //if (txtMacNameandId.Text == null)
                    //    objVMachine.MachineNameandId = 0;
                    //else
                    //    objVMachine.MachineNameandId = Convert.ToInt32(txtMacNameandId.Text);

                    //if (txtMacRatePerHr.Text == "")
                    //    objVMachine.MachineRatePerHr = 0;
                    //else
                    //    objVMachine.MachineRatePerHr = Convert.ToDouble(txtMacRatePerHr.Text.Trim().ToString());
                    //    //objVMachine.CompanyId = Variabl.gCompanyId; 

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update Machine the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (objMachine.UpdatePartMaster(objVMachine) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, " Machine Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, " Machine Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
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

                //*************DELETION CHECK with the transaction tables***********************
                if (General.Chk_Rec_Exist("select * from enquirysalesmachiningdetails where (MachinigType = '" + txtMachineSerialNumber.Text +"')") == true)
                {

                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Sales Enquiry' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //else if (General.Chk_Rec_Exist("select COUNT(MachId) from PurchaseSub where MachId=" +txtMacNameandId.Text) == true)
                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Purchase Bills' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //else if (General.Chk_Rec_Exist("select COUNT(MachId) from QuoteSub where MachId=" +txtMacNameandId.Text) == true)
                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Quotation' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //else if (General.Chk_Rec_Exist("select COUNT(MachId) from MfgPoSub where MachId=" +txtMacNameandId.Text) == true)
                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Purchase Order - Sales' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //else if (General.Chk_Rec_Exist("select COUNT(MachId) from LabPoSub where MachId=" +txtMacNameandId.Text) == true)
                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Purchase Order - Labour' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //else if (General.Chk_Rec_Exist("select COUNT(MachId) from DcInvSub where MachId=" +txtMacNameandId.Text) == true)
                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'DC - Sales' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //else if (General.Chk_Rec_Exist("select COUNT(MachId) from DcIncomingSub where MachId=" +txtMacNameandId.Text) == true)
                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'DC Incoming - Labour' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //else if (General.Chk_Rec_Exist("select COUNT(MachId) from DcSubConOutgoingSub where MachId=" +txtMacNameandId.Text) == true)
                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'DC Incoming - Subcontract' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //else if (General.Chk_Rec_Exist("select COUNT(MachId) from StoreAddSub where MachId=" +txtMacNameandId.Text) == true)
                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Store Transfer Note' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                }
                else
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        clsMachine objMachine = new clsMachine();
                        if (objMachine.DeletePartMaster(Convert.ToInt32(txtMacNameandId.Text)) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, " Machine Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            funClear();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Machine  Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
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

        private void lblAlternateMachines_Click(object sender, EventArgs e)
        {
            Variabl.gMachineIdForAlternativeMachineDetails = Convert.ToInt32(txtMacNameandId.Text);
            frmAlternativeMachineDetials chfrmAlternativeMachineDetials = new frmAlternativeMachineDetials();
            chfrmAlternativeMachineDetials.ShowDialog(this);
        }

        //private void grpItem_Enter(object sender, EventArgs e)
        //{

        //}

        //private void lnkCharMap_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        //{
        //    System.Diagnostics.Process.Start("charmap.exe");           
        //}
       
        //private void txtUnitRate_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    ClassValidation.validQty(e);
        //}    
        
    }
}