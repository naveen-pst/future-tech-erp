using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Net.Mail;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class FrmMailApproval : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;


        public FrmMailApproval()
        {
            InitializeComponent();
        }

        public bool PageValid()
        {
            if (txtSubject.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Subject should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtSubject.Focus();
                return false;
            }

            else if (lstNames.CheckedItems.Count==0)
            {
                MessageBox.Show(Form.ActiveForm, "Atleast one Recipient must be selected", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                lstNames.Focus();
                return false;
            }

            else
            {
                return true;
            }
        }

        private enum Enum_SetFormState
        {
            eReset = 0,
            eAdd = 1,
            eSave = 2,
            eEdit = 3,
            eUpdate = 4,
            eBrows = 5,
            eLoad = 6
        }

        public void SetFormState(int eFlag, int User_Value)
        {
            switch (eFlag)
            {
                case 0: //Clear  
                    if (User_Value != 4 && (User_Value != 1 || User_Value != 0))
                    {
                        btnAdd.Enabled = true;
                        btnAdd.Text = "&Add";
                    }

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    groupBox1.Enabled = false;

                    break;

                case 1: //Add
                    if (User_Value != 4 && (User_Value != 1 || User_Value != 0))
                    {
                        btnAdd.Enabled = true;
                        btnAdd.Text = "&Save";
                    }

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    //chIsActive.Checked = false;
                    groupBox1.Enabled = true;

                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    groupBox1.Enabled = false;

                    break;

                case 3: //Edit
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Update";
                    }

                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;

                    groupBox1.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    groupBox1.Enabled = false;

                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";

                    }

                    if (User_Value == 12 || User_Value == 4)
                    {
                        btnDelete.Enabled = true;
                    }
                    btnReset.Enabled = true;

                    groupBox1.Enabled = true;

                    break;

                case 6: //load
                    if (User_Value != 4)
                    {
                        if (User_Value == 1 || User_Value == 0)
                        {
                            btnAdd.Enabled = true;
                            btnAdd.Text = "&Add";
                        }
                        else
                        {
                            btnAdd.Enabled = true;
                            btnAdd.Text = "&Add";
                        }
                    }

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    groupBox1.Enabled = false;

                    break;
            }
        }

        public void ClearFields()
        {
            try
            {
                txtSubject.Text = "";
                txtBody.Text = "";
                txtApprovalCode.Text = "";
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {


                    //DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    //if (res == DialogResult.Yes)
                    //{

                        //if (objBank.SaveBankMaster(objVBank, btnAdd) == true)
                        //{
                            foreach (Object item in lstNames.CheckedItems)
                            {
                                string RandomCode = General.RandomCodeGeneration(6);
                                string tQuery = "insert into ApproveByMail(ApproverId,Subject,Body,ApprovalCode,ApprovedStatus,DocumentType,DocumentId)VALUES" +
                                "(" + ((DataRowView)item).Row["EmpId"].ToString() + ",'" + txtSubject.Text + "','" + txtBody.Text + "','" + RandomCode + "',"
                                + 0 + "," + Variabl.gDocumentTypeIdForApproval + "," + Variabl.gDocumentIdForApproval + ")";
                                General.Execute_Query(tQuery);
                            }

                            //MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            //SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                            //ClearFields();
                            //objBank.LoadBank(lstNames);
                        //}
                        //else
                        //{
                        //    MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        //}
                    //}
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void funAdd()
        {
            ClearFields();
            //LoadDefaults();
            txtID.Text = General.Get_New_Id("Banks", "BankId");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtSubject.Focus();
        }

        private void FrmMailApproval_Load(object sender, EventArgs e)
        {
            ClearFields();

            int IndentId = 0;
            int ProjectId = 0;
            if (Variabl.gDocumentTypeIdForApproval == 1)   //Reques for Approval of Purchase PO
            {
                IndentId = General.Retrieve_Id("Select IndentId from PurchPO Where POId=" + Variabl.gDocumentIdForApproval);
                ProjectId = General.Retrieve_Id("Select ProjectId from PurchaseIndent Where IndentId = " + IndentId);
                General.Load_List(lstNames, "Select S.EmpId,S.EmpName from Staff S,User U Where U.EmpId=S.EmpId and U.UserPermission=1 and " + 
                    " U.UserId Not In(Select ApproverId from ApproveByMail Where DocumentType=1 and DocumentId=" + Variabl.gDocumentIdForApproval + ") Order by S.EmpName");
                lblApprovalDocument.Text = "Request for Approval of Purchase PO";
                lblDocumentId.Text = Variabl.gDocumentIdForApproval.ToString();
                txtSubject.Text = "Request for approval of Purchase PO:" + General.Retrieve_Name("Select PONo from PurchPO Where POId=" + Variabl.gDocumentIdForApproval);
                txtBody.Text = "Dear Sir," + System.Environment.NewLine + System.Environment.NewLine +
                    "Please Approve PO No: " + General.Retrieve_Name("Select PONo from PurchPO Where POId=" + Variabl.gDocumentIdForApproval) + System.Environment.NewLine +
                    "for Project: " + General.Retrieve_Name("Select ProjectName from Projects Where Id=" + ProjectId) + System.Environment.NewLine +
                     System.Environment.NewLine + "Regards," + System.Environment.NewLine + Variabl.gUserName;
            }
            else if (Variabl.gDocumentTypeIdForApproval == 2)   //Reques for Approval of Service PO
            {
                //IndentId = General.Retrieve_Id("Select IndentId from PurchPO Where POId=" + Variabl.gDocumentIdForApproval);
                //ProjectId = General.Retrieve_Id("Select ProjectId from PurchaseIndent Where IndentId = " + IndentId);
                General.Load_List(lstNames, "Select S.EmpId,S.EmpName from Staff S,User U Where U.EmpId=S.EmpId and U.UserPermission=1 and " +
                    " U.UserId Not In(Select ApproverId from ApproveByMail Where DocumentType=2 and DocumentId=" + Variabl.gDocumentIdForApproval + ") Order by S.EmpName");
                lblApprovalDocument.Text = "Request for Approval of Service PO";
                lblDocumentId.Text = Variabl.gDocumentIdForApproval.ToString();
                txtSubject.Text = "Request for approval of Service PO:" + General.Retrieve_Name("Select PONo from ServicePO Where POId=" + Variabl.gDocumentIdForApproval);
                txtBody.Text = "Dear Sir," + System.Environment.NewLine + System.Environment.NewLine +
                    "Please Approve PO No: " + General.Retrieve_Name("Select PONo from ServicePO Where POId=" + Variabl.gDocumentIdForApproval) + System.Environment.NewLine +
                     System.Environment.NewLine + "Regards," + System.Environment.NewLine + Variabl.gUserName;
            }
            else if (Variabl.gDocumentTypeIdForApproval == 3)   //Reques for Approval of Outsourcing PO
            {
                //IndentId = General.Retrieve_Id("Select IndentId from PurchPO Where POId=" + Variabl.gDocumentIdForApproval);
                //ProjectId = General.Retrieve_Id("Select ProjectId from PurchaseIndent Where IndentId = " + IndentId);
                General.Load_List(lstNames, "Select S.EmpId,S.EmpName from Staff S,User U Where U.EmpId=S.EmpId and U.UserPermission=1 and " +
                    " U.UserId Not In(Select ApproverId from ApproveByMail Where DocumentType=3 and DocumentId=" + Variabl.gDocumentIdForApproval + ") Order by S.EmpName");
                lblApprovalDocument.Text = "Request for Approval of Outsourcing PO";
                lblDocumentId.Text = Variabl.gDocumentIdForApproval.ToString();
                txtSubject.Text = "Request for approval of Outsourcing PO:" + General.Retrieve_Name("Select PONo from subconpo Where POId=" + Variabl.gDocumentIdForApproval);
                txtBody.Text = "Dear Sir," + System.Environment.NewLine + System.Environment.NewLine +
                    "Please Approve PO No: " + General.Retrieve_Name("Select PONo from subconpo Where POId=" + Variabl.gDocumentIdForApproval) + System.Environment.NewLine +
                     System.Environment.NewLine + "Regards," + System.Environment.NewLine + Variabl.gUserName;
            }
            else if (Variabl.gDocumentTypeIdForApproval == 4)   //Reques for Approval of Indent 
            {
                IndentId = General.Retrieve_Id("Select IndentId from purchaseindent Where IndentId=" + Variabl.gDocumentIdForApproval);
                ProjectId = General.Retrieve_Id("Select ProjectId from PurchaseIndent Where IndentId = " + IndentId);
                General.Load_List(lstNames, "Select S.EmpId,S.EmpName from Staff S,User U Where U.EmpId=S.EmpId and U.IndentPermission=1 and " +
                    " U.UserId Not In(Select ApproverId from ApproveByMail Where DocumentType=4 and DocumentId=" + Variabl.gDocumentIdForApproval + ") Order by S.EmpName");
                lblApprovalDocument.Text = "Request for Approval of Purchase Indent";
                lblDocumentId.Text = Variabl.gDocumentIdForApproval.ToString();
                txtSubject.Text = "Request for approval of Purchase Indent:" + General.Retrieve_Name("Select IndentNo from purchaseindent Where IndentId=" + Variabl.gDocumentIdForApproval);
                txtBody.Text = "Dear Sir," + System.Environment.NewLine + System.Environment.NewLine +
                    "Please Approve Indent No: " + General.Retrieve_Name("Select IndentNo from purchaseindent Where IndentId=" + Variabl.gDocumentIdForApproval) + System.Environment.NewLine +
                    "for Project: " + General.Retrieve_Name("Select ProjectName from Projects Where Id=" + ProjectId) + System.Environment.NewLine +
                     System.Environment.NewLine + "Regards," + System.Environment.NewLine + Variabl.gUserName;
            }
            else if (Variabl.gDocumentTypeIdForApproval == 5)   //Request for Approval of Deviation in Inward Inspection Report RM 
            {
                //IndentId = General.Retrieve_Id("Select IndentId from purchaseindent Where IndentId=" + Variabl.gDocumentIdForApproval);
                //ProjectId = General.Retrieve_Id("Select ProjectId from PurchaseIndent Where IndentId = " + IndentId);
                string PartCode = General.Retrieve_Name("Select CompRefNo from Item Where ItemId = (Select ItemId from InwardInspection Where Id=" + Variabl.gDocumentTypeIdForApproval + ")");
                string BatchNO = General.Retrieve_Name("Select BatchNo from InwardInspection Where Id=" + Variabl.gDocumentTypeIdForApproval);
                int DepartmentId = General.Retrieve_Id("Select Id from Department Where DeptName like '%ENGINEERING%'");
                General.Load_List(lstNames, "Select S.EmpId,S.EmpName from Staff S,User U Where U.EmpId=S.EmpId and (U.DeviationReqInInspectionPermisssion=1 or S.Dept=" + DepartmentId + ") and " +
                    " U.UserId Not In(Select ApproverId from ApproveByMail Where DocumentType=5 and DocumentId=" + Variabl.gDocumentIdForApproval + ") Order by S.EmpName");
                lstNames.SetItemCheckState(0, CheckState.Indeterminate);
                lstNames.SetItemCheckState(1, CheckState.Indeterminate);
                lblApprovalDocument.Text = "Request for Approval of Deviation" ;
                lblDocumentId.Text = Variabl.gDocumentIdForApproval.ToString();
                txtSubject.Text = "Request for Approval of Deviation in Part Code: " + PartCode + " Batch No: " + BatchNO;
                txtBody.Text = "Dear Sir/Madam," + System.Environment.NewLine + System.Environment.NewLine +
                    "Please Approve Deviation in : " + General.Retrieve_Name("Select InsNo from InwardInspection Where Id=" + Variabl.gDocumentIdForApproval) + System.Environment.NewLine +
                    //"for Project: " + General.Retrieve_Name("Select ProjectName from Projects Where Id=" + ProjectId) + System.Environment.NewLine +
                     System.Environment.NewLine + "Regards," + System.Environment.NewLine + Variabl.gUserName;
            }

            if (Variabl.gDocumentTypeIdForApprovalAlert == 1)   //  Purchase PO Approval Alert 
            {
                General.Load_List(lstNames, "Select S.EmpId,S.EmpName from Staff S,User U Where S.EmpId=U.EmpId and U.UserPermission=0 and S.Email is Not Null and S.Email<>'' Order by S.EmpName");
                lblApprovalDocument.Text = "Purchase PO Approval Alert";
                lblDocumentId.Text = Variabl.gDocumentIdForApproval.ToString();
                txtSubject.Text = "Approval Alert for Purchase PO:" + General.Retrieve_Name("Select PONo from PurchPO Where POId=" + Variabl.gDocumentIdForApproval);
                txtBody.Text = "Dear All," + System.Environment.NewLine + System.Environment.NewLine +
                    "PO No: " + General.Retrieve_Name("Select PONo from PurchPO Where POId=" + Variabl.gDocumentIdForApproval) + " is approved by " +
                    General.Retrieve_Name("Select S.EmpName from Staff S,User U Where S.EmpId=U.EmpId and U.UserId=" + Variabl.gApproverId) + System.Environment.NewLine +
                    System.Environment.NewLine + "This is for your Information" + System.Environment.NewLine + System.Environment.NewLine +
                    "Regards," + System.Environment.NewLine + Variabl.gUserName;
            }
            else if (Variabl.gDocumentTypeIdForApprovalAlert == 2)   //  Service PO Approval Alert 
            {
                General.Load_List(lstNames, "Select S.EmpId,S.EmpName from Staff S,User U Where S.EmpId=U.EmpId and U.UserPermission=0 and S.Email is Not Null and S.Email<>'' Order by S.EmpName");
                lblApprovalDocument.Text = "Service PO Approval Alert";
                lblDocumentId.Text = Variabl.gDocumentIdForApproval.ToString();
                txtSubject.Text = "Approval Alert for Service PO:" + General.Retrieve_Name("Select PONo from ServicePO Where POId=" + Variabl.gDocumentIdForApproval);
                txtBody.Text = "Dear All," + System.Environment.NewLine + System.Environment.NewLine +
                    "PO No: " + General.Retrieve_Name("Select PONo from ServicePO Where POId=" + Variabl.gDocumentIdForApproval) + " is approved by " +
                    General.Retrieve_Name("Select S.EmpName from Staff S,User U Where S.EmpId=U.EmpId and U.UserId=" + Variabl.gApproverId) + System.Environment.NewLine +
                    System.Environment.NewLine + "This is for your Information" + System.Environment.NewLine + System.Environment.NewLine +
                    "Regards," + System.Environment.NewLine + Variabl.gUserName;
            }
            else if (Variabl.gDocumentTypeIdForApprovalAlert == 3)   //  Outsourcing PO Approval Alert 
            {
                General.Load_List(lstNames, "Select S.EmpId,S.EmpName from Staff S,User U Where S.EmpId=U.EmpId and U.UserPermission=0 and S.Email is Not Null and S.Email<>'' Order by S.EmpName");
                lblApprovalDocument.Text = "Outsourcing PO Approval Alert";
                lblDocumentId.Text = Variabl.gDocumentIdForApproval.ToString();
                txtSubject.Text = "Approval Alert for Outsourcing PO:" + General.Retrieve_Name("Select PONo from subconpo Where POId=" + Variabl.gDocumentIdForApproval);
                txtBody.Text = "Dear All," + System.Environment.NewLine + System.Environment.NewLine +
                    "PO No: " + General.Retrieve_Name("Select PONo from subconpo Where POId=" + Variabl.gDocumentIdForApproval) + " is approved by " +
                    General.Retrieve_Name("Select S.EmpName from Staff S,User U Where S.EmpId=U.EmpId and U.UserId=" + Variabl.gApproverId) + System.Environment.NewLine +
                    System.Environment.NewLine + "This is for your Information" + System.Environment.NewLine + System.Environment.NewLine +
                    "Regards," + System.Environment.NewLine + Variabl.gUserName;
            }
            else if (Variabl.gDocumentTypeIdForApprovalAlert == 4)   //  Purchase Indent Approval Alert 
            {
                General.Load_List(lstNames, "Select S.EmpId,S.EmpName from Staff S,User U Where S.EmpId=U.EmpId and U.UserPermission=0 and S.Email is Not Null and S.Email<>'' Order by S.EmpName");
                lblApprovalDocument.Text = "Purchase Indent Approval Alert";
                lblDocumentId.Text = Variabl.gDocumentIdForApproval.ToString();
                txtSubject.Text = "Approval Alert for Purchase Indent:" + General.Retrieve_Name("Select IndentNo from purchaseindent Where IndentId=" + Variabl.gDocumentIdForApproval);
                txtBody.Text = "Dear All," + System.Environment.NewLine + System.Environment.NewLine +
                    "Purchase Indent No: " + General.Retrieve_Name("Select IndentNo from purchaseindent Where IndentId=" + Variabl.gDocumentIdForApproval) + " is approved by " +
                    General.Retrieve_Name("Select S.EmpName from Staff S,User U Where S.EmpId=U.EmpId and U.UserId=" + Variabl.gApproverId) + System.Environment.NewLine +
                    System.Environment.NewLine + "This is for your Information" + System.Environment.NewLine + System.Environment.NewLine +
                    "Regards," + System.Environment.NewLine + Variabl.gUserName;
            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Add")
            {
                funAdd();
            }
            else
            {
                funSave();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            funClear();
        }

        private void funClear()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));
            ClearFields();
        }

        private void lstNames_Click(object sender, EventArgs e)
        {
            if (lstNames.SelectedValue != null)
            {
                try
                {
                    clsBank objBank = new clsBank();
                    DataTable table = new DataTable();
                    table = objBank.GetStaffDetails(lstNames.SelectedValue.ToString());

                    txtID.Text = table.Rows[0]["BankId"].ToString();
                    txtSubject.Text = table.Rows[0]["BankName"].ToString();
                    txtApprovalCode.Text = table.Rows[0]["CreditLimit"].ToString();
                    txtBody.Text = table.Rows[0]["BankOPBal"].ToString();


                    //groupBox1.Enabled = false;
                    SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    groupBox1.Enabled = false;
                    btnDelete.Enabled = true;

                }
                catch (Exception ee)
                {
                    MessageBox.Show(ee.Message);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (btnEdit.Text == "&Edit")
            {
                funEdit();
            }
            else
            {
                funSave();
            }
        }

        private void funEdit()
        {
            groupBox1.Enabled = true;
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
       
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (General.Chk_Rec_Exist("Select count(*) from FundTrans where BankId=" + Convert.ToInt32(txtID.Text)) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Since, Some Transaction has been made in this Bank", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }

                else if (General.Chk_Rec_Exist("Select count(*) from BankTrans where BankId=" + Convert.ToInt32(txtID.Text)) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Since, Some Transaction has been made in this Bank", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }

                DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You Sure To Delete?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (res == DialogResult.Yes)
                {
                    string tQuery = "";
                    tQuery = ("Delete from Banks where BankId=" + Convert.ToInt32(txtID.Text));
                    General.Execute_Query(tQuery);
                    MessageBox.Show(Form.ActiveForm, "Information deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    ClearFields();
                    General.Load_List(lstNames, "Select BankId,BankName from Banks Order by BankName");
                }
            }

            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void lstNames_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnMail_Click(object sender, EventArgs e)
        {
            string filename2;
            if (Variabl.gDocumentTypeIdForApproval == 1) //Reques for approval of Purchase PO
            {
                funSave();
                //Send Mail to customer's email id using pdf file as an attachment
                string filename ;
                
                filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\PurchasePO\\"  +
                    General.Retrieve_Name("Select PONo from PurchPO Where POId=" + Variabl.gDocumentIdForApproval) + "_" + General.Retrieve_Name("Select POPrefix from PurchPO Where POId=" + Variabl.gDocumentIdForApproval).ToString().Replace('/', '_') + "_" + "Dt_"+
                    Convert.ToDateTime(General.Retrieve_Name("Select PODate from PurchPO Where POId=" + Variabl.gDocumentIdForApproval)).ToString("dd-MMM-yyyy") + "-"+
                    General.Retrieve_Name("Select VendName from Vendor V,PurchPO P Where P.POId=" + Variabl.gDocumentIdForApproval + " and P.VendId=V.VendId").ToString().Replace(' ','_').Replace('.', '_') + ".pdf";

                filename2 = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\PurchasePO\\Annexure_for" + "_"  +
                    General.Retrieve_Name("Select PONo from PurchPO Where POId=" + Variabl.gDocumentIdForApproval) + "_" + General.Retrieve_Name("Select POPrefix from PurchPO Where POId=" + Variabl.gDocumentIdForApproval).ToString().Replace('/', '_') + "_" + "Dt_" +
                    Convert.ToDateTime(General.Retrieve_Name("Select PODate from PurchPO Where POId=" + Variabl.gDocumentIdForApproval)).ToString("dd-MMM-yyyy") + "-" +
                    General.Retrieve_Name("Select VendName from Vendor V,PurchPO P Where P.POId=" + Variabl.gDocumentIdForApproval + " and P.VendId=V.VendId").ToString().Replace(' ','_').Replace('.', '_') + ".pdf";



                foreach (object itemChecked in lstNames.CheckedItems)
                {
                    MailMessage mail = new MailMessage();
                    SmtpClient SmtpClient = new SmtpClient(General.Retrieve_Name("Select EmailSMTP from MiscMore"));

                    mail.From = new MailAddress(General.Retrieve_Name("Select EmailFrom from MiscMore"));
                    //mail.To.Add (General.Retrieve_Name("Select Email from Customer Where CustName = '" + cmbCust.Text + "'"));
                    mail.Subject = txtSubject.Text;

                    //Attachment attachment = new Attachment(filename);
                    //mail.Attachments.Add(attachment);
                    mail.Attachments.Add(new Attachment(filename));
                    mail.Attachments.Add(new Attachment(filename2));

                    SmtpClient.Port = General.Retrieve_Id("Select EmailSMTPPort from MiscMore");
                    SmtpClient.Credentials = new System.Net.NetworkCredential(General.Retrieve_Name("Select EmailUN from MiscMore"), General.Retrieve_Name("Select EmailPWD from MiscMore"));
                    SmtpClient.EnableSsl = true;
                    
                    DataRowView castedItem = itemChecked as DataRowView;
                    mail.To.Add(General.Retrieve_Name("Select Email from Staff Where EmpId=" + castedItem["EmpId"].ToString()));
                    mail.ReplyTo = new MailAddress(General.Retrieve_Name("Select Email from Staff S,User U Where S.EmpId=U.EmpId and U.UserId=" + Variabl.gUserId));
                    mail.Body = txtBody.Text + Environment.NewLine + Environment.NewLine + "Approval Code:" + Environment.NewLine +
                        General.Retrieve_Name("Select ApprovalCode from ApproveByMail Where ApproverId =" + castedItem["EmpId"].ToString() + " and DocumentType=" +
                        Variabl.gDocumentTypeIdForApproval + " and DocumentId=" + Variabl.gDocumentIdForApproval);
                    SmtpClient.Send(mail);
                }
                MessageBox.Show(Form.ActiveForm, "e-Mail sent successfully!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //End of Send Mail to customer's email id using pdf file as an attachment
            }
            else if (Variabl.gDocumentTypeIdForApproval == 2) //Request for approval of Service PO
            {
                funSave();
                //Send Mail to customer's email id using pdf file as an attachment
                string filename;

                filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\" +
                    General.Retrieve_Name("Select PONo from ServicePO Where POId=" + Variabl.gDocumentIdForApproval) + "_"  + General.Retrieve_Name("Select POPrefix from ServicePO Where POId=" + Variabl.gDocumentIdForApproval).ToString().Replace('/', '_') + "_" + "Dt_" +
                    Convert.ToDateTime(General.Retrieve_Name("Select PODate from ServicePO Where POId=" + Variabl.gDocumentIdForApproval)).ToString("dd/MMM/yyyy") + "-" +
                    General.Retrieve_Name("Select VendName from Vendor V,ServicePO P Where P.POId=" + Variabl.gDocumentIdForApproval + " and P.VendId=V.VendId").ToString().Replace(' ','_') + ".pdf";

                filename2 = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\Annexure_for" + "_" +
                    General.Retrieve_Name("Select PONo from ServicePO Where POId=" + Variabl.gDocumentIdForApproval) + "_" + General.Retrieve_Name("Select POPrefix from ServicePO Where POId=" + Variabl.gDocumentIdForApproval).ToString().Replace('/', '_') + "_" + "Dt_" +
                    Convert.ToDateTime(General.Retrieve_Name("Select PODate from ServicePO Where POId=" + Variabl.gDocumentIdForApproval)).ToString("dd/MMM/yyyy") + "-" +
                    General.Retrieve_Name("Select VendName from Vendor V,ServicePO P Where P.POId=" + Variabl.gDocumentIdForApproval + " and P.VendId=V.VendId").ToString().Replace(' ','_') + ".pdf";


                foreach (object itemChecked in lstNames.CheckedItems)
                {
                    MailMessage mail = new MailMessage();
                    SmtpClient SmtpServer = new SmtpClient(General.Retrieve_Name("Select EmailSMTP from MiscMore"));

                    mail.From = new MailAddress(General.Retrieve_Name("Select EmailFrom from MiscMore"));
                    //mail.To.Add (General.Retrieve_Name("Select Email from Customer Where CustName = '" + cmbCust.Text + "'"));
                    mail.Subject = txtSubject.Text;

                    //Attachment attachment = new Attachment(filename);
                    //mail.Attachments.Add(attachment);

                    mail.Attachments.Add(new Attachment(filename));
                    mail.Attachments.Add(new Attachment(filename2));
                    SmtpServer.Port = General.Retrieve_Id("Select EmailSMTPPort from MiscMore");
                    SmtpServer.Credentials = new System.Net.NetworkCredential(General.Retrieve_Name("Select EmailUN from MiscMore"), General.Retrieve_Name("Select EmailPWD from MiscMore"));
                    SmtpServer.EnableSsl = false;
                    DataRowView castedItem = itemChecked as DataRowView;
                    mail.To.Add(General.Retrieve_Name("Select Email from Staff Where EmpId=" + castedItem["EmpId"].ToString()));
                    mail.ReplyTo = new MailAddress(General.Retrieve_Name("Select Email from Staff S,User U Where S.EmpId=U.EmpId and U.UserId=" + Variabl.gUserId));
                    mail.Body = txtBody.Text + Environment.NewLine + Environment.NewLine + "Approval Code:" + Environment.NewLine +
                        General.Retrieve_Name("Select ApprovalCode from ApproveByMail Where ApproverId =" + castedItem["EmpId"].ToString() + " and DocumentType=" +
                        Variabl.gDocumentTypeIdForApproval + " and DocumentId=" + Variabl.gDocumentIdForApproval);
                    SmtpServer.Send(mail);
                }
                MessageBox.Show(Form.ActiveForm, "e-Mail sent successfully!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //End of Send Mail to customer's email id using pdf file as an attachment
            }
            else if(Variabl.gDocumentTypeIdForApproval == 3)   //Request for approval of outsourcing PO
            {
                funSave();
                //Send Mail to customer's email id using pdf file as an attachment
                string filename;

                filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\OutPO\\" +
                    General.Retrieve_Name("Select PONo from subconpo Where POId=" + Variabl.gDocumentIdForApproval) + "-" +
                    General.Retrieve_Name("Select VendName from Vendor V,subconpo P Where P.POId=" + Variabl.gDocumentIdForApproval + " and P.VendId=V.VendId").Replace(" ","_") + ".pdf";

                filename2 = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\OutPO\\Annexure_for" +
                    General.Retrieve_Name("Select PONo from subconpo Where POId=" + Variabl.gDocumentIdForApproval) + "-" +
                    General.Retrieve_Name("Select VendName from Vendor V,subconpo P Where P.POId=" + Variabl.gDocumentIdForApproval + " and P.VendId=V.VendId").Replace(" ", "_") + ".pdf";


                foreach (object itemChecked in lstNames.CheckedItems)
                {
                    MailMessage mail = new MailMessage();
                    SmtpClient SmtpServer = new SmtpClient(General.Retrieve_Name("Select EmailSMTP from MiscMore"));

                    mail.From = new MailAddress(General.Retrieve_Name("Select EmailFrom from MiscMore"));
                    //mail.To.Add (General.Retrieve_Name("Select Email from Customer Where CustName = '" + cmbCust.Text + "'"));
                    mail.Subject = txtSubject.Text;

                    //Attachment attachment = new Attachment(filename);
                    //mail.Attachments.Add(attachment);
                    mail.Attachments.Add(new Attachment(filename));
                    mail.Attachments.Add(new Attachment(filename2));

                    SmtpServer.Port = General.Retrieve_Id("Select EmailSMTPPort from MiscMore");
                    SmtpServer.Credentials = new System.Net.NetworkCredential(General.Retrieve_Name("Select EmailUN from MiscMore"), General.Retrieve_Name("Select EmailPWD from MiscMore"));
                    SmtpServer.EnableSsl = false;
                    DataRowView castedItem = itemChecked as DataRowView;
                    mail.To.Add(General.Retrieve_Name("Select Email from Staff Where EmpId=" + castedItem["EmpId"].ToString()));
                    mail.ReplyTo = new MailAddress(General.Retrieve_Name("Select Email from Staff S,User U Where S.EmpId=U.EmpId and U.UserId=" + Variabl.gUserId));
                    mail.Body = txtBody.Text + Environment.NewLine + Environment.NewLine + "Approval Code:" + Environment.NewLine +
                        General.Retrieve_Name("Select ApprovalCode from ApproveByMail Where ApproverId =" + castedItem["EmpId"].ToString() + " and DocumentType=" +
                        Variabl.gDocumentTypeIdForApproval + " and DocumentId=" + Variabl.gDocumentIdForApproval);
                    SmtpServer.Send(mail);
                }
                MessageBox.Show(Form.ActiveForm, "e-Mail sent successfully!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //End of Send Mail to customer's email id using pdf file as an attachment
            }

            //done by sunil on 16-06-2022
            else if (Variabl.gDocumentTypeIdForApproval == 4) //Reques for approval of Purchase  Indent 
            {
                funSave();
                //Send Mail to customer's email id using pdf file as an attachment
                string filename;

                //filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\PurchasePO\\" +
                //    General.Retrieve_Name("Select IndentNo from purchaseindent Where IndentId=" + Variabl.gDocumentIdForApproval) + "-" +
                //    General.Retrieve_Name("Select VendName from Vendor V,PurchPO P Where P.POId=" + Variabl.gDocumentIdForApproval + " and P.VendId=V.VendId") + ".pdf";

                foreach (object itemChecked in lstNames.CheckedItems)
                {
                    MailMessage mail = new MailMessage();
                    SmtpClient SmtpServer = new SmtpClient(General.Retrieve_Name("Select EmailSMTP from MiscMore"));

                    mail.From = new MailAddress(General.Retrieve_Name("Select EmailFrom from MiscMore"));
                    //mail.To.Add (General.Retrieve_Name("Select Email from Customer Where CustName = '" + cmbCust.Text + "'"));
                    mail.Subject = txtSubject.Text;

                    //Attachment attachment = new Attachment(filename);
                    //mail.Attachments.Add(attachment);
                    SmtpServer.Port = General.Retrieve_Id("Select EmailSMTPPort from MiscMore");
                    SmtpServer.Credentials = new System.Net.NetworkCredential(General.Retrieve_Name("Select EmailUN from MiscMore"), General.Retrieve_Name("Select EmailPWD from MiscMore"));
                    SmtpServer.EnableSsl = false;
                    DataRowView castedItem = itemChecked as DataRowView;
                    mail.To.Add(General.Retrieve_Name("Select Email from Staff Where EmpId=" + castedItem["EmpId"].ToString()));
                    mail.ReplyTo = new MailAddress(General.Retrieve_Name("Select Email from Staff S,User U Where S.EmpId=U.EmpId and U.UserId=" + Variabl.gUserId));
                    mail.Body = txtBody.Text + Environment.NewLine + Environment.NewLine + "Approval Code:" + Environment.NewLine +
                        General.Retrieve_Name("Select ApprovalCode from ApproveByMail Where ApproverId =" + castedItem["EmpId"].ToString() + " and DocumentType=" +
                        Variabl.gDocumentTypeIdForApproval + " and DocumentId=" + Variabl.gDocumentIdForApproval);
                    SmtpServer.Send(mail);
                }
                MessageBox.Show(Form.ActiveForm, "e-Mail sent successfully!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //End of Send Mail to customer's email id using pdf file as an attachment
            }
            else if (Variabl.gDocumentTypeIdForApproval == 5) //Reques for approval of Deviation in Inward Inspection 
            {
                funSave();
                //Send Mail to customer's email id using pdf file as an attachment
                //string filename;

                //filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\PurchasePO\\" +
                //    General.Retrieve_Name("Select IndentNo from purchaseindent Where IndentId=" + Variabl.gDocumentIdForApproval) + "-" +
                //    General.Retrieve_Name("Select VendName from Vendor V,PurchPO P Where P.POId=" + Variabl.gDocumentIdForApproval + " and P.VendId=V.VendId") + ".pdf";
                SmtpClient SmtpServer = new SmtpClient(General.Retrieve_Name("Select EmailSMTP from MiscMore"));
                MailMessage mail = new MailMessage();
                foreach (object itemChecked in lstNames.CheckedItems)
                {
                    mail.From = new MailAddress(General.Retrieve_Name("Select EmailFrom from MiscMore"));
                    //mail.To.Add (General.Retrieve_Name("Select Email from Customer Where CustName = '" + cmbCust.Text + "'"));
                    mail.Subject = txtSubject.Text;

                    //Attachment attachment = new Attachment(filename);
                    //mail.Attachments.Add(attachment);
                    SmtpServer.Port = General.Retrieve_Id("Select EmailSMTPPort from MiscMore");
                    SmtpServer.Credentials = new System.Net.NetworkCredential(General.Retrieve_Name("Select EmailUN from MiscMore"), General.Retrieve_Name("Select EmailPWD from MiscMore"));
                    SmtpServer.EnableSsl = false;
                    DataRowView castedItem = itemChecked as DataRowView;
                    mail.To.Add(General.Retrieve_Name("Select Email from Staff Where EmpId=" + castedItem["EmpId"].ToString()));
                    mail.ReplyTo = new MailAddress(General.Retrieve_Name("Select Email from Staff S,User U Where S.EmpId=U.EmpId and U.UserId=" + Variabl.gUserId));
                    mail.Body = txtBody.Text + Environment.NewLine + Environment.NewLine + "Approval Code:" + Environment.NewLine +
                        General.Retrieve_Name("Select ApprovalCode from ApproveByMail Where ApproverId =" + castedItem["EmpId"].ToString() + " and DocumentType=" +
                        Variabl.gDocumentTypeIdForApproval + " and DocumentId=" + Variabl.gDocumentIdForApproval);
                }
                SmtpServer.Send(mail);
                MessageBox.Show(Form.ActiveForm, "e-Mail sent successfully!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //End of Send Mail to customer's email id using pdf file as an attachment
            }



            if (Variabl.gDocumentTypeIdForApprovalAlert == 1) //Purchase PO Approval Alert
            {
                MailMessage mail = new MailMessage();
                SmtpClient SmtpServer = new SmtpClient(General.Retrieve_Name("Select EmailSMTP from MiscMore"));
                string filename;
                filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\PurchasePO\\" +
                    General.Retrieve_Name("Select PONo from PurchPO Where POId=" + Variabl.gDocumentIdForApproval) + "-" +
                    General.Retrieve_Name("Select VendName from Vendor V,PurchPO P Where P.POId=" + Variabl.gDocumentIdForApproval + " and P.VendId=V.VendId") + ".pdf";

                filename2 = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\PurchasePO\\Annexure_for" +
                    General.Retrieve_Name("Select PONo from PurchPO Where POId=" + Variabl.gDocumentIdForApproval) + "-" +
                    General.Retrieve_Name("Select VendName from Vendor V,PurchPO P Where P.POId=" + Variabl.gDocumentIdForApproval + " and P.VendId=V.VendId") + ".pdf";



                mail.From = new MailAddress(General.Retrieve_Name("Select EmailFrom from MiscMore"));
                //mail.To.Add (General.Retrieve_Name("Select Email from Customer Where CustName = '" + cmbCust.Text + "'"));
                mail.Subject = txtSubject.Text;

                //Attachment attachment = new Attachment(filename);
                //mail.Attachments.Add(attachment);

                mail.Attachments.Add(new Attachment(filename));
                mail.Attachments.Add(new Attachment(filename2));

                SmtpServer.Port = General.Retrieve_Id("Select EmailSMTPPort from MiscMore");
                SmtpServer.Credentials = new System.Net.NetworkCredential(General.Retrieve_Name("Select EmailUN from MiscMore"), General.Retrieve_Name("Select EmailPWD from MiscMore"));
                SmtpServer.EnableSsl = false;
                DataTable dt = General.Get_DBRec_Details("Select S.Email As Email from Staff S,User U Where U.EmpId=S.EmpId and U.UserPermission=1 Order by S.EmpName");
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        mail.To.Add(dt.Rows[i]["Email"].ToString());
                    }
                }

                foreach (object itemChecked in lstNames.CheckedItems)
                {
                    DataRowView castedItem = itemChecked as DataRowView;
                    mail.CC.Add(General.Retrieve_Name("Select Email from Staff Where EmpId=" + castedItem["EmpId"].ToString()));
                }
                mail.Body = txtBody.Text;
                SmtpServer.Send(mail);
                MessageBox.Show(Form.ActiveForm, "e-Mail sent successfully!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            else if (Variabl.gDocumentTypeIdForApprovalAlert == 2) //Service PO Approval Alert
            {
                MailMessage mail = new MailMessage();
                SmtpClient SmtpServer = new SmtpClient(General.Retrieve_Name("Select EmailSMTP from MiscMore"));
                string filename;
                filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\" +
                    General.Retrieve_Name("Select PONo from ServicePO Where POId=" + Variabl.gDocumentIdForApproval) + "-" +
                    General.Retrieve_Name("Select VendName from Vendor V,ServicePO P Where P.POId=" + Variabl.gDocumentIdForApproval + " and P.VendId=V.VendId") + ".pdf";

                filename2 = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\Annexure_for" +
                    General.Retrieve_Name("Select PONo from ServicePO Where POId=" + Variabl.gDocumentIdForApproval) + "-" +
                    General.Retrieve_Name("Select VendName from Vendor V,ServicePO P Where P.POId=" + Variabl.gDocumentIdForApproval + " and P.VendId=V.VendId") + ".pdf";



                mail.From = new MailAddress(General.Retrieve_Name("Select EmailFrom from MiscMore"));
                //mail.To.Add (General.Retrieve_Name("Select Email from Customer Where CustName = '" + cmbCust.Text + "'"));
                mail.Subject = txtSubject.Text;

                //Attachment attachment = new Attachment(filename);
                //mail.Attachments.Add(attachment);

                mail.Attachments.Add(new Attachment(filename));
                mail.Attachments.Add(new Attachment(filename2));

                SmtpServer.Port = General.Retrieve_Id("Select EmailSMTPPort from MiscMore");
                SmtpServer.Credentials = new System.Net.NetworkCredential(General.Retrieve_Name("Select EmailUN from MiscMore"), General.Retrieve_Name("Select EmailPWD from MiscMore"));
                SmtpServer.EnableSsl = false;
                DataTable dt = General.Get_DBRec_Details("Select S.Email As Email from Staff S,User U Where U.EmpId=S.EmpId and U.UserPermission=1 Order by S.EmpName");
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        mail.To.Add(dt.Rows[i]["Email"].ToString());
                    }
                }

                foreach (object itemChecked in lstNames.CheckedItems)
                {
                    DataRowView castedItem = itemChecked as DataRowView;
                    mail.CC.Add(General.Retrieve_Name("Select Email from Staff Where EmpId=" + castedItem["EmpId"].ToString()));
                }
                mail.Body = txtBody.Text;
                SmtpServer.Send(mail);
                MessageBox.Show(Form.ActiveForm, "e-Mail sent successfully!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            else if (Variabl.gDocumentTypeIdForApprovalAlert == 3) //Outsourcing PO Approval Alert
            {
                MailMessage mail = new MailMessage();
                SmtpClient SmtpServer = new SmtpClient(General.Retrieve_Name("Select EmailSMTP from MiscMore"));
                string filename;
                filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\" +
                    General.Retrieve_Name("Select PONo from subconpo Where POId=" + Variabl.gDocumentIdForApproval) + "-" +
                    General.Retrieve_Name("Select VendName from Vendor V,subconpo P Where P.POId=" + Variabl.gDocumentIdForApproval + " and P.VendId=V.VendId") + ".pdf";

                filename2 = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\Annexure_for" +
                   General.Retrieve_Name("Select PONo from subconpo Where POId=" + Variabl.gDocumentIdForApproval) + "-" +
                   General.Retrieve_Name("Select VendName from Vendor V,subconpo P Where P.POId=" + Variabl.gDocumentIdForApproval + " and P.VendId=V.VendId") + ".pdf";


                mail.From = new MailAddress(General.Retrieve_Name("Select EmailFrom from MiscMore"));
                //mail.To.Add (General.Retrieve_Name("Select Email from Customer Where CustName = '" + cmbCust.Text + "'"));
                mail.Subject = txtSubject.Text;

                //Attachment attachment = new Attachment(filename);
                //mail.Attachments.Add(attachment);

                mail.Attachments.Add(new Attachment(filename));
                mail.Attachments.Add(new Attachment(filename2));

                SmtpServer.Port = General.Retrieve_Id("Select EmailSMTPPort from MiscMore");
                SmtpServer.Credentials = new System.Net.NetworkCredential(General.Retrieve_Name("Select EmailUN from MiscMore"), General.Retrieve_Name("Select EmailPWD from MiscMore"));
                SmtpServer.EnableSsl = false;
                DataTable dt = General.Get_DBRec_Details("Select S.Email As Email from Staff S,User U Where U.EmpId=S.EmpId and U.UserPermission=1 Order by S.EmpName");
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        mail.To.Add(dt.Rows[i]["Email"].ToString());
                    }
                }

                foreach (object itemChecked in lstNames.CheckedItems)
                {
                    DataRowView castedItem = itemChecked as DataRowView;
                    mail.CC.Add(General.Retrieve_Name("Select Email from Staff Where EmpId=" + castedItem["EmpId"].ToString()));
                }
                mail.Body = txtBody.Text;
                SmtpServer.Send(mail);
                MessageBox.Show(Form.ActiveForm, "e-Mail sent successfully!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }


            //done by sunil on 16-06-2022
            else if (Variabl.gDocumentTypeIdForApprovalAlert == 4) //Purchase Indent Approval Alert
            {
                MailMessage mail = new MailMessage();
                SmtpClient SmtpServer = new SmtpClient(General.Retrieve_Name("Select EmailSMTP from MiscMore"));
                string filename;
                //filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\PurchasePO\\" +
                //    General.Retrieve_Name("Select IndentNo from purchaseindent Where IndentId=" + Variabl.gDocumentIdForApproval) + "-" +
                //    General.Retrieve_Name("Select VendName from Vendor V,PurchPO P Where P.POId=" + Variabl.gDocumentIdForApproval + " and P.VendId=V.VendId") + ".pdf";

                mail.From = new MailAddress(General.Retrieve_Name("Select EmailFrom from MiscMore"));
                //mail.To.Add (General.Retrieve_Name("Select Email from Customer Where CustName = '" + cmbCust.Text + "'"));
                mail.Subject = txtSubject.Text;

                //Attachment attachment = new Attachment(filename);
                //mail.Attachments.Add(attachment);
                SmtpServer.Port = General.Retrieve_Id("Select EmailSMTPPort from MiscMore");
                SmtpServer.Credentials = new System.Net.NetworkCredential(General.Retrieve_Name("Select EmailUN from MiscMore"), General.Retrieve_Name("Select EmailPWD from MiscMore"));
                SmtpServer.EnableSsl = false;
                DataTable dt = General.Get_DBRec_Details("Select S.Email As Email from Staff S,User U Where U.EmpId=S.EmpId and U.UserPermission=1 Order by S.EmpName");
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        mail.To.Add(dt.Rows[i]["Email"].ToString());
                    }
                }

                foreach (object itemChecked in lstNames.CheckedItems)
                {
                    DataRowView castedItem = itemChecked as DataRowView;
                    mail.CC.Add(General.Retrieve_Name("Select Email from Staff Where EmpId=" + castedItem["EmpId"].ToString()));
                }
                mail.Body = txtBody.Text;
                SmtpServer.Send(mail);
                MessageBox.Show(Form.ActiveForm, "e-Mail sent successfully!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }



    }
}
