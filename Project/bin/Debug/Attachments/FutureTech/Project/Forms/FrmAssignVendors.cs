using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class FrmAssignVendors : Form
    {
        public FrmAssignVendors()
        {
            InitializeComponent();
        }

        string TableName = "", FieldName = "";

        private void FrmAssignVendors_Load(object sender, EventArgs e)
        {
            //string TableName = "",FieldName="";
            if (Variabl.gItemCategory == "Raw Material")
            {
                TableName = "EnquirySalesSub";
                FieldName = "RMVendIds";
            }
            else if (Variabl.gItemCategory == "Special Tools")
            {
                TableName = "EnquiryItemSpecialTools";
                FieldName = "SpecialToolVendIds";
            }
            else if (Variabl.gItemCategory == "Gauges")
            {
                TableName = "EnquiryItemGauges";
                FieldName = "GaugesVendIds";
            }
            else if (Variabl.gItemCategory == "Standard Part")
            {
                TableName = "EnquirySalesSub";
                FieldName = "StandardPartVendIds";
            }

            lblCategory.Text = "Assigning Vendors for " + Variabl.gItemCategory + " : " + General.Retrieve_Name("select ItemCode from EnquiryItem where ItemId = " + Variabl.gItemRMId);
            lblEnquiryNo.Text = "Enquiry No: " + General.Retrieve_Name("Select EnquiryNo from EnquirySales Where EnquiryId="+ Variabl.gSalesEnquiryId);
            lblPartNo.Text = "Part No: " + General.Retrieve_Name("Select ItemCode from EnquiryItem where ItemId =" + Variabl.gItemRMId);
            if (Variabl.gSalesEnquiryAssyId>0)
            {
                lblAssembly.Visible = true;
                lblAssembly.Text = "Assembly: " + General.Retrieve_Name("Select ItemCode from EnquiryItem where ItemId =" + Variabl.gSalesEnquiryAssyId);
            }

            if (TableName == "EnquirySalesSub" & Variabl.gItemCategory == "Raw Material")
                General.Load_List(chklstVendors, "Select * from Vendor Where VendId in (Select NameId from ItemSub Where ClassId=3 and ItemId = " + Variabl.gItemRMId + ")");
            else
                General.Load_List(chklstVendors, "Select * from Vendor Where VendId in (Select NameId from EnquiryItemSub Where ClassId=3 and ItemId = " + Variabl.gItemRMId + ")");
            
            //By suresh on 12/11/2019 adding special tools
            //if (TableName == "EnquiryItemSpecialTools" & Variabl.gItemCategory == "Special Tools")
            //    General.Load_List(chklstVendors, "Select * from Vendor Where VendId in (Select NameId from ItemSub Where ClassId=3 and ItemId = " + Variabl.gItemRMId + ")");
            //else
            //    General.Load_List(chklstVendors, "Select * from Vendor Where VendId in (Select NameId from EnquiryItemSub Where ClassId=3 and ItemId = " + Variabl.gItemRMId + ")");
           
            chkVendors(TableName,FieldName);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string VendIds = "";

            foreach (object itemChecked in chklstVendors.CheckedItems)
            {
                DataRowView castedItem = itemChecked as DataRowView;
                string val = castedItem["VendId"].ToString();
                VendIds += val + ",";
            }
            VendIds = VendIds.TrimEnd(',');

            if (VendIds.Length > 0)
            {
                try
                {
                    DialogResult res = MessageBox.Show("Do you want to update data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        if (Variabl.gItemCategory == "Raw Material")
                        {
                            General.Insert_Update_Delete("Update EnquirySalesSub Set RMVendIds = '" + VendIds + "'  Where ItemId=" + Variabl.gGridRowItemId + " and EnquiryId = " + Variabl.gSalesEnquiryId + " and SlNo =" + Variabl.gGridSlNo);
                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        }
                        else if (Variabl.gItemCategory == "Standard Part")
                        {
                            General.Insert_Update_Delete("Update EnquirySalesSub Set StandardPartVendIds = '" + VendIds + "'  Where ItemId=" + Variabl.gGridRowItemId + " and EnquiryId = " + Variabl.gSalesEnquiryId + " and SlNo =" + Variabl.gGridSlNo);
                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        }
                        else if (Variabl.gItemCategory == "Special Tools" | Variabl.gItemCategory == "Gauges")
                        {
                            General.Insert_Update_Delete("Update " + TableName + " Set " + FieldName + " = '" + VendIds + "'  Where ItemId=" + Variabl.gItemRMId +
                                " and EnquiryId = " + Variabl.gSalesEnquiryId + " and EnquiryItemId=" + Variabl.gSalesEnquiryItemId + " and EnquiryAssyId = " + Variabl.gSalesEnquiryAssyId);
                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        }
                        General.CloseForm(this);
                    }
                }
                catch (Exception ee)
                {
                    MessageBox.Show(ee.Message);
                }
            }
        }

        public void chkVendors(string Table,string FieldName)
        {
            string VendIds = "";
            if (Variabl.gItemCategory == "Raw Material")
            {
                VendIds = General.Retrieve_Name("Select " + FieldName + " from " + Table + " where EnquiryId = " + Variabl.gSalesEnquiryId +
                " and ItemId = " + Variabl.gSalesEnquiryItemId + " and SlNo =" + Variabl.gGridSlNo);
            }
            else if (Variabl.gItemCategory == "Standard Part")
            {
                VendIds = General.Retrieve_Name("Select " + FieldName + " from " + Table + " where EnquiryId = " + Variabl.gSalesEnquiryId +
                " and ItemId = " + Variabl.gSalesEnquiryItemId + " and SlNo =" + Variabl.gGridSlNo + " and AssemblyId = " + Variabl.gSalesEnquiryAssyId);
            }
            else if (Variabl.gItemCategory == "Special Tools" | Variabl.gItemCategory == "Gauges" )
            {
                VendIds = General.Retrieve_Name("Select " + FieldName + " from " + Table + " Where ItemId=" + Variabl.gItemRMId +
                             " and EnquiryItemId = " + Variabl.gSalesEnquiryItemId + " and EnquiryId =" + Variabl.gSalesEnquiryId + " and EnquiryAssyId = " + Variabl.gSalesEnquiryAssyId);
            }


            string[] Vendors = VendIds.Split(',');

            foreach (string VendId in Vendors)
            {
                // chklstSpecialProcess.SelectedItem = VendorName;
                for (int i = 0; i < chklstVendors.Items.Count; i++)
                {
                    if (VendId == ((DataRowView)chklstVendors.Items[i])[0].ToString())
                    {
                        chklstVendors.SetItemChecked(i, true);
                    }
                }
            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

    }
}
