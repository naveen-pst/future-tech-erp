Option Strict On

Imports System.Drawing

Public Class DateTimePickerEx
    Inherits System.Windows.Forms.DateTimePicker
    Implements IDisabled

    Private mclrBackColorDisabled As Color = Color.Gainsboro
    Private mclrForeColorDisabled As Color = SystemColors.ControlText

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

    Protected Overrides Sub OnEnabledChanged(ByVal e As System.EventArgs)
        MyBase.OnEnabledChanged(e)
        If Not Me.Enabled Then
            Me.SetStyle(ControlStyles.UserPaint, True)
        Else
            Me.SetStyle(ControlStyles.UserPaint, False)
        End If
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(ByVal e As System.Windows.Forms.PaintEventArgs)
        MyBase.OnPaint(e)
        Dim TextBrush As SolidBrush

        'Set user selected backcolor when disabled
        If Me.Enabled Then
            TextBrush = New SolidBrush(Me.ForeColor)
        Else
            TextBrush = New SolidBrush(Me.ForeColorDisabled)
            Dim BackBrush As New SolidBrush(Me.BackColorDisabled)
            e.Graphics.FillRectangle(BackBrush, ClientRectangle)
        End If

        'Paint text
        e.Graphics.DrawString(Me.Text, Me.Font, TextBrush, 0.0F, 0.0F)
    End Sub

End Class