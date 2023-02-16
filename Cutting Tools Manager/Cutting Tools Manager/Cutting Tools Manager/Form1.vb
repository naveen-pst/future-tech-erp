Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown
        ComboBox1.Enabled = False
        ComboBox1.ForeColor = Color.White
        ComboBox1.BackColor = Color.DodgerBlue
        ComboBox1.Text = "HP"

        'ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList

    End Sub
End Class