using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

using System.Data.SqlClient;

namespace eTrans.Forms
{
    public partial class FrmPPCconfiguration : Form
    {
        int User_Value = 0;
        int Screen_Id = 0;
        private DataTable PPCconfigurationGridDetails = new DataTable();
        public FrmPPCconfiguration()
        {
            InitializeComponent();
        }

        private enum Enum_SetFormState
        {
            eReset = 0,           
            eEdit = 1,
            eUpdate = 2,           
            eBrows = 3,
            eLoad = 4
        }

        public void SetFormState(int eFlag)
        {
            switch (eFlag)
            {
                case 0: //Clear                    

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    groupBox1.Enabled = false;                   
                    break;               

                case 1: //Edit                  
                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Update";                    
                    //lstUsers.Enabled = false;

                    groupBox1.Enabled = true;
                    break;

                case 2: //Update                   
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    //lstUsers.Enabled = true;

                    groupBox1.Enabled = false;
                    break;       

                case 3: //Brows                   

                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";

                    groupBox1.Enabled = false;
                   break;

                case 4: //load                  
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";                   

                    groupBox1.Enabled = false;
                    break;
            }
        }

        private void FrmPPCconfiguration_Load(object sender, EventArgs e)
        {

            User_Value = General.Retrieve_Id("select mnuPPCconfiguration from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmPPCconfiguration'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            //btnEdit.Text = "&Update";
           // write_labels_msflex();
            //General.Load_List(lstUsers, "select UserId,UserName from User where UserId<>1 order by UserName");
            //lstUsers.SelectedItem = 2;
            //lstUsers_Click(0, e);
        }


        private void write_labels_msflex()
        {
            DataTable Table = General.Get_DBRec_Details("select * from ViewRights order by Topic");
            if (Table.Rows.Count != 0)
            {
                dGridDetails.Rows.Add(Table.Rows.Count);
                for (int i = 0; i < Table.Rows.Count; i++)
                {
                    dGridDetails.Rows[i].Cells["Topic"].Value  = Table.Rows[i]["Topic"];
                    dGridDetails.Rows[i].Cells["SubTopic"].Value = Table.Rows[i]["SubTopic"];
                    dGridDetails.Rows[i].Cells["ctrlKey"].Value = Table.Rows[i]["ctrlKey"]; //hidden col
                }
            }
        }
        

        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //placeit(dGridBillsDetails.CurrentCell.RowIndex, dGridBillsDetails.CurrentCell.ColumnIndex);
        //    if (dGridDetails.CurrentCell.RowIndex >= 0 && dGridDetails.CurrentCell.ColumnIndex > 1)
        //    {
        //        switch (dGridDetails.CurrentCell.ColumnIndex)
        //        {
        //            case 2: //All
        //                if (dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["All"].Value == null || dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["All"].Value == "false")
        //                    Tick_Cells(2, 6, "true");
        //                else
        //                    Tick_Cells(2, 6, "false");
        //                break;
        //            case 3: //Read Column
        //                if (dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["Read"].Value == null || dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["Read"].Value == "false")
        //                    Tick_Cells(3, 3, "true");
        //                else
        //                    Tick_Cells(2, 6, "false");
        //                break;
        //            case 4: //Write Column
        //                if (dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["Write"].Value == null || dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["Write"].Value == "false")
        //                    Tick_Cells(3, 4, "true");
        //                else
        //                {
        //                    Tick_Cells(4, 6, "false");
        //                    Tick_Cells(2, 2, "false");
        //                }
        //                break;
        //            case 5: //Modify Column
        //                if (dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["Modify"].Value == null || dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["Modify"].Value == "false") //unticked
        //                    Tick_Cells(3, 5, "true");
        //                else //ticked
        //                {
        //                    Tick_Cells(5, 6, "false");
        //                    Tick_Cells(2, 2, "false");
        //                }
        //                break;
        //            case 6: //Delete Column
        //                if (dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["Delete"].Value == null || dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells["Delete"].Value == "false")
        //                    Tick_Cells(2, 6, "true");
        //                else
        //                {
        //                    Tick_Cells(6, 6, "false");
        //                    Tick_Cells(2, 2, "false");
        //                }
        //                break;
        //        }
        //    }
        }

        private void Tick_Cells(long StCell, long EndCell, string TickStr)
        {
            int i = 0;
            for (i = Convert.ToInt32(StCell); i <= EndCell; i++)
            {
                dGridDetails.Rows[dGridDetails.CurrentCell.RowIndex].Cells[i].Value = TickStr;
            }
        }

        private void dGridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            if (e.Exception.Message == "DataGridViewComboBoxCell value is not valid.")
            {
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    //int tItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
                    //DataTable table = new DataTable();
                    //table = objMfgPO.LoadDrwCodeDescriptionDetls(tItemId);

                    //if (table.Rows.Count > 0)
                    //{
                    //    dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                    //    //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                    //}
                }
                e.ThrowException = false;
            }
        }       

        //private void lstUsers_Click(object sender, EventArgs e)
        //{
        //    for (var i = 1; i < dGridDetails.Rows.Count; i++)
        //    {
        //        dGridDetails.Rows[i].Cells["All"].Value = "false";
        //        dGridDetails.Rows[i].Cells["Read"].Value = "false";
        //        dGridDetails.Rows[i].Cells["Write"].Value = "false";
        //        dGridDetails.Rows[i].Cells["Modify"].Value = "false";
        //        dGridDetails.Rows[i].Cells["Delete"].Value = "false";
        //    }

        //   // if (lstUsers.SelectedIndex != -1)
        //    {
        //        //if (Convert.ToInt32(lstUsers.SelectedValue) == 1) //if the user selected is Administrator
        //        {
        //            btnEdit.Enabled = false;
        //            dGridDetails.Enabled = false;
        //        }
        //        else
        //        {
        //           // if (User_Value > 3 && lstUsers.SelectedIndex != -1)
        //            {
        //                btnEdit.Enabled = true;
        //            }
        //            else
        //            {
        //                btnEdit.Enabled = false;
        //            }
        //            dGridDetails.Enabled = true;
        //        }
        //        //        Call setKeys_ready
        //        //DataTable Table = General.Get_DBRec_Details("select * from userRights where UserId=" + lstUsers.SelectedValue);
        //        //if (Table.Rows.Count != 0)
        //        {
        //            for (int i = 0; i < dGridDetails.Rows.Count; i++)
        //            {
        //                //checking the field name with current row (last col text is the field name)
        //                if (Convert.ToInt32(Table.Rows[0][dGridDetails.Rows[i].Cells["ctrlKey"].Value.ToString()]) > 0)
        //                {
        //                    dGridDetails.Rows[i].Cells["Read"].Value = "true";
        //                    //3rd Col Read Ony It Appears for any Conditions 12->1+2+4+5/7->1+2+4/3->1+2/1->1
        //                    switch (Convert.ToInt32(Table.Rows[0][dGridDetails.Rows[i].Cells["ctrlKey"].Value.ToString()]))
        //                    {
        //                        case 12: //All Rights
        //                            dGridDetails.Rows[i].Cells["All"].Value = "true"; //All Cols
        //                            dGridDetails.Rows[i].Cells["Write"].Value = "true"; //Write Cols
        //                            dGridDetails.Rows[i].Cells["Modify"].Value = "true"; //Modify Cols
        //                            dGridDetails.Rows[i].Cells["Delete"].Value = "true"; //Delete Cols
        //                            break;
        //                        case 7: //Read & Write & Modify
        //                            dGridDetails.Rows[i].Cells["Write"].Value = "true"; //Write Cols
        //                            dGridDetails.Rows[i].Cells["Modify"].Value = "true"; //Modify Cols
        //                            dGridDetails.Rows[i].Cells["Delete"].Value = "false";
        //                            dGridDetails.Rows[i].Cells["All"].Value = "false";
        //                            break;
        //                        case 3: //Read & Write
        //                            dGridDetails.Rows[i].Cells["Write"].Value = "true"; //Write Cols
        //                            dGridDetails.Rows[i].Cells["Modify"].Value = "false";
        //                            dGridDetails.Rows[i].Cells["Delete"].Value = "false";
        //                            dGridDetails.Rows[i].Cells["All"].Value = "false";
        //                            break;
        //                    }
        //                }
        //                else if (Convert.ToInt32(Table.Rows[0][dGridDetails.Rows[i].Cells["ctrlKey"].Value.ToString()]) == 0)
        //                {
        //                    dGridDetails.Rows[i].Cells["All"].Value = "false";
        //                    dGridDetails.Rows[i].Cells["Read"].Value = "false";
        //                    dGridDetails.Rows[i].Cells["Write"].Value = "false";
        //                    dGridDetails.Rows[i].Cells["Modify"].Value = "false";
        //                    dGridDetails.Rows[i].Cells["Delete"].Value = "false";
        //                }
        //            }
        //        }
        //    }
        //}

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
              General.Insert_Update_Delete(" Insert into ppcconfiguration(SlNo,Department,DeptWorkingHrs,Factor)VALUES (" + SlNo + " , " + Factor + ", " + Deptworkinghrs + ", " + Department + ")");

                ////DataTable Table = General.Get_DBRec_Details("select * from userRights where UserId=" + lstUsers.SelectedValue);
                //if (Table.Rows.Count != 0)
                //{
                //    for (int i = 0; i < dGridDetails.Rows.Count; i++)
                //    {
                //        //Debug.Print msflex.TextMatrix(i, 7);

                //        if (Convert.ToBoolean(dGridDetails.Rows[i].Cells["All"].Value) == true) //Read Tick
                //        {
                //            Table.Rows[0][dGridDetails.Rows[i].Cells["ctrlKey"].Value.ToString()] = "12";
                //        }
                //        else if (Convert.ToBoolean(dGridDetails.Rows[i].Cells["Modify"].Value) == true) //Read,Write,Modify tick
                //        {
                //            Table.Rows[0][dGridDetails.Rows[i].Cells["ctrlKey"].Value.ToString()] = 7;
                //        }
                //        else if (Convert.ToBoolean(dGridDetails.Rows[i].Cells["Write"].Value) == true) //Read,Write Tick
                //        {
                //            Table.Rows[0][dGridDetails.Rows[i].Cells["ctrlKey"].Value.ToString()] = 3;
                //        }
                //        else if (Convert.ToBoolean(dGridDetails.Rows[i].Cells["Read"].Value) == true) //Read Tick
                //        {
                //            Table.Rows[0][dGridDetails.Rows[i].Cells["ctrlKey"].Value.ToString()] = 1;
                //        }
                //        else
                //        {
                //            Table.Rows[0][dGridDetails.Rows[i].Cells["ctrlKey"].Value.ToString()] = 0;
                //        }
                //    }
                //   // MySqlCommand cmd1 = new MySqlCommand("select * from userRights where UserId=" + lstUsers.SelectedValue, ModConnection.GeneraloCon);
                //    MySqlDataAdapter Adaptador = new MySqlDataAdapter();
                //    //Adaptador.SelectCommand = cmd1; // cmd1 is your SELECT command
                //    MySqlCommandBuilder cb = new MySqlCommandBuilder(Adaptador);
                //    Adaptador.Update(Table); //here I hope you won't get error :-)
                //    MessageBox.Show(Form.ActiveForm, "Data Stored Successfully...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                //MySqlCommand cmd1 = new MySqlCommand("select * from userRights where UserId=" + lstUsers.SelectedValue, ModConnection.GeneraloCon);
                //MySqlDataAdapter Adaptador = new MySqlDataAdapter("select * from userRights where UserId=" + lstUsers.SelectedValue, ModConnection.GeneraloCon);

                //Adaptador.SelectCommand = cmd1; // cmd1 is your SELECT command
                //MySqlCommandBuilder cb = new MySqlCommandBuilder(Adaptador);
                //Adaptador.Update(Table); //here I hope you won't get error :-)
                //MessageBox.Show(Form.ActiveForm, "Data Stored Successfully...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //}
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message.ToString());
            }
            //MsgBox "Data Stored Successfully...", Microsoft.VisualBasic.Constants.vbInformation, mdiSSI.msgtxt;
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        
        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            //int count = General.Retrieve_Id("Select Count(*) as tCount from ppcconfiguration ");
            //if (count > 0)
            //{ 

            string tQuery = "";
            //int count = General.Retrieve_Id("Select Count(*) as tCount from ppcconfiguration ");
            tQuery = "Select * from ppcconfiguration ";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            dGridDetails.DataSource = table;


            if (btnEdit.Text == "&Update")
            {
                General.Insert_Update_Delete("delete from ppcconfiguration ");
                foreach (DataRow dRow in PPCconfigurationGridDetails.Rows)
                {
                    General.Insert_Update_Delete(" Insert into ppcconfiguration(SlNo,Department,DeptWorkingHrs,Factor,AvailableResources,TotalAvailableResources)VALUES (" + dRow["SlNo"] + " ,' " + dRow["Department"] + "', " + dRow["Deptworkinghrs"] + ", " + dRow["Factor"] + " , " + dRow["AvailableResources"] + ", " + dRow["TotalAvailableResources"] + ")");
                }

                ClearFields();
                btnEdit.Text = "&Add";
            }
            else
            {
                btnEdit.Text = "&Update";
            }
        }
        public void ClearFields()
        {
           string tQuery = "";
           tQuery = "select * from ppcconfiguration where SlNo =0";
           MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
           DataTable table = new DataTable();
           adapter.Fill(table);
           dGridDetails.DataSource = table;
        }

        private void dGridDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            dGridAddSlno();
        }
        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;
            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells["SlNo"].Value = i.ToString();
            }
        }

        private void dGridDetails_Click(object sender, EventArgs e)
        {
            if (dGridDetails.RowCount == 0)
            {
                DataRow dRow;
                dRow = PPCconfigurationGridDetails.NewRow();
                DataColumnCollection columns = PPCconfigurationGridDetails.Columns;
                if (columns.Contains("Department") == false)
                {
                    PPCconfigurationGridDetails.Columns.Add("Department");
                }
                if (columns.Contains("SlNo") == false)
                {
                    PPCconfigurationGridDetails.Columns.Add("SlNo");
                }
                if (columns.Contains("Factor") == false)
                {
                    PPCconfigurationGridDetails.Columns.Add("Factor");
                }
                if (columns.Contains("Deptworkinghrs") == false)
                {
                    PPCconfigurationGridDetails.Columns.Add("Deptworkinghrs");
                }
                if (columns.Contains("AvailableResources") == false)
                {
                    PPCconfigurationGridDetails.Columns.Add("AvailableResources");
                }
                if (columns.Contains("TotalAvailableResources") == false)
                {
                    PPCconfigurationGridDetails.Columns.Add("TotalAvailableResources");
                }
                
                dRow["Department"] = "";
                PPCconfigurationGridDetails.Rows.Add(dRow);
                dGridDetails.DataSource = PPCconfigurationGridDetails;
                dGridAddSlno();
            }
        }
         
        private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            dGridDetails.CurrentCell.Style.BackColor = Color.SkyBlue;
        }

        private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["Factor"].Index & dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Factor"].Value != "")
            {
                PPCconfigurationGridDetails = General.Grid_to_Table(dGridDetails);
                DataRow dRow;
                dRow = PPCconfigurationGridDetails.NewRow();
                DataColumnCollection columns = PPCconfigurationGridDetails.Columns;
                if (columns.Contains("Factor") == false)
                {
                    PPCconfigurationGridDetails.Columns.Add("Factor");
                }
                dRow["Factor"] = "";
                PPCconfigurationGridDetails.Rows.Add(dRow);
                dGridDetails.DataSource = PPCconfigurationGridDetails;
                dGridAddSlno();
                //if (columns.Contains("SlNo") == false)
                //{
                //    PPCconfigurationGridDetails.Columns.Add("SlNo");
                //}
                //if (columns.Contains("Deptworkinghrs") == false)
                //{
                //    PPCconfigurationGridDetails.Columns.Add("Deptworkinghrs");
                //}
                //if (columns.Contains("Department") == false)
                //{
                //    PPCconfigurationGridDetails.Columns.Add("Department");
                //}
                //   dRow["InterviewQuestionsId"] = txtInterviewQusId.Text.Trim();

            }
        }

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        { 
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["DeptWorkingHrs"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["AvailableResources"])
            {
                FunCalculate();
            }
        }

        private void FunCalculate()
        {
          double DeptWorkingHrs;
          double AvailableResources;
          double TotalAvailableResources; 

           if (dGridDetails.CurrentRow.Cells["DeptWorkingHrs"].Value != null && dGridDetails.CurrentRow.Cells["AvailableResources"].Value != DBNull.Value)
           {
              DeptWorkingHrs = Convert.ToDouble(dGridDetails.CurrentRow.Cells["DeptWorkingHrs"].Value);
              AvailableResources = Convert.ToDouble(dGridDetails.CurrentRow.Cells["AvailableResources"].Value);
              TotalAvailableResources = Convert.ToDouble(DeptWorkingHrs * AvailableResources);
              dGridDetails.CurrentRow.Cells["TotalAvailableResources"].Value = TotalAvailableResources;
           }
        }
    } 
}
