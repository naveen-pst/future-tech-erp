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
    public partial class FrmMiscelleniousItems : Form
    {
        //DataTable cusdGridDetails = new DataTable();
        public int User_Value = 0;
        public int Screen_Id = 0;

        public FrmMiscelleniousItems()
        {
            InitializeComponent();
        }

        public bool PageValid()
        {
            if (txtItemName.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Item Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtItemName.Focus();
                return false;
            }

            else if (General.Chk_Rec_Exist("select count(*) from ServiceItems where ItemName='" + txtItemName.Text.Replace("'", "''").Trim() + "' and ItemId<>" + Convert.ToInt32(txtItemId.Text)) == true)
            {
                MessageBox.Show(Form.ActiveForm, "Item Name Already Exist ......!", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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

                    btnView.Enabled = true;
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

                    btnView.Enabled = false;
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

                    btnView.Enabled = true;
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

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;

                    groupBox1.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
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

                    btnView.Enabled = false;
                    if (User_Value == 12 || User_Value == 4)
                    {
                        btnDelete.Enabled = true;
                    }
                    btnReset.Enabled = true;

                    groupBox1.Enabled = false;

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


                    btnAdd.Enabled = true;
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    groupBox1.Enabled = false;
                    //lstCategoryCode.Enabled = true;

                    break;
            }
        }

        public void setKeys_ready(int User_Value)
        {
            switch (User_Value)
            {
                case 12: //Read & Write & Modify & Delete i.e., All Rights
                    btnAdd.Enabled = true;
                    btnDelete.Enabled = true;
                    btnView.Enabled = true;
                    btnEdit.Enabled = true;
                    btnReset.Enabled = true;
                    break;
                case 7: //Read & Write & Modify
                    btnAdd.Enabled = true;
                    btnView.Enabled = true;
                    btnEdit.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    break;
                case 4:  // Read & Modify &  Delete
                    btnAdd.Enabled = false;
                    btnView.Enabled = true;
                    btnEdit.Enabled = true;
                    btnDelete.Enabled = true;
                    btnReset.Enabled = true;
                    break;
                case 3: //Read & Write
                    btnAdd.Enabled = true;
                    btnView.Enabled = true;
                    btnEdit.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    btnQuit.Enabled = true;
                    break;
                case 1://Read Only printing Not Allowed
                case 0:
                    btnAdd.Enabled = false;
                    btnView.Enabled = true;
                    btnEdit.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    btnQuit.Enabled = true;
                    break;
            }
        }

        public void ClearFields()
        {
            try
            {
                txtItemId.Text = "";
                txtItemName.Text = "";
                txtItemCode.Text = "";
                //txtCustomerName.Text = "";
                //txtAddress.Text = "";
                //txtLstNo.Text = "";
                txtRate.Text = "";
                txtReOrder.Text = "";
                txtRackNo.Text = "";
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
            LoadDefaults();
            txtItemId.Text = General.Get_New_Id("ServiceItems", "ItemId");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtItemId.Focus();
        }

        public void LoadDefaults()
        {
            clsMiscelleniousItems objMiscelleniousItems = new clsMiscelleniousItems();
            objMiscelleniousItems.LoadServiceItems(cmbMeasurement);
            //objMiscelleniousItems.LoadServiceItems(cmbMeasurement);
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {

                    clsMiscelleniousItems objMiscelleniousItems = new clsMiscelleniousItems();
                    clsVMiscelleniousItems objVMiscelleniousItems = new clsVMiscelleniousItems();

                    objVMiscelleniousItems.ItemId = Convert.ToInt32(txtItemId.Text.Trim());
                    objVMiscelleniousItems.ItemCode = txtItemCode.Text.Trim();

                    objVMiscelleniousItems.ItemName = txtItemName.Text.Trim();
                    objVMiscelleniousItems.ROL = (txtReOrder.Text == "") ? 0 : Convert.ToInt32(txtReOrder.Text);
                    objVMiscelleniousItems.Rate = (txtRate.Text == "") ? 0 : Convert.ToInt32(txtRate.Text.Trim());
                    objVMiscelleniousItems.RackNo = txtRackNo.Text.Trim();
                    objVMiscelleniousItems.MeasureUnit = cmbMeasurement.Text.Trim();

                  
                    //objVMiscelleniousItems.IsDirect = rdbDirect.Checked;

                    objVMiscelleniousItems.CompanyId = Variabl.gCompanyId;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {

                        if (objMiscelleniousItems.SaveServiceItems(objVMiscelleniousItems, btnAdd) == true)
                        {

                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                            ClearFields();
                            objMiscelleniousItems.LoadServiceItems(lstCategoryCode);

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

        private void FrmMiscelleniousItems_Load(object sender, EventArgs e)
        {
            clsMiscelleniousItems objMiscelleniousItems = new clsMiscelleniousItems();
            ClearFields();
            User_Value = General.Retrieve_Id("select mnuCustomer from [UserRights] where userid=" + Variabl.gUserId + "");

            Screen_Id = General.Retrieve_Id("Select SlNo from [ViewRights] Where frmname='FrmCustomer'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into [OnLineUsers]([DateT],[SysId],[UserId],[UserVal],[ScreenId])VALUES ('" + DateTime.Now.ToShortDateString() + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
           
            objMiscelleniousItems.LoadServiceItems(lstCategoryCode);
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            lstCategoryCode.Enabled = true;
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
        }

        private void ViewFunction()
        {
            try
            {
                clsMiscelleniousItems objMiscelleniousItems = new clsMiscelleniousItems();
                clsVMiscelleniousItems objVMiscelleniousItems = new clsVMiscelleniousItems();

                if ((objMiscelleniousItems.CountServiceItems()) == true)
                {
                    Variabl.gViewForm = "FrmMiscelleniousItems";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtItemId.Text = Variabl.gViewValue;
                        objVMiscelleniousItems = objMiscelleniousItems.GetServiceItems(txtItemId.Text);
                        txtItemId.Text = objVMiscelleniousItems.ItemId.ToString();
                        txtItemCode.Text = objVMiscelleniousItems.ItemCode;
                        txtItemName.Text = objVMiscelleniousItems.ItemName;
                        txtRate.Text = objVMiscelleniousItems.Rate.ToString();
                        //txtLstNo.Text = objVMiscellenious.LstNo;
                        txtReOrder.Text = objVMiscelleniousItems.ROL.ToString();
                        txtRackNo.Text = objVMiscelleniousItems.RackNo.ToString();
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
            txtItemName.Focus();
        }



        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsMiscelleniousItems objMiscelleniousItems = new clsMiscelleniousItems();
                    clsVMiscelleniousItems objVMiscelleniousItems = new clsVMiscelleniousItems();

                    objVMiscelleniousItems.ItemId = Convert.ToInt32(txtItemId.Text.Trim());
                    objVMiscelleniousItems.ItemCode = txtItemCode.Text.Trim();
                    objVMiscelleniousItems.ItemName = txtItemName.Text.Trim();
                    objVMiscelleniousItems.RackNo = txtRackNo.Text.Trim();
                    //objVMiscellenious.LstNo = txtLstNo.Text.Trim();
                    objVMiscelleniousItems.ROL = Convert.ToInt32(txtReOrder.Text.Trim());
                    objVMiscelleniousItems.Rate = Convert.ToInt32(txtRate.Text.Trim());
                    //if (cboBusinessType.Text == "")
                    //    objVMiscellenious.BusinessType = 0;
                    //else
                    //    objVMiscellenious.BusinessType = Convert.ToInt32(cboBusinessType.SelectedValue.ToString());

                    objVMiscelleniousItems.CompanyId = Variabl.gCompanyId;
                    //objVMiscellenious.Date = Convert.ToString(DateTime.Now.ToString("dd/MM/yyyy"));
                    //getGvDetailsIntoTable();
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (objMiscelleniousItems.SaveServiceItems(objVMiscelleniousItems, btnAdd) == true)
                        {
                            //objMiscellenious.SaveGridCustomerMaster(cusdGridDetails, objVMiscellenious);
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
            clsMiscelleniousItems objMiscelleniousItems = new clsMiscelleniousItems();
              DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
              if (res == DialogResult.Yes)
              {
                  if (objMiscelleniousItems.DeleteServiceItems(txtItemId.Text.Trim()) == true)
                  {
                      funClear();
                      MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                  }
              }
              else
              {
                  MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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
