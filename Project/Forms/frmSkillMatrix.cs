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
//using Microsoft.Office.Interop.Word;
using System.Drawing.Printing;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
namespace eTrans.Forms
{
    public partial class frmSkillMatrix : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;
        bool DeleteRow_flag = false;

        public frmSkillMatrix()
        {
            InitializeComponent();
        }
        private DataTable SkillMatrixGridDetails = new DataTable();
        frmSkillmatrixGridDetails chfrmSkillmatrixGridDetails = new frmSkillmatrixGridDetails();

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
            clsSkillMatrix objSkillMatrix = new clsSkillMatrix();
            objSkillMatrix.LoadSkillMatrixDefaults(cmbEmplyeCode, cmbDepartment, cmbDesig);

            
           
            
            
           
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                cmbEmplyeCode.Text = "";
                labEmpName.Text = "";
                txtRemarks.Text = "";
                cmbDepartment.Text = "";

                clsSkillMatrix objSkillMatrix = new clsSkillMatrix();
                clsVSkillMatrix objVSkillMatrix = new clsVSkillMatrix();
                SkillMatrixGridDetails = objSkillMatrix.ClearHiringCriteriaGrid();
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = SkillMatrixGridDetails;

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
            txtSkillMatrixID.Text = General.Get_New_Id("skillmatrix", "SkillMatrixId");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
           //General.Load_Combo(cmbCreated, "select UserId, UserName from User where UserId=" + Variabl.gUserId + " "); 
            txtCreated.Text = General.Retrieve_Name("Select UserName  from User where UserId=" + Variabl.gUserId + "");
            txtSkillMatrixID.Focus();
            //txtYExp.Enabled = false;
           

          
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsSkillMatrix objSkillMatrix = new clsSkillMatrix();
                    clsVSkillMatrix objVSkillMatrix = new clsVSkillMatrix();

                    objVSkillMatrix.SkillMatrixID = Convert.ToInt32((txtSkillMatrixID.Text).Trim());
                    objVSkillMatrix.EmployeeCode = Convert.ToInt32((cmbEmplyeCode.SelectedValue));
                    objVSkillMatrix.Department = Convert.ToInt32((cmbDepartment.SelectedValue));
                    objVSkillMatrix.dateofjoining = dtpDOJ.Value;
                    objVSkillMatrix.createdBy = General.Retrieve_Id("Select UserId from User where UserName='" + txtCreated.Text + "'");
                    //objVSkillMatrix.createdBy = Convert.ToInt32((cmbCreated.SelectedValue));
                    objVSkillMatrix.Remarks = txtRemarks.Text;
                    objVSkillMatrix.Designation = Convert.ToInt32((cmbDesig.SelectedValue));
                    objVSkillMatrix.CreatedDate = dtpCreatedDate.Value;
                    //objVSkillMatrix.ApprovedBy = General.Retrieve_Id("select UserId from where UserName ='" + txtApproved.Text +"' ");

                

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        SkillMatrixGridDetails = General.Grid_to_Table(dGridDetails);

                        if (objSkillMatrix.SaveSkillMatrix(objVSkillMatrix) == true)
                        {
                            objSkillMatrix.SaveGridSkillMatrix(SkillMatrixGridDetails, (Convert.ToInt32(txtSkillMatrixID.Text).ToString()), true);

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
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    SkillMatrixGridDetails.Rows[i]["SkillMatrixId"] = dGridDetails.Rows[i].Cells["SkillMatrixId"].Value;
                    SkillMatrixGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    SkillMatrixGridDetails.Rows[i]["SkillType"] = dGridDetails.Rows[i].Cells["SkillType"].Value;
                    SkillMatrixGridDetails.Rows[i]["SkillTypeId"] = dGridDetails.Rows[i].Cells["SkillTypeId"].Value;
                    SkillMatrixGridDetails.Rows[i]["Gap"] = dGridDetails.Rows[i].Cells["Gap"].Value;
                    SkillMatrixGridDetails.Rows[i]["ExistingSkill"] = dGridDetails.Rows[i].Cells["ExistingSkill"].Value;
                    SkillMatrixGridDetails.Rows[i]["RequiredSkill"] = dGridDetails.Rows[i].Cells["RequiredSkill"].Value;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public bool PageValid()
        {

            clsSkillMatrix objSkillMatrix = new clsSkillMatrix();
            if (txtSkillMatrixID.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, " SkillMatrixID should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtSkillMatrixID.Focus();
                return false;
            }
             else if ( cmbEmplyeCode.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "EmplyeCode ManagementID should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbEmplyeCode.Focus();
                return false;
            }

             else if (cmbDepartment.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Department should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbDepartment.Focus();
                return false;
            }
            if (txtCreated.Text == txtApproved.Text & btnEdit.Enabled == true & btnEdit.Text == "&Update")
            {
                MessageBox.Show(Form.ActiveForm, "Creater and Approver By cannot be same person", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtCreated.Focus();
                txtApproved.Focus();
                return false;
            }

           else if (btnAdd.Text == "&Save")
            {
                if (objSkillMatrix.GetItemDetails(txtSkillMatrixID) == false)
                {
                    MessageBox.Show(Form.ActiveForm, " Already Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    txtSkillMatrixID.Focus();
                    return false;
                }
                else
                {
                    return true;
                }
            }
           // else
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
                clsSkillMatrix objSkillMatrix = new clsSkillMatrix();
                clsVSkillMatrix objVSkillMatrix = new clsVSkillMatrix();


                if ((objSkillMatrix.CountProductDetails()) == true)
                {
                    Variabl.gViewForm = "frmSkillMatrix";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtSkillMatrixID.Text = Variabl.gViewValue;
                        objVSkillMatrix = objSkillMatrix.GetSkillMatrixDetails((txtSkillMatrixID.Text).Trim());
                        cmbEmplyeCode.SelectedValue = objVSkillMatrix.EmployeeCode;
                        cmbDepartment.SelectedValue = objVSkillMatrix.Department;
                        txtCreated.Text = General.Retrieve_Name("Select UserName from User where UserId=" + objVSkillMatrix.createdBy + "");
                        //cmbCreated.SelectedValue = objVSkillMatrix.createdBy;
                        txtRemarks.Text = objVSkillMatrix.Remarks;
                        dtpDOJ.Value = General.Retrieve_Date("select S.DOJ from staff S,skillmatrix SM where SM.SkillMatrixId = " + txtSkillMatrixID.Text + "");
                        cmbDesig.SelectedValue = objVSkillMatrix.Designation;
                        dtpCreatedDate.Value = objVSkillMatrix.CreatedDate;
                        txtApproved.Text = General.Retrieve_Name("Select UserName from User where UserId=" + objVSkillMatrix.ApprovedBy + " ");

                        SkillMatrixGridDetails = objSkillMatrix.GetGridSkillMatrixDetails(txtSkillMatrixID.Text.Trim());

                        dGridDetails.AutoGenerateColumns = false;
                        dGridDetails.DataSource = SkillMatrixGridDetails;
                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {

                            dGridDetails.Rows[i].Cells["SkillType"].Value = General.Retrieve_Name("Select SkillType from skilltype Where SkillTypeID = " +Convert.ToInt32 (dGridDetails.Rows[i].Cells["SkillTypeId"].Value.ToString()) + "  ");
                            //dGridDetails.Rows[i].Cells["SkillTypeId"].Value = Convert.ToInt32(dGridDetails.Rows[i].Cells["SkillType"].Value);
                            // dGridDetails.Rows[i].Cells["InterviewQuestionsId"].Value = General.Retrieve_Name("Select  InterviewQuestionsId from interviewquestionssub Where InterviewQuestionsId = " + HiringCriteriaGridDetails.Rows[i]["refInterviewQuestionsId"] + " and SlNo = " + HiringCriteriaGridDetails.Rows[i]["SlNo"] + "  ");
                            // dGridDetails.Rows[i].Cells["Questions"].Value = General.Retrieve_Name("Select Questions from interviewquestionssub Where InterviewQuestionsId = " + dGridDetails.Rows[i].Cells["InterviewQuestionsId"].Value + " ");
                        }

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
            txtApproved.Enabled = true;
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
                    clsSkillMatrix objSkillMatrix = new clsSkillMatrix();
                    clsVSkillMatrix objVSkillMatrix = new clsVSkillMatrix();

                    objVSkillMatrix.SkillMatrixID = Convert.ToInt32((txtSkillMatrixID.Text).Trim());
                    objVSkillMatrix.EmployeeCode = Convert.ToInt32((cmbEmplyeCode.SelectedValue));
                    objVSkillMatrix.Department = Convert.ToInt32((cmbDepartment.SelectedValue));
                    objVSkillMatrix.Designation = Convert.ToInt32((cmbDesig.SelectedValue));
                    objVSkillMatrix.Remarks = txtRemarks.Text;
                    objVSkillMatrix.createdBy = General.Retrieve_Id("Select UserId from User where UserName='" + txtCreated.Text + "'");
                    objVSkillMatrix.ApprovedBy = General.Retrieve_Id("Select UserId from User where UserName='" + txtApproved.Text + "'");
                    objVSkillMatrix.CreatedDate = dtpCreatedDate.Value;
                    

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update  the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        SkillMatrixGridDetails = General.Grid_to_Table(dGridDetails);

                        if (objSkillMatrix.UpdateSkillMatrix(objVSkillMatrix) == true)
                        {
                            if (DeleteRow_flag == true)
                            {
                                General.Insert_Update_Delete("Delete from skillmatrixsub where SkillMatrixId =" + txtSkillMatrixID.Text + " ");
                                //General.Insert_Update_Delete("Delete from PurchaseRfqSpecialProces where EnquiryId=" + txtIndentId.Text + "  and ItemId = " + Variabl.gItemId);
                            }

                            General.Insert_Update_Delete("delete from skillmatrixsub where SkillMatrixId = " + Convert.ToInt32(txtSkillMatrixID.Text) + "");

                            objSkillMatrix.SaveGridSkillMatrix(SkillMatrixGridDetails, (Convert.ToInt32(txtSkillMatrixID.Text).ToString()), false);

                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));

                            ClearFields();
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
                    clsSkillMatrix objSkillMatrix = new clsSkillMatrix();

                    if (objSkillMatrix.DeleteSkillMatrix(Convert.ToInt32(txtSkillMatrixID.Text)) == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "  Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        funClear();
                    }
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



     

      

        private void label8_Click(object sender, System.EventArgs e)
        {
            try
            {
                frmFileUpload chfrmFileUpload = new frmFileUpload();
                Variabl.gFileUploadScreenId = Screen_Id;
                Variabl.gFileUploadDocumentId = Convert.ToInt32(txtSkillMatrixID.Text);
                //Variabl.gFileUploadedBy = userId

                chfrmFileUpload.StartPosition = FormStartPosition.CenterParent;
                chfrmFileUpload.ShowDialog(this);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

      

       
      

        private void frmHiringCriteria_Load(object sender, System.EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuHiringCriteria from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmHiringCriteria'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
        }

      

      

       
        private void dGridDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            dGridAddSlno();
        }
        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells["SlNo"].Value = i.ToString();
            }
        }

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Delete)
            {
                RemoveGVRow();
            }
        }
        public void RemoveGVRow()
        {
            try
            {
                foreach (DataRow tRow in SkillMatrixGridDetails.Rows)
                {
                    if (tRow["Questions"].ToString() == dGridDetails.CurrentRow.Cells["Answers"].Value.ToString())
                    {
                        SkillMatrixGridDetails.Rows.Remove(tRow);
                        dGridDetails.DataSource = SkillMatrixGridDetails;
                        break;
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnPrint_Click(object sender, System.EventArgs e)
        {
            //General.Load_Combo(txtApproved, "select UserId, UserName from User where UserId=" + Variabl.gUserId + "  ");
            txtApproved.Text = General.Retrieve_Name("Select UserName  from User where UserId=" + Variabl.gUserId + " and UserPermission = 1");
        }

        private void cmbEmplyeCode_SelectionChangeCommitted(object sender, System.EventArgs e)
        {
            clsSkillMatrix objSkillMatrix = new clsSkillMatrix();

            labEmpName.Text = "EmployeeName: " + General.Retrieve_Name("select EmpName from staff where EmpId = " + cmbEmplyeCode.SelectedValue + "");
            dtpDOJ.Value = General.Retrieve_Date("select DOJ from staff where EmpId = " + cmbEmplyeCode.SelectedValue + " ");
            cmbDepartment.SelectedValue = General.Retrieve_Id("Select Id from Department D,staff S where S.Dept = D.Id and  S.EmpId = " + cmbEmplyeCode.SelectedValue + " ");
            cmbDesig.SelectedValue = General.Retrieve_Id("Select Id from Designation D,staff S where S.Desig = D.Id and  S.EmpId = " + cmbEmplyeCode.SelectedValue + " ");




            //if (General.Chk_Rec_Exist("SELECT * FROM staff S,skillmatrix SM where  S.Dept = SM.Department and S.Desig = SM.Designation and SM.Designation = " + cmbDesig.SelectedValue + " and SM.Department = " + cmbDepartment.SelectedValue + "  ") == true)
            //{
            //    int SKId;
            //    SKId = General.Retrieve_Id("SELECT SM.SkillMatrixId FROM staff S,skillmatrix SM where  S.Dept = SM.Department and S.Desig = SM.Designation and SM.Designation = " + cmbDesig.SelectedValue + " and SM.Department = " + cmbDepartment.SelectedValue + " order by SM.SkillMatrixId Desc limit 1 ");

            //    DataTable Tabl = General.Get_DBRec_Details("SELECT ST.SkillType as SkillType,ST.SkillTypeID as SkillTypeId  FROM skillmatrixsub SMS,skillmatrix SM,skilltype ST where SMS.SkillMatrixId =SM.SkillMatrixId and ST.SkillTypeID = SMS.SkillType and SMS.SkillMatrixId =" + SKId + "   ");

            //    dGridDetails.DataSource = null;
            //    for (int i = 0; i < Tabl.Rows.Count; i++)

            //    {
            //     dGridDetails.Rows.Add();
            //     dGridDetails.Rows[i].Cells["SkillType"].Value=Tabl.Rows[0]["SkillType"];
            //     dGridDetails.Rows[i].Cells["SkillTypeId"].Value = Tabl.Rows[0]["SkillTypeId"];
            //    }

            //}
            //else
            //{
            //    MessageBox.Show(Form.ActiveForm, " New Employee for this department or Designation   ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //}
            
                
        }

        private void btnAddRow_Click(object sender, System.EventArgs e)
        {

           
            clsSkillMatrix objSkillMatrix = new clsSkillMatrix();
            clsVSkillMatrix objVSkillMatrix = new clsVSkillMatrix();

            Variabl.gSkillMatrixId = Convert.ToInt32(txtSkillMatrixID.Text);
            Variabl.gSKGridSlNo = dGridDetails.Rows.Count;
            Variabl.gGridAddOrUpdate = true;
            Variabl.gSkillTypeDepartmentId = cmbDepartment.SelectedValue; // SUNIL 16/09/2021
            chfrmSkillmatrixGridDetails.StartPosition = FormStartPosition.CenterParent;
            chfrmSkillmatrixGridDetails.ShowDialog(this);

            if (chfrmSkillmatrixGridDetails.SkillTypeId > 0)
            {
                //Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));

            }
            
            //{
            //    int x = dGridDetails.Rows.Count;

            //    for (int i = 0; i < x; i++)
            //    {
            //        dGridDetails.Rows[i].Cells["SkillMatrixId"].Value = chfrmSkillmatrixGridDetails.SkillMatrixId;
            //        dGridDetails.Rows[i].Cells["SlNo"].Value = chfrmSkillmatrixGridDetails.SLNO;
            //        dGridDetails.Rows[i].Cells["SkillType"].Value = chfrmSkillmatrixGridDetails.SkillType;
            //        dGridDetails.Rows[i].Cells["Gap"].Value = chfrmSkillmatrixGridDetails.Gap;
            //        dGridDetails.Rows[i].Cells["ExistingSkill"].Value = chfrmSkillmatrixGridDetails.ExistingSkill;
            //        dGridDetails.Rows[i].Cells["RequiredSkill"].Value = chfrmSkillmatrixGridDetails.RequiredSkill;


            //    }
            //}

        }

        
        protected internal void Add_Or_Update_Row_Grid(DataTable dGridTable)
        {
            DataTable Table = null;
            DataColumnCollection columns = dGridTable.Columns;
            // int n;
            Table = General.Get_DBRec_Details("Select * from skilltype Where SkillTypeID = " + chfrmSkillmatrixGridDetails.SkillTypeId + " ");

            DataRow dRow;

            if (Variabl.gGridAddOrUpdate == true)
            {
                // Add Values to the new row ...
                dRow = dGridTable.NewRow();
            }
            else
            {
                dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            }


            dRow["SlNo"] = chfrmSkillmatrixGridDetails.SLNO;
            dRow["SkillMatrixId"] = chfrmSkillmatrixGridDetails.SkillMatrixId;
            dRow["SkillTypeId"] = chfrmSkillmatrixGridDetails.SkillTypeId;
            dRow["SkillType"] = chfrmSkillmatrixGridDetails.SkillType;
            dRow["Gap"] = chfrmSkillmatrixGridDetails.Gap;
            dRow["ExistingSkill"] = chfrmSkillmatrixGridDetails.ExistingSkill;
            dRow["RequiredSkill"] = chfrmSkillmatrixGridDetails.RequiredSkill;

            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetails.DataSource = dGridTable;
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                           
                dGridDetails.Rows[i].Cells["SkillType"].Value = General.Retrieve_Name("Select SkillType from skilltype Where SkillTypeID = " + dGridDetails.Rows[i].Cells["SkillTypeId"].Value + "  ");
                // dGridDetails.Rows[i].Cells["InterviewQuestionsId"].Value = General.Retrieve_Name("Select  InterviewQuestionsId from interviewquestionssub Where InterviewQuestionsId = " + HiringCriteriaGridDetails.Rows[i]["refInterviewQuestionsId"] + " and SlNo = " + HiringCriteriaGridDetails.Rows[i]["SlNo"] + "  ");
                // dGridDetails.Rows[i].Cells["Questions"].Value = General.Retrieve_Name("Select Questions from interviewquestionssub Where InterviewQuestionsId = " + dGridDetails.Rows[i].Cells["InterviewQuestionsId"].Value + " ");
            }

            
        }

        private void btnEditRow_Click(object sender, System.EventArgs e)
        {
           
            clsSkillMatrix objSkillMatrix = new clsSkillMatrix();
            clsVSkillMatrix objVSkillMatrix = new clsVSkillMatrix();
            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }

            int x = dGridDetails.Rows.Count;

            for (int i = 0; i < x; i++)
            {
                Variabl.gSKGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                Variabl.gSkillMatrixId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SkillMatrixId"].Value.ToString());
                Variabl.gSkillType = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SkillType"].Value.ToString());
                Variabl.gGap = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Gap"].Value.ToString());
                Variabl.gExisting = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ExistingSkill"].Value.ToString());
                Variabl.gRequired = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RequiredSkill"].Value.ToString());

                //Variabl.gSkillMatrixId = Convert.ToInt32(dGridDetails.Rows[i].Cells["SkillMatrixId"].Value);
               // Variabl.gSkillType = Convert.ToString(dGridDetails.Rows[i].Cells["SkillType"].Value);
               // Variabl.gGap = Convert.ToString(dGridDetails.Rows[i].Cells["Gap"].Value);
                //Variabl.gExisting = Convert.ToInt32(dGridDetails.Rows[i].Cells["ExistingSkill"].Value);
                //Variabl.gRequired = Convert.ToInt32(dGridDetails.Rows[i].Cells["RequiredSkill"].Value);
            }

            Variabl.gSkillMatrixId = Convert.ToInt32(txtSkillMatrixID.Text);
            Variabl.gGridAddOrUpdate = false;

            chfrmSkillmatrixGridDetails.StartPosition = FormStartPosition.CenterParent;
            chfrmSkillmatrixGridDetails.ShowDialog(this);

            if (chfrmSkillmatrixGridDetails.SkillTypeId > 0)
            {

                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value = Convert.ToInt32(chfrmSkillmatrixGridDetails.SLNO).ToString();
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SkillMatrixId"].Value = Convert.ToInt32(chfrmSkillmatrixGridDetails.SkillMatrixId).ToString();
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SkillType"].Value = General.Retrieve_Name("Select SkillType from skilltype Where SkillTypeID = " + chfrmSkillmatrixGridDetails.SkillTypeId + "  ");
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Gap"].Value = chfrmSkillmatrixGridDetails.Gap;
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ExistingSkill"].Value = Convert.ToInt32(chfrmSkillmatrixGridDetails.ExistingSkill).ToString();
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RequiredSkill"].Value = Convert.ToInt32(chfrmSkillmatrixGridDetails.RequiredSkill).ToString();
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SkillTypeId"].Value = Convert.ToInt32(chfrmSkillmatrixGridDetails.SkillTypeId).ToString();

            }


          
        }

        private void btnDeleteRow_Click(object sender, System.EventArgs e)
        {
            clsSkillMatrix objSkillMatrix = new clsSkillMatrix();


            // return table;

            Variabl.gSkillMatrixId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SkillMatrixId"].Value.ToString());

            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);


            if (res == DialogResult.Yes)
            {

                General.Insert_Update_Delete("Delete from skillmatrixsub where SkillMatrixId =" + txtSkillMatrixID.Text + "  and SkillType = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SkillTypeId"].Value + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
               

                if (dGridDetails.CurrentRow.Index > -1)
                {
                    DeleteRowUpdate((DataTable)dGridDetails.DataSource);
                    DeleteRow_flag = true;
                }


            }
        }
 
        private void DeleteRowUpdate(DataTable dGridDtailT)
        {
            clsSkillMatrix objSkillMatrix = new clsSkillMatrix();
            General.Insert_Update_Delete("Delete from skillmatrixsub where SkillMatrixId =" + txtSkillMatrixID.Text + "  and SkillType = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SkillTypeId"].Value + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
            DataRow dRow;
            dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            int Index = Convert.ToInt32(dGridDetails.CurrentRow.Index);
            dGridDtailT.Rows.RemoveAt(Index);

            dGridDetails.DataSource = dGridDtailT;
        }

        private void frmSkillMatrix_Load(object sender, System.EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuSkillMatrix from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmSkillMatrix'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
        }

        private void cmbDesig_SelectionChangeCommitted(object sender, System.EventArgs e)
        {

        }

        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

     
   
    }
}










