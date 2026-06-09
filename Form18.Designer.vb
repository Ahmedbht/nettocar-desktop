<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form18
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
        Me.ancienID = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.idvoiture = New System.Windows.Forms.TextBox()
        Me.idclient = New System.Windows.Forms.ComboBox()
        Me.immatriculation = New System.Windows.Forms.TextBox()
        Me.marque = New System.Windows.Forms.TextBox()
        Me.couleur = New System.Windows.Forms.TextBox()
        Me.modele = New System.Windows.Forms.TextBox()
        Me.photo = New System.Windows.Forms.PictureBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Button2 = New System.Windows.Forms.Button()
        CType(Me.photo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(71, 57)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(102, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "ID VOITURE"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(71, 106)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(86, 20)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "ID CLIENT"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(71, 159)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(160, 20)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "ID MATRICULATION"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(525, 106)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(80, 20)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "MARQUE"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(525, 162)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(77, 20)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "MODELE"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(525, 60)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(88, 20)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "COULEUR"
        '
        'ancienID
        '
        Me.ancienID.AutoSize = True
        Me.ancienID.Location = New System.Drawing.Point(756, 31)
        Me.ancienID.Name = "ancienID"
        Me.ancienID.Size = New System.Drawing.Size(0, 20)
        Me.ancienID.TabIndex = 6
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(221, 373)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(560, 46)
        Me.Button1.TabIndex = 7
        Me.Button1.Text = "AJOUTER"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'idvoiture
        '
        Me.idvoiture.Location = New System.Drawing.Point(221, 57)
        Me.idvoiture.Name = "idvoiture"
        Me.idvoiture.Size = New System.Drawing.Size(238, 26)
        Me.idvoiture.TabIndex = 8
        '
        'idclient
        '
        Me.idclient.FormattingEnabled = True
        Me.idclient.Location = New System.Drawing.Point(221, 111)
        Me.idclient.Name = "idclient"
        Me.idclient.Size = New System.Drawing.Size(237, 28)
        Me.idclient.TabIndex = 9
        '
        'immatriculation
        '
        Me.immatriculation.Location = New System.Drawing.Point(256, 159)
        Me.immatriculation.Name = "immatriculation"
        Me.immatriculation.Size = New System.Drawing.Size(240, 26)
        Me.immatriculation.TabIndex = 10
        '
        'marque
        '
        Me.marque.Location = New System.Drawing.Point(665, 100)
        Me.marque.Name = "marque"
        Me.marque.Size = New System.Drawing.Size(264, 26)
        Me.marque.TabIndex = 11
        '
        'couleur
        '
        Me.couleur.Location = New System.Drawing.Point(665, 51)
        Me.couleur.Name = "couleur"
        Me.couleur.Size = New System.Drawing.Size(264, 26)
        Me.couleur.TabIndex = 12
        '
        'modele
        '
        Me.modele.Location = New System.Drawing.Point(665, 163)
        Me.modele.Name = "modele"
        Me.modele.Size = New System.Drawing.Size(263, 26)
        Me.modele.TabIndex = 13
        '
        'photo
        '
        Me.photo.Location = New System.Drawing.Point(306, 195)
        Me.photo.Name = "photo"
        Me.photo.Size = New System.Drawing.Size(400, 119)
        Me.photo.TabIndex = 14
        Me.photo.TabStop = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(202, 246)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(72, 20)
        Me.Label7.TabIndex = 15
        Me.Label7.Text = "PHOTO :"
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(393, 320)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(253, 31)
        Me.Button2.TabIndex = 16
        Me.Button2.Text = "Choisir photo"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Form18
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(992, 431)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.photo)
        Me.Controls.Add(Me.modele)
        Me.Controls.Add(Me.couleur)
        Me.Controls.Add(Me.marque)
        Me.Controls.Add(Me.immatriculation)
        Me.Controls.Add(Me.idclient)
        Me.Controls.Add(Me.idvoiture)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.ancienID)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form18"
        Me.Text = "Form18"
        CType(Me.photo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents ancienID As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents idvoiture As System.Windows.Forms.TextBox
    Friend WithEvents idclient As System.Windows.Forms.ComboBox
    Friend WithEvents immatriculation As System.Windows.Forms.TextBox
    Friend WithEvents marque As System.Windows.Forms.TextBox
    Friend WithEvents couleur As System.Windows.Forms.TextBox
    Friend WithEvents modele As System.Windows.Forms.TextBox
    Friend WithEvents photo As System.Windows.Forms.PictureBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Button2 As System.Windows.Forms.Button
End Class
