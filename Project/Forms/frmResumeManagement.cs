using System;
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
    public partial class frmResumeMangement : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;

        public frmResumeMangement()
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

                    grpStores.Enabled = false;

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

                    grpStores.Enabled = true;

                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpStores.Enabled = false;

                    break;

                case 3: //Edit
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Update";
                    }
                    label8.Enabled = true;
                    lalvotId.Enabled = true;
                    lalAdhar.Enabled = true;
                    lalOtherDoc.Enabled = true;
                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;

                    grpStores.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpStores.Enabled = false;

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

                    grpStores.Enabled = false;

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

                    grpStores.Enabled = false;

                    break;
            }
        }
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                txtRMId.Text = "";
                txtFirName.Text = "";
                txtEdu.Text = "";
                txtYExp.Text = "0";
                txtPh.Text = "0";
                txtAddrs.Text = "";
                txtRefr.Text = "";
                txtPosition.Text = "";
                cmbSex.Text = "";
                cmbMarStatus.Text = "";
                txtFatherHusbName.Text = "";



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
            txtRMId.Text = General.Get_New_Id("resumemanagement", "RMId");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtRMId.Focus();
            txtYExp.Enabled = false;
           

          
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsResumeManagement objResumeManagement = new clsResumeManagement();
                    clsVResumeManagement objVResumeManagement = new clsVResumeManagement();

                    objVResumeManagement.RMId = Convert.ToInt32((txtRMId.Text).Trim());
                    objVResumeManagement.FirstName = txtFirName.Text;
                    objVResumeManagement.LastName = txtLasName.Text;
                    objVResumeManagement.DOBDate = dtpDOBDate.Value;
                    objVResumeManagement.Education = txtEdu.Text;
                    objVResumeManagement.YearofExp = Convert.ToInt32((txtYExp.Text).Trim());
                    objVResumeManagement.PhoneNo = Convert.ToDouble((txtPh.Text).Trim());
                    objVResumeManagement.Address = txtAddrs.Text;
                    objVResumeManagement.Refrence = txtRefr.Text;
                    objVResumeManagement.Position = txtPosition.Text;
                    objVResumeManagement.Gender = cmbSex.Text;
                    objVResumeManagement.MarStatus = cmbMarStatus.Text;
                    objVResumeManagement.Disability = txtDisability.Text;
                    objVResumeManagement.FatherHusbName = txtFatherHusbName.Text;
                    objVResumeManagement.EmailId = txtEmail.Text;

                    //objVCommunicationMode.CompanyId = Variabl.gCompanyId;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {

                        if (objResumeManagement.SaveResumeManagement(objVResumeManagement) == true)
                        {

                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                            //ClearFields();
                            ViewFunction(objVResumeManagement.RMId);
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

        public bool PageValid()
        {

            clsResumeManagement objResumeManagement = new clsResumeManagement();
            if (txtRMId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "ResumeManagementId should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtRMId.Focus();
                return false;
            }
            else if (txtFirName.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "FirstName should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtFirName.Focus();
                return false;
            }

            else if (txtLasName.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "LastName should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtLasName.Focus();
                return false;
            }

            else if (txtPh.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Phone number should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtPh.Focus();
                return false;
            }


            else if (btnAdd.Text == "&Save")
            {
                if (objResumeManagement.GetItemDetails(txtRMId) == false)
                {
                    MessageBox.Show(Form.ActiveForm, " Already Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    txtRMId.Focus();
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
                clsResumeManagement objResumeManagement = new clsResumeManagement();
                clsVResumeManagement objVResumeManagement = new clsVResumeManagement();


                if ((objResumeManagement.CountProductDetails()) == true)
                {
                    Variabl.gViewForm = "frmResumeMangement";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                      txtRMId.Text = Variabl.gViewValue;
                      objVResumeManagement = objResumeManagement.GetResumeManagementDetails((txtRMId.Text).Trim());
                      txtFirName.Text = objVResumeManagement.FirstName.ToString();
                      txtLasName.Text = objVResumeManagement.LastName.ToString();
                      dtpDOBDate.Value = objVResumeManagement.DOBDate;
                      txtEdu.Text = objVResumeManagement.Education.ToString();
                      txtYExp.Text = objVResumeManagement.YearofExp.ToString();
                      txtPh.Text = objVResumeManagement.PhoneNo.ToString();
                      txtAddrs.Text = objVResumeManagement.Address.ToString();
                      txtRefr.Text = objVResumeManagement.Refrence.ToString();
                      txtPosition.Text = objVResumeManagement.Position.ToString();
                      cmbSex.Text = objVResumeManagement.Gender.ToString();
                      cmbMarStatus.Text = objVResumeManagement.MarStatus.ToString();
                      txtDisability.Text = objVResumeManagement.Disability.ToString();
                      txtFatherHusbName.Text = objVResumeManagement.FatherHusbName.ToString();
                      txtEmail.Text = objVResumeManagement.EmailId.ToString();

                      SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no Record in the table.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void ViewFunction(int RMId)
        {
            try
            {
                clsResumeManagement objResumeManagement = new clsResumeManagement();
                clsVResumeManagement objVResumeManagement = new clsVResumeManagement();

                txtRMId.Text = RMId.ToString();
                objVResumeManagement = objResumeManagement.GetResumeManagementDetails((txtRMId.Text).Trim());
                txtFirName.Text = objVResumeManagement.FirstName.ToString();
                txtLasName.Text = objVResumeManagement.LastName.ToString();
                dtpDOBDate.Value = objVResumeManagement.DOBDate;
                txtEdu.Text = objVResumeManagement.Education.ToString();
                txtYExp.Text = objVResumeManagement.YearofExp.ToString();
                txtPh.Text = objVResumeManagement.PhoneNo.ToString();
                txtAddrs.Text = objVResumeManagement.Address.ToString();
                txtRefr.Text = objVResumeManagement.Refrence.ToString();
                txtPosition.Text = objVResumeManagement.Position.ToString();
                cmbSex.Text = objVResumeManagement.Gender.ToString();
                cmbMarStatus.Text = objVResumeManagement.MarStatus.ToString();
                txtDisability.Text = objVResumeManagement.Disability.ToString();
                txtFatherHusbName.Text = objVResumeManagement.FatherHusbName.ToString();
                txtEmail.Text = objVResumeManagement.EmailId.ToString();
                SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                btnEdit_Click(null, null);
                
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
                    clsResumeManagement objResumeManagement = new clsResumeManagement();
                    clsVResumeManagement objVResumeManagement = new clsVResumeManagement();



                    objVResumeManagement.RMId = Convert.ToInt32((txtRMId.Text).Trim());
                    objVResumeManagement.FirstName = (txtFirName.Text).Trim();
                    objVResumeManagement.LastName = txtLasName.Text;
                    objVResumeManagement.DOBDate = dtpDOBDate.Value;
                    objVResumeManagement.Education = txtEdu.Text;
                    objVResumeManagement.YearofExp = Convert.ToInt32((txtYExp.Text).Trim());
                    objVResumeManagement.PhoneNo = Convert.ToDouble((txtPh.Text).Trim());
                    objVResumeManagement.Address = txtAddrs.Text;
                    objVResumeManagement.Refrence = txtRefr.Text;
                    objVResumeManagement.Position = txtPosition.Text;
                    objVResumeManagement.Gender = cmbSex.Text;
                    objVResumeManagement.MarStatus = cmbMarStatus.Text;
                    objVResumeManagement.Disability = txtDisability.Text;
                    objVResumeManagement.FatherHusbName = txtFatherHusbName.Text;
                    objVResumeManagement.EmailId = txtEmail.Text;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update  the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (objResumeManagement.UpdateResumeManagement(objVResumeManagement) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "  Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "   Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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
            try
            {

                //if (General.Chk_Rec_Exist("select COUNT(*) from purchase where (MachinigType = '" + txtMacName.Text + "')") == true)
                //{

                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Sales Enquiry' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                //    //else if (General.Chk_Rec_Exist("select COUNT(MachId) from PurchaseSub where MachId=" +txtMacNameandId.Text) == true)
                //    //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Purchase Bills' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //    //else if (General.Chk_Rec_Exist("select COUNT(MachId) from QuoteSub where MachId=" +txtMacNameandId.Text) == true)
                //    //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Quotation' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //    //else if (General.Chk_Rec_Exist("select COUNT(MachId) from MfgPoSub where MachId=" +txtMacNameandId.Text) == true)
                //    //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Purchase Order - Sales' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //    //else if (General.Chk_Rec_Exist("select COUNT(MachId) from LabPoSub where MachId=" +txtMacNameandId.Text) == true)
                //    //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Purchase Order - Labour' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //    //else if (General.Chk_Rec_Exist("select COUNT(MachId) from DcInvSub where MachId=" +txtMacNameandId.Text) == true)
                //    //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'DC - Sales' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //    //else if (General.Chk_Rec_Exist("select COUNT(MachId) from DcIncomingSub where MachId=" +txtMacNameandId.Text) == true)
                //    //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'DC Incoming - Labour' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //    //else if (General.Chk_Rec_Exist("select COUNT(MachId) from DcSubConOutgoingSub where MachId=" +txtMacNameandId.Text) == true)
                //    //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'DC Incoming - Subcontract' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //    //else if (General.Chk_Rec_Exist("select COUNT(MachId) from StoreAddSub where MachId=" +txtMacNameandId.Text) == true)
                //    //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Store Transfer Note' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //}
                //else
                //{ 
                //DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You Sure To Delete?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                  DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        clsResumeManagement objResumeManagement = new clsResumeManagement();

                        if (objResumeManagement.DeleteResumeManagement(Convert.ToInt32(txtRMId.Text)) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, " Store Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            funClear();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Store Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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



        private void frmResumeMangement_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuResumeManagement from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmResumeManagement'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();


        }

        private void rdbExp_CheckedChanged(object sender, System.EventArgs e)
        {
            txtYExp.Enabled = true;
           
            
         }

        private void label8_Click(object sender, System.EventArgs e)
        {
            try
            {
                frmFileUpload chfrmFileUpload = new frmFileUpload();
                Variabl.gFileUploadScreenId = Screen_Id;
                Variabl.gFileUploadDocumentId = Convert.ToInt32(txtRMId.Text);
                //Variabl.gFileUploadedBy = userId
                Variabl.gattachements = 1;
                
                chfrmFileUpload.StartPosition = FormStartPosition.CenterParent;
                chfrmFileUpload.ShowDialog(this);

            }


            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }


        }

        private void rdbFresh_CheckedChanged(object sender, System.EventArgs e)
        {
            if(rdbFresh.Checked)
            {
                txtYExp.Text = "0";
                txtYExp.Enabled = false;
            }
        }

        private void txtPh_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtPh.Text.Contains(".") == true & e.KeyChar == '.'& e.KeyChar =='+' )
                e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.') && (e.KeyChar != '+'))
            {
                e.Handled = true;
            }
        }

        private void chkPhyChallenged_CheckedChanged(object sender, System.EventArgs e)
        {
            if (chkPhyChallenged.Checked)
            {
            txtDisability.Enabled = true;
            }
            else
            {
                txtDisability.Enabled = false;
            }

        }

        private void lalvotId_Click(object sender, System.EventArgs e)
        {
            try
            {
                frmFileUpload chfrmFileUpload = new frmFileUpload();
                Variabl.gFileUploadScreenId = Screen_Id;
                Variabl.gFileUploadDocumentId = Convert.ToInt32(txtRMId.Text);
                //Variabl.gFileUploadedBy = userId
                Variabl.gattachements = 2;

                chfrmFileUpload.StartPosition = FormStartPosition.CenterParent;
                chfrmFileUpload.ShowDialog(this);

            }


            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void lalAdhar_Click(object sender, System.EventArgs e)
        {
            try
            {
                frmFileUpload chfrmFileUpload = new frmFileUpload();
                Variabl.gFileUploadScreenId = Screen_Id;
                Variabl.gFileUploadDocumentId = Convert.ToInt32(txtRMId.Text);
                //Variabl.gFileUploadedBy = userId
                Variabl.gattachements = 3;

                chfrmFileUpload.StartPosition = FormStartPosition.CenterParent;
                chfrmFileUpload.ShowDialog(this);

            }


            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void lalOtherDoc_Click(object sender, System.EventArgs e)
        {
            try
            {
                frmFileUpload chfrmFileUpload = new frmFileUpload();
                Variabl.gFileUploadScreenId = Screen_Id;
                Variabl.gFileUploadDocumentId = Convert.ToInt32(txtRMId.Text);
                //Variabl.gFileUploadedBy = userId
                Variabl.gattachements = 4;

                chfrmFileUpload.StartPosition = FormStartPosition.CenterParent;
                chfrmFileUpload.ShowDialog(this);

            }


            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

      

       

        //private void FrmBanks_Load(object sender, EventArgs e)
        //{
        //    clsBank objBagsRBoxes = new clsBank();
        //    ClearFields();
        //    User_Value = General.Retrieve_Id("select mnuLocation from [UserRights] where userid=" + Variabl.gUserId + "");

        //    Screen_Id = General.Retrieve_Id("Select SlNo from [ViewRights] Where frmname='FrmLocation'");
        //    int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
        //    General.Insert_Update_Delete("insert into [OnLineUsers]([DateT],[SysId],[UserId],[UserVal],[ScreenId])VALUES ('" + DateTime.Now.ToShortDateString() + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");

        //    SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
        //}





    }
}










