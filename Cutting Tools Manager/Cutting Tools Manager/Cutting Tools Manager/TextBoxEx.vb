Option Strict On

Imports System.Drawing

Public Class TextBoxEx
    Inherits System.Windows.Forms.TextBox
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

    Protected Overrides Sub OnPaint(ByVal e As System.Windows.Forms.PaintEventArgs)
        MyBase.OnPaint(e)
        Dim TextBrush As SolidBrush
        Dim sf As New StringFormat

        Select Case Me.TextAlign
            Case HorizontalAlignment.Center
                sf.Alignment = StringAlignment.Center
            Case HorizontalAlignment.Left
                sf.Alignment = StringAlignment.Near
            Case HorizontalAlignment.Right
                sf.Alignment = StringAlignment.Far
        End Select

        Dim rDraw As RectangleF = RectangleF.op_Implicit(Me.ClientRectangle)
        rDraw.Inflate(0, 0)

        If Me.Enabled Then
            TextBrush = New SolidBrush(Me.ForeColor)
        Else
            TextBrush = New SolidBrush(Me.ForeColorDisabled)
            Dim BackBrush As New SolidBrush(Me.BackColorDisabled)
            e.Graphics.FillRectangle(BackBrush, 0.0F, 0.0F, Me.Width, Me.Height)
        End If
        e.Graphics.DrawString(Me.Text, Me.Font, TextBrush, rDraw, sf)
    End Sub

    Protected Overrides Sub OnEnabledChanged(ByVal e As System.EventArgs)
        MyBase.OnEnabledChanged(e)
        If Not Me.Enabled Then
            Me.SetStyle(ControlStyles.UserPaint, True)
        Else
            Me.SetStyle(ControlStyles.UserPaint, False)
        End If

        Me.Invalidate()
    End Sub

End Class
