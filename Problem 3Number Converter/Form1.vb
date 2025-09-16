Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Try
            Dim number As Integer = Convert.ToInt32(txtNumber.Text)
            lblOutput.Text = "You entered: " & number
        Catch ex As FormatException
            lblOutput.Text = "Invalid number input."
        End Try
    End Sub

End Class
