Imports System.Data.OleDb

Public Class frmAutorizzazione

    Private CurrentIDAutorizzazione As Integer = 0

    '========================================================
    ' LOAD FORM
    '========================================================
    Private Sub frmAutorizzazione_Load(sender As Object, e As EventArgs) Handles Me.Load
        CaricaTipoAutorizzazione()
        CaricaAutorizzazioni()
        ImpostaColori()
        DisAbilita()
        ResetAllControls()
    End Sub



    '========================================================
    ' RESET STATO ORIGINALE
    '========================================================

    Private Sub DisAbilita()
        ' Disabilita tutti i controlli
        cmbTipoAutorizzazione.Enabled = False
        txtNumero.Enabled = False
        dtpData.Enabled = False
        txtComune.Enabled = False
        txtProvincia.Enabled = False
        txtMqAutorizzati.Enabled = False
        txtMcAutorizzati.Enabled = False

        ' Pulsanti
        btnSalva.Enabled = False
        btnNuovo.Enabled = True
        btnElimina.Enabled = True
        btnRelazioni.Enabled = True
        btnApriCartella.Enabled = True
        btnImportaDocumenti.Enabled = True
    End Sub
    Private Sub ResetAllControls()
        ' Pulisci campi
        cmbTipoAutorizzazione.SelectedIndex = -1
        txtNumero.Clear()
        txtComune.Clear()
        txtProvincia.Clear()
        txtMqAutorizzati.Clear()
        txtMcAutorizzati.Clear()

        dtpData.Value = Date.Today
    End Sub

    Private Sub Abilita()
        cmbTipoAutorizzazione.Enabled = True
        txtNumero.Enabled = True
        dtpData.Enabled = True
        txtComune.Enabled = True
        txtProvincia.Enabled = True
        txtMqAutorizzati.Enabled = True
        txtMcAutorizzati.Enabled = True
        btnSalva.Enabled = True
        btnNuovo.Enabled = False
        btnElimina.Enabled = False
        btnRelazioni.Enabled = False
        btnApriCartella.Enabled = False
        btnImportaDocumenti.Enabled = False
    End Sub
    '========================================================
    ' CARICA COMBO TIPO AUTORIZZAZIONE
    '========================================================
    Private Sub CaricaTipoAutorizzazione()
        Using conn As OleDbConnection = GetConnection()
            Dim sql As String = "SELECT IDTipoAutorizzazione, Descrizione FROM TipoAutorizzazione ORDER BY Descrizione"
            Dim da As New OleDbDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)

            cmbTipoAutorizzazione.DataSource = dt
            cmbTipoAutorizzazione.DisplayMember = "Descrizione"
            cmbTipoAutorizzazione.ValueMember = "IDTipoAutorizzazione"
        End Using
    End Sub

    '========================================================
    ' CARICA AUTORIZZAZIONI
    '========================================================
    Private Sub CaricaAutorizzazioni()
        Using conn As OleDbConnection = GetConnection()
            Dim sql As String = "SELECT * FROM Autorizzazione ORDER BY Data DESC"
            Dim da As New OleDbDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvAutorizzazioni.DataSource = dt
        End Using
        dgvAutorizzazioni.Columns(0).Width = 40
    End Sub

    '========================================================
    ' NUOVO
    '========================================================
    Private Sub btnNuovo_Click(sender As Object, e As EventArgs) Handles btnNuovo.Click
        CurrentIDAutorizzazione = 0

        Abilita()
        ResetAllControls()

        cmbTipoAutorizzazione.Focus()
    End Sub

    '========================================================
    ' CAMBIO TIPO AUTORIZZAZIONE → abilita Salva
    '========================================================
    Private Sub cmbTipoAutorizzazione_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTipoAutorizzazione.SelectedIndexChanged
        If cmbTipoAutorizzazione.SelectedIndex >= 0 Then

        End If
    End Sub

    '========================================================
    ' DOPPIO CLIC → MODIFICA
    '========================================================
    Private Sub dgvAutorizzazioni_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAutorizzazioni.CellDoubleClick
        If e.RowIndex < 0 Then Exit Sub
        Abilita()
        Dim r = dgvAutorizzazioni.Rows(e.RowIndex)
        CurrentIDAutorizzazione = CInt(r.Cells("IDAutorizzazione").Value)

        ' Controlliamo se la cella non è nulla e non è vuota
        If Not IsDBNull(r.Cells("TipoAutorizzazione").Value) AndAlso
            Not String.IsNullOrWhiteSpace(r.Cells("TipoAutorizzazione").Value.ToString()) Then

            ' Usiamo .Text perché nella griglia hai le descrizioni (Concessione, CILA, ecc.)
            cmbTipoAutorizzazione.Text = r.Cells("TipoAutorizzazione").Value.ToString()
        Else
            ' Se la cella è vuota (come nella tua riga 7), deselezioniamo la ComboBox
            cmbTipoAutorizzazione.SelectedIndex = -1
        End If



        'cmbTipoAutorizzazione.SelectedValue = r.Cells("TipoAutorizzazione").Value
        txtNumero.Text = r.Cells("Numero").Value.ToString()
        txtComune.Text = r.Cells("Comune").Value.ToString()
        txtProvincia.Text = r.Cells("Provincia").Value.ToString()
        txtMqAutorizzati.Text = r.Cells("MqAutorizzati").Value.ToString()
        txtMcAutorizzati.Text = r.Cells("McAutorizzati").Value.ToString()

        If Not IsDBNull(r.Cells("Data").Value) Then
            dtpData.Value = CDate(r.Cells("Data").Value)
        End If

    End Sub

    '========================================================
    ' SALVA (INSERT / UPDATE)
    '========================================================
    Private Sub btnSalva_Click(sender As Object, e As EventArgs) Handles btnSalva.Click

        ' Lista per raccogliere i campi non compilati
        Dim campiMancanti As New List(Of String)

        ' Controllo selettivo per ogni tipo di controllo
        If String.IsNullOrWhiteSpace(cmbTipoAutorizzazione.Text) Then campiMancanti.Add("- Tipo Autorizzazione")
        If String.IsNullOrWhiteSpace(txtNumero.Text) Then campiMancanti.Add("- Numero")
        If String.IsNullOrWhiteSpace(dtpData.Text) Then campiMancanti.Add("- Data")
        If String.IsNullOrWhiteSpace(txtComune.Text) Then campiMancanti.Add("- Comune")
        If String.IsNullOrWhiteSpace(txtProvincia.Text) Then campiMancanti.Add("- Provincia")
        If String.IsNullOrWhiteSpace(txtMqAutorizzati.Text) Then campiMancanti.Add("- Mq Autorizzati")
        If String.IsNullOrWhiteSpace(txtMcAutorizzati.Text) Then campiMancanti.Add("- Mc Autorizzati")

        ' Se la lista non è vuota, mostriamo il box di scelta
        If campiMancanti.Count > 0 Then
            Dim messaggio As String = "Attenzione, i seguenti dati sono mancanti:" & vbCrLf &
                              String.Join(vbCrLf, campiMancanti) & vbCrLf & vbCrLf &
                              "Vuoi procedere comunque con il salvataggio?"

            Dim risultato As DialogResult = MessageBox.Show(messaggio,
                                                    "Conferma Inserimento",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question)

            ' Se l'utente clicca NO, usciamo dalla routine
            If risultato = DialogResult.No Then
                Exit Sub
            End If
        End If

        Using conn As OleDbConnection = GetConnection()
            Dim cmd As New OleDbCommand()
            cmd.Connection = conn

            If CurrentIDAutorizzazione = 0 Then
                cmd.CommandText =
                    "INSERT INTO Autorizzazione 
                    (TipoAutorizzazione, Numero, Data, Comune, Provincia, McAutorizzati, MqAutorizzati)
                     VALUES (@tipo, @num, @data, @com, @prov, @mc, @mq)"
            Else
                cmd.CommandText =
                    "UPDATE Autorizzazione SET
                        TipoAutorizzazione=@tipo,
                        Numero=@num,
                        Data=@data,
                        Comune=@com,
                        Provincia=@prov,
                        McAutorizzati=@mc,
                        MqAutorizzati=@mq
                     WHERE IDAutorizzazione=@id"
                cmd.Parameters.AddWithValue("@id", CurrentIDAutorizzazione)
            End If

            cmd.Parameters.AddWithValue("@tipo", cmbTipoAutorizzazione.Text)
            cmd.Parameters.AddWithValue("@num", txtNumero.Text)
            cmd.Parameters.AddWithValue("@data", dtpData.Value)
            cmd.Parameters.AddWithValue("@com", txtComune.Text)
            cmd.Parameters.AddWithValue("@prov", txtProvincia.Text)

            Dim mc As Decimal
            Decimal.TryParse(txtMcAutorizzati.Text, mc)
            cmd.Parameters.AddWithValue("@mc", mc)

            Dim mq As Decimal
            Decimal.TryParse(txtMqAutorizzati.Text, mq)
            cmd.Parameters.AddWithValue("@mq", mq)

            cmd.ExecuteNonQuery()
        End Using

        CaricaAutorizzazioni()
        ResetAllControls()
        DisAbilita()
    End Sub

    '========================================================
    ' ELIMINA
    '========================================================
    Private Sub btnElimina_Click(sender As Object, e As EventArgs) Handles btnElimina.Click
        If dgvAutorizzazioni.CurrentRow Is Nothing Then Exit Sub

        Dim id As Integer = CInt(dgvAutorizzazioni.CurrentRow.Cells("IDAutorizzazione").Value)

        If MessageBox.Show("Eliminare questa autorizzazione?", "Conferma",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then Exit Sub

        Try
            Using conn As OleDbConnection = GetConnection()
                Dim cmd As New OleDbCommand("DELETE FROM Autorizzazione WHERE IDAutorizzazione=@id", conn)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using

            CaricaAutorizzazioni()
            ResetAllControls()

        Catch ex As OleDbException
            ' Codice errore tipico di violazione integrità referenziale
            If ex.Message.Contains("referential") Or ex.Message.Contains("correlati") Then

                Dim risposta = MessageBox.Show(
                "Impossibile eliminare: esistono relazioni con immobili." & vbCrLf &
                "Vuoi eliminare anche tutte le relazioni collegate?",
                "Relazioni presenti",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)

                If risposta = DialogResult.Yes Then
                    ' Elimina prima le relazioni
                    Using conn As OleDbConnection = GetConnection()
                        Dim cmdRel As New OleDbCommand(
                        "DELETE FROM ImmobileAutorizzazione WHERE IDAutorizzazione=@id", conn)
                        cmdRel.Parameters.AddWithValue("@id", id)
                        cmdRel.ExecuteNonQuery()
                    End Using

                    ' Ora elimina l'autorizzazione
                    Using conn As OleDbConnection = GetConnection()
                        Dim cmd As New OleDbCommand(
                        "DELETE FROM Autorizzazione WHERE IDAutorizzazione=@id", conn)
                        cmd.Parameters.AddWithValue("@id", id)
                        cmd.ExecuteNonQuery()
                    End Using

                    CaricaAutorizzazioni()
                    ResetAllControls()
                End If

            Else
                ' Altri errori non previsti
                MessageBox.Show("Errore: " & ex.Message)
            End If
        End Try
    End Sub

    '========================================================
    ' COLORI GRIGLIE
    '========================================================
    Private Sub ImpostaColori()
        Dim azzurro As Color = Color.FromArgb(220, 240, 255)
        dgvAutorizzazioni.RowsDefaultCellStyle.BackColor = Color.White
        dgvAutorizzazioni.AlternatingRowsDefaultCellStyle.BackColor = azzurro
    End Sub

    '========================================================
    ' APRE IL FORM PER ALLACCIARE RELAZIONE CON IMMOBILI
    '========================================================
    Private Sub btnRelazioni_Click(sender As Object, e As EventArgs) Handles btnRelazioni.Click
        Dim f As New frmImmobileAutorizzazione
        f.ShowDialog()
    End Sub

    Private Sub btnApriCartella_Click(sender As Object, e As EventArgs) Handles btnApriCartella.Click
        If CurrentIDAutorizzazione <= 0 Then
            MessageBox.Show("Seleziona un'autorizzazione.")
            Exit Sub
        End If

        ApriCartellaAutorizzazione(CurrentIDAutorizzazione)
    End Sub

    Private Sub btnImportaDocumenti_Click(sender As Object, e As EventArgs) Handles btnImportaDocumenti.Click
        If CurrentIDAutorizzazione <= 0 Then
            MessageBox.Show("Seleziona un'autorizzazione.")
            Exit Sub
        End If

        ImportaFileAutorizzazione(CurrentIDAutorizzazione)
    End Sub

    Private Sub dgvAutorizzazioni_SelectionChanged(sender As Object, e As EventArgs) Handles dgvAutorizzazioni.SelectionChanged
        If dgvAutorizzazioni.CurrentRow Is Nothing Then Exit Sub

        CurrentIDAutorizzazione = CInt(dgvAutorizzazioni.CurrentRow.Cells("IDAutorizzazione").Value)
    End Sub

    Private Sub btnAnnulla_Click(sender As Object, e As EventArgs) Handles btnAnnulla.Click
        ResetAllControls()
        DisAbilita()
    End Sub
End Class
