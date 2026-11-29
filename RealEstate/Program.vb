Module Program

    <STAThread()>
    Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        ' Mostra il login come dialogo
        Using fLogin As New frmLogin
            If fLogin.ShowDialog() = DialogResult.OK Then
                ' Login riuscito → avvia il form principale
                Application.Run(New frmMenuPrincipale)
            Else
                ' Login annullato o fallito → esci
                Application.Exit()
            End If
        End Using

    End Sub

End Module

