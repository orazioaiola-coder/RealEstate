<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRogito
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
        Me.btnImportaDocumenti = New System.Windows.Forms.Button()
        Me.btnApriCartella = New System.Windows.Forms.Button()
        Me.btnRelazioni = New System.Windows.Forms.Button()
        Me.dtpData = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtRogito = New System.Windows.Forms.TextBox()
        Me.txtNotaio = New System.Windows.Forms.TextBox()
        Me.txtNote = New System.Windows.Forms.TextBox()
        Me.btnElimina = New System.Windows.Forms.Button()
        Me.btnSalva = New System.Windows.Forms.Button()
        Me.btnNuovo = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.dgvRogiti = New System.Windows.Forms.DataGridView()
        Me.btnAnnulla = New System.Windows.Forms.Button()
        CType(Me.dgvRogiti, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnImportaDocumenti
        '
        Me.btnImportaDocumenti.Location = New System.Drawing.Point(165, 551)
        Me.btnImportaDocumenti.Name = "btnImportaDocumenti"
        Me.btnImportaDocumenti.Size = New System.Drawing.Size(119, 66)
        Me.btnImportaDocumenti.TabIndex = 162
        Me.btnImportaDocumenti.Text = "Importa Documenti"
        Me.btnImportaDocumenti.UseVisualStyleBackColor = True
        '
        'btnApriCartella
        '
        Me.btnApriCartella.Location = New System.Drawing.Point(305, 551)
        Me.btnApriCartella.Name = "btnApriCartella"
        Me.btnApriCartella.Size = New System.Drawing.Size(119, 66)
        Me.btnApriCartella.TabIndex = 161
        Me.btnApriCartella.Text = "Apri Cartella Documenti"
        Me.btnApriCartella.UseVisualStyleBackColor = True
        '
        'btnRelazioni
        '
        Me.btnRelazioni.Location = New System.Drawing.Point(20, 553)
        Me.btnRelazioni.Name = "btnRelazioni"
        Me.btnRelazioni.Size = New System.Drawing.Size(119, 64)
        Me.btnRelazioni.TabIndex = 160
        Me.btnRelazioni.Text = "Relazioni Rogiti"
        Me.btnRelazioni.UseVisualStyleBackColor = True
        '
        'dtpData
        '
        Me.dtpData.Location = New System.Drawing.Point(679, 484)
        Me.dtpData.Margin = New System.Windows.Forms.Padding(4)
        Me.dtpData.Name = "dtpData"
        Me.dtpData.Size = New System.Drawing.Size(182, 22)
        Me.dtpData.TabIndex = 159
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(621, 484)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(39, 16)
        Me.Label6.TabIndex = 158
        Me.Label6.Text = "Data:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(602, 458)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(50, 16)
        Me.Label1.TabIndex = 156
        Me.Label1.Text = "Rogito:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(600, 514)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(50, 16)
        Me.Label7.TabIndex = 155
        Me.Label7.Text = "Notaio:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(926, 461)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(39, 16)
        Me.Label8.TabIndex = 157
        Me.Label8.Text = "Note:"
        '
        'txtRogito
        '
        Me.txtRogito.Location = New System.Drawing.Point(679, 454)
        Me.txtRogito.Margin = New System.Windows.Forms.Padding(4)
        Me.txtRogito.Name = "txtRogito"
        Me.txtRogito.Size = New System.Drawing.Size(114, 22)
        Me.txtRogito.TabIndex = 150
        '
        'txtNotaio
        '
        Me.txtNotaio.Location = New System.Drawing.Point(679, 514)
        Me.txtNotaio.Margin = New System.Windows.Forms.Padding(4)
        Me.txtNotaio.Name = "txtNotaio"
        Me.txtNotaio.Size = New System.Drawing.Size(269, 22)
        Me.txtNotaio.TabIndex = 149
        '
        'txtNote
        '
        Me.txtNote.Location = New System.Drawing.Point(983, 458)
        Me.txtNote.Margin = New System.Windows.Forms.Padding(4)
        Me.txtNote.Multiline = True
        Me.txtNote.Name = "txtNote"
        Me.txtNote.Size = New System.Drawing.Size(250, 89)
        Me.txtNote.TabIndex = 146
        '
        'btnElimina
        '
        Me.btnElimina.Image = Global.DomuSuite.My.Resources.Resources.Delete_32x32
        Me.btnElimina.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnElimina.Location = New System.Drawing.Point(120, 448)
        Me.btnElimina.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnElimina.Name = "btnElimina"
        Me.btnElimina.Size = New System.Drawing.Size(90, 70)
        Me.btnElimina.TabIndex = 145
        Me.btnElimina.Text = "Elimina"
        Me.btnElimina.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnElimina.UseVisualStyleBackColor = True
        '
        'btnSalva
        '
        Me.btnSalva.Enabled = False
        Me.btnSalva.Image = Global.DomuSuite.My.Resources.Resources.Save_32x321
        Me.btnSalva.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSalva.Location = New System.Drawing.Point(217, 448)
        Me.btnSalva.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSalva.Name = "btnSalva"
        Me.btnSalva.Size = New System.Drawing.Size(99, 70)
        Me.btnSalva.TabIndex = 144
        Me.btnSalva.Text = "Salva"
        Me.btnSalva.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnSalva.UseVisualStyleBackColor = True
        '
        'btnNuovo
        '
        Me.btnNuovo.Image = Global.DomuSuite.My.Resources.Resources.Add_32x32
        Me.btnNuovo.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnNuovo.Location = New System.Drawing.Point(20, 448)
        Me.btnNuovo.Margin = New System.Windows.Forms.Padding(4)
        Me.btnNuovo.Name = "btnNuovo"
        Me.btnNuovo.Size = New System.Drawing.Size(93, 70)
        Me.btnNuovo.TabIndex = 143
        Me.btnNuovo.Text = "Nuovo"
        Me.btnNuovo.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNuovo.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(16, 26)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(63, 20)
        Me.Label2.TabIndex = 142
        Me.Label2.Text = "Rogito"
        '
        'dgvRogiti
        '
        Me.dgvRogiti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvRogiti.Location = New System.Drawing.Point(20, 54)
        Me.dgvRogiti.Name = "dgvRogiti"
        Me.dgvRogiti.RowHeadersWidth = 51
        Me.dgvRogiti.RowTemplate.Height = 24
        Me.dgvRogiti.Size = New System.Drawing.Size(1237, 365)
        Me.dgvRogiti.TabIndex = 141
        '
        'btnAnnulla
        '
        Me.btnAnnulla.Image = Global.DomuSuite.My.Resources.Resources.Cancel_32x32
        Me.btnAnnulla.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnAnnulla.Location = New System.Drawing.Point(323, 448)
        Me.btnAnnulla.Name = "btnAnnulla"
        Me.btnAnnulla.Size = New System.Drawing.Size(93, 70)
        Me.btnAnnulla.TabIndex = 163
        Me.btnAnnulla.Text = "Annulla"
        Me.btnAnnulla.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnAnnulla.UseVisualStyleBackColor = True
        '
        'frmRogito
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1272, 642)
        Me.Controls.Add(Me.btnAnnulla)
        Me.Controls.Add(Me.btnImportaDocumenti)
        Me.Controls.Add(Me.btnApriCartella)
        Me.Controls.Add(Me.btnRelazioni)
        Me.Controls.Add(Me.dtpData)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtRogito)
        Me.Controls.Add(Me.txtNotaio)
        Me.Controls.Add(Me.txtNote)
        Me.Controls.Add(Me.btnElimina)
        Me.Controls.Add(Me.btnSalva)
        Me.Controls.Add(Me.btnNuovo)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.dgvRogiti)
        Me.Name = "frmRogito"
        Me.Text = "frmRogito"
        CType(Me.dgvRogiti, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnImportaDocumenti As Button
    Friend WithEvents btnApriCartella As Button
    Friend WithEvents btnRelazioni As Button
    Friend WithEvents dtpData As DateTimePicker
    Friend WithEvents Label6 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txtRogito As TextBox
    Friend WithEvents txtNotaio As TextBox
    Friend WithEvents txtNote As TextBox
    Friend WithEvents btnElimina As Button
    Friend WithEvents btnSalva As Button
    Friend WithEvents btnNuovo As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents dgvRogiti As DataGridView
    Friend WithEvents btnAnnulla As Button
End Class
