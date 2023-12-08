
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
    public partial class frmInstrumentType: Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;

        public frmInstrumentType()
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

                    grpPartShape.Enabled = false;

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

                    grpPartShape.Enabled = true;

                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpPartShape.Enabled = false;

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

                    grpPartShape.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpPartShape.Enabled = false;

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

                    grpPartShape.Enabled = false;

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

                    grpPartShape.Enabled = false;

                    break;
            }
        }

       


        public void LoadDefaults()
        {

            General.Load_Combo1(cmbDescription, "Select Distinct(Description) from Instrument_Type");
            txtSlNo.Text = "0";
             
        }
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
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
            txtId.Text = General.Get_New_Id("Instrument_Type", "Id");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtId.Focus();
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {

                    clsInstrumentType objInstrumentType = new clsInstrumentType();
                    clsVInstrumentType objVInstrumentType = new clsVInstrumentType();

                    objVInstrumentType.Id = Convert.ToInt32(txtId.Text.Trim());
                    objVInstrumentType.Code = txtCode.Text.Trim();
                    objVInstrumentType.Description = cmbDescription.Text;
                    objVInstrumentType.SlNo = Convert.ToInt32(txtSlNo.Text);
                    // objVPartShape .CompanyId = Variabl.gCompanyId;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {

                        if (objInstrumentType.SaveInstrumentType(objVInstrumentType) == true)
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
            clsInstrumentType objInstrumentType = new clsInstrumentType();
           
            if (cmbDescription.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, " Description should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbDescription.Focus();
                return false;
            }
            else if (txtCode.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, " Code should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtCode.Focus();
                return false;
            }
            else if (btnAdd.Text == "&Save")
            {
                if (objInstrumentType.GetInstrumentTypeDetails(txtId) == false)
                {
                    MessageBox.Show(Form.ActiveForm, " Already Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    txtId.Focus();
                    return false;
                }
                else if(General.Chk_Rec_Exist("Select *  from Instrument_Type  where  Description='" + cmbDescription.Text + "'")==true)
                {
                    MessageBox.Show(Form.ActiveForm, " Description already exists!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    cmbDescription.Focus();
                    return false;
                }
                else if (General.Chk_Rec_Exist("Select *  from Instrument_Type  where  Code='" + txtCode.Text + "'") == true)
                {
                    MessageBox.Show(Form.ActiveForm, " Code already exists!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtCode.Focus();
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
                clsInstrumentType objInstrumentType = new clsInstrumentType();
                clsVInstrumentType objVInstrumentType = new clsVInstrumentType();


                if ((objInstrumentType.CountInstrumentTypeDetails()) == true)
                {
                    Variabl.gViewForm = "frmInstrumentType";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtId.Text = Variabl.gViewValue;
                        objVInstrumentType = objInstrumentType.GetPartInstrumentTypeDetails((txtId.Text).Trim());
                        cmbDescription.Text = objVInstrumentType.Description.ToString();
                        txtCode.Text = objVInstrumentType.Code;
                        txtSlNo.Text = objVInstrumentType.SlNo.ToString();
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                        //.ConsumableId= Convert.ToInt32( txtConsumableId.Text.Trim());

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
                    clsInstrumentType objInstrumentType = new clsInstrumentType();
                    clsVInstrumentType objVInstrumentType = new clsVInstrumentType();
                   
                    //txtPartShapeId.Text = objVPartShape.PartShapeId.ToString();
                    //txtPartShape.Text = objVPartShape.PartShape.ToString();
                    //txtPartShapeId.Text = objVPartShape.PartShapeId.ToString();
                    //cmbPartType.Text = objVPartShape.PartTypeId.ToString();
                    //objVMachine.CompanyId = Variabl.gCompanyId   

                    objVInstrumentType.Id = Convert.ToInt32(txtId.Text);
                    objVInstrumentType.Code = txtCode.Text;
                    objVInstrumentType.Description = cmbDescription.Text;
                    objVInstrumentType.SlNo = Convert.ToInt32(txtSlNo.Text);

 


                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Updatethe information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (objInstrumentType.UpdateInstrumentType(objVInstrumentType) == true)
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
                if (General.Chk_Rec_Exist("select COUNT(*) from Instrument_Type where Id="  + txtId.Text) == true)
                {

                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Sales Enquiry' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (res == DialogResult.Yes)
                {

                    clsInstrumentType objInstrumentType = new clsInstrumentType();
                    if (objInstrumentType.DeletePartMaster(Convert.ToInt32(txtId.Text)) == true)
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

        private void frmInstrumentType_Load(object sender, EventArgs e)
        {

            User_Value = General.Retrieve_Id("select mnuInstrumentType from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmInstrumentType'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
          
            ClearFields();
            LoadDefaults();
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
        }

        private void cmbDescription_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //if (cmbDescription.Text != "")
            //{
            //    int PrevSlNo = 0;
            //    //DataTable Tbl = new DataTable();
            //    //Tbl = General.Get_DBRec_Details("Select Count(*) as tCount from Instrument_Type Where Description='" + cmbDescription.Text);
            //    if (General.Chk_Rec_Exist("Select Count(*) from Instrument_Type Where Description='" + cmbDescription.Text + "'") == true)
            //    {
            //        PrevSlNo = General.Retrieve_Id("Select Max(SlNo) from Instrument_Type Where Description='" + cmbDescription.Text + "'");
            //        txtCode.Text = General.Retrieve_Name("Select Code from Instrument_Type Where Description='" + cmbDescription.Text + "'");
            //    }

            //    int NextSlNo=PrevSlNo + 1;
            //    txtSlNo.Text = NextSlNo.ToString();
            //}
        }

        private void cmbDescription_Leave(object sender, EventArgs e)
        {
            //if(btnAdd.Text=="&Save")
            //    cmbDescription_SelectionChangeCommitted(sender, e);
        }

      
       

       





    }
}










