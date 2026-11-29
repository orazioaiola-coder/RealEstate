Imports System.Data.OleDb

Public Class frmDossier
    Private Sub frmDossier_Load(sender As Object, e As EventArgs) Handles Me.Load
        CaricaImmobili()
    End Sub

    Private Sub CaricaImmobili()
        Using conn As OleDbConnection = GetConnection()
            If conn Is Nothing Then Exit Sub

            Dim sql As String = "SELECT IDImmobile, Descrizione, Indirizzo, Citta, Provincia, CAP " &
                                "FROM Immobile ORDER BY Descrizione"
            Dim da As New OleDbDataAdapter(sql, conn)
            Dim dt As New DataTable()

            da.Fill(dt)
            dgvDati.DataSource = dt
        End Using
        dgvDati.Columns(0).Width = 40
    End Sub

    Private Sub dgvDati_SelectionChanged(sender As Object, e As EventArgs) Handles dgvDati.SelectionChanged
        If dgvDati.CurrentRow Is Nothing Then Exit Sub

        Dim idImmobile As Integer = CInt(dgvDati.CurrentRow.Cells("IDImmobile").Value)

        CaricaCatasto(idImmobile)
        CaricaUrbanistica(idImmobile)
        CaricaTributi(idImmobile)
        CaricaLocazioni(idImmobile)
        CaricaRogiti(idImmobile)
    End Sub

    '===============================
    ' LOCAZIONI (1 → N) – INVARIATA
    '===============================
    Private Sub CaricaLocazioni(idImmobile As Integer)
        Using conn As OleDbConnection = GetConnection()
            If conn Is Nothing Then Exit Sub

            Dim sql As String =
                "SELECT * " &
                "FROM Locazione " &
                "WHERE IDImmobile = @ID " &
                "ORDER BY Inizio DESC"

            Dim da As New OleDbDataAdapter(sql, conn)
            da.SelectCommand.Parameters.AddWithValue("@ID", idImmobile)

            Dim dt As New DataTable()
            da.Fill(dt)

            dgvLocazione.DataSource = dt
        End Using

        dgvLocazione.Columns(0).Width = 40

    End Sub

    '===============================
    ' CATASTO (ORA 1 → N)
    '===============================

    Private Sub CaricaCatasto(idImmobile As Integer)

        Using conn As OleDbConnection = GetConnection()
            If conn Is Nothing Then Exit Sub

            Dim sql As String =
            "SELECT * " &
            "FROM Catasto " &
            "WHERE IDImmobile = @ID"

            Dim da As New OleDbDataAdapter(sql, conn)
            da.SelectCommand.Parameters.AddWithValue("@ID", idImmobile)

            Dim dt As New DataTable()
            da.Fill(dt)

            dgvCatasto.DataSource = dt
        End Using

        dgvCatasto.Columns(0).Width = 40
        dgvCatasto.Columns(1).Width = 60
        dgvCatasto.Columns(2).Width = 60
        dgvCatasto.Columns(3).Width = 60
        dgvCatasto.Columns(3).Width = 60
        dgvCatasto.Columns(4).Width = 60
        dgvCatasto.Columns(5).Width = 60
        dgvCatasto.Columns(6).Width = 60

        '========================================================
        '  SISTEMAZIONE COLONNE
        '========================================================

        ''--- 0) Rimuovo la riga vuota finale
        'dgvCatasto.AllowUserToAddRows = False

        '--- 1) Colonna IDCatasto stretta e centrata
        'If dgvCatasto.Columns.Contains("IDCatasto") Then
        '    With dgvCatasto.Columns("IDCatasto")
        '        .Width = 40
        '        '.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        '        .DisplayIndex = 0
        '    End With
        'End If

        ''--- 2) Nascondo la colonna LinkCatasto (contiene il percorso)
        'If dgvCatasto.Columns.Contains("LinkCatasto") Then
        '    dgvCatasto.Columns("LinkCatasto").Visible = False
        'End If

        ''--- 3) Rimuovo eventuale colonna icona già esistente (evita duplicati)
        'If dgvCatasto.Columns.Contains("ApriCartella") Then
        '    dgvCatasto.Columns.Remove("ApriCartella")
        'End If

        ''--- 4) Aggiungo la colonna icona come seconda colonna
        'Dim colIcona As New DataGridViewImageColumn()
        'colIcona.Name = "ApriCartella"
        'colIcona.HeaderText = ""
        'colIcona.Width = 30
        'colIcona.Image = My.Resources.Cartel_16x16   ' <-- icona cartella
        'colIcona.ToolTipText = "Apri cartella"
        'dgvCatasto.Columns.Insert(1, colIcona)

    End Sub

    '===============================
    ' URBANISTICA (rimane molti-a-molti)
    '===============================
    Private Sub CaricaUrbanistica(idImmobile As Integer)
        Using conn As OleDbConnection = GetConnection()
            If conn Is Nothing Then Exit Sub

            Dim sql As String =
                "SELECT A.* " &
                "FROM Autorizzazione AS A " &
                "INNER JOIN ImmobileAutorizzazione AS IA ON A.IDAutorizzazione = IA.IDAutorizzazione " &
                "WHERE IA.IDImmobile = @ID"

            Dim da As New OleDbDataAdapter(sql, conn)
            da.SelectCommand.Parameters.AddWithValue("@ID", idImmobile)

            Dim dt As New DataTable()
            da.Fill(dt)

            dgvUrbanistica.DataSource = dt
        End Using

        dgvUrbanistica.Columns(0).Width = 40

    End Sub

    '===============================
    ' ROGITI (rimane molti-a-molti)
    '===============================
    Private Sub CaricaRogiti(idImmobile As Integer)
        Using conn As OleDbConnection = GetConnection()
            If conn Is Nothing Then Exit Sub

            Dim sql As String =
                "SELECT A.* " &
                "FROM Rogito AS A " &
                "INNER JOIN ImmobileRogito AS IA ON A.IDRogito = IA.IDRogito " &
                "WHERE IA.IDImmobile = @ID"

            Dim da As New OleDbDataAdapter(sql, conn)
            da.SelectCommand.Parameters.AddWithValue("@ID", idImmobile)

            Dim dt As New DataTable()
            da.Fill(dt)

            dgvRogiti.DataSource = dt
        End Using

        dgvRogiti.Columns(0).Width = 40

    End Sub

    '===============================
    ' TRIBUTI (ORA 1 → N)
    '===============================
    Private Sub CaricaTributi(idImmobile As Integer)
        Using conn As OleDbConnection = GetConnection()
            If conn Is Nothing Then Exit Sub

            Dim sql As String =
                "SELECT * " &
                "FROM Tributo " &
                "WHERE IDImmobile = @ID"

            Dim da As New OleDbDataAdapter(sql, conn)
            da.SelectCommand.Parameters.AddWithValue("@ID", idImmobile)

            Dim dt As New DataTable()
            da.Fill(dt)

            dgvTributo.DataSource = dt
        End Using

        dgvTributo.Columns(0).Width = 40
    End Sub

    '==================================================================================
    ' APRIRE IL PERCORSO DEI DOCUMENTI CON UN CLICK NELLA COLONNA PERCORSO DEL DATAGRID
    '==================================================================================

    'Private Sub dgvCatasto_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCatasto.CellContentClick
    '    If e.RowIndex < 0 Then Exit Sub

    '    ' Se clicco sull’icona cartella
    '    If dgvCatasto.Columns(e.ColumnIndex).Name = "ApriCartella" Then

    '        Dim path As String = dgvCatasto.Rows(e.RowIndex).Cells("LinkCatasto").Value.ToString()

    '        If String.IsNullOrWhiteSpace(path) Then
    '            MessageBox.Show("Nessun percorso definito per questo record.")
    '            Exit Sub
    '        End If

    '        ' Se la cartella non esiste, la creo
    '        If Not IO.Directory.Exists(path) Then
    '            Try
    '                IO.Directory.CreateDirectory(path)
    '            Catch ex As Exception
    '                MessageBox.Show("Impossibile creare la cartella: " & ex.Message)
    '                Exit Sub
    '            End Try
    '        End If

    '        ' Apro la cartella
    '        Try
    '            Process.Start("explorer.exe", path)
    '        Catch ex As Exception
    '            MessageBox.Show("Errore nell'apertura della cartella: " & ex.Message)
    '        End Try

    '    End If
    'End Sub

End Class
