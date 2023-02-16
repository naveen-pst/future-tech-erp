Option Strict On

Imports System.Drawing

Public Class ComboBoxEx
    Inherits System.Windows.Forms.ComboBox
    Implements IDisabled

    Private mblnEnabled As Boolean = True
    Private mclrBackColorDisabled As Color = Color.White
    Private mclrForeColorDisabled As Color = SystemColors.ControlText
    Private mmnuEmpty As ContextMenu = New ContextMenu

    Public Property BackColorDisabled() As System.Drawing.Color Implements IDisabled.BackColorDisabled
        Get
            Return mclrBackColorDisabled
        End Get
        Set(ByVal Value As System.Drawing.Color)
            mclrBackColorDisabled = Value
        End Set
    End Property

    Public Property ForeColorDisabled() As System.Drawing.Color Implements IDisabled.ForeColorDisabled
        Get
            Return mclrForeColorDisabled
        End Get
        Set(ByVal Value As System.Drawing.Color)
            mclrForeColorDisabled = Value
        End Set
    End Property

    Public Shadows Property Enabled() As Boolean
        Get
            Return mblnEnabled
        End Get
        Set(ByVal Value As Boolean)
            'Keeps the current Back/Fore color
            Static sclrBackColor As System.Drawing.Color
            Static sclrForeColor As System.Drawing.Color
            Static sobjComboBoxStyle As ComboBoxStyle
            Static sblnTabStop As Boolean

            If sclrBackColor.IsEmpty Then
                sclrBackColor = Me.BackColor
                sclrForeColor = Me.ForeColor
                sobjComboBoxStyle = Me.DropDownStyle
                sblnTabStop = Me.TabStop
            End If

            'Stop looping in itself
            Static sblnIsProcessing As Boolean
            If sblnIsProcessing Then Exit Property
            sblnIsProcessing = True

            mblnEnabled = Value
            Me.Enabled = True
            If mblnEnabled Then
                Me.BackColor = Color.White 'sclrBackColor
                Me.ForeColor = Color.Black 'sclrForeColor
                Me.DropDownStyle = sobjComboBoxStyle
                Me.ContextMenu = Nothing
                Me.TabStop = sblnTabStop
            Else
                Me.BackColor = Color.White 'Me.BackColorDisabled
                Me.ForeColor = Color.Blue 'Me.ForeColorDisabled
                Me.DropDownStyle = ComboBoxStyle.Simple
                'Me.FlatStyle = FlatStyle.Standard
                'Me.Height = 21
                Me.ContextMenu = mmnuEmpty
                Me.TabStop = False
            End If
            Me.Invalidate()

            sblnIsProcessing = False
        End Set
    End Property

    Protected Overrides Sub OnKeyDown(ByVal e As System.Windows.Forms.KeyEventArgs)
        If Not Me.mblnEnabled AndAlso _
            (e.KeyCode = Keys.Up OrElse _
             e.KeyCode = Keys.Down OrElse _
             e.KeyCode = Keys.Delete) Then
            e.Handled = True
        Else
            MyBase.OnKeyDown(e)
        End If
    End Sub

    Protected Overrides Sub OnKeyPress(ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If Not Me.mblnEnabled Then
            e.Handled = True
        Else
            MyBase.OnKeyPress(e)
        End If
    End Sub

    'Private Declare Function BlockInput Lib "user32" Alias "BlockInput" (ByVal fBlock As Integer) As Integer


    'Private Declare Function ShowCursor Lib "user32" (ByVal lShow As Long) As Long

    'BlockInput 1
    'ShowCursor 0


End Class
