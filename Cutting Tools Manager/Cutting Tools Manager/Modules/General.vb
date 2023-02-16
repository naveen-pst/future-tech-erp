Imports eTrans
Imports MySql.Data.MySqlClient
Imports System
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Namespace Modules
    Public Class General
        'Variables
        Public Shared EditTool As Boolean


        ' Methods
        Public Shared Function cal_days_Present(ByVal tVal As String) As Double
            Dim num As Double = 0
            Dim strArray As String() = New String(tVal.Length - 1) {}
            Dim i As Integer
            For i = 0 To tVal.Length - 1
                strArray(i) = tVal.Chars(i).ToString
            Next i
            If (tVal.Length = 0) Then
                Return 0
            End If
            Dim str As String
            For Each str In strArray
                If str.Contains("P") Then
                    num += 1
                ElseIf (str.Contains("N") OrElse str.Contains("M")) Then
                    num = (num + 0.5)
                End If
            Next
            Return num
        End Function

        Public Shared Function cal_Leave_days(ByVal tVal As String) As Double
            Dim num As Double = 0
            Dim strArray As String() = New String(tVal.Length - 1) {}
            Dim i As Integer
            For i = 0 To tVal.Length - 1
                strArray(i) = tVal.Chars(i).ToString
            Next i
            If (tVal.Length = 0) Then
                Return 0
            End If
            Dim str As String
            For Each str In strArray
                If str.Contains("L") Then
                    num += 1
                ElseIf str.Contains("M") Then
                    num = (num + 0.5)
                End If
            Next
            Return num
        End Function

        Public Shared Function cal_OT_Hrs(ByVal OTstr As String) As Double
            Dim num3 As Integer
            Dim ch As Char
            Dim num As Double = 0
            Dim str As String = Nothing
            Dim str2 As String = Nothing
            Dim str3 As String = Nothing
            Dim num2 As Double = 0
            num = 0
            If (OTstr.Length = 0) Then
                Return 0
            End If
            num3 = 0
            Do While (num3 <= 40)
                ch = ","c
                str = General.Str_Split_Using_Separator(OTstr, ch, num3)
                str2 = General.Str_Split_Using_Separator(str, "."c, 1)
                If (str2 = String.Empty) Then
                    str2 = "0"
                End If
                If String.IsNullOrEmpty(str) Then
                    Exit Do
                End If
                num = Convert.ToDouble(CDbl((num + Convert.ToDouble(str2))))
                num3 += 1
            Loop
            Dim num4 As Double = Convert.ToDouble(CDbl((num / 60)))
            If (num4 > 1) Then
                num4 = Convert.ToInt16(num4)
            Else
                num4 = 0
            End If
            num2 = (Convert.ToDouble(CDbl((num Mod 60))) / 100)
            num = Convert.ToDouble(CDbl((num4 + num2)))
            num3 = 0
            Do While (num3 <= 40)
                ch = ","c
                str = General.Str_Split_Using_Separator(OTstr, ch, num3)
                str3 = General.Str_Split_Using_Separator(str, "."c, 0)
                If String.IsNullOrEmpty(str) Then
                    Return num
                End If
                num = Convert.ToDouble(CDbl((num + Convert.ToDouble(str3))))
                num3 += 1
            Loop
            Return num
        End Function

        Public Shared Function cal_OT_Hrs_Old(ByVal OTstr As String) As Double
            Dim num As Double = 0
            Dim str As String = Nothing
            num = 0
            If (OTstr.Length = 0) Then
                Return 0
            End If
            Dim i As Integer = 0
            Do While (i <= 40)
                Dim sep As Char = ","c
                str = General.Str_Split_Using_Separator(OTstr, sep, i)
                If String.IsNullOrEmpty(str) Then
                    Return num
                End If
                num = Convert.ToDouble(CDbl((num + Convert.ToDouble(str))))
                i += 1
            Loop
            Return num
        End Function

        Public Shared Function Chk_Rec_Exist(ByVal tQuery As String) As Boolean
            Dim adapter As New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
            Dim dataTable As New DataTable
            adapter.Fill(dataTable)
            If dataTable.Rows.Count = 0 Then
                Return False
            ElseIf dataTable.Rows.Item(0).Item(0).ToString = "" Then
                Return False
            ElseIf (Convert.ToInt32(dataTable.Rows.Item(0).Item(0).ToString) = 0) Then
                Return False
            End If
            Return True
        End Function

        Public Shared Function Clear_Grid(ByVal tTableName As String, ByVal tFieldName As String) As DataTable
            Dim adapter As New MySqlDataAdapter(String.Concat(New String() {"select * from ", tTableName, " where ", tFieldName, " =0"}), ModConnection.GeneraloCon)
            Dim dataTable As New DataTable
            adapter.Fill(dataTable)
            Return dataTable
        End Function

        Public Shared Sub ClearControls(ByVal control As Control)
            Dim result As Decimal = 0
            Dim control2 As Control
            For Each control2 In control.Controls
                If TypeOf control2 Is TextBox Then
                    If Decimal.TryParse(control2.Text, result) Then
                        control2.Text = "0"
                    Else
                        DirectCast(control2, TextBox).Clear()
                    End If
                End If
                If TypeOf control2 Is ListBox Then
                    DirectCast(control2, ListBox).DataSource = Nothing
                End If
                If TypeOf control2 Is DateTimePicker Then
                    DirectCast(control2, DateTimePicker).Value = DateTime.Now
                End If
                If TypeOf control2 Is ComboBox Then
                    DirectCast(control2, ComboBox).SelectedIndex = -1
                End If
                If TypeOf control2 Is CheckBox Then
                    DirectCast(control2, CheckBox).Checked = False
                End If
                If TypeOf control2 Is RadioButton Then
                    DirectCast(control2, RadioButton).Checked = False
                End If
                If control2.HasChildren Then
                    General.ClearControls(control2)
                End If
            Next
        End Sub

        Public Shared Sub ClearDatetimePicker(ByVal tTextBox As DateTimePicker)
            Dim str As String = tTextBox.Text.ToString
            tTextBox.Format = DateTimePickerFormat.Custom
            tTextBox.CustomFormat = " "
        End Sub

        Public Shared Sub CloseForm(ByVal myFormControl As Form)
            myFormControl.Close()
        End Sub

        Public Shared Function disp_Alt_Qty(ByVal tItemId As Integer, ByVal AltQty As Integer, ByVal flag As Boolean) As Integer
            flag = True
            If flag Then
                Return (AltQty * General.Retrieve_Id(("select  UnitConvert from Item where itemid=" & tItemId)))
            End If
            Return (AltQty * (1 / General.Retrieve_Id(("select  UnitConvert from Item where itemid=" & tItemId))))
        End Function

        Public Shared Function Execute_Query(ByVal tQuery As String) As Boolean
            Dim flag As Boolean
            Dim command As New MySqlCommand
            Dim transaction As MySqlTransaction = Nothing
            Try
                transaction = ModConnection.GeneraloCon.BeginTransaction
                Dim num As Integer = New MySqlCommand(tQuery, ModConnection.GeneraloCon, transaction).ExecuteNonQuery
                transaction.Commit()
                If (num = 0) Then
                    Return False
                End If
                Return True
            Catch exception As Exception
                MessageBox.Show(exception.Message)
                transaction.Rollback()
                flag = False
            Finally
                transaction.Dispose()
            End Try
            Return flag
        End Function

        Public Shared Sub Get_DBRec_BindGrid(ByVal tDataGrid As DataGridView, ByVal tQuery As String)
            Dim adapter As New MySqlDataAdapter()
            Dim table As New DataTable()
            adapter = New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
            adapter.Fill(table)
            tDataGrid.DataSource = table
        End Sub


        Public Shared Function Get_DBRec_Details(ByVal tQuery As String) As DataTable
            Dim adapter As New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
            Dim dataTable As New DataTable
            adapter.Fill(dataTable)
            Return dataTable
        End Function

        Public Shared Function get_FinYear(ByVal Dt As DateTime) As Integer
            Dim time As DateTime = Dt
            If (Dt.Month > 3) Then
                Return Dt.Year
            End If
            Return (Dt.Year - 1)
        End Function

        Public Shared Function Get_New_DCNo(ByVal tTableName As String) As Integer
            Dim num As Integer = 0
            Dim num2 As Integer = 0
            Dim s As String = ""
            Dim num3 As Integer = General.get_FinYear(DateTime.Now)
            Dim num4 As Integer = (num3 + 1)
            'Select Case HomePage.BookTypeDC
            '    Case 1
            '        Select Case tTableName.ToUpper
            '            Case "DCINV"
            '                If General.Chk_Rec_Exist(("select count(*) from " & tTableName)) Then
            '                    s = General.Retrieve_Name(String.Concat(New Object() {"SELECT dcno from dcinv where dcinvid=(select max(dcinvid) from dcinv where dcinv = False and dcdate between #4/1/", num3, "# and #3/31/", num4, " 23:59#)"}))
            '                End If
            '                If (s = "") Then
            '                    num = 0
            '                Else
            '                    num = Integer.Parse(s)
            '                End If
            '                GoTo Label_0657
            '            Case "DCOUTGOINGINV"
            '                If General.Chk_Rec_Exist(("select count(*) from " & tTableName)) Then
            '                    s = General.Retrieve_Name(String.Concat(New Object() {"SELECT dcno from dcOUTGOINGinv where dcid=(select max(dcid) from dcoutgoinginv where dcdate between #4/1/", num3, "# and #3/31/", num4, " 23:59#)"}))
            '                End If
            '                If (s = "") Then
            '                    num = 0
            '                Else
            '                    num = Integer.Parse(s)
            '                End If
            '                GoTo Label_0657
            '            Case "DCSUBCONOUTGOING"
            '                If General.Chk_Rec_Exist(("select count(*) from " & tTableName)) Then
            '                    s = General.Retrieve_Name(String.Concat(New Object() {"SELECT dcno from dcsubconOUTGOING where dcid=(select max(dcid) from dcsubconOUTGOING where dcdate between #4/1/", num3, "# and #3/31/", num4, " 23:59#)"}))
            '                End If
            '                If (s = "") Then
            '                    num = 0
            '                Else
            '                    num = Integer.Parse(s)
            '                End If
            '                GoTo Label_0657
            '        End Select
            '        Exit Select
            '    Case 2
            '        Select Case tTableName.ToUpper
            '            Case "DCINV"
            '                If General.Chk_Rec_Exist("select count(*) from dcinv") Then
            '                    s = General.Retrieve_Name(String.Concat(New Object() {"SELECT dcno from dcinv where dcinvid=(select max(dcinvid) from dcinv where dcdate between #4/1/", num3, "# and #3/31/", num4, " 23:59#)"}))
            '                End If
            '                If (s = "") Then
            '                    num = 0
            '                Else
            '                    num = Integer.Parse(s)
            '                End If
            '                If General.Chk_Rec_Exist("select count(*) from DCOUTGOINGINV") Then
            '                    s = General.Retrieve_Name(String.Concat(New Object() {"SELECT dcno from dcOUTGOINGinv where dcid=(select max(dcid) from dcoutgoinginv where dcdate between #4/1/", num3, "# and #3/31/", num4, " 23:59#)"}))
            '                End If
            '                If (s = "") Then
            '                    num2 = 0
            '                Else
            '                    num2 = Integer.Parse(s)
            '                End If
            '                If (num2 > num) Then
            '                    num = num2
            '                End If
            '                GoTo Label_0657
            '            Case "DCOUTGOINGINV"
            '                If General.Chk_Rec_Exist("select count(*) from DCOUTGOINGINV") Then
            '                    s = General.Retrieve_Name(String.Concat(New Object() {"SELECT dcno from dcOUTGOINGinv where dcid=(select max(dcid) from dcoutgoinginv where dcdate between #4/1/", num3, "# and #3/31/", num4, " 23:59#)"}))
            '                End If
            '                If (s = "") Then
            '                    num = 0
            '                Else
            '                    num = Integer.Parse(s)
            '                End If
            '                If General.Chk_Rec_Exist("select count(*) from dcinv") Then
            '                    s = General.Retrieve_Name(String.Concat(New Object() {"SELECT dcno from dcinv where dcinvid=(select max(dcinvid) from dcinv where dcdate between #4/1/", num3, "# and #3/31/", num4, " 23:59#)"}))
            '                End If
            '                If (s = "") Then
            '                    num2 = 0
            '                Else
            '                    num2 = Integer.Parse(s)
            '                End If
            '                If (num2 > num) Then
            '                    num = num2
            '                End If
            '                GoTo Label_0657
            '            Case "DCSUBCONOUTGOING"
            '                If General.Chk_Rec_Exist("select count(*) from dcsubconOUTGOING") Then
            '                    s = General.Retrieve_Name(String.Concat(New Object() {"SELECT dcno from dcsubconOUTGOING where dcid=(select max(dcid) from dcsubconOUTGOING where dcdate between #4/1/", num3, "# and #3/31/", num4, " 23:59#)"}))
            '                End If
            '                If (s = "") Then
            '                    num = 0
            '                Else
            '                    num = Integer.Parse(s)
            '                End If
            '                GoTo Label_0657
            '        End Select
            '        Exit Select
            '    Case 3
            '        If General.Chk_Rec_Exist("select count(*) from DCINV") Then
            '            s = General.Retrieve_Name(String.Concat(New Object() {"SELECT dcno from dcinv where dcinvid=(select max(dcinvid) from dcinv where dcdate between #4/1/", num3, "# and #3/31/", num4, " 23:59#)"}))
            '        End If
            '        If (s = "") Then
            '            num = 0
            '        Else
            '            num = Integer.Parse(s)
            '        End If
            '        If General.Chk_Rec_Exist("select count(*) from DCOUTGOINGINV") Then
            '            s = General.Retrieve_Name(String.Concat(New Object() {"SELECT dcno from dcOUTGOINGinv where dcid=(select max(dcid) from dcoutgoinginv where dcdate between #4/1/", num3, "# and #3/31/", num4, " 23:59#)"}))
            '        End If
            '        If (s = "") Then
            '            num2 = 0
            '        Else
            '            num2 = Integer.Parse(s)
            '        End If
            '        If (num2 > num) Then
            '            num = num2
            '        End If
            '        If General.Chk_Rec_Exist("select count(*) from DCSUBCONOUTGOING") Then
            '            s = General.Retrieve_Name(String.Concat(New Object() {"SELECT dcno from dcsubconOUTGOING where dcid=(select max(dcid) from dcsubconOUTGOING where dcdate between #4/1/", num3, "# and #3/31/", num4, " 23:59#)"}))
            '        End If
            '        If (s = "") Then
            '            num2 = 0
            '        Else
            '            num2 = Integer.Parse(s)
            '        End If
            '        If (num2 > num) Then
            '            num = num2
            '        End If
            '        Exit Select
            'End Select
Label_0657:
            'num += 1
            'If (num = 1) Then
            '    MessageBox.Show(Form.ActiveForm, String.Concat(New Object() {"You are about to start New Records for this FINANCIAL YEAR ", num3, "-", num4}), "eTrans - Alert", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1)
            'End If
            'If (Convert.ToInt32(Variabl.gFinacialyear.Substring(0, 4)) <> num3) Then
            '    MessageBox.Show(Form.ActiveForm, " !!!  STOP PROCEEDING FURTHER --- Please Read the Following  !!!  We recommend you to close this software and Proceed with 'MaintainFinYear.Exe' Software Kit supplied along with this e-Trans Software", "eTrans - Alert", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1)
            'End If
            'Return num
        End Function

        Public Shared Function Get_New_Id(ByVal tTableName As String, ByVal tFieldName As String) As String
            Dim cmdSQL As New MySqlCommand()
            Dim adapter As New MySqlDataAdapter()
            Dim table As New DataTable()
            Dim tQuery As String = ""
            Dim tReturn As String = ""

            tQuery = "select max(" + tFieldName + ") + 1  from " + tTableName + ""

            adapter = New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
            If General.Chk_Rec_Exist(tQuery) = True Then
                adapter.Fill(table)

                Dim tObject As Object = table.Rows(0)(0)

                If tObject.ToString() = "" Then
                    tReturn = "1"
                Else
                    tReturn = table.Rows(0)(0).ToString()
                End If
            Else
                tReturn = "1"
            End If


            Return (tReturn)
        End Function

        Public Shared Function Get_New_InvoiceNo(ByVal tTableName As String, ByVal tFieldName As String) As Integer
            Dim num As Integer = 0
            Dim num3 As Integer = General.get_FinYear(DateTime.Now)
            Dim num4 As Integer = (num3 + 1)
            'Select Case HomePage.BookTypeINV
            '    Case 1
            '        If General.Chk_Rec_Exist("select count(*) from DCINV") Then
            '            num = Convert.ToInt16(General.Retrieve_Id(String.Concat(New Object() {"SELECT max(invno) from dcinv where  invdate=(select max(invdate) from dcinv where invno is not null and InvNo<>'Nil' and IsProforma<>True and invdate between #4/1/", num3, "# and #3/31/", num4, " 23:59#)"})))
            '        End If
            '        If General.Chk_Rec_Exist("select count(*) from DCOUTGOINGINV") Then
            '            Dim str As String = General.Retrieve_Name(String.Concat(New Object() {"SELECT max(invno) from dcOUTGOINGinv where  invdate=(select max(invdate) from dcoutgoinginv where invno is not null and InvNo<>'Nil' and invdate between #4/1/", num3, "# and #3/31/", num4, " 23:59#)"}))
            '            If (str = "") Then
            '                str = "0"
            '            End If
            '            Dim num2 As Integer = Convert.ToInt16(str)
            '            If (num2 > num) Then
            '                num = num2
            '            End If
            '        End If
            '        Exit Select
            '    Case 2
            '        Select Case tTableName.ToUpper
            '            Case "DCINV"
            '                If General.Chk_Rec_Exist("select count(*) from DCINV") Then
            '                    num = Convert.ToInt16(General.Retrieve_Name(String.Concat(New Object() {"SELECT max(invno) from dcinv where invdate=(select max(invdate) from dcinv where invno is not null and InvNo<>'Nil' and invdate between #4/1/", num3, "# and #3/31/", num4, " 23:59#)"})))
            '                End If
            '                GoTo Label_0216
            '            Case "DCOUTGOINGINV"
            '                If General.Chk_Rec_Exist("select count(*) from DCOUTGOINGINV") Then
            '                    num = Convert.ToInt16(General.Retrieve_Name(String.Concat(New Object() {"SELECT max(invno) from dcOUTGOINGinv where  invdate=(select max(invdate) from dcoutgoinginv where invno is not null and InvNo<>'Nil' and invdate between #4/1/", num3, "# and #3/31/", num4, " 23:59#)"})))
            '                End If
            '                GoTo Label_0216
            '        End Select
            '        Exit Select
            'End Select
Label_0216:
            'num += 1
            'If (num = 1) Then
            '    MessageBox.Show(Form.ActiveForm, String.Concat(New Object() {"You are about to start New Records for this FINANCIAL YEAR ", num3, "-", num4}), "eTrans - Alert", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1)
            'End If
            'If (Convert.ToInt32(Variabl.gFinacialyear.Substring(0, 4)) <> num3) Then
            '    MessageBox.Show(Form.ActiveForm, " !!!  STOP PROCEEDING FURTHER --- Please Read the Following  !!!  We recommend you to close this software and Proceed with 'MaintainFinYear.Exe' Software Kit supplied along with this e-Trans Software", "eTrans - Alert", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1)
            'End If
            'Return num
        End Function

        Public Shared Function Get_Pfx_IndentNo(ByVal tTableName As String, ByVal tFieldName As String) As String
            'Dim cmdSQL As New MySqlCommand()
            'Dim adapter As New MySqlDataAdapter()
            'Dim table As New DataTable()
            'Dim tQuery As String = ""

            'Dim iCode As Integer = 0

            'Dim tNewCode As String = ""

            'tQuery = "select isnull( max( convert(int,substring(" + tFieldName + ",9,5)) ),0)+1 as GenNewCode from " + tTableName + "  where Finacialyear =  '" + Variabl.gFinacialyear + "'"
            'adapter = New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
            'adapter.Fill(table)

            'iCode = Convert.ToInt16(table.Rows(0)("GenNewCode").ToString())

            'If iCode < 10 Then
            '    tNewCode = "0000" + iCode.ToString()
            'ElseIf iCode >= 10 AndAlso iCode < 100 Then
            '    tNewCode = "000" + iCode.ToString()
            'ElseIf iCode >= 100 AndAlso iCode < 1000 Then
            '    tNewCode = "00" + iCode.ToString()
            'ElseIf iCode >= 1000 AndAlso iCode < 10000 Then
            '    tNewCode = "0" + iCode.ToString()
            'ElseIf iCode >= 10000 AndAlso iCode < 100000 Then
            '    tNewCode = iCode.ToString()
            'End If
            'Return (tNewCode)
        End Function

        Public Shared Function GetPfx_FrmMaster(ByVal tTableName As String, ByVal tFieldName As String) As String
            Dim cmdSQL As New MySqlCommand()
            Dim adapter As New MySqlDataAdapter()
            Dim table As New DataTable()
            Dim tQuery As String = ""

            tQuery = "select " + tFieldName + " as Pfx from " + tTableName + " "
            adapter = New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
            adapter.Fill(table)

            Return (table.Rows(0)("Pfx").ToString())
        End Function

        Public Shared Sub GetTextFromList(ByVal lstList As ListBox, ByVal txtText As TextBox)
            Try
                If ((lstList.Items.Count > 0) AndAlso (txtText.Text.Trim.Length > 0)) Then
                    lstList.Visible = True
                    Dim length As Integer = txtText.Text.Length
                    Dim i As Integer = 0
                    Do While (i <= (lstList.Items.Count - 1))
                        lstList.SelectedIndex = i
                        Dim text As String = lstList.Text
                        Dim num3 As Integer = [text].Length
                        If (length <= num3) Then
                            If ([text].Substring(0, length).ToLower = txtText.Text.ToLower) Then
                                lstList.SelectedIndex = i
                                Return
                            End If
                            lstList.SelectedIndex = -1
                        Else
                            lstList.SelectedIndex = -1
                        End If
                        i += 1
                    Loop
                Else
                    lstList.Visible = False
                End If
            Catch exception As Exception
                MessageBox.Show(exception.Message)
            End Try
        End Sub

        Public Shared Function Grid_ItemDetls(ByVal tDrwItemCode As String) As DataTable
            Dim tQuery As String = ""
            Dim table As New DataTable()
            Dim adapter As New MySqlDataAdapter()
            tQuery = "select ItemId,ItemName,MeasureUnit,Rate from Item where Itemcode= '" + tDrwItemCode.Replace("'", "''") + "'"
            adapter = New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
            adapter.Fill(table)
            Return table
        End Function

        Public Shared Function GridChk_Dupl_Item(ByVal dGridDetails As DataGridView, ByVal Col As String) As Boolean
            Return True
        End Function

        Public Shared Function GridChk_RowQty_OK_if_red(ByVal tDataGrid As DataGridView, ByVal Co1 As String, ByVal Co2 As String) As Boolean
            Dim i As Integer
            For i = 1 To tDataGrid.Rows.Count - 1
                If (tDataGrid.Rows.Item(i).Cells.Item(Co1).Style.BackColor = Color.Red) Then
                    Dim num2 As Decimal = Convert.ToDecimal(tDataGrid.Rows.Item(i).Cells.Item(Co1).Value)
                    Dim num3 As Decimal = Convert.ToDecimal(tDataGrid.Rows.Item(i).Cells.Item(Co2).Value)
                    If (Convert.ToDecimal(tDataGrid.Rows.Item(i).Cells.Item(Co1).Value) > Convert.ToDecimal(tDataGrid.Rows.Item(i).Cells.Item(Co2).Value)) Then
                        MessageBox.Show(Form.ActiveForm, String.Concat(New Object() {"In Row: ", i, " , Qty should not be greater than ", tDataGrid.Rows.Item(i).Cells.Item(Co2).Value}), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1)
                        Return False
                    End If
                End If
            Next i
            Return True
        End Function

        Public Shared Function GridChk_RowQty_OK_with_StockPO(ByVal tDataGrid As DataGridView, ByVal Co1 As String, ByVal Co2 As String) As Boolean
            Dim i As Integer
            For i = 1 To tDataGrid.Rows.Count - 1
                If (Convert.ToDecimal(tDataGrid.Rows.Item(i).Cells.Item(Co1).Value) > Convert.ToDecimal(tDataGrid.Rows.Item(i).Cells.Item(Co2).Value)) Then
                    MessageBox.Show(Form.ActiveForm, String.Concat(New Object() {"In Row: ", i, " , Qty should not be greater than ", tDataGrid.Rows.Item(i).Cells.Item(Co2).Value}), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1)
                    Return False
                End If
            Next i
            Return True
        End Function

        Public Shared Sub Insert_Update_Delete(ByVal tQuery As String)
            Dim cmdSQL As New MySqlCommand()
            Dim tMySqlTransaction As MySqlTransaction = Nothing

            Try
                tMySqlTransaction = ModConnection.GeneraloCon.BeginTransaction()

                cmdSQL = New MySqlCommand(tQuery, ModConnection.GeneraloCon, tMySqlTransaction)
                cmdSQL.ExecuteNonQuery()

                tMySqlTransaction.Commit()
            Catch ee As Exception
                MessageBox.Show(ee.Message)
                tMySqlTransaction.Rollback()
            Finally
                tMySqlTransaction.Dispose()
            End Try
        End Sub

        Public Shared Sub Load_Combo(ByVal tComboBox As ComboBox, ByVal tQuery As String)
            Try
                Dim command As New MySqlCommand
                Dim adapter As New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
                Dim dataTable As New DataTable
                adapter.Fill(dataTable)
                tComboBox.DataSource = dataTable
                tComboBox.DisplayMember = dataTable.Columns.Item(1).Caption.ToString
                tComboBox.ValueMember = dataTable.Columns.Item(0).Caption.ToString
                tComboBox.SelectedIndex = -1
            Catch exception As Exception
                MessageBox.Show(exception.Message)
            End Try
        End Sub

        Public Shared Sub Load_Combo1(ByVal tComboBox As ComboBox, ByVal tQuery As String)
            Try
                Dim command As New MySqlCommand
                Dim adapter As New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
                Dim dataTable As New DataTable
                adapter.Fill(dataTable)
                tComboBox.DataSource = dataTable
                tComboBox.DisplayMember = dataTable.Columns.Item(0).Caption.ToString
                tComboBox.SelectedIndex = -1
            Catch exception As Exception
                MessageBox.Show(exception.Message)
            End Try
        End Sub

        Public Shared Sub Load_Combo2(ByVal tComboBox As ComboBox, ByVal tQuery As String)
            Try
                Dim command As New MySqlCommand
                Dim adapter As New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
                Dim dataTable As New DataTable
                adapter.Fill(dataTable)
                tComboBox.DataSource = dataTable
                tComboBox.DisplayMember = dataTable.Columns.Item(1).Caption.ToString
                tComboBox.ValueMember = dataTable.Columns.Item(0).Caption.ToString
                tComboBox.SelectedIndex = -1
            Catch exception As Exception
                MessageBox.Show(exception.Message)
            End Try
        End Sub
        Public Shared Sub Load_ComboBox_DispNValue(tQuery As String, cmbBox As ComboBox, DisplayMember As String, ValueMember As String)
            Dim adapter As New MySqlDataAdapter()
            Dim table As New DataTable()

            adapter = New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
            table = New DataTable()
            adapter.Fill(table)

            cmbBox.DataSource = table
            cmbBox.DisplayMember = DisplayMember
            cmbBox.ValueMember = ValueMember
            cmbBox.SelectedIndex = -1
        End Sub
        Public Shared Sub Load_GridCombo(ByVal tComboBox As DataGridViewComboBoxColumn, ByVal tQuery As String)
            Try
                Dim command As New MySqlCommand
                Dim adapter As New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
                Dim dataTable As New DataTable
                adapter.Fill(dataTable)
                tComboBox.DataSource = dataTable
                tComboBox.DisplayMember = dataTable.Columns.Item(1).Caption.ToString
                tComboBox.ValueMember = dataTable.Columns.Item(0).Caption.ToString
            Catch exception As Exception
                MessageBox.Show(exception.Message)
            End Try
        End Sub

        Public Shared Sub Load_GridCombo1(ByVal tComboBox As DataGridViewComboBoxColumn, ByVal tQuery As String)
            Try
                Dim command As New MySqlCommand
                Dim adapter As New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
                Dim dataTable As New DataTable
                adapter.Fill(dataTable)
                tComboBox.DataSource = dataTable
                tComboBox.DisplayMember = dataTable.Columns.Item(0).Caption.ToString
            Catch exception As Exception
                MessageBox.Show(exception.Message)
            End Try
        End Sub

        Public Shared Sub Load_List(ByVal tListBox As ListBox, ByVal tQuery As String)
            Try
                Dim command As New MySqlCommand
                Dim adapter As New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
                Dim dataTable As New DataTable
                adapter.Fill(dataTable)
                tListBox.DataSource = dataTable
                tListBox.DisplayMember = dataTable.Columns.Item(1).Caption.ToString
                tListBox.ValueMember = dataTable.Columns.Item(0).Caption.ToString
            Catch exception As Exception
                MessageBox.Show(exception.Message)
            End Try
        End Sub

        Public Shared Sub Load_List1(ByVal tListBox As ListBox, ByVal tQuery As String)
            Try
                Dim command As New MySqlCommand
                Dim adapter As New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
                Dim dataTable As New DataTable
                adapter.Fill(dataTable)
                tListBox.DataSource = dataTable
                tListBox.DisplayMember = dataTable.Columns.Item(0).Caption.ToString
            Catch exception As Exception
                MessageBox.Show(exception.Message)
            End Try
        End Sub

        Public Shared Function ReplStr(ByVal sSrcStr As String, ByVal sFind As String, ByVal sReplaceWith As String) As String
            Dim index As Long = 1
            Dim length As Long = sReplaceWith.Length
            Do While (index > 0)
                index = sSrcStr.IndexOf(sFind)
                If (index > 0) Then
                    Dim num3 As Integer = Convert.ToInt16(CLng((index - 1)))
                    Dim startIndex As Integer = Convert.ToInt16(CLng((index + sFind.Length)))
                    sSrcStr = (sSrcStr.Substring(0, num3) & sReplaceWith & sSrcStr.Substring(startIndex))
                    index = (index + length)
                End If
            Loop
            Return sSrcStr
        End Function

        Public Shared Function Retrieve_Date(ByVal tTableName As String, ByVal tFieldName As String) As String
            Dim cmdSQL As New MySqlCommand()
            Dim adapter As New MySqlDataAdapter()
            Dim table As New DataTable()
            Dim tQuery As String = ""

            tQuery = "select max(" + tFieldName + ") from " + tTableName + ""
            adapter = New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
            adapter.Fill(table)

            Dim tvar As DateTime
            Dim tmptvar = ""
            If table.Rows(0)(0).ToString() = "" Then
                tvar = DateTime.Now
                tmptvar = tvar.ToString("d")
            Else
                tvar = Convert.ToDateTime(table.Rows(0)(0))
                tmptvar = tvar.ToString("d")
            End If
            Return (tmptvar)
        End Function

        Public Shared Function Retrieve_Decimal(ByVal tQuery As String) As Decimal
            Dim num As Decimal = 0
            Dim adapter As New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
            Dim dataTable As New DataTable
            adapter.Fill(dataTable)
            If (dataTable.Rows.Count > 0) Then
                Dim obj2 As Object = dataTable.Rows.Item(0).Item(0)
                If (obj2.ToString = "") Then
                    Return 0
                End If
                If (dataTable.Rows.Count > 0) Then
                    num = Convert.ToDecimal(dataTable.Rows.Item(0).Item(0).ToString)
                End If
            End If
            Return num
        End Function

        Public Shared Function Retrieve_Double(ByVal tQuery As String) As Double
            Dim num As Double = 0
            Dim adapter As New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
            Dim dataTable As New DataTable
            adapter.Fill(dataTable)
            If (dataTable.Rows.Count > 0) Then
                Dim obj2 As Object = dataTable.Rows.Item(0).Item(0)
                If (obj2.ToString = "") Then
                    Return 0
                End If
                If (dataTable.Rows.Count > 0) Then
                    num = Convert.ToDouble(dataTable.Rows.Item(0).Item(0).ToString)
                End If
            End If
            Return num
        End Function
        'Returns ItemId given ItemCode
        Public Shared Function Retrieve_ItemId_On_ItemCode(ByVal tItemCode As String) As Integer
            Dim num As Integer = 0
            Dim adapter As New MySqlDataAdapter("Select ItemId from Item Where ItemCode='" & tItemCode & "'", ModConnection.GeneraloCon)
            Dim dataTable As New DataTable
            adapter.Fill(dataTable)
            If (dataTable.Rows.Count > 0) Then
                Dim obj2 As Object = dataTable.Rows.Item(0).Item(0)
                If (obj2.ToString = "") Then
                    Return 0
                End If
                If (dataTable.Rows.Count > 0) Then
                    num = Convert.ToInt32(dataTable.Rows.Item(0).Item(0).ToString)
                End If
            End If
            Return num
        End Function

        Public Shared Function Retrieve_ItemCode_On_ItemId(ByVal tItemId As Integer) As String
            Dim num As Integer = 0
            Dim adapter As New MySqlDataAdapter("Select ItemCode from Item Where ItemId=" & tItemId, ModConnection.GeneraloCon)
            Dim dataTable As New DataTable
            adapter.Fill(dataTable)
            If (dataTable.Rows.Count > 0) Then
                Dim obj2 As Object = dataTable.Rows.Item(0).Item(0)
                If (obj2.ToString = "") Then
                    Return 0
                End If
                If (dataTable.Rows.Count > 0) Then
                    num = Convert.ToInt32(dataTable.Rows.Item(0).Item(0).ToString)
                End If
            End If
            Return num
        End Function

        Public Shared Function Retrieve_Id(ByVal tQuery As String) As Integer
            Dim num As Integer = 0
            Dim adapter As New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
            Dim dataTable As New DataTable
            adapter.Fill(dataTable)
            If (dataTable.Rows.Count > 0) Then
                Dim obj2 As Object = dataTable.Rows.Item(0).Item(0)
                If (obj2.ToString = "") Then
                    Return 0
                End If
                If (dataTable.Rows.Count > 0) Then
                    num = Convert.ToInt32(dataTable.Rows.Item(0).Item(0).ToString)
                End If
            End If
            Return num
        End Function

        Public Shared Function Retrieve_Boolean(ByVal tQuery As String) As Boolean
            Dim TId As Boolean
            Dim adapter As New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
            Dim dataTable As New DataTable
            adapter.Fill(dataTable)
            If (dataTable.Rows.Count > 0) Then
                Dim obj2 As Object = dataTable.Rows.Item(0).Item(0)
                If (Convert.ToBoolean(obj2) = False) Then
                    TId = False
                End If
                If (dataTable.Rows.Count > 0) Then
                    TId = Convert.ToBoolean(dataTable.Rows.Item(0).Item(0).ToString)
                End If
            End If
            Return TId
        End Function


        Public Shared Function Retrieve_Name(ByVal tQuery As String) As String
            Dim str As String = ""
            Dim adapter As New MySqlDataAdapter(tQuery, ModConnection.GeneraloCon)
            Dim dataTable As New DataTable
            adapter.Fill(dataTable)
            If (dataTable.Rows.Count > 0) Then
                str = dataTable.Rows.Item(0).Item(0).ToString
            End If
            Return str
        End Function

        Public Shared Function RetrieveMax_Minyr(ByVal tQuery As String) As Integer
            Dim MaxMinyr As Integer = 0

            Dim adapter As New MySqlDataAdapter()
            'string tQuery = "select Max(" + tFieldName + ") as MinYear from " + tTableName + "";

            Dim table As New DataTable()
            adapter = New MySqlDataAdapter(tQuery, ModConnection.DBStartoCon)
            adapter.Fill(table)
            If table.Rows.Count > 0 Then
                MaxMinyr = Convert.ToInt32(table.Rows(0)(0).ToString())
            End If
            Return MaxMinyr
        End Function

        Public Shared Sub SetListText(ByVal lst As ListBox, ByVal txt As TextBox)
            If (lst.SelectedIndex <> -1) Then
                txt.Text = lst.Text
            Else
                txt.Text = ""
                txt.Focus()
            End If
            SendKeys.Send("{End}")
            lst.Visible = False
        End Sub

        Public Shared Function Str_Split_Using_Separator(ByVal Src_Str As String, ByVal sep As Char, ByVal pos As Integer) As String
            Try
                Return Src_Str.Split(New Char() {sep})(pos)
            Catch exception As Exception
                Return ""
            End Try
        End Function

        Public Shared Function Write_Money_In_Words(ByVal Val As Double) As String
            'Dim english As New NumberToEnglish
            'Return english.changeCurrencyToWords(Val)
        End Function

    End Class
End Namespace

