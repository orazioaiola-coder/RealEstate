Imports System.Data.OleDb

Public Class frmMenuPrincipale

    'APERTURA DEI FORM  --  INIZIO
    Private Sub Apri(Of T As {Form, New})()
        Dim f = MdiChildren.FirstOrDefault(Function(x) TypeOf x Is T)
        If f IsNot Nothing Then
            f.BringToFront()
            f.Focus()
        Else
            Dim nuovo As New T With {.MdiParent = Me}
            nuovo.Show()
        End If
    End Sub
    Private Sub btnAnagrafica_Click(sender As Object, e As EventArgs) Handles btnAnagrafica.Click
        ' Apre il form della gestione immobili
        Apri(Of frmDossier)()
    End Sub

    Private Sub btnCatasto_Click(sender As Object, e As EventArgs) Handles btnCatasto.Click
        ' Apre il form specifico per i dati catastali/urbanistici
        Apri(Of frmCatasto)()
    End Sub

    Private Sub btnLocazioni_Click(sender As Object, e As EventArgs) Handles btnLocazioni.Click
        ' Apre il form gestione locazioni
        Apri(Of frmLocazione)()
    End Sub

    Private Sub btnEsci_Click(sender As Object, e As EventArgs) Handles btnEsci.Click
        Application.Exit()
    End Sub

    Private Sub btnTributi_Click(sender As Object, e As EventArgs) Handles btnTributi.Click
        ' Apre il form gestione Tributi
        Apri(Of frmTributo)()
    End Sub

    Private Sub btnAgenda_Click(sender As Object, e As EventArgs) Handles btnAgenda.Click
        Apri(Of frmAgenda)()
    End Sub

    Private Sub btnUrbanistica_Click(sender As Object, e As EventArgs) Handles btnUrbanistica.Click
        Apri(Of frmAutorizzazione)()
    End Sub

    Private Sub btnImmobili_Click(sender As Object, e As EventArgs) Handles btnImmobili.Click
        Apri(Of frmImmobile)()
    End Sub

    Private Sub btnPercorso_Click(sender As Object, e As EventArgs) Handles btnPercorso.Click
        Apri(Of frmPercorso)()
    End Sub

    Private Sub btnRogito_Click(sender As Object, e As EventArgs) Handles btnRogito.Click
        Apri(Of frmRogito)()
    End Sub

End Class