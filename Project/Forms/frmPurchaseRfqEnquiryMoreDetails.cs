using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using Excel = Microsoft.Office.Interop.Excel;
using MySql.Data.MySqlClient;
namespace eTrans.Forms
{
    public partial class frmPurchaseRfqEnquiryMoreDetails : Form
    {
        clsVPurchaseRfqEnquiryMoreDeatils objPurchaseRfqEnquiryMoreDeatils = new clsVPurchaseRfqEnquiryMoreDeatils();
      
        public frmPurchaseRfqEnquiryMoreDetails()
        {
            InitializeComponent();
        }

        private void frmPurchaseRfqEnquiryMoreDetails_Load(object sender, EventArgs e)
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

        private void LoadDefaults()
        {
            //Dim i As Integer
            int Count = 0;
            DataTable Table = null;


            clsVPurchaseRfqEnquiryMoreDeatils objVGridDetails = new clsVPurchaseRfqEnquiryMoreDeatils();
            clsPurcahseRfqEnquiryMoreDeatils objPurchaseRfqEnquiryMoreDeatils = new clsPurcahseRfqEnquiryMoreDeatils();

            txtProcessSpecification.Text = " ";
            txtProcessCost.Text = " ";

            txtAddOnCost.Text = "0";
            txtProcessCost.Text = "0";


            objPurchaseRfqEnquiryMoreDeatils.LoadComboDefaults(cmbSpecialShortName);



            if (Variabl.gGridAddOrUpdate == true)
            {
                btnAdd.Text = "&Add";
                Count = General.Retrieve_Id("Select count(*) from purchaserfqspecialproces where EnquiryId = " + Variabl.gPurchaseRfqEnquiryId + " and ItemId =" + Variabl.gPurchaseRfqEnquiryItemId) + 1;
                txtSlNo.Text = Count.ToString();
            }
            else
            {
                //For i = 0 To Table.Rows.Count - 1

                btnAdd.Text = "&Update";



                Table = General.Get_DBRec_Details("Select * from purchaserfqspecialproces Where EnquiryId = " + Variabl.gPurchaseRfqEnquiryId + " and ItemId = " + Variabl.gPurchaseRfqEnquiryItemId + " and SlNo =" + Variabl.gPGridSlNo);

                txtSlNo.Text = Table.Rows[0]["SlNo"].ToString();
                // cmbProcessSlNo.SelectedValue = Table.Rows[0]["SProcessId"];
                cmbSpecialShortName.SelectedValue = Table.Rows[0]["SProcessId"];
                txtProcessSpecification.Text = General.Retrieve_Name("Select ProcessSpecification from SpecialProcess Where SProcessId = " + Table.Rows[0]["SProcessId"].ToString());
                txtProcessCost.Text = General.Retrieve_Id("Select ProcessCost from SpecialProcess Where SProcessId = " + Table.Rows[0]["SProcessId"]).ToString();
                //'objVGridDetails.RFQRef = Convert.ToDouble(cmbRFQRef.Text)                      
                txtAddOnCost.Text = Convert.ToString(Table.Rows[0]["AddOnCost"]);
                txtAddOnCostComment.Text = Convert.ToString(Table.Rows[0]["AddOnCostRem"]);
              


               
            }

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (General.Chk_Rec_Exist("Select * from PurchaseRfqSpecialProces Where EnquiryId =  " + Variabl.gPurchaseRfqEnquiryId + " and ItemId = " + Variabl.gPurchaseRfqEnquiryItemId + " and SProcessId = " + cmbSpecialShortName.SelectedValue + "") == true && Variabl.gGridAddOrUpdate == true)
            {
                MessageBox.Show(Form.ActiveForm, " Special Process Name Already Exist For This Part Name", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            else
            {

                clsVPurchaseRfqEnquiryMoreDeatils objVGridDetails = new clsVPurchaseRfqEnquiryMoreDeatils();
                clsPurcahseRfqEnquiryMoreDeatils objPurchaseRfqEnquiryMoreDeatils = new clsPurcahseRfqEnquiryMoreDeatils();

                objVGridDetails.SlNo = Convert.ToInt32(txtSlNo.Text);
                // objVGridDetails.ProcessSlNo =  Convert.ToInt32(cmbProcessSlNo.Text);
                objVGridDetails.SpecialShortName = cmbSpecialShortName.SelectedValue.ToString();
                objVGridDetails.ProcessSpecification = txtProcessSpecification.Text.ToString();
                objVGridDetails.ProcessCost = Convert.ToDouble(txtProcessCost.Text.ToString());
                // objVGridDetails.sProcessId = Convert.ToInt32(cmbProcessSlNo.SelectedValue); //General.Retrieve_Id("Select SProcessId from SpecialProcess Where ProcessSlNo='" & cmbProcessSlNo.SelectedText & "'")

                objVGridDetails.AddOnCost = Convert.ToDouble(txtAddOnCost.Text);
                objVGridDetails.AddOnCostComment = txtAddOnCostComment.Text.Trim();


                if (btnAdd.Text == "&Add")
                {
                    if (IsValid() == true)
                    {
                        DialogResult res = MessageBox.Show("Do you want to save data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        if (res == DialogResult.Yes)
                        {
                            if (objPurchaseRfqEnquiryMoreDeatils.SavePurchaseRFQEquiryMoreDetails(objVGridDetails) == true)
                            {
                                General.Insert_Update_Delete("Update purchaserfqsub Set SpecialProcessCount = SpecialProcessCount + 1 Where RfqId =" + Variabl.gPurchaseRfqEnquiryId + " AND ItemId =" + Variabl.gPurchaseRfqEnquiryItemId);
                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            }
                            else
                            {
                                MessageBox.Show(Form.ActiveForm, "Information Not Saved. Please try again!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            }

                        }
                    }
                }
                else if (btnAdd.Text == "&Update")
                {
                    DialogResult res = MessageBox.Show("Do you want to update data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                    if (objPurchaseRfqEnquiryMoreDeatils.UpdatePurchaseRFQEquiryMoreDetails(objVGridDetails) == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    }
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Not Updated. Please try again!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }


                }
            }


            this.Close();

        }

        private bool IsValid()
        {
            if (string.IsNullOrEmpty(txtSlNo.Text))
            {
                MessageBox.Show(Form.ActiveForm, "No data to Save!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            return true;
        }

      

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        //private void cmbProcessSlNo_SelectedIndexChanged(object sender, EventArgs e)
        //{

        //    DataTable table;
        //    // if (!string.IsNullOrEmpty(cmbProcessSlNo.Text) && cmbProcessSlNo.SelectedIndex > -1 && cmbProcessSlNo.Text != "System.Data.DataRowView")
        //    if (cmbProcessSlNo.SelectedIndex >= 0)
        //    {
        //        table = General.Get_DBRec_Details("Select * from SpecialProcess Where SProcessId = " + cmbProcessSlNo.SelectedValue.ToString() + "");
        //        cmbSpecialShortName.SelectedValue = Convert.ToInt32(table.Rows[0]["SProcessId"]);
        //        txtProcessSpecification.Text = table.Rows[0]["ProcessSpecification"].ToString();
        //        txtProcessCost.Text = table.Rows[0]["ProcessCost"].ToString();
        //    }
        //}
        private void cmbSpecialShortName_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable table;
            if (cmbSpecialShortName.SelectedIndex >= 0)
            {
                table = General.Get_DBRec_Details("Select * from SpecialProcess where SProcessid = '" + cmbSpecialShortName.SelectedValue.ToString() + "'");
                // cmbProcessSlNo.SelectedValue = table.Rows[0]["SProcessId"];
                if (table.Rows.Count != 0)
                {
                    txtProcessSpecification.Text = table.Rows[0]["ProcessSpecification"].ToString();
                    txtProcessCost.Text = table.Rows[0]["ProcessCost"].ToString();
                }

            }

        }

    }
}
