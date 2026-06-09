<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form22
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
        Me.ancienID = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.idpromo = New System.Windows.Forms.TextBox()
        Me.description = New System.Windows.Forms.TextBox()
        Me.nbvisites = New System.Windows.Forms.TextBox()
        Me.remise = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(58, 58)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(76, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "ID Promo"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(58, 121)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(89, 20)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Description"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(484, 61)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(126, 20)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Nombre de visite"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(484, 121)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(63, 20)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Remise"
        '
        'ancienID
        '
        Me.ancienID.AutoSize = True
        Me.ancienID.Location = New System.Drawing.Point(674, 257)
        Me.ancienID.Name = "ancienID"
        Me.ancienID.Size = New System.Drawing.Size(0, 20)
        Me.ancienID.TabIndex = 4
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(295, 225)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(311, 62)
        Me.Button1.TabIndex = 5
        Me.Button1.Text = "Ajouter"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'idpromo
        '
        Me.idpromo.Location = New System.Drawing.Point(164, 58)
        Me.idpromo.Name = "idpromo"
        Me.idpromo.Size = New System.Drawing.Size(281, 26)
        Me.idpromo.TabIndex = 6
        '
        'description
        '
        Me.description.Location = New System.Drawing.Point(164, 121)
        Me.description.Name = "description"
        Me.description.Size = New System.Drawing.Size(281, 26)
        Me.description.TabIndex = 7
        '
        'nbvisites
        '
        Me.nbvisites.Location = New System.Drawing.Point(653, 58)
        Me.nbvisites.Name = "nbvisites"
        Me.nbvisites.Size = New System.Drawing.Size(281, 26)
        Me.nbvisites.TabIndex = 8
        '
        'remise
        '
        Me.remise.Location = New System.Drawing.Point(653, 118)
        Me.remise.Name = "remise"
        Me.remise.Size = New System.Drawing.Size(281, 26)
        Me.remise.TabIndex = 9
        '
        'Form22
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1015, 351)
        Me.Controls.Add(Me.remise)
        Me.Controls.Add(Me.nbvisites)
        Me.Controls.Add(Me.description)
        Me.Controls.Add(Me.idpromo)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.ancienID)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form22"
        Me.Text = "Form22"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents ancienID As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents idpromo As System.Windows.Forms.TextBox
    Friend WithEvents description As System.Windows.Forms.TextBox
    Friend WithEvents nbvisites As System.Windows.Forms.TextBox
    Friend WithEvents remise As System.Windows.Forms.TextBox
End Class
