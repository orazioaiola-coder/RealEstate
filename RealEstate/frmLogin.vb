Public Class frmLogin
    Dim loginEffettuato As Boolean = True


    Private Sub FrmLogin_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Not loginEffettuato Then
            Application.Exit()
        End If
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUser.Text = "admin" AndAlso txtPassword.Text = "1234" Then
            Me.DialogResult = DialogResult.OK
        Else
            MessageBox.Show("Credenziali non valide.")
        End If
    End Sub

    Private Sub btnEsci_Click(sender As Object, e As EventArgs) Handles btnEsci.Click
        Me.DialogResult = DialogResult.Cancel
    End Sub
End Class