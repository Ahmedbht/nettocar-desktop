<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form20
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.ancienID = New System.Windows.Forms.Label()
        Me.idvente = New System.Windows.Forms.TextBox()
        Me.idclient = New System.Windows.Forms.ComboBox()
        Me.idvoiture = New System.Windows.Forms.ComboBox()
        Me.idservice = New System.Windows.Forms.ComboBox()
        Me.idemploye = New System.Windows.Forms.ComboBox()
        Me.idagence = New System.Windows.Forms.ComboBox()
        Me.datevente = New System.Windows.Forms.TextBox()
        Me.montant = New System.Windows.Forms.TextBox()
        Me.remise = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(63, 57)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(69, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "ID vente"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(63, 112)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(67, 20)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "ID client"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(63, 163)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(77, 20)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "ID voiture"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(63, 212)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(79, 20)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "ID service"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(63, 262)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(89, 20)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "ID employe"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(63, 326)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(83, 20)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "ID agence"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(499, 57)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(87, 20)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "Date vente"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(499, 112)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(68, 20)
        Me.Label8.TabIndex = 7
        Me.Label8.Text = "Montant"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(499, 163)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(63, 20)
        Me.Label9.TabIndex = 8
        Me.Label9.Text = "Remise"
        '
        'ancienID
        '
        Me.ancienID.AutoSize = True
        Me.ancienID.Location = New System.Drawing.Point(499, 212)
        Me.ancienID.Name = "ancienID"
        Me.ancienID.Size = New System.Drawing.Size(0, 20)
        Me.ancienID.TabIndex = 9
        '
        'idvente
        '
        Me.idvente.Location = New System.Drawing.Point(150, 57)
        Me.idvente.Name = "idvente"
        Me.idvente.Size = New System.Drawing.Size(184, 26)
        Me.idvente.TabIndex = 10
        '
        'idclient
        '
        Me.idclient.FormattingEnabled = True
        Me.idclient.Location = New System.Drawing.Point(150, 112)
        Me.idclient.Name = "idclient"
        Me.idclient.Size = New System.Drawing.Size(251, 28)
        Me.idclient.TabIndex = 11
        '
        'idvoiture
        '
        Me.idvoiture.FormattingEnabled = True
        Me.idvoiture.Location = New System.Drawing.Point(150, 163)
        Me.idvoiture.Name = "idvoiture"
        Me.idvoiture.Size = New System.Drawing.Size(251, 28)
        Me.idvoiture.TabIndex = 12
        '
        'idservice
        '
        Me.idservice.FormattingEnabled = True
        Me.idservice.Location = New System.Drawing.Point(150, 209)
        Me.idservice.Name = "idservice"
        Me.idservice.Size = New System.Drawing.Size(251, 28)
        Me.idservice.TabIndex = 13
        '
        'idemploye
        '
        Me.idemploye.FormattingEnabled = True
        Me.idemploye.Location = New System.Drawing.Point(150, 259)
        Me.idemploye.Name = "idemploye"
        Me.idemploye.Size = New System.Drawing.Size(251, 28)
        Me.idemploye.TabIndex = 14
        '
        'idagence
        '
        Me.idagence.FormattingEnabled = True
        Me.idagence.Location = New System.Drawing.Point(150, 326)
        Me.idagence.Name = "idagence"
        Me.idagence.Size = New System.Drawing.Size(251, 28)
        Me.idagence.TabIndex = 15
        '
        'datevente
        '
        Me.datevente.Location = New System.Drawing.Point(591, 57)
        Me.datevente.Name = "datevente"
        Me.datevente.Size = New System.Drawing.Size(254, 26)
        Me.datevente.TabIndex = 16
        '
        'montant
        '
        Me.montant.Location = New System.Drawing.Point(591, 112)
        Me.montant.Name = "montant"
        Me.montant.Size = New System.Drawing.Size(254, 26)
        Me.montant.TabIndex = 17
        '
        'remise
        '
        Me.remise.Location = New System.Drawing.Point(591, 165)
        Me.remise.Name = "remise"
        Me.remise.Size = New System.Drawing.Size(254, 26)
        Me.remise.TabIndex = 18
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(503, 323)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(299, 58)
        Me.Button1.TabIndex = 19
        Me.Button1.Text = "Ajouter"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Form20
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(874, 432)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.remise)
        Me.Controls.Add(Me.montant)
        Me.Controls.Add(Me.datevente)
        Me.Controls.Add(Me.idagence)
        Me.Controls.Add(Me.idemploye)
        Me.Controls.Add(Me.idservice)
        Me.Controls.Add(Me.idvoiture)
        Me.Controls.Add(Me.idclient)
        Me.Controls.Add(Me.idvente)
        Me.Controls.Add(Me.ancienID)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form20"
        Me.Text = "Form20"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents ancienID As System.Windows.Forms.Label
    Friend WithEvents idvente As System.Windows.Forms.TextBox
    Friend WithEvents idclient As System.Windows.Forms.ComboBox
    Friend WithEvents idvoiture As System.Windows.Forms.ComboBox
    Friend WithEvents idservice As System.Windows.Forms.ComboBox
    Friend WithEvents idemploye As System.Windows.Forms.ComboBox
    Friend WithEvents idagence As System.Windows.Forms.ComboBox
    Friend WithEvents datevente As System.Windows.Forms.TextBox
    Friend WithEvents montant As System.Windows.Forms.TextBox
    Friend WithEvents remise As System.Windows.Forms.TextBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
End Class
