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
    public partial class FrmSubConPOProcessDetails : Form
    {

        DataTable SubConProcessesDetails = new DataTable();
        public double QuoteRate { get; set; }

        public FrmSubConPOProcessDetails()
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
                SubConProcessesDetails = General.Clear_Grid("SubConPOProcessDetails", "RefPOId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = SubConProcessesDetails;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void FrmSubConPOProcessDetails_Load(object sender, EventArgs e)
        {
            //SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad));
            ClearFields();
            LoadDefaults();
            //SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate));
            grpPTDetails.Enabled = true;
            
        }

        public void LoadDefaults()
        {
            try
            {


                lblPOId.Text = Variabl.gSubConPOId.ToString();
                lblPONo.Text = Variabl.gSubConPONo.ToString();
                lblForPart.Text = "For Part: " + General.Retrieve_Name("Select CONCAT(CompRefNo,'(',ItemCode,')') from Item Where ItemId=" + Variabl.gSubConPOForPartId);
                lblItem.Text = "Item: " + General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + Variabl.gSubConPOItemId);
                General.Load_Combo(cmbProcesName, "select ProcID,ProcName from Process order by ProcName");

                if (General.Chk_Rec_Exist("Select * from SubConPOProcessDetails Where RefPOId = " + Variabl.gSubConPOId + " and RefItemId = " + Variabl.gSubConPOItemId + " and RefForPartId = " + Variabl.gSubConPOForPartId) == true)
                {
                    SubConProcessesDetails = General.Get_DBRec_Details("Select SPOP.RefPOId,SPOP.RefItemId,SPOP.ProcId,SPOP.SProcessid,SPOP.RefForPartId,P.ProcName as Process, " +
                        "SP.ProcessName as ProcessSpecification from SubConPOProcessDetails SPOP,Process P, SpecialProcess SP Where SPOP.RefPOId = " + Variabl.gSubConPOId +
                        " and SPOP.RefItemId = " + Variabl.gSubConPOItemId + " and RefForPartId = " + Variabl.gSubConPOForPartId + " and SPOP.ProcId=P.ProcId and SPOP.SProcessid=SP.SProcessid");
                    if (SubConProcessesDetails.Rows.Count > 0)
                        dGridDetails.DataSource = SubConProcessesDetails;
                    //for(int i=0; i<dGridDetails.Rows.Count; i++)
                    //{
                    //    dGridDetails.Rows[i].Cells["Process"].Value = General.Retrieve_Name("Select ProcName as Process from Process Where ProcId=" + dGridDetails.Rows[i].Cells["ProcId"].Value.ToString());
                    //    dGridDetails.Rows[i].Cells["ProcessSpecification"].Value = General.Retrieve_Name("Select ProcessName as ProcessSpecification from SpecialProcess Where SProcessid=" + dGridDetails.Rows[i].Cells["SProcessid"].Value.ToString());
                    //}
                }
                else if (Variabl.gSubConPOProcessDetails != null)
                {
                    if (Variabl.gSubConPOProcessDetails[Variabl.gSubConPOSlNo] != null)
                    {
                        dGridDetails.DataSource = Variabl.gSubConPOProcessDetails[Variabl.gSubConPOSlNo];
                    }
                    else
                    {
                        dGridDetails.DataSource = null;
                        dGridDetails.Rows.Clear();
                    }
                }
                else
                {
                    dGridDetails.DataSource = null;
                    dGridDetails.Rows.Clear();
                }

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Variabl.gSubConPOProcessDetails[Variabl.gSubConPOSlNo] = General.Grid_to_Table(dGridDetails);
            this.Close();

        }

        private void funEdit()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit));
        }

        


        

        public bool PageValid()
        {
            if (dGridDetails.RowCount <= 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please Add the Items.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                btnAddRecord.Focus();
                return false;
            }
            //if (Check_Grid_Entries() == false)
            //    return false;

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
            if (Convert.ToInt32(cmbProcesName.SelectedValue) > 0 & Convert.ToInt32(CmbProcessSpecification.SelectedValue) > 0)
            {
                

                DataRow dRow;
                dRow = SubConProcessesDetails.NewRow();

                DataColumnCollection columns = SubConProcessesDetails.Columns;
                if (!columns.Contains("Process"))
                {
                    SubConProcessesDetails.Columns.Add("Process");
                    SubConProcessesDetails.Columns.Add("ProcessSpecification");
                }

                dRow["ProcId"] = cmbProcesName.SelectedValue;
                dRow["SProcessid"] = CmbProcessSpecification.SelectedValue;
                dRow["Process"] = General.Retrieve_Name("Select ProcName from Process Where ProcId=" + cmbProcesName.SelectedValue);
                dRow["ProcessSpecification"] = General.Retrieve_Name("Select ProcessName from SpecialProcess Where SProcessid=" + CmbProcessSpecification.SelectedValue);
                dRow["RefPOId"] = Variabl.gSubConPOId;
                dRow["RefItemId"] = Variabl.gSubConPOItemId;
                dRow["RefForPartId"] = Variabl.gSubConPOForPartId;



                SubConProcessesDetails.Rows.Add(dRow);
                dGridAddSlno();
                dGridDetails.DataSource = SubConProcessesDetails;

                clearControls();
            }
        }

        private void clearControls()
        {
            //cmbItemCode.SelectedValue = 0;
            //txtQty.Text = "0";
            cmbProcesName.SelectedValue = 0;
            CmbProcessSpecification.SelectedValue = 0;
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
                foreach (DataRow tRow in SubConProcessesDetails.Rows)
                {
                    if (tRow["SProcessid"].ToString() == dGridDetails.CurrentRow.Cells["SProcessid"].Value.ToString())
                    {
                        SubConProcessesDetails.Rows.Remove(tRow);
                        dGridDetails.DataSource = SubConProcessesDetails;
                        break;
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void cmbProcesName_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if(Convert.ToInt32(cmbProcesName.SelectedValue)>0)
                General.Load_Combo(CmbProcessSpecification, "Select SProcessid,ProcessName from SpecialProcess Where MainProcessId=" + cmbProcesName.SelectedValue + " order by ProcessName");
        }

        private void CmbProcessSpecification_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) { return; }
            string text = CmbProcessSpecification.GetItemText(CmbProcessSpecification.Items[e.Index]);
            e.DrawBackground();
            using (SolidBrush br = new SolidBrush(e.ForeColor))
            {
                e.Graphics.DrawString(text, e.Font, br, e.Bounds);
            }
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                toolTip1.Show(text, CmbProcessSpecification, e.Bounds.Right, e.Bounds.Bottom);
            }
            e.DrawFocusRectangle();
        }

        private void CmbProcessSpecification_DropDownClosed(object sender, EventArgs e)
        {
            toolTip1.Hide(CmbProcessSpecification);
        }
    }
}
