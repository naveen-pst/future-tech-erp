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
    public partial class frmHiringCriteria : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;
        bool DeleteRow_flag = false;
       
        public frmHiringCriteria()
        {
            InitializeComponent();
        }
        private DataTable HiringCriteriaGridDetails = new DataTable();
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
            clsHiringCriteria objHiringCriteria = new clsHiringCriteria();
            objHiringCriteria.LoadHiringCriteriaDefaults(cmbRMID, cmbDepartment);
            General.Load_Combo(cmbApprovedBy, "Select UserId,UserName from User Order by UserName"); 
           
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                cmbRMID.Text = "";
                labLName.Text = "";
                labFName.Text = "";
                txtRemarks.Text = "";
                cmbDepartment.Text = "";
                clsHiringCriteria objHiringCriteria = new clsHiringCriteria();
                clsVHiringCriteria objVHiringCriteria = new clsVHiringCriteria();
                HiringCriteriaGridDetails = objHiringCriteria.ClearHiringCriteriaGrid();
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = HiringCriteriaGridDetails;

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
            txtHirCriteriaID.Text = General.Get_New_Id("hiringcriteria", "HiringcriteriaID");
           SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
           txtHirCriteriaID.Focus();
            //txtYExp.Enabled = false;
           

          
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsHiringCriteria objHiringCriteria = new clsHiringCriteria();
                    clsVHiringCriteria objVHiringCriteria = new clsVHiringCriteria();

                    objVHiringCriteria.HirCriteriaID = Convert.ToInt32((txtHirCriteriaID.Text).Trim());
                    objVHiringCriteria.RMId = Convert.ToInt32((cmbRMID.SelectedValue));
                    objVHiringCriteria.Department = Convert.ToInt32((cmbDepartment.SelectedValue));
                    objVHiringCriteria.Remarks = txtRemarks.Text;

                

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        HiringCriteriaGridDetails = General.Grid_to_Table(dGridDetails);

                        if (objHiringCriteria.SaveHiringCriteria(objVHiringCriteria) == true)
                        {
                            objHiringCriteria.SaveGridHiringCriteria(HiringCriteriaGridDetails, (Convert.ToInt32(txtHirCriteriaID.Text).ToString()), true);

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
                    HiringCriteriaGridDetails.Rows[i]["HiringCriteriaId"] = dGridDetails.Rows[i].Cells["HiringCriteriaId"].Value;
                    HiringCriteriaGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    HiringCriteriaGridDetails.Rows[i]["InterviewQuestionsId"] = dGridDetails.Rows[i].Cells["InterviewQuestionsId"].Value;
                    HiringCriteriaGridDetails.Rows[i]["Questions"] = dGridDetails.Rows[i].Cells["Questions"].Value;
                    HiringCriteriaGridDetails.Rows[i]["Answers"] = dGridDetails.Rows[i].Cells["Answers"].Value;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public bool PageValid()
        {

            clsHiringCriteria objHiringCriteria = new clsHiringCriteria();
            if (txtHirCriteriaID.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, " HiringCriteriaId should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtHirCriteriaID.Focus();
                return false;
            }
             else if ( cmbRMID.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Resume ManagementID should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbRMID.Focus();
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
                if (objHiringCriteria.GetItemDetails(txtHirCriteriaID) == false)
                {
                    MessageBox.Show(Form.ActiveForm, " Already Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    txtHirCriteriaID.Focus();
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
                clsHiringCriteria objHiringCriteria = new clsHiringCriteria();
                clsVHiringCriteria objVHiringCriteria = new clsVHiringCriteria();


                if ((objHiringCriteria.CountProductDetails()) == true)
                {
                    Variabl.gViewForm = "frmHiringCriteria";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtHirCriteriaID.Text = Variabl.gViewValue;
                        objVHiringCriteria = objHiringCriteria.GetHiringCriteriaDetails((txtHirCriteriaID.Text).Trim());
                        cmbRMID.SelectedValue = objVHiringCriteria.RMId;
                        cmbRMID_SelectionChangeCommitted(null, null);
                        cmbDepartment.SelectedValue = objVHiringCriteria.Department;
                        cmbApprovedBy.SelectedValue = objVHiringCriteria.ApprovedBy;

                        HiringCriteriaGridDetails = objHiringCriteria.GetGridHiringCriteria(txtHirCriteriaID.Text.Trim());

                        dGridDetails.AutoGenerateColumns = false;
                        dGridDetails.DataSource = HiringCriteriaGridDetails;
                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                        //    string gridQuertions;

                            //dGridDetails.Rows[i].Cells["Questions"].Value = General.Retrieve_Name("select  Questions as Questions from interviewquestionssub IQS  where InterviewQuestionsId = (select InterviewQuestionsId from interviewquestions IQ where InterviewQuestionsId ='" + cmbDepartment.SelectedValue + "'and IQS.InterviewQuestionsId = IQ.InterviewQuestionsId)");
                        //    //dGridDetails.Rows[i].Cells["Questions"].Value = General.Retrieve_Name("Select IQS.Questions from interviewquestionssub IQS,hiringcriteriasub HCS Where IQS.InterviewQuestionsId = HCS.refInterviewQuestionsId and HCS.HiringcriteriaID = " + txtHirCriteriaID.Text + " ");
                       // General.Get_DBRec_BindGrid(dGridDetails, "select HCS.refInterviewQuestionsId as InterviewQuestionsId,IQS.Questions as Questions,HCS.HiringcriteriaID as HiringcriteriaID,HCS.Answers as Answers from interviewquestionssub IQS,hiringcriteriasub HCS  where InterviewQuestionsId = (select InterviewQuestionsId from interviewquestions IQ where InterviewQuestionsId ='" + cmbDepartment.SelectedValue + "'and IQS.InterviewQuestionsId = IQ.InterviewQuestionsId) and IQS.InterviewQuestionsId = HCS.refInterviewQuestionsId ");
                        //   // dGridDetails.Rows[i].Cells["Questions"].Value = General.Retrieve_Name("select  Questions as Questions from interviewquestionssub IQS  where InterviewQuestionsId = (select InterviewQuestionsId from interviewquestions IQ where InterviewQuestionsId ='" + cmbDepartment.SelectedValue + "'and IQS.InterviewQuestionsId = IQ.InterviewQuestionsId) ");

                            dGridDetails.Rows[i].Cells["Questions"].Value = General.Retrieve_Name("Select distinct(Questions),SlNo from interviewquestionssub Where InterviewQuestionsId = " + HiringCriteriaGridDetails.Rows[i]["refInterviewQuestionsId"] + " and SlNo = " + HiringCriteriaGridDetails.Rows[i]["SlNo"] + "  order by SlNo ");
                            dGridDetails.Rows[i].Cells["InterviewQuestionsId"].Value = General.Retrieve_Name("Select  InterviewQuestionsId from interviewquestionssub Where InterviewQuestionsId = " + HiringCriteriaGridDetails.Rows[i]["refInterviewQuestionsId"] + " and SlNo = " + HiringCriteriaGridDetails.Rows[i]["SlNo"] + " order by SlNo ");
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
            cmbApprovedBy.Enabled = true;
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
                    clsHiringCriteria objHiringCriteria = new clsHiringCriteria();
                    clsVHiringCriteria objVHiringCriteria = new clsVHiringCriteria();

                    objVHiringCriteria.HirCriteriaID = Convert.ToInt32((txtHirCriteriaID.Text).Trim());
                    objVHiringCriteria.RMId = Convert.ToInt32((cmbRMID.SelectedValue));
                    objVHiringCriteria.Department = Convert.ToInt32((cmbDepartment.SelectedValue));
                    objVHiringCriteria.Remarks = txtRemarks.Text;
                    objVHiringCriteria.ApprovedBy = Convert.ToInt32(cmbApprovedBy.SelectedValue);
               

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update  the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        HiringCriteriaGridDetails = General.Grid_to_Table(dGridDetails);

                        if (objHiringCriteria.UpdateHiringCriteria(objVHiringCriteria) == true)
                        {
                            if (DeleteRow_flag == true)
                            {
                                General.Insert_Update_Delete("Delete from hiringcriteriasub where HiringcriteriaID =" + txtHirCriteriaID.Text + " ");
                                //General.Insert_Update_Delete("Delete from PurchaseRfqSpecialProces where EnquiryId=" + txtIndentId.Text + "  and ItemId = " + Variabl.gItemId);
                            }

                            General.Insert_Update_Delete("delete from hiringcriteriasub where HiringcriteriaID = " + Convert.ToInt32(txtHirCriteriaID.Text) + "");

                            objHiringCriteria.SaveGridHiringCriteria(HiringCriteriaGridDetails, (Convert.ToInt32(txtHirCriteriaID.Text).ToString()), false);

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
                    clsHiringCriteria objHiringCriteria = new clsHiringCriteria();

                    if (objHiringCriteria.DeleteHiringCriteria(Convert.ToInt32(txtHirCriteriaID.Text)) == true)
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
                Variabl.gFileUploadDocumentId = Convert.ToInt32(txtHirCriteriaID.Text);
                //Variabl.gFileUploadedBy = userId

                chfrmFileUpload.StartPosition = FormStartPosition.CenterParent;
                chfrmFileUpload.ShowDialog(this);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbRMID_SelectionChangeCommitted(object sender, System.EventArgs e)
        {
            labFName.Text = "First Name: " + General.Retrieve_Name("select FirstName from resumemanagement where RMId = " + cmbRMID.SelectedValue + "");
            labLName.Text = "Last Name:" + General.Retrieve_Name("select LastName from resumemanagement where RMId = " + cmbRMID.SelectedValue + "");

           
        }

        private void cmbDepartment_SelectionChangeCommitted(object sender, System.EventArgs e)
        {
            General.Get_DBRec_BindGrid(dGridDetails, "select IQ.IntervieQuestionsId as InterviewQuestionsId, IQS.Questions as Questions from interviewquestions IQ,interviewquestionssub IQS ,department D" +
                " where IQ.IntervieQuestionsId = IQS.InterviewQuestionsId and D.Id = IQ.Department and  IQ.Department = " + cmbDepartment.SelectedValue + " order by IQS.SlNo");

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
                foreach (DataRow tRow in HiringCriteriaGridDetails.Rows)
                {
                    if (tRow["Questions"].ToString() == dGridDetails.CurrentRow.Cells["Answers"].Value.ToString())
                    {
                        HiringCriteriaGridDetails.Rows.Remove(tRow);
                        dGridDetails.DataSource = HiringCriteriaGridDetails;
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
            cmbApprovedBy.SelectedValue = Variabl.gUserId;
        }

        //private void btnPrint_Click(object sender, System.EventArgs e)
        //{
        //    //object fileName = Path.Combine(System.Windows.Forms.Application.StartupPath, @"E:\Projects\Future Tech Engg Pvt Ltd C#\Project\bin\Debug\Templates\Future tech - appointment order ArunKumar - Copy.docx");
        //    //Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.Application { Visible = true };
        //    //Microsoft.Office.Interop.Word.Document aDoc = wordApp.Documents.Open(fileName, ReadOnly: false, Visible: true);
        //    //aDoc.Activate();
        //    //FindAndReplace(wordApp, "{Presentdate}", "Today");
        //    //aDoc.SaveAs(@"E:\Projects\Future Tech Engg Pvt Ltd C#\Project\bin\Debug\Templates\appointment.docx");
        //    //aDoc.PrintPreview();


        //    var doc = new Microsoft.Office.Interop.Word.Application().Documents.Open(@"E:\Projects\Future Tech Engg Pvt Ltd C#\Project\bin\Debug\Templates\appointment Order.dotx");

        //    doc.Content.Find.Execute("{Presentdate}", false, true, false, false, false, true, 1, false, "Today", 2,
        //    false, false, false, false);
        //}


        //private void FindAndReplace(Microsoft.Office.Interop.Word.Application doc, object findText, object replaceWithText)
        //{
        //    //options
        //    object matchCase = false;
        //    object matchWholeWord = true;
        //    object matchWildCards = false;
        //    object matchSoundsLike = false;
        //    object matchAllWordForms = false;
        //    object forward = true;
        //    object format = false;
        //    object matchKashida = false;
        //    object matchDiacritics = false;
        //    object matchAlefHamza = false;
        //    object matchControl = false;
        //    object read_only = false;
        //    object visible = true;
        //    object replace = 2;
        //    object wrap = 1;
        //    //execute find and replace
        //    doc.Selection.Find.Execute(ref findText, ref matchCase, ref matchWholeWord,
        //        ref matchWildCards, ref matchSoundsLike, ref matchAllWordForms, ref forward, ref wrap, ref format, ref replaceWithText, ref replace,
        //        ref matchKashida, ref matchDiacritics, ref matchAlefHamza, ref matchControl);
        //}


        //    private void SearchReplace()
        //    {

        //        Microsoft.Office.Interop.Word._Application app = new Microsoft.Office.Interop.Word.Application();
        //        Microsoft.Office.Interop.Word.Document doc = app.Documents.Open(@"E:\Projects\Future Tech Engg Pvt Ltd C#\Project\bin\Debug\Templates\Future tech - appointment order ArunKumar - Copy.docx");
        //        app.Visible = true;
        //        doc.Activate();
        //        private void SearchReplace()

        //Microsoft.Office.Interop.Word.Find findObject = Microsoft.Office.Interop.Word.Application.Selection.Find;
        //findObject.ClearFormatting();
        //findObject.Text = "find me";
        //findObject.Replacement.ClearFormatting();
        //findObject.Replacement.Text = "Found";

    //object replaceAll = Microsoft.Office.Interop.Word.WdReplace.wdReplaceAll;
    //findObject.Execute(ref missing, ref missing, ref missing, ref missing, ref missing,
    //    ref missing, ref missing, ref missing, ref missing, ref missing,
    //    ref replaceAll, ref missing, ref missing, ref missing, ref missing);
    //            }


    //        //FindAndReplace( app,"Presentdate", "very useful");

    //        foreach (Microsoft.Office.Interop.Word.Range range in doc.StoryRanges)
    //        {
    //            // Microsoft.Office.Interop.Word.Range range = null;
    //            Microsoft.Office.Interop.Word.Find find = range.Find;
    //            object findText = "[Presentdate]";
    //            find.Replacement.ClearFormatting();
    //            object replacText = "[todaysdate]";
    //            object replace1 = Microsoft.Office.Interop.Word.WdReplace.wdReplaceAll;
    //            object findWrap1 = Microsoft.Office.Interop.Word.WdFindWrap.wdFindContinue;
    //            app.Selection.Find.Execute(ref findText,
    //                 ref replacText);
    //        }
    //        doc.SaveAs(@"E:\Projects\Future Tech Engg Pvt Ltd C#\Project\bin\Debug\Templates\appointment");

    //    }

    //        //static void Main()
    //        //{  
    //        //Microsoft.Office.Interop.Word.Application fileOpen = new Microsoft.Office.Interop.Word.Application();
          
    //        //Microsoft.Office.Interop.Word.Document document = fileOpen.Documents.Open(@"E:\Projects\Future Tech Engg Pvt Ltd C#\Project\bin\Debug\Templates\Future tech - appointment order ArunKumar - Copy.docx", ReadOnly: false);
          
    //        //fileOpen.Visible = true;
    //        //document.Activate();
           
    //        //FindAndReplace(fileOpen, "Presentdate", "very useful");
            
    //        //document.SaveAs(@"C:\Users\dpatel\Desktop\NewFile1");
            
            
    //        //}




    //    static void FindAndReplace(Microsoft.Office.Interop.Word.Application app, object findText, object replaceWithText)
    //                     {
    //                    object matchCase = false;
    //                    object matchWholeWord = true;
    //                    object matchWildCards = false;
    //                    object matchSoundsLike = false;
    //                    object matchAllWordForms = false;
    //                    object forward = true;
    //                    object format = false;
    //                    object matchKashida = false;
    //                    object matchDiacritics = false;
    //                    object matchAlefHamza = false;
    //                    object matchControl = false;
    //                    object read_only = false;
    //                    object visible = true;
    //                    object replace = 2;
    //                    object wrap = 1;
    //                    //execute find and replace
    //                    app.Selection.Find.Execute(ref findText, ref matchCase, ref matchWholeWord,
    //                        ref matchWildCards, ref matchSoundsLike, ref matchAllWordForms, ref forward, ref wrap, ref format, ref replaceWithText, ref replace,
    //                        ref matchKashida, ref matchDiacritics, ref matchAlefHamza, ref matchControl);
    //                       }
    


    















   
    }
}










