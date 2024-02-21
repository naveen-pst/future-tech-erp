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
    public partial class FrmProjects : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;

        public FrmProjects()
        {
            InitializeComponent();
        }

        public bool PageValid()
        {
            if (txtProjectName.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Project Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtProjectName.Focus();
                return false;
            }
            else if (Convert.ToInt32(cmbCust.SelectedValue)==0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Customer!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCust.Focus();
                return false;
            }

            else if (General.Chk_Rec_Exist("select  * from Projects where ProjectName='" + txtProjectName.Text.Replace("'", "''").Trim() + "' and CustId = " + cmbCust.SelectedValue) == true)
            {
                MessageBox.Show(Form.ActiveForm, "Project already exists for this customer!", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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
                txtProjectName.Text = "";
                txtProjectDescription.Text = "";
                
                cmbCust.SelectedValue = 0;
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
                    clsProjects objProjects = new clsProjects();
                    clsVProjects objVProjects = new clsVProjects();

                    objVProjects.Id = Convert.ToInt32(txtID.Text.Trim());
                    objVProjects.ProjectName = txtProjectName.Text.Trim();
                    objVProjects.ProjectDescription = txtProjectDescription.Text;
                    objVProjects.CustId = Convert.ToInt32(cmbCust.SelectedValue);

                    objVProjects.CompanyId = Variabl.gCompanyId;
                    objVProjects.CreatedBy = Variabl.gUserId;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {

                        if (objProjects.SaveProjectMaster(objVProjects, btnAdd) == true)
                        {

                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                            ClearFields();
                            objProjects.LoadProjects(lstNames);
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
            txtID.Text = General.Get_New_Id("Projects", "Id");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            lblItemDetails.Enabled = false;
            txtProjectName.Focus();
        }

        private void FrmProjects_Load(object sender, EventArgs e)
        {
            clsProjects objProjects = new clsProjects();
            ClearFields();
            objProjects.LoadProjects(lstNames);
            General.Load_Combo(cmbCust, "Select CustId,CustName from Customer Order by CustName");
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
                    clsProjects objProjects = new clsProjects();
                    DataTable table = new DataTable();
                    table = objProjects.GetProjectsDetails(lstNames.SelectedValue.ToString());

                    txtID.Text = table.Rows[0]["Id"].ToString();
                    txtProjectName.Text = table.Rows[0]["ProjectName"].ToString();
                    txtProjectDescription.Text = table.Rows[0]["ProjectDescription"].ToString();
                    cmbCust.SelectedValue = table.Rows[0]["CustId"].ToString();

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
            lblItemDetails.Enabled = true;
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
       
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                

                DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You Sure To Delete?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (res == DialogResult.Yes)
                {
                    string tQuery = "";
                    tQuery = ("Delete from Projects where Id=" + Convert.ToInt32(txtID.Text));
                    General.Execute_Query(tQuery);
                    MessageBox.Show(Form.ActiveForm, "Information deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    ClearFields();
                    clsProjects objProjects = new clsProjects();
                    objProjects.LoadProjects(lstNames);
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

        private void lblItemDetails_Click(object sender, EventArgs e)
        {
            Variabl.gProjectIdForItemDetails = Convert.ToInt32(txtID.Text);
            frmProjectItemDetials chfrmProjectItemDetials = new frmProjectItemDetials();
            chfrmProjectItemDetials.ShowDialog(this);
        }



    }
}
