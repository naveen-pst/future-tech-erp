using System;
using System.Collections.Generic;

using System.Text;
using System.Windows.Forms;
using System.Data;
using MySql.Data.MySqlClient;

using eTrans.Modules;
using eTrans.ClassImpl;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsInvoiceProforma
    {
        public void Load_Cust(ComboBox cboCustomerName)
        {
            General.Load_Combo(cboCustomerName, "select CustId,CustName from [Customer] Order by CustName");            
        }

        public bool check_For_Duplication(string tPONo, int tCust, int tPOId, bool new_flag)
        {
            bool tResult;
            if (new_flag == true)
            {
                tResult = General.Chk_Rec_Exist("select Count(*) from ProformaInv where InvNo='" + tPONo.Trim(' ').Replace("'", "''") + "' and CustId=" + tCust);
            }
            else
            {
                tResult = General.Chk_Rec_Exist("select Count(*) from ProformaInv where InvNo='" + tPONo.Trim(' ').Replace("'", "''") + "' and CustId=" + tCust + " and PInvId <>" + tPOId);
            }
            return tResult;
        }

        public clsVInvoiceProforma GetCustomerId(string tCustomerName)
        {
            clsVInvoiceProforma objVInvoiceProforma = new clsVInvoiceProforma();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select CustId,CustAddr from [Customer] where IsActive=false and CustName='" + tCustomerName.Trim() + "'");
            if (table.Rows.Count > 0)
            {                
                objVInvoiceProforma.CustomerId = table.Rows[0]["CustId"].ToString();
                objVInvoiceProforma.Address = table.Rows[0]["CustAddr"].ToString();
            }
            return objVInvoiceProforma;
        }

        public void LoadPODetails(TextBox txtCustomerCode)
        {
            //General.Load_Combo(cmbPONo, "select QuoteId,QuoteNo from Quote where CustId= " + txtCustomerCode.Text + " and Cancl=false order by QuoteNo");          
            //General.Load_Combo(cmbPONo, "select PInvId,InvNo from InvoiceProforma where MfgORlab=true And CustId= " + txtCustomerCode.Text + " and Cancl=false and ProfInvNo<>''");          
        }

        public bool SaveInvoiceProforma(clsVInvoiceProforma objVInvoiceProforma, int NoOfItems, Button btnAdd)
        {
            string tQuery = "";
            
            int PoId=0;
            if (btnAdd.Text == "&Save")
            {
                
                //tQuery = "INSERT INTO [ProformaInv] ([PInvId],[InvNo],[InvDate],[CustId],[PayTerm],[Remark],[TotVal]" +
                //        ",[NoOfItems],[Excise],[CessOnED],[HighCessOnED],[TINPerc],[CSTPerc],[TransChrgs],[OtherChrg],[PFPerc],[PFAmount],[DeliveryDate],[CompanyId],[IsFormC],[IsFormH]) VALUES " +
                //        "(" + objVInvoiceProforma.PInvId + ",'" + objVInvoiceProforma.InvNo + "','" + objVInvoiceProforma.InvDate.ToShortDateString() + "'," + objVInvoiceProforma.CustomerId + ",'" + objVInvoiceProforma.PayTerm + "','" + objVInvoiceProforma.Remarks + "'," + objVInvoiceProforma.Val + "" +
                //        "," + NoOfItems + "," + objVInvoiceProforma.Excise + "," + objVInvoiceProforma.CessED + "," + objVInvoiceProforma.HighCessED + "," + objVInvoiceProforma.TINPerc + "," + objVInvoiceProforma.CSTPerc + "," + objVInvoiceProforma.TransChrgs + "," + objVInvoiceProforma.OtherChrgs + "," + objVInvoiceProforma.PFPerc + " ," + objVInvoiceProforma.PFAmount + ",'" + objVInvoiceProforma.DeliveryDate.ToShortDateString() + "'," + objVInvoiceProforma.CompanyId + "," + objVInvoiceProforma.chkCST + "," + objVInvoiceProforma.chkFormH + ")";
                PoId = General.Retrieve_Id("select POId from MfgPo where PONo='" + objVInvoiceProforma.RefPOId + "'");
                tQuery = "INSERT INTO [ProformaInv] ([PInvId],[InvNo],[InvDate],[CustId],[PayTerm],[Remark],[TotVal]" +
                        ",[NoOfItems],[Excise],[CessOnED],[HighCessOnED],[TINPerc],[CSTPerc],[TransChrgs],[OtherChrg],[PFPerc],[PFAmount],[Sent],[SentDate],[Conformed],[ConformedDate],[DeliveryDate],[CompanyId],[IsFormC],[IsFormH],[RefPOId]) VALUES " +
                        "(" + objVInvoiceProforma.PInvId + ",'" + objVInvoiceProforma.InvNo + "','" + objVInvoiceProforma.InvDate.ToShortDateString() + "'," + objVInvoiceProforma.CustomerId + ",'" + objVInvoiceProforma.PayTerm + "','" + objVInvoiceProforma.Remarks + "'," + objVInvoiceProforma.Val + "" +
                        "," + NoOfItems + "," + objVInvoiceProforma.Excise + "," + objVInvoiceProforma.CessED + "," + objVInvoiceProforma.HighCessED + "," + objVInvoiceProforma.TINPerc + "," + objVInvoiceProforma.CSTPerc + "," + objVInvoiceProforma.TransChrgs + "," + objVInvoiceProforma.OtherChrgs + "," + objVInvoiceProforma.PFPerc + " ," + objVInvoiceProforma.PFAmount + "," + objVInvoiceProforma.Sent + ",'" + objVInvoiceProforma.SentDate.ToShortDateString() + "'," + objVInvoiceProforma.Conformed + ",'" + objVInvoiceProforma.ConformedDate.ToShortDateString() + "', '" + objVInvoiceProforma.DeliveryDate.ToShortDateString() + "'," + objVInvoiceProforma.CompanyId + "," + objVInvoiceProforma.chkCST + "," + objVInvoiceProforma.chkFormH + "," + PoId  + ")";
                //tQuery = "INSERT INTO [ProformaInv] ([PInvId],[InvNo],[InvDate],[CustId],[PayTerm],[Remark],[TotVal]" +
                //        ",[NoOfItems],[Excise],[CessOnED],[HighCessOnED],[TINPerc],[CSTPerc],[TransChrgs],[OtherChrg],[PFPerc],[PFAmount],[Sent],[SentDate],[Conformed],[ConformedDate],[DeliveryDate],[CompanyId],[RefPOId],[IsFormC],[IsFormH],) VALUES " +
                //        "(" + objVInvoiceProforma.PInvId + ",'" + objVInvoiceProforma.InvNo + "','" + objVInvoiceProforma.InvDate.ToShortDateString() + "'," + objVInvoiceProforma.CustomerId + ",'" + objVInvoiceProforma.PayTerm + "','" + objVInvoiceProforma.Remarks + "'," + objVInvoiceProforma.Val + "" +
                //        "," + NoOfItems + "," + objVInvoiceProforma.Excise + "," + objVInvoiceProforma.CessED + "," + objVInvoiceProforma.HighCessED + "," + objVInvoiceProforma.TINPerc + "," + objVInvoiceProforma.CSTPerc + "," + objVInvoiceProforma.TransChrgs + "," + objVInvoiceProforma.OtherChrgs + "," + objVInvoiceProforma.PFPerc + " ," + objVInvoiceProforma.PFAmount + "," + objVInvoiceProforma.Sent + ",'" + objVInvoiceProforma.SentDate.ToShortDateString() + "'," + objVInvoiceProforma.Conformed + ",'" + objVInvoiceProforma.ConformedDate.ToShortDateString() + "', '" + objVInvoiceProforma.DeliveryDate.ToShortDateString() + "'," + objVInvoiceProforma.CompanyId + "," + objVInvoiceProforma.RefPOId + "," + objVInvoiceProforma.chkCST + "," + objVInvoiceProforma.chkFormH + ")";

                

            }
            else
            {
                PoId = General.Retrieve_Id("select POId from MfgPo where PONo='" + objVInvoiceProforma.RefPOId + "'");
                tQuery = "UPDATE [ProformaInv] SET [InvNo]= '" + objVInvoiceProforma.InvNo + "',[InvDate]='" + objVInvoiceProforma.InvDate.ToShortDateString() + "',[CustId] = " + objVInvoiceProforma.CustomerId + "" +
                         ",[PayTerm]='" + objVInvoiceProforma.PayTerm + "',[Remark]='" + objVInvoiceProforma.Remarks + "',[TotVal] = " + objVInvoiceProforma.Val + ",[NoOfItems]= " + NoOfItems + ",[Excise]= " + objVInvoiceProforma.Excise + ",[CessOnED]= " + objVInvoiceProforma.CessED + "" +
                         ",[HighCessOnED]= " + objVInvoiceProforma.HighCessED + ",[TINPerc]= " + objVInvoiceProforma.TINPerc + ",[CSTPerc]= " + objVInvoiceProforma.CSTPerc + ",[TransChrgs]= " + objVInvoiceProforma.TransChrgs + ",[OtherChrg]= " + objVInvoiceProforma.OtherChrgs + ",[PFPerc]= " + objVInvoiceProforma.PFPerc + ",[PFAmount]= " + objVInvoiceProforma.PFAmount + ",[Sent]=" + objVInvoiceProforma.Sent + ",[SentDate]='" + objVInvoiceProforma.SentDate.ToShortDateString() + "',[Conformed]=" + objVInvoiceProforma.Conformed + ",[ConformedDate]='" + objVInvoiceProforma.ConformedDate.ToShortDateString() + "',[DeliveryDate]='" + objVInvoiceProforma.DeliveryDate.ToShortDateString() + "',[CompanyId]= " + objVInvoiceProforma.CompanyId + ",[RefPOId] = " + PoId + " ,IsFormC = " + objVInvoiceProforma.chkCST + ",IsFormH= " + objVInvoiceProforma.chkFormH + ",[SGST]= " + objVInvoiceProforma.SGST + ",[SGSTValue]= " + objVInvoiceProforma.SGSTValue + ",[CGST]= " + objVInvoiceProforma.CGST + ",[CGSTValue]= " + objVInvoiceProforma.CGSTValue + ",[IGST]= " + objVInvoiceProforma.IGST + ",[IGSTValue]= " + objVInvoiceProforma.IGSTValue + " WHERE [PInvId] = " + objVInvoiceProforma.PInvId + "";

            }

            General.Insert_Update_Delete("update ProformaInv set RefPOId=" + PoId + " where [PInvId]=" + objVInvoiceProforma.PInvId + "");
            

            return (General.Execute_Query(tQuery));
            
        }

        public void SaveGridInvoiceProforma(DataTable tTable, string tPIId, string tInvNo,string tInvDate)
        {  
            string tQuery = "";
          
            foreach (DataRow dRow in tTable.Rows)
            {
                //tQuery = "INSERT INTO [ProformaInvSub]([PInvId],[SlNo],[ItemId],[UOM],[Qty],[Rate],[Size],[Colour]) VALUES " +
                //          "(" + dRow["PInvId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," + dRow["Rate"] + ",'" + dRow["Size"].ToString().Replace("'", "''") + "','" + dRow["Colour"].ToString().Replace("'", "''") + "')";
                tQuery = "INSERT INTO [ProformaInvSub]([PInvId],[SlNo],[ItemId],[UOM],[Qty],[Rate],[Size],[Colour],[SGST],[SGSTValue],[CGST],[CGSTValue],[IGST],[IGSTValue]) VALUES " +
                          "(" + dRow["PInvId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," + dRow["Rate"] + ",'" + dRow["Size"].ToString().Replace("'", "''") + "','" + dRow["Colour"].ToString().Replace("'", "''") + "'," + dRow["SGST"] + "," + dRow["SGSTValue"] + "," + dRow["CGST"] + "," + dRow["CGSTValue"] + "," + dRow["IGST"] + "," + dRow["IGSTValue"] + ")";

                General.Execute_Query(tQuery);

            }
             if (Variabl.gPOId != null)
            {
                string[] arr = Variabl.gPOId.Split(",".ToCharArray());
                for (int i = 0; i < arr.Length; i++)
                {
                    General.Insert_Update_Delete("update MfgPO set ProfInvNo='" + tInvNo + "',ProfInvDate='" + tInvDate + "' where POId=" + arr[i] + "");
                }
                //General.Insert_Update_Delete("update ProformaInv set RefPOId='" + Variabl.gPOId + "' where PInvId=" + tPIId + "");              
            }
             
                     
        }

        public void delete_details_POId_from_DB(string tPOId)
        {
            General.Insert_Update_Delete("delete from ProformaInvSub where PInvId = " + tPOId + "");
        }        

        public void ModifyGridInvoiceProforma(DataTable tTable, int tPOId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                bool chk = false;
                if (Convert.ToBoolean(dRow["ItmCancl"]) == false)
                    chk = false;
                else
                    chk = true;
                DataTable table = General.Get_DBRec_Details("select * from ProformaInvSub where PInvId=" + tPOId + " and slno=" + dRow["SlNo"]);
                if (table.Rows.Count > 0)
                {
                    tQuery = "UPDATE [ProformaInvSub] set [Qty]=" + dRow["Qty"] + ",[Rate]=" + dRow["Rate"] + ",[Discount]=" + dRow["Discount"] + ",[SGST]=" + dRow["SGST"] + ",[SGSTValue]=" + dRow["SGSTValue"] + ",[CGST]=" + dRow["CGST"] + ",[CGSTValue]=" + dRow["CGSTValue"] + ",[IGST]=" + dRow["IGST"] + ",[IGSTValue]=" + dRow["IGSTValue"] + ",[QtyToSend]=" + (Convert.ToDecimal(dRow["Qty"]) - (Convert.ToDecimal(table.Rows[0]["Qty"].ToString()) - Convert.ToDecimal(table.Rows[0]["QtyToSend"].ToString()))) + ",[ItmCancl]=" + chk + " where PInvId=" + tPOId + " and slno=" + dRow["SlNo"] + "";
                }
                else
                {
                    tQuery = "INSERT INTO [ProformaInvSub]([PInvId],[SlNo],[ItemId],[UOM],[Qty],[Rate],[Discount],[QtyToSend],[ItmCancl],[SGST],[SGSTValue],[CGST],[CGSTValue],[IGST],[IGSTValue]) VALUES " +
                          "(" + dRow["PInvId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," + dRow["Rate"] + "," + dRow["Discount"] + "," + dRow["Qty"] + "," + chk + "," + dRow["SGST"] + "," + dRow["SGSTValue"] + "," + dRow["CGST"] + "," + dRow["CGSTValue"] + "," + dRow["IGST"] + "," + dRow["IGSTValue"] + ")";
                }
                General.Execute_Query(tQuery);
            }
            chk_for_POId_for_completion_of_work(tPOId);
        }


        public void chk_for_POId_for_completion_of_work(int tPOId) //'finished the table names
        {
            try
            {

                DataTable Table = General.Get_DBRec_Details("select sum(QtyToSend) from ProformaInvSub where PInvId=" + tPOId);
                if (Table.Rows.Count != 0)
                {
                    if (Table.Rows[0]["QtyToSend"].ToString() != null)
                        if (Convert.ToInt16(Table.Rows[0]["QtyToSend"].ToString()) <= 0)
                            General.Insert_Update_Delete("update ProformaInv set POTally=True where PInvId=" + tPOId);
                        else
                            General.Insert_Update_Delete("update ProformaInv set POTally=false where PInvId=" + tPOId);
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        //public void UpdateQuoteMaster(DataTable tTable)
        //{           
        //    foreach (DataRow dRow in tTable.Rows)
        //    {
        //        General.Insert_Update_Delete("update QuoteSub set QuoteTally=false where QuoteId =" + dRow["QuoteId"] + " and ItemId=" + dRow["ItemId"] + "");
        //    }
        //}

        private decimal GetPreviousInvoiceProformaQty(int PInvId, int ItemId)
        {
            decimal Qty = 0;
            Qty = General.Retrieve_Decimal("select Qty from ProformaInvSub where [PInvId] = " + PInvId + " and [ItemId]=" + ItemId + "");
            return Qty;
        }


        public void Laod_GridDetails(DataGridViewTextBoxColumn UOM, DataGridViewComboBoxColumn ItemCode)
        {
            //if (cmbPONo == 0)
            //{
                General.Load_GridCombo(ItemCode, "select distinct ItemId,ItemCode from [Item] order by ItemCode");
                //General.Load_GridCombo1(UOM, "select distinct MeasureName from Measurement");
            //}
            //else
            //{
            //    //General.Load_GridCombo(ItemCode, "select distinct ItemId,ItemCode from [Item] where ItemId in (Select ItemId from [QuoteSub] where QuoteId=" + cmbPONo + ") order by ItemId");
            //    General.Load_GridCombo(ItemCode, "select distinct ItemId,ItemCode from [Item] where ItemId in (Select ItemId from [QuoteSub] where QuoteTally=false And QuoteId in(select QuoteId from [Quote] where QuoteId =" + cmbPONo + " and MfgORlab=true)) order by ItemId");
            //    //General.Load_GridCombo1(UOM, "select distinct UOM from QuoteSub");
            //}            
        }


        public DataTable LoadDescriptionDetls(int tItemId)
        {
            DataTable table = new DataTable();
            //if (cmbPONo == 0)
            //{
                table = General.Get_DBRec_Details("select ItemId,ItemName,MeasureUnit,Rate from Item where ItemId= " + tItemId + "");
            //}
            //else
            //{
            //    //table = General.Get_DBRec_Details("select * from QuoteSub where ItemId in (Select ItemId from Item where Itemcode= '" + tItemCode.Replace("'", "''") + "') and QtyToSend > 0 and ItmCancl=false");                                         
            //    table = General.Get_DBRec_Details("select * from QuoteSub where ItemId = " + tItemId + " and QuoteId = " + cmbPONo + " and ItmCancl=false");
            //}
            return table;
        }


        public void Laod_InvoiceProformaDetails(ComboBox cmbQuote,string cmbCust)
        {
            General.Load_Combo(cmbQuote,"select QuoteId,QuoteNo from [Quote] where CustId= (select CustId from [Customer] where CustName ='" + cmbCust + "')");
        }

        public bool CountInvoiceProforma()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select * from [ProformaInv] where CompanyId = " + Variabl.gCompanyId + "");

            return tResult;
        }


        public void LoadCustomer(TextBox txtCustomerId, ComboBox cboCustomerName)
        { 
            General.Load_Combo1(cboCustomerName, "select CustName from Customer where CustId= " + txtCustomerId.Text + "");  
        }

        public clsVInvoiceProforma GetInvoiceProforma(string tPOId)
        {
            clsVInvoiceProforma objVInvoiceProforma = new clsVInvoiceProforma();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from ProformaInv where PInvId = " + tPOId + " ");

            if (table.Rows.Count > 0)
            {
                objVInvoiceProforma.PInvId = Convert.ToInt32(table.Rows[0]["PInvId"].ToString());
                objVInvoiceProforma.InvNo = table.Rows[0]["InvNo"].ToString();
                objVInvoiceProforma.InvDate = Convert.ToDateTime(table.Rows[0]["InvDate"].ToString());

                //objVInvoiceProforma.Quote = table.Rows[0]["QuoteNo"].ToString();
                //objVInvoiceProforma.QuoteDate = Convert.ToDateTime(table.Rows[0]["QuoteDate"].ToString());
                objVInvoiceProforma.CustomerId = table.Rows[0]["CustId"].ToString();
                //objVInvoiceProforma.ValidFrom = Convert.ToDateTime(table.Rows[0]["ValidFrom"].ToString());
                //objVInvoiceProforma.ValidTo = Convert.ToDateTime(table.Rows[0]["ValidTo"].ToString());
                objVInvoiceProforma.PayTerm = table.Rows[0]["PayTerm"].ToString();
                objVInvoiceProforma.Remarks = table.Rows[0]["Remark"].ToString();
                //objVInvoiceProforma.ReTrkRej = Convert.ToBoolean(table.Rows[0]["ReTrkRej"].ToString());
                objVInvoiceProforma.Val = Convert.ToDecimal(table.Rows[0]["TotVal"].ToString());

                objVInvoiceProforma.Excise = Convert.ToDecimal(table.Rows[0]["Excise"].ToString());
                objVInvoiceProforma.CessED = Convert.ToDecimal(table.Rows[0]["CessOnED"].ToString());
                objVInvoiceProforma.HighCessED = Convert.ToDecimal(table.Rows[0]["HighCessOnED"].ToString());
                objVInvoiceProforma.TINPerc = Convert.ToDecimal(table.Rows[0]["TINPerc"].ToString());
                objVInvoiceProforma.CSTPerc = Convert.ToDecimal(table.Rows[0]["CSTPerc"].ToString());
                objVInvoiceProforma.TransChrgs = Convert.ToDecimal(table.Rows[0]["TransChrgs"].ToString());
                objVInvoiceProforma.OtherChrgs = Convert.ToDecimal(table.Rows[0]["OtherChrg"].ToString());
                objVInvoiceProforma.PFPerc = Convert.ToDecimal(table.Rows[0]["PFPerc"].ToString());
                //objVInvoiceProforma.SGST = Convert.ToDecimal(table.Rows[0]["SGST"].ToString());
                //objVInvoiceProforma.SGSTValue = Convert.ToDecimal(table.Rows[0]["SGSTValue"].ToString());
                //objVInvoiceProforma.CGST = Convert.ToDecimal(table.Rows[0]["CGST"].ToString());
                //objVInvoiceProforma.CGSTValue = Convert.ToDecimal(table.Rows[0]["CGSTValue"].ToString());
                //objVInvoiceProforma.IGST = Convert.ToDecimal(table.Rows[0]["IGST"].ToString());
                //objVInvoiceProforma.IGSTValue = Convert.ToDecimal(table.Rows[0]["IGSTValue"].ToString());
                objVInvoiceProforma.PFAmount = Convert.ToDecimal(table.Rows[0]["PFAmount"].ToString());
                //objVInvoiceProforma.InvCancl = Convert.ToBoolean(table.Rows[0]["Cancl"].ToString());
                objVInvoiceProforma.Sent = Convert.ToBoolean(table.Rows[0]["Sent"].ToString());
                objVInvoiceProforma.SentDate = Convert.ToDateTime(table.Rows[0]["SentDate"].ToString());
                objVInvoiceProforma.Conformed = Convert.ToBoolean(table.Rows[0]["Conformed"].ToString());
                objVInvoiceProforma.ConformedDate = Convert.ToDateTime(table.Rows[0]["ConformedDate"].ToString());
                objVInvoiceProforma.DeliveryDate = Convert.ToDateTime(table.Rows[0]["DeliveryDate"].ToString());
                objVInvoiceProforma.chkCST = Convert.ToBoolean(table.Rows[0]["IsFormC"].ToString());
                objVInvoiceProforma.chkFormH = Convert.ToBoolean(table.Rows[0]["IsFormH"].ToString());

                objVInvoiceProforma.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
                //objVInvoiceProforma.PoNo = Convert.ToInt16(table.Rows[0]["PoNo"].ToString());
               
            }
            return objVInvoiceProforma;
        }

        public DataTable GetGridInvoiceProforma(string tPOId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from ProformaInvSub where PInvId = " + tPOId + "");
            return table;
        }

        public DataTable LoadDrwCodeDescriptionDetls(int tItemId)
        {            
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName from Item where ItemId=" + tItemId + "");          
            return table;
        }

        public clsVInvoiceProforma GetQuoteMaster(int tQuoteId)
        {        
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from Quote where QuoteId=" + tQuoteId + "");

            clsVInvoiceProforma objVInvoiceProforma = new clsVInvoiceProforma();
            if (table.Rows.Count > 0)
            {
                objVInvoiceProforma.QuoteDate = Convert.ToDateTime(table.Rows[0]["QuoteDate"].ToString());
            }

            return objVInvoiceProforma;
        }

        
        public bool DeleteInvoiceProforma(string tPOId, DataTable tTable)
        {
            string tQuery = "";

            tQuery = " delete from ProformaInvSub where PInvId = " + tPOId + "";
            General.Execute_Query(tQuery);

            //foreach (DataRow dRow in tTable.Rows)
            //{
            //    tQuery = "";
            //    //tQuery = " update QuoteSub set QuoteTally=False where QuoteId= " + tQuoteId + " And ItemId = " + dRow["ItemId"] + "";
            //    General.Execute_Query(tQuery);
            //}

            tQuery = "";
            tQuery = " delete from [ProformaInv] where PInvId = " + tPOId + "";
            return (General.Execute_Query(tQuery));
        }


    }
}
