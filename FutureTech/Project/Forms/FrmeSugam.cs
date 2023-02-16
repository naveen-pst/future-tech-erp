using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using eTrans.ClassImpl;
using eTrans.ClassDomain;
using eTrans.Modules;
using mshtml;

using System.Threading;

namespace eTrans.Forms
{
    public partial class FrmeSugam : Form
    {
        public ManualResetEvent allDone = new ManualResetEvent(false);
        public FrmeSugam()
        {
            InitializeComponent();
        }

        private void FrmeSugam_Load(object sender, EventArgs e)
        {
            webBrowser1.Navigate("http://sugam2.kar.nic.in"); //(General.Retrieve_Name("Select eSugamURL from Misc"));
            string UserName = General.Retrieve_Name("Select eSugamId from MiscMore");
            string PW = General.Retrieve_Name("Select eSugamPwd from MiscMore");
            if (UserName == "" && PW == "")
            {
                MessageBox.Show(Form.ActiveForm, "Enter username and password", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                return;
            }
            else
            {
                webBrowser1.Refresh();
                //webBrowser1.Focus();
                btnLogin_Click(sender, e);
                //btnSubmit_Click(sender, e);
            }
        }      

        private void btnLogin_Click(object sender, EventArgs e)
        {

            //webBrowser1.Navigate("http://sugam.kar.nic.in");
            while ((webBrowser1.ReadyState != WebBrowserReadyState.Complete))
            {
                Application.DoEvents();
            }
            //allDone.WaitOne();
            System.Windows.Forms.HtmlDocument doc = webBrowser1.Document;
            HtmlElement username = doc.GetElementById("UserName");
            username.InnerText = "vcube";
            HtmlElement pasword = doc.GetElementById("password");
            pasword.InnerText = "vcube@3651";
            doc.GetElementById("btn_login").InvokeMember("click");



            //System.Windows.Forms.HtmlDocument doc = webBrowser1.Document;
            //HtmlElement username = doc.GetElementById("UserName");
            //username.InnerText = "prayuktisoft";
            //HtmlElement pasword = doc.GetElementById("password");
            //pasword.InnerText = "$1218pst";
            //doc.GetElementById("btn_login").InvokeMember("click");


            //mshtml.HTMLFormElement loginform = doc.GetElementById("btn_login").InvokeMember;
            //loginform.submit();


            //HtmlElement ele = new HtmlElement();            

            // ele = webBrowser1.Document.GetElementById("UserName");
            //if (ele != null)
            //    ele.InnerText = "amalhashim@gmail.com";
            
            //ele = webBrowser1.Document.GetElementById("password");
            //if (ele != null)
            //    ele.InnerText = "password";

            //ele = webBrowser1.Document.GetElementById("btn_login");
            //if (ele != null)
            //    ele.InvokeMember("click");

            //webBrowser1.Document.GetElementById("UserName").InnerText = "vcube";
            //webBrowser1.Document.GetElementById("password").InnerText = "vcube@3651";
            //webBrowser1.Document.GetElementById("btn_login").InvokeMember("click");

           
           
            //webBrowser1.Document.All.GetElementsByName("UserName")[0].SetAttribute("text", "vcube");
            //webBrowser1.Document.All.GetElementsByName("username")[0].SetAttribute("Value", "vcube");

            //HtmlDocument HTML = null;
            ////HtmlElement HTML_INPUT = null;
            // HTML = webBrowser1.Document;

            // foreach (HtmlElement HTML_INPUT in HTML.GetElementById("Username"))
            //{
            //    HTML_INPUT.InnerText = General.Retrieve_Name("Select eSugamId from MiscMore"); //"KLADON"
            //}

            // foreach (HtmlElement HTML_INPUT in HTML.GetElementById("Password"))
            //{
            //    HTML_INPUT.InnerText = General.Retrieve_Name("Select eSugamPwd from MiscMore"); //"KDPL@2006$"
            //}

            // foreach (HtmlElement HTML_INPUT in HTML.GetElementById("btn_login"))
            //{
            //    HTML_INPUT.InvokeMember("click");
            //}
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            DataTable Table;
            System.Windows.Forms.HtmlDocument Doc = webBrowser1.Document;
            webBrowser1.Refresh();
            while ((webBrowser1.ReadyState != WebBrowserReadyState.Complete))
            {
                Application.DoEvents();
            }
            //System.Windows.Forms.HtmlDocument Doc = webBrowser1.Document;            
            //HtmlElement username = doc.GetElementById("UserName");
            //username.InnerText = "vcube";

            switch (Variabl.gpr_table.ToUpper())
            {
                case "DCINV":
                    Table = General.Get_DBRec_Details("Select * from DcInv where dcinvid=" + Variabl.gDcInvoiceID);
                    if (Table.Rows.Count > 0)
                    {
                        webBrowser1.Document.GetElementById("ctl00_MasterContent_txtFromAddrs").InnerText = Table.Rows[0]["TransFrom"].ToString().ToUpper();
                        webBrowser1.Document.GetElementById("ctl00_MasterContent_txtToAddrs").InnerText = Table.Rows[0]["TransTo"].ToString().ToUpper();
                        webBrowser1.Document.GetElementById("ctl00_MasterContent_txt_commodityname").InnerText = Table.Rows[0]["GoodsName"].ToString().ToUpper();
                        webBrowser1.Document.GetElementById("ctl00_MasterContent_txtQuantity").InnerText = Table.Rows[0]["GoodsQty"].ToString();
                        webBrowser1.Document.GetElementById("ctl00_MasterContent_txtValue").InnerText =Table.Rows[0]["GoodsVal"].ToString();
                        webBrowser1.Document.GetElementById("ctl00_MasterContent_txtVehicleOwner").InnerText = Table.Rows[0]["Transport"].ToString().ToUpper();
                        webBrowser1.Document.GetElementById("ctl00_MasterContent_txtVehicleNO").InnerText = Table.Rows[0]["VehicleNo"].ToString().ToUpper();
                        webBrowser1.Document.GetElementById("ctl00_MasterContent_txtGCLRNO").InnerText = Table.Rows[0]["Form39LRNo"].ToString().ToUpper();
                        webBrowser1.Document.GetElementById("ctl00_MasterContent_txtTIN").InnerText = General.Retrieve_Name("Select VATRegNo from Customer Where CustId=" + Convert.ToInt32(Table.Rows[0]["CustId"].ToString()) + ""); //TIN No
                        webBrowser1.Document.GetElementById("ctl00_MasterContent_txtNameAddrs").InnerText = General.Retrieve_Name("Select CustName from Customer Where CustId=" + Convert.ToInt32(Table.Rows[0]["CustId"].ToString()) + ""); //Name & Address
                        webBrowser1.Document.GetElementById("ctl00_MasterContent_txtInvoiceNO").InnerText = Table.Rows[0]["DcNo"].ToString().ToUpper();
                        webBrowser1.Document.GetElementById("ctl00_MasterContent_txtInvoiceDate").InnerText =Table.Rows[0]["DcDate"].ToString();
                    }
                    break;
                case "DCINV(INV)":
                    //clsobj.open_temp_rec("Select * from DcInv where dcinvid= (Select Max(DcInvId) from DcInv Where InvNo = '" + Simulate.Val(frmInvoice.txtInvNo.Text) + "')");
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtFromAddrs").InnerText = clsobj.tmp_Rec.Fields("TransFrom").ToUpper(); //From Place
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtToAddrs").InnerText = clsobj.tmp_Rec.Fields("TransTo").ToUpper(); // To Place
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txt_commodityname").InnerText = clsobj.tmp_Rec.Fields("GoodsName").ToUpper(); // To Place
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtQuantity").InnerText = clsobj.Retrieve_Id("Select Sum(Qty) from DcInvSub Where DcInvId in (Select DcInvId from DcInv Where InvNo = '" + clsobj.tmp_Rec.Fields("InvNo") + "')"); //UCase(clsobj.tmp_Rec.Fields("GoodsQty"))
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtValue").InnerText = clsobj.tmp_Rec.Fields("TotVal"); //Value
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtVehicleOwner").InnerText = clsobj.tmp_Rec.Fields("Transport").ToUpper(); //Trans. Name
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtVehicleNO").InnerText = clsobj.tmp_Rec.Fields("VehicleNo").ToUpper(); //Trans. Name
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtGCLRNO").InnerText = clsobj.tmp_Rec.Fields("Form39LRNo").ToUpper(); //GC/LR No
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtTIN").InnerText = clsobj.Retrieve_Name("Select VATRegNo from Customer Where CustId=" + clsobj.tmp_Rec.Fields("CustId")); //TIN No
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtNameAddrs").InnerText = Convert.ToString(clsobj.Retrieve_Name("Select CustName from Customer Where CustId=" + clsobj.tmp_Rec.Fields("CustId"))).ToUpper(); //Name & Address
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtInvoiceNO").InnerText = clsobj.tmp_Rec.Fields("InvNo").ToUpper(); //Doc No
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtInvoiceDate").InnerText = clsobj.tmp_Rec.Fields("InvDate").ToUpper(); //Doc Date
                    //clsobj.close_temp_rec;
                    break;
                case "DCCUMINV":
                     Table = General.Get_DBRec_Details("Select * from DcInv where dcinvid=" + Variabl.gDcInvoiceID);
                    if (Table.Rows.Count > 0)
                    {
                        //HtmlElement username = Doc.GetElementById("UserName");
                        //username.InnerText = "vcube";
                        //HtmlElement TransFrom;
                        string Trans = Table.Rows[0]["TransFrom"].ToString().ToUpper();
                        HtmlElement TransFrom = Doc.GetElementById("ctl00_MasterContent_txtFromAddrs");
                        TransFrom.InnerText = Trans;
                        //For Each HTML_INPUT In HTML.getElementsByName("Password")
                        //    HTML_INPUT.Value = clsobj.Retrieve_Name("Select eSugamPwd from Misc") '"KDPL@2006$"
                        //Next
                        //HTMLInputElement HTML_INPUT;
                        //foreach (HTMLInputElement HTML_INPUT in Doc.GetElementById("ctl00_MasterContent_txtToAddrs"))
                        //{
                        //    HTML_INPUT.value = Table.Rows[0]["TransTo"].ToString().ToUpper();
                        //}
                        Doc.GetElementById("ctl00_MasterContent_txtToAddrs").InnerText = Table.Rows[0]["TransTo"].ToString().ToUpper();
                        Doc.GetElementById("ctl00_MasterContent_txt_commodityname").InnerText = Table.Rows[0]["GoodsName"].ToString().ToUpper();
                        Doc.GetElementById("ctl00_MasterContent_txtQuantity").InnerText = Table.Rows[0]["GoodsQty"].ToString();
                        Doc.GetElementById("ctl00_MasterContent_txtValue").InnerText =Table.Rows[0]["GoodsVal"].ToString();
                        Doc.GetElementById("ctl00_MasterContent_txtVehicleOwner").InnerText = Table.Rows[0]["Transport"].ToString().ToUpper();
                        Doc.GetElementById("ctl00_MasterContent_txtVehicleNO").InnerText = Table.Rows[0]["VehicleNo"].ToString().ToUpper();
                        Doc.GetElementById("ctl00_MasterContent_txtGCLRNO").InnerText = Table.Rows[0]["Form39LRNo"].ToString().ToUpper();
                        Doc.GetElementById("ctl00_MasterContent_txtTIN").InnerText = General.Retrieve_Name("Select VATRegNo from Customer Where CustId=" + Convert.ToInt32(Table.Rows[0]["CustId"].ToString()) + ""); //TIN No
                        Doc.GetElementById("ctl00_MasterContent_txtNameAddrs").InnerText = General.Retrieve_Name("Select CustName from Customer Where CustId=" + Convert.ToInt32(Table.Rows[0]["CustId"].ToString()) + ""); //Name & Address
                        Doc.GetElementById("ctl00_MasterContent_txtInvoiceNO").InnerText = Table.Rows[0]["InvNo"].ToString().ToUpper();
                        Doc.GetElementById("ctl00_MasterContent_txtInvoiceDate").InnerText = Table.Rows[0]["InvDate"].ToString();
                    }
                    break;

                case "DCOUTGOINGINV":
                    //clsobj.open_temp_rec("Select * from DcOutgoingInv where DcId=" + Simulate.Val(frmDCOutgoing.txtDcID.Text));
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtFromAddrs").InnerText = clsobj.tmp_Rec.Fields("TransFrom").ToUpper(); //From Place
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtToAddrs").InnerText = clsobj.tmp_Rec.Fields("TransTo").ToUpper(); // To Place
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txt_commodityname").InnerText = clsobj.tmp_Rec.Fields("GoodsName").ToUpper(); // To Place
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtQuantity").InnerText = clsobj.tmp_Rec.Fields("GoodsQty").ToUpper(); //sng_totQty & " " & UCase(clsobj.Retrieve_Name("select Measureunit from Item where itemcode='" & Replace(frmDC.msflex.TextMatrix(1, 1), "'", "''") & "'")) 'Qty with Units
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtValue").InnerText = clsobj.tmp_Rec.Fields("GoodsVal"); //Value
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtVehicleOwner").InnerText = clsobj.tmp_Rec.Fields("Transport").ToUpper(); //Trans. Name
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtVehicleNO").InnerText = clsobj.tmp_Rec.Fields("VehicleNo").ToUpper(); //Trans. Name
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtGCLRNO").InnerText = clsobj.tmp_Rec.Fields("Form39LRNo").ToUpper(); //GC/LR No
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtTIN").InnerText = clsobj.Retrieve_Name("Select VATRegNo from Customer Where CustId=" + clsobj.tmp_Rec.Fields("CustId")); //TIN No
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtNameAddrs").InnerText = Convert.ToString(clsobj.Retrieve_Name("Select CustName from Customer Where CustId=" + clsobj.tmp_Rec.Fields("CustId"))).ToUpper(); //Name & Address
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtInvoiceNO").InnerText = clsobj.tmp_Rec.Fields("DcNo").ToUpper(); //Doc No
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtInvoiceDate").InnerText = clsobj.tmp_Rec.Fields("DcDate").ToUpper(); //Doc Date
                    //clsobj.close_temp_rec;
                    break;
                case "DCOUTGOINGINV(INV)":
                    //clsobj.open_temp_rec("Select * from DcOutgoingInv where DcId=(Select Max(DcId) from DcOutgoingInv Where InvNo = '" + Simulate.Val(frmInvoiceL.txtInvNo.Text) + "')");
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtFromAddrs").InnerText = clsobj.tmp_Rec.Fields("TransFrom").ToUpper(); //From Place
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtToAddrs").InnerText = clsobj.tmp_Rec.Fields("TransTo").ToUpper(); // To Place
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txt_commodityname").InnerText = clsobj.tmp_Rec.Fields("GoodsName").ToUpper(); // To Place
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtQuantity").InnerText = clsobj.Retrieve_Id("Select Sum(Qty) from DcOutgoingSubInv Where DcId in (Select DcId from DcOutgoingInv Where InvNo = '" + clsobj.tmp_Rec.Fields("InvNo") + "')"); //UCase(clsobj.tmp_Rec.Fields("GoodsQty"))
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtValue").InnerText = clsobj.tmp_Rec.Fields("TotVal"); //Value
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtVehicleOwner").InnerText = clsobj.tmp_Rec.Fields("Transport").ToUpper(); //Trans. Name
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtVehicleNO").InnerText = clsobj.tmp_Rec.Fields("VehicleNo").ToUpper(); //Trans. Name
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtGCLRNO").InnerText = clsobj.tmp_Rec.Fields("Form39LRNo").ToUpper(); //GC/LR No
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtTIN").InnerText = clsobj.Retrieve_Name("Select VATRegNo from Customer Where CustId=" + clsobj.tmp_Rec.Fields("CustId")); //TIN No
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtNameAddrs").InnerText = Convert.ToString(clsobj.Retrieve_Name("Select CustName from Customer Where CustId=" + clsobj.tmp_Rec.Fields("CustId"))).ToUpper(); //Name & Address
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtInvoiceNO").InnerText = clsobj.tmp_Rec.Fields("InvNo").ToUpper(); //Doc No
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtInvoiceDate").InnerText = clsobj.tmp_Rec.Fields("InvDate").ToUpper(); //Doc Date
                    //clsobj.close_temp_rec;
                    break;
                case "DCSUBCONOUTGOING":
                    //clsobj.open_temp_rec("Select * from DcSubConOutgoing where DcId=" + Simulate.Val(frmDCSubConOut.txtDcID.Text));
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtFromAddrs").InnerText = clsobj.tmp_Rec.Fields("TransFrom").ToUpper(); //From Place
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtToAddrs").InnerText = clsobj.tmp_Rec.Fields("TransTo").ToUpper(); // To Place
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txt_commodityname").InnerText = clsobj.tmp_Rec.Fields("GoodsName").ToUpper(); // To Place
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtQuantity").InnerText = clsobj.tmp_Rec.Fields("GoodsQty").ToUpper(); //sng_totQty & " " & UCase(clsobj.Retrieve_Name("select Measureunit from Item where itemcode='" & Replace(frmDC.msflex.TextMatrix(1, 1), "'", "''") & "'")) 'Qty with Units
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtValue").InnerText = clsobj.tmp_Rec.Fields("GoodsVal"); //Value
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtVehicleOwner").InnerText = clsobj.tmp_Rec.Fields("Transport").ToUpper(); //Trans. Name
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtVehicleNO").InnerText = clsobj.tmp_Rec.Fields("VehicleNo").ToUpper(); //Trans. Name
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtGCLRNO").InnerText = clsobj.tmp_Rec.Fields("Form39LRNo").ToUpper(); //GC/LR No
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtTIN").InnerText = clsobj.Retrieve_Name("Select VATRegNo from Supplier Where SuppId=" + clsobj.tmp_Rec.Fields("SuppId")); //TIN No
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtNameAddrs").InnerText = Convert.ToString(clsobj.Retrieve_Name("Select SuppName from Supplier Where SuppId=" + clsobj.tmp_Rec.Fields("SuppId"))).ToUpper(); //Name & Address
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtInvoiceNO").InnerText = clsobj.tmp_Rec.Fields("DcNo").ToUpper(); //Doc No
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtInvoiceDate").InnerText = clsobj.tmp_Rec.Fields("DcDate").ToUpper(); //Doc Date
                    //clsobj.close_temp_rec;
                    break;
                case "PURCHASE":
                    //clsobj.open_temp_rec("Select * from Purchase where PurchId=" + Simulate.Val(frmPurchase.PurchId.Text));
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtQuantity").InnerText = clsobj.Retrieve_Id("Select Sum(Qty) from PurchaseSub Where PurchId=" + Simulate.Val(frmPurchase.PurchId.Text));
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtValue").InnerText = clsobj.tmp_Rec.Fields("TotVal"); //Value
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtVehicleOwner").InnerText = clsobj.tmp_Rec.Fields("Transport").ToUpper(); //Trans. Name
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtVehicleNO").InnerText = clsobj.tmp_Rec.Fields("VehicleNo").ToUpper(); //Trans. Name
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtTIN").InnerText = clsobj.Retrieve_Name("Select VATRegNo from Vendor Where VendorCode=" + clsobj.tmp_Rec.Fields("VendorCode")); //TIN No
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtNameAddrs").InnerText = Convert.ToString(clsobj.Retrieve_Name("Select VendorName from Vendor Where VendorCode=" + clsobj.tmp_Rec.Fields("VendorCode"))).ToUpper(); //Name & Address
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtInvoiceNO").InnerText = clsobj.tmp_Rec.Fields("InvNo").ToUpper(); //Doc No
                    //webBrowser1.Document.GetElementById("ctl00_MasterContent_txtInvoiceDate").InnerText = clsobj.tmp_Rec.Fields("InvDate").ToUpper(); //Doc Date
                    //clsobj.close_temp_rec;
                    break;
            }

        }

        







    }
}
