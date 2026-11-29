<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmImmobileAutorizzazione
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
        Me.dgvImmobili = New System.Windows.Forms.DataGridView()
        Me.dgvAutorizzazioni = New System.Windows.Forms.DataGridView()
        Me.dgvRelazioni = New System.Windows.Forms.DataGridView()
        Me.btnSalvaRelazione = New System.Windows.Forms.Button()
        Me.btnEliminaRelazione = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnApriCartellaAutorizzazione = New System.Windows.Forms.Button()
        CType(Me.dgvImmobili, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvAutorizzazioni, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvRelazioni, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvImmobili
        '
        Me.dgvImmobili.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvImmobili.Location = New System.Drawing.Point(69, 41)
        Me.dgvImmobili.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvImmobili.Name = "dgvImmobili"
        Me.dgvImmobili.RowHeadersWidth = 51
        Me.dgvImmobili.RowTemplate.Height = 24
        Me.dgvImmobili.Size = New System.Drawing.Size(975, 297)
        Me.dgvImmobili.TabIndex = 0
        '
        'dgvAutorizzazioni
        '
        Me.dgvAutorizzazioni.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvAutorizzazioni.Location = New System.Drawing.Point(69, 373)
        Me.dgvAutorizzazioni.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvAutorizzazioni.Name = "dgvAutorizzazioni"
        Me.dgvAutorizzazioni.RowHeadersWidth = 51
        Me.dgvAutorizzazioni.RowTemplate.Height = 24
        Me.dgvAutorizzazioni.Size = New System.Drawing.Size(975, 297)
        Me.dgvAutorizzazioni.TabIndex = 0
        '
        'dgvRelazioni
        '
        Me.dgvRelazioni.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvRelazioni.Location = New System.Drawing.Point(1105, 46)
        Me.dgvRelazioni.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvRelazioni.Name = "dgvRelazioni"
        Me.dgvRelazioni.RowHeadersWidth = 51
        Me.dgvRelazioni.RowTemplate.Height = 24
        Me.dgvRelazioni.Size = New System.Drawing.Size(812, 292)
        Me.dgvRelazioni.TabIndex = 1
        '
        'btnSalvaRelazione
        '
        Me.btnSalvaRelazione.Location = New System.Drawing.Point(1115, 399)
        Me.btnSalvaRelazione.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnSalvaRelazione.Name = "btnSalvaRelazione"
        Me.btnSalvaRelazione.Size = New System.Drawing.Size(149, 105)
        Me.btnSalvaRelazione.TabIndex = 2
        Me.btnSalvaRelazione.Text = "Salva Relazione"
        Me.btnSalvaRelazione.UseVisualStyleBackColor = True
        '
        'btnEliminaRelazione
        '
        Me.btnEliminaRelazione.Location = New System.Drawing.Point(1105, 558)
        Me.btnEliminaRelazione.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnEliminaRelazione.Name = "btnEliminaRelazione"
        Me.btnEliminaRelazione.Size = New System.Drawing.Size(157, 100)
        Me.btnEliminaRelazione.TabIndex = 3
        Me.btnEliminaRelazione.Text = "Elimina Relazione"
        Me.btnEliminaRelazione.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(66, 23)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(64, 16)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "IMMOBILI"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(66, 354)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(117, 16)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "AUTORIZZAZIONI"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(1102, 24)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(294, 20)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "RELAZIONI -- > Immobili-Autorizzazioni"
        '
        'btnApriCartellaAutorizzazione
        '
        Me.btnApriCartellaAutorizzazione.Location = New System.Drawing.Point(1369, 399)
        Me.btnApriCartellaAutorizzazione.Name = "btnApriCartellaAutorizzazione"
        Me.btnApriCartellaAutorizzazione.Size = New System.Drawing.Size(177, 100)
        Me.btnApriCartellaAutorizzazione.TabIndex = 5
        Me.btnApriCartellaAutorizzazione.Text = "Apri Cartella Autorizzazione"
        Me.btnApriCartellaAutorizzazione.UseVisualStyleBackColor = True
        '
        'frmImmobileAutorizzazione
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1944, 884)
        Me.Controls.Add(Me.btnApriCartellaAutorizzazione)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnEliminaRelazione)
        Me.Controls.Add(Me.btnSalvaRelazione)
        Me.Controls.Add(Me.dgvRelazioni)
        Me.Controls.Add(Me.dgvAutorizzazioni)
        Me.Controls.Add(Me.dgvImmobili)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "frmImmobileAutorizzazione"
        Me.Text = "Immobile Autorizzazione"
        CType(Me.dgvImmobili, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvAutorizzazioni, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvRelazioni, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvImmobili As DataGridView
    Friend WithEvents dgvAutorizzazioni As DataGridView
    Friend WithEvents dgvRelazioni As DataGridView
    Friend WithEvents btnSalvaRelazione As Button
    Friend WithEvents btnEliminaRelazione As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents btnApriCartellaAutorizzazione As Button
End Class
