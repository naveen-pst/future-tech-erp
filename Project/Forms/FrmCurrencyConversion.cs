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
    public partial class FrmCurrencyConversion : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;

        public FrmCurrencyConversion()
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

                    grpCurrencyType.Enabled = false;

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

                    grpCurrencyType.Enabled = true;

                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpCurrencyType.Enabled = false;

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

                    grpCurrencyType.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpCurrencyType.Enabled = false;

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

                    grpCurrencyType.Enabled = false;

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

                    grpCurrencyType.Enabled = false;

                    break;
            }
        }


       
    

        public void LoadDefaults()
        {
            //clsConsumable objConsumable = new clsConsumable();
            //General.Load_Combo1(cboUnit, "Select MeasureName from Measurement");
            //objConsumable.LoadPartMasterDefaults(cboConsumableUnits);
            General.Load_Combo(cmbCurrency, "select CurrencyId,CurrencyName from Currencytype Order by CurrencyName");
        }
        public void ClearFields()
        {
            try
            {


                General.ClearControls(this);
                txtCurrencyId.Text = "";
                //txtCurrencyName.Text = "";
                //txtCurrancySub.Text = "";
                //txtCurrancySymbol.Text = "";
                cmbCurrency.Text = "";
                txtCurrencyAmtt.Text = "";
                
               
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
            txtCurrencyId.Text = General.Get_New_Id("currencyconversion", "CurrencyId");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtCurrencyId.Focus();
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsCurrencyConversion objCurrency = new clsCurrencyConversion();
                    clsVCurrencyConversion objVCurrency = new clsVCurrencyConversion();


                    objVCurrency.CurrencyId = Convert.ToInt16(txtCurrencyId.Text.Trim());

                    //new form requirement starts here 
                    objVCurrency.CurrencyDate = dtpCurrencyDate.Value;
                    objVCurrency.CurrencyType = Convert.ToInt16(cmbCurrency.SelectedValue);
                    if (txtCurrencyAmtt.Text.Trim() != "")
                        objVCurrency.CurrencyRate = Convert.ToDouble(txtCurrencyAmtt.Text.Trim());
                    else
                        objVCurrency.CurrencyRate = 0;


                    //objVConsumable .CompanyId = Variabl.gCompanyId;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {

                        if (objCurrency.SavePartMaster(objVCurrency) == true)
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
            clsCurrencyConversion objCurrency = new clsCurrencyConversion();


            if (   txtCurrencyId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "CurrencyId should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                   txtCurrencyId.Focus();
                return false;
            }
            //else if (txtCurrencyName.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, " CurrencyName should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //   txtCurrencyName.Focus();
            //    return false;
            //}
            //else if (txtCurrancySub.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, " CurrencySub should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtCurrancySub.Focus();
            //    return false;
            //}


            else if (txtCurrencyAmtt.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, " Currency Rate  should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtCurrencyName.Focus();
                return false;
            }
            else if (cmbCurrency.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, " Currency should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtCurrancySub.Focus();
                return false;
            }


            //else if (txtCurrancySymbol.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, " Symbol should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtCurrancySymbol.Focus();
            //    return false;
            //}
            else if (btnAdd.Text == "&Save")
            {
                if (objCurrency.GetItemDetails(txtCurrencyId) == false)
                {
                    MessageBox.Show(Form.ActiveForm, " Already Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                       txtCurrencyId.Focus();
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
                clsCurrencyConversion objCurrency = new clsCurrencyConversion();
                clsVCurrencyConversion objVCurrency = new clsVCurrencyConversion();


                if ((objCurrency.CountProductDetails()) == true)
                {
                    Variabl.gViewForm = "FrmCurrencyConversion";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtCurrencyId.Text = Variabl.gViewValue;
                        objVCurrency = objCurrency.GetPartMasterDetails((txtCurrencyId.Text).Trim());
                           
                        dtpCurrencyDate.Value = Convert.ToDateTime(objVCurrency.CurrencyDate);
                        cmbCurrency.SelectedValue = Convert.ToInt32(objVCurrency.CurrencyType);
                        txtCurrencyAmtt.Text = objVCurrency.CurrencyRate.ToString(); 
                        
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));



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
                    clsCurrencyConversion objCurrency = new clsCurrencyConversion();
                    clsVCurrencyConversion objVCurrency = new clsVCurrencyConversion();
                    

                    objVCurrency.CurrencyId = Convert.ToInt32(txtCurrencyId.Text);
                    //objVCurrency.CurrencyName = txtCurrencyName.Text;
                    //objVCurrency.CurrancySub = txtCurrancySub.Text;
                    //objVCurrency.CurrancySymbol = txtCurrancySymbol.Text;

                    objVCurrency.CurrencyDate = dtpCurrencyDate.Value;
                    objVCurrency.CurrencyType = Convert.ToInt16(cmbCurrency.SelectedValue);
                    if (txtCurrencyAmtt.Text.Trim() != "")
                        objVCurrency.CurrencyRate = Convert.ToDouble(txtCurrencyAmtt.Text.Trim());
                    else
                        objVCurrency.CurrencyRate = 0;


                    //objVMachine.CompanyId = Variabl.gCompanyId   
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Updatethe information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (objCurrency.UpdatePartMaster(objVCurrency) == true)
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

                DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You Sure To Delete?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (res == DialogResult.Yes)
                {

                    clsCurrencyConversion objCurrencyType = new clsCurrencyConversion();
                    if (objCurrencyType.DeletePartMaster(Convert.ToInt32(txtCurrencyId.Text)) == true)
                    {
                        MessageBox.Show(Form.ActiveForm, " Currency Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        funClear();
                    }
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "Currency  Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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

  
        private void frmCurrencyType_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuCurrencyConversion from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmCurrencyConversion'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            LoadDefaults();
            ClearFields();
        }

  

        





    }
}










