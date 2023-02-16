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
    public partial class FrmMBQRates : Form
    {

        DataTable MBQRatesDetails = new DataTable();
        public double QuoteRate { get; set; }

        public FrmMBQRates()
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
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    grpPTDetails.Enabled = true;

                    break;

                case 1: //Add                   
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    grpPTDetails.Enabled = true;
                    break;

                case 2: //Save
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    grpPTDetails.Enabled = false;
                    break;

                case 3: //Edit                   
                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Update";
                    grpPTDetails.Enabled = true;
                    break;

                case 4: //Update                  
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    grpPTDetails.Enabled = false;
                    break;

                case 5: //Delete
                    break;
                case 6: //View
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    grpPTDetails.Enabled = false;
                    break;

                case 7: //Brows                   
                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";
                    grpPTDetails.Enabled = false;
                    break;

                case 8: //load
                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";
                    grpPTDetails.Enabled = false;
                    break;
            }
        }

        public void ClearFields()
        {
            try
            {
                //clsPTDetails objPTDetails = new clsPTDetails();
                MBQRatesDetails = General.Get_DBRec_Details("Select * from MBQRates");

                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = MBQRatesDetails;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void FrmAssignItems_Load(object sender, EventArgs e)
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad));
            ClearFields();
            LoadDefaults();
        }

        public void LoadDefaults()
        {
            try
            {
                //string TableName = "";
                //if (Variabl.gItemCategory == "Special Tools")
                //    TableName = "EnquiryItemSpecialTools";
                //else if (Variabl.gItemCategory == "Gauges")
                //    TableName = "EnquiryItemGauges";

                //clsAssignItems objAssignItems = new clsAssignItems();
                //MBQRatesDetails = objAssignItems.GetItemAssignDetails(Variabl.gCompanyId, TableName);
                //dGridDetails.AutoGenerateColumns = false;
                //dGridDetails.DataSource = MBQRatesDetails;
                bool EnquiryTable = false;
                if (Variabl.gQuoteType == 1)
                {
                    lblRFQId.Text = "Quote No " + General.Retrieve_Name("Select QuoteNo from PurchaseQuote Where QuoteId=" + Variabl.gQuoteId);
                    if (General.Retrieve_Id("Select PR.RefEnquiryId from PurchaseRFQ PR, PurchaseQuote PQ Where PQ.RFQId =PR.RfqId and PQ.QuoteId=" + Variabl.gQuoteId) > 0)
                        EnquiryTable = true;
                }
                else if (Variabl.gQuoteType == 2)
                {
                    lblRFQId.Text = "Quote No " + General.Retrieve_Name("Select QuoteNo from SubConQuote Where QuoteId=" + Variabl.gQuoteId);
                    if (General.Retrieve_Id("Select SR.RefEnquiryId from SubConRFQ SR, SubConQuote SQ Where SQ.RFQId =SR.RfqId and SQ.QuoteId=" + Variabl.gQuoteId) > 0)
                        EnquiryTable = true;
                }
                else if (Variabl.gQuoteType == 3)
                {
                    lblRFQId.Text = "Quote No " + General.Retrieve_Name("Select QuoteNo from Quote Where QuoteId=" + Variabl.gQuoteId);
                    if (General.Retrieve_Id("Select RefEnqId from Quote Where QuoteId=" + Variabl.gQuoteId) > 0)
                        EnquiryTable = true;
                }

                if(EnquiryTable==true)
                    lblItemCode.Text = "Part No: " + General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + Variabl.gQuoteItemId);
                else
                    lblItemCode.Text = "Part No: " + General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gQuoteItemId);

                //General.Load_Combo(cmbItemCode,"Select * from EnquiryItem Where CategoryCode = (Select CategoryCode from Category Where CategoryName like '" + Variabl.gItemCategory + "')");

                MBQRatesDetails = General.Get_DBRec_Details("Select * from MBQRates Where QuoteId = " + Variabl.gQuoteId + " and QuoteItemId = " + Variabl.gQuoteItemId + " and QuoteType = " + Variabl.gQuoteType);
                dGridDetails.DataSource = MBQRatesDetails;
                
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
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit));
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    //clsAssignItems objAssignItems = new clsAssignItems();
                   
                    //getGvDetailsIntoTable();
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        MBQRatesDetails=dGridDetails.DataSource as DataTable;
                        General.Insert_Update_Delete("Delete from MBQRates Where QuoteId = " + Variabl.gQuoteId + " and QuoteItemId = " + Variabl.gQuoteItemId);
                        foreach (DataRow dRow in MBQRatesDetails.Rows)
                        {
                            General.Insert_Update_Delete("Insert into MBQRates (SlNo,QuoteId,QuoteItemId,MBQDescription,MBQRate,QuoteType) Values(" + 
                                dRow["SlNo"] + "," + dRow["QuoteId"] + "," + dRow["QuoteItemId"] + ",'" + dRow["MBQDescription"] + "'," + dRow["MBQRate"] + "," + Variabl.gQuoteType + ")");
                        }
                        MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate));
                        this.Close();
                    }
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
            if (Check_Grid_Entries() == false)
                return false;

            else
            {
                return true;
            }
        }

        public bool Check_Grid_Entries()
        {
            bool returnRangeVal = false;
            double MaxRangeValue = 0;
            for (int i = 0; i <= dGridDetails.Rows.Count-1; i++)
            {
                for (int j = 0; j <= dGridDetails.Columns.Count-1; j++)
                {
                    if (dGridDetails.Columns[j].Index == dGridDetails.Columns["MBQDescription"].Index)
                    {
                        string[] Range;
                        Range = dGridDetails.Rows[i].Cells["MBQDescription"].Value.ToString().Split('-');
                        if (Variabl.gQuoteItemQty >= General.Val(Range[0]) & Variabl.gQuoteItemQty <= General.Val(Range[1]))
                        {
                            QuoteRate = General.Val(dGridDetails.Rows[i].Cells["Rate"].Value.ToString());
                            returnRangeVal = true;
                            //break;
                        }
                        else if (QuoteRate==0 & i == dGridDetails.Rows.Count - 1)
                        {
                            MaxRangeValue = General.Val(Range[1]);
                            QuoteRate = General.Val(dGridDetails.Rows[i].Cells["Rate"].Value.ToString());
                        }
                        
                    }
                    if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Rate"].Index)
                    {
                        if (General.Val(dGridDetails.Rows[i].Cells["Rate"].Value.ToString()) == 0)
                        {
                            MessageBox.Show(Form.ActiveForm, "Rate can not be 0 in Row " + Convert.ToInt32(i+1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return false;
                        }
                    }
                }
            }
            if (returnRangeVal == false & Variabl.gQuoteItemQty < MaxRangeValue)
            {
                MessageBox.Show(Form.ActiveForm, "Quotation Qty = " + Variabl.gQuoteItemQty + " does not fall under any MBQ Range entered. Please enter correct MBQ Range!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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
            if (Convert.ToDouble(txtRate.Text) > 0 & txtMBQDescription.Text.Contains("-")==true)
            {
                //if(rdbNew.Checked==false & rdbExisting.Checked==false)
                //{
                //    MessageBox.Show(Form.ActiveForm, "Please select whether you are adding an existing item or new!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                //    rdbNew.Focus();
                //    return;
                //}

                //if(rdbNew.Checked==true)
                //{
                //    DialogResult res;
                //    res=MessageBox.Show(Form.ActiveForm, "This will create new item. Do you want to continue?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                //    if (res == DialogResult.Yes)
                //    {
                        
                //    }
                //    else
                //        return;
                //}

                DataRow dRow;
                dRow = MBQRatesDetails.NewRow();

                DataColumnCollection columns = MBQRatesDetails.Columns;
                //if (!columns.Contains("ItemCode"))
                //{
                //    MBQRatesDetails.Columns.Add("ItemCode");
                //    MBQRatesDetails.Columns.Add("ItemName");
                //}

                dRow["QuoteId"] = Variabl.gQuoteId;
                dRow["QuoteItemId"] = Variabl.gQuoteItemId;
                dRow["MBQDescription"] = txtMBQDescription.Text;
                //dRow["Qty"] = txtQty.Text;
                dRow["MBQRate"] = txtRate.Text;



                MBQRatesDetails.Rows.Add(dRow);
                dGridAddSlno();
                dGridDetails.DataSource = MBQRatesDetails;

                clearControls();
            }
        }

        private void clearControls()
        {
            //cmbItemCode.SelectedValue = 0;
            //txtQty.Text = "0";
            txtMBQDescription.Text = "";
            txtRate.Text = "0";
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
                //dGridDetails.Rows[i - 1].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + dGridDetails.Rows[i - 1].Cells["ItemId"].Value);
                //dGridDetails.Rows[i - 1].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from EnquiryItem Where ItemId = " + dGridDetails.Rows[i - 1].Cells["ItemId"].Value);
                //dGridDetails.Rows[i - 1].Cells["VendorIds"].ReadOnly = true;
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
                foreach (DataRow tRow in MBQRatesDetails.Rows)
                {
                    if (tRow["SlNo"].ToString() == dGridDetails.CurrentRow.Cells["SlNo"].Value.ToString())
                    {
                        MBQRatesDetails.Rows.Remove(tRow);
                        dGridDetails.DataSource = MBQRatesDetails;
                        break;
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        //private void dGridDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        //{
        //    if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["ProfessionalTaxAmount"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["GrossAmountLowerRange"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["GrossAmountUpperRange"])
        //    {
        //        ClassValidation.validFloat_Gridview_Validating(e);
        //    }
        //}

        

        //private void rdbVerbal_CheckedChanged(object sender, EventArgs e)
        //{
        //    EnableDisableRate();
        //}

        //private void EnableDisableRate()
        //{
        //    if (rdbVerbal.Checked == true)
        //        txtRate.ReadOnly = false;
        //    else
        //        txtRate.ReadOnly = true;
        //}

        //private void rdbOldQuote_CheckedChanged(object sender, EventArgs e)
        //{
        //    EnableDisableRate();
        //}

        //private void rdbNewQuote_CheckedChanged(object sender, EventArgs e)
        //{
        //    EnableDisableRate();
        //}


        public void CalculatePiecePriceForQuote()
        {
            //var i = dGridDetails.SelectedCells[0].RowIndex;
            DataTable Table = null;
            Table = General.Get_DBRec_Details("select * from enquirysalessub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " ");
            //Table.Rows[0]["DrawingNo"].ToString()
            if (Table.Rows.Count > 0)
            {
                if (General.Retrieve_Name("Select CategoryName from Category Where CategoryCode = (Select CategoryCode from EnquiryItem Where ItemId = " + Variabl.gSalesEnquiryItemId + ")").ToUpper().Contains("ASSEMBLY") == false)
                //if (Convert.ToInt32(Table.Rows[0]["AssemblyId"]) == 0) //Item is Componenet
                {
                    Double RMCost = 0;
                    Double NestingX = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["NestingX"]) ? "0" : Table.Rows[0]["NestingX"]);
                    Double NestingY = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["NestingY"]) ? "0" : Table.Rows[0]["NestingY"]);
                    Double NRC = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["NRC"]) ? "0" : Table.Rows[0]["NRC"]);
                    if (Convert.ToBoolean(Table.Rows[0]["ConsiderBlockRMCost"]) == true)
                        RMCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["RMBlockCost"]) ? "0" : Table.Rows[0]["RMBlockCost"]);
                    else
                        RMCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["RMCost"]) ? "0" : Table.Rows[0]["RMCost"]);

                    Double MachininCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["MachiningCost"]) ? "0" : Table.Rows[0]["MachiningCost"]);

                    //Caclulation of SetupCost
                    DataTable MachiningTable;
                    MachiningTable = General.Get_DBRec_Details("select * from EnquirySalesMachiningDetails where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gSalesEnquiryItemId + " ");
                    Double SetupCost,OpSetupMin,BatchSize,JobSetupMin,MachiningTypeCost,RangeMinVal,TotalMachiningCost,MachiningWearMarkupCost,GenMacgMin;
                    SetupCost = 0;
                    TotalMachiningCost = 0;
                    string[] Range;
                    if (MachiningTable.Rows.Count > 0)
                    {
                        Range = txtMBQDescription.Text.Split('-');
                        RangeMinVal = General.Val(Range[0].ToString());
                        OpSetupMin = General.Val(MachiningTable.Rows[0]["OPSetupMins"].ToString());
                        BatchSize = General.Val(Table.Rows[0]["BatchSize"].ToString());
                        JobSetupMin = General.Val(MachiningTable.Rows[0]["JobSetupMins"].ToString());
                        MachiningTypeCost = General.Val(MachiningTable.Rows[0]["MachiningTypeCost"].ToString());
                        SetupCost = (((OpSetupMin / RangeMinVal) + JobSetupMin) * (MachiningTypeCost / 60));

                        GenMacgMin = General.Val(MachiningTable.Rows[0]["MachiningMins"].ToString()) + General.Val(MachiningTable.Rows[0]["AccurateHoleMin"].ToString()) +
                            General.Val(MachiningTable.Rows[0]["ThreadedHoleMin"].ToString());
                        MachiningWearMarkupCost = (((MachiningTypeCost * (General.Val(MachiningTable.Rows[0]["MachineWearMarkup"].ToString()) / 100)) / 60) * GenMacgMin);

                        TotalMachiningCost = (General.Val(MachiningTable.Rows[0]["MachiningCost"].ToString()) + General.Val(MachiningTable.Rows[0]["AddOnCost"].ToString()) + 
                            SetupCost + General.Val(MachiningTable.Rows[0]["CuttingToolHrlyrate"].ToString()) + MachiningWearMarkupCost);
                    }


                    

                    //End of Calculation of Setup cost


                    //   Double SpecialProcessCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["SpecialProcessCost"]) ? "0" : Table.Rows[0]["SpecialProcessCost"]);
                    //Double FixtureCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["FixtureCost"]) ? "0" : Table.Rows[0]["FixtureCost"]);
                    Double FinishingBenchCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["FinishingBenchCost"]) ? "0" : Table.Rows[0]["FinishingBenchCost"]);
                    Double InspectionCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["InspectionCost"]) ? "0" : Table.Rows[0]["InspectionCost"]);
                    Double CMMCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["CMMCost"]) ? "0" : Table.Rows[0]["CMMCost"]);
                    //Double ToolingCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["ToolingCost"]) ? "0" : Table.Rows[0]["ToolingCost"]);
                    Double AdditionalCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["AdditionalCost"]) ? "0" : Table.Rows[0]["AdditionalCost"]);
                    // Double SpecialProcessDetails = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["SpecialProcessDetails"]) ? " " : Table.Rows[0]["SpecialProcessDetails"]);
                    Double YearlyQty = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["YearlyQty"]) ? "0" : Table.Rows[0]["YearlyQty"]);
                    Double TotalSpclProcCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["TotalSpclProcCost"]) ? "0" : Table.Rows[0]["TotalSpclProcCost"]);
                    Double AdditionalCostFromMachining = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["AdditionalCostFromMachining"]) ? "0" : Table.Rows[0]["AdditionalCostFromMachining"]);
                    Double TransportCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["TransportCost"]) ? "0" : Table.Rows[0]["TransportCost"]);
                    Double DeburrCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["DeburrCost"]) ? "0" : Table.Rows[0]["DeburrCost"]);
                    Double PackageCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["PackageCost"]) ? "0" : Table.Rows[0]["PackageCost"]);
                    Double AssemblyCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["AssemblyCost"]) ? "0" : Table.Rows[0]["AssemblyCost"]);

                    //if (Convert.IsDBNull(Convert.ToDouble(dGridDetails.Rows[i].Cells["PiecePrice"].Value)))
                    //{
                    //    dGridDetails.Rows[i].Cells["PiecePrice"].Value = "0";
                    //}

                    //double PiecePrice = Convert.ToDouble(dGridDetails.Rows[i].Cells["PiecePrice"].Value);
                    double PiecePrice = 0;

                    //double RMCostAndNesting = (RMCost / (NestingX * NestingY));
                    //if (RMCost == 0 && NestingX == 0 && NestingY == 0)
                    //{

                    //    RMCostAndNesting = 0;
                    //}

                    //double FixtureAndTooling = (FixtureCost + ToolingCost + AdditionalCostFromMachining) / YearlyQty;
                    //if (FixtureCost == 0 && ToolingCost == 0 && AdditionalCost == 0)
                    //{
                    //    FixtureAndTooling = 0;
                    //}

                    if (Convert.ToBoolean(Table.Rows[0]["IsAmortisedNRC"]) == true)
                    {
                        PiecePrice = (RMCost + TotalMachiningCost + FinishingBenchCost + TotalSpclProcCost + CMMCost + InspectionCost + AdditionalCost + TransportCost + DeburrCost + PackageCost + AssemblyCost + NRC);
                    }
                    else
                    {
                        PiecePrice = (RMCost + TotalMachiningCost + FinishingBenchCost + TotalSpclProcCost + CMMCost + InspectionCost + AdditionalCost + TransportCost + DeburrCost + PackageCost + AssemblyCost);
                    }

                    double Profit = General.Retrieve_Double("Select Profit from MiscMore Where CompanyId = " + Variabl.gCompanyId);

                    PiecePrice = PiecePrice + ((PiecePrice * Profit) / 100);

                    txtRate.Text = PiecePrice.ToString("0.00");
                }  //end of Item is component
                else  //Item is Assembly
                {
                    txtRate.Text = General.Retrieve_Double("Select Sum(PiecePrice) from EnquirySalesSub Where EnquiryId = " + Variabl.gSalesEnquiryId + " and AssemblyId = " + Variabl.gSalesEnquiryItemId + " ").ToString("0.00");
                }
            }
        }

        private void txtMBQDescription_Leave(object sender, EventArgs e)
        {
            if (Variabl.gQuoteType == 3 & txtMBQDescription.Text.Contains("-")==true)
            {
                lblToolTip.Visible = false;
                CalculatePiecePriceForQuote();
            }
        }

        private void txtMBQDescription_MouseHover(object sender, EventArgs e)
        {
            lblToolTip.Visible = true;
        }

        private void txtMBQDescription_Enter(object sender, EventArgs e)
        {
            lblToolTip.Visible = true;
        }

        private void txtMBQDescription_MouseLeave(object sender, EventArgs e)
        {

        }
        

        


    }
}
