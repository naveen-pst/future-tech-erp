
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
    public partial class frmMainProcess : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;

        public frmMainProcess()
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

                    grpSpecialProcess.Enabled = false;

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

                    grpSpecialProcess.Enabled = true;

                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpSpecialProcess.Enabled = false;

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

                    grpSpecialProcess.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpSpecialProcess.Enabled = false;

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

                    grpSpecialProcess.Enabled = false;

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

                    grpSpecialProcess.Enabled = false;

                    break;
            }
        }



     

       
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                txtId.Text = "";
                txtProcessName.Text = "";
                txtRemarks.Text = "";

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public void LoadDefaults()
        {
            txtProcessCost.Text = "0.00";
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
            txtId.Text = General.Get_New_Id("Process", "ProcId");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
           // txtSProcessId.Focus();
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsMainProcess objMainProcess = new clsMainProcess();
                    clsVMainProcess objVMainProcess = new clsVMainProcess();
                    objVMainProcess.ProcId = Convert.ToInt32(txtId.Text.Trim());
                    objVMainProcess.ProcName = (txtProcessName.Text).ToString();

                    if (rdbMachiningProcess.Checked == true)
                        objVMainProcess.ProcessType = 1;
                    else if (rdbSpecialProcess.Checked == true)
                        objVMainProcess.ProcessType = 0;
                    else if (rdbGeneralProcess.Checked == true)
                        objVMainProcess.ProcessType = 2;
                    
                    objVMainProcess.ProcessCost = Convert.ToDouble(txtProcessCost.Text);


                    //objVConsumable .CompanyId = Variabl.gCompanyId;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {

                        if (objMainProcess.SaveProcess(objVMainProcess) == true)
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
            clsMainProcess objMainProcess = new clsMainProcess();

         
            if (txtProcessName.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, " Process Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtProcessName.Focus();
                return false;
            }
            else if (rdbMachiningProcess.Checked == false & rdbSpecialProcess.Checked == false & rdbGeneralProcess.Checked == false)
            {
                MessageBox.Show(Form.ActiveForm, "Please select any one of the process types!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }


            //else if (txtProcessCost.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, " ProcessCost should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtProcessCost.Focus();
            //    return false;
            //}
            else if (btnAdd.Text == "&Save")
            {
                if (objMainProcess.GetProcessDetails(txtId) == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Process Already Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    txtId.Focus();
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
                clsMainProcess objMainProcess = new clsMainProcess();
                clsVMainProcess objVMainProcess = new clsVMainProcess();

          
                if ((objMainProcess.CountProcessDetails()) == true)
                {
                    Variabl.gViewForm = "frmMainProcess";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                         txtId.Text = Variabl.gViewValue;
                         objVMainProcess = objMainProcess.GetProcessMasterDetails((txtId.Text).Trim());
                         txtProcessName.Text = objVMainProcess.ProcName.ToString();
                         if (objVMainProcess.ProcessType == 1)
                             rdbMachiningProcess.Checked = true;
                         else if (objVMainProcess.ProcessType == 0)
                             rdbSpecialProcess.Checked = true;
                         else if (objVMainProcess.ProcessType == 2)
                             rdbGeneralProcess.Checked = true;
                         txtProcessCost.Text = objVMainProcess.ProcessCost.ToString("0.00");

                         SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                        //.ConsumableId= Convert.ToInt32(      txtSProcessId.Text.Trim());

                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no Record  in the table.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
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
                    clsMainProcess objMainProcess = new clsMainProcess();
                    clsVMainProcess objVMainProcess = new clsVMainProcess();

                    objVMainProcess.ProcId = Convert.ToInt32(txtId.Text);
                    objVMainProcess.ProcName = txtProcessName.Text;
                    if (rdbMachiningProcess.Checked == true)
                        objVMainProcess.ProcessType = 1;
                    else if (rdbSpecialProcess.Checked == true)
                        objVMainProcess.ProcessType = 0;
                    else if (rdbGeneralProcess.Checked == true)
                        objVMainProcess.ProcessType = 2;

                    objVMainProcess.ProcessCost = Convert.ToDouble(txtProcessCost.Text);

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (objMainProcess.UpdateProcess(objVMainProcess) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "  Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "  Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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
                 //*************DELETION CHECK with the transaction tables***********************
                //if (General.Chk_Rec_Exist("select COUNT(*) from salesenquiryspecialprocess where (SprocessId = '" + txtId.Text +"')") == true)
                //{

                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Sales Enquiry' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //}
           
                 //else
                 //{
                     DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                     if (res == DialogResult.Yes)
                     {
                         clsMainProcess objMainProcess = new clsMainProcess();
                         if (objMainProcess.DeleteProcessMaster(Convert.ToInt32(txtId.Text)) == true)
                         {
                             MessageBox.Show(Form.ActiveForm, "Process Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                             funClear();
                         }
                         else
                         {
                             MessageBox.Show(Form.ActiveForm, "Process  Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                         }
                     }
                 //}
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

        private void FrmMainProcess_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuMainProcess from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmMainProcess'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            LoadDefaults();
            ClearFields();
            //LoadDefaults();
          

        }

        private void rdbMachiningProcess_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdbSpecialProcess_CheckedChanged(object sender, EventArgs e)
        {

        }






    }
}










