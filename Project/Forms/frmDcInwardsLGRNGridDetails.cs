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
    public partial class frmDcInwardsLGRNGridDetails : Form
    {

        clsDcInwardsLGRNGridDetails objDcInwardsLGRNGridDetails = new clsDcInwardsLGRNGridDetails();
        clsVDCInwardsLGRNGriddeatils objVDCInwardsLGRNGriddeatils = new clsVDCInwardsLGRNGriddeatils();

        
        public bool Add = false;

        
        public int ItemIdIn { get; set; }
        public string BatchNo { get; set; }
        public string RawMaterial  { get; set; }
        public int QtyIn { get; set; }
        public double Width { get; set; }
        public double Thickness { get; set; }
        public double Difference { get; set; }
        public double Rate { get; set; }
        public double QtyOut { get; set; }
        public int ItemIdOut { get; set; }
        public string WoNo { get; set; }
        public string Remarks { get; set; }
        public DateTime TargetDate { get; set; }
        public double PoBalQTy { get; set; }
        public double BalQtyForRCPlanning { get; set; }
        public double BalQTyOut { get; set; }
        public double rejQty { get; set; }
        public int ItemSlNo { get; set; }
        public string CustomerWoNo { get; set; }
        public int SLNO { get; set; }

        public int ForPartId { get; set; }

        public string ComponentSlno { get; set; }











        public frmDcInwardsLGRNGridDetails()
        {
            InitializeComponent();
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

            //txtSlNo.Text = "";
            //cmbItemCodeIN.Text = "";
            //txtQtyIn.Text = "0";
            //txtBatchNo.Text = "";
            //txtRawMaterial.Text = "";
            //txtWidth.Text = "0";
            //txtThickness.Text = "0";
            //txtDifference.Text = "0";
            //txtRate.Text = "0";
            //txtItemCodeOUT.Text = "";
            //txtQtyOut.Text = "0";
            //txtWoNo.Text = "";
            //txtRemarks.Text = "";
            //dtptargetDate.Value = DateTime.Now;
            //txtPoBalQTy.Text = "0";
            //txtBalQtyOut.Text = "0";
            //txtRejQty.Text = "0";
            //txtItemSlNo.Text = "0";
            //txtCustomerWoNo.Text = "";   
        }

        private void frmDcInwardsLGRNGridDetails_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();
        }
        private void LoadDefaults()
        {

            objDcInwardsLGRNGridDetails.LoadComboDefaults(cmbItemCodeIN, cmbItemCodeOut);

            if (Variabl.gGridAddOrUpdate == true)
            {
                //int Count;
                btnAdd.Text = "&Add";
                txtSlNo.Text = (Variabl.gGridSlNo + 1).ToString();
                //Count = Variabl.gGridSlNo + 1;
                //Count = General.Retrieve_Id("Select count(*) from Purchase where InvId = " +Variabl.gGridSlNo+ " ") + 1;
                //txtSlNo.Text = Count.ToString();
                //txtRefPo.Text = Variabl.gGrngridchildPoNo.ToString();
                txtDcId.Text = Variabl.gGrngridchildDcId.ToString();
              
              //////txtDcId.Text = Variabl.gGrngridchildInvId.ToString();
               
               
              //  txtBatchNo.Text = "BtchNo" + Variabl.gGrngridchildDcId;
              //  DataTable Table = General.Get_DBRec_Details("Select * from LabPosub where PoId = " + PID + " ");
              //  string ItemId = Convert.ToString(Table.Rows[0]["ItemId"]);
              //  txtRawMaterial.Text = ItemId.ToString();
              //  DataTable TableA = General.Get_DBRec_Details("Select * from LabPosub where PoId = " + PID + " And ItemId=" + ItemId + " ");
              //  txtPoBalQTy.Text = Convert.ToString(TableA.Rows[0]["QtyToReci"]);
               
              //  txtRate.Text = Convert.ToString(TableA.Rows[0]["Rate"]);

                cmbItemCodeIN.Text = "";
                txtQtyIn.Text = "0";
                txtBatchNo.Text = "";
                txtRawMaterial.Text = "";
                txtWidth.Text = "0";
                txtThickness.Text = "0";
                txtDifference.Text = "0";
               // txtRate.Text = "0";
                cmbItemCodeOut.Text = "";
                txtQtyOut.Text = "0";
                txtWoNo.Text = "";
                txtRemarks.Text = "";
                dtptargetDate.Value = DateTime.Now;
                txtPoBalQTy.Text = "0";
                //txtBalQtyForRCPlanning.Text = "0";
                txtBalQtyOut.Text = "0";
               // txtRejQty.Text = "0";
                txtItemSlNo.Text = "0";
                txtCustomerWoNo.Text = "";
                txtComponentSlno.Text = "";


            }

            else
            {
                int SlNo = Variabl.gGridSlNo;
                double SlNo_Out = SlNo + 0.01;
                DataTable Table = General.Get_DBRec_Details("Select * from DCIncomingSub where DcId = " + Variabl.gGrngridchildDcId + " and SlNo in ("+ SlNo+","+ SlNo_Out+") ");
                btnAdd.Text = "&Update";
                for(int i = 0; i < Table.Rows.Count; i++)
                {
                    double SlNo_Int = Convert.ToDouble(Table.Rows[i]["SlNo"]);
                    if (Convert.ToInt32(Table.Rows[i]["SlNo"]) == SlNo_Int)
                    {
                        txtSlNo.Text = Variabl.gGridSlNo.ToString();
                        cmbItemCodeIN.SelectedValue = Convert.ToInt32(Convert.IsDBNull(Table.Rows[i]["ForPartId"]) ? "0" : Table.Rows[i]["ForPartId"]);
                        txtQtyIn.Text = (Convert.IsDBNull(Table.Rows[i]["QtyIN"]) ? "0" : Table.Rows[i]["QtyIN"]).ToString();
                        txtRemarks.Text = (Convert.IsDBNull(Table.Rows[i]["DcRowRem"]) ? "" : Table.Rows[i]["DcRowRem"]).ToString();
                        txtBatchNo.Text = (Convert.IsDBNull(Table.Rows[i]["BatchNo"]) ? "" : Table.Rows[i]["BatchNo"]).ToString();
                        txtWoNo.Text = (Convert.IsDBNull(Table.Rows[i]["WONo"]) ? "" : Table.Rows[i]["WONo"]).ToString();
                        txtCustomerWoNo.Text = (Convert.IsDBNull(Table.Rows[i]["CustomerWONo"]) ? "" : Table.Rows[i]["CustomerWONo"]).ToString();
                        txtComponentSlno.Text = (Convert.IsDBNull(Table.Rows[0]["ComponentSlNo"]) ? "" : Table.Rows[0]["ComponentSlNo"]).ToString();
                    }
                    else
                    {
                    //    dRow["SlNo"] = table.Rows[i]["SlNo"]; // Convert.IsDBNull(table.Rows[i]["SlNo"]) ? "0" : 
                    //dRow["ItemId"] = Convert.ToInt32(Convert.IsDBNull(table.Rows[i]["ItemId"]) ? "0" : table.Rows[i]["ItemId"]);
                    //dRow["ItemCodeOUT"] = General.Retrieve_Name("select ItemCode from Item where ItemId =" + Convert.ToInt32(table.Rows[i]["ItemId"])).ToString();
                    //dRow["Qty"] = Convert.ToDouble(Convert.IsDBNull(table.Rows[i]["Qty"]) ? "0" : (table.Rows[i]["Qty"]));

                    //dRow["BalQty"] = Convert.ToDouble(Convert.IsDBNull(table.Rows[i]["BalQty"]) ? "0" : table.Rows[i]["BalQty"]);
                    //dRow["TargetDate"] = Convert.ToDateTime(Convert.IsDBNull(table.Rows[i]["TargetDate"]) ? "0" : table.Rows[i]["TargetDate"]);
                    //dRow["RawMaterialDtls"] = Convert.ToString(Convert.IsDBNull(table.Rows[i]["RawMaterialDtls"]) ? "0" : table.Rows[i]["RawMaterialDtls"]);
                    //dRow["Width"] = Convert.ToDouble(Convert.IsDBNull(table.Rows[i]["Width"]) ? "0" : table.Rows[i]["Width"]);
                    //dRow["Thickness"] = Convert.ToDouble(Convert.IsDBNull(table.Rows[i]["Thickness"]) ? "0" : table.Rows[i]["Thickness"]);
                    //dRow["Difference"] = Convert.ToDouble(Convert.IsDBNull(table.Rows[i]["Difference"]) ? "0" : table.Rows[i]["Difference"]);
                    //dRow["SlNoOfWONo"] = Convert.ToString(Convert.IsDBNull(table.Rows[i]["SlNoOfWONo"]) ? "0" : table.Rows[i]["SlNoOfWONo"]);
                    //dRow["CustomerWONo"] = Convert.ToString(Convert.IsDBNull(table.Rows[i]["CustomerWONo"]) ? "0" : table.Rows[i]["CustomerWONo"]);
                    ////dRow["PORate"] = ;
                    //int POId = General.Retrieve_Id("Select POId from LabPO where PONo = '" + objVDcInwardsLGRN.PONo + "'");
                        cmbItemCodeOut.SelectedValue = Convert.ToInt32(Convert.IsDBNull(Table.Rows[i]["ForPartId"]) ? "0" : Table.Rows[i]["ForPartId"]);
                         txtQtyOut.Text = (Convert.IsDBNull(Table.Rows[i]["Qty"]) ? "0" : (Table.Rows[i]["Qty"])).ToString();
                        txtBalQtyOut.Text = (Convert.IsDBNull(Table.Rows[i]["BalQty"]) ? "0" : Table.Rows[i]["BalQty"]).ToString();
                        dtptargetDate.Value = Convert.ToDateTime(Convert.IsDBNull(Table.Rows[i]["TargetDate"]) ? "0" : Table.Rows[i]["TargetDate"]);
                        txtRawMaterial.Text = (Convert.IsDBNull(Table.Rows[i]["RawMaterialDtls"]) ? "0" : Table.Rows[i]["RawMaterialDtls"]).ToString();
                        txtWidth.Text = Convert.ToString(Table.Rows[0]["Width"]);
                        txtThickness.Text = Convert.ToString(Table.Rows[0]["Thickness"]);
                        txtDifference.Text = Convert.ToString(Table.Rows[0]["Difference"]);
                        txtItemSlNo.Text = (Convert.IsDBNull(Table.Rows[0]["SlNoOfWONo"]) ? "" : Table.Rows[0]["SlNoOfWONo"]).ToString();
                        txtWoNo.Text = (Convert.IsDBNull(Table.Rows[0]["WONo"]) ? "" : Table.Rows[0]["WONo"]).ToString();
                        txtComponentSlno.Text = (Convert.IsDBNull(Table.Rows[0]["ComponentSlNo"]) ? "" : Table.Rows[0]["ComponentSlNo"]).ToString();
                    }
                    
                    //txtDcId.Text = Variabl.gGrngridchildDcId.ToString();
                    //cmbItemCodeIN.SelectedValue = Convert.ToInt32(Table.Rows[0]["ItemIdIN"]);

                    ////if (cmbItemCodeIN.Text != null)
                    ////{
                    ////    txtRemarks.Text = General.Retrieve_Name("select ItemName from Item Where ItemId = '" + cmbItemCodeIN.Text + "'");
                    ////}


                    //txtQtyIn.Text = Convert.ToString(Table.Rows[0]["QtyIN"]);
                    //txtBatchNo.Text = Convert.ToString(Table.Rows[0]["BatchNo"]);
                    //txtRawMaterial.Text = Convert.ToString(Table.Rows[0]["RawMaterialDtls"]);
                    
                    //cmbItemCodeOut.SelectedValue = Convert.ToString(Table.Rows[0]["ItemId"]);
                    //txtQtyOut.Text = Convert.ToString(Table.Rows[0]["Qty"]);
                    //txtRemarks.Text = Convert.ToString(Table.Rows[0]["DcRowRem"]);
                    //dtptargetDate.Text = Convert.ToString(Table.Rows[0]["TargetDate"]);//
                    //txtBalQtyOut.Text = Convert.ToString(Table.Rows[0]["BalQty"]);
                    //txtWoNo.Text = (Convert.IsDBNull(Table.Rows[0]["WONo"]) ? "" : Table.Rows[0]["WONo"]).ToString();
                    ////Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["MachiningCost"]) ? "0" : Table.Rows[0]["MachiningCost"]);
                    //txtItemSlNo.Text = (Convert.IsDBNull(Table.Rows[0]["SlNoOfWONo"]) ? "" : Table.Rows[0]["SlNoOfWONo"]).ToString();

                    //txtDcId.Text = Variabl.gGrngridchildDcId.ToString();

                    //string PIDA = Variabl.gGrngridchildPoNo.ToString();
                    txtPoBalQTy.Text = General.Retrieve_Name("select QtyToReci from LabPosub where POId=" + Variabl.gPoID + " And ItemId=" + Variabl.gGridRowItemId + "");
                    //txtBalQtyForRCPlanning.Text = General.Retrieve_Name("select QtyToReci from LabPosub where POId=" + Variabl.gPoID + " And ItemId=" + Variabl.gGridRowItemId + "");
                }
               
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
              Add = true;
              clsDcInwardsLGRNGridDetails objDcInwardsLGRNGridDetails = new clsDcInwardsLGRNGridDetails();
              clsVDCInwardsLGRNGriddeatils objVDCInwardsLGRNGriddeatils = new clsVDCInwardsLGRNGriddeatils();

              try
              {
                  if (isvalid() == true)
                  {

                      //objVDCInwardsLGRNGriddeatils.DcId = txtDcId.Text;
                      objVDCInwardsLGRNGriddeatils.SLNO = Convert.ToInt32(txtSlNo.Text);
                      objVDCInwardsLGRNGriddeatils.ItemCodeIN = (cmbItemCodeIN.SelectedValue).ToString();
                      objVDCInwardsLGRNGriddeatils.QtyIn = Convert.ToInt32(txtQtyIn.Text);
                      objVDCInwardsLGRNGriddeatils.BatchNo = (txtBatchNo.Text).ToString();
                      objVDCInwardsLGRNGriddeatils.RawMaterial = (txtRawMaterial.Text).ToString();
                      if (txtWidth.Text == "")
                      {
                          txtWidth.Text = "0";

                      }
                      else
                      {
                          objVDCInwardsLGRNGriddeatils.Width = (Convert.ToDouble(txtWidth.Text));
                      }

                      if (txtThickness.Text == "")
                      {
                          txtThickness.Text = "0";

                      }
                      else
                      {
                          objVDCInwardsLGRNGriddeatils.Thicknes = (Convert.ToDouble(txtThickness.Text)); ;
                      }

                      if (txtDifference.Text == "")
                      {
                          txtDifference.Text = "0";

                      }
                      else
                      {
                          objVDCInwardsLGRNGriddeatils.Difference = (Convert.ToDouble(txtDifference.Text));
                      }

                      //objVDCInwardsLGRNGriddeatils.PORate = Convert.ToDouble(txtRate.Text);
                      objVDCInwardsLGRNGriddeatils.ItemCodeOUT = (cmbItemCodeOut.SelectedValue).ToString();
                      objVDCInwardsLGRNGriddeatils.QtyOut = Convert.ToInt32(txtQtyIn.Text);
                      objVDCInwardsLGRNGriddeatils.WoNo = (txtWoNo.Text).ToString();
                      objVDCInwardsLGRNGriddeatils.Remarks = txtRemarks.Text;
                      objVDCInwardsLGRNGriddeatils.TargetDate = dtptargetDate.Value;
                      objVDCInwardsLGRNGriddeatils.PoBalQTy = General.Val(txtPoBalQTy.Text);
                      //objVDCInwardsLGRNGriddeatils.RCPBalQTy = General.Val(txtBalQtyForRCPlanning.Text);
                      objVDCInwardsLGRNGriddeatils.BalQTyOut = General.Val(txtBalQtyOut.Text);

                      //if (txtRejQty.Text == "")
                      //{
                      //    txtRejQty.Text = "0";

                      //}
                      //else
                      //{
                      //    objVDCInwardsLGRNGriddeatils.RejQty = (Convert.ToDouble(txtRejQty.Text));
                      //}

                      if (txtItemSlNo.Text == "")
                      {
                          txtItemSlNo.Text = "0";

                      }
                      else
                      {
                          objVDCInwardsLGRNGriddeatils.ItemSlNo = (txtItemSlNo.Text).Trim();
                      }
                      if (txtCustomerWoNo.Text == "")
                      {
                          txtCustomerWoNo.Text = "0";

                      }
                      else
                      {
                          objVDCInwardsLGRNGriddeatils.CustomerWoNo = ((txtCustomerWoNo.Text)).ToString();
                      }

                      //objVDCInwardsLGRNGriddeatils.ItemId = General.Retrieve_Id("select ItemId from Item where ItemCode=" + PartNoA + "");

                      //objVDCInwardsLGRNGriddeatils.Qty = Convert.ToInt32(txtQty.Text);

                      //objVDCInwardsLGRNGriddeatils.ItemIdIn = Convert.ToInt32(cmbPartName.Text);



                      if (!string.IsNullOrEmpty(cmbItemCodeIN.Text))
                      {
                          
                          SLNO = Convert.ToInt32(txtSlNo.Text);

                          ForPartId = Convert.ToInt32(cmbItemCodeIN.SelectedValue);
                          ItemIdIn = General.Retrieve_Id("select RMId from ItemRMDetails where RefCompId =" + Convert.ToInt32(cmbItemCodeIN.SelectedValue) + " ");
                          BatchNo = (txtBatchNo.Text).ToString();
                          QtyIn = Convert.ToInt32(txtQtyIn.Text);
                          RawMaterial = txtRawMaterial.Text.Trim();
                          Width = Convert.ToDouble(txtWidth.Text);
                          Thickness = Convert.ToDouble(txtThickness.Text);
                          Difference = Convert.ToDouble(txtDifference.Text);
                          // Rate = Convert.ToDouble(txtRate.Text);
                          ItemIdOut = Convert.ToInt32(cmbItemCodeOut.SelectedValue);
                          QtyOut = General.Val(txtQtyOut.Text);
                          WoNo = (txtWoNo.Text).Trim();
                          Remarks = txtRemarks.Text;
                          TargetDate = dtptargetDate.Value;
                          PoBalQTy = General.Val(txtPoBalQTy.Text);
                          //BalQtyForRCPlanning = General.Val(txtBalQtyForRCPlanning.Text);
                          BalQTyOut = General.Val(txtBalQtyOut.Text);
                          // rejQty = Convert.ToDouble(txtRejQty.Text);
                          ItemSlNo = Convert.ToInt32(txtItemSlNo.Text);
                          CustomerWoNo = txtCustomerWoNo.Text;
                          ComponentSlno = txtComponentSlno.Text;
                          
                      }


                      this.Close();
                  }
              }
              catch (Exception ee)
              {
                  MessageBox.Show(ee.Message);
              }
        }
        private void cmbPartName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(cmbItemCodeIN.Text) && cmbItemCodeIN.SelectedIndex > -1 && cmbItemCodeIN.Text != "System.Data.DataRowView")
            {

                DataTable Table = General.Get_DBRec_Details("Select * from Item Where ItemCode = '" + cmbItemCodeIN.Text + "'");
                txtRemarks.Text = Table.Rows[0]["ItemName"].ToString();
               // ItemCode = Table.Rows[0]["ItemCode"].ToString();
                Variabl.SaleslItemID = Convert.ToInt16(Table.Rows[0]["ItemId"]);
                int PID = Convert.ToInt32(Variabl.gGrngridchildPoNo);
                //int PID = Convert.ToInt32(txtRefPo.Text);
                txtPoBalQTy.Text = General.Retrieve_Name("select QtyToReci from LabPosub where POId=" + Variabl.gPoID + " and ItemId=" + Variabl.SaleslItemID + "");
                //txtBalQtyForRCPlanning.Text = General.Retrieve_Name("select QtyToReci from LabPosub where POId=" + Variabl.gPoID + " and ItemId=" + Variabl.SaleslItemID + "");
            }
        }
        private void txtRefPo_TextChanged(object sender, EventArgs e)
        {


            int ItemID = Convert.ToInt32(General.Retrieve_Id("select ItemId from LabPosub where POId=" + Variabl.gPoID + ""));
            Variabl.gsalesPogrnItemId = ItemID;
            DataTable Table = General.Get_DBRec_Details("select * from Item where ItemId=" + ItemID + "");
            cmbItemCodeIN.Text = Table.Rows[0]["ItemCode"].ToString();
            txtRemarks.Text = Table.Rows[0]["ItemName"].ToString();
        }
        public bool isvalid()
        {
         
            //if (Convert.ToInt32(txtQtyIn.Text) > Convert.ToInt32(txtQtyDN.Text))
            //{
            //    MessageBox.Show(" QtyIn Must Be Below then Then QtyDN ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //   if (txtQtyIn.Enabled == true)
            //       txtQtyIn.Focus();
            //   return false;    
            //}
            //if (Convert.ToInt32(txtQtyIn.Text) > Convert.ToInt32(txtPoBalQTy.Text)) //(Convert.ToInt32(txtQtyIn.Text) != Convert.ToInt32(txtQtyOut.Text)))
            //{
            //    MessageBox.Show("QtyIn should not be greater than PO Bal Qty", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    if (txtQtyIn.Enabled == true)
            //        txtQtyIn.Focus();
            //        txtQtyOut.Focus();
            //        return false;
            //}
            if ((txtQtyOut.Text) == "" )
            {
                MessageBox.Show("please Enter QtyOut", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
               // if (txtQtyOut.Enabled == true)
                    txtQtyOut.Focus();
                    return false;
         
            }
            if ((txtBatchNo.Text) == "")
            {
                MessageBox.Show("please Enter BatchNo", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                // if (txtQtyOut.Enabled == true)
                txtBatchNo.Focus();
                return false;

            }
            //else if (txtPoBalQTy.Text == "")
            //{
            //    MessageBox.Show("PoBalQty Must BE Greater Then Zero?", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //   // if (txtPoBalQTy.Enabled == true)
            //        txtPoBalQTy.Focus();
            //        return false;
            //}
            else if (Convert.ToDouble(txtQtyOut.Text) > Convert.ToDouble((General.Retrieve_Double("Select QtyToreci from LabPOSub where POId = " + Variabl.gPoID + " and ItemId = " + cmbItemCodeOut.SelectedValue + ""))) & + 
                     General.Retrieve_Id("Select IsOpenPO from LabPO Where POId=" + Variabl.gPoID )==0)
            {
                MessageBox.Show("QtyOut should not be greater than PO balance Qty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
               // if (txtQtyOut.Enabled == true)
                
                    txtQtyOut.Focus();
                return false;
            }
            else
            {
                return true;
            }
            //return true;
        }
         
        
        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
            Add = false;
        }
         
         private void txtQtyIn_TextChanged(object sender, EventArgs e)
         {
            if (General.Val(txtQtyIn.Text) > 0)
            {
                txtQtyOut.Text = (General.Retrieve_Id("Select RMNesting from Item where ItemId = " + cmbItemCodeIN.SelectedValue + "") * General.Val(txtQtyIn.Text)).ToString();
            }
        }

         private void txtQtyIn_KeyPress(object sender, KeyPressEventArgs e)
         {
             //txtQtyOut.Text = txtQtyIn.Text;
         }

         private void cmbItemCodeOut_SelectionChangeCommitted(object sender, EventArgs e)
         {
             if (cmbItemCodeOut.SelectedIndex > -1)
             //if (!string.IsNullOrEmpty(cmbItemCodeOut.Text) && cmbItemCodeOut.SelectedIndex > -1 && cmbItemCodeOut.Text != "System.Data.DataRowView")
             //{

                 txtPoBalQTy.Text = (General.Retrieve_Double("Select QtyToreci from LabPOSub where POId = " + Variabl.gPoID + " and ItemId = " + cmbItemCodeOut.SelectedValue + "")).ToString() ;
             //}
         }

         private void txtQtyOut_TextChanged(object sender, EventArgs e)
         {
             //if (txtQtyOut.Text.Trim() != "" )
             //{
             //    CalcPOBalQty();
             //}

         }

         private void CalcPOBalQty()
         {
             if (Convert.ToDouble(txtQtyOut.Text) > 0 )
             {
                 double POBalQty = General.Retrieve_Double("select QtyToReci from LabPosub where POId=" + Variabl.gPoID + " And ItemId=" + cmbItemCodeOut.SelectedValue + "");
                 if (Variabl.gGridAddOrUpdate == true)
                 {
                     txtPoBalQTy.Text = (POBalQty - Convert.ToDouble(txtQtyOut.Text)).ToString();
                 }
                 else
                 {

                     double Previous_Qtyout = 0;
                     if (!string.IsNullOrEmpty(cmbItemCodeOut.Text) && cmbItemCodeOut.SelectedIndex > -1 && cmbItemCodeOut.Text != "System.Data.DataRowView")
                     {


                         if (General.Chk_Rec_Exist("Select * from DCIncomingSub where DcId = " + Variabl.gGrngridchildDcId + " and  ItemId=" + cmbItemCodeOut.SelectedValue + "") == true)
                         {
                             Previous_Qtyout = General.Retrieve_Double("Select sum(Qty) from DCIncomingSub where DcId = " + Variabl.gGrngridchildDcId + " and ItemId = " + cmbItemCodeOut.SelectedValue + "");
                         }
                         else
                         {
                             Previous_Qtyout = 0;
                         }
                         txtPoBalQTy.Text = ((POBalQty + Previous_Qtyout) - Convert.ToDouble(txtQtyOut.Text)).ToString();
                     }
                 }
                 
             }
           
         }

         private void txtBatchNo_TextChanged(object sender, EventArgs e)
         {
             
         }

         private void txtBatchNo_KeyPress(object sender, KeyPressEventArgs e)
         {
            
         }

         private void txtBatchNo_Click(object sender, EventArgs e)
         {
             if (btnAdd.Text == "&Add")
             {
                 Variabl.gGridAddOrUpdate = true;
             }
             else
             {

                 Variabl.gGridAddOrUpdate = false;
             }

             Variabl.gItemId = (cmbItemCodeIN.SelectedValue).ToString();
             Variabl.gBatchNo = txtBatchNo.Text.ToString();

             frmDcInwardsLGRN_ItemDesc chFrmDcInwardsLGRN_ItemDesc = new frmDcInwardsLGRN_ItemDesc();
             chFrmDcInwardsLGRN_ItemDesc.StartPosition = FormStartPosition.CenterParent;
             chFrmDcInwardsLGRN_ItemDesc.ShowDialog(this);
             if (chFrmDcInwardsLGRN_ItemDesc.BatchNo_Itemdesc != null)
             {
                 txtBatchNo.Text = chFrmDcInwardsLGRN_ItemDesc.BatchNo_Itemdesc;
                 txtRawMaterial.Text = chFrmDcInwardsLGRN_ItemDesc.RawMaterial_Itemdesc;
                 txtWidth.Text = (chFrmDcInwardsLGRN_ItemDesc.Width).ToString();
                 txtThickness.Text = (chFrmDcInwardsLGRN_ItemDesc.Thickness).ToString();
                 txtQtyIn.Text = (chFrmDcInwardsLGRN_ItemDesc.Qty).ToString();
            }
             
            
         }

         private void txtRawMaterial_Click(object sender, EventArgs e)
         {
             if (btnAdd.Text == "&Add")
             {
                 Variabl.gGridAddOrUpdate = true;
             }
             else
             {

                 Variabl.gGridAddOrUpdate = false;
             }
             Variabl.gItemId = (cmbItemCodeIN.SelectedValue).ToString();
             frmDcInwardsLGRN_ItemDesc chFrmDcInwardsLGRN_ItemDesc = new frmDcInwardsLGRN_ItemDesc();
             chFrmDcInwardsLGRN_ItemDesc.StartPosition = FormStartPosition.CenterParent;
             chFrmDcInwardsLGRN_ItemDesc.ShowDialog(this);
             if (chFrmDcInwardsLGRN_ItemDesc.RawMaterial_Itemdesc != "")
             {
                 txtRawMaterial.Text = chFrmDcInwardsLGRN_ItemDesc.RawMaterial_Itemdesc;
             }
             else
             {
                 txtRawMaterial.Text = "";
             }
         }

         private void cmbItemCodeIN_SelectionChangeCommitted(object sender, EventArgs e)
         {
             //if (!string.IsNullOrEmpty(cmbItemCodeIN.Text) && cmbItemCodeIN.SelectedIndex > -1 && cmbItemCodeIN.Text != "System.Data.DataRowView")
             if(Convert.ToInt32(cmbItemCodeIN.SelectedValue)>0)
             {

                 DataTable Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + cmbItemCodeIN.SelectedValue + "");
                 txtRemarks.Text = Table.Rows[0]["ItemName"].ToString();
                 // ItemCode = Table.Rows[0]["ItemCode"].ToString();
                 Variabl.SaleslItemID = Convert.ToInt16(Table.Rows[0]["ItemId"]);
                 int PID = Convert.ToInt32(Variabl.gGrngridchildPoNo);
                 //int PID = Convert.ToInt32(txtRefPo.Text);
                 txtPoBalQTy.Text = General.Retrieve_Name("select QtyToReci from LabPosub where POId=" + Variabl.gPoID + " and ItemId=" + Variabl.SaleslItemID + "");
                 cmbItemCodeOut.SelectedValue = cmbItemCodeIN.SelectedValue;
             }
         }

    }
}
