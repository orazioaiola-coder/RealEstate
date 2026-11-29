<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAgenda
    Inherits System.Windows.Forms.Form

    'Form esegue l'override del metodo Dispose per pulire l'elenco dei componenti.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Richiesto da Progettazione Windows Form
    Private components As System.ComponentModel.IContainer

    'NOTA: la procedura che segue è richiesta da Progettazione Windows Form
    'Può essere modificata in Progettazione Windows Form.  
    'Non modificarla mediante l'editor del codice.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAgenda))
        Me.Label10 = New System.Windows.Forms.Label()
        Me.calAgenda = New System.Windows.Forms.MonthCalendar()
        Me.chkFatto = New System.Windows.Forms.CheckBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.dtpDataScadenza = New System.Windows.Forms.DateTimePicker()
        Me.dtpDataInserimento = New System.Windows.Forms.DateTimePicker()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbAvanzamento = New System.Windows.Forms.ComboBox()
        Me.cmbImmobile = New System.Windows.Forms.ComboBox()
        Me.cmbTipoAttivita = New System.Windows.Forms.ComboBox()
        Me.txtNote = New System.Windows.Forms.TextBox()
        Me.txtCerca = New System.Windows.Forms.TextBox()
        Me.txtDescrizione = New System.Windows.Forms.TextBox()
        Me.dgvAgenda = New System.Windows.Forms.DataGridView()
        Me.btnApriCartella = New System.Windows.Forms.Button()
        Me.btnAnnulla = New System.Windows.Forms.Button()
        Me.btnFattoSi = New System.Windows.Forms.Button()
        Me.btnFattoTutti = New System.Windows.Forms.Button()
        Me.btnFattoNo = New System.Windows.Forms.Button()
        Me.btnElimina = New System.Windows.Forms.Button()
        Me.btnSalva = New System.Windows.Forms.Button()
        Me.btnNuovo = New System.Windows.Forms.Button()
        CType(Me.dgvAgenda, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label10
        '
        Me.Label10.Location = New System.Drawing.Point(836, 617)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(307, 133)
        Me.Label10.TabIndex = 105
        Me.Label10.Text = resources.GetString("Label10.Text")
        '
        'calAgenda
        '
        Me.calAgenda.Location = New System.Drawing.Point(840, 406)
        Me.calAgenda.Margin = New System.Windows.Forms.Padding(12, 11, 12, 11)
        Me.calAgenda.Name = "calAgenda"
        Me.calAgenda.TabIndex = 104
        '
        'chkFatto
        '
        Me.chkFatto.AutoSize = True
        Me.chkFatto.Location = New System.Drawing.Point(539, 530)
        Me.chkFatto.Margin = New System.Windows.Forms.Padding(4)
        Me.chkFatto.Name = "chkFatto"
        Me.chkFatto.Size = New System.Drawing.Size(59, 20)
        Me.chkFatto.TabIndex = 100
        Me.chkFatto.Text = "Fatto"
        Me.chkFatto.UseVisualStyleBackColor = True
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(759, 858)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(124, 16)
        Me.Label8.TabIndex = 99
        Me.Label8.Text = "SIST Service - 2026"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'dtpDataScadenza
        '
        Me.dtpDataScadenza.Location = New System.Drawing.Point(605, 692)
        Me.dtpDataScadenza.Margin = New System.Windows.Forms.Padding(4)
        Me.dtpDataScadenza.Name = "dtpDataScadenza"
        Me.dtpDataScadenza.Size = New System.Drawing.Size(171, 22)
        Me.dtpDataScadenza.TabIndex = 98
        '
        'dtpDataInserimento
        '
        Me.dtpDataInserimento.Location = New System.Drawing.Point(605, 656)
        Me.dtpDataInserimento.Margin = New System.Windows.Forms.Padding(4)
        Me.dtpDataInserimento.Name = "dtpDataInserimento"
        Me.dtpDataInserimento.Size = New System.Drawing.Size(171, 22)
        Me.dtpDataInserimento.TabIndex = 97
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(477, 700)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(103, 16)
        Me.Label7.TabIndex = 95
        Me.Label7.Text = "Data Scadenza:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(477, 567)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(39, 16)
        Me.Label5.TabIndex = 94
        Me.Label5.Text = "Note:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(477, 665)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(111, 16)
        Me.Label6.TabIndex = 96
        Me.Label6.Text = "Data Inserimento:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(1176, 406)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(46, 16)
        Me.Label9.TabIndex = 93
        Me.Label9.Text = "Cerca:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(432, 405)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(81, 16)
        Me.Label2.TabIndex = 92
        Me.Label2.Text = "Descrizione:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(432, 507)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(92, 16)
        Me.Label4.TabIndex = 91
        Me.Label4.Text = "Avanzamento:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(432, 474)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(65, 16)
        Me.Label3.TabIndex = 90
        Me.Label3.Text = "Immobile:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(432, 441)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(80, 16)
        Me.Label1.TabIndex = 89
        Me.Label1.Text = "Tipo Attività:"
        '
        'cmbAvanzamento
        '
        Me.cmbAvanzamento.FormattingEnabled = True
        Me.cmbAvanzamento.Location = New System.Drawing.Point(539, 497)
        Me.cmbAvanzamento.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbAvanzamento.Name = "cmbAvanzamento"
        Me.cmbAvanzamento.Size = New System.Drawing.Size(237, 24)
        Me.cmbAvanzamento.TabIndex = 88
        '
        'cmbImmobile
        '
        Me.cmbImmobile.FormattingEnabled = True
        Me.cmbImmobile.Location = New System.Drawing.Point(539, 464)
        Me.cmbImmobile.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbImmobile.Name = "cmbImmobile"
        Me.cmbImmobile.Size = New System.Drawing.Size(237, 24)
        Me.cmbImmobile.TabIndex = 87
        '
        'cmbTipoAttivita
        '
        Me.cmbTipoAttivita.FormattingEnabled = True
        Me.cmbTipoAttivita.Location = New System.Drawing.Point(539, 431)
        Me.cmbTipoAttivita.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbTipoAttivita.Name = "cmbTipoAttivita"
        Me.cmbTipoAttivita.Size = New System.Drawing.Size(237, 24)
        Me.cmbTipoAttivita.TabIndex = 86
        '
        'txtNote
        '
        Me.txtNote.Location = New System.Drawing.Point(539, 559)
        Me.txtNote.Margin = New System.Windows.Forms.Padding(4)
        Me.txtNote.Multiline = True
        Me.txtNote.Name = "txtNote"
        Me.txtNote.Size = New System.Drawing.Size(237, 85)
        Me.txtNote.TabIndex = 85
        '
        'txtCerca
        '
        Me.txtCerca.Location = New System.Drawing.Point(1283, 398)
        Me.txtCerca.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCerca.Name = "txtCerca"
        Me.txtCerca.Size = New System.Drawing.Size(237, 22)
        Me.txtCerca.TabIndex = 84
        '
        'txtDescrizione
        '
        Me.txtDescrizione.Location = New System.Drawing.Point(539, 396)
        Me.txtDescrizione.Margin = New System.Windows.Forms.Padding(4)
        Me.txtDescrizione.Name = "txtDescrizione"
        Me.txtDescrizione.Size = New System.Drawing.Size(237, 22)
        Me.txtDescrizione.TabIndex = 83
        '
        'dgvAgenda
        '
        Me.dgvAgenda.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvAgenda.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.dgvAgenda.Location = New System.Drawing.Point(16, 15)
        Me.dgvAgenda.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvAgenda.Name = "dgvAgenda"
        Me.dgvAgenda.ReadOnly = True
        Me.dgvAgenda.RowHeadersWidth = 51
        Me.dgvAgenda.Size = New System.Drawing.Size(1633, 370)
        Me.dgvAgenda.TabIndex = 106
        '
        'btnApriCartella
        '
        Me.btnApriCartella.Location = New System.Drawing.Point(16, 612)
        Me.btnApriCartella.Name = "btnApriCartella"
        Me.btnApriCartella.Size = New System.Drawing.Size(161, 66)
        Me.btnApriCartella.TabIndex = 142
        Me.btnApriCartella.Text = "Apri Cartella Documenti"
        Me.btnApriCartella.UseVisualStyleBackColor = True
        '
        'btnAnnulla
        '
        Me.btnAnnulla.Image = Global.DomuSuite.My.Resources.Resources.Cancel_32x32
        Me.btnAnnulla.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnAnnulla.Location = New System.Drawing.Point(310, 406)
        Me.btnAnnulla.Name = "btnAnnulla"
        Me.btnAnnulla.Size = New System.Drawing.Size(84, 70)
        Me.btnAnnulla.TabIndex = 143
        Me.btnAnnulla.Text = "Annulla"
        Me.btnAnnulla.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnAnnulla.UseVisualStyleBackColor = True
        '
        'btnFattoSi
        '
        Me.btnFattoSi.BackColor = System.Drawing.SystemColors.HighlightText
        Me.btnFattoSi.Image = Global.DomuSuite.My.Resources.Resources.FiltroSi_48x48
        Me.btnFattoSi.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnFattoSi.Location = New System.Drawing.Point(16, 497)
        Me.btnFattoSi.Margin = New System.Windows.Forms.Padding(4)
        Me.btnFattoSi.Name = "btnFattoSi"
        Me.btnFattoSi.Size = New System.Drawing.Size(119, 92)
        Me.btnFattoSi.TabIndex = 103
        Me.btnFattoSi.Text = "Filtro Fatto SI"
        Me.btnFattoSi.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnFattoSi.UseVisualStyleBackColor = False
        '
        'btnFattoTutti
        '
        Me.btnFattoTutti.BackColor = System.Drawing.SystemColors.HighlightText
        Me.btnFattoTutti.Image = Global.DomuSuite.My.Resources.Resources.FiltroTutti_48x48
        Me.btnFattoTutti.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnFattoTutti.Location = New System.Drawing.Point(275, 497)
        Me.btnFattoTutti.Margin = New System.Windows.Forms.Padding(4)
        Me.btnFattoTutti.Name = "btnFattoTutti"
        Me.btnFattoTutti.Size = New System.Drawing.Size(119, 92)
        Me.btnFattoTutti.TabIndex = 102
        Me.btnFattoTutti.Text = "Tutti"
        Me.btnFattoTutti.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnFattoTutti.UseVisualStyleBackColor = False
        '
        'btnFattoNo
        '
        Me.btnFattoNo.BackColor = System.Drawing.SystemColors.HighlightText
        Me.btnFattoNo.Image = Global.DomuSuite.My.Resources.Resources.FiltroNo_48x48
        Me.btnFattoNo.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnFattoNo.Location = New System.Drawing.Point(148, 497)
        Me.btnFattoNo.Margin = New System.Windows.Forms.Padding(4)
        Me.btnFattoNo.Name = "btnFattoNo"
        Me.btnFattoNo.Size = New System.Drawing.Size(119, 92)
        Me.btnFattoNo.TabIndex = 101
        Me.btnFattoNo.Text = "Fatto NO"
        Me.btnFattoNo.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnFattoNo.UseVisualStyleBackColor = False
        '
        'btnElimina
        '
        Me.btnElimina.Image = Global.DomuSuite.My.Resources.Resources.Delete_32x32
        Me.btnElimina.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnElimina.Location = New System.Drawing.Point(112, 404)
        Me.btnElimina.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnElimina.Name = "btnElimina"
        Me.btnElimina.Size = New System.Drawing.Size(84, 70)
        Me.btnElimina.TabIndex = 82
        Me.btnElimina.Text = "Elimina"
        Me.btnElimina.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnElimina.UseVisualStyleBackColor = True
        '
        'btnSalva
        '
        Me.btnSalva.Enabled = False
        Me.btnSalva.Image = Global.DomuSuite.My.Resources.Resources.Save_32x321
        Me.btnSalva.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSalva.Location = New System.Drawing.Point(209, 405)
        Me.btnSalva.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSalva.Name = "btnSalva"
        Me.btnSalva.Size = New System.Drawing.Size(83, 70)
        Me.btnSalva.TabIndex = 81
        Me.btnSalva.Text = "Salva"
        Me.btnSalva.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnSalva.UseVisualStyleBackColor = True
        '
        'btnNuovo
        '
        Me.btnNuovo.Image = Global.DomuSuite.My.Resources.Resources.Add_32x32
        Me.btnNuovo.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnNuovo.Location = New System.Drawing.Point(16, 404)
        Me.btnNuovo.Margin = New System.Windows.Forms.Padding(4)
        Me.btnNuovo.Name = "btnNuovo"
        Me.btnNuovo.Size = New System.Drawing.Size(78, 70)
        Me.btnNuovo.TabIndex = 80
        Me.btnNuovo.Text = "Nuovo"
        Me.btnNuovo.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNuovo.UseVisualStyleBackColor = True
        '
        'frmAgenda
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1764, 885)
        Me.Controls.Add(Me.btnAnnulla)
        Me.Controls.Add(Me.btnApriCartella)
        Me.Controls.Add(Me.dgvAgenda)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.calAgenda)
        Me.Controls.Add(Me.btnFattoSi)
        Me.Controls.Add(Me.btnFattoTutti)
        Me.Controls.Add(Me.btnFattoNo)
        Me.Controls.Add(Me.chkFatto)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.dtpDataScadenza)
        Me.Controls.Add(Me.dtpDataInserimento)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cmbAvanzamento)
        Me.Controls.Add(Me.cmbImmobile)
        Me.Controls.Add(Me.cmbTipoAttivita)
        Me.Controls.Add(Me.txtNote)
        Me.Controls.Add(Me.txtCerca)
        Me.Controls.Add(Me.txtDescrizione)
        Me.Controls.Add(Me.btnElimina)
        Me.Controls.Add(Me.btnSalva)
        Me.Controls.Add(Me.btnNuovo)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "frmAgenda"
        Me.Text = "Agenda"
        CType(Me.dgvAgenda, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label10 As Label
    Friend WithEvents calAgenda As MonthCalendar
    Friend WithEvents btnFattoSi As Button
    Friend WithEvents btnFattoTutti As Button
    Friend WithEvents btnFattoNo As Button
    Friend WithEvents chkFatto As CheckBox
    Friend WithEvents Label8 As Label
    Friend WithEvents dtpDataScadenza As DateTimePicker
    Friend WithEvents dtpDataInserimento As DateTimePicker
    Friend WithEvents Label7 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbAvanzamento As ComboBox
    Friend WithEvents cmbImmobile As ComboBox
    Friend WithEvents cmbTipoAttivita As ComboBox
    Friend WithEvents txtNote As TextBox
    Friend WithEvents txtCerca As TextBox
    Friend WithEvents txtDescrizione As TextBox
    Friend WithEvents btnElimina As Button
    Friend WithEvents btnSalva As Button
    Friend WithEvents btnNuovo As Button
    Friend WithEvents dgvAgenda As DataGridView
    Friend WithEvents btnApriCartella As Button
    Friend WithEvents btnAnnulla As Button
End Class
