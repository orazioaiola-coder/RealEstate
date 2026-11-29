<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTributo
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
        Me.ChkPagato = New System.Windows.Forms.CheckBox()
        Me.dtpPagato = New System.Windows.Forms.DateTimePicker()
        Me.dtpScadenza = New System.Windows.Forms.DateTimePicker()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cmbTipo = New System.Windows.Forms.ComboBox()
        Me.txtImporto = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.dgvImmobile = New System.Windows.Forms.DataGridView()
        Me.dgvTributo = New System.Windows.Forms.DataGridView()
        Me.btnIMU = New System.Windows.Forms.Button()
        Me.btnElimina = New System.Windows.Forms.Button()
        Me.btnSalva = New System.Windows.Forms.Button()
        Me.btnNuovo = New System.Windows.Forms.Button()
        Me.btnApriCartella = New System.Windows.Forms.Button()
        Me.btnImportaFile = New System.Windows.Forms.Button()
        Me.btnAnnulla = New System.Windows.Forms.Button()
        CType(Me.dgvImmobile, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvTributo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ChkPagato
        '
        Me.ChkPagato.AutoSize = True
        Me.ChkPagato.Location = New System.Drawing.Point(737, 220)
        Me.ChkPagato.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ChkPagato.Name = "ChkPagato"
        Me.ChkPagato.Size = New System.Drawing.Size(60, 17)
        Me.ChkPagato.TabIndex = 123
        Me.ChkPagato.Text = "Pagato"
        Me.ChkPagato.UseVisualStyleBackColor = True
        '
        'dtpPagato
        '
        Me.dtpPagato.Location = New System.Drawing.Point(737, 188)
        Me.dtpPagato.Name = "dtpPagato"
        Me.dtpPagato.Size = New System.Drawing.Size(195, 20)
        Me.dtpPagato.TabIndex = 122
        '
        'dtpScadenza
        '
        Me.dtpScadenza.Location = New System.Drawing.Point(737, 163)
        Me.dtpScadenza.Name = "dtpScadenza"
        Me.dtpScadenza.Size = New System.Drawing.Size(195, 20)
        Me.dtpScadenza.TabIndex = 121
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(654, 191)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(70, 13)
        Me.Label7.TabIndex = 119
        Me.Label7.Text = "Data Pagato:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(654, 167)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(84, 13)
        Me.Label6.TabIndex = 120
        Me.Label6.Text = "Data Scadenza:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(652, 143)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(45, 13)
        Me.Label8.TabIndex = 118
        Me.Label8.Text = "Importo:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(652, 118)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(67, 13)
        Me.Label4.TabIndex = 115
        Me.Label4.Text = "Tipo Tributo:"
        '
        'cmbTipo
        '
        Me.cmbTipo.FormattingEnabled = True
        Me.cmbTipo.Location = New System.Drawing.Point(737, 115)
        Me.cmbTipo.Name = "cmbTipo"
        Me.cmbTipo.Size = New System.Drawing.Size(195, 21)
        Me.cmbTipo.TabIndex = 114
        '
        'txtImporto
        '
        Me.txtImporto.Location = New System.Drawing.Point(737, 141)
        Me.txtImporto.Name = "txtImporto"
        Me.txtImporto.Size = New System.Drawing.Size(195, 20)
        Me.txtImporto.TabIndex = 113
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(22, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(78, 16)
        Me.Label1.TabIndex = 106
        Me.Label1.Text = "IMMOBILE"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(22, 324)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(56, 16)
        Me.Label2.TabIndex = 107
        Me.Label2.Text = "Tributo"
        '
        'dgvImmobile
        '
        Me.dgvImmobile.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvImmobile.Location = New System.Drawing.Point(26, 37)
        Me.dgvImmobile.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.dgvImmobile.Name = "dgvImmobile"
        Me.dgvImmobile.RowHeadersWidth = 51
        Me.dgvImmobile.RowTemplate.Height = 24
        Me.dgvImmobile.Size = New System.Drawing.Size(606, 240)
        Me.dgvImmobile.TabIndex = 105
        '
        'dgvTributo
        '
        Me.dgvTributo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTributo.Location = New System.Drawing.Point(26, 343)
        Me.dgvTributo.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.dgvTributo.Name = "dgvTributo"
        Me.dgvTributo.RowHeadersWidth = 51
        Me.dgvTributo.RowTemplate.Height = 24
        Me.dgvTributo.Size = New System.Drawing.Size(915, 182)
        Me.dgvTributo.TabIndex = 104
        '
        'btnIMU
        '
        Me.btnIMU.Image = Global.DomuSuite.My.Resources.Resources.imu_32x32
        Me.btnIMU.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnIMU.Location = New System.Drawing.Point(843, 261)
        Me.btnIMU.Name = "btnIMU"
        Me.btnIMU.Size = New System.Drawing.Size(89, 57)
        Me.btnIMU.TabIndex = 124
        Me.btnIMU.Text = "Calcolo IMU"
        Me.btnIMU.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnIMU.UseVisualStyleBackColor = True
        '
        'btnElimina
        '
        Me.btnElimina.Image = Global.DomuSuite.My.Resources.Resources.Delete_32x32
        Me.btnElimina.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnElimina.Location = New System.Drawing.Point(719, 37)
        Me.btnElimina.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnElimina.Name = "btnElimina"
        Me.btnElimina.Size = New System.Drawing.Size(70, 57)
        Me.btnElimina.TabIndex = 110
        Me.btnElimina.Text = "Elimina"
        Me.btnElimina.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnElimina.UseVisualStyleBackColor = True
        '
        'btnSalva
        '
        Me.btnSalva.Enabled = False
        Me.btnSalva.Image = Global.DomuSuite.My.Resources.Resources.Save_32x321
        Me.btnSalva.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSalva.Location = New System.Drawing.Point(794, 37)
        Me.btnSalva.Name = "btnSalva"
        Me.btnSalva.Size = New System.Drawing.Size(68, 57)
        Me.btnSalva.TabIndex = 109
        Me.btnSalva.Text = "Salva"
        Me.btnSalva.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnSalva.UseVisualStyleBackColor = True
        '
        'btnNuovo
        '
        Me.btnNuovo.Image = Global.DomuSuite.My.Resources.Resources.Add_32x32
        Me.btnNuovo.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnNuovo.Location = New System.Drawing.Point(644, 37)
        Me.btnNuovo.Name = "btnNuovo"
        Me.btnNuovo.Size = New System.Drawing.Size(70, 57)
        Me.btnNuovo.TabIndex = 108
        Me.btnNuovo.Text = "Nuovo"
        Me.btnNuovo.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNuovo.UseVisualStyleBackColor = True
        '
        'btnApriCartella
        '
        Me.btnApriCartella.Location = New System.Drawing.Point(512, 281)
        Me.btnApriCartella.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnApriCartella.Name = "btnApriCartella"
        Me.btnApriCartella.Size = New System.Drawing.Size(121, 54)
        Me.btnApriCartella.TabIndex = 141
        Me.btnApriCartella.Text = "Apri Cartella Documenti"
        Me.btnApriCartella.UseVisualStyleBackColor = True
        '
        'btnImportaFile
        '
        Me.btnImportaFile.Location = New System.Drawing.Point(376, 281)
        Me.btnImportaFile.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnImportaFile.Name = "btnImportaFile"
        Me.btnImportaFile.Size = New System.Drawing.Size(118, 54)
        Me.btnImportaFile.TabIndex = 142
        Me.btnImportaFile.Text = "Importa Documenti"
        Me.btnImportaFile.UseVisualStyleBackColor = True
        '
        'btnAnnulla
        '
        Me.btnAnnulla.Image = Global.DomuSuite.My.Resources.Resources.Cancel_32x32
        Me.btnAnnulla.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnAnnulla.Location = New System.Drawing.Point(868, 37)
        Me.btnAnnulla.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnAnnulla.Name = "btnAnnulla"
        Me.btnAnnulla.Size = New System.Drawing.Size(64, 59)
        Me.btnAnnulla.TabIndex = 143
        Me.btnAnnulla.Text = " Annulla"
        Me.btnAnnulla.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnAnnulla.UseVisualStyleBackColor = True
        '
        'frmTributo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(963, 544)
        Me.Controls.Add(Me.btnAnnulla)
        Me.Controls.Add(Me.btnImportaFile)
        Me.Controls.Add(Me.btnApriCartella)
        Me.Controls.Add(Me.btnIMU)
        Me.Controls.Add(Me.ChkPagato)
        Me.Controls.Add(Me.dtpPagato)
        Me.Controls.Add(Me.dtpScadenza)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.cmbTipo)
        Me.Controls.Add(Me.txtImporto)
        Me.Controls.Add(Me.btnElimina)
        Me.Controls.Add(Me.btnSalva)
        Me.Controls.Add(Me.btnNuovo)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.dgvImmobile)
        Me.Controls.Add(Me.dgvTributo)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "frmTributo"
        Me.Text = "Tributi"
        CType(Me.dgvImmobile, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvTributo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ChkPagato As CheckBox
    Friend WithEvents dtpPagato As DateTimePicker
    Friend WithEvents dtpScadenza As DateTimePicker
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents cmbTipo As ComboBox
    Friend WithEvents txtImporto As TextBox
    Friend WithEvents btnElimina As Button
    Friend WithEvents btnSalva As Button
    Friend WithEvents btnNuovo As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents dgvImmobile As DataGridView
    Friend WithEvents dgvTributo As DataGridView
    Friend WithEvents btnIMU As Button
    Friend WithEvents btnApriCartella As Button
    Friend WithEvents btnImportaFile As Button
    Friend WithEvents btnAnnulla As Button
End Class
