<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form14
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
        Me.ancienID = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.adresse = New System.Windows.Forms.TextBox()
        Me.ville = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.email = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.telephone = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.nomclient = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.idclient = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.dateinscription = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'ancienID
        '
        Me.ancienID.AutoSize = True
        Me.ancienID.Location = New System.Drawing.Point(553, 10)
        Me.ancienID.Name = "ancienID"
        Me.ancienID.Size = New System.Drawing.Size(66, 20)
        Me.ancienID.TabIndex = 82
        Me.ancienID.Text = "Label12"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(251, 489)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(219, 46)
        Me.Button1.TabIndex = 81
        Me.Button1.Text = "Ajouter"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'adresse
        '
        Me.adresse.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.adresse.Location = New System.Drawing.Point(251, 286)
        Me.adresse.Name = "adresse"
        Me.adresse.Size = New System.Drawing.Size(469, 35)
        Me.adresse.TabIndex = 72
        '
        'ville
        '
        Me.ville.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ville.Location = New System.Drawing.Point(251, 353)
        Me.ville.Name = "ville"
        Me.ville.Size = New System.Drawing.Size(469, 35)
        Me.ville.TabIndex = 71
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(57, 353)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(54, 20)
        Me.Label6.TabIndex = 66
        Me.Label6.Text = "VILLE"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(46, 296)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(88, 20)
        Me.Label5.TabIndex = 65
        Me.Label5.Text = "ADRESSE"
        '
        'email
        '
        Me.email.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.email.Location = New System.Drawing.Point(251, 226)
        Me.email.Name = "email"
        Me.email.Size = New System.Drawing.Size(469, 35)
        Me.email.TabIndex = 61
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(57, 236)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(58, 20)
        Me.Label4.TabIndex = 64
        Me.Label4.Text = "EMAIL"
        '
        'telephone
        '
        Me.telephone.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.telephone.Location = New System.Drawing.Point(251, 169)
        Me.telephone.Name = "telephone"
        Me.telephone.Size = New System.Drawing.Size(469, 35)
        Me.telephone.TabIndex = 60
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(46, 179)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(105, 20)
        Me.Label3.TabIndex = 63
        Me.Label3.Text = "TELEPHONE"
        '
        'nomclient
        '
        Me.nomclient.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nomclient.Location = New System.Drawing.Point(251, 109)
        Me.nomclient.Name = "nomclient"
        Me.nomclient.Size = New System.Drawing.Size(469, 35)
        Me.nomclient.TabIndex = 59
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(44, 119)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(154, 20)
        Me.Label2.TabIndex = 62
        Me.Label2.Text = "NOM RET PRENOM"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(46, 68)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(86, 20)
        Me.Label1.TabIndex = 83
        Me.Label1.Text = "ID CLIENT"
        '
        'idclient
        '
        Me.idclient.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.idclient.Location = New System.Drawing.Point(251, 58)
        Me.idclient.Name = "idclient"
        Me.idclient.Size = New System.Drawing.Size(469, 35)
        Me.idclient.TabIndex = 84
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(46, 424)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(158, 20)
        Me.Label7.TabIndex = 85
        Me.Label7.Text = "DATE INSCRIPTION"
        '
        'dateinscription
        '
        Me.dateinscription.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dateinscription.Location = New System.Drawing.Point(251, 424)
        Me.dateinscription.Name = "dateinscription"
        Me.dateinscription.Size = New System.Drawing.Size(469, 35)
        Me.dateinscription.TabIndex = 86
        '
        'Form14
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(753, 575)
        Me.Controls.Add(Me.dateinscription)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.idclient)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ancienID)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.adresse)
        Me.Controls.Add(Me.ville)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.email)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.telephone)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.nomclient)
        Me.Controls.Add(Me.Label2)
        Me.Name = "Form14"
        Me.Text = "Form14"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ancienID As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents adresse As System.Windows.Forms.TextBox
    Friend WithEvents ville As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents email As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents telephone As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents nomclient As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents idclient As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents dateinscription As System.Windows.Forms.TextBox
End Class
