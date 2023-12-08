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
    public partial class frmOutsourcingIndentGridDetails : Form
    {

        clsOutsourcingIndentGridDetails objOutsourcingIndentGridDetails = new clsOutsourcingIndentGridDetails();
        clsVOutsourcingIndentGridDetails objVOutsourcingIndentGridDetails = new clsVOutsourcingIndentGridDetails();

        public int SLNO { get; set; }
        public int IndentId { get; set; }
        public int ItemId { get; set; }

        public int RMId { get; set; }
        public int CategoryCode { get; set; }
        public double QtyRequired { get; set; }
        public double QtyInsStock { get; set; }
        public double QtyToBeProcured { get; set; }
        public double Length { get; set; }
        public double Width { get; set; }
        public double Thickness { get; set; }
        public string Remarks { get; set; }
        public string ToolType { get; set; }

        public int SelectProcess { get; set; }

        //added the ForPartNo to Grid on 22/06/2021
        public int ForPartNoId { get; set; }

        //added the process and special process on 01-09-2022
        public int ProcID { get; set; }
        public string Process { get; set; }
        public int SProcessid { get; set; }
        public string SpecialProcess { get; set; }
        public string ItemName { get; set; }

        public int RMComponent { get; set; }

        public string Uom { get; set; }

        public frmOutsourcingIndentGridDetails()
        {
            InitializeComponent();
        }

        private void frmPurchaseIndentGridDetails_Load(object sender, EventArgs e)
        {

            ClearFields();
            LoadDefaults();

            cmbSpecialShortName.DrawMode = DrawMode.OwnerDrawFixed;
            cmbSpecialShortName.DrawItem += cmbSpecialShortName_DrawItem;
            cmbSpecialShortName.DropDownClosed += cmbSpecialShortName_DropDownClosed;

        }
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                cmbPartNo.SelectedIndex = -1;

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        private void LoadDefaults()
        {
            cmbUOM.Text = "";
            objOutsourcingIndentGridDetails.LoadComboDefaults(cmbPartNo);
            General.Load_Combo(cmbCategory, "Select CategoryCode,CategoryName from Category Order by CategoryName");
            //added the ForPartNo to Grid on 22/06/2021
            //General.Load_Combo(cmbForPart, "Select I.ItemId,I.ItemCode from Item I,ProjectItemDetails P Where P.ProjectId=" + Variabl.gIndentNo +
            //    " and P.PartId=I.ItemId Order by ItemCode");
            General.Load_Combo(cmbForPart, "Select I.ItemId,I.CompRefNo from Item I,ProjectItemDetails P Where P.ProjectId=" + Variabl.gIndentNo +
                " and P.PartId=I.ItemId Order by ItemCode");
            General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");



            //cmbUOM.Text = "";
            //objOutsourcingIndentGridDetails.LoadComboDefaults(cmbPartNo);
            //General.Load_Combo(cmbCategory, "Select CategoryCode,CategoryName from Category Order by CategoryName");
            ////added the ForPartNo to Grid on 22/06/2021
            ////General.Load_Combo(cmbForPart, "Select I.ItemId,I.ItemCode from Item I,ProjectItemDetails P Where P.ProjectId=" + Variabl.gIndentNo +
            ////    " and P.PartId=I.ItemId Order by ItemCode");
            //General.Load_Combo(CmbItemName, "select ItemId,ItemName from Item");
            //General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");
            //General.Load_Combo(cmbFor, "select ItemId,ItemCode from Item  ");

            if (Variabl.gProcessId == 1)
            {
                cmbMainProcess.Visible = true;
                General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=1 Order by ProcName");
                //General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=1 order by ProcessName");
                General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess  order by ProcessName");
            }

            if (Variabl.gProcessId == 2)
            {
                cmbSpecialShortName.Visible = true;
                General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=0 Order by ProcName");
                //General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=0 order by ProcessName");
                General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess  order by ProcessName");
            }

            if (Variabl.gProcessId == 3)
            {
               
                General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=2 Order by ProcName");
                General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where MainProcessId in (select ProcId from Process Where ProcessType=2) order by ProcessName");
            }

            txtQtyProcd.Text = "0";
            txtQtyReqd.Text = "0";
            cmbPartNo.Text = "";
            cmbCategory.Text = "";
            txtLength.Text = "0";
            txtWidth.Text = "0";
            txtThickness.Text = "0";


            if (Variabl.gGridAddOrUpdate == true)
            {

                btnAdd.Text = "&Add";

                txSlNo.Text = (Variabl.gPGridSlNo + 1).ToString();
                txtIndentId.Text = Variabl.gIndentId.ToString();
                txtQtyProcd.ReadOnly = true;
            }
            else
            {

                //sunil changes on 03-09-2022
                //txtIndentId.Text = Variabl.gIndentId.ToString();
                DataTable Table = General.Get_DBRec_Details("Select * from outsourcingindentsub where IndentId = " + Variabl.gIndentId + " and  SlNo = " + Variabl.gPGridSlNo + " and ItemId=" + Variabl.gItemId + " ");
                btnAdd.Text = "&Update";
                //txSlNo.Text = Variabl.gPGridSlNo.ToString();
                // General.Load_Combo(cmbForPart, "Select I.ItemId,I.ItemCode from Item I,ProjectItemDetails P Where P.ProjectId=" + Variabl.gIndentNo +
                //" and P.PartId=I.ItemId Order by ItemCode");
                // cmbForPart.SelectedValue = Variabl.gForPartNoId;
                // cmbForPart_SelectionChangeCommitted(null, null);

                //cmbCategory.SelectedValue = General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + Variabl.gItemId + " ");
                //cmbCategory_SelectionChangeCommitted(null, null);
                //cmbPartNo.SelectedValue = Table.Rows[0]["ItemId"];

                //cmbPartNo_SelectionChangeCommitted_1(null, null);

                //cmbForPart.SelectedValue = Table.Rows[0]["RMId"];
                //CmbItemName.SelectedValue = Table.Rows[0]["RMId"];

                //txtQtyReqd.Text = Convert.ToString(Table.Rows[0]["QtyRequired"]);
                //txtQtyProcd.Text = Convert.ToString(Table.Rows[0]["QtyToBeProcured"]);
                ////cmbUOM.SelectedValue = General.Retrieve_Id("");
                //cmbUOM.Text = Convert.ToString(Table.Rows[0]["UOM"]);


                //cmbMainProcess.SelectedValue = General.Retrieve_Id("Select MainProcessId from SpecialProcess Where SProcessid=" + Convert.ToInt32(Table.Rows[0]["SProcessid"]));
                //cmbMainProcess_SelectionChangeCommitted(null, null);
                //cmbSpecialShortName.SelectedValue = Convert.ToInt32(Table.Rows[0]["SProcessid"]);
                //cmbFor.SelectedValue = Convert.ToString(General.Retrieve_Name("select ItemId,CompRefNo from Item where ItemId = " + Variabl.gPGridRowItemId + " "));
                //txtQtyProcd.ReadOnly = false;

                General.Load_Combo(cmbForPart, "Select I.ItemId,I.CompRefNo from Item I,ProjectItemDetails P Where P.ProjectId=" + Variabl.gIndentNo +
                   " and P.PartId=I.ItemId Order by ItemCode");
                cmbForPart.SelectedValue = Variabl.gForPartNoId;
                cmbForPart_SelectionChangeCommitted(null, null);

                txtIndentId.Text = Variabl.gIndentId.ToString();
                txSlNo.Text = Variabl.gPGridSlNo.ToString();
                cmbCategory.SelectedValue = General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + Variabl.gItemId + " ");
                cmbCategory_SelectionChangeCommitted(null, null);
                General.Load_Combo(cmbPartNo, "Select itemId,ItemCode from Item Where ItemId = " + Variabl.gItemId + "  ");
                cmbPartNo.SelectedValue = Variabl.gItemId;
                cmbPartNo_SelectionChangeCommitted_1(null, null);
                cmbPartNo.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gItemId + " ");

                //cmbFTCodeWithToolTip.SelectedValue = Variabl.gItemId;
                txtQtyReqd.Text = Convert.ToString(Table.Rows[0]["QtyRequired"].ToString());
                txtQtystk.Text = Convert.ToString(Table.Rows[0]["QtyInStock"].ToString());
                txtQtyProcd.Text = Convert.ToString(Table.Rows[0]["QtyToBeProcured"].ToString());
                txtRemarks.Text = Table.Rows[0]["Remarks"].ToString();
                txtQtyProcd.ReadOnly = false;

                cmbForPart.SelectedValue = Variabl.gForPartNoId;

                cmbMainProcess.SelectedValue = General.Retrieve_Id("Select MainProcessId from SpecialProcess Where SProcessid=" + Convert.ToInt32(Table.Rows[0]["SProcessid"]));
                cmbMainProcess_SelectionChangeCommitted(null, null);
                cmbSpecialShortName.SelectedValue = Convert.ToInt32(Table.Rows[0]["SProcessid"]);
            }



        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (isvalid() == true)
                {
                   
                        SLNO = Convert.ToInt32(txSlNo.Text);
                        IndentId = Convert.ToInt32(txtIndentId.Text.Trim());
                        ItemId = Convert.ToInt32(cmbPartNo.SelectedValue); //General.Retrieve_Id("Select ItemId from Item where ItemCode ='" + cmbPartNo.Text + "'");
                        //ItemId = Convert.ToInt32(cmbPartNo.SelectedValue);

                        //ItemName = (General.Retrieve_Name("Select ItemName from Item where ItemCode ='" + cmbPartNo.Text + "'").ToString());
                        QtyRequired = General.Val(txtQtyReqd.Text);
                        QtyInsStock = General.Val(txtQtystk.Text);
                        QtyToBeProcured = General.Val(txtQtyProcd.Text);
                        //Length = General.Val(txtLength.Text);
                        //Width = General.Val(txtWidth.Text);
                        //Thickness = General.Val(txtThickness.Text);
                        Remarks = txtRemarks.Text;
                        ToolType = cmbCategory.Text.ToString();
                        //added the ForPartNo to Grid on 22/06/2021
                        ForPartNoId = Convert.ToInt32(cmbForPart.SelectedValue);

                    if (Variabl.gProcessId == 2)
                        {
                            SProcessid = Convert.ToInt32(cmbSpecialShortName.SelectedValue);
                        }
                        else
                        {
                            ProcID = Convert.ToInt32(cmbMainProcess.SelectedValue);
                            SProcessid = Convert.ToInt32(cmbSpecialShortName.SelectedValue);
                        }


                        //
                        //if(cmbCategory.Text == "COMPONENT")
                        //{
                        //    ItemId = Convert.ToInt32(cmbPartNo.SelectedValue);
                        //    RMComponent = 0;
                        //}
                        //else
                        //{
                        //    ItemId = Convert.ToInt32(cmbFor.SelectedValue);
                        //    RMComponent = 1;
                        //}

                        //RMId = Convert.ToInt32(cmbForPart.SelectedValue != null ? cmbForPart.SelectedValue : 0);
                        Uom = (cmbUOM.Text).ToString();




                    this.Close();
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }


        }
        public bool isvalid()
        {

            if (string.IsNullOrEmpty(cmbPartNo.Text) && cmbCategory.Text == "COMPONENT")
            {

                MessageBox.Show(Form.ActiveForm, "Please select Part No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbPartNo.Enabled == true)
                {
                    cmbPartNo.Focus();
                }
                return false;
                
            }
            else if (string.IsNullOrEmpty(txtQtyProcd.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Qty .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //if (txtQty.Enabled == true)
                //{
                //    txtQty.Focus();
                //}
                return false;
            }

            //else if (string.IsNullOrEmpty(cmbForPart.Text))
            // {
            //     MessageBox.Show(Form.ActiveForm, "Please select ForPart No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //     if (cmbForPart.Enabled == true)
            //     {
            //         cmbForPart.Focus();
            //     }
            //     return false;
            // }
            //else if (string.IsNullOrEmpty("cmbUOM.Text"))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please Enter Unit Price .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    //if (txtUnitPrice.Enabled == true)
            //    //{
            //    //    txtUnitPrice.Focus();
            //    //}
            //    return false;
            // }
            else if (General.Chk_Rec_Exist("Select * from outsourcingindentsub Where IndentId =  " + Variabl.gPurchaseIndentId + " and ItemId = " + cmbPartNo.SelectedValue + "") == true && Variabl.gGridAddOrUpdate == true)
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
            
                //cmbPartNo.Visible = false;
                //cmbForPart.Visible = false;
                //CmbItemName.Visible = false;
                //label5.Visible = false;
                //label10.Visible = false;
                //label9.Visible = false;
            

                General.CloseForm(this);
                ItemId = 0;
        }


        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            //{
            //    e.Handled = true;
            //}
        }

        private void txtQtyReqd_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtQtyReqd_TextChanged(object sender, EventArgs e)
        {
            if (txtQtyReqd.Text != "")
            {
                //txtQtyProcd.Text = (General.Val(txtQtyReqd.Text) - General.Val(txtQtystk.Text)).ToString();
                txtQtyProcd.Text = "0";
            }
        }

        private void change_Part_Enovolope_lables()
        {
            int PartFormId = General.Retrieve_Id("Select PartFormId from Item Where ItemId=" + cmbForPart.SelectedValue);
            lblPartForm.Text = "Part Form: " + General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId);
            if (General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId) == "Cuboid")
            {
                lblLength.Text = "Length";
                lblWidth.Text = "Width";
                lblThickness.Text = "Thickness";
                lblThickness.Visible = true;
                txtThickness.Visible = true;
            }
            else if (General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId) == "Cylinder")
            {
                lblLength.Text = "Length";
                lblWidth.Text = "OD";
                lblThickness.Visible = false;
                txtThickness.Visible = false;

            }
            else if (General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId) == "Tube")
            {
                lblLength.Text = "Length";
                lblWidth.Text = "OD";
                lblThickness.Text = "ID";
                lblThickness.Visible = true;
                txtThickness.Visible = true;
            }
        }

        private void chkTools_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTools.Checked == true)
            {
                label1.Visible = true;
                cmbCategory.Visible = true;
                General.Load_Combo(cmbCategory, "Select Type_SNo,Type from Settings_tools_type Order By Type_SNo");
            }
            else
            {
                label1.Visible = false;
                cmbCategory.Visible = false;
            }
        }

        private void cmbCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //if(cmbCategory.Text == "COMPONENT")
            //{
            //    cmbPartNo.Visible = true;
            //    cmbForPart.Visible = true;
            //    CmbItemName.Visible = true;
            //    label5.Visible = true;
            //    label10.Visible = true;
            //    label9.Visible = true;

            //    //General.Load_Combo(cmbPartNo, "select I.ItemId,I.CompRefNo from specialprocessdetails SP,item I where SP.SProcessid = " + cmbSpecialShortName.SelectedValue + "  and I.CategoryCode = " + cmbCategory.SelectedValue + " and SP.ItemId = I.ItemId");
            //    //General.Load_Combo(cmbFTCode, "select I.ItemId,I.ItemCode from specialprocessdetails SP,item I where SP.SProcessid = " + cmbSpecialShortName.SelectedValue + "  and I.CategoryCode = " + cmbCategory.SelectedValue + " and SP.ItemId = I.ItemId");

            //    General.Load_Combo(cmbPartNo, "select I.ItemId,I.ItemName from item I where  I.CategoryCode = " + cmbCategory.SelectedValue + " ");
            //    General.Load_Combo(cmbFor, "select I.ItemId,I.ItemCode from item I where  I.CategoryCode = " + cmbCategory.SelectedValue + " ");

            //}
            //if (cmbSpecialShortName.SelectedValue != null && cmbCategory.SelectedValue != null)
            //{
            //    if (cmbCategory.Text == "COMPONENT")
            //    {
            //        //General.Load_Combo(cmbPartNo, "select I.ItemId,I.CompRefNo from specialprocessdetails SP,item I where SP.SProcessid = " + cmbSpecialShortName.SelectedValue + "  and I.CategoryCode = " + cmbCategory.SelectedValue + " and SP.ItemId = I.ItemId");
            //        //General.Load_Combo(cmbFTCode, "select I.ItemId,I.ItemCode from specialprocessdetails SP,item I where SP.SProcessid = " + cmbSpecialShortName.SelectedValue + "  and I.CategoryCode = " + cmbCategory.SelectedValue + " and SP.ItemId = I.ItemId");

            //        General.Load_Combo(cmbPartNo, "select I.ItemId,I.ItemName from item I where  I.CategoryCode = " + cmbCategory.SelectedValue + " ");
            //        General.Load_Combo(cmbFor, "select I.ItemId,I.ItemCode from item I where  I.CategoryCode = " + cmbCategory.SelectedValue + " ");

            //    }
            //    else
            //    {
            //        General.Load_Combo(cmbPartNo, "select I.ItemId,I.ItemName from item I where  I.CategoryCode = " + cmbCategory.SelectedValue + " ");
            //        General.Load_Combo(cmbFor, "select I.ItemId,I.ItemCode from item I where  I.CategoryCode = " + cmbCategory.SelectedValue + " ");

            //    }

            //     //if(Convert.ToInt32(cmbCategory.SelectedValue) == General.Retrieve_Id("SELECT CategoryCode FROM category where CategoryName = 'COMPONENT'"))
            //    //{
            //    //    General.Load_Combo(cmbForPart, "select I.ItemId,I.ItemCode from item I where I.ItemId (select ItemId from specialprocessdetails where SProcessid = " + cmbSpecialShortName.SelectedValue + ")");
            //    //    General.Load_Combo(CmbItemName, "");
            //    //}

            //}

            if(Convert.ToInt32(cmbForPart.SelectedValue)<=0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select For Part No! ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbForPart.Focus();
                return;
            }

            if (Convert.ToInt32(cmbCategory.SelectedValue) > 0)
            {
                if (Convert.ToInt32(cmbForPart.SelectedValue) > 0)
                {
                    if (Convert.ToInt32(cmbCategory.SelectedValue) == 1)
                    {

                        if (General.Retrieve_Id("select RefRawMaterialSpecId from item  where itemid = (select RawMaterialId from item  where itemid = " + cmbForPart.SelectedValue + ") ") <= 0)
                        {

                            MessageBox.Show(Form.ActiveForm, "  Add RawMaterial to the COMPONENT ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            cmbForPart.Text = "";
                            return;
                        }
                        else
                        {
                            int rawmaterial = General.Retrieve_Id("Select RawMaterialId from Item Where ItemId=" + cmbForPart.SelectedValue);
                            General.Load_Combo(cmbPartNo, "select I.ItemId,(concat(R.MaterialName,R.Description,R.Specification)) as description from item I,rawmaterialspec R  where R.Id = I.RefRawMaterialSpecId and I.Active = 0 and  I.ItemId = " + rawmaterial + "");

                        }

                        ////General.Load_Combo(cmbPartNo, "select I.ItemId,I.ItemCode  from item I,Rawmaterialspec RS where Active = 0 and RS.ID = I.RefRawMaterialSpecId and  I.ItemId = '" + rawmaterial + "'");
                        //General.Load_Combo(cmbPartNo, "select I.ItemId,concat(R.MaterialName,R.Description,R.Specification) from item I,rawmaterialspec R  where R.Id = I.RefRawMaterialSpecId and I.Active = 0 and  I.ItemId = "+ rawmaterial + "");


                    }
                    else
                    {
                        General.Load_Combo(cmbPartNo, "Select ItemId,ItemCode from Item Where Active = 0 and CategoryCode =" + cmbCategory.SelectedValue);
                    }

                }


                //Jagannath Following query fetches FT Code if CategoryCode is not equal to  2
                //LPAD for formatting to 6 Digits
                //COMCAT is from Concatinating string
                //General.Load_Combo(cmbPartNo, "Select ItemId,IF(CategoryCode=2,ItemCode,CONCAT('FT-I-',LPAD(FTCode,6,0))) ItemCode from Item Where CategoryCode =" + cmbCategory.SelectedValue);
                //else
                //{
                //    General.Load_Combo(cmbPartNo, "Select ItemId,ItemCode from Item Where CategoryCode =" + cmbCategory.SelectedValue);
                //}
                //General.Load_Combo(cmbPartNo, "Select ItemId,ItemCode from Item Where CategoryCode =" + cmbCategory.SelectedValue);
                if (Convert.ToInt32(cmbCategory.SelectedValue) != 2)
                {
                    General.Load_Combo(cmbFTCodeWithToolTip, "Select ItemId,FTCode from Item Where CategoryCode =" + cmbCategory.SelectedValue);
                }
                else
                {
                    cmbFTCodeWithToolTip.Text = "";
                }

                if (Convert.ToInt32(cmbCategory.SelectedValue) == General.Retrieve_Id("Select CategoryCode from Category Where CategoryName='FIXTURES'"))

                {
                    General.Load_Combo(cmbPartNo, "Select I.ItemId,I.ItemCode from Item I, Fixture_Details F Where I.ItemId=F.ItemId and F.RefCompId LIKE '%" +
                        cmbForPart.SelectedValue + "%' and FixtureDetailsFixOrJig=1");
                }
                else if (Convert.ToInt32(cmbCategory.SelectedValue) == General.Retrieve_Id("Select CategoryCode from Category Where CategoryName='JIGS'"))
                {
                    General.Load_Combo(cmbPartNo, "Select I.ItemId,I.ItemCode from Item I, Fixture_Details F Where I.ItemId=F.ItemId and F.RefCompId LIKE '%" +
                        cmbForPart.SelectedValue + "%' and FixtureDetailsFixOrJig=0");
                }
                else if (Convert.ToInt32(cmbCategory.SelectedValue) == General.Retrieve_Id("Select CategoryCode from Category Where CategoryName='FIXTURE ELEMENTS'")) 
                {
                    General.Load_Combo(cmbPartNo, "Select I.ItemId,I.ItemCode from Item I, Fixture_Details F,Fixture_Element_Details FE Where I.ItemId=FE.ItemId and F.RefCompId LIKE '%" +
                        cmbForPart.SelectedValue + "%' and FE.FEOrJE=1 and F.ItemId=FE.RefFixtureOrJigItemId");
                }
                else if (Convert.ToInt32(cmbCategory.SelectedValue) == General.Retrieve_Id("Select CategoryCode from Category Where CategoryName='JIG ELEMENTS'"))
                {
                    General.Load_Combo(cmbPartNo, "Select I.ItemId,I.ItemCode from Item I, Fixture_Details F,Fixture_Element_Details FE Where I.ItemId=FE.ItemId and F.RefCompId LIKE '%" +
                        cmbForPart.SelectedValue + "%' and FE.FEOrJE=0 and F.ItemId=FE.RefFixtureOrJigItemId");
                }
            }

        }

        private void cmbPartNo_TextUpdate(object sender, EventArgs e)
        {
            //General.Load_Combo(cmbPartNo, "Select ItemId,IF(CategoryCode=2,ItemCode,CONCAT('FT-I-',LPAD(FTCode,6,0))) As ItemCode from Item Where CategoryCode =" + cmbCategory.SelectedValue + " and ItemCode like '%" + cmbPartNo.Text + "%'");

        }

        private void cmbPartNo_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void cmbPartNo_TextChanged(object sender, EventArgs e)
        {
            //if (cmbPartNo.Text != "")
            //{
            //    DataTable Tbl = new DataTable();
            //    Tbl = General.Get_DBRec_Details("Select ItemId,IF(CategoryCode=2,ItemCode,CONCAT('FT-I-',LPAD(FTCode,6,0))) As ItemCode from Item Where CategoryCode =" + cmbCategory.SelectedValue + " and ItemCode like '%" + cmbPartNo.Text + "%'");
            //    cmbPartNo.DataSource = Tbl;
            //}
        }



        private void cmbFTCodeWithToolTip_DropdownItemSelected(object sender, MyComboBox.DropdownItemSelectedEventArgs e)
        {
            if (Convert.ToInt32(cmbFTCodeWithToolTip.SelectedValue) > 0)
            {
                string ToolTipText = General.Retrieve_Name("Select CONCAT(ItemCode,'/',ItemName) from Item Where ItemId=" + cmbFTCodeWithToolTip.SelectedValue.ToString());

                if (e.SelectedItem < 0 || e.Scrolled)
                    toolTip1.Hide(cmbFTCodeWithToolTip);
                else
                    toolTip1.Show(ToolTipText, cmbFTCodeWithToolTip, e.Bounds.Location);
            }

        }

        private void cmbFTCodeWithToolTip_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbFTCodeWithToolTip.SelectedValue) > 0)
            {
                cmbPartNo.SelectedValue = cmbFTCodeWithToolTip.SelectedValue;
                cmbPartNo_SelectionChangeCommitted_1(sender, e);
                txtItemName.Text = txtItemName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId  = " + cmbFTCodeWithToolTip.SelectedValue);
            }
        }

        private void cmbForPart_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbForPart.SelectedValue) > 0)
            {
                txtPartNo.Text = General.Retrieve_Name("select ItemCode from Item where ItemId = " + cmbForPart.SelectedValue + "");
            }


            //if (General.Retrieve_Id("select RefRawMaterialSpecId from item  where itemid = (select RawMaterialId from item  where itemid = " + cmbForPart.SelectedValue + ") ") <= 0)
            //{

            //    MessageBox.Show(Form.ActiveForm, "  Add RawMaterial to the COMPONENT ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    cmbForPart.Text = "";
            //    return;
            //}

        }

        private void cmbPartNo_SelectionChangeCommitted_1(object sender, EventArgs e)
        {

            if (Convert.ToInt32(cmbCategory.SelectedValue) <= 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select category", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCategory.Focus();
                return;
            }
            else
            {
                txtQtystk.Text = General.Retrieve_Double("Select Sum(BalQty) from StoreAddSub Where ItemId = " + cmbPartNo.SelectedValue + " and Id in (Select Id from StoreAdd Where StoreId=4)").ToString("0.00");  //Convert.ToString(Table.Rows[0]["QtyInsStock"]);
                txtItemName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId  = " + cmbPartNo.SelectedValue);
            }

            

        }
                
            

        private void cmbMainProcess_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Variabl.gProcessId == 1)
            {

                //General.Load_Combo(cmbSpecialShortName, "select SP.SProcessid,SP.ProcessName from SpecialProcess SP , vendorprocessdetails VD,process P Where    SP.SProcessid = VD.ProcessId  and VD.VendorId=" + Variabl.gVendId + " and SP.MainProcessId =P.ProcID and SP.MainProcessId = " + cmbMainProcess.SelectedValue + "  order by SP.ProcessName");
                General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=1 order by ProcessName");

            }
            if (Variabl.gProcessId == 2)
            {
                General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=0 order by ProcessName");
                // General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=0 and MainProcessId=" + cmbMainProcess.SelectedValue + " order by ProcessName");
            }
            if (Variabl.gProcessId == 3)
            {
                General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where MainProcessId in (select ProcId from Process Where ProcessType=2) order by ProcessName");
                //General.Load_Combo(cmbSpecialShortName, "select SP.SProcessid,SP.ProcessName from SpecialProcess SP , vendorprocessdetails VD,process P Where    SP.SProcessid = VD.ProcessId  and VD.VendorId=" + Variabl.gVendId + " and SP.MainProcessId =P.ProcID and SP.MainProcessId = " + cmbMainProcess.SelectedValue + "  order by SP.ProcessName");
            }
            //General.Load_Combo(cmbSpecialShortName, "select S.SProcessid, S.ProcessName from Specialprocess S,Process P,rc_op_ref RC where S.MainProcessId = " + cmbMainProcess.SelectedValue + " and S.SProcessid = RC.OPId and RC.ItemId = " + cmbPartNo.SelectedValue + "");

            //General.Load_Combo(cmbFTCode, "select SProcessid,CONCAT('FT-S-',LPAD(FTCode,6,0)) from SpecialProcess Where MainProcessId=" + cmbMainProcess.SelectedValue);
            //}
        }

        private void cmbMainProcess_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Variabl.gProcessId == 1)
            {

                //General.Load_Combo(cmbSpecialShortName, "select SP.SProcessid,SP.ProcessName from SpecialProcess SP , vendorprocessdetails VD,process P Where    SP.SProcessid = VD.ProcessId  and VD.VendorId=" + Variabl.gVendId + " and SP.MainProcessId =P.ProcID and SP.MainProcessId = " + cmbMainProcess.SelectedValue + "  order by SP.ProcessName");
                General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where  MainProcessId = " + cmbMainProcess.SelectedValue + "  order by ProcessName");

            }
            if (Variabl.gProcessId == 2)
            {
                General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where MainProcessId = " + cmbMainProcess.SelectedValue + " order by ProcessName");
                // General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=0 and MainProcessId=" + cmbMainProcess.SelectedValue + " order by ProcessName");
            }
            if (Variabl.gProcessId == 3)
            {
                //General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where MainProcessId in (select ProcId from Process Where ProcessType=2) order by ProcessName");
                General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where MainProcessId = " + cmbMainProcess.SelectedValue + " order by ProcessName");

                //General.Load_Combo(cmbSpecialShortName, "select SP.SProcessid,SP.ProcessName from SpecialProcess SP , vendorprocessdetails VD,process P Where    SP.SProcessid = VD.ProcessId  and VD.VendorId=" + Variabl.gVendId + " and SP.MainProcessId =P.ProcID and SP.MainProcessId = " + cmbMainProcess.SelectedValue + "  order by SP.ProcessName");
            }
            //General.Load_Combo(cmbSpecialShortName, "select S.SProcessid, S.ProcessName from Specialprocess S,Process P,rc_op_ref RC where S.MainProcessId = " + cmbMainProcess.SelectedValue + " and S.SProcessid = RC.OPId and RC.ItemId = " + cmbPartNo.SelectedValue + "");

        }

        private void cmbFTCode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            cmbPartNo.SelectedValue = cmbFor.SelectedValue;
            cmbPartNo_SelectionChangeCommitted_1(null, null);
            //sunil changes on 03-09-2022

            //CmbItemName.Text = General.Retrieve_Name("Select  ItemName from Item where ItemId =" + Convert.ToInt32(cmbFTCode.SelectedValue) + "  ");
            //cmbPartNo.Text = General.Retrieve_Name("Select  ItemCode from Item where ItemId =" + Convert.ToInt32(cmbFTCode.SelectedValue) + "  ");


        }

        private void cmbSpecialShortName_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //if(cmbSpecialShortName.SelectedValue != null)
            //{
            //    General.Load_Combo(cmbPartNo, "select I.ItemId,I.CompRefNo from specialprocessdetails SP,item I where SP.SProcessid = " + cmbSpecialShortName.SelectedValue + "  and SP.ItemId = I.ItemId");
            //    General.Load_Combo(cmbFor, "select I.ItemId,I.ItemCode from specialprocessdetails SP,item I where SP.SProcessid = " + cmbSpecialShortName.SelectedValue + " and SP.ItemId = I.ItemId");
                
            //}
        }

        private void cmbPartNo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtQtyReqd_TextChanged_1(object sender, EventArgs e)
        {
            if(General.Val(txtQtyReqd.Text)>0)
            {
                txtQtyProcd.Text = (General.Val(txtQtyReqd.Text) - General.Val(txtQtystk.Text)).ToString();
            }
        }

        private void cmbSpecialShortName_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void cmbSpecialShortName_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) { return; } 
            string text = cmbSpecialShortName.GetItemText(cmbSpecialShortName.Items[e.Index]);
            e.DrawBackground();
            using (SolidBrush br = new SolidBrush(e.ForeColor))
            {
                e.Graphics.DrawString(text, e.Font, br, e.Bounds);
            }
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                toolTip1.Show(text, cmbSpecialShortName, e.Bounds.Right, e.Bounds.Bottom);
            }
            e.DrawFocusRectangle();
        }

        private void cmbSpecialShortName_DropDownClosed(object sender, EventArgs e)
        {
            toolTip1.Hide(cmbSpecialShortName);
        }
    }
  }



