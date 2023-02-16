using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class FrmAssignItems : Form
    {
        DataTable AssignItemsGridDetails= new DataTable();

        public FrmAssignItems()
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
                AssignItemsGridDetails = General.Get_DBRec_Details("Select * from EnquiryItemSpecialTools");

                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = AssignItemsGridDetails;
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
                string TableName = "";
                if (Variabl.gItemCategory == "Special Tools")
                    TableName = "EnquiryItemSpecialTools";
                else if (Variabl.gItemCategory == "Gauges")
                    TableName = "EnquiryItemGauges";

                clsAssignItems objAssignItems = new clsAssignItems();
                AssignItemsGridDetails = objAssignItems.GetItemAssignDetails(Variabl.gCompanyId, TableName);
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = AssignItemsGridDetails;

                lblAddItems.Text = "Adding " + Variabl.gItemCategory;
                lblEnquiryNo.Text = "Enquiry No: " + General.Retrieve_Name("Select EnquiryNo from EnquirySales Where EnquiryId= " + Variabl.gSalesEnquiryId);
                lblItemCode.Text = "Part No: " + General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + Variabl.gSalesEnquiryItemId);
                General.Load_Combo(cmbItemCode,"Select * from EnquiryItem Where CategoryCode = (Select CategoryCode from Category Where CategoryName like '" + Variabl.gItemCategory + "')");

                AssignItemsGridDetails = General.Get_DBRec_Details("Select EIST.ItemId,EIST.SlNo,EIST.Qty,EIST.Rate,Item.ItemCode,Item.ItemName from " + TableName + " EIST,EnquiryItem Item" +
                    " Where Item.ItemId=EIST.ItemId and  EIST.EnquiryId = " + Variabl.gSalesEnquiryId + " and EIST.EnquiryItemId = " + Variabl.gSalesEnquiryItemId + 
                    " and EIST.EnquiryAssyId = " + Variabl.gSalesEnquiryAssyId);
                dGridDetails.DataSource = AssignItemsGridDetails;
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
                        objAssignItems.SaveAssignItemDetails(AssignItemsGridDetails, Variabl.gItemCategory);
                        MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate));
                        //this.Close();
                        FrmAssignItems_Load(null, null);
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
                    //AssignItemsGridDetails.Rows[i]["CompanyId"] = Variabl.gCompanyId;
                    AssignItemsGridDetails.Rows[i]["PTDetailsId"] = dGridDetails.Rows[i].Cells["PTDetailsId"].Value;

                    AssignItemsGridDetails.Rows[i]["ProfessionalTaxAmount"] = dGridDetails.Rows[i].Cells["ProfessionalTaxAmount"].Value;
                    AssignItemsGridDetails.Rows[i]["GrossAmountLowerRange"] = dGridDetails.Rows[i].Cells["GrossAmountLowerRange"].Value;
                    AssignItemsGridDetails.Rows[i]["GrossAmountUpperRange"] = dGridDetails.Rows[i].Cells["GrossAmountUpperRange"].Value;
                   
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
                MessageBox.Show(Form.ActiveForm, "Please Add the Items.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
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
            General.Insert_Update_Delete("Delete from temp_specialtools");
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(txtQty.Text) > 0 )
            {
                //if(rdbNew.Checked==false & rdbExisting.Checked==false)
                //{
                //    MessageBox.Show(Form.ActiveForm, "Please select whether you are adding an existing item or new!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                //    rdbNew.Focus();
                //    return;
                //}

                //if(rdbNew.Checked==true)
                //{
                //    DialogResult res;
                //    res=MessageBox.Show(Form.ActiveForm, "This will create new item. Do you want to continue?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                //    if (res == DialogResult.Yes)
                //    {
                        
                //    }
                //    else
                //        return;
                //}

                DataRow dRow;
                dRow = AssignItemsGridDetails.NewRow();

                DataColumnCollection columns = AssignItemsGridDetails.Columns;
                if (!columns.Contains("ItemCode"))
                {
                    AssignItemsGridDetails.Columns.Add("ItemCode");
                    AssignItemsGridDetails.Columns.Add("ItemName");
                }

                dRow["ItemId"] = cmbItemCode.SelectedValue;
                dRow["ItemCode"] = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + cmbItemCode.SelectedValue);
                dRow["ItemName"] = General.Retrieve_Name("Select ItemName from EnquiryItem Where ItemId = " + cmbItemCode.SelectedValue);
                dRow["Qty"] = txtQty.Text;
                dRow["Rate"] = txtRate.Text;



                AssignItemsGridDetails.Rows.Add(dRow);

                dGridDetails.DataSource = AssignItemsGridDetails;

                dGridAddSlno();

                clearControls();
                btnEdit_Click(sender, e);
                FrmAssignItems_Load(sender, e);
            }
        }

        private void clearControls()
        {
            cmbItemCode.SelectedValue = 0;
            txtQty.Text = "0";
            txtRate.Text = "0";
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
                //dGridDetails.Rows[i - 1].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + dGridDetails.Rows[i - 1].Cells["ItemId"].Value);
                //dGridDetails.Rows[i - 1].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from EnquiryItem Where ItemId = " + dGridDetails.Rows[i - 1].Cells["ItemId"].Value);
                //dGridDetails.Rows[i - 1].Cells["VendorIds"].ReadOnly = true;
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
                foreach (DataRow tRow in AssignItemsGridDetails.Rows)
                {
                    if (tRow["SlNo"].ToString() == dGridDetails.CurrentRow.Cells["SlNo"].Value.ToString())
                    {
                        AssignItemsGridDetails.Rows.Remove(tRow);
                        dGridDetails.DataSource = AssignItemsGridDetails;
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

        private void cmbItemCode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtItemName.Text = (General.Retrieve_Name("Select ItemName from EnquiryItem Where ItemId = " + cmbItemCode.SelectedValue));
            txtQty.Focus();
        }

        private void rdbVerbal_CheckedChanged(object sender, EventArgs e)
        {
            EnableDisableRate();
        }

        private void EnableDisableRate()
        {
            if (rdbVerbal.Checked == true)
                txtRate.ReadOnly = false;
            else
                txtRate.ReadOnly = true;
        }

        private void rdbOldQuote_CheckedChanged(object sender, EventArgs e)
        {
            EnableDisableRate();
            General.Load_Combo(cmbQuotation, "Select QuoteId,QuoteNo from purchasequote ");

        }

        private void rdbNewQuote_CheckedChanged(object sender, EventArgs e)
        {
            EnableDisableRate();
            General.Load_Combo1(cmbQuotation, "Select * from purchasequote where RfqId in (Select RfqId From PurchaseRFQ  where RefEnquiryId=" + Variabl.gSalesEnquiryId + ") ");
        }

        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dGridDetails.Columns["VendorIds"].Index)
            {
                
                //Variabl.gItemCategory = "Special Tools";
                Variabl.gItemRMId = Convert.ToInt16(dGridDetails.CurrentRow.Cells["ItemId"].Value.ToString());
                FrmAssignVendors chFrmAssignVendors = new FrmAssignVendors();
                chFrmAssignVendors.StartPosition = FormStartPosition.CenterParent;
                chFrmAssignVendors.ShowDialog(this);
            }
        }

        private void lblNewItem_Click(object sender, EventArgs e)
        {
            if (Variabl.gItemCategory == "Gauges")
            {
                Variabl.gItemOpenedFrom = "EnquiryItemGauges"; //Data shoulb be saved to EnquiryItemGauges Jagannath 05/03/2019
                FrmEnquiryItem chFrmItem = new FrmEnquiryItem();
                chFrmItem.StartPosition = FormStartPosition.CenterParent;
                chFrmItem.ShowDialog(this);
                LoadDefaults();
                cmbItemCode.SelectedValue = chFrmItem.NewItemId;
                //cmbItemCode_SelectionChangeCommitted(sender, e);
                Variabl.gItemOpenedFrom = "";
            }
            else if (Variabl.gItemCategory == "Special Tools")
            {
                //Transfering Values to Tools Creation Application
                if (General.Chk_Rec_Exist("Select * from Temp_SpecialTools") == true)
                    General.Insert_Update_Delete("Delete from Temp_SpecialTools");
                General.Insert_Update_Delete("Insert into Temp_SpecialTools (EnquiryId,EnquiryItemId,UserId,EnquiryOrItemMaster) Values " +
                    "(" + Variabl.gSalesEnquiryId + "," + Variabl.gSalesEnquiryItemId + "," + Variabl.gUserId + "," + 0 + ")");
                
                System.Diagnostics.Process.Start(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Special Tools\\Cutting Tools Manager.exe");
            }
        }

        private void lblNewItem_MouseHover(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void lblNewItem_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void lblLoadNewItem_Click(object sender, EventArgs e)
        {
            LoadDefaults();
            cmbItemCode.SelectedValue = General.Retrieve_Id("Select NewEnqiryItemId from temp_specialtools");
            cmbItemCode_SelectionChangeCommitted(sender, e);
            General.Insert_Update_Delete("Delete from temp_specialtools");
        }

        private void lblLoadNewItem_MouseHover(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void lblLoadNewItem_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void lblEditItem_MouseHover(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void lblEditItem_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void lblEditItem_Click(object sender, EventArgs e)
        {
            //Transfering Values to Tools Creation Application
            if (General.Chk_Rec_Exist("Select * from Temp_SpecialTools") == true)
                General.Insert_Update_Delete("Delete from Temp_SpecialTools");
            General.Insert_Update_Delete("Insert into Temp_SpecialTools (EnquiryId,EnquiryItemId,UserId,EditItemId) Values " +
                "(" + Variabl.gSalesEnquiryId + "," + Variabl.gSalesEnquiryItemId + "," + Variabl.gUserId  + "," + cmbItemCode.SelectedValue + ")");

            System.Diagnostics.Process.Start(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Special Tools\\Cutting Tools Manager.exe");
        }

        private void dGridDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (btnEdit.Text=="&Update")
            {
                //cmbItemCode.SelectedValue = 
            }
        }

        


    }
}
