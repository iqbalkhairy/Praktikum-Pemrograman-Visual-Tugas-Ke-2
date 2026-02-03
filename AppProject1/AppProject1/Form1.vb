Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If TextBox1.Text = "" Then
            MsgBox("Silahkan masukkan nama terlebih dahulu")
        Else
            MsgBox("Selamat Belajar VB " + TextBox1.Text)
        End If
    End Sub
End Class
