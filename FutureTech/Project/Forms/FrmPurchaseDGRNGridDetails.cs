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
    public partial class FrmPurchaseDGRNGridDetails : Form
    {
        DataTable PurchDivideGridGRN= new DataTable();
        bool new_flag;
        int NoOfItems = 0;
        bool DeleteRow_flag = false;
        public FrmPurchaseDGRNGridDetails()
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
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    grpPTDetails.Enabled = true;

                    break;

                case 1: //Add                   
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    grpPTDetails.Enabled = true;
                    break;

                case 2: //Save
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Save";
                    grpPTDetails.Enabled = false;
                    break;

                case 3: //Edit                   
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Update";
                    grpPTDetails.Enabled = true;
                    break;

                case 4: //Update                  
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    grpPTDetails.Enabled = false;
                    break;

                case 5: //Delete
                    break;
                case 6: //View
                    btnView.Enabled = true;
                    btnAdd.Text = "&View";
                    grpPTDetails.Enabled = true;
                    break;

                case 7: //Brows                   
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";
                    grpPTDetails.Enabled = true;
                    break;

                case 8: //load
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";
                    grpPTDetails.Enabled = false;
                    break;
            }
        }

        public void ClearFields()
        {
            try
            {
                PurchDivideGridGRN = General.Clear_Grid("purchasedividegrn", "SLNO");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = PurchDivideGridGRN;
                cmbItemCode.Text = "";
                txtQty.Text = "0";
                txtQtyReq.Text = "0";
                cmbUom.Text = "";
                txtRemarks.Text = "";
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void FrmPurchaseDGRN_Load(object sender, EventArgs e)
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad));
            ClearFields();
            LoadDefaults();
        }
       

        public void LoadDefaults()
        {
            try
            {
                General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUom, "MeasureName", "MeasureCode");
               // General.Load_Combo(cmbItemCode, "select * from Item WHERE  ItemId in (select ItemId from mfgposub where  ItemId= " + Variabl.gItemId + " and QtyToReci>0) Order by ItemCode");
                General.Load_Combo(cmbItemCode, "select IT.ItemId,IT.ItemCode from Item IT  where IT.ItemId in ( select MS.ItemId from mfgposub MS where MS.ItemId=IT.ItemId and Qty>0) Order by ItemCode");
                dGridDetails.DataSource = PurchDivideGridGRN;
                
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


            txtSlNo.Text = (Variabl.gSLNO + 1).ToString();
            txtInvId.Text = Variabl.gGrngridchildInvId.ToString();
            
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd));
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    if (check_For_Duplication() == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "A Record with same No. already exist...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        cmbItemCode.Focus();
                    }
                    clsVPurchaseGRN objVPurchaseGRN = new clsVPurchaseGRN();
                    clsPurchaseGRN objPurchaseGRN = new clsPurchaseGRN();
                    int NoOfItems;
                    getGvDetailsIntoTable();
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        NoOfItems = PurchDivideGridGRN.Rows.Count;
                        if (new_flag == false)
                            objPurchaseGRN.SavePurchaseDGRNGridDetails(PurchDivideGridGRN, NoOfItems);
                        new_flag = false;

                        if (btnAdd.Text == "&Save")
                        MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eSave));
                       
                        //this.Close();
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
                    PurchDivideGridGRN.Rows[i]["InvId"] = dGridDetails.Rows[i].Cells["InvId"].Value;
                    PurchDivideGridGRN.Rows[i]["SLNO"] = dGridDetails.Rows[i].Cells["SLNO"].Value;
                    PurchDivideGridGRN.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    PurchDivideGridGRN.Rows[i]["ItemCode"] = dGridDetails.Rows[i].Cells["ItemCode"].Value.ToString();
                    PurchDivideGridGRN.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    PurchDivideGridGRN.Rows[i]["QtyReq"] = dGridDetails.Rows[i].Cells["QtyReq"].Value;
                    PurchDivideGridGRN.Rows[i]["UOM"] = dGridDetails.Rows[i].Cells["UOM"].Value.ToString();
                    PurchDivideGridGRN.Rows[i]["Remarks"] = dGridDetails.Rows[i].Cells["Remarks"].Value.ToString();
                    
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
            
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            DataTable table = new DataTable();
            if (Convert.ToDouble(txtQty.Text) > 0 )
            {
                table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + cmbItemCode.SelectedValue);
                DataRow dRow;
                dRow = PurchDivideGridGRN.NewRow();

                DataColumnCollection columns = PurchDivideGridGRN.Columns;
                if (!columns.Contains("ItemCode"))
                {
                    PurchDivideGridGRN.Columns.Add("ItemCode");
                    
                }
                if (!columns.Contains("Qty"))
                {
                    PurchDivideGridGRN.Columns.Add("Qty");
                    PurchDivideGridGRN.Columns.Add("QtyReq");
                    PurchDivideGridGRN.Columns.Add("UOM");
                }


                dRow["InvId"] = Convert.ToInt32(txtInvId.Text);
                dRow["SlNO"] = Convert.ToInt32(txtSlNo.Text);
                dRow["ItemId"] = Convert.ToInt16(cmbItemCode.SelectedValue);
                dRow["ItemCode"] = cmbItemCode.Text.ToString();
                dRow["ItemCode"] = table.Rows[0]["ItemCode"].ToString();
                dRow["Qty"] = Convert.ToDouble(txtQty.Text);
                dRow["QtyReq"] = Convert.ToDouble(txtQtyReq.Text);
                dRow["UOM"] = cmbUom.Text;
                dRow["Remarks"] = txtRemarks.Text;

                PurchDivideGridGRN.Rows.Add(dRow);

                dGridDetails.DataSource = PurchDivideGridGRN;
                
                dGridAddSlno();

                clearControls();
                btnAdd.Enabled = true;
                btnAdd.Text = "&Save";
            }
        }

        private void clearControls()
        {
            cmbItemCode.SelectedValue = 0;
            txtQty.Text = "0";
            txtQtyReq.Text = "0";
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
                foreach (DataRow tRow in PurchDivideGridGRN.Rows)
                {
                    if (tRow["SlNo"].ToString() == dGridDetails.CurrentRow.Cells["SlNo"].Value.ToString())
                    {
                        PurchDivideGridGRN.Rows.Remove(tRow);
                        dGridDetails.DataSource = PurchDivideGridGRN;
                        break;
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
        }

        private void ViewFunction()
        {
            clsPurchaseGRN objPurchaseGRN = new clsPurchaseGRN();
            try
            {
                if (General.Chk_Rec_Exist("SELECT * FROM purchasedividegrn where ItemId>0 and SlNo>0") == true)
                    {
                    PurchDivideGridGRN = objPurchaseGRN.GetGridPurchDGRN();
                    dGridDetails.DataSource = PurchDivideGridGRN;
                    for (int i = 0; i < dGridDetails.Rows.Count; i++)
                    {
                        int tItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
                        DataTable table = new DataTable();
                        table = objPurchaseGRN.LoadDrwCodeDescriptionDetls(tItemId);

                        if (table.Rows.Count > 0)
                        {
                            dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                            //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                            //dGridDetails.Rows[i].Cells["QuoteNo"].Value = General.Retrieve_Name("Select QuoteNo from Quote Where QuoteId=" + dGridDetails.Rows[i].Cells["QuoteId"].Value);
                            //dGridDetails.Rows[i].Cells["NewRow"].Value = false;

                            SetFormState(Convert.ToInt16(Enum_SetFormState.eView));
                            }
                        }
                    }
                    else
                        {
                            MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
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
           
        }
        private void funEdit()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit));
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            funDelete();
        }

          private void funDelete()
        {
            try
            {
                Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();
                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (res == DialogResult.Yes)
                {
                    clsPurchaseGRN objPurchaseGRN = new clsPurchaseGRN();

                    if (objPurchaseGRN.DeleteDGRN(Convert.ToInt32(cmbItemCode.SelectedValue),PurchDivideGridGRN) == true)
                        {

                            MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            if (dGridDetails.CurrentRow.Index > -1)
                            {
                                DeleteRowUpdate((DataTable)dGridDetails.DataSource);
                                DeleteRow_flag = true;
                            }
                        }

                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }
                }
            

            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
          private void DeleteRowUpdate(DataTable dGridDtailT)
          {
              clsPurchaseGRN objPurchaseGRN = new clsPurchaseGRN();
              DataRow dRow;
              General.Insert_Update_Delete("Delete from purchasedividegrn where ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
              
              dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
              int Index = Convert.ToInt32(dGridDetails.CurrentRow.Index);
              dGridDtailT.Rows.RemoveAt(Index);

              dGridDetails.DataSource = dGridDtailT;
          }

          private bool check_For_Duplication()
          {
              Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();
              string strQuery;
              strQuery = ("select * from purchasedividegrn where ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());

              if (General.Chk_Rec_Exist(strQuery) == true)
                  return true;
              else
                  return false;
          }

    }
}
