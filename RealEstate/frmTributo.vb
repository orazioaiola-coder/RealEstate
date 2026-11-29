Imports System.Data.OleDb

Public Class frmTributo

    Private currentID As Integer = 0
    Private currentImmobileID As Integer = 0

    '========================================================
    ' LOAD FORM
    '========================================================
    Private Sub frmTributo_Load(sender As Object, e As EventArgs) Handles Me.Load
        CaricaImmobili()
        CaricaTipoTributo()
        ImpostaColori()
        ResetAllControls()
        Disabilita()
    End Sub

    '========================================================
    ' ABILITAZIONE, DISABILITAZIONE E RESET DEI CONTROLLI
    '========================================================
    Private Sub Abilita()
        cmbTipo.Enabled = True
        txtImporto.Enabled = True
        dtpScadenza.Enabled = True
        ChkPagato.Enabled = True
        dtpPagato.Enabled = True
        ChkPagato.Checked = False
        dtpScadenza.Value = Date.Today
        dtpPagato.Value = Date.Today

        btnSalva.Enabled = True
        btnImportaFile.Enabled = False
        btnApriCartella.Enabled = False
        btnElimina.Enabled = False
        btnNuovo.Enabled = False
        btnIMU.Enabled = False
        cmbTipo.Focus()
    End Sub

    Private Sub Disabilita()
        cmbTipo.Enabled = False
        txtImporto.Enabled = False
        dtpScadenza.Enabled = False
        ChkPagato.Enabled = False
        dtpPagato.Enabled = False

        btnImportaFile.Enabled = True
        btnApriCartella.Enabled = True
        btnElimina.Enabled = True
        btnSalva.Enabled = False
        btnNuovo.Enabled = True
        btnIMU.Enabled = True

    End Sub
    Private Sub ResetAllControls()

        cmbTipo.SelectedIndex = -1
        txtImporto.Clear()
        ChkPagato.Checked = False
        dtpScadenza.Value = Date.Today
        dtpPagato.Value = Date.Today

    End Sub

    '========================================================
    ' CARICA IMMOBILI (dgvDati)
    '========================================================
    Private Sub CaricaImmobili()
        Using conn As OleDbConnection = GetConnection()
            Dim sql As String =
                "SELECT IDImmobile, Descrizione, Indirizzo, Citta, Provincia " &
                "FROM Immobile ORDER BY Descrizione"

            Dim da As New OleDbDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)

            dgvImmobile.DataSource = dt
        End Using
        dgvImmobile.Columns("IDImmobile").Width = 40
    End Sub

    '========================================================
    ' QUANDO CAMBIA IMMOBILE → CARICA TRIBUTI
    '========================================================
    Private Sub dgvDati_SelectionChanged(sender As Object, e As EventArgs) Handles dgvImmobile.SelectionChanged
        If dgvImmobile.CurrentRow Is Nothing Then Exit Sub

        currentImmobileID = CInt(dgvImmobile.CurrentRow.Cells("IDImmobile").Value)
        CaricaTributi()
        ResetAllControls()
    End Sub


    '========================================================
    ' CARICA COMBO TIPO TRIBUTO
    '========================================================
    Private Sub CaricaTipoTributo()
        Using conn As OleDbConnection = GetConnection()
            Dim sql As String = "SELECT Descrizione FROM TipoTributo ORDER BY Descrizione"
            Dim da As New OleDbDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)

            cmbTipo.DataSource = dt
            cmbTipo.DisplayMember = "Descrizione"
        End Using
    End Sub

    '========================================================
    ' CARICA TRIBUTI FILTRATI PER IMMOBILE
    '========================================================
    Private Sub CaricaTributi()
        If currentImmobileID = 0 Then Exit Sub

        Using conn As OleDbConnection = GetConnection()
            Dim sql As String =
                "SELECT IDTributo, TipoTributo, Importo, Scadenza, Pagato, DataPagato " &
                "FROM Tributo WHERE IDImmobile=@id ORDER BY Scadenza DESC"

            Dim da As New OleDbDataAdapter(sql, conn)
            da.SelectCommand.Parameters.AddWithValue("@id", currentImmobileID)

            Dim dt As New DataTable()
            da.Fill(dt)

            dgvTributo.DataSource = dt
        End Using
        dgvTributo.Columns("IDTributo").Width = 40
    End Sub

    '========================================================
    ' NUOVO
    '========================================================
    Private Sub btnNuovo_Click(sender As Object, e As EventArgs) Handles btnNuovo.Click
        If currentImmobileID = 0 Then
            MessageBox.Show("Seleziona prima un immobile.", "Attenzione")
            Exit Sub
        End If

        currentID = 0
        Abilita()
        ResetAllControls()

    End Sub

    '========================================================
    ' APRI CARTELLA TRIBUTO
    '========================================================
    Private Sub btnApriCartella_Click(sender As Object, e As EventArgs) Handles btnApriCartella.Click
        If dgvTributo.CurrentRow Is Nothing Then Exit Sub

        Dim idImmobile As Integer = CInt(dgvImmobile.CurrentRow.Cells("IDImmobile").Value)
        Dim idTributo As Integer = CInt(dgvTributo.CurrentRow.Cells("IDTributo").Value)

        ApriCartellaModulo("Tributi", idImmobile, idTributo)
    End Sub
    '========================================================
    ' CAMBIO TIPO → abilita Salva
    '========================================================
    Private Sub cmbTipo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTipo.SelectedIndexChanged
        If cmbTipo.SelectedIndex >= 0 Then
            btnSalva.Enabled = True
        End If
    End Sub

    '========================================================
    ' DOPPIO CLIC → MODIFICA
    '========================================================
    Private Sub dgvTributo_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTributo.CellDoubleClick
        If e.RowIndex < 0 Then Exit Sub

        Dim r = dgvTributo.Rows(e.RowIndex)
        currentID = CInt(r.Cells("IDTributo").Value)

        cmbTipo.Enabled = True
        txtImporto.Enabled = True
        dtpScadenza.Enabled = True
        ChkPagato.Enabled = True
        dtpPagato.Enabled = True

        cmbTipo.Text = r.Cells("TipoTributo").Value.ToString()
        txtImporto.Text = r.Cells("Importo").Value.ToString()
        dtpScadenza.Value = CDate(r.Cells("Scadenza").Value)
        ChkPagato.Checked = CBool(r.Cells("Pagato").Value)

        If Not IsDBNull(r.Cells("DataPagato").Value) Then
            dtpPagato.Value = CDate(r.Cells("DataPagato").Value)
        End If

        btnSalva.Enabled = True
    End Sub

    '========================================================
    ' SALVA (INSERT / UPDATE)
    '========================================================
    Private Sub btnSalva_Click(sender As Object, e As EventArgs) Handles btnSalva.Click
        ' 1. Controllo Tipo (Obbligatorio)
        If String.IsNullOrEmpty(cmbTipo.Text) Then
            MessageBox.Show("Selezionare un tipo Tributo prima di continuare.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 2. Controllo Importo (Vuoto o Non Numerico)
        If String.IsNullOrEmpty(txtImporto.Text) Then
            ' Chiede se procedere nonostante il campo vuoto
            Dim risposta As DialogResult = MessageBox.Show(" Il campo importo è vuoto. Vuoi procedere comunque?", "Conferma", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If risposta = DialogResult.No Then Exit Sub
        Else
            ' Se non è vuoto, controlla che sia un numero valido
            If Not IsNumeric(txtImporto.Text) Then
                MessageBox.Show("L'importo inserito non è un numero valido.", "Errore Formato", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtImporto.Focus()
                Exit Sub
            End If
        End If

        'MessageBox.Show("currentID = " & currentID)

        Dim msg As String =
        If(currentID = 0,
           "Confermi di voler aggiungere un nuovo tributo per questo immobile?",
           "Confermi di voler modificare questo tributo?")

        If MessageBox.Show(msg, "Conferma", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then Exit Sub

        Using conn As OleDbConnection = GetConnection()
            Dim cmd As New OleDbCommand()
            cmd.Connection = conn

            '-----------------------------------------
            ' QUERY
            '-----------------------------------------
            If currentID = 0 Then
                cmd.CommandText =
                "INSERT INTO Tributo (IDImmobile, TipoTributo, Importo, Scadenza, Pagato, DataPagato) " &
                "VALUES (@imm, @tipo, @imp, @scad, @pag, @datapag)"
                cmd.Parameters.AddWithValue("@imm", currentImmobileID)
            Else
                cmd.CommandText =
                "UPDATE Tributo SET TipoTributo=@tipo, Importo=@imp, Scadenza=@scad, Pagato=@pag, DataPagato=@datapag " &
                "WHERE IDTributo=@id"
            End If

            '-----------------------------------------
            ' PARAMETRI (ordine fondamentale!)
            '-----------------------------------------
            cmd.Parameters.AddWithValue("@tipo", cmbTipo.Text)

            Dim imp As Decimal = Decimal.Parse(txtImporto.Text, Globalization.CultureInfo.GetCultureInfo("it-IT"))
            cmd.Parameters.Add("@imp", OleDbType.Currency).Value = imp


            cmd.Parameters.AddWithValue("@scad", dtpScadenza.Value)

            ' Booleano tipizzato (obbligatorio con OleDb)
            cmd.Parameters.Add("@pag", OleDbType.Boolean).Value = ChkPagato.Checked

            ' DataPagato
            If ChkPagato.Checked Then
                cmd.Parameters.AddWithValue("@datapag", dtpPagato.Value)
            Else
                cmd.Parameters.AddWithValue("@datapag", DBNull.Value)
            End If

            ' @id SEMPRE PER ULTIMO
            If currentID <> 0 Then
                cmd.Parameters.AddWithValue("@id", currentID)
            End If

            '-----------------------------------------
            ' ESECUZIONE
            '-----------------------------------------

            cmd.ExecuteNonQuery()


        End Using

        CaricaTributi()
        ResetAllControls()
        Disabilita()

    End Sub

    '========================================================
    ' ELIMINA
    '========================================================
    Private Sub btnElimina_Click(sender As Object, e As EventArgs) Handles btnElimina.Click
        If dgvTributo.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona un Tributo.")
            Exit Sub
        End If

        Dim id As Integer = CInt(dgvTributo.CurrentRow.Cells("IDTributo").Value)

        If MessageBox.Show("Confermi di voler eliminare questo tributo?", "Conferma",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then Exit Sub

        Using conn As OleDbConnection = GetConnection()
            Dim cmd As New OleDbCommand("DELETE FROM Tributo WHERE IDTributo=@id", conn)
            cmd.Parameters.AddWithValue("@id", id)
            cmd.ExecuteNonQuery()
        End Using

        CaricaTributi()
        ResetAllControls()
        Disabilita()
    End Sub

    '========================================================
    ' COLORI GRIGLIE
    '========================================================
    Private Sub ImpostaColori()
        Dim azzurro As Color = Color.FromArgb(220, 240, 255)

        dgvImmobile.RowsDefaultCellStyle.BackColor = Color.White
        dgvImmobile.AlternatingRowsDefaultCellStyle.BackColor = azzurro

        dgvTributo.RowsDefaultCellStyle.BackColor = Color.White
        dgvTributo.AlternatingRowsDefaultCellStyle.BackColor = azzurro
    End Sub

    '========================================================
    ' CALCOLO IMU  (5 SUB)
    '========================================================
    Private Function GetCatastoAttivo(idImmobile As Integer) As DataRow
        Using conn As OleDbConnection = GetConnection()
            Dim sql As String =
            "SELECT TOP 1 * FROM Catasto WHERE IDImmobile = @id AND Attivo = True"

            Dim da As New OleDbDataAdapter(sql, conn)
            da.SelectCommand.Parameters.AddWithValue("@id", idImmobile)

            Dim dt As New DataTable()
            da.Fill(dt)

            If dt.Rows.Count = 0 Then Return Nothing
            Return dt.Rows(0)
        End Using
    End Function

    Private Function GetAliquotaIMU(comune As String) As Double
        Using conn As OleDbConnection = GetConnection()
            Dim sql As String =
            "SELECT TOP 1 AliquotaIMU FROM ComuneAliquota WHERE Comune = @com"

            Dim cmd As New OleDbCommand(sql, conn)
            cmd.Parameters.AddWithValue("@com", comune)

            Dim result = cmd.ExecuteScalar()
            If result Is Nothing Then Return 0

            Dim s As String = result.ToString().Trim().Replace(",", ".")
            Dim aliquota As Double

            If Double.TryParse(s, Globalization.NumberStyles.Any,
                           Globalization.CultureInfo.InvariantCulture,
                           aliquota) Then
                Return aliquota
            End If

            Return 0
        End Using
    End Function

    Private Function GetCoefficienteIMU(categoria As String) As Integer
        categoria = categoria.ToUpper().Trim()

        ' --- CATEGORIE A ---
        ' Tutte le A tranne A/10 → coefficiente 160
        If categoria.StartsWith("A") AndAlso Not categoria.StartsWith("A/10") Then
            Return 160
        End If

        ' A/10 → uffici e studi privati
        If categoria.StartsWith("A/10") Then
            Return 80
        End If

        ' --- CATEGORIE C ---
        ' C/1 → negozi e botteghe
        If categoria.StartsWith("C/1") Then
            Return 55
        End If

        ' C/2, C/6, C/7 → pertinenze
        If categoria.StartsWith("C/2") OrElse
       categoria.StartsWith("C/6") OrElse
       categoria.StartsWith("C/7") Then
            Return 160
        End If

        ' --- CATEGORIE B ---
        If categoria.StartsWith("B") Then
            Return 140
        End If

        ' --- CATEGORIE D ---
        ' D/5 → banche e assicurazioni
        If categoria.StartsWith("D/5") Then
            Return 80
        End If

        ' Tutte le altre D → 65
        If categoria.StartsWith("D") Then
            Return 65
        End If

        ' --- CATEGORIE E ---
        If categoria.StartsWith("E") Then
            Return 55
        End If

        ' Default di sicurezza (non dovrebbe mai servire)
        Return 160
    End Function

    Private Function CalcolaIMU(rendita As Double, coeff As Integer, aliquota As Double) As Double
        Dim renditaRivalutata = rendita * 1.05
        Dim baseImponibile = renditaRivalutata * coeff
        Dim imu = baseImponibile * aliquota
        Return Math.Round(imu, 2)
    End Function

    Private Sub btnIMU_Click(sender As Object, e As EventArgs) Handles btnIMU.Click

        If dgvImmobile.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona un immobile.")
            Exit Sub
        End If

        ' 1) ID immobile selezionato
        Dim idImmobile As Integer = CInt(dgvImmobile.CurrentRow.Cells("IDImmobile").Value)

        ' 2) Comune dell'immobile
        Dim comune As String = dgvImmobile.CurrentRow.Cells("Citta").Value.ToString()

        ' 3) Record Catasto attivo
        Dim rowCatasto As DataRow = GetCatastoAttivo(idImmobile)
        If rowCatasto Is Nothing Then
            MessageBox.Show("Nessun record Catasto attivo trovato per questo immobile.")
            Exit Sub
        End If

        Dim rendita As Double = CDbl(rowCatasto("Rendita"))
        Dim categoria As String = rowCatasto("Categoria").ToString()

        ' 4) Aliquota IMU
        Dim aliquota As Double = GetAliquotaIMU(comune)
        If aliquota = 0 Then
            MessageBox.Show("Nessuna aliquota IMU trovata per il Comune: " & comune)
            Exit Sub
        End If

        ' 5) Coefficiente IMU
        Dim coeff As Integer = GetCoefficienteIMU(categoria)

        ' 6) Calcolo IMU totale
        Dim importoIMU As Double = CalcolaIMU(rendita, coeff, aliquota)

        ' 7) Divisione in due rate
        Dim rata As Double = Math.Round(importoIMU / 2, 2)
        Dim anno As Integer = DateTime.Now.Year

        Dim scadenza1 As Date = New Date(anno, 6, 16)
        Dim scadenza2 As Date = New Date(anno, 12, 16)

        ' 8) Inserimento delle due rate
        Using conn As OleDbConnection = GetConnection()

            ' --- RATA 1 ---
            Dim sql1 As String =
                "INSERT INTO Tributo (IDImmobile, TipoTributo, Importo, DataCalcolo, Scadenza, Pagato) " &
                "VALUES (@id1, 'IMU', @imp1, @data1, @scad1, False)"

            Dim cmd1 As New OleDbCommand(sql1, conn)
            cmd1.Parameters.Add("@id1", OleDbType.Integer).Value = idImmobile
            cmd1.Parameters.Add("@imp1", OleDbType.Currency).Value = rata
            cmd1.Parameters.Add("@data1", OleDbType.Date).Value = DateTime.Now
            cmd1.Parameters.Add("@scad1", OleDbType.Date).Value = scadenza1
            cmd1.ExecuteNonQuery()

            ' --- RATA 2 ---
            Dim sql2 As String =
                "INSERT INTO Tributo (IDImmobile, TipoTributo, Importo, DataCalcolo, Scadenza, Pagato) " &
                "VALUES (@id2, 'IMU', @imp2, @data2, @scad2, False)"

            Dim cmd2 As New OleDbCommand(sql2, conn)
            cmd2.Parameters.Add("@id2", OleDbType.Integer).Value = idImmobile
            cmd2.Parameters.Add("@imp2", OleDbType.Currency).Value = rata
            cmd2.Parameters.Add("@data2", OleDbType.Date).Value = DateTime.Now
            cmd2.Parameters.Add("@scad2", OleDbType.Date).Value = scadenza2
            cmd2.ExecuteNonQuery()

        End Using

        ' 9) Aggiorno la griglia tributi
        CaricaTributi()

        MessageBox.Show(
            "IMU calcolata e registrata correttamente." & vbCrLf &
            "Totale: € " & importoIMU.ToString("N2") & vbCrLf &
            "Rate: € " & rata.ToString("N2") & " ciascuna"
        )

    End Sub

    Private Sub btnImportaFile_Click(sender As Object, e As EventArgs) Handles btnImportaFile.Click

        If dgvImmobile.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona un immobile.")
            Exit Sub
        End If

        Dim idImmobile As Integer = CInt(dgvImmobile.CurrentRow.Cells("IDImmobile").Value)

        If dgvTributo.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona un record Tributo.")
            Exit Sub
        End If

        Dim idTributo As Integer = CInt(dgvTributo.CurrentRow.Cells("IDTributo").Value)

        ImportaFileNelPercorso("Tributo", idImmobile, idTributo)

    End Sub

    Private Sub btnAnnulla_Click(sender As Object, e As EventArgs) Handles btnAnnulla.Click
        ResetAllControls()
        Disabilita()
    End Sub
End Class
