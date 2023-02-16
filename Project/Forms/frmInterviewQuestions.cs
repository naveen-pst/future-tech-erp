using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
namespace eTrans.Forms
{
    public partial class frmInterviewQuestions : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;
        bool DeleteRow_flag = false;

        public frmInterviewQuestions()
        {
            InitializeComponent();
        }

        private DataTable InterviewQuestionsGridDetails = new DataTable();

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
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                txtInterviewQusId.Text = "";
                cmbDepartment.Text = "";

                clsInterviewQuestions objIntervieQuestions = new clsInterviewQuestions();
                clsVInterviewQuestions objVIntervieQuestions = new clsVInterviewQuestions();
                InterviewQuestionsGridDetails = objIntervieQuestions.ClearInterviewQuestionsGrid();
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = InterviewQuestionsGridDetails;


            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            clsInterviewQuestions objIntervieQuestions = new clsInterviewQuestions();
           
            objIntervieQuestions.LoadCombobox(cmbDepartment);
            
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
            txtInterviewQusId.Text = General.Get_New_Id("interviewquestions", "IntervieQuestionsId");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtInterviewQusId.Focus();

            
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsInterviewQuestions objIntervieQuestions = new clsInterviewQuestions();
                    clsVInterviewQuestions objVIntervieQuestions = new clsVInterviewQuestions();

                    objVIntervieQuestions.InterviewQuestionsId = Convert.ToInt32((txtInterviewQusId.Text).Trim());
                    objVIntervieQuestions.Department = Convert.ToInt32((cmbDepartment.SelectedValue));
                    objVIntervieQuestions.CreatedBy = Variabl.gUserId;
                    
                    //objVCommunicationMode.CompanyId = Variabl.gCompanyId;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        InterviewQuestionsGridDetails = General.Grid_to_Table(dGridDetails);

                        if (objIntervieQuestions.SaveIntervieQuestions(objVIntervieQuestions) == true)
                        {

                            objIntervieQuestions.SaveGridIntervieQuestions(InterviewQuestionsGridDetails, (Convert.ToInt32(txtInterviewQusId.Text).ToString()), true);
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
                    InterviewQuestionsGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    InterviewQuestionsGridDetails.Rows[i]["InterviewQuestionsId"] = dGridDetails.Rows[i].Cells["InterviewQuestionsId"].Value;
                    InterviewQuestionsGridDetails.Rows[i]["Questions"] = dGridDetails.Rows[i].Cells["Questions"].Value;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }




        public bool PageValid()
        {

            clsInterviewQuestions objIntervieQuestions = new clsInterviewQuestions();
            if (txtInterviewQusId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "InterviewQuestionsId should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtInterviewQusId.Focus();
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
                if (objIntervieQuestions.GetItemDetails(txtInterviewQusId) == false)
                {
                    MessageBox.Show(Form.ActiveForm, " Already Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    txtInterviewQusId.Focus();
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

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
        }

        private void ViewFunction()
        {
            try
            {
                clsInterviewQuestions objIntervieQuestions = new clsInterviewQuestions();
                clsVInterviewQuestions objVIntervieQuestions = new clsVInterviewQuestions();


                if ((objIntervieQuestions.CountProductDetails()) == true)
                {
                    Variabl.gViewForm = "frmInterviewQuestions";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                      txtInterviewQusId.Text = Variabl.gViewValue;
                      objVIntervieQuestions = objIntervieQuestions.GetIntervieQuestionsDetails((txtInterviewQusId.Text).Trim());
                      cmbDepartment.SelectedValue = objVIntervieQuestions.Department;

                      InterviewQuestionsGridDetails = objIntervieQuestions.GetGridInterviewQuestions(txtInterviewQusId.Text.Trim());

                      dGridDetails.AutoGenerateColumns = false;
                      dGridDetails.DataSource = InterviewQuestionsGridDetails;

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
                    clsInterviewQuestions objIntervieQuestions = new clsInterviewQuestions();
                    clsVInterviewQuestions objVIntervieQuestions = new clsVInterviewQuestions();




                    objVIntervieQuestions.InterviewQuestionsId = Convert.ToInt32((txtInterviewQusId.Text).Trim());
                    objVIntervieQuestions.Department = Convert.ToInt32(cmbDepartment.SelectedValue);
                    objVIntervieQuestions.ModifiedBy = Variabl.gUserId;
                    
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update  the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        InterviewQuestionsGridDetails = General.Grid_to_Table(dGridDetails);
                        if (objIntervieQuestions.UpdateInterviewQuestions(objVIntervieQuestions) == true)
                        {
                            if (DeleteRow_flag == true)
                            {
                                General.Insert_Update_Delete("Delete from interviewquestionssub where InterviewQuestionsId =" + txtInterviewQusId.Text + " ");
                                
                            }

                            General.Insert_Update_Delete("delete from interviewquestionssub where InterviewQuestionsId = " + Convert.ToInt32(txtInterviewQusId.Text) + "");

                            objIntervieQuestions.SaveGridIntervieQuestions(InterviewQuestionsGridDetails, (Convert.ToInt32(txtInterviewQusId.Text).ToString()), false);
                            MessageBox.Show(Form.ActiveForm, "  Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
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
                  DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        clsInterviewQuestions objIntervieQuestions = new clsInterviewQuestions();

                        if (objIntervieQuestions.DeleteIntervieQuestions(Convert.ToInt32(txtInterviewQusId.Text)) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, " IntervieQuestions Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            funClear();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "IntervieQuestions Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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

       

      

        private void frmInterviewQuestions_Load(object sender, System.EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuInterviewQuestions from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmInterviewQuestions'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();

        }

        private void cmbDepartment_SelectionChangeCommitted(object sender, System.EventArgs e)
        {
            //dGridAddSlno();
            //General.Get_DBRec_BindGrid(dGridDetails, "select IQS.InterviewQuestionsId as InterviewQuestionsId ,IQS.SlNo as SlNo ,IQS.Questions as Questions from interviewquestionssub IQS where IQS.InterviewQuestionsId = (select InterviewQuestionsId from interviewquestions IQ where   Department = '" + cmbDepartment.SelectedValue + "' ) ");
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

        private void dGridDetails_Click(object sender, System.EventArgs e)
        {
            if (dGridDetails.RowCount == 0)
            {
                DataRow dRow;
                dRow = InterviewQuestionsGridDetails.NewRow();
              //  dRow["InterviewQuestionsId"] = txtInterviewQusId.Text.Trim();
                dRow["Questions"] = "";
                InterviewQuestionsGridDetails.Rows.Add(dRow);
                dGridDetails.DataSource = InterviewQuestionsGridDetails;
                dGridAddSlno();
            }

        }

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                dGridDetails.CurrentRow.Cells["InterviewQuestionsId"].Value = txtInterviewQusId.Text.Trim();
            }
        }

        private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            dGridDetails.CurrentCell.Style.BackColor = Color.SkyBlue;
        }

        private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)

        {
            if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["Questions"].Index & 
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Questions"].Value != "")
            {
                DataRow dRow;
                dRow = InterviewQuestionsGridDetails.NewRow();
                //   dRow["InterviewQuestionsId"] = txtInterviewQusId.Text.Trim();
                dRow["Questions"] = "";
                InterviewQuestionsGridDetails.Rows.Add(dRow);
                dGridDetails.DataSource = InterviewQuestionsGridDetails;
                dGridAddSlno();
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
                foreach (DataRow tRow in InterviewQuestionsGridDetails.Rows)
                {
                    if (tRow["Questions"].ToString() == dGridDetails.CurrentRow.Cells["Questions"].Value.ToString() )
                    {
                        InterviewQuestionsGridDetails.Rows.Remove(tRow);
                        dGridDetails.DataSource = InterviewQuestionsGridDetails;
                        break;
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        


        //private void FrmBanks_Load(object sender, EventArgs e)
        //{
        //    clsBank objBagsRBoxes = new clsBank();
        //    ClearFields();
        //    User_Value = General.Retrieve_Id("select mnuLocation from [UserRights] where userid=" + Variabl.gUserId + "");

        //    Screen_Id = General.Retrieve_Id("Select SlNo from [ViewRights] Where frmname='FrmLocation'");
        //    int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
        //    General.Insert_Update_Delete("insert into [OnLineUsers]([DateT],[SysId],[UserId],[UserVal],[ScreenId])VALUES ('" + DateTime.Now.ToShortDateString() + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");

        //    SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
        //}





    }
}










