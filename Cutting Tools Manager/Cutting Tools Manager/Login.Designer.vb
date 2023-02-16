<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Login
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Credo = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PW = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Check_DB = New System.Windows.Forms.Button()
        Me.OK = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Credo
        '
        Me.Credo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Credo.Enabled = False
        Me.Credo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Credo.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Credo.FormattingEnabled = True
        Me.Credo.Location = New System.Drawing.Point(97, 59)
        Me.Credo.Name = "Credo"
        Me.Credo.Size = New System.Drawing.Size(159, 28)
        Me.Credo.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(25, 62)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(71, 17)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Account : "
        '
        'PW
        '
        Me.PW.Enabled = False
        Me.PW.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PW.Location = New System.Drawing.Point(97, 99)
        Me.PW.Name = "PW"
        Me.PW.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.PW.Size = New System.Drawing.Size(159, 27)
        Me.PW.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(15, 99)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(81, 17)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Password : "
        '
        'Check_DB
        '
        Me.Check_DB.Font = New System.Drawing.Font("Times New Roman", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Check_DB.Location = New System.Drawing.Point(10, 12)
        Me.Check_DB.Name = "Check_DB"
        Me.Check_DB.Size = New System.Drawing.Size(107, 32)
        Me.Check_DB.TabIndex = 0
        Me.Check_DB.Text = "START"
        Me.Check_DB.UseVisualStyleBackColor = True
        '
        'OK
        '
        Me.OK.BackColor = System.Drawing.Color.Lime
        Me.OK.Enabled = False
        Me.OK.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.OK.Location = New System.Drawing.Point(141, 132)
        Me.OK.Name = "OK"
        Me.OK.Size = New System.Drawing.Size(76, 32)
        Me.OK.TabIndex = 4
        Me.OK.Text = "Login"
        Me.OK.UseVisualStyleBackColor = False
        '
        'Login
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(297, 174)
        Me.Controls.Add(Me.OK)
        Me.Controls.Add(Me.Check_DB)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.PW)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Credo)
        Me.Name = "Login"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Login"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Credo As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents PW As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Check_DB As Button
    Friend WithEvents OK As Button
End Class
