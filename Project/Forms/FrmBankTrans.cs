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
    public partial class FrmBankTrans : Form
    {
        public int User_Value = 0;
        bool new_flag;
        public FrmBankTrans()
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
                    //btnQuit.Enabled = true;
                    groupBox1.Enabled = false;

                   

                    break;
            }
        }

        public void ClearFields()
        {
            try
            {
                
                txtDescription.Text = "";
                txtAmount.Text = "";
                txtAmount1.Text = "";
                txtChequeNo.Text = "";
                txtDescription1.Text = "";
                rdbDeposit.Checked = false;
                rdbWithdraw.Checked = false;
                rdbBankTransfer.Checked = false;
                cboBank.Text = "";

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void FrmBankTrans_Load(object sender, EventArgs e)
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
            
        }

        public void LoadDefaults()
        {
            General.Load_Combo(cboBank, "Select * from Banks Order by BankName");
            General.Load_Combo(cboFrom, "Select * from Banks Order by BankName");
            General.Load_Combo(cboTo, "Select * from Banks Order by BankName");
   
        }

        private void rdbWithdraw_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbWithdraw.Checked == true)
            {
                groupBox4.Text = "Withdraw";
                groupBox4.Visible = true;
                groupBox5.Visible = false;

                rdbWithdraw.ForeColor = System.Drawing.Color.IndianRed;
                rdbDeposit.ForeColor = System.Drawing.Color.Black;
                rdbBankTransfer.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void rdbDeposit_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbDeposit.Checked == true)
            {
                rdbWithdraw.ForeColor = System.Drawing.Color.Black;
                rdbDeposit.ForeColor = System.Drawing.Color.IndianRed;
                rdbBankTransfer.ForeColor = System.Drawing.Color.Black;
               
                groupBox4.Text = "Deposit";
                groupBox4.Visible = true;
                groupBox5.Visible = false;
                
            }

        }

        private void rdbBankTransfer_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbBankTransfer.Checked == true)
            {
                //groupBox5.Text = "Bank-To-Bank Transfer";
                rdbWithdraw.ForeColor = System.Drawing.Color.Black;
                rdbDeposit.ForeColor = System.Drawing.Color.Black;
                rdbBankTransfer.ForeColor = System.Drawing.Color.IndianRed;
                
                groupBox4.Visible = false;
                groupBox5.Visible = true;
               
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
            txtTransId.Text = General.Get_New_Id("BankTrans", "TransId");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtTransId.Focus();
        }

        private void funSave()
        {
            try
            {
                if (isvalid() == true)
                {

                    clsBankTrans objBankTrans = new clsBankTrans();
                    clsVBankTrans objVBankTrans = new clsVBankTrans();

                    objVBankTrans.TransId = Convert.ToInt32(txtTransId.Text.Trim());
                    objVBankTrans.CHNo = txtChequeNo.Text.Trim();
                  
                    if (rdbDeposit.Checked == true)
                    {
                        objVBankTrans.DrawAmt = 0;
                        objVBankTrans.DeptAmt = Convert.ToInt32(txtAmount.Text.Trim());
                        
                        objVBankTrans.BankId = General.Retrieve_Id("select BankId from [Banks] where BankName='" + cboBank.Text + "'");
                        objVBankTrans.Descr = txtDescription.Text.Trim();
                    }
                    if (rdbWithdraw.Checked == true)
                    {
                        objVBankTrans.DeptAmt = 0;
                        objVBankTrans.DrawAmt = Convert.ToInt32(txtAmount.Text.Trim());
                        objVBankTrans.Descr = txtDescription.Text.Trim();
                        objVBankTrans.BankId = General.Retrieve_Id("select BankId from [Banks] where BankName='" + cboBank.Text + "'");
                    }
                    if (rdbBankTransfer.Checked == true)
                    {
                        objVBankTrans.DrawAmt = 0;
                        objVBankTrans.DeptAmt = Convert.ToInt32(txtAmount1.Text.Trim());
                        objVBankTrans.Descr = txtDescription1.Text.Trim();
                    }
                    objVBankTrans.DateT = dtpPODate.Value;
                    objVBankTrans.CHDate = dtpPODate.Value;
                   
                    //objVBankTrans.Descr = txtDescription.Text.Trim();
                    //objVBankTrans.Descr = txtDescription1.Text.Trim();
                    //objVBankTrans.BankId = txtBankId.Text.Trim();

                    //objVBankTrans.BankId = General.Retrieve_Id("select BankId from [Banks] where BankName='" + cboBank.Text + "'");
                    //objVBankTrans.BankId = General.Retrieve_Id("select BankId from [Banks] where BankName='" + cboFrom.Text + "'");
                    //objVBankTrans.BankId = General.Retrieve_Id("select BankId from [Banks] where BankName='" + cboTo.Text + "'");

                    //if (rdbCredit.Checked == true)
                    //    objVBank.IsDebit = true;
                    //else if (rdbDebit.Checked == true)
                    //    objVBank.IsDebit = false;
                    //objVBankTrans.IsHiddenTrans = rdbDeposit.Checked;
                    //objVBankTrans.IsHiddenTrans = rdbWithdraw.Checked;
                    //objVBankTrans.IsHiddenTrans = rdbBankTransfer.Checked;

                    objVBankTrans.CompanyId = Variabl.gCompanyId;
                    DialogResult res;
                   if (btnAdd.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                     else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {

                        if (objBankTrans.SaveBankTrans(objVBankTrans, btnAdd) == true)
                        {
                            if (btnAdd.Text == "&Save")
                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            else
                                MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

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

         public bool isvalid()
        {
            if (txtTransId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Trans Id  should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cboBank.Focus();
                return false;
            }
            else if (btnAdd.Text == "&Save")
            {
                clsBankTrans objBankTrans = new clsBankTrans();
                if (objBankTrans.check_For_Duplication(Convert.ToInt32(txtTransId.Text), new_flag) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Trans Id No Already Exist...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return true;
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
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
        }

        private void ViewFunction()
        {
            try
            {
                clsBankTrans objBankTrans = new clsBankTrans();
                clsVBankTrans objVBankTrans = new clsVBankTrans();
                if ((objBankTrans.CountBankTrans()) == true)
                {
                    Variabl.gViewForm = "FrmBankTrans";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);
                    if (Variabl.gIdSelection == true)
                    {
                        new_flag = false;

                        txtTransId.Text = Variabl.gViewValue;
                        objVBankTrans = objBankTrans.GetBankTrans(txtTransId.Text.Trim());


                        txtTransId.Text = objVBankTrans.TransId.ToString();
                        txtAmount.Text = objVBankTrans.DrawAmt.ToString();
                        txtAmount.Text = objVBankTrans.DeptAmt.ToString();
                        txtDescription.Text = objVBankTrans.Descr.ToString();
                        txtAmount1.Text = objVBankTrans.DrawAmt.ToString();
                        txtChequeNo.Text = objVBankTrans.CHNo.ToString();
                        txtDescription1.Text = objVBankTrans.Descr.ToString();

                        objVBankTrans.BankName = General.Retrieve_Name("select BankName from [Banks] where BankId=" + objVBankTrans.BankId + "");
                        //objVBankTrans.BankId = General.Retrieve_Id("select BankId from [Banks] where BankName='" + cboFrom.Text + "'");
                        //objVBankTrans.BankId = General.Retrieve_Id("select BankId from [Banks] where BankName='" + cboTo.Text + "'");
                       
                        dtpPODate.Value = Convert.ToDateTime(objVBankTrans.DateT);
                        dateTimePicker1.Value = Convert.ToDateTime(objVBankTrans.CHDate);
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    }
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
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
                //getGvDetailsIntoTable();
                    clsBankTrans objBankTrans = new clsBankTrans();
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        
                        if (objBankTrans.DeleteBankTrans(txtTransId.Text.Trim(), Convert.ToInt32(cboBank.SelectedValue)) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            funClear();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }
                }
            
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        

    
       
    }
}
