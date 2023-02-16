using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using eTrans.ClassDomain;
using eTrans.ClassImpl;
using eTrans.Modules;

namespace eTrans.Forms
{
    public partial class FrmCustomerEOU : Form
    {
        public FrmCustomerEOU()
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
            eDelete = 5,
            eView = 6,
            eBrows = 7,
            eLoad = 8
        }

        public void SetFormState(int eFlag)
        {
            switch (eFlag)
            {
                case 0: //Clear
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpCustomer.Enabled = false;
                    grpDetails.Enabled = false;
                    //grpList.Enabled = false;
                    break;

                case 1: //Add
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Save";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    //txtCustomerId.Text = "<New>";

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;

                    grpCustomer.Enabled = true;
                    grpDetails.Enabled = true;
                   
                    break;

                case 2: //Save
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpCustomer.Enabled = false;
                    grpDetails.Enabled = false;
                    //grpList.Enabled = false;
                    break;

                case 3: //Edit
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Update";

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;

                    grpCustomer.Enabled = true;
                    grpDetails.Enabled = true;
                    // grpList.Enabled = true;
                    break;

                case 4: //Update
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpCustomer.Enabled = false;
                    grpDetails.Enabled = false;
                    //grpList.Enabled = false;
                    break;

                case 5: //Delete
                    break;
                case 6: //View
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpCustomer.Enabled = false;
                    grpDetails.Enabled = false;
                    //grpList.Enabled = false;
                    break;

                case 7: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = false;
                    btnDelete.Enabled = true;
                    btnReset.Enabled = true;

                    grpCustomer.Enabled = false;
                    grpDetails.Enabled = false;
                    // grpList.Enabled = false;
                    break;

                case 8: //load
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;

                    grpCustomer.Enabled = false;
                    grpDetails.Enabled = false;
                    //grpList.Enabled = false;
                    break;
            }
        }

        public void ClearFields()
        {
            try
            {
                
                txtLicenseNo.Text = "";
                dtpLicenseDate.Value = DateTime.Now;
                dtpLicenseUpTo.Value = DateTime.Now;
                txtFormType.Text = "";
                txtFormNo.Text = "";
                dtpFormDate.Value = DateTime.Now;
                txtAmount.Text = "0.00";
                txtLUTNo.Text = "";
                dtpLutDate.Value = DateTime.Now;
               
                txtNotificationNo.Text = "";
                dtpNotificationDate.Value = DateTime.Now;
               
                txtAuthorisedPerson.Text = "";

                txtContactNo.Text = "";
                txtRemarks.Text = "";
               
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void FrmEOU_Load(object sender, EventArgs e)
        {
            txtCustomerId.Text = Variabl.gCustomerCode.ToString();
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad));
            ClearFields();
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
           
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd));
            txtLicenseNo.Focus();
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsCustomerEOU objEOU = new clsCustomerEOU();
                    clsVCustomerEOU objVEOU = new clsVCustomerEOU();

                    objVEOU.CustomerId = Convert.ToInt32(txtCustomerId.Text.Trim());
                    objVEOU.LicenseNo = txtLicenseNo.Text.Trim();
                    objVEOU.LicenseDate = dtpLicenseDate.Value;
                    objVEOU.LicenseUpTo = dtpLicenseUpTo.Value;
                    objVEOU.FormType = txtFormType.Text.Trim();
                    objVEOU.FormNo = txtFormNo.Text.Trim();
                    objVEOU.FormDate = dtpFormDate.Value;


                    if (txtAmount.Text.Trim() != "")
                        objVEOU.Amount = Convert.ToDecimal(txtAmount.Text.Trim());
                    else
                        objVEOU.Amount = 0;
                    objVEOU.LUTNo = txtLUTNo.Text.Trim();
                    objVEOU.LutDate = dtpLutDate.Value;
                    objVEOU.NotificationNo = txtNotificationNo.Text.Trim();

                    objVEOU.NotificatioDate = dtpNotificationDate.Value;
                    objVEOU.AuthorisedPerson = txtAuthorisedPerson.Text.Trim();
                    objVEOU.ContactNo = txtContactNo.Text.Trim();

                    objVEOU.Remarks = txtRemarks.Text.Trim();
                    objVEOU.CompanyId = Variabl.gCompanyId;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                                             
                        if (objEOU.SaveEOU(objVEOU) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave));
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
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
            if (txtCustomerId.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "CustomerId Should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtCustomerId.Focus();
                return false;
            }
            else if (txtFormType.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "FormType Should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtFormType.Focus();
                return false;
            }
            else if (txtFormNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "FormNo Should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtFormNo.Focus();
                return false;
            }
            else if (txtLUTNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "LUTNo Should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtLUTNo.Focus();
                return false;
            }
            else if (txtNotificationNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "NotificationNo Should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtNotificationNo.Focus();
                return false;
            }
            else if (txtAuthorisedPerson.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "AuthorisedPerson Should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtAuthorisedPerson.Focus();
                return false;
            }
            else if (txtContactNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "ContactNo Should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtContactNo.Focus();
                return false;
            }
            else if (txtRemarks.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Remarks Should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtRemarks.Focus();
                return false;
            }
            else if (txtAmount.Text == "" || txtAmount.Text == "0.00")
            {
                MessageBox.Show(Form.ActiveForm, "Amount should be grater than zero.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtAmount.Focus();
                return false;
            }
            else if (btnAdd.Text == "&Save")
            {
                clsCustomerEOU objEOU = new clsCustomerEOU();
                if (objEOU.GetEOU() == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Entry Already Exist......!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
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

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
        }

        private void ViewFunction()
        {
            try
            {
                clsCustomerEOU objEOU = new clsCustomerEOU();
                clsVCustomerEOU objVEOU = new clsVCustomerEOU();

                if ((objEOU.CountEOUDetails()) == true)
                {
                    Variabl.gViewForm = "FrmCustomerEOU";
                    FrmView cfFrmView = new FrmView();                                     

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtCustomerId.Text = Variabl.gViewValue;

                        objVEOU = objEOU.GetEOUDetails(txtCustomerId.Text);

                        txtCustomerId.Text = objVEOU.CustomerId.ToString();
                        txtLicenseNo.Text = objVEOU.LicenseNo;
                        dtpLicenseDate.Value = Convert.ToDateTime(objVEOU.LicenseDate);
                        dtpLicenseUpTo.Value = Convert.ToDateTime(objVEOU.LicenseUpTo);
                        txtFormType.Text = objVEOU.FormType;
                        txtFormNo.Text = objVEOU.FormNo;
                        dtpFormDate.Value = Convert.ToDateTime(objVEOU.FormDate);
                        txtAmount.Text = objVEOU.Amount.ToString();
                        txtLUTNo.Text = objVEOU.LUTNo;
                        dtpLutDate.Value = Convert.ToDateTime(objVEOU.LutDate);
                        txtNotificationNo.Text = objVEOU.NotificationNo;
                        dtpNotificationDate.Value = objVEOU.NotificatioDate;
                        txtAuthorisedPerson.Text = objVEOU.AuthorisedPerson;
                        txtContactNo.Text = objVEOU.ContactNo;
                        txtRemarks.Text = objVEOU.Remarks;                       

                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows));
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void funEdit()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit));
            txtLicenseNo.Focus();
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsCustomerEOU objEOU = new clsCustomerEOU();
                    clsVCustomerEOU objVEOU = new clsVCustomerEOU();

                    objVEOU.CustomerId = Convert.ToInt32(txtCustomerId.Text.Trim());
                    objVEOU.LicenseNo = txtLicenseNo.Text.Trim();
                    objVEOU.LicenseDate = dtpLicenseDate.Value;
                    objVEOU.LicenseUpTo = dtpLicenseUpTo.Value;
                    objVEOU.FormType = txtFormType.Text.Trim();
                    objVEOU.FormNo = txtFormNo.Text.Trim();
                    objVEOU.FormDate = dtpFormDate.Value;


                    if (txtAmount.Text.Trim() != "")
                        objVEOU.Amount = Convert.ToDecimal(txtAmount.Text.Trim());
                    else
                        objVEOU.Amount = 0;
                    objVEOU.LUTNo = txtLUTNo.Text.Trim();
                    objVEOU.LutDate = dtpLutDate.Value;
                    objVEOU.NotificationNo = txtNotificationNo.Text.Trim();

                    objVEOU.NotificatioDate = dtpNotificationDate.Value;
                    objVEOU.AuthorisedPerson = txtAuthorisedPerson.Text.Trim();
                    objVEOU.ContactNo = txtContactNo.Text.Trim();

                    objVEOU.Remarks = txtRemarks.Text.Trim();
                    objVEOU.CompanyId = Variabl.gCompanyId;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (objEOU.UpdateEOU(objVEOU) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate));
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                        }
                    }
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            funDelete();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            funClear();
        }

        private void funClear()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset));
            ClearFields();
        }
        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void funDelete()
        {
            clsCustomerEOU objEOU = new clsCustomerEOU();
            if (objEOU.DeletEOU(txtCustomerId.Text.Trim()) == true)
            {
                MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                funClear();
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
            }
        }

    }
}
