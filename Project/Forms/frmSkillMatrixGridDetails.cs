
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
    public partial class frmSkillmatrixGridDetails : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;
        public int SkillMatrixId { get; set; }

        public int SLNO { get; set; }

        public string SkillType { get; set; }

        public string Gap{ get; set; }

        public int ExistingSkill{ get; set; }

        public int RequiredSkill{ get; set; }

        public int SkillTypeId { get; set; }


        public frmSkillmatrixGridDetails()
        {
            InitializeComponent();
        }

      

       


        public void LoadDefaults()
        {
            General.Load_Combo(cmbSkillType, "Select SkillTypeID,SkillType from skilltype where Department = " + Variabl.gSkillTypeDepartmentId + " Order by SkillType");


            if (Variabl.gGridAddOrUpdate == true)
            {

                btnAdd.Text = "&Add";

                txSlNo.Text = (Variabl.gSKGridSlNo + 1).ToString();
                txtSkillmatixId.Text = Variabl.gSkillMatrixId.ToString();

            }

            else
            {
                 btnAdd.Text = "&Update";
                 txtSkillmatixId.Text = Variabl.gSkillMatrixId.ToString();
                 txSlNo.Text = Variabl.gSKGridSlNo.ToString();
                 cmbSkillType.Text = Variabl.gSkillType.ToString();
                 txtGap.Text = Variabl.gGap.ToString(); 
                 txtReqSkill.Text =Variabl.gRequired.ToString();
                 txtExistingSkill.Text = Variabl.gExisting.ToString();
                
            }





        }
        public void ClearFields()
        {
            try
            {
                
                General.ClearControls(this);
                txtSkillmatixId.Text = "";
                txtGap.Text = "";
                txtReqSkill.Text = "";
                txtSkillmatixId.Text = "";
                cmbSkillType.Text = "";
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
           
                funAdd();
          
        }

        
        private void funAdd()
        {
            try
            {
                if (PageValid() == true)
                {

                    SkillMatrixId = Convert.ToInt32(txtSkillmatixId.Text);
                    SLNO = Convert.ToInt32(txSlNo.Text);
                    SkillTypeId = Convert.ToInt32(cmbSkillType.SelectedValue);
                    SkillType = cmbSkillType.Text;
                    Gap = txtGap.Text;
                    RequiredSkill = Convert.ToInt32(txtReqSkill.Text);
                    ExistingSkill = Convert.ToInt32(txtExistingSkill.Text);


                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        

        public bool PageValid()
        {
            

            if (cmbSkillType.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, " SkillType should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbSkillType.Focus();
                return false;
            }
            else if (txtGap.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, " Gap should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtGap.Focus();
                return false;
            }

            else if (txtExistingSkill.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "ExistingSkill should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtExistingSkill.Focus();
                return false;
            }
            else if (txtReqSkill.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, " REquiredSkill should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtReqSkill.Focus();
                return false;
            }



            else if (General.Chk_Rec_Exist("Select * from skillmatrixsub Where SkillMatrixId =  " + Variabl.gSkillMatrixId + " and SkillTypeId = " + cmbSkillType.SelectedValue + "") == true && Variabl.gGridAddOrUpdate == true)
            {
                MessageBox.Show(Form.ActiveForm, "  Part Name Already Exist For this Indent", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
                else
                {
                    return true;
                }
            }

        private void btnQuit_Click(object sender, EventArgs e)
         {
             General.CloseForm(this);
             ClearFields();
        }

        private void frmSkillmatrixGridDetails_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();
        }
           

      
       
      
       

      




    }
}










