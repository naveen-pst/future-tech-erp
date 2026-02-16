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
    public partial class frmFixtureDetails : Form
    {

        //int InstrumentSlNo = 0;
        int gcommanFixture;
        string Operations = "";
        string OPNos = "";
        int SlNo;
        
        string RefItemId = "";
        int CategoryID;


        public frmFixtureDetails()
        {
            InitializeComponent();
        }

        private void frmFixtureDetails_Load(object sender, EventArgs e)
        {

            ClearFields();
            LoadDefaults();

            lblItemId.Text = Variabl.gItemIdForFixtureDetails.ToString();
            if (General.Chk_Rec_Exist("Select * from Item Where ItemId = " + Variabl.gItemIdForFixtureDetails) == true)
            {
                btnAdd.Text = "&Update";
                DisplayValues();
            }
            else
            {
                btnAdd.Text = "&Save";
            }

            //Fixture or jig Camparision 
            if(Variabl.FixtureDetailsFixOrJig == 0)
            {
                lblFixType.Text = "JIG Type";
                chklstOperations.Visible = false;
                label16.Text = "JIG Create No";
                label4.Text = "JIG No";
                label19.Text = "JIG Desc";
                label21.Visible = false;
                chklstOPNos.Enabled = true;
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
            if(Variabl.FixtureDetailsFixOrJig == 1)
            {
                General.Load_Combo(cmbFixtureType, "select Id,Description from Fixture_type Order By Description");
            }
            else
            {
                General.Load_Combo(cmbFixtureType, "select Id,Description from jig_Type Order By Description");
            }
            General.Load_Combo(cmbUOM, "Select MeasureCode,MeasureName from Measurement");
            cmbUOM.SelectedValue = General.Retrieve_Id("Select MeasureCode from Measurement Where MeasureName='Nos'");
            General.Load_Combo(cmbPartCode, "Select ItemId,CompRefNo from Item Where CategoryCode=2 and CompRefNo is not null and CompRefNo<>'' Order by CompRefNo");
            General.Load_Combo(cmbCustomer, "select CustId,CustName from customer Order By CustName");


        }

        private void DisplayValues()
        {
            DataTable Table = new DataTable();
            DataTable ItemTable = new DataTable();
            Table = General.Get_DBRec_Details("Select * from Fixture_Details Where ItemId = " + lblItemId.Text);
            ItemTable = General.Get_DBRec_Details("Select * from Item Where ItemId = " + lblItemId.Text);
            if (Table.Rows.Count > 0)
            {
                cmbFixtureType.SelectedValue = Table.Rows[0]["FixtureTypeId"].ToString();
                txtFixtureCode.Text = ItemTable.Rows[0]["ItemCode"].ToString();
                txtPartRevNo.Text = ItemTable.Rows[0]["PartRevisionNo"].ToString();
                txtFixtureName.Text = ItemTable.Rows[0]["ItemName"].ToString();
                txtMakeModel.Text = Table.Rows[0]["MakeModel"].ToString();
                txtRemarks.Text = Table.Rows[0]["Remarks"].ToString();
                cmbUOM.Text = ItemTable.Rows[0]["MeasureUnit"].ToString();

                cmbPartCode.SelectedValue = Table.Rows[0]["RefPartItemidId"].ToString();
                txtFixtureCrib.Text = Table.Rows[0]["FixtureCrib"].ToString();
                txtSubLocation.Text = Table.Rows[0]["SubLocation"].ToString();
                txtRackNo.Text = Table.Rows[0]["RackNo"].ToString();
                dtpFrom.Value = Convert.ToDateTime(Table.Rows[0]["ValidationFrom"].ToString());
                dtpTo.Value = Convert.ToDateTime(Table.Rows[0]["ValidationTo"].ToString());
                cmbCustomer.SelectedValue = Table.Rows[0]["CustId"].ToString();
                //cmbCustomer_SelectionChangeCommitted(null, null);
                txtSlno.Text = Table.Rows[0]["SlNo"].ToString();

                RefItemId = Table.Rows[0]["RefCompId"].ToString();
                //Operations,opNos;

                OPNos = Table.Rows[0]["OPNos"].ToString();
                Operations = Table.Rows[0]["Operations"].ToString();

                chklstFTCodeDetails.Enabled = true;
                foreach (var item in RefItemId.Split(','))
                {
                    General.Load_CheckList(chklstFTCodeDetails, "select ItemId, CompRefNo from item where CategoryCode = 2 and CustId = " + Table.Rows[0]["CustId"].ToString() + " and CompRefNo <> '' and CompRefNo is not null  ");
                    
                }


                foreach (var item in RefItemId.Split(','))
                {
                    for (int k = 0; k < chklstFTCodeDetails.Items.Count; k++)
                    {
                        if (item.ToString() == ((DataRowView)chklstFTCodeDetails.Items[k])[0].ToString())
                        {
                            chklstFTCodeDetails.SetItemChecked(k, true);
                        }
                    }
                }


                chklstOPNos.Enabled = true;
                string[] ArrOPNos = OPNos.Split(',');

                foreach(string i in ArrOPNos)
                {
                    for (int k = 0; k < chklstOPNos.Items.Count; k++)
                    {
                        if(i=="OP" + chklstOPNos.Items[k].ToString())
                        {
                            chklstOPNos.SetItemChecked(k, true);
                        }

                    }
                }

                string[] ArrOperations = Operations.Split('+');
                chklstOperations.Enabled = true;
                foreach (string i in ArrOperations)
                {
                    for (int k = 0; k < chklstOperations.Items.Count; k++)
                    {
                        if (i == chklstOperations.Items[k].ToString())
                        {
                            chklstOperations.SetItemChecked(k, true);
                        }

                    }
                }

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
                    objVItem.ItemCode = txtFixtureCode.Text.Trim();
                    objVItem.FTCode = Variabl.gFTCodeForFixtureDetails;
                    objVItem.DrawingNo = ""; //txtDrawingNo.Text.Trim();
                    objVItem.DrawingRevNo = ""; // txtDrawingRevNo.Text.Trim();
                    objVItem.PartRevNo = txtPartRevNo.Text.Trim();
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
                    if(Variabl.FixtureDetailsFixOrJig == 1)
                    {
                        objVItem.Category = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'Fixtures'");
                    }
                    else
                    {
                        objVItem.Category = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'JIGS'");
                    }
                        
                    //else
                    //    objVItem.Category = Convert.ToInt32(cboCategory.SelectedValue.ToString());

                    objVItem.ItemName = txtFixtureName.Text.Trim().ToString();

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


                    objVItem.ItemNameForAnnexure = "";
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
                    objVItem.PLRevNo = "";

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
                                SaveToInstrumentDetails();
                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                General.CloseForm(this);
                            }
                            else
                            {
                                MessageBox.Show(Form.ActiveForm, "Information not Saved...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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
                                if(General.Chk_Rec_Exist("Select * from Fixture_Details Where ItemId = " + lblItemId.Text)== false)
                                {
                                    SaveToInstrumentDetails();
                                }
                                else
                                {
                                    UpdateToInstrumentDetails();
                                }
                               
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

        public void SaveToInstrumentDetails()
        {
            General.Insert_Update_Delete("Insert Into Fixture_Details (ItemId,FixtureTypeId,MakeModel,RefPartItemidId,Remarks,FixtureCrib,RackNo,SubLocation,ValidationFrom,ValidationTo," + 
                "MakeModelRevNo,Operations,OPNos,SlNo,RefCompId,CustId,FixtureDetailsFixOrJig,CommonFixtureOrJig) " + 
                " Values (" + lblItemId.Text + "," + cmbFixtureType.SelectedValue + ",'" + txtModelNo.Text + "'," + 
                (Convert.ToInt32(cmbPartCode.SelectedValue == null ? "0": cmbPartCode.SelectedValue)) + ",'" + txtRemarks.Text + "','" + 
                txtFixtureCrib.Text + "','" + txtRackNo.Text + "','" + txtSubLocation.Text + "','" + dtpFrom.Value.ToString("yyyy/MM/dd hh:mm:ss") + 
                "','" + dtpTo.Value.ToString("yyyy/MM/dd hh:mm:ss") + "','" + txtMakeModel.Text + "','" + Operations + "','" + OPNos + "'," + txtSlno.Text + ", '" + RefItemId + "', " 
                + cmbCustomer.SelectedValue + ", " + Variabl.FixtureDetailsFixOrJig + "," + (chkCommanFixture.Checked==true?"1":"0") + ")");
        }

        public void UpdateToInstrumentDetails()
        {
            General.Insert_Update_Delete("Update Fixture_Details Set ItemId=" + lblItemId.Text + ",MakeModel='" + txtMakeModel.Text + "',FixtureTypeId=" + 
                cmbFixtureType.SelectedValue + ",RefPartItemidId =" + Convert.ToInt32(cmbPartCode.SelectedValue == null ? "0" : cmbPartCode.SelectedValue) + 
                ",Remarks='" + txtRemarks.Text + "',FixtureCrib='" + 
                txtFixtureCrib.Text + "',RackNo='" + txtRackNo.Text + "',SubLocation='" + txtSubLocation.Text + "',ValidationFrom='" + 
                dtpFrom.Value.ToString("yyyy/MM/dd hh:mm:ss") + "',ValidationTo='" + dtpTo.Value.ToString("yyyy/MM/dd hh:mm:ss") + "',MakeModelRevNo='" + txtMakeModel.Text + 
                "',Operations='" + Operations + "',OPNos='" + OPNos + "', SlNo = " + txtSlno.Text + ",RefCompId ='" + RefItemId + "',CustId = " + cmbCustomer.SelectedValue + 
                ",FixtureDetailsFixOrJig = " + Variabl.FixtureDetailsFixOrJig + ",CommonFixtureOrJig = " + (chkCommanFixture.Checked == true ? "1" : "0") + "" +
                " Where ItemId=" + lblItemId.Text);
        }



        public bool isvalid()
        {
            if (string.IsNullOrEmpty(cmbFixtureType.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Fixture Type!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbFixtureType.Focus();
                return false;
            }
            else if (string.IsNullOrEmpty(txtSlno.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please generate SlNo", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                label16.Focus();
                return false;
            }
            else if (string.IsNullOrEmpty(txtFixtureCode.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please enter Fixture Code", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (string.IsNullOrEmpty(cmbUOM.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select UOM", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbUOM.Focus();
                return false;
            }
            if(chklstFTCodeDetails.CheckedItems.Count<=0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select atleast one Associated Part code", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                chklstFTCodeDetails.Focus();
                return false;
            }
            if(Variabl.FixtureDetailsFixOrJig == 1)
            {
                if (chklstOperations.CheckedItems.Count <= 0)
                {
                    MessageBox.Show(Form.ActiveForm, "Please select atleast one Operation", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    chklstOperations.Focus();
                    return false;
                }
            }
            
            if (chklstOPNos.CheckedItems.Count <= 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select atleast one OP No", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                chklstOPNos.Focus();
                return false;
            }
            //else if (InstrumentSlNo==0 & btnAdd.Text == "&Save")
            //{
            //    MessageBox.Show(Form.ActiveForm, "Instrument SlNo not generated. Please try again!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtInstrumentCode.Focus();
            //    return false;
            //}

            else if (General.Chk_Rec_Exist("Select * from  Item where ItemCode='" + txtFixtureCode.Text + "'") == true && btnAdd.Text == "&Save")
            {
                MessageBox.Show(Form.ActiveForm, "Fixture Already Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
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

        private void label11_Click(object sender, EventArgs e)
        {
            frmFileUpload chfrmFileUpload = new frmFileUpload();
            Variabl.gFileUploadScreenId = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmItem'");
            Variabl.gFileUploadDocumentId = Convert.ToInt32(lblItemId.Text);
            //Variabl.gFileUploadedBy = userId

            chfrmFileUpload.StartPosition = FormStartPosition.CenterParent;
            chfrmFileUpload.ShowDialog(this);
        }

        private void chkCommanFixture_CheckedChanged(object sender, EventArgs e)
        {
            if(chkCommanFixture.Checked == true)
            {
                gcommanFixture = 1;
                cmbPartCode.Enabled = false;
                cmbPartCode.Text = "";

            }
            else
            {
                gcommanFixture = 0;
                cmbPartCode.Enabled = true;
            }
                

        }

        private void cmbCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            
            chklstFTCodeDetails.Enabled = true;
            General.Load_CheckList(chklstFTCodeDetails, "select ItemId,CompRefNo from item where CategoryCode = 2 and CustId = "+cmbCustomer.SelectedValue + " and CompRefNo <> '' and CompRefNo is not null  ");

        }

        private void label16_Click(object sender, EventArgs e)
        {
            RefItemId = "";
            if (chklstFTCodeDetails.CheckedItems.Count > 0 | chkCommanFixture.Checked == true)
            {
                string FTcode = "";
                if (chkCommanFixture.Checked == false)
                {
                    List<int> ItemID = new List<int>();
                    foreach (object items in chklstFTCodeDetails.CheckedItems)
                    {
                        DataRowView row = items as DataRowView;
                        ItemID.Add(Convert.ToInt32(row["ItemId"]));

                    }

                    ItemID.Sort();
                    //foreach (object items in ItemID)
                    //{
                    //    FTcode = FTcode.Trim() + General.Retrieve_Name("select CompRefNo from item where itemid = " + items + "").Trim() + "_";

                    //}

                    foreach (object items in ItemID)
                    {
                        FTcode = FTcode.Trim() + General.Retrieve_Name("select CompRefNo from item where itemid = " + items + "").Trim() + " & ";
                        RefItemId = RefItemId.Trim() + items.ToString() + ",";
                    }
                    FTcode = FTcode.Remove(FTcode.Length - 3);
                    RefItemId = RefItemId.Remove(RefItemId.Length - 1).Trim();
                }

                CategoryID = General.Retrieve_Id("select CategoryCode from Category where CategoryName = 'FIXTURES'");
                //if (Variabl.gCategoryId == General.Retrieve_Id("select CategoryCode from Category where CategoryName = 'FIXTURES'"))
                //{
                if (Variabl.FixtureDetailsFixOrJig == 1)
                {
                    if(chkCommanFixture.Checked==true)
                        SlNo = General.Retrieve_Id("select max(SlNo) from Fixture_Details where FixtureDetailsFixOrJig = 1") + 1;
                    else
                        SlNo = General.Retrieve_Id("select max(SlNo) from Fixture_Details where RefCompId = '" + RefItemId.Trim() + "'  and FixtureDetailsFixOrJig = 1") + 1;
                }
                else
                {
                    if (chkCommanFixture.Checked == true)
                        SlNo = General.Retrieve_Id("select max(SlNo) from Fixture_Details where FixtureDetailsFixOrJig = 0 ") + 1 ;
                    else
                        SlNo = General.Retrieve_Id("select max(SlNo) from Fixture_Details where RefCompId = '" + RefItemId.Trim() + "'  and FixtureDetailsFixOrJig = 0 ") + 1;
                }
                if(Variabl.FixtureDetailsFixOrJig == 1)
                {
                    if (chkCommanFixture.Checked == true)
                        FTcode = "COMMON FIX/" + FTcode + " - CF" + SlNo + "(" + cmbFixtureType.Text + ")";
                    else
                        FTcode = "FIX/" +  FTcode + " - F" + SlNo; 
                }
                else
                {
                    if (chkCommanFixture.Checked == true)
                        FTcode = cmbFixtureType.Text + "COMMON JIG" + "-" + FTcode + "-" + "CJ" + SlNo + "(" + cmbFixtureType.Text + ")";
                    else
                        FTcode = cmbFixtureType.Text + " JIG" + "-" + FTcode + "-"  + "J" + SlNo;
                }
                    
                txtSlno.Text = SlNo.ToString();
                txtFixtureCode.Text = FTcode;

                //Fixture Description Creation  //Jagannath 12/10/2022
                Operations = "";
                foreach (object ops in chklstOperations.CheckedItems)
                {
                    if (Operations == "")
                        Operations = ops.ToString();
                    else
                        Operations = Operations + "+" + ops.ToString();
                }
                OPNos = "";
                foreach (object opnos in chklstOPNos.CheckedItems)
                {
                    if (OPNos == "")
                        OPNos = "OP" + opnos.ToString();
                    else
                        OPNos = OPNos + "," + "OP" + opnos.ToString();
                }
                txtFixtureName.Text = cmbFixtureType.Text + " : " + Operations + " : " + OPNos;

                // End of Fixture Description Creation

                //}
                //else if (Variabl.gCategoryId == General.Retrieve_Id("select CategoryCode from Category where CategoryName = 'JIG'"))
                //{
                //    SlNo = General.Retrieve_Id("select SlNo from Fixture_Details where RefCompId = '" + RefItemId.Trim() + "'") + 1;
                //    FTcode = "J" + SlNo + "_" + FTcode;
                //    txtSlno.Text = SlNo.ToString();
                //}

                
            }
        }

        private void chklstFTCodeDetails_SelectedValueChanged(object sender, EventArgs e)
        {
            if (chklstFTCodeDetails.CheckedItems.Count > 0)
                chklstOperations.Enabled = true;
            else
                chklstOperations.Enabled = false;
        }

        private void chklstOperations_SelectedValueChanged(object sender, EventArgs e)
        {
            if (chklstOperations.CheckedItems.Count > 0)
                chklstOPNos.Enabled = true;
            else
                chklstOPNos.Enabled = false;
        }
    }
}

