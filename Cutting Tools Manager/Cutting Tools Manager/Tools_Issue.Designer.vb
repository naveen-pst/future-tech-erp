<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Tools_Issue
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Tools_Issue))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Part_Code = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Scan_Label = New System.Windows.Forms.Button()
        Me.ToolCode = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Cutting_Dia = New System.Windows.Forms.TextBox()
        Me.Tools_Type = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Tool_List = New System.Windows.Forms.DataGridView()
        Me.OK = New System.Windows.Forms.Button()
        Me.Cancel = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Issued_Location = New System.Windows.Forms.ComboBox()
        Me.Search = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Add_Tool = New System.Windows.Forms.Button()
        Me.RadioButton1 = New System.Windows.Forms.RadioButton()
        Me.RadioButton2 = New System.Windows.Forms.RadioButton()
        Me.RadioButton5 = New System.Windows.Forms.RadioButton()
        Me.RadioButton6 = New System.Windows.Forms.RadioButton()
        Me.RadioButton3 = New System.Windows.Forms.RadioButton()
        Me.RadioButton4 = New System.Windows.Forms.RadioButton()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Material = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Issue = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.Tool_Code = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Tool_Location = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Condition_Status = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Life = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Tool_Type = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Tool_Dia = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Corner_Radii = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Flute_Length = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NoOf_Flutes = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Neck_Length = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OAL = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Matl_Geom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Coating = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Make = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Drawing_Ref = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Remarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.Tool_List, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Part_Code
        '
        Me.Part_Code.Enabled = False
        Me.Part_Code.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Part_Code.Location = New System.Drawing.Point(173, 161)
        Me.Part_Code.Name = "Part_Code"
        Me.Part_Code.Size = New System.Drawing.Size(111, 24)
        Me.Part_Code.TabIndex = 37
        Me.Part_Code.UseWaitCursor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(14, 162)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(161, 18)
        Me.Label4.TabIndex = 36
        Me.Label4.Text = "Customer / Part Code :"
        Me.Label4.UseWaitCursor = True
        '
        'Scan_Label
        '
        Me.Scan_Label.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Scan_Label.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Scan_Label.Location = New System.Drawing.Point(148, 89)
        Me.Scan_Label.Name = "Scan_Label"
        Me.Scan_Label.Size = New System.Drawing.Size(158, 32)
        Me.Scan_Label.TabIndex = 35
        Me.Scan_Label.Text = "Scan Tool Label"
        Me.Scan_Label.UseVisualStyleBackColor = True
        Me.Scan_Label.UseWaitCursor = True
        '
        'ToolCode
        '
        Me.ToolCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolCode.Location = New System.Drawing.Point(173, 131)
        Me.ToolCode.Name = "ToolCode"
        Me.ToolCode.Size = New System.Drawing.Size(111, 24)
        Me.ToolCode.TabIndex = 37
        Me.ToolCode.UseWaitCursor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(89, 131)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(86, 18)
        Me.Label2.TabIndex = 36
        Me.Label2.Text = "Tool Code :"
        Me.Label2.UseWaitCursor = True
        '
        'Cutting_Dia
        '
        Me.Cutting_Dia.Enabled = False
        Me.Cutting_Dia.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Cutting_Dia.Location = New System.Drawing.Point(413, 162)
        Me.Cutting_Dia.Name = "Cutting_Dia"
        Me.Cutting_Dia.Size = New System.Drawing.Size(84, 24)
        Me.Cutting_Dia.TabIndex = 35
        Me.Cutting_Dia.UseWaitCursor = True
        '
        'Tools_Type
        '
        Me.Tools_Type.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tools_Type.FormattingEnabled = True
        Me.Tools_Type.Location = New System.Drawing.Point(413, 132)
        Me.Tools_Type.Name = "Tools_Type"
        Me.Tools_Type.Size = New System.Drawing.Size(197, 26)
        Me.Tools_Type.TabIndex = 34
        Me.Tools_Type.UseWaitCursor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(297, 163)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(112, 18)
        Me.Label3.TabIndex = 33
        Me.Label3.Text = "Tool Cutting Ø :"
        Me.Label3.UseWaitCursor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(327, 135)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(82, 18)
        Me.Label1.TabIndex = 35
        Me.Label1.Text = "Tool Type :"
        Me.Label1.UseWaitCursor = True
        '
        'Tool_List
        '
        Me.Tool_List.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Tool_List.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Issue, Me.Tool_Code, Me.Tool_Location, Me.Condition_Status, Me.Life, Me.Tool_Type, Me.Tool_Dia, Me.Corner_Radii, Me.Flute_Length, Me.NoOf_Flutes, Me.Neck_Length, Me.OAL, Me.Matl_Geom, Me.Coating, Me.Make, Me.Drawing_Ref, Me.Remarks})
        Me.Tool_List.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke
        Me.Tool_List.Location = New System.Drawing.Point(-3, 249)
        Me.Tool_List.Name = "Tool_List"
        Me.Tool_List.RowTemplate.Height = 24
        Me.Tool_List.Size = New System.Drawing.Size(1014, 117)
        Me.Tool_List.TabIndex = 29
        Me.Tool_List.UseWaitCursor = True
        '
        'OK
        '
        Me.OK.BackColor = System.Drawing.Color.Lime
        Me.OK.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.OK.Image = CType(resources.GetObject("OK.Image"), System.Drawing.Image)
        Me.OK.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.OK.Location = New System.Drawing.Point(17, 458)
        Me.OK.Name = "OK"
        Me.OK.Size = New System.Drawing.Size(150, 41)
        Me.OK.TabIndex = 39
        Me.OK.Text = "Issue Tool"
        Me.OK.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.OK.UseVisualStyleBackColor = False
        '
        'Cancel
        '
        Me.Cancel.BackColor = System.Drawing.Color.LightGray
        Me.Cancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Cancel.Image = CType(resources.GetObject("Cancel.Image"), System.Drawing.Image)
        Me.Cancel.Location = New System.Drawing.Point(300, 461)
        Me.Cancel.Name = "Cancel"
        Me.Cancel.Size = New System.Drawing.Size(71, 38)
        Me.Cancel.TabIndex = 41
        Me.Cancel.UseVisualStyleBackColor = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(16, 15)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(81, 18)
        Me.Label5.TabIndex = 42
        Me.Label5.Text = "Issued To :"
        Me.Label5.UseWaitCursor = True
        '
        'Issued_Location
        '
        Me.Issued_Location.Enabled = False
        Me.Issued_Location.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Issued_Location.FormattingEnabled = True
        Me.Issued_Location.Location = New System.Drawing.Point(103, 12)
        Me.Issued_Location.Name = "Issued_Location"
        Me.Issued_Location.Size = New System.Drawing.Size(111, 26)
        Me.Issued_Location.TabIndex = 43
        '
        'Search
        '
        Me.Search.Image = CType(resources.GetObject("Search.Image"), System.Drawing.Image)
        Me.Search.Location = New System.Drawing.Point(192, 191)
        Me.Search.Name = "Search"
        Me.Search.Size = New System.Drawing.Size(65, 57)
        Me.Search.TabIndex = 44
        Me.Search.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(356, 58)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(117, 18)
        Me.Label6.TabIndex = 45
        Me.Label6.Text = "Search Type : "
        '
        'Add_Tool
        '
        Me.Add_Tool.BackColor = System.Drawing.Color.White
        Me.Add_Tool.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Add_Tool.Image = CType(resources.GetObject("Add_Tool.Image"), System.Drawing.Image)
        Me.Add_Tool.Location = New System.Drawing.Point(192, 46)
        Me.Add_Tool.Name = "Add_Tool"
        Me.Add_Tool.Size = New System.Drawing.Size(71, 38)
        Me.Add_Tool.TabIndex = 46
        Me.Add_Tool.UseVisualStyleBackColor = False
        '
        'RadioButton1
        '
        Me.RadioButton1.AutoSize = True
        Me.RadioButton1.Location = New System.Drawing.Point(469, 22)
        Me.RadioButton1.Name = "RadioButton1"
        Me.RadioButton1.Size = New System.Drawing.Size(100, 21)
        Me.RadioButton1.TabIndex = 47
        Me.RadioButton1.TabStop = True
        Me.RadioButton1.Text = "Scan Label"
        Me.RadioButton1.UseVisualStyleBackColor = True
        '
        'RadioButton2
        '
        Me.RadioButton2.AutoSize = True
        Me.RadioButton2.Location = New System.Drawing.Point(469, 46)
        Me.RadioButton2.Name = "RadioButton2"
        Me.RadioButton2.Size = New System.Drawing.Size(132, 21)
        Me.RadioButton2.TabIndex = 48
        Me.RadioButton2.TabStop = True
        Me.RadioButton2.Text = "Enter Tool Code"
        Me.RadioButton2.UseVisualStyleBackColor = True
        '
        'RadioButton5
        '
        Me.RadioButton5.AutoSize = True
        Me.RadioButton5.Location = New System.Drawing.Point(671, 49)
        Me.RadioButton5.Name = "RadioButton5"
        Me.RadioButton5.Size = New System.Drawing.Size(190, 21)
        Me.RadioButton5.TabIndex = 49
        Me.RadioButton5.TabStop = True
        Me.RadioButton5.Text = "Project Code + Tool Type"
        Me.RadioButton5.UseVisualStyleBackColor = True
        '
        'RadioButton6
        '
        Me.RadioButton6.AutoSize = True
        Me.RadioButton6.Location = New System.Drawing.Point(671, 76)
        Me.RadioButton6.Name = "RadioButton6"
        Me.RadioButton6.Size = New System.Drawing.Size(284, 21)
        Me.RadioButton6.TabIndex = 51
        Me.RadioButton6.TabStop = True
        Me.RadioButton6.Text = "Tool Type + Tool Diameter Or Item Spec"
        Me.RadioButton6.UseVisualStyleBackColor = True
        '
        'RadioButton3
        '
        Me.RadioButton3.AutoSize = True
        Me.RadioButton3.Location = New System.Drawing.Point(469, 76)
        Me.RadioButton3.Name = "RadioButton3"
        Me.RadioButton3.Size = New System.Drawing.Size(178, 21)
        Me.RadioButton3.TabIndex = 52
        Me.RadioButton3.TabStop = True
        Me.RadioButton3.Text = "Project Code (All Tools)"
        Me.RadioButton3.UseVisualStyleBackColor = True
        '
        'RadioButton4
        '
        Me.RadioButton4.AutoSize = True
        Me.RadioButton4.Location = New System.Drawing.Point(671, 22)
        Me.RadioButton4.Name = "RadioButton4"
        Me.RadioButton4.Size = New System.Drawing.Size(215, 21)
        Me.RadioButton4.TabIndex = 54
        Me.RadioButton4.TabStop = True
        Me.RadioButton4.Text = "Project Code + Tool Diameter"
        Me.RadioButton4.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(19, 372)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(89, 54)
        Me.Button1.TabIndex = 55
        Me.Button1.Text = "Enhance Tool Life"
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.UseWaitCursor = True
        '
        'Material
        '
        Me.Material.Enabled = False
        Me.Material.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Material.FormattingEnabled = True
        Me.Material.Location = New System.Drawing.Point(339, 15)
        Me.Material.Name = "Material"
        Me.Material.Size = New System.Drawing.Size(111, 26)
        Me.Material.TabIndex = 57
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(229, 18)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(104, 18)
        Me.Label7.TabIndex = 56
        Me.Label7.Text = "Material Type :"
        Me.Label7.UseWaitCursor = True
        '
        'Issue
        '
        Me.Issue.HeaderText = "Issue"
        Me.Issue.MinimumWidth = 50
        Me.Issue.Name = "Issue"
        Me.Issue.ToolTipText = "Check if Tool has to be Issued"
        '
        'Tool_Code
        '
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.Tool_Code.DefaultCellStyle = DataGridViewCellStyle1
        Me.Tool_Code.HeaderText = "Tool Code"
        Me.Tool_Code.Name = "Tool_Code"
        Me.Tool_Code.ToolTipText = "FT Tool Code"
        '
        'Tool_Location
        '
        Me.Tool_Location.HeaderText = "Tool Location"
        Me.Tool_Location.MinimumWidth = 75
        Me.Tool_Location.Name = "Tool_Location"
        Me.Tool_Location.Width = 75
        '
        'Condition_Status
        '
        Me.Condition_Status.HeaderText = "Condition Status"
        Me.Condition_Status.MinimumWidth = 75
        Me.Condition_Status.Name = "Condition_Status"
        Me.Condition_Status.Width = 75
        '
        'Life
        '
        Me.Life.HeaderText = "Life Remaining"
        Me.Life.MinimumWidth = 80
        Me.Life.Name = "Life"
        Me.Life.Width = 80
        '
        'Tool_Type
        '
        Me.Tool_Type.HeaderText = "Tool Type"
        Me.Tool_Type.Name = "Tool_Type"
        '
        'Tool_Dia
        '
        Me.Tool_Dia.HeaderText = "Tool Ø"
        Me.Tool_Dia.MinimumWidth = 80
        Me.Tool_Dia.Name = "Tool_Dia"
        Me.Tool_Dia.Width = 80
        '
        'Corner_Radii
        '
        Me.Corner_Radii.HeaderText = "Corner Radii"
        Me.Corner_Radii.Name = "Corner_Radii"
        '
        'Flute_Length
        '
        Me.Flute_Length.HeaderText = "Flute Length"
        Me.Flute_Length.Name = "Flute_Length"
        '
        'NoOf_Flutes
        '
        Me.NoOf_Flutes.HeaderText = "No. of Flutes"
        Me.NoOf_Flutes.Name = "NoOf_Flutes"
        '
        'Neck_Length
        '
        Me.Neck_Length.HeaderText = "Neck Length"
        Me.Neck_Length.Name = "Neck_Length"
        '
        'OAL
        '
        Me.OAL.HeaderText = "Total Length"
        Me.OAL.Name = "OAL"
        '
        'Matl_Geom
        '
        Me.Matl_Geom.HeaderText = "Material Geometry"
        Me.Matl_Geom.Name = "Matl_Geom"
        '
        'Coating
        '
        Me.Coating.HeaderText = "Coating"
        Me.Coating.Name = "Coating"
        '
        'Make
        '
        Me.Make.HeaderText = "Make / Brand"
        Me.Make.Name = "Make"
        '
        'Drawing_Ref
        '
        Me.Drawing_Ref.HeaderText = "Drawing Ref"
        Me.Drawing_Ref.Name = "Drawing_Ref"
        '
        'Remarks
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.Remarks.DefaultCellStyle = DataGridViewCellStyle2
        Me.Remarks.HeaderText = "Remarks"
        Me.Remarks.MinimumWidth = 200
        Me.Remarks.Name = "Remarks"
        Me.Remarks.Width = 200
        '
        'Tools_Issue
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1008, 555)
        Me.Controls.Add(Me.Material)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.RadioButton4)
        Me.Controls.Add(Me.RadioButton3)
        Me.Controls.Add(Me.RadioButton6)
        Me.Controls.Add(Me.RadioButton5)
        Me.Controls.Add(Me.RadioButton2)
        Me.Controls.Add(Me.RadioButton1)
        Me.Controls.Add(Me.Add_Tool)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Search)
        Me.Controls.Add(Me.Issued_Location)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Cancel)
        Me.Controls.Add(Me.OK)
        Me.Controls.Add(Me.Part_Code)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Scan_Label)
        Me.Controls.Add(Me.ToolCode)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Cutting_Dia)
        Me.Controls.Add(Me.Tools_Type)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Tool_List)
        Me.Cursor = System.Windows.Forms.Cursors.Hand
        Me.MaximizeBox = False
        Me.Name = "Tools_Issue"
        Me.Text = "Tools_Issue"
        CType(Me.Tool_List, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Part_Code As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Scan_Label As Button
    Friend WithEvents ToolCode As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Cutting_Dia As TextBox
    Friend WithEvents Tools_Type As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Tool_List As DataGridView
    Friend WithEvents OK As Button
    Friend WithEvents Cancel As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents Issued_Location As ComboBox
    Friend WithEvents Search As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Add_Tool As Button
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents RadioButton5 As RadioButton
    Friend WithEvents RadioButton6 As RadioButton
    Friend WithEvents RadioButton3 As RadioButton
    Friend WithEvents RadioButton4 As RadioButton
    Friend WithEvents Button1 As Button
    Friend WithEvents Material As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Issue As DataGridViewCheckBoxColumn
    Friend WithEvents Tool_Code As DataGridViewTextBoxColumn
    Friend WithEvents Tool_Location As DataGridViewTextBoxColumn
    Friend WithEvents Condition_Status As DataGridViewTextBoxColumn
    Friend WithEvents Life As DataGridViewTextBoxColumn
    Friend WithEvents Tool_Type As DataGridViewTextBoxColumn
    Friend WithEvents Tool_Dia As DataGridViewTextBoxColumn
    Friend WithEvents Corner_Radii As DataGridViewTextBoxColumn
    Friend WithEvents Flute_Length As DataGridViewTextBoxColumn
    Friend WithEvents NoOf_Flutes As DataGridViewTextBoxColumn
    Friend WithEvents Neck_Length As DataGridViewTextBoxColumn
    Friend WithEvents OAL As DataGridViewTextBoxColumn
    Friend WithEvents Matl_Geom As DataGridViewTextBoxColumn
    Friend WithEvents Coating As DataGridViewTextBoxColumn
    Friend WithEvents Make As DataGridViewTextBoxColumn
    Friend WithEvents Drawing_Ref As DataGridViewTextBoxColumn
    Friend WithEvents Remarks As DataGridViewTextBoxColumn
End Class
