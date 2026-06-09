<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Me.idagence = New System.Windows.Forms.TextBox()
        Me.nomagence = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.ancienID = New System.Windows.Forms.Label()
        Me.adresse = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.responsable = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.tel = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 21)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(127, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "CODE AGENCE"
        '
        'idagence
        '
        Me.idagence.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.idagence.Location = New System.Drawing.Point(147, 21)
        Me.idagence.Name = "idagence"
        Me.idagence.Size = New System.Drawing.Size(189, 35)
        Me.idagence.TabIndex = 1
        '
        'nomagence
        '
        Me.nomagence.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nomagence.Location = New System.Drawing.Point(147, 75)
        Me.nomagence.Name = "nomagence"
        Me.nomagence.Size = New System.Drawing.Size(469, 35)
        Me.nomagence.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 75)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(45, 20)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "NOM"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(473, 328)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(143, 58)
        Me.Button1.TabIndex = 6
        Me.Button1.Text = "Ajouter"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'ancienID
        '
        Me.ancienID.AutoSize = True
        Me.ancienID.Location = New System.Drawing.Point(371, 31)
        Me.ancienID.Name = "ancienID"
        Me.ancienID.Size = New System.Drawing.Size(57, 20)
        Me.ancienID.TabIndex = 5
        Me.ancienID.Text = "Label3"
        Me.ancienID.Visible = False
        '
        'adresse
        '
        Me.adresse.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.adresse.Location = New System.Drawing.Point(147, 129)
        Me.adresse.Name = "adresse"
        Me.adresse.Size = New System.Drawing.Size(469, 35)
        Me.adresse.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 129)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(88, 20)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "ADRESSE"
        '
        'responsable
        '
        Me.responsable.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.responsable.Location = New System.Drawing.Point(147, 230)
        Me.responsable.Name = "responsable"
        Me.responsable.Size = New System.Drawing.Size(469, 35)
        Me.responsable.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(12, 230)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(129, 20)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "RESPONSABLE"
        '
        'tel
        '
        Me.tel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tel.Location = New System.Drawing.Point(147, 176)
        Me.tel.Name = "tel"
        Me.tel.Size = New System.Drawing.Size(469, 35)
        Me.tel.TabIndex = 4
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(12, 176)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(38, 20)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "TEL"
        '
        'Form2
        '
        Me.AcceptButton = Me.Button1
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(654, 398)
        Me.Controls.Add(Me.responsable)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.tel)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.adresse)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.ancienID)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.nomagence)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.idagence)
        Me.Controls.Add(Me.Label1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Form2"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form2"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents idagence As System.Windows.Forms.TextBox
    Friend WithEvents nomagence As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents ancienID As System.Windows.Forms.Label
    Friend WithEvents adresse As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents responsable As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents tel As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
End Class
