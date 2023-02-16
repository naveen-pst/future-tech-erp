<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Tools_Return
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Tools_Return))
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.RadioButton2 = New System.Windows.Forms.RadioButton()
        Me.RadioButton1 = New System.Windows.Forms.RadioButton()
        Me.Add_Tool = New System.Windows.Forms.Button()
        Me.Search = New System.Windows.Forms.Button()
        Me.Issued_Location = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Cancel = New System.Windows.Forms.Button()
        Me.OK = New System.Windows.Forms.Button()
        Me.Scan_Label = New System.Windows.Forms.Button()
        Me.ToolCode = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Tool_List = New System.Windows.Forms.DataGridView()
        Me.Retrn = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.Tool_Code = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Location = New System.Windows.Forms.DataGridViewTextBoxColumn()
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
        'RadioButton2
        '
        Me.RadioButton2.AutoSize = True
        Me.RadioButton2.Location = New System.Drawing.Point(232, 29)
        Me.RadioButton2.Name = "RadioButton2"
        Me.RadioButton2.Size = New System.Drawing.Size(132, 21)
        Me.RadioButton2.TabIndex = 60
        Me.RadioButton2.TabStop = True
        Me.RadioButton2.Text = "Enter Tool Code"
        Me.RadioButton2.UseVisualStyleBackColor = True
        '
        'RadioButton1
        '
        Me.RadioButton1.AutoSize = True
        Me.RadioButton1.Location = New System.Drawing.Point(232, 5)
        Me.RadioButton1.Name = "RadioButton1"
        Me.RadioButton1.Size = New System.Drawing.Size(100, 21)
        Me.RadioButton1.TabIndex = 59
        Me.RadioButton1.TabStop = True
        Me.RadioButton1.Text = "Scan Label"
        Me.RadioButton1.UseVisualStyleBackColor = True
        '
        'Add_Tool
        '
        Me.Add_Tool.BackColor = System.Drawing.Color.White
        Me.Add_Tool.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Add_Tool.Image = CType(resources.GetObject("Add_Tool.Image"), System.Drawing.Image)
        Me.Add_Tool.Location = New System.Drawing.Point(127, 36)
        Me.Add_Tool.Name = "Add_Tool"
        Me.Add_Tool.Size = New System.Drawing.Size(71, 38)
        Me.Add_Tool.TabIndex = 58
        Me.Add_Tool.UseVisualStyleBackColor = False
        '
        'Search
        '
        Me.Search.Image = CType(resources.GetObject("Search.Image"), System.Drawing.Image)
        Me.Search.Location = New System.Drawing.Point(127, 151)
        Me.Search.Name = "Search"
        Me.Search.Size = New System.Drawing.Size(65, 57)
        Me.Search.TabIndex = 57
        Me.Search.UseVisualStyleBackColor = True
        '
        'Issued_Location
        '
        Me.Issued_Location.Enabled = False
        Me.Issued_Location.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Issued_Location.FormattingEnabled = True
        Me.Issued_Location.Location = New System.Drawing.Point(102, 2)
        Me.Issued_Location.Name = "Issued_Location"
        Me.Issued_Location.Size = New System.Drawing.Size(111, 26)
        Me.Issued_Location.TabIndex = 56
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(5, 5)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(100, 18)
        Me.Label5.TabIndex = 55
        Me.Label5.Text = "Return From :"
        Me.Label5.UseWaitCursor = True
        '
        'Cancel
        '
        Me.Cancel.BackColor = System.Drawing.Color.LightGray
        Me.Cancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Cancel.Image = CType(resources.GetObject("Cancel.Image"), System.Drawing.Image)
        Me.Cancel.Location = New System.Drawing.Point(212, 374)
        Me.Cancel.Name = "Cancel"
        Me.Cancel.Size = New System.Drawing.Size(71, 38)
        Me.Cancel.TabIndex = 54
        Me.Cancel.UseVisualStyleBackColor = False
        '
        'OK
        '
        Me.OK.BackColor = System.Drawing.Color.Lime
        Me.OK.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.OK.Image = CType(resources.GetObject("OK.Image"), System.Drawing.Image)
        Me.OK.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.OK.Location = New System.Drawing.Point(22, 371)
        Me.OK.Name = "OK"
        Me.OK.Size = New System.Drawing.Size(150, 41)
        Me.OK.TabIndex = 53
        Me.OK.Text = "Return Tool"
        Me.OK.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.OK.UseVisualStyleBackColor = False
        '
        'Scan_Label
        '
        Me.Scan_Label.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Scan_Label.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Scan_Label.Location = New System.Drawing.Point(91, 80)
        Me.Scan_Label.Name = "Scan_Label"
        Me.Scan_Label.Size = New System.Drawing.Size(158, 32)
        Me.Scan_Label.TabIndex = 52
        Me.Scan_Label.Text = "Scan Tool Label"
        Me.Scan_Label.UseVisualStyleBackColor = True
        Me.Scan_Label.UseWaitCursor = True
        '
        'ToolCode
        '
        Me.ToolCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolCode.Location = New System.Drawing.Point(111, 121)
        Me.ToolCode.Name = "ToolCode"
        Me.ToolCode.Size = New System.Drawing.Size(111, 24)
        Me.ToolCode.TabIndex = 51
        Me.ToolCode.UseWaitCursor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(19, 121)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(86, 18)
        Me.Label2.TabIndex = 50
        Me.Label2.Text = "Tool Code :"
        Me.Label2.UseWaitCursor = True
        '
        'Tool_List
        '
        Me.Tool_List.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Tool_List.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Retrn, Me.Tool_Code, Me.Location, Me.Condition_Status, Me.Life, Me.Tool_Type, Me.Tool_Dia, Me.Corner_Radii, Me.Flute_Length, Me.NoOf_Flutes, Me.Neck_Length, Me.OAL, Me.Matl_Geom, Me.Coating, Me.Make, Me.Drawing_Ref, Me.Remarks})
        Me.Tool_List.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke
        Me.Tool_List.Location = New System.Drawing.Point(-1, 214)
        Me.Tool_List.Name = "Tool_List"
        Me.Tool_List.RowTemplate.Height = 24
        Me.Tool_List.Size = New System.Drawing.Size(1014, 117)
        Me.Tool_List.TabIndex = 49
        Me.Tool_List.UseWaitCursor = True
        '
        'Retrn
        '
        Me.Retrn.HeaderText = "Return"
        Me.Retrn.MinimumWidth = 80
        Me.Retrn.Name = "Retrn"
        Me.Retrn.ToolTipText = "Check if Tool has to be Returned"
        Me.Retrn.Width = 80
        '
        'Tool_Code
        '
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.Tool_Code.DefaultCellStyle = DataGridViewCellStyle7
        Me.Tool_Code.HeaderText = "Tool Code"
        Me.Tool_Code.Name = "Tool_Code"
        Me.Tool_Code.ToolTipText = "FT Tool Code"
        '
        'Location
        '
        Me.Location.HeaderText = "Tool Location"
        Me.Location.MinimumWidth = 75
        Me.Location.Name = "Location"
        Me.Location.Width = 75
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
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.Remarks.DefaultCellStyle = DataGridViewCellStyle8
        Me.Remarks.HeaderText = "Remarks"
        Me.Remarks.MinimumWidth = 200
        Me.Remarks.Name = "Remarks"
        Me.Remarks.Width = 200
        '
        'Tools_Return
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1010, 558)
        Me.Controls.Add(Me.RadioButton2)
        Me.Controls.Add(Me.RadioButton1)
        Me.Controls.Add(Me.Add_Tool)
        Me.Controls.Add(Me.Search)
        Me.Controls.Add(Me.Issued_Location)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Cancel)
        Me.Controls.Add(Me.OK)
        Me.Controls.Add(Me.Scan_Label)
        Me.Controls.Add(Me.ToolCode)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Tool_List)
        Me.Name = "Tools_Return"
        Me.Text = "Tool Return"
        CType(Me.Tool_List, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents Add_Tool As Button
    Friend WithEvents Search As Button
    Friend WithEvents Issued_Location As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Cancel As Button
    Friend WithEvents OK As Button
    Friend WithEvents Scan_Label As Button
    Friend WithEvents ToolCode As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Tool_List As DataGridView
    Friend WithEvents Retrn As DataGridViewCheckBoxColumn
    Friend WithEvents Tool_Code As DataGridViewTextBoxColumn
    Friend WithEvents Location As DataGridViewTextBoxColumn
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
