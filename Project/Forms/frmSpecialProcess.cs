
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
    public partial class frmSpecialProcess : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;

        public frmSpecialProcess()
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
                txtSProcessId.Text = "";
                txtProcessShortName.Text = "";
                txtProcessSpecification.Text = "";
                txtProcessCost.Text = "";
                txtEquate.Text = "1";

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
            txtSProcessId.Text = General.Get_New_Id("SpecialProcess", "SProcessId");
            txtFTCode.Text = "FT-S-" + (General.Retrieve_Id("Select FTCode from Item Where ItemId = (select Max(ItemId) from Item Where FTCode<>0)") + 1).ToString("000000");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
           // txtSProcessId.Focus();
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsSpecialProcess objSpecialProcess = new clsSpecialProcess();
                    clsVSpecialProcess objVSpecialProcess = new clsVSpecialProcess();
                    objVSpecialProcess.SProcessId = Convert.ToInt32(txtSProcessId.Text.Trim());
                    objVSpecialProcess.MainProcessId = Convert.ToInt32(cmbProcess.SelectedValue);
                    objVSpecialProcess.ProcessShortName = (txtProcessShortName.Text).ToString();
                    objVSpecialProcess.ProcessSpecification = (txtProcessSpecification.Text).ToString();
                    objVSpecialProcess.Standards = txtStandards.Text;
                    objVSpecialProcess.ProcessCost =string.IsNullOrEmpty(txtProcessCost.Text)?0: Convert.ToDouble(txtProcessCost.Text);
                    objVSpecialProcess.UOM = cmbUOM.Text;
                    objVSpecialProcess.AltUOM = cmbAltUnit.Text;
                    objVSpecialProcess.Instruction1 = txtInstructions1.Text;
                    objVSpecialProcess.Instruction2 = txtInstructions2.Text;
                    objVSpecialProcess.DeptId=Convert.ToInt32(cmbDepartment.SelectedValue);
                    objVSpecialProcess.HSNCode = (cmbHSNCode.SelectedValue == null ? 0 : Convert.ToInt32(cmbHSNCode.SelectedValue)).ToString();

                    if (General.Val(txtEquate.Text) == 0)
                        objVSpecialProcess.UnitConvert = 1;
                    else
                        objVSpecialProcess.UnitConvert = General.Val(txtEquate.Text);

                    if (txtFTCode.Text.Length > 5)
                        objVSpecialProcess.FTCode = Convert.ToInt32(txtFTCode.Text.Substring(5, txtFTCode.Text.Length - 5));  //To eliminate first three characters i.e "FT-S-"

                    if (chkRCProcess.Checked == true)
                        objVSpecialProcess.RCProcess = true;
                    else
                        objVSpecialProcess.RCProcess = false;


                    //objVConsumable .CompanyId = Variabl.gCompanyId;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {

                        if (objSpecialProcess.SavePartMaster(objVSpecialProcess) == true)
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
            clsSpecialProcess objSpecialProcess = new clsSpecialProcess();

         
            if (txtProcessShortName.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, " ProcessName should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtProcessShortName.Focus();
                return false;
            }
            else if (Convert.ToInt32(cmbUOM.SelectedValue)==0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select UOM", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbUOM.Focus();
                return false;
            }
            //else if (  txtProcessSpecification.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, " ProcessSpecification should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtProcessSpecification.Focus();
            //    return false;
            //}


            //else if (txtProcessCost.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, " ProcessCost should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtProcessCost.Focus();
            //    return false;
            //}
            else if (btnAdd.Text == "&Save")
            {
                if (objSpecialProcess.GetPartMasterDetails(txtProcessShortName,Convert.ToInt32(cmbDepartment.SelectedValue) ) == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Special Process Already Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    txtSProcessId.Focus();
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
                clsSpecialProcess objSpecialProcess = new clsSpecialProcess();
                clsVSpecialProcess objVSpecialProcess = new clsVSpecialProcess();

          
                if ((objSpecialProcess.CountProductDetails()) == true)
                {
                    Variabl.gViewForm = "frmSpecialprocess";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                         txtSProcessId.Text = Variabl.gViewValue;
                         objVSpecialProcess = objSpecialProcess.GetProcessDetails((txtSProcessId.Text).Trim());
                         cmbProcess.SelectedValue = objVSpecialProcess.MainProcessId;
                         txtProcessShortName.Text = objVSpecialProcess.ProcessShortName.ToString();
                         txtProcessSpecification.Text = objVSpecialProcess.ProcessSpecification.ToString();
                         txtStandards.Text= objVSpecialProcess.Standards;
                         txtProcessCost.Text  = objVSpecialProcess.ProcessCost.ToString();
                         SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                         cmbUOM.SelectedValue = General.Retrieve_Id("Select MeasureCode from Measurement Where MeasureName='" + objVSpecialProcess.UOM + "'");
                         cmbAltUnit.SelectedValue = General.Retrieve_Id("Select MeasureCode from Measurement Where MeasureName='" + objVSpecialProcess.AltUOM + "'");
                         txtEquate.Text = objVSpecialProcess.UnitConvert.ToString("0.00");
                         lblAltUnit.Text = "1 " + cmbAltUnit.Text + " =";
                        //.ConsumableId= Convert.ToInt32(      txtSProcessId.Text.Trim());
                         txtFTCode.Text = "FT-I-" + objVSpecialProcess.FTCode.ToString("000000");
                         txtInstructions1.Text = objVSpecialProcess.Instruction1;
                         txtInstructions2.Text = objVSpecialProcess.Instruction2;
                         cmbDepartment.SelectedValue = objVSpecialProcess.DeptId;
                         cmbHSNCode.SelectedValue = Convert.ToInt32(objVSpecialProcess.HSNCode);
                        if (objVSpecialProcess.RCProcess == true)
                            chkRCProcess.Checked = true;
                        else
                            chkRCProcess.Checked = false;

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
                    clsSpecialProcess objSpecialProcess = new clsSpecialProcess();
                    clsVSpecialProcess objVSpecialProcess = new clsVSpecialProcess();
                    //txtSProcessId.Text = objVSpecialProcess.SProcessId.ToString();
                    //txtProcessShortName.Text = objVSpecialProcess.ProcessShortName.ToString();
                    //txtProcessSpecification.Text = objVSpecialProcess.ProcessSpecification.ToString();
                    //txtProcessCost.Text = objVSpecialProcess.ProcessCost.ToString();
                    //objVMachine.CompanyId = Variabl.gCompanyId   

                    objVSpecialProcess.SProcessId = Convert.ToInt32(txtSProcessId.Text);
                    objVSpecialProcess.MainProcessId = Convert.ToInt32(cmbProcess.SelectedValue);
                    objVSpecialProcess.ProcessShortName = txtProcessShortName.Text;
                    objVSpecialProcess.ProcessSpecification = txtProcessSpecification.Text;
                    objVSpecialProcess.Standards = txtStandards.Text;
                    objVSpecialProcess.ProcessCost = string.IsNullOrEmpty(txtProcessCost.Text) ? 0 : Convert.ToDouble(txtProcessCost.Text);
                    objVSpecialProcess.UOM = cmbUOM.Text;
                    objVSpecialProcess.AltUOM = cmbAltUnit.Text;
                    objVSpecialProcess.Instruction1 = txtInstructions1.Text;
                    objVSpecialProcess.Instruction2 = txtInstructions2.Text;
                    objVSpecialProcess.DeptId = Convert.ToInt32(cmbDepartment.SelectedValue);
                    if (General.Val(txtEquate.Text) == 0)
                        objVSpecialProcess.UnitConvert = 0;
                    else
                        objVSpecialProcess.UnitConvert = General.Val(txtEquate.Text);
                    if (chkRCProcess.Checked == true)
                        objVSpecialProcess.RCProcess = true;
                    else
                        objVSpecialProcess.RCProcess = false;


                    if (txtFTCode.Text.Length > 5)
                        objVSpecialProcess.FTCode = Convert.ToInt32(txtFTCode.Text.Substring(5, txtFTCode.Text.Length - 5));  //To eliminate first three characters i.e "FT-S-"
                    objVSpecialProcess.HSNCode = (cmbHSNCode.SelectedValue == null ? 0 : Convert.ToInt32(cmbHSNCode.SelectedValue)).ToString();

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (objSpecialProcess.UpdatePartMaster(objVSpecialProcess) == true)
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
                if (General.Chk_Rec_Exist("select COUNT(*) from salesenquiryspecialprocess where (SprocessId = '" + txtSProcessId.Text +"')") == true)
                {

                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Sales Enquiry' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                }
           
                 else
                 {
                     DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                     if (res == DialogResult.Yes)
                     {
                         clsSpecialProcess objSpecialProcess = new clsSpecialProcess();
                         if (objSpecialProcess.DeletePartMaster(Convert.ToInt32(txtSProcessId.Text)) == true)
                         {
                             MessageBox.Show(Form.ActiveForm, " Special Process Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                             funClear();
                         }
                         else
                         {
                             MessageBox.Show(Form.ActiveForm, "Special Process  Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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

        private void FrmSpecialProcess_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuSpecialProcess from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmSpecialProcess'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
           
            ClearFields();
            General.Load_Combo(cmbProcess, "Select * from Process Order by ProcName");
            General.Load_Combo(cmbUOM, "Select MeasureCode,MeasureName from Measurement Order by MeasureName");
            General.Load_Combo(cmbAltUnit, "Select MeasureCode,MeasureName from Measurement Order by MeasureName");
            General.Load_Combo(cmbDepartment, "Select Id,Department from rcdepartment Order by Department");
            General.Load_Combo(cmbHSNCode, "Select HSNId,HSN_Number from hsn_number Order by HSN_Number");
            //LoadDefaults();


        }

        private void cmbAltUnit_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbUOM.SelectedIndex != -1)
            {
                if (cmbAltUnit.SelectedIndex == -1)
                {
                    cmbAltUnit.Text = cmbUOM.Text;
                    txtEquate.Text = "1";
                    measure_visi(false);
                }
                else
                {
                    if ((cmbUOM.Text.Trim()).ToUpper() == (cmbAltUnit.Text.Trim()).ToUpper())
                    {
                        txtEquate.Text = "1";
                        measure_visi(false);
                    }
                    else
                    {
                        measure_visi(true);
                        // Conversion();
                        lblMeasureUnit.Text = cmbUOM.Text;
                        lblAltUnit.Text = "1" + cmbAltUnit.Text + "=";

                    }
                }
            }
        }

        private void measure_visi(bool tf)
        {
            lblAltUnit.Visible = tf;
            lblMeasureUnit.Visible = tf;
            txtEquate.Visible = tf;

        }

        private void cmbUOM_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbUOM.SelectedValue) > 0)
            {
                cmbAltUnit.SelectedValue = cmbUOM.SelectedValue;
            }
        }




    }
}










