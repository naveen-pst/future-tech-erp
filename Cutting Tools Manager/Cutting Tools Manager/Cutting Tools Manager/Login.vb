'Imports MySql.Data
Imports MySql.Data.MySqlClient

Public Class Login
    Dim MySqlConn As MySqlConnection
    Dim strQuery As String = "" 'Query
    Dim SQLCmd As MySqlCommand 'COMMAND
    Dim READER As MySqlDataReader 'READER
    Dim Server_Name As String = "localhost" 'MAKE CODE TO READ THIS FROM XML FILE
    'Dim Server_Name As String = "192.168.1.6" 'MAKE CODE TO READ THIS FROM XML FILE
    'Dim DB As String = "ft_tools_inv" 'DATABASE DEFINE
    Dim DB As String = "future_tech_erp" 'DATABASE DEFINE

    Private Sub Check_DB_Click(sender As Object, e As EventArgs) Handles Check_DB.Click

        MySqlConn = New MySqlConnection
        'MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=ft_tools_inv;Uid=invtoolsFT;Pwd=vftni_t_sool"
        MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=future_tech_erp;Uid=root;Pwd=root"
        'MySqlConn.ConnectionString = "Server=localhost;Database=ft_tools_inv;Uid=invtoolsFT;Pwd=vftni_t_sool"

        Try
            MySqlConn.Open()

            '*LOADING UNITS
            strQuery = "select * from settings_login "
            SQLCmd = New MySqlCommand(strQuery, MySqlConn)
            READER = SQLCmd.ExecuteReader

            While READER.Read
                Dim sAccount = READER.GetString("Account")
                Dim sPermission = READER.GetString("Permission")
                If sPermission = "Y" Then
                    Me.Credo.Items.Add(sAccount)
                End If
            End While

            READER.Dispose()
            MySqlConn.Close()

            Me.Credo.Items.Add("")
            Me.Credo.Enabled = True
            Me.Credo.Focus()

        Catch ex As Exception
            'MsgBox("FAILURE TO COMMUNICATE WITH DB !" & vbCrLf & vbCrLf & ex.Message)
            MsgBox("NO COMMUNICATION WITH DB !", vbCritical, "CONNECTION ERROR")
        End Try

    End Sub

    Private Sub Credo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Credo.SelectedIndexChanged
        If Me.Credo.Text <> "" Then
            Me.PW.Enabled = True
            Me.PW.Focus()
        Else
            Me.PW.Enabled = False
        End If
    End Sub

    Private Sub PW_TextChanged(sender As Object, e As EventArgs) Handles PW.TextChanged
        If Me.PW.Text <> "" Then
            Me.OK.Enabled = True
        Else
            Me.OK.Enabled = False
        End If

    End Sub

    Private Sub OK_Click(sender As Object, e As EventArgs) Handles OK.Click

        MySqlConn = New MySqlConnection
        'MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=ft_tools_inv;Uid=invtoolsFT;Pwd=vftni_t_sool"
        MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=future_tech_erp;Uid=root;Pwd=root"
        'MySqlConn.ConnectionString = "Server=localhost;Database=ft_tools_inv;Uid=invtoolsFT;Pwd=vftni_t_sool"
        'MySqlConn.ConnectionString = "Server=192.168.1.5;Database=ft_tools_inv;Uid=invtoolsFT;Pwd=vftni_t_sool"

        Dim PsWd As String
        Dim EID As Integer
        Dim Role As Integer

        PsWd = ""
        EID = 0
        Role = 0

        Try
            MySqlConn.Open()

            '*CHECKING PW
            strQuery = "select * from settings_login where Account= '" & Me.Credo.Text & "'"
            SQLCmd = New MySqlCommand(strQuery, MySqlConn)
            READER = SQLCmd.ExecuteReader

            While READER.Read
                PsWd = READER.GetString("PW")
                EID = READER.GetString("EID")
                Role = READER.GetString("Role")
            End While
            READER.Dispose()
            MySqlConn.Close()
        Catch ex As Exception
            MsgBox("FAILURE TO COMMUNICATE !" & vbCrLf & vbCrLf & ex.Message)
        End Try

        If Me.PW.Text <> PsWd Then
            MsgBox("WRONG PASSWORD !", vbCritical, "PASSWORD ERROR")
            Me.PW.Text = ""
            Exit Sub
        ElseIf Me.PW.Text = PsWd Then
            If Role = 1 Or Role = 2 Then 'ADMIN
                MainForm.Heading.Text = UCase(Me.Credo.Text)

            ElseIf Role = 3 Then 'Supervisor
                MainForm.Edit_Item.Visible = False
                MainForm.Edit_Item_Radio.Visible = False
                MainForm.Master_Entry.Visible = False
                MainForm.Configure.Visible = False

                MainForm.Height = 420

            ElseIf Role = 4 Then 'Stores Incharge
                MainForm.Master_Entry.Visible = False
                MainForm.Configure.Visible = False


                MainForm.Height = 510

            ElseIf Role = 5 Then 'Engineering
                MainForm.Issue_Tools.Visible = False
                MainForm.Return_Tools.Visible = False
                MainForm.Regrind_Issue.Visible = False
                MainForm.Regrind_Receipt.Visible = False
                MainForm.Stock_Entry.Visible = False
                MainForm.Master_Entry.Visible = False
                MainForm.Configure.Visible = False

                MainForm.New_Item.Top = MainForm.Issue_Tools.Top
                MainForm.Edit_Item.Top = MainForm.Regrind_Issue.Top

                MainForm.Height = 250

            ElseIf Role = 6 Then 'Purchase
                MainForm.Issue_Tools.Visible = False
                MainForm.Return_Tools.Visible = False
                MainForm.Master_Entry.Visible = False
                MainForm.Configure.Visible = False

                MainForm.Edit_Item.Top = MainForm.New_Item.Top
                MainForm.New_Item.Top = MainForm.Stock_Entry.Top
                MainForm.Stock_Entry.Top = MainForm.Regrind_Issue.Top
                MainForm.Regrind_Issue.Top = MainForm.Issue_Tools.Top
                MainForm.Regrind_Receipt.Top = MainForm.Issue_Tools.Top

                MainForm.Height = 440

            End If

            MainForm.EID_Label.Text = EID
            MainForm.Role_Label.Text = Role
            MainForm.Show()
            Me.Close()
        End If

    End Sub
End Class