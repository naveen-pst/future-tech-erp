using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;

using System.Text;
using System.Windows.Forms;

using System.Xml;
using eTrans.ClassImpl;
using eTrans.ClassDomain;
using eTrans.Modules;


namespace eTrans.Forms
{
    public partial class FrmForm39 : Form
    {

        clsForm39 objForm39 = new clsForm39();
       
        public FrmForm39()
        {
            InitializeComponent();
        }

        private void FrmForm39_Load(object sender, EventArgs e)
        {   
            //ClearFields();
            LoadDefaults();
            ViewFunction();

            if (btnSave.Text == "&Save")
                btneSugam.Visible = false;
            else
                btneSugam.Visible = true;
        }

        public void ClearFields()
        {
            try
            {
                int tmp = 0;
                int tmp1 = 0;
                int tmp2 = 0;
                int tmp3 = 0;
                txtForm39No.Text = "";
                int CurrentYear;
                int PresentYear;
                CurrentYear = General.get_FinYear(DateTime.Now);
                PresentYear = CurrentYear + 1;

                //General.ClearControls(this);

                if (Variabl.gpr_table == "DCCUMINV")
                {
                    tmp1 = General.Retrieve_Id("select max(Form39No) from DCInv where Invdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59#");
                }
                else
                {
                    tmp1 = General.Retrieve_Id("select max(Form39No) from DCInv where DCDate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59#");
                }

                tmp2 = General.Retrieve_Id("select max(Form39No) from DCOutgoingInv where dcdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59#");
                tmp3 = General.Retrieve_Id("select max(form39no) from DCSubConOutGoing where dcdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59#");
                if (tmp1 > tmp2)
                {
                    if (tmp1 > tmp3)
                    {
                        tmp = tmp1 + 1;
                    }
                    else
                    {
                        tmp = tmp3 + 1;
                    }
                }
                else
                {
                    if (tmp2 > tmp3)
                    {
                        tmp = tmp2 + 1;
                    }
                    else
                    {
                        tmp = tmp3 + 1;
                    }
                }
                txtForm39No.Text = tmp.ToString();
                cmbGoodsName.Text = "";
                txtPurpose.Text = "";
                txtLRNo.Text = "";
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        

        public void LoadDefaults()
        {
            if (Variabl.gpr_table == "DCCUMINV")
                General.Load_Combo1(cmbGoodsName, "Select Distinct(GoodsName) from  DCINV  WHERE TRIM(GoodsName)<>'' Order By GoodsName");
            else
                General.Load_Combo1(cmbGoodsName, "Select Distinct(GoodsName) from " + Variabl.gpr_table + " WHERE TRIM(GoodsName)<>'' Order By GoodsName");

            //lblFromToWhom.Text = lblFromToWhom.Text + " " + Variabl.gFromToWhom;
            //lblInvNo.Text = lblInvNo.Text + " " + Variabl.gInvNo;
        }

        public void ViewFunction()
        {
            clsForm39 objForm39 = new clsForm39();
            clsVForm39 objVForm39 = new clsVForm39();

            objVForm39 = objForm39.GetForm39(Variabl.gDcInvoiceID);
            if (objVForm39.Form39No != 0)
            {
                txtForm39No.Text = objVForm39.Form39No.ToString();
                cmbGoodsName.Text = objVForm39.GoodsName.ToString();
                txtGoodsQty.Text = clsVForm39.GoodsQty.ToString();
                txtGoodsVal.Text = clsVForm39.GoodsVal.ToString();
                txtTransMode.Text = clsVForm39.TransMode.ToString();
                txtVehicleNo.Text = clsVForm39.VehicleNo.ToString();
                txtLRNo.Text = objVForm39.Form39LRNo.ToString();
                txtPurpose.Text = objVForm39.Purpose.ToString();
                txtdocuNature.Text = objVForm39.DocuNature.ToString();

                lblFromToWhom.Text = objVForm39.FromToWhom.ToString();
                lblInvNo.Text = objVForm39.CfromInvNo.ToString();
            }
            else
            {
                txtGoodsQty.Text = clsVForm39.GoodsQty.ToString();
                txtGoodsVal.Text = clsVForm39.GoodsVal.ToString();
                txtTransMode.Text = clsVForm39.TransMode.ToString();
                txtVehicleNo.Text = clsVForm39.VehicleNo.ToString();
                lblFromToWhom.Text = objVForm39.FromToWhom.ToString();
                lblInvNo.Text = objVForm39.CfromInvNo.ToString();
                txtdocuNature.Text = objVForm39.DocuNature.ToString();
                ClearFields();
            }

            if (objVForm39.Form39No == 0)
                btnSave.Text = "&Save";
            else
                btnSave.Text = "&Update";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            funSave();
            btneSugam.Visible = true;
        }

        private bool isvalid()
        {

            if (string.IsNullOrEmpty(cmbGoodsName.Text.Trim(' ')))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter the Goods Name", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                cmbGoodsName.Focus();
                return false;
            }
            else if (string.IsNullOrEmpty(txtGoodsQty.Text.Trim(' ')))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter the Goods Qty ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                txtGoodsQty.Focus();
                return false;
            }
            else if (string.IsNullOrEmpty(txtGoodsVal.Text.Trim(' ')))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter the Goods Value", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                txtGoodsVal.Focus();
                return false;
            }
            return true;

        }

        public bool chk_for_modification()
        {
            //int CurrentYear;
            //int PresentYear;
            //CurrentYear = General.get_FinYear(DateTime.Now);
            //PresentYear = CurrentYear + 1;
            if (Variabl.gpr_table == "DCINV")
            {
                if (General.Chk_Rec_Exist("select count(*) from DcInv where dcdate between #4/1/" + General.get_FinYear(clsVForm39.InvDate) + "# and #3/31/" + (General.get_FinYear(clsVForm39.InvDate) + 1) + " 23:59# and Form39No=" + Convert.ToInt16(txtForm39No.Text) + " and Dcinvid<>" + (Variabl.gDcInvoiceID)) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "VAT 515 Sl.No. Already exists...Try Another!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    txtForm39No.Focus();
                    return false;
                }
                if (General.Chk_Rec_Exist("select count(*) from DcOutgoingInv where  dcdate between #4/1/" + General.get_FinYear(clsVForm39.InvDate) + "# and #3/31/" + (General.get_FinYear(clsVForm39.InvDate) + 1) + " 23:59# and Form39No=" + Convert.ToInt16(txtForm39No.Text)) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "VAT 515 Sl.No. Already exists in DC Labour Work...Try Another!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    txtForm39No.Focus();
                    return false;
                }
                if (General.Chk_Rec_Exist("select count(*) from DcSubConOutgoing where  dcdate between #4/1/" + General.get_FinYear(clsVForm39.InvDate) + "# and #3/31/" + (General.get_FinYear(clsVForm39.InvDate) + 1) + " 23:59# and Form39No=" + Convert.ToInt16(txtForm39No.Text)) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "VAT 515 Sl.No. Already exists...Try Another!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    txtForm39No.Focus();
                    return false;
                }

            }
            else if (Variabl.gpr_table == "DCCUMINV")
            {
                if (General.Chk_Rec_Exist("select count(*) from DcInv where InvDate between #4/1/" + General.get_FinYear(clsVForm39.InvDate) + "# and #3/31/" + (General.get_FinYear(clsVForm39.InvDate) + 1) + " 23:59# and Form39No=" + Convert.ToInt16(txtForm39No.Text) + " and Dcinvid<>" + (Variabl.gDcInvoiceID)) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "VAT 515 Sl.No. Already exists...Try Another!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    txtForm39No.Focus();
                    return false;
                }
                if (General.Chk_Rec_Exist("select count(*) from DcInv where dcdate between #4/1/" + General.get_FinYear(clsVForm39.InvDate) + "# and #3/31/" + (General.get_FinYear(clsVForm39.InvDate) + 1) + " 23:59# and Form39No=" + Convert.ToInt16(txtForm39No.Text) + " and Dcinvid<>" + (Variabl.gDcInvoiceID)) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "VAT 515 Sl.No. Already exists...Try Another!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    txtForm39No.Focus();
                    return false;
                }
                if (General.Chk_Rec_Exist("select count(*) from DcOutgoingInv where  dcdate between #4/1/" + General.get_FinYear(clsVForm39.InvDate) + "# and #3/31/" + (General.get_FinYear(clsVForm39.InvDate) + 1) + " 23:59# and Form39No=" + Convert.ToInt16(txtForm39No.Text)) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "VAT 515 Sl.No. Already exists in DC Labour Work...Try Another!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    txtForm39No.Focus();
                    return false;
                }
                if (General.Chk_Rec_Exist("select count(*) from DcSubConOutgoing where  dcdate between #4/1/" + General.get_FinYear(clsVForm39.InvDate) + "# and #3/31/" + (General.get_FinYear(clsVForm39.InvDate) + 1) + " 23:59# and Form39No=" + Convert.ToInt16(txtForm39No.Text)) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "VAT 515 Sl.No. Already exists...Try Another!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    txtForm39No.Focus();
                    return false;
                }
            }
            else if (Variabl.gpr_table == "DCOUTGOINGINV")
            {
                if (General.Chk_Rec_Exist("select count(*) from DcOutgoingInv where  dcdate between #4/1/" + General.get_FinYear(clsVForm39.InvDate) + "# and #3/31/" + (General.get_FinYear(clsVForm39.InvDate) + 1) + " 23:59# and Form39No=" + Convert.ToInt32(txtForm39No.Text) + " and Dcid<>" + Variabl.gDcInvoiceID) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "VAT 515 Sl.No. Already exists...Try Another!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    txtForm39No.Focus();
                    return false;
                }
                if (General.Chk_Rec_Exist("select count(*) from DcInv where dcdate between #4/1/" + General.get_FinYear(clsVForm39.InvDate) + "# and #3/31/" + (General.get_FinYear(clsVForm39.InvDate) + 1) + " 23:59# and Form39No=" + Convert.ToInt32(txtForm39No.Text)) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "VAT 515 Sl.No. Already exists in DC Manufacturing...Try Another!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    txtForm39No.Focus();
                    return false;
                }
                if (General.Chk_Rec_Exist("select count(*) from DcSubConOutgoing where  dcdate between #4/1/" + General.get_FinYear(clsVForm39.InvDate) + "# and #3/31/" + (General.get_FinYear(clsVForm39.InvDate) + 1) + " 23:59# and Form39No=" + Convert.ToInt32(txtForm39No.Text)) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "VAT 515 Sl.No. Already exists...Try Another!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    txtForm39No.Focus();
                    return false;
                }
            }
            else //for DCSUBCONOUTGOING
            {
                if (General.Chk_Rec_Exist("select count(*) from DcSubConOutgoing where  dcdate between #4/1/" + General.get_FinYear(clsVForm39.InvDate) + "# and #3/31/" + (General.get_FinYear(clsVForm39.InvDate) + 1) + " 23:59# and Form39No=" + Convert.ToInt32(txtForm39No.Text) + " and Dcid<>" + Variabl.gDcInvoiceID) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "VAT 515 Sl.No. Already exists...Try Another!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    txtForm39No.Focus();
                    return false;
                }
                if (General.Chk_Rec_Exist("select count(*) from DcInv where dcdate between #4/1/" + General.get_FinYear(clsVForm39.InvDate) + "# and #3/31/" + (General.get_FinYear(clsVForm39.InvDate) + 1) + " 23:59# and Form39No=" + Convert.ToInt32(txtForm39No.Text)) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "VAT 515 Sl.No. Already exists in DC Manufacturing...Try Another!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    txtForm39No.Focus();
                    return false;
                }
                if (General.Chk_Rec_Exist("select count(*) from DcOutgoingInv where  dcdate between #4/1/" + General.get_FinYear(clsVForm39.InvDate) + "# and #3/31/" + (General.get_FinYear(clsVForm39.InvDate) + 1) + " 23:59# and Form39No=" + Convert.ToInt32(txtForm39No.Text)) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "VAT 515 Sl.No. Already exists in DC Labour Work...Try Another!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    txtForm39No.Focus();
                    return false;
                }
            }

            return true;

        }

        private void funSave()
        {
            try
            {
                clsForm39 objForm39 = new clsForm39();
                clsVForm39 objVForm39 = new clsVForm39();

                if (chk_for_modification() == true)
                {
                    if (isvalid())
                    {
                        objVForm39.Form39No = Convert.ToInt16(txtForm39No.Text);
                        objVForm39.GoodsName = cmbGoodsName.Text;
                        clsVForm39.GoodsQty = txtGoodsQty.Text;
                        clsVForm39.GoodsVal = Convert.ToInt16(txtGoodsVal.Text);
                        clsVForm39.TransMode = txtTransMode.Text;
                        clsVForm39.VehicleNo = txtVehicleNo.Text;
                        objVForm39.Form39LRNo = txtLRNo.Text;
                        objVForm39.Purpose = txtPurpose.Text;
                        objVForm39.DocuNature = txtdocuNature.Text;

                        objVForm39.FromToWhom = lblFromToWhom.Text;
                        objVForm39.CfromInvNo = lblInvNo.Text;

                        DialogResult res;
                        if (btnSave.Text == "&Save")
                            res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                        else
                            res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                        if (res == DialogResult.Yes)
                        {
                            if (objForm39.SaveForm39(objVForm39) == true)
                            {
                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            }
                            else
                            {
                                MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                            }

                        }
                        if (txtForm39No.Text == "" || Convert.ToInt16(txtForm39No.Text) == 0)
                        {
                            btnSave.Text = "&Save";
                        }
                        else
                        {
                            btnSave.Text = "&Update";
                        }
                    }
                }


            }

            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
         

        
       

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);           
        }

        private void txtGoodsVal_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtGoodsVal);
        }

        private void txtForm39No_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtForm39No);
        }

        private void btneSugam_Click(object sender, EventArgs e)
        {
            FrmeSugam chFrmeSugam = new FrmeSugam();
            chFrmeSugam.ShowDialog();
        }

        // //Pavan: For generating XML File
        private void cmdSales_Click(object sender, EventArgs e) 
        {
            clsVForm39 objVForm39 = new clsVForm39();

            string strXmlfilename = "";
            DateTime frmdt = DateTime.Parse(dtpFrom.Value.ToString());
            DateTime todt = DateTime.Parse(dtpTo.Value.ToString());
            if (frmdt > todt)
            {
                MessageBox.Show("Please check the entered dates!");
                return;
            }


            strXmlfilename = "D:/SalesXML.xml";
            if (System.IO.File.Exists(@"" + strXmlfilename)) System.IO.File.Delete(@"" + strXmlfilename);

            XmlTextWriter textWriter = new XmlTextWriter(strXmlfilename, null);

            textWriter.WriteStartDocument();

            textWriter.WriteStartElement("VAT505_req");
            textWriter.WriteStartElement("Vat505_Det"); // header start


            textWriter.WriteStartElement("Tin", "");// tin start   ===   MyVATRegNo  Misc
            textWriter.WriteString(General.Retrieve_Name("Select MyVATRegNo from Misc where CompanyId = 1 "));
            textWriter.WriteEndElement();   //Tin end

            DataTable table = new DataTable();  //(Variabl.gDcInvoiceID
            table = General.Get_DBRec_Details("Select * from DcInv Where DcInvId = " + Variabl.gDcInvoiceID + " ");

            textWriter.WriteStartElement("InvNo", ""); // inv no start  table.Rows[0]["InvId"].ToString();
            textWriter.WriteString(table.Rows[0]["InvNo"].ToString());
            textWriter.WriteEndElement(); //inv no end


            textWriter.WriteStartElement("InvDt", "");// inv date start  
            textWriter.WriteString(Convert.ToDateTime(table.Rows[0]["InvDate"]).ToString("dd-MM-yyyy"));
            textWriter.WriteEndElement();// inv date end


            textWriter.WriteStartElement("Dn_dt", "");
            textWriter.WriteString(table.Rows[0]["DcDate"].ToString());
            textWriter.WriteEndElement();


            DataTable table1 = new DataTable();
            objVForm39.CustId = General.Retrieve_Id("select CustId from DcInv where  DcInvId = " + Variabl.gDcInvoiceID + " ");
            table1 = General.Get_DBRec_Details("select * from Customer where CustId = " + objVForm39.CustId + " ");


            textWriter.WriteStartElement("Buy_Tin", "");
            textWriter.WriteString(table1.Rows[0]["VATRegNo"].ToString());
            textWriter.WriteEndElement();


            textWriter.WriteStartElement("Buy_Nm", "");
            textWriter.WriteString(table1.Rows[0]["CustName"].ToString());
            textWriter.WriteEndElement();


            textWriter.WriteStartElement("Fro_Place", "");// TransFrom
            textWriter.WriteString(table.Rows[0]["TransFrom"].ToString());
            textWriter.WriteEndElement();


            textWriter.WriteStartElement("To_Place", ""); // TransTo
            textWriter.WriteString(table.Rows[0]["TransTo"].ToString());
            textWriter.WriteEndElement();


            textWriter.WriteStartElement("Goods_Desc", "");//GoodsName
            textWriter.WriteString(table.Rows[0]["GoodsName"].ToString());
            textWriter.WriteEndElement();


            textWriter.WriteStartElement("Qty_unit_det", ""); // GoodsQty
            textWriter.WriteString(txtGoodsQty.Text);
            textWriter.WriteEndElement();


            textWriter.WriteStartElement("NetVal", "");//GoodsVal  TotVal
            textWriter.WriteString(txtGoodsVal.Text);
            textWriter.WriteEndElement();

            if (Convert.ToDecimal(table.Rows[0]["CST"].ToString()) > 0) // this can also b done in a single line coding
            {
                decimal TaxVal1 ;
                decimal TaxVal2 ;
                decimal TotalTax;
                TaxVal1 = (Convert.ToDecimal(table.Rows[0]["GoodsVal"].ToString()));// *(table.Rows[0]["CST"].ToString);
                TaxVal2 = (Convert.ToDecimal(table.Rows[0]["CST"].ToString())/100);
                TotalTax = TaxVal1 * TaxVal2;
           
                textWriter.WriteStartElement("TaxVal", "");//
                textWriter.WriteString(TotalTax.ToString());
                textWriter.WriteEndElement();
            }


            if (Convert.ToDecimal(table.Rows[0]["VAT"].ToString()) > 0)
            {
                decimal TaxVal1;
                decimal TaxVal2;
                decimal TotalTax;
                TaxVal1 = (Convert.ToDecimal(table.Rows[0]["GoodsVal"].ToString()));// *(table.Rows[0]["CST"].ToString);
                TaxVal2 = (Convert.ToDecimal(table.Rows[0]["VAT"].ToString()) / 100);
                TotalTax = TaxVal1 * TaxVal2;

                textWriter.WriteStartElement("TaxVal", "");//
                textWriter.WriteString(TotalTax.ToString());
                textWriter.WriteEndElement();
            }


            textWriter.WriteStartElement("OthVal", "");
            textWriter.WriteString("2014/10/14");
            textWriter.WriteEndElement();


            textWriter.WriteStartElement("Tr_Veh_Own", "");//Transport
            textWriter.WriteString(txtTransMode.Text);
            textWriter.WriteEndElement();


            textWriter.WriteStartElement("Veh_No", "");//Vehicle no
            textWriter.WriteString(txtVehicleNo.Text);
            textWriter.WriteEndElement();


            textWriter.WriteStartElement("Gc_Lr_No", "");//Form39LRNo
            textWriter.WriteString(txtLRNo.Text);
            textWriter.WriteEndElement();


            textWriter.WriteStartElement("Trans_Goods_Cat", "");
            textWriter.WriteString("");
            textWriter.WriteEndElement();


            textWriter.WriteStartElement("Doc_type", "");
            textWriter.WriteString("");
            textWriter.WriteEndElement();


            textWriter.WriteStartElement("Comm_Code", "");
            textWriter.WriteString("");
            textWriter.WriteEndElement();


            textWriter.WriteStartElement("State_Cat", "");
            textWriter.WriteString("29");
            textWriter.WriteEndElement();

            textWriter.WriteEndElement();   //HEADER end



            MessageBox.Show("XML file created successfully!");

            textWriter.WriteEndElement();   //SVCURRENTCOMPANY

            textWriter.WriteEndDocument();
            textWriter.Close();



            
            //string source = "Select * from DcInv Where InvDateT between #" + frmdt.ToString("MM/dd/yyyy") + "# and #" + todt.ToString("MM/dd/yyyy") + " 23:59# ";
           






        }

        

       

        
      

      
       
        

       

        
       



        

       

       


    }
}
