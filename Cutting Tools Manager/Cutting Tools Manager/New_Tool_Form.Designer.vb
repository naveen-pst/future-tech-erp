<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class New_Tool_Form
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(New_Tool_Form))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Total_Price = New System.Windows.Forms.TextBox()
        Me.Purchase_Qty = New System.Windows.Forms.TextBox()
        Me.Cust_Code = New System.Windows.Forms.TextBox()
        Me.Project_Code = New System.Windows.Forms.TextBox()
        Me.New_Tools = New System.Windows.Forms.SplitContainer()
        Me.Tax_Type = New System.Windows.Forms.ComboBox()
        Me.Tax_Type_Lbl = New System.Windows.Forms.Label()
        Me.GRN_No = New System.Windows.Forms.TextBox()
        Me.Inv_No = New System.Windows.Forms.TextBox()
        Me.Vendor = New System.Windows.Forms.ComboBox()
        Me.MainTool_ID = New System.Windows.Forms.TextBox()
        Me.Cust_Code_Lbl = New System.Windows.Forms.Label()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.Inv_Dt = New System.Windows.Forms.DateTimePicker()
        Me.MainTool_ID_Lbl = New System.Windows.Forms.Label()
        Me.Total_Price_Lbl = New System.Windows.Forms.Label()
        Me.GRN_Dt_Lbl = New System.Windows.Forms.Label()
        Me.GRN_No_Lbl = New System.Windows.Forms.Label()
        Me.Inv_Dt_Lbl = New System.Windows.Forms.Label()
        Me.Inv_No_Lbl = New System.Windows.Forms.Label()
        Me.Vendor_Lbl = New System.Windows.Forms.Label()
        Me.Purchase_Qty_Lbl = New System.Windows.Forms.Label()
        Me.Search = New System.Windows.Forms.Button()
        Me.Purchase_Remarks = New System.Windows.Forms.TextBox()
        Me.Purchase_Remarks_Lbl = New System.Windows.Forms.Label()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtSpec = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Finish_Mins_Lbl = New System.Windows.Forms.Label()
        Me.Rough_Mins_Lbl = New System.Windows.Forms.Label()
        Me.Tool_Mode_3 = New System.Windows.Forms.RadioButton()
        Me.Tool_Mode_2 = New System.Windows.Forms.RadioButton()
        Me.Tool_Mode_1 = New System.Windows.Forms.RadioButton()
        Me.Helix_Angle_ThreadSpec = New DisabledControls.ComboBoxEx()
        Me.Tool_Spec_Tolerance = New DisabledControls.ComboBoxEx()
        Me.Regrind_Status = New DisabledControls.ComboBoxEx()
        Me.Operation_UOP = New DisabledControls.ComboBoxEx()
        Me.Coating = New DisabledControls.ComboBoxEx()
        Me.Make = New DisabledControls.ComboBoxEx()
        Me.Matl_Geom = New DisabledControls.ComboBoxEx()
        Me.Tool_Matl = New DisabledControls.ComboBoxEx()
        Me.Neck_Type = New DisabledControls.ComboBoxEx()
        Me.CorRad = New DisabledControls.ComboBoxEx()
        Me.Tool_Type = New DisabledControls.ComboBoxEx()
        Me.Item_Type = New DisabledControls.ComboBoxEx()
        Me.Category_Select = New DisabledControls.ComboBoxEx()
        Me.Units = New DisabledControls.ComboBoxEx()
        Me.Mfg_Code = New System.Windows.Forms.TextBox()
        Me.Project_Code_Lbl = New System.Windows.Forms.Label()
        Me.Cutter_List = New System.Windows.Forms.ListBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Category_Code = New System.Windows.Forms.TextBox()
        Me.Neck_Type_Lbl = New System.Windows.Forms.Label()
        Me.Tool_Type_Lbl = New System.Windows.Forms.Label()
        Me.Unit_Lbl = New System.Windows.Forms.Label()
        Me.Type_SNo = New System.Windows.Forms.TextBox()
        Me.Tool_Code = New System.Windows.Forms.TextBox()
        Me.Flute_Len = New System.Windows.Forms.TextBox()
        Me.NoOf_Flutes = New System.Windows.Forms.TextBox()
        Me.Shank_Dia = New System.Windows.Forms.TextBox()
        Me.Cutting_Dia = New System.Windows.Forms.TextBox()
        Me.NoOf_Flutes_Lbl = New System.Windows.Forms.Label()
        Me.CorRad_Lbl = New System.Windows.Forms.Label()
        Me.Flute_Len_Lbl = New System.Windows.Forms.Label()
        Me.Shank_Dia_Lbl = New System.Windows.Forms.Label()
        Me.Cutting_Dia_Lbl = New System.Windows.Forms.Label()
        Me.Mfg_Code_Lbl = New System.Windows.Forms.Label()
        Me.Item_Type_Lbl = New System.Windows.Forms.Label()
        Me.Neck_Dia = New System.Windows.Forms.TextBox()
        Me.Neck_Dia_Lbl = New System.Windows.Forms.Label()
        Me.Operation_Lbl = New System.Windows.Forms.Label()
        Me.ToolLife_Rg = New System.Windows.Forms.TextBox()
        Me.ToolLife_Rg_Lbl = New System.Windows.Forms.Label()
        Me.Neck_Len = New System.Windows.Forms.TextBox()
        Me.Neck_Len_Lbl = New System.Windows.Forms.Label()
        Me.Total_Length = New System.Windows.Forms.TextBox()
        Me.Coating_Lbl = New System.Windows.Forms.Label()
        Me.Helix_Angle_Lbl = New System.Windows.Forms.Label()
        Me.Matl_Geom_Lbl = New System.Windows.Forms.Label()
        Me.Tool_Matl_Lbl = New System.Windows.Forms.Label()
        Me.Make_Lbl = New System.Windows.Forms.Label()
        Me.Total_Length_Lbl = New System.Windows.Forms.Label()
        Me.MOQ = New System.Windows.Forms.TextBox()
        Me.Lead_Time = New System.Windows.Forms.TextBox()
        Me.Lead_Time_Lbl = New System.Windows.Forms.Label()
        Me.Min_Inv = New System.Windows.Forms.TextBox()
        Me.Cutter_List_Lbl = New System.Windows.Forms.Label()
        Me.Regrind_Status_Lbl = New System.Windows.Forms.Label()
        Me.ToolLife_Fn = New System.Windows.Forms.TextBox()
        Me.ToolLife_Fn_Lbl = New System.Windows.Forms.Label()
        Me.Tool_Guide_Lbl = New System.Windows.Forms.Label()
        Me.Tool_Guide = New System.Windows.Forms.PictureBox()
        Me.Remarks = New System.Windows.Forms.TextBox()
        Me.Dwg_Ref = New System.Windows.Forms.TextBox()
        Me.MOQ_Lbl = New System.Windows.Forms.Label()
        Me.Remarks_Lbl = New System.Windows.Forms.Label()
        Me.Dwg_Ref_Lbl = New System.Windows.Forms.Label()
        Me.Tool_Spec_Lbl = New System.Windows.Forms.Label()
        Me.Min_Inv_Lbl = New System.Windows.Forms.Label()
        Me.Cancel = New System.Windows.Forms.Button()
        Me.OK = New System.Windows.Forms.Button()
        CType(Me.New_Tools, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.New_Tools.Panel1.SuspendLayout()
        Me.New_Tools.Panel2.SuspendLayout()
        Me.New_Tools.SuspendLayout()
        CType(Me.Tool_Guide, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Total_Price
        '
        Me.Total_Price.Location = New System.Drawing.Point(400, 129)
        Me.Total_Price.Name = "Total_Price"
        Me.Total_Price.Size = New System.Drawing.Size(111, 22)
        Me.Total_Price.TabIndex = 40
        Me.Total_Price.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.ToolTip1.SetToolTip(Me.Total_Price, "Total Price Without Tax")
        Me.Total_Price.Visible = False
        '
        'Purchase_Qty
        '
        Me.Purchase_Qty.Location = New System.Drawing.Point(160, 129)
        Me.Purchase_Qty.Name = "Purchase_Qty"
        Me.Purchase_Qty.Size = New System.Drawing.Size(84, 22)
        Me.Purchase_Qty.TabIndex = 39
        Me.Purchase_Qty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolTip1.SetToolTip(Me.Purchase_Qty, "Total Purchase Qty. for Item")
        Me.Purchase_Qty.Visible = False
        '
        'Cust_Code
        '
        Me.Cust_Code.Location = New System.Drawing.Point(160, 159)
        Me.Cust_Code.Name = "Cust_Code"
        Me.Cust_Code.Size = New System.Drawing.Size(84, 22)
        Me.Cust_Code.TabIndex = 42
        Me.Cust_Code.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolTip1.SetToolTip(Me.Cust_Code, "Enter Only if Applicable")
        Me.Cust_Code.Visible = False
        '
        'Project_Code
        '
        Me.Project_Code.Location = New System.Drawing.Point(517, 175)
        Me.Project_Code.Name = "Project_Code"
        Me.Project_Code.Size = New System.Drawing.Size(84, 22)
        Me.Project_Code.TabIndex = 6
        Me.Project_Code.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolTip1.SetToolTip(Me.Project_Code, "Enter Customer Code or Component Code Or Project name if Applicable Only")
        Me.Project_Code.Visible = False
        '
        'New_Tools
        '
        Me.New_Tools.FixedPanel = System.Windows.Forms.FixedPanel.Panel1
        Me.New_Tools.IsSplitterFixed = True
        Me.New_Tools.Location = New System.Drawing.Point(6, 2)
        Me.New_Tools.Name = "New_Tools"
        Me.New_Tools.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'New_Tools.Panel1
        '
        Me.New_Tools.Panel1.Controls.Add(Me.Tax_Type)
        Me.New_Tools.Panel1.Controls.Add(Me.Cust_Code)
        Me.New_Tools.Panel1.Controls.Add(Me.Tax_Type_Lbl)
        Me.New_Tools.Panel1.Controls.Add(Me.GRN_No)
        Me.New_Tools.Panel1.Controls.Add(Me.Inv_No)
        Me.New_Tools.Panel1.Controls.Add(Me.Vendor)
        Me.New_Tools.Panel1.Controls.Add(Me.Purchase_Qty)
        Me.New_Tools.Panel1.Controls.Add(Me.MainTool_ID)
        Me.New_Tools.Panel1.Controls.Add(Me.Cust_Code_Lbl)
        Me.New_Tools.Panel1.Controls.Add(Me.DateTimePicker1)
        Me.New_Tools.Panel1.Controls.Add(Me.Inv_Dt)
        Me.New_Tools.Panel1.Controls.Add(Me.MainTool_ID_Lbl)
        Me.New_Tools.Panel1.Controls.Add(Me.Total_Price)
        Me.New_Tools.Panel1.Controls.Add(Me.Total_Price_Lbl)
        Me.New_Tools.Panel1.Controls.Add(Me.GRN_Dt_Lbl)
        Me.New_Tools.Panel1.Controls.Add(Me.GRN_No_Lbl)
        Me.New_Tools.Panel1.Controls.Add(Me.Inv_Dt_Lbl)
        Me.New_Tools.Panel1.Controls.Add(Me.Inv_No_Lbl)
        Me.New_Tools.Panel1.Controls.Add(Me.Vendor_Lbl)
        Me.New_Tools.Panel1.Controls.Add(Me.Purchase_Qty_Lbl)
        Me.New_Tools.Panel1.Controls.Add(Me.Search)
        Me.New_Tools.Panel1.Controls.Add(Me.Purchase_Remarks)
        Me.New_Tools.Panel1.Controls.Add(Me.Purchase_Remarks_Lbl)
        '
        'New_Tools.Panel2
        '
        Me.New_Tools.Panel2.Controls.Add(Me.txtDescription)
        Me.New_Tools.Panel2.Controls.Add(Me.Label3)
        Me.New_Tools.Panel2.Controls.Add(Me.txtSpec)
        Me.New_Tools.Panel2.Controls.Add(Me.Label2)
        Me.New_Tools.Panel2.Controls.Add(Me.Finish_Mins_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Rough_Mins_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Tool_Mode_3)
        Me.New_Tools.Panel2.Controls.Add(Me.Tool_Mode_2)
        Me.New_Tools.Panel2.Controls.Add(Me.Tool_Mode_1)
        Me.New_Tools.Panel2.Controls.Add(Me.Helix_Angle_ThreadSpec)
        Me.New_Tools.Panel2.Controls.Add(Me.Tool_Spec_Tolerance)
        Me.New_Tools.Panel2.Controls.Add(Me.Regrind_Status)
        Me.New_Tools.Panel2.Controls.Add(Me.Operation_UOP)
        Me.New_Tools.Panel2.Controls.Add(Me.Coating)
        Me.New_Tools.Panel2.Controls.Add(Me.Make)
        Me.New_Tools.Panel2.Controls.Add(Me.Matl_Geom)
        Me.New_Tools.Panel2.Controls.Add(Me.Tool_Matl)
        Me.New_Tools.Panel2.Controls.Add(Me.Neck_Type)
        Me.New_Tools.Panel2.Controls.Add(Me.CorRad)
        Me.New_Tools.Panel2.Controls.Add(Me.Tool_Type)
        Me.New_Tools.Panel2.Controls.Add(Me.Item_Type)
        Me.New_Tools.Panel2.Controls.Add(Me.Category_Select)
        Me.New_Tools.Panel2.Controls.Add(Me.Units)
        Me.New_Tools.Panel2.Controls.Add(Me.Mfg_Code)
        Me.New_Tools.Panel2.Controls.Add(Me.Project_Code)
        Me.New_Tools.Panel2.Controls.Add(Me.Project_Code_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Cutter_List)
        Me.New_Tools.Panel2.Controls.Add(Me.Label1)
        Me.New_Tools.Panel2.Controls.Add(Me.Category_Code)
        Me.New_Tools.Panel2.Controls.Add(Me.Neck_Type_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Tool_Type_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Unit_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Type_SNo)
        Me.New_Tools.Panel2.Controls.Add(Me.Tool_Code)
        Me.New_Tools.Panel2.Controls.Add(Me.Flute_Len)
        Me.New_Tools.Panel2.Controls.Add(Me.NoOf_Flutes)
        Me.New_Tools.Panel2.Controls.Add(Me.Shank_Dia)
        Me.New_Tools.Panel2.Controls.Add(Me.Cutting_Dia)
        Me.New_Tools.Panel2.Controls.Add(Me.NoOf_Flutes_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.CorRad_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Flute_Len_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Shank_Dia_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Cutting_Dia_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Mfg_Code_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Item_Type_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Neck_Dia)
        Me.New_Tools.Panel2.Controls.Add(Me.Neck_Dia_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Operation_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.ToolLife_Rg)
        Me.New_Tools.Panel2.Controls.Add(Me.ToolLife_Rg_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Neck_Len)
        Me.New_Tools.Panel2.Controls.Add(Me.Neck_Len_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Total_Length)
        Me.New_Tools.Panel2.Controls.Add(Me.Coating_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Helix_Angle_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Matl_Geom_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Tool_Matl_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Make_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Total_Length_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.MOQ)
        Me.New_Tools.Panel2.Controls.Add(Me.Lead_Time)
        Me.New_Tools.Panel2.Controls.Add(Me.Lead_Time_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Min_Inv)
        Me.New_Tools.Panel2.Controls.Add(Me.Cutter_List_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Regrind_Status_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.ToolLife_Fn)
        Me.New_Tools.Panel2.Controls.Add(Me.ToolLife_Fn_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Tool_Guide_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Tool_Guide)
        Me.New_Tools.Panel2.Controls.Add(Me.Remarks)
        Me.New_Tools.Panel2.Controls.Add(Me.Dwg_Ref)
        Me.New_Tools.Panel2.Controls.Add(Me.MOQ_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Remarks_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Dwg_Ref_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Tool_Spec_Lbl)
        Me.New_Tools.Panel2.Controls.Add(Me.Min_Inv_Lbl)
        Me.New_Tools.Size = New System.Drawing.Size(955, 1050)
        Me.New_Tools.SplitterDistance = 292
        Me.New_Tools.SplitterWidth = 40
        Me.New_Tools.TabIndex = 0
        '
        'Tax_Type
        '
        Me.Tax_Type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Tax_Type.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Tax_Type.FormattingEnabled = True
        Me.Tax_Type.Location = New System.Drawing.Point(400, 159)
        Me.Tax_Type.Name = "Tax_Type"
        Me.Tax_Type.Size = New System.Drawing.Size(110, 24)
        Me.Tax_Type.TabIndex = 41
        Me.Tax_Type.Visible = False
        '
        'Tax_Type_Lbl
        '
        Me.Tax_Type_Lbl.Location = New System.Drawing.Point(250, 159)
        Me.Tax_Type_Lbl.Name = "Tax_Type_Lbl"
        Me.Tax_Type_Lbl.Size = New System.Drawing.Size(150, 17)
        Me.Tax_Type_Lbl.TabIndex = 296
        Me.Tax_Type_Lbl.Text = "Tax Type :"
        Me.Tax_Type_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Tax_Type_Lbl.Visible = False
        '
        'GRN_No
        '
        Me.GRN_No.Location = New System.Drawing.Point(160, 99)
        Me.GRN_No.Name = "GRN_No"
        Me.GRN_No.Size = New System.Drawing.Size(84, 22)
        Me.GRN_No.TabIndex = 37
        Me.GRN_No.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.GRN_No.Visible = False
        '
        'Inv_No
        '
        Me.Inv_No.Location = New System.Drawing.Point(160, 69)
        Me.Inv_No.Name = "Inv_No"
        Me.Inv_No.Size = New System.Drawing.Size(84, 22)
        Me.Inv_No.TabIndex = 35
        Me.Inv_No.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.Inv_No.Visible = False
        '
        'Vendor
        '
        Me.Vendor.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Vendor.FormattingEnabled = True
        Me.Vendor.Location = New System.Drawing.Point(160, 39)
        Me.Vendor.Name = "Vendor"
        Me.Vendor.Size = New System.Drawing.Size(197, 24)
        Me.Vendor.TabIndex = 34
        Me.Vendor.Visible = False
        '
        'MainTool_ID
        '
        Me.MainTool_ID.Location = New System.Drawing.Point(160, 12)
        Me.MainTool_ID.Name = "MainTool_ID"
        Me.MainTool_ID.Size = New System.Drawing.Size(146, 22)
        Me.MainTool_ID.TabIndex = 32
        Me.MainTool_ID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.MainTool_ID.Visible = False
        '
        'Cust_Code_Lbl
        '
        Me.Cust_Code_Lbl.Location = New System.Drawing.Point(3, 159)
        Me.Cust_Code_Lbl.Margin = New System.Windows.Forms.Padding(0)
        Me.Cust_Code_Lbl.Name = "Cust_Code_Lbl"
        Me.Cust_Code_Lbl.Size = New System.Drawing.Size(157, 17)
        Me.Cust_Code_Lbl.TabIndex = 132
        Me.Cust_Code_Lbl.Text = "Cust Code / Part Code :"
        Me.Cust_Code_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Cust_Code_Lbl.Visible = False
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker1.Location = New System.Drawing.Point(400, 99)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(111, 22)
        Me.DateTimePicker1.TabIndex = 38
        Me.DateTimePicker1.Visible = False
        '
        'Inv_Dt
        '
        Me.Inv_Dt.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.Inv_Dt.Location = New System.Drawing.Point(400, 69)
        Me.Inv_Dt.Name = "Inv_Dt"
        Me.Inv_Dt.Size = New System.Drawing.Size(111, 22)
        Me.Inv_Dt.TabIndex = 36
        Me.Inv_Dt.Visible = False
        '
        'MainTool_ID_Lbl
        '
        Me.MainTool_ID_Lbl.Location = New System.Drawing.Point(3, 14)
        Me.MainTool_ID_Lbl.Margin = New System.Windows.Forms.Padding(0)
        Me.MainTool_ID_Lbl.Name = "MainTool_ID_Lbl"
        Me.MainTool_ID_Lbl.Size = New System.Drawing.Size(157, 17)
        Me.MainTool_ID_Lbl.TabIndex = 130
        Me.MainTool_ID_Lbl.Text = "Main Tool ID :"
        Me.MainTool_ID_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.MainTool_ID_Lbl.Visible = False
        '
        'Total_Price_Lbl
        '
        Me.Total_Price_Lbl.Location = New System.Drawing.Point(250, 129)
        Me.Total_Price_Lbl.Name = "Total_Price_Lbl"
        Me.Total_Price_Lbl.Size = New System.Drawing.Size(150, 17)
        Me.Total_Price_Lbl.TabIndex = 129
        Me.Total_Price_Lbl.Text = "Total Price :"
        Me.Total_Price_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Total_Price_Lbl.Visible = False
        '
        'GRN_Dt_Lbl
        '
        Me.GRN_Dt_Lbl.Location = New System.Drawing.Point(250, 99)
        Me.GRN_Dt_Lbl.Name = "GRN_Dt_Lbl"
        Me.GRN_Dt_Lbl.Size = New System.Drawing.Size(150, 17)
        Me.GRN_Dt_Lbl.TabIndex = 128
        Me.GRN_Dt_Lbl.Text = "GRN Dt. :"
        Me.GRN_Dt_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.GRN_Dt_Lbl.Visible = False
        '
        'GRN_No_Lbl
        '
        Me.GRN_No_Lbl.Location = New System.Drawing.Point(3, 99)
        Me.GRN_No_Lbl.Margin = New System.Windows.Forms.Padding(0)
        Me.GRN_No_Lbl.Name = "GRN_No_Lbl"
        Me.GRN_No_Lbl.Size = New System.Drawing.Size(157, 17)
        Me.GRN_No_Lbl.TabIndex = 127
        Me.GRN_No_Lbl.Text = "GRN No. :"
        Me.GRN_No_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.GRN_No_Lbl.Visible = False
        '
        'Inv_Dt_Lbl
        '
        Me.Inv_Dt_Lbl.Location = New System.Drawing.Point(250, 69)
        Me.Inv_Dt_Lbl.Name = "Inv_Dt_Lbl"
        Me.Inv_Dt_Lbl.Size = New System.Drawing.Size(150, 17)
        Me.Inv_Dt_Lbl.TabIndex = 126
        Me.Inv_Dt_Lbl.Text = "Invoice Dt. :"
        Me.Inv_Dt_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Inv_Dt_Lbl.Visible = False
        '
        'Inv_No_Lbl
        '
        Me.Inv_No_Lbl.Location = New System.Drawing.Point(3, 69)
        Me.Inv_No_Lbl.Margin = New System.Windows.Forms.Padding(0)
        Me.Inv_No_Lbl.Name = "Inv_No_Lbl"
        Me.Inv_No_Lbl.Size = New System.Drawing.Size(157, 17)
        Me.Inv_No_Lbl.TabIndex = 125
        Me.Inv_No_Lbl.Text = "Invoice No. :"
        Me.Inv_No_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Inv_No_Lbl.Visible = False
        '
        'Vendor_Lbl
        '
        Me.Vendor_Lbl.Location = New System.Drawing.Point(3, 42)
        Me.Vendor_Lbl.Margin = New System.Windows.Forms.Padding(0)
        Me.Vendor_Lbl.Name = "Vendor_Lbl"
        Me.Vendor_Lbl.Size = New System.Drawing.Size(157, 17)
        Me.Vendor_Lbl.TabIndex = 124
        Me.Vendor_Lbl.Text = "Vendor :"
        Me.Vendor_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Vendor_Lbl.Visible = False
        '
        'Purchase_Qty_Lbl
        '
        Me.Purchase_Qty_Lbl.Location = New System.Drawing.Point(3, 129)
        Me.Purchase_Qty_Lbl.Margin = New System.Windows.Forms.Padding(0)
        Me.Purchase_Qty_Lbl.Name = "Purchase_Qty_Lbl"
        Me.Purchase_Qty_Lbl.Size = New System.Drawing.Size(157, 17)
        Me.Purchase_Qty_Lbl.TabIndex = 123
        Me.Purchase_Qty_Lbl.Text = "Purchase Qty. :"
        Me.Purchase_Qty_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Purchase_Qty_Lbl.Visible = False
        '
        'Search
        '
        Me.Search.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Search.Image = CType(resources.GetObject("Search.Image"), System.Drawing.Image)
        Me.Search.Location = New System.Drawing.Point(305, 9)
        Me.Search.Name = "Search"
        Me.Search.Size = New System.Drawing.Size(27, 29)
        Me.Search.TabIndex = 33
        Me.Search.UseVisualStyleBackColor = True
        Me.Search.Visible = False
        '
        'Purchase_Remarks
        '
        Me.Purchase_Remarks.Location = New System.Drawing.Point(160, 189)
        Me.Purchase_Remarks.Multiline = True
        Me.Purchase_Remarks.Name = "Purchase_Remarks"
        Me.Purchase_Remarks.Size = New System.Drawing.Size(351, 71)
        Me.Purchase_Remarks.TabIndex = 43
        Me.Purchase_Remarks.Visible = False
        '
        'Purchase_Remarks_Lbl
        '
        Me.Purchase_Remarks_Lbl.Location = New System.Drawing.Point(3, 190)
        Me.Purchase_Remarks_Lbl.Name = "Purchase_Remarks_Lbl"
        Me.Purchase_Remarks_Lbl.Size = New System.Drawing.Size(157, 17)
        Me.Purchase_Remarks_Lbl.TabIndex = 122
        Me.Purchase_Remarks_Lbl.Text = "Purchase Remarks :"
        Me.Purchase_Remarks_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Purchase_Remarks_Lbl.Visible = False
        '
        'txtDescription
        '
        Me.txtDescription.Location = New System.Drawing.Point(160, 151)
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(441, 22)
        Me.txtDescription.TabIndex = 304
        Me.txtDescription.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label3
        '
        Me.Label3.Location = New System.Drawing.Point(0, 150)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(157, 20)
        Me.Label3.TabIndex = 305
        Me.Label3.Text = "Description :"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtSpec
        '
        Me.txtSpec.Location = New System.Drawing.Point(160, 127)
        Me.txtSpec.Name = "txtSpec"
        Me.txtSpec.ReadOnly = True
        Me.txtSpec.Size = New System.Drawing.Size(441, 22)
        Me.txtSpec.TabIndex = 302
        '
        'Label2
        '
        Me.Label2.Location = New System.Drawing.Point(0, 126)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(157, 20)
        Me.Label2.TabIndex = 303
        Me.Label2.Text = "Spec:"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Finish_Mins_Lbl
        '
        Me.Finish_Mins_Lbl.Location = New System.Drawing.Point(245, 443)
        Me.Finish_Mins_Lbl.Name = "Finish_Mins_Lbl"
        Me.Finish_Mins_Lbl.Size = New System.Drawing.Size(138, 20)
        Me.Finish_Mins_Lbl.TabIndex = 301
        Me.Finish_Mins_Lbl.Text = "Mins Per Tool"
        Me.Finish_Mins_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Finish_Mins_Lbl.Visible = False
        '
        'Rough_Mins_Lbl
        '
        Me.Rough_Mins_Lbl.Location = New System.Drawing.Point(245, 415)
        Me.Rough_Mins_Lbl.Name = "Rough_Mins_Lbl"
        Me.Rough_Mins_Lbl.Size = New System.Drawing.Size(136, 20)
        Me.Rough_Mins_Lbl.TabIndex = 300
        Me.Rough_Mins_Lbl.Text = "Mins Per Tool"
        Me.Rough_Mins_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Rough_Mins_Lbl.UseCompatibleTextRendering = True
        Me.Rough_Mins_Lbl.Visible = False
        '
        'Tool_Mode_3
        '
        Me.Tool_Mode_3.AutoSize = True
        Me.Tool_Mode_3.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tool_Mode_3.Location = New System.Drawing.Point(528, -4)
        Me.Tool_Mode_3.Name = "Tool_Mode_3"
        Me.Tool_Mode_3.Size = New System.Drawing.Size(155, 21)
        Me.Tool_Mode_3.TabIndex = 299
        Me.Tool_Mode_3.TabStop = True
        Me.Tool_Mode_3.Text = "Transfer Temp Tool"
        Me.Tool_Mode_3.UseVisualStyleBackColor = True
        Me.Tool_Mode_3.Visible = False
        '
        'Tool_Mode_2
        '
        Me.Tool_Mode_2.AutoSize = True
        Me.Tool_Mode_2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tool_Mode_2.Location = New System.Drawing.Point(411, -4)
        Me.Tool_Mode_2.Name = "Tool_Mode_2"
        Me.Tool_Mode_2.Size = New System.Drawing.Size(97, 21)
        Me.Tool_Mode_2.TabIndex = 298
        Me.Tool_Mode_2.TabStop = True
        Me.Tool_Mode_2.Text = "Temp Tool"
        Me.Tool_Mode_2.UseVisualStyleBackColor = True
        Me.Tool_Mode_2.Visible = False
        '
        'Tool_Mode_1
        '
        Me.Tool_Mode_1.AutoSize = True
        Me.Tool_Mode_1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tool_Mode_1.Location = New System.Drawing.Point(309, -4)
        Me.Tool_Mode_1.Name = "Tool_Mode_1"
        Me.Tool_Mode_1.Size = New System.Drawing.Size(88, 21)
        Me.Tool_Mode_1.TabIndex = 297
        Me.Tool_Mode_1.TabStop = True
        Me.Tool_Mode_1.Text = "New Tool"
        Me.Tool_Mode_1.UseVisualStyleBackColor = True
        '
        'Helix_Angle_ThreadSpec
        '
        Me.Helix_Angle_ThreadSpec.BackColorDisabled = System.Drawing.Color.White
        Me.Helix_Angle_ThreadSpec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple
        Me.Helix_Angle_ThreadSpec.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Helix_Angle_ThreadSpec.ForeColorDisabled = System.Drawing.SystemColors.ControlText
        Me.Helix_Angle_ThreadSpec.FormattingEnabled = True
        Me.Helix_Angle_ThreadSpec.Location = New System.Drawing.Point(517, 325)
        Me.Helix_Angle_ThreadSpec.Name = "Helix_Angle_ThreadSpec"
        Me.Helix_Angle_ThreadSpec.Size = New System.Drawing.Size(121, 24)
        Me.Helix_Angle_ThreadSpec.TabIndex = 16
        Me.Helix_Angle_ThreadSpec.Visible = False
        '
        'Tool_Spec_Tolerance
        '
        Me.Tool_Spec_Tolerance.BackColorDisabled = System.Drawing.Color.White
        Me.Tool_Spec_Tolerance.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Tool_Spec_Tolerance.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Tool_Spec_Tolerance.ForeColorDisabled = System.Drawing.SystemColors.ControlText
        Me.Tool_Spec_Tolerance.FormattingEnabled = True
        Me.Tool_Spec_Tolerance.Location = New System.Drawing.Point(160, 475)
        Me.Tool_Spec_Tolerance.Name = "Tool_Spec_Tolerance"
        Me.Tool_Spec_Tolerance.Size = New System.Drawing.Size(221, 24)
        Me.Tool_Spec_Tolerance.TabIndex = 25
        Me.Tool_Spec_Tolerance.Visible = False
        '
        'Regrind_Status
        '
        Me.Regrind_Status.BackColorDisabled = System.Drawing.Color.White
        Me.Regrind_Status.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Regrind_Status.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Regrind_Status.ForeColorDisabled = System.Drawing.SystemColors.ControlText
        Me.Regrind_Status.FormattingEnabled = True
        Me.Regrind_Status.Location = New System.Drawing.Point(517, 445)
        Me.Regrind_Status.Name = "Regrind_Status"
        Me.Regrind_Status.Size = New System.Drawing.Size(121, 24)
        Me.Regrind_Status.TabIndex = 24
        Me.Regrind_Status.Visible = False
        '
        'Operation_UOP
        '
        Me.Operation_UOP.BackColorDisabled = System.Drawing.Color.White
        Me.Operation_UOP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Operation_UOP.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Operation_UOP.ForeColorDisabled = System.Drawing.SystemColors.ControlText
        Me.Operation_UOP.FormattingEnabled = True
        Me.Operation_UOP.Location = New System.Drawing.Point(517, 415)
        Me.Operation_UOP.Name = "Operation_UOP"
        Me.Operation_UOP.Size = New System.Drawing.Size(121, 24)
        Me.Operation_UOP.TabIndex = 21
        Me.Operation_UOP.Visible = False
        '
        'Coating
        '
        Me.Coating.BackColorDisabled = System.Drawing.Color.White
        Me.Coating.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Coating.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Coating.ForeColorDisabled = System.Drawing.SystemColors.ControlText
        Me.Coating.FormattingEnabled = True
        Me.Coating.Location = New System.Drawing.Point(517, 385)
        Me.Coating.Name = "Coating"
        Me.Coating.Size = New System.Drawing.Size(121, 24)
        Me.Coating.Sorted = True
        Me.Coating.TabIndex = 20
        Me.Coating.Visible = False
        '
        'Make
        '
        Me.Make.BackColorDisabled = System.Drawing.Color.White
        Me.Make.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Make.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Make.ForeColorDisabled = System.Drawing.SystemColors.ControlText
        Me.Make.FormattingEnabled = True
        Me.Make.Location = New System.Drawing.Point(517, 355)
        Me.Make.Name = "Make"
        Me.Make.Size = New System.Drawing.Size(121, 24)
        Me.Make.Sorted = True
        Me.Make.TabIndex = 18
        Me.Make.Visible = False
        '
        'Matl_Geom
        '
        Me.Matl_Geom.BackColorDisabled = System.Drawing.Color.White
        Me.Matl_Geom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Matl_Geom.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Matl_Geom.ForeColorDisabled = System.Drawing.SystemColors.ControlText
        Me.Matl_Geom.FormattingEnabled = True
        Me.Matl_Geom.Location = New System.Drawing.Point(160, 385)
        Me.Matl_Geom.Name = "Matl_Geom"
        Me.Matl_Geom.Size = New System.Drawing.Size(221, 24)
        Me.Matl_Geom.Sorted = True
        Me.Matl_Geom.TabIndex = 19
        Me.Matl_Geom.Visible = False
        '
        'Tool_Matl
        '
        Me.Tool_Matl.BackColorDisabled = System.Drawing.Color.White
        Me.Tool_Matl.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Tool_Matl.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Tool_Matl.ForeColorDisabled = System.Drawing.SystemColors.ControlText
        Me.Tool_Matl.FormattingEnabled = True
        Me.Tool_Matl.Location = New System.Drawing.Point(160, 355)
        Me.Tool_Matl.Name = "Tool_Matl"
        Me.Tool_Matl.Size = New System.Drawing.Size(221, 24)
        Me.Tool_Matl.TabIndex = 17
        Me.Tool_Matl.Visible = False
        '
        'Neck_Type
        '
        Me.Neck_Type.BackColorDisabled = System.Drawing.Color.White
        Me.Neck_Type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Neck_Type.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Neck_Type.ForeColorDisabled = System.Drawing.SystemColors.ControlText
        Me.Neck_Type.FormattingEnabled = True
        Me.Neck_Type.Location = New System.Drawing.Point(517, 233)
        Me.Neck_Type.Name = "Neck_Type"
        Me.Neck_Type.Size = New System.Drawing.Size(121, 24)
        Me.Neck_Type.TabIndex = 10
        Me.Neck_Type.Visible = False
        '
        'CorRad
        '
        Me.CorRad.BackColorDisabled = System.Drawing.Color.White
        Me.CorRad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple
        Me.CorRad.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CorRad.ForeColorDisabled = System.Drawing.SystemColors.ControlText
        Me.CorRad.FormattingEnabled = True
        Me.CorRad.Location = New System.Drawing.Point(517, 205)
        Me.CorRad.Name = "CorRad"
        Me.CorRad.Size = New System.Drawing.Size(121, 24)
        Me.CorRad.TabIndex = 8
        Me.CorRad.Visible = False
        '
        'Tool_Type
        '
        Me.Tool_Type.BackColorDisabled = System.Drawing.Color.White
        Me.Tool_Type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Tool_Type.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Tool_Type.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tool_Type.ForeColorDisabled = System.Drawing.SystemColors.ControlText
        Me.Tool_Type.FormattingEnabled = True
        Me.Tool_Type.Location = New System.Drawing.Point(160, 93)
        Me.Tool_Type.Name = "Tool_Type"
        Me.Tool_Type.Size = New System.Drawing.Size(221, 28)
        Me.Tool_Type.TabIndex = 4
        Me.Tool_Type.Visible = False
        '
        'Item_Type
        '
        Me.Item_Type.BackColorDisabled = System.Drawing.Color.White
        Me.Item_Type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Item_Type.Enabled = False
        Me.Item_Type.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Item_Type.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Item_Type.ForeColorDisabled = System.Drawing.SystemColors.ControlText
        Me.Item_Type.FormattingEnabled = True
        Me.Item_Type.Location = New System.Drawing.Point(160, 61)
        Me.Item_Type.Name = "Item_Type"
        Me.Item_Type.Size = New System.Drawing.Size(383, 28)
        Me.Item_Type.TabIndex = 3
        '
        'Category_Select
        '
        Me.Category_Select.BackColorDisabled = System.Drawing.Color.White
        Me.Category_Select.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Category_Select.Enabled = False
        Me.Category_Select.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Category_Select.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Category_Select.ForeColorDisabled = System.Drawing.SystemColors.ControlText
        Me.Category_Select.FormattingEnabled = True
        Me.Category_Select.Location = New System.Drawing.Point(160, 29)
        Me.Category_Select.Name = "Category_Select"
        Me.Category_Select.Size = New System.Drawing.Size(383, 28)
        Me.Category_Select.TabIndex = 2
        '
        'Units
        '
        Me.Units.BackColorDisabled = System.Drawing.Color.White
        Me.Units.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Units.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Units.ForeColorDisabled = System.Drawing.SystemColors.ControlText
        Me.Units.FormattingEnabled = True
        Me.Units.Location = New System.Drawing.Point(160, -7)
        Me.Units.Name = "Units"
        Me.Units.Size = New System.Drawing.Size(121, 24)
        Me.Units.TabIndex = 1
        '
        'Mfg_Code
        '
        Me.Mfg_Code.Location = New System.Drawing.Point(160, 175)
        Me.Mfg_Code.Name = "Mfg_Code"
        Me.Mfg_Code.Size = New System.Drawing.Size(221, 22)
        Me.Mfg_Code.TabIndex = 5
        Me.Mfg_Code.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.Mfg_Code.Visible = False
        '
        'Project_Code_Lbl
        '
        Me.Project_Code_Lbl.Location = New System.Drawing.Point(357, 175)
        Me.Project_Code_Lbl.Name = "Project_Code_Lbl"
        Me.Project_Code_Lbl.Size = New System.Drawing.Size(157, 20)
        Me.Project_Code_Lbl.TabIndex = 296
        Me.Project_Code_Lbl.Text = "Project Code :"
        Me.Project_Code_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Project_Code_Lbl.Visible = False
        '
        'Cutter_List
        '
        Me.Cutter_List.FormattingEnabled = True
        Me.Cutter_List.ItemHeight = 16
        Me.Cutter_List.Location = New System.Drawing.Point(396, 590)
        Me.Cutter_List.Name = "Cutter_List"
        Me.Cutter_List.ScrollAlwaysVisible = True
        Me.Cutter_List.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple
        Me.Cutter_List.Size = New System.Drawing.Size(231, 100)
        Me.Cutter_List.TabIndex = 30
        Me.Cutter_List.Visible = False
        '
        'Label1
        '
        Me.Label1.Location = New System.Drawing.Point(0, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(157, 20)
        Me.Label1.TabIndex = 294
        Me.Label1.Text = "Item Category :"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Category_Code
        '
        Me.Category_Code.BackColor = System.Drawing.SystemColors.InactiveBorder
        Me.Category_Code.Enabled = False
        Me.Category_Code.Font = New System.Drawing.Font("Courier New", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Category_Code.Location = New System.Drawing.Point(561, 36)
        Me.Category_Code.Name = "Category_Code"
        Me.Category_Code.Size = New System.Drawing.Size(40, 22)
        Me.Category_Code.TabIndex = 292
        Me.Category_Code.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Neck_Type_Lbl
        '
        Me.Neck_Type_Lbl.Location = New System.Drawing.Point(367, 234)
        Me.Neck_Type_Lbl.Name = "Neck_Type_Lbl"
        Me.Neck_Type_Lbl.Size = New System.Drawing.Size(150, 17)
        Me.Neck_Type_Lbl.TabIndex = 291
        Me.Neck_Type_Lbl.Text = "Neck Type :"
        Me.Neck_Type_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Neck_Type_Lbl.Visible = False
        '
        'Tool_Type_Lbl
        '
        Me.Tool_Type_Lbl.Location = New System.Drawing.Point(0, 97)
        Me.Tool_Type_Lbl.Name = "Tool_Type_Lbl"
        Me.Tool_Type_Lbl.Size = New System.Drawing.Size(157, 24)
        Me.Tool_Type_Lbl.TabIndex = 290
        Me.Tool_Type_Lbl.Text = "Tool Type :"
        Me.Tool_Type_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Tool_Type_Lbl.Visible = False
        '
        'Unit_Lbl
        '
        Me.Unit_Lbl.Location = New System.Drawing.Point(0, -7)
        Me.Unit_Lbl.Name = "Unit_Lbl"
        Me.Unit_Lbl.Size = New System.Drawing.Size(157, 20)
        Me.Unit_Lbl.TabIndex = 289
        Me.Unit_Lbl.Text = "Unit of Measurement :"
        Me.Unit_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Type_SNo
        '
        Me.Type_SNo.BackColor = System.Drawing.SystemColors.InactiveBorder
        Me.Type_SNo.Enabled = False
        Me.Type_SNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Type_SNo.Location = New System.Drawing.Point(561, 93)
        Me.Type_SNo.Name = "Type_SNo"
        Me.Type_SNo.Size = New System.Drawing.Size(40, 22)
        Me.Type_SNo.TabIndex = 288
        Me.Type_SNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Tool_Code
        '
        Me.Tool_Code.BackColor = System.Drawing.SystemColors.InactiveBorder
        Me.Tool_Code.Enabled = False
        Me.Tool_Code.Font = New System.Drawing.Font("Courier New", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tool_Code.Location = New System.Drawing.Point(561, 64)
        Me.Tool_Code.Name = "Tool_Code"
        Me.Tool_Code.Size = New System.Drawing.Size(40, 22)
        Me.Tool_Code.TabIndex = 287
        Me.Tool_Code.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Flute_Len
        '
        Me.Flute_Len.Location = New System.Drawing.Point(160, 235)
        Me.Flute_Len.Name = "Flute_Len"
        Me.Flute_Len.Size = New System.Drawing.Size(84, 22)
        Me.Flute_Len.TabIndex = 9
        Me.Flute_Len.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.Flute_Len.Visible = False
        '
        'NoOf_Flutes
        '
        Me.NoOf_Flutes.Location = New System.Drawing.Point(160, 265)
        Me.NoOf_Flutes.Name = "NoOf_Flutes"
        Me.NoOf_Flutes.Size = New System.Drawing.Size(84, 22)
        Me.NoOf_Flutes.TabIndex = 12
        Me.NoOf_Flutes.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.NoOf_Flutes.Visible = False
        '
        'Shank_Dia
        '
        Me.Shank_Dia.Enabled = False
        Me.Shank_Dia.Location = New System.Drawing.Point(517, 265)
        Me.Shank_Dia.Name = "Shank_Dia"
        Me.Shank_Dia.Size = New System.Drawing.Size(84, 22)
        Me.Shank_Dia.TabIndex = 11
        Me.Shank_Dia.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.Shank_Dia.Visible = False
        '
        'Cutting_Dia
        '
        Me.Cutting_Dia.Location = New System.Drawing.Point(160, 205)
        Me.Cutting_Dia.Name = "Cutting_Dia"
        Me.Cutting_Dia.Size = New System.Drawing.Size(84, 22)
        Me.Cutting_Dia.TabIndex = 7
        Me.Cutting_Dia.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.Cutting_Dia.Visible = False
        Me.Cutting_Dia.WordWrap = False
        '
        'NoOf_Flutes_Lbl
        '
        Me.NoOf_Flutes_Lbl.Location = New System.Drawing.Point(10, 265)
        Me.NoOf_Flutes_Lbl.Name = "NoOf_Flutes_Lbl"
        Me.NoOf_Flutes_Lbl.Size = New System.Drawing.Size(150, 17)
        Me.NoOf_Flutes_Lbl.TabIndex = 286
        Me.NoOf_Flutes_Lbl.Text = "No. Of Flutes :"
        Me.NoOf_Flutes_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.NoOf_Flutes_Lbl.Visible = False
        '
        'CorRad_Lbl
        '
        Me.CorRad_Lbl.Location = New System.Drawing.Point(367, 208)
        Me.CorRad_Lbl.Name = "CorRad_Lbl"
        Me.CorRad_Lbl.Size = New System.Drawing.Size(150, 17)
        Me.CorRad_Lbl.TabIndex = 285
        Me.CorRad_Lbl.Text = "Corner Radii :"
        Me.CorRad_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CorRad_Lbl.Visible = False
        '
        'Flute_Len_Lbl
        '
        Me.Flute_Len_Lbl.Location = New System.Drawing.Point(0, 235)
        Me.Flute_Len_Lbl.Name = "Flute_Len_Lbl"
        Me.Flute_Len_Lbl.Size = New System.Drawing.Size(157, 20)
        Me.Flute_Len_Lbl.TabIndex = 278
        Me.Flute_Len_Lbl.Text = "Flute Length :"
        Me.Flute_Len_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Flute_Len_Lbl.Visible = False
        '
        'Shank_Dia_Lbl
        '
        Me.Shank_Dia_Lbl.Location = New System.Drawing.Point(357, 265)
        Me.Shank_Dia_Lbl.Name = "Shank_Dia_Lbl"
        Me.Shank_Dia_Lbl.Size = New System.Drawing.Size(157, 17)
        Me.Shank_Dia_Lbl.TabIndex = 276
        Me.Shank_Dia_Lbl.Text = "Shank Ø :"
        Me.Shank_Dia_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Shank_Dia_Lbl.Visible = False
        '
        'Cutting_Dia_Lbl
        '
        Me.Cutting_Dia_Lbl.BackColor = System.Drawing.SystemColors.Control
        Me.Cutting_Dia_Lbl.Location = New System.Drawing.Point(0, 204)
        Me.Cutting_Dia_Lbl.Name = "Cutting_Dia_Lbl"
        Me.Cutting_Dia_Lbl.Size = New System.Drawing.Size(157, 20)
        Me.Cutting_Dia_Lbl.TabIndex = 274
        Me.Cutting_Dia_Lbl.Text = "Cutting Ø :"
        Me.Cutting_Dia_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Cutting_Dia_Lbl.Visible = False
        '
        'Mfg_Code_Lbl
        '
        Me.Mfg_Code_Lbl.Location = New System.Drawing.Point(0, 174)
        Me.Mfg_Code_Lbl.Name = "Mfg_Code_Lbl"
        Me.Mfg_Code_Lbl.Size = New System.Drawing.Size(157, 20)
        Me.Mfg_Code_Lbl.TabIndex = 273
        Me.Mfg_Code_Lbl.Text = "Manufacturers Code :"
        Me.Mfg_Code_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Mfg_Code_Lbl.Visible = False
        '
        'Item_Type_Lbl
        '
        Me.Item_Type_Lbl.Location = New System.Drawing.Point(0, 63)
        Me.Item_Type_Lbl.Name = "Item_Type_Lbl"
        Me.Item_Type_Lbl.Size = New System.Drawing.Size(157, 20)
        Me.Item_Type_Lbl.TabIndex = 270
        Me.Item_Type_Lbl.Text = "Item Type to Add :"
        Me.Item_Type_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Neck_Dia
        '
        Me.Neck_Dia.Location = New System.Drawing.Point(517, 295)
        Me.Neck_Dia.Name = "Neck_Dia"
        Me.Neck_Dia.Size = New System.Drawing.Size(84, 22)
        Me.Neck_Dia.TabIndex = 14
        Me.Neck_Dia.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.Neck_Dia.Visible = False
        '
        'Neck_Dia_Lbl
        '
        Me.Neck_Dia_Lbl.Location = New System.Drawing.Point(367, 296)
        Me.Neck_Dia_Lbl.Name = "Neck_Dia_Lbl"
        Me.Neck_Dia_Lbl.Size = New System.Drawing.Size(150, 17)
        Me.Neck_Dia_Lbl.TabIndex = 269
        Me.Neck_Dia_Lbl.Text = "Neck Ø :"
        Me.Neck_Dia_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Neck_Dia_Lbl.Visible = False
        '
        'Operation_Lbl
        '
        Me.Operation_Lbl.Location = New System.Drawing.Point(367, 417)
        Me.Operation_Lbl.Name = "Operation_Lbl"
        Me.Operation_Lbl.Size = New System.Drawing.Size(150, 17)
        Me.Operation_Lbl.TabIndex = 268
        Me.Operation_Lbl.Text = "Operation Type :"
        Me.Operation_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Operation_Lbl.Visible = False
        '
        'ToolLife_Rg
        '
        Me.ToolLife_Rg.Location = New System.Drawing.Point(160, 415)
        Me.ToolLife_Rg.Name = "ToolLife_Rg"
        Me.ToolLife_Rg.Size = New System.Drawing.Size(84, 22)
        Me.ToolLife_Rg.TabIndex = 22
        Me.ToolLife_Rg.Text = "0"
        Me.ToolLife_Rg.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolLife_Rg.Visible = False
        '
        'ToolLife_Rg_Lbl
        '
        Me.ToolLife_Rg_Lbl.Location = New System.Drawing.Point(0, 415)
        Me.ToolLife_Rg_Lbl.Name = "ToolLife_Rg_Lbl"
        Me.ToolLife_Rg_Lbl.Size = New System.Drawing.Size(157, 20)
        Me.ToolLife_Rg_Lbl.TabIndex = 267
        Me.ToolLife_Rg_Lbl.Text = "Tool Life in Roughing :"
        Me.ToolLife_Rg_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.ToolLife_Rg_Lbl.Visible = False
        '
        'Neck_Len
        '
        Me.Neck_Len.Location = New System.Drawing.Point(160, 295)
        Me.Neck_Len.Name = "Neck_Len"
        Me.Neck_Len.Size = New System.Drawing.Size(84, 22)
        Me.Neck_Len.TabIndex = 13
        Me.Neck_Len.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.Neck_Len.Visible = False
        '
        'Neck_Len_Lbl
        '
        Me.Neck_Len_Lbl.Location = New System.Drawing.Point(0, 294)
        Me.Neck_Len_Lbl.Name = "Neck_Len_Lbl"
        Me.Neck_Len_Lbl.Size = New System.Drawing.Size(157, 20)
        Me.Neck_Len_Lbl.TabIndex = 266
        Me.Neck_Len_Lbl.Text = "Neck Length :"
        Me.Neck_Len_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Neck_Len_Lbl.Visible = False
        '
        'Total_Length
        '
        Me.Total_Length.Location = New System.Drawing.Point(160, 325)
        Me.Total_Length.Name = "Total_Length"
        Me.Total_Length.Size = New System.Drawing.Size(84, 22)
        Me.Total_Length.TabIndex = 15
        Me.Total_Length.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.Total_Length.Visible = False
        '
        'Coating_Lbl
        '
        Me.Coating_Lbl.Location = New System.Drawing.Point(367, 387)
        Me.Coating_Lbl.Name = "Coating_Lbl"
        Me.Coating_Lbl.Size = New System.Drawing.Size(150, 17)
        Me.Coating_Lbl.TabIndex = 261
        Me.Coating_Lbl.Text = "Coating :"
        Me.Coating_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Coating_Lbl.Visible = False
        '
        'Helix_Angle_Lbl
        '
        Me.Helix_Angle_Lbl.Location = New System.Drawing.Point(367, 326)
        Me.Helix_Angle_Lbl.Name = "Helix_Angle_Lbl"
        Me.Helix_Angle_Lbl.Size = New System.Drawing.Size(150, 17)
        Me.Helix_Angle_Lbl.TabIndex = 259
        Me.Helix_Angle_Lbl.Text = "Helix Angle :"
        Me.Helix_Angle_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Helix_Angle_Lbl.Visible = False
        '
        'Matl_Geom_Lbl
        '
        Me.Matl_Geom_Lbl.Location = New System.Drawing.Point(0, 385)
        Me.Matl_Geom_Lbl.Name = "Matl_Geom_Lbl"
        Me.Matl_Geom_Lbl.Size = New System.Drawing.Size(157, 20)
        Me.Matl_Geom_Lbl.TabIndex = 253
        Me.Matl_Geom_Lbl.Text = "Material Geometry :"
        Me.Matl_Geom_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Matl_Geom_Lbl.Visible = False
        '
        'Tool_Matl_Lbl
        '
        Me.Tool_Matl_Lbl.Location = New System.Drawing.Point(0, 355)
        Me.Tool_Matl_Lbl.Name = "Tool_Matl_Lbl"
        Me.Tool_Matl_Lbl.Size = New System.Drawing.Size(157, 20)
        Me.Tool_Matl_Lbl.TabIndex = 252
        Me.Tool_Matl_Lbl.Text = "Tool Material :"
        Me.Tool_Matl_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Tool_Matl_Lbl.Visible = False
        '
        'Make_Lbl
        '
        Me.Make_Lbl.Location = New System.Drawing.Point(367, 357)
        Me.Make_Lbl.Name = "Make_Lbl"
        Me.Make_Lbl.Size = New System.Drawing.Size(150, 17)
        Me.Make_Lbl.TabIndex = 251
        Me.Make_Lbl.Text = "Make :"
        Me.Make_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Make_Lbl.Visible = False
        '
        'Total_Length_Lbl
        '
        Me.Total_Length_Lbl.Location = New System.Drawing.Point(0, 324)
        Me.Total_Length_Lbl.Name = "Total_Length_Lbl"
        Me.Total_Length_Lbl.Size = New System.Drawing.Size(157, 20)
        Me.Total_Length_Lbl.TabIndex = 250
        Me.Total_Length_Lbl.Text = "Total Length :"
        Me.Total_Length_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Total_Length_Lbl.Visible = False
        '
        'MOQ
        '
        Me.MOQ.Location = New System.Drawing.Point(517, 475)
        Me.MOQ.Name = "MOQ"
        Me.MOQ.Size = New System.Drawing.Size(84, 22)
        Me.MOQ.TabIndex = 27
        Me.MOQ.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.MOQ.Visible = False
        '
        'Lead_Time
        '
        Me.Lead_Time.Location = New System.Drawing.Point(517, 535)
        Me.Lead_Time.Name = "Lead_Time"
        Me.Lead_Time.Size = New System.Drawing.Size(84, 22)
        Me.Lead_Time.TabIndex = 29
        Me.Lead_Time.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.Lead_Time.Visible = False
        '
        'Lead_Time_Lbl
        '
        Me.Lead_Time_Lbl.Location = New System.Drawing.Point(367, 536)
        Me.Lead_Time_Lbl.Name = "Lead_Time_Lbl"
        Me.Lead_Time_Lbl.Size = New System.Drawing.Size(150, 17)
        Me.Lead_Time_Lbl.TabIndex = 249
        Me.Lead_Time_Lbl.Text = "Lead Time (Days) :"
        Me.Lead_Time_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Lead_Time_Lbl.Visible = False
        '
        'Min_Inv
        '
        Me.Min_Inv.Location = New System.Drawing.Point(517, 505)
        Me.Min_Inv.Name = "Min_Inv"
        Me.Min_Inv.Size = New System.Drawing.Size(84, 22)
        Me.Min_Inv.TabIndex = 28
        Me.Min_Inv.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.Min_Inv.Visible = False
        '
        'Cutter_List_Lbl
        '
        Me.Cutter_List_Lbl.Location = New System.Drawing.Point(393, 570)
        Me.Cutter_List_Lbl.Name = "Cutter_List_Lbl"
        Me.Cutter_List_Lbl.Size = New System.Drawing.Size(150, 17)
        Me.Cutter_List_Lbl.TabIndex = 247
        Me.Cutter_List_Lbl.Text = "Applicable Cutter List :"
        Me.Cutter_List_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Cutter_List_Lbl.Visible = False
        '
        'Regrind_Status_Lbl
        '
        Me.Regrind_Status_Lbl.Location = New System.Drawing.Point(367, 447)
        Me.Regrind_Status_Lbl.Name = "Regrind_Status_Lbl"
        Me.Regrind_Status_Lbl.Size = New System.Drawing.Size(150, 17)
        Me.Regrind_Status_Lbl.TabIndex = 246
        Me.Regrind_Status_Lbl.Text = "Regrind Possible :"
        Me.Regrind_Status_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Regrind_Status_Lbl.Visible = False
        '
        'ToolLife_Fn
        '
        Me.ToolLife_Fn.Location = New System.Drawing.Point(160, 445)
        Me.ToolLife_Fn.Name = "ToolLife_Fn"
        Me.ToolLife_Fn.Size = New System.Drawing.Size(84, 22)
        Me.ToolLife_Fn.TabIndex = 23
        Me.ToolLife_Fn.Text = "0"
        Me.ToolLife_Fn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolLife_Fn.Visible = False
        '
        'ToolLife_Fn_Lbl
        '
        Me.ToolLife_Fn_Lbl.Location = New System.Drawing.Point(0, 443)
        Me.ToolLife_Fn_Lbl.Name = "ToolLife_Fn_Lbl"
        Me.ToolLife_Fn_Lbl.Size = New System.Drawing.Size(157, 20)
        Me.ToolLife_Fn_Lbl.TabIndex = 244
        Me.ToolLife_Fn_Lbl.Text = "Tool Life in Finishing :"
        Me.ToolLife_Fn_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.ToolLife_Fn_Lbl.Visible = False
        '
        'Tool_Guide_Lbl
        '
        Me.Tool_Guide_Lbl.AutoSize = True
        Me.Tool_Guide_Lbl.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tool_Guide_Lbl.Location = New System.Drawing.Point(747, 490)
        Me.Tool_Guide_Lbl.Name = "Tool_Guide_Lbl"
        Me.Tool_Guide_Lbl.Size = New System.Drawing.Size(91, 18)
        Me.Tool_Guide_Lbl.TabIndex = 242
        Me.Tool_Guide_Lbl.Text = "Tool Guide"
        '
        'Tool_Guide
        '
        Me.Tool_Guide.Location = New System.Drawing.Point(683, 88)
        Me.Tool_Guide.Name = "Tool_Guide"
        Me.Tool_Guide.Size = New System.Drawing.Size(222, 443)
        Me.Tool_Guide.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.Tool_Guide.TabIndex = 241
        Me.Tool_Guide.TabStop = False
        Me.Tool_Guide.Visible = False
        '
        'Remarks
        '
        Me.Remarks.Location = New System.Drawing.Point(160, 535)
        Me.Remarks.Multiline = True
        Me.Remarks.Name = "Remarks"
        Me.Remarks.Size = New System.Drawing.Size(197, 158)
        Me.Remarks.TabIndex = 31
        Me.Remarks.Visible = False
        '
        'Dwg_Ref
        '
        Me.Dwg_Ref.Location = New System.Drawing.Point(160, 505)
        Me.Dwg_Ref.Name = "Dwg_Ref"
        Me.Dwg_Ref.Size = New System.Drawing.Size(197, 22)
        Me.Dwg_Ref.TabIndex = 26
        Me.Dwg_Ref.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.Dwg_Ref.Visible = False
        '
        'MOQ_Lbl
        '
        Me.MOQ_Lbl.Location = New System.Drawing.Point(367, 476)
        Me.MOQ_Lbl.Name = "MOQ_Lbl"
        Me.MOQ_Lbl.Size = New System.Drawing.Size(150, 17)
        Me.MOQ_Lbl.TabIndex = 231
        Me.MOQ_Lbl.Text = "MOQ :"
        Me.MOQ_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.MOQ_Lbl.Visible = False
        '
        'Remarks_Lbl
        '
        Me.Remarks_Lbl.Location = New System.Drawing.Point(0, 605)
        Me.Remarks_Lbl.Name = "Remarks_Lbl"
        Me.Remarks_Lbl.Size = New System.Drawing.Size(157, 20)
        Me.Remarks_Lbl.TabIndex = 230
        Me.Remarks_Lbl.Text = "Remarks :"
        Me.Remarks_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Remarks_Lbl.Visible = False
        '
        'Dwg_Ref_Lbl
        '
        Me.Dwg_Ref_Lbl.Location = New System.Drawing.Point(0, 505)
        Me.Dwg_Ref_Lbl.Name = "Dwg_Ref_Lbl"
        Me.Dwg_Ref_Lbl.Size = New System.Drawing.Size(157, 20)
        Me.Dwg_Ref_Lbl.TabIndex = 229
        Me.Dwg_Ref_Lbl.Text = "Tool Dwg Ref :"
        Me.Dwg_Ref_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Dwg_Ref_Lbl.Visible = False
        '
        'Tool_Spec_Lbl
        '
        Me.Tool_Spec_Lbl.Location = New System.Drawing.Point(0, 476)
        Me.Tool_Spec_Lbl.Name = "Tool_Spec_Lbl"
        Me.Tool_Spec_Lbl.Size = New System.Drawing.Size(157, 20)
        Me.Tool_Spec_Lbl.TabIndex = 228
        Me.Tool_Spec_Lbl.Text = "Tool Spec Text :"
        Me.Tool_Spec_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Tool_Spec_Lbl.Visible = False
        '
        'Min_Inv_Lbl
        '
        Me.Min_Inv_Lbl.Location = New System.Drawing.Point(367, 506)
        Me.Min_Inv_Lbl.Name = "Min_Inv_Lbl"
        Me.Min_Inv_Lbl.Size = New System.Drawing.Size(150, 17)
        Me.Min_Inv_Lbl.TabIndex = 248
        Me.Min_Inv_Lbl.Text = "Min Inventory :"
        Me.Min_Inv_Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Min_Inv_Lbl.Visible = False
        '
        'Cancel
        '
        Me.Cancel.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Cancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Cancel.Image = CType(resources.GetObject("Cancel.Image"), System.Drawing.Image)
        Me.Cancel.Location = New System.Drawing.Point(493, 1056)
        Me.Cancel.Name = "Cancel"
        Me.Cancel.Size = New System.Drawing.Size(71, 38)
        Me.Cancel.TabIndex = 45
        Me.Cancel.UseVisualStyleBackColor = False
        Me.Cancel.Visible = False
        '
        'OK
        '
        Me.OK.BackColor = System.Drawing.Color.Yellow
        Me.OK.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.OK.Image = CType(resources.GetObject("OK.Image"), System.Drawing.Image)
        Me.OK.Location = New System.Drawing.Point(153, 1056)
        Me.OK.Name = "OK"
        Me.OK.Size = New System.Drawing.Size(130, 38)
        Me.OK.TabIndex = 44
        Me.OK.UseVisualStyleBackColor = False
        '
        'New_Tool_Form
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ClientSize = New System.Drawing.Size(1029, 1055)
        Me.Controls.Add(Me.Cancel)
        Me.Controls.Add(Me.OK)
        Me.Controls.Add(Me.New_Tools)
        Me.MaximizeBox = False
        Me.Name = "New_Tool_Form"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Create New Tool - Tool Master"
        Me.New_Tools.Panel1.ResumeLayout(False)
        Me.New_Tools.Panel1.PerformLayout()
        Me.New_Tools.Panel2.ResumeLayout(False)
        Me.New_Tools.Panel2.PerformLayout()
        CType(Me.New_Tools, System.ComponentModel.ISupportInitialize).EndInit()
        Me.New_Tools.ResumeLayout(False)
        CType(Me.Tool_Guide, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents New_Tools As SplitContainer
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents Inv_Dt As DateTimePicker
    Friend WithEvents MainTool_ID_Lbl As Label
    Friend WithEvents Total_Price As TextBox
    Friend WithEvents Total_Price_Lbl As Label
    Friend WithEvents GRN_Dt_Lbl As Label
    Friend WithEvents GRN_No As TextBox
    Friend WithEvents GRN_No_Lbl As Label
    Friend WithEvents Inv_Dt_Lbl As Label
    Friend WithEvents Inv_No As TextBox
    Friend WithEvents Inv_No_Lbl As Label
    Friend WithEvents Vendor As ComboBox
    Friend WithEvents Vendor_Lbl As Label
    Friend WithEvents Purchase_Qty As TextBox
    Friend WithEvents Purchase_Qty_Lbl As Label
    Friend WithEvents Search As Button
    Friend WithEvents Purchase_Remarks As TextBox
    Friend WithEvents Purchase_Remarks_Lbl As Label
    Friend WithEvents MainTool_ID As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Category_Code As TextBox
    Friend WithEvents Neck_Type_Lbl As Label
    Friend WithEvents Tool_Type_Lbl As Label
    Friend WithEvents Unit_Lbl As Label
    Friend WithEvents Type_SNo As TextBox
    Friend WithEvents Tool_Code As TextBox
    Friend WithEvents Flute_Len As TextBox
    Friend WithEvents NoOf_Flutes As TextBox
    Friend WithEvents Shank_Dia As TextBox
    Friend WithEvents Cutting_Dia As TextBox
    Friend WithEvents Mfg_Code As TextBox
    Friend WithEvents NoOf_Flutes_Lbl As Label
    Friend WithEvents CorRad_Lbl As Label
    Friend WithEvents Flute_Len_Lbl As Label
    Friend WithEvents Shank_Dia_Lbl As Label
    Friend WithEvents Cutting_Dia_Lbl As Label
    Friend WithEvents Mfg_Code_Lbl As Label
    Friend WithEvents Item_Type_Lbl As Label
    Friend WithEvents Neck_Dia As TextBox
    Friend WithEvents Neck_Dia_Lbl As Label
    Friend WithEvents Operation_Lbl As Label
    Friend WithEvents ToolLife_Rg As TextBox
    Friend WithEvents ToolLife_Rg_Lbl As Label
    Friend WithEvents Neck_Len As TextBox
    Friend WithEvents Neck_Len_Lbl As Label
    Friend WithEvents Total_Length As TextBox
    Friend WithEvents Coating_Lbl As Label
    Friend WithEvents Helix_Angle_Lbl As Label
    Friend WithEvents Matl_Geom_Lbl As Label
    Friend WithEvents Tool_Matl_Lbl As Label
    Friend WithEvents Make_Lbl As Label
    Friend WithEvents Total_Length_Lbl As Label
    Friend WithEvents MOQ As TextBox
    Friend WithEvents Lead_Time As TextBox
    Friend WithEvents Lead_Time_Lbl As Label
    Friend WithEvents Min_Inv As TextBox
    Friend WithEvents Cutter_List_Lbl As Label
    Friend WithEvents Regrind_Status_Lbl As Label
    Friend WithEvents ToolLife_Fn As TextBox
    Friend WithEvents ToolLife_Fn_Lbl As Label
    Friend WithEvents Tool_Guide_Lbl As Label
    Friend WithEvents Tool_Guide As PictureBox
    Friend WithEvents Cutter_List As ListBox
    Friend WithEvents Remarks As TextBox
    Friend WithEvents Dwg_Ref As TextBox
    Friend WithEvents MOQ_Lbl As Label
    Friend WithEvents Remarks_Lbl As Label
    Friend WithEvents Dwg_Ref_Lbl As Label
    Friend WithEvents Tool_Spec_Lbl As Label
    Friend WithEvents Min_Inv_Lbl As Label
    Friend WithEvents Cancel As Button
    Friend WithEvents OK As Button
    Friend WithEvents Cust_Code_Lbl As Label
    Friend WithEvents Cust_Code As TextBox
    Friend WithEvents Tax_Type As ComboBox
    Friend WithEvents Tax_Type_Lbl As Label
    Friend WithEvents Project_Code As TextBox
    Friend WithEvents Project_Code_Lbl As Label
    Friend WithEvents Units As DisabledControls.ComboBoxEx
    Friend WithEvents Category_Select As DisabledControls.ComboBoxEx
    Friend WithEvents Item_Type As DisabledControls.ComboBoxEx
    Friend WithEvents Tool_Type As DisabledControls.ComboBoxEx
    Friend WithEvents CorRad As DisabledControls.ComboBoxEx
    Friend WithEvents Neck_Type As DisabledControls.ComboBoxEx
    Friend WithEvents Tool_Matl As DisabledControls.ComboBoxEx
    Friend WithEvents Matl_Geom As DisabledControls.ComboBoxEx
    Friend WithEvents Regrind_Status As DisabledControls.ComboBoxEx
    Friend WithEvents Operation_UOP As DisabledControls.ComboBoxEx
    Friend WithEvents Coating As DisabledControls.ComboBoxEx
    Friend WithEvents Make As DisabledControls.ComboBoxEx
    Friend WithEvents Tool_Spec_Tolerance As DisabledControls.ComboBoxEx
    Friend WithEvents Helix_Angle_ThreadSpec As DisabledControls.ComboBoxEx
    Friend WithEvents Tool_Mode_1 As RadioButton
    Friend WithEvents Tool_Mode_3 As RadioButton
    Friend WithEvents Tool_Mode_2 As RadioButton
    Friend WithEvents Rough_Mins_Lbl As Label
    Friend WithEvents Finish_Mins_Lbl As Label
    Friend WithEvents txtSpec As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents Label3 As Label
End Class
