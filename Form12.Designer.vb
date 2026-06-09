<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form12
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
        Me.interlocuteur = New System.Windows.Forms.TextBox()
        Me.email = New System.Windows.Forms.TextBox()
        Me.telephone = New System.Windows.Forms.TextBox()
        Me.ville = New System.Windows.Forms.TextBox()
        Me.pays = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.adresse = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.raison_sociale = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.prenom = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.nom = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.idfournisseur = New System.Windows.Forms.TextBox()
        Me.tel_interlocuteur = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.ancienID = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'interlocuteur
        '
        Me.interlocuteur.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.interlocuteur.Location = New System.Drawing.Point(241, 560)
        Me.interlocuteur.Name = "interlocuteur"
        Me.interlocuteur.Size = New System.Drawing.Size(469, 35)
        Me.interlocuteur.TabIndex = 51
        '
        'email
        '
        Me.email.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.email.Location = New System.Drawing.Point(241, 497)
        Me.email.Name = "email"
        Me.email.Size = New System.Drawing.Size(469, 35)
        Me.email.TabIndex = 50
        '
        'telephone
        '
        Me.telephone.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.telephone.Location = New System.Drawing.Point(241, 439)
        Me.telephone.Name = "telephone"
        Me.telephone.Size = New System.Drawing.Size(469, 35)
        Me.telephone.TabIndex = 49
        '
        'ville
        '
        Me.ville.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ville.Location = New System.Drawing.Point(241, 333)
        Me.ville.Name = "ville"
        Me.ville.Size = New System.Drawing.Size(469, 35)
        Me.ville.TabIndex = 48
        '
        'pays
        '
        Me.pays.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pays.Location = New System.Drawing.Point(241, 382)
        Me.pays.Name = "pays"
        Me.pays.Size = New System.Drawing.Size(469, 35)
        Me.pays.TabIndex = 47
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(36, 623)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(123, 20)
        Me.Label11.TabIndex = 46
        Me.Label11.Text = "tel_interlocuteur"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(34, 570)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(97, 20)
        Me.Label10.TabIndex = 45
        Me.Label10.Text = "interlocuteur"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(36, 512)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(58, 20)
        Me.Label9.TabIndex = 44
        Me.Label9.Text = "EMAIL"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(34, 449)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(105, 20)
        Me.Label8.TabIndex = 43
        Me.Label8.Text = "TELEPHONE"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(36, 382)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(52, 20)
        Me.Label7.TabIndex = 42
        Me.Label7.Text = "PAYS"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(34, 335)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(54, 20)
        Me.Label6.TabIndex = 41
        Me.Label6.Text = "VILLE"
        '
        'adresse
        '
        Me.adresse.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.adresse.Location = New System.Drawing.Point(241, 275)
        Me.adresse.Name = "adresse"
        Me.adresse.Size = New System.Drawing.Size(469, 35)
        Me.adresse.TabIndex = 37
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(34, 285)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(88, 20)
        Me.Label4.TabIndex = 40
        Me.Label4.Text = "ADRESSE"
        '
        'raison_sociale
        '
        Me.raison_sociale.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.raison_sociale.Location = New System.Drawing.Point(241, 221)
        Me.raison_sociale.Name = "raison_sociale"
        Me.raison_sociale.Size = New System.Drawing.Size(469, 35)
        Me.raison_sociale.TabIndex = 36
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(34, 231)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(145, 20)
        Me.Label5.TabIndex = 39
        Me.Label5.Text = "RAISON SOCIALE"
        '
        'prenom
        '
        Me.prenom.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.prenom.Location = New System.Drawing.Point(241, 174)
        Me.prenom.Name = "prenom"
        Me.prenom.Size = New System.Drawing.Size(469, 35)
        Me.prenom.TabIndex = 35
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(25, 174)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(201, 20)
        Me.Label3.TabIndex = 38
        Me.Label3.Text = "PRENOM FOURNISSEUR"
        '
        'nom
        '
        Me.nom.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nom.Location = New System.Drawing.Point(241, 133)
        Me.nom.Name = "nom"
        Me.nom.Size = New System.Drawing.Size(469, 35)
        Me.nom.TabIndex = 52
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(25, 133)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(168, 20)
        Me.Label1.TabIndex = 53
        Me.Label1.Text = "NOM FOURNISSEUR"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(30, 86)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(149, 20)
        Me.Label2.TabIndex = 54
        Me.Label2.Text = "ID FOURNISSEUR"
        '
        'idfournisseur
        '
        Me.idfournisseur.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.idfournisseur.Location = New System.Drawing.Point(241, 86)
        Me.idfournisseur.Name = "idfournisseur"
        Me.idfournisseur.Size = New System.Drawing.Size(469, 35)
        Me.idfournisseur.TabIndex = 55
        '
        'tel_interlocuteur
        '
        Me.tel_interlocuteur.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tel_interlocuteur.Location = New System.Drawing.Point(241, 613)
        Me.tel_interlocuteur.Name = "tel_interlocuteur"
        Me.tel_interlocuteur.Size = New System.Drawing.Size(469, 35)
        Me.tel_interlocuteur.TabIndex = 56
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(241, 665)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(219, 46)
        Me.Button1.TabIndex = 57
        Me.Button1.Text = "Ajouter"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'ancienID
        '
        Me.ancienID.AutoSize = True
        Me.ancienID.Location = New System.Drawing.Point(590, 46)
        Me.ancienID.Name = "ancienID"
        Me.ancienID.Size = New System.Drawing.Size(66, 20)
        Me.ancienID.TabIndex = 58
        Me.ancienID.Text = "Label12"
        '
        'Form12
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(740, 710)
        Me.Controls.Add(Me.ancienID)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.tel_interlocuteur)
        Me.Controls.Add(Me.idfournisseur)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.nom)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.interlocuteur)
        Me.Controls.Add(Me.email)
        Me.Controls.Add(Me.telephone)
        Me.Controls.Add(Me.ville)
        Me.Controls.Add(Me.pays)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.adresse)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.raison_sociale)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.prenom)
        Me.Controls.Add(Me.Label3)
        Me.Name = "Form12"
        Me.Text = "Form12"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents interlocuteur As System.Windows.Forms.TextBox
    Friend WithEvents email As System.Windows.Forms.TextBox
    Friend WithEvents telephone As System.Windows.Forms.TextBox
    Friend WithEvents ville As System.Windows.Forms.TextBox
    Friend WithEvents pays As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents adresse As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents raison_sociale As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents prenom As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents nom As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents idfournisseur As System.Windows.Forms.TextBox
    Friend WithEvents tel_interlocuteur As System.Windows.Forms.TextBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents ancienID As System.Windows.Forms.Label
End Class
