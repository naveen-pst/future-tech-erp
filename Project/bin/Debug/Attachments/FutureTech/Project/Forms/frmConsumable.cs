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
    public partial class frmConsumable : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;
        public frmConsumable()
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

                    grpConsumable.Enabled = false;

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
                    
                    grpConsumable.Enabled = true;

                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpConsumable.Enabled = false;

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

                    grpConsumable.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpConsumable.Enabled = false;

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

                    grpConsumable.Enabled = false;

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

                    grpConsumable.Enabled = false;

                    break;
            }
        }

        private void frmConsumable_Load(object sender, EventArgs e)
        {
           // new_flag = false;
            User_Value = General.Retrieve_Id("select mnuConsumable from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmConsumable'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));

            ClearFields();
            LoadDefaults();  
        }

        public void LoadDefaults()
        {
            
            clsConsumable objConsumable = new clsConsumable();

            objConsumable.LoadPartMasterDefaults(cmbConsumableUnits);
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                txtConsumableId.Text = "";
                txtConsumableDescription.Text = "";
                cmbConsumableUnits.Text = "";
               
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

            txtConsumableId.Text = General.Get_New_Id("consumable", "Consumableid");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtConsumableDescription.Focus();
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    
                    clsConsumable objConsumable = new clsConsumable();
                    clsVConsumable objVConsumable = new clsVConsumable();

                    objVConsumable.ConsumableId = Convert.ToInt32(txtConsumableId.Text.Trim());
                    objVConsumable.ConsumableDesc = txtConsumableDescription.Text.Trim();
                    objVConsumable.ConsumableUnits = cmbConsumableUnits.Text;

                    //if (cmbConsumableUnits.Text == null)
                    //    objVConsumable.ConsumableUnits = "";
                    //else
                    //    objVConsumable.ConsumableUnits = (cmbConsumableUnits.SelectedValue.ToString());





                    //objVConsumable.CompanyId = Variabl.gCompanyId;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        objVConsumable.ConsumableId = Int32.Parse(txtConsumableId.Text.Trim());
                        txtConsumableId.Text = objVConsumable.ConsumableId.ToString();

                        if (objConsumable.SavePartMaster(objVConsumable) == true)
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
           
            clsConsumable objConsumable = new clsConsumable();
            if (txtConsumableDescription.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Consumable Description should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtConsumableDescription.Focus();
                return false;
            }
            else if (cmbConsumableUnits.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "consumable Units should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbConsumableUnits.Focus();
                return false;
            }
           
            else if (btnAdd.Text == "&Save")
            {
                if (objConsumable.GetItemDetails(txtConsumableId) == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Item Already Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    //cboCategory.Focus();
                    txtConsumableDescription.Focus();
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
                clsConsumable objConsumable = new clsConsumable();
                clsVConsumable objVConsumable = new clsVConsumable();

                if ((objConsumable.CountProductDetails()) == true)
                {
                    Variabl.gViewForm = "frmConsumable";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtConsumableId.Text = Variabl.gViewValue;

                        objVConsumable = objConsumable.GetPartMasterDetails(Convert.ToInt32(txtConsumableId.Text.Trim()));

                        txtConsumableId.Text = objVConsumable.ConsumableId.ToString();
                        txtConsumableDescription.Text = objVConsumable.ConsumableDesc;
                        cmbConsumableUnits.Text = objVConsumable.ConsumableUnits;
                            //General.Retrieve_Name("select MeasureName from Measurement where MeasureCode = " + objVConsumable.ConsumableId + "");
                       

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
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsConsumable objConsumable = new clsConsumable();
                    clsVConsumable objVConsumable = new clsVConsumable();

                    objVConsumable.ConsumableId = Convert.ToInt32(txtConsumableId.Text.Trim());
                    objVConsumable.ConsumableDesc = txtConsumableDescription.Text.Trim();
                    objVConsumable.ConsumableUnits = cmbConsumableUnits.Text;



                    //if (cmbConsumableUnits.Text == "")
                    //    objVConsumable.ConsumableUnits = "";
                    //else
                    //    objVConsumable.ConsumableUnits = (cmbConsumableUnits.SelectedValue.ToString());

                  

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (objConsumable.UpdatePartMaster(objVConsumable) == true)
                        {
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

                //*************DELETION CHECK with the transaction tables***********************
                if (General.Chk_Rec_Exist("select COUNT(*) from salesenquiryspecialprocess where ConsumablecDescription=" + txtConsumableId.Text) == true)

                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Sales Enquiry' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                //else if (General.Chk_Rec_Exist("select COUNT(ItemId) from PurchaseSub where ItemId=" + txtItemId.Text) == true)
                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Purchase Bills' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                //else if (General.Chk_Rec_Exist("select COUNT(ItemId) from QuoteSub where ItemId=" + txtItemId.Text) == true)
                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Quotation' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                //else if (General.Chk_Rec_Exist("select COUNT(ItemId) from MfgPoSub where ItemId=" + txtItemId.Text) == true)
                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Purchase Order - Sales' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                //else if (General.Chk_Rec_Exist("select COUNT(ItemId) from LabPoSub where ItemId=" + txtItemId.Text) == true)
                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Purchase Order - Labour' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                //else if (General.Chk_Rec_Exist("select COUNT(ItemId) from DcInvSub where ItemId=" + txtItemId.Text) == true)
                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'DC - Sales' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                //else if (General.Chk_Rec_Exist("select COUNT(ItemId) from DcIncomingSub where ItemId=" + txtItemId.Text) == true)
                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'DC Incoming - Labour' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                //else if (General.Chk_Rec_Exist("select COUNT(ItemId) from DcSubConOutgoingSub where ItemId=" + txtItemId.Text) == true)
                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'DC Incoming - Subcontract' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                //else if (General.Chk_Rec_Exist("select COUNT(ItemId) from StoreAddSub where ItemId=" + txtItemId.Text) == true)
                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Store Transfer Note' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);


                else
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        clsConsumable objConsumable = new clsConsumable();
                        if (objConsumable.DeletePartMaster(Convert.ToInt32(txtConsumableId.Text.Trim())) == true)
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

        




    }
}
