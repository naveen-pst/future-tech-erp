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
    public partial class frmItemDescriptionforAnnexure : Form
    {
        
        public string ItemNameForAnnexure { get; set; }

        
        public frmItemDescriptionforAnnexure()
        {
            InitializeComponent();
        }

         

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            Variabl.gItemNameForAnnexure = txtItemAnnexureDesc.Text;
            this.Close();
        }

        private void frmGridRemarks_Load(object sender, EventArgs e)
        {
            General.Retrieve_Name("select ItemNameForAnnexure from item where itemId = " + Variabl.gItemIdForRMDetails + "");

            txtItemAnnexureDesc.Text = Variabl.gItemNameForAnnexure;

        }

    }
}

