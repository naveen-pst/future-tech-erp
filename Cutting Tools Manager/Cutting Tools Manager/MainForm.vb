Imports Modules
Public Class MainForm
    Private Sub New_Tool_Click(sender As Object, e As EventArgs) Handles New_Item.Click
        If MsgBox("ARE YOU SURE TO CREATE A NEW TOOL IN THE TOOLS MASTER ?", vbYesNo, "CONFIRM") = vbNo Then
            Exit Sub
        End If

        Modules.General.EditTool = False
        New_Item_Radio.Checked = True
        'Type_Select.Show()
        Me.Hide()
        New_Tool_Form.Show()
    End Sub

    Private Sub Stock_Entry_Click(sender As Object, e As EventArgs) Handles Stock_Entry.Click
        If MsgBox("ARE YOU SURE TO MAKE STOCK ENTRY OF NEWLY PROCURED TOOLS ?", vbYesNo, "CONFIRM") = vbNo Then
            Exit Sub
        End If

        Stock_Entry_Radio.Checked = True
        'New_Tool_Form.Show()
        Form1.Show()

    End Sub

    Private Sub Issue_Tools_Click(sender As Object, e As EventArgs) Handles Issue_Tools.Click
        If MsgBox("ARE YOU SURE TO ISSUE TOOLS FROM THE STOCK ?", vbYesNo, "CONFIRM") = vbNo Then
            Exit Sub
        End If

        Tools_Issue.Show()

    End Sub

    Private Sub Return_Tools_Click(sender As Object, e As EventArgs) Handles Return_Tools.Click
        If MsgBox("ARE YOU SURE TO RETURN TOOLS INTO THE STOCK ?", vbYesNo, "CONFIRM") = vbNo Then
            Exit Sub
        End If

        Return_Tools_Radio.Checked = True
        Tools_Return.Show()

    End Sub

    Private Sub Regrind_Receipt_Click(sender As Object, e As EventArgs) Handles Regrind_Receipt.Click
        If MsgBox("ARE YOU SURE TO ENTRY TOOLS FROM RE-GRINDING INTO THE STOCK ?", vbYesNo, "CONFIRM") = vbNo Then
            Exit Sub
        End If

        Regrind_Receipt_Radio.Checked = True

        Tools_Return.Show()
    End Sub

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim obj As New Modules.ModConnection()
        obj.GeneralOpenConnection()
        Dim Table As New DataTable()

        Table = Modules.General.Get_DBRec_Details("Select * from Temp_SpecialTools")
        If (Table.Rows.Count > 0) Then
            If (Modules.General.Retrieve_Name("Select Dept from Staff Where EmpId=(Select EmpId from User Where UserId =" & Table.Rows(0)("UserId").ToString() & ")") = "QC") Then
                Issue_Tools.Enabled = False
                Return_Tools.Enabled = False
                Regrind_Issue.Enabled = False
                Regrind_Receipt.Enabled = False
                Stock_Entry.Enabled = False
                Master_Entry.Enabled = False
                Configure.Enabled = False
            Else
                Issue_Tools.Enabled = True
                Return_Tools.Enabled = True
                Regrind_Issue.Enabled = True
                Regrind_Receipt.Enabled = True
                Stock_Entry.Enabled = True
                Master_Entry.Enabled = True
                Configure.Enabled = True
            End If
        End If


    End Sub

    Private Sub Regrind_Issue_Click(sender As Object, e As EventArgs) Handles Regrind_Issue.Click

    End Sub

    Private Sub Edit_Item_Click(sender As Object, e As EventArgs) Handles Edit_Item.Click
        If MsgBox("ARE YOU SURE TO EDIT TOOL IN THE TOOLS MASTER ?", vbYesNo, "CONFIRM") = vbNo Then
            Exit Sub
        End If

        Modules.General.EditTool = True
        New_Item_Radio.Checked = True
        'Type_Select.Show()
        Me.Hide()
        New_Tool_Form.Show()
    End Sub
End Class