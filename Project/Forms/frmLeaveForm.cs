using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO;

using System.Drawing.Printing;

using System.Linq;
using System.Threading.Tasks;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
namespace eTrans.Forms
{
    public partial class frmLeaveFrom : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;
        bool DeleteRow_flag = false;

        public frmLeaveFrom()
        {
            InitializeComponent();
        }
       // private DataTable HiringCriteriaGridDetails = new DataTable();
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

                    grpStores.Enabled = false;
                    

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

                    grpStores.Enabled = true;

                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpStores.Enabled = false;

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

                    grpStores.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpStores.Enabled = false;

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

                    grpStores.Enabled = false;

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

                    grpStores.Enabled = false;

                    break;
            }
        }

        public void LoadDefaults()
        {
            clsLeaveFrom objLeaveFrom = new clsLeaveFrom();
            objLeaveFrom.LoadLeaveFromDefaults(txtEmployeeCode, cmbDepartment, cmbLeaveType);
            
            labEmployeeName.Text = General.Retrieve_Name("select S.EmpName from staff S,user U where U.UserId = " + Variabl.gUserId + " and U.EmpId = S.EmpId order by EmpCode");
            cmbDepartment.SelectedValue = General.Retrieve_Id("Select D.Id from Department D,staff S,user U  where D.Id = S.Dept and U.UserId = " + Variabl.gUserId + "  and U.EmpId = S.EmpId  ");
            General.Load_Combo(cmbEmployeeCodeAuth, "select S.EmpId,S.EmpCode from staff S,user U where U.EmpId = S.EmpId and U.LeavePermission = 1");
            
            //int HOD = General.Retrieve_Id(" select Id from designation where Designation = 'HOD'   ");
            //General.Load_Combo(cmbEmployeeCodeAuth, "select distinct (S.EmpId),S.EmpCode from staff S,designation D,department DP where S.Desig = "+ HOD + " and S.Dept = DP.ID and  DP.Id =  " + cmbDepartment.SelectedValue );
            //cmbDepartment.SelectedValue = General.Retrieve_Id("Select Id from Department D,staff S where S.Dept = D.Id and  S.EmpId = " + txtEmployeeCode.Text + " ");
            // General.Load_Combo(cmbEmployeeCode, "select ");
            // General.Load_Combo(cmbApprovedBy, "Select UserId,UserName from User Order by UserName"); 
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                txtEmployeeCode.Text = "";
                cmbLeaveType.Text = "";
                cmbDepartment.Text = "";   
                txtResponsibility.Text = "";
                txtAuthority.Text = "";
                txtComment.Text = "";
                // CmbLPDaysHr.Text = "";
                //txtLPNoHr.Text = "";
                //cmbGrantdayHr.Text = "";
                // txtNoOfDayHr.Text = "";
                // clsHiringCriteria objHiringCriteria = new clsHiringCriteria();
                // clsVHiringCriteria objVHiringCriteria = new clsVHiringCriteria();
                // HiringCriteriaGridDetails = objHiringCriteria.ClearHiringCriteriaGrid();
                //// dGridDetails.AutoGenerateColumns = false;
                //// dGridDetails.DataSource = HiringCriteriaGridDetails;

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
            txtLeaveId.Text = General.Get_New_Id( "leaveform", "LeaveFormId");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtLeaveId.Focus();
            txtEmployeeCode.Text = General.Retrieve_Id("select S.EmpCode from staff S, user U where U.UserId = " + Variabl.gUserId + " and U.EmpId = S.EmpId order by EmpCode").ToString();
            rdbgranted.Enabled = false;
            rbdNotGranted.Enabled = false;
            txtGrantedays.Enabled = false;

        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsLeaveFrom objLeaveFrom = new clsLeaveFrom();
                    clsVLeaveForm objVLeaveFrom = new clsVLeaveForm();

                    objVLeaveFrom.LeaveFormID = Convert.ToInt32((txtLeaveId.Text).Trim());
                    objVLeaveFrom.EmployeeId = General.Retrieve_Id("select S.EmpId from staff S,user U where U.UserId = " + Variabl.gUserId + " and U.EmpId = S.EmpId ");
                    objVLeaveFrom.Department = Convert.ToInt32((cmbDepartment.SelectedValue));
                    objVLeaveFrom.LeaveTypeID = Convert.ToInt32((cmbLeaveType.SelectedValue));
                   // objVLeaveFrom.DaysHrs = CmbLPDaysHr.Text;
                    objVLeaveFrom.From = dtpLPFrom.Value;
                    objVLeaveFrom.To = dtpLPTo.Value;
                    //objVLeaveFrom.NoOfLeaveDaysHrs = txtLPNoHr.Text;
                    objVLeaveFrom.Responsibility = txtResponsibility.Text;
                    objVLeaveFrom.NoOfLeaveDaysHrs = txtLPNoDayss.Text;                    
                    objVLeaveFrom.Reason = txtReason.Text;
                    objVLeaveFrom.ApproverEmpId = Convert.ToInt32(cmbEmployeeCodeAuth.SelectedValue);


                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        //HiringCriteriaGridDetails = General.Grid_to_Table(dGridDetails);

                        if (objLeaveFrom.SaveLeaveFrom(objVLeaveFrom) == true)
                        {
                            //objHiringCriteria.SaveGridHiringCriteria(HiringCriteriaGridDetails, (Convert.ToInt32(txtLeaveId.Text).ToString()), true);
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
        public void getGvDetailsIntoTable()
        {
            try
            {
               // int x = dGridDetails.Rows.Count;

                //for (int i = 0; i < x; i++)
                {
                   //// HiringCriteriaGridDetails.Rows[i]["HiringCriteriaId"] = dGridDetails.Rows[i].Cells["HiringCriteriaId"].Value;
                   // HiringCriteriaGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                   // HiringCriteriaGridDetails.Rows[i]["InterviewQuestionsId"] = dGridDetails.Rows[i].Cells["InterviewQuestionsId"].Value;
                   // HiringCriteriaGridDetails.Rows[i]["Questions"] = dGridDetails.Rows[i].Cells["Questions"].Value;
                   // HiringCriteriaGridDetails.Rows[i]["Answers"] = dGridDetails.Rows[i].Cells["Answers"].Value;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public bool PageValid()
        {

            clsLeaveFrom objLeaveFrom = new clsLeaveFrom();
            if (txtLeaveId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, " HiringCriteriaId should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtLeaveId.Focus();
                return false;
            }
            else if (txtEmployeeCode.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Resume ManagementID should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtEmployeeCode.Focus();
                return false;
            }

            else if (cmbDepartment.Text == "")
             {
                MessageBox.Show(Form.ActiveForm, "Department should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbDepartment.Focus();
                return false;
            }

            else if (btnAdd.Text == "&Save")
            {
                if (objLeaveFrom.GetItemDetails(txtLeaveId) == false)
                {
                    MessageBox.Show(Form.ActiveForm, " Already Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    txtLeaveId.Focus();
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

        //private bool Get_Valid_For_Grid();



        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
        }

        private void ViewFunction()
        {
            try
            {
                clsLeaveFrom objLeaveFrom = new clsLeaveFrom();
                clsVLeaveForm objVLeaveFrom = new clsVLeaveForm();


                if ((objLeaveFrom.CountProductDetails()) == true)
                {
                    Variabl.gViewForm = "frmLeaveFrom";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtLeaveId.Text = Variabl.gViewValue;
                        objVLeaveFrom = objLeaveFrom.GetLeaveFromDetails((txtLeaveId.Text).Trim());
                        txtEmployeeCode.Text= Convert.ToString(objVLeaveFrom.EmployeeId);
                        cmbDepartment.SelectedValue = objVLeaveFrom.Department;
                        cmbLeaveType.SelectedValue = objVLeaveFrom.LeaveTypeID;
                        //CmbLPDaysHr.Text = objVLeaveFrom.DaysHrs;
                        dtpLPFrom.Value = objVLeaveFrom.From;
                        dtpLPTo.Value = objVLeaveFrom.To;
                        txtResponsibility.Text = objVLeaveFrom.Responsibility;
                        txtLPNoDayss.Text = objVLeaveFrom.NoOfLeaveDaysHrs;
                       
                        txtReason.Text = objVLeaveFrom.Reason;
                        cmbEmployeeCodeAuth.SelectedValue = Convert.ToString(objVLeaveFrom.ApproverEmpId);
                        cmbEmployeeCodeAuth_SelectionChangeCommitted(null, null);
                        txtAuthority.Text = General.Retrieve_Name("select S.EmpName from staff S where EmpId = " + objVLeaveFrom.Authority + "");
                        txtGrantedays.Text = objVLeaveFrom.GrantedDaysHrs.ToString();
                        dtpFrom.Value = objVLeaveFrom.GrantedFrom;
                        dtpTo.Value = objVLeaveFrom.GrantedTo;
                        txtComment.Text = objVLeaveFrom.Comments;







                        //HiringCriteriaGridDetails = objHiringCriteria.GetGridHiringCriteria(txtLeaveId.Text.Trim());

                        //dGridDetails.AutoGenerateColumns = false;
                        //dGridDetails.DataSource = HiringCriteriaGridDetails;
                        //for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        //{
                        //    string gridQuertions;

                        //    dGridDetails.Rows[i].Cells["Questions"].Value = General.Retrieve_Name("select  Questions as Questions from interviewquestionssub IQS  where InterviewQuestionsId = (select InterviewQuestionsId from interviewquestions IQ where InterviewQuestionsId ='" + cmbDepartment.SelectedValue + "'and IQS.InterviewQuestionsId = IQ.InterviewQuestionsId)");
                        //    dGridDetails.Rows[i].Cells["Questions"].Value = General.Retrieve_Name("Select IQS.Questions from interviewquestionssub IQS,hiringcriteriasub HCS Where IQS.InterviewQuestionsId = HCS.refInterviewQuestionsId and HCS.HiringcriteriaID = " + txtHirCriteriaID.Text + " ");
                        //    General.Get_DBRec_BindGrid(dGridDetails, "select HCS.refInterviewQuestionsId as InterviewQuestionsId,IQS.Questions as Questions,HCS.HiringcriteriaID as HiringcriteriaID,HCS.Answers as Answers from interviewquestionssub IQS,hiringcriteriasub HCS  where InterviewQuestionsId = (select InterviewQuestionsId from interviewquestions IQ where InterviewQuestionsId ='" + cmbDepartment.SelectedValue + "'and IQS.InterviewQuestionsId = IQ.InterviewQuestionsId) and IQS.InterviewQuestionsId = HCS.refInterviewQuestionsId ");
                        //     dGridDetails.Rows[i].Cells["Questions"].Value = General.Retrieve_Name("select  Questions as Questions from interviewquestionssub IQS  where InterviewQuestionsId = (select InterviewQuestionsId from interviewquestions IQ where InterviewQuestionsId ='" + cmbDepartment.SelectedValue + "'and IQS.InterviewQuestionsId = IQ.InterviewQuestionsId) ");

                        //    dGridDetails.Rows[i].Cells["Questions"].Value = General.Retrieve_Name("Select  Questions from interviewquestionssub Where InterviewQuestionsId = " + HiringCriteriaGridDetails.Rows[i]["refInterviewQuestionsId"] + " and SlNo = " + HiringCriteriaGridDetails.Rows[i]["SlNo"] + "  ");
                        //    dGridDetails.Rows[i].Cells["InterviewQuestionsId"].Value = General.Retrieve_Name("Select  InterviewQuestionsId from interviewquestionssub Where InterviewQuestionsId = " + HiringCriteriaGridDetails.Rows[i]["refInterviewQuestionsId"] + " and SlNo = " + HiringCriteriaGridDetails.Rows[i]["SlNo"] + "  ");
                        //    dGridDetails.Rows[i].Cells["Questions"].Value = General.Retrieve_Name("Select Questions from interviewquestionssub Where InterviewQuestionsId = " + dGridDetails.Rows[i].Cells["InterviewQuestionsId"].Value + " ");
                        //}

                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no Record in the table.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            btnPrint.Enabled = true;
            cmbApprovedBy.Enabled = true;
            btnReview.Enabled = true;
            
            txtComment.Enabled = true;
            rdbgranted.Enabled = true;
            rbdNotGranted.Enabled = true;
            //txtAuthority.Text = General.Retrieve_Name("select S.EmpName from staff S,user U where U.UserId = " + Variabl.gUserId + " and U.EmpId = S.EmpId ");
            
            
           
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
                //if (PageValid() == true)
                {
                    clsLeaveFrom objLeaveFrom = new clsLeaveFrom();
                    clsVLeaveForm objVLeaveFrom = new clsVLeaveForm();

                    objVLeaveFrom.LeaveFormID = Convert.ToInt32((txtLeaveId.Text).Trim());
                    objVLeaveFrom.EmployeeId = Convert.ToInt32((txtEmployeeCode.Text));
                    objVLeaveFrom.Department = Convert.ToInt32((cmbDepartment.SelectedValue));
                    objVLeaveFrom.LeaveTypeID = Convert.ToInt32((cmbLeaveType.SelectedValue));
                  //  objVLeaveFrom.DaysHrs = CmbLPDaysHr.Text;
                    objVLeaveFrom.From = dtpLPFrom.Value;
                    objVLeaveFrom.To = dtpLPTo.Value;
                    objVLeaveFrom.Responsibility = txtResponsibility.Text;
                    if (txtAuthority.Text != "" && txtAuthority.Text != null)
                    {
                        objVLeaveFrom.Authority = General.Retrieve_Id("select S.EmpId from staff S, user U ,leaveform L where S.EmpName = '" + txtAuthority.Text + "' and U.EmpId = S.EmpId and L.ApproverEmpId = U.EmpId and L.ApproverEmpId = S.EmpId    order by EmpCode ");
                    }
                    
                    objVLeaveFrom.Comments = txtComment.Text;
                    //objVLeaveFrom.GrantedDaysHrs = cmbGrantdayHr.Text;
                    objVLeaveFrom.GrantedFrom = dtpFrom.Value;
                    objVLeaveFrom.GrantedTo = dtpTo.Value;
                    objVLeaveFrom.NoOfLeaveDaysHrs = txtLPNoDayss.Text;
                    objVLeaveFrom.GrantedDaysHrs = Convert.ToInt32(txtGrantedays.Text);
                    objVLeaveFrom.ApproverEmpId = Convert.ToInt32((cmbEmployeeCodeAuth.SelectedValue));
                    objVLeaveFrom.Reason = txtReason.Text;

                    




                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update  the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        //HiringCriteriaGridDetails = General.Grid_to_Table(dGridDetails);

                        if (objLeaveFrom.UpdateLeaveFrom(objVLeaveFrom) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));

                            ClearFields();
                            //if (DeleteRow_flag == true)
                            //{
                            //    General.Insert_Update_Delete("Delete from hiringcriteriasub where HiringcriteriaID =" + txtLeaveId.Text + " ");
                            //    //General.Insert_Update_Delete("Delete from PurchaseRfqSpecialProces where EnquiryId=" + txtIndentId.Text + "  and ItemId = " + Variabl.gItemId);
                            //}

                            //General.Insert_Update_Delete("delete from hiringcriteriasub where HiringcriteriaID = " + Convert.ToInt32(txtLeaveId.Text) + "");

                            //objHiringCriteria.SaveGridHiringCriteria(HiringCriteriaGridDetails, (Convert.ToInt32(txtLeaveId.Text).ToString()), false);


                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "   Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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

                //if (General.Chk_Rec_Exist("select COUNT(*) from purchase where (MachinigType = '" + txtMacName.Text + "')") == true)
                //{

                //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Sales Enquiry' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                //    //else if (General.Chk_Rec_Exist("select COUNT(MachId) from PurchaseSub where MachId=" +txtMacNameandId.Text) == true)
                //    //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Purchase Bills' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //    //else if (General.Chk_Rec_Exist("select COUNT(MachId) from QuoteSub where MachId=" +txtMacNameandId.Text) == true)
                //    //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Quotation' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //    //else if (General.Chk_Rec_Exist("select COUNT(MachId) from MfgPoSub where MachId=" +txtMacNameandId.Text) == true)
                //    //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Purchase Order - Sales' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //    //else if (General.Chk_Rec_Exist("select COUNT(MachId) from LabPoSub where MachId=" +txtMacNameandId.Text) == true)
                //    //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Purchase Order - Labour' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //    //else if (General.Chk_Rec_Exist("select COUNT(MachId) from DcInvSub where MachId=" +txtMacNameandId.Text) == true)
                //    //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'DC - Sales' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //    //else if (General.Chk_Rec_Exist("select COUNT(MachId) from DcIncomingSub where MachId=" +txtMacNameandId.Text) == true)
                //    //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'DC Incoming - Labour' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //    //else if (General.Chk_Rec_Exist("select COUNT(MachId) from DcSubConOutgoingSub where MachId=" +txtMacNameandId.Text) == true)
                //    //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'DC Incoming - Subcontract' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //    //else if (General.Chk_Rec_Exist("select COUNT(MachId) from StoreAddSub where MachId=" +txtMacNameandId.Text) == true)
                //    //    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Store Transfer Note' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                //}
                //else
                //{ 
                //DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You Sure To Delete?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (res == DialogResult.Yes)
                {
                    clsLeaveFrom objLeaveFrom = new clsLeaveFrom();

                    if (objLeaveFrom.DeleteLeaveFrom(Convert.ToInt32(txtLeaveId.Text)) == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "  Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        funClear();
                    }

                    //clsHiringCriteria objHiringCriteria = new clsHiringCriteria();

                    //if (objHiringCriteria.DeleteHiringCriteria(Convert.ToInt32(txtLeaveId.Text)) == true)
                    //{
                    //    MessageBox.Show(Form.ActiveForm, "  Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    //    funClear();
                    //}
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, " Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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

        private void btnPrint_Click(object sender, System.EventArgs e)
        {
            cmbApprovedBy.SelectedValue = Variabl.gUserId;
        }
        
        private void ChkNotGranted_CheckedChanged(object sender, System.EventArgs e)
        {
            txtAuthority.Enabled = true;
            txtComment.Enabled = true;
        }

        //private void txtLPNoOfDayHr_TextChanged(object sender, System.EventArgs e)
        //{
        //    if((cmbGrantdayHr.Text == "Days") == true )
        //    {
        //        DateTime date1 = dtpLPFrom.Value;    //DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
        //        DateTime date2 = dtpLPTo.Value;
                
        //        TimeSpan t = date2.Subtract(date1);
        //        Console.WriteLine(t);
        //       // txtLPNoHr.Text = Convert.ToString( t.TotalDays);
                
        //    }

        //     if((cmbGrantdayHr.Text == "Hours") == true )
        //     {
        //         DateTime date1 = dtpLPFrom.Value;    //DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
        //         DateTime date2 = dtpLPTo.Value;

        //         TimeSpan t = date2.Subtract(date1);
        //         Console.WriteLine(t);
        //         //txtLPNoHr.Text = Convert.ToString(t.TotalHours)+ ":"+ Convert.ToString(t.TotalMinutes) ;

        //     }
        //     if ((cmbGrantdayHr.Text == "Days") == true)
        //     {
        //         if (dtpLPFrom.Value == dtpLPTo.Value)

        //         {
        //             DateTime date1 = dtpLPFrom.Value;    //DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
        //             DateTime date2 = dtpLPTo.Value;

        //             TimeSpan t = date2.Subtract(date1);
        //             Console.WriteLine(t);
        //            // txtLPNoHr.Text = Convert.ToString(t.TotalDays);

        //         }
        //     }



        //}


        private void TotalDaysHrs()
        {
            if ((dtpLPFrom.Value != dtpLPTo.Value ) == true)
            {
                DateTime StartDate = dtpLPFrom.Value;    //DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
                DateTime EndDate = dtpLPTo.Value;

                int days = (EndDate.Date - StartDate.Date).Days;
                txtLPNoDayss.Text = days.ToString(); 

                //if (date1.Day == date2.Day)
                //{
                //    double a = date1.Hour;
                //    double b = date2.Hour;
                //    double c = b - a;
                //   // txtLPNoHr.Text = Convert.ToString(c);
                //}
                //else
                //{
                //    txtLPNoDayss.Text = Convert.ToString(t.TotalDays);
                //    double a = date1.Hour;
                //    double b = date2.Hour;
                //    double c = b - a;
                //   // txtLPNoHr.Text = Convert.ToString(c);
                //}

            }

            else if (((dtpLPFrom.Value == dtpLPTo.Value) == true))
            {
                DateTime date1 = dtpLPFrom.Value;    //DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
                DateTime date2 = dtpLPTo.Value;

                TimeSpan t = date2.Subtract(date1);
                Console.WriteLine(t);
                txtLPNoDayss.Text = Convert.ToString("1");
                //txtLPNoHr.Text = Convert.ToString(t.TotalHours);

            }
        }
        private void TotalDaysHrsGranted()
        {
            if ((dtpFrom.Value != dtpTo.Value) == true)
            {
                DateTime StartDate = dtpFrom.Value;    //DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
                DateTime EndDate = dtpTo.Value;

                int days = (EndDate.Date - StartDate.Date).Days;
                txtGrantedays.Text = days.ToString();
            }
            else if (((dtpFrom.Value == dtpTo.Value) == true))
            {
                DateTime date1 = dtpFrom.Value;    //DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss");
                DateTime date2 = dtpTo.Value;

                TimeSpan t = date2.Subtract(date1);
                Console.WriteLine(t);
                txtGrantedays.Text = Convert.ToString("1");
                //txtLPNoHr.Text = Convert.ToString(t.TotalHours);

            }
            
        }
        
        private void rdbgranted_CheckedChanged(object sender, System.EventArgs e)
        {
           // cmbGrantdayHr.Enabled = true;
            //txtNoOfDayHr.Enabled = true;
            dtpFrom.Enabled = true;
            dtpTo.Enabled = true;
            txtGrantedays.Enabled = true;
        }

        private void frmLeaveFrom_Load(object sender, System.EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuLeaveFrom from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmLeaveFrom'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
        }

        private void dtpLPFrom_ValueChanged(object sender, System.EventArgs e)
        {

        }

        private void dtpLPTo_ValueChanged(object sender, System.EventArgs e)
        {

        }

        private void dtpLPFrom_Leave(object sender, System.EventArgs e)
        {
            TotalDaysHrs();
        }  

        private void dtpLPTo_Leave(object sender, System.EventArgs e)
        {
            TotalDaysHrs();
        }

        private void cmbEmployeeCodeAuth_SelectionChangeCommitted(object sender, EventArgs e)
        {
            label15.Text = General.Retrieve_Name("Select EmpName from staff Where EmpId=" + cmbEmployeeCodeAuth.SelectedValue);
            //label15.Text = General.Retrieve_Name("select S.EmpName from staff S,user U where U.UserId = " + Variabl.gUserId + " and U.EmpId = S.EmpId order by EmpCode");
        }

        private void btnReview_Click(object sender, EventArgs e)
        { 
            txtAuthority.Text = General.Retrieve_Name("select S.EmpName from staff S, user U ,leaveform L where U.UserId = " + Variabl.gUserId + " and U.EmpId = S.EmpId and L.ApproverEmpId = U.EmpId and L.ApproverEmpId = S.EmpId and L.LeaveFormId = " + Convert.ToInt32(txtLeaveId.Text) + "   order by EmpCode").ToString();
        }

        private void dtpTo_Leave(object sender, EventArgs e)
        {
            TotalDaysHrsGranted();
        }

        private void dtpFrom_Leave(object sender, EventArgs e)
        {
            TotalDaysHrsGranted();
        }

        //private void cmbDepartment_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    int HOD = General.Retrieve_Id(" select Id from designation where Designation = 'HOD'  ");
        //    General.Load_Combo(cmbEmployeeCodeAuth, "select S.EmpId,S.EmpCode from staff S,designation D where S.Desig = " + HOD + " and S.Dept =  "+ cmbDepartment.SelectedValue + " order by S.EmpCode");
        //}
    }
}










