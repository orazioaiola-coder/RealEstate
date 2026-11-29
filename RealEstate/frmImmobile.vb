Imports System.Data.OleDb

Public Class frmImmobile

    Private currentID As Integer = 0

    Private Sub frmImmobile_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CaricaImmobili()
        ImpostaColori()
        DisAbilitaStrumenti()
    End Sub

    Private Sub AbilitaStrumenti()
        txtCitta.Enabled = True
        txtDescrizione.Enabled = True
        txtIndirizzo.Enabled = True
        txtProv.Enabled = True
        btnSalva.Enabled = True
        btnApriCartella.Enabled = False
        btnImportaDocumenti.Enabled = False
        btnElimina.Enabled = False

    End Sub

    Private Sub DisAbilitaStrumenti()
        txtCitta.Enabled = False
        txtDescrizione.Enabled = False
        txtIndirizzo.Enabled = False
        txtProv.Enabled = False
        btnSalva.Enabled = False
        btnElimina.Enabled = True
        btnApriCartella.Enabled = True
        btnImportaDocumenti.Enabled = True

    End Sub

    Private Sub ResetStrumenti()
        txtDescrizione.Clear()
        txtIndirizzo.Clear()
        txtCitta.Clear()
        txtProv.Clear()
        txtDescrizione.Focus()
    End Sub
    Private Sub btnApriCartella_Click(sender As Object, e As EventArgs) Handles btnApriCartella.Click
        If dgvImmobile.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona un immobile.")
            Exit Sub
        End If

        Dim idImmobile As Integer = CInt(dgvImmobile.CurrentRow.Cells("IDImmobile").Value)
        ApriCartellaImmobile(idImmobile)
    End Sub


    Private Sub CaricaImmobili()
        Using conn As OleDbConnection = GetConnection()
            If conn Is Nothing Then Exit Sub

            Dim sql As String = "SELECT * FROM Immobile ORDER BY Descrizione"
            Dim da As New OleDbDataAdapter(sql, conn)
            Dim dt As New DataTable()

            da.Fill(dt)
            dgvImmobile.DataSource = dt
        End Using
        dgvImmobile.Columns(0).Width = 40
    End Sub
    Private Sub btnNuovo_Click(sender As Object, e As EventArgs) Handles btnNuovo.Click
        AbilitaStrumenti()
        ResetStrumenti()
        currentID = 0

    End Sub
    Private Sub dgvImmobile_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvImmobile.CellDoubleClick
        AbilitaStrumenti()
        If e.RowIndex < 0 Then Exit Sub

        Dim row As DataGridViewRow = dgvImmobile.Rows(e.RowIndex)

        currentID = CInt(row.Cells("IDImmobile").Value)
        txtDescrizione.Text = row.Cells("Descrizione").Value.ToString()
        txtIndirizzo.Text = row.Cells("Indirizzo").Value.ToString()
        txtCitta.Text = row.Cells("Citta").Value.ToString()
        txtProv.Text = row.Cells("Provincia").Value.ToString()
    End Sub
    Private Sub btnSalva_Click(sender As Object, e As EventArgs) Handles btnSalva.Click

        ' Creiamo una lista per memorizzare i nomi dei campi mancanti
        Dim campiVuoti As New List(Of String)

        ' Controllo puntuale di ogni TextBox (inclusi i nuovi dall'immagine)
        If String.IsNullOrWhiteSpace(txtDescrizione.Text) Then campiVuoti.Add("- Descrizione")
        If String.IsNullOrWhiteSpace(txtIndirizzo.Text) Then campiVuoti.Add("- Indirizzo")
        If String.IsNullOrWhiteSpace(txtCitta.Text) Then campiVuoti.Add("- Città")
        If String.IsNullOrWhiteSpace(txtProv.Text) Then campiVuoti.Add("- Provincia")

        ' Se ci sono campi vuoti, chiediamo conferma all'utente
        If campiVuoti.Count > 0 Then
            Dim messaggio As String = "Attenzione, i seguenti campi non sono compilati:" & vbCrLf &
                              String.Join(vbCrLf, campiVuoti) & vbCrLf & vbCrLf &
                              "Vuoi procedere con il salvataggio comunque?"

            ' MessageBox elegante con icona Question e tasti Si/No
            Dim scelta As DialogResult = MessageBox.Show(messaggio,
                                                 "Verifica Dati Incompleti",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Question)

            ' Se l'utente clicca "No", interrompiamo l'operazione
            If scelta = DialogResult.No Then
                Exit Sub
            End If
        End If

        Using conn As OleDbConnection = GetConnection()
            If conn Is Nothing Then Exit Sub

            Dim cmd As New OleDbCommand()
            cmd.Connection = conn

            ' Svuota sempre i parametri all'inizio
            cmd.Parameters.Clear()

            If currentID = 0 Then
                ' INSERT: ordine D, I, C, P
                cmd.CommandText = "INSERT INTO Immobile (Descrizione, Indirizzo, Citta, Provincia) VALUES (?, ?, ?, ?)"
                cmd.Parameters.AddWithValue("@d", txtDescrizione.Text)
                cmd.Parameters.AddWithValue("@i", txtIndirizzo.Text)
                cmd.Parameters.AddWithValue("@c", txtCitta.Text)
                cmd.Parameters.AddWithValue("@p", txtProv.Text)
            Else
                ' UPDATE: ordine D, I, C, P e INFINE ID
                cmd.CommandText = "UPDATE Immobile SET Descrizione=?, Indirizzo=?, Citta=?, Provincia=? WHERE IDImmobile=?"

                ' I parametri devono seguire l'ordine della query SQL
                cmd.Parameters.AddWithValue("@d", txtDescrizione.Text)
                cmd.Parameters.AddWithValue("@i", txtIndirizzo.Text)
                cmd.Parameters.AddWithValue("@c", txtCitta.Text)
                cmd.Parameters.AddWithValue("@p", txtProv.Text)
                cmd.Parameters.AddWithValue("@id", currentID) ' <--- L'ID deve essere l'ultimo!
            End If

            cmd.ExecuteNonQuery()
        End Using

        CaricaImmobili()
        btnNuovo.PerformClick()
        DisAbilitaStrumenti()
    End Sub
    Private Sub btnElimina_Click(sender As Object, e As EventArgs) Handles btnElimina.Click
        If dgvImmobile.CurrentRow Is Nothing Then Exit Sub

        Dim id As Integer = CInt(dgvImmobile.CurrentRow.Cells("IDImmobile").Value)

        If MessageBox.Show("Eliminare questo immobile?", "Conferma",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then Exit Sub

        Try
            Using conn As OleDbConnection = GetConnection()
                If conn Is Nothing Then Exit Sub

                Dim cmd As New OleDbCommand("DELETE FROM Immobile WHERE IDImmobile=@id", conn)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using

            CaricaImmobili()
            btnNuovo.PerformClick()
            DisAbilitaStrumenti()
        Catch ex As OleDbException

            '========================================================
            '  ERRORE DI VINCOLO REFERENZIALE (RECORD FIGLI PRESENTI)
            '========================================================
            If ex.ErrorCode = -2147467259 AndAlso ex.Message.Contains("REFERENCE") Then
                MessageBox.Show("Impossibile eliminare l'immobile perché esistono dati collegati (Catasto, Autorizzazioni, ecc.)." &
                            vbCrLf & vbCrLf &
                            "Elimina prima i record collegati.",
                            "Operazione non consentita",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                ' Altri errori OleDb
                MessageBox.Show("Errore durante l'eliminazione:" & vbCrLf & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            ' Errori generici
            MessageBox.Show("Errore imprevisto:" & vbCrLf & ex.Message,
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub ImpostaColori()
        Dim azzurro As Color = Color.FromArgb(220, 240, 255)
        dgvImmobile.RowsDefaultCellStyle.BackColor = Color.White
        dgvImmobile.AlternatingRowsDefaultCellStyle.BackColor = azzurro
    End Sub

    Private Sub btnImportaDocumenti_Click(sender As Object, e As EventArgs) Handles btnImportaDocumenti.Click
        If dgvImmobile.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona un immobile.")
            Exit Sub
        End If

        Dim idImmobile As Integer = CInt(dgvImmobile.CurrentRow.Cells("IDImmobile").Value)
        ImportaFileImmobile(idImmobile)
    End Sub

    Private Sub btnAnnulla_Click(sender As Object, e As EventArgs) Handles btnAnnulla.Click
        DisAbilitaStrumenti()

    End Sub
End Class