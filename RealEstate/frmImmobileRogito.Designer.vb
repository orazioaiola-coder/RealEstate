<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmImmobileRogito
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
        Me.btnApriCartella = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnEliminaRelazione = New System.Windows.Forms.Button()
        Me.btnSalvaRelazione = New System.Windows.Forms.Button()
        Me.dgvRelazioni = New System.Windows.Forms.DataGridView()
        Me.dgvRogiti = New System.Windows.Forms.DataGridView()
        Me.dgvImmobili = New System.Windows.Forms.DataGridView()
        CType(Me.dgvRelazioni, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvRogiti, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvImmobili, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnApriCartella
        '
        Me.btnApriCartella.Location = New System.Drawing.Point(1325, 392)
        Me.btnApriCartella.Name = "btnApriCartella"
        Me.btnApriCartella.Size = New System.Drawing.Size(177, 100)
        Me.btnApriCartella.TabIndex = 14
        Me.btnApriCartella.Text = "Apri Cartella Rogito"
        Me.btnApriCartella.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(1058, 17)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(189, 16)
        Me.Label3.TabIndex = 11
        Me.Label3.Text = "RELAZIONI -- > Immobili-Rogiti"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(22, 346)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(52, 16)
        Me.Label2.TabIndex = 12
        Me.Label2.Text = "ROGITI"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(22, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(64, 16)
        Me.Label1.TabIndex = 13
        Me.Label1.Text = "IMMOBILI"
        '
        'btnEliminaRelazione
        '
        Me.btnEliminaRelazione.Location = New System.Drawing.Point(1061, 551)
        Me.btnEliminaRelazione.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnEliminaRelazione.Name = "btnEliminaRelazione"
        Me.btnEliminaRelazione.Size = New System.Drawing.Size(157, 100)
        Me.btnEliminaRelazione.TabIndex = 10
        Me.btnEliminaRelazione.Text = "Elimina Relazione"
        Me.btnEliminaRelazione.UseVisualStyleBackColor = True
        '
        'btnSalvaRelazione
        '
        Me.btnSalvaRelazione.Location = New System.Drawing.Point(1071, 392)
        Me.btnSalvaRelazione.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnSalvaRelazione.Name = "btnSalvaRelazione"
        Me.btnSalvaRelazione.Size = New System.Drawing.Size(149, 105)
        Me.btnSalvaRelazione.TabIndex = 9
        Me.btnSalvaRelazione.Text = "Salva Relazione"
        Me.btnSalvaRelazione.UseVisualStyleBackColor = True
        '
        'dgvRelazioni
        '
        Me.dgvRelazioni.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvRelazioni.Location = New System.Drawing.Point(1061, 39)
        Me.dgvRelazioni.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvRelazioni.Name = "dgvRelazioni"
        Me.dgvRelazioni.RowHeadersWidth = 51
        Me.dgvRelazioni.RowTemplate.Height = 24
        Me.dgvRelazioni.Size = New System.Drawing.Size(812, 292)
        Me.dgvRelazioni.TabIndex = 8
        '
        'dgvRogiti
        '
        Me.dgvRogiti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvRogiti.Location = New System.Drawing.Point(25, 366)
        Me.dgvRogiti.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvRogiti.Name = "dgvRogiti"
        Me.dgvRogiti.RowHeadersWidth = 51
        Me.dgvRogiti.RowTemplate.Height = 24
        Me.dgvRogiti.Size = New System.Drawing.Size(975, 297)
        Me.dgvRogiti.TabIndex = 6
        '
        'dgvImmobili
        '
        Me.dgvImmobili.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvImmobili.Location = New System.Drawing.Point(25, 34)
        Me.dgvImmobili.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvImmobili.Name = "dgvImmobili"
        Me.dgvImmobili.RowHeadersWidth = 51
        Me.dgvImmobili.RowTemplate.Height = 24
        Me.dgvImmobili.Size = New System.Drawing.Size(975, 297)
        Me.dgvImmobili.TabIndex = 7
        '
        'frmImmobileRogito
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(2435, 1117)
        Me.Controls.Add(Me.btnApriCartella)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnEliminaRelazione)
        Me.Controls.Add(Me.btnSalvaRelazione)
        Me.Controls.Add(Me.dgvRelazioni)
        Me.Controls.Add(Me.dgvRogiti)
        Me.Controls.Add(Me.dgvImmobili)
        Me.Name = "frmImmobileRogito"
        Me.Text = "frmImmobileRogito"
        CType(Me.dgvRelazioni, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvRogiti, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvImmobili, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnApriCartella As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnEliminaRelazione As Button
    Friend WithEvents btnSalvaRelazione As Button
    Friend WithEvents dgvRelazioni As DataGridView
    Friend WithEvents dgvRogiti As DataGridView
    Friend WithEvents dgvImmobili As DataGridView
End Class
