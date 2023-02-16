<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Type_Select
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Type_Select))
        Me.TypeSelect = New System.Windows.Forms.ComboBox()
        Me.OK = New System.Windows.Forms.Button()
        Me.Type_Code = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'TypeSelect
        '
        Me.TypeSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TypeSelect.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.TypeSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TypeSelect.FormattingEnabled = True
        Me.TypeSelect.Location = New System.Drawing.Point(28, 12)
        Me.TypeSelect.Name = "TypeSelect"
        Me.TypeSelect.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TypeSelect.Size = New System.Drawing.Size(383, 28)
        Me.TypeSelect.TabIndex = 2
        '
        'OK
        '
        Me.OK.BackColor = System.Drawing.Color.Yellow
        Me.OK.Enabled = False
        Me.OK.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.OK.Image = CType(resources.GetObject("OK.Image"), System.Drawing.Image)
        Me.OK.Location = New System.Drawing.Point(168, 60)
        Me.OK.Name = "OK"
        Me.OK.Size = New System.Drawing.Size(83, 38)
        Me.OK.TabIndex = 27
        Me.OK.UseVisualStyleBackColor = False
        '
        'Type_Code
        '
        Me.Type_Code.BackColor = System.Drawing.SystemColors.InactiveBorder
        Me.Type_Code.Enabled = False
        Me.Type_Code.Font = New System.Drawing.Font("Courier New", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Type_Code.Location = New System.Drawing.Point(28, 60)
        Me.Type_Code.Name = "Type_Code"
        Me.Type_Code.Size = New System.Drawing.Size(40, 27)
        Me.Type_Code.TabIndex = 42
        Me.Type_Code.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Type_Select
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(434, 110)
        Me.Controls.Add(Me.Type_Code)
        Me.Controls.Add(Me.OK)
        Me.Controls.Add(Me.TypeSelect)
        Me.Name = "Type_Select"
        Me.Text = "Item Type Select"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TypeSelect As ComboBox
    Friend WithEvents OK As Button
    Friend WithEvents Type_Code As TextBox
End Class
