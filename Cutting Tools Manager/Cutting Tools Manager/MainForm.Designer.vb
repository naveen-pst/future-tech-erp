<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainForm))
        Me.Issue_Tools = New System.Windows.Forms.Button()
        Me.New_Item = New System.Windows.Forms.Button()
        Me.Return_Tools = New System.Windows.Forms.Button()
        Me.Stock_Entry = New System.Windows.Forms.Button()
        Me.Regrind_Issue = New System.Windows.Forms.Button()
        Me.Regrind_Receipt = New System.Windows.Forms.Button()
        Me.Master_Entry = New System.Windows.Forms.Button()
        Me.Configure = New System.Windows.Forms.Button()
        Me.Issue_Tools_Radio = New System.Windows.Forms.RadioButton()
        Me.Return_Tools_Radio = New System.Windows.Forms.RadioButton()
        Me.Regrind_Issue_Radio = New System.Windows.Forms.RadioButton()
        Me.Regrind_Receipt_Radio = New System.Windows.Forms.RadioButton()
        Me.Stock_Entry_Radio = New System.Windows.Forms.RadioButton()
        Me.New_Item_Radio = New System.Windows.Forms.RadioButton()
        Me.Edit_Item_Radio = New System.Windows.Forms.RadioButton()
        Me.Edit_Item = New System.Windows.Forms.Button()
        Me.Heading = New System.Windows.Forms.Label()
        Me.EID_Label = New System.Windows.Forms.Label()
        Me.Role_Label = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Issue_Tools
        '
        Me.Issue_Tools.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Issue_Tools.Image = CType(resources.GetObject("Issue_Tools.Image"), System.Drawing.Image)
        Me.Issue_Tools.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.Issue_Tools.Location = New System.Drawing.Point(38, 34)
        Me.Issue_Tools.Name = "Issue_Tools"
        Me.Issue_Tools.Size = New System.Drawing.Size(109, 68)
        Me.Issue_Tools.TabIndex = 0
        Me.Issue_Tools.Text = "Tools Issue"
        Me.Issue_Tools.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.Issue_Tools.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Issue_Tools.UseVisualStyleBackColor = True
        '
        'New_Item
        '
        Me.New_Item.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.New_Item.Location = New System.Drawing.Point(116, 294)
        Me.New_Item.Name = "New_Item"
        Me.New_Item.Size = New System.Drawing.Size(109, 68)
        Me.New_Item.TabIndex = 1
        Me.New_Item.Text = "Create New Item"
        Me.New_Item.UseVisualStyleBackColor = True
        '
        'Return_Tools
        '
        Me.Return_Tools.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Return_Tools.Image = CType(resources.GetObject("Return_Tools.Image"), System.Drawing.Image)
        Me.Return_Tools.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.Return_Tools.Location = New System.Drawing.Point(188, 34)
        Me.Return_Tools.Name = "Return_Tools"
        Me.Return_Tools.Size = New System.Drawing.Size(109, 68)
        Me.Return_Tools.TabIndex = 2
        Me.Return_Tools.Text = "Tools Return"
        Me.Return_Tools.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.Return_Tools.UseVisualStyleBackColor = True
        '
        'Stock_Entry
        '
        Me.Stock_Entry.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Stock_Entry.Image = CType(resources.GetObject("Stock_Entry.Image"), System.Drawing.Image)
        Me.Stock_Entry.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Stock_Entry.Location = New System.Drawing.Point(116, 209)
        Me.Stock_Entry.Name = "Stock_Entry"
        Me.Stock_Entry.Size = New System.Drawing.Size(109, 68)
        Me.Stock_Entry.TabIndex = 3
        Me.Stock_Entry.Text = "Stock Entry"
        Me.Stock_Entry.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Stock_Entry.UseVisualStyleBackColor = True
        '
        'Regrind_Issue
        '
        Me.Regrind_Issue.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Regrind_Issue.Location = New System.Drawing.Point(38, 122)
        Me.Regrind_Issue.Name = "Regrind_Issue"
        Me.Regrind_Issue.Size = New System.Drawing.Size(109, 68)
        Me.Regrind_Issue.TabIndex = 5
        Me.Regrind_Issue.Text = "Issue for Regrind"
        Me.Regrind_Issue.UseVisualStyleBackColor = True
        '
        'Regrind_Receipt
        '
        Me.Regrind_Receipt.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Regrind_Receipt.Location = New System.Drawing.Point(188, 122)
        Me.Regrind_Receipt.Name = "Regrind_Receipt"
        Me.Regrind_Receipt.Size = New System.Drawing.Size(109, 68)
        Me.Regrind_Receipt.TabIndex = 4
        Me.Regrind_Receipt.Text = "Receipt from Regrind"
        Me.Regrind_Receipt.UseVisualStyleBackColor = True
        '
        'Master_Entry
        '
        Me.Master_Entry.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Master_Entry.Location = New System.Drawing.Point(38, 473)
        Me.Master_Entry.Name = "Master_Entry"
        Me.Master_Entry.Size = New System.Drawing.Size(109, 68)
        Me.Master_Entry.TabIndex = 6
        Me.Master_Entry.Text = "Make Master Entries"
        Me.Master_Entry.UseVisualStyleBackColor = True
        '
        'Configure
        '
        Me.Configure.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Configure.Image = CType(resources.GetObject("Configure.Image"), System.Drawing.Image)
        Me.Configure.ImageAlign = System.Drawing.ContentAlignment.TopLeft
        Me.Configure.Location = New System.Drawing.Point(188, 473)
        Me.Configure.Name = "Configure"
        Me.Configure.Size = New System.Drawing.Size(109, 68)
        Me.Configure.TabIndex = 7
        Me.Configure.Text = "Configure App"
        Me.Configure.TextAlign = System.Drawing.ContentAlignment.BottomRight
        Me.Configure.UseVisualStyleBackColor = True
        '
        'Issue_Tools_Radio
        '
        Me.Issue_Tools_Radio.AutoSize = True
        Me.Issue_Tools_Radio.Enabled = False
        Me.Issue_Tools_Radio.Location = New System.Drawing.Point(12, 57)
        Me.Issue_Tools_Radio.Name = "Issue_Tools_Radio"
        Me.Issue_Tools_Radio.Size = New System.Drawing.Size(14, 13)
        Me.Issue_Tools_Radio.TabIndex = 14
        Me.Issue_Tools_Radio.TabStop = True
        Me.Issue_Tools_Radio.UseVisualStyleBackColor = True
        Me.Issue_Tools_Radio.Visible = False
        '
        'Return_Tools_Radio
        '
        Me.Return_Tools_Radio.AutoSize = True
        Me.Return_Tools_Radio.Enabled = False
        Me.Return_Tools_Radio.Location = New System.Drawing.Point(307, 57)
        Me.Return_Tools_Radio.Name = "Return_Tools_Radio"
        Me.Return_Tools_Radio.Size = New System.Drawing.Size(14, 13)
        Me.Return_Tools_Radio.TabIndex = 15
        Me.Return_Tools_Radio.TabStop = True
        Me.Return_Tools_Radio.UseVisualStyleBackColor = True
        Me.Return_Tools_Radio.Visible = False
        '
        'Regrind_Issue_Radio
        '
        Me.Regrind_Issue_Radio.AutoSize = True
        Me.Regrind_Issue_Radio.Enabled = False
        Me.Regrind_Issue_Radio.Location = New System.Drawing.Point(12, 149)
        Me.Regrind_Issue_Radio.Name = "Regrind_Issue_Radio"
        Me.Regrind_Issue_Radio.Size = New System.Drawing.Size(14, 13)
        Me.Regrind_Issue_Radio.TabIndex = 16
        Me.Regrind_Issue_Radio.TabStop = True
        Me.Regrind_Issue_Radio.UseVisualStyleBackColor = True
        Me.Regrind_Issue_Radio.Visible = False
        '
        'Regrind_Receipt_Radio
        '
        Me.Regrind_Receipt_Radio.AutoSize = True
        Me.Regrind_Receipt_Radio.Enabled = False
        Me.Regrind_Receipt_Radio.Location = New System.Drawing.Point(307, 149)
        Me.Regrind_Receipt_Radio.Name = "Regrind_Receipt_Radio"
        Me.Regrind_Receipt_Radio.Size = New System.Drawing.Size(14, 13)
        Me.Regrind_Receipt_Radio.TabIndex = 17
        Me.Regrind_Receipt_Radio.TabStop = True
        Me.Regrind_Receipt_Radio.UseVisualStyleBackColor = True
        Me.Regrind_Receipt_Radio.Visible = False
        '
        'Stock_Entry_Radio
        '
        Me.Stock_Entry_Radio.AutoSize = True
        Me.Stock_Entry_Radio.Enabled = False
        Me.Stock_Entry_Radio.Location = New System.Drawing.Point(231, 234)
        Me.Stock_Entry_Radio.Name = "Stock_Entry_Radio"
        Me.Stock_Entry_Radio.Size = New System.Drawing.Size(14, 13)
        Me.Stock_Entry_Radio.TabIndex = 18
        Me.Stock_Entry_Radio.TabStop = True
        Me.Stock_Entry_Radio.UseVisualStyleBackColor = True
        Me.Stock_Entry_Radio.Visible = False
        '
        'New_Item_Radio
        '
        Me.New_Item_Radio.AutoSize = True
        Me.New_Item_Radio.Enabled = False
        Me.New_Item_Radio.Location = New System.Drawing.Point(231, 319)
        Me.New_Item_Radio.Name = "New_Item_Radio"
        Me.New_Item_Radio.Size = New System.Drawing.Size(14, 13)
        Me.New_Item_Radio.TabIndex = 19
        Me.New_Item_Radio.TabStop = True
        Me.New_Item_Radio.UseVisualStyleBackColor = True
        Me.New_Item_Radio.Visible = False
        '
        'Edit_Item_Radio
        '
        Me.Edit_Item_Radio.AutoSize = True
        Me.Edit_Item_Radio.Enabled = False
        Me.Edit_Item_Radio.Location = New System.Drawing.Point(231, 408)
        Me.Edit_Item_Radio.Name = "Edit_Item_Radio"
        Me.Edit_Item_Radio.Size = New System.Drawing.Size(14, 13)
        Me.Edit_Item_Radio.TabIndex = 26
        Me.Edit_Item_Radio.TabStop = True
        Me.Edit_Item_Radio.UseVisualStyleBackColor = True
        Me.Edit_Item_Radio.Visible = False
        '
        'Edit_Item
        '
        Me.Edit_Item.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Edit_Item.Location = New System.Drawing.Point(116, 383)
        Me.Edit_Item.Name = "Edit_Item"
        Me.Edit_Item.Size = New System.Drawing.Size(109, 68)
        Me.Edit_Item.TabIndex = 25
        Me.Edit_Item.Text = "Edit Existing Item"
        Me.Edit_Item.UseVisualStyleBackColor = True
        '
        'Heading
        '
        Me.Heading.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Heading.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Heading.Location = New System.Drawing.Point(-1, 5)
        Me.Heading.Name = "Heading"
        Me.Heading.Size = New System.Drawing.Size(349, 18)
        Me.Heading.TabIndex = 27
        Me.Heading.Text = "."
        Me.Heading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'EID_Label
        '
        Me.EID_Label.AutoSize = True
        Me.EID_Label.Location = New System.Drawing.Point(12, 369)
        Me.EID_Label.Name = "EID_Label"
        Me.EID_Label.Size = New System.Drawing.Size(0, 15)
        Me.EID_Label.TabIndex = 29
        Me.EID_Label.Visible = False
        '
        'Role_Label
        '
        Me.Role_Label.AutoSize = True
        Me.Role_Label.Location = New System.Drawing.Point(12, 319)
        Me.Role_Label.Name = "Role_Label"
        Me.Role_Label.Size = New System.Drawing.Size(33, 15)
        Me.Role_Label.TabIndex = 30
        Me.Role_Label.Text = "Role"
        Me.Role_Label.Visible = False
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(348, 555)
        Me.Controls.Add(Me.Role_Label)
        Me.Controls.Add(Me.EID_Label)
        Me.Controls.Add(Me.Heading)
        Me.Controls.Add(Me.Edit_Item_Radio)
        Me.Controls.Add(Me.Edit_Item)
        Me.Controls.Add(Me.New_Item_Radio)
        Me.Controls.Add(Me.Stock_Entry_Radio)
        Me.Controls.Add(Me.Regrind_Receipt_Radio)
        Me.Controls.Add(Me.Regrind_Issue_Radio)
        Me.Controls.Add(Me.Return_Tools_Radio)
        Me.Controls.Add(Me.Issue_Tools_Radio)
        Me.Controls.Add(Me.Configure)
        Me.Controls.Add(Me.Master_Entry)
        Me.Controls.Add(Me.Regrind_Issue)
        Me.Controls.Add(Me.Regrind_Receipt)
        Me.Controls.Add(Me.Stock_Entry)
        Me.Controls.Add(Me.Return_Tools)
        Me.Controls.Add(Me.New_Item)
        Me.Controls.Add(Me.Issue_Tools)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.Name = "MainForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ft Cutting Tools Manager"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Issue_Tools As Button
    Friend WithEvents New_Item As Button
    Friend WithEvents Return_Tools As Button
    Friend WithEvents Stock_Entry As Button
    Friend WithEvents Regrind_Issue As Button
    Friend WithEvents Regrind_Receipt As Button
    Friend WithEvents Master_Entry As Button
    Friend WithEvents Configure As Button
    Friend WithEvents Issue_Tools_Radio As RadioButton
    Friend WithEvents Return_Tools_Radio As RadioButton
    Friend WithEvents Regrind_Issue_Radio As RadioButton
    Friend WithEvents Regrind_Receipt_Radio As RadioButton
    Friend WithEvents Stock_Entry_Radio As RadioButton
    Friend WithEvents New_Item_Radio As RadioButton
    Friend WithEvents Edit_Item_Radio As RadioButton
    Friend WithEvents Edit_Item As Button
    Friend WithEvents Heading As Label
    Friend WithEvents EID_Label As Label
    Friend WithEvents Role_Label As Label
End Class
