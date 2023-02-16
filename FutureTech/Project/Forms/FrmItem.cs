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
    public partial class FrmItem : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;
        public int NewItemId { get; set; }

        public FrmItem()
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

                    grpItem.Enabled = false;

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
                    chIsActive.Checked = false;
                    grpItem.Enabled = true;

                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpItem.Enabled = false;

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

                    grpItem.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpItem.Enabled = false;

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

                    grpItem.Enabled = false;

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

                    grpItem.Enabled = false;

                    break;
            }
        }

        private void FrmItemMaster_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuItem from UserRights where userid=" + Variabl.gUserId + "");

            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmItem'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            measure_visi(false);
            ClearFields();
            LoadDefaults();
            if(Variabl.gItemOpenedFrom=="EnquiryItemGauges")
            {
                btnAdd_Click(sender, e);
                int CategoryCode;
                CategoryCode = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName like '%Gauges%'");
                cboCategory.SelectedValue = CategoryCode;
                cboCategory_SelectionChangeCommitted(sender, e);
            }
        }      

        public void LoadDefaults()
        {
            clsItem objItem = new clsItem();
            General.Load_Combo1(cboUnit, "Select MeasureName from Measurement");
            objItem.LoadPartMasterDefaults(cboCategory, cboUnit, cboAltUnit);
            General.Load_Combo(cmbCustomer, "Select * from Customer Order by CustName");
            General.Load_Combo(cmbProject, "Select Projects.Id,CONCAT(Projects.ProjectName,'-',Customer.CustName) as ProjectName from Projects,Customer " +
                    "Where Projects.CustId = Customer.CustId Order by ProjectName");
            Variabl.gViewValue = null;
            
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                txtItemId.Text = "";
                cboCategory.Text = "";
                txtUnitRate.Text = "0";
               // txtRMRate.Text = "0";
                txtHSNCode.Text = "";
                 txtSGST.Text = "0";
                 txtCGST.Text = "0";
                 txtIGST.Text = "0";
                 txtDensity.Text = "0";
                 //txtRMLength.Text = "0";
                 //txtRMWidth.Text = "0";
                 //txtRMThickness.Text = "0";
                 lblCreateTool.Visible = false;
                 lblEditTool.Visible = false;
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
            All_Controls_Visible();
            ClearFields();
            //cboCategory.SelectedIndex = cboCategory.Items.Count - 1;
            //cboUnit.SelectedIndex = cboUnit.Items.Count - 1;

           // cboCategory.Text = General.Retrieve_Name("SELECT CategoryName FROM Category WHERE CategoryCode = ( SELECT CategoryCode FROM Item WHERE ItemId = ( SELECT max(ItemId) from Item ) )");
            cboUnit.Text = General.Retrieve_Name("select distinct MeasureUnit from Item where ItemId=(select max(ItemId) from Item)");
            cboAltUnit.Text = cboUnit.Text;
            if (Variabl.gItemOpenedFrom == "EnquiryItemGauges")
                txtItemId.Text = General.Get_New_Id("EnquiryItem", "ItemId");
            else
                txtItemId.Text = General.Get_New_Id("Item", "ItemId");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtItemCode.Focus();
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsItem objItem = new clsItem();
                    clsVItem objVItem = new clsVItem();

                    objVItem.ItemId = Convert.ToInt32(txtItemId.Text.Trim());
                    NewItemId = Convert.ToInt32(txtItemId.Text.Trim());
                    objVItem.ItemCode = txtItemCode.Text.Trim();
                    objVItem.DrawingNo = txtDrawingNo.Text.Trim();
                    objVItem.DrawingRevNo = txtDrawingRevNo.Text.Trim();
                    objVItem.PartRevNo = txtPartRevNo.Text.Trim();
                    objVItem.RevisionNotes = txtRevisionNotes.Text.Trim();
                    objVItem.RevisionSheetNo = txtRevisionSheetNo.Text.Trim();
                    objVItem.HSNCode = txtHSNCode.Text.Trim();
                    objVItem.SGST = Convert.ToDecimal(txtSGST.Text.Trim());
                    objVItem.CGST = Convert.ToDecimal(txtCGST.Text.Trim());
                    objVItem.IGST = Convert.ToDecimal(txtIGST.Text.Trim());
                    if (cmbConsumableSelfLife.SelectedIndex > -1)
                        objVItem.ConsSelfLife = Convert.ToDouble(cmbConsumableSelfLife.Text);
                    else
                        objVItem.ConsSelfLife = 0;

                    if (cboCategory.Text == null) 
                        objVItem.Category = 0; 
                    else 
                        objVItem.Category = Convert.ToInt32(cboCategory.SelectedValue.ToString());

                    objVItem.ItemName = txtItemName.Text.Trim().ToString();

                    if (cboUnit.SelectedIndex == -1) 
                        objVItem.Unit = ""; 
                    else 
                        objVItem.Unit = cboUnit.Text.ToString();

                    if (cboAltUnit.SelectedIndex == -1)
                        objVItem.AltUnit = "";
                    else
                        objVItem.AltUnit = cboAltUnit.Text.ToString(); 
                  
                    if (txtUnitRate.Text == "") 
                        objVItem.UnitRate = 0; 
                    else 
                        objVItem.UnitRate = Convert.ToDecimal(txtUnitRate.Text.Trim().ToString());

                    //if (txtRMRate.Text == "")
                    //    objVItem.RMRate = 0;
                    //else
                    //    objVItem.RMRate = Convert.ToDecimal(txtRMRate.Text.Trim().ToString());

                    if (txtOrderLevel.Text == "")
                        objVItem.OrderLevel = 0;
                    else
                        objVItem.OrderLevel = Convert.ToDecimal(txtOrderLevel.Text.Trim().ToString());

                    //if (txtRMWeight.Text == "")
                    //    objVItem.RMWeight = 0;
                    //else
                    //    objVItem.RMWeight = Convert.ToDecimal(txtRMWeight.Text.Trim().ToString());

                    if (rdbCustomerPart.Checked == true)
                        objVItem.CustOrStandardPart = 0;
                    else if(rdbStandardPart.Checked==true)
                        objVItem.CustOrStandardPart=1;
                    //else
                    //    objVItem.CustOrStandardPart=0;

                    //if (cboTariffNo.Text == "")
                    //    objVItem.TariffNo = "";
                    //else
                    //    objVItem.TariffNo = cboTariffNo.Text.ToString();

                    //if (txtSGST.Text.Trim() != "")
                    //    objVItem.SGST = Convert.ToDecimal(txtSGST.Text.Trim());
                    //else
                    //    objVItem.SGST = 0;

                    //if (txtCGST.Text.Trim() != "")
                    //    objVItem.CGST = Convert.ToDecimal(txtCGST.Text.Trim());
                    //else
                    //    objVItem.CGST = 0;

                    //if (txtIGST.Text.Trim() != "")
                    //    objVItem.IGST = Convert.ToDecimal(txtIGST.Text.Trim());
                    //else
                    //    objVItem.IGST = 0;

                    objVItem.RackNo = txtRackNo.Text.Trim();

                    if (chIsBOM.Checked == true)
                        objVItem.IsBOM = true;
                    else
                        objVItem.IsBOM = false;

                    if (chIsActive.Checked == true)
                        objVItem.IsActive = true;
                    else
                        objVItem.IsActive = false;

                    if (cboUnit.Text.Trim().ToUpper() == cboAltUnit.Text.Trim().ToUpper())
                    {
                        objVItem.UnitConvert = 1;
                    }
                    else
                    {
                        objVItem.UnitConvert = Convert.ToDouble(txtEquate.Text.Trim());
                    }
                   

                    objVItem.BasicCustomsDuty = Convert.ToDecimal(txtBasicCustomsDuty.Text);
                    objVItem.Cess = Convert.ToDecimal(txtCess.Text);
                    objVItem.LogisticFactor = Convert.ToDecimal(txtLogisticFactor.Text);
                    //objVItem.PartShapeId = Convert.ToInt32(cmbPartForm.SelectedValue);
                    objVItem.DrawingUnit = cmbdrawingUnit.Text;

                    objVItem.Density = Convert.ToDouble(txtDensity.Text.Trim());
                    //objVItem.RawMaterialId = Convert.ToInt32(cmbRawMaterial.SelectedValue);

                    if (chkOneOff.Checked == true)
                        objVItem.OneOff = true;
                    else
                        objVItem.OneOff = false;

                    if(objVItem.Category== General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'GAUGES'"))
                    {
                        if (rdbGaugeSingleUnit.Checked == true)
                            objVItem.GaugeSingelOrSplit = 1;
                        else if (rdbGaugeSplitUnit.Checked == true)
                            objVItem.GaugeSingelOrSplit = 2;

                        objVItem.GaugeGo = txtGaugeGo.Text.Trim();
                        objVItem.GaugeNoGo = txtGaugeNoGo.Text.Trim();
                        objVItem.GaugeGoTolerance = Convert.ToDouble(txtGaugeGoTolerance.Text);
                        objVItem.GaugeNoGoTolerance = Convert.ToDouble(txtGaugeNoGoTolerance.Text);
                        objVItem.GaugeLength = Convert.ToDouble(txtGaugeLength.Text);
                        objVItem.GoGaugeLength = Convert.ToDouble(txtGoGuageLength.Text);
                        objVItem.NoGoGaugeLength = Convert.ToDouble(txtNoGoGuageLength.Text);
                        objVItem.HandleDia = Convert.ToDouble(txtHandleDia.Text);
                        objVItem.GaugeAngleLength = Convert.ToDouble(txtGaugeAngleLength.Text);
                    }

                    //objVItem.RMLength = Convert.ToDouble(txtRMLength.Text);
                    //objVItem.RMWidth = Convert.ToDouble(txtRMWidth.Text);
                    //objVItem.RMThickness = Convert.ToDouble(txtRMThickness.Text);

                    

                    objVItem.CompanyId = Variabl.gCompanyId;
                    objVItem.CreatedBy = Variabl.gUserId;

                    if (txtFTCode.Text.Length > 5) 
                        objVItem.FTCode = Convert.ToInt32(txtFTCode.Text.Substring(5,txtFTCode.Text.Length-5));  //To eliminate first five characters i.e "FT-I-"

                    if (Convert.ToInt32(cmbProject.SelectedValue) > 0)
                        objVItem.ProjectId = Convert.ToInt32(cmbProject.SelectedValue);
                    else
                        objVItem.ProjectId = 0;
                    

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    { 
                        objVItem.ItemId = Int32.Parse(txtItemId.Text.Trim());
                        txtItemId.Text = objVItem.ItemId.ToString();

                        if (objItem.SavePartMaster(objVItem) == true)
                        {
                            if (rdbCustomerPart.Checked == true & cmbCustomer.SelectedValue != null)
                                SaveToItemSub();
                            if (objVItem.Category == General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'GAUGES'"))
                                objItem.SaveToGaugeDetails(objVItem);

                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                            ClearFields();
                            if(Variabl.gItemOpenedFrom=="EnquiryItemGauges")  // Close and return to parent form 
                                General.CloseForm(this);
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void SaveToItemSub()
        {
            string CompRefCode = "";
            string Ref = General.Retrieve_Name("Select CustReff from Customer where CustId = " + cmbCustomer.SelectedValue.ToString() + "");
            string CompRef = General.Retrieve_Name("Select CompRefCode from ItemSub where NameId = " + cmbCustomer.SelectedValue.ToString() + " and ClassId = 1 order by ItemId Desc");
            bool OneOff = General.Retrieve_Boolean("Select Oneoff from Item Where ItemId = " + txtItemId.Text);
            if (OneOff == true)
            {
                if (CompRef != "")
                {
                    CompRefCode = CompRef.Substring(CompRef.Length - 4);
                    CompRefCode = Ref + "." + (Convert.ToDouble(CompRefCode) + 1).ToString("0000");
                }
                else if (CompRef == "" | CompRef==".9999")
                {
                    CompRefCode = Ref + ".9901";
                }
            }
            else
            {
                if (CompRef != "")
                {
                    CompRefCode = CompRef.Substring(CompRef.Length - 4);
                    CompRefCode = Ref + "." + (Convert.ToDouble(CompRefCode) + 1).ToString("0000");
                }
                else
                {
                    CompRefCode = Ref + ".0001";
                }
            }

            General.Insert_Update_Delete("Update Item Set CustId =" + cmbCustomer.SelectedValue.ToString() + ", CompRefNo ='" + CompRefCode + "' Where ItemId =" + Convert.ToInt32(txtItemId.Text.Trim()));
            General.Insert_Update_Delete("INSERT INTO ItemSub (ItemId,NameId,Rate,ClassId,CompRefCode) VALUES " +
                       "(" + Convert.ToInt32(txtItemId.Text.Trim()) + "," + cmbCustomer.SelectedValue.ToString() + ",0,1,'" + CompRefCode + "')");
        }

        

        public bool PageValid()
        {
            clsItem objItem = new clsItem();
            if (rdbCustomerPart.Checked == true & cmbCustomer.SelectedValue == null & cboCategory.Text == "COMPONENT")
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Customer", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCustomer.Focus();
                return false;
            }
            if(cboCategory.Text=="COMPONENT" & rdbCustomerPart.Checked==false & rdbStandardPart.Checked==false)
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Customer Part or Standard Part", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCustomer.Focus();
                return false;
            }
            if (cboCategory.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Category should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                cboCategory.Focus();
                return false;
            }
            else if (txtItemCode.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Drw/Item Code should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtItemCode.Focus();
                return false;
            }
            else if (txtItemName.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Name/Description should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtItemName.Focus();
                return false;
            }
            if (cboUnit.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Unit should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                cboUnit.Focus();
                return false;
            }
            else if (btnAdd.Text == "&Save")
            {
                if (objItem.GetItemDetails(txtItemCode) == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Item Already Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    cboCategory.Focus();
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
                clsItem objItem = new clsItem();
                clsVItem objVItem = new clsVItem();

                

                if ((objItem.CountProductDetails()) == true)
                {
                    Variabl.gViewForm = "FrmItem";
                    FrmView cfFrmView = new FrmView();

                    //Jagannath 11/11/2020
                    //If any child form is closed after saving (ex Instrument/RM Detials), to dirctly view the saved item value of Variabl.gViewValue is set to item Id
                    // Hence no need of frmView. Directly display item details using ItemId i e Variabl.gViewValue
                    if (!string.IsNullOrEmpty(Variabl.gViewValue))
                    {
                        Variabl.gIdSelection = true;
                    }
                    else
                    {
                        cfFrmView.ShowDialog(this);
                    }
                    //End of Jagannath 11/11/2020

                    if (Variabl.gIdSelection == true)
                    {
                        txtItemId.Text = Variabl.gViewValue;
                        objVItem= objItem.GetPartMasterDetails(txtItemId.Text.Trim());
                        if (objVItem.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVItem.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVItem.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVItem.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVItem.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVItem.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        txtItemId.Text = objVItem.ItemId.ToString();
                        txtItemCode.Text = objVItem.ItemCode.ToString();
                        txtDrawingNo.Text = objVItem.DrawingNo.ToString();
                        txtDrawingRevNo.Text = objVItem.DrawingRevNo.ToString();
                        txtPartRevNo.Text = objVItem.PartRevNo.ToString();
                        txtRevisionNotes.Text = objVItem.RevisionNotes.ToString();
                        txtRevisionSheetNo.Text = objVItem.RevisionSheetNo.ToString();
                        //cboCategory.Text = General.Retrieve_Name("select CategoryName from Category where CategoryCode=" + objVItem.Category + "");
                        cboCategory.SelectedValue = objVItem.Category;
                        cboCategory_SelectionChangeCommitted(null, null);
                        if ((cboCategory.Text == "GAUGES"))
                        {
                            label21.Visible = false;
                            cmbCustomer.Visible = false;
                            grpGaugeDetials.Visible = true;
                            grpGaugeDetials.Location = new System.Drawing.Point(141, 65);
                            //grpGaugeDetials.Size = new System.Drawing.Size(271, 52);
                            grpGaugeDetials.Size = new System.Drawing.Size(303, 124);

                        }
                        if (cboCategory.Text.IndexOf("Tools", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            lblEditTool.Visible = true;
                        }

                        if (cboCategory.Text.IndexOf("INSTRUMENTS", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            cmbItemName.SelectedValue = General.Retrieve_Id("Select InstrumentTypeId from instrument_details Where ItemId=" + objVItem.ItemId);
                        }
                        //cboCategory_SelectionChangeCommitted(sender, e);
                        txtItemName.Text = objVItem.ItemName.ToString();
                        txtHSNCode.Text = objVItem.HSNCode.ToString();
                        cboUnit.Text = objVItem.Unit.ToString();
                        cboAltUnit.Text = objVItem.AltUnit.ToString();
                        txtUnitRate.Text = objVItem.UnitRate.ToString();
                        //txtRMRate.Text = objVItem.RMRate.ToString();

                        txtSGST.Text = objVItem.SGST.ToString();
                        txtCGST.Text = objVItem.CGST.ToString();
                        txtIGST.Text = objVItem.IGST.ToString();
                        cmbConsumableSelfLife.Text =objVItem.ConsSelfLife.ToString();

                        txtBasicCustomsDuty.Text = objVItem.BasicCustomsDuty.ToString("0.00");
                        txtCess.Text = objVItem.Cess.ToString("0.00");
                        txtLogisticFactor.Text = objVItem.LogisticFactor.ToString("0.00");
                        

                      
                        cmbdrawingUnit.Text = objVItem.DrawingUnit;

                        txtOrderLevel.Text = objVItem.OrderLevel.ToString();
                        
                       // cboTariffNo.Text = objVItem.TariffNo.ToString();
                        txtRackNo.Text = objVItem.RackNo.ToString();
                        if (objVItem.IsBOM == true)
                            chIsBOM.Checked = true;
                        else
                            chIsBOM.Checked = false;

                        if (objVItem.OneOff == true)
                            chkOneOff.Checked = true;
                        else
                            chkOneOff.Checked = false;

                        if (objVItem.IsActive == true)
                            chIsActive.Checked = true;
                        else
                            chIsActive.Checked = false;

                        if (objVItem.Unit.ToUpper() == objVItem.AltUnit.ToUpper())
                        {
                            measure_visi(false);
                            txtEquate.Text = "1";
                        }
                        else
                        {
                            measure_visi(true);
                            txtEquate.Text = objVItem.UnitConvert.ToString();
                            lblMeasureUnit.Text = cboUnit.Text.Trim();
                            lblAltUnit.Text = "1" + cboAltUnit.Text.Trim() + "=";
                        }

                        txtDensity.Text = objVItem.Density.ToString();

                        if (objVItem.CustOrStandardPart == 0)
                        {
                            rdbCustomerPart.Checked = true;
                            //cmbCustomer.SelectedValue = General.Retrieve_Id("Select NameId from ItemSub Where ClassId=1 and ItemId = " + objVItem.ItemId);
                            //txtCompRefCode.Text = General.Retrieve_Name("Select CompRefCode from ItemSub Where ClassId=1 and ItemId = " + objVItem.ItemId);
                        }
                        else if (objVItem.CustOrStandardPart == 1)
                        {
                            rdbStandardPart.Checked = true;
                        }

                        txtCompRefCode.Text = objVItem.CompRefCode;
                        if(objVItem.FTCode>0)
                            txtFTCode.Text ="FT-I-" + objVItem.FTCode.ToString("000000");
                        cmbCustomer.SelectedValue = objVItem.CustId;
                        //cmbRawMaterial.SelectedValue = objVItem.RawMaterialId;

                        cmbProject.SelectedValue = objVItem.ProjectId;

                        if (cboCategory.Text=="GAUGES")
                        {
                            DataTable tbl =  new DataTable();
                            tbl = General.Get_DBRec_Details("Select * from ItemGaugeDetails Where ItemId=" + objVItem.ItemId);
                            if (tbl.Rows.Count > 0)
                            {
                                
                                if (Convert.ToInt16(tbl.Rows[0]["GaugeSingelOrSplit"].ToString()) == 1)
                                    rdbGaugeSingleUnit.Checked = true;
                                else if (Convert.ToInt16(tbl.Rows[0]["GaugeSingelOrSplit"].ToString()) == 2)
                                    rdbGaugeSplitUnit.Checked = true;
                                txtGaugeGo.Text = tbl.Rows[0]["GaugeGo"].ToString();
                                txtGaugeNoGo.Text = tbl.Rows[0]["GaugeNoGo"].ToString();
                                txtGaugeGoTolerance.Text = tbl.Rows[0]["GaugeGoTolerance"].ToString();
                                txtGaugeNoGoTolerance.Text = tbl.Rows[0]["GaugeNoGoTolerance"].ToString();
                                txtGaugeLength.Text = tbl.Rows[0]["GaugeLength"].ToString();
                                txtGoGuageLength.Text = tbl.Rows[0]["GoGaugeLength"].ToString();
                                txtNoGoGuageLength.Text = tbl.Rows[0]["NoGoGaugeLength"].ToString();
                                txtHandleDia.Text = tbl.Rows[0]["HandleDia"].ToString();
                                txtGaugeAngleLength.Text = tbl.Rows[0]["GaugeAngleLength"].ToString();
                            }
                        }


                        Variabl.gViewValue = null;
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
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
                    clsItem objItem = new clsItem();
                    clsVItem objVItem = new clsVItem();

                    objVItem.ItemId = Convert.ToInt32(txtItemId.Text.Trim());
                    objVItem.ItemCode = txtItemCode.Text.Trim();
                    objVItem.DrawingNo = txtDrawingNo.Text.Trim();
                    objVItem.DrawingRevNo = txtDrawingRevNo.Text.Trim();
                    objVItem.PartRevNo = txtPartRevNo.Text.Trim();
                    objVItem.RevisionNotes = txtRevisionNotes.Text.Trim();
                    objVItem.RevisionSheetNo = txtRevisionSheetNo.Text.Trim();
                    objVItem.HSNCode = txtHSNCode.Text.Trim();
                    //objVItem.ConsSelfLife = cmbConsumableSelfLife.Text;
                    if (cmbConsumableSelfLife.Text == "")
                        objVItem.ConsSelfLife = 0;
                    else
                        objVItem.ConsSelfLife =Convert.ToDouble(cmbConsumableSelfLife.Text);
                  
                    if (cboCategory.Text == "")
                        objVItem.Category = 0;
                    else
                        objVItem.Category = Convert.ToInt32(cboCategory.SelectedValue.ToString());

                    objVItem.ItemName = txtItemName.Text.Trim().ToString();

                    if (cboUnit.SelectedIndex == -1)
                        objVItem.Unit = "";
                    else
                        objVItem.Unit = cboUnit.Text.ToString();

                    if (cboAltUnit.SelectedIndex == -1)
                        objVItem.AltUnit = "";
                    else
                        objVItem.AltUnit = cboAltUnit.Text.ToString();

                    if (txtUnitRate.Text == "")
                        objVItem.UnitRate = 0;
                    else
                        objVItem.UnitRate = Convert.ToDecimal(txtUnitRate.Text.Trim().ToString());

                    //if (txtRMRate.Text == "")
                    //    objVItem.RMRate = 0;
                    //else
                    //    objVItem.RMRate = Convert.ToDecimal(txtRMRate.Text.Trim().ToString());

                    if (txtOrderLevel.Text == "")
                        objVItem.OrderLevel = 0;
                    else
                        objVItem.OrderLevel = Convert.ToDecimal(txtOrderLevel.Text.Trim().ToString());

                    //if (txtRMWeight.Text == "")
                    //    objVItem.RMWeight = 0;
                    //else
                    //    objVItem.RMWeight = Convert.ToDecimal(txtRMWeight.Text.Trim().ToString());



                    if (txtSGST.Text == "")
                        objVItem.SGST = 0;
                    else
                        objVItem.SGST = Convert.ToDecimal(txtSGST.Text.Trim().ToString());

                    if (txtCGST.Text == "")
                        objVItem.CGST = 0;
                    else
                        objVItem.CGST = Convert.ToDecimal(txtCGST.Text.Trim().ToString());

                    if (txtIGST.Text == "")
                        objVItem.IGST = 0;
                    else
                        objVItem.IGST = Convert.ToDecimal(txtIGST.Text.Trim().ToString());






                    //if (cboTariffNo.Text == "")
                    //    objVItem.TariffNo = "";
                    //else
                    //    objVItem.TariffNo = cboTariffNo.Text.ToString();

                    objVItem.RackNo = txtRackNo.Text.Trim();

                    objVItem.SGST = Convert.ToDecimal(txtSGST.Text);
                    objVItem.CGST = Convert.ToDecimal(txtCGST.Text);
                    objVItem.IGST = Convert.ToDecimal(txtIGST.Text);
                   

                    if (chIsBOM.Checked == true)
                        objVItem.IsBOM = true;
                    else
                        objVItem.IsBOM = false;

                    if (chIsActive.Checked == true)
                        objVItem.IsActive = true;
                    else
                        objVItem.IsActive = false;

                    if (cboUnit.Text.Trim().ToUpper() == cboAltUnit.Text.Trim().ToUpper())
                    {
                        objVItem.UnitConvert = 1;
                    }
                    else
                    {
                        objVItem.UnitConvert = Convert.ToDouble(txtEquate.Text.Trim());
                    }

                    objVItem.BasicCustomsDuty = Convert.ToDecimal(txtBasicCustomsDuty.Text);
                    objVItem.Cess = Convert.ToDecimal(txtCess.Text);
                    objVItem.LogisticFactor = Convert.ToDecimal(txtLogisticFactor.Text);
                    //objVItem.PartShapeId = Convert.ToInt32(cmbPartForm.SelectedValue);
                    objVItem.DrawingUnit = cmbdrawingUnit.Text;

                    objVItem.Density = Convert.ToDouble(txtDensity.Text);

                    if (chkOneOff.Checked == true)
                        objVItem.OneOff = true;
                    else
                        objVItem.OneOff = false;



                    if (rdbCustomerPart.Checked == true)
                        objVItem.CustOrStandardPart = 0;
                    else if (rdbStandardPart.Checked == true)
                        objVItem.CustOrStandardPart = 1;
                    //else
                    //    objVItem.CustOrStandardPart = 0;

                    //objVItem.RawMaterialId = Convert.ToInt32(cmbRawMaterial.SelectedValue);

                    if (objVItem.Category == General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'GAUGES'"))
                    {
                        if (rdbGaugeSingleUnit.Checked == true)
                            objVItem.GaugeSingelOrSplit = 1;
                        else if (rdbGaugeSplitUnit.Checked == true)
                            objVItem.GaugeSingelOrSplit = 2;
                        objVItem.GaugeGo = txtGaugeGo.Text.Trim();
                        objVItem.GaugeNoGo = txtGaugeNoGo.Text.Trim();
                        objVItem.GaugeGoTolerance = Convert.ToDouble(txtGaugeGoTolerance.Text);
                        objVItem.GaugeNoGoTolerance = Convert.ToDouble(txtGaugeNoGoTolerance.Text);
                        objVItem.GaugeLength = Convert.ToDouble(txtGaugeLength.Text);
                        objVItem.GaugeAngleLength = Convert.ToDouble(txtGaugeAngleLength.Text);
                    }

                    //objVItem.RMLength = Convert.ToDouble(txtRMLength.Text);
                    //objVItem.RMWidth = Convert.ToDouble(txtRMWidth.Text);
                    //objVItem.RMThickness = Convert.ToDouble(txtRMThickness.Text);

                    if (Convert.ToInt32(cmbProject.SelectedValue) > 0)
                        objVItem.ProjectId = Convert.ToInt32(cmbProject.SelectedValue);
                    else
                        objVItem.ProjectId = 0;

                    objVItem.CompanyId = Variabl.gCompanyId;
                    objVItem.ModifiedBy = Variabl.gUserId;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (objItem.UpdatePartMaster(objVItem) == true)
                        {
                            //if (rdbCustomerPart.Checked == true & cmbCustomer.SelectedValue != null)
                            //    SaveToItemSub();
                            if (objVItem.Category == General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'GAUGES'"))
                                objItem.SaveToGaugeDetails(objVItem);

                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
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
            funDelete();
           
        }

        private void funDelete()
        {
            try
            {

                //*************DELETION CHECK with the transaction tables***********************
                if (General.Chk_Rec_Exist("select ItemId from PurchPOSub where Itemid=" + txtItemId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Purchase Order' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                else if (General.Chk_Rec_Exist("select ItemId from PurchaseSub where ItemId=" + txtItemId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Purchase Bills' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                else if (General.Chk_Rec_Exist("select ItemId from QuoteSub where ItemId=" + txtItemId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Quotation' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                else if (General.Chk_Rec_Exist("select ItemId from MfgPoSub where ItemId=" + txtItemId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Purchase Order - Sales' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                else if (General.Chk_Rec_Exist("select ItemId from LabPoSub where ItemId=" + txtItemId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Purchase Order - Labour' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                else if (General.Chk_Rec_Exist("select ItemId from DcInvSub where ItemId=" + txtItemId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'DC - Sales' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                else if (General.Chk_Rec_Exist("select ItemId from DcIncomingSub where ItemId=" + txtItemId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'DC Incoming - Labour' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                else if (General.Chk_Rec_Exist("select ItemId from DcSubConOutgoingSub where ItemId=" + txtItemId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'DC Incoming - Subcontract' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );

                else if (General.Chk_Rec_Exist("select ItemId from StoreAddSub where ItemId=" + txtItemId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this item is being used in 'Store Transfer Note' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );


                else
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        clsItem objItem = new clsItem();
                        if (objItem.DeletePartMaster(txtItemId.Text.Trim()) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            funClear();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                        }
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
            All_Controls_Visible();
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

        private void lnkCharMap_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("charmap.exe");           
        }
       
        private void txtUnitRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validQty(e);
        }

        private void btnAssignTo_Click(object sender, EventArgs e)
        {
            if (txtItemId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Item Id should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            }
            else
            {
                Variabl.gItemId = txtItemId.Text.Trim();
                Variabl.gAssignToEnquiryItemSub = false;
                FrmItemAssign chFrmAssignTo = new FrmItemAssign();
                chFrmAssignTo.StartPosition = FormStartPosition.CenterScreen;
                chFrmAssignTo.ShowDialog();   
            }
        }

        private void cboUnit_SelectionChangeCommitted(object sender, EventArgs e)
        {
           // cboAltUnit.Text = cboUnit.Text;
            if (cboUnit.SelectedIndex != -1)
            {
                if (cboAltUnit.SelectedIndex == -1)
                {
                    cboAltUnit.Text = cboUnit.Text;
                    txtEquate.Text = "1";
                    measure_visi(false);
                }
                else
                {
                    if ((cboUnit.Text.Trim()).ToUpper() ==  (cboAltUnit.Text.Trim()).ToUpper())
                    {
                        txtEquate.Text = "1";
                        measure_visi(false);
                    }
                    else
                    {
                        measure_visi(true);
                       // Conversion();
                        lblMeasureUnit.Text = cboUnit.Text;
                        lblAltUnit.Text = "1" + cboAltUnit.Text + "=";

                    }
                }
            }
        }

        private void measure_visi(bool tf)
        {
            lblAltUnit.Visible = tf;
            lblMeasureUnit.Visible = tf;
            txtEquate.Visible = tf;
           // txtDia.Visible = tf;
           // txtDia2.Visible = tf;
           // lblDia.Visible = tf;
           // lblDia2.Visible = tf;

        }




        //private void Conversion()
        //{
        //    double Sum = 0;
        //    if (cmbPartForm.Text == "Tube" || cmbPartForm.Text == "Cylinder" )
        //    {
        //        if (txtDia.Text != "")
        //        {
        //            Sum = (3.142 * (Convert.ToDouble(txtDia.Text) - Convert.ToDouble(txtDia2.Text)) * 1 * Convert.ToDouble(txtDensity.Text)) / 4000000;
        //            txtEquate.Text = Sum.ToString();
        //        }
        //        else if (cmbPartForm.Text == "ROD")
        //        {
        //            Sum = (3.142 * Convert.ToDouble(txtDia.Text) * Convert.ToDouble(txtDia.Text) * 1 * Convert.ToDouble(txtDensity.Text)) / 4000000;
        //            txtEquate.Text = Sum.ToString();
        //        }
        //        else if (cmbPartForm.Text == "Square")
        //        {
        //            Sum = (1 * Convert.ToDouble(txtDia.Text) * Convert.ToDouble(txtDia2.Text) * Convert.ToDouble(txtDensity.Text)) / 4000000;
        //            txtEquate.Text = Sum.ToString();
        //        }
        //        else if (cmbPartForm.Text == "Hexagon")
        //        {
        //            Sum = (3.142 * Convert.ToDouble(txtDia.Text)  * 1 * Convert.ToDouble(txtDensity.Text)) / 4000000;
        //            txtEquate.Text = Sum.ToString();
        //        }
        //    }
        //}
        private void btnAddunit_Click(object sender, EventArgs e)
        {
            Variabl.gCodeSetup = "1";
            FrmCodeSetup chFrmCodeSetup = new FrmCodeSetup();
            chFrmCodeSetup.StartPosition = FormStartPosition.CenterScreen;
            chFrmCodeSetup.Show();
        }

        private void cmbPartForm_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //if (General.Retrieve_Id("Select PartTypeId from PartShape where Id = " + cmbPartForm.SelectedValue )== 1)
            //{
            //    label7.Text = "RM Density:";
            //}
        }

        private void All_Controls_Visible()
        {
            lblPartWeight.Text = "Part No:";
            lblPartName.Text = "*Name/Description:";
            label25.Text = "Drawing No:";
            label23.Visible = true;
            txtPartRevNo.Visible = true;
            label25.Visible = true;
            txtDrawingNo.Visible = true;
            label24.Visible = true;
            txtDrawingRevNo.Visible = true;
            label18.Visible = false;
            cmbItemName.Visible = false;
            label28.Visible = false;
            cmbProject.Visible = false;
        }

        private void cboCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {

            All_Controls_Visible();

            grpGaugeDetials.Visible = false;
            lblCreateTool.Visible = false;
            lblEditTool.Visible = false;
            if(cboCategory.Text=="COMPONENT")
            {
                rdbCustomerPart.Visible = true;
                rdbStandardPart.Visible = true;
                //cmbRawMaterial.Visible = true;
                label21.Visible = true;
                cmbCustomer.Visible = true;
                label28.Visible = true;
                cmbProject.Visible = true;
            }
            else
            {
                if (btnAdd.Text == "&Save" & cboCategory.Text != "RAW MATERIAL")
                {
                    txtFTCode.Text = "FT-I-" + (General.Retrieve_Id("Select FTCode from Item Where ItemId = (select Max(ItemId) from Item Where FTCode<>0)") + 1).ToString("000000");
                }
                rdbCustomerPart.Visible = false;
                rdbStandardPart.Visible = false;
                label21.Visible = false;
                cmbCustomer.Visible = false;
                //cmbRawMaterial.Visible = false;

                label28.Visible = false;
                cmbProject.Visible = false;
            }

            if((cboCategory.Text=="GAUGES"))
            {
                grpGaugeDetials.Visible = true;
                //cmbRawMaterial.Visible = true;
                grpGaugeDetials.Location = new System.Drawing.Point(141, 65);
                //grpGaugeDetials.Size = new System.Drawing.Size(271, 52);
                grpGaugeDetials.Size = new System.Drawing.Size(303, 124);

                //Change labels
                lblPartWeight.Text = "Gauge Description";
                label23.Visible = false;
                txtPartRevNo.Visible = false;
                lblPartName.Text = "Gauge Type";
                label25.Visible = false;
                txtDrawingNo.Visible = false;
                label24.Visible = false;
                txtDrawingRevNo.Visible = false;
                label18.Visible = true;
                cmbItemName.Visible = true;
                label18.Text="Select Gauge Type:";
                General.Load_Combo(cmbItemName, "Select Id,Description from Gauge_Type Order by Description");
                
            }

            if ((cboCategory.Text == "RAW MATERIAL"))
            {

                //Change labels
                lblPartWeight.Text = "Material Spec:";
                label23.Visible = false;
                txtPartRevNo.Visible = false;
                lblPartName.Text = "Material:";
                label25.Text  = "Standard:";
                label24.Visible = false;
                txtDrawingRevNo.Visible = false;
                label19.Text = "Measuring Unit:";
                label18.Visible = true;
                cmbItemName.Visible = true;
                label18.Text = "Select Material:";
                General.Load_Combo(cmbItemName, "Select Id,Description from RM_Description Order by Description");
            }

            if ((cboCategory.Text == "TOOLS"))
            {

                //Change labels
                label23.Visible = false;
                txtPartRevNo.Visible = false;
                label25.Visible = false;
                txtDrawingNo.Visible = false;
                label24.Visible = false;
                txtDrawingRevNo.Visible = false;

            }

            if ((cboCategory.Text == "INSTRUMENTS"))
            {
                
                //Change labels
                lblPartWeight.Text = "Instrument Code";
                label23.Visible = false;
                txtPartRevNo.Visible = false;
                lblPartName.Text = "Instrument Descn";
                label25.Visible = false;
                txtDrawingNo.Visible = false;
                label24.Visible = false;
                txtDrawingRevNo.Visible = false;
                label18.Visible = true;
                cmbItemName.Visible = true;
                label18.Text = "Instrument Type:";
                lblRMDetails.Text = "Instrument Details";
                lblRMDetails.Visible = true;
                General.Load_Combo(cmbItemName, "Select Id,Description from Instrument_Type Order by Description");

            }

            if (cboCategory.Text.IndexOf("Tools", StringComparison.OrdinalIgnoreCase) >=0)
            {
                if(btnAdd.Text=="&Save")
                    lblCreateTool.Visible = true;

                //lblEditTool.Visible = true;
                
            }

            if (cboCategory.Text.IndexOf("Fixtures", StringComparison.OrdinalIgnoreCase) >= 0)
            {

                //Change labels
                lblRMDetails.Text = "Fixture Details";
                lblRMDetails.Visible = true;

            }

            //cboCategory_SelectedIndexChanged(sender, e);
        }

        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if ((cboCategory.SelectedValue).ToString() == ("select CategoryCode from Item Where CategoryCode in (select CategoryCode from category where CategoryName like 'Consumable%')"))
           

            if (cboCategory.Text.Contains("Consumable")==true)
            {
                label20.Visible = true;
                cmbConsumableSelfLife.Visible = true;
                //cmbRawMaterial.Visible = true;

            }
            else
            {
                label20.Visible = false;
                cmbConsumableSelfLife.Visible = false;
            }

            if (cboCategory.Text.Contains("RAW MATERIAL") == true)
            {
                //label5.Visible = true;
                //txtRMRate.Visible = true;
                lblRMDetails.Visible = false;
                //cmbRawMaterial.Visible = false;
                //label7.Visible = true;
                //txtRMWeight.Visible = true;
                //label28.Visible = false;

            }
            else if (cboCategory.Text.Contains("COMPONENT") == true | cboCategory.Text.Contains("INSTRUMENTS") == true | 
                cboCategory.Text.IndexOf("Fixtures", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                lblRMDetails.Visible = true;
            }
            else
            {
            //    label5.Visible = false;
            //    txtRMRate.Visible = false;
                //cmbRawMaterial.Visible = true;
                lblRMDetails.Visible = false;
                //label7.Visible = false;
                //txtRMWeight.Visible = false;
                //label28.Visible = true;
            }

            //cboCategory_SelectionChangeCommitted(sender, e);
        }

        private void cmbdrawingUnit_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboUnit_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboAltUnit_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboUnit.SelectedIndex == -1)
            {
                MessageBox.Show(Form.ActiveForm, "You have to select UOM.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            else if(cboUnit.SelectedIndex != -1)
            {
                if ((cboUnit.Text.Trim()).ToUpper() == (cboAltUnit.Text.Trim()).ToUpper())
                {
                    txtEquate.Text = "1";
                    measure_visi(false);
                }
                else
                {
                    measure_visi(true);
                    lblMeasureUnit.Text = cboUnit.Text.Trim();
                    lblAltUnit.Text = "1" +  cboAltUnit.Text.Trim() + "=";
                }
            }

                
        }

        private void rdbCustomerPart_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbCustomerPart.Checked == true)
            {
                cmbCustomer.Enabled = true;
                //label21.Visible = true;
            }
        }

        private void rdbStandardPart_CheckedChanged(object sender, EventArgs e)
        {
            if(rdbStandardPart.Checked==true)
                cmbCustomer.Enabled = false;
        }

        private void cmbCustomer_Enter(object sender, EventArgs e)
        {
            
        }

        private void txtGaugeGo_TextChanged(object sender, EventArgs e)
        {
            GenerateItemCodeForGauge();
        }

        private void GenerateItemCodeForGauge()
        {
            if (txtItemName.Text != "Thread Gauge")
            {
                string GeneratedCode = "";
                string PartNo = "";
                //if (txtGaugeGo.Text == "" & txtGaugeNoGo.Text == "")
                //{
                //    MessageBox.Show(Form.ActiveForm, "Please enter either Go or No Go value for Gauge!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                //    return;
                //}
                //else
                //{
                if (General.Val(txtGaugeGo.Text) > 0)
                {
                    //txtItemCode.Text = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + Variabl.gSalesEnquiryItemId) + "_" + "NG" + txtGaugeNoGo.Text;
                    GeneratedCode = "G" + txtGaugeGo.Text;
                    PartNo = "G" + txtGaugeGo.Text;
                }
                if (txtGaugeGoTolerance.Text != "")
                    GeneratedCode = GeneratedCode + " + " + General.Val(txtGaugeGoTolerance.Text);
                if (General.Val(txtGaugeNoGo.Text) > 0)
                {
                    //txtItemCode.Text = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + Variabl.gSalesEnquiryItemId) + "_" + "G" + txtGaugeGo.Text;
                    if (GeneratedCode == "")
                    {
                        GeneratedCode = "NG" + txtGaugeNoGo.Text;
                        PartNo = "NG" + txtGaugeNoGo.Text;
                    }
                    else
                    {
                        GeneratedCode = GeneratedCode + ":NG" + txtGaugeNoGo.Text;
                        PartNo = PartNo + ":NG" + txtGaugeNoGo.Text;
                    }


                }
                if (txtGaugeNoGoTolerance.Text != "")
                    GeneratedCode = GeneratedCode + txtGaugeNoGoTolerance.Text;
                if (General.Val(txtGoGuageLength.Text) > 0)
                    GeneratedCode = GeneratedCode + ":GoGuageLen=" + General.Val(txtGoGuageLength.Text);
                if (General.Val(txtNoGoGuageLength.Text) > 0)
                    GeneratedCode = GeneratedCode + ":NoGoGuageLen" + General.Val(txtNoGoGuageLength.Text);
                if (General.Val(txtHandleDia.Text) > 0)
                    GeneratedCode = GeneratedCode + ":Handle Ø=" + General.Val(txtHandleDia.Text);
                if (General.Val(txtGaugeAngleLength.Text) > 0)
                    GeneratedCode = GeneratedCode + ":Handle Len=" + General.Val(txtGaugeAngleLength.Text);
                if (General.Val(txtGaugeLength.Text) > 0)
                    GeneratedCode = GeneratedCode + ":Tot Len=" + General.Val(txtGaugeLength.Text);
                if (cmbdrawingUnit.Text != "")
                    GeneratedCode = GeneratedCode + Environment.NewLine + ":Unit=" + cmbdrawingUnit.Text;

                txtItemCode.Text = "PPG " + PartNo;
                //txtItemName.Text = GeneratedCode;
                txtItemCode.Text = GeneratedCode;
            }
            
            

            //if(
            //    txtItemCode.Text = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + Variabl.gSalesEnquiryItemId) + "_" + "G=" + General.Val(txtGaugeGo.Text) + " + " + General.Val(txtGaugeGoTolerance.Text) + ":" + "NG=" + General.Val(txtGaugeNoGo.Text) + General.Val(txtGaugeNoGoTolerance.Text) + ":GoGuageLen=" + General.Val(txtGoGuageLength.Text) + ":NoGoGuageLen" + General.Val(txtNoGoGuageLength.Text) + ":Handle Ø=" + General.Val(txtHandleDia.Text) + ":Handle Len=" + General.Val(txtGaugeAngleLength.Text) + ":TotLen=" + txtGaugeLength.Text;
            //}
        }

        private void txtGaugeNoGo_TextChanged(object sender, EventArgs e)
        {
            GenerateItemCodeForGauge();
        }

        private void grpGaugeDetials_Leave(object sender, EventArgs e)
        {
            //grpGaugeDetials.Size = new System.Drawing.Size(271, 52);
        }

        private void grpGaugeDetials_Enter(object sender, EventArgs e)
        {
            //grpGaugeDetials.Size = new System.Drawing.Size(311, 69);
        }

        private void grpGaugeDetials_MouseHover(object sender, EventArgs e)
        {
            //grpGaugeDetials.Size = new System.Drawing.Size(311, 69);
        }

        private void lblModifiedOn_Click(object sender, EventArgs e)
        {

        }

        private void lblCreateTool_Click(object sender, EventArgs e)
        {
            //Transfering Values to Tools Creation Application
            if (General.Chk_Rec_Exist("Select * from Temp_SpecialTools") == true)
                General.Insert_Update_Delete("Delete from Temp_SpecialTools");
            General.Insert_Update_Delete("Insert into Temp_SpecialTools (UserId,EnquiryOrItemMaster,CategoryCode,FTCode) Values " +
                "(" + Variabl.gUserId + ",1," + cboCategory.SelectedValue + ",'" + txtFTCode.Text.Substring(5, txtFTCode.Text.Length - 5) + "')");

            System.Diagnostics.Process.Start(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Special Tools\\Cutting Tools Manager.exe");
        }

        private void lblEditTool_Click(object sender, EventArgs e)
        {
            //Transfering Values to Tools Creation Application
            if (General.Chk_Rec_Exist("Select * from Temp_SpecialTools") == true)
                General.Insert_Update_Delete("Delete from Temp_SpecialTools");
            General.Insert_Update_Delete("Insert into Temp_SpecialTools (UserId,EditItemId,EnquiryOrItemMaster,CategoryCode) Values " +
                "(" + Variabl.gUserId + "," + txtItemId.Text + ",1," + cboCategory.SelectedValue + ")");

            System.Diagnostics.Process.Start(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Special Tools\\Cutting Tools Manager.exe");
        }

        private void txtGaugeGoTolerance_TextChanged(object sender, EventArgs e)
        {
            GenerateItemCodeForGauge();
        }

        private void txtGaugeNoGoTolerance_TextChanged(object sender, EventArgs e)
        {
            GenerateItemCodeForGauge();
        }

        private void txtGoGuageLength_TextChanged(object sender, EventArgs e)
        {
            GenerateItemCodeForGauge();
        }

        private void txtNoGoGuageLength_TextChanged(object sender, EventArgs e)
        {
            GenerateItemCodeForGauge();
        }

        private void txtHandleDia_TextChanged(object sender, EventArgs e)
        {
            GenerateItemCodeForGauge();
        }

        private void txtGaugeAngleLength_TextChanged(object sender, EventArgs e)
        {
            GenerateItemCodeForGauge();
        }

        private void txtGaugeLength_TextChanged(object sender, EventArgs e)
        {
            GenerateItemCodeForGauge();
        }

        private void lblRMDetails_Click(object sender, EventArgs e)
        {
            if (lblRMDetails.Text == "RM Details")
            {
                Variabl.gItemIdForRMDetails = Convert.ToInt32(txtItemId.Text);
                if (Variabl.gItemIdForRMDetails > 0 & btnAdd.Enabled == false)
                {
                    frmRMDetails chfrmRMDetails = new frmRMDetails();
                    chfrmRMDetails.ShowDialog();
                }
                
            }
            else if (lblRMDetails.Text == "Instrument Details")
            {
                Variabl.gItemIdForInstrumentDetails = Convert.ToInt32(txtItemId.Text);
                if (txtFTCode.Text.Length > 5) 
                    Variabl.gFTCodeForInstrumentDetails = Convert.ToInt32(txtFTCode.Text.Substring(5,txtFTCode.Text.Length-5));  //To eliminate first five characters i.e "FT-I-"
                
                if (Variabl.gItemIdForInstrumentDetails > 0)
                {
                    frmInstrumentDetails chfrmInstrumentDetails = new frmInstrumentDetails();
                    chfrmInstrumentDetails.ShowDialog();
                }
                //After savint instrument directly view it in Item form Jagannath 11/11/2020
                if (General.Chk_Rec_Exist("Select * from Item Where ItemId=" + txtItemId.Text) == true)
                {
                    Variabl.gViewValue = txtItemId.Text;
                    ViewFunction();
                    
                }

            }
            else if (lblRMDetails.Text == "Fixture Details")
            {
                Variabl.gItemIdForFixtureDetails = Convert.ToInt32(txtItemId.Text);
                if (txtFTCode.Text.Length > 5)
                    Variabl.gFTCodeForFixtureDetails = Convert.ToInt32(txtFTCode.Text.Substring(5, txtFTCode.Text.Length - 5));  //To eliminate first five characters i.e "FT-I-"

                if (Variabl.gItemIdForFixtureDetails > 0)
                {
                    frmFixtureDetails chfrmFixtureDetails = new frmFixtureDetails();
                    chfrmFixtureDetails.ShowDialog();
                }
                //After saving instrument directly view it in Item form Jagannath 11/11/2020
                if (General.Chk_Rec_Exist("Select * from Item Where ItemId=" + txtItemId.Text) == true)
                {
                    Variabl.gViewValue = txtItemId.Text;
                    ViewFunction();

                }

            }
        }

        private void cmbItemName_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbItemName.SelectedValue) > 0)
            {
                txtItemName.Text = cmbItemName.Text;
            }
        }

        private void cmbdrawingUnit_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cboCategory.SelectedValue) == 14)  
                GenerateItemCodeForGauge();
        }
    }

}