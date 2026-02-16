Imports MySql.Data
Imports MySql.Data.MySqlClient

Public Class New_Tool_Form
    Dim MySqlConn As MySqlConnection
    Dim strQuery As String = "" 'Query
    Dim SQLCmd As MySqlCommand 'COMMAND
    Dim READER As MySqlDataReader 'READER 1
    Dim READER2 As MySqlDataReader 'READER

    Dim Angle_Head_Tools As Integer
    Dim CuttingTool_Inserts As Integer
    Dim Indexable_Cutters As Integer
    Dim Boring_Tools As Integer
    Dim Turning_Tools As Integer
    Dim Holder_Elements As Integer
    Dim Collet_Chuck As Integer

    'Dim Server_Name As String = "localhost" 'MAKE CODE TO READ THIS FROM XML OR TEXT FILE
    Dim Server_Name As String = "192.168.1.85"
    'Dim DB As String = "ft_tools_inv" 'DATABASE DEFINE
    'Dim DB As String = "future_tech_erp" 'DATABASE DEFINE
    Dim DB As String = "future_tech_erp" 'DATABASE DEFINE
    Dim Table_MISC As String = "settings_misc"
    Dim Table_ITEMS As String = "settings_item_category"
    'Dim Table_HLD As String = "settings_tool_holder_type"
    Dim Table_HLD As String = "settings_tool_holder_master"
    Dim Table_TOOLS As String = "settings_tools_type"
    Dim Table_TOOLSVAR As String = "settings_tool_variables"
    Dim Table_THREADS As String = "settings_threads"
    Dim Table_Inventory As String = "settings_inventory"
    Dim Table_Vendor As String = "settings_inv_vendor_list"

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub New_Tool_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'INITIALIZING VARIABLES
        Angle_Head_Tools = 0
        CuttingTool_Inserts = 0
        Indexable_Cutters = 0
        Boring_Tools = 0
        Turning_Tools = 0
        Holder_Elements = 0
        Collet_Chuck = 0

        'Enable Disable Controls based on user from ERP Jagannath 09/03/2019
        Dim obj As New Modules.ModConnection()
        obj.GeneralOpenConnection()
        Dim Table As New DataTable()

        Table = Modules.General.Get_DBRec_Details("Select * from Temp_SpecialTools")
        If (Table.Rows.Count > 0) Then
            If (Modules.General.Retrieve_Name("Select Dept from Staff Where EmpId=(Select EmpId from User Where UserId =" & Table.Rows(0)("UserId").ToString() & ")") = "QC") Then
                Tool_Mode_1.Enabled = False
                Tool_Mode_3.Enabled = False
                Tool_Mode_2.Checked = True
                Category_Code.Visible = False
                Tool_Code.Visible = False
                Type_SNo.Visible = False
            Else
                Tool_Mode_1.Enabled = True
                Tool_Mode_3.Enabled = True
                Tool_Mode_2.Checked = False
                Category_Code.Visible = True
                Tool_Code.Visible = True
                Type_SNo.Visible = True
            End If
        End If
        ' End of Enabel Disable Controls

        


        '*FORM LOAD ROUTINE IN CASE OF NEW TOOL CREATION
        If MainForm.New_Item_Radio.Checked = True Then

            New_Tools.Panel1Collapsed = True
            New_Tools.Panel1.Hide()
            Me.Size = New Size(750, 150) 'PARTIAL SIZE
            Me.AutoScroll = False

            MySqlConn = New MySqlConnection
            'MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=invtoolsFT;Pwd=vftni_t_sool"
            'MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=invtoolsFT;Pwd=vftni_t_sool"
            MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=root;Pwd=root"

            '*LOADING UNITS AND TOOL TYPE DATA INTO COMBO BOX
            Try
                MySqlConn.Open()

                '*LOADING UNITS
                'strQuery = "Select * from ft_tools_inv.units "
                strQuery = "Select * from " & DB & "." & Table_MISC
                SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                READER = SQLCmd.ExecuteReader

                'While READER.Read
                Do While READER.Read
                    If READER.IsDBNull(17) = False Then
                        Dim sUnits = READER.GetString("units")
                        Me.Units.Items.Add(sUnits)
                    Else
                        Exit Do
                    End If
                Loop
                'End While
                READER.Dispose()
                MySqlConn.Close()
            Catch ex As Exception
                MsgBox("FAILURE To COMMUNICATE !" & vbCrLf & vbCrLf & ex.Message)
            End Try
        End If

        '*FORM LOAD ROUTINE IN CASE OF STOCK ENTRY
        If MainForm.Stock_Entry_Radio.Checked = True Then
            Me.AutoScroll = True
            'Me.Size = New Size(850, 1020) 'FULL SIZE
            Me.Text = "Stock Entry"
        End If

        Call CenterToScreen()

        'Check for record in temp_specialtools. If it doesnt have record then close application
        'user is forced to open this app from ERP software 'Jagannath 26/06/2020
        Dim DTable As DataTable
        DTable = Modules.General.Get_DBRec_Details("Select * from Temp_SpecialTools")
        If (DTable.Rows.Count = 0) Then
            MsgBox("Application will be closed. Please open the application again from ERP !" & vbCrLf & vbCrLf)
            Application.Exit()
        End If

        'If temp_specialtools has EditItemId then this form is called for updating existing Item 'Jagannath 14/03/2019
        If (Modules.General.Chk_Rec_Exist("Select EditItemId from Temp_SpecialTools") = True) Then
            Call Load_Data_for_Updating()
        End If
        ' End of Updating existing Item

    End Sub

    Private Sub Load_Data_for_Updating()
        Dim EditItemId As Integer
        Dim Table As New DataTable()
        Dim UnitId As Integer
        Try
            EditItemId = Modules.General.Retrieve_Id("Select EditItemId from Temp_SpecialTools")
            Table = Modules.General.Get_DBRec_Details("Select * from tools_master_list Where EnquiryItemId = " & EditItemId)
            If (Table.Rows.Count > 0) Then
                UnitId = IIf(Table.Rows(0)("UOM").ToString() = "M", 1, 2)
                'Units.SelectedValue=UnitId 'Need to check why this is not working in VB 'Jagannath
                Units.Text = Modules.General.Retrieve_Name("Select Units from settings_units Where eid=" & UnitId)
                Units_SelectedIndexChanged(Units, New EventArgs())

                'Category_Select.SelectedValue = Modules.General.Retrieve_Id("Select eid from settings_item_category Where Category_Code='" & Table.Rows(0)("Category_Code").ToString() & "'")
                Category_Select.Text = Modules.General.Retrieve_Name("Select Category from settings_item_category Where Category_Code='" & Table.Rows(0)("Category_Code").ToString() & "'")
                If Me.Category_Code.Text = "HL" Or
                   Me.Category_Code.Text = "HS" Or
                   Me.Category_Code.Text = "HC" Or
                   Me.Category_Code.Text = "HN" Or
                   Me.Category_Code.Text = "HE" Or
                   Me.Category_Code.Text = "HP" Then     'Jagannath  03/02/2023

                    Dim AIDArr() As String
                    AIDArr = Table.Rows(0)("AID").ToString().Split("-")
                    Item_Type.Text = Modules.General.Retrieve_Name("Select Type from settings_tool_holder_master Where AID ='" & AIDArr(0) & "'")
                Else
                    Item_Type.Text = Modules.General.Retrieve_Name("Select Type from settings_tools_type Where Code ='" & Table.Rows(0)("AID").ToString().Substring(0, 2) & "'")
                End If

                Tool_Type.Text = Table.Rows(0)("Tool_Type").ToString()
                Mfg_Code.Text = Table.Rows(0)("Mfg_Code").ToString()
                Project_Code.Text = Table.Rows(0)("Project_Code").ToString()
                Cutting_Dia.Text = Table.Rows(0)("Cutting_Dia").ToString()
                CorRad.Text = Table.Rows(0)("CorRad").ToString()
                Tool_Spec_Tolerance.Text = Table.Rows(0)("Tool_Spec_Tolerance").ToString()
                NoOf_Flutes.Text = Table.Rows(0)("NoOf_Flutes").ToString()
                Flute_Len.Text = Table.Rows(0)("Flute_Len").ToString()
                Neck_Type.Text = Modules.General.Retrieve_Name("Select Type from settings_tool_neck_type where id=" & Table.Rows(0)("Neck_Type").ToString())

                Shank_Dia.Text = Table.Rows(0)("Shank_Dia").ToString()
                Neck_Len.Text = Table.Rows(0)("Neck_Len").ToString()
                Neck_Dia.Text = Table.Rows(0)("Neck_Dia").ToString()
                Total_Length.Text = Table.Rows(0)("Total_Length").ToString()
                Helix_Angle_ThreadSpec.Text = Table.Rows(0)("Helix_Angle_ThreadSpec").ToString()
                Tool_Matl.Text = Table.Rows(0)("Tool_Matl").ToString()
                Make.Text = Table.Rows(0)("Make").ToString()
                Matl_Geom.Text = Table.Rows(0)("Matl_Geom").ToString()
                Coating.Text = Table.Rows(0)("Coating").ToString()

                If (Table.Rows(0)("Regrind_Possible").ToString() = "Y") Then
                    Regrind_Status.Text = "Yes"
                Else
                    Regrind_Status.Text = "No"
                End If
                'Dim Tbl As String
                'If Me.Type_SNo.Text = 20 Then
                '    Tbl = "settings_packing_unit"
                'ElseIf Me.Type_SNo.Text = 31 Then
                '    Tbl = "settings_boring_operation_type"
                'Else
                '    Tbl = "settings_mc_operation_type"

                'End If
                'Operation_UOP.Text = Modules.General.Retrieve_Name("Select Type from settings_tool_neck_type where id=" & Table.Rows(0)("Operation_UOP").ToString())
                If (Table.Rows(0)("Operation_UOP").ToString() = "R") Then
                    Operation_UOP.Text = "Roughing"
                ElseIf (Table.Rows(0)("Operation_UOP").ToString() = "F") Then
                    Operation_UOP.Text = "Finishing"
                ElseIf (Table.Rows(0)("Operation_UOP").ToString() = "C") Then
                    Operation_UOP.Text = "Common"
                End If

                ToolLife_Rg.Text = Table.Rows(0)("ToolLife_Rg").ToString()
                ToolLife_Fn.Text = Table.Rows(0)("ToolLife_Fn").ToString()
                MOQ.Text = Table.Rows(0)("MOQ").ToString()
                Min_Inv.Text = Table.Rows(0)("Min_Inventory").ToString()
                Lead_Time.Text = Table.Rows(0)("Lead_Time").ToString()
                Dwg_Ref.Text = Table.Rows(0)("Dwg_Ref").ToString()
                Remarks.Text = Table.Rows(0)("Remarks").ToString()
                Cutter_List.Text = Table.Rows(0)("Cutter_List").ToString()
                txtDescription.Text = Modules.General.Retrieve_Name("Select ItemName from Item Where ItemId=" & EditItemId)

            End If
        Catch ex As Exception
            'MsgBox("FAILURE To COMMUNICATE !" & vbCrLf & vbCrLf & ex.Message)
        End Try

    End Sub
    Private Sub Units_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Units.SelectedIndexChanged

        If MainForm.New_Item_Radio.Checked = True And Units.Text <> "" Then

            '*FORM LOAD ROUTINE IN CASE OF NEW TOOL CREATION
            If MainForm.New_Item_Radio.Checked = True Then
                Me.Category_Select.Enabled = True

                MySqlConn = New MySqlConnection
                'MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=invtoolsFT;Pwd=vftni_t_sool"
                MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=root;Pwd=root"

                '*LOADING UNITS AND TOOL TYPE DATA INTO COMBO BOX
                Try
                    MySqlConn.Open()

                    '*LOADING ITEM_CATEGORY
                    strQuery = "Select * from " & DB & "." & Table_ITEMS
                    SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                    READER = SQLCmd.ExecuteReader
                    Me.Category_Select.Items.Clear()
                    Do While READER.Read
                        If READER.IsDBNull(1) = False Then
                            Dim sCategory = READER.GetString("Category")
                            Dim sPermission = READER.GetString("Permission")
                            If sPermission = "Y" Then
                                Me.Category_Select.Items.Add(sCategory)
                            End If
                        Else
                            Exit Do
                        End If
                    Loop
                    READER.Dispose()

                    MySqlConn.Close()

                Catch ex As Exception
                    MsgBox("FAILURE To COMMUNICATE !" & vbCrLf & vbCrLf & ex.Message)
                End Try
            End If

            'Me.Category_Select.Enabled = True
            Me.Category_Select.Focus()
        End If
    End Sub

    Private Sub Category_Select_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Category_Select.SelectedIndexChanged
        If MainForm.New_Item_Radio.Checked = True Then
            Me.Item_Type.Enabled = True
            MySqlConn = New MySqlConnection
            'MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=invtoolsFT;Pwd=vftni_t_sool"
            MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=root;Pwd=root"

            '*LOADING CATEGORY TYPE DATA INTO COMBO BOX AFTER COMPARING PERMISSIONS
            Try
                MySqlConn.Open()

                '*GETTING CATEGORY CODE
                strQuery = "Select * from " & DB & "." & Table_ITEMS & " where Category= '" & Me.Category_Select.Text & "'"
                SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                READER = SQLCmd.ExecuteReader
                While READER.Read
                    Me.Category_Code.Text = READER.GetString("Category_Code")
                End While
                READER.Dispose()

                '*ASSIGNING TABLE NAME BASED ON ITEM TYPE SELECTED AND CATEGORY CODES
                Dim Table_Name, Category_Code_Str As String
                If Me.Category_Code.Text = "HL" Or
                   Me.Category_Code.Text = "HS" Or
                   Me.Category_Code.Text = "HC" Or
                   Me.Category_Code.Text = "HN" Or
                   Me.Category_Code.Text = "HE" Or   'Jagannath  03/02/2023
                   Me.Category_Code.Text = "HP" Then 'Jagannath  03/02/2023
                    Table_Name = Table_HLD

                    If Me.Category_Code.Text = "HC" Or Me.Category_Code.Text = "HN" Then
                        Category_Code_Str = Me.Category_Code.Text
                    Else
                        Category_Code_Str = "H"
                    End If
                Else
                    Table_Name = Table_TOOLS '"settings_tools_type"
                    Category_Code_Str = Me.Category_Code.Text
                End If

                '*LOADING ITEM TYPE
                strQuery = "select * from " & DB & "." & Table_Name
                SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                READER = SQLCmd.ExecuteReader
                Me.Item_Type.Items.Clear()
                Collet_Chuck = 0
                While READER.Read
                    Dim sType = READER.GetString("Type")
                    Dim sPermission = READER.GetString("Permission")
                    'Dim sCollet_Chuck = READER.GetString("Collet_Usage")

                    If Category_Code_Str = "H" Then
                        If sPermission = "Y" Then
                            Me.Item_Type.Items.Add(sType)
                        End If
                    ElseIf Category_Code_Str = "HC" Or Me.Category_Code.Text = "HN" Then
                        Dim sCollet_Usage = READER.GetString("Collet_Usage")
                        If sPermission = "Y" AndAlso sCollet_Usage = "Y" Then
                            Me.Item_Type.Items.Add(sType)
                            Collet_Chuck = 1
                        End If
                    Else
                        Dim sCategory_Code = READER.GetString("Category_Code")
                        If sCategory_Code = Category_Code_Str And sPermission = "Y" Then
                            Me.Item_Type.Items.Add(sType)
                        End If
                    End If

                End While
                Me.Item_Type.Items.Add("")
                READER.Dispose()

            Catch ex As Exception
                MsgBox("FAILURE To COMMUNICATE !" & vbCrLf & vbCrLf & ex.Message)
            End Try

            If Category_Select.Text <> "" Then
                Me.OK.Enabled = True
            End If

            Me.Category_Select.Enabled = False
            Me.Category_Select.Font = New Font(Category_Select.Font.Name, 7.8, FontStyle.Bold)

            If Me.Category_Code.Text = "HL" Then
                Item_Type_Lbl.Text = "Holder Type :"
            ElseIf Me.Category_Code.Text = "HC" Then
                Item_Type_Lbl.Text = "Collet For Tool Holder :"
            ElseIf Me.Category_Code.Text = "HN" Then
                Item_Type_Lbl.Text = "Nut For Tool Holder :"
            ElseIf Me.Category_Code.Text = "HS" Then
                Item_Type_Lbl.Text = "Spare For Tool Holder :"
            ElseIf Me.Category_Code.Text = "HP" Then        'Jagannath    03/02/2023
                Item_Type_Lbl.Text = "Spanner for Tool Holders :"
            End If

            Me.Item_Type.Focus()
        End If
    End Sub

    Private Sub Item_Type_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Item_Type.SelectedIndexChanged

        If Item_Type.Text = "" Then
            Exit Sub
        End If

        '*ASSIGNING TABLE NAME BASED ON ITEM TYPE SELECTED AND CATEGORY CODES
        Dim Table_Name As String
        If Me.Category_Code.Text = "HL" Or
           Me.Category_Code.Text = "HS" Or
           Me.Category_Code.Text = "HC" Or
           Me.Category_Code.Text = "HE" Or    'Jagannath   03/02/2023
           Me.Category_Code.Text = "HP" Or    'Jagannath   03/02/2023
           Me.Category_Code.Text = "HN" Then
            Table_Name = Table_HLD
        Else
            Table_Name = Table_TOOLS
        End If

        MySqlConn = New MySqlConnection
        'MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=invtoolsFT;Pwd=vftni_t_sool"
        MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=root;Pwd=root"

        '*LOADING TOOL TYPE UNIQUE CODE BASED ON TYPE SELECTED
        Try
            MySqlConn.Open()

            strQuery = "Select * from " & DB & "." & Table_Name & " where Type= '" & Item_Type.Text & "'"
            SQLCmd = New MySqlCommand(strQuery, MySqlConn)
            READER = SQLCmd.ExecuteReader

            While READER.Read
                If Me.Category_Code.Text = "HL" Or
                   Me.Category_Code.Text = "HS" Or
                   Me.Category_Code.Text = "HC" Or
                   Me.Category_Code.Text = "HE" Or    'Jagannath   03/02/2023
                   Me.Category_Code.Text = "HP" Or    'Jagannath   03/02/2023
                   Me.Category_Code.Text = "HN" Then
                    Type_SNo.Text = READER.GetInt32("Type_SNo")
                    Tool_Code.Text = READER.GetString("AID")   'Jagannath   03/02/2023  This if condition is not required. Not deleted it to retain original if block
                Else
                    Type_SNo.Text = READER.GetInt32("Type_SNo")
                    Tool_Code.Text = READER.GetString("Code")
                End If
            End While
            READER.Dispose()

            If MainForm.New_Item_Radio.Checked = True Then

                '*CASE OF INSERT TYPE SHANKS
                If (Me.Type_SNo.Text = 27 Or Me.Type_SNo.Text = 28) And Indexable_Cutters = 0 Then
                    Me.Tool_Type.Visible = True
                    Me.Tool_Type.Enabled = True
                    Me.Tool_Type.Items.Clear()
                    strQuery = "select * from " & DB & "." & Table_TOOLSVAR
                    SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                    READER = SQLCmd.ExecuteReader
                    Do While READER.Read
                        If Me.Type_SNo.Text = 27 AndAlso READER.IsDBNull(15) = False Then
                            Dim sType = READER.GetString("ShellMill_Type_27")
                            Me.Tool_Type.Items.Add(sType)
                        ElseIf Me.Type_SNo.Text = 28 AndAlso READER.IsDBNull(10) = False Then
                            Dim sType = READER.GetString("Insert_Tool_Shank_Type_28")
                            Me.Tool_Type.Items.Add(sType)
                        End If
                    Loop
                    Me.Tool_Type.Items.Add("")
                    READER.Dispose()
                    Me.Tool_Type_Lbl.Visible = True
                    If Me.Type_SNo.Text = 27 Then
                        Me.Tool_Type_Lbl.Text = "Cutter Type :"
                    ElseIf Me.Type_SNo.Text = 28 Then
                        Me.Tool_Type_Lbl.Text = "Shank Type :"
                    End If
                    Indexable_Cutters = 1
                    Me.Size = New Size(750, 180) 'PARTIAL SIZE
                    Me.Item_Type.Enabled = False
                    Me.Item_Type.Font = New Font(Item_Type.Font, FontStyle.Bold)
                    Me.Units.Enabled = False
                    Exit Sub
                End If

                '*CASE OF BORING HEAD AND BORING TOOL
                If (Me.Type_SNo.Text = 29 Or Me.Type_SNo.Text = 31 Or Me.Type_SNo.Text = 40) And Boring_Tools = 0 Then
                    Me.Tool_Type.Visible = True
                    Me.Tool_Type.Enabled = True
                    Me.Tool_Type.Items.Clear()
                    strQuery = "select * from " & DB & "." & Table_TOOLSVAR
                    'strQuery = "select * from ft_tools_inv.integral_shank_type "
                    SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                    READER = SQLCmd.ExecuteReader
                    Do While READER.Read
                        If READER.IsDBNull(12) = False Then
                            Dim sType = READER.GetString("Integral_Shank_Type_29_31")
                            Dim sPermission = READER.GetString("Integral_Shank_Permission")
                            If sPermission = "Y" Then
                                Me.Tool_Type.Items.Add(sType)
                            End If
                        End If
                    Loop
                    Me.Tool_Type.Items.Add("")
                    READER.Dispose()
                    Me.Tool_Type_Lbl.Visible = True
                    Me.Tool_Type_Lbl.Text = "Main Shank Type :"
                    Boring_Tools = 1
                    Me.Size = New Size(750, 180) 'PARTIAL SIZE
                    Me.Item_Type.Enabled = False
                    Me.Item_Type.Font = New Font(Item_Type.Font, FontStyle.Bold)
                    Me.Units.Enabled = False
                    Exit Sub
                End If

                '*CASE OF TURNING TOOLS
                If Me.Type_SNo.Text = 32 And Turning_Tools = 0 Then
                    Me.Tool_Type.Visible = True
                    Me.Tool_Type.Enabled = True
                    Me.Tool_Type.Items.Clear()
                    strQuery = "select * from " & DB & "." & Table_TOOLSVAR
                    'strQuery = "select * from ft_tools_inv.turning_tool_type "
                    SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                    READER = SQLCmd.ExecuteReader
                    Do While READER.Read
                        If READER.IsDBNull(17) = False Then
                            Dim sType = READER.GetString("Turning_Tool_Type_32")
                            Dim sPermission = READER.GetString("Turning_Tool_Permission")
                            If sPermission = "Y" Then
                                Me.Tool_Type.Items.Add(sType)
                            End If
                        End If
                    Loop
                    Me.Tool_Type.Items.Add("")
                    READER.Dispose()
                    Me.Tool_Type_Lbl.Visible = True
                    Me.Tool_Type_Lbl.Text = "Turning Tool Type :"
                    Turning_Tools = 1
                    Me.Size = New Size(750, 180) 'PARTIAL SIZE
                    Me.Item_Type.Enabled = False
                    Me.Item_Type.Font = New Font(Item_Type.Font, FontStyle.Bold)
                    Me.Units.Enabled = False
                    Exit Sub
                End If

                '*CASE OF TOOL INSERTS
                If (Me.Type_SNo.Text = 33 Or Me.Type_SNo.Text = 34) And CuttingTool_Inserts = 0 Then
                    Me.Tool_Type.Visible = True
                    Me.Tool_Type.Enabled = True
                    Me.Tool_Type.Items.Clear()
                    strQuery = "select * from " & DB & "." & Table_TOOLSVAR
                    SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                    READER = SQLCmd.ExecuteReader
                    Do While READER.Read
                        If Me.Type_SNo.Text = 33 AndAlso READER.IsDBNull(4) = False Then
                            Dim sType = READER.GetString("Indexable_Insert_Type_33")
                            Me.Tool_Type.Items.Add(sType)
                        ElseIf Me.Type_SNo.Text = 34 AndAlso READER.IsDBNull(6) = False Then
                            Dim sType = READER.GetString("Non_Indexable_Insert_Type_34")
                            Me.Tool_Type.Items.Add(sType)
                        End If
                    Loop
                    Me.Tool_Type.Items.Add("")
                    READER.Dispose()
                    Me.Tool_Type_Lbl.Visible = True
                    CuttingTool_Inserts = 1
                    Me.Size = New Size(750, 180) 'PARTIAL SIZE
                    Me.Item_Type.Enabled = False
                    Me.Item_Type.Font = New Font(Item_Type.Font, FontStyle.Bold)
                    Me.Units.Enabled = False
                    Exit Sub
                End If

                '*CASE OF ANGLE HEAD TOOLS
                If Me.Type_SNo.Text = 35 And Angle_Head_Tools = 0 Then
                    If MsgBox("ARE YOU SURE YOU WANT TO CREATE A TOOL WHICH IS USED EXCLUSIVELY IN AN ANGLE HEAD ?", vbQuestion + vbYesNo, "CONFIRMATION") = vbNo Then
                        Me.Tool_Code.Text = ""
                        Me.Type_SNo.Text = ""
                        Me.Item_Type.Text = ""
                        Me.Tool_Spec_Tolerance.DropDownStyle = ComboBoxStyle.DropDownList
                        Angle_Head_Tools = 0
                        Exit Sub
                    Else
                        Me.Tool_Type.Visible = True
                        Me.Tool_Type.Enabled = True
                        Me.Tool_Type.Items.Clear()
                        strQuery = "select * from " & DB & "." & Table_TOOLSVAR
                        SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                        READER = SQLCmd.ExecuteReader
                        Do While READER.Read
                            If READER.IsDBNull(2) = False Then
                                Dim sTool_Type = READER.GetString("Angle_Head_Tool_Type_35")
                                Me.Tool_Type.Items.Add(sTool_Type)
                            End If
                        Loop
                        Me.Tool_Type.Items.Add("")
                        READER.Dispose()
                        Me.Tool_Type_Lbl.Visible = True
                        Angle_Head_Tools = 1
                        Me.Size = New Size(750, 180) 'PARTIAL SIZE
                        Me.Item_Type.Enabled = False
                        Me.Item_Type.Font = New Font(Item_Type.Font, FontStyle.Bold)
                        Me.Units.Enabled = False
                        Exit Sub
                    End If
                End If

                '*CASE OF COLLET TOOL HOLDER
                If (Me.Category_Code.Text = "HC") And Holder_Elements = 0 Then
                    Tool_Type_Lbl.Text = "Collet Type"
                    Me.Tool_Type.Visible = True
                    Me.Tool_Type.Enabled = True
                    Me.Tool_Type.Items.Clear()

                    'strQuery = "select * from " & DB & "." & Table_TOOLSVAR
                    'SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                    'READER = SQLCmd.ExecuteReader

                    'Do While READER.Read
                    '    If Me.Type_SNo.Text = 33 AndAlso READER.IsDBNull(31) = False Then
                    '        Dim sType = READER.GetString("Indexable_Insert_Type_33")
                    '        Me.Tool_Type.Items.Add(sType)
                    '    ElseIf Me.Type_SNo.Text = 34 AndAlso READER.IsDBNull(6) = False Then
                    '        Dim sType = READER.GetString("Non_Indexable_Insert_Type_34")
                    '        Me.Tool_Type.Items.Add(sType)
                    '    End If
                    'Loop

                    'Jagannath   03/02/2023
                    strQuery = "select CONCAT(Holder_Type, ' (',Max_Dia-settings_tool_holder_collet.range, '-' , Max_Dia, ')') as Descn from settings_tool_holder_collet"
                    SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                    READER = SQLCmd.ExecuteReader

                    Do While READER.Read
                        Dim sType = READER.GetString("Descn")
                        Me.Tool_Type.Items.Add(sType)
                    Loop
                    ' End of Jagannath   03/02/2023

                    Me.Tool_Type.Items.Add("")
                    READER.Dispose()
                    Me.Tool_Type_Lbl.Visible = True
                    Holder_Elements = 1
                    Me.Size = New Size(750, 180) 'PARTIAL SIZE
                    Me.Item_Type.Enabled = False
                    Me.Item_Type.Font = New Font(Item_Type.Font, FontStyle.Bold)
                    Me.Units.Enabled = False
                    Exit Sub
                End If

                'Me.Category_Code.Text = "HL" Or
                'Me.Category_Code.Text = "HS" Or
                'Me.Category_Code.Text = "HC" Or
                'Me.Category_Code.Text = "HN"
                '******=====================================================================================
                '*HIDE TOOL TYPE FIELD IN THE EVENT OF SHELL MILL / SHANK MILL / ANGLE HEAD TOOL / BORING HEAD / BORING TOOL / TURNING TOOL HOLDER NOT BEING SELECTED
                If Me.Type_SNo.Text <> 27 And Me.Type_SNo.Text <> 28 And Me.Type_SNo.Text <> 33 And Me.Type_SNo.Text <> 34 And
                   Me.Type_SNo.Text <> 29 And Me.Type_SNo.Text <> 40 And Me.Type_SNo.Text <> 31 And Me.Type_SNo.Text <> 32 And Me.Type_SNo.Text <> 35 And
                   Collet_Chuck = 0 And
                   (Me.Category_Code.Text = "HC" AndAlso Me.Type_SNo.Text = 125) Then
                    Me.Tool_Type.Visible = False
                    Me.Tool_Type.Enabled = False
                    Me.Tool_Type_Lbl.Visible = False
                    Angle_Head_Tools = 0
                    CuttingTool_Inserts = 0
                    Indexable_Cutters = 0
                    Boring_Tools = 0
                    Turning_Tools = 0
                    Holder_Elements = 0
                End If

                '*MANUFACTURERS CODE*
                Me.Mfg_Code.Visible = True
                Me.Mfg_Code.Enabled = True
                Me.Mfg_Code_Lbl.Visible = True
                Me.Mfg_Code.CharacterCasing = CharacterCasing.Upper

                '*PROJECT CODE* - EXCEPTION CONDITION
                If Me.Type_SNo.Text <> 36 And Me.Type_SNo.Text <> 37 And Me.Type_SNo.Text <> 38 Then
                    'Me.Project_Code.Visible = True
                    'Me.Project_Code.Enabled = True
                    'Me.Project_Code_Lbl.Visible = True

                    'Load Enquiry number in Procject Code 'Jagannath 14/03/2019
                    Dim EnquiryNo As String
                    EnquiryNo = ""
                    EnquiryNo = Modules.General.Retrieve_Name("Select EnquiryNo from EnquirySales Where EnquiryId = (Select EnquiryId from temp_specialtools)")
                    If (EnquiryNo <> "") Then
                        Me.Project_Code.Text = EnquiryNo
                    End If

                End If


                '*CUTTING DIA CONTROL* - EXCEPTION CONDITION
                If Me.Type_SNo.Text <> 19 And Me.Type_SNo.Text <> 20 And Me.Type_SNo.Text <> 32 And Me.Type_SNo.Text <> 36 And
                   Me.Type_SNo.Text <> 37 And Me.Type_SNo.Text <> 38 And
                   Me.Category_Code.Text <> "HN" And Me.Category_Code.Text <> "HS" Then 'TAPS, SCREW & KEY & SPARES & TURNING TOOLS, COLLETS, NUTS AND HOLDER SPARES
                    Me.Cutting_Dia.Visible = True
                    Me.Cutting_Dia.Enabled = True
                    Me.Cutting_Dia_Lbl.Visible = True
                End If

                If Me.Type_SNo.Text = 15 Then 'STEP DRILL
                    Me.Cutting_Dia_Lbl.Text = "Min Cutting Ø :"
                ElseIf Me.Type_SNo.Text = 25 Then 'FORM TOOL
                    Me.Cutting_Dia_Lbl.Text = "Bottom Cutting Ø :"
                    'Me.Cutting_Dia_Lbl.Left = 10
                    'Me.Cutting_Dia_Lbl.Top = 97
                ElseIf Me.Type_SNo.Text = 29 Or Me.Type_SNo.Text = 31 Or Me.Type_SNo.Text = 40 Then 'BORING HEAD / BORING TOOL/ BORING CARTRIDGE
                    Me.Cutting_Dia_Lbl.Text = "Max Bore Ø :"
                ElseIf Me.Type_SNo.Text = 30 Then 'BORING BAR
                    Me.Cutting_Dia_Lbl.Text = "Diameter :"
                ElseIf Me.Type_SNo.Text = 33 Then 'INDEXABLE INSERT
                    Me.Cutting_Dia_Lbl.Text = "Insert Thickness :"
                ElseIf Me.Category_Code.Text = "HL" And Me.Type_SNo.Text = 127 Then 'FACEMILL
                    Me.Cutting_Dia_Lbl.Text = "Locating Stub Ø :"
                    'ElseIf Me.Category_Code.Text = "HL" And (Me.Type_SNo.Text = 125 Or Me.Type_SNo.Text = 129 Or Me.Type_SNo.Text = 132) Then 'SHRINK FIT & SIDELOCK   'Jagannath  03/02/2023
                    '    Me.Cutting_Dia_Lbl.Text = "Holding Ø :"
                ElseIf Me.Category_Code.Text = "HC" And Me.Type_SNo.Text = 126 Then 'SHRINK FIT COLLET
                    Me.Cutting_Dia_Lbl.Text = "Holding Ø :"
                ElseIf Me.Category_Code.Text = "HL" Or Me.Category_Code.Text = "HE" Then   'Jagannath  03/02/2023
                    Me.Cutting_Dia_Lbl.Text = "Nose Ø :"
                ElseIf Me.Category_Code.Text = "HC" Then   'Jagannath  03/02/2023
                    Me.Cutting_Dia_Lbl.Text = "Collet Holding Dia Ø :"
                ElseIf Me.Category_Code.Text = "HN" Then   'Jagannath  03/02/2023
                    Me.Cutting_Dia_Lbl.Text = "Nut OD :"
                ElseIf Me.Category_Code.Text = "HS" Then   'Jagannath  03/02/2023
                    Me.Cutting_Dia_Lbl.Text = "Spare Type :"
                Else 'OTHER CASES
                    Me.Cutting_Dia_Lbl.Text = "Cutting Ø :"
                End If

                '*CORNER RADIUS CONTROL* - INCLUSION CONDITION  'Jagannath 24/08/2020 Me.Type_SNo.Text <> 36 Or added at end to exclude 36
                If (Me.Type_SNo.Text = 11 Or Me.Type_SNo.Text = 12 Or Me.Type_SNo.Text = 13 Or Me.Type_SNo.Text = 14 Or
                   Me.Type_SNo.Text = 15 Or Me.Type_SNo.Text = 17 Or Me.Type_SNo.Text = 18 Or Me.Type_SNo.Text = 19 Or
                   Me.Type_SNo.Text = 20 Or Me.Type_SNo.Text = 21 Or Me.Type_SNo.Text = 22 Or Me.Type_SNo.Text = 23 Or
                   Me.Type_SNo.Text = 24 Or Me.Type_SNo.Text = 26 Or Me.Type_SNo.Text = 29 Or Me.Type_SNo.Text = 31 Or Me.Type_SNo.Text = 40 Or
                   Me.Type_SNo.Text = 33 Or Me.Type_SNo.Text = 34 Or Me.Type_SNo.Text = 35 Or
                   (InStr(1, UCase(Me.Tool_Type.Text), "REAMER") = 0 And Me.Type_SNo.Text <> 36 And Me.Type_SNo.Text <> 37 And Me.Category_Code.Text <> "HC" And
                    Me.Category_Code.Text <> "HN" And Me.Category_Code.Text <> "HS" And Me.Category_Code.Text <> "HP")) Then

                    'Old if condition
                    'If (Me.Type_SNo.Text = 11 Or Me.Type_SNo.Text = 12 Or Me.Type_SNo.Text = 13 Or Me.Type_SNo.Text = 14 Or
                    'Me.Type_SNo.Text = 15 Or Me.Type_SNo.Text = 17 Or Me.Type_SNo.Text = 18 Or Me.Type_SNo.Text = 19 Or
                    'Me.Type_SNo.Text = 20 Or Me.Type_SNo.Text = 21 Or Me.Type_SNo.Text = 22 Or Me.Type_SNo.Text = 23 Or
                    'Me.Type_SNo.Text = 24 Or Me.Type_SNo.Text = 26 Or Me.Type_SNo.Text = 29 Or Me.Type_SNo.Text = 31 Or
                    'Me.Type_SNo.Text = 33 Or Me.Type_SNo.Text = 34 Or Me.Type_SNo.Text = 35 Or
                    'InStr(1, UCase(Me.Tool_Type.Text), "REAMER") = 0)

                    Me.CorRad.Visible = True
                    Me.CorRad.Enabled = True
                    Me.CorRad.DropDownStyle = ComboBoxStyle.Simple
                    Me.CorRad.Height = 24
                    Me.CorRad.Text = ""
                    'Me.CorRad.FlatStyle = System.Windows.Forms.Border3DStyle.RaisedOuter
                    Me.CorRad_Lbl.Visible = True
                    Me.CorRad_Lbl.Text = "Corner Radii :"
                    Me.Helix_Angle_ThreadSpec.Text = ""
                    If Me.Type_SNo.Text = 11 Or UCase(Me.Tool_Type.Text) = "FLAT ENDMILL" Then
                        Me.CorRad.Enabled = False
                        Me.CorRad.DropDownStyle = ComboBoxStyle.Simple
                        Me.CorRad.Height = 24
                        Me.CorRad.Text = 0
                    End If
                End If

                If Me.Type_SNo.Text = 12 Or
                   InStr(1, LCase(Me.Tool_Type.Text), LCase("Ballnose")) > 0 Then 'BALLNOSE - AUTO FILLING CODE PENDING
                    Me.CorRad.Enabled = False
                    'CorRad.FlatStyle = System.Windows.Forms.Border3DStyle.RaisedOuter
                    Me.CorRad_Lbl.Text = "Corner Radii :"
                    'Trial_Combo.AllowDrop = False
                ElseIf (Me.Type_SNo.Text = 14 Or Me.Type_SNo.Text = 15) Or
                    InStr(1, LCase(Me.Tool_Type.Text), LCase("Drill")) > 0 Then 'DRILL / SPECIAL DRILL
                    Me.CorRad_Lbl.Text = "Lip Angle :"
                ElseIf (Me.Type_SNo.Text = 18 Or Me.Type_SNo.Text = 19 Or Me.Type_SNo.Text = 20) Or
                    InStr(1, LCase(Me.Tool_Type.Text), LCase("Thread")) > 0 Then 'THREAD MILL / TAPS
                    Me.CorRad_Lbl.Text = "Thread Type :"
                    Me.CorRad.DropDownStyle = ComboBoxStyle.DropDownList
                    Me.CorRad.Items.Clear()
                    If Me.Units.Text = "Metric" Then
                        strQuery = "select * from settings_thread_type "
                        SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                        READER = SQLCmd.ExecuteReader
                        While READER.Read
                            Dim sType = READER.GetString("Type")
                            If UCase(sType) = UCase(Me.Units.Text) Then
                                Me.CorRad.Items.Add(sType)
                            End If
                        End While
                        Me.CorRad.Items.Add("")
                        READER.Dispose()
                    Else
                        strQuery = "select * from settings_thread_type "
                        SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                        READER = SQLCmd.ExecuteReader
                        While READER.Read
                            Dim sType = READER.GetString("Type")
                            If UCase(sType) <> UCase("METRIC") Then
                                Me.CorRad.Items.Add(sType)
                            End If
                        End While
                        Me.CorRad.Items.Add("")
                        READER.Dispose()
                    End If
                    Me.Helix_Angle_ThreadSpec.Text = ""
                ElseIf Me.Type_SNo.Text = 21 Then 'CHAMFER TOOL
                    Me.CorRad_Lbl.Text = "Chamfer Angle :"
                ElseIf Me.Type_SNo.Text = 29 Or Me.Type_SNo.Text = 31 Or Me.Type_SNo.Text = 40 Then 'BORING HEAD / BORING TOOL/BORING CARTRIDGE
                    Me.CorRad_Lbl.Text = "Min Bore Ø :"
                ElseIf InStr(1, UCase(Me.Tool_Type.Text), "BALLNOSE") > 0 Then 'ANGLE HEAD TOOLS  / INSERTS + BALLNOSE
                    Me.CorRad.Visible = True
                    Me.CorRad_Lbl.Visible = True
                    Me.CorRad_Lbl.Text = "Corner Radii :"
                ElseIf (UCase(Me.Tool_Type.Text) = "CORNER RADIUS ENDMILL" Or UCase(Me.Tool_Type.Text) = "HOLEMILL") Then 'ANGLE HEAD TOOLS / INSERTS + CORNER RADII ENDMILL / HOLEMILL
                    Me.CorRad.Visible = True
                    Me.CorRad_Lbl.Visible = True
                    Me.CorRad_Lbl.Text = "Corner Radii :"
                ElseIf (InStr(1, UCase(Me.Tool_Type.Text), "DRILL") > 0) Then 'ANGLE HEAD TOOLS / INSERTS + DRILLS
                    Me.CorRad_Lbl.Text = "Lip Angle :"
                ElseIf (InStr(1, UCase(Me.Tool_Type.Text), "ROUND") > 0) Then 'ROUND INSERT
                    Me.CorRad_Lbl.Text = "Insert Radius :"
                ElseIf UCase(Me.Tool_Type.Text) = "REAMER" Then 'ANGLE HEAD TOOLS / INSERTS + REAMER
                    Me.CorRad.Visible = False
                    Me.CorRad_Lbl.Visible = False
                ElseIf Me.Category_Code.Text = "HL" Or Me.Category_Code.Text = "HE" Then   'Jagananth   03/02/2023
                    Me.CorRad.Visible = True
                    Me.CorRad_Lbl.Visible = True
                    Me.CorRad_Lbl.Text = "Gauge Length :"
                End If

                '*SHANK DIA* - INCLUSION CONDITION
                If (Me.Type_SNo.Text >= 11 And Me.Type_SNo.Text <= 28) Or
                    (((Me.Type_SNo.Text = 29 Or Me.Type_SNo.Text = 31 Or Me.Type_SNo.Text = 40) And InStr(1, UCase(Me.Tool_Type.Text), "CYLINDRICAL")) > 0) Or
                    (Me.Type_SNo.Text = 30 Or Me.Type_SNo.Text = 32 Or Me.Type_SNo.Text = 35) Then
                    Me.Shank_Dia.Visible = True
                    If Me.Type_SNo.Text <> 22 And Me.Type_SNo.Text <> 23 And Me.Type_SNo.Text <> 24 Then 'DISABLE IN CASE OF SOLID T-SLOT - LOLLYPOP AND DOVETAIL
                        'And InStr(1, UCase(Me.Tool_Type.Text), "T-SLOT") = 0
                        Me.Shank_Dia.Enabled = True
                    End If
                    If Me.Type_SNo.Text = 22 Or Me.Type_SNo.Text = 23 Or Me.Type_SNo.Text = 24 Then ' Or InStr(1, UCase(Me.Tool_Type.Text), "T-SLOT") > 0 
                        'Me.Shank_Dia.TabIndex = 9
                        'Me.Neck_Type.TabIndex = 6
                    End If
                    Me.Shank_Dia_Lbl.Visible = True
                    Me.Shank_Dia_Lbl.Text = "Shank Ø :"
                ElseIf Me.Category_Code.Text = "HL" Or Me.Category_Code.Text = "HE" Then    'Jagananth   03/02/2023
                    Me.Shank_Dia_Lbl.Visible = True
                    Me.Shank_Dia_Lbl.Text = "Holding Ø :"
                    Me.Shank_Dia.Visible = True
                    Me.Shank_Dia.Enabled = True
                Else
                    Me.Shank_Dia.Visible = False
                    Me.Shank_Dia.Enabled = False
                    Me.Shank_Dia_Lbl.Visible = False
                End If

                If Me.Type_SNo.Text = 27 Then
                    Me.Shank_Dia_Lbl.Text = "Locating Bore Ø :"
                End If

                If InStr(1, UCase(Me.Tool_Type.Text), "EXTERNAL") > 0 Then
                    Me.Shank_Dia_Lbl.Text = "Shank Height :"
                End If


                '*NUMBER OF FLUTES* - INCLUSION CONDITION
                If (Me.Type_SNo.Text >= 11 And Me.Type_SNo.Text <= 28) Or
                   Me.Type_SNo.Text = 31 Or Me.Type_SNo.Text = 33 Or Me.Type_SNo.Text = 34 Or Me.Type_SNo.Text = 35 Or Me.Type_SNo.Text = 40 Then
                    Me.NoOf_Flutes.Visible = True
                    Me.NoOf_Flutes.Enabled = True
                    Me.NoOf_Flutes_Lbl.Visible = True
                    Me.NoOf_Flutes_Lbl.Text = "No. of Flutes :"
                End If

                If Me.Type_SNo.Text = 27 Or Me.Type_SNo.Text = 28 Then
                    Me.NoOf_Flutes_Lbl.Text = "No. of Inserts :"
                ElseIf Me.Type_SNo.Text = 31 Then
                    Me.NoOf_Flutes_Lbl.Text = "No. of Insert Pockets :"
                ElseIf Me.Type_SNo.Text = 33 Then
                    Me.NoOf_Flutes_Lbl.Text = "No. of Indexings :"
                ElseIf Me.Type_SNo.Text = 34 Then
                    Me.NoOf_Flutes_Lbl.Text = "No. of Edges :"

                End If

                If Me.Type_SNo.Text = 14 Or Me.Type_SNo.Text = 15 Or InStr(UCase(Me.Tool_Type.Text), "DRILL") > 0 Then
                    Me.NoOf_Flutes.Text = 2
                End If

                '*FLUTE LENGTH* - INCLUSION CONDITION 
                If (Me.Type_SNo.Text >= 11 And Me.Type_SNo.Text <= 20) Or
                   (Me.Type_SNo.Text >= 22 And Me.Type_SNo.Text <= 26) Or
                   (Me.Type_SNo.Text >= 33 And Me.Type_SNo.Text <= 35) Then
                    Me.Flute_Len.Visible = True
                    Me.Flute_Len.Enabled = True
                    Me.Flute_Len_Lbl.Visible = True
                    Me.Flute_Len_Lbl.Text = "Flute Length :"
                End If

                If Me.Type_SNo.Text = 22 Or Me.Type_SNo.Text = 23 Or InStr(1, UCase(Me.Tool_Type.Text), "T-SLOT") > 0 Then 'T-SLOT & LOLLYPOP TOOL CASE
                    'Me.Flute_Len.Enabled = False    'This line is disabeled by Jagannath 20/06/2020
                End If

                If Me.Type_SNo.Text = 33 Or Me.Type_SNo.Text = 34 Then 'INSERT
                    Me.Flute_Len_Lbl.Text = "Cutting Length :"
                End If

                '*NECK TYPE* - INCLUSION CONDITION
                If (Me.Type_SNo.Text >= 11 And Me.Type_SNo.Text <= 24) Or
                   (Me.Type_SNo.Text = 26 Or Me.Type_SNo.Text = 28 Or Me.Type_SNo.Text = 30 Or Me.Type_SNo.Text = 31 Or Me.Type_SNo.Text = 35) Then
                    Me.Neck_Type.Visible = True
                    Me.Neck_Type.Enabled = True

                    Me.Neck_Type.DropDownStyle = ComboBoxStyle.DropDownList
                    Me.Neck_Type.FlatStyle = System.Windows.Forms.Border3DStyle.RaisedOuter
                    Me.Neck_Type.Items.Clear()
                    strQuery = "select * from settings_tool_neck_type "
                    SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                    READER = SQLCmd.ExecuteReader
                    While READER.Read
                        Dim sType = READER.GetString("Type")
                        If (Me.Type_SNo.Text = 22 Or Me.Type_SNo.Text = 23 Or Me.Type_SNo.Text = 24) AndAlso
                            sType <> "Larger than Cutting Ø" Then
                            Me.Neck_Type.Items.Add(sType)
                        ElseIf (Me.Type_SNo.Text <> 22 And Me.Type_SNo.Text <> 23 And Me.Type_SNo.Text <> 24) Then
                            Me.Neck_Type.Items.Add(sType)
                        End If
                    End While
                    Me.Neck_Type.Items.Add("")
                    READER.Dispose()
                    Me.Neck_Type_Lbl.Visible = True
                End If

                '*NECK LENGTH - INCLUSION CONDITION
                If Me.Type_SNo.Text = 29 Then
                    Me.Neck_Len.Visible = True
                    Me.Neck_Len.Enabled = True
                    Me.Neck_Len_Lbl.Visible = True
                    Me.Neck_Len_Lbl.Text = " Neck Length :"
                End If

                '*NECK DIAMETER - INCLUSION CONDITION
                If (Me.Type_SNo.Text = 29 Or Me.Type_SNo.Text = 40) Or (Me.Type_SNo.Text = 32 And InStr(1, UCase(Me.Tool_Type.Text), "EXTERNAL") > 0) Then
                    Me.Neck_Dia.Visible = True
                    Me.Neck_Dia.Enabled = False
                    Me.Neck_Dia_Lbl.Visible = True
                    If Me.Type_SNo.Text = 29 Or Me.Type_SNo.Text = 40 Then
                        Me.Neck_Dia_Lbl.Text = "Main Head Ø :"
                    ElseIf Me.Type_SNo.Text = 32 Then
                        Me.Neck_Dia_Lbl.Text = "Shank Width :"
                        Me.Neck_Dia.Enabled = True

                        Me.Neck_Dia.Location = Me.Shank_Dia.Location
                        Me.Neck_Dia_Lbl.Location = Me.Shank_Dia_Lbl.Location

                        Me.Shank_Dia.Location = Me.Cutting_Dia.Location
                        Me.Shank_Dia_Lbl.Location = Me.Cutting_Dia_Lbl.Location
                    End If
                ElseIf (Me.Type_SNo.Text = 32 And InStr(1, UCase(Me.Tool_Type.Text), "INTERNAL") > 0) Then
                    Me.Neck_Dia.Visible = False
                    Me.Neck_Dia.Enabled = False
                    Me.Neck_Dia_Lbl.Visible = False
                End If

                '*OAL : TOTAL LENGTH - INCLUSION CONDITION
                If (Me.Type_SNo.Text >= 11 And Me.Type_SNo.Text <= 32) Or
                    Me.Type_SNo.Text = 35 Then
                    Me.Total_Length.Visible = True

                    If Me.Type_SNo.Text = 25 Or Me.Type_SNo.Text = 27 Or Me.Type_SNo.Text = 32 Then
                        Me.Total_Length.Enabled = True
                    Else
                        Me.Total_Length.Enabled = False
                    End If

                    Me.Total_Length_Lbl.Visible = True
                End If

                If Me.Type_SNo.Text = 27 Then 'INSERT SHELL MILL
                    Me.Total_Length_Lbl.Text = "Cutter Height :"
                ElseIf Me.Type_SNo.Text = 28 Then 'INSERT SHANK MILL
                    Me.Total_Length_Lbl.Text = "Shank Length :"
                ElseIf (Me.Type_SNo.Text = 29 Or Me.Type_SNo.Text = 31 Or Me.Type_SNo.Text = 40) And InStr(1, UCase(Me.Tool_Type.Text), "CYLINDRICAL") = 0 Then 'BORING TOOL
                    Me.Total_Length_Lbl.Text = "Length from Gauge Plane :"
                    Me.Total_Length_Lbl.Font = New Font("Microsoft Sans Serif", 7.0)
                ElseIf (Me.Type_SNo.Text = 29 Or Me.Type_SNo.Text = 40 Or Me.Type_SNo.Text = 31) And InStr(1, UCase(Me.Tool_Type.Text), "CYLINDRICAL") > 0 Then
                    Me.Total_Length_Lbl.Text = "Total Length :"
                ElseIf Me.Type_SNo.Text = 33 Then 'INDEXABLE INSERT
                    Me.Total_Length_Lbl.Text = "Cutting Length :"
                End If

                Me.Total_Length.BackColor = Color.White

                '*HELIX ANGLE* - INCLUSION CONDITION
                If (Me.Type_SNo.Text >= 11 And Me.Type_SNo.Text <= 17) Or
                   (Me.Type_SNo.Text >= 21 And Me.Type_SNo.Text <= 25) Or
                   Me.Type_SNo.Text = 35 Then

                    Me.Helix_Angle_ThreadSpec.Visible = True
                    'Me.Helix_Angle_ThreadSpec.Enabled = True
                    Me.Helix_Angle_ThreadSpec.Items.Clear()
                    Me.Helix_Angle_Lbl.Visible = True
                    Me.Helix_Angle_Lbl.Text = "Helix Angle :"
                End If

                If (Me.Type_SNo.Text = 18 Or Me.Type_SNo.Text = 19 Or Me.Type_SNo.Text = 20) Or
                    InStr(1, UCase(Me.Tool_Type.Text), "THREAD") > 0 Then 'THREAD SPEC IN CASE OF THREADING TOOLS
                    Me.Helix_Angle_ThreadSpec.Visible = True
                    Me.Helix_Angle_ThreadSpec.Enabled = True
                    'Me.Helix_Angle_ThreadSpec.Text = ""
                    Me.Helix_Angle_ThreadSpec.Items.Clear()
                    Me.Helix_Angle_Lbl.Text = "Thread Spec :"
                    Me.Helix_Angle_Lbl.Visible = True

                    If Me.Type_SNo.Text = 19 Or Me.Type_SNo.Text = 20 Then
                        Me.Tool_Spec_Tolerance.Location = Me.Helix_Angle_ThreadSpec.Location
                        Me.Tool_Spec_Lbl.Location = Me.Helix_Angle_Lbl.Location
                        Me.Tool_Spec_Tolerance.TabIndex = Me.Helix_Angle_ThreadSpec.TabIndex
                        Me.Helix_Angle_ThreadSpec.Location = Me.Cutting_Dia.Location
                        Me.Helix_Angle_Lbl.Location = Me.Cutting_Dia_Lbl.Location
                        Me.Helix_Angle_ThreadSpec.TabIndex = Me.Cutting_Dia.TabIndex
                    End If
                End If

                '*TOOL MATERIAL* - EXCEPTION CONDITION
                If Me.Type_SNo.Text <> 36 And Me.Type_SNo.Text <> 37 And Me.Type_SNo.Text <> 38 Then
                    Me.Tool_Matl.Visible = True
                    Me.Tool_Matl.Enabled = True
                    Me.Tool_Matl.DropDownStyle = ComboBoxStyle.DropDownList

                    '*LOADING TOOL MATL TO DROP DOWN - INCLUSION CONDITION
                    If (Me.Type_SNo.Text >= 11 And Me.Type_SNo.Text <= 25) Or
                        (Me.Type_SNo.Text >= 33 And Me.Type_SNo.Text <= 35) Then

                        Me.Tool_Matl.Items.Clear()
                        strQuery = "select * from settings_tool_material "
                        SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                        READER = SQLCmd.ExecuteReader
                        While READER.Read
                            Dim sMaterial = READER.GetString("Material")
                            Me.Tool_Matl.Items.Add(sMaterial)
                        End While
                        Me.Tool_Matl.Items.Add("")
                        READER.Dispose()

                        Me.Tool_Matl_Lbl.Visible = True
                        If Me.Type_SNo.Text = 33 Or Me.Type_SNo.Text = 34 Then
                            Me.Tool_Matl_Lbl.Text = "Insert Material :"
                        End If

                    ElseIf (Me.Type_SNo.Text >= 26 And Me.Type_SNo.Text <= 32) Or Me.Type_SNo.Text = 40 Then
                        Me.Tool_Matl.Items.Clear()
                        strQuery = "select * from settings_insert_tool_shank_material "
                        SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                        READER = SQLCmd.ExecuteReader
                        While READER.Read
                            Dim sMaterial = READER.GetString("Material")
                            Me.Tool_Matl.Items.Add(sMaterial)
                        End While
                        Me.Tool_Matl.Items.Add("")
                        READER.Dispose()

                        If Me.Type_SNo.Text <> 27 Then 'SHELL MILL
                            Me.Tool_Matl_Lbl.Visible = True
                            Me.Tool_Matl_Lbl.Text = "Cutter Body Material :"
                        Else 'SHANK MILL / BURNISHING / BORING HEAD / BORING BAR / BORING TOOL / TURNING TOOL
                            Me.Tool_Matl_Lbl.Visible = True
                            Me.Tool_Matl_Lbl.Text = "Shank Material :"
                        End If
                    ElseIf Me.Category_Code.Text = "HL" Then    'Jagananth   03/02/2023
                        Me.Tool_Matl_Lbl.Visible = True
                        Me.Tool_Matl.Visible = True
                        Me.Tool_Matl_Lbl.Text = "Spindle Taper :"
                        Me.Tool_Matl.Items.Clear()

                        strQuery = "select * from settings_tool_holder_taper_type "
                        SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                        READER = SQLCmd.ExecuteReader
                        While READER.Read
                            Dim sMaterial = READER.GetString("Type")
                            Me.Tool_Matl.Items.Add(sMaterial)
                        End While
                        Me.Tool_Matl.Items.Add("")
                        READER.Dispose()
                    ElseIf (Me.Type_SNo.Text >= 101) Or Me.Category_Code.Text = "HC" Then    'Jagannath   03/02/2023
                        Me.Tool_Matl_Lbl.Visible = False
                        Me.Tool_Matl.Visible = False
                    End If
                End If

                '*MAKE*
                Me.Make.Visible = True
                Me.Make.Enabled = True
                Me.Make.DropDownStyle = ComboBoxStyle.DropDownList
                Me.Make.Items.Clear()
                strQuery = "select * from settings_make "
                SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                READER = SQLCmd.ExecuteReader
                While READER.Read
                    Dim sMake = READER.GetString("Make")
                    Me.Make.Items.Add(sMake)
                End While
                Me.Make.Items.Add("")
                READER.Dispose()
                Me.Make_Lbl.Visible = True

                '*MATERIAL GEOM* - EXCLUSION CONDITION
                'If Me.Type_SNo.Text <> 36 And Me.Type_SNo.Text <> 37 And Me.Type_SNo.Text <> 38 Then
                If (Me.Type_SNo.Text <> 36 And Me.Type_SNo.Text <> 37 And Me.Type_SNo.Text <> 38) And (Me.Type_SNo.Text < 101 And Me.Type_SNo.Text > 134) Then       'Jagananth   03/02/2023
                    Me.Matl_Geom.Visible = True
                    Me.Matl_Geom.Enabled = True
                    Me.Matl_Geom.Items.Clear()
                    strQuery = "select * from settings_material_geometry "
                    SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                    READER = SQLCmd.ExecuteReader
                    While READER.Read
                        Dim sMatl_Geom = READER.GetString("Matl_Geom")
                        Me.Matl_Geom.Items.Add(sMatl_Geom)
                    End While
                    Me.Matl_Geom.Items.Add("")
                    READER.Dispose()
                    Me.Matl_Geom_Lbl.Visible = True
                    'ElseIf Me.Category_Code.Text = "HL" Or Me.Category_Code.Text = "HE" Or Me.Category_Code.Text = "HP" Or Me.Category_Code.Text = "HC" Or Me.Category_Code.Text = "HN" Or Me.Category_Code.Text = "HS" Then         'Jagananth    03/02/2023
                    '    Matl_Geom_Lbl.Visible = False
                    '    Me.Matl_Geom.Visible = False
                    '    Me.Matl_Geom.Enabled = False
                End If

                '*COATING* - INCLUSION CONDITION
                If (Me.Type_SNo.Text >= 11 And Me.Type_SNo.Text <= 26) Or
                   (Me.Type_SNo.Text >= 33 And Me.Type_SNo.Text <= 35) Then
                    Me.Coating.Visible = True
                    Me.Coating.Enabled = True
                    Me.Coating.DropDownStyle = ComboBoxStyle.DropDownList
                    Me.Coating.Items.Clear()
                    strQuery = "select * from settings_tool_coating "
                    SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                    READER = SQLCmd.ExecuteReader
                    While READER.Read
                        Dim sCoating = READER.GetString("Coating")
                        Me.Coating.Items.Add(sCoating)
                    End While
                    Me.Coating.Items.Add("")
                    READER.Dispose()
                    Me.Coating_Lbl.Visible = True
                End If

                '*OPERATION* - INCLUSION CONDITION 
                If (Me.Type_SNo.Text >= 11 And Me.Type_SNo.Text <= 13) Or
                    Me.Type_SNo.Text = 17 Or Me.Type_SNo.Text = 18 Or Me.Type_SNo.Text = 20 Or
                   (Me.Type_SNo.Text >= 22 And Me.Type_SNo.Text <= 25) Or
                   (Me.Type_SNo.Text >= 27 And Me.Type_SNo.Text <= 35) Or Me.Type_SNo.Text = 40 Then

                    If Me.Type_SNo.Text = 20 Then 'FOR HAND TAPS CONVERTED TO UNIT OF PACKING
                        Me.Operation_UOP.Visible = True
                        Me.Operation_UOP.Enabled = True
                        Me.Operation_UOP.Items.Clear()
                        strQuery = "select * from settings_packing_unit "
                        SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                        READER = SQLCmd.ExecuteReader
                        While READER.Read
                            Dim sUnit = READER.GetString("Unit")
                            Me.Operation_UOP.Items.Add(sUnit)
                        End While
                        READER.Dispose()
                        Me.Operation_Lbl.Text = "Unit of Packing :"
                        Me.Operation_Lbl.Visible = True
                    ElseIf Me.Type_SNo.Text = 31 Then 'BORING TOOL OPERATION TYPE
                        Me.Operation_UOP.Visible = True
                        Me.Operation_UOP.Enabled = True
                        Me.Operation_UOP.Items.Clear()
                        strQuery = "select * from settings_boring_operation_type "
                        SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                        READER = SQLCmd.ExecuteReader
                        While READER.Read
                            Dim sTYPE = READER.GetString("Type")
                            Me.Operation_UOP.Items.Add(sTYPE)
                        End While
                        Me.Operation_UOP.Items.Add("")
                        READER.Dispose()
                        Me.Operation_UOP.Width = 130
                        Me.Operation_Lbl.Visible = True
                    Else
                        Me.Operation_UOP.Visible = True
                        Me.Operation_UOP.Enabled = True
                        Me.Operation_UOP.Items.Clear()
                        strQuery = "select * from settings_mc_operation_type "
                        SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                        READER = SQLCmd.ExecuteReader
                        While READER.Read
                            Dim sType = READER.GetString("Type")
                            Me.Operation_UOP.Items.Add(sType)
                        End While
                        Me.Operation_UOP.Items.Add("")
                        READER.Dispose()
                        Me.Operation_Lbl.Visible = True
                    End If
                End If

                '*TOOL LIFE IN RG - THIS FIELD IS FULLY BASED ON OPERATION SELECTION


                '*TOOL LIFE IN FIN* - INCLUSION CONDITION
                If (Me.Type_SNo.Text >= 14 And Me.Type_SNo.Text <= 16) Or
                   (Me.Type_SNo.Text >= 19 And Me.Type_SNo.Text <= 21) Or
                   Me.Type_SNo.Text = 26 Then
                    Me.ToolLife_Fn.Visible = True
                    Me.ToolLife_Fn.Enabled = True
                    Me.ToolLife_Fn_Lbl.Visible = True
                    Me.ToolLife_Fn_Lbl.Text = "Tool Life :"
                End If

                '*REGRIND STATUS* - INCLUSION CONDITION
                If (Me.Type_SNo.Text >= 11 And Me.Type_SNo.Text <= 25) Or
                    Me.Type_SNo.Text = 27 Or Me.Type_SNo.Text = 28 Or Me.Type_SNo.Text = 35 Then
                    Me.Regrind_Status.Visible = True
                    Me.Regrind_Status.Enabled = True
                    Me.Regrind_Status.Items.Clear()
                    strQuery = "select * from settings_yes_no "
                    SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                    READER = SQLCmd.ExecuteReader
                    While READER.Read
                        Dim sChoice = READER.GetString("Choice")
                        Me.Regrind_Status.Items.Add(sChoice)
                    End While
                    Me.Regrind_Status.Items.Add("")
                    READER.Dispose()
                    Me.Regrind_Status_Lbl.Visible = True

                    'SETTING DEFAULT NO FOR USUALLY NON REGRINDABLE TYPE OF TOOLS
                    If Me.Type_SNo.Text = 22 Or Me.Type_SNo.Text = 23 Or Me.Type_SNo.Text = 24 Or Me.Type_SNo.Text = 25 Then
                        Me.Regrind_Status.SelectedIndex = 1
                    End If
                End If

                If Me.Type_SNo.Text = 19 Or Me.Type_SNo.Text = 20 Then 'HELICOIL AND REGULAR TYPES FOR TAPS - HARD CODED DROP DOWN FEED
                    Me.Regrind_Status.Visible = True
                    Me.Regrind_Status.Enabled = True
                    Me.Regrind_Status.Items.Clear()
                    Me.Regrind_Status.Items.Add("Regular Thread")
                    Me.Regrind_Status.Items.Add("Helicoil Thread")

                    Me.Regrind_Status_Lbl.Visible = True
                    Me.Regrind_Status_Lbl.Text = "Thread Hole Type :"
                End If

                If Me.Type_SNo.Text = 27 Or Me.Type_SNo.Text = 28 Then 'INSERT TYPE CUTTERS - HARD CODED DROP DOWN FEED
                    Me.Regrind_Status.Visible = True
                    Me.Regrind_Status.Enabled = True
                    Me.Regrind_Status.Items.Clear()
                    Me.Regrind_Status.Items.Add("Indexable")
                    Me.Regrind_Status.Items.Add("Non Indexable")

                    Me.Regrind_Status_Lbl.Visible = True
                    Me.Regrind_Status_Lbl.Text = "Indexable Type :"
                End If

                '*TOOL SPEC - TOOL SPEC TEXT / TOLERANCE / RADIUS SIDES / DOVETAIL ANGLE / CUTTER WHICH SEATS INSERTS - INCLUSION CONDITION
                If Me.Type_SNo.Text = 15 Or (Me.Type_SNo.Text >= 17 And Me.Type_SNo.Text <= 20) Or
                   Me.Type_SNo.Text = 22 Or Me.Type_SNo.Text = 24 Or Me.Type_SNo.Text = 25 Or
                   (Me.Type_SNo.Text >= 31 And Me.Type_SNo.Text <= 32) Or
                   (Me.Type_SNo.Text = 35 And UCase(Me.Tool_Type.Text) = "HOLEMILL") Then

                    'Me.Tool_Spec_Tolerance.CharacterCasing = CharacterCasing.Upper

                    Me.Tool_Spec_Tolerance.Visible = True
                    Me.Tool_Spec_Tolerance.Enabled = True
                    Me.Tool_Spec_Lbl.Visible = True
                    Me.Tool_Spec_Lbl.Text = "Tool Spec :"
                    Me.Tool_Spec_Tolerance.DropDownStyle = ComboBoxStyle.Simple
                    Me.Tool_Spec_Tolerance.Height = 24
                    'Me.New_Tools.Height = 750
                    Me.Tool_Spec_Tolerance.Text = ""
                Else
                    Me.Tool_Spec_Tolerance.Visible = False
                    Me.Tool_Spec_Tolerance.Enabled = False
                    Me.Tool_Spec_Lbl.Visible = False
                End If

                If Me.Type_SNo.Text = 18 Or Me.Type_SNo.Text = 19 Or Me.Type_SNo.Text = 20 Then 'THREADMILL / TAP
                    Me.Tool_Spec_Lbl.Text = "Thread Tolerance :"
                    Me.Tool_Spec_Tolerance.DropDownStyle = ComboBoxStyle.DropDownList
                    Me.Tool_Spec_Tolerance.Enabled = False
                ElseIf Me.Type_SNo.Text = 22 Then 'T-SLOT TOOL RADIUS SIDE 'Or InStr(1, UCase(Me.Tool_Type.Text), "T-SLOT") > 0 
                    Me.Tool_Spec_Tolerance.DropDownStyle = ComboBoxStyle.DropDownList
                    Me.Tool_Spec_Tolerance.Items.Clear()
                    strQuery = "select * from settings_tslot_radius_sides "
                    SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                    READER = SQLCmd.ExecuteReader
                    While READER.Read
                        Dim sSides = READER.GetString("Sides")
                        Me.Tool_Spec_Tolerance.Items.Add(sSides)
                    End While
                    Me.Tool_Spec_Tolerance.Items.Add("")
                    READER.Dispose()
                    Me.Tool_Spec_Tolerance.Width = 150
                    Me.Tool_Spec_Lbl.Visible = True
                    Me.Tool_Spec_Lbl.Text = "Radius Side :"
                ElseIf Me.Type_SNo.Text = 24 Then 'Dovetail tool
                    Me.Tool_Spec_Lbl.Text = "Dovetail Angle :"
                End If

                If Me.Type_SNo.Text = 22 Or Me.Type_SNo.Text = 23 Or InStr(1, UCase(Me.Tool_Type.Text), "T-SLOT") > 0 Then 'T-SLOT & LOLLYPOP TOOL CASE
                    Me.Tool_Spec_Tolerance.TabIndex = 10
                End If

                '*TOOL DRAWING REF* - INCLUSION CONDITION
                If (Me.Type_SNo.Text >= 11 And Me.Type_SNo.Text <= 17) Or
                   (Me.Type_SNo.Text >= 21 And Me.Type_SNo.Text <= 26) Or
                   (Me.Type_SNo.Text >= 30 And Me.Type_SNo.Text <= 32) Or
                   Me.Type_SNo.Text = 35 Then

                    Me.Dwg_Ref.CharacterCasing = CharacterCasing.Upper
                    Me.Dwg_Ref.Visible = True
                    Me.Dwg_Ref.Enabled = True
                    Me.Dwg_Ref_Lbl.Visible = True
                End If

                If InStr(1, UCase(Me.Tool_Type.Text), "STEP DRILL") > 0 Or InStr(1, UCase(Me.Tool_Type.Text), "SPECIAL") > 0 Then
                    Me.Dwg_Ref.CharacterCasing = CharacterCasing.Upper
                    Me.Dwg_Ref.Visible = True
                    Me.Dwg_Ref.Enabled = True
                    Me.Dwg_Ref_Lbl.Visible = True
                End If

                '*REMARKS*
                Me.Remarks.CharacterCasing = CharacterCasing.Upper
                Me.Remarks.Visible = True
                Me.Remarks.Enabled = True
                Me.Remarks_Lbl.Visible = True

                '*CUTTER LIST* - INCLUSION CONDITION
                If Me.Type_SNo.Text = 30 Then
                    Me.Cutter_List.Visible = True
                    Me.Cutter_List.Enabled = False
                    Me.Cutter_List_Lbl.Visible = True
                    Me.Cutter_List_Lbl.Text = "Boring Head List :"

                ElseIf Me.Type_SNo.Text = 33 Or Me.Type_SNo.Text = 34 Then
                    Me.Cutter_List.Visible = True
                    Me.Cutter_List.Enabled = False
                    Me.Cutter_List_Lbl.Visible = True

                ElseIf Me.Type_SNo.Text = 36 Then
                    Me.Cutter_List.Visible = True
                    Me.Cutter_List.Enabled = False
                    Me.Cutter_List_Lbl.Visible = True
                    Me.Cutter_List_Lbl.Text = "Screws for Cutter :"

                ElseIf Me.Type_SNo.Text = 37 Then
                    Me.Cutter_List.Visible = True
                    Me.Cutter_List.Enabled = False
                    Me.Cutter_List_Lbl.Visible = True
                    Me.Cutter_List_Lbl.Text = "Key for Screws :"

                ElseIf Me.Type_SNo.Text = 38 Then
                    Me.Cutter_List.Visible = True
                    Me.Cutter_List.Enabled = False
                    Me.Cutter_List_Lbl.Visible = True
                    Me.Cutter_List_Lbl.Text = "Spares for Tools :"
                End If

                '*MOQ*
                Me.MOQ.Visible = True
                Me.MOQ.Enabled = True
                Me.MOQ_Lbl.Visible = True
                If Me.Type_SNo.Text = 33 Or Me.Type_SNo.Text = 34 Or Me.Type_SNo.Text = 36 Or Me.Type_SNo.Text = 37 Or Me.Type_SNo.Text = 38 Then
                    Me.MOQ_Lbl.Text = "Packing Qty. :"
                End If

                '*MIN INVENTORY*
                Me.Min_Inv.Visible = True
                Me.Min_Inv.Enabled = True
                Me.Min_Inv_Lbl.Visible = True

                '*LEAD TIME*
                Me.Lead_Time.Visible = True
                Me.Lead_Time.Enabled = True
                Me.Lead_Time_Lbl.Visible = True

                '*OK BUTTON
                Me.OK.Visible = True
                Me.OK.Enabled = True
                Me.OK.Top = 720

                '* CANCEL BUTTON
                Me.Cancel.Visible = True
                Me.Cancel.Enabled = True
                Me.Cancel.Top = 720

                Me.Size = New Size(750, 650) 'FULL SIZE
                Me.New_Tools.Height = 750
                Me.AutoScroll = True
                Me.Item_Type.Enabled = False
                Me.Item_Type.Font = New Font(Item_Type.Font, FontStyle.Bold)
                Me.Units.Enabled = False
                Me.Mfg_Code.Focus()

                ' MsgBox(Helix_Angle_ThreadSpec.Size)

                'Dim Form_Size As String
                'Form_Size = Helix_Angle_ThreadSpec.Size.Height
                'MsgBox(Form_Size)
                Me.CorRad.Height = 24
                Me.Helix_Angle_ThreadSpec.Height = 24
                Me.Tool_Spec_Tolerance.Height = 24
            End If

            MySqlConn.Close()

        Catch ex As Exception
            MsgBox("FAILURE TO COMMUNICATE !" & vbCrLf & vbCrLf & ex.Message)
        End Try

        Call CenterToScreen()

    End Sub

    Private Sub Tool_Type_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Tool_Type.SelectedIndexChanged
        If Me.Type_SNo.Text = 35 Then
            Angle_Head_Tools = 1
        ElseIf Me.Type_SNo.Text = 33 Or Me.Type_SNo.Text = 34 Then
            CuttingTool_Inserts = 1
        ElseIf Me.Type_SNo.Text = 27 Or Me.Type_SNo.Text = 28 Then
            Indexable_Cutters = 1
        ElseIf Me.Type_SNo.Text = 29 Or Me.Type_SNo.Text = 31 Or Me.Type_SNo.Text = 40 Then
            Boring_Tools = 1
        ElseIf Me.Type_SNo.Text = 32 Then
            Turning_Tools = 1
        End If

        If InStr(1, LCase(Me.Tool_Type.Text), LCase("Ballnose")) > 0 Then
            Me.CorRad.Enabled = False
        End If

        Item_Type.Enabled = False
        Item_Type_SelectedIndexChanged(Item_Type, EventArgs.Empty)

        'DISABLE OPERATION SELECTION AND ENABLE TOOL LIFE FIELD BASED ON TOOL TYPE SELECTED
        If InStr(1, Me.Tool_Type.Text, "Drill") > 0 Or InStr(1, Me.Tool_Type.Text, "Reamer") > 0 Or InStr(1, Me.Tool_Type.Text, "Boring") > 0 Then
            '(Me.Type_SNo.Text = 27 Or Me.Type_SNo.Text = 28) And

            Me.Operation_UOP.Visible = False
            Me.Operation_Lbl.Visible = False

            If Me.Type_SNo.Text <> 27 And Me.Type_SNo.Text <> 28 Then
                Me.ToolLife_Fn.Visible = True
                Me.ToolLife_Fn_Lbl.Visible = True
                Me.ToolLife_Fn_Lbl.Text = "Tool Life :"
            End If

        Else
            Me.Operation_UOP.Visible = True
            Me.Operation_Lbl.Visible = True

            'Jagannath   03/02/2023
            If Me.Type_SNo.Text > 101 Then
                Me.Operation_UOP.Visible = False
                Me.Operation_Lbl.Visible = False
            End If
            ' End of Jagannath   03/02/2023

            Me.ToolLife_Fn.Visible = False
            Me.ToolLife_Fn_Lbl.Visible = False
        End If

        If (Me.Type_SNo.Text = 29 Or Me.Type_SNo.Text = 31 Or Me.Type_SNo.Text = 40) And InStr(1, UCase(Me.Tool_Type.Text), "CYLINDRICAL") > 0 Then
            Me.Total_Length_Lbl.Text = "Total Length :"
        ElseIf (Me.Type_SNo.Text = 29 Or Me.Type_SNo.Text = 31 Or Me.Type_SNo.Text = 40) And InStr(1, UCase(Me.Tool_Type.Text), "CYLINDRICAL") = 0 Then
            Me.Total_Length_Lbl.Text = "Length from Gauge Plane :"
        End If

        Me.Tool_Type.Enabled = False

        'If InStr(1, UCase(Me.Tool_Type.Text), "THREAD") > 0 Then
        'Me.Tool_Spec_Lbl.Visible = True
        'Me.Tool_Spec_Tolerance.Visible = True
        'End If

    End Sub

    Private Sub Mfg_Code_TextChanged(sender As Object, e As EventArgs) Handles Mfg_Code.TextChanged
        If MainForm.New_Item_Radio.Checked = True And Mfg_Code.Text <> "" Then
            Mfg_Code.Text = UCase(Mfg_Code.Text)
        End If
        Spec_Generation()
    End Sub

    Private Sub Cutting_Dia_TextChanged(sender As Object, e As EventArgs) Handles Cutting_Dia.TextChanged
        Dim Tool_Dia As Double = 0


        If MainForm.New_Item_Radio.Checked = True Then
            If Me.Cutting_Dia.Text <> "" Then
                'NUMERIC VALIDATION
                If IsNumeric(Me.Cutting_Dia.Text) = False Then
                    If Mid(Me.Cutting_Dia.Text, 1, 1) = "." And (Me.Cutting_Dia.Text.Split(".").Length - 1 = 1) Then
                        Exit Sub
                    Else
                        MsgBox("ONLY NUMBER ENTRY PERMITTED", vbCritical, "ERROR")
                        Me.Cutting_Dia.Text = ""
                        'Me.CorRad.Text = ""
                        Exit Sub
                    End If
                End If

                'CASE OF BALLNOSE TOOLS
                Tool_Dia = CDbl(Cutting_Dia.Text)
                If Me.Type_SNo.Text = 12 Or InStr(1, LCase(Me.Tool_Type.Text), LCase("Ballnose")) > 0 Then
                    Me.CorRad.Enabled = False
                    Me.CorRad.DropDownStyle = ComboBoxStyle.Simple
                    Me.CorRad.Height = 24
                    Me.CorRad.Text = Math.Round(Tool_Dia / 2, 3, MidpointRounding.AwayFromZero)
                End If
            End If

            'DELETE CORNER RADIUS VALUE IN VALID CASES IF CUTTING DIAMETER VALUE IS DELETED
            If Me.Cutting_Dia.Text = "" AndAlso Me.Type_SNo.Text <> 11 And InStr(1, UCase(Me.Tool_Type.Text), "FLAT ENDMILL") = 0 And
                (Me.Type_SNo.Text <> 14 And Me.Type_SNo.Text <> 15 And Me.Type_SNo.Text <> 16 And Me.Type_SNo.Text <> 18 And Me.Type_SNo.Text <> 19 And
                Me.Type_SNo.Text <> 20 And Me.Type_SNo.Text <> 21 And Me.Type_SNo.Text <> 29 And Me.Type_SNo.Text <> 40 And
                InStr(1, UCase(Me.Tool_Type.Text), "DRILL") = 0 And InStr(1, UCase(Me.Tool_Type.Text), "THREAD") = 0 And InStr(1, UCase(Me.Tool_Type.Text), "REAMER") = 0) Then
                Me.CorRad.Text = ""
            End If

            Me.Shank_Dia.Text = ""
            Me.Neck_Type.Text = ""
            Me.Neck_Dia.Text = ""
            Me.Neck_Len.Text = ""
            Me.Flute_Len.Text = ""
            Me.Total_Length.Text = ""

        End If

        Spec_Generation()

    End Sub

    Private Sub Cutting_Dia_Leave(sender As Object, e As System.EventArgs) Handles Cutting_Dia.Leave
        If Me.Cutting_Dia.Text <> "" AndAlso Me.Type_SNo.Text = 27 AndAlso Me.Cutting_Dia.Text < 32 Then
            MsgBox("MINIMUM DIAMETER PERMITTED FOR A SHELL MILL TYPE CUTTER IS 32mm !", vbCritical, "ERROR")
            Me.Cutting_Dia.Text = ""
            Me.Cutting_Dia.Focus()
        ElseIf Me.Type_SNo.Text = 34 Then
            Me.Make.Text = ""
        End If
    End Sub

    Private Sub CorRad_TextChanged(sender As Object, e As EventArgs) Handles CorRad.TextChanged

        If MainForm.New_Item_Radio.Checked = True Then
            If Me.CorRad.Text <> "" Then

                '*ENTRY NOT PERMITTED IF CUTTING DIA NOT ENTERED
                If Me.Cutting_Dia.Text = "" And (Me.Type_SNo.Text <> 11 And Me.Type_SNo.Text <> 14 And Me.Type_SNo.Text <> 15 And
                   Me.Type_SNo.Text <> 18 And Me.Type_SNo.Text <> 19 And Me.Type_SNo.Text <> 20 And
                   InStr(1, UCase(Me.Tool_Type.Text), "DRILL") = 0) And InStr(1, UCase(Me.Tool_Type.Text), "THREAD") = 0 And
                   InStr(1, UCase(Me.Tool_Type.Text), "FLAT ENDMILL") = 0 Then
                    MsgBox("ENTER CUTTING DIAMETER BEFORE ENTERING CORNER RADIUS VALUE", vbCritical, "ERROR")
                    Me.CorRad.Text = ""
                    Me.Cutting_Dia.Focus()
                    Exit Sub
                ElseIf Me.Cutting_Dia.Text = "" And (Me.Type_SNo.Text = 14 Or Me.Type_SNo.Text = 15 Or InStr(1, UCase(Me.Tool_Type.Text), "DRILL") > 0) Then
                    MsgBox("ENTER CUTTING DIAMETER BEFORE ENTERING LIP ANGLE VALUE", vbCritical, "ERROR")
                    Me.CorRad.Text = ""
                    Me.Cutting_Dia.Focus()
                    Exit Sub
                End If

                '*RADIUS ENTRY NOT TO BE >= 50% OF DIAMETER
                If (Me.Type_SNo.Text = 13 Or Me.Type_SNo.Text = 17 Or
                    InStr(1, UCase(Me.Tool_Type.Text), "CORNER RADIUS") > 0) Then
                    If Me.CorRad.Text <> "." AndAlso (CDbl(Me.CorRad.Text) >= CDbl(Me.Cutting_Dia.Text) / 2) Then
                        MsgBox("CORNER RADIUS VALUE CANNOT BE GREATER THAN OR EQUAL TO " & vbCrLf & "{TOOL DIAMETER / 2} VALUE", vbCritical, "ERROR")
                        Me.CorRad.Text = ""
                        Exit Sub
                    End If
                End If

                '*BORING TOOL CASE
                If Me.Type_SNo.Text = 31 Then
                    If Me.CorRad.Text <> "." AndAlso (CDbl(Me.CorRad.Text) >= CDbl(Me.Cutting_Dia.Text)) Then
                        MsgBox("MINIMUM BORE VALUE CANNOT BE GREATER THAN OR EQUAL TO MAXIMUM BORE VALUE", vbCritical, "ERROR")
                        Me.CorRad.Text = ""
                        Exit Sub
                    End If
                End If

                '*LOLLYPOP TOOL CASE
                '*RADIUS ENTRY NOT TO BE MORE THAN 50% OF DIAMETER
                If Me.Type_SNo.Text = 23 Then
                    If (CDbl(Me.CorRad.Text) > CDbl(Me.Cutting_Dia.Text) / 2) Then
                        MsgBox("CORNER RADIUS VALUE CANNOT BE GREATER THAN " & vbCrLf & "{TOOL DIAMETER / 2} VALUE FOR LOLLYPOP TYPE TOOLS", vbCritical, "ERROR")
                        Me.CorRad.Text = ""
                        Me.Flute_Len.Text = ""
                        Exit Sub
                    End If
                End If

                '*NUMERIC VALIDATION WITH EXCEPTION FOR SINGLE DECIMAL WITHOUT NUMBER
                If Me.Type_SNo.Text <> 18 And Me.Type_SNo.Text <> 19 And Me.Type_SNo.Text <> 20 And Me.Type_SNo.Text <> 36 And Me.Type_SNo.Text <> 37 And
                   InStr(1, UCase(Me.Tool_Type.Text), "THREAD") = 0 Then
                    If IsNumeric(Me.CorRad.Text) = False Then
                        If Mid(Me.CorRad.Text, 1, 1) = "." And (Me.CorRad.Text.Split(".").Length - 1 = 1) Then
                            Exit Sub
                        Else
                            MsgBox("ONLY NUMBER ENTRY PERMITTED", vbCritical, "ERROR")
                            Me.CorRad.Text = ""
                            Exit Sub
                        End If
                    End If
                End If

            End If
        End If

    End Sub

    Private Sub CorRad_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CorRad.SelectedIndexChanged



        '*FEEDING TO Helix_Angle_ThreadType DROP DOWN IN CASE OF THREADING TOOLS
        If MainForm.New_Item_Radio.Checked = True Then
            If Me.Type_SNo.Text <> 18 Or Me.Type_SNo.Text <> 19 Or Me.Type_SNo.Text <> 20 Then
                MySqlConn = New MySqlConnection
                'MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=invtoolsFT;Pwd=vftni_t_sool"
                MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=root;Pwd=root"

                '*LOADING THREAD SPEC DATA INTO COMBO BOX
                Try
                    MySqlConn.Open()

                    '*CASE OF METRIC THREADS
                    If UCase(Me.CorRad.Text) = "METRIC" Then
                        strQuery = "select * from settings_threadspec_metric "
                        SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                        READER = SQLCmd.ExecuteReader
                        Me.Helix_Angle_ThreadSpec.DropDownStyle = ComboBoxStyle.DropDownList
                        Me.Helix_Angle_ThreadSpec.Items.Clear()
                        While READER.Read
                            Dim sSpec = READER.GetString("Spec")
                            Me.Helix_Angle_ThreadSpec.Items.Add(sSpec)
                        End While
                        Me.Helix_Angle_ThreadSpec.Items.Add("")
                        READER.Dispose()
                        Me.Helix_Angle_ThreadSpec.Enabled = True
                    ElseIf UCase(Me.CorRad.Text) = "UNC" Or UCase(Me.CorRad.Text) = "UNF" Or UCase(Me.CorRad.Text) = "UNJF" Then
                        strQuery = "select * from settings_threadspec_inch "
                        SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                        READER = SQLCmd.ExecuteReader
                        Me.Helix_Angle_ThreadSpec.DropDownStyle = ComboBoxStyle.DropDownList
                        Me.Helix_Angle_ThreadSpec.Items.Clear()
                        While READER.Read
                            Dim sSpec = READER.GetString("Spec")
                            Me.Helix_Angle_ThreadSpec.Items.Add(sSpec)
                        End While
                        Me.Helix_Angle_ThreadSpec.Items.Add("")
                        READER.Dispose()
                        Me.Helix_Angle_ThreadSpec.Enabled = True
                    End If

                    'THREAD TOLERANCE FEED
                    If (Me.Type_SNo.Text = 18 Or Me.Type_SNo.Text = 19 Or Me.Type_SNo.Text = 20) Or
                       InStr(1, UCase(Me.Tool_Type.Text), "THREAD") > 0 Then
                        Me.Tool_Spec_Lbl.Visible = True
                        Me.Tool_Spec_Lbl.Text = "Thread Tolerance :"
                        Me.Tool_Spec_Tolerance.Visible = True
                        Me.Tool_Spec_Tolerance.Enabled = True
                        Me.Tool_Spec_Tolerance.DropDownStyle = ComboBoxStyle.DropDownList
                        Me.Tool_Spec_Tolerance.Items.Clear()
                        If UCase(Me.CorRad.Text) = "METRIC" Then
                            strQuery = "select * from settings_threadtolerance_metric "
                            SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                            READER = SQLCmd.ExecuteReader
                            While READER.Read
                                Dim sSpec = READER.GetString("Spec")
                                Me.Tool_Spec_Tolerance.Items.Add(sSpec)
                            End While
                            Me.Tool_Spec_Tolerance.Items.Add("")
                            READER.Dispose()
                            Me.Tool_Spec_Tolerance.Width = Me.ToolLife_Fn.Width
                        ElseIf Mid(Me.CorRad.Text, 1, 2) = "UN" Then 'ALL UN THREADS
                            strQuery = "select * from settings_threadtolerance_inch "
                            SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                            READER = SQLCmd.ExecuteReader
                            While READER.Read
                                Dim sSpec = READER.GetString("Spec")
                                Me.Tool_Spec_Tolerance.Items.Add(sSpec)
                            End While
                            Me.Tool_Spec_Tolerance.Items.Add("")
                            READER.Dispose()
                            Me.Tool_Spec_Tolerance.Width = Me.ToolLife_Fn.Width
                        End If
                    End If

                    If Me.Type_SNo.Text = 19 Or Me.Type_SNo.Text = 20 Then
                        Me.Helix_Angle_ThreadSpec.Focus()
                        Me.CorRad.TabIndex = 0
                    End If

                    MySqlConn.Close()

                Catch ex As Exception
                    MsgBox("FAILURE TO COMMUNICATE !" & vbCrLf & vbCrLf & ex.Message)
                End Try
            End If
        End If

        Spec_Generation()

    End Sub

    Private Sub CorRad_Leave(sender As Object, e As System.EventArgs) Handles CorRad.Leave
        ' Reset the colors and selection of the TextBox after focus is lost.
        'CorRad.ForeColor = Color.Black
        'CorRad.BackColor = Color.White
        'CorRad.Select(0, 0)
        If MainForm.New_Item_Radio.Checked = True Then
            '*DRILL LIP ANGLE ENTRY NOT TO BE LESS THAN 80 DEGREES AND MORE THAN 150 DEGREES 
            If Me.CorRad.Text <> "" Then
                If (Me.Type_SNo.Text = 14 Or Me.Type_SNo.Text = 15 Or InStr(1, UCase(Me.Tool_Type.Text), "DRILL") > 0) Then
                    If (CDbl(Me.CorRad.Text) < 80 Or CDbl(Me.CorRad.Text) > 150) Then
                        MsgBox("DRILL LIP ANGLE VALUE HAS TO BE BETWEEN 80 DEGREES AND 150 DEGREES ONLY", vbCritical, "ERROR")
                        Me.CorRad.Text = ""
                        Me.CorRad.Focus()
                        Exit Sub
                    End If
                End If

                If Me.Type_SNo.Text = 23 Then 'LOLLYPOP TOOL CASE
                    Me.Flute_Len.Enabled = True
                End If
            ElseIf Me.CorRad.Text = "" AndAlso Me.Type_SNo.Text = 22 AndAlso Me.Type_SNo.Text = 23 Then
                Me.Shank_Dia.Text = ""
                Me.Flute_Len.Text = ""
                Me.Neck_Len.Text = ""
                Me.Neck_Dia.Text = ""
            End If
        End If
    End Sub

    Private Sub Shank_Dia_TextChanged(sender As Object, e As EventArgs) Handles Shank_Dia.TextChanged
        '*NUMERIC VALIDATION WITH EXCEPTION FOR SINGLE DECIMAL WITHOUT NUMBER
        If MainForm.New_Item_Radio.Checked = True Then
            If Me.Shank_Dia.Text <> "" Then
                If IsNumeric(Me.Shank_Dia.Text) = False Then
                    If Mid(Me.Shank_Dia.Text, 1, 1) = "." And (Me.Shank_Dia.Text.Split(".").Length - 1 = 1) Then
                        Exit Sub
                    Else
                        MsgBox("ONLY NUMBER ENTRY PERMITTED", vbCritical, "ERROR")
                        Me.Shank_Dia.Text = ""
                        Exit Sub
                    End If
                End If
            End If
        End If

        Spec_Generation()

    End Sub

    Private Sub Shank_Dia_Leave(sender As Object, e As System.EventArgs) Handles Shank_Dia.Leave

        If MainForm.New_Item_Radio.Checked = True Then
            If Me.Shank_Dia.Text <> "" Then

                '*CASE OF T-SLOT CUTTER
                If (Me.Type_SNo.Text = 22 Or InStr(1, Me.Tool_Type.Text, "T-SLOT") > 0) AndAlso
                   Me.Neck_Type.Text = "No Neck" Then
                    If UCase(Me.Tool_Spec_Tolerance.Text) = "BOTTOM & TOP" Or UCase(Me.Tool_Spec_Tolerance.Text) = "BOTTOM" Or UCase(Me.Tool_Spec_Tolerance.Text) = "TOP" Then
                        If UCase(Me.Units.Text) = "METRIC" AndAlso
                           CDbl(Me.Shank_Dia.Text) >= (((CDbl(Me.Cutting_Dia.Text) - (CDbl(Me.CorRad.Text) * 2))) - 0.2) Then
                            MsgBox("SHANK DIAMETER HAS TO BE LESS THAN THE " & vbCrLf &
                                   "{CUTTING DIAMETER - (CORNER RADIUS * 2)} - CLEARANCE" & vbCrLf &
                                   "IN CASE OF T-SLOT TOOLS WITH CORNER RADIUS AND WITH NO NECK CONDITION" & vbCrLf & vbCrLf &
                                   "IN THE PRESENT CASE IT CAN BE MAXIMUM OF " & ((CDbl(Me.Cutting_Dia.Text) - (CDbl(Me.CorRad.Text) * 2))) - 0.2 & "mm", vbCritical, "SHANK DIA ERROR")
                            Me.Shank_Dia.Text = ""
                            Me.Shank_Dia.Focus()
                        ElseIf UCase(Me.Units.Text) = "INCH" AndAlso
                               CDbl(Me.Shank_Dia.Text) >= (((CDbl(Me.Cutting_Dia.Text) - (CDbl(Me.CorRad.Text) * 2))) - 0.08) Then
                            MsgBox("SHANK DIAMETER HAS TO BE LESS THAN THE " & vbCrLf &
                                   "{CUTTING DIAMETER - (CORNER RADIUS * 2)} - CLEARANCE" & vbCrLf &
                                   "IN CASE OF T-SLOT TOOLS WITH CORNER RADIUS AND WITH NO NECK CONDITION" & vbCrLf & vbCrLf &
                                   "IN THE PRESENT CASE IT CAN BE MAXIMUM OF " & ((CDbl(Me.Cutting_Dia.Text) - (CDbl(Me.CorRad.Text) * 2))) - 0.08 & " INCH", vbCritical, "SHANK DIA ERROR")
                            Me.Shank_Dia.Text = ""
                            Me.Shank_Dia.Focus()
                        End If
                    ElseIf (UCase(Me.Tool_Spec_Tolerance.Text) = "NO RADIUS") Then
                        If UCase(Me.Units.Text) = "METRIC" AndAlso
                           CDbl(Me.Shank_Dia.Text) >= (((CDbl(Me.Cutting_Dia.Text))) - 0.2) Then
                            MsgBox("SHANK DIAMETER HAS TO BE LESS THAN {CUTTING DIAMETER - CLEARANCE} IN CASE OF T-SLOT TOOLS WITH NO CORNER RADIUS AND NO NECK CONDITION" & vbCrLf & vbCrLf &
                                   "IN THE PRESENT CASE IT CAN BE MAXIMUM OF " & CDbl(Me.Cutting_Dia.Text) - 0.2 & "mm", vbCritical, "SHANK DIA ERROR")
                            Me.Shank_Dia.Text = ""
                            Me.Shank_Dia.Focus()
                        ElseIf UCase(Me.Units.Text) = "INCH" AndAlso
                               CDbl(Me.Shank_Dia.Text) >= ((CDbl(Me.Cutting_Dia.Text) - (CDbl(Me.CorRad.Text)))) - 0.08 Then
                            MsgBox("SHANK DIAMETER HAS TO BE LESS THAN {CUTTING DIAMETER - CLEARANCE} IN CASE OF T-SLOT TOOLS WITH NO CORNER RADIUS AND NO NECK CONDITION" & vbCrLf & vbCrLf &
                                   "IN THE PRESENT CASE IT CAN BE MAXIMUM OF " & CDbl(Me.Cutting_Dia.Text) - 0.08 & " INCH", vbCritical, "SHANK DIA ERROR")
                            Me.Shank_Dia.Text = ""
                            Me.Shank_Dia.Focus()
                        End If
                    End If
                End If

                '*CASE OF LOLLYPOP CUTTER -FACTOR OF 0.577322835 : CONSIDERED ANGLE OF 65 DEGREES MINIMUM ON ONE SIDE
                '*FORMULA USED OBTAIN THE FACTOR IS R(1 - COS (ANGLE*2) / 2))
                If Me.Type_SNo.Text = 23 AndAlso Me.Neck_Type.Text = "No Neck" Then
                    If UCase(Me.Units.Text) = "METRIC" AndAlso
                           CDbl(Me.Shank_Dia.Text) >= (CDbl(Me.Cutting_Dia.Text) - (((CDbl(Me.CorRad.Text) * 0.577322835 * 2))) - 0.2) Then
                        MsgBox("SHANK DIAMETER HAS TO BE LESS THAN THE CUTTING DIAMETER  " & vbCrLf &
                                   "IN CASE OF LOLLYPOP TOOLS WITH NO NECK CONDITION" & vbCrLf & vbCrLf &
                                   "IN THE PRESENT CASE IT CAN BE MAXIMUM OF " & Math.Round((CDbl(Me.Cutting_Dia.Text) - (((CDbl(Me.CorRad.Text) * 0.577322835 * 2))) - 0.2), 2, MidpointRounding.AwayFromZero) & "mm", vbCritical, "SHANK DIA ERROR")
                        Me.Shank_Dia.Text = ""
                        Me.Shank_Dia.Focus()
                    ElseIf UCase(Me.Units.Text) = "INCH" AndAlso
                               CDbl(Me.Shank_Dia.Text) >= (CDbl(Me.Cutting_Dia.Text) - (((CDbl(Me.CorRad.Text) * 0.577322835 * 2))) - 0.08) Then
                        MsgBox("SHANK DIAMETER HAS TO BE LESS THAN THE " & vbCrLf &
                                       "{CUTTING DIAMETER - (CORNER RADIUS * 2)} - CLEARANCE" & vbCrLf &
                                       "IN CASE OF LOLLYPOP TOOLS WITH NO NECK CONDITION" & vbCrLf & vbCrLf &
                                       "IN THE PRESENT CASE IT CAN BE MAXIMUM OF " & Math.Round((CDbl(Me.Cutting_Dia.Text) - (((CDbl(Me.CorRad.Text) * 0.577322835 * 2))) - 0.08), 3, MidpointRounding.AwayFromZero) & " INCH", vbCritical, "SHANK DIA ERROR")
                        Me.Shank_Dia.Text = ""
                        Me.Shank_Dia.Focus()
                    End If
                End If

                '*CASE OF DOVETAIL CUTTER - ONLY LOGIC OF SHANK DIAMETER TO BE LESS THAN CUTTING DIAMETER APPLIED
                If Me.Type_SNo.Text = 24 AndAlso Me.Neck_Type.Text = "No Neck" Then
                    If UCase(Me.Units.Text) = "METRIC" AndAlso
                           CDbl(Me.Shank_Dia.Text) >= (CDbl(Me.Cutting_Dia.Text) - 0.2) Then
                        MsgBox("SHANK DIAMETER HAS TO BE LESS THAN THE CUTTING DIAMETER  " & vbCrLf &
                                   "IN CASE OF DOVETAIL TOOLS WITH NO NECK CONDITION" & vbCrLf & vbCrLf &
                                   "IN THE PRESENT CASE IT CAN BE MAXIMUM OF " & (CDbl(Me.Cutting_Dia.Text) - 0.2) & "mm", vbCritical, "SHANK DIA ERROR")
                        Me.Shank_Dia.Text = ""
                        Me.Shank_Dia.Focus()
                    ElseIf UCase(Me.Units.Text) = "INCH" AndAlso
                               CDbl(Me.Shank_Dia.Text) >= (CDbl(Me.Cutting_Dia.Text) - 0.08) Then
                        MsgBox("SHANK DIAMETER HAS TO BE LESS THAN THE " & vbCrLf &
                                       "{CUTTING DIAMETER - (CORNER RADIUS * 2)} - CLEARANCE" & vbCrLf &
                                       "IN CASE OF DOVETAIL TOOLS WITH NO NECK CONDITION" & vbCrLf & vbCrLf &
                                       "IN THE PRESENT CASE IT CAN BE MAXIMUM OF " & (CDbl(Me.Cutting_Dia.Text) - 0.08) & " INCH", vbCritical, "SHANK DIA ERROR")
                        Me.Shank_Dia.Text = ""
                        Me.Shank_Dia.Focus()
                    End If
                End If

                '*CASE OF SHELL MILL
                If Me.Type_SNo.Text = 27 Then
                    If CDbl(Me.Cutting_Dia.Text) <= CDbl(Me.Shank_Dia.Text) Then
                        MsgBox("LOCATING BORE DIAMETER CANNOT BE GREATER THAN OR EQUAL TO THE DIAMETER OF THE CUTTER !", vbCritical, "BORE DIA ERROR")
                        Me.Shank_Dia.Text = ""
                        Me.Shank_Dia.Focus()
                        Exit Sub
                    End If
                End If

                '*CASE OF NECK TYPE BEING TAPER NECK OR LARGER THAN DIAMETER
                If ((Me.Type_SNo.Text >= 11 And Me.Type_SNo.Text <= 18) Or
                   (Me.Type_SNo.Text >= 21 And Me.Type_SNo.Text <= 26) Or
                   Me.Type_SNo.Text = 28 Or Me.Type_SNo.Text = 30 Or Me.Type_SNo.Text = 35) AndAlso
                   Me.Shank_Dia.Text <> "" Then
                    If CDbl(Me.Shank_Dia.Text) < CDbl(Me.Cutting_Dia.Text) And Me.Neck_Type.Text = "Relieved Neck" Then
                        If MsgBox("SHANK DIAMETER IS LESS THAN CUTTING DIAMETER !" & vbCrLf & vbCrLf &
                                  "CLICK " & """Yes""" & " TO CONTINUE WITH PRESENT VALUE" & vbCrLf & vbCrLf &
                                  "ELSE, CLICK " & """No""" & "TO RE-ENTER THE SHANK DIAMETER VALUE", vbQuestion + vbYesNo, "QUERY") = vbNo Then
                            Me.Shank_Dia.Text = ""
                            Me.Shank_Dia.Focus()
                        End If
                    ElseIf CDbl(Me.Shank_Dia.Text) <= CDbl(Me.Cutting_Dia.Text) And Me.Neck_Type.Text = "Taper Neck" Then
                        MsgBox("SHANK DIAMETER HAS TO BE GREATER THAN CUTTING DIAMETER WHEN THE NECK TYPE IS " & """Taper Neck""", vbCritical, "ERROR")
                        Me.Shank_Dia.Text = ""
                        Me.Shank_Dia.Focus()
                    ElseIf CDbl(Me.Shank_Dia.Text) <> CDbl(Me.Cutting_Dia.Text) And Me.Neck_Type.Text = "No Neck" Then
                        MsgBox("SHANK DIAMETER HAS TO BE SAME AS CUTTING DIAMETER WHEN THE NECK TYPE IS " & """No Neck""", vbCritical, "ERROR")
                        Me.Shank_Dia.Text = Me.Cutting_Dia.Text
                    ElseIf CDbl(Me.Shank_Dia.Text) <= CDbl(Me.Cutting_Dia.Text) And Me.Neck_Type.Text = "Larger than Cutting Ø" Then
                        MsgBox("SHANK DIAMETER HAS TO BE GREATER THAN CUTTING DIAMETER WHEN THE NECK TYPE IS " & """Larger than Cutting Ø""", vbCritical, "ERROR")
                        Me.Shank_Dia.Text = ""
                        Me.Shank_Dia.Focus()
                    End If
                End If

            End If
        End If

    End Sub

    Private Sub NoOf_Flutes_TextChanged(sender As Object, e As EventArgs) Handles NoOf_Flutes.TextChanged



        '*NUMERIC VALIDATION FOR WHOLE NUMBER
        If MainForm.New_Item_Radio.Checked = True And Me.NoOf_Flutes.Text <> "" Then
            If IsNumeric(Me.NoOf_Flutes.Text) = False Then
                MsgBox("ONLY NUMBER ENTRY PERMITTED", vbCritical, "ERROR")
                Me.NoOf_Flutes.Text = ""
            End If

            If InStr(1, Me.NoOf_Flutes.Text, ".") > 0 Then
                MsgBox("ONLY WHOLE NUMBER ENTRY PERMITTED", vbCritical, "ERROR")
                Me.NoOf_Flutes.Text = ""
            End If
        End If

        Spec_Generation()

    End Sub

    Private Sub Flute_Len_TextChanged(sender As Object, e As EventArgs) Handles Flute_Len.TextChanged



        If MainForm.New_Item_Radio.Checked = True Then

            If (Me.Type_SNo.Text = 22 Or InStr(1, UCase(Me.Tool_Type.Text), "T-SLOT") > 0) AndAlso
                Me.Flute_Len.Text <> "" AndAlso Me.Tool_Spec_Tolerance.Text = "" Then 'T-SLOT & LOLLYPOP TOOL CASE
                MsgBox("RADIUS SIDE FOR T-SLOT TOOL HAS TO BE SELECTED BEFORE ENTERING THE FLUTE LENGTH FOR THE TOOL", vbCritical, "ERROR")
                Me.Flute_Len.Text = ""
                Me.Tool_Spec_Tolerance.Focus()
                Exit Sub
            End If

            '*NUMERIC VALIDATION WITH EXCEPTION FOR SINGLE DECIMAL WITHOUT NUMBER
            If Me.Flute_Len.Text <> "" Then
                If IsNumeric(Me.Flute_Len.Text) = False Then
                    If Mid(Me.Flute_Len.Text, 1, 1) = "." And (Me.Flute_Len.Text.Split(".").Length - 1 = 1) Then
                        Exit Sub
                    Else
                        MsgBox("ONLY NUMBER ENTRY PERMITTED", vbCritical, "ERROR")
                        Me.Flute_Len.Text = ""
                        Exit Sub
                    End If
                End If
            End If

            '*VALIDATION ENABLING : NECK TYPE
            If Me.Neck_Type.Visible = True AndAlso Me.Flute_Len.Text <> "" AndAlso Me.Flute_Len.Text <> 0 Then
                Me.Neck_Type.Enabled = True
                Me.Neck_Type.Text = ""
            ElseIf Me.Neck_Type.Visible = True AndAlso (Me.Flute_Len.Text = "" OrElse Me.Flute_Len.Text = 0) Then
                Me.Neck_Type.Enabled = False
                Me.Neck_Type.Text = ""
                Me.Total_Length.Enabled = False
                Me.Total_Length.Text = ""
            End If
        End If

        Spec_Generation()

    End Sub

    Private Sub Flute_Len_Leave(sender As Object, e As System.EventArgs) Handles Flute_Len.Leave
        If MainForm.New_Item_Radio.Checked = True Then
            If Me.Flute_Len.Text <> "" Then
                '*CASE OF T-SLOT CUTTER
                If (Me.Type_SNo.Text = 22 Or InStr(1, Me.Tool_Type.Text, "T-SLOT") > 0) Then
                    If UCase(Me.Tool_Spec_Tolerance.Text) = "BOTTOM & TOP" Then
                        If UCase(Me.Units.Text) = "METRIC" AndAlso
                           CDbl(Me.Flute_Len.Text) < (CDbl(Me.CorRad.Text) * 2) Then
                            MsgBox("FLUTE LENGTH HAS TO BE EQUAL TO OR GREATER THAN {CORNER RADIUS * 2} IN CASE OF T-SLOT TOOLS WITH CORNER RADIUS ON BOTH BOTTOM AND TOP SIDE" & vbCrLf & vbCrLf &
                                   "IN THE PRESENT CASE IT HAS TO BE MINIMUM OF " & (CDbl(Me.CorRad.Text) * 2) & "mm", vbCritical, "FLUTE LENGTH ERROR")
                            Me.Flute_Len.Text = ""
                            Me.Flute_Len.Focus()
                            Exit Sub
                        ElseIf UCase(Me.Units.Text) = "INCH" AndAlso
                           CDbl(Me.Flute_Len.Text) <= (CDbl(Me.CorRad.Text) * 2) Then
                            MsgBox("FLUTE LENGTH HAS TO BE EQUAL TO OR GREATER THAN {CORNER RADIUS * 2} IN CASE OF T-SLOT TOOLS WITH CORNER RADIUS ON BOTH BOTTOM AND TOP SIDE" & vbCrLf & vbCrLf &
                                   "IN THE PRESENT CASE IT HAS TO BE MINIMUM OF " & (CDbl(Me.CorRad.Text) * 2) & "mm", vbCritical, "FLUTE LENGTH ERROR")
                            Me.Flute_Len.Text = ""
                            Me.Flute_Len.Focus()
                            Exit Sub
                        End If

                    ElseIf (UCase(Me.Tool_Spec_Tolerance.Text) = "BOTTOM" Or UCase(Me.Tool_Spec_Tolerance.Text) = "TOP") Then
                        If UCase(Me.Units.Text) = "METRIC" AndAlso
                           CDbl(Me.Flute_Len.Text) < (CDbl(Me.CorRad.Text)) Then
                            MsgBox("FLUTE LENGTH CANNOT BE LESS THAN {CORNER RADIUS} FOR THE TOOL IN CASE OF T-SLOT TOOLS WITH CORNER RADIUS ON EITHER BOTTOM OR TOP SIDE" & vbCrLf & vbCrLf &
                                   "IN THE PRESENT CASE IT HAS TO BE MINIMUM OF " & (CDbl(Me.CorRad.Text)) & "mm", vbCritical, "FLUTE LENGTH ERROR")
                            Me.Flute_Len.Text = ""
                            Me.Flute_Len.Focus()
                            Exit Sub
                        ElseIf UCase(Me.Units.Text) = "INCH" AndAlso
                           CDbl(Me.Flute_Len.Text) < (CDbl(Me.CorRad.Text)) Then
                            MsgBox("FLUTE LENGTH CANNOT BE LESS THAN {CORNER RADIUS} FOR THE TOOL IN CASE OF T-SLOT TOOLS WITH CORNER RADIUS ON EITHER BOTTOM OR TOP SIDE" & vbCrLf & vbCrLf &
                                   "IN THE PRESENT CASE IT HAS TO BE MINIMUM OF " & (CDbl(Me.CorRad.Text)) & "mm", vbCritical, "FLUTE LENGTH ERROR")
                            Me.Flute_Len.Text = ""
                            Me.Flute_Len.Focus()
                            Exit Sub
                        End If
                    End If
                End If

                '*CASE OF LOLLYPOP CUTTER -FACTOR OF 0.906299213 CONSIDERED ANGLE OF 65 DEGREES MINIMUM ON TOP SIDE
                '*FORMULA USED OBTAIN THE FACTOR IS 2R(SIN (Angle / 2))
                If Me.Type_SNo.Text = 23 Then
                    '*LESS DIA THAN REQUIRED
                    If UCase(Me.Units.Text) = "METRIC" AndAlso
                       CDbl(Me.Flute_Len.Text) < (CDbl(Me.CorRad.Text) + ((CDbl(Me.CorRad.Text) * 0.906299213))) Then
                        MsgBox("FLUTE LENGTH IS NOT ADEQUATE FOR THE LOLLYPOP TOOL WITH GIVEN CUTTING DIAMETER AND CORNER RADIUS" & vbCrLf &
                               "IN THE PRESENT CASE IT HAS TO BE MINIMUM OF " & Math.Round((CDbl(Me.CorRad.Text) + ((CDbl(Me.CorRad.Text) * 0.906299213))), 2, MidpointRounding.AwayFromZero) & "mm", vbCritical, "FLUTE LENGTH ERROR")
                        Me.Flute_Len.Text = ""
                        Me.Flute_Len.Focus()
                        Exit Sub
                    ElseIf UCase(Me.Units.Text) = "INCH" AndAlso
                           CDbl(Me.Flute_Len.Text) < (CDbl(Me.CorRad.Text) + ((CDbl(Me.CorRad.Text) * 0.906299213))) Then
                        MsgBox("FLUTE LENGTH IS NOT ADEQUATE FOR THE LOLLYPOP TOOL WITH GIVEN CUTTING DIAMETER AND CORNER RADIUS" & vbCrLf &
                               "IN THE PRESENT CASE IT HAS TO BE MINIMUM OF " & Math.Round((CDbl(Me.CorRad.Text) + ((CDbl(Me.CorRad.Text) * 0.906299213))), 3, MidpointRounding.AwayFromZero) & " INCH", vbCritical, "FLUTE LENGTH ERROR")
                        Me.Flute_Len.Text = ""
                        Me.Flute_Len.Focus()
                        Exit Sub
                    End If

                    '*EXCESS DIA THAN PERMITTED
                    If UCase(Me.Units.Text) = "METRIC" AndAlso
                           CDbl(Me.Flute_Len.Text) > (CDbl(Me.CorRad.Text) + ((CDbl(Me.CorRad.Text) * 0.98))) Then
                        MsgBox("FLUTE LENGTH IS MORE THAN PERMITTED FOR THE LOLLYPOP TOOL WITH GIVEN CUTTING DIAMETER AND CORNER RADIUS" & vbCrLf &
                               "IN THE PRESENT CASE IT CAN BE TO A MAXIMUM OF " & Math.Round((CDbl(Me.CorRad.Text) + ((CDbl(Me.CorRad.Text) * 0.98))), 2, MidpointRounding.AwayFromZero) & "mm", vbCritical, "FLUTE LENGTH ERROR")
                        Me.Flute_Len.Text = ""
                        Me.Flute_Len.Focus()
                        Exit Sub
                    ElseIf UCase(Me.Units.Text) = "INCH" AndAlso
                          CDbl(Me.Flute_Len.Text) > (CDbl(Me.CorRad.Text) + ((CDbl(Me.CorRad.Text) * 0.98))) Then
                        MsgBox("FLUTE LENGTH IS MORE THAN PERMITTED FOR THE LOLLYPOP TOOL WITH GIVEN CUTTING DIAMETER AND CORNER RADIUS" & vbCrLf &
                               "IN THE PRESENT CASE IT CAN BE TO A MAXIMUM OF " & Math.Round((CDbl(Me.CorRad.Text) + ((CDbl(Me.CorRad.Text) * 0.98))), 3, MidpointRounding.AwayFromZero) & " INCH", vbCritical, "FLUTE LENGTH ERROR")
                        Me.Flute_Len.Text = ""
                        Me.Flute_Len.Focus()
                        Exit Sub
                    End If
                End If

                '*CASE OF DOVETAIL CUTTER - BUILD LOGIC IF REQUIRED AT A LATER STAGE
                If Me.Type_SNo.Text = 24 Then

                End If

            End If
        End If
    End Sub

    Private Sub Neck_Type_GotFocus(sender As Object, e As EventArgs) Handles Neck_Type.GotFocus
        If MainForm.New_Item_Radio.Checked = True Then
            If Me.Type_SNo.Text = 19 Or Me.Type_SNo.Text = 20 Then
                Me.Neck_Type.Text = "Relieved Neck"
                'ElseIf Me.Type_SNo.Text = 21 Or Me.Type_SNo.Text = 22 Or Me.Type_SNo.Text = 23 Then
                '   Me.Neck_Type.Text = "No Neck"
            End If
        End If

    End Sub

    Private Sub Neck_Type_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Neck_Type.SelectedIndexChanged

        Spec_Generation()

        If MainForm.New_Item_Radio.Checked = True Then
            Me.Shank_Dia.Text = ""
            Me.Neck_Dia.Text = ""
            Me.Neck_Len.Text = ""

            If Me.Flute_Len.Text = "" And Me.Neck_Type.Text <> "" And
               ((Me.Type_SNo.Text >= 11 And Me.Type_SNo.Text <= 20) Or
               (Me.Type_SNo.Text >= 22 And Me.Type_SNo.Text <= 26) Or
               Me.Type_SNo.Text = 35) Then
                MsgBox("FLUTE LENGTH HAS TO BE ENTERED BEFORE SELECTING NECK TYPE", vbCritical, "ERROR")
                Me.Neck_Type.Text = ""
                Me.Flute_Len.Focus()
                Exit Sub
            End If

            If Me.Neck_Type.Text <> "No Neck" And Me.Neck_Type.Text <> "" Then
                Me.Neck_Len.Visible = True
                Me.Neck_Len.Enabled = True
                Me.Neck_Len_Lbl.Visible = True
                Me.Neck_Len.Text = ""
                Me.Neck_Dia.Text = ""
                Me.Total_Length.Text = ""

                Me.Neck_Dia.Visible = True
                Me.Neck_Dia_Lbl.Visible = True
                If Me.Neck_Type.Text = "Taper Neck" Then
                    Me.Neck_Dia_Lbl.Text = "Neck Taper Angle :"
                    Me.Shank_Dia.Focus()
                Else
                    Me.Neck_Dia_Lbl.Text = "Neck Ø :"
                    Me.Shank_Dia.Focus()
                    If Me.Neck_Type.Text = "No Neck" Then
                        Me.Shank_Dia.Text = Me.Cutting_Dia.Text
                        Me.NoOf_Flutes.Focus()
                    End If
                End If

                Me.Total_Length.Visible = True
                Me.Total_Length.Enabled = False
                Me.Total_Length.Text = ""
                Me.Total_Length_Lbl.Visible = True
            Else
                Me.Neck_Len.Visible = False
                Me.Neck_Len.Enabled = False
                Me.Neck_Len.Text = ""
                Me.Neck_Len_Lbl.Visible = False

                Me.Neck_Dia.Visible = False
                Me.Neck_Dia.Enabled = False
                Me.Neck_Dia.Text = ""
                Me.Neck_Dia_Lbl.Visible = False

                Me.Total_Length.Visible = True
                If Me.Neck_Type.Text <> "" Then
                    Me.Total_Length.Enabled = True
                End If
                Me.Total_Length.Text = ""
                Me.Total_Length_Lbl.Visible = True
            End If

            If Me.Type_SNo.Text = 21 Then 'CHAMFER TOOL DEFAULT SETTING
                If Me.Neck_Type.Text <> "No Neck" Then
                    MsgBox("NECK TYPE HAS TO BE SET ONLY AS " & """No Neck""" & " IN CASE OF SOLID CHAMFER TOOL", vbCritical, "ERROR")
                    Me.Neck_Type.Text = "No Neck"
                    Me.Shank_Dia.Text = Me.Cutting_Dia.Text
                    Me.NoOf_Flutes.Focus()
                End If
            End If

            If Me.Type_SNo.Text = 22 Or Me.Type_SNo.Text = 23 Or Me.Type_SNo.Text = 24 Then 'ENABLE IN CASE OF SOLID T-SLOT - LOLLYPOP AND DOVETAIL
                If Me.Neck_Type.Text <> "" Then
                    Me.NoOf_Flutes.TabIndex = 102
                    Me.Flute_Len.TabIndex = 103
                    Me.Neck_Type.TabIndex = 104

                    Me.Shank_Dia.Text = ""
                    Me.Shank_Dia.Enabled = True
                    Me.Shank_Dia.Focus()
                Else
                    Me.Shank_Dia.Text = ""
                    'Me.Shank_Dia.Enabled = False
                End If
            End If
        End If

    End Sub

    Private Sub Neck_Len_TextChanged(sender As Object, e As EventArgs) Handles Neck_Len.TextChanged
        '*NUMERIC VALIDATION WITH EXCEPTION FOR SINGLE DECIMAL WITHOUT NUMBER
        If MainForm.New_Item_Radio.Checked = True Then
            If Me.Neck_Len.Text <> "" Then
                If IsNumeric(Me.Neck_Len.Text) = False Then
                    If Mid(Me.Neck_Len.Text, 1, 1) = "." And (Me.Neck_Len.Text.Split(".").Length - 1 = 1) Then
                        Exit Sub
                    Else
                        MsgBox("ONLY NUMBER ENTRY PERMITTED", vbCritical, "ERROR")
                        Me.Neck_Len.Text = ""
                        Exit Sub
                    End If
                End If
            End If

            '*VALIDATION ENABLING
            If Me.Neck_Len.Text <> "" Then
                If Me.Type_SNo.Text <> 37 AndAlso Me.Neck_Len.Text <> 0 Then
                    If Me.Total_Length.Visible = True Then
                        Me.Total_Length.Enabled = True
                        Me.Total_Length.Text = ""
                        Me.Neck_Dia.Enabled = True
                        Me.Neck_Dia.Text = ""
                    End If
                End If
            Else
                If Me.Total_Length.Visible = True Then
                    Me.Total_Length.Enabled = False
                    Me.Total_Length.Text = ""
                    Me.Neck_Dia.Enabled = False
                    Me.Neck_Dia.Text = ""
                End If
            End If
        End If
        'End If

        Spec_Generation()

    End Sub

    Private Sub Neck_Len_Leave(sender As Object, e As System.EventArgs) Handles Neck_Len.Leave

        If MainForm.New_Item_Radio.Checked = True Then
            '*COMPARISON WITH FLUTE LENGTH
            If Me.Neck_Len.Text <> "" And Me.Flute_Len.Text <> "" And Me.Neck_Type.Text <> "No Neck" And Me.Type_SNo.Text <> 37 Then
                If CDbl(Me.Neck_Len.Text) <= CDbl(Me.Flute_Len.Text) Then
                    MsgBox("NECK LENGTH CANNOT BE SAME OR LESS THAN FLUTE LENGTH FOR THE TOOL", vbCritical, "LENGTH ERROR")
                    Me.Neck_Len.Text = ""
                    Me.Neck_Len.Focus()
                    Exit Sub
                End If
            End If
        End If

    End Sub

    Private Sub Neck_Dia_TextChanged(sender As Object, e As EventArgs) Handles Neck_Dia.TextChanged
        '*NUMERIC VALIDATION WITH EXCEPTION FOR SINGLE DECIMAL WITHOUT NUMBER
        If MainForm.New_Item_Radio.Checked = True Then
            If Me.Neck_Dia.Text <> "" Then
                If IsNumeric(Me.Neck_Dia.Text) = False Then
                    If Mid(Me.Neck_Dia.Text, 1, 1) = "." And (Me.Neck_Dia.Text.Split(".").Length - 1 = 1) Then
                        Exit Sub
                    Else
                        MsgBox("ONLY NUMBER ENTRY PERMITTED", vbCritical, "ERROR")
                        Me.Neck_Dia.Text = ""
                        Exit Sub
                    End If
                End If
            End If

        End If

        Spec_Generation()

    End Sub

    Private Sub Neck_Dia_Leave(sender As Object, e As System.EventArgs) Handles Neck_Dia.Leave

        If MainForm.New_Item_Radio.Checked = True Then
            '*COMPARISON WITH CUTTING DIAMETER
            If Me.Neck_Dia.Text <> "" And Me.Cutting_Dia.Text <> "" Then

                If CDbl(Me.Neck_Dia.Text) >= CDbl(Me.Cutting_Dia.Text) AndAlso Me.Neck_Type.Text = "Relieved Neck" AndAlso
                   (Me.Type_SNo.Text <> 22 And Me.Type_SNo.Text <> 23 And Me.Type_SNo.Text <> 24) Then
                    MsgBox("NECK DIAMETER HAS TO BE LESS THAN CUTTING DIAMETER AS THE NECK TYPE SELECTED IS " & Me.Neck_Type.Text & " !", vbCritical, "NECK DIA ERROR")
                    Me.Neck_Dia.Text = ""
                    Me.Neck_Dia.Focus()
                    Exit Sub
                ElseIf CDbl(Me.Neck_Dia.Text) <= CDbl(Me.Cutting_Dia.Text) And Me.Neck_Type.Text = "Larger than Cutting Ø" Then
                    MsgBox("NECK DIAMETER HAS TO BE MORE THAN THAN CUTTING DIAMETER AS THE NECK TYPE SELECTED IS " & Me.Neck_Type.Text & " !", vbCritical, "NECK DIA ERROR")
                    Me.Neck_Dia.Text = ""
                    Me.Neck_Dia.Focus()
                    Exit Sub
                End If

                '*CASE OF T-SLOT CUTTER
                If (Me.Type_SNo.Text = 22 Or InStr(1, Me.Tool_Type.Text, "T-SLOT") > 0) AndAlso
                   Me.Neck_Type.Text <> "No Neck" Then
                    If UCase(Me.Tool_Spec_Tolerance.Text) = "BOTTOM & TOP" Or UCase(Me.Tool_Spec_Tolerance.Text) = "BOTTOM" Or UCase(Me.Tool_Spec_Tolerance.Text) = "TOP" Then
                        If UCase(Me.Units.Text) = "METRIC" AndAlso
                           CDbl(Me.Neck_Dia.Text) >= (((CDbl(Me.Cutting_Dia.Text) - (CDbl(Me.CorRad.Text) * 2))) - 0.2) Then
                            MsgBox("NECK DIAMETER HAS TO BE LESS THAN THE " & vbCrLf &
                                   "{CUTTING DIAMETER - (CORNER RADIUS * 2)} - CLEARANCE" & vbCrLf &
                                   "IN CASE OF T-SLOT TOOLS WITH CORNER RADIUS ON ANY SIDE WITH NO NECK CONDITION" & vbCrLf & vbCrLf &
                                   "IN THE PRESENT CASE IT CAN BE MAXIMUM OF " & ((CDbl(Me.Cutting_Dia.Text) - (CDbl(Me.CorRad.Text) * 2))) - 0.2 & "mm", vbCritical, "NECK DIA ERROR")
                            Me.Neck_Dia.Text = ""
                            Me.Neck_Dia.Focus()
                            Exit Sub
                        ElseIf UCase(Me.Units.Text) = "INCH" AndAlso
                               CDbl(Me.Neck_Dia.Text) >= (((CDbl(Me.Cutting_Dia.Text) - (CDbl(Me.CorRad.Text) * 2))) - 0.08) Then
                            MsgBox("NECK DIAMETER HAS TO BE LESS THAN THE " & vbCrLf &
                                   "{CUTTING DIAMETER - (CORNER RADIUS * 2)} - CLEARANCE" & vbCrLf &
                                   "IN CASE OF T-SLOT TOOLS WITH CORNER RADIUS ON ANY SIDE WITH NO NECK CONDITION" & vbCrLf & vbCrLf &
                                   "IN THE PRESENT CASE IT CAN BE MAXIMUM OF " & ((CDbl(Me.Cutting_Dia.Text) - (CDbl(Me.CorRad.Text) * 2))) - 0.08 & " INCH", vbCritical, "NECK DIA ERROR")
                            Me.Neck_Dia.Text = ""
                            Me.Neck_Dia.Focus()
                            Exit Sub
                        End If

                    ElseIf (UCase(Me.Tool_Spec_Tolerance.Text) = "NONE") Then
                        If UCase(Me.Units.Text) = "METRIC" AndAlso
                           CDbl(Me.Neck_Dia.Text) >= (((CDbl(Me.Cutting_Dia.Text))) - 0.2) Then
                            MsgBox("NECK DIAMETER HAS TO BE LESS THAN {CUTTING DIAMETER - CLEARANCE} IN CASE OF T-SLOT TOOLS WITH NO CORNER RADIUS AND NO NECK CONDITION" & vbCrLf & vbCrLf &
                                   "IN THE PRESENT CASE IT CAN BE MAXIMUM OF " & CDbl(Me.Cutting_Dia.Text) - 0.2 & "mm", vbCritical, "NECK DIA ERROR")
                            Me.Neck_Dia.Text = ""
                            Me.Neck_Dia.Focus()
                            Exit Sub
                        ElseIf UCase(Me.Units.Text) = "INCH" AndAlso
                               CDbl(Me.Neck_Dia.Text) >= ((CDbl(Me.Cutting_Dia.Text) - (CDbl(Me.CorRad.Text)))) - 0.08 Then
                            MsgBox("NECK DIAMETER HAS TO BE LESS THAN {CUTTING DIAMETER - CLEARANCE} IN CASE OF T-SLOT TOOLS WITH NO CORNER RADIUS AND NO NECK CONDITION" & vbCrLf & vbCrLf &
                                   "IN THE PRESENT CASE IT CAN BE MAXIMUM OF " & CDbl(Me.Cutting_Dia.Text) - 0.08 & " INCH", vbCritical, "NECK DIA ERROR")
                            Me.Neck_Dia.Text = ""
                            Me.Neck_Dia.Focus()
                            Exit Sub
                        End If
                    End If
                End If

                '*CASE OF LOLLYPOP CUTTER -FACTOR OF 0.577322835 : CONSIDERED ANGLE OF 65 DEGREES MINIMUM ON ONE SIDE
                '*FORMULA USED OBTAIN THE FACTOR IS R(1 - COS (ANGLE*2) / 2))
                If Me.Type_SNo.Text = 23 AndAlso Me.Neck_Type.Text <> "No Neck" Then
                    If UCase(Me.Units.Text) = "METRIC" AndAlso
                           CDbl(Me.Neck_Dia.Text) >= (CDbl(Me.Cutting_Dia.Text) - (((CDbl(Me.CorRad.Text) * 0.577322835 * 2))) - 0.2) Then
                        'MsgBox("NECK DIAMETER HAS TO BE LESS THAN THE CUTTING DIAMETER  " & vbCrLf &
                        '           "IN CASE OF LOLLYPOP TOOLS WITH NO NECK CONDITION" & vbCrLf & vbCrLf &
                        '           "IN THE PRESENT CASE IT CAN BE MAXIMUM OF " & Math.Round((CDbl(Me.Cutting_Dia.Text) - (((CDbl(Me.CorRad.Text) * 0.577322835 * 2))) - 0.2), 2, MidpointRounding.AwayFromZero) & "mm", vbCritical, "NECK DIA ERROR")
                        'Me.Neck_Dia.Text = ""
                        'Me.Neck_Dia.Focus()
                        'Exit Sub
                    ElseIf UCase(Me.Units.Text) = "INCH" AndAlso
                               CDbl(Me.Neck_Dia.Text) >= (CDbl(Me.Cutting_Dia.Text) - (((CDbl(Me.CorRad.Text) * 0.577322835 * 2))) - 0.08) Then
                        'MsgBox("NECK DIAMETER HAS TO BE LESS THAN THE " & vbCrLf &
                        '               "{CUTTING DIAMETER - (CORNER RADIUS * 2)} - CLEARANCE" & vbCrLf &
                        '               "IN CASE OF LOLLYPOP TOOLS WITH NO NECK CONDITION" & vbCrLf & vbCrLf &
                        '               "IN THE PRESENT CASE IT CAN BE MAXIMUM OF " & Math.Round((CDbl(Me.Cutting_Dia.Text) - (((CDbl(Me.CorRad.Text) * 0.577322835 * 2))) - 0.08), 3, MidpointRounding.AwayFromZero) & " INCH", vbCritical, "NECK DIA ERROR")
                        'Me.Neck_Dia.Text = ""
                        'Me.Neck_Dia.Focus()
                        'Exit Sub
                    End If
                End If

                '*CASE OF DOVETAIL CUTTER - ONLY LOGIC OF NECK DIAMETER TO BE LESS THAN CUTTING DIAMETER APPLIED
                If Me.Type_SNo.Text = 24 AndAlso Me.Neck_Type.Text <> "No Neck" Then
                    If UCase(Me.Units.Text) = "METRIC" AndAlso
                           CDbl(Me.Neck_Dia.Text) >= (CDbl(Me.Cutting_Dia.Text) - 0.2) Then
                        MsgBox("NECK DIAMETER HAS TO BE LESS THAN THE CUTTING DIAMETER  " & vbCrLf &
                                   "IN CASE OF DOVETAIL TOOLS WITH NO NECK CONDITION" & vbCrLf & vbCrLf &
                                   "IN THE PRESENT CASE IT CAN BE MAXIMUM OF " & (CDbl(Me.Cutting_Dia.Text) - 0.2) & "mm", vbCritical, "NECK DIA ERROR")
                        Me.Neck_Dia.Text = ""
                        Me.Neck_Dia.Focus()
                        Exit Sub
                    ElseIf UCase(Me.Units.Text) = "INCH" AndAlso
                               CDbl(Me.Neck_Dia.Text) >= (CDbl(Me.Cutting_Dia.Text) - 0.08) Then
                        MsgBox("NECK DIAMETER HAS TO BE LESS THAN THE " & vbCrLf &
                                       "{CUTTING DIAMETER - (CORNER RADIUS * 2)} - CLEARANCE" & vbCrLf &
                                       "IN CASE OF DOVETAIL TOOLS WITH NO NECK CONDITION" & vbCrLf & vbCrLf &
                                       "IN THE PRESENT CASE IT CAN BE MAXIMUM OF " & (CDbl(Me.Cutting_Dia.Text) - 0.08) & " INCH", vbCritical, "NECK DIA ERROR")
                        Me.Neck_Dia.Text = ""
                        Me.Neck_Dia.Focus()
                        Exit Sub
                    End If
                End If

            ElseIf (Me.Type_SNo.Text = 19 Or Me.Type_SNo.Text = 20) AndAlso Me.Neck_Dia.Text <> "" AndAlso Me.Shank_Dia.Text <> "" Then
                If Me.Neck_Type.Text = "Relieved Neck" AndAlso Me.Neck_Dia.Text >= Me.Shank_Dia.Text Then
                    MsgBox("NECK DIAMETER HAS TO BE LESSER THAN SHANK DIAMETER AS THE NECK TYPE SELECTED IS " & """Relieved Neck""", vbCritical, "ERROR")
                    Me.Neck_Dia.Text = ""
                    Me.Neck_Dia.Focus()
                End If

            End If
        End If

    End Sub

    Private Sub Total_Length_TextChanged(sender As Object, e As EventArgs) Handles Total_Length.TextChanged
        '*NUMERIC VALIDATION FOR WHOLE NUMBER
        If MainForm.New_Item_Radio.Checked = True Then
            If Me.Total_Length.Text <> "" Then
                If IsNumeric(Me.Total_Length.Text) = False Then
                    MsgBox("ONLY NUMBER ENTRY PERMITTED", vbCritical, "ERROR")
                    Me.Total_Length.Text = ""
                End If

                If InStr(1, Me.Total_Length.Text, ".") > 0 Then
                    MsgBox("ONLY WHOLE NUMBER ENTRY PERMITTED", vbCritical, "ERROR")
                    Me.Total_Length.Text = ""
                End If
            End If
        End If

        Spec_Generation()

    End Sub

    Private Sub Total_Length_Leave(sender As Object, e As System.EventArgs) Handles Total_Length.Leave

        If MainForm.New_Item_Radio.Checked = True Then

            '*COMPARISON WITH NECK LENGTH
            If Me.Neck_Len.Visible = True And Me.Total_Length.Text <> "" And InStr(1, UCase(Me.Tool_Type.Text), "INTEGRAL") = 0 Then
                If UCase(Me.Units.Text) = "METRIC" Then
                    If (CDbl(Me.Total_Length.Text) < CDbl(Me.Neck_Len.Text) + 20) Then
                        MsgBox("TOTAL LENGTH HAS TO BE GREATER THAN OR EQUAL TO [NECK LENGTH + 20mm]" & vbCrLf & vbCrLf &
                               "IN THE PRESENT CASE THE TOTAL LENGTH CANNOT BE LESS THAN " & CDbl(Me.Neck_Len.Text) + 20 & "mm", vbCritical, "TOTAL LENGTH ERROR")
                        Me.Total_Length.Text = ""
                        Me.Total_Length.Focus()
                        Exit Sub
                    ElseIf (CDbl(Me.Total_Length.Text) < CDbl(Me.Neck_Len.Text) + 42) Then
                        If MsgBox("REQUIRED MINIMUM SHANK LENGTH REQUIRED FOR HOLDING IN SHRINK FIT = 40mm" & vbCrLf &
                                   "REQUIRED MINIMUM SHANK LENGTH REQUIRED FOR HOLDING IN COLLECT TYPE HOLDER = 30mm" & vbCrLf &
                                   "TOTAL LENGTH IS LESS THAN [NECK LENGTH + 40mm]" & vbCrLf & vbCrLf &
                                   "PREFERRED MINIMUM TOTAL LENGTH TO HOLD THE TOOL IN SHRINK FIT HOLDER HAS TO BE " & CDbl(Me.Neck_Len.Text) + 42 & "mm" & vbCrLf & vbCrLf &
                                   "PREFERRED MINIMUM TOTAL LENGTH TO HOLD THE TOOL IN COLLET TYPE TOOL HOLDER HAS TO BE " & CDbl(Me.Neck_Len.Text) + 32 & "mm" & vbCrLf & vbCrLf &
                                   "CLICK " & """Yes""" & " TO CONTINUE With PRESENT VALUE" & vbCrLf & vbCrLf &
                                       "ELSE, CLICK " & """No""" & "TO RE-ENTER THE TOTAL LENGTH VALUE", vbQuestion + vbYesNo, "TOTAL LENGTH QUERY") = vbNo Then
                            Me.Total_Length.Text = ""
                            Me.Total_Length.Focus()
                            Exit Sub
                        End If
                    End If
                Else 'INCH CASE
                    If (CDbl(Me.Total_Length.Text) < CDbl(Me.Neck_Len.Text) + 0.8) Then
                        MsgBox("TOTAL LENGTH HAS TO BE GREATER THAN OR EQUAL TO [NECK LENGTH + 0.8 INCH]" & vbCrLf & vbCrLf &
                               "IN THE PRESENT CASE THE TOTAL LENGTH CANNOT BE LESS THAN " & CDbl(Me.Neck_Len.Text) + 0.8 & " INCH", vbCritical, "LENGTH ERROR")
                        Me.Total_Length.Text = ""
                        Me.Total_Length.Focus()
                        Exit Sub
                    ElseIf (CDbl(Me.Total_Length.Text) < CDbl(Me.Neck_Len.Text) + 1.65) Then
                        If MsgBox("REQUIRED MINIMUM SHANK LENGTH REQUIRED FOR HOLDING IN SHRINK FIT = 1.65 INCH" & vbCrLf &
                                   "REQUIRED MINIMUM SHANK LENGTH REQUIRED FOR HOLDING IN COLLECT TYPE HOLDER = 1.2 INCH" & vbCrLf &
                                   "TOTAL LENGTH IS LESS THAN [NECK LENGTH + 1.65 INCH]" & vbCrLf & vbCrLf &
                                   "PREFERRED MINIMUM TOTAL LENGTH TO HOLD THE TOOL IN SHRINK FIT HOLDER HAS TO BE " & CDbl(Me.Neck_Len.Text) + 1.65 & " INCH" & vbCrLf & vbCrLf &
                                   "PREFERRED MINIMUM TOTAL LENGTH TO HOLD THE TOOL IN COLLET TYPE TOOL HOLDER HAS TO BE " & CDbl(Me.Neck_Len.Text) + 1.2 & " INCH" & vbCrLf & vbCrLf &
                                   "CLICK " & """Yes""" & " TO CONTINUE With PRESENT VALUE" & vbCrLf & vbCrLf &
                                   "ELSE, CLICK " & """No""" & "TO RE-ENTER THE TOTAL LENGTH VALUE", vbQuestion + vbYesNo, "LENGTH QUERY") = vbNo Then
                            Me.Total_Length.Text = ""
                            Me.Total_Length.Focus()
                            Exit Sub
                        End If
                    End If
                End If
            End If

            '*COMPARISON WITH FLUTE LENGTH IN CASE OF NO NECK - EXCEPT CHAMFER TOOL
            If Me.Neck_Len.Visible = False And Me.Total_Length.Text <> "" And InStr(1, UCase(Me.Tool_Type.Text), "INTEGRAL") = 0 AndAlso
                Me.Type_SNo.Text <> 21 AndAlso Me.Type_SNo.Text <> 27 AndAlso Me.Type_SNo.Text <> 28 AndAlso Me.Type_SNo.Text <> 30 AndAlso
                Me.Type_SNo.Text <> 31 AndAlso Me.Type_SNo.Text <> 32 Then
                If UCase(Me.Units.Text) = "METRIC" Then
                    If (CDbl(Me.Total_Length.Text) < CDbl(Me.Flute_Len.Text) + 20) Then
                        MsgBox("TOTAL LENGTH HAS TO BE GREATER THAN OR EQUAL TO [FLUTE LENGTH + 20mm]" & vbCrLf & vbCrLf &
                               "IN THE PRESENT CASE THE TOTAL LENGTH CANNOT BE LESS THAN " & CDbl(Me.Flute_Len.Text) + 22 & "mm", vbCritical, "LENGTH ERROR")
                        Me.Total_Length.Text = ""
                        Me.Total_Length.Focus()
                        Exit Sub
                    ElseIf (CDbl(Me.Total_Length.Text) < CDbl(Me.Flute_Len.Text) + 40) Then
                        If MsgBox("REQUIRED MINIMUM SHANK LENGTH REQUIRED FOR HOLDING IN SHRINK FIT = 40mm" & vbCrLf &
                                   "REQUIRED MINIMUM SHANK LENGTH REQUIRED FOR HOLDING IN COLLECT TYPE HOLDER = 30mm" & vbCrLf &
                                   "TOTAL LENGTH IS LESS THAN [FLUTE LENGTH + 40mm]" & vbCrLf & vbCrLf &
                                   "PREFERRED MINIMUM TOTAL LENGTH TO HOLD THE TOOL IN SHRINK FIT HOLDER HAS TO BE " & CDbl(Me.Flute_Len.Text) + 44 & "mm" & vbCrLf & vbCrLf &
                                   "PREFERRED MINIMUM TOTAL LENGTH TO HOLD THE TOOL IN COLLET TYPE TOOL HOLDER HAS TO BE " & CDbl(Me.Flute_Len.Text) + 34 & "mm" & vbCrLf & vbCrLf &
                                   "CLICK " & """Yes""" & " TO CONTINUE With PRESENT VALUE" & vbCrLf & vbCrLf &
                                   "ELSE, CLICK " & """No""" & "TO RE-ENTER THE TOTAL LENGTH VALUE", vbQuestion + vbYesNo, "LENGTH QUERY") = vbNo Then
                            Me.Total_Length.Text = ""
                            Me.Total_Length.Focus()
                            Exit Sub
                        End If
                    End If
                Else 'INCH CASE
                    If (CDbl(Me.Total_Length.Text) < CDbl(Me.Flute_Len.Text) + 0.8) Then
                        MsgBox("TOTAL LENGTH HAS TO BE GREATER THAN OR EQUAL TO [FLUTE LENGTH + 0.8 INCH]" & vbCrLf & vbCrLf &
                               "IN THE PRESENT CASE THE TOTAL LENGTH CANNOT BE LESS THAN " & CDbl(Me.Neck_Len.Text) + 0.8 & " INCH", vbCritical, "LENGTH ERROR")
                        Me.Total_Length.Text = ""
                        Me.Total_Length.Focus()
                        Exit Sub
                    ElseIf (CDbl(Me.Total_Length.Text) < CDbl(Me.Flute_Len.Text) + 1.65) Then
                        If MsgBox("REQUIRED MINIMUM SHANK LENGTH REQUIRED FOR HOLDING IN SHRINK FIT = 1.65 INCH" & vbCrLf &
                                  "REQUIRED MINIMUM SHANK LENGTH REQUIRED FOR HOLDING IN COLLECT TYPE HOLDER = 1.2 INCH" & vbCrLf &
                                  "TOTAL LENGTH IS LESS THAN [FLUTE LENGTH + 1.65 INCH]" & vbCrLf & vbCrLf &
                                  "PREFERRED MINIMUM TOTAL LENGTH TO HOLD THE TOOL IN SHRINK FIT HOLDER HAS TO BE " & CDbl(Me.Flute_Len.Text) + 1.65 & " INCH" & vbCrLf & vbCrLf &
                                  "PREFERRED MINIMUM TOTAL LENGTH TO HOLD THE TOOL IN COLLET TYPE TOOL HOLDER HAS TO BE " & CDbl(Me.Flute_Len.Text) + 1.2 & " INCH" & vbCrLf & vbCrLf &
                                  "CLICK " & """Yes""" & " TO CONTINUE With PRESENT VALUE" & vbCrLf & vbCrLf &
                                  "ELSE, CLICK " & """No""" & "TO RE-ENTER THE TOTAL LENGTH VALUE", vbQuestion + vbYesNo, "LENGTH QUERY") = vbNo Then
                            Me.Total_Length.Text = ""
                            Me.Total_Length.Focus()
                            Exit Sub
                        End If
                    End If
                End If
            End If

            '*FORCE MINIMUM LENGTH FOR CHAMFER TOOL
            If (Me.Type_SNo.Text = 21 Or Me.Type_SNo.Text = 30) AndAlso Me.Total_Length.Text <> "" Then
                If UCase(Me.Units.Text) = "METRIC" Then
                    If (CDbl(Me.Total_Length.Text) < CDbl(Me.Cutting_Dia.Text) + 22) Then
                        MsgBox("TOTAL LENGTH CANNOT BE LESS THAN [CUTTING DIA + 22mm]" & vbCrLf & vbCrLf &
                               "IN THE PRESENT CASE THE TOTAL LENGTH CANNOT BE LESS THAN " & CDbl(Me.Cutting_Dia.Text) + 22 & "mm", vbCritical, "LENGTH ERROR")
                        Me.Total_Length.Text = ""
                        Me.Total_Length.Focus()
                        Exit Sub
                    ElseIf (CDbl(Me.Total_Length.Text) < CDbl(Me.Cutting_Dia.Text) + 44) Then
                        If MsgBox("REQUIRED MINIMUM SHANK LENGTH REQUIRED FOR HOLDING IN SHRINK FIT = 40mm" & vbCrLf &
                                  "REQUIRED MINIMUM SHANK LENGTH REQUIRED FOR HOLDING IN COLLECT TYPE HOLDER = 30mm" & vbCrLf &
                                  "TOTAL LENGTH IS LESS THAN [CUTTING DIA + 40mm]" & vbCrLf & vbCrLf &
                                  "PREFERRED MINIMUM TOTAL LENGTH TO HOLD THE TOOL IN SHRINK FIT HOLDER HAS TO BE " & CDbl(Me.Cutting_Dia.Text) + 44 & "mm" & vbCrLf & vbCrLf &
                                  "PREFERRED MINIMUM TOTAL LENGTH TO HOLD THE TOOL IN COLLET TYPE TOOL HOLDER HAS TO BE " & CDbl(Me.Cutting_Dia.Text) + 34 & "mm" & vbCrLf & vbCrLf &
                                  "CLICK " & """Yes""" & " TO CONTINUE With PRESENT VALUE" & vbCrLf & vbCrLf &
                                  "ELSE, CLICK " & """No""" & "TO RE-ENTER THE TOTAL LENGTH VALUE", vbQuestion + vbYesNo, "LENGTH QUERY") = vbNo Then
                            Me.Total_Length.Text = ""
                            Me.Total_Length.Focus()
                            Exit Sub
                        End If
                    End If
                Else 'INCH CASE
                    If (CDbl(Me.Total_Length.Text) < CDbl(Me.Cutting_Dia.Text) + 0.8) Then
                        MsgBox("TOTAL LENGTH CANNOT BE LESS THAN [CUTTING DIA + .8 INCH]" & vbCrLf & vbCrLf &
                               "IN THE PRESENT CASE THE TOTAL LENGTH CANNOT BE LESS THAN " & CDbl(Me.Cutting_Dia.Text) + 0.8 & " INCH", vbCritical, "LENGTH ERROR")
                        Me.Total_Length.Text = ""
                        Me.Total_Length.Focus()
                        Exit Sub
                    ElseIf (CDbl(Me.Total_Length.Text) < CDbl(Me.Flute_Len.Text) + 1.65) Then
                        If MsgBox("REQUIRED MINIMUM SHANK LENGTH REQUIRED FOR HOLDING IN SHRINK FIT = 1.65 INCH" & vbCrLf &
                                  "REQUIRED MINIMUM SHANK LENGTH REQUIRED FOR HOLDING IN COLLECT TYPE HOLDER = 1.2 INCH" & vbCrLf &
                                  "TOTAL LENGTH IS LESS THAN [CUTTING DIA + 1.65 INCH]" & vbCrLf & vbCrLf &
                                  "PREFERRED MINIMUM TOTAL LENGTH TO HOLD THE TOOL IN SHRINK FIT HOLDER HAS TO BE " & CDbl(Me.Cutting_Dia.Text) + 1.65 & " INCH" & vbCrLf & vbCrLf &
                                  "PREFERRED MINIMUM TOTAL LENGTH TO HOLD THE TOOL IN COLLET TYPE TOOL HOLDER HAS TO BE " & CDbl(Me.Cutting_Dia.Text) + 1.2 & " INCH" & vbCrLf & vbCrLf &
                                  "CLICK " & """Yes""" & " TO CONTINUE With PRESENT VALUE" & vbCrLf & vbCrLf &
                                  "ELSE, CLICK " & """No""" & "TO RE-ENTER THE TOTAL LENGTH VALUE", vbQuestion + vbYesNo, "LENGTH QUERY") = vbNo Then
                            Me.Total_Length.Text = ""
                            Me.Total_Length.Focus()
                            Exit Sub
                        End If
                    End If
                End If
            End If
        End If

    End Sub

    Private Sub Helix_Angle_ThreadSpec_TextChanged(sender As Object, e As EventArgs) Handles Helix_Angle_ThreadSpec.TextChanged
        If MainForm.New_Item_Radio.Checked = True Then
            '*NUMERIC VALIDATION WITH EXCEPTION FOR SINGLE DECIMAL WITHOUT NUMBER
            If Me.Type_SNo.Text <> 18 And Me.Type_SNo.Text <> 19 And Me.Type_SNo.Text <> 20 And Me.Type_SNo.Text <> 36 And
           Me.Type_SNo.Text <> 37 And Me.Type_SNo.Text <> 38 And
            InStr(1, UCase(Me.Tool_Type.Text), "THREAD") = 0 Then
                If IsNumeric(Me.Helix_Angle_ThreadSpec.Text) = False Then
                    If Mid(Me.Helix_Angle_ThreadSpec.Text, 1, 1) = "." And (Me.Helix_Angle_ThreadSpec.Text.Split(".").Length - 1 = 1) Then
                        Exit Sub
                    Else
                        MsgBox("ONLY NUMBER ENTRY PERMITTED", vbCritical, "ERROR")
                        Me.Helix_Angle_ThreadSpec.Text = ""
                        Exit Sub
                    End If
                End If
            End If
        End If

    End Sub

    Private Sub Helix_Angle_ThreadSpec_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Helix_Angle_ThreadSpec.SelectedIndexChanged
        '*NUMERIC VALIDATION WITH EXCEPTION FOR SINGLE DECIMAL WITHOUT NUMBER
        If MainForm.New_Item_Radio.Checked = True Then
            If (Me.Type_SNo.Text <> 18 Or Me.Type_SNo.Text <> 19 Or Me.Type_SNo.Text <> 20) Or
            ((Me.Type_SNo.Text <> 33 Or Me.Type_SNo.Text <> 34) And InStr(1, UCase(Tool_Type.Text), "THREAD") > 0) Then
                'Helix_Angle_ThreadSpec.Width = (Len(Helix_Angle_ThreadSpec.Text) * 8)
            End If
        End If
    End Sub

    Private Sub Make_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Make.SelectedIndexChanged
        If MainForm.New_Item_Radio.Checked = True AndAlso Me.Make.Text <> "" Then

            '*CUTTER LIST* - INCLUSION CONDITION
            If Me.Type_SNo.Text = 30 Then
                Me.Cutter_List.Enabled = True

                '*LOADING BORING HEAD LISTING
                MySqlConn = New MySqlConnection
                'MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=invtoolsFT;Pwd=vftni_t_sool"
                MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=root;Pwd=root"
                Try
                    MySqlConn.Open()
                    strQuery = "select * from settings_tools_master_list "
                    SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                    READER = SQLCmd.ExecuteReader
                    Me.Cutter_List.Items.Clear()
                    While READER.Read
                        If READER.IsDBNull(5) = False Then
                            Dim sMfg_Code = READER.GetString("Mfg_Code")
                            Dim sUID = READER.GetString("UID")
                            Dim sMake = READER.GetString("Make")
                            If (Mid(sUID, 1, 2) = 29 Or Mid(sUID, 1, 2) = 40) AndAlso Me.Make.Text = sMake Then
                                Me.Cutter_List.Items.Add(sMfg_Code)
                            End If
                        End If
                    End While
                    READER.Dispose()
                    MySqlConn.Close()
                Catch ex As Exception
                    MsgBox("FAILURE TO COMMUNICATE !" & vbCrLf & vbCrLf & ex.Message)
                End Try

            ElseIf Me.Type_SNo.Text = 33 Or Me.Type_SNo.Text = 34 Then 'INSERTS

                If Me.Type_SNo.Text = 34 AndAlso (Me.Cutting_Dia.Text = "" Or Me.Cutting_Dia.Text = "0") Then
                    MsgBox("CUTTING DIAMETER HAS TO BE ENTERED BEFORE SELECTING THE MAKE !", vbCritical, "ERROR")
                    Me.Make.Text = ""
                    Me.Cutting_Dia.Text = ""
                    Me.Cutting_Dia.Focus()
                    Exit Sub
                End If

                Me.Cutter_List.Enabled = True

                Dim Index_Status As String
                If Me.Type_SNo.Text = 33 Then
                    Index_Status = "Indexable"
                ElseIf Me.Type_SNo.Text = 34 Then
                    Index_Status = "Non Indexable"
                End If

                '*LOADING BORING HEAD LISTING
                MySqlConn = New MySqlConnection
                'MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=invtoolsFT;Pwd=vftni_t_sool"
                MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=root;Pwd=root"
                Try
                    MySqlConn.Open()
                    'strQuery = "select * from settings_tools_master_list "
                    strQuery = "select * from tools_master_list Where Category_Code = 'I' and Make='" & Make.Text & "' and Mfg_Code<>'' "  'Jagannath 24/08/2020 Changed to load items with selected make
                    SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                    READER = SQLCmd.ExecuteReader
                    Me.Cutter_List.Items.Clear()
                    While READER.Read
                        If READER.IsDBNull(4) = False AndAlso READER.IsDBNull(5) = False AndAlso READER.IsDBNull(23) = False Then
                            Dim sMfg_Code = READER.GetString("Mfg_Code")
                            Dim sUID = READER.GetString("UID")
                            Dim sRegrind_Possible = READER.GetString("Regrind_Possible")
                            Dim sMake = READER.GetString("Make")
                            Dim sTool_Type = READER.GetString("Tool_Type")
                            Dim sCutting_Dia = READER.GetString("Cutting_Dia")

                            'If sUID = 280006 Then
                            'MsgBox("")
                            'End If

                            If (Mid(sUID, 1, 2) >= 27 Or Mid(sUID, 1, 2) <= 32) AndAlso Me.Make.Text = sMake AndAlso sRegrind_Possible = Index_Status Then

                                If InStr(UCase(Me.Tool_Type.Text), "FACEMILL") > 0 AndAlso
                                   InStr(UCase(sTool_Type), "FACEMILL") > 0 Then
                                    Me.Cutter_List.Items.Add(sMfg_Code)
                                ElseIf InStr(UCase(Me.Tool_Type.Text), "SQUARE SHOULDER") > 0 AndAlso
                                      (InStr(UCase(sTool_Type), "SQUARE SHOULDER") > 0 Or InStr(UCase(sTool_Type), "BACK TAPER") > 0) Then
                                    If Me.Type_SNo.Text = 34 AndAlso Me.Cutting_Dia.Text = sCutting_Dia Then
                                        Me.Cutter_List.Items.Add(sMfg_Code)
                                    ElseIf Me.Type_SNo.Text = 33 Then
                                        Me.Cutter_List.Items.Add(sMfg_Code)
                                    End If
                                ElseIf InStr(UCase(Me.Tool_Type.Text), "ROUND INSERT") > 0 AndAlso
                                      (InStr(UCase(sTool_Type), "ROUND INSERT") > 0) Then
                                    Me.Cutter_List.Items.Add(sMfg_Code)
                                ElseIf InStr(UCase(Me.Tool_Type.Text), "BORING") > 0 AndAlso
                                      (InStr(UCase(sTool_Type), "INTERNAL TURNING") > 0 Or InStr(UCase(sTool_Type), "BORING BAR") > 0 Or InStr(UCase(sTool_Type), "BORING TOOL") > 0) Then
                                    Me.Cutter_List.Items.Add(sMfg_Code)
                                ElseIf InStr(UCase(Me.Tool_Type.Text), "THREAD MILL") > 0 AndAlso
                                      (InStr(UCase(sTool_Type), "THREAD MILL") > 0) Then
                                    Me.Cutter_List.Items.Add(sMfg_Code)
                                ElseIf InStr(UCase(Me.Tool_Type.Text), "DRILL") > 0 AndAlso
                                      (InStr(UCase(sTool_Type), "DRILL") > 0) Then
                                    If Me.Type_SNo.Text = 34 AndAlso Me.Cutting_Dia.Text = sCutting_Dia Then
                                        Me.Cutter_List.Items.Add(sMfg_Code)
                                    ElseIf Me.Type_SNo.Text = 33 Then
                                        Me.Cutter_List.Items.Add(sMfg_Code)
                                    End If
                                ElseIf InStr(UCase(Me.Tool_Type.Text), "U-DRILL") > 0 AndAlso
                                      (InStr(UCase(sTool_Type), "U-DRILL") > 0) Then
                                    Me.Cutter_List.Items.Add(sMfg_Code)
                                ElseIf InStr(UCase(Me.Tool_Type.Text), "REAMER") > 0 AndAlso
                                       (InStr(UCase(sTool_Type), "REAMER") > 0) Then
                                    Me.Cutter_List.Items.Add(sMfg_Code)
                                ElseIf InStr(UCase(Me.Tool_Type.Text), "ISO MILLING") > 0 AndAlso
                                       (InStr(UCase(sTool_Type), "ISO MILLING") > 0) Then
                                    Me.Cutter_List.Items.Add(sMfg_Code)
                                ElseIf InStr(UCase(Me.Tool_Type.Text), "ISO TURNING") > 0 AndAlso
                                       (InStr(UCase(sTool_Type), "ISO TURNING") > 0) Then
                                    Me.Cutter_List.Items.Add(sMfg_Code)
                                ElseIf InStr(UCase(Me.Tool_Type.Text), "TURNING - THREADING") > 0 AndAlso
                                       (InStr(UCase(sTool_Type), "THREAD TURNING") > 0) Then
                                    Me.Cutter_List.Items.Add(sMfg_Code)
                                ElseIf InStr(UCase(Me.Tool_Type.Text), "TURNING - GROOVING") > 0 AndAlso
                                       (InStr(UCase(sTool_Type), "GROOVING") > 0) Then
                                    Me.Cutter_List.Items.Add(sMfg_Code)
                                ElseIf InStr(UCase(Me.Tool_Type.Text), "TURNING - PARTING") > 0 AndAlso
                                       (InStr(UCase(sTool_Type), "PARTING") > 0) Then
                                    Me.Cutter_List.Items.Add(sMfg_Code)
                                ElseIf InStr(UCase(Me.Tool_Type.Text), "SPECIAL INSERT - MILLING") > 0 AndAlso
                                       (InStr(UCase(sTool_Type), "SPECIAL") > 0) AndAlso
                                       (Mid(sUID, 1, 2) = 27 Or Mid(sUID, 1, 2) = 28) Then
                                    Me.Cutter_List.Items.Add(sMfg_Code)
                                ElseIf InStr(UCase(Me.Tool_Type.Text), "SPECIAL INSERT - TURNING") > 0 AndAlso
                                       (InStr(UCase(sTool_Type), "SPECIAL") > 0) AndAlso
                                       (Mid(sUID, 1, 2) = 32) Then
                                    Me.Cutter_List.Items.Add(sMfg_Code)
                                ElseIf InStr(UCase(Me.Tool_Type.Text), "T-SLOT INSERT") > 0 AndAlso
                                       (InStr(UCase(sTool_Type), "T-SLOT") > 0) Then
                                    If Me.Type_SNo.Text = 34 AndAlso Me.Cutting_Dia.Text = sCutting_Dia Then
                                        Me.Cutter_List.Items.Add(sMfg_Code)
                                    ElseIf Me.Type_SNo.Text = 33 Then
                                        Me.Cutter_List.Items.Add(sMfg_Code)
                                    End If
                                ElseIf InStr(UCase(Me.Tool_Type.Text), "BALLNOSE") > 0 AndAlso
                                       (InStr(UCase(sTool_Type), "BALLNOSE") > 0) Then
                                    If Me.Type_SNo.Text = 34 AndAlso Me.Cutting_Dia.Text = sCutting_Dia Then
                                        Me.Cutter_List.Items.Add(sMfg_Code)
                                    ElseIf Me.Type_SNo.Text = 33 Then
                                        Me.Cutter_List.Items.Add(sMfg_Code)
                                    End If
                                ElseIf (InStr(UCase(Me.Tool_Type.Text), "CORNER RADIUS ENDMILL") > 0 Or InStr(UCase(Me.Tool_Type.Text), "HIGH FEED") > 0 Or InStr(UCase(Me.Tool_Type.Text), "BACK DRAFT") > 0 Or InStr(UCase(Me.Tool_Type.Text), "TOROID") > 0) AndAlso
                                       (InStr(UCase(sTool_Type), "BACK TAPER") > 0 Or InStr(UCase(sTool_Type), "HIGH FEED") > 0 Or InStr(UCase(sTool_Type), "CORNER RADIUS") > 0) Then
                                    If Me.Type_SNo.Text = 34 AndAlso Me.Cutting_Dia.Text = sCutting_Dia Then
                                        Me.Cutter_List.Items.Add(sMfg_Code)
                                    ElseIf Me.Type_SNo.Text = 33 Then
                                        Me.Cutter_List.Items.Add(sMfg_Code)
                                    End If
                                End If
                            End If
                        End If
                    End While
                    READER.Dispose()
                    MySqlConn.Close()
                Catch ex As Exception
                    MsgBox("FAILURE TO COMMUNICATE !" & vbCrLf & vbCrLf & ex.Message)
                End Try

            ElseIf Me.Type_SNo.Text = 36 Then
                Me.Cutter_List.Enabled = True

                '*LOADING INSERT TYPE TOOL LISTING
                MySqlConn = New MySqlConnection
                'MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=invtoolsFT;Pwd=vftni_t_sool"
                MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=root;Pwd=root"
                Try
                    MySqlConn.Open()
                    strQuery = "select * from tools_master_list Where Category_Code = 'I' and Make='" & Make.Text & "' and Mfg_Code<>'' "  'Jagannath 24/08/2020 Changed to load items with selected make
                    'strQuery = "select * from settings_tools_master_list "
                    SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                    READER = SQLCmd.ExecuteReader
                    Me.Cutter_List.Items.Clear()
                    While READER.Read
                        If READER.IsDBNull(5) = False Then
                            Dim sMfg_Code = READER.GetString("Mfg_Code")
                            Dim sUID = READER.GetString("UID")
                            Dim sMake = READER.GetString("Make")
                            If Mid(sUID, 1, 2) >= 27 AndAlso Mid(sUID, 1, 2) <= 32 AndAlso Me.Make.Text = sMake Then
                                Me.Cutter_List.Items.Add(sMfg_Code)
                            End If
                        End If
                    End While
                    READER.Dispose()
                    MySqlConn.Close()
                Catch ex As Exception
                    MsgBox("FAILURE TO COMMUNICATE !" & vbCrLf & vbCrLf & ex.Message)
                End Try

            ElseIf Me.Type_SNo.Text = 37 Then
                Me.Cutter_List.Enabled = True

                '*LOADING SCREW LISTING
                MySqlConn = New MySqlConnection
                'MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=invtoolsFT;Pwd=vftni_t_sool"
                MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=root;Pwd=root"
                Try
                    MySqlConn.Open()
                    'strQuery = "select * from settings_tools_master_list "
                    strQuery = "select * from tools_master_list Where Category_Code = 'IS' and Make='" & Make.Text & "' and Mfg_Code<>'' "  'Jagannath 24/08/2020 Changed to load items with selected make
                    SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                    READER = SQLCmd.ExecuteReader
                    Me.Cutter_List.Items.Clear()
                    While READER.Read
                        If READER.IsDBNull(5) = False Then
                            Dim sMfg_Code = READER.GetString("Mfg_Code")
                            Dim sUID = READER.GetString("UID")
                            Dim sMake = READER.GetString("Make")
                            If Mid(sUID, 1, 2) = 36 AndAlso Me.Make.Text = sMake Then
                                Me.Cutter_List.Items.Add(sMfg_Code)
                            End If
                        End If
                    End While
                    READER.Dispose()
                    MySqlConn.Close()
                Catch ex As Exception
                    MsgBox("FAILURE TO COMMUNICATE !" & vbCrLf & vbCrLf & ex.Message)
                End Try

            ElseIf Me.Type_SNo.Text = 38 Then
                Me.Cutter_List.Enabled = True

                '*LOADING INSERT TYPE TOOL LISTING
                MySqlConn = New MySqlConnection
                'MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=invtoolsFT;Pwd=vftni_t_sool"
                MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=root;Pwd=root"
                Try
                    MySqlConn.Open()
                    strQuery = "select * from settings_tools_master_list "
                    SQLCmd = New MySqlCommand(strQuery, MySqlConn)
                    READER = SQLCmd.ExecuteReader
                    Me.Cutter_List.Items.Clear()
                    While READER.Read
                        If READER.IsDBNull(5) = False Then
                            Dim sMfg_Code = READER.GetString("Mfg_Code")
                            Dim sUID = READER.GetString("UID")
                            Dim sMake = READER.GetString("Make")
                            If Mid(sUID, 1, 2) >= 27 AndAlso Mid(sUID, 1, 2) <= 32 AndAlso Me.Make.Text = sMake Then
                                Me.Cutter_List.Items.Add(sMfg_Code)
                            End If
                        End If
                    End While
                    READER.Dispose()
                    MySqlConn.Close()
                Catch ex As Exception
                    MsgBox("FAILURE TO COMMUNICATE !" & vbCrLf & vbCrLf & ex.Message)
                End Try
            End If

            '*WARNING FOR NOT HAVING CORRESPONDING ITEM
            'If Me.Type_SNo.Text = 30 AndAlso Me.Cutter_List.Items.Count() < 1 Then
            '    MsgBox("THERE IS NO BORING HEAD CREATED IN THE MASTER DB FOR THE SELECTED MAKE WHICH CAN RECEIVE THE BORING BAR BEING CREATED !" & vbCrLf & vbCrLf &
            '               "IT IS NOT PERMITTED TO ADD ANY BORING BAR INTO MASTER DB WITHOUT HAVING CORRESPONDING BORING HEAD ALREADY PRESENT IN IT !", vbCritical, "ERROR")
            '    Me.Make.Text = ""
            '    Exit Sub
            'If (Me.Type_SNo.Text = 33 Or Me.Type_SNo.Text = 34) AndAlso Me.Cutter_List.Items.Count() < 1 Then  'Commented as per Prashant 23/08/2020 Jagannath
            '    MsgBox("THERE IS NO CORRESPONDING CUTTER OR SHANK IN THE MASTER DB FOR THE SELECTED MAKE WHICH CAN RECEIVE THE INSERT BEING CREATED !" & vbCrLf & vbCrLf &
            '               "IT IS NOT PERMITTED TO ADD ANY INSERT INTO MASTER DB WITHOUT A CORRESPONDING CUTTER OR SHANK ALREADY PRESENT IN IT !", vbCritical, "ERROR")
            '    Me.Make.Text = ""
            '    Exit Sub
            If Me.Type_SNo.Text = 36 AndAlso Me.Cutter_List.Items.Count() < 1 Then
                MsgBox("THERE IS NO INSERT TYPE TOOL IN THE MASTER DB FOR THE SELECTED MAKE WHICH CAN RECEIVE THE SPARE SCREW BEING CREATED !" & vbCrLf & vbCrLf &
                           "IT IS NOT PERMITTED TO ADD ANY SPARE SCREW INTO MASTER DB WITHOUT HAVING CORRESPONDING INSERT TYPE TOOL ALREADY PRESENT IN IT !", vbCritical, "ERROR")
                Me.Make.Text = ""
                Exit Sub
            ElseIf Me.Type_SNo.Text = 37 AndAlso Me.Cutter_List.Items.Count() < 1 Then
                MsgBox("THERE IS NO SPARE SCREW IN THE MASTER DB FOR THE SELECTED MAKE WHICH CAN RECEIVE THE eysEY BEING CREATED !" & vbCrLf & vbCrLf &
                           "IT IS NOT PERMITTED TO ADD ANY SPARE KEY INTO MASTER DB WITHOUT HAVING CORRESPONDING SPARE SCREW ALREADY PRESENT IN IT !", vbCritical, "ERROR")
                Me.Make.Text = ""
                Exit Sub
            ElseIf Me.Type_SNo.Text = 38 AndAlso Me.Cutter_List.Items.Count() < 1 Then
                MsgBox("THERE IS NO INSERT TYPE TOOL IN THE MASTER DB FOR THE SELECTED MAKE WHICH CAN RECEIVE THE SPARE BEING CREATED !" & vbCrLf & vbCrLf &
                           "IT IS NOT PERMITTED TO ADD ANY SPARE INTO MASTER DB WITHOUT HAVING CORRESPONDING INSERT TYPE TOOL ALREADY PRESENT IN IT !", vbCritical, "ERROR")
                Me.Make.Text = ""
                Exit Sub
            End If

        End If

    End Sub

    Private Sub Operation_UOP_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Operation_UOP.SelectedIndexChanged
        If MainForm.New_Item_Radio.Checked = True Then
            If (Me.Type_SNo.Text >= 11 AndAlso Me.Type_SNo.Text <= 26) Or
                Me.Type_SNo.Text = 33 Or Me.Type_SNo.Text = 34 Or Me.Type_SNo.Text = 35 Then

                If Me.Operation_UOP.Text = "Roughing" Then
                    Me.ToolLife_Rg.Visible = True
                    Me.ToolLife_Rg.Enabled = True
                    Me.ToolLife_Rg.Text = ""
                    Me.ToolLife_Rg_Lbl.Visible = True
                    Me.Rough_Mins_Lbl.Visible = True

                    Me.ToolLife_Fn.Visible = False
                    Me.ToolLife_Fn.Enabled = False
                    Me.ToolLife_Fn.Text = ""
                    Me.ToolLife_Fn_Lbl.Visible = False
                    Me.Finish_Mins_Lbl.Visible = False

                ElseIf Me.Operation_UOP.Text = "Finishing" Then
                    Me.ToolLife_Rg.Visible = False
                    Me.ToolLife_Rg.Enabled = False
                    Me.ToolLife_Rg.Text = ""
                    Me.ToolLife_Rg_Lbl.Visible = False
                    Me.Rough_Mins_Lbl.Visible = False

                    Me.ToolLife_Fn.Visible = True
                    Me.ToolLife_Fn.Enabled = True
                    Me.ToolLife_Fn.Text = ""
                    Me.ToolLife_Fn_Lbl.Visible = True
                    Me.Finish_Mins_Lbl.Visible = True

                ElseIf Me.Operation_UOP.Text = "Common" Then
                    Me.ToolLife_Rg.Visible = True
                    Me.ToolLife_Rg.Enabled = True
                    Me.ToolLife_Rg.Text = ""
                    Me.ToolLife_Rg_Lbl.Visible = True
                    Me.Rough_Mins_Lbl.Visible = True

                    Me.ToolLife_Fn.Visible = True
                    Me.ToolLife_Fn.Enabled = True
                    Me.ToolLife_Fn.Text = ""
                    Me.ToolLife_Fn_Lbl.Visible = True
                    Me.Finish_Mins_Lbl.Visible = True
                End If

                If (Me.Type_SNo.Text >= 11 And Me.Type_SNo.Text <= 26) Or
                        Me.Type_SNo.Text = 35 Then
                    Me.Rough_Mins_Lbl.Text = "Mins Per Tool"
                    Me.Finish_Mins_Lbl.Text = "Mins Per Tool"
                ElseIf (Me.Type_SNo.Text = 33 Or Me.Type_SNo.Text = 34) Then
                    Me.Rough_Mins_Lbl.Text = "Mins Per Edge"
                    Me.Finish_Mins_Lbl.Text = "Mins Per Edge"
                End If

            End If

            If Me.Type_SNo.Text = 31 Then 'BORING TOOL RESIZE COMBO
                Dim length = 0
                'For Each item As String In Operation_UOP.Items
                'length = Max(length, item.Length)
                'Next
                length = Len(Me.Operation_UOP.Text)
                'If length > 0 Then
                'Operation_UOP.Width = length * CType(Me.Operation_UOP.Font.SizeInPoints, Integer)
                Operation_UOP.Width = 230
                'MsgBox(Operation_UOP.Width)
                'Operation_UOP.SelectedValue = Operation_UOP.SelectedText
                'End If
            End If
        End If

    End Sub

    Private Sub ToolLife_Rg_TextChanged(sender As Object, e As EventArgs) Handles ToolLife_Rg.TextChanged
        '*NUMERIC VALIDATION FOR WHOLE NUMBER
        If MainForm.New_Item_Radio.Checked = True And Me.ToolLife_Rg.Text <> "" Then
            If IsNumeric(Me.ToolLife_Rg.Text) = False Then
                MsgBox("ONLY NUMBER ENTRY PERMITTED", vbCritical, "Error")
                Me.ToolLife_Rg.Text = ""
            End If

            If InStr(1, Me.ToolLife_Rg.Text, ".") > 0 Then
                MsgBox("ONLY WHOLE NUMBER ENTRY PERMITTED", vbCritical, "Error")
                Me.ToolLife_Rg.Text = ""
            End If
        End If
    End Sub

    Private Sub ToolLife_Fn_TextChanged(sender As Object, e As EventArgs) Handles ToolLife_Fn.TextChanged
        '*NUMERIC VALIDATION FOR WHOLE NUMBER
        If MainForm.New_Item_Radio.Checked = True And Me.ToolLife_Fn.Text <> "" Then
            If IsNumeric(Me.ToolLife_Fn.Text) = False Then
                MsgBox("ONLY NUMBER ENTRY PERMITTED", vbCritical, "Error")
                Me.ToolLife_Fn.Text = ""
            End If

            If InStr(1, Me.ToolLife_Fn.Text, ".") > 0 Then
                MsgBox("ONLY WHOLE NUMBER ENTRY PERMITTED", vbCritical, "Error")
                Me.ToolLife_Fn.Text = ""
            End If
        End If
    End Sub

    Private Sub Tool_Spec_Tolerance_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Tool_Spec_Tolerance.KeyPress
        If MainForm.New_Item_Radio.Checked = True Then 'And Tool_Spec_Tolerance.Text <> "" 
            If Char.IsLetter(e.KeyChar) Then
                e.KeyChar = Char.ToUpper(e.KeyChar)
                'Tool_Spec_Tolerance.Text = UCase(Tool_Spec_Tolerance.Text)
            End If
        End If
    End Sub

    Private Sub Tool_Spec_Tolerance_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Tool_Spec_Tolerance.SelectedIndexChanged
        If MainForm.New_Item_Radio.Checked = True Then

            If (Me.Type_SNo.Text = 22 Or InStr(1, UCase(Me.Tool_Type.Text), "T-SLOT") > 0) And Me.Tool_Spec_Tolerance.Text <> "" Then
                Me.Tool_Spec_Tolerance.TabIndex = 101
                Me.Flute_Len.Text = ""
                Me.Flute_Len.Enabled = True
                Me.Flute_Len.Focus()
                Me.Flute_Len.TabIndex = 10
            ElseIf (Me.Type_SNo.Text = 22 Or InStr(1, UCase(Me.Tool_Type.Text), "T-SLOT") > 0) And Me.Tool_Spec_Tolerance.Text = "" Then
                Me.Tool_Spec_Tolerance.TabIndex = 10
                Me.Flute_Len.Text = ""
                'Me.Flute_Len.Enabled = False
                Me.Tool_Spec_Tolerance.Focus()
            End If

        End If

    End Sub

    Private Sub MOQ_TextChanged(sender As Object, e As EventArgs) Handles MOQ.TextChanged
        '*NUMERIC VALIDATION FOR WHOLE NUMBER
        If MainForm.New_Item_Radio.Checked = True Then
            If Me.MOQ.Text <> "" Then
                If IsNumeric(Me.MOQ.Text) = False Then
                    MsgBox("ONLY NUMBER ENTRY PERMITTED", vbCritical, "Error")
                    Me.MOQ.Text = ""
                End If

                If InStr(1, Me.MOQ.Text, ".") > 0 Then
                    MsgBox("ONLY WHOLE NUMBER ENTRY PERMITTED", vbCritical, "Error")
                    Me.MOQ.Text = ""
                End If
            End If
        End If
    End Sub

    Private Sub Min_Inv_TextChanged(sender As Object, e As EventArgs) Handles Min_Inv.TextChanged
        '*NUMERIC VALIDATION FOR WHOLE NUMBER
        If MainForm.New_Item_Radio.Checked = True Then
            If Me.MOQ.Text = "" Then
                MsgBox("MOQ HAS TO BE ENTERED BEFORE ENTERING MINIMUM INVENTORY QTY !", vbCritical, "ERROR")
                Me.Min_Inv.Text = ""
                Me.MOQ.Focus()
                Exit Sub
            End If

            If Me.Min_Inv.Text <> "" Then
                If IsNumeric(Me.Min_Inv.Text) = False Then
                    MsgBox("ONLY NUMBER ENTRY PERMITTED", vbCritical, "Error")
                    Me.Min_Inv.Text = ""
                End If

                If InStr(1, Me.Min_Inv.Text, ".") > 0 Then
                    MsgBox("ONLY WHOLE NUMBER ENTRY PERMITTED", vbCritical, "Error")
                    Me.Min_Inv.Text = ""
                End If
            End If
        End If
    End Sub

    Private Sub Min_Inv_Leave(sender As Object, e As System.EventArgs) Handles Min_Inv.Leave
        If MainForm.New_Item_Radio.Checked = True Then
            If Me.Min_Inv.Text <> "" AndAlso Me.MOQ.Text <> "" AndAlso CInt(Me.MOQ.Text) > CInt(Me.Min_Inv.Text) Then
                If Me.Type_SNo.Text = 33 Or Me.Type_SNo.Text = 34 Or Me.Type_SNo.Text = 36 Or Me.Type_SNo.Text = 37 Or Me.Type_SNo.Text = 38 Then 'INSERTS / SPARES
                    MsgBox("MINIMUM INVENTORY HAS TO BE GREATER THAN Or EQUAL TO PACKING QTY !" & vbCrLf & vbCrLf &
                           "IT CANNOT BE LESS THAN PACKING QTY MENTIONED ABOVE", vbCritical, "ERROR")
                    Me.Min_Inv.Text = ""
                    Me.Min_Inv.Focus()
                    Exit Sub
                Else
                    MsgBox("MINIMUM INVENTORY HAS TO BE GREATER THAN Or EQUAL TO MOQ !" & vbCrLf & vbCrLf &
                       "IT CANNOT BE LESS THAN MOQ QTY MENTIONED ABOVE", vbCritical, "ERROR")
                    Me.Min_Inv.Text = ""
                    Me.Min_Inv.Focus()
                    Exit Sub
                End If
            End If
        End If
    End Sub

    Private Sub Lead_Time_TextChanged(sender As Object, e As EventArgs) Handles Lead_Time.TextChanged
        '*NUMERIC VALIDATION FOR WHOLE NUMBER
        If MainForm.New_Item_Radio.Checked = True Then
            If Me.Lead_Time.Text <> "" Then
                If IsNumeric(Me.Lead_Time.Text) = False Then
                    MsgBox("ONLY NUMBER ENTRY PERMITTED", vbCritical, "Error")
                    Me.Lead_Time.Text = ""
                End If

                If InStr(1, Me.Lead_Time.Text, ".") > 0 Then
                    MsgBox("ONLY WHOLE NUMBER ENTRY PERMITTED", vbCritical, "Error")
                    Me.Lead_Time.Text = ""
                End If
            End If
        End If
    End Sub

    Private Sub Lead_Time_Leave(sender As Object, e As System.EventArgs) Handles Lead_Time.Leave
        If MainForm.New_Item_Radio.Checked = True Then
            If Me.Lead_Time.Text <> "" AndAlso CInt(Me.Lead_Time.Text) > 30 Then
                If MsgBox("LEAD TIME MENTIONED Is MORE THAN 30 DAYS !" & vbCrLf & vbCrLf &
                        "CLICK " & """Yes""" & " TO CONTINUE" & vbCrLf &
                        "CLICK " & """No""" & " TO RE-ENTER THE LEAD TIME VALUE", vbQuestion + vbYesNo, "CONFIRMATION") = vbNo Then
                    Me.Lead_Time.Text = ""
                    Me.Lead_Time.Focus()
                    Exit Sub
                End If
            End If
        End If
    End Sub

    Private Sub MainTool_ID_TextChanged(sender As Object, e As EventArgs) Handles MainTool_ID.TextChanged
        If MainForm.Stock_Entry_Radio.Checked = True Then
            If Me.MainTool_ID.Text <> "" Then
                If IsNumeric(Me.MainTool_ID.Text) = False Then
                    MsgBox("ONLY NUMBER ENTRY PERMITTED", vbCritical, "Error")
                    Me.MainTool_ID.Text = ""
                End If

                If InStr(1, Me.MainTool_ID.Text, ".") > 0 Then
                    MsgBox("ONLY WHOLE NUMBER ENTRY PERMITTED", vbCritical, "Error")
                    Me.MainTool_ID.Text = ""
                End If

            End If
        End If
    End Sub

    Private Sub MainTool_ID_Leave(sender As Object, e As System.EventArgs) Handles MainTool_ID.Leave
        If MainForm.Stock_Entry_Radio.Checked = True Then
            If Len(Me.MainTool_ID.Text) > 6 Then
                MsgBox("ITEM TYPE UNIQUE ID CANNOT BE MORE THAN 6 DIGITS", vbCritical, "Error")
                Me.MainTool_ID.Text = ""
                Me.MainTool_ID.Focus()
            ElseIf Len(Me.MainTool_ID.Text) < 6 Then
                MsgBox("ITEM TYPE UNIQUE ID HAS TO BE MINIMUM 6 DIGITS", vbCritical, "Error")
                Me.MainTool_ID.Text = ""
                Me.MainTool_ID.Focus()
            End If

            '*MAKE CODE FOR TYPE ID CHECK AND RAISE ALARM IF BEYOND DEFINED RANGE

        End If

    End Sub

    Private Sub Vendor_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Vendor.SelectedIndexChanged

    End Sub
    Private Sub Spec_Generation()
        Dim RadiousText, RadiousSuffix, CuttingDiaText, CuttingDiaVal As String
        RadiousText = ""
        CuttingDiaText = ""
        RadiousSuffix = ""
        If (CorRad_Lbl.Text = "Min Bore Ø :") Then
            RadiousText = "Min D: "
        ElseIf (CorRad_Lbl.Text = "Chamfer Angle :" Or CorRad_Lbl.Text = "Lip Angle :") Then
            RadiousText = "A: "
            RadiousSuffix = "º"
        Else
            RadiousText = "R: "
        End If

        If (Cutting_Dia_Lbl.Text = "Max Bore Ø :") Then
            CuttingDiaText = "Max D: "
            CuttingDiaVal = Cutting_Dia.Text
        ElseIf (Helix_Angle_Lbl.Text = "Thread Spec :") Then
            CuttingDiaText = "TS: "
            CuttingDiaVal = Helix_Angle_ThreadSpec.Text
        Else
            CuttingDiaText = "D: "
            CuttingDiaVal = Cutting_Dia.Text
        End If
        If (Category_Code.Text = "HL") Then
            txtSpec.Text = Category_Code.Text & "-" & Tool_Code.Text & "_" & CuttingDiaText + Shank_Dia.Text &
            IIf(Tool_Matl.Text <> "", " _" & "ST: " & Tool_Matl.Text, "") &
            IIf(CorRad.Text <> "", " _" & "ND: " & Cutting_Dia.Text, "") &
            IIf((CorRad.Text <> "" And CorRad.Text <> "0"), "_ GPL: " & CorRad.Text, "")
        ElseIf (Category_Code.Text = "HE") Then
            txtSpec.Text = Category_Code.Text & "-" & Tool_Code.Text & "_" & CuttingDiaText + Shank_Dia.Text & IIf(CorRad.Text <> "", " _" & "ND: " & Cutting_Dia.Text, "") &
            IIf((CorRad.Text <> "" And CorRad.Text <> "0"), "_ GPL: " & CorRad.Text, "")
        ElseIf (Category_Code.Text = "HC") Then
            txtSpec.Text = Category_Code.Text & "-" & Tool_Code.Text & "_" & CuttingDiaText + Cutting_Dia.Text
        ElseIf (Category_Code.Text = "HN" Or Category_Code.Text = "IS" Or Category_Code.Text = "HP" Or Category_Code.Text = "HS") Then
            txtSpec.Text = Category_Code.Text & "-" & Tool_Code.Text & "_" & Mfg_Code.Text

        Else
            txtSpec.Text = Tool_Code.Text & "_" & CuttingDiaText + CuttingDiaVal & IIf(CorRad.Text <> "", " _" & RadiousText & CorRad.Text & RadiousSuffix, "") &
            IIf((NoOf_Flutes.Text <> "" And NoOf_Flutes.Text <> "0"), "_ Z:" & NoOf_Flutes.Text, "") &
            IIf((Flute_Len.Text <> "" And Flute_Len.Text <> "0"), "_ FL: " & Flute_Len.Text, "") &
            IIf(Neck_Type.Text = "Taper Neck", IIf(Neck_Dia.Text <> "", "_ NA: " & Neck_Dia.Text, ""), IIf(Neck_Dia.Text <> "", "_ ND: " & Neck_Dia.Text, "")) &
            IIf((Neck_Len.Text <> "" And Neck_Len.Text <> "0"), "_ NL: " & Neck_Len.Text, "") &
            IIf((Shank_Dia.Text <> "" And Shank_Dia.Text <> "0"), "_ SD: " & Shank_Dia.Text, "") &
            IIf((Total_Length.Text <> "" And Total_Length.Text <> "0"), "_ OAL: " & Total_Length.Text, "") &
            IIf(Coating.Visible = True, IIf((Coating.Text <> "" And Coating.Text <> "UNCOATED"), "_" & Coating.Text & " COATING", "_UNCOATED"), "")
        End If

    End Sub
    Private Sub OK_Click(sender As Object, e As EventArgs) Handles OK.Click

        '*VALIDATIONS FOR MASTER TOOL ENTRY*
        'If MainForm.New_Item_Radio.Checked = True Then
        '*MFG CODE
        'If Me.Mfg_Code.Text = "" Then
        '    MsgBox("MANUFACTURERS CODE FOR THE ITEM Is NOT ENTERED", vbCritical, "ENTRY NOT DONE")
        '    Me.Mfg_Code.Focus()
        '    Exit Sub
        'End If

        'Check for record in temp_specialtools. If it doesnt have record then close application
        'user is forced to open this app from ERP software 'Jagannath 26/06/2020
        Dim DTable As DataTable
        DTable = Modules.General.Get_DBRec_Details("Select * from Temp_SpecialTools")
        If (DTable.Rows.Count = 0) Then
            MsgBox("Application will be closed. Please open the application again from ERP !" & vbCrLf & vbCrLf)
            Application.Exit()
        End If

        'BM-12 / D4_R2_Z4_FL30_N30_SD12_OAL75_HSN COATING
        'ItemName = ItemCode.Substring(0, 2) & "/" & Cutting_Dia.Text & "/" & CorRad.Text & "/" & Flute_Len.Text & "/" & NoOf_Flutes.Text & "/" & Total_Length.Text

        '*CUTTING DIA* - NEGATIVE CONDITION
        If Me.Cutting_Dia.Visible = True AndAlso Me.Cutting_Dia.Enabled = True AndAlso Me.Cutting_Dia.Text = "" Then
            If Me.Type_SNo.Text <> 32 And Me.Type_SNo.Text <> 36 And Me.Type_SNo.Text <> 37 And Me.Type_SNo.Text <> 38 Then
                If Me.Type_SNo.Text = 25 Then 'FORM TOOL
                    MsgBox("BOTTOM CUTTING DIAMETER FOR THE ITEM Is NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                    Me.Cutting_Dia.Focus()
                    Exit Sub
                ElseIf Me.Type_SNo.Text = 29 Or Me.Type_SNo.Text = 40 Then 'BORING HEAD
                    MsgBox("MAXIMUM BORE DIAMETER FOR THE ITEM Is NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                    Me.Cutting_Dia.Focus()
                    Exit Sub
                ElseIf Me.Type_SNo.Text = 33 Then 'INDEXABLE INSERTS
                    MsgBox("INSERT THICKNESS FOR THE ITEM Is NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                    Me.Cutting_Dia.Focus()
                    Exit Sub
                Else
                    MsgBox("CUTTING DIAMETER FOR THE ITEM Is NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                    Me.Cutting_Dia.Focus()
                    Exit Sub
                End If
            End If
        End If

        '*CORRAD* - POSITIVE LOGIC BASED ON VISIBILE AND ENABLED CONDITION
        If Me.CorRad.Visible = True AndAlso Me.CorRad.Enabled = True AndAlso Me.CorRad.Text = "" Then
            If Me.Type_SNo.Text = 14 Or Me.Type_SNo.Text = 15 Or
                   InStr(1, UCase(Me.Tool_Type.Text), "DRILL") > 0 Then 'DRILL
                MsgBox("LIP ANGLE FOR THE ITEM Is NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.CorRad.Focus()
                Exit Sub
            ElseIf Me.Type_SNo.Text = 17 Or UCase(Me.Tool_Type.Text) = "HOLEMILL" Then 'HOLEMILL
                If MsgBox("CORNER RADIUS FOR THE ITEM Is NOT ENTERED !" & vbCrLf & vbCrLf &
                       "CLICK " & """Yes""" & " TO ENTER CORNER RADIUS FOR THE TOOL" & vbCrLf & vbCrLf &
                       "CLICK " & """No""" & " TO CONTINUE WITHOUT CORNER RADIUS FOR THE TOOL", vbQuestion + vbYesNo, "QUERY") = vbYes Then
                    Me.CorRad.Focus()
                    Exit Sub
                Else
                    Me.CorRad.Text = 0
                End If
            ElseIf Me.Type_SNo.Text = 18 Or Me.Type_SNo.Text = 19 Or Me.Type_SNo.Text = 20 Or
                   InStr(1, UCase(Me.Tool_Type.Text), "THREAD") > 0 Then 'TAPS AND THREADMILLS
                MsgBox("THREAD TYPE NOT SELECTED", vbCritical, "ENTRY NOT DONE")
                Me.CorRad.Focus()
                Exit Sub
            ElseIf Me.Type_SNo.Text = 21 Then 'CHAMFER TOOL
                MsgBox("CHAMFER ANGLE NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.CorRad.Focus()
                Exit Sub
            ElseIf Me.Type_SNo.Text = 29 Or Me.Type_SNo.Text = 31 Or Me.Type_SNo.Text = 40 Then 'BORING HEAD
                MsgBox("MIN BORE DIAMETER NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.CorRad.Focus()
                Exit Sub
            ElseIf Me.Type_SNo.Text <> 36 Then 'ALL OTHER CASES EXCEPT INSERT TYPE CUTTER 'Jagannath 24/08/2020
                MsgBox("CORNER RADIUS NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.CorRad.Focus()
                Exit Sub
            End If
        End If

        '*SHANK DIA* - POSITIVE LOGIC BASED ON VISIBILE AND ENABLED CONDITION
        If Me.Shank_Dia.Visible = True AndAlso Me.Shank_Dia.Enabled = True AndAlso Me.Shank_Dia.Text = "" Then
            If Me.Type_SNo.Text = 27 Then 'INSERT TYPE SHELL MILL
                MsgBox("BORE DIAMETER NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.Shank_Dia.Focus()
                Exit Sub
            ElseIf Me.Type_SNo.Text = 31 Then 'INSERT TYPE SHELL MILL
                MsgBox("BORE DIAMETER NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.Shank_Dia.Focus()
                Exit Sub
            ElseIf Me.Type_SNo.Text = 32 And InStr(1, UCase(Me.Tool_Type.Text), "EXTERNAL") > 0 Then 'EXTERNAL TURNING TOOL
                MsgBox("SHANK HEIGHT NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.Shank_Dia.Focus()
                Exit Sub
            Else 'ALL OTHER TYPES
                MsgBox("SHANK DIAMETER NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.Shank_Dia.Focus()
                Exit Sub
            End If
        End If

        '*NO OF FLUTES* - POSITIVE LOGIC BASED ON VISIBILE AND ENABLED CONDITION
        If Me.NoOf_Flutes.Visible = True AndAlso Me.NoOf_Flutes.Enabled = True AndAlso Me.NoOf_Flutes.Text = "" Then
            If Me.Type_SNo.Text = 27 Or Me.Type_SNo.Text = 28 Or Me.Type_SNo.Text = 31 Then 'INSERT TYPE TOOLS / BORING TOOL
                MsgBox("NUMBER OF INSERT POCKETS NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.NoOf_Flutes.Focus()
                Exit Sub
            ElseIf Me.Type_SNo.Text = 33 Then 'INDEXABLE INSERTS
                MsgBox("NUMBER OF INDEXINGS FOR INSERT NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.NoOf_Flutes.Focus()
                Exit Sub
            ElseIf Me.Type_SNo.Text = 34 Then 'NON INDEXABLE INSERTS
                MsgBox("NUMBER OF EDGES FOR INSERT NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.NoOf_Flutes.Focus()
                Exit Sub
            Else
                MsgBox("NUMBER OF FLUTES NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.NoOf_Flutes.Focus()
                Exit Sub
            End If
        End If

        '*FLUTE LENGTH* - POSITIVE LOGIC BASED ON VISIBILE AND ENABLED CONDITION
        If Me.Flute_Len.Visible = True AndAlso Me.Flute_Len.Enabled = True AndAlso Me.Flute_Len.Text = "" Then
            If Me.Type_SNo.Text = 33 Or Me.Type_SNo.Text = 34 Then 'INSERTS
                MsgBox("CUTTING EDGE LENGTH NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.Flute_Len.Focus()
                Exit Sub
            Else 'ALL OTHER CASES
                MsgBox("FLUTE LENGTH NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.Flute_Len.Focus()
                Exit Sub
            End If
        End If

        '*NECK TYPE* - POSITIVE LOGIC BASED ON VISIBILE AND ENABLED CONDITION
        If Me.Neck_Type.Visible = True AndAlso Me.Neck_Type.Enabled = True AndAlso Me.Neck_Type.Text = "" Then
            MsgBox("NECK TYPE HAS NOT BEEN SELECTED", vbCritical, "ENTRY NOT DONE")
            Me.Neck_Type.Focus()
            Exit Sub
        End If

        '*NECK LENGTH* - POSITIVE LOGIC BASED ON VISIBILE AND ENABLED CONDITION
        If Me.Neck_Len.Visible = True AndAlso Me.Neck_Len.Enabled = True AndAlso Me.Neck_Len.Text = "" Then
            MsgBox("NECK LENGTH NOT ENTERED", vbCritical, "ENTRY NOT DONE")
            Me.Neck_Len.Focus()
            Exit Sub
        End If

        '*NECK DIA*
        If Me.Neck_Dia.Visible = True AndAlso Me.Neck_Dia.Enabled = True AndAlso Me.Neck_Dia.Text = "" Then
            If Me.Type_SNo.Text = 32 Then
                MsgBox("SHANK WIDTH NOT ENTERED FOR TURNING TOOL", vbCritical, "ENTRY NOT DONE")
                Me.Neck_Dia.Focus()
                Exit Sub
            Else
                MsgBox("NECK DIAMETER NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.Neck_Dia.Focus()
                Exit Sub
            End If
        End If

        '*OAL*
        If Me.Total_Length.Visible = True AndAlso Me.Total_Length.Enabled = True AndAlso Me.Total_Length.Text = "" Then
            If Me.Type_SNo.Text = 27 Then 'INSERT TYPE SHELL MILL
                MsgBox("CUTTER HEIGHT NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.Total_Length.Focus()
                Exit Sub
            ElseIf Me.Type_SNo.Text = 28 Then 'INSERT TYPE SHANK MILL
                MsgBox("SHANK LENGTH NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.Total_Length.Focus()
                Exit Sub
            ElseIf (Me.Type_SNo.Text = 29 Or Me.Type_SNo.Text = 31 Or Me.Type_SNo.Text = 40) And InStr(1, UCase(Me.Tool_Type.Text), "CYLINDRICAL") = 0 Then 'INTEGRAL BORING BAR / BORING TOOL
                MsgBox("HEIGHT FROM GUAGE PLANE NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.Total_Length.Focus()
                Exit Sub
            Else 'ALL OTHER CASES
                MsgBox("TOTAL LENGTH NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.Total_Length.Focus()
                Exit Sub
            End If
        End If

        '*HELIX ANGLE* - THREAD TYPE - POSITIVE LOGIC BASED ON VISIBILE AND ENABLED CONDITION
        If Me.Helix_Angle_ThreadSpec.Visible = True AndAlso Me.Helix_Angle_ThreadSpec.Enabled = True AndAlso Me.Helix_Angle_ThreadSpec.Text = "" Then
            If Me.Type_SNo.Text = 18 Or Me.Type_SNo.Text = 19 Or Me.Type_SNo.Text = 20 Or InStr(1, UCase(Me.Tool_Type.Text), "THREAD") > 0 Then 'THREADING TOOLS
                MsgBox("THREAD SPEC NOT SELECTED", vbCritical, "ENTRY NOT DONE")
                Me.Helix_Angle_ThreadSpec.Focus()
                Exit Sub
            Else  'ALL OTHER CASES
                MsgBox("HELIX ANGLE NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.Helix_Angle_ThreadSpec.Focus()
                Exit Sub
            End If
        End If

        '*TOOL MATERIAL*
        If Me.Tool_Matl.Visible = True AndAlso Me.Tool_Matl.Enabled = True AndAlso Me.Tool_Matl.Text = "" Then
            If Me.Type_SNo.Text = 26 Or Me.Type_SNo.Text = 28 Or Me.Type_SNo.Text = 29 Or Me.Type_SNo.Text = 40 Or Me.Type_SNo.Text = 30 Or
               Me.Type_SNo.Text = 31 Or Me.Type_SNo.Text = 32 Then 'BURNISHING / SHELL MILL / BORING HEAD
                MsgBox("SHANK MATERIAL NOT SELECTED", vbCritical, "ENTRY NOT DONE")
                Me.Tool_Matl.Focus()
                Exit Sub
            ElseIf Me.Type_SNo.Text = 27 Then
                MsgBox("CUTTER MATERIAL NOT SELECTED", vbCritical, "ENTRY NOT DONE")
                Me.Tool_Matl.Focus()
                Exit Sub
                'Else
            ElseIf Me.Type_SNo.Text < 101 Then    'Jagannath   03/02/2023
                MsgBox("TOOL MATERIAL NOT SELECTED", vbCritical, "ENTRY NOT DONE")
                Me.Tool_Matl.Focus()
                Exit Sub
            End If
        End If

        '*MAKE*
        If Me.Make.Text = "" Then
            MsgBox("MAKE OF THE ITEM NOT SELECTED", vbCritical, "ENTRY NOT DONE")
            Me.Make.Focus()
            Exit Sub
        End If

        '*MATERIAL GEOMETRY*
        If Me.Matl_Geom.Visible = True AndAlso Me.Matl_Geom.Enabled = True AndAlso Me.Matl_Geom.Text = "" Then
            MsgBox("MATERIAL GEOMETRY NOT SELECTED", vbCritical, "ENTRY NOT DONE")
            Me.Matl_Geom.Focus()
            Exit Sub
        End If

        '*COATING*
        If Me.Coating.Visible = True AndAlso Me.Coating.Enabled = True AndAlso Me.Coating.Text = "" Then
            If Me.Type_SNo.Text <> 27 And Me.Type_SNo.Text <> 28 And Me.Type_SNo.Text <> 29 And Me.Type_SNo.Text <> 40 And Me.Type_SNo.Text <> 36 And Me.Type_SNo.Text <> 37 Then
                MsgBox("TOOL COATING NOT SELECTED", vbCritical, "ENTRY NOT DONE")
                Me.Coating.Focus()
                Exit Sub
            End If
        End If


        '*OPERATION - UOP*
        If Me.Operation_UOP.Visible = True AndAlso Me.Operation_UOP.Enabled = True AndAlso Me.Operation_UOP.Text = "" Then
            If Me.Type_SNo.Text = 20 Then
                MsgBox("UNIT OF PACKING NOT SELECTED", vbCritical, "ENTRY NOT DONE")
                Me.Operation_UOP.Focus()
                Exit Sub
            Else
                MsgBox("OPERATION TYPE NOT SELECTED", vbCritical, "ENTRY NOT DONE")
                Me.Operation_UOP.Focus()
                Exit Sub
            End If
        End If

        '*TOOL LIFE RG*
        If Me.ToolLife_Rg.Visible = True AndAlso Me.ToolLife_Rg.Enabled = True AndAlso Me.ToolLife_Rg.Text = "" Then
            MsgBox("TOOL LIFE IN ROUGHING NOT ENTERED", vbCritical, "ENTRY NOT DONE")
            Me.ToolLife_Rg.Focus()
            Exit Sub
        End If

        '*TOOL LIFE FINISHING*
        If Me.ToolLife_Fn.Visible = True AndAlso Me.ToolLife_Fn.Enabled = True AndAlso Me.ToolLife_Fn.Text = "" Then
            If Me.Type_SNo.Text = 14 Or Me.Type_SNo.Text = 15 Or Me.Type_SNo.Text = 16 Or Me.Type_SNo.Text = 18 Or
               Me.Type_SNo.Text = 19 Or Me.Type_SNo.Text = 20 Or Me.Type_SNo.Text = 21 Or Me.Type_SNo.Text = 26 Or
               InStr(1, UCase(Me.Tool_Type.Text), "DRILL") > 0 Or InStr(1, UCase(Me.Tool_Type.Text), "REAMER") > 0 Then
                MsgBox("TOOL LIFE NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.ToolLife_Fn.Focus()
                Exit Sub
            Else
                MsgBox("TOOL LIFE IN FINISHING NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.ToolLife_Fn.Focus()
                Exit Sub
            End If
        End If

        '*REGRIND*
        If Me.Regrind_Status.Visible = True AndAlso Me.Regrind_Status.Enabled = True AndAlso Me.Regrind_Status.Text = "" Then
            If Me.Type_SNo.Text = 19 Or Me.Type_SNo.Text = 20 Then
                MsgBox("THREAD HOLE TYPE NOT SELECTED FOR TAP", vbCritical, "ENTRY NOT DONE")
                Me.Regrind_Status.Focus()
                Exit Sub
            ElseIf Me.Type_SNo.Text = 27 Or Me.Type_SNo.Text = 28 Then
                MsgBox("INDEX STATUS NOT SELECTED FOR CUTTER / SHANK", vbCritical, "ENTRY NOT DONE")
                Me.Regrind_Status.Focus()
                Exit Sub
            Else
                MsgBox("REGRIND POSSIBLE STATUS NOT SELECTED FOR ITEM", vbCritical, "ENTRY NOT DONE")
                Me.Regrind_Status.Focus()
                Exit Sub
            End If
        End If

        '*TOOL SPEC - TOLERANCE*
        If Me.Tool_Spec_Tolerance.Visible = True AndAlso Me.Tool_Spec_Tolerance.Enabled = True AndAlso Me.Tool_Spec_Tolerance.Text = "" Then
            If Me.Type_SNo.Text = 15 Or Me.Type_SNo.Text = 25 Or UCase(Me.Tool_Type.Text) = "STEP DRILL" Then
                MsgBox("TOOL SPEC NOT ENTERED FOR THE TOOL", vbCritical, "ENTRY NOT DONE")
                Me.Tool_Spec_Tolerance.Focus()
                Exit Sub
            ElseIf Me.Type_SNo.Text = 17 Or UCase(Me.Tool_Type.Text) = "HOLEMILL" Then
                If MsgBox("TOOL SPEC NOT ENTERED FOR THE TOOL" & vbCrLf & vbCrLf &
                          "CLICK " & """Yes""" & " TO ENTER THE TOOL SPEC IF REQUIRED" & vbCrLf &
                          "CLICK " & """No""" & " TO CONTINUE WITHOUT ENTERING TOOL SPEC", vbQuestion + vbYesNo, "QUERY") = vbYes Then
                    Me.Tool_Spec_Tolerance.Focus()
                    Exit Sub
                End If
            ElseIf InStr(Me.Tool_Type.Text, "ISO") > 0 Then
                If MsgBox("TOOL SPEC NOT ENTERED FOR THE TOOL" & vbCrLf & vbCrLf &
                          "HINT : For ISO TYPE CUTTERS AND HOLDERS IT IS RECOMMEDNED TO ENTER THE ISO SPEC IN TOOL SPEC FOR BETTER REFERENCE IN FUTURE" &
                          "CLICK " & """Yes""" & " TO ENTER THE TOOL SPEC IF REQUIRED" & vbCrLf &
                          "CLICK " & """No""" & " TO CONTINUE WITHOUT ENTERING TOOL SPEC", vbQuestion + vbYesNo, "QUERY") = vbYes Then
                    Me.Tool_Spec_Tolerance.Focus()
                    Exit Sub
                End If
            ElseIf (Me.Type_SNo.Text = 18 Or Me.Type_SNo.Text = 19 Or Me.Type_SNo.Text = 20 Or InStr(1, UCase(Me.Tool_Type.Text), "THREAD") > 0) AndAlso
                    Me.Type_SNo.Text <> 32 Then
                MsgBox("THREAD TOLERANCE NOT SELECTED FOR THE TOOL", vbCritical, "ENTRY NOT DONE")
                Me.Tool_Spec_Tolerance.Focus()
                Exit Sub
            ElseIf Me.Type_SNo.Text = 22 Then
                MsgBox("RADIUS SIDE NOT SELECTED FOR T-SLOT TOOL", vbCritical, "ENTRY NOT DONE")
                Me.Tool_Spec_Tolerance.Focus()
                Exit Sub
            ElseIf Me.Type_SNo.Text = 24 Then
                MsgBox("DOVETAIL ANGLE NOT ENTERED FOR DOVETAIL TOOL", vbCritical, "ENTRY NOT DONE")
                Me.Tool_Spec_Tolerance.Focus()
                Exit Sub
            End If
        End If

        '*DRAWING REF*
        If Me.Dwg_Ref.Visible = True AndAlso Me.Dwg_Ref.Enabled = True AndAlso Me.Dwg_Ref.Text = "" Then
            If Me.Type_SNo.Text = 11 Or Me.Type_SNo.Text = 12 Or Me.Type_SNo.Text = 13 Or Me.Type_SNo.Text = 14 Or
               Me.Type_SNo.Text = 16 Or Me.Type_SNo.Text = 21 Or
               (Me.Type_SNo.Text = 35 And (UCase(Me.Tool_Type.Text) <> "STEP DRILL" And UCase(Me.Tool_Type.Text) <> "HOLEMILL" And UCase(Me.Tool_Type.Text) <> "THREADMILL")) Then

                If Me.Tool_Type.Text <> "" Then
                    If MsgBox("DRAWING INFO NOT ENTERED FOR New " & Me.Item_Type.Text & vbCrLf & vbCrLf &
                          "CLICK " & """Yes""" & " TO ENTER THE TOOL DRAWING DATA FOR New " & vbCrLf & Me.Item_Type.Text & " :  " & Me.Tool_Type.Text & " IF REQUIRED" & vbCrLf & vbCrLf &
                          "CLICK " & """No""" & " TO CONTINUE WITHOUT DRAWING INFO", vbQuestion + vbYesNo, "QUERY") = vbYes Then
                        Me.Dwg_Ref.Focus()
                        Exit Sub
                    End If
                Else
                    If MsgBox("DRAWING INFO NOT ENTERED FOR New " & Me.Item_Type.Text & vbCrLf & vbCrLf &
                              "CLICK " & """Yes""" & " TO ENTER THE TOOL DRAWING DATA FOR New " & vbCrLf & Me.Item_Type.Text & " IF REQUIRED" & vbCrLf & vbCrLf &
                              "CLICK " & """No""" & " TO CONTINUE WITHOUT ENTERING DRAWING INFO", vbQuestion + vbYesNo, "QUERY") = vbYes Then
                        Me.Dwg_Ref.Focus()
                        Exit Sub
                    End If
                End If

            ElseIf Me.Type_SNo.Text = 15 Or Me.Type_SNo.Text = 17 Or Me.Type_SNo.Text = 22 Or Me.Type_SNo.Text = 23 Or
                   Me.Type_SNo.Text = 24 Or Me.Type_SNo.Text = 25 Or Me.Type_SNo.Text = 26 Or Me.Type_SNo.Text = 31 Or
                   (Me.Type_SNo.Text = 35 AndAlso (UCase(Me.Tool_Type.Text) = "STEP DRILL" Or UCase(Me.Tool_Type.Text) = "HOLEMILL")) Then

                If Me.Tool_Type.Text <> "" Then
                    MsgBox("DRAWING INFO NOT ENTERED FOR THE ITEM" & vbCrLf & vbCrLf &
                           "DRAWING INFO ENTRY IS MANDATORY FOR New " & vbCrLf & Me.Item_Type.Text & " : " & Me.Tool_Type.Text & " !", vbCritical, "ENTRY NOT DONE")
                Else
                    MsgBox("DRAWING INFO NOT ENTERED FOR THE ITEM" & vbCrLf & vbCrLf &
                           "DRAWING INFO ENTRY IS MANDATORY FOR New " & vbCrLf & Me.Item_Type.Text & " !", vbCritical, "ENTRY NOT DONE")
                End If
                Me.Dwg_Ref.Focus()
                Exit Sub
            End If
        End If

        '*REMARKS*
        If Me.Remarks.Text = "" Then
            If Me.Tool_Type.Text <> "" Then
                If MsgBox("REMARKS NOT ENTERED FOR THE New " & Me.Item_Type.Text & vbCrLf & vbCrLf &
                          "CLICK " & """Yes""" & " TO ENTER ANY REMARKS FOR THE New " & vbCrLf & Me.Item_Type.Text & " : " & Me.Tool_Type.Text & vbCrLf & vbCrLf &
                          "CLICK " & """No""" & " TO CONTINUE WITHOUT REMARKS FOR THE New " & vbCrLf & Me.Item_Type.Text & " : " & Me.Tool_Type.Text, vbQuestion + vbYesNo, "QUERY") = vbYes Then
                    Me.Remarks.Focus()
                    Exit Sub
                End If
            Else
                If MsgBox("REMARKS NOT ENTERED FOR THE New " & Me.Item_Type.Text & vbCrLf & vbCrLf &
                          "CLICK " & """Yes""" & " TO ENTER ANY REMARKS FOR THE New " & vbCrLf & Me.Item_Type.Text & vbCrLf & vbCrLf &
                          "CLICK " & """No""" & " TO CONTINUE WITHOUT REMARKS FOR THE New " & vbCrLf & Me.Item_Type.Text, vbQuestion + vbYesNo, "QUERY") = vbYes Then
                    Me.Remarks.Focus()
                    Exit Sub
                End If
            End If
        End If

        '*CUTTER LIST / SCREW LIST
        If Me.Cutter_List.Visible = True AndAlso Me.Cutter_List.Enabled = True AndAlso Me.Cutter_List.Text = "" Then
            '***MAKE CODE TO IDENTIFY CUTTER OR SCREW NOT SELECTED FROM THE LIST AND RAISE ALARM
            If Me.Type_SNo.Text = 30 AndAlso Me.Cutter_List.SelectedItem = "" Then
                Select Case MessageBox.Show("BORING TOOLS SUITABLE FOR THE BORING BAR HAS NOT BEEN SELECTED. DO YOU CONTINUE?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    Case Windows.Forms.DialogResult.No
                        Me.Cutter_List.Focus()
                        Exit Sub
                End Select

            ElseIf (Me.Type_SNo.Text = 33 Or Me.Type_SNo.Text = 34) AndAlso Me.Cutter_List.SelectedItem = "" Then
                MsgBox("SUITABLE CUTTER / SHANK FOR THE INSERT HAS NOT BEEN SELECTED", vbCritical, "SELECTION NOT DONE")
                Me.Cutter_List.Focus()
                Exit Sub
            ElseIf Me.Type_SNo.Text = 36 AndAlso Me.Cutter_List.SelectedItem = "" Then
                MsgBox("SUITABLE CUTTER / SHANK FOR THE SCREW HAS NOT BEEN SELECTED", vbCritical, "SELECTION NOT DONE")
                Me.Cutter_List.Focus()
                Exit Sub
            ElseIf Me.Type_SNo.Text = 37 AndAlso Me.Cutter_List.SelectedItem = "" Then
                MsgBox("SUITABLE SCREW FOR THE KEY HAS NOT BEEN SELECTED", vbCritical, "SELECTION NOT DONE")
                Me.Cutter_List.Focus()
                Exit Sub
            ElseIf Me.Type_SNo.Text = 38 AndAlso Me.Cutter_List.SelectedItem = "" Then
                MsgBox("SUITABLE ITEM FOR THE SPARE HAS NOT BEEN SELECTED", vbCritical, "SELECTION NOT DONE")
                Me.Cutter_List.Focus()
                Exit Sub
            End If
        End If

        '*MOQ*
        If Me.MOQ.Visible = True AndAlso Me.MOQ.Enabled = True AndAlso Me.MOQ.Text = "" Then
            If Me.Type_SNo.Text = 33 Or Me.Type_SNo.Text = 34 Then
                MsgBox("MINIMUM PACKING QTY. NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.MOQ.Focus()
                Exit Sub
            Else
                MsgBox("MOQ NOT ENTERED", vbCritical, "ENTRY NOT DONE")
                Me.MOQ.Focus()
                Exit Sub
            End If
        End If

        '*MIN INVENTORY*
        If Me.Min_Inv.Visible = True AndAlso Me.Min_Inv.Enabled = True AndAlso Me.Min_Inv.Text = "" Then
            MsgBox("MIN INVETORY LEVEL REQUIRED NOT ENTERED", vbCritical, "ENTRY NOT DONE")
            Me.Min_Inv.Focus()
            Exit Sub
        End If

        '*LEAD TIME*
        If Me.Lead_Time.Visible = True AndAlso Me.Lead_Time.Enabled = True AndAlso Me.Lead_Time.Text = "" Then
            MsgBox("MIN LEAD TIME REQUIRED FOR PROCURING THE ITEM IS NOT NOT ENTERED", vbCritical, "ENTRY NOT DONE")
            Me.Lead_Time.Focus()
            Exit Sub
        End If
        '*Description*  Jagannath 25/03/2025
        If (Me.txtDescription.Text = "") Then
            MsgBox("DESCRIPTION NOT ENTERED", vbCritical, "ENTRY NOT DONE")
            Me.txtDescription.Focus()
            Exit Sub
        End If

        'Me.Close() 'TEMPORARY EXIT FOR TESTING OK BUTTON VALIDATIONS
        'Exit Sub 'TEMPORARY EXIT FOR TESTING OK BUTTON VALIDATIONS

        '**********************************     DB SIDE CODE START      ************************************
        ' madhu start
        MySqlConn = New MySqlConnection
        'MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=invtoolsFT;Pwd=vftni_t_sool"
        MySqlConn.ConnectionString = "Server=" & Server_Name & ";Database=" & DB & ";Uid=root;Pwd=root"
        Dim Reader As MySqlDataReader

        Try
            MySqlConn.Open()
            Dim Query As String

            '*ASSIGN SHORT CODES BASED ON FIELD VALUES BASED ON DATABASE COLUMN LIMITS
            Dim Units_Char As String 'FOR UNITS
            If UCase(Units.Text) = "METRIC" Then
                Units_Char = "M"
            Else
                Units_Char = "I"
            End If

            Dim Mfg_Code_Chr As String 'REMOVING DOUBLE SPACES IF ANY FROM MANUFACTURERS CODE
            Mfg_Code_Chr = Replace(Mfg_Code.Text, "  ", " ")

            Dim Neck_Type_Chr As Integer 'NECK TYPE CHANGED TO INTEGER
            Neck_Type_Chr = 0
            If Me.Neck_Type.Text = "Relieved Neck" Then
                Neck_Type_Chr = 1
            ElseIf Me.Neck_Type.Text = "Taper Neck" Then
                Neck_Type_Chr = 2
            ElseIf Me.Neck_Type.Text = "No Neck" Then
                Neck_Type_Chr = 3
            ElseIf Me.Neck_Type.Text = "Larger than Cutting Ø" Then
                Neck_Type_Chr = 4
            End If

            Dim Opr_Chr As String 'FOR OPERATION
            If UCase(Operation_UOP.Text) = "ROUGHING" Then
                Opr_Chr = "R"
            ElseIf UCase(Operation_UOP.Text) = "FINISHING" Then
                Opr_Chr = "F"
            ElseIf UCase(Operation_UOP.Text) = "COMMON" Then
                Opr_Chr = "C"
            Else
                Opr_Chr = Operation_UOP.Text
            End If

            Dim Regrind_Chr As String 'FOR REGRIND
            If UCase(Regrind_Status.Text) = "YES" Then
                Regrind_Chr = "Y"
            ElseIf UCase(Regrind_Status.Text) = "NO" Then
                Regrind_Chr = "N"
            Else
                Regrind_Chr = Regrind_Status.Text
            End If

            Dim Tool_Spec_Tolerance_Chr As String 'REMOVING DOUBLE SPACES IF ANY FROM TOOL SPEC TEXT
            Tool_Spec_Tolerance_Chr = Replace(Tool_Spec_Tolerance.Text, "  ", " ")

            Dim Dwg_Ref_Chr As String 'REMOVING DOUBLE SPACES IF ANY FROM DRAWING REF TEXT
            Dwg_Ref_Chr = Replace(Dwg_Ref.Text, "  ", " ")

            Dim Remarks_Chr As String 'REMOVING DOUBLE SPACES IF ANY FROM REMARKS TEXT
            Remarks_Chr = Replace(Remarks.Text, "  ", " ")

            Dim Selected_Cutter_List As String
            Selected_Cutter_List = ""
            If Me.Cutter_List.Visible = True Then
                For Each Item As Object In Me.Cutter_List.SelectedItems
                    Selected_Cutter_List = Selected_Cutter_List & (Item.ToString) & vbCrLf
                Next
            End If

            Dim Duplicate_Angle_HeadTool As Integer
            Duplicate_Angle_HeadTool = 0

            Dim Duplicate_UID As String
            Duplicate_UID = ""

            Dim Duplicate_Regl_Tool As Integer
            Duplicate_Regl_Tool = 0

            Dim Regl_Tool_Str As String
            If Me.Type_SNo.Text >= 11 And Me.Type_SNo.Text <= 17 Then
                Regl_Tool_Str = Me.Units.Text & "-" & Me.Item_Type.Text & "-" & Me.Cutting_Dia.Text & "-" & Me.CorRad.Text &
                                Me.Shank_Dia.Text & "-" & Me.Neck_Type.Text & "-" & Me.Neck_Len.Text & "-" & Me.Neck_Dia.Text &
                                Me.Total_Length.Text & "-" & Me.Tool_Matl.Text & "-" & Me.Make.Text & "-" & Me.Coating.Text
            End If

            Dim Ang_Tool_Str, Ang_UOM, Ang_Neck_Type As String
            Ang_Tool_Str = ""
            Ang_Neck_Type = ""
            Ang_UOM = ""

            '*CROSS CHECK MFG CODE + MAKE + {COATING IN CASE OF SPECIFIC TOOLS} + {NECK DIA & NECK LEN IN CASE OF SPECIFIC TOOLS}
            Query = "select * from settings_tools_master_list "
            SQLCmd = New MySqlCommand(Query, MySqlConn)
            Reader = SQLCmd.ExecuteReader
            While Reader.Read
                Dim sMfg_Code, sMake As String
                Dim sUOM, sCategory, sTool_Type, sCutting_Dia, sCorRad, sShank_Dia, sNoOf_Flutes, sNeck_Len As String
                Dim sNeck_Type, sNeck_Dia, sTotal_Len, sHelix_Angle_ThreadSpec, sTool_Matl, sCoating, sTool_Spec_Tolerance As String
                Dim sDwg_Ref As String

                Dim sUID = Reader.GetString("UID")
                If Mid(sUID, 6, 1) <> "0" Then
                    sMfg_Code = Reader.GetString("Mfg_Code")
                    sMake = Reader.GetString("Make")

                    If Replace(Me.Mfg_Code.Text, " ", "") = Replace(sMfg_Code, " ", "") And
                       Replace(Me.Make.Text, " ", "") = Replace(sMake, " ", "") Then 'MAIN IF LOOP FOR CROSS CHECKING

                        'End If

                        'FOR DEBUGGING ONLY
                        If sUID = 350006 Then
                            MsgBox("DEBUG POINT" & sUID)
                        End If

                        sUOM = Reader.GetString("UOM")
                        If sUOM = "M" Then
                            sUOM = "Metric"
                        ElseIf sUOM = "I" Then
                            sUOM = "Inch"
                        End If
                        sCategory = Reader.GetString("Category_Code")

                        'If IsDBNull(Reader.GetString("Tool_Type")) = False Then
                        If Reader.IsDBNull(4) = False Then
                            sTool_Type = Reader.GetString("Tool_Type")
                        Else
                            sTool_Type = ""
                        End If

                        If Reader.IsDBNull(6) = False Then
                            sCutting_Dia = Reader.GetString("Cutting_Dia")
                        Else
                            sCutting_Dia = ""
                        End If

                        If Reader.IsDBNull(7) = False Then
                            sCorRad = Reader.GetString("CorRad")
                        Else
                            sCorRad = ""
                        End If

                        If Reader.IsDBNull(8) = False Then
                            sShank_Dia = Reader.GetString("Shank_Dia")
                        Else
                            sShank_Dia = ""
                        End If

                        If Reader.IsDBNull(9) = False Then
                            sNoOf_Flutes = Reader.GetString("NoOf_Flutes")
                        Else
                            sNoOf_Flutes = ""
                        End If

                        If Reader.IsDBNull(14) = False Then
                            sTotal_Len = Reader.GetString("Total_Length")
                        Else
                            sTotal_Len = ""
                        End If

                        sHelix_Angle_ThreadSpec = ""
                        If Reader.IsDBNull(15) = False Then
                            If Reader.GetString("Helix_Angle_ThreadSpec") <> "|" Then
                                sHelix_Angle_ThreadSpec = Reader.GetString("Helix_Angle_ThreadSpec")
                            End If
                        End If

                        If Reader.IsDBNull(16) = False Then
                            sTool_Matl = Reader.GetString("Tool_Matl")
                        Else
                            sTool_Matl = ""
                        End If

                        If Reader.IsDBNull(24) = False Then
                            sTool_Spec_Tolerance = Reader.GetString("Tool_Spec_Tolerance")
                        Else
                            sTool_Spec_Tolerance = ""
                        End If

                        'NECK TYPE
                        sNeck_Type = ""
                        If Reader.IsDBNull(11) = False AndAlso
                        ((Me.Type_SNo.Text >= 11 And Me.Type_SNo.Text <= 26) And
                        (Mid(sUID, 1, 2) >= 11 And Mid(sUID, 1, 2) <= 26)) Or
                        (Me.Type_SNo.Text = 28 And Mid(sUID, 1, 2) = 28) Or
                        (Me.Type_SNo.Text = 30 And Mid(sUID, 1, 2) = 30) Or
                        (Me.Type_SNo.Text = 31 And Mid(sUID, 1, 2) = 31) Or
                        (Me.Type_SNo.Text = 35 And Mid(sUID, 1, 2) = 35) Then
                            sNeck_Type = Reader.GetString("Neck_Type")
                            If sNeck_Type = 1 Then
                                sNeck_Type = "Relieved Neck"
                            ElseIf sNeck_Type = 2 Then
                                sNeck_Type = "Taper Neck"
                            ElseIf sNeck_Type = 3 Then
                                sNeck_Type = "No Neck"
                            ElseIf sNeck_Type = 4 Then
                                sNeck_Type = "Larger than Cutting Ø"
                            End If
                        End If

                        'NECK LEN
                        sNeck_Len = ""
                        If Reader.IsDBNull(12) = False AndAlso
                       (Me.Type_SNo.Text <> 21 AndAlso Mid(sUID, 1, 2) <> 21) AndAlso
                       (Me.Type_SNo.Text <= 26 Or Me.Type_SNo.Text >= 32 Or Mid(sUID, 1, 2) <= 26 Or Mid(sUID, 1, 2) >= 32) AndAlso
                       (Me.Type_SNo.Text < 36 AndAlso Mid(sUID, 1, 2) < 36) Then
                            sNeck_Len = Reader.GetString("Neck_Len")
                        End If

                        'NECK DIA
                        sNeck_Dia = ""
                        If Reader.IsDBNull(13) = False AndAlso
                       Me.Type_SNo.Text <> 27 And Mid(sUID, 1, 2) <> 27 And
                       Me.Type_SNo.Text <> 33 And Mid(sUID, 1, 2) <> 33 And
                       Me.Type_SNo.Text <> 34 And Mid(sUID, 1, 2) <> 34 And
                       Me.Type_SNo.Text <> 36 And Mid(sUID, 1, 2) <> 36 And
                       Me.Type_SNo.Text <> 37 And Mid(sUID, 1, 2) <> 37 And
                       Me.Type_SNo.Text <> 38 And Mid(sUID, 1, 2) <> 38 Then
                            sNeck_Dia = Reader.GetString("Neck_Dia")
                        End If

                        'COATING
                        sCoating = ""
                        If Reader.IsDBNull(19) = False AndAlso
                        (Me.Type_SNo.Text <= 26 Or Me.Type_SNo.Text >= 33 Or Mid(sUID, 1, 2) <= 26 Or Mid(sUID, 1, 2) >= 33) AndAlso
                        Me.Type_SNo.Text <> 36 And Mid(sUID, 1, 2) <> 36 And
                        Me.Type_SNo.Text <> 37 And Mid(sUID, 1, 2) <> 37 And
                        Me.Type_SNo.Text <> 38 And Mid(sUID, 1, 2) <> 38 Then
                            sCoating = Reader.GetString("Coating")
                        End If

                        'DRAWING
                        sDwg_Ref = ""
                        If Reader.IsDBNull(28) = False Then
                            sDwg_Ref = Reader.GetString("Dwg_Ref")
                        End If

                        'FORM ANGLE HEAD TOOL STRING
                        If Mid(sUID, 1, 2) = "35" Then
                            If Reader.IsDBNull(11) = False Then
                                Ang_Neck_Type = Reader.GetString("Neck_Type")
                                If Ang_Neck_Type = 1 Then
                                    Ang_Neck_Type = "Relieved Neck"
                                ElseIf Ang_Neck_Type = 2 Then
                                    Ang_Neck_Type = "Taper Neck"
                                ElseIf Ang_Neck_Type = 3 Then
                                    Ang_Neck_Type = "No Neck"
                                ElseIf Ang_Neck_Type = 4 Then
                                    Ang_Neck_Type = "Larger than Cutting Ø"
                                End If
                            End If

                            If Ang_Neck_Type <> "No Neck" Then
                                Ang_Tool_Str = sUOM & "-" & Reader.GetString("Tool_Type") & "-" & Reader.GetString("Cutting_Dia") & "-" & Reader.GetString("CorRad") &
                                       Reader.GetString("Shank_Dia") & "-" & Ang_Neck_Type & "-" & Reader.GetString("Neck_Len") & "-" & Reader.GetString("Neck_Dia") &
                                       Reader.GetString("Total_Length") & "-" & Reader.GetString("Tool_Matl") & "-" & Reader.GetString("Make") & "-" & Reader.GetString("Coating")
                            Else
                                Ang_Tool_Str = sUOM & "-" & Reader.GetString("Tool_Type") & "-" & Reader.GetString("Cutting_Dia") & "-" & Reader.GetString("CorRad") &
                                       Reader.GetString("Shank_Dia") & "-" & Ang_Neck_Type & "-" & "" & "-" & "" &
                                       Reader.GetString("Total_Length") & "-" & Reader.GetString("Tool_Matl") & "-" & Reader.GetString("Make") & "-" & Reader.GetString("Coating")
                            End If
                        End If

                        '*SET DUPLICATE TOOL FLAG IN CASE 1
                        If Regl_Tool_Str <> "" AndAlso Regl_Tool_Str = Ang_Tool_Str Then
                            Duplicate_Regl_Tool = 1
                            Duplicate_UID = sUID
                        End If

                        '*VERIFICATION CODE START
                        If sUOM <> Me.Units.Text Then
                            MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE AND A DIFFERENT UNIT OF MEASUREMENT EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                           "UID Number : " & sUID & vbCrLf &
                           "Existing Unit Of Measurement : " & sUOM & vbCrLf &
                           "New Unit Of Measurement : " & Me.Units.Text & vbCrLf & vbCrLf &
                           "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE AND DIFFERENT UNIT OF MEASUREMENT !", vbCritical, "ERROR")
                            Reader.Dispose()
                            MySqlConn.Close()
                            Exit Sub

                        ElseIf sCategory <> Me.Category_Code.Text Then 'CATEGORY
                            MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE AND DIFFERENT CATEGORY CODE EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                               "UID Number : " & sUID & vbCrLf &
                               "Existing Category Code : " & sCategory & vbCrLf &
                               "New  Category Code : " & Me.Category_Code.Text & vbCrLf & vbCrLf &
                               "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE WITH DIFFERENT CATEGORY CODE !", vbCritical, "ERROR")
                            Reader.Dispose()
                            MySqlConn.Close()
                            Exit Sub

                            'TOOL TYPE IN NORMAL CASE
                        ElseIf Me.Tool_Type.Visible = True AndAlso Me.Tool_Type.Text <> "" AndAlso sTool_Type <> Me.Tool_Type.Text And Me.Type_SNo.Text <> 35 Then
                            MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT TOOL TYPE EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                               "UID Number : " & sUID & vbCrLf &
                               "Existing Tool Type : " & sTool_Type & vbCrLf &
                               "New Tool Type : " & Me.Tool_Type.Text & vbCrLf & vbCrLf &
                               "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE WITH DIFFERENT TOOL TYPE  !", vbCritical, "ERROR")
                            Reader.Dispose()
                            MySqlConn.Close()
                            Exit Sub

                            'TOOL TYPE IN ANGLE HEAD TOOLS CASE
                        ElseIf Me.Type_SNo.Text = 35 AndAlso
                           ((Mid(sUID, 1, 2) = 14 And Me.Tool_Type.Text = "Drill") Or
                           (Mid(sUID, 1, 2) = 15 And Me.Tool_Type.Text = "Step Drill") Or
                           (Mid(sUID, 1, 2) = 16 And Me.Tool_Type.Text = "Reamer") Or
                           (Mid(sUID, 1, 2) = 12 And Me.Tool_Type.Text = "Ballnose Endmill") Or
                           (Mid(sUID, 1, 2) = 13 And Me.Tool_Type.Text = "Corner Radius Endmill") Or
                           (Mid(sUID, 1, 2) = 11 And Me.Tool_Type.Text = "Flat Endmill") Or
                           (Mid(sUID, 1, 2) = 17 And Me.Tool_Type.Text = "Holemill")) Then
                            Duplicate_Angle_HeadTool = 0
                            If MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE AND SAME SPECS EXISTS IN THE MASTER DATA BASE AS A REGULAR TOOL !" & vbCrLf & vbCrLf &
                               "UID Number : " & sUID & vbCrLf & vbCrLf &
                               "DO YOU WANT TO CREATE THE SAME TOOL AS AN ANGLE HEAD TOOL ?" & vbCrLf & vbCrLf &
                                       "CLICK " & """Yes""" & " TO CONTINUE ENTERING THE NEW TOOL EXCLUSIVELY AS AN ANGLE HEAD TOOL" & vbCrLf & vbCrLf &
                                       "CLICK " & """No""" & " TO STOP THE NEW TOOL CREATION TASK", vbQuestion + vbYesNo, "QUERY") = vbNo Then
                                Reader.Dispose()
                                MySqlConn.Close()
                                Exit Sub
                            End If
                            Duplicate_Angle_HeadTool = 1
                            Duplicate_UID = sUID

                        ElseIf Me.Cutting_Dia.Visible = True AndAlso sCutting_Dia <> "" AndAlso sCutting_Dia <> 0 AndAlso sCutting_Dia <> Me.Cutting_Dia.Text Then 'CUTTING DIA
                            MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT CUTTING DIAMETER EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                               "UID Number : " & sUID & vbCrLf &
                               "Existing Cutting Dia : " & sCutting_Dia & vbCrLf &
                               "New Cutting Dia : " & Me.Cutting_Dia.Text & vbCrLf & vbCrLf & "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE WITH SAME CUTTING DIAMETER !", vbCritical, "ERROR")
                            Reader.Dispose()
                            MySqlConn.Close()
                            Exit Sub

                        ElseIf Me.CorRad.Visible = True AndAlso sCorRad <> "" AndAlso sCorRad <> Me.CorRad.Text AndAlso Me.CorRad.Text <> "" Then 'CORNER RADIUS / LIP ANGLE / THREAD TYPE
                            If Me.Type_SNo.Text = 14 Or Me.Type_SNo.Text = 15 Or InStr(UCase(Me.Tool_Type.Text), "DRILL") > 0 Then
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT LIP ANGLE EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                               "UID Number : " & sUID & vbCrLf &
                               "Existing Lip Angle : " & sCorRad & vbCrLf &
                               "New Lip Angle : " & Me.CorRad.Text & vbCrLf & vbCrLf &
                               "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE WITH BUT DIFFERENT LIP ANGLE !", vbCritical, "ERROR")
                            ElseIf Me.Type_SNo.Text = 18 Or Me.Type_SNo.Text = 19 Or Me.Type_SNo.Text = 20 Or InStr(UCase(Me.Tool_Type.Text), "THREAD") > 0 Then
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT THREAD TYPE EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                   "UID Number : " & sUID & vbCrLf &
                                   "Existing Thread Type : " & sCorRad & vbCrLf &
                                   "New Thread Type : " & Me.CorRad.Text & vbCrLf & vbCrLf &
                                   "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT THREAD TYPE !", vbCritical, "ERROR")
                            ElseIf Me.Type_SNo.Text = 21 Then
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT CHAMFER ANGLE EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                   "UID Number : " & sUID & vbCrLf &
                                   "Existing Chamfer Angle : " & sCorRad & vbCrLf &
                                   "New Chamfer Angle : " & Me.CorRad.Text & vbCrLf & vbCrLf &
                                   "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT CHAMFER ANGLE !", vbCritical, "ERROR")
                            ElseIf Me.Type_SNo.Text = 29 Or Me.Type_SNo.Text = 31 Or Me.Type_SNo.Text = 40 Then
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT MIN BORE DIA EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                   "UID Number : " & sUID & vbCrLf &
                                   "Existing Min Bore : " & sCorRad & vbCrLf &
                                   "New Min Bore : " & Me.CorRad.Text & vbCrLf & vbCrLf &
                                   "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT MIN BORE DIA !", vbCritical, "ERROR")
                            Else
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT CORNER RADIUS EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                   "UID Number : " & sUID & vbCrLf &
                                   "Existing Corner Radius : " & sCorRad & vbCrLf &
                                   "New Corner Radius : " & Me.CorRad.Text & vbCrLf & vbCrLf &
                                   "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT CORNER RADIUS !", vbCritical, "ERROR")
                            End If
                            Reader.Dispose()
                            MySqlConn.Close()
                            Exit Sub

                        ElseIf Me.Shank_Dia.Visible = True AndAlso sShank_Dia <> "" AndAlso sShank_Dia <> Me.Shank_Dia.Text Then 'SHANK DIA

                            If Me.Type_SNo.Text = 27 Then 'SHELL MILL
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT LOCATING BORE DIAMETER EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                "UID Number : " & sUID & vbCrLf &
                                "Existing Bore Dia : " & sShank_Dia & vbCrLf &
                                "New Bore Dia : " & Me.Shank_Dia.Text & vbCrLf & vbCrLf &
                                "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT LOCATING BORE DIAMETER !", vbCritical, "ERROR")
                                Reader.Dispose()
                                MySqlConn.Close()
                                Exit Sub
                            ElseIf Me.Type_SNo.Text = 32 And InStr(UCase(Me.Tool_Type.Text), "EXTERNAL") > 0 Then 'EXTERNAL TURNING
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT SHANK HEIGHT EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                "UID Number : " & sUID & vbCrLf &
                                "Existing Shank Height : " & sShank_Dia & vbCrLf &
                                "New Shank Height : " & Me.Shank_Dia.Text & vbCrLf & vbCrLf &
                               "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT SHANK HEIGHT !", vbCritical, "ERROR")
                                Reader.Dispose()
                                MySqlConn.Close()
                                Exit Sub
                            Else
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT SHANK DIAMETER EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                "UID Number : " & sUID & vbCrLf &
                                "Existing Shank Dia : " & sShank_Dia & vbCrLf &
                                "New Shank Dia : " & Me.Shank_Dia.Text & vbCrLf & vbCrLf &
                               "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT SHANK DIAMETER !", vbCritical, "ERROR")
                                Reader.Dispose()
                                MySqlConn.Close()
                                Exit Sub
                            End If

                        ElseIf Me.NoOf_Flutes.Visible = True AndAlso sNoOf_Flutes <> "" AndAlso sNoOf_Flutes <> Me.NoOf_Flutes.Text Then 'NO. OF FLUTES
                            If Me.Type_SNo.Text = 27 Or Me.Type_SNo.Text = 28 Or Me.Type_SNo.Text = 31 Then
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT NUMBER OF INSERT POCKETS EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                "UID Number : " & sUID & vbCrLf &
                                "Existing Number of Flutes : " & sNoOf_Flutes & vbCrLf &
                                "New Number of Flutes : " & Me.NoOf_Flutes.Text & vbCrLf & vbCrLf & "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT NUMBER OF INSERT POCKETS !", vbCritical, "ERROR")
                                Reader.Dispose()
                                MySqlConn.Close()
                                Exit Sub
                            ElseIf Me.Type_SNo.Text = 33 Then 'INDEXABLE INSERTS
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT NUMBER OF INDEXINGS EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                "UID Number : " & sUID & vbCrLf &
                                "Existing Number of Indexings : " & sNoOf_Flutes & vbCrLf &
                                "New Number of Indexings : " & Me.NoOf_Flutes.Text & vbCrLf & vbCrLf & "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT NUMBER OF INDEXINGS !", vbCritical, "ERROR")
                                Reader.Dispose()
                                MySqlConn.Close()
                                Exit Sub
                            ElseIf Me.Type_SNo.Text = 34 Then 'NON INDEXABLE INSERTS
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT NUMBER OF CUTTING EDGES EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                "UID Number : " & sUID & vbCrLf &
                                "Existing Number of Cutting Edges : " & sNoOf_Flutes & vbCrLf &
                                "New Number of Cutting Edges : " & Me.NoOf_Flutes.Text & vbCrLf & vbCrLf &
                                "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT NUMBER OF CUTTING EDGES !", vbCritical, "ERROR")
                                Reader.Dispose()
                                MySqlConn.Close()
                                Exit Sub
                            Else
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT NUMBER OF FLUTES EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                "UID Number : " & sUID & vbCrLf &
                                "Existing Number of Flutes : " & sNoOf_Flutes & vbCrLf &
                                "New Number of Flutes : " & Me.NoOf_Flutes.Text & vbCrLf & vbCrLf & "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT NUMBER OF FLUTES !", vbCritical, "ERROR")
                                Reader.Dispose()
                                MySqlConn.Close()
                                Exit Sub
                            End If

                        ElseIf Me.Total_Length.Visible = True AndAlso sTotal_Len <> "" AndAlso sTotal_Len <> Me.Total_Length.Text Then 'TOTAL LENGTH
                            MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT TOTAL LENGTH EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                "UID Number : " & sUID & vbCrLf &
                                "Existing Total Length : " & sTotal_Len & vbCrLf &
                                "New Total Length : " & Me.Total_Length.Text & vbCrLf & vbCrLf &
                                "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT TOTAL LENGTH !", vbCritical, "ERROR")
                            Reader.Dispose()
                            MySqlConn.Close()
                            Exit Sub

                        ElseIf Me.Helix_Angle_ThreadSpec.Visible = True AndAlso sHelix_Angle_ThreadSpec <> "" AndAlso sHelix_Angle_ThreadSpec <> Me.Helix_Angle_ThreadSpec.Text Then 'Helix_Angle_ThreadSpec
                            If Me.Type_SNo.Text = 18 Or Me.Type_SNo.Text = 19 Or Me.Type_SNo.Text = 20 Or InStr(UCase(Me.Tool_Type.Text), "THREAD") > 0 Then
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT THREAD SPEC EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                "UID Number : " & sUID & vbCrLf &
                                "Existing Thread Spec : " & sHelix_Angle_ThreadSpec & vbCrLf &
                                "New Thread Spec : " & Me.Helix_Angle_ThreadSpec.Text & vbCrLf & vbCrLf &
                                "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT THREAD SPEC !", vbCritical, "ERROR")
                            Else
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT HELIX ANGLE EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                "UID Number : " & sUID & vbCrLf &
                                "Existing Helix Angle : " & sHelix_Angle_ThreadSpec & vbCrLf &
                                "New Helix Angle : " & Me.Helix_Angle_ThreadSpec.Text & vbCrLf & vbCrLf &
                                "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT HELIX ANGLE !", vbCritical, "ERROR")
                            End If
                            Reader.Dispose()
                            MySqlConn.Close()
                            Exit Sub

                        ElseIf Me.Tool_Matl.Visible = True AndAlso sTool_Matl <> "" AndAlso sTool_Matl <> Me.Tool_Matl.Text Then 'TOOL MATERIAL
                            If Me.Type_SNo.Text = 27 Then
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT CUTTER MATERIAL EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                    "UID Number : " & sUID & vbCrLf &
                                    "Existing Cutter Material : " & sTool_Matl & vbCrLf &
                                    "New Cutter Material : " & Me.Tool_Matl.Text & vbCrLf & vbCrLf &
                                    "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT CUTTER MATERIAL !", vbCritical, "ERROR")
                                Reader.Dispose()
                                MySqlConn.Close()
                                Exit Sub
                            ElseIf Me.Type_SNo.Text = 26 Or (Me.Type_SNo.Text >= 28 And Me.Type_SNo.Text <= 32) Then
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT SHANK MATERIAL EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                    "UID Number : " & sUID & vbCrLf &
                                    "Existing Shank Material : " & sTool_Matl & vbCrLf &
                                    "New Shank Material : " & Me.Tool_Matl.Text & vbCrLf & vbCrLf &
                                    "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT SHANK MATERIAL !", vbCritical, "ERROR")
                                Reader.Dispose()
                                MySqlConn.Close()
                                Exit Sub
                            Else
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT TOOL MATERIAL EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                    "UID Number : " & sUID & vbCrLf &
                                    "Existing Tool Material : " & sTool_Matl & vbCrLf &
                                    "New Tool Material : " & Me.Tool_Matl.Text & vbCrLf & vbCrLf &
                                    "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT TOOL MATERIAL !", vbCritical, "ERROR")
                                Reader.Dispose()
                                MySqlConn.Close()
                                Exit Sub
                            End If


                        ElseIf Me.Coating.Visible = True AndAlso sCoating <> "" AndAlso sCoating <> Me.Coating.Text Then 'COATING
                            If (sNeck_Len = "" AndAlso sNeck_Dia = "") OrElse
                           ((sNeck_Len <> "" AndAlso sNeck_Len = Me.Neck_Len.Text) AndAlso
                           (sNeck_Dia <> "" AndAlso sNeck_Dia = Me.Neck_Dia.Text)) Then
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT COATING EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                "UID Number : " & sUID & vbCrLf &
                                "Existing Coating : " & sCoating & vbCrLf &
                                "New Coating : " & Me.Coating.Text & vbCrLf & vbCrLf &
                                "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT COATING !", vbCritical, "ERROR")
                                Reader.Dispose()
                                MySqlConn.Close()
                                Exit Sub
                            End If

                        ElseIf Me.Tool_Spec_Tolerance.Visible = True AndAlso sTool_Spec_Tolerance <> "" AndAlso sTool_Spec_Tolerance <> Me.Tool_Spec_Tolerance.Text AndAlso
                          (sTool_Spec_Tolerance <> "NIL" AndAlso Me.Tool_Spec_Tolerance.Text <> "") Then 'Tool_Spec_Tolerance
                            If Me.Type_SNo.Text = 18 Or Me.Type_SNo.Text = 19 Or Me.Type_SNo.Text = 20 Or InStr(UCase(Me.Tool_Type.Text), "THREAD") > 0 Then
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT THREAD TOLERANCE EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                "UID Number : " & sUID & vbCrLf &
                                "Existing Thread Tolerance : " & sTool_Spec_Tolerance & vbCrLf &
                                "New Thread Tolerance : " & Me.Tool_Spec_Tolerance.Text & vbCrLf & vbCrLf &
                                "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT THREAD TOLERANCE  !", vbCritical, "ERROR")
                            ElseIf Me.Type_SNo.Text = 15 Or InStr(UCase(Me.Tool_Type.Text), "STEP DRILL") > 0 Then
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT TOOL SPEC EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                "UID Number : " & sUID & vbCrLf &
                                "Existing Tool Specs : " & sTool_Spec_Tolerance & vbCrLf &
                                "New Tool Specs : " & Me.Tool_Spec_Tolerance.Text & vbCrLf & vbCrLf &
                                "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT TOOL SPEC !", vbCritical, "ERROR")
                            ElseIf Me.Type_SNo.Text = 22 Then
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT CORNER RADIUS SIDE EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                "UID Number : " & sUID & vbCrLf &
                                "Existing Corner Radius Side : " & sTool_Spec_Tolerance & vbCrLf &
                                "New Corner Radius Side : " & Me.Tool_Spec_Tolerance.Text & vbCrLf & vbCrLf &
                                "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT CORNER RADIUS SIDE !", vbCritical, "ERROR")
                            ElseIf Me.Type_SNo.Text = 24 Then
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT DOVETAIL ANGLE EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                "UID Number : " & sUID & vbCrLf &
                                "Existing Dovetail Angle : " & sTool_Spec_Tolerance & vbCrLf &
                                "New Dovetail Angle : " & Me.Tool_Spec_Tolerance.Text & vbCrLf & vbCrLf &
                               "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT DOVETAIL ANGLE !", vbCritical, "ERROR")
                            ElseIf Me.Type_SNo.Text = 31 Then
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT SPINDLE TAPER INTERFACE EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                "UID Number : " & sUID & vbCrLf &
                                "Existing Spindle Taper Interface : " & sTool_Spec_Tolerance & vbCrLf &
                                "New Spindle Taper Interface : " & Me.Tool_Spec_Tolerance.Text & vbCrLf & vbCrLf &
                                "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT SPINDLE TAPER INTERFACE !", vbCritical, "ERROR")

                            ElseIf sDwg_Ref <> "" AndAlso sDwg_Ref <> Me.Dwg_Ref.Text Then 'DRAWING REF DIFFERENT
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT DRAWING NUMBER EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                "UID Number : " & sUID & vbCrLf &
                                "Existing Drawing Ref : " & sDwg_Ref & vbCrLf &
                                "New Drawing Ref : " & Me.Dwg_Ref.Text & vbCrLf & vbCrLf &
                                "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT DRAWING NUMBER !", vbCritical, "ERROR")
                                Reader.Dispose()
                                MySqlConn.Close()
                                Exit Sub

                            Else
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE BUT DIFFERENT TOOL SPEC EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                "UID Number : " & sUID & vbCrLf &
                                "Existing Tool Specs : " & sTool_Spec_Tolerance & vbCrLf &
                                "New Tool Specs : " & Me.Tool_Spec_Tolerance.Text & vbCrLf & vbCrLf &
                               "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE BUT DIFFERENT TOOL SPEC !", vbCritical, "ERROR")
                            End If
                            Reader.Dispose()
                            MySqlConn.Close()
                            Exit Sub
                        End If

                    ElseIf Replace(Me.Make.Text, " ", "") = Replace(sMake, " ", "") Then 'IFELSE LOOP FOR CROSS CHECKING ONLY MAKE AND OTHER PARAMS

                        'DRAWING
                        sDwg_Ref = ""
                        If Reader.IsDBNull(28) = False Then
                            sDwg_Ref = Reader.GetString("Dwg_Ref")
                        End If

                        If sDwg_Ref <> "" AndAlso sDwg_Ref = Me.Dwg_Ref.Text Then 'DRAWING REF SAME
                            MsgBox("AN ITEM WITH SAME MAKE AND SAME DRAWING NUMBER EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                            "UID Number : " & sUID & vbCrLf &
                            "Existing Drawing Ref : " & sDwg_Ref & vbCrLf &
                            "New Drawing Ref : " & Me.Dwg_Ref.Text & vbCrLf & vbCrLf &
                            "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MAKE AND SAME DRAWING NUMBER !", vbCritical, "ERROR")
                            Reader.Dispose()
                            MySqlConn.Close()
                            Exit Sub
                        End If

                    End If

                    'sMfg_Code <> Nothing AndAlso sMake <> Nothing AndAlso 

                    '*CASE WHERE NECK TYPE / NECK DIA / NECK LEN ALONE CHANGES FOR RELEVANT TYPE OF ITEMS
                    If sNeck_Type <> "" Then '1
                        If (Me.Type_SNo.Text >= 11 And Me.Type_SNo.Text <= 26) Or Me.Type_SNo.Text = 28 Or Me.Type_SNo.Text = 30 Or
                        Me.Type_SNo.Text = 31 Or Me.Type_SNo.Text = 35 Then '2

                            'CASE OF INTRODUCING NECK TYPE
                            If sNeck_Type = "No Neck" AndAlso (Replace(Mfg_Code_Chr, " ", "") = Replace(sMfg_Code, " ", "") AndAlso
                           sMake = Me.Make.Text AndAlso sCoating = Me.Coating.Text) AndAlso
                           (Me.Neck_Len.Text <> "" Or Me.Neck_Dia.Text <> "") Then '3

                                If MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE AND SAME COATING EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                   "UID Number : " & sUID & vbCrLf & vbCrLf &
                                   "ONLY CHANGE IS INTRODUCTION OF NECK LENGTH AND NECK DIAMETER !" & vbCrLf & vbCrLf &
                                   "CLICK " & """Yes""" & " TO CONTINUE ENTERING A NEW TOOL INTO DATA BASE WITH ONLY EITHER OF THESE CHANGES" & vbCrLf &
                                   "CLICK " & """No""" & " TO STOP THE NEW TOOL CREATION TASK ?", vbQuestion + vbYesNo, "QUERY") = vbNo Then '4
                                    Reader.Dispose()
                                    MySqlConn.Close()
                                    Exit Sub
                                End If

                                'CASE OF NO NECK REPEAT
                            ElseIf sNeck_Type = "No Neck" AndAlso (Replace(Mfg_Code_Chr, " ", "") = Replace(sMfg_Code, " ", "") AndAlso
                                    sMake = Me.Make.Text AndAlso sCoating = Me.Coating.Text) AndAlso
                                    (Me.Neck_Len.Text = "" And Me.Neck_Dia.Text = "") Then
                                MsgBox("AN ITEM WITH SAME MANUFACTURING CODE AND SAME MAKE EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                           "UID Number : " & sUID & vbCrLf & vbCrLf &
                           "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE AND SIMILAR SPECIFICATIONS !", vbCritical, "ITEM EXISTS ERROR")
                                Reader.Dispose()
                                MySqlConn.Close()
                                Exit Sub

                                'CASE OF DIFFERENT NECK TYPES BUT CHANGE IN NECK PARAMETERS
                            ElseIf sNeck_Type <> "No Neck" AndAlso (Replace(Mfg_Code_Chr, " ", "") = Replace(sMfg_Code, " ", "") AndAlso
                                   sMake = Me.Make.Text AndAlso sCoating = Me.Coating.Text) AndAlso
                                   (sNeck_Len <> Me.Neck_Len.Text Or sNeck_Dia <> Me.Neck_Dia.Text) Then
                                If MsgBox("AN ITEM WITH SAME MANUFACTURING CODE, SAME MAKE AND SAME COATING EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                                    "UID Number : " & sUID & vbCrLf & vbCrLf &
                                    "ONLY CHANGE IS NECK LENGTH OR NECK DIAMETER !" & vbCrLf & vbCrLf &
                                    "CLICK " & """Yes""" & " TO CONTINUE ENTERING A NEW TOOL INTO DATA BASE WITH ONLY EITHER OF THESE CHANGES" & vbCrLf &
                                    "CLICK " & """No""" & " TO STOP THE NEW TOOL CREATION TASK ?", vbQuestion + vbYesNo, "QUERY") = vbNo Then
                                    Reader.Dispose()
                                    MySqlConn.Close()
                                    Exit Sub
                                End If
                            End If
                        End If

                    Else
                        If (Replace(Mfg_Code_Chr, " ", "") = Replace(sMfg_Code, " ", "") AndAlso sMake = Me.Make.Text) And Mid(sUID, 1, 2) <> 35 And Duplicate_Angle_HeadTool = 0 Then
                            MsgBox("AN ITEM WITH SAME MANUFACTURING CODE AND SAME MAKE EXISTS IN THE MASTER DATA BASE !" & vbCrLf & vbCrLf &
                               "UID Number : " & sUID & vbCrLf & vbCrLf &
                               "IT IS NOT PERMITTED TO MAKE ANOTHER ITEM ENTRY WITH THE SAME MANUFACTURER CODE AND MAKE AND SIMILAR SPECIFICATIONS !", vbCritical, "ITEM EXISTS ERROR")
                            Reader.Dispose()
                            MySqlConn.Close()
                            Exit Sub
                        End If
                    End If
                End If
            End While
            Reader.Dispose()
            '*VERIFICATION CODE END

            '*MUTIPLYING TOOL LIFE WITH NUMBER OF EDGES FOR INDEXABLE INSERTS
            Dim Tool_Life_Rough, Tool_Life_Fin As String
            Tool_Life_Rough = "0"
            Tool_Life_Fin = "0"
            If Me.Type_SNo.Text = 33 Then
                If ToolLife_Rg.Text <> "0" Then
                    Tool_Life_Rough = (CInt(IIf(ToolLife_Rg.Text = "", "0", ToolLife_Rg.Text)) * NoOf_Flutes.Text)
                End If
                If ToolLife_Fn.Text <> "0" Then
                    Tool_Life_Fin = (CInt(IIf(ToolLife_Fn.Text = "", "0", ToolLife_Fn.Text)) * NoOf_Flutes.Text)
                End If
            Else
                Tool_Life_Rough = IIf(ToolLife_Rg.Text = "", "0", ToolLife_Rg.Text)
                Tool_Life_Fin = IIf(ToolLife_Fn.Text = "", "0", ToolLife_Fn.Text)
            End If

            Dim UpdateRecord As Integer
            Dim EditItemId As Integer
            If (Modules.General.Chk_Rec_Exist("Select EditItemId from Temp_SpecialTools") = True) Then
                UpdateRecord = 1  'For updating existing record
                EditItemId = Modules.General.Retrieve_Id("Select EditItemId from Temp_SpecialTools")
            End If

            '*MY SQL DATA ENTRY FUNCTION FOR CREATING TOOL IN THE MASTER DATA BASE
            Query = "call create_tools_masterlist('" &
                Type_SNo.Text & " ', '" &
                Tool_Code.Text & "', '" &
                Category_Code.Text & "', '" &
                Units_Char & "', '" &
                Tool_Type.Text & " ',  '" &
                Mfg_Code_Chr & "', " &
                IIf(Cutting_Dia.Text = "", "0", Cutting_Dia.Text) & ",'" &
                IIf(CorRad.Text = "", "0", CorRad.Text) & "'," &
                IIf(Shank_Dia.Text = "", "0", Shank_Dia.Text) & ", " &
                IIf(NoOf_Flutes.Text = "", "0", NoOf_Flutes.Text) & "," &
                IIf(Flute_Len.Text = "", "0", Flute_Len.Text) & ", '" &
                Neck_Type_Chr & "', " &
                IIf(Neck_Len.Text = "", "0", Neck_Len.Text) & "," &
                IIf(Neck_Dia.Text = "", "0", Neck_Dia.Text) & ", " &
                IIf(Total_Length.Text = "", "0", Total_Length.Text) & ",'" &
                Helix_Angle_ThreadSpec.Text & "','" &
                Tool_Matl.Text & "','" &
                Make.Text & "','" &
                Matl_Geom.Text & "','" &
                Coating.Text & "','" &
                Opr_Chr & "'," &
                IIf(Tool_Life_Rough = "", "0", Tool_Life_Rough) & "," &
                IIf(Tool_Life_Fin = "", "0", Tool_Life_Fin) & ",'" &
                Regrind_Chr & "','" &
                Tool_Spec_Tolerance_Chr & "'," &
                MOQ.Text & "," &
                Min_Inv.Text & "," &
                Lead_Time.Text & ", '" &
                Dwg_Ref_Chr & "','" &
                Remarks_Chr & "','" &
                Selected_Cutter_List & "','" &
                Project_Code.Text & "','" &
                MainForm.EID_Label.Text & "', " &
                UpdateRecord & ", " &
                EditItemId & " " &
            ")"

            SQLCmd = New MySqlCommand(Query, MySqlConn)
            Reader = SQLCmd.ExecuteReader
            Reader.Dispose()

            Dim New_UID As String
            New_UID = ""
            '*VERIFY ITEM CREATION IN DB
            Query = "select * from result_table "
            SQLCmd = New MySqlCommand(Query, MySqlConn)
            Reader = SQLCmd.ExecuteReader
            While Reader.Read
                Dim sResult = Reader.GetString("data_exist")
                Dim sUID = Reader.GetString("uid")
                Dim sCreated_date = Reader.GetString("created_date")
                New_UID = sUID
                'Reader.Dispose()
                If Convert.ToBoolean(sResult) = False Then
                    MsgBox("NEW ITEM CREATED !" & vbCrLf & vbCrLf &
                           "UID Number : " & sUID, vbExclamation, "SUCCESS")
                    

                ElseIf Convert.ToBoolean(sResult) = True Then
                    MsgBox("AN ITEM WITH SIMILAR SPECIFICATIONS ALREADY EXISTS IN THE DATA BASE !" & vbCrLf & vbCrLf &
                   "UID Number :  " & sUID & vbCrLf &
                   "Created On : " & sCreated_date, vbCritical, "ERROR")

                End If

                If UpdateRecord = 0 Then
                    If (Modules.General.Retrieve_Boolean("Select EnquiryOrItemMaster from Temp_SpecialTools") = False) Then
                        'Write Data to EnquiryItem table of ERP. Jagannath 11/03/2019
                        Dim ItemId, CategoryCode As Integer
                        Dim ItemCode, ItemName As String
                        Dim RefMakeId As Integer
                        ItemId = Modules.General.Get_New_Id("EnquiryItem", "ItemId")
                        ItemCode = Modules.General.Retrieve_Name("Select CONCAT(AID, '/' ,Mfg_Code) from tools_master_list Where UID=" & sUID)
                        'ItemName = ItemCode.Substring(0, 2) & "/" & Cutting_Dia.Text & "/" & CorRad.Text & "/" & Flute_Len.Text & "/" & NoOf_Flutes.Text & "/" & Total_Length.Text
                        ItemName = txtDescription.Text
                        RefMakeId = Modules.General.Retrieve_Id("Select eid from Settings_Make Where Make='" & Make.Text & "'")
                        CategoryCode = Modules.General.Retrieve_Id("Select CategoryCode from Category Where CategoryName Like '%Special Tools%'")

                        Modules.General.Insert_Update_Delete("Insert Into EnquiryItem (ItemId,ItemCode,ItemName,CategoryCode,MeasureUnit,CompanyId)" &
                                                         " Values (" & ItemId & ",'" & ItemCode & "','" & ItemName & "'," & CategoryCode & ",'Nos'" & ",1" & ")")
                        Modules.General.Insert_Update_Delete("Update tools_master_list Set EnquiryItemId =" & ItemId & ",EnquiryOrItemMaster=" & 0 & ",Spec='" & txtSpec.Text & "' Where UID=" & sUID)
                        Modules.General.Insert_Update_Delete("Update temp_specialtools Set NewEnqiryItemId =" & ItemId)
                        'End of Write Data to EnquiryItem
                    Else
                        'Write Data to Item table of ERP. Jagannath 04/12/2019
                        Dim ItemId, CategoryCode, FTcodeInt As Integer
                        Dim ItemCode, ItemName, FTCode As String
                        Dim RefMakeId As Integer

                        ItemId = Modules.General.Get_New_Id("Item", "ItemId")
                        ItemCode = Modules.General.Retrieve_Name("Select CONCAT(AID, '/' ,Mfg_Code) from tools_master_list Where UID=" & sUID)
                        'ItemName = ItemCode.Substring(0, 2) & "/" & Cutting_Dia.Text & "/" & CorRad.Text & "/" & Flute_Len.Text & "/" & NoOf_Flutes.Text & "/" & Total_Length.Text
                        ItemName = txtDescription.Text
                        RefMakeId = Modules.General.Retrieve_Id("Select eid from Settings_Make Where Make='" & Make.Text & "'")
                        CategoryCode = Modules.General.Retrieve_Id("Select CategoryCode from Temp_SpecialTools")
                        FTCode = Modules.General.Retrieve_Name("Select FTCode from Temp_SpecialTools")
                        FTcodeInt = Convert.ToInt32(FTCode)
                        'FTCode = FTCode.Substring(3, FTCode.Length - 3) 'Eliminate first  chars
                        Modules.General.Insert_Update_Delete("Insert Into Item (ItemId,ItemCode,ItemName,CategoryCode,MeasureUnit,CompanyId,FTCode,RefMakeId)" &
                                                         " Values (" & ItemId & ",'" & ItemCode & "','" & ItemName & "'," & CategoryCode & ",'Nos'" & ",1," & FTcodeInt & "," & RefMakeId & ")")
                        Modules.General.Insert_Update_Delete("Update tools_master_list Set EnquiryItemId =" & ItemId & ",EnquiryOrItemMaster=" & 1 & ",Spec='" & txtSpec.Text & "' Where UID=" & sUID)
                        'Modules.General.Insert_Update_Delete("Insert into temp_specialtools (NewEnqiryItemId) Values (" & ItemId & ")")
                        'End of Write Data to EnquiryItem
                        Modules.General.Insert_Update_Delete("Delete from Temp_SpecialTools")
                    End If
                ElseIf UpdateRecord = 1 Then
                    'For Updating in ItemMaster Jagannath 07/07/2020
                    If (Modules.General.Retrieve_Boolean("Select EnquiryOrItemMaster from Temp_SpecialTools") = False) Then
                        'Write Data to EnquiryItem table of ERP. Jagannath 11/03/2019
                        Dim ItemId, CategoryCode As Integer
                        Dim ItemCode, ItemName As String
                        Dim RefMakeId As Integer
                        ItemId = Modules.General.Retrieve_Id("select EditItemId from Temp_SpecialTools")
                        ItemCode = Modules.General.Retrieve_Name("Select CONCAT(AID, '/' ,Mfg_Code) from tools_master_list Where UID=" & sUID)
                        'ItemName = ItemCode.Substring(0, 2) & "/" & Cutting_Dia.Text & "/" & CorRad.Text & "/" & Flute_Len.Text & "/" & NoOf_Flutes.Text & "/" & Total_Length.Text
                        ItemName = txtDescription.Text
                        RefMakeId = Modules.General.Retrieve_Id("Select eid from Settings_Make Where Make='" & Make.Text & "'")
                        CategoryCode = Modules.General.Retrieve_Id("Select CategoryCode from Category Where CategoryName Like '%Special Tools%'")

                        Modules.General.Insert_Update_Delete("Update Item Set ItemCode =" & ItemCode & ",ItemName='" & ItemName & "',CategoryCode=" & CategoryCode &
                                                             ",MeasureUnit=Nos,CompanyId=1,RefMakeId=" & RefMakeId & " Where ItemId=" & ItemId)
                        Modules.General.Insert_Update_Delete("Update tools_master_list Set EnquiryItemId =" & ItemId & ",EnquiryOrItemMaster=" & 0 & ",Spec='" & txtSpec.Text & "' Where UID=" & sUID)
                        Modules.General.Insert_Update_Delete("Update temp_specialtools Set NewEnqiryItemId =" & ItemId)
                        'End of Write Data to EnquiryItem
                    Else
                        'Write Data to Item table of ERP.
                        Dim ItemId, CategoryCode As Integer
                        Dim ItemCode, ItemName As String
                        Dim RefMakeId As Integer
                        ItemId = Modules.General.Retrieve_Id("select EditItemId from Temp_SpecialTools")
                        ItemCode = Modules.General.Retrieve_Name("Select CONCAT(AID, '/' ,Mfg_Code) from tools_master_list Where EnquiryItemId=" & ItemId)
                        'ItemName = ItemCode.Substring(0, 2) & "/" & Cutting_Dia.Text & "/" & CorRad.Text & "/" & Flute_Len.Text & "/" & NoOf_Flutes.Text & "/" & Total_Length.Text
                        ItemName = txtDescription.Text
                        RefMakeId = Modules.General.Retrieve_Id("Select eid from Settings_Make Where Make='" & Make.Text & "'")
                        CategoryCode = Modules.General.Retrieve_Id("Select CategoryCode from Temp_SpecialTools")

                        Modules.General.Insert_Update_Delete("Update Item Set ItemCode ='" & ItemCode & "',ItemName='" & ItemName & "',CategoryCode=" & CategoryCode &
                                                             ",CompanyId=1,RefMakeId=" & RefMakeId & " Where ItemId=" & ItemId)

                        'Modules.General.Insert_Update_Delete("Update tools_master_list Set EnquiryItemId =" & ItemId & ",EnquiryOrItemMaster=" & 1 & ",Spec='" & txtSpec.Text & "' Where UID=" & sUID)
                        Modules.General.Insert_Update_Delete("Update tools_master_list Set EnquiryItemId =" & ItemId & ",EnquiryOrItemMaster=" & 1 & ",Spec='" & txtSpec.Text & "' Where UID=" & sUID)
                        Modules.General.Insert_Update_Delete("Delete from Temp_SpecialTools")
                        'End of Write Data to EnquiryItem
                    End If
                    'End of Updating in ItemMaster Jagannath 07/07/2020
                End If
            End While
            Reader.Dispose()

            'For Editing existing tool  'Jagannath
            'If Modules.General.EditTool = True Then
            '    Dim EditItemId As Integer
            '    EditItemId = Modules.General.Retrieve_Id("Select EditItemId from Temp_SpecialTools")
            '    Modules.General.Insert_Update_Delete("Update tools_master_list Set Mfg_Code='" & Mfg_Code_Chr & "', Flute_Len=" & Flute_Len.Text & ", Neck_Type.Text=" & Neck_Type.Text &
            '                                         ",Helix_Angle_ThreadSpec='" & Helix_Angle_ThreadSpec.Text & "',Make='" & Make.Text & "'," &
            '                                         "Tool_Matl ='" & Tool_Matl.Text & "',Matl_Geom='" & Matl_Geom.Text & "',Coating='" & Coating.Text &
            '                                         "'" & " Where EnquiryItemId=" & EditItemId)
            '    Modules.General.Insert_Update_Delete("Delete from Temp_SpecialTools")
            '    MsgBox("DATA UPDATED SUCCESFULLY !", vbInformation, "INFO")
            '    Exit Sub

            'End If
            'End of editing Existing tool




            '*RESET RESULT TABLE IN DB
            Query = "truncate result_table"
            SQLCmd = New MySqlCommand(Query, MySqlConn)
            Reader = SQLCmd.ExecuteReader
            Reader.Dispose()

            '*DUPLICATE TOOL ID ENTRY IN ANGLE HEAD TOOL AND REGULAR TOOL LOCATION
            If Duplicate_Angle_HeadTool = 1 Then
                Query = "update settings_tools_master_list set Duplicate ='" & Duplicate_UID & "' where UID ='" & New_UID & "'" '"select * from ft_tools_inv.tools_master_list "
                SQLCmd = New MySqlCommand(Query, MySqlConn)
                Reader = SQLCmd.ExecuteReader
                Reader.Dispose()

                Query = "update settings_tools_master_list set Duplicate ='" & New_UID & "' where UID ='" & Duplicate_UID & "'" '"select * from ft_tools_inv.tools_master_list "
                SQLCmd = New MySqlCommand(Query, MySqlConn)
                Reader = SQLCmd.ExecuteReader
                Reader.Dispose()

            ElseIf Duplicate_Regl_Tool = 1 Then
                Query = "update settings_tools_master_list set Duplicate ='" & New_UID & "' where UID ='" & Duplicate_UID & "'" '"select * from ft_tools_inv.tools_master_list "
                SQLCmd = New MySqlCommand(Query, MySqlConn)
                Reader = SQLCmd.ExecuteReader
                Reader.Dispose()

                Query = "update settings_tools_master_list set Duplicate ='" & Duplicate_UID & "' where UID ='" & New_UID & "'" '"select * from ft_tools_inv.tools_master_list "
                SQLCmd = New MySqlCommand(Query, MySqlConn)
                Reader = SQLCmd.ExecuteReader
                Reader.Dispose()
            End If


            'CHECK FOR CUTTER LIST - ONLY CHECKING CODE BELOW
            'Query = "select * from ft_tools_inv.tools_master_list "
            'SQLCmd = New MySqlCommand(Query, MySqlConn)
            'Reader = SQLCmd.ExecuteReader
            'While Reader.Read
            'Dim sUID = Reader.GetString("UID")
            'If sUID = New_UID Then
            'Dim sRemarks = Reader.GetString("Cutter_List")
            'MsgBox(sRemarks,, "CUTTER LIST")
            'End If
            'End While
            'Reader.Dispose()

            MySqlConn.Close()


        Catch ex As Exception
            MsgBox("FAILURE TO COMMUNICATE !" & vbCrLf & vbCrLf & ex.Message)
        End Try

        'End If 'MAIN IF CLOSE

        Me.Close()
    End Sub

    Private Sub Cancel_Click(sender As Object, e As EventArgs) Handles Cancel.Click
        'New_tool_Form_FormClosing(Cancel, System.Windows.Forms.FormClosingEventArgs.Empty)
    End Sub

    Private Sub New_tool_Form_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        ' If Me.OK_Click.New_UID <> "" Then
        Select Case MessageBox.Show("Are you sure you want to exit?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            Case Windows.Forms.DialogResult.Yes
                MainForm.Show()
            'nothing to do here the form is already closing
            Case Windows.Forms.DialogResult.No
                e.Cancel = True 'cancel the form closing event
                'minimize to tray/hide etc here 
        End Select
        ' End If

    End Sub

    Private Function OK_Click() As Object
        Throw New NotImplementedException()
    End Function

    Private Sub Inv_No_TextChanged(sender As Object, e As EventArgs) Handles Inv_No.TextChanged

    End Sub

    Private Sub GRN_No_TextChanged(sender As Object, e As EventArgs) Handles GRN_No.TextChanged

    End Sub

    Private Sub Purchase_Qty_TextChanged(sender As Object, e As EventArgs) Handles Purchase_Qty.TextChanged

    End Sub

    Private Sub Type_SNo_TextChanged(sender As Object, e As EventArgs) Handles Type_SNo.TextChanged

    End Sub

    Private Sub New_Tools_Panel2_Paint(sender As Object, e As PaintEventArgs) Handles New_Tools.Panel2.Paint

    End Sub

    Private Sub Tool_Mode_1_CheckedChanged(sender As Object, e As EventArgs) Handles Tool_Mode_1.CheckedChanged
        If MainForm.New_Item_Radio.Checked = True Then
            If Me.Tool_Mode_1.Checked = True Then
                Me.Tool_Mode_1.Font = New Font(Tool_Mode_1.Font, FontStyle.Bold)
            Else
                Me.Tool_Mode_1.Font = New Font(Tool_Mode_1.Font, FontStyle.Regular)
            End If
        End If

    End Sub

    Private Sub Tool_Mode_2_CheckedChanged(sender As Object, e As EventArgs) Handles Tool_Mode_2.CheckedChanged
        If MainForm.New_Item_Radio.Checked = True Then
            If Me.Tool_Mode_2.Checked = True Then
                Me.Tool_Mode_2.Font = New Font(Tool_Mode_2.Font, FontStyle.Bold)
            Else
                Me.Tool_Mode_2.Font = New Font(Tool_Mode_2.Font, FontStyle.Regular)
            End If
        End If
    End Sub

    Private Sub Tool_Mode_3_CheckedChanged(sender As Object, e As EventArgs) Handles Tool_Mode_3.CheckedChanged
        If MainForm.New_Item_Radio.Checked = True Then
            If Me.Tool_Mode_3.Checked = True Then
                Me.Tool_Mode_3.Font = New Font(Tool_Mode_3.Font, FontStyle.Bold)
            Else
                Me.Tool_Mode_3.Font = New Font(Tool_Mode_3.Font, FontStyle.Regular)
            End If
        End If
    End Sub

    Private Sub Coating_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles Coating.SelectionChangeCommitted
        Spec_Generation()
    End Sub

    Private Sub Neck_Dia_MouseClick(sender As Object, e As MouseEventArgs) Handles Neck_Dia.MouseClick

    End Sub

    Private Sub Tool_Matl_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Tool_Matl.SelectedIndexChanged
        Spec_Generation()
    End Sub
End Class