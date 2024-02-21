using System;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Diagnostics;

namespace eTrans.Forms
{
    public partial class frmFileUpload : Form
    {
        
        public string Remarks { get; set; }
        string FileNameWithPath = string.Empty;
        string strFileName = string.Empty;
        string FolderName = string.Empty;
        int DocumentFolderName = 0;
        

        
        public frmFileUpload()
        {
            InitializeComponent();
        }

         

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            //Remarks = txtRemarks.Text;
            this.Close();
        }

        private void frmFileUpload_Load(object sender, EventArgs e)
        {
            General.Load_Combo(cmbFileType, "Select Id,Description from File_Types Order by Description");
            switch (Variabl.gFileUploadScreenId)
            {
                case 5: //Master-Vendor
                    FolderName = "Vendor";
                    DocumentFolderName = Variabl.gFileUploadDocumentId;
                    break;

                case 79: //Resume Management
                    {

                        switch (Variabl.gattachements)
                        {

                            case 1:
                                FolderName = "Resume";
                                DocumentFolderName = Variabl.gFileUploadDocumentId;
                                break;

                            case 2:
                                FolderName = "VoteId";
                                DocumentFolderName = Variabl.gFileUploadDocumentId;
                                break;

                            case 3:
                                FolderName = "Adhar";
                                DocumentFolderName = Variabl.gFileUploadDocumentId;
                                break;

                            case 4:
                                FolderName = "OtherDoc";
                                DocumentFolderName = Variabl.gFileUploadDocumentId;
                                break;
                        }
                        break;
                    }
                case 9: //Staff
                    {

                        switch (Variabl.gattachements)
                        {

                           case 1:
                                FolderName = "Existing employee VoteId";
                                DocumentFolderName = Variabl.gFileUploadDocumentId;
                                break;

                            case 2:
                                FolderName = "Existing employee Adhar";
                                DocumentFolderName = Variabl.gFileUploadDocumentId;
                                break;

                            case 3:
                                FolderName = " Existing employee OtherDoc";
                                DocumentFolderName = Variabl.gFileUploadDocumentId;
                                break;
                        }
                        break;
                    }

                case 10:
                    {
                        FolderName = "In_ProcessInspection";
                        DocumentFolderName = Variabl.gFileUploadDocumentId;
                        break;
                    }
                case 71:   //Inward Inspection
                    {
                        FolderName = "Inward_Inspection";
                        DocumentFolderName = Variabl.gFileUploadDocumentId;
                        break;
                    }

            }

              dGridDetails.DataSource = General.Get_DBRec_Details("Select * from Attachments Where ScreenId=" + Variabl.gFileUploadScreenId + " and DocumentId = " + Variabl.gFileUploadDocumentId);


            for (int i = 1; i <= dGridDetails.RowCount; i++)
            {
                int UserId = Convert.ToInt32(dGridDetails.Rows[i - 1].Cells["UploadedBy"].Value);
                dGridDetails.Rows[i - 1].Cells["SlNo"].Value = i.ToString();
                dGridDetails.Rows[i - 1].Cells["Uploader"].Value = General.Retrieve_Name("Select UserName from User Where UserId = " + UserId);
                dGridDetails.Rows[i - 1].Cells["FileType"].Value = General.Retrieve_Name("Select Description from File_Types Where Id = " + dGridDetails.Rows[i - 1].Cells["FileTypeId"].Value);
            }

        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            

            

            //dlgBrowse.InitialDirectory = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\" + FolderName + "\\";
            //dlgBrowse.Filter = "Text Document (*.txt)|*.txt";
            dlgBrowse.Multiselect = false;
            dlgBrowse.FileName = "Select File";
            dlgBrowse.ShowDialog();
            FileNameWithPath = dlgBrowse.FileName;// to get full Path
            txtFileName.Text = dlgBrowse.FileName;
            //strFileName = dlgBrowse.SafeFileName;// to get only filename
            strFileName = DocumentFolderName + "_" + General.Get_New_Id("Attachments","Id");
            txtSystemFileName.Text = strFileName;



        }

        private void btnAddFile_Click(object sender, EventArgs e)
        {
            if (txtFileName.Text != "" && Convert.ToInt32(cmbFileType.SelectedValue)>0)
            {
                if (!Directory.Exists(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Attachments\\" + FolderName))
                {
                    Directory.CreateDirectory(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Attachments\\" + FolderName);
                }

                if (!Directory.Exists(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Attachments\\" + FolderName + "\\" + DocumentFolderName))
                {
                    Directory.CreateDirectory(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Attachments\\" + FolderName + "\\" + DocumentFolderName);
                }

                string DestinationPath = ("\\Attachments\\" + FolderName + "\\" + DocumentFolderName + "\\" + strFileName);
                File.Copy(FileNameWithPath, System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + DestinationPath, true);
                General.Execute_Query("Insert into Attachments (DocumentId,ScreenId,FileName,Path,UploadedBy,UploadedOn,FileTypeId) Values(" + Variabl.gFileUploadDocumentId + "," + Variabl.gFileUploadScreenId +
                    ",'" + strFileName + "','" + DestinationPath.Replace("\\", "\\\\") + "'," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + cmbFileType.SelectedValue + ")");
                frmFileUpload_Load(sender, e);
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "Please select File Type and File to Upload! ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }

        }

        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string Path = "";
                
            if (e.ColumnIndex != dGridDetails.Columns["Delete"].Index && e.RowIndex >= 0)
            {
                Path = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Path"].Value.ToString();
                Process.Start(Path);
            }
            if (e.ColumnIndex == dGridDetails.Columns["Delete"].Index && e.RowIndex >= 0)
            {
                DialogResult res;
                res = MessageBox.Show(Form.ActiveForm, "Do you want to delete file? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (res == DialogResult.Yes)
                {
                    Path = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Path"].Value.ToString();
                    if (File.Exists(Path))
                    {
                        File.Delete(Path);
                        MessageBox.Show(Form.ActiveForm, "File Dleted! ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        General.Insert_Update_Delete("Delete from Attachments Where DocumentId =" + Variabl.gFileUploadDocumentId + " and ScreenId=" + Variabl.gFileUploadScreenId + " and FileName = '" + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["FileName"].Value.ToString() + "'");
                        frmFileUpload_Load(sender, e);
                    }
                }
            }
            
        }

    }
}

