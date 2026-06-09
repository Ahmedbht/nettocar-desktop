<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form6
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
        Me.adresse = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.salaire = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.prenom = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ancienID = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.nom = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.idEmploye = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.telephone = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.dateNaissance = New System.Windows.Forms.DateTimePicker()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.dateEmbauche = New System.Windows.Forms.DateTimePicker()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.poste = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.photo = New System.Windows.Forms.PictureBox()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.Button2 = New System.Windows.Forms.Button()
        CType(Me.photo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'adresse
        '
        Me.adresse.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.adresse.Location = New System.Drawing.Point(233, 228)
        Me.adresse.Name = "adresse"
        Me.adresse.Size = New System.Drawing.Size(469, 35)
        Me.adresse.TabIndex = 4
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(52, 228)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(88, 20)
        Me.Label4.TabIndex = 34
        Me.Label4.Text = "ADRESSE"
        '
        'salaire
        '
        Me.salaire.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.salaire.Location = New System.Drawing.Point(233, 174)
        Me.salaire.Name = "salaire"
        Me.salaire.Size = New System.Drawing.Size(469, 35)
        Me.salaire.TabIndex = 3
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(52, 184)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(79, 20)
        Me.Label5.TabIndex = 33
        Me.Label5.Text = "SALAIRE"
        '
        'prenom
        '
        Me.prenom.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.prenom.Location = New System.Drawing.Point(233, 127)
        Me.prenom.Name = "prenom"
        Me.prenom.Size = New System.Drawing.Size(469, 35)
        Me.prenom.TabIndex = 2
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(52, 137)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(159, 20)
        Me.Label3.TabIndex = 31
        Me.Label3.Text = "PRENOM EMPLOYE"
        '
        'ancienID
        '
        Me.ancienID.AutoSize = True
        Me.ancienID.Location = New System.Drawing.Point(457, 29)
        Me.ancienID.Name = "ancienID"
        Me.ancienID.Size = New System.Drawing.Size(57, 20)
        Me.ancienID.TabIndex = 29
        Me.ancienID.Text = "Label3"
        Me.ancienID.Visible = False
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(559, 326)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(143, 58)
        Me.Button1.TabIndex = 6
        Me.Button1.Text = "Ajouter"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'nom
        '
        Me.nom.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nom.Location = New System.Drawing.Point(233, 73)
        Me.nom.Name = "nom"
        Me.nom.Size = New System.Drawing.Size(469, 35)
        Me.nom.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(52, 83)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(126, 20)
        Me.Label2.TabIndex = 25
        Me.Label2.Text = "NOM EMPLOYE"
        '
        'idEmploye
        '
        Me.idEmploye.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.idEmploye.Location = New System.Drawing.Point(233, 19)
        Me.idEmploye.Name = "idEmploye"
        Me.idEmploye.Size = New System.Drawing.Size(189, 35)
        Me.idEmploye.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(52, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(118, 20)
        Me.Label1.TabIndex = 23
        Me.Label1.Text = "ID EMPLOYES"
        '
        'telephone
        '
        Me.telephone.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.telephone.Location = New System.Drawing.Point(233, 285)
        Me.telephone.Name = "telephone"
        Me.telephone.Size = New System.Drawing.Size(469, 35)
        Me.telephone.TabIndex = 5
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(52, 285)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(105, 20)
        Me.Label6.TabIndex = 36
        Me.Label6.Text = "TELEPHONE"
        '
        'TextBox1
        '
        Me.TextBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.Location = New System.Drawing.Point(233, 285)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(469, 35)
        Me.TextBox1.TabIndex = 35
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(783, 34)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(176, 20)
        Me.Label7.TabIndex = 37
        Me.Label7.Text = "DATE DE NAISSANCE"
        '
        'dateNaissance
        '
        Me.dateNaissance.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dateNaissance.Location = New System.Drawing.Point(964, 29)
        Me.dateNaissance.Name = "dateNaissance"
        Me.dateNaissance.Size = New System.Drawing.Size(200, 26)
        Me.dateNaissance.TabIndex = 38
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(783, 117)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(163, 20)
        Me.Label8.TabIndex = 39
        Me.Label8.Text = "DATE D'EMBAUCHE"
        '
        'dateEmbauche
        '
        Me.dateEmbauche.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dateEmbauche.Location = New System.Drawing.Point(964, 112)
        Me.dateEmbauche.Name = "dateEmbauche"
        Me.dateEmbauche.Size = New System.Drawing.Size(200, 26)
        Me.dateEmbauche.TabIndex = 40
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(783, 189)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(62, 20)
        Me.Label9.TabIndex = 41
        Me.Label9.Text = "POSTE"
        '
        'poste
        '
        Me.poste.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.poste.Location = New System.Drawing.Point(964, 179)
        Me.poste.Name = "poste"
        Me.poste.Size = New System.Drawing.Size(198, 35)
        Me.poste.TabIndex = 42
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(783, 295)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(64, 20)
        Me.Label10.TabIndex = 43
        Me.Label10.Text = "PHOTO"
        '
        'photo
        '
        Me.photo.Location = New System.Drawing.Point(964, 243)
        Me.photo.Name = "photo"
        Me.photo.Size = New System.Drawing.Size(192, 116)
        Me.photo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.photo.TabIndex = 44
        Me.photo.TabStop = False
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(991, 365)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(141, 53)
        Me.Button2.TabIndex = 45
        Me.Button2.Text = "Ajouter photo"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Form6
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1236, 417)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.photo)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.poste)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.dateEmbauche)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.dateNaissance)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.telephone)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.adresse)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.salaire)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.prenom)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.ancienID)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.nom)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.idEmploye)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form6"
        Me.Text = "Form6"
        CType(Me.photo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents adresse As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents salaire As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents prenom As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents ancienID As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents nom As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents idEmploye As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents telephone As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents dateNaissance As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents dateEmbauche As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents poste As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents photo As System.Windows.Forms.PictureBox
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents Button2 As System.Windows.Forms.Button
End Class
