<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAutorizzazione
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
        Me.dtpData = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cmbTipoAutorizzazione = New System.Windows.Forms.ComboBox()
        Me.btnElimina = New System.Windows.Forms.Button()
        Me.btnSalva = New System.Windows.Forms.Button()
        Me.btnNuovo = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.dgvAutorizzazioni = New System.Windows.Forms.DataGridView()
        Me.txtMqAutorizzati = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtNumero = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtMcAutorizzati = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtProvincia = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtComune = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.btnRelazioni = New System.Windows.Forms.Button()
        Me.btnApriCartella = New System.Windows.Forms.Button()
        Me.btnImportaDocumenti = New System.Windows.Forms.Button()
        Me.btnAnnulla = New System.Windows.Forms.Button()
        CType(Me.dgvAutorizzazioni, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dtpData
        '
        Me.dtpData.Location = New System.Drawing.Point(454, 416)
        Me.dtpData.Name = "dtpData"
        Me.dtpData.Size = New System.Drawing.Size(138, 20)
        Me.dtpData.TabIndex = 137
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(411, 416)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(33, 13)
        Me.Label6.TabIndex = 136
        Me.Label6.Text = "Data:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(345, 366)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(102, 13)
        Me.Label4.TabIndex = 133
        Me.Label4.Text = "Tipo Autorizzazione:"
        '
        'cmbTipoAutorizzazione
        '
        Me.cmbTipoAutorizzazione.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTipoAutorizzazione.FormattingEnabled = True
        Me.cmbTipoAutorizzazione.Location = New System.Drawing.Point(454, 363)
        Me.cmbTipoAutorizzazione.Name = "cmbTipoAutorizzazione"
        Me.cmbTipoAutorizzazione.Size = New System.Drawing.Size(195, 21)
        Me.cmbTipoAutorizzazione.TabIndex = 132
        '
        'btnElimina
        '
        Me.btnElimina.Image = Global.DomuSuite.My.Resources.Resources.Delete_32x32
        Me.btnElimina.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnElimina.Location = New System.Drawing.Point(85, 355)
        Me.btnElimina.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnElimina.Name = "btnElimina"
        Me.btnElimina.Size = New System.Drawing.Size(71, 57)
        Me.btnElimina.TabIndex = 130
        Me.btnElimina.Text = "Elimina"
        Me.btnElimina.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnElimina.UseVisualStyleBackColor = True
        '
        'btnSalva
        '
        Me.btnSalva.Enabled = False
        Me.btnSalva.Image = Global.DomuSuite.My.Resources.Resources.Save_32x321
        Me.btnSalva.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSalva.Location = New System.Drawing.Point(161, 355)
        Me.btnSalva.Name = "btnSalva"
        Me.btnSalva.Size = New System.Drawing.Size(68, 57)
        Me.btnSalva.TabIndex = 129
        Me.btnSalva.Text = "Salva"
        Me.btnSalva.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnSalva.UseVisualStyleBackColor = True
        '
        'btnNuovo
        '
        Me.btnNuovo.Image = Global.DomuSuite.My.Resources.Resources.Add_32x32
        Me.btnNuovo.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnNuovo.Location = New System.Drawing.Point(9, 355)
        Me.btnNuovo.Name = "btnNuovo"
        Me.btnNuovo.Size = New System.Drawing.Size(70, 57)
        Me.btnNuovo.TabIndex = 128
        Me.btnNuovo.Text = "Nuovo"
        Me.btnNuovo.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNuovo.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(6, 12)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(107, 16)
        Me.Label2.TabIndex = 127
        Me.Label2.Text = "Autorizzazione"
        '
        'dgvAutorizzazioni
        '
        Me.dgvAutorizzazioni.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvAutorizzazioni.Location = New System.Drawing.Point(9, 35)
        Me.dgvAutorizzazioni.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.dgvAutorizzazioni.Name = "dgvAutorizzazioni"
        Me.dgvAutorizzazioni.RowHeadersWidth = 51
        Me.dgvAutorizzazioni.RowTemplate.Height = 24
        Me.dgvAutorizzazioni.Size = New System.Drawing.Size(928, 297)
        Me.dgvAutorizzazioni.TabIndex = 124
        '
        'txtMqAutorizzati
        '
        Me.txtMqAutorizzati.Location = New System.Drawing.Point(784, 362)
        Me.txtMqAutorizzati.Name = "txtMqAutorizzati"
        Me.txtMqAutorizzati.Size = New System.Drawing.Size(80, 20)
        Me.txtMqAutorizzati.TabIndex = 131
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(688, 366)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(79, 13)
        Me.Label8.TabIndex = 134
        Me.Label8.Text = "Mq. Autorizzati:"
        '
        'txtNumero
        '
        Me.txtNumero.Location = New System.Drawing.Point(454, 392)
        Me.txtNumero.Name = "txtNumero"
        Me.txtNumero.Size = New System.Drawing.Size(86, 20)
        Me.txtNumero.TabIndex = 131
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(397, 395)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 13)
        Me.Label1.TabIndex = 134
        Me.Label1.Text = "Numero:"
        '
        'txtMcAutorizzati
        '
        Me.txtMcAutorizzati.Location = New System.Drawing.Point(784, 392)
        Me.txtMcAutorizzati.Name = "txtMcAutorizzati"
        Me.txtMcAutorizzati.Size = New System.Drawing.Size(80, 20)
        Me.txtMcAutorizzati.TabIndex = 131
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(689, 395)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(79, 13)
        Me.Label3.TabIndex = 134
        Me.Label3.Text = "Mc. Autorizzati:"
        '
        'txtProvincia
        '
        Me.txtProvincia.Location = New System.Drawing.Point(784, 439)
        Me.txtProvincia.Name = "txtProvincia"
        Me.txtProvincia.Size = New System.Drawing.Size(80, 20)
        Me.txtProvincia.TabIndex = 131
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(704, 443)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(54, 13)
        Me.Label5.TabIndex = 134
        Me.Label5.Text = "Provincia:"
        '
        'txtComune
        '
        Me.txtComune.Location = New System.Drawing.Point(454, 440)
        Me.txtComune.Name = "txtComune"
        Me.txtComune.Size = New System.Drawing.Size(203, 20)
        Me.txtComune.TabIndex = 131
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(395, 440)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(49, 13)
        Me.Label7.TabIndex = 134
        Me.Label7.Text = "Comune:"
        '
        'btnRelazioni
        '
        Me.btnRelazioni.Location = New System.Drawing.Point(9, 439)
        Me.btnRelazioni.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnRelazioni.Name = "btnRelazioni"
        Me.btnRelazioni.Size = New System.Drawing.Size(89, 54)
        Me.btnRelazioni.TabIndex = 138
        Me.btnRelazioni.Text = "Relazione Immobili"
        Me.btnRelazioni.UseVisualStyleBackColor = True
        '
        'btnApriCartella
        '
        Me.btnApriCartella.Location = New System.Drawing.Point(212, 439)
        Me.btnApriCartella.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnApriCartella.Name = "btnApriCartella"
        Me.btnApriCartella.Size = New System.Drawing.Size(89, 54)
        Me.btnApriCartella.TabIndex = 139
        Me.btnApriCartella.Text = "Apri Cartella Documenti"
        Me.btnApriCartella.UseVisualStyleBackColor = True
        '
        'btnImportaDocumenti
        '
        Me.btnImportaDocumenti.Location = New System.Drawing.Point(111, 439)
        Me.btnImportaDocumenti.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnImportaDocumenti.Name = "btnImportaDocumenti"
        Me.btnImportaDocumenti.Size = New System.Drawing.Size(89, 54)
        Me.btnImportaDocumenti.TabIndex = 140
        Me.btnImportaDocumenti.Text = "Importa Documenti"
        Me.btnImportaDocumenti.UseVisualStyleBackColor = True
        '
        'btnAnnulla
        '
        Me.btnAnnulla.Image = Global.DomuSuite.My.Resources.Resources.Cancel_32x32
        Me.btnAnnulla.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnAnnulla.Location = New System.Drawing.Point(235, 355)
        Me.btnAnnulla.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnAnnulla.Name = "btnAnnulla"
        Me.btnAnnulla.Size = New System.Drawing.Size(64, 57)
        Me.btnAnnulla.TabIndex = 144
        Me.btnAnnulla.Text = "Annulla"
        Me.btnAnnulla.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnAnnulla.UseVisualStyleBackColor = True
        '
        'frmAutorizzazione
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(951, 514)
        Me.Controls.Add(Me.btnAnnulla)
        Me.Controls.Add(Me.btnImportaDocumenti)
        Me.Controls.Add(Me.btnApriCartella)
        Me.Controls.Add(Me.btnRelazioni)
        Me.Controls.Add(Me.dtpData)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.cmbTipoAutorizzazione)
        Me.Controls.Add(Me.txtNumero)
        Me.Controls.Add(Me.txtComune)
        Me.Controls.Add(Me.txtProvincia)
        Me.Controls.Add(Me.txtMcAutorizzati)
        Me.Controls.Add(Me.txtMqAutorizzati)
        Me.Controls.Add(Me.btnElimina)
        Me.Controls.Add(Me.btnSalva)
        Me.Controls.Add(Me.btnNuovo)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.dgvAutorizzazioni)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "frmAutorizzazione"
        Me.Text = "Autorizzazione"
        CType(Me.dgvAutorizzazioni, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dtpData As DateTimePicker
    Friend WithEvents Label6 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents cmbTipoAutorizzazione As ComboBox
    Friend WithEvents btnElimina As Button
    Friend WithEvents btnSalva As Button
    Friend WithEvents btnNuovo As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents dgvAutorizzazioni As DataGridView
    Friend WithEvents txtMqAutorizzati As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtNumero As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtMcAutorizzati As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtProvincia As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtComune As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents btnRelazioni As Button
    Friend WithEvents btnApriCartella As Button
    Friend WithEvents btnImportaDocumenti As Button
    Friend WithEvents btnAnnulla As Button
End Class
