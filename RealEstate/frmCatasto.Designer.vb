<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCatasto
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
        Me.ChkAttivo = New System.Windows.Forms.CheckBox()
        Me.dtpData = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cmbUrbanoTerreni = New System.Windows.Forms.ComboBox()
        Me.txtSub = New System.Windows.Forms.TextBox()
        Me.txtParticella = New System.Windows.Forms.TextBox()
        Me.txtFoglio = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.dgvImmobile = New System.Windows.Forms.DataGridView()
        Me.dgvCatasto = New System.Windows.Forms.DataGridView()
        Me.txtClasse = New System.Windows.Forms.TextBox()
        Me.txtCategoria = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtRendita = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtConsistenza = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtQualita = New System.Windows.Forms.TextBox()
        Me.txtRedditoDominicale = New System.Windows.Forms.TextBox()
        Me.txtRedditoAgrario = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.lnkApriCartella = New System.Windows.Forms.LinkLabel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnElimina = New System.Windows.Forms.Button()
        Me.btnSalva = New System.Windows.Forms.Button()
        Me.btnNuovo = New System.Windows.Forms.Button()
        Me.btnApriCartella = New System.Windows.Forms.Button()
        Me.btnImportaFile = New System.Windows.Forms.Button()
        Me.btnAnnulla = New System.Windows.Forms.Button()
        CType(Me.dgvImmobile, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvCatasto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ChkAttivo
        '
        Me.ChkAttivo.AutoSize = True
        Me.ChkAttivo.Enabled = False
        Me.ChkAttivo.Location = New System.Drawing.Point(885, 181)
        Me.ChkAttivo.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.ChkAttivo.Name = "ChkAttivo"
        Me.ChkAttivo.Size = New System.Drawing.Size(62, 20)
        Me.ChkAttivo.TabIndex = 123
        Me.ChkAttivo.Text = "Attivo"
        Me.ChkAttivo.UseVisualStyleBackColor = True
        '
        'dtpData
        '
        Me.dtpData.Enabled = False
        Me.dtpData.Location = New System.Drawing.Point(1036, 181)
        Me.dtpData.Margin = New System.Windows.Forms.Padding(4)
        Me.dtpData.Name = "dtpData"
        Me.dtpData.Size = New System.Drawing.Size(213, 22)
        Me.dtpData.TabIndex = 121
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(985, 186)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(39, 16)
        Me.Label6.TabIndex = 120
        Me.Label6.Text = "Data:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(1081, 222)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(34, 16)
        Me.Label8.TabIndex = 118
        Me.Label8.Text = "Sub:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(981, 222)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(66, 16)
        Me.Label5.TabIndex = 117
        Me.Label5.Text = "Particella:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(883, 222)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(48, 16)
        Me.Label3.TabIndex = 116
        Me.Label3.Text = "Foglio:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(883, 143)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(117, 16)
        Me.Label4.TabIndex = 115
        Me.Label4.Text = "Urbano/Terreni:"
        '
        'cmbUrbanoTerreni
        '
        Me.cmbUrbanoTerreni.Enabled = False
        Me.cmbUrbanoTerreni.FormattingEnabled = True
        Me.cmbUrbanoTerreni.Items.AddRange(New Object() {"Urbano", "Terreni"})
        Me.cmbUrbanoTerreni.Location = New System.Drawing.Point(1036, 138)
        Me.cmbUrbanoTerreni.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbUrbanoTerreni.Name = "cmbUrbanoTerreni"
        Me.cmbUrbanoTerreni.Size = New System.Drawing.Size(213, 24)
        Me.cmbUrbanoTerreni.TabIndex = 114
        '
        'txtSub
        '
        Me.txtSub.Enabled = False
        Me.txtSub.Location = New System.Drawing.Point(1085, 246)
        Me.txtSub.Margin = New System.Windows.Forms.Padding(4)
        Me.txtSub.Name = "txtSub"
        Me.txtSub.Size = New System.Drawing.Size(63, 22)
        Me.txtSub.TabIndex = 113
        '
        'txtParticella
        '
        Me.txtParticella.Enabled = False
        Me.txtParticella.Location = New System.Drawing.Point(985, 246)
        Me.txtParticella.Margin = New System.Windows.Forms.Padding(4)
        Me.txtParticella.Name = "txtParticella"
        Me.txtParticella.Size = New System.Drawing.Size(63, 22)
        Me.txtParticella.TabIndex = 112
        '
        'txtFoglio
        '
        Me.txtFoglio.Enabled = False
        Me.txtFoglio.Location = New System.Drawing.Point(880, 246)
        Me.txtFoglio.Margin = New System.Windows.Forms.Padding(4)
        Me.txtFoglio.Name = "txtFoglio"
        Me.txtFoglio.Size = New System.Drawing.Size(63, 22)
        Me.txtFoglio.TabIndex = 111
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(21, 14)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(99, 20)
        Me.Label1.TabIndex = 106
        Me.Label1.Text = "IMMOBILE"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(21, 428)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(74, 20)
        Me.Label2.TabIndex = 107
        Me.Label2.Text = "Catasto"
        '
        'dgvImmobile
        '
        Me.dgvImmobile.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvImmobile.Location = New System.Drawing.Point(27, 42)
        Me.dgvImmobile.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvImmobile.Name = "dgvImmobile"
        Me.dgvImmobile.RowHeadersWidth = 51
        Me.dgvImmobile.RowTemplate.Height = 24
        Me.dgvImmobile.Size = New System.Drawing.Size(808, 330)
        Me.dgvImmobile.TabIndex = 105
        '
        'dgvCatasto
        '
        Me.dgvCatasto.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvCatasto.Location = New System.Drawing.Point(27, 457)
        Me.dgvCatasto.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvCatasto.Name = "dgvCatasto"
        Me.dgvCatasto.RowHeadersWidth = 51
        Me.dgvCatasto.RowTemplate.Height = 24
        Me.dgvCatasto.Size = New System.Drawing.Size(1699, 224)
        Me.dgvCatasto.TabIndex = 104
        '
        'txtClasse
        '
        Me.txtClasse.Enabled = False
        Me.txtClasse.Location = New System.Drawing.Point(1187, 246)
        Me.txtClasse.Margin = New System.Windows.Forms.Padding(4)
        Me.txtClasse.Name = "txtClasse"
        Me.txtClasse.Size = New System.Drawing.Size(63, 22)
        Me.txtClasse.TabIndex = 112
        '
        'txtCategoria
        '
        Me.txtCategoria.Enabled = False
        Me.txtCategoria.Location = New System.Drawing.Point(995, 315)
        Me.txtCategoria.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCategoria.Name = "txtCategoria"
        Me.txtCategoria.Size = New System.Drawing.Size(72, 22)
        Me.txtCategoria.TabIndex = 113
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(1183, 222)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(52, 16)
        Me.Label7.TabIndex = 117
        Me.Label7.Text = "Classe:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(999, 290)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(69, 16)
        Me.Label9.TabIndex = 118
        Me.Label9.Text = "Categoria:"
        '
        'txtRendita
        '
        Me.txtRendita.Enabled = False
        Me.txtRendita.Location = New System.Drawing.Point(1085, 315)
        Me.txtRendita.Margin = New System.Windows.Forms.Padding(4)
        Me.txtRendita.Name = "txtRendita"
        Me.txtRendita.Size = New System.Drawing.Size(72, 22)
        Me.txtRendita.TabIndex = 113
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(1091, 290)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(57, 16)
        Me.Label10.TabIndex = 118
        Me.Label10.Text = "Rendita:"
        '
        'txtConsistenza
        '
        Me.txtConsistenza.Enabled = False
        Me.txtConsistenza.Location = New System.Drawing.Point(1177, 315)
        Me.txtConsistenza.Margin = New System.Windows.Forms.Padding(4)
        Me.txtConsistenza.Name = "txtConsistenza"
        Me.txtConsistenza.Size = New System.Drawing.Size(72, 22)
        Me.txtConsistenza.TabIndex = 113
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(1173, 290)
        Me.Label14.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(83, 16)
        Me.Label14.TabIndex = 118
        Me.Label14.Text = "Consistenza:"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(911, 315)
        Me.Label15.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(62, 16)
        Me.Label15.TabIndex = 115
        Me.Label15.Text = "Urbano:"
        '
        'txtQualita
        '
        Me.txtQualita.Enabled = False
        Me.txtQualita.Location = New System.Drawing.Point(995, 382)
        Me.txtQualita.Margin = New System.Windows.Forms.Padding(4)
        Me.txtQualita.Name = "txtQualita"
        Me.txtQualita.Size = New System.Drawing.Size(72, 22)
        Me.txtQualita.TabIndex = 113
        '
        'txtRedditoDominicale
        '
        Me.txtRedditoDominicale.Enabled = False
        Me.txtRedditoDominicale.Location = New System.Drawing.Point(1085, 382)
        Me.txtRedditoDominicale.Margin = New System.Windows.Forms.Padding(4)
        Me.txtRedditoDominicale.Name = "txtRedditoDominicale"
        Me.txtRedditoDominicale.Size = New System.Drawing.Size(72, 22)
        Me.txtRedditoDominicale.TabIndex = 113
        '
        'txtRedditoAgrario
        '
        Me.txtRedditoAgrario.Enabled = False
        Me.txtRedditoAgrario.Location = New System.Drawing.Point(1177, 382)
        Me.txtRedditoAgrario.Margin = New System.Windows.Forms.Padding(4)
        Me.txtRedditoAgrario.Name = "txtRedditoAgrario"
        Me.txtRedditoAgrario.Size = New System.Drawing.Size(72, 22)
        Me.txtRedditoAgrario.TabIndex = 113
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(911, 382)
        Me.Label16.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(61, 16)
        Me.Label16.TabIndex = 115
        Me.Label16.Text = "Terreni:"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(999, 357)
        Me.Label17.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(52, 16)
        Me.Label17.TabIndex = 118
        Me.Label17.Text = "Qualità:"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(1072, 358)
        Me.Label18.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(93, 16)
        Me.Label18.TabIndex = 118
        Me.Label18.Text = "Reddito Dom.:"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(1173, 357)
        Me.Label19.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(85, 16)
        Me.Label19.TabIndex = 118
        Me.Label19.Text = "Reddito Agr.:"
        '
        'lnkApriCartella
        '
        Me.lnkApriCartella.AutoSize = True
        Me.lnkApriCartella.Location = New System.Drawing.Point(339, 14)
        Me.lnkApriCartella.Name = "lnkApriCartella"
        Me.lnkApriCartella.Size = New System.Drawing.Size(192, 16)
        Me.lnkApriCartella.TabIndex = 124
        Me.lnkApriCartella.TabStop = True
        Me.lnkApriCartella.Text = "Apri La Carttella Dei Documenti"
        Me.lnkApriCartella.Visible = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.DomuSuite.My.Resources.Resources.mappa
        Me.PictureBox1.Location = New System.Drawing.Point(1305, 42)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(419, 368)
        Me.PictureBox1.TabIndex = 125
        Me.PictureBox1.TabStop = False
        '
        'btnElimina
        '
        Me.btnElimina.Image = Global.DomuSuite.My.Resources.Resources.Delete_32x32
        Me.btnElimina.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnElimina.Location = New System.Drawing.Point(954, 42)
        Me.btnElimina.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnElimina.Name = "btnElimina"
        Me.btnElimina.Size = New System.Drawing.Size(88, 70)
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
        Me.btnSalva.Location = New System.Drawing.Point(1049, 42)
        Me.btnSalva.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSalva.Name = "btnSalva"
        Me.btnSalva.Size = New System.Drawing.Size(87, 70)
        Me.btnSalva.TabIndex = 109
        Me.btnSalva.Text = "Salva"
        Me.btnSalva.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnSalva.UseVisualStyleBackColor = True
        '
        'btnNuovo
        '
        Me.btnNuovo.Image = Global.DomuSuite.My.Resources.Resources.Add_32x32
        Me.btnNuovo.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnNuovo.Location = New System.Drawing.Point(855, 42)
        Me.btnNuovo.Margin = New System.Windows.Forms.Padding(4)
        Me.btnNuovo.Name = "btnNuovo"
        Me.btnNuovo.Size = New System.Drawing.Size(92, 70)
        Me.btnNuovo.TabIndex = 108
        Me.btnNuovo.Text = "Nuovo"
        Me.btnNuovo.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNuovo.UseVisualStyleBackColor = True
        '
        'btnApriCartella
        '
        Me.btnApriCartella.Location = New System.Drawing.Point(674, 380)
        Me.btnApriCartella.Name = "btnApriCartella"
        Me.btnApriCartella.Size = New System.Drawing.Size(161, 66)
        Me.btnApriCartella.TabIndex = 140
        Me.btnApriCartella.Text = "Apri Cartella Documenti"
        Me.btnApriCartella.UseVisualStyleBackColor = True
        '
        'btnImportaFile
        '
        Me.btnImportaFile.Location = New System.Drawing.Point(511, 382)
        Me.btnImportaFile.Name = "btnImportaFile"
        Me.btnImportaFile.Size = New System.Drawing.Size(157, 64)
        Me.btnImportaFile.TabIndex = 141
        Me.btnImportaFile.Text = "Importa Documenti"
        Me.btnImportaFile.UseVisualStyleBackColor = True
        '
        'btnAnnulla
        '
        Me.btnAnnulla.Image = Global.DomuSuite.My.Resources.Resources.Cancel_32x32
        Me.btnAnnulla.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnAnnulla.Location = New System.Drawing.Point(1142, 42)
        Me.btnAnnulla.Name = "btnAnnulla"
        Me.btnAnnulla.Size = New System.Drawing.Size(93, 70)
        Me.btnAnnulla.TabIndex = 142
        Me.btnAnnulla.Text = "Annulla"
        Me.btnAnnulla.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnAnnulla.UseVisualStyleBackColor = True
        '
        'frmCatasto
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1736, 701)
        Me.Controls.Add(Me.btnAnnulla)
        Me.Controls.Add(Me.btnImportaFile)
        Me.Controls.Add(Me.btnApriCartella)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lnkApriCartella)
        Me.Controls.Add(Me.ChkAttivo)
        Me.Controls.Add(Me.dtpData)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label19)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.Label18)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtRedditoAgrario)
        Me.Controls.Add(Me.txtConsistenza)
        Me.Controls.Add(Me.txtRedditoDominicale)
        Me.Controls.Add(Me.txtQualita)
        Me.Controls.Add(Me.txtRendita)
        Me.Controls.Add(Me.txtCategoria)
        Me.Controls.Add(Me.cmbUrbanoTerreni)
        Me.Controls.Add(Me.txtClasse)
        Me.Controls.Add(Me.txtSub)
        Me.Controls.Add(Me.txtParticella)
        Me.Controls.Add(Me.txtFoglio)
        Me.Controls.Add(Me.btnElimina)
        Me.Controls.Add(Me.btnSalva)
        Me.Controls.Add(Me.btnNuovo)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.dgvImmobile)
        Me.Controls.Add(Me.dgvCatasto)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "frmCatasto"
        Me.Text = "Dati Catastali"
        CType(Me.dgvImmobile, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvCatasto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ChkAttivo As CheckBox
    Friend WithEvents dtpData As DateTimePicker
    Friend WithEvents Label6 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents cmbUrbanoTerreni As ComboBox
    Friend WithEvents txtSub As TextBox
    Friend WithEvents txtParticella As TextBox
    Friend WithEvents txtFoglio As TextBox
    Friend WithEvents btnElimina As Button
    Friend WithEvents btnSalva As Button
    Friend WithEvents btnNuovo As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents dgvImmobile As DataGridView
    Friend WithEvents dgvCatasto As DataGridView
    Friend WithEvents txtClasse As TextBox
    Friend WithEvents txtCategoria As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtRendita As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtConsistenza As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents txtQualita As TextBox
    Friend WithEvents txtRedditoDominicale As TextBox
    Friend WithEvents txtRedditoAgrario As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents lnkApriCartella As LinkLabel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnApriCartella As Button
    Friend WithEvents btnImportaFile As Button
    Friend WithEvents btnAnnulla As Button
End Class
