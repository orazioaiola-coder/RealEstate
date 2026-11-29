Imports System.Data.OleDb

Public Class frmRogito

    Private CurrentIDRogito As Integer = 0

    Private Sub frmRogito_Load(sender As Object, e As EventArgs) Handles Me.Load
        CaricaRogiti()
        ImpostaColori()
        ResetAllControls()
        DisAbilita()
    End Sub

    Private Sub Abilita()
        txtNotaio.Enabled = True
        txtNote.Enabled = True
        txtRogito.Enabled = True
        dtpData.Enabled = True
        btnSalva.Enabled = True
        btnImportaDocumenti.Enabled = False
        btnElimina.Enabled = False
        btnRelazioni.Enabled = False
        btnApriCartella.Enabled = False
        btnNuovo.Enabled = False
    End Sub
    Private Sub DisAbilita()
        txtNotaio.Enabled = False
        txtNote.Enabled = False
        txtRogito.Enabled = False
        dtpData.Enabled = False
        btnSalva.Enabled = False
        btnImportaDocumenti.Enabled = True
        btnElimina.Enabled = True
        btnRelazioni.Enabled = True
        btnApriCartella.Enabled = True
        btnNuovo.Enabled = True
    End Sub
    Private Sub ResetAllControls()
        txtRogito.Clear()
        txtNotaio.Clear()
        txtNote.Clear()
        dtpData.Value = Date.Today
    End Sub

    Private Sub CaricaRogiti()
        Using conn As OleDbConnection = GetConnection()
            Dim sql As String = "SELECT * FROM Rogito ORDER BY Data DESC"
            Dim da As New OleDbDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvRogiti.DataSource = dt
        End Using
        dgvRogiti.Columns("IDRogito").Width = 40
    End Sub

    Private Sub btnNuovo_Click(sender As Object, e As EventArgs) Handles btnNuovo.Click
        CurrentIDRogito = 0

        Abilita()
        ResetAllControls()
        txtRogito.Focus()
    End Sub

    Private Sub dgvRogiti_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRogiti.CellDoubleClick
        If e.RowIndex < 0 Then Exit Sub
        Abilita()
        Dim r = dgvRogiti.Rows(e.RowIndex)
        CurrentIDRogito = CInt(r.Cells("IDRogito").Value)

        txtRogito.Text = r.Cells("Rogito").Value.ToString()
        txtNotaio.Text = r.Cells("Notaio").Value.ToString()
        txtNote.Text = r.Cells("Note").Value.ToString()

        If Not IsDBNull(r.Cells("Data").Value) Then
            dtpData.Value = CDate(r.Cells("Data").Value)
        End If

    End Sub

    Private Sub btnSalva_Click(sender As Object, e As EventArgs) Handles btnSalva.Click

        ' Creiamo una lista per memorizzare i nomi dei campi vuoti
        Dim campiVuoti As New List(Of String)

        ' Controlliamo ogni TextBox singolarmente
        If String.IsNullOrWhiteSpace(txtNotaio.Text) Then campiVuoti.Add("- Notaio")
        If String.IsNullOrWhiteSpace(txtRogito.Text) Then campiVuoti.Add("- Rogito")
        If String.IsNullOrWhiteSpace(txtNote.Text) Then campiVuoti.Add("- Note")

        ' Se ci sono campi vuoti, avvisiamo l'utente
        If campiVuoti.Count > 0 Then
            Dim messaggio As String = "I seguenti campi sono vuoti:" & vbCrLf &
                              String.Join(vbCrLf, campiVuoti) & vbCrLf & vbCrLf &
                              "Vuoi procedere comunque?"

            ' Chiediamo conferma con pulsanti Sì/No
            Dim risposta As DialogResult = MessageBox.Show(messaggio,
                                                   "Campi incompleti",
                                                   MessageBoxButtons.YesNo,
                                                   MessageBoxIcon.Question)

            ' Se l'utente clicca "No", fermiamo la routine
            If risposta = DialogResult.No Then
                Exit Sub
            End If
        End If

        Using conn As OleDbConnection = GetConnection()
            Dim cmd As New OleDbCommand()
            cmd.Connection = conn

            ' 1. Svuota sempre i parametri prima di aggiungerne di nuovi
            cmd.Parameters.Clear()

            If CurrentIDRogito = 0 Then
                cmd.CommandText =
        "INSERT INTO Rogito (Rogito, [Data], Notaio, [Note]) " &
        "VALUES (?, ?, ?, ?)"

                ' L'ordine deve corrispondere esattamente alla query
                cmd.Parameters.AddWithValue("@rog", txtRogito.Text)
                cmd.Parameters.AddWithValue("@data", dtpData.Value.Date) ' .Date assicura solo la data senza orario
                cmd.Parameters.AddWithValue("@notaio", txtNotaio.Text)
                cmd.Parameters.AddWithValue("@note", txtNote.Text)
            Else
                cmd.CommandText =
        "UPDATE Rogito SET Rogito = ?, [Data] = ?, Notaio = ?, [Note] = ? " &
        "WHERE IDRogito = ?"

                ' L'ordine qui è fondamentale: i primi 4 sono per il SET, l'ultimo per il WHERE
                cmd.Parameters.AddWithValue("@rog", txtRogito.Text)
                cmd.Parameters.AddWithValue("@data", dtpData.Value.Date)
                cmd.Parameters.AddWithValue("@notaio", txtNotaio.Text)
                cmd.Parameters.AddWithValue("@note", txtNote.Text)
                cmd.Parameters.AddWithValue("@id", CurrentIDRogito) ' <--- L'ID deve essere l'ultimo!
            End If


            cmd.ExecuteNonQuery()
        End Using

        CaricaRogiti()
        ResetAllControls()
        DisAbilita()
    End Sub

    Private Sub btnElimina_Click(sender As Object, e As EventArgs) Handles btnElimina.Click
        If dgvRogiti.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona un rogito.")
            Exit Sub
        End If

        Dim id As Integer = CInt(dgvRogiti.CurrentRow.Cells("IDRogito").Value)

        If MessageBox.Show("Eliminare questo rogito?", "Conferma",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then Exit Sub

        Try
            Using conn As OleDbConnection = GetConnection()
                Dim cmd As New OleDbCommand("DELETE FROM Rogito WHERE IDRogito=@id", conn)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using

        Catch ex As OleDbException
            If ex.Message.Contains("referential") Then

                Dim risposta = MessageBox.Show(
                "Impossibile eliminare: esistono relazioni con immobili." & vbCrLf &
                "Vuoi eliminare anche tutte le relazioni collegate?",
                "Relazioni presenti",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)

                If risposta = DialogResult.Yes Then
                    Using conn As OleDbConnection = GetConnection()
                        Dim cmdRel As New OleDbCommand(
                        "DELETE FROM ImmobileRogito WHERE IDRogito=@id", conn)
                        cmdRel.Parameters.AddWithValue("@id", id)
                        cmdRel.ExecuteNonQuery()
                    End Using

                    Using conn As OleDbConnection = GetConnection()
                        Dim cmd As New OleDbCommand(
                        "DELETE FROM Rogito WHERE IDRogito=@id", conn)
                        cmd.Parameters.AddWithValue("@id", id)
                        cmd.ExecuteNonQuery()
                    End Using


                End If

            Else
                MessageBox.Show("Errore: " & ex.Message)
            End If
        End Try
        CaricaRogiti()
        ResetAllControls()
        DisAbilita()
    End Sub

    Private Sub ImpostaColori()
        Dim azzurro As Color = Color.FromArgb(220, 240, 255)
        dgvRogiti.RowsDefaultCellStyle.BackColor = Color.White
        dgvRogiti.AlternatingRowsDefaultCellStyle.BackColor = azzurro
    End Sub

    Private Sub btnRelazioni_Click(sender As Object, e As EventArgs) Handles btnRelazioni.Click
        Dim f As New frmImmobileRogito
        f.ShowDialog()
    End Sub

    Private Sub btnApriCartella_Click(sender As Object, e As EventArgs) Handles btnApriCartella.Click
        If dgvRogiti.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona un rogito.")
            Exit Sub
        End If

        ApriCartellaRogito(CurrentIDRogito) ' ← qui userai ApriCartellaRogito quando lo aggiungiamo
    End Sub

    Private Sub btnImportaDocumenti_Click(sender As Object, e As EventArgs) Handles btnImportaDocumenti.Click
        If dgvRogiti.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona un rogito.")
            Exit Sub
        End If

        ImportaFileRogito(CurrentIDRogito) ' ← qui userai ImportaFileRogito quando lo aggiungiamo
    End Sub

    Private Sub dgvRogiti_SelectionChanged(sender As Object, e As EventArgs) Handles dgvRogiti.SelectionChanged
        ' Controlla che ci sia una riga valida selezionata
        If dgvRogiti.CurrentRow Is Nothing OrElse dgvRogiti.CurrentRow.Index < 0 Then
            CurrentIDRogito = 0
            Exit Sub
        End If

        ' Aggiorna la variabile globale prendendo il valore dalla cella "IDRogito"
        If dgvRogiti.CurrentRow.Cells("IDRogito").Value IsNot Nothing Then
            CurrentIDRogito = Convert.ToInt32(dgvRogiti.CurrentRow.Cells("IDRogito").Value)
        End If
    End Sub

    Private Sub btnAnnulla_Click(sender As Object, e As EventArgs) Handles btnAnnulla.Click
        ResetAllControls()
        DisAbilita()
    End Sub
End Class
