<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLocazione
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
        Me.dgvImmobile = New System.Windows.Forms.DataGridView()
        Me.dgvLocazione = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnElimina = New System.Windows.Forms.Button()
        Me.btnSalva = New System.Windows.Forms.Button()
        Me.btnNuovo = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cmbPagamento = New System.Windows.Forms.ComboBox()
        Me.txtInquilino = New System.Windows.Forms.TextBox()
        Me.dtpFine = New System.Windows.Forms.DateTimePicker()
        Me.dtpInizio = New System.Windows.Forms.DateTimePicker()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtContratto = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtImporto = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.ChkAttivo = New System.Windows.Forms.CheckBox()
        Me.btnApriCartella = New System.Windows.Forms.Button()
        Me.btnImportaFile = New System.Windows.Forms.Button()
        Me.btnAnnulla = New System.Windows.Forms.Button()
        CType(Me.dgvImmobile, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvLocazione, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvImmobile
        '
        Me.dgvImmobile.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvImmobile.Location = New System.Drawing.Point(48, 38)
        Me.dgvImmobile.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvImmobile.Name = "dgvImmobile"
        Me.dgvImmobile.RowHeadersWidth = 51
        Me.dgvImmobile.RowTemplate.Height = 24
        Me.dgvImmobile.Size = New System.Drawing.Size(808, 290)
        Me.dgvImmobile.TabIndex = 0
        '
        'dgvLocazione
        '
        Me.dgvLocazione.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLocazione.Location = New System.Drawing.Point(48, 412)
        Me.dgvLocazione.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvLocazione.Name = "dgvLocazione"
        Me.dgvLocazione.RowHeadersWidth = 51
        Me.dgvLocazione.RowTemplate.Height = 24
        Me.dgvLocazione.Size = New System.Drawing.Size(1220, 224)
        Me.dgvLocazione.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(44, 15)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(99, 20)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "IMMOBILE"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(44, 389)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(95, 20)
        Me.Label2.TabIndex = 15
        Me.Label2.Text = "Locazione"
        '
        'btnElimina
        '
        Me.btnElimina.Image = Global.DomuSuite.My.Resources.Resources.Delete_32x32
        Me.btnElimina.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnElimina.Location = New System.Drawing.Point(964, 37)
        Me.btnElimina.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnElimina.Name = "btnElimina"
        Me.btnElimina.Size = New System.Drawing.Size(93, 70)
        Me.btnElimina.TabIndex = 85
        Me.btnElimina.Text = "Elimina"
        Me.btnElimina.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnElimina.UseVisualStyleBackColor = True
        '
        'btnSalva
        '
        Me.btnSalva.Enabled = False
        Me.btnSalva.Image = Global.DomuSuite.My.Resources.Resources.Save_32x321
        Me.btnSalva.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSalva.Location = New System.Drawing.Point(1062, 37)
        Me.btnSalva.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSalva.Name = "btnSalva"
        Me.btnSalva.Size = New System.Drawing.Size(94, 70)
        Me.btnSalva.TabIndex = 84
        Me.btnSalva.Text = "Salva"
        Me.btnSalva.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnSalva.UseVisualStyleBackColor = True
        '
        'btnNuovo
        '
        Me.btnNuovo.Image = Global.DomuSuite.My.Resources.Resources.Add_32x32
        Me.btnNuovo.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnNuovo.Location = New System.Drawing.Point(864, 38)
        Me.btnNuovo.Margin = New System.Windows.Forms.Padding(4)
        Me.btnNuovo.Name = "btnNuovo"
        Me.btnNuovo.Size = New System.Drawing.Size(93, 70)
        Me.btnNuovo.TabIndex = 83
        Me.btnNuovo.Text = "Nuovo"
        Me.btnNuovo.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNuovo.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(884, 137)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(59, 16)
        Me.Label3.TabIndex = 96
        Me.Label3.Text = "Inquilino:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(884, 286)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(80, 16)
        Me.Label4.TabIndex = 95
        Me.Label4.Text = "Pagamento:"
        '
        'cmbPagamento
        '
        Me.cmbPagamento.FormattingEnabled = True
        Me.cmbPagamento.Location = New System.Drawing.Point(997, 282)
        Me.cmbPagamento.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbPagamento.Name = "cmbPagamento"
        Me.cmbPagamento.Size = New System.Drawing.Size(259, 24)
        Me.cmbPagamento.TabIndex = 94
        '
        'txtInquilino
        '
        Me.txtInquilino.Location = New System.Drawing.Point(997, 134)
        Me.txtInquilino.Margin = New System.Windows.Forms.Padding(4)
        Me.txtInquilino.Name = "txtInquilino"
        Me.txtInquilino.Size = New System.Drawing.Size(259, 22)
        Me.txtInquilino.TabIndex = 93
        '
        'dtpFine
        '
        Me.dtpFine.Location = New System.Drawing.Point(997, 252)
        Me.dtpFine.Margin = New System.Windows.Forms.Padding(4)
        Me.dtpFine.Name = "dtpFine"
        Me.dtpFine.Size = New System.Drawing.Size(259, 22)
        Me.dtpFine.TabIndex = 102
        '
        'dtpInizio
        '
        Me.dtpInizio.Location = New System.Drawing.Point(997, 222)
        Me.dtpInizio.Margin = New System.Windows.Forms.Padding(4)
        Me.dtpInizio.Name = "dtpInizio"
        Me.dtpInizio.Size = New System.Drawing.Size(259, 22)
        Me.dtpInizio.TabIndex = 101
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(885, 256)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(68, 16)
        Me.Label7.TabIndex = 99
        Me.Label7.Text = "Data Fine:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(885, 226)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(72, 16)
        Me.Label6.TabIndex = 100
        Me.Label6.Text = "Data Inizio:"
        '
        'txtContratto
        '
        Me.txtContratto.Location = New System.Drawing.Point(997, 164)
        Me.txtContratto.Margin = New System.Windows.Forms.Padding(4)
        Me.txtContratto.Name = "txtContratto"
        Me.txtContratto.Size = New System.Drawing.Size(259, 22)
        Me.txtContratto.TabIndex = 93
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(884, 167)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(63, 16)
        Me.Label5.TabIndex = 96
        Me.Label5.Text = "Contratto:"
        '
        'txtImporto
        '
        Me.txtImporto.Location = New System.Drawing.Point(997, 194)
        Me.txtImporto.Margin = New System.Windows.Forms.Padding(4)
        Me.txtImporto.Name = "txtImporto"
        Me.txtImporto.Size = New System.Drawing.Size(259, 22)
        Me.txtImporto.TabIndex = 93
        '
        'Label8
        '
        Me.Label8.Location = New System.Drawing.Point(884, 197)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(113, 18)
        Me.Label8.TabIndex = 96
        Me.Label8.Text = "Importo Annuale:"
        '
        'ChkAttivo
        '
        Me.ChkAttivo.AutoSize = True
        Me.ChkAttivo.Location = New System.Drawing.Point(997, 327)
        Me.ChkAttivo.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.ChkAttivo.Name = "ChkAttivo"
        Me.ChkAttivo.Size = New System.Drawing.Size(62, 20)
        Me.ChkAttivo.TabIndex = 103
        Me.ChkAttivo.Text = "Attivo"
        Me.ChkAttivo.UseVisualStyleBackColor = True
        '
        'btnApriCartella
        '
        Me.btnApriCartella.Location = New System.Drawing.Point(695, 341)
        Me.btnApriCartella.Name = "btnApriCartella"
        Me.btnApriCartella.Size = New System.Drawing.Size(161, 66)
        Me.btnApriCartella.TabIndex = 140
        Me.btnApriCartella.Text = "Apri Cartella Documenti"
        Me.btnApriCartella.UseVisualStyleBackColor = True
        '
        'btnImportaFile
        '
        Me.btnImportaFile.Location = New System.Drawing.Point(519, 344)
        Me.btnImportaFile.Name = "btnImportaFile"
        Me.btnImportaFile.Size = New System.Drawing.Size(157, 60)
        Me.btnImportaFile.TabIndex = 142
        Me.btnImportaFile.Text = "Importa Documenti"
        Me.btnImportaFile.UseVisualStyleBackColor = True
        '
        'btnAnnulla
        '
        Me.btnAnnulla.Image = Global.DomuSuite.My.Resources.Resources.Cancel_32x32
        Me.btnAnnulla.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnAnnulla.Location = New System.Drawing.Point(1163, 37)
        Me.btnAnnulla.Name = "btnAnnulla"
        Me.btnAnnulla.Size = New System.Drawing.Size(93, 70)
        Me.btnAnnulla.TabIndex = 143
        Me.btnAnnulla.Text = "Annulla"
        Me.btnAnnulla.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnAnnulla.UseVisualStyleBackColor = True
        '
        'frmLocazione
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1280, 661)
        Me.Controls.Add(Me.btnAnnulla)
        Me.Controls.Add(Me.btnImportaFile)
        Me.Controls.Add(Me.btnApriCartella)
        Me.Controls.Add(Me.ChkAttivo)
        Me.Controls.Add(Me.dtpFine)
        Me.Controls.Add(Me.dtpInizio)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.cmbPagamento)
        Me.Controls.Add(Me.txtImporto)
        Me.Controls.Add(Me.txtContratto)
        Me.Controls.Add(Me.txtInquilino)
        Me.Controls.Add(Me.btnElimina)
        Me.Controls.Add(Me.btnSalva)
        Me.Controls.Add(Me.btnNuovo)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.dgvImmobile)
        Me.Controls.Add(Me.dgvLocazione)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "frmLocazione"
        Me.Text = "Locazioni"
        CType(Me.dgvImmobile, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvLocazione, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvImmobile As DataGridView
    Friend WithEvents dgvLocazione As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnElimina As Button
    Friend WithEvents btnSalva As Button
    Friend WithEvents btnNuovo As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents cmbPagamento As ComboBox
    Friend WithEvents txtInquilino As TextBox
    Friend WithEvents dtpFine As DateTimePicker
    Friend WithEvents dtpInizio As DateTimePicker
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtContratto As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtImporto As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents ChkAttivo As CheckBox
    Friend WithEvents btnApriCartella As Button
    Friend WithEvents btnImportaFile As Button
    Friend WithEvents btnAnnulla As Button
End Class
