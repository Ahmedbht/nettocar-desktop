<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form24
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
        Me.ancienID = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.idabonnement = New System.Windows.Forms.TextBox()
        Me.idclient = New System.Windows.Forms.ComboBox()
        Me.typeabonnement = New System.Windows.Forms.ComboBox()
        Me.prix = New System.Windows.Forms.TextBox()
        Me.nblavages = New System.Windows.Forms.TextBox()
        Me.datedebutt = New System.Windows.Forms.TextBox()
        Me.datefin = New System.Windows.Forms.TextBox()
        Me.statut = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(64, 47)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(113, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "ID mouvement"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(64, 102)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(67, 20)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "ID client"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(64, 153)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(137, 20)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Type abonnement"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(64, 209)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(34, 20)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Prix"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(64, 263)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(123, 20)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Nombre lavages"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(519, 47)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(89, 20)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Date debut"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(519, 102)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(65, 20)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "Date fin"
        '
        'ancienID
        '
        Me.ancienID.AutoSize = True
        Me.ancienID.Location = New System.Drawing.Point(832, 47)
        Me.ancienID.Name = "ancienID"
        Me.ancienID.Size = New System.Drawing.Size(0, 20)
        Me.ancienID.TabIndex = 7
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(519, 172)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(53, 20)
        Me.Label9.TabIndex = 8
        Me.Label9.Text = "Statut"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(347, 333)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(273, 52)
        Me.Button1.TabIndex = 9
        Me.Button1.Text = "Ajouter"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'idabonnement
        '
        Me.idabonnement.Location = New System.Drawing.Point(215, 47)
        Me.idabonnement.Name = "idabonnement"
        Me.idabonnement.Size = New System.Drawing.Size(250, 26)
        Me.idabonnement.TabIndex = 10
        '
        'idclient
        '
        Me.idclient.FormattingEnabled = True
        Me.idclient.Location = New System.Drawing.Point(215, 102)
        Me.idclient.Name = "idclient"
        Me.idclient.Size = New System.Drawing.Size(250, 28)
        Me.idclient.TabIndex = 11
        '
        'typeabonnement
        '
        Me.typeabonnement.FormattingEnabled = True
        Me.typeabonnement.Location = New System.Drawing.Point(215, 153)
        Me.typeabonnement.Name = "typeabonnement"
        Me.typeabonnement.Size = New System.Drawing.Size(250, 28)
        Me.typeabonnement.TabIndex = 12
        '
        'prix
        '
        Me.prix.Location = New System.Drawing.Point(215, 209)
        Me.prix.Name = "prix"
        Me.prix.Size = New System.Drawing.Size(250, 26)
        Me.prix.TabIndex = 13
        '
        'nblavages
        '
        Me.nblavages.Location = New System.Drawing.Point(215, 263)
        Me.nblavages.Name = "nblavages"
        Me.nblavages.Size = New System.Drawing.Size(250, 26)
        Me.nblavages.TabIndex = 14
        '
        'datedebutt
        '
        Me.datedebutt.Location = New System.Drawing.Point(640, 44)
        Me.datedebutt.Name = "datedebutt"
        Me.datedebutt.Size = New System.Drawing.Size(267, 26)
        Me.datedebutt.TabIndex = 15
        '
        'datefin
        '
        Me.datefin.Location = New System.Drawing.Point(640, 104)
        Me.datefin.Name = "datefin"
        Me.datefin.Size = New System.Drawing.Size(267, 26)
        Me.datefin.TabIndex = 16
        '
        'statut
        '
        Me.statut.FormattingEnabled = True
        Me.statut.Location = New System.Drawing.Point(640, 164)
        Me.statut.Name = "statut"
        Me.statut.Size = New System.Drawing.Size(267, 28)
        Me.statut.TabIndex = 17
        '
        'Form24
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(981, 408)
        Me.Controls.Add(Me.statut)
        Me.Controls.Add(Me.datefin)
        Me.Controls.Add(Me.datedebutt)
        Me.Controls.Add(Me.nblavages)
        Me.Controls.Add(Me.prix)
        Me.Controls.Add(Me.typeabonnement)
        Me.Controls.Add(Me.idclient)
        Me.Controls.Add(Me.idabonnement)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.ancienID)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form24"
        Me.Text = "Form24"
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
    Friend WithEvents ancienID As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents idabonnement As System.Windows.Forms.TextBox
    Friend WithEvents idclient As System.Windows.Forms.ComboBox
    Friend WithEvents typeabonnement As System.Windows.Forms.ComboBox
    Friend WithEvents prix As System.Windows.Forms.TextBox
    Friend WithEvents nblavages As System.Windows.Forms.TextBox
    Friend WithEvents datedebutt As System.Windows.Forms.TextBox
    Friend WithEvents datefin As System.Windows.Forms.TextBox
    Friend WithEvents statut As System.Windows.Forms.ComboBox
End Class
