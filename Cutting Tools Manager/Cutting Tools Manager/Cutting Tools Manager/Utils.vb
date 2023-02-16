Public Class Utils
    Public Shared Function AdjustComboBoxWidth(ByVal sender As Object, ByVal e As EventArgs)
        Dim senderComboBox = DirectCast(sender, ComboBox)
        Dim width As Integer = senderComboBox.DropDownWidth
        Dim g As Graphics = senderComboBox.CreateGraphics()
        Dim font As Font = senderComboBox.Font

        Dim vertScrollBarWidth As Integer = If((senderComboBox.Items.Count > senderComboBox.MaxDropDownItems), SystemInformation.VerticalScrollBarWidth, 0)

        Dim newWidth As Integer
        For Each s As String In DirectCast(sender, ComboBox).Items
            newWidth = CInt(g.MeasureString(s, font).Width) + vertScrollBarWidth
            If width < newWidth Then
                width = newWidth
            End If
        Next

        senderComboBox.DropDownWidth = width
        Return False
    End Function

    Private Sub Re_Position_New_Tool_Form_Load()
        '*DECLARE VARIABLES
        Dim X_1, X_2, X_3, X_4 As Integer
        Dim Y13, Y14, Y15, Y16, Y17, Y18, Y19, Y20, Y21, Y22, Y23, Y24 As Integer

        '*ASSIGN VARIABLES
        X_1 = 0 'LABEL COL 1
        X_2 = 160 'CONTROLS COL 1
        X_3 = 367 'LABEL COL 2
        X_4 = 517 'CONTROLS COL 2

        Y13 = 170
        Y14 = 200
        Y15 = 230
        Y16 = 260
        Y17 = 290
        Y18 = 320
        Y19 = 350
        Y20 = 380
        Y21 = 410
        Y22 = 440
        Y23 = 470
        Y24 = 500



        'Me.CorRad.Location = New Point(X1, Y12)


    End Sub


End Class
