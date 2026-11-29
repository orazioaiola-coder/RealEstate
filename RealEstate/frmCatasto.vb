Imports System.Data.OleDb
Imports System.IO
Imports System.Diagnostics

Public Class frmCatasto

    Private currentID As Integer = 0
    Private currentImmobileID As Integer = 0

    '========================================================
    ' LOAD FORM
    '========================================================
    Private Sub frmCatasto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CaricaImmobili()
        ImpostaColori()
        ResetAllControls()
    End Sub

    Private Sub ResetAllControls()
        btnSalva.Enabled = False
        btnNuovo.Enabled = True
        btnElimina.Enabled = True
        btnApriCartella.Enabled = True
        btnImportaFile.Enabled = True

        cmbUrbanoTerreni.SelectedIndex = -1
        txtFoglio.Clear()
        txtParticella.Clear()
        txtSub.Clear()
        txtClasse.Clear()
        txtCategoria.Clear()
        txtRendita.Clear()
        txtConsistenza.Clear()
        txtQualita.Clear()
        txtRedditoDominicale.Clear()
        txtRedditoAgrario.Clear()


        txtFoglio.Enabled = False
        txtParticella.Enabled = False
        txtSub.Enabled = False
        txtClasse.Enabled = False
        txtCategoria.Enabled = False
        txtRendita.Enabled = False
        txtConsistenza.Enabled = False
        txtQualita.Enabled = False
        txtRedditoDominicale.Enabled = False
        txtRedditoAgrario.Enabled = False
        cmbUrbanoTerreni.Enabled = False
        dtpData.Enabled = False
        ChkAttivo.Enabled = False


    End Sub

    Private Sub btnApriCartella_Click(sender As Object, e As EventArgs) Handles btnApriCartella.Click
        If dgvCatasto.CurrentRow Is Nothing Then Exit Sub

        Dim idImmobile As Integer = CInt(dgvImmobile.CurrentRow.Cells("IDImmobile").Value)
        Dim idCatasto As Integer = CInt(dgvCatasto.CurrentRow.Cells("IDCatasto").Value)

        ApriCartellaModulo("Catasto", idImmobile, idCatasto)
    End Sub



    '========================================================
    ' CARICA IMMOBILI
    '========================================================
    Private Sub CaricaImmobili()
        Using conn As OleDbConnection = GetConnection()
            If conn Is Nothing Then Exit Sub

            Dim sql As String =
                "SELECT IDImmobile, Descrizione, Indirizzo, Citta, Provincia, CAP 
                 FROM Immobile ORDER BY Descrizione"

            Dim da As New OleDbDataAdapter(sql, conn)
            Dim dt As New DataTable()

            da.Fill(dt)
            dgvImmobile.DataSource = dt
        End Using
        dgvImmobile.Columns(0).Width = 40
    End Sub

    '========================================================
    ' CLICK SU IMMOBILE → CARICA CATASTO
    '========================================================
    Private Sub dgvDati_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvImmobile.CellClick
        If dgvImmobile.CurrentRow Is Nothing Then Exit Sub

        currentImmobileID = CInt(dgvImmobile.CurrentRow.Cells("IDImmobile").Value)
        CaricaCatasto()
    End Sub

    '========================================================
    ' CARICA CATASTO (1 → N)
    '========================================================
    Private Sub CaricaCatasto()
        If currentImmobileID = 0 Then Exit Sub

        Using conn As OleDbConnection = GetConnection()
            If conn Is Nothing Then Exit Sub

            Dim sql As String =
                "SELECT * 
                 FROM Catasto 
                 WHERE IDImmobile = @ID
                 ORDER BY Foglio, Particella"

            Dim da As New OleDbDataAdapter(sql, conn)
            da.SelectCommand.Parameters.AddWithValue("@ID", currentImmobileID)

            Dim dt As New DataTable()
            da.Fill(dt)

            dgvCatasto.DataSource = dt
        End Using
        dgvCatasto.Columns(0).Width = 40

        EvidenziaAttivi()
    End Sub

    '========================================================
    ' EVIDENZIA RECORD ATTIVI
    '========================================================
    Private Sub EvidenziaAttivi()
        For Each r As DataGridViewRow In dgvCatasto.Rows
            If Not r.IsNewRow Then
                Dim attivo As Boolean = False
                Boolean.TryParse(r.Cells("Attivo").Value.ToString(), attivo)

                If attivo Then
                    r.DefaultCellStyle.BackColor = Color.LightGreen
                Else
                    r.DefaultCellStyle.BackColor = Color.White
                End If
            End If
        Next
    End Sub

    '========================================================
    ' GESTIONE ENABLE/DISABLE DEI CAMPI
    '========================================================
    Private Sub AggiornaStatoCampi()
        txtFoglio.Enabled = True
        txtParticella.Enabled = True
        txtSub.Enabled = True
        txtClasse.Enabled = True
        cmbUrbanoTerreni.Enabled = True
        dtpData.Enabled = True
        ChkAttivo.Enabled = True

        If cmbUrbanoTerreni.Text = "Terreni" Then
            txtQualita.Enabled = True
            txtRedditoDominicale.Enabled = True
            txtRedditoAgrario.Enabled = True

            txtCategoria.Enabled = False
            txtRendita.Enabled = False
            txtConsistenza.Enabled = False

        ElseIf cmbUrbanoTerreni.Text = "Urbano" Then
            txtCategoria.Enabled = True
            txtRendita.Enabled = True
            txtConsistenza.Enabled = True

            txtQualita.Enabled = False
            txtRedditoDominicale.Enabled = False
            txtRedditoAgrario.Enabled = False
        End If
    End Sub

    Private Sub cmbUrbanoTerreni_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbUrbanoTerreni.SelectedIndexChanged
        AggiornaStatoCampi()
    End Sub

    '========================================================
    ' NUOVO
    '========================================================
    Private Sub btnNuovo_Click(sender As Object, e As EventArgs) Handles btnNuovo.Click
        currentID = 0

        txtFoglio.Clear()
        txtParticella.Clear()
        txtSub.Clear()
        txtCategoria.Clear()
        txtClasse.Clear()
        txtRendita.Clear()
        txtQualita.Clear()
        txtConsistenza.Clear()
        txtRedditoDominicale.Clear()
        txtRedditoAgrario.Clear()


        cmbUrbanoTerreni.SelectedIndex = -1
        dtpData.Value = Date.Today
        ChkAttivo.Checked = True
        txtFoglio.Enabled = True
        txtParticella.Enabled = True
        txtSub.Enabled = True
        txtClasse.Enabled = True
        cmbUrbanoTerreni.Enabled = True
        dtpData.Enabled = True
        ChkAttivo.Enabled = True
        txtCategoria.Enabled = False
        txtRendita.Enabled = False
        txtConsistenza.Enabled = False
        txtQualita.Enabled = False
        txtRedditoDominicale.Enabled = False
        txtRedditoAgrario.Enabled = False
        btnSalva.Enabled = True
        btnElimina.Enabled = False
        btnApriCartella.Enabled = False
        btnImportaFile.Enabled = False



        txtFoglio.Focus()
    End Sub

    '========================================================
    ' DOPPIO CLIC → MODIFICA
    '========================================================
    Private Sub dgvCatasto_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCatasto.CellDoubleClick
        If e.RowIndex < 0 Then Exit Sub

        Dim row As DataGridViewRow = dgvCatasto.Rows(e.RowIndex)

        currentID = CInt(row.Cells("IDCatasto").Value)

        txtFoglio.Text = row.Cells("Foglio").Value.ToString()
        txtParticella.Text = row.Cells("Particella").Value.ToString()
        txtSub.Text = row.Cells("Subalterno").Value.ToString()
        txtCategoria.Text = row.Cells("Categoria").Value.ToString()
        txtClasse.Text = row.Cells("Classe").Value.ToString()
        txtRendita.Text = row.Cells("Rendita").Value.ToString()
        txtQualita.Text = row.Cells("Qualita").Value.ToString()
        txtConsistenza.Text = row.Cells("Consistenza").Value.ToString()
        txtRedditoDominicale.Text = row.Cells("RedditoDominicale").Value.ToString()
        txtRedditoAgrario.Text = row.Cells("RedditoAgrario").Value.ToString()

        cmbUrbanoTerreni.Text = row.Cells("UrbanoTerreni").Value.ToString()

        If Not IsDBNull(row.Cells("Data").Value) Then
            dtpData.Value = CDate(row.Cells("Data").Value)
        End If

        Dim attivo As Boolean = False
        Boolean.TryParse(row.Cells("Attivo").Value.ToString(), attivo)
        ChkAttivo.Checked = attivo

        btnSalva.Enabled = True

        AggiornaStatoCampi()
    End Sub

    '========================================================
    ' SALVA (INSERT / UPDATE)
    '========================================================
    Private Sub btnSalva_Click(sender As Object, e As EventArgs) Handles btnSalva.Click
        If currentImmobileID = 0 Then
            MessageBox.Show("Seleziona prima un immobile.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        ' 1. Controllo iniziale obbligatorio
        If String.IsNullOrEmpty(cmbUrbanoTerreni.Text) Then
            MessageBox.Show("Selezionare Terreni o Urbano.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 2. Logica condizionale in base alla selezione
        Dim campiVuoti As Boolean = False

        If cmbUrbanoTerreni.Text = "Terreni" Then
            ' Controlla campi Terreni
            If String.IsNullOrEmpty(txtQualita.Text) OrElse
       String.IsNullOrEmpty(txtRedditoDominicale.Text) OrElse
       String.IsNullOrEmpty(txtRedditoAgrario.Text) Then
                campiVuoti = True
            End If
        ElseIf cmbUrbanoTerreni.Text = "Urbano" Then
            ' Controlla campi Urbano
            If String.IsNullOrEmpty(txtCategoria.Text) OrElse
       String.IsNullOrEmpty(txtRendita.Text) OrElse
       String.IsNullOrEmpty(txtConsistenza.Text) Then
                campiVuoti = True
            End If
        End If

        ' 3. Richiesta di conferma se mancano dati
        If campiVuoti Then
            Dim scelta = MessageBox.Show("Alcuni dati specifici sono vuoti. Vuoi procedere comunque?", "Dati Incompleti", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If scelta = DialogResult.No Then Exit Sub
        End If

        ' 4. Controlli Numerici (Solo se i campi non sono vuoti)
        Dim controlliNumerici As String() = {txtRendita.Text, txtRedditoDominicale.Text, txtRedditoAgrario.Text, txtFoglio.Text, txtParticella.Text, txtSub.Text}
        Dim nomiCampi As String() = {"Rendita", "Reddito Dominicale", "Reddito Agrario", "Foglio", "Particella", "Sub"}

        For i As Integer = 0 To controlliNumerici.Length - 1
            Dim valore = controlliNumerici(i)
            ' Controlla il formato numerico solo se il campo è stato compilato
            If Not String.IsNullOrEmpty(valore) AndAlso Not IsNumeric(valore) Then
                MessageBox.Show("Il campo '" & nomiCampi(i) & "' deve essere un valore numerico.", "Errore Formato", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
        Next

        Using conn As OleDbConnection = GetConnection()
            If conn Is Nothing Then Exit Sub

            Dim cmd As New OleDbCommand()
            cmd.Connection = conn

            If currentID = 0 Then
                ' INSERT
                cmd.CommandText =
                    "INSERT INTO Catasto 
                    (Foglio, Particella, Subalterno, Categoria, Classe, Rendita, UrbanoTerreni, [Data], Attivo, Qualita, Consistenza, RedditoDominicale, RedditoAgrario, IDImmobile)
                     VALUES (@foglio, @part, @sub, @cat, @cls, @rend, @urb, @data, @att, @qual, @cons, @dom, @agr, @imm)"

                cmd.Parameters.AddWithValue("@foglio", txtFoglio.Text)
                cmd.Parameters.AddWithValue("@part", txtParticella.Text)
                cmd.Parameters.AddWithValue("@sub", txtSub.Text)
                cmd.Parameters.AddWithValue("@cat", txtCategoria.Text)
                cmd.Parameters.AddWithValue("@cls", txtClasse.Text)

                Dim rendita As Decimal
                Decimal.TryParse(txtRendita.Text, rendita)
                cmd.Parameters.AddWithValue("@rend", rendita)

                cmd.Parameters.AddWithValue("@urb", cmbUrbanoTerreni.Text)
                cmd.Parameters.AddWithValue("@data", dtpData.Value)
                cmd.Parameters.AddWithValue("@att", ChkAttivo.Checked)
                cmd.Parameters.AddWithValue("@qual", txtQualita.Text)
                cmd.Parameters.AddWithValue("@cons", txtConsistenza.Text)

                Dim dom As Decimal
                Decimal.TryParse(txtRedditoDominicale.Text, dom)
                cmd.Parameters.AddWithValue("@dom", dom)

                Dim agr As Decimal
                Decimal.TryParse(txtRedditoAgrario.Text, agr)
                cmd.Parameters.AddWithValue("@agr", agr)

                cmd.Parameters.AddWithValue("@imm", currentImmobileID)



            Else
                ' UPDATE
                cmd.CommandText =
                    "UPDATE Catasto SET 
                        Foglio=@foglio,
                        Particella=@part,
                        Subalterno=@sub,
                        Categoria=@cat,
                        Classe=@cls,
                        Rendita=@rend,
                        UrbanoTerreni=@urb,
                        [Data]=@data,
                        Attivo=@att,
                        Qualita=@qual,
                        Consistenza=@cons,
                        RedditoDominicale=@dom,
                        RedditoAgrario=@agr,
                     WHERE IDCatasto=@id"

                cmd.Parameters.AddWithValue("@foglio", txtFoglio.Text)
                cmd.Parameters.AddWithValue("@part", txtParticella.Text)
                cmd.Parameters.AddWithValue("@sub", txtSub.Text)
                cmd.Parameters.AddWithValue("@cat", txtCategoria.Text)
                cmd.Parameters.AddWithValue("@cls", txtClasse.Text)

                Dim rendita As Decimal
                Decimal.TryParse(txtRendita.Text, rendita)
                cmd.Parameters.AddWithValue("@rend", rendita)

                cmd.Parameters.AddWithValue("@urb", cmbUrbanoTerreni.Text)
                cmd.Parameters.AddWithValue("@data", dtpData.Value)
                cmd.Parameters.AddWithValue("@att", ChkAttivo.Checked)
                cmd.Parameters.AddWithValue("@qual", txtQualita.Text)
                cmd.Parameters.AddWithValue("@cons", txtConsistenza.Text)

                Dim dom As Decimal
                Decimal.TryParse(txtRedditoDominicale.Text, dom)
                cmd.Parameters.AddWithValue("@dom", dom)

                Dim agr As Decimal
                Decimal.TryParse(txtRedditoAgrario.Text, agr)
                cmd.Parameters.AddWithValue("@agr", agr)

                cmd.Parameters.AddWithValue("@id", currentID)
            End If

            cmd.ExecuteNonQuery()
        End Using

        CaricaCatasto()
        ResetAllControls()
    End Sub

    '========================================================
    ' ELIMINA
    '========================================================
    Private Sub btnElimina_Click(sender As Object, e As EventArgs) Handles btnElimina.Click
        If dgvCatasto.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona un record Catastale.")
            Exit Sub
        End If

        Dim id As Integer = CInt(dgvCatasto.CurrentRow.Cells("IDCatasto").Value)

        If MessageBox.Show("Eliminare questo record Catasto?", "Conferma",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then Exit Sub

        Using conn As OleDbConnection = GetConnection()
            If conn Is Nothing Then Exit Sub

            Dim cmd As New OleDbCommand("DELETE FROM Catasto WHERE IDCatasto=@id", conn)
            cmd.Parameters.AddWithValue("@id", id)
            cmd.ExecuteNonQuery()
        End Using

        CaricaCatasto()
        ResetAllControls()
    End Sub

    '========================================================
    ' COLORI GRIGLIE
    '========================================================
    Private Sub ImpostaColori()
        Dim azzurro As Color = Color.FromArgb(220, 240, 255)

        For Each dgv As DataGridView In {dgvImmobile, dgvCatasto}
            dgv.RowsDefaultCellStyle.BackColor = Color.White
            dgv.AlternatingRowsDefaultCellStyle.BackColor = azzurro
        Next
    End Sub

    Private Sub btnImportaFile_Click(sender As Object, e As EventArgs) Handles btnImportaFile.Click

        ' 1. Controllo immobile
        If dgvImmobile.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona un immobile.")
            Exit Sub
        End If

        Dim idImmobile As Integer = CInt(dgvImmobile.CurrentRow.Cells("IDImmobile").Value)

        ' 2. Controllo record Catasto
        If dgvCatasto.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona un record Catasto.")
            Exit Sub
        End If

        Dim idCatasto As Integer = CInt(dgvCatasto.CurrentRow.Cells("IDCatasto").Value)

        ' 3. Importazione
        ImportaFileNelPercorso("Catasto", idImmobile, idCatasto)

    End Sub

    Private Sub btnAnnulla_Click(sender As Object, e As EventArgs) Handles btnAnnulla.Click
        ResetAllControls()
    End Sub
End Class

