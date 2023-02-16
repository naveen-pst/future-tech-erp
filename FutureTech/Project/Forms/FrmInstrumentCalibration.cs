
using System;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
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
    public partial class frmInstrumentCalibration : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;

        public frmInstrumentCalibration()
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

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpPartType.Enabled = false;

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

                    grpPartType.Enabled = true;

                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpPartType.Enabled = false;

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

                    grpPartType.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpPartType.Enabled = false;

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

                    grpPartType.Enabled = false;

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

                    grpPartType.Enabled = false;

                    break;
            }
        }

       
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
       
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
            txtId.Text = General.Get_New_Id("instrument_Calibration_Details", "Id");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtId.Focus();
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsInstrumentCalibration objInstCalibration = new clsInstrumentCalibration();
                    clsVInstrumentCalibration objVInstCalibration = new clsVInstrumentCalibration();

                    objVInstCalibration.Id = Convert.ToInt32(txtId.Text.Trim());
                    objVInstCalibration.InstrumentId = Convert.ToInt32(cmbInstrument.SelectedValue);
                    objVInstCalibration.PrevCalibrationDate = dtpPrevCalibrationDate.Value;
                    objVInstCalibration.CalibrationDueDate = dtpCalibrationDueDate.Value;
                    objVInstCalibration.CalibrationAgency = txtCalibrationAgency.Text;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {

                        if (objInstCalibration.SaveCalibration(objVInstCalibration) == true)
                        {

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

        public bool PageValid()
        {
            //clsPartType objPartType = new clsPartType();
            if (Convert.ToInt32(cmbInstrument.SelectedValue)==0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Instrument", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbInstrument.Focus();
                return false;
            }
            else if (txtCalibrationAgency.Text=="")
            {
                MessageBox.Show(Form.ActiveForm, "Please enter Calibration Agency", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtCalibrationAgency.Focus();
                return false;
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
                clsInstrumentCalibration objInstCalibration = new clsInstrumentCalibration();
                clsVInstrumentCalibration objVInstCalibration = new clsVInstrumentCalibration();


                if ((objInstCalibration.CountClibrationDetails()) == true)
                {
                    Variabl.gViewForm = "FrmInstrumentCalibration";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtId.Text = Variabl.gViewValue;
                        objVInstCalibration = objInstCalibration.GetCalibrationDetails(Convert.ToInt32(txtId.Text));

                        cmbInstrument.SelectedValue = objVInstCalibration.InstrumentId;
                        cmbInstrument_SelectionChangeCommitted(null, null);
                        dtpPrevCalibrationDate.Value = objVInstCalibration.PrevCalibrationDate;
                        dtpCalibrationDueDate.Value = objVInstCalibration.CalibrationDueDate;
                        txtCalibrationAgency.Text = objVInstCalibration.CalibrationAgency;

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
                    clsInstrumentCalibration objInstCalibration = new clsInstrumentCalibration();
                    clsVInstrumentCalibration objVInstCalibration = new clsVInstrumentCalibration();

                    objVInstCalibration.Id = Convert.ToInt32(txtId.Text.Trim());
                    objVInstCalibration.InstrumentId = Convert.ToInt32(cmbInstrument.SelectedValue);
                    objVInstCalibration.PrevCalibrationDate = dtpPrevCalibrationDate.Value;
                    objVInstCalibration.CalibrationDueDate = dtpCalibrationDueDate.Value;
                    objVInstCalibration.CalibrationAgency = txtCalibrationAgency.Text;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (objInstCalibration.UpdateCalibration(objVInstCalibration) == true)
                        {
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
            try
            {


                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (res == DialogResult.Yes)
                {

                    clsInstrumentCalibration objInstCalibration = new clsInstrumentCalibration();
                    if (objInstCalibration.DeleteCalibration(Convert.ToInt32(txtId.Text)) == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        funClear();
                    }
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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

        private void FrmPartType_Load(object sender, EventArgs e)
        {

            User_Value = General.Retrieve_Id("select mnuPartType from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmPartType'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            
            
            ClearFields();
            LoadDefaults();
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
        }


        private void LoadDefaults()
        {
            General.Load_Combo(cmbInstrument, "Select I.ItemId,I.ItemCode from Item I,Category C Where I.CategoryCode=C.CategoryCode and C.CategoryName like '%INSTRUMENTS%'");
        }

        private void cmbInstrument_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbInstrument.SelectedValue) > 0)
            {
                DataTable ItemTable = General.Get_DBRec_Details("Select * from Item Where ItemId = " + cmbInstrument.SelectedValue);
                DataTable DetailTable = General.Get_DBRec_Details("Select * from Instrument_Details Where ItemId = " + cmbInstrument.SelectedValue);

                if (ItemTable.Rows.Count >= 1)
                {
                    lblDescn.Text = ItemTable.Rows[0]["ItemName"].ToString();
                    lblMake.Text = DetailTable.Rows[0]["MakeModel"].ToString();
                    lblCustomer.Text = General.Retrieve_Name("Select CustName from Customer Where CustId=" + DetailTable.Rows[0]["CustId"].ToString());
                    lblDept.Text = General.Retrieve_Name("Select DeptName from Department Where Id=" + DetailTable.Rows[0]["DepartmentId"].ToString());
                    lblProject.Text = General.Retrieve_Name("Select ProjectName from Projects Where Id=" + ItemTable.Rows[0]["ProjectId"].ToString());
                    lblRangeMin.Text = DetailTable.Rows[0]["RangeMin"].ToString();
                    lblRangeFrom.Text = DetailTable.Rows[0]["RangeFrom"].ToString();
                    lblRangeTo.Text = DetailTable.Rows[0]["RangeTo"].ToString();
                    lblLeastCount.Text = DetailTable.Rows[0]["LeastCount"].ToString();
                    lblTotalRange.Text = DetailTable.Rows[0]["TotalRange"].ToString();
                    lblUOM.Text = ItemTable.Rows[0]["MeasureUnit"].ToString();
                    lblMeasuringUnit.Text = ItemTable.Rows[0]["DrawingUnit"].ToString();
                }
            }
        }




    }
}










