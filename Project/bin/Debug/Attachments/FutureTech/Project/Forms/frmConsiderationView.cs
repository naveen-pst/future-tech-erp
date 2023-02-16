using System;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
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
    public partial class frmConsiderationView: Form
    {

        public int User_Value = 0;
        public int Screen_Id = 0;
        public frmConsiderationView()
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

                    grpContract.Enabled = false;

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

                    grpContract.Enabled = true;

                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpContract.Enabled = false;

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

                    grpContract.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpContract.Enabled = false;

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

                    grpContract.Enabled = false;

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

                    grpContract.Enabled = false;

                    break;
            }
        }


        public void ClearFields()
        {
            try
            {


                General.ClearControls(this);
                txtId.Text = "";
                txtReviewDescription.Text = "";
              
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
            txtId.Text = General.Get_New_Id("considerationview", "Id");
            SetFormState(Convert.ToInt32(Enum_SetFormState.eAdd),User_Value);
            txtReviewDescription.Focus();
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsVConsiderationReview objVConsiderationReview = new clsVConsiderationReview();
                    clsConsidearionReview objConsiderationReview = new clsConsidearionReview();

                    objVConsiderationReview.Id = Convert.ToInt32(txtId.Text);
                    objVConsiderationReview.ConsiderationDescription = txtReviewDescription.Text;
                    //objVCommunicationMode.CompanyId = Variabl.gCompanyId;



                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {

                        if (objConsiderationReview.SaveContractMaster(objVConsiderationReview) == true)
                        {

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

        public bool PageValid()
        {

            clsConsidearionReview objConsiderationReview = new clsConsidearionReview();

            if (txtReviewDescription.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, " Review Description should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
           
                txtReviewDescription.Focus();
                return false;
            }
            else if (btnAdd.Text == "&Save")
            {
                if (objConsiderationReview.GetContractReviewDetails(txtId) == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Review Description Already Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    //txtId.Focus();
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
                clsVConsiderationReview objVConsiderationReview = new clsVConsiderationReview();
                clsConsidearionReview objConsiderationReview = new clsConsidearionReview();


                if ((objConsiderationReview.CountContractReviewDetails()) == true)
                {
                    Variabl.gViewForm = "frmConsiderationView";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtId.Text = Variabl.gViewValue;
                        objVConsiderationReview = objConsiderationReview.GetContractMasterDetails(txtId.Text);
                        txtReviewDescription.Text = objVConsiderationReview.ConsiderationDescription;
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no Record Related to Considerationview.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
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
            SetFormState(Convert.ToInt32(Enum_SetFormState.eEdit), User_Value);
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsVConsiderationReview objVConsiderationReview = new clsVConsiderationReview();
                    clsConsidearionReview objConsiderationReview = new clsConsidearionReview();

                    objVConsiderationReview.Id = Convert.ToInt32(txtId.Text.Trim());
                    objVConsiderationReview.ConsiderationDescription = txtReviewDescription.Text.Trim();
                    //objVMachine.CompanyId = Variabl.gCompanyId;



                    //objVMachine.CompanyId = Variabl.gCompanyId;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (objConsiderationReview.UpdateContractMaster(objVConsiderationReview) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, " Consideartion Review Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "  Consideartion Review Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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


                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (res == DialogResult.Yes)
                {


                    clsConsidearionReview objConsiderationReview = new clsConsidearionReview();
                    if (objConsiderationReview.DeleteContractMaster(Convert.ToInt32(txtId.Text)) == true)
                    {
                        MessageBox.Show(Form.ActiveForm, " Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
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

        private void frmContractReview_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuConsiderationReview from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmConsiderationView'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));

            ClearFields();
        }
    }
}
