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
    public partial class frmSalesEnquiryGridDetails : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;
        public DataTable EnquiryTable = new DataTable();
        clsSalesEnquiryGridDetails objSalesEnquiryGridDetails = new clsSalesEnquiryGridDetails();



        public int ItemId { get; set; }


        public double YearlyQty { get; set; }
        public double BatchQty { get; set; }
        public string PartType { get; set; }

        public bool Feasibility { get; set; }


        public string PartForm { get; set; }

        public string L { get; set; }
        public string W { get; set; }
        public string T { get; set; }

        public string UOM { get; set; }
        public string RMSpec { get; set; }
        public double FirstYearForeCast { get; set; }
        public double SecondYearForeCast { get; set; }
        public double ThirdYearForeCast { get; set; }
        public double UtilQty { get; set; }
        public int ItemType { get; set; }
        public frmSalesEnquiryGridDetails()
        {
            InitializeComponent();
        }


        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                //cmbDrawingNo.SelectedIndex = -1;


            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void frmSalesEnquiryGridDetails_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();
        }


        private void LoadDefaults()
        {
            //cmbDrawingNo.SelectedIndex = -1;
            //objSalesEnquiryGridDetails.LoadPartMasterDefaults(cmbDrawingNo, cmbPartNo, cmbPartName, cmbUOM, cmbPartForm, cmbPartType, cmbRMSpecification);



            if (rdbExistingComp.Checked == true)
                General.Load_Combo(cmbDrawingNo, "select ItemId,DrawingNo from Item Where DrawingNo<>'' order by DrawingNo");
            else
                General.Load_Combo(cmbDrawingNo, "select ItemId,DrawingNo from EnquiryItem Where DrawingNo<>'' order by DrawingNo");

            General.Load_Combo(cmbPartNo, "select ItemId,ItemCode from EnquiryItem order by ItemCode");
            General.Load_Combo1(cmbPartName, "select Distinct (ItemName) from EnquiryItem order by ItemName");
            General.Load_Combo(cmbUOM, "select MeasureCode,MeasureName from Measurement order by MeasureName");
            cmbUOM.SelectedValue = 8;
            //General.Load_Combo(cmbUOM, "select MeasureCode,MeasureName from Measurement order by MeasureName");
            General.Load_Combo(cmbPartType, "select * from PartType Order By PartType");
            General.Load_Combo(cmbRMSpecification, "select ItemId,ItemCode from Item where  CategoryCode in (Select CategoryCode from Category Where CategoryName like 'Raw Material%') order by ItemCode");
            General.Load_Combo(cmbPartForm, "select Id,PShape from PartShape Order By PShape");
            cmbDrawingNo.SelectedValue = 0;
            txtPartEnvelope_L.Text = "0.000";
            txtPartEnvelope_W.Text = "0.000";
            txtPartEnvelope_T.Text = "0.000";
            txtThickness.Text = "0.000";
            cmbCompRefCode.Text = "";
            txtDrawingRevNo.Text = "";
            txtPartRevNo.Text = "";
            cmbUOM.Text = "";
            


            cmbdrawingUnit.Text = "Inch";
            if (Variabl.gGridAddOrUpdate == true)
            {
                btnAdd.Text = "&Add";
                txtPartEnvelope_L.Text = "0.000";
                txtPartEnvelope_W.Text = "0.000";
                txtPartEnvelope_T.Text = "0.000";
                txtThickness.Text = "0.000";
                cmbCompRefCode.Text = "";
                txtDrawingRevNo.Text = "";
                txtPartRevNo.Text = "";
                //btnFeasibility.Enabled = false;

            }
            else
            {
                DataTable Table;
                Table = General.Get_DBRec_Details("Select * from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gGridRowItemId + " and SlNo = " + Variabl.gGridSlNo + " ");
                btnAdd.Text = "&Update";

                btnFeasibility.Enabled = true;
                //rdbExistingAssy.Checked = true;
                //cmbDrawingNo.SelectedValue = Variabl.gGridRowItemId;

                if (Convert.ToString(Table.Rows[0]["ItemType"]) == "1")
                    rdbExistingAssy.Checked = true;
                else if (Convert.ToString(Table.Rows[0]["ItemType"]) == "2")
                    rdbNewAssy.Checked = true;
                else if (Convert.ToString(Table.Rows[0]["ItemType"]) == "3")
                    rdbExistingComp.Checked = true;
                else if (Convert.ToString(Table.Rows[0]["ItemType"]) == "4")
                    rdbNewComp.Checked = true;

                txtDrawingRevNo.Text = General.Retrieve_Name("select DrawingRevNo from EnquiryItem where ItemId = " + Variabl.gGridRowItemId + " ");

                //txtPLRevNo.Text = General.Retrieve_Name("select PartlistRevNo from EnquiryItem where ItemId = " + Variabl.gGridRowItemId + " ");
                //txtDLRevNo.Text = General.Retrieve_Name("select DatasheetRevNo from EnquiryItem where ItemId = " + Variabl.gGridRowItemId + " ");
                //txtDModelRevNo.Text = General.Retrieve_Name("select 3DmodelRevNo from EnquiryItem where ItemId = " + Variabl.gGridRowItemId + " ");
                //txtOEMRevNo.Text = General.Retrieve_Name("select OEMdrawingRevNo from EnquiryItem where ItemId = " + Variabl.gGridRowItemId + " ");

                txtPartRevNo.Text = General.Retrieve_Name("select PartRevisionNo from EnquiryItem where ItemId = " + Variabl.gGridRowItemId + " ");
                txtRevisionNotes.Text = General.Retrieve_Name("select RevisionNotes from EnquiryItem where ItemId = " + Variabl.gGridRowItemId + " ");
                txtRevisionSheetNo.Text = General.Retrieve_Name("select RevisionSheetNo from EnquiryItem where ItemId = " + Variabl.gGridRowItemId + " ");
                txtYearlyQty.Text = Variabl.gYearlyQty.ToString();
                txtBatchSize.Text = Variabl.gBatchQty.ToString();
                //if (Variabl.gSalesEnquiryAssyId > 0)
                //    txtUtilityQty.Text = General.Retrieve_Double("Select UtilQty from EnquirySalesAssemblyDef Where ItemId = " + Variabl.gGridRowItemId + " and AssmblyId = " + Variabl.gSalesEnquiryAssyId + " and Custid = " + Variabl.gSalesEnquiryCustId).ToString();
                cmbPartType.Text = General.Retrieve_Name("Select PartType from PartType where Id = " + Table.Rows[0]["PartType"] + " ");
                // cmbPartType.SelectedIndex = cmbPartType.FindStringExact(Variabl.gPartType);
                cmbPartForm.Text = General.Retrieve_Name("select PShape from PartShape where Id = " + Table.Rows[0]["PartFormId"] + " ");
                PartEnvolopeLblChange();
                cmbPartNo.SelectedValue = Variabl.gGridRowItemId;
                cmbPartName.Text = General.Retrieve_Name("select ItemName from EnquiryItem where ItemId = " + Variabl.gGridRowItemId + " ");
                cmbUOM.Text = General.Retrieve_Name("select MeasureUnit from EnquiryItem where ItemId = " + Variabl.gGridRowItemId + " ");
                cmbdrawingUnit.Text = General.Retrieve_Name("select DrawingUnit from EnquiryItem where ItemId = " + Variabl.gGridRowItemId + " ");
                cmbRMSpecification.Text = Convert.ToString(Table.Rows[0]["RMSpec"]);
                cmbDrawingNo.Text = General.Retrieve_Name("select DrawingNo from EnquiryItem where ItemId = " + Variabl.gGridRowItemId + " ");

                txtPartEnvelope_L.Text = Convert.ToString(Table.Rows[0]["PartEnvelope_L"]);
                txtPartEnvelope_W.Text = Convert.ToString(Table.Rows[0]["PartEnvelope_W"]);
                txtPartEnvelope_T.Text = Convert.ToString(Table.Rows[0]["PartEnvelope_T"]);

                txtFirstYearForecast.Text = Convert.ToString(Table.Rows[0]["FirstYearForecast"]);
                txtSecondYearForecast.Text = Convert.ToString(Table.Rows[0]["SecondYearForecast"]);
                txtThirdYearForecast.Text = Convert.ToString(Table.Rows[0]["ThirdYearForecast"]);

                if (Convert.ToBoolean(Table.Rows[0]["Feasibility"]) == true)
                    chkFeasibility.Checked = true;



                if (General.Retrieve_Boolean("select OneOff from EnquiryItem where ItemId = " + Variabl.gGridRowItemId + " ") == true)
                    chkOneOff.Checked = true;


            }

            if (Variabl.gSalesEnquiryAssyId > 0)
            {
                label11.Visible = true;
                txtUtilityQty.Visible = true;
                txtUtilityQty.Text = General.Retrieve_Double("Select UtilQty from EnquirySalesSub Where ItemId = " + Variabl.gSalesEnquiryAssyId + " and EnquiryId = " + Variabl.gSalesEnquiryId).ToString();
                txtYearlyQty.Text = General.Retrieve_Double("Select YearlyQty from EnquirySalesSub Where ItemId = " + Variabl.gSalesEnquiryAssyId + " and EnquiryId = " + Variabl.gSalesEnquiryId).ToString();
                txtBatchSize.Text = General.Retrieve_Double("Select BatchSize from EnquirySalesSub Where ItemId = " + Variabl.gSalesEnquiryAssyId + " and EnquiryId = " + Variabl.gSalesEnquiryId).ToString();
                txtYearlyQty.Enabled = false;
                txtBatchSize.Enabled = false;
            }

        }
        private bool ItemDrawingNoValidation( )
        {
            if ((General.Chk_Rec_Exist("Select * from EnquiryItem Where ItemCode = '" + cmbPartNo.Text + "'") == true))
            {
                MessageBox.Show("Part No already exists! Item Not created!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                 return false;
            }
            else
            {
                   DialogResult res = MessageBox.Show("Part No does not exist. Do you want to create?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        if (General.Chk_Rec_Exist("Select * from EnquiryItem Where ItemCode = '" + cmbPartNo.Text + "'") == true & (rdbNewAssy.Checked == true | rdbNewComp.Checked == true))
                        {
                            res = MessageBox.Show("Drawing No does exist. Do you want to create?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            if (res == DialogResult.Yes)
                            {
                                return true;
                            }
                            else
                            {
                                return  false;
                            }
                        }
                        else
                        {
                            return true;
                        }
                    }
                    else
                    {
                        return false;
                    }
                
               
            }
                 

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            clsVItem objVItem = new clsVItem();
            if (IsValid() == true)
            {
                if (btnAdd.Text == "&Add")
                {
                   
                   if(ItemDrawingNoValidation() == true)
                     {
                        //DialogResult res = MessageBox.Show("Drawing No does exist. Do you want to create?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        //if (res == DialogResult.Yes)
                        
                            //if ((General.Chk_Rec_Exist("Select * from EnquiryItem Where ItemCode = '" + cmbPartNo.Text + "'") == true))
                            //{
                            //    MessageBox.Show("Part No already exists! Item Not created!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            //    return;
                            //}

                            frmSalesEnquiryGridMoreDetails objSalesEnquiryGridMoreDetails = new frmSalesEnquiryGridMoreDetails();
                            objVItem.ItemId = Convert.ToInt32(General.Get_New_Id("EnquiryItem", "ItemId"));
                            objVItem.ItemCode = cmbPartNo.Text;
                            objVItem.DrawingNo = cmbDrawingNo.Text;
                            objVItem.DrawingRevNo = txtDrawingRevNo.Text;

                            //objVItem.PLRevNo = txtPLRevNo.Text.Trim();
                            //objVItem.DLRevNo = txtDLRevNo.Text.Trim();
                            //objVItem.DModelRevNo = txtDModelRevNo.Text.Trim();
                            //objVItem.OEMRevNo = txtOEMRevNo.Text.Trim();

                            objVItem.PartRevNo = txtPartRevNo.Text;
                            objVItem.RevisionNotes = txtRevisionNotes.Text;
                            objVItem.RevisionSheetNo = txtRevisionSheetNo.Text;
                            objVItem.CompRefCode = cmbCompRefCode.SelectedText;
                            objVItem.HSNCode = ""; //txtHSNCode.Text.Trim()
                            // objVItem.DrawingNo = cmbPartType.Text
                            //objVItem.DrawingRevNo = txtDrawRevNo.Text.Trim()
                            //objVItem.DrawingNo = txtDrawingNo.Text.Trim()
                            //objVItem.CADModelNo = txtCADNo.Text.Trim()
                            //objVItem.CADModelDate = dtpCADDate.Value
                            objVItem.PartTypeId = Convert.ToInt32(cmbPartType.SelectedValue);
                            objVItem.PartShapeId = Convert.ToInt32(cmbPartForm.SelectedValue);

                            if (cmbdrawingUnit.SelectedIndex == -1)
                                objVItem.DrawingUnit = "NA";
                            else
                                objVItem.DrawingUnit = cmbdrawingUnit.Text;


                            if (rdbExistingAssy.Checked == true || rdbNewAssy.Checked == true)
                            {
                                objVItem.Category = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName ='Assembly'");
                            }
                            else
                            {
                                objVItem.Category = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'Component'");
                            }

                            objVItem.ItemName = cmbPartName.Text.Trim().ToString();

                            if (cmbUOM.SelectedIndex == -1)
                            {
                                objVItem.Unit = "";
                            }
                            else
                            {
                                objVItem.Unit = cmbUOM.Text.ToString();
                            }
                            objVItem.UnitRate = 0;
                            objVItem.NoCompRefNo = false;
                            objVItem.ComponentRef = "";
                            objVItem.IsBOM = false;
                            objVItem.IsActive = true;
                            objVItem.RawMaterialId = Convert.ToInt32(cmbRMSpecification.SelectedValue);
                            objVItem.RawMaterialShape = cmbPartForm.Text;
                            objVItem.RawMaterialSize_L = Convert.ToDouble(txtPartEnvelope_L.Text);
                            objVItem.RawMaterialSize_W = Convert.ToDouble(txtPartEnvelope_W.Text);
                            objVItem.RawMaterialSize_T = Convert.ToDouble(txtPartEnvelope_T.Text);
                            objVItem.CustId = Variabl.gSalesEnquiryCustId;

                            if (chkOneOff.Checked == true)
                                objVItem.OneOff = true;
                            else
                                objVItem.OneOff = false;

                            if (chkOneTimeOrder.Checked == true)
                                objVItem.OneTimeOrder = true;
                            else
                                objVItem.OneTimeOrder = false;

                            if (rdbCustomerPart.Checked == true)
                                objVItem.CustOrStandardPart = 0;
                            else if (rdbStandardPart.Checked == true)
                                objVItem.CustOrStandardPart = 1;


                            objVItem.CompanyId = Variabl.gCompanyId;


                            // LoadDefaults();

                            if (objSalesEnquiryGridDetails.SavePartMaster(objVItem) == true) // && objSalesEnquiryGridDetails.UpdateMainTable(objVItem) == true)
                            {
                                // int PartFormId = General.Retrieve_Id("Select Id from PartShape where PShape = 'Cuboid' ");
                                //// frmSalesEnquiryGridMoreDetails objVSalesEnquiryGridMoreDetails = new frmSalesEnquiryGridMoreDetails();
                                // if (cmbPartType.SelectedValue = 1 &&   cmbPartForm.SelectedValue = PartFormId)
                                // {
                                //     int RMTypeValue = General.Retrieve_Id("Select * from Rm_Type where PartShape_Id = " + cmbPartForm.SelectedValue + " Order by PartShape_Id");


                                //     //General.Load_ComboBox_DispNValue("Select RM_Type from Rm_Type where PartShape_Id = " & cmbPartForm.SelectedValue &
                                //     // "  Order by PartShape_Id", objSalesEnquiryGridMoreDetails.cmbRMType, "RM_Type", "Id")
                                // }

                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            }
                            else
                            {
                                MessageBox.Show(Form.ActiveForm, "Information Not Saved. Please try again!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            }

                        

                    }
                    else if (rdbExistingAssy.Checked == true | rdbExistingComp.Checked == true)
                    //else if ( rdbExistingComp.Checked == true)
                    {
                        if (General.Chk_Rec_Exist("Select * from EnquiryItem Where ItemCode='" + cmbPartNo.Text + "'") == false)
                        {
                            //clsVItem objVItem = new clsVItem();
                            DataTable Table = General.Get_DBRec_Details("Select * from Item Where ItemCode='" + cmbPartNo.Text + "'");
                            objVItem.ItemId = Convert.ToInt32(General.Get_New_Id("EnquiryItem", "ItemId"));
                            objVItem.MainItemId = Convert.ToInt32(Table.Rows[0]["ItemId"]);
                            objVItem.ItemCode = Table.Rows[0]["ItemCode"].ToString();

                            objVItem.ItemName = Table.Rows[0]["ItemName"].ToString();
                            objVItem.Category = Convert.ToInt32(Table.Rows[0]["CategoryCode"].ToString());
                            objVItem.Unit = Table.Rows[0]["MeasureUnit"].ToString();
                            objVItem.RackNo = Table.Rows[0]["RackNo"].ToString();
                            objVItem.ROL = Convert.ToInt32(Table.Rows[0]["ROL"].ToString());
                            objVItem.UnitRate = Convert.ToDecimal(Table.Rows[0]["Rate"].ToString());
                            objVItem.AltUnit = Table.Rows[0]["AltMeasureUnit"].ToString();
                            objVItem.IsActive = Convert.ToBoolean(Table.Rows[0]["Hide"].ToString());
                            objVItem.HSNCode = Table.Rows[0]["HSNCode"].ToString();
                            objVItem.DrawingNo = Table.Rows[0]["DrawingNo"].ToString();
                            objVItem.DrawingRevNo = Table.Rows[0]["DrawingRevNo"].ToString();

                            objVItem.PLRevNo = Table.Rows[0]["PartlistRevNo"].ToString();
                            objVItem.DLRevNo = Table.Rows[0]["DatasheetRevNo"].ToString();
                            objVItem.DModelRevNo = Table.Rows[0]["3DmodelRevNo"].ToString();
                            objVItem.OEMRevNo = Table.Rows[0]["OEMdrawingRevNo"].ToString();


                            objVItem.CADModelNo = Table.Rows[0]["CADModelNo"].ToString();
                            if (Table.Rows[0]["CADModelDate"].ToString() != "")
                                objVItem.CADModelDate = Convert.ToDateTime(Table.Rows[0]["CADModelDate"].ToString());
                            objVItem.PartNo = Table.Rows[0]["PartNo"].ToString();
                            objVItem.NoCompRefNo = Convert.ToBoolean(Table.Rows[0]["NoCompRefNo"].ToString());
                            objVItem.CompRefCode = cmbCompRefCode.SelectedText;
                            objVItem.RawMaterialId = Convert.ToInt32(Table.Rows[0]["RawMaterialId"].ToString());

                            objVItem.RawMaterialShape = Table.Rows[0]["RawMaterialShape"].ToString();
                            objVItem.RawMaterialSize_L = Convert.ToDouble(Table.Rows[0]["RawMaterialSize_L"].ToString());
                            objVItem.RawMaterialSize_W = Convert.ToDouble(Table.Rows[0]["RawMaterialSize_W"].ToString());
                            objVItem.RawMaterialSize_T = Convert.ToDouble(Table.Rows[0]["RawMaterialSize_T"].ToString());
                            objVItem.SpecialProcessIds = Table.Rows[0]["SpecialProcessIds"].ToString();
                            objVItem.RmRate = Convert.ToDecimal(Table.Rows[0]["RmRate"].ToString());
                            objVItem.SGST = Convert.ToDecimal(Table.Rows[0]["SGST"].ToString());
                            objVItem.CGST = Convert.ToDecimal(Table.Rows[0]["CGST"].ToString());
                            objVItem.IGST = Convert.ToDecimal(Table.Rows[0]["IGST"].ToString());
                            objVItem.IsBOM = Convert.ToBoolean(Table.Rows[0]["BOM"].ToString());

                            objVItem.RmWeight = Convert.ToDouble(Table.Rows[0]["RmWeight"].ToString());
                            objVItem.BasicCustomsDuty = Convert.ToDecimal(Table.Rows[0]["BasicCustomsDuty"].ToString());
                            objVItem.Cess = Convert.ToDecimal(Table.Rows[0]["Cess"].ToString());
                            objVItem.LogisticFactor = Convert.ToDecimal(Table.Rows[0]["LogisticFactor"].ToString());
                            objVItem.DrawingUnit = Table.Rows[0]["DrawingUnit"].ToString();
                            objVItem.ConsumableSelfLife = Convert.ToDouble(Table.Rows[0]["ConsumableSelfLife"].ToString());
                            objVItem.UnitConvert = Convert.ToDouble(Table.Rows[0]["UnitConvert"].ToString());
                            objVItem.Density = Convert.ToDouble(Table.Rows[0]["Density"].ToString());

                            objVItem.PurchaseUnit = Table.Rows[0]["PurchaseUnit"].ToString();
                            objVItem.ItemCode2 = Table.Rows[0]["ItemCode2"].ToString();
                            objVItem.OneOff = Convert.ToBoolean(Table.Rows[0]["OneOff"].ToString());
                            if (rdbCustomerPart.Checked == true)
                                objVItem.CustOrStandardPart = 0;
                            else if (rdbStandardPart.Checked == true)
                                objVItem.CustOrStandardPart = 1;



                            objVItem.CompanyId = Variabl.gCompanyId;


                            if (objSalesEnquiryGridDetails.SavePartFromItemToEnquiryItem(objVItem) == true) // && objSalesEnquiryGridDetails.UpdateMainTable(objVItem) == true)
                            {

                                //MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            }
                            else
                            {
                                //MessageBox.Show(Form.ActiveForm, "Information Not Saved. Please try again!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            }


                            //objSalesEnquiryGridDetails.SavePartFromItemToEnquiryItem(General.Retrieve_Id("Select ItemId from Item Where ItemCode='" + cmbPartNo.Text + "'"));
                        }

                    }

                    if (Variabl.gSalesEnquiryAssyId > 0)
                    {
                        int SlNo = 0;
                        SlNo = General.Retrieve_Id("Select Max(SlNo) from EnquirySalesAssemblyDef Where AssmblyId =" + Variabl.gSalesEnquiryAssyId + " and CustId = " + Variabl.gSalesEnquiryCustId);
                        SlNo = SlNo + 1;
                        General.Insert_Update_Delete("INSERT INTO EnquirySalesAssemblyDef (AssmblyId,ItemId,UtilQty,SlNo,CustId) VALUES " +
                            " (" + Variabl.gSalesEnquiryAssyId + "," + objVItem.ItemId + "," + txtUtilityQty.Text + "," + SlNo + "," + Variabl.gSalesEnquiryCustId + ")");

                    }
                }// end of btnAdd="&Add"




                else if (btnAdd.Text == "&Update")
                {
                    //if (chkFeasibility.Checked == true)
                    //{
                    //    DialogResult res1 = MessageBox.Show("Enquiry Feasibility success!!!!!!. Do you want to continue?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    //}
                    //else
                    //{
                    //   DialogResult res3 = MessageBox.Show("Enquiry Feasibility Failure!!!!!!. Do you want to continue?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);      
                    //}
                        
                    DialogResult res = MessageBox.Show("This will make changes to Part No as well. Do you want to continue?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                      if (res == DialogResult.Yes)
                        {
                                //clsVItem objVItem = new clsVItem();

                                objVItem.ItemId = Variabl.gGridRowItemId; // General.Get_New_Id("EnquiryItem", "ItemId")
                                objVItem.ItemCode = cmbPartNo.Text;
                                objVItem.DrawingNo = cmbDrawingNo.Text;
                                objVItem.DrawingRevNo = txtDrawingRevNo.Text;

                                //objVItem.PLRevNo = txtPLRevNo.Text.Trim();
                                //objVItem.DLRevNo = txtDLRevNo.Text.Trim();
                                //objVItem.DModelRevNo = txtDModelRevNo.Text.Trim();
                                //objVItem.OEMRevNo = txtOEMRevNo.Text.Trim();


                                objVItem.PartRevNo = txtPartRevNo.Text;
                                objVItem.RevisionNotes = txtRevisionNotes.Text;
                                objVItem.RevisionSheetNo = txtRevisionSheetNo.Text;
                                objVItem.HSNCode = ""; //txtHSNCode.Text.Trim()
                                objVItem.PartTypeId = Convert.ToInt32(cmbPartType.SelectedValue);
                                objVItem.PartShapeId = Convert.ToInt32(cmbPartForm.SelectedValue);


                                if (cmbdrawingUnit.SelectedIndex == -1)
                                    objVItem.DrawingUnit = "Inch";
                                else
                                    objVItem.DrawingUnit = cmbdrawingUnit.Text;

                                //objVItem.DrawingRevNo = txtDrawRevNo.Text.Trim()
                                //objVItem.DrawingNo = txtDrawingNo.Text.Trim()
                                //objVItem.CADModelNo = txtCADNo.Text.Trim()
                                //objVItem.CADModelDate = dtpCADDate.Value

                                if (rdbExistingAssy.Checked == true || rdbNewAssy.Checked == true)
                                {
                                    objVItem.Category = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName ='Assembly'");
                                }
                                else
                                {
                                    objVItem.Category = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName like '%Component%'");
                                }

                                objVItem.ItemName = cmbPartName.Text.Trim().ToString();

                                if (cmbUOM.SelectedIndex == -1)
                                {
                                    objVItem.Unit = "";
                                }
                                else
                                {
                                    objVItem.Unit = cmbUOM.Text.ToString();
                                }
                                objVItem.UnitRate = 0;
                                if (Convert.ToInt32(cmbCompRefCode.SelectedValue) > 0)
                                {
                                    objVItem.NoCompRefNo = false;
                                    objVItem.ComponentRef = cmbCompRefCode.SelectedText;
                                }
                                else
                                {
                                    objVItem.NoCompRefNo = true;
                                    objVItem.ComponentRef = "";
                                }

                                objVItem.IsBOM = false;
                                objVItem.IsActive = true;
                                objVItem.RawMaterialId = Convert.ToInt32(cmbRMSpecification.SelectedValue);
                                objVItem.RawMaterialShape = cmbPartForm.Text;
                                objVItem.RawMaterialSize_L = Convert.ToDouble(txtPartEnvelope_L.Text);
                                objVItem.RawMaterialSize_W = Convert.ToDouble(txtPartEnvelope_W.Text);
                                objVItem.RawMaterialSize_T = Convert.ToDouble(txtPartEnvelope_T.Text);
                                if (chkOneOff.Checked == true)
                                    objVItem.OneOff = true;
                                else
                                    objVItem.OneOff = false;

                                objVItem.CompanyId = Variabl.gCompanyId;

                                if (objSalesEnquiryGridDetails.UpdatePartMaster(objVItem) == true)
                                {

                                    MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                }
                                else
                                {
                                    MessageBox.Show(Form.ActiveForm, "Information Not Updated. Please try again!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                }

                            }

                        } //end of btnAdd.Text == "&Update"


                        //Send Data to Main Formn
                        if (!string.IsNullOrEmpty(cmbPartNo.Text))
                        {
                            ItemId = General.Retrieve_Id("Select ItemId from EnquiryItem where ItemCode ='" + cmbPartNo.Text + "'");
                            YearlyQty = Convert.ToDouble(txtYearlyQty.Text);
                            BatchQty = Convert.ToDouble(txtBatchSize.Text);
                            PartType = cmbPartType.SelectedValue == null ? "0" : cmbPartType.SelectedValue.ToString();
                            PartForm = cmbPartForm.SelectedValue == null ? "0" : cmbPartForm.SelectedValue.ToString();
                            L = txtPartEnvelope_L.Text;
                            W = txtPartEnvelope_W.Text;
                            T = txtPartEnvelope_T.Text;
                            RMSpec = cmbRMSpecification.Text;
                            Feasibility = (chkFeasibility.Checked == true) ? true : false;
                            UOM = cmbUOM.Text;
                            FirstYearForeCast = Convert.ToDouble(txtFirstYearForecast.Text);
                            SecondYearForeCast = Convert.ToDouble(txtSecondYearForecast.Text);
                            ThirdYearForeCast = Convert.ToDouble(txtThirdYearForecast.Text);
                            UtilQty = Convert.ToDouble(txtUtilityQty.Text);

                            if (rdbExistingAssy.Checked == true)
                                ItemType = 1;
                            else if (rdbNewAssy.Checked == true)
                                ItemType = 2;
                            else if (rdbExistingComp.Checked == true)
                                ItemType = 3;
                            else if (rdbNewComp.Checked == true)
                                ItemType = 4;

                            //Else
                            //    ItemId = 0
                        }
                this.Close();
            }







                }
      
            
        

        private bool IsValid()
        {
            if (string.IsNullOrEmpty(cmbDrawingNo.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Drawing Number", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (string.IsNullOrEmpty(cmbPartNo.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Part Number.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (string.IsNullOrEmpty(cmbPartName.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Part Name.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (string.IsNullOrEmpty(cmbUOM.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter UOM.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (string.IsNullOrEmpty(cmbPartType.Text) & (rdbNewComp.Checked == true | rdbExistingComp.Checked == true))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Part Type", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (string.IsNullOrEmpty(cmbPartForm.Text) & (rdbNewComp.Checked == true | rdbExistingComp.Checked == true))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Part Form.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (string.IsNullOrEmpty(cmbRMSpecification.Text) & (rdbNewComp.Checked == true | rdbExistingComp.Checked == true) & cmbPartType.Text != "Bought Out")
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter RM Specification.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (Convert.ToDouble(txtYearlyQty.Text) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Yearly Qty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (Convert.ToDouble(txtFirstYearForecast.Text) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter First year qty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (Convert.ToDouble(txtBatchSize.Text) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Mfg Batch Size", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            //else if ((Convert.ToDouble(txtSecondYearForecast.Text) == 0) & (chkOneOff.Checked == false & chkOneTimeOrder.Checked == false & cmbPartType.Text != "Bought Out"))
            //{

            //    MessageBox.Show(Form.ActiveForm, "Please Enter Second year qty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    return false;


            //}

            //else if ((Convert.ToDouble(txtThirdYearForecast.Text) == 0) & (chkOneOff.Checked == false & chkOneTimeOrder.Checked == false & cmbPartType.Text != "Bought Out"))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please Enter Third year qty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    return false;
            //}


            else if (Convert.ToDouble(txtYearlyQty.Text) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Batch Size.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
           

            else
            {
                return true;
            }


        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Do you want to close this form?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {
                ItemId = 0;
                General.CloseForm(this);
            }
        }

        private void cmbPartType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbPartType.SelectedIndex > -1)
            {
                if (Convert.ToInt16(cmbPartType.SelectedValue) == 1 | Convert.ToInt16(cmbPartType.SelectedValue) == 4)
                    General.Load_Combo(cmbPartForm, "Select * from PartShape where PartTypeId = 1 Order by PShape");
                else
                    General.Load_Combo(cmbPartForm, "Select * from PartShape where PartTypeId = " + cmbPartType.SelectedValue + " Order by PShape");
            }



        }

        private void cmbDrawingNo_Click(object sender, EventArgs e)
        {
            if (rdbExistingAssy.Checked == false && rdbExistingComp.Checked == false && rdbNewAssy.Checked == false && rdbNewComp.Checked == false)
            //if ( rdbExistingComp.Checked == false &&  rdbNewComp.Checked == false)
            {
                MessageBox.Show(Form.ActiveForm, "Please select type of meterial in order to proceed", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                GroupBox1.Focus();
                return;
            }
        }

        private void rdbExistingAssy_CheckedChanged(object sender, EventArgs e)
        {
            LoadDefaults();
            Change_Controls();
            if (rdbExistingAssy.Checked == true)
            {
                General.Load_Combo(cmbDrawingNo, "select ItemId,DrawingNo from Item Where DrawingNo<>'' and CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Assembly%') order by DrawingNo");
                General.Load_Combo(cmbPartNo, "select ItemId,ItemCode from Item Where CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Assembly%') order by ItemCode");
                General.Load_Combo1(cmbPartName, "select Distinct (ItemName) from Item Where CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Assembly%') order by ItemName");
                General.Load_Combo(cmbCompRefCode, "select ItemId,CompRefCode from ItemSub Where ClassId=1 and NameId=" + Variabl.gSalesEnquiryCustId + " and ItemId in (Select ItemId from Item Where CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Assembly%'))  order by CompRefCode");
                Enable_Disable_Controls(false);
                cmbCompRefCode.Visible = true;
                label15.Visible = true;
                grpMain.Enabled = true;
            }
            else
            {
                Enable_Disable_Controls(true);
                cmbCompRefCode.Visible = false;
                label15.Visible = false;
            }

        }

        private void Change_Controls()
        {
            if (rdbExistingAssy.Checked == true || rdbExistingComp.Checked == true)
            {
                cmbDrawingNo.DropDownStyle = ComboBoxStyle.DropDownList;
                txtDrawingRevNo.ReadOnly = true;
                txtPartRevNo.ReadOnly = true;
                cmbPartType.Enabled = false;
                cmbPartForm.Enabled = false;
                cmbRMSpecification.Enabled = false;
                txtPartEnvelope_L.ReadOnly = true;
                txtPartEnvelope_W.ReadOnly = true;
                txtPartEnvelope_T.ReadOnly = true;
                cmbdrawingUnit.Enabled = false;
             

            }
            else
            {
                cmbDrawingNo.DropDownStyle = ComboBoxStyle.Simple;
                txtDrawingRevNo.ReadOnly = false;
                txtPartRevNo.ReadOnly = false;
                cmbPartType.Enabled = true;
                cmbPartForm.Enabled = true;
                cmbRMSpecification.Enabled = true;
                txtPartEnvelope_L.ReadOnly = false;
                txtPartEnvelope_W.ReadOnly = false;
                txtPartEnvelope_T.ReadOnly = false;
                cmbdrawingUnit.Enabled = true;
            }
            //cmbDrawingNo.Enabled = true;
            //Enable_Disable_Controls(true);
        }


        private void Enable_Disable_Controls(bool TrueOrFalse)
        {
            //cmbPartNo.Enabled = TrueOrFalse;
            cmbPartName.Enabled = TrueOrFalse;
            //cmbPartType.Enabled = TrueOrFalse;
            //cmbPartForm.Enabled = TrueOrFalse;
            cmbUOM.Enabled = TrueOrFalse;
            //cmbRMSpecification.Enabled = TrueOrFalse;
            //txtBatchSize.Enabled = TrueOrFalse;
            //txtYearlyQty.Enabled = TrueOrFalse;
            //GroupBox1.Enabled = TrueOrFalse;
            //chkFeasibility.Enabled = TrueOrFalse;
        }


        private void rdbNewAssy_CheckedChanged(object sender, EventArgs e)
        {
            LoadDefaults();
            Change_Controls();
            if(rdbNewAssy.Checked == true)
            {
                grpMain.Enabled = true;
            }
           
        }

        private void rdbExistingComp_CheckedChanged(object sender, EventArgs e)
        {
            LoadDefaults();
            Change_Controls();
            if (rdbExistingComp.Checked == true & Variabl.gGridAddOrUpdate == true)
            {


                General.Load_Combo(cmbDrawingNo, "select ItemId,DrawingNo from Item Where DrawingNo<>'' and  CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Component%') order by DrawingNo");
                General.Load_Combo(cmbPartNo, "select ItemId,ItemCode from Item Where CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Component%') order by ItemCode");
                General.Load_Combo1(cmbPartName, "select Distinct (ItemName) from Item Where CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Component%') order by ItemName");

                //General.Load_Combo(cmbDrawingNo, "select ItemId,DrawingNo from EnquiryItem Where DrawingNo<>'' and  CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Component%') order by DrawingNo");
                //General.Load_Combo(cmbPartNo, "select ItemId,ItemCode from EnquiryItem Where CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Component%') order by ItemCode");
                //General.Load_Combo1(cmbPartName, "select Distinct (ItemName) from EnquiryItem Where CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Component%') order by ItemName");
                //General.Load_Combo(cmbCompRefCode, "select ItemId,CompRefCode from ItemSub Where ClassId=1 and NameId=" + Variabl.gSalesEnquiryCustId + " and ItemId in (Select ItemId from Item Where CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Component%'))  order by CompRefCode");
                Enable_Disable_Controls(false);
                groupBox3.Visible = true;
                cmbCompRefCode.Visible = true;
                label15.Visible = true;
                cmbDrawingNo.SelectedValue = 0;
                grpMain.Enabled = true;
            }
            else
            {
                Enable_Disable_Controls(true);
                groupBox3.Visible = false;
                cmbCompRefCode.Visible = false;
                label15.Visible = false;
                grpMain.Enabled = true;
            }

        }

        private void rdbNewComp_CheckedChanged(object sender, EventArgs e)
        {
            LoadDefaults();
            Change_Controls();
            if(rdbNewComp.Checked == true)
            {
                grpMain.Enabled = true;
            }
        }

        public int n;
        //private void cmbDrawingNo_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    //if (cmbDrawingNo.Text != null  && cmbDrawingNo.SelectedIndex > -1 && cmbDrawingNo.Text != "System.Data.DataRowView")
        //    if (!string.IsNullOrEmpty(cmbDrawingNo.Text) && cmbDrawingNo.SelectedIndex > -1 && cmbDrawingNo.Text != "System.Data.DataRowView")
        //    {

        //        DataTable Table = General.Get_DBRec_Details("Select * from EnquiryItem Where DrawingNo = '" + cmbDrawingNo.Text + "'");
        //        cmbPartNo.SelectedValue = Table.Rows[0]["ItemId"];
        //        cmbPartName.Text = Table.Rows[0]["ItemName"].ToString();
        //        cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();
        //        // cmbPartForm.Text = Table.Rows(0)("RawMaterialShape").ToString()
        //        cmbRMSpecification.SelectedValue = Table.Rows[0]["RawMaterialId"];
        //        txtPartEnvelope_L.Text = Table.Rows[0]["RawMaterialSize_L"].ToString();
        //        txtPartEnvelope_W.Text = Table.Rows[0]["RawMaterialSize_W"].ToString();
        //        txtPartEnvelope_T.Text = Table.Rows[0]["RawMaterialSize_T"].ToString();
        //    }

        //}



        private void cmbPartForm_SelectionChangeCommitted(object sender, EventArgs e)
        {
            PartEnvolopeLblChange();
            //// Dim objSalesEnquiryGridMoreDetails As New frmSalesEnquiryGridMoreDetails()
            //int PartTypeId1 = 0;
            //int PartFormId1 = 0;
            //int PartTypeId2 = 0;
            //int PartFormId2 = 0;

            //PartTypeId1 = General.Retrieve_Id("Select Id from PartType where PartType = 'Machined' ");

            //PartFormId1 = General.Retrieve_Id("Select Id from PartShape where PShape = 'Cuboid' ");

            //PartTypeId2 = General.Retrieve_Id("Select Id from PartType where PartType = 'Bought Out' ");

            //PartFormId2 = General.Retrieve_Id("Select Id from PartShape where PShape = 'Cylinder' ");




            //// If cmbPartType.SelectedValue = PartTypeId1 Then

            //if ((Convert.ToInt32(cmbPartType.SelectedValue) == PartTypeId1) && (Convert.ToInt32(cmbPartForm.SelectedValue) == PartFormId1))
            //{
            //    lblLength.Text = "Length";
            //    lblWidth.Text = "Width";
            //    lblThickness.Text = "Thickness";
            //    txtPartEnvelope_T.Enabled = true;
            //    GroupBox1.Enabled = true;


            //    //General.Load_ComboBox_DispNValue("Select RM_Type from Rm_Type where PartShape_Id = " & cmbPartForm.SelectedValue & "  Order by PartShape_Id", objSalesEnquiryGridMoreDetails.cmbRMType, "RM_Type", "Id")



            //}
            //else if ((Convert.ToInt32(cmbPartType.SelectedValue) == General.Retrieve_Id("Select Id from PartType where PartType = 'Machined' "))
            // && (Convert.ToInt32(cmbPartForm.SelectedValue) == General.Retrieve_Id("Select Id from PartShape where PShape = 'Rectangle' ")))
            //{
            //    lblLength.Text = "Length";
            //    lblWidth.Text = "Width";
            //    lblThickness.Text = "Thickness";
            //    txtPartEnvelope_T.Enabled = true;
            //    GroupBox1.Enabled = true;
            //}
            //else if ((Convert.ToInt32(cmbPartType.SelectedValue) == PartTypeId1) && (Convert.ToInt32(cmbPartForm.SelectedValue) == PartFormId2))
            //{
            //    lblLength.Text = "Length";
            //    lblWidth.Text = "OD";
            //    txtPartEnvelope_T.Text = "0";
            //    txtPartEnvelope_T.Enabled = false;
            //    GroupBox1.Enabled = true;

            //}
            //else if ((Convert.ToInt32(cmbPartType.SelectedValue) == General.Retrieve_Id("Select Id from PartType where PartType = 'Machined' "))
            //    && (Convert.ToInt32(cmbPartForm.SelectedValue) == General.Retrieve_Id("Select Id from PartShape where PShape = 'Tube' ")))
            //{
            //    lblLength.Text = "Length";
            //    lblWidth.Text = "OD";
            //    txtPartEnvelope_T.Text = "0";
            //    txtPartEnvelope_T.Enabled = false;
            //    GroupBox1.Enabled = true;
            //}

            //else if (Convert.ToInt32(cmbPartType.SelectedValue) == PartTypeId2)
            //{
            //    txtPartEnvelope_L.Text = "0";
            //    txtPartEnvelope_W.Text = "0";
            //    txtPartEnvelope_T.Text = "0";


            //    GroupBox1.Enabled = false;
            //}

        }

        private void PartEnvolopeLblChange()
        {
            // Dim objSalesEnquiryGridMoreDetails As New frmSalesEnquiryGridMoreDetails()
            int PartTypeId1 = 0;
            int PartFormId1 = 0;
            int PartTypeId2 = 0;
            int PartFormId2 = 0;

            PartTypeId1 = General.Retrieve_Id("Select Id from PartType where PartType = 'Machined' ");

            PartFormId1 = General.Retrieve_Id("Select Id from PartShape where PShape = 'Cuboid' ");

            PartTypeId2 = General.Retrieve_Id("Select Id from PartType where PartType = 'Bought Out' ");

            PartFormId2 = General.Retrieve_Id("Select Id from PartShape where PShape = 'Cylinder' ");





            //if ((Convert.ToInt32(cmbPartType.SelectedValue) == PartTypeId1) && (Convert.ToInt32(cmbPartForm.SelectedValue) == PartFormId1))
            if (cmbPartForm.Text == "Cuboid")
            {
                lblLength.Text = "Length";
                lblWidth.Text = "Width";
                lblThickness.Text = "Thickness";
                txtPartEnvelope_T.Enabled = true;
                label14.Visible = false;
                txtThickness.Visible = false;
                GroupBox1.Enabled = true;


                //General.Load_ComboBox_DispNValue("Select RM_Type from Rm_Type where PartShape_Id = " & cmbPartForm.SelectedValue & "  Order by PartShape_Id", objSalesEnquiryGridMoreDetails.cmbRMType, "RM_Type", "Id")



            }
            //else if ((Convert.ToInt32(cmbPartType.SelectedValue) == General.Retrieve_Id("Select Id from PartType where PartType = 'Machined' "))
            // && (Convert.ToInt32(cmbPartForm.SelectedValue) == General.Retrieve_Id("Select Id from PartShape where PShape = 'Rectangle' ")))
            //{
            //    lblLength.Text = "Length";
            //    lblWidth.Text = "Width";
            //    lblThickness.Text = "Thickness";
            //    txtPartEnvelope_T.Enabled = true;
            //    GroupBox1.Enabled = true;
            //}
            //else if ((Convert.ToInt32(cmbPartType.SelectedValue) == PartTypeId1) && (Convert.ToInt32(cmbPartForm.SelectedValue) == PartFormId2))
            else if (cmbPartForm.Text == "Cylinder")
            {
                lblLength.Text = "Length";
                lblWidth.Text = "OD";
                txtPartEnvelope_T.Text = "0";
                txtPartEnvelope_T.Enabled = false;
                label14.Visible = false;
                txtThickness.Visible = false;
                GroupBox1.Enabled = true;

            }
            //else if ((Convert.ToInt32(cmbPartType.SelectedValue) == General.Retrieve_Id("Select Id from PartType where PartType = 'Machined' "))
            //    && (Convert.ToInt32(cmbPartForm.SelectedValue) == General.Retrieve_Id("Select Id from PartShape where PShape = 'Tube' ")))
            else if (cmbPartForm.Text == "Tube")
            {
                lblLength.Text = "Length";
                lblWidth.Text = "OD";
                lblThickness.Text = "ID";
                //txtPartEnvelope_T.Text = "0";
                txtPartEnvelope_T.Enabled = true;
                label14.Visible = true;
                txtThickness.Visible = true;
                GroupBox1.Enabled = true;
            }

            //else if (Convert.ToInt32(cmbPartType.SelectedValue) == PartTypeId2)
            //{
            //    txtPartEnvelope_L.Text = "0";
            //    txtPartEnvelope_W.Text = "0";
            //    txtPartEnvelope_T.Text = "0";


            //    GroupBox1.Enabled = false;
            //}
        }

        private void cmbDrawingNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DataTable Table = new DataTable();
            if (!string.IsNullOrEmpty(cmbDrawingNo.Text) && cmbDrawingNo.SelectedIndex > -1 && cmbDrawingNo.Text != "System.Data.DataRowView")
            {
                //if (General.Chk_Rec_Exist("Select * from EnquiryItem Where DrawingNo='" + cmbDrawingNo.Text + "'") == true)
                if (rdbNewAssy.Checked==true || rdbNewComp.Checked == true)
                {
                    Table = General.Get_DBRec_Details("Select * from EnquiryItem Where Itemid = '" + cmbCompRefCode.SelectedValue + "'");
                }
                else
                {
                    Table = General.Get_DBRec_Details("Select * from Item Where ItemId = '" + cmbCompRefCode.SelectedValue + "'");
                }


                //if (Table.Rows.Count > 1)
                //{
                //    General.Load_Combo(cmbPartNo, "Select * from EnquiryItem Where DrawingNo = '" + cmbDrawingNo.Text + "'");
                //}
                //else
                //{
                    if (cmbPartNo.SelectedText == "")
                    {
                        cmbPartNo.SelectedValue = Table.Rows[0]["ItemId"];
                        cmbPartNo_SelectionChangeCommitted(sender, e);
                    }
                    cmbPartName.Text = Table.Rows[0]["ItemName"].ToString();
                    cmbCompRefCode.SelectedValue = Table.Rows[0]["ItemId"];
                    cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();
                    cmbPartType.SelectedValue = Table.Rows[0]["PartTypeId"].ToString();
                    cmbPartForm.SelectedValue = Table.Rows[0]["PartFormId"].ToString();
                    txtDrawingRevNo.Text = Table.Rows[0]["DrawingRevNo"].ToString();
                    txtPartRevNo.Text = Table.Rows[0]["PartRevisionNo"].ToString();
                    cmbRMSpecification.SelectedValue = Table.Rows[0]["RawMaterialId"];
                    txtPartEnvelope_L.Text = Table.Rows[0]["RawMaterialSize_L"].ToString();
                    txtPartEnvelope_W.Text = Table.Rows[0]["RawMaterialSize_W"].ToString();
                    txtPartEnvelope_T.Text = Table.Rows[0]["RawMaterialSize_T"].ToString();
                    cmbdrawingUnit.Text = Table.Rows[0]["DrawingUnit"].ToString();

                    if (Convert.ToInt32(cmbPartType.SelectedValue) == General.Retrieve_Id("Select Id from PartType where PartType = 'Bought Out' "))
                    {
                        txtPartEnvelope_L.Text = "0";
                        txtPartEnvelope_W.Text = "0";
                        txtPartEnvelope_T.Text = "0";


                        GroupBox1.Enabled = false;
                    }
                //}

            }

        }

        private void cmbDrawingNo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbPartForm_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbRMSpecification_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbRMSpecification.SelectedValue) > 0)
            {

                DataTable RMTable = new DataTable();
                RMTable = General.Get_DBRec_Details("Select * from Item Where ItemId = " + cmbRMSpecification.SelectedValue);
                cmbPartType.SelectedValue = RMTable.Rows[0]["PartTypeId"].ToString();
                cmbPartForm.SelectedValue = RMTable.Rows[0]["PartFormId"].ToString();
                //cmbRMSpecification.SelectedValue = RMTable.Rows[0]["RawMaterialId"];
                txtPartEnvelope_L.Text = RMTable.Rows[0]["RawMaterialSize_L"].ToString();
                txtPartEnvelope_W.Text = RMTable.Rows[0]["RawMaterialSize_W"].ToString();
                txtPartEnvelope_T.Text = RMTable.Rows[0]["RawMaterialSize_T"].ToString();
            }
        }

        private void txtYearlyQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtBatchSize_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtFirstYearForecast_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtSecondYearForecast_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtThirdYearForecast_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtPartEnvelope_L_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtPartEnvelope_W_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtPartEnvelope_T_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtUtilityQty_TextChanged(object sender, EventArgs e)
        {
            if (txtUtilityQty.Text != "")
            {
                if (Convert.ToDouble(txtUtilityQty.Text) > 0)
                {
                    txtYearlyQty.Text = (Convert.ToDouble(txtYearlyQty.Text) * Convert.ToDouble(txtUtilityQty.Text)).ToString();
                    txtBatchSize.Text = (Convert.ToDouble(txtBatchSize.Text) * Convert.ToDouble(txtUtilityQty.Text)).ToString();
                }
            }
        }

        private void rdbCustomerPart_CheckedChanged(object sender, EventArgs e)
        {
            LoadDefaults();
            if (rdbCustomerPart.Checked == true)
            {
                General.Load_Combo(cmbDrawingNo, "select ItemId,DrawingNo from Item Where ItemId in (Select ItemId from ItemSub Where NameId = " + Variabl.gSalesEnquiryCustId +
                    ") and  DrawingNo<>'' and  CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Component%') order by DrawingNo");
                General.Load_Combo(cmbPartNo, "select ItemId,ItemCode from Item Where ItemId in (Select ItemId from ItemSub Where NameId = " + Variabl.gSalesEnquiryCustId +
                    ") and CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Component%') order by ItemCode");
                General.Load_Combo1(cmbPartName, "select Distinct (ItemName) from Item Where CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Component%') order by ItemName");
                General.Load_Combo(cmbCompRefCode, "select ItemId,CompRefNo from Item Where ItemId in (Select ItemId from ItemSub Where NameId = " + Variabl.gSalesEnquiryCustId +
                    ") and  CompRefNo<>'' and CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Component%') order by CompRefNo");

                //General.Load_Combo(cmbDrawingNo, "select ItemId,DrawingNo from EnquiryItem Where CustId = " + Variabl.gSalesEnquiryCustId +
                //    " and  DrawingNo<>'' and  CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Component%') order by DrawingNo");
                //General.Load_Combo(cmbPartNo, "select ItemId,ItemCode from EnquiryItem Where CustId = " + Variabl.gSalesEnquiryCustId +
                //    " and CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Component%') order by ItemCode");
                //General.Load_Combo1(cmbPartName, "select Distinct (ItemName) from EnquiryItem Where CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Component%') order by ItemName");
            }
        }

        private void rdbStandardPart_CheckedChanged(object sender, EventArgs e)
        {

            LoadDefaults();
            //General.Load_Combo(cmbDrawingNo, "select ItemId,DrawingNo from Item Where ItemId Not in (Select ItemId from ItemSub) and  DrawingNo<>'' and " +
            //    " CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Component%') order by DrawingNo");
            //General.Load_Combo(cmbPartNo, "select ItemId,ItemCode from Item Where ItemId Not in (Select ItemId from ItemSub) and " + 
            //    " CategoryCode=(Select CategoryCode from Category Where CategoryName like '%Component%') order by ItemCode");

            //General.Load_Combo(cmbDrawingNo, "select ItemId,DrawingNo from Item Where ItemId Not in (Select ItemId from ItemSub) and  DrawingNo<>'' order by DrawingNo");
            //General.Load_Combo(cmbPartNo, "select ItemId,ItemCode from Item Where ItemId Not in (Select ItemId from ItemSub) order by ItemCode");
        }

        private void cmbDrawingNo_MouseHover(object sender, EventArgs e)
        {
            if (cmbPartType.Text == "Bought Out")
            {
                int VisibleTime = 1000;  //in milliseconds

                ToolTip tt = new ToolTip();
                tt.Show("Enter Drawign No same as Spec", cmbDrawingNo, 0, 0, VisibleTime);
            }
        }

        private void txtPartEnvelope_W_TextChanged(object sender, EventArgs e)
        {
            if (cmbPartForm.Text == "Tube" & txtPartEnvelope_W.Text != "" & txtPartEnvelope_T.Text != "")
            {
                txtThickness.Text = (Convert.ToDouble(txtPartEnvelope_W.Text) - Convert.ToDouble(txtPartEnvelope_T.Text)).ToString("0.000");
            }
        }

        private void txtPartEnvelope_T_TextChanged(object sender, EventArgs e)
        {
            if (cmbPartForm.Text == "Tube" & txtPartEnvelope_W.Text != "" & txtPartEnvelope_T.Text != "")
            {
                txtThickness.Text = (Convert.ToDouble(txtPartEnvelope_W.Text) - Convert.ToDouble(txtPartEnvelope_T.Text)).ToString("0.000");
            }
        }

        private void txtYearlyQty_Leave(object sender, EventArgs e)
        {
            txtYearlyQty.Text = General.AddZeroInFirstPlace(txtYearlyQty.Text);
        }

        private void txtBatchSize_Leave(object sender, EventArgs e)
        {
            txtBatchSize.Text = General.AddZeroInFirstPlace(txtBatchSize.Text);
        }

        private void txtFirstYearForecast_Leave(object sender, EventArgs e)
        {
            txtFirstYearForecast.Text = General.AddZeroInFirstPlace(txtFirstYearForecast.Text);
        }

        private void txtSecondYearForecast_Leave(object sender, EventArgs e)
        {
            txtSecondYearForecast.Text = General.AddZeroInFirstPlace(txtSecondYearForecast.Text);
        }

        private void txtUtilityQty_Leave(object sender, EventArgs e)
        {
            txtUtilityQty.Text = General.AddZeroInFirstPlace(txtUtilityQty.Text);
        }

        private void txtThirdYearForecast_Leave(object sender, EventArgs e)
        {
            txtThirdYearForecast.Text = General.AddZeroInFirstPlace(txtThirdYearForecast.Text);
        }

        private void cmbCompRefCode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbCompRefCode.SelectedIndex > -1)
            {
                cmbDrawingNo.SelectedValue = cmbCompRefCode.SelectedValue;

                cmbDrawingNo_SelectionChangeCommitted(sender, e);
            }
        }

        private void txtFirstYearForecast_TextChanged(object sender, EventArgs e)
        {
            FunCalcTotalQty();
        }

        private void FunCalcTotalQty()
        {
            if (txtFirstYearForecast.Text != "" & txtSecondYearForecast.Text != "" & txtThirdYearForecast.Text != "")
            {
                txtYearlyQty.Text = (Convert.ToDouble(txtFirstYearForecast.Text) + Convert.ToDouble(txtSecondYearForecast.Text) + Convert.ToDouble(txtThirdYearForecast.Text)).ToString();
            }
        }

        private void txtSecondYearForecast_TextChanged(object sender, EventArgs e)
        {
            FunCalcTotalQty();
        }

        private void txtThirdYearForecast_TextChanged(object sender, EventArgs e)
        {
            FunCalcTotalQty();
        }

        private void lblRMVendorList_MouseHover(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void lblRMVendorList_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void lblRMVendorList_Click(object sender, EventArgs e)
        {
            Variabl.gItemCategory = "Raw Material";
            Variabl.gItemRMId = Convert.ToInt16(cmbRMSpecification.SelectedValue);
            FrmAssignVendors chFrmAssingVendors = new FrmAssignVendors();
            chFrmAssingVendors.StartPosition = FormStartPosition.CenterParent;
            chFrmAssingVendors.ShowDialog(this);
        }

        private void lblSPVendorList_Click(object sender, EventArgs e)
        {
            Variabl.gItemCategory = "Standard Part";
            Variabl.gItemRMId = General.Retrieve_Id("Select ItemId from EnquiryItem Where ItemCode='" + cmbPartNo.Text + "'");
            FrmAssignVendors chFrmAssingVendors = new FrmAssignVendors();
            chFrmAssingVendors.StartPosition = FormStartPosition.CenterParent;
            chFrmAssingVendors.ShowDialog(this);
        }

        private void cmbPartNo_SelectedValueChanged(object sender, EventArgs e)
        {
            cmbPartNo_SelectionChangeCommitted(sender, e);
        }

        private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(cmbPartNo.Text) && cmbPartNo.SelectedIndex > -1 && cmbPartNo.Text != "System.Data.DataRowView")
            {
                DataTable Table = new DataTable();

                if (rdbExistingComp.Checked==true | rdbExistingAssy.Checked==true)
                    Table = General.Get_DBRec_Details("Select * from Item Where ItemId = '" + cmbPartNo.SelectedValue + "'");
                else
                    Table = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemCode = '" + cmbPartNo.Text + "'");

                //DataTable Table = General.Get_DBRec_Details("Select * from Item Where ItemCode = '" + cmbPartNo.Text + "'");
                if (Table.Rows.Count > 0)
                {
                    //cmbDrawingNo.SelectedValue = Table.Rows[0]["ItemId"];
                    cmbPartName.Text = Table.Rows[0]["ItemName"].ToString();
                    cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();
                    if (rdbNewAssy.Checked == true || rdbNewComp.Checked == true)
                    {
                        cmbPartType.SelectedValue = Table.Rows[0]["PartTypeId"].ToString();
                        cmbPartForm.SelectedValue = Table.Rows[0]["PartFormId"].ToString();
                        cmbRMSpecification.SelectedValue = Table.Rows[0]["RawMaterialId"];
                        txtPartEnvelope_L.Text = Table.Rows[0]["RawMaterialSize_L"].ToString();
                        txtPartEnvelope_W.Text = Table.Rows[0]["RawMaterialSize_W"].ToString();
                        txtPartEnvelope_T.Text = Table.Rows[0]["RawMaterialSize_T"].ToString();
                    }
                    else
                    {
                        General.Load_Combo(cmbRMSpecification, "Select I.ItemId,I.ItemCode from Item I, ItemRMDetails RM Where I.ItemId = RM.RMId and RM.RefCompId=" + cmbPartNo.SelectedValue);
                        cmbRMSpecification.Enabled = true;
                        //DataTable RMTable = new DataTable();
                        //RMTable = General.Get_DBRec_Details("Select * from Item Where ItemId = (Select RMId from ItemRMDetails Where RefCompId=" + cmbCompRefCode.SelectedValue + ")");
                        //cmbPartType.SelectedValue = RMTable.Rows[0]["PartTypeId"].ToString();
                        //cmbPartForm.SelectedValue = RMTable.Rows[0]["PartFormId"].ToString();
                        //cmbRMSpecification.SelectedValue = RMTable.Rows[0]["RawMaterialId"];
                        //txtPartEnvelope_L.Text = RMTable.Rows[0]["RawMaterialSize_L"].ToString();
                        //txtPartEnvelope_W.Text = RMTable.Rows[0]["RawMaterialSize_W"].ToString();
                        //txtPartEnvelope_T.Text = RMTable.Rows[0]["RawMaterialSize_T"].ToString();
                    }
                    cmbdrawingUnit.Text = Table.Rows[0]["DrawingUnit"].ToString();

                    if (Convert.ToInt32(cmbPartType.SelectedValue) == General.Retrieve_Id("Select Id from PartType where PartType = 'Bought Out' "))
                    {
                        txtPartEnvelope_L.Text = "0";
                        txtPartEnvelope_W.Text = "0";
                        txtPartEnvelope_T.Text = "0";

                        GroupBox1.Enabled = false;
                    }
                }

            }
        }

        private void btnFeasibility_Click(object sender, EventArgs e)
        {
            DataTable dGridDetails = new DataTable();
            if (btnAdd.Text == "&Add")
            {
                MessageBox.Show(Form.ActiveForm, "You can not enter Feasibility Study before adding Item!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
            else
            {
                Variabl.gEnquiryFeasibility = "1";  //if you are open Sales Enquiry Feasibility
                frmEnquiryFeasibility chFrmSalesEnquiryFeasibility = new frmEnquiryFeasibility();

                chFrmSalesEnquiryFeasibility.StartPosition = FormStartPosition.CenterScreen;
                ////chFrmContractReview.Show();
                //// ReviewButtonFunction()
                chFrmSalesEnquiryFeasibility.ShowDialog(this);

                dGridDetails = General.Get_DBRec_Details("Select * from salesenquiryfeasibility where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + cmbPartNo.SelectedValue);
                foreach (DataRow CRRow in dGridDetails.Rows)
                {

                    if (Convert.ToInt32(CRRow["ApprovedBy1"]) > 0 & Convert.ToInt32(CRRow["ApprovedBy2"]) > 0 & Convert.ToInt32(CRRow["ApprovedBy3"]) > 0 & Convert.ToInt32(CRRow["ApprovedBy4"]) > 0 & Convert.ToInt32(CRRow["ApprovedBy5"]) > 0  )
                    {
                        chkFeasibility.Checked = true;
                    }
                    else
                    {
                        chkFeasibility.Checked = false;
                        break;
                    }

                }

            }
        }

    }

    }


       









    

