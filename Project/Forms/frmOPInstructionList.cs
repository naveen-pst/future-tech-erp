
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
    public partial class frmOPInstructionList : Form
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

        public string InstrictionsItems { get; set; }

        public DataTable OPTable { get; set; }

        public string OPInstructionIds { get; set; }

        public frmOPInstructionList()
        {
            InitializeComponent();
        }

        

       


        public void LoadDefaults()
        {
            

            
            //if (Variabl.gGridAddOrUpdate == true)
            //{

                //btnAdd.Text = "&Add";
                if(Variabl.gOPInstructionPurpose == "OP-Instructions")
                    General.Load_List(lstInstructions,"select OPInstructionId,InstructEnglish from opinstructions");
                else if (Variabl.gOPInstructionPurpose == "SpecialProcess")
                    General.Load_List(lstInstructions, "select SP.SProcessid As OPInstructionId,SP.ProcessName As InstructEnglish from SpecialProcess SP, SpecialProcessDetails SD Where SP.SProcessid = SD.SProcessid and ItemId=" + Variabl.gRCItemIdId);
            //DataTable Tbl = General.Get_DBRec_Details("select OPInstructionId,InstructEnglish from opinstructions ");


            //for (int i = 0; i < Tbl.Rows.Count; i++)
            //{
            //    lstInstructions.Items.Add(Tbl.Rows[i]["InstructEnglish"]  Tbl.Rows[i]["OPInstructionId"]); 

            //}




            //}

            //else if ((Variabl.gGridAddOrUpdate == false))
            //{
            //    btnAdd.Text = "&Add";
            //    General.Load_List(lstInstructions, "select OPInstructionId,InstructKannada from opinstructions");


            //    //for (int i = 0; i < Tbl.Rows.Count; i++)
            //    //{
            //    //    lstInstructions.Items.Add(Tbl.Rows[i]["InstructKannada"]);

            //    //}

            //}





        }

        //public void gettable()
        //{

        //}


        //public void ClearFields()
        //{
        //    try
        //    {


        //        General.ClearControls(this);
        //        txtOPinstId.Text = "";
        //        txtGap.Text = "";
        //        txtReqSkill.Text = "";
        //        txtOPinstId.Text = "";
        //        cmbSkillType.Text = "";
        //    }
        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }
        //}

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Add")
            {
                funAdd( );
            }
           
        }




        private void funAdd()
        {
            try
            {
                //frmRouteCardTemplate chFrmRouteCardTemplate = new frmRouteCardTemplate();
                
                {
                    OPInstructionIds = "";
                    Gap = "";
                    if (Variabl.gInsturctionInEnglish == true)
                        { 
                             foreach (Object InstrictionsItems in lstInstructions.CheckedItems)
                        {
                            Gap = Gap + Environment.NewLine + ((DataRowView)InstrictionsItems).Row["InstructEnglish"].ToString();
                            if (OPInstructionIds == "" | OPInstructionIds == null)
                                OPInstructionIds = ((DataRowView)InstrictionsItems).Row["OPInstructionId"].ToString(); //General.Retrieve_Id("select OPInstructionId from OpInstructions Where InstructEnglish=" + InstrictionsItems).ToString();
                            else
                               OPInstructionIds = OPInstructionIds + "," +  ((DataRowView)InstrictionsItems).Row["OPInstructionId"].ToString(); //General.Retrieve_Id("select OPInstructionId from OpInstructions Where InstructEnglish=" + InstrictionsItems);
                        }
                       
                        }
                        else 
                        {
                            foreach (Object InstrictionsItems in lstInstructions.CheckedItems)
                            {
                                Gap = Gap + Environment.NewLine + ((DataRowView)InstrictionsItems).Row["InstructKannada"].ToString();


                                if (OPInstructionIds == "" | OPInstructionIds==null)
                                   OPInstructionIds = ((DataRowView)InstrictionsItems).Row["OPInstructionId"].ToString(); //General.Retrieve_Id("select OPInstructionId from OpInstructions Where InstructEnglish=" + InstrictionsItems).ToString();
                                else
                                    OPInstructionIds = OPInstructionIds + "," + ((DataRowView)InstrictionsItems).Row["OPInstructionId"].ToString() ; //General.Retrieve_Id("select OPInstructionId from OpInstructions Where InstructEnglish=" + InstrictionsItems);

   
                            }

                        }


                       

            }

                }
            
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        
    
        

        //public bool PageValid()
        //{
            

        //    //if (cmbSkillType.Text == "")
        //    //{
        //    //    MessageBox.Show(Form.ActiveForm, " SkillType should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //    //    cmbSkillType.Focus();
        //    //    return false;
        //    //}
        //    //else if (txtGap.Text == "")
        //    //{
        //    //    MessageBox.Show(Form.ActiveForm, " Gap should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //    //    txtGap.Focus();
        //    //    return false;
        //    //}

        //    //else if (txtExistingSkill.Text == "")
        //    //{
        //    //    MessageBox.Show(Form.ActiveForm, "ExistingSkill should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //    //    txtExistingSkill.Focus();
        //    //    return false;
        //    //}
        //    //else if (txtReqSkill.Text == "")
        //    //{
        //    //    MessageBox.Show(Form.ActiveForm, " REquiredSkill should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //    //    txtReqSkill.Focus();
        //    //    return false;
        //    //}



        //    // if (General.Chk_Rec_Exist("Select * from skillmatrixsub Where SkillMatrixId =  " + Variabl.gSkillMatrixId + " and SkillType = " + cmbSkillType.SelectedValue + "") == true && Variabl.gGridAddOrUpdate == true)
        //    //{
        //    //    MessageBox.Show(Form.ActiveForm, "  Part Name Already Exist For this Indent", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //    //    return false;
        //    //}
        //    //    else
            
        //        {
        //            return true;
        //        }
        //    }

        private void btnQuit_Click(object sender, EventArgs e)
        {
             General.CloseForm(this);
            
        }

        private void frmSkillmatrixGridDetails_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();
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
           

      
       
      
       

      




    }
}










