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
    public partial class FrmPrintInfo : Form
    {
        DataTable PIdGridDetails = new DataTable();
        public FrmPrintInfo()
        {
            InitializeComponent();
        }

        private enum Enum_SetFormState
        {            
            eSave = 1,           
            eBrows = 2,
            eLoad = 3
        }

        public void SetFormState(int eFlag)
        {
            switch (eFlag)
            {
                case 1: //Save
                    btnSave.Enabled = true;
                    btnSave.Text = "&Save";
                    grpPrintInfo.Enabled = true;
                    break;

                case 2: //Brows                   
                    btnSave.Enabled = false;
                    btnSave.Text = "&Save";
                    grpPrintInfo.Enabled = false;
                    break;

                case 3: //load
                    btnSave.Enabled = true;
                    btnSave.Text = "&Save";
                    grpPrintInfo.Enabled = true;
                    break;
            }
        }

       
        private void FrmPrintInfo_Load(object sender, EventArgs e)
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad));
            ClearFields();
            LoadDefaults();
        }

        public void ClearFields()
        {
            try
            {
                clsPrintInfo objPrintInfo = new clsPrintInfo();
                PIdGridDetails = objPrintInfo.ClearPrintInfoGrid();

                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = PIdGridDetails;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            try
            {
                clsPrintInfo objPrintInfo = new clsPrintInfo();
                PIdGridDetails = objPrintInfo.LoadPrintInfo();
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = PIdGridDetails;
                dGridDetails.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            catch (Exception ex)
            {
                MessageBox.Show(Form.ActiveForm, "Exception caught : " + ex.Message.ToString());
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                clsPrintInfo objPrintInfo = new clsPrintInfo();
                getGvDetailsIntoTable();
                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                if (res == DialogResult.Yes)
                {
                    this.dGridDetails.BindingContext[PIdGridDetails].EndCurrentEdit();
                   
                    objPrintInfo.SaveGridPIDetails(PIdGridDetails);
                    MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                   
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
                    PIdGridDetails.Rows[i]["PIDetailsId"] = dGridDetails.Rows[i].Cells["PIDetailsId"].Value;

                    PIdGridDetails.Rows[i]["PrintTopic"] = dGridDetails.Rows[i].Cells["PrintTopic"].Value;
                    PIdGridDetails.Rows[i]["CurrRows"] = dGridDetails.Rows[i].Cells["CurrRows"].Value;
                    PIdGridDetails.Rows[i]["TotRoHeight"] = dGridDetails.Rows[i].Cells["TotRoHeight"].Value;
                    PIdGridDetails.Rows[i]["IndiviRoHt"] = dGridDetails.Rows[i].Cells["IndiviRoHt"].Value;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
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

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyValue == 46)
            {
                String row;
                row = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString();
                DataRow[] rows;
                rows = PIdGridDetails.Select("SlNo = '" + row + "'");
                foreach (DataRow r in rows)
                    PIdGridDetails.Rows.Remove(r);
            }
        }
    }
}
