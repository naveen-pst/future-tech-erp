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
    public partial class frmFetchMoreDetails : Form
    {
        
        public string Remarks { get; set; }

        
        public frmFetchMoreDetails()
        {
            InitializeComponent();
        }

        

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            string Details = "";
            foreach (object Item in chklstMoreDetails.CheckedItems)
            {
                DataRowView castedItem = Item as DataRowView;

                if (Details == "")
                    Details = castedItem[1].ToString();
                else
                    Details = Details + Environment.NewLine + castedItem[1].ToString();
            }
            Variabl.gRCTFetchMoreDetails = Details;

            this.Close();
        }

        private void frmFetchMoreDetails_Load(object sender, EventArgs e)
        {
            General.Load_CheckList(chklstMoreDetails, "select ItemId,CONCAT(Label, ':', Value) as Content from item_More_Details where ItemId = " + Variabl.gRCItemIdId);
        }

    }
}

