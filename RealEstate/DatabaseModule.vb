Imports System.Data.OleDb
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.IO

Module DatabaseModule
    ' API per leggere i file INI
    <DllImport("kernel32.dll", CharSet:=CharSet.Unicode)>
    Private Function GetPrivateProfileString(ByVal lpAppName As String, ByVal lpKeyName As String, ByVal lpDefault As String, ByVal lpReturnedString As StringBuilder, ByVal nSize As Integer, ByVal lpFileName As String) As Integer
    End Function

    Public connString As String

    ' Funzione per caricare il percorso dal file INI
    Public Sub LoadConfiguration()
        Dim iniPath As String = Application.StartupPath & "\settings.ini"
        Dim sb As New StringBuilder(255)

        ' Se il file non esiste, creiamo un default o avvisiamo l'utente
        If Not File.Exists(iniPath) Then
            MessageBox.Show("File settings.ini non trovato! Verrà usato il percorso di default.")
            ' Default se il file manca
            Dim defaultPath As String = Application.StartupPath & "\ImmobiliDB.accdb"
            connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & defaultPath & ";"
        Else
            ' Legge il valore sotto [Config] alla chiave DbPath
            GetPrivateProfileString("Config", "DbPath", "", sb, 255, iniPath)
            connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & sb.ToString() & ";"
        End If
    End Sub

    ' Funzione globale per la connessione
    Public Function GetConnection() As OleDbConnection
        ' Se la stringa è vuota (primo avvio), carichiamo i dati
        If String.IsNullOrEmpty(connString) Then LoadConfiguration()

        Dim conn As New OleDbConnection(connString)
        Try
            conn.Open()
            Return conn
        Catch ex As Exception
            MessageBox.Show("Impossibile connettersi al database specificato nel file INI." & vbCrLf & "Percorso: " & connString, "Errore DB", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
End Module