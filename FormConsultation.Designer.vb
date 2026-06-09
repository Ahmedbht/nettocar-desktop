<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormConsultation
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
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

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblTotalVentes = New System.Windows.Forms.Label()
        Me.lblTotalCA = New System.Windows.Forms.Label()
        Me.lblTotalClients = New System.Windows.Forms.Label()
        Me.lblTotalInterventions = New System.Windows.Forms.Label()
        Me.btnVentes = New System.Windows.Forms.Button()
        Me.btnInterventions = New System.Windows.Forms.Button()
        Me.btnChiffre = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTotalVentes
        '
        Me.lblTotalVentes.AutoSize = True
        Me.lblTotalVentes.Location = New System.Drawing.Point(100, 75)
        Me.lblTotalVentes.Name = "lblTotalVentes"
        Me.lblTotalVentes.Size = New System.Drawing.Size(57, 20)
        Me.lblTotalVentes.TabIndex = 0
        Me.lblTotalVentes.Text = "Label1"
        '
        'lblTotalCA
        '
        Me.lblTotalCA.AutoSize = True
        Me.lblTotalCA.Location = New System.Drawing.Point(255, 75)
        Me.lblTotalCA.Name = "lblTotalCA"
        Me.lblTotalCA.Size = New System.Drawing.Size(57, 20)
        Me.lblTotalCA.TabIndex = 1
        Me.lblTotalCA.Text = "Label1"
        '
        'lblTotalClients
        '
        Me.lblTotalClients.AutoSize = True
        Me.lblTotalClients.Location = New System.Drawing.Point(420, 75)
        Me.lblTotalClients.Name = "lblTotalClients"
        Me.lblTotalClients.Size = New System.Drawing.Size(57, 20)
        Me.lblTotalClients.TabIndex = 2
        Me.lblTotalClients.Text = "Label1"
        '
        'lblTotalInterventions
        '
        Me.lblTotalInterventions.AutoSize = True
        Me.lblTotalInterventions.Location = New System.Drawing.Point(583, 75)
        Me.lblTotalInterventions.Name = "lblTotalInterventions"
        Me.lblTotalInterventions.Size = New System.Drawing.Size(57, 20)
        Me.lblTotalInterventions.TabIndex = 3
        Me.lblTotalInterventions.Text = "Label1"
        '
        'btnVentes
        '
        Me.btnVentes.Location = New System.Drawing.Point(68, 171)
        Me.btnVentes.Name = "btnVentes"
        Me.btnVentes.Size = New System.Drawing.Size(178, 38)
        Me.btnVentes.TabIndex = 4
        Me.btnVentes.Text = "Ventes par client"
        Me.btnVentes.UseVisualStyleBackColor = True
        '
        'btnInterventions
        '
        Me.btnInterventions.Location = New System.Drawing.Point(274, 171)
        Me.btnInterventions.Name = "btnInterventions"
        Me.btnInterventions.Size = New System.Drawing.Size(203, 38)
        Me.btnInterventions.TabIndex = 5
        Me.btnInterventions.Text = "Interventions par statut"
        Me.btnInterventions.UseVisualStyleBackColor = True
        '
        'btnChiffre
        '
        Me.btnChiffre.Location = New System.Drawing.Point(508, 171)
        Me.btnChiffre.Name = "btnChiffre"
        Me.btnChiffre.Size = New System.Drawing.Size(212, 38)
        Me.btnChiffre.TabIndex = 6
        Me.btnChiffre.Text = "Chiffre d'affaires"
        Me.btnChiffre.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(68, 242)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowTemplate.Height = 28
        Me.DataGridView1.Size = New System.Drawing.Size(652, 150)
        Me.DataGridView1.TabIndex = 7
        '
        'FormConsultation
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(843, 406)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.btnChiffre)
        Me.Controls.Add(Me.btnInterventions)
        Me.Controls.Add(Me.btnVentes)
        Me.Controls.Add(Me.lblTotalInterventions)
        Me.Controls.Add(Me.lblTotalClients)
        Me.Controls.Add(Me.lblTotalCA)
        Me.Controls.Add(Me.lblTotalVentes)
        Me.Name = "FormConsultation"
        Me.Text = "FormConsultation"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTotalVentes As System.Windows.Forms.Label
    Friend WithEvents lblTotalCA As System.Windows.Forms.Label
    Friend WithEvents lblTotalClients As System.Windows.Forms.Label
    Friend WithEvents lblTotalInterventions As System.Windows.Forms.Label
    Friend WithEvents btnVentes As System.Windows.Forms.Button
    Friend WithEvents btnInterventions As System.Windows.Forms.Button
    Friend WithEvents btnChiffre As System.Windows.Forms.Button
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
End Class
