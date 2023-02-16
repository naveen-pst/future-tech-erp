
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
    public partial class frmRouteCardTemplateReviseDetails : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;

        public String ReviseNote { get; set; }

        public frmRouteCardTemplateReviseDetails()
        {
            InitializeComponent();
        }

        //private enum Enum_SetFormState
        //{
        //    eReset = 0,
        //    eAdd = 1,
        //    eSave = 2,
        //    eEdit = 3,
        //    eUpdate = 4,
        //    eBrows = 5,
        //    eLoad = 6
        //}

        //public void SetFormState(int eFlag, int User_Value)
        //{
        //    switch (eFlag)
        //    {
        //        case 0: //Clear  
        //            if (User_Value != 4 && (User_Value != 1 || User_Value != 0))
        //            {
        //                btnAdd.Enabled = true;
        //                btnAdd.Text = "&Add";
        //            }

        //            btnEdit.Enabled = false;
        //            btnEdit.Text = "&Edit";

        //            btnView.Enabled = true;
        //            btnDelete.Enabled = false;
        //            btnReset.Enabled = false;

        //            grpPartType.Enabled = false;

        //            break;

        //        case 1: //Add
        //            if (User_Value != 4 && (User_Value != 1 || User_Value != 0))
        //            {
        //                btnAdd.Enabled = true;
        //                btnAdd.Text = "&Save";
        //            }

        //            //btnEdit.Enabled = false;
        //            //btnEdit.Text = "&Edit";

        //            //btnView.Enabled = false;
        //            //btnDelete.Enabled = false;
        //            //btnReset.Enabled = true;

        //            grpPartType.Enabled = true;

        //            break;

        //        case 2: //Save

        //            btnAdd.Enabled = true;
        //            btnAdd.Text = "&Add";


        //            //btnEdit.Enabled = false;
        //            //btnEdit.Text = "&Edit";

        //            //btnView.Enabled = true;
        //            //btnDelete.Enabled = false;
        //            //btnReset.Enabled = false;

        //            grpPartType.Enabled = false;

        //            break;

        //        //case 3: //Edit
        //            btnAdd.Enabled = false;
        //            btnAdd.Text = "&Add";

        //            //if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
        //            //{
        //            //    btnEdit.Enabled = true;
        //            //    btnEdit.Text = "&Update";
        //            }

        //            //btnView.Enabled = false;
        //            //btnDelete.Enabled = false;
        //            //btnReset.Enabled = true;

        //            //grpPartType.Enabled = true;

        //            //break;

        //        case 4: //Update

        //            btnAdd.Enabled = true;
        //            btnAdd.Text = "&Add";

        //            //btnEdit.Enabled = false;
        //            //btnEdit.Text = "&Edit";

        //            //btnView.Enabled = true;
        //            //btnDelete.Enabled = false;
        //            //btnReset.Enabled = false;

        //            grpPartType.Enabled = false;

        //            //break;

        //        //case 5: //Brows
        //        //    btnAdd.Enabled = false;
        //        //    btnAdd.Text = "&Add";
        //        //    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
        //        //    {
        //        //        btnEdit.Enabled = true;
        //        //        btnEdit.Text = "&Edit";

        //        //    }

        //        //    btnView.Enabled = false;
        //        //    if (User_Value == 12 || User_Value == 4)
        //        //    {
        //        //        btnDelete.Enabled = true;
        //        //    }
        //        //    btnReset.Enabled = true;

        //        //    grpPartType.Enabled = false;

        //        //    break;

        //        //case 6: //load
        //        //    if (User_Value != 4)
        //        //    {
        //        //        if (User_Value == 1 || User_Value == 0)
        //        //        {
        //        //            btnAdd.Enabled = false;
        //        //            btnAdd.Text = "&Add";
        //        //        }
        //        //        else
        //        //        {
        //        //            btnAdd.Enabled = true;
        //        //            btnAdd.Text = "&Add";
        //        //        }
        //        //    }

        //            //btnEdit.Enabled = false;
        //            //btnEdit.Text = "&Edit";

        //            //btnView.Enabled = true;
        //            //btnDelete.Enabled = false;
        //            //btnReset.Enabled = false;

        //            grpPartType.Enabled = false;

        //            //break;
        //    }
        //}

       
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                txtReviseRCTNo.Text = "";
                txtReviseNote.Text = "";
                txtRevisePartNO.Text = "";


       
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
          
            
                funAdd();
            
            //else
            //{
            //    funSave();
            //}
        }

        private void LoadDefaults()
        {

            txtReviseRCTNo.Text = Variabl.gNewReviseRoutecardTemplateNo.ToString();
            txtRevisePartNO.Text = General.Retrieve_Name("Select  I.ItemCode from Item I, rc_summary RCTS Where  I.ItemId = RCTS.ItemId and I.ItemId=" + Variabl.gRCItemIdId);
            txtReviseNote.Text = General.Retrieve_Name("Select ReviseNote from rc_summary where RC_Rev > 0 and ID = " + Variabl.gNewReviseRoutecardTemplateNo + " ");


        }





        private void funAdd()
        {
            try
            {
                if (PageValid() == true)
                {
                    ReviseNote = txtReviseNote.Text;

                }
                this.Close();
            }
            catch (Exception ee)
            { 
                    MessageBox.Show(ee.Message);
            

            }


        }

        //private void funSave()
        //{
        //    try
        //    {
        //        if (PageValid() == true)
        //        {
        //            clsDepartment objDepartment = new clsDepartment();
        //            clsVDepartment objVDepartment = new clsVDepartment();

        //            objVDepartment.DepartmentId = Convert.ToInt32(txtReviseRCTNo.Text.Trim());
        //            objVDepartment.Department = (txtDepartment.Text).Trim();
        //            //objVCommunicationMode.CompanyId = Variabl.gCompanyId;

        //            DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

        //            if (res == DialogResult.Yes)
        //            {

        //                if (objDepartment.SaveDepartmentMaster(objVDepartment) == true)
        //                {

        //                    MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //                    SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
        //                    ClearFields();
        //                }
        //                else
        //                {
        //                    MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }
        //}

        public bool PageValid()
        {
            //clsPartType objPartType = new clsPartType();
            if (txtReviseNote.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Revise Note should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtReviseNote.Focus();
                return false;
            }
            //else if (btnAdd.Text == "&Save")
            //{
            //    if (objPartType.GetItemDetails(txtReviseRCTNo) == false)
            //    {
            //        MessageBox.Show(Form.ActiveForm, "Department Already Exists", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //        txtReviseRCTNo.Focus();
            //        return false;
            //    }
            //    else
            //    {
            //        return true;
            //    }
            //}
            else
                return true;
        }

        //private void btnView_Click(object sender, EventArgs e)
        //{
        //    ViewFunction();
        //}

        //private void ViewFunction()
        //{
        //    try
        //    {
        //        clsDepartment objDepartment = new clsDepartment();
        //        clsVDepartment objVDepartment = new clsVDepartment();


        //        if ((objDepartment.CountDeptDetails()) == true)
        //        {
        //            Variabl.gViewForm = "frmDepartment";
        //            FrmView cfFrmView = new FrmView();

        //            cfFrmView.ShowDialog(this);

        //            if (Variabl.gIdSelection == true)
        //            {
        //                txtReviseRCTNo.Text = Variabl.gViewValue;
        //                objVDepartment = objDepartment.GetDeptMasterDetails(Convert.ToInt32(txtReviseRCTNo.Text));
        //                txtDepartment.Text = objVDepartment.Department.ToString();
        //                SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
        //            }
        //        }
        //        else
        //        {
        //            MessageBox.Show(Form.ActiveForm, "There is no Record in the table.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }
        //}

        //private void btnEdit_Click(object sender, EventArgs e)
        //{
        //    if (btnEdit.Text == "&Edit")
        //    {
        //        funEdit();
        //    }
        //    else
        //    {
        //        funUpdate();
        //    }
        //}
        //private void funEdit()
        //{


        //    SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
        //}

        //private void funUpdate()
        //{
        //    try
        //    {
        //        if (PageValid() == true)
        //        {
        //            clsDepartment objDepartment = new clsDepartment();
        //            clsVDepartment objVDepartment = new clsVDepartment();
        //            objVDepartment.DepartmentId = Convert.ToInt32((txtReviseRCTNo.Text).Trim());
        //            objVDepartment.Department = (txtDepartment.Text).Trim();
        //            //objVMachine.CompanyId = Variabl.gCompanyId;



        //            //objVMachine.CompanyId = Variabl.gCompanyId;

        //            DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

        //            if (res == DialogResult.Yes)
        //            {
        //                if (objDepartment.UpdateDeptMaster(objVDepartment) == true)
        //                {
        //                    MessageBox.Show(Form.ActiveForm, "  Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //                    SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));
        //                    ClearFields();
        //                }
        //                else
        //                {
        //                    MessageBox.Show(Form.ActiveForm, "   Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }
        //}

        //private void btnDelete_Click(object sender, EventArgs e)
        //{
        //    try
        //    {


        //        DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

        //        if (res == DialogResult.Yes)
        //        {

        //            clsDepartment objDepartment = new clsDepartment();
        //            if (objDepartment.DeleteDeptMaster(Convert.ToInt32(txtReviseRCTNo.Text)) == true)
        //            {
        //                MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //                funClear();
        //            }
        //            else
        //            {
        //                MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
        //            }
        //        }
        //    }

        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }

        //}


        //private void btnReset_Click(object sender, EventArgs e)
        //{
        //    funClear();

        //}
        //private void funClear()
        //{
        //    //SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));
        //    ClearFields();
        //}

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void frmRouteCardTemplateReviseDetails_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            funAdd();
        }

        //private void FrmDepartment_Load(object sender, EventArgs e)
        //{

        //    //User_Value = General.Retrieve_Id("select mnuDepartment from UserRights Where UserId=" + Variabl.gUserId + "");
        //    //Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmDepartment'");
        //    //int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
        //    //General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");


        //    ClearFields();
        //    LoadDefaults();
        //    //SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
        //}






    }
}










