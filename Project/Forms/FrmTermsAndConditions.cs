using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using eTrans.Modules;
using eTrans.ClassImpl;
using eTrans.ClassDomain;

namespace eTrans.Forms
{
    public partial class FrmTermsAndConditions : Form
    {
        public FrmTermsAndConditions()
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
                    grpTaxDetails.Enabled = false;


                    break;

                case 1: //Add
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Save";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    //txtId.Text = "<New>";

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    grpTaxDetails.Enabled = true;
                    break;

                case 2: //Save
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    grpTaxDetails.Enabled = false;
                    break;

                case 3: //Edit
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Update";

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    grpTaxDetails.Enabled = true;
                    break;

                case 4: //Update
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    grpTaxDetails.Enabled = false;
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
                    grpTaxDetails.Enabled = false;
                    break;

                case 7: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = false;
                    btnDelete.Enabled = true;
                    btnReset.Enabled = true;
                    grpTaxDetails.Enabled = false;
                    break;

                case 8: //load
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;                   
                    grpTaxDetails.Enabled = false;
                    break;
            }
        }
        private void FrmTermsAndConditions_Load(object sender, EventArgs e)
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad));
            ClearFields();
            LoadDefaults();
        }

        public void ClearFields()
        {
            try
            {
                cmbParty.SelectedValue = 0;
                cmbPartyType.SelectedIndex  = -1;
                txtTerms.Text = "";
                cmbDays.SelectedIndex = -1;
                txtPaymentTerms.Text="0";
                cmbPriceTerms.SelectedIndex = -1;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void LoadDefaults()
        {
            cmbPartyType.DisplayMember = "Text";
            cmbPartyType.ValueMember = "Value";

            cmbPartyType.Items.Add(new { Text = "General", Value = "1" });
            cmbPartyType.Items.Add(new { Text = "Customer", Value = "2" });
            cmbPartyType.Items.Add(new { Text = "Supplier", Value = "3" });

            General.Load_Combo(cmbDays, "Select Id,Description from terms_period Order by Id");

            //cmbPartyType.Items.Add(new ListItem("Text", "Value"));

            //cmbPartyType.Items[0].Text = "General";
            //cmbParty.Items[2] = "Customer";
            //cmbParty.Items[3] = "Supplier";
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
            txtId.Text = General.Get_New_Id("TermsAndConditions", "Id");
            //objVTaxMaster.Id = Convert.ToInt16(txtId.Text.Trim());
            //txtId.Text = objVTaxMaster.Id.ToString();
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd)); ;
            
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    if ( Convert.ToInt16(cmbPartyType.SelectedValue)>1 & check_For_Duplication() == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "A Record with Party already exist...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        cmbParty.Focus();
                        return;
                    }
                    ClsTaxMaster objTaxMaster = new ClsTaxMaster();
                    ClsVTaxMaxter objVTaxMaster = new ClsVTaxMaxter();

                    objVTaxMaster.Id =Convert.ToInt32(txtId.Text.Trim());
                    objVTaxMaster.PartyType = Convert.ToInt32((cmbPartyType.SelectedItem as dynamic).Value);
                    objVTaxMaster.PartyId = Convert.ToInt32(cmbParty.SelectedValue);
                    objVTaxMaster.Terms = txtTerms.Text;
                    objVTaxMaster.TermsId = Convert.ToInt32(cmbDays.SelectedValue);
                    objVTaxMaster.PayTerms = (cmbDays.Text).ToString();
                    objVTaxMaster.PriceTerms = (cmbPriceTerms.Text).ToString();
                    objVTaxMaster.PaymentTerms = General.Val(txtPaymentTerms.Text);
                    objVTaxMaster.Note = txtNote.Text;
                 
                    

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        


                        if (objTaxMaster.SaveTaxMaxter(objVTaxMaster) == true)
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

        private bool check_For_Duplication()
        {

            if (General.Chk_Rec_Exist("Select * from TermsAndConditions where PartyType = " + (Convert.ToInt32(cmbPartyType.SelectedIndex)+1) + " and PartyId=" + cmbParty.SelectedValue) == true)
                return true;
            else
                return false;


        }

        public bool PageValid()
        {
            if (Convert.ToInt32((cmbPartyType.SelectedItem as dynamic).Value) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Party Type", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                cmbPartyType.Focus();
                return false;
            }
            else if (Convert.ToInt16(cmbPartyType.SelectedValue) >1 & Convert.ToInt32(cmbParty.SelectedValue) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Party.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                cmbParty.Focus();
                return false;
            }
            else
                return true;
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
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit));
        }

        private void funUpdate()
        {
            try
            {               
                if (PageValid() == true)
                {
                    ClsTaxMaster objTaxMaster = new ClsTaxMaster();
                    ClsVTaxMaxter objVTaxMaster = new ClsVTaxMaxter();

                    objVTaxMaster.Id =Convert.ToInt32(txtId.Text.Trim());
                    objVTaxMaster.PartyType = Convert.ToInt32((cmbPartyType.SelectedItem as dynamic).Value);
                    objVTaxMaster.PartyId = Convert.ToInt32(cmbParty.SelectedValue);
                    objVTaxMaster.Terms = txtTerms.Text;
                    objVTaxMaster.TermsId = Convert.ToInt32(cmbDays.SelectedValue);
                    objVTaxMaster.PaymentTerms = General.Val(txtPaymentTerms.Text);
                    objVTaxMaster.Note = txtNote.Text;

                    objVTaxMaster.CompanyId = Variabl.gCompanyId;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (objTaxMaster.UpdateTaxMaxter(objVTaxMaster) == true)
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            funDelete();
        }

        private void funDelete()
        {
            try
            {

                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                if (res == DialogResult.Yes)
                {
                    ClsTaxMaster objTaxMaster = new ClsTaxMaster();
                    if (objTaxMaster.DeleteTaxMaxter(txtId.Text.Trim()) == true)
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
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset));
            ClearFields();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
        }

        private void ViewFunction()
        {
            try
            {
                ClsTaxMaster objTaxMaster = new ClsTaxMaster();
                ClsVTaxMaxter objVTaxMaster = new ClsVTaxMaxter();

                if ((objTaxMaster.CountTaxMaster()) == true)
                {
                    Variabl.gViewForm = "FrmTermsAndConditions";
                    FrmView cfFrmView = new FrmView();                  
                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtId.Text = Variabl.gViewValue;
                        objVTaxMaster = objTaxMaster.GetTaxMaxter(txtId.Text.Trim());

                        txtId.Text = objVTaxMaster.Id.ToString();
                        cmbPartyType.SelectedIndex = objVTaxMaster.PartyType-1;
                        cmbPartyType_SelectionChangeCommitted(this, EventArgs.Empty);
                        cmbParty.SelectedValue = objVTaxMaster.PartyId; 
                        txtTerms.Text = objVTaxMaster.Terms.ToString();
                        txtPaymentTerms.Text = objVTaxMaster.PaymentTerms.ToString();
                        cmbDays.SelectedValue = objVTaxMaster.TermsId;
                        txtNote.Text = objVTaxMaster.Note.ToString();
                        //cboEDPercent.Text = objVTaxMaster.EdPercent.ToString();                   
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

        private void cmbPartyType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbPartyType.SelectedIndex) == 1)
            {
                General.Load_Combo(cmbParty, "Select CustId,CustName from Customer Order by CustName");
            }
            else if (Convert.ToInt32(cmbPartyType.SelectedIndex) == 2)
            {
                General.Load_Combo(cmbParty, "Select VendId,VendName from Vendor Order by VendName");
            }
        }

           

       

    }
}