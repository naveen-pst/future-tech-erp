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
    public partial class frmFixtureElementDetails : Form
    {

        //int InstrumentSlNo = 0;
        int SlNo=0;
        int RefItemId;


        public frmFixtureElementDetails()
        {
            InitializeComponent();
        }

        private void frmFixtureElementDetails_Load(object sender, EventArgs e)
        {

            ClearFields();
            LoadDefaults();

            lblItemId.Text = Variabl.gItemIdForFixtureElementDetails.ToString();
            if (General.Chk_Rec_Exist("Select * from Item Where ItemId = " + Variabl.gItemIdForFixtureElementDetails) == true)
            {
                btnAdd.Text = "&Update";
                DisplayValues();
            }
            else
            {
                btnAdd.Text = "&Save";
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
        private void LoadDefaults()
        {
            
            
            General.Load_Combo(cmbUOM, "Select MeasureCode,MeasureName from Measurement");
            cmbUOM.SelectedValue = General.Retrieve_Id("Select MeasureCode from Measurement Where MeasureName='Nos'");

            if (Variabl.FixtureElementDetalsFEOrJE == 1)
            {
                General.Load_Combo(cmbFixtureElementType, "select Id,Description from Fixture_Element_type Order By Description");
                General.Load_Combo(cmbStatus, "select Id,Description from Fixture_Element_Status Order By Description");
            }
            else if (Variabl.FixtureElementDetalsFEOrJE == 0)
            {
                General.Load_Combo(cmbFixtureElementType, "select Id,Description from Jig_Element_type Order By Description");
                General.Load_Combo(cmbStatus, "select Id,Description from Fixture_Element_Status Order By Description");
                this.Text = "Jig Element Details";
                label4.Text = "Jig Element No:";
                label8.Text = "Jig Element Descn:";
                label16.Text = "Create Jig No";
                label12.Text = "Ref Jig Code:";
            }

            General.Load_Combo(cmbCustomer, "select CustId,CustName from customer Order By CustName");

        }

        private void DisplayValues()
        {
            DataTable Table = new DataTable();
            DataTable ItemTable = new DataTable();
            Table = General.Get_DBRec_Details("Select * from Fixture_Element_Details Where ItemId = " + lblItemId.Text);
            ItemTable = General.Get_DBRec_Details("Select * from Item Where ItemId = " + lblItemId.Text);
            if (Table.Rows.Count > 0)
            {
                cmbCustomer.SelectedValue= Table.Rows[0]["CustId"].ToString();
                cmbCustomer_SelectionChangeCommitted(null, null);
                txtSlno.Text= Table.Rows[0]["SlNo"].ToString();
                cmbFixtureElementType.SelectedValue = Table.Rows[0]["FixtureElementTypeId"].ToString();
                txtFixtureElementCode.Text = ItemTable.Rows[0]["ItemCode"].ToString();
                //txtPartRevNo.Text = ItemTable.Rows[0]["PartRevisionNo"].ToString();
                txtFixtureElementName.Text = ItemTable.Rows[0]["ItemName"].ToString();
                //txtMakeModel.Text = Table.Rows[0]["MakeModel"].ToString();
                //txtRemarks.Text = Table.Rows[0]["Remarks"].ToString();
                cmbUOM.Text = ItemTable.Rows[0]["MeasureUnit"].ToString();
                cmbStatus.SelectedValue = Table.Rows[0]["FixtureElementStatusId"].ToString();
                //txtFixtureCrib.Text = Table.Rows[0]["FixtureCrib"].ToString();
                txtSubLocation.Text = Table.Rows[0]["SubLocation"].ToString();
                txtRackNo.Text = ItemTable.Rows[0]["RackNo"].ToString();
                //dtpFrom.Value = Convert.ToDateTime(Table.Rows[0]["ValidationFrom"].ToString());
                //dtpTo.Value = Convert.ToDateTime(Table.Rows[0]["ValidationTo"].ToString());

                RefItemId = Convert.ToInt32(Table.Rows[0]["RefFixtureOrJigItemId"].ToString());
                //foreach (var item in RefItemId.Split(','))
                //{
                //    for (int k = 0; k < chklstFTCodeDetails.Items.Count; k++)
                //    {
                //        if (item.ToString() == ((DataRowView)chklstFTCodeDetails.Items[k])[0].ToString())
                //        {
                //            chklstFTCodeDetails.SetItemChecked(k, true);
                //        }
                //    }
                //}
                cmbRefFixtureCode.SelectedValue = RefItemId;
            }
        }


        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (isvalid() == true)
                {
                    clsItem objItem = new clsItem();
                    clsVItem objVItem = new clsVItem();

                    objVItem.ItemId = Convert.ToInt32(lblItemId.Text);
                    objVItem.ItemCode = txtFixtureElementCode.Text.Trim();
                    objVItem.FTCode = Variabl.gFTCodeForFixtureElementDetails;
                    objVItem.DrawingNo = ""; //txtDrawingNo.Text.Trim();
                    objVItem.DrawingRevNo = ""; // txtDrawingRevNo.Text.Trim();
                    //objVItem.PartRevNo = txtPartRevNo.Text.Trim();
                    objVItem.RevisionNotes = ""; // txtRevisionNotes.Text.Trim();
                    objVItem.RevisionSheetNo = ""; // txtRevisionSheetNo.Text.Trim();
                    objVItem.HSNCode = "0"; // txtHSNCode.Text.Trim();
                    objVItem.SGST = 0; // Convert.ToDecimal(txtSGST.Text.Trim());
                    objVItem.CGST = 0; // Convert.ToDecimal(txtCGST.Text.Trim());
                    objVItem.IGST = 0; // Convert.ToDecimal(txtIGST.Text.Trim());
                    //if (cmbConsumableSelfLife.SelectedIndex > -1)
                    //    objVItem.ConsSelfLife = Convert.ToDouble(cmbConsumableSelfLife.Text);
                    //else
                        objVItem.ConsSelfLife = 0;

                    //if (cboCategory.Text == null)
                    if(Variabl.FixtureDetailsFixOrJig==1)
                        objVItem.Category = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName like '%Fixture Elements%'"); 
                    else if (Variabl.FixtureDetailsFixOrJig == 0)
                        objVItem.Category = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName like '%Jig Elements%'");
                    //else
                    //    objVItem.Category = Convert.ToInt32(cboCategory.SelectedValue.ToString());

                    objVItem.ItemName = txtFixtureElementName.Text.Trim().ToString();

                    if (cmbUOM.SelectedIndex == -1)
                        objVItem.Unit = "";
                    else
                        objVItem.Unit = cmbUOM.Text.ToString();

                    //if (cboAltUnit.SelectedIndex == -1)
                        objVItem.AltUnit = "";
                    //else
                    //    objVItem.AltUnit = cboAltUnit.Text.ToString();

                    //if (txtUnitRate.Text == "")
                        objVItem.UnitRate = 0;
                    //else
                    //    objVItem.UnitRate = Convert.ToDecimal(txtUnitRate.Text.Trim().ToString());


                    //if (txtOrderLevel.Text == "")
                        objVItem.OrderLevel = 0;
                    //else
                    //    objVItem.OrderLevel = Convert.ToDecimal(txtOrderLevel.Text.Trim().ToString());


                    //if (rdbCustomerPart.Checked == true)
                        objVItem.CustOrStandardPart = 0;
                    //else if (rdbStandardPart.Checked == true)
                    //    objVItem.CustOrStandardPart = 1;



                        objVItem.RackNo = txtRackNo.Text.Trim();

                    //if (chIsBOM.Checked == true)
                    //    objVItem.IsBOM = true;
                    //else
                        objVItem.IsBOM = false;

                    //if (chIsActive.Checked == true)
                        objVItem.IsActive = false;
                    //else
                    //    objVItem.IsActive = false;

                    //if (cboUnit.Text.Trim().ToUpper() == cboAltUnit.Text.Trim().ToUpper())
                    //{
                        objVItem.UnitConvert = 1;
                    //}
                    //else
                    //{
                    //    objVItem.UnitConvert = Convert.ToDouble(txtEquate.Text.Trim());
                    //}


                    objVItem.BasicCustomsDuty = 0; //Convert.ToDecimal(txtBasicCustomsDuty.Text);
                    objVItem.Cess = 0; // Convert.ToDecimal(txtCess.Text);
                    objVItem.LogisticFactor = 0; // Convert.ToDecimal(txtLogisticFactor.Text);

                    objVItem.Density = 0; // Convert.ToDouble(txtDensity.Text.Trim());
                    //objVItem.RawMaterialId = Convert.ToInt32(cmbRawMaterial.SelectedValue);

                    //if (chkOneOff.Checked == true)
                    //    objVItem.OneOff = true;
                    //else
                        objVItem.OneOff = false;
                    objVItem.ItemNameForAnnexure = "";


                    objVItem.CompanyId = Variabl.gCompanyId;
                    objVItem.CreatedBy = Variabl.gUserId;

                    //if (txtFTCode.Text.Length > 5)
                    //    objVItem.FTCode = Convert.ToInt32(txtFTCode.Text.Substring(5, txtFTCode.Text.Length - 5));  //To eliminate first five characters i.e "FT-I-"

                    

                    if (btnAdd.Text == "&Save")
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                        if (res == DialogResult.Yes)
                        {
                            objVItem.ItemId = Int32.Parse(lblItemId.Text.Trim());

                            if (objItem.SavePartMaster(objVItem) == true)
                            {
                                SaveToFixtureElementDetails();
                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                General.CloseForm(this);
                            }
                            else
                            {
                                MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            }
                        }
                    }
                    else if (btnAdd.Text == "&Update")
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                        if (res == DialogResult.Yes)
                        {
                            if (objItem.UpdatePartMaster(objVItem) == true)
                            {
                                UpdateToFixtureElementDetails();
                                MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                General.CloseForm(this);
                            }
                            else
                            {
                                MessageBox.Show(Form.ActiveForm, "Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            }
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }

        }

        public void SaveToFixtureElementDetails()
        {
            if (Variabl.FixtureElementDetalsFEOrJE == 1)
            {
                General.Insert_Update_Delete("Insert Into Fixture_Element_Details (ItemId,FixtureElementTypeId,FixtureElementStatusId,SubLocation,RefFixtureOrJigItemId,CustId,FEOrJE,SlNo) " +
                    " Values (" + lblItemId.Text + "," + cmbFixtureElementType.SelectedValue + "," + 
                    (Convert.ToInt32(cmbStatus.SelectedValue) > 0 ? cmbStatus.SelectedValue.ToString() : "0") +
                    ",'" + txtSubLocation.Text + "',"  + RefItemId + "," + cmbCustomer.SelectedValue + ",1," + txtSlno.Text + ")");
            }
            else if (Variabl.FixtureElementDetalsFEOrJE == 0)
            {
                General.Insert_Update_Delete("Insert Into Fixture_Element_Details (ItemId,FixtureElementTypeId,FixtureElementStatusId,SubLocation,RefFixtureOrJigItemId,CustId,FEOrJE,SlNo) " +
                    " Values (" + lblItemId.Text + "," + cmbFixtureElementType.SelectedValue + "," +
                    (Convert.ToInt32(cmbStatus.SelectedValue) > 0 ? cmbStatus.SelectedValue.ToString() : "0") + 
                    ",'" + txtSubLocation.Text + "'," + RefItemId + "," + cmbCustomer.SelectedValue + ",0," + txtSlno.Text +  ")");
            }
        }

        public void UpdateToFixtureElementDetails()
        {
            if (Variabl.FixtureElementDetalsFEOrJE == 1)
            {
                General.Insert_Update_Delete("Update Fixture_Element_Details Set ItemId=" + lblItemId.Text + ",FixtureElementTypeId=" + cmbFixtureElementType.SelectedValue +
                ",FixtureElementStatusId=" + (Convert.ToInt32(cmbStatus.SelectedValue) > 0 ? cmbStatus.SelectedValue.ToString() : "0") +
                ",SubLocation='" + txtSubLocation.Text + "',RefFixtureOrJigItemId=" + RefItemId + ",CustId=" + cmbCustomer.SelectedValue + ",FEOrJE=1,SlNo=" + txtSlno.Text +
                " Where ItemId=" + lblItemId.Text);
            }
            else if (Variabl.FixtureElementDetalsFEOrJE == 0)
            {
               General.Insert_Update_Delete("Update Fixture_Element_Details Set ItemId=" + lblItemId.Text + ",FixtureElementTypeId=" + cmbFixtureElementType.SelectedValue +
               ",FixtureElementStatusId=" + (Convert.ToInt32(cmbStatus.SelectedValue) > 0 ? cmbStatus.SelectedValue.ToString() : "0") +
               ",SubLocation='" + txtSubLocation.Text + "',RefFixtureOrJigItemId=" + RefItemId + ",CustId=" + cmbCustomer.SelectedValue + ",FEOrJE=0,SlNo=" + txtSlno.Text +
               " Where ItemId=" + lblItemId.Text);
            }
        }



        public bool isvalid()
        {
            if (string.IsNullOrEmpty(cmbFixtureElementType.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Fixture Element Type!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbFixtureElementType.Focus();
                return false;
            }
            else if (string.IsNullOrEmpty(txtFixtureElementCode.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please enter Fixture Element Code", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (string.IsNullOrEmpty(cmbUOM.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select UOM", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbUOM.Focus();
                return false;
            }
            //else if (InstrumentSlNo==0 & btnAdd.Text == "&Save")
            //{
            //    MessageBox.Show(Form.ActiveForm, "Instrument SlNo not generated. Please try again!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtInstrumentCode.Focus();
            //    return false;
            //}
           
            else if (General.Chk_Rec_Exist("Select * from  Fixture_Element_Details where RefFixtureOrJigItemId='" + RefItemId + "' and SlNo=" + txtSlno.Text ) == true && btnAdd.Text == "&Save")
            {
                MessageBox.Show(Form.ActiveForm, "Fixture Element Already Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }

            //else if (General.Chk_Rec_Exist("Select * from subconrfqsub Where RfqId =  " + Variabl.gPRfqId + " and ItemId = " + Variabl.gPGridRowItemId + "") == true && Variabl.gGridAddOrUpdate == true)
            //{
            //    MessageBox.Show(Form.ActiveForm, "  Part Name Already Exist For this RFQ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    return false;
            //}
            //else
            //{
                return true;
            //}


        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        

        

        private void DisplayToolTip(TextBox textbox)
        {
            ToolTip tt = new ToolTip();
            tt.Show("Enter 0 in case of Not Applicable", textbox, textbox.Width, 0, 2000);
        }

        private void cmbCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if(Convert.ToInt32(cmbCustomer.SelectedValue)>0)
            {
                //chklstFTCodeDetails.Enabled = true;
                if(Variabl.FixtureElementDetalsFEOrJE==1)  //for FE
                    General.Load_Combo(cmbRefFixtureCode, "select I.ItemId,I.ItemCode from item I,Fixture_Details F where I.ItemId=F.ItemId and F.CustId = " + cmbCustomer.SelectedValue + " and F.FixtureDetailsFixOrJig=1");
                else if (Variabl.FixtureElementDetalsFEOrJE == 0)  //for JE
                    General.Load_Combo(cmbRefFixtureCode, "select I.ItemId,I.ItemCode from item I,Fixture_Details F where I.ItemId=F.ItemId and F.CustId = " + cmbCustomer.SelectedValue + " and F.FixtureDetailsFixOrJig=0");

            }
        }

        private void label16_Click(object sender, EventArgs e)
        {
            if(Convert.ToInt32(cmbRefFixtureCode.SelectedValue)>0)
            {
                string ItemCode = "";
                string ItemName = "";
                List<int> ItemID = new List<int>();
                //foreach (object items in chklstFTCodeDetails.CheckedItems)
                //{
                //    DataRowView row = items as DataRowView;
                //    ItemID.Add(Convert.ToInt32(row["ItemId"]));

                //}
                //ItemID.Sort();

                //foreach (object items in ItemID)
                //{
                //    ItemCode = ItemCode.Trim() + General.Retrieve_Name("select ItemCode from item where itemid = " + items + "").Trim() + "_";
                //    RefItemId = RefItemId.Trim() + items.ToString() + ",";
                //}
                //ItemCode = ItemCode.Remove(ItemCode.Length - 1);
                //RefItemId = RefItemId.Remove(RefItemId.Length - 1).Trim();

                ItemCode = cmbRefFixtureCode.Text;
                RefItemId = Convert.ToInt32(cmbRefFixtureCode.SelectedValue);

                if (Variabl.FixtureElementDetalsFEOrJE==1)
                {
                    SlNo = General.Retrieve_Id("select max(SlNo) from Fixture_Element_Details where RefFixtureOrJigItemId = " + RefItemId + "  and FEOrJE = 1") + 1;
                    ItemCode = "FE" + SlNo + "_" + ItemCode;
                }
                else if (Variabl.FixtureElementDetalsFEOrJE == 0)
                {
                    SlNo = General.Retrieve_Id("select max(SlNo) from Fixture_Element_Details where RefFixtureOrJigItemId = " + RefItemId + "  and FEOrJE = 0") + 1;
                    ItemCode = "JE" + SlNo + "_" + ItemCode;
                }

                txtSlno.Text = SlNo.ToString();
                txtFixtureElementCode.Text = ItemCode;
                txtFixtureElementName.Text = cmbFixtureElementType.Text;
            }
        }
    }
}

