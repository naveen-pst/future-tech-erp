using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class FrmSalesEnquiryMachiningAccurateHoles : Form
    {
        DataTable MachiningHolesDetails= new DataTable();
        string TableName = "";

        public FrmSalesEnquiryMachiningAccurateHoles()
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
            eDelete = 5,
            eView = 6,
            eBrows = 7,
            eLoad = 8
        }

        public void SetFormState(int eFlag)
        {
            switch (eFlag)
            {
                case 0: //Clear
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    grpPTDetails.Enabled = true;

                    break;

                case 1: //Add                   
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    grpPTDetails.Enabled = true;
                    break;

                case 2: //Save
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    grpPTDetails.Enabled = false;
                    break;

                case 3: //Edit                   
                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Update";
                    grpPTDetails.Enabled = true;
                    break;

                case 4: //Update                  
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    grpPTDetails.Enabled = false;
                    break;

                case 5: //Delete
                    break;
                case 6: //View
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    grpPTDetails.Enabled = false;
                    break;

                case 7: //Brows                   
                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";
                    grpPTDetails.Enabled = false;
                    break;

                case 8: //load
                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";
                    grpPTDetails.Enabled = false;
                    break;
            }
        }

        public void ClearFields()
        {
            try
            {
                //clsPTDetails objPTDetails = new clsPTDetails();

                if (Variabl.gMachiningHoles == "Accurate Holes")
                    TableName = "EnquiryItemMachiningAccurateHoles";
                else if (Variabl.gMachiningHoles == "Thread Holes")
                    TableName = "EnquiryItemMachiningThreadHoles";


                MachiningHolesDetails = General.Get_DBRec_Details("Select * from " + TableName + " Where Id=0");

                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = MachiningHolesDetails;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void FrmAssignItems_Load(object sender, EventArgs e)
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad));
            ClearFields();
            LoadDefaults();
        }

        public void LoadDefaults()
        {
            try
            {
                
                

                //clsAssignItems objAssignItems = new clsAssignItems();
                //MachiningHolesDetails = objAssignItems.GetItemAssignDetails(Variabl.gCompanyId, TableName);
                //dGridDetails.AutoGenerateColumns = false;
                //dGridDetails.DataSource = MachiningHolesDetails;

                lblAddItems.Text = "Adding " + Variabl.gMachiningHoles;
                lblEnquiryNo.Text = "Enquiry No: " + General.Retrieve_Name("Select EnquiryNo from EnquirySales Where EnquiryId= " + Variabl.gSalesEnquiryId);
                lblItemCode.Text = "Part No: " + General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + Variabl.gSalesEnquiryItemId);
                //General.Load_Combo(cmbItemCode,"Select * from Item Where CategoryCode = (Select CategoryCode from Category Where CategoryName like '" + Variabl.gItemCategory + "')");

                MachiningHolesDetails = General.Get_DBRec_Details("Select Holes,Min,Size from " + TableName + " Where EnquiryId = " + Variabl.gSalesEnquiryId + 
                    " and EnquiryItemId = " + Variabl.gSalesEnquiryItemId + " and EnquiryAssyId = " + Variabl.gSalesEnquiryAssyId);
                dGridDetails.DataSource = MachiningHolesDetails;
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
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit));
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsAssignItems objAssignItems = new clsAssignItems();
                   
                    //getGvDetailsIntoTable();
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        //objAssignItems.SaveAssignItemDetails(MachiningHolesDetails, Variabl.gItemCategory);

                        string tQuery;
                        MySqlCommand cm = new MySqlCommand();
                        cm.CommandType = CommandType.Text;
                        cm.CommandText = "delete from " + TableName + " Where EnquiryId=" + Variabl.gSalesEnquiryId + " and EnquiryItemId =" + Variabl.gSalesEnquiryItemId + " and EnquiryAssyId = " + Variabl.gSalesEnquiryAssyId;
                        cm.Connection = ModConnection.GeneraloCon;
                        cm.ExecuteNonQuery();

                        foreach (DataGridViewRow dRow in dGridDetails.Rows)
                        {
                            tQuery = "INSERT INTO " + TableName + " (SlNo,EnquiryId,EnquiryItemId,EnquiryAssyId,Holes,Min,Size) VALUES " +
                                     "(" + dRow.Cells["SlNo"].Value + "," + Variabl.gSalesEnquiryId + "," + Variabl.gSalesEnquiryItemId + "," + Variabl.gSalesEnquiryAssyId +
                                      "," + dRow.Cells["Holes"].Value + "," + dRow.Cells["Min"].Value + ",'" + dRow.Cells["Size"].Value + "')";

                            General.Execute_Query(tQuery);
                        }

                        MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate));
                        this.Close();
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
            if (dGridDetails.RowCount <= 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please! Add the Items.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                btnAddRecord.Focus();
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

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(txtHoles.Text) > 0 & Convert.ToDouble(txtMin.Text) > 0)
            {


                DataRow dRow;
                dRow = MachiningHolesDetails.NewRow();
                
                dRow["Holes"] = txtHoles.Text;
                dRow["Min"] = txtMin.Text;
                dRow["Size"] = txtSize.Text;


                MachiningHolesDetails.Rows.Add(dRow);

                dGridDetails.DataSource = MachiningHolesDetails;

                dGridAddSlno();

                clearControls();
            }
        }

        private void clearControls()
        {
            
            txtHoles.Text = "0";
            txtMin.Text = "0";
            txtSize.Text = "";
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
                dGridDetails.Rows[i - 1].Cells[0].Value = i.ToString();
                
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
                foreach (DataRow tRow in MachiningHolesDetails.Rows)
                {
                    if (tRow["SlNo"].ToString() == dGridDetails.CurrentRow.Cells["SlNo"].Value.ToString())
                    {
                        MachiningHolesDetails.Rows.Remove(tRow);
                        dGridDetails.DataSource = MachiningHolesDetails;
                        break;
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        //private void dGridDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        //{
        //    if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["ProfessionalTaxAmount"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["GrossAmountLowerRange"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["GrossAmountUpperRange"])
        //    {
        //        ClassValidation.validFloat_Gridview_Validating(e);
        //    }
        //}

        

        


    }
}
