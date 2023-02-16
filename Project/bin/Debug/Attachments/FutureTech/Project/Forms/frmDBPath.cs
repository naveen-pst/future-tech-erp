using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using eTrans.ClassDomain;
using eTrans.ClassImpl;
using eTrans.Modules;

namespace eTrans.Forms
{
    public partial class frmDBPath : Form
    {
        bool new_flag;
        int NoOfItems = 0;
        DataTable DBPathGridDetails = new DataTable();

        public frmDBPath()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyPress += new KeyPressEventHandler(Control_KeyPress);
        }
        private void frmDBPath_Load(object sender, EventArgs e)
        {
            
            clsDBPath objDBPath = new clsDBPath();
            clsVDBPath objVDBPath = new clsVDBPath();

           
            txtCompanyId.Text = Variabl.gCompanyId.ToString();
            DBPathGridDetails = objDBPath.GetGridDBDetails(txtCompanyId.Text.Trim());

            dGridDetails.AutoGenerateColumns = false;
            dGridDetails.DataSource = DBPathGridDetails;

        }
        public void ClearFields()
        {
            try
            {
                //General.ClearControls(this);
                
                DBPathGridDetails = General.Clear_Grid("DBPath", "SlNo");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = DBPathGridDetails;
               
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

        private void dGridDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dGridDetails_Click(object sender, EventArgs e)
        {
            if (dGridDetails.RowCount == 0)
                btnAddRecord_Click(sender, e);
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            if (CheckblankRow() == false)
            {
                DataRow dRow;
                dRow = DBPathGridDetails.NewRow();
                dRow["dataBasePath"] = "";
                DBPathGridDetails.Rows.Add(dRow);
                dGridDetails.DataSource = DBPathGridDetails;
                dGridAddSlno();
            }
        }
        public bool CheckblankRow()
        {
            bool res = false;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["PathName"].Value.ToString() == "")
                {
                    res = true;
                }
            }
            return res;
        }

        private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            dGridDetails.CurrentCell.Style.BackColor = Color.SkyBlue;
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["PathName"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["PathName"].Value = "";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (isvalid() == true)
                {

                    clsDBPath objDBPath = new clsDBPath();
                    clsVDBPath objVDBPath = new clsVDBPath();

                    //getGvDetailsIntoTable();
                    DialogResult res;
                    res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        funDelete();
                        getGvDetailsIntoTable();
                        NoOfItems = DBPathGridDetails.Rows.Count;
                        objDBPath.SaveGridDBPath(DBPathGridDetails);
                        MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                    }
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }


                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }

        }

        public bool isvalid()
        {
            if (dGridDetails.RowCount == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please! enter the Database name..", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                return false;
            }
            else if (getValidForFlex() == false)
            {
                return false;
            }

            else
            {
                return true;
            }
        }

        private bool getValidForFlex()
        {

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["PathName"].Value == null || tGVRow.Cells["PathName"].Value.ToString() == "" || tGVRow.Cells["PathName"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, " Enter the DataBase Name  .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 6)
                    return false;
                } 
            }
            return true;
        }
        

        private void funDelete()
        {
            try
            {
                clsDBPath objDBPath = new clsDBPath();
                objDBPath.DeleteDBPath(DBPathGridDetails);
              
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        public void getGvDetailsIntoTable()
        {
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    DBPathGridDetails.Rows[i]["CompanyId"] = txtCompanyId.Text.Trim().ToString();
                    DBPathGridDetails.Rows[i]["dataBasePath"] = dGridDetails.Rows[i].Cells["PathName"].Value;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void dGridDetails_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            dGridDetails.CurrentCell.Style.BackColor = Color.White;
        }

        private void Control_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                int iColumn = dGridDetails.CurrentCell.ColumnIndex;
                int iRow = dGridDetails.CurrentCell.RowIndex;
                int iRowCount = dGridDetails.Rows.Count;
                if (iColumn == dGridDetails.Columns["PathName"].Index)
                {
                    btnAddRecord_Click(sender, e);
                    if (dGridDetails.Rows.Count == iRowCount + 1)
                        dGridDetails.CurrentCell = dGridDetails["SlNo", iRow + 1];
                }
            }
        }

       



      

      

      


      





    }
}
