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
    public partial class frmMachineDetailsForEDC : Form
    {
        
        public string Remarks { get; set; }

        
        public frmMachineDetailsForEDC()
        {
            InitializeComponent();
        }

         

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmGridRemarks_Load(object sender, EventArgs e)
        {
            General.Get_DBRec_BindGrid(dGridDetails, "Select M.MachId as MachineId, M.MachineSerialNumber as MachineName from Machine M, AlternativeMachineDetails AM Where AM.PrimaryMachId = " + Variabl.gEDCMachineId + " and M.MachId=AM.AlternativeMachId");
            //if (Variabl.gEDCMachineId != "")
            //{
            //    if (Variabl.gEDCMachineId.Contains(",") == true)
            //    {
            //        //string MachId[] =
            //    }
            //}
            //else
            //{

            //}

        }

    }
}

