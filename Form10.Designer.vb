<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form10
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
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ancienID = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.idmouvement = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.quantite = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.typemouvement = New System.Windows.Forms.ComboBox()
        Me.seuilalerte = New System.Windows.Forms.TextBox()
        Me.label6 = New System.Windows.Forms.Label()
        Me.motif = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.datemouvement = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.idproduit = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(75, 201)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(89, 20)
        Me.Label3.TabIndex = 33
        Me.Label3.Text = "QUANTITE"
        '
        'ancienID
        '
        Me.ancienID.AutoSize = True
        Me.ancienID.Location = New System.Drawing.Point(463, 33)
        Me.ancienID.Name = "ancienID"
        Me.ancienID.Size = New System.Drawing.Size(57, 20)
        Me.ancienID.TabIndex = 31
        Me.ancienID.Text = "Label3"
        Me.ancienID.Visible = False
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(275, 411)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(143, 58)
        Me.Button1.TabIndex = 34
        Me.Button1.Text = "Ajouter"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(71, 157)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(157, 20)
        Me.Label2.TabIndex = 27
        Me.Label2.Text = "TYPE MOUVEMENT"
        '
        'idmouvement
        '
        Me.idmouvement.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.idmouvement.Location = New System.Drawing.Point(241, 62)
        Me.idmouvement.Name = "idmouvement"
        Me.idmouvement.ReadOnly = True
        Me.idmouvement.Size = New System.Drawing.Size(189, 35)
        Me.idmouvement.TabIndex = 26
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(79, 72)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(133, 20)
        Me.Label1.TabIndex = 25
        Me.Label1.Text = "ID MOUVEMENT"
        '
        'quantite
        '
        Me.quantite.Location = New System.Drawing.Point(239, 198)
        Me.quantite.Name = "quantite"
        Me.quantite.Size = New System.Drawing.Size(446, 26)
        Me.quantite.TabIndex = 40
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(79, 109)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(102, 20)
        Me.Label7.TabIndex = 41
        Me.Label7.Text = "ID PRODUIT"
        '
        'typemouvement
        '
        Me.typemouvement.FormattingEnabled = True
        Me.typemouvement.Items.AddRange(New Object() {"Entree", "Sortie"})
        Me.typemouvement.Location = New System.Drawing.Point(239, 154)
        Me.typemouvement.Name = "typemouvement"
        Me.typemouvement.Size = New System.Drawing.Size(446, 28)
        Me.typemouvement.TabIndex = 39
        '
        'seuilalerte
        '
        Me.seuilalerte.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.seuilalerte.Location = New System.Drawing.Point(239, 356)
        Me.seuilalerte.Name = "seuilalerte"
        Me.seuilalerte.Size = New System.Drawing.Size(469, 35)
        Me.seuilalerte.TabIndex = 37
        '
        'label6
        '
        Me.label6.AutoSize = True
        Me.label6.Location = New System.Drawing.Point(71, 356)
        Me.label6.Name = "label6"
        Me.label6.Size = New System.Drawing.Size(124, 20)
        Me.label6.TabIndex = 38
        Me.label6.Text = "SEUIL ALERTE"
        '
        'motif
        '
        Me.motif.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.motif.Location = New System.Drawing.Point(239, 302)
        Me.motif.Name = "motif"
        Me.motif.Size = New System.Drawing.Size(469, 35)
        Me.motif.TabIndex = 32
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(75, 302)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(58, 20)
        Me.Label4.TabIndex = 36
        Me.Label4.Text = "MOTIF"
        '
        'datemouvement
        '
        Me.datemouvement.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.datemouvement.Location = New System.Drawing.Point(241, 249)
        Me.datemouvement.Name = "datemouvement"
        Me.datemouvement.Size = New System.Drawing.Size(469, 35)
        Me.datemouvement.TabIndex = 30
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(75, 248)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(159, 20)
        Me.Label5.TabIndex = 35
        Me.Label5.Text = "DATE MOUVEMENT"
        '
        'idproduit
        '
        Me.idproduit.FormattingEnabled = True
        Me.idproduit.Location = New System.Drawing.Point(239, 112)
        Me.idproduit.Name = "idproduit"
        Me.idproduit.Size = New System.Drawing.Size(446, 28)
        Me.idproduit.TabIndex = 42
        '
        'Form10
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(810, 493)
        Me.Controls.Add(Me.idproduit)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.quantite)
        Me.Controls.Add(Me.typemouvement)
        Me.Controls.Add(Me.seuilalerte)
        Me.Controls.Add(Me.label6)
        Me.Controls.Add(Me.motif)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.datemouvement)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.ancienID)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.idmouvement)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form10"
        Me.Text = "Form10"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents ancienID As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents idmouvement As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents quantite As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents typemouvement As System.Windows.Forms.ComboBox
    Friend WithEvents seuilalerte As System.Windows.Forms.TextBox
    Friend WithEvents label6 As System.Windows.Forms.Label
    Friend WithEvents motif As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents datemouvement As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents idproduit As System.Windows.Forms.ComboBox
End Class
