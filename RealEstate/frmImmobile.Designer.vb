<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmImmobile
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
        Me.txtDescrizione = New System.Windows.Forms.TextBox()
        Me.txtIndirizzo = New System.Windows.Forms.TextBox()
        Me.txtCitta = New System.Windows.Forms.TextBox()
        Me.txtProv = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnNuovo = New System.Windows.Forms.Button()
        Me.btnElimina = New System.Windows.Forms.Button()
        Me.btnSalva = New System.Windows.Forms.Button()
        Me.btnApriCartella = New System.Windows.Forms.Button()
        Me.btnImportaDocumenti = New System.Windows.Forms.Button()
        Me.btnAnnulla = New System.Windows.Forms.Button()
        CType(Me.dgvImmobile, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvImmobile
        '
        Me.dgvImmobile.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvImmobile.Location = New System.Drawing.Point(41, 53)
        Me.dgvImmobile.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvImmobile.Name = "dgvImmobile"
        Me.dgvImmobile.RowHeadersWidth = 51
        Me.dgvImmobile.RowTemplate.Height = 24
        Me.dgvImmobile.Size = New System.Drawing.Size(827, 315)
        Me.dgvImmobile.TabIndex = 0
        '
        'txtDescrizione
        '
        Me.txtDescrizione.Location = New System.Drawing.Point(669, 386)
        Me.txtDescrizione.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtDescrizione.Name = "txtDescrizione"
        Me.txtDescrizione.Size = New System.Drawing.Size(199, 22)
        Me.txtDescrizione.TabIndex = 1
        '
        'txtIndirizzo
        '
        Me.txtIndirizzo.Location = New System.Drawing.Point(669, 415)
        Me.txtIndirizzo.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtIndirizzo.Name = "txtIndirizzo"
        Me.txtIndirizzo.Size = New System.Drawing.Size(199, 22)
        Me.txtIndirizzo.TabIndex = 1
        '
        'txtCitta
        '
        Me.txtCitta.Location = New System.Drawing.Point(669, 443)
        Me.txtCitta.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtCitta.Name = "txtCitta"
        Me.txtCitta.Size = New System.Drawing.Size(199, 22)
        Me.txtCitta.TabIndex = 1
        '
        'txtProv
        '
        Me.txtProv.Location = New System.Drawing.Point(669, 471)
        Me.txtProv.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtProv.Name = "txtProv"
        Me.txtProv.Size = New System.Drawing.Size(199, 22)
        Me.txtProv.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(587, 421)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(58, 16)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Indirizzo:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(587, 446)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(36, 16)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Città:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(587, 390)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(81, 16)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Descrizione:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(587, 474)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(66, 16)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "Provincia:"
        '
        'btnNuovo
        '
        Me.btnNuovo.Image = Global.DomuSuite.My.Resources.Resources.Add_32x32
        Me.btnNuovo.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnNuovo.Location = New System.Drawing.Point(43, 390)
        Me.btnNuovo.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnNuovo.Name = "btnNuovo"
        Me.btnNuovo.Size = New System.Drawing.Size(93, 80)
        Me.btnNuovo.TabIndex = 3
        Me.btnNuovo.Text = "Nuovo"
        Me.btnNuovo.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNuovo.UseVisualStyleBackColor = True
        '
        'btnElimina
        '
        Me.btnElimina.Image = Global.DomuSuite.My.Resources.Resources.Delete_32x32
        Me.btnElimina.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnElimina.Location = New System.Drawing.Point(142, 390)
        Me.btnElimina.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnElimina.Name = "btnElimina"
        Me.btnElimina.Size = New System.Drawing.Size(93, 80)
        Me.btnElimina.TabIndex = 4
        Me.btnElimina.Text = "Elimina"
        Me.btnElimina.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnElimina.UseVisualStyleBackColor = True
        '
        'btnSalva
        '
        Me.btnSalva.Image = Global.DomuSuite.My.Resources.Resources.Save_32x32
        Me.btnSalva.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSalva.Location = New System.Drawing.Point(241, 390)
        Me.btnSalva.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnSalva.Name = "btnSalva"
        Me.btnSalva.Size = New System.Drawing.Size(93, 80)
        Me.btnSalva.TabIndex = 5
        Me.btnSalva.Text = "Salva"
        Me.btnSalva.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnSalva.UseVisualStyleBackColor = True
        '
        'btnApriCartella
        '
        Me.btnApriCartella.Location = New System.Drawing.Point(328, 492)
        Me.btnApriCartella.Name = "btnApriCartella"
        Me.btnApriCartella.Size = New System.Drawing.Size(106, 66)
        Me.btnApriCartella.TabIndex = 6
        Me.btnApriCartella.Text = "Apri Percorso Immobile"
        Me.btnApriCartella.UseVisualStyleBackColor = True
        '
        'btnImportaDocumenti
        '
        Me.btnImportaDocumenti.Location = New System.Drawing.Point(197, 492)
        Me.btnImportaDocumenti.Name = "btnImportaDocumenti"
        Me.btnImportaDocumenti.Size = New System.Drawing.Size(116, 66)
        Me.btnImportaDocumenti.TabIndex = 7
        Me.btnImportaDocumenti.Text = "Importa Documenti Immobile"
        Me.btnImportaDocumenti.UseVisualStyleBackColor = True
        '
        'btnAnnulla
        '
        Me.btnAnnulla.Image = Global.DomuSuite.My.Resources.Resources.Cancel_32x32
        Me.btnAnnulla.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnAnnulla.Location = New System.Drawing.Point(341, 390)
        Me.btnAnnulla.Name = "btnAnnulla"
        Me.btnAnnulla.Size = New System.Drawing.Size(93, 80)
        Me.btnAnnulla.TabIndex = 8
        Me.btnAnnulla.Text = "Annulla"
        Me.btnAnnulla.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnAnnulla.UseVisualStyleBackColor = True
        '
        'frmImmobile
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1169, 576)
        Me.Controls.Add(Me.btnAnnulla)
        Me.Controls.Add(Me.btnImportaDocumenti)
        Me.Controls.Add(Me.btnApriCartella)
        Me.Controls.Add(Me.btnSalva)
        Me.Controls.Add(Me.btnElimina)
        Me.Controls.Add(Me.btnNuovo)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtProv)
        Me.Controls.Add(Me.txtCitta)
        Me.Controls.Add(Me.txtIndirizzo)
        Me.Controls.Add(Me.txtDescrizione)
        Me.Controls.Add(Me.dgvImmobile)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "frmImmobile"
        Me.Text = "Immobile"
        CType(Me.dgvImmobile, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvImmobile As DataGridView
    Friend WithEvents txtDescrizione As TextBox
    Friend WithEvents txtIndirizzo As TextBox
    Friend WithEvents txtCitta As TextBox
    Friend WithEvents txtProv As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btnNuovo As Button
    Friend WithEvents btnElimina As Button
    Friend WithEvents btnSalva As Button
    Friend WithEvents btnApriCartella As Button
    Friend WithEvents btnImportaDocumenti As Button
    Friend WithEvents btnAnnulla As Button
End Class
