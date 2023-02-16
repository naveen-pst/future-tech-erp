using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class FrmBanks : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;

        public FrmBanks()
        {
            InitializeComponent();
        }

        public bool PageValid()
        {
            if (txtBankName.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Bank Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtBankName.Focus();
                return false;
            }

            else if (General.Chk_Rec_Exist("select  count(*) from Banks where BankName='" + txtBankName.Text.Replace("'", "''").Trim() + "' and BankId<>" + Convert.ToInt32(txtBankID.Text)) == true)
            {
                MessageBox.Show(Form.ActiveForm, "Banks Already Exist ......!", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }

            else
            {
                return true;
            }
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

                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    groupBox1.Enabled = false;

                    break;

                case 1: //Add
                    if (User_Value != 4 && (User_Value != 1 || User_Value != 0))
                    {
                        btnAdd.Enabled = true;
                        btnAdd.Text = "&Save";
                    }

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    //chIsActive.Checked = false;
                    groupBox1.Enabled = true;

                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    groupBox1.Enabled = false;

                    break;

                case 3: //Edit
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Update";
                    }

                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;

                    groupBox1.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    groupBox1.Enabled = false;

                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";

                    }

                    if (User_Value == 12 || User_Value == 4)
                    {
                        btnDelete.Enabled = true;
                    }
                    btnReset.Enabled = true;

                    groupBox1.Enabled = true;

                    break;

                case 6: //load
                    if (User_Value != 4)
                    {
                        if (User_Value == 1 || User_Value == 0)
                        {
                            btnAdd.Enabled = true;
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

                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    groupBox1.Enabled = false;

                    break;
            }
        }

        public void ClearFields()
        {
            try
            {
                txtBankName.Text = "";
                txtOpBal.Text = "";
                txtCreditLimit.Text = "";
                rdbCredit.Checked = false;
                rdbDebit.Checked = false;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsBank objBank = new clsBank();
                    clsVBank objVBank = new clsVBank();

                    objVBank.BankId = Convert.ToInt32(txtBankID.Text.Trim());
                    objVBank.BankName = txtBankName.Text.Trim();
                    objVBank.CreditLimit = (txtCreditLimit.Text == "") ? 0 : Convert.ToInt32(txtCreditLimit.Text);
                    objVBank.BankOPBal = (txtOpBal.Text == "") ? 0 : Convert.ToInt32(txtOpBal.Text);
                    //if (rdbCredit.Checked == true)
                    //    objVBank.IsDebit = true;
                    //else if (rdbDebit.Checked == true)
                    //    objVBank.IsDebit = false;
                    objVBank.IsDebit = rdbDebit.Checked;

                    objVBank.CompanyId = Variabl.gCompanyId;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {

                        if (objBank.SaveBankMaster(objVBank, btnAdd) == true)
                        {

                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                            ClearFields();
                            objBank.LoadBank(lstNames);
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

        private void funAdd()
        {
            ClearFields();
            //LoadDefaults();
            txtBankID.Text = General.Get_New_Id("Banks", "BankId");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtBankName.Focus();
        }

        private void FrmBanks_Load(object sender, EventArgs e)
        {
            clsBank objBank = new clsBank();
            ClearFields();
            objBank.LoadBank(lstNames);
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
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

        private void btnReset_Click(object sender, EventArgs e)
        {
            funClear();
        }

        private void funClear()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));
            ClearFields();
        }

        private void lstNames_Click(object sender, EventArgs e)
        {
            if (lstNames.SelectedValue != null)
            {
                try
                {
                    clsBank objBank = new clsBank();
                    DataTable table = new DataTable();
                    table = objBank.GetStaffDetails(lstNames.SelectedValue.ToString());

                    txtBankID.Text = table.Rows[0]["BankId"].ToString();
                    txtBankName.Text = table.Rows[0]["BankName"].ToString();
                    txtCreditLimit.Text = table.Rows[0]["CreditLimit"].ToString();
                    txtOpBal.Text = table.Rows[0]["BankOPBal"].ToString();

                    if (Convert.ToBoolean(table.Rows[0]["IsDebit"].ToString()) == true)
                        rdbDebit.Checked = true;
                    else
                        rdbCredit.Checked = true;

                    //groupBox1.Enabled = false;
                    SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    groupBox1.Enabled = false;
                    btnDelete.Enabled = true;

                }
                catch (Exception ee)
                {
                    MessageBox.Show(ee.Message);
                }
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
                funSave();
            }
        }

        private void funEdit()
        {
            groupBox1.Enabled = true;
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
       
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (General.Chk_Rec_Exist("Select count(*) from FundTrans where BankId=" + Convert.ToInt32(txtBankID.Text)) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Since, Some Transaction has been made in this Bank", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }

                else if (General.Chk_Rec_Exist("Select count(*) from BankTrans where BankId=" + Convert.ToInt32(txtBankID.Text)) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Since, Some Transaction has been made in this Bank", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }

                DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You Sure To Delete?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (res == DialogResult.Yes)
                {
                    string tQuery = "";
                    tQuery = ("Delete from Banks where BankId=" + Convert.ToInt32(txtBankID.Text));
                    General.Execute_Query(tQuery);
                    MessageBox.Show(Form.ActiveForm, "Information deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    ClearFields();
                    General.Load_List(lstNames, "Select BankId,BankName from Banks Order by BankName");
                }
            }

            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void lstNames_SelectedIndexChanged(object sender, EventArgs e)
        {

        }



    }
}
