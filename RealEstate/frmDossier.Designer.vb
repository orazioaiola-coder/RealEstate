<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmDossier
    Inherits System.Windows.Forms.Form

    'Form esegue l'override del metodo Dispose per pulire l'elenco dei componenti.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgvLocazione = New System.Windows.Forms.DataGridView()
        Me.dgvTributo = New System.Windows.Forms.DataGridView()
        Me.dgvCatasto = New System.Windows.Forms.DataGridView()
        Me.dgvUrbanistica = New System.Windows.Forms.DataGridView()
        Me.dgvDati = New System.Windows.Forms.DataGridView()
        Me.dgvRogiti = New System.Windows.Forms.DataGridView()
        Me.Label6 = New System.Windows.Forms.Label()
        CType(Me.dgvLocazione, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvTributo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvCatasto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvUrbanistica, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvDati, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvRogiti, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(16, 420)
        Me.Label4.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(69, 22)
        Me.Label4.TabIndex = 17
        Me.Label4.Text = "Catasto"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(1161, 16)
        Me.Label5.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(83, 22)
        Me.Label5.TabIndex = 18
        Me.Label5.Text = "Locazioni"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(1161, 420)
        Me.Label3.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(58, 22)
        Me.Label3.TabIndex = 19
        Me.Label3.Text = "Tributi"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(16, 655)
        Me.Label2.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(117, 22)
        Me.Label2.TabIndex = 20
        Me.Label2.Text = "Autorizzazioni"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(16, 17)
        Me.Label1.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(93, 22)
        Me.Label1.TabIndex = 21
        Me.Label1.Text = "IMMOBILE"
        '
        'dgvLocazione
        '
        Me.dgvLocazione.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLocazione.Location = New System.Drawing.Point(1164, 41)
        Me.dgvLocazione.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.dgvLocazione.Name = "dgvLocazione"
        Me.dgvLocazione.RowHeadersWidth = 51
        Me.dgvLocazione.Size = New System.Drawing.Size(1105, 349)
        Me.dgvLocazione.TabIndex = 12
        '
        'dgvTributo
        '
        Me.dgvTributo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTributo.Location = New System.Drawing.Point(1164, 445)
        Me.dgvTributo.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.dgvTributo.Name = "dgvTributo"
        Me.dgvTributo.RowHeadersWidth = 51
        Me.dgvTributo.Size = New System.Drawing.Size(1105, 685)
        Me.dgvTributo.TabIndex = 13
        '
        'dgvCatasto
        '
        Me.dgvCatasto.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvCatasto.Location = New System.Drawing.Point(16, 445)
        Me.dgvCatasto.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.dgvCatasto.Name = "dgvCatasto"
        Me.dgvCatasto.RowHeadersWidth = 51
        Me.dgvCatasto.Size = New System.Drawing.Size(1105, 181)
        Me.dgvCatasto.TabIndex = 14
        '
        'dgvUrbanistica
        '
        Me.dgvUrbanistica.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvUrbanistica.Location = New System.Drawing.Point(16, 681)
        Me.dgvUrbanistica.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.dgvUrbanistica.Name = "dgvUrbanistica"
        Me.dgvUrbanistica.RowHeadersWidth = 51
        Me.dgvUrbanistica.Size = New System.Drawing.Size(1105, 200)
        Me.dgvUrbanistica.TabIndex = 15
        '
        'dgvDati
        '
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvDati.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvDati.BackgroundColor = System.Drawing.SystemColors.ActiveCaption
        Me.dgvDati.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dgvDati.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDati.GridColor = System.Drawing.SystemColors.ActiveCaption
        Me.dgvDati.Location = New System.Drawing.Point(16, 41)
        Me.dgvDati.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.dgvDati.Name = "dgvDati"
        Me.dgvDati.RowHeadersWidth = 51
        Me.dgvDati.Size = New System.Drawing.Size(1105, 349)
        Me.dgvDati.TabIndex = 16
        '
        'dgvRogiti
        '
        Me.dgvRogiti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvRogiti.Location = New System.Drawing.Point(16, 930)
        Me.dgvRogiti.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.dgvRogiti.Name = "dgvRogiti"
        Me.dgvRogiti.RowHeadersWidth = 51
        Me.dgvRogiti.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvRogiti.Size = New System.Drawing.Size(1105, 200)
        Me.dgvRogiti.TabIndex = 15
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label6.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(16, 904)
        Me.Label6.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(54, 22)
        Me.Label6.TabIndex = 20
        Me.Label6.Text = "Rogiti"
        '
        'frmDossier
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(2284, 1055)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dgvLocazione)
        Me.Controls.Add(Me.dgvTributo)
        Me.Controls.Add(Me.dgvCatasto)
        Me.Controls.Add(Me.dgvRogiti)
        Me.Controls.Add(Me.dgvUrbanistica)
        Me.Controls.Add(Me.dgvDati)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.Name = "frmDossier"
        Me.Text = "Dossier Immobiliare"
        CType(Me.dgvLocazione, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvTributo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvCatasto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvUrbanistica, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvDati, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvRogiti, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvLocazione As DataGridView
    Friend WithEvents dgvTributo As DataGridView
    Friend WithEvents dgvCatasto As DataGridView
    Friend WithEvents dgvUrbanistica As DataGridView
    Friend WithEvents dgvDati As DataGridView
    Friend WithEvents dgvRogiti As DataGridView
    Friend WithEvents Label6 As Label
End Class
