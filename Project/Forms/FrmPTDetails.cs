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
    public partial class FrmPTDetails : Form
    {
        DataTable PTdGridDetails = new DataTable();
        public FrmPTDetails()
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
                clsPTDetails objPTDetails = new clsPTDetails();
                PTdGridDetails = objPTDetails.ClearPTDetailsGrid();

                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = PTdGridDetails;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void FrmPTDetails_Load(object sender, EventArgs e)
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad));
            ClearFields();
            LoadDefaults();
        }

        public void LoadDefaults()
        {
            try
            {
                clsPTDetails objPTDetails = new clsPTDetails();

                PTdGridDetails = objPTDetails.GetGridPTDetails(Variabl.gCompanyId);

                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = PTdGridDetails;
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
                    clsPTDetails objPTDetails = new clsPTDetails();
                   
                    getGvDetailsIntoTable();
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        objPTDetails.SaveGridPTDetails(PTdGridDetails);
                        MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate));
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
                    PTdGridDetails.Rows[i]["CompanyId"] = Variabl.gCompanyId;
                    PTdGridDetails.Rows[i]["PTDetailsId"] = dGridDetails.Rows[i].Cells["PTDetailsId"].Value;

                    PTdGridDetails.Rows[i]["ProfessionalTaxAmount"] = dGridDetails.Rows[i].Cells["ProfessionalTaxAmount"].Value;
                    PTdGridDetails.Rows[i]["GrossAmountLowerRange"] = dGridDetails.Rows[i].Cells["GrossAmountLowerRange"].Value;
                    PTdGridDetails.Rows[i]["GrossAmountUpperRange"] = dGridDetails.Rows[i].Cells["GrossAmountUpperRange"].Value;
                   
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
                MessageBox.Show(Form.ActiveForm, "Please! Add the Items.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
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
            DataRow dRow;
            dRow = PTdGridDetails.NewRow();

            dRow["PTDetailsId"] = 0;
            dRow["ProfessionalTaxAmount"] = 0;
            dRow["GrossAmountLowerRange"] = 0;
            dRow["GrossAmountUpperRange"] = 0;          
          

            PTdGridDetails.Rows.Add(dRow);

            dGridDetails.DataSource = PTdGridDetails;

            dGridAddSlno();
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
                foreach (DataRow tRow in PTdGridDetails.Rows)
                {
                    if (tRow["PTDetailsId"].ToString() == dGridDetails.CurrentRow.Cells["PTDetailsId"].Value.ToString())
                    {
                        PTdGridDetails.Rows.Remove(tRow);
                        dGridDetails.DataSource = PTdGridDetails;
                        break;
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void dGridDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["ProfessionalTaxAmount"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["GrossAmountLowerRange"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["GrossAmountUpperRange"])
            {
                ClassValidation.validFloat_Gridview_Validating(e);
            }
        }  


    }
}
