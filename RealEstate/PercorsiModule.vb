Imports System.IO
Imports System.Data.OleDb

Module PercorsiModule

    ' ============================================================
    '   LETTURA PERCORSI BASE DAL DB
    ' ============================================================

    Private Function GetPercorsoImmobileBase() As String
        Return LeggiPercorso("PercorsoImmobile")
    End Function

    Private Function GetPercorsoAgendaBase() As String
        Return LeggiPercorso("PercorsoAgenda")
    End Function

    Private Function GetPercorsoAutorizzazioniBase() As String
        Return LeggiPercorso("PercorsoAutorizzazioni")
    End Function

    Private Function LeggiPercorso(nomeCampo As String) As String
        Dim sql As String = $"SELECT TOP 1 {nomeCampo} FROM Percorso"

        Using conn As OleDbConnection = GetConnection()
            Dim cmd As New OleDbCommand(sql, conn)
            Dim result As Object = cmd.ExecuteScalar()

            If result IsNot Nothing Then
                Return result.ToString().Trim()
            End If
        End Using

        Return ""
    End Function


    ' ============================================================
    '   CREAZIONE PERCORSI COMPLETI
    ' ============================================================

    ' ---------------------- IMMOBILE ----------------------
    Public Function GetPercorsoImmobileGenerale(idImmobile As Integer) As String
        Dim basePath As String = GetPercorsoImmobileBase()

        If String.IsNullOrWhiteSpace(basePath) Then
            MessageBox.Show("PercorsoImmobile non configurato nella tabella Percorso.")
            Return ""
        End If

        Dim finalPath As String = Path.Combine(basePath, idImmobile.ToString())

        CreaCartella(finalPath)
        Return finalPath
    End Function


    ' ---------------------- AGENDA ----------------------
    Public Function GetPercorsoAgenda(idAttivita As Integer) As String
        Dim basePath As String = GetPercorsoAgendaBase()

        If String.IsNullOrWhiteSpace(basePath) Then
            MessageBox.Show("PercorsoAgenda non configurato nella tabella Percorso.")
            Return ""
        End If

        Dim finalPath As String = Path.Combine(basePath, idAttivita.ToString())

        CreaCartella(finalPath)
        Return finalPath
    End Function

    ' ---------------------- ROGITI ----------------------
    Public Function GetPercorsoRogito(idRogito As Integer) As String
        Dim basePath As String = GetPercorsoAutorizzazioniBase() ' o PercorsoRogiti se lo crei
        Dim finalPath As String = Path.Combine(basePath, idRogito.ToString())
        CreaCartella(finalPath)
        Return finalPath
    End Function

    Public Sub ApriCartellaRogito(idRogito As Integer)
        ApriCartella(GetPercorsoRogito(idRogito))
    End Sub

    Public Sub ImportaFileRogito(idRogito As Integer)
        ImportaFileGenerico(GetPercorsoRogito(idRogito))
    End Sub


    ' ---------------------- AUTORIZZAZIONI ----------------------
    Public Function GetPercorsoAutorizzazione(idAutorizzazione As Integer) As String
        Dim basePath As String = GetPercorsoAutorizzazioniBase()

        If String.IsNullOrWhiteSpace(basePath) Then
            MessageBox.Show("PercorsoAutorizzazioni non configurato nella tabella Percorso.")
            Return ""
        End If

        Dim finalPath As String = Path.Combine(basePath, idAutorizzazione.ToString())

        CreaCartella(finalPath)
        Return finalPath
    End Function


    ' ---------------------- CATASTO / LOCAZIONI / TRIBUTI ----------------------
    Public Function GetPercorsoModulo(tipo As String, idImmobile As Integer, idRecord As Integer) As String
        Dim basePath As String = GetPercorsoImmobileBase()

        If String.IsNullOrWhiteSpace(basePath) Then
            MessageBox.Show("PercorsoImmobile non configurato nella tabella Percorso.")
            Return ""
        End If

        Dim moduloFolder As String = ""

        Select Case tipo.ToUpper().Trim()
            Case "CATASTO" : moduloFolder = "Catasto"
            Case "TRIBUTI" : moduloFolder = "Tributi"
            Case "LOCAZIONE" : moduloFolder = "Locazione"
            Case Else
                MessageBox.Show("Tipo modulo non riconosciuto: " & tipo)
                Return ""
        End Select

        Dim finalPath As String = Path.Combine(basePath,
                                               idImmobile.ToString(),
                                               moduloFolder,
                                               idRecord.ToString())

        CreaCartella(finalPath)
        Return finalPath
    End Function


    ' ============================================================
    '   APERTURA CARTELLE
    ' ============================================================

    Public Sub ApriCartellaImmobile(idImmobile As Integer)
        ApriCartella(GetPercorsoImmobileGenerale(idImmobile))
    End Sub

    Public Sub ApriCartellaAgenda(idAttivita As Integer)
        ApriCartella(GetPercorsoAgenda(idAttivita))
    End Sub

    Public Sub ApriCartellaAutorizzazione(idAutorizzazione As Integer)
        ApriCartella(GetPercorsoAutorizzazione(idAutorizzazione))
    End Sub

    Public Sub ApriCartellaModulo(tipo As String, idImmobile As Integer, idRecord As Integer)
        ApriCartella(GetPercorsoModulo(tipo, idImmobile, idRecord))
    End Sub

    Private Sub ApriCartella(path As String)
        If path <> "" AndAlso Directory.Exists(path) Then
            Process.Start("explorer.exe", path)
        End If
    End Sub


    ' ============================================================
    '   IMPORTAZIONE FILE
    ' ============================================================

    Public Sub ImportaFileImmobile(idImmobile As Integer)
        ImportaFileGenerico(GetPercorsoImmobileGenerale(idImmobile))
    End Sub

    Public Sub ImportaFileAutorizzazione(idAutorizzazione As Integer)
        ImportaFileGenerico(GetPercorsoAutorizzazione(idAutorizzazione))
    End Sub

    Public Sub ImportaFileNelPercorso(tipo As String, idImmobile As Integer, idRecord As Integer)
        ImportaFileGenerico(GetPercorsoModulo(tipo, idImmobile, idRecord))
    End Sub

    Private Sub ImportaFileGenerico(destPath As String)
        Try
            Dim dlg As New OpenFileDialog()
            dlg.Multiselect = True
            dlg.Title = "Seleziona file da importare"

            If dlg.ShowDialog() <> DialogResult.OK Then Exit Sub

            For Each filePath As String In dlg.FileNames
                Dim fileName As String = Path.GetFileName(filePath)
                Dim destFile As String = Path.Combine(destPath, fileName)

                If File.Exists(destFile) Then
                    Dim result = MessageBox.Show(
                        $"Il file '{fileName}' esiste già. Vuoi sostituirlo?",
                        "Conferma sovrascrittura",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    )

                    If result = DialogResult.No Then Continue For
                End If

                File.Copy(filePath, destFile, True)
            Next

            MessageBox.Show("Operazione completata con successo.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Errore durante l'importazione:" & vbCrLf & ex.Message,
                            "Errore",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub


    ' ============================================================
    '   UTILITY
    ' ============================================================

    Private Sub CreaCartella(path As String)
        If Not Directory.Exists(path) Then
            Directory.CreateDirectory(path)
        End If
    End Sub

End Module





