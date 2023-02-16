using System;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class frmGridRemarks : Form
    {
        
        public string Remarks { get; set; }

        
        public frmGridRemarks()
        {
            InitializeComponent();
        }

         

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            Remarks = txtRemarks.Text;
            this.Close();
        }

        private void frmGridRemarks_Load(object sender, EventArgs e)
        {
            txtRemarks.Text = Remarks;

        }

    }
}

