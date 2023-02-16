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
    public partial class frmSubConRfqGridDetails : Form
    {

        clsSubConRfqGridDetails objSubConRfqGridDetails = new clsSubConRfqGridDetails();
        clsVSubConRfqGridDeatils objVSubConRfqGridDetails = new clsVSubConRfqGridDeatils();
        public int ItemId { get; set; }
        public double Qty { get; set; }
        public double BatchQty { get; set; }
        public int SLNO { get; set; }
        public string Uom { get; set; }
        public string ItemName { get; set; }
        public int ProcID { get; set; }
        public string Process { get; set; }
        public int SProcessid { get; set; }
        public string SpecialProcess { get; set; }
        public int SelectProcess { get; set; }

        public int FTPartcode { get; set; }

        public int ForPartNoId { get; set; }


        public frmSubConRfqGridDetails()
        {
            InitializeComponent();
        }

        private void frmPurchRfqGridDetails_Load(object sender, EventArgs e)
        {

            ClearFields();
            LoadDefaults();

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
            //Variabl.gSubConRfqEnquiryId = General.Retrieve_Id("Select RefEnquiryId from SubConRFQ Where RfqId = " + Variabl.gPRfqId);
            objSubConRfqGridDetails.LoadComboDefaults(CmbItemName, cmbPartNo, cmbUOM, cmbMainProcess, cmbSpecialShortName,cmbFTCode);
            
            txtQty.Text = "0";
            txtBatchQty.Text = "0";
            cmbUOM.Text = "";
            //CmbItemName.Text = "";
            cmbPartNo.Text = "";
            if(Variabl.gProcessId == 2)
            {
                cmbMainProcess.Enabled = false;
            }
            else
            {
                cmbMainProcess.Enabled = true;
            }


           
            if (Variabl.gGridAddOrUpdate == true)
            {

                btnAdd.Text = "&Add";
                txtSlNo.Text = (Variabl.gPGridSlNo + 1).ToString();
            }
            else
            {

                DataTable Table = General.Get_DBRec_Details("Select * from subconrfqsub where RfqId = " + Variabl.gPRfqId + " and  SlNo = " + Variabl.gPGridSlNo + " and ItemId=" + Variabl.gPGridRowItemId + " ");
                btnAdd.Text = "&Update";
                txtSlNo.Text = Variabl.gPGridSlNo.ToString();
                //cmbPartNo.Text = General.Retrieve_Name("Select ItemCode from Enquiryitem Where ItemId = " + Table.Rows[0]["ItemId"] + " ");
                //CmbItemName.Text = General.Retrieve_Name("Select ItemName from Enquiryitem Where ItemId = " + Table.Rows[0]["ItemId"] + " ");
                // General.Load_Combo(cmbPartNo, "Select I.ItemId,I.ItemCode from Item I,ProjectItemDetails P Where P.ProjectId=" + Variabl.gRFQId +
                //" and P.PartId=I.ItemId Order by ItemCode");
                General.Load_Combo(cmbPartNo,"select ItemId,ItemCode from Item ");
                cmbPartNo.SelectedValue =  Table.Rows[0]["ItemId"];
                cmbPartNo_SelectionChangeCommitted(null, null);
                CmbItemName.SelectedValue = Table.Rows[0]["ItemId"];
                txtQty.Text = Convert.ToString(Table.Rows[0]["Qty"]);
                txtBatchQty.Text = Convert.ToString(Table.Rows[0]["BatchQty"]);
                cmbUOM.Text = Convert.ToString(Table.Rows[0]["UOM"]);

             
                //cmbMainProcess.Text = General.Retrieve_Name("Select ProcName from Process Where ProcID = " + Table.Rows[0]["ProcID"] + " ");
                //cmbSpecialShortName.Text = General.Retrieve_Name("Select ProcessName from SpecialProcess Where SProcessid = " + Table.Rows[0]["SProcessid"] + " ");

                cmbMainProcess.SelectedValue = General.Retrieve_Id("Select MainProcessId from SpecialProcess Where SProcessid=" + Convert.ToInt32(Table.Rows[0]["SProcessid"]));
                cmbMainProcess_SelectionChangeCommitted(null, null);
                cmbSpecialShortName.SelectedValue = Convert.ToInt32(Table.Rows[0]["SProcessid"]);
                //cmbFTCode.SelectedValue = Convert.ToString(General.Retrieve_Name("select ItemId,CompRefNo from Item where ItemId = " + Variabl.gPGridRowItemId + " "));
                cmbFTCode.SelectedValue = Variabl.gForPartNoId;

               
            }
        }
        
        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (isvalid() == true)
                {


                    //if (!string.IsNullOrEmpty(cmbPartNo.Text))
                    //{
                    //    if (Variabl.gRefCustEnqNo > 0)
                    //    {
                    //        ItemId = General.Retrieve_Id("Select ItemId from EnquiryItem where ItemCode ='" + cmbPartNo.Text + "'");
                    //        ItemName = (General.Retrieve_Name("Select ItemName from EnquiryItem where ItemCode ='" + cmbPartNo.Text + "'").ToString());
                    //    }
                    //    else
                    //    {
                        //}
                        
                        ItemId = General.Retrieve_Id("Select ItemId from Item where ItemCode ='" + cmbPartNo.Text + "'");
                        ItemName = (General.Retrieve_Name("Select ItemName from Item where ItemCode ='" + cmbPartNo.Text + "'").ToString());
                        
                        Qty = Convert.ToDouble(txtQty.Text);
                        BatchQty = Convert.ToDouble(txtBatchQty.Text);
                        SLNO = Convert.ToInt32(txtSlNo.Text);
                        Uom = (cmbUOM.Text);

                        if (Variabl.gProcessId == 2)
                        {
                            SProcessid = Convert.ToInt32(cmbSpecialShortName.SelectedValue);
                        }
                        else
                        {
                            ProcID = Convert.ToInt32(cmbMainProcess.SelectedValue);
                            SProcessid = Convert.ToInt32(cmbSpecialShortName.SelectedValue);
                        }
                        //ProcID = General.Retrieve_Id("Select ProcID from Process where ProcName ='" + cmbMainProcess.Text + "'");
                        //SProcessid = General.Retrieve_Id("Select SProcessid from SpecialProcess where ProcessName ='" + cmbSpecialShortName.Text + "'");
                        //Process = (General.Retrieve_Name("select ProcName from Process Where ProcID= '" + cmbMainProcess.SelectedValue + "'").ToString());
                        //SpecialProcess = (General.Retrieve_Name("select ProcessName from SpecialProcess Where SProcessid='" + cmbSpecialShortName.SelectedValue + "'").ToString());

                        ForPartNoId = Convert.ToInt32(cmbFTCode.SelectedValue);
                        
                        //if (rdbMachiningProcess.Checked == true)
                        //{
                        //    SelectProcess = 1;
                        //}

                        //if (rdbSpecialProcess.Checked == true)
                        //{
                        //    SelectProcess = 2;
                        //}
                    //}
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
            if (string.IsNullOrEmpty(cmbPartNo.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Part No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbPartNo.Enabled == true)
                {
                    cmbPartNo.Focus();
                }
                return false;
            }
            else if (string.IsNullOrEmpty(txtQty.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Qty .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                return false;
            }
            else if (string.IsNullOrEmpty(cmbUOM.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Unit Price .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //if (txtUnitPrice.Enabled == true)
                //{
                //    txtUnitPrice.Focus();
                //}
                return false;
            }
           
            else if (string.IsNullOrEmpty(cmbSpecialShortName.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Specail process .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (Variabl.gProcessId != 2)
            {
                if (string.IsNullOrEmpty(cmbMainProcess.Text))
                {
                    MessageBox.Show(Form.ActiveForm, "Please Select Main process .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    return false;
                }
                return true;
            }
            //else if (General.Chk_Rec_Exist("Select * from subconrfqsub Where RfqId =  " + Variabl.gPRfqId + " and ItemId = " + Variabl.gPGridRowItemId + "") == true && Variabl.gGridAddOrUpdate == true)
            //{
            //    MessageBox.Show(Form.ActiveForm, "  Part Name Already Exist For this RFQ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    return false;
            //}
            else
            {
                return true;
            }


        }

        private void btnQuit_Click(object sender, EventArgs e)
        {


            General.CloseForm(this);
            ItemId = 0;
        }


        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void cmbPartNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(cmbPartNo.Text) && cmbPartNo.SelectedIndex > -1 && cmbPartNo.Text != "System.Data.DataRowView")
            {
                if (Variabl.gRefCustEnqNo > 0)
                {
                    DataTable Table = General.Get_DBRec_Details("Select * from EnquiryItem where ItemCode ='" + cmbPartNo.Text + "'");
                    CmbItemName.SelectedValue = Convert.ToInt32( Table.Rows[0]["ItemId"].ToString());
                    cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();
                }
                else
                {
                    DataTable Table = General.Get_DBRec_Details("Select * from Item where ItemCode ='" + cmbPartNo.Text + "'");
                    CmbItemName.SelectedValue = Convert.ToInt32(Table.Rows[0]["ItemId"].ToString());
                    cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();
                }
                
            }

        }

        private void rdbMachiningProcess_Click(object sender, EventArgs e)
        {
            //if (rdbMachiningProcess.Checked == false & rdbSpecialProcess.Checked == false)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please select Process Type!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    rdbMachiningProcess.Focus();
            //    return;
            //}
        }

        private void rdbSpecialProcess_Click(object sender, EventArgs e)
        {
            //if (rdbMachiningProcess.Checked == false & rdbSpecialProcess.Checked == false)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please select Process Type!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    rdbSpecialProcess.Focus();
            //    return;
            //}
        }

        private void rdbMachiningProcess_CheckedChanged(object sender, EventArgs e)
        {
            //if (rdbMachiningProcess.Checked == true)
            //{
            //    cmbMainProcess.Visible = true;
            //    label18.Visible = true;
            //    General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=1 Order by ProcName");
            //    General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=1 order by ProcessName");
            //}
        }

        private void rdbSpecialProcess_CheckedChanged(object sender, EventArgs e)
        {
            //if (rdbSpecialProcess.Checked == true)
            //{
            //    cmbMainProcess.Visible = true;
            //    label18.Visible = true;
            //    General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=0 Order by ProcName");
            //    General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=0 order by ProcessName");
               
               
            //}
        }

        private void cmbMainProcess_SelectionChangeCommitted(object sender, EventArgs e)
        {

          
            //int itemid = General.Retrieve_Id("select ItemId from rc_op_ref where ItemId = " + cmbPartNo.SelectedValue + "  ");
            //if ((itemid).ToString() == "")
            //{
            //    General.Load_Combo(cmbSpecialShortName, "Select SProcessId,ProcessName from SpecialProcess Where MainProcessId=" + cmbMainProcess.SelectedValue);
            //}
            //else
            //{

            //    General.Load_Combo(cmbSpecialShortName, "select S.SProcessid,S.ProcessName from specialprocess S where  S.SProcessid in( select OPId from rc_op_ref where ItemId = "+cmbPartNo.SelectedValue+"  ) and S.MainProcessId = "+cmbMainProcess.SelectedValue+"");
            //}
            if(Variabl.gProcessId == 1)
            {

                General.Load_Combo(cmbSpecialShortName, "select SP.SProcessid,SP.ProcessName from SpecialProcess SP , vendorprocessdetails VD,process P Where    SP.SProcessid = VD.ProcessId  and VD.VendorId=" + Variabl.gVendId + " and SP.MainProcessId =P.ProcID and SP.MainProcessId = " + cmbMainProcess.SelectedValue + "  order by SP.ProcessName");

            }
            if (Variabl.gProcessId == 2)
            {

               // General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=0 and MainProcessId=" + cmbMainProcess.SelectedValue + " order by ProcessName");
            }
            if (Variabl.gProcessId == 3)
            {

                General.Load_Combo(cmbSpecialShortName, "select SP.SProcessid,SP.ProcessName from SpecialProcess SP , vendorprocessdetails VD,process P Where    SP.SProcessid = VD.ProcessId  and VD.VendorId=" + Variabl.gVendId + " and SP.MainProcessId =P.ProcID and SP.MainProcessId = " + cmbMainProcess.SelectedValue + "  order by SP.ProcessName");
            }
                //General.Load_Combo(cmbSpecialShortName, "select S.SProcessid, S.ProcessName from Specialprocess S,Process P,rc_op_ref RC where S.MainProcessId = " + cmbMainProcess.SelectedValue + " and S.SProcessid = RC.OPId and RC.ItemId = " + cmbPartNo.SelectedValue + "");

                //General.Load_Combo(cmbFTCode, "select SProcessid,CONCAT('FT-S-',LPAD(FTCode,6,0)) from SpecialProcess Where MainProcessId=" + cmbMainProcess.SelectedValue);
            }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            try
            {
                if (isvalid() == true)
                {
                
                    if (!string.IsNullOrEmpty(cmbPartNo.Text))
                    {
                        ItemId = General.Retrieve_Id("Select ItemId from EnquiryItem where ItemCode ='" + cmbPartNo.Text + "'");
                        ItemName = (General.Retrieve_Name("Select ItemName from EnquiryItem where ItemCode ='" + cmbPartNo.Text + "'").ToString());
                        Qty = Convert.ToDouble(txtQty.Text);
                        BatchQty = Convert.ToDouble(txtQty.Text);
                        SLNO = Convert.ToInt32(txtSlNo.Text);
                        Uom = (cmbUOM.Text);
                        if(Variabl.gProcessId == 2)
                        {
                            SProcessid = Convert.ToInt32(cmbSpecialShortName.SelectedValue);
                        }
                        ProcID = Convert.ToInt32(cmbMainProcess.SelectedValue);
                        SProcessid = Convert.ToInt32(cmbSpecialShortName.SelectedValue);
                        //ProcID = General.Retrieve_Id("Select ProcID from Process where ProcName ='" + cmbMainProcess.Text + "'");
                        //SProcessid = General.Retrieve_Id("Select SProcessid from SpecialProcess where ProcessName ='" + cmbSpecialShortName.Text + "'");
                        //Process = (General.Retrieve_Name("select ProcName from Process Where ProcID= '" + cmbMainProcess.SelectedValue + "'").ToString());
                        //SpecialProcess = (General.Retrieve_Name("select ProcessName from SpecialProcess Where SProcessid='" + cmbSpecialShortName.SelectedValue + "'").ToString());
                        //if (rdbMachiningProcess.Checked == true)
                        //{
                        //    SelectProcess = 1;
                        //}

                        //if (rdbSpecialProcess.Checked == true)
                        //{
                        //    SelectProcess = 2;
                        //}
                    }
                    Variabl.gAddNewRecord = true;
                    this.Close();
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }

        }

        private void cmbSpecialShortName_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //if (Convert.ToInt32(cmbSpecialShortName.SelectedValue) > 0)
            //{
               // cmbFTCode.SelectedValue = cmbSpecialShortName.SelectedValue;
            //}
        }

        private void cmbFTCode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            
            CmbItemName.Text = General.Retrieve_Name("Select  ItemName from Item where ItemId =" + Convert.ToInt32 (cmbFTCode.SelectedValue) + "  ");
            cmbPartNo.Text = General.Retrieve_Name("Select  ItemCode from Item where ItemId =" + Convert.ToInt32(cmbFTCode.SelectedValue) + "  ");
            //General.Load_Combo(CmbItemName, "Select ItemId,ItemName from Item where ItemId = " + Convert.ToInt32(cmbFTCode.SelectedValue) + "  Order by ItemName");
            //CmbItemName.Text = General.Retrieve_Name("Select  ItemName from Item where ItemId ="+ cmbFTCode.SelectedValue +"   Order by ItemName ");
            ////CmbItemName.SelectedValue = cmbFTCode.SelectedValue;
            //int gcode = General.Retrieve_Id("select CategoryCode from category where CategoryName like 'COMPONENT%' ");
            //General.Load_Combo(cmbPartNo, "Select ItemId,ItemCode from Item  where ItemId = " + gcode + "   Order by ItemCode");
            //cmbPartNo.SelectedValue = cmbFTCode.SelectedValue;
            //General.Load_Combo(cmbPartNo, "Select ItemId,ItemCode from Item  where ItemId = " + Convert.ToInt32(cmbFTCode.SelectedValue) + "   Order by ItemCode");

            //int itemid = General.Retrieve_Id("select ItemId from rc_op_ref where ItemId = " + cmbFTCode.SelectedValue + "  ");
            //if((itemid).ToString()=="")
            //{
            //General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=0 Order by ProcName");
            //}
            //else
            //{
            //General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process P Where P.ProcID in (Select RC.OPId from rc_op_ref RC where RC.ItemId =" + Convert.ToInt32(cmbPartNo.SelectedValue) + " )  and ProcessType=0 Order by ProcName");

            //}
            if (Variabl.gProcessId == 1)
            {
                cmbMainProcess.Visible = true;
                General.Load_Combo(cmbMainProcess, "select P.ProcID,P.ProcName from Process P,vendorprocessdetails VD,specialprocess SP Where   VD.VendorId =" + Variabl.gVendId + " and VD.ProcessId =SP.SProcessid and SP.MainProcessId = P.ProcID  Order by ProcName");
                //it is loaded as chethan sir requirement and loading it by vendorId with vendor form.... 23/10/2021 

                //General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=1 Order by ProcName");
                //General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessSpecification from SpecialProcess Where ProcessType=1 order by ProcessName");

            }

            if (Variabl.gProcessId == 2)
            {
                cmbSpecialShortName.Visible = true;

                cmbMainProcess.Enabled = false;
                label18.Enabled = false;
                General.Load_Combo(cmbSpecialShortName, "select S.SProcessid,CONCAT(P.ProcName,':',S.ProcessName) As ProcessName from rc_op_ref RCF,specialprocess S,process P where RCF.OPId = S.SProcessid and RCF.ItemId = " + cmbFTCode.SelectedValue + " and P.ProcID = S.MainProcessId and P.ProcessType = 0");

                // General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=0 Order by ProcName");
                //General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=0 order by ProcessName");
            }

            if (Variabl.gProcessId == 3)
            {
                //cmbSpecialShortName.Visible = true;
                General.Load_Combo(cmbMainProcess, "select P.ProcID,P.ProcName from Process P,vendorprocessdetails VD,specialprocess SP Where   VD.VendorId =" + Variabl.gVendId + " and VD.ProcessId =SP.SProcessid and SP.MainProcessId = P.ProcID  Order by ProcName");
                //General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=2 Order by ProcName");
                //General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessSpecification from SpecialProcess Where MainProcessId in (select ProcId from Process Where ProcessType=2) order by ProcessName");
            }
            //if (Convert.ToInt32(cmbFTCode.SelectedValue) > 0)
            //{
            //    cmbSpecialShortName.SelectedValue = cmbFTCode.SelectedValue;
            //}
        }

        private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            General.Load_Combo(CmbItemName, "Select ItemId,ItemName from Item where ItemId = " + Convert.ToInt32(cmbPartNo.SelectedValue) + "  Order by ItemName");
            //General.Load_Combo(cmbFTCode, " Select ItemId, CompRefNo from Item where ItemId = " + Convert.ToInt32(cmbPartNo.SelectedValue) + " Order by CompRefNo ");
            General.Load_Combo(cmbFTCode, "Select ItemId,CompRefNo from Item where ItemId =(select ForPartNoId from outsourcingindentsub where IndentId=" + Variabl.gIndentId + ")");

            //int itemid = General.Retrieve_Id("select ItemId from rc_op_ref where ItemId = " + cmbPartNo.SelectedValue + " ");
            //if((itemid).ToString()=="")
            //{
            //General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=0 Order by ProcName");
            //}
            //else
            //{
            //General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process P Where P.ProcID in (Select RC.OPId from rc_op_ref RC where RC.ItemId =" + Convert.ToInt32(cmbPartNo.SelectedValue) + " )  and ProcessType=0 Order by ProcName");

            //}
            if (Variabl.gProcessId == 1)
            {
                cmbMainProcess.Visible = true;

                General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=1 Order by ProcName");
                //General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessSpecification from SpecialProcess Where ProcessType=1 order by ProcessName");

            }

            if (Variabl.gProcessId == 2)
            {
                cmbSpecialShortName.Visible = true;
                
                cmbMainProcess.Enabled = false;
                label18.Enabled = false;
                General.Load_Combo(cmbSpecialShortName, "select S.SProcessid,CONCAT(P.ProcName,':',S.ProcessName) As ProcessName from rc_op_ref RCF,specialprocess S,process P where RCF.OPId = S.SProcessid and RCF.ItemId = " + cmbPartNo.SelectedValue + " and P.ProcID = S.MainProcessId and P.ProcessType = 0");
                
                // General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=0 Order by ProcName");
                //General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=0 order by ProcessName");
            }

            if (Variabl.gProcessId == 3)
            {
                //cmbSpecialShortName.Visible = true;

                General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=2 Order by ProcName");
                //General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessSpecification from SpecialProcess Where MainProcessId in (select ProcId from Process Where ProcessType=2) order by ProcessName");
            }


        }
    }
}

