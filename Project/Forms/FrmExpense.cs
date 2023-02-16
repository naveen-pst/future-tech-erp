using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class FrmExpense : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;

        public FrmExpense()
        {
            InitializeComponent();
        }


        public bool PageValid()
        {
            if (txtExpenseName.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Expense Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtExpenseName.Focus();
                return false;
            }

            else if (General.Chk_Rec_Exist("select count(*) from Expense where ExpenseName='" + txtExpenseName.Text.Replace("'", "''").Trim() + "' and ExpenseCode<>" + Convert.ToInt32(txtExpenseCode.Text)) == true)
            {
                MessageBox.Show(Form.ActiveForm, "Expense Name Already Exist ......!", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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
                    grpExpense.Enabled = true;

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
                    //btnQuit.Enabled = true;

                    //groupBox1.Enabled = false;
                    grpExpense.Enabled = false;
                    //lstNames.Enabled = true;

                    break;
            }
        }

        public void ClearFields()
        {
            try
            {
                //txtExpenseCode.Text = "";
                txtDescription.Text = "";
                txtExpenseName.Text = "";
               
                rdbDirect.Checked = false;
                rdbIndirect.Checked = false;
                //lstNames.Enabled = true;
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
            //LoadDefaults();
            txtExpenseCode.Text = General.Get_New_Id("Expense", "ExpenseCode");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtExpenseCode.Focus();
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                   
                    clsExpense objExpense = new clsExpense();
                    clsVExpense objVExpense = new clsVExpense();

                    objVExpense.ExpenseCode = Convert.ToInt32(txtExpenseCode.Text.Trim());
                    objVExpense.ExpenseName = txtExpenseName.Text.Trim();
                    //objVIncome.CreditLimit = Convert.ToInt32(txtCreditLimit.Text);
                    objVExpense.ExpenseDesc = txtDescription.Text.Trim();
                    //if (rdbCredit.Checked == true)
                    //    objVBank.IsDebit = true;
                    //else if (rdbDebit.Checked == true)
                    //    objVBank.IsDebit = false;
                    objVExpense.IsDirect = rdbDirect.Checked;

                    //objVBank.CompanyId = Variabl.gCompanyId;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {

                        if (objExpense.SaveExpense(objVExpense, btnAdd) == true)
                        {

                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                            ClearFields();
                            objExpense.LoadExpense(lstNames);
                           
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

        private void FrmExpense_Load(object sender, EventArgs e)
        {
            clsExpense objExpense = new clsExpense();
            ClearFields();
            objExpense.LoadExpense(lstNames);
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            lstNames.Enabled = true;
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
            grpExpense.Enabled = true;
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (General.Chk_Rec_Exist("Select * from Expense where ExpenseCode=" + Convert.ToInt32(txtExpenseCode.Text)) == true)
                {
                    //MessageBox.Show(Form.ActiveForm, "Since, Some Transaction has been made in this Income", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }

                //else if (General.Chk_Rec_Exist("Select * from Income where IncomeCode=" + Convert.ToInt32(txtIncomeCode.Text)) == true)
                //{
                //    MessageBox.Show(Form.ActiveForm, "Since, Some Transaction has been made in this Income", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                //}
                string DontDel = "";
                DontDel = txtExpenseCode.Text;
                if (DontDel == "1" || DontDel == "2" || DontDel == "3" || DontDel == "4" || DontDel == "5")
                {
                    MessageBox.Show(Form.ActiveForm, "Expense Type cannot be Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                else
                {

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You Sure To Delete?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        string tQuery = "";
                        tQuery = ("Delete from Expense where ExpenseCode=" + Convert.ToInt32(txtExpenseCode.Text));
                        General.Execute_Query(tQuery);
                        MessageBox.Show(Form.ActiveForm, "Information deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        ClearFields();
                        General.Load_List(lstNames, "Select ExpenseCode,ExpenseName from Expense Order by ExpenseCode");
                        btnAdd.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Not  Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }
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

        private void lstNames_Click(object sender, EventArgs e)
        {
            if (lstNames.SelectedValue != null)
            {
                try
                {
                    clsExpense objExpense = new clsExpense();
                    DataTable table = new DataTable();
                    table = objExpense.GetStaffDetails(lstNames.SelectedValue.ToString());

                    txtExpenseCode.Text = table.Rows[0]["ExpenseCode"].ToString();
                    txtExpenseName.Text = table.Rows[0]["ExpenseName"].ToString();

                    txtDescription.Text = table.Rows[0]["ExpenseDesc"].ToString();
                    //txtOpBal.Text = table.Rows[0]["BankOPBal"].ToString();

                    if (Convert.ToBoolean(table.Rows[0]["IsDirect"].ToString()) == true)
                        rdbDirect.Checked = true;
                    else
                        rdbIndirect.Checked = true;

                    grpExpense.Enabled = false;
                    SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value)); ;
                    btnDelete.Enabled = true;
                }
                catch (Exception ee)
                {
                    MessageBox.Show(ee.Message);
                }
            }
        

        }

       
     
       
    }
}
