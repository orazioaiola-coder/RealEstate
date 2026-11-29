<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMenuPrincipale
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMenuPrincipale))
        Me.FlowLayoutPanel1 = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnAnagrafica = New System.Windows.Forms.Button()
        Me.btnImmobili = New System.Windows.Forms.Button()
        Me.btnTributi = New System.Windows.Forms.Button()
        Me.btnLocazioni = New System.Windows.Forms.Button()
        Me.btnUrbanistica = New System.Windows.Forms.Button()
        Me.btnCatasto = New System.Windows.Forms.Button()
        Me.btnAgenda = New System.Windows.Forms.Button()
        Me.btnRogito = New System.Windows.Forms.Button()
        Me.btnPercorso = New System.Windows.Forms.Button()
        Me.btnEsci = New System.Windows.Forms.Button()
        Me.FlowLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'FlowLayoutPanel1
        '
        Me.FlowLayoutPanel1.Controls.Add(Me.btnAnagrafica)
        Me.FlowLayoutPanel1.Controls.Add(Me.btnImmobili)
        Me.FlowLayoutPanel1.Controls.Add(Me.btnTributi)
        Me.FlowLayoutPanel1.Controls.Add(Me.btnLocazioni)
        Me.FlowLayoutPanel1.Controls.Add(Me.btnUrbanistica)
        Me.FlowLayoutPanel1.Controls.Add(Me.btnCatasto)
        Me.FlowLayoutPanel1.Controls.Add(Me.btnRogito)
        Me.FlowLayoutPanel1.Controls.Add(Me.btnAgenda)
        Me.FlowLayoutPanel1.Controls.Add(Me.btnPercorso)
        Me.FlowLayoutPanel1.Controls.Add(Me.btnEsci)
        Me.FlowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.FlowLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.FlowLayoutPanel1.Margin = New System.Windows.Forms.Padding(4)
        Me.FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        Me.FlowLayoutPanel1.Size = New System.Drawing.Size(139, 980)
        Me.FlowLayoutPanel1.TabIndex = 8
        '
        'btnAnagrafica
        '
        Me.btnAnagrafica.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnAnagrafica.Image = Global.DomuSuite.My.Resources.Resources.anagraf_48x48
        Me.btnAnagrafica.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnAnagrafica.Location = New System.Drawing.Point(4, 4)
        Me.btnAnagrafica.Margin = New System.Windows.Forms.Padding(4)
        Me.btnAnagrafica.Name = "btnAnagrafica"
        Me.btnAnagrafica.Size = New System.Drawing.Size(130, 85)
        Me.btnAnagrafica.TabIndex = 0
        Me.btnAnagrafica.Text = "Dossier"
        Me.btnAnagrafica.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnAnagrafica.UseVisualStyleBackColor = False
        '
        'btnImmobili
        '
        Me.btnImmobili.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnImmobili.Image = Global.DomuSuite.My.Resources.Resources.Dossier_48x48
        Me.btnImmobili.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnImmobili.Location = New System.Drawing.Point(3, 95)
        Me.btnImmobili.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnImmobili.Name = "btnImmobili"
        Me.btnImmobili.Size = New System.Drawing.Size(130, 85)
        Me.btnImmobili.TabIndex = 10
        Me.btnImmobili.Text = "Gestione Immobili"
        Me.btnImmobili.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnImmobili.UseVisualStyleBackColor = False
        '
        'btnTributi
        '
        Me.btnTributi.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnTributi.Image = Global.DomuSuite.My.Resources.Resources.Tributi_48x48
        Me.btnTributi.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnTributi.Location = New System.Drawing.Point(4, 186)
        Me.btnTributi.Margin = New System.Windows.Forms.Padding(4)
        Me.btnTributi.Name = "btnTributi"
        Me.btnTributi.Size = New System.Drawing.Size(130, 85)
        Me.btnTributi.TabIndex = 4
        Me.btnTributi.Text = "Tributi"
        Me.btnTributi.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnTributi.UseVisualStyleBackColor = False
        '
        'btnLocazioni
        '
        Me.btnLocazioni.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnLocazioni.Image = Global.DomuSuite.My.Resources.Resources.Affitto_48x48
        Me.btnLocazioni.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnLocazioni.Location = New System.Drawing.Point(4, 279)
        Me.btnLocazioni.Margin = New System.Windows.Forms.Padding(4)
        Me.btnLocazioni.Name = "btnLocazioni"
        Me.btnLocazioni.Size = New System.Drawing.Size(130, 85)
        Me.btnLocazioni.TabIndex = 2
        Me.btnLocazioni.Text = "Locazioni"
        Me.btnLocazioni.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnLocazioni.UseVisualStyleBackColor = False
        '
        'btnUrbanistica
        '
        Me.btnUrbanistica.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnUrbanistica.Image = CType(resources.GetObject("btnUrbanistica.Image"), System.Drawing.Image)
        Me.btnUrbanistica.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnUrbanistica.Location = New System.Drawing.Point(4, 372)
        Me.btnUrbanistica.Margin = New System.Windows.Forms.Padding(4)
        Me.btnUrbanistica.Name = "btnUrbanistica"
        Me.btnUrbanistica.Size = New System.Drawing.Size(130, 85)
        Me.btnUrbanistica.TabIndex = 6
        Me.btnUrbanistica.Text = "Urbanistica"
        Me.btnUrbanistica.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnUrbanistica.UseVisualStyleBackColor = False
        '
        'btnCatasto
        '
        Me.btnCatasto.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnCatasto.Image = Global.DomuSuite.My.Resources.Resources.Catasto_48x48
        Me.btnCatasto.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnCatasto.Location = New System.Drawing.Point(4, 465)
        Me.btnCatasto.Margin = New System.Windows.Forms.Padding(4)
        Me.btnCatasto.Name = "btnCatasto"
        Me.btnCatasto.Size = New System.Drawing.Size(130, 85)
        Me.btnCatasto.TabIndex = 1
        Me.btnCatasto.Text = "Catasto"
        Me.btnCatasto.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnCatasto.UseVisualStyleBackColor = False
        '
        'btnAgenda
        '
        Me.btnAgenda.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnAgenda.Image = Global.DomuSuite.My.Resources.Resources.Agenda_48x48
        Me.btnAgenda.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnAgenda.Location = New System.Drawing.Point(4, 649)
        Me.btnAgenda.Margin = New System.Windows.Forms.Padding(4)
        Me.btnAgenda.Name = "btnAgenda"
        Me.btnAgenda.Size = New System.Drawing.Size(130, 85)
        Me.btnAgenda.TabIndex = 5
        Me.btnAgenda.Text = "Agenda"
        Me.btnAgenda.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnAgenda.UseVisualStyleBackColor = False
        '
        'btnRogito
        '
        Me.btnRogito.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnRogito.Image = Global.DomuSuite.My.Resources.Resources.Rogito_48x48
        Me.btnRogito.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnRogito.Location = New System.Drawing.Point(3, 557)
        Me.btnRogito.Name = "btnRogito"
        Me.btnRogito.Size = New System.Drawing.Size(130, 85)
        Me.btnRogito.TabIndex = 12
        Me.btnRogito.Text = "Rogito"
        Me.btnRogito.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnRogito.UseVisualStyleBackColor = False
        '
        'btnPercorso
        '
        Me.btnPercorso.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnPercorso.Image = Global.DomuSuite.My.Resources.Resources.Cartel_48x48
        Me.btnPercorso.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnPercorso.Location = New System.Drawing.Point(3, 741)
        Me.btnPercorso.Name = "btnPercorso"
        Me.btnPercorso.Size = New System.Drawing.Size(130, 83)
        Me.btnPercorso.TabIndex = 11
        Me.btnPercorso.Text = "Percorsi"
        Me.btnPercorso.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnPercorso.UseVisualStyleBackColor = False
        '
        'btnEsci
        '
        Me.btnEsci.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnEsci.Image = Global.DomuSuite.My.Resources.Resources.Log_Out_48x48
        Me.btnEsci.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnEsci.Location = New System.Drawing.Point(4, 831)
        Me.btnEsci.Margin = New System.Windows.Forms.Padding(4)
        Me.btnEsci.Name = "btnEsci"
        Me.btnEsci.Size = New System.Drawing.Size(130, 85)
        Me.btnEsci.TabIndex = 3
        Me.btnEsci.Text = "Esci"
        Me.btnEsci.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnEsci.UseVisualStyleBackColor = False
        '
        'frmMenuPrincipale
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1924, 980)
        Me.Controls.Add(Me.FlowLayoutPanel1)
        Me.IsMdiContainer = True
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "frmMenuPrincipale"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "DomuSuite"
        Me.FlowLayoutPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnAnagrafica As Button
    Friend WithEvents btnCatasto As Button
    Friend WithEvents btnLocazioni As Button
    Friend WithEvents btnEsci As Button
    Friend WithEvents btnTributi As Button
    Friend WithEvents btnAgenda As Button
    Friend WithEvents btnUrbanistica As Button
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents btnImmobili As Button
    Friend WithEvents btnPercorso As Button
    Friend WithEvents btnRogito As Button
End Class
