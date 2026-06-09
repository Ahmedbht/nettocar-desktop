<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form8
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
        Me.prixachat = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.quantite = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.description = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ancienID = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.nomproduit = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.idproduit = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.seuilalerte = New System.Windows.Forms.TextBox()
        Me.label6 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'prixachat
        '
        Me.prixachat.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.prixachat.Location = New System.Drawing.Point(194, 238)
        Me.prixachat.Name = "prixachat"
        Me.prixachat.Size = New System.Drawing.Size(469, 35)
        Me.prixachat.TabIndex = 18
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(59, 238)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(105, 20)
        Me.Label4.TabIndex = 22
        Me.Label4.Text = "PRIX ACHAT"
        '
        'quantite
        '
        Me.quantite.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.quantite.Location = New System.Drawing.Point(194, 184)
        Me.quantite.Name = "quantite"
        Me.quantite.Size = New System.Drawing.Size(469, 35)
        Me.quantite.TabIndex = 16
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(59, 184)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(89, 20)
        Me.Label5.TabIndex = 21
        Me.Label5.Text = "QUANTITE"
        '
        'description
        '
        Me.description.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.description.Location = New System.Drawing.Point(194, 137)
        Me.description.Name = "description"
        Me.description.Size = New System.Drawing.Size(469, 35)
        Me.description.TabIndex = 15
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(59, 137)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(118, 20)
        Me.Label3.TabIndex = 19
        Me.Label3.Text = "DESCRIPTION"
        '
        'ancienID
        '
        Me.ancienID.AutoSize = True
        Me.ancienID.Location = New System.Drawing.Point(418, 39)
        Me.ancienID.Name = "ancienID"
        Me.ancienID.Size = New System.Drawing.Size(57, 20)
        Me.ancienID.TabIndex = 17
        Me.ancienID.Text = "Label3"
        Me.ancienID.Visible = False
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(520, 336)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(143, 58)
        Me.Button1.TabIndex = 20
        Me.Button1.Text = "Ajouter"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'nomproduit
        '
        Me.nomproduit.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nomproduit.Location = New System.Drawing.Point(194, 83)
        Me.nomproduit.Name = "nomproduit"
        Me.nomproduit.Size = New System.Drawing.Size(469, 35)
        Me.nomproduit.TabIndex = 14
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(59, 83)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(45, 20)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "NOM"
        '
        'idproduit
        '
        Me.idproduit.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.idproduit.Location = New System.Drawing.Point(194, 29)
        Me.idproduit.Name = "idproduit"
        Me.idproduit.Size = New System.Drawing.Size(189, 35)
        Me.idproduit.TabIndex = 12
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(59, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(80, 20)
        Me.Label1.TabIndex = 11
        Me.Label1.Text = "ID Produit"
        '
        'seuilalerte
        '
        Me.seuilalerte.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.seuilalerte.Location = New System.Drawing.Point(194, 292)
        Me.seuilalerte.Name = "seuilalerte"
        Me.seuilalerte.Size = New System.Drawing.Size(469, 35)
        Me.seuilalerte.TabIndex = 23
        '
        'label6
        '
        Me.label6.AutoSize = True
        Me.label6.Location = New System.Drawing.Point(59, 292)
        Me.label6.Name = "label6"
        Me.label6.Size = New System.Drawing.Size(124, 20)
        Me.label6.TabIndex = 24
        Me.label6.Text = "SEUIL ALERTE"
        '
        'Form8
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(722, 423)
        Me.Controls.Add(Me.seuilalerte)
        Me.Controls.Add(Me.label6)
        Me.Controls.Add(Me.prixachat)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.quantite)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.description)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.ancienID)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.nomproduit)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.idproduit)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form8"
        Me.Text = "Form8"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents prixachat As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents quantite As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents description As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents ancienID As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents nomproduit As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents idproduit As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents seuilalerte As System.Windows.Forms.TextBox
    Friend WithEvents label6 As System.Windows.Forms.Label
End Class
