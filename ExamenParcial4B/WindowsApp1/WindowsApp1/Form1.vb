Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim num1, num2 As Double
        Dim Promedio As Double

        num1 = Val(TextBox1.Text)
        num2 = Val(TextBox2.Text)

        Promedio = (num1 + num2) / 2

        Label5.Text = Promedio.ToString()
    End Sub
End Class
