Imports System.Data
Imports System.Data.OleDb
Imports System.Drawing

Public Class frmAgenda
    '==========================
    ' VARIABILI GLOBALI
    '==========================
    Private CurrentIDAgenda As Integer = -1
    Private baseTable As DataTable
    Private currentFattoFilter As String = "TUTTI"
    Private currentDateFilter As Date? = Nothing
    Private currentSearchText As String = ""
    Private UltimaDataSelezionata As Date? = Nothing
    Private agendaToolTip As New ToolTip()

    '==========================
    ' DEBUG
    '==========================
    Private Sub LogErrore(ex As Exception, posizione As String, Optional valore As Object = Nothing)
        Dim msg As String =
            "ERRORE in: " & posizione & vbCrLf &
            "Messaggio: " & ex.Message & vbCrLf &
            "Valore: " & If(valore Is Nothing, "(null)", valore.ToString())
        MessageBox.Show(msg, "DEBUG", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    '==========================
    ' SAFEDATE
    '==========================
    Private Function SafeDate(value As Object) As Date?
        If value Is Nothing OrElse IsDBNull(value) Then Return Nothing
        Dim d As Date
        If Date.TryParse(value.ToString(), d) Then Return d
        Return Nothing
    End Function

    '==========================
    ' LOAD FORM
    '==========================
    Private Sub FrmAgenda_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try

            CaricaComboAvanzamento()
            CaricaAgenda()
            DisabilitaControlli()
            ControllaNotifiche()
            CaricaComboImmobile()
            CaricaComboTipoAttivita()
        Catch ex As Exception
            LogErrore(ex, "FrmAgenda_Load")
        End Try
    End Sub

    Private Sub btnApriCartella_Click(sender As Object, e As EventArgs) Handles btnApriCartella.Click
        If dgvAgenda.CurrentRow Is Nothing Then Exit Sub

        Dim idAttivita As Integer = CInt(dgvAgenda.CurrentRow.Cells("IDAgenda").Value)

        ApriCartellaAgenda(idAttivita)

    End Sub


    '==========================
    ' CARICAMENTO COMBO IMMOBILI
    '==========================
    Private Sub CaricaComboImmobile()
        Try
            Using conn = DatabaseModule.GetConnection()
                Dim da As New OleDbDataAdapter("SELECT Descrizione FROM Immobile ORDER BY Descrizione", conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                cmbImmobile.DataSource = dt
                cmbImmobile.DisplayMember = "Descrizione"
                cmbImmobile.ValueMember = "Descrizione"
                cmbImmobile.SelectedIndex = -1
            End Using
        Catch ex As Exception
            LogErrore(ex, "CaricaComboImmobile")
        End Try
    End Sub

    Private Sub CaricaComboTipoAttivita()
        Try
            Using conn = DatabaseModule.GetConnection()
                Dim da As New OleDbDataAdapter("SELECT Attivita FROM TipoAttivita ORDER BY Attivita", conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                cmbTipoAttivita.DataSource = dt
                cmbTipoAttivita.DisplayMember = "Attivita"
                cmbTipoAttivita.ValueMember = "Attivita"
                cmbTipoAttivita.SelectedIndex = -1
            End Using
        Catch ex As Exception
            LogErrore(ex, "CaricaComboTipoAttivita")
        End Try
    End Sub

    Private Sub CaricaComboAvanzamento()
        Try
            Using conn = DatabaseModule.GetConnection()
                Dim da As New OleDbDataAdapter("SELECT Avanzamento FROM Avanzamento ORDER BY Avanzamento", conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                cmbAvanzamento.DataSource = dt
                cmbAvanzamento.DisplayMember = "Avanzamento"
                cmbAvanzamento.ValueMember = "Avanzamento"
                cmbAvanzamento.SelectedIndex = -1
            End Using
        Catch ex As Exception
            LogErrore(ex, "CaricaComboAvanzamento")
        End Try
    End Sub


    Private Sub CaricaAgenda()
        Try
            '===========================================================
            ' 1) CARICA DATI DAL DATABASE
            '===========================================================
            Using conn = DatabaseModule.GetConnection()
                Dim da As New OleDbDataAdapter("SELECT * FROM [Agenda] ORDER BY [DataScadenza] ASC", conn)
                baseTable = New DataTable()
                da.Fill(baseTable)
            End Using

            '===========================================================
            ' 2) CONVERSIONE DELLA COLONNA FATTO IN STRINGA "SI"/"NO"
            '===========================================================
            If baseTable.Columns("Fatto").DataType IsNot GetType(String) Then

                Dim colStr As New DataColumn("FattoStr", GetType(String))
                baseTable.Columns.Add(colStr)

                For Each r As DataRow In baseTable.Rows
                    Dim s As String = r("Fatto").ToString().Trim().ToUpper()
                    Dim val As Boolean = (s = "TRUE" OrElse s = "1" OrElse s = "SI" OrElse s = "✓")
                    r("FattoStr") = If(val, "SI", "NO")
                Next

                baseTable.Columns.Remove("Fatto")
                colStr.ColumnName = "Fatto"
            End If

            '===========================================================
            ' 3) ASSEGNA DATI ALLA GRIGLIA
            '===========================================================
            dgvAgenda.DataSource = baseTable.DefaultView

            '===========================================================
            ' 5) ORDINE COLONNE, CALENDARIO, FILTRI
            '===========================================================
            ImpostaOrdineColonne()
            AggiornaBoldedDatesCalendario()
            ApplicaFiltri()

        Catch ex As Exception
            LogErrore(ex, "CaricaAgenda")
        End Try
    End Sub

    Private Sub ImpostaOrdineColonne()
        Try
            If dgvAgenda.Columns.Count = 0 Then Exit Sub

            dgvAgenda.Columns("IDAgenda").DisplayIndex = 0
            dgvAgenda.Columns("Descrizione").DisplayIndex = 1
            dgvAgenda.Columns("TipoAttivita").DisplayIndex = 2
            dgvAgenda.Columns("Immobile").DisplayIndex = 3
            dgvAgenda.Columns("Avanzamento").DisplayIndex = 4
            dgvAgenda.Columns("DataScadenza").DisplayIndex = 5
            dgvAgenda.Columns("DataInserimento").DisplayIndex = 6
            dgvAgenda.Columns("Fatto").DisplayIndex = 7
            dgvAgenda.Columns("Note").DisplayIndex = 8

            dgvAgenda.ReadOnly = True
            dgvAgenda.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvAgenda.MultiSelect = False
        Catch ex As Exception
            LogErrore(ex, "ImpostaOrdineColonne")
        End Try
    End Sub

    '==========================
    ' FILTRI
    '==========================
    Private Sub ApplicaFiltri()
        Try
            If baseTable Is Nothing Then Exit Sub

            Dim parts As New List(Of String)

            '---------------------------------------------------------
            ' FILTRO FATTO (ora è una STRINGA "SI"/"NO")
            '---------------------------------------------------------
            Select Case currentFattoFilter
                Case "SI"
                    parts.Add("Fatto = 'SI'")
                Case "NO"
                    parts.Add("Fatto = 'NO'")
            End Select

            '---------------------------------------------------------
            ' FILTRO DATA
            '---------------------------------------------------------
            If currentDateFilter.HasValue Then
                parts.Add($"DataScadenza = #{currentDateFilter.Value:MM/dd/yyyy}#")
            End If

            '---------------------------------------------------------
            ' FILTRO TESTO LIBERO
            '---------------------------------------------------------
            If Not String.IsNullOrWhiteSpace(currentSearchText) Then
                Dim t = currentSearchText.Replace("'", "''")
                parts.Add($"(Descrizione LIKE '%{t}%' OR TipoAttivita LIKE '%{t}%' OR Lotto LIKE '%{t}%' OR Avanzamento LIKE '%{t}%' OR Note LIKE '%{t}%')")
            End If

            '---------------------------------------------------------
            ' APPLICA FILTRO
            '---------------------------------------------------------
            baseTable.DefaultView.RowFilter = String.Join(" AND ", parts)

        Catch ex As Exception
            LogErrore(ex, "ApplicaFiltri")
        End Try
    End Sub


    Private Sub txtCerca_TextChanged(sender As Object, e As EventArgs) Handles txtCerca.TextChanged
        currentSearchText = txtCerca.Text
        ApplicaFiltri()
    End Sub

    Private Sub btnFattoSi_Click(sender As Object, e As EventArgs) Handles btnFattoSi.Click
        currentFattoFilter = "SI"
        ApplicaFiltri()
    End Sub

    Private Sub btnFattoNo_Click(sender As Object, e As EventArgs) Handles btnFattoNo.Click
        currentFattoFilter = "NO"
        ApplicaFiltri()
    End Sub

    Private Sub btnFattoTutti_Click(sender As Object, e As EventArgs) Handles btnFattoTutti.Click
        currentFattoFilter = "TUTTI"
        ApplicaFiltri()
    End Sub

    '==========================
    ' CALENDARIO
    '==========================
    Private Sub AggiornaBoldedDatesCalendario()
        Try
            calAgenda.BoldedDates = Array.Empty(Of Date)()
            If baseTable Is Nothing Then Exit Sub

            Dim dates As New List(Of Date)

            For Each r As DataRow In baseTable.Rows
                Dim d? As Date = SafeDate(r("DataScadenza"))
                If d.HasValue AndAlso Not dates.Contains(d.Value.Date) Then
                    dates.Add(d.Value.Date)
                End If
            Next

            calAgenda.BoldedDates = dates.ToArray()
            calAgenda.UpdateBoldedDates()
        Catch ex As Exception
            LogErrore(ex, "AggiornaBoldedDatesCalendario")
        End Try
    End Sub

    Private Sub calAgenda_DateSelected(sender As Object, e As DateRangeEventArgs) Handles calAgenda.DateSelected
        Try
            Dim dataSel As Date = e.Start.Date

            If UltimaDataSelezionata.HasValue AndAlso UltimaDataSelezionata.Value = dataSel Then
                UltimaDataSelezionata = Nothing
                currentDateFilter = Nothing
                ApplicaFiltri()
                agendaToolTip.Hide(calAgenda)
                Exit Sub
            End If

            UltimaDataSelezionata = dataSel
            currentDateFilter = dataSel
            ApplicaFiltri()
            MostraTooltipPerData(dataSel)
        Catch ex As Exception
            LogErrore(ex, "calAgenda_DateSelected")
        End Try
    End Sub

    Private Sub MostraTooltipPerData(dataSel As Date)
        Try
            If baseTable Is Nothing Then Exit Sub

            Dim elenco As New List(Of String)

            For Each r As DataRow In baseTable.Rows

                ' --- CORREZIONE: interpretare SI/NO ---
                Dim fatto As Boolean = False
                Dim v As Object = r("Fatto")
                If v IsNot Nothing AndAlso v IsNot DBNull.Value Then
                    fatto = (v.ToString().Trim().ToUpper() = "SI")
                End If
                ' --------------------------------------

                ' Se fatto = True, non lo mostriamo nel tooltip
                If fatto Then Continue For

                Dim d? As Date = SafeDate(r("DataScadenza"))
                If Not d.HasValue Then Continue For

                If d.Value = dataSel Then
                    elenco.Add(r("Descrizione").ToString())
                End If
            Next

            If elenco.Count > 0 Then
                Dim testo As String = String.Join(vbCrLf, elenco)
                agendaToolTip.Show(testo, calAgenda)
            Else
                agendaToolTip.Hide(calAgenda)
            End If

        Catch ex As Exception
            LogErrore(ex, "MostraTooltipPerData", dataSel.ToString())
        End Try
    End Sub


    '==========================
    ' FORMATTAZIONE GRIGLIA
    '==========================
    Private Sub dgvAgenda_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvAgenda.CellFormatting
        Try
            If e.RowIndex < 0 Then Exit Sub

            Dim row As DataGridViewRow = dgvAgenda.Rows(e.RowIndex)

            ' Badge SI / NO (oppure ✓ / ✗ se vuoi)
            If dgvAgenda.Columns(e.ColumnIndex).Name = "Fatto" Then
                If e.Value IsNot Nothing Then
                    Dim s As String = e.Value.ToString().Trim().ToUpper()
                    e.Value = If(s = "SI", "SI", "NO")   ' oppure If(s = "SI", "✓", "✗")
                End If
            End If

            ' Colori scadenze
            If dgvAgenda.Columns(e.ColumnIndex).Name = "DataScadenza" Then
                Dim dataScad? As Date = SafeDate(e.Value)
                If Not dataScad.HasValue Then Exit Sub

                ' 🔴 QUI ERA L'ERRORE: CBool su "SI"
                Dim fatto As Boolean = False
                Dim vFatto As Object = row.Cells("Fatto").Value
                If vFatto IsNot Nothing AndAlso vFatto IsNot DBNull.Value Then
                    Dim sFatto As String = vFatto.ToString().Trim().ToUpper()
                    fatto = (sFatto = "SI")
                End If
                ' 🔴 FINE CORREZIONE

                If fatto Then
                    row.DefaultCellStyle.BackColor = Color.LightGreen
                ElseIf dataScad.Value < Today Then
                    row.DefaultCellStyle.BackColor = Color.LightCoral
                ElseIf dataScad.Value <= Today.AddDays(3) Then
                    row.DefaultCellStyle.BackColor = Color.Khaki
                Else
                    row.DefaultCellStyle.BackColor = Color.White
                End If
            End If

        Catch ex As Exception
            LogErrore(ex, "dgvAgenda_CellFormatting", $"Row={e.RowIndex}, Col={e.ColumnIndex}")
        End Try
    End Sub


    '==========================
    ' DATAERROR
    '==========================
    Private Sub dgvAgenda_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles dgvAgenda.DataError
        e.ThrowException = False
    End Sub
    '==========================
    ' NOTIFICHE
    '==========================
    Private Sub ControllaNotifiche()
        Try
            If baseTable Is Nothing Then Exit Sub

            Dim scadute As New List(Of String)
            Dim prossime As New List(Of String)

            For Each r As DataRow In baseTable.Rows

                ' --- CORREZIONE QUI ---
                Dim fatto As Boolean = False
                If Not IsDBNull(r("Fatto")) Then
                    Dim s As String = r("Fatto").ToString().Trim().ToUpper()
                    fatto = (s = "SI")
                End If
                ' -----------------------

                If fatto Then Continue For

                Dim d? As Date = SafeDate(r("DataScadenza"))
                If Not d.HasValue Then Continue For

                If d.Value < Today Then
                    scadute.Add(r("Descrizione").ToString())
                ElseIf d.Value <= Today.AddDays(3) Then
                    prossime.Add(r("Descrizione").ToString())
                End If
            Next

            Dim msg As String = ""

            If scadute.Count > 0 Then
                msg &= "⚠ Attività SCADUTE:" & vbCrLf & String.Join(vbCrLf, scadute) & vbCrLf & vbCrLf
            End If

            If prossime.Count > 0 Then
                msg &= "⏳ Attività in scadenza entro 3 giorni:" & vbCrLf & String.Join(vbCrLf, prossime)
            End If

            If msg <> "" Then
                MessageBox.Show(msg, "Promemoria attività", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        Catch ex As Exception
            LogErrore(ex, "ControllaNotifiche")
        End Try
    End Sub


    '==========================
    ' GESTIONE CONTROLLI
    '==========================
    Private Sub AbilitaControlli()
        txtDescrizione.Enabled = True
        txtNote.Enabled = True
        cmbImmobile.Enabled = True
        cmbTipoAttivita.Enabled = True
        cmbAvanzamento.Enabled = True
        dtpDataInserimento.Enabled = True
        dtpDataScadenza.Enabled = True
        chkFatto.Enabled = True
        btnSalva.Enabled = True
        btnElimina.Enabled = False
        btnApriCartella.Enabled = False
        btnFattoNo.Enabled = False
        btnFattoSi.Enabled = False
        btnFattoTutti.Enabled = False
        calAgenda.Enabled = False

    End Sub

    Private Sub DisabilitaControlli()
        txtDescrizione.Enabled = False
        txtNote.Enabled = False
        cmbImmobile.Enabled = False
        cmbTipoAttivita.Enabled = False
        cmbAvanzamento.Enabled = False
        dtpDataInserimento.Enabled = False
        dtpDataScadenza.Enabled = False
        chkFatto.Enabled = False
        btnSalva.Enabled = False
        btnElimina.Enabled = True
        btnFattoNo.Enabled = True
        btnFattoSi.Enabled = True
        btnFattoTutti.Enabled = True
        btnNuovo.Enabled = True
        btnApriCartella.Enabled = True
        calAgenda.Enabled = True
    End Sub

    Private Sub PulisciCampi()
        txtDescrizione.Clear()
        txtNote.Clear()
        cmbImmobile.SelectedIndex = -1
        cmbTipoAttivita.SelectedIndex = -1
        cmbAvanzamento.SelectedIndex = -1
        dtpDataInserimento.Value = Today
        dtpDataScadenza.Value = Today
        chkFatto.Checked = False
        CurrentIDAgenda = -1
    End Sub

    '==========================
    ' NUOVO
    '==========================
    Private Sub btnNuovo_Click(sender As Object, e As EventArgs) Handles btnNuovo.Click
        Try
            PulisciCampi()
            CurrentIDAgenda = -1
            AbilitaControlli()
        Catch ex As Exception
            LogErrore(ex, "btnNuovo_Click")
        End Try
    End Sub

    '==========================
    ' SALVA (PARAMETRI “?”)
    '==========================
    Private Sub btnSalva_Click(sender As Object, e As EventArgs) Handles btnSalva.Click
        ' Lista per raccogliere i campi non compilati
        Dim campiMancanti As New List(Of String)

        ' Controllo selettivo per ogni tipo di controllo
        If String.IsNullOrWhiteSpace(txtDescrizione.Text) Then campiMancanti.Add("- Descrizione")
        If String.IsNullOrWhiteSpace(cmbTipoAttivita.Text) Then campiMancanti.Add("- Tipo Attività")
        If String.IsNullOrWhiteSpace(cmbImmobile.Text) Then campiMancanti.Add("- Immobile")
        If String.IsNullOrWhiteSpace(cmbAvanzamento.Text) Then campiMancanti.Add("- Avanzamento")
        If String.IsNullOrWhiteSpace(txtNote.Text) Then campiMancanti.Add("- Note")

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

        Try
            Using conn = DatabaseModule.GetConnection()

                Dim sql As String

                If CurrentIDAgenda = -1 Then
                    sql = "INSERT INTO [Agenda] ([Descrizione], [TipoAttivita], [Immobile], [Avanzamento], [Note], [DataInserimento], [DataScadenza], Fatto) " &
                          "VALUES (?, ?, ?, ?, ?, ?, ?, ?)"
                Else
                    sql = "UPDATE [Agenda] SET [Descrizione] = ?, [TipoAttivita] = ?, [Immobile] = ?, [Avanzamento] = ?, [Note] = ?, [DataInserimento] = ?, [DataScadenza] = ?, Fatto = ? WHERE [IDAgenda] = ?"
                End If

                Using cmd As New OleDbCommand(sql, conn)

                    ' Ordine dei parametri = ordine dei ?
                    cmd.Parameters.Add("?", OleDbType.VarWChar).Value = txtDescrizione.Text
                    cmd.Parameters.Add("?", OleDbType.VarWChar).Value = cmbTipoAttivita.Text
                    cmd.Parameters.Add("?", OleDbType.VarWChar).Value = cmbImmobile.Text
                    cmd.Parameters.Add("?", OleDbType.VarWChar).Value = cmbAvanzamento.Text
                    cmd.Parameters.Add("?", OleDbType.VarWChar).Value = txtNote.Text

                    cmd.Parameters.Add("?", OleDbType.Date).Value = dtpDataInserimento.Value
                    cmd.Parameters.Add("?", OleDbType.Date).Value = dtpDataScadenza.Value

                    cmd.Parameters.Add("?", OleDbType.Boolean).Value = chkFatto.Checked

                    If CurrentIDAgenda > 0 Then
                        cmd.Parameters.Add("?", OleDbType.Integer).Value = CurrentIDAgenda
                    End If

                    Try
                        cmd.ExecuteNonQuery()
                    Catch ex As Exception
                        LogErrore(ex, "Esecuzione SQL", sql)
                        Exit Sub
                    End Try

                End Using
            End Using

            MessageBox.Show("Salvataggio completato.")
            CaricaAgenda()
            DisabilitaControlli()

        Catch ex As Exception
            LogErrore(ex, "btnSalva_Click (blocco esterno)")
        End Try
    End Sub

    '==========================
    ' ELIMINA
    '==========================
    Private Sub btnElimina_Click(sender As Object, e As EventArgs) Handles btnElimina.Click
        Try
            If CurrentIDAgenda <= 0 Then
                MessageBox.Show("Seleziona un record da eliminare.")
                Return
            End If

            If MessageBox.Show("Confermi eliminazione?", "Elimina", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
                Return
            End If

            Using conn = DatabaseModule.GetConnection()
                Using cmd As New OleDbCommand("DELETE FROM [Agenda] WHERE IDAgenda=?", conn)
                    cmd.Parameters.Add("?", OleDbType.Integer).Value = CurrentIDAgenda
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Record eliminato.")
            CaricaAgenda()
            DisabilitaControlli()

        Catch ex As Exception
            LogErrore(ex, "btnElimina_Click", CurrentIDAgenda)
        End Try
    End Sub
    '==========================
    ' DOPPIO CLICK GRIGLIA
    '==========================
    Private Sub dgvAgenda_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAgenda.CellDoubleClick
        Try
            If e.RowIndex < 0 Then Exit Sub

            Dim row As DataGridViewRow = dgvAgenda.Rows(e.RowIndex)
            If row.Cells("IDAgenda").Value Is DBNull.Value Then Exit Sub

            CurrentIDAgenda = CInt(row.Cells("IDAgenda").Value)

            txtDescrizione.Text = row.Cells("Descrizione").Value.ToString()
            cmbTipoAttivita.Text = row.Cells("TipoAttivita").Value.ToString()
            cmbImmobile.Text = row.Cells("Immobile").Value.ToString()
            cmbAvanzamento.Text = row.Cells("Avanzamento").Value.ToString()
            txtNote.Text = row.Cells("Note").Value.ToString()

            Dim dIns? As Date = SafeDate(row.Cells("DataInserimento").Value)
            If dIns.HasValue Then dtpDataInserimento.Value = dIns.Value

            Dim dScad? As Date = SafeDate(row.Cells("DataScadenza").Value)
            If dScad.HasValue Then dtpDataScadenza.Value = dScad.Value

            '===========================================================
            '  CORREZIONE: interpretare "SI"/"NO" senza usare CBool
            '===========================================================
            Dim fatto As Boolean = False
            Dim vFatto As Object = row.Cells("Fatto").Value

            If vFatto IsNot Nothing AndAlso vFatto IsNot DBNull.Value Then
                Dim s As String = vFatto.ToString().Trim().ToUpper()
                fatto = (s = "SI")
            End If

            chkFatto.Checked = fatto
            '===========================================================

            AbilitaControlli()

        Catch ex As Exception
            LogErrore(ex, "dgvAgenda_CellDoubleClick", $"Row={e.RowIndex}")
        End Try
    End Sub

    Private Sub dgvAgenda_SelectionChanged(sender As Object, e As EventArgs) Handles dgvAgenda.SelectionChanged
        If dgvAgenda.CurrentRow Is Nothing Then
            CurrentIDAgenda = -1
            Exit Sub
        End If

        CurrentIDAgenda = CInt(dgvAgenda.CurrentRow.Cells("IDAgenda").Value)
    End Sub

    Private Sub btnAnnulla_Click(sender As Object, e As EventArgs) Handles btnAnnulla.Click
        DisabilitaControlli()
        PulisciCampi()
    End Sub
End Class