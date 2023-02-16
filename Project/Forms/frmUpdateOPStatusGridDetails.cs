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
    public partial class frmUpdateOPStatusGridDetails : Form
    {

        clsPurchaseIndentGridDetails objpurchIndentGridDetails = new clsPurchaseIndentGridDetails();
        clsVPurchaseIndentGridDeatils objVpurchaseIndentGridDetails = new clsVPurchaseIndentGridDeatils();

        public int SLNO { get; set; }
        public int IndentId { get; set; }
        public int ItemId { get; set; }
        public int CategoryCode { get; set; }
        public double QtyRequired { get; set; }
        public double QtyInsStock { get; set; }
        public double QtyToBeProcured { get; set; }
        public double Length { get; set; }
        public double Width { get; set; }
        public double Thickness { get; set; } 
        public string RouteCard { get; set; }
        public string ToolType { get; set; }

        //added the ForPartNo to Grid on 22/06/2021
        public double Balqty { get; set; }
        public double OPAcceptedqty { get; set; }



        public frmUpdateOPStatusGridDetails()
        {
            InitializeComponent();
        }

        private void frmPurchaseIndentGridDetails_Load(object sender, EventArgs e)
        {

            ClearFields();
            LoadDefaults();

        }
        public void ClearFields()
        {
            try
            {
                txtSlNo.Text = (dGridDetails.Rows.Count + 1).ToString();
                dtpEndDate.CustomFormat = " ";  //An empty SPACE
                dtpEndDate.Format = DateTimePickerFormat.Custom;
                txtQty.Text = "0";
                txtAccceptedQty.Text = "0";
                txtRejecetedQty.Text = "0";
                //General.ClearControls(this);
                

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        private void LoadDefaults()
        {
            //objpurchIndentGridDetails.LoadComboDefaults(cmbPartNo);
            //General.Load_Combo(cmbCategory, "Select CategoryCode,CategoryName from Category Order by CategoryName");
            //added the ForPartNo to Grid on 22/06/2021
            Variabl.gGridAddOrUpdate = true;
            txtRCNumber.Text = Variabl.gRCNo;
            txtOPAcceptedQty.Text = Variabl.gOPQty.ToString();
            txtBalQty.Text = Variabl.gBalQty.ToString(); 
            txtOPNo.Text = Variabl.gOPNo.ToString();
            txtOPQty.Text = Variabl.gRCQty.ToString();
            txtSlNo.Text = (dGridDetails.Rows.Count + 1).ToString();
            dtpEndDate.CustomFormat = " ";  //An empty SPACE
            dtpEndDate.Format = DateTimePickerFormat.Custom;
           
                if(General.Chk_Rec_Exist("select * from op_details where rcid = "+ Variabl.gRC_StatusId + " and opnum = "+ Variabl.gOPNo.ToString().Split('-')[1] + "") == true)
                {
                    btnAdd.Text = "&Update";
                 General.Get_DBRec_BindGrid( dGridDetails,"Select SlNo as SlNo,StartDate as StartDate,EndDate as EndDate,Qty as Qty,AcceptedQty as AcceptedQty,RejecetedQty as RejecetedQty from op_details where rcid = " + Variabl.gRC_StatusId + " and opnum = " + Variabl.gOPNo.ToString().Split('-')[1] + "  ");

                  //for(int i =0; i< table.Rows.Count; i++)
                  //  {
                  //      dGridDetails.Rows[i].Cells["SlNo"].Value = table.Rows[i]["SlNo"];
                  //      dGridDetails.Rows[i].Cells["StartDate"].Value = table.Rows[i]["StartDate"];
                  //      dGridDetails.Rows[i].Cells["EndDate"].Value = table.Rows[i]["EndDate"];
                  //      dGridDetails.Rows[i].Cells["Qty"].Value = table.Rows[i]["Qty"];
                  //      dGridDetails.Rows[i].Cells["AcceptedQty"].Value = table.Rows[i]["AcceptedQty"];
                  //      dGridDetails.Rows[i].Cells["RejecetedQty"].Value = table.Rows[i]["RejecetedQty"];
                  //  }


                }
                else
                {
                    btnAdd.Text = "&Add";
                }

            txtSlNo.Text = (dGridDetails.Rows.Count + 1).ToString();





        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string tQuery = "";
            try
            {

                Balqty = Convert.ToInt32(txtBalQty.Text);
                OPAcceptedqty = Convert.ToInt32(txtOPAcceptedQty.Text);
                DataTable table = General.Grid_to_Table(dGridDetails);
                if (dGridDetails.Rows.Count >= 1)
                {
                    int Id = Convert.ToInt32(General.Get_New_Id("op_details", "ID"));
                    General.Insert_Update_Delete("Delete from op_details Where OPnum =" + Variabl.gOPNo.ToString().Split('-')[1] + " ");
                    for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                    {
                        tQuery = "INSERT INTO op_details (ID,RCId,SlNo,OPnum,StartDate,Qty,AcceptedQty,RejecetedQty)" +
                            " Values (" + Id + "," + Variabl.gRC_StatusId + "," + dGridDetails.Rows[i].Cells["SlNo"].Value + "," + Variabl.gOPNo.ToString().Split('-')[1] + ",'" + 
                            Convert.ToDateTime(dGridDetails.Rows[i].Cells["StartDate"].Value).ToString("yyyy/MM/dd HH:mm:ss") + 
                            "'," + dGridDetails.Rows[i].Cells["Qty"].Value + "," + dGridDetails.Rows[i].Cells["AcceptedQty"].Value + "," + dGridDetails.Rows[i].Cells["RejecetedQty"].Value + ")";
                        General.Execute_Query(tQuery);
                        if (dGridDetails.Rows[i].Cells["EndDate"].Value.ToString() != " ")
                        {
                            General.Insert_Update_Delete("update op_details set EndDate = '" + Convert.ToDateTime(dGridDetails.Rows[i].Cells["StartDate"].Value).ToString("yyyy/MM/dd HH:mm:ss") + "' where RCId = "+ Variabl.gRC_StatusId + " and ID = "+ Id + " and OPnum = " + Variabl.gOPNo.ToString().Split('-')[1] + " and SlNo ="+ dGridDetails.Rows[i].Cells["SlNo"].Value + "   ");
                        }

                    }
                    MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "Please add items to save", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }

                btnQuit_Click(sender, e);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }

        }
        public bool isvalid()
        {
            if (string.IsNullOrEmpty(txtRCNumber.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Part No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtRCNumber.Enabled == true)
                {
                    txtRCNumber.Focus();
                }
                return false;
            }
            else if (string.IsNullOrEmpty(txtRCNumber.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Qty .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //if (txtQty.Enabled == true)
                //{
                //    txtQty.Focus();
                //}
                return false;
            }

           else if (string.IsNullOrEmpty(txtRCNumber.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select ForPart No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtRCNumber.Enabled == true)
                {
                    txtRCNumber.Focus();
                }
                return false;
            }
           
            else if (General.Chk_Rec_Exist("Select * from PurchaseIndentSub Where IndentId =  " + Variabl.gPurchaseIndentId + " and ItemId = " + txtRCNumber.Text + "") == true && Variabl.gGridAddOrUpdate == true)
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

        private void cmbPartNo_SelectedIndexChanged(object sender, EventArgs e)
        {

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
            if (txtQty.Text != "")
            {
                //txtQtyProcd.Text = (General.Val(txtQtyReqd.Text) - General.Val(txtQtystk.Text)).ToString();
                txtRCNumber.Text = "0";
            }
        }

        private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {

        }

        private void change_Part_Enovolope_lables()
        {
            int PartFormId = General.Retrieve_Id("Select PartFormId from Item Where ItemId=" + txtRCNumber.Text);
            txtRCNumber.Text = "Part Form: " + General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId);
            if (General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId) == "Cuboid")
            {
                //lblLength.Text = "Length";
                //lblWidth.Text = "Width";
                //lblThickness.Text = "Thickness";
                //lblThickness.Visible = true;
                //txtThickness.Visible = true;
            }
            else if (General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId) == "Cylinder")
            {
                //lblLength.Text = "Length";
                //lblWidth.Text = "OD";
                //lblThickness.Visible = false;
                //txtThickness.Visible = false;

            }
            else if (General.Retrieve_Name("Select PShape from PartShape Where Id=" + PartFormId) == "Tube")
            {
            
            }
        }

        

        private void cmbFTCodeWithToolTip_DropdownItemSelected(object sender, MyComboBox.DropdownItemSelectedEventArgs e)
        {

        }

        private void cmbFTCodeWithToolTip_SelectionChangeCommitted(object sender, EventArgs e)
        {

        }

        private void cmbForPart_SelectionChangeCommitted(object sender, EventArgs e)
        {

        }

        private void grpMain_Enter(object sender, EventArgs e)
        {

        }

        private void cmbRouteCard_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtQty.Text = General.Retrieve_Double("select EDCQty from productionplanningsub where RouteCardNo = '" + txtRCNumber.Text + "'").ToString();
            //txtBatchNo.Text = General.Retrieve_Name("select RMBatchCode from productionplanningsub where RouteCardNo = '" + cmbRouteCard.Text + "'").ToString();
            txtOPNo.Text = General.Retrieve_Name("select FTWoNo from productionplanningsub where RouteCardNo = '" + txtRCNumber.Text + "'").ToString();

        }

        public bool AddRowValidation()
        {


            //if(string.IsNullOrEmpty(dtpEndDate.Value.ToString()) == true)
            //{

            //}
            if (string.IsNullOrWhiteSpace(dtpEndDate.Text) == true && (txtQty.Text.ToString() ==""? "0":txtQty.Text)!= "0")
            {
                MessageBox.Show(Form.ActiveForm, " Enter Enddate to Enter Qty .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                return false;
            }
            else if (!string.IsNullOrWhiteSpace(dtpEndDate.Text))
            {
                if ((dtpEndDate.Value <= dtpStartDate.Value))
                {
                    MessageBox.Show(Form.ActiveForm, "  Enddate cannot be <= startdate .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else if (!string.IsNullOrWhiteSpace(dtpEndDate.Text.ToString()) == true && (txtQty.Text.ToString() == ""?"0":txtQty.Text)=="0")
            {
                MessageBox.Show(Form.ActiveForm, "  Enter Qty to add row .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;

            }
            else if (Convert.ToDouble(txtQty.Text.ToString() == ""?"0":txtQty.Text) > Convert.ToDouble(txtBalQty.Text))
            {

                MessageBox.Show(Form.ActiveForm, "   Qty should no to bee more than OP BalQty .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;

            }
            else
            {
                return true;
            }
        }
        
        private void btnAddRow_Click(object sender, EventArgs e)
        {

            if (AddRowValidation() == true)
            {

                //if ((Convert.ToInt32(txtBalQty.Text) + Convert.ToInt32((txtQty.Text.ToString() == "" ? "0" : txtQty.Text))) <= Convert.ToInt32(txtOPAcceptedQty.Text))
                //{
                    DataTable OPDetails = General.Grid_to_Table(dGridDetails);
                    DataRow dRow;
                if (Variabl.gGridAddOrUpdate == false)
                {
                    dRow = OPDetails.Rows[Convert.ToInt32(txtSlNo.Text) - 1];
                }
                else
                {
                    dRow = OPDetails.NewRow();
                }


                    dRow["SlNo"] = Convert.ToInt32(txtSlNo.Text);
                    dRow["StartDate"] = Convert.ToDateTime(dtpStartDate.Value);
                    dRow["EndDate"] = dtpEndDate.Text;
                    dRow["Qty"] = txtQty.Text == "" ? "0": txtQty.Text;
                    dRow["AcceptedQty"] = txtAccceptedQty.Text == "" ? "0" : txtAccceptedQty.Text;
                    dRow["RejecetedQty"] = txtRejecetedQty.Text == "" ? "0" : txtRejecetedQty.Text;
                    if (Variabl.gGridAddOrUpdate == true)
                    {
                        OPDetails.Rows.Add(dRow);
                    }
                    dGridDetails.DataSource = OPDetails;
                    int BalQty;
                    BalQty = 0;
                    int acceptedQty = 0;
                    for (int i = 0; i < dGridDetails.Rows.Count; i++)
                    {
                        if (Convert.ToString(dGridDetails.Rows[i].Cells["AcceptedQty"].Value) != "")
                        {
                            acceptedQty = Convert.ToInt32(dGridDetails.Rows[i].Cells["AcceptedQty"].Value) + acceptedQty;
                            BalQty = Convert.ToInt32(dGridDetails.Rows[i].Cells["Qty"].Value) + BalQty;
                        }
                    }
                    txtOPAcceptedQty.Text = acceptedQty.ToString();
                    txtBalQty.Text = (Convert.ToInt32(txtOPQty.Text) - BalQty).ToString();
                    dGridAddSlno();
                Variabl.gGridAddOrUpdate = true;
                ClearFields();
                //}
                //else
                //{
                //    MessageBox.Show(Form.ActiveForm, "Please Enter Currect Qty... it should be <= " + txtBalQty.Text + "   .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                //}
            }
        }

        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells["SlNo"].Value = i.ToString();
            }
        }


        private void btnEditRow_Click(object sender, EventArgs e)
        {
            edit();
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            delete();
        }

        private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (Char)Keys.Delete )
            {
                delete();
            }
            if(e.KeyChar == (Char)Keys.Enter)
            {
                edit();

            }
       }
        private void delete()
        {
            if (dGridDetails.Rows.Count > 0 && dGridDetails.CurrentRow.Index >= 0)
            {
                dGridDetails.Rows.RemoveAt(dGridDetails.CurrentRow.Index);

            }
        }
        private void edit()
        {
            if (dGridDetails.Rows.Count > 0 && dGridDetails.CurrentRow.Index >= 0)
            {
                Variabl.gGridAddOrUpdate = false;
                txtSlNo.Text = dGridDetails.CurrentRow.Cells["SlNo"].Value.ToString();
                dtpStartDate.Value = Convert.ToDateTime(dGridDetails.CurrentRow.Cells["StartDate"].Value);
                if (dGridDetails.CurrentRow.Cells["EndDate"].Value.ToString() != "")
                {
                    dtpEndDate.Value = Convert.ToDateTime(dGridDetails.CurrentRow.Cells["EndDate"].Value);
                }
                txtQty.Text = (dGridDetails.CurrentRow.Cells["Qty"].Value).ToString();
                txtAccceptedQty.Text = (dGridDetails.CurrentRow.Cells["AcceptedQty"].Value).ToString();
                txtRejecetedQty.Text = (dGridDetails.CurrentRow.Cells["RejecetedQty"].Value).ToString();
            }
        }

        private void dtpEndDate_ValueChanged(object sender, EventArgs e)
        {
            dtpEndDate.CustomFormat = "dd/MM/yyyy hh:mm:ss";
        }

        private void txtAccceptedQty_TextChanged(object sender, EventArgs e)
        {
            if(txtQty.Text.ToString() != "" && txtAccceptedQty.Text.ToString() != "")
            {
                txtRejecetedQty.Text = (Convert.ToDouble(txtQty.Text) - Convert.ToDouble(txtAccceptedQty.Text)).ToString();
            }
        }

        private void txtRejecetedQty_TextChanged(object sender, EventArgs e)
        {
            if (txtQty.Text.ToString() != "" && txtRejecetedQty.Text.ToString() != "")
            {
                txtAccceptedQty.Text = (Convert.ToDouble(txtQty.Text) - Convert.ToDouble(txtAccceptedQty.Text)).ToString();
            }
        }
    }
  }



