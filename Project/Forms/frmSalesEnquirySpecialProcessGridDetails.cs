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
    public partial class frmSalesEnquirySpecialProcessGridDetails : Form
    {
        clsSalesEnquirySpecialProcessGridDetails objSalesEnquirySpecialProcessGridDetails = new clsSalesEnquirySpecialProcessGridDetails();
        double YearlyQty=0;
        public frmSalesEnquirySpecialProcessGridDetails()
        {
            InitializeComponent();
        }

        private void frmSalesEnquirySpecialProcessGridDetails_Load(object sender, EventArgs e)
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
            clsVSalesEnquirySpecialProcessGridDetails objVGridDetails = new clsVSalesEnquirySpecialProcessGridDetails();

            txtProcessSpecification.Text = " ";
            txtProcessCost.Text = " ";

            txtConsumableCost.Text = "0";
            txtAddOnCost.Text = "0";
            txtProcessCost.Text = "0";
            txtConsumableqty.Text = "0";
            txtConsumableMOQ.Text = "0";
            txtTotSpclProcCost.Text = "0";
            cmbConsumableShelfLIfe.Text = "0";
           

            objSalesEnquirySpecialProcessGridDetails.LoadComboDefaults( cmbConsumableDescription, cmbSpecialShortName, cmbConsumableUnits, cmbProcessVendId,cmbMainProcess);
            General.Load_Combo(cmbVendor, "Select * from Vendor Order by VendName");
            //YearlyQty = General.Retrieve_Id("Select YearlyQty from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId);
            YearlyQty = General.Retrieve_Id("Select FirstYearForecast from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId);
            lblYearlyQty.Text = "Yearly Qty:" + YearlyQty.ToString("0.00");


            if (Variabl.gGridAddOrUpdate == true)
            {
                btnAdd.Text = "&Add";
                Count = General.Retrieve_Id("Select count(*) from SalesEnquirySpecialProcess where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId =" + Variabl.gSalesEnquiryItemId) + 1;
                
                txtSlNo.Text = Count.ToString();
            }
            else
            {
                //For i = 0 To Table.Rows.Count - 1

                btnAdd.Text = "&Update";



                Table = General.Get_DBRec_Details("Select * from SalesEnquirySpecialProcess Where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " and SlNo =" + Variabl.gGridSlNo + " and AssemblyId=" + Variabl.gSalesEnquiryAssyId);

                txtSlNo.Text = Table.Rows[0]["SlNo"].ToString();
               // cmbProcessSlNo.SelectedValue = Table.Rows[0]["SProcessId"];

                if (General.Retrieve_Boolean("Select ProcessType from SpecialProcess Where SProcessId =" + Table.Rows[0]["SProcessId"]) == true)
                {
                    cmbMainProcess.Visible = false;
                    label18.Visible = false;
                    rdbMachiningProcess.Checked = true;
                }
                else
                {
                    cmbMainProcess.Visible = true;
                    label18.Visible = true;
                    rdbSpecialProcess.Checked = true;
                }

                cmbSpecialShortName.SelectedValue = Table.Rows[0]["SProcessId"];
                cmbMainProcess.SelectedValue = General.Retrieve_Id("Select MainProcessId from SpecialProcess Where SProcessId =" + Table.Rows[0]["SProcessId"]);
                txtProcessSpecification.Text = General.Retrieve_Name("Select ProcessSpecification from SpecialProcess Where SProcessId = " + Table.Rows[0]["SProcessId"].ToString());
                txtProcessCost.Text = Convert.ToDouble(Table.Rows[0]["SProcessCost"]).ToString("0.00");  //General.Retrieve_Id("Select ProcessCost from SpecialProcess Where SProcessId = " + Table.Rows[0]["SProcessId"]).ToString();
               // cmbProcessVendId.SelectedValue = Table.Rows[0]["ProcessVendId"];

                chkVendors();

               // objVGridDetails.Set_CheckedItems(chklstSpecialProcess, Convert.ToInt16(txtVendorId.Text.Trim()));
                txtVendorQuoteRef.Text = Convert.ToString(Table.Rows[0]["ProcessVenQuote"]);
                //'objVGridDetails.RFQRef = Convert.ToDouble(cmbRFQRef.Text)                        .......need to confirm about this field
                txtAddOnCost.Text = Convert.ToString(Table.Rows[0]["AddOnCost"]);
                txtAddOnCostComment.Text = Convert.ToString(Table.Rows[0]["AddOnCostRem"]);
               // cmbConsumableDescription.Text = General.Retrieve_Name("Select ItemCode From Item Where ItemId = " +  Table.Rows[0]["ConsumablecDescription"]+ "");
                txtConsumableMOQ.Text = Convert.ToString(Table.Rows[0]["ConsumableMOQ"]);
                cmbConsumableDescription.SelectedValue = Table.Rows[0]["ConsumablecDescription"];
                cmbConsumableUnits.Text = General.Retrieve_Name("Select MeasureUnit from Item where ItemId = " + Table.Rows[0]["ConsumablecDescription"]);
                txtConsumableqty.Text = Convert.ToString(Table.Rows[0]["ConsumableQty"]);
                
                txtConsumableCost.Text = Convert.ToString(Table.Rows[0]["ConsumableCost"]);
                cmbConsumableShelfLIfe.Text = Convert.ToString(Table.Rows[0]["ConsumableSelfLife"]);
                txtTotSpclProcCost.Text = Convert.ToString(Table.Rows[0]["TotalSpclProcCost"]);
                if (General.Retrieve_Boolean("Select ProcessType from SpecialProcess Where SProcessId =" + Table.Rows[0]["SProcessId"]) == true)
                {
                    cmbMainProcess.Visible = false;
                    label18.Visible = false;
                    rdbMachiningProcess.Checked = true;
                }
                else
                {
                    cmbMainProcess.Visible = true;
                    label18.Visible = true;
                    rdbSpecialProcess.Checked = true;
                }
                cmbVendor.SelectedValue = Convert.ToInt32(Table.Rows[0]["RefVendId"]);
                cmbVendorQuotation.SelectedValue = Convert.ToInt32(Table.Rows[0]["RefVendQuoteId"]);

                //txtSlNo.Text = Variabl.gGridSlNo.ToString()

                //Next i
            }

           
            FunCalcTotSpclProcCost();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Add" & General.Chk_Rec_Exist("Select * from SalesEnquirySpecialProcess Where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " and SprocessId = " + cmbSpecialShortName.SelectedValue + " and AssemblyId=" + Variabl.gSalesEnquiryAssyId) == true)
            {
                MessageBox.Show(Form.ActiveForm, " Special Process Name Already Exist For This Part Name", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            

            else
            {

                if (cmbVendorQuotation.SelectedValue == null & Convert.ToDouble(txtProcessCost.Text)>0)
                {
                    MessageBox.Show(Form.ActiveForm, "Please select Quotation!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtProcessCost.Text = "0";
                    cmbVendorQuotation.Focus();
                    return;
                }

                clsVSalesEnquirySpecialProcessGridDetails objVGridDetails = new clsVSalesEnquirySpecialProcessGridDetails();

                objVGridDetails.SlNo = Convert.ToInt32(txtSlNo.Text);
                // objVGridDetails.ProcessSlNo =  Convert.ToInt32(cmbProcessSlNo.Text);
                objVGridDetails.SpecialShortName = cmbSpecialShortName.SelectedValue.ToString();
                objVGridDetails.ProcessSpecification = cmbMainProcess.Text.ToString();
                //objVGridDetails.ProcID = General.Retrieve_Id("Select ProcID from Process where ProcName='"+ cmbMainProcess.Text+"'");
                objVGridDetails.ProcessCost = Convert.ToDouble(txtProcessCost.Text.ToString());
                


                // objVGridDetails.sProcessId = Convert.ToInt32(cmbProcessSlNo.SelectedValue); //General.Retrieve_Id("Select SProcessId from SpecialProcess Where ProcessSlNo='" & cmbProcessSlNo.SelectedText & "'")

                string VendIds = "";

                foreach (object itemChecked in chklstSpecialProcess.CheckedItems)
                {
                    DataRowView castedItem = itemChecked as DataRowView;
                    string val = castedItem["VendId"].ToString();
                    VendIds += val + ",";
                }




                //for (int i = 0; i <= chklstSpecialProcess.CheckedItems; i++)
                //{

                //    if (chklstSpecialProcess.GetItemCheckState(i) == CheckState.Checked )

                //    {

                //        DataRow row;
                //        row = ((DataRowView)this.chklstSpecialProcess.CheckedItems[i]).Row;
                //        string val = (row[this.chklstSpecialProcess.ValueMember]).ToString();
                //        row = null;


                //        //VendIds += chklstSpecialProcess.Items[i].ToString()+ ",";
                //        VendIds += val + ",";

                //    }
                //}


                VendIds = VendIds.TrimEnd(',');
                objVGridDetails.ProcessVendId = VendIds;
                //objVGridDetails.RFQRef = Convert.ToDouble(cmbRFQRef.Text)                        .......need to confirm about this field
                objVGridDetails.VendorQuoteRef = txtVendorQuoteRef.Text;
                objVGridDetails.RefVendId = Convert.ToInt32( cmbVendor.SelectedValue);
                objVGridDetails.RefQuoteId = Convert.ToInt32(cmbVendorQuotation.SelectedValue);
                objVGridDetails.ProcessCost =General.Val(txtProcessCost.Text);
                objVGridDetails.AddOnCost = Convert.ToDouble(txtAddOnCost.Text);
                objVGridDetails.AddOnCostComment = txtAddOnCostComment.Text.Trim();
                objVGridDetails.ConsumableDescription = Convert.ToInt32(cmbConsumableDescription.SelectedValue);
                objVGridDetails.ConsumableUnits = Convert.ToInt32(cmbConsumableUnits.SelectedValue);
                objVGridDetails.ConsumableQty = Convert.ToDouble(txtConsumableqty.Text);
                objVGridDetails.ConsumableCost = Convert.ToDouble(txtConsumableCost.Text);
                if (cmbConsumableShelfLIfe.Text=="")
                    objVGridDetails.ConsumableShelfLIfe = 0;
                else
                    objVGridDetails.ConsumableShelfLIfe = Convert.ToDouble(cmbConsumableShelfLIfe.Text.Trim());
                objVGridDetails.ConsumableMOQ = Convert.ToDouble(txtConsumableMOQ.Text.Trim());
                objVGridDetails.TotalSpclProcCost = Convert.ToDouble(txtTotSpclProcCost.Text.Trim());


                if (btnAdd.Text == "&Add")
                {
                    if (IsValid() == true)
                    {
                        DialogResult res = MessageBox.Show("Do you want to save data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        if (res == DialogResult.Yes)
                        {
                            if (objSalesEnquirySpecialProcessGridDetails.SaveEquirySpecialProcessDetails(objVGridDetails) == true)// && objSalesEnquirySpecialProcessGridDetails.UpdateMainTable(objVGridDetails) == true)
                            {
                                General.Insert_Update_Delete("Update EnquirySalesSub Set SpecialProcessCount = SpecialProcessCount + 1 Where EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gSalesEnquiryItemId);
                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            }
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved. Please try again!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }


                    }
                }
                else if (btnAdd.Text == "&Update")
                {
                    DialogResult res = MessageBox.Show("Do you want to update data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        if (objSalesEnquirySpecialProcessGridDetails.UpdateEquirySpecialProcessDetails(objVGridDetails) == true)// && objSalesEnquirySpecialProcessGridDetails.UpdateMainTable(objVGridDetails) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        }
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
            if (string.IsNullOrEmpty(cmbSpecialShortName.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Special ShortName.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            if (string.IsNullOrEmpty(txtConsumableMOQ.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter MOQ.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            //if (string.IsNullOrEmpty(txtConsumableqty.Text))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please Enter Consumable Qty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    return false;
            //}
            return true;

        }

        private void cmbConsumableDescription_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DataTable table = null;
            if (cmbConsumableDescription.SelectedIndex >= 0)
            {
               
                table = General.Get_DBRec_Details("Select * from Item where ItemId = " + cmbConsumableDescription.SelectedValue + "");
                cmbConsumableUnits.Text  = (table.Rows[0]["MeasureUnit"]).ToString();
                cmbConsumableShelfLIfe.Text = (table.Rows[0]["ConsumableSelfLife"]).ToString();
                
            } 
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        //private void cmbProcessSlNo_SelectedIndexChanged(object sender, EventArgs e)
        //{

        //    DataTable table;
        //   // if (!string.IsNullOrEmpty(cmbProcessSlNo.Text) && cmbProcessSlNo.SelectedIndex > -1 && cmbProcessSlNo.Text != "System.Data.DataRowView")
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
           if (cmbSpecialShortName.SelectedIndex > 0)
            {
                General.Load_Combo(cmbVendor, "Select V.VendId,V.VendName from Vendor V, SubConQuote SQ, SubConQuoteSub SQS Where SQ.VendId=V.VendId and SQ.QuoteId=SQS.QuoteId and SQS.SProcessId = " + cmbSpecialShortName.SelectedValue + " and SQS.ItemId =" + Variabl.gSalesEnquiryItemId);
                table = General.Get_DBRec_Details("Select * from SpecialProcess where SProcessid = '" + cmbSpecialShortName.SelectedValue.ToString() + "'");
                // cmbProcessSlNo.SelectedValue = table.Rows[0]["SProcessId"];
                if (table.Rows.Count != 0)
                {
                    txtProcessSpecification.Text = table.Rows[0]["ProcessSpecification"].ToString();
                    //txtProcessCost.Text = table.Rows[0]["ProcessCost"].ToString();
                  //  General.Load_ComboBox_DispNValue("Select * from Vendor where VendId = (select VendorId from VendorProcessdetails ProcessId = " + cmbSpecialShortName.SelectedValue + ")", chklstSpecialProcess,"VendName","VendId");
                    General.Load_List(chklstSpecialProcess, "Select VendId, VendName from Vendor where VendId in (select VendorId from VendorProcessDetails where ProcessId = " + cmbSpecialShortName.SelectedValue + ")");//, chklstSpecialProcess, "VendName", "VendId");
                }
                
            }

        }

        

        private void cmbConsumableDescription_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtConsumableMOQ_TextChanged(object sender, EventArgs e)
        {
            if (txtConsumableMOQ.Text != "" && txtConsumableMOQ.Text != " ")
            {
             
                FunCalculateConsumableCost();
            }
          
        }

        public void FunCalculateConsumableCost()
        {
            double ConsumptionQty = 0;
            double OrderQty = 0;
            double ConsumableRate = 0;

            if (cmbConsumableShelfLIfe.Text != "" && cmbConsumableShelfLIfe.Text != " " && txtConsumableMOQ.Text != "" && txtConsumableMOQ.Text != " " && cmbConsumableDescription.Text != "" && cmbConsumableDescription.Text != " ")
                {
                    ConsumableRate = General.Retrieve_Id("Select Rate from Item where ItemId = " + cmbConsumableDescription.SelectedValue + "");
                    ConsumptionQty = YearlyQty / (12 / Convert.ToDouble(cmbConsumableShelfLIfe.Text));

                   // OrderQty = (ConsumptionQty / Convert.ToDouble(txtConsumableqty.Text)) % Convert.ToDouble(txtConsumableMOQ.Text);
                    double MOQ = Convert.ToDouble(txtConsumableMOQ.Text);
                    double P = (ConsumptionQty / Convert.ToDouble(txtConsumableqty.Text));
                    double Mod = P % MOQ;
                    if (Mod >0)
                    {
                        string Div = Math.Round(P / MOQ).ToString("0");
                        OrderQty = (Convert.ToDouble(Div) * MOQ) + MOQ;

                    }

                    

                   
                    txtConsumableCost.Text = ((OrderQty / ConsumptionQty) * ConsumableRate).ToString("0.00");
                }
            
            
        }

        private void txtConsumableqty_TextChanged(object sender, EventArgs e)
        {
            if (txtConsumableqty.Text != "" && txtConsumableqty.Text != " ")
            {

                FunCalculateConsumableCost();
            }
        }

        private void txtConsumableMOQ_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtConsumableqty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtAddOnCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void FunCalcTotSpclProcCost()
        {
            if (txtProcessCost.Text != "" && txtProcessCost.Text != " " && txtAddOnCost.Text != "" && txtConsumableCost.Text != "")
            {
                txtTotSpclProcCost.Text = (Convert.ToDouble(txtProcessCost.Text) + Convert.ToDouble(txtAddOnCost.Text) + Convert.ToDouble(txtConsumableCost.Text)).ToString("0.00");


            }
        }

        private void txtProcessCost_TextChanged(object sender, EventArgs e)
        {
            //if (cmbVendorQuotation.SelectedValue == null & General.Retrieve_Id("Select SProcessCost from SalesEnquirySpecialProcess Where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " and SlNo =" + Variabl.gGridSlNo + " and AssemblyId=" + Variabl.gSalesEnquiryAssyId)==0) 
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please select Quotation!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    txtProcessCost.Text = "0";
            //    cmbVendorQuotation.Focus();
            //    return;
            //}
            if (txtProcessCost.Text != "" && txtProcessCost.Text != " ")
            {
                FunCalcTotSpclProcCost();
            }
        }

        private void txtAddOnCostComment_TextChanged(object sender, EventArgs e)
        {
            //if (txtAddOnCostComment.Text != "" && txtAddOnCostComment.Text != " ")
            //{
            //    FunCalcTotSpclProcCost();
            //}
        }

        private void txtConsumableCost_TextChanged(object sender, EventArgs e)
        {
            if (txtConsumableCost.Text != "" && txtConsumableCost.Text != " ")
            {
                FunCalcTotSpclProcCost();
            }
        }

        private void txtAddOnCost_TextChanged(object sender, EventArgs e)
        {
            if (txtAddOnCost.Text != "" && txtAddOnCost.Text != " ")
            {
                FunCalcTotSpclProcCost();
            }
        }

        public void chkVendors()
        {
            string value = General.Retrieve_Name("Select ProcessVendId from SalesEnquirySpecialProcess where EnquiryId = " + Variabl.gSalesEnquiryId +
            " and ItemId = " + Variabl.gSalesEnquiryItemId + " and SlNo =" + Variabl.gGridSlNo +" and AssemblyId =" + Variabl.gSalesEnquiryAssyId);


            string[] Vendors = value.Split(',');

            foreach (string VendId in Vendors)
            {
               // chklstSpecialProcess.SelectedItem = VendorName;
                for (int i = 0; i < chklstSpecialProcess.Items.Count; i++)
                {
                    if (VendId == ((DataRowView)chklstSpecialProcess.Items[i])[0].ToString())
                    {
                        chklstSpecialProcess.SetItemChecked(i, true);
                    }
                }
            }
        }

        private void txtProcessCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtProcessCost_Leave(object sender, EventArgs e)
        {
            txtProcessCost.Text = General.AddZeroInFirstPlace(txtProcessCost.Text);
        }

        private void txtAddOnCost_Leave(object sender, EventArgs e)
        {
            txtAddOnCost.Text = General.AddZeroInFirstPlace(txtAddOnCost.Text);
        }

        private void txtConsumableMOQ_Leave(object sender, EventArgs e)
        {
            txtConsumableMOQ.Text = General.AddZeroInFirstPlace(txtConsumableMOQ.Text);
        }

        private void txtConsumableqty_Leave(object sender, EventArgs e)
        {
            txtConsumableqty.Text = General.AddZeroInFirstPlace(txtConsumableqty.Text);
        }

        private void txtConsumableCost_Leave(object sender, EventArgs e)
        {
            txtConsumableCost.Text = General.AddZeroInFirstPlace(txtConsumableCost.Text);
        }

        private void cmbMainProcess_SelectionChangeCommitted(object sender, EventArgs e)
        {
            General.Load_Combo(cmbSpecialShortName, "Select SProcessId,ProcessName from SpecialProcess Where MainProcessId=" + cmbMainProcess.SelectedValue);
        }

        private void cmbConsumableShelfLIfe_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtTotSpclProcCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void cmbConsumableShelfLIfe_Leave(object sender, EventArgs e)
        {
            cmbConsumableShelfLIfe.Text = General.AddZeroInFirstPlace(cmbConsumableShelfLIfe.Text);
        }

        private void cmbMainProcess_MouseClick(object sender, MouseEventArgs e)
        {
            //if(rdbMachiningProcess.Checked==false & rdbSpecialProcess.Checked==false)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please select Process Type!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    rdbMachiningProcess.Focus();
            //    return;
            //}
        }

        private void rdbMachiningProcess_Click(object sender, EventArgs e)
        {
            if (rdbMachiningProcess.Checked == false & rdbSpecialProcess.Checked == false)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Process Type!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                rdbMachiningProcess.Focus();
                return;
            }
        }

        private void rdbSpecialProcess_Click(object sender, EventArgs e)
        {
            if (rdbMachiningProcess.Checked == false & rdbSpecialProcess.Checked == false)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Process Type!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                rdbSpecialProcess.Focus();
                return;
            }
        }

       
 
        private void rdbMachiningProcess_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbMachiningProcess.Checked == true)
            {
                cmbMainProcess.Visible = true;
                label18.Visible = true;
                General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=1 Order by ProcName");
                General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=1 order by ProcessName");
                }
                
            }

        private void rdbSpecialProcess_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbSpecialProcess.Checked == true)
            {
                cmbMainProcess.Visible = true;
                label18.Visible = true;
                General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=0 Order by ProcName");
                General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=0 order by ProcessName");
                
            }
        }

        private void cmbSpecialShortName_SelectionChangeCommitted(object sender, EventArgs e)
        {
            General.Load_List(chklstSpecialProcess, "Select VendId, VendName from Vendor where VendId in (select VendorId from VendorProcessDetails where ProcessId = " + cmbSpecialShortName.SelectedValue + ")");//, chklstSpecialProcess, "VendName", "VendId");
            if (Variabl.gGridAddOrUpdate == true)
            {
               DataTable Table = new DataTable();
               //cmbMainProcess.SelectedValue = General.Retrieve_Id("Select MainProcessId from SpecialProcess Where SProcessid=" + cmbSpecialShortName.SelectedValue);
               General.Load_Combo(cmbVendor, "Select V.VendId,V.VendName from Vendor V, SubConQuote SQ, SubConQuoteSub SQS Where SQ.VendId=V.VendId and SQ.QuoteId=SQS.QuoteId and SQS.SProcessId = " + cmbSpecialShortName.SelectedValue + " and SQS.ItemId =" + Variabl.gSalesEnquiryItemId);
               Table = General.Get_DBRec_Details("Select * from salesenquiryspecialprocess where SProcessId=" + cmbSpecialShortName.SelectedValue + " and ItemId =" + Variabl.gSalesEnquiryItemId + " and AssemblyId =" + Variabl.gSalesEnquiryAssyId + " Order by EnquiryId Desc Limit 1");
                    if (Table.Rows.Count > 0)
                    {
                        txtAddOnCost.Text = Convert.ToString(Table.Rows[0]["AddOnCost"]);
                        txtAddOnCostComment.Text = Convert.ToString(Table.Rows[0]["AddOnCostRem"]);
                        //cmbConsumableDescription.SelectedValue = Convert.ToString(Table.Rows[0]["SpecialToolCost"]);
                       // cmbConsumableUnits.Text = Convert.ToString(Table.Rows[0]["SpecialToolCostComment"]);
                        txtConsumableMOQ.Text = Convert.ToString(Table.Rows[0]["ConsumableMOQ"]);
                        txtConsumableqty.Text = Convert.ToString(Table.Rows[0]["ConsumableQty"]);
                        txtConsumableCost.Text = Convert.ToString(Table.Rows[0]["ConsumableCost"]);
                        cmbConsumableShelfLIfe.Text = Convert.ToString(Table.Rows[0]["ConsumableSelfLife"]);



                    }
                }
            }
       
        private void cmbVendor_SelectionChangeCommitted(object sender, EventArgs e)
        {
            General.Load_Combo(cmbVendorQuotation, "Select SQ.QuoteId,SQ.QuoteNo from SubConQuote SQ, SubConQuoteSub SQS Where SQ.QuoteId=SQS.QuoteId and SQ.VendId = " + cmbVendor.SelectedValue + 
                " and SQS.SProcessId = " + cmbSpecialShortName.SelectedValue + " and SQS.ItemId =" + Variabl.gSalesEnquiryItemId);
        }

        private void cmbVendorQuotation_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtProcessCost.Text = General.Retrieve_Double("Select SQS.Rate from SubConQuote SQ, SubConQuoteSub SQS Where SQ.QuoteId=SQS.QuoteId and SQ.VendId = " + cmbVendor.SelectedValue +
                " and SQS.SProcessId = " + cmbSpecialShortName.SelectedValue + " and SQS.ItemId =" + Variabl.gSalesEnquiryItemId).ToString("0.00");
        }

        
    }
}
