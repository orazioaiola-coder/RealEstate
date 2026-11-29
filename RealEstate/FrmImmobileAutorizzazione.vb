Imports System.Data.OleDb

Public Class frmImmobileAutorizzazione

    Private Sub frmImmobileAutorizzazione_Load(sender As Object, e As EventArgs) Handles Me.Load
        CaricaImmobili()
        CaricaAutorizzazioni()
        CaricaRelazioni()
        ImpostaColori()
    End Sub

    '========================================================
    ' CARICA IMMOBILI
    '========================================================
    Private Sub CaricaImmobili()
        Using conn As OleDbConnection = GetConnection()
            Dim sql As String = "SELECT IDImmobile, Descrizione, Indirizzo, Citta, Provincia FROM Immobile ORDER BY Descrizione"
            Dim da As New OleDbDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvImmobili.DataSource = dt
        End Using
        dgvImmobili.Columns(0).Width = 40
    End Sub

    '========================================================
    ' CARICA AUTORIZZAZIONI
    '========================================================
    Private Sub CaricaAutorizzazioni()
        Using conn As OleDbConnection = GetConnection()
            Dim sql As String = "SELECT IDAutorizzazione, Numero, Data, Comune, Provincia FROM Autorizzazione ORDER BY Data DESC"
            Dim da As New OleDbDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvAutorizzazioni.DataSource = dt
        End Using
        dgvAutorizzazioni.Columns(0).Width = 40
    End Sub

    '========================================================
    ' CARICA RELAZIONI
    '========================================================
    Private Sub CaricaRelazioni()
        Try
            Using conn As OleDbConnection = GetConnection()
                Dim sql As String =
    "SELECT IA.IDImmobile, I.Descrizione, IA.IDAutorizzazione, A.Numero, A.Data " &
    "FROM (ImmobileAutorizzazione IA " &
    "INNER JOIN Immobile I ON IA.IDImmobile = I.IDImmobile) " &
    "INNER JOIN Autorizzazione A ON IA.IDAutorizzazione = A.IDAutorizzazione " &
    "ORDER BY I.Descrizione"


                Dim da As New OleDbDataAdapter(sql, conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                dgvRelazioni.DataSource = dt
            End Using

        Catch ex As Exception
            MessageBox.Show("Errore durante il caricamento delle relazioni:" & vbCrLf & ex.Message)
        End Try
    End Sub

    '========================================================
    ' SALVA RELAZIONE
    '========================================================
    Private Sub btnSalvaRelazione_Click(sender As Object, e As EventArgs) Handles btnSalvaRelazione.Click
        If dgvImmobili.CurrentRow Is Nothing Or dgvAutorizzazioni.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona un immobile e un'autorizzazione.", "Attenzione")
            Exit Sub
        End If

        Dim idImm As Integer = CInt(dgvImmobili.CurrentRow.Cells("IDImmobile").Value)
        Dim idAut As Integer = CInt(dgvAutorizzazioni.CurrentRow.Cells("IDAutorizzazione").Value)

        Using conn As OleDbConnection = GetConnection()

            ' Controllo duplicati
            Dim checkCmd As New OleDbCommand(
                "SELECT COUNT(*) FROM ImmobileAutorizzazione WHERE IDImmobile=@imm AND IDAutorizzazione=@aut", conn)
            checkCmd.Parameters.AddWithValue("@imm", idImm)
            checkCmd.Parameters.AddWithValue("@aut", idAut)

            Dim count As Integer = CInt(checkCmd.ExecuteScalar())
            If count > 0 Then
                MessageBox.Show("Questa relazione esiste già.", "Attenzione")
                Exit Sub
            End If

            ' Inserimento relazione
            Dim cmd As New OleDbCommand(
                "INSERT INTO ImmobileAutorizzazione (IDImmobile, IDAutorizzazione) VALUES (@imm, @aut)", conn)
            cmd.Parameters.AddWithValue("@imm", idImm)
            cmd.Parameters.AddWithValue("@aut", idAut)
            cmd.ExecuteNonQuery()
        End Using

        CaricaRelazioni()
    End Sub

    '========================================================
    ' ELIMINA RELAZIONE
    '========================================================
    Private Sub btnEliminaRelazione_Click(sender As Object, e As EventArgs) Handles btnEliminaRelazione.Click
        If dgvRelazioni.CurrentRow Is Nothing Then Exit Sub

        Dim idImm As Integer = CInt(dgvRelazioni.CurrentRow.Cells("IDImmobile").Value)
        Dim idAut As Integer = CInt(dgvRelazioni.CurrentRow.Cells("IDAutorizzazione").Value)

        Using conn As OleDbConnection = GetConnection()
            Dim cmd As New OleDbCommand(
                "DELETE FROM ImmobileAutorizzazione WHERE IDImmobile=@imm AND IDAutorizzazione=@aut", conn)
            cmd.Parameters.AddWithValue("@imm", idImm)
            cmd.Parameters.AddWithValue("@aut", idAut)
            cmd.ExecuteNonQuery()
        End Using

        CaricaRelazioni()
    End Sub

    '========================================================
    ' COLORI GRIGLIE
    '========================================================
    Private Sub ImpostaColori()
        Dim azzurro As Color = Color.FromArgb(220, 240, 255)

        For Each dgv As DataGridView In {dgvImmobili, dgvAutorizzazioni, dgvRelazioni}
            dgv.RowsDefaultCellStyle.BackColor = Color.White
            dgv.AlternatingRowsDefaultCellStyle.BackColor = azzurro
        Next
    End Sub

    Private Sub btnApriCartellaAutorizzazione_Click(sender As Object, e As EventArgs) Handles btnApriCartellaAutorizzazione.Click
        If dgvRelazioni.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona una relazione.")
            Exit Sub
        End If

        Dim idAutorizzazione As Integer = CInt(dgvRelazioni.CurrentRow.Cells("IDAutorizzazione").Value)

        ApriCartellaAutorizzazione(idAutorizzazione)
    End Sub

End Class
