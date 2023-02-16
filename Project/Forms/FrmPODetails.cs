using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Globalization;

using System.Text;
using System.Windows.Forms;


using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class FrmPODetails : Form
    {
        public FrmPODetails()
        {
            InitializeComponent();
        }

        private void FrmPODetails_Load(object sender, EventArgs e)
        {
            General.Get_DBRec_BindGrid(dGridDetails, "Select POId ,PONo ,PoDate ,(select CustName from Customer where CustId = MfgPO.CustId) as CustomerName,NoOfItems,PurchVal as TotalAmt from MfgPO Where CustId = " + Variabl.gCustId + " and PITally = false and ProfInvNo IS null");
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Variabl.gPOId = "";
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                if (Convert.ToBoolean(dGridDetails.Rows[i].Cells["POSel"].Value) == true)
                    if (Variabl.gPOId == "")
                        Variabl.gPOId = dGridDetails.Rows[i].Cells["POId"].Value.ToString();
                    else
                        Variabl.gPOId = Variabl.gPOId + "," + dGridDetails.Rows[i].Cells["POId"].Value.ToString();
            }
            //FrmInvoiceProforma.load_PODetails(Variabl.gPOId);
            //Variabl.gPOId.Remove(0,1);
            DialogResult  = DialogResult.OK;
        }

       
    }
}
