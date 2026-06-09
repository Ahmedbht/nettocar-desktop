<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form16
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
        Me.idintervention = New System.Windows.Forms.TextBox()
        Me.idclient = New System.Windows.Forms.ComboBox()
        Me.idagence = New System.Windows.Forms.ComboBox()
        Me.idservice = New System.Windows.Forms.ComboBox()
        Me.idemploye = New System.Windows.Forms.ComboBox()
        Me.dateintervention = New System.Windows.Forms.TextBox()
        Me.statut = New System.Windows.Forms.ComboBox()
        Me.observations = New System.Windows.Forms.TextBox()
        Me.photo = New System.Windows.Forms.PictureBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        CType(Me.photo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(49, 45)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(148, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "ID INTERVENTION"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(49, 100)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(86, 20)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "ID CLIENT"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(49, 152)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(98, 20)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "ID AGENCE"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(49, 204)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(102, 20)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "ID SERVICE"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(49, 259)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(107, 20)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "ID EMPLOYE"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(49, 318)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(174, 20)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "DATE INTERVENTION"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(594, 45)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(70, 20)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "STATUT"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(594, 100)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(125, 20)
        Me.Label8.TabIndex = 7
        Me.Label8.Text = "OBSERVATION"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(594, 201)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(64, 20)
        Me.Label9.TabIndex = 8
        Me.Label9.Text = "PHOTO"
        '
        'ancienID
        '
        Me.ancienID.AutoSize = True
        Me.ancienID.Location = New System.Drawing.Point(939, 45)
        Me.ancienID.Name = "ancienID"
        Me.ancienID.Size = New System.Drawing.Size(79, 20)
        Me.ancienID.TabIndex = 9
        Me.ancienID.Text = "Ancien ID"
        '
        'idintervention
        '
        Me.idintervention.Location = New System.Drawing.Point(244, 43)
        Me.idintervention.Name = "idintervention"
        Me.idintervention.Size = New System.Drawing.Size(253, 26)
        Me.idintervention.TabIndex = 10
        '
        'idclient
        '
        Me.idclient.FormattingEnabled = True
        Me.idclient.Location = New System.Drawing.Point(245, 97)
        Me.idclient.Name = "idclient"
        Me.idclient.Size = New System.Drawing.Size(252, 28)
        Me.idclient.TabIndex = 11
        '
        'idagence
        '
        Me.idagence.FormattingEnabled = True
        Me.idagence.Location = New System.Drawing.Point(245, 149)
        Me.idagence.Name = "idagence"
        Me.idagence.Size = New System.Drawing.Size(252, 28)
        Me.idagence.TabIndex = 12
        '
        'idservice
        '
        Me.idservice.FormattingEnabled = True
        Me.idservice.Location = New System.Drawing.Point(245, 201)
        Me.idservice.Name = "idservice"
        Me.idservice.Size = New System.Drawing.Size(252, 28)
        Me.idservice.TabIndex = 13
        '
        'idemploye
        '
        Me.idemploye.FormattingEnabled = True
        Me.idemploye.Location = New System.Drawing.Point(245, 259)
        Me.idemploye.Name = "idemploye"
        Me.idemploye.Size = New System.Drawing.Size(252, 28)
        Me.idemploye.TabIndex = 14
        '
        'dateintervention
        '
        Me.dateintervention.Location = New System.Drawing.Point(249, 320)
        Me.dateintervention.Name = "dateintervention"
        Me.dateintervention.Size = New System.Drawing.Size(247, 26)
        Me.dateintervention.TabIndex = 15
        '
        'statut
        '
        Me.statut.FormattingEnabled = True
        Me.statut.Location = New System.Drawing.Point(681, 43)
        Me.statut.Name = "statut"
        Me.statut.Size = New System.Drawing.Size(252, 28)
        Me.statut.TabIndex = 16
        '
        'observations
        '
        Me.observations.Location = New System.Drawing.Point(743, 97)
        Me.observations.Name = "observations"
        Me.observations.Size = New System.Drawing.Size(247, 26)
        Me.observations.TabIndex = 17
        '
        'photo
        '
        Me.photo.Location = New System.Drawing.Point(714, 152)
        Me.photo.Name = "photo"
        Me.photo.Size = New System.Drawing.Size(276, 116)
        Me.photo.TabIndex = 18
        Me.photo.TabStop = False
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(625, 360)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(377, 38)
        Me.Button1.TabIndex = 19
        Me.Button1.Text = " Ajouter"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(771, 291)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(172, 38)
        Me.Button2.TabIndex = 20
        Me.Button2.Text = "Choisir photo"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Form16
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1061, 428)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.photo)
        Me.Controls.Add(Me.observations)
        Me.Controls.Add(Me.statut)
        Me.Controls.Add(Me.dateintervention)
        Me.Controls.Add(Me.idemploye)
        Me.Controls.Add(Me.idservice)
        Me.Controls.Add(Me.idagence)
        Me.Controls.Add(Me.idclient)
        Me.Controls.Add(Me.idintervention)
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
        Me.Name = "Form16"
        Me.Text = "Form16"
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
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents ancienID As System.Windows.Forms.Label
    Friend WithEvents idintervention As System.Windows.Forms.TextBox
    Friend WithEvents idclient As System.Windows.Forms.ComboBox
    Friend WithEvents idagence As System.Windows.Forms.ComboBox
    Friend WithEvents idservice As System.Windows.Forms.ComboBox
    Friend WithEvents idemploye As System.Windows.Forms.ComboBox
    Friend WithEvents dateintervention As System.Windows.Forms.TextBox
    Friend WithEvents statut As System.Windows.Forms.ComboBox
    Friend WithEvents observations As System.Windows.Forms.TextBox
    Friend WithEvents photo As System.Windows.Forms.PictureBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
End Class
