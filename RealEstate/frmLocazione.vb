Imports System.Data.OleDb

Public Class frmLocazione

    Private currentID As Integer = 0
    Private currentImmobileID As Integer = 0

    '===============================
    ' LOAD FORM
    '===============================
    Private Sub frmLocazione_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CaricaImmobili()
        ImpostaColori()
        ResetAllControlli()
        disabilitaControlli()
    End Sub

    Private Sub abilitaControlli()
        txtContratto.Enabled = True
        txtImporto.Enabled = True
        txtInquilino.Enabled = True
        cmbPagamento.Enabled = True
        dtpFine.Enabled = True
        dtpInizio.Enabled = True
        ChkAttivo.Enabled = True
        btnSalva.Enabled = True
        btnApriCartella.Enabled = False
        btnImportaFile.Enabled = False
        btnElimina.Enabled = False
        btnNuovo.Enabled = False
        btnApriCartella.Enabled = False
        btnImportaFile.Enabled = False
    End Sub

    Private Sub disabilitaControlli()
        txtContratto.Enabled = False
        txtImporto.Enabled = False
        txtInquilino.Enabled = False
        cmbPagamento.Enabled = False
        dtpFine.Enabled = False
        dtpInizio.Enabled = False
        ChkAttivo.Enabled = False
        btnSalva.Enabled = False
        btnApriCartella.Enabled = True
        btnImportaFile.Enabled = True
        btnElimina.Enabled = True
        btnNuovo.Enabled = True
    End Sub
    Private Sub ResetAllControlli()
        txtContratto.Clear()
        txtInquilino.Clear()
        txtImporto.Clear()
        ChkAttivo.Checked = False
        dtpFine.Value = Date.Today
        dtpInizio.Value = Date.Today
    End Sub


    Private Sub btnApriCartella_Click(sender As Object, e As EventArgs) Handles btnApriCartella.Click
        If dgvLocazione.CurrentRow Is Nothing Then Exit Sub

        Dim idImmobile As Integer = CInt(dgvImmobile.CurrentRow.Cells("IDImmobile").Value)
        Dim idLocazione As Integer = CInt(dgvLocazione.CurrentRow.Cells("IDLocazione").Value)

        ApriCartellaModulo("Locazione", idImmobile, idLocazione)
    End Sub



    '===============================
    ' CARICA IMMOBILI NEL dgvDati
    '===============================
    Private Sub CaricaImmobili()
        Using conn As OleDbConnection = GetConnection()
            If conn Is Nothing Then Exit Sub

            Dim sql As String = "SELECT * FROM Immobile ORDER BY Descrizione"
            Dim da As New OleDbDataAdapter(sql, conn)
            Dim dt As New DataTable()

            da.Fill(dt)
            dgvImmobile.DataSource = dt
        End Using
        dgvImmobile.Columns("IDImmobile").Width = 40
    End Sub

    '===============================
    ' SELEZIONE IMMOBILE → CARICA LOCAZIONI
    '===============================
    Private Sub dgvDati_SelectionChanged(sender As Object, e As EventArgs) Handles dgvImmobile.SelectionChanged
        If dgvImmobile.CurrentRow Is Nothing Then Exit Sub

        currentImmobileID = CInt(dgvImmobile.CurrentRow.Cells("IDImmobile").Value)
        CaricaLocazioni()
    End Sub

    '===============================
    ' CARICA LOCAZIONI NEL dgvLocazione
    '===============================
    Private Sub CaricaLocazioni()
        If currentImmobileID = 0 Then Exit Sub

        Using conn As OleDbConnection = GetConnection()
            If conn Is Nothing Then Exit Sub

            Dim sql As String =
                "SELECT * FROM Locazione 
                 WHERE IDImmobile = @ID
                 ORDER BY Inizio DESC"

            Dim da As New OleDbDataAdapter(sql, conn)
            da.SelectCommand.Parameters.AddWithValue("@ID", currentImmobileID)

            Dim dt As New DataTable()
            da.Fill(dt)

            dgvLocazione.DataSource = dt
        End Using
        dgvLocazione.Columns("IDLocazione").Width = 40

        EvidenziaAttive()
    End Sub

    '===============================
    ' EVIDENZIA LOCAZIONI ATTIVE
    '===============================
    Private Sub EvidenziaAttive()
        For Each r As DataGridViewRow In dgvLocazione.Rows
            If Not r.IsNewRow Then
                Dim attivo As Boolean = False
                If r.Cells("Attivo").Value IsNot Nothing AndAlso
                   Boolean.TryParse(r.Cells("Attivo").Value.ToString(), attivo) AndAlso attivo Then
                    r.DefaultCellStyle.BackColor = Color.LightGreen
                Else
                    r.DefaultCellStyle.BackColor = Color.White
                End If
            End If
        Next
    End Sub

    '===============================
    ' NUOVO
    '===============================
    Private Sub btnNuovo_Click(sender As Object, e As EventArgs) Handles btnNuovo.Click
        currentID = 0
        abilitaControlli()
        ResetAllControlli()

    End Sub

    '===============================
    ' DOPPIO CLIC SU LOCAZIONE → MODIFICA
    '===============================
    Private Sub dgvLocazione_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLocazione.CellDoubleClick
        If e.RowIndex < 0 Then Exit Sub
        abilitaControlli()
        Dim row As DataGridViewRow = dgvLocazione.Rows(e.RowIndex)

        currentID = CInt(row.Cells("IDLocazione").Value)
        txtInquilino.Text = row.Cells("Inquilino").Value.ToString()
        txtContratto.Text = row.Cells("Contratto").Value.ToString()
        txtImporto.Text = row.Cells("ImportoAnnuale").Value.ToString()

        If Not IsDBNull(row.Cells("Inizio").Value) Then
            dtpInizio.Value = CDate(row.Cells("Inizio").Value)
        End If
        If Not IsDBNull(row.Cells("Fine").Value) Then
            dtpFine.Value = CDate(row.Cells("Fine").Value)
        End If

        cmbPagamento.Text = row.Cells("Pagamento").Value.ToString()

        Dim attivo As Boolean = False
        Boolean.TryParse(row.Cells("Attivo").Value.ToString(), attivo)
        ChkAttivo.Checked = attivo
    End Sub

    '===============================
    ' SALVA (INSERT / UPDATE)
    '===============================
    Private Sub btnSalva_Click(sender As Object, e As EventArgs) Handles btnSalva.Click
        If currentImmobileID = 0 Then
            MessageBox.Show("Seleziona prima un immobile.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Creiamo una lista per memorizzare i nomi dei campi vuoti
        Dim campiVuoti As New List(Of String)

        ' Controlliamo ogni TextBox singolarmente
        If String.IsNullOrWhiteSpace(txtContratto.Text) Then campiVuoti.Add("- Contratto")
        If String.IsNullOrWhiteSpace(txtInquilino.Text) Then campiVuoti.Add("- Inquilino")
        If String.IsNullOrWhiteSpace(txtImporto.Text) Then campiVuoti.Add("- Importo")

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
            If conn Is Nothing Then Exit Sub

            Dim cmd As New OleDbCommand()
            cmd.Connection = conn

            If currentID = 0 Then
                ' INSERT
                cmd.CommandText =
                    "INSERT INTO Locazione 
                    (Inquilino, Contratto, ImportoAnnuale, Inizio, Fine, Pagamento, Attivo, IDImmobile)
                     VALUES (@inq, @ctr, @imp, @ini, @fin, @pag, @att, @imm)"
            Else
                ' UPDATE
                cmd.CommandText =
        "UPDATE Locazione SET 
            Inquilino=@inq, Contratto=@ctr, ImportoAnnuale=@imp, 
            Inizio=@ini, Fine=@fin, Pagamento=@pag, Attivo=@att
         WHERE IDLocazione=@id"
                ' NON aggiungere @id qui, altrimenti OleDb lo userà come valore per @inq
            End If

            ' Parametri nell'ordine esatto della query
            cmd.Parameters.AddWithValue("@inq", txtInquilino.Text)
            cmd.Parameters.AddWithValue("@ctr", txtContratto.Text)
            cmd.Parameters.AddWithValue("@imp", Val(txtImporto.Text))
            cmd.Parameters.AddWithValue("@ini", dtpInizio.Value)
            cmd.Parameters.AddWithValue("@fin", dtpFine.Value)
            cmd.Parameters.AddWithValue("@pag", cmbPagamento.Text)
            cmd.Parameters.AddWithValue("@att", ChkAttivo.Checked)

            ' Adesso aggiungi i parametri specifici per i rami IF/ELSE
            If currentID = 0 Then
                cmd.Parameters.AddWithValue("@imm", currentImmobileID)
            Else
                cmd.Parameters.AddWithValue("@id", currentID) ' L'ID va per ultimo nell'UPDATE
            End If

            cmd.ExecuteNonQuery()
        End Using

        CaricaLocazioni()
        btnNuovo.PerformClick()
        ResetAllControlli()
        disabilitaControlli()
    End Sub

    '===============================
    ' ELIMINA
    '===============================
    Private Sub btnElimina_Click(sender As Object, e As EventArgs) Handles btnElimina.Click
        If dgvLocazione.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona una locazione.")
            Exit Sub
        End If

        Dim id As Integer = CInt(dgvLocazione.CurrentRow.Cells("IDLocazione").Value)

        If MessageBox.Show("Eliminare questa locazione?", "Conferma",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then Exit Sub

        Using conn As OleDbConnection = GetConnection()
            If conn Is Nothing Then Exit Sub

            Dim cmd As New OleDbCommand("DELETE FROM Locazione WHERE IDLocazione=@id", conn)
            cmd.Parameters.AddWithValue("@id", id)
            cmd.ExecuteNonQuery()
        End Using

        CaricaLocazioni()
        btnNuovo.PerformClick()
    End Sub

    '===============================
    ' COLORI GRIGLIE
    '===============================
    Private Sub ImpostaColori()
        Dim azzurro As Color = Color.FromArgb(220, 240, 255)

        For Each dgv As DataGridView In {dgvImmobile, dgvLocazione}
            dgv.RowsDefaultCellStyle.BackColor = Color.White
            dgv.AlternatingRowsDefaultCellStyle.BackColor = azzurro
        Next
    End Sub

    Private Sub btnImportaFile_Click(sender As Object, e As EventArgs) Handles btnImportaFile.Click

        If dgvImmobile.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona un immobile.")
            Exit Sub
        End If

        Dim idImmobile As Integer = CInt(dgvImmobile.CurrentRow.Cells("IDImmobile").Value)

        If dgvLocazione.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona un record Locazione.")
            Exit Sub
        End If

        Dim idLocazione As Integer = CInt(dgvLocazione.CurrentRow.Cells("IDLocazione").Value)

        ImportaFileNelPercorso("Locazione", idImmobile, idLocazione)

    End Sub

    Private Sub btnAnnulla_Click(sender As Object, e As EventArgs) Handles btnAnnulla.Click
        ResetAllControlli()
        disabilitaControlli()
    End Sub
End Class
