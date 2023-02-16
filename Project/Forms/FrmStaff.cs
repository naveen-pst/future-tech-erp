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
    public partial class FrmStaff : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;

        public FrmStaff()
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

                    btnEdit.Enabled = false; // false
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

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                  
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    groupBox1.Enabled = false;

                    break;
            }
        }

        private void FrmStaff_Load(object sender, EventArgs e)
        {
           
            ClearFields();
            chIsActive.Checked = true;
            lstNames.Enabled = true;
            LoadDefaults();
            User_Value = General.Retrieve_Id("select mnuStaff from UserRights where UserId=" + Variabl.gUserId + "");

            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmStaff'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));  
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                txtTelNo.Text = "080-";
                cmbHiringId.Text = "";
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            clsStaff objStaff = new clsStaff();
            chIsActive.Checked = true;
            objStaff.LoadDeptDesig(cmbDept, cmbDesig, cmbHiringId);
            objStaff.LoadStaff(lstNames, chIsActive);
            lblUsers.Text = lstNames.Items.Count.ToString();
           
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
            chIsActive.Checked = true;
            LoadDefaults();            
            txtEmpId.Text = General.Get_New_Id("Staff", "EmpId");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtEmpName.Focus();
        }

        private void funSave()
        {
            try
            {
                if (isValid() == true)
                {
                    clsStaff objStaff = new clsStaff();
                    clsVStaff objVStaff = new clsVStaff();

                    objVStaff.HiringId = Convert.ToInt32(cmbHiringId.Text.Trim());
                    objVStaff.EmpId = Convert.ToInt32(txtEmpId.Text.Trim());
                    objVStaff.EmpName = txtEmpName.Text.Trim();
                    objVStaff.EmpAddr = txtEmpAddr.Text.Trim();
                    objVStaff.FatherHusbName = txtFatherHusbName.Text.Trim();
                    objVStaff.DOB = dtpDOB.Value;
                    objVStaff.DOJ = dtpDOJ.Value;
                    objVStaff.BloodGroup = cmbBloodgroup.Text;
                    if (Convert.ToInt32(cmbDept.SelectedValue) > 0)
                        objVStaff.Dept = Convert.ToInt32(cmbDept.SelectedValue);
                    else
                        objVStaff.Dept =0;

                    if (Convert.ToInt32(cmbDesig.SelectedValue)>0)
                        objVStaff.Desig = Convert.ToInt32(cmbDesig.SelectedValue);
                    else
                        objVStaff.Desig = 0;

                    if (cmbSex.Text == "Male")
                        objVStaff.Sex = true;
                    else
                        objVStaff.Sex = false;

                    objVStaff.PFCodeNo = txtPFCodeNo.Text.Trim();
                    objVStaff.ESICodeNo = txtESICodeNo.Text.Trim();
                    objVStaff.Phone = txtTelNo.Text.Trim();

                    objVStaff.Email = txtEmail.Text.Trim() + lblMailExt.Text;

                    //new field personal mail
                    objVStaff.PersnlMail = txtPersonalmail.Text.Trim();

                    objVStaff.OtherDet = txtOtherDet.Text.Trim();

                    objVStaff.UserName = txtUserName.Text.Trim();
                    objVStaff.Password = txtPassword.Text.Trim();
                    objVStaff.EmpCode = txtEmployeeCode.Text.Trim();

                    objVStaff.CompanyId = Variabl.gCompanyId;
                    objVStaff.CreatedBy = Variabl.gUserId;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (objStaff.SaveStaff(objVStaff) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                            ClearFields();
                            chIsActive.Checked = true;
                            objStaff.LoadStaff(lstNames, chIsActive);                           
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

        public bool isValid()
        {
            clsStaff objStaff = new clsStaff();
            if (txtEmpName.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Employee Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtEmpName.Focus();
                return false;
            }
            else if (txtEmpAddr.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Address should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtEmpAddr.Focus();
                return false;
            }
            else if (cmbDept.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please! Select Department.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                cmbDept.Focus();
                return false;
            }

            else if (cmbDesig.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please! Select Designation.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbDesig.Focus();
                return false;
            }


            else if (txtPFCodeNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "PF CodeNo should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtPFCodeNo.Focus();
                return false;
            }
            else if (txtESICodeNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "ESI CodeNo should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtESICodeNo.Focus();
                return false;
            }
            
            else if (btnAdd.Text == "&Save" && txtUserName.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter User Name!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtUserName.Focus();
                return false;
            }
            else if (btnAdd.Text == "&Save" && txtPassword.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Pleae Enter Password!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtESICodeNo.Focus();
                return false;
            }
            else if (btnAdd.Text == "&Save" || btnEdit.Text == "&&Update")
            {
                if (objStaff.check_For_Duplication(txtEmpId) == false)
                {
                    int DupStaff = General.Retrieve_Id("select EmpId from Staff where EmpName='" + txtEmpName.Text.Trim() + "' and EmpId<>" + txtEmpId.Text + "");
                    if (DupStaff != 0)
                    {
                        bool tResult = false;
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Employee already exists! : " + DupStaff + Environment.NewLine + "Anyhow You want to Save the Data?", "e-Trans", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        if (res == DialogResult.OK)
                        {
                            tResult = true;                            
                        }
                        return tResult;
                    }
                    else
                        return true;
                }
                else                
                {
                    MessageBox.Show(Form.ActiveForm, "Employee Id Already Exist..!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    txtEmpName.Focus();
                    return false;
                }               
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
        private void EmailValidation( TextBox textname,string domainname)
        {
            string Email ="";
            if(txtEmail.Text.Contains("@") == true)
            {


                txtEmail.Text = txtEmail.Text.ToString().Split('@')[0] + "@ftepl.com";

            }
            else
            {
                txtEmail.Text = txtEmail.Text.ToString() + "@ftepl.com";
            }
        }

        private void funEdit()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
            chIsActive.Checked = true;

            if (General.Retrieve_Id("select UserId from user where UserId = "+ Variabl.gUserId + " ")== 1)
            {
                chkLeaveApproval.Enabled = true;
            }
            else
            {
                chkLeaveApproval.Enabled = false;
            }
        }

        private void funUpdate()
        {
            try
            {
                if (isValid() == true)
                {
                    clsStaff objStaff = new clsStaff();
                    clsVStaff objVStaff = new clsVStaff();

                    objVStaff.HiringId = Convert.ToInt32(cmbHiringId.Text.Trim());
                    objVStaff.EmpId = Convert.ToInt32(txtEmpId.Text.Trim());
                    objVStaff.EmpName = txtEmpName.Text.Trim();
                    objVStaff.EmpAddr = txtEmpAddr.Text.Trim();
                    objVStaff.FatherHusbName = txtFatherHusbName.Text.Trim();
                    objVStaff.DOB = dtpDOB.Value;
                    objVStaff.DOJ = dtpDOJ.Value;
                    objVStaff.BloodGroup = cmbBloodgroup.Text;
                    if (Convert.ToInt32(cmbDept.SelectedValue) > 0)
                        objVStaff.Dept = Convert.ToInt32(cmbDept.SelectedValue);
                    else
                        objVStaff.Dept = 0;

                    if (Convert.ToInt32(cmbDesig.SelectedValue) > 0)
                        objVStaff.Desig = Convert.ToInt32(cmbDesig.SelectedValue);
                    else
                        objVStaff.Desig = 0;

                    if (cmbSex.Text == "Male")
                        objVStaff.Sex = true;
                    else
                        objVStaff.Sex = false;
                    
                    
                    objVStaff.PFCodeNo = txtPFCodeNo.Text.Trim();
                    objVStaff.ESICodeNo = txtESICodeNo.Text.Trim();
                    objVStaff.Phone = txtTelNo.Text.Trim();
                    objVStaff.Email = txtEmail.Text.Trim() + lblMailExt.Text;
                    objVStaff.PersnlMail = txtPersonalmail.Text.Trim();
                    objVStaff.OtherDet = txtOtherDet.Text.Trim();

                    objVStaff.UserName = txtUserName.Text.Trim();
                    objVStaff.Password = txtPassword.Text.Trim();
                    objVStaff.EmpCode = txtEmployeeCode.Text.Trim();

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (objStaff.UpdateStaff(objVStaff) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                         
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));
                            ClearFields();
                            chIsActive.Checked = true;
                            objStaff.LoadStaff(lstNames, chIsActive);
                          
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

        private void lstNames_Click(object sender, EventArgs e)
        { 
            if (lstNames.SelectedValue != null)
            {
                try
                {
                    clsStaff objStaff = new clsStaff();
                    clsVStaff objVStaff = new clsVStaff();
                    DataTable table = new DataTable();
                    table =  objStaff.GetStaffDetails(lstNames.SelectedValue.ToString());
                    if (objVStaff.CreatedBy > 0)
                    {
                        lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVStaff.CreatedBy + " ");
                        lblCreatedOn.Text = "Creted On : " + objVStaff.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                    }

                    if (objVStaff.ModifiedBy > 0)
                    {
                        lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVStaff.ModifiedBy + " ");
                        lblModifiedOn.Text = "Modified On : " + objVStaff.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                    }

                    cmbBloodgroup.Text = table.Rows[0]["BloodGroup"].ToString(); 
                    cmbHiringId.Text = table.Rows[0]["HiringcriteriaID"].ToString();
                    txtEmpId.Text = table.Rows[0]["EmpId"].ToString();
                    txtEmpName.Text = table.Rows[0]["EmpName"].ToString();
                    txtEmpAddr.Text = table.Rows[0]["EmpAddr"].ToString();
                    txtFatherHusbName.Text = table.Rows[0]["FatherHusbName"].ToString();
                    dtpDOB.Value = Convert.ToDateTime(table.Rows[0]["DOB"]);
                    dtpDOJ.Value = Convert.ToDateTime(table.Rows[0]["DOJ"]);
                    cmbDept.SelectedValue  = table.Rows[0]["Dept"].ToString();
                    cmbDesig.SelectedValue = table.Rows[0]["Desig"].ToString();
                    if (Convert.ToBoolean(table.Rows[0]["Sex"]) == true)
                        cmbSex.Text = "Male";
                    else
                        cmbSex.Text = "Female";
                    txtPFCodeNo.Text = table.Rows[0]["PFCodeNo"].ToString();
                    txtESICodeNo.Text = table.Rows[0]["ESICodeNo"].ToString();
                    txtTelNo.Text = table.Rows[0]["Phone"].ToString();

                    txtEmail.Text = table.Rows[0]["Email"].ToString().Split('@')[0];

                    txtPersonalmail.Text = table.Rows[0]["personalmail"] == null ? "": table.Rows[0]["personalmail"].ToString();
                    txtOtherDet.Text = table.Rows[0]["OtherDet"].ToString();

                    txtUserName.Text= General.Retrieve_Name("Select UserName from User Where EmpId = " + table.Rows[0]["EmpId"].ToString());
                    txtPassword.Text= General.Retrieve_Name("Select UserPassword from User Where EmpId = " + table.Rows[0]["EmpId"].ToString());
                    txtEmployeeCode.Text = table.Rows[0]["EmpCode"].ToString();

                    string DOL = table.Rows[0]["DOL"].ToString();
                    if (DOL != "")
                    {
                        lblDOL.Visible = true;
                        lblDOL.Text = "Date of Leaving : " + DOL.Split(' ')[0].Trim();
                        btnDelete.Text = "&Revoke";
                        lnklblLeaveAllocate.Visible = false;
                    }
                    else
                    {
                        lblDOL.Text = "";
                        btnDelete.Text = "&Delete";
                        lnklblLeaveAllocate.Visible = true;
                    }
                   
                    SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value)); ;
                   
                }
                catch (Exception ee)
                {
                    MessageBox.Show(ee.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            clsStaff objStaff = new clsStaff();
            bool flag = false;
            if (btnDelete.Text == "&Delete")
            {
                DialogResult res = MessageBox.Show(Form.ActiveForm, "BEFORE deleting this Record, ensure all the accounts to this Employee is settled." + Environment.NewLine + "Since after deleting the record, You can't revert back!!!" + Environment.NewLine + "Are You sure to Delete?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                if (res == DialogResult.Yes)
                {
                    if (General.Chk_Rec_Exist("select count(*) from DailyProd where staff=" + txtEmpId.Text) == true)
                        flag = true;
                    else if (General.Chk_Rec_Exist("select count(*) from Attendance where EmpId=" + txtEmpId.Text) == true)
                        flag = true;
                    else if (General.Chk_Rec_Exist("select count(*) from Salary where EmpId=" + txtEmpId.Text) == true)
                        flag = true;
                    else if (General.Chk_Rec_Exist("select count(*) from StaffLoan where EmpId=" + txtEmpId.Text) == true)
                        flag = true;

                    if (flag == false)
                    {
                        General.Insert_Update_Delete("delete from Staff where EmpId=" + txtEmpId.Text.Trim() + ""); 
                    }
                    else if (flag == true)
                    {
                        General.Insert_Update_Delete("UPDATE Staff SET StatusC=false, DOL='" + DateTime.Now.ToShortDateString() + "' WHERE EmpId =" + txtEmpId.Text.Trim() + "");           
                    }
                    General.Insert_Update_Delete("Delete from User Where EmpId=" + txtEmpId.Text.Trim() + "");
                    MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    funClear();
                    chIsActive.Checked = true;
                    objStaff.LoadStaff(lstNames, chIsActive);                        
                }
            }
            else if (btnDelete.Text == "&Revoke")
            {
                DialogResult res = MessageBox.Show(Form.ActiveForm, "Are you sure to Revoke this Employee to the Current List...!!!", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                if (res == DialogResult.Yes)
                {
                    General.Insert_Update_Delete("update Staff set DOL=null,statusc=true where EmpId=" + txtEmpId.Text.Trim() + "");
                    btnDelete.Text = "&Delete";
                    lblDOL.Text = "";
                    chIsActive.Checked = true;
                    objStaff.LoadStaff(lstNames, chIsActive);
                    MessageBox.Show(Form.ActiveForm, "Record is now Revoked to the Current List of Employees", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                }
            }
        }

        private void chIsActive_CheckedChanged(object sender, EventArgs e)
        {
            clsStaff objStaff = new clsStaff();
            objStaff.LoadStaff(lstNames, chIsActive);
            lblUsers.Text = lstNames.Items.Count.ToString();

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            clsStaff objStaff = new clsStaff();
            funClear();
            chIsActive.Checked = true;
            objStaff.LoadStaff(lstNames, chIsActive);
            lblUsers.Text = lstNames.Items.Count.ToString();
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
       

        private void lnklblLeaveAllocate_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (txtEmpName.Text.Trim() == "")
                MessageBox.Show(Form.ActiveForm, "Employee Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            else
            {
                Variabl.gEmpId = Convert.ToInt32(txtEmpId.Text.Trim());
                Variabl.gEmpName = txtEmpName.Text.Trim();
                FrmLeave chFrmLeave = new FrmLeave();
                chFrmLeave.StartPosition = FormStartPosition.CenterScreen;
                chFrmLeave.ShowDialog(this);
            }
        }

        private void lstNames_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtEmpName.Text = (General.Retrieve_Name("select RM.FirstName from resumemanagement RM,hiringcriteria HC where RM.RMId = HC.refResumeManagementID and HC.HiringcriteriaID = " + cmbHiringId.SelectedValue + "") + General.Retrieve_Name("select RM.LastName from resumemanagement RM,hiringcriteria HC where RM.RMId = HC.refResumeManagementID and HC.HiringcriteriaID = " + cmbHiringId.SelectedValue + ""));
            txtEmpAddr.Text = General.Retrieve_Name("select RM.Address from resumemanagement RM,hiringcriteria HC where RM.RMId= HC.refResumeManagementID and HC.HiringcriteriaID= " + cmbHiringId.SelectedValue + "");
            dtpDOB.Value = General.Retrieve_Date("select RM.DOBDate from resumemanagement RM,hiringcriteria HC where RM.RMId= HC.refResumeManagementID and HC.HiringcriteriaID= " + cmbHiringId.SelectedValue + "");
            cmbDept.SelectedValue = General.Retrieve_Name("select D.Id,D.DeptName from department D,interviewquestions IQ,hiringcriteria HC where IQ.Department = D.Id and IQ.IntervieQuestionsId = HC.refInterviewQuestionsId and HC.HiringcriteriaID= " + cmbHiringId.SelectedValue + " order by DeptName ");
            cmbSex.Text = General.Retrieve_Name("select RM.Gender from resumemanagement RM,hiringcriteria HC where RM.RMId= HC.refResumeManagementID and HC.HiringcriteriaID= " + cmbHiringId.SelectedValue + "");
            txtTelNo.Text = General.Retrieve_Name("select RM.PhoneNo from resumemanagement RM,hiringcriteria HC where RM.RMId= HC.refResumeManagementID and HC.HiringcriteriaID= " + cmbHiringId.SelectedValue + "");
            txtFatherHusbName.Text = General.Retrieve_Name("select RM.FatherorHusbandName from resumemanagement RM,hiringcriteria HC where RM.RMId= HC.refResumeManagementID and HC.HiringcriteriaID= " + cmbHiringId.SelectedValue + "");
            txtEmail.Text = General.Retrieve_Name("select RM.EmailId from resumemanagement RM,hiringcriteria HC where RM.RMId= HC.refResumeManagementID and HC.HiringcriteriaID= " + cmbHiringId.SelectedValue + "");
        }

        private void lalvotId_Click(object sender, EventArgs e)
        {
            try
            {
                frmFileUpload chfrmFileUpload = new frmFileUpload();
                Variabl.gFileUploadScreenId = Screen_Id;
                Variabl.gFileUploadDocumentId = Convert.ToInt32(txtEmpId.Text);
                //Variabl.gFileUploadedBy = userId
                Variabl.gattachements = 1;

                chfrmFileUpload.StartPosition = FormStartPosition.CenterParent;
                chfrmFileUpload.ShowDialog(this);

            }


            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void lalAdhar_Click(object sender, EventArgs e)
        {
            try
            {
                frmFileUpload chfrmFileUpload = new frmFileUpload();
                Variabl.gFileUploadScreenId = Screen_Id;
                Variabl.gFileUploadDocumentId = Convert.ToInt32(txtEmpId.Text);
                //Variabl.gFileUploadedBy = userId
                Variabl.gattachements = 2;

                chfrmFileUpload.StartPosition = FormStartPosition.CenterParent;
                chfrmFileUpload.ShowDialog(this);

            }


            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void lalOtherDoc_Click(object sender, EventArgs e)
        {
            try
            {
                frmFileUpload chfrmFileUpload = new frmFileUpload();
                Variabl.gFileUploadScreenId = Screen_Id;
                Variabl.gFileUploadDocumentId = Convert.ToInt32(txtEmpId.Text);
                //Variabl.gFileUploadedBy = userId
                Variabl.gattachements = 3;

                chfrmFileUpload.StartPosition = FormStartPosition.CenterParent;
                chfrmFileUpload.ShowDialog(this);

            }


            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void cmbDept_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void chkLeaveApproval_CheckedChanged(object sender, EventArgs e)
        {
            int LeavePermission;
            if (chkLeaveApproval.Checked == true)
            {
                LeavePermission = 1;

                General.Insert_Update_Delete(" update user set LeavePermission = " + LeavePermission + "  where EmpId = " + Convert.ToInt32(txtEmpId.Text) +" ");
            }
            if(chkLeaveApproval.Checked == false)
            {
                General.Insert_Update_Delete("update user set LeavePermission = 0 ");
            }

        }

        private void txtEmail_KeyPress(object sender, KeyPressEventArgs e)
        {
            // allows only letters or numbers
            char ch = e.KeyChar;


            if (!char.IsNumber(ch) && !char.IsLetter(ch) && ch != 8 && ch != 46 && ch != 45 && ch != 95)  //8 is Backspace key; 46 is Delete key. This statement accepts dot key. 
                                                                                                          //if (!char.IsLetterOrDigit(ch) && !char.IsLetter(ch) && ch != 8 && ch != 46)   //This statement accepts dot key. 
            {
                e.Handled = true;
                MessageBox.Show("Only accept  character or letter.");
            }

            //in case future email valid validation .refer below code //sunil 15-09-2022
            //string Email = txtEmail.Text;
            //CheckAdress(Email);
        }

        public bool CheckAdress(string Adress)
        {
            if (Adress.IndexOf('@') == -1)//if there are no @ characters in the Adress
            {
                return false;
            }
            switch (Adress.Substring(Adress.IndexOf('@') + 1, Adress.IndexOf('.') - Adress.IndexOf('@') + 1))//examines the domain between the @ and the. characters
            {
                case "ftepl":
                //case "freemail":
                //case "citromail":
                    //... (any valid domain name)
                    break;
                default:
                    return false;
            }
            switch (Adress.Substring(Adress.IndexOf('.') + 1, Adress.Length - Adress.IndexOf('.') + 1))//finally examines the extension
            {
                case "com":
                //case "de":
                //case "org":
                    //... (any valid extension)
                    break;
                default:
                    return false;
            }
            //if all of these have not returned false, the adress might be valid, so
            return true;
        }
    }
}
