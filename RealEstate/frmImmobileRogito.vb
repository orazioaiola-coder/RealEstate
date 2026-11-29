Imports System.Data.OleDb

Public Class frmImmobileRogito

    Private Sub frmImmobileRogito_Load(sender As Object, e As EventArgs) Handles Me.Load
        CaricaImmobili()
        CaricaRogiti()
        CaricaRelazioni()
    End Sub

    Private Sub CaricaImmobili()
        Using conn As OleDbConnection = GetConnection()
            Dim sql As String = "SELECT IDImmobile, Descrizione, Indirizzo, Citta, Provincia FROM Immobile ORDER BY Descrizione"
            Dim da As New OleDbDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvImmobili.DataSource = dt
        End Using
    End Sub

    Private Sub CaricaRogiti()
        Using conn As OleDbConnection = GetConnection()
            Dim sql As String = "SELECT IDRogito, Rogito, Data, Notaio FROM Rogito ORDER BY Data DESC"
            Dim da As New OleDbDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvRogiti.DataSource = dt
        End Using
    End Sub

    Private Sub CaricaRelazioni()
        Using conn As OleDbConnection = GetConnection()
            Dim sql As String =
    "SELECT I.IDImmobile, I.Descrizione, R.IDRogito, R.Rogito, R.[Data] " &
    "FROM (ImmobileRogito AS IR " &
    "INNER JOIN Immobile AS I ON IR.IDImmobile = I.IDImmobile) " &
    "INNER JOIN Rogito AS R ON IR.IDRogito = R.IDRogito " &
    "ORDER BY I.Descrizione, R.[Data]"

            Dim da As New OleDbDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvRelazioni.DataSource = dt
        End Using
    End Sub

    Private Sub btnSalvaRelazione_Click(sender As Object, e As EventArgs) Handles btnSalvaRelazione.Click
        If dgvImmobili.CurrentRow Is Nothing OrElse dgvRogiti.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona un immobile e un rogito.")
            Exit Sub
        End If

        Dim idImmobile As Integer = CInt(dgvImmobili.CurrentRow.Cells("IDImmobile").Value)
        Dim idRogito As Integer = CInt(dgvRogiti.CurrentRow.Cells("IDRogito").Value)

        Using conn As OleDbConnection = GetConnection()
            Dim checkCmd As New OleDbCommand(
                "SELECT COUNT(*) FROM ImmobileRogito WHERE IDImmobile=? AND IDRogito=?", conn)

            checkCmd.Parameters.AddWithValue("@p1", idImmobile)
            checkCmd.Parameters.AddWithValue("@p2", idRogito)

            If CInt(checkCmd.ExecuteScalar()) > 0 Then
                MessageBox.Show("La relazione esiste già.")
                Exit Sub
            End If
        End Using

        Using conn As OleDbConnection = GetConnection()
            Dim cmd As New OleDbCommand(
                "INSERT INTO ImmobileRogito (IDImmobile, IDRogito) VALUES (?, ?)", conn)

            cmd.Parameters.AddWithValue("@p1", idImmobile)
            cmd.Parameters.AddWithValue("@p2", idRogito)
            cmd.ExecuteNonQuery()
        End Using

        CaricaRelazioni()
    End Sub

    Private Sub btnEliminaRelazione_Click(sender As Object, e As EventArgs) Handles btnEliminaRelazione.Click
        If dgvRelazioni.CurrentRow Is Nothing Then Exit Sub

        Dim idImmobile As Integer = CInt(dgvRelazioni.CurrentRow.Cells("IDImmobile").Value)
        Dim idRogito As Integer = CInt(dgvRelazioni.CurrentRow.Cells("IDRogito").Value)

        Using conn As OleDbConnection = GetConnection()
            Dim cmd As New OleDbCommand(
                "DELETE FROM ImmobileRogito WHERE IDImmobile=? AND IDRogito=?", conn)

            cmd.Parameters.AddWithValue("@p1", idImmobile)
            cmd.Parameters.AddWithValue("@p2", idRogito)
            cmd.ExecuteNonQuery()
        End Using

        CaricaRelazioni()
    End Sub

    Private Sub btnApriCartella_Click(sender As Object, e As EventArgs) Handles btnApriCartella.Click
        If dgvRelazioni.CurrentRow Is Nothing Then Exit Sub

        Dim idRogito As Integer = CInt(dgvRelazioni.CurrentRow.Cells("IDRogito").Value)
        ApriCartellaAutorizzazione(idRogito) ' ← useremo ApriCartellaRogito quando lo aggiungiamo
    End Sub

End Class
