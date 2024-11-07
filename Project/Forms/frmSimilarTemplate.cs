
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
    public partial class frmSimilarTemplate: Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;
        public int RCTNO { get; set; }

        public int ItemID { get; set; }

        


        public frmSimilarTemplate()
        {
            InitializeComponent();
        }

      

       


        public void LoadDefaults()
        {
            General.Load_Combo(cmbPartNo, "Select Distinct(I.ItemId),I.ItemCode from Item I,rc_summary RCTS Where I.ItemId <> RCTS.ItemId and CompRefNo<>''   order by CompRefNo ");
            General.Load_Combo(cmbFTCode, "Select Distinct(I.ItemId),I.CompRefNo from Item I,rc_summary RCTS Where I.ItemId <> RCTS.ItemId and CompRefNo<>''  order by ItemCode ");

            //General.Load_Combo(cmbRtCardTemp, "Select I.ItemId,RCTS.ID from Item I,rc_summary RCTS Where I.ItemId = RCTS.ItemId  order by ItemCode ");

            btnAdd.Text = "&Add";

        }
        public void ClearFields()
        {
            try
            {


                General.ClearControls(this);
                cmbRtCardTemp.Text = "";
                cmbPartNo.Text = "";
                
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

                    //RCTNO = Convert.ToInt32(cmbRtCardTemp.Text);
                   
                    ItemID = Convert.ToInt32(cmbPartNo.SelectedValue);
                   

                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        

        public bool PageValid()
        {
            

            if (cmbPartNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, " PartNo should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbPartNo.Focus();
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
            
        }

        private void frmSkillmatrixGridDetails_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();
        }

        private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //cmbRtCardTemp.SelectedValue = General.Retrieve_Id("select ID from rc_summary where ItemId = "+ Convert.ToInt32(cmbRtCardTemp.SelectedValue ) +" ").ToString();
            //cmbRtCardTemp.SelectedValue = General.Retrieve_Id("select ItemId from rc_summary where ItemId = " + Convert.ToInt32(cmbPartNo.SelectedValue) + " "); 
            if(Convert.ToInt32(cmbPartNo.SelectedValue)>0)
                cmbFTCode.SelectedValue = cmbPartNo.SelectedValue;
        }

        private void cmbRtCardTemp_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //cmbPartNo.SelectedValue = General.Retrieve_Id("select ItemId from rc_summary where ItemId = " + Convert.ToInt32(cmbRtCardTemp.SelectedValue) + " "); 
        }

        private void cmbFTCode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbFTCode.SelectedValue) > 0)
                cmbPartNo.SelectedValue = cmbFTCode.SelectedValue;
        }
    }
}










