Imports MySql.Data
Imports MySql.Data.MySqlClient

Public Class Type_Select
    Dim MySqlConn As MySqlConnection
    Dim strQuery As String = "" 'Query
    Dim SQLCmd As MySqlCommand 'COMMAND
    Dim READER As MySqlDataReader 'READER

    Private Sub Type_Select_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        '*FORM LOAD ROUTINE IN CASE OF ITEM TYPE SELECTION DURING NEW TOOL CREATION
        If MainForm.New_Item_Radio.Checked = True Then

            MySqlConn = New MySqlConnection
            MySqlConn.ConnectionString = "Server=localhost;Database=ft_tools_inv;Uid=root;Pwd=mads123"

            '*LOADING ITEM TYPE DATA INTO COMBO BOX AFTER COMPARING PERMISSIONS
            Try
                MySqlConn.Open()

                strQuery = "select * from ft_tools_inv.item_type "
                SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                READER = SQLCmd.ExecuteReader
                Me.TypeSelect.Items.Clear()
                While READER.Read
                    Dim sType = READER.GetString("Type")
                    Dim sPermission = READER.GetString("Permission")
                    If sPermission = "Y" Then
                        Me.TypeSelect.Items.Add(sType)
                    End If
                End While

                READER.Dispose()

                MySqlConn.Close()

            Catch ex As Exception
                MsgBox("FAILURE TO COMMUNICATE !" & vbCrLf & vbCrLf & ex.Message)
            End Try

        End If

    End Sub

    Private Sub TypeSelect_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TypeSelect.SelectedIndexChanged

        If MainForm.New_Item_Radio.Checked = True Then
            MySqlConn = New MySqlConnection
            MySqlConn.ConnectionString = "Server=localhost;Database=ft_tools_inv;Uid=root;Pwd=mads123"

            '*LOADING ITEM TYPE DATA INTO COMBO BOX AFTER COMPARING PERMISSIONS
            Try
                MySqlConn.Open()

                strQuery = "select * from ft_tools_inv.item_type where Type= '" & Me.TypeSelect.Text & "'"
                SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                READER = SQLCmd.ExecuteReader
                While READER.Read
                    Me.Type_Code.Text = READER.GetString("Type_Code")
                End While
                READER.Dispose()
            Catch ex As Exception
                MsgBox("FAILURE TO COMMUNICATE !" & vbCrLf & vbCrLf & ex.Message)
            End Try

            If TypeSelect.Text <> "" Then
                Me.OK.Enabled = True
            End If
        End If

    End Sub

    Private Sub OK_Click(sender As Object, e As EventArgs) Handles OK.Click

        New_Tool_Form.Type_Code.Text = Me.Type_Code.Text
        Me.Close()
        New_Tool_Form.Show()

    End Sub
End Class