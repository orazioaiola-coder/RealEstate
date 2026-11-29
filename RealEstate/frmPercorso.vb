Imports System.ComponentModel
Imports System.Data.OleDb

Public Class frmPercorso

    Private Sub FrmPercorsi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CaricaPercorso()
    End Sub

    Private Sub CaricaPercorso()

        Dim sql As String = "SELECT TOP 1 * FROM Percorso ORDER BY IDPercorsi"

        Using cmd As New OleDbCommand(sql, DatabaseModule.GetConnection())
            Using rdr As OleDbDataReader = cmd.ExecuteReader()
                If rdr.Read() Then

                    ' Principali
                    txtImmobile.Text = rdr("PercorsoImmobile").ToString()
                    txtImmobileDescr.Text = rdr("DescrizioneImmobile").ToString()

                    txtAgenda.Text = rdr("PercorsoAgenda").ToString()
                    txtAgendaDescr.Text = rdr("DescrizioneAgenda").ToString()

                    ' Autorizzazioni (NUOVO)
                    txtPercorsoAutorizzazione.Text = rdr("PercorsoAutorizzazioni").ToString()
                    txtDescrizioneAutorizzazione.Text = rdr("DescrizioneAutorizzazioni").ToString()

                    ' Rogiti (NUOVO)
                    txtPercorsoRogito.Text = rdr("PercorsoRogito").ToString()
                    txtDescrizioneRogito.Text = rdr("DescrizioneRogito").ToString()

                    ' Matrici
                    txtM1.Text = rdr("PercorsoMatrice1").ToString()
                    txtDM1.Text = rdr("DescrizioneMatrice1").ToString()

                    txtM2.Text = rdr("PercorsoMatrice2").ToString()
                    txtDM2.Text = rdr("DescrizioneMatrice2").ToString()

                    txtM3.Text = rdr("PercorsoMatrice3").ToString()
                    txtDM3.Text = rdr("DescrizioneMatrice3").ToString()

                    txtM4.Text = rdr("PercorsoMatrice4").ToString()
                    txtDM4.Text = rdr("DescrizioneMatrice4").ToString()

                    txtM5.Text = rdr("PercorsoMatrice5").ToString()
                    txtDM5.Text = rdr("DescrizioneMatrice5").ToString()

                    ' Destinazioni
                    txtD1.Text = rdr("PercorsoDestinazione1").ToString()
                    txtDD1.Text = rdr("DescrizioneDestinazione1").ToString()

                    txtD2.Text = rdr("PercorsoDestinazione2").ToString()
                    txtDD2.Text = rdr("DescrizioneDestinazione2").ToString()

                    txtD3.Text = rdr("PercorsoDestinazione3").ToString()
                    txtDD3.Text = rdr("DescrizioneDestinazione3").ToString()

                    txtD4.Text = rdr("PercorsoDestinazione4").ToString()
                    txtDD4.Text = rdr("DescrizioneDestinazione4").ToString()

                    txtD5.Text = rdr("PercorsoDestinazione5").ToString()
                    txtDD5.Text = rdr("DescrizioneDestinazione5").ToString()

                    ' Backup
                    TxtBck.Text = rdr("PercorsoBackup").ToString()

                End If
            End Using
        End Using
    End Sub

    Private Sub btnSalva_Click(sender As Object, e As EventArgs) Handles btnSalva.Click
        SalvaPercorso()
    End Sub

    Private Sub SalvaPercorso()

        Dim sql As String =
    "UPDATE Percorso SET 
        PercorsoAgenda=?, DescrizioneAgenda=?,
        PercorsoImmobile=?, DescrizioneImmobile=?,
        PercorsoAutorizzazioni=?, DescrizioneAutorizzazioni=?, 
        PercorsoRogito=?, DescrizioneRogito=?,
        PercorsoMatrice1=?, DescrizioneMatrice1=?,
        PercorsoMatrice2=?, DescrizioneMatrice2=?,
        PercorsoMatrice3=?, DescrizioneMatrice3=?,
        PercorsoMatrice4=?, DescrizioneMatrice4=?,
        PercorsoMatrice5=?, DescrizioneMatrice5=?,
        PercorsoDestinazione1=?, DescrizioneDestinazione1=?,
        PercorsoDestinazione2=?, DescrizioneDestinazione2=?,
        PercorsoDestinazione3=?, DescrizioneDestinazione3=?,
        PercorsoDestinazione4=?, DescrizioneDestinazione4=?,
        PercorsoDestinazione5=?, DescrizioneDestinazione5=?,
        PercorsoBackup=?
     WHERE IDPercorsi=1"

        Try
            Using cmd As New OleDbCommand(sql, DatabaseModule.GetConnection())

                ' *** ORDINE PARAMETRI (CRITICO PER OLEDB) ***

                ' Agenda
                cmd.Parameters.AddWithValue("@PAgenda", txtAgenda.Text)
                cmd.Parameters.AddWithValue("@DAgenda", txtAgendaDescr.Text)

                ' Immobile
                cmd.Parameters.AddWithValue("@PImm", txtImmobile.Text)
                cmd.Parameters.AddWithValue("@DImm", txtImmobileDescr.Text)

                ' Autorizzazioni
                cmd.Parameters.AddWithValue("@PAut", txtPercorsoAutorizzazione.Text)
                cmd.Parameters.AddWithValue("@DAut", txtDescrizioneAutorizzazione.Text)

                ' Rogito (NUOVO)
                cmd.Parameters.AddWithValue("@PRog", txtPercorsoRogito.Text)
                cmd.Parameters.AddWithValue("@DRog", txtDescrizioneRogito.Text)


                ' Matrici
                cmd.Parameters.AddWithValue("@PM1", txtM1.Text)
                cmd.Parameters.AddWithValue("@DM1", txtDM1.Text)

                cmd.Parameters.AddWithValue("@PM2", txtM2.Text)
                cmd.Parameters.AddWithValue("@DM2", txtDM2.Text)

                cmd.Parameters.AddWithValue("@PM3", txtM3.Text)
                cmd.Parameters.AddWithValue("@DM3", txtDM3.Text)

                cmd.Parameters.AddWithValue("@PM4", txtM4.Text)
                cmd.Parameters.AddWithValue("@DM4", txtDM4.Text)

                cmd.Parameters.AddWithValue("@PM5", txtM5.Text)
                cmd.Parameters.AddWithValue("@DM5", txtDM5.Text)

                ' Destinazioni
                cmd.Parameters.AddWithValue("@DP1", txtD1.Text)
                cmd.Parameters.AddWithValue("@DD1", txtDD1.Text)

                cmd.Parameters.AddWithValue("@DP2", txtD2.Text)
                cmd.Parameters.AddWithValue("@DD2", txtDD2.Text)

                cmd.Parameters.AddWithValue("@DP3", txtD3.Text)
                cmd.Parameters.AddWithValue("@DD3", txtDD3.Text)

                cmd.Parameters.AddWithValue("@DP4", txtD4.Text)
                cmd.Parameters.AddWithValue("@DD4", txtDD4.Text)

                cmd.Parameters.AddWithValue("@DP5", txtD5.Text)
                cmd.Parameters.AddWithValue("@DD5", txtDD5.Text)

                ' Backup
                cmd.Parameters.AddWithValue("@Bck", TxtBck.Text)

                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Percorsi salvati correttamente.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Errore durante il salvataggio dei percorsi:" & vbCrLf & ex.Message,
                        "Errore",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
        End Try

    End Sub


    ' ============================
    '   SELEZIONE CARTELLE
    ' ============================

    Private Sub SelezionaPercorso(txt As TextBox)
        Using dlg As New FolderBrowserDialog()
            dlg.Description = "Seleziona una cartella"
            dlg.ShowNewFolderButton = True

            If dlg.ShowDialog() = DialogResult.OK Then
                txt.Text = dlg.SelectedPath
            End If
        End Using
    End Sub

    ' Matrici
    Private Sub btnM1_Click(sender As Object, e As EventArgs) Handles btnM1.Click
        SelezionaPercorso(txtM1)
    End Sub

    Private Sub btnM2_Click(sender As Object, e As EventArgs) Handles btnM2.Click
        SelezionaPercorso(txtM2)
    End Sub

    Private Sub btnM3_Click(sender As Object, e As EventArgs) Handles btnM3.Click
        SelezionaPercorso(txtM3)
    End Sub

    Private Sub btnM4_Click(sender As Object, e As EventArgs) Handles btnM4.Click
        SelezionaPercorso(txtM4)
    End Sub

    Private Sub btnM5_Click(sender As Object, e As EventArgs) Handles btnM5.Click
        SelezionaPercorso(txtM5)
    End Sub

    ' Destinazioni
    Private Sub btnD1_Click(sender As Object, e As EventArgs) Handles btnD1.Click
        SelezionaPercorso(txtD1)
    End Sub

    Private Sub btnD2_Click(sender As Object, e As EventArgs) Handles btnD2.Click
        SelezionaPercorso(txtD2)
    End Sub

    Private Sub btnD3_Click(sender As Object, e As EventArgs) Handles btnD3.Click
        SelezionaPercorso(txtD3)
    End Sub

    Private Sub btnD4_Click(sender As Object, e As EventArgs) Handles btnD4.Click
        SelezionaPercorso(txtD4)
    End Sub

    Private Sub btnD5_Click(sender As Object, e As EventArgs) Handles btnD5.Click
        SelezionaPercorso(txtD5)
    End Sub

    ' Backup
    Private Sub btnBackup_Click(sender As Object, e As EventArgs) Handles btnBackup.Click
        SelezionaPercorso(TxtBck)
    End Sub

    ' Immobile
    Private Sub btnImmobile_Click(sender As Object, e As EventArgs) Handles btnImmobile.Click
        SelezionaPercorso(txtImmobile)
    End Sub

    ' Agenda
    Private Sub btnAgenda_Click(sender As Object, e As EventArgs) Handles btnAgenda.Click
        SelezionaPercorso(txtAgenda)
    End Sub

    ' Autorizzazioni
    Private Sub btnAutorizzazione_Click(sender As Object, e As EventArgs) Handles btnAutorizzazione.Click
        SelezionaPercorso(txtPercorsoAutorizzazione)
    End Sub

    ' Rogito (NUOVO)
    Private Sub btnRogito_Click(sender As Object, e As EventArgs) Handles btnRogito.Click
        SelezionaPercorso(txtPercorsoRogito)
    End Sub

    Private Sub FrmPercorso_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Dim result As DialogResult = MessageBox.Show(
            "Sei sicuro di voler uscire? Hai effettuato il salvataggio delle modifiche?.",
            "Conferma uscita",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If result = DialogResult.No Then
            e.Cancel = True
        End If
    End Sub

End Class
